using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Kayıtta yalnız tanışılmış kişiler durur. Kendi eşyası yazılmaz, tanımından yeniden kurulur.
public sealed record CompanionSaveData(string Id, CompanionState State, int Trust, int Health = 0, int Power = -1,
    bool Rear = false, bool Auto = false, int Joined = 0, IReadOnlyList<ItemSaveData>? Given = null,
    IReadOnlyList<InjurySaveData>? Injuries = null, string? Scar = null, IReadOnlyList<MasterySaveData>? Mastery = null);

// Yoldaşların tek sahibi: kim nerede, kim yürüyor, kim gitti. Hiçbir durum iki yerde birden tutulmaz.
public sealed class Companions
{
    public const int StartTrust = 25, BreakTrust = 8, WarnTrust = 18;
    private readonly GameSession s;
    private readonly Companion[] _all;
    private readonly List<string> _order = []; // Katılış sırası.

    // people: yalnız testler, üçüncü bir kişinin yürüyemediğini görmek için başka bir kadro verir.
    internal Companions(GameSession session, CompanionData[]? people = null)
    {
        s = session;
        _all = [.. (people ?? CompanionCatalog.All).Select(x => new Companion(x))];
    }

    public IReadOnlyList<Companion> All => _all;
    public Companion Find(string id) => _all.Single(x => x.Id == id);
    // Yanında yürüyenler, katılış sırasıyla.
    public IReadOnlyList<Companion> Party => [.. Sorted(_all.Where(x => x.Walks))];
    // Kampta görünenler: yürüyenler ve yükün başında kalanlar.
    public IReadOnlyList<Companion> Fellowship => [.. Sorted(_all.Where(x => x.Around))];
    public static IReadOnlyList<Companion> Active(GameSession s) => s.Companions.Party;
    private IEnumerable<Companion> Sorted(IEnumerable<Companion> list) => list.OrderBy(x => _order.IndexOf(x.Id));
    public bool Any => _all.Any(x => x.State != CompanionState.Unmet);
    public bool Together => Party.Count == 2;

    // ---- Küçük notlar. Hepsi companion: önekiyle hikâye bayraklarında durur. ----
    public bool Has(string key) => s.Story.HasFlag("companion:" + key);
    public string Note(string key) => s.Story.Flags.GetValueOrDefault("companion:" + key, "");
    public void Mark(string key, string value = "1") => s.Story.SetFlag("companion:" + key, value);
    internal int Count(string key) => int.TryParse(Note(key), out int value) ? value : 0;
    public void Erase(string key) => s.Story.Flags.Remove("companion:" + key);

    // ---- Katılma, bekleme ve ayrılma ----

    public void Offer(string id)
    {
        var c = Find(id);
        if (c.State == CompanionState.Unmet) { c.State = CompanionState.Offered; c.Trust = StartTrust; }
    }

    // Neden şimdi katılamaz? Katılabiliyorsa null. Ekran ve kural aynı yanıtı okur.
    public string? JoinBlock(string id)
    {
        var c = Find(id);
        if (c.Around) return $"{c.Name} zaten seninle.";
        if (c.Final) return $"{c.Name} geri dönmeyecek.";
        if (id == CompanionCatalog.Edda && s.Justice.Cases.Any(x => !x.Innocent && x.Stage != CrimeStage.Closed)) return "Önce açık suç hesabını kapat.";
        if (id == CompanionCatalog.Yurien && s.Story.CompletedWaystones == 0) return "Önce bir Yol Taşı uyanmalı.";
        return null;
    }

    public bool Join(string id)
    {
        if (JoinBlock(id) is not null) return false;
        Enter(Find(id));
        return true;
    }

    private void Enter(Companion c)
    {
        if (c.State == CompanionState.Unmet) c.Trust = StartTrust;
        c.State = Party.Count < CompanionCatalog.MostActive && !(Rift && Party.Count > 0) ? CompanionState.Active : CompanionState.Camp;
        TakeKeepsake(c.Data); // Yarım kalan görevin eşyası sahibine döner.
        _order.Remove(c.Id);
        _order.Add(c.Id);
        c.MatchLevel(s.Player.Level);
        c.Body.RestoreState(c.Body.MaxHealth, 0);
        c.Body.RestorePowerPoints();
    }

