using System.Text.Json;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public record PrivatePlace(string Owner,string Room,string Name,int LockDc,string Loot,int Value);
// Bir yerin yasası o yerin âdetinden gelir. Halkın ırkı hiçbir hesaba girmez.
public record LocalLaw(string Town,string Seat,string Custom,int FinePercent,int ReturnPercent,int Testimonies,int Duty,
    bool Bribe,string BribeLine,bool Hearing,string Cell,string Labour,PrivatePlace Home,int HomePercent=100);
public record WitnessVoice(string NpcId,string Saw,int? Attention=null,int? Talk=null,int? Discretion=null);

public sealed class JusticeData
{
    public static JusticeData Current { get; }=Load();
    public IReadOnlyDictionary<string,LocalLaw> Towns { get; private init; }=null!;
    public IReadOnlyDictionary<string,WitnessVoice> People { get; private init; }=null!;

    private static JusticeData Load()
    {
        using var stream=typeof(JusticeData).Assembly.GetManifestResourceStream("Justice.json")!;
        using var json=JsonDocument.Parse(stream);
        T[] Read<T>(string key)=>json.RootElement.GetProperty(key).Deserialize<T[]>(JsonSerializerOptions.Web)!;
        var data=new JusticeData { Towns=Read<LocalLaw>("towns").ToDictionary(x=>x.Town),People=Read<WitnessVoice>("people").ToDictionary(x=>x.NpcId) };
        foreach(var person in ResidentData.All)
            if(!data.People.ContainsKey(person.Person.NpcId) || !data.Towns.ContainsKey(person.Person.Settlement))
                throw new InvalidDataException(person.Person.NpcId);
        return data;
    }
}

// Olay, bilinmesi ve teşhis ayrı basamaklardır. Hidden: yalnız yapan bilir. Found: eksik fark edildi, yapan belirsiz.
public enum CrimeStage { Hidden, Found, Disputed, Misnamed, Named, Closed }

// View: clear yüzü tanıdı, shape birini gördü, wrong başka birine benzetti. Intent: report, warn, silent.
public sealed record Testimony(string Npc,string View,string Intent,int Due,bool Spotted,bool Spoken=false,bool Tried=false,string Suspect="");

public sealed record CrimeCase
{
    public int Id { get; init; }
    public string Town { get; init; }="";
    public string Kind { get; init; }="theft";
    public string Place { get; init; }="";
    public string Victim { get; init; }="";
    public string Goods { get; init; }="";
    public string Offer { get; init; }="";
    public int Value { get; init; }
    public int Gold { get; init; }
    public int Hour { get; init; }
    public bool Taken { get; init; }
    public bool Settled { get; init; } // Mal yerine döndü ya da el konuldu. Bedeli yeniden istenmez.
    public bool Innocent { get; init; } // Oyuncunun yapmadığı, üstüne atılan olay.
    public Testimony[] Witnesses { get; init; }=[];
    public CrimeStage Stage { get; init; }
    public CrimeStage Told { get; init; } // Oyuncunun son öğrendiği durum. Günlük bunu gösterir.
    public int FoundHour { get; init; }=-1;
    public int DoubtHour { get; init; }=-1;
    public int NamedHour { get; init; }=-1;
    public int ClosedHour { get; init; }=-1;
    public bool Dropped { get; init; }
    public int Fine { get; init; }
    public bool Argued { get; init; }
    public int Escapes { get; init; }
    public int Hunted { get; init; }
    public int HuntHour { get; init; }=-1;
    public string Fate { get; init; }="";
}
public sealed record JailTerm(string Town,int From,int Until,int[] Cases,bool Tried=false);

public sealed record LawAct(string Id,string Label,string Block="",NewsCheck? Check=null);
public sealed record LawResult(string Text,NewsRoll? Roll=null,int CaseId=0);

public sealed class LawRecord(string id,string title,string description,QuestObjective objective) : Quest(id,title,description,[objective])
{
    public override string KindName=>"ADLİ KAYIT";
}

