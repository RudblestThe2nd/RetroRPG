using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private static readonly string[] BossClasses = ["champion", "hunter", "evocation", "life-cleric", "thief", "devotion-paladin"];

    private static void HiddenStoryTests()
    {
        static GameSession Start()
        {
            var s = PrologueDoneSession();
            s.Story.Flags["archive:source"] = "archive";
            return s;
        }
        // Olayı seçimiyle oynar. Sıradaki olay ekranda olduğu gibi StoryDirector’dan gelir.
        static StoryEvent? Play(GameSession s, StoryEvent? e, string id, string choice, D20Roll? roll = null)
        {
            Assert(e?.Id == id, $"{id} beklenirken {e?.Id ?? "hiçbir şey"} geldi.");
            var pick = e!.Choices.Single(x => x.Id == choice);
            Assert(pick.IsAvailable(s), $"{id}: {choice} kapalı.");
            StoryDirector.Begin(s, e);
            e.Resolve(s, pick, pick.Check is null ? null : roll ?? new D20Roll(20, 0));
            return StoryDirector.Finish(s, e);
        }
        static StoryEvent? Step(GameSession s, HexCoordinate hex) { s.PlaceAt(hex); return StoryDirector.EventOnStep(s, hex, true); }

        Run("Ejderhalar: altı kimlik, Azrathor hiç görünmez", () =>
        {
            Assert(Dragons.All.Length == 6 && Dragons.All.Select(x => x.Name).Distinct().Count() == 6, "Altı ejderha olmalı.");
            Assert(!StoryCatalog.All.Any(x => x.Id.Contains("azrathor")) && Dragons.Rumors.Count(x => x.Dragon == "azrathor") == 3, "Azrathor yalnız üç izdir.");
            var s = Start();
            var traces = Dragons.Rumors.Where(x => x.Dragon == "azrathor").ToArray();
            Assert(traces.All(x => Dragons.At(s, x.Room, x.Point) is null), "Hiç ejderha tanımayan oyuncu izi anlayamaz.");
            s.Story.SetFlag("dragon:met:naerys");
            foreach (var trace in traces) Assert(Dragons.At(s, trace.Room, trace.Point) == trace && Dragons.Hear(s, trace) && !Dragons.Hear(s, trace), "İz bir kez yazılmalı.");
            Assert(Dragons.Met(s.Story, "azrathor") && Dragons.Lair(s, "azrathor") is null, "Üç iz sayfayı açar, yer göstermez.");
        });
        Run("Ejderhalar: Seralyth dördüncü sesi her yolda bulur", () =>
        {
            foreach (bool lucky in new[] { true, false })
            {
                var s = Start();
                Dragons.Hear(s, Dragons.Rumors.Single(x => x.Dragon == "seralyth"));
                var e = Play(s, Step(s, Dragons.PeakHex), "dragon-seralyth", "leave");
                Assert(e is null && StoryDirector.EventOnSearch(s, Dragons.PeakHex) is null, "Ayrılan aynı gün geri çağrılmamalı.");
                s.AdvanceHours(24);
                e = Play(s, Step(s, Dragons.PeakHex), "dragon-seralyth", "listen");
                e = Play(s, e, "dragon-seralyth-count", "tracks", new D20Roll(lucky ? 20 : 1, 0));
                Assert(Play(s, e, "dragon-seralyth-four", "rest") is null && s.Player.Health == s.Player.MaxHealth, "Gece bitmeli.");
                Assert(s.Player.Inventory.Items.Count(x => x.Name == Dragons.Scale) == 1 && Step(s, Dragons.PeakHex) is null, "Pul bir kez verilir.");
            }
        });
        Run("Ejderhalar: Vhorag gerçek keseyi sorar", () =>
        {
            var spots = new HashSet<int>();
            for (int day = 0; day < 3; day++)
            {
                var s = Start();
                s.AdvanceHours(24 * day);
                s.Player.Gold = 4;
                Dragons.Hear(s, Dragons.Rumors.Single(x => x.Dragon == "vhorag"));
                s.PlaceAt(SlateMines.Entrance);
                var e = StoryCatalog.Find("dragon-vhorag")!;
                Assert(e.CanTrigger(s) && StoryText.Format(s, e.Pages[0]).Contains($"{s.Day} gündür"), "Sayfa gerçek günü yazmalı.");
                e = Play(s, e, "dragon-vhorag", "count")!;
                var labels = e.Choices.Select(x => StoryText.Format(s, x.Label)).ToArray();
                spots.Add(Array.IndexOf(labels, "4 altın"));
                Assert(labels.Distinct().Count() == 3 && labels.All(x => !x.Contains('{') && !x.StartsWith('-')), "Üç ayrı cevap olmalı: " + string.Join(", ", labels));
                Play(s, e, e.Id, "right");
                Assert(s.Player.Gold == 24, "Doğru cevap ödüllenmeli.");
            }
            Assert(spots.Count == 3 && !spots.Contains(-1), "Doğru cevabın yeri değişmeli.");
        });
        Run("Ejderhalar: Elarion ormanın her sonucunda başka konuşur", () =>
        {
            var pages = new HashSet<string>();
            foreach (string ending in new[] { RootsQuest.Burn, RootsQuest.Boats, RootsQuest.Forget })
            {
                var s = Start();
                Assert(Step(s, Dragons.GroveHex)?.Id.StartsWith("dragon-") != true, "Karardan önce koru sessizdir.");
                s.Story.SetFlag(RootsQuest.Ending, ending);
                var e = Step(s, Dragons.GroveHex);
                Assert(e?.Id == "dragon-elarion-" + ending && pages.Add(e.Pages[0]), ending);
                Assert(!string.Join(" ", e!.Pages.Concat(e.Choices.Select(x => x.SuccessText))).Contains("Elenor"), "Ressam erken tanıtılmamalı.");
                Play(s, e, e.Id, e.Choices[0].Id);
                Assert(Dragons.Met(s.Story, "elarion") && Step(s, Dragons.GroveHex) is null, "Bir kez anlatılır.");
            }
        });
        Run("Ejderhalar: Kharzeth isteğe bağlı ve ikinci Vaelor’dan ağır", () =>
        {
            var s = Start();
            Dragons.Hear(s, Dragons.Rumors.Single(x => x.Dragon == "kharzeth"));
            Assert(Play(s, Step(s, Dragons.CraterHex), "dragon-kharzeth", "back") is null, "Dönüş serbest olmalı.");
            s.AdvanceHours(24);
            var e = Play(s, Step(s, Dragons.CraterHex), "dragon-kharzeth", "fight");
            var fight = (CombatStoryEvent)e!;
            Assert(fight.FleeAllowed, "Kaçılabilmeli.");
            fight.Flee(s);
            Assert(Step(s, Dragons.CraterHex)?.Id == "dragon-kharzeth", "Kaçan yeniden deneyebilmeli.");
            // İki patron da aynı kahraman, donanım, seviye ve tohumla ölçülür.
            foreach (var gear in Enum.GetValues<PartyReport.Gear>())
            {
                double Wins(string name) => BossClasses.Average(type => PartyReport.Measure(type, PartyReport.Bosses.Single(x => x.Name == name), 0, 200, gear).Wins);
                double vaelor = Wins("İkinci Vaelor"), ash = Wins("Kharzeth");
                Console.WriteLine($"  {gear} kazanma: Vaelor %{vaelor:0}, Kharzeth %{ash:0}");
                Assert(ash < vaelor - 8 && ash > 25, $"{gear}: Kharzeth daha zor ama yenilebilir olmalı ({vaelor:0} / {ash:0}).");
            }
        });
        Run("Baş düşmanlar: son savaş kolay geçilmez, kimseyi de kilitlemez", () =>
        {
            var last = PartyReport.Bosses.Single(x => x.Name == "İkinci Vaelor");
            foreach (string type in BossClasses)
            {
                var alone = PartyReport.Measure(type, last, 0, 240);
                Assert(alone.Wins > 60 && alone.Rounds is > 4 and < 11 && alone.HeroTaken > 10, $"{type}: %{alone.Wins}, {alone.Rounds} tur, {alone.HeroTaken} hasar.");
                // Yan görevlere girmemiş, düşük seviyeli ve yalnız normal vuran oyuncu da geçebilmeli. Yenilen aynı savaştan sürer.
                var plain = PartyReport.Measure(type, last with { Level = 4 }, 0, 240, PartyReport.Gear.Plain);
                Assert(plain.Wins > 50, $"{type}: sade oyuncu %{plain.Wins}.");
                foreach (int friends in new[] { 1, 2 })
                {
                    var together = PartyReport.Measure(type, last, friends, 240);
                    Assert(together.Wins >= alone.Wins - 4, $"{type}: {friends} yoldaş zarar veriyor ({alone.Wins} / {together.Wins}).");
                }
            }
            // Seviye atlamak düşmanı geride bırakmaz: Göz Piskoposu, Vaelor ve Kharzeth öteki baş düşmanlar gibi oyuncuyla büyür.
            foreach (string id in new[] { "eye-bishop-fight", "vaelor-final-fight", "dragon-kharzeth-battle", "ash-titan", "pine-battle", "post-battle", "lamp-battle", "mine-fight" })
            {
                int Health(int level) { var s = PrologueDoneSession(); s.Player.RestoreProgression(level, 0, -1); return ((CombatStoryEvent)StoryCatalog.Find(id)!).CreateEnemy(s).MaxHealth; }
                Assert(Health(8) > Health(4) && Health(4) > Health(1), id + " seviyeyle büyümüyor.");
            }
        });
        Run("Baş düşmanlar: ölçüm katalogdaki bütün savaşları oyundaki vuruşla oynatır", () =>
        {
            // Yazılı yenilgi olan ilk Vaelor savaşı ölçüme girmez.
            string[] all = [.. StoryCatalog.All.OfType<CombatStoryEvent>().Where(x => x.FateStrikeEventId is null).Select(x => x.Id).Order()];
            Assert(PartyReport.Bosses.Select(x => x.Story!).Order().SequenceEqual(all), "Ölçülmeyen hikâye savaşı: " + string.Join(", ", all));
            Assert(all.Length == 9, $"Sekiz hikâye savaşı ve Kharzeth beklenirken {all.Length} savaş var.");
        });
        Run("Üçüncü kıta: sıra, sayı ve üç sonuç", () =>
        {
            // wrong: yanlış söylenen kıta sayısı. İkincisinde miço suya düşer.
            foreach (var (end, wrong, ask) in new[] { (ThirdVerse.Trial, 0, true), (ThirdVerse.Trial, 1, false), (ThirdVerse.Deal, 2, false), (ThirdVerse.Chest, 3, true) })
            {
                var s = Start();
                s.Player.Gold = 0;
                s.Player.RestoreProgression(10, 0, -1);
                s.Player.Heal(200);
                var e = Play(s, Step(s, ThirdVerse.Bay), "verse-captain", "take");
                foreach (var verse in ThirdVerse.Verses) e = Play(s, e, "verse-learn", verse.Id);
                Assert(e is null && ThirdVerse.At(s, "night"), "Üç kıta öğrenilince gece başlar.");
                e = Step(s, ThirdVerse.Bridges);
                for (int i = 0; i < wrong; i++)
                {
                    int health = s.Player.Health, day = s.Day;
                    e = Play(s, e, "verse-sing-1", i % 2 == 0 ? "pier" : "rope");
                    Assert(s.Player.Health == health - 4, "Yanlış kıtanın dalgası gelmedi.");
                    if (i != 1) continue;
                    Assert(e?.Id == "verse-overboard" && StoryDirector.EventOnSearch(s, ThirdVerse.Bridges)?.Id == "verse-overboard", "İkinci yanlışta kimse düşmedi.");
                    e = Play(s, e, "verse-overboard", end == ThirdVerse.Deal ? "rope" : "dive", new D20Roll(1, 0));
                    Assert(s.Story.Flags["verse:tobin"] == (end == ThirdVerse.Deal ? "dead" : "saved") && s.Day == day + 1, "Miçonun sonu yanlış.");
                }
                e = Play(s, e, "verse-sing-1", "wave");
                e = Play(s, e, "verse-sing-2", "rope");
                e = Play(s, e, "verse-sing-3", "pier");
                Assert(Dragons.Met(s.Story, "naerys") && ThirdVerse.At(s, "count"), "Naerys tanışmalı.");
                Assert(StoryDirector.EventOnSearch(s, ThirdVerse.Bridges)?.Id != "verse-count", "Kanıtlar okunmadan sayılamaz.");
                Assert(RoomNotes.Read(s, "06-08", "Gişe masası") is not null && RoomNotes.Read(s, "06-07", "Sabit masa") is not null, "Kanıt odada olmalı.");
                bool lost = end == ThirdVerse.Deal;
                e = Play(s, StoryDirector.EventOnSearch(s, ThirdVerse.Bridges), "verse-count", lost ? "14" : "12");
                var verdict = StoryCatalog.Find("verse-verdict")!;
                if (ask) foreach (string who in new[] { "brennar", "sorrel" }) e = Play(s, e, "verse-ask", who);
                Assert(verdict.Choices.Single(x => x.Id == "chest").IsShown(s) == ask && verdict.Choices.Single(x => x.Id == "trial").IsAvailable(s) == !lost, "Yanlış sayı ya da sorulmayan izin hükmü daraltmadı.");
                e = Play(s, e, "verse-ask", "go");
                e = Play(s, e, "verse-verdict", end);
                Assert(s.Player.Gold == 0 && s.Story.IsActive(ThirdVerse.Key), "Para erken geldi.");
                Play(s, e, "verse-pay", end == ThirdVerse.Chest ? "share" : "pay");
                Assert(ThirdVerse.Result(s) == end && s.Story.Quest(ThirdVerse.Key).Status == QuestStatus.Completed && s.Player.Gold == (end switch { ThirdVerse.Trial => 25, ThirdVerse.Deal => 40, _ => 0 }), end);
                Assert(s.Living.Reputation("coral") == (end switch { ThirdVerse.Trial => ask ? 3 : 0, ThirdVerse.Deal => -3, _ => 3 }), "Mercan güveni yanlış: " + end);
                Assert(Step(s, ThirdVerse.Bridges)?.Id != "verse-knocks", "Dönüş aynı gün değildir.");
                s.AdvanceHours(24);
                Play(s, Step(s, ThirdVerse.Bridges), "verse-knocks", "answer");
                Assert(StoryDirector.EventOnSearch(s, ThirdVerse.Bridges) is { Id: "verse-deck" } deck && deck.Choices.Single(x => x.Id == "rest").IsShown(s) == (end == ThirdVerse.Chest), "Gemiye dönülemedi.");
            }
        });
        Run("Babamın Evi: üç hüküm, üç gerekçe ve yanan ev", () =>
        {
            foreach (string end in new[] { FathersHouse.Stay, FathersHouse.Return, FathersHouse.Both })
            foreach (string ground in new[] { "marks", "carving", "garden" })
            {
                bool known = ground == "marks", stands = FathersHouse.Ground(end) == ground;
                var s = Start();
                if (known) s.Story.SetFlag("echo:heard:4");
                s.PlaceAt(SlateMines.Entrance);
                var door = StoryCatalog.Find(known ? "house-door-known" : "house-door")!;
                Assert(door.CanTrigger(s) && !StoryCatalog.Find(known ? "house-door" : "house-door-known")!.CanTrigger(s), "Tek kapı sahnesi açılmalı.");
                Play(s, door, door.Id, "take");
                foreach (string point in new[] { "Kalın kapı", "Elf oyması", "Bahçe yolu" }) Assert(RoomNotes.Read(s, "06-16", point) is not null, point);
                Assert(RoomNotes.Read(s, "06-16", "Elf oyması") is not null, "İz hükümden önce yeniden okunmalı.");
                var e = StoryCatalog.Find("house-talk");
                e = Play(s, e, "house-talk", "go");
                Assert(!e!.Choices.Single(x => x.Id == "both").IsShown(s), "Ortak ev iki konuşma ister.");
                Assert(!StoryText.Format(s, e.Pages[0]).Contains('{'), "Sınır tanığı yazılmalı.");
                e = Play(s, e, "house-verdict", "talk");
                foreach (string who in new[] { "zhara", "ithriel" }) e = Play(s, e, "house-talk", who);
                e = Play(s, e, "house-talk", "go");
                e = Play(s, e, "house-verdict", end);
                e = Play(s, e, "house-reason", "back");
                e = Play(s, e, "house-verdict", end);
                int gold = s.Player.Gold;
                e = Play(s, e, "house-reason", ground);
                Assert(FathersHouse.Result(s) == (stands ? end : FathersHouse.Burnt) && s.Player.Gold == gold, $"{end}/{ground}");
                if (stands)
                {
                    Play(s, e, "house-pay", "pay");
                    Assert(s.Player.Gold == gold + (end == FathersHouse.Both ? 30 : 15) && s.Living.Reputation("slate") == (end == FathersHouse.Both ? 3 : 1), "Hakem ücreti yanlış.");
                }
                else
                {
                    Play(s, e, "house-fire", "look");
                    Assert(StoryDirector.Urgent(s) is null && s.Living.Reputation("slate") == -3, "Yanan evin bedeli yanlış.");
                }
                Assert(s.Story.Quest(FathersHouse.Key).Status == (stands ? QuestStatus.Completed : QuestStatus.Failed), "Görev kapanmadı.");
                Assert(!StoryCatalog.Find("house-verdict")!.CanTrigger(s) && !StoryCatalog.Find("house-talk")!.CanTrigger(s) && !StoryCatalog.Find("house-reason")!.CanTrigger(s), "Hüküm bir kez verilir.");
            }
        });
        Run("Hikâye: açılabilen her sahnenin her seçimi hatasız çözülür", () =>
        {
            // Bütün görevler başlamış ama hiçbiri bitmemiş bir oyun. Kapanış sahnesi sonucu yazılmadan açılırsa burada düşer.
            int tried = 0;
            foreach (bool started in new[] { false, true })
            foreach (var story in StoryCatalog.All.Where(x => x is DialogueStoryEvent or SkillCheckStoryEvent))
                for (int i = 0; i < story.Choices.Count; i++)
                {
                    var s = Start();
                    if (started) foreach (var quest in s.Story.Quests.Values) quest.Start();
                    var choice = story.Choices[i];
                    if (!story.CanTrigger(s) || !choice.IsAvailable(s)) continue;
                    foreach (int raw in choice.Check is null ? [10] : new[] { 1, 20 })
                    {
                        var run = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                        try { story.Resolve(run, choice, choice.Check is null ? null : new D20Roll(raw, 0)); tried++; }
                        catch (Exception e) when (e is KeyNotFoundException or NullReferenceException or InvalidOperationException) { throw new InvalidOperationException($"{story.Id}/{choice.Id}: {e.Message}"); }
                    }
                }
            Assert(tried > 100, "Yeterince sahne denenmedi: " + tried);
        });
        Run("Gizli hikâyeler: ana hikâye hiçbirini istemez", () =>
        {
            string[] ours = ["dragon-", "verse-", "house-", "echo-"];
            foreach (var e in StoryCatalog.CampaignEvents)
                Assert(!e.Next.Any(x => ours.Any(x.StartsWith)), $"{e.Id} gizli hikâyeye bağlı.");
            Assert(StoryCatalog.All.Where(x => ours.Any(x.Id.StartsWith)).All(x => x.Next.All(n => StoryCatalog.Find(n) is not null)), "Kopuk bağ.");
        });
    }
}
