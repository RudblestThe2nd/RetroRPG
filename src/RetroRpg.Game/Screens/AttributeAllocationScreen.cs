using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;

namespace RetroRpg.Game.Screens;

internal sealed class AttributeAllocationScreen : CreationScreen
{
    private static readonly string[] Names = ["GÜÇ", "ÇEVİKLİK", "DAYANIKLILIK", "ZEKÂ", "BİLGELİK", "KARİZMA"];
    private readonly CharacterCreationDraft _draft;
    private readonly PixelButton[] _minus=new PixelButton[6], _plus=new PixelButton[6];

    public AttributeAllocationScreen(MainGameForm host, CharacterCreationDraft draft) : base(host)
    {
        _draft = draft;
        for (int i = 0; i < Names.Length; i++)
        {
            int index = i;
            _minus[i]=AddButton(new PixelButton(new Rectangle(611, 230 + i * 54, 46, 44), "−", () => Change(index, -1)) { Skin = PixelButton.Medium });
            _plus[i]=AddButton(new PixelButton(new Rectangle(672, 230 + i * 54, 46, 44), "+", () => Change(index, 1)) { Skin = PixelButton.Medium });
        }
        BackButton = AddButton(new PixelButton(CreationLayout.Back, "GERİ", () => Host.ShowCharacterCreation(_draft)) { Skin = PixelButton.MedievalLarge });
        NextButton = AddButton(new PixelButton(CreationLayout.Next, "ÖZETİ GÖR", Continue) { Skin = PixelButton.Confirm });
        UpdateButtons();
    }

    private void Change(int index, int amount)
    {
        if (_draft.Adjust(index, amount))
        {
            UpdateButtons();
            Invalidate();
        }
        else System.Media.SystemSounds.Beep.Play();
    }

    private void UpdateButtons()
    {
        NextButton.Enabled = _draft.PointsRemaining == 0;
        for(int i=0;i<6;i++)
        {
            _minus[i].Enabled=_draft.AssignedPoints[i]>0;
            _plus[i].Enabled=!NextButton.Enabled;
        }
    }
    private void Continue() => Host.ShowCharacterSummary(_draft);

    protected override void Draw(Graphics g)
    {
        var player=CreationLayout.Preview(_draft);
        CreationLayout.Frame(g,Images,"ÖZELLİK PUANLARI",10,player,_draft.PortraitIndex);
        UiTheme.DrawTextCentered(g,$"Kalan puan  ·  {_draft.PointsRemaining}",UiTheme.Heading,
            NextButton.Enabled ? UiTheme.Success : UiTheme.Gold,new(310,166,420,48));
        var stats=player.Stats;
        int[] values=[stats.Strength,stats.Dexterity,stats.Constitution,stats.Intelligence,stats.Wisdom,stats.Charisma];
        for(int i=0;i<6;i++)
        {
            int y=230+i*54;
            UiTheme.DrawPanel(g,Images,PanelStyle.Stone,new(318,y,280,44));
            UiTheme.DrawTextCentered(g,Names[i],UiTheme.Small,UiTheme.Text,new(321,y,144,44));
            UiTheme.DrawTextCentered(g,values[i].ToString(),UiTheme.Heading,_draft.AssignedPoints[i]>0 ? UiTheme.Gold : UiTheme.Text,new(472,y,54,44));
            int bonus=CharacterStats.Modifier(values[i]);
            UiTheme.DrawTextCentered(g,$"{bonus:+0;-0;+0}",UiTheme.Body,UiTheme.Success,new(537,y,50,44));
        }
        UiTheme.DrawTextCentered(g,$"Hareket {player.Race.Movement}   ·   İnisiyatif {player.InitiativeBonus:+0;-0;+0}",UiTheme.Body,UiTheme.Gold,new(309,562,423,32));
        UiTheme.DrawWrappedCentered(g,"Yeşil değer zar bonusun. Her iki puanda bir artar.",UiTheme.Small,UiTheme.Text,new(325,595,392,58));
    }
}
