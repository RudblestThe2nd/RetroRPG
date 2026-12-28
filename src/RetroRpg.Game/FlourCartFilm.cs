using System.Drawing.Drawing2D;
using RetroRpg.Core.Story;

namespace RetroRpg.Game;

internal static class FlourCartFilm
{
    public const int LastTick = 32;

    public static void Draw(Graphics g, UiImages images, StoryScene scene, int tick)
    {
        var viewport = new Rectangle(0,0,800,540);
        var state = g.Save();
        g.SetClip(viewport);
        float progress = Math.Clamp(tick/(float)LastTick,0,1);
        int zoom = (int)Math.Round(11*progress);
        int frame = Math.Min(3,tick/8);
        DrawCell(g, images.Get(scene.ImagePath!), frame, Rectangle.Inflate(viewport,zoom,zoom));
        if (scene.MovingCart)
        {
            // The coach slows to a halt as the captain raises his hand.
            float travel = Math.Min(tick/26f,1);
            bool bridge = scene.ImagePath!.EndsWith("/bridge.png",StringComparison.Ordinal);
            int width = bridge ? 465 : 504;
            int height = bridge ? 404 : 436;
            int feet = bridge ? 380 : 502;
            int x = (int)Math.Round(22 - (width+22)*(1-travel)*(1-travel));
            using var shadow = new SolidBrush(Color.FromArgb(95, 26, 13, 14));
            g.FillEllipse(shadow, x+12, feet-15, width-40, 18);
            DrawWagon(g,images,tick < 26 ? tick/2%4 : 0,new(x,feet-height*74/100,width,height));
        }
        g.Restore(state);
    }

    public static void DrawWagon(Graphics g, UiImages images, int frame, Rectangle target) =>
        DrawCell(g, images.Get($"{FlourCartQuest.FilmFolder}/wagon.png"),frame,target);

    public static void DrawCell(Graphics g, Image? sheet, int frame, Rectangle target)
    {
        if (sheet is null) { UiTheme.DrawMissingBox(g,target); return; }
        int width=sheet.Width/2, height=sheet.Height/2;
        var source = new Rectangle(frame%2*width,frame/2*height,width,height);
        source.Inflate(-2,-2);
        var state=g.Save();
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(sheet,target,source,GraphicsUnit.Pixel);
        g.Restore(state);
    }
}
