using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public sealed record GuildEcho(string To,int Amount,string From,string Reason);
// Up: kıdem verir. Echoes: haber ulaşınca işler. Known: oyuncunun baştan bildiği ama yayılmayan sonuç.
public sealed record GuildVerdict(string Id,string Label,int Standing,bool Up,string Text,string Outcome,int Gold=0,bool Betray=false,
    (string Town,int Amount)[]? Rep=null,GuildEcho[]? Echoes=null,(string Town,int Amount)? Respect=null,Func<GameSession,NewsCheck>? Check=null,string Fail="",string Known="");

// Sonuç kararları, dünyadaki kalıcı karşılıkları ve rütbe hizmetleri.
public sealed partial class Factions
{
    private static NewsCheck Persuade(GameSession s,int dc)=>new("İkna",WorldEncounter.CheckBonus(s.Player,BackgroundStat.Charisma),dc);
    private static readonly Dictionary<string,GuildVerdict[]> AllVerdicts=new()
    {
        ["merchants"]=[
            new("sign","Ücreti kabul et, imzala",15,true,"İmzaladın. Kuyunun başında tek devesi olan bir adam ücreti duyunca su almadan gitti.","Yeni ücret kabul edildi. Tuz Yolu’nda azık pahalandı.",Gold:25,Rep:[("salt",-8)]),
            new("third","İlk tas su herkese bedava olsun de",12,true,"Kabul ettiler. Vashar gülümsedi. “Demek ilk tas bedava. Babaannem seni çok severdi.”","Kuyuda ilk tas su bedava. Tuz Yolu’nda azık ucuzladı.",Rep:[("salt",6)],Respect:("salt",6),Check:s=>Persuade(s,14),Fail:"İmzalayan üç kişi seni dinledi ama fikrini değiştirmedi. Kâğıt hâlâ imzanı bekliyor."),
            new("refuse","İmzalama",-6,false,"İmzalamadın. Yeni ücret bu yıl uygulanmayacak. Lonca bunu sana kızgınlıkla hatırlayacak.","İmzalamadın. Yeni ücret uygulanmadı, sen de mührü alamadın.",Rep:[("salt",4)],Respect:("salt",4))],
        ["thieves"]=[
            new("burn","Listeyi yak",15,true,"Fener ilk kez yandı, listeyi yaktın ve yeniden söndü.","Listeyi yaktın. Limandaki aileler artık güvende.",Known:"kimse duymaz"),
            new("warn","Satacak olanı bul, vazgeçir",12,true,"Seni dinledi. Sabaha karşı limandan ayrıldı. Yanında sakladığı son sayfayı iskeleye bırakmıştı.","Listeyi satacak olan limandan ayrıldı.",Check:s=>Persuade(s,13),Fail:"Seni dinledi ama vazgeçmedi. Liste hâlâ sende. Başka bir yol seçmen gerek."),
            new("sell","Listeyi liman kâtipliğine ver",-40,false,"Cora Vael listeyi okudu. “Görevim bunu almak. Yine de keşke getirmeseydiniz,” dedi. Sabah iskeledeki fener yoktu.","Listeyi verdin. Sönük Fener dağıldı.",Gold:40,Betray:true,Rep:[("port",10)],
                Echoes:[new("merchants",10,"port","Sönük Fener’in listesini verdin.")])],
        ["mercs"]=[
            new("lord","Ambar sahibinin işini kabul et",12,true,"Bölük arabayı korudu, tahıl Yelhisar’a ulaştı. Köylüler yol boyunca durup sessizce baktı.","Tahıl Yelhisar’a gitti. Köylüler alamadı.",Gold:25,Rep:[("greenford",-6)]),
            new("village","Köylerin işini kabul et",12,true,"Araba geri döndü, tahıl köylerde kaldı. Sabah bölüğün kapısında bir sepet yumurta vardı. Kimin bıraktığını kimse söylemedi.","Tahıl köylerde kaldı.",Gold:5,Rep:[("greenford",6)],Respect:("greenford",6)),
            new("tear","İki sözleşmeyi de yırt",-8,false,"Kâtip parçaları topladı. “Demek bu işte kimseyi korumuyoruz,” dedi. O gece yolda bölükten kimse yoktu.","İki işi de reddettin. Rütben yükselmedi.")],
        ["academy"]=[
            new("publish","Tarifi iki kez yaz, birini köylere yolla",15,true,"Üç gün sonra Yeşilgeçit’te biri tarifi duvara astı. Bir yazım yanlışı var ama şurup işe yarıyor.","Tarif köylerde. Yeşilgeçit’te ilaç ucuzladı.",Rep:[("greenford",5)],Respect:("greenford",6),
                Echoes:[new("merchants",-6,"greenford","Şurup tarifini herkese dağıttın.")]),
            new("seal","Ustaya verdiğin sözü tut, tarifi kilitle",8,true,"Tarifi iki kez yazıp kilitledin. Okutman anahtarı sana verdi. “Sözünü tuttun. Artık bunu bilen tek kişi sensin,” dedi.","Tarif arşivde, kilit altında."),
            new("sell","Tarifi Kervan Loncası’na sat",-12,false,"Lonca iyi para verdi. Okutman defterine senin hakkında bir satır yazdı, sana göstermedi.","Tarif loncada. Yeşilgeçit’te ilaç pahalandı.",Gold:30,Echoes:[new("merchants",8,"citadel","Şurup tarifini loncaya getirdin.")])],
        ["hunters"]=[
            new("hand","Pulu ustaya bırak, sefer kurulsun",15,true,"Usta pulu beze sardı. “Kimseye söylemeyeceğim,” dedi. Ama sefer için on iki kişi toplaması gerekiyor.","Avcılar bir arama seferi hazırlıyor. Nereye gideceklerini daha bilmiyorlar.",Gold:20,Echoes:[new("academy",-10,"frost","Pulu ölçtürmeden avcılara bıraktın.")]),
            new("measure","Pulu akademiye götür",-6,true,"Okutman pulu tarttı, ölçtü, iki kez yazdı. Avcıların ustası omuz silkti. “Hiç değilse satmadın,” dedi.","Pul akademide. Nerede bulunduğu deftere “bilinmiyor” diye yazıldı.",Echoes:[new("academy",12,"citadel","Pulu ölçüme getirdin.")]),
            new("bury","Pulu kimsenin bulamayacağı bir yere göm",0,false,"Pulu gömüp üstünü karla örttün. Ustaya “Kaybettim,” dedin. Sana inanmadı ama bir şey de sormadı.","Pulun yerini yalnız sen biliyorsun.",Known:"kimse duymaz")],
        ["imperials"]=[
            new("redraw","Drakmor’u kendi adıyla çizdir",12,true,"Mühür bekçisi haritayı kendi eliyle düzeltti. İmzalayanlardan üçü adını sildirdi, beş yeni kişi imzaladı.","Haritada Drakmor yazıyor.",Check:s=>Persuade(s,13),Fail:"Salondakilerin yarısı seni haklı buldu, yarısı karşı çıktı. Harita şimdilik değişmedi."),
            new("sign","On birinci imzayı at",15,true,"İmzaladın. Haritanın ilk kopyası bir haftaya Arduvaz’a varır. Oradaki Drakmorlular da görecek.","Eski sınırlar on sekiz yerleşime dağıldı.",Echoes:[new("drakmor",-20,"reeds","Drakmor’u eyalet gösteren haritada imzan var.")]),
            new("leak","Haritayı Kurtçenesi’ne götür",-40,false,"Çavuş haritayı katladı. “Getirmen iyi oldu. Ama arkadaşlarını ele veren birine kolay güvenmem,” dedi. O gece Sazlık’taki salonun ışığı yanmadı.","Haritayı Drakmor’a verdin. Toplantı dağıldı.",Betray:true,Echoes:[new("drakmor",12,"slate","On Bir Sandalye’nin haritasını getirdin.")])],
        ["drakmor"]=[
            new("truth","Doğruyu yaz, taşı Drakmorlu köylüler oynattı",12,true,"Çavuş raporu iki kez okuyup mühürledi. Baharda iki tarafın birlikte kullanacağı bir otlak ayrılacak.","Raporda doğru yazıldı. İki taraf için ortak bir otlak ayrılıyor.",Rep:[("slate",5)],Respect:("slate",6)),
            new("blame","Suçu Kızılburç’a yaz",10,true,"Rapor gitti, herkes inandı. Kızılburç da sınıra iki kat nöbetçi koydu.","Kızılburç suçlandı. Sınırda gerginlik arttı.",Rep:[("citadel",-10)],
                Echoes:[new("mercs",6,"citadel","Sınırdaki gerginlik bölüğe yeni iş getirdi.")]),
            new("hide","Raporu boş bırak",-4,false,"Çavuş boş kâğıda baktı. “Yalan yazmadın, doğruyu da yazmadın,” dedi.","Rapor boş gitti. Rütben yükselmedi.",Known:"kimse duymaz")]
    };
    public static GuildVerdict[] Verdicts(string id)=>AllVerdicts[id];
    // Karardan önce bilinen bedel. Haberle gidecek olan ayrıca söylenir.
    public static string Price(GuildVerdict v)=>string.Join(", ",new[]{v.Betray?"gruptan atılırsın, dönüş yok":$"güven {v.Standing:+0;−0;0}",v.Betray?"":v.Up?"rütbe yükselir":"rütbe yükselmez",v.Gold>0?$"+{v.Gold} altın":""}
        .Concat((v.Rep ?? []).Select(x=>$"{Justice.TownName(x.Town)} {x.Amount:+0;−0;0}")).Concat((v.Echoes ?? []).Select(x=>$"{Info(x.To).Name} duyunca {x.Amount:+0;−0;0}")).Append(v.Known).Where(x=>x!=""));
    public string Outcome(string id)=>State(id).Verdict is { Length:>0 } v?AllVerdicts[id].First(x=>x.Id==v).Outcome:"";

