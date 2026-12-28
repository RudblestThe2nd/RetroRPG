using System.Windows.Media;
using RetroRpg.Core.World;

namespace RetroRpg.Game;

// Havanın sesi: gerçek doğa kayıtları (kaynakları ses klasöründeki KAYNAKLAR.txt dosyasında).
// Müzik ve yer sesinin üstünde ayrı bir katmandır, hava değişince yumuşakça açılıp kapanır.
internal sealed class GameWeatherSound : IDisposable
{
    internal const string Folder = "assets/final-production-v6/audio/weather";
    internal static readonly string[] Thunders = ["thunder1", "thunder2"];
    private readonly Func<(Sky Sky, double Share)> _listen;
    private readonly Action<double> _heard;
    private readonly MediaPlayer _thunder = new();
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 100 };
    private readonly Random _random = new(); // Yalnız gök gürültüsünün anını seçer, oyunun kararlarına karışmaz.
    private double _thunderIn;

    internal SoundLayer Layer { get; }
    public int Volume { get; private set; } = 50;

    // listen: şu an duyulan hava ve payı. Dışarıda 1, bir odanın içinde daha kısıktır.
    // heard: hava sesinin gücü (0-1). Yer sesi buna göre geri çekilir.
    public GameWeatherSound(string folder, bool suppressPlayback, Func<(Sky, double)> listen, Action<double> heard)
    {
        Layer = new(folder);
        _listen = listen;
        _heard = heard;
        _clock.Tick += (_, _) => Step();
        if (!suppressPlayback) _clock.Start();
    }

    public void SetVolume(int volume) => Volume = Math.Clamp(volume, 0, 100);

    // Kayıt dosyaları havanın kimliğiyle adlandırılır. Açık hava ve çamur sessizdir.
    internal static string TrackOf(Sky sky) => sky.Id is "clear" or "mud" ? "" : sky.Id;

    private void Step()
    {
        var (sky, share) = Volume == 0 ? (Sky.Clear, 0) : _listen();
        string before = Layer.Track, wanted = TrackOf(sky);
        Layer.Step(wanted, share, Volume / 100d * .9);
        if (Layer.Track != before) _thunderIn = 4 + _random.NextDouble() * 8;
        if (wanted == "downpour" && Layer.Track == wanted && (_thunderIn -= .1) <= 0) Thunder(share);
        _heard(Layer.Heard);
    }

    private void Thunder(double share)
    {
        _thunderIn = 25 + _random.NextDouble() * 35;
        string file = Layer.PathOf(Thunders[_random.Next(Thunders.Length)]);
        if (!File.Exists(file)) return;
        _thunder.Volume = Volume / 100d * (.35 + .45 * _random.NextDouble()) * share;
        _thunder.Open(new Uri(file));
        _thunder.Play();
    }

    internal void MuteForQa() { Layer.MuteForQa(); _thunder.IsMuted = true; }

    public void Dispose()
    {
        _clock.Dispose();
        Layer.Dispose();
        _thunder.Close();
    }
}
