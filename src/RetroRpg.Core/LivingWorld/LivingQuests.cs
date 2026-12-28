using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

public record LocalTopic(string Id,string Title,string Text,string Node="",string Dialogue="");
public record LocalChoice(string Id,string Label,string Reason="",string Warning="");
public record LocalBattle(string QuestId,string[] Enemies,string Boss,int HealthPercent,bool FleeAllowed,Action<bool> Resolve)
{
    // Bütün düşmanlar kaçtıysa doğrudur. Görevin amacı onları dağıtmaksa iş biter, zafer sayılmaz.
    public bool DrivenOff { get; set; }
    // Savaş bitince okunacak görev sonucu ve oyuncunun döneceği yer.
    public LocalTopic? After { get; set; }
    public string Town { get; set; } = "";
}

public sealed partial class LivingWorld
{
    void Begin(J q)
    {
        string id=q.Id();
        if(Status(id) is not ("offered" or "locked")) return;
        Set(id+":status","active");
        Set(id+":start",Now);
        foreach(var c in q.List("counters")) Set("counter:"+c.Id(),c.Num("start"));
        Move(q,q.Str("firstStageId"));
        foreach(var c in db.Conflicts.Values.Where(c=>c.Str("linkedQuestId")==id && Status(c.Id())=="open"))
            Set(c.Id()+":status","inQuest");
    }

    void Move(J q,string stage)
    {
        if(Get(q.Id()+":visit")!=q.Find("stages",stage).Str("placeId")) ReturnFromVisit(q.Id());
        Set(q.Id()+":stage",stage);
        Set(q.Id()+":journal",q.Find("stages",stage).Str("journalText"));
    }
    void ReturnFromVisit(string id)
    {
        if(db.Places.TryGetValue(Get(id+":visit"),out var remote)) pendingHours+=remote.Num("hoursFromAnchor");
        Drop(id+":visit");
    }
    void Clean(J q)
    {
        ReturnFromVisit(q.Id());
        foreach(var i in q.List("questItems")) Drop("item:"+i.Id());
        foreach(var c in db.Conflicts.Values.Where(c=>c.Str("linkedQuestId")==q.Id() && Status(c.Id())=="inQuest"))
            Set(c.Id()+":status","resolved");
    }
    // Kasaba taşınınca köprüdeki açık işler düşer. Ceza yazılmaz, tamamlananlar değişmez.
    internal bool HasBridgeWork=>Status("living-two-tollbooths")=="active" || Status("living-bitter-root")=="active" || Status("living-muddy-feet")=="active";
    internal void StopBridgeWork()
    {
        foreach(var q in db.Quests.Values.Where(q=>s.World.Stopped(q.Id()) && (Status(q.Id()) is "active" or "offered")))
        {
            if(Status(q.Id())=="active")
            {
                Clean(q);
                Set(q.Id()+":journal","Köprü iki kök duvarının arasında kaldı. Bu iş orada bitti.");
            }
            Set(q.Id()+":status","missed");
        }
        foreach(var e in db.Events.Values.Where(e=>s.World.Stopped(e.Id()) && Status(e.Id())=="active"))
        {
            ClearStage(e.Id());
            Set(e.Id()+":status","retired");
        }
    }
    void Finish(J q,string outcome)
    {
        string id=q.Id();
        if(Status(id)!="active") return;
        var o=q.Find("outcomes",outcome);
        if(!o.Exists()) throw new InvalidDataException(id+"/"+outcome);
        Set(id+":status",o.Str("result") is "success" or "partial"?"completed":"failed");
        Set(id+":outcome",outcome);
        Set(id+":journal",o.Str("journalText"));
        Set(id+":finished",Now);
        Apply(id,o);
        RespectQuest(q,o);
        Clean(q);
    }

    // Açık işin günlükteki sıradaki adımı. İş açık değilse boş döner.
    public string NextStep(string id)=>Status(id)=="active" && db.Quests.TryGetValue(id,out var q)
        ? q.Find("stages",Get(id+":stage")).Str("goalText") : "";

    // Görev boyunca taşınan eşyalar ve görünen sayaçlar.
    IEnumerable<string> Carried(J q)=>q.List("questItems").Where(i=>Count(i.Id())>0).Select(i=>i.Str("name"))
        .Concat(q.List("counters").Where(c=>c.Yes("visible")).Select(c=>c.Str("label")+": "+Number("counter:"+c.Id())));

