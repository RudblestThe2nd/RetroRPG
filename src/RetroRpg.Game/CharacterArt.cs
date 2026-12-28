using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Rendering;

namespace RetroRpg.Game;

// Oyuncu karakterinin portre, harita tokenı ve runtime animasyon karelerinin yolları.
internal static class CharacterArt
{
    public static string HunterFrame(string pose) =>
        pose == "attack" ? "characters/justice-v1/hunter-attack.png" : "characters/justice-v1/hunter-idle.png";
    public static string CampFrame(string raceId, Gender gender, bool sleeping) =>
        $"characters/camp-poses-v1/{raceId}-{gender.ToString().ToLowerInvariant()}-{(sleeping ? "sleep" : "sit")}.png";
    public const int PortraitCount = 12;
    public static int CountFor(string raceId, Gender gender) =>
        raceId == "human" && gender == Gender.Male ? 13 : PortraitCount;
    private static readonly Dictionary<string, CharacterAtlasRuntime?> Runtimes = [];
    public const string WoundFolder = "characters/wounded-poses-v1";
    public static string InjuredFrame(string bodyId, int stage) => $"{WoundFolder}/{bodyId}-injured-{stage}.png";

    // Kısa süre denenen bir seçimden kalmış büyük sayılar ilk portreyi gösterir.
    public static string PortraitPath(string raceId, Gender gender, int index)
    {
        if (index < 1 || index > CountFor(raceId, gender)) index = 1;
        return $"characters/portraits-v2/{raceId}-{gender.ToString().ToLowerInvariant()}-{index:00}.png";
    }

    public static string CompanionPortraitPath(string raceId, Gender gender, int index)
    {
        if (index is < 1 or > PortraitCount) index = 1;
        string g = gender.ToString().ToLowerInvariant();
        return $"characters/face-variants-v1/{raceId}/portraits/{g}/{raceId}-{g}-face-{index:00}-v1.png";
    }

    public static string PawnPath(string raceId, Gender gender) =>
        $"characters/map-pawns/{raceId}-{gender.ToString().ToLowerInvariant()}.png";

    // characters/runtime-v1 manifestinden istenen animasyon karesinin tam yolunu verir.
    public static string FramePath(MainGameForm host, string raceId, Gender gender, CharacterAnimation animation, Direction direction, int frame = 0)
    {
        string key = $"{raceId}.{gender.ToString().ToLowerInvariant()}";
        if (!Runtimes.TryGetValue(key, out CharacterAtlasRuntime? runtime))
        {
            runtime = host.Assets.TryResolve($"character.{key}", out string manifest)
                ? CharacterAtlasRuntime.Load(manifest, Path.Combine(host.GameDesignRoot, "characters", "runtime-v1"))
                : null;
            Runtimes[key] = runtime;
        }
        if (runtime is null) return $"characters/runtime-v1/{raceId}/{gender.ToString().ToLowerInvariant()}/manifest.json";
        RuntimeFrame selected = runtime.Select(animation, direction, frame);
        return Path.Combine(host.GameDesignRoot, "characters", "runtime-v1", selected.RuntimePath);
    }

    public static int FrameCount(MainGameForm host, string raceId, Gender gender, CharacterAnimation animation, Direction direction)
    {
        FramePath(host, raceId, gender, animation, direction);
        string key = $"{raceId}.{gender.ToString().ToLowerInvariant()}";
        return Runtimes[key]?.Frames.Count(x => x.Animation == animation && x.Direction == direction) ?? 1;
    }
}
