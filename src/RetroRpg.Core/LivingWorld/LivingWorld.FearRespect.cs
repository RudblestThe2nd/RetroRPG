using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public record FearReaction(string NpcId,string Fear,string Respect,string Both);
public record Rival(string Town,string EnemyId,string Call);
public record Standing(int Fear,int Respect);
public record StandingView(Standing Own,Standing Town,StandingChange[] Reasons,string Source,string Reaction);
public record StandingChange(string Reason,int Fear,int Respect,int Hour);

public sealed class FearRespectData
{
    public static FearRespectData Current { get; }=Load();
    public IReadOnlyDictionary<string,FearReaction> Reactions { get; }
    public IReadOnlyDictionary<string,Rival> Rivals { get; }

    FearRespectData(FearReaction[] reactions,Rival[] rivals)
    {
        Reactions=reactions.ToDictionary(x=>x.NpcId);
        Rivals=rivals.ToDictionary(x=>x.Town);
        foreach(var person in ResidentData.All)
            if(!Reactions.ContainsKey(person.Person.NpcId))throw new InvalidDataException(person.Person.NpcId);
    }

    static FearRespectData Load()
    {
        using var stream=typeof(FearRespectData).Assembly.GetManifestResourceStream("FearRespect.json")!;
        var root=JsonSerializer.Deserialize<J>(stream);
        if(root.Num("schemaVersion")!=1)throw new InvalidDataException("Korku ve saygı sürümü");
        return new(root.At("reactions").Deserialize<FearReaction[]>(JsonSerializerOptions.Web)!,
            root.At("rivals").Deserialize<Rival[]>(JsonSerializerOptions.Web)!);
    }
}

// Her olay kayda bir kez yazılır. Puanlar bu olaylardan hesaplanır; yükleme ve ekran açma puan kazandırmaz.
public sealed partial class LivingWorld
{
    // Open: haberin yerleşimde duyulduğu saat. -1 ise olayı yalnız içindeki kişiler bilir.
    record Deed(string Town,int Hour,int Open,int Fear,int Respect,string Reason,Dictionary<string,Standing> People);
    record Arrived(Deed Deed,int Hour,int Share);

    public const int FearHoursPerPoint=24, RespectHoursPerPoint=48;
    public const int LocalNewsHours=6, TradeFearHours=72, AidHours=168, RivalHours=72;
    public const int PersonalTradeFear=30, TownTradeFear=25, AidRespect=25, RivalFame=25, OutlawAwe=20;
    const string DeedKey="fr:deed:";

    bool Record(string key,Deed deed)
    {
        if(!db.Enabled || s.Story.IsFinished || Get(DeedKey+key)!="")return false;
        Set(DeedKey+key,JsonSerializer.Serialize(deed));
        return true;
    }
    bool Recorded(string key)=>Get(DeedKey+key)!="";
    // Olay kaydı değişmez. Aynı metin bir kez ayrıştırılır.
    readonly Dictionary<string,Deed> parsed=[];
    Deed Parse(string raw)
    {
        if(!parsed.TryGetValue(raw,out var deed))parsed[raw]=deed=JsonSerializer.Deserialize<Deed>(raw)!;
        return deed;
    }
    IEnumerable<Deed> Deeds(string prefix="")=>Keys(DeedKey+prefix).Select(k=>Parse(Get(k)));
    // Başarılı tehdit ilişkiye 8, boşa çıkan 1 korku yazar.
    int ThreatFear(string npc)=>Deeds($"threat:{npc}:").Sum(d=>d.People.TryGetValue(npc,out var x)?x.Fear>=17?8:1:0);
    static Dictionary<string,Standing> Each(int fear,int respect,params string[] people)=>
        people.Distinct().ToDictionary(x=>x,_=>new Standing(fear,respect));
    static string NameOf(string npc)=>Partnership.People[npc].Person.Name;
    static int Fade(int value,int age,int step)=>Math.Max(0,value-Math.Max(0,age)/step);
    static int Bound(int value)=>Math.Clamp(value,0,100);

