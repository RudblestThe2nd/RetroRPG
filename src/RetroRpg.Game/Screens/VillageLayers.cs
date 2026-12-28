using System.Drawing.Drawing2D;
using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

// Ölçekten bağımsız yerleşim çizimleri. Evlerin siluetleri mevcut bina konturlarından gelir.
internal static class VillageLayers
{
    internal static readonly Point[] Lots = [new(210,199),new(491,195),new(683,326),
        new(119,415),new(344,551),new(611,590)];
    private static readonly string[] Homes = ["07-01","healer","08-18","healer","07-01","healer"];
    static void Line(Graphics g,int c,int width,int x,int y,int u,int v)
    {
        using var p = new Pen(Color.FromArgb(255,Color.FromArgb(c)),width);
        g.DrawLine(p,x,y,u,v);
    }

    internal static void House(Graphics g,UiImages images,int i,int x,int y,int w)
    {
        var door=Doors.First(d=>d.Id==Homes[i]);
        var b=door.Bounds;
        var state=g.Save();
        g.TranslateTransform(x,y);
        float scale=(float)w/b.Width;
        g.ScaleTransform(i is 1 or 4 or 5 ? -scale : scale,scale);
        g.TranslateTransform(-door.Center.X,-b.Bottom);
        using var mask=new GraphicsPath();
        mask.AddPolygon(door.Outline);
        g.SetClip(mask,CombineMode.Intersect);
        UiTheme.DrawImage(g,images.Get(FileName),new(0,0,800,700));
        g.Restore(state);
    }

    static void Beam(Graphics g,int x,int y,int u,int v)
    {
        Line(g,0x271923,9,x,y,u,v);
        Line(g,0x8e4928,6,x,y,u,v);
        Line(g,0xf6b958,2,x-1,y-2,u-1,v-2);
        Box(g,0x39211c,u-2,v-2,4,4);
    }

    internal static void DrawTown(Graphics g,UiImages images,VillageLayer layer,int t)
    {
        if (layer==VillageLayer.Unchanged) return;
        if (layer==VillageLayer.Bakery)
        {
            House(g,images,0,54,584,93);
            House(g,images,4,128,636,106);
            Chimney(g,132,546,t+37);
            return;
        }
        if (layer is VillageLayer.Arrivals or VillageLayer.Departures or VillageLayer.Waiting)
        {
            Point[] places=[new(425,328),new(488,398),new(533,394),new(490,436),new(529,454),new(465,486),
                new(375,345),new(334,373),new(310,412),new(263,428),new(306,455)];
            for(int i=0;i<(layer==VillageLayer.Departures?6:11);i++)
            {
                var p=places[i];
                var wagon=images.Get(Root+(i%3==1?"wagon2.png":"wagon.png"),mirror:p.X<400);
                int h=wagon==null?40:46*wagon.Height/wagon.Width;
                using var shadow=new SolidBrush(Color.FromArgb(110,31,16,12));
                g.FillEllipse(shadow,p.X-20,p.Y-14,42,13);
                UiTheme.DrawImage(g,wagon,new(p.X-23,p.Y-h,46,h));
            }
            return;
        }
        var state=g.Save();
        g.SetClip(new Rectangle(0,0,175,129),CombineMode.Intersect);
        for(int i=0;i<6;i++)
        {
            var s=g.Save();
            int x=22+i%3*42+(i<3?20:0),y=38+i/3*27-i%3*3;
            g.TranslateTransform(x,y);
            g.ScaleTransform(.18f,.18f);
            Lot(g,images,layer,i);
            g.Restore(s);
        }
        g.Restore(state);
        if(layer is VillageLayer.Houses or VillageLayer.Gardens) Smoke(g,106,38,t);
    }

    static void Lot(Graphics g,UiImages images,VillageLayer stage,int i)
    {
        using var shade=new SolidBrush(Color.FromArgb(110,19,12,24));
        g.FillEllipse(shade,-80,-54,183,66);
        var (sprite,rect)=Plot(images,stage,i);
        UiTheme.DrawImage(g,sprite,rect);
    }

    private const string Root="assets/final-production-v6/settlements/greenford/";

    private static (Bitmap? sprite,Rectangle bounds) Plot(UiImages images,VillageLayer stage,int i)
    {
        string art=stage switch
        {
            VillageLayer.Camp=>"tent",
            VillageLayer.Foundations=>"base",
            VillageLayer.Frames=>"frame",
            VillageLayer.Houses or VillageLayer.Gardens=>"life/home"+i,
            _=>throw new ArgumentOutOfRangeException(nameof(stage))
        };
        bool second=stage<VillageLayer.Houses && (i is 1 or 3 or 4);
        var sprite=images.Get(Root+art+(second?"2":"")+".png",mirror:i is 0 or 3 or 5) as Bitmap;
        int w=stage==VillageLayer.Camp ? (i%2==0?158:144) : 180;
        int h=sprite==null ? 132 : w*sprite.Height/sprite.Width;
        if(h>172) { w=w*172/h; h=172; }
        return (sprite,new(-w/2,-h,w,h));
    }

