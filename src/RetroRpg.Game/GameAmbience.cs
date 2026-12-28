namespace RetroRpg.Game;

// Yerin sesi: orman, çarşı, han, kamp ateşi. Gerçek kayıtlardır, kaynakları ses klasöründeki KAYNAKLAR.txt dosyasında.
// Hangi yerde hangi saatte ne duyulacağını PlaceSounds seçer.
internal sealed class GameAmbience : IDisposable
{
    internal const string Folder = "assets/final-production-v6/audio/places";
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 100 };
    private readonly Func<(string Track, double Share)> _listen;
    private double _room = 1;

    internal SoundLayer Layer { get; }
    public int Volume { get; private set; } = 50;

    // listen: şu an duyulması gereken kayıt ve payı.
    public GameAmbience(string folder, bool suppressPlayback, Func<(string, double)> listen)
    {
        Layer = new(folder, PlaceSounds.After);
        _listen = listen;
        _clock.Tick += (_, _) => Step();
        if (!suppressPlayback) _clock.Start();
    }

    public void SetVolume(int volume) => Volume = Math.Clamp(volume, 0, 100);

    // Hava duyulurken yerin sesi geri çekilir. weather: hava sesinin gücü, 0-1.
    public void MakeRoom(double weather) => _room = 1 - .75 * weather;

    private void Step()
    {
        var (track, share) = Volume == 0 ? ("", 0) : _listen();
        Layer.Step(track, share, Volume / 100d * .9 * _room);
    }

    public void Dispose()
    {
        _clock.Dispose();
        Layer.Dispose();
    }
}
