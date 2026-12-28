using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Tapınakların var olan yerlere bağlandığı tek yer. Altısı bir odada duran nesnedir, ikisi yerleşim tapınağının içindedir.
// Yol kasabalarının tapınağında asıl yer değil, sekizini birden gösteren nişler bulunur.
internal static class FaithDoor
{
    private static readonly Dictionary<string, (string God, Rectangle Spot)> Rooms = new()
    {
        ["08-09"] = ("nymera", new(384, 396, 88, 132)), ["08-02"] = ("tharok", new(124, 326, 80, 64)), ["08-04"] = ("sylvaera", new(396, 396, 128, 128)),
        ["08-12"] = ("vaelith", new(356, 352, 88, 84)), ["05-03"] = ("morveth", new(352, 196, 96, 96)), ["05-10"] = ("chronar", new(392, 350, 96, 96))
    };

    internal static string RoomOf(string god) => Rooms.FirstOrDefault(x => x.Value.God == god).Key ?? "";
    internal static string TempleGod(string? town) => town switch { "amber" => "aharon", "port" => "eryndra", _ => "" };

    internal static (string Name, Rectangle Spot, Func<MainGameForm, GameSession, GameScreen> Open)? InRoom(string room) =>
        Rooms.TryGetValue(room, out var x) ? (Faith.Find(x.God).Object, x.Spot, (host, s) => new FaithScreen(host, s, x.God)) : null;
    internal static void DrawRoom(Graphics g, string room)
    {
        if (Rooms.TryGetValue(room, out var x)) FaithArt.Shrine(g, x.God, x.Spot);
    }

    internal static (string Name, Rectangle Spot, string Tip, Func<MainGameForm, GameSession, GameScreen> Open) InTemple(string? town) => TempleGod(town) switch
    {
        "aharon" => ("Altın terazi", new(344, 236, 112, 118), "Sunağın önüne geç.", (host, s) => new FaithScreen(host, s, "aharon")),
        "eryndra" => ("Denize açılan taraf", new(118, 214, 92, 184), "Kılavuzların uyuduğu arka bölüme geç.", (host, s) => new FaithScreen(host, s, "eryndra")),
        _ => ("Sekiz niş", new(594, 214, 92, 184), "Duvardaki sekiz küçük nişe bak.", (host, s) => new FaithNichesScreen(host, s))
    };
    internal static void DrawTemple(Graphics g, string? town)
    {
        string god = TempleGod(town);
        if (god == "aharon") FaithArt.Symbol(g, god, 344, 242, 7);
        else if (god == "eryndra") { FaithArt.Glow(g, 164, 300, 70, Color.FromArgb(90, 90, 190, 230)); FaithArt.Symbol(g, god, 132, 262, 4); }
        else for (int i = 0; i < Faith.All.Length; i++) FaithArt.Symbol(g, Faith.All[i].Id, 604 + i % 2 * 38, 238 + i / 2 * 36, 2);
    }
}