// Bütün kural burada, ekran yalnız seçenek gösterir. Durum oturum bayraklarında tutulur ve yalnız eylem ya da saatle değişir.
// Kişisel korku ve saygı LivingWorld'dedir. Aranma onlardan ayrı bir kayıttır.
public sealed partial class Justice(GameSession session)
{
    public const int WatchedHours=72, DoubtHours=72, ColdHours=720, NoticeHours=720, GraceHours=24, NoticeFine=10;
    private const string Key="crime:case:";
    private readonly GameSession s=session;
    private readonly Dictionary<string,CrimeCase> _parsed=[];
    private Dictionary<string,string> F=>s.Flags;
    private int Now=>s.TotalHours;
    private int Number(string key,int fallback=0)=>int.TryParse(F.GetValueOrDefault(key),out int value)?value:fallback;
    public static LocalLaw Law(string town)=>JusticeData.Current.Towns[town];
    // Köprü yangınında ölen kaz, kasabanın töresinde de sayılmaz.
    public LocalLaw LawNow(string town)=>town=="birch" && Story.BirchFord.PashaDead(s)
        ? Law(town) with { Custom="Akhuş’ta hesap köprüde görülürdü. Şimdi Mabel’in masasında görülüyor.", BribeLine="Mabel altını suya attı." } : Law(town);
    internal static ResidentData Person(string npc)=>ResidentData.All.First(x=>x.Person.NpcId==npc);
    internal static string NameOf(string npc)=>Person(npc).Person.Name;
    public static string TownName(string town)=>town switch
    {
        "greenford"=>"Yeşilgeçit","citadel"=>"Kızılburç","windmill"=>"Yelhisar","amber"=>"Vaha Pazarı","port"=>"Altın Liman",
        "roots"=>"Kökiskele","birch"=>"Akhuş Köyü","reeds"=>"Sazlık Köyü","salt"=>"Tuz Yolu","slate"=>"Arduvaz","lantern"=>"Fenerli Maden",
        "ash"=>"Kül Yaylası","glacier"=>"Buzul Manastırı","frost"=>"Ayazçam","weir"=>"Saz Bentleri","coral"=>"Mercan Köprüleri",
        "bay"=>"Fener Koyu","aqueduct"=>"Kızıl Su Kemeri",_=>town
    };

    public CrimeCase[] Cases=>F.Where(x=>x.Key.StartsWith(Key,StringComparison.Ordinal)).Select(x=>Parse(x.Value)).OrderBy(x=>x.Id).ToArray();
    public CrimeCase Case(int id)=>Parse(F[Key+id]);
    private CrimeCase Parse(string raw)
    {
        if(!_parsed.TryGetValue(raw,out var found))_parsed[raw]=found=JsonSerializer.Deserialize<CrimeCase>(raw)!;
        return found;
    }
    private CrimeCase Store(CrimeCase c) { F[Key+c.Id]=JsonSerializer.Serialize(c); return c; }
    private int NextId()
    {
        int id=Number("crime:last")+1;
        F["crime:last"]=id.ToString();
        return id;
    }
    // Aynı kayıt yeniden yüklendiğinde tanığın kararı değişmez.
    private int Draw(string key,int range)
    {
        uint h=2166136261;
        foreach(char c in F.GetValueOrDefault("social:seed","")+"suç"+key)h=unchecked((h^c)*16777619);
        return (int)(h%range);
    }

    public CrimeCase? CaseOf(Item item)=>item.StolenCase>0 && F.ContainsKey(Key+item.StolenCase)?Case(item.StolenCase):null;
    private Item? GoodsOf(CrimeCase c)=>s.Player.Inventory.Items.FirstOrDefault(x=>x.StolenCase==c.Id);
    public bool HasGoods(CrimeCase c)=>c.Taken && !c.Settled && (c.Gold>0?s.Player.Gold>=c.Gold:GoodsOf(c)!=null);
    public static int Owed(CrimeCase c)=>c.Taken && !c.Settled?c.Value+c.Gold:0;

    // Boşalan bir yerin karakolu yoktur. Hesap, erzağının geldiği yerleşime geçer.
    public string Seat(string town)=>s.Living.Evacuated(town)?"greenford":town;
    public string SeatLabel(string town)=>town=="roots" && s.World.RootsMoved?"Düğüm meclisinin çadırı":Law(town).Seat;

