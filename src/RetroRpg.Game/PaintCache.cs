using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace RetroRpg.Game;

// Her karede aynı çıkan çizimleri bir kez hazırlar: pencerenin kenar dekoru, sabit sahne resimleri ve yağış parçaları.
// Anahtarda ölçü, kaynak resim ve ölçekleme biçimi vardır. Pencere, yakınlaştırma, hava ya da mevsim değişince yenisi hazırlanır.
internal static class PaintCache
{
    // ---- Kenar dekoru ----

    private static (Image Source, Size Client, Rectangle Inner, InterpolationMode Mode)? _edgeKey;
    private static (Rectangle Place, Bitmap Picture)[] _edges = [];

    // Oyun alanının dışında kalan ahşap kenar. Alanın altında kalan kısım hiç çizilmez.
    internal static void DrawEdges(Graphics output, Image backdrop, Size client, Rectangle inner)
    {
        var key = (backdrop, client, inner, output.InterpolationMode);
        if (_edgeKey != key)
        {
            foreach (var old in _edges) old.Picture.Dispose();
            Rectangle[] places =
            [
                new(0, 0, client.Width, inner.Top), new(0, inner.Bottom, client.Width, client.Height - inner.Bottom),
                new(0, inner.Top, inner.Left, inner.Height), new(inner.Right, inner.Top, client.Width - inner.Right, inner.Height)
            ];
            _edges = [.. places.Where(x => x.Width > 0 && x.Height > 0).Select(x => (x, Edge(backdrop, client, x, output.InterpolationMode)))];
            _edgeKey = key;
        }
        foreach (var (place, picture) in _edges) Copy(output, picture, place);
    }

