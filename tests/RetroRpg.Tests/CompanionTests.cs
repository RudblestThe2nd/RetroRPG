using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private const string EddaId = CompanionCatalog.Edda, YurienId = CompanionCatalog.Yurien;

    private static void CompanionTests()
    {
        static GameSession Start(params string[] with)
        {
            var s = PrologueDoneSession();
            s.Story.Flags["archive:source"] = "archive";
            s.Story.Quest(StoryCatalog.MainOne).Complete();
            foreach (string id in with) Assert(s.Companions.JoinForTest(id), id + " katılamadı.");
            return s;
        }
        static void Stone(GameSession s, int count = 1)
        {
            foreach (var quest in s.Story.Quests.Values.OfType<WaystoneQuest>().Where(x => x.Status != QuestStatus.Completed).Take(count)) { quest.Start(); quest.Complete(); }
        }
        // Sahneyi ekranın yaptığı sırayla çözer: seç, uygula, bitir.
        static StoryOutcome Tell(GameSession s, string scene, string choice, int roll = 20)
        {
            var x = CompanionScenes.Find(scene) ?? throw new InvalidOperationException("Sahne yok: " + scene);
            var pick = x.Choices.Single(c => c.Id == choice);
            Assert(pick.IsAvailable(s), $"{scene}/{choice} kapalı.");
            var outcome = x.Resolve(s, pick, pick.Check is { } check ? new FixedDiceRoller(roll).RollD20(SkillCheckStoryEvent.CheckBonus(s, check)) : null);
            CompanionScenes.Finish(s, x);
            return outcome;
        }
        static void Camp(GameSession s)
        {
            while (s.Hour != 20) s.AdvanceHours(1);
            s.Camp.End();
            Assert(s.Camp.Fire("small", new FixedDiceRoller(20)).Text != "" && s.Camp.Lit, "Ateş yanmadı.");
        }
        static Companion Of(GameSession s, string id) => s.Companions.Find(id);

        Run("Yoldaşlar: tanışma yolda ve handa, koşullar yerinde", () =>
        {
            var s = PrologueDoneSession();
            Assert(!CompanionScenes.Find("companion-edda-meet")!.CanTrigger(s) && StoryDirector.EventAtInn(s, "greenford") is not CompanionScene, "Arşivden önce kimse beklememeli.");
            s.Story.Flags["archive:source"] = "archive";
            s.Story.Quest(StoryCatalog.MainOne).Complete();
            s.PlaceAt(StoryCatalog.Redburg);
            // Kızılburç’tan Yeşilgeçit’e gerçek yolda enkazın yanından geçilir.
            var roads = RoadNetwork.World;
            StoryEvent? met = null;
            foreach (int node in roads.FindPath(s.RoadNode, roads.Stop(StoryCatalog.Greenford), s.Map).Skip(1))
            {
                Assert(s.StepOnRoad(node), "Yol kapalı.");
                if ((met = StoryDirector.EventOnStep(s, s.CurrentHex, false)) is not null) break;
            }
            Assert(met?.Id == "companion-edda-meet", "Edda yolda beklemiyor: " + met?.Id);
            StoryDirector.Begin(s, met!);
            met!.Resolve(s, met.Choices[1], null);
            var next = StoryDirector.Finish(s, met);
            Assert(next?.Id == "companion-edda-join" && Of(s, EddaId) is { State: CompanionState.Offered, Trust: 33 }, "Tanışma teklifi ve ilk güven yazılmadı.");
            // Sahne ortasında kapanan oyun aynı teklifte açılır.
            var again = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(StoryDirector.ResumeEvent(again)?.Id == "companion-edda-join" && Of(again, EddaId).State == CompanionState.Offered, "Yarım teklif kayboldu.");
            // Aranan oyuncuyla gelmez.
            var plan = again.Justice.PlanPurse("ciftci");
            again.Justice.Commit(plan, new FixedDiceRoller(20));
            Assert(again.Companions.JoinBlock(EddaId) is not null && !again.Companions.Join(EddaId) && !next!.Choices[0].IsAvailable(again), "Açık suç varken katıldı.");
            Assert(next!.Choices[0].IsAvailable(s), "Temiz adla katılmalı.");
            next.Resolve(s, next.Choices[0], null);
            Assert(Of(s, EddaId).Walks && s.Companions.Party.Count == 1, "Edda katılmadı.");

            Assert(StoryDirector.EventAtInn(s, "greenford")?.Id == "companion-yurien-meet", "Yurien handa değil.");
            foreach (var choice in CompanionScenes.Find("companion-yurien-meet")!.Choices)
                Assert(choice.Success.OfType<TrustConsequence>().Any() && (choice.Check is null || choice.Failure.OfType<TrustConsequence>().Any()), "Her tanışma seçimi yolu açık bırakmalı.");
            s.Companions.Offer(YurienId);
            Assert(s.Companions.JoinBlock(YurienId) is not null, "Yurien taş uyanmadan gelmemeli.");
            Stone(s);
            Assert(s.Companions.Join(YurienId) && s.Companions.Together, "Taştan sonra gelmeli.");
            Assert(StoryDirector.EventAtInn(s, "greenford") is not CompanionScene && !CompanionScenes.Find("companion-edda-meet")!.CanTrigger(s), "Aynı kişi hem yanında hem yerinde.");
        });

        Run("Yoldaşlar: üçüncü yürüyen, tekrar katılma, bekleme ve dönüş", () =>
        {
            var s = Start();
            var third = CompanionCatalog.All[0] with { Id = "ucuncu", Name = "Üçüncü" };
            var group = new Companions(s, [.. CompanionCatalog.All, third]);
            foreach (string id in new[] { EddaId, YurienId, "ucuncu" }) group.JoinForTest(id);
            Assert(group.Party.Count == 2 && group.Fellowship.Count == 3 && group.Find("ucuncu").State == CompanionState.Camp, "Üçüncü kişi yürüyor.");
            Assert(!group.Walk(group.Find("ucuncu")) && group.WalkBlock(group.Find("ucuncu"))!.Contains("iki kişi"), "Üçüncü kişi yanına alınabildi.");
            Assert(!group.JoinForTest(EddaId) && group.Party.Count(x => x.Id == EddaId) == 1, "Aynı kişi iki kez katıldı.");
            Assert(group.Bench(group.Find(EddaId)) && !group.Bench(group.Find(EddaId)) && group.Walk(group.Find("ucuncu")) && group.Party.Count == 2, "Etkin grup değişmedi.");

            s = Start(EddaId, YurienId);
            var edda = Of(s, EddaId);
            s.Companions.Part(edda);
            Assert(edda.State == CompanionState.Left && s.Companions.Party.Count == 1 && !s.Companions.Bench(edda), "Dostça ayrılık işlemedi.");
            Assert(s.Companions.Join(EddaId) && edda.Walks && s.Companions.Party.Count == 2, "Dostça ayrılan geri dönebilmeli.");
            s.Companions.Break(edda);
            Assert(!s.Companions.Join(EddaId) && !s.Companions.JoinForTest(EddaId), "Küserek giden geri döndü.");
        });

        Run("Yoldaşlar: kayıt her durumu aynen taşır, eski kayıt nötr açılır", () =>
        {
            var s = Start(EddaId, YurienId);
            s.Player.RestoreProgression(5, 0, -1);
            s.Companions.MatchLevels();
            var (edda, yurien) = (Of(s, EddaId), Of(s, YurienId));
            var plate = new Armor("Usta İşi Zırh", 90, 12, 4, EquipmentSlot.Torso, ItemRarity.Rare);
            s.Player.Inventory.Add(plate);
            Assert(s.Companions.Give(edda, plate), "Zırh verilemedi.");
            edda.Body.ReceiveDamage(7);
            edda.Body.TrySpendPowerPoint();
            edda.Body.Injuries.Hurt(BodyPart.Arm, true, "Kurt");
            edda.Body.Mastery.Add(WeaponFamilyCatalog.Warhammer, 15);
            (edda.Auto, yurien.Rear) = (true, false);
            yurien.SetTrustForQa(64);
            s.Companions.Bench(yurien);
            var copy = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            var (e, y) = (Of(copy, EddaId), Of(copy, YurienId));
            Assert(e.Walks && y.State == CompanionState.Camp && e.Auto && !y.Rear && y.Trust == 64 && e.Body.Health == edda.Body.Health && e.Body.PowerPoints == edda.Body.PowerPoints &&
                e.Body.Level == 5 && e.Body.ArmorClass == edda.Body.ArmorClass && e.Given.Single().Name == "Usta İşi Zırh" && e.AtRisk &&
                e.Body.Mastery.Points(WeaponFamilyCatalog.Warhammer) == 15, "Yoldaş kaydı değişti.");
            Assert(copy.ToSaveData().Companions!.Count == 2 && !copy.Player.Inventory.Items.Any(x => x.Name == "Usta İşi Zırh"), "Eşya çoğaldı.");
            foreach (var state in Enum.GetValues<CompanionState>().Where(x => x != CompanionState.Unmet))
            {
                var data = copy.ToSaveData();
                var loaded = GameSession.FromSaveData(data with { Companions = [data.Companions![0] with { State = state }] });
                Assert(Of(loaded, data.Companions![0].Id).State == state && loaded.Companions.All.Count(x => x.State != CompanionState.Unmet) == 1, state + " taşınmadı.");
            }
            // Eski, boş ve bozuk kayıtlar.
            var old = GameSession.FromSaveData(copy.ToSaveData() with { Companions = null });
            Assert(!old.Companions.Any && old.Companions.Party.Count == 0 && old.ToSaveData().Companions is null && GameSession.SaveVersion == 5, "Eski kayıt nötr açılmalı.");
            var broken = GameSession.FromSaveData(copy.ToSaveData() with { Companions = [new("hayalet", CompanionState.Active, 50), new(EddaId, (CompanionState)99, 5), new(YurienId, CompanionState.Active, 999, -40), new(YurienId, CompanionState.Dead, 1)] });
            Assert(broken.Companions.Party.Single().Id == YurienId && Of(broken, YurienId) is { Trust: 100, Body.IsAlive: true } && Of(broken, EddaId).State == CompanionState.Unmet, "Bozuk kayıt güvenli açılmadı.");
        });

        Run("Yoldaşlar: ekipman verilir, geri döner, görev ve çalıntı eşya geçmez", () =>
        {
            var s = Start(YurienId);
            var c = Of(s, YurienId);
            int ac = c.Body.ArmorClass;
            var first = new Armor("Deri Yelek", 10, 3, 1, EquipmentSlot.Torso);
            var second = new Armor("Zincir Gömlek", 30, 10, 2, EquipmentSlot.Torso);
            var stolen = new Armor("Çalıntı Yelek", 10, 3, 3, EquipmentSlot.Torso) { StolenCase = 4 };
            foreach (Item item in new Item[] { first, second, stolen, new FatebreakerArmor(), new QuestItem("Mühür", "x") }) s.Player.Inventory.Add(item);
            s.Player.Equipment.Equip(first, first.Slot);
            Assert(s.Companions.Give(c, first) && s.Player.Equipment.Get(EquipmentSlot.Torso) is null && c.Body.ArmorClass == ac + 1, "Üstündeki zırh geçmedi.");
            Assert(s.Companions.Give(c, second) && c.Given.Single() == second && s.Player.Inventory.Items.Contains(first), "Eski hediye dönmedi.");
            Assert(!s.Companions.Give(c, stolen) && s.Player.Inventory.Items.OfType<Item>().Where(x => x is FatebreakerArmor or QuestItem).All(x => !s.Companions.Give(c, x)), "Yasak eşya geçti.");
            var blade = new Weapon("dagger", "Hançer", 8, 1, 4);
            s.Player.Inventory.Add(blade);
            Assert(s.Companions.Give(c, blade) && c.Body.EquippedWeapon == blade && !PartyRules.CanStandBack(c.Body), "Yakın silahla arka safta kaldı.");
            Assert(s.Companions.TakeBack(c, blade) && c.Body.EquippedWeapon == c.Own[0] && PartyRules.CanStandBack(c.Body), "Kendi silahı dönmedi.");
            int count = s.Player.Inventory.Items.Count;
            s.Companions.Die(c, "Kurt");
            Assert(s.Player.Inventory.Items.Contains(second) && s.Player.Inventory.Items.Count == count + 1 && c.Given.Count == 0, "Ölenin eşyası kayboldu ya da kendi eşyası geçti.");
        });

        Run("Yoldaşlar: seviye, saat, uyku, nöbet ve han", () =>
        {
            var s = Start(EddaId, YurienId);
            var (edda, yurien) = (Of(s, EddaId), Of(s, YurienId));
            s.Player.AddExperience(100);
            s.Companions.MatchLevels();
            Assert(edda.Body.Level == s.Player.Level && edda.Body.Health == edda.Body.MaxHealth, "Seviye eşleşmedi.");
            edda.Body.Injuries.Hurt(BodyPart.Leg, false, "Kurt");
            int left = edda.Body.Injuries.All[0].Left;
            s.Companions.Bench(edda);
            s.AdvanceHours(5);
            Assert(edda.Body.Injuries.All[0].Left == left - 5, "Yara saatle iyileşmeli.");
            s.PlaceAt(new HexCoordinate(-2, 1));
            Camp(s);
            foreach (var c in s.Companions.Fellowship) { c.Body.ReceiveDamage(10); c.Body.TrySpendPowerPoint(); }
            int hurt = yurien.Body.Health;
            s.Companions.Watcher = yurien;
            Assert(s.Companions.Watcher == yurien, "Nöbetçi seçilmedi.");
            // Baskın gelirse uyuyan oyuncu hazırlıklıdır.
            s.Camp.Sleep("sleep");
            if (s.Camp.Night is { Stage: CampStage.Event } night) { Assert(!night.Surprised, "Nöbet varken baskına yakalandı."); s.Camp.Act("leave", new FixedDiceRoller(20)); s.Companions.Rest(); }
            Assert(edda.Body.Health == edda.Body.MaxHealth && yurien.Body.Health == hurt + 5 && s.Companions.Watcher is null, "Nöbetçi yarım, öteki tam dinlenmeli.");
            yurien.Body.ReceiveDamage(4);
            s.Player.Gold = 50;
            Assert(new Inn(s, "greenford").Rest() && yurien.Body.Health == yurien.Body.MaxHealth, "Handa dinlenmediler.");
            // Derin yara: sargı hemen, bez iki saat.
            edda.Body.Injuries.Hurt(BodyPart.Arm, true, "Kurt");
            int hour = s.TotalHours;
            Assert(s.Companions.Tend(edda) && s.TotalHours == hour + 2 && !edda.AtRisk && !s.Companions.Tend(edda), "Bezle sarılmadı.");
            edda.Body.Injuries.Clear();
            edda.Body.Injuries.Hurt(BodyPart.Arm, true, "Kurt");
            s.Player.Inventory.Add(new Consumable(Consumable.BandageName, 6, .2, 0, curesStatusId: "bleeding"));
            Assert(s.Companions.Tend(edda) && s.TotalHours == hour + 2 && !s.Player.Inventory.Items.OfType<Consumable>().Any(x => x.IsBandage), "Sargı hemen işlemeli.");
        });

        Run("Yoldaşlar: ateş başında gecede bir konuşma, her biri bir kez", () =>
        {
            var s = Start(EddaId, YurienId);
            s.PlaceAt(new HexCoordinate(-2, 1));
            Assert(CompanionScenes.Tonight(s, EddaId) is null, "Ateşsiz konuşma.");
            foreach (var c in s.Companions.Fellowship) c.SetTrustForQa(100);
            s.Companions.Mark("yurien:saw-archive");
            s.Companions.Mark("roll:end", CompanionQuests.Order);
            s.Companions.Mark("bottle:end", CompanionQuests.Road);
            var heard = new HashSet<string>();
            for (int night = 0; night < 24; night++)
            {
                if (night == 12) s.Story.SetFlag("echo:heard:6");
                Camp(s);
                foreach (string who in new[] { EddaId, YurienId, "" })
                {
                    if (CompanionScenes.Tonight(s, who) is not { } talk) continue;
                    Assert(!talk.Scene.AfterNotebook || Echoes.Heard(s.Story, 6), talk.Scene.Id + " defterden önce açıldı.");
                    Assert(heard.Add(talk.Scene.Id), talk.Scene.Id + " iki kez açıldı.");
                    int trust = s.Companions.All.Sum(x => x.Trust);
                    Tell(s, talk.Scene.Id, talk.Scene.Choices.First(x => x.IsAvailable(s)).Id);
                    Assert(CompanionScenes.Tonight(s, who) is null, "Aynı gece ikinci konuşma.");
                }
                Assert(s.Companions.Fellowship.All(x => CompanionScenes.Idle(s, x.Id).Length > 10), "Boş an sözü yok.");
            }
            string[] missing = [.. CompanionScenes.Talks.Select(x => x.Scene.Id).Except(heard)];
            // İki yakınlaşma birbirini dışlar, küslük sahnesi küslük ister.
            Assert(missing.All(x => x is "yurien-near" or "edda-near" or "pair-peace") && missing.Length <= 2, "Hiç açılmayan konuşma: " + string.Join(", ", missing));
            Assert(CompanionScenes.All.All(x => x.Pages.Count > 0 && x.Choices.Count is >= 1 and <= 3 && x.Pages.All(p => p.Split('\n').Length <= 6)), "Sahne biçimi.");
        });

        Run("Yoldaşlar: yakınlaşma karşılıklı, reddetmek hiçbir şeyi kapatmaz", () =>
        {
            foreach (string who in new[] { EddaId, YurienId })
                foreach (string answer in new[] { "yes", "no" })
                {
                    var s = Start(EddaId, YurienId);
                    s.PlaceAt(new HexCoordinate(-2, 1));
                    string scene = who + "-near";
                    Camp(s);
                    foreach (var talk in CompanionScenes.Talks.Where(x => x.Scene.Id != scene)) s.Story.MarkCompleted(talk.Scene.Id);
                    Assert(CompanionScenes.Tonight(s, who) is null, "Güven ve görev olmadan açıldı.");
                    Of(s, who).SetTrustForQa(80);
                    Assert(CompanionScenes.Tonight(s, who) is null, "Kişisel görev bitmeden açıldı.");
                    s.Companions.Mark("roll:end", CompanionQuests.Mercy);
                    s.Companions.Mark("bottle:end", CompanionQuests.School);
                    Assert(CompanionScenes.Tonight(s, who)?.Scene.Id == scene, "Yakınlaşma açılmadı.");
                    int trust = Of(s, who).Trust;
                    Tell(s, scene, answer);
                    Assert(s.Companions.Near?.Id == (answer == "yes" ? who : null) && Of(s, who).Trust > trust && Of(s, who).Walks, "Yanıt yoldaşlığı bozdu.");
                    s.Companions.Erase("near");
                    Assert(s.Companions.Near is null && Of(s, who).Walks, "Dostluğa dönülemedi.");
                }
        });

        Run("Yoldaşlar: itiraz seçimden önce, yazan bedel kadar ve bir kez", () =>
        {
            var s = Start(EddaId, YurienId);
            foreach (var c in s.Companions.Party) c.SetTrustForQa(60);
            foreach (string key in Conscience.Keys.Append(Conscience.Threat).Append(Conscience.Crime("theft")))
            {
                var copy = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                var shown = Conscience.Against(copy, key);
                var before = copy.Companions.All.Select(x => x.Trust).ToArray();
                Assert(Conscience.Against(copy, key).Length == shown.Length && copy.Companions.All.Select(x => x.Trust).SequenceEqual(before), "Önizleme güveni değiştirdi.");
                Conscience.Insist(copy, key);
                foreach (var o in shown) Assert(o.Who.Trust == 60 - o.Cost, $"{key}: yazan bedel {o.Cost}, işleyen {60 - o.Who.Trust}");
                if (!key.StartsWith("crime") && key != Conscience.Threat)
                {
                    Conscience.Comment(copy, key, new StoryOutcome(true, "", [], null));
                    int sum = copy.Companions.All.Sum(x => x.Trust);
                    Conscience.Insist(copy, key);
                    var again = Conscience.Comment(copy, key, new StoryOutcome(true, "", [], null));
                    Assert(copy.Companions.All.Sum(x => x.Trust) == sum && again.Text == "", key + " iki kez işledi.");
                }
            }
            // Her anahtar oyundaki gerçek bir seçimi gösterir.
            foreach (string key in Conscience.Keys)
                Assert(StoryCatalog.Find(key.Split('/')[0])?.Choices.Any(c => c.Id == key.Split('/')[1]) == true, "Olmayan seçim: " + key);
            // Kampta kalan ne itiraz eder ne bilir.
            foreach (var c in s.Companions.Party.ToArray()) s.Companions.Bench(c);
            Assert(Conscience.Against(s, Conscience.Threat).Length == 0 && Conscience.Against(s, "corrupted-refugees/pass").Length == 0, "Orada olmayan itiraz etti.");
            Conscience.Insist(s, "corrupted-refugees/pass");
            Assert(s.Companions.All.All(x => x.Trust == 60), "Orada olmayan öğrendi.");
        });

        Run("Yoldaşlar: Edda önce uyarır, sonra ihbar eder", () =>
        {
            foreach (int trust in new[] { 40, 80 })
            {
                var s = Start(EddaId);
                s.PlaceAt(StoryCatalog.Greenford);
                var edda = Of(s, EddaId);
                edda.SetTrustForQa(trust);
                int crimes = 0;
                string[] victims = ["ciftci", "emine", "hanci", "sifaci"];
                while (edda.Walks && crimes < 4)
                {
                    string warning = Conscience.Against(s, Conscience.Crime("purse")).Single().Warning;
                    var plan = s.Justice.PlanPurse(victims[crimes]);
                    Conscience.Insist(s, Conscience.Crime("purse"));
                    Conscience.Witnessed(s, s.Justice.Commit(plan, new FixedDiceRoller(20)).CaseId);
                    crimes++;
                    var waiting = s.Companions.NextWaiting();
                    bool final = warning.Contains("nöbetçiye bildirir");
                    Assert(final == (waiting?.Id == "edda-betray"), $"Uyarı ile sonuç ayrı: “{warning}” → {waiting?.Id}");
                    if (waiting is null) continue;
                    Assert(waiting.Id != "edda-betray" || s.Story.HasCompleted("edda-warn"), "Uyarmadan ihbar etti.");
                    Tell(s, waiting.Id, waiting.Choices[^1].Id);
                }
                Assert(edda.State == CompanionState.Betrayed && crimes == (trust == 80 ? 3 : 2), $"Güven {trust}: {crimes} suçta gitti.");
                Assert(s.Justice.Cases.All(x => x.Stage == CrimeStage.Named) && s.Justice.Wanted("greenford").Length == crimes, "İfadesi işlemedi.");
                Assert(!s.Companions.Join(EddaId) && s.Companions.NextWaiting() is null, "İhanetten sonra iz kaldı.");
            }
        });

        Run("Yoldaşlar: kampta kalan suçu ancak haber ulaşınca duyar", () =>
        {
            var s = Start(EddaId, YurienId);
            s.PlaceAt(StoryCatalog.Greenford);
            foreach (var c in s.Companions.Party.ToArray()) { c.SetTrustForQa(60); s.Companions.Bench(c); }
            var result = s.Justice.Commit(s.Justice.PlanPurse("ciftci"), new FixedDiceRoller(1));
            Conscience.Witnessed(s, result.CaseId);
            Conscience.Hear(s);
            Assert(s.Companions.All.All(x => x.Trust == 60), "Haber yayılmadan duydular.");
            for (int i = 0; i < 24 * 12 && s.Justice.Wanted("greenford").Length == 0; i++) s.AdvanceHours(1);
            if (s.Justice.Wanted("greenford").Length == 0) return; // Tanık susmuşsa haber hiç doğmaz.
            Conscience.Hear(s);
            int edda = Of(s, EddaId).Trust;
            Assert(edda == 60 - Conscience.CrimeCost && s.Companions.NextWaiting()?.Id == "edda-warn", "Haber ulaşınca duymalı.");
            Conscience.Hear(s);
            Assert(Of(s, EddaId).Trust == edda, "Aynı haber iki kez işledi.");
        });

        Run("Yoldaşlar: Yurien güvenmiyorsa tehdidin önünde durur", () =>
        {
            var s = Start(YurienId);
            var yurien = Of(s, YurienId);
            yurien.SetTrustForQa(Conscience.InterveneTrust - 1);
            Assert(Conscience.Against(s, Conscience.Threat).Single() is { Blocks: true }, "Araya girmedi.");
            Conscience.Insist(s, Conscience.Threat);
            Assert(yurien.Trust == Conscience.InterveneTrust - 1, "Olmayan tehdidin bedeli işledi.");
            s.Companions.Bench(yurien);
            Assert(Conscience.Against(s, Conscience.Threat).Length == 0, "Kampa dönünce yol açılmalı.");
            s.Companions.Walk(yurien);
            yurien.SetTrustForQa(31);
            for (int i = 0; i < 5 && yurien.Around; i++)
            {
                foreach (var o in Conscience.Against(s, Conscience.Threat).Where(x => x.Blocks).ToArray()) yurien.SetTrustForQa(15);
                yurien.SetTrustForQa(yurien.Trust);
                Conscience.Insist(s, Conscience.Threat);
                if (yurien.Trust < Conscience.InterveneTrust) break;
            }
            // Güveni düşen önce söyler, biten sessizce gider.
            yurien.SetTrustForQa(Companions.WarnTrust + 1);
            Conscience.Insist(s, "waystone-root-activation/seize");
            Assert(s.Companions.NextWaiting()?.Id == "yurien-warn", "Uyarı gelmedi.");
            Tell(s, "yurien-warn", "shrug");
            Conscience.Insist(s, "corrupted-refugees/pass");
            Assert(s.Companions.NextWaiting()?.Id == "yurien-leave", "Güveni biten gitmedi.");
            s.Story.Quest(CompanionQuests.Bottle).Start();
            Tell(s, "yurien-leave", "keep");
            Assert(yurien.State == CompanionState.Gone && s.Story.Quest(CompanionQuests.Bottle).Status == QuestStatus.Failed, "Küserek gidenin görevi açıkta kaldı.");
        });

        Run("Yoldaşlar: iki kişisel görev, bütün sonlar", () =>
        {
            foreach (string end in new[] { CompanionQuests.Law, CompanionQuests.Mercy, CompanionQuests.Order })
            {
                var s = Start(EddaId);
                Tell(s, "edda-roll", "go");
                Of(s, EddaId).SetTrustForQa(60);
                s.PlaceAt(StoryCatalog.Redburg);
                var ledger = StoryDirector.EventOnStep(s, StoryCatalog.Redburg, true);
                Assert(ledger?.Id == "companion-roll-ledger", "Maaş defteri açılmadı: " + ledger?.Id);
                // Başarısız zar da ipucunu verir.
                Tell(s, "companion-roll-ledger", "read", 1);
                Assert(s.Companions.Has("roll:warned") && StoryDirector.EventOnStep(s, WorldLocationCatalog.GoldPort, true)?.Id == "companion-roll-quay", "Dunn yok ya da uyarılmadı.");
                // Yoklama onu durdurur, sessiz yaklaşmak zar ister, kaçarsa gemiden önce yakalanabilir.
                if (end == CompanionQuests.Law) Tell(s, "companion-roll-quay", "call");
                else if (end == CompanionQuests.Mercy) Tell(s, "companion-roll-quay", "grab", 20);
                else { Tell(s, "companion-roll-quay", "grab", 1); Tell(s, "companion-roll-chase", "tackle", 20); }
                Tell(s, "companion-roll-dunn", end);
                Assert(CompanionQuests.RollEnd(s) == end && s.Story.Quest(CompanionQuests.Roll).Status == QuestStatus.Completed && StoryDirector.EventOnStep(s, WorldLocationCatalog.GoldPort, true) is not CompanionScene, end + " kapanmadı.");
                s.Story.Quest(StoryCatalog.PatrolQuest).Start();
                s.Story.Quest(StoryCatalog.PatrolQuest).Complete();
                s.Story.MarkCompleted("erased-patrol");
                Assert(CompanionScenes.Find("companion-roll-bridge")!.CanTrigger(s), "Köprüdeki yoklama açılmadı.");
            }
            var low = Start(EddaId);
            Assert(!CompanionScenes.Find("companion-roll-dunn")!.Choices.Single(x => x.Id == "order").IsAvailable(low), "Güvenmeden suçu üstlendi.");
            foreach (var (choice, end) in new[] { ("school", CompanionQuests.School), ("road", CompanionQuests.Road), ("leave", CompanionQuests.Unsaid) })
            {
                var s = Start(YurienId);
                Tell(s, "yurien-bottle", "tomorrow");
                Assert(StoryDirector.EventOnStep(s, WorldLocationCatalog.DeltaVillage, true)?.Id == "companion-bottle-reeds", "Sazlık’taki ev açılmadı.");
                int trust = Of(s, YurienId).Trust;
                Tell(s, "companion-bottle-reeds", "cork");
                trust = Of(s, YurienId).Trust;
                Tell(s, "companion-bottle-cork", choice);
                Assert(CompanionQuests.BottleEnd(s) == end && Of(s, YurienId).Trust > trust == (end != CompanionQuests.Unsaid), end + " kapanmadı.");
            }
        });

        Run("Yoldaşlar: kaçırılan Dunn ve bakılmadan içirilen şişe", () =>
        {
            foreach (string chase in new[] { "tackle", "stop" })
            {
                var s = Start(EddaId);
                Tell(s, "edda-roll", "go");
                Tell(s, "companion-roll-ledger", "edda");
                int trust = Of(s, EddaId).Trust;
                Tell(s, "companion-roll-quay", "shout");
                s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(StoryDirector.EventOnSearch(s, WorldLocationCatalog.GoldPort)?.Id == "companion-roll-chase", "Kaçış kayıtta kayboldu.");
                Tell(s, "companion-roll-chase", chase, 1);
                Tell(s, "companion-roll-silence", "carry");
                Assert(CompanionQuests.RollEnd(s) == CompanionQuests.Lost && s.Story.Quest(CompanionQuests.Roll).Status == QuestStatus.Completed && Of(s, EddaId).Trust == trust - 15, "Dunn’ın ölümü yazılmadı.");
                Assert(CompanionEpilogue.For(s, EndingRules.Restore).Single().Text.Contains("Altın Liman"), "Epilog Dunn’ı unuttu.");
            }
            foreach (string bottle in new[] { "mine", "hers" })
            {
                var s = Start(YurienId);
                Tell(s, "yurien-bottle", "tomorrow");
                int trust = Of(s, YurienId).Trust;
                Tell(s, "companion-bottle-reeds", bottle);
                Assert(!CompanionScenes.Find("companion-bottle-cork")!.CanTrigger(s), "Yanlış dozdan sonra şifa geldi.");
                Tell(s, "companion-bottle-grief", "leave");
                Assert(CompanionQuests.BottleEnd(s) == CompanionQuests.Grief && s.Story.Quest(CompanionQuests.Bottle).Status == QuestStatus.Completed && Of(s, YurienId).Trust == trust - 15, "Soren’in ölümü yazılmadı.");
            }
        });

        Run("Yoldaşlar: yarım görevin eşyası kalır, yol yalnız da biter", () =>
        {
            foreach (bool dead in new[] { true, false })
                foreach (string who in new[] { EddaId, YurienId })
                {
                    var s = Start(EddaId, YurienId);
                    var c = Of(s, who);
                    var quest = s.Story.Quest(c.Data.Quest);
                    quest.Start();
                    if (dead) s.Companions.Die(c, "Kurt"); else s.Companions.Part(c);
                    if (dead) Tell(s, who + "-grave", CompanionScenes.Find(who + "-grave")!.Choices[0].Id);
                    Assert(s.Player.Inventory.Items.OfType<QuestItem>().Count(x => x.QuestKey == c.Data.QuestKey) == 1 && quest.Status == QuestStatus.Active, "Görev eşyası kayboldu.");
                    var copy = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                    for (int guard = 0; guard < 4 && copy.Story.Quest(c.Data.Quest).ActiveObjective is { Site: { } site } && copy.Story.Quest(c.Data.Quest).Status == QuestStatus.Active; guard++)
                    {
                        Assert(StoryDirector.Markers(copy).Any(m => m.Hex == site), "Haritada işaret yok.");
                        copy.PlaceAt(site);
                        var found = StoryDirector.EventOnSearch(copy, site);
                        Assert(found is CompanionScene && found.Id.EndsWith("-alone"), "Yalnız yol açılmadı: " + found?.Id);
                        Assert(found!.Pages.All(p => !CompanionScenes.Fill(copy, p).Contains('{')) && (dead || !CompanionScenes.Fill(copy, found.Pages[^1]).Contains("Ne kadarını")), "Yaşayan biri ölmüş gibi anıldı.");
                        Tell(copy, found.Id, found.Choices[0].Id);
                    }
                    Assert(copy.Story.Quest(c.Data.Quest).Status == QuestStatus.Completed && copy.Companions.Keepsake(c.Data) is null, "Yarım görev kapanmadı.");
                    if (dead) continue;
                    // Dostça ayrılan geri gelirse eşyası ona döner.
                    Assert(s.Companions.Join(who) || who == YurienId, "Geri dönemedi.");
                    if (Of(s, who).Around) Assert(s.Companions.Keepsake(c.Data) is null, "Eşya iki yerde.");
                }
        });

        Run("Yoldaşlar: Marcus’un defteri, iki görüş, tek anı", () =>
        {
            var s = Start(EddaId, YurienId);
            Assert(CompanionScenes.AfterEcho(s, 5) is null, "Erken sahne.");
            foreach (var (with, scene) in new[] { (new[] { EddaId, YurienId }, "notebook-both"), (new[] { EddaId }, "notebook-edda"), (new[] { YurienId }, "notebook-yurien") })
            {
                s = Start(with);
                s.Story.SetFlag("echo:heard:6");
                Assert(CompanionScenes.AfterEcho(s, 6)?.Id == scene, scene);
                Tell(s, scene, "tell");
                Assert(CompanionScenes.AfterEcho(s, 6) is null && s.Companions.Note("notebook") == "tell" && with.All(x => s.Companions.Has(x + ":knows")), "Sahne yinelendi.");
            }
            Assert(CompanionScenes.AfterEcho(Start(), 6) is null, "Yalnız oyuncuya sahne açıldı.");
            // Tarafı tutulan kişinin güveni çok düşükse de küslük önceden yazar.
            foreach (var (edda, yurien) in new[] { (20, 60), (22, 38), (21, 38), (60, 37), (60, 38) })
            {
                s = Start(EddaId, YurienId);
                Of(s, EddaId).SetTrustForQa(edda);
                Of(s, YurienId).SetTrustForQa(yurien);
                bool warned = s.Companions.WouldStrain(YurienId);
                s.Story.SetFlag("echo:heard:6");
                Tell(s, "notebook-both", "keep");
                Assert(s.Companions.Rift == warned && warned == (edda < 22 || yurien < 38), $"Edda {edda}, Yurien {yurien}: yazan {warned}, olan {s.Companions.Rift}.");
            }
            // Güçlü güven taraf tutmayı kaldırır, zayıf güven küstürür, tuz barıştırır.
            foreach (bool weak in new[] { false, true })
            {
                s = Start(EddaId, YurienId);
                foreach (var c in s.Companions.Party) c.SetTrustForQa(weak ? 32 : 60);
                bool warned = s.Companions.WouldStrain(YurienId);
                s.Story.SetFlag("echo:heard:6");
                Tell(s, "notebook-both", "keep");
                Assert(warned == weak && s.Companions.Rift == weak && s.Companions.Party.Count == (weak ? 1 : 2), "Küslük önceden yazanla aynı değil.");
                if (!weak) continue;
                var waiting = s.Companions.Fellowship.Single(x => !x.Walks);
                Assert(!s.Companions.Walk(waiting), "Küsler yan yana yürüdü.");
                s.PlaceAt(new HexCoordinate(-2, 1));
                Camp(s);
                Assert(CompanionScenes.Tonight(s, "")?.Scene.Id == "pair-peace", "Barışma yolu yok.");
                Tell(s, "pair-peace", "salt");
                Assert(!s.Companions.Rift && s.Companions.Walk(waiting), "Barışmadılar.");
            }
            // Okurken orada olmayan, sen göstermeden bilmez.
            s = Start(EddaId, YurienId);
            foreach (var c in s.Companions.Party) c.SetTrustForQa(100);
            s.Companions.Bench(Of(s, YurienId));
            s.Story.SetFlag("echo:heard:6");
            Tell(s, "notebook-edda", "keep");
            Assert(!s.Companions.Has("yurien:knows"), "Kampta kalan bildi.");
            s.PlaceAt(new HexCoordinate(-2, 1));
            foreach (var talk in CompanionScenes.Talks.Where(x => !x.Scene.AfterNotebook)) s.Story.MarkCompleted(talk.Scene.Id);
            Camp(s);
            Assert(CompanionScenes.Tonight(s, YurienId)?.Scene.Id == "yurien-told" && CompanionScenes.Tonight(s, EddaId)?.Scene.Id == "edda-cedric" && CompanionScenes.Tonight(s, "") is null, "Bilmeyen konuştu.");
        });

        Run("Yoldaşlar: defterden önce hiçbir söz sırrı sezdirmez", () =>
        {
            string[] secret = ["Saren", "ödenmiş", "Kesenin", "kesesi", "parasını", "Paralarını", "içeriden ödenen", "kim tuttu", "düzenle", "kendi ailesi", "Marcus"];
            foreach (var scene in CompanionScenes.All.Where(x => !x.AfterNotebook))
                foreach (string text in scene.Pages.Concat(scene.Choices.SelectMany(c => new[] { c.Label, c.SuccessText, c.FailureText, c.RequirementText })).Append(scene.Title))
                    foreach (string word in secret) Assert(!text.Contains(word), $"{scene.Id} sırrı sezdiriyor: {word}");
            foreach (string text in Conscience.Lines.Concat(CompanionCatalog.All.SelectMany(x => new[] { x.Role, x.Goal, x.Limit })).Concat(CompanionQuests.Quests().SelectMany(q => q.Objectives.Select(o => o.Text).Append(q.Title).Append(q.Description))))
                foreach (string word in secret) Assert(!text.Contains(word), "Sır sızdı: " + text);
            // Epilogda defter satırı yalnız bilen için çıkar.
            var s = Start(EddaId);
            s.Companions.Mark("notebook", "tell");
            Assert(!CompanionEpilogue.For(s, EndingRules.Restore).Single().Text.Contains("Marcus"), "Bilmeyen epilogda bildi.");
            // Orada olmayan Yurien arşivdeki yazıyı görmemiştir.
            s = Start(YurienId);
            s.Companions.Bench(Of(s, YurienId));
            Conscience.Comment(s, "tower-archive/continue", new StoryOutcome(true, "", [], null));
            Assert(!s.Companions.Has("yurien:saw-archive"), "Kampta kalan arşivi gördü.");
        });

        Run("Yoldaşlar: grup savaşında erişim, siper, av ve sıra", () =>
        {
            var s = Start(EddaId, YurienId);
            var combat = new CombatService(new FixedDiceRoller());
            PartyMember[] Party() => [new(s.Player, combat), .. s.Companions.Party.Select(x => new PartyMember(x.Body, combat, x) { WantsRear = x.Rear })];
            var party = Party();
            var wolf = EnemyCatalog.Create(new EnemyDefinition("wolf", Biome.Forest, "Kurt", "common"));
            var brute = EnemyCatalog.Create(new EnemyDefinition("dummy", Biome.Plains, "Nöbetçi", "common"));
            var witch = EnemyCatalog.Create(new EnemyDefinition("swamp-witch", Biome.Swamp, "Cadı", "common"));
            Assert(party[2].Rear && !party[1].Rear, "Arbaletli Yurien arkada durmalı.");
            Assert(!PartyRules.Reaches(brute, false, party[2], party) && PartyRules.Reaches(witch, false, party[2], party) && PartyRules.Reaches(brute, true, party[2], party), "Arka saf koruması.");
            Assert(PartyRules.Target(brute, false, party, 1, 0) == 0 && PartyRules.Target(brute, false, party, 1, 1) == 1 && PartyRules.Target(brute, false, party, 1, 0, grudge: 1) == 1, "Karşısındaki ve son vuran.");
            Assert(PartyRules.Target(brute, false, party, 1, 0, grudge: 2) == 0, "Ulaşamadığı kişiye kinlendi.");
            Assert(PartyRules.Target(witch, false, party, 1, 0) == 2, "Uzaktan vuran arkadakini seçmeli.");
            party[1].Body.ReceiveDamage(6);
            Assert(PartyRules.Target(wolf, false, party, 1, 0) == 1, "Avcı en yaralıya gitmeli.");
            party[1].Body.Heal(6);
            s.Player.ReceiveDamage(5);
            party[1].Body.DefenseBonus = 2;
            Assert(PartyRules.Target(wolf, false, party, 1, 0) == 1 && PartyRules.Target(brute, false, party, 1, 0, 0) == 1 && PartyRules.Target(witch, false, party, 1, 0) == 2, "Siper alan Edda yalnız yakın saldırıyı çekmeli.");
            party[1].Body.DefenseBonus = 0;
            s.Player.DefenseBonus = 2;
            Assert(PartyRules.Target(brute, false, party, 1, 1) == 1, "Siper alan oyuncu herkesi üstüne çekmemeli.");
            s.Player.DefenseBonus = 0;
            var boss = new MiniBossNpc("Baş", "boss.x", 20, 12, new ClericClass(), 5, "Işın");
            Assert(Enumerable.Range(1, 3).Select(turn => PartyRules.Target(boss, false, party, turn, 0)).SequenceEqual([0, 1, 2]) || Enumerable.Range(1, 2).Select(turn => PartyRules.Target(boss, false, party, turn, 0)).SequenceEqual([0, 1]), "Baş düşman herkese dönmeli.");
            // Ön saf boşalınca arkadaki açılır, geride duran hedef olmaz.
            party[1].Sits = true;
            s.Player.ReceiveDamage(s.Player.Health);
            Assert(PartyRules.Target(brute, false, party, 1, 0) == 2, "Ön saf boşken arka saf açılmalı.");
        });

        Run("Yoldaşlar: şifa yerdekini kaldırır, kendi başına hamle kurala uyar", () =>
        {
            var s = Start(EddaId, YurienId);
            var combat = new CombatService(new FixedDiceRoller());
            PartyMember[] party = [new(s.Player, combat), .. s.Companions.Party.Select(x => new PartyMember(x.Body, combat, x) { WantsRear = x.Rear })];
            EnemyNpc[] foes = [EnemyCatalog.Create(new EnemyDefinition("dummy", Biome.Plains, "Nöbetçi", "common")), EnemyCatalog.Create(new EnemyDefinition("dummy", Biome.Plains, "Okçu", "common"))];
            foes[0].ReceiveDamage(8);
            static BattleSpot Spot(int _) => new();
            Assert(PartyRules.Decide(party[2], party, foes, [0, 1], Spot) is { Kind: AutoKind.Attack or AutoKind.Technique, Target: 0 }, "Düşürebileceğini seçmeli.");
            Assert(PartyRules.Decide(party[1], party, foes, [1], Spot).Target == 1, "Ulaşamadığına vurdu.");
            s.Player.ReceiveDamage(s.Player.Health);
            Assert(PartyRules.Decide(party[2], party, foes, [0, 1], Spot) is { Kind: AutoKind.Power, Aid: 0 }, "Yerdeki oyuncuyu kaldırmalı.");
            while (s.Companions.Find(YurienId).Body.TrySpendPowerPoint()) { }
            Assert(PartyRules.Decide(party[2], party, foes, [0, 1], Spot).Kind != AutoKind.Power, "Gücü yokken şifa seçti.");
            s.Player.RestoreState(1, 0);
            Assert(PartyRules.Decide(party[1], party, foes, [0], Spot).Kind is AutoKind.Power or AutoKind.Defend, "Edda düşmek üzere olanın önüne geçmeli.");
            Assert(PartyRules.Decide(party[2], party, foes, [], Spot).Kind == AutoKind.Defend, "Hedefsiz kalan siper almalı.");
        });

        Run("Yoldaşlar: düşen kalkar, sarılmamış yarayla düşen ölür", () =>
        {
            var s = Start(EddaId, YurienId);
            var edda = Of(s, EddaId);
            edda.Body.ReceiveDamage(edda.Body.Health);
            Companions.GetUp(edda.Body, "Kurt");
            Assert(edda.Body.Health == 1 && edda.AtRisk && edda.Walks, "Düşen derin yarayla kalkmalı.");
            Companions.GetUp(edda.Body, "Kurt");
            Assert(edda.Body.Injuries.All.Count == 1, "Ayakta olan yeniden yaralandı.");
            s.Companions.Die(edda, "Kurt");
            s.Companions.Die(edda, "Kurt");
            Assert(edda.State == CompanionState.Dead && s.Companions.Party.Single().Id == YurienId && s.Companions.NextWaiting()?.Id == "edda-grave", "Ölüm işlemedi.");
            Tell(s, "edda-grave", "soup");
            var copy = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(copy.Companions.NextWaiting() is null && !copy.Companions.Join(EddaId) && copy.Companions.Note("edda:cause") == "Kurt", "Ölüm kayda geçmedi.");
            foreach (var scene in CompanionScenes.All.Where(x => x.Id.StartsWith("pair-") || x.Id == "notebook-both"))
                Assert(CompanionScenes.Tonight(copy, "") is null && CompanionScenes.AfterEcho(copy, 6)?.Id != "notebook-both", "Ölen konuştu.");
            Assert(!CompanionScenes.Find("companion-roll-dunn")!.CanTrigger(copy) && Conscience.Against(copy, Conscience.Crime("theft")).All(x => x.Who.Id != EddaId), "Ölen görev sahnesinde.");
        });

        Run("Yoldaşlar: düşman kalabalığa göre sertleşir, ödül değişmez", () =>
        {
            for (int companions = 0; companions <= 2; companions++)
            {
                var foe = EnemyCatalog.Create(new EnemyDefinition("dummy", Biome.Plains, "Nöbetçi", "uncommon"));
                var (xp, gold, hp, ac) = (foe.RewardExperience, foe.RewardGold, foe.MaxHealth, foe.ArmorClass);
                PartyRules.Harden([foe], companions);
                PartyRules.Harden([foe], companions);
                Assert(foe.RewardExperience == xp && foe.RewardGold == gold && foe.ArmorClass == ac && foe.Health == foe.MaxHealth, "Ödül ya da AC değişti.");
                Assert(foe.MaxHealth > hp == companions > 0 && foe.Hardened == companions > 0, "Can beklenmedik.");
            }
            Assert(PartyRules.Reinforcements(3, 2, 6) == 1 && PartyRules.Reinforcements(4, 2, 6) == 0 && PartyRules.Reinforcements(1, 1, 6) == 0 && PartyRules.Reinforcements(1, 2, 2) == 0, "Takviye sınırı.");
        });

        Run("Yoldaşlar: aynı savaş yalnız, tek ve iki yoldaşla anlamlı kalır", () =>
        {
            foreach (var foe in PartyReport.Foes.Skip(1).Take(2))
            {
                var rows = Enumerable.Range(0, 3).Select(n => PartyReport.Measure("champion", foe, n, 160)).ToArray();
                Assert(rows[1].Wins >= rows[0].Wins - 3 && rows[2].Wins >= rows[0].Wins - 3, $"{foe.Name}: yoldaş zarar veriyor.");
                Assert(rows[1].HeroTaken + rows[1].FriendTaken > rows[0].HeroTaken * .6 && rows[2].HeroTaken + rows[2].FriendTaken > rows[0].HeroTaken, $"{foe.Name}: savaş boşaldı.");
                Assert(rows[2].Rounds >= rows[0].Rounds * .8 && rows[2].Rounds < 9, $"{foe.Name}: tur sayısı {rows[2].Rounds}.");
            }
        });

        Run("Yoldaşlar: kule. İlk darbe oyuncuya iner, diriltme sürer, ikinci savaşta yine iki kişi", () =>
        {
            var s = Start(EddaId, YurienId);
            var first = (CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
            Of(s, EddaId).Body.Injuries.Hurt(BodyPart.Ribs, true, "Göz Piskoposu");
            Of(s, YurienId).Body.ReceiveDamage(500);
            int edda = Of(s, EddaId).Body.Health;
            // Ekran hedef olarak yoldaş verse bile hüküm oyuncuya iner.
            var strike = first.EnemyTurn(s, first.CreateEnemy(s), new CombatService(new FixedDiceRoller()), Of(s, EddaId).Body);
            Assert(strike.Kind == EnemyTurnKind.ScriptedDefeat && s.Player.Health == 0 && Of(s, EddaId).Body.Health == edda, "Hüküm yoldaşa indi.");
            var rider = StoryCatalog.Find("rider-revival")!;
            Assert(rider.CanTrigger(s), "Yoldaşlar diriltmeyi engelledi.");
            rider.Resolve(s, rider.Choices[0], null);
            Assert(StoryDirector.Finish(s, rider)?.Id == "companion-after-fall" && s.Player.IsAlive, "Düşüşten sonra gelmediler.");
            Assert(s.Companions.Party.Count == 2 && s.Companions.All.Count == 2 && s.Companions.Party.All(x => x.Body.Health == x.Body.MaxHealth && !x.AtRisk), "Toparlanmadılar ya da çoğaldılar.");
            Tell(s, "companion-after-fall", "rider");
            var alone = Start();
            alone.Story.SetFlag(StoryFlags.ScriptedDefeat);
            alone.Story.SetFlag(StoryFlags.Fatebreaker);
            Assert(!CompanionScenes.Find("companion-after-fall")!.CanTrigger(alone), "Yalnız oyuncuya yoldaş sahnesi açıldı.");
            var second = (CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!;
            var target = Of(s, YurienId).Body;
            var turn = second.EnemyTurn(s, second.CreateEnemy(s), new CombatService(new FixedDiceRoller(19, 3)), target);
            Assert(turn.Kind == EnemyTurnKind.Attack && target.Health < target.MaxHealth && s.Player.Health == s.Player.MaxHealth, "İkinci savaşta hedef yanlış.");
        });

        Run("Yoldaşlar: ana hikâye iki yoldaşla prologdan finale", () =>
        {
            foreach (string[] with in new[] { Array.Empty<string>(), [EddaId], [EddaId, YurienId] })
            {
                var s = GateOpenSession();
                foreach (string id in with) s.Companions.JoinForTest(id);
                var seen = new List<string>();
                EndingStoryEvent? ending = null;
                for (int leg = 0; leg < 12 && ending is null; leg++)
                {
                    var story = Travel(s, HexMap.EyeTower);
                    Assert(story is not null, "Kule yolunda olay yok.");
                    while (story is not null and not EndingStoryEvent)
                    {
                        StoryDirector.Begin(s, story);
                        seen.Add(story.Id);
                        if (story is CombatStoryEvent battle) Fight(s, battle);
                        else
                        {
                            var choice = story.Choices.First(x => x.IsAvailable(s) && x.Id != "pass");
                            Conscience.Comment(s, $"{story.Id}/{choice.Id}", story.Resolve(s, choice, choice.Check is { } check ? new FixedDiceRoller(20).RollD20(SkillCheckStoryEvent.CheckBonus(s, check)) : null));
                        }
                        story = StoryDirector.Finish(s, story);
                    }
                    ending = story as EndingStoryEvent;
                }
                Assert(ending is not null, $"{with.Length} yoldaşla finale ulaşılamadı: {string.Join(" > ", seen)}");
                Assert(seen.Contains("companion-after-fall") == with.Length > 0 && seen.Count(x => x == "vaelor-final-fight") == 1 && s.Companions.Party.Count == with.Length, "Kule olayları: " + string.Join(" > ", seen));
                Assert(with.Length < 2 || s.Companions.Has("yurien:saw-archive"), "Yurien arşivi görmedi.");
                Assert(s.Player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor && s.Story.VaelorState == VaelorState.Defeated, "Kaderbozan ya da ikinci savaş eksik.");
            }
        });

        Run("Yoldaşlar: dört final, kişisel sonuçlar, ölen yanında değil", () =>
        {
            foreach (var ending in StoryCatalog.Endings)
                foreach (var state in new CompanionState?[] { null, CompanionState.Active, CompanionState.Dead, CompanionState.Left, CompanionState.Gone, CompanionState.Betrayed })
                {
                    var s = Start();
                    if (state is not null)
                        foreach (string id in new[] { EddaId, YurienId })
                        {
                            s.Companions.JoinForTest(id);
                            var c = Of(s, id);
                            if (state == CompanionState.Dead) s.Companions.Die(c, "Kurt");
                            if (state == CompanionState.Left) s.Companions.Part(c);
                            if (state == CompanionState.Gone) s.Companions.Break(c);
                            if (state == CompanionState.Betrayed) s.Companions.Betray(c);
                        }
                    s.Story.VaelorState = VaelorState.Defeated;
                    foreach (var (stone, mode) in new[] { ("root", "cleanse"), ("sky", "protect"), ("sun", "share") }) s.Story.SetFlag(StoryFlags.WaystoneMode(stone), mode);
                    foreach (string region in EndingRules.TrustRegions) s.Story.AddTrust(region, 2);
                    Assert(ending.IsUnlocked(s.Story), ending.Title + " koşulu değişti.");
                    string plain = StoryDirector.ChooseEnding(s, VaelorState.Imprisoned, ending).Text;
                    Assert(!plain.Contains("Edda") && !plain.Contains("Yurien") && s.Story.ChosenEnding == ending.EndingId, "Asıl epilog değişti.");
                    var lines = CompanionEpilogue.For(s, ending.EndingId);
                    Assert(lines.Length == (state is null ? 0 : 2) && CompanionEpilogue.Pair(s) != "" == (state == CompanionState.Active), "Satır sayısı.");
                    foreach (var line in lines)
                    {
                        Assert(line.Text.Length is > 40 and < 460 && !line.Text.Contains('{'), "Satır uzunluğu: " + line.Text.Length);
                        if (state is CompanionState.Dead or CompanionState.Left or CompanionState.Gone or CompanionState.Betrayed)
                            foreach (string living in new[] { "Evinizin", "çorba buldu", "masası var", "her sabah okuyor", "Yarın gidecek", "altını çiziyor", "kapısında duruyor", "kâğıt bağladı. Son" })
                                Assert(!line.Text.Contains(living), $"{state}: yanındaymış gibi anıldı: {line.Text}");
                    }
                }
            var warm = Start(EddaId, YurienId);
            foreach (string end in new[] { CompanionQuests.Law, CompanionQuests.Mercy, CompanionQuests.Order, "" })
            {
                if (end != "") warm.Companions.Mark("roll:end", end);
                Assert(CompanionEpilogue.For(warm, EndingRules.Share)[0].Text.Length > 60, "Görev sonucu satırı.");
            }
            Assert(StoryCatalog.Endings.Select(x => CompanionEpilogue.For(warm, x.EndingId)[0].Text).Distinct().Count() == 4, "Dört final aynı satırı veriyor.");
        });

        Run("Yoldaşlar: adlar, inanç ve tarihler", () =>
        {
            string[] gods = ["aharon", "nymera", "tharok", "sylvaera", "vaelith", "morveth", "eryndra", "chronar", ""];
            foreach (var c in CompanionCatalog.All)
            {
                Assert(gods.Contains(c.Faith) && RaceCatalog.Find(c.RaceId) is not null && c.Role != "" && c.Goal != "" && c.Limit != "", c.Id);
                Assert(ResidentData.All.All(x => x.Person.Name.Split(' ')[0] != c.Name), c.Name + " adı yerleşimde de var.");
            }
            var s = Start(EddaId, YurienId);
            Assert(Companions.Active(s).Select(x => x.Faith).SequenceEqual(["tharok", "nymera"]), "Etkin yoldaşlar ve inançları.");
            // 1800 − 1462 = 338, 1800 − 1460 = 340, 1469 − 1460 = 9.
            string all = string.Join(" ", CompanionScenes.All.SelectMany(x => x.Pages));
            Assert(all.Contains("Üç yüz otuz sekiz") && all.Contains("Üç yüz kırk yıl") && all.Contains("Kızıl Gece’den dokuz yıl sonra"), "Tarih hesabı.");
        });
    }
}
