using RetroRpg.Core.Game;
using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

// Durakların sırası SettlementDrawings içindeki yürünebilir yolun sırasıdır.
internal static partial class RegionalDay
{
    internal record Life(int Stop, double Speed, string Morning, string Afternoon, string Evening);
    internal static readonly Dictionary<string,Life> Towns=new()
    {
        ["windmill"]=new(3,1.65,"Ocakta nal dövülüyor","Atların tırnak bakımı","Seyisler nöbette"),
        ["citadel"]=new(2,1.9,"Kumaşlar ölçülüyor","Kaputlar dikiliyor","Muhafız değişimi"),
        ["birch"]=new(2,1.28,"Huş dalı toplanıyor","Kaşık pazarı","Han önü oymacılığı"),
        ["amber"]=new(3,1.34,"Bakır dövülüyor","Havuz başında satış","Kalay vakti"),
        ["roots"]=new(1,1.25,"Kök lifleri taranıyor","Halat pazarı","Düğüm dersi"),
        ["reeds"]=new(2,1.54,"Balık mezadı","Ağlar sayılıyor","Han sohbeti"),
        ["port"]=new(2,1.93,"Kayık izinleri","Kılavuzların defteri","Tavla vakti"),
        ["salt"]=new(1,1.13,"Yola ilk tuz payı","Yük sayımı","Kervan saati"),
        ["slate"]=new(1,1.82,"Vagon nöbeti","Mektup saati","Klan sofrası"),
        ["ash"]=new(2,1.55,"Ebe evleri dolaşıyor","Cam boncuk seçimi","Kundaklar yıkanıyor"),
        ["glacier"]=new(2,1.36,"Kar süpürülüyor","Fırına odun taşınıyor","Ad talimi"),
        ["frost"]=new(2,1.19,"Yol taşları dikiliyor","Yolcu defteri","Sığınak sofrası"),
        ["lantern"]=new(2,1.72,"Oyuncak tamiri","Zemberekli kuşlar","Dişli ayarı"),
        ["weir"]=new(2,1.45,"Sepetler çekiliyor","Saz örülüyor","Kulübede çorba"),
        ["coral"]=new(2,1.69,"Dalış düğümleri","Yük kaydı","İpler sayılıyor"),
        ["bay"]=new(3,1.24,"Levhalar hazırlanıyor","Taş seçimi","Fener nöbeti"),
        ["aqueduct"]=new(2,1.23,"Su yolu dinleniyor","Başlık denetimi","Defter karşılaştırma")
    };

    private static readonly Dictionary<string,ResidentData> Masters=ResidentData.All
        .Where(p=>p.Person.NpcId.EndsWith("-yerli")).ToDictionary(p=>p.Person.Settlement);
    internal static Routine Shift(string key,GameSession s)=>Masters[key].Now(s);
    internal static string Weather(string key,GameSession s)
    {
        var sky=s.Weather.Town(key);
        return sky==Sky.Clear?"":sky.Name;
    }
    // Yağış, fırtına ve kül sokaktaki işi kısaltır. Sis, sıcak ve çamur kısaltmaz.
    internal static bool Stormy(string key,GameSession s)=>s.Weather.Town(key) is var sky && (sky.Severe || sky.Wet || sky.Cold || sky==Sky.Ash);

    internal static string Activity(string key,GameSession s)
    {
        if(RegionalLife.Evacuated(key,s))return "Tahliye";
        if(key=="weir" && s.Story.HasFlag("bell:drained"))return "Kuru bent";
        var life=Towns[key];
        return Shift(key,s).From switch
        {
            0=>s.Living.Settlement(key).Security>=50?"Gece nöbeti":"Sessiz gece", <12=>life.Morning, <17=>life.Afternoon, _=>life.Evening
        };
    }

    internal static bool Outside(string key,Routine shift)=>
        shift.Place is "square" or "market" or "pier" || (key,shift.Place) is
        ("lantern","05-14") or ("roots","06-04") or ("birch","08-04") ||
        shift.From>=17 && key is "birch" or "windmill" or "salt" or "amber";

