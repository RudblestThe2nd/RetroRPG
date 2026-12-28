using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace RetroRpg.Game.Screens;

// Yoldaşların portresi ve bedeni. Oyuncu bedenlerinin kareleri kullanılır, saç ve kıyafet rengi kodla değişir.
// Böylece aynı ırktan bir oyuncunun yanında da kimin kim olduğu ilk bakışta belli olur.
internal static class CompanionArt
{
    public static string Portrait(CompanionData who) => CharacterArt.CompanionPortraitPath(who.RaceId, who.Gender, who.Portrait);
    public static string Portrait(GameSession s) => CharacterArt.PortraitPath(s.Player.Race.Id, s.Player.Gender, s.PortraitIndex);

    private static readonly Dictionary<(Bitmap, string), Bitmap> Dressed = [];

    // who boşsa kare olduğu gibi döner.
    public static Image? Body(UiImages images, string? who, string path, bool mirror = false)
    {
        if (images.Get(path, mirror: mirror) is not Bitmap source || who is null) return images.Get(path, mirror: mirror);
        if (Dressed.TryGetValue((source, who), out var ready)) return ready;
        var result = new Bitmap(source);
        var bounds = CombatOutfit.Silhouette(source);
        // Yerde yatan karede saç yalnız tepede değildir, bütün kareye bakılır.
        bool lying = bounds.Width > bounds.Height && !path.EndsWith("-sit.png", StringComparison.Ordinal);
        int hairLine = lying ? bounds.Bottom : bounds.Top + bounds.Height * 46 / 100;
        // Kare bir kez boyanır ve saklanır. Pikseller toplu okunup yazılır ki savaş ilk karede takılmasın.
        var area = new Rectangle(0, 0, result.Width, result.Height);
        BitmapData data = result.LockBits(area, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        var pixels = new int[result.Width * result.Height];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        for (int i = 0; i < pixels.Length; i++)
        {
            Color pixel = Color.FromArgb(pixels[i]);
            if (pixel.A >= 24) pixels[i] = Recolor(pixel, i / result.Width < hairLine, lying, who).ToArgb();
        }
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        result.UnlockBits(data);
        return Dressed[(source, who)] = result;
    }

    // Sırasını bekleyen savaşçının iri pikselli hâli. Duruş değişmedikçe yeniden hesaplanmaz.
    private static readonly Dictionary<(Image, int), Bitmap> Resting = [];
    public static Bitmap Still(Image sprite, BattleWounds wounds)
    {
        if (Resting.TryGetValue((sprite, wounds.Stage), out var ready)) return ready;
        var still = new Bitmap(256, 256, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(still);
        UiTheme.DrawPixelatedSprite(g, sprite, new(0, 0, 256, 256), 4, wounds);
        return Resting[(sprite, wounds.Stage)] = still;
    }

    private static Color Recolor(Color c, bool top, bool lying, string who)
    {
        int max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
        if (max < 26) return c; // Siyah çizgiler kalır.
        float hue = c.GetHue(), saturation = max == 0 ? 0 : (max - min) / (float)max;
        Color Shade(int r, int g, int b, float light) => Color.FromArgb(c.A, Math.Min(255, (int)(r * light)), Math.Min(255, (int)(g * light)), Math.Min(255, (int)(b * light)));
        // Gömlek ve pantolon: soluk, koyu, kahverengiye çalan gri.
        bool cloth = saturation < .56f && max < 128; // Çizmenin kahverengisi bundan daha canlıdır.
        if (who == CompanionCatalog.Edda)
        {
            // Kızıl saç kırlaşır. Ten daha açık ve daha sarıdır.
            if (top && (hue < 21 || hue > 345) && saturation > (lying ? .74f : .5f) && max < 205) return Shade(204, 200, 196, max / 178f);
            if (cloth) return Shade(104, 122, 158, max / 104f);
        }
        else
        {
            // Sarı saç koyulaşır.
            if (top && hue is > 12 and < 66 && saturation < .41f && max > 96) return Shade(92, 62, 44, max / 210f);
            if (cloth) return Shade(96, 128, 92, max / 104f);
        }
        return c;
    }

    // Kampta ateşin çevresinde oturanlar. Ölçüler CampArt’ın 800 birimlik sahnesindedir.
    internal static readonly Rectangle[] Seats = [new(206, 404, 144, 144), new(322, 326, 128, 128)];
    // Gece birisi geldiyse solu ona bırakıp ateşin arkasına ve senin yanına çekilirler.
    private static readonly Rectangle[] Aside = [new(322, 326, 128, 128), new(660, 322, 128, 128)];
    internal static void Camp(Graphics g, UiImages images, GameSession s, bool visited, string absent = "")
    {
        var around = s.Companions.Fellowship;
        for (int i = 0; i < Math.Min(Seats.Length, around.Count); i++)
        {
            var c = around[i];
            if (c.Id == absent) continue;
            var seat = visited ? Aside[i] : Seat(s, i);
            using var shade = new SolidBrush(Color.FromArgb(110, 8, 6, 14));
            g.FillEllipse(shade, seat.X + seat.Width / 5, seat.Bottom - 16, seat.Width * 3 / 5, 20);
            // Oturan kareler sola bakar. Ateşin solundakiler ona dönük durur.
            if (Body(images, c.Id, CharacterArt.CampFrame(c.Data.RaceId, c.Data.Gender, false), mirror: seat.X < 420) is not { } sitting) continue;
            UiTheme.DrawImage(g, sitting, seat);
            // Söyleyeceği olan kişinin başında küçük altın bir işaret durur.
            if (visited || CompanionScenes.Tonight(s, c.Id) is null) continue;
            using var bubble = new SolidBrush(Color.FromArgb(235, 26, 19, 19));
            using var gold = new SolidBrush(UiTheme.Gold);
            int bx = seat.X + (seat.X < 420 ? 42 : 62), by = seat.Y - 14;
            g.FillEllipse(bubble, bx, by, 40, 26);
            for (int dot = 0; dot < 3; dot++) g.FillRectangle(gold, bx + 9 + dot * 9, by + 11, 5, 5);
        }
    }
    // Araları açıksa ikisi birbirinden uzak oturur.
    internal static Rectangle Seat(GameSession s, int index) => s.Companions.Rift && index == 1 ? Seats[1] with { X = 652, Y = 316 } : Seats[index];
}
