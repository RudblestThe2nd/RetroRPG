using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Her değer yol ağında ayrı bir kesim. SupplyBoat, TitanBridge ve VeyraRoad yalnız bir olaydan sonra geçilir.
// Graveyard ile GroveTrail arası gizli yerlerdir. Yerleri öğrenilene kadar haritada adları da yolları da yoktur.
// SnowSlope ile CoastRoad arasını ağır hava geçici kapatır. FrozenFall yalnız kışın açılan buz geçididir.
public enum RoadSection
{
    None, RootForest, RootVillage, AshRoad, WinterGate, SupplyBoat, TitanBridge, VeyraRoad,
    SnowSlope, PineRiver, FieldRoad, MarshFalls, DuneRoad, CoastRoad, FrozenFall,
    Graveyard, CaveTrail, PeakTrail, CraterTrail, GroveTrail
}

// Kapalı kesimin nedeni oyuncuya aynen gösterilir. Geçici kapanmada oyuncu olduğu yerden çıkabilir.
public sealed record RoadClosure(RoadSection Section, bool Permanent, string Reason);

// Kesimlerin şu anki hâli. Ortak yol ağı değişmez, her oturum kendi maskesini taşır.
public readonly record struct RoadState(int Closed, bool RootsMoved)
{
    private const int EventRoutes = 1 << (int)RoadSection.SupplyBoat | 1 << (int)RoadSection.TitanBridge | 1 << (int)RoadSection.VeyraRoad | 1 << (int)RoadSection.FrozenFall |
        1 << (int)RoadSection.Graveyard | 1 << (int)RoadSection.CaveTrail | 1 << (int)RoadSection.PeakTrail | 1 << (int)RoadSection.CraterTrail | 1 << (int)RoadSection.GroveTrail;
    public static readonly RoadState Original = new(EventRoutes, false);
    public bool IsClosed(RoadSection section) => section != RoadSection.None && (Closed >> (int)section & 1) != 0;
    internal RoadState Close(RoadSection section) => this with { Closed = Closed | 1 << (int)section };
    internal RoadState Open(RoadSection section) => this with { Closed = Closed & ~(1 << (int)section) };
}

// Verilmiş kararların dünyadaki sonucu. Burada kayıt tutulmaz, her şey görev bayraklarından okunur.
// Böylece eski kayıtlar ilk hâliyle açılır ve aynı sonuç iki kez uygulanmaz.
public sealed class WorldChanges(GameSession session)
{
    public const int DuskBell = 20, MorningBell = 6;
    // Ayazçam nöbetini bitiren “melt” sonucu 456 saat sonra gelir. Erken karar verilse de yol o gün açılır.
    public const int WinterHours = 456;
    private const string Pass = "living-unclosed-pass", PassWatch = "living-pass-watch";

    private string Story(string key) => session.Story.Flags.GetValueOrDefault(key, "");
    private int Number(string key, int fallback) =>
        int.TryParse(session.Flags.GetValueOrDefault(key), out int value) ? value : fallback;

    public bool ForestBurned => Story(RootsQuest.Ending) == RootsQuest.Burn;
    public bool RootsMoved => Story(RootsQuest.Ending) == RootsQuest.Boats;
    public bool GroveSilent => Story(RootsQuest.Ending) == RootsQuest.Forget;

    // Karardan sonra başlayan yeni bir nöbet kışı uzatmaz.
    private int WinterEnd
    {
        get
        {
            int finished = Number($"living:{Pass}:finished", 0);
            int start = Number($"living:{PassWatch}:start", finished);
            return (start <= finished && finished - start < WinterHours ? start : finished) + WinterHours;
        }
    }
    private string PassOrder => session.Flags.GetValueOrDefault($"living:{Pass}:outcome", "");
    private bool WinterClosed => PassOrder == "winter-depot" && session.TotalHours < WinterEnd;
    private bool BellClosed => PassOrder == "bell-hour" && (session.Hour >= DuskBell || session.Hour < MorningBell);

    // Kalıcı kararların üstüne o saatin havası eklenir. Hava açılınca kalıcı engel olduğu gibi kalır.
    public RoadState Roads
    {
        get
        {
            var state = Settled;
            foreach (var road in WorldWeather.Weak)
                if (session.Weather.Closes(road.Section, session.TotalHours)) state = state.Close(road.Section);
            return session.Weather.IceHolds(session.TotalHours) ? state.Open(RoadSection.FrozenFall) : state;
        }
    }

