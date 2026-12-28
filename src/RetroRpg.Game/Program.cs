using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length == 2 && args[0] == "--fighter-qa")
        {
            FighterChecks.Run(args[1]);
            CombatAudio.SuppressPlayback = true;
            using var form = new MainGameForm(Path.Combine(args[1], "qa-saves"), true) { Opacity = 0, ShowInTaskbar = false };
            form.Show();
            var hero = new PlayerCharacter("Gezgin", Gender.Male, RaceCatalog.Find("human"), ClassCatalog.FindSubclass("champion"),
                BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
            hero.AddExperience(10000);
            var blade = new Weapon("greatsword","Büyük Kılıç",0,4,12);
            hero.Equipment.Equip(blade, blade.Slot);
            hero.Equipment.Equip(new FatebreakerArmor(),EquipmentSlot.StoryLayer);
            var session = new GameSession(hero) { PortraitIndex = 7 };
            form.UseSessionForQa(session);
            session.PlaceAt(HexMap.EyeTower);
            form.ShowStory(StoryCatalog.Find("vaelor-final-fight")!);
            Capture(form,args[1],"vaelor-07");
            hero.Equipment.Unequip(EquipmentSlot.MainHand);
            foreach (var family in WeaponFamilyCatalog.All)
                hero.Mastery.Add(family, WeaponMastery.Highest);
            ((CombatScreen)form.CurrentScreen!).CaptureWeaponMotion(name => Capture(form,args[1],"usta-"+name));
            if (form.Images.Missing.Count > 0) throw new InvalidDataException(string.Join(", ",form.Images.Missing));
            return;
        }
        // Ekran denetimleri aynı sakin havada koşar. --weather kendi havasını kurar.
        WorldWeather.Still = args.Length == 2;
        if (args.Length == 2 && args[0] == "--creation-qa")
        {
            string folder = args[1];
            Directory.CreateDirectory(folder);
            using var form = new MainGameForm(Path.Combine(folder, "qa-saves"), true) { Opacity = 0, ShowInTaskbar = false };
            form.Show();
            CombatAudio.SetVolume(75);
            foreach (var sound in new[] { CombatSound.Select, CombatSound.PageForward, CombatSound.PageBack })
                File.WriteAllBytes(Path.Combine(folder, sound + ".wav"), CombatAudio.CreateWave(sound));
            form.ShowCharacterCreation();
            var controls = (CharacterCreationScreen)form.CurrentScreen!;
            controls.HandleKey(Keys.Right);
            controls.FinishPressForQa();
            controls.HandleKey(Keys.Enter);
            controls.FinishPressForQa();
            Capture(form, folder, "start");
            void Press(int index, int x, int y, MouseButtons mouse = MouseButtons.Left) =>
                controls.CheckPressForQa(x, y, mouse, frame => Capture(form, folder, $"press-{index}-{frame:00}"));
            Press(1, 567, 316, MouseButtons.Right); // Paladin
            Press(2, 620, 542); // İntikam Paladini
            Press(3, 507, 715); // Geçmiş
            Press(4, 622, 210); // Şehir Kökeni
            Press(5, 277, 718); // Sınıfa geri dön
            foreach (string mode in new[] { "pixel", "reading" })
            {
                UiTheme.ReadingMode = mode == "reading";
                form.ShowCharacterCreation();
                var creation = (CharacterCreationScreen)form.CurrentScreen!;
                creation.CheckSelections(name => Capture(form, folder, mode + "-" + name));
            }
            File.WriteAllLines(Path.Combine(folder, "text-overflow.log"), UiTheme.OverflowReports);
            File.WriteAllLines(Path.Combine(folder, "missing.log"), form.Images.Missing);
            return;
        }
        if (args.Length == 2 && args[0] == "--dice-qa")
        {
            Directory.CreateDirectory(args[1]);
            using var image = new Bitmap(240, 240);
            using var g = Graphics.FromImage(image);
            foreach (int sides in new[] {2,4,6,8,10,12,14,16,20})
            for (int face=1; face<=sides; face++)
            for (int tick=RollingDamageDie.Duration; tick>=0; tick--)
            {
                g.Clear(Color.FromArgb(30,23,34));
                int visible = RollingDamageDie.Draw(g,new(16,16,208,208),sides,face,tick);
                if (tick <= 4 && visible != face) throw new InvalidOperationException($"d{sides}: {face} yerine {visible}.");
            }
            for (int face = 1; face <= 20; face++)
            for (int ticks = 24; ticks >= 0; ticks--)
            {
                g.Clear(Color.FromArgb(30, 23, 34));
                int visible = RollingD20.Draw(g, new(16, 16, 208, 208), face, ticks);
                if (RollingD20.Landed(ticks) && visible != face)
                    throw new InvalidOperationException($"d20: {face} beklendi, görünen yüz {visible}.");
                if (face == 17 || ticks == 0)
                    image.Save(Path.Combine(args[1], $"d20-{face:00}-{24 - ticks:00}.png"), System.Drawing.Imaging.ImageFormat.Png);
            }
            return;
        }
        if (args.Length == 2 && args[0] is "--combat-motion" or "--formation" or "--wounds" or "--dodge" or "--battle-art" or "--support-actions" or "--flour-cart" or "--slate-mines" or "--ash-highlands" or "--glacier" or "--frostpine" or "--lantern" or "--birch" or "--bell" or "--law" or "--camp" or "--guilds" or "--injuries" or "--mastery" or "--weather" or "--weather-battle" or "--perf" or "--perf-battle" or "--perf-parts" or "--perf-frames" or "--ambush" or "--sounds" or "--roots" or "--roads" or "--inn-qa" or "--rooms-qa" or "--towns-qa" or "--village-life-qa" or "--greenford-day" or "--regional-days" or "--yelhisar" or "--street-qa" or "--forge-qa" or "--disputes-qa" or "--ledger-qa" or "--fear-respect-qa" or "--wait-qa" or "--talk-qa" or "--soak" or "--saves" or "--echoes" or "--faith" or "--companions" or "--quest-notices" or "--quest-scenes" or "--quest-local" or "--quest-lines")
        {
            Directory.CreateDirectory(args[1]);
            using var form = new MainGameForm(Path.Combine(args[1], "qa-saves"), true) { Opacity = 0, ShowInTaskbar = false };
            form.Show();
            form.Disposed += (_, _) =>
            {
                File.WriteAllLines(Path.Combine(args[1], "text-overflow.log"), UiTheme.OverflowReports);
                File.WriteAllLines(Path.Combine(args[1], "missing.log"), form.Images.Missing);
            };
            // Denetimdeki hata pencere açıp beklemez. Dosyaya yazılır ve koşu başarısız sayılır.
            if (args[0] is not ("--roots" or "--law" or "--camp" or "--guilds" or "--injuries" or "--mastery" or "--weather" or "--weather-battle" or "--perf" or "--perf-battle" or "--perf-parts" or "--perf-frames" or "--ambush" or "--sounds" or "--soak" or "--saves" or "--echoes" or "--faith" or "--companions"))
                Application.ThreadException += (_, e) =>
                {
                    File.WriteAllText(Path.Combine(args[1], "failure.log"), UiTheme.ScreenName + "\n" + e.Exception);
                    Environment.Exit(1);
                };
            if (args[0] == "--support-actions")
            {
                CombatAudio.SuppressPlayback = true;
                foreach (string subclass in new[] {"champion","life-cleric","totem-warrior","evocation","hunter"})
                {
                    var tester = new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("elf"), ClassCatalog.FindSubclass(subclass),
                        BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
                    var fight = new GameSession(tester);
                    form.UseSessionForQa(fight);
                    var tile = fight.Map.Tiles.Values.First(x => x.IsDangerous && x.Coordinate.DistanceTo(default) <= 2);
                    form.ShowCombat(tile,new FixedDiceRoller(20,1,1,1,1,1));
                    ((CombatScreen)form.CurrentScreen!).CheckSupportActions(subclass,name => Capture(form,args[1],name));
                }
                return;
            }
            if (args[0] == "--soak")
            {
                SoakChecks.Run(form,args[1]);
                return;
            }
            var player = new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("elf"), ClassCatalog.FindSubclass("champion"),
                BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
            var session = new GameSession(player);
            form.UseSessionForQa(session);
            if (args[0] is "--rooms-qa" or "--towns-qa" or "--village-life-qa" or "--greenford-day" or "--regional-days" or "--yelhisar" or "--street-qa" or "--forge-qa" or "--disputes-qa" or "--ledger-qa" or "--fear-respect-qa" or "--wait-qa" or "--talk-qa")
            {
                try
                {
                    CombatAudio.SuppressPlayback=true;
                    if(args[0]=="--wait-qa") WaitChecks.Run(form,session,n=>Capture(form,args[1],n));
                    else if(args[0]=="--talk-qa") WaitChecks.Talk(form,session,n=>Capture(form,args[1],n));
                    else if(args[0]=="--fear-respect-qa") FearRespectChecks.Run(form,session,n=>Capture(form,args[1],n));
                    else if(args[0]=="--ledger-qa") SettlementChecks.Ledger(form,session,n=>Capture(form,args[1],n));
                    else if(args[0]=="--disputes-qa") SettlementChecks.Disputes(form,session,n=>Capture(form,args[1],n));
                    else if(args[0]=="--forge-qa") SettlementChecks.Forge(form,session,n=>Capture(form,args[1],n),args[1]);
                    else if(args[0]=="--street-qa") SettlementChecks.Street(form,session,n=>Capture(form,args[1],n),args[1]);
                    else if(args[0]=="--yelhisar") SettlementChecks.Pair(form,session,n=>Capture(form,args[1],n),args[1]);
                    else if (args[0]=="--towns-qa") SettlementChecks.Run(form,session,n=>Capture(form,args[1],n),args[1]);
                    else if(args[0]=="--village-life-qa") CheckVillageLife(form,session,args[1]);
                    else if(args[0]=="--regional-days") SettlementChecks.Days(form,session,n=>Capture(form,args[1],n),args[1]);
                    else if(args[0]=="--greenford-day") CheckGreenfordDay(form,session,args[1]);
                    else CheckRooms(form,session,args[1]);
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(args[1],"failure.log"),ex.ToString());
                    Environment.ExitCode = 1;
                }
                return;
            }
            if (args[0] == "--inn-qa")
            {
                CheckInn(form,session,args[1]);
                return;
            }
            if (args[0].StartsWith("--quest-"))
            {
                QuestTextChecks.Run(form,name => Capture(form,args[1],name),args[1],args[0]);
                return;
            }
            if (args[0] == "--bell")
            {
                form.ShowInn(new VillageLocation("greenford","Yeşilgeçit"));
                Capture(form,args[1],"bell-inn");
                session.Story.Quest(BellQuest.Key).Start();
                form.ShowJournal();
                Capture(form,args[1],"bell-journal");
                foreach (var story in BellQuest.Events())
                {
                    form.ShowStory(story);
                    if (form.CurrentScreen is StoryReelScreen film)
                        film.CheckForQa(part => Capture(form,args[1],story.Id+"-"+part));
                    Capture(form,args[1],story.Id);
                }
                form.ShowStory(StoryCatalog.Find("bell-chair")!);
                ((StoryReelScreen)form.CurrentScreen!).CheckClockForQa();
                form.ShowStory(StoryCatalog.Find("bell-mill")!);
                ((StoryReelScreen)form.CurrentScreen!).CheckClockForQa();
                form.ShowStory(StoryCatalog.Find("bell-mill")!);
                form.CurrentScreen!.HandleKey(Keys.Escape);
                if (form.CurrentScreen is not StorySceneScreen || session.Story.HasCompleted("bell-mill"))
                    throw new InvalidOperationException("Atlama seçim yaptı.");
                return;
            }
            if (args[0] is "--roots" or "--law" or "--camp" or "--guilds" or "--injuries" or "--mastery" or "--weather" or "--weather-battle" or "--perf" or "--perf-battle" or "--perf-parts" or "--perf-frames" or "--ambush" or "--sounds" or "--saves" or "--echoes" or "--faith" or "--companions")
            {
                // Çizim hatası pencere açıp denetimi bekletmesin, koşuyu başarısız saysın.
                var errors = new List<string>();
                Application.ThreadException += (_, e) => errors.Add(UiTheme.ScreenName + "\n" + e.Exception);
                try
                {
                    CombatAudio.SuppressPlayback = true;
                    GameSession Fresh() => new(new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("elf"), ClassCatalog.FindSubclass("champion"),
                        BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats()));
                    if (args[0] == "--law") JusticeChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--guilds") GuildChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--injuries") InjuryChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--mastery") MasteryChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--ambush") AmbushChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--saves") SaveChecks.Run(form,name => Capture(form,args[1],name));
                    else if (args[0] == "--echoes") EchoChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--faith") FaithChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else if (args[0] == "--companions") CompanionChecks.Run(form,Fresh,name => Capture(form,args[1],name),args[1]);
                    else if (args[0] == "--sounds") SoundChecks.Run(form,Fresh,args[1]);
                    else if (args[0].StartsWith("--perf")) PerfChecks.Run(form,Fresh,args[1],args[0]);
                    else if (args[0] is "--weather" or "--weather-battle") WeatherChecks.Run(form,Fresh,name => Capture(form,args[1],name),args[0] == "--weather-battle");
                    else if (args[0] == "--camp") CampChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    else RootsChecks.Run(form,Fresh,name => Capture(form,args[1],name));
                    if (errors.Count > 0) throw new InvalidOperationException(string.Join("\n\n", errors));
                }
                catch (Exception ex)
                {
                    File.WriteAllText(Path.Combine(args[1],"failure.log"),ex.ToString());
                    Environment.ExitCode = 1;
                }
                return;
            }
            if (args[0] == "--roads")
            {
                form.ShowMap();
                var map = (MapScreen)form.CurrentScreen!;
                map.CheckTravelForQa(name => Capture(form,args[1],name));
                return;
            }
            if (args[0] == "--birch")
            {
                CaptureBirch(form,session,args[1]);
                return;
            }
            if (args[0] == "--lantern")
            {
                CaptureLantern(form,session,args[1]);
                return;
            }
            if (args[0] == "--glacier")
            {
                CaptureNorth(form,session,args[1],false);
                return;
            }
            if (args[0] == "--frostpine")
            {
                CaptureNorth(form,session,args[1],true);
                return;
            }
            if (args[0] == "--ash-highlands")
            {
                CaptureHighlands(form, session, args[1]);
                return;
            }
            if (args[0] == "--slate-mines")
            {
                CombatAudio.SuppressPlayback = true;
                foreach (var sound in new[] { CombatSound.BellLow, CombatSound.BellMid, CombatSound.BellHigh,
                    CombatSound.CartBrake, CombatSound.Roar, CombatSound.Gate })
                    File.WriteAllBytes(Path.Combine(args[1], $"{sound}.wav"), CombatAudio.CreateWave(sound));
                form.ShowInn(new VillageLocation("greenford", "Yeşilgeçit"));
                Capture(form, args[1], "inn");
                session.Story.Quest(SlateMines.Shift).Start();
                form.ShowJournal();
                Capture(form, args[1], "journal");
                form.ShowMap();
                ((MapScreen)form.CurrentScreen!).PreviewObjective(SlateMines.Entrance);
                Capture(form, args[1], "route");
                session.PlaceAt(SlateMines.Hall);
                foreach (string id in new[] { "mine-arrival", "mine-hall", "mine-rescue" })
                {
                    form.ShowStory(StoryCatalog.Find(id)!);
                    var scene = (StorySceneScreen)form.CurrentScreen!;
                    for (int tick = 0; tick <= FlourCartFilm.LastTick; tick++)
                    {
                        scene.FilmTickForQa(tick);
                        Capture(form, args[1], $"{id}-{tick:00}");
                    }
                }
                session.Story.SetFlag("mine:ring");
                form.ShowStory(StoryCatalog.Find("mine-bells")!);
                ((MineBellScreen)form.CurrentScreen!).CheckBells(i => Capture(form, args[1], $"bells-{i:000}"));
                form.ShowStory(StoryCatalog.Find("mine-fight")!);
                Capture(form, args[1], "boss");
                // Tek yanlış ezgi savaşı açar, kaçınca çanlar kapalı kalır.
                session.Story.Flags.Remove("mine:open");
                session.Story.SetFlag("mine:ring");
                var bells = (MineBells)StoryCatalog.Find("mine-bells")!;
                bells.Resolve(session, new StoryChoice("1111", "", "", []), null);
                if (StoryDirector.Finish(session, bells)?.Id != "mine-fight") throw new InvalidOperationException("Yanlış ezgi savaşa çekmedi.");
                session.Story.Flags.Remove("mine:fight");
                foreach (string id in new[] { "mine-hall", "mine-winch", "mine-report", "mine-report-cut" })
                {
                    var story = StoryCatalog.Find(id)!;
                    form.ShowStory(story);
                    var scene = (StorySceneScreen)form.CurrentScreen!;
                    if (story.Scene.AnimatedSheet) scene.FilmTickForQa(FlourCartFilm.LastTick);
                    scene.ShowChoiceForQa();
                    Capture(form, args[1], $"{id}-karar");
                    for (int i = 0; i < story.Choices.Count; i++)
                    {
                        if (id == "mine-hall") break;
                        form.ShowStory(story);
                        ((StorySceneScreen)form.CurrentScreen!).ShowResultForQa(i, 20);
                        Capture(form, args[1], $"{id}-sonuc-{i+1}");
                    }
                }
                return;
            }
            if (args[0] == "--flour-cart")
            {
                var village = new VillageLocation("greenford", "Yeşilgeçit");
                form.ShowInn(village);
                Capture(form, args[1], "inn");
                string[] events = [FlourCartQuest.Offer, "flour-bridge", "flour-mill", "flour-two-loads", "flour-bread", FlourCartQuest.ClosedShop];
                for (int i = 0; i < events.Length; i++)
                {
                    form.ShowStory(StoryCatalog.Find(events[i])!);
                    var scene = (StorySceneScreen)form.CurrentScreen!;
                    for (int tick = 0; tick <= FlourCartFilm.LastTick; tick++)
                    {
                        scene.FilmTickForQa(tick);
                        Capture(form, args[1], $"scene-{i:00}-{tick:00}");
                    }
                }
                session.Story.SetFlag("flour:bread");
                form.ShowShop(village, LocationService.Market, bakery: true);
                Capture(form, args[1], "bakery");
                return;
            }
            if (args[0] == "--battle-art")
            {
                var tile = session.Map.Tiles.Values.First(x => x.IsDangerous && x.Coordinate.DistanceTo(default) <= 2);
                form.ShowCombat(tile,new FixedDiceRoller(20,1,20,4));
                ((CombatScreen)form.CurrentScreen!).CheckBattleArt(name => Capture(form,args[1],name));
                return;
            }
            if (args[0] == "--dodge")
            {
                form.ShowCombat(session.Map.Tiles.Values.First(x => x.IsDangerous && x.Coordinate.DistanceTo(default) <= 2), new DiceRoller(new Random(31)));
                ((CombatScreen)form.CurrentScreen!).CheckDodge(name => Capture(form, args[1], name));
            }
            if (args[0] is "--formation" or "--wounds" or "--dodge")
            {
                player.AddExperience(10000);
                var tile = session.Map.Tiles.Values.Where(x => x.IsDangerous && !x.IsLocked && x.Coordinate != HexMap.EyeTower
                    && x.Coordinate.DistanceTo(default) >= 5 && Math.Abs(x.Coordinate.Q * 31 + x.Coordinate.R * 17) % 6 is 2 or 4)
                    .OrderByDescending(x => x.Biome is Biome.Forest or Biome.Plains or Biome.Tropical).First();
                form.ShowCombat(tile, new DiceRoller(new Random(31)));
                var screen = (CombatScreen)form.CurrentScreen!;
                void SaveFrame(string name) => Capture(form, args[1], name);
                if (args[0] == "--dodge") screen.CheckDodge(SaveFrame);
                else if (args[0] == "--wounds") screen.CheckWounds(SaveFrame);
                else screen.CheckFormation(SaveFrame);
                return;
            }
            form.ShowCombat(session.Map.Tiles.Values.First(x => x.IsDangerous && x.Coordinate.DistanceTo(default) <= 2));
            ((CombatScreen)form.CurrentScreen!).CaptureWeaponMotion(name => Capture(form, args[1], name));
            return;
        }
        if (args.Length == 2 && args[0] is "--screenshots" or "--screenshots-large" or "--screenshots-reading" or "--screenshots-720")
        {
            CombatAudio.SuppressPlayback = true;
            SaveScreenshots(args[1],args[0]);
            return;
        }
        // Elle deneme: oyunun tamamı, kayıtları ve ayarları verilen klasörde. Oyuncunun kendi kaydı açılmaz.
        if (args.Length == 2 && args[0] == "--oyna")
        {
            WorldWeather.Still = false;
            Application.Run(new MainGameForm(Path.Combine(Path.GetFullPath(args[1]), "kayitlar"), play: true));
            return;
        }
        // Tanınmayan denetim kipi gerçek oyunu ve gerçek kaydı açmasın.
        if (args.Length > 0 && args[0].StartsWith("--"))
        {
            Environment.ExitCode = 2;
            return;
        }
        Application.Run(new MainGameForm());
    }

    // Geliştirme kontrolü: her ekranı açıp 800 x 800 PNG olarak kaydeder.
    private static void SaveScreenshots(string folder, string mode)
    {
        Directory.CreateDirectory(folder);
        using var form = new MainGameForm(Path.Combine(folder, "qa-saves"), mode!="--screenshots-large") { Opacity = 0, ShowInTaskbar = false };
        form.Show();
        UiTheme.ReadingMode=mode=="--screenshots-reading";
        if(mode=="--screenshots-reading") form.ToggleFullscreen();
        if(mode=="--screenshots-720")
        {
            form.MinimumSize=Size.Empty;
            form.FormBorderStyle=FormBorderStyle.None;
            form.ClientSize=new Size(1280,720);
        }

        Capture(form, folder, "01-ana-menu");
        form.ShowSettings();
        Capture(form, folder, "01b-ayarlar");
        if (mode=="--screenshots" || mode=="--screenshots-large")
        {
            form.ToggleFullscreen();
            Capture(form, folder, "01c-tam-ekran");
            form.ToggleFullscreen();
        }
        form.ShowCharacterCreation();
        string[] steps =
        [
            "02-irk", "03-kimlik", "04-sinif", "05-gecmis-koken", "06-gecmis-aile",
            "07-gecmis-cocukluk", "08-gecmis-egitim", "09-gecmis-meslek",
            "10-gecmis-donum-noktasi", "11-gecmis-amac"
        ];
        foreach (string step in steps)
        {
            Capture(form, folder, step);
            if (step == steps[^1]) break;
            var creation = (CharacterCreationScreen)form.CurrentScreen!;
            creation.HandleKey(Keys.Enter);
            creation.FinishPressForQa();
        }

        var draft = new CharacterCreationDraft("Gezgin", Gender.Female, RaceCatalog.Find("elf"),
            ClassCatalog.FindSubclass("champion"),
            BackgroundCatalog.Stages.Select(x => BackgroundCatalog.OptionsFor(x)[0]).ToArray(), 3);
        draft.Adjust(0, 1); draft.Adjust(1, 1); draft.Adjust(2, 1);
        form.ShowAttributeAllocation(draft);
        Capture(form, folder, "11b-ozellik-puanlari");
        form.ShowCharacterSummary(draft);
        Capture(form, folder, "11c-karakter-ozeti");
        form.ShowStorySelection(draft);
        Capture(form, folder, "11d-hikaye-secimi");

        var player = new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("elf"), ClassCatalog.FindSubclass("champion"),
            BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
        ItemCatalog.GiveStartingKit(player);
        var session = new GameSession(player) { PortraitIndex = 3 };
        // Harita ekranlarının QA'sı için prolog önceden tamamlanır; aksi hâlde StartGame prologu açar.
        Resolve(session, StoryCatalog.PrologueId, "follow-trail");
        session.TryMove(new HexCoordinate(-1, 0));
        form.StartGame(session);
        ((MapScreen)form.CurrentScreen!).PreviewRouteForQa(StoryCatalog.RootSite);
        Capture(form, folder, "12-harita");
        ((MapScreen)form.CurrentScreen!).HandleKey(Keys.H);
        Capture(form, folder, "12b-harita-adlar-kapali");
        ((MapScreen)form.CurrentScreen!).ShowNamesForQa();
        if (mode is "--screenshots" or "--screenshots-large") form.ToggleFullscreen();
        ((MapScreen)form.CurrentScreen!).CheckProvinceForQa(new HexCoordinate(-16, -6));
        Capture(form, folder, "12d-bati-tam-ekran");
        ((MapScreen)form.CurrentScreen!).CheckProvinceForQa(new HexCoordinate(17, 5));
        Capture(form, folder, "12e-dogu-tam-ekran");
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).CheckProvinceForQa(WorldLocationCatalog.GoldPort);
        Capture(form, folder, "12f-guney-altin-liman");
        ((MapScreen)form.CurrentScreen!).CheckProvinceForQa(new HexCoordinate(23, -12));
        Capture(form, folder, "12g-buzul-manastiri");
        ((MapScreen)form.CurrentScreen!).CheckProvinceForQa(new HexCoordinate(8, 14));
        Capture(form, folder, "12h-fener-koyu");
        ((MapScreen)form.CurrentScreen!).FocusHex(HexMap.EyeTower);
        Capture(form, folder, "12i-goz-kulesi");
        HexCoordinate previousHex = session.CurrentHex;
        session.PlaceAt(new(-12, 15));
        form.ShowMap();
        Capture(form, folder, "12j-mercan-koprusu-piyon");
        session.PlaceAt(previousHex);
        if (mode is "--screenshots" or "--screenshots-large") form.ToggleFullscreen();
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).OpenLocationForQa(new CastleLocation("qa-castle", "Kızılburç Kalesi"));
        Capture(form, folder, "12c-yerlesim-giris-penceresi");

        form.ShowInventory();
        Item qaLoot = LootGenerator.Create(ItemRarity.Epic, 8);
        session.Player.Inventory.Add(qaLoot);
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(qaLoot);
        Capture(form, folder, "13-envanter");
        form.ShowCharacterRecord();
        Capture(form, folder, "14-karakter-kaydi");
        form.ShowJournal();
        Capture(form, folder, "15-gunluk");
        form.ShowCamp();
        Capture(form, folder, "16-kamp");
        form.ShowEncounter(EncounterCatalog.All[0]);
        Capture(form, folder, "17-savas-disi-encounter");
        form.ShowLocation(new TownLocation("qa-town", "Yol Kasabası"));
        Capture(form, folder, "18-kasaba");
        form.ShowShop(new TownLocation("qa-town", "Yol Kasabası"), LocationService.Market);
        Capture(form, folder, "18b-satin-alma");
        ((ShopScreen)form.CurrentScreen!).ShowSellForQa();
        Capture(form, folder, "18c-esya-satma");
        var castle = new CastleLocation("qa-castle", "Kızılburç Kalesi");
        form.ShowShop(castle, LocationService.Blacksmith);
        Capture(form, folder, "18f-demirci");
        ((ShopScreen)form.CurrentScreen!).ChangePage(1);
        Capture(form, folder, "18g-demirci-sayfa-2");
        form.ShowInn(castle);
        Capture(form, folder, "18d-han-ucretsiz-giris");
        form.ShowGuardDialogue(castle, LocationService.WarRoom);
        Capture(form, folder, "18e-muhafiz-konusmasi");

        HexTile danger = session.Map.Tiles.Values.First(x => x.IsDangerous && x.Coordinate.DistanceTo(default) <= 2);
        form.ShowCombat(danger);
        Capture(form, folder, "19-savas");
        ((CombatScreen)form.CurrentScreen!).OpenAttackForQa();
        Capture(form, folder, "20-saldiri-secimi");
        ((CombatScreen)form.CurrentScreen!).OpenPowerForQa();
        Capture(form, folder, "20a-sinif-gucu");
        ((CombatScreen)form.CurrentScreen!).ShowDiceResultForQa();
        Capture(form, folder, "20b-zar-sonucu");
        ((CombatScreen)form.CurrentScreen!).ShowImpactForQa();
        Capture(form, folder, "20c-vurus-hissi");
        ((CombatScreen)form.CurrentScreen!).ShowStatusesForQa();
        Capture(form, folder, "20d-durum-ve-niyet");
        ((CombatScreen)form.CurrentScreen!).ShowLootVictoryForQa();
        Capture(form, folder, "20e-nadir-ganimet");
        form.ShowDeath("QA karşılaşması");
        Capture(form, folder, "21-olum");

        SaveStoryScreenshots(form, folder);
        File.WriteAllLines(Path.Combine(folder, "text-overflow.log"), UiTheme.OverflowReports);
        File.WriteAllLines(Path.Combine(folder, "missing.log"), form.Images.Missing);
    }

    // Ana hikâyeyi prologdan finale kadar ekran ekran oynatır ve her önemli sahneyi kaydeder.
    private static void SaveStoryScreenshots(MainGameForm form, string folder)
    {
        var player = new PlayerCharacter("Gezgin", Gender.Male, RaceCatalog.Find("human"), ClassCatalog.FindSubclass("champion"),
            BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
        ItemCatalog.GiveStartingKit(player);
        var session = new GameSession(player) { PortraitIndex = 2 };
        // Açılış filmi --echoes içinde denetlenir, burada doğrudan kervan açılır.
        Echoes.Hear(session, Echoes.Opening);
        form.StartGame(session);
        Capture(form, folder, "22-prolog");
        Scene(form).ShowChoiceForQa();
        Capture(form, folder, "22b-prolog-secim");
        Scene(form).ShowRollForQa(0, 14);
        Capture(form, folder, "22c-prolog-zar");
        Scene(form).ShowResultForQa(0, 17);
        Capture(form, folder, "22d-prolog-sonuc");
        form.FinishStory(StoryCatalog.Find(StoryCatalog.PrologueId)!);
        Capture(form, folder, "22e-harita-yesilgecit");

        form.ShowInn(new VillageLocation("greenford", "Yeşilgeçit"));
        Capture(form, folder, "23-han-tanik");
        PlayScreen(form, session, "greenford-witness", folder, "23b-tanik-konusmasi", 0);
        PlayScreen(form, session, "caravan-wreck-search", folder, "24-kervan-enkazi", 0);
        PlayScreen(form, session, "redburg-archive", folder, "24b-kizilburc-arsivi", 0, resultName: "24c-arsiv-sonuc");
        form.ShowJournal();
        Capture(form, folder, "25-gunluk-gorevler");

        PlayScreen(form, session, "waystone-root-activation", folder, "26-kok-tasi", 0, resultName: "26b-kok-tasi-sonuc");
        Resolve(session, "waystone-sun-activation", "share");
        form.ShowStory(StoryCatalog.Find("broken-archive-message")!);
        Scene(form).ShowFrameForQa(1);
        Capture(form, folder, "27-kirik-arsiv-mesaji");
        Scene(form).ShowResultForQa(0, 0);
        form.FinishStory(StoryCatalog.Find("broken-archive-message")!);

        form.ShowStory(StoryCatalog.Find("waystone-sky-activation")!);
        Capture(form, folder, "28-gok-tasi");
        // Savaş seçimi uyanış karelerini oynatmaz; sonuç seçim karesinde kalır.
        Scene(form).ShowResultForQa(2, 0);
        Capture(form, folder, "28a-gok-tasi-savas-secimi");
        form.FinishStory(StoryCatalog.Find("waystone-sky-activation")!);
        Capture(form, folder, "28b-zirve-muhafizi-savasi");
        var guardian = (CombatStoryEvent)StoryCatalog.Find("sky-guardian-fight")!;
        guardian.Victory(session);
        form.FinishStory(guardian);
        Scene(form).ShowFrameForQa(2);
        Capture(form, folder, "28c-gok-tasi-uyanis");
        Scene(form).ShowResultForQa(0, 0);
        form.FinishStory(StoryCatalog.Find("sky-waystone-seized")!);
        Scene(form).ShowFrameForQa(1);
        Capture(form, folder, "29-mor-kapi");
        Scene(form).ShowResultForQa(0, 0);
        form.FinishStory(StoryCatalog.Find("purple-gate-opening")!);
        ((MapScreen)form.CurrentScreen!).ShowNamesForQa();
        ((MapScreen)form.CurrentScreen!).PreviewRouteForQa(HexMap.EyeTower);
        Capture(form, folder, "29b-harita-mor-kapi-acik");

        PlayScreen(form, session, "corrupted-refugees", folder, "30-mor-bolge-multeciler", 0);
        PlayScreen(form, session, "names-woman", folder, "30a-mor-bolge-kadin", 1);
        PlayScreen(form, session, "names-man", folder, "30a-mor-bolge-canci", 2);
        PlayScreen(form, session, "names-child", folder, "30a-mor-bolge-cocuk", 0);
        PlayScreen(form, session, "names-done", folder, "30a-mor-bolge-son", 0);
        PlayScreen(form, session, "erased-patrol", folder, "30b-silinmis-devriye", 1);
        PlayScreen(form, session, "patrol-order", folder, "30b-son-emir", 0);
        PlayScreen(form, session, "memory-echo", folder, "30c-ani-yankisi", 0);
        form.ShowStory(StoryCatalog.Find("eye-bishop-confrontation")!);
        Capture(form, folder, "31-goz-piskoposu");
        Scene(form).ShowResultForQa(2, 0);
        form.FinishStory(StoryCatalog.Find("eye-bishop-confrontation")!);
        Capture(form, folder, "31b-piskopos-savasi");
        var bishop = (CombatStoryEvent)StoryCatalog.Find("eye-bishop-fight")!;
        bishop.Victory(session);
        StoryDirector.Finish(session, bishop);

        PlayScreen(form, session, "tower-gate-rest", folder, "32-kule-kapisi", 0);
        PlayScreen(form, session, "tower-archive", folder, "32b-vaelor-arsivi", 0);
        PlayScreen(form, session, "tower-prison", folder, "32c-unutulanlar-hapishanesi", 2);
        form.ShowStory(StoryCatalog.Find("fate-lens-chamber")!);
        Capture(form, folder, "32d-kader-mercegi-odasi");
        Scene(form).ShowResultForQa(0, 0);
        form.FinishStory(StoryCatalog.Find("fate-lens-chamber")!);
        Capture(form, folder, "33-vaelor-ilk-savas");
        ((CombatScreen)form.CurrentScreen!).ShowFateStrikeForQa();
        Capture(form, folder, "33b-kaderin-hukmu");

        form.FinishStory(StoryCatalog.Find("vaelor-first-fight")!);
        Scene(form).ShowFrameForQa(1);
        Capture(form, folder, "34-kuleden-dusus");
        Scene(form).ShowFrameForQa(5);
        Capture(form, folder, "34b-kuleden-dusus-son");
        form.FinishStory(StoryCatalog.Find("tower-fall")!);
        Scene(form).ShowChoiceForQa();
        Capture(form, folder, "35-suvari-diriltme");
        Scene(form).ShowResultForQa(0, 0);
        Capture(form, folder, "35b-suvari-zirh");
        form.FinishStory(StoryCatalog.Find("rider-revival")!);
        form.ShowInventory();
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(session.Player.Inventory.Find<FatebreakerArmor>()!);
        Capture(form, folder, "36-envanter-kaderbozan");

        form.ShowStory(StoryCatalog.Find("fatebreaker-return")!);
        Scene(form).ShowFrameForQa(2);
        Capture(form, folder, "37-kaderbozan-donus");
        Scene(form).ShowResultForQa(0, 0);
        Capture(form, folder, "37b-kaderin-hukmu-kirildi");
        form.FinishStory(StoryCatalog.Find("fatebreaker-return")!);
        Scene(form).ShowFrameForQa(2);
        Capture(form, folder, "38-vaelor-ikinci-form");
        form.FinishStory(StoryCatalog.Find("vaelor-second-form")!);
        Capture(form, folder, "39-vaelor-final-savasi");

        var finalFight = (CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!;
        finalFight.Victory(session);
        form.FinishStory(finalFight);
        Capture(form, folder, "40-final-vaelor-karari");
        GameSession beforeEnding = GameSession.FromSaveData(session.ToSaveData());
        ((EndingScreen)form.CurrentScreen!).ChooseFateForQa(VaelorState.Persuaded);
        Capture(form, folder, "40b-final-secimi");

        string[] endings = [EndingRules.Restore, EndingRules.Share, EndingRules.Destroy, EndingRules.Watcher];
        for (int i = 0; i < endings.Length; i++)
        {
            GameSession copy = GameSession.FromSaveData(beforeEnding.ToSaveData());
            form.UseSessionForQa(copy);
            form.ShowStory(StoryCatalog.Endings[i]);
            var ending = (EndingScreen)form.CurrentScreen!;
            ending.ChooseFateForQa(i == 2 ? VaelorState.Imprisoned : i == 1 ? VaelorState.Persuaded : VaelorState.Killed);
            ending.ChooseEndingForQa(endings[i]);
            Capture(form, folder, $"41{(char)('a' + i)}-final-epilog-{endings[i]}");
        }
        form.UseSessionForQa(session);
        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(JournalFilter.Finished, 0);
        Capture(form, folder, "42-gunluk-biten-gorevler");
    }

    private static StorySceneScreen Scene(MainGameForm form) => (StorySceneScreen)form.CurrentScreen!;

    // Olayı ekranda açar, seçim karesini kaydeder, sabit zarla çözer ve sıradaki olaya geçer.
    private static void PlayScreen(MainGameForm form, GameSession session, string eventId, string folder, string name,
        int choiceIndex, int roll = 18, string? resultName = null)
    {
        StoryEvent story = StoryCatalog.Find(eventId)!;
        form.ShowStory(story);
        Scene(form).ShowChoiceForQa();
        Capture(form, folder, name);
        Scene(form).ShowResultForQa(choiceIndex, roll);
        if (resultName is not null) Capture(form, folder, resultName);
        StoryDirector.Finish(session, story);
    }

    // Ekran açmadan bir hikâye olayını sabit zarla çözer.
    private static StoryEvent? Resolve(GameSession session, string eventId, string choiceId, int roll = 20)
    {
        StoryEvent story = StoryCatalog.Find(eventId)!;
        StoryChoice choice = story.Choices.First(x => x.Id == choiceId);
        D20Roll? d20 = choice.Check is StoryCheck check
            ? new FixedDiceRoller(roll).RollD20(SkillCheckStoryEvent.CheckBonus(session, check))
            : null;
        story.Resolve(session, choice, d20);
        return StoryDirector.Finish(session, story);
    }

    // İlan ekranı: Enter tek başına kabul etmez. Yön tuşu düğmeyi seçer, Enter basar, DEVAM panoya döner.
    private static void TakeNotice(MainGameForm form,string folder,string id)
    {
        var paper=(NoticeScreen)form.CurrentScreen!;
        Capture(form,folder,id);
        for(int i=0;i<5;i++) paper.HandleKey(Keys.Enter);
        if(paper.TakenForQa || form.CurrentScreen!=paper) throw new InvalidOperationException($"{id}: Enter seçim yapmadan kabul etti.");
        paper.HandleKey(Keys.Right);
        Capture(form,folder,id+"-secili");
        paper.HandleKey(Keys.Enter);
        if(!paper.TakenForQa) throw new InvalidOperationException($"{id}: ilan alınamadı.");
        Capture(form,folder,id+"-result");
        paper.HandleKey(Keys.Enter);
    }

    private static void CaptureBirch(MainGameForm form,GameSession session,string folder)
    {
        CombatAudio.SuppressPlayback=true;
        foreach (var sound in new[] {CombatSound.Miss,CombatSound.Block,CombatSound.Gate,CombatSound.BellHigh,CombatSound.BellMid})
            File.WriteAllBytes(Path.Combine(folder,$"{sound}.wav"),CombatAudio.CreateWave(sound));

        void Scene(string id,int choice=0,bool film=false)
        {
            if(session.Story.ActiveNodeId!=id) throw new InvalidOperationException($"Beklenen olay: {id}");
            if(form.CurrentScreen is NoticeScreen) { TakeNotice(form,folder,id); return; }
            var scene=(StorySceneScreen)form.CurrentScreen!;
            if (film)
            {
                for(int tick=0;tick<=FlourCartFilm.LastTick;tick++)
                {
                    scene.FilmTickForQa(tick);
                    Capture(form,folder,$"{id}-{tick:00}");
                }
            }
            else Capture(form,folder,id);
            if (StoryCatalog.Find(id) is TollHearing)
            {
                scene.HandleKey(Keys.D2);
                Capture(form,folder,id+"-cargo");
                scene.HandleKey(Keys.D3);
                Capture(form,folder,id+"-law");
                scene.HandleKey(Keys.D1);
            }
            scene.ShowResultForQa(choice,20);
            Capture(form,folder,id+"-result");
            scene.HandleKey(Keys.Enter);
        }

        form.ShowInn(new VillageLocation("greenford","Yeşilgeçit"));
        Capture(form,folder,"inn");
        form.ShowStory(StoryCatalog.Find("ford-notice")!);
        Scene("ford-notice");
        session.PlaceAt(BirchFord.Bridge);
        form.ShowStory(StoryDirector.EventOnStep(session,session.CurrentHex,true)!);
        Scene("ford-arrival",film:true);
        form.CurrentScreen!.HandleKey(Keys.Escape);
        Capture(form,folder,"village");
        form.ShowStory(StoryDirector.EventOnSearch(session,session.CurrentHex)!);
        Scene(BirchFord.Cheese,0,true);
        Scene(BirchFord.Boots,1,true);
        Scene(BirchFord.Coffin,2);
        Scene(BirchFord.Baron,2,true);
        Scene("ford-verdict");
        Scene("ford-pension",film:true);
        Scene("ford-close");
        var village=BirchFord.Region.Settlement!;
        form.ShowInn(village);
        Capture(form,folder,"news");
        form.ShowStory(StoryDirector.EventAtInn(session,village.LocationId)!);
        Scene("ford-news-audit");
        form.ShowInventory();
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(session.Player.Inventory.Items.Single(x=>x.Name=="Paşa'nın Mührü"));
        Capture(form,folder,"reward");
        File.WriteAllLines(Path.Combine(folder,"text-overflow.log"),UiTheme.OverflowReports);
        File.WriteAllLines(Path.Combine(folder,"missing.log"),form.Images.Missing);
    }

    private static void CaptureLantern(MainGameForm form, GameSession session, string folder)
    {
        CombatAudio.SuppressPlayback=true;
        foreach (var sound in new[] {CombatSound.Miss,CombatSound.Block,CombatSound.CartBrake,CombatSound.BellHigh,
            CombatSound.BellMid,CombatSound.Roar,CombatSound.Victory})
            File.WriteAllBytes(Path.Combine(folder,$"{sound}.wav"),CombatAudio.CreateWave(sound));

        void Scene(string id,bool film=false)
        {
            if (session.Story.ActiveNodeId!=id) throw new InvalidOperationException($"Beklenen olay: {id}");
            if (form.CurrentScreen is NoticeScreen) { TakeNotice(form,folder,id); return; }
            var scene=(StorySceneScreen)form.CurrentScreen!;
            if (film)
            {
                for(int tick=0;tick<=FlourCartFilm.LastTick;tick++)
                {
                    scene.FilmTickForQa(tick);
                    Capture(form,folder,$"{id}-{tick:00}");
                }
            }
            else Capture(form,folder,id);
            scene.ShowResultForQa(0,20);
            Capture(form,folder,id+"-result");
            scene.HandleKey(Keys.Enter);
        }

        void Beam(string name)
        {
            var screen=(MirrorScreen)form.CurrentScreen!;
            for(int frame=0;frame<10;frame++)
            {
                screen.PulseForQa(frame);
                Capture(form,folder,$"{name}-{frame:00}");
            }
            Capture(form,folder,name);
        }

        form.ShowInn(new VillageLocation("greenford","Yeşilgeçit"));
        Capture(form,folder,"inn");
        form.ShowStory(StoryCatalog.Find("lamp-notice")!);
        Scene("lamp-notice");
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).PreviewObjective(LanternSpur.Gate);
        Capture(form,folder,"route");
        session.PlaceAt(LanternSpur.Gate);
        form.ShowStory(StoryDirector.EventOnStep(session,session.CurrentHex,true)!);
        Scene("lamp-arrival",true);
        var first=(MirrorScreen)form.CurrentScreen!;
        Beam("board");
        first.HandleKey(Keys.Escape);
        form.ShowStory(StoryDirector.EventOnSearch(session,session.CurrentHex)!);
        foreach (var (id,setting) in new[] {(LanternSpur.Square,"000000"),(LanternSpur.Office,"010100"),(LanternSpur.Nest,"001011")})
        {
            var board=(MirrorScreen)form.CurrentScreen!;
            for(int i=0;i<6;i++)
            {
                if (setting[i]==MirrorBoard.Setting(session)[i]) continue;
                if (MirrorBoard.MustWait(session)) { Beam($"{id}-wait"); board.HandleKey(Keys.Enter); }
                board.HandleKey(Keys.D1+i);
                Beam($"{id}-turn-{i}");
            }
            Beam(id+"-lit");
            board.HandleKey(Keys.Enter);
            Scene(id,true);
        }
        Scene("lamp-guard");
        while (session.Player.Inventory.Items.Count<25)
            session.Player.Inventory.Add(new Consumable("Yol Azığı",2,.2,3));
        Scene("lamp-weave",true);
        Scene("lamp-dawn",true);
        form.ShowStory(StoryDirector.EventOnSearch(session,session.CurrentHex)!);
        Scene("lamp-refund");
        form.ShowInventory();
        var inventory=(InventoryScreen)form.CurrentScreen!;
        inventory.HandleKey(Keys.Right);
        Capture(form,folder,"bag-page-2");
        inventory.SelectItemForQa(session.Player.Inventory.Items.Single(x=>x.Name=="Şafak Feneri"));
        Capture(form,folder,"reward");
        inventory.HandleKey(Keys.Left);
        Capture(form,folder,"bag-page-1");
        form.ShowStory(StoryCatalog.Find("lamp-battle")!);
        Capture(form,folder,"battle");
        File.WriteAllLines(Path.Combine(folder,"text-overflow.log"),UiTheme.OverflowReports);
        File.WriteAllLines(Path.Combine(folder,"missing.log"),form.Images.Missing);
    }

    private static void CaptureNorth(MainGameForm form, GameSession session, string folder, bool pine)
    {
        CombatAudio.SuppressPlayback = true;
        foreach (var sound in new[] {CombatSound.BellLow,CombatSound.BellMid,CombatSound.BellHigh,CombatSound.Roar,CombatSound.CartBrake,CombatSound.Miss,CombatSound.Swing})
            File.WriteAllBytes(Path.Combine(folder,$"{sound}.wav"),CombatAudio.CreateWave(sound));

        void Film(string id, int choice = 0)
        {
            if (session.Story.ActiveNodeId != id) throw new InvalidOperationException($"Beklenen olay: {id}");
            if (form.CurrentScreen is NoticeScreen) { TakeNotice(form,folder,id); return; }
            var scene = (StorySceneScreen)form.CurrentScreen!;
            if (!StoryCatalog.Find(id)!.Scene.AnimatedSheet) Capture(form,folder,id);
            else for (int tick = 0; tick <= FlourCartFilm.LastTick; tick++)
            {
                scene.FilmTickForQa(tick);
                Capture(form,folder,$"{id}-{tick:00}");
            }
            scene.ShowResultForQa(choice,20);
            if (id != "post-rest") Capture(form,folder,id+"-result");
            scene.HandleKey(Keys.Enter);
        }

        form.ShowInn(new VillageLocation("greenford","Yeşilgeçit"));
        Capture(form,folder,"inn");
        if (pine)
        {
            form.ShowStory(StoryCatalog.Find("pine-notice")!);
            Film("pine-notice");
            form.ShowMap();
            ((MapScreen)form.CurrentScreen!).PreviewObjective(FrostpinePass.Ridge);
            Capture(form,folder,"route");
            session.PlaceAt(FrostpinePass.Ridge);
            form.ShowStory(StoryDirector.EventOnStep(session,session.CurrentHex,true)!);
            session.Player.Gold = 50;
            Film("pine-arrival");
            Film("pine-evening");
            Film("pine-scarf");
            Film("pine-evening",1);
            Film("pine-camp");
            Film("pine-ramp");
            var sled = (SledScreen)form.CurrentScreen!;
            for(int i=0;i<5;i++)
            {
                Capture(form,folder,$"run-{i}");
                sled.HandleKey(SledRun.Guide(session) switch { -1 => Keys.Left, 1 => Keys.Right, _ => Keys.Up });
                sled.FinishSlideForQa(tick => Capture(form,folder,$"run-{i}-{tick:00}"));
            }
            Capture(form,folder,"run-bitti");
            sled.HandleKey(Keys.Enter);
            Film("pine-guard",1);
            Film("pine-flight");
            string[] met = ["pine:met=1"];
            CheckTurns(form,session,folder,FrostpinePass.Main,
            [
                ("aksam",[.. met,"pine:strong=1"],["pine-evening",FrostpinePass.Scarf,"pine-camp"]),
                ("aksam-oksuz",met,["pine-camp"]),
                ("sirtta",[.. met,"pine:hunters=ridge"],["pine-ramp","pine-flight","pine-shot"]),
                ("dogu",[.. met,"pine:hunters=lured","pine:strong=1"],["pine-ramp","pine-flight"]),
                ("para",[.. met,"pine:hunters=paid"],["pine-ramp","pine-crash","pine-grounded"]),
                ("bes",[.. met,"pine:track=20120","pine:strong=1"],["pine-guard"]),
                ("uc",[.. met,"pine:track=20111","pine:strong=1"],["pine-guard"]),
                ("kacti",[.. met,"pine:end=launch","pine:fled=1"],["pine-snatched","pine-flight"]),
                ("anac",[.. met,"pine:end=driven"],["pine-fallen","pine-nest","pine-visit"]),
                ("yerde",[.. met,"pine:end=grounded"],["pine-nest"]),
                ("yatak",[.. met,"pine:end=launch","pine:bed=1"],["pine-return"]),
                ("bos",[.. met,"pine:end=shot"],["pine-empty"])
            ]);
            foreach (bool ridge in new[] {true,false})
            {
                var night = QuestTextChecks.Fresh();
                night.Story.Quest(FrostpinePass.Main).Start();
                foreach (string flag in new[] {"pine:met","pine:ramp",ridge ? "pine:strong" : "pine:guide"}) night.Story.SetFlag(flag);
                night.Story.SetFlag("pine:hunters",ridge ? "ridge" : "paid");
                form.UseSessionForQa(night);
                form.ShowStory(StoryCatalog.Find("pine-run")!);
                var run = (SledScreen)form.CurrentScreen!;
                Capture(form,folder,"parkur-"+(ridge ? "ok" : "ip"));
                run.HandleKey(Keys.Left);
                run.FinishSlideForQa(_ => {});
                Capture(form,folder,"parkur-"+(ridge ? "ok" : "ip")+"-1");
            }
            form.ShowStory(StoryCatalog.Find("pine-battle")!);
            Capture(form,folder,"pine-battle");
            File.WriteAllLines(Path.Combine(folder,"text-overflow.log"),UiTheme.OverflowReports);
            File.WriteAllLines(Path.Combine(folder,"missing.log"),form.Images.Missing);
            return;
        }
        form.ShowStory(StoryCatalog.Find("post-notice")!);
        Film("post-notice");
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).PreviewObjective(GlacierMonastery.Gate);
        Capture(form,folder,"route");
        session.PlaceAt(GlacierMonastery.Gate);
        form.ShowStory(StoryDirector.EventOnStep(session,session.CurrentHex,true)!);
        Film("post-arrival");
        var desk = (PostDeskScreen)form.CurrentScreen!;
        // Altı yanlış kapının cevabı aynı gecede okunur, sonra gece başa alınır.
        for (int letter = 0; letter < 3; letter++)
            for (int door = 0; door < 3; door++)
            {
                if (PostDesk.Letters[letter].Recipient == PostDesk.People[door]) continue;
                session.Story.SetFlag("post:dawn",(session.TotalHours+7).ToString());
                desk.HandleKey(Keys.D1+letter);
                desk.HandleKey(door switch { 0 => Keys.A, 1 => Keys.S, _ => Keys.D });
                Capture(form,folder,$"miss-{letter}-{door}");
            }
        session.Story.Flags.Remove("post:miss");
        session.Story.SetFlag("post:dawn",(session.TotalHours+7).ToString());
        foreach (var (number,key,id) in new[] {(Keys.D2,Keys.D,GlacierMonastery.Ringer),(Keys.D3,Keys.A,GlacierMonastery.Baker),(Keys.D1,Keys.S,GlacierMonastery.Sexton)})
        {
            desk = (PostDeskScreen)form.CurrentScreen!;
            desk.HandleKey(number);
            Capture(form,folder,"desk-"+id);
            desk.HandleKey(key);
            Film(id);
        }
        Film("post-guard");
        Film("post-rest");
        Film("post-receipt");
        Film("post-letter",1);
        session.AdvanceHours(24);
        form.ShowStory(StoryDirector.EventOnSearch(session,session.CurrentHex)!);
        Film("post-answer");
        CheckTurns(form,session,folder,GlacierMonastery.Main,
        [
            ("uydurma-ad",["post:ending=sign","post:miss=3"],["post-receipt"]),
            ("kael-oldu",["post:ending=battle","post:miss=1"],["post-found","post-receipt"]),
            ("bile-bile",["post:ending=battle","post:book=1","post:stone=1","post:quiet=1"],["post-receipt"]),
            ("cig",["post:ending=avalanche","post:loss=1"],["post-avalanche"]),
            ("cig-sonrasi",["post:ending=avalanche"],["post-tower"]),
            ("defter-buzda",["post:dawn=1","post:ledger-lost=1"],["post-guard"]),
            ("yatak",["post:bed=1"],["post-camp"])
        ]);
        form.ShowStory(StoryCatalog.Find("post-battle")!);
        Capture(form,folder,"battle");
        File.WriteAllLines(Path.Combine(folder,"text-overflow.log"),UiTheme.OverflowReports);
        File.WriteAllLines(Path.Combine(folder,"missing.log"),form.Images.Missing);
    }

    // Aynı sahnenin farklı geçmişlerdeki yazıları. Her sayfa ve her sonuç iki yazı biçiminde çizilir.
    private static void CheckTurns(MainGameForm form, GameSession session, string folder, string quest, (string Name, string[] Flags, string[] Events)[] turns)
    {
        foreach (var (name, flags, events) in turns)
            foreach (string id in events)
                foreach (bool reading in new[] {false,true})
                {
                    var story = StoryCatalog.Find(id)!;
                    int shown = 1;
                    for (int choice = -1; choice < shown; choice++)
                    {
                        var s = QuestTextChecks.Fresh();
                        s.Story.Quest(quest).Start();
                        s.PlaceAt(quest == AshHighlands.Main ? AshHighlands.Bank : quest == FrostpinePass.Main ? FrostpinePass.Ridge : GlacierMonastery.Gate);
                        if (quest == FrostpinePass.Main) s.Player.Gold = 50;
                        foreach (string flag in flags) s.Story.SetFlag(flag.Split('=')[0],flag.Split('=')[1]);
                        foreach (string site in AshHighlands.Sites) if (quest == AshHighlands.Main && id is "ash-bank" or "ash-ruins") s.Story.Quest(site).Complete();
                        form.UseSessionForQa(s);
                        UiTheme.ReadingMode = reading;
                        form.ShowStory(story);
                        var scene = (StorySceneScreen)form.CurrentScreen!;
                        shown = story.Choices.Count(x => x.IsShown(s));
                        string file = $"tur-{name}-{id}" + (reading ? "-okuma" : "");
                        if (choice < 0)
                        {
                            if (story.Scene.AnimatedSheet) scene.FilmTickForQa(FlourCartFilm.LastTick);
                            for (int page = 0; page <= story.Details.Count; page++)
                            {
                                if (page > 0) scene.HandleKey(Keys.Enter);
                                Capture(form,folder,$"{file}-{page+1}");
                            }
                            continue;
                        }
                        scene.ShowResultForQa(choice,name == "defter-buzda" ? 1 : 20);
                        Capture(form,folder,$"{file}-sonuc-{choice+1}");
                    }
                }
        UiTheme.ReadingMode = false;
        form.UseSessionForQa(session);
    }

    private static void CaptureHighlands(MainGameForm form, GameSession session, string folder)
    {
        CombatAudio.SuppressPlayback = true;
        foreach (var sound in new[] {CombatSound.BellMid, CombatSound.BellHigh, CombatSound.CartBrake, CombatSound.Roar, CombatSound.Gate})
            File.WriteAllBytes(Path.Combine(folder, $"{sound}.wav"), CombatAudio.CreateWave(sound));
        form.ShowInn(new VillageLocation("greenford", "Yeşilgeçit"));
        Capture(form,folder,"inn");
        session.PlaceAt(AshHighlands.Bank);
        form.ShowStory(StoryDirector.EventOnStep(session, session.CurrentHex, true)!);

        void Film(string id, int choice)
        {
            if (session.Story.ActiveNodeId != id) throw new InvalidOperationException($"Beklenen olay: {id}");
            var scene = (StorySceneScreen)form.CurrentScreen!;
            if (StoryCatalog.Find(id)!.Scene.AnimatedSheet)
                for (int tick = 0; tick <= FlourCartFilm.LastTick; tick++)
                {
                    scene.FilmTickForQa(tick);
                    Capture(form,folder,$"{id}-{tick:00}");
                }
            else Capture(form,folder,id);
            scene.ShowResultForQa(choice,20);
            Capture(form,folder,id+"-result");
            scene.HandleKey(Keys.Enter);
        }

        Film("ash-ferry",0);
        foreach (int i in new[] {1,0,2})
        {
            var map = (AshRouteScreen)form.CurrentScreen!;
            map.HandleKey(Keys.D1+i);
            Capture(form,folder,$"route-{i}");
            map.HandleKey(Keys.Enter);
            Film(AshHighlands.Sites[i],0);
        }
        Film("ash-count",1);
        Film("ash-return",0);
        Film("ash-dam",0);
        // Yanlış sıra ayrı bir denemede görülür, asıl akış doğru sırayla sürer.
        foreach (string order in new[] {"132","231"})
        {
            session.Story.Flags.Remove("ash:battle");
            session.Story.SetFlag("ash:gates");
            if (order == "231") session.Story.Flags.Remove("ash:plan"); else session.Story.SetFlag("ash:plan");
            form.ShowStory(StoryCatalog.Find("ash-gates")!);
            Capture(form,folder,"gates-"+order);
            for (int i=0;i<3;i++)
            {
                form.CurrentScreen!.HandleKey(Keys.D1+(order[i]-'1'));
                Capture(form,folder,$"gates-{order}-{i+1}");
            }
        }
        session.Story.Flags.Remove("ash:battle");
        form.CurrentScreen!.HandleKey(Keys.Enter);
        Film("ash-home",0);
        Film("ash-pay",0);
        form.ShowStory(StoryDirector.EventOnSearch(session,session.CurrentHex)!);
        Capture(form,folder,"reunion");
        CheckTurns(form,session,folder,AshHighlands.Main,
        [
            ("on-iki",["ash:ending=kneel","ash:rhea=behind"],["ash-home"]),
            ("ocak",["ash:ending=victory","ash:cracked=1"],["ash-pay","ash-bank"]),
            ("duvar",["ash:ending=kneel","ash:scraped=1","ash:bed=1"],["ash-pay","ash-bank"]),
            ("ikisi",["ash:ending=kneel","ash:scraped=1","ash:cracked=1"],["ash-pay"]),
            ("zincir",[],["ash-count",AshHighlands.Tower,AshHighlands.Kiln,AshHighlands.School]),
            ("sure-uzakta",["ash:ending=spill","ash:end=late","ash:loss=1","ash:away=1","ash:upper=1"],["ash-exile"]),
            ("biraktin",["ash:ending=spill","ash:end=left","ash:loss=1","ash:rhea=across"],["ash-exile"]),
            ("rhea-oldu",["ash:ending=spill","ash:end=left","ash:loss=1","ash:rhea=dead"],["ash-rope"]),
            ("rhea-tas",["ash:ending=spill","ash:end=left","ash:loss=1","ash:rhea=dead","ash:stones=1"],["ash-rope"]),
            ("rhea-bekledi",["ash:ending=spill","ash:end=late","ash:loss=1","ash:rhea=dead","ash:stones=1","ash:away=1"],["ash-rope"]),
            ("bos-iskele",["ash:ending=spill","ash:rhea=dead","ash:stones=1"],["ash-pier"]),
            ("yikinti",["ash:ending=spill","ash:rhea=across"],["ash-ruins"])
        ]);
        form.ShowStory(StoryCatalog.Find("ash-titan")!);
        Capture(form,folder,"titan");
        File.WriteAllLines(Path.Combine(folder,"text-overflow.log"), UiTheme.OverflowReports);
        File.WriteAllLines(Path.Combine(folder,"missing.log"), form.Images.Missing);
    }

    private static void CheckInn(MainGameForm form,GameSession session,string folder)
    {
        CombatAudio.SuppressPlayback = true;
        var village = new VillageLocation("greenford","Yeşilgeçit");
        void Snap(string name) => Capture(form,folder,name);
        void PointAt(int x,int y,bool click=true) => ((InnScreen)form.CurrentScreen!).PointerForQa(x,y,click);
        void Key(Keys key) => form.CurrentScreen!.HandleKey(key);
        void Settle()
        {
            for (int i=0;i<6;i++) ((InnScreen)form.CurrentScreen!).Advance();
        }
        var inn = new Inn(session,"greenford");
        session.Story.Quest(StoryCatalog.MainOne).Start();
        session.Player.Gold = 12;
        session.Player.ReceiveDamage(2);
        form.ShowInn(village);
        Snap("01-han");
        PointAt(410,302,false);
        Snap("02-hover");
        PointAt(477,572,false);
        Snap("02a-ayril");
        Key(Keys.Right);
        Snap("02b-odak");
        PointAt(650,409,false);
        Snap("02c-hanci");
        PointAt(287,529,false);
        Snap("02d-masa");
        PointAt(92,522,false);
        Snap("02e-ocak");
        PointAt(410,302);
        Settle();
        Snap("03-pano");
        foreach (bool reading in new[]{ false,true })
        {
            UiTheme.ReadingMode = reading;
            foreach (var notice in inn.AvailableNotices())
            {
                var b = InnArt.Area(notice.Id);
                PointAt(b.X+20,b.Y+30,false);
                Snap((reading ? "reading-" : "pixel-")+notice.Id);
            }
        }
        UiTheme.ReadingMode = false;
        PointAt(194,296);
        Key(Keys.Escape); // Sinematiği geç, ilanı ertele ve panoya dön.
        Key(Keys.Escape);
        if (form.CurrentScreen is not InnScreen || !inn.WasRead(BellQuest.Offer) || !BellQuest.CanRead(session))
            throw new InvalidOperationException("İlan ertelenemedi.");
        Snap("04-okundu");
        PointAt(194,296);
        // Enter film oynarken yalnız sıradaki yazıya gider, bekleyen yazıyı da tek tek geçer. Kâğıtta durur.
        for (int i=0;i<20;i++) Key(Keys.Enter);
        if (form.CurrentScreen is not NoticeScreen || !BellQuest.CanRead(session)) throw new InvalidOperationException("Filmi geçmek ilanı kabul ettirdi.");
        TakeNotice(form,folder,"04a-ilan");
        if (form.CurrentScreen is not InnScreen || inn.AvailableNotices().Count()!=6)
            throw new InvalidOperationException("Kabul edilen ilan panodan düşmedi.");
        Snap("05-kabul");
        Key(Keys.Escape);
        PointAt(298,533);
        Snap("06-masa");
        PointAt(400,750);
        if (session.Story.ActiveNodeId!=FlourCartQuest.Offer) throw new InvalidOperationException("Marta'nın görevi açılamadı.");
        for (int i=0;i<6;i++) Key(Keys.Enter);
        if (form.CurrentScreen is not StorySceneScreen || !inn.BakerHere) throw new InvalidOperationException("Sayfa geçmek Marta'nın işini kabul ettirdi.");
        Key(Keys.Escape);
        PointAt(298,533);
        PointAt(140,750);
        if (session.Story.ActiveNodeId!=inn.Conversation?.Id || form.CurrentScreen is not StorySceneScreen witnesses)
            throw new InvalidOperationException("Ana görev tanıkları yok.");
        witnesses.ShowResultForQa(1,20);
        Key(Keys.Enter);
        if (inn.Conversation!=null || form.CurrentScreen is not InnScreen) throw new InvalidOperationException("Tanık konuşması bitmedi.");
        PointAt(298,533);
        Key(Keys.Escape);
        PointAt(122,538);
        Snap("07-ocak");
        var hearth = (InnScreen)form.CurrentScreen!;
        hearth.UseDiceForQa(new FixedDiceRoller(1));
        PointAt(150,750);
        for (int i=0;i<24;i++) hearth.Advance();
        Snap("07a-algi");
        for (int i=0;i<200;i++) hearth.Advance();
        Snap("07aa-zar-bekliyor"); // Duran zar kendiliğinden kapanmaz.
        PointAt(150,750);
        if (!hearth.DieOpenForQa) throw new InvalidOperationException("Zar beklemedi.");
        Key(Keys.Enter);
        if (hearth.DieOpenForQa) throw new InvalidOperationException("Zar kapanmadı.");
        PointAt(150,750);
        PointAt(403,750);
        PointAt(122,538);
        Snap("07b-not");
        PointAt(150,750);
        var restored = GameSession.FromSaveData(form.Saves.Load());
        if (new Inn(restored,"greenford").HasFood || BellQuest.CanRead(restored)) throw new InvalidOperationException("Han kaydı eksik.");
        Key(Keys.Escape);
        PointAt(654,467);
        if (form.CurrentScreen is not ResidentsScreen) throw new InvalidOperationException("Vark sohbeti");
        Snap("07c-barkan");
        Key(Keys.Escape);
        PointAt(400,750);
        Snap("08-hanci");
        if (session.Player.Gold!=12) throw new InvalidOperationException("Erken ücret alındı.");
        PointAt(144,749);
        Snap("08a-aksam");
        PointAt(334,448,false);
        Snap("08b-filiz");
        PointAt(334,448);
        if (form.CurrentScreen is not ResidentsScreen) throw new InvalidOperationException("Tilda sohbeti");
        var filiz=(ResidentsScreen)form.CurrentScreen!;
        filiz.PointerForQa(645,756,true);
        Snap("08d-sayfa");
        filiz.PointerForQa(130,756,true);
        Snap("08c-filiz");
        Key(Keys.Escape);
        if (session.Player.Gold!=9 || session.Player.Health!=session.Player.MaxHealth) throw new InvalidOperationException("Oda kiralanamadı.");
        Key(Keys.Right);
        Key(Keys.Enter);
        Settle();
        if (form.CurrentScreen is not InnScreen) throw new InvalidOperationException("İlan panosu klavye sırası");
        Snap("09-klavye");
        Key(Keys.Escape);
        Key(Keys.Escape);
        if (form.CurrentScreen is not GreenfordScreen) throw new InvalidOperationException("Handan köye dönülemedi.");
        form.ShowInn(new VillageLocation("greenford","Yeşilgeçit"));
        PointAt(135,750);
        var guests=(ResidentsScreen)form.CurrentScreen!;
        Snap("09b-sohbet");
        guests.PointerForQa(330,293,true);
        Snap("09c-konuk");
        Key(Keys.Escape);
        Key(Keys.Escape);
        if (form.CurrentScreen is not InnScreen) throw new InvalidOperationException("Sohbetten hana dönüş");
        Key(Keys.Escape);
        session.PlaceAt(StoryCatalog.Greenford);
        form.ShowInn(village);
        foreach (var p in new[]{new Point(455,492),new Point(617,456),new Point(259,451)})
        {
            PointAt(p.X,p.Y);
            if(form.CurrentScreen is not ResidentsScreen) throw new InvalidOperationException("Han konuğu "+p);
            Key(Keys.Escape);
        }
        Key(Keys.Escape);
        Snap("09a-koy");
        form.ShowInn(new CastleLocation("qa","Kızılburç Kalesi"));
        PointAt(405,300);
        Settle();
        Snap("10-yerel");
    }

    private static void CheckGreenfordDay(MainGameForm form,GameSession s,string folder)
    {
        s.Story.Quest(FlourCartQuest.Key).Complete();
        s.Story.SetFlag("flour:bread");
        s.Flags["world:hour"]="3";
        form.ShowMap();
        form.CurrentScreen!.HandleKey(Keys.M);
        var village=(GreenfordScreen)form.CurrentScreen!;
        int frame=0;
        for(int i=0;i<37;i++)
        {
            if(i>0) village.HandleKey(Keys.G);
            if(s.Day!=(i+3)/24+1 || s.Hour!=(i+3)%24) throw new InvalidOperationException("Saat ilerlemedi");
            int count=(s.Day,s.Hour) switch
            {
                (1,4) or (1,11) or (1,22) => 32,
                (1,6) or (2,10) => 80,
                (1,18) => 236,
                _=>0
            };
            for(int t=0;t<count;t++)
            {
                village.PreviewTick=i*300+t;
                Capture(form,folder,$"day-{frame++:D4}");
            }
            village.PreviewTick=i*300+240;
            Capture(form,folder,$"street-{s.Day}-{s.Hour:00}");
        }
        if(!File.Exists(Path.Combine(folder,"street-2-10.png")))throw new InvalidOperationException("Yağmur günü");
    }

    private static void CheckVillageLife(MainGameForm form, GameSession session, string folder)
    {
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).HandleKey(Keys.M);
        var village=(GreenfordScreen)form.CurrentScreen!;
        const string key="living:living-upper-road-families:";
        void Shot(string name) => Capture(form,folder,name);
        int frame=0;
        void Record(int count)
        {
            for(int t=0;t<count;t++)
            {
                village.PreviewTick=15+t;
                Shot($"play-{frame++:D4}");
            }
        }
        session.Flags["living:stock:greenford:ration"]="5";
        session.Flags["living:stock:greenford:ration:hour"]=session.TotalHours.ToString();
        Shot("market-poor");
        session.Flags.Remove("living:stock:greenford:ration");
        Shot("market-normal");
        Record(70);
        session.Flags[key+"outcome"]="fallow-settled";
        Shot("market-rich");
        foreach(int day in new[]{0,3,7,14,21})
        {
            session.Flags[key+"finished"]=(session.TotalHours-day*24).ToString();
            village.HandleKey(Keys.B);
            Shot("life-"+day);
            Record(day switch {0=>55,3=>30,7=>65,14=>30,_=>100});
            if(day==21)
            {
                for(int i=0;i<6;i++)
                {
                    var p=VillageLayers.Lots[i];
                    village.PointerForQa(p.X,p.Y-61,true);
                    if(village.HomeIndex!=i) throw new InvalidOperationException("Ev açılamadı "+i);
                    Shot("home-"+i);
                    village.PointerForQa(260,678,true);
                    if(!session.Flags.ContainsKey("greenford:family:"+i))
                        throw new InvalidOperationException("Konuşma kaydı eksik "+i);
                    Shot("answer-"+i);
                    village.PointerForQa(602,673,true);
                    Shot("detail-"+i);
                    village.HandleKey(Keys.Escape);
                    if(village.HomeIndex!=-1) throw new InvalidOperationException("Evden dönüş "+i);
                }
            }
            village.PointerForQa(360,280,false);
            village.HandleKey(Keys.Escape);
        }
        village.HandleKey(Keys.T);
        village.HandleKey(Keys.B);
        Shot("life-night");
        Record(40);
        village.HandleKey(Keys.Escape);
        village.PointerForQa(670,598,true);
        if(!village.Approaching) throw new InvalidOperationException("Pazar seçilemedi.");
        village.FinishApproach();
        if(form.CurrentScreen is not ShopScreen) throw new InvalidOperationException("Pazara girilemedi.");
    }

    private static void CheckRooms(MainGameForm form, GameSession session, string folder)
    {
        void Require(bool ok, string error)
        {
            if (!ok) throw new InvalidOperationException(error);
        }
        void Shot(string name) => Capture(form,folder,name);
        form.ShowMap();
        var map = (MapScreen)form.CurrentScreen!;
        Shot("map");
        map.HandleKey(Keys.M);
        var village = (GreenfordScreen)form.CurrentScreen!;
        foreach (var sprite in new[]{"tent","tent2","base","base2","frame","frame2","wagon","wagon2"})
        {
            var art=form.Images.Get($"assets/final-production-v6/settlements/greenford/{sprite}.png") as Bitmap;
            Require(art!=null && art.GetPixel(0,0).A==0 && art.GetPixel(art.Width-1,art.Height-1).A==0,
                $"Yeşilgeçit görseli veya şeffaflığı eksik: {sprite}");
        }
        const string family = "living:living-upper-road-families:";
        var originals = session.Flags.Where(pair=>pair.Key.StartsWith(family)).ToArray();
        void Field(string name)
        {
            village.HandleKey(Keys.B);
            Shot("west-"+name);
            if(name=="day-7")
            {
                village.PointerForQa(344,478,false);
                Shot("west-frame-hover");
                village.PointerForQa(360,280,false);
            }
            village.HandleKey(Keys.Escape);
        }
        Field("before");
        session.Flags[family+"outcome"]="fallow-settled";
        foreach (var day in new[] {0,3,7,14,21})
        {
            session.Flags[family+"finished"]=(session.TotalHours-24*day).ToString();
            Field("day-"+day);
        }
        Shot("village-new");
        village.PointerForQa(72,35,true);
        Require(village.Approaching,"Batı tarlası tıklanamıyor");
        village.FinishApproach();
        village.PointerForQa(360,280,false);
        Shot("west-click");
        village.HandleKey(Keys.Escape);
        village.HandleKey(Keys.D);
        Shot("west-state");
        village.HandleKey(Keys.Escape);
        foreach(var result in new[]{"oven-row","wagons-ready","on-the-list"})
        {
            session.Flags[family+"outcome"]=result;
            Shot("village-"+result);
        }
        session.Flags.Remove(family+"outcome");
        session.Flags.Remove(family+"finished");
        foreach(var entry in originals) session.Flags[entry.Key]=entry.Value;
        village.HandleKey(Keys.D);
        Shot("settlement-state");
        village.HandleKey(Keys.Escape);
        village.HandleKey(Keys.N);
        var locals=(ResidentsScreen)form.CurrentScreen!;
        Shot("residents");
        locals.CheckText();
        locals.PointerForQa(330,293,true);
        Shot("resident-talk");
        locals.HandleKey(Keys.Escape);
        locals.HandleKey(Keys.Escape);
        village=(GreenfordScreen)form.CurrentScreen!;
        Shot("local");
        village.HandleKey(Keys.T);
        Shot("night");
        village.HandleKey(Keys.T);
        village.HandleKey(Keys.Right);
        village.HandleKey(Keys.Enter);
        Require(village.Approaching,"Yaklaşma başlamadı");
        village.HandleKey(Keys.Escape);
        Require(!village.Approaching,"Yaklaşma iptali");
        foreach (var door in GreenfordArt.Doors)
        {
            village=(GreenfordScreen)form.CurrentScreen!;
            village.EndTalkForQa(); // Sohbet kutusu hanın üstünü örter, oyuncu gibi önce geçilir.
            var p=door.Center;
            Require(door.Contains(p) && GreenfordArt.Doors.Count(d=>d.Contains(p))==1,door.Name);
            village.PointerForQa(p.X,p.Y,false);
            Shot("village-"+door.Id);
            village.PointerForQa(p.X,p.Y,true);
            Require(village.Approaching,"Kapı seçilemedi "+door.Id);
            long began=Environment.TickCount64;
            bool captureZoom=door.Id=="07-01";
            while(village.Approaching && Environment.TickCount64-began < 2500)
            {
                Application.DoEvents();
                if (captureZoom && Environment.TickCount64-began >= 260)
                {
                    Shot("approach");
                    captureZoom=false;
                }
                System.Threading.Thread.Sleep(10);
            }
            Require(!village.Approaching,"Yaklaşma bitmedi "+door.Id);
            if (door.Id=="02-11")
            {
                Require(form.CurrentScreen is MapScreen && session.CurrentHex==StoryCatalog.Greenford,"Değirmen rotası");
                Shot("mill-route");
                form.CurrentScreen!.HandleKey(Keys.M);
            }
            else if (door.Id=="market")
            {
                Require(form.CurrentScreen is ShopScreen,"Tezgâh");
                form.CurrentScreen!.HandleKey(Keys.Escape);
            }
            else if (door.Id=="healer")
            {
                Shot("clinic");
                int gold=session.Player.Gold;
                village.PointerForQa(565,735,true);
                Require(session.Player.Gold==gold,"Tam cana ücret");
                village.HandleKey(Keys.Escape);
            }
            else if (door.Id is "01-01" or "01-02")
            {
                Require(form.CurrentScreen is InnScreen,"Han girişi");
                if (door.Id=="01-02") form.CurrentScreen!.HandleKey(Keys.Escape);
                form.CurrentScreen!.HandleKey(Keys.Escape);
            }
            else
            {
                var inside=(InvestigationScreen)form.CurrentScreen!;
                Require(inside.RoomId==door.Id,"Yeşilgeçit kapısı "+door.Id);
                inside.HandleKey(Keys.H);
                inside.HandleKey(Keys.Enter);
                Require(inside.SelectedIndex==0,"Klavye odağı");
                inside.HandleKey(Keys.Escape);
            }
            Require(form.CurrentScreen is GreenfordScreen,"Köye dönüş "+door.Id);
        }
        village=(GreenfordScreen)form.CurrentScreen!;
        village.PointerForQa(645,750,true);
        Shot("routes");
        form.CurrentScreen!.HandleKey(Keys.M);
        Require(form.CurrentScreen==village,"Duraklardan dönüş");
        village.PointerForQa(234,756,true);
        Require(form.CurrentScreen is ShopScreen,"Pazar");
        form.CurrentScreen!.HandleKey(Keys.Escape);
        Require(form.CurrentScreen is GreenfordScreen,"Pazardan dönüş");
        form.CurrentScreen!.HandleKey(Keys.M);
        Require(form.CurrentScreen is MapScreen,"Haritaya dönüş");
        // Kışla izni ve saklı adresler menüden de atlanamamalı.
        var wind = FrontierRegion.All.Single(r=>r.Id=="windmill-steppe");
        session.PlaceAt(wind.Center);
        form.ShowRooms("07-07");
        Require(form.CurrentScreen is GuardDialogueScreen,"Kışla muhafızı atlandı");
        session.Flags["access:windmill-fort:Barracks"]="1";
        form.ShowMap();
        form.ShowRooms("03-08");
        var forge = (InvestigationScreen)form.CurrentScreen!;
        // Yankı zinciri başlamadan örs sicile, sicil de Voss evine yön göstermez.
        forge.HandleKey(Keys.D1);
        Require(forge.ButtonsForQa.Any(b=>b.Text=="TÜM DURAKLAR") && !RoomAtlas.Get("01-04").Open(session.Story),"Örs erken yön gösterdi");
        foreach(int number in Enumerable.Range(2,4)) session.Story.SetFlag("echo:heard:"+number);
        forge.HandleKey(Keys.D1);
        forge.PointerForQa(570,750,true);
        Require(forge.RoomId=="03-09","Sicile geçiş");
        forge.HandleKey(Keys.D1);
        forge.PointerForQa(570,750,true);
        Require(form.CurrentScreen is MapScreen && session.CurrentHex==wind.Center,"Rota önizlemesi ışınladı");
        Shot("route-voss");
        session.PlaceAt(StoryCatalog.Greenford);
        form.ShowMap();
        map=(MapScreen)form.CurrentScreen!;
        var ids = new HashSet<string>();
        int points=0;
        var roads = RoadNetwork.World;
        foreach (var site in RoomAtlas.Sites)
        {
            Require(roads.Area(roads.Stop(site.Hex),session.Map)==site.Hex,site.Name);
            foreach (var room in site.Rooms)
            {
                Require(ids.Add(room.Id) && room.Points.Length>=2,room.Id);
                form.ShowRooms(room.Id,true);
                var view=(InvestigationScreen)form.CurrentScreen!;
                Require(view.RoomId==room.Id,room.Id);
                for (int i=0;i<room.Points.Length;i++)
                {
                    var p=room.Points[i];
                    var b=p.Bounds;
                    Require(new Rectangle(0,72,800,540).Contains(b) && b.Width>0 && b.Height>0,room.Id+" "+p.Name);
                    Require(!room.Points.Skip(i+1).Any(q=>q.Bounds.IntersectsWith(b)),room.Id+" çakışma "+p.Name);
                    view.PointerForQa(b.X+b.Width/2,b.Y+b.Height/2,true);
                    Require(view.SelectedIndex==i && room.Found(session.Story,i),room.Id+" "+p.Name+" tıklanamadı");
                    Shot($"{room.Id}-{i+1}");
                    points++;
                }
                view.HandleKey(Keys.Escape);
                Require(form.CurrentScreen==map,"Dönüş "+room.Id);
            }
        }
        Require(ids.Count==80,"Oda sayısı");
        form.Autosave();
        var copy=GameSession.FromSaveData(form.Saves.Load());
        Require(RoomAtlas.Sites.SelectMany(s=>s.Rooms).Sum(r=>r.Count(copy.Story))==points,"Kayıt sonrası inceleme");
        form.ShowStory(StoryCatalog.Find("redburg-archive")!);
        var story=(StorySceneScreen)form.CurrentScreen!;
        story.ShowChoiceForQa();
        story.HandleKey(Keys.M);
        Require(form.CurrentScreen==story,"Muhafız geçilmeden arşive girildi");
        story.ShowResultForQa(0,20);
        Shot("archive-choice");
        story.HandleKey(Keys.M);
        Require(form.CurrentScreen is InvestigationScreen {RoomId:"01-05"},"Arşiv açılmadı");
        form.CurrentScreen!.HandleKey(Keys.Escape);
        Require(form.CurrentScreen==story && session.Story.ActiveNodeId=="redburg-archive","Hikâyeye dönüş");
        session.Story.ActiveNodeId = null;
        session.Map.OpenPurpleGate();
        foreach (var id in new[]{"tower-archive","tower-prison","fate-lens-chamber","bell-cross"})
            session.Story.MarkCompleted(id);
        // Saklı mağaranın yolu ancak kroki çözülünce açılır.
        foreach(int number in Enumerable.Range(2,8)) session.Story.SetFlag("echo:heard:"+number);
        Echoes.OpenPath(session.Story);
        foreach (var site in RoomAtlas.Sites)
        {
            if (site.Hex!=StoryCatalog.Greenford)
                Require(roads.FindPath(roads.Stop(StoryCatalog.Greenford),roads.Stop(site.Hex),session.Map).Count>0,site.Name+" yol yok");
            session.PlaceAt(site.Hex);
            form.ShowMap();
            foreach (var room in site.Rooms)
            {
                form.ShowRooms(room.Id);
                Require(form.CurrentScreen is InvestigationScreen v && v.RoomId==room.Id,"Yerel giriş "+room.Id);
                var view=(InvestigationScreen)form.CurrentScreen!;
                for (int i=0;i<room.Points.Length;i++)
                {
                    view.HandleKey(Keys.D1+i);
                    view.Refresh();
                }
                view.HandleKey(Keys.Escape);
                view.Refresh();
                view.HandleKey(Keys.M);
            }
        }
        session.PlaceAt(StoryCatalog.Greenford);
        session.Story.Quest(FlourCartQuest.Key).Complete();
        form.ShowLocation(new VillageLocation("greenford","Yeşilgeçit"));
        village=(GreenfordScreen)form.CurrentScreen!;
        var bakery=GreenfordArt.Doors.Single(d=>d.Id=="02-10");
        village.PointerForQa(bakery.Center.X,bakery.Center.Y,true);
        Require(!village.Approaching && form.CurrentScreen==village,"Kapalı fırın açıldı");
        Shot("closed");
        int overlaps=0;
        foreach (var door in GreenfordArt.Doors)
        {
            var b=door.Bounds;
            var nearby=GreenfordArt.Doors.Where(d=>d!=door && d.Bounds.IntersectsWith(b)).ToArray();
            foreach(var other in nearby)
            {
                var joint=Rectangle.Intersect(b,other.Bounds);
                for (int x=joint.Left; x<joint.Right; x++)
                for (int y=joint.Top; y<joint.Bottom; y++)
                    if (door.Contains(new(x,y)) && other.Contains(new(x,y))) overlaps++;
            }
        }
        Require(overlaps==0,"Köyde üst üste binen alan "+overlaps);
        File.WriteAllText(Path.Combine(folder,"rooms.txt"),$"{ids.Count} oda, {points} etkileşim, {RoomAtlas.Sites.Length} durak");
    }

    private static void Capture(MainGameForm form, string folder, string name)
    {
        UiTheme.ScreenName=name;
        Application.DoEvents();
        Control screen = form.CurrentScreen!;
        using var bitmap = new Bitmap(screen.Width, screen.Height);
        screen.DrawToBitmap(bitmap, new Rectangle(Point.Empty, screen.Size));
        bitmap.Save(Path.Combine(folder, name + ".png"));
    }
}
