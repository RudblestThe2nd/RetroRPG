using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal sealed class MineBellScreen : RoomScreen
{
    private static readonly Point[] Gems = [new(236, 262), new(400, 254), new(564, 246)];
    private static readonly Color[] Colors = [Color.Orange, Color.Cyan, Color.Violet];
    private static readonly CombatSound[] Sounds = [CombatSound.BellLow, CombatSound.BellMid, CombatSound.BellHigh];
    private readonly GameSession _session;
    private readonly MineBells _bells;
    private readonly string _tune;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 50 };
    private readonly PixelButton[] _hanging = new PixelButton[3];
    private readonly PixelButton[] _keys = new PixelButton[3];
    private readonly PixelButton _repeat;
    private readonly PixelButton _undo;
    private readonly PixelButton _leave;
    private string _played = "";
    private int _step;
    private int _flash;
    private int _lit;
    private StoryOutcome? _result;

    public MineBellScreen(MainGameForm host, GameSession session, MineBells bells) : base(host)
    {
        _session = session;
        _bells = bells;
        _tune = MineBells.Tune(session);
        string[] labels = ["1   PES", "2   ORTA", "3   TİZ"];
        for (int i = 0; i < 3; i++)
        {
            int note = i;
            _hanging[i] = Target(new(Gems[i].X-53,205,106,107-14*i),labels[i],()=>Ring(note));
            _keys[i] = AddButton(new PixelButton(new Rectangle(Gems[i].X-76, 424, 152, 49), labels[i], () => Ring(note))
                { Skin = PixelButton.Medium });
        }
        _repeat = AddButton(new PixelButton(new Rectangle(55, 709, 220, 56), "TEKRAR DİNLE", Listen) { Skin = PixelButton.Medium });
        _undo = AddButton(new PixelButton(new Rectangle(295, 709, 210, 56), "SON SESİ SİL", Undo) { Skin = PixelButton.Medium });
        _leave = AddButton(new PixelButton(new Rectangle(525, 709, 220, 56), "UZAKLAŞ", ReturnToMap) { Skin = PixelButton.Medium });
        _timer.Tick += (_, _) => Advance();
        Listen();
    }

    private bool Listening => _step < 60;
    private void Listen()
    {
        if (_result is not null) return;
        _step = 0;
        _played = "";
        _flash = 0;
        _timer.Start();
        RefreshControls();
    }

    private void RefreshControls()
    {
        bool ready = !Listening && _result is null;
        _repeat.Enabled = ready;
        _undo.Enabled = ready && _played.Length > 0;
        for (int i = 0; i < 3; i++)
        {
            _hanging[i].Enabled = _keys[i].Enabled = ready;
            _keys[i].Selected = _flash > 0 && _lit == i;
        }
        Invalidate();
    }

    private void Flash(int note)
    {
        _lit = note;
        _flash = 10;
        CombatAudio.Play(Sounds[note]);
    }

    private void Advance()
    {
        if (_flash > 0) _flash--;
        if (Listening)
        {
            _step++;
            if (_step % 14 == 7) Flash(_tune[_step/14] - '1');
        }
        // Son sesin sonucu oyuncu basana kadar yazılı kalır.
        if (_result is not null) _leave.Text = "DEVAM  ·  ENTER";
        if (!Listening && _flash == 0) _timer.Stop();
        RefreshControls();
    }

    private void Ring(int note)
    {
        if (Listening || _result is not null) return;
        Flash(note);
        _timer.Start();
        _played += (char)('1' + note);
        if (_played.Length == _tune.Length)
            _result = _bells.Resolve(_session, new StoryChoice(_played, "", "", []), null);
        RefreshControls();
    }

    private void Undo()
    {
        if (!_undo.Enabled) return;
        _played = _played[..^1];
        _flash = 0;
        RefreshControls();
    }

    protected override bool PressOn()
    {
        if (_result is null || _flash > 0) return false;
        Host.FinishStory(_bells);
        return true;
    }

    private void ReturnToMap()
    {
        if (_result is not null) { PressOn(); return; }
        _session.Story.Flags.Remove("mine:ring");
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    protected override void Back() => ReturnToMap();

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if(button.Skin != null) base.DrawButton(g,button);
        else if(button.Enabled) DrawMarker(g,button);
    }

    public override void HandleKey(Keys key)
    {
        switch (key)
        {
            case Keys.D1: case Keys.NumPad1: Ring(0); break;
            case Keys.D2: case Keys.NumPad2: Ring(1); break;
            case Keys.D3: case Keys.NumPad3: Ring(2); break;
            case Keys.Back: Undo(); break;
            case Keys.Space when _repeat.Enabled: Listen(); break;
            case Keys.Escape: ReturnToMap(); break;
            default: if (!Listening && (_result is not null || key != Keys.Space)) base.HandleKey(key); break;
        }
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(RoomAtlas.Get("05-04").Image), new Rectangle(0,0,800,540));
        RoomProps.Bells(g,0,_lit,_flash);
        if (_flash > 0)
        {
            Point gem = Gems[_lit];
            int radius = 30 + (10-_flash)*6;
            using var halo = new SolidBrush(Color.FromArgb(110, Colors[_lit]));
            using var ring = new Pen(Color.FromArgb(25*_flash, Color.White), 4);
            g.FillEllipse(halo, gem.X-38, gem.Y-38, 76, 76);
            g.DrawEllipse(ring, gem.X-radius, gem.Y-radius, 2*radius, 2*radius);
        }
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(12, 496, 776, 292));
        string title = Listening ? "VARDİYA ÇANLARINI DİNLE" : _result is null ? "SIRA SENDE" : "VARDİYA ÇANLARI";
        UiTheme.DrawTextCentered(g, title, UiTheme.Heading, UiTheme.Gold, new Rectangle(30, 510, 740, 38));
        string hint = SlateMines.IsClear(_session) ? "Gizli bölme için dört sesi sondan başa çal."
            : "Dört sesi aynı sırayla çal, tek hakkın var. Çanlara tıkla veya 1, 2, 3 tuşlarını kullan.";
        UiTheme.DrawTextCentered(g, hint, UiTheme.Small, UiTheme.Text, new Rectangle(24, 550, 752, 36));
        for (int i = 0; i < _tune.Length; i++)
        {
            var slot = new Rectangle(208+i*98, 594, 88, 52);
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, slot);
            if (i < _played.Length)
                UiTheme.DrawTextCentered(g, _played[i].ToString(), UiTheme.Heading, Colors[_played[i]-'1'], slot);
            else if (Listening && _step >= i*14+7 && _step < i*14+18)
                UiTheme.DrawTextCentered(g, _tune[i].ToString(), UiTheme.Heading, Colors[_tune[i]-'1'], slot);
        }
        string message = _result?.Text ?? (_session.Story.HasFlag("mine:guide")
            ? "Runa'nın işareti   " + string.Join("  •  ", _tune.ToCharArray())
            : "Boşluk · tekrar dinle     Geri sil · son sesi sil");
        UiTheme.DrawTextCentered(g, message, UiTheme.Small, UiTheme.Gold, new Rectangle(30, 653, 740, 44));
    }

    internal void CheckBells(Action<int> capture)
    {
        _timer.Stop();
        for (int i = 0; i < 109; i++)
        {
            if (i is 63 or 75 or 87 or 99)
            {
                HandleKey(Keys.D1 + (_tune[(i-63)/12]-'1'));
                _timer.Stop();
            }
            capture(i);
            if (i < 108) Advance();
        }
        if (_result?.Success != true) throw new InvalidOperationException("Vardiya çanları kapıyı açmadı.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
