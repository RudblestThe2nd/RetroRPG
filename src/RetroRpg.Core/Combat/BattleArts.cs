using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Combat;

// Bir saldırı seçiminin normal vuruşa göre farkı. Teknik boşsa dört temel saldırıdan biridir.
public sealed record AttackMove(string Name, int Hit, int Die, int Damage, ActiveTechnique? Technique = null);

// Savaş alanının bir seçim için önemli yanları. Ekran ve denge simülasyonu aynı bilgiyi verir.
public sealed record BattleSpot(int Turn = 1, int Standing = 1, bool Rear = false, string? Blocker = null)
{
    public int HitBonus { get; init; }           // Hikâye savaşlarında Yol Taşı ışığı.
    public int DamageBonus { get; init; }
    public int Reachable { get; init; } = 1;     // Yakın silahla ulaşılan düşman sayısı.
    public bool MeleeThreat { get; init; } = true;
    public Sky Air { get; init; } = Sky.Clear;   // Savaş başlarken ölçülen hava, savaş boyunca değişmez.
    public bool Ambush { get; init; }            // Pusuyu önce sen gördün. Düşman davranana kadar sürer.
    public const int AmbushHit = 10, AmbushDamage = 5;
    public int OpeningHit => Ambush ? AmbushHit : 0;
    public int OpeningDamage => Ambush ? AmbushDamage : 0;
}

// Çözülmüş bir oyuncu vuruşu. Zar bir kez atılmıştır, ekran yalnız gösterir.
public sealed record StrikeResult(AttackRoll Roll, int Lost, IReadOnlyList<StatusEffect> Effects)
{
    public string? Resisted { get; init; } // Tekniğin asıl etkisi bu hedefe işlemediyse nedeni.
}

// Oyuncunun tek bir savaştaki saldırıları: temel vuruşlar, teknikler, bekleme süreleri, nişan, karşılık ve ustalık defteri.
// Savaşla birlikte biter. Kayda yazılmaz, yarıda kalan savaş baştan başlar.
public sealed class BattleArts(PlayerCharacter player, CombatService combat)
{
    private readonly Dictionary<string, int> _ready = []; // Tekniğin yeniden kullanılabileceği tur.
    private EnemyNpc? _aimedAt;
    public BattlePractice Practice { get; } = new();
    public bool CounterReady { get; private set; }

    public WeaponFamily? Family => WeaponFamilyCatalog.Of(player.EquippedWeapon);
    public MasteryRank Rank => player.Mastery.Rank(Family);
    public IReadOnlyList<ActiveTechnique> Techniques => ActiveTechniqueCatalog.For(Family, Rank);
    private int Critical => player.EquippedWeapon?.CriticalThreshold ?? 20;
    private bool Grandmaster(WeaponFamily family) => Family == family && Rank == MasteryRank.Grandmaster;

    public IReadOnlyList<AttackMove> Basics =>
    [
        new("NORMAL SALDIRI", 0, player.DamageDie, 0),
        new("KESİN VURUŞ", 2, SmallerDie, 0),
        new("GÜÇLÜ VURUŞ", -2, player.DamageDie + 2, 1),
        new("HIZLI VURUŞ", 1, SmallerDie, 0)
    ];
    private int SmallerDie => Math.Max(4, player.DamageDie - 2);

    public AttackMove MoveOf(ActiveTechnique technique) =>
        new(technique.Name, technique.Hit, Math.Max(4, player.DamageDie + technique.Die), technique.Damage, technique);

    // ---- Önizleme. Zar atmaz, hiçbir şeyi değiştirmez. ----

    public bool HasEdge(EnemyNpc target, BattleSpot spot) =>
        Family is { } family && Rank >= MasteryRank.Apprentice && WeaponFamilyCatalog.HasEdge(family, target, spot);

    private (int Hit, int Damage) Adjust(AttackMove move, EnemyNpc target, BattleSpot spot)
    {
        bool edge = HasEdge(target, spot);
        int hit = move.Hit + spot.HitBonus + spot.OpeningHit + (edge ? 1 : 0) - AirToll(spot, Family == WeaponFamilyCatalog.Crossbow);
        int damage = move.Damage + spot.DamageBonus + spot.OpeningDamage + (edge && Rank >= MasteryRank.Skilled ? Family!.EdgeDamage : 0);
        if (Grandmaster(WeaponFamilyCatalog.Mace) && target.StatusEffects.Has<ArmorBreakEffect>()) damage += 2;
        return (hit, damage);
    }

    public AttackForecast Preview(AttackMove move, EnemyNpc target, BattleSpot spot)
    {
        var (hit, damage) = Adjust(move, target, spot);
        AttackForecast forecast = CombatService.Forecast(player, target, hit, move.Die, damage, Critical);
        // Siperi dağıtan teknik, siperin AC'sini ve kalkanın yarıya indirmesini görmez.
        return move.Technique is { BreaksGuard: true }
            ? forecast with { ArmorClass = forecast.ArmorClass - target.DefenseBonus, Halved = false } : forecast;
    }

