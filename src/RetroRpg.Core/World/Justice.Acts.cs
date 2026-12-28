using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.World;

public sealed record Watcher(string Npc,bool Near,int Dc);
public sealed record CrimePlan(string Kind,string Town,string Place,string Victim,string Target,string Goods,int Value,int Gold,
    Watcher[] Watchers,int Lock,string Block,ShopOffer? Offer=null);

public sealed partial class Justice
{
    private bool Light=>s.Hour is >=6 and <18;
    public int Stealth=>WorldEncounter.CheckBonus(s.Player,BackgroundStat.Dexterity)+(s.Player.Class.Id=="rogue"?2:0);
    private bool HasPicks=>s.Player.Inventory.Items.OfType<QuestItem>().Any(x=>x.QuestKey=="tool:lockpicks");
    private static int Attention(string npc)=>JusticeData.Current.People[npc].Attention ?? NewsCatalog.People[npc].Traits.Curiosity;
    private static int Talk(string npc)=>JusticeData.Current.People[npc].Talk ?? NewsCatalog.People[npc].Traits.Talkativeness;
    private static int Discretion(string npc)=>JusticeData.Current.People[npc].Discretion ?? NewsCatalog.People[npc].Traits.Discretion;
    private int Heat(string town)=>Math.Min(2,Cases.Count(c=>c.Town==town && !c.Innocent && c.FoundHour>=0 && Now-c.FoundHour<240));

    // Yalnız o saatte orada olan kişi görür. Gündüz meydandaki biri tezgâhı ve kapıyı uzaktan seçebilir.
    private Watcher[] Watch(string town,string place,string victim,string kind)
    {
        List<Watcher> found=[];
        foreach(var data in ResidentData.All.Where(x=>x.Person.Settlement==town))
        {
            string npc=data.Person.NpcId,at=data.Now(s).Place;
            bool near=at==place,across=!near && kind!="purse" && at=="square" && Light;
            if(!near && !across)continue;
            int dc=11+(Attention(npc)-50)/10+(npc==victim?3:0)-(near?0:4)-(!Light && at!="inn"?3:0)
                -(kind=="home" && s.Hour<6?3:0)-(town=="greenford" && at=="square" && GreenfordDay.Raining(s)?2:0)+(Masked && Light?2:0)+2*Heat(town);
            found.Add(new(npc,near,Math.Clamp(dc,5,19)));
        }
        return found.OrderByDescending(x=>x.Dc).ToArray();
    }

    private string Common(string town,Func<CrimeCase,bool> same)
    {
        if(s.Living.Evacuated(town))return "Yerleşim boşaldı.";
        if(Jail!=null)return "Hücredesin.";
        if(Cases.Any(c=>c.Town==town && c.Stage==CrimeStage.Named))return "Burada aranıyorsun. Herkes elini izliyor.";
        return Cases.Any(c=>c.Town==town && c.Stage!=CrimeStage.Closed && same(c))?"Bunun hesabı hâlâ açık.":"";
    }
    private string Cooling(string key,int hours)
    {
        int left=Number("crime:try:"+key,-hours)+hours-Now;
        return left>0?$"Göz önünde. {left} saat bekle.":"";
    }
    private static string First(params string[] blocks)=>blocks.FirstOrDefault(x=>x!="") ?? "";

    public string TownOf(string location)=>s.Living.ShopTown(location);
    // Tezgâhın sahibi yerinde değilse alışveriş kutuya bırakılan parayla sürer.
    public bool Attended(string location,LocationService service)=>!CanSteal(location) ||
        Person(Keeper(TownOf(location),service)).Now(s).Place==(service==LocationService.Blacksmith?"blacksmith":"market");
    public bool CanSteal(string location)=>TownOf(location)!="" && !location.StartsWith("stall:");
    private static string Keeper(string town,LocationService service)=>(town,service) switch
    {
        ("greenford",_)=>"tuccar",("citadel",LocationService.Blacksmith)=>"citadel-yoldas",_=>town+"-yerli"
    };

    public CrimePlan PlanTheft(string location,LocationService service,ShopOffer offer)
    {
        string town=TownOf(location),place=service==LocationService.Blacksmith?"blacksmith":"market",victim=Keeper(town,service);
        string block=First(Common(town,c=>c.Offer==offer.Id),s.Living.Stock(location,offer.Id)<=0?"Tezgâhta kalmadı.":"",
            new ShopService().AlreadyOwned(s.Player,offer)?"Çantanda zaten var.":"",Cooling(town+":"+place,WatchedHours));
        return new("theft",town,place,victim,location,offer.Name,offer.Price,0,Watch(town,place,victim,"theft"),0,block,offer);
    }

