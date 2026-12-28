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
    bool ticking;
    int pendingHours;
    public void Tick(string town="")
    {
        if(!db.Enabled || ticking) return;
        ticking=true;
        try
        {
            if(s.Story.IsFinished)
            {
                foreach(string k in Keys("due:")) Drop(k);
                return;
            }
            GreenfordHelpTick();
            PairTick();
            FearRespectTick();
            foreach(string k in Keys("due:"))
            {
                J job=Read(k);
                if(job.Num("due")>Now) continue;
                Drop(k);
                J source=job.At("effect");
                if(!source.List("cancelWhen").Any() || !Match(source,town,"cancelWhen"))
                    Apply(job.Str("owner"),source);
            }
            foreach(string k in Keys("mod:"))
                if(Read(k).Num("until")<=Now) Drop(k);
            foreach(var e in db.Events.Values) UpdateEvent(e,town);
            foreach(var e in db.Events.Values)
            {
                var end=e.List("endings").FirstOrDefault(x=>x.Str("cause") switch {
                    "time"=>Now>=EndsAt(e.Id(),x),
                    "condition"=>x.List("when").Any() && Match(x,town),
                    _=>false });
                if(Status(e.Id())=="active" && end.Exists()) EndEvent(e,end.Id());
            }
            foreach(var c in db.Conflicts.Values) UpdateConflict(c,town);
            foreach(var q in db.Quests.Values) UpdateQuest(q,town);
        }
        finally { ticking=false; }
        FlushTime();
    }
    void FlushTime()
    {
        if(ticking || pendingHours==0) return;
        int hours=pendingHours;
        pendingHours=0;
        s.AdvanceHours(hours);
    }
    string[] Keys(string prefix)=>F.Keys.Where(x=>x.StartsWith("living:"+prefix,StringComparison.Ordinal)).Select(x=>x[7..]).ToArray();
    J Read(string key)=>JsonSerializer.Deserialize<J>(Get(key));

    void UpdateEvent(J e,string town)
    {
        string id=e.Id();
        var repeat=e.At("repeat");
        if(Status(id)=="retired" || s.World.Stopped(id)) return;
        if(repeat.List("stopWhen").Any() && Match(repeat,town,"stopWhen"))
        {
            ClearStage(id);
            Set(id+":status","retired");
            return;
        }
        if(Status(id)=="cooldown" && Now>=Number(id+":next")) Set(id+":status","idle");
        var start=e.At("start");
        bool manual=!start.List("when").Any() && start.Num("chancePercentPerDay")==100;
        if(!manual && Status(id)=="idle" && Number(id+":roll")!=s.Day && Match(start,town))
        {
            Set(id+":roll",s.Day);
            uint draw=2166136261;
            foreach(char ch in F.GetValueOrDefault("social:seed")+id+s.Day) draw=unchecked((draw^ch)*16777619);
            if(draw%100<start.Num("chancePercentPerDay",100)) StartEvent(e);
        }
        if(Status(id)!="active") return;
        int elapsed=Now-Number(id+":start");
        foreach(var stage in e.List("stages").OrderBy(x=>x.Num("afterHours")))
        {
            if(elapsed<stage.Num("afterHours") || stage.Num("afterHours")<=Number(id+":offset",-1)) continue;
            ClearStage(id);
            Set(id+":stage",stage.Id());
            Set(id+":offset",stage.Num("afterHours"));
            Apply(id,stage);
        }
    }

    void ClearStage(string id)
    {
        foreach(string key in Keys("mod:"+id+":"))
            if(Read(key).Yes("stage")) Drop(key);
    }
    void StartEvent(J e)
    {
        string id=e.Id();
        if(Status(id)!="idle") return;
        Set(id+":status","active");
        Set(id+":run",Number(id+":run")+1);
        Set(id+":start",Now);
        Drop(id+":offset"); Drop(id+":outcome"); Drop(id+":stage"); Drop(id+":air");
    }
    void EndEvent(J e,string ending)
    {
        string id=e.Id();
        if(Status(id)!="active") return;
        var end=e.Find("endings",ending);
        if(!end.Exists()) throw new InvalidDataException(ending);
        var repeat=e.At("repeat");
        ClearStage(id);
        Set(id+":status",Number(id+":run")>=repeat.Num("maxRuns",1)?"retired":"cooldown");
        Set(id+":next",Now+repeat.Num("cooldownHours"));
        Set(id+":outcome",ending);
        Apply(id,end);
    }

    int EndsAt(string ev,J ending)=>Number(ev+":start")+ending.Num("afterHours")+Number(ev+":air");
    // Havanın yolda kaybettirdiği saat süren olayların bitişini de o kadar öteler. Böylece süreli bir görev yalnız hava yüzünden kaçmaz.
    internal void LostToWeather(int hours)
    {
        if(hours<=0) return;
        foreach(var e in db.Events.Values)
            if(Status(e.Id())=="active") Set(e.Id()+":air",Number(e.Id()+":air")+hours);
    }
    int Deadline(J q)
    {
        var t=q.At("timing");
        string ev=t.Str("eventId");
        if(t.Str("mode")=="hours") return Number(q.Id()+":start",Now)+t.Num("limitHours");
        if(t.Str("mode")!="worldEvent") return int.MaxValue;
        return db.Events[ev].List("endings").Where(e=>e.Str("cause")=="time")
            .Select(e=>EndsAt(ev,e)).DefaultIfEmpty(int.MaxValue).Min();
    }
    public int Remaining(string id)=>Deadline(db.Quests[id]) is int.MaxValue ? -1 : Math.Max(0,Deadline(db.Quests[id])-Now);
    void UpdateQuest(J q,string town)
    {
        string id=q.Id(),status=Status(id);
        if(s.World.Stopped(id)) return;
        var t=q.At("timing");
        string ev=t.Str("eventId");
        if(status=="active")
        {
            var cancel=q.At("cancellation");
            if(cancel.Exists() && Match(cancel,town))
            {
                if(cancel.Str("outcomeId")!="") Finish(q,cancel.Str("outcomeId"));
                else { Clean(q); Set(id+":status","missed"); Set(id+":journal",cancel.Str("text")); }
            }
            else if(Now>=Deadline(q) || ev!="" && Status(ev)!="active") Finish(q,t.Str("expiredOutcomeId"));
            return;
        }
        if(status is "completed" or "failed" || status=="missed" && Number(id+":run")>=Number(ev+":run")) return;
        if(!Match(q.At("start"),town) || ev!="" && Status(ev)!="active")
        {
            if(status=="offered" && ev!="" && Status(ev)!="active") Set(id+":status","missed");
            return;
        }
        Set(id+":run",Number(ev+":run"));
        Set(id+":status",Deadline(q)-Now<t.Num("minOfferHours")?"missed":"offered");
    }
    void UpdateConflict(J c,string town)
    {
        string id=c.Id();
        if(Status(id)=="open" && Now-Number(id+":start")>=c.Num("fadeAfterHours",int.MaxValue)) Set(id+":status","faded");
        if(Status(id)=="cooling" && Now>=Number(id+":next"))
            Set(id+":status",Number(id+":run")<c.Num("maxOpenings",1)?"dormant":"faded");
        if(Status(id)=="dormant" && Match(c.At("start"),town)) Open(c);
    }
    void Open(J c)
    {
        if(Status(c.Id())!="dormant") return;
        Set(c.Id()+":start",Now);
        Set(c.Id()+":run",Number(c.Id()+":run")+1);
        Set(c.Id()+":status","open");
    }
}
