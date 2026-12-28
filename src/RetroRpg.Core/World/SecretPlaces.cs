using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Yeri öğrenilmeden haritada görünmeyen durak. Trail tek noktaysa var olan patikanın üstündedir,
// uzunsa oraya yalnız bu yer öğrenilince açılan kısa bir iz gider. Koordinatlar çizimin onda bir pikselidir.
public sealed record SecretPlace(string Name, HexCoordinate Hex, RoadSection Section, Func<StoryProgress, bool> Known, params (int X, int Y)[] Trail);

public static class SecretPlaces
{
    public static readonly SecretPlace[] All =
    [
        new("Aldren Mezarlığı", Echoes.GraveHex, RoadSection.Graveyard, s => Echoes.Heard(s, 8), (15927, 1998)),
        new("Saklı Mağara", Echoes.CaveHex, RoadSection.CaveTrail, Echoes.PathOpen,
            (15927, 1998), (16060, 2040), (16220, 2060), (16370, 2010), (16460, 1900), (16490, 1790)),
        new("Kör Zirve", Dragons.PeakHex, RoadSection.PeakTrail, s => Dragons.Rumored(s, "seralyth"),
            (12128, 1204), (12230, 1090), (12360, 930), (12500, 720), (12610, 480)),
        new("Sesli Krater", Dragons.CraterHex, RoadSection.CraterTrail, s => Dragons.Rumored(s, "kharzeth"),
            (5200, 940), (5090, 930), (4990, 850), (4920, 740)),
        new("Yüksek Koru", Dragons.GroveHex, RoadSection.GroveTrail, s => s.Flags.ContainsKey(RootsQuest.Ending),
            (1376, 7278), (1180, 7270), (960, 7330), (760, 7440), (600, 7520))
    ];
}
