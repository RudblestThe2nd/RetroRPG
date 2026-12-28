using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RetroRpg.Game;

internal static class CombatOutfit
{
    internal const string Front = "assets/final-production-v6/equipment/wearables/story/fatebreaker/south/fatebreaker-story-layer-south-idle-v1.png";
    internal const string Side = "assets/final-production-v6/equipment/wearables/story/fatebreaker/east/fatebreaker-combat.png";

    // Locate the torso on this actual atlas frame, including short races and crouched poses.
    public static Bitmap Wear(Bitmap body, Image plate)
    {
        var result = new Bitmap(body);
        var bounds = Silhouette(body);
        if (bounds.IsEmpty) return result;
        int shoulderY = bounds.Top + bounds.Height*24/100;
        int hipY = bounds.Top + bounds.Height*57/100;
        (int shoulder, int chestWidth) = BodyRow(body, shoulderY + bounds.Height/14, bounds);
        (int hip, _) = BodyRow(body, hipY, bounds);
        int width = Math.Clamp(chestWidth + bounds.Height/20, Math.Max(1,bounds.Height/5), Math.Max(1,bounds.Height*36/100));
        hip = Math.Clamp(hip,shoulder-width/2,shoulder+width/2);
        Point[] corners = [new(shoulder-width/2,shoulderY),new(shoulder+width/2,shoulderY),new(hip-width/2,hipY)];
        using var overlay = new Bitmap(body.Width,body.Height,PixelFormat.Format32bppArgb);
        using (Graphics g = Graphics.FromImage(overlay))
        {
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(plate,corners);
        }
        // Keep the outline and raised bare hands/forearms in front of the cuirass.
        for (int y=shoulderY; y<hipY; y++)
        for (int x=Math.Max(0,Math.Min(shoulder,hip)-width/2); x<Math.Min(body.Width,Math.Max(shoulder,hip)+width/2+1); x++)
        {
            Color pixel = overlay.GetPixel(x,y), basePixel = body.GetPixel(x,y);
            if (pixel.A < 96 || basePixel.A < 96) continue;
            bool skin = basePixel.R > 150 && basePixel.G > 82 && basePixel.R > basePixel.G*1.16 && basePixel.G > basePixel.B*1.18;
            if (x > shoulder + width/5 && y > shoulderY+width/4 && skin) continue;
            result.SetPixel(x,y,pixel);
        }
        return result;
    }

    internal static Rectangle Silhouette(Bitmap image)
    {
        int left=image.Width, right=-1, top=image.Height, bottom=-1;
        for (int y=0;y<image.Height;y+=2)
        {
            int count=0, first=image.Width,last=-1;
            for (int x=0;x<image.Width;x+=2) if (image.GetPixel(x,y).A>=150)
            { count++; first=Math.Min(first,x);last=x; }
            if (count < 4) continue;
            left=Math.Min(left,first);right=Math.Max(right,last);top=Math.Min(top,y);bottom=y;
        }
        return right<left ? Rectangle.Empty : Rectangle.FromLTRB(left,top,right+1,bottom+1);
    }

    private static (int Center,int Width) BodyRow(Bitmap image,int y,Rectangle bounds)
    {
        int longest=0,center=bounds.Left+bounds.Width/2,run=0;
        for (int x=bounds.Left;x<bounds.Right;x++)
        {
            run=image.GetPixel(x,y).A>=120 ? run+1 : 0;
            if (run>longest) { longest=run; center=x-run/2; }
        }
        return (center,longest);
    }
}
