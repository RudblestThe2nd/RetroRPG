using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Gecenin akışı: uyku başlar, en çok bir olay ortasında keser, kalan uyku sürer.
// Her basamak saatini, iyileşmesini ve sonucunu tek kayıtta kapatır. Yükleme hiçbirini yeniden işletmez.
public sealed partial class Camp
{
    public static CampPlan[] Plans { get; }=[
        new("sleep","Derin uyu",RestHours,"Baskın gelirse hazırlıksız yakalanırsın: −3 CAN ve zarlar 3 zorlaşır."),
        new("watch","Bölerek uyu, arada nöbet tut",RestHours+WatchHours,"Daha uzun sürer. Gelen kim olursa olsun önce sen görürsün.")];
    private static bool Dark(int hour)=>hour%24 is >=20 or <6;
    private static CampPlan PlanOf(string id)=>Plans.First(x=>x.Id==id);
    // Nöbet eğitimi almış biri bölünmüş uykuyu bir saat kısaltır.
    public int Length(string plan)=>(plan=="watch"?RestHours+s.Factions.WatchHours:RestHours)+Faith.SleepHours(s);
    // Soğuk yerde ateşsiz uyku yarı dinlendirir. Ateş her yerde bedava yakılabildiği için tam uyku hep açıktır.
    public bool Freezing=>(Place.Cold || (Night?.Cold ?? Air.Cold)) && !Lit;

    private bool CampaignWaits=>StoryCatalog.CampaignEvents.Contains(StoryDirector.EventOnSearch(s,s.CurrentHex));
    private string PatrolTown=>s.Justice.Confronts(Near(4))?Near(4):"";

    public CampOdds Odds(string plan)
    {
        if(s.Story.IsFinished)return new(0,0,0,0,0,"Yollarda tehlike yok.");
        if(Number("camp:last",-EventGap)+EventGap>Now)return new(0,0,0,0,0,"Geçen gece yeterince olay oldu. Bu gece çevre sakin.");
        var n=Night;
        string fire=n?.Fire ?? "";
        T By<T>(T none,T small,T big)=>fire switch {"small"=>small,"big"=>big,_=>none};
        int trace=Followed?10:0;
        bool quiet=Settled || OnWater || Tile.IsForcedCombat || CampaignWaits;
        bool rested=Now-Number("camp:raid",-RaidGap)>=RaidGap && !quiet;
        bool danger=Tile.IsDangerous;
        bool canApproach=!OnWater && !CampaignWaits && !Tile.IsForcedCombat;
        int law=canApproach && (PatrolTown!="" || s.Justice.HunterDue)?By(5,20,40)+trace:0;
        int beast=rested && Dark(s.Hour+Length(plan)/2)?Math.Max(0,(danger?14:6)+By(10,0,-12))/(s.Factions.KnowsBeasts?2:1):0;
        int outlaw=rested && Place.Outlaw!="" && !s.Factions.OutlawsKeepAway && !s.Living.Feared(s.CurrentHex)?Math.Max(0,(danger?8:3)+By(-6,0,8)+trace):0;
        // Ağır havada yola çıkan azdır, siste yaklaşan geç görülür.
        if(Air.Severe) { outlaw/=2; beast/=2; }
        if(Air==Sky.Fog) { if(outlaw>0)outlaw+=4; if(beast>0)beast+=4; }
        int visitor=quiet || Place.Visitor=="" || Near(6)=="ash" && s.Living.Evacuated("ash")?0:By(0,18,34)/(Air.Severe?2:1);
        beast=Faith.Beasts(s,beast);
        int dream=n is { Calm:true } or { Effect:"calm" } || Faith.Calm(s)?0:8+(Freezing?8:0)+(Tile.Biome==Biome.Corrupted?20:0);
        // Gecelerin en az beşte biri olaysız geçer.
        outlaw=Math.Min(outlaw,Math.Max(0,80-law-beast));
        dream=Math.Min(dream,Math.Max(0,80-law-beast-outlaw));
        visitor=Math.Clamp(80-law-beast-outlaw-dream,0,visitor);
        return new(law,beast,outlaw,visitor,dream);
    }

