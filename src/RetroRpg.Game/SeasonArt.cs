using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game;

// Mevsimin görünüşü. Özgün dosyalar değişmez, renkler bellekte yenilenir. İlkbaharda çayır tazelenir ve çiçek açar,
// yazın otlar kurur, sonbaharda yapraklar döner, kışın bitki ve tarlalar kar tutar.
// Yol, su, taş ve yapılar kendi rengini korur. Böylece harita etiketleri ve tıklama yerleri aynı kalır.
internal static class SeasonArt
{
    private static readonly Dictionary<(string, Climate), Bitmap> Scenes = [];
    private static Season _scenes;
    private const int Tile = 256;
    private static MapCopy? _map;
    // Mevsim haritası. Yalnız kameranın gördüğü kareler boyanır, gezdikçe tamamlanır.
    private sealed record MapCopy(Season Season, Bitmap Image, bool[] Done, Func<int, int, double> Share);

    // Bölgenin o mevsimden aldığı pay. Sıfırsa özgün görsel kullanılır.
    private static double Share(Season season, Climate climate) => (season, climate) switch
    {
        (Season.Spring, Climate.Plains) => 1, (Season.Spring, Climate.Wetland) => .75, (Season.Spring, Climate.Pines) => .5,
        (Season.Spring, Climate.None or Climate.Coast) => .4,
        (Season.Summer, Climate.Plains) => 1, (Season.Summer, Climate.Wetland) => .55, (Season.Summer, Climate.Pines) => .4,
        (Season.Summer, Climate.None or Climate.Coast) => .4,
        (Season.Autumn, Climate.Plains) => .8, (Season.Autumn, Climate.Wetland) => .9, (Season.Autumn, Climate.Pines) => .4,
        (Season.Autumn, Climate.None) => .5, (Season.Autumn, Climate.Coast) => .12,
        (Season.Winter, Climate.Plains) => .85, (Season.Winter, Climate.Pines or Climate.North) => 1, (Season.Winter, Climate.Wetland) => .5,
        (Season.Winter, Climate.None) => .45,
        _ => 0
    };

    // Yerleşim, savaş ve kamp arka planı.
    internal static Image? Scene(UiImages images, string path, Season season, Climate climate)
    {
        Image? plain = images.Get(path);
        double share = Share(season, climate);
        if (share == 0 || plain is not Bitmap source) return plain;
        // Bellekte yalnız içinde bulunulan mevsimin sahneleri durur.
        if (_scenes != season)
        {
            foreach (var old in Scenes.Values) old.Dispose();
            Scenes.Clear();
            _scenes = season;
        }
        if (Scenes.TryGetValue((path, climate), out var ready)) return ready;
        var scene = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        Paint(source, scene, new(0, 0, source.Width, source.Height), season, 11, (_, _) => share);
        return Scenes[(path, climate)] = scene;
    }

    // Yol arka planları ve yerleşim meydanları dışarıdadır. Odalar ve yer altı mevsimden etkilenmez.
    internal static Image? Place(UiImages images, string path, GameSession session)
    {
        bool outside = path.EndsWith("-square.png", StringComparison.Ordinal) || path.Contains("combat-background", StringComparison.Ordinal);
        bool sheltered = session.Map.Get(session.CurrentHex)?.Biome is Biome.Underground or Biome.Corrupted;
        return outside && !sheltered ? Scene(images, path, session.Weather.Now, WorldWeather.ClimateOf(session.CurrentHex)) : images.Get(path);
    }

