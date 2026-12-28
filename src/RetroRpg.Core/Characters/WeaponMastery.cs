using RetroRpg.Core.Items;

namespace RetroRpg.Core.Characters;

public enum MasteryRank { Novice, Apprentice, Skilled, Expert, Grandmaster }

// Bir savaşın sonunda bir ailenin kazandığı puan ve varsa atlanan seviye.
public sealed record MasteryGain(WeaponFamily Family, int Points, MasteryRank Before, MasteryRank After)
{
    public bool RankUp => After > Before;
}

// Oyuncunun silah ailelerindeki ustalığı. Silaha değil kişiye aittir, silah satılınca ya da değişince kaybolmaz.
// Yalnız puan saklanır. Seviye ve avantaj her okumada puandan hesaplanır.
public sealed class WeaponMastery
{
    // Acemi, Çırak, Deneyimli, Usta, Büyük Usta.
    public static IReadOnlyList<int> Thresholds { get; } = [0, 12, 40, 90, 160];
    public static int Highest => Thresholds[^1];

    private readonly Dictionary<string, int> _points = [];

    public int Points(WeaponFamily family) => _points.GetValueOrDefault(family.Id);
    public MasteryRank Rank(WeaponFamily? family) => family is null ? MasteryRank.Novice : RankAt(Points(family));
    public static MasteryRank RankAt(int points) => (MasteryRank)Thresholds.Count(x => x > 0 && points >= x);

    // Sonraki seviyenin eşiği. Son seviyede null.
    public int? Next(WeaponFamily family) => Rank(family) == MasteryRank.Grandmaster ? null : Thresholds[(int)Rank(family) + 1];

    public static string RankName(MasteryRank rank) => rank switch
    {
        MasteryRank.Apprentice => "Çırak",
        MasteryRank.Skilled => "Deneyimli",
        MasteryRank.Expert => "Usta",
        MasteryRank.Grandmaster => "Büyük Usta",
        _ => "Acemi"
    };

    public MasteryGain Add(WeaponFamily family, int points)
    {
        MasteryRank before = Rank(family);
        int old = Points(family);
        int now = Math.Min(Highest, old + Math.Max(0, points));
        if (now > 0) _points[family.Id] = now;
        return new MasteryGain(family, now - old, before, Rank(family));
    }

    // ---- Büyük Usta'nın silahın kendi sayısına işleyen avantajları ----
    // Panel, çanta, sınıf gücü ve saldırı aynı sayıyı PlayerCharacter üzerinden okur.
    private bool Grandmaster(WeaponFamily family) => Rank(family) == MasteryRank.Grandmaster;
    public int HitWith(Weapon? weapon) => WeaponFamilyCatalog.Of(weapon) == WeaponFamilyCatalog.Greatsword && Grandmaster(WeaponFamilyCatalog.Greatsword) ? 1 : 0;
    public int DamageWith(Weapon? weapon) => WeaponFamilyCatalog.Of(weapon) == WeaponFamilyCatalog.Crossbow && Grandmaster(WeaponFamilyCatalog.Crossbow) ? 1 : 0;
    public int FistDie => Grandmaster(WeaponFamilyCatalog.Unarmed) ? 6 : 4;

    // Bilinmeyen aileler atlanır, bozuk puanlar sınırlanır. Tekrarlanan satırlar toplanmaz, en yükseği geçer.
    public void Restore(IEnumerable<(string? Family, int Points)> saved)
    {
        _points.Clear();
        foreach (var (id, points) in saved)
            if (WeaponFamilyCatalog.Find(id) is { } family && points > Points(family))
                _points[family.Id] = Math.Min(Highest, points);
    }
}