    public string OddsText(string plan)
    {
        var o=Odds(plan);
        if(o.Calm!="")return o.Calm;
        var parts=new (string Name,int Value)[]{(PatrolTown!=""?"devriye":"ödül avcısı",o.Law),("hayvan",o.Beast),("haydut",o.Outlaw),("ziyaretçi",o.Visitor),("kâbus",o.Nightmare)}
            .Where(x=>x.Value>0).Select(x=>$"{x.Name} %{x.Value}").ToArray();
        return parts.Length==0?"Bu gece kimse beklenmiyor.":"Olabilecekler: "+string.Join(", ",parts)+".";
    }

    public string RestText(string plan)
    {
        var p=PlanOf(plan);
        int hours=Length(p.Id);
        return $"{hours} saat, {(s.Hour+hours)%24:00}.00’de uyanırsın. "+(Freezing?"Ateşsiz ve soğuk: eksik canın ve gücün yarısı dolar.":"Canın ve sınıf gücün tamamen dolar.");
    }

    public CampResult Sleep(string plan)
    {
        if(Night is { Stage:not CampStage.Camp })return new("Gece çoktan başladı.");
        var p=PlanOf(plan);
        var odds=Odds(plan);
        var n=Current with { Plan=plan,Left=Length(plan),Cold=Air.Cold };
        if(plan=="watch")Faith.Watched(s);
        string kind=Pick(odds,Draw("olay"+n.Id,100));
        if(kind=="")return Finish(n,Place.Quiet[Draw("sakin"+n.Id,Place.Quiet.Length)]);

        // İlk yarı burada kapanır. Olay hangi yoldan biterse bitsin bu bölüm bir daha işlemez.
        int half=Length(plan)/2;
        n=Recover(n,false);
        Pass(half);
        n=n with { Stage=CampStage.Event,Event=kind,Left=Length(plan)-half };
        F["camp:last"]=Now.ToString();
        if(kind=="law")
        {
            if(PatrolTown is { Length:>0 } town)n=n with { Event="patrol",Town=town,Mark=Escapes(town) };
            else if(s.Justice.MeetHunter())n=n with { Event="hunter" };
            // Uyurken bildirim düştüyse gelen olmaz.
            else return Finish(n with { Event="",Stage=CampStage.Camp },"Uzakta bir fener dolaştı ama sana doğru gelmedi.");
        }
        if(n.Event is "beast" or "outlaw")
        {
            F["camp:raid"]=Now.ToString();
            bool ready=plan=="watch" || n.Effect=="alert" || s.Companions.Watcher!=null;
            if(!ready)s.Player.ReceiveDamage(Math.Min(3,s.Player.Health-1));
            n=n with { Surprised=!ready };
        }
        Store(n);
        return new("");
    }

    public string PickForQa(string plan)=>PickForTest(plan);
    // Testler dağılımı geceyi oynatmadan aynı çekilişten ölçer.
    internal string PickForTest(string plan)=>Pick(Odds(plan),Draw("olay"+Current.Id,100));

    private static string Pick(CampOdds o,int draw)
    {
        foreach(var (kind,chance) in new[]{("law",o.Law),("beast",o.Beast),("outlaw",o.Outlaw),("visitor",o.Visitor),("nightmare",o.Nightmare)})
        {
            if(draw<chance)return kind;
            draw-=chance;
        }
        return "";
    }

    private CampNight Recover(CampNight n,bool last)
    {
        var p=s.Player;
        int hp=p.MaxHealth-p.Health,power=p.MaxPowerPoints-p.PowerPoints;
        // Tam uyku: yarı, sonra kalan. Soğukta eksiğin toplam yarısı dolar.
        (int part,int of)=(Freezing,last,n.Event!="") switch { (false,true,_)=>(1,1),(false,false,_)=>(1,2),(true,false,_)=>(1,4),(true,true,true)=>(1,3),_=>(1,2) };
        int heal=(hp*part+of-1)/of,gain=(power*part+of-1)/of;
        p.Heal(heal);
        p.RestorePowerPoints(gain);
        return n with { Healed=n.Healed+heal,Power=n.Power+gain };
    }

