using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kamp manzarası: biyomun mevcut arka planı, saatine göre karartma, çadır, ateş, gezgin ve o yere özgü parçacıklar.
// Ölçüler 800 birimlik sahneye göredir. Küçük pencere de tam ekran da aynı çizimi kullanır.
internal enum CampPose { Standing, Sitting, Sleeping }

internal static class CampArt
{
    private const string Props="assets/final-production-v1/scenes/props/", Tools="items/item-pack-02/icons/camp-tools/";
    internal static readonly Rectangle FireSpot=new(318,452,168,168), TentSpot=new(66,298,262,262), PotSpot=new(480,540,82,82),
        PlayerSpot=new(508,344,196,196), BagSpot=new(196,556,88,88), GuestSpot=new(84,372,196,196);

    internal static readonly Rectangle BoatBag=BagSpot with { X=282 };
    internal static void Draw(Graphics g,UiImages images,MainGameForm host,GameSession s,Rectangle area,int tick,string guest="",int ground=0,CampPose pose=CampPose.Standing,string? fireAtRest=null,int? hourAtRest=null,string absent="")
    {
        var state=g.Save();
        g.SetClip(area,CombineMode.Intersect);
        var biome=s.Map.Get(s.CurrentHex)!.Biome;
        int hour=hourAtRest ?? s.Hour;
        bool night=hour is <6 or >=20, dusk=hour is 6 or 18 or 19;
        string fire=fireAtRest ?? s.Camp.Night?.Fire ?? "";
        // Kenardaki beyaz çerçeve çizgisi sahne dışında kalır.
        bool boat=s.Camp.OnWater;
        var climate=biome is Biome.Underground or Biome.Corrupted?Climate.None:WorldWeather.ClimateOf(s.CurrentHex);
        var back=boat?images.Get("assets/final-production-v6/rooms/08/kayik-bg.png"):climate==Climate.None?images.Get(CombatScreen.BackgroundFor(biome)):SeasonArt.Scene(images,CombatScreen.BackgroundFor(biome),s.Weather.Now,climate);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        if(boat && back!=null)
        {
            int w=back.Height*area.Width/area.Height;
            g.DrawImage(back,area,new Rectangle((back.Width-w)/2,0,w,back.Height),GraphicsUnit.Pixel);
        }
        else if(back!=null)g.DrawImage(back,area,new Rectangle(12,12,776,776*area.Height/area.Width),GraphicsUnit.Pixel);
        using(var dark=new SolidBrush(Color.FromArgb(night?158:dusk?92:34,14,13,38)))g.FillRectangle(dark,area);
        // ground: ateşin oturduğu satır. Seçenekler açılınca kamp onların üstünde kalır.
        g.TranslateTransform(area.X,ground>0?ground-FireSpot.Bottom:area.Bottom-area.Width*.86f);
        g.ScaleTransform(area.Width/800f,area.Width/800f);
        if(fire!="")Glow(g,fire=="big"?390:235,tick);
        if(!boat && guest=="")UiTheme.DrawImageFit(g,images.Get(Props+"camp-tent-prop-v1.png"),TentSpot);
        var p=s.Player;
        if(pose==CampPose.Standing)
        {
            var playerPosition=boat?PlayerSpot with { X=333 }:PlayerSpot;
            Shadow(g,playerPosition with { Height=playerPosition.Height-24 });
            UiTheme.DrawImageFit(g,images.Get(CharacterArt.FramePath(host,p.Race.Id,p.Gender,CharacterAnimation.Idle,Direction.West,tick/9%4)),playerPosition);
        }
        else
        {
            bool sleeping=pose==CampPose.Sleeping;
            int size=sleeping?254:154;
            int center=boat?410:613;
            var bounds=new Rectangle(center-size/2,536-size,size,size);
            Shadow(g,bounds);
            UiTheme.DrawImage(g,images.Get(CharacterArt.CampFrame(p.Race.Id,p.Gender,sleeping)),bounds);
        }
        if(!boat)CompanionArt.Camp(g,images,s,guest!="",absent);
        if(guest!="")
        {
            Shadow(g,GuestSpot);
            UiTheme.DrawImageFit(g,images.Get(guest),GuestSpot);
        }
        UiTheme.DrawImageFit(g,images.Get(Tools+"24-adventurer-backpack.png"),boat?BoatBag:BagSpot);
        if(fire!="")UiTheme.DrawImageFit(g,images.Get(Tools+"04-cooking-pot.png"),PotSpot);
        if(!boat)Fire(g,images,fire,tick);
        g.Restore(state);
        state=g.Save();
        g.SetClip(area,CombineMode.Intersect);
        Air(g,biome,area,tick,night);
        WeatherArt.Draw(g,images,area,s.Camp.Air,tick);
        g.Restore(state);
    }