    // Ölçüm ve denetim katılma koşulunu atlar, geri kalan her kural aynıdır.
    public bool JoinForTest(string id)
    {
        var c = Find(id);
        if (c.Around || c.Final) return false;
        Enter(c);
        return true;
    }

    public string? WalkBlock(Companion c) =>
        c.State != CompanionState.Camp ? $"{c.Name} kampta değil."
        : Party.Count >= CompanionCatalog.MostActive ? "Yanında en çok iki kişi yürür."
        : Rift && Party.Count > 0 ? $"{c.Name} ile {Party[0].Name} şimdilik yan yana yürümüyor."
        : null;

    public bool Walk(Companion c)
    {
        if (WalkBlock(c) is not null) return false;
        c.State = CompanionState.Active;
        return true;
    }

    public bool Bench(Companion c)
    {
        if (!c.Walks) return false;
        c.State = CompanionState.Camp;
        return true;
    }

    // Kendi isteğiyle ya da oyuncunun isteğiyle dostça ayrılık. Yerinde bulunup yeniden çağrılabilir.
    public void Part(Companion c) { if (c.Around) Remove(c, CompanionState.Left); }
    // Güveni bitti, geri dönmez.
    public void Break(Companion c) { if (c.Around) Remove(c, CompanionState.Gone); }
    public void Betray(Companion c) { if (c.Around) Remove(c, CompanionState.Betrayed); }

    // Kalıcı ölüm. Yalnız derin yarası sarılmadan savaşa giren biri için ve önceden yazılarak olur.
    public void Die(Companion c, string cause)
    {
        if (!c.Around) return;
        string place = s.Map.Get(s.CurrentHex) is { } tile ? tile.Region?.Name ?? s.Camp.Place.Name : "yol";
        Remove(c, CompanionState.Dead);
        Mark(c.Id + ":cause", cause);
        Mark(c.Id + ":grave", place);
        Mark(c.Id + ":day", s.Day.ToString());
        Wait(c.Id + "-grave");
        // Yanında duran biri bunu gördü.
        foreach (var other in Fellowship) Mark(other.Id + ":saw-death", c.Id);
    }

    private void Remove(Companion c, CompanionState state)
    {
        c.State = state;
        _order.Remove(c.Id);
        ReturnGifts(c);
        LeaveKeepsake(c, state);
        if (Note("near") == c.Id) Erase("near");
        if (Rift && _all.Count(x => x.Around) < 2) Erase("rift");
        c.Body.StatusEffects.Clear();
    }

    // Kişisel görevin eşyası sahibinin elinde kaybolmaz. Giden kişi onu oyuncuya bırakır.
    // Küserek gideni görevi de bekletmez: eşyasını yanında götürür, iş onun adına kapanır.
    private void LeaveKeepsake(Companion c, CompanionState state)
    {
        var quest = s.Story.Quest(c.Data.Quest);
        if (quest.Status != QuestStatus.Active) return;
        if (state is CompanionState.Gone or CompanionState.Betrayed) { quest.Fail($"{c.Name} işini kendi başına sürdürmek üzere ayrıldı."); return; }
        if (Keepsake(c.Data) is not null) return;
        s.Player.Inventory.Add(new QuestItem(c.Data.QuestItem, c.Data.QuestKey));
    }
    public QuestItem? Keepsake(CompanionData data) => s.Player.Inventory.Items.OfType<QuestItem>().FirstOrDefault(x => x.QuestKey == data.QuestKey);
    internal void TakeKeepsake(CompanionData data) { if (Keepsake(data) is { } item) s.Player.Inventory.Remove(item); }

    // ---- Güven ----

