namespace RetroRpg.Game.Screens;

// Hareket eden çanlar ve teslim edilecek mektuplar fona basılmaz.
internal static class RoomProps
{
    internal static void Bells(Graphics g, int top, int lit = -1, int ticks = 0)
    {
        string[] rows = [
            "       #       ",
            "      #h#      ",
            "      #s#      ",
            "     #####     ",
            "    #hhhaq#    ",
            "   #hhaaaqs#   ",
            "   #haaaaqs#   ",
            "   #haaaaqs#   ",
            "   #hhaaaqs#   ",
            "  #hhhhhaaaq#  ",
            "  #sssssssss#  ",
            " #haaaaaaaaqs# ",
            "#hhhhhhhaaaqqq#",
            "###############",
            "      #q#      ",
            "       #       "
        ];
        using var ink = new SolidBrush(Color.FromArgb(29,15,21));
        using var shadow = new SolidBrush(Color.FromArgb(92,43,20));
        using var dark = new SolidBrush(Color.FromArgb(151,77,32));
        using var gold = new SolidBrush(Color.FromArgb(213,133,48));
        using var shine = new SolidBrush(Color.FromArgb(255,222,127));
        for (int i=0;i<3;i++)
        {
            int x = 236+i*164, size = 6-i;
            int y = top+210;
            g.FillRectangle(ink,x-5,y-12,10,26);
            g.FillRectangle(dark,x-2,y-12,4,26);
            for (int r=0;r<rows.Length;r++)
            {
                int offset = i==lit ? (int)(Math.Sin(ticks*1.1)*ticks*r/10) : 0;
                for (int c=0;c<rows[r].Length;c++)
                {
                    Brush? b = rows[r][c] switch { '#' => ink,'h'=>shine,'q'=>dark,'s'=>shadow,'a'=>gold,_=>null };
                    if(b!=null) g.FillRectangle(b,x+(c-7)*size-size/2+offset,y+r*size,size,size);
                }
            }
        }
    }

    internal static void Letter(Graphics g, Rectangle area, int index, bool selected)
    {
        int x=area.X+5, y=area.Y+(selected ? 2 : 9);
        using var edge = new SolidBrush(Color.FromArgb(59,29,25));
        using var paper = new SolidBrush(Color.FromArgb(219,169,96));
        using var flap = new SolidBrush(Color.FromArgb(255,224,153));
        using var stamp = new SolidBrush(index switch {0=>Color.Gold,1=>Color.Firebrick,_=>Color.RoyalBlue});
        g.FillRectangle(edge,x-3,y-3,106,58);
        g.FillRectangle(paper,x,y,100,50);
        for(int i=0;i<12;i++)
        {
            g.FillRectangle(edge,x+i*4,y+3+i*2,100-i*8,4);
            g.FillRectangle(flap,x+i*4,y+i*2,100-i*8,4);
        }
        if(index==0)
        {
            g.FillRectangle(edge,x+45,y,9,50);
            g.FillRectangle(stamp,x+47,y,5,50);
        }
        g.FillRectangle(edge,x+40,y+17,20,20);
        g.FillRectangle(stamp,x+42,y+19,16,16);
        g.FillRectangle(flap,x+44,y+20,5,3);
        if(index==2) g.FillRectangle(stamp,x+63,y+32,6,6);
        if(selected)g.DrawRectangle(Pens.Gold,x-5,y-5,110,60);
    }
}