    private static void Shadow(Graphics g,Rectangle r)
    {
        using var shade=new SolidBrush(Color.FromArgb(110,8,6,14));
        g.FillEllipse(shade,r.X+r.Width/5,r.Bottom-16,r.Width*3/5,20);
    }

    private static void Glow(Graphics g,int radius,int tick)
    {
        radius+=(int)(7*Math.Sin(tick*.37)+5*Math.Sin(tick*.83));
        var area=new Rectangle(FireSpot.X+FireSpot.Width/2-radius,FireSpot.Y+90-radius*2/3,radius*2,radius*4/3);
        using var path=new GraphicsPath();
        path.AddEllipse(area);
        using var light=new PathGradientBrush(path) { CenterColor=Color.FromArgb(138,255,158,64),SurroundColors=[Color.FromArgb(0,255,120,40)] };
        g.FillPath(light,path);
    }

    private static void Fire(Graphics g,UiImages images,string fire,int tick)
    {
        if(fire=="") { UiTheme.DrawImageFit(g,images.Get(Tools+"03-firewood-and-tinder.png"),new(344,512,108,108)); return; }
        int size=fire=="big"?FireSpot.Width:112,flick=(int)(3*Math.Sin(tick*.9));
        UiTheme.DrawImageFit(g,images.Get(Props+"campfire-prop-v1.png"),new(FireSpot.X+(FireSpot.Width-size)/2-flick/2,FireSpot.Bottom-size-flick,size+flick,size+flick));
        for(int i=0;i<(fire=="big"?14:6);i++)
        {
            int t=(tick*3+i*37)%150;
            using var ember=new SolidBrush(Color.FromArgb(Math.Max(0,220-t*3/2),255,170-t/2,60));
            g.FillRectangle(ember,402+(int)(Math.Sin(i*2.1+t*.05)*(12+t*.22)),FireSpot.Bottom-size/2-t*2,4,4);
        }
    }

    // Kar, kum, kül, sis, ateş böceği, damla: hepsi aynı küçük hareket kuralının farklı değerleri.
    private static void Air(Graphics g,Biome biome,Rectangle area,int tick,bool night)
    {
        (int count,Color color,double dx,double dy,double sway,int w,int h)=biome switch
        {
            Biome.Snow=>(58,Color.FromArgb(215,235,244,255),-.6,2.1,9d,4,4),
            Biome.Mountain=>(12,Color.FromArgb(72,226,232,246),5.2,.1,5d,64,3),
            Biome.Desert=>(26,Color.FromArgb(120,232,184,120),4.4,.25,5d,14,2),
            Biome.Volcanic=>(38,Color.FromArgb(170,176,166,168),.5,1.1,12d,4,4),
            Biome.Corrupted=>(30,Color.FromArgb(190,196,110,255),.1,-1.2,10d,4,4),
            Biome.Swamp=>(9,Color.FromArgb(34,196,216,204),.55,0,4d,250,24),
            Biome.Tropical=>(15,Color.FromArgb(110,196,246,238),-1.4,.05,3d,26,2),
            Biome.Underground=>(14,Color.FromArgb(170,150,214,255),0,4.6,0d,2,10),
            _=>night?(18,Color.FromArgb(205,214,250,126),.25,-.15,26d,4,4):(9,Color.FromArgb(150,246,240,214),.7,.3,14d,4,4)
        };
        float k=area.Width/800f;
        using var brush=new SolidBrush(color);
        for(int i=0;i<count;i++)
        {
            double x=i*173.7+tick*dx+Math.Sin(tick*.045+i*1.7)*sway,y=i*97.3+tick*dy+Math.Cos(tick*.038+i)*sway*.6;
            // Ateş böcekleri yanıp söner.
            if(dy<0 && biome is Biome.Forest or Biome.Plains && Math.Sin(tick*.08+i*2.3)<-.2)continue;
            int px=(int)((x%840+840)%840)-20,py=(int)((y%800+800)%800);
            if(biome==Biome.Swamp)py=300+py*7/16;
            if(biome==Biome.Tropical)py=330+py/5;
            g.FillRectangle(brush,area.X+px*k,area.Y+py*k*area.Height/area.Width,Math.Max(2,w*k),Math.Max(1.5f,h*k));
        }
    }
}
