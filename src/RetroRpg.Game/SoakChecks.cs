using System.Diagnostics;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --soak: oyunu rastgele tıklama ve tuşlarla oynar. Çökmeyi, kapanmış ekrana dokunmayı, bozuk kaydı ve kilitlenen ekranı arar.
// Klasör adının sonundaki sayı tohumdur, aynı sayı aynı oyunu oynar: --soak C:\cikti\soak-7
internal static class SoakChecks
{
    private const int Seconds = 55, StuckSeconds = 14;
    private static readonly string[] Classes = ["champion", "life-cleric", "totem-warrior", "evocation", "hunter"];
    // Bunlar oyunu kapatır ya da pencereyi değiştirir.
    private static readonly string[] Avoid = ["ÇIKIŞ", "TAM EKRAN", "KÜÇÜLT", "BÜYÜT"];
    private static readonly Keys[] Presses = [Keys.Enter, Keys.Enter, Keys.Enter, Keys.Space, Keys.Escape, Keys.Up, Keys.Down, Keys.Left, Keys.Right,
        Keys.E, Keys.K, Keys.M, Keys.J, Keys.I, Keys.C, Keys.F, Keys.H, Keys.B, Keys.T, Keys.G, Keys.N, Keys.D, Keys.D1, Keys.D2, Keys.D3, Keys.D4, Keys.D5];

    internal static void Run(MainGameForm form, string folder)
    {
        int seed = int.TryParse(folder.Split('-')[^1], out int number) ? number : 1;
        var random = new Random(seed);
        var trail = new Queue<string>();
        var visits = new SortedDictionary<string, int>();
        Exception? broken = null;
        Application.ThreadException += (_, e) => broken ??= e.Exception;
        Start(form, random, seed);

        var clock = Stopwatch.StartNew();
        double changed = 0, jump = 6;
        string last = "";
        int actions = 0;
        try
        {
            while (clock.Elapsed.TotalSeconds < Seconds)
            {
                // Rastgele basışlar hep aynı ekranda dolanmasın diye oyun birkaç saniyede bir başka bir yere taşınır.
                if (clock.Elapsed.TotalSeconds > jump && form.Session is { } session && form.CurrentScreen is not (CreationScreen or MainMenuScreen or SaveSlotsScreen))
                {
                    jump = clock.Elapsed.TotalSeconds + 3 + random.Next(6);
                    trail.Enqueue($"{clock.Elapsed.TotalSeconds:0.0} GEÇİŞ: {Jump(form, session, random)}");
                }
                GameScreen screen = form.CurrentScreen!;
                visits[screen.GetType().Name] = visits.GetValueOrDefault(screen.GetType().Name) + 1;
                string action = Act(screen, random);
                actions++;
                if (form.IsDisposed) break; // Oyuncu ÇIKIŞ dedi.
                trail.Enqueue($"{clock.Elapsed.TotalSeconds:0.0} {screen.GetType().Name}: {action}");
                if (trail.Count > 40) trail.Dequeue();
                Application.DoEvents();
                Thread.Sleep(random.Next(1, 12));
                Application.DoEvents();
                if (broken is not null) throw new InvalidOperationException("Zamanlayıcı ya da çizim hatası", broken);
                Inspect(form, random);

                string now = Signature(form);
                if (now != last) (last, changed) = (now, clock.Elapsed.TotalSeconds);
                else if (clock.Elapsed.TotalSeconds - changed > StuckSeconds)
                    throw new InvalidOperationException($"Ekran {StuckSeconds} saniyedir hiçbir basışa cevap vermiyor: {now}");
            }
        }
        catch (Exception e)
        {
            File.WriteAllText(Path.Combine(folder, "failure.log"), $"Tohum {seed}, {actions}. hamle\n{e}\n\nSon hamleler:\n{string.Join("\n", trail)}");
            Environment.ExitCode = 1;
        }
        File.WriteAllLines(Path.Combine(folder, "soak.txt"), visits.Select(x => $"{x.Key} {x.Value}").Prepend($"{actions} hamle, gün {form.Session?.Day}"));
    }

