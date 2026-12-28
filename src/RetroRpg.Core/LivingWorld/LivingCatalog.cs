using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

internal static class WorldJson
{
    internal static J At(this J j,string key) =>
        j.ValueKind==JsonValueKind.Object && j.TryGetProperty(key,out var v) ? v : default;
    internal static bool Exists(this J j) => j.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined);
    internal static string Str(this J j,string key) => j.At(key).Exists()? j.At(key).GetString()! : "";
    internal static string Id(this J j) => j.Str("id");
    internal static int Num(this J j,string key,int fallback=0) => j.At(key).Exists()? j.At(key).GetInt32():fallback;
    internal static bool Yes(this J j,string key) => j.At(key).ValueKind==JsonValueKind.True;
    internal static IEnumerable<J> List(this J j,string key) => j.At(key).Exists()? j.At(key).EnumerateArray():[];
    internal static J Find(this J j,string key,string id) => j.List(key).FirstOrDefault(x=>x.Id()==id);
    internal static bool Has(this J j,string key,string value) => j.List(key).Any(x=>x.GetString()==value);
}

public sealed class LivingCatalog
{
    public static LivingCatalog Default { get; }=new(Embedded());
    internal readonly Dictionary<string,J> Quests=[], Events=[], Conflicts=[], Dialogues=[], Shares=[], Categories=[], Audiences=[], Towns=[];
    internal readonly Dictionary<string,J> Places=[],People=[],Enemies=[];
    internal J Limits;
    internal readonly List<J> News=[], Reactions=[], Chains=[];
    public int QuestCount=>Quests.Count;
    public bool Enabled=>Quests.Count+Events.Count+Conflicts.Count+Towns.Count+News.Count>0;
    private static IEnumerable<string> Embedded()
    {
        var asm=typeof(LivingCatalog).Assembly;
        foreach(string name in asm.GetManifestResourceNames().Where(n=>n.StartsWith("LivingWorld.") && n.EndsWith(".json")))
        {
            using var reader=new StreamReader(asm.GetManifestResourceStream(name)!);
            yield return reader.ReadToEnd();
        }
    }

    public LivingCatalog(IEnumerable<string> documents)
    {
        foreach(string document in documents)
        {
            var root=JsonSerializer.Deserialize<J>(document);
            if(root.Num("schemaVersion")!=1) throw new InvalidDataException("LivingWorld sürümü geçersiz");
            void Load(string prop, Dictionary<string,J> table,string field="id")
            {
                foreach(var item in root.List(prop))
                    if(item.Str(field)=="" || !table.TryAdd(item.Str(field),item))
                        throw new InvalidDataException($"Eksik veya yinelenen {prop} kimliği: {item.Str(field)}");
            }
            Load("placeProposals",Places); Load("npcProposals",People); Load("enemyProposals",Enemies);
            Load("quests",Quests); Load("events",Events); Load("conflicts",Conflicts);
            Load("dialogues",Dialogues); Load("secretShares",Shares); Load("settlements",Towns,"settlementKey");
            Load("categories",Categories); Load("audiences",Audiences);
            if(root.At("limits").Exists()) Limits=root.At("limits");
            News.AddRange(root.List("news")); Reactions.AddRange(root.List("reactions")); Chains.AddRange(root.List("rumorChains"));
            Validate(root);
        }
        foreach(var q in Quests.Values)
        {
            void Require(string list,string key)
            {
                if(!q.Find(list,key).Exists()) throw new InvalidDataException($"{q.Id()}/{list}/{key}");
            }
            Require("stages",q.Str("firstStageId"));
            Require("outcomes",q.Str("abandonOutcomeId"));
            foreach(var stage in q.List("stages"))
            {
                if(!stage.List("options").Any()) throw new InvalidDataException(stage.Id());
                foreach(var o in stage.List("options"))
                {
                    if(!o.At("success").Exists() || (o.At("combat").Yes("fleeAllowed") || o.At("check").Exists()) && !o.At("failure").Exists())
                        throw new InvalidDataException(o.Id());
                    foreach(var b in new[]{o.At("success"),o.At("failure")}.Where(x=>x.Exists()))
                    {
                        if(b.At("outcomeId").Exists()==b.At("nextStageId").Exists()) throw new InvalidDataException(o.Id());
                        if(b.At("outcomeId").Exists()) Require("outcomes",b.Str("outcomeId"));
                        else Require("stages",b.Str("nextStageId"));
                    }
                }
            }
        }
    }

    private static void Validate(J j)
    {
        if(j.ValueKind!=JsonValueKind.Object) return;
        foreach(var field in j.EnumerateObject())
        {
            if(field.Value.ValueKind!=JsonValueKind.Array) { Validate(field.Value); continue; }
            HashSet<string> ids=[];
            foreach(var x in field.Value.EnumerateArray())
            {
                if(x.Id()!="" && !ids.Add(x.Id())) throw new InvalidDataException(x.Id());
                if(x.ValueKind!=JsonValueKind.Object) continue;
                if(field.Name=="effects" && !LivingWorld.EffectTypes.Contains(x.Str("type"))) throw new InvalidDataException(x.Str("type"));
                if(field.Name is "when" or "conditions" or "stopWhen" or "cancelWhen")
                {
                    if(!LivingWorld.ConditionTypes.Contains(x.Str("kind"))) throw new InvalidDataException(x.Str("kind"));
                    if(x.Str("kind")=="hourRange" && (x.Num("from")==x.Num("to") || x.Num("from") is <0 or >23 || x.Num("to") is <0 or >23))
                        throw new InvalidDataException("Saat aralığı geçersiz");
                }
                Validate(x);
            }
        }
    }
}
