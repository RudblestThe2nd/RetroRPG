using RetroRpg.Core.World;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private static void EchoTests()
    {
        static GameSession Start(string source = "archive")
        {
            var s = PrologueDoneSession();
            s.Story.Flags["archive:source"] = source;
            return s;
        }
        // Taş eşiklerini açar: Y05 bir taş, Y07 iki taş ve Kırık Arşiv ister.
        static void Stones(GameSession s, int count)
        {
            foreach (var quest in s.Story.Quests.Values.OfType<WaystoneQuest>().Where(x => x.Status != QuestStatus.Completed).Take(count)) { quest.Start(); quest.Complete(); }
            if (s.Story.CompletedWaystones >= 2) s.Story.MarkCompleted("broken-archive-message");
        }
        static void Hear(GameSession s, Echo echo)
        {
            foreach (string id in new[] { echo.First, echo.Second })
            {
                var clue = Echoes.Find(id);
                if (Echoes.Has(s.Story, id)) continue;   // Gümüş iki yankının da izidir.
                var (room, point) = clue.Spots[0];
                Assert(Echoes.At(s, room, point) == clue && Echoes.Collect(s, clue), $"{id} yerinde bulunamadı.");
            }
            Assert(Echoes.Link(s, echo.Second, echo.First) is { Result: LinkResult.Opened } link && link.Echo == echo, $"{echo.Title} açılmadı.");
            Assert(Echoes.Hear(s, echo) && !Echoes.Hear(s, echo), $"{echo.Title} bir kez sayılmalı.");
        }

        Run("Yankılar: Y02’den Y11’e sırayla", () =>
        {
            var s = Start();
            foreach (var echo in Echoes.All)
            {
                if (echo.Number == 5) Stones(s, 1);
                if (echo.Number == 7) Stones(s, 1);
                if (echo.Number == 10)
                {
                    Assert(!Echoes.Ready(s, echo) && s.Map.Roads.IsClosed(RoadSection.CaveTrail), "Mağara krokiden önce kapalı olmalı.");
                    Assert(Echoes.OpenPath(s.Story) && !Echoes.OpenPath(s.Story) && !s.Map.Roads.IsClosed(RoadSection.CaveTrail), "Patika bir kez açılmalı.");
                }
                Assert(Echoes.Next(s.Story) == echo && Echoes.Ready(s, echo), $"Sıra {echo.Number}");
                Hear(s, echo);
            }
            Assert(Echoes.Next(s.Story) is null && Echoes.Found(s.Story).Length == Echoes.Clues.Length, "Zincir bitince bütün izler defterde olmalı.");
        });
        Run("Yankılar: arşive giremeyen oyuncu okuma odasından ilerler", () =>
        {
            var s = Start("officer");
            foreach (var echo in Echoes.All.Where(x => x.Number <= 4))
            {
                foreach (string id in new[] { echo.First, echo.Second })
                {
                    var spot = Echoes.Find(id).Spots.Single(x => x.Room == "08-06");
                    Assert(Echoes.At(s, spot.Room, spot.Point)?.Id == id, $"{id} okuma odasında yok.");
                    Echoes.Collect(s, Echoes.Find(id));
                }
                Echoes.Hear(s, echo);
            }
        });
        Run("Yankılar: erken gelinen yer sır vermez", () =>
        {
            var s = PrologueDoneSession();
            Assert(Echoes.Clues.All(x => x.Spots.All(y => Echoes.At(s, y.Room, y.Point) is null)), "Arşiv bilgisi olmadan iz görünmemeli.");
            s = Start();
            foreach (var clue in Echoes.Clues.Where(x => x.Echo > 2))
                foreach (var (room, point) in clue.Spots)
                    Assert(Echoes.At(s, room, point) is null or { Echo: 2 }, $"{clue.Id} sırasından önce göründü.");
            foreach (var echo in Echoes.All.Where(x => x.Number <= 4)) Hear(s, echo);
            // Taş uyanmadan demirhane konuşmaz. Uyandıktan sonra aynı yer anlam kazanır.
            Assert(Echoes.At(s, "03-08", "Örs") is null, "Y05 taş istemeli.");
            Assert(RoomNotes.Read(s, "03-08", "Örs") is { Found: "" } hint && hint.Text.Contains("Yol Taşı") && !Echoes.Has(s.Story, "ors-yildizi"), "Eksik olan taş söylenmeli.");
            Stones(s, 1);
            Assert(Echoes.At(s, "03-08", "Örs")?.Id == "ors-yildizi", "Geriye dönük açılmalı.");
            // Y06’dan önce hiçbir iz ya da günlük satırı suçluyu ve düelloyu ele vermez.
            string early = string.Join(" ", Echoes.Clues.Where(x => x.Echo <= 6).Select(x => x.Title + x.Text).Concat(Echoes.All.Where(x => x.Number <= 5).Select(x => x.Title + x.Journal + string.Join(" ", x.Pages.Select(p => p.Text)))));
            foreach (string secret in new[] { "Saren", "paralarını", "düello", "mağara", "dördüncü taş", "ressam" })
                Assert(!early.Contains(secret, StringComparison.OrdinalIgnoreCase), $"“{secret}” erken söylendi.");
        });
        Run("Yankılar: açılış yalnız kervandan önce ve bir kez oynar", () =>
        {
            var s = new GameSession(Player("Yeni"));
            Assert(Echoes.OpeningWaits(s), "Yeni oyun açılışla başlamalı.");
            Assert(Echoes.Hear(s, Echoes.Opening) && !Echoes.Hear(s, Echoes.Opening) && !Echoes.OpeningWaits(s), "Açılış bir kez oynar.");
            Assert(StoryDirector.ResumeEvent(s)?.Id == StoryCatalog.PrologueId && Echoes.Next(s.Story)?.Number == 2, "Ardından kervan gelmeli.");
            Assert(!Echoes.OpeningWaits(PrologueDoneSession()), "Eski kayıt açılışa dönmemeli.");
            string shown = string.Join(" ", Echoes.Opening.Pages.Select(x => x.Text));
            foreach (string secret in new[] { "ödedim", "parasını", "öldürüyor", "rica" }) Assert(!shown.Contains(secret), $"Açılış “{secret}” dememeli.");
        });
        Run("Yankılar: gizli yerler öğrenilmeden haritada yoktur", () =>
        {
            var s = Start();
            var roads = RoadNetwork.World;
            foreach (var place in SecretPlaces.All)
            {
                int id = roads.Stop(place.Hex);
                Assert(s.Map.Get(place.Hex) is { IsLocked: false }, $"{place.Name}: hücre kapalı ya da yok.");
                Assert(roads.Area(id, s.Map) == place.Hex, $"{place.Name}: durak başka hücrede.");
                Assert(roads.Name(id, s.Map) is null && !roads.Places(s.Map).Contains(id), $"{place.Name} erken göründü.");
                if (place.Trail.Length > 1) Assert(roads.FindPath(s.RoadNode, id, s.Map).Count == 0, $"{place.Name} yolu erken açıldı.");
            }
            // Mezarlık patikanın üstündedir, bilmeden de gidilir. Taşlar o zaman sır vermez.
            Assert(roads.FindPath(s.RoadNode, roads.Stop(Echoes.GraveHex), s.Map).Count > 0, "Mezarlığa erken gidilebilmeli.");
            Assert(Echoes.At(s, "09-01", "Dördüncü taş") is null, "Gümüş erken bulundu.");
            foreach (int number in Enumerable.Range(2, 8)) s.Story.SetFlag("echo:heard:" + number);
            Echoes.OpenPath(s.Story);
            foreach (var rumor in Dragons.Rumors) Dragons.Hear(s, rumor);
            s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Forget);
            foreach (var place in SecretPlaces.All)
            {
                int id = roads.Stop(place.Hex);
                Assert(roads.Name(id, s.Map) == place.Name && roads.Places(s.Map).Contains(id) && roads.FindPath(s.RoadNode, id, s.Map).Count > 0, $"{place.Name} açılmadı.");
            }
        });
        Run("Yankılar: Elenor’a söylenenler finalleri değiştirmez", () =>
        {
            foreach (int choice in new[] { 0, 1, 2 })
            {
                var s = Start();
                foreach (int number in Enumerable.Range(2, 10)) s.Story.SetFlag("echo:heard:" + number);
                var before = EndingRules.Available(s.Story).ToArray();
                var painter = StoryCatalog.Find("echo-painter")!;
                Assert(painter.CanTrigger(s), "Ressam konuşmalı.");
                painter.Resolve(s, painter.Choices[choice], null);
                painter.Complete(s);
                Assert(before.SequenceEqual(EndingRules.Available(s.Story)), "Karar final koşullarını değiştirdi.");
                Assert(s.Story.TrustIn("Elenor") == new[] { 25, 10, 0 }[choice] && !painter.CanTrigger(s), "Karar bir kez uygulanmalı.");
                if (choice != 2) continue;
                s.AdvanceHours(24);
                Assert(painter.CanTrigger(s), "Susan oyuncu ertesi gün konuşabilmeli.");
            }
        });
        Run("Yankılar: yanlış bağ ceza vermez, nedenini söyler", () =>
        {
            var s = Start();
            Hear(s, Echoes.Find(2));
            Echoes.Collect(s, Echoes.Find("carpilar"));
            int flags = s.Story.Flags.Count;
            Assert(Echoes.Link(s, "sefer-haritasi", "carpilar") is { Result: LinkResult.Wrong, Why: var why } && why.Contains("31 yıl"), "Yıl farkı söylenmeli.");
            Assert(Echoes.Link(s, "sefer-haritasi", "maas-defteri").Result == LinkResult.Heard && Echoes.Link(s, "carpilar", "carpilar").Result == LinkResult.Wrong, "Eski ve boş bağ.");
            Assert(s.Story.Flags.Count == flags, "Bağ denemesi kayda yazılmamalı.");
            try { Echoes.Link(s, "carpilar", "iki-mezar"); Assert(false, "Bulunmamış iz bağlandı."); } catch (InvalidOperationException) { }
        });
        Run("Yankılar: kayıttan aynı yerde sürer", () =>
        {
            var s = Start();
            Hear(s, Echoes.Find(2));
            Echoes.Collect(s, Echoes.Find("isim-levhasi"));
            var loaded = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(Echoes.Next(loaded.Story)?.Number == 3 && Echoes.Has(loaded.Story, "isim-levhasi") && !Echoes.Has(loaded.Story, "carpilar"), "Defter kayıtta değişti.");
        });
    }
}
