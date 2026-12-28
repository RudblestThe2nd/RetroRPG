using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

// Yollar, köyün 1024 × 896 doğal koordinatlarında çeşmenin kuzeyinden birleşir.
internal sealed class GreenfordStreet
{
    private static readonly ResidentData[] People=ResidentData.All
        .Where(p=>p.Person.Settlement=="greenford" && p.Person.NpcId!="hanci").ToArray();
    private static readonly Point Junction=new(500,475);
    private record Stop(bool Outside,params Point[] Road);
    private static readonly Dictionary<string,Stop> Stops=new()
    {
        ["inn"]=new(false,new Point(417,342),new(486,409),new(550,451),Junction),
        ["bakery"]=new(false,new Point(304,732),new(381,682),new(423,595),new(395,534),Junction),
        ["oven"]=new(true,new Point(346,719),new(381,682),new(423,595),new(395,534),Junction),
        ["07-02"]=new(false,new Point(778,731),new(690,647),new(601,594),new(587,522),Junction),
        ["healer"]=new(false,new Point(342,489),new(380,514),Junction),
        ["market"]=new(true,new Point(751,750),new(690,647),new(601,594),new(587,522),Junction),
        ["produce"]=new(true,new Point(704,720),new(655,635),new(601,594),new(587,522),Junction),
        ["ciftci"]=new(true,new Point(392,500),Junction),
        ["sifaci"]=new(true,new Point(411,566),new(390,522),Junction),
        ["yolcu"]=new(true,new Point(651,524),new(585,490),Junction),
        ["emine"]=new(true,new Point(427,601),new(395,534),Junction)
    };
    private static readonly Point[] Watch=[new(362,696),new(413,610),new(392,537),Junction,new(575,493),new(646,514),new(719,450)];
    private static readonly Point[] Queue=[new(391,532),new(425,601),new(386,684),new(297,742)];
    private readonly Dictionary<string,Stop> _where=[];
    private readonly List<Passage> _moves=[];
    private int _hour=-1;
    private long _start;

    private record Passage(string Id,int Height,Stop Destination,Point[] Route)
    {
        public void Draw(Graphics g,UiImages images,long age,Action<string,int,int,int,bool,double>? actor)
        {
            if(Id=="tuccar" && Destination==Stops["inn"]) age=Math.Max(0,age-12);
            double remaining=age*3.1;
            var end=Destination.Road[0];
            for(int i=1;i<Route.Length;i++)
            {
                var a=Route[i-1];var b=Route[i];
                int dx=b.X-a.X,dy=b.Y-a.Y;
                double length=Math.Sqrt(dx*dx+dy*dy);
                if(remaining<length)
                {
                    int x=a.X+(int)(dx*remaining/length),y=a.Y+(int)(dy*remaining/length);
                    if(actor!=null)actor(Id,x,y,Height,dx<0,age*3.1);
                    else VillageLife.At(g,images,x,y,dx<0,"gf-"+Id+"-local",Height,age*3.1);
                    return;
                }
                remaining-=length;
            }
            if(!Destination.Outside)return;
            bool left=end.X>500 || Destination==Stops["oven"];
            if(actor!=null)actor(Id,end.X,end.Y,Height,left,0);
            else VillageLife.At(g,images,end.X,end.Y,left,"gf-"+Id+"-local",Height,0);
        }
    }

    private static Point[] Route(Stop from,Stop to)
    {
        if(from==to)return [];
        int a=from.Road.Length-1,b=to.Road.Length-1;
        while(a>0 && b>0 && from.Road[a-1]==to.Road[b-1]) {a--;b--;}
        return [..from.Road.Take(a+1),..to.Road.Take(b).Reverse()];
    }

    internal Action<string,int,int,int,bool,double>? Actor;
    internal IEnumerable<string> Outside=>_moves.Where(m=>m.Destination.Outside).Select(m=>m.Id);

    public void Sync(GameSession s,long tick)
    {
        if(_hour==s.TotalHours)return;
        _moves.Clear();
        _start=tick;
        foreach(var p in People)
        {
            string id=p.Person.NpcId;
            string place=p.Now(s).Place;
            if(place=="square")place=id=="emine" && FlourCartQuest.BakeryClosed(s)?"oven":id;
            if(place=="market" && id=="ciftci")place="produce";
            if(place=="bakery" && s.Hour is >=6 and <18 && !GreenfordDay.Raining(s))place="oven";
            var target=Stops[place];
            var before=_where.GetValueOrDefault(id,target);
            int h=id switch {"ciftci"=>41,"tuccar"=>46,"yolcu"=>60,_=>54};
            _moves.Add(new(id,h,target,s.TotalHours==_hour+1 ? Route(before,target):[]));
            _where[id]=target;
        }
        _hour=s.TotalHours;
    }

    public void Draw(Graphics g,UiImages images,long frame,GameSession s)
    {
        Sync(s,frame);
        int tick=(int)(frame%10000000);
        foreach(var move in _moves)move.Draw(g,images,Math.Max(0,frame-_start),Actor);
        if(GreenfordDay.Selling(s) && !GreenfordDay.Raining(s))
        {
            for(int i=0;i<3;i++)
            {
                Box(g,0x522111,307+i*10,700-i*4,11,7);
                Box(g,0xf4af44,307+i*10,699-i*4,9,5);
                Box(g,0xffdb94,309+i*10,699-i*4,2,4);
            }
            if(s.Hour is >=10 and <15)
            {
                VillageLife.Walk(g,images,Queue,tick,"child",38,1.43);
                VillageLife.At(g,images,391,727,true,"porter",48,0);
            }
        }
        if(s.Hour is >=18 or <6)
            VillageLife.Walk(g,images,Watch,tick,"gf-watch-local",60,1.58);
    }
}
