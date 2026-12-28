using RetroRpg.Core.Common;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.Persistence;

// Amount türe göre anlam kazanır: silahta hasar zarı, zırhta AC bonusu, iksirde iyileştirme,
// Kaderbozan Zırhı'nda kalan son direniş hakkı.
public sealed record ItemSaveData(
    string Kind, string Name, int Value, double Weight,
    string? AssetId = null, int Amount = 0, EquipmentSlot? Slot = null, string? QuestKey = null, bool Equipped = false,
    ItemRarity Rarity = ItemRarity.Common, int Bonus = 0, string? EffectId = null, int Stolen = 0);

// Items, sürüm 1 kayıtlarında yoktur ve null okunur.
public sealed record CharacterSaveData(
    string Name, Gender Gender, string RaceId, string ClassId, string SubclassId, string BackgroundId,
    int Strength, int Dexterity, int Constitution, int Intelligence, int Wisdom, int Charisma,
    int Health, int Gold,
    IReadOnlyList<ItemSaveData>? Items = null,
    int Level = 1,
    int Experience = 0,
    int PowerPoints = -1,
    IReadOnlyList<InjurySaveData>? Injuries = null,
    string? Scar = null,
    IReadOnlyList<MasterySaveData>? Mastery = null);

// Silah ailesi ve puanı. Eski kayıtlarda yoktur ve boş okunur. Seviye ve teknikler yazılmaz, puandan hesaplanır.
public sealed record MasterySaveData(string Family, int Points);

// Yaralar eski kayıtlarda yoktur ve boş okunur. Cezalar yazılmaz, yükleyince yeniden hesaplanır.
public sealed record InjurySaveData(string Part, bool Deep, bool Tended, int Left, string Source);

// Story, sürüm 1 ve 2 kayıtlarında yoktur ve null okunur; oyun güvenli başlangıç değerlerini kurar.
public sealed record GameSaveData(
    int Version,
    CharacterSaveData Character,
    int CurrentQ,
    int CurrentR,
    IReadOnlyList<string> DiscoveredHexes,
    IReadOnlyDictionary<string, string> Flags,
    string StorySlotId,
    DateTimeOffset SavedAt,
    StoryProgressSaveData? Story = null,
    int? RoadKey = null,
    IReadOnlyList<World.CompanionSaveData>? Companions = null);

public sealed record QuestSaveData(
    string Id, QuestStatus Status, IReadOnlyList<string>? CompletedObjectives, string? Note, bool UsedAlternative);

// Sürüm 3 ile gelen hikâye kaydı. Sürüm 4 karakter seviyesi ve sınıf gücünü ekler.
public sealed record StoryProgressSaveData(
    int Chapter,
    string? ActiveNodeId,
    IReadOnlyList<QuestSaveData>? Quests,
    IReadOnlyList<string>? CompletedEvents,
    IReadOnlyDictionary<string, string>? Flags,
    IReadOnlyDictionary<string, int>? Trust,
    IReadOnlyDictionary<string, string>? WaystoneModes,
    bool PurpleGateOpen,
    string? RememberedType,
    string? RememberedName,
    string? RememberedRelation,
    bool ScriptedDefeatPlayed,
    bool FatebreakerGranted,
    bool PrisonerRescued,
    bool MemoryAnchored,
    VaelorState VaelorState,
    IReadOnlyList<string>? UnlockedEndings,
    string? ChosenEnding);
