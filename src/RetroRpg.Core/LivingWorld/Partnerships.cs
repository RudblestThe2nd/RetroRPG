using System.Text.Json;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public record Partnership(string Town,string Ask,string Yes,string No,string Done,string Title,
    string Offer,string Reply,string Reconcile,string Pay,string Threaten,string Peace,string Funded,string Coerced,string Resisted,
    string DailyAsk,string DailyYes,string DailyDone)
{
    // Günlükteki hedef: kiminle, neyi çözmek için konuşulacak.
    public string Goal { get; init; } = "";
    public string A=>Town+"-yerli";
    public string B=>Town+"-yoldas";
    public string Id=>"living-pair-"+Town;
    public static readonly Dictionary<string,ResidentData> People=ResidentData.All.ToDictionary(x=>x.Person.NpcId);
    public static IReadOnlyDictionary<string,Partnership> All {get;}=Load();
    static Dictionary<string,Partnership> Load()
    {
        using var stream=typeof(Partnership).Assembly.GetManifestResourceStream("Partnerships.json")!;
        var rows=JsonSerializer.Deserialize<Partnership[]>(stream,JsonSerializerOptions.Web)!;
        foreach(var p in rows)
            if(People[p.A].Person.Settlement!=p.Town || People[p.B].Person.Settlement!=p.Town)
                throw new InvalidDataException(p.Town);
        return rows.ToDictionary(p=>p.Town);
    }
}

public sealed partial class LivingWorld
{
    public const int MaterialCost=6;
    public bool Evacuated(string town)=>town=="ash" && s.Story.Flags.GetValueOrDefault("ash:ending")=="spill";
    public string PairTie(Partnership p)=>Get(p.Id+":tie","Tanışık");
    public string TradeLocation(string town)
    {
        var location=db.Towns.GetValueOrDefault(town).Str("locationId");
        return location==""?"stall:"+town:location;
    }

    public VillageMeeting? PairMeeting(Partnership p)
    {
        int start=Number(p.Id+":hour",-1);
        if(start<0 || Evacuated(p.Town))return null;
        bool daily=Get(p.Id+":daily")=="yes";
        var job=daily?new VillageHelp(p.A,p.B,start%24,p.DailyAsk,p.DailyYes,p.No,p.DailyDone):
            new VillageHelp(p.A,p.B,start%24,p.Ask,p.Yes,p.No,p.Done);
        return new(job,start,Get(p.Id+":state"),
            PairTie(p),Bond(p.A,p.B,"trust"),Bond(p.B,p.A,"trust"));
    }

    void PairTick()
    {
        foreach(var p in Partnership.All.Values)
        {
            if(Evacuated(p.Town))
            {
                if(Status(p.Id)=="active")
                {
                    Set(p.Id+":status","retired");
                    Set(p.Id+":journal","Tahliyede atölye kapandı. İş sonlandırıldı.");
                }
                continue;
            }
            if(Status(p.Id)=="active" || Outcome(p.Id)=="coerced")continue;
            string k=p.Id+":";
            int age=Now-Number(k+"hour",-1000);
            int count=Number(k+"count");
            // If nobody intervenes, let the pair try a truce after a week.
            if(Status(p.Id)=="offered")
            {
                if(Now-Number(k+"dispute",Now)<168)continue;
                Set(k+"status","locked");
                Set(k+"count",0);
                count=0;
                Strengthen(p,5);
                Set(k+"tie","Barıştı");
            }
            if(Get(k+"state")!="asked")
            {
                if(age<48 || s.Hour is <6 or >=18)continue;
                string a=Partnership.People[p.A].Usual(s).Place,b=Partnership.People[p.B].Usual(s).Place;
                // The repairer takes the short walk from the square to the toy workshop.
                if(a!=b && !(b=="square" && (a=="market" || p.Town=="lantern" && a=="08-07")))continue;
                int confidence=Math.Min(Bond(p.A,p.B,"trust"),Bond(p.B,p.A,"trust"));
                if(Status(p.Id)=="locked" && count>=1 && (confidence<20 || count>=2))
                {
                    // The dispute is about a finished job. Keep its actual conversation and date.
                    Set(k+"status","offered");
                    Set(k+"tie","Küs");
                    Set(k+"dispute",Now);
                    ChangeBond(p.A,p.B,"trust",-4);
                    ChangeBond(p.B,p.A,"trust",-3);
                    continue;
                }
                Set(k+"daily",count>0 || Status(p.Id)=="completed"?"yes":"no");
                Set(k+"hour",Now);
                Set(k+"state","asked");
                continue;
            }
            if(age<1)continue;
            int trust=Math.Min(Bond(p.A,p.B,"trust"),Bond(p.B,p.A,"trust"));
            if(trust<0 && Get(k+"refused")=="")
            {
                Set(k+"refused","yes");
                Set(k+"state","refused");
                Set(k+"tie","Küs");
                continue;
            }
            Set(k+"state","done");
            Set(k+"count",count+1);
            if(count<4)Strengthen(p,3);
            Set(k+"tie",Status(p.Id)=="completed" || count>=1?"Ortak":trust>=0?"Dost":"Yardımlaşıyor");
        }
    }

