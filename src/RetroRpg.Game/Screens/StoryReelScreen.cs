using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Text.Json;
using RetroRpg.Core.Story;
using MediaPlayer = System.Windows.Media.MediaPlayer;

namespace RetroRpg.Game.Screens;

// Bir çekim yalnız görüntü ve ses oynatır. Her altyazının sonunda durup oyuncuyu bekler.
// Bittiğinde veya atlandığında karar ekranına geçer.
internal sealed class StoryReelScreen : GameScreen
{
    private sealed record Subtitle(int Start, int End, string Speaker, string Text, int[] Letters);
    private sealed record Reel(int Frames, Subtitle[] Subtitles);

    private readonly StoryEvent _story;
    private readonly Reel _reel;
    private readonly ZLibStream _stream;
    private readonly Bitmap _image = new(400,270,PixelFormat.Format32bppArgb);
    private readonly int[] _pixels = new int[400 * 270];
    private readonly int[] _changes = new int[400 * 270];
    private readonly Stopwatch _clock = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
    private readonly MediaPlayer _audio = new();
    private readonly string _sound;
    private int _frame = -1;
    private int _line;          // Oyuncunun henüz geçmediği ilk altyazı.
    private bool _waiting;      // Altyazı tamamlandı, film ve ses durdu.
    private int _from;          // Saatin sıfırdan başladığı kare. Her duraktan sonra ilerler.
    private bool _ended;

    public StoryReelScreen(MainGameForm host, StoryEvent story) : base(host)
    {
        _story = story;
        string path = Path.Combine(host.GameDesignRoot,story.Scene.ImagePath!);
        _reel = JsonSerializer.Deserialize<Reel>(File.ReadAllText(Path.ChangeExtension(path,"json")))!;
        _sound = Path.ChangeExtension(path,"mp3");
        _stream = new ZLibStream(File.OpenRead(Path.ChangeExtension(path,"zlib")), CompressionMode.Decompress);
        _timer.Tick += (_,_) => Tick();
        AddButton(new PixelButton(new Rectangle(270,709,260,52),"SAHNEYİ GEÇ",Finish)
            { Skin = PixelButton.MedievalLarge, Font = UiTheme.Small });
        ReadFrame(0);
    }

    public override void OnShown()
    {
        base.OnShown();
        if (CombatAudio.SuppressPlayback) return;
        StartPlayback(Host.EffectsVolume);
    }

    private void StartPlayback(int volume)
    {
        if (volume > 0)
        {
            _audio.Volume = volume / 100d;
            _audio.MediaOpened += AudioReady;
            _audio.Open(new Uri(_sound));
        }
        else _clock.Start();
        _timer.Start();
    }

    private void AudioReady(object? sender, EventArgs e)
    {
        if (_ended || _waiting) return;
        _audio.Position = Time(_from) + _clock.Elapsed;
        _audio.Play();
        _clock.Start();
    }

    private int _wait;
    private void Tick()
    {
        if (_waiting) return;
        // Ses aygıtı yoksa da görüntü ve altyazı ilerler.
        if (!_clock.IsRunning && ++_wait >= 35) _clock.Start();
        int target = _from + (int)(_clock.Elapsed.TotalSeconds * 24);
        if (_line < _reel.Subtitles.Length && target >= _reel.Subtitles[_line].End) { HoldLine(); return; }
        if (target >= _reel.Frames) { Finish(); return; }
        if (target > _frame) ReadFrame(target);
    }

    // Yazı tam göründüğü karede kalır. Süreyle kapanmaz.
    private void HoldLine()
    {
        _clock.Reset();
        _audio.Pause();
        _from = _reel.Subtitles[_line].End;
        _waiting = true;
        ReadFrame(_from);
        Invalidate();
    }

    // Bekleyen yazı geçilir. Film oynarken basmak sıradaki yazının sonuna, yazı kalmadıysa karara götürür.
    protected override bool PressOn()
    {
        if (_ended) return false;
        if (!_waiting)
        {
            if (_line < _reel.Subtitles.Length) HoldLine(); else Finish();
            return true;
        }
        _waiting = false;
        _line++;
        if (_audio.HasAudio)
        {
            _audio.Position = Time(_from);
            _audio.Play();
        }
        _clock.Start();
        Invalidate();
        return true;
    }
    private static TimeSpan Time(int frame) => TimeSpan.FromSeconds(frame / 24d);