    public CrimePlan PlanPurse(string npc)
    {
        var person=Person(npc);
        string town=person.Person.Settlement,place=person.Now(s).Place;
        return new("purse",town,place,npc,npc,"Kese",0,3+Draw("kese"+npc,6),Watch(town,place,npc,"purse"),0,
            First(Common(town,c=>c.Victim==npc && c.Kind=="purse"),Cooling("purse:"+npc,WatchedHours*4)));
    }

    public CrimePlan PlanHome(string town)
    {
        var home=Law(town).Home;
        return new("home",town,home.Room,home.Owner,home.Name,home.Loot,home.Value,0,Watch(town,home.Room,home.Owner,"home"),
            home.LockDc-(HasPicks?3:0),First(Common(town,c=>c.Kind=="home"),Cooling("home:"+town,WatchedHours*4)));
    }

    public CrimePlan Refresh(CrimePlan p)=>p.Kind switch
    {
        "purse"=>PlanPurse(p.Victim),"home"=>PlanHome(p.Town),
        _=>PlanTheft(p.Target,p.Place=="blacksmith"?LocationService.Blacksmith:LocationService.Market,p.Offer!)
    };

    // Ekrandaki sayı ile zarı çözen sayı aynıdır. Kimse yoksa ve kilit yoksa zar atılmaz.
    public NewsCheck? Check(CrimePlan p)
    {
        int dc=p.Watchers.Select(x=>x.Dc).Append(p.Lock).Max();
        return dc==0?null:new("Çeviklik",Stealth,dc);
    }

    public string[] Risks(CrimePlan p)
    {
        List<string> lines=[];
        if(p.Lock>0)lines.Add(HasPicks?"Kapı kilitli. Maymuncuk işini kolaylaştırıyor.":"Kapı kilitli. Maymuncuğun yok.");
        foreach(var w in p.Watchers.Take(3))
            lines.Add($"{NameOf(w.Npc)} · {(w.Near?"yanında":"meydandan görebilir")}{(w.Npc==p.Victim?" · malın sahibi":"")}");
        if(p.Watchers.Length>3)lines[^1]+=$" · ve {p.Watchers.Length-3} kişi daha";
        if(p.Watchers.Length==0)lines.Add("Çevrede kimse yok. Eksik, sahibi dönünce fark edilir.");
        lines.Add(Masked?Light?"Yüzün örtülü. Tanınman zor, ama gündüz dikkat çeker.":"Yüzün örtülü. Tanınman zor.":"Yüzün açık. Seni gören tanır.");
        return [.. lines];
    }

    private string View(string npc,bool near,bool inside,out string suspect,string victim,IEnumerable<string> scene)
    {
        suspect="";
        bool knows=s.Story.HasFlag($"npc:{npc}:seen");
        if(!Masked && (near?Light || inside || knows:knows && Attention(npc)>=55))return "clear";
        int imagination=NewsCatalog.People[npc].Traits.Embellishment;
        string? other=ResidentData.All.Select(x=>x.Person).Where(x=>x.Settlement==Person(npc).Person.Settlement && x.NpcId!=npc && x.NpcId!=victim && !scene.Contains(x.NpcId))
            .Select(x=>x.NpcId).OrderBy(x=>x=="yolcu"?0:1).FirstOrDefault();
        if(imagination<40 || other==null || Draw($"benzetme{npc}{s.TotalHours}",100)>=imagination)return "shape";
        suspect=other;
        return "wrong";
    }

    // Konuşkanlık, sır tutma, oyuncuyla bağ, korku, saygı ve yerel âdet birlikte belirler.
    public int Tendency(string npc,string victim,string town)
    {
        var own=s.Living.PersonStanding(npc);
        double score=45+(Talk(npc)-50)*.4+(50-Discretion(npc))*.4+Law(town).Duty-s.Living.Relation(npc,"trust")*.3-s.Living.Relation(npc,"closeness")*.2
            -Math.Min(40,own.Fear)-own.Respect*.2;
        if(npc!=victim)score+=s.Living.Bond(npc,victim,"trust")*.25;
        else score+=40;
        return (int)Math.Round(score);
    }

