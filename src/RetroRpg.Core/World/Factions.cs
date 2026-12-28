using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public record GuildRank(string Name,string Perk);
public record Guild(string Id,string Name,string Seat,int From,int To,string Rep,string NpcId,string Art,bool Secret,string Hint,
    string History,string Aim,string Values,string Oath,string Rival,string RivalText,string Clash,string Require,
    GuildRank[] Ranks,Dictionary<string,string> Texts);
public record Objection(string Text,string Good,string[] Bad);

public sealed class GuildData
{
    public static GuildData Current { get; }=Load();
    public IReadOnlyDictionary<string,Guild> Groups { get; private init; }=null!;
    public Objection[] Objections { get; private init; }=[];
    public string[] Formulas { get; private init; }=[];

    private static GuildData Load()
    {
        using var stream=typeof(GuildData).Assembly.GetManifestResourceStream("Factions.json")!;
        using var json=JsonDocument.Parse(stream);
        T Read<T>(string key)=>json.RootElement.GetProperty(key).Deserialize<T>(JsonSerializerOptions.Web)!;
        var data=new GuildData { Groups=Read<Guild[]>("groups").ToDictionary(x=>x.Id),Objections=Read<Objection[]>("objections"),Formulas=Read<string[]>("formulas") };
        foreach(var g in data.Groups.Values)
            if(g.Ranks.Length!=3 || !data.Groups.ContainsKey(g.Rival) || g.Clash!="" && data.Groups[g.Clash].Clash!=g.Id)throw new InvalidDataException(g.Id);
        return data;
    }
}

// Status: "" tanışılmadı, candidate, member, left, expelled.
// Step: entry, idle1, trial, oath, idle2, done. Bitmiş basamağa dönülmez, bu yüzden hiçbir ödül ikinci kez verilmez.
public sealed record GuildState
{
    public string Id { get; init; }="";
    public string Status { get; init; }="";
    public string Step { get; init; }="";
    public int Rank { get; init; }
    public int Former { get; init; } // Düşmeden ya da ayrılmadan önceki rütbe.
    public bool Atoned { get; init; }
    public bool Betrayed { get; init; }
    public int Since { get; init; }
    public int Wait { get; init; }
    public int Count { get; init; }
    public string Data { get; init; }="";
    public string Verdict { get; init; }="";
    public string Note { get; init; }="";
}
public sealed record GuildLog(int Id,string Group,int Hour,int Amount,string Reason,bool Seen);
// Haber taşıyıcıyla gider. Varana kadar karşı taraf hiçbir şey bilmez, ekranı da bunu söylemez.
public sealed record GuildNews(string Key,string To,int Due,int Amount,string Reason,bool Applied);
public sealed record GuildResult(string Text,NewsRoll? Roll=null);
public sealed record GuildPlace(string Id,string Title,HexCoordinate Hex,string Town="");

public sealed class GuildRecord(string id,string title,string description,QuestObjective objective) : Quest(id,title,description,[objective])
{
    public override string KindName=>"GRUP KAYDI";
}

// Üç ayrı ölçü: şehir itibarı LivingWorld'de, kişisel saygı kişide, grup güveni ve rütbesi burada.
public sealed partial class Factions(GameSession session)
{
    public const int RejoinHours=72, TrialHours=24, Distrust=-20;
    private const string StateKey="guild:state:", LogKey="guild:log:", NewsKey="guild:news:";
    private readonly GameSession s=session;
    private readonly Dictionary<string,object> _parsed=[];
    private Dictionary<string,string> F=>s.Flags;
    private int Now=>s.TotalHours;
    private int Number(string key,int fallback=0)=>int.TryParse(F.GetValueOrDefault(key),out int value)?value:fallback;
    public static Guild Info(string id)=>GuildData.Current.Groups[id];
    public static IEnumerable<string> All=>GuildData.Current.Groups.Keys;
    private static string T(string id,string key)=>Info(id).Texts[key];

