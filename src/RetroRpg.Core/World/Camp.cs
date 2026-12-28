using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Slots: tencereye giren her malzeme için kullanılabilecek adlar. Hangisinin harcanacağını oyuncu seçer.
public record CampRecipe(string Name,string[][] Slots,int Healing,string Effect,string Text,int Hours=1);
public record CampPlace(string Biome,string Name,string Unlit,string Lit,string[] Quiet,string Wood,int FireDc,bool Cold,
    string[] Beasts,string BeastLine,string Outlaw,string OutlawLine,string VisitorArt,string Visitor,string VisitorLine,
    string Gift,string Proverb,CampRecipe Recipe);

public sealed class CampData
{
    public static CampData Current { get; }=Load();
    public IReadOnlyDictionary<Biome,CampPlace> Places { get; private init; }=null!;
    public IReadOnlyDictionary<string,string> Memories { get; private init; }=null!;
    public IReadOnlyDictionary<string,string> Nightmares { get; private init; }=null!;

    private static CampData Load()
    {
        using var stream=typeof(CampData).Assembly.GetManifestResourceStream("Camp.json")!;
        using var json=JsonDocument.Parse(stream);
        T Read<T>(string key)=>json.RootElement.GetProperty(key).Deserialize<T>(JsonSerializerOptions.Web)!;
        var data=new CampData { Places=Read<CampPlace[]>("places").ToDictionary(x=>Enum.Parse<Biome>(x.Biome)),
            Memories=Read<Dictionary<string,string>>("memories"),Nightmares=Read<Dictionary<string,string>>("nightmares") };
        foreach(var biome in Enum.GetValues<Biome>())
            if(!data.Places.ContainsKey(biome))throw new InvalidDataException("Kamp yeri: "+biome);
        return data;
    }
}

public enum CampStage { Camp, Event, Resolved }

// Gecenin tek kaydı. At, kampın bildiği son saattir. Saat başka bir yolla ilerlediyse ya da oyuncu
// yer değiştirdiyse bu kayıt geçersizdir, böylece eski gece hiçbir yerde yeniden canlanmaz.
public sealed record CampNight
{
    public int Id { get; init; }
    public int Road { get; init; } // Kayıttaki yol noktasının anahtarı. Yükleme oyuncuyu bu noktaya koyar.
    public int At { get; init; }
    public string Fire { get; init; }=""; // "", small, big
    public bool Ash { get; init; } // Bu yerde ateş yandı, iz kalır.
    public string Meal { get; init; }="";
    public string Effect { get; init; }=""; // calm, alert, share
    public bool? Cold { get; init; } // Uyku başlarken ölçülür. Gece ortasında dönen hava verilen sözü bozmaz.
    public bool Sat { get; init; }
    public bool Calm { get; init; } // Ateş başında anlatıldı.
    public CampStage Stage { get; init; }
    public string Plan { get; init; }="";
    public string Event { get; init; }="";
    public string Town { get; init; }="";
    public int Left { get; init; }
    public int Healed { get; init; }
    public int Power { get; init; }
    public bool Surprised { get; init; }
    public bool Tried { get; init; }
    public int Mark { get; init; }
    public string Note { get; init; }="";
}

// Yüzdeler aynı sırayla çekilen tek zardan okunur. Ekranda görünen ile geceyi belirleyen aynıdır.
public sealed record CampOdds(int Law,int Beast,int Outlaw,int Visitor,int Nightmare,string Calm="")
{
    public int Total=>Law+Beast+Outlaw+Visitor+Nightmare;
}
public sealed record CampPlan(string Id,string Label,int Hours,string Text);
public sealed record CampResult(string Text,NewsRoll? Roll=null);

public sealed partial class Camp(GameSession session)
{
    public const int RestHours=8, WatchHours=2, EventGap=16, RaidGap=72, TraceHours=48;
    public const string MealName="Kamp Yemeği";
    private const string NightKey="camp:night";
    private readonly GameSession s=session;
    private string _raw="";
    private CampNight? _parsed;
    private Dictionary<string,string> F=>s.Flags;
    private int Now=>s.TotalHours;
    private int Number(string key,int fallback=0)=>int.TryParse(F.GetValueOrDefault(key),out int value)?value:fallback;
    private HexTile Tile=>s.Map.Get(s.CurrentHex)!;
    public CampPlace Place=>CampData.Current.Places[Tile.Biome];