    // Uyku burada biter: kalan saat, kalan iyileşme ve bir gecelik dinlenme tam bir kez işler.
    private CampResult Finish(CampNight n,string line)
    {
        n=Recover(n,true);
        var hurt=s.Player.Injuries.All.ToArray();
        bool cold=Freezing;
        // Kayıt saat ilerlemeden kapanır. Yarıda kalan bir uyku ikinci kez bitirilemez.
        End();
        F["camp:count"]=n.Id.ToString();
        Pass(n.Left);
        s.Player.Injuries.Rest(cold);
        s.Player.Injuries.Pass(Faith.WoundHours(s,Now));
        Faith.Slept(s,n.Event=="nightmare");
        s.Companions.Rest(cold);
        BellQuest.Rest(s);
        // Yolda geçen geceyi gruplar sorabilir.
        if(!Settled && !OnWater)
        {
            F["camp:slept:"+Tile.Biome]=Now.ToString();
            if(n.Plan=="watch")F["camp:watched"]=Now.ToString();
        }
        string gain=n.Healed>0 || n.Power>0?$"Dinlendin. +{n.Healed} CAN, +{n.Power} SINIF GÜCÜ.":"Zaten tamamen dinlenmişsin.";
        gain+=string.Concat(hurt.Select(x=>s.Player.Injuries.At(x.Part) is not { } left?$" {x.Name} kapandı.":
            left.Open?$" {left.Name} sarılmayı bekliyor.":$" {left.Name}: {left.Left} saat kaldı."));
        // Uyandığında ateş sönmüştür, külü ise yerinde durur.
        if(n.Ash)Store(new CampNight { Id=n.Id+1,Road=n.Road,Ash=true });
        return new((line==""?"":line+" ")+gain);
    }

    public CampResult Resume()
    {
        if(Night is not { Stage:CampStage.Resolved } n)return new("Uyku zaten bitti.");
        return Finish(n,"");
    }

    private int Escapes(string town)=>s.Justice.Cases.Where(c=>c.Town==town || s.Justice.Seat(c.Town)==town).Sum(c=>c.Escapes);

    // Devriye ve avcı kendi ekranında çözülür. Dönüşte kampın ne durumda olduğuna burada karar verilir.
    public bool Settle()
    {
        if(Night is not { } n)return false;
        if(n is { Stage:CampStage.Event,Event:"patrol" })
        {
            if(Escapes(n.Town)>n.Mark) { End(); return false; }
            if(!s.Justice.Confronts(n.Town))Store(n with { Stage=CampStage.Resolved,Note="Devriyenin feneri uzaklaştı." });
        }
        else if(n is { Stage:CampStage.Event,Event:"hunter" } && s.Justice.Hunter==null)
            Store(n with { Stage=CampStage.Resolved,Note="Ödül avcısı gitti, ayak sesi duyulmuyor." });
        return true;
    }

    public string Title=>Night?.Event switch
    {
        "beast"=>"Karanlıkta bir şey var","outlaw"=>"Haydut","visitor"=>Place.Visitor,"nightmare"=>"Kâbus",
        "patrol"=>"Devriye","hunter"=>"Ödül avcısı",_=>"Kamp"
    };

    public string EventText
    {
        get
        {
            if(Night is not { } n)return "";
            string start=n.Surprised?"Uyurken saldırıya uğradın. −3 CAN. ":n.Event is "beast" or "outlaw"?s.Companions.WatchLine ?? "Nöbette olduğun için onu önce sen gördün. ":"";
            return start+(n.Event switch
            {
                "beast"=>Place.BeastLine,
                "outlaw"=>Place.OutlawLine,
                "visitor"=>Place.VisitorLine,
                "nightmare"=>CampData.Current.Nightmares.GetValueOrDefault(Past.FirstOrDefault(x=>x.StartsWith("turning-",StringComparison.Ordinal)) ?? "")
                    ?? CampData.Current.Nightmares[""],
                "patrol"=>$"Fenerli askerler kampına doğru geliyor. {Justice.TownName(n.Town)} seni arıyor, hesabın {s.Justice.Bill(n.Town)} altın.",
                "hunter"=>"Uyandığında karşında biri oturuyordu. Elinde senin adının yazılı olduğu bir kâğıt var. Seni yakalamaya gelmiş.",
                _=>""
            });
        }
    }

    public string[] Enemies=>Night?.Event switch
    {
        "beast"=>s.Player.Level<4?[Place.Beasts[Draw("tür"+Night.Id,2)]]:Place.Beasts,
        "outlaw"=>s.Player.Level<4?[Place.Outlaw]:[Place.Outlaw,Place.Outlaw],
        _=>[]
    };
    private Consumable? Food=>Pantry.Where(x=>x.Name is "Yol Azığı" or "Azık").OrderBy(x=>x.StolenCase>0?1:0).FirstOrDefault() ?? Pantry.OrderBy(x=>x.StolenCase>0?1:0).FirstOrDefault();
    private PowerContest Contest=>new(s.Living.OverallPower,16+(Night!.Surprised?3:0));

