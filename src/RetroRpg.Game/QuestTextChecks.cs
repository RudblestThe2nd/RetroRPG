using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// Görev yazılarının ekran denetimi. İlanı okur, erteler, kabul eder, günlüğü ve rotayı açar, bölgeye varır.
// Her sayfa iki yazı biçiminde çizilir. Sığmayan yazı text-overflow.log dosyasına düşer.
internal static class QuestTextChecks
{
    private static readonly (string Notice, string Quest, HexCoordinate Site, string Arrival)[] Board =
    [
        (BellQuest.Offer, BellQuest.Key, BellQuest.Mill, "bell-chair"),
        ("mine-notice", SlateMines.Shift, SlateMines.Entrance, "mine-arrival"),
        ("ash-letter", AshHighlands.Main, AshHighlands.Bank, "ash-ferry"),
        ("post-notice", GlacierMonastery.Main, GlacierMonastery.Gate, "post-arrival"),
        ("pine-notice", FrostpinePass.Main, FrostpinePass.Ridge, "pine-arrival"),
        ("lamp-notice", LanternSpur.Main, LanternSpur.Gate, "lamp-arrival"),
        ("ford-notice", BirchFord.Main, BirchFord.Bridge, "ford-arrival")
    ];

    private static void Require(bool ok, string what)
    {
        if (!ok) throw new InvalidOperationException(what);
    }