    // Havanın bu saldırıdan götürdüğü isabet. Göz yarasıyla toplanmaz.
    public int AirToll(BattleSpot spot, bool ranged) => spot.Air.Toll(ranged, player.Injuries.Ranged);

    private int PowerHit(AttackClassPower power, BattleSpot spot) => power.HitAdjustment(player) + spot.HitBonus + spot.OpeningHit - AirToll(spot, power.IsRanged);

    public AttackForecast PreviewPower(AttackClassPower power, EnemyNpc target, BattleSpot spot) =>
        CombatService.Forecast(player, target, PowerHit(power, spot), power.DamageDie(player), power.DamageBonusAdjustment + spot.DamageBonus + spot.OpeningDamage);

    public int WaitLeft(ActiveTechnique technique, int turn) => Math.Max(0, _ready.GetValueOrDefault(technique.Id) - turn);
    public bool Aimed(EnemyNpc target) => _aimedAt == target && target.IsAlive;

    // Teknik şu anda neden kullanılamaz? Kullanılabiliyorsa null. Düğme, açıklama ve kural bu tek yanıtı okur.
    public string? Block(ActiveTechnique technique, EnemyNpc target, BattleSpot spot)
    {
        if (Rank < technique.Needs) return $"{WeaponMastery.RankName(technique.Needs)} seviyesine ulaşmalısın.";
        if (!target.IsAlive) return "Bu düşman yerde.";
        if (WaitLeft(technique, spot.Turn) is > 0 and int wait) return $"Tekrar kullanmak için {wait} tur bekle.";
        if (technique.Kind == TechniqueKind.Sweep) return spot.Reachable < 2 ? "Ulaşabildiğin ikinci bir düşman yok." : null;
        if (technique.Kind == TechniqueKind.Counter) return spot.MeleeThreat ? null : "Yakından saldıran düşman yok.";
        if (spot.Blocker is { } guard) return $"Ön saftaki düşmanı aşmalısın: {guard}.";
        return technique.Refuses(target);
    }

    // ---- Eylemler ----

    // Bedeli öder: bekleme başlar, savunma değişir, nişan ya da karşılık hazırlanır. Uygun değilse hiçbir şey harcanmaz.
    public bool Use(ActiveTechnique technique, EnemyNpc target, BattleSpot spot)
    {
        if (Block(technique, target, spot) is not null) return false;
        if (technique.Wait > 0) _ready[technique.Id] = spot.Turn + 1 + technique.Wait;
        bool aiming = technique.Kind == TechniqueKind.Aim && !Aimed(target);
        if (technique.Kind != TechniqueKind.Aim || aiming)
            player.DefenseBonus = technique.GuardShift > 0 ? technique.GuardShift - player.Injuries.Guard : technique.GuardShift;
        if (aiming) _aimedAt = target;
        if (technique.Kind == TechniqueKind.Counter) CounterReady = true;
        return true;
    }

    // Temel saldırıyı, tekniği ya da karşılığı çözer. Ölü ya da korunan hedefe zar atılmaz.
    public StrikeResult? Strike(AttackMove move, EnemyNpc target, BattleSpot spot)
    {
        if (!target.IsAlive || spot.Blocker is not null) return null;
        var (hit, damage) = Adjust(move, target, spot);
        if (move.Technique is { BreaksGuard: true }) target.DropGuard();
        _aimedAt = null;
        int before = target.Health;
        AttackRoll roll = combat.Attack(player, target, hit, move.Die, damage, Critical);
        int lost = before - target.Health;
        Practice.Record(Family, target, roll, lost, move.Technique is not null);
        return new StrikeResult(roll, lost, LeaveEffects(move, target, roll))
        {
            Resisted = roll.IsHit && target.IsAlive ? move.Technique?.Resisted(target) : null
        };
    }

    // Silahın kendi özelliği, tekniğin etkisi ve Büyük Usta payı. Aynı etki yinelenirse yalnız süresi yenilenir.
    private IReadOnlyList<StatusEffect> LeaveEffects(AttackMove move, EnemyNpc target, AttackRoll roll)
    {
        if (!roll.IsHit || !target.IsAlive) return [];
        if (move.Technique is { SpendsOpening: true })
        {
            target.StatusEffects.Remove("exposed");
            target.StatusEffects.Remove("off-balance");
        }
        var effects = new List<StatusEffect>();
        void Leave(StatusEffect? effect)
        {
            if (effect is null) return;
            target.StatusEffects.Add(effect);
            if (effects.All(x => x.Id != effect.Id)) effects.Add(effect);
        }
        Leave(move.Technique?.Leaves(target));
        Leave(player.EquippedWeapon?.Technique.EffectOnHit(roll));
        if (Grandmaster(WeaponFamilyCatalog.Dagger) && roll.IsCritical) Leave(new ExposedEffect());
        if (Grandmaster(WeaponFamilyCatalog.Warhammer) && roll.RawValue >= 17 && !target.Has(EnemyTraits.Large) && !target.Has(EnemyTraits.Formless))
            Leave(new OffBalanceEffect());
        return effects;
    }

