using System.Diagnostics;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --perf: tam ekranda yürüyüş, harita, savaş, kamp ve yerleşim karelerinin süresini ölçer. Sonuç perf.txt dosyasına yazılır.
// --perf-battle: yalnız savaşı uzun örnekle ölçer. --perf-parts: karenin parçalarını ayırır.
// --perf-frames: iki sürümde birebir karşılaştırılacak kareleri kaydeder.
internal static class PerfChecks
{
    internal static void Run(MainGameForm form, Func<GameSession> fresh, string folder, string mode = "--perf")
    {
        WorldWeather.Still = false;
        var times = new Dictionary<string, List<double>>();
        void Time(string name, Action action)
        {
            var clock = Stopwatch.StartNew();
            action();
            if (!times.TryGetValue(name, out var list)) times[name] = list = [];
            list.Add(clock.Elapsed.TotalMilliseconds);
        }
        // Oyuncu menüde en az birkaç saniye geçirir, harita o sırada arka planda hazırlanır.
        Thread.Sleep(2500);
        form.ToggleFullscreen();
        Application.DoEvents();
        using var canvas = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
        void Paint(string name) => Time(name, () => form.CurrentScreen!.DrawToBitmap(canvas, new(Point.Empty, canvas.Size)));
        GameSession Start(Season season, Sky? sky = null)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Flags["social:seed"] = "7";
            s.Flags["world:day"] = ((int)season * WorldWeather.SeasonDays + 5).ToString();
            s.Flags["world:hour"] = "9";
            if (sky is not null) s.Weather.Script = (_, _) => sky;
            foreach (var tile in s.Map.Tiles.Values) tile.IsDangerous = false;
            form.UseSessionForQa(s);
            return s;
        }

