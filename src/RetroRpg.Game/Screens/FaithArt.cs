using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Tapınak sahnelerinin küçük parçaları: sekiz simge ve ibadetlerde elle oynanan eşyalar.
// Hepsi kaba piksellerle kodda çizilir, odaların resimleri değişmez.
internal static class FaithArt
{
    private sealed record Sprite(string[] Rows, Dictionary<char, int> Colors);
    private const int Ink = 0x1a1118;

    private static readonly Dictionary<string, Sprite> Symbols = new()
    {
        ["aharon"] = new([
            ".......##.......", "......#hh#......", "..#####hh#####..", ".#hhhhhhqqqqqq#.", "..#q###hq###q#..", "..#q#.#hq#.#q#..", ".#q.q##hq##q.q#.", ".#q..q#hq#q..q#.",
            "#q####qhqq####q#", "#hhaaa#hq#aaaqq#", ".#haa##hq##aaq#.", "..###.#hq#.###..", "......#hq#......", "....###hq###....", "...#haaaaaaq#...", "...##########..."],
            new() { ['h'] = 0xffe08a, ['a'] = 0xe8a63c, ['q'] = 0xa8661f }),
        ["nymera"] = new([
            "................", "......####......", "....##hhhh#.....", "..##e#h#hhh#....", ".#eee#hhhhh#....", ".#qe##hhhhh##...", "..##.#hhhhhhh#..", ".....#hhhhhhhh#.",
            ".....#hhaaahhhh#", ".....#haaaaaahh#", "......#aaaaaaqa#", ".......#aaaqqqq#", "........##q#q##.", ".........#e#e#..", "........#ee#ee#.", "........#######."],
            new() { ['h'] = 0xf4f6ff, ['a'] = 0xc9d3ea, ['q'] = 0x8f9cc0, ['e'] = 0x666f86 }),
        ["tharok"] = new([
            ".............##.", "............#hh#", "...........#hhq#", "..........#hhq#.", ".........#hhq#..", "........#hhq#...", ".......#hh##....", "........##......",
            "...##...........", "..#ha#.#........", ".##haa#h#.......", "#gg#aahq#.......", "#ggg##hq#.......", ".#ggq#.#........", "#rr##...........", ".##............."],
            new() { ['h'] = 0xe6edf5, ['a'] = 0xb3c0cf, ['q'] = 0x74849a, ['g'] = 0xc98a3a, ['r'] = 0x8d3a2e }),
        ["sylvaera"] = new([
            "......####......", "....##hhhh##....", "...#hhahhahh#...", "..#hahhhhhhaa#..", "..#hhhahhahha#..", ".#hahhhhhahaaq#.", ".#hhhahhhhhaaq#.", ".#ahhhhahhaaqq#.",
            "..#aahhhaaaqq#..", "..##qaaaaqqq##..", "....###bb###....", "......#bd#......", "......#bd#......", ".....#bbdd#.....", "...##bb##dd##...", "...##########..."],
            new() { ['h'] = 0xe9f3f2, ['a'] = 0xb5cfd0, ['q'] = 0x7fa0a8, ['b'] = 0xa98a6a, ['d'] = 0x6d513c }),
        ["vaelith"] = new([
            "................", "................", "..####....####..", ".#hhhh####hhhh#.", "#hhhhhh##hhhhhh#", "#hbbbhh#ahbbbhh#", "#hhhhhh#ahhhhhh#", "#hbbbbh#ahbbbbh#",
            "#hhhhhh#ahhhhhh#", "#hbbbhh#ahbbhhh#", "#hhhhhh#ahhhhhh#", "#aahhhh#ahhhhaa#", "#ccaaaa##aaaacc#", ".##cccc##cccc##.", "...####..####...", "................"],
            new() { ['h'] = 0xfdf0cf, ['a'] = 0xd3b98a, ['b'] = 0x7a6a9c, ['c'] = 0x4a62b8 }),
        ["morveth"] = new([
            "................", "...##......##...", "..#aa######aa#..", ".#ahhaaaaaaaqq#.", ".#hhaaaaaaaaaq#.", "#ha####aa####qq#", "#a#ee##aa##ee#q#", "#aa####aa####qq#",
            "#aaaaaaqqaaaaqq#", ".#aaaa#qq#aaqq#.", ".#aaaaa##aaaqq#.", "..#aaaaaaaaqq#..", "..#aa######qq#..", "...#aaaaaaqq#...", "....##qqqq##....", "......####......"],
            new() { ['h'] = 0x7d7296, ['a'] = 0x453d5c, ['q'] = 0x2a2440, ['e'] = 0xd8c6ff }),
        ["eryndra"] = new([
            ".......##.......", ".....##hh##.....", "...##hhhhhh##...", "..#hh#ccrc#hh#..", ".#hh#cccrrc#aa#.", ".#h#ccccrrcc#a#.", ".#hccccrrrccca#.", "#hhccccwwcccaaa#",
            "#haccccwwccccaa#", ".#accwwwcccccq#.", ".#a#cwwccccc#q#.", ".#aa#wwcccc#qq#.", "..#aa#wccc#qq#..", "...##aaaaqq##...", ".....##qq##.....", ".......##......."],
            new() { ['h'] = 0xf3d58a, ['a'] = 0xc79042, ['q'] = 0x85562a, ['c'] = 0x2f6fb0, ['r'] = 0xe2583f, ['w'] = 0xf2f4ee }),
        ["chronar"] = new([
            "..############..", ".#hhaaaaaaaaqq#.", "..############..", "...#g......g#...", "...#gwwwwwwg#...", "...#gwwwwwwg#...", "....#gwwwwg#....", ".....#gwwg#.....",
            ".....#gwwg#.....", "....#g.ww.g#....", "...#g..ww..g#...", "...#g.wwww.g#...", "...#gwwwwwwg#...", "..############..", ".#hhaaaaaaaaqq#.", "..############.."],
            new() { ['h'] = 0xf0c67a, ['a'] = 0xbd8038, ['q'] = 0x7b4a22, ['g'] = 0x9fd0dc, ['w'] = 0xf6ecd2 })
    };

