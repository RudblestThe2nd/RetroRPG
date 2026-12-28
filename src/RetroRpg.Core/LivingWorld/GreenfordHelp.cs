namespace RetroRpg.Core.World;

public record VillageHelp(string From,string To,int Hour,string Ask,string Yes,string No,string Done);
public record VillageMeeting(VillageHelp Job,int Started,string State,string Tie,int Trust,int Reverse);

public sealed partial class LivingWorld
{
    private static readonly VillageHelp[] Jobs=[
        new("hanci","yolcu",8,"Zarek, odunu içeri taşımama yardım eder misin?",
            "Sen kapıyı tut. Şu iri kütük benim.","Bugün kendi yüküm bana yetiyor.",
            "Zarek odunu taşıdı. Vark da onun yırtık heybesini dikti."),
        new("sifaci","emine",12,"Marta, şu otları ayıklarken bana bir el verir misin?",
            "Olur. Sarı sapları ayırıyorum.","Ellerim dolu. Bugün yetişemem.",
            "İkisi akşam için bir sepet şifalı ot ayırdı."),
        new("tuccar","ciftci",14,"Tilda, tezgâhı kapatırken hesaplara birlikte bakalım mı?",
            "Getir defteri. Tartıyı da önüme koy.","O defteri benim önüme bir daha koyma.",
            "Tilda tarttı, Tovin kaydetti. İlk kez hesapları aynı çıktı."),
        new("tuccar","yolcu",15,"Zarek, son yükü ambara beraber götürelim mi?",
            "Olur. Önce dikişlerine bakalım.","Başka birini bul. Eksik çıkarsa yine bana kalır.",
            "Çuvalları birlikte saydılar. Bu kez teslimi ikisi de imzaladı."),
        new("hanci","tuccar",18,"Şu kapının menteşesini tutabilir misin, Tovin?",
            "Pimi de ben getirdim. Kaldır biraz.","Önce şu eski hesabı kapatalım.",
            "Kapı artık gıcırdamıyor. İkisi de yedek anahtar taşıyor.")
    ];

    private static string HelpKey(VillageHelp j)=>"greenford:help:"+j.From+":"+j.To+":";
    public IEnumerable<VillageMeeting> Meetings()
    {
        foreach(var job in Jobs)
        {
            var j=job;
            string key=HelpKey(j);
            int hour=Number(key+"hour",-1);
            if(hour<0)continue;
            string tie=Get(key+"tie","Tanışık");
            if(Get(key+"state")=="settled")
                j=j with {Ask="On sekiz avucu da aldın mı, Tilda?",Yes=tie=="Barıştı"?
                    "Aldım. Gelecek hasatta defteri birlikte tutalım.":"Aldım. Bundan sonra tartarken ben de burada olacağım.",
                    Done="Eski hasat hesabı kapandı."};
            if(tie=="Ortak" && Number(key+"count")>2)
                j=j with {Ask="Bugün de işi bölüşelim mi?",Yes="Sen tart, ben taşıyayım. Sonra değişiriz.",
                    Done="Bu kez pazarı birlikte topladılar. Kazancı da işi de paylaştılar."};
            yield return new(j,hour,Get(key+"state"),tie,
                Bond(j.From,j.To,"trust"),Bond(j.To,j.From,"trust"));
        }
    }

    private void GreenfordHelpTick()
    {
        foreach(var j in Jobs)
        {
            if(s.Hour!=j.Hour && s.Hour!=j.Hour+1)continue;
            string key=HelpKey(j);
            int age=Now-Number(key+"hour",-1000);
            string state=Get(key+"state");
            if(s.Hour==j.Hour)
            {
                if(age<48 || state=="asked")continue;
                string Place(string id)=>ResidentData.All.Single(x=>x.Person.NpcId==id).Usual(s).Place;
                string a=Place(j.From),b=Place(j.To);
                if(a!=b && !(a=="market" && b=="square"))continue;
                if(Get(key+"tie")=="Küs" && Bond(j.To,j.From,"trust")<0 && age<168)continue;
                Set(key+"hour",Now);
                Set(key+"state","asked");
                continue;
            }
            if(age!=1 || state!="asked")continue;
            int trust=Bond(j.To,j.From,"trust");
            bool accepts=trust>=0;
            Set(key+"state",accepts?"done":"refused");
            if(!accepts)
            {
                if(Get(key+"tie")!="Küs")
                {
                    ChangeBond(j.From,j.To,"trust",-3);
                    ChangeBond(j.To,j.From,"closeness",-2);
                }
                Set(key+"tie","Küs");
                continue;
            }
            int count=Number(key+"count")+1;
            Set(key+"count",count);
            if(count<=3)
            {
                ChangeBond(j.From,j.To,"trust",4);
                ChangeBond(j.To,j.From,"trust",3);
                ChangeBond(j.From,j.To,"closeness",3);
                ChangeBond(j.To,j.From,"closeness",3);
            }
            bool friends=Math.Min(Bond(j.From,j.To,"trust"),Bond(j.To,j.From,"trust"))>=50;
            Set(key+"tie",count>=2 && j.From=="tuccar"?"Ortak":friends?"Dost":"Yardımlaşıyor");
        }
    }
}