    // Dünya haritası büyüktür. Yalnız içinde bulunulan mevsimin kopyası tutulur ve görünen yer (piksel) boyanır.
    internal static Bitmap Map(Bitmap map, Season season, RectangleF view)
    {
        int wide = (map.Width + Tile - 1) / Tile, tall = (map.Height + Tile - 1) / Tile;
        if (_map?.Season != season)
        {
            // Aynı büyüklükteki tuval yeni mevsimde de kullanılır, yalnız kareler yeniden boyanır.
            bool same = _map is { } old && old.Image.Width == map.Width && old.Image.Height == map.Height;
            if (!same) _map?.Image.Dispose();
            _map = new(season, same ? _map!.Image : new Bitmap(map.Width, map.Height, PixelFormat.Format32bppArgb), new bool[wide * tall], MapShare(map, season));
        }
        var copy = _map!;
        // Bir piksel fazlası da boyanır, ölçekleme komşu piksele bakar.
        int left = Math.Clamp((int)view.Left / Tile, 0, wide - 1), right = Math.Clamp((int)(view.Right + 2) / Tile, 0, wide - 1);
        int top = Math.Clamp((int)view.Top / Tile, 0, tall - 1), bottom = Math.Clamp((int)(view.Bottom + 2) / Tile, 0, tall - 1);
        for (int row = top; row <= bottom; row++)
        for (int column = left; column <= right; column++)
        {
            if (copy.Done[row * wide + column]) continue;
            // Yan yana boş kareler tek seferde boyanır.
            int end = column;
            while (end < right && !copy.Done[row * wide + end + 1]) end++;
            for (int i = column; i <= end; i++) copy.Done[row * wide + i] = true;
            Paint(map, copy.Image, Rectangle.Intersect(new(column * Tile, row * Tile, (end - column + 1) * Tile, Tile), new(0, 0, map.Width, map.Height)), season, 9, copy.Share);
            column = end;
        }
        return copy.Image;
    }

    // Tuvali ve ilk kareyi arka planda hazırlar. Harita o sırada başka yerde kullanılmamalıdır.
    internal static void Warm(Bitmap map) => Map(map, Season.Spring, new(0, 0, 8, 8));

    private static Func<int, int, double> MapShare(Bitmap map, Season season)
    {
        const int cell = 8;
        int columns = 1672 / cell + 1, rows = 941 / cell + 1;
        var shares = new double[columns * rows];
        for (int i = 0; i < shares.Length; i++) shares[i] = Share(season, WorldWeather.ClimateNear(i % columns * cell + cell / 2, i / columns * cell + cell / 2));
        // Bölge sınırında kar ve yaprak yumuşakça azalır: önce komşu hücrelerin ortalaması, sonra aradaki geçiş.
        var soft = new double[shares.Length];
        for (int i = 0; i < soft.Length; i++)
        {
            double sum = 0;
            for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                sum += shares[Math.Clamp(i / columns + dy, 0, rows - 1) * columns + Math.Clamp(i % columns + dx, 0, columns - 1)];
            soft[i] = sum / 25;
        }
        double sx = 1672.0 / map.Width / cell, sy = 941.0 / map.Height / cell;
        double ShareAt(int x, int y)
        {
            double u = Math.Clamp(x * sx - .5, 0, columns - 1.001), v = Math.Clamp(y * sy - .5, 0, rows - 1.001);
            int column = (int)u, row = (int)v, at = row * columns + column;
            u -= column; v -= row;
            return (soft[at] * (1 - u) + soft[at + 1] * u) * (1 - v) + (soft[at + columns] * (1 - u) + soft[at + columns + 1] * u) * v;
        }
        return ShareAt;
    }

    private static int Hash(int x, int y) => (int)(unchecked((uint)(x * 73856093 ^ y * 19349663) * 2654435761u) >> 8);

