using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Unmet: tanışılmadı. Offered: tanışıldı, teklif açık. Active: yanında. Camp: kamp yükünün başında, savaşa girmez.
// Left: dostça ayrıldı, yerinde bulunup yeniden çağrılabilir. Gone, Betrayed ve Dead geri dönmez.
public enum CompanionState { Unmet, Offered, Active, Camp, Left, Gone, Betrayed, Dead }

// Bir yoldaşın değişmeyen yanı. Güven, can ve durum Companion içindedir.
public sealed record CompanionData(string Id, string Name, string Faith)
{
    public required string FullName { get; init; }
    public required Gender Gender { get; init; }
    public required string RaceId { get; init; }
    public required string SubclassId { get; init; }
    public required int Portrait { get; init; }
    public required int[] Stats { get; init; }          // Güç, Çeviklik, Dayanıklılık, Zekâ, Bilgelik, Karizma. Irk payı üstüne eklenir.
    public required Func<Item[]> Kit { get; init; }     // Kendi eşyası. Oyuncuya geçmez, satılmaz.
    public bool StandsBack { get; init; }               // Silahı uygunsa arka safta başlar.
    public bool DrawsBlows { get; init; }               // Siper alınca yakın saldırıları üstüne çeker.
    public required HexCoordinate Home { get; init; }   // Yanında değilken bulunduğu yer.
    public required string HomeName { get; init; }      // “Kızılburç kapısında” gibi, bulunma hâliyle.
    public required string Role { get; init; }
    public required string Goal { get; init; }
    public required string Limit { get; init; }
    public required string Quest { get; init; }
    public required string QuestItem { get; init; }     // Kişisel görevin taşıdığı eşya. Sahibi giderse oyuncuya kalır.
    public string QuestKey => "companion:" + Id;
}

public static class CompanionCatalog
{
    public const string Edda = "edda", Yurien = "yurien";
    // Aynı anda yanında yürüyebilen en çok kişi.
    public const int MostActive = 2;

    public static CompanionData[] All { get; } =
    [
        new(Edda, "Edda", "tharok")
        {
            FullName = "Edda Hale", Gender = Gender.Female, RaceId = "human", SubclassId = "devotion-paladin", Portrait = 12,
            Stats = [15, 10, 14, 10, 12, 10],
            Kit = () => [Weapon("warhammer", "Köprü Çekici"), new Armor("Kapı Nöbeti Zırhı", 0, 10, 2, EquipmentSlot.Torso)],
            DrawsBlows = true,
            Home = StoryCatalog.Redburg, HomeName = "Kızılburç kapısında",
            Role = "Ön safta durur. Siper alınca yakın saldırılar ona gelir.",
            Goal = "Silinen yolla birlikte kaybolan dokuz askerini bulmak.",
            Limit = "Kimsenin malına el sürdürmez. Verilen sözü bozana güvenmez.",
            Quest = CompanionQuests.Roll, QuestItem = "Yoklama Defteri"
        },
        new(Yurien, "Yurien", "nymera")
        {
            FullName = "Yurien Aevaris", Gender = Gender.Male, RaceId = "elf", SubclassId = "life-cleric", Portrait = 9,
            Stats = [8, 14, 11, 13, 15, 11],
            Kit = () => [Weapon("light-crossbow", "Eski Kervan Arbaleti")],
            StandsBack = true,
            Home = StoryCatalog.Greenford, HomeName = "Yeşilgeçit Hanı’nda",
            Role = "Arka saftan vurur. Şifasını istediğin kişiye verir.",
            Goal = "Üç yüz otuz sekiz yıl önce kaçtığı eve dönmek.",
            Limit = "Silahsız birini korkutursan susmaz. Hastasını yarıda bırakmaz.",
            Quest = CompanionQuests.Bottle, QuestItem = "Etiketsiz Şişe"
        }
    ];

    public static CompanionData Find(string id) => All.Single(x => x.Id == id);
    private static Weapon Weapon(string family, string name) =>
        new(family, name, 0, 5, ItemCatalog.StartingWeapons.First(x => x.AssetId == family).DamageDie);
}
