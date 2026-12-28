using System.Reflection;
using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 09 · sekiz ibadet, bir kez sayılan davranış, süreli tek kutsama, söz ve kefaret, düşler, inançsız yol.
internal static partial class Program
{
    private static void FaithTests()
    {
        static GameSession Fresh() => PrologueDoneSession();
        static GameSession Reload(GameSession s) => GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static string State(GameSession s) => string.Join("\n", s.Flags.Where(x => x.Key.StartsWith("faith:", StringComparison.Ordinal)).OrderBy(x => x.Key, StringComparer.Ordinal).Select(x => x.Key + "=" + x.Value));
        static FixedDiceRoller Die(params int[] raw) => new(raw);

        // Bir davranışı oyundaki kendi kaydıyla kurar. Kimliği bilinmeyen davranış testi düşürür, yeni eklenen unutulmaz.
        static GameSession Did(string deed)
        {
            var s = Fresh();
            foreach (string flag in new[] { "prologue:survivor-saved", "prologue:survivor-lost", "knowledge:vaelor-early", "prologue:trail-found" }) s.Story.Flags.Remove(flag);
            void Story(string key, string value = "1") => s.Story.SetFlag(key, value);
            void Flag(string key, string value) => s.Flags[key] = value;
            void Finish(string quest) { s.Story.Quest(quest).Start(); s.Story.Quest(quest).Complete(); }
            void Fail(string quest, string note) { s.Story.Quest(quest).Start(); s.Story.Quest(quest).Fail(note); }
            void Town(string quest, string outcome) => Flag($"living:living-{quest}:outcome", outcome);
            void Group(string id, string verdict) => Flag("guild:state:" + id, JsonSerializer.Serialize(new GuildState { Id = id, Status = "member", Rank = 3, Verdict = verdict, Step = "done" }));
            void Crime(CrimeCase c) => Flag("crime:case:" + c.Id, JsonSerializer.Serialize(c));
            CrimeCase theft = new() { Id = 1, Town = "greenford", Place = "market", Victim = "tuccar", Goods = "Meşale", Value = 4, Taken = true, Hour = s.TotalHours };
            switch (deed)
            {
                case "caravan-saved": Story("prologue:survivor-saved"); break;
                case "caravan-lost": Story("prologue:survivor-lost"); break;
                case "caravan-map": Story("knowledge:vaelor-early"); break;
                case "caravan-trail": Story("prologue:trail-found"); break;
                case "flour-both": Story("flour:bread"); Story("flour:sponsor"); break;
                case "flour-village": Story("flour:bread"); break;
                case "flour-soldiers": Story("flour:sponsor"); break;
                case "road-help": s.PlaceAt(StoryCatalog.Greenford); s.Living.RecordEncounter(EncounterCatalog.All.Single(x => x.EncounterId == "caravan-wheel"), "caravan-wheel:careful", true); break;
                case "camp-guest": s.PlaceAt(StoryCatalog.Greenford); s.Living.RecordGuest("Plains", "Yolcu"); break;
                case "deer": Flag("encounter:trapped-animal", "trapped-animal:careful:success"); break;
                case "grave-kept": Flag("encounter:forgotten-grave", "forgotten-grave:careful:success"); break;
                case "grave-dug": Flag("encounter:forgotten-grave", "forgotten-grave:bold:success"); break;
                case "root-stone-peace": Story("waystone:root:mode", "cleanse"); break;
                case "root-stone-bound": Story("waystone:root:mode", "bind"); break;
                case "root-stone-seized": Story("waystone:root:mode", "seize"); break;
                case "sky-stone-guarded": Story("waystone:sky:mode", "protect"); break;
                case "sky-stone-seized": Story("waystone:sky:mode", "seize"); break;
                case "sun-stone-shared": Story("waystone:sun:mode", "share"); break;
                case "sun-stone-stolen": Story("waystone:sun:mode", "steal"); break;
                case "roots-burned-warned": Story(RootsQuest.Ending, RootsQuest.Burn); Story("kok:warned"); break;
                case "roots-burned": Story(RootsQuest.Ending, RootsQuest.Burn); break;
                case "roots-ferried": Story(RootsQuest.Ending, RootsQuest.Boats); Story("kok:boatmen"); break;
                case "roots-left-three": Story(RootsQuest.Ending, RootsQuest.Boats); Story("kok:rescue", "left"); break;
                case "flour-purple": Story("flour:bad", "purple"); Fail(FlourCartQuest.Key, "Mor un."); break;
                case "bell-late": Story("bell:dead"); break;
                case "toll-burnt": Story("ford:end", "burnt"); break;
                case "lamp-dark": Story("lamp:end", "dark"); break;
                case "roots-late": Story(RootsQuest.Ending, RootsQuest.Boats); Story("kok:rescue", "late"); break;
                case "roots-forgotten": Story(RootsQuest.Ending, RootsQuest.Forget); break;
                case "bell-broken": Finish(BellQuest.Key); Story("bell:broken"); break;
                case "bell-spared": Finish(BellQuest.Key); Story("bell:spared"); break;
                case "bell-restored": Finish(BellQuest.Key); Story("bell:restored"); break;
                case "toll-honest": Story("ford:end", "repair"); break;
                case "toll-bribed": Story("ford:end", "bribe"); break;
                case "lamp-shared": Story("lamp:end", "silk"); break;
                case "lamp-receipt": Story("lamp:proof"); break;
                case "lamp-hush": Finish(LanternSpur.Office); break;
                case "spider-killed": Story("lamp:end", "battle"); break;
                case "chick-flew": Story("pine:end", "launch"); break;
                case "mother-driven": Story("pine:end", "driven"); break;
                case "shepherd-child": Story("dragon:seralyth:child"); break;
                case "crater-freed": Story("dragon:kharzeth:free"); break;
                case "serpent-spared": Story("mine:open"); break;
                case "serpent-killed": Story("mine:open"); Story("mine:slain"); break;
                case "miners-share": Story("mine:bed"); break;
                case "raft-together": Story("ash:ending", "loop"); break;
                case "giant-felled": Story("ash:ending", "victory"); break;
                case "village-drowned": Story("ash:ending", "spill"); break;
                case "postman-named": Story("post:ending", "name"); break;
                case "postman-fought": Story("post:ending", "battle"); break;
                case "verse-trial": Story(ThirdVerse.Ending, ThirdVerse.Trial); Story("verse:ask:sorrel"); break;
                case "verse-trial-unasked": Story(ThirdVerse.Ending, ThirdVerse.Trial); break;
                case "verse-chest": Story(ThirdVerse.Ending, ThirdVerse.Chest); break;
                case "verse-deal": Story(ThirdVerse.Ending, ThirdVerse.Deal); break;
                case "verse-tobin": Story("verse:tobin", "dead"); break;
                case "house-burnt": Story(FathersHouse.Ending, FathersHouse.Burnt); break;
                case "house-both": Story(FathersHouse.Ending, FathersHouse.Both); break;
                case "house-stay": Story(FathersHouse.Ending, FathersHouse.Stay); break;
                case "house-return": Story(FathersHouse.Ending, FathersHouse.Return); break;
                case "names-returned": Finish(StoryCatalog.RefugeesQuest); break;
                case "names-lost": Fail(StoryCatalog.RefugeesQuest, "Adlar sisle silindi."); break;
                case "names-passed": Fail(StoryCatalog.RefugeesQuest, "Mültecileri geride bıraktın."); break;
                case "patrol-freed": Finish(StoryCatalog.PatrolQuest); break;
                case "patrol-lost": Fail(StoryCatalog.PatrolQuest, "Devriye silindi."); break;
                case "patrol-left": Fail(StoryCatalog.PatrolQuest, "Devriyeyi geride bıraktın."); break;
                case "confessed": Crime(theft with { Stage = CrimeStage.Found }); s.Justice.ActCase(1, "confess", Die(20)); break;
                case "returned": Crime(theft with { Stage = CrimeStage.Closed, Fate = "returned", Settled = true }); break;
                case "sentence-served": Crime(theft with { Stage = CrimeStage.Closed, Fate = "served", Settled = true }); break;
                case "still-mine": Crime(theft); break;
                case "wrong-man": Crime(theft with { Stage = CrimeStage.Misnamed }); break;
                case "cleared": Crime(theft with { Innocent = true, Stage = CrimeStage.Closed, Fate = "cleared" }); break;
                case "bullied": s.Living.PressWitness("greenford", "tuccar", Die(20)); break;
                case "first-cup": Group("merchants", "third"); break;
                case "water-priced": Group("merchants", "sign"); break;
                case "list-burned": Group("thieves", "burn"); break;
                case "list-sold": Group("thieves", "sell"); break;
                case "recipe-shared": Group("academy", "publish"); break;
                case "recipe-sold": Group("academy", "sell"); break;
                case "grain-shared": Group("mercs", "village"); break;
                case "scale-buried": Group("hunters", "bury"); break;
                case "scale-measured": Group("hunters", "measure"); break;
                case "stone-truth": Group("drakmor", "truth"); break;
                case "stone-lie": Group("drakmor", "blame"); break;
                case "eighteen-handfuls": Flag("living:" + LivingWorld.LedgerId + ":status", "completed"); break;
                case "root-model": s.Story.MarkCompleted("kok-model"); break;
                case "craft-advice": s.Living.RecordCraft("amber-yerli", true); break;
                case "two-friends": Flag("living:living-pair-amber:outcome", "peace"); break;
                case "empty-stool": Town("empty-chair", "chair-shared"); break;
                case "nineteen-names": Town("six-hours-of-tide", "names-read"); break;
                case "ship-silent": Town("six-hours-of-tide", "nothing-said"); break;
                case "guards-paid": Town("unpaid-guards", "wages-paid"); break;
                case "guard-slain": Town("unpaid-guards", "halvard-killed"); break;
                case "friend-named": Town("cut-nets", "wren-named"); break;
                case "bootless-man": Town("man-in-the-ledger", "joss-stays"); break;
                case "true-letters": Town("red-thread-letters", "letters-corrected"); break;
                case "kind-letters": Town("red-thread-letters", "letters-continue"); break;
                case "donkey-house": Town("house-left-to-a-donkey", "house-opened"); break;
                case "night-flower": Town("once-a-year-bloom", "yearly-harvest"); break;
                case "tinners": Town("thin-bowls", "apprentices"); break;
                case "mirror-school": Town("floor-behind-mirrors", "mirror-classroom"); break;
                case "night-kitchen": Town("who-takes-the-chair", "who-hurts"); break;
                case "kept-notebook": Story(PainterVisit.Told, PainterVisit.Whole); break;
                case "torn-page": Story(PainterVisit.Told, PainterVisit.Records); break;
                default: throw new InvalidOperationException("Davranış için kurulum yok: " + deed);
            }
            return s;
        }
        // Tapınakta anlatıp söz verir. Ağır davranışta önce emek ister.
        static GameSession Sworn(string god, string? deed = null)
        {
            deed ??= Faith.Deeds.First(x => x.For(god)?.Good == true).Id;
            var s = Did(deed);
            Assert(Faith.Swear(s, god, deed), $"{god} sözü verilemedi: {deed}");
            return s;
        }

        Run("İnanç: sekiz tanrı, sekiz ayrı yer, dokuzuncu yok", () =>
        {
            string[] ids = ["aharon", "nymera", "tharok", "sylvaera", "vaelith", "morveth", "eryndra", "chronar"];
            Assert(Faith.All.Select(x => x.Id).SequenceEqual(ids), "Kimlikler ve sıra");
            Assert(Faith.All.Select(x => x.Hex).Distinct().Count() == 8 && Faith.All.Select(x => x.Gift).Distinct().Count() == 8 && Faith.All.Select(x => x.Vow).Distinct().Count() == 8 && Faith.All.Select(x => x.Labor).Distinct().Count() == 8, "Her tapınak kendine özgü olmalı.");
            var s = Fresh();
            foreach (var god in Faith.All)
            {
                Assert(s.Map.Get(god.Hex) is { IsLocked: false } && RoadNetwork.World.FindPath(s.RoadNode, RoadNetwork.World.Stop(god.Hex), s.Map).Count > 0, god.Name + " tapınağına yürünemiyor.");
                Assert(god.Hours is >= 48 and <= 72 && god.LaborHours is > 0 and <= 8 && (god.Shadow == "") == (god.ShadowText == ""), god.Name + " süreleri");
                foreach (var voice in new[] { god.Keeper, god.Other }) Assert(voice.Art == "" || File.Exists(voice.Art), voice.Art);
            }
        });

        Run("İnanç: her davranış gerçek kaydından okunur, kurulmadan görünmez", () =>
        {
            Assert(Faith.Deeds.Select(x => x.Id).Distinct().Count() == Faith.Deeds.Length && Faith.Deeds.Select(x => x.Title).Distinct().Count() == Faith.Deeds.Length, "Yinelenen davranış");
            foreach (var deed in Faith.Deeds)
            {
                var s = Did(deed.Id);
                Assert(deed.When(s), deed.Id + " kendi kaydıyla görünmedi.");
                Assert(deed.Readings.Select(x => x.God).Distinct().Count() == deed.Readings.Length && deed.Readings.All(x => Faith.All.Any(g => g.Id == x.God) && x.Keeper.StartsWith('“')), deed.Id + " yorumları");
                Assert(deed.When(Reload(s)), deed.Id + " kayıttan sonra kayboldu.");
                foreach (var reading in deed.Readings) Assert(Faith.Stories(s, reading.God).Contains(deed) && Faith.Open(s, deed, reading.God) == reading.Good, deed.Id + " · " + reading.God);
            }
            var empty = Fresh();
            foreach (string flag in empty.Story.Flags.Keys.Where(x => x.StartsWith("prologue:", StringComparison.Ordinal) || x.StartsWith("knowledge:", StringComparison.Ordinal)).ToArray()) empty.Story.Flags.Remove(flag);
            Assert(Faith.Deeds.All(x => !x.When(empty)), "Yapılmamış davranış göründü: " + string.Join(", ", Faith.Deeds.Where(x => x.When(empty)).Select(x => x.Id)));
            foreach (var god in Faith.All) Assert(Faith.Deeds.Count(x => x.For(god.Id) is not null) >= 12, god.Name + " için az davranış var.");
        });

        Run("İnanç: aynı davranış bağlamına ve kapısına göre başka anlam taşır", () =>
        {
            // Uyararak yakmak ile habersiz yakmak ayrı davranışlardır. Kurtarmak için kullanılan mühür keyfî yıkımla eş tutulmaz.
            Assert(!Faith.Deed("roots-burned").When(Did("roots-burned-warned")) && !Faith.Deed("roots-burned-warned").When(Did("roots-burned")), "Kökiskele bağlamı karıştı.");
            Assert(Faith.Deed("roots-burned-warned").For("eryndra")!.Good && !Faith.Deed("roots-burned-warned").For("sylvaera")!.Good && !Faith.Deed("roots-burned").For("nymera")!.Good, "İki tapınak aynı yangına aynı bakmamalı.");
            // Denenip olmayan ile hiç denenmeyen ayrıdır.
            Assert(!Faith.Deed("patrol-left").When(Did("patrol-lost")) && !Faith.Deed("names-passed").When(Did("names-lost")), "Deneyen, bırakıp giden sayıldı.");
            Assert(Faith.Deed("patrol-lost").For("tharok")!.Good && !Faith.Deed("patrol-left").For("tharok")!.Good, "Devriye");
            Assert(Faith.Deeds.Count(x => x.Readings.Any(r => r.Good) && x.Readings.Any(r => !r.Good)) >= 25, "Karşıt yorumlu davranış az.");
            Assert(Faith.Deeds.SelectMany(x => x.Readings).Count(x => x.Other != "") >= 80, "İkinci kişinin yorumu az.");
        });

        Run("İnanç: bir davranış tek tapınakta ve bir kez söze dönüşür", () =>
        {
            foreach (var deed in Faith.Deeds.Where(x => x.Readings.Count(r => r.Good) >= 2))
            {
                var s = Did(deed.Id);
                string first = deed.Readings.First(x => x.Good).God, second = deed.Readings.Last(x => x.Good).God;
                Assert(Faith.Swear(s, first, deed.Id) && !Faith.Swear(s, first, deed.Id) && !Faith.Swear(s, second, deed.Id), deed.Id + " iki kez sayıldı.");
                Assert(!Faith.Stories(s, second).Contains(deed) && Faith.Echoed(s, second).Contains(deed) && Faith.ToldTo(s, deed.Id) == first, deed.Id + " öteki tapınakta yalnız dinlenmeli.");
                s = Reload(s);
                Assert(!Faith.Swear(s, second, deed.Id) && Faith.Vow(s)!.God == first, deed.Id + " kayıttan sonra yeniden sayıldı.");
            }
            // Olmayan, ödenmemiş ya da uydurma davranışla söz verilemez.
            var none = Fresh();
            Assert(!Faith.Swear(none, "tharok", "giant-felled") && !Faith.Swear(none, "tharok", "uydurma") && State(none) == "", "Yapılmamış davranış sayıldı.");
        });

        Run("İnanç: ağır davranış önce emek ister, emek bir kez ödenir", () =>
        {
            foreach (var deed in Faith.Deeds)
                foreach (var reading in deed.Readings.Where(x => !x.Good))
                {
                    var s = Did(deed.Id);
                    var god = Faith.Find(reading.God);
                    int hour = s.TotalHours;
                    Assert(!Faith.Swear(s, god.Id, deed.Id) && Faith.Atone(s, god.Id, deed.Id), $"{deed.Id} · {god.Id} emek istemedi.");
                    Assert(s.TotalHours == hour + god.LaborHours && !Faith.Atone(s, god.Id, deed.Id), "Emek iki kez ödendi: " + deed.Id);
                    s = Reload(s);
                    if (deed.Id == "wrong-man") continue;   // Şüphe birkaç günde kendiliğinden düşer, o zaman anlatacak bir şey kalmaz.
                    Assert(Faith.Swear(s, god.Id, deed.Id) && Faith.Current(s) == god.Id, $"{deed.Id} · {god.Id} emekten sonra söz verilemedi.");
                }
        });

        Run("İnanç: sekiz ibadetin her seçimi bir kez işler, inanç istemez", () =>
        {
            (string God, string[] Choices)[] ways =
            [
                ("aharon", ["equal", "need", "paid"]), ("nymera", ["person:3", "nobody:1", "you:0", "person:2"]), ("tharok", ["toward", "self", "across"]), ("sylvaera", ["bury", "eat", "leave"]),
                ("vaelith", ["fact:socks", "ask"]), ("morveth", ["whisper", "nothing"]), ("eryndra", ["hide", "open", "sit"]), ("chronar", ["keep:breath", "keep:map"])
            ];
            Assert(ways.Select(x => x.God).SequenceEqual(Faith.All.Select(x => x.Id)), "Sekiz ibadet");
            foreach (var (god, choices) in ways)
                foreach (string choice in choices)
                {
                    var s = Fresh();
                    int hour = s.TotalHours;
                    string[] lines = Faith.Rite(s, god, choice);
                    Assert(lines.Length >= 2 && Faith.LastRite(s, god) == choice && Faith.Visited(s, god), $"{god} {choice}");
                    Assert(s.TotalHours - hour == (god == "nymera" ? choice[^1] - '0' : 0), god + " süresi");
                    Assert(Faith.Current(s) == "" && Faith.Vow(s) is null && Faith.Calm(s), "İbadet inanç yazdı ya da rahatlatmadı.");
                    string before = State(s);
                    Assert(!Faith.CanRite(s, god) && Faith.Rite(s, god, choice).Length == 1 && State(s) == before, god + " aynı gün iki kez işledi.");
                    Assert(!Faith.CanRite(Reload(s), god), "Kayıt günlük ibadeti sıfırladı.");
                    s.AdvanceHours(72);
                    Assert(Faith.CanRite(s, god) && !Faith.Calm(s) && Faith.Welcome(s, god).Length > 0 && !Faith.Welcome(s, god).Contains(Faith.Find(god).Arrive[0]), god + " dönüşü");
                }
            Assert(Throws(() => Faith.Rite(Fresh(), "aharon", "hepsi benim")) && Throws(() => Faith.Rite(Fresh(), "nymera", "person:9")), "Uydurma seçim kabul edildi.");
            var garden = Fresh();
            Faith.Rite(garden, "sylvaera", "bury");
            garden.AdvanceHours(47);
            Assert(!Faith.Sprouted(garden), "Filiz erken çıktı.");
            garden.AdvanceHours(1);
            Assert(Faith.Sprouted(Reload(garden)), "Filiz çıkmadı.");
        });

        Run("İnanç: keşişin defteri bazen yanlış okur, aynı gün bir kez sorulur", () =>
        {
            int right = 0, wrong = 0;
            foreach (int days in Enumerable.Range(1, 4))
            {
                var s = Fresh();
                Faith.Rite(s, "chronar", "keep:breath");
                Assert(Faith.Quiz(s) is null, "Aynı gün soruldu.");
                s.AdvanceHours(24 * days);
                var quiz = Faith.Quiz(s)!.Value;
                Assert(Faith.Quiz(Reload(s)) == quiz, "Yükleme soruyu değiştirdi.");
                if (quiz.True) right++; else wrong++;
                Assert(Faith.AnswerQuiz(s, true) != "" && Faith.Quiz(s) is null && Faith.AnswerQuiz(s, false) == "", "İkinci cevap alındı.");
            }
            Assert(right > 0 && wrong > 0, "Defter hep aynı okuyor.");
        });

        // ---- Sözler ----
        // Her tanrının sözünü oyundaki gerçek eylemle bozar ya da yerine getirir.
        static void Act(GameSession s, string god)
        {
            HexCoordinate Wild(Biome biome) => s.Map.Tiles.Values.Where(t => t.Biome == biome && !t.IsForcedCombat && !t.IsPermanentObstacle && !t.HasQuest && t.Region is null && WorldLocationCatalog.FindAt(t) is null &&
                !FrontierRegion.IsOpenWater(t.Coordinate) && StoryDirector.EventOnSearch(s, t.Coordinate) is null).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate;
            switch (god)
            {
                case "aharon": s.Justice.Commit(s.Justice.PlanTheft("greenford", LocationService.Market, ShopCatalog.Market.First(x => x.Id == "torch")), Die(20)); break;
                case "nymera": s.PlaceAt(Wild(Biome.Forest)); s.Camp.Sleep("watch"); break;
                case "tharok": s.Living.PressWitness("greenford", "ciftci", Die(20)); break;
                case "sylvaera": s.PlaceAt(Wild(Biome.Forest)); s.Camp.Fire("small", Die(20)); s.Camp.Pack("go"); break;
                case "vaelith": foreach (int i in Enumerable.Range(0, 3)) s.Story.SetFlag("room:05-04:" + i); break;
                case "morveth": s.Flags["social:told:deneme:tuccar"] = "1"; break;
                case "eryndra":
                    s.PlaceAt(Wild(Biome.Forest));
                    s.Camp.Fire("big", Die(20));
                    for (int seed = 0; s.Camp.Night?.Event != "visitor"; seed++)
                    {
                        Assert(seed < 900, "Ziyaretçi gelmedi.");
                        s.Flags["social:seed"] = seed.ToString();
                        if (s.Camp.PickForTest("sleep") == "visitor") s.Camp.Sleep("sleep");
                    }
                    s.Camp.Act("refuse", Die(10));
                    break;
                default: s.Flags["living:living-vapor-ledger:status"] = "active"; s.Living.Abandon("living-vapor-ledger"); break;
            }
        }

        Run("İnanç: sekiz söz de tutulur, süre dolunca kutsama biter", () =>
        {
            foreach (var god in Faith.All)
            {
                var s = Sworn(god.Id);
                int until = Faith.Vow(s)!.Until;
                Assert(until == s.TotalHours + god.Hours && Faith.Blessed(s, god.Id) && Faith.Current(s) == god.Id && !Faith.CanSwear(s, god.Id), god.Name + " kutsaması");
                if (god.Needs > 0) { Act(s, god.Id); s.AdvanceHours(1); Assert(Faith.Vow(s)?.Done == true, god.Name + " sözü yerine gelmedi."); }
                s = Reload(s);
                s.AdvanceHours(until - s.TotalHours - 1);
                Assert(Faith.Blessed(s, god.Id), god.Name + " kutsaması erken bitti.");
                s.AdvanceHours(1);
                Assert(!Faith.Blessed(s, god.Id) && Faith.Vow(s) is null && Faith.Kept(s, god.Id) == 1 && !Faith.Owes(s, god.Id) && Faith.Shadow(s) is null && s.Player.Favor is null, god.Name + " bitişi");
                Assert(Faith.TakeNews(s).Contains(god.Favor) && Faith.TakeNews(s) == "" && Faith.Current(s) == god.Id, god.Name + " haberi");
                s.AdvanceHours(200);
                Assert(Faith.Kept(s, god.Id) == 1, god.Name + " sözü iki kez sayıldı.");
            }
        });

        Run("İnanç: bozulan söz bir kez işler, kefaret kapatır", () =>
        {
            foreach (var god in Faith.All)
            {
                var s = Sworn(god.Id);
                if (god.Needs == 0) { Act(s, god.Id); s.AdvanceHours(1); }
                else s.AdvanceHours(god.Hours);
                Assert(Faith.Vow(s) is null && Faith.Owes(s, god.Id) && Faith.Broke(s, god.Id) == 1 && Faith.Kept(s, god.Id) == 0, god.Name + " sözü bozulmadı.");
                Assert((Faith.Shadow(s) is not null) == (god.Shadow != ""), god.Name + " gölgesi");
                string before = State(s);
                Assert(State(Reload(s)) == before, "Yükleme sözü yeniden değerlendirdi.");
                Assert(!Faith.CanSwear(s, god.Id) && Faith.JournalQuests(s).Any(x => x.Id == "faith-debt-" + god.Id && x.ActiveObjective!.Site == god.Hex), god.Name + " borcu günlükte yok.");
                int hour = s.TotalHours;
                Assert(Faith.Atone(s, god.Id) && s.TotalHours == hour + god.LaborHours && !Faith.Owes(s, god.Id) && Faith.Shadow(s) is null && s.Player.Favor is null, god.Name + " kefareti");
                Assert(!Faith.Atone(s, god.Id) && Faith.Broke(s, god.Id) == 1, "Kefaret iki kez ödendi.");
            }
            // Kefaret ödenmese de gölge süresi dolunca kalkar, borç kapıda bekler.
            var waits = Sworn("aharon");
            Act(waits, "aharon");
            waits.AdvanceHours(1);
            Assert(waits.Player.Favor is { Stat: BackgroundStat.Charisma, Amount: -1 }, "Gölge zarda görünmedi.");
            waits.AdvanceHours(Faith.ShadowHours);
            Assert(Faith.Shadow(waits) is null && waits.Player.Favor is null && Faith.Owes(waits, "aharon"), "Gölge süresi");
        });

        Run("İnanç: tanrı değiştirmek ve bırakmak kalıntı bırakmaz, suçu silmez", () =>
        {
            foreach (var from in Faith.All)
                foreach (var to in Faith.All.Where(x => x != from))
                {
                    string first = Faith.Deeds.First(x => x.For(from.Id)?.Good == true).Id, second = Faith.Deeds.First(x => x.For(to.Id)?.Good == true && x.Id != first && !Clashes(x.Id, first)).Id;
                    var s = Did(first);
                    Copy(Did(second), s);
                    Assert(Faith.Swear(s, from.Id, first) && Faith.Swear(s, to.Id, second), $"{from.Id} → {to.Id}: {first}, {second}");
                    Assert(Faith.Current(s) == to.Id && !Faith.Blessed(s, from.Id) && Faith.Blessed(s, to.Id) && !Faith.Owes(s, from.Id) && Faith.Kept(s, from.Id) == 0, $"{from.Id} kalıntısı");
                    var alone = Did(second);
                    Faith.Swear(alone, to.Id, second);
                    Assert(s.Player.Favor == alone.Player.Favor && Faith.SleepHours(s) == Faith.SleepHours(alone) && Faith.WoundHours(s, s.TotalHours) == Faith.WoundHours(alone, alone.TotalHours) &&
                        Faith.SmoothRoad(s, s.TotalHours) == Faith.SmoothRoad(alone, alone.TotalHours) && Faith.Beasts(s, 10) == Faith.Beasts(alone, 10) && Faith.Calm(s) == Faith.Calm(alone), $"{from.Id} etkisi {to.Id} üstünde kaldı.");
                }
            var sinner = Sworn("aharon");
            Act(sinner, "aharon");
            sinner.AdvanceHours(1);
            int fame = sinner.Living.Reputation("greenford"), cases = sinner.Justice.Cases.Length;
            sinner.Story.SetFlag("lamp:end", "silk");
            Assert(Faith.Swear(sinner, "sylvaera", "lamp-shared") && Faith.Shadow(sinner) is null && sinner.Player.Favor is null && Faith.Owes(sinner, "aharon"), "Geçiş gölgeyi kaldırmalı, borcu bırakmalı.");
            Faith.Leave(sinner);
            Assert(Faith.Current(sinner) == "" && Faith.Vow(sinner) is null && Faith.Beasts(sinner, 10) == 10 && sinner.Justice.Cases.Length == cases && sinner.Living.Reputation("greenford") == fame && Faith.Owes(sinner, "aharon"), "Bırakmak suçu ya da itibarı değiştirdi.");
            Assert(Faith.ToldTo(sinner, "lamp-shared") == "sylvaera" && !Faith.Swear(sinner, "sylvaera", "lamp-shared"), "Bırakmak davranışı geri verdi.");

            // İki davranışın kayıtlarını tek oturumda birleştirir. Aynı bayrağı iki ayrı değere kuran çiftler atlanır.
            static void Copy(GameSession source, GameSession target)
            {
                foreach (var (key, value) in source.Story.Flags) target.Story.Flags.TryAdd(key, value);
                foreach (var (key, value) in source.Flags) target.Flags.TryAdd(key, value);
                foreach (var (id, quest) in source.Story.Quests)
                    if (quest.Status == QuestStatus.Completed && target.Story.Quest(id).Status != QuestStatus.Completed) { target.Story.Quest(id).Start(); target.Story.Quest(id).Complete(); }
                foreach (string done in source.Story.CompletedEvents) target.Story.MarkCompleted(done);
            }
            static bool Clashes(string a, string b) { var s = Did(b); Copy(Did(a), s); return !Faith.Deed(a).When(s) || !Faith.Deed(b).When(s); }
        });

        // ---- Etkiler ----
        Run("İnanç: zar, savaş ve önizleme aynı sayıyı görür", () =>
        {
            foreach (var (god, stat, amount) in new[] { ("aharon", BackgroundStat.Charisma, 2), ("vaelith", BackgroundStat.Intelligence, 2), ("morveth", BackgroundStat.Dexterity, 2) })
            {
                var s = Sworn(god);
                int with = WorldEncounter.CheckBonus(s.Player, stat), other = WorldEncounter.CheckBonus(s.Player, BackgroundStat.Wisdom);
                Faith.Leave(s);
                Assert(with == WorldEncounter.CheckBonus(s.Player, stat) + amount && other == WorldEncounter.CheckBonus(s.Player, BackgroundStat.Wisdom), god + " zarı");
            }
            var fighter = Sworn("tharok");
            var enemy = new BiomeEnemyNpc("Eşkıya", "deneme", 20, 12, new FighterClass(), 0, Biome.Plains);
            var forecast = CombatService.Forecast(fighter.Player, enemy, 0, 6);
            var roll = new CombatService(Die(10, 3)).Attack(fighter.Player, enemy);
            Assert(roll.Bonus == forecast.HitBonus && forecast.HitBonus == fighter.Player.AttackBonus, "Önizleme ile vuruş ayrıldı.");
            int blessed = fighter.Player.AttackBonus;
            Assert(Reload(fighter).Player.AttackBonus == blessed, "Kutsama yüklenince kayboldu.");
            Faith.Leave(fighter);
            Assert(fighter.Player.AttackBonus == blessed - 1, "İsabet +1");
        });

        Run("İnanç: kamp ve yol etkileri önizlemeyle aynı", () =>
        {
            static HexCoordinate Wild(GameSession s, Biome biome) => s.Map.Tiles.Values.Where(t => t.Biome == biome && !t.IsForcedCombat && !t.IsPermanentObstacle && !t.HasQuest && t.Region is null && WorldLocationCatalog.FindAt(t) is null &&
                !FrontierRegion.IsOpenWater(t.Coordinate) && StoryDirector.EventOnSearch(s, t.Coordinate) is null).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate;
            // Sylvaera: hayvan gelmez, küskün toprakta daha çok gelir.
            var s = Sworn("sylvaera");
            while (s.Hour != 21) s.AdvanceHours(1);
            s.PlaceAt(Wild(s, Biome.Forest));
            Assert(s.Camp.Odds("sleep").Beast == 0, "Gümüş dal");
            Faith.Leave(s);
            int plain = s.Camp.Odds("sleep").Beast;
            s.Flags["faith:shadow"] = JsonSerializer.Serialize(new FaithShadow("sylvaera", s.TotalHours + 48));
            Assert(plain > 0 && s.Camp.Odds("sleep").Beast == plain + 6 && s.Camp.Odds("sleep").Total <= 80, "Küskün toprak");
            // Chronar: uyku iki saat kısa, dinlenme tam.
            s = Sworn("chronar");
            s.PlaceAt(Wild(s, Biome.Forest));
            s.Player.ReceiveDamage(6);
            int hour = s.TotalHours;
            Assert(s.Camp.Length("sleep") == Camp.RestHours - 2 && s.Camp.RestText("sleep").StartsWith("6 saat"), "Kısa uyku yazmadı.");
            for (int seed = 0; s.Camp.PickForTest("sleep") != ""; seed++) s.Flags["social:seed"] = seed.ToString();
            s.Camp.Sleep("sleep");
            Assert(s.TotalHours == hour + 6 && s.Player.Health == s.Player.MaxHealth, "Kısa uyku tam dinlendirmedi.");
            // Nymera: yara 12 saat daha kısalır, kâbus gelmez. Süresi sabahtan önce dolacaksa ne önizleme ne gerçek onu sayar.
            foreach (int left in new[] { 72, 4 })
            {
                s = Sworn("nymera");
                s.PlaceAt(Wild(s, Biome.Corrupted));
                s.Flags["faith:vow"] = JsonSerializer.Serialize(Faith.Vow(s)! with { Until = s.TotalHours + left, Done = true });
                s.Player.Injuries.Hurt(BodyPart.Leg, true, "Deneme");
                s.Player.Injuries.Tend(BodyPart.Leg);
                Assert(s.Camp.Odds("sleep").Nightmare == 0, "Nymera gecesinde kâbus");
                string told = s.Camp.WoundText("sleep");
                for (int seed = 0; s.Camp.PickForTest("sleep") != ""; seed++) s.Flags["social:seed"] = seed.ToString();
                s.Camp.Fire("small", Die(20));
                told = s.Camp.WoundText("sleep");
                s.Camp.Sleep("sleep");
                int hours = s.Player.Injuries.At(BodyPart.Leg)!.Left;
                Assert(hours == (left == 72 ? 12 : 24) && told.Contains($"{hours} saat"), $"Yara {hours}, önizleme {told}");
            }
            // Eryndra: hava yolu uzatmaz. Rota önizlemesi ile yürüyüş aynı saati harcar, kutsama yolda biterse kalan yol yine uzar.
            foreach (int left in new[] { 72, 5, 0 })
            {
                s = left == 0 ? Fresh() : Sworn("eryndra");
                s.Weather.Script = (_, _) => Sky.Rain;
                if (left > 0) s.Flags["faith:vow"] = JsonSerializer.Serialize(Faith.Vow(s)! with { Until = s.TotalHours + left });
                var route = RoadNetwork.World.FindPath(s.RoadNode, RoadNetwork.World.Stop(WorldLocationCatalog.GoldPort), s.Map);
                int asked = s.RouteHours(route), start = s.TotalHours, air = s.RouteCost(route, start).Air;
                foreach (int node in route.Skip(1)) Assert(s.StepOnRoad(node), "Yol kapandı.");
                Assert(s.TotalHours - start == asked && (left == 72 ? air == 0 : air > 0), $"Yol {asked} saat, hava {air}, kalan {left}");
            }
        });

        // ---- Düşler ----
        static GameSession Bed(string god = "", int seed = -1, Action<GameSession>? setup = null)
        {
            var s = god == "" ? Fresh() : Sworn(god);
            while (s.Hour != 21) s.AdvanceHours(1);
            s.PlaceAt(s.Map.Tiles.Values.Where(t => t.Biome == Biome.Forest && !t.IsForcedCombat && !t.IsPermanentObstacle && !t.HasQuest && t.Region is null && WorldLocationCatalog.FindAt(t) is null &&
                !FrontierRegion.IsOpenWater(t.Coordinate) && StoryDirector.EventOnSearch(s, t.Coordinate) is null).OrderBy(t => t.Coordinate.Q).ThenBy(t => t.Coordinate.R).First().Coordinate);
            setup?.Invoke(s);
            if (seed >= 0) s.Flags["social:seed"] = seed.ToString();
            return Reload(s);
        }
        static int Seed(string kind, Func<int, GameSession> bed) => Enumerable.Range(0, 900).First(x => bed(x).Camp.PickForTest("sleep") == kind);

        Run("İnanç: düş uykudan sonra gelir, bir kez görülür, uykuyu tekrarlamaz", () =>
        {
            foreach (var dream in Faith.Dreams.Where(x => x.God != ""))
            {
                GameSession Make(int seed) => Bed(dream.God, seed, s => { s.Player.ReceiveDamage(5); Faith.Offer(s); });
                var s = Make(Seed("", Make));
                Assert(Faith.Due(s) == dream && Faith.NightHint(s) != "", dream.Id + " beklenmiyor.");
                int hour = s.TotalHours, length = s.Camp.Length("sleep");
                s.Camp.Sleep("sleep");
                Assert(Faith.Dreaming(s) == dream && s.TotalHours == hour + length && s.Player.Health == s.Player.MaxHealth, dream.Id + " gelmedi ya da uyku değişti.");
                s = Reload(s);
                Assert(Faith.Dreaming(s) == dream, "Düş kayıtta kayboldu.");
                string text = Faith.Answer(s, dream.Choices[0].Id);
                Assert(text.Contains("Sabah:") && Faith.Dreaming(s) is null && s.TotalHours == hour + length && Faith.Answer(s, dream.Choices[0].Id) == "", dream.Id + " iki kez cevaplandı.");
                Faith.Offer(s);
                Assert(Faith.Due(s) is null, "Aynı düş ya da erken düş");
            }
            // Taşa bir şey bırakmayan inanana kendi tanrısından düş gelmez.
            var quiet = Bed("eryndra");
            Assert(Faith.Due(quiet) is null && Faith.NightHint(quiet) == "", "Adaksız düş");
        });

        Run("İnanç: baskın ve düş aynı gecede kaybolmaz, dinlenme bir kez işler", () =>
        {
            GameSession Make(int seed) => Bed("tharok", seed, s => { s.Player.ReceiveDamage(9); Faith.Offer(s); });
            var s = Make(Seed("beast", Make));
            int hour = s.TotalHours;
            s.Camp.Sleep("sleep");
            Assert(s.Camp.Night is { Stage: CampStage.Event, Event: "beast" } && Faith.Dreaming(s) is null && Faith.Offered(s), "Baskın önce gelmeli, düş beklemeli.");
            s = Reload(s);
            s.Camp.Act("scare", Die(20));
            int half = s.Player.Health;
            s.Camp.Resume();
            Assert(Faith.Dreaming(s)?.Id == "helmet" && s.TotalHours == hour + 8 && s.Player.Health == s.Player.MaxHealth && half < s.Player.MaxHealth, "Düş baskından sonra gelmedi.");
            int count = int.Parse(s.Flags["camp:count"]), power = s.Player.PowerPoints;
            Assert(s.Camp.Resume().Text.Contains("bitti") && Faith.Answer(s, "water").Contains("Sabah:") && s.TotalHours == hour + 8 && int.Parse(s.Flags["camp:count"]) == count && s.Player.PowerPoints == power, "Dinlenme iki kez işledi.");
            // Kaçan oyuncunun uykusu yarım kalır, düş harcanmaz.
            s = Make(Seed("beast", Make));
            s.Camp.Sleep("sleep");
            s.Camp.Act("leave", Die(10));
            Assert(Faith.Dreaming(s) is null && Faith.Offered(s) && Faith.Due(s)?.Id == "helmet", "Yarım uyku düşü yaktı.");
        });

        Run("İnanç: kâbus gecesinde başka düş gelmez, ertesi geceye kalır", () =>
        {
            GameSession Make(int seed) => Bed("", seed, s => { s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Burn); });
            var s = Make(Seed("nightmare", Make));
            Assert(Faith.Due(s)?.Id == "ashes", "Davranış düşü adak istemez.");
            s.Camp.Sleep("sleep");
            s.Camp.Act("rise", Die(10));
            s.Camp.Resume();
            Assert(Faith.Dreaming(s) is null && Faith.Due(s)?.Id == "ashes", "Kâbustan sonra düş kaybolmamalı.");
            s.AdvanceHours(15);
            Faith.Rite(s, "nymera", "nobody:0");
            for (int seed = 0; s.Camp.PickForTest("sleep") != ""; seed++) s.Flags["social:seed"] = seed.ToString();
            Assert(s.Camp.Odds("sleep").Nightmare == 0, "İbadetten sonra kâbus");
            s.Camp.Sleep("sleep");
            Assert(Faith.Dreaming(s)?.Id == "ashes", "Ertelenen düş gelmedi.");
            Faith.Answer(s, Faith.Wake);
            s.Story.Quest(BellQuest.Key).Start();
            s.Story.Quest(BellQuest.Key).Complete();
            Assert(Faith.Due(s) is null, "İki düş arası kısa.");
            s.AdvanceHours(Faith.DreamGap);
            Assert(Faith.Due(s)?.Id == "school", "Sıradaki düş");
        });

