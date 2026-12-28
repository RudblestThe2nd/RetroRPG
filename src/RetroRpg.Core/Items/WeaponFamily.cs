using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;

namespace RetroRpg.Core.Items;

// Aynı ustalığı paylaşan silahlar. Kimlik, kataloğun silah kimliğidir; kalite, büyü ve görünen ad aileyi değiştirmez.
public sealed record WeaponFamily(string Id, string Name)
{
    // Ailenin iyi olduğu hedef. Çırak bu hedefe +1 isabet, Deneyimli ayrıca EdgeDamage kadar hasar alır.
    public required string EdgeTarget { get; init; }
    public int EdgeDamage { get; init; } = 1;
    // Usta seviyesinde gelişen teknik ve Büyük Usta'nın kalıcı avantajı.
    public required string ExpertText { get; init; }
    public required string GrandmasterText { get; init; }

    public string PerkText(MasteryRank rank) => rank switch
    {
        MasteryRank.Apprentice => $"{EdgeTarget} isabet +1",
        MasteryRank.Skilled => $"{EdgeTarget} hasar +{EdgeDamage}",
        MasteryRank.Expert => ExpertText,
        MasteryRank.Grandmaster => GrandmasterText,
        _ => "Silahın kendi özelliği"
    };
}

public static class WeaponFamilyCatalog
{
    public static readonly WeaponFamily Dagger = new("dagger", "Hançer")
    {
        EdgeTarget = "Açık ya da canı yarının altındaki hedefe",
        ExpertText = "Hızlı Kesik'in açtığı gedik 1 tur uzun sürer",
        GrandmasterText = "Kritik vuruşun hedefi açık bırakır"
    };
    public static readonly WeaponFamily Rapier = new("rapier", "Meç")
    {
        EdgeTarget = "Silah taşıyan hedefe",
        EdgeDamage = 2,
        ExpertText = "Karşı Hamle'nin karşılığı +2 hasar verir",
        GrandmasterText = "Savun'da ıskalayan yakın düşmana da karşılık verirsin"
    };
    public static readonly WeaponFamily Mace = new("mace", "Gürz")
    {
        EdgeTarget = "Zırhlı hedefe",
        EdgeDamage = 2,
        ExpertText = "Sersemleten Darbe 1 tur erken hazır olur",
        GrandmasterText = "Zırhı kırılmış hedefe +2 hasar"
    };
    public static readonly WeaponFamily Warhammer = new("warhammer", "Savaş Çekici")
    {
        EdgeTarget = "Siperdeki, kalkanlı ya da iri hedefe",
        ExpertText = "Ezici Darbe 1 tur erken hazır olur",
        GrandmasterText = "17 ve üstü zarla vurduğun hedefin dengesi bozulur"
    };
    public static readonly WeaponFamily Greatsword = new("greatsword", "Büyük Kılıç")
    {
        EdgeTarget = "İki ya da daha çok düşman ayaktayken",
        ExpertText = "Güçlü Yarma savunmanı 2 yerine 1 düşürür",
        GrandmasterText = "Ağır Darbe'nin −1 isabet cezası kalkar"
    };
    public static readonly WeaponFamily Crossbow = new("light-crossbow", "Arbalet")
    {
        EdgeTarget = "İlk turda, arka safa ve uzaktan saldırana",
        EdgeDamage = 2,
        ExpertText = "Nişan alırken siper alırsın: AC +2",
        GrandmasterText = "Arbaletle her atışın +1 hasar verir"
    };
    public static readonly WeaponFamily Unarmed = new("unarmed", "Silahsız Dövüş")
    {
        EdgeTarget = "Dengesi bozuk ya da silahını düşürmüş hedefe",
        ExpertText = "Denge Bozma iri hedeflerde de işler",
        GrandmasterText = "Yumruğun d4 yerine d6 vurur"
    };

    public static IReadOnlyList<WeaponFamily> All { get; } = [Dagger, Rapier, Mace, Warhammer, Greatsword, Crossbow, Unarmed];

    public static WeaponFamily? Find(string? id) => All.FirstOrDefault(x => x.Id == id);

    // Boş el silahsız dövüştür. Katalogda olmayan bir silah hiçbir aileye girmez, ustalık da kazandırmaz.
    public static WeaponFamily? Of(Weapon? weapon) => weapon is null ? Unarmed : All.FirstOrDefault(x => x != Unarmed && x.Id == weapon.AssetId);

    // Aile avantajının geçerli olduğu hedef. Önizleme ve gerçek saldırı bu tek kuralı okur.
    public static bool HasEdge(WeaponFamily family, EnemyNpc target, BattleSpot spot) => family.Id switch
    {
        "dagger" => target.IsOpen || target.Health * 2 < target.MaxHealth,
        "rapier" => target.Has(EnemyTraits.Armed),
        "mace" => target.Has(EnemyTraits.Armored),
        "warhammer" => target.Guarding || target.Has(EnemyTraits.Shield) || target.Has(EnemyTraits.Large),
        "greatsword" => spot.Standing >= 2,
        "light-crossbow" => spot.Turn == 1 || spot.Rear || target.AttacksFromRange,
        _ => target.StatusEffects.Has<OffBalanceEffect>() || target.StatusEffects.Has<DisarmedEffect>()
    };
}