    private CampNight? Saved
    {
        get
        {
            if(!F.TryGetValue(NightKey,out var raw))return null;
            if(raw!=_raw) { _parsed=JsonSerializer.Deserialize<CampNight>(raw); _raw=raw; }
            return _parsed;
        }
    }
    public CampNight? Night=>s.Justice.Jail==null && s.Player.IsAlive && Saved is { } n &&
        n.Road==Road && n.At==Now?n:null;
    private CampNight Current=>Night ?? new CampNight { Id=Number("camp:count")+1,Road=Road,At=Now };
    private int Road=>RoadNetwork.World.Key(s.RoadNode);
    private CampNight Store(CampNight n)
    {
        n=n with { At=Now };
        F["camp:count"]=n.Id.ToString();
        F[NightKey]=JsonSerializer.Serialize(n);
        return n;
    }
    internal void End()=>F.Remove(NightKey);
    private void Pass(int hours) { if(hours>0)s.AdvanceHours(hours); }
    private int Draw(string key,int range)
    {
        uint h=2166136261;
        foreach(char c in F.GetValueOrDefault("social:seed","")+"kamp"+key)h=unchecked((h^c)*16777619);
        return (int)(h%range);
    }

    private static int Bonus(PlayerCharacter p,BackgroundStat stat)=>WorldEncounter.CheckBonus(p,stat);
    private NewsCheck Check(string name,BackgroundStat stat,int dc)=>new(name,Bonus(s.Player,stat),dc);

    // ---- Yer ----
    public bool OnWater=>RoadNetwork.World.OnWater(s.RoadNode);
    // Buz geçididir, konak yeri değil. Harita ekranı kampı burada açmaz.
    public bool OnIce=>RoadNetwork.World.OnIce(s.RoadNode);
    private string Near(int distance) { var (town,far)=s.Living.NearestTown(s.CurrentHex); return far<=distance?town:""; }
    public bool Settled=>s.Living.TownAt(s.CurrentHex)!="" || WorldLocationCatalog.FindAt(Tile) is not null;
    public string PlaceName=>OnWater?"Kayık üstü":s.Living.TownAt(s.CurrentHex) is { Length:>0 } town?Justice.TownName(town)+" kenarı":Settled?"Yerleşim kenarı":Place.Name;

    // Verilmiş kararların bu geceye değen izi. Yalnız yakındaki yer için söylenir.
    public string LocalNote=>Near(6) switch
    {
        "ash" when s.Living.Evacuated("ash")=>"Yaylada hiç ışık yok. Evler boşaltıldı.",
        "roots" when s.World.ForestBurned=>"Rüzgâr, yanan ormanın kokusunu getiriyor.",
        "roots" when s.World.RootsMoved=>"Karşı kıyıda, taşınan ailelerin çadırlarında ışık var.",
        "roots" when s.World.GroveSilent=>"Koru artık hiç ses çıkarmıyor.",
        "citadel" when s.World.FamiliesAtRedburg=>"Kale avlusunda, ormandan gelen ailelerin ateşleri yanıyor.",
        "weir" when s.World.WheelStopped=>"Su akıyor ama değirmenin çarkı dönmüyor.",
        "frost" when s.World.Closure(RoadSection.WinterGate) is not null=>"Geçidin kapısı kapalı. Yukarıda kimse yok.",
        _=>""
    };

    private (int Hour,int Q,int R)? Trace
    {
        get
        {
            var p=F.GetValueOrDefault("camp:trace","").Split(',');
            return p.Length==3 && int.TryParse(p[0],out int h) && int.TryParse(p[1],out int q) && int.TryParse(p[2],out int r)?(h,q,r):null;
        }
    }
    public bool Followed=>Trace is { } t && Now-t.Hour<TraceHours && new HexCoordinate(t.Q,t.R).DistanceTo(s.CurrentHex) is >0 and <=6;

    // ---- Hava ----
    public Sky Air=>s.Weather.Here;
    // Kampın girişinde yazan kısa etki. Açık ve etkisiz havada boştur.
    public string AirNote
    {
        get
        {
            if(OnWater || Air.Fire==0 && !Air.Cold && Air!=Sky.Fog)return "";
            var parts=new List<string>();
            if(!Lit && Air.Fire>0 && FireCheck is { } check)parts.Add($"ateş için {check.Minimum}+ gerekir");
            if(Air.Cold && !Lit && !Place.Cold)parts.Add("ateş yakmazsan yarı dinlenirsin");
            if(Air==Sky.Fog)parts.Add("sis yüzünden yaklaşanı geç görürsün");
            if(Air.Severe)parts.Add("yolda az insan var");
            return parts.Count==0?Air.Name+".":$"{Air.Name}: {string.Join(", ",parts)}.";
        }
    }