    // Verilmiş kararların yolları, hava hesaba katılmadan.
    internal RoadState Settled
    {
        get
        {
            var state = RoadState.Original;
            if (ForestBurned) state = state.Close(RoadSection.RootForest).Open(RoadSection.SupplyBoat);
            if (RootsMoved) state = state.Close(RoadSection.RootVillage) with { RootsMoved = true };
            string ash = Story("ash:ending");
            if (ash == "spill") state = state.Close(RoadSection.AshRoad);
            if (ash is "victory" or "loop" or "kneel") state = state.Open(RoadSection.TitanBridge);
            if (session.Story.HasFlag("bell:drained")) state = state.Open(RoadSection.VeyraRoad);
            if (WinterClosed || BellClosed) state = state.Close(RoadSection.WinterGate);
            foreach (var secret in SecretPlaces.All)
                if (secret.Known(session.Story)) state = state.Open(secret.Section);
            return state;
        }
    }

    public RoadClosure? Closure(RoadSection section) => !Roads.IsClosed(section) ? null : section switch
    {
        RoadSection.RootForest => new(section, true, "Orman yolu yandı. Kökiskele’ye doğudaki kıyıdan erzak kayığı var."),
        RoadSection.RootVillage => new(section, true, "Eski meydan iki kök duvarının arasında. Kökiskele artık karşı kıyıda."),
        RoadSection.AshRoad => new(section, true, "Aşağı yol lavın altında kaldı. Yukarı yoldan dolan."),
        RoadSection.WinterGate => WinterClosed
            ? new(section, false, $"Kış kapısı kapalı. {Math.Max(1, (WinterEnd - session.TotalHours + 23) / 24)} gün sonra açılır. Doğu yolu açık.")
            : new(section, false, $"Akşam çanı çaldı. Kapı {MorningBell:00}.00’da açılır. Doğu yolu açık."),
        RoadSection.FrozenFall => new(section, false, "Şelale akıyor. Geçit yalnız kışın buz tutunca açılır."),
        _ => WorldWeather.WeakRoad(section) is { } weak
            ? new(section, false, $"{weak.Reason}. {session.Weather.HoursLeft(weak.Climate, session.TotalHours)} saat sonra açılır.") : null
    };

    // Şimdi açık, sen varana kadar kapanacak kesim.
    public RoadClosure? Expected(RoadSection section) => section == RoadSection.FrozenFall ? new(section, false, "Buz inceliyor. Sen varana kadar geçit kapanır.")
        : WorldWeather.WeakRoad(section) is not { } weak ? null : new(section, false, $"{WorldWeather.Name(weak.Climate)} yolunda {weak.Closing.Name.ToLowerInvariant()} bekleniyor. Sen varana kadar kapanır.");

    public bool WheelStopped => session.Story.HasFlag("bell:drained") || session.Story.HasFlag("bell:dead") || session.Story.HasFlag("bell:closed") &&
        session.Living.Outcome("living-idle-wheel") is not ("orhan-teaches" or "village-turns");

    // Akhuş köprüsü yayaya hep açık. null: daha karar verilmedi, false: yük taşımıyor.
    public bool? FordRepaired => session.Living.Outcome("living-under-the-patch") is "new-beam" or "paid-beam" ? true
        : Story("ford:end") switch { "audit" or "repair" => true, "patch" or "bribe" or "seized" or "burnt" => false, _ => null };

