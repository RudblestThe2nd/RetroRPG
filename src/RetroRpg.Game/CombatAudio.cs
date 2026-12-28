using System.Media;
using System.IO;

namespace RetroRpg.Game;

// Savaş sesleri küçük retro dalga biçimleri olarak bellekte üretilir. Böylece ses dosyası
// kaybolduğunda sessiz kalan butonlar olmaz ve bütün vuruşlar aynı ses dilini kullanır.
internal enum CombatSound { Dice, Swing, Hit, Critical, Miss, Block, Heal, Victory, BellLow, BellMid, BellHigh, CartBrake, Roar, Gate, Select, PageForward, PageBack, Comb1, Comb2, Comb3, Comb4, Comb5 }

internal static class CombatAudio
{
    private const int SampleRate = 11_025;
    public static int Volume { get; private set; } = 75;
    private static readonly List<MemoryStream> Streams = [];
    private static Dictionary<CombatSound, SoundPlayer> Players = CreatePlayers();

    public static bool Enabled
    {
        get => Volume > 0;
        set => SetVolume(value ? 75 : 0);
    }
    internal static bool SuppressPlayback { get; set; }

    public static void SetVolume(int volume)
    {
        volume = Math.Clamp(volume, 0, 100);
        if (Volume == volume) return;
        Volume = volume;
        foreach (SoundPlayer player in Players.Values) player.Dispose();
        foreach (MemoryStream stream in Streams) stream.Dispose();
        Streams.Clear();
        Players = CreatePlayers();
    }

    public static void Play(CombatSound sound)
    {
        if (!Enabled || SuppressPlayback) return;
        try { Players[sound].Play(); }
        catch { /* Ses aygıtı yoksa oyun devam eder. */ }
    }

    // Müzik kutusunun beş dişi, kalından inceye.
    public static void PlayNote(int tooth) => Play(CombatSound.Comb1 + tooth);

    private static Dictionary<CombatSound, SoundPlayer> CreatePlayers()
    {
        var players = new Dictionary<CombatSound, SoundPlayer>();
        foreach (CombatSound sound in Enum.GetValues<CombatSound>())
        {
            var stream = new MemoryStream(CreateWave(sound));
            var player = new SoundPlayer(stream);
            player.Load();
            Streams.Add(stream);
            players[sound] = player;
        }
        return players;
    }

    internal static byte[] CreateWave(CombatSound sound)
    {
        double seconds = sound switch
        {
            CombatSound.Select => 0.095,
            CombatSound.PageForward or CombatSound.PageBack => 0.17,
            CombatSound.Dice => 0.22,
            CombatSound.Swing => 0.14,
            CombatSound.Hit => 0.16,
            CombatSound.Critical => 0.28,
            CombatSound.Miss => 0.18,
            CombatSound.Block => 0.20,
            CombatSound.Heal => 0.34,
            CombatSound.BellLow or CombatSound.BellMid or CombatSound.BellHigh or (>= CombatSound.Comb1 and <= CombatSound.Comb5) => 0.62,
            CombatSound.CartBrake => 0.84,
            CombatSound.Roar or CombatSound.Gate => 1.5,
            _ => 0.42
        };
        int count = (int)(SampleRate * seconds);
        short[] samples = new short[count];

        for (int i = 0; i < count; i++)
        {
            double t = i / (double)SampleRate;
            double progress = i / (double)Math.Max(1, count - 1);
            double envelope = Math.Pow(1 - progress, sound is CombatSound.Heal or CombatSound.Victory ? 0.45 : 1.8);
            double value = Sample(sound, t, progress) * envelope;
            samples[i] = (short)(Math.Clamp(value, -1, 1) * short.MaxValue * 0.34 * Volume / 100d);
        }

        using var output = new MemoryStream();
        using var writer = new BinaryWriter(output);
        writer.Write("RIFF"u8.ToArray());
        writer.Write(36 + samples.Length * sizeof(short));
        writer.Write("WAVEfmt "u8.ToArray());
        writer.Write(16);
        writer.Write((short)1);
        writer.Write((short)1);
        writer.Write(SampleRate);
        writer.Write(SampleRate * sizeof(short));
        writer.Write((short)sizeof(short));
        writer.Write((short)16);
        writer.Write("data"u8.ToArray());
        writer.Write(samples.Length * sizeof(short));
        foreach (short sample in samples) writer.Write(sample);
        return output.ToArray();
    }

    private static double Sample(CombatSound sound, double t, double progress)
    {
        double Noise(double speed)
        {
            double raw = Math.Sin((t * speed + 1.7) * 12.9898) * 43_758.5453;
            return (raw - Math.Floor(raw)) * 2 - 1;
        }

        double Tone(double frequency) => Math.Sin(Math.Tau * frequency * t);
        double Bell(double hz) => Tone(hz) * 0.72 + Tone(hz * 2.01) * 0.3 + Tone(hz * 3.8) * 0.16 * Math.Exp(-12*t);
        double MenuNote(double first, double second) =>
            Bell(first) * 0.58 * Math.Exp(-35*t) +
            (t < 0.045 ? 0 : Math.Sin(Math.Tau * second * (t - 0.045)) * 0.73);
        return sound switch
        {
            // Ahşap tıkırtısı ve kısa iki sesli menü ezgisi.
            CombatSound.Select => (Tone(365) * 0.55 + Tone(945) * 0.24 + Noise(3000) * 0.18) * Math.Exp(-24*t),
            CombatSound.PageForward => MenuNote(523.25, 784),
            CombatSound.PageBack => MenuNote(587.33, 392),
            CombatSound.BellLow => Bell(261.63),
            CombatSound.BellMid => Bell(392),
            CombatSound.BellHigh => Bell(523.25),
            CombatSound.Comb1 => Bell(1046.5),
            CombatSound.Comb2 => Bell(1174.66),
            CombatSound.Comb3 => Bell(1318.51),
            CombatSound.Comb4 => Bell(1567.98),
            CombatSound.Comb5 => Bell(1760),
            CombatSound.CartBrake => Tone(950 - 290 * progress) * 0.29 + Noise(635) * 0.29 + 0.4 * Tone(93) * Math.Pow(Math.Abs(Tone(6)), 8),
            CombatSound.Roar => Math.Tanh(2 * Tone(89 - progress * 24) + Tone(62)) * 0.66 + Noise(340) * 0.2,
            CombatSound.Gate => Tone(57) * 0.52 + Noise(480) * (0.25 + 0.33 * Math.Abs(Tone(4))) + Tone(123) * 0.18,
            CombatSound.Dice => Noise(1_500) * (0.55 + Math.Abs(Tone(38)) * 0.35) + Tone(120) * 0.18,
            CombatSound.Swing => Tone(980 - 700 * progress) + Noise(180) * 0.18,
            CombatSound.Hit => Tone(105) * 0.65 + Noise(850) * 0.85,
            CombatSound.Critical => Tone(90) * 0.75 + Noise(1_100) * 0.9 + Tone(900 + 500 * progress) * 0.35,
            CombatSound.Miss => Tone(520 - 260 * progress) * 0.55 + Noise(240) * 0.12,
            CombatSound.Block => Math.Sign(Tone(progress < 0.45 ? 1_150 : 760)) * 0.65 + Tone(2_200) * 0.25,
            CombatSound.Heal => Tone(progress < 0.33 ? 440 : progress < 0.66 ? 660 : 880) * 0.72,
            CombatSound.Victory => Tone(progress < 0.25 ? 392 : progress < 0.50 ? 523 : progress < 0.75 ? 659 : 784) * 0.72,
            _ => 0
        };
    }
}