    private TRecord Parse<TRecord>(string raw) where TRecord : class
    {
        if(!_parsed.TryGetValue(raw,out var found))_parsed[raw]=found=JsonSerializer.Deserialize<TRecord>(raw)!;
        return (TRecord)found;
    }
    public GuildState State(string id)=>F.TryGetValue(StateKey+id,out var raw)?Parse<GuildState>(raw):new GuildState { Id=id };
    private GuildState Store(GuildState n) { F[StateKey+n.Id]=JsonSerializer.Serialize(n); return n; }
    public int Rank(string id)=>State(id) is { Status:"member" } n?n.Rank:0;
    public int Standing(string id)=>s.Living.Reputation("guild:"+id);
    public string RankName(string id)=>State(id) switch
    {
        { Status:"candidate" }=>"Aday işinde",{ Status:"member" } n=>Info(id).Ranks[n.Rank-1].Name,{ Status:"left" }=>"Ayrıldın",{ Status:"expelled" }=>"Kovuldun",_=>"Tanışmadın"
    };
    private int Draw(string key,int range)
    {
        uint h=2166136261;
        foreach(char c in F.GetValueOrDefault("social:seed","")+"lonca"+key)h=unchecked((h^c)*16777619);
        return (int)(h%range);
    }

    // ---- Güven ve kayıt ----
    private void Change(string id,int amount,string reason)
    {
        int before=Standing(id);
        s.Living.ChangeReputation("guild:"+id,amount);
        int n=Number("guild:logs")+1;
        F["guild:logs"]=n.ToString();
        F[LogKey+n]=JsonSerializer.Serialize(new GuildLog(n,id,Now,Standing(id)-before,reason,false));
    }
    public GuildLog[] Logs(string id)=>F.Where(x=>x.Key.StartsWith(LogKey,StringComparison.Ordinal)).Select(x=>Parse<GuildLog>(x.Value)).Where(x=>x.Group==id).OrderByDescending(x=>x.Id).ToArray();
    // Oyuncu nedeni ancak grubun temsilcisiyle görüşünce öğrenir.
    public void Learn(string id)
    {
        foreach(var log in Logs(id).Where(x=>!x.Seen))F[LogKey+log.Id]=JsonSerializer.Serialize(log with { Seen=true });
    }

    // Gerçek taşıyıcıların kalkış ve yol saatleriyle en erken varış.
    public static int Arrival(string from,string to,int open)
    {
        Dictionary<string,int> best=new(){[from]=open};
        HashSet<string> done=[];
        while(best.Where(x=>!done.Contains(x.Key)).OrderBy(x=>x.Value).ThenBy(x=>x.Key,StringComparer.Ordinal).FirstOrDefault() is { Key:not null } next)
        {
            if(next.Key==to)return next.Value;
            done.Add(next.Key);
            foreach(var leg in NewsCatalog.Routes.Values)
            {
                string other=leg.A==next.Key?leg.B:leg.BothWays && leg.B==next.Key?leg.A:"";
                if(other=="" || done.Contains(other))continue;
                int due=SocialNews.Departure(leg,next.Value)+leg.TravelHours;
                if(!best.TryGetValue(other,out int old) || due<old)best[other]=due;
            }
        }
        return int.MaxValue;
    }
    // to: bir grup kimliği ya da "town:<yerleşim>".
    private void Send(string key,string from,string to,int amount,string reason)
    {
        if(F.ContainsKey(NewsKey+key))return;
        string seat=to.StartsWith("town:")?to[5..]:Info(to).Seat;
        F[NewsKey+key]=JsonSerializer.Serialize(new GuildNews(key,to,Arrival(from,seat,Now+LivingWorld.LocalNewsHours),amount,reason,false));
    }
    internal GuildNews[] News=>F.Where(x=>x.Key.StartsWith(NewsKey,StringComparison.Ordinal)).Select(x=>Parse<GuildNews>(x.Value)).ToArray();