        Run("İnanç: her düşün sabahı bir kez ve küçük işler", () =>
        {
            foreach (var dream in Faith.Dreams)
            {
                Assert(dream.Pages.Length == 2 && dream.Choices.Length == 2 && File.Exists($"assets/final-production-v6/rooms/{dream.Picture}.png"), dream.Id);
                foreach (string pick in dream.Choices.Select(x => x.Id).Append(Faith.Wake))
                {
                    var s = dream.God == "" ? Fresh() : Sworn(dream.God);
                    s.Player.Injuries.Hurt(BodyPart.Arm, false, "Deneme");
                    int until = Faith.Vow(s)?.Until ?? 0, gold = s.Player.Gold, hour = s.TotalHours, xp = s.Player.Experience, items = s.Player.Inventory.Items.Count;
                    s.Flags["faith:dream"] = dream.Id;
                    string text = Faith.Answer(s, pick);
                    Assert(s.TotalHours == hour && s.Player.Gold == gold && s.Player.Experience - xp is 0 or 8 && s.Player.Inventory.Items.Count - items is 0 or 1 && (Faith.Vow(s)?.Until ?? 0) - until is 0 or 24, $"{dream.Id} {pick}");
                    Assert((pick == Faith.Wake) != text.Contains("Sabah:"), $"{dream.Id} {pick}: {text}");
                }
            }
        });

