namespace RetroRpg.Game.Screens;

// Sahneye çizilen nesne ve alt menü düğmesi aynı fare ve klavye yolunu kullanır.
internal abstract class RoomScreen(MainGameForm host) : GameScreen(host)
{
    private readonly List<PixelButton> _targets = [];
    private readonly Dictionary<PixelButton, string> _tips = [];
    private readonly Dictionary<PixelButton, Point[]> _outlines = [];
    private int _focus = -1;

    protected PixelButton Target(Rectangle area, string title, Action activate, string tip = "", bool menu = false, Point[]? outline = null, bool small = false)
    {
        var button = AddButton(new PixelButton(area, title, activate)
        {
            Skin = small ? PixelButton.Medium : menu ? PixelButton.MedievalLarge : null,
            Font = small ? UiTheme.Small : null
        });
        _targets.Add(button);
        _tips[button] = tip;
        if (outline != null) _outlines[button] = outline;
        return button;
    }

    protected void ResetTargets()
    {
        ClearButtons();
        _targets.Clear();
        _tips.Clear();
        _outlines.Clear();
        _focus = -1;
    }

    protected string Hint(string fallback)
    {
        var button = _targets.FirstOrDefault(b => b.IsHovered || b.Selected);
        return button != null && _tips[button].Length > 0 ? _tips[button] : fallback;
    }

    protected abstract void Back();

    protected void FocusTarget(int index)
    {
        foreach (var t in _targets) t.IsHovered = t.Selected = false;
        _focus = index;
        _targets[index].Selected = true;
        Invalidate();
    }

    internal void PointerForQa(int x,int y,bool click)
    {
        OnMouseMove(new MouseEventArgs(MouseButtons.None,0,x,y,0));
        if (!click) return;
        var press = new MouseEventArgs(MouseButtons.Left,1,x,y,0);
        OnMouseDown(press);
        OnMouseUp(press);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_focus >= 0)
        {
            _targets[_focus].Selected = false;
            _focus = -1;
            Invalidate();
        }
        base.OnMouseMove(e);
    }

    // Ok tuşuyla bir yer seçildiyse Enter önce orayı açar, bekleyen yazıyı geçirmez.
    protected virtual bool PicksFirst => false;

    public override void HandleKey(Keys key)
    {
        if (key == Keys.Escape) { Back(); return; }
        if (IsPressKey(key))
        {
            if (!(PicksFirst && _focus >= 0) && PressOn()) return;
            // Sayfada yalnız DEVAM varsa onu ayrıca seçmek gerekmez.
            int index = _focus < 0 && _targets.Count == 1 && _targets[0].Text == "DEVAM" ? 0 : _focus;
            if (index >= 0 && _targets[index].Enabled && _targets[index].Visible) ClickButton(_targets[index]);
            return;
        }
        if (key is not (Keys.Left or Keys.Right or Keys.Up or Keys.Down) || _targets.Count == 0) return;
        int direction = key is Keys.Left or Keys.Up ? -1 : 1;
        foreach (var target in _targets) target.IsHovered = target.Selected = false;
        if (_focus < 0 && direction < 0) _focus = 0;
        for (int i=0;i<_targets.Count;i++)
        {
            _focus = (_focus + direction + _targets.Count) % _targets.Count;
            if (_targets[_focus].Visible && _targets[_focus].Enabled) break;
        }
        if (!_targets[_focus].Enabled || !_targets[_focus].Visible) { _focus = -1; return; }
        _targets[_focus].Selected = true;
        CombatAudio.Play(CombatSound.Select);
        Invalidate();
    }

    protected override void ClickButton(PixelButton button)
    {
        CombatAudio.Play(CombatSound.Select);
        base.ClickButton(button);
    }

    protected void DrawMarker(Graphics g, PixelButton button, int topEdge = 0)
    {
        if (!button.IsHovered && !button.Selected) return;
        var b = button.Bounds;
        // Dıştan içe incelen beyaz çizgiler nesnenin içindeki ayrıntıları örtmez.
        void Stroke(int width, int alpha)
        {
            using var pen = new Pen(Color.FromArgb(alpha, Color.White), width)
                { LineJoin = System.Drawing.Drawing2D.LineJoin.Round };
            if (_outlines.TryGetValue(button, out var outline)) g.DrawPolygon(pen,outline);
            else g.DrawRectangle(pen,b);
        }
        Stroke(16, 20);
        Stroke(10, 40);
        Stroke(6, 74);
        Stroke(button.IsPressed ? 3 : 2, 255);
        int w = Math.Clamp(button.Text.Length * 13 + 36, 150, 320);
        int x = Math.Clamp(b.Left+b.Width/2, w/2+5, 795-w/2);
        bool below = b.Top < topEdge + 54;
        int offset = button.IsPressed ? 31 : 34;
        DrawLabel(g,button.Text,new(x,below ? b.Bottom+offset : b.Top-offset),w,true,below);
    }

    protected static void DrawLabel(Graphics g, string title, Point center, int width, bool active = false, bool below = false)
    {
        int cy = center.Y;
        var label = new Rectangle(center.X-width/2,cy-17,width,34);
        using var fill = new SolidBrush(Color.FromArgb(236,26,19,19));
        using var rim = new Pen(active ? Color.White : Color.FromArgb(172,121,73),2);
        g.FillRectangle(fill,label);
        g.DrawRectangle(rim,label);
        UiTheme.DrawTextCentered(g,title,UiTheme.Small,active ? Color.White : UiTheme.Gold,label);
        int y1 = below ? label.Top-3 : label.Bottom+3;
        using var diamond = new SolidBrush(active ? Color.White : UiTheme.Gold);
        g.FillPolygon(diamond,new Point[]{new(center.X-6,y1),new(center.X+6,y1),new(center.X,y1+(below ? -6 : 6))});
    }
}
