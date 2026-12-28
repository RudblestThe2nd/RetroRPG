using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

internal static class VillageLife
{
    internal const string Root="assets/final-production-v6/settlements/greenford/life/";

    // Tüm yolda aynı hız. Adım fazı yol boyunca katedilen mesafeden hesaplanır.
    internal static void Walk(Graphics g,UiImages images,Point[] way,int tick,string who,int height,double speed,int lane=0,Action<int,int,bool,double>? actor=null)
    {
        double Length(int i) => Math.Sqrt(Math.Pow(way[i+1].X-way[i].X,2)+Math.Pow(way[i+1].Y-way[i].Y,2));
        double length=0;
        for(int i=0;i<way.Length-1;i++) length+=Length(i);
        if(length==0) return;
        double distance=tick*speed%(2*length);
        bool returning=distance>length;
        double along=returning?2*length-distance:distance;
        int n=0;
        while(n<way.Length-2 && along>Length(n)) along-=Length(n++);
        var a=way[n];var b=way[n+1];
        double u=along/Math.Max(1,Length(n));
        int x=a.X+(int)Math.Round((b.X-a.X)*u), y=a.Y+(int)Math.Round((b.Y-a.Y)*u);
        if(lane!=0)
        {
            // Köşede yan şeridi kesintisiz tutmak için iki uçtaki normalleri harmanla.
            PointF Offset(int i)
            {
                var prev=way[Math.Max(0,i-1)];
                var next=way[Math.Min(way.Length-1,i+1)];
                int dx=next.X-prev.X,dy=next.Y-prev.Y;
                float k=lane/Math.Max(1f,MathF.Sqrt(dx*dx+dy*dy));
                return new(-dy*k,dx*k);
            }
            var left=Offset(n);var right=Offset(n+1);
            x+=(int)Math.Round(left.X+(right.X-left.X)*u);
            y+=(int)Math.Round(left.Y+(right.Y-left.Y)*u);
        }
        if(actor!=null)actor(x,y,(b.X<a.X)^returning,distance);
        else At(g,images,x,y,(b.X<a.X)^returning,who,height,distance);
    }

    internal static void At(Graphics g,UiImages images,int x,int y,bool left,string who,int height,double distance)
    {
        var state=g.Save();
        g.TranslateTransform(x,y);
        float scale=height/48f;
        g.ScaleTransform(left ? -scale:scale,scale);
        using var shadow=new SolidBrush(Color.FromArgb(95,28,12,19));
        g.FillEllipse(shadow,-14,-4,30,7);
        double cycle=distance/(scale*32);
        double phase=cycle-Math.Floor(cycle);
        if(distance==0 && who.EndsWith("-local",StringComparison.Ordinal) && images.Get(RegionalLife.Root+who+".png") is Image idle)
        {
            int w=(int)Math.Round(46.0*idle.Width/idle.Height);
            UiTheme.DrawImage(g,idle,new(-w/2,-46,w,46));
        }
        else if(who is "hen" or "dog") Animal(g,images,who,phase);
        else Person(g,images,who,cycle);
        g.Restore(state);
    }

    static void Person(Graphics g,UiImages images,string who,double cycle)
    {
        bool regional=who.EndsWith("-local",StringComparison.Ordinal);
        bool dress=who=="weaver" || who is "salt-local" or "roots-local" or "glacier-local" or "ash-local";
        // Kısa boylu ustaların geniş paltolarını ve uzun etekleri belden kesme.
        int seam=Seam(who,dress);
        double stride=regional ? Math.Clamp((46-seam)/19.0,.55,1) : 1;
        DrawPerson(g,images,who,cycle,regional,dress,seam,stride);
    }