    private GuildResult Decide(string id,GuildVerdict v,IDiceRoller dice)
    {
        var n=State(id);
        NewsRoll? roll=v.Check?.Invoke(s) is { } check?LivingWorld.Check(check,dice):null;
        if(roll is { Passed:false }) { Store(n with { Data=v.Id }); return new(v.Fail,roll); }
        s.Player.Gold+=v.Gold;
        Change(id,v.Standing,v.Outcome);
        foreach(var (town,amount) in v.Rep ?? [])s.Living.ChangeReputation(town,amount);
        foreach(var echo in v.Echoes ?? [])Send("verdict:"+id+":"+echo.To,echo.From,echo.To,echo.Amount,echo.Reason);
        if(v.Respect is { } deed)s.Living.RecordGuild(id,deed.Town,Info(id).Name,deed.Amount);
        n=State(id) with { Step="done",Verdict=v.Id,Data="" };
        Store(v.Betray?n with { Status="expelled",Rank=0,Former=0,Betrayed=true }:n with { Rank=v.Up?3:n.Rank });
        return new(v.Text+(v.Up?$" Yeni rütben {Info(id).Ranks[2].Name}. {Info(id).Ranks[2].Perk}{Gift(id)}":""),roll);
    }

    // Kalıcı ödüller kıdemle bir kez verilir. Ayrılıp dönmek ya da rütbe kaybetmek bunları çoğaltmaz.
    private string Gift(string id)
    {
        if(id=="academy" && F.TryAdd("guild:gift:academy","1")) { s.Player.Stats.Intelligence++; return " Zekâ +1."; }
        if(id=="hunters" && F.TryAdd("guild:gift:hunters","1")) { s.Player.Inventory.Add(new Armor(HookName,0,.4,1,EquipmentSlot.Accessory)); return " Kanca çantanda."; }
        return "";
    }
    public const string HookName="Yedi Gün Kancası";