    internal static string Neighbour(string key)=>"neighbor-"+key+"-local";

    internal static void Street(Graphics g,UiImages images,SettlementPlan map,GameSession s,int t,Action<string,int,int,bool,double>? actor=null)
    {
        string key=map.Key;
        if(RegionalLife.Evacuated(key,s))return;
        var path=map.Walk;
        var life=Towns[key];
        var shift=Shift(key,s);
        var town=s.Living.Settlement(key);
        bool storm=Stormy(key,s);
        bool dry=key=="weir" && s.Story.HasFlag("bell:drained");
        bool publicWork=Outside(key,shift) && !dry;
        void Local(int x,int y,bool left,double d)
        {
            if(actor!=null)actor(key+"-yerli",x,y,left,d);
            else VillageLife.At(g,images,x,y,left,key+"-local",RegionalLife.Height(key),d);
        }
        if(shift.From==0 || s.Hour>=18)
        {
            if(town.Security>=50)
                VillageLife.Walk(g,images,path,t+45,"gf-watch-local",46,1.24);
            if(shift.From==0)return;
        }
        if(publicWork)
        {
            // Kötü havada iş yerinin çevresinden ayrılma.
            int index=life.Stop;
            Point post=path[index];
            if(key=="windmill" && shift.Place=="market")
                UiTheme.DrawImageFit(g,images.Get(RegionalLife.Root+"prop-wm-winter-horses.png",mirror:true),new(post.X-84,post.Y-57,71,60));
            if(key!="roots" && !storm)
                UiTheme.DrawImageFit(g,images.Get(RegionalLife.Root+key+"-bench.png"),new(post.X+9,post.Y-30,39,35));
            int reach=storm?1:Math.Min(index,path.Length-1-index);
            int steps=(int)(Distance(path,index-reach,index+reach)/life.Speed);
            const int rest=69;
            int phase=t%(steps*2+rest*2);
            int first=(int)(Distance(path,index-reach,index)/life.Speed);
            bool back=phase>=steps+rest;
            int leg=phase%(steps+rest);
            int before=back?steps-first:first;
            bool working=leg>=before && leg<before+rest;
            int travel=leg<before?leg:leg-rest;
            if(working)
            {
                Local(post.X,post.Y,false,0);

                Gesture(g,key,post.X+22,post.Y-23,t,shift.From);
            }
            else
            {
                double d=(back?steps-travel:travel)*life.Speed;
                int a=index-reach;
                while(a<index+reach-1 && d>Distance(path,a,a+1)){d-=Distance(path,a,a+1);a++;}
                var p=path[a];var q=path[a+1];
                double u=Math.Clamp(d/Math.Max(1,Distance(path,a,a+1)),0,1);
                Local(p.X+(int)((q.X-p.X)*u),p.Y+(int)((q.Y-p.Y)*u),(q.X<p.X)^back,travel*life.Speed);
            }
        }
        if(storm || s.Hour is <6 or >=18)return;
        // Usta çalışırken yardımcısı yolun öbür tarafından geçer.
        VillageLife.Walk(g,images,path,t+74,Neighbour(key),RegionalLife.Height(key),life.Speed*1.17,publicWork?13:0,
            actor==null?null:(x,y,left,d)=>actor(key+"-yoldas",x,y,left,d));
        if(town.Population<30)return;
        string companion=key switch
        {
            "lantern" or "ash" or "birch"=>"child",
            "frost" or "windmill" or "citadel" or "bay"=>"dog",
            "weir" or "reeds"=>"hen",
            _=>""
        };
        if(companion!="")
            VillageLife.Walk(g,images,path,t+104,companion,companion=="child"?31:22,life.Speed*1.22);
    }

    static double Distance(Point[] path,int start,int end)
    {
        double sum=0;
        for(int i=start;i<end;i++)
        {
            int dx=path[i+1].X-path[i].X,dy=path[i+1].Y-path[i].Y;
            sum+=Math.Sqrt(dx*dx+dy*dy);
        }
        return sum;
    }
}

