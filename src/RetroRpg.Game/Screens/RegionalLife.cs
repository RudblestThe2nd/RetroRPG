using RetroRpg.Core.Game;
using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

internal static class RegionalLife
{
    internal const string Root="assets/final-production-v6/settlements/life/";
    internal record Change(string Town,string Art,string Trigger,string[] Outcomes,int X,int Y,int Width,int Height)
    {
        public bool Active(LivingWorld world) => Outcomes.Length==0
            ? world.Status(Trigger)=="active"
            : Outcomes.Contains(world.Outcome(Trigger));
    }

    // Çizim noktaları ana haritanın 512 × 448 ölçeğinde, tabanın ortasıdır.
    internal static readonly Change[] Changes=[
        new("reeds","rd-smoke-rack","living-unsalted-fish",["smoked"],246,318,72,60),
        new("reeds","rd-gourd-buoy","living-cut-nets",["marked-lane"],64,412,28,24),
        new("reeds","rd-cut-nets","living-net-cutting",[],198,292,58,40),
        new("weir","wr-flour-sacks","living-idle-wheel",["orhan-teaches","village-turns"],262,238,52,36),
        new("roots","rt-dike","living-muddy-feet",["dike-held"],181,439,171,45),
        new("roots","rt-flooded-roofs","living-muddy-feet",["houses-moved","bed-saved"],249,393,85,55),
        new("roots","rt-shared-tollbox","living-two-tollbooths",["one-box","work-hour"],172,228,48,44),
        new("birch","br-new-beam","living-under-the-patch",["new-beam","paid-beam"],251,347,106,32),
        new("birch","br-ferry-bench","living-under-the-patch",["ferry-line"],289,356,44,31),
        new("birch","br-cracked-props","living-cracked-ford-bridge",[],251,351,81,35),
        new("birch","br-wedding-tables","living-birch-weddings",[],234,178,78,43),
        new("citadel","cd-covered-engine","living-floor-behind-mirrors",["beam-sold"],240,258,64,55),
        new("citadel","cd-iron-sale","living-four-course-war",["merrin-exposed","convoy-swapped"],338,344,96,60),
        new("windmill","wm-winter-horses","living-twelfth-chair",["chair-given","page-returned","grass-opened"],113,415,56,39),
        new("windmill","wm-escort-wagon","living-unpaid-guards",["guards-hired","wages-paid"],438,404,52,45),
        new("windmill","wm-road-flag","living-unpaid-guards",["guards-hired","wages-paid"],396,392,36,64),
        new("amber","am-copper-mirror","living-dark-branch",["copper-road"],452,408,36,56),
        new("amber","am-road-lamp","living-dark-branch",["lamp-turns","oil-share"],452,408,24,52),
        new("amber","am-apprentice-bench","living-thin-bowls",["apprentices"],160,222,80,48),
        new("salt","st-shell-marker","living-follow-the-shells",["mapped-spring"],414,398,36,40),
        new("salt","st-sand-drift","living-sandstorm-week",[],178,420,224,72),
        new("port","pt-names-stone","living-six-hours-of-tide",["names-read","doors-visited"],394,354,52,60),
        new("port","pt-orchid-crates","living-once-a-year-bloom",["yearly-harvest"],168,214,72,48),
        new("port","pt-chart-board","living-wandering-buoy",["monthly-chart"],300,372,52,56),
        new("slate","sl-stair-daylight","living-stair-into-the-ceiling",["met-halfway","stair-opened"],330,330,60,120),
        new("slate","sl-return-wagon","living-two-payrolls",["paid-return","open-vote"],178,288,92,60),
        new("lantern","ln-name-wall","living-false-lamp-slips",["name-wall"],332,338,112,76),
        new("lantern","ln-class-lamp","living-floor-behind-mirrors",["mirror-classroom"],92,262,36,52),
        new("ash","as-kept-lintels","living-low-door",["two-lintels","answered-knock"],292,336,64,44),
        new("glacier","gl-second-chair","living-who-takes-the-chair",["two-chairs"],364,266,56,44),
        new("frost","fr-blind-stone-lamp","living-unclosed-pass",["nine-lamps"],311,300,24,44),
        new("coral","cr-shared-chair","living-empty-chair",["chair-shared"],122,268,44,40),
        new("bay","by-bell-buoy","living-wandering-buoy",["bell-buoy"],44,336,44,64),
        new("aqueduct","aq-shell-print","living-follow-the-shells",["recorded-spring"],316,378,32,28),
    ];

