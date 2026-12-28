using RetroRpg.Core.Characters;

namespace RetroRpg.Game.Screens;

// Portre altındaki kısa başlıklar için elle çizilmiş 5×7 piksel harfler.
// C'nin sağ kenarı açık, I'nın iki ucu geniş. Rakamlar da tam piksele oturur.
internal static class CreationStats
{
    private static readonly Dictionary<char, string[]> Glyphs = new()
    {
        ['C'] = [".####","#....","#....","#....","#....","#....",".####"],
        ['A'] = [".###.","#...#","#...#","#####","#...#","#...#","#...#"],
        ['N'] = ["#...#","##..#","##..#","#.#.#","#..##","#..##","#...#"],
        ['T'] = ["#####","..#..","..#..","..#..","..#..","..#..","..#.."],
        ['K'] = ["#...#","#..#.","#.#..","##...","#.#..","#..#.","#...#"],
        ['L'] = ["#....","#....","#....","#....","#....","#....","#####"],
        ['I'] = ["#####","..#..","..#..","..#..","..#..","..#..","#####"],
        ['+'] = [".....","..#..","..#..","#####","..#..","..#..","....."],
        ['-'] = [".....",".....",".....","#####",".....",".....","....."],
        ['0'] = [".###.","#...#","#..##","#.#.#","##..#","#...#",".###."],
        ['1'] = ["..#..",".##..","..#..","..#..","..#..","..#..",".###."],
        ['2'] = [".###.","#...#","....#","...#.","..#..",".#...","#####"],
        ['3'] = ["####.","....#","....#",".###.","....#","....#","####."],
        ['4'] = ["...#.","..##.",".#.#.","#..#.","#####","...#.","...#."],
        ['5'] = ["#####","#....","#....","####.","....#","....#","####."],
        ['6'] = [".###.","#....","#....","####.","#...#","#...#",".###."],
        ['7'] = ["#####","....#","...#.","..#..",".#...",".#...",".#..."],
        ['8'] = [".###.","#...#","#...#",".###.","#...#","#...#",".###."],
        ['9'] = [".###.","#...#","#...#",".####","....#","....#",".###."]
    };

    public static void Draw(Graphics g, UiImages images, PlayerCharacter player, bool choosingRace)
    {
        string race = player.Race.DisplayName.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
        string detail = choosingRace ? $"Hareket {player.Race.Movement}" : player.Class.SubclassName;
        UiTheme.DrawTextCentered(g, race, UiTheme.Heading, CreationLayout.Ivory, new(67, 470, 211, 31));
        UiTheme.DrawTextCentered(g, detail, UiTheme.Body, UiTheme.Text, new(67, 501, 211, 32));
        const string icons = "ui/assets/icons/resources/resource-";
        Stat(g, images, 71, 541, "CAN", player.MaxHealth.ToString(), icons + "health_normal.png", Color.FromArgb(255, 158, 143));
        Stat(g, images, 176, 541, "AC", player.ArmorClass.ToString(), icons + "armor_normal.png", Color.FromArgb(166, 218, 255));
        Stat(g, images, 71, 601, "ATAK", $"{player.AttackBonus:+0;-0;0}", "items/item-pack-01/icons/weapons/03-greatsword.png", CreationLayout.Ivory);
        Stat(g, images, 176, 601, "ALTIN", player.Gold.ToString(), icons + "gold_normal.png", UiTheme.Gold);
    }

    private static void Stat(Graphics g, UiImages images, int x, int y, string label, string value, string icon, Color color)
    {
        UiTheme.DrawPanel(g, images, PanelStyle.StoneWood, new(x, y, 98, 56));
        UiTheme.DrawImageFit(g, images.Get(icon), new(x + 4, y + 14, 28, 28));
        Text(g, label, new(x + 31, y + 5, 59, 20), color, 2);
        Text(g, value, new(x + 31, y + 25, 59, 27), UiTheme.Text, 3);
    }

    private static void Text(Graphics g, string text, Rectangle box, Color color, int size)
    {
        int width = (text.Length * 6 - 1) * size;
        if (UiTheme.ReadingMode || width > box.Width || !text.All(Glyphs.ContainsKey))
        {
            UiTheme.DrawTextCentered(g, text, size == 2 ? UiTheme.Small : UiTheme.Body, color, box);
            return;
        }
        int x = box.X + (box.Width - width) / 2;
        int y = box.Y + (box.Height - 7 * size) / 2;
        using var ink = new SolidBrush(color);
        foreach (char letter in text)
        {
            string[] rows = Glyphs[letter];
            for (int row = 0; row < 7; row++)
            for (int col = 0; col < 5; col++)
                if (rows[row][col] == '#') g.FillRectangle(ink, x + col * size, y + row * size, size, size);
            x += 6 * size;
        }
    }
}
