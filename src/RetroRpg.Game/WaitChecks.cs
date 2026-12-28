using System.Diagnostics;
using System.Reflection;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --wait-qa: yazı, zar ve hasar sonucu gerçek saat işlerken dokunulmadan ekranda kalmalı,
// tek basış tek adım ilerletmeli, ödül ve hasar bir kez işlenmeli.
internal static class WaitChecks
{
    // Eskiden yazılı sayfa 2,6 saniyede, zar ve hasar sonucu hemen geçiyordu.
    private const int UntouchedPage = 3000;
    private const int Untouched = 1200;

    private sealed class ScriptDice : IDiceRoller
    {
        private readonly Queue<int> _next = new([20, 1, 1, 1]); // Önce oyuncunun inisiyatifi.
        public void Push(params int[] values) { _next.Clear(); foreach (int x in values) _next.Enqueue(x); }
        public int Roll(int sides) => Math.Min(sides, _next.Count > 0 ? _next.Dequeue() : 1);
        public D20Roll RollD20(int bonus = 0) => new(Roll(20), bonus);
    }

    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }

    // Ekran zamanlayıcıları gerçek mesaj döngüsüyle çalışır.
    private static void Pump(int milliseconds, Func<bool>? until = null)
    {
        var clock = Stopwatch.StartNew();
        while (clock.ElapsedMilliseconds < milliseconds && until?.Invoke() != true)
        {
            Application.DoEvents();
            Thread.Sleep(5);
        }
    }

    // Boş bir noktaya tek tıklama. Çift tıklama süzgeci bir önceki sayfadan kalmasın diye önce kısa bekler.
    private static void Click(MainGameForm form, int x = 400, int y = 300)
    {
        Pump(300);
        form.CurrentScreen!.ClickForQa(x, y);
    }

    internal static void Run(MainGameForm form, GameSession session, Action<string> shot)
    {
        Story(form, session, shot);
        HeldKey(form, session);
        Encounter(form, session, shot);
        Combat(form, session, shot);
        Bleeding(form, session, shot);
        Flee(form, session, shot);
        TalkDice(form, session, shot);
    }

    private static void Story(MainGameForm form, GameSession session, Action<string> shot)
    {
        form.ShowStory(StoryCatalog.Find(StoryCatalog.PrologueId)!);
        StorySceneScreen Scene() => form.CurrentScreen as StorySceneScreen ?? throw new InvalidOperationException("Hikâye kendiliğinden kapandı: " + form.CurrentScreen);
        void Holds(string what, int time = Untouched)
        {
            var before = Scene().StateForQa;
            Pump(time);
            Check(Scene().StateForQa == before, $"{what} kendiliğinden geçti: {before} > {Scene().StateForQa}");
        }

        Check(Scene().StateForQa is { Phase: StoryScenePhase.Intro, Frame: 0 } && Scene().StateForQa.Text.Length > 0, "Prolog ilk sayfadan başlamadı");
        Holds("Yazılı sayfa", UntouchedPage);
        shot("01-sayfa-bekliyor");
        Click(form);
        Check(Scene().StateForQa is { Phase: StoryScenePhase.Choosing, Frame: 1 }, "Tek tıklama bir sayfa geçmedi");
        Holds("Seçim sayfası");

        int health = session.Player.Health;
        Scene().ChooseForQa(0);
        Check(Scene().StateForQa.Phase == StoryScenePhase.Rolling, "Zar başlamadı");
        Click(form);
        Check(Scene().StateForQa is { Phase: StoryScenePhase.Rolling, Dice: > 0 and <= 6 }, "Dönen zara tıklamak yalnız zarı durdurmalı");
        Pump(2000, () => Scene().StateForQa.Dice <= 0);
        Holds("Duran zar");
        Check(session.Player.Health == health, "Sonuç basılmadan işlendi");
        shot("02-zar-bekliyor");
        Click(form);
        Check(Scene().StateForQa is { Phase: StoryScenePhase.Outro, Frame: 2 }, "Zardan sonra tek sayfa geçmedi");
        Holds("Sonuçtan sonraki sayfa", UntouchedPage);
        shot("03-sonraki-sayfa");
        for (int i = 0; i < 6 && Scene().StateForQa.Phase == StoryScenePhase.Outro; i++) Click(form);
        Check(Scene().StateForQa.Phase == StoryScenePhase.Result, "Sonuç sayfası açılmadı");
        Holds("Sonuç yazısı");
        shot("04-sonuc-bekliyor");
        Click(form);
        Check(form.CurrentScreen is not StorySceneScreen, "Sonuç geçilmedi");
        Check(session.Player.Inventory.Items.Count(x => x.Name == StoryCatalog.BlackMap().Name) == 1, "Prolog ödülü bir kez verilmedi");
    }

    // --talk-qa: sokaktaki konuşma gerçek saatle beklenir, gerçek tıklamayla geçilir.
    internal static void Talk(MainGameForm form, GameSession session, Action<string> shot)
    {
        SettlementScreen Town() => form.CurrentScreen as SettlementScreen ?? throw new InvalidOperationException("Yerleşimden çıkıldı: " + form.CurrentScreen);
        int Line() => Town().TalkForQa?.LineForQa ?? -1;
        void Meet(string where)
        {
            Pump(6000, () => Town().TalkWaitsForQa);
            Check(Town().TalkWaitsForQa, where + ": konuşma başlamadı");
        }
        // Yazının altında kalmayan boş bir yer ve kutunun altında kalan bir bina noktası.
        Point Ground() => Points(new(20, 260, 760, 420)).First(p => Town().FreeForQa(p) && !Town().BubbleForQa.Contains(p));
        IEnumerable<Point> Points(Rectangle area) => from y in Enumerable.Range(0, area.Height / 12) from x in Enumerable.Range(0, area.Width / 12) select new Point(area.X + x * 12, area.Y + y * 12);
        void Hour(int hour) { while (session.Hour != hour) session.AdvanceHours(1); }
        // Kaydın saat damgaları dışındaki bütün satırları.
        string[] World() => [.. System.Text.Json.JsonSerializer.Serialize(session.ToSaveData(), new System.Text.Json.JsonSerializerOptions { WriteIndented = true }).Split('\n').Where(x => !x.Contains("utc", StringComparison.OrdinalIgnoreCase) && !x.Contains("SavedAt"))];

        // 1) Yeşilgeçit: satır ses bitince de durur, ağız kapanır, tek basış tek satır.
        session.PlaceAt(StoryCatalog.Greenford);
        void Greenford() => form.ShowLocation(WorldLocationCatalog.FindAt(session.Map.Get(session.CurrentHex)!)!);
        // Konuşacak iki kişinin de sokakta olduğu ilk saate gelir.
        void Company(int from)
        {
            Hour(from);
            for (Greenford(); Town().TalkForQa is null; Greenford()) { Check(session.Hour < 17, "Gündüz sokakta konuşan yok"); session.AdvanceHours(1); }
        }
        Company(7);
        Meet("Yeşilgeçit");
        int lines = Town().TalkForQa!.Cues.Count;
        var first = Town().TalkLineForQa;
        Check(Line() == 0 && first.Text.Length > 0, "Konuşma ilk satırdan başlamadı");
        Pump(Town().TalkForQa!.Cues.Sum(c => c.Voice.Duration) + 2500);
        Check(Line() == 0 && Town().TalkLineForQa == (first.Text, 0), $"Satır kendiliğinden geçti ya da ağız durmadı: {Line()} {Town().TalkLineForQa}");
        shot("20-sokak-bekliyor");
        var ground = Ground();
        Click(form, ground.X, ground.Y);
        Check(Line() == 1 && Town().TalkLineForQa.Text != first.Text && !Town().Approaching, "Boş yere tek tıklama tek satır geçirmedi");

        // 2) Durum sayfası, halk listesi ve yeniden giriş kaldığı satıra döner, duyulan sesi yinelemez.
        string kept = Town().TalkLineForQa.Text;
        Town().HandleKey(Keys.D); Pump(200); Town().HandleKey(Keys.Escape);
        Meet("Durum sayfasından dönüş");
        Check(Line() == 1 && Town().TalkLineForQa == (kept, 0), "Durum sayfası konuşmayı başa sardı ya da sesi yineledi");
        form.ShowResidents("greenford"); Pump(200); Greenford();
        Meet("Halk listesinden dönüş");
        Check(Line() == 1 && Town().TalkLineForQa == (kept, 0), "Ekrandan çıkmak konuşmayı başa sardı ya da sesi yineledi");

        // 3) Kutunun altında bina varken son satır: ne o tıklama ne de çift tıklamanın ikincisi binayı açar.
        Point? roof = Points(Town().BubbleForQa).Cast<Point?>().FirstOrDefault(p => Town().ButtonsForQa.Any(b => b.Contains(p!.Value)));
        Check(roof is not null, "Kutunun altında bina yok, denetim boşa çıktı");
        Check(Town().FreeForQa(roof!.Value), "Kutunun altındaki bina seçilebiliyor");
        while (Line() < lines - 1) { int before = Line(); Town().HandleKey(Keys.Enter); Check(Line() == before + 1, "Enter tek satır geçirmedi"); }
        shot("21-sokak-son-satir");
        string[] world = World();
        Click(form, roof.Value.X, roof.Value.Y);
        Town().ClickForQa(roof.Value.X, roof.Value.Y);
        Check(Town().TalkForQa!.FinishedForQa && !Town().Approaching, "Son satırın tıklaması alttaki binaya geçti");
        Pump(700);
        Check(!Town().Approaching && !Town().TalkWaitsForQa, "Konuşma bitmedi ya da bina açıldı");
        Check(World().SequenceEqual(world), "Sohbeti bitirmek oyunun durumunu değiştirdi: " + string.Join(" ", World().Except(world).Take(4)));
        Greenford(); Pump(3200);
        Check(Town().TalkForQa!.FinishedForQa && !Town().TalkWaitsForQa, "Biten konuşma aynı saatte yeniden başladı");
        shot("22-sokak-bitti");

        // 4) Konuşma sürerken seçilen bina açılır. Ok tuşuyla seçilen yer Enter'la açılır, satır yerinde kalır.
        session.AdvanceHours(3 - session.TotalHours % 3);
        Company(session.Hour);
        Meet("Sonraki konuşma");
        int at = Line();
        Town().HandleKey(Keys.H); Town().HandleKey(Keys.Enter);
        Check(Town().Approaching, "Seçilen kapı Enter ile açılmadı");
        Town().HandleKey(Keys.Escape);
        Check(!Town().Approaching && Line() == at, "Kapıdan vazgeçmek konuşmayı ilerletti");

        // 5) Yüklenen oyunda konuşma baştan başlar, gece hiç başlamaz. Tartışma konuşmayı kapatır.
        var loaded = GameSession.FromSaveData(session.ToSaveData());
        form.UseSessionForQa(loaded);
        form.ShowLocation(WorldLocationCatalog.FindAt(loaded.Map.Get(loaded.CurrentHex)!)!);
        Meet("Yüklenen oyun");
        Check(Line() == 0, "Yüklenen oyunda konuşma ortadan başladı");
        form.UseSessionForQa(session);
        Hour(22); Greenford(); Pump(2600);
        Check(Town().TalkForQa is null, "Gece sokakta konuşma var");

        // 6) Öteki yerleşimler ve avlu aynı kuralla yürür.
        Hour(10);
        session.PlaceAt(session.Living.TownAtForQa("birch"));
        form.ShowMap(); form.CurrentScreen!.HandleKey(Keys.M);
        Meet("Akhuş");
        Pump(Untouched + Town().TalkForQa!.Cues[0].Voice.Duration);
        Check(Line() == 0 && Town().TalkLineForQa.Jaw == 0, "Akhuş: satır kendiliğinden geçti");
        shot("23-akhus");
        Town().HandleKey(Keys.Enter);
        Check(Line() == 1, "Akhuş: Enter satırı geçirmedi");
        Town().HandleKey(Keys.B);
        Meet("Akhuş avlusu");
        Check(Line() == 1, "Avluya girmek konuşmayı başa sardı");
        shot("24-akhus-avlu");
        var bubble = Town().BubbleForQa;
        while (!Town().TalkForQa!.FinishedForQa) Click(form, bubble.X + 300, bubble.Y + 80);
        Check(((RegionalScreen)Town()).Panel == "yard", "Son satır avludan çıkardı");
        Town().HandleKey(Keys.K);
        Check(Town().InDispute && Town().TalkForQa is null, "Tartışma sohbetin üstünde açılmadı");
        Town().HandleKey(Keys.Escape);
        Check(!Town().InDispute, "Tartışmadan dönülmedi");
    }

    // Basılı tutulan Enter ardı ardına KeyDown yollar. Sayfa yalnız ilkinde geçmeli.
    private static void HeldKey(MainGameForm form, GameSession session)
    {
        session.Story.ActiveNodeId = null;
        form.ShowStory(StoryCatalog.Find("tower-fall")!);
        var scene = (StorySceneScreen)form.CurrentScreen!;
        void Send(string handler) => typeof(Control).GetMethod(handler, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(form, [new KeyEventArgs(Keys.Enter)]);
        int first = scene.StateForQa.Frame;
        for (int i = 0; i < 5; i++) Send("OnKeyDown");
        Check(scene.StateForQa.Frame == first + 1, "Basılı Enter birden çok sayfa geçti");
        Send("OnKeyUp");
        Send("OnKeyDown");
        Check(scene.StateForQa.Frame == first + 2, "İkinci basış işlemedi");
        Send("OnKeyUp");
        session.Story.ActiveNodeId = null;
    }

    private static void Encounter(MainGameForm form, GameSession session, Action<string> shot)
    {
        WorldEncounter meeting = EncounterCatalog.All[0];
        form.ShowEncounter(meeting);
        var screen = (EncounterScreen)form.CurrentScreen!;
        screen.ClickForQa(150, 742);
        Pump(4000, () => screen.StateForQa.Dice <= 0);
        var before = (screen.StateForQa, session.Player.Health, session.Player.Gold, session.Player.Inventory.Items.Count);
        Check(before.StateForQa.Open && before.StateForQa.Result.Length > 0, "Yol zarı durmadı");
        Pump(Untouched);
        Check((screen.StateForQa, session.Player.Health, session.Player.Gold, session.Player.Inventory.Items.Count) == before && form.CurrentScreen == screen,
            "Yol zarı kendiliğinden kapandı ya da sonuç yeniden işlendi");
        shot("05-yol-zari-bekliyor");
        Click(form, 400, 742);
        Check(form.CurrentScreen == screen && !screen.StateForQa.Open, "Tek tıklama hem zarı hem sonucu geçti");
        Pump(Untouched);
        Check(form.CurrentScreen == screen && session.Player.Health == before.Health && session.Player.Gold == before.Gold, "Yol sonucu kendiliğinden geçti");
        shot("06-yol-sonucu");
        screen.HandleKey(Keys.Enter);
        Check(form.CurrentScreen is MapScreen, "Yoldan haritaya dönülmedi");
    }

    private static CombatScreen Fight(MainGameForm form, GameSession session, ScriptDice dice, params string[] enemies)
    {
        session.Player.RestoreProgression(6, 0, -1);
        session.Player.RestoreState(session.Player.MaxHealth, 60);
        var hex = session.Map.Tiles.Values.Where(t => t.Biome == Biome.Forest && !t.IsLocked && !t.IsForcedCombat).OrderBy(t => t.Coordinate.DistanceTo(default)).First().Coordinate;
        session.PlaceAt(hex);
        Check(form.StartLocalBattle(new LocalBattle("camp:99", enemies, "", 100, true, _ => { }), dice), "Savaş açılmadı");
        return (CombatScreen)form.CurrentScreen!;
    }

    private static void Holds(CombatScreen fight, string what)
    {
        Pump(9000, () => fight.ReportForQa);
        Check(fight.ReportForQa, what + ": sonuç kartı açılmadı");
        var before = (fight.StateForQa, fight.ReportTextForQa);
        Pump(Untouched);
        Check(fight.ReportForQa && (fight.StateForQa, fight.ReportTextForQa) == before, what + " kendiliğinden geçti");
    }

    // Üç düşman sırayla vurur. Her birinin hasarı kendi kartında bekler, toplamı giden cana eşittir.
    private static void Combat(MainGameForm form, GameSession session, Action<string> shot)
    {
        var dice = new ScriptDice();
        CombatScreen fight = Fight(form, session, dice, "wolf", "dire-boar", "reed-stalker");
        Check(fight.PlayerReadyForQa, "Sıra oyuncuda değil");
        var start = fight.StateForQa;
        dice.Push(15, 2, 19, 2, 18, 3, 17, 1);
        fight.AttackForQa();
        Click(form);
        Check(fight.StateForQa.Dice is > 0 and <= 6 && !fight.ReportForQa, "Dönen savaş zarına tıklamak yalnız zarı durdurmalı");
        Holds(fight, "Oyuncunun vuruşu");
        string mine = fight.ReportTextForQa;
        int dealt = start.Enemy - fight.StateForQa.Enemy;
        Check(dealt > 0 && mine.Contains($"−{dealt} CAN") && mine.Contains(session.Player.Name + " → ") && mine.Contains("Zar 15") && mine.Contains("Hasar d"), "Kartta eksik bilgi: " + mine);
        shot("07-oyuncu-vurdu");

        int health = start.Health;
        for (int i = 0; i < 3; i++)
        {
            Click(form);
            Check(!fight.ReportForQa, "Tıklama kartı kapatmadı");
            Holds(fight, $"{i + 1}. düşmanın vuruşu");
            int lost = health - fight.StateForQa.Health;
            string text = fight.ReportTextForQa;
            Check(lost > 0 && text.Contains($"−{lost} CAN") && text.Contains(" → " + session.Player.Name), $"{i + 1}. hasar kartta yok ({lost}): {text}");
            Check(fight.StateForQa.Turn == start.Turn, "Tur erken ilerledi");
            health = fight.StateForQa.Health;
            shot($"08-dusman-{i + 1}-vurdu");
        }

        // DEVAM'a çift basmak altındaki KAÇ düğmesini açmaz. Yeni etki varsa onun kartı da geçilir.
        Pump(300);
        fight.ClickForQa(684, 765);
        fight.ClickForQa(684, 765);
        Pump(400);
        for (int i = 0; i < 3 && fight.ReportForQa; i++) Click(form);
        Pump(400);
        Check(fight.PlayerReadyForQa, "Çift basış altta kalan düğmeyi açtı ya da sıra oyuncuya dönmedi");
        Check(fight.StateForQa.Turn == start.Turn + 1, "Tur bir kez ilerlemedi");
        shot("09-sira-oyuncuda");
    }

    // Tur başında can götüren zehir ve sersemleme de kendi kartında bekler.
    private static void Bleeding(MainGameForm form, GameSession session, Action<string> shot)
    {
        var dice = new ScriptDice();
        CombatScreen fight = Fight(form, session, dice, "wolf");
        session.Player.StatusEffects.Add(new PoisonEffect(2));
        session.Player.StatusEffects.Add(new StunEffect());
        int before = fight.StateForQa.Health;
        dice.Push(1, 1);
        fight.AttackForQa();
        Holds(fight, "Iskalayan vuruş");
        Check(fight.ReportTextForQa.Contains("ISKA"), "Iska kartta yazmıyor");
        shot("10-iska");
        Click(form);
        Holds(fight, "Düşmanın ıskası");
        Click(form);
        Holds(fight, "Zehir ve sersemleme");
        Check(before - fight.StateForQa.Health == 2 && fight.ReportTextForQa.Contains("−2 CAN") && fight.ReportTextForQa.Contains("Sersemledin"), "Zehir kartı: " + fight.ReportTextForQa);
        shot("11-zehir");
        // Okunaklı yazı daha geniştir, kartın içine o da sığmalı.
        UiTheme.ReadingMode = true;
        shot("11b-zehir-okunakli");
        UiTheme.ReadingMode = false;
    }

    // Hırsızlık, kamp, grup ve sohbet zarları aynı pencereyi kullanır. Muhafızın zarı kendi ekranında durur.
    private static void TalkDice(MainGameForm form, GameSession session, Action<string> shot)
    {
        session.PlaceAt(StoryCatalog.Greenford);
        while (session.Hour != 14) session.AdvanceHours(1);
        form.ShowShop(new VillageLocation("greenford", "Yeşilgeçit"), LocationService.Market);
        ((ShopScreen)form.CurrentScreen!).ShowStealForQa(1);
        ((ShopScreen)form.CurrentScreen!).BuyForQa();
        var law = (JusticeScreen)form.CurrentScreen!;
        law.TestDice = new FixedDiceRoller(3);
        law.ChooseForQa("go");
        Click(form, 400, 640);
        Check(law.DieOpenForQa, "Dönen zara tıklamak pencereyi kapattı");
        Pump(Untouched);
        Check(law.DieOpenForQa, "Söz zarı kendiliğinden kapandı");
        shot("16-soz-zari");
        law.HandleKey(Keys.Enter);
        Check(form.CurrentScreen == law && !law.DieOpenForQa, "Enter söz zarını kapatmadı");

        form.ShowGuardDialogue(new CastleLocation("qa-castle", "Kızılburç Kalesi"), LocationService.WarRoom);
        GameScreen guard = form.CurrentScreen!;
        Click(form, 245, 496);
        Click(form, 600, 250);
        Pump(3000);
        Check(form.CurrentScreen == guard, "Muhafızın cevabı kendiliğinden geçti");
        shot("17-muhafiz-zari");
    }

    // Savunma, kaçış zarı ve kaçarken giden can da haritaya geçmeden önce bekler.
    private static void Flee(MainGameForm form, GameSession session, Action<string> shot)
    {
        var dice = new ScriptDice();
        session.Player.StatusEffects.Clear();
        CombatScreen fight = Fight(form, session, dice, "horned-forest-bear"); // En uzun düşman adı.
        dice.Push(18, 4);
        fight.DefendForQa();
        Holds(fight, "Savunma");
        Check(fight.ReportTextForQa.Contains("AC +2"), "Savunma kartı: " + fight.ReportTextForQa);
        shot("12-savunma");
        Click(form);
        Holds(fight, "Uzun adlı düşmanın vuruşu");
        shot("13-uzun-ad");
        UiTheme.ReadingMode = true;
        shot("13b-uzun-ad-okunakli");
        UiTheme.ReadingMode = false;
        for (int i = 0; i < 4 && !fight.PlayerReadyForQa; i++) { Click(form); Pump(3000, () => fight.ReportForQa || fight.PlayerReadyForQa); }

        int health = fight.StateForQa.Health;
        fight.FleeForQa();
        Pump(4000, () => fight.FleeDieForQa);
        Pump(Untouched);
        Check(form.CurrentScreen == fight && fight.FleeDieForQa && fight.StateForQa.Health == health, "Kaçış zarı kendiliğinden geçti");
        shot("14-kacis-zari");
        fight.HandleKey(Keys.Enter);
        Holds(fight, "Kaçış sonucu");
        int lost = health - fight.StateForQa.Health;
        Check(form.CurrentScreen == fight && lost > 0 && fight.ReportTextForQa.Contains($"−{lost} CAN"), "Kaçarken giden can yazmıyor: " + fight.ReportTextForQa);
        shot("15-kacis-sonucu");
        // Başarısız kaçışta düşmanın serbest vuruşu da kendi kartında durur.
        for (int i = 0; i < 4 && form.CurrentScreen == fight; i++)
        {
            Click(form);
            Pump(9000, () => form.CurrentScreen != fight || fight.ReportForQa);
        }
        Check(form.CurrentScreen is MapScreen, "Kaçış haritaya dönmedi: " + form.CurrentScreen);
    }
}
