using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.Characters;

// Bedenin savaşta önemli yanları. Değerler düşmanın çiziminde görünen silah, kalkan, zırh ve ölçüye göre verilir.
[Flags]
public enum EnemyTraits { None = 0, Armed = 1, Shield = 2, Armored = 4, Large = 8, Formless = 16 }

// Savaşılabilen NPC. Bir Npc türüdür; CharacterClass türü değildir, yalnız Class özelliğine sahiptir.
public class EnemyNpc : Npc, ICombatant
{
    public EnemyNpc(string name, string visualAssetId, int maxHealth, int armorClass, CharacterClass characterClass, int rewardGold)
        : base(name, visualAssetId)
    {
        MaxHealth = Math.Max(1, maxHealth);
        Health = MaxHealth;
        BaseArmorClass = armorClass;
        Class = characterClass;
        RewardGold = Math.Max(0, rewardGold);
    }

    public int MaxHealth { get; private set; }
    public int Health { get; private set; }
    public int BaseArmorClass { get; }
    public int DefenseBonus { get; set; }
    public int ArmorClass => BaseArmorClass + DefenseBonus;
    public CharacterClass Class { get; }
    public int RewardGold { get; }
    public int RewardExperience => Math.Max(10, (MaxHealth - _hardened) * 2 + RewardGold);
    public Weapon? Weapon { get; set; }
    public EnemyBehavior Behavior { get; set; } = new AggressiveBehavior();
    public StatusEffectCollection StatusEffects { get; } = new();
    public bool IsAlive => Health > 0;

    public EnemyTraits Traits { get; init; }
    public bool Has(EnemyTraits trait) => (Traits & trait) == trait;
    public bool IsBoss => this is MiniBossNpc or MainBossNpc || VisualAssetId.StartsWith("boss.", StringComparison.Ordinal);
    // Büyücü ve atıcı uzaktan vurur. Yakın dövüşte karşılık verilemez.
    public bool AttacksFromRange => Behavior is CasterBehavior || Weapon?.AssetId is "light-crossbow" or "fate-ray" or "eye-ray";
    public bool Guarding => DefenseBonus > 0 || ShieldRaised;
    // Savunması düşmüş ya da dengesini kaybetmiş.
    public bool IsOpen => StatusEffects.Active.Any(x => x is ExposedEffect or OffBalanceEffect or DisarmedEffect or StunEffect or FrozenEffect or ArmorBreakEffect);

    private int _shieldTurn;
    public bool ShieldRaised { get; private set; }

    public bool CanEscapeAt(int turn) => VisualAssetId != "boss.tropical.blood-orchid-queen" || turn > 2;

    public void PrepareTurn(int turn)
    {
        if (VisualAssetId != "boss.plains.warband-khan" || turn <= _shieldTurn || turn % 3 != 0) return;
        _shieldTurn = turn;
        ShieldRaised = true;
    }

    internal bool ConsumeShield()
    {
        bool raised = ShieldRaised;
        ShieldRaised = false;
        return raised;
    }

    internal void DropGuard()
    {
        DefenseBonus = 0;
        ShieldRaised = false;
    }

    // Karşısında birden çok kişi bulan düşman daha dayanıklı ve serttir. Ödülü değişmez.
    private int _hardened, _pressHit, _pressDamage;
    public bool Hardened => _hardened > 0;
    public void Harden(int health, int hit, int damage)
    {
        if (_hardened > 0 || health <= 0) return;
        _hardened = health;
        MaxHealth += health;
        Health += health;
        (_pressHit, _pressDamage) = (hit, damage);
    }

    public virtual int AttackBonus => Class.AttackBonus() + (Weapon?.AttackBonus ?? 0) + _pressHit;
    public int InitiativeBonus => 0;
    public int DamageBonus => (Weapon?.DamageBonus ?? 0) + _pressDamage;
    // Silahını düşüren düşman yumruğuyla vurur.
    public int DamageDie => StatusEffects.Has<DisarmedEffect>() ? Math.Min(4, Weapon?.DamageDie ?? 4) : Weapon?.DamageDie ?? 4;

    public void ReceiveDamage(int amount) => Health = Math.Max(0, Health - Math.Max(0, amount));

    public override string Interact() => $"{Name} saldırmaya hazırlanıyor.";
}
