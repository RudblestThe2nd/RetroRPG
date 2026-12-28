using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using RetroRpg.Core.World;

namespace RetroRpg.Game;

// Havanın sahne üstündeki hareketi ve küçük simgesi. Yerleşim, kamp ve savaş aynı çizimi kullanır.
// Zar ya da rastgele sayı yoktur, her kare yalnız tick değerinden çıkar.
internal static class WeatherArt
{
    private const string Frames = "assets/final-production-v1/effects/environment/";

    internal static void Draw(Graphics g, UiImages images, Rectangle area, Sky sky, int tick)
    {
        Back(g, area, sky, tick);
        Front(g, images, area, sky, tick);
    }

    // Işığı değiştiren örtü ve uzaktaki bulutlar.
    internal static void Back(Graphics g, Rectangle area, Sky sky, int tick)
    {
        (int Alpha, int Color) veil = sky.Id switch
        {
            "rain" => (60, 0x112339), "downpour" => (104, 0x0e1b2e), "snow" => (34, 0x9fb9d6), "blizzard" => (90, 0xc6d8ea),
            "sandstorm" => (92, 0xb77131), "gale" => (26, 0x2a4660), "fog" => (44, 0xb9c4c8), "heat" => (30, 0xffa030), "ash" => (58, 0x301f24), _ => (0, 0)
        };
        if (veil.Alpha == 0) return;
        var state = g.Save();
        g.SetClip(area, CombineMode.Intersect);
        using (var brush = new SolidBrush(Color.FromArgb(veil.Alpha, Color.FromArgb(veil.Color)))) g.FillRectangle(brush, area);
        if (sky == Sky.Fog) Haze(g, area, 0xd6e0e2, .95f, tick * .5f, 0, 1.5f);
        if (sky == Sky.Sandstorm) Haze(g, area, 0xd99a4a, .95f, tick * 6, 0, 1.4f);
        g.Restore(state);
    }

    // Önden geçen yağış, kum, kar ve ince sis.
    internal static void Front(Graphics g, UiImages images, Rectangle area, Sky sky, int tick)
    {
        var state = g.Save();
        g.SetClip(area, CombineMode.Intersect);
        float k = area.Width / 800f;
        switch (sky.Id)
        {
            case "rain":
                Fall(g, images, area, "rain", tick, 250 * k, .75f, 0, 0);
                break;
            case "downpour":
                Fall(g, images, area, "rain", tick, 250 * k, .85f, 0, 0);
                Fall(g, images, area, "rain", tick + 3, 330 * k, .95f, 97, 41);
                break;
            case "snow":
                Fall(g, images, area, "snow", tick / 2, 270 * k, .95f, 0, 0);
                break;
            case "blizzard":
                Fall(g, images, area, "snow", tick, 230 * k, 1, tick * 9, 0);
                Fall(g, images, area, "snow", tick + 4, 340 * k, 1, tick * 14 + 90, 60);
                Streaks(g, area, k, tick, 46, 0xf4faff, 150, 19, 70);
                break;
            case "sandstorm":
                Haze(g, area, 0xe8b368, .45f, tick * 11, 60, 2.1f);
                Streaks(g, area, k, tick, 95, 0xffd883, 160, 15, 34);
                Streaks(g, area, k, tick + 31, 40, 0x7c4417, 120, 22, 60);
                break;
            case "gale":
                Streaks(g, area, k, tick, 34, 0xdfeef2, 120, 17, 90);
                Leaves(g, area, k, tick);
                break;
            case "fog":
                Haze(g, area, 0xe2eaec, .5f, tick * 1.1f, 70, 2.2f);
                break;
            case "heat":
                Shimmer(g, area, k, tick);
                break;
            case "ash":
                Flakes(g, area, k, tick);
                break;
        }
        g.Restore(state);
    }

