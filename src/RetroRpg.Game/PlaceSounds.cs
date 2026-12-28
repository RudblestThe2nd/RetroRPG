using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game;

// Hangi yerde, günün hangi saatinde ne duyulur? Buradaki adlar ses klasöründeki dosya adlarıdır.
// Kuş, horoz ve çarşı yalnız gündüz duyulur. Gece cırcır böceği, kurbağa ve uzak köpekler gelir.
// Kışın böcek ve kurbağa da susar, rüzgâr kalır.
internal static class PlaceSounds
{
    private static bool Dark(int hour) => hour is < 6 or >= 18;
    private static bool Late(int hour) => hour is < 6 or >= 22;
    private static bool Morning(int hour) => hour is >= 6 and < 10;

    // Kıyıda ve çölde kış yumuşaktır, ses değişmez.
    private static bool Winter(GameSession s, Climate climate) =>
        s.Weather.Now == Season.Winter && climate is not (Climate.Coast or Climate.Desert);

    internal static string Wild(GameSession s, Biome biome) => Wild(biome, s.Hour, Winter(s, WorldWeather.ClimateOf(s.CurrentHex)));

    // Yerleşimde o yerin kendi sesi, yolda bölgenin sesi duyulur.
    internal static string Here(GameSession s)
    {
        string town = s.Living.TownAt(s.CurrentHex);
        string track = Town(town, s.Hour, Winter(s, WorldWeather.ClimateOf(town)), s.World.WheelStopped);
        return track != "" ? track : Wild(s, s.Map.Get(s.CurrentHex)?.Biome ?? Biome.Plains);
    }

    internal static string Wild(Biome biome, int hour, bool winter) => biome switch
    {
        Biome.Forest => winter ? "pines" : Dark(hour) ? "crickets" : "forest",
        Biome.Swamp => winter ? "winter-wind" : Dark(hour) ? "frogs" : "swamp",
        Biome.Tropical => Dark(hour) ? "waves" : "tropical",
        Biome.Desert => "desert",
        Biome.Snow => "winter-wind",
        Biome.Mountain => "mountain",
        Biome.Volcanic => "volcano",
        Biome.Corrupted => "eerie",
        Biome.Underground => "cave",
        _ => winter ? "winter-wind" : Dark(hour) ? "crickets" : "plains"
    };

    internal static string Town(string town, int hour, bool winter, bool wheelStopped)
    {
        string night = winter ? "winter-wind" : "country-night";
        return town switch
        {
            "greenford" => Dark(hour) ? night : Morning(hour) ? "village-morning" : "village",
            "birch" => Dark(hour) ? night : Morning(hour) ? "rooster" : "village",
            "citadel" => Late(hour) ? night : "city",
            "windmill" => Dark(hour) ? night : "smith",
            "weir" => Dark(hour) || wheelStopped ? Wild(Biome.Swamp, hour, winter) : "mill",
            "reeds" or "roots" => Dark(hour) && !winter ? "frogs" : "pier",
            "port" or "coral" => Dark(hour) ? "pier" : "harbor",
            "bay" => "waves",
            "amber" => Late(hour) ? night : Dark(hour) ? "bazaar-evening" : "bazaar",
            "salt" => Late(hour) ? night : "caravan",
            "glacier" => Late(hour) ? "winter-wind" : "monastery",
            "frost" => "pines",
            "slate" or "lantern" => "mine",
            "ash" => "volcano",
            "aqueduct" => "aqueduct",
            _ => ""
        };
    }

    // Handa öğleden geceye kadar masalar doludur. Gece yarısı ve sabah yalnız ocak duyulur.
    internal static string Inn(int hour) => hour is >= 11 and < 23 ? "tavern" : "campfire";

    // Akşam ezanı bir kez okunur, ardından çarşının sesi sürer.
    internal static string After(string track) => track == "bazaar-evening" ? "bazaar" : track;
}
