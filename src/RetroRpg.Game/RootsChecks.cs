using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --roots: aynı kamerayla karardan önce ve sonra. Kalıcı veriye dokunmaz, kayıtlar QA klasörüne gider.
internal static class RootsChecks
{
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        GameSession Start(Action<GameSession>? change = null)
        {
            var s = fresh();
            s.Story.SetFlag("prologue:done");
            s.PlaceAt(RootsQuest.Village);
            change?.Invoke(s);
            form.UseSessionForQa(s);
            return s;
        }
        void Map(GameSession s, HexCoordinate focus, string name)
        {
            form.ShowMap();
            ((MapScreen)form.CurrentScreen!).FocusHex(focus);
            shot(name);
        }
        void Route(HexCoordinate target, string name)
        {
            ((MapScreen)form.CurrentScreen!).PreviewRouteForQa(target);
            shot(name);
        }
        void Town(GameSession s, HexCoordinate hex, string name, bool yard = false)
        {
            s.PlaceAt(hex);
            form.ShowLocation(WorldLocationCatalog.FindAt(s.Map.Get(hex)!)!);
            Check(form.CurrentScreen is RegionalScreen, name + " açılmadı");
            shot(name);
            if (!yard) return;
            form.CurrentScreen!.HandleKey(Keys.B);
            shot(name + "-yard");
        }
        void Choices(string id, string name)
        {
            form.ShowStory(StoryCatalog.Find(id)!);
            ((StorySceneScreen)form.CurrentScreen!).ShowChoiceForQa();
            shot(name);
        }
        void Play(GameSession s, string id, string choice, int roll = 12)
        {
            var story = StoryCatalog.Find(id)!;
            Check(story.CanTrigger(s), id + " beklemiyor");
            var pick = story.Choices.Single(c => c.Id == choice);
            StoryDirector.Begin(s, story);
            story.Resolve(s, pick, pick.Check is { } check ? new FixedDiceRoller(roll).RollD20(SkillCheckStoryEvent.CheckBonus(s, check)) : null);
            StoryDirector.Finish(s, story);
        }
        void Prepare(GameSession s, bool warned, bool boats, bool pictures)
        {
            void Step(string id, string choice)
            {
                if (pictures) Choices(id, "story-" + id);
                Play(s, id, choice);
            }
            Step("kok-lot", "take");
            foreach (string c in new[] { "groove", "shirt", "rope" }) Play(s, "kok-tracks", c);
            Step("kok-tracks", "follow");
            Step("kok-house", "down");
            Step("kok-boots", "take");
            Step("kok-order", StoryCatalog.Find("kok-order")!.Choices[0].Id);
            Step("kok-model", StoryCatalog.Find("kok-model")!.Choices[0].Id);
            Step("kok-seyra", "hear");
            if (warned) Play(s, "kok-prepare", "warn");
            if (boats) Play(s, "kok-prepare", "boats");
            Step("kok-prepare", "grove");
            Step("kok-elarion", "learn");
            Play(s, "kok-grove", "sample");
            Step("kok-grove", "copy");
            Step("kok-copy", "border");
            Play(s, "kok-grove", "back");
            Play(s, "kok-prepare", "decide");
            if (pictures) Choices("kok-choice", "story-kok-choice");
        }

        var before = Start();
        Map(before, RootsQuest.Village, "map-0-before");
        Route(StoryCatalog.Greenford, "map-0-route");
        Town(before, RootsQuest.Village, "town-0-before", true);
        Town(before, StoryCatalog.Redburg, "redburg-0-before");

        foreach (var (name, ending, warned) in new[] { ("burn-warned", "burn", true), ("burn-lost", "burn", false), ("boats", "boats", false), ("forget", "forget", true) })
        {
            var s = Start();
            Prepare(s, warned, false, name == "burn-warned");
            Play(s, "kok-choice", ending);
            Choices("kok-sure-" + ending, name + "-1-preview");
            ((StorySceneScreen)form.CurrentScreen!).ShowResultForQa(0, 12);
            StoryDirector.Finish(s, StoryCatalog.Find("kok-sure-" + ending)!);
            shot(name + "-2-after");
            Check(RootsQuest.Result(s) == ending, name + " sonucu");
            if (ending == "boats") { Choices("kok-rescue", name + "-3-rescue"); Play(s, "kok-rescue", "row"); }
            string last = ending switch { "burn" => warned ? "kok-burn-walk" : "kok-burn-lost", "boats" => "kok-camp", _ => "kok-silence" };
            Choices(last, name + "-4-scene");
            Play(s, last, "go");
            Map(s, RootsQuest.Village, name + "-5-map");
            Route(StoryCatalog.Greenford, name + "-6-route");
            if (ending == "burn" && warned)
            {
                var lane = RoadNetwork.World.Route(RoadSection.SupplyBoat);
                foreach (int id in RoadNetwork.World.FindPath(s.RoadNode, lane[60], s.Map).Skip(1)) Check(s.StepOnRoad(id), "Kayık adımı");
                Map(s, RootsQuest.Village, name + "-7-boat");
                Check(s.Camp.OnWater,"Erzak kayığı rotası");
                form.ShowCamp();
                shot(name+"-7b-boat-camp");
                s.PlaceAt(RootsQuest.Village);
            }
            Town(s, RootsQuest.Village, name + "-8-town", true);
            s.PlaceAt(RootsQuest.Village);
            form.ShowJournal();
            shot(name + "-9-journal");
            Choices("kok-fen-" + ending, name + "-A-fen");
            s.AdvanceHours(WorldChanges.MarchHours);
            if (ending == "burn")
            {
                Town(s, StoryCatalog.Redburg, name + "-B-redburg");
                Choices(warned ? "kok-exiles" : "kok-notices", name + "-C-redburg");
                Map(s, StoryCatalog.Redburg, name + "-D-redburg-map");
            }
            s.Story.MarkCompleted("tower-prison");
            Choices(RootsQuest.TowerReply(s),name+"-E-vaelor");
        }

        var ash = FrontierRegion.All.Single(r => r.Id == "ash-highlands").Center;
        var frost = FrontierRegion.All.Single(r => r.Id == "frostpine-pass").Center;
        void Other(string name, HexCoordinate focus, Action<GameSession> change)
        {
            var s = Start(x => { x.PlaceAt(focus); change(x); });
            Map(s, focus, "other-" + name);
        }
        Other("ash-before", ash, _ => { });
        Other("ash-spill", ash, s => s.Story.SetFlag("ash:ending", "spill"));
        Other("ash-victory", ash, s => s.Story.SetFlag("ash:ending", "victory"));
        Other("weir-before", BellQuest.Pier, _ => { });
        Other("weir-drained", BellQuest.Pier, s => s.Story.SetFlag("bell:drained"));
        Other("frost-before", frost, _ => { });
        Other("frost-winter", frost, s => { s.Flags["living:living-unclosed-pass:outcome"] = "winter-depot"; s.Flags["living:living-unclosed-pass:finished"] = s.TotalHours.ToString(); });
        Other("frost-night", frost, s => { s.Flags["living:living-unclosed-pass:outcome"] = "bell-hour"; while (s.Hour != 21) s.AdvanceHours(1); });
        Other("ford-before", BirchFord.Bridge, _ => { });
        Other("ford-patch", BirchFord.Bridge, s => s.Story.SetFlag("ford:end", "patch"));
        Other("ford-repair", BirchFord.Bridge, s => s.Story.SetFlag("ford:end", "repair"));
    }
}
