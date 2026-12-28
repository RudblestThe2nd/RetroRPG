using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.Combat;

// Strike tek hedefe vurur. Counter savunmaya geçip karşılık bekler. Sweep ulaşılan herkese ayrı ayrı vurur.
// Aim ilk seçişte nişan alır, ikincisinde vurur.
public enum TechniqueKind { Strike, Counter, Sweep, Aim }

// Ustalıkla açılan etkin teknik. Silahın doğuştan özelliği (WeaponTechnique) ayrıca işlemeye devam eder.
// Hit, Die ve Damage normal saldırıya göre farktır. Wait, kullanımdan sonra beklenecek oyuncu turudur.
public sealed record ActiveTechnique(string Id, string Name, WeaponFamily Family, MasteryRank Needs, TechniqueKind Kind,
    int Hit, int Die, int Damage, int Wait, string Description)
{
    // Nişanlı atış iki tur ister: biri nişan, biri atış. Öteki teknikler bir turdur.
    public int Turns => Kind == TechniqueKind.Aim ? 2 : 1;

    // Bir düşman turu boyunca savunmaya eklenen ya da eksilen AC.
    public int GuardShift { get; init; }
    // Siperi ve kaldırılmış kalkanı yok sayıp dağıtır.
    public bool BreaksGuard { get; init; }
    // Vurunca hedefin açığını kapatır, aynı gedik iki kez kullanılmaz.
    public bool SpendsOpening { get; init; }

    // Hedef uygun değilse nedeni, uygunsa null.
    public Func<EnemyNpc, string?> Refuses { get; init; } = _ => null;
    // Etki bu hedefte zayıf kalıyorsa kısa açıklaması.
    public Func<EnemyNpc, string?> Resisted { get; init; } = _ => null;
    // İsabetin hedefte bıraktığı etki.
    public Func<EnemyNpc, StatusEffect?> Leaves { get; init; } = _ => null;
}

public static class ActiveTechniqueCatalog
{
    private const string NoWeapon = "Bu hedef silah taşımıyor.";
    private const string AlreadyDisarmed = "Bu hedef silahını zaten düşürdü.";

