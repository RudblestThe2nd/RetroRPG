using RetroRpg.Core.Combat;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public sealed partial class LivingWorld
{
    public const string LedgerId="living-greenford-ledger";
    public const string LedgerTitle="On Sekiz Avuç";
    const string MerchantMemory="npc:tuccar:memory:";
    public string LedgerStatus=>Status(LedgerId);
    public int LedgerEvidence=>Number(LedgerId+":evidence");
    public string LedgerSignature=>Get(LedgerId+":signature");
    public string LedgerMethod=>s.Story.HasFlag(MerchantMemory+"ilan")?"public":
        s.Story.HasFlag(MerchantMemory+"gizli-odeme")?"private":"";
    public bool LedgerOffered=>LedgerStatus=="locked" && Meetings().Any(m=>
        m.Job.From=="tuccar" && m.Job.To=="ciftci" && m.Tie=="Küs" && m.Reverse<0);
    public string LedgerStep=>LedgerStatus!="active"?LedgerStatus:
        LedgerEvidence!=7?"inspect":LedgerSignature==""?"merchant":"report";

    public bool AcceptLedger()
    {
        if(!LedgerOffered)return false;
        Set(LedgerId+":status","active");
        return true;
    }

    public string? InspectLedger(int index)
    {
        if(LedgerStatus!="active" || index is <0 or >2 || s.CurrentHex!=StoryCatalog.Greenford)return null;
        Set(LedgerId+":evidence",LedgerEvidence | (1<<index));
        return index switch
        {
            0=>"Tilda’nın kırmızı ipinde dokuz düğüm var. Her düğüm bir çuval demek. Dokuz çuvalın hepsini teslim etmiş.",
            1=>"Defterde Tilda’nın dokuz çuvalı yazılı. Kenarda eski bir not var. «Her çuvaldan iki avuç düş.» Buğday eksik değilmiş, hesaptan düşülmüş.",
            _=>"Ayar vidasının yanında eski bir çentik var. Terazi yıllarca eksik tartacak biçimde ayarlanmış, yakın zamanda biri düzeltmiş."
        };
    }

    public NewsCheck LedgerCheck=>new("İkna",new PersuasionApproach().Bonus(s.Player),
        LedgerMethod!=""?10:s.Story.HasFlag(MerchantMemory+"terazi-sirri")?12:14);

    public NewsRoll? AskLedgerSignature(bool tryPersuasion,IDiceRoller dice)
    {
        if(LedgerStep!="merchant")return null;
        var test=LedgerCheck;
        s.Story.SetFlag(MerchantMemory+"terazi-sirri");
        Set(LedgerId+":signature","copy");
        if(!tryPersuasion)return null;
        var die=dice.RollD20(test.Bonus);
        bool passed=die.IsNaturalTwenty || !die.IsNaturalOne && die.Total>=test.Dc;
        if(passed)Set(LedgerId+":signature","signed");
        return new(test,die,passed);
    }

    public bool SettleLedger(string method)
    {
        if(LedgerStep!="report" || method is not ("public" or "private") ||
            LedgerMethod!="" && LedgerMethod!=method)return false;
        bool signed=LedgerSignature=="signed",open=method=="public";
        if(LedgerMethod=="")s.Story.SetFlag(MerchantMemory+(open?"ilan":"gizli-odeme"));
        Set(LedgerId+":status","completed");
        Set(LedgerId+":outcome",method);
        Set(LedgerId+":journal",open?"Tovin, Tilda’dan eksik alınan on sekiz avuç buğdayı geri verdi. Köyün bütün eski tartıları meydanda denetleniyor.":
            "Tovin, Tilda’dan eksik alınan on sekiz avuç buğdayı geri verdi. Öteki ailelerin farkını da sessizce ödüyor.");
        int gain=signed?28:12;
        ChangeBond("ciftci","tuccar","trust",gain);
        ChangeBond("tuccar","ciftci","trust",open?-3:5);
        ChangeBond("ciftci","tuccar","closeness",signed?5:1);
        const string help="greenford:help:tuccar:ciftci:";
        Set(help+"tie",Bond("ciftci","tuccar","trust")>=0?"Barıştı":"Mesafeli");
        Set(help+"state","settled");
        Set(help+"hour",Now);
        ChangeReputation("greenford",open?3:1);
        s.Player.Gold+=signed?8:5;
        // Gizli ödemeyi yalnız Tilda bilir. Tehditle alınan imza saygı getirmez, boşa çıkan tehdit yolu kapatmaz.
        string pressure=Get(LedgerId+":pressure");
        if(pressure!="forced" && !(pressure=="tried" && signed))RecordPeace("ledger","greenford",LedgerTitle,open?8:0,"ciftci");
        s.News.Sync();
        return true;
    }

    private Quest LedgerJournal()
    {
        (string who,string note)=LedgerStep switch
        {
            "inspect"=>("Tüccar ambarı","Yeşilgeçit’teki tüccar ambarında Tilda’nın hasat kaydını incele. "+string.Join(" · ",new[]{"Çuvallar","Kâtip masası","Terazi"}
                .Select((x,i)=>x+((LedgerEvidence & (1<<i))!=0?" (bulundu)":"")))),
            "merchant"=>("Tovin","Tilda’nın dokuz çuvalından ikişer avuç düşülmüş. Tovin’le konuş ve borcu kabul ettir. İmzalamazsa sayfanın kopyasını al."),
            "report"=>("Tilda",LedgerSignature=="signed"?"Tovin’in imzaladığı hesabı Tilda’ya götür. Borcun nasıl ödeneceğine birlikte karar verin.":"Defter sayfasının kopyasını Tilda’ya götür. Borcun nasıl ödeneceğine birlikte karar verin."),
            _=>("Tilda",Get(LedgerId+":journal"))
        };
        var q=new SideQuest(LedgerId,LedgerTitle,"Çiftçi Tilda her yıl ambara bıraktığından az un alıyor. Tüccar Tovin’in eski hasat kaydında bir yanlışlık olduğunu düşünüyor.",
            new QuestObjective("current",who,note,StoryCatalog.Greenford));
        if(LedgerStatus=="active")q.Start();
        else if(LedgerStatus=="completed")q.Complete(note);
        else q.Fail(note);
        return q;
    }
}
