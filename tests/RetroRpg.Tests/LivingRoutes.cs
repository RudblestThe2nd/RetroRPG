using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    // 40 yerel görevi seçenek seçenek oynar. En az denenmiş dal öne alınır, her sonuca varılması ve hiçbir yolda takılınmaması beklenir.
    private static void LivingRoutes()
    {
        var db = LivingCatalog.Default;
        Dictionary<string, int> used = [];
        List<string> problems = [];
        foreach (var q in db.Quests.Values)
        {
            string id = q.Id(), key = "living:" + id + ":", town = q.Str("settlementKey");
            HashSet<string> ends = [];
            string[] wanted = [.. q.List("outcomes").Where(o => o.Str("result") is not ("abandoned" or "expired")).Select(o => o.Id())];
            for (int walk = 0; walk < 90 && ends.Count < wanted.Length || walk < 12; walk++)
            {
                var s = PrologueDoneSession();
                s.Player.Gold = 200;
                foreach (string item in new[] { "ration", "antidote", "healing-potion" })
                    for (int i = 0; i < 6; i++) s.Player.Inventory.Add(ShopCatalog.Market.Single(x => x.Id == item).CreateItem());
                // Yalnız sırrı ya da haberi bilenin görebildiği seçenekler de sırayla açılır.
                if (walk % 2 == 1)
                    foreach (string memory in new[] { "hanci:memory:kup-mektup", "hanci:memory:kup-sirri", "citadel-yerli:memory:cep-sirri", "ash-yerli:memory:ikiz-sirri", "aqueduct-yerli:memory:armut-sirri" })
                        s.Story.SetFlag("npc:" + memory);
                var w = s.Living;
                foreach (var when in q.At("start").List("when").Where(x => x.Str("kind") == "worldEventActive"))
                {
                    string world = "living:" + when.Str("eventId") + ":";
                    s.Flags[world + "status"] = "active";
                    s.Flags[world + "start"] = s.TotalHours.ToString();
                    s.Flags[world + "stage"] = when.Str("stageId");
                }
                // Buhar işi, defter anlaşmazlığı açıkken alınır.
                if (q.At("start").List("when").Any(x => x.Str("kind") == "conflictStatus")) { s.AdvanceHours(144); w.Tick(town); }
                var topic = new LocalTopic(id, "", "");
                int gold = 0, steps = 0;
                // Her adım, oyuncu o adımın yerindeymiş gibi oynanır.
                void Play(string choice, int die, Func<LocalBattle, bool>? battle)
                {
                    (string where, string who) = (town, "");
                    if (w.Status(id) == "active")
                    {
                        var at = q.Find("stages", s.Flags[key + "stage"]);
                        (where, who) = (at.Str("placeId"), at.Str("npcId"));
                        if (db.People.ContainsKey(who)) who = "";
                        if (db.Places.TryGetValue(where, out var remote))
                        {
                            (where, who) = (remote.Str("anchorSettlementKey"), "");
                            s.Flags[key + "visit"] = at.Str("placeId");
                        }
                    }
                    var here = w.Topics(where, who).FirstOrDefault(t => t.Id == id);
                    if (here == null) { problems.Add($"{id}/{s.Flags.GetValueOrDefault(key + "stage")} konusu {where}/{who} içinde yok"); s.Flags[key + "status"] = "failed"; return; }
                    var after = w.Choose(here, where, who, choice, new FixedDiceRoller(die), true, battle);
                    // Biten görev, ne kazandırdığını sonuç ekranında söyler.
                    if (after.Id == "" && w.Status(id) != "active" && !after.Title.StartsWith("Görev ")) problems.Add($"{id}/{w.Outcome(id)} sonuç başlığı yok");
                }
                s.Flags[key + "status"] = "active";
                s.Flags[key + "start"] = s.TotalHours.ToString();
                foreach (var c in q.List("counters")) s.Flags["living:counter:" + c.Id()] = c.Num("start").ToString();
                s.Flags[key + "stage"] = q.Str("firstStageId");
                while (w.Status(id) == "active" && steps++ < 30)
                {
                    string stage = s.Flags[key + "stage"];
                    var open = w.Choices(topic, town, "").Where(c => c.Reason == "").ToArray();
                    if (open.Length == 0) { problems.Add($"{id}/{stage} çıkışsız"); break; }
                    string Branch(LocalChoice c, bool pass) => $"{id}/{stage}/{c.Id}/{pass}";
                    var pick = open.OrderBy(c => used.GetValueOrDefault(Branch(c, true)) + used.GetValueOrDefault(Branch(c, false))).ThenBy(c => (c.Id.Length * 7 + walk * 13) % 11).First();
                    bool passed = used.GetValueOrDefault(Branch(pick, true)) <= used.GetValueOrDefault(Branch(pick, false));
                    used[Branch(pick, passed)] = used.GetValueOrDefault(Branch(pick, passed)) + 1;
                    gold = s.Player.Gold;
                    s.Player.Heal(50);
                    LocalBattle? fight = null;
                    Play(pick.Id, passed ? 20 : 1, f => { fight = f; return true; });
                    fight?.Resolve(passed);
                    if (fight != null && fight.After?.Text is not { Length: > 20 }) problems.Add($"{id}/{stage}/{pick.Id} savaş sonucu okunmuyor");
                }
                if (steps >= 30) problems.Add($"{id} dönüp duruyor: {s.Flags[key + "stage"]}");
                if (w.Outcome(id) != "") ends.Add(w.Outcome(id));
                if (s.Player.Gold - gold > 66) problems.Add($"{id}/{w.Outcome(id)} fazla altın {s.Player.Gold - gold}");
            }
            foreach (string end in wanted.Except(ends)) problems.Add($"{id}/{end} sonucuna ulaşılamadı");
        }
        Assert(problems.Count == 0, string.Join(Environment.NewLine, problems.Distinct()));
        Console.WriteLine($"Yerel görev yolları: {used.Count} dal denendi");
    }
}