    private static Bitmap Edge(Image backdrop, Size client, Rectangle place, InterpolationMode mode)
    {
        var picture = new Bitmap(place.Width, place.Height, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(picture);
        g.TranslateTransform(-place.X, -place.Y);
        g.InterpolationMode = mode;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        int side = Math.Max(client.Width, client.Height);
        g.DrawImage(backdrop, new Rectangle((client.Width - side) / 2, (client.Height - side) / 2, side, side));
        UiTheme.Shade(g, new(Point.Empty, client), 150);
        return picture;
    }

    // ---- Tuvali pencereye büyütme ----

    private static Bitmap? _enlarged;
    private static (Size Canvas, Rectangle Target)? _mapKey;
    private static int[] _columns = [], _rows = [], _from = [], _to = [];

    // Yumuşatmasız büyütme. Satırlar bir kez hesaplanır, aynı kaynaktan gelen satır kopyalanır.
    internal static void Enlarge(Graphics output, Bitmap canvas, Rectangle target)
    {
        int width = target.Width, height = target.Height, wide = canvas.Width, tall = canvas.Height;
        if (_enlarged?.Width != width || _enlarged.Height != height)
        {
            _enlarged?.Dispose();
            _enlarged = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
        }
        if (_mapKey != (canvas.Size, target))
        {
            (_columns, _rows) = Mapping(canvas.Size, target);
            _from = new int[wide];
            _to = new int[width];
            _mapKey = (canvas.Size, target);
        }
        var source = canvas.LockBits(new(0, 0, wide, tall), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
        var result = _enlarged.LockBits(new(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
        int ready = -1;
        for (int y = 0; y < height; y++)
        {
            if (_rows[y] != ready)
            {
                ready = _rows[y];
                Marshal.Copy(source.Scan0 + ready * source.Stride, _from, 0, wide);
                for (int x = 0; x < _to.Length; x++) _to[x] = _from[_columns[x]];
            }
            Marshal.Copy(_to, 0, result.Scan0 + y * result.Stride, width);
        }
        canvas.UnlockBits(source);
        _enlarged.UnlockBits(result);
        Copy(output, _enlarged, target);
    }

    // Hangi hedef piksel hangi kaynaktan gelir? Sınıra tam düşen pikselde GDI+ kendi yuvarlamasını yapar.
    // Görüntü eskisiyle birebir kalsın diye numaralı bir resim her pencere ölçüsünde bir kez ona çizdirilir ve sonuç okunur.
    internal static (int[] Columns, int[] Rows) Mapping(Size canvas, Rectangle target)
    {
        using var numbers = new Bitmap(canvas.Width, canvas.Height, PixelFormat.Format32bppPArgb);
        var data = numbers.LockBits(new(Point.Empty, canvas), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
        var line = new int[canvas.Width];
        for (int y = 0; y < canvas.Height; y++)
        {
            for (int x = 0; x < line.Length; x++) line[x] = unchecked((int)0xff000000) | y << 13 | x;
            Marshal.Copy(line, 0, data.Scan0 + y * data.Stride, line.Length);
        }
        numbers.UnlockBits(data);
        using var drawn = new Bitmap(target.Right, target.Bottom, PixelFormat.Format32bppPArgb);
        using (var g = Graphics.FromImage(drawn))
        {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(numbers, target, 0, 0, canvas.Width, canvas.Height, GraphicsUnit.Pixel);
        }
        var read = drawn.LockBits(target, ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
        var columns = new int[target.Width];
        var rows = new int[target.Height];
        Marshal.Copy(read.Scan0, columns, 0, columns.Length);
        for (int x = 0; x < columns.Length; x++) columns[x] &= 0x1fff;
        for (int y = 0; y < rows.Length; y++) rows[y] = Marshal.ReadInt32(read.Scan0 + y * read.Stride) >> 13 & 0x7ff;
        drawn.UnlockBits(read);
        return (columns, rows);
    }

    // ---- Sabit sahne resimleri ----

    private const int MostPictures = 12;
    private static readonly Dictionary<(Image, Rectangle, Size, InterpolationMode, PixelOffsetMode), (Bitmap Picture, bool Opaque)> Pictures = [];

    // Yeri ve ölçüsü değişmeyen büyük resim. Kaynağın istenen parçası hedef ölçüde bir kez hazırlanır.
    internal static void DrawFixed(Graphics g, Image image, Rectangle part, Rectangle target)
    {
        var key = (image, part, target.Size, g.InterpolationMode, g.PixelOffsetMode);
        if (!Pictures.TryGetValue(key, out var ready))
        {
            if (Pictures.Count >= MostPictures) Forget(Pictures, x => x.Picture);
            var picture = new Bitmap(target.Width, target.Height, PixelFormat.Format32bppPArgb);
            using (var draw = Graphics.FromImage(picture))
            {
                draw.InterpolationMode = g.InterpolationMode;
                draw.PixelOffsetMode = g.PixelOffsetMode;
                draw.DrawImage(image, new Rectangle(Point.Empty, target.Size), part, GraphicsUnit.Pixel);
            }
            Pictures[key] = ready = (picture, IsOpaque(picture));
        }
        CompositingMode previous = g.CompositingMode;
        if (ready.Opaque) g.CompositingMode = CompositingMode.SourceCopy;
        g.DrawImage(ready.Picture, target, 0, 0, target.Width, target.Height, GraphicsUnit.Pixel);
        g.CompositingMode = previous;
    }

    private static bool IsOpaque(Bitmap picture)
    {
        var data = picture.LockBits(new(Point.Empty, picture.Size), ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
        var pixels = new int[picture.Width * picture.Height];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        picture.UnlockBits(data);
        return Array.TrueForAll(pixels, x => (uint)x >= 0xff000000);
    }

    // ---- Yağış ve sis parçaları ----

    private const int MostTiles = 72, LargestTile = 900 * 900;
    private static readonly Dictionary<(Image, Size, float, InterpolationMode, PixelOffsetMode), Bitmap> Tiles = [];

    // Saydamlığı ve ölçüsü işlenmiş parça. Çok büyük parça saklanmaz, eskisi gibi doğrudan çizilir.
    internal static void DrawTile(Graphics g, Image image, Rectangle target, float alpha, ImageAttributes fade)
    {
        if (target.Width <= 0 || target.Height <= 0) return;
        if ((long)target.Width * target.Height > LargestTile)
        {
            g.DrawImage(image, target, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, fade);
            return;
        }
        var key = (image, target.Size, alpha, g.InterpolationMode, g.PixelOffsetMode);
        if (!Tiles.TryGetValue(key, out var tile))
        {
            if (Tiles.Count >= MostTiles) Forget(Tiles, x => x);
            tile = new Bitmap(target.Width, target.Height, PixelFormat.Format32bppPArgb);
            using var draw = Graphics.FromImage(tile);
            draw.InterpolationMode = g.InterpolationMode;
            draw.PixelOffsetMode = g.PixelOffsetMode;
            draw.DrawImage(image, new Rectangle(Point.Empty, target.Size), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, fade);
            Tiles[key] = tile;
        }
        g.DrawImage(tile, target, 0, 0, target.Width, target.Height, GraphicsUnit.Pixel);
    }

    private static void Forget<TKey, TValue>(Dictionary<TKey, TValue> cache, Func<TValue, Bitmap> picture) where TKey : notnull
    {
        foreach (var old in cache.Values) picture(old).Dispose();
        cache.Clear();
    }

    private static void Copy(Graphics output, Bitmap picture, Rectangle place)
    {
        CompositingMode previous = output.CompositingMode;
        output.CompositingMode = CompositingMode.SourceCopy;
        output.DrawImage(picture, place, 0, 0, place.Width, place.Height, GraphicsUnit.Pixel);
        output.CompositingMode = previous;
    }

    // Denetim önbelleğin büyümediğini ve ölçü değişince yenilendiğini buradan görür.
    internal static (int Pictures, int Tiles, Size Enlarged) SizesForQa => (Pictures.Count, Tiles.Count, _enlarged?.Size ?? Size.Empty);
}