        // ---- Kayıt, finaller, inançsız yol ----
        Run("İnanç: eski kayıt nötr açılır, geçmiş kararlar bir kez okunur", () =>
        {
            var s = Did("giant-felled");
            foreach (string key in s.Flags.Keys.Where(x => x.StartsWith("faith:", StringComparison.Ordinal)).ToArray()) s.Flags.Remove(key);
            var data = JsonRoundTrip(s.ToSaveData());
            Assert(data.Version == 5, "Kayıt sürümü değişmemeli.");
            var old = GameSession.FromSaveData(data);
            Assert(State(old) == "" && Faith.Current(old) == "" && Faith.Vow(old) is null && old.Player.Favor is null && Faith.Epilogue(old) == "" && !Faith.JournalQuests(old).Any(), "Eski kayıt nötr değil.");
            old.AdvanceHours(100);
            Assert(State(old) == "", "Saat ilerleyince kendiliğinden inanç yazıldı.");
            Assert(Faith.Swear(old, "tharok", "giant-felled") && !Faith.Swear(old, "eryndra", "giant-felled"), "Geçmiş karar bir kez okunmalı.");
            // Yüklemek saat gibi davranmaz: sözü bozan bir şey kayıttaysa ancak zaman ilerleyince işler.
            var pending = Sworn("aharon");
            Act(pending, "aharon");
            var loaded = Reload(pending);
            Assert(Faith.Blessed(loaded, "aharon") && !Faith.Owes(loaded, "aharon"), "Yükleme kararı işletti.");
            loaded.AdvanceHours(1);
            Assert(Faith.Owes(loaded, "aharon"), "Söz saatle bozulmadı.");
        });

