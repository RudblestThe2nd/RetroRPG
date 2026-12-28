namespace RetroRpg.Core.Combat;

public abstract class DiceRoll
{
    protected DiceRoll(int sides, int rawValue, int bonus)
    {
        Sides = sides;
        RawValue = rawValue;
        Bonus = bonus;
    }

    public int Sides { get; }
    public int RawValue { get; }
    public int Bonus { get; }
    public int Total => RawValue + Bonus;
}

public class D20Roll(int rawValue, int bonus) : DiceRoll(20, rawValue, bonus)
{
    public bool IsNaturalTwenty => RawValue == 20;
    public bool IsNaturalOne => RawValue == 1;
}

public sealed class AttackRoll(int rawValue, int bonus, int targetArmorClass, int criticalThreshold = 20) : D20Roll(rawValue, bonus)
{
    public int TargetArmorClass { get; } = targetArmorClass;
    public int CriticalThreshold { get; } = Math.Clamp(criticalThreshold, 2, 20);
    public bool IsCritical => RawValue >= CriticalThreshold;
    public bool IsHit => !IsNaturalOne && (IsNaturalTwenty || Total >= TargetArmorClass);
    public DamageResult? Damage { get; internal set; }
    // Bu isabetin açtığı ya da ağırlaştırdığı yara.
    public Characters.Injury? Injury { get; internal set; }
}

public sealed class InitiativeRoll(int rawValue, int bonus) : D20Roll(rawValue, bonus);

public sealed record DamageResult(int DieValue, int Bonus, bool IsCritical)
{
    public int Sides { get; init; }
    public bool Shielded { get; init; }
    public int Total => Math.Max(1, ((IsCritical ? DieValue * 2 : DieValue) + Bonus) / (Shielded ? 2 : 1));
}
