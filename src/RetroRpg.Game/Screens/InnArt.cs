using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kâğıtlar ve işaretleri ayrı çizilir. Görev alındığında diğer kâğıtlar yer değiştirmez.
internal static class InnArt
{
    private static readonly Color Ink = Color.FromArgb(65,35,27);
    private static readonly Color Red = Color.FromArgb(151,42,31);

    public static Rectangle Area(string id)
    {
        if (id == BellQuest.Offer) return new(114,193,166,272);
        int slot = id switch
        {
            "mine-notice" => 0, "ash-letter" => 1, "post-notice" => 2,
            "pine-notice" => 3, "lamp-notice" => 4, "ford-notice" => 5,
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };
        return new(311 + slot%2*199,170 + slot/2*124,182,108);
    }

    private static void Box(Graphics g, Color color, int x, int y, int w, int h)
    {
        using var brush = new SolidBrush(color);
        g.FillRectangle(brush,x,y,w,h);
    }

    public static void DrawSmall(Graphics g, StoryEvent[] notices, Inn inn)
    {
        if (!inn.IsGreenford)
        {
            Box(g,Ink,390,275,45,65);
            Box(g,UiTheme.Gold,391,275,42,62);
            Box(g,Red,409,321,7,7);
            return;
        }
        foreach (var n in notices)
        {
            var a = Area(n.Id);
            int x = 330+(a.X-90)/4, y = 272+(a.Y-152)/4;
            int w = a.Width/4-5, h = a.Height/4-3;
            Box(g,Ink,x+2,y+2,w,h);
            Box(g,Color.FromArgb(230,189,129),x,y,w,h);
            Box(g,Ink,x+w/2-2,y,4,4);
            for (int j=7;j<h-5;j+=5)
                Box(g,Color.FromArgb(152,108,68),x+6,y+j,w-12-j%6,2);
            if (!inn.WasRead(n.Id)) Box(g,Red,x+w-10,y+h-8,6,6);
        }
    }

    // Küçük mürekkep damgaları, her işaretin kendi piksel basamakları var.
    private static void Stamp(Graphics g, string id,int x,int y)
    {
        string[] pattern = id switch
        {
            "mine-notice" => ["..####...",".######..","...##.##.","..##...#.",".##......","##......."],
            "ash-letter" => [".#.#.","##.#.","####.","#####",".###.","..##."],
            "post-notice" => ["...#...","#..#..#",".#.#.#.","..###..","...#...",".##...."],
            "pine-notice" => ["...#...","..###..","...#...","..###..",".#####.","...#..."],
            "lamp-notice" => ["..###..","..#.#..",".#####.",".#...#.",".#.#.#.",".#...#.",".#####."],
            "ford-notice" => ["#..#..#","#..#..#",".#.#.#.",".#####.","..###..","...#..."],
            _ => ["..........##","...#####.###",".##########.","##.########.",".##########.","...#####.###","..........##"]
        };
        int scale = id == BellQuest.Offer ? 5 : 3;
        for (int row=0; row<pattern.Length; row++)
        for (int column=0; column<pattern[row].Length; column++)
            if (pattern[row][column]=='#')
                Box(g,Ink,x+(column-pattern[row].Length/2)*scale,y+row*scale,scale,scale);
    }

    // Açılmış ilan. Panodaki kâğıtla aynı renkleri ve damgayı kullanır.
    public static void DrawSheet(Graphics g,Rectangle b,string id)
    {
        Box(g,Color.FromArgb(120,20,12,10),b.X+8,b.Y+9,b.Width,b.Height);
        Box(g,Color.FromArgb(134,82,45),b.X,b.Y,b.Width,b.Height);
        Box(g,Color.FromArgb(227,184,122),b.X+3,b.Y+3,b.Width-6,b.Height-6);
        Box(g,Color.FromArgb(250,227,178),b.X+9,b.Y+8,b.Width-18,b.Height-18);
        for (int j=0;j<6;j++) Box(g,Color.FromArgb(190,138,84),b.X+6+j*5,b.Y+6,3,16-2*j);
        Box(g,Ink,b.X+b.Width/2-7,b.Y+5,14,13);
        Box(g,UiTheme.Gold,b.X+b.Width/2-4,b.Y+7,6,5);
        for (int i=0;i<(id=="ash-letter" ? 4 : 1);i++)
            Stamp(g,id,b.X+b.Width/2+(id=="ash-letter" ? i*30-45 : 0),b.Y+26);
        Box(g,Color.FromArgb(190,138,84),b.X+42,b.Y+111,b.Width-84,2);
    }
    internal static Color PaperInk => Ink;
    internal static Color PaperRed => Red;