    // Haber mevcut taşıyıcılarla en çok iki durak gider. Mektup ve resmî ilan sokak haberi taşımaz.
    internal static Dictionary<string,(int Hour,int Share)> Spread(string origin,int open,Func<string,bool>? carries=null)
    {
        Dictionary<string,(int Hour,int Share)> reached=new(){[origin]=(open,1)};
        List<string> edge=[origin];
        for(int share=2;share<=4;share*=2)
        {
            Dictionary<string,(int Hour,int Share)> next=[];
            foreach(string from in edge)
                foreach(var leg in NewsCatalog.Routes.Values)
                {
                    if(carries==null?leg.Channel is "letter" or "official":!carries(leg.Channel))continue;
                    string to=leg.A==from?leg.B:leg.BothWays && leg.B==from?leg.A:"";
                    if(to=="" || reached.ContainsKey(to))continue;
                    int due=SocialNews.Departure(leg,reached[from].Hour)+leg.TravelHours;
                    if(!next.TryGetValue(to,out var old) || due<old.Hour)next[to]=(due,share);
                }
            foreach(var x in next)reached.Add(x.Key,x.Value);
            edge=next.Keys.ToList();
        }
        return reached;
    }

    IEnumerable<Arrived> KnownIn(string town)
    {
        foreach(var d in Deeds())
            if(d.Open>=0 && d.Open<=Now && Spread(d.Town,d.Open).TryGetValue(town,out var news) && news.Hour<=Now)
                yield return new(d,news.Hour,news.Share);
    }

    public Standing TownStanding(string town)
    {
        int fear=0,respect=0;
        foreach(var x in KnownIn(town))
        {
            fear+=Fade(x.Deed.Fear/x.Share,Now-x.Hour,FearHoursPerPoint);
            respect+=Fade(x.Deed.Respect/x.Share,Now-x.Hour,RespectHoursPerPoint);
        }
        return new(Bound(fear),Bound(respect));
    }

    public Standing PersonStanding(string npc)
    {
        int fear=0,respect=0;
        foreach(var d in Deeds())
            if(d.People.TryGetValue(npc,out var x))
            {
                fear+=Fade(x.Fear,Now-d.Hour,FearHoursPerPoint);
                respect+=Fade(x.Respect,Now-d.Hour,RespectHoursPerPoint);
            }
        return new(Bound(fear),Bound(respect));
    }

    public StandingChange[] StandingNews(string town,int count=3)=>KnownIn(town)
        .Select(x=>new StandingChange(x.Deed.Reason,x.Deed.Fear/x.Share,x.Deed.Respect/x.Share,x.Hour))
        .Where(x=>x.Fear>0 || x.Respect>0).OrderByDescending(x=>x.Hour).Take(count).ToArray();

    public string ReactionOf(string npc)=>StandingOf(npc).Reaction;

    // Kişinin kendi puanı ile yerleşimde konuşulanı ayrı taşır. Nedenler yalnız o kişinin yaşadığı olaylardır.
    public StandingView StandingOf(string npc)
    {
        var own=PersonStanding(npc);
        var town=TownStanding(Partnership.People[npc].Person.Settlement);
        bool fear=Math.Max(own.Fear,town.Fear)>=10,respect=Math.Max(own.Respect,town.Respect)>=10;
        bool lived=fear && own.Fear>=town.Fear || respect && own.Respect>=town.Respect;
        bool heard=fear && town.Fear>own.Fear || respect && town.Respect>own.Respect;
        var line=FearRespectData.Current.Reactions[npc];
        var reasons=Deeds().Where(d=>d.People.ContainsKey(npc)).OrderByDescending(d=>d.Hour)
            .Select(d=>new StandingChange(d.Reason,Fade(d.People[npc].Fear,Now-d.Hour,FearHoursPerPoint),
                Fade(d.People[npc].Respect,Now-d.Hour,RespectHoursPerPoint),d.Hour))
            .Where(x=>x.Fear>0 || x.Respect>0).Take(2).ToArray();
        return new(own,town,reasons,lived && heard?"yaşadıkları ve duydukları":lived?"kendi yaşadıkları":heard?"çevrede duydukları":"",
            fear && respect?line.Both:fear?line.Fear:respect?line.Respect:"");
    }

    // Eski kayıtta bitmiş işler bir kez işaretlenir ve puan vermez.
    internal void BeginFearRespect()
    {
        if(!db.Enabled || Get("fr:since")!="")return;
        Set("fr:since",Now);
        foreach(var p in Partnership.All.Values)
            if(Status(p.Id)=="completed")Set("fr:old:"+p.Id,1);
        foreach(string id in StoryTowns.Keys)
            if(s.Story.Quest(id).Status==QuestStatus.Completed)Set("fr:old:"+id,1);
    }