    // Tek sayılı tohumlar yeni oyundan, çift sayılılar gelişmiş bir karakterle rastgele bir yerden başlar.
    private static void Start(MainGameForm form, Random random, int seed)
    {
        CombatAudio.SuppressPlayback = true;
        WorldWeather.Still = false;
        if (seed % 2 == 1) { form.ShowMainMenu(); return; }
        var races = RaceCatalog.All;
        var player = new PlayerCharacter("Gezgin", random.Next(2) == 0 ? Gender.Female : Gender.Male, races[random.Next(races.Count)],
            ClassCatalog.FindSubclass(Classes[random.Next(Classes.Length)]), BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats()) { Gold = 400 };
        var session = new GameSession(player);
        StoryDirector.Finish(session, StoryCatalog.Find(StoryCatalog.PrologueId)!);
        session.Story.ActiveNodeId = null;
        player.RestoreProgression(5, 0, -1);
        player.RestoreState(player.MaxHealth, player.Gold);
        session.AdvanceHours(random.Next(24 * 56));
        string[] towns = [.. session.Map.Tiles.Keys.Select(session.Living.TownAt).Where(x => x != "").Distinct()];
        string town = towns[random.Next(towns.Length)];
        session.PlaceAt(session.Map.Tiles.Keys.First(x => session.Living.TownAt(x) == town));
        form.StartGame(session);
    }

    private static string Jump(MainGameForm form, GameSession session, Random random)
    {
        var player = session.Player;
        player.RestoreState(player.MaxHealth, Math.Max(player.Gold, 300));
        T Any<T>(IEnumerable<T> items) { var list = items.ToArray(); return list[random.Next(list.Length)]; }
        string town = Any(session.Map.Tiles.Keys.Select(session.Living.TownAt).Where(x => x != "").Distinct());
        // Yalnız yolun geçtiği yerler. Oyuncu başka bir altıgende duramaz.
        var roads = RoadNetwork.World;
        var wild = Any(session.Map.Tiles.Values.Where(t => !t.IsLocked && !t.IsForcedCombat && session.Living.TownAt(t.Coordinate) == ""
            && roads.Area(roads.Stop(t.Coordinate, session.Map), session.Map) == t.Coordinate));
        void ToTown() => session.PlaceAt(session.Map.Tiles.Keys.First(x => session.Living.TownAt(x) == town));
        WorldLocation Place() => WorldLocationCatalog.FindAt(session.Map.Get(session.CurrentHex)!) ?? new TownLocation("greenford", "Yeşilgeçit");
        if (session.Justice.Jail is not null) { form.ShowMap(); return "hücre"; }
        string friends = Gather(session, random);
        switch (random.Next(17))
        {
            // Yoldaşlarla savaş, sayfa ve bekleyen sahne. Kimlerin yanında olduğu her geçişte rastgele değişir.
            case 13: case 14: case 15:
                session.PlaceAt(wild.Coordinate);
                bool spotted = random.Next(4) == 0;
                form.ShowCombat(wild, ambush: spotted);
                return $"grup savaşı {wild.Biome} [{friends}]";
            case 16:
                form.ShowMap();
                if (form.CurrentScreen is MapScreen && session.Companions.Any) form.ShowCompanions();
                return $"yoldaşlar [{friends}]";
            case 0: case 1: case 2:
                session.PlaceAt(wild.Coordinate);
                bool ambush = random.Next(3) == 0;
                form.ShowCombat(wild, ambush: ambush);
                return $"savaş {wild.Biome} pusu={ambush}";
            case 3: ToTown(); form.ShowLocation(Place()); return "yerleşim " + town;
            case 4: ToTown(); form.ShowInn(Place()); return "han " + town;
            case 5: ToTown(); form.ShowShop(Place(), random.Next(2) == 0 ? LocationService.Market : LocationService.Blacksmith); return "dükkân " + town;
            case 6: ToTown(); form.ShowResidents(town); return "halk " + town;
            case 7: ToTown(); form.ShowLaw(town, form.ShowMap); return "yasa " + town;
            case 8: session.PlaceAt(wild.Coordinate); form.ShowCamp(); return "kamp " + wild.Biome;
            case 9:
                var story = Any(StoryCatalog.All.Where(x => x is not EndingStoryEvent && (!NeedsQuest(x) || x.CanTrigger(session))));
                form.ShowStory(story);
                return "hikâye " + story.Id;
            case 10: case 11:
                // Gizli hikâyelerin rastgele bir anı: kaç yankı duyulmuşsa ona göre bir oda, defter ya da ejderha.
                session.Story.Flags["archive:source"] = random.Next(2) == 0 ? "archive" : "officer";
                int heard = random.Next(1, 12);
                foreach (int number in Enumerable.Range(1, heard)) session.Story.SetFlag("echo:heard:" + number);
                foreach (var clue in Echoes.Clues.Where(x => x.Echo <= heard + random.Next(2))) session.Story.SetFlag("echo:clue:" + clue.Id);
                if (heard >= 9 && random.Next(2) == 0) Echoes.OpenPath(session.Story);
                foreach (var rumor in Dragons.Rumors.Where(_ => random.Next(2) == 0)) Dragons.Hear(session, rumor);
                var hidden = Any(RoomAtlas.Sites.Where(x => session.Map.Get(x.Hex) is { IsLocked: false } && x.Rooms.Any(r => r.Open(session.Story))));
                session.PlaceAt(hidden.Hex);
                form.ShowMap();
                form.ShowRooms(Any(hidden.Rooms.Where(r => r.Open(session.Story))).Id);
                if (random.Next(2) == 0) form.Cover(new EvidenceScreen(form, session));
                return $"gizli Y{heard} {hidden.Name}";
            default: ToTown(); form.ShowMap(); return "harita " + town;
        }
    }