    // İlk kare tam, devamında önceki kare ile arasındaki farklar saklanır.
    // Tek bir bitmap kullanılır. Geciken çizimlerde sesin hızını değiştirmeyiz.
    private void ReadFrame(int target)
    {
        while (_frame < target)
        {
            _stream.ReadExactly(MemoryMarshal.AsBytes(_changes.AsSpan()));
            for (int i = 0; i < _pixels.Length; i++) _pixels[i] ^= _changes[i];
            _frame++;
        }
        var data = _image.LockBits(new Rectangle(0,0,400,270),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);
        try { Marshal.Copy(_pixels,0,data.Scan0,_pixels.Length); }
        finally { _image.UnlockBits(data); }
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImageFit(g,_image,new(0,0,800,540));
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(16,540,768,252));
        var line = _reel.Subtitles.FirstOrDefault(x => _frame >= x.Start && _frame <= x.End);
        if (line != null)
        {
            int length = line.Letters.Count(x => x <= _frame);
            UiTheme.DrawTextCentered(g,line.Speaker,UiTheme.Heading,UiTheme.Gold,new(50,566,700,34));
            UiTheme.DrawText(g,line.Text[..length],UiTheme.Body,UiTheme.Text,75,623);
        }
        else
            UiTheme.DrawTextCentered(g,_story.Title,UiTheme.Heading,UiTheme.Gold,new(50,591,700,56));
        using var fill = new SolidBrush(UiTheme.Gold);
        g.FillRectangle(fill,64,682,672 * (_frame+1) / _reel.Frames,2);
        if (_waiting) ContinueMark.Draw(g,new(100,654,600,24));
    }

    public override void HandleKey(Keys key)
    {
        if (IsPressKey(key)) PressOn();
        else if (key == Keys.Escape) Finish();
    }

    private void Finish()
    {
        if (_ended) return;
        _ended = true;
        _timer.Stop();
        Host.ShowReelChoices(_story);
    }

    internal void CheckClockForQa()
    {
        // Aynı ses ve zaman yolunu sessiz test et. Otomatik geçiş seçim yapmamalı.
        bool opened = false;
        _audio.IsMuted = true;
        _audio.MediaOpened += (_,_) => opened = true;
        StartPlayback(75);
        int held = 0;
        void Pump(double seconds, Func<bool> until)
        {
            var clock = Stopwatch.StartNew();
            while (!until() && clock.Elapsed.TotalSeconds < seconds)
            {
                Application.DoEvents();
                Thread.Sleep(5);
            }
        }
        var timeout = Stopwatch.StartNew();
        while (!_ended && timeout.Elapsed.TotalSeconds < 40)
        {
            Pump(16, () => _ended || _waiting);
            if (!_waiting) break;
            // Altyazı dokunulmadan yerinde kalır. Tek basış yalnız bu yazıyı geçer.
            int frame = _frame, line = _line;
            Pump(1.2, () => _ended || !_waiting);
            if (_ended || !_waiting || _frame != frame) throw new InvalidOperationException("Altyazı kendiliğinden geçti.");
            HandleKey(Keys.Enter);
            if (_waiting || _line != line + 1) throw new InvalidOperationException("Basış bir yazıdan fazlasını geçti.");
            held++;
        }
        if (held != _reel.Subtitles.Length) throw new InvalidOperationException($"{_reel.Subtitles.Length} yazıdan {held} tanesi bekledi.");
        if (!_ended || _frame < _reel.Frames - 4 || Host.CurrentScreen is not StorySceneScreen)
            throw new InvalidOperationException("Film seçim ekranında durmadı.");
        Console.WriteLine($"Film süresi {timeout.Elapsed.TotalSeconds:F2} sn, ses açıldı = {opened}");
    }

    internal void CheckForQa(Action<string> capture)
    {
        int i = 0;
        foreach (var line in _reel.Subtitles)
        {
            ReadFrame(line.End);
            _waiting = true;
            capture($"line-{++i}");
        }
        _waiting = false;
        ReadFrame(_reel.Frames-1);
        capture("last");
        if (_stream.ReadByte()!=-1) throw new InvalidDataException(_story.Id);
        Finish();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _ended = true;
            _audio.MediaOpened -= AudioReady;
            _timer.Dispose();
            _audio.Close();
            _stream.Dispose();
            _image.Dispose();
        }
        base.Dispose(disposing);
    }
}