    // ---- Ateş ----
    public bool Lit=>Night?.Fire is "small" or "big";
    public string FireBlock=>OnWater?"Kayıkta ateş yakılmaz":Night is { Stage:not CampStage.Camp }?"Gece başladı":"";
    private bool HasTorch=>s.Player.Inventory.Items.OfType<QuestItem>().Any(x=>x.QuestKey=="tool:torch");
    // Yağış ve rüzgâr ateşi zorlaştırır, engellemez. Tutmazsa bir saat sürer ama sonunda yanar.
    private int FireDc=>Air.Fire==0?Place.FireDc:Math.Max(8,Place.FireDc)+Air.Fire;
    public NewsCheck? FireCheck=>Lit || Night?.Ash==true || FireDc==0?null:Check("Bilgelik",BackgroundStat.Wisdom,FireDc-(HasTorch?3:0));
    public string FireNote=>Lit?"Ateşi istediğin zaman büyütüp küçültebilirsin.":Night?.Ash==true?"Köz hâlâ sıcak, ateş kolayca yeniden yanar.":
        Place.Wood+(FireCheck==null?" Hemen tutuşur.":" Tutmazsa yakmak bir saat sürer."+(HasTorch?" Meşalen işi kolaylaştırıyor.":""));

    public LawAct[] FireActs()
    {
        string now=Night?.Fire ?? "";
        LawAct Kind(string id,string text)=>new(id,text,now==id?"Şimdi böyle yanıyor":FireBlock,FireCheck);
        List<LawAct> acts=[Kind("small","Küçük ateş · uzaktan az görünür, ısıtır, yemek pişirir"),Kind("big","Büyük ateş · hayvanları uzak tutar ama uzaktan görünür")];
        if(now!="")acts.Add(new("out","Ateşi söndür · seni gören olmaz ama üşürsün ve hayvanlar yaklaşır",FireBlock));
        return [.. acts];
    }

    public CampResult Fire(string id,IDiceRoller dice)
    {
        var act=FireActs().FirstOrDefault(x=>x.Id==id);
        if(act==null)return new("Ateş zaten sönük.");
        if(act.Block!="")return new(act.Block+".");
        var n=Current;
        if(id=="out") { Store(n with { Fire="" }); return new("Ateşi toprakla örtüp söndürdün. Gözlerin karanlığa alışıyor."); }
        NewsRoll? roll=act.Check is { } check?LivingWorld.Check(check,dice):null;
        if(roll is { Passed:false })Pass(1);
        Store(n with { Fire=id,Ash=true });
        return new((roll is { Passed:false }?"Bir saat uğraştın, sonunda yandı. ":roll!=null?"İlk kıvılcımda yandı. ":n.Fire!=""?"":"Ateş yandı. ")+
            (id=="big"?"Alevler boyun kadar yükseldi.":"Ateşi küçük tutup çevresini taşla kapattın."),roll);
    }

    // ---- Yemek ----
    public static CampRecipe Basic { get; }=new(MealName,[["Yol Azığı","Azık","Yabani Bal","Şifalı Ot"]],5,"","Eldekiyle hazırlanan sade kamp yemeği.",0);
    public CampRecipe[] Recipes=>[Basic,Place.Recipe];
    public static string EffectText(string effect)=>effect switch
    {
        "calm"=>"bu gece kâbus gelmez","alert"=>"bu gece baskına hazırlıksız yakalanmazsın","share"=>"bu gece konuşma zarların 3 kolaylaşır",_=>""
    };
    public string RecipeBlock(CampRecipe r)=>Night is { Stage:not CampStage.Camp }?"Gece başladı":!Lit?"Önce ateş yak":
        r!=Basic && Night!.Meal!=""?"Bu gece pişirdin":Missing(r) is { Length:>0 } lack?lack+" eksik":"";
    private IEnumerable<Consumable> Pantry=>s.Player.Inventory.Items.OfType<Consumable>().Where(x=>x.IsCookingIngredient);
    private string Missing(CampRecipe r)
    {
        // Aynı malzeme iki göze birden sayılmaz.
        var left=Pantry.ToList();
        foreach(var slot in r.Slots.OrderBy(x=>x.Length))
        {
            var item=left.FirstOrDefault(x=>slot.Contains(x.Name));
            if(item==null)return string.Join(" ya da ",slot.Where(x=>x!="Azık"));
            left.Remove(item);
        }
        return "";
    }
    // Aynı ad ve kaynaktaki eşyalar tek satırdır. Çalıntı olan ayrı görünür.
    public Consumable[] Options(CampRecipe r,IReadOnlyList<Consumable> chosen)=>chosen.Count>=r.Slots.Length?[]:
        Pantry.Where(x=>!chosen.Contains(x) && r.Slots[chosen.Count].Contains(x.Name)).DistinctBy(x=>(x.Name,x.StolenCase>0)).ToArray();
    public int Count(Consumable item,IReadOnlyList<Consumable> chosen)=>Pantry.Count(x=>!chosen.Contains(x) && x.Name==item.Name && x.StolenCase>0==item.StolenCase>0);

