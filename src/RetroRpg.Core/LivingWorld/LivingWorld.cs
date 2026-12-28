using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

public sealed partial class LivingWorld(GameSession session, LivingCatalog catalog)
{
    internal static readonly string[] ConditionTypes=("always storyFlag sessionFlag sessionFlagPrefix storyEventCompleted questStatus anyOf allOf chapter dayCount hourRange playerInSettlement playerGold playerItem playerTrait storyTrust npcMemory npcRelation npcKnowsNews playerKnowsNews livingFlag livingQuestStatus livingQuestOutcome worldEventActive worldEventEnded conflictStatus reputation npcBond stockLevel clue counter").Split(' ');
    readonly GameSession s=session;
    readonly LivingCatalog db=catalog;
    Dictionary<string,string> F=>s.Flags;
    int Now=>s.TotalHours;
    string Get(string key,string fallback="")=>F.GetValueOrDefault("living:"+key,fallback);
    int Number(string key,int fallback=0)=>int.TryParse(Get(key),out int value)?value:fallback;
    void Set(string key,object value)=>F["living:"+key]=value.ToString()!;
    void Drop(string key)=>F.Remove("living:"+key);
    public string Status(string id)=>Get(id+":status",db.Events.ContainsKey(id)?"idle":db.Conflicts.ContainsKey(id)?"dormant":"locked");
    public string Outcome(string id)=>Get(id+":outcome");
    internal void ChangeReputation(string group,int amount)=>Set("rep:"+group,Math.Clamp(Reputation(group)+amount,-100,100));
    public int Reputation(string group)=>Number("rep:"+group);
    public int Relation(string npc,string dim)=>int.TryParse(F.GetValueOrDefault($"social:relation:{npc}:{dim}"),out var value)?value:0;
    internal void ChangeBond(string from,string to,string dim,int amount) =>
        Set($"bond:{from}:{to}:{dim}",Math.Clamp(Bond(from,to,dim)+amount,-100,100));

    public int Bond(string from,string to,string dim)
    {
        var bond=NewsCatalog.Bonds.GetValueOrDefault((from,to));
        int initial=dim switch {"trust"=>bond?.Trust,"fear"=>bond?.Fear,_=>bond?.Closeness} ?? 0;
        return Number($"bond:{from}:{to}:{dim}",initial);
    }
    static readonly Dictionary<string,ShopOffer> Products=ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).ToDictionary(x=>x.Id);
    IEnumerable<Item> Items(string id)=>Products.TryGetValue(id,out var offer)
        ?s.Player.Inventory.Items.Where(i=>i.Name==offer.Name && !s.Player.Equipment.Equipped.Values.Contains(i) && (i.CanBeSold || i is QuestItem tool && tool.QuestKey=="tool:"+id)):[];
    int Count(string id)=>Number("item:"+id)+Items(id).Count();
    internal bool Match(J node,string town="",string field="when")=>node.List(field).All(c=>Test(c,town));
    public bool Test(J c,string town="")
    {
        string k=c.Str("key"),npc=c.Str("npcId"),dim=c.Str("dimension"),news=c.Str("newsId"),ev=c.Str("eventId");
        bool Is(string? value)=>value!=null && (!c.At("oneOf").Exists() || c.Has("oneOf",value));
        bool In(int value)=>value>=c.Num("min",int.MinValue)&&value<=c.Num("max",int.MaxValue);
        int a=c.Num("from"),b=c.Num("to");
        return c.Yes("negate") != (c.Str("kind") switch
        {
            "always"=>true,
            "storyFlag"=>Is(s.Story.Flags.GetValueOrDefault(k)),
            "sessionFlag"=>Is(F.GetValueOrDefault(k)),
            "sessionFlagPrefix"=>F.Keys.Any(key=>key.StartsWith(k,StringComparison.Ordinal)),
            "storyEventCompleted"=>s.Story.HasCompleted(k),
            "questStatus"=>Is(s.Story.Quests.GetValueOrDefault(k)?.Status.ToString()),
            "allOf"=>Match(c,town,"conditions"),
            "anyOf"=>c.List("conditions").Any(x=>Test(x,town)),
            "chapter"=>In(s.Story.Chapter),
            "dayCount"=>In(s.Day),
            "hourRange"=>a<b?s.Hour>=a && s.Hour<b:s.Hour>=a || s.Hour<b,
            "playerInSettlement"=>town==c.Str("settlementKey"),
            "playerGold"=>In(s.Player.Gold),
            "playerItem"=>In(Count(c.Str("itemId"))),
            "playerTrait"=>Is(c.Str("trait") switch {"race"=>s.Player.Race.Id,"class"=>s.Player.Class.Id,"background"=>s.Player.Background.Id,_=>null}),
            "storyTrust"=>In(s.Story.TrustIn(c.Str("region"))),
            "npcMemory"=>s.Story.HasFlag($"npc:{npc}:memory:{c.Str("memory")}"),
            "npcRelation"=>In(Relation(npc,dim)),
            "npcKnowsNews"=>s.News.Known(news,npc) is {} h && h.Version<=c.Num("maxVersion",int.MaxValue),
            "playerKnowsNews"=>PlayerKnows(news),
            "livingFlag"=>Is(F.GetValueOrDefault(k)),
            "livingQuestStatus"=>Is(Status(c.Str("questId"))),
            "livingQuestOutcome"=>Is(Outcome(c.Str("questId"))),
            "worldEventActive"=>Status(ev)=="active" && (!c.At("stageId").Exists() || Get(ev+":stage")==c.Str("stageId")),
            "worldEventEnded"=>Status(ev) is "retired" or "cooldown" && Is(Outcome(ev)),
            "conflictStatus"=>Is(Status(c.Str("conflictId"))),
            "reputation"=>In(Reputation(c.Str("audienceId"))),
            "npcBond"=>In(Bond(c.Str("fromNpcId"),c.Str("toNpcId"),dim)),
            "stockLevel"=>Is(Level(c.Str("settlementKey"),c.Str("priceCategory"))),
            "clue"=>Get("clue:"+c.Str("clueId"))=="1",
            "counter"=>In(Number("counter:"+c.Str("counterId"))),
            _=>throw new InvalidDataException(c.Str("kind"))
        });
    }

    internal bool PlayerKnows(string id)=>Get("heard:"+id)=="1" ||
        F.ContainsKey("social:event:"+id) && NewsCatalog.Events.GetValueOrDefault(id)?.Secrecy.Level==4;
    public void Heard(string id)=>Set("heard:"+id,1);

    internal bool CanShare(J share)
    {
        if(!share.Exists()) return false;
        string news=share.Str("newsId"),to=share.Str("toNpcId");
        return NewsCatalog.Events.GetValueOrDefault(news) is {Secrecy.Level:4} item &&
            item.FirstSource?.NpcId==share.Str("ownerNpcId") && (share.Str("teller")=="owner" || PlayerKnows(news)) &&
            !F.ContainsKey($"social:known:{news}:{to}") && Match(share) &&
            db.Reactions.Any(x=>x.Id()==share.Str("reactionId") && x.Str("npcId")==to && x.Str("eventId")==news);
    }
}
