using RetroRpg.Core.Game;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

// Kökiskele kararının yerleşimlerdeki izi. Ölçüler 512 × 448 plan çizimine göredir.
internal static class RootsArt
{
    private const string Tents = "assets/final-production-v6/settlements/greenford/";
    private static Bitmap? _burnt;
    // Oyma evlerin olduğu sol üst köşe. Meydandaki evler ve köprüler dışarıda.
    private static readonly PointF[] Quarter =
        new PointF[] { new(-9,-9), new(150,-9), new(172,40), new(158,92), new(157,150), new(150,176), new(78,212), new(-9,196) };

    internal static void Draw(Graphics g, UiImages images, SettlementPlan plan, GameSession session, int tick)
    {
        if (plan == SettlementDrawings.RootsCamp)
        {
            UiTheme.DrawImage(g, images.Get(Tents + "tent.png"), new(28, 236, 154, 130));
            UiTheme.DrawImage(g, images.Get(Tents + "tent2.png"), new(196, 224, 122, 117));
            UiTheme.DrawImage(g, images.Get(Tents + "tent.png"), new(338, 238, 152, 128));
            if (WorldMapArt.Boat(images) is { } boat) UiTheme.DrawImage(g, boat, new(226, 180 + (int)(1.6 * Math.Sin(tick * .07)), 62, 39));
            Box(g, 0x2e1c18, 428, 108, 54, 27);
            Box(g, 0xb47a42, 430, 110, 50, 23);
            Box(g, 0x573522, 436, 119, 38, 3);
            Box(g, 0x2e1c18, 453, 86, 3, 22);
        }
        else if (session.World.ForestBurned && Burnt(images) is { } burnt)
        {
            UiTheme.DrawImage(g, burnt, new(0, 0, 176, 216));
            for (int i = 0; i < 9; i++)
            {
                int y = 150 - (tick + i * 29) % 140;
                Box(g, i % 3 == 0 ? 0xe06a28 : 0x4b4144, 24 + i * 13 + (int)(4 * Math.Sin(tick * .05 + i)), y, 2, 2, 60 + y);
            }
        }
        else if (session.World.GroveSilent)
            UiTheme.DrawImage(g, images.Get("assets/final-production-v1/scenes/props/signpost-prop-v1.png"), new(196, 122, 44, 44));
    }

    private static Bitmap? Burnt(UiImages images)
    {
        if (_burnt != null) return _burnt;
        if (images.Get("assets/final-production-v6/settlements/roots.png") is not Bitmap source) return null;
        float scale = source.Width / 512f;
        var result = new Bitmap((int)(176 * scale), (int)(216 * scale));
        for (int y = 0; y < result.Height; y++)
        for (int x = 0; x < result.Width; x++)
        {
            if (!WorldMapArt.Inside(Quarter, x / scale, y / scale)) continue;
            var c = source.GetPixel(x, y);
            double light = (c.R + c.G + c.B) / 3.0;
            // Koyu zemin zaten siyah. Boyanırsa mahallenin sınırı düz bir çizgi olur.
            if (light < 30) continue;
            // Mor çatı da yanar. Su yalnız koyulaşır.
            int color = c.B > c.R + 18 && c.G > c.R ? WorldMapArt.Char(x, y, c.R, c.G, c.B)
                : c.R > 200 && c.G > 120 ? unchecked((int)0xff2a1c1b)
                : WorldMapArt.Char(x, y, (int)(light * 1.1), (int)(light * 1.15), (int)(light * .6));
            if (color != 0) result.SetPixel(x, y, Color.FromArgb(color));
        }
        return _burnt = result;
    }

    // Kızılburç sahnesinde metnin söylediği çadırlar ya da ilanlar avluda görünür.
    internal static void Scene(Graphics g, UiImages images, string id)
    {
        if (id == "kok-exiles")
        {
            UiTheme.DrawImage(g, images.Get(Tents + "tent.png"), new(210, 262, 210, 176));
            UiTheme.DrawImage(g, images.Get(Tents + "tent2.png"), new(425, 300, 200, 192));
        }
        if (id != "kok-notices") return;
        Box(g, 0x2f1d19, 262, 250, 276, 150);
        Box(g, 0x8a5b36, 268, 256, 264, 138);
        Box(g, 0x2f1d19, 280, 400, 14, 62);
        Box(g, 0x2f1d19, 506, 400, 14, 62);
        for (int i = 0; i < 14; i++)
        {
            int x = 277 + i % 7 * 36, y = 266 + i / 7 * 64 + i * 5 % 7;
            Box(g, i % 3 == 0 ? 0xe9d9ab : 0xd8c08a, x, y, 29, 48);
            for (int line = 0; line < 4; line++) Box(g, 0x6b5136, x + 5, y + 14 + line * 7, 19 - line * 3 % 7, 2);
            Box(g, 0x8d2a22, x + 13, y + 3, 4, 4);
        }
    }

    internal static void Exiles(Graphics g, UiImages images)
    {
        UiTheme.DrawImage(g, images.Get(Tents + "tent.png"), new(196, 224, 42, 35));
        UiTheme.DrawImage(g, images.Get(Tents + "tent2.png"), new(236, 236, 42, 40));
    }

    internal static void Notices(Graphics g)
    {
        Box(g, 0x2f1d19, 212, 236, 40, 23);
        Box(g, 0x8a5b36, 213, 237, 38, 21);
        for (int i = 0; i < 8; i++) Box(g, i % 3 == 0 ? 0xe9d9ab : 0xd8c08a, 215 + i % 4 * 9, 239 + i / 4 * 9, 7, 8);
        Box(g, 0x2f1d19, 215, 259, 3, 9);
        Box(g, 0x2f1d19, 246, 259, 3, 9);
    }
}
