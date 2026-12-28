namespace RetroRpg.Core.Combat;

public sealed record CombatLogEntry(string Text, int Roll, int Bonus, int Target, bool Success);

// Bir saldırının zar atılmadan bilinen bütün sayıları. Önizleme ve gerçek saldırı aynı hesaptan gelir.
public sealed record AttackForecast(int HitBonus, int ArmorClass, int DamageDie, int DamageBonus, int CriticalThreshold, bool Halved)
{
    // Gereken ham zar. Doğal 1 hep ıska, doğal 20 hep isabettir.
    public int Needed => Math.Clamp(ArmorClass - HitBonus, 2, 20);
    public int CriticalFrom => Math.Max(Needed, CriticalThreshold);
    public double HitChance => (21 - Needed) / 20d;
    public int Lowest => Damage(1, false);
    public int Highest => Damage(DamageDie, false);
    public int CriticalLowest => Damage(1, true);
    public int CriticalHighest => Damage(DamageDie, true);
    private int Damage(int face, bool critical) => new DamageResult(face, DamageBonus, critical) { Shielded = Halved }.Total;
}

public sealed class CombatService(IDiceRoller dice)
{
    private readonly IDiceRoller _dice = dice;
    private readonly List<CombatLogEntry> _log = [];
    public IReadOnlyList<CombatLogEntry> Log => _log;

    public InitiativeRoll RollInitiative(ICombatant combatant)
    {
        var result = _dice.RollD20(combatant.InitiativeBonus);
        return new InitiativeRoll(result.RawValue, result.Bonus);
    }

    public AttackRoll Attack(ICombatant attacker, ICombatant defender)
        => Attack(attacker, defender, 0, attacker.DamageDie, 0);

    // Zar atmaz ve hiçbir şeyi değiştirmez.
    public static AttackForecast Forecast(ICombatant attacker, ICombatant defender, int attackAdjustment,
        int damageDie, int damageBonusAdjustment = 0, int criticalThreshold = 20) => new(
        attacker.AttackBonus + attacker.StatusEffects.AttackModifier + attackAdjustment,
        Math.Max(1, defender.ArmorClass + defender.StatusEffects.ArmorModifier),
        Math.Max(2, damageDie),
        Math.Max(0, attacker.DamageBonus + attacker.StatusEffects.DamageModifier + damageBonusAdjustment),
        Math.Clamp(criticalThreshold, 2, 20),
        defender is RetroRpg.Core.Characters.EnemyNpc { ShieldRaised: true });

    public AttackRoll Attack(ICombatant attacker, ICombatant defender, int attackAdjustment,
        int damageDie, int damageBonusAdjustment = 0, int criticalThreshold = 20)
    {
        AttackForecast forecast = Forecast(attacker, defender, attackAdjustment, damageDie, damageBonusAdjustment, criticalThreshold);
        var raw = _dice.RollD20(forecast.HitBonus);
        var attack = new AttackRoll(raw.RawValue, raw.Bonus, forecast.ArmorClass, criticalThreshold);
        _log.Add(new CombatLogEntry(
            $"{attacker.Name}: d20 {attack.RawValue} + {attack.Bonus} = {attack.Total} / AC {attack.TargetArmorClass}",
            attack.RawValue, attack.Bonus, attack.TargetArmorClass, attack.IsHit));

        if (attack.IsHit)
        {
            int sides = forecast.DamageDie;
            DamageResult damage = new(_dice.Roll(sides), forecast.DamageBonus, attack.IsCritical) {
                Sides = sides,
                Shielded = defender is RetroRpg.Core.Characters.EnemyNpc enemy && enemy.ConsumeShield()
            };
            attack.Damage = damage;
            int before = defender.Health;
            defender.ReceiveDamage(damage.Total);
            if (defender is RetroRpg.Core.Characters.PlayerCharacter player)
                attack.Injury = player.Injuries.Struck(attacker.Name, before, damage, attack.RawValue, player.DefenseBonus > 0);
            _log.Add(new CombatLogEntry($"Hasar: {damage.Total}", damage.DieValue, damage.Bonus, 0, true));
        }

        return attack;
    }
}