    public IEnumerable<LocalTopic> Journal()
    {
        foreach(var q in db.Quests.Values.OrderByDescending(q=>Status(q.Id())=="active"))
        {
            string id=q.Id();
            if(Get(id+":journal")=="") continue;
            // Günlük, kayda yazılmış eski cümleyi değil görevin bugünkü metnini gösterir.
            string text=Status(id)=="active"?q.Find("stages",Get(id+":stage")).Str("goalText"):
                Status(id) is "completed" or "failed"?q.Find("outcomes",Outcome(id)).Str("journalText"):"";
            if(text=="") text=Get(id+":journal");
            // Kapanan işin sonucuna sayaç ya da eşya eklenmez.
            yield return new(id,q.Str("title")+TimeLabel(q),Status(id)=="active"?string.Join(" · ",Carried(q).Prepend(text)):text);
        }
    }

    private static readonly Dictionary<string,string> Regions=new()
    {
        ["slate"]="slate-mines",["ash"]="ash-highlands",["glacier"]="glacier-monastery",
        ["frost"]="frostpine-pass",["lantern"]="lantern-spur",["weir"]="reed-causeway",
        ["coral"]="coral-crossing",["bay"]="lantern-bay",["aqueduct"]="red-aqueduct"
    };
    public HexCoordinate? Destination(string id)
    {
        if(id==LedgerId)return StoryCatalog.Greenford;
        string place=id.StartsWith("living-pair-")?id["living-pair-".Length..]:
            db.Quests[id].Find("stages",Get(id+":stage")).Str("placeId");
        if(db.Places.TryGetValue(place,out var remote)) place=remote.Str("anchorSettlementKey");
        if(Regions.TryGetValue(place,out string? region)) return FrontierRegion.All.Single(r=>r.Id==region).Center;
        return place switch
        {
            "greenford"=>new(0,0),"salt"=>WorldLocationCatalog.SaltRoad,"reeds"=>WorldLocationCatalog.DeltaVillage,
            "port"=>WorldLocationCatalog.GoldPort,"citadel"=>StoryCatalog.Redburg,
            _=>FrontierRegion.All.FirstOrDefault(r=>r.Settlement!=null && r.Settlement.LocationId==db.Towns.GetValueOrDefault(place).Str("locationId"))?.Center
        };
    }

    public IEnumerable<Quest> JournalQuests()
    {
        if(LedgerStatus!="locked")yield return LedgerJournal();
        foreach(var q in PairJournal())yield return q;
        foreach(var item in Journal())
        {
            var data=db.Quests[item.Id];
            var stage=data.Find("stages",Get(item.Id+":stage"));
            // Kişi HALK listesindeyse adı ve yeri, değilse işin yerleşimde nereden açıldığı yazılır.
            string npc=stage.Str("npcId"),place=stage.Str("placeId");
            if(db.Places.TryGetValue(place,out var remote)) place=remote.Str("anchorSettlementKey");
            string where=place==""?"":Justice.TownName(place);
            string label=ResidentData.All.FirstOrDefault(d=>d.Person.NpcId==npc)?.Person.Name is { } known
                ? known+" · "+where : where+" · YÖREYİ ARAŞTIR";
            string goal=NextStep(item.Id);
            var q=new SideQuest(item.Id,data.Str("title"),data.Str("reason"),
                new QuestObjective("current",label,goal==""?item.Text:goal,Destination(item.Id)));
            switch(Status(item.Id))
            {
                case "active":
                    q.Start();
                    var state=Carried(data);
                    if(TimeLabel(data)!="") state=state.Prepend($"Kalan süre: {Remaining(item.Id)} saat");
                    if(state.Any()) q.Remark(string.Join(" · ",state));
                    break;
                case "completed": q.Complete(item.Text); break;
                default: q.Fail(item.Text); break;
            }
            yield return q;
        }
    }

    string TimeLabel(J q)
    {
        if(Status(q.Id()) is not ("active" or "offered") || Remaining(q.Id())<0) return "";
        int left=Remaining(q.Id());
        bool warn=q.At("timing").List("warnHoursLeft").Any(x=>left<=x.GetInt32());
        return $" · {(warn?"! ":"")}{left} sa.";
    }

