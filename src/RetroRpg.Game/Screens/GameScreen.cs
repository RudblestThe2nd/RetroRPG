using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RetroRpg.Game.Screens;

// Bütün ekranların tabanı. Ekranlar Windows Forms kontrolleri kullanmaz; her şey 800 x 800 alana
// asset görselleriyle çizilir. Düğmelerin fare durumlarını (hover, pressed) bu sınıf yönetir.
internal abstract class GameScreen : Control
{
    protected static readonly Rectangle CanvasRectangle = new(0, 0, MainGameForm.ScreenSize, MainGameForm.ScreenSize);
    protected static readonly Size CanvasSize = new(MainGameForm.ScreenSize, MainGameForm.ScreenSize);
    private readonly List<PixelButton> _buttons = [];
    private readonly List<PixelButton> _modalButtons = [];
    private Bitmap _logicalCanvas = new(MainGameForm.ScreenSize, MainGameForm.ScreenSize, PixelFormat.Format32bppPArgb);
    private PixelButton? _pressed;
    private MouseButtons _pressSource;
    private long _turnedAt;

    protected GameScreen(MainGameForm host)
    {
        Host = host;
        Dock = DockStyle.Fill;
        BackColor = UiTheme.Background;
        Cursor = host.GameCursor;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable |
                 ControlStyles.ResizeRedraw, true);
    }

    protected MainGameForm Host { get; }
    protected UiImages Images => Host.Images;

    // Açık bir pencere (örneğin zafer kutusu) varken yalnız onun düğmeleri tıklanabilir.
    protected bool ModalOpen { get; set; }

    public virtual void OnShown() => Focus();
    // Üstünü örten ekran kapandı.
    public virtual void OnResumed() => Focus();
    // Oyun bu ekrandayken kapanırsa ya da ana menüye dönülürse son hâli kaydedilir.
    internal virtual bool SavesOnLeave => false;
    public virtual void HandleKey(Keys key) { }

    // Oyuncuyu bekleyen yazı, zar ya da savaş sonucu. Boş yere tıklamak ve Enter aynı işi yapar:
    // dönen zar durur, duran sayfa geçer. Bekleyen bir şey yoksa false döner.
    protected virtual bool PressOn() => false;
    protected static bool IsPressKey(Keys key) => key is Keys.Enter or Keys.Space;
    public virtual void HandleChar(char character) { }

    protected PixelButton AddButton(PixelButton button)
    {
        _buttons.Add(button);
        return button;
    }

    protected void ClearButtons() => _buttons.Clear();

    protected PixelButton AddModalButton(PixelButton button)
    {
        _modalButtons.Add(button);
        return button;
    }

    protected string AssetPath(string id) => Host.Assets.Entries.TryGetValue(id, out string? path) ? path : id;

    // Çizim ve işaretçi aynı hedef dikdörtgeni kullanır.
    private Rectangle Destination
    {
        get
        {
            if (this is not StoryReelScreen) return new(0,0,Math.Max(1,Width),Math.Max(1,Height));
            int side = Math.Max(1,Math.Min(Width,Height));
            return new((Width-side)/2,(Height-side)/2,side,side);
        }
    }

    protected Point ToLogical(Point physical)
    {
        var dest = Destination;
        var view = VisibleCanvas;
        return new(view.Left + (int)Math.Floor((physical.X-dest.X+.5)* (double)view.Width / dest.Width),
                   view.Top + (int)Math.Floor((physical.Y-dest.Y+.5)* (double)view.Height / dest.Height));
    }

    private int RenderWidth => Math.Clamp((int)Math.Round(Destination.Width * 800.0 / Destination.Height), 800, 6400);
    protected virtual bool WideCanvas => false;
    protected virtual Color CanvasColor => UiTheme.Background;
    protected virtual void DrawBackdrop(Graphics output, Rectangle destination) { }
    protected Rectangle VisibleCanvas
    {
        get
        {
            int width = WideCanvas ? RenderWidth : 800;
            return new((800 - width) / 2, 0, width, 800);
        }
    }

    protected abstract void Draw(Graphics g);
    protected virtual void DrawModal(Graphics g) { }
    protected virtual void DrawTop(Graphics g) { }
    protected virtual void DrawButton(Graphics g, PixelButton button) => UiTheme.DrawButton(g, Images, button);
    protected virtual void ClickButton(PixelButton button) => button.OnClick();

    protected override void OnPaint(PaintEventArgs e)
    {
        DrawCanvas();
        Present(e.Graphics);
    }

    private void DrawCanvas()
    {
        // Arayüzü 800 piksel yüksekliğinde bir tuvale çizeriz. Metinleri doğrudan kesirli ölçekli
        // Graphics üzerine çizmek piksel fontunun siyah kenarlarını kaydırıyordu.
        Rectangle view = VisibleCanvas;
        if (_logicalCanvas.Width != RenderWidth)
        {
            _logicalCanvas.Dispose();
            _logicalCanvas = new Bitmap(RenderWidth, view.Height, PixelFormat.Format32bppPArgb);
        }
        using (Graphics logical = Graphics.FromImage(_logicalCanvas))
        {
            logical.Clear(CanvasColor);
            if (!WideCanvas) logical.ScaleTransform(RenderWidth / 800f, 1);
            logical.TranslateTransform(-view.Left, 0);
            logical.SetClip(view);
            UiTheme.Prepare(logical);
            Draw(logical);
            foreach (PixelButton button in _buttons.Where(x => x.Visible)) DrawButton(logical, button);
            DrawTop(logical);
            if (ModalOpen)
            {
                DrawModal(logical);
                foreach (PixelButton button in _modalButtons.Where(x => x.Visible)) UiTheme.DrawButton(logical, Images, button);
            }
            UiTheme.DrawMissingAssets(logical, Images.Missing, CanvasSize);
        }
    }

    private void Present(Graphics output)
    {
        Rectangle view = new(Point.Empty,_logicalCanvas.Size);
        Rectangle destination = Destination;
        bool solid = CanvasColor.A == 255;
        if (!solid || destination != ClientRectangle) output.Clear(UiTheme.Background);
        output.CompositingMode = CompositingMode.SourceCopy;
        output.CompositingQuality = CompositingQuality.HighSpeed;
        output.InterpolationMode = destination.Width < view.Width || destination.Height < view.Height ||
            (UiTheme.ReadingMode && destination.Size != view.Size)
            ? InterpolationMode.HighQualityBilinear : InterpolationMode.NearestNeighbor;
        output.PixelOffsetMode = PixelOffsetMode.Half;
        output.SmoothingMode = SmoothingMode.None;
        if (solid && output.InterpolationMode == InterpolationMode.NearestNeighbor)
        {
            PaintCache.Enlarge(output, _logicalCanvas, destination);
            return;
        }
        if (!solid)
        {
            DrawBackdrop(output, destination);
            output.CompositingMode = CompositingMode.SourceOver;
        }
        output.DrawImage(_logicalCanvas, destination, new Rectangle(0,0,view.Width,view.Height), GraphicsUnit.Pixel);
    }

    private IEnumerable<PixelButton> ActiveButtons => ModalOpen ? _modalButtons : _buttons;

    // Üstte duran yazı kutusu altındaki düğmeyi kapatır. Kutuya basmak alttakini açmaz.
    protected virtual bool Covers(Point logical) => false;

    protected PixelButton? ButtonAt(Point point)
    {
        Point logical = ToLogical(point);
        if (!ModalOpen && Covers(logical)) return null;
        return ActiveButtons.LastOrDefault(x => x.Visible && x.Contains(logical));
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        PixelButton? hit = ButtonAt(e.Location);
        bool changed = false;
        foreach (PixelButton button in _buttons.Concat(_modalButtons))
        {
            bool hovered = button == hit && button.Enabled;
            if (button.IsHovered == hovered) continue;
            button.IsHovered = hovered;
            changed = true;
        }
        if (changed) Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        foreach (PixelButton button in _buttons.Concat(_modalButtons)) button.IsHovered = false;
        Invalidate();
    }

    protected virtual bool IsButtonInput(MouseEventArgs e) => e.Button == MouseButtons.Left;

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left && ButtonAt(e.Location) is not { Enabled: true } && PressOn()) PageTurned();
    }

    // Hız ölçümü tuvalin çizimini ve ekrana büyütülmesini ayrı ölçer.
    internal void DrawCanvasForQa() => DrawCanvas();
    internal void PresentForQa(Graphics output) => Present(output);
    internal PixelButton[] ButtonsForQa => ActiveButtons.Where(x => x.Visible && x.Enabled).ToArray();
    // Tuvaldeki noktanın pencere üzerindeki yeri.
    internal Point OnWindowForQa(Point logical)
    {
        var dest = Destination;
        var view = VisibleCanvas;
        return new(dest.X + (int)((logical.X-view.Left+.5)*dest.Width/view.Width),
                   dest.Y + (int)((logical.Y-view.Top+.5)*dest.Height/view.Height));
    }
    internal void CheckViewportForQa()
    {
        if (Destination != ClientRectangle) throw new InvalidOperationException("Tuval ekranı doldurmadı.");
        foreach (var b in ButtonsForQa)
        {
            var r = b.Bounds;
            var center = new Point(r.X + r.Width/2, r.Y + r.Height/2);
            if (ToLogical(OnWindowForQa(center)) != center)
                throw new InvalidOperationException("Fare dönüşümü kaydı: " + b.Text);
        }
    }

    internal void ClickForQa(int x, int y)
    {
        var press = new MouseEventArgs(MouseButtons.Left, 1, x, y, 0);
        OnMouseMove(press);
        OnMouseDown(press);
        OnMouseClick(press);
        OnMouseUp(press);
    }

    // Çift tıklamanın ikinci basışı, yeni sayfada aynı yerde beliren düğmeyi seçmesin.
    protected void PageTurned() => _turnedAt = Environment.TickCount64;

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!IsButtonInput(e) || _pressed != null) return;
        _pressSource = e.Button;
        _pressed = ButtonAt(e.Location);
        if (_pressed is { Enabled: true }) _pressed.IsPressed = true;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != _pressSource) return;
        PixelButton? pressed = _pressed;
        _pressed = null;
        if (pressed is null) return;
        pressed.IsPressed = false;
        Invalidate();
        // OnClick ekranı değiştirebilir; bu satırdan sonra bu ekrana dokunulmaz.
        if (pressed.Enabled && Environment.TickCount64 - _turnedAt > 250 && ButtonAt(e.Location) == pressed) ClickButton(pressed);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _logicalCanvas.Dispose();
        base.Dispose(disposing);
    }
}