    internal static GameSession Fresh()
    {
        var s = new GameSession(new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("elf"), ClassCatalog.FindSubclass("champion"),
            BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats()));
        s.Story.MarkCompleted(StoryCatalog.PrologueId);
        s.Story.Remember(RememberedPerson.From(s.Player.Background));
        return s;
    }

    public static void Run(MainGameForm form, Action<string> capture, string folder, string part)
    {
        CombatAudio.SuppressPlayback = true;
        try
        {
            foreach (bool reading in new[] { false, true })
            {
                UiTheme.ReadingMode = reading;
                string prefix = reading ? "okuma-" : "piksel-";
                if (part == "--quest-notices")
                    foreach (var row in Board) Notice(form, capture, row.Notice, row.Quest, row.Site, row.Arrival, prefix);
                if (part == "--quest-scenes") { Scenes(form, capture, prefix); ResultPictures(form, capture, prefix); Journals(form, capture, prefix); Pairs(form, capture, prefix); }
                if (part == "--quest-local") Local(form, capture, prefix);
                if (part == "--quest-lines") Lines(form, capture, folder, prefix);
            }
            UiTheme.ReadingMode = false;
            if (part == "--quest-local")
            {
                PlayLocal(form, capture);
                form.ShowCharacterCreation();
                foreach (var race in RaceCatalog.All)
                foreach (var gender in Enum.GetValues<Gender>())
                {
                    ((CharacterCreationScreen)form.CurrentScreen!).PortraitsForQa(race,gender);
                    capture($"portraits-{race.Id}-{gender.ToString().ToLowerInvariant()}");
                }
            }
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(folder, "failure.log"), ex.ToString());
            Environment.ExitCode = 1;
        }
        finally { UiTheme.ReadingMode = false; }
    }

    // Okundu → ertele → yeniden aç → kabul et → günlük → rota → varış.
    private static void Notice(MainGameForm form, Action<string> capture, string id, string questId, HexCoordinate site, string arrival, string prefix)
    {
        var s = Fresh();
        form.UseSessionForQa(s);
        var village = new VillageLocation("greenford", "Yeşilgeçit");
        var inn = new Inn(s, "greenford");
        string name = prefix + id;
        int gold = s.Player.Gold;

        form.ShowInn(village, true);
        var b = InnArt.Area(id);
        var board = (InnScreen)form.CurrentScreen!;
        board.PointerForQa(b.X + 20, b.Y + 30, false);
        capture(name + "-1-onizleme");
        void Open()
        {
            ((InnScreen)form.CurrentScreen!).PointerForQa(b.X + 20, b.Y + 30, true);
            if (form.CurrentScreen is StoryReelScreen) form.CurrentScreen.HandleKey(Keys.Escape);
            Require(form.CurrentScreen is NoticeScreen, id + ": kâğıt açılmadı.");
        }
        Open();
        capture(name + "-2-ilan");
        for (int i = 0; i < 4; i++) form.CurrentScreen!.HandleKey(Keys.Enter);
        Require(form.CurrentScreen is NoticeScreen { TakenForQa: false }, id + ": Enter kabul etti.");
        form.CurrentScreen!.HandleKey(Keys.Escape);
        Require(form.CurrentScreen is InnScreen && inn.WasRead(id) && s.Story.Quest(questId).Status == QuestStatus.NotStarted && s.Player.Gold == gold, id + ": erteleme bir şey değiştirdi.");
        s = GameSession.FromSaveData(form.Saves.Load());
        form.UseSessionForQa(s);
        inn = new Inn(s, "greenford");
        Require(inn.WasRead(id) && inn.AvailableNotices().Any(n => n.Id == id), id + ": okundu işareti kayıtta kayboldu.");

        form.ShowInn(village, true);
        Open();
        form.CurrentScreen!.HandleKey(Keys.Right);
        capture(name + "-3-karar");
        form.CurrentScreen.HandleKey(Keys.Enter);
        capture(name + "-4-kabul");
        form.CurrentScreen.HandleKey(Keys.Enter);
        Require(form.CurrentScreen is InnScreen && s.Story.IsActive(questId) && inn.AvailableNotices().All(n => n.Id != id) && s.Player.Gold == gold, id + ": kabul sonrası pano yanlış.");
        s = GameSession.FromSaveData(form.Saves.Load());
        form.UseSessionForQa(s);
        Require(s.Story.IsActive(questId), id + ": kabul kayda yazılmadı.");

        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(JournalFilter.Active, 0);
        capture(name + "-5-gunluk");
        form.CurrentScreen.HandleKey(Keys.Enter);
        Require(form.CurrentScreen is MapScreen, id + ": rota açılmadı.");
        capture(name + "-6-rota");

        s.PlaceAt(site);
        var first = StoryDirector.EventOnStep(s, site, true);
        Require(first?.Id == arrival, $"{id}: varışta {arrival} yerine {first?.Id} geldi.");
        form.ShowStory(first!);
        if (form.CurrentScreen is StoryReelScreen) form.CurrentScreen.HandleKey(Keys.Escape);
        var scene = (StorySceneScreen)form.CurrentScreen!;
        if (first!.Scene.AnimatedSheet) scene.FilmTickForQa(FlourCartFilm.LastTick);
        for (int page = 0; page <= first.Details.Count; page++)
        {
            capture($"{name}-7-varis-{page + 1}");
            if (page < first.Details.Count) scene.HandleKey(Keys.Enter);
        }
        scene.ShowResultForQa(0, 20);
        capture(name + "-8-ilk-eylem");
        s.Story.MarkCompleted(first.Id);
        s.Story.ActiveNodeId = null;
        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(JournalFilter.Active, 0);
        capture(name + "-9-gunluk-varinca");
    }

    private static void Draw(MainGameForm form, string name)
    {
        UiTheme.ScreenName = name;
        form.CurrentScreen!.DrawCanvasForQa();
    }

    // Yan görev olaylarının her sayfası ve her sonucu çizilir, taşan yazı aranır. Sonuçlar ayrı oturumda uygulanır.
    private static void Scenes(MainGameForm form, Action<string> capture, string prefix)
    {
        string[] heads = ["bell-", "mine-", "ash-", "post-", "pine-", "lamp-", "ford-", "flour-", "kok-", "verse-", "house-", "names-", "patrol-", "corrupted-", "erased-"];
        foreach (var story in StoryCatalog.All.Where(e => heads.Any(h => e.Id.StartsWith(h))))
        {
            if (story is CombatStoryEvent or MirrorBoard or SledRun or PostDesk or AshRoutes or AshGates or MineBells || story.Notice != null || story.Choices.Count == 0) continue;
            var s = Fresh();
            s.Player.Gold = 30;
            foreach (var (key, value) in new[] { ("ash:ending", "loop"), ("post:ending", "sign"), ("pine:end", "launch"), ("lamp:end", "lift"), ("ford:end", "repair") })
                s.Story.SetFlag(key, value);
            form.UseSessionForQa(s);
            form.ShowStory(story);
            if (form.CurrentScreen is StoryReelScreen) form.CurrentScreen.HandleKey(Keys.Escape);
            var scene = (StorySceneScreen)form.CurrentScreen!;
            if (story.Scene.AnimatedSheet) scene.FilmTickForQa(FlourCartFilm.LastTick);
            for (int page = 0; page <= story.Details.Count; page++)
            {
                if (page < story.Details.Count) scene.HandleKey(page == 0 ? Keys.None : Keys.Enter);
                else scene.ShowChoiceForQa();
                Draw(form, $"{prefix}{story.Id}-{page + 1}");
                if (prefix == "piksel-") capture($"olay-{story.Id}-{page + 1}");
            }
            for (int i = 0; i < story.Choices.Count; i++)
                foreach (string text in new[] { story.Choices[i].SuccessText, story.Choices[i].FailureText })
                {
                    using var bitmap = new Bitmap(800, 800);
                    using var g = Graphics.FromImage(bitmap);
                    UiTheme.ScreenName = $"{prefix}{story.Id}-sonuc-{story.Choices[i].Id}";
                    UiTheme.DrawWrappedFit(g, StoryText.Format(s, text), UiTheme.Body, UiTheme.Small, UiTheme.Text, new(56, 574, 688, 118));
                }
        }
    }

    private static void ResultPictures(MainGameForm form, Action<string> capture, string prefix)
    {
        foreach (var story in StoryCatalog.All)
        foreach (var choice in story.Choices)
        foreach (bool success in new[] { true, false })
        {
            string? path = success ? choice.SuccessImage : choice.FailureImage;
            if (path is null) continue;
            var s = Fresh();
            foreach (string flag in new[] { "lamp:frame", "lamp:proof", "lamp:eggs", "pine:strong", "bell:drawing" })
                s.Story.SetFlag(flag);
            s.Story.SetFlag("pine:track", string.Concat(SledRun.Gates));
            form.UseSessionForQa(s);
            form.ShowStory(story);
            if (form.CurrentScreen is StoryReelScreen) form.CurrentScreen.HandleKey(Keys.Escape);
            var scene = (StorySceneScreen)form.CurrentScreen!;
            int index = story.Choices.Where(c => c.IsShown(s)).ToList().IndexOf(choice);
            Require(index >= 0, story.Id + "/" + choice.Id);
            scene.ShowResultForQa(index, success ? 20 : 1);
            Require(scene.ResultImage == path, path);
            string name = "sonuc-" + Path.GetFileNameWithoutExtension(path);
            Draw(form, prefix + name);
            if (prefix == "piksel-") capture(name);
        }
    }

    // Her yan görevin her hedefi ve bitişi günlükte okunur.
    private static void Journals(MainGameForm form, Action<string> capture, string prefix)
    {
        foreach (var quest in StoryCatalog.CreateQuests().Where(q => q is SideQuest))
        {
            var s = Fresh();
            form.UseSessionForQa(s);
            var live = s.Story.Quest(quest.Id);
            live.Start();
            int step = 0;
            while (live.ActiveObjective is { } goal && step++ < 6)
            {
                Show(form, JournalFilter.Active, $"{prefix}gunluk-{quest.Id}-{step}");
                if (prefix == "piksel-") capture($"gunluk-{quest.Id}-{step}");
                live.CompleteObjective(goal.Id);
            }
        }
    }

    // Köylüler arasındaki 17 barıştırma işi. Hedef, kiminle ve ne için konuşulacağını söyler.
    private static void Pairs(MainGameForm form, Action<string> capture, string prefix)
    {
        foreach (var pair in Partnership.All.Values)
        {
            var s = Fresh();
            form.UseSessionForQa(s);
            s.Flags["living:" + pair.Id + ":status"] = "active";
            Require(s.Living.JournalQuests().Single(q => q.Id == pair.Id).ActiveObjective!.Text == pair.Goal && pair.Goal.Length > 40, pair.Id + ": hedef yok.");
            Show(form, JournalFilter.Active, prefix + pair.Id);
            if (prefix == "piksel-") capture("gunluk-" + pair.Id);
        }
    }

    private static void Show(MainGameForm form, JournalFilter filter, string name)
    {
        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(filter, 0);
        Draw(form, name);
    }

    // 40 yerel görev: teklif konuşması, her aşamanın sahnesi, günlükteki hedefi ve bütün sonuçları.
    private static void Local(MainGameForm form, Action<string> capture, string prefix)
    {
        JsonElement Read(string file, string list) => JsonDocument.Parse(File.ReadAllText(Path.Combine(form.GameDesignRoot, "Content/LivingWorld", file))).RootElement.GetProperty(list);
        var dialogues = Read("07-DIALOGUES.json", "dialogues").EnumerateArray().ToDictionary(d => d.GetProperty("id").GetString()!);
        foreach (var q in Read("03-DYNAMIC_QUESTS.json", "quests").EnumerateArray())
        {
            string id = q.GetProperty("id").GetString()!, title = q.GetProperty("title").GetString()!, town = q.GetProperty("settlementKey").GetString()!;
            string name = id["living-".Length..], key = "living:" + id + ":";
            var talk = dialogues[id + "-open"];
            string npc = talk.GetProperty("npcId").GetString()!;
            var s = Fresh();
            s.Player.Gold = 30;
            form.UseSessionForQa(s);

            // İşin bağlı olduğu dünya olayı sürüyormuş gibi açılır, yoksa teklif geri çekilir.
            foreach (var when in q.GetProperty("start").GetProperty("when").EnumerateArray().Where(w => w.GetProperty("kind").GetString() == "worldEventActive"))
            {
                string world = "living:" + when.GetProperty("eventId").GetString() + ":";
                s.Flags[world + "status"] = "active";
                s.Flags[world + "start"] = s.TotalHours.ToString();
                s.Flags[world + "stage"] = when.GetProperty("stageId").GetString()!;
            }
            foreach (var node in talk.GetProperty("nodes").EnumerateArray())
            {
                s.Flags[key + "status"] = "offered";
                string n = node.GetProperty("id").GetString()!;
                Topic(form, town, new LocalTopic(id, title, node.GetProperty("text").GetString()!, n, id + "-open"), npc, $"{prefix}{name}-teklif-{n}");
                if (n != "detail") continue;
                Require(s.Living.Choices(new LocalTopic(id, title, "", n, id + "-open"), town, npc).Any(c => c.Label.EndsWith("işi üstlen")), id + ": teklif üstlenilemiyor.");
                if (prefix == "piksel-") capture($"yerel-{name}-1-teklif");
            }

            s.Flags[key + "status"] = "active";
            int index = 0;
            foreach (var stage in q.GetProperty("stages").EnumerateArray())
            {
                s.Flags[key + "status"] = "active";    // Olayı süren işlerde saat, sahte kaydı kapatabilir.
                s.Flags[key + "stage"] = stage.GetProperty("id").GetString()!;
                s.Flags[key + "journal"] = stage.GetProperty("journalText").GetString()!;
                Show(form, JournalFilter.Active, $"{prefix}{name}-gunluk-{++index}");
                Require(s.Living.JournalQuests().Single(x => x.Id == id).ActiveObjective!.Text.StartsWith(stage.GetProperty("goalText").GetString()!), id + ": günlük hedefi yanlış.");
                if (prefix == "piksel-") capture($"yerel-{name}-2-gunluk-{index}");
                string who = stage.GetProperty("npcId").GetString() ?? "";
                bool local = ResidentData.All.Any(d => d.Person.NpcId == who);
                Topic(form, local ? ResidentData.All.Single(d => d.Person.NpcId == who).Person.Settlement : town,
                    new LocalTopic(id, title, stage.GetProperty("journalText").GetString()!), local ? who : "", $"{prefix}{name}-sahne-{index}");
                if (prefix == "piksel-" && who.StartsWith("living-npc-"))
                    capture($"portrait-{who}-{index}");
                if (prefix == "piksel-" && form.CurrentScreen is ResidentsScreen { PictureForQa: { Length: >0 } picture })
                    capture("art-"+picture);
            }
            foreach (var end in q.GetProperty("outcomes").EnumerateArray())
            {
                s.Flags[key + "status"] = end.GetProperty("result").GetString() is "success" or "partial" ? "completed" : "failed";
                s.Flags[key + "outcome"] = end.GetProperty("id").GetString()!;
                Show(form, JournalFilter.Finished, $"{prefix}{name}-sonuc-{end.GetProperty("id").GetString()}");
                Require(s.Living.JournalQuests().Single(x => x.Id == id).Note == end.GetProperty("journalText").GetString(), id + ": sonuç notu yanlış.");
                if (id is "living-under-the-patch" or "living-muddy-feet")
                {
                    form.ShowResidents(town);
                    var scene=(ResidentsScreen)form.CurrentScreen!;
                    scene.TopicForQa(new LocalTopic("",title,end.GetProperty("journalText").GetString()!),"",id);
                    var result=s.Flags[key+"outcome"];
                    Require((scene.PictureForQa!="") == (result is "bridge-fell" or "dike-broke" or "bed-saved"),id+": yanlış sonuç görseli");
                    if(prefix=="piksel-" && scene.PictureForQa!="" && result!="bed-saved") capture("art-"+scene.PictureForQa);
                }
            }
            if (prefix == "piksel-") capture($"yerel-{name}-3-son");
        }
    }

    // Yerel görevlerin, anlaşmazlıkların ve barıştırma işlerinin bütün seçenek ve sonuç yazıları.
    private static void Lines(MainGameForm form, Action<string> capture, string folder, string prefix)
    {
        List<string> small = [];
        using var canvas = new Bitmap(16, 16);
        using var g = Graphics.FromImage(canvas);
        using var format = new StringFormat(StringFormat.GenericTypographic);
        var s = Fresh();
        form.UseSessionForQa(s);
        void Line(string name, string text, string npc = "", params string[] rows)
        {
            var area = npc == "" ? new Size(652, 108) : new Size(535, 118);
            if (g.MeasureString(text, UiTheme.Readable(UiTheme.Small), area.Width, format).Height > area.Height + 2) small.Add(name + " · " + text.Length + " · " + text);
            form.ShowResidents(npc == "" ? "windmill" : ResidentData.All.Single(d => d.Person.NpcId == npc).Person.Settlement);
            ((ResidentsScreen)form.CurrentScreen!).LinesForQa(text, npc, rows);
            Draw(form, prefix + name);
        }
        string Person(JsonElement x, string key) => x.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String && ResidentData.All.Any(d => d.Person.NpcId == v.GetString()) ? v.GetString()! : "";
        JsonElement Read(string file, string list) => JsonDocument.Parse(File.ReadAllText(Path.Combine(form.GameDesignRoot, "Content/LivingWorld", file))).RootElement.GetProperty(list);
        string Label(JsonElement x)
        {
            string label = x.GetProperty("label").GetString()!;
            if (x.GetProperty("cost") is { ValueKind: JsonValueKind.Object } cost) label += $" · {cost.GetProperty("gold").GetInt32()} altın";
            return x.GetProperty("check") is { ValueKind: JsonValueKind.Object } check ? $"{WorldEncounter.CheckName(check.GetProperty("stat").GetString()!)} {check.GetProperty("dc").GetInt32()}+ · {label}" : label;
        }
        void Results(string name, JsonElement x)
        {
            foreach (string end in new[] { "success", "failure" })
                if (x.GetProperty(end) is { ValueKind: JsonValueKind.Object } branch)
                    Line($"{name}-{x.GetProperty("id").GetString()}-{end}", (x.GetProperty("check").ValueKind == JsonValueKind.Object ? "Dayanıklılık · Zar 12 + 4 = 16, gereken 12 · Başarısız\n" : "") + branch.GetProperty("text").GetString());
        }
        foreach (var d in Read("07-DIALOGUES.json", "dialogues").EnumerateArray())
            foreach (var node in d.GetProperty("nodes").EnumerateArray())
                Line(d.GetProperty("id").GetString()! + "-" + node.GetProperty("id").GetString(), node.GetProperty("text").GetString()!, "",
                    [.. node.GetProperty("choices").EnumerateArray().Select(c => c.GetProperty("text").GetString() + (c.GetProperty("action").GetString() == "acceptQuest" ? " · işi üstlen" : ""))]);
        foreach (var q in Read("03-DYNAMIC_QUESTS.json", "quests").EnumerateArray())
            foreach (var stage in q.GetProperty("stages").EnumerateArray())
            {
                string name = q.GetProperty("id").GetString()!["living-".Length..] + "-" + stage.GetProperty("id").GetString();
                Line(name, stage.GetProperty("journalText").GetString()!, "", [.. stage.GetProperty("options").EnumerateArray().Select(Label)]);
                if (prefix == "piksel-") capture("satir-" + name);
                foreach (var option in stage.GetProperty("options").EnumerateArray()) Results(name, option);
            }
        foreach (var c in Read("05-SOCIAL_CONFLICTS.json", "conflicts").EnumerateArray())
        {
            string name = c.GetProperty("id").GetString()!["living-".Length..];
            foreach (var p in c.GetProperty("positions").EnumerateArray())
                Line(name + "-" + p.GetProperty("npcId").GetString(), p.GetProperty("says").GetString()!, "", [.. c.GetProperty("choices").EnumerateArray().Select(Label)]);
            foreach (var option in c.GetProperty("choices").EnumerateArray()) Results(name, option);
        }
        foreach (var r in Read("12-NEWS.json", "reactions").EnumerateArray()) Line(r.GetProperty("id").GetString()!, r.GetProperty("text").GetString()!, Person(r, "npcId"));
        foreach (var p in Partnership.All.Values)
        {
            foreach (var (key, text) in new[] { ("offer", p.Offer), ("daily", p.DailyAsk) }) Line(p.Town + "-" + key, text, p.A);
            foreach (var (key, text) in new[] { ("peace", p.Peace), ("funded", p.Funded), ("coerced", p.Coerced), ("resisted", p.Resisted) }) Line(p.Town + "-" + key, text, p.B);
            Line(p.Town + "-reply", p.Reply, p.B, "İkna 12+ · " + p.Reconcile, "6 altın · " + p.Pay, "Gözdağı 15+ · " + p.Threaten);
            if (prefix == "piksel-") capture("satir-ortak-" + p.Town);
        }
        File.WriteAllLines(Path.Combine(folder, prefix + "kucuk-yazi.txt"), small);
    }

    private static void Topic(MainGameForm form, string town, LocalTopic topic, string npc, string name)
    {
        form.ShowResidents(town);
        ((ResidentsScreen)form.CurrentScreen!).TopicForQa(topic, npc);
        Draw(form, name);
    }

    // Bir yerel görev düğmelerden, teklif koşulu doğal oluşunca oynanır.
    private static void PlayLocal(MainGameForm form, Action<string> capture)
    {
        const string id = "living-twelve-days-horse";
        var s = Fresh();
        form.UseSessionForQa(s);
        for (int i = 0; i < 20 && !s.Living.Topics("windmill", "windmill-yerli").Any(t => t.Id == id); i++) s.AdvanceHours(12);
        while (s.Hour is < 9 or > 15) s.AdvanceHours(1);
        form.ShowResidents("windmill");
        ResidentsScreen Screen() => (ResidentsScreen)form.CurrentScreen!;
        void Row(string text, string shot) { Screen().RowForQa(text); capture("oyna-" + shot); }
        Row("Toran", "1-toran");
        Row("YEREL İŞLER", "2-isler");
        Row("On İki Gündür", "3-acilis");
        Require(s.Living.Status(id) == "offered", "Konuşma açılınca iş başladı.");
        Row("Kimi bekliyor", "4-teklif");
        Row("işi üstlen", "5-kabul");
        Require(s.Living.Status(id) == "active", "Yerel iş üstlenilemedi.");
        s = GameSession.FromSaveData(form.Saves.Load());
        form.UseSessionForQa(s);
        Require(s.Living.JournalQuests().Single(q => q.Id == id).ActiveObjective!.Text.Contains("Toran"), "Kayıttan sonra hedef kayboldu.");
        Show(form, JournalFilter.Active, "oyna-gunluk");
        capture("oyna-6-gunluk");

        // Görev savaşından sonra sonuç metni ve sıradaki adım okunur.
        s.Flags["living:" + id + ":stage"] = "fold";
        s.Flags["living:" + id + ":visit"] = "living-place-dry-fold";
        LocalBattle? fight = null;
        s.Living.Choose(s.Living.Topics("windmill", "").Single(t => t.Id == id), "windmill", "", "wild-dogs", new DiceRoller(new Random(1)), true, f => { fight = f; return true; });
        fight!.Resolve(true);
        form.LeaveLocalBattle(fight);
        Require(form.CurrentScreen is ResidentsScreen, "Savaştan sonra sonuç açılmadı.");
        capture("oyna-7-savas-sonrasi");
        Row("Günlük:", "8-siradaki");
        form.LeaveLocalBattle(null);
        Require(form.CurrentScreen is MapScreen, "Görevsiz savaş haritaya dönmedi.");
    }
}