    // Resmî bildirim muhafızla, ilanla, mektupla ya da loncayla gider. Sokak dedikodusu tutuklatmaz.
    private static bool Official(string channel)=>channel is "guard" or "official" or "letter" or "guild";
    public int NoticeHour(CrimeCase c,string town)
    {
        if(c.NamedHour<0)return int.MaxValue;
        if(town==c.Town || Seat(c.Town)==town)return c.NamedHour;
        if(c.Fine<NoticeFine)return int.MaxValue;
        return LivingWorld.Spread(c.Town,c.NamedHour,Official).TryGetValue(town,out var news)?news.Hour:int.MaxValue;
    }
    public CrimeCase[] Wanted(string town)=>s.Living.Evacuated(town)?[]:
        Cases.Where(c=>c.Stage==CrimeStage.Named && NoticeHour(c,town)<=Now).ToArray();
    public int Bill(string town)=>Wanted(town).Sum(c=>c.Fine+Owed(c));

    public bool Masked { get=>F.ContainsKey("crime:mask"); set { if(value)F["crime:mask"]="1"; else F.Remove("crime:mask"); } }

    internal void Tick()
    {
        foreach(var old in Cases.Where(c=>c.Stage!=CrimeStage.Closed))
        {
            var c=old;
            if(c.Stage==CrimeStage.Named)
            {
                if(Now-c.NamedHour>=NoticeHours && Jail?.Cases.Contains(c.Id)!=true)Close(c,"lapsed");
                continue;
            }
            if(c.Stage==CrimeStage.Hidden && c.Taken && Now>c.Hour && Missed(c))
            {
                c=c with { Stage=CrimeStage.Found,FoundHour=Now };
                // Kapıda kalan iz ancak sahibi eksiği görünce ifade kadar değer taşır.
                c=c with { Witnesses=c.Witnesses.Select(w=>w.Npc==""?w with { Due=Now+12 }:w).ToArray() };
            }
            if(c.Witnesses.Any(w=>!w.Spoken && w.Intent!="silent" && w.Due>=0 && w.Due<=Now))
            {
                c=c with { Witnesses=c.Witnesses.Select(w=>!w.Spoken && w.Intent!="silent" && w.Due>=0 && w.Due<=Now?w with { Spoken=true }:w).ToArray() };
                c=Judge(c);
            }
            if(c.Stage is CrimeStage.Disputed or CrimeStage.Misnamed && Now-c.DoubtHour>=DoubtHours)
            {
                if(c.Innocent) { Close(c,"cleared"); continue; }
                c=c with { Stage=CrimeStage.Found,Dropped=true };
            }
            int since=c.FoundHour>=0?c.FoundHour:c.Hour;
            if(c.Stage is CrimeStage.Hidden or CrimeStage.Found && Now-since>=ColdHours) { Close(c,"cold"); continue; }
            if(c!=old)Store(c);
        }
        Accuse();
    }

    // Eksiği sahibi, malın durduğu yere dönünce görür.
    private bool Missed(CrimeCase c)=>c.Kind=="purse"?Now-c.Hour>=12:
        Now-c.Hour>=48 || Person(c.Victim).Now(s).Place==c.Place;

    private CrimeCase Judge(CrimeCase c)
    {
        if(c.FoundHour<0)c=c with { FoundHour=Now };
        if(c.Dropped)return c with { Stage=CrimeStage.Found };
        int clear=c.Witnesses.Count(w=>w.Spoken && w.View=="clear"),wrong=c.Witnesses.Count(w=>w.Spoken && w.View=="wrong");
        if(clear-wrong>=Law(c.Town).Testimonies)return Name(c);
        var stage=clear>0?CrimeStage.Disputed:wrong>0?CrimeStage.Misnamed:CrimeStage.Found;
        return c with { Stage=stage,DoubtHour=stage==CrimeStage.Found?-1:c.DoubtHour<0?Now:c.DoubtHour };
    }

