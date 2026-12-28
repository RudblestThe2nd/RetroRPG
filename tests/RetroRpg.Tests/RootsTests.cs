using RetroRpg.Core.Common;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 01 · yol durumu ve “Evimiz Dün Buradaydı”.
internal static partial class Program
{
    private static GameSession RootsReload(GameSession s) => GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));

    private static GameSession RootsReady(bool warned, bool boatmen, string copy, bool boots, string mother = "down", bool elarion = true)
    {
        var s = PrologueDoneSession();
        s.PlaceAt(RootsQuest.Village);
        if (!elarion) s.Story.SetFlag("elarion:away");
        Play(s, "kok-lot", "take");
        Assert(!StoryCatalog.Find("kok-tracks")!.Choices.Single(c => c.Id == "follow").IsAvailable(s), "İzlere bakmadan gidildi");
        foreach (string id in new[] { "rope", "groove", "shirt", "follow" }) Play(s, "kok-tracks", id);
        Play(s, "kok-house", mother);
        Play(s, "kok-boots", boots ? "take" : "leave");
        Play(s, "kok-order", StoryCatalog.Find("kok-order")!.Choices[0].Id);
        Play(s, "kok-model", StoryCatalog.Find("kok-model")!.Choices[0].Id);
        Play(s, "kok-seyra", "hear");
        if (copy != "")
        {
            Play(s, "kok-prepare", "grove");
            Play(s, elarion ? "kok-elarion" : "kok-relief", "learn");
            Play(s, "kok-grove", "copy");
            Play(s, "kok-copy", copy);
            Play(s, "kok-grove", "back");
        }
        if (boatmen) Play(s, "kok-prepare", "boats");
        if (warned) Play(s, "kok-prepare", "warn");
        return s;
    }

    private static void RootsEnd(GameSession s, string ending, int roll = 12, string rescue = "row")
    {
        if (ending == RootsQuest.Forget)
        {
            Play(s, "kok-prepare", "grove");
            if (RootsQuest.Late(s)) return;
            if (!RootsQuest.Has(s, "third")) Play(s, RootsQuest.ElarionHere(s) ? "kok-elarion" : "kok-relief", "learn");
            Play(s, "kok-grove", "sample");
            Play(s, "kok-grove", "back");
        }
        Play(s, "kok-prepare", "decide");
        Play(s, "kok-choice", ending);
        Play(s, "kok-sure-" + ending, "back");
        Assert(RootsQuest.Result(s) == "" && s.Map.Roads == RoadState.Original, "Vazgeçilen karar dünyayı değiştirdi");
        Play(s, "kok-choice", ending);
        Play(s, "kok-sure-" + ending, "do");
        string scene = ending == RootsQuest.Burn ? RootsQuest.Has(s, "warned") ? "kok-burn-walk" : "kok-burn-lost"
            : ending == RootsQuest.Forget ? "kok-silence" : "kok-camp";
        if (ending == RootsQuest.Boats && !RootsQuest.Has(s, "boatmen")) Play(s, "kok-rescue", rescue, roll);
        Play(s, scene, "go");
    }

    // Açık her patika oyuncunun durduğu yerden gerçek geçiş kuralıyla bulunmalı.
    private static void CheckReach(GameSession s, string where)
    {
        var roads = RoadNetwork.World;
        var seen = new HashSet<int> { s.RoadNode };
        var queue = new Queue<int>([s.RoadNode]);
        while (queue.TryDequeue(out int node))
            foreach (int next in roads.Neighbors(node))
                if (roads.CanStep(node, next, s.Map) && seen.Add(next)) queue.Enqueue(next);
        int lost = Enumerable.Range(0, roads.Count).Count(i => !seen.Contains(i) && !roads.Blocked(i, s.Map));
        Assert(lost == 0, $"{where}: {lost} açık nokta erişilemiyor");
        Assert(seen.All(i => !roads.Blocked(i, s.Map) || roads.Section(i) == roads.Section(s.RoadNode)), where + ": kapalı yola girildi");
    }

    static void RootsTests()
    {
        var roads = RoadNetwork.World;

        Run("Kökiskele · Vaelor, hazırlıklar ve kayıt sonrası Mercek", () =>
        {
            var prison=StoryCatalog.Find("tower-prison")!;
            Assert(StoryDirector.Finish(PrologueDoneSession(),prison)?.Id=="fate-lens-chamber","Görevsiz akış");
            foreach(var (ending,flag,value,expected) in new[]
            {
                ("burn","warned","1","roots-ash-warned"), ("burn","","","roots-ash"),
                ("boats","boatmen","1","roots-shore-saved"), ("boats","rescue","saved","roots-shore-saved"),
                ("boats","rescue","left","roots-shore"), ("forget","copy","border","roots-record"),
                ("forget","","","roots-silence")
            })
            foreach(string choice in new[]{"answer","silent"})
            {
                var s=PrologueDoneSession();
                s.Story.SetFlag(RootsQuest.Ending,ending);
                if(flag!="")s.Story.SetFlag("kok:"+flag,value);
                var scene=StoryDirector.Finish(s,prison);
                Assert(scene?.Id==expected,expected);
                s=RootsReload(s);
                Assert(s.Story.ActiveNodeId==expected && Play(s,expected,choice)?.Id=="fate-lens-chamber",expected+" devam");
                Assert(!scene!.CanTrigger(s) && RootsQuest.Result(s)==ending && Play(s,"fate-lens-chamber","share")?.Id=="vaelor-first-fight",expected+" geçiş");
            }
        });

        Run("Kökiskele · üç son, bütün hazırlıklar, kayıt ve tek ödeme", () =>
        {
            int played = 0;
            foreach (string ending in new[] { RootsQuest.Burn, RootsQuest.Boats, RootsQuest.Forget })
            foreach (bool warned in new[] { false, true })
            foreach (bool boatmen in new[] { false, true })
            foreach (string copy in new[] { "", "house", "cradle", "border" })
            foreach (bool boots in new[] { false, true })
            {
                string where = $"{ending}/{warned}/{boatmen}/{copy}/{boots}";
                var s = RootsReady(warned, boatmen, copy, boots, boots ? "down" : "mark", copy != "cradle");
                // Hazırlıklar üç günlük süreden yer. Yolu bilen uyarıyı yarım günde bitirir, bilmeyen üç işe yetişemez.
                int spent = (warned ? boots ? 12 : 24 : 0) + (boatmen ? 24 : 0) + (copy != "" ? 24 : 0), grove = ending == RootsQuest.Forget && copy == "" ? 24 : 0;
                played++;
                int hour = s.TotalHours;
                if (spent < 72)
                {
                    Assert(Deadline.Find("kok:due").Left(s) == 72 - spent, where + ": kalan süre");
                    s = RootsReload(s);
                    RootsEnd(s, ending);
                }
                Assert(RootsQuest.Late(s) == (spent + grove >= 72), where + ": üçüncü gece");
                if (RootsQuest.Late(s))
                {
                    Assert(StoryDirector.Urgent(s)?.Id == "kok-night" && s.World.RootsMoved && s.Story.Quest(RootsQuest.Key).Status == QuestStatus.Failed, where + ": duvarlar birleşmedi");
                    Play(s, "kok-night", "fen");
                    Assert(StoryDirector.Urgent(s) is null && s.Living.Reputation("roots") == -4 && !RootsQuest.Carries(s, RootsQuest.Boots), where + ": kayıp");
                    CheckReach(s, where);
                    continue;
                }
                Assert(s.TotalHours == hour + grove, where + ": menü saat ilerletti");
                Assert(RootsQuest.Result(s) == ending && RootsQuest.Copy(s) == copy, where + ": sonuç");
                Assert(s.World.ForestBurned == (ending == RootsQuest.Burn) && s.World.RootsMoved == (ending == RootsQuest.Boats), where + ": dünya");
                Assert(RootsQuest.BorderWitness(s) == (ending != RootsQuest.Forget ? "tree" : copy == "border" ? "copy" : "none"), where + ": sınır tanığı");
                Assert(s.CurrentHex == RootsQuest.Village && s.RoadNode == roads.Stop(RootsQuest.Village, s.Map), where + ": durak");
                Assert(RootsQuest.SilentRoot(s, 0) == "" == (ending != RootsQuest.Forget), where + ": İlk Kök’ün içi");
                CheckReach(s, where);
                var loaded = RootsReload(s);
                Assert(loaded.RoadNode == s.RoadNode && loaded.CurrentHex == s.CurrentHex && loaded.Map.Roads == s.Map.Roads, where + ": kayıt");
                // Çizme ayrı iştir. Önce açık durur, sonra bir kez ödenir.
                var quest = s.Story.Quest(RootsQuest.Key);
                Assert(quest.Status == QuestStatus.Active && quest.ActiveObjective?.Id == "boots", where + ": çizmeler kendiliğinden verildi");
                Assert(StoryDirector.EventOnSearch(s, RootsQuest.Village)?.Id == "kok-fen-" + ending, where + ": Fen yok");
                int gold = s.Player.Gold, trust = s.Living.Reputation("roots");
                Assert(Play(s, "kok-fen-" + ending, boots ? "give" : "without")?.Id == "kok-wage" && s.Player.Gold == gold, where + ": kasabanın payı");
                Play(s, "kok-wage", warned ? "pay" : "share");
                Assert(s.Player.Gold == gold + (!warned ? 0 : ending == RootsQuest.Boats ? 25 : 45) && s.Living.Reputation("roots") == trust + 2 && s.Living.RoomPrice("root-delta-village") == 0 == !warned, where + ": pay");
                Assert(quest.Status == QuestStatus.Completed && RootsQuest.Carries(s, RootsQuest.Button) == boots && !RootsQuest.Carries(s, RootsQuest.Boots), where + ": ücret");
                Assert(!StoryCatalog.Find("kok-fen-" + ending)!.CanTrigger(s), where + ": ikinci ödeme");
                Assert(s.Player.Inventory.Items.OfType<QuestItem>().All(x => !x.CanBeSold), where + ": düğme satılıyor");
            }
            Assert(played == 96, "Birleşim sayısı " + played);
        });

        Run("Kökiskele · son sefer, zorunluluk ve açık bedel", () =>
        {
            var hurt = RootsReady(false, false, "", true);
            int health = hurt.Player.Health;
            RootsEnd(hurt, RootsQuest.Boats, 1);
            Assert(hurt.Story.Flags["kok:rescue"] == "saved" && hurt.Player.Health == health - 8, "Başarısız sefer");
            var left = RootsReady(false, false, "", true);
            RootsEnd(left, RootsQuest.Boats, 0, "leave");
            Assert(left.Story.Flags["kok:rescue"] == "left" && left.Player.Health == left.Player.MaxHealth - 2, "Terk");
            var none = RootsReady(false, false, "", false);
            Play(none, "kok-prepare", "decide");
            Assert(!StoryCatalog.Find("kok-choice")!.Choices.Single(c => c.Id == "forget").IsShown(none), "Gizli yol anı dinlenmeden göründü");
            none.PlaceAt(StoryCatalog.Greenford);
            none.AdvanceHours(71);
            Assert(RootsQuest.Result(none) == "" && none.Map.Roads == RoadState.Original, "Duvarlar erken birleşti");
            none.AdvanceHours(1);
            Assert(RootsQuest.Late(none) && none.CurrentHex == StoryCatalog.Greenford && StoryDirector.Urgent(none)?.Id == "kok-night", "Uzaktaki oyuncu taşındı ya da felaket gelmedi");
            Assert(StoryCatalog.All.Where(e => e.Id.StartsWith("kok-")).All(e => e.Choices.Count <= 4), "Seçim ekrana sığmaz");
        });

        Run("Yol durumu · iki kayıt, eski kayıt ve ortak ağ", () =>
        {
            var burned = RootsReady(true, true, "", true);
            RootsEnd(burned, RootsQuest.Burn);
            var moved = RootsReady(true, true, "", true);
            RootsEnd(moved, RootsQuest.Boats);
            var fresh = PrologueDoneSession();
            int forest = Enumerable.Range(0, roads.Count).First(i => roads.Section(i) == RoadSection.RootForest);
            int square = roads.Stop(RootsQuest.Village);
            Assert(roads.Blocked(forest, burned.Map) && !roads.Blocked(forest, moved.Map) && !roads.Blocked(forest, fresh.Map), "Orman karıştı");
            Assert(!roads.Blocked(square, burned.Map) && roads.Blocked(square, moved.Map) && !roads.Blocked(square, fresh.Map), "Meydan karıştı");
            Assert(RootsReload(fresh).Map.Roads == RoadState.Original, "Eski kayıt tarafsız değil");
            // Taşınmadan önce eski meydanda kaydedilmiş konum yeni durağa çıkar.
            var old = moved.ToSaveData() with { RoadKey = roads.Key(square), CurrentQ = RootsQuest.Village.Q, CurrentR = RootsQuest.Village.R };
            var loaded = GameSession.FromSaveData(JsonRoundTrip(old));
            Assert(loaded.RoadNode == roads.Stop(RootsQuest.Village, moved.Map) && loaded.CurrentHex == RootsQuest.Village, "Eski meydan kaydı");
            var ash = burned.ToSaveData() with { RoadKey = roads.Key(forest), CurrentQ = roads.Area(forest, burned.Map).Q, CurrentR = roads.Area(forest, burned.Map).R };
            loaded = GameSession.FromSaveData(JsonRoundTrip(ash));
            Assert(!roads.Blocked(loaded.RoadNode, loaded.Map) && loaded.CurrentHex == roads.Area(loaded.RoadNode, loaded.Map), "Yanan yoldaki kayıt");
            CheckReach(loaded, "Yanan yoldaki kayıt");
        });

        Run("Yol durumu · yürürken kapanma, dönüş ve yeniden rota", () =>
        {
            var s = RootsReady(true, true, "", true);
            int village = s.RoadNode, city = roads.Stop(StoryCatalog.Greenford);
            var before = roads.FindPath(village, city, s.Map);
            Assert(before.Any(i => roads.Section(i) == RoadSection.RootForest), "Kara yolu ormandan geçmeli");
            var walk = new RoadWalk(before);
            s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Burn);
            for (int i = 0; i < 4000 && !walk.Finished; i++)
            {
                bool closed = false;
                walk.Advance(1f / 30, (id, _) => s.StepOnRoad(id) || !(closed = true));
                if (closed) break;
            }
            Assert(!roads.Blocked(s.RoadNode, s.Map) && s.RoadNode != city, "Kapanan yol geçildi");
            var after = roads.FindPath(s.RoadNode, city, s.Map);
            Assert(after.Any(roads.OnWater) && after.All(i => roads.Section(i) != RoadSection.RootForest), "Erzak kayığına dönmedi");
            Assert(roads.Detour(after, s.Map) == RoadSection.RootForest && roads.Hours(after, s.Map) > 0, "Dolanma nedeni gösterilmedi");
            foreach (var (a, b) in after.Zip(after.Skip(1)))
            {
                Assert(roads.CanStep(a, b, s.Map) && (roads[a] - roads[b]).Length() < 5, "Geçersiz kenar");
                Assert(s.StepOnRoad(b), "Rota adımı reddedildi");
            }
            Assert(s.RoadNode == city && s.CurrentHex == StoryCatalog.Greenford, "Varılamadı");
            Assert(roads.FindPath(city, village, s.Map).Count == after.Count || roads.FindPath(city, village, s.Map).Count > 0, "Dönüş yok");
            int water = roads.Route(RoadSection.SupplyBoat)[40];
            var fresh = PrologueDoneSession();
            Assert(roads.Nearest(roads[water], 6, s.Map) == water && roads.Nearest(roads[water], 6, fresh.Map) != water, "Kapalı kayık hattı seçildi");
            Assert(roads.FindPath(city, water, fresh.Map).Count == 0, "Kapalı hatta rota");
        });

        Run("Yol durumu · olay hatları sürekli ve çift yönlü", () =>
        {
            foreach (var section in new[] { RoadSection.SupplyBoat, RoadSection.TitanBridge, RoadSection.VeyraRoad })
            {
                var line = roads.Route(section);
                Assert(line.Count > 10 && line[0] < roads.Count && line[^1] < roads.Count, section + " ağa bağlı değil");
                foreach (var (a, b) in line.Zip(line.Skip(1)))
                    Assert(roads.Neighbors(a).Contains(b) && roads.Neighbors(b).Contains(a) && (roads[a] - roads[b]).Length() < 5, section + " kopuk");
            }
            foreach (var section in new[] { RoadSection.RootForest, RoadSection.RootVillage, RoadSection.AshRoad, RoadSection.WinterGate })
                Assert(Enumerable.Range(0, roads.Count).Any(i => roads.Section(i) == section), section + " boş");
        });

        Run("Yol durumu · Kül Yaylası, Çan ve Ayazçam", () =>
        {
            var original = PrologueDoneSession().Map;
            foreach (string end in new[] { "spill", "victory", "loop", "" })
            {
                var s = PrologueDoneSession();
                if (end != "") s.Story.SetFlag("ash:ending", end);
                Assert(s.Map.Roads.IsClosed(RoadSection.AshRoad) == (end == "spill"), end + " alt yol");
                Assert(s.Map.Roads.IsClosed(RoadSection.TitanBridge) == (end is not ("victory" or "loop")), end + " taş köprü");
                CheckReach(s, "Kül/" + end);
                foreach (var hex in StoryCatalog.All.Select(e => e.Trigger.Hex).OfType<HexCoordinate>().Distinct())
                    Assert(roads.Blocked(roads.Stop(hex, s.Map), s.Map) == roads.Blocked(roads.Stop(hex), original), $"{end}: görev durağı {hex} kapalı");
            }
            var bell = PrologueDoneSession();
            bell.Story.SetFlag("bell:drained");
            Assert(!bell.Map.Roads.IsClosed(RoadSection.VeyraRoad), "Veyra Yolu açılmadı");
            CheckReach(bell, "Veyra");

            var winter = PrologueDoneSession();
            winter.Flags["living:living-unclosed-pass:outcome"] = "winter-depot";
            winter.Flags["living:living-unclosed-pass:finished"] = winter.TotalHours.ToString();
            int gate = Enumerable.Range(0, roads.Count).First(i => roads.Section(i) == RoadSection.WinterGate);
            Assert(roads.Blocked(gate, winter.Map) && winter.World.Closure(RoadSection.WinterGate) is { Permanent: false }, "Kış kapısı");
            CheckReach(winter, "Kış");
            // Kapı kapanırken üstünde olan yolcu olduğu yerde kalır ve çıkabilir.
            var area = roads.Area(gate, winter.Map);
            var inside = GameSession.FromSaveData(JsonRoundTrip(winter.ToSaveData() with { RoadKey = roads.Key(gate), CurrentQ = area.Q, CurrentR = area.R }));
            Assert(inside.RoadNode == gate && roads.FindPath(gate, roads.Stop(StoryCatalog.Greenford), inside.Map).Count > 0, "Yolcu kapıda kilitlendi");
            winter.AdvanceHours(WorldChanges.WinterHours);
            Assert(!roads.Blocked(gate, winter.Map), "Yol onarılınca açılmadı");

            var night = PrologueDoneSession();
            night.Flags["living:living-unclosed-pass:outcome"] = "bell-hour";
            for (int i = 0; i < 24; i++, night.AdvanceHours(1))
                Assert(roads.Blocked(gate, night.Map) == (night.Hour >= 20 || night.Hour < 6), "Çan saati " + night.Hour);
        });

        Run("Kökiskele · fiyat, sakinler, Kızılburç ve haber", () =>
        {
            foreach (bool warned in new[] { true, false })
            {
                var s = RootsReady(warned, true, "", true);
                RootsEnd(s, RootsQuest.Burn);
                Assert(s.World.PriceRaise("roots", "medicine") == 20 && s.World.PriceRaise("weir", "medicine") == 0, "Ot fiyatı");
                Assert(!s.World.FamiliesAtRedburg && !s.World.MissingNotices, "Aileler anında vardı");
                s.AdvanceHours(WorldChanges.MarchHours);
                Assert(s.World.FamiliesAtRedburg == warned && s.World.MissingNotices != warned, "Kızılburç");
                s.PlaceAt(StoryCatalog.Redburg);
                Play(s, warned ? "kok-exiles" : "kok-notices", warned ? "listen" : "read");
                Assert(!StoryCatalog.Find(warned ? "kok-exiles" : "kok-notices")!.CanTrigger(s), "İkinci kez anlatıldı");
                string id = warned ? "news-roots-burn-warned" : "news-roots-burn-lost";
                Assert(s.Flags.ContainsKey("social:event:" + id) && s.Flags.Keys.Count(k => k.StartsWith("social:event:news-roots-")) == 1, "Haber " + id);
                foreach (var person in ResidentData.All.Where(p => p.Person.Settlement == "roots"))
                    for (int h = 0; h < 24; h++, s.AdvanceHours(1)) Assert(person.Now(s).Place != "06-02", "Yanan evde biri var");
            }
            var camp = RootsReady(false, true, "", true);
            RootsEnd(camp, RootsQuest.Boats);
            Assert(camp.World.PriceRaise("roots", "food") == 15 && camp.World.Stopped("living-two-tollbooths"), "Kamp");
            camp.AdvanceHours(336);
            Assert(camp.World.PriceRaise("roots", "food") == 0, "Geçici fiyat bitmedi");
            Assert(new[] { "living-two-tollbooths", "living-bitter-root", "living-muddy-feet" }.All(id => camp.Living.Status(id) is not ("active" or "offered")), "Köprü işi açıldı");
        });
    }
}