    public LawAct[] EventActs()
    {
        if(Night is not { Stage:CampStage.Event } n)return [];
        int late=n.Surprised?3:0,share=n.Effect=="share"?3:0,toll=4+2*s.Player.Level;
        string tried=n.Tried?"Fırsat kaçtı":"";
        string Short(int gold)=>s.Player.Gold<gold?$"{gold-s.Player.Gold} altın eksik":"";
        var food=Food;
        LawAct Give(string text)=>new("food",food==null?text:$"{food.Name} {text}",food==null?"Yiyeceğin yok":"");
        LawAct leave=new("leave","Kampı bırakıp uzaklaş · uykun yarım kalır");
        return n.Event switch
        {
            "beast"=>[new("scare",n.Fire==""?"Bağırarak üstüne yürü":"Yanan bir dal salla",tried,Check("Güç",BackgroundStat.Strength,(n.Fire==""?14:11)+late)),
                new("hide","Kıpırdamadan bekle",tried,Check("Çeviklik",BackgroundStat.Dexterity,12+late)),
                Give("bırak"),new("fight","Dövüş"),leave],
            "outlaw"=>[new("talk","Konuşarak vazgeçir",tried,Check("İkna",BackgroundStat.Charisma,13+late-share)),
                new("threat","Tehdit et",tried,Contest.Check),
                new("pay",$"İstediğini ver · {toll} altın",Short(toll)),new("fight","Dövüş"),leave],
            "visitor"=>[Give("paylaş · sabah sana bir şey bırakır"),
                new("news","Yoldan haber sor",tried,Check("İkna",BackgroundStat.Charisma,10-share)),
                new("room","Ateşin yanında yer göster"),new("refuse","Yoluna devam etmesini söyle")],
            "nightmare"=>[new("breathe","Derin nefes alıp sakinleş · zar tutmazsa uyku 2 saat uzar","",Check("Bilgelik",BackgroundStat.Wisdom,11)),
                new("rise","Kalk, yüzünü yıka · uyku 1 saat uzar"),leave],
            "patrol"=>[new("hide",n.Fire==""?"Karanlıkta saklan":"Ateşi söndür, karanlıkta saklan",tried,Check("Çeviklik",BackgroundStat.Dexterity,n.Fire=="big"?16:13)),new("face","Devriyeyle yüzleş")],
            _=>[new("face","Karşısına otur")]
        };
    }

    // fight ve face ekranın işidir. Burada kayıt değişmez, böylece aynı savaş iki kez başlatılamaz.
    public CampResult Act(string id,IDiceRoller dice)
    {
        if(Night is not { Stage:CampStage.Event } n || EventActs().FirstOrDefault(x=>x.Id==id) is not { } act)return new("O an geçti, artık sakin.");
        if(act.Block!="")return new(act.Block+".");
        CampResult Done(string text,NewsRoll? roll=null,int extra=0)
        {
            Store(n with { Stage=CampStage.Resolved,Note=text,Left=n.Left+extra });
            return new(text,roll);
        }
        if(act.Check is { } check)
        {
            var roll=LivingWorld.Check(check,dice);
            if(n.Event=="nightmare")return roll.Passed?Done("Yavaş yavaş nefes aldın. Kâbus geçti, yeniden uyudun.",roll):
                Done("Sakinleşemedin, uykun kaçtı. Uykun 2 saat uzadı.",roll,2);
            if(n.Event=="visitor")return Done(roll.Passed?Rumour():"“Yeni bir şey duymadım,” dedi. Biraz ısındı ve uyudu. Sabah gitmişti.",roll);
            if(!roll.Passed)
            {
                Store(n with { Tried=true });
                return new(n.Event switch { "beast"=>"İşe yaramadı, hayvan daha da yaklaştı.","outlaw"=>"Güldü. “İyi denedin ama paranı yine de istiyorum.”",_=>"Fenerin ışığı üstüne geldi. “Seni gördük, çık oradan.”" },roll);
            }
            return Done(id switch
            {
                "scare"=>"Hayvan korktu, geri çekildi ve kaçtı.","hide"=>n.Event=="patrol"?"Fenerin ışığı üstünden geçti. “Burada kimse yok,” dedi biri. Gittiler.":"Çevreyi kokladı, seni bulamadı ve gitti.",
                "threat"=>"Senden korktu. “Yanlış yere gelmişim,” dedi ve gitti.",_=>"Omuz silkti. “Peki, bu gece şanslısın,” dedi ve gitti."
            },roll);
        }
        switch(id)
        {
            case "food":
            {
                var food=Food!;
                s.Player.Inventory.Remove(food);
                if(n.Event=="beast")return Done($"Hayvana yiyecek attın: {food.Name}. Kapıp uzaklaştı.");
                s.Player.Inventory.Add(Place.Gift=="honey"?new Consumable("Yabani Bal",5,.3,4):new Consumable("Şifalı Ot",6,.2,4));
                s.Living.RecordGuest(Tile.Biome.ToString(),Place.Visitor);
                return Done($"Konuğunla paylaştın: {food.Name}. Sabah erkenden gitmiş, sana {(Place.Gift=="honey"?"bir petek yabani bal":"bir demet şifalı ot")} bırakmış.");
            }
            case "pay":
                s.Player.Gold-=4+2*s.Player.Level;
                return Done("Altınları aldı ve gitti. Bir daha geri gelmedi.");
            case "room": return Done("Battaniyesini ateşin öteki yanına serdi. Gece ikiniz de rahat uyudunuz.");
            case "refuse":
                Faith.Refused(s);
                return Done("Bir şey demeden yola döndü. Uzun süre ayak seslerini duydun.");
            case "rise": return Done("Yüzünü soğuk suyla yıkadın, kendine geldin. Uykun 1 saat uzadı.",extra:1);
            case "leave":
                End();
                if(n.Ash && !OnWater)F["camp:trace"]=$"{Now},{s.CurrentHex.Q},{s.CurrentHex.R}";
                return new($"Eşyanı toplayıp uzaklaştın. Uykun yarım kaldı: +{n.Healed} CAN, +{n.Power} SINIF GÜCÜ.");
            default: return new("");
        }
    }