    private static void Paint(Bitmap source, Bitmap result, Rectangle area, Season season, int cluster, Func<int, int, double> share)
    {
        var from = source.LockBits(area, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var to = result.LockBits(area, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        Parallel.For(0, area.Height, () => new int[area.Width], (line, _, row) =>
        {
            Marshal.Copy(from.Scan0 + line * from.Stride, row, 0, area.Width);
            int y = area.Y + line;
            for (int i = 0; i < area.Width; i++)
            {
                int x = area.X + i;
                double part = share(x, y);
                if (part <= 0) continue;
                row[i] = season switch
                {
                    Season.Spring => Spring(row[i], part, x, y, cluster),
                    Season.Summer => Summer(row[i], part),
                    Season.Autumn => Autumn(row[i], part, Hash(x / cluster, y / cluster)),
                    _ => Winter(row[i], part)
                };
            }
            Marshal.Copy(row, 0, to.Scan0 + line * to.Stride, area.Width);
            return row;
        }, _ => { });
        source.UnlockBits(from);
        result.UnlockBits(to);
    }

    private static double Light(int r, int g, int b) => .3 * r + .59 * g + .11 * b;
    private static bool Leafy(int r, int g, int b) => g >= r * .92 && g > b * 1.12;

    private static int Mix(int color, double r, double g, double b, double amount)
    {
        int Part(int old, double now) => (int)Math.Clamp(old + (now - old) * amount, 0, 255);
        return color & unchecked((int)0xff000000) | Part(color >> 16 & 255, r) << 16 | Part(color >> 8 & 255, g) << 8 | Part(color & 255, b);
    }

    // Kar bitkinin aydınlık yüzüne oturur, gölgeler koyu kalır. Toprak yol yalnız hafifçe ağarır.
    // Sarı tarlalar ovadadır. Kuzeyin (pay 1) altın kubbeleri ve kule çatıları rengini korur.
    private static int Winter(int color, double part)
    {
        int r = color >> 16 & 255, g = color >> 8 & 255, b = color & 255;
        double light = Light(r, g, b);
        double amount = Leafy(r, g, b) ? Math.Clamp((light - 24) / 62, .12, .94)
            : r > g && g > b * 1.45 && light > 105 ? part < .9 ? .72 : 0
            : r > b + 22 && light > 118 ? .24 : 0;
        return amount == 0 ? color : Mix(color, light * .66 + 92, light * .68 + 99, light * .66 + 116, amount * part);
    }

    // Çayır tazelenir. Aydınlık otların arasına beyaz, sarı ve pembe küçük çiçekler serpilir.
    private static readonly (int R, int G, int B)[] Petals = [(250, 246, 236), (255, 222, 84), (246, 156, 190), (250, 246, 236), (196, 160, 236)];
    private static int Spring(int color, double part, int x, int y, int cluster)
    {
        int r = color >> 16 & 255, g = color >> 8 & 255, b = color & 255;
        if (!Leafy(r, g, b)) return color;
        double light = Light(r, g, b);
        int cell = cluster + 3, seed = Hash(x / cell, y / cell);
        // Çiçek beş piksellik küçük bir yıldızdır. Tarla gibi değil, renk renk öbekler hâlinde açar.
        int wide = cell * 9, patch = Hash(x / wide + 71, y / wide);
        // Öbeğin ortası sık, kenarı seyrektir. Böylece yuvarlak ve doğal durur.
        double ox = x / cell * cell % wide - wide * (.3 + patch / 11 % 5 * .1), oy = y / cell * cell % wide - wide * (.3 + patch / 97 % 5 * .1);
        double near = 1 - Math.Sqrt(ox * ox + oy * oy) / (wide * .48);
        if (light > 92 && near > 0 && patch % 5 != 0 && seed % 100 < (8 + 72 * near) * part)
        {
            int dx = Math.Abs(x % cell - 2 - seed / 100 % (cell - 4)), dy = Math.Abs(y % cell - 2 - seed / 1300 % (cell - 4));
            if (dx + dy <= 2)
            {
                var petal = dx + dy == 0 ? (R: 236, G: 168, B: 40) : Petals[(patch / 7 + seed / 7 % 2) % Petals.Length];
                return Mix(color, petal.R, petal.G, petal.B, .95);
            }
        }
        return Mix(color, r * .90, g * 1.07 + 4, b * 1.02 + 3, .8 * part);
    }

    // Otlar saman rengine döner, ağaçlar biraz koyulaşır.
    private static int Summer(int color, double part)
    {
        int r = color >> 16 & 255, g = color >> 8 & 255, b = color & 255;
        if (!Leafy(r, g, b)) return color;
        double light = Light(r, g, b);
        return light > 96 ? Mix(color, light * 1.24 + 22, light * 1.02 + 6, light * .42 + 6, .62 * part)
            : Mix(color, r * 1.12 + 5, g * .94, b * .78, .7 * part);
    }

    // Yapraklar kümeler hâlinde altın, turuncu ve kızıla döner. Mavimsi koyu çamlar yeşil kalır.
    private static int Autumn(int color, double part, int leaf)
    {
        int r = color >> 16 & 255, g = color >> 8 & 255, b = color & 255;
        if (!Leafy(r, g, b)) return color;
        double light = Light(r, g, b), amount = part * (.62 + leaf % 7 * .05) * (b > r * .92 ? .25 : 1);
        // Düz çayır tek tonda sararır, yalnız ağaçlar kümelenir.
        return (light > 104 ? 3 : leaf / 7 % 5) switch
        {
            0 => Mix(color, light * 1.32 + 24, light * .60 + 8, light * .22, amount),
            1 => Mix(color, light * 1.12 + 30, light * .44 + 6, light * .24, amount),
            2 => Mix(color, light * 1.10 + 12, light * .92, light * .32, amount),
            _ => Mix(color, light * 1.34 + 20, light * .88 + 4, light * .26, amount)
        };
    }
}