    // ---- Kararların dünyadaki izi ----
    private string Verdict(string id)=>State(id).Verdict;
    public int PriceRaise(string town,string category)=>(town,category) switch
    {
        ("salt","food")=>Verdict("merchants") switch { "sign"=>15,"third"=>-10,_=>0 },
        ("windmill","food")=>Verdict("mercs") switch { "lord"=>-10,"village"=>10,_=>0 },
        ("greenford","medicine")=>Verdict("academy") switch { "publish"=>-10,"sell"=>15,_=>0 },
        _=>0
    };
    public SettlementState SettlementChange(string town)=>(town,Verdict("merchants"),Verdict("thieves"),Verdict("mercs"),Verdict("academy"),Verdict("hunters"),Verdict("imperials"),Verdict("drakmor")) switch
    {
        ("salt","sign",_,_,_,_,_,_)=>new(4,0,0,-6),("salt","third",_,_,_,_,_,_)=>new(0,0,0,5),("salt","refuse",_,_,_,_,_,_)=>new(-2,0,0,3),
        ("port",_,"burn",_,_,_,_,_)=>new(0,-3,0,3),("port",_,"sell",_,_,_,_,_)=>new(0,5,0,-4),
        ("windmill",_,_,"lord",_,_,_,_)=>new(4,0,0,-3),("windmill",_,_,"tear",_,_,_,_)=>new(0,-3,0,0),
        ("greenford",_,_,"village",_,_,_,_)=>new(2,0,0,3),
        ("frost",_,_,_,_,"hand",_,_)=>new(4,-2,0,0),
        ("citadel",_,_,_,_,_,_,"blame")=>new(0,-5,0,-2),("citadel",_,_,_,_,_,_,"truth")=>new(0,3,0,0),
        ("slate",_,_,_,_,_,_,"truth")=>new(2,0,0,4),("slate",_,_,_,_,_,"sign",_)=>new(0,-3,0,0),
        ("reeds",_,_,_,_,_,"leak",_)=>new(0,0,0,-5),("reeds",_,_,_,_,_,"redraw",_)=>new(0,0,0,4),
        _=>new(0,0,0,0)
    };