    static readonly Dictionary<string,string> StoryTowns=new()
    {
        ["side-flour-cart"]="greenford",["side-drowned-bell"]="weir",["ford-main"]="birch",["pine-main"]="frost",
        ["post-main"]="glacier",["lamp-main"]="lantern",["ash-main"]="ash",["mine-shift"]="slate"
    };
    static readonly Dictionary<string,string> BossTowns=new()
    {
        ["ash-titan"]="ash",["mine-fight"]="slate"
    };

    // Çözüm anında yazılır. Saatlik tarama yalnız yarım kalmış bir kaydı tamamlar.
    void RecordPair(Partnership p)
    {
        if(Status(p.Id)!="completed" || Outcome(p.Id) is not ("peace" or "funded") ||
            Recorded(p.Id) || Get("fr:old:"+p.Id)!="")return;
        int hour=Number(p.Id+":hour",Now);
        bool paid=Outcome(p.Id)=="funded";
        Record(p.Id,new(p.Town,hour,hour+LocalNewsHours,0,paid?8:10,(paid?"Yardım · ":"Uzlaşma · ")+p.Title,Each(0,12,p.A,p.B)));
    }

    void FearRespectTick()
    {
        BeginFearRespect();
        foreach(var p in Partnership.All.Values)RecordPair(p);
        foreach(var (id,home) in StoryTowns)
        {
            if(s.Story.Quest(id).Status!=QuestStatus.Completed || Get("fr:old:"+id)!="" || Recorded(id))continue;
            string Flag(string key)=>s.Story.Flags.GetValueOrDefault(key,"");
            string town=home;
            bool earned=id switch
            {
                "side-drowned-bell"=>Flag("bell:broken")=="" && Flag("bell:blue")=="",
                "ford-main"=>Flag("ford:end") is "audit" or "repair",
                "lamp-main"=>Flag("lamp:end") is "silk" or "lift" && Flag("lamp:proof")!="",
                "pine-main"=>Flag("pine:end")!="driven",
                "post-main"=>Flag("post:ending")!="battle",
                _=>!BossTowns.Any(x=>x.Value==home && Recorded("boss:"+x.Key))
            };
            if(!earned){Set("fr:old:"+id,1);continue;}
            if(id=="side-flour-cart" && Flag("flour:bread")=="")town="citadel";
            Record(id,new(town,Now,Now+LocalNewsHours,0,12,"Yardım · "+StoryCatalog.QuestTitle(id),[]));
        }
    }

    partial void OnPressureResolved(string town,string npc,bool success)
    {
        int n=Number("fr:threats:"+npc);
        bool soon=n>0 && Now-Number("fr:threats:"+npc+":hour")<168;
        if(!Record($"threat:{npc}:{n}",new(town,Now,Now+LocalNewsHours,(success?18:3)/(soon?2:1),0,
            (success?"Tehdit · ":"Boşa çıkan tehdit · ")+NameOf(npc),Each((success?35:6)/(soon?2:1),0,npc))))return;
        Set("fr:threats:"+npc,n+1);
        Set("fr:threats:"+npc+":hour",Now);
    }

    public void RecordGuardThreat(string location,LocationService service,bool success)
    {
        string town=Market(location);
        if(town!="")Record($"guard:{town}:{service}:{(success?"won":"lost")}",
            new(town,Now,Now+LocalNewsHours,success?8:2,0,success?"Muhafızı sindirdin":"Muhafız boyun eğmedi",[]));
    }

    public void RecordPeace(string key,string town,string title,int respect,params string[] people)=>
        Record("peace:"+key,new(town,Now,respect>0?Now+LocalNewsHours:-1,0,respect,"Uzlaşma · "+title,Each(0,10,people)));

    // Zanaat önerisinin sonucu ertesi sabah görülür. Tek kişiye verilen el yalnız onda kalır.
    public void RecordCraft(string npc,bool visible)=>
        Record((visible?"craft:":"hand:")+npc,new(Partnership.People[npc].Person.Settlement,Now,visible?Morning():-1,
            0,visible?5:0,"Yardım · "+NameOf(npc),Each(0,visible?8:6,npc)));
    int Morning()=>(Now/24+1)*24+6;