    // Usta seviyesinin geliştirdiği sayı burada, tekniğin tanımında değişir.
    public static IReadOnlyList<ActiveTechnique> For(WeaponFamily? family, MasteryRank rank)
    {
        if (family is null) return [];
        bool expert = rank >= MasteryRank.Expert;
        ActiveTechnique First(string id, string name, TechniqueKind kind, int hit, int die, int damage, int wait, string text) =>
            new(id, name, family, MasteryRank.Apprentice, kind, hit, die, damage, wait, text);
        ActiveTechnique Second(string id, string name, TechniqueKind kind, int hit, int die, int damage, int wait, string text) =>
            new(id, name, family, MasteryRank.Skilled, kind, hit, die, damage, wait, text);

        return family.Id switch
        {
            "dagger" =>
            [
                First("quick-cut", "Hızlı Kesik", TechniqueKind.Strike, 2, 0, -2, 2,
                    $"Az hasar verir, hedefte {(expert ? 2 : 1)} tur süren bir gedik açar: AC −1. Açık Yakala bu gediği kullanır.")
                    with { Leaves = _ => new ExposedEffect(expert ? 3 : 2) },
                Second("find-opening", "Açık Yakala", TechniqueKind.Strike, 1, 2, 3, 0,
                    "Yalnız açık, dengesiz, sersem, donmuş, silahsız ya da zırhı kırık hedefe. Vurunca gedik kapanır.")
                    with { SpendsOpening = true, Refuses = x => x.IsOpen ? null : "Hedef açık vermiyor. Önce Hızlı Kesik ile gedik aç." }
            ],
            "rapier" =>
            [
                First("riposte", "Karşı Hamle", TechniqueKind.Counter, 2, 0, expert ? 4 : 2, 2,
                    "AC +2 ile savunursun. Yakın saldırı seni ıskalarsa hemen karşılık verirsin. Tur başına tek karşılık.")
                    with { GuardShift = 2 },
                Second("rapier-disarm", "Silahsızlandırma", TechniqueKind.Strike, -1, -2, 0, 4,
                    "Silahı elinden düşürür: 2 saldırı boyunca isabeti −2, hasar zarı en çok d4.")
                    with { Refuses = CanDisarm, Leaves = _ => new DisarmedEffect() }
            ],
            "mace" =>
            [
                First("armor-crush", "Zırh Kırma", TechniqueKind.Strike, 1, 0, 0, 2,
                    "Zırhlı hedefin zırhını kırar: 2 turun boyunca AC −2. Zırh Ezme ile üst üste binmez.")
                    with { Refuses = x => !x.Has(EnemyTraits.Armored) ? "Bu hedefin kırılacak zırhı yok." : null, Leaves = _ => new ArmorBreakEffect(3) },
                Second("stunning-blow", "Sersemleten Darbe", TechniqueKind.Strike, -1, 0, 0, expert ? 3 : 4,
                    "Hedef sıradaki turunu kaçırır. Baş düşman sersemlemez, yalnız dengesi bozulur.")
                    with { Refuses = CanShake("sersemletmek"), Leaves = Stagger, Resisted = x => x.IsBoss ? "Baş düşman sersemlemez" : null }
            ],
            "warhammer" =>
            [
                First("shield-break", "Kalkan Kırma", TechniqueKind.Strike, 0, 0, 2, 2,
                    "Siperi ve kalkanı dağıtarak vurur, siper AC'si sayılmaz. İsabet 1 turun boyunca AC −2 bırakır.")
                    with { BreaksGuard = true, Refuses = x => x.Guarding || x.Has(EnemyTraits.Shield) ? null : "Hedef siperde değil, kalkanı da yok.", Leaves = _ => new ArmorBreakEffect() },
                Second("crushing-blow", "Ezici Darbe", TechniqueKind.Strike, -3, 4, 3, expert ? 2 : 3,
                    "Bütün ağırlığınla indirirsin. Çok hasar verir, zor isabet eder.")
            ],
            "greatsword" =>
            [
                First("great-cleave", "Güçlü Yarma", TechniqueKind.Strike, -3, 4, 3, 2,
                    $"Kılıcı ardına kadar savurursun. Düşman turunda kendi savunman düşer: AC −{(expert ? 1 : 2)}.")
                    with { GuardShift = expert ? -1 : -2 },
                Second("wide-swing", "Geniş Savuruş", TechniqueKind.Sweep, -1, -4, -1, 2,
                    "Ulaştığın bütün düşmanlara ayrı zarla vurur. Ön safın koruduğu hedefe erişmez. En az iki hedef ister.")
            ],
            "light-crossbow" =>
            [
                First("aimed-shot", "Hedefli Atış", TechniqueKind.Aim, 4, 4, 4, 0,
                    $"Bir tur nişan alırsın{(expert ? ", o turda AC +2" : "")}. Sonraki atış bu isabet ve hasarla çıkar. Hedef değişirse nişan bozulur.")
                    with { GuardShift = expert ? 2 : 0 },
                Second("pinning-shot", "Sabitleyici Atış", TechniqueKind.Strike, -1, -2, 0, 3,
                    "Hedefi yerine çiviler: 2 tur kaçamaz ve isabeti −3.")
                    with { Refuses = x => x.Has(EnemyTraits.Formless) ? "Bu varlığın çivilenecek bedeni yok." : x.Has(EnemyTraits.Large) ? "Bu bedeni bir ok yerinde tutamaz." : null, Leaves = _ => new PinnedEffect() }
            ],
            _ =>
            [
                First("off-balance", "Denge Bozma", TechniqueKind.Strike, 1, 0, 0, 1,
                    "Hedefi sendeletir: sıradaki saldırısında isabet −3, senin sonraki turunda AC −2.")
                    with { Refuses = CanTopple(expert), Leaves = _ => new OffBalanceEffect() },
                Second("grapple-disarm", "Silahsızlandırma", TechniqueKind.Strike, -1, 0, 0, 4,
                    "Silahı elinden kaparsın: 2 saldırı boyunca isabeti −2, hasar zarı en çok d4. İri hedefe uymaz.")
                    with { Refuses = x => CanDisarm(x) ?? (x.Has(EnemyTraits.Large) ? "Bu kadar iri birinin silahını elle alamazsın." : null), Leaves = _ => new DisarmedEffect() }
            ]
        };
    }

    private static string? CanDisarm(EnemyNpc target) =>
        !target.Has(EnemyTraits.Armed) ? NoWeapon : target.StatusEffects.Has<DisarmedEffect>() ? AlreadyDisarmed : null;

    private static Func<EnemyNpc, string?> CanShake(string verb) => target =>
        target.Has(EnemyTraits.Formless) ? $"Bu varlığın {verb} için bedeni yok."
        : target.Has(EnemyTraits.Large) ? $"Bu yaratık {verb} için fazla büyük." : null;

    private static Func<EnemyNpc, string?> CanTopple(bool expert) => target =>
        target.Has(EnemyTraits.Formless) ? "Bu varlığın bozulacak dengesi yok."
        : target.Has(EnemyTraits.Large) && !expert ? "Bu yaratık dengesini bozmak için fazla büyük." : null;

    // Baş düşman tur kaybetmez, yalnız dengesi bozulur. Kontrol zinciri kurulamaz.
    private static StatusEffect Stagger(EnemyNpc target) => target.IsBoss ? new OffBalanceEffect() : new StunEffect();
}
