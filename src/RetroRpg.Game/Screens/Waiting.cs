using RetroRpg.Core.Combat;

namespace RetroRpg.Game.Screens;

// Oyuncuyu bekleyen sayfaların ortak işareti: küçük bir ok ve kısayol.
internal static class ContinueMark
{
    public const string Press = "TIKLA VEYA ENTER";

    public static void Draw(Graphics g, Rectangle area, string text = Press)
    {
        UiTheme.DrawTextCentered(g, text, UiTheme.Small, UiTheme.Gold, area);
        int half = (int)Math.Ceiling(g.MeasureString(text, UiTheme.Small).Width) / 2;
        int x = area.X + area.Width / 2 + half + 10, y = area.Y + area.Height / 2;
        using var gold = new SolidBrush(UiTheme.Gold);
        g.FillPolygon(gold, new Point[] { new(x - 6, y - 4), new(x + 6, y - 4), new(x, y + 5) });
    }
}

// Zar pencerelerinin ortak kuralı: basış dönen zarı durdurur, duran zar oyuncu basana kadar kalır.
internal static class DiceWait
{
    private const int LandedTick = 6;                  // RollingD20 bu karede yerine oturur.
    private const int LandedMs = 1430;
    public const int ReadyMs = 1760;                   // Yazılı zar pencerelerinde sonucun açıldığı an.

    public static int Hurry(int ticks) => Math.Min(ticks, LandedTick);
    public static long Hurry(long startedAt) => Math.Min(startedAt, Environment.TickCount64 - LandedMs);

    // Duran zarın altında: varsa doğal 1 ya da 20 kuralı ve devam işareti.
    public static void Footer(Graphics g, UiImages images, D20Roll roll)
    {
        string rule = Natural(roll);
        var strip = new Rectangle(220, 678, 360, rule == "" ? 34 : 58);
        UiTheme.DrawPanel(g, images, PanelStyle.Stone, strip);
        if (rule != "") UiTheme.DrawTextCentered(g, rule, UiTheme.Small, UiTheme.Text, new(strip.X, strip.Y + 5, strip.Width, 24));
        ContinueMark.Draw(g, new(strip.X, strip.Bottom - 30, strip.Width, 26));
    }

    public static string Sum(D20Roll roll) => $"Zar {roll.RawValue} {roll.Bonus:+#;−#;+0} = {roll.Total}";
    public static string Result(D20Roll roll, int difficulty, bool passed) =>
        $"{Sum(roll)}   ·   Zorluk {difficulty}   ·   {(passed ? "Başarılı" : "Başarısız")}";
    // Toplam ile sonuç uyuşmuyor gibi görünmesin.
    public static string Natural(D20Roll roll) => roll.IsNaturalOne ? "Doğal 1 her zaman başarısızdır."
        : roll.IsNaturalTwenty ? "Doğal 20 her zaman başarılıdır." : "";
}