    void RespectQuest(J q,J outcome)
    {
        string result=outcome.Str("result"),town=q.Str("settlementKey");
        if(result is not ("success" or "partial"))return;
        bool full=result=="success";
        var effects=outcome.List("effects").ToArray();
        var rep=effects.Where(x=>x.Str("type")=="changeReputation").ToArray();
        // Yerleşimin duymadığı veya ayıpladığı sonuç, bölgesel saygı getirmez.
        bool open=rep.Any(x=>x.Num("amount")>0) && !rep.Any(x=>x.Num("amount")<0 && x.Str("audienceId")==town);
        var people=effects.Where(x=>x.Str("type")=="changeNpcRelation").GroupBy(x=>x.Str("npcId"))
            .Where(g=>Partnership.People.ContainsKey(g.Key) && g.All(x=>x.Num("amount")>0)).Select(g=>g.Key).ToArray();
        if(!open && people.Length==0)return;
        int gain=!open?0:!full?4:q.Str("size")=="major"?14:10;
        Record("quest:"+q.Id(),new(town,Now,open?Now+LocalNewsHours:-1,0,gain,"Yardım · "+q.Str("title"),Each(0,full?8:4,people)));
    }

    void RespectFight(string id,string town,string choice,string[] enemies)
    {
        // Savaş görevi hemen bitirdiyse aynı başarı ikinci kez sayılmaz.
        if(town=="" || Status(id)=="completed" && Number(id+":finished")==Now)return;
        Record($"fight:{id}:{choice}",new(town,Now,Now+LocalNewsHours,enemies.Any(Outlaw)?2:0,4,
            "Zafer · "+db.Quests.GetValueOrDefault(id).Str("title"),[]));
    }

    Dictionary<string,HexCoordinate>? townHexes;
    Dictionary<string,HexCoordinate> TownHexes
    {
        get
        {
            if(townHexes!=null)return townHexes;
            townHexes=[];
            foreach(string town in db.Towns.Keys)
                if(town=="greenford")townHexes[town]=StoryCatalog.Greenford;
                else if(Destination("living-pair-"+town) is HexCoordinate hex)townHexes[town]=hex;
            return townHexes;
        }
    }
    (string Town,int Distance) Nearest(HexCoordinate hex)=>TownHexes.Select(x=>(x.Key,x.Value.DistanceTo(hex)))
        .OrderBy(x=>x.Item2).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault(("",int.MaxValue));

    static bool Outlaw(string id)=>id.Contains("bandit") || id.Contains("raider");

    // Yerleşime yakın izleri sabah devriyesi bulur. Uzaktaki savaşı ancak kaçan bir haydut anlatır.
    public bool RecordVictory(HexCoordinate hex,IEnumerable<EnemyDefinition> defeated,IEnumerable<EnemyDefinition> escaped)
    {
        var won=defeated.ToArray();
        if(won.Length==0)return false;
        var (town,distance)=Nearest(hex);
        if(distance>(escaped.Any(x=>Outlaw(x.Id))?6:2))return false;
        int respect=Math.Min(8,won.Sum(x=>x.Tier switch {"rare"=>7,"elite"=>5,"uncommon"=>3,_=>2}));
        return Record($"battle:{hex.Q},{hex.R}",new(town,Now,Morning(),won.Any(x=>Outlaw(x.Id))?3:0,respect,
            "Zafer · "+won.OrderByDescending(x=>x.Tier is "rare" or "elite").First().Name,[]));
    }

    internal void RecordBoss(string id,string title)
    {
        // Tanığı ve haber yolu olmayan savaş, yakındaki bir yerleşime yazılmaz.
        if(!BossTowns.TryGetValue(id,out var town))return;
        Record("boss:"+id,new(town,Now,Now+LocalNewsHours,5,12,"Zafer · "+title,[]));
    }

    static readonly HashSet<string> Helps=["wounded-messenger:careful","lost-pilgrim:careful","lost-pilgrim:bold",
        "fisherman:careful","fisherman:bold","freezing-traveler:careful","freezing-traveler:bold",
        "caravan-wheel:careful","caravan-wheel:bold","woodcutter-dispute:careful","woodcutter-dispute:bold"];
    // Yardım edilen yolcu en yakın yerleşime varınca anlatır. Her harita alanı bir saattir.
    public bool RecordEncounter(WorldEncounter encounter,string choice,bool success)
    {
        if(!success || !Helps.Contains(choice))return false;
        var (town,distance)=Nearest(s.CurrentHex);
        return distance<=6 && Record("road:"+encounter.EncounterId,new(town,Now,Now+Math.Max(1,distance)+LocalNewsHours,0,6,
            (encounter.EncounterId=="woodcutter-dispute"?"Uzlaşma · ":"Yardım · ")+encounter.Name,[]));
    }

