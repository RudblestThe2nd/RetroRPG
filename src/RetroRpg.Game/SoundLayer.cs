using System.Windows.Media;

namespace RetroRpg.Game;

// Aralıksız dönen bir ses katmanı. Hava, yer sesleri ve müzik aynı sınıfı kullanır.
// Kayıtların uçları kısıktır. İki çalar birbirinin üstüne biner, döngüde boşluk duyulmaz.
// folder: kayıtların klasörü. after: bir kayıt bitince sırada hangisi var? Verilmezse aynı kayıt baştan başlar.
// overlap: kayıtların uçlarındaki geçiş süresi, saniye. resume: hangi kayıtlar yarım kaldığı yerden sürer?
internal sealed class SoundLayer : IDisposable
{
    private readonly string _folder;
    private readonly Func<string, string>? _after;
    private readonly Func<string, bool>? _resume;
    private readonly double _overlap;
    private readonly Dictionary<string, TimeSpan> _left = [];
    private TimeSpan _start;
    private readonly MediaPlayer[] _players = [new(), new()];
    private double _share;
    private int _turn;
    private string _file = "";

    internal SoundLayer(string folder, Func<string, string>? after = null, double overlap = 3, Func<string, bool>? resume = null)
    {
        (_folder, _after, _overlap, _resume) = (folder, after, overlap, resume);
        foreach (var player in _players) player.MediaOpened += (_, _) =>
        {
            if (_start > TimeSpan.Zero && player == _players[_turn]) player.Position = _start;
            _start = TimeSpan.Zero;
        };
    }

    internal string Track { get; private set; } = "";
    internal double Level { get; private set; }
    // Şu anda duyulan güç, 0-1.
    internal double Heard => Level * _share;
    internal string PathOf(string track) => Path.Combine(_folder, track + ".mp3");

    // Saniyede on kez çağrılır. wanted: duyulması gereken kayıt, boşsa sessizlik. share: payı, 0-1.
    internal void Step(string wanted, double share, double volume)
    {
        if (wanted != "" && !File.Exists(PathOf(wanted))) wanted = "";
        if (wanted != Track)
        {
            // Önce eski ses bir saniyede susar, sonra yenisi başlar.
            Level = Math.Max(0, Level - .1);
            if (Level == 0)
            {
                Stop();
                Track = wanted;
                _share = share;
            }
        }
        else if (Track != "")
        {
            if (_file == "" || Ending(_players[_turn])) PlayNext();
            Level = Math.Min(1, Level + .06);
            _share += Math.Clamp(share - _share, -.08, .08);
        }
        foreach (var player in _players) player.Volume = volume * Heard;
    }

    private bool Ending(MediaPlayer player) =>
        player.NaturalDuration.HasTimeSpan && player.Position.TotalSeconds >= player.NaturalDuration.TimeSpan.TotalSeconds - _overlap;

    private void PlayNext()
    {
        if (_file == "") (_file, _start) = (Track, _left.GetValueOrDefault(Track));
        else _file = _after?.Invoke(_file) ?? _file;
        var player = _players[_turn ^= 1];
        player.Open(new Uri(PathOf(_file)));
        player.Play();
    }

    private void Stop()
    {
        if (_file != "" && _resume?.Invoke(_file) == true && !Ending(_players[_turn])) _left[_file] = _players[_turn].Position;
        else _left.Remove(_file);
        foreach (var player in _players) player.Close();
        _file = "";
    }

    // ---- Ses denetimi ----
    internal string FileForQa => _file;
    internal double VolumeForQa => _players[_turn].Volume;
    internal double AtForQa => _players[_turn].Position.TotalSeconds;
    internal void MuteForQa() { foreach (var player in _players) player.IsMuted = true; }
    // Şu anda gerçekten ilerleyen çalar sayısı.
    internal int PlayingForQa => _players.Count(x => x.Source is not null && x.NaturalDuration.HasTimeSpan && x.Position > TimeSpan.Zero && x.Position < x.NaturalDuration.TimeSpan);
    internal double SecondsForQa => _players[_turn].NaturalDuration is { HasTimeSpan: true } length ? length.TimeSpan.TotalSeconds : 0;
    internal void SeekForQa(double beforeEnd) => _players[_turn].Position = TimeSpan.FromSeconds(SecondsForQa - beforeEnd);

    public void Dispose() { foreach (var player in _players) player.Close(); }
}
