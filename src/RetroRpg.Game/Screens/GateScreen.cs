using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

// Eski kanalın üç kapağı. Üçüncü kapak seçilince sıra kesinleşir, ondan önce geri alınabilir.
internal sealed class GateScreen : RoomScreen
{
    private const string Keys3 = "bgk";
    private static readonly string[] Names = ["BENT KAPAĞI", "GÖL KAPAĞI", "KANAL KAPAĞI"];
    private static readonly string[] Places = ["yukarıda, devin dizinde", "aşağıda, suyun kıyısında", "ortada, köyün yanında"];
    private readonly GameSession _session;
    private readonly AshGates _gates;
    private readonly PixelButton[] _covers = new PixelButton[3];
    private readonly PixelButton _undo;
    private readonly PixelButton _leave;
    private string _order = "";
    private StoryOutcome? _result;

    public GateScreen(MainGameForm host, GameSession session, AshGates gates) : base(host)
    {
        _session = session;
        _gates = gates;
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            _covers[i] = Target(new(28 + 250*i, 612, 244, 54), $"{i+1} · {Names[i]}", () => Open(index), menu: true, small: true);
        }
        _undo = Target(new(120, 728, 250, 50), "SONUNCUYU GERİ AL", Undo, menu: true, small: true);
        _leave = Target(new(430, 728, 250, 50), "UZAKLAŞ", GoOn, menu: true, small: true);
        Refresh3();
    }

    private void Refresh3()
    {
        for (int i = 0; i < 3; i++) _covers[i].Enabled = _result is null && !_order.Contains(Keys3[i]);
        _undo.Visible = _result is null;
        _undo.Enabled = _order.Length > 0;
        _leave.Text = _result is null ? "UZAKLAŞ" : "DEVAM  ·  ENTER";
        Invalidate();
    }

    private void Open(int index)
    {
        if (_result is not null || _order.Contains(Keys3[index])) return;
        _order += Keys3[index];
        CombatAudio.Play(CombatSound.Gate);
        if (_order.Length == 3)
        {
            _result = _gates.Resolve(_session, new StoryChoice(_order, "", "", []), null);
            CombatAudio.Play(_result.Success ? CombatSound.BellMid : CombatSound.Roar);
        }
        Refresh3();
    }

    private void Undo()
    {
        if (_result is not null || _order.Length == 0) return;
        _order = _order[..^1];
        Refresh3();
    }

    private void GoOn()
    {
        if (_result is not null) { Host.FinishStory(_gates); return; }
        _session.Story.Flags.Remove("ash:gates");
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    protected override void Back() => GoOn();
    protected override bool PressOn()
    {
        if (_result is null) return false;
        GoOn();
        return true;
    }

    public override void HandleKey(Keys key)
    {
        if (key is >= Keys.D1 and <= Keys.D3) Open(key - Keys.D1);
        else if (key == Keys.Back) Undo();
        else base.HandleKey(key);
    }

    protected override void Draw(Graphics g)
    {
        if (_result is { Success: false })
            FlourCartFilm.Draw(g, Images, _gates.Scene, FlourCartFilm.LastTick);
        else
        {
            string picture = _result is null ? "three-gates" : "giant-kneels";
            UiTheme.DrawImage(g, Images.Get($"{AshHighlands.Folder}/{picture}.png"), new(0, 0, 800, 540));
        }
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(12, 452, 776, 338));
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(230, 424, 340, 50));
        UiTheme.DrawTextCentered(g, "ÜÇ KAPAK", UiTheme.Heading, UiTheme.Gold, new(234, 427, 332, 44));
        if (_result is not null)
        {
            UiTheme.DrawWrappedFit(g, _result.Text, UiTheme.Body, UiTheme.Small, _result.Success ? UiTheme.Success : UiTheme.Gold, new(56, 484, 688, 118));
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            var slot = new Rectangle(130 + 184*i, 484, 172, 48);
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, slot);
            string text = i < _order.Length ? Names[Keys3.IndexOf(_order[i])].Split(' ')[0] : $"{i+1}.";
            UiTheme.DrawTextCentered(g, text, UiTheme.Body, i < _order.Length ? UiTheme.Gold : UiTheme.Muted, slot);
        }
        string clue = _session.Story.HasFlag("ash:plan")
            ? "Okulun duvarındaki rakamlar: göl 1, kanal 2, bent 3."
            : "Finn’in şarkısı: “Önce sofrayı kur, sonra koridoru süpür, kapıyı en son aç.”";
        UiTheme.DrawWrappedCentered(g, clue, UiTheme.Small, UiTheme.Gold, new(44, 538, 712, 34));
        UiTheme.DrawTextCentered(g, "Kapakları açma sırasını seç. Üçüncüden sonra geri dönüş yok.", UiTheme.Small, UiTheme.Text, new(44, 574, 712, 30));
        for (int i = 0; i < 3; i++)
            UiTheme.DrawTextCentered(g, Places[i], UiTheme.Small, UiTheme.Muted, new(28 + 250*i, 672, 244, 30));
    }
}
