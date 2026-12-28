using RetroRpg.Core.World;
using RetroRpg.Core.Game;

namespace RetroRpg.Game.Screens;

internal static class GreenfordArt
{
    internal const string FileName = "assets/final-production-v6/rooms/01/yesilgecit.png";

    internal static void Box(Graphics g,int rgb,int x,int y,int w,int h,int alpha=255)
    {
        using var brush = new SolidBrush(Color.FromArgb(alpha,Color.FromArgb(rgb)));
        g.FillRectangle(brush,x,y,w,h);
    }

    internal static void Glow(Graphics g,int x,int y,int r)
    {
        for(int i=1;i<=5;i++)
        {
            using var brush=new SolidBrush(Color.FromArgb(21-3*i,255,158,53));
            int radius=r*i/5;
            g.FillEllipse(brush,x-radius,y-radius,2*radius,2*radius);
        }
    }

    internal static void Smoke(Graphics g,int x,int y,int tick)
    {
        for (int i=0;i<6;i++)
        {
            int age=(tick+i*12)%72;
            int w=7+age/4;
            int dx=x+age/4+(int)(3*Math.Sin(.12*tick+i))-w/2;
            int dy=y-age;
            int a=124-age*124/72;
            Box(g,0xffefd7,dx,dy,w,w/3,a);
            Box(g,0xffefd7,dx+w/4,dy-w/4,w/2,w/4,a);
        }
    }

    internal static readonly SettlementDoor[] Doors = [
        new("02-10","Marta’nın fırını","Fırını incele ve ekmek ara.",
            (95,600),(144,533),(142,467),(163,457),(187,468),(184,487),(305,549),(370,598),(367,606),
            (354,604),(355,680),(325,702),(335,717),(294,740),(280,730),(224,751),(110,688),(108,610)),
        new("07-01","Çiftçi evi","Buğday tarlalarının kıyısındaki evi incele.",
            (147,126),(163,106),(218,60),(218,51),(308,96),(365,139),(331,154),(329,189),
            (248,232),(165,185),(164,147),(148,139)),
        new("07-02","Tüccar ambarı","Ambara gir. Alışveriş için Pazar’ı kullan.",
            (696,571),(770,449),(938,546),(1011,596),(1006,602),(991,597),(994,668),(871,729),(850,750),
            (806,731),(768,749),(726,735),(765,716),(759,696),(757,680),(731,662),(709,658),(710,581)),
        new("08-18","Yadigâr sahibinin evi","Çiçekli çatının altındaki ipuçlarını ara.",
            (406,709),(479,598),(596,657),(659,725),(657,735),(640,728),(641,821),(527,878),
            (484,855),(447,879),(408,854),(443,834),(419,816),(416,722)),
        new("01-01","Yeşilgeçit Hanı","Hancıya uğra veya tanıkları dinle.",
            (332,177),(338,152),(355,145),(418,112),(558,43),(643,195),(630,202),(632,286),(502,353),
            (449,326),(417,346),(389,327),(409,307),(362,275),(360,236),(342,218),(359,208),(360,166),(345,171),(345,189),(332,189)),
        new("01-02","İlan panosu","Meydandaki ilanları yakından oku.",
            (573,368),(614,387),(657,412),(655,469),(644,467),(644,456),(616,442),(616,450),
            (605,447),(605,432),(582,417),(581,428),(571,425)),
        new("02-11","Değirmen yolu","Eski değirmene giden rotayı haritada gör.",
            (697,196),(750,137),(758,137),(773,161),(808,191),(810,211),(798,223),(798,245),(826,241),
            (854,255),(875,286),(878,329),(857,363),(820,379),(781,368),(730,362),(706,344),(710,225),(699,214)),
        new("market","Pazar tezgâhı","Tüccardan alışveriş yap veya eşyalarını sat.",
            (682,675),(700,661),(731,666),(744,680),(755,687),(754,707),(724,719),(681,700)),
        new("healer","Şifacı","Yaralarını sardır. Tedavi ücreti 4 altın.",
            (106,345),(178,230),(341,324),(403,363),(398,371),(384,367),(384,442),(347,461),
            (373,479),(330,497),(304,475),(267,487),(119,426),(119,353))
    ];