    internal void Tick()
    {
        foreach(var news in News.Where(x=>!x.Applied && x.Due<=Now))
        {
            F[NewsKey+news.Key]=JsonSerializer.Serialize(news with { Applied=true });
            if(news.To.StartsWith("town:"))s.Living.ChangeReputation(news.To[5..],news.Amount);
            else Change(news.To,news.Amount,news.Reason);
        }
        Rules();
        foreach(string id in All)
        {
            var n=State(id);
            if(n.Status!="member")continue;
            if(n.Rank==3 && Standing(id)<0)Demote(id,"Grubun sana güveni sıfırın altına indi.");
            else if(n.Rank is 1 or 2 && Standing(id)<Distrust)Demote(id,"Grubun sana güveni tükendi.");
        }
    }

    // Grubun yeminini çiğneyen olaylar. Yalnız bilinen olay sayılır ve her biri bir kez işler.
    private void Rules()
    {
        bool Once(string key)=>F.TryAdd("guild:rule:"+key,"1");
        foreach(var c in s.Justice.Cases.Where(c=>!c.Innocent && c.Kind!="purse"))
        {
            if(c.NamedHour>=0 && s.Justice.NoticeHour(c,"salt")<=Now && Once("merchants:"+c.Id))
            {
                Change("merchants",c.Goods==CrateName?-25:-10,c.Goods==CrateName?"Lonca sandığını çaldığın duyuldu.":"Hırsızlık yaptığın Tuz Yolu’nda duyuldu.");
                if(Rank("merchants")>=1)Demote("merchants","Adın hırsızlık ilanında geçti.");
            }
            if(c.Offer is "ration" or "healing-potion" or "greater-healing" or "antidote" or "bandage" && c.Stage is not CrimeStage.Hidden && c.FoundHour>=0 && State("thieves").Status!="" && Once("thieves:"+c.Id))
            {
                Change("thieves",-10,"Ekmek ya da ilaç çaldın.");
                if(Rank("thieves")>=2)Demote("thieves","Ekmek ya da ilaç çalarak yeminini bozdun.");
            }
        }
        if(State("mercs").Status!="")
            foreach(string threat in s.Living.ThreatsHeardIn("windmill"))
                if(Once("mercs:"+threat))Change("mercs",-6,"Silahsız birini tehdit ettiğin duyuldu.");
    }

    private void Demote(string id,string reason)
    {
        var n=State(id);
        if(n.Status!="member")return;
        Store(n.Rank==3?n with { Rank=2,Former=3,Note=reason }:n with { Status="expelled",Rank=0,Former=n.Rank,Note=reason });
    }

    // ---- Yer ve saat ----
    public static bool OpenAt(string id,int hour) { var g=Info(id); return g.From<g.To?hour>=g.From && hour<g.To:hour>=g.From || hour<g.To; }
    public bool Open(string id)=>OpenAt(id,s.Hour);
    public string Hours(string id)=>$"{Info(id).From:00}.00–{Info(id).To%24:00}.00";
    // Gizli grup, tanışılana kadar yalnız kendi saatinde ve adı söylenmeden görünür.
    public string[] Seats(string town)=>All.Where(id=>Info(id).Seat==town && (!Info(id).Secret || Open(id) || State(id).Status!="")).ToArray();
    public string SeatName(string id)=>Info(id).Secret && State(id).Status==""?id=="thieves"?"Sönük bir fener":"Işığı yanan salon":Info(id).Name;
    public string[] Known=>All.Where(id=>State(id).Status!="" || !Info(id).Secret).ToArray();