    private static readonly Sprite Chair = new([
        "..##........##..", "..#h#......#h#..", "..#a########a#..", "..#ahhhhhhhhq#..", "..#aaaaaaaaaq#..", "..#a#.#..#.#q#..", "..#a#.#..#.#q#..", "..#a#.#..#.#q#..",
        "..#a########q#..", "..#ahhhhhhhhq#..", ".##############.", ".#hhhhhhhhhhhh#.", "#hhhhhhhhhhhhhh#", "#aaaaaaaaaaaaqq#", "################", ".#a#........#q#.",
        ".#a#........#q#.", ".#a##########q#.", ".#aaaaaaaaaaaq#.", ".#a##########q#.", ".#a#........#q#.", ".#a#........#q#.", ".#a#........#q#.", ".##..........##."],
        new() { ['h'] = 0xb98552, ['a'] = 0x8a5a36, ['q'] = 0x5b3a26 });
    private static readonly Sprite Pear = new([
        ".....#b#..", "....#b#...", "...##b#...", "..#hy##...", "..#hyyq#..", ".#hyyyyq#.", "#hyyyyyyq#", "#hyyspyyq#", "#yyyyppqq#", ".#yyyyqq#.", "..######.."],
        new() { ['b'] = 0x6d4a2c, ['h'] = 0xf6e58c, ['y'] = 0xd4b23f, ['q'] = 0x97762a, ['s'] = 0x8a5a2a, ['p'] = 0x7a4a26 });
    private static readonly Sprite Sprout = new([
        "..##...##..", ".#hg#.#hg#.", "#hggg#gggd#", "#gggd#dggd#", ".##d#g#d##.", "...##g##...", "....#g#....", "....#g#...."],
        new() { ['h'] = 0xc9f08a, ['g'] = 0x7fbf4a, ['d'] = 0x4a7d34 });
    private static readonly Sprite Hedgehog = new([
        "....#.#.#.#...", "...#d#d#d#d##.", "..#dhdhdhdhd#.", ".#dhdhdhdhdhd#", "#fdhdhdhdhdhd#", "e#fffdhdhdhd#.", "#ffffffffff##.", ".##f##..##f#.."],
        new() { ['d'] = 0x6a4c38, ['h'] = 0xa9825c, ['f'] = 0xe3c39a, ['e'] = 0x1a1118 });
    private static readonly Sprite Acorn = new([
        "...#...", "..#d#..", ".#ddd#.", "#ddddd#", "#hyyyq#", ".#hyq#.", "..#q#.."], new() { ['d'] = 0x6a4c38, ['h'] = 0xf0cf8a, ['y'] = 0xc98f45, ['q'] = 0x8d5a2a });
    private static readonly Sprite Hen = new([
        "...rr.......", "..#rr#......", ".#hhh#......", "#hk#hh#...##", "yhhhhh#..#h#", "#rhhhhh##hh#", ".#hhhhhhhha#", ".#hhhaaahha#", "..#hhaaaaa#.", "...#aaaaa#..", "....##y#y#..", "....yy.yy..."],
        new() { ['r'] = 0xd8493c, ['h'] = 0xf4ead6, ['a'] = 0xcbb494, ['k'] = 0x1a1118, ['y'] = 0xe4a23a });
    private static readonly Sprite Stone = new([
        "...########...", "..#hhhhhaaa#..", ".#hhaaaaaaaq#.", "#hhaaaaaaaaaq#", "#haaaaaaaaaqq#", "#aaaaaaaaaaqq#", "#maaaaaaaaqqq#", ".#mmaaaaqqqq#.", "..##########.."],
        new() { ['h'] = 0xa7a3a0, ['a'] = 0x7c7774, ['q'] = 0x54504f, ['m'] = 0x5f7a3c });
    private static readonly Sprite Cup = new([
        "##########", "#wwwwwwww#", "#hssssssq#", ".#haaaaq#.", ".#haaaaq#.", "..######.."], new() { ['w'] = 0x9fe0f2, ['s'] = 0x4fa7cf, ['h'] = 0xe7a86a, ['a'] = 0xb7713c, ['q'] = 0x7a4526 });

