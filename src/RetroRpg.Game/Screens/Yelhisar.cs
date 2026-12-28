using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal abstract partial class SettlementScreen
{
    private readonly Bitmap _actor=new(100,104);
    protected readonly Dictionary<string,PixelButton> _actors=[];
    protected StreetVoices? _voices;
    private long _origin;
    private long? _held;
    protected void PrepareActors(IEnumerable<string> ids,bool yard=false)
    {
        _voices?.Dispose();
        _voices=null;
        _origin=Environment.TickCount64;
        _held=null;
        _actors.Clear();
        _openLocal=null;
        foreach(string id in ids)
        {
            var person=StreetTalk.People[id];
            _actors[id]=Target(Rectangle.Empty,person.Person.Name.Split(' ')[0],()=>
            {
                Host.ShowResidents(person.Person.Settlement,guest:person);
                if(Host.CurrentScreen is ResidentsScreen chat)chat.ReturnToYard=yard;
            });
        }
    }

    protected int Elapsed(int? preview)
    {
        if(preview is int tick)return tick*50;
        long now=Environment.TickCount64;
        if(_actors.Values.Any(b=>b.IsHovered) && (now-_origin<2000 || now-_origin>(_voices?.End??0)))
            _held??=now;
        if(_held is long pause)
        {
            _origin+=now-pause;
            _held=_actors.Values.Any(b=>b.IsHovered)?now:null;
        }
        return (int)(now-_origin);
    }

    protected void PaintActor(Graphics g,string id,int ax,int ay,int h,bool left,double distance,int elapsed,int jaw)
    {
        var b=_actors[id];
        var sprite=ResidentProfile.Sprite(id);
        var image=Images.Get(RegionalLife.Root+sprite+".png")!;
        int width=(int)Math.Round((double)h*image.Width/image.Height);
        b.Bounds=new(ax-width/2-5,ay-h-4,width+10,h+9);
        using(var ctx=Graphics.FromImage(_actor))
        {
            ctx.Clear(Color.Transparent);
            UiTheme.Prepare(ctx);
            if(distance>0)VillageLife.At(ctx,Images,50,96,left,sprite,h,distance);
            else YelFace.Draw(ctx,Images,id,left,new(50-width/2,96-h,width,h),jaw,elapsed,false);
        }
        int px=ax-50,py=ay-96;
        if(b.IsHovered || b.Selected)
        {
            using var white=new SolidBrush(Color.White);
            for(int j=96-h-4;j<99;j++)
            for(int i=6;i<94;i++)
            {
                if(_actor.GetPixel(i,j).A<150)continue;
                if(_actor.GetPixel(i-1,j).A<150 || _actor.GetPixel(i+1,j).A<150 ||
                   _actor.GetPixel(i,j-1).A<150 || _actor.GetPixel(i,j+1).A<150)
                    g.FillRectangle(white,px+i-2,py+j-2,5,5);
            }
            DrawLabel(g,b.Text,new(Math.Clamp(ax,70,730),ay-h-31),130,true);
        }
        if(distance==0)
        {
            using var shadow=new SolidBrush(Color.FromArgb(95,40,19,17));
            g.FillEllipse(shadow,ax-width/2,ay-4,width,8);
        }
        g.DrawImageUnscaled(_actor,px,py);
    }
    internal Point ActorPoint(string id)
    {
        var r=_actors[id].Bounds;
        return new(r.Left+r.Width/2,r.Top+r.Height/2);
    }
}

internal sealed partial class RegionalScreen
{
    private readonly Dictionary<string,Point> _departure=[];
    private string Master=>_plan.Key+"-yerli";
    private string Helper=>_plan.Key+"-yoldas";
    private bool PairActive=>HasCourtyard && !Night && !Evacuated;
    internal Point PersonPoint(bool master)=>ActorPoint(master?Master:Helper);
    internal IEnumerable<(int Start,YelSpeech Voice)> Cues()=>_voices!.Cues;

    private bool PairVisible=>PairActive && !Approaching && (_courtyard?_panel=="yard":!InMenu);
    protected override bool TalkVisible=>PairVisible && _voices!=null;
    protected override int TalkTop=>_courtyard?90:22;