    public LawResult Commit(CrimePlan asked,IDiceRoller dice)
    {
        var p=Refresh(asked);
        if(p.Block!="")return new(p.Block);
        NewsRoll? roll=Check(p) is { } check?LivingWorld.Check(check,dice):null;
        int total=roll==null || roll.Die.IsNaturalTwenty?99:roll.Die.IsNaturalOne?-99:roll.Die.Total;
        bool opened=total>=p.Lock,taken=opened && roll?.Die.IsNaturalOne!=true;
        var seen=p.Watchers.Where(w=>total<w.Dc).ToArray();
        F["crime:try:"+(p.Kind switch {"purse"=>"purse:"+p.Victim,"home"=>"home:"+p.Town,_=>p.Town+":"+p.Place})]=Now.ToString();
        if(!taken && seen.Length==0)return new("Kilit açılmadı. Kimse duymadı.",roll);

        int id=NextId();
        List<Testimony> witnesses=[];
        int wisdom=10+WorldEncounter.CheckBonus(s.Player,BackgroundStat.Wisdom);
        foreach(var w in seen)
        {
            string view=View(w.Npc,w.Near,p.Place is "inn" or "local" || char.IsDigit(p.Place[0]),out string suspect,p.Victim,seen.Select(x=>x.Npc));
            int score=Tendency(w.Npc,p.Victim,p.Town);
            string intent=score>=48?"report":score>=30?"warn":"silent";
            witnesses.Add(new(w.Npc,view,intent,intent=="silent"?-1:Now+(intent=="warn"?24:w.Npc==p.Victim?3:LivingWorld.LocalNewsHours),
                w.Near || wisdom>=10+(Discretion(w.Npc)-50)/10,Suspect:suspect));
        }
        // Zorlanan kapı iz bırakır. Oyuncuyu tanımayan biri o izi kimseye bağlayamaz.
        if(taken && p.Kind=="home" && roll is { Die.RawValue:<=6 } && !Masked && s.Story.HasFlag($"npc:{p.Victim}:seen"))
            witnesses.Add(new("","clear","report",-1,false));

        if(taken && p.Offer!=null)
        {
            var item=p.Offer.CreateItem();
            item.StolenCase=id;
            s.Player.Inventory.Add(item);
            s.Living.TakeStock(p.Target,p.Offer.Id);
        }
        else if(taken && p.Kind=="home")s.Player.Inventory.Add(new Valuable(p.Goods,p.Value) { StolenCase=id });
        else if(taken)s.Player.Gold+=p.Gold;

        Store(new CrimeCase { Id=id,Town=p.Town,Kind=p.Kind,Place=p.Place,Victim=p.Victim,Goods=p.Goods,Offer=p.Offer?.Id ?? "",
            Value=taken?p.Value:0,Gold=taken?p.Gold:0,Hour=Now,Taken=taken,Witnesses=[.. witnesses] });

        string gain=!taken?p.Kind=="home"?"Kapı açılmadı.":"Elin yarı yolda kaldı.":p.Kind=="purse"?$"Keseden {p.Gold} altın aldın.":p.Goods+" sende.";
        string[] spotted=witnesses.Where(w=>w.Npc!="" && w.Spotted).Select(w=>NameOf(w.Npc)).ToArray();
        string eyes=spotted.Length>0?" "+string.Join(" ve ",spotted)+" seni gördü.":witnesses.Any(w=>w.Npc!="")?" Arkanda bir kapı kapandı.":" Kimse görmedi.";
        return new(gain+eyes,roll,id);
    }

    // Aynı olayı gören veya malı çalınan kişiyle konuşma.
    public CrimeCase? CaseWith(string npc)=>Cases.LastOrDefault(c=>!c.Innocent && c.Stage is not (CrimeStage.Closed or CrimeStage.Named) &&
        c.Witnesses.Any(w=>w.Npc==npc && w.Spotted));

    public string WitnessLine(CrimeCase c,string npc)
    {
        var w=c.Witnesses.First(x=>x.Npc==npc);
        string saw=JusticeData.Current.People[npc].Saw;
        if(!c.Taken)saw="Elini geri çektin, ama gördüm.";
        if(w.View!="clear")saw="Birini gördüm. Sen miydin, emin değilim.";
        return saw+(w.Spoken?" İfademi verdim.":w.Intent switch
        {
            "warn"=>$" Geri koyarsan susarım. {Math.Max(1,w.Due-Now)} saatin var.",
            "report"=>$" {Math.Max(1,w.Due-Now)} saat sonra yetkiliye haber vereceğim.",_=>" Kimseye söylemeyeceğim."
        });
    }