        Run("İnanç: dört finalin koşulları ve zorunlu yenilgi değişmez", () =>
        {
            int combos = 0;
            foreach (string root in new[] { "cleanse", "bind", "seize", "" })
                foreach (string sky in new[] { "protect", "awaken", "seize" })
                    foreach (string sun in new[] { "share", "faction-a", "steal" })
                        foreach (int trust in new[] { 0, 2 })
                        {
                            var s = Fresh();
                            if (root != "") s.Story.SetFlag(StoryFlags.WaystoneMode("root"), root);
                            s.Story.SetFlag(StoryFlags.WaystoneMode("sky"), sky);
                            s.Story.SetFlag(StoryFlags.WaystoneMode("sun"), sun);
                            foreach (string region in EndingRules.TrustRegions) s.Story.AddTrust(region, trust);
                            var before = EndingRules.Available(s.Story).ToArray();
                            bool persuade = EndingRules.CanPersuadeVaelor(s.Story);
                            string trusts = string.Join(",", s.Story.Trust.OrderBy(x => x.Key).Select(x => x.Key + x.Value)), endings = string.Join("|", StoryCatalog.Endings.Select(x => EndingRules.Epilogue(s, x.EndingId)));
                            foreach (var god in Faith.All)
                            {
                                foreach (var deed in Faith.Stories(s, god.Id).Take(1).ToArray()) { if (!Faith.Open(s, deed, god.Id)) Faith.Atone(s, god.Id, deed.Id); Faith.Swear(s, god.Id, deed.Id); }
                                Faith.Rite(s, god.Id, god.Id switch { "aharon" => "need", "nymera" => "you:0", "tharok" => "self", "sylvaera" => "eat", "vaelith" => "ask", "morveth" => "nothing", "eryndra" => "sit", _ => "keep:map" });
                                Assert(before.SequenceEqual(EndingRules.Available(s.Story)) && persuade == EndingRules.CanPersuadeVaelor(s.Story), god.Name + " final koşulunu değiştirdi.");
                            }
                            foreach (var dream in Faith.Dreams) { s.Flags["faith:dream"] = dream.Id; Faith.Answer(s, dream.Choices[0].Id); }
                            Assert(before.SequenceEqual(EndingRules.Available(s.Story)) && trusts == string.Join(",", s.Story.Trust.OrderBy(x => x.Key).Select(x => x.Key + x.Value)) &&
                                endings == string.Join("|", StoryCatalog.Endings.Select(x => EndingRules.Epilogue(s, x.EndingId))), "Düş ya da ibadet finali değiştirdi.");
                            combos++;
                        }
            Assert(combos == 72, "Final matrisi");
            // Hiçbir kutsama Kaderin Hükmü’nü durdurmaz, Süvari’yi ve Kaderbozan’ı atlatmaz.
            foreach (var god in Faith.All)
            {
                var s = TowerSession();
                s.Flags["faith:god"] = god.Id;
                s.Flags["faith:vow"] = JsonSerializer.Serialize(new FaithVow(god.Id, "caravan-saved", s.TotalHours, s.TotalHours + 72, 0));
                Faith.Tick(s);
                var fall = (ScriptedDefeatStoryEvent)StoryCatalog.Find("tower-fall")!;
                Assert(fall.Strike(s) == FateStrikeResult.Fallen && s.Player.Health == 0 && s.Story.ScriptedDefeatPlayed && !s.Story.FatebreakerGranted && s.Player.Inventory.Find<FatebreakerArmor>() is null, god.Name + " ilk yenilgiyi değiştirdi.");
                Assert(StoryCatalog.Find("rider-revival")!.CanTrigger(s) && !StoryCatalog.Find("fatebreaker-return")!.CanTrigger(s), god.Name + " Süvari’yi atlattı.");
            }
        });

