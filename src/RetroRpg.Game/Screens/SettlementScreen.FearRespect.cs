using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Durum ekranı korku, saygı ve son nedenleri gösterir. Yardım ile meydan okuma yalnız oyuncu isterse başlar.
internal abstract partial class SettlementScreen
{
    private string _standingText="";
    private Standing _standing=new(0,0);
    private StandingChange[] _standingNews=[];

    private void OpenOverview()
    {
        if (TownKey is not string town) return;
        _overview = Session.Living.Settlement(town);
        string block = Session.Living.AidBlock(town);
        _standingText = block=="" ? "Sana yardım etmek isteyenler var." : block;
        if (Session.Justice.Wanted(town).Length>0) _standingText = $"Burada aranıyorsun. Hesap {Session.Justice.Bill(town)} altın. HALK içindeki kanun ekranına bak.";
        OverviewButtons(town);
    }

    private void OverviewButtons(string town)
    {
        ResetTargets();
        _standing = Session.Living.TownStanding(town);
        _standingNews = Session.Living.StandingNews(town);
        if (Session.Living.AidBlock(town)=="")
            Target(new(122,608,268,52),"YARDIM İSTE",()=>
            {
                if (Session.Living.AskAid(town,out _standingText)) Host.Autosave();
                OverviewButtons(town);
            },menu:true);
        if (Session.Living.RivalFor(town) is { } rival)
            Target(new(410,608,268,52),"MEYDAN OKUMA",()=>OfferRival(town,rival),menu:true);
        Target(new(254,676,292,52),"GERİ DÖN",ShowVillage,menu:true);
        Invalidate();
    }

    private void OfferRival(string town,Rival rival)
    {
        _standingText = rival.Call+" İstersen reddet.";
        ResetTargets();
        Target(new(122,608,268,52),"KABUL ET",()=>
        {
            if (Session.Living.RivalBattle(town) is { } fight) Host.StartLocalBattle(fight);
        },menu:true);
        Target(new(410,608,268,52),"REDDET",OpenOverview,menu:true);
        Target(new(254,676,292,52),"GERİ DÖN",ShowVillage,menu:true);
        Invalidate();
    }

    private void DrawOverview(Graphics g, SettlementState state)
    {
        string town = TownKey!;
        UiTheme.Shade(g,CanvasRectangle,125);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(84,44,632,712));
        UiTheme.DrawTextCentered(g,Place,UiTheme.Heading,UiTheme.Gold,new(114,68,572,40));
        void Row(string caption,int value,int y,Brush fill)
        {
            UiTheme.DrawTextCentered(g,caption,UiTheme.Body,UiTheme.Text,new(111,y,218,32));
            g.FillRectangle(Brushes.Black,340,y+6,254,20);
            g.FillRectangle(fill,342,y+8,value*250/100,16);
            UiTheme.DrawTextCentered(g,value.ToString(),UiTheme.Body,UiTheme.Gold,new(600,y,80,32));
        }
        Row("Refah",state.Prosperity,114,Brushes.Goldenrod);
        Row("Güvenlik",state.Security,152,Brushes.Goldenrod);
        Row("Nüfus",state.Population,190,Brushes.Goldenrod);
        Row("Halk memnuniyeti",state.Morale,228,Brushes.Goldenrod);
        Row("Korku",_standing.Fear,266,Brushes.Firebrick);
        Row("Saygı",_standing.Respect,304,Brushes.SteelBlue);
        UiTheme.DrawTextCentered(g,$"Yerel itibar {Session.Living.Reputation(town):+0;-0;0}   ·   İtibar aralığı −100 ile +100",
            UiTheme.Small,UiTheme.Text,new(107,344,586,28));
        UiTheme.DrawWrappedFit(g,Session.Living.SettlementScene(town),UiTheme.Body,UiTheme.Small,
            UiTheme.Gold,new(122,376,556,62));
        UiTheme.DrawTextCentered(g,"Son konuşulanlar",UiTheme.Body,UiTheme.Text,new(122,440,556,30));
        var news = _standingNews;
        if (news.Length==0)
            UiTheme.DrawTextCentered(g,"Hakkında henüz bir şey duyulmadı.",UiTheme.Small,UiTheme.Muted,new(122,474,556,24));
        for (int i=0;i<news.Length;i++)
        {
            string gain = string.Join(", ",new[]{news[i].Fear>0?$"korku +{news[i].Fear}":"",news[i].Respect>0?$"saygı +{news[i].Respect}":""}.Where(x=>x!=""));
            UiTheme.DrawTextCentered(g,$"{news[i].Hour/24+1}. gün · {news[i].Reason} · {gain}",UiTheme.Small,UiTheme.Gold,new(108,472+i*25,584,24));
        }
        UiTheme.DrawWrappedFit(g,_standingText,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(122,550,556,54));
    }
}
