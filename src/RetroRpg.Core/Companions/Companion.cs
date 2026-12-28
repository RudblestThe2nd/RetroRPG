using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.World;

// Yoldaşın yaşayan hâli. Bedeni oyuncununkiyle aynı sınıftır, bu yüzden isabet, yara, ustalık ve ekipman ortak kuralla işler.
public sealed class Companion
{
    internal Companion(CompanionData data)
    {
        Data = data;
        Body = new PlayerCharacter(data.Name, data.Gender, RaceCatalog.Find(data.RaceId), ClassCatalog.FindSubclass(data.SubclassId),
            BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats
            {
                Strength = data.Stats[0], Dexterity = data.Stats[1], Constitution = data.Stats[2],
                Intelligence = data.Stats[3], Wisdom = data.Stats[4], Charisma = data.Stats[5]
            }, applyRaceBonuses: false) { Gold = 0 };
        Body.Race.ApplyBonuses(Body.Stats);
        foreach (Item item in Own = data.Kit()) Wear(item);
        Rear = data.StandsBack;
    }

    public CompanionData Data { get; }
    public string Id => Data.Id;
    public string Name => Data.Name;
    public string Faith => Data.Faith;
    public PlayerCharacter Body { get; }
    public CompanionState State { get; internal set; }
    public int Trust { get; internal set; }
    public bool Rear { get; set; }                       // Arka safı istiyor. Yakın silahla kimse arkada duramaz.
    public bool Auto { get; set; }                       // Savaşta hamlesini kendi seçer.
    public IReadOnlyList<Item> Own { get; }
    public List<Item> Given { get; } = [];             // Oyuncunun verdikleri. Ayrılınca geri döner.

    public bool Walks => State == CompanionState.Active;                               // Yanında yürüyor.
    public bool Around => State is CompanionState.Active or CompanionState.Camp;       // Kampın bir parçası.
    public bool Final => State is CompanionState.Gone or CompanionState.Betrayed or CompanionState.Dead;
    // Sarılmamış derin yarayla dövüşen biri yere düşerse kalkamaz. Bu risk önceden her yerde yazar.
    public bool AtRisk => Body.Injuries.Open is not null;

    // Yalnız denetim kullanır.
    public void SetTrustForQa(int trust) => Trust = Math.Clamp(trust, 0, 100);

    public string Mood => Trust switch { < 15 => "Gitmeyi düşünüyor", < 35 => "Mesafeli", < 55 => "Alışıyor", < 75 => "Güveniyor", _ => "Sana canını emanet eder" };

    internal void Wear(Item item)
    {
        Body.Inventory.Add(item);
        if (item is Weapon weapon) Body.Equipment.Equip(weapon, weapon.Slot);
        else if (item is Armor armor) Body.Equipment.Equip(armor, armor.Slot);
    }

    internal static EquipmentSlot? SlotOf(Item item) => item switch { Weapon w => w.Slot, Armor a => a.Slot, _ => null };

    // Oyuncuyla aynı seviyede yürür. Seviye atlayınca oyuncu gibi can kazanır.
    internal void MatchLevel(int level)
    {
        if (Body.Level == level) return;
        int missing = Body.MaxHealth - Body.Health, spent = Body.MaxPowerPoints - Body.PowerPoints;
        Body.RestoreProgression(level, 0, -1);
        Body.RestoreState(Math.Max(1, Body.MaxHealth - missing), 0);
        for (int i = 0; i < spent; i++) Body.TrySpendPowerPoint();
    }
}