    private static readonly Point[] YardEast = [new(410,350),new(442,382),new(512,440),new(563,490),new(579,559),new(555,587)];
    private static readonly Point[] YardWest = [new(324,707),new(394,649),new(435,579),new(437,539),new(449,495),new(500,477)];
    private static readonly Point[] East = [new(410,350),new(472,410),new(543,461),new(624,490),new(697,469),new(775,423)];
    private static readonly Point[] West = [new(324,707),new(394,649),new(435,579),new(410,538),new(455,489),new(507,465)];
    private static readonly Point[] Lamps = [new(338,179),new(614,256),new(477,247),new(396,208),
        new(430,184),new(432,296),new(228,433),new(320,442),new(361,419),new(165,402),new(282,613),new(282,690),
        new(478,763),new(573,787),new(615,763),new(844,696),new(938,597),new(896,690),new(951,660)];

    internal static void Draw(Graphics g,UiImages images,bool night,bool closed,long frame,GameSession session,GreenfordStreet? street=null)
    {
        var world=session.Living;
        bool wet=GreenfordDay.Raining(session) || session.Weather.Town("greenford").Cold;
        var layer=world.Layer("greenford");
        int t=(int)(frame%10000000);
        UiTheme.DrawImage(g,SeasonArt.Scene(images,FileName,session.Weather.Now,Climate.Plains),new(0,0,800,700));
        var state=g.Save();
        g.ScaleTransform(25/32f,25/32f);
        Water(g,t);
        // Farklı hızlarda salınan yaprak kümeleri.
        for(int i=0;i<32;i++)
        {
            int dx=(int)(2.4*Math.Sin(t*.12+i*.8));
            int x=i%3==0 ? 362+i*33%115 : i%3==1 ? 825+i*27%115 : 8+i*41%84;
            int y=i%3==0 ? 8+i*11%31 : i%3==1 ? 4+i*17%44 : 724+i*31%97;
            Box(g,0x366341,x+dx,y,6,4,140);
            Box(g,0x65894b,x+dx+2,y,4,2,130);
        }
        Wheel(g,t);
        for(int i=0;i<8;i++)
        {
            int flap=(int)(Math.Sin(t*.34+i*.62)*2.5);
            Box(g,i<3 ? 0x9d1533 : 0xe52143,307-i*3,49+flap+i/3,3,14);
            Box(g,0xff8456,307-i*3,49+flap+i/3,3,2);
        }
        if (closed)
        {
            Box(g,0x211c23,273,660,22,53);
            Box(g,0x241927,272,593,30,37);
            for (int j=0;j<3;j++)
            for (int i=0;i<10;i++)
            {
                int x=265+4*i, y=663+j*19+(j==1 ? i : 9-i);
                Box(g,0x341e1c,x,y,4,9);
                Box(g,0xae7544,x,y,4,6);
                if (i==1 || i==8) Box(g,0x311a18,x,y+2,2,2);
            }
        }
        else if(GreenfordDay.Baking(session)) Smoke(g,161,469,t);
        else if(session.Hour is <6 or >=18) Box(g,0x211c23,273,660,22,53,209);
        var overlay=g.Save();
        g.ScaleTransform(32/25f,32/25f);
        VillageLayers.DrawTown(g,images,layer,t);
        VillageLife.Market(g,images,world,night || wet);
        g.Restore(overlay);
        street?.Draw(g,images,frame,session);
        if (!night && !wet)
        {
            bool crowded=layer is VillageLayer.Arrivals or VillageLayer.Departures or VillageLayer.Waiting;
            VillageLife.Walk(g,images,crowded ? YardEast : East,t,"porter",54,2.1);
            if(!GreenfordDay.Selling(session)) VillageLife.Walk(g,images,crowded ? YardWest : West,t+109,"weaver",52,1.8);
            Birds(g,t);
        }
        else if(night)
        {
            Box(g,0x081544,0,0,1024,896,153);
            foreach (var window in Lamps)
            {
                if (closed && window.X==282) continue;
                Glow(g,window.X,window.Y,33+(int)(3*Math.Sin(.22*t+window.X)));
            }
            foreach (var lantern in Lamps)
            {
                if (closed && lantern.X==282) continue;
                int x=lantern.X, y=lantern.Y;
                if (x==338 || x==614) Box(g,0xffdb76,x-3,y-4,6,9,238);
                else
                {
                    Box(g,0xffb03e,x-5,y-4,4,7,187);
                    Box(g,0xffc14b,x+1,y-6,4,7,177);
                }
            }
            for(int i=0;i<14;i++)
            {
                int x=(int)(28+951*(.5+.49*Math.Cos(i*57))+7*Math.Sin(t*.04+i));
                int y=(int)(448+379*Math.Sin(i*26)+10*Math.Cos(t*.035+i));
                Box(g,0xffef99,x,y,3,3,120+(int)(110*Math.Sin(t*.14+i)));
            }
        }
        g.Restore(state);
        WeatherArt.Draw(g,images,new(0,0,800,700),session.Weather.Town("greenford"),t);
    }