    internal static bool Evacuated(string key,GameSession s) =>
        key=="ash" && s.Story.Flags.GetValueOrDefault("ash:ending")=="spill";

    internal static bool WheelStopped(GameSession s) =>
        s.World.WheelStopped;

    internal static int Height(string town) => town switch
    {
        "birch" or "lantern"=>31,
        "frost" or "aqueduct"=>36,
        "windmill" or "bay" or "slate"=>49,
        _=>43
    };

    private static readonly Point[] AnimalPath=[new(49,583),new(245,576),new(417,581),new(749,579)];

    internal static void Walk(Graphics g,UiImages images,string town,Point[] path,int tick,bool close=false)
    {
        int height=Height(town);
        VillageLife.Walk(g,images,path,tick,town+"-local",close ? height*3/2 : height,1.55);
        if(town is "birch" or "weir" or "windmill" or "frost" or "citadel" or "port")
            VillageLife.Walk(g,images,close?AnimalPath:path,tick+53,town is "birch" or "weir"?"hen":"dog",close?31:24,1.55);
    }

    internal static void DrawChanges(Graphics g,UiImages images,string town,GameSession s,int tick)
    {
        if(Evacuated(town,s))
        {
            Lava(g,tick);
            return;
        }
        // Eski köprüdeki izler kök duvarının içinde kaldı.
        if(town=="roots" && s.World.RootsMoved) return;
        foreach(var c in Changes)
        {
            if(c.Town!=town || !c.Active(s.Living)) continue;
            int y=c.Y;
            if(c.Art.EndsWith("buoy")) y+=(int)(2*Math.Sin(tick*.16));
            if(c.Art.EndsWith("lamp") || c.Art=="sl-stair-daylight" || c.Art=="am-copper-mirror")
                Glow(g,c.X,y-c.Height/2,24+(int)(Math.Sin(tick*.23)*4));
            if(c.Art=="rd-smoke-rack") Smoke(g,c.X,y-c.Height/2,tick);
            var img=images.Get(Root+"prop-"+c.Art+".png");
            if(img==null) continue;
            double scale=Math.Min(c.Width/(double)img.Width,c.Height/(double)img.Height);
            int w=(int)(img.Width*scale),h=(int)(img.Height*scale);
            if(c.Art is "br-new-beam" or "br-cracked-props")
            {
                var state=g.Save();
                g.TranslateTransform(c.X,y);
                g.RotateTransform(-22);
                UiTheme.DrawImage(g,img,new(-w/2,-h,w,h));
                g.Restore(state);
            }
            else UiTheme.DrawImage(g,img,new(c.X-w/2,y-h,w,h));
        }
    }

    static void Lava(Graphics g,int t)
    {
        Point[] flow=[new(172,286),new(194,310),new(240,328),new(229,345),new(271,371),new(265,386),new(316,424),new(340,449)];
        foreach(var (rgb,width) in new[]{(0x301b22,25),(0x94251a,19),(0xf53f09,11),(0xffac20,4)})
        {
            using var pen=new Pen(Color.FromArgb(255,Color.FromArgb(rgb)),width);
            g.DrawLines(pen,flow);
        }
        for(int i=1;i<flow.Length;i++)
        {
            var a=flow[i-1];var b=flow[i];
            int f=(t+i*11)%44;
            int x=a.X+(b.X-a.X)*f/44,y=a.Y+(b.Y-a.Y)*f/44;
            Box(g,0xffed81,x-2,y-1,5,3);
            Glow(g,x,y,23);
        }
        Smoke(g,238,329,t);
    }
}