    public string LocalPicture(LocalTopic topic,string resolvedQuest="")
    {
        if(topic.Id=="") return (resolvedQuest,Outcome(resolvedQuest)) switch
        {
            ("living-under-the-patch","bridge-fell")=>"broken-bridge",
            ("living-muddy-feet","dike-broke" or "bed-saved")=>"dike-overflow",
            _=>""
        };
        if(topic.Node=="travel" || topic.Dialogue!="" || Status(topic.Id)!="active") return "";
        return (topic.Id,Get(topic.Id+":stage")) switch
        {
            ("living-follow-the-shells","desert")=>"dry-spring",
            ("living-four-course-war","dessert")=>"last-course",
            ("living-red-thread-letters","attic")=>"eleven-inks",
            _=>""
        };
    }

    public (string Id, string Name) VisitingSpeaker(LocalTopic topic)
    {
        if (topic.Node == "travel" || topic.Dialogue != "" || Status(topic.Id) != "active"
            || !db.Quests.TryGetValue(topic.Id, out var quest)) return ("", "");
        string id = quest.Find("stages", Get(topic.Id + ":stage")).Str("npcId");
        return db.People.TryGetValue(id, out var visitor) ? (id, visitor.Str("name")) : ("", "");
    }

    public IEnumerable<LocalTopic> Topics(string town,string npc)
    {
        Tick(town);
        if(s.Story.IsFinished) yield break;
        foreach(var q in db.Quests.Values)
        {
            string id=q.Id(),title=q.Str("title")+TimeLabel(q);
            var stage=q.Find("stages",Get(id+":stage"));
            if(Status(id)=="active")
            {
                string place=stage.Str("placeId"),person=stage.Str("npcId");
                bool visitor=db.People.ContainsKey(person);
                if(db.Places.TryGetValue(place,out var remote))
                {
                    if(remote.Str("anchorSettlementKey")==town && npc=="")
                    {
                        if(Get(id+":visit")!=place)
                            yield return new(id,title,remote.Str("description"),"travel");
                        else yield return new(id,title,stage.Str("journalText"));
                    }
                }
                else if(place==town && (visitor ? npc=="" : person==npc))
                    yield return new(id,title,(visitor?db.People[person].Str("name")+" · ":"")+stage.Str("journalText"));
                continue;
            }
            if(Status(id)=="locked") continue;
            var redemption=q.At("redemption");
            string dialog="";
            if(Status(id) is "completed" or "failed")
            {
                if(redemption.Has("outcomeIds",Outcome(id)) && Get(id+":redeemed")=="" &&
                    Now>=Number(id+":finished")+redemption.Num("afterHours") && Match(redemption,town))
                    dialog=redemption.Str("dialogueId");
                if(!db.Dialogues.TryGetValue(dialog,out var d) || d.Str("npcId")!=npc) continue;
            }
            else
            {
                var discovery=q.At("start").List("discovery").FirstOrDefault(d=>d.Str("via") switch {
                    "npcTopic"=>npc!="" && d.Str("npcId")==npc,
                    "news"=>PlayerKnows(d.Str("newsId")) && d.Str("npcId")==npc && town==q.Str("settlementKey"),
                    "place"=>d.Str("placeId")==town && npc=="",
                    _=>false });
                if(!discovery.Exists() || !Match(q.At("start"),town)) continue;
                dialog=Status(id)=="missed"?q.At("timing").Str("lateDialogueId"):discovery.Str("dialogueId");
            }
            if(db.Dialogues.TryGetValue(dialog,out var data))
            {
                var entry=data.List("entries").FirstOrDefault(x=>Match(x,town));
                if(entry.Exists()) yield return Node(id,title,data,entry.Str("nodeId"));
            }
            else if(Status(id)=="offered") yield return new(id,title,q.Str("reason"));
        }
        foreach(var c in db.Conflicts.Values)
            if(Status(c.Id())=="open" && Options(c.Id(),town,npc).Any())
                yield return new(c.Id(),"Anlaşmazlık · "+c.Str("title"),c.List("positions").FirstOrDefault(p=>p.Str("npcId")==npc).Str("says"));
        if(OpinionTopic(npc) is { } opinion)yield return opinion;
    }

    static LocalTopic Node(string id,string title,J data,string node)=>new(id,title,data.Find("nodes",node).Str("text"),node,data.Id());