    void Strengthen(Partnership p,int amount)
    {
        foreach(var (a,b) in new[]{(p.A,p.B),(p.B,p.A)})
        {
            ChangeBond(a,b,"trust",amount);
            ChangeBond(a,b,"closeness",Math.Max(1,amount/2));
        }
    }

    public bool AcceptPair(Partnership p)
    {
        if(Status(p.Id)!="offered" || Evacuated(p.Town))return false;
        Set(p.Id+":status","active");
        return true;
    }

    public NewsCheck PairCheck(Partnership p)=>new("Uzlaşma",new PersuasionApproach().Bonus(s.Player),
        Math.Clamp(12-Relation(p.B,"trust")/10-Reputation(p.Town)/20,8,18));
    public bool Tried(Partnership p,string action)=>Get(p.Id+":tried:"+action)!="";
    public string ResolvePair(Partnership p,string action,IDiceRoller dice,out NewsRoll? roll)
    {
        roll=null;
        if(Status(p.Id)!="active" || Evacuated(p.Town) || Tried(p,action))return "Bu yol artık kapalı.";
        string result,line;
        if(action=="pay")
        {
            if(s.Player.Gold<MaterialCost)return "Malzeme için altı altın gerek.";
            s.Player.Gold-=MaterialCost;
            result="funded";line=p.Funded;
        }
        else if(action is "threat" or "peace")
        {
            bool hostile=action=="threat";
            roll=hostile?Pressure(p.Town,p.B,dice):Check(PairCheck(p),dice);
            if(roll==null)return ThreatBlock(p.B);
            Set(p.Id+":tried:"+action,1);
            if(!roll.Passed)return hostile?p.Resisted:"Sözle olacak iş değil. Masrafı kim üstlenecek?";
            result=hostile?"coerced":"peace";
            line=hostile?p.Coerced:p.Peace;
        }
        else return "Geçersiz seçim.";
        bool forced=result=="coerced";
        Set(p.Id+":status","completed");
        Set(p.Id+":outcome",result);
        Set(p.Id+":journal",line);
        Set(p.Id+":hour",Now);
        Set(p.Id+":state","settled");
        Set(p.Id+":daily","no");
        Set(p.Id+":tie",forced?"Mesafeli":"Ortak");
        if(forced)ChangeBond(p.B,p.A,"trust",-4);
        else
        {
            int low=Math.Min(Bond(p.A,p.B,"trust"),Bond(p.B,p.A,"trust"));
            Strengthen(p,Math.Max(8,3-low));
            ChangeReputation(p.Town,result=="funded"?4:3);
        }
        RecordPair(p);
        s.Player.AddExperience(15);
        return line;
    }

    IEnumerable<Quest> PairJournal()
    {
        foreach(var p in Partnership.All.Values)
        {
            if(Status(p.Id) is not ("active" or "completed" or "retired"))continue;
            string name=Partnership.People[p.B].Person.Name;
            string hint=Evacuated(p.Town)?"Tahliye sırasında iş askıda.":p.Goal;
            var q=new SideQuest(p.Id,p.Title,Partnership.People[p.A].Person.Name+": “"+p.Offer+"”",
                new QuestObjective("current",name+" · "+Justice.TownName(p.Town),hint,Destination(p.Id)));
            if(Status(p.Id)=="retired")q.Fail(Get(p.Id+":journal"));
            else if(Status(p.Id)=="completed")q.Complete(Get(p.Id+":journal"));else q.Start();
            yield return q;
        }
    }
}