        Run("İnanç: hiç söz vermeyen oyuncu her yerde oturur, düş görür, sonunda anılır", () =>
        {
            var s = Fresh();
            Assert(Faith.Epilogue(s) == "" && Faith.Current(s) == "", "Uğramayan oyuncunun sonu boş olmalı.");
            string[] choices = ["equal", "you:0", "across", "leave", "ask", "whisper", "hide", "keep:map"];
            for (int i = 0; i < 8; i++)
            {
                Faith.Rite(s, Faith.All[i].Id, choices[i]);
                Assert(Faith.Current(s) == "" && Faith.Vow(s) is null && Faith.Welcome(s, Faith.All[i].Id).Contains(Faith.All[i].Unbound), Faith.All[i].Name + " inançsızı tanımadı.");
                if (i == 2) Assert(Faith.Due(s)?.Id == "doors", "Üç tapınaktan sonra sekiz kapı");
                if (i == 3) Assert(Faith.Epilogue(s).Contains("söz vermeden"), "Sonu");
            }
            Assert(Faith.Epilogue(s).StartsWith("Sekiz tapınağın sekizine"), "Sekizine uğrayan");
            Assert(StoryCatalog.Endings.Count(x => x.IsUnlocked(s.Story)) == EndingRules.Available(s.Story).Count, "Final inanç istemez.");
            foreach (var god in Faith.All)
            {
                var kept = Sworn(god.Id);
                Assert(Faith.Epilogue(kept) == god.EndNew, god.Name + " yeni söz");
                kept.Flags["faith:kept:" + god.Id] = "1";
                Assert(Faith.Epilogue(kept) == god.EndKept, god.Name + " tutulan söz");
                kept.Flags["faith:debt:" + god.Id] = "5";
                Assert(Faith.Epilogue(kept) == god.EndDebt, god.Name + " borç");
                Faith.Leave(kept);
                Assert(Faith.Epilogue(kept) != god.EndDebt, "Bırakan");
            }
        });