    internal static void Box(Graphics g, int rgb, int x, int y, int w, int h, int alpha = 255) => GreenfordArt.Box(g, rgb, x, y, w, h, alpha);

    // Aynı satırlar yan yana aynı renkse tek dikdörtgenle çizilir.
    private static void Draw(Graphics g, Sprite sprite, int x, int y, int size, int? only = null, int alpha = 255)
    {
        for (int row = 0; row < sprite.Rows.Length; row++)
        {
            string line = sprite.Rows[row];
            for (int from = 0; from < line.Length;)
            {
                int to = from + 1;
                while (to < line.Length && line[to] == line[from]) to++;
                if (line[from] != '.') Box(g, only ?? (line[from] == '#' ? Ink : sprite.Colors[line[from]]), x + from * size, y + row * size, (to - from) * size, size, alpha);
                from = to;
            }
        }
    }

    internal static void Symbol(Graphics g, string god, int x, int y, int size, bool unknown = false, int alpha = 255) =>
        Draw(g, Symbols[god], x, y, size, unknown ? 0x4a4048 : null, alpha);
    internal static void ChairAt(Graphics g, int x, int y, int size) => Draw(g, Chair, x, y, size);
    internal static void PearAt(Graphics g, int x, int y, int size) => Draw(g, Pear, x, y, size);
    internal static void SproutAt(Graphics g, int x, int y, int size) => Draw(g, Sprout, x, y, size);
    internal static void HedgehogAt(Graphics g, int x, int y, int size) => Draw(g, Hedgehog, x, y, size);
    internal static void AcornAt(Graphics g, int x, int y, int size) => Draw(g, Acorn, x, y, size);
    internal static void HenAt(Graphics g, int x, int y, int size) => Draw(g, Hen, x, y, size);

    internal static void Glow(Graphics g, int x, int y, int radius, Color color)
    {
        using var path = new GraphicsPath();
        path.AddEllipse(x - radius, y - radius, radius * 2, radius * 2);
        using var light = new PathGradientBrush(path) { CenterColor = color, SurroundColors = [Color.FromArgb(0, color)] };
        g.FillPath(light, path);
    }

    // Odada ve kampta duran küçük nesne: Nymera’da sandalye, ötekilerde simgenin kendisi.
    internal static void Shrine(Graphics g, string god, Rectangle area)
    {
        if (god == "nymera") { Draw(g, Chair, area.X + (area.Width - 16 * (area.Height / 24)) / 2, area.Y, area.Height / 24); return; }
        int size = Math.Min(area.Width, area.Height) / 16;
        int x = area.X + (area.Width - 16 * size) / 2, y = area.Bottom - 16 * size;
        if (god == "morveth") Glow(g, x + 8 * size, y + 8 * size, 12 * size, Color.FromArgb(150, 12, 6, 24));
        Symbol(g, god, x, y, size);
    }

    // Kamptaki adak taşı. İnanan için üstünde soluk bir simge vardır, inanmayan için yalnız taştır.
    internal static void CampStone(Graphics g, Rectangle r, string god, bool offered)
    {
        int u = Math.Max(1, r.Width / 14), x = r.X + (r.Width - 14 * u) / 2, y = r.Bottom - 9 * u;
        Box(g, 0x0e0a12, x - u, r.Bottom - u, 16 * u, u, 120);
        Draw(g, Stone, x, y, u);
        // Simge taşa kazınmış gibi soluk durur.
        int s = Math.Max(1, u / 3);
        if (god != "") Symbol(g, god, x + 7 * u - 8 * s, y + 4 * u - 8 * s + u / 2, s, alpha: 215);
        if (offered) Draw(g, Cup, x + 14 * u, r.Bottom - 6 * Math.Max(1, u / 2), Math.Max(1, u / 2));
    }