    // Haberi ancak yolcunun geldiği yer biliyorsa duyarsın.
    private string Rumour()
    {
        string town=Near(8);
        if(town!="")
        {
            var before=s.Justice.Cases.ToDictionary(c=>c.Id,c=>c.Told);
            s.Justice.Learn(town);
            if(s.Justice.Cases.LastOrDefault(c=>c.Stage!=CrimeStage.Closed && before[c.Id]!=c.Told) is { } c)
                return $"“{Justice.TownName(town)}, dün oradaydım. Senden söz ediyorlardı.” {Justice.Title(c)}: {s.Justice.Status(c)}";
        }
        foreach(var section in town switch { "roots"=>new[]{RoadSection.RootForest,RoadSection.RootVillage},"ash"=>[RoadSection.AshRoad],"frost"=>[RoadSection.WinterGate],_=>[] })
            if(s.World.Closure(section) is { } closed)return $"“O tarafa gideceksen bil diye söylüyorum.” {closed.Reason}";
        return LocalNote!=""?$"“Sen de gördün mü?” {LocalNote}":Place.Proverb;
    }

    public LocalBattle? Battle()
    {
        if(Night is not { Stage:CampStage.Event,Event:"beast" or "outlaw" } n)return null;
        bool done=false;
        return new("camp:"+n.Id,Enemies,"",100,true,won=>
        {
            if(done)return;
            done=true;
            if(Night is not { Stage:CampStage.Event } now || now.Id!=n.Id)return;
            if(won)Store(now with { Stage=CampStage.Resolved,Note=n.Event=="beast"?"Tehlike geçti. Kamp yeniden sessiz.":"Haydut gitti. Eşyaların yerinde." });
            else End();
        });
    }
}

public sealed partial class LivingWorld
{
    internal (string Town,int Distance) NearestTown(HexCoordinate hex)=>Nearest(hex);
    // Yol savaşındaki aynı ölçü: adı yeterince duyulmuş birine haydut yaklaşmaz.
    internal bool Feared(HexCoordinate hex)
    {
        var (town,distance)=Nearest(hex);
        if(distance>8)return false;
        var fame=TownStanding(town);
        return fame.Fear+fame.Respect/2>=OutlawAwe;
    }
    // Ateşini paylaştığın yolcu bunu en yakın yerleşimde bir kez anlatır.
    internal bool RecordGuest(string biome,string visitor)
    {
        var (town,distance)=Nearest(s.CurrentHex);
        return distance<=6 && Record("camp:"+biome,new(town,Now,Now+Math.Max(1,distance)+LocalNewsHours,0,4,"Yardım · Ateşini paylaştın",[]));
    }
}
