using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

public sealed partial class LivingWorld
{
    internal static readonly string[] EffectTypes=("learnSecret changeGold loseGold changeHealth giveItem advanceHours tellNews startNews changeNpcRelation changeNpcBond changeReputation changePrice changeStock grantDiscount setLivingFlag startWorldEvent endWorldEvent startQuest startConflict endConflict scheduleEffects cancelScheduled addClue changeCounter").Split(' ');

    void Apply(string owner,J source)
    {
        int run=db.Events.ContainsKey(owner)?Number(owner+":run"):0;
        foreach(var x in source.List("effects"))
        {
            if(x.Num("onlyRun",run)!=run) continue;
            string key=$"{owner}:{run}:{x.Id()}";
            if(Get("applied:"+key)!="") continue;
            Set("applied:"+key,1);
            string type=x.Str("type"),group=x.Str("audienceId"),npc=x.Str("npcId"),dim=x.Str("dimension");
            string ev=x.Str("eventId"),conflict=x.Str("conflictId"),item=x.Str("itemId");
            int amount=x.Num("amount");
            int Limit(string metric,int cap)
            {
                if(!db.Quests.ContainsKey(owner)) return amount;
                string budget=owner+":budget:"+metric;
                int before=Number(budget);
                int after=Math.Clamp(before+amount,-cap,cap);
                Set(budget,after);
                return after-before;
            }
            switch(type)
            {
                case "changeGold":
                    int cap=db.Quests.TryGetValue(owner,out var q) && q.Str("size")=="major"?60:25;
                    s.Player.Gold+=Limit("gold",cap);
                    break;
                case "loseGold": s.Player.Gold=Math.Max(0,s.Player.Gold-amount); break;
                case "changeHealth":
                    if(amount<0) s.Player.ReceiveDamage(Math.Min(-amount,Math.Max(0,s.Player.Health-1)));
                    else s.Player.Heal(amount);
                    break;
                case "giveItem":
                    if(Products.TryGetValue(item,out var offer))
                        for(int i=0;i<x.Num("count");i++) s.Player.Inventory.Add(offer.CreateItem());
                    else Set("item:"+item,Number("item:"+item)+x.Num("count"));
                    break;
                case "advanceHours": pendingHours+=x.Num("hours"); break;
                case "tellNews":
                    var share=db.Shares[x.Str("shareId")];
                    if(CanShare(share)) s.News.Transfer(share);
                    break;
                case "startNews": s.News.StartManual(x.Str("newsId")); break;
                case "changeNpcRelation":
                    F[$"social:relation:{npc}:{dim}"]=Math.Clamp(Relation(npc,dim)+Limit(npc+":"+dim,15),-100,100).ToString();
                    break;
                case "changeNpcBond":
                    string from=x.Str("fromNpcId"),to=x.Str("toNpcId");
                    ChangeBond(from,to,dim,amount);
                    break;
                case "changeReputation": ChangeReputation(group,Limit("rep:"+group,25)); break;
                case "changePrice": case "changeStock": case "grantDiscount":
                    bool stage=!x.At("durationHours").Exists();
                    Set("mod:"+key,JsonSerializer.Serialize(new{stage,until=stage?int.MaxValue:Now+x.Num("durationHours"),effect=x}));
                    break;
                case "setLivingFlag":
                    if(!x.Str("key").StartsWith("living:",StringComparison.Ordinal)) throw new InvalidDataException(x.Id());
                    F[x.Str("key")]=x.Str("value");
                    break;
                case "startWorldEvent": StartEvent(db.Events[ev]); break;
                case "endWorldEvent": EndEvent(db.Events[ev],x.Str("endingId")); break;
                case "startQuest":
                    string linked=x.Str("questId");
                    if(Status(linked)=="locked") Set(linked+":status","offered");
                    break;
                case "startConflict": Open(db.Conflicts[conflict]); break;
                case "endConflict": Set(conflict+":status","resolved"); break;
                case "scheduleEffects":
                    Set("due:"+key,JsonSerializer.Serialize(new{owner,due=Now+x.Num("afterHours"),effect=x}));
                    break;
                case "cancelScheduled": Drop($"due:{owner}:{run}:{x.Str("effectId")}"); break;
                case "addClue": Set("clue:"+x.Str("clueId"),1); break;
                // Görevde öğrenilen sır, sohbette öğrenilmiş gibi sayılır.
                case "learnSecret": s.Story.SetFlag($"npc:{npc}:memory:{x.Str("memory")}"); s.News.Sync(); break;
                case "changeCounter":
                    string cid=x.Str("counterId");
                    var c=db.Quests[owner].Find("counters",cid);
                    Set("counter:"+cid,Math.Clamp(Number("counter:"+cid)+amount,c.Num("min"),c.Num("max")));
                    break;
                default: throw new InvalidDataException(type);
            }
        }
    }
}