    // Haritada durağın üstüne gelince görünen kısa durum.
    public string PlaceNote(string place) => place switch
    {
        "Kökiskele" when ForestBurned => "Erzak kayığıyla ulaşılıyor",
        "Kökiskele" when RootsMoved => "Karşı kıyıya taşındı",
        "Kökiskele" when GroveSilent => "Koru sessiz",
        "Kızılburç Kalesi" when FamiliesAtRedburg => "Kökiskeleli aileler avluda",
        "Kızılburç Kalesi" when MissingNotices => "Kapıda kayıp ilanları var",
        "Saz Bentleri" when session.Story.HasFlag("bell:drained") => "Veyra Taş Yolu su üstünde",
        "Saz Bentleri" when WheelStopped => "Çark durdu",
        _ when place == FrontierRegion.All.Single(r => r.Id == "ash-highlands").Name && session.Living.Evacuated("ash") => "Köy boşaltıldı",
        _ when place == BirchFord.Region.Settlement!.Name && FordRepaired is bool repaired =>
            repaired ? "Köprü onarıldı" : session.Living.Outcome("living-under-the-patch") == "ferry-line" ? "Yük kayıkla geçiyor"
                : session.Living.Outcome("living-under-the-patch") == "bridge-fell" ? "Köprünün kirişi kırıldı, yaya geçilir"
                : Story("ford:end") == "burnt" ? "Köprünün ortası yandı, yaya geçilir" : "Köprü yamalı, yaya geçilir",
        _ => ""
    };

    // Aileler yola karar günü çıkar. Kızılburç’a üç günde varırlar.
    public const int MarchHours = 72;
    public int HoursSinceRoots => Math.Max(0, session.TotalHours -
        (int.TryParse(Story(RootsQuest.Hour), out int hour) ? hour : session.TotalHours));
    public bool FamiliesAtRedburg => ForestBurned && RootsQuest.Has(session, "warned") && HoursSinceRoots >= MarchHours;
    public bool MissingNotices => ForestBurned && !RootsQuest.Has(session, "warned") && HoursSinceRoots >= MarchHours;

    // Yanan kuşaktaki otlar artık dışarıdan geliyor. Taşınan pazar ilk iki hafta kayıkla besleniyor.
    public int PriceRaise(string town, string category) => town != "roots" ? 0
        : ForestBurned && category == "medicine" ? 20
        : RootsMoved && category == "food" && HoursSinceRoots < 336 ? 15 : 0;

    public SettlementState SettlementChange(string town) => (town, Story(RootsQuest.Ending)) switch
    {
        ("roots", RootsQuest.Burn) => new(-4, 4, RootsQuest.Has(session, "warned") ? -8 : -12, RootsQuest.Has(session, "warned") ? -6 : -14),
        ("roots", RootsQuest.Boats) => new(-10, -4, 0, 4),
        ("roots", RootsQuest.Forget) => new(0, 6, 0, 2),
        ("citadel", RootsQuest.Burn) when FamiliesAtRedburg => new(-2, 0, 6, 1),
        _ => new(0, 0, 0, 0)
    };

    public string SettlementScene(string town) => town switch
    {
        "roots" when ForestBurned => "Alt kuşak yandı. Orman yolu kapalı, erzak kayığı doğu kıyısından geliyor.",
        "roots" when RootsMoved => "Pazar, şifacı ve han karşı kıyıdaki çadırlarda. Eski meydan köklerin arasında.",
        "roots" when GroveSilent => "Kökler durdu, ağaçlar sustu. Bir haritacı patikaya işaret koyuyor.",
        "citadel" when FamiliesAtRedburg => "Oyma evlerden gelen aileler avluda çadır kurdu.",
        "citadel" when MissingNotices => "Kapıya Kökiskeleli ailelerin kayıp ilanları asıldı.",
        _ => ""
    };

    // Köprüdeki yerel işler köprü duvarın içinde kalınca sürmez.
    private static readonly HashSet<string> BridgeWork =
        ["living-two-tollbooths", "living-double-toll", "living-bitter-root", "living-bitter-root-blight",
         "living-muddy-feet", "living-finished-swamp-dike"];
    public bool Stopped(string id) => RootsMoved && BridgeWork.Contains(id);

    // Kapanan bir evde kimse beklemez. Aynı kişi aynı saatte tek yerde görünür.
    public Routine Relocate(string town, Routine slot)
    {
        if (town != "roots") return slot;
        if (RootsMoved && (slot.Place is "06-03" or "06-04" or "06-02"))
            return slot with { Place = "square", Activity = "Karşı kıyıda çadır iplerini geriyor." };
        if (ForestBurned && slot.Place == "06-02")
            return slot with { Place = "square", Activity = "Oyma ev yandı. İskeledeki döşekte uyuyor." };
        if (GroveSilent && slot.Place == "06-03")
            return slot with { Activity = "İlk Kök’ün bakım rafında sessizce oturuyor" };
        return slot;
    }
}