    public CampResult Cook(CampRecipe asked,IReadOnlyList<Consumable> chosen)
    {
        var r=Recipes.FirstOrDefault(x=>x.Name==asked.Name);
        if(r==null)return new("Bu tarif burada pişmez.");
        if(RecipeBlock(r) is { Length:>0 } block)return new(block+".");
        if(chosen.Count!=r.Slots.Length || chosen.Distinct().Count()!=chosen.Count ||
            chosen.Where((x,i)=>!r.Slots[i].Contains(x.Name) || !s.Player.Inventory.Items.Contains(x)).Any())return new("Malzemeler artık çantanda değil. Hiçbir şey harcanmadı.");
        var n=Current;
        foreach(var item in chosen)s.Player.Inventory.Remove(item);
        bool herb=r!=Basic && chosen.Any(x=>x.Name=="Şifalı Ot");
        s.Player.Inventory.Add(new Consumable(r.Name,r==Basic?6:8,.4,r.Healing,curesStatusId:herb?"poison":null));
        Pass(r.Hours);
        Store(r==Basic?n:n with { Meal=r.Name,Effect=r.Effect });
        return new($"{string.Join(" ve ",chosen.Select(x=>x.Name))} harcandı. {r.Name} çantanda: +{r.Healing} CAN{(herb?", zehri temizler":"")}."+
            (r.Effect==""?"":$" Kalanını hemen yedin, {EffectText(r.Effect)}."));
    }

    // ---- Ateş başı ----
    private IEnumerable<string> Past=>s.Player.Background.Choices.Count>0?s.Player.Background.Choices.Select(x=>x.Id):[s.Player.Background.Id];
    public string SitBlock=>Night is { Stage:not CampStage.Camp }?"Gece başladı":!Lit?"Önce ateş yak":Night!.Sat?"Bu gece oturdun":"";
    private string NextMemory=>Past.FirstOrDefault(x=>CampData.Current.Memories.ContainsKey(x) && !F.ContainsKey("camp:memory:"+x)) ??
        (s.Story.Remembered!=null && !F.ContainsKey("camp:memory:remembered")?"remembered":"");
    public string Memory=>NextMemory switch
    {
        // Oyuncu bu kişiyi zaten hatırlıyor. Neden unutulduğu burada söylenmez.
        "remembered"=>$"{s.Story.Remembered!.Name}. Bu gece onu düşünüyorsun. {char.ToUpper(s.Story.Remembered.Relation[0],System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))}{s.Story.Remembered.Relation[1..]}. Onu senden başka hatırlayan yok gibi.",
        "" when s.Player.Injuries.Scar is { } scar=>$"Elin kaşındaki ince ize gidiyor. Bu izi bırakan: {scar}. O dövüşü dün gibi hatırlıyorsun.",
        ""=>"Bu gece aklına yeni bir şey gelmedi. "+Place.Lit,
        var id=>CampData.Current.Memories[id]
    };
    public LawAct[] SitActs()=>SitBlock!=""?[]:
        [new("tell","Yüksek sesle anlat · 1 saat sürer, bu gece kâbus görmezsin"),new("keep","İçinde tut, ateşi izle")];
    public CampResult Sit(string act)
    {
        if(SitActs().All(x=>x.Id!=act))return new("Ateşin başından kalktın.");
        var n=Current;
        string id=NextMemory;
        if(id!="")F["camp:memory:"+id]=act;
        if(act=="tell")Pass(1);
        Store(n with { Sat=true,Calm=act=="tell" });
        return new(act=="tell"?"Hepsini yüksek sesle anlattın. Bitirdiğinde için rahatlamıştı.":"Anlatmadın. Bir süre ateşi izledin ve sustun.");
    }

    // ---- Kampı toplama ----
    public LawAct[] PackActs()=>Night is not { Ash:true } || OnWater?[new("go","Kampı topla ve haritaya dön")]:
        [new("clean",$"Ateşi ört, izlerini sil · {(Place.Cold?"sonraki yolcuya odun bırak · ":"")}1 saat"),new("go","Hemen topla · arkanda iz kalır")];
    public CampResult Pack(string act)
    {
        if(Night is { Stage:CampStage.Event })return new("Önce karşındakiyle ilgilenmelisin.");
        bool ash=Night?.Ash==true;
        End();
        if(act=="clean" && ash)
        {
            Pass(1);
            F.Remove("camp:trace");
            return new("Külü örttün, izlerini sildin. Burada kaldığın anlaşılmıyor.");
        }
        if(ash)F["camp:trace"]=$"{Now},{s.CurrentHex.Q},{s.CurrentHex.R}";
        return new("Kampı topladın.");
    }
}