    // İmleç, aynı ölçek ve yönle çizilen silueti izler.
    internal static Point[] PlotOutline(UiImages images,VillageLayer stage,int i)
    {
        var (sprite,rect)=Plot(images,stage,i);
        if(sprite==null) return [];
        List<Point> left=[], right=[];
        var origin=Lots[i];
        for(int y=0;y<sprite.Height;y++)
        {
            int l=0,r=sprite.Width-1;
            while(l<=r && sprite.GetPixel(l,y).A==0) l++;
            if(l>r) continue;
            while(r>l && sprite.GetPixel(r,y).A==0) r--;
            int dy=origin.Y+rect.Y+y*rect.Height/sprite.Height;
            left.Add(new(origin.X+rect.X+l*rect.Width/sprite.Width,dy));
            right.Add(new(origin.X+rect.X+(r+1)*rect.Width/sprite.Width,dy));
        }
        right.Reverse();
        return [..left,..right];
    }

    static void Fence(Graphics g,int x,int y,int dx,int dy,int n)
    {
        for(int k=0;k<n;k++,x+=dx,y+=dy)
        {
            if(k>0) for(int h=8;h<=21;h+=13) Beam(g,x-dx,y-dy-h,x,y-h);
            Beam(g,x,y,x,y-28);
        }
    }

    static void Bush(Graphics g,Random r,int x,int y,int radius,bool flowers)
    {
        int[] colors = flowers ? [0x15251d,0x35461b,0x739224,0xb6b537] : [0x0b231f,0x163a28,0x2d5526,0x66802a];
        for(int i=0;i<radius*5;i++)
        {
            double a=r.NextDouble()*Math.Tau, d=radius*Math.Sqrt(r.NextDouble());
            int u=(int)(d*Math.Cos(a)),v=(int)(d*Math.Sin(a));
            int c=Math.Clamp((int)(1.6-(u+v)*1.5/radius+r.NextDouble()),0,3);
            Box(g,colors[0],x+u,y+v*2/3,6,6);
            Box(g,colors[c],x+u,y+v*2/3,5,4);
            if(flowers && r.Next(12)==0)
                Box(g,r.Next(2)==0?0xffb327:0xd43a47,x+u,y+v*2/3,5,5);
        }
    }

    // Yer ve bina katmanlarını yalnızca aşama değiştiğinde oluştur.
    internal static Bitmap Field(UiImages images,VillageLayer stage)
    {
        var bitmap=new Bitmap(800,700);
        using var g=Graphics.FromImage(bitmap);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        var r=new Random(1460);
        using(var ground=new Bitmap(400,350))
        {
            int[] grass=[0x343b1a,0x41491c,0x505721,0x666421,0x786f28,0x928137];
            int[] path=[0x825026,0x985e2b,0xb57836,0xc58a41,0xd39849,0xe4b35a];
            for(int y=0;y<350;y++)
            for(int x=0;x<400;x++)
            {
                double d=Math.Min(Math.Abs(x-174-65*Math.Sin(y*.023)),Math.Abs(y-189+.35*(x-200)));
                double noise=Math.Sin(x*.07+y*.035)+Math.Cos(y*.12-x*.033)+Math.Sin(x*.21)*Math.Cos(y*.33);
                bool road=d<19+noise*2+r.Next(5);
                int tone=(int)(r.NextDouble()*3+noise*.64+(road?2:1)-(road?d*.045:0));
                ground.SetPixel(x,y,Color.FromArgb(unchecked((int)0xff000000)|(road?path:grass)[Math.Clamp(tone,0,5)]));
            }
            g.DrawImage(ground,new Rectangle(0,0,800,700));
        }
        for(int i=0;i<2300;i++)
        {
            int x=r.Next(800),y=r.Next(700);
            if(Math.Abs(x-348-130*Math.Sin(y*.0115))<50 || Math.Abs(y-378+.35*(x-400))<50)
            {
                Box(g,0x68351d,x,y,9,5,80); Box(g,0xfed896,x,y,7,2,130);
                continue;
            }
            Box(g,0x263615,x,y,8,3);
            Box(g,0x999330,x+2,y-3,2,5);
            Box(g,0x6a821c,x+5,y-5,2,6);
        }
        for(int i=0;i<24;i++) Bush(g,r,i*38-18,r.Next(22),r.Next(36,67),false);
        for(int i=0;i<18;i++) Bush(g,r,i%2==0?0:784,r.Next(20,660),r.Next(18,47),false);
        Fence(g,16,165,27,-14,7);
        Fence(g,596,45,29,14,8);
        Fence(g,6,498,31,15,7);
        Fence(g,675,512,26,-13,6);
        for(int i=0;i<6;i++)
        {
            var p=Lots[i];
            var state=g.Save();
            g.TranslateTransform(p.X,p.Y);
            if(stage==VillageLayer.Gardens)
            {
                int side=i is 1 or 2 or 5 ? 1 : -1;
                Fence(g,side*82,10,-side*21,10,3);
                for(int k=0;k<5;k++) Bush(g,r,side*(16+k*14),29-k*6,14,true);
                for(int k=0;k<32;k++)
                {
                    int d=r.Next(61);
                    int x=side*(15+d), y=27-d/2+r.Next(-7,8);
                    Box(g,0x224228,x,y,5,7);
                    Box(g,k%2==0?0xffcd38:0xff6457,x,y-1,4,4);
                }
            }
            if(stage!=VillageLayer.Unchanged) Lot(g,images,stage,i);
            else for(int k=0;k<8;k++) Bush(g,r,r.Next(-60,60),r.Next(-65,8),12,true);
            g.Restore(state);
        }
        for(int i=0;i<25;i++) Bush(g,r,r.Next(2)==0?r.Next(206):r.Next(536,800),r.Next(675,724),r.Next(22,51),i%4==0);
        return bitmap;
    }