    // Ceza ve itibar kaybı teşhis anında bir kez yazılır. Sonraki tanıklar bunları artırmaz.
    private CrimeCase Name(CrimeCase c,bool confessed=false)
    {
        if(c.NamedHour>=0)return c;
        int convictions=Cases.Count(x=>x.Fate is "paid" or "returned-late" or "served" or "bribed");
        int start=(c.Kind switch {"home"=>8*Law(c.Town).HomePercent/100,"purse"=>6,_=>4})+(c.Taken?c.Value+c.Gold:0);
        int fine=Math.Max(2,start*Law(c.Town).FinePercent*(100+50*Math.Min(2,convictions))/10000);
        if(confessed)fine=Math.Max(1,fine/2);
        if(!confessed)
        {
            s.Living.ChangeReputation(c.Town,c.Taken?-8:-4);
            s.News.Blame(c.Victim);
        }
        if(c is { Town:"greenford",Kind:"theft",Taken:true } && !confessed)F["social:crime:theft"]="1";
        return c with { Stage=CrimeStage.Named,NamedHour=Now,FoundHour=c.FoundHour<0?Now:c.FoundHour,Fine=fine };
    }

    private CrimeCase Close(CrimeCase c,string fate)
    {
        if(c is { Town:"greenford",Kind:"theft" } && c.NamedHour>=0 && fate!="lapsed" && F.ContainsKey("social:crime:theft"))F["social:crime:settled"]="1";
        return Store(c with { Stage=CrimeStage.Closed,ClosedHour=Now,Fate=fate });
    }

    // Çuvalın altına kayan kantar taşı için Tilda oyuncuyu gösterir. Bu olay bir kez olur ve ceza doğurmaz.
    private void Accuse()
    {
        if(s.Day<5 || F.ContainsKey("crime:mistake") || !s.Story.PrologueCompleted || s.Story.IsFinished ||
            !s.Story.HasFlag("npc:tuccar:seen") || !s.Story.HasFlag("npc:ciftci:seen") || Cases.Any(c=>c.Town=="greenford"))return;
        F["crime:mistake"]="1";
        Store(new CrimeCase { Id=NextId(),Town="greenford",Place="market",Victim="tuccar",Goods="Kantar Taşı",Value=6,Hour=Now,Innocent=true,
            Stage=CrimeStage.Disputed,FoundHour=Now,DoubtHour=Now,Witnesses=[
                new("ciftci","clear","report",Now,true,true),new("hanci","wrong","report",Now,true,true,Suspect:"yolcu")] });
    }

    // Oyuncu yerleşime girince ya da oranın yasasına bakınca son durumu öğrenir.
    public void Learn(string town)
    {
        foreach(var c in Cases.Where(c=>c.Told!=c.Stage && (c.Town==town || Seat(c.Town)==town || c.Stage==CrimeStage.Closed || NoticeHour(c,town)<=Now)))
            Store(c with { Told=c.Stage });
    }

    public string Status(CrimeCase c)
    {
        string goods=c.Kind=="purse"?NameOf(c.Victim)+" kesesini arıyor":c.Goods+" eksik";
        return c.Told switch
        {
            CrimeStage.Hidden=>c.Witnesses.Any(w=>w.Spotted && w.Npc!="")?"Görüldün. Henüz ifade verilmedi.":"Bildiğin kadarıyla kimse fark etmedi.",
            CrimeStage.Found=>$"{goods}. Yapan bilinmiyor.",
            CrimeStage.Disputed=>c.Innocent?$"{goods}. Bir tanık seni, öteki başkasını gösterdi.":Law(c.Town).Testimonies>1 && !c.Witnesses.Any(w=>w.Spoken && w.View=="wrong")
                ?$"{goods}. Adın geçti, ikinci tanık aranıyor.":$"{goods}. Tanıklar farklı kişiler gösteriyor.",
            CrimeStage.Misnamed=>$"{goods}. {NameOf(c.Witnesses.First(w=>w.View=="wrong").Suspect)} haksız yere suçlanıyor.",
            CrimeStage.Named=>$"Aranıyorsun. Ceza {c.Fine} altın"+(Owed(c)>0?$", mal bedeli {Owed(c)} altın.":"."),
            _=>c.Fate switch
            {
                "returned"=>"Mal yerine döndü. Hesap kapandı.","bought"=>"Bedelini ödedin. Hesap kapandı.","paid"=>"Ceza ödendi. Hesap kapandı.",
                "returned-late"=>"Mal döndü, kalan ceza ödendi.","served"=>"Süreni doldurdun. Hesap kapandı.","bribed"=>"Kâğıt kayboldu. Hesap kapandı.",
                "cleared"=>"Aklandın. Kantar taşı çuvalın altından çıktı.","lapsed"=>"Bildirimin süresi doldu.",_=>"Kimse bulunamadı. Olay soğudu."
            }
        };
    }