    public LawAct[] WitnessActs(int id,string npc)
    {
        var c=Case(id);
        var w=c.Witnesses.First(x=>x.Npc==npc);
        string done=w.Spoken?"İfadesini verdi.":w.Intent=="silent"?"Zaten susuyor.":w.Tried?"Kararını verdi.":"";
        string name=NameOf(npc);
        List<LawAct> acts=[];
        if(c.Taken && !c.Settled)
        {
            acts.Add(new("return",c.Gold>0?$"Geri ver · {c.Gold} altın":"Malı geri ver",HasGoods(c)?"":"Mal sende değil"));
            if(c.Kind=="theft" && npc==c.Victim)
                acts.Add(new("buy",$"Bedelini öde · {c.Value+2} altın",s.Player.Gold<c.Value+2?$"{c.Value+2-s.Player.Gold} altın eksik":""));
        }
        int trust=s.Living.Relation(npc,"trust");
        acts.Add(new("persuade","Susmasını iste",done,new("İkna",WorldEncounter.CheckBonus(s.Player,BackgroundStat.Charisma),
            10+NewsCatalog.People[npc].Traits.Skepticism/10-Math.Clamp(trust/20,-3,3)+(npc==c.Victim?3:0))));
        int price=4+(c.Value+c.Gold)/2;
        acts.Add(new("pay",$"Sus payı ver · {price} altın",First(done,npc==c.Victim || Discretion(npc)>=70?$"{name} para almaz":"",s.Player.Gold<price?$"{price-s.Player.Gold} altın eksik":"")));
        var contest=s.Living.Contest(npc);
        acts.Add(new("threat","Tehdit et",First(done,contest.BlockReason),contest.CanRoll?contest.Check:null));
        return [.. acts];
    }

    public LawResult ActWitness(int id,string npc,string act,IDiceRoller dice)
    {
        var option=WitnessActs(id,npc).Single(x=>x.Id==act);
        if(option.Block!="")return new(option.Block+".",null,id);
        var c=Case(id);
        string name=NameOf(npc);
        void Change(string intent,int due)=>Store(c with { Witnesses=c.Witnesses.Select(w=>w.Npc==npc?w with { Tried=true,Intent=intent,Due=due }:w).ToArray() });
        switch(act)
        {
            case "return": return GiveBack(id);
            case "buy":
                s.Player.Gold-=c.Value+2;
                if(GoodsOf(c) is { } bought)bought.StolenCase=0;
                Close(c with { Settled=true },"bought");
                return new($"{name} parayı saydı. “Bir dahaki sefere önce bunu yap.”",null,id);
            case "pay":
                s.Player.Gold-=4+(c.Value+c.Gold)/2;
                Change("silent",-1);
                return new($"{name} parayı aldı ve başını çevirdi.",null,id);
        }
        var roll=act=="threat"?s.Living.PressWitness(c.Town,npc,dice)!:LivingWorld.Check(option.Check!,dice);
        Change(roll.Passed?"silent":"report",roll.Passed?-1:Now+1);
        return new(roll.Passed?act=="threat"?$"{name} geri çekildi. Kimseye anlatmayacak.":$"{name} başını salladı. “Bu kez görmedim.”"
            :$"{name} seni dinledi, sonra {SeatLabel(Seat(c.Town))} yönüne baktı. Bir saate kalmaz anlatır.",roll,id);
    }

    // İfade kesinleşmeden dönen mal için ceza yazılmaz.
    public LawResult GiveBack(int id)
    {
        var c=Case(id);
        if(c.Stage is CrimeStage.Named or CrimeStage.Closed || !HasGoods(c))return new("Bu mal artık böyle geri verilemez.",null,id);
        bool quiet=c.Stage==CrimeStage.Hidden && !c.Witnesses.Any(w=>w.Npc!="");
        Restore(c);
        if(!quiet)s.Living.ChangeReputation(c.Town,-2);
        Close(c with { Settled=true },"returned");
        return new(quiet?"Malı kimse görmeden yerine koydun.":"Malı geri verdin. Hesap burada kapandı, ama görenler unutmadı.",null,id);
    }
    private void Restore(CrimeCase c)
    {
        if(c.Gold>0)s.Player.Gold-=c.Gold;
        else if(GoodsOf(c) is { } item)
        {
            s.Player.Equipment.Unequip(item);
            s.Player.Inventory.Remove(item);
            if(c.Offer!="")s.Living.ReturnStock(c.Town,c.Offer);
        }
    }
}