    private static readonly HexCoordinate Bridge=new(1,-1),Mill=new(-2,2),Raider=new(34,-3),Slope=new(39,-11),Nest=new(43,-13),Stone=new(-22,-13);
    // Şu an gidilecek yerler. Yerleşimdeki iş yerleşimin grup sayfasında, yoldaki iş “Çevreyi ara” ile açılır.
    public GuildPlace[] Places(string id)
    {
        var n=State(id);
        GuildPlace Town(string town,string title)=>new(id,title,s.Living.Home(town)!.Value,town);
        return (id,n.Status,n.Step) switch
        {
            ("merchants","candidate","entry") when CrateFree=>[Town("port","Gümrükteki sandık")],
            ("mercs","candidate","entry") when n.Data!="cleared"=>[new(id,"Devrik araba",Raider)],
            ("academy","candidate","entry")=>[new(id,"Taş Köprü’de ölçüm",Bridge),new(id,"Un Değirmeni’nde ölçüm",Mill)],
            ("hunters","candidate","entry")=>[new(id,"Yanık yamaç",Slope)],
            ("hunters","member","trial")=>[new(id,"Kartal yuvası",Nest)],
            ("imperials","candidate","entry")=>new[]{("birch","Merrin’in mektubu"),("greenford","Zarek’in mektubu")}.Where(x=>!n.Data.Contains(x.Item1)).Select(x=>Town(x.Item1,x.Item2)).ToArray(),
            ("drakmor","member","trial") when n.Data!="moved"=>[new(id,"Sınır taşı",Stone)],
            _=>[]
        };
    }
    public GuildPlace? StepHere=>All.SelectMany(Places).FirstOrDefault(p=>p.Town=="" && p.Hex.DistanceTo(s.CurrentHex)<=(p.Hex==Bridge || p.Hex==Mill?0:1));
    public GuildPlace[] StepsIn(string town)=>All.SelectMany(Places).Where(p=>p.Town==town).ToArray();

    // ---- Ortak akış ----
    public string RequireBlock(string id)
    {
        if(Standing(id)<Distrust)return "Sana güvenmiyorlar";
        var p=s.Player;
        return id switch
        {
            "merchants" when s.Justice.Wanted("salt").Length>0=>"Tuz Yolu’nda aranıyorsun",
            "thieves" when !s.Justice.Masked=>"Önce yüzünü ört",
            "mercs" when p.EquippedWeapon==null=>"Kuşanılmış silahın yok",
            "hunters" when !F.ContainsKey("camp:slept:Mountain") && !F.ContainsKey("camp:slept:Snow")=>"Dağda ya da karda kamp kurmadın",
            "imperials" when s.Justice.Wanted("reeds").Length>0=>"Sazlık’ta aranıyorsun",
            "drakmor" when p.Health*2<p.MaxHealth=>"Önce iyileş",
            _=>""
        };
    }
    // Yemin çatışması oyuncunun kendi yeminidir. Karşıdaki temsilci bunu bilmez, yalnız oyuncu görür.
    public string Clash(string id)=>Info(id).Clash is { Length:>0 } other && Rank(other)>=2?$"Önce {Info(other).Name} yeminini bırakmalısın":"";
    private string Waiting(GuildState n)=>n.Wait>Now?$"{n.Wait-Now} saat sonra":"";
    private bool Learned=>s.Player.Stats.Intelligence>=12 || s.Player.Background.Id=="temple-student" ||
        s.Player.Background.Choices.Any(x=>x.Id is "education-academy" or "profession-scribe" or "childhood-books" or "education-temple");

    public LawAct[] Acts(string id)
    {
        var n=State(id);
        if(!Open(id))return [];
        string need=RequireBlock(id);
        List<LawAct> acts=[];
        switch(n.Status)
        {
            case "":
                if(id=="academy" && !Learned)
                {
                    acts.Add(new("join-fee","Harcı öde, adaylığa başla · 4 altın",need!=""?need:s.Player.Gold<4?$"{4-s.Player.Gold} altın eksik":""));
                    acts.Add(new("join-work","Kopya çıkar, adaylığa başla · 6 saat",need));
                }
                else acts.Add(new("join","Adaylığa başla",need));
                break;
            case "left":
                acts.Add(new("rejoin","Geri dön",Waiting(n)!=""?Waiting(n):Standing(id)<Distrust?"Sana güvenmiyorlar":n.Former>=2?Clash(id):""));
                break;
            case "candidate":
                acts.AddRange(EntryActs(id,n).Select(a=>Standing(id)<Distrust?a with { Block="Sana güvenmiyorlar" }:a));
                acts.Add(new("quit","Adaylıktan vazgeç"));
                break;
            case "member":
                if(n.Step=="idle1")acts.Add(new("trial","Sorumluluk sınavını iste"));
                if(n.Step=="trial")acts.AddRange(TrialActs(id,n));
                if(n.Step=="oath")acts.Add(new("oath","Yemin et",Clash(id)));
                if(n.Step=="idle2" && n.Rank>=2)acts.AddRange(Verdicts(id).Select(v=>new LawAct("verdict:"+v.Id,v.Label+" · "+Price(v),n.Data==v.Id && v.Check!=null?"Denedin":"",v.Check?.Invoke(s))));
                acts.AddRange(Services(id));
                acts.Add(new("leave",n.Rank>=2?"Yemini bırak, ayrıl · güven −5":"Ayrıl · güven −5"));
                break;
        }
        bool lost=n.Status=="expelled" || n.Status=="member" && n.Former>n.Rank || n.Status is "" or "candidate" or "left" && Standing(id)<Distrust;
        if(lost && !n.Betrayed && !n.Atoned)
        {
            string clash=n.Former>=2?Clash(id):"";
            acts.Insert(0,new("atone-gold","Telafi et · 20 altın",clash!=""?clash:s.Player.Gold<20?$"{20-s.Player.Gold} altın eksik":""));
            acts.Insert(1,new("atone-work","Telafi et · 24 saat karşılıksız çalış",clash));
        }
        return [.. acts];
    }