    private static void Water(Graphics g,int t)
    {
        for(int i=0;i<46;i++)
        {
            int u=(t+i*59)%210;
            int x=554+u*5/4+(i*31%73),y=u*4/5;
            if (y>139 && x<807) continue;
            Box(g,0x9cf7ff,x,y,5+i%13,2,42+i%5*11);
        }
        for(int i=0;i<24;i++)
        {
            int u=(t+i*17)%65;
            Box(g,0xd3ffff,907+(i*17)%65-u/2,250+u*2/3,5+i%10,2,95);
        }
        for(int i=0;i<9;i++)
        {
            int u=(t+i*7)%23;
            Box(g,0xafffff,764+4*i-u,372+u/2,5,3,198-8*u);
            Box(g,0xbfffff,485+5*i,541+(u+i)%10,4,2,116);
        }
    }

    private static void Wheel(Graphics g,int t)
    {
        // Aynı eksendeki kanatlar suya doğru dönüyor. Aks ve ön ayak sabit.
        using var back=new SolidBrush(Color.FromArgb(0x0c,0x12,0x19));
        var state=g.Save();
        g.TranslateTransform(809,309);
        g.RotateTransform(20);
        g.FillEllipse(back,-45,-63,90,126);
        using var rim=new Pen(Color.FromArgb(0x6a,0x33,0x1b),8);
        using var glint=new Pen(Color.FromArgb(0xda,0x8c,0x47),2);
        using var spoke=new Pen(Color.FromArgb(0x69,0x36,0x21),6);
        g.DrawEllipse(rim,-45,-63,90,126);
        g.DrawArc(glint,-48,-66,96,132,126,133);
        using var wet = new Pen(Color.FromArgb(0x20,0x58,0x60),3);
        using var iron = new Pen(Color.FromArgb(0x31,0x1c,0x18),4);
        g.DrawEllipse(iron,-39,-56,78,112);
        g.DrawArc(wet,-37,-51,74,102,38,86);
        g.DrawArc(wet,-29,-45,60,90,25,48);
        for(int i=0;i<8;i++)
        {
            double a=Math.Tau*i/8+t*.023;
            float x=(float)(43*Math.Cos(a)),y=(float)(61*Math.Sin(a));
            g.DrawLine(spoke,0,0,x,y);
            if (y<20) g.DrawLine(glint,0,-2,x,y-2);
            int bx=(int)x,by=(int)y;
            Box(g,0x271817,bx-6,by-5,13,10);
            Box(g,0x89502d,bx-5,by-5,11,6);
            Box(g,0xd78f49,bx-5,by-5,11,2);
        }
        using var ring=new Pen(Color.FromArgb(0x65,0x35,0x23),4);
        g.DrawEllipse(ring,-28,-41,56,82);
        g.DrawArc(glint,-29,-42,58,84,159,94);
        g.Restore(state);
        using var foot=new Pen(Color.FromArgb(0x2a,0x19,0x16),11);
        g.DrawLine(foot,811,310,824,375);
        g.DrawLine(foot,811,310,858,361);
        g.DrawLine(rim,811,310,824,375);
        g.DrawLine(rim,811,310,858,361);
        Box(g,0xce894c,803,301,15,16);
        Box(g,0x271e27,806,304,10,10);
    }

    internal static void Birds(Graphics g,int t)
    {
        int x=(t*4)%1840-60;
        if (x>1100) return;
        for(int i=0;i<3;i++)
        {
            int y=256-x/7+i*14+(int)(8*Math.Sin(t*.08+i));
            int wing=(int)(4*Math.Sin(t*.56+i));
            Box(g,0x241e28,x,y,6,3);
            Box(g,0x241e28,x-3,y-wing/2,5,3);
            Box(g,0x241e28,x+5,y-wing/2,5,3);
            Box(g,0x241e28,x-6,y-wing,4,2);
            Box(g,0x241e28,x+9,y-wing,4,2);
            x-=25;
        }
    }
}
