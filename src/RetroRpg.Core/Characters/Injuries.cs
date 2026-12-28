using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.Characters;

public enum BodyPart { Arm, Leg, Ribs, Eye }

// Savaştan sonra da süren yara. Derin yara sarılana kadar iyileşmez, sarılınca hafif yara kadar engeller.
public sealed record Injury(BodyPart Part, bool Deep, bool Tended, int Left, string Source)
{
    public bool Open => Deep && !Tended;
    public int Level => Open ? 2 : 1;
    public int Penalty => 2 * Level;
    public string Region => Part switch { BodyPart.Arm => "Kol", BodyPart.Leg => "Bacak", BodyPart.Ribs => "Kaburga", _ => "Göz" };
    public string Name => Open ? $"Derin {Region.ToLowerInvariant()} yarası" : Tended ? $"Sarılı {Region.ToLowerInvariant()} yarası" : $"{Region} yarası";
    public string Effect => Part switch
    {
        BodyPart.Arm => $"Ağır silahla isabet −{Penalty}",
        BodyPart.Leg => $"Kaçış zarı −{Penalty} · her {LimpEvery}. bölgede yol 1 saat uzar",
        BodyPart.Ribs => $"Dayanıklılık ve kaçış zarı −{Penalty} · Savun’da AC −1",
        _ => $"Menzilli isabet −{Penalty}"
    };
    public string Remedy => Open ? "Sarılmadan iyileşmez: sargı, kamp ya da şifacı"
        : $"{Left} saat kaldı · {(Nights == 1 ? "bir gece uyku yeter" : $"{Nights} gece uyku")}";
    public int Nights => (Left + Injuries.FullNight - 1) / Injuries.FullNight;
    internal int LimpEvery => Open ? 3 : 5;
}

// Yaraların tek sahibi. Cezalar niteliklere yazılmaz, her zar kendi cezasını buradan okur.
public sealed class Injuries(PlayerCharacter owner)
{
    public const int LightHours = 24, DeepHours = 48, RestBonus = 16, FullNight = 8 + RestBonus, Most = 2, FleeDifficulty = 12;
    private readonly List<Injury> _list = [];
    public IReadOnlyList<Injury> All => _list;
    internal int LimpSteps { get; set; }
    public bool Any => _list.Count > 0;
    public string? Scar { get; private set; } // İyileşmiş derin göz yarasının sahibi. Yalnız konuşma ayrıntısıdır.
    public Injury? At(BodyPart part) => _list.FirstOrDefault(x => x.Part == part);
    public Injury? Open => _list.FirstOrDefault(x => x.Open);
    private int Penalty(BodyPart part) => At(part)?.Penalty ?? 0;

    // Tek darbede bu kadar can giderse darbe ağırdır.
    public int HeavyHit => Math.Max(7, (owner.MaxHealth * 2 + 4) / 5);

    // Tek tetikleyici. Yalnız gerçekten can götüren, ayakta bırakan ve zırhın durdurmadığı isabet buradan geçer.
    internal Injury? Struck(string source, int before, DamageResult damage, int raw, bool guarded)
    {
        int lost = before - owner.Health;
        if (lost <= 0 || !owner.IsAlive || damage.Total >= before) return null;
        int weight = (damage.IsCritical ? 1 : 0) + (lost >= HeavyHit ? 1 : 0) - (guarded ? 1 : 0);
        // Bölgeyi atılmış iki zar belirler. Yeni zar atılmaz, sonuç yeniden denenemez.
        return weight <= 0 ? null : Hurt((BodyPart)((raw + damage.DieValue) % 4), weight == 2, source);
    }

    // Aynı bölge ikinci kez yaralanırsa yara derinleşir, sarılmışsa açılır. En çok iki bölge yaralı kalır.
    public Injury? PreviewHurt(BodyPart part, bool deep, string source)
    {
        if (!owner.IsAlive) return null;
        Injury? old = At(part);
        if (old is null && _list.Count >= Most || old is { Open: true }) return null;
        deep |= old is not null;
        return new Injury(part, deep, false, deep ? DeepHours : LightHours, source);
    }

    public Injury? Hurt(BodyPart part, bool deep, string source)
    {
        if (PreviewHurt(part, deep, source) is not { } wound) return null;
        Injury? old = At(part);
        if (old is null) _list.Add(wound);
        else _list[_list.IndexOf(old)] = wound;
        return wound;
    }

    // İlk yardım. Açık yara yoksa hiçbir şey harcanmamalıdır.
    public Injury? Tend(BodyPart? part = null, int shorter = 0)
    {
        if (_list.FirstOrDefault(x => x.Open && (part is null || x.Part == part)) is not { } wound) return null;
        var tended = wound with { Tended = true, Left = Math.Max(1, wound.Left - shorter) };
        _list[_list.IndexOf(wound)] = tended;
        return tended;
    }

    public void Pass(int hours)
    {
        foreach (Injury wound in _list.Where(x => !x.Open).ToArray())
            if (wound.Left <= hours) Heal(wound.Part);
            else _list[_list.IndexOf(wound)] = wound with { Left = wound.Left - hours };
    }

    // Tamamlanan uykunun geçen saatine eklenen payı.
    public void Rest(bool cold = false) => Pass(cold ? RestBonus / 2 : RestBonus);

    public bool Heal(BodyPart part)
    {
        if (At(part) is not { } wound) return false;
        if (wound is { Part: BodyPart.Eye, Deep: true }) Scar = wound.Source;
        if (part == BodyPart.Leg) LimpSteps = 0;
        return _list.Remove(wound);
    }
    public void Clear() { foreach (Injury wound in _list.ToArray()) Heal(wound.Part); }

    // ---- Cezalar ----
    public static bool Heavy(Weapon? weapon) => weapon?.AssetId is "greatsword" or "warhammer";
    public Injury? Hindering(Weapon? weapon) => Heavy(weapon) ? At(BodyPart.Arm) : weapon?.Technique is RangedTechnique ? At(BodyPart.Eye) : null;
    public int Weapon(Weapon? weapon) => Hindering(weapon)?.Penalty ?? 0;
    public int Ranged => Penalty(BodyPart.Eye);
    public int Endurance => Penalty(BodyPart.Ribs);
    // Bacak ve kaburga aynı zarda toplanmaz, ağır olan geçer.
    public Injury? HinderingFlight => new[] { At(BodyPart.Leg), At(BodyPart.Ribs) }.OfType<Injury>().MaxBy(x => x.Penalty);
    public int Flight => HinderingFlight?.Penalty ?? 0;
    public int Guard => At(BodyPart.Ribs) is null ? 0 : 1;

    // passed saat sonra atılacak adım aksar mı? Rota önizlemesi ve yürüyüş aynı hesabı kullanır.
    public bool Limps(int step, int passed = 0) =>
        At(BodyPart.Leg) is { } leg && (leg.Open || leg.Left > passed) && step % leg.LimpEvery == 0;

    public void Restore(IEnumerable<Injury> saved, string? scar)
    {
        LimpSteps = 0;
        _list.Clear();
        _list.AddRange(saved.Where(x => Enum.IsDefined(x.Part)).DistinctBy(x => x.Part).Take(Most)
            .Select(x => x with { Tended = x.Tended && x.Deep, Left = Math.Clamp(x.Left, 1, x.Deep ? DeepHours : LightHours) }));
        Scar = scar;
    }
}