    // Aynı olay iki kez sayılmaz: key bir kez yazılır.
    public bool ChangeTrust(string id, int amount, string key)
    {
        var c = Find(id);
        if (!c.Around && c.State != CompanionState.Offered || Has($"{id}:did:{key}")) return false;
        Mark($"{id}:did:{key}");
        c.Trust = Math.Clamp(c.Trust + amount, 0, 100);
        return true;
    }

    // İkisi tartıştı. Barışana kadar aynı anda ikisi birden yürümez, kampta birbirlerine uzak otururlar.
    public bool Rift => Has("rift");
    public void Quarrel()
    {
        if (_all.Count(x => x.Around) < 2) return;
        Mark("rift");
        if (Party.Count == 2) Bench(Party.MinBy(x => x.Trust)!);
    }
    public void MakePeace() => Erase("rift");
    // Defter konuşmasında taraf tutuldu. Güveni zayıf olan bunu kaldırmaz, araları açılır.
    // Tarafı tutulanın güveni de çok düşükse aralarını düzeltmeye yetmez, ikisine birden bakılır.
    public bool WouldStrain(string loser) => _all.Count(x => x.Around) == 2 && _all.Any(x => x.Trust + (x.Id == loser ? -8 : 8) < StrainTrust);
    // Deftere ne olacağına ilk karar veren konuşma geçer. Sonradan öğrenen kişi o kararı duyar.
    internal void Decide(string stance) { if (Note("notebook") == "") Mark("notebook", stance); }
    internal void Strain() { if (_all.Any(x => x.Around && x.Trust < StrainTrust)) Quarrel(); }
    public const int StrainTrust = 30;
    // İkisine birden iyi gelen bir akşam.
    internal void Warm(int amount) { foreach (var c in Fellowship) c.Trust = Math.Clamp(c.Trust + amount, 0, 100); }

    // Oyuncuyla yakınlaşan kişi. En çok bir kişidir, istenince arkadaşlığa döner.
    public Companion? Near => Note("near") is { Length: > 0 } id && Find(id) is { Around: true } c ? c : null;

    // ---- Ekipman ----

    public string? GiveBlock(Companion c, Item item)
    {
        if (!c.Around) return $"{c.Name} yanında değil.";
        if (Companion.SlotOf(item) is null or EquipmentSlot.StoryLayer) return "Bu eşya giyilmez.";
        if (item.StolenCase > 0) return $"{c.Name}: “Bunun sahibi var.”";
        return s.Player.Inventory.Items.Contains(item) ? null : "Eşya çantanda değil.";
    }

    // Verilen eşya aynı yuvadaki eski hediyenin yerine geçer, eskisi çantana döner.
    public bool Give(Companion c, Item item)
    {
        if (GiveBlock(c, item) is not null) return false;
        var slot = Companion.SlotOf(item)!.Value;
        if (c.Given.FirstOrDefault(x => Companion.SlotOf(x) == slot) is { } old) TakeBack(c, old);
        s.Player.Equipment.Unequip(item);
        s.Player.Inventory.Remove(item);
        c.Given.Add(item);
        c.Wear(item);
        return true;
    }

    public bool TakeBack(Companion c, Item item)
    {
        if (!c.Given.Remove(item)) return false;
        c.Body.Equipment.Unequip(item);
        c.Body.Inventory.Remove(item);
        s.Player.Inventory.Add(item);
        // Boşalan yuvaya kendi eşyası döner.
        var slot = Companion.SlotOf(item)!.Value;
        if (c.Own.FirstOrDefault(x => Companion.SlotOf(x) == slot) is { } own) c.Body.Equipment.Equip(own, slot);
        return true;
    }
    // Savaşta silah değişmiş olabilir. Savaş bitince herkes asıl silahını yeniden kuşanır.
    public static void Rearm(Companion c)
    {
        foreach (Item item in c.Own.Concat(c.Given))
            if (Companion.SlotOf(item) is { } slot) c.Body.Equipment.Equip(item, slot);
    }
    private void ReturnGifts(Companion c) { foreach (Item item in c.Given.ToArray()) TakeBack(c, item); }

    // ---- Zaman, dinlenme ve yara ----

