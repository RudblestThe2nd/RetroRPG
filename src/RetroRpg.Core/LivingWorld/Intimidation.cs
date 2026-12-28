using RetroRpg.Core.Combat;

namespace RetroRpg.Core.World;

public record PowerContest(int Player,int Opponent,string BlockReason="")
{
    // One point of relative power shifts the d20 threshold by one.
    public bool CanRoll=>BlockReason.Length==0;
    public NewsCheck Check=>CanRoll?new("Tehdit",Math.Clamp(Player-Opponent,-8,10),12):
        throw new InvalidOperationException(BlockReason);
    public int Chance=>CanRoll?5*(21-Check.Minimum):0;
    public string Label=>CanRoll?Check.Label:"Tehdit işlemez";
}

public sealed partial class LivingWorld
{
    partial void OnPressureResolved(string town,string npc,bool success);

    public string ThreatBlock(string npc)=>npc switch
    {
        "slate-yerli"=>"Zorka tehdit karşısında geri adım atmaz.",
        "birch-yoldas"=>"Pella sofrasını korur. Tehdit işlemez.",
        "citadel-yoldas"=>"Orren’i Kızılburç garnizonu koruyor.",
        "coral-yoldas"=>"Nyssara’yı rıhtım loncası koruyor.",
        "amber-yoldas" when Bond("amber-yerli",npc,"trust")>=15 =>
            "Sabine, çırağı Neris’i koruyor.",
        _=>""
    };

    public int OverallPower
    {
        get
        {
            var p=s.Player;
            return Math.Max(1,2*p.Level+p.Health/5+p.ArmorClass-10+p.AttackBonus+
                p.DamageDie/2+p.DamageBonus+Math.Max(0,p.PrimaryModifier)+s.Factions.Power);
        }
    }

    public PowerContest Contest(string npc)
    {
        var person=Partnership.People[npc].Person;
        // Individual resolve, occupational hazards and local support, independent of race.
        int resistance=npc switch
        {
            "windmill-yerli" or "slate-yerli" or "hanci"=>19,
            "citadel-yoldas" or "frost-yoldas" or "coral-yerli" or "slate-yoldas"=>18,
            "bay-yoldas" or "windmill-yoldas" or "roots-yoldas" or "salt-yoldas" or "port-yoldas"=>16,
            "birch-yoldas" or "amber-yoldas" or "glacier-yoldas"=>12,
            _=>14
        };
        string ally=npc.EndsWith("-yoldas")?person.Settlement+"-yerli":
            npc.EndsWith("-yerli")?person.Settlement+"-yoldas":"hanci";
        int backing=Math.Clamp(Bond(ally,npc,"trust")/15,0,4);
        return new(OverallPower,Math.Max(1,resistance+backing-Dread(npc)),ThreatBlock(npc));
    }

    // Eski tehdidin korkusu ilişki kaydında kalır, güç farkına ise yalnız zamanla azalan hâliyle girer.
    // Başka nedenle oluşan ilişki korkusu aynen sayılır. Saygı bu hesaba girmez.
    int Dread(string npc)=>(Relation(npc,"fear")-ThreatFear(npc))/5+PersonStanding(npc).Fear/20;

    internal static NewsRoll Check(NewsCheck check,IDiceRoller dice)
    {
        var d=dice.RollD20(check.Bonus);
        return new(check,d,d.IsNaturalTwenty || !d.IsNaturalOne && d.Total>=check.Dc);
    }

    NewsRoll? Pressure(string town,string npc,IDiceRoller dice)
    {
        var contest=Contest(npc);
        if(!contest.CanRoll)return null;
        var roll=Check(contest.Check,dice);
        s.News.RecordThreat(npc,roll.Passed);
        ChangeReputation(town,roll.Passed?-3:-5);
        OnPressureResolved(town,npc,roll.Passed);
        return roll;
    }

    public bool CanPressureDispute(string town)=>Get("pressure:"+town)=="" &&
        (town=="windmill"?s.News.DisputeResult=="":LocalDispute.All.ContainsKey(town) && s.News.LocalOutcome(town)=="");

    public NewsRoll? PressureDispute(string town,bool supportA,IDiceRoller dice)
    {
        if(!CanPressureDispute(town))return null;
        bool forge=town=="windmill";
        string target=forge?supportA?"windmill-yoldas":"windmill-yerli":
            supportA?LocalDispute.All[town].B:LocalDispute.All[town].A;
        var roll=Pressure(town,target,dice);
        if(roll==null)return null;
        Set("pressure:"+town,roll.Passed?"forced":"resisted");
        if(roll.Passed)
        {
            if(forge)s.News.ResolveForge(supportA?"toran":"varesh");
            else s.News.DecideLocal(town,supportA?"a":"b");
        }
        return roll;
    }

    public NewsRoll? PressureLedger(IDiceRoller dice)
    {
        if(LedgerStep!="merchant" || Get(LedgerId+":pressure")!="")return null;
        var roll=Pressure("greenford","tuccar",dice);
        if(roll==null)return null;
        Set(LedgerId+":pressure",roll.Passed?"forced":"resisted");
        if(roll.Passed)
        {
            s.Story.SetFlag(MerchantMemory+"terazi-sirri");
            Set(LedgerId+":signature","signed");
        }
        return roll;
    }
    public bool CanPressureLedger=>LedgerStep=="merchant" && Get(LedgerId+":pressure")=="";
}

public sealed partial class SocialNews
{
    internal void RecordThreat(string npc,bool success)=>Modify(npc,new(-5,-2,success?8:1));
}
