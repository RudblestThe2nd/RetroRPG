namespace RetroRpg.Game;

// Bend at the waist and knees. The same mapping moves the hand attachment and the sprite.
internal sealed class InjuredPose(Bitmap source, int stage, int facing, bool guarding, int stagger)
{
    private readonly Rectangle _bounds = CombatOutfit.Silhouette(source);

    public Point Map(int x,int y)
    {
        if (_bounds.Height < 3) return new(x,y);
        float h = _bounds.Height;
        float level = Math.Clamp((_bounds.Bottom-y)/h,0,1);
        float knees = Math.Min(level/.43f,1);
        float waist = Math.Clamp((level-.42f)/.58f,0,1);
        float unit = h * (guarding ? .051f : .039f);
        float bend = stage * unit;
        float lean = bend - stagger * unit;
        return new(x + (int)Math.Round(facing * lean * (waist*waist - .28f*knees)),
            y + (int)Math.Round(bend * (.8f*knees + .6f*waist)));
    }

    public Bitmap Render()
    {
        var bitmap = new Bitmap(source.Width,source.Height);
        using var g = Graphics.FromImage(bitmap);
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        for (int y=0;y<source.Height;y++)
        {
            Point start=Map(0,y), end=Map(0,y+1);
            if (end.Y<=start.Y) continue;
            g.DrawImage(source,new Rectangle(start.X,start.Y,source.Width,end.Y-start.Y),
                new Rectangle(0,y,source.Width,1), GraphicsUnit.Pixel);
        }
        return bitmap;
    }
}