    private void PreparePair()
    {
        _departure.Clear();
        if(!PairActive){PrepareActors([]);return;}
        var key=_plan.Key;
        bool outside=RegionalDay.Outside(key,RegionalDay.Shift(key,Session)) &&
            !(key=="weir" && Session.Story.HasFlag("bell:drained"));
        bool clear=!RegionalDay.Stormy(key,Session);
        PrepareActors(_courtyard || (outside && clear)?[Master,Helper]:outside?[Master]:clear?[Helper]:[],_courtyard);
        if(_actors.Count==2)_voices=new(Host,Session,StreetTalk.Choose(Host,Session,key,Master,Helper));
        OfferDispute();
        OfferLocal(_courtyard?OpenCourtyard:ShowVillage,_courtyard);
    }

    // İki karakter kendi yollarının orta durağında buluşur.
    private void DrawPair(Graphics g,bool yard)
    {
        if(!PairVisible)return;
        int elapsed=Elapsed(PreviewTick);
        if(_voices!=null)_voices.Preview=PreviewTick.HasValue;
        var key=_plan.Key;
        if(!yard && (_voices==null || elapsed>=_voices.End+1600))
        {
            int age=elapsed-(_voices==null?0:_voices.End+1600);
            RegionalDay.Street(g,Images,_plan,Session,age/50,(id,x,y,left,d)=>
            {
                if(!_actors.ContainsKey(id))return;
                if(_voices!=null && age<850 && _departure.TryGetValue(id,out var prev))
                {
                    x=prev.X+(x-prev.X)*age/850;
                    y=prev.Y+(y-prev.Y)*age/850;
                }
                PaintActor(g,id,x,y,RegionalLife.Height(key),left,d,elapsed,0);
            });
            return;
        }
        if(_voices==null)return;
        var (voice,jaw)=_voices.At(elapsed);
        var life=RegionalDay.Towns[key];
        bool storm=RegionalDay.Stormy(key,Session);
        var route=_plan.Walk;
        int index=life.Stop;
        // Kökiskele'de yol, köprü ucundan aynı hat boyunca geri dönüyor.
        if(key=="roots")
        {
            var start=route[0];var end=route[1];
            route=[start,new((start.X+end.X)/2,(start.Y+end.Y)/2),end];
            index=1;
        }
        Point center=yard?new(Hearth.X,606):route[index];
        int h=yard?Math.Min(84,RegionalLife.Height(key)*3/2):RegionalLife.Height(key);
        if(key=="windmill")h=yard?84:60;
        double approach=Math.Clamp(1-elapsed/2000d,0,1);
        double phase=Math.Max(0,elapsed-_voices.End)*life.Speed/3200;
        double movement=approach+Math.Pow(Math.Sin(phase),2);
        int gap=yard?46:key=="roots"?26:34;
        bool goingIn=approach>0 || Math.Sin(phase*2)<0;
        Point PlaceOnPath(int side)
        {
            if(yard)return new(center.X+side*(gap+(int)(132*movement)),center.Y);
            double remain=gap+(storm?29:76)*movement;
            var p=center;
            for(int i=index+side;i>=0 && i<route.Length;i+=side)
            {
                var q=route[i];
                int x=q.X-p.X,y=q.Y-p.Y;
                double length=Math.Sqrt(x*x+y*y);
                if(length>remain)return new(p.X+(int)(x*remain/length),p.Y+(int)(y*remain/length));
                remain-=length;
                p=q;
            }
            return p;
        }
        var a=PlaceOnPath(-1);
        var b=PlaceOnPath(1);
        _departure[Master]=a;
        _departure[Helper]=b;
        if(!yard && key=="windmill")
        {
            UiTheme.DrawImageFit(g,Images.Get(RegionalLife.Root+"prop-wm-winter-horses.png",mirror:true),new(480,475,80,69));
            UiTheme.DrawImageFit(g,Art("bench"),new(345,355,55,50));
        }
        void Paint(string id,Point pos,Point other)
        {
            bool walking=movement>.003;
            bool left=(pos.X>other.X) ^ (walking && !goingIn);
            PaintActor(g,id,pos.X,pos.Y,h,left,walking?movement*(yard?132:76):0,
                elapsed+(id==Master?0:810),voice?.Speaker==id?jaw:0);
        }
        if(a.Y<=b.Y){Paint(Master,a,b);Paint(Helper,b,a);}
        else {Paint(Helper,b,a);Paint(Master,a,b);}
        if(voice==null)return;
        StreetVoices.Bubble(g,Images,voice,jaw,elapsed,TalkTop);
        var pos=voice.Speaker==Master?a:b;
        if(!_actors.Values.Any(x=>x.IsHovered))
            g.FillPolygon(Brushes.Gold,new Point[]{new(pos.X-6,pos.Y-h-15),new(pos.X+6,pos.Y-h-15),new(pos.X,pos.Y-h-8)});
    }
}
