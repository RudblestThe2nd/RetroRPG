using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

internal sealed class CharacterSummaryScreen : CreationScreen
{
    private readonly CharacterCreationDraft _draft;

    public CharacterSummaryScreen(MainGameForm host, CharacterCreationDraft draft) : base(host)
    {
        _draft = draft;
        BackButton = AddButton(new PixelButton(CreationLayout.Back,"GERİ",()=>Host.ShowAttributeAllocation(_draft)){Skin=PixelButton.Medium});
        NextButton = AddButton(new PixelButton(CreationLayout.Next,"HİKÂYE SEÇ",()=>Host.ShowStorySelection(_draft)){Skin=PixelButton.Confirm});
    }

    protected override void Draw(Graphics g)
    {
        var player=CreationLayout.Preview(_draft);
        CreationLayout.Frame(g,Images,"KARAKTER ÖZETİ",11,player,_draft.PortraitIndex);
        UiTheme.DrawTextCentered(g,$"{player.Class.DisplayName}  ·  {player.Class.SubclassName}",UiTheme.Heading,UiTheme.Gold,new(310,164,420,42));
        string[] labels=["Güç","Çeviklik","Dayanıklılık","Zekâ","Bilgelik","Karizma"];
        var s=player.Stats;
        int[] values=[s.Strength,s.Dexterity,s.Constitution,s.Intelligence,s.Wisdom,s.Charisma];
        for(int i=0;i<6;i++)
        {
            int x=315+i%2*210,y=217+i/2*43;
            UiTheme.DrawPanel(g,Images,PanelStyle.Stone,new(x,y,201,38));
            UiTheme.DrawTextCentered(g,labels[i],UiTheme.Small,UiTheme.Text,new(x+2,y,141,38));
            UiTheme.DrawTextCentered(g,values[i].ToString(),UiTheme.Body,UiTheme.Gold,new(x+146,y,46,38));
        }
        UiTheme.DrawTextCentered(g,$"Hasar d{player.DamageDie}{player.DamageBonus:+#;-#;''}   ·   İnisiyatif {player.InitiativeBonus:+0;-0;+0}",UiTheme.Body,UiTheme.Success,new(310,346,420,38));
        UiTheme.DrawTextCentered(g,"GEÇMİŞ",UiTheme.Body,UiTheme.Gold,new(310,395,420,30));
        string history=string.Join("  ·  ",_draft.BackgroundChoices.Select(choice=>choice.DisplayName));
        UiTheme.DrawWrappedCentered(g,history,UiTheme.Small,UiTheme.Text,new(318,428,405,104));
        UiTheme.DrawTextCentered(g,"BAŞLANGIÇ EŞYALARI",UiTheme.Body,UiTheme.Gold,new(310,540,420,30));
        var kit=player.Inventory.Items.GroupBy(item=>item.Name).Select(group=>group.Count()>1 ? $"{group.Key} ×{group.Count()}" : group.Key);
        UiTheme.DrawWrappedCentered(g,string.Join("  ·  ",kit),UiTheme.Small,UiTheme.Text,new(318,573,405,80));
    }
}
