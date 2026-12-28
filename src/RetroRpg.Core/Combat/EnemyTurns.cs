using RetroRpg.Core.Characters;

namespace RetroRpg.Core.Combat;

public enum EnemyStep { Strikes, Falls, Skips, Flees, Guards }

// Düşman sırasının kuralları. Savaş ekranı ve denge simülasyonu aynı adımları kullanır.
public static class EnemyTurns
{
    // Etkiler işler, süreleri azalır, sonra düşman niyetine göre davranır. Vuruş varsa ayrıca Strike çağrılır.
    public static (EnemyStep Step, IReadOnlyList<StatusTurnResult> Statuses) Begin(EnemyNpc enemy, EnemyAction intent)
    {
        enemy.DefenseBonus = 0;
        IReadOnlyList<StatusTurnResult> statuses = enemy.StatusEffects.AdvanceTurn(enemy);
        if (!enemy.IsAlive) return (EnemyStep.Falls, statuses);
        if (statuses.Any(x => x.SkipsTurn)) return (EnemyStep.Skips, statuses);
        EnemyActionKind kind = Actual(enemy, intent).Kind;
        if (kind == EnemyActionKind.Guard) enemy.DefenseBonus = 2;
        return (kind switch { EnemyActionKind.Guard => EnemyStep.Guards, EnemyActionKind.Flee => EnemyStep.Flees, _ => EnemyStep.Strikes }, statuses);
    }

    // Yerine çivilenmiş düşman kaçamaz, olduğu yerden vurur.
    public static EnemyAction Actual(EnemyNpc enemy, EnemyAction intent) =>
        intent.Kind == EnemyActionKind.Flee && enemy.StatusEffects.Has<PinnedEffect>() ? new("ÇİVİLİ · SALDIRI") : intent;

    // airToll: savaşın havasının bu düşmandan götürdüğü isabet.
    public static (AttackRoll Roll, StatusEffect? Effect) Strike(EnemyNpc enemy, PlayerCharacter player, EnemyAction intent, CombatService combat, int airToll = 0)
    {
        EnemyAction action = Actual(enemy, intent);
        int before = player.Health;
        AttackRoll roll = combat.Attack(enemy, player, action.AttackAdjustment - airToll, Math.Max(2, enemy.DamageDie + action.DamageDieAdjustment),
            action.DamageBonusAdjustment, enemy.Weapon?.CriticalThreshold ?? 20);
        // Can götürmeyen vuruş kanama ya da zehir bırakmaz.
        StatusEffect? effect = roll.IsHit && player.Health < before ? action.EffectOnHit?.Invoke() : null;
        if (effect is not null) player.StatusEffects.Add(effect);
        return (roll, effect);
    }
}
