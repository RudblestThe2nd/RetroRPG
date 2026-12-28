using System.Text.Json;
using RetroRpg.Core.Common;

namespace RetroRpg.Game;

internal enum MusicTrack { Menu, Story, Death, Settlement, Desert, Harbor, Inn, Journey, Snow, Dark, Camp, Combat }

internal sealed record AudioSettingsData(int MusicVolume = 50, int EffectsVolume = 75);

// Oyunun müziği. Gerçek parçalardır, kaynakları müzik klasöründeki KAYNAKLAR.txt dosyasında.
// Parça değişince eskisi yumuşakça susar. Aynı parçaya dönülünce kaldığı yerden sürer.
internal sealed class GameMusic : IDisposable
{
    internal const string Folder = "assets/final-production-v6/audio/music";
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 100 };
    private MusicTrack? _current;

    internal SoundLayer Layer { get; }
    public int Volume { get; private set; } = 50;

    public GameMusic(string folder, bool suppressPlayback)
    {
        Layer = new(folder, overlap: 1.5, resume: file => file != FileOf(MusicTrack.Death));
        _clock.Tick += (_, _) => Layer.Step(_current is { } track && Volume > 0 ? FileOf(track) : "", 1, Volume / 100d);
        if (!suppressPlayback) _clock.Start();
    }

    public void SetVolume(int volume) => Volume = Math.Clamp(volume, 0, 100);
    public void Play(MusicTrack track) => _current = track;
    public void Pause() => _current = null;
    // Üstü örtülen ekranın müziği, örtü kalkınca aynı yerden sürer.
    internal MusicTrack? Current { get => _current; set => _current = value; }

    internal static string FileOf(MusicTrack track) => track switch
    {
        MusicTrack.Menu => "theme",
        MusicTrack.Settlement => "town",
        MusicTrack.Combat => "battle",
        _ => track.ToString().ToLowerInvariant()
    };

    public static MusicTrack ForBiome(Biome biome) => biome switch
    {
        Biome.Snow or Biome.Mountain => MusicTrack.Snow,
        Biome.Swamp or Biome.Underground or Biome.Volcanic or Biome.Corrupted => MusicTrack.Dark,
        Biome.Desert => MusicTrack.Desert,
        _ => MusicTrack.Journey
    };

    // Çöl şehirlerinin ve limanların kendi müziği vardır.
    public static MusicTrack ForTown(string town) => town switch
    {
        "amber" or "salt" or "aqueduct" => MusicTrack.Desert,
        "port" or "coral" or "bay" => MusicTrack.Harbor,
        _ => MusicTrack.Settlement
    };

    public static AudioSettingsData LoadSettings(string path)
    {
        try
        {
            return File.Exists(path)
                ? JsonSerializer.Deserialize<AudioSettingsData>(File.ReadAllText(path)) ?? new AudioSettingsData()
                : new AudioSettingsData();
        }
        catch { return new AudioSettingsData(); }
    }

    public static void SaveSettings(string path, AudioSettingsData settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
    }

    public void Dispose()
    {
        _clock.Dispose();
        Layer.Dispose();
    }
}