    // Yiyecek, ilaç, oda, meşale ve hançer hiçbir zaman kısıtlanmaz.
    public string TradeRefusal(string location,string offer)
    {
        string town=Market(location),category=Category(offer);
        if(town=="" || category=="" || db.Categories[category].Yes("essential") || offer is "torch" or "dagger" || Evacuated(town))return "";
        if(s.Justice.TradeBlock(town) is { Length:>0 } closed)return closed;
        var region=TownStanding(town);
        bool uneasy=region.Fear>=TownTradeFear && region.Fear>region.Respect;
        int heard=uneasy?KnownIn(town).Where(x=>x.Deed.Fear/x.Share>0).Max(x=>x.Hour):-1;
        foreach(string npc in town=="greenford"?new[]{"tuccar"}:[town+"-yerli",town+"-yoldas"])
        {
            if(ThreatBlock(npc)!="")continue;
            var own=PersonStanding(npc);
            bool scared=own.Fear>=PersonalTradeFear && own.Fear>own.Respect;
            int since=Math.Max(heard,scared?Deeds().Where(x=>x.People.TryGetValue(npc,out var p) && p.Fear>0).Max(x=>x.Hour):-1);
            int left=since<0?0:since+TradeFearHours-Now;
            if(left>0)return $"{NameOf(npc)} senden çekiniyor. {left} saat sonra satar.";
        }
        return "";
    }

    public string AidBlock(string town)
    {
        if(Evacuated(town))return "Yerleşim boşaldı.";
        if(TownStanding(town).Respect<AidRespect)return $"Yardım için {AidRespect} saygı gerekir.";
        int left=Number("fr:aid:"+town,-AidHours)+AidHours-Now;
        return left>0?$"Yeni yardım {left} saat sonra.":"";
    }
    public bool AskAid(string town,out string message)
    {
        message=AidBlock(town);
        if(message!="")return false;
        Set("fr:aid:"+town,Now);
        s.Player.Inventory.Add(Products["ration"].CreateItem());
        bool hurt=s.Player.Health<s.Player.MaxHealth;
        s.Player.Heal(8);
        string helper=ResidentData.All.Select(x=>x.Person).Where(x=>x.Settlement==town)
            .OrderByDescending(x=>PersonStanding(x.NpcId).Respect).First().Name;
        message=$"{helper} sana bir yol azığı verdi{(hurt?", yaranı sardı":"")}.";
        return true;
    }

    public static bool WeakOutlaw(EnemyDefinition enemy)=>Outlaw(enemy.Id) && enemy.Tier is ("common" or "uncommon");
    // Yalnız rastgele yol savaşında geçerlidir. Zorunlu savaş, görev ve boss düşmanı çekilmez.
    public bool OutlawsYield(HexTile tile,EnemyDefinition enemy)
    {
        return !tile.IsForcedCombat && WeakOutlaw(enemy) && Feared(tile.Coordinate);
    }

    public Rival? RivalFor(string town)
    {
        if(s.Story.IsFinished || Evacuated(town) || Get("fr:rival:"+town)=="won" || Now<Number("fr:rival:"+town+":next"))return null;
        var fame=TownStanding(town);
        return Math.Max(fame.Fear,fame.Respect)>=RivalFame?FearRespectData.Current.Rivals.GetValueOrDefault(town):null;
    }
    public LocalBattle? RivalBattle(string town)
    {
        if(RivalFor(town) is not { } rival)return null;
        bool done=false;
        return new("rival:"+town,[rival.EnemyId],"",100,true,won=>
        {
            if(done)return;
            done=true;
            if(!won){Set("fr:rival:"+town+":next",Now+RivalHours);return;}
            Set("fr:rival:"+town,"won");
            Record("rival:"+town,new(town,Now,Now+LocalNewsHours,4,10,"Zafer · Meydan okuma",[]));
        });
    }
    EnemyNpc CreateRival(EnemyDefinition definition)
    {
        var npc=EnemyCatalog.Create(definition);
        return new BiomeEnemyNpc(npc.Name,npc.VisualAssetId,npc.MaxHealth+4*s.Player.Level,npc.BaseArmorClass,
            npc.Class,npc.RewardGold,definition.Biome){Weapon=npc.Weapon,Behavior=npc.Behavior,Traits=npc.Traits};
    }

    LocalTopic? OpinionTopic(string npc)
    {
        if(!FearRespectData.Current.Reactions.ContainsKey(npc))return null;
        string line=ReactionOf(npc);
        return line==""?null:new("","Hakkında ne düşünüyor?",line);
    }
}