    public static void DrawPaper(Graphics g,PixelButton button,string id,bool read)
    {
        var b = button.Bounds;
        bool active = button.IsHovered || button.Selected;
        if (active) b.Offset(0,button.IsPressed ? 1 : -5);
        int cx=b.Left+b.Width/2;
        bool fish = id==BellQuest.Offer;
        if (fish)
        {
            // İki ilan aynı çivide, altında başka birinin iliştirdiği uyarı var.
            var old = g.Save();
            g.TranslateTransform(cx,b.Top);
            g.RotateTransform(-4);
            Box(g,Ink,-82,0,164,b.Height+2);
            Box(g,Color.FromArgb(202,145,86),-79,3,158,b.Height-4);
            g.Restore(old);
        }
        Box(g,Color.FromArgb(102,52,30,18),b.X+5,b.Y+6,b.Width,b.Height);
        Box(g,active ? Ink : Color.FromArgb(134,82,45),b.X,b.Y,b.Width,b.Height);
        Box(g,active ? Color.FromArgb(255,235,176) : Color.FromArgb(227,184,122),b.X+2,b.Y+2,b.Width-4,b.Height-4);
        Box(g,active ? Color.FromArgb(255,242,198) : Color.FromArgb(245,214,158),b.X+6,b.Y+5,b.Width-12,b.Height-12);
        Box(g,Color.FromArgb(190,138,84),b.X+10,b.Bottom-13,b.Width-20,2);
        for (int j=0;j<4;j++) Box(g,Color.FromArgb(190,138,84),b.X+4+j*4,b.Y+4,3,10-2*j);
        Box(g,Ink,cx-5,b.Y+3,10,9);
        Box(g,UiTheme.Gold,cx-3,b.Y+4,4,3);
        if (fish)
        {
            Stamp(g,id,cx,b.Y+31);
            UiTheme.DrawInkCentered(g,"KAYIP",UiTheme.Heading,Red,new(b.X+9,b.Y+70,b.Width-18,38));
            UiTheme.DrawInkCentered(g,"Tomas ve Milo",UiTheme.Body,Ink,new(b.X+5,b.Y+110,b.Width-10,32));
            UiTheme.DrawInkCentered(g,"Saz Bentleri",UiTheme.Small,Ink,new(b.X+6,b.Y+148,b.Width-12,26));
            Box(g,Ink,b.X-4,b.Y+182,b.Width+8,59);
            Box(g,Color.FromArgb(243,193,127),b.X-2,b.Y+184,b.Width+4,55);
            UiTheme.DrawInkCentered(g,"Kuleye yalnız\ngitme!",UiTheme.Body,Red,new(b.X,b.Y+185,b.Width,53));
        }
        else
        {
            if (id=="ash-letter")
                for(int i=0;i<4;i++) Stamp(g,id,cx-39+i*26,b.Y+20);
            else Stamp(g,id,cx,b.Y+17);
            UiTheme.DrawInkCentered(g,button.Text,UiTheme.Body,Ink,new(b.X+9,b.Y+39,b.Width-18,49));
        }
        if (!read)
        {
            // Mühür kâğıdın köşesinde durur, başlığın son harfini örtmez.
            int x=fish ? b.Right-27 : b.Right-16,y=fish ? b.Bottom-18 : b.Bottom-8;
            Box(g,Ink,x-6,y-8,12,17);
            Box(g,Red,x-8,y-6,16,12);
            Box(g,Red,x-5,y-8,10,16);
            Box(g,Color.FromArgb(244,111,62),x-5,y-5,6,3);
        }
    }

    // Tezgâhın arkasındaki hancının maskesi ve fare vurgusu aynı hat üzerinden çizilir.
    internal static void DrawGuests(Graphics g,UiImages images,List<InnGuest> guests)
    {
        foreach(var guest in guests) guest.Draw(g,images);
        if (!guests.Any(x=>x.Bounds.Bottom>=570)) return;
        // Ön masanın tahtaları, oturan yolcuların bel hizasını örter.
        int start=guests.Min(x=>x.Bounds.Bottom>=570 ? x.Bounds.Left : 800)-12;
        var dark=Color.FromArgb(43,23,20);
        for(int board=0;board<3;board++)
        {
            int y=576+board*17;
            for(int j=0;j<17;j++)
            {
                int left=start-board*14-j*4/5;
                int right=690+board*14+j*4/5;
                var shade=j switch { 0 or 16=>dark, 1=>Color.FromArgb(180,116,69), 2 or 14=>Color.FromArgb(135,80,48),
                    _=>Color.FromArgb(112-board*5,60-board*2,36) };
                Box(g,shade,left,y+j,right-left,1);
            }
            for(int i=0;i<14;i++)
            {
                int x=start+9+(i*89+board*41)%(630-start);
                Box(g,i%3==0 ? Color.FromArgb(145,84,47) : Color.FromArgb(77,40,28),x,y+4+(i*7)%10,6+(i*11)%42,2);
            }
        }
        foreach(int x in new[]{start+46,612})
        {
            Box(g,dark,x-8,598,47,5);
            Box(g,dark,x+22,579,13,16);
            Box(g,Color.FromArgb(153,113,79),x+25,582,8,11);
            Box(g,dark,x+24,584,6,7);
            Box(g,dark,x,572,26,29);
            Box(g,Color.FromArgb(128,75,43),x+2,574,22,24);
            Box(g,Color.FromArgb(75,41,26),x+16,574,8,24);
            Box(g,Color.FromArgb(192,121,68),x+4,575,4,22);
            foreach(int y in new[]{575,592})
            {
                Box(g,dark,x,y,26,5);
                Box(g,Color.FromArgb(153,137,109),x+2,y,17,3);
                Box(g,Color.FromArgb(247,203,144),x+4,y,6,2);
            }
        }
    }

    public static void DrawFire(Graphics g,int tick,bool food)
    {
        int f=tick%40;
        Box(g,Color.FromArgb(22+Math.Abs(f-20),255,147,35),52,495,82,77);
        for (int i=0;i<5;i++)
        {
            int t=(f+7*i)%40;
            int x=62+i*13+(int)(4*Math.Sin(t*.4+i));
            Box(g,Color.FromArgb(240-5*t,255,190,69),x,548-t*2,3,4);
        }
        if (!food) return;
        // Sedirin yanındaki küçük bez çıkın.
        Box(g,Ink,126,567,42,27);
        Box(g,Ink,133,557,28,12);
        Box(g,Color.FromArgb(182,111,56),129,569,36,21);
        Box(g,UiTheme.Gold,136,560,22,10);
        Box(g,Red,137,565,22,4);
        Box(g,UiTheme.Text,141,570,15,12);
        Box(g,Ink,144,574,9,2);
    }
}
