using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kararların harita üzerindeki izi. Özgün harita dosyası değişmez. Her iz bir kez hazırlanıp ayrı katman olarak çizilir.
// Buradaki ölçüler 1672 × 941 harita taslağına göredir.
internal static class WorldMapArt
{
    private const float DraftWidth = 1672, DraftHeight = 941;
    private const string Tents = "assets/final-production-v6/settlements/greenford/";
    private const string Sign = "assets/final-production-v1/scenes/props/signpost-prop-v1.png";
    // Karar sahnesi önceyi ve sonrayı aynı kadrajla gösterir.
    internal static readonly RectangleF RootsView = new(30, 690, 364, 246);
    private sealed record Layer(Bitmap Image, RectangleF Area);
    private static readonly Dictionary<string, Layer> Layers = [];
    private static Bitmap? _boat;

    private static Image? Base(UiImages images) =>
        images.Get(MapFile, overlay: TrailFile) ?? images.Get("maps/hex/world-map-continent.png");
    private const string MapFile = "maps/hex/world-map-continent-hd.png", TrailFile = "maps/hex/trail-surfaces.png";
    // Menüdeyken haritayı, yol ağını ve bölge sınırlarını hazırlar. İlk açılış ekranı bekletmez.
    internal static void Preload(UiImages images)
    {
        images.Preload(MapFile, TrailFile, SeasonArt.Warm);
        Task.Run(() =>
        {
            var map = new HexMap();
            foreach (var hex in map.Tiles.Keys) WorldWeather.ClimateOf(hex);
            // İlk rota hesabı, kod derlenirken yavaş çalışır. Oyuncu tıklamadan önce bir kez denenir.
            RoadNetwork.World.FindPath(RoadNetwork.World.Stop(StoryCatalog.Greenford), RoadNetwork.World.Stop(StoryCatalog.Redburg), map);
        });
    }

    internal static RectangleF ToDraft(RectangleF game) => new(game.X * DraftWidth / RoadNetwork.Width, game.Y * DraftHeight / RoadNetwork.Height,
        game.Width * DraftWidth / RoadNetwork.Width, game.Height * DraftHeight / RoadNetwork.Height);
    private static PointF Node(int id) => new(RoadNetwork.World[id].X * DraftWidth / RoadNetwork.Width, RoadNetwork.World[id].Y * DraftHeight / RoadNetwork.Height);
    private static IEnumerable<PointF> Section(RoadSection section) =>
        Enumerable.Range(0, RoadNetwork.World.Count).Where(i => RoadNetwork.World.Section(i) == section).Select(Node);
    private static IEnumerable<PointF> Route(RoadSection section) => RoadNetwork.World.Route(section).Select(Node);

    internal static void Draw(Graphics g, UiImages images, GameSession session, RectangleF view, Rectangle target, string preview = "")
    {
        if (Base(images) is not Bitmap map) return;
        var state = g.Save();
        g.SetClip(target, CombineMode.Intersect);
        float sx = map.Width / DraftWidth, sy = map.Height / DraftHeight;
        var source = new RectangleF(view.X * sx, view.Y * sy, view.Width * sx, view.Height * sy);
        // İzler özgün haritadan hazırlanır, mevsim yalnız alttaki haritayı değiştirir. Yanan orman kışın da yanık kalır.
        DrawScaled(g, SeasonArt.Map(map, session.Weather.Now, source), source, target);
        g.InterpolationMode = InterpolationMode.Bilinear;
        // Harita opak kopyalanır, izler ise saydam yerlerinde haritayı göstermeli.
        g.CompositingMode = CompositingMode.SourceOver;
        float zx = target.Width / view.Width, zy = target.Height / view.Height;
        foreach (var layer in Active(images, map, session, preview))
        {
            if (!layer.Area.IntersectsWith(view)) continue;
            var box = new RectangleF(target.X + (layer.Area.X - view.X) * zx, target.Y + (layer.Area.Y - view.Y) * zy, layer.Area.Width * zx, layer.Area.Height * zy);
            g.DrawImage(layer.Image, box, new RectangleF(0, 0, layer.Image.Width, layer.Image.Height), GraphicsUnit.Pixel);
        }
        g.Restore(state);
    }