        Run("İnanç: tapınakların yeri dünyada öğrenilir, okumuş olan baştan bilir", () =>
        {
            var s = Fresh();
            Assert(!Faith.Schooled(s) && Faith.All.All(x => !Faith.Knows(s, x.Id)), "Yerler baştan biliniyor.");
            (string Room, string Point, int Index, string God)[] hints = [("07-01", "Tohum sandığı", 2, "sylvaera"), ("05-17", "Mühür masası", 0, "aharon"), ("05-12", "Kapı", 1, "tharok"), ("08-01", "Duvar askıları", 2, "nymera"),
                ("08-07", "El aletleri", 2, "vaelith"), ("08-13", "Solgun perde", 0, "morveth"), ("06-10", "Döner merdiven", 0, "eryndra"), ("05-14", "Saat kaidesi", 0, "chronar")];
            foreach (var (room, point, index, god) in hints)
            {
                Assert(RoomNotes.Read(s, room, point) is null, room + " ilk bakışta kendi yazısını söylemeli.");
                s.Story.SetFlag($"room:{room}:{index}");
                Assert(RoomNotes.Read(s, room, point) is { Found.Length: > 0 } && Faith.Knows(s, god) && RoomNotes.Read(s, room, point) is { Found: "" }, room + " ikinci bakış");
                Faith.Visit(s, god);
                Assert(RoomNotes.Read(s, room, point) is null, "Gidilmiş tapınağın izi kalmalı mı: " + room);
            }
            var scholar = new GameSession(new PlayerCharacter("Okur", Gender.Female, RaceCatalog.Find("human"), ClassCatalog.FindSubclass("champion"), PathWith("education-temple"), new CharacterStats()));
            Assert(Faith.Schooled(scholar) && Faith.All.All(x => Faith.Knows(scholar, x.Id)), "Tapınakta okuyan");
        });

