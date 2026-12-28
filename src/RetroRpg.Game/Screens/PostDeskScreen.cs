using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal sealed class PostDeskScreen : RoomScreen
{
    private readonly GameSession _session;
    private readonly PostDesk _desk;
    private readonly PixelButton[] _letters = new PixelButton[3];
    private readonly PixelButton[] _people = new PixelButton[3];
    private int _selected;
    private string _hint = "";

    public PostDeskScreen(MainGameForm host, GameSession session, PostDesk desk) : base(host)
    {
        _session = session;
        _desk = desk;
        string[] names = ["FIRIN · Bram","MEZARLIK · Ylva","KULE · Edrik"];
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            bool pending = session.Story.IsActive(PostDesk.Letters[i].Recipient);
            _letters[i] = Target(new(258 + 125*i,265,110,65),PostDesk.Letters[i].Seal,() => SelectLetter(index));
            _letters[i].Enabled = _letters[i].Visible = pending;
        }
        for (int i=0;i<3;i++)
        {
            int index=i;
            _people[i] = Target(new(42+244*i,587,228,54),names[i],()=>Deliver(index),menu:true);
            _people[i].Enabled = session.Story.IsActive(PostDesk.People[i]);
        }
        Target(new(276,715,248,53),"HARİTAYA DÖN",LeaveDesk,menu:true);
        SelectLetter(Array.FindIndex(_letters,b => b.Enabled));
    }

    private void SelectLetter(int index)
    {
        if (index < 0 || !_letters[index].Enabled) return;
        _selected = index;
        _hint = "Zarfı seç, sonra gideceğin kapıya tıkla.   1 / 2 / 3   ·   A / S / D";

        Invalidate();
    }

    private void Deliver(int person)
    {
        if (!_people[person].Enabled) return;
        int pay = GlacierMonastery.Pay(_session);
        var outcome = _desk.Deliver(_session, _selected, PostDesk.People[person]);
        if (!outcome.Success && !GlacierMonastery.Ended(_session))
        {
            pay -= GlacierMonastery.Pay(_session);
            _hint = $"Yanlış kapı. {outcome.Text} 1 saat gitti" + (pay > 0 ? $", ücretten {pay} altın düştü." : ".");
            CombatAudio.Play(CombatSound.BellLow);
            Host.Autosave();
            Invalidate();
            return;
        }
        CombatAudio.Play(CombatSound.BellHigh);
        Host.FinishStory(_desk);
    }

    private void LeaveDesk()
    {
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        switch (key)
        {
            case Keys.D1: case Keys.D2: case Keys.D3: SelectLetter(key-Keys.D1); break;
            case Keys.A: Deliver(0); break;
            case Keys.S: Deliver(1); break;
            case Keys.D: Deliver(2); break;
            default: base.HandleKey(key); break;
        }
    }

    protected override void Back() => LeaveDesk();

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        int i = Array.IndexOf(_letters,button);
        if (i<0) { base.DrawButton(g,button); return; }
        RoomProps.Letter(g,button.Bounds,i,i==_selected);
        DrawMarker(g,button);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get($"{GlacierMonastery.Folder}/night-map.png"),new Rectangle(0,0,800,540));
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new Rectangle(14,406,772,382));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new Rectangle(217,375,366,52));
        int left = _letters.Count(b => b.Enabled);
        UiTheme.DrawTextCentered(g,$"SAAT {_session.Hour:00}.00   ·   {3-left} / 3",UiTheme.Heading,UiTheme.Gold,new Rectangle(220,378,360,46));
        UiTheme.DrawWrappedCentered(g,PostDesk.Letters[_selected].Address,UiTheme.Body,UiTheme.Text,new Rectangle(68,435,664,96));
        string clock = !GlacierMonastery.Ticking(_session) ? "Büyük çan sustu   ·   her kapı 1 saat"
            : GlacierMonastery.HoursLeft(_session) switch
            {
                1 => "Kulede bir ışık yandı, Edrik uyanmış   ·   çana 1 saat",
                2 => "Yamaçtan bir avuç kar kaydı   ·   çana 2 saat",
                int hours => $"Çana {hours} saat   ·   her kapı 1 saat"
            };
        UiTheme.DrawTextCentered(g,clock,UiTheme.Small,UiTheme.Muted,new Rectangle(54,542,692,30));
        UiTheme.DrawWrappedCentered(g,_hint,UiTheme.Small,UiTheme.Gold,new Rectangle(42,652,716,56));
    }
}