    // Yoldaşların hâlini karıştırır: katılma, bekleme, yara, güven, küslük. Ölen ve giden öyle kalır.
    private static string Gather(GameSession session, Random random)
    {
        foreach (var c in session.Companions.All)
        {
            if (random.Next(3) == 0) session.Companions.JoinForTest(c.Id);
            if (!c.Around) continue;
            if (random.Next(4) == 0) session.Companions.Bench(c); else session.Companions.Walk(c);
            if (random.Next(5) == 0) c.Body.Injuries.Hurt((BodyPart)random.Next(4), random.Next(2) == 0, "Kurt");
            if (random.Next(3) == 0) c.SetTrustForQa(random.Next(101));
            c.Auto = random.Next(2) == 0;
            c.Rear = random.Next(2) == 0;
            c.Body.Heal(random.Next(30));
            Companions.GetUp(c.Body, "Kurt"); // Geçiş savaşı yarıda bıraktıysa düşen orada kalmasın.
        }
        if (random.Next(8) == 0) session.Companions.Quarrel();
        return string.Join(", ", session.Companions.Fellowship.Select(x => $"{x.Id}:{x.State}"));
    }

    // Ayna düzeneği ile dört bölgenin kapanışı, görevi oynanmadan açılamaz. Oyunda da koşula bağlıdır, testte denenir.
    private static bool NeedsQuest(StoryEvent story) => story is MirrorBoard || new[] { "pine-", "post-", "lamp-", "ford-" }.Any(story.Id.StartsWith);

    private static string Act(GameScreen screen, Random random)
    {
        int dice = random.Next(100);
        var buttons = screen.ButtonsForQa.Where(x => !Avoid.Any(x.Text.StartsWith)).ToArray();
        // Ana menüye dönmek seyrek olsun, yoksa oyun ilerlemez.
        if (random.Next(12) != 0) buttons = [.. buttons.Where(x => x.Text is not ("ANA MENÜ" or "GERİ" or "UZAKLAŞ"))];
        if (dice < 62 && buttons.Length > 0)
        {
            var button = buttons[random.Next(buttons.Length)];
            for (int i = 0; i < 30; i++)
            {
                Point point = i == 0 ? new(button.Bounds.X + button.Bounds.Width / 2, button.Bounds.Y + button.Bounds.Height / 2)
                    : new(random.Next(button.Bounds.Left, button.Bounds.Right), random.Next(button.Bounds.Top, button.Bounds.Bottom));
                if (!button.Contains(point)) continue;
                Click(screen, point);
                return "düğme " + button.Text.Replace('\n', ' ');
            }
        }
        if (dice < 85)
        {
            Keys key = Presses[random.Next(Presses.Length)];
            screen.HandleKey(key);
            return "tuş " + key;
        }
        var spot = new Point(random.Next(800), random.Next(800));
        Click(screen, spot);
        return $"tıklama {spot.X},{spot.Y}";
    }