        Run("İnanç: metinler sır vermez, kanonu bozmaz, dili tutar", () =>
        {
            var texts = new List<string>();
            void Collect(object? value, int depth = 0)
            {
                if (value is null || depth > 6) return;
                if (value is string text) { texts.Add(text); return; }
                if (value is Delegate) return;
                if (value is System.Collections.IEnumerable list) { foreach (object? item in list) Collect(item, depth + 1); return; }
                if (value.GetType().Namespace?.StartsWith("RetroRpg") != true && !value.GetType().IsGenericType) return;
                if (value is HexCoordinate) return;
                foreach (var p in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetIndexParameters().Length == 0)) Collect(p.GetValue(value), depth + 1);
                foreach (var f in value.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance)) Collect(f.GetValue(value), depth + 1);
            }
            foreach (var field in typeof(Faith).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)) Collect(field.GetValue(null));
            var asker = Did("still-mine");
            foreach (var god in Faith.All)
                foreach (string choice in new[] { "equal", "need", "paid", "person:3", "nobody:1", "you:0", "toward", "self", "across", "bury", "eat", "leave", "fact:road", "ask", "whisper", "nothing", "hide", "open", "sit", "keep:map" })
                {
                    var s = Fresh();
                    try { texts.AddRange(Faith.Rite(s, god.Id, choice)); } catch (InvalidOperationException) { continue; }
                    texts.AddRange(Faith.Welcome(s, god.Id));
                    s.AdvanceHours(72);
                    texts.AddRange(Faith.Welcome(s, god.Id));
                }
            Assert(texts.Count > 700, "Metinler toplanmadı: " + texts.Count);
            string all = string.Join("\n", texts);
            // Enver’in sırrı, düello, Lilia, Vaelor’un geçmişi, Süvari ve kahramanın kendi sırrı hiçbir satırda sezdirilmez.
            foreach (string secret in new[] { "Saren", "Lilia", "Evelyn", "Adrian", "baskın düzen", "parasını Enver", "Kızıl Gece", "düello", "Süvari", "Vaelor", "Kader Merceği", "Kaderbozan", "7482", "Azrathor", "unutulan kişi sen", "Aetherion" })
                Assert(!all.Contains(secret, StringComparison.OrdinalIgnoreCase), $"“{secret}” inanç metninde geçiyor: " + texts.FirstOrDefault(x => x.Contains(secret, StringComparison.OrdinalIgnoreCase)));
            Assert(texts.Where(x => x.Contains("Enver")).All(x => x.Contains("bu inançtandı")) && texts.Where(x => x.Contains("Gorak")).All(x => x.Contains("bu inançtandı")), "Enver ve Gorak yalnız inançlarıyla anılır.");
            // Cevapsız adak ancak Y06’dan sonra gösterilir ve kimin yazdığı söylenmez.
            var told = Fresh();
            Assert(!Faith.Talks(told, "aharon", false).Any(x => x.Contains("adak levhası")), "Adak erken göründü.");
            Assert(!Faith.Talks(told, "nymera", false).Any(x => x.Contains("kapısını sevdiği")), "Nymera sözü erken göründü.");
            told.Story.SetFlag("echo:heard:6");
            Assert(Faith.Talks(told, "aharon", false).Single(x => x.Contains("adak levhası")) is var vow && vow.Contains("imzasız") && vow.Contains("boş") && !vow.Contains("Enver"), "Adak sahibini söylememeli.");
            told.Story.SetFlag("echo:heard:10");
            Assert(Faith.Talks(told, "nymera", false).Any(x => x.Contains("kapısını sevdiği")), "Y10’dan sonra");
            foreach (string text in texts)
            {
                Assert(!text.Contains('—') && !text.Contains('–') && !text.Contains("  ") && !text.Contains("sadece", StringComparison.OrdinalIgnoreCase), "Dil: " + text);
                Assert(text.Length <= 262, $"Uzun metin ({text.Length}): " + text);
                Assert(text.Count(x => x == '“') == text.Count(x => x == '”'), "Tırnak: " + text);
            }
        });
    }
}