    // Sis ve toz bulutu. Kenarları birbirine uyan küçük bir desen büyütülerek kaydırılır.
    private const int HazeSize = 128;
    private static readonly Dictionary<int, Bitmap> Hazes = [];
    private static Bitmap HazeOf(int rgb)
    {
        if (Hazes.TryGetValue(rgb, out var ready)) return ready;
        static double Point(int x, int y, int cells) => (unchecked((uint)(((x % cells + cells) % cells) * 73856093 ^ ((y % cells + cells) % cells) * 19349663 ^ cells * 83492791) * 2654435761u) >> 8) % 1000 / 1000.0;
        static double Noise(double u, double v, int cells)
        {
            u *= cells; v *= cells;
            int x = (int)u, y = (int)v;
            double a = u - x, b = v - y;
            a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b);
            return (Point(x, y, cells) * (1 - a) + Point(x + 1, y, cells) * a) * (1 - b) + (Point(x, y + 1, cells) * (1 - a) + Point(x + 1, y + 1, cells) * a) * b;
        }
        var image = new Bitmap(HazeSize, HazeSize, PixelFormat.Format32bppArgb);
        for (int y = 0; y < HazeSize; y++)
        for (int x = 0; x < HazeSize; x++)
        {
            double u = x / (double)HazeSize, v = y / (double)HazeSize;
            // Yatayda geniş, dikeyde ince kuşaklar. Sekiz basamak piksel çizimine uyar.
            double density = Noise(u, v * 2, 3) * .55 + Noise(u, v * 2, 6) * .3 + Noise(u, v * 2, 12) * .15;
            int alpha = (int)(Math.Clamp((density - .34) * 2.1, 0, 1) * 8) * 21;
            image.SetPixel(x, y, Color.FromArgb(alpha, Color.FromArgb(rgb)));
        }
        return Hazes[rgb] = image;
    }

    private static void Haze(Graphics g, Rectangle area, int rgb, float alpha, float dx, float dy, float zoom)
    {
        using var fade = new ImageAttributes();
        fade.SetColorMatrix(new ColorMatrix { Matrix33 = alpha });
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        float size = area.Width * zoom * .5f;
        float left = area.X - size + (dx * area.Width / 800f % size + size) % size, top = area.Y - (dy * area.Width / 800f % size + size) % size;
        var image = HazeOf(rgb);
        // Kenarlar tam birleşir. Üst üste binen bir piksel saydam sisin içinde çizgi bırakır.
        for (float y = top; y < area.Bottom; y += size)
        for (float x = left; x < area.Right; x += size)
            PaintCache.DrawTile(g, image, Rectangle.FromLTRB((int)MathF.Round(x), (int)MathF.Round(y), (int)MathF.Round(x + size), (int)MathF.Round(y + size)), alpha, fade);
    }

    // Sekiz karelik hazır yağış döngüsünü alanı kaplayacak biçimde döşer.
    private static void Fall(Graphics g, UiImages images, Rectangle area, string kind, int tick, float size, float alpha, float dx, float dy)
    {
        if (images.Get($"{Frames}{kind}/{kind}-{(tick % 8 + 8) % 8:00}-v1.png") is not Image frame) return;
        using var fade = new ImageAttributes();
        fade.SetColorMatrix(new ColorMatrix { Matrix33 = alpha });
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        float left = area.X - size + (dx % size + size) % size, top = area.Y - size + (dy % size + size) % size;
        for (float y = top; y < area.Bottom; y += size)
        for (float x = left; x < area.Right; x += size)
            PaintCache.DrawTile(g, frame, Rectangle.Round(new RectangleF(x, y, size + 1, size + 1)), alpha, fade);
    }

    private static void Streaks(Graphics g, Rectangle area, float k, int tick, int count, int rgb, int alpha, int speed, int length)
    {
        using var brush = new SolidBrush(Color.FromArgb(alpha, Color.FromArgb(rgb)));
        for (int i = 0; i < count; i++)
        {
            int x = (i * 347 + tick * (speed + i % 5)) % 960 - 100, y = (i * 179 + tick * (1 + i % 2)) % 800;
            g.FillRectangle(brush, area.X + x * k, area.Y + y * k * area.Height / area.Width, (length - i % 4 * length / 6) * k, Math.Max(1.5f, 2.5f * k));
        }
    }

    private static void Leaves(Graphics g, Rectangle area, float k, int tick)
    {
        for (int i = 0; i < 16; i++)
        {
            double x = (i * 211 + tick * (13 + i % 4)) % 900 - 50, y = (i * 137 + tick * 2) % 800 + 16 * Math.Sin(tick * .3 + i);
            using var leaf = new SolidBrush(Color.FromArgb(210, i % 3 == 0 ? Color.Goldenrod : i % 3 == 1 ? Color.OliveDrab : Color.Peru));
            g.FillRectangle(leaf, area.X + (float)x * k, area.Y + (float)y * k * area.Height / area.Width, 7 * k, (3 + (tick + i) % 3) * k);
        }
    }

    private static void Shimmer(Graphics g, Rectangle area, float k, int tick)
    {
        using var line = new Pen(Color.FromArgb(58, 255, 236, 176), Math.Max(1.5f, 2 * k));
        for (int i = 0; i < 11; i++)
        {
            var wave = new PointF[14];
            for (int j = 0; j < wave.Length; j++)
                wave[j] = new(area.X + (i * 157 % 700 + j * 11) * k, area.Y + (230 + i * 97 % 520 - tick * 2 % 60 + (float)(4 * Math.Sin(j * .9 + tick * .25 + i))) * k * area.Height / area.Width);
            g.DrawLines(line, wave);
        }
    }

    private static void Flakes(Graphics g, Rectangle area, float k, int tick)
    {
        using var flake = new SolidBrush(Color.FromArgb(165, 186, 166, 152));
        for (int i = 0; i < 110; i++)
            g.FillRectangle(flake, area.X + ((i * 347 + tick * (1 + i % 3)) % 820 - 10) * k, area.Y + (i * 179 + tick * (2 + i % 3)) % 800 * k * area.Height / area.Width, 4 * k, 3 * k);
    }

    // 16 birimlik simge. Harita kartında, savaşta ve rota satırlarında aynı çizim kullanılır.
    internal static void Icon(Graphics g, Rectangle box, Sky sky)
    {
        float u = box.Width / 16f;
        void Dot(int rgb, float x, float y, float w, float h) { using var b = new SolidBrush(Color.FromArgb(255, Color.FromArgb(rgb))); g.FillRectangle(b, box.X + x * u, box.Y + y * u, w * u, h * u); }
        void Cloud(int light, int dark)
        {
            Dot(dark, 2, 5, 12, 4); Dot(dark, 4, 3, 7, 3); Dot(dark, 9, 4, 4, 2);
            Dot(light, 3, 5, 10, 3); Dot(light, 5, 3, 5, 3);
        }
        switch (sky.Id)
        {
            case "rain": case "downpour":
                Cloud(sky.Severe ? 0x8a94a8 : 0xc7d0dc, sky.Severe ? 0x555f74 : 0x8390a4);
                foreach (var (x, y) in sky.Severe ? new[] { (3, 10), (6, 11), (9, 10), (12, 11), (4, 13), (8, 13), (11, 13) } : [(4, 10), (8, 11), (11, 10), (6, 13)])
                { Dot(0x57a8e6, x, y, 1, 2); Dot(0xa9dcff, x, y, 1, 1); }
                break;
            case "snow": case "blizzard":
                Cloud(sky.Severe ? 0x9fb2c9 : 0xd9e4ee, sky.Severe ? 0x687d98 : 0x93a6bb);
                foreach (var (x, y) in sky.Severe ? new[] { (2, 10), (5, 12), (8, 10), (11, 12), (13, 10), (4, 14), (9, 14) } : [(4, 10), (8, 12), (11, 10), (5, 13)]) Dot(0xffffff, x, y, 2, 1.6f);
                if (sky.Severe) { Dot(0xcfe6ff, 0, 11, 4, 1); Dot(0xcfe6ff, 11, 14, 5, 1); }
                break;
            case "fog":
                foreach (var (x, y, w) in new[] { (3, 3, 10), (1, 6, 12), (4, 9, 11), (2, 12, 11) }) { Dot(0x7f8f97, x, y + 1, w, 1); Dot(0xdbe5e8, x, y, w, 1.4f); }
                break;
            case "gale":
                foreach (var (x, y, w) in new[] { (1, 4, 11), (3, 8, 12), (1, 12, 9) }) { Dot(0xd8eef2, x, y, w, 1.5f); Dot(0xd8eef2, x + w - 1, y - 2, 1.5f, 2); }
                break;
            case "sandstorm":
                foreach (var (x, y, w) in new[] { (1, 2, 14), (2, 5, 12), (4, 8, 9), (5, 11, 6), (7, 14, 3) }) { Dot(0x8d4f1d, x, y + 1, w, 1); Dot(0xf0b863, x, y, w, 1.5f); }
                break;
            case "heat": case "clear":
                int core = sky.Slow > 0 ? 0xff8a3c : 0xffd45e, ray = sky.Slow > 0 ? 0xd9481c : 0xe89a2c;
                Dot(ray, 7, 0, 2, 3); Dot(ray, 7, 13, 2, 3); Dot(ray, 0, 7, 3, 2); Dot(ray, 13, 7, 3, 2);
                Dot(ray, 2, 2, 2, 2); Dot(ray, 12, 2, 2, 2); Dot(ray, 2, 12, 2, 2); Dot(ray, 12, 12, 2, 2);
                Dot(core, 5, 4, 6, 8); Dot(core, 4, 5, 8, 6); Dot(0xfff0b8, 6, 5, 3, 3);
                break;
            case "ash":
                Cloud(0x6d5f64, 0x40353b);
                foreach (var (x, y) in new[] { (4, 10), (8, 11), (11, 10), (6, 13), (10, 14) }) Dot(0xc9b6a6, x, y, 1.6f, 1.4f);
                break;
            case "mud":
                Dot(0x5b3a20, 2, 9, 12, 5); Dot(0x82542d, 3, 8, 10, 4); Dot(0xb98a54, 5, 9, 4, 1); Dot(0x6fa9c9, 9, 11, 3, 1);
                break;
        }
    }
}