    // ---- Aharon’un büyük terazisi. tilt −1 kervana, +1 mahalleye yatar ----
    internal static readonly Point ScaleTop = new(400, 128);
    internal static Rectangle Pan(int side, float tilt) => new(400 + side * 150 - 62, 232 + (int)(side * tilt * 9) * 4, 124, 60);
    internal static void Scale(Graphics g, float tilt, int left, int right)
    {
        const int u = 4;
        int cx = ScaleTop.X, cy = ScaleTop.Y;
        Glow(g, cx, cy + 90, 230, Color.FromArgb(70, 255, 214, 120));
        Box(g, Ink, cx - 3 * u, cy - 5 * u, 6 * u, 62 * u);
        Box(g, 0xffe08a, cx - 2 * u, cy - 4 * u, 2 * u, 60 * u);
        Box(g, 0xb8741f, cx, cy - 4 * u, 2 * u, 60 * u);
        Box(g, Ink, cx - 15 * u, cy + 56 * u, 30 * u, 6 * u);
        Box(g, 0xe8a63c, cx - 14 * u, cy + 57 * u, 28 * u, 4 * u);
        Box(g, 0xffe08a, cx - 14 * u, cy + 57 * u, 22 * u, u);
        for (int i = -38; i <= 38; i++)
        {
            int y = cy + (int)Math.Round(tilt * i * 9 / 38.0) * u;
            Box(g, Ink, cx + i * u - 2, y - 2 * u, u, 4 * u);
            Box(g, i < 0 ? 0xffe08a : 0xc98a34, cx + i * u - 2, y - u, u, 2 * u);
        }
        foreach (int side in new[] { -1, 1 })
        {
            var pan = Pan(side, tilt);
            int top = cy + (int)Math.Round(side * tilt * 9) * u + 2 * u, x = cx + side * 150, height = pan.Bottom - 16 - top;
            for (int i = 0; i * u < height; i++)
            {
                int spread = i * 52 * u / Math.Max(1, height);
                Box(g, 0x8a5a24, x - spread - 2, top + i * u, u, u);
                Box(g, 0x8a5a24, x + spread - 2, top + i * u, u, u);
            }
            Box(g, Ink, pan.X, pan.Bottom - 18, pan.Width, 14);
            Box(g, 0xe8a63c, pan.X + u, pan.Bottom - 14, pan.Width - 2 * u, 6);
            Box(g, 0xffe08a, pan.X + u, pan.Bottom - 14, pan.Width / 2, 2);
            Box(g, Ink, pan.X + 16, pan.Bottom - 4, pan.Width - 32, 4);
            int cups = side < 0 ? left : right;
            for (int i = 0; i < cups; i++)
            {
                int row = i / 3, inRow = Math.Min(3, cups - row * 3);
                Draw(g, Cup, x - inRow * 17 + i % 3 * 34 + 2, pan.Bottom - 36 - row * 18, 3);
            }
        }
    }

    // ---- Nymera’nın mumu. burned 0–3 ----
    internal static void Candle(Graphics g, int x, int bottom, int burned, int tick)
    {
        int height = 96 - burned * 26;
        Box(g, Ink, x - 18, bottom - 8, 36, 10);
        Box(g, 0x8a6a4a, x - 14, bottom - 6, 28, 6);
        Box(g, Ink, x - 11, bottom - 8 - height, 22, height);
        Box(g, 0xf4ead0, x - 8, bottom - 6 - height, 16, height - 4);
        Box(g, 0xcfbf9c, x + 3, bottom - 6 - height, 5, height - 4);
        for (int i = 0; i < burned; i++) Box(g, 0xf4ead0, x - 12 + i * 9, bottom - 12 - i % 2 * 6, 7, 8);
        int flame = bottom - 12 - height, sway = tick / 4 % 3 - 1;
        Glow(g, x, flame - 10, 130 + tick % 7 * 2, Color.FromArgb(104, 255, 190, 96));
        Box(g, 0xe2762c, x - 5 + sway, flame - 14, 10, 14);
        Box(g, 0xffc452, x - 3 + sway, flame - 20, 6, 18);
        Box(g, 0xfff2c0, x - 2, flame - 8, 4, 8);
    }

