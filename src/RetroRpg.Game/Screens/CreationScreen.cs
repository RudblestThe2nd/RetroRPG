namespace RetroRpg.Game.Screens;

// Kimlik, puan dağıtımı, özet ve hikâye seçiminde ortak düğme davranışı.
internal abstract class CreationScreen : GameScreen
{
    protected PixelButton BackButton = null!;
    protected PixelButton NextButton = null!;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };
    private Rectangle _pulse;
    private long _start;
    private float _scale = 1;
    private Action? _navigate;

    protected CreationScreen(MainGameForm host) : base(host)
    {
        _timer.Tick += (_, _) => Animate(Environment.TickCount64 - _start);
    }

    protected override void ClickButton(PixelButton button)
    {
        if (_navigate != null || !button.Enabled || !button.Visible) return;
        bool forward = button == NextButton;
        bool back = button == BackButton;
        CombatAudio.Play(forward ? CombatSound.PageForward : back ? CombatSound.PageBack : CombatSound.Select);
        // Seçim kartları tıklanınca yeniden kurulur. Görseli aynı konumda hareket ettir.
        _pulse = button.Bounds;
        _start = Environment.TickCount64;
        _scale = button.IsHovered ? 0.92f : 0.96f;
        _timer.Start();
        Invalidate();
        if (forward || back) _navigate = button.OnClick;
        else button.OnClick();
    }

    private void Animate(long ms)
    {
        if (ms < 155)
        {
            // Kısa basış, hafif taşma, sonra ilk boyut.
            _scale = ms < 35 ? 0.92f :
                ms < 105 ? 0.92f + 0.11f * (ms - 35) / 70 :
                1.03f - 0.03f * (ms - 105) / 50;
            Invalidate();
            return;
        }
        _timer.Stop();
        _scale = 1;
        var action = _navigate;
        _navigate = null;
        Invalidate();
        action?.Invoke();
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        var box = button.Bounds;
        float scale = button.IsPressed ? 0.92f : box == _pulse ? _scale : 1;
        if (scale == 1) { DrawFace(g, button); return; }
        // Tıklama alanı sabit kalır. İkon, yazı ve çerçeve birlikte hareket eder.
        var state = g.Save();
        g.TranslateTransform((box.X + box.Width / 2f) * (1 - scale), (box.Y + box.Height / 2f) * (1 - scale));
        g.ScaleTransform(scale, scale);
        DrawFace(g, button);
        g.Restore(state);
    }

    protected virtual void DrawFace(Graphics g, PixelButton button) => base.DrawButton(g, button);

    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    public override void HandleKey(Keys key)
    {
        if (key is Keys.Left or Keys.Escape) ClickButton(BackButton);
        if (key is Keys.Right or Keys.Enter) ClickButton(NextButton);
    }

    // Sağ tıklama da kart ve düğmeleri seçer. Ad alanını yalnız sol tıklama siler.
    protected override bool IsButtonInput(MouseEventArgs e) =>
        _navigate == null && (base.IsButtonInput(e) ||
            e.Button == MouseButtons.Right && ButtonAt(e.Location)?.Bounds != CreationLayout.Name);

    internal void CheckPressForQa(int x, int y, MouseButtons mouse, Action<int> capture)
    {
        var input = new MouseEventArgs(mouse, 1, x, y, 0);
        OnMouseDown(input);
        capture(0);
        OnMouseUp(input);
        _timer.Stop();
        for (int i = 1; i <= 11; i++)
        {
            Animate((i - 1) * 1000 / 60);
            capture(i);
        }
    }

    internal void FinishPressForQa() => Animate(155);

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