    // Saat ilerleyince yaralar kapanır, kampta kalana haberler ulaşır. Ekran açmak bunların hiçbirini işletmez.
    internal void Pass(int hours)
    {
        foreach (var c in Fellowship) c.Body.Injuries.Pass(hours);
        if (_all.Any(x => x.State == CompanionState.Camp)) Conscience.Hear(s);
    }
    public void MatchLevels() { foreach (var c in Fellowship) c.MatchLevel(s.Player.Level); }

    // Bir gecelik uyku. Nöbet tutan kişi yarım dinlenir.
    public void Rest(bool cold = false, bool wellFed = false)
    {
        MatchLevels();
        foreach (var c in Fellowship)
        {
            bool half = cold || !wellFed && c == Watcher;
            var body = c.Body;
            body.Heal(half ? (body.MaxHealth - body.Health + 1) / 2 : body.MaxHealth);
            body.RestorePowerPoints(half ? (body.MaxPowerPoints - body.PowerPoints + 1) / 2 : body.MaxPowerPoints);
            body.Injuries.Rest(half);
        }
        Watcher = null;
    }

    // Tam tedavi. Kule kapısında ve Süvari’den sonra oyuncuyla birlikte onlar da toparlanır.
    public void Restore()
    {
        foreach (var c in Fellowship) { c.Body.Heal(c.Body.MaxHealth); c.Body.Injuries.Clear(); c.Body.RestorePowerPoints(); }
    }

    // Bu gece uyanık kalacak kişi. Yalnız uyku başlarken seçilir, sabah kendiliğinden boşalır.
    public Companion? Watcher
    {
        get => Note("watch") is { Length: > 0 } id && Find(id) is { Around: true } c ? c : null;
        set { if (value is { Around: true }) Mark("watch", value.Id); else Erase("watch"); }
    }

    // Nöbet tutan kişi gece bir şey görürse seni böyle uyandırır.
    internal string? WatchLine => Watcher is not { } c ? null : (c.Id, s.Camp.Night?.Event) switch
    {
        (CompanionCatalog.Edda, "beast") => "Edda omzuna dokundu. “Kalk, bir hayvan geliyor.” ",
        (CompanionCatalog.Edda, _) => "Edda omzuna dokundu. “Kalk, haydutlar geliyor. Çok ses yapıyorlar.” ",
        (_, "beast") => "Yurien kulağına eğildi. “Uyandırdığım için üzgünüm ama bir hayvan yaklaşıyor.” ",
        _ => "Yurien kulağına eğildi. “Uyanın, haydutlar geliyor. Sessiz olun.” "
    };

    public string WatchLineForQa => WatchLine ?? "";

    // Savaştan sonra yerden kalkan kişi. En az bir can, her zaman derin bir yara.
    public static void GetUp(PlayerCharacter body, string cause)
    {
        if (body.IsAlive) return;
        body.RestoreState(1, body.Gold);
        if (body.Injuries.Open is null) body.Injuries.Hurt(BodyPart.Ribs, true, cause);
    }

    // Derin yarayı sarar. Çantadaki sargı hemen işler, yoksa temiz bezle iki saat sürer.
    public (string Text, int Hours) TendPlan(Companion c) => c.Body.Injuries.Open is not { } wound ? ("", 0)
        : Bandage is null ? ($"{wound.Region} yarasını bezle sar · 2 saat", 2) : ($"{wound.Region} yarasını sar · 1 {Consumable.BandageName}", 0);
    private Consumable? Bandage => s.Player.Inventory.Items.OfType<Consumable>().FirstOrDefault(x => x.IsBandage && x.StolenCase == 0);
    public bool Tend(Companion c)
    {
        if (!c.Around || c.Body.Injuries.Open is null) return false;
        if (Bandage is { } bandage) s.Player.Inventory.Remove(bandage);
        else s.AdvanceHours(2);
        c.Body.Injuries.Tend();
        return true;
    }