    private static Bitmap? _view;
    // Görünen parçayı çekirdeklere bölerek yumuşak ölçekler. Yürürken her karede çizildiği için hızlı olmalı.
    private static void DrawScaled(Graphics g, Bitmap map, RectangleF source, Rectangle target)
    {
        int width = target.Width, height = target.Height;
        if (width <= 0 || height <= 0) return;
        if (_view?.Width != width || _view.Height != height)
        {
            _view?.Dispose();
            _view = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
        }
        // Her hedef sütun için soldaki kaynak sütun ve sağdakinin 256 üzerinden payı.
        var columns = new int[width];
        var shares = new int[width];
        for (int x = 0; x < width; x++)
        {
            float at = Math.Clamp(source.X + (x + .5f) * source.Width / width - .5f, 0, map.Width - 1.01f);
            columns[x] = (int)at;
            shares[x] = (int)((at - columns[x]) * 256);
        }
        // Bitmap özellikleri başka çekirdekten okunamaz, ölçü önceden alınır.
        int first = columns[0], span = columns[^1] + 2 - first, last = map.Height;
        var from = map.LockBits(new(0, 0, map.Width, map.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var to = _view.LockBits(new(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
        Parallel.For(0, height, () => (Upper: new int[span], Lower: new int[span], Row: new int[width]), (y, _, line) =>
        {
            float at = Math.Clamp(source.Y + (y + .5f) * source.Height / height - .5f, 0, last - 1.01f);
            int top = (int)at, down = (int)((at - top) * 256);
            Marshal.Copy(from.Scan0 + top * from.Stride + first * 4, line.Upper, 0, span);
            Marshal.Copy(from.Scan0 + (top + 1) * from.Stride + first * 4, line.Lower, 0, span);
            for (int x = 0; x < width; x++)
            {
                int i = columns[x] - first, right = shares[x];
                line.Row[x] = Blend(Blend(line.Upper[i], line.Upper[i + 1], right), Blend(line.Lower[i], line.Lower[i + 1], right), down);
            }
            Marshal.Copy(line.Row, 0, to.Scan0 + y * to.Stride, width);
            return line;
        }, _ => { });
        map.UnlockBits(from);
        _view.UnlockBits(to);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.DrawImage(_view, target, 0, 0, width, height, GraphicsUnit.Pixel);
    }

    // İki opak rengin karışımı. Kırmızı ile mavi tek çarpmada işlenir.
    private static int Blend(int a, int b, int share)
    {
        uint rb = (uint)(((a & 0xff00ff) * (256 - share) + (b & 0xff00ff) * share) >>> 8) & 0xff00ff;
        uint green = (uint)(((a & 0xff00) * (256 - share) + (b & 0xff00) * share) >>> 8) & 0xff00;
        return unchecked((int)(0xff000000 | rb | green));
    }

    private static IEnumerable<Layer> Active(UiImages images, Bitmap map, GameSession s, string preview)
    {
        var world = s.World;
        var roads = s.Map.Roads;
        if (world.ForestBurned) yield return Get("burn", new(38, 735, 330, 180), map, Burn);
        if (world.ForestBurned) yield return Get("supply", new(158, 865, 227, 48), map, (g, _) => Boats(g, map));
        if (world.RootsMoved) yield return Get("wall", new(55, 795, 180, 136), map, (g, crop) => Wall(g, map));
        if (world.RootsMoved) yield return Get("camp", new(330, 868, 75, 60), map, (g, _) => Camp(g, images));
        if (world.GroveSilent) yield return Get("signs", new(95, 735, 80, 110), map, (g, _) => Signs(g, images));
        if (world.FamiliesAtRedburg) yield return Get("exiles", new(858, 408, 44, 30), map, (g, _) => Exiles(g, images));
        if (roads.IsClosed(RoadSection.AshRoad)) yield return Get("lava", new(505, 60, 50, 70), map, (g, _) => Lava(g));
        if (!roads.IsClosed(RoadSection.TitanBridge)) yield return Get("titan", new(594, 68, 60, 50), map, (g, _) => Stones(g, RoadSection.TitanBridge, 0x68636d, 0xa29ba2));
        if (!roads.IsClosed(RoadSection.VeyraRoad)) yield return Get("veyra", new(40, 644, 92, 54), map, (g, _) => Stones(g, RoadSection.VeyraRoad, 0x52665d, 0x9caf9c));
        // Öğrenilen gizli yerlerin izi: karda ayak izi, külde basamak, suda taş.
        foreach (var (section, dark, light) in Trails)
            if (!roads.IsClosed(section)) yield return Get("trail:" + section, Around(section), map, (g, _) => Stones(g, section, dark, light));
        if (world.Closure(RoadSection.WinterGate) is { } gate)
        {
            if (gate.Reason.StartsWith("Kış")) yield return Get("snow", new(1482, 110, 100, 55), map, (g, _) => Snow(g));
            yield return Get("gate", new(1500, 110, 32, 26), map, (g, _) => Gate(g));
        }
        if (world.FordRepaired is bool repaired)
            yield return Get("ford:" + repaired, new(244, 385, 44, 32), map, (g, _) => Ford(g, repaired));
        foreach (var weak in WorldWeather.Weak)
            if (roads.IsClosed(weak.Section)) yield return Get("weather:" + weak.Section, Around(weak.Section), map, (g, _) => Drift(g, weak));
        if (!roads.IsClosed(RoadSection.FrozenFall))
        {
            bool thin = s.Weather.IceHours <= ThinIce;
            yield return Get("ice:" + thin, Around(RoadSection.FrozenFall), map, (g, _) => Ice(g, thin));
        }
        if (preview != "") yield return Get("preview:" + preview, new(38, 735, 356, 195), map, (g, _) => Preview(g, preview));
    }

    private static readonly (RoadSection Section, int Dark, int Light)[] Trails =
        [(RoadSection.CaveTrail, 0x5b6f86, 0xeef6fb), (RoadSection.PeakTrail, 0x5a7390, 0xf4fbff), (RoadSection.CraterTrail, 0x3a2226, 0xf08a48), (RoadSection.GroveTrail, 0x3f5a3a, 0xb9d58a)];

    private static Layer Get(string key, RectangleF area, Bitmap map, Action<Graphics, Bitmap> paint)
    {
        if (Layers.TryGetValue(key, out var ready)) return ready;
        float sx = map.Width / DraftWidth, sy = map.Height / DraftHeight;
        var source = Rectangle.Round(new RectangleF(area.X * sx, area.Y * sy, area.Width * sx, area.Height * sy));
        var image = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
        using var g = Graphics.FromImage(image);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.ScaleTransform(sx, sy);
        g.TranslateTransform(-area.X, -area.Y);
        paint(g, map);
        return Layers[key] = new(image, area);
    }

    private static int Hash(int x, int y) => (int)(unchecked((uint)(x * 73856093 ^ y * 19349663) * 2654435761u) >> 8);

    // Pikselleri tek geçişte dönüştür. rule, taslaktaki yeri ve rengi alır, 0 dönerse piksel boş kalır.
    private static Bitmap Recolor(Bitmap map, RectangleF area, Func<float, float, int, int, int, int> rule)
    {
        float sx = map.Width / DraftWidth, sy = map.Height / DraftHeight;
        var box = Rectangle.Intersect(new(0, 0, map.Width, map.Height), Rectangle.Round(new RectangleF(area.X * sx, area.Y * sy, area.Width * sx, area.Height * sy)));
        var source = map.LockBits(box, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var pixels = new int[box.Width * box.Height];
        for (int y = 0; y < box.Height; y++) Marshal.Copy(source.Scan0 + y * source.Stride, pixels, y * box.Width, box.Width);
        map.UnlockBits(source);
        for (int i = 0; i < pixels.Length; i++)
        {
            int c = pixels[i];
            pixels[i] = rule((box.X + i % box.Width) / sx, (box.Y + i / box.Width) / sy, c >> 16 & 255, c >> 8 & 255, c & 255);
        }
        var result = new Bitmap(box.Width, box.Height, PixelFormat.Format32bppArgb);
        var data = result.LockBits(new(0, 0, box.Width, box.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        for (int y = 0; y < box.Height; y++) Marshal.Copy(pixels, y * box.Width, data.Scan0 + y * data.Stride, box.Width);
        result.UnlockBits(data);
        return result;
    }

    private static int Rgb(double r, double g, double b) => unchecked((int)0xff000000) | (int)r << 16 | (int)g << 8 | (int)b;

    // Alt kuşak. Köy evleri, iskeleler ve gri harabeler dışarıda kalır.
    private static readonly PointF[] Belt = new (int X, int Y)[]
    {
        (-8,215),(90,215),(250,110),(420,50),(640,60),(800,100),(890,165),(910,235),(1080,300),(1120,420),(1090,480),(1190,640),
        (430,640),(430,585),(590,470),(590,420),(440,415),(430,380),(350,380),(205,385),(200,420),(100,480),(100,545),(150,640),(-8,690)
    }.Select(p => new PointF(40 + p.X / 3.684f, 725 + p.Y / 3.684f)).ToArray();

    internal static bool Inside(PointF[] shape, float x, float y)
    {
        bool inside = false;
        for (int i = 0, j = shape.Length - 1; i < shape.Length; j = i++)
            if (shape[i].Y > y != shape[j].Y > y && x < (shape[j].X - shape[i].X) * (y - shape[i].Y) / (shape[j].Y - shape[i].Y) + shape[i].X) inside = !inside;
        return inside;
    }

    // Yaprak, gövde ve su ayrı kararır. Seçilen piksellerin yeri sabittir, kamera kayınca kor yer değiştirmez.
    internal static int Char(int x, int y, int r, int g, int b)
    {
        double light = (r + g + b) / 3.0;
        if (g > b + 22 && g * 1.06 > r)
            return Hash(x / 3, y / 3) % 113 == 0 ? Rgb(218, 91, 31) : Rgb(17 + light * .31, 15 + light * .25, 16 + light * .24);
        if (r > b + 24) return Rgb(14 + light * .36, 11 + light * .28, 13 + light * .25);
        return b > r + 18 ? Rgb(r * .72 + 10, g * .62, b * .64) : 0;
    }

    private static void Burn(Graphics g, Bitmap map)
    {
        var area = new RectangleF(38, 735, 330, 180);
        using var burnt = Recolor(map, area, (x, y, r, gr, b) =>
        {
            int px = (int)(x * 3.2f), py = (int)(y * 3.2f);
            int h = Hash(px / 4, py / 4);
            return Inside(Belt, x + h % 7 - 3, y + h / 7 % 7 - 3) ? Char(px, py, r, gr, b) : 0;
        });
        g.DrawImage(burnt, area, new RectangleF(0, 0, burnt.Width, burnt.Height), GraphicsUnit.Pixel);
        // Yanık gövdeler patikanın iki ucunu kapatır.
        foreach (var p in new[] { new PointF(122, 748), new PointF(114, 789), new PointF(152, 823) })
        {
            using var bark = new Pen(Color.FromArgb(24, 17, 18), 5);
            using var ember = new Pen(Color.FromArgb(203, 78, 29), 1) { DashPattern = [3, 4] };
            g.DrawLine(bark, p.X - 10, p.Y + 4, p.X + 9, p.Y - 5);
            g.DrawLine(bark, p.X - 7, p.Y - 5, p.X + 10, p.Y + 5);
            g.DrawLine(ember, p.X - 9, p.Y + 4, p.X + 8, p.Y - 4);
        }
    }

    private static void Boats(Graphics g, Bitmap map)
    {
        var line = Route(RoadSection.SupplyBoat).ToArray();
        for (int i = 4; i < line.Length - 4; i += 7)
            Dot(g, line[i].X, line[i].Y, 2.6f, 1.2f, 0xe5fff2, 190);
        g.DrawImage(Boat(map), new RectangleF(line[^1].X - 24, line[^1].Y - 10, 20, 13));
    }

    // Haritadaki kayığın kendisi. Suyu ayıklanır, yolcu ile aynı çizimi kullanır.
    internal static Bitmap Boat(Image map) => _boat ??= Recolor((Bitmap)map, new(59.5f, 661, 21, 14),
        (x, y, r, g, b) => b > r + 14 && g > r + 8 || y > 672.5f && x < 74 ? 0 : Rgb(r, g, b));
    internal static Bitmap? Boat(UiImages images) => Base(images) is Bitmap map ? Boat(map) : null;

    // Kök duvarı, haritadaki en büyük ağacın köklerinden iki kanat olarak örülür.
    private static void Wall(Graphics g, Bitmap map)
    {
        var source = new RectangleF(201, 818, 93, 80);
        // Üstü kemerli, yanları düzensiz bir kanat. Resmin düz kesilen kenarları görünmez.
        using var roots = Recolor(map, source, (x, y, r, gr, b) =>
            y < 821 + 25 * MathF.Pow((x - 247.5f) / 46, 2) + Hash((int)(x * 1.6f), 5) % 6 || Math.Abs(x - 247.5f) > 45 - Hash(9, (int)(y * 1.6f)) % 9 ? 0 : r > b + 18 && r > gr * .98 || r + gr + b < 105 ? Rgb(r * .83, gr * .8, b * .8) : 0);
        var all = new RectangleF(0, 0, roots.Width, roots.Height);
        g.DrawImage(roots, new RectangleF(58, 808, 122, 112), all, GraphicsUnit.Pixel);
        roots.RotateFlip(RotateFlipType.RotateNoneFlipX);
        g.DrawImage(roots, new RectangleF(108, 814, 122, 112), all, GraphicsUnit.Pixel);
        // Eski iskele tabelası dalda kaldı.
        Dot(g, 139, 813, 1, 7, 0x2e1c18);
        Dot(g, 139, 818, 15, 7, 0x2e1c18);
        Dot(g, 139, 818, 13, 5, 0xb47a42);
        Dot(g, 139, 818, 9, 1, 0x573522);
    }

    private static void Camp(Graphics g, UiImages images)
    {
        for (int x = 342; x <= 392; x += 10) Dot(g, x, 914, 2, 12, 0x3a2520);
        Dot(g, 367, 902, 54, 18, 0x2b1b18);
        for (int i = 0; i < 6; i++) Dot(g, 367, 895 + i * 2.8f, 52, 2, i % 2 == 0 ? 0xa9713e : 0x966237);
        g.DrawImage(images.Get(Tents + "tent.png")!, new RectangleF(341, 878, 21, 18));
        g.DrawImage(images.Get(Tents + "tent2.png")!, new RectangleF(373, 877, 21, 20));
        g.DrawImage(images.Get(Tents + "tent.png")!, new RectangleF(376, 894, 18, 15));
        g.DrawImage(images.Get(Tents + "tent2.png")!, new RectangleF(341, 895, 17, 16));
    }

    private static void Signs(Graphics g, UiImages images)
    {
        foreach (var p in new[] { new PointF(131, 750), new PointF(105, 790), new PointF(160, 820) })
            g.DrawImage(images.Get(Sign)!, new RectangleF(p.X - 7, p.Y - 13, 14, 14));
    }

    private static void Exiles(Graphics g, UiImages images)
    {
        g.DrawImage(images.Get(Tents + "tent.png")!, new RectangleF(864, 414, 15, 13));
        g.DrawImage(images.Get(Tents + "tent2.png")!, new RectangleF(880, 418, 15, 14));
    }

    private static void Lava(Graphics g)
    {
        var path = Section(RoadSection.AshRoad).ToArray();
        foreach (var (size, color) in new[] { (9f, 0x231a20), (7f, 0xa92a16), (4.6f, 0xef681c), (2f, 0xffd45d) })
            foreach (var p in path)
            {
                int h = Hash((int)p.X, (int)p.Y);
                Dot(g, p.X + h % 3 - 1, p.Y, size + h % 4 * .5f, size * .72f, color);
            }
    }

    private static void Stones(Graphics g, RoadSection section, int dark, int light)
    {
        var path = Route(section).ToArray();
        for (int i = 1; i < path.Length - 1; i += 4)
        {
            var p = path[i];
            float dx = Hash(i, 7) % 3 - 1;
            Dot(g, p.X + dx, p.Y + 1.2f, 7.4f, 5.6f, 0x1c1a20);
            Dot(g, p.X + dx, p.Y + .5f, 6.4f, 4.4f, dark);
            Dot(g, p.X + dx, p.Y - .4f, 5.6f, 2.6f, light);
        }
    }

    private static void Snow(Graphics g)
    {
        var path = Section(RoadSection.WinterGate).ToArray();
        foreach (var (size, color) in new[] { (7f, 0x8caac4), (5.6f, 0xd9ebf5), (3f, 0xffffff) })
            foreach (var p in path) Dot(g, p.X, p.Y - size * .12f, size + Hash((int)p.X, (int)p.Y) % 3, size * .7f, color);
    }

    // Buzun son iki günü. Harita ve rota kartı aynı sınırı kullanır.
    internal const int ThinIce = 48;
    private static RectangleF Around(RoadSection section)
    {
        var path = (section is RoadSection.FrozenFall or >= RoadSection.CaveTrail ? Route(section) : Section(section)).ToArray();
        float left = path.Min(p => p.X) - 8, top = path.Min(p => p.Y) - 8;
        return new(left, top, path.Max(p => p.X) + 8 - left, path.Max(p => p.Y) + 8 - top);
    }

    // Havanın kapattığı kesim: karda ve kumda yığıntı, sağanakta su, rüzgârda dalga köpüğü.
    private static void Drift(Graphics g, WeatherRoad weak)
    {
        var path = Section(weak.Section).ToArray();
        (float Size, int Color)[] coats = weak.Closing.Id switch
        {
            "blizzard" => [(6.6f, 0x8caac4), (5.2f, 0xd9ebf5), (2.8f, 0xffffff)],
            "sandstorm" => [(6.6f, 0x9a5b22), (5.2f, 0xd9963f), (2.8f, 0xf6cf82)],
            "gale" => [(6.2f, 0x2c6f86), (4.8f, 0x63b4c4), (2.2f, 0xf2ffff)],
            _ => [(6.4f, 0x3d3324), (5, 0x55778a), (2.2f, 0xa9cfdc)]
        };
        for (int i = 0; i < coats.Length; i++)
            foreach (var p in path)
            {
                int h = Hash((int)(p.X * 2), (int)(p.Y * 2) + i);
                // Üst kat aralıklıdır, yolun izi seçilir.
                if (i == 2 && h % 3 != 0) continue;
                Dot(g, p.X + h % 5 * .4f - .8f, p.Y - coats[i].Size * .1f, coats[i].Size + h % 3 * .6f, coats[i].Size * .66f, coats[i].Color);
            }
    }

    // Donmuş şalele geçidi. İnce buz koyulaşır ve çatlar.
    private static void Ice(Graphics g, bool thin)
    {
        var path = Route(RoadSection.FrozenFall).ToArray();
        foreach (var (size, color) in thin ? new[] { (6f, 0x2d5c7c), (4.6f, 0x5f9dbb), (1.8f, 0xb9deea) } : [(6f, 0x5d8fb4), (4.8f, 0xb5dff0), (2.4f, 0xf4fdff)])
            foreach (var p in path) Dot(g, p.X, p.Y, size + Hash((int)p.X, (int)p.Y) % 3 * .5f, size * .72f, color);
        if (!thin) return;
        for (int i = 6; i < path.Length; i += 9)
        {
            Dot(g, path[i].X - 1, path[i].Y, 3, .8f, 0x123349);
            Dot(g, path[i].X + 1, path[i].Y + 1, .8f, 2.4f, 0x123349);
        }
    }

    private static void Gate(Graphics g)
    {
        Dot(g, 1516, 124, 18, 12, 0x20181a);
        for (float x = 1508.5f; x < 1525; x += 3) Dot(g, x, 124, 1.4f, 12, 0x94643c);
        foreach (float y in new[] { 120f, 125, 129 }) Dot(g, 1516, y, 18, 1.2f, 0x6d452e);
    }

    private static void Ford(Graphics g, bool repaired)
    {
        int id = RoadNetwork.World.Stop(BirchFord.Bridge);
        var near = Enumerable.Range(0, RoadNetwork.World.Count).Select(Node)
            .Where(p => Math.Abs(p.X - Node(id).X) < 9 && Math.Abs(p.Y - Node(id).Y) < 7).ToArray();
        foreach (var p in near.Where((_, i) => i % 3 == 0))
        {
            Dot(g, p.X, p.Y, 1.8f, 5, 0x3b2418);
            Dot(g, p.X, p.Y, 1.1f, 4, repaired ? 0xf0be78 : Hash((int)p.X, 3) % 2 == 0 ? 0x4c5b63 : 0x7d5538);
        }
    }

    // Karardan önce: kırmızı kapanacak yolu ve alanı, sarı açılacak yolu ve yeni yeri gösterir.
    private static void Preview(Graphics g, string ending)
    {
        using var lost = new HatchBrush(HatchStyle.WideUpwardDiagonal, Color.FromArgb(150, 226, 58, 38), Color.FromArgb(45, 120, 12, 12));
        using var edge = new Pen(Color.FromArgb(255, 238, 82, 53), 1.4f);
        using var kept = new Pen(Color.FromArgb(255, 255, 224, 110), 1.8f) { DashPattern = [4, 2] };
        if (ending == RootsQuest.Burn)
        {
            g.FillPolygon(lost, Belt);
            g.DrawPolygon(edge, Belt);
            g.DrawLines(kept, Route(RoadSection.SupplyBoat).ToArray());
        }
        else if (ending == RootsQuest.Boats)
        {
            var square = new RectangleF(60, 818, 176, 106);
            g.FillRectangle(lost, square);
            g.DrawRectangle(edge, square.X, square.Y, square.Width, square.Height);
            g.DrawEllipse(kept, 342, 878, 51, 38);
        }
        else
        {
            var grove = new RectangleF(118, 740, 214, 156);
            g.FillEllipse(lost, grove);
            g.DrawEllipse(edge, grove);
        }
    }

    private static void Dot(Graphics g, float x, float y, float w, float h, int rgb, int alpha = 255)
    {
        using var brush = new SolidBrush(Color.FromArgb(alpha, rgb >> 16 & 255, rgb >> 8 & 255, rgb & 255));
        g.FillRectangle(brush, x - w / 2, y - h / 2, w, h);
    }
}