    // Rastgele oyuncu pencereyi büyütmüş olabilir.
    private static void Click(GameScreen screen, Point logical)
    {
        Point point = screen.OnWindowForQa(logical);
        screen.ClickForQa(point.X, point.Y);
    }

    private static void Inspect(MainGameForm form, Random random)
    {
        GameScreen screen = form.CurrentScreen!;
        if (screen.IsDisposed) throw new InvalidOperationException("Kapanmış ekran hâlâ açık sayılıyor");
        if (form.Session is not { } session) return;
        var player = session.Player;
        if (player.Gold < 0 || player.Health > player.MaxHealth) throw new InvalidOperationException($"Altın {player.Gold}, can {player.Health}/{player.MaxHealth}");
        var friends = session.Companions;
        if (friends.Party.Count > CompanionCatalog.MostActive || friends.Party.Distinct().Count() != friends.Party.Count || friends.All.Any(c => c.Body.Health > c.Body.MaxHealth || !c.Around && c.Given.Count > 0))
            throw new InvalidOperationException("Yoldaş durumu bozuk: " + string.Join(", ", friends.All.Select(c => $"{c.Id} {c.State} {c.Body.Health}/{c.Body.MaxHealth}")));
        if (screen is not CombatScreen && friends.Fellowship.Any(c => !c.Body.IsAlive)) throw new InvalidOperationException("Savaş dışında yerde kalan yoldaş var");
        if (random.Next(25) != 0 || screen is not (MapScreen { Traveling: false } or SettlementScreen or InnScreen or CampScreen)) return;
        // Sırasız açılan hikâye oyuncuyu kilitli kuleye taşıyabilir. Gerçek oyunda orada kayıt olmaz.
        if (session.Map.Get(session.CurrentHex) is not { IsLocked: false }) return;
        // Kaydedip yüklemek hiçbir şeyi değiştirmemeli.
        var copy = GameSession.FromSaveData(session.ToSaveData());
        if (string.Join(";", copy.Companions.All.Select(c => $"{c.State}{c.Trust}{c.Body.Health}{c.Body.PowerPoints}{c.Given.Count}{c.AtRisk}")) !=
            string.Join(";", friends.All.Select(c => $"{c.State}{c.Trust}{c.Body.Health}{c.Body.PowerPoints}{c.Given.Count}{c.AtRisk}")))
            throw new InvalidOperationException("Kayıt yoldaşları değiştirdi");
        if (copy.TotalHours != session.TotalHours || copy.CurrentHex != session.CurrentHex || copy.RoadNode != session.RoadNode || copy.Player.Gold != player.Gold
            || copy.Player.Health != player.Health || copy.Player.Inventory.Items.Count != player.Inventory.Items.Count)
            throw new InvalidOperationException($"Kayıt farklı yüklendi: saat {session.TotalHours}/{copy.TotalHours}, yer {session.CurrentHex}/{copy.CurrentHex}, nokta {session.RoadNode}/{copy.RoadNode}, altın {player.Gold}/{copy.Player.Gold}, can {player.Health}/{copy.Player.Health}");
    }

    private static string Signature(MainGameForm form) =>
        form.CurrentScreen!.GetType().Name + " · " + form.Session?.TotalHours + " · " + form.Session?.RoadNode + " · " + form.Session?.Player.Health + " · " + form.Session?.Flags.Count
        + " · " + string.Join(", ", form.CurrentScreen.ButtonsForQa.Select(x => x.Text));
}
