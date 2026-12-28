using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace RetroRpg.Game;

// Düşman kareleri ortak bir atlastan kesilirken 240 karenin 133’ünde yandaki çizimin bir parçası kenarda kalmış.
// Baş düşmanlarda bu sayı 44 karede 37’dir. Çamur Goblini’nin yanında timsahın başı görünüyordu.
// Dosyalar değişmez, artık yalnız bellekte silinir.
internal static class ArtRepair
{
    private static readonly string[] Folders = ["characters/biome-enemies-v1/", "characters/boss-sprites-v1/"];
    internal static bool Affects(string path) => Array.Exists(Folders, x => path.StartsWith(x, StringComparison.OrdinalIgnoreCase))
        && (path.Contains("-idle-", StringComparison.Ordinal) || path.Contains("-attack-", StringComparison.Ordinal));

    // Savaş arka planlarının ilk takımında alt şerit, eski ekranın alt paneli için koyulaştırılmış halde kayıtlı.
    // Bugünkü sahnede o şeridin kenarı savaşçıların arkasından geçen düz bir çizgi gibi duruyor.
    private const string Grounds = "assets/final-production-v1/scenes/combat-backgrounds/";
    private const int ShadeRow = 575;
    private const double Shade = .72;
    internal static bool Shaded(string path) => path.StartsWith(Grounds, StringComparison.OrdinalIgnoreCase);

    internal static void Lighten(Bitmap image)
    {
        if (image.Width != 800 || image.Height != 800) return;
        var area = new Rectangle(0, ShadeRow, image.Width, image.Height - ShadeRow);
        var data = image.LockBits(area, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        var pixels = new int[area.Width * area.Height];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        for (int i = 0; i < pixels.Length; i++)
        {
            int c = pixels[i];
            int Up(int shift) => Math.Min(255, (int)((c >> shift & 255) / Shade + .5)) << shift;
            pixels[i] = c & unchecked((int)0xff000000) | Up(16) | Up(8) | Up(0);
        }
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        image.UnlockBits(data);
    }

    // Kenara değen, gövdeye bağlı olmayan ve gövdenin dörtte birinden küçük parçalar silinir. Silinen piksel sayısını döndürür.
    internal static int Clean(Bitmap image)
    {
        int width = image.Width, height = image.Height;
        var data = image.LockBits(new(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        var pixels = new int[width * height];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        var part = new int[pixels.Length];
        var sizes = new List<(int Count, bool Edge)> { (0, false) };
        var queue = new Queue<int>();
        for (int start = 0; start < pixels.Length; start++)
        {
            if (part[start] != 0 || pixels[start] >>> 24 <= 16) continue;
            int id = sizes.Count, count = 0;
            bool edge = false;
            part[start] = id;
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int at = queue.Dequeue(), x = at % width, y = at / width;
                count++;
                edge |= x <= 1 || y <= 1 || x >= width - 2 || y >= height - 2;
                for (int ny = Math.Max(0, y - 1); ny <= Math.Min(height - 1, y + 1); ny++)
                for (int nx = Math.Max(0, x - 1); nx <= Math.Min(width - 1, x + 1); nx++)
                {
                    int next = ny * width + nx;
                    if (part[next] != 0 || pixels[next] >>> 24 <= 16) continue;
                    part[next] = id;
                    queue.Enqueue(next);
                }
            }
            sizes.Add((count, edge));
        }
        int body = sizes.Max(x => x.Count), removed = 0;
        for (int i = 0; i < pixels.Length; i++)
        {
            if (part[i] == 0 || !sizes[part[i]].Edge || sizes[part[i]].Count * 4 >= body) continue;
            pixels[i] = 0;
            removed++;
        }
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        image.UnlockBits(data);
        return removed;
    }
}