    private static int Seam(string who,bool dress)=>who switch
        {
            "neighbor-bay-local" or "neighbor-glacier-local" => 39,
            "neighbor-frost-local" or "neighbor-roots-local" or "neighbor-citadel-local" or "neighbor-port-local" => 37,
            "neighbor-coral-local" or "neighbor-aqueduct-local" or "neighbor-lantern-local" or "neighbor-reeds-local" or "neighbor-birch-local" or "neighbor-ash-local" => 34,
            "neighbor-windmill-local" or "neighbor-weir-local" or "neighbor-slate-local" or "neighbor-salt-local" or "neighbor-amber-local" => 31,
            "lantern-local" or "frost-local" or "ash-local" or "roots-local" => 36,
            "gf-emine-local" or "gf-ciftci-local" or "gf-sifaci-local" or "citadel-local" or "aqueduct-local" or "weir-local" or "reeds-local" or "amber-local" or "salt-local" or "glacier-local" => 35,
            "birch-local" or "slate-local" or "bay-local" or "windmill-local" => 31,
            _=>dress?32:27
        };
    internal static double StepLength(string who,int height)=>
        Math.Clamp((46-Seam(who,false))/19.0,.55,1)*32*height/48.0;

    static void DrawPerson(Graphics g,UiImages images,string who,double cycle,bool regional,bool dress,int seam,double stride)
    {
        double phase=cycle/stride%1;
        int lift=(int)Math.Round(2*stride*Math.Pow(Math.Sin(phase*Math.Tau),2));
        int hipY=seam-46-lift;
        // Taban yere bastığında geriye doğru hareketi karakterin hızına eşittir.
        void Leg(double p,bool near)
        {
            double swing=Math.Clamp((p-.5)*2,0,1);
            double bend=Math.Sin(swing*Math.PI);
            int heel=(int)Math.Round(stride*(p<.5 ? 8-p*32 : -8*Math.Cos(swing*Math.PI)));
            int footY=-4-(int)Math.Round(5*bend*stride);
            int knee=(int)Math.Round(heel*.5+2+4*bend);
            int kneeY=(hipY+footY)/2;
            void Stroke(int c,int width,int x0,int y0,int x1,int y1)
            {
                using var pen=new Pen(Color.FromArgb(255,Color.FromArgb(c)),width);
                g.DrawLine(pen,x0,y0,x1,y1);
            }
            int cloth=regional ? (near?0x4a3641:0x30222e) : dress?0xb96c42:near?0x47405a:0x282039;
            if(regional)
            {
                int width=who is "lantern-local" or "frost-local" or "windmill-local" or "bay-local" or "neighbor-slate-local" or "neighbor-frost-local" or "neighbor-glacier-local" or "neighbor-windmill-local" or "neighbor-bay-local" or "neighbor-aqueduct-local"?6:4;
                int hip=near?-2:2;
                Stroke(0x1b1121,width+2,hip,hipY-2,knee,kneeY+1);
                Stroke(0x1b1121,width+2,knee,kneeY-1,heel,footY+2);
                Stroke(cloth,width,hip,hipY-2,knee,kneeY+1);
                Stroke(near?0x644333:0x382431,width,knee,kneeY,heel,footY+1);
                Box(g,0x1b1017,heel-3,footY,9,4);
                Box(g,near?0x905837:0x533321,heel-2,footY,7,2);
                return;
            }
            Stroke(0x1b1121,8,-2,hipY-3,knee,kneeY+2);
            Stroke(0x1b1121,7,knee,kneeY-2,heel,footY+2);
            Stroke(cloth,5,-2,hipY-3,knee,kneeY+1);
            Stroke(near?0x7d3920:0x45201f,4,knee,kneeY,heel,footY+1);
            Box(g,0x1b1017,heel-3,footY,10,5);
            Box(g,near?0xad5729:0x68351f,heel-2,footY,7,3);
            Box(g,0xe89b42,heel+3,footY+1,2,1);
        }
        Leg((phase+.5)%1,false);
        Leg(phase,true);
        if(regional)
        {
            if(images.Get(RegionalLife.Root+who+".png") is Image artisan)
            {
                int w=(int)Math.Round(46.0*artisan.Width/artisan.Height);
                g.DrawImage(artisan,new Rectangle(-w/2,-46-lift,w,seam),0,0,
                    artisan.Width,artisan.Height*seam/46,GraphicsUnit.Pixel);
            }
            return;
        }
        int frame=who=="porter" && phase<.5 ? 0 : 1;
        if(images.Get(Root+who+"-"+frame+".png") is Image src)
            g.DrawImage(src,new Rectangle(-src.Width/2,-46-lift,src.Width,seam),0,0,src.Width,seam,GraphicsUnit.Pixel);
    }

