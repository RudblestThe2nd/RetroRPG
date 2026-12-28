using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;
using J = System.Text.Json.JsonElement;
using System.Text.Json;

namespace RetroRpg.Tests;

internal static partial class Program
{
    // Doğrulama gerçek dosya kümesini kullanır. Kodda zaten gömülü bir önceki sürüm gözden kaçmasın.
    private static void AuditLiving()
    {
        string path = Path.Combine("Content", "LivingWorld");
        var files = Directory.GetFiles(path, "*.json").Select(File.ReadAllText).ToArray();
        var db = new LivingCatalog(files);
        HashSet<string> errors = [];
        var people = ResidentData.All.Select(x => x.Person.NpcId).Concat(db.People.Keys).ToHashSet();
        var enemies = EnemyCatalog.Load(Path.Combine("Content", "definitions", "enemies-v1.json")).Enemies
            .Select(x => x.Id).Concat(db.Enemies.Keys).ToHashSet();
        var news = NewsCatalog.Events.Keys.Concat(db.News.Select(x => x.Id())).ToHashSet();
        var products = ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).Select(x => x.Id).ToHashSet();
        var items = products.Concat(db.Quests.Values.SelectMany(q => q.List("questItems")).Select(x => x.Id())).ToHashSet();
        void Check(bool ok, string context) { if (!ok) errors.Add(context); }
        void Walk(J j, string owner)
        {
            if (j.ValueKind == JsonValueKind.Array) { foreach (var child in j.EnumerateArray()) Walk(child, owner); return; }
            if (j.ValueKind != JsonValueKind.Object) return;
            foreach (var p in j.EnumerateObject())
            {
                if (p.Value.ValueKind == JsonValueKind.String)
                {
                    string id = p.Value.GetString()!;
                    Check(p.Name switch
                    {
                        "npcId" or "atNpcId" or "ownerNpcId" or "toNpcId" or "fromNpcId" or "fallbackNpcId" => people.Contains(id),
                        "placeId" => db.Towns.ContainsKey(id) || db.Places.ContainsKey(id),
                        "settlementKey" or "anchorSettlementKey" or "linkedMarketKey" => db.Towns.ContainsKey(id),
                        "dialogueId" or "lateDialogueId" => db.Dialogues.ContainsKey(id),
                        "conflictId" => db.Conflicts.ContainsKey(id),
                        "questId" or "linkedQuestId" => db.Quests.ContainsKey(id),
                        "shareId" => db.Shares.ContainsKey(id),
                        "itemId" => items.Contains(id),
                        "newsId" => news.Contains(id),
                        "audienceId" => db.Audiences.ContainsKey(id),
                        "priceCategory" => db.Categories.ContainsKey(id),
                        "bossId" => enemies.Contains(id),
                        "eventId" => db.Events.ContainsKey(id) || news.Contains(id),
                        _ => true
                    }, $"{owner} {p.Name} {id}");
                }
                if (p.Value.ValueKind == JsonValueKind.Array)
                    foreach (var part in p.Value.EnumerateArray().Where(a => a.ValueKind == JsonValueKind.String))
                    {
                        string id = part.GetString()!;
                        Check(p.Name switch
                        {
                            "enemyIds" => enemies.Contains(id),
                            "npcIds" or "partyNpcIds" => people.Contains(id),
                            "settlementKeys" => db.Towns.ContainsKey(id),
                            "linkedQuestIds" or "questIds" => db.Quests.ContainsKey(id),
                            "offerIds" => products.Contains(id) || id == "inn-room",
                            "linkedNewsIds" => news.Contains(id),
                            _ => true
                        }, $"{owner} {p.Name} {id}");
                    }
                Walk(p.Value, owner);
            }
            if (j.Str("type") == "changeNpcBond")
                Check(NewsCatalog.Bonds.ContainsKey((j.Str("fromNpcId"), j.Str("toNpcId"))), owner + " ilişki " + j.Id());
            if (j.Str("type") == "endWorldEvent")
                Check(db.Events.GetValueOrDefault(j.Str("eventId")).Find("endings", j.Str("endingId")).Exists(), owner + " bitiş " + j.Id());
            if (j.Str("type") == "scheduleEffects")
                Check(j.Num("afterHours") > 0 && !j.List("effects").Any(x => x.Str("type") == "scheduleEffects"), owner + " zamanlama");
            if (j.At("gold").Exists()) Check(j.Num("gold") >= 0, owner + " ödeme");
        }
        foreach (string json in files)
        {
            var root = JsonSerializer.Deserialize<J>(json);
            foreach (var prop in root.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Array))
                foreach (var item in prop.Value.EnumerateArray()) Walk(item, item.Id());
        }
        foreach (var q in db.Quests.Values)
        {
            var reached = new HashSet<string> { q.Str("firstStageId") };
            HashSet<string> exits = [];
            for (int i = 0; i < q.List("stages").Count(); i++)
                foreach (var stage in q.List("stages"))
                    foreach (var opt in stage.List("options"))
                        foreach (var step in new[] { opt.At("success"), opt.At("failure") }.Where(x => x.Exists()))
                        {
                            if (reached.Contains(stage.Id())) reached.Add(step.Str("nextStageId"));
                            if (step.Str("outcomeId") != "" || exits.Contains(step.Str("nextStageId"))) exits.Add(stage.Id());
                        }
            foreach (var stage in q.List("stages"))
                Check(reached.Contains(stage.Id()) && exits.Contains(stage.Id()), q.Id() + " ulaşılmaz/çıkışsız " + stage.Id());
            foreach (var o in q.List("outcomes"))
                Check(o.List("effects").Where(x => x.Str("type") == "changeGold").Sum(x => x.Num("amount")) <= (q.Str("size") == "major" ? 60 : 25), q.Id() + " ödül");
        }
        foreach (var d in db.Dialogues.Values)
        {
            Check(!d.List("entries").Last().List("when").Any(), d.Id() + " diyalog girişi");
            foreach (var entry in d.List("entries")) Check(d.Find("nodes", entry.Str("nodeId")).Exists(), d.Id() + " giriş");
            foreach (var choice in d.List("nodes").SelectMany(n => n.List("choices")))
                if (choice.Str("action") == "none") Check(d.Find("nodes", choice.Str("nextNodeId")).Exists(), d.Id() + " geçiş");
        }
        Console.WriteLine($"LivingWorld: {db.QuestCount} görev, {db.Events.Count} olay, {db.Conflicts.Count} anlaşmazlık, {db.Dialogues.Count} konuşma, {db.News.Count} haber");
        Assert(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }
}