    private static readonly Point[] PathA=[new(69,496),new(245,436),new(368,390),new(517,345),new(579,316)];
    private static readonly Point[] PathB=[new(363,687),new(245,591),new(217,509),new(235,436),new(310,370),new(429,294)];
    static readonly Point[] Play=[new(165,260),new(330,313),new(477,291),new(561,250)];
    static readonly Point[] Yard=[new(116,590),new(160,562),new(213,592),new(249,609)];
    static void Chimney(Graphics g,int x,int y,int t)
    {
        Box(g,0x23151b,x-8,y,17,28);
        for(int i=0;i<5;i++)
        {
            Box(g,0x783c30,x-6,y+5*i+2,13,4);
            Box(g,0xc57844,x-6,y+5*i+2,4+i%2*4,3);
        }
        Box(g,0x23151b,x-10,y-2,21,7);
        Box(g,0xe89e61,x-9,y-1,18,2);
        Smoke(g,x,y,t);
    }

    internal static void Animate(Graphics g,UiImages images,VillageLayer stage,int tick,bool night)
    {
        if(stage==VillageLayer.Gardens)
        {
            Beam(g,422,578,422,517);
            Beam(g,516,538,516,483);
            for(int i=0;i<94;i++)
            {
                int y=520-i*34/94+i*(94-i)/200;
                Box(g,0x311a21,422+i,y,2,2);
                if(i%22>15) continue;
                int wave=(int)(3*Math.Sin(.18*tick+i*.12));
                Box(g,i/22%2==0?0xf9e6bb:0xb54331,422+i,y+2,2,22+wave);
            }
        }
        if(stage==VillageLayer.Camp)
        {
            VillageLife.Fire(g,images,322,268,tick);
            VillageLife.Fire(g,images,468,641,tick+19);
        }
        if(stage is VillageLayer.Houses or VillageLayer.Gardens)
        {
            Smoke(g,638,176,tick);
            Smoke(g,309,393,tick+24);
        }
        if(!night)
        {
            VillageLife.Walk(g,images,PathA,tick,"porter",42,1.9);
            if(stage!=VillageLayer.Unchanged) VillageLife.Walk(g,images,PathB,tick+72,"weaver",43,1.55);
            if(stage is VillageLayer.Foundations or VillageLayer.Frames)
            {
                VillageLife.Work(g,images,165,221,tick);
                VillageLife.Work(g,images,673,614,tick+14);
                VillageLife.Work(g,images,397,570,tick+6);
            }
            if(stage is VillageLayer.Houses or VillageLayer.Gardens)
            {
                VillageLife.Walk(g,images,Play,tick,"child",31,2.85);
                VillageLife.Walk(g,images,Play,tick+105,"child",28,2.55);
                VillageLife.Walk(g,images,Play,tick+172,"dog",22,2.3);
                VillageLife.Walk(g,images,Yard,tick,"hen",16,.65);
                VillageLife.Walk(g,images,Yard,tick+83,"hen",14,.5);
            }
            Birds(g,tick);
        }
        else
        {
            Box(g,0x071542,0,0,800,700,151);
            if(stage is VillageLayer.Houses or VillageLayer.Gardens)
                foreach(var p in Lots) Glow(g,p.X,p.Y-46,45+(int)(4*Math.Sin(tick*.14)));
        }
    }
}
