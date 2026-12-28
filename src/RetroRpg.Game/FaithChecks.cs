using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --faith: sekiz tapınağa gerçek kapılarından girer, ibadetleri oynar, anlatır, söz verir, sözü tutar ve bozar.
// İnançsız oyuncu, inanç değiştirme, kampta düş ve baskın, yol tapınağı ve karakter kaydı da buradan geçer.
internal static class FaithChecks
{
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("İnanç: " + reason); }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        GameSession Start(params string[] flags)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Story.Remember(RememberedPerson.From(s.Player.Background));
            foreach (string flag in flags) s.Story.SetFlag(flag);
            form.UseSessionForQa(s);
            form.ShowMap();
            return s;
        }
        FaithPage Page() => form.CurrentScreen as FaithPage ?? throw new InvalidOperationException("İnanç ekranı yok: " + form.CurrentScreen);
        void Click(string text)
        {
            var button = form.CurrentScreen!.ButtonsForQa.FirstOrDefault(x => x.Text == text);
            Check(button is not null, $"{form.CurrentScreen.GetType().Name} ekranında “{text}” yok: " + string.Join(", ", form.CurrentScreen.ButtonsForQa.Select(x => x.Text)));
            button!.OnClick();
        }
        // Sözleri tek tek geçer. Beklemek hiçbir sözü geçirmez, her basış yalnız bir söz geçirir.
        void Listen(string name = "")
        {
            for (int i = 0; form.CurrentScreen is FaithPage { TalkingForQa: true } page; i++)
            {
                Check(i < 40, "Söz bitmiyor");
                string before = page.TextForQa;
                page.TicksForQa(90);
                Check(page.TextForQa == before, "Söz kendiliğinden geçti: " + before);
                if (name != "") shot($"{name}-{i}");
                page.HandleKey(Keys.Enter);
            }
        }
        // Tapınağın gerçek kapısı: oda nesnesi ya da yerleşimdeki tapınağın içi.
        FaithScreen Enter(GameSession s, string god, string picture = "")
        {
            string room = FaithDoor.RoomOf(god);
            s.PlaceAt(Faith.Find(god).Hex);
            form.ShowMap();
            if (room != "")
            {
                Check(RoomAtlas.Sites.Single(x => x.Rooms.Any(r => r.Id == room)).Hex == Faith.Find(god).Hex, god + " başka yerde");
                form.ShowRooms(room);
                Check(form.CurrentScreen is InvestigationScreen, room + " açılmadı");
            }
            else
            {
                form.ShowLocation(WorldLocationCatalog.FindAt(s.Map.Get(s.CurrentHex)!)!);
                var town = (RegionalScreen)form.CurrentScreen!;
                Click(god == "aharon" ? "Firuze tapınağı" : "Kılavuz tapınağı");
                town.FinishApproach();
            }
            string door = room == "" ? FaithDoor.InTemple(god == "aharon" ? "amber" : "port").Name : Faith.Find(god).Object;
            var target = form.CurrentScreen!.ButtonsForQa.Single(x => x.Text == door);
            if (picture != "")
            {
                form.CurrentScreen.ClickForQa(5, 5);
                target.Selected = true;
                shot(picture + "-kapi");
                target.Selected = false;
            }
            target.OnClick();
            return form.CurrentScreen as FaithScreen ?? throw new InvalidOperationException(god + " tapınağı açılmadı: " + form.CurrentScreen);
        }

        // Fareyle: basılan yer gerçekten o düğmedir ve boş yere tıklamak tek söz geçirir.
        void Mouse(string text)
        {
            var screen = form.CurrentScreen!;
            var button = screen.ButtonsForQa.Single(x => x.Text == text);
            var at = screen.OnWindowForQa(new(button.Bounds.X + button.Bounds.Width / 2, button.Bounds.Y + button.Bounds.Height / 2));
            Thread.Sleep(260);
            screen.ClickForQa(at.X, at.Y);
        }

        // ---- 1. Sekiz ibadet, her seçimiyle ----
        (string God, string[][] Ways)[] rites =
        [
            ("aharon", [["Kervanın kefesi", "BÖYLE KALSIN"], ["Kervanın kefesi", "Kervanın kefesi", "Kervanın kefesi", "Mahallenin kefesi", "BÖYLE KALSIN"], ["BÖYLE KALSIN"]]),
            ("nymera", [["“Yolcu Lyra.”", "Yanında kal", "Yanında kal", "Yanında kal"], ["beklemiyorum", "Yanında kal", "Kalk"], ["“Seni bekliyorum", "Kalk"]]),
            ("tharok", [["BÖYLE BIRAK"], ["*", "*", "BÖYLE BIRAK"], ["*", "BÖYLE BIRAK"]]),
            ("sylvaera", [["Toprak"], ["Armut"], ["Oyuğun ağzı"]]),
            ("vaelith", [["Haritada duran"], ["Bir soru yaz"]]),
            ("morveth", [["fısılda"], ["Hiçbir şey"]]),
            ("eryndra", [["Sandıklı tayfa", "Şallı kadın", "Uyuyan çocuk", "arkadaş"], ["Uyuyan çocuk", "Şallı kadın", "Sandıklı tayfa", "çıkarmak"], ["Şallı kadın", "Uyuyan çocuk", "Sandıklı tayfa", "yanına otur"]]),
            ("chronar", [["bir yolcu nefes", "Kum saatini çevir"], ["altın çizgiler", "Kum saatini çevir"]])
        ];
        // Çığdan sonra çan kulesinde Osmund yalnızdır.
        {
            var s = Start("prologue:survivor-saved");
            s.Story.SetFlag("post:ending", "avalanche");
            Enter(s, "chronar", "");
            Listen("chronar-cig-varis");
            shot("chronar-cig-sahne");
            if (Page().ButtonsForQa.Any(x => x.Text == Faith.Find("chronar").Other.Name)) throw new InvalidOperationException("Edrik öldükten sonra tapınakta duruyor.");
        }
        foreach (var (god, ways) in rites)
            for (int way = 0; way < ways.Length; way++)
            {
                var s = Start("prologue:survivor-saved");
                if (god == "tharok" && way > 0) ItemCatalog.GiveStartingKit(s.Player, s.StorySlotId);
                string name = $"{god}-{way}";
                int hour = s.TotalHours;
                Enter(s, god, way == 0 ? god : "");
                Listen(way == 0 ? name + "-varis" : "");
                if (way == 0)
                {
                    shot(name + "-sahne");
                    foreach (string person in new[] { Faith.Find(god).Keeper.Name, Faith.Find(god).Other.Name })
                    {
                        int lines = Faith.Talks(s, god, person == Faith.Find(god).Other.Name).Length;
                        if (Page().ButtonsForQa.All(x => x.Text != person)) continue;
                        for (int i = 0; i < lines; i++) { Page().PressForQa(person); shot($"{god}-soz-{person.Split(' ')[^1]}-{i}"); Listen(); }
                    }
                }
                Page().PressForQa(Faith.Find(god).Object);
                Listen(way == 0 ? name + "-ibadet" : "");
                for (int step = 0; step < ways[way].Length; step++)
                {
                    Page().TicksForQa(24);
                    shot($"{name}-adim{step}");
                    Page().PressForQa(ways[way][step] == "*" ? Faith.Arm(s) : ways[way][step]);
                    // Eryndra’da son kişi de kayınca yabancı gelir.
                    Listen(way == 0 || god == "morveth" ? $"{name}-adim{step}-soz" : "");
                }
                Check(Faith.LastRite(s, god) != "" && !Faith.CanRite(s, god) && Faith.Calm(s), name + " yazılmadı");
                Check(s.TotalHours - hour == (god == "nymera" ? new[] { 3, 1, 0 }[way] : 0), name + " saati");
                Page().TicksForQa(30);
                shot(name + "-son");
                Page().PressForQa(Faith.Find(god).Object);
                Listen();
                Click("ÇIK");
                Check(form.CurrentScreen is not FaithPage, god + " tapınağından çıkılmadı");
                // Üç gün sonra dönünce geçen seferin izi görülür.
                s.AdvanceHours(72);
                Enter(s, god);
                shot(name + "-donus");
                Listen();
                shot(name + "-donus-sahne");
                if (god == "chronar")
                {
                    Page().PressForQa("Kum saati");
                    Listen();
                    shot(name + "-soru");
                    var quiz = Faith.Quiz(s)!.Value;
                    Page().PressForQa((way == 0) == quiz.True ? "Böyleydi" : "Yanlış yazmışsın");
                    shot(name + "-cevap");
                    Listen();
                }
                else if (god == "sylvaera") Check(Faith.Sprouted(s) == (way == 0), "Filiz");
            }

        // ---- 2. Her davranışın iki yorumu ve söz sayfası ----
        {
            var s = Start();
            foreach (var god in Faith.All)
            {
                Enter(s, god.Id);
                Listen();
                Page().PressForQa("BİR ŞEY ANLAT");
                Check(Page().TextForQa.Contains(god.Looks), god.Id + " bakışını söylemedi");
                shot("anlat-bos-" + god.Id);
                Listen();
                bool first = true;
                foreach (var deed in Faith.Deeds.Where(x => x.For(god.Id) is not null))
                {
                    ((FaithScreen)form.CurrentScreen!).ReadForQa(deed);
                    if (first) Listen("anlat-" + god.Id); else Listen();
                    if (first) shot("anlat-" + god.Id + "-soz");
                    first = false;
                }
                foreach (string line in new[] { god.Sign, god.Unbound, god.Elsewhere, god.Schooled, god.DebtLine, god.LaborDone })
                {
                    ((FaithScreen)form.CurrentScreen!).SayForQa(line);
                    Application.DoEvents();
                    shot("metin");
                }
                form.ShowMap();
            }
            Check(Faith.Current(s) == "" && Faith.Vow(s) is null, "Okumak söz verdirdi");
        }

        // Çok şey yaşamış oyuncunun listesi sayfalanır.
        {
            var s = Start("prologue:survivor-saved", "flour:bread", "flour:sponsor", "lamp:proof", "mine:bed", "kok:warned");
            s.Story.SetFlag("ford:end", "repair");
            s.Story.SetFlag("waystone:sun:mode", "share");
            s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Burn);
            s.Story.SetFlag(FathersHouse.Ending, FathersHouse.Both);
            Enter(s, "aharon");
            Listen();
            Page().PressForQa("BİR ŞEY ANLAT");
            shot("liste-uzun-0");
            Page().PressForQa("Başka bir şey");
            shot("liste-uzun-1");
            var clock = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 20; i++) form.CurrentScreen!.Refresh();
            long temple = clock.ElapsedMilliseconds / 20;
            s.Flags["faith:dream"] = "ship";
            form.ShowMap();
            clock.Restart();
            for (int i = 0; i < 20; i++) form.CurrentScreen!.Refresh();
            File.WriteAllText(Path.Combine(form.Saves.SaveDirectory, "..", "cizim-suresi.txt"), $"Tapınak {temple} ms, düş {clock.ElapsedMilliseconds / 20} ms");
        }

        // ---- 3. Söz, karakter kaydı, günlük, tutulan söz ----
        {
            var s = Start("prologue:survivor-saved", "flour:bread", "flour:sponsor");
            Enter(s, "eryndra");
            Listen();
            Mouse("BİR ŞEY ANLAT");
            shot("soz-0-neyi");
            Page().PressForQa("Enkazdaki son yolcuyu");
            Thread.Sleep(260);
            string said = Page().TextForQa;
            form.CurrentScreen!.ClickForQa(400, 300);
            Check(Page().TextForQa != said, "Boş yere tıklamak sözü geçirmedi");
            Listen();
            shot("soz-1-teklif");
            Page().PressForQa("Söz verme");
            Listen();
            Check(Faith.Current(s) == "" && Faith.ToldTo(s, "caravan-saved") == "", "Vazgeçilen söz sayıldı");
            Page().PressForQa("BİR ŞEY ANLAT");
            Page().PressForQa("Enkazdaki son yolcuyu");
            Listen();
            Page().PressForQa("Söz ver");
            shot("soz-2-isaret");
            Listen();
            Check(Faith.Blessed(s, "eryndra") && Faith.ToldTo(s, "caravan-saved") == "eryndra", "Söz yazılmadı");
            shot("soz-3-sahne");
            Page().PressForQa("SÖZÜN");
            shot("soz-4-durum");
            Page().PressForQa("Geri");
            Click("ÇIK");
            form.ShowMap();
            form.ShowCharacterRecord();
            shot("kayit-karakter");
            ((CharacterRecordScreen)form.CurrentScreen!).ShowFaith();
            shot("kayit-inanc");
            form.ShowJournal();
            shot("gunluk-soz");
            // Aynı davranış başka tapınakta söze dönüşmez, ama oranın da bir diyeceği vardır.
            Enter(s, "nymera");
            Listen();
            Page().PressForQa("BİR ŞEY ANLAT");
            shot("soz-5-duyuldu");
            Page().PressForQa("Enkazdaki son yolcuyu");
            Listen();
            Check(Faith.Current(s) == "eryndra", "Dinlemek inanç değiştirdi");
            // Süre dolar, söz tutulmuş sayılır, haber haritada bir kez görünür.
            s.AdvanceHours(72);
            Check(Faith.Vow(s) is null && Faith.Kept(s, "eryndra") == 1 && Faith.Current(s) == "eryndra", "Tutulan söz");
            form.ShowMap();
            shot("harita-tutuldu");
            form.ShowMap();
            Check(Faith.TakeNews(s) == "", "Haber ikinci kez göründü");
            // Başka tanrıya geçiş: eski kutsama ve gölge kalmaz.
            Enter(s, "aharon");
            Listen("gecis");
            Page().PressForQa("BİR ŞEY ANLAT");
            Page().PressForQa("Unu hem köye");
            Listen();
            shot("soz-6-yeni");
            Page().PressForQa("Söz ver");
            Listen();
            Check(Faith.Current(s) == "aharon" && s.Player.Favor is { Stat: BackgroundStat.Charisma, Amount: 2 }, "Geçiş");
            Click("ÇIK");
            // Söz bozulur: gölge, günlük, kefaret.
            s.PlaceAt(StoryCatalog.Greenford);
            while (s.Hour != 12) s.AdvanceHours(1);
            var offer = ShopCatalog.Market.First(x => x.Id == "torch");
            for (int i = 0; i < 40 && s.Justice.Cases.Length == 0; i++) s.Justice.Commit(s.Justice.PlanTheft("greenford", LocationService.Market, offer), new FixedDiceRoller(20));
            Check(s.Justice.Cases.Length == 1, "Hırsızlık olmadı");
            s.AdvanceHours(1);
            Check(Faith.Owes(s, "aharon") && s.Player.Favor is { Amount: -1 }, "Bozulan söz");
            form.ShowMap();
            shot("harita-bozuldu");
            form.ShowCharacterRecord();
            shot("kayit-golge");
            ((CharacterRecordScreen)form.CurrentScreen!).ShowFaith();
            shot("kayit-inanc-golge");
            form.ShowJournal();
            shot("gunluk-kefaret");
            Enter(s, "aharon");
            Listen("borc");
            shot("borc-sahne");
            Page().PressForQa("KEFARETİNİ ÖDE");
            shot("borc-sayfa");
            int hour = s.TotalHours;
            Page().PressForQa("Aşağı mahalleye su taşı");
            Listen("borc-is");
            Check(!Faith.Owes(s, "aharon") && s.Player.Favor is null && s.TotalHours == hour + 4, "Kefaret");
            // Ağır davranış: önce emek, sonra söz.
            Page().PressForQa("BİR ŞEY ANLAT");
            shot("agir-liste");
            Page().PressForQa("hâlâ kimse bilmiyor");
            Listen();
            shot("agir-emek");
            Page().PressForQa("Aşağı mahalleye su taşı");
            Listen();
            Page().PressForQa("Söz ver");
            Listen();
            Check(Faith.Blessed(s, "aharon"), "Ağır davranıştan sonra söz");
            // Karakter kaydından bırakma iki basış ister.
            form.ShowCharacterRecord();
            ((CharacterRecordScreen)form.CurrentScreen!).ShowFaith();
            Click("İNANCIMI BIRAK");
            Check(Faith.Current(s) == "aharon", "Tek basış inancı bıraktı");
            shot("kayit-birak");
            Click("EMİNİM · KUTSAMA VE GÖLGE KALKAR");
            Check(Faith.Current(s) == "" && Faith.Vow(s) is null && s.Player.Favor is null && s.Justice.Cases.Length == 1, "Bırakma");
            shot("kayit-inancsiz");
            Click("KARAKTER");
        }

        // ---- 4. Kamp taşı, bütün düşler, baskın ve düş aynı gecede ----
        {
            HexCoordinate Wild(GameSession s) => s.Map.Tiles.Values.First(x => x.Biome == Biome.Plains && !x.IsForcedCombat && x.Region is null && WorldLocationCatalog.FindAt(x) is null && s.Living.TownAt(x.Coordinate) == "").Coordinate;
            var s = Start("prologue:survivor-saved");
            s.PlaceAt(Wild(s));
            s.Camp.Fire("small", new FixedDiceRoller(20));
            form.ShowCamp();
            ((CampScreen)form.CurrentScreen!).TickForQa(40);
            shot("kamp");
            Click("Adak taşı");
            shot("kamp-tas-inancsiz");
            Page().PressForQa("Taşı düzelt");
            shot("kamp-tas-duzeldi");
            Page().PressForQa("Bildiğin tapınakları");
            Listen("kamp-yerler");
            Page().PressForQa("Geri dön");
            foreach (var god in Faith.All)
            {
                s = Start("prologue:survivor-saved");
                s.PlaceAt(Wild(s));
                s.Flags["faith:god"] = god.Id;
                s.Flags["faith:vow"] = System.Text.Json.JsonSerializer.Serialize(new FaithVow(god.Id, "caravan-saved", s.TotalHours, s.TotalHours + 72, god.Count(s)));
                foreach (var known in Faith.All) Faith.Learn(s, known.Id);
                s.Camp.Fire("small", new FixedDiceRoller(20));
                form.ShowCamp();
                if (god.Id == "nymera") { ((CampScreen)form.CurrentScreen!).TickForQa(40); shot("kamp-inanan"); }
                Click("Adak taşı");
                shot("kamp-tas-" + god.Id);
                Page().PressForQa("Taşın yanına");
                shot("kamp-adak-" + god.Id);
                if (god.Id == "aharon") { Page().PressForQa("Bildiğin tapınakları"); Listen("kamp-bilinen"); }
                Page().PressForQa("Geri dön");
                Check(Faith.Due(s)?.God == god.Id, god.Id + " düşü sırada değil");
            }
            foreach (var dream in Faith.Dreams)
                foreach (string pick in dream.Choices.Select(x => x.Label).Append("Uyan"))
                {
                    s = Start("prologue:survivor-saved");
                    s.PlaceAt(Wild(s));
                    if (dream.God != "")
                    {
                        s.Flags["faith:god"] = dream.God;
                        s.Flags["faith:vow"] = System.Text.Json.JsonSerializer.Serialize(new FaithVow(dream.God, "caravan-saved", s.TotalHours, s.TotalHours + 72, Faith.Find(dream.God).Count(s)));
                    }
                    s.Flags["faith:dream"] = dream.Id;
                    form.ShowMap();
                    Check(form.CurrentScreen is FaithDreamScreen, dream.Id + " haritadan dönmedi");
                    bool first = pick == dream.Choices[0].Label;
                    Page().TicksForQa(20);
                    Listen(first ? "dus-" + dream.Id : "");
                    if (first) shot("dus-" + dream.Id + "-secim");
                    Page().PressForQa(pick);
                    Listen(pick == "Uyan" ? "" : $"dus-{dream.Id}-{dream.Choices.ToList().FindIndex(x => x.Label == pick)}");
                    Check(form.CurrentScreen is CampScreen && Faith.Dreaming(s) is null && s.Flags.ContainsKey("faith:dreamed:" + dream.Id), dream.Id + " kapanmadı");
                }
            // Gerçek bir gece: önce baskın, sonra düş. Kayıt düşün ortasında alınır, uyku ikinci kez işlemez.
            GameSession Evening(int seed)
            {
                s = Start("prologue:survivor-saved");
                s.PlaceAt(Wild(s));
                while (s.Hour != 21) s.AdvanceHours(1);
                s.Flags["social:seed"] = seed.ToString();
                s.Flags["faith:god"] = "sylvaera";
                s.Flags["faith:vow"] = System.Text.Json.JsonSerializer.Serialize(new FaithVow("tharok", "caravan-saved", s.TotalHours, s.TotalHours + 48, 0));
                Faith.Offer(s);
                s.Player.ReceiveDamage(6);
                return s;
            }
            int raid = Enumerable.Range(0, 600).First(seed => { var night = Evening(seed); night.Camp.Sleep("sleep"); return night.Camp.Night?.Event is "beast" or "outlaw"; });
            s = Evening(raid);
            form.ShowCamp();
            var camp = (CampScreen)form.CurrentScreen!;
            camp.OpenForQa("night");
            shot("gece-ipucu");
            camp.ChooseForQa("sleep");
            camp.ChooseForQa("start");
            camp.ContinueForQa();
            Check(form.CurrentScreen is CampScreen && s.Camp.Night?.Stage == CampStage.Event && Faith.Dreaming(s) is null, "Baskın düşten önce gelmedi");
            shot("gece-baskin");
            camp.TestDice = new FixedDiceRoller(20);
            camp.ChooseForQa(s.Camp.Night!.Event == "beast" ? "scare" : "talk");
            camp.ContinueForQa();
            int wake = s.TotalHours + s.Camp.Night!.Left;
            camp.ChooseForQa("resume");
            camp.ContinueForQa();
            Check(form.CurrentScreen is FaithDreamScreen && s.TotalHours == wake, "Baskından sonra düş gelmedi: " + form.CurrentScreen);
            shot("gece-dus");
            s = GameSession.FromSaveData(form.Saves.Load());
            form.UseSessionForQa(s);
            form.ShowMap();
            Check(form.CurrentScreen is FaithDreamScreen && s.TotalHours == wake, "Kayıttan aynı düşe dönülmedi");
            Listen();
            Page().PressForQa("Uyan");
            Listen();
            Check(form.CurrentScreen is CampScreen && s.TotalHours == wake && s.Camp.Night is null or { Stage: CampStage.Camp }, "Uyku ikinci kez işledi");
            form.ShowMap();
        }

        // ---- 5. Yol tapınağındaki nişler ve odalardaki izler ----
        {
            var s = Start();
            var town = s.Map.Tiles.Values.First(x => WorldLocationCatalog.FindAt(x) is TownLocation { LocationId: var id } && id.StartsWith("town-", StringComparison.Ordinal) && !x.IsLocked);
            s.PlaceAt(town.Coordinate);
            form.ShowMap();
            form.ShowLocation(WorldLocationCatalog.FindAt(town)!);
            var road = (RegionalScreen)form.CurrentScreen!;
            if (road.ButtonsForQa.FirstOrDefault(x => x.Text.StartsWith("Tapınak", StringComparison.Ordinal)) is { } door)
            {
                door.OnClick();
                road.FinishApproach();
                if (road.ButtonsForQa.FirstOrDefault(x => x.Text == "Tapınak") is { } inside) inside.OnClick();
            }
            else { Click("HİZMETLER"); Click("Tapınak"); }
            shot("yol-tapinagi");
            Click("Sekiz niş");
            shot("nis-bilinmeyen");
            Check(Faith.All.All(x => !Faith.Knows(s, x.Id)), "Nişler baştan biliniyor");
            foreach (var god in Faith.All)
            {
                Page().PressForQa(god.Name);
                Page().HandleKey(Keys.Enter);
                shot("nis-" + god.Id);
                Listen();
            }
            Check(Faith.All.All(x => Faith.Knows(s, x.Id)) && Faith.VisitCount(s) == 0, "Nişler öğretmedi");
            shot("nis-bilinen");
            form.ShowCharacterRecord();
            ((CharacterRecordScreen)form.CurrentScreen!).ShowFaith();
            shot("kayit-yerler");

            s = Start();
            foreach (var (room, point) in new[] { ("07-01", 2), ("05-17", 0), ("05-12", 1), ("08-01", 2), ("08-07", 2), ("08-13", 0), ("06-10", 0), ("05-14", 0) })
            {
                s.PlaceAt(RoomAtlas.Sites.Single(x => x.Rooms.Any(r => r.Id == room)).Hex);
                form.ShowMap();
                form.ShowRooms(room);
                var view = (InvestigationScreen)form.CurrentScreen!;
                view.HandleKey(Keys.D1 + point);
                int known = Faith.All.Count(x => Faith.Knows(s, x.Id));
                view.HandleKey(Keys.D1 + point);
                Check(Faith.All.Count(x => Faith.Knows(s, x.Id)) == known + 1, room + " tapınağı öğretmedi");
                shot("iz-" + room);
            }
        }

        // ---- 6. Hiç söz vermeyen oyuncu ----
        {
            var s = Start("prologue:survivor-saved");
            foreach (string god in new[] { "eryndra", "chronar", "morveth" })
            {
                Enter(s, god);
                Listen();
                Click("ÇIK");
                Enter(s, god);
                shot("inancsiz-" + god);
                Listen();
                Click("ÇIK");
            }
            Check(Faith.Current(s) == "" && Faith.Due(s)?.Id == "doors", "İnançsız oyuncunun düşü");
            form.ShowCharacterRecord();
            ((CharacterRecordScreen)form.CurrentScreen!).ShowFaith();
            shot("inancsiz-kayit");
        }

        // ---- 7. İnançtan önce yazılmış kayıt: nötr açılır, geçmiş karar bir kez anlatılır, finaller aynı kalır ----
        {
            var s = Start();
            foreach (var (stone, mode) in new[] { ("root", "cleanse"), ("sky", "protect"), ("sun", "share") }) s.Story.SetFlag(StoryFlags.WaystoneMode(stone), mode);
            foreach (string region in EndingRules.TrustRegions) s.Story.AddTrust(region, 2);
            Check(!s.Flags.Keys.Any(x => x.StartsWith("faith:", StringComparison.Ordinal)), "Yeni oyunda inanç bayrağı var");
            form.Autosave();
            form.OpenGame(form.Saves.Current);
            s = form.Session!;
            var endings = EndingRules.Available(s.Story).ToArray();
            Check(endings.Length == 4 && Faith.Current(s) == "" && s.Player.Favor is null, "Eski kayıt nötr açılmadı");
            Enter(s, "tharok");
            Listen();
            Page().PressForQa("BİR ŞEY ANLAT");
            shot("eski-kayit-anlat");
            Page().PressForQa("Gök Taşı’nı keşişlerle korudum");
            Listen();
            Page().PressForQa("Söz ver");
            Listen();
            Check(s.Player.Favor is { Stat: null, Amount: 1 } && endings.SequenceEqual(EndingRules.Available(s.Story)), "Söz finalleri değiştirdi");
            form.OpenGame(form.Saves.Current);
            s = form.Session!;
            Check(Faith.Blessed(s, "tharok") && s.Player.Favor is { Amount: 1 } && Faith.ToldTo(s, "sky-stone-guarded") == "tharok" && endings.SequenceEqual(EndingRules.Available(s.Story)), "Kayıttan sonra kutsama");
            Enter(s, "chronar");
            Listen();
            Page().PressForQa("BİR ŞEY ANLAT");
            Check(Page().RowsForQa.Any(x => x.Contains("Tharok duydu")), "Aynı davranış ikinci tapınakta sayılabilir görünüyor");
            shot("eski-kayit-duyuldu");
        }
    }
}
