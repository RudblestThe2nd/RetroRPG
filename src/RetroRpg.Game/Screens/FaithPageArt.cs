using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Karakter kaydındaki inanç sayfası. Solda sekiz tanrı ve bilinen yerleri, sağda etkin kutsama, kalan süre, kaynağı ve söz.
internal static class FaithPageArt
{
    // Öteki sayfaların başlığında duran kısa hatırlatma.
    internal static void Badge(Graphics g, GameSession s)
    {
        if (Faith.Vow(s) is { } vow)
        {
            FaithArt.Symbol(g, vow.God, 70, 71, 2);
            UiTheme.DrawTextCentered(g, $"{Faith.Find(vow.God).Favor} · {Math.Max(1, vow.Until - s.TotalHours)} saat", UiTheme.Small, UiTheme.Success, new(512, 72, 226, 32));
        }
        else if (Faith.Shadow(s) is { } shadow)
        {
            FaithArt.Symbol(g, shadow.God, 70, 71, 2);
            UiTheme.DrawTextCentered(g, $"{Faith.Find(shadow.God).Shadow} · {Math.Max(1, shadow.Until - s.TotalHours)} saat", UiTheme.Small, UiTheme.Danger, new(512, 72, 226, 32));
        }
    }

    internal static void Draw(Graphics g, UiImages images, GameSession s)
    {
        string current = Faith.Current(s);
        UiTheme.DrawPanel(g, images, PanelStyle.StoneWood, new(54, 135, 306, 560));
        for (int i = 0; i < Faith.All.Length; i++)
        {
            var god = Faith.All[i];
            var row = new Rectangle(64, 145 + i * 68, 286, 63);
            bool known = Faith.Knows(s, god.Id);
            UiTheme.DrawPanel(g, images, PanelStyle.Stone, row);
            if (god.Id == current) { using var pen = new Pen(UiTheme.Gold, 3); g.DrawRectangle(pen, row); }
            FaithArt.Symbol(g, god.Id, row.X + 8, row.Y + 8, 3, unknown: !known);
            UiTheme.DrawWrapped(g, god.Name, UiTheme.Body, god.Id == current ? UiTheme.Gold : UiTheme.Text, new(row.X + 64, row.Y + 5, 110, 22));
            string mark = Faith.Owes(s, god.Id) ? "kefaret" : Faith.Kept(s, god.Id) is > 0 and var kept ? $"{kept} söz" : "";
            UiTheme.DrawTextCentered(g, mark, UiTheme.Small, Faith.Owes(s, god.Id) ? UiTheme.Danger : UiTheme.Success, new(row.X + 176, row.Y + 5, 104, 22));
            UiTheme.DrawLeft(g, known ? god.Place : "Yerini bilmiyorsun.", UiTheme.Small, UiTheme.Small, known ? UiTheme.Text : UiTheme.Muted, new(row.X + 64, row.Y + 26, 216, 36));
        }

        UiTheme.DrawPanel(g, images, PanelStyle.GoldFrame, new(368, 135, 378, 560));
        const int x = 388, width = 338;
        int y = 148;
        void Line(string text, Color color, int height, Font? font = null)
        {
            UiTheme.DrawLeft(g, text, font ?? UiTheme.Small, UiTheme.Small, color, new(x, y, width, height));
            y += height;
        }
        void Head(string text) { y += 6; Line(text, UiTheme.Gold, 24, UiTheme.Body); }

        if (current == "")
        {
            UiTheme.DrawTextCentered(g, "KİMSEYE SÖZ VERMEDİN", UiTheme.Heading, UiTheme.Gold, new(x, y, width, 34));
            y += 44;
            Line("Böyle de olur. Tapınakların hepsinde oturabilir, dinleyebilir, ibadet edebilirsin. O gece kâbus gelmez.", UiTheme.Text, 84, UiTheme.Body);
            Line("Bir kutsama istersen tapınakta yaptığın bir şeyi anlatır, karşılığında bir söz verirsin.", UiTheme.Muted, 66);
        }
        else
        {
            var god = Faith.Find(current);
            FaithArt.Symbol(g, current, x, y, 3);
            UiTheme.DrawTextCentered(g, god.Name.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), UiTheme.Heading, UiTheme.Gold, new(x + 56, y, width - 112, 28));
            UiTheme.DrawTextCentered(g, god.Realm, UiTheme.Small, UiTheme.Text, new(x + 50, y + 28, width - 56, 24));
            y += 58;
            if (Faith.Vow(s) is { } vow)
            {
                Head($"KUTSAMA · {god.Favor}");
                Line(god.Gift + ".", UiTheme.Success, 44);
                Line($"{Faith.TimeLeft(s, vow.Until)} · {Faith.EndsAt(s, vow.Until)}", UiTheme.Text, 24);
                Head("KAYNAĞI");
                Line(Faith.Source(s, vow), UiTheme.Text, 84);
                Head("VERDİĞİN SÖZ");
                Line($"“{god.Vow}”", UiTheme.Text, 44);
                Line(god.How, UiTheme.Muted, 64);
                Line(Faith.VowState(s, vow), vow.Done || god.Needs == 0 ? UiTheme.Success : UiTheme.Gold, 24);
            }
            else
            {
                Head("KUTSAMA");
                Line("Şu an süren bir kutsaman yok. Yeni bir söz için tapınakta anlatmadığın bir şeyi anlat.", UiTheme.Text, 66);
            }
        }
        if (Faith.Shadow(s) is { } shadow)
        {
            Head($"GÖLGE · {Faith.Find(shadow.God).Shadow}");
            Line($"{Faith.Find(shadow.God).ShadowText}, {Faith.TimeLeft(s, shadow.Until)}.", UiTheme.Danger, 24);
        }
        if (Faith.All.FirstOrDefault(d => Faith.Owes(s, d.Id)) is { } debt)
        {
            Head($"KEFARET · {debt.Name}");
            Line($"{debt.Broken} {debt.Place}: {debt.Labor}, {debt.LaborHours} saat.", UiTheme.Text, 66);
        }
    }
}
