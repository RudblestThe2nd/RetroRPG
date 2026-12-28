using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

// Kimlikten özete kadar aynı portre ve adım göstergesi kullanılır.
internal static class CreationLayout
{
    public const string Balcony = "assets/final-production-v6/ui/creation/twilight-balcony.png";
    public static readonly Rectangle Back = new(186,690,186,58);
    public static readonly Rectangle Next = new(393,690,222,58);
    public static readonly Rectangle Name = new(61,395,223,56);
    public static readonly Color Ivory = Color.FromArgb(255,235,184);

    public static void Banner(Graphics g,string title,int step)
    {
        using var burgundy=new SolidBrush(Color.FromArgb(102,23,37));
        using var gold=new Pen(UiTheme.Gold,2);
        Point[] gem=[new(132,95),new(166,65),new(634,65),new(668,95),new(634,125),new(166,125)];
        g.FillPolygon(burgundy,gem);
        g.DrawPolygon(gold,gem);
        UiTheme.DrawTextCentered(g,title,UiTheme.Title,Ivory,new(172,67,456,54));
        for (int i=0;i<12;i++)
        {
            int x=268+24*i;
            int y=125;
            int r=i==step ? 9 : 5;
            Point[] diamond=[new(x-r,y),new(x,y-r),new(x+r,y),new(x,y+r)];
            g.FillPolygon(i<=step ? Brushes.Wheat : Brushes.Black,diamond);
            g.DrawPolygon(Pens.Peru,diamond);
        }
    }

    public static void Frame(Graphics g,UiImages images,string heading,int step,PlayerCharacter player,int portrait,string? editing=null)
    {
        UiTheme.DrawImage(g,images.Get(Balcony),new(0,0,800,800));
        Banner(g,heading,step);
        UiTheme.DrawPanel(g,images,PanelStyle.StoneWood,new(299,151,444,516));
        UiTheme.DrawPanel(g,images,PanelStyle.GoldFrame,new(61,191,223,218));
        var image=images.Get(CharacterArt.PortraitPath(player.Race.Id,player.Gender,portrait));
        UiTheme.DrawImageFit(g,image,new(70,199,205,205),trimEdges:true);
        UiTheme.DrawPanel(g,images,PanelStyle.StoneWood,Name);
        UiTheme.DrawTextCentered(g,editing??player.Name,UiTheme.Heading,Ivory,Rectangle.Inflate(Name,-9,-3));
        UiTheme.DrawPanel(g,images,PanelStyle.GoldFrame,new(61,462,223,205));
        if (editing!=null)
        {
            UiTheme.DrawTextCentered(g,"KARAKTER ADI",UiTheme.Body,UiTheme.Gold,new(65,480,215,32));
            UiTheme.DrawWrappedCentered(g,"Adını klavyeyle yaz. Silmek için adına tıkla.",UiTheme.Small,UiTheme.Text,new(77,515,191,81));
            UiTheme.DrawTextCentered(g,$"{editing.Length-1} / 16",UiTheme.Body,UiTheme.Muted,new(70,604,205,36));
        }
        else CreationStats.Draw(g, images, player, step == CharacterCreationScreen.RaceStep);
    }

    public static PlayerCharacter Preview(CharacterCreationDraft draft)
    {
        var player=draft.CreatePlayer();
        ItemCatalog.GiveStartingKit(player);
        return player;
    }
}