    IEnumerable<J> Options(string id,string town,string npc)
    {
        if(db.Conflicts.TryGetValue(id,out var c))
            return c.List("choices").Where(x=>x.Str("atNpcId")==npc && Number(id+":used:"+x.Id())==0 && Match(x,town));
        var stage=db.Quests[id].Find("stages",Get(id+":stage"));
        bool closed=id=="living-upper-road-families" && FlourCartQuest.BakeryClosed(s);
        return stage.List("options").Where(x=>Match(x,town) &&
            !(closed && x.Id() is "chimney" or "oven-street"));
    }

    string Block(string key,J option)
    {
        if(Number(key)>=option.Num("maxTries",1) || Number(key)>0 && !option.At("retryAfterHours").Exists()) return "Denedin";
        if(Number(key+":retry")>Now) return $"{Number(key+":retry")-Now} saat bekle";
        var cost=option.At("cost");
        if(cost.Num("gold")>s.Player.Gold) return "Altın yetersiz";
        foreach(var group in cost.List("items").GroupBy(i=>i.Str("itemId")))
            if(Count(group.Key)<group.Sum(x=>x.Num("count"))) return "Eşya eksik";
        return "";
    }

    private static string PriceLabel(J cost)
    {
        var label = cost.Num("gold") > 0 ? $" · {cost.Num("gold")} altın" : "";
        foreach (var group in cost.List("items").GroupBy(i => i.Str("itemId")))
        {
            var name = Products.GetValueOrDefault(group.Key)?.Name ??
                (group.Key == "living-item-salt-sack" ? "Tuz çuvalı" : "Görev eşyası");
            label += $" · {group.Sum(x => x.Num("count"))} × {name}";
        }
        return label;
    }

    public IEnumerable<LocalChoice> Choices(LocalTopic topic,string town,string npc)
    {
        string id=topic.Id;
        if(topic.Node=="travel" && topic.Dialogue=="")
        {
            var stage=db.Quests[id].Find("stages",Get(id+":stage"));
            var remote=db.Places[stage.Str("placeId")];
            yield return new("travel",$"{remote.Str("name")} · gidiş {remote.Num("hoursFromAnchor")} sa. · dönüş {remote.Num("hoursFromAnchor")} sa.");
            yield break;
        }
        if(topic.Dialogue!="")
        {
            foreach(var x in db.Dialogues[topic.Dialogue].Find("nodes",topic.Node).List("choices"))
                if(Match(x,town) && (x.Str("action")!="acceptQuest" || Status(id)=="offered"))
                {
                    if(x.Str("action")!="redeem") yield return new(x.Id(),x.Str("action")=="acceptQuest"?x.Str("text").TrimEnd('.')+" · işi üstlen":x.Str("text"));
                    else
                    {
                        var redemption=db.Quests[id].At("redemption");
                        yield return new(x.Id(),x.Str("text")+PriceLabel(redemption.At("cost")),Block(id+":redeemed",redemption));
                    }
                }
            yield break;
        }
        if(Status(id)=="offered") { yield return new("accept","Kabul et"); yield break; }
        if(Status(id) is not ("active" or "open")) yield break;
        foreach(var x in Options(id,town,npc))
        {
            string label=x.Str("label"),reason=Block(id+":used:"+x.Id(),x);
            label+=PriceLabel(x.At("cost"));
            var check=x.At("check");
            // Zarda gereken en küçük yüz, oyunun öteki zarlarıyla aynı biçimde yazılır.
            if(check.Exists()) label=$"{WorldEncounter.CheckName(check.Str("stat"))} {NewsCheck.RequiredRoll(check.Num("dc"),WorldEncounter.CheckBonus(s.Player,check.Str("stat")))}+ · {label}";
            string warning="";
            IEnumerable<J> Consequences(J branch)=>branch.List("effects").Concat(
                db.Quests.GetValueOrDefault(id).Find("outcomes",branch.Str("outcomeId")).List("effects"));
            foreach(var effect in Consequences(x.At("success")).Concat(Consequences(x.At("failure"))).Where(e=>e.Str("type")=="tellNews"))
            {
                var share=db.Shares[effect.Str("shareId")];
                if(!CanShare(share)) reason="Bu haber aktarılamaz";
                warning=share.Str("warningText");
            }
            yield return new(x.Id(),label,reason,warning);
        }
    }
}
