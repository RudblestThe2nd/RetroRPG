using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --ambush: yolda 20 atınca görülen pusu, zar penceresi, DUR, savaştan sonra süren yolculuk ve haritanın kamerası.
internal static class AmbushChecks
{
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Pusu: " + reason); }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        (GameSession Session, HexTile Tile) Start(int enemies)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Player.RestoreProgression(6, 0, -1);
            s.Player.RestoreState(s.Player.MaxHealth, 60);
            foreach (var tile in s.Map.Tiles.Values) tile.IsDangerous = false;
            form.UseSessionForQa(s);
            var hex = s.Map.Tiles.Values.Where(t => !t.IsLocked && !t.IsForcedCombat && t.Biome is Biome.Forest or Biome.Plains or Biome.Swamp)
                .OrderBy(t => t.Coordinate.DistanceTo(default)).First(t => CombatScreen.OnRoad(form, t, s.Player.Level).Length == enemies);
            return (s, hex);
        }
        // Zar kendiliğinden kapanmaz: döner, durur ve Enter bekler.
        void Roll(MapScreen map, HexTile tile, int raw)
        {
            map.OpenRollForQa(tile, raw);
            map.RollTicksForQa(100);
            Check(map.RollWaiting && map.Traveling && form.CurrentScreen == map, "zar sonucu oyuncuyu beklemedi");
            shot($"00-zar-{raw}");
            map.HandleKey(Keys.Enter);
        }
        foreach (int count in new[] { 1, 2, 3 })
        {
            var (s, tile) = Start(count);
            form.ShowMap();
            var map = (MapScreen)form.CurrentScreen!;
            map.StartWalkForQa(s.Living.TownAtForQa("port"), 40);
            Check(map.Traveling, "yürüyüş başlamadı");
            int hour = s.TotalHours, node = s.RoadNode;

            // 19 olaysız geçer.
            Roll(map, tile, 19);
            Check(!map.AmbushOpen && map.Traveling && form.CurrentScreen == map, "19 pencere açtı");

            Roll(map, tile, 20);
            Check(map.AmbushOpen && map.Traveling && s.TotalHours == hour && s.RoadNode == node, "20 pencere açmadı");
            string[] seen = map.AmbushNamesForQa;
            Check(seen.Length == count, "düşman sayısı");
            shot($"01-pusu-{count}");

            // Geçince aynı yolculuk sürer.
            map.HandleKey(Keys.Escape);
            Check(!map.AmbushOpen && map.Traveling && form.CurrentScreen == map, "geçince yolculuk durdu");
            shot($"02-gecti-{count}");

            Roll(map, tile, 20);
            map.HandleKey(Keys.Enter);
            var fight = (CombatScreen)form.CurrentScreen!;
            Check(fight.EnemyNamesForQa.SequenceEqual(seen), "görülen düşmanla savaşılan aynı değil");
            fight.AmbushForQa($"03-savas-{count}", shot);
        }
        // 1 atınca eskisi gibi baskın yenir, bonus yoktur.
        {
            var (s, tile) = Start(1);
            form.ShowMap();
            var map = (MapScreen)form.CurrentScreen!;
            map.StartWalkForQa(s.Living.TownAtForQa("port"), 40);
            Roll(map, tile, 1);
            Check(form.CurrentScreen is CombatScreen { AmbushedForQa: false }, "1 atınca olağan savaş açılmalı");
        }
        Journey();
        Camera();

        // DUR ve bölünen yolculuk. Toplam saat, hiç durmadan yürünen yolun saatiyle aynı kalmalı.
        void Journey()
        {
            var (s, tile) = Start(1);
            var goal = s.Living.TownAtForQa("port");
            form.ShowMap();
            var map = (MapScreen)form.CurrentScreen!;
            map.PreviewForQa(goal);
            int start = s.TotalHours, planned = map.PlanForQa!.Hours;
            map.StartWalkForQa(goal, 0);
            // Yürüyüş başlamadan DUR: hiç saat geçmez.
            map.HandleKey(Keys.Escape);
            Check(!map.Traveling && s.TotalHours == start, "yola çıkmadan durulamadı");
            for (int stop = 0; stop < 3; stop++)
            {
                map.StartWalkForQa(goal, 25);
                Check(map.Traveling, "yolculuk yeniden başlamadı");
                map.HandleKey(Keys.Escape);
                map.FinishWalkForQa();
                Check(!map.Traveling && s.CurrentHex != goal && form.CurrentScreen == map, "DUR yolculuğu kesmedi");
                if (stop == 0) shot("04-durdu");
            }
            map.WalkForQa(goal);
            Check(s.CurrentHex == goal && s.TotalHours == start + planned, $"DUR saati bozdu: {s.TotalHours - start} yerine {planned}");

            // Baskın, savaş, harita: aynı hedefe kendiliğinden yürünür ve yolda DUR denebilir.
            foreach (bool halt in new[] { false, true })
            {
                (s, tile) = Start(1);
                form.ShowMap();
                map = (MapScreen)form.CurrentScreen!;
                map.StartWalkForQa(goal, 40);
                Roll(map, tile, 1);
                form.ShowCombat(tile, new LuckyDice());
                ((CombatScreen)form.CurrentScreen!).WinRaidForQa(_ => { });
                map = (MapScreen)form.CurrentScreen!;
                Check(map.Traveling, "savaştan sonra yolculuk sürmedi");
                shot("05-savastan-sonra");
                int hour = s.TotalHours;
                if (halt) map.HandleKey(Keys.Escape);
                map.FinishWalkForQa();
                Check(!map.Traveling && (halt ? s.TotalHours == hour && s.CurrentHex != goal : s.CurrentHex == goal), "süren yolculuk " + (halt ? "durmadı" : "varmadı"));
            }

            // Tehlikeli yolda gerçek yürüyüş: en çok iki zar penceresi, her biri oyuncuyu bekler.
            int windows = 0;
            for (int seed = 1; seed <= 6; seed++)
            {
                (s, _) = Start(1);
                s.Flags["social:seed"] = seed.ToString();
                foreach (var t in s.Map.Tiles.Values) t.IsDangerous = !t.IsLocked && !t.IsForcedCombat;
                form.ShowMap();
                map = (MapScreen)form.CurrentScreen!;
                map.WalkForQa(goal);
                int met = 0, last = -99;
                while (map.RollOpen)
                {
                    met++;
                    Check(s.TotalHours - last >= RoadEncounters.Gap && !s.Road.NearStop(s.RoadNode), "karşılaşma sık ya da durağa yakın");
                    last = s.TotalHours;
                    map.RollTicksForQa(500);
                    Check(map.RollWaiting, "zar penceresi beklemedi");
                    if (windows++ == 0) shot("06-yolda-zar");
                    // Sonucu kaçırılmış say, yolculuk sürsün.
                    map.OpenRollForQa(s.Map.Get(s.CurrentHex)!, 19);
                    map.RollTicksForQa(100);
                    map.HandleKey(Keys.Space);
                    map.FinishWalkForQa();
                }
                Check(met <= 2 && s.CurrentHex == goal, $"yolda {met} karşılaşma");
            }
            Check(windows > 0, "hiç karşılaşma denenmedi");
        }

        // Verilen fare noktalarıyla kenar kayması, BENİ BUL ve kenardaki işaret. Gerçek fare okunmaz.
        void Camera()
        {
            var (s, _) = Start(1);
            s.PlaceAt(StoryCatalog.Greenford);
            form.ShowMap();
            var map = (MapScreen)form.CurrentScreen!;
            Rectangle area = map.MapAreaForQa;
            var middle = new Point(area.X + area.Width / 2, area.Y + area.Height / 2);
            var home = map.ViewForQa;
            System.Numerics.Vector2 Slide(Point mouse)
            {
                map.HandleKey(Keys.F);
                map.DriftForQa(middle, 1);
                Check(map.ViewForQa == home, "BENİ BUL piyona dönmedi");
                map.DriftForQa(mouse, 1);
                return map.ViewForQa - home;
            }
            for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
            {
                var moved = Slide(new(x < 0 ? area.Left : x > 0 ? area.Right - 1 : middle.X, y < 0 ? area.Top : y > 0 ? area.Bottom - 1 : middle.Y));
                Check(Math.Sign(moved.X) == x && Math.Sign(moved.Y) == y, $"kenar kayması yanlış yöne: {x},{y} → {moved}");
                if (x != 0 || y != 0) shot($"07-kenar-{x + 1}{y + 1}");
            }
            float near = Slide(new(area.Right - 10, middle.Y)).X, far = Slide(new(area.Right - 60, middle.Y)).X;
            Check(near > 2 * far && far > 0, $"kenara yaklaşınca hızlanmadı: {near} {far}");
            // Üst şerit ve alttaki düğmeler.
            foreach (var p in new[] { new Point(middle.X, 40), new Point(area.Left, 40), new Point(middle.X, area.Bottom + 5), new Point(10, 640), new Point(60, 760) })
                Check(Slide(p) == default, "düğme ya da şerit üstünde kaydı: " + p);
            Slide(middle);
            map.OpenLocationForQa(new VillageLocation("greenford", "Yeşilgeçit"));
            map.DriftForQa(new(area.Right - 1, middle.Y), 1);
            Check(map.ViewForQa == home, "pencere açıkken kaydı");
            map = Reopen();
            map.StartWalkForQa(s.Living.TownAtForQa("port"), 5);
            var walking = map.ViewForQa;
            map.DriftForQa(new(area.Left, middle.Y), 1);
            Check(map.ViewForQa == walking, "yolculukta kaydı");
            map = Reopen();
            home = map.ViewForQa;   // piyon az önce birkaç adım yürüdü
            map.FocusHex(s.Living.TownAtForQa("port"));
            shot("08-isaret");
            Check(!map.FinderForQa.IsEmpty && area.Contains(map.FinderForQa), "kenar işareti yok");
            map.HandleKey(Keys.F);
            map.DriftForQa(middle, .3f);
            shot("08-beni-bul-yolda");
            map.DriftForQa(middle, .5f);
            shot("08-beni-bul");
            Check(map.FinderForQa.IsEmpty && map.ViewForQa == home, "BENİ BUL bitmedi");
            // Piyon her durakta kendi yerinin adını açık bırakır.
            foreach (int place in RoadNetwork.World.Places(s.Map).Where(x => !RoadNetwork.World.Blocked(x, s.Map)).ToArray())
            {
                s.PlaceAt(RoadNetwork.World.Area(place, s.Map));
                map = Reopen();
                string name = RoadNetwork.World.Name(place, s.Map)!;
                shot("09-durak-" + place);
                Check(map.LabelsClearForQa(), "piyon levhayı örttü ya da levhalar çakıştı: " + name);
            }
            // Denetimde kapalı duran canlı döngü tam ekranda da çökmeden ve hızlı çalışmalı. Ardından görüntü alınmaz.
            form.ToggleFullscreen();
            Application.DoEvents();
            double pulse = map.RunViewForQa(1200);
            File.WriteAllText(Path.Combine(form.Saves.SaveDirectory, "halka.txt"), $"{pulse:0.0} ms");
            Check(pulse < 60, $"halka yavaş: {pulse:0.0} ms");
            form.ToggleFullscreen();

            MapScreen Reopen() { form.ShowMap(); return (MapScreen)form.CurrentScreen!; }
        }
    }

    // İlk sıra ve her vuruş oyuncunun: d20 sırayla 20 ve 1 gelir, hasar en yüksektir.
    private sealed class LuckyDice : IDiceRoller
    {
        private bool _mine;
        public int Roll(int sides) => sides;
        public D20Roll RollD20(int bonus = 0) { _mine = !_mine; return new(_mine ? 20 : 1, bonus); }
    }
}
