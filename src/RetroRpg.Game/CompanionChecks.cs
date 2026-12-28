using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --companions: yoldaşların tamamı ekrandan oynanır. Bütün sahneler, yoldaş sayfası, kamp, itirazlar, grup savaşları,
// Voss evi ve tekrar izleme, iki Vaelor savaşı ve dört final.
internal static class CompanionChecks
{
    private const string Edda = CompanionCatalog.Edda, Yurien = CompanionCatalog.Yurien;
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Yoldaş: " + reason); }

    // Sıradaki yüzleri verir, bitince 11 atar. Savaşlar aynı sonucu versin diye yalnız denetimde kullanılır.
    private sealed class Script : IDiceRoller
    {
        private readonly Queue<int> _next = new();
        public void Push(params int[] values) { _next.Clear(); foreach (int x in values) _next.Enqueue(x); }
        public int Roll(int sides) => Math.Min(sides, _next.Count > 0 ? _next.Dequeue() : sides == 20 ? 11 : 3);
        public D20Roll RollD20(int bonus = 0) => new(Roll(20), bonus);
    }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot, string folder)
    {
        var x = new Stage(form, fresh, shot);
        x.Log = Path.Combine(folder, "basis.txt");
        x.Scenes();
        x.Roster();
        x.CampFire();
        x.Objections();
        x.Battles();
        x.VossHouse();
        x.Tower();
        x.Endings();
    }

    private sealed class Stage(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        internal string Log = "";
        private GameSession Start(int level = 4, params string[] with)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Story.Flags["archive:source"] = "archive";
            s.Player.RestoreProgression(level, 0, -1);
            s.Player.RestoreState(s.Player.MaxHealth, 120);
            if (s.Player.Inventory.Items.Count == 0) ItemCatalog.GiveStartingKit(s.Player);
            foreach (string id in with) Check(s.Companions.JoinForTest(id), id + " katılamadı");
            foreach (var c in s.Companions.Fellowship) c.Trust60();
            s.PlaceAt(Forest(s));
            form.UseSessionForQa(s);
            return s;
        }
        private static HexCoordinate Forest(GameSession s) => s.Map.Tiles.Values.Where(t => t.Biome == Biome.Forest && !t.IsLocked && !t.IsForcedCombat && !t.HasQuest)
            .OrderBy(t => Math.Abs(t.Coordinate.DistanceTo(default) - 3)).First().Coordinate;
        private T Screen<T>() where T : GameScreen => form.CurrentScreen as T ?? throw new InvalidOperationException($"{typeof(T).Name} beklenirken {form.CurrentScreen?.GetType().Name} açık");
        private void Press(string text)
        {
            var button = form.CurrentScreen!.ButtonsForQa.FirstOrDefault(b => b.Text == text);
            Check(button is not null, $"{form.CurrentScreen!.GetType().Name} ekranında “{text}” yok: " + string.Join(", ", form.CurrentScreen.ButtonsForQa.Select(b => b.Text)));
            button!.OnClick();
        }

        // Açık sahneyi oyuncu gibi basarak bitirir. Uzun süre dokunulmayan sayfada yeni söz belirmez.
        private void Play(string choice, string? name = null)
        {
            var screen = Screen<CompanionSceneScreen>();
            for (int guard = 0; !screen.ChoosingForQa; guard++)
            {
                Check(guard < 60, screen.SceneForQa.Id + " ilerlemiyor");
                var before = screen.StateForQa;
                screen.TickForQa(60);
                Check(screen.StateForQa == before, screen.SceneForQa.Id + ": söz kendiliğinden geldi");
                screen.HandleKey(Keys.Enter);
                var after = screen.StateForQa;
                Check(after.Page - before.Page + (after.Page == before.Page ? after.Line - before.Line : 0) == 1 || after.Step != before.Step, screen.SceneForQa.Id + ": bir basış birden çok iş yaptı");
            }
            if (name is not null) shot(name + "-secim");
            screen.ChooseForQa(choice);
            for (int i = 0; i < 6 && form.CurrentScreen == screen && screen.StateForQa.Step == "Rolling"; i++) { screen.TickForQa(30); screen.HandleKey(Keys.Enter); }
            if (form.CurrentScreen != screen) return;
            if (name is not null) shot($"{name}-{choice}");
            screen.HandleKey(Keys.Enter);
            Check(form.CurrentScreen != screen, screen.SceneForQa.Id + " kapanmadı");
        }

        // Bir sahnenin her sayfası, seçenekleri ve bütün sonuçları.
        internal void Scenes()
        {
            foreach (var scene in CompanionScenes.All)
            {
                string[] with = scene.Id.EndsWith("-meet") || scene.Id.EndsWith("-join") || scene.Id.EndsWith("-alone") ? []
                    : scene.Id is "notebook-edda" or "edda-grave" ? [Edda] : scene.Id is "notebook-yurien" ? [Yurien] : [Edda, Yurien];
                for (int i = 0; i < scene.Choices.Count; i++)
                {
                    var s = Start(4, with);
                    if (scene.Id.EndsWith("-grave")) s.Companions.Die(s.Companions.Find(scene.Id.Split('-')[0]), "Kurt");
                    if (scene.Id == "companion-bottle-reeds-alone" || scene.Id.StartsWith("companion-roll-") && scene.Id.EndsWith("alone")) s.Player.Inventory.Add(new QuestItem("Emanet", "companion:" + (scene.Id.Contains("roll") ? Edda : Yurien)));
                    s.Player.Inventory.Add(new Consumable("Şifalı Ot", 6, .2, 4));
                    foreach (var q in s.Story.Quests.Values.OfType<WaystoneQuest>().Take(1)) { q.Start(); q.Complete(); }
                    s.Story.Quest(CompanionQuests.Roll).Start();
                    s.Story.Quest(CompanionQuests.Bottle).Start();
                    var choice = scene.Choices[i];
                    var dice = new Script();
                    dice.Push(i == 0 ? 20 : 3);
                    bool closed = false;
                    form.ShowMap();
                    form.Cover(new CompanionSceneScreen(form, s, scene, () => { closed = true; form.Uncover(); }, null, dice));
                    var screen = Screen<CompanionSceneScreen>();
                    if (i == 0 && LastLine(s, scene, screen.StateForQa)) shot($"sahne-{scene.Id}-0");
                    for (int guard = 0; !screen.ChoosingForQa; guard++)
                    {
                        Check(guard < 60, scene.Id + " ilerlemiyor");
                        var now = screen.StateForQa;
                        screen.TickForQa(40);
                        Check(screen.StateForQa == now, scene.Id + ": söz kendiliğinden geldi");
                        screen.HandleKey(Keys.Enter);
                        if (i == 0 && LastLine(s, scene, screen.StateForQa)) shot($"sahne-{scene.Id}-{screen.StateForQa.Page}");
                    }
                    if (i == 0) shot($"sahne-{scene.Id}-secim");
                    Check(choice.IsAvailable(s), $"{scene.Id}/{choice.Id} denetimde kapalı: {choice.RequirementText}");
                    screen.ChooseForQa(choice.Id);
                    for (int g = 0; g < 6 && screen.StateForQa.Step == "Rolling"; g++) { screen.TickForQa(30); screen.HandleKey(Keys.Enter); }
                    if (!closed) { shot($"sahne-{scene.Id}-{choice.Id}"); screen.HandleKey(Keys.Enter); }
                    Check(closed, scene.Id + " kapanmadı");
                }
            }
        }
        private static bool LastLine(GameSession s, CompanionScene scene, (string Step, int Page, int Line) at) =>
            at.Step == "Lines" && at.Line == CompanionScenes.Fill(s, scene.Pages[at.Page]).Split('\n').Length - 1;

        private CompanionScreen OpenRoster()
        {
            form.ShowMap();
            form.ShowCompanions();
            return Screen<CompanionScreen>();
        }

        // Yoldaş sayfası: her durum, katılma koşulu, üçüncü kişi yasağı, ekipman, yara, ayrılık ve kayıt.
        internal void Roster()
        {
            var s = Start();
            form.ShowMap();
            Check(form.CurrentScreen!.ButtonsForQa.All(b => !b.Text.StartsWith("YOLDAŞ", StringComparison.Ordinal)), "Tanışmadan sayfa göründü");
            s.Companions.Offer(Edda);
            s.Companions.Offer(Yurien);
            form.ShowMap();
            shot("sayfa-harita-dugmesi");
            form.CurrentScreen!.HandleKey(Keys.Y);
            shot("sayfa-teklif");
            Check(!form.CurrentScreen!.ButtonsForQa.Any(b => b.Text == "ÇAĞIR"), "Uzaktan çağrılabildi");
            s.PlaceAt(StoryCatalog.Redburg);
            OpenRoster().PressForQa("ÇAĞIR");
            Check(s.Companions.Find(Edda).Walks && s.Companions.Party.Count == 1, "Edda çağrılamadı");
            s.PlaceAt(StoryCatalog.Greenford);
            Check(!OpenRoster().ButtonsForQa.Any(b => b.Text == "ÇAĞIR"), "Yurien taş uyanmadan katıldı");
            foreach (var q in s.Story.Quests.Values.OfType<WaystoneQuest>().Take(1)) { q.Start(); q.Complete(); }
            OpenRoster().PressForQa("ÇAĞIR");
            Check(s.Companions.Together && !s.Companions.Join(Edda) && s.Companions.Party.Count == 2, "İki kişi yürümüyor ya da kişi iki kez katıldı");
            shot("sayfa-ikisi");

            // Kampta bekleme ve geri dönüş, saf ve kendi bildiğini yapma.
            Press("KAMPTA KALSIN");
            Check(s.Companions.Party.Count == 1 && s.Companions.Fellowship.Count == 2, "Bekleyen kişi kampta değil");
            shot("sayfa-kampta");
            Press("YANIMA GEL");
            Press("ARKA SAFTA");
            Press("ÖN SAFTA");
            Press("SEN YÖNET");
            Check(s.Companions.Find(Yurien).Rear && s.Companions.Fellowship.Count(c => c.Auto) == 1, "Saf ya da yönetim değişmedi");

            // Yara: risk sayfada yazar, sarınca kalkar.
            var edda = s.Companions.Find(Edda);
            edda.Body.Injuries.Hurt(BodyPart.Ribs, true, "Kurt");
            edda.Body.ReceiveDamage(9);
            OpenRoster();
            shot("sayfa-derin-yara");
            int hour = s.TotalHours;
            Press("YARASINI SAR");
            Check(!edda.AtRisk && s.TotalHours == hour + 2, "Bezle sarma iki saat sürmeli");
            shot("sayfa-sarildi");

            // Ekipman: verilen zırh işler, çalıntı mal alınmaz, ayrılınca geri döner.
            var plate = new Armor("Usta İşi Zırh", 90, 12, 5, EquipmentSlot.Torso, ItemRarity.Rare);
            var stolen = new Weapon("mace", "Çalıntı Topuz", 12, 3, 6);
            s.Player.Inventory.Add(plate);
            s.Player.Inventory.Add(stolen);
            s.Player.Inventory.Add(new Weapon("rapier", "Eski Meç", 20, 2, 8));
            MarkStolen(s, stolen);
            int ac = edda.Body.ArmorClass;
            var page = OpenRoster();
            page.OpenGearForQa(edda);
            shot("ekipman");
            Check(s.Companions.GiveBlock(edda, stolen) is not null && s.Companions.Give(edda, plate) && edda.Body.ArmorClass == ac + 3 && !s.Player.Inventory.Items.Contains(plate), "Zırh verilemedi");
            page.OpenGearForQa(edda);
            shot("ekipman-verildi");
            s = GameSession.FromSaveData(s.ToSaveData());
            form.UseSessionForQa(s);
            edda = s.Companions.Find(Edda);
            Check(edda.Body.ArmorClass == ac + 3 && edda.Given.Count == 1 && s.Companions.Together && s.Companions.Fellowship.Count(c => c.Auto) == 1, "Kayıt yoldaşı değiştirdi");
            form.ShowMap();
            OpenRoster();
            Press("YOLLAR AYRILSIN");
            shot("sayfa-ayrilik-sorusu");
            Press("KALSIN");
            Check(edda.Walks, "Vazgeçince ayrıldı");
            Press("YOLLAR AYRILSIN");
            Press("AYRILALIM");
            Check(edda.State == CompanionState.Left && s.Player.Inventory.Items.OfType<Armor>().Any(a => a.Name == "Usta İşi Zırh"), "Ayrılınca eşya dönmedi");
            shot("sayfa-ayrildi");
            s.Companions.Die(s.Companions.Find(Yurien), "Göl Yılanı");
            s.Companions.Drop("yurien-grave");
            OpenRoster();
            shot("sayfa-oldu");
            form.CurrentScreen!.HandleKey(Keys.Escape);
            Check(form.CurrentScreen is MapScreen, "Esc haritaya dönmedi");
        }
        private static void MarkStolen(GameSession s, Item item)
        {
            // Çalıntı işareti yalnız suçla doğar. Kayıttaki alan üzerinden kurulur.
            typeof(Item).GetProperty("StolenCase")!.SetValue(item, 7);
        }

        // Kampta oturanlar, konuşma, ikisinin sahnesi, küslük, nöbet ve kampta duyulan suç.
        internal void CampFire()
        {
            var s = Start(4, Edda, Yurien);
            while (s.Hour != 20) s.AdvanceHours(1);
            form.ShowCamp();
            shot("kamp-atessiz");
            Check(CompanionScenes.Tonight(s, Edda) is null, "Ateşsiz konuşma açıldı");
            s.Camp.Fire("small", new FixedDiceRoller(20));
            form.ShowCamp();
            shot("kamp-ikisi");
            Press("Edda");
            Play("thanks", "kamp-edda");
            Check(form.CurrentScreen is CampScreen && CompanionScenes.Tonight(s, Edda) is null, "Aynı gece ikinci konuşma açıldı");
            Press("İkisini dinle");
            Play("watch", "kamp-ikisi-konusma");
            Press("Yurien");
            Play("label");
            int trust = s.Companions.Find(Yurien).Trust;
            Press("Yurien");
            Check(form.CurrentScreen is CompanionScreen && s.Companions.Find(Yurien).Trust == trust, "Biten konuşma yeniden açıldı");
            shot("kamp-sayfa");
            Press("KAMPA DÖN");
            // Nöbet: baskına hazırlıklı uyanılır, nöbetçi yarım dinlenir.
            var camp = Screen<CampScreen>();
            camp.OpenForQa("night");
            shot("kamp-nobet");
            camp.ChooseForQa("watch-edda");
            shot("kamp-nobet-onay");
            Check(s.Companions.Watcher?.Id == Edda, "Nöbetçi seçilmedi");
            foreach (string kind in new[] { "beast", "outlaw" })
                foreach (string who in new[] { Edda, Yurien })
                {
                    s.Companions.Watcher = s.Companions.Find(who);
                    Check(s.Companions.WatchLineForQa.Length > 10, "Nöbet sözü yok");
                }
            // Baskını nöbetçi görür: aynı geceyi veren tohum aranır, olasılık değiştirilmez.
            for (int seed = 0; seed < 900; seed++)
            {
                var raid = Start(5, Edda, Yurien);
                raid.Flags["social:seed"] = seed.ToString();
                while (raid.Hour != 20) raid.AdvanceHours(1);
                raid.Camp.Fire("small", new FixedDiceRoller(20));
                if (raid.Camp.PickForQa("sleep") != "beast") continue;
                raid.Companions.Watcher = raid.Companions.Find(Edda);
                raid.Camp.Sleep("sleep");
                form.UseSessionForQa(raid);
                form.ShowCamp();
                Check(raid.Camp.EventText.Contains("Edda omzuna dokundu") && !raid.Camp.Night!.Surprised, "Nöbetçi uyandırmadı: " + raid.Camp.EventText);
                shot("kamp-nobet-baskin");
                Screen<CampScreen>().ChooseForQa("fight");
                Screen<CombatScreen>().RestForQa();
                Check(Screen<CombatScreen>().PartyForQa.Party == 3, "Kamp baskınında yoldaşlar yok");
                shot("kamp-nobet-savas");
                break;
            }
            form.UseSessionForQa(s);
            form.ShowCamp();
            // Araları açılınca ikisi yan yana yürümez, uzak otururlar, tuzla barışırlar.
            s.Companions.Quarrel();
            Check(s.Companions.Rift && s.Companions.Party.Count == 1 && s.Companions.WalkBlock(s.Companions.Fellowship.First(c => !c.Walks)) is not null, "Küslük işlemedi");
            s.Companions.Mark("talked:", "0");
            form.ShowCamp();
            shot("kamp-kus");
            Press("İkisini dinle");
            Check(Screen<CompanionSceneScreen>().SceneForQa.Id == "pair-peace", "Barışma sahnesi gelmedi");
            Play("salt", "kamp-baris");
            Check(!s.Companions.Rift, "Barışmadılar");

            // Kampta kalan kişi suçu görmez. Bildirim bulunulan yere ulaşınca bir kez duyar.
            s = Start(4, Edda);
            s.PlaceAt(StoryCatalog.Greenford);
            s.Companions.Bench(s.Companions.Find(Edda));
            int before = s.Companions.Find(Edda).Trust;
            var plan = s.Justice.PlanPurse("ciftci");
            var crime = s.Justice.Commit(plan, new FixedDiceRoller(20));
            Conscience.Witnessed(s, crime.CaseId);
            s.AdvanceHours(1);
            Check(s.Companions.Find(Edda).Trust == before, "Görmediği suçu bildi");
        }

        // İtiraz gerçek düğmelerden önce açılır, bedel yazar. Yurien güvenmiyorsa araya girer.
        internal void Objections()
        {
            var s = Start(4, Edda, Yurien);
            void Open(string key, string name)
            {
                form.ShowMap();
                bool done = false;
                CompanionObjectionScreen.Ask(form, s, key, () => done = true);
                shot("itiraz-" + name);
                Press("VAZGEÇ");
                Check(!done && form.CurrentScreen is MapScreen, name + ": vazgeçince iş yapıldı");
            }
            int edda = s.Companions.Find(Edda).Trust, yurien = s.Companions.Find(Yurien).Trust;
            Open(Conscience.Crime("theft"), "suc");
            Open(Conscience.Threat, "tehdit");
            Open("corrupted-refugees/pass", "multeci");
            Open("waystone-sun-activation/steal", "tas");
            Check(s.Companions.Find(Edda).Trust == edda && s.Companions.Find(Yurien).Trust == yurien, "Vazgeçmek güven götürdü");
            s.Companions.Find(Yurien).SetTrustForQa(20);
            form.ShowMap();
            bool threatened = false;
            CompanionObjectionScreen.Ask(form, s, Conscience.Threat, () => threatened = true);
            shot("itiraz-araya-girdi");
            Check(form.CurrentScreen!.ButtonsForQa.All(b => b.Text != "YİNE DE YAP"), "Araya giren biri varken tehdit açık");
            Press("YURİEN KAMPA DÖNSÜN, SONRA YAP");
            Check(threatened && !s.Companions.Find(Yurien).Walks && s.Companions.Find(Yurien).Trust == 20, "Kampa yollayınca iş açılmadı ya da görmediğine kızdı");

            // Gerçek hırsızlık ekranı: önce uyarı, ikinci suçta ihanet.
            s = Start(4, Edda);
            s.PlaceAt(StoryCatalog.Greenford);
            foreach (int round in new[] { 1, 2 })
            {
                var plan = s.Justice.PlanPurse(round == 1 ? "ciftci" : "emine");
                Check(plan.Block == "", "Denetim suçu kapalı: " + plan.Block);
                form.ShowCrime(plan, form.ShowMap);
                ((JusticeScreen)form.CurrentScreen!).TestDice = new FixedDiceRoller(20);
                form.CurrentScreen!.ButtonsForQa[0].OnClick();
                Check(form.CurrentScreen is CompanionObjectionScreen, "Suçta itiraz açılmadı");
                shot("itiraz-gercek-suc-" + round);
                Press("YİNE DE YAP");
                // Harita bir hedefle açılırken araya sahne girerse hedef kaybolmaz.
                form.ShowMapAt(StoryCatalog.Redburg);
                Check(Screen<CompanionSceneScreen>().SceneForQa.Id == (round == 1 ? "edda-warn" : "edda-betray"), "Uyarı ya da ihanet sırası bozuk");
                Play(round == 1 ? "need" : "read", round == 1 ? "suc-uyari" : "suc-ihanet");
                Check(form.CurrentScreen is not MapScreen map || map.PlanForQa is not null, "Seçilen hedef sahneden sonra kayboldu");
                if (form.CurrentScreen is JusticeScreen) form.ShowMap();
            }
            Check(s.Companions.Find(Edda).State == CompanionState.Betrayed && s.Justice.Cases.All(c => c.Stage == CrimeStage.Named), "Edda ifade vermedi");
            Check(s.Companions.JoinBlock(Edda) is not null, "İhanet eden geri çağrılabildi");

            // Gerçek tehdit düğmesi: kışla nöbetçisi. Zar itirazdan önce atılmaz.
            s = Start(4, Yurien);
            s.PlaceAt(StoryCatalog.Redburg);
            var castle = new CastleLocation("quest-castle", "Kızılburç Kalesi");
            form.ShowGuardDialogue(castle, LocationService.Barracks);
            var guard = form.CurrentScreen!;
            guard.ButtonsForQa.Single(b => b.Text.StartsWith("TEHDİT", StringComparison.Ordinal)).OnClick();
            Check(form.CurrentScreen is CompanionObjectionScreen, "Tehditte itiraz açılmadı");
            Press("VAZGEÇ");
            Check(form.CurrentScreen == guard && guard.ButtonsForQa.Any(b => b.Text.StartsWith("TEHDİT", StringComparison.Ordinal)), "Vazgeçince tehdit harcandı");
            guard.ButtonsForQa.Single(b => b.Text.StartsWith("TEHDİT", StringComparison.Ordinal)).OnClick();
            Press("YİNE DE YAP");
            Check(form.CurrentScreen == guard && guard.ButtonsForQa.All(b => !b.Text.StartsWith("TEHDİT", StringComparison.Ordinal)) && s.Companions.Find(Yurien).Trust == 60 - Conscience.ThreatCost, "Tehdit işlemedi ya da bedeli yazandan farklı");

            // Hikâye seçiminde itiraz zardan önce gelir, beğeni sonuç yazısına eklenir.
            s = Start(4, Edda, Yurien);
            s.Story.SetFlag(StoryFlags.PurpleGateOpen);
            form.ShowStory(StoryCatalog.Find("corrupted-refugees")!);
            var story = Screen<StorySceneScreen>();
            story.ShowChoiceForQa();
            story.ChooseForQa(2);
            Check(form.CurrentScreen is CompanionObjectionScreen, "Hikâyede itiraz açılmadı");
            Press("VAZGEÇ");
            Check(form.CurrentScreen == story && story.StateForQa.Phase == StoryScenePhase.Choosing, "Vazgeçince seçim kayboldu");
            story.ChooseForQa(1);
            shot("begeni-multeci");
            Check(story.StateForQa.Text.Contains("Yurien:"), "Beğeni yazılmadı: " + story.StateForQa.Text);
        }

        private readonly Script _dice = new();
        private CombatScreen Fight(GameSession s, params string[] enemies)
        {
            _dice.Push();
            Check(form.StartLocalBattle(new LocalBattle("camp:99", enemies, "", 100, true, _ => { }), _dice), "Savaş açılmadı");
            return Screen<CombatScreen>();
        }

        // Savaşı düğmelerle oynar. İki yoldaş da kendi bildiğini yapıyorsa oyuncu yalnız kendi sırasında basar.
        private int PlayFight(CombatScreen fight, bool rescue = true)
        {
            int presses = 0;
            for (int guard = 0; guard < 400 && form.CurrentScreen == fight && !fight.VictoryForQa; guard++)
            {
                fight.RestForQa();
                if (fight.VictoryForQa || form.CurrentScreen != fight) break;
                if (fight.ReportForQa) { fight.HandleKey(Keys.Enter); presses++; continue; }
                Check(fight.CrowdForQa() is null, fight.CrowdForQa() ?? "");
                if (!fight.PlayerReadyForQa) { fight.HandleKey(Keys.Enter); presses++; continue; }
                fight.PickReachableForQa();
                fight.AttackForQa();
                presses += 2;
            }
            return presses;
        }

        internal void Battles()
        {
            // Bir ve iki yoldaş, bir, iki, üç ve dört düşman. Kimse üst üste durmaz.
            foreach (string[] with in new[] { new[] { Edda }, [Yurien], [Edda, Yurien] })
                foreach (string[] foes in new[] { new[] { "wolf" }, ["wolf", "bandit-scout"], ["wolf", "dire-boar", "bandit-scout"] })
                {
                    var s = Start(6, with);
                    var fight = Fight(s, foes);
                    fight.RestForQa();
                    Check(fight.PartyForQa.Party == with.Length + 1 && fight.CrowdForQa() is null, "Diziliş: " + fight.CrowdForQa());
                    shot($"savas-{with.Length}{with[0][0]}-{foes.Length}");
                }
            // Yolda dört kişilik grup: üç düşmanlık bölge iki yoldaşla.
            var road = Start(6, Edda, Yurien);
            var tile = road.Map.Tiles.Values.First(t => !t.IsLocked && !t.IsForcedCombat && t.IsDangerous && CombatScreen.OnRoad(form, t, 6).Length == 4);
            road.PlaceAt(tile.Coordinate);
            form.ShowCombat(tile, _dice);
            var four = Screen<CombatScreen>();
            four.RestForQa();
            Check(four.FoesForQa == 4 && four.CrowdForQa() is null, "Dört düşman: " + four.CrowdForQa());
            shot("savas-dort-dusman");
            foreach (var c in road.Companions.Party) c.Auto = true;
            road.Player.RestoreState(road.Player.MaxHealth, 50);
            PlayFight(four);
            if (four.VictoryForQa) shot("savas-dort-zafer");
            else Check(form.CurrentScreen is DeathScreen, "Dört kişilik savaş yarıda kaldı");
            Crowds();
            Duel();
            Orders();
            Falls();
            Rewards();
            Flight();
        }

        // Gerçek zarla, rastgele hamlelerle biten savaşlar. Takılan sıra, sızan savunma ve ayakta görünen ölü hatadır.
        // Aynı koşuda bir turun kaç basış sürdüğü de ölçülür.
        private void Crowds()
        {
            var lines = new List<string> { "yoldas,yonetim,dusman,savas,kazanma,tur,basis,tur_basina" };
            foreach (var (with, auto) in new[] { (Array.Empty<string>(), false), ([Edda], true), ([Edda], false), ([Edda, Yurien], true), ([Edda, Yurien], false) })
                foreach (string[] foes in new[] { new[] { "wolf" }, ["wolf", "dire-boar", "reed-stalker"] })
                {
                    int wins = 0, rounds = 0, presses = 0;
                    const int games = 6;
                    for (int seed = 1; seed <= games; seed++)
                    {
                        var random = new Random(seed * 101 + with.Length);
                        var s = Start(6, with);
                        s.Player.Inventory.Add(new Consumable("İyileştirme İksiri", 10, .5, 6));
                        foreach (var c in s.Companions.Party) c.Auto = auto;
                        Check(form.StartLocalBattle(new LocalBattle("camp:99", foes, "", 100, true, _ => { }), new DiceRoller(random)), "Savaş açılmadı");
                        var fight = Screen<CombatScreen>();
                        for (int guard = 0; form.CurrentScreen == fight && !fight.VictoryForQa; guard++)
                        {
                            Check(guard < 900, "Savaş bitmedi");
                            fight.RestForQa();
                            if (form.CurrentScreen != fight || fight.VictoryForQa) break;
                            if (fight.PlayerReadyForQa)
                            {
                                Check(fight.ActorForQa is { IsAlive: true, DefenseBonus: 0 } && fight.CrowdForQa() is null, "Tur temiz başlamadı: " + fight.CrowdForQa());
                                presses += fight.RandomMoveForQa(random);
                                continue;
                            }
                            Check(fight.ReportForQa || fight.DiceForQa, "Sıra takıldı");
                            fight.HandleKey(Keys.Enter);
                            presses++;
                        }
                        rounds += fight.TurnsForQa;
                        if (fight.VictoryForQa) { wins++; Check(s.Player.IsAlive && s.Companions.Party.All(c => c.Body.IsAlive), "Zaferde yerde kalan var"); }
                        else Check(form.CurrentScreen is DeathScreen, "Savaş ne zafer ne yenilgi");
                    }
                    lines.Add(FormattableString.Invariant($"{with.Length},{(with.Length == 0 ? "-" : auto ? "kendi bilir" : "sen yönet")},{foes.Length},{games},{wins},{rounds / (double)games:0.0},{presses / (double)games:0.0},{presses / (double)rounds:0.0}"));
                }
            // Kalabalık savaşta bir karenin süresi. İlk kareler resimleri hazırlar, ölçüme girmez.
            foreach (string[] with in new[] { Array.Empty<string>(), [Edda], [Edda, Yurien] })
            {
                var fight = Fight(Start(6, with), "wolf", "dire-boar", "reed-stalker");
                fight.RestForQa();
                using var canvas = new Bitmap(800, 800);
                var times = new List<double>();
                for (int i = 0; i < 40; i++)
                {
                    var clock = System.Diagnostics.Stopwatch.StartNew();
                    fight.DrawToBitmap(canvas, new(0, 0, 800, 800));
                    if (i >= 10) times.Add(clock.Elapsed.TotalMilliseconds);
                }
                lines.Add(FormattableString.Invariant($"kare,{with.Length} yoldas,3 dusman,ortanca {times.Order().ElementAt(times.Count / 2):0.0} ms,en uzun {times.Max():0.0} ms"));
            }
            File.WriteAllLines(Log, lines);
        }

        // Meydan okuma teke tektir.
        private void Duel()
        {
            var s = Start(5, Edda, Yurien);
            Check(form.StartLocalBattle(new LocalBattle("rival:greenford", ["highway-bandit"], "", 100, true, _ => { }), _dice), "Düello açılmadı");
            Check(Screen<CombatScreen>().PartyForQa.Party == 1, "Düelloya yoldaş karıştı");
        }

        // Sırası gelen kişiye kadar oynatır. Sonuç kartlarına oyuncu gibi basılır.
        private static void Until(CombatScreen fight, Func<bool> when, string what)
        {
            for (int i = 0; i < 400; i++)
            {
                fight.RestForQa();
                if (when()) return;
                fight.HandleKey(Keys.Enter);
            }
            throw new InvalidOperationException("Yoldaş savaşı: " + what);
        }
        // Araya giren öteki yoldaşın ya da oyuncunun sırası siperle geçirilir.
        private static void Turn(CombatScreen fight, string name) => Until(fight, () =>
        {
            if (!fight.PlayerReadyForQa) return false;
            if (fight.ActorForQa.Name == name) return true;
            fight.DefendForQa();
            return false;
        }, name + " sırası gelmedi");

        // Oyuncu yoldaşın hedefini ve hamlesini kendisi seçer. Panelde yazan hedef gerçekten vurulan kişidir.
        private void Orders()
        {
            var s = Start(6, Edda, Yurien);
            s.Player.Inventory.Add(new Consumable("Yol Azığı", 4, .4, 3));
            var fight = Fight(s, "wolf", "dire-boar", "reed-stalker");
            var (edda, yurien) = (s.Companions.Find(Edda).Body, s.Companions.Find(Yurien).Body);
            Turn(fight, "Yurien");
            // Arka saftaki hedefe arbalet yetişir. Edda’nın çekici ön safı aşamaz.
            fight.SelectForQa(2);
            fight.AttackPageForQa("sira-yurien-saldiri", shot, false);
            Turn(fight, "Yurien");
            _dice.Push(17, 5);
            fight.AttackForQa();
            fight.ImpactForQa();
            shot("sira-yurien-atis");
            Until(fight, () => fight.ActorForQa.Name != "Yurien" || fight.PlayerReadyForQa && fight.ActorForQa.Name != "Yurien", "Yurien’den sonra sıra ilerlemedi");

            Turn(fight, "Edda");
            fight.SelectForQa(2);
            fight.AttackPageForQa("sira-edda-erisemez", shot, false);
            int stood = fight.TurnForQa;
            fight.AttackForQa();
            Check(fight.PlayerReadyForQa || fight.TurnForQa == stood && !fight.ReportForQa, "Çekiç ön safı aşıp arka safa ulaştı");
            fight.CloseForQa();
            fight.TechniquePageForQa("sira-edda-teknik", shot, 0);
            fight.SelectForQa(0);
            _dice.Push(18, 7);
            fight.AttackForQa();
            fight.ImpactForQa();
            shot("sira-edda-vurus");
            Turn(fight, "Edda");
            fight.SelectForQa(0);
            // Siper alan Edda yakın saldırıyı üstüne çeker.
            fight.DefendForQa();
            Until(fight, () => fight.ReportForQa || fight.PlayerReadyForQa, "Siper kartı");
            shot("sira-edda-siper");
            Check(fight.AimForQa(0) == "Edda" && fight.AimForQa(1) == "Edda", "Siper alan Edda hedef olmadı: " + fight.AimForQa(0));
            // Düşmanın hedefi ile vurulan aynı kişi.
            int checkedAims = 0;
            for (int i = 0; i < 200 && checkedAims < 3; i++)
            {
                fight.RestForQa();
                if (fight.PlayerReadyForQa) { fight.PickReachableForQa(); fight.AttackForQa(); continue; }
                string[] title = fight.ReportTextForQa.Split(" · ")[0].Split(" → ");
                if (title.Length == 2 && fight.FoeSlotForQa(title[0]) is >= 0 and var slot)
                {
                    Check(fight.LastAimForQa == title[1], $"{title[0]} paneldekine değil {title[1]} kişisine vurdu");
                    checkedAims++;
                    if (checkedAims == 1) shot("sira-dusman-vurusu");
                }
                fight.HandleKey(Keys.Enter);
            }
            Check(checkedAims == 3, "Üç düşman vuruşu görülmedi");

            // İksir ve şifa başkasına verilir.
            Turn(fight, "Gezgin");
            yurien.ReceiveDamage(8);
            int hp = yurien.Health, count = s.Player.Inventory.Items.OfType<Consumable>().Count();
            fight.OpenBagForQa();
            fight.AidForQa(fight.SideForQa("Yurien"));
            shot("sira-iksir-kime");
            fight.UseBagForQa();
            Until(fight, () => fight.ReportForQa, "İksir kartı");
            Check(yurien.Health > hp && s.Player.Inventory.Items.OfType<Consumable>().Count() == count - 1, "İksir yoldaşa geçmedi");
            shot("sira-iksir-verildi");
            Turn(fight, "Yurien");
            s.Player.ReceiveDamage(Math.Max(0, s.Player.Health - 6));
            int low = s.Player.Health; // Düşmanlar onu yere indirmiş de olabilir. Şifa zarı gerçektir.
            fight.OpenPowerForQa();
            fight.AidForQa(0);
            shot("sira-sifa-kime");
            int points = yurien.PowerPoints;
            fight.UsePowerForQa();
            Until(fight, () => fight.ReportForQa, "Şifa kartı");
            Check(s.Player.Health > low && s.Player.IsAlive && yurien.PowerPoints == points - 1, $"Şifa oyuncuya geçmedi: can {s.Player.Health}, güç {points} → {yurien.PowerPoints}, kart “{fight.ReportTextForQa}”");
            shot("sira-sifa-verildi");
            // Kendi bildiğini yapan yoldaş sıra gelince beklemez, sonucu yine oyuncunun basışını bekler.
            Turn(fight, "Gezgin");
            fight.ToggleAutoForQa(1);
            fight.ToggleAutoForQa(2);
            shot("sira-kendi-bilir");
            Check(s.Companions.Party.All(c => c.Auto), "Kendi bilir ayarı saklanmadı");
        }

        // Düşen kalkar, derin yarayla düşen ölür. Oyuncu düşünce savaş sürer, Yurien onu kaldırabilir.
        private void Falls()
        {
            var s = Start(5, Edda);
            var edda = s.Companions.Find(Edda);
            var fight = Fight(s, "wolf");
            Turn(fight, "Gezgin");
            edda.Body.RestoreState(1, 0);
            Until(fight, () => !edda.Body.IsAlive || KeepBusy(fight), "Edda düşmedi", 260);
            Until(fight, () => fight.ReportTextForQa.StartsWith("Edda · YERE DÜŞTÜ", StringComparison.Ordinal) || fight.VictoryForQa, "Düşme kartı");
            shot("dusus-edda-kart");
            fight.HandleKey(Keys.Enter);
            PlayFight(fight);
            Check(fight.VictoryForQa && edda.Walks && edda.Body.Health >= 1 && edda.AtRisk, "Düşen Edda derin yarayla kalkmadı");
            shot("dusus-edda-zafer");

            // Aynı yarayla yeni savaş: önce soru. Geride durursa savaşta yoktur.
            fight = Fight(s, "wolf");
            Check(fight.RiskForQa, "Risk sorulmadı");
            shot("risk-soru");
            fight.AnswerRiskForQa(sits: true);
            Turn(fight, "Gezgin");
            shot("risk-geride");
            PlayFight(fight);
            Check(edda.Walks && edda.Body.IsAlive, "Geride duran etkilendi");

            s.Player.RestoreState(s.Player.MaxHealth, 50);
            fight = Fight(s, "wolf");
            fight.AnswerRiskForQa(sits: false);
            edda.Body.RestoreState(1, 0);
            Until(fight, () => edda.State == CompanionState.Dead || KeepBusy(fight), "Yaralı Edda ölmedi", 260);
            Until(fight, () => fight.ReportTextForQa.Contains("ÖLDÜ", StringComparison.Ordinal), "Ölüm kartı");
            shot("risk-olum");
            fight.HandleKey(Keys.Enter);
            PlayFight(fight);
            shot("risk-olum-zafer");
            form.ShowMap();
            Check(Screen<CompanionSceneScreen>().SceneForQa.Id == "edda-grave", "Mezar sahnesi açılmadı");
            Play("roll", "risk-mezar");
            Check(form.CurrentScreen is MapScreen && !s.Companions.Join(Edda) && s.Companions.Fellowship.Count == 0, "Ölen geri çağrıldı");
            var saved = GameSession.FromSaveData(s.ToSaveData());
            Check(saved.Companions.Find(Edda).State == CompanionState.Dead && saved.Companions.NextWaiting() is null, "Ölüm kayda geçmedi");

            // Oyuncu düşer, Yurien ayakta. Şifa yerdekini kaldırır.
            s = Start(5, Yurien);
            var yurien = s.Companions.Find(Yurien);
            fight = Fight(s, "wolf");
            Turn(fight, "Yurien");
            s.Player.RestoreState(1, 50);
            fight.DefendForQa();
            Until(fight, () => !s.Player.IsAlive || KeepBusy(fight), "Oyuncu düşmedi", 260);
            Until(fight, () => fight.PlayerReadyForQa && fight.ActorForQa.Name == "Yurien", "Yurien’e sıra gelmedi");
            shot("dusus-oyuncu");
            fight.OpenPowerForQa();
            fight.AidForQa(0);
            shot("dusus-oyuncu-sifa");
            fight.UsePowerForQa();
            Until(fight, () => fight.ReportForQa, "Kaldırma kartı");
            Check(s.Player.IsAlive, "Şifa yerdekini kaldırmadı");
            shot("dusus-oyuncu-kalkti");
            s.Player.RestoreState(s.Player.MaxHealth, 50);
            PlayFight(fight);
            // Oyuncu yerde, Yurien kendi bildiğini yapıyor: yönetim sonuç kartından geri alınır.
            s = Start(5, Yurien);
            yurien = s.Companions.Find(Yurien);
            fight = Fight(s, "wolf", "dire-boar");
            yurien.Auto = true;
            while (yurien.Body.TrySpendPowerPoint()) { }
            Turn(fight, "Gezgin");
            Check(!fight.TakeOverForQa(1), "Oyuncu ayaktayken kartta yönetim düğmesi");
            s.Player.RestoreState(1, 0);
            fight.DefendForQa();
            Until(fight, () => !s.Player.IsAlive && fight.ReportForQa || KeepBusy(fight), "Oyuncu düşmedi", 260);
            shot("dusus-oyuncu-yonetim");
            Check(fight.TakeOverForQa(1) && !yurien.Auto && fight.ReportForQa, "Yönetim geri alınamadı");
            Until(fight, () => fight.PlayerReadyForQa && fight.ActorForQa.Name == "Yurien", "Yönetim alınınca sıra beklemedi");
            s.Player.RestoreState(s.Player.MaxHealth, 50);
            PlayFight(fight);
            Check(fight.VictoryForQa, "Savaş bitmedi");
        }
        // Oyuncunun sırasını boş geçirir ki düşman vursun.
        private static bool KeepBusy(CombatScreen fight) { if (fight.PlayerReadyForQa) fight.DefendForQa(); return false; }
        private void Until(CombatScreen fight, Func<bool> when, string what, int steps)
        {
            // Düşman yüksek atar, oyuncu tarafı yalnız savunur.
            for (int i = 0; i < steps; i++)
            {
                _dice.Push(19, 6);
                fight.RestForQa();
                if (when()) { _dice.Push(); return; }
                if (fight.ReportForQa) fight.HandleKey(Keys.Enter);
            }
            throw new InvalidOperationException("Yoldaş savaşı: " + what);
        }

        // Aynı savaş yalnız, tek ve iki yoldaşla: altın ve deneyim aynı, bir kez.
        private void Rewards()
        {
            (int Gold, int Xp)? first = null;
            foreach (string[] with in new[] { Array.Empty<string>(), [Edda], [Edda, Yurien] })
            {
                var s = Start(6, with);
                s.Player.RestoreProgression(9, 0, -1);
                s.Player.RestoreState(s.Player.MaxHealth, 0);
                foreach (var c in s.Companions.Party) c.Auto = true;
                var fight = Fight(s, "wolf", "dire-boar");
                PlayFight(fight);
                Check(fight.VictoryForQa, "Ödül savaşı kazanılmadı");
                var got = (s.Player.Gold, s.Player.Experience);
                first ??= got;
                Check(got == first, $"{with.Length} yoldaşla ödül değişti: {got} / {first}");
                fight.HandleKey(Keys.Enter);
                Check((s.Player.Gold, s.Player.Experience) == got, "Ödül iki kez işlendi");
            }
        }

        // Kaçış grupça olur. Yerdeki geride kalmaz.
        private void Flight()
        {
            var s = Start(6, Edda, Yurien);
            var fight = Fight(s, "wolf", "dire-boar");
            Turn(fight, "Yurien");
            fight.FleeForQa();
            Until(fight, () => form.CurrentScreen != fight, "Kaçış bitmedi");
            Check(form.CurrentScreen is not CombatScreen && s.Companions.Together && s.Companions.Party.All(c => c.Body.IsAlive), "Kaçışta yoldaş kayboldu");
        }

        // Marcus’un defteri iki yoldaşla: farklı görüşler, bir kez. Yeniden izleme ne sahne ne güven getirir.
        internal void VossHouse()
        {
            foreach (string[] with in new[] { new[] { Edda, Yurien }, [Edda], [Yurien], [] })
            {
                var s = Start(6, with);
                foreach (var q in s.Story.Quests.Values.OfType<WaystoneQuest>().Take(1)) { q.Start(); q.Complete(); }
                foreach (int n in new[] { 1, 2, 3, 4, 5 }) s.Story.SetFlag("echo:heard:" + n);
                s.PlaceAt(RoomAtlas.Sites.Single(x => x.Rooms.Any(r => r.Id == "01-04")).Hex);
                form.ShowMap();
                form.ShowRooms("01-04");
                var room = Screen<InvestigationScreen>();
                if (with.Length == 2) shot("voss-ev");
                foreach (string point in new[] { "Pencere", "Çekmece" }) room.HandleKey(Keys.D1 + Array.FindIndex(RoomAtlas.Get("01-04").Points, p => p.Name == point));
                Press("DEFTER");
                var book = Screen<EvidenceScreen>();
                book.PickForQa("iki-mezar");
                book.PickForQa("cift-dipli-cekmece");
                book.SettleForQa();
                Check(CompanionScenes.AfterEcho(s, 6) is not null == with.Length > 0, "Defter sahnesi beklenmedik");
                Press("YANKIYI DİNLE");
                Press("GEÇ");
                form.CurrentScreen!.HandleKey(Keys.Enter);
                if (with.Length == 0) { Check(form.CurrentScreen is EvidenceScreen, "Yalnız oyuncu deftere dönmedi"); continue; }
                Check(Screen<CompanionSceneScreen>().SceneForQa.Id == (with.Length == 2 ? "notebook-both" : "notebook-" + with[0]), "Yanlış defter sahnesi");
                Play("tell", with.Length == 2 ? "voss-ikisi" : null);
                Check(form.CurrentScreen is EvidenceScreen && s.Companions.Note("notebook") == "tell", "Defterden sonra dönülmedi");
                var trust = s.Companions.All.Select(c => c.Trust).ToArray();
                int flags = s.Story.Flags.Count;
                Screen<EvidenceScreen>().OpenForQa(EvidenceTab.Echoes);
                Screen<EvidenceScreen>().OpenForQa(EvidenceTab.Echoes, Screen<EvidenceScreen>().PagesForQa - 1);
                form.CurrentScreen!.ButtonsForQa.Last(b => b.Text == "YENİDEN İZLE").OnClick();
                Press("GEÇ");
                form.CurrentScreen!.HandleKey(Keys.Enter);
                Check(form.CurrentScreen is EvidenceScreen && s.Story.Flags.Count == flags && s.Companions.All.Select(c => c.Trust).SequenceEqual(trust), "Yeniden izlemek anı ya da güven ekledi");
            }
        }

        // Kule: ilk darbe oyuncuya iner, yoldaşlar ne ölür ne çoğalır, ikinci savaşta yine ikidirler.
        internal void Tower()
        {
            var s = Start(6, Edda, Yurien);
            s.Story.SetFlag(StoryFlags.PurpleGateOpen);
            s.ApplyUnlock("unlock:purple-gate");
            s.Story.Quest(StoryCatalog.BishopQuest).Start();
            s.Story.Quest(StoryCatalog.BishopQuest).Complete();
            foreach (var q in s.Story.Quests.Values.OfType<WaystoneQuest>()) { q.Start(); q.Complete(); }
            foreach (string id in new[] { "tower-gate-rest", "tower-archive", "tower-prison", "fate-lens-chamber" }) StoryDirector.Finish(s, StoryCatalog.Find(id)!);
            s.Story.Quest(StoryCatalog.FateLensQuest).Start();
            s.Story.Quest(StoryCatalog.FateLensQuest).Complete();
            s.PlaceAt(HexMap.EyeTower);
            s.Companions.Find(Edda).Body.Injuries.Hurt(BodyPart.Ribs, true, "Göz Piskoposu");
            foreach (var c in s.Companions.Party) c.Auto = true;
            form.ShowStory(StoryCatalog.Find("vaelor-first-fight")!);
            var first = Screen<CombatScreen>();
            Check(!first.RiskForQa, "Hikâye savaşında ölüm riski soruldu");
            Until(first, () => first.PlayerReadyForQa, "İlk Vaelor savaşı başlamadı");
            Check(first.ActorForQa == s.Player && first.PartyForQa.Order.SequenceEqual([-1, -2, -3, 0]), "İlk eylem oyuncunun değil");
            shot("kule-ilk-savas");
            first.AttackForQa();
            int before = s.Companions.Party.Sum(c => c.Body.Health);
            Until(first, () => first.FateForQa, "Kaderin Hükmü gelmedi");
            shot("kule-hukum");
            Check(s.Player.Health == 0 && s.Companions.Party.Sum(c => c.Body.Health) == before && s.Story.ScriptedDefeatPlayed, "Hüküm oyuncudan başkasına indi");
            first.HandleKey(Keys.Enter);
            // Düşüş ve diriltme sahneleri olduğu gibi oynar.
            for (int i = 0; i < 80 && form.CurrentScreen is StorySceneScreen; i++) form.CurrentScreen.HandleKey(Keys.Enter);
            Check(s.Player.IsAlive && s.Story.FatebreakerGranted, "Süvari diriltmedi");
            Check(Screen<CompanionSceneScreen>().SceneForQa.Id == "companion-after-fall", "Yoldaşlar düşüşten sonra gelmedi");
            Play("rider", "kule-merdiven");
            Check(form.CurrentScreen is MapScreen && s.Companions.Party.Count == 2 && s.Companions.Party.All(c => c.Body.Health == c.Body.MaxHealth && !c.AtRisk), "Yoldaşlar toparlanmadı ya da çoğaldı");
            s.Story.SetFlag("fate-strike:blocked");
            s.Story.MarkCompleted("vaelor-second-form");
            s.PlaceAt(HexMap.EyeTower);
            form.ShowStory(StoryCatalog.Find("vaelor-final-fight")!);
            var second = Screen<CombatScreen>();
            Until(second, () => second.PlayerReadyForQa, "İkinci savaş başlamadı");
            Check(second.PartyForQa.Party == 3 && second.PartyForQa.Order.Distinct().Count() == 4, "İkinci savaşta kişi sayısı bozuk");
            shot("kule-ikinci-savas");
            s.Companions.Find(Yurien).Body.RestoreState(1, 0);
            PlayFight(second);
            // Zar gerçektir, son savaş kaybedilebilir. Yenilen grup aynı savaşa toparlanmış girer.
            for (int lost = 0; form.CurrentScreen is DeathScreen && lost < 8; lost++)
            {
                form.ShowStory(StoryCatalog.Find("vaelor-final-fight")!);
                second = Screen<CombatScreen>();
                Check(s.Player.Health == s.Player.MaxHealth && s.Companions.Party.Count == 2 && s.Companions.Party.All(c => c.Body.Health == c.Body.MaxHealth), "Yenilen grup toparlanmadan savaşa girdi");
                PlayFight(second);
            }
            Check(second.VictoryForQa && s.Story.VaelorState == VaelorState.Defeated, "İkinci Vaelor yenilmedi");
            Check(s.Companions.Party.Count == 2 && s.Companions.Party.All(c => c.Body.IsAlive), "Hikâye savaşında yoldaş öldü");
            shot("kule-ikinci-zafer");
        }

        // Dört final, üç grup hâli. Ölen ve ayrılan kişi yanındaymış gibi anlatılmaz.
        internal void Endings()
        {
            foreach (string ending in new[] { EndingRules.Restore, EndingRules.Share, EndingRules.Destroy, EndingRules.Watcher })
                foreach (string state in new[] { "birlikte", "eksik", "yalniz", "inanc" })
                {
                    var s = Start(8, state is "yalniz" or "inanc" ? [] : [Edda, Yurien]);
                    foreach (var (stone, mode) in new[] { ("root", "cleanse"), ("sky", "protect"), ("sun", "share") }) s.Story.SetFlag(StoryFlags.WaystoneMode(stone), mode);
                    foreach (string region in EndingRules.TrustRegions) s.Story.AddTrust(region, 2);
                    s.Story.VaelorState = VaelorState.Defeated;
                    string[] open = [.. EndingRules.Available(s.Story)];
                    // Söz veren oyuncunun son paragrafı yoldaşların altında, yoldaşı yoksa tek başına görünür.
                    if (state is "birlikte" or "inanc")
                    {
                        s.Story.SetFlag("dragon:kharzeth:free");
                        Check(Faith.Swear(s, "tharok", Faith.Stories(s, "tharok").First(x => x.For("tharok")!.Good).Id), "Söz verilemedi");
                    }
                    if (state == "birlikte")
                    {
                        s.Companions.Mark("roll:end", CompanionQuests.Order);
                        s.Companions.Mark("bottle:end", CompanionQuests.School);
                        s.Companions.Mark("notebook", "tell");
                        s.Companions.Mark("edda:knows");
                        s.Companions.Mark("hand");
                        s.Companions.Mark("near", ending is EndingRules.Restore or EndingRules.Destroy ? Edda : Yurien);
                    }
                    if (state == "eksik")
                    {
                        s.Companions.Die(s.Companions.Find(Edda), "Göz Piskoposu");
                        s.Companions.Part(s.Companions.Find(Yurien));
                    }
                    Check(EndingRules.Available(s.Story).SequenceEqual(open) && open.Length == 4, "Yoldaşlar final koşulunu değiştirdi");
                    form.ShowStory(StoryCatalog.Endings.Single(x => x.EndingId == ending));
                    var screen = Screen<EndingScreen>();
                    screen.ChooseFateForQa(VaelorState.Persuaded);
                    screen.ChooseEndingForQa(ending);
                    Check(screen.ButtonsForQa.Any(b => b.Text == "YOLDAŞLARIN SONU") == (state is "birlikte" or "eksik"), "Yoldaş sayfası düğmesi yanlış");
                    Check(screen.ButtonsForQa.Any(b => b.Text == "SENİN SONUN") == (state == "inanc"), "İnanç sayfası düğmesi yanlış");
                    if (state == "yalniz") continue;
                    screen.HandleKey(Keys.Enter);
                    shot($"son-{ending}-{state}");
                }
        }

    }
}

internal static class CompanionCheckHelp
{
    // Denetim bütün seçenekleri görsün diye güven yeterli başlatılır.
    internal static void Trust60(this Companion c)
    {
        while (c.Trust < 60) c.SetTrustForQa(60);
    }
}
