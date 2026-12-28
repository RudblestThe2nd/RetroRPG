using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --echoes: gizli hikâyelerin tamamını ekrandan oynar. Erken gelen oyuncu, arşive giremeyen oyuncu,
// yarım bırakılan sahne, yanlış bağ, kroki, müzik kutusu, Elenor’un kararı, ejderhalar ve iki yan görev.
internal static class EchoChecks
{
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Yankı: " + reason); }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        GameSession Start(string source)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            if (source != "") s.Story.Flags["archive:source"] = source;
            form.UseSessionForQa(s);
            form.ShowMap();
            return s;
        }
        InvestigationScreen Enter(GameSession s, string room)
        {
            s.PlaceAt(RoomAtlas.Sites.Single(x => x.Rooms.Any(r => r.Id == room)).Hex);
            form.ShowMap();
            form.ShowRooms(room);
            Check(form.CurrentScreen is InvestigationScreen { RoomId: var id } && id == room, room + " açılmadı");
            return (InvestigationScreen)form.CurrentScreen!;
        }
        void Look(InvestigationScreen screen, string point) => screen.HandleKey(Keys.D1 + Array.FindIndex(RoomAtlas.Get(screen.RoomId!).Points, x => x.Name == point));
        void Press(string text)
        {
            var button = form.CurrentScreen!.ButtonsForQa.FirstOrDefault(x => x.Text == text);
            Check(button is not null, $"{form.CurrentScreen!.GetType().Name} ekranında “{text}” yok: " + string.Join(", ", form.CurrentScreen.ButtonsForQa.Select(x => x.Text)));
            button!.OnClick();
        }
        bool Shows(string text) => form.CurrentScreen!.ButtonsForQa.Any(x => x.Text == text);
        string RoomOf(GameSession s, Clue clue) => clue.Spots[s.Story.Flags["archive:source"] == "archive" ? 0 : ^1].Room;
        // Sahneyi sonuna kadar oynar. Her sayfanın resmini alır, oyunlu anları klavyeyle bitirir.
        void Listen(int number, bool pictures)
        {
            var screen = (EchoScreen)form.CurrentScreen!;
            int before = -1;
            for (int guard = 0; !screen.StateForQa.Ended; guard++)
            {
                Check(guard < 400, $"Y{number:00} sayfa {screen.StateForQa.Page} geçilemiyor");
                // Uzun süre dokunulmayan sayfada yeni söz belirmez, her basış yalnız bir söz getirir.
                screen.AdvanceForQa(70);
                if (screen.MoreForQa) { screen.HandleKey(Keys.Enter); continue; }
                var state = screen.StateForQa;
                var play = Echoes.Find(number).Pages[state.Page].Play;
                if (pictures && state.Page != before) shot($"y{number:00}-{state.Page:00}");
                before = state.Page;
                if (!state.Waits) { screen.HandleKey(Keys.Enter); continue; }
                if (play == EchoPlay.Flame)
                {
                    screen.CoverForQa(true);
                    screen.AdvanceForQa(30);
                    if (pictures) shot($"y{number:00}-{state.Page:00}-avuc");
                    screen.AdvanceForQa(40);
                }
                else if (play == EchoPlay.Tune)
                {
                    screen.AdvanceForQa(90);
                    screen.PluckForQa(3);
                    screen.AdvanceForQa(90);
                    if (pictures) shot($"y{number:00}-{state.Page:00}-yanlis");
                    Check(screen.StateForQa.Waits, "Yanlış nota ezgiyi bitirdi");
                    screen.HandleKey(Keys.D1);
                    screen.AdvanceForQa(90);
                    if (pictures) shot($"y{number:00}-{state.Page:00}-tamam");
                }
                else
                {
                    screen.HandleKey(Keys.Enter);
                    if (pictures && guard % 5 == 2) shot($"y{number:00}-{state.Page:00}-{guard:00}");
                }
            }
            if (pictures) shot($"y{number:00}-gunluk");
        }

        // Yeni oyun Kızıl Gece ile açılır, yarıda kapanırsa aynı sayfadan sürer, sonra kervan gelir.
        form.StartGame(fresh());
        Check(form.CurrentScreen is EchoScreen && !Shows("DEFTER"), "Açılış oynamadı");
        var first = (EchoScreen)form.CurrentScreen!;
        Check(Echoes.Opening.Pages.Length == 212, "Eksik açılış");
        first.AdvanceForQa(100);
        Check(first.StateForQa.Page == 0, "Açılış kendiliğinden ilerledi");
        shot("y01-00");
        first.HandleKey(Keys.Right);
        first.HandleKey(Keys.Left);
        Check(first.StateForQa.Page == 0, "Önceki kareye dönülemedi");
        for (int i = 0; i < 3; i++) first.HandleKey(Keys.Enter);
        Check(first.StateForQa.Page == 3, "Her basış tek kare ilerletmeli");
        form.Autosave();
        form.OpenGame(form.Saves.Current);
        Check(form.CurrentScreen is EchoScreen { StateForQa.Page: 3 }, "Açılış kaldığı yerden sürmedi");
        Listen(1, true);
        form.CurrentScreen!.HandleKey(Keys.Enter);
        Check(form.CurrentScreen is StorySceneScreen && form.Session!.Story.ActiveNodeId == StoryCatalog.PrologueId, "Kervan gelmedi");

        // Erken gelen oyuncu: hiçbir yer adı, iz ya da düğme görünmez.
        var s = Start("");
        Enter(s, "09-01");
        shot("00-mezarlik-erken");
        Check(!Shows("DEFTER") && !Shows("KROKİYİ IŞIĞA TUT"), "Defter erken göründü");
        Look((InvestigationScreen)form.CurrentScreen!, "Dördüncü taş");
        Check(!Echoes.Found(s.Story).Any(), "Mezarlıkta erken iz bulundu");
        foreach (string hidden in new[] { "01-04", "03-10", "03-11", "03-12" }) Check(!RoomAtlas.Get(hidden).Open(s.Story), hidden + " erken açık");
        form.ShowJournal();
        Check(!Shows("İZLER"), "Günlükte erken defter");

        foreach (string source in new[] { "archive", "officer" })
        {
            bool main = source == "archive";
            s = Start(source);
            foreach (var echo in Echoes.All)
            {
                if (echo.Number == 5) Stone(s, 1);
                if (echo.Number == 7) Stone(s, 2);
                if (echo.Number == 10)
                {
                    // Kroki: önce yanlış uzaklık, sonra doğru hiza.
                    Enter(s, "09-01");
                    Press("KROKİYİ IŞIĞA TUT");
                    var peaks = (PeaksScreen)form.CurrentScreen!;
                    if (main) shot("y09-kroki-0");
                    peaks.PlaceForQa(1, 0, 0);
                    Check(!peaks.SolvedForQa, "Yanlış uzaklık kabul edildi");
                    peaks.PlaceForQa(2, 60, -30);
                    if (main) shot("y09-kroki-1");
                    peaks.PlaceForQa(2, 5, -4);
                    Check(peaks.SolvedForQa && Echoes.PathOpen(s.Story), "Tepeler hizalanmadı");
                    for (int i = 0; i < 12; i++) { Application.DoEvents(); Thread.Sleep(20); }
                    if (main) shot("y09-kroki-2");
                    peaks.HandleKey(Keys.Enter);
                    Check(form.CurrentScreen is MapScreen, "Harita açılmadı");
                    if (main) shot("y09-harita");
                    Look(Enter(s, "03-11"), "Çadır eteği");
                    if (main) shot("y10-magara");
                }
                foreach (string id in new[] { echo.First, echo.Second })
                {
                    if (Echoes.Has(s.Story, id)) continue;
                    var clue = Echoes.Find(id);
                    var room = Enter(s, RoomOf(s, clue));
                    Look(room, clue.Spots.Single(x => x.Room == room.RoomId).Point);
                    Check(Echoes.Has(s.Story, id), id + " deftere girmedi");
                    if (main) shot($"y{echo.Number:00}-iz-{id}");
                }
                // İki iz de bulundu: defter odadan açılır.
                Press("DEFTER");
                var book = (EvidenceScreen)form.CurrentScreen!;
                Check(book.ShowsForQa(echo.First) && book.ShowsForQa(echo.Second), $"Y{echo.Number:00} izleri aynı sayfada değil");
                if (echo.Number == 3 && main)
                {
                    book.PickForQa("sefer-haritasi");
                    book.PickForQa("isim-levhasi");
                    book.SettleForQa();
                    shot("defter-yanlis");
                    Check(!Shows("YANKIYI DİNLE"), "Yanlış bağ yankı açtı");
                    book.PickForQa("sefer-haritasi");
                    book.PickForQa("sefer-haritasi");
                }
                book.PickForQa(echo.First);
                book.PickForQa(echo.Second);
                book.SettleForQa();
                if (main) shot($"y{echo.Number:00}-ip");
                Press("YANKIYI DİNLE");
                if (echo.Number == 4)
                {
                    // Ortada bırakılan sahne kayıttan sonra aynı sayfadan sürer.
                    var half = (EchoScreen)form.CurrentScreen!;
                    for (int i = 0; i < 2; i++) { half.AdvanceForQa(70); half.HandleKey(Keys.Enter); }
                    Check(half.StateForQa.Page == 2, "Sayfa ilerlemedi");
                    half.HandleKey(Keys.Escape);
                    Check(form.CurrentScreen is EvidenceScreen && !Echoes.Heard(s.Story, 4), "Yarım sahne sayıldı");
                    s = GameSession.FromSaveData(form.Saves.Load());
                    form.UseSessionForQa(s);
                    form.ShowMap();
                    form.ShowJournal();
                    if (main) shot("gunluk-izler");
                    Press("İZLER");
                    Press("YANKIYA DÖN");
                    Check(((EchoScreen)form.CurrentScreen!).StateForQa.Page == 2, "Kaldığı yerden sürmedi");
                }
                if (main) Listen(echo.Number, true);
                else Press("GEÇ");
                Check(Echoes.Heard(s.Story, echo.Number), $"Y{echo.Number:00} yazılmadı");
                form.CurrentScreen!.HandleKey(Keys.Enter);
                if (echo.Number == 11) break;
                Check(form.CurrentScreen is EvidenceScreen, "Deftere dönülmedi");
                form.CurrentScreen!.HandleKey(Keys.Escape);
                Check(echo.Number == 4 ? form.CurrentScreen is JournalScreen : form.CurrentScreen is InvestigationScreen, "Defterin açıldığı yere dönülmedi");
            }
            // Ressamın yanındayken karar hemen gelir.
            Check(form.CurrentScreen is StorySceneScreen && s.Story.ActiveNodeId == "echo-painter", "Elenor konuşmadı");
            if (main) { ((StorySceneScreen)form.CurrentScreen!).ShowChoiceForQa(); shot("y11-karar"); }
            Finish(form, s, main ? "whole" : "silent");
            Check(s.Story.TrustIn("Elenor") == (main ? 25 : 0), "Elenor güveni");
            if (!main) continue;
            Look(Enter(s, "03-13"), "Alçak tabure");
            shot("y11-okul-sonra");
        }

        // Tekrar izlemek ne iz ne satır ekler.
        s = Start("archive");
        foreach (var clue in Echoes.Clues) s.Story.SetFlag("echo:clue:" + clue.Id);
        foreach (var echo in Echoes.All) s.Story.SetFlag("echo:heard:" + echo.Number);
        form.ShowJournal();
        Press("İZLER");
        var full = (EvidenceScreen)form.CurrentScreen!;
        for (int page = 0; page < full.PagesForQa; page++) { full.OpenForQa(EvidenceTab.Clues, page); shot("defter-izler-" + page); }
        full.OpenForQa(EvidenceTab.Echoes);
        for (int page = 0; page < full.PagesForQa; page++) { full.OpenForQa(EvidenceTab.Echoes, page); shot("defter-yankilar-" + page); }
        full.OpenForQa(EvidenceTab.Echoes);
        int flags = s.Story.Flags.Count;
        Press("YENİDEN İZLE");
        Listen(2, false);
        form.CurrentScreen!.HandleKey(Keys.Enter);
        Check(s.Story.Flags.Count == flags && form.CurrentScreen is EvidenceScreen, "Tekrar izlemek bir şey ekledi");

        RunDragons(form, Start, Enter, Look, Press, shot);
    }

    private static void RunDragons(MainGameForm form, Func<string, GameSession> start, Func<GameSession, string, InvestigationScreen> enter,
        Action<InvestigationScreen, string> look, Action<string> press, Action<string> shot)
    {
        var s = start("archive");
        s.Player.Gold = 43;
        // Söylenti, harita, karşılaşma.
        foreach (string id in new[] { "seralyth", "kharzeth", "vhorag" })
        {
            var rumor = Dragons.Rumors.Single(x => x.Dragon == id);
            look(enter(s, rumor.Room), rumor.Point);
            shot("ejder-soylenti-" + id);
        }
        press("DEFTER");
        ((EvidenceScreen)form.CurrentScreen!).OpenForQa(EvidenceTab.Dragons);
        shot("ejder-defter-0");
        s.Story.SetFlag(RootsQuest.Ending, RootsQuest.Forget);
        foreach (var hex in new[] { Dragons.PeakHex, Dragons.CraterHex, Dragons.GroveHex })
        {
            form.ShowMap();
            ((MapScreen)form.CurrentScreen!).PreviewObjective(hex);
            shot($"ejder-harita-{hex.Q}-{hex.R}");
        }
        // Bütün gizli olayların seçim ve sonuç ekranları.
        var stories = StoryCatalog.All.Where(x => x.Id.StartsWith("dragon-") || x.Id.StartsWith("verse-") || x.Id.StartsWith("house-") || x.Id == "echo-painter").ToArray();
        foreach (var story in stories.Where(x => x is not CombatStoryEvent))
            for (int i = 0; i < story.Choices.Count; i++)
            {
                s = start("archive");
                s.Player.Gold = 43;
                if (story.Id == "dragon-seralyth-kin")
                {
                    var data = s.ToSaveData();
                    s = GameSession.FromSaveData(data with { Character = data.Character with { RaceId = "dragonborn" } });
                    form.UseSessionForQa(s);
                }
                Prepare(s, story.Id);
                Check(story.CanTrigger(s), story.Id + " açılmadı");
                form.ShowStory(story);
                var screen = (StorySceneScreen)form.CurrentScreen!;
                screen.ShowChoiceForQa();
                if (i == 0) shot("olay-" + story.Id);
                if (!story.Choices[i].IsAvailable(s)) continue;
                screen.ChooseForQa(i);
                for (int step = 0; step < 60 && screen.StateForQa.Phase == StoryScenePhase.Rolling; step++) screen.HandleKey(Keys.Enter);
                if (form.CurrentScreen == screen && screen.StateForQa.Phase == StoryScenePhase.Result) shot($"olay-{story.Id}-{story.Choices[i].Id}");
            }
        s = start("archive");
        s.Story.SetFlag("dragon:kharzeth:fight");
        s.PlaceAt(Dragons.CraterHex);
        form.ShowStory(StoryCatalog.Find("dragon-kharzeth-battle")!);
        shot("ejder-kharzeth-savas");
        // Altı sayfa.
        s = start("archive");
        foreach (var dragon in Dragons.All) s.Story.SetFlag("dragon:met:" + dragon.Id);
        form.ShowJournal();
        press("İZLER");
        ((EvidenceScreen)form.CurrentScreen!).OpenForQa(EvidenceTab.Dragons);
        shot("ejder-defter-1");
    }

    // Olayı kendi koşuluna getiren en kısa durum.
    private static void Prepare(GameSession s, string id)
    {
        void Flag(string key, string value = "1") => s.Story.SetFlag(key, value);
        foreach (var rumor in Dragons.Rumors.Where(x => x.Dragon != "azrathor")) Dragons.Hear(s, rumor);
        if (id == "echo-painter") foreach (var echo in Echoes.All) Flag("echo:heard:" + echo.Number);
        if (id == "dragon-seralyth-count") Flag("dragon:seralyth:count");
        if (id == "dragon-seralyth-four") Flag("dragon:seralyth:child");
        if (id.StartsWith("dragon-vhorag-purse-")) { Flag("dragon:vhorag:doubt"); while (s.Day % 3 != id[^1] - '0') s.AdvanceHours(24); }
        if (id == "dragon-kharzeth-voices") Flag("dragon:kharzeth:won");
        if (id.StartsWith("dragon-elarion-")) Flag(RootsQuest.Ending, id["dragon-elarion-".Length..]);
        if (id == "house-door-known") Flag("echo:heard:4");
        if (id is "house-talk" or "house-verdict")
        {
            s.Story.Quest(FathersHouse.Key).CompleteObjective("look");
            Flag("house:ask:zhara");
            if (id == "house-verdict") { Flag("house:ask:ithriel"); Flag("house:ready"); }
        }
        if (id is "house-reason" or "house-pay")
        {
            s.Story.Quest(FathersHouse.Key).CompleteObjective("look");
            Flag("house:ready");
            Flag("house:verdict", FathersHouse.Both);
            if (id == "house-pay") Flag(FathersHouse.Ending, FathersHouse.Both);
        }
        if (id == "house-fire") { Flag(FathersHouse.Ending, FathersHouse.Burnt); Flag("house:loss"); }
        if (id == "house-visit") { Flag(FathersHouse.Ending, FathersHouse.Both); Flag("house:bed"); }
        if (!id.StartsWith("verse-") || id == "verse-captain") return;
        var quest = s.Story.Quest(ThirdVerse.Key);
        quest.Start();
        if (id == "verse-learn") return;
        quest.CompleteObjective("verses");
        if (id == "verse-sing-2") Flag("verse:sung", "wave");
        if (id == "verse-sing-3") Flag("verse:sung", "rope");
        if (id == "verse-overboard") Flag("verse:tobin", "sea");
        if (id.StartsWith("verse-sing") || id == "verse-overboard") return;
        quest.CompleteObjective("night");
        Flag("verse:chart");
        Flag("verse:slip");
        if (id == "verse-count") return;
        quest.CompleteObjective("count");
        if (id == "verse-verdict") { Flag("verse:ready"); Flag("verse:ask:brennar"); Flag("verse:ask:sorrel"); }
        if (id is "verse-knocks" or "verse-pay" or "verse-deck") { Flag(ThirdVerse.Ending, ThirdVerse.Chest); Flag("verse:day", "0"); Flag("verse:bed"); }
        if (id is "verse-knocks" or "verse-deck") quest.Complete();
    }

    private static void Stone(GameSession s, int count)
    {
        foreach (var quest in s.Story.Quests.Values.OfType<WaystoneQuest>().Take(count)) { quest.Start(); quest.Complete(); }
        if (count >= 2) s.Story.MarkCompleted("broken-archive-message");
    }

    private static void Finish(MainGameForm form, GameSession s, string choice)
    {
        var screen = (StorySceneScreen)form.CurrentScreen!;
        screen.ShowChoiceForQa();
        screen.ChooseForQa(StoryCatalog.Find(s.Story.ActiveNodeId!)!.Choices.ToList().FindIndex(x => x.Id == choice));
        for (int i = 0; i < 10 && form.CurrentScreen == screen; i++) screen.HandleKey(Keys.Enter);
        Check(form.CurrentScreen is MapScreen, "Karardan sonra harita açılmadı");
    }
}
