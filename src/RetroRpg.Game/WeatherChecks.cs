using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --weather: aynı kayıt ve kamerayla dört mevsim, kapanan kesimler, bekleme, yolda kesilme, buz geçidi, yerleşimler, kamp, pazar ve savaş.
internal static class WeatherChecks
{
    private const int SeasonHours = WorldWeather.SeasonDays * 24;
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }

    // battle: --weather-battle yalnız kamp, pazar ve savaşı çeker. İki parça yan yana koşabilir.
    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot, bool battle)
    {
        WorldWeather.Still = false;
        // Dağ Geçidi ve kule kapısı açılmış ya da prologu yeni bitmiş bir kayıt, istenen mevsimin istenen saatinde.
        GameSession Start(Season season, int day = 5, int hour = 12, Func<Climate, int, Sky?>? sky = null)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Flags["social:seed"] = "7";
            Move(s, season, day, hour);
            s.Weather.Script = sky ?? ((_, _) => Sky.Clear);
            foreach (var tile in s.Map.Tiles.Values) tile.IsDangerous = false;
            form.UseSessionForQa(s);
            return s;
        }
        static void Move(GameSession s, Season season, int day, int hour)
        {
            s.Flags["world:day"] = ((int)season * WorldWeather.SeasonDays + day).ToString();
            s.Flags["world:hour"] = hour.ToString();
            Check(s.Weather.Now == season && s.Weather.Today == day, "Takvim kurulmadı");
        }
        MapScreen Map() { form.ShowMap(); return (MapScreen)form.CurrentScreen!; }
        static Func<Climate, int, Sky?> Everywhere(Sky sky) => (_, _) => sky;
        var roads = RoadNetwork.World;
        int[] Nodes(RoadSection section) => Enumerable.Range(0, roads.Count).Where(i => roads.Section(i) == section).ToArray();
        int[] Ends(RoadSection section) => Nodes(section).SelectMany(roads.Neighbors).Where(i => roads.Section(i) != section).Distinct().ToArray();

        if (battle) { Battles(); return; }

        // 1) Aynı kayıt, aynı kamera, dört mevsim.
        var year = Start(Season.Spring);
        foreach (var (name, hex) in new[] { ("ova", StoryCatalog.Greenford), ("buzul", year.Living.TownAtForQa("glacier")), ("cam", year.Living.TownAtForQa("frost")),
            ("orman", year.Living.TownAtForQa("birch")), ("kok", StoryCatalog.RootSite), ("col", year.Living.TownAtForQa("amber")), ("kiyi", year.Living.TownAtForQa("port")) })
        foreach (var season in Enum.GetValues<Season>())
        {
            Move(year, season, 5, 12);
            var map = Map();
            map.FocusHex(hex);
            shot($"01-{name}-{(int)season + 1}");
        }

        // Mevsim haritası bir kez boyanır, sonraki çizimler hazır görüntüyü kullanır.
        {
            Start(Season.Winter);
            var clock = System.Diagnostics.Stopwatch.StartNew();
            Map(); shot("01-sure");
            long first = clock.ElapsedMilliseconds;
            clock.Restart(); shot("01-sure");
            Check(first < 2500 && clock.ElapsedMilliseconds < 900, $"Mevsim haritası yavaş: {first} ms, sonra {clock.ElapsedMilliseconds} ms");
            UiTheme.ScreenName = $"sure {first}/{clock.ElapsedMilliseconds}";
        }

        // 2) Bütün levhaların yanında hava varken hiçbir levha başka levhanın tıklama yerine binmemeli.
        foreach (var sky in new[] { Sky.Blizzard, Sky.Sandstorm })
        {
            Start(Season.Winter, sky: Everywhere(sky));
            Map().CheckLabelsForQa();
        }

        // 3) Havanın kapattığı her kesim: harita izi, rota kartı, bekleme ve açılma.
        foreach (var road in WorldWeather.Weak)
        {
            string id = "02-" + road.Section.ToString().ToLowerInvariant();
            var s = Start(road.Closing.Cold ? Season.Winter : Season.Autumn);
            var ends = Ends(road.Section);
            // Dağ Geçidi hikâyeyle açılır. Kilitli uç başlangıç olarak kullanılmaz.
            if (roads.Blocked(ends[0], s.Map)) Array.Reverse(ends);
            bool locked = roads.Blocked(ends[1], s.Map);
            s.PlaceAt(roads.Area(ends[0], s.Map));
            foreach (int step in roads.FindPath(s.RoadNode, ends[0], s.Map).Skip(1)) Check(s.StepOnRoad(step), id + " başlangıç");
            int middle = Nodes(road.Section)[Nodes(road.Section).Length / 2];
            var map = Map(); map.FocusNodeForQa(middle); shot(id + "-acik");
            int from = s.TotalHours;
            s.Weather.Script = (c, h) => c == road.Climate && h < from + 4 ? road.Closing : Sky.Clear;
            map = Map(); map.FocusNodeForQa(middle);
            map.PickForQa(locked ? middle : ends[1]);
            var plan = map.PlanForQa!;
            Check(!map.Traveling && plan.Closure is not null && !plan.Route.Any(i => roads.Section(i) == road.Section), id + " önizlemesiz yola çıktı");
            shot(id + "-kapali");
            if (plan.Wait > 0)
            {
                map.WaitForQa();
                Check(s.TotalHours == from + plan.Wait && !s.Map.Roads.IsClosed(road.Section) && map.PlanForQa!.Closure is null, id + " bekleyince açılmadı");
                shot(id + "-beklendi");
            }
        }

        // 4) Yürürken kapanan yol: son güvenli noktada durur, nedenini yazar, yeni rota çizer. Yolculuk yine tamamlanır.
        {
            var s = Start(Season.Autumn);
            var road = WorldWeather.WeakRoad(RoadSection.CoastRoad)!;
            var target = s.Living.TownAtForQa("port");
            int port = roads.Stop(target, s.Map);
            // Kesimin limana uzak ucundan biraz geride başla.
            int near = Ends(road.Section).First(e => roads.FindPath(e, port, s.Map).Any(i => roads.Section(i) == road.Section));
            var back = roads.FindPath(near, roads.Stop(StoryCatalog.Greenford), s.Map);
            s.PlaceAt(roads.Area(back[60], s.Map));
            var map = Map();
            map.PreviewForQa(target);
            Check(map.PlanForQa!.Route.Any(i => roads.Section(i) == road.Section), "Kıyı yolu bu rotada değil");
            int before = s.TotalHours;
            // Önizlemede beklenmeyen rüzgâr, yola çıkınca başlar.
            s.Weather.Script = (c, h) => c == road.Climate && s.TotalHours > before ? road.Closing : Sky.Clear;
            map.GoForQa();
            Check(!map.Traveling && roads.Section(s.RoadNode) == RoadSection.None && s.CurrentHex != target, "Kapanan yolda durulmadı");
            Check(map.PlanForQa is { Closure: not null, Route.Count: > 0 } again && !again.Route.Any(i => roads.Section(i) == road.Section), "Yeni rota çıkmadı");
            shot("03-yolda-kapandi");
            map.GoForQa();
            Check(s.CurrentHex == target, "Dolanan yolculuk bitmedi");
            shot("03-vardi");
        }

        // 5) Buz geçidi: sağlam, incelen ve kapalı. Üstünde kamp kurulmaz.
        {
            var line = roads.Route(RoadSection.FrozenFall);
            foreach (var (name, season, day) in new[] { ("kapali", Season.Autumn, 10), ("saglam", Season.Winter, 5), ("ince", Season.Winter, 13) })
            {
                var s = Start(season, day);
                s.PlaceAt(roads.Area(line[0], s.Map));
                foreach (int step in roads.FindPath(s.RoadNode, line[0], s.Map).Skip(1)) s.StepOnRoad(step);
                var map = Map(); map.FocusNodeForQa(line[line.Count / 2]);
                map.PreviewNodeForQa(line[^1]);
                Check(map.PlanForQa!.Route.Any(roads.OnIce) == (name != "kapali"), "Buz " + name);
                shot("04-buz-" + name);
                if (name != "saglam") continue;
                foreach (int step in line.Skip(1).Take(line.Count / 2)) Check(s.StepOnRoad(step), "Buza adım");
                map = Map(); map.HandleKey(Keys.K);
                Check(form.CurrentScreen is MapScreen, "Buzun üstünde kamp açıldı");
                shot("04-buz-ustunde");
            }
        }

        // 6) Yanan orman yağmurda ve kışın yanık kalır. Kule girişi kışın da gizlidir.
        {
            var s = Start(Season.Autumn, sky: Everywhere(Sky.Rain));
            s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Burn);
            foreach (var season in new[] { Season.Summer, Season.Autumn, Season.Winter })
            {
                Move(s, season, 6, 12);
                var burnt = Nodes(RoadSection.RootForest);
                Map().FocusNodeForQa(burnt[burnt.Length / 2]);
                shot($"05-yanik-{(int)season + 1}");
            }
            foreach (var season in Enum.GetValues<Season>())
            {
                Move(s, season, 6, 12);
                var map = Map(); map.FocusHex(HexMap.EyeTower);
                map.PreviewRouteForQa(HexMap.EyeTower);
                Check(map.PlanForQa!.Route.Count == 0, "Kapalı kuleye rota çıktı");
                if (season is Season.Spring or Season.Winter) shot($"05-kule-{(int)season + 1}");
            }
        }

        // 7) Yerleşimler. Aynı kare: sonbahar, kış ve bölgenin ağır havası.
        var storms = new Dictionary<Climate, Sky>
        {
            [Climate.Plains] = Sky.Downpour, [Climate.Wetland] = Sky.Fog, [Climate.Coast] = Sky.Gale, [Climate.Desert] = Sky.Sandstorm,
            [Climate.North] = Sky.Blizzard, [Climate.Pines] = Sky.Snow, [Climate.Ash] = Sky.Ash, [Climate.None] = Sky.Clear
        };
        foreach (string town in new[] { "greenford", "citadel", "windmill", "birch", "weir", "reeds", "roots", "port", "coral", "bay", "amber", "salt", "aqueduct", "glacier", "frost", "ash", "lantern", "slate" })
        {
            var climate = WorldWeather.ClimateOf(town);
            foreach (var (name, season, sky) in new[] { ("ilkbahar", Season.Spring, Sky.Clear), ("yaz", Season.Summer, Sky.Clear), ("sonbahar", Season.Autumn, Sky.Clear), ("kis", Season.Winter, Sky.Clear), ("hava", climate is Climate.North or Climate.Pines ? Season.Winter : Season.Autumn, storms[climate]) })
            {
                var s = Start(season, sky: Everywhere(sky));
                s.PlaceAt(town == "greenford" ? StoryCatalog.Greenford : s.Living.TownAtForQa(town));
                if (town == "greenford") form.ShowLocation(WorldLocationCatalog.FindAt(s.Map.Get(s.CurrentHex)!)!);
                else { form.ShowMap(); form.CurrentScreen!.HandleKey(Keys.M); }
                if (form.CurrentScreen is RegionalScreen regional) regional.PreviewTick = 75;
                Check(form.CurrentScreen is not MapScreen, "Yerleşim açılmadı: " + town);
                shot($"06-{town}-{name}");
            }
        }

        // Havası olan hücre. Maden kovuğu bilerek havasız denenir.
        static bool Open(HexTile tile) => tile.Biome == Biome.Underground || WorldWeather.ClimateOf(tile.Coordinate) != Climate.None;
        void Battles()
        {
            // 8) Kamp: her havada ateşsiz, ateş sayfası ve ateşli hâli.
            foreach (var (sky, biome) in new[] { (Sky.Rain, Biome.Plains), (Sky.Downpour, Biome.Forest), (Sky.Fog, Biome.Swamp), (Sky.Snow, Biome.Snow), (Sky.Blizzard, Biome.Mountain), (Sky.Sandstorm, Biome.Desert),
                (Sky.Gale, Biome.Tropical), (Sky.Heat, Biome.Desert), (Sky.Ash, Biome.Volcanic), (Sky.Mud, Biome.Plains), (Sky.Blizzard, Biome.Underground) })
            {
                var s = Start(sky.Cold ? Season.Winter : Season.Autumn, hour: 20, sky: Everywhere(sky));
                var hex = s.Map.Tiles.Values.Where(t => t.Biome == biome && Open(t) && !t.IsForcedCombat && !t.IsPermanentObstacle && t.Region == null && WorldLocationCatalog.FindAt(t) == null && !FrontierRegion.IsOpenWater(t.Coordinate)
                    && StoryDirector.EventOnSearch(s, t.Coordinate) == null).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate;
                s.PlaceAt(hex);
                Check(s.Camp.Air == (biome == Biome.Underground ? Sky.Clear : sky), "Kamp havası " + sky.Name);
                form.ShowCamp();
                var camp = (CampScreen)form.CurrentScreen!;
                string id = $"07-kamp-{sky.Id}-{biome.ToString().ToLowerInvariant()}";
                camp.TickForQa(40); shot(id);
                camp.OpenForQa("fire"); camp.TickForQa(44); shot(id + "-ates");
                camp.OpenForQa("night"); camp.TickForQa(48); shot(id + "-gece");
                s.Camp.Fire("big", new FixedDiceRoller(20));
                Check(s.Camp.Lit && !s.Camp.Freezing, "Ateş yanmadı: " + sky.Name);
                form.ShowCamp(); ((CampScreen)form.CurrentScreen!).TickForQa(52); shot(id + "-atesli");
            }

            // Lonca, adalet ve avcı sahnelerinin dışarıdaki arka planı da mevsime uyar.
            foreach (var season in Enum.GetValues<Season>())
            {
                var s = Start(season);
                s.PlaceAt(s.Living.TownAtForQa("birch"));
                form.ShowGuilds("birch"); shot($"08-lonca-{(int)season + 1}");
                // Aranan oyuncunun önüne yolda avcı çıkar.
                var wanted = Start(season);
                wanted.PlaceAt(StoryCatalog.Greenford);
                var goods = ShopCatalog.Market.First(x => x.Id == "greater-healing");
                foreach (var x in ResidentData.All) wanted.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
                wanted.Justice.Commit(wanted.Justice.PlanTheft("greenford", LocationService.Market, goods), new FixedDiceRoller(3));
                wanted.AdvanceHours(51);
                wanted.PlaceAt(new(2, 1));
                Check(wanted.Justice.MeetHunter(), "Avcı gelmedi");
                form.ShowHunter(); shot($"08-avci-{(int)season + 1}");
                Check(form.CurrentScreen is JusticeScreen, "Avcı sahnesi açılmadı");
                s = Start(season);
                s.PlaceAt(s.Living.TownAtForQa("windmill"));
                form.ShowGuilds("windmill"); shot($"08-lonca-ova-{(int)season + 1}");
                form.ShowMap(); form.CurrentScreen!.HandleKey(Keys.M);
                form.CurrentScreen!.HandleKey(Keys.B); shot($"08-avlu-{(int)season + 1}");
            }

            // 9) Pazarda mevsim açıklaması.
            foreach (var (name, season, town) in new[] { ("hasat", Season.Autumn, "windmill"), ("kis", Season.Winter, "port"), ("yaz", Season.Summer, "windmill") })
            {
                var s = Start(season);
                s.PlaceAt(s.Living.TownAtForQa(town));
                form.ShowShop(town == "port" ? new TownLocation("gold-port", "Altın Liman") : new TownLocation("greenford", "Yeşilgeçit"), LocationService.Market);
                var shop = (ShopScreen)form.CurrentScreen!;
                shop.SelectForQa(ShopCatalog.Market.ToList().FindIndex(x => x.Id == "ration"));
                shot("08-pazar-" + name);
            }

            // 10) Savaş: her hava kendi bölgesinde, arbalet ve büyük kılıçla. Hikâye savaşı ve yer altı havasızdır.
            foreach (var (sky, biome) in new[] { (Sky.Rain, Biome.Forest), (Sky.Downpour, Biome.Plains), (Sky.Mud, Biome.Plains), (Sky.Fog, Biome.Swamp), (Sky.Gale, Biome.Tropical), (Sky.Snow, Biome.Snow),
                (Sky.Blizzard, Biome.Mountain), (Sky.Sandstorm, Biome.Desert), (Sky.Heat, Biome.Desert), (Sky.Ash, Biome.Volcanic), (Sky.Blizzard, Biome.Underground) })
            foreach (string weapon in new[] { "light-crossbow", "greatsword" })
            {
                var s = Start(sky.Cold ? Season.Winter : Season.Autumn, sky: Everywhere(sky));
                s.Player.RestoreProgression(4, 0, -1);
                s.Player.RestoreState(s.Player.MaxHealth, 60);
                foreach (var old in s.Player.Inventory.Items.OfType<Weapon>().ToArray()) { s.Player.Equipment.Unequip(old); s.Player.Inventory.Remove(old); }
                var blade = ItemCatalog.StartingWeapons.First(x => x.AssetId == weapon);
                s.Player.Inventory.Add(blade); s.Player.Equipment.Equip(blade, blade.Slot);
                if (weapon == "light-crossbow" && sky == Sky.Fog) s.Player.Injuries.Hurt(BodyPart.Eye, false, "deneme");
                s.PlaceAt(s.Map.Tiles.Values.Where(t => t.Biome == biome && Open(t) && !t.IsForcedCombat && !t.IsLocked).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate);
                Check(form.StartLocalBattle(new LocalBattle("camp:99", ["highway-bandit"], "", 100, true, _ => { }), new FixedDiceRoller(20, 1, 1, 1, 1, 1, 1, 1)), "Savaş açılmadı");
                ((CombatScreen)form.CurrentScreen!).WeatherForQa($"09-savas-{sky.Id}-{biome.ToString().ToLowerInvariant()}-{(weapon == "greatsword" ? "kilic" : "arbalet")}", biome == Biome.Underground ? Sky.Clear : sky, shot);
            }
        }
    }
}