    // Sınıf gücü kendi sayılarını korur, ustalık ona ek bonus vermez. Gerçekten eldeki silahla vuran güç o aileyi çalıştırır.
    public StrikeResult StrikePower(AttackClassPower power, EnemyNpc target, BattleSpot spot)
    {
        _aimedAt = null;
        int before = target.Health;
        AttackRoll roll = combat.Attack(player, target, PowerHit(power, spot), power.DamageDie(player),
            power.DamageBonusAdjustment + spot.DamageBonus + spot.OpeningDamage);
        int lost = before - target.Health;
        if (power.UsesWeapon(player)) Practice.Record(Family, target, roll, lost, technique: false);
        return new StrikeResult(roll, lost, []);
    }

    // Büyük Usta meç kullanırken düz savunmadan da karşılık verir.
    public void Guard() { if (Grandmaster(WeaponFamilyCatalog.Rapier)) CounterReady = true; }

    // Seni ıskalayan yakın saldırıya tek karşılık. Hazırlık burada harcanır, düşman karşılığa karşılık veremez.
    public AttackMove? Counter(EnemyNpc attacker, AttackRoll missed)
    {
        if (!CounterReady || missed.IsHit || attacker.AttacksFromRange || !attacker.IsAlive || !player.IsAlive) return null;
        CounterReady = false;
        return Techniques.FirstOrDefault(x => x.Kind == TechniqueKind.Counter) is { } riposte ? MoveOf(riposte) : null;
    }

    public void EndRound() => CounterReady = false;
    public void DropAim() => _aimedAt = null;
}

// Savaş boyunca tutulan vuruş defteri. Puan ancak kazanılan savaşın sonunda karaktere geçer.
public sealed class BattlePractice
{
    public const int VictoryPoints = 2;
    private readonly Dictionary<EnemyNpc, Dictionary<WeaponFamily, int>> _hits = [];
    private bool _finished;

    // Bir düşmanın öğretebileceği en çok puan. Zayıf düşmanı oyalamak daha fazlasını vermez.
    public static int Limit(EnemyNpc enemy) => Math.Clamp(2 + enemy.MaxHealth / 10, 3, 6);

    // Can götüren isabet 1, teknikle ya da karşılıkla gelen isabet 2 sayılır. Iska ve boşa vuruş sayılmaz.
    public void Record(WeaponFamily? family, EnemyNpc enemy, AttackRoll roll, int lost, bool technique)
    {
        if (family is null || !roll.IsHit || lost <= 0) return;
        if (!_hits.TryGetValue(enemy, out var tally)) _hits[enemy] = tally = [];
        tally[family] = tally.GetValueOrDefault(family) + (technique ? 2 : 1);
    }

    // Kazanılan savaş bir kez öğretir. Kaçış, ölüm ve yarıda kalan savaşta bu metot hiç çağrılmaz.
    public IReadOnlyList<MasteryGain> Finish(PlayerCharacter player, bool defeatedAny)
    {
        if (_finished) return [];
        _finished = true;
        var earned = new Dictionary<WeaponFamily, int>();
        var used = new Dictionary<WeaponFamily, int>();
        foreach (var (enemy, tally) in _hits)
        {
            foreach (var (family, weight) in tally) used[family] = used.GetValueOrDefault(family) + weight;
            Share(Math.Min(Limit(enemy), tally.Values.Sum()), tally, earned);
        }
        if (defeatedAny && used.Count > 0) Share(VictoryPoints, used, earned);
        return WeaponFamilyCatalog.All.Where(earned.ContainsKey).Select(x => player.Mastery.Add(x, earned[x])).ToArray();
    }

    // Puanı kullanım oranında böler. Artan puan en büyük kesire, eşitlikte çok kullanılana gider.
    private static void Share(int points, Dictionary<WeaponFamily, int> weights, Dictionary<WeaponFamily, int> earned)
    {
        int total = weights.Values.Sum(), given = 0;
        foreach (var (family, weight) in weights)
        {
            int part = points * weight / total;
            earned[family] = earned.GetValueOrDefault(family) + part;
            given += part;
        }
        foreach (var (family, _) in weights.OrderByDescending(x => points * x.Value % total).ThenByDescending(x => x.Value).Take(points - given))
            earned[family]++;
    }
}