    static void Animal(Graphics g,UiImages images,string who,double phase)
    {
        bool dog=who=="dog";
        int h=dog?35:41;
        int bob=(int)Math.Round(2*Math.Sin(phase*Math.Tau*2));
        for(int i=0;i<2;i++)
        {
            double a=phase*Math.Tau+i*Math.PI;
            int y=-(int)(6*Math.Max(0,Math.Sin(a)));
            foreach(int x in dog?DogFeet:HenFeet)
            {
                int dx=x+(int)(8*Math.Cos(a));
                using var edge=new Pen(Color.FromArgb(43,19,20),dog?7:4);
                using var leg=new Pen(i==0?Color.Peru:Color.Orange,dog?4:2);
                foreach(var pen in new[]{edge,leg})
                {
                    g.DrawLine(pen,x,-17,dx,y-3);
                    g.DrawLine(pen,dx,y-3,dx+5,y-3);
                }
            }
        }
        if(images.Get(Root+who+"-0.png") is Image animal)
            g.DrawImage(animal,new Rectangle(-animal.Width/2,bob-48,animal.Width,h),0,0,animal.Width,h,GraphicsUnit.Pixel);
    }

    static readonly int[] DogFeet=[-24,13], HenFeet=[-1];

    internal static void Work(Graphics g,UiImages images,int x,int y,int t)
    {
        int f=t%30;
        if(x==397)
        {
            UiTheme.DrawImage(g,images.Get(Root+"smith.png"),new(x-29,y-44+(f<3?2:0),57,45));
            return;
        }
        var state=g.Save();
        g.TranslateTransform(x,y);
        if(x>500) g.ScaleTransform(-1,1);
        UiTheme.DrawImage(g,images.Get(Root+"mason.png"),new(-18,-50,33,50));
        Box(g,0x362020,19,-18,13,20);
        Box(g,0xa05d30,21,-18,6,19);
        Box(g,0xe29d4b,18,-20,15,4);
        var pivot=g.Save();
        g.TranslateTransform(10,-36);
        float angle=f<8 ? 43 : f<23 ? 43-(f-8)*6 : -47+(f-23)*15;
        g.RotateTransform(angle);
        Box(g,0x301b20,-3,-2,25,5);
        Box(g,0xb8773f,-3,-1,25,2);
        Box(g,0x212133,17,-6,8,12);
        Box(g,0xaab4af,17,-5,6,8);
        g.Restore(pivot);
        if(f<7) for(int i=-1;i<=1;i++) Box(g,0xffdb8a,24+i*(3+f),-22-3*f+f*f/3,2,2);
        g.Restore(state);
    }

    internal static void Market(Graphics g,UiImages images,LivingWorld world,bool night)
    {
        int stock=world.Stock("greenford","ration");
        int prosperity=world.Settlement("greenford").Prosperity;
        bool scarce=stock<=2 || prosperity<48 || night;
        UiTheme.DrawImageFit(g,images.Get(Root+(scarce?"poor.png":"stall.png")),new(617,543,105,92));
        if(!scarce && prosperity>=53)
            UiTheme.DrawImageFit(g,images.Get(Root+"stall.png",mirror:true),new(555,567,82,74));
    }

    internal static void Fire(Graphics g,UiImages images,int x,int y,int t)
    {
        Glow(g,x,y-14,51+(int)(6*Math.Sin(t*.53)));
        UiTheme.DrawImageFit(g,images.Get(Root+"pot.png"),new(x-35,y-65,70,65));
        y-=13;
        for(int i=0;i<8;i++)
        {
            int age=(t+i*7)%41;
            int dx=(int)(Math.Sin(age*.24+i)*6);
            Box(g,age<14?0xffbe38:0xff7c28,x+dx+age/5,y-12-age,2,3,242-age*5);
        }
        for(int i=-3;i<=3;i++)
        {
            int h=9+(int)(6*Math.Sin(t*.86+i));
            Box(g,0xfa6b1a,x+3*i,y-6-h,3,h);
            Box(g,0xffdb51,x+3*i,y-6-h/2,2,h/2);
        }
    }
}
