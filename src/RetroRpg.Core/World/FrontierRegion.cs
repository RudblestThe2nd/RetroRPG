using RetroRpg.Core.Common;

namespace RetroRpg.Core.World;

// Merkez koordinatları haritadaki yapılarla eşleşir. Kimlikler ileride bölge görevlerinde kullanılabilir.
public sealed record FrontierRegion(string Id, string Name, Biome Biome, HexCoordinate Center,
    WorldLocation? Settlement = null)
{
    public static IReadOnlyList<FrontierRegion> All { get; } =
    [
        new("slate-mines", "Arduvaz Ocakları", Biome.Underground, new(-24, -13)),
        new("ash-highlands", "Kül Yaylası", Biome.Volcanic, new(-7, -12)),
        new("glacier-monastery", "Buzul Manastırı", Biome.Snow, new(23, -12)),
        new("frostpine-pass", "Ayazçam Geçidi", Biome.Mountain, new(41, -12)),
        new("lantern-spur", "Fenerli Maden", Biome.Underground, new(-32, -6)),
        new("birch-ford", "Akhuş Geçidi", Biome.Forest, new(-33, 1), new VillageLocation("birch-ford-village", "Akhuş Köyü")),
        new("reed-causeway", "Saz Bentleri", Biome.Swamp, new(-34, 7)),
        new("windmill-steppe", "Yel Değirmeni Ovası", Biome.Plains, new(36, -4), new CastleLocation("windmill-fort", "Yelhisar")),
        new("amber-oasis", "Kehribar Vahası", Biome.Desert, new(30, 7), new TownLocation("amber-market", "Vaha Pazarı")),
        new("mangrove-delta", "Kökler Deltası", Biome.Swamp, new(-35, 14), new VillageLocation("root-delta-village", "Kökiskele")),
        new("coral-crossing", "Mercan Köprüleri", Biome.Tropical, new(-12, 14)),
        new("lantern-bay", "Fener Koyu", Biome.Tropical, new(8, 14)),
        new("red-aqueduct", "Kızıl Su Kemeri", Biome.Desert, new(26, 12)),
    ];

    // Çizimdeki açık su. Köprü, iskele ve sığ geçit hücreleri yürüyüşe açıktır.
    public static bool IsOpenWater(HexCoordinate hex) => hex.R switch
    {
        10 => hex.Q is 0,
        11 => hex.Q is -40 or 0,
        12 => hex.Q is -33 or -4 or -3 or 1 or 3 or 4 or 6 or 7 or 8 or 10,
        13 => hex.Q is -21 or -16 or -7 or 4 or 5 or 6 or 7 or 9 or 10 or 11 or 12 or 13 or 14 or 15 or 16,
        14 => hex.Q is -19 or -2 or 0 or 1 or 2 or 3 or 9 or 10 or 11 or 12,
        15 => hex.Q is -3 or -2 or -1 or 4 or 10,
        16 => hex.Q is -23 or -3 or 3 or 5 or 6 or 7 or 8 or 9 or 10 or 11 or 12 or 13 or 30,
        17 => hex.Q is -13 or -11 or -6 or 5 or 6 or 7 or 8,
        _ => false
    };
}