    // ---- Rütbe hizmetleri. Üyelik biterse aynı anda kapanır ----
    public int TradePercent=>Rank("merchants")>=2?-5:0;
    public int ArgueHelp=>Rank("merchants")>=3?3:0;
    public int EscapeHelp=>Rank("thieves")>=3?3:0;
    public int WatchHours=>Rank("mercs")>=1?1:Camp.WatchHours;
    public bool OutlawsKeepAway=>Rank("mercs")>=3;
    public int TrackBonus=>Rank("hunters")>=1?2:0;
    public bool KnowsBeasts=>Rank("hunters")>=2;
    public int GuardHelp=>Rank("imperials")>=3?3:0;
    public int Power=>Math.Max(0,Rank("drakmor")-1);

    private Item[] Hot=>s.Player.Inventory.Items.Where(x=>x.StolenCase>0 && x.CanBeSold).ToArray();
    private static int Dark(Item x)=>Math.Max(1,x.Value/3);
    private string Cooling(string key,int hours) { int left=Number("guild:svc:"+key,-hours)+hours-Now; return left>0?$"{left} saat sonra":""; }

    private LawAct[] Services(string id)
    {
        int rank=Rank(id);
        List<LawAct> list=[];
        void Add(int need,string act,string label,string block="") { if(rank>=need)list.Add(new("svc:"+act,label,block)); }
        switch(id)
        {
            case "merchants": Add(1,"prices","Fiyat tahtasına bak"); break;
            case "thieves":
                Add(1,"ears","Suçlarının nerede duyulduğunu sor");
                Add(2,"fence",$"Çalıntı malları sat · {Hot.Sum(Dark)} altın",Hot.Length==0?"Çalıntı malın yok":"");
                break;
            case "mercs": Add(2,"contract","Haftalık iş · yol temizliği, 12 altın",Cooling("contract",168)); break;
            case "academy":
                Add(1,"maps","Harita odasına gir",F.ContainsKey("guild:svc:maps")?"Haritan tamam":"");
                Add(2,"lesson","Ders · 4 saat, 12 TP",Number("guild:lessons")>=5?"Beş ders bitti":Cooling("lesson",168));
                break;
            case "imperials":
                Add(1,"letters","Mektupları oku");
                Add(2,"house","Güvenli evde uyu · 8 saat");
                break;
            case "drakmor": Add(1,"table","Bölük sofrasına otur · +8 CAN",Cooling("table",24)); break;
        }
        return [.. list];
    }

    // Haftalık iş gerçek bir dövüştür, para ancak kazanınca ödenir.
    public LocalBattle? ContractBattle()
    {
        if(Services("mercs").FirstOrDefault(x=>x.Id=="svc:contract") is not { Block:"" })return null;
        bool done=false;
        return new("guild:contract",["highway-bandit"],"",100,true,won=>
        {
            if(done)return;
            done=true;
            if(!won || Cooling("contract",168)!="")return;
            F["guild:svc:contract"]=Now.ToString();
            s.Player.Gold+=12;
        });
    }