    // ---- Kaba tahtadan ön masa. Karakolda ve limandaki sırada kullanılır ----
    internal static void Plank(Graphics g, Rectangle r, int light, int mid, int dark)
    {
        Box(g, Ink, r.X - 4, r.Y - 4, r.Width + 8, r.Height + 8);
        Box(g, mid, r.X, r.Y, r.Width, r.Height);
        Box(g, light, r.X, r.Y, r.Width, 6);
        for (int x = r.X; x < r.Right; x += 92) Box(g, dark, x, r.Y + 6, 4, r.Height - 6);
        for (int i = 0; i < r.Width / 46; i++) Box(g, dark, r.X + 14 + i * 47 % (r.Width - 40), r.Y + 14 + i * 29 % Math.Max(1, r.Height - 18), 26, 3, 130);
    }

    // Oyuncunun kendi silahı. turn: çeyrek dönüş sayısı.
    internal static void Turned(Graphics g, Image? image, Rectangle area, int turn)
    {
        if (image is null) { UiTheme.DrawMissingBox(g, area); return; }
        var state = g.Save();
        g.TranslateTransform(area.X + area.Width / 2f, area.Y + area.Height / 2f);
        g.RotateTransform(turn * 90);
        g.DrawImage(image, new Rectangle(-area.Width / 2, -area.Height / 2, area.Width, area.Height));
        g.Restore(state);
    }

    // ---- Chronar’ın saati. fallen: 0 kum üstte, 1 altta ----
    internal static void Hourglass(Graphics g, int x, int y, int size, double fallen)
    {
        var glass = Symbols["chronar"];
        for (int row = 0; row < 16; row++)
            for (int column = 0; column < 16; column++)
            {
                char c = glass.Rows[row][column];
                if (c is 'w' or '.') continue;
                Box(g, c == '#' ? Ink : glass.Colors[c], x + column * size, y + row * size, size, size);
            }
        // Camın içi satır satır: dört üst satır boşalır, dört alt satır dolar.
        (int Row, int From, int To)[] top = [(4, 5, 11), (5, 5, 11), (6, 6, 10), (7, 7, 9)], low = [(12, 5, 11), (11, 5, 11), (10, 5, 11), (9, 6, 10)];
        for (int i = 0; i < 4; i++)
        {
            if (fallen <= (i + .5) / 4) Box(g, 0xf6ecd2, x + top[i].From * size, y + top[i].Row * size, (top[i].To - top[i].From) * size, size);
            if (fallen >= (i + .5) / 4) Box(g, 0xf6ecd2, x + low[i].From * size, y + low[i].Row * size, (low[i].To - low[i].From) * size, size);
        }
        if (fallen is > 0 and < 1) Box(g, 0xfff8e6, x + 8 * size - 2, y + 8 * size, 4, 5 * size);
    }

    // ---- Resimler ----
    // Kişi ya da oda resmini tek renge doğru karartır. Yüzünü göstermeyen bekçi ve düşler bununla çizilir.
    internal static void Tinted(Graphics g, Image? image, Rectangle target, Rectangle source, Color tint, float strength, float alpha = 1)
    {
        if (image is null) { UiTheme.DrawMissingBox(g, target); return; }
        float keep = 1 - strength, r = tint.R / 255f * strength, gr = tint.G / 255f * strength, b = tint.B / 255f * strength;
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix([[keep, 0, 0, 0, 0], [0, keep, 0, 0, 0], [0, 0, keep, 0, 0], [0, 0, 0, alpha, 0], [r, gr, b, 0, 1]]));
        g.DrawImage(image, target, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
    }

    internal static void Person(Graphics g, UiImages images, FaithVoice voice, Rectangle area, bool speaking = false)
    {
        if (voice.Art == "") return;
        using (var shade = new SolidBrush(Color.FromArgb(110, 8, 6, 14))) g.FillEllipse(shade, area.X + area.Width / 5, area.Bottom - 18, area.Width * 3 / 5, 20);
        if (images.Get(voice.Art) is not { } image) { UiTheme.DrawMissingBox(g, area); return; }
        bool hidden = voice.Name == "Bekçi";
        if (hidden) Tinted(g, image, area, new(8, 8, image.Width - 16, image.Height - 16), Color.FromArgb(24, 18, 38), .86f);
        else UiTheme.DrawImageFit(g, image, area, trimEdges: true);
        if (speaking)
        {
            using var gold = new SolidBrush(UiTheme.Gold);
            int x = area.X + area.Width / 2, y = area.Y - 4;
            g.FillPolygon(gold, new Point[] { new(x - 8, y - 10), new(x + 8, y - 10), new(x, y) });
        }
    }
}
