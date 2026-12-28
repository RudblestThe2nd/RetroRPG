using System.Drawing.Drawing2D;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

// Dördüncü taşın başında Marcus’un krokisi ışığa tutulur. İki çizgi tepe gerçek tepelerin üstüne,
// doğru uzaklıkta oturunca saklı yol görünür. Yanlış duruşun cezası yoktur.
internal sealed class PeaksScreen : GameScreen
{
    // Mezarlık resminin sırt çizgisi, 800 x 540 üzerinde. İki tepe: (210,34) ve (660,68).
    private static readonly PointF[] Ridge = [new(48, 164), new(106, 113), new(120, 114), new(210, 34), new(320, 130), new(430, 206), new(448, 213), new(495, 188), new(560, 150), new(660, 68), new(740, 132), new(790, 156)];
    private static readonly PointF Coin = new(448, 246);
    private static readonly float[] Sizes = [.72f, .86f, 1, 1.18f];
    private readonly GameSession _session;
    private readonly PixelButton _near, _far;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 45 };
    private PointF _at = new(-60, 190);  // Kâğıdın kayması. Sıfır olunca çizgiler dağa oturur.
    private int _size;
    private Point? _grip;
    private int _solved = -1;
    private bool _dragged;

    internal override bool SavesOnLeave => true;

    internal PeaksScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        AddButton(new PixelButton(new Rectangle(40, 726, 170, 53), "GERİ", () => Host.Uncover()) { Skin = PixelButton.MedievalLarge });
        _near = AddButton(new PixelButton(new Rectangle(420, 726, 170, 53), "YAKLAŞTIR", () => SetSize(1)) { Skin = PixelButton.Medium });
        _far = AddButton(new PixelButton(new Rectangle(600, 726, 170, 53), "UZAKLAŞTIR", () => SetSize(-1)) { Skin = PixelButton.Medium });
        _timer.Tick += (_, _) => { _solved++; Invalidate(); };
        SetSize(0);
    }

    private void SetSize(int step)
    {
        if (_solved >= 0) return;
        _size = Math.Clamp(_size + step, 0, Sizes.Length - 1);
        _near.Enabled = _size < Sizes.Length - 1;
        _far.Enabled = _size > 0;
        Check();
        Invalidate();
    }

    private void Slide(float x, float y)
    {
        if (_solved >= 0) return;
        _at = new(Math.Clamp(_at.X + x, -420, 420), Math.Clamp(_at.Y + y, -120, 330));
        Check();
        Invalidate();
    }

    // Birkaç piksel yakınlık yeter, kâğıt o anda yerine oturur.
    private void Check()
    {
        if (_solved >= 0 || Sizes[_size] != 1 || Math.Abs(_at.X) > 9 || Math.Abs(_at.Y) > 9) return;
        _at = new(0, 0);
        _solved = 0;
        _grip = null;
        _near.Visible = _far.Visible = false;
        if (Echoes.OpenPath(_session.Story)) Host.Autosave();
        CombatAudio.Play(CombatSound.BellHigh);
        PageTurned();
        _timer.Start();
    }

    protected override bool PressOn()
    {
        if (_solved < 0) return false;
        // Sürüklemenin bırakılması sayfayı geçirmez.
        if (_dragged) { _dragged = false; return false; }
        Host.ShowMapAt(Echoes.CaveHex);
        return true;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && _solved < 0 && ButtonAt(e.Location) is null) _grip = ToLogical(e.Location);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_grip is not { } last) return;
        Point now = ToLogical(e.Location);
        _grip = now;
        Slide(now.X - last.X, now.Y - last.Y);
        if (_solved >= 0) _dragged = true;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        _grip = null;
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        SetSize(Math.Sign(e.Delta));
    }

    public override void HandleKey(Keys key)
    {
        _dragged = false;
        if (key == Keys.Escape) Host.Uncover();
        else if (IsPressKey(key)) PressOn();
        else if (key == Keys.PageUp) SetSize(1);
        else if (key == Keys.PageDown) SetSize(-1);
        else if (key == Keys.Left) Slide(-8, 0);
        else if (key == Keys.Right) Slide(8, 0);
        else if (key == Keys.Up) Slide(0, -8);
        else if (key == Keys.Down) Slide(0, 8);
    }

    // Kâğıt ortasına göre büyür, iki tepe arası yalnız doğru uzaklıkta tutar.
    private PointF Put(PointF p) => new(400 + (p.X - 400) * Sizes[_size] + _at.X, 72 + 150 + (p.Y - 150) * Sizes[_size] + _at.Y);

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(0, 0, 800, 72));
        UiTheme.DrawTextCentered(g, "Dördüncü taşın hizası", UiTheme.Heading, UiTheme.Gold, new(16, 12, 768, 48));
        var clip = g.Save();
        g.SetClip(new Rectangle(0, 72, 800, 540), CombineMode.Intersect);
        UiTheme.DrawImage(g, Images.Get("assets/final-production-v6/rooms/09/mezarlik-bg.png"), new(0, 72, 800, 540));
        if (_solved >= 0) DrawTrail(g);
        PointF a = Put(new(20, 6)), b = Put(new(796, 290));
        int fade = _solved < 0 ? 105 : Math.Max(0, 105 - _solved * 7);
        using (var paper = new SolidBrush(Color.FromArgb(fade, 236, 214, 166))) g.FillRectangle(paper, a.X, a.Y, b.X - a.X, b.Y - a.Y);
        using (var rim = new Pen(Color.FromArgb(Math.Min(255, fade * 2), 122, 82, 46), 3)) g.DrawRectangle(rim, a.X, a.Y, b.X - a.X, b.Y - a.Y);
        using (var ink = new Pen(_solved < 0 ? Color.FromArgb(74, 32, 22) : Color.FromArgb(255, 226, 150), 4) { LineJoin = LineJoin.Round }) g.DrawLines(ink, Ridge.Select(Put).ToArray());
        var coin = Put(Coin);
        using (var mark = new Pen(_solved < 0 ? Color.FromArgb(74, 32, 22) : Color.White, 3))
        {
            g.DrawEllipse(mark, coin.X - 15, coin.Y - 15, 30, 30);
            g.DrawEllipse(mark, coin.X - 8, coin.Y - 8, 16, 16);
        }
        g.Restore(clip);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(0, 612, 800, 188));
        string text = _solved >= 0 ? "Fırtınaya yakalanan iki asker tam burada durmuş olmalı. Tepelerin birleştiği yerde, karın altında bir yol var."
            : Sizes[_size] == 1 && Math.Abs(_at.X) + Math.Abs(_at.Y) < 90 ? "Çizgiler dağa yaklaşıyor."
            : "Krokiyi ışığa tut. Kâğıdı sürükle, gözüne yaklaştır ya da uzaklaştır. İki tepe dağın üstüne oturmalı.";
        UiTheme.DrawWrappedFit(g, text, UiTheme.Body, UiTheme.Small, _solved >= 0 ? UiTheme.Gold : UiTheme.Text, new(45, 628, 710, 84));
        if (_solved >= 0) ContinueMark.Draw(g, new(230, 736, 540, 30), "YENİ PATİKA  ·  HARİTADA GÖSTER");
    }

    // Tepelerin kesiştiği yerden taşa doğru ayak izi büyüklüğünde ışıklar iner.
    private void DrawTrail(Graphics g)
    {
        int steps = Math.Min(22, _solved);
        for (int i = 0; i < steps; i++)
        {
            float t = i / 22f;
            float x = 628 - 180 * t + MathF.Sin(t * 9) * 26, y = 72 + 420 - 200 * t;
            using var light = new SolidBrush(Color.FromArgb(150 + _solved * 5 % 80, 255, 232, 170));
            float size = 9 - 5 * t;
            g.FillEllipse(light, x, y, size, size * .6f);
        }
    }

    internal bool SolvedForQa => _solved >= 0;
    internal void PlaceForQa(int size, float x, float y) { _size = size; _at = new(x, y); SetSize(0); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
