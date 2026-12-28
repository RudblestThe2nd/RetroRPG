using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

internal static class RegionalArt
{
    internal static void Draw(Graphics g,UiImages images,SettlementPlan map,GameSession session,bool night,long frame,bool named=true,bool pair=false)
    {
        int t=(int)(frame%10000000);
        var c=map.Crop;
        var state=g.Save();
        g.ScaleTransform(800f/c.Width,700f/c.Height);
        g.TranslateTransform(-c.X,-c.Y);
        UiTheme.DrawImage(g,SeasonArt.Scene(images,map.Asset,session.Weather.Now,WorldWeather.ClimateOf(session.CurrentHex)),new(0,0,512,448));
        switch(map.Key)
        {
            case "weir":
                if (!session.Story.HasFlag("bell:drained")) Ripple(g,218,206,36,7,t);
                Wheel(g,t,RegionalLife.WheelStopped(session));
                break;
            case "roots": RootsArt.Draw(g,images,map,session,t); if(map!=SettlementDrawings.RootsCamp) Ripple(g,237,381,67,36,t); break;
            case "citadel" when named && session.World.FamiliesAtRedburg: RootsArt.Exiles(g,images); break;
            case "citadel" when named && session.World.MissingNotices: RootsArt.Notices(g); break;
            case "reeds": Ripple(g,418,380,36,16,t); Ripple(g,125,373,38,12,t+8); break;
            case "amber": Ripple(g,260,232,44,12,t); break;
            case "aqueduct": Ripple(g,254,380,18,8,t); break;
            case "coral": Ripple(g,329,218,66,8,t); Ripple(g,278,416,58,8,t); break;
            case "port": Ripple(g,463,353,34,13,t); break;
            case "birch": Ripple(g,268,355,11,4,t); break;
            case "bay": Ripple(g,61,305,30,18,t); break;
            case "ash":
                Smoke(g,164,50,t);
                Glow(g,174,289,31+(int)(5*Math.Sin(t*.5)));
                break;
            case "windmill":
                Glow(g,395,303,18+(int)(3*Math.Sin(t*.6)));
                // Rüzgârın yönü sancağın ucunda okunur.
                for (int i=0;i<17;i++)
                {
                    int y=93+(int)(2.2*Math.Sin(t*.21+i*.5));
                    Box(g,0x134397,229+i,y,1,16-i/3);
                    Box(g,0x5591de,229+i,y,1,1);
                }
                break;
            case "lantern":
                string light=session.Story.Flags.GetValueOrDefault("lamp:end","");
                if(light=="dark" || session.Story.IsActive(LanternSpur.Main)) break;
                int power=light switch { "silk"=>65, "lift"=>45, _=>28 };
                using (var beam=new SolidBrush(Color.FromArgb(power+(int)(10*Math.Sin(t*.1)),90,231,255)))
                    g.FillPolygon(beam,new Point[]{new(195,184),new(209,160),new(412,270),new(339,339)});
                break;
            case "slate":
                if(SlateMines.IsClear(session)) Glow(g,150,246,45);
                break;
        }
        if(named) RegionalLife.DrawChanges(g,images,map.Key,session,t);
        g.Restore(state);

        if(named && !pair) RegionalDay.Street(g,images,map,session,t);
        if (!night && (!named || !RegionalLife.Evacuated(map.Key,session)))
        {
            if(!named) VillageLife.Walk(g,images,map.Walk,t,"porter",39,1.55);
            if (map.Biome is Biome.Forest or Biome.Plains or Biome.Tropical) Birds(g,t);
        }
        if (night) Box(g,0x06123a,0,0,800,700,map.Biome==Biome.Underground ? 86 : 149);
        if ((night || map.Biome==Biome.Underground) && !(named && RegionalLife.Evacuated(map.Key,session)))
        {
            foreach(var lamp in map.Lights)
            {
                var p=SettlementDoor.Project(c,lamp);
                Glow(g,p.X,p.Y,36+(int)(4*Math.Sin(t*.24+p.X)));
                Box(g,0xffdb76,p.X-2,p.Y-3,4,5,205);
            }
        }
        if (map.Key=="bay")
        {
            var p=SettlementDoor.Project(c,new Point(151,53));
            Glow(g,p.X,p.Y,58);
            float slope=.35f*(float)Math.Sin(t*.025);
            using var brush=new SolidBrush(Color.FromArgb(night?60:25,255,225,129));
            g.FillPolygon(brush,new PointF[]{new(p.X,p.Y),new(805,p.Y+580*slope-56),new(805,p.Y+580*slope+56)});
        }
        Particles(g,map,t,night);
        if(named) RegionalDay.WeatherLayer(g,images,map.Key,session,t);
        else if(map.Biome is not (Biome.Underground or Biome.Corrupted)) WeatherArt.Draw(g,images,new(0,0,800,700),session.Weather.Here,t);
    }

    private static void Ripple(Graphics g,int x,int y,int w,int h,int tick)
    {
        for(int i=0;i<10;i++)
        {
            int dx=(tick+31*i)%(2*w)-w;
            int dy=(int)(h*.75*Math.Sin(i*2.7+.05*tick));
            Box(g,0xb6f6fc,x+dx,y+dy,3+(i%6),1,125-110*Math.Abs(dx)/w);
        }
    }

    private static void Wheel(Graphics g,int t,bool stopped)
    {
        var state=g.Save();
        g.TranslateTransform(212,173);
        g.RotateTransform(-23);
        using var disk=new SolidBrush(Color.FromArgb(25,18,21));
        using var rim=new Pen(Color.FromArgb(92,56,44),3);
        using var wood=new Pen(Color.FromArgb(118,75,54),2);
        g.FillEllipse(disk,-28,-39,56,78);
        g.DrawEllipse(rim,-27,-38,54,76);
        g.DrawEllipse(wood,-22,-32,44,64);
        for(int i=0;i<10;i++)
        {
            double a=Math.Tau*i/10+(stopped ? 0 : t*.035);
            g.DrawLine(wood,0,0,(int)(25*Math.Cos(a)),(int)(37*Math.Sin(a)));
        }
        Box(g,0x46271c,-4,-4,8,8);
        Box(g,0xba8357,-3,-3,4,4);
        g.Restore(state);
    }

    internal static void Particles(Graphics g,SettlementPlan map,int t,bool night)
    {
        int color=map.Biome switch
        {
            Biome.Snow or Biome.Mountain=>0xe3f6ff, Biome.Volcanic=>0xff8024, Biome.Desert=>0xffdc90,
            Biome.Forest or Biome.Swamp=>night?0xedff86:0xb4cd55, Biome.Underground=>0x67d9f6,
            _=>map.Key=="citadel" ? 0xe75d24 : 0xffe6af
        };
        bool snow=map.Biome is Biome.Snow or Biome.Mountain;
        int count=snow ? 86 : map.Biome==Biome.Tropical ? 5 : 20;
        for(int i=0;i<count;i++)
        {
            int d=t/(i%3+1);
            int x=(i*167+d+(int)(16*Math.Sin(.01*t+i))+800)%800;
            int y=(i*239+d*(snow?3:1))%700;
            if(map.Biome is Biome.Volcanic or Biome.Underground) y=699-y;
            int alpha=110+(int)(73*Math.Sin(t*.1+i));
            Box(g,color,x,y,2+i%3,snow ? 3 : 2,alpha);
        }
    }
}