    private string TimeNote(CrimeCase c)=>c.Told switch
    {
        CrimeStage.Named=>$"Bildirim {Math.Max(1,(c.NamedHour+NoticeHours-Now+23)/24)} gün sonra düşer. O güne kadar ulaştığı yerlerde durdurulursun.",
        CrimeStage.Disputed or CrimeStage.Misnamed=>$"Şüphe {Math.Max(1,c.DoubtHour+DoubtHours-Now)} saat sonra düşer.",
        CrimeStage.Found=>$"{Math.Max(1,(c.FoundHour+ColdHours-Now+23)/24)} gün yeni iz çıkmazsa olay kapanır.",
        _=>""
    };

    private string Remedy(CrimeCase c)
    {
        string seat=TownName(Seat(c.Town));
        return c.Told switch
        {
            CrimeStage.Named=>$"{seat}: {SeatLabel(Seat(c.Town))}. Öde, malı ver ya da teslim ol.",
            CrimeStage.Disputed=>c.Innocent?$"{seat}, KANUN ekranı: heybeni aç ya da itiraz et.":$"{seat}, KANUN ekranı: itiraz et ya da malı geri koy.",
            CrimeStage.Misnamed=>$"{seat}, KANUN ekranı: doğruyu söyle ya da suçsuzu aklayacak bir iz bırak.",
            _=>c.Taken && !c.Settled?$"{seat}, KANUN ekranı: malı yerine koyarsan ceza doğmaz.":"Yapman gereken bir şey yok."
        };
    }

    // Tanığın adı yalnız oyuncu onu gördüyse yazılır.
    public string WitnessNote(CrimeCase c)
    {
        var known=c.Witnesses.Where(w=>w.Npc!="" && w.Spotted).Select(w=>NameOf(w.Npc)).ToArray();
        bool hidden=c.Told>=CrimeStage.Disputed && c.Witnesses.Any(w=>!w.Spotted && w.Spoken);
        return (known.Length>0?"Tanık: "+string.Join(", ",known)+". ":"")+(hidden?"Adı verilmeyen bir ifade var.":"");
    }

    public static string What(CrimeCase c)=>c.Kind=="purse"?"Kese, "+NameOf(c.Victim):c.Goods;
    public static string Title(CrimeCase c)=>What(c)+" · "+TownName(c.Town);

    public IEnumerable<Quest> JournalQuests()
    {
        foreach(var c in Cases.OrderByDescending(x=>x.Id))
        {
            // Üstüne atılan suçu oyuncu, yerleşimde duyana kadar bilemez.
            if(c.Innocent && c.Told==CrimeStage.Hidden)continue;
            var law=Law(c.Town);
            string reach=c.Told==CrimeStage.Named?"Yetkili: "+string.Join(", ",JusticeData.Current.Towns.Keys.Where(t=>NoticeHour(c,t)<=Now && Seat(t)==t).Take(4).Select(TownName))+". ":"";
            var q=new LawRecord("crime-"+c.Id,Title(c),$"{Status(c)} {WitnessNote(c)}".TrimEnd()+" "+reach+LawNow(c.Town).Custom,
                new("law",SeatLabel(Seat(c.Town)),Remedy(c),s.Living.Home(Seat(c.Town))));
            q.Start();
            if(c.Told==CrimeStage.Closed)q.Complete(Status(c));
            else q.Remark(TimeNote(c));
            yield return q;
        }
    }

    // Teşhis edilen oyuncuya o yerin tezgâhı kapanır. Yiyecek, ilaç, oda, meşale ve hançer açık kalır.
    internal string TradeBlock(string town)=>Cases.Any(c=>c.Stage==CrimeStage.Named && c.Town==town)?"Tezgâh sana kapalı. Önce hesabını kapat.":"";
    internal string SellBlock(string town,Item item)=>CaseOf(item) is not { } c || town=="" ? "" :
        c.Town==town?"Bu malın sahibi burada.":NoticeHour(c,town)<=Now && c.Stage==CrimeStage.Named?"Malın ilanı buraya ulaştı.":"";
}