        if (mode != "--perf") { Battle(form, Start, folder, mode); return; }
        foreach (var season in new[] { Season.Spring, Season.Winter })
        {
            var s = Start(season);
            string tag = WorldWeather.Name(season);
            Time($"{tag} · harita açılışı", form.ShowMap);
            Paint($"{tag} · harita ilk kare");
            for (int i = 0; i < 20; i++) Paint($"{tag} · harita karesi");
            var map = (MapScreen)form.CurrentScreen!;
            map.MeasureWalkForQa(s.Living.TownAtForQa("port"), (name, action) => Time($"{tag} · {name}", action), () => Paint($"{tag} · yürürken kare"));
            Time($"{tag} · kayıt", form.Autosave);
        }
        foreach (var sky in new[] { Sky.Clear, Sky.Rain, Sky.Downpour, Sky.Fog, Sky.Blizzard, Sky.Sandstorm })
        {
            var s = Start(sky.Cold ? Season.Winter : Season.Autumn, sky);
            var hex = s.Map.Tiles.Values.First(t => t.Biome == Biome.Plains && !t.IsLocked && !t.IsForcedCombat && WorldWeather.ClimateOf(t.Coordinate) == Climate.Plains).Coordinate;
            s.PlaceAt(hex);
            Time("savaş açılışı", () => form.ShowCombat(s.Map.Get(hex)!));
            Paint($"savaş ilk kare · {sky.Name}");
            for (int i = 0; i < 15; i++) Paint($"savaş karesi · {sky.Name}");
            Time("kamp açılışı", form.ShowCamp);
            Paint($"kamp ilk kare · {sky.Name}");
            for (int i = 0; i < 10; i++) Paint($"kamp karesi · {sky.Name}");
            s.PlaceAt(s.Living.TownAtForQa("windmill"));
            form.ShowMap();
            Time("yerleşim açılışı", () => form.CurrentScreen!.HandleKey(Keys.M));
            Paint($"yerleşim ilk kare · {sky.Name}");
            for (int i = 0; i < 15; i++) Paint($"yerleşim karesi · {sky.Name}");
        }
        File.WriteAllLines(Path.Combine(folder, "perf.txt"), new[] { $"{canvas.Width}x{canvas.Height} · ortanca / %95 / en uzun (ms) · adet" }.Concat(times.Select(x =>
        {
            var sorted = x.Value.Order().ToArray();
            return $"{x.Key,-42}{sorted[sorted.Length / 2],8:0.0}{sorted[(int)(sorted.Length * .95)],8:0.0}{sorted[^1],8:0.0}{sorted.Length,7}";
        })));
    }

    // Isınma karelerinden sonra her havada iki uzun örnek: ekranın her isteyişte yeniden çizdiği kare ve pencereye gerçek boyama.
    private const int Warm = 15, Long = 60, PartRuns = 25;
    private static void Battle(MainGameForm form, Func<Season, Sky?, GameSession> start, string folder, string mode)
    {
        // Satır satır yazılır ki yarıda kalan ölçümün nerede durduğu görünsün.
        void Line(string text) => File.AppendAllText(Path.Combine(folder, mode[2..] + ".txt"), text + Environment.NewLine);
        using var canvas = new Bitmap(form.ClientSize.Width, form.ClientSize.Height);
        static double[] Sample(int count, Action before, Action action)
        {
            var clock = new Stopwatch();
            var result = new double[count];
            for (int i = 0; i < count; i++)
            {
                before();
                if (i % 8 == 0) Application.DoEvents(); // İleti işlemeyen pencereyi Windows donmuş sayıp kapatır.
                clock.Restart();
                action();
                result[i] = clock.Elapsed.TotalMilliseconds;
            }
            return result;
        }
        void Add(string name, double[] values)
        {
            var sorted = values.Order().ToArray();
            Line($"{name,-46}{sorted[sorted.Length / 2],8:0.00}{sorted[(int)(sorted.Length * .95)],8:0.00}{sorted[^1],8:0.00}{sorted.Length,7}");
        }
        Line($"{canvas.Width}x{canvas.Height} · ortanca / %95 / en uzun (ms) · adet · ısınma {Warm} kare");

        CombatScreen Fight(Sky sky, Biome biome, string[] foes, int hurt = 0, string[]? friends = null, int dice = 5)
        {
            var s = start(sky.Cold ? Season.Winter : Season.Autumn, sky);
            s.Player.RestoreProgression(6, 0, -1);
            if (s.Player.Inventory.Items.Count == 0) ItemCatalog.GiveStartingKit(s.Player);
            foreach (string id in friends ?? []) s.Companions.JoinForTest(id);
            foreach (var x in s.Companions.Fellowship) x.Body.RestoreState(x.Body.MaxHealth, 0);
            s.Player.RestoreState(Math.Max(1, s.Player.MaxHealth * (4 - hurt) / 4), 0);
            s.PlaceAt(s.Map.Tiles.Values.Where(t => t.Biome == biome && WorldWeather.ClimateOf(t.Coordinate) != Climate.None && !t.IsForcedCombat && !t.IsLocked).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate);
            if (!form.StartLocalBattle(new LocalBattle("camp:99", foes, "", 100, true, _ => { }), new DiceRoller(new Random(dice)))) throw new InvalidOperationException("Savaş açılmadı");
            return (CombatScreen)form.CurrentScreen!;
        }
        var skies = new[] { (Sky.Clear, Biome.Plains), (Sky.Rain, Biome.Plains), (Sky.Downpour, Biome.Plains), (Sky.Fog, Biome.Swamp), (Sky.Blizzard, Biome.Mountain), (Sky.Sandstorm, Biome.Desert) };
        string[] lone = ["highway-bandit"], gang = ["highway-bandit", "highway-bandit", "highway-bandit"];
        string[] both = [CompanionCatalog.Edda, CompanionCatalog.Yurien];

        if (mode == "--perf-battle")
        foreach (var (sky, biome) in skies)
        foreach (bool crowd in sky == Sky.Clear || sky == Sky.Blizzard ? new[] { false, true } : [false])
        {
            string tag = $"{sky.Name} · {(crowd ? "kalabalık" : "teke tek")}";
            CombatScreen Open(int dice) => Fight(sky, biome, crowd ? gang : lone, 0, crowd ? both : null, dice);
            var screen = Open(5);
            screen.SettleForQa();
            void Paint() => screen.DrawToBitmap(canvas, new(Point.Empty, canvas.Size));
            Sample(Warm, () => { }, Paint);
            Add(tag + " · duran sahne", Sample(Long, () => { }, Paint));
            Add(tag + " · pencereye boyama", Sample(Long / 2, () => { }, screen.Refresh));
            // Her karede bir animasyon adımı. Gerçek oyunda adım 90 ms sürer, burada yalnız çizim süresi ölçülür.
            int next = 6;
            Add(tag + " · vuruş ilerlerken", Sample(Long, () =>
            {
                if (screen.AdvanceForQa()) return;
                if (next > 12) throw new InvalidOperationException($"{tag}: savaş ilerlemiyor · {screen.StuckForQa}");
                screen = Open(next++);
            }, Paint));
        }

        if (mode == "--perf-parts")
        foreach (var (sky, biome) in skies)
        {
            var screen = Fight(sky, biome, lone);
            screen.SettleForQa();
            using var logical = new Bitmap(800, 800, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using var g = Graphics.FromImage(logical);
            var parts = new Dictionary<string, List<double>>();
            for (int i = 0; i < PartRuns + 5; i++)
            {
                void Time(string name, Action action)
                {
                    var clock = Stopwatch.StartNew();
                    action();
                    if (i < 5) return;
                    if (!parts.TryGetValue(name, out var list)) parts[name] = list = [];
                    list.Add(clock.Elapsed.TotalMilliseconds);
                }
                screen.PartsForQa(g, Time);
                if (i % 8 == 0) Application.DoEvents();
                Time("tuvalin tamamı", screen.DrawCanvasForQa);
                using var output = Graphics.FromImage(canvas);
                Time("tuvali pencereye büyütme", () => screen.PresentForQa(output));
            }
            foreach (var (name, values) in parts) Add($"{sky.Name} · {name}", [.. values]);
        }
        if (mode != "--perf-frames") return;

        // Aynı an, aynı sayaç. İki sürümün kareleri piksel piksel karşılaştırılır.
        string frames = Path.Combine(folder, "kareler");
        Directory.CreateDirectory(frames);
        foreach (bool reading in new[] { false, true })
        foreach (var (sky, biome) in skies)
        for (int hurt = 0; hurt < 4; hurt++)
        {
            if (reading && hurt != 1) continue;
            var screen = Fight(sky, biome, hurt % 2 == 0 ? lone : gang, hurt, hurt == 3 ? both : null);
            screen.SettleForQa();
            UiTheme.ReadingMode = reading;
            for (int step = 0; step < 8; step++)
            {
                screen.FreezeForQa(1000 + step * 7, step * 5);
                Application.DoEvents();
                screen.DrawToBitmap(canvas, new(Point.Empty, canvas.Size));
                canvas.Save(Path.Combine(frames, $"{sky.Id}-{(reading ? "okunakli-" : "")}{hurt}-{step:00}.png"));
                for (int i = 0; i < 9; i++) if (!screen.AdvanceForQa()) break;
                if (screen.IsDisposed) break;
            }
            UiTheme.ReadingMode = false;
        }
    }
}