    private GuildResult Serve(string id,string act)
    {
        switch(act)
        {
            case "svc:prices":
            {
                string Cheapest(string offer)
                {
                    var o=ShopCatalog.Market.First(x=>x.Id==offer);
                    var best=s.Living.TradeTowns.Select(t=>(Town:t.Town,Price:s.Living.Price(t.Location,LocationService.Market,o))).OrderBy(x=>x.Price).ThenBy(x=>x.Town,StringComparer.Ordinal).First();
                    return $"{o.Name}: {Justice.TownName(best.Town)}, {best.Price} altın.";
                }
                return new("Tahtada bugün neyin nerede en ucuz olduğu yazıyor. "+string.Join(" ",new[]{"ration","healing-potion","greater-healing","torch"}.Select(Cheapest)));
            }
            case "svc:ears":
            {
                foreach(string town in JusticeData.Current.Towns.Keys)s.Justice.Learn(town);
                var open=s.Justice.Cases.Where(c=>c.Stage!=CrimeStage.Closed).Reverse().Take(3).Select(c=>$"{Justice.Title(c)}: {s.Justice.Status(c)}").ToArray();
                return new(open.Length==0?"“Hakkında hiçbir yerde kötü bir söz yok. Böyle devam et.”":string.Join("\n",open));
            }
            case "svc:fence":
            {
                int gold=0;
                foreach(var item in Hot) { gold+=Dark(item); s.Player.Equipment.Unequip(item); s.Player.Inventory.Remove(item); }
                s.Player.Gold+=gold;
                return new($"Malları alıp arka kapıdan götürdüler. Kimse bir şey sormadı. +{gold} altın.");
            }
            case "svc:maps":
                F["guild:svc:maps"]="1";
                foreach(string town in JusticeData.Current.Towns.Keys)if(s.Living.Home(town) is { } hex)s.Map.RevealAround(hex);
                return new("On sekiz yerleşimin çevresini haritana işledin.");
            case "svc:lesson":
            {
                F["guild:svc:lesson"]=Now.ToString();
                F["guild:lessons"]=(Number("guild:lessons")+1).ToString();
                s.AdvanceHours(4);
                int levels=s.Player.AddExperience(12);
                return new($"Dört saat ders dinledin, bir yanlışını düzelttiler. +12 TP.{(levels>0?" Seviye atladın.":"")}");
            }
            case "svc:letters": return new("On sekiz yerden gelen mektupları okudun.");
            case "svc:house":
            {
                int hp=s.Player.MaxHealth-s.Player.Health;
                s.Player.Heal(hp);
                s.Player.RestorePowerPoints();
                s.AdvanceHours(8);
                BellQuest.Rest(s);
                return new($"Mezat salonunun üstündeki dar yatakta rahat uyudun. Kimse adını sormadı. +{hp} CAN, sınıf gücün doldu.");
            }
            case "svc:table":
                F["guild:svc:table"]=Now.ToString();
                s.Player.Heal(8);
                return new("Sofrada sana da yer açtılar, sıcak bir çorba içtin. +8 CAN.");
            default: return new("");
        }
    }
    // Mektup ağı: şehir itibarı, bölgesel korku ve saygı yan yana ama ayrı sütunlarda.
    public (string Town,int Reputation,Standing Standing)[] Letters=>Rank("imperials")<1?[]:
        JusticeData.Current.Towns.Keys.Select(t=>(t,s.Living.Reputation(t),s.Living.TownStanding(t))).ToArray();
}

public sealed partial class LivingWorld
{
    public HexCoordinate TownAtForQa(string town)=>TownHexes[town];
    internal bool RecordGuild(string id,string town,string name,int respect)=>Record("guild:"+id,new(town,Now,Now+LocalNewsHours,0,respect,"Yardım · "+name,[]));
    // Tehdit haberinin gerçekten ulaştığı olaylar.
    internal IEnumerable<string> ThreatsHeardIn(string town)=>Keys(DeedKey+"threat:").Where(k=>Parse(Get(k)) is { Open:>=0 } d && d.Open<=Now &&
        Spread(d.Town,d.Open).TryGetValue(town,out var news) && news.Hour<=Now).ToArray();
    internal IEnumerable<(string Town,string Location)> TradeTowns=>db.Towns.Values.Where(x=>x.Str("locationId")!="").Select(x=>(x.Str("settlementKey"),x.Str("locationId")));
}

public sealed partial class Justice
{
    // Limandaki sandık bir tezgâh malı değildir. Aynı tanık, haber ve ceza kurallarına girer.
    internal int RecordCargo(string goods,int value,bool seen)
    {
        int id=NextId();
        Store(new CrimeCase { Id=id,Town="port",Place="market",Victim="port-yerli",Goods=goods,Value=value,Hour=Now,Taken=true,
            Witnesses=seen?[new("port-yerli",Masked?"shape":"clear","report",Now+LivingWorld.LocalNewsHours,true)]:[] });
        return id;
    }
    internal void SettleCargo(int id)
    {
        if(F.ContainsKey(Key+id) && Case(id) is { Stage:not CrimeStage.Closed } c)Close(c with { Settled=true },"returned");
    }
}