    // Temsilcinin o anki sözü.
    public string Line(string id)
    {
        var n=State(id);
        if(!Open(id))return $"Temsilci {Hours(id)} arasında burada.";
        if(n.Status is "" or "candidate" or "left" && Standing(id)<Distrust)return "“Ne yaptığını duydum. Önce hatanı telafi et, sonra konuşuruz.”";
        string text=(n.Status,n.Step) switch
        {
            ("",_) when id=="thieves" && !s.Justice.Masked=>"“Yüzün açık. Gişedeki memur da seni görür. Önce yüzünü ört, öyle gel.”",
            ("",_)=>T(id,"greet"),("expelled",_)=>T(id,"expelled"),("left",_)=>"“Hoş geldin. Yerin hâlâ duruyor. Geri dönmek ister misin?”",
            ("candidate",_)=>EntryLine(id,n),(_,"idle1")=>T(id,"entered"),(_,"trial")=>TrialLine(id,n),(_,"oath")=>T(id,"oath"),
            (_,"idle2")=>T(id,"member")+"\n"+T(id,"verdict"),_=>T(id,"done")
        };
        return n.Note==""?text:text+"\n"+n.Note;
    }

    public GuildResult Act(string id,string act,IDiceRoller dice)
    {
        if(Acts(id).FirstOrDefault(x=>x.Id==act) is not { } option)return new("Bu artık geçerli değil.");
        if(option.Block!="")return new(option.Block+".");
        var result=Run(id,act,option,dice);
        Tick();
        return result;
    }

    private GuildResult Run(string id,string act,LawAct option,IDiceRoller dice)
    {
        var n=State(id);
        if(n.Note!="")n=Store(n with { Note="" });
        switch(act)
        {
            case "join": case "join-fee": case "join-work":
                if(act=="join-fee")s.Player.Gold-=4;
                if(act=="join-work")s.AdvanceHours(6);
                Store(n with { Status="candidate",Step="entry",Since=Now });
                return new(T(id,"entry"));
            case "quit":
                Store(n with { Status="",Step="",Data="",Count=0 });
                // İmzayla alınan sandık vazgeçerken burada kalır, yeniden gümrüğe döner.
                if(id=="merchants" && Crate is { StolenCase:0 } held)s.Player.Inventory.Remove(held);
                return new("“Anlıyorum. Fikrin değişirse yine gel.” Adaylıktan vazgeçtin. Güven değişmedi.");
            case "trial":
                Store(n with { Step="trial",Since=Now,Data="",Count=0 });
                return new(TrialLine(id,State(id)));
            case "oath":
                Store(n with { Step="idle2",Rank=2,Data="",Count=0 });
                return new($"“{Info(id).Oath}” Yemin ettin. Yeni rütben {Info(id).Ranks[1].Name}. {Info(id).Ranks[1].Perk}");
            case "leave":
                Change(id,-5,"Kendi isteğinle ayrıldın.");
                Store(State(id) with { Status="left",Rank=0,Former=n.Rank,Wait=Now+RejoinHours });
                return new("Gruptan ayrıldın. Hizmetlerini artık kullanamazsın. Üç gün sonra geri dönebilirsin.");
            case "rejoin":
                Store(n with { Status="member",Rank=Math.Min(n.Former,2),Former=0,Wait=0 });
                return new($"Gruba geri döndün. Rütben {RankName(id)}.");
            case "atone-gold": case "atone-work":
                if(act=="atone-gold")s.Player.Gold-=20; else s.AdvanceHours(24);
                if(Standing(id)<5)Change(id,5-Standing(id),"Telafi ettin.");
                n=State(id);
                // Ayrılanın borcu kapanır. Dönüş süresi ve yeminler ayrıca denetlenir.
                if(n.Status=="left")
                {
                    Store(n with { Atoned=true,Note="" });
                    return new("Hatanı telafi ettin. Yeniden üye olmak için bekleme süresi dolmalı.");
                }
                Store(n with { Atoned=true,Status=n.Former>0?"member":n.Status,Rank=n.Former>0?n.Former:n.Rank,Former=0,Note="" });
                return new(n.Former>0?$"Hatanı telafi ettin. Rütben yeniden {RankName(id)}. İkinci bir telafi hakkın yok.":"Hatanı telafi ettin. Yeniden başlayabilirsin.");
        }
        if(act.StartsWith("verdict:"))return Decide(id,Verdicts(id).First(v=>"verdict:"+v.Id==act),dice);
        if(act.StartsWith("svc:"))return Serve(id,act);
        return n.Status=="candidate"?EntryAct(id,act,option,dice):TrialAct(id,act,option,dice);
    }

