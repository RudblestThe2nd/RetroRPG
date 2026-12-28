using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Tapınak, kamp taşı ve düş ekranlarının ortak düzeni: üstte sahne, altta söz ve seçenekler.
// Hiçbir söz kendiliğinden geçmez. Boş yere tıklamak ya da Enter tek bir sözü ilerletir.
internal abstract class FaithPage : RoomScreen
{
    protected static readonly Rectangle Scene = new(0, 52, 800, 540);
    private const int RowHeight = 50;
    protected readonly GameSession Session;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 50 };
    private readonly Dictionary<PixelButton, string> _rows = [];
    private string[] _beats = [];
    private int _beat;
    private Action? _after, _back;
    protected int Tick { get; private set; }
    protected string Words = "";
    protected string? Speaker { get; private set; }   // Konuşan kişinin adı. Sahnede başının üstünde küçük bir işaret durur.

    protected FaithPage(MainGameForm host, GameSession session) : base(host)
    {
        Session = session;
        _timer.Tick += (_, _) => { Tick++; Animate(); Invalidate(); };
        _timer.Start();
    }

    protected virtual void Animate() { }
    protected virtual string NameOf(char voice) => "";
    protected abstract string Title { get; }
    protected abstract void DrawScene(Graphics g);
    protected virtual void DrawTitle(Graphics g) => UiTheme.DrawTextCentered(g, Title, UiTheme.Heading, UiTheme.Gold, new(70, 10, 660, 34));

    // ---- Sayfalar ----
    protected void Clear()
    {
        ResetTargets();
        _rows.Clear();
        _beats = [];
        _after = null;
        _back = null;
        Speaker = null;
        PageTurned();
        Invalidate();
    }

    // Sözler tek tek gelir, sonuncusundan sonra then çalışır.
    protected void Say(IEnumerable<string> beats, Action then)
    {
        string[] list = beats.Where(x => x != "").ToArray();
        if (list.Length == 0) { then(); return; }
        Clear();
        _beats = list;
        _beat = 0;
        _after = then;
        ShowBeat();
    }

    private void ShowBeat()
    {
        Words = _beats[_beat];
        Speaker = Words.Length > 2 && Words[1] == '|' ? NameOf(Words[0]) : null;
        Invalidate();
    }

    private void EndBeats()
    {
        var next = _after;
        Clear();
        next?.Invoke();
    }

    protected bool Talking => _beats.Length > 0;
    protected override bool PressOn()
    {
        if (!Talking) return false;
        if (++_beat < _beats.Length) ShowBeat();
        else EndBeats();
        return true;
    }

    // Seçenekler alttan yukarı dizilir. Block doluysa neden seçilemediği satırda yazar.
    protected void Choose(string text, Action? back, params (string Label, Action Run, string Block)[] rows)
    {
        Clear();
        Words = text;
        _back = back;
        int y = 788 - RowHeight * rows.Length;
        foreach (var (label, run, block) in rows)
        {
            var row = Target(new(60, y, 680, RowHeight - 5), "", run, menu: true);
            row.Enabled = block == "";
            _rows.Add(row, block == "" ? label : $"{label} · {block}");
            y += RowHeight;
        }
    }

    // Sahnedeki nesnelerin tıklandığı sayfa. Alttaki düğmeleri çağıran ekler.
    protected void Stand(string text, Action back)
    {
        Clear();
        Words = text;
        _back = back;
    }
    protected PixelButton Low(int x, int width, string text, Action run, string tip = "") => Target(new(x, 744, width, 46), text, run, tip, menu: true, small: true);

    protected override void Back()
    {
        if (Talking) EndBeats();
        else _back?.Invoke();
    }

    // ---- Çizim ----
    private int PanelTop => _rows.Count == 0 ? 592 : 788 - RowHeight * _rows.Count - 116;
    // Alt yazının başladığı satır. Sahnedeki eşyalar bunun üstünde kalmalıdır.
    protected int Ground => PanelTop;

    protected override void Draw(Graphics g)
    {
        DrawScene(g);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(0, 0, 800, 54));
        DrawTitle(g);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(0, PanelTop, 800, 800 - PanelTop));
        string text = Talking ? Words : Hint(Words);
        DrawVoices(g, text, new(48, PanelTop + 16, 704, _rows.Count > 0 ? 98 : Talking ? 150 : 128));
        if (Talking) ContinueMark.Draw(g, new(56, 768, 688, 24));
    }

    // Konuşan varsa adı satırın üstünde altın durur, iki kişi aynı sayfada konuşabilir.
    private void DrawVoices(Graphics g, string text, Rectangle area)
    {
        string[] lines = text.Split('\n');
        if (!lines.Any(x => x.Length > 2 && x[1] == '|'))
        {
            UiTheme.DrawWrappedFit(g, text, UiTheme.Body, UiTheme.Small, UiTheme.Text, area);
            return;
        }
        int each = area.Height / lines.Length, y = area.Y;
        foreach (string line in lines)
        {
            bool named = line.Length > 2 && line[1] == '|';
            string name = named ? NameOf(line[0]) : "";
            if (name != "") UiTheme.DrawTextCentered(g, name, UiTheme.Small, UiTheme.Gold, new(area.X, y, area.Width, 24));
            int top = name == "" ? 0 : 26;
            UiTheme.DrawWrappedFit(g, named ? line[2..] : line, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(area.X, y + top, area.Width, each - top));
            y += each;
        }
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (button.Skin == null) { DrawMarker(g, button, 52); return; }
        base.DrawButton(g, button);
        if (!_rows.TryGetValue(button, out string? label)) return;
        Color color = !button.Enabled ? UiTheme.Muted : button.IsHovered || button.Selected ? UiTheme.Gold : UiTheme.Text;
        UiTheme.DrawWrappedFit(g, label, UiTheme.Body, UiTheme.Small, color, Rectangle.Inflate(button.Bounds, -18, -9));
    }

    // ---- Denetim ----
    internal bool TalkingForQa => Talking;
    internal string TextForQa => Words;
    internal string[] RowsForQa => [.. _rows.Where(x => x.Key.Enabled).Select(x => x.Value)];
    internal void PressForQa(string label)
    {
        var row = _rows.FirstOrDefault(x => x.Value.Contains(label, StringComparison.Ordinal)).Key ??
            ButtonsForQa.FirstOrDefault(x => x.Text.Contains(label, StringComparison.Ordinal));
        if (row is not { Enabled: true }) throw new InvalidOperationException($"“{label}” yok: " + string.Join(" | ", _rows.Values.Concat(ButtonsForQa.Select(x => x.Text))));
        row.OnClick();
    }
    internal void TicksForQa(int ticks) { for (int i = 0; i < ticks; i++) { Tick++; Animate(); } Invalidate(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