    // Sahnelerin küçük işleri.
    internal Consumable? Herb => s.Player.Inventory.Items.OfType<Consumable>().FirstOrDefault(x => x.Name == "Şifalı Ot");
    internal void SpendHerb() { if (Herb is { } herb) s.Player.Inventory.Remove(herb); }
    internal void Spend(int hours) => s.AdvanceHours(hours);
    // Edda gördüğünü anlatır ve ayrılır. Uyarmadan bu noktaya gelinmez.
    internal void Testify()
    {
        s.Justice.NamedBy(CompanionCatalog.Edda);
        Betray(Find(CompanionCatalog.Edda));
    }

    // ---- Bekleyen sahne ----
    // Savaş ya da görev bitince haritadan önce açılacak konuşmalar. Sırayla oynar, oynayan silinir.
    public void Wait(string scene)
    {
        var list = Waiting.ToList();
        if (!list.Contains(scene)) Mark("waiting", string.Join(",", list.Append(scene)));
    }
    private string[] Waiting => Note("waiting").Split(',', StringSplitOptions.RemoveEmptyEntries);
    public CompanionScene? NextWaiting()
    {
        while (Waiting is { Length: > 0 } list)
        {
            if (CompanionScenes.Find(list[0]) is { } scene && scene.CanTrigger(s)) return scene;
            Drop(list[0]);
        }
        return null;
    }
    public void Drop(string scene)
    {
        string[] rest = [.. Waiting.Where(x => x != scene)];
        if (rest.Length > 0) Mark("waiting", string.Join(",", rest)); else Erase("waiting");
    }

    // ---- Kayıt ----

    internal IReadOnlyList<CompanionSaveData>? Save() => !Any ? null :
    [
        .. _all.Where(x => x.State != CompanionState.Unmet).Select(x => new CompanionSaveData(x.Id, x.State, x.Trust, x.Body.Health, x.Body.PowerPoints,
            x.Rear, x.Auto, _order.IndexOf(x.Id),
            [.. x.Given.Select(item => ItemSaveMapper.Single(item, x.Body.Equipment.IsEquipped(item)))],
            [.. x.Body.Injuries.All.Select(w => new InjurySaveData(w.Part.ToString(), w.Deep, w.Tended, w.Left, w.Source))], x.Body.Injuries.Scar,
            [.. WeaponFamilyCatalog.All.Where(f => x.Body.Mastery.Points(f) > 0).Select(f => new MasterySaveData(f.Id, x.Body.Mastery.Points(f)))]))
    ];

    // Tanınmayan kişi ve bozuk sayı atlanır. Aynı kişi iki kez yazılmışsa ilki geçer.
    internal void Load(IReadOnlyList<CompanionSaveData>? saved)
    {
        foreach (var data in (saved ?? []).Where(x => x is not null).DistinctBy(x => x.Id).OrderBy(x => x.Joined))
        {
            if (_all.FirstOrDefault(x => x.Id == data.Id) is not { } c || !Enum.IsDefined(data.State)) continue;
            c.State = data.State;
            c.Trust = Math.Clamp(data.Trust, 0, 100);
            c.Rear = data.Rear;
            c.Auto = data.Auto;
            if (c.Around) _order.Add(c.Id);
            c.Body.RestoreProgression(s.Player.Level, 0, data.Power);
            c.Body.RestoreState(Math.Max(1, data.Health), 0);
            foreach (var item in (data.Given ?? []).Select(ItemSaveMapper.Single)) { c.Given.Add(item); c.Wear(item); }
            c.Body.Injuries.Restore((data.Injuries ?? []).Where(x => x is not null && Enum.TryParse<BodyPart>(x.Part, out var part) && part.ToString() == x.Part)
                .Select(x => new Injury(Enum.Parse<BodyPart>(x.Part), x.Deep, x.Tended, x.Left, x.Source ?? "")), data.Scar);
            c.Body.Mastery.Restore((data.Mastery ?? []).Where(x => x is not null).Select(x => ((string?)x.Family, x.Points)));
        }
        // Elle bozulmuş kayıtta bile üçüncü kişi yürümez.
        foreach (var extra in Party.Skip(CompanionCatalog.MostActive)) extra.State = CompanionState.Camp;
    }
}