    private GuildResult Enter(string id,int gold,string extra="")
    {
        s.Player.Gold+=gold;
        Change(id,10,"Giriş işini bitirdin.");
        Store(State(id) with { Status="member",Step="idle1",Rank=1,Data="",Count=0,Wait=0 });
        return new($"{(extra==""?T(id,"entered"):extra)} {(gold>0?$"+{gold} altın. ":"")}Rütben {Info(id).Ranks[0].Name}. {Info(id).Ranks[0].Perk}");
    }
    private GuildResult Prove(string id,string text="",int gain=15)
    {
        Change(id,gain,"Sorumluluk sınavını geçtin.");
        Store(State(id) with { Step="oath",Data="",Count=0,Wait=0 });
        return new(text==""?T(id,"right"):text);
    }

    // Yalnız ekran denetimi: sayfayı istenen basamakta açar. Oyun akışı bunu çağırmaz.
    public void StageForQa(string id,string step,int rank)
    {
        if(Standing(id)<25)Change(id,25-Standing(id),"Ekran denetimi.");
        Store(State(id) with { Status="member",Step=step,Rank=rank,Since=Now,Data="",Count=0,Wait=0 });
    }

    public string Journal(string id)=>State(id) is var n && n.Status is "candidate" or "member" && Places(id).FirstOrDefault() is { } p?p.Title+": "+(p.Town==""?"yakınında ÇEVREYİ ARA.":Justice.TownName(p.Town)+", HALK içindeki GRUPLAR."):
        $"{Info(id).Rep}: {Justice.TownName(Info(id).Seat)}, {Hours(id)}.";

    public IEnumerable<Quest> JournalQuests()
    {
        foreach(string id in All)
        {
            var n=State(id);
            if(n.Status=="")continue;
            var last=Logs(id).FirstOrDefault(x=>x.Seen);
            string about=$"{RankName(id)}. Grup güveni {Standing(id):+0;-0;0}."+(last==null?"":$" Son kayıt: {last.Reason} {last.Amount:+0;-0;0}.")+" "+Info(id).Aim;
            var q=new GuildRecord("guild-"+id,Info(id).Name,about,new("guild",Info(id).Rep,Journal(id),Places(id).FirstOrDefault()?.Hex ?? s.Living.Home(Info(id).Seat)));
            q.Start();
            if(n.Status is "left" or "expelled")q.Fail(n.Status=="left"?"Gruptan ayrıldın.":"Gruptan çıkarıldın.");
            else if(n.Step=="done")q.Complete(Outcome(id));
            yield return q;
        }
    }
}
