using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen
{
    private NewsRoll? _newsDie;
    private long _dieAt;
    private string _replyAfterDie="";
    private PixelButton? _dieNext;
    internal int? TestDieMs;
    private int DieMs=>TestDieMs??(int)(Environment.TickCount64-_dieAt);
    private string DieSummary()
    {
        var roll=_newsDie!;
        return DiceWait.Result(roll.Die,roll.Check.Dc,roll.Passed);
    }

    private bool _ledgerDie;
    private bool _pairDie;
    private void StartNewsDie(NewsRoll roll,string reply,bool ledger=false,bool pair=false)
    {
        Reset();
        _speech?.Dispose();
        _speech=null;
        _ledgerDie=ledger;
        _pairDie=pair;
        _newsDie=roll;
        _replyAfterDie=reply;
        _dieAt=Environment.TickCount64;
        _faceClock.Start();
        CombatAudio.Play(CombatSound.Dice);
        _dieNext=Target(new(240,613,320,58),"DEVAM",FinishNewsDie,menu:true);
        _dieNext.Enabled=false;
    }

    protected override bool PressOn()
    {
        if(_newsDie==null)return false;
        if(DieMs>=DiceWait.ReadyMs)FinishNewsDie(); else _dieAt=DiceWait.Hurry(_dieAt);
        return true;
    }

    private void FinishNewsDie()
    {
        if(DieMs<DiceWait.ReadyMs)return;
        _result=DieSummary();
        _newsDie=null;
        _dieNext=null;
        _newsText=_spokenNews=_replyAfterDie;
        ShowChoices([],"SOHBETE DÖN",ReturnLocal);
    }

    private void DrawNewsDie(Graphics g)
    {
        var roll=_newsDie!;
        int ms=DieMs;
        UiTheme.DrawImage(g,Images.Get("assets/final-production-v6/rooms/01/han-bg.png"),CanvasRectangle);
        UiTheme.Shade(g,CanvasRectangle,175);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(68,86,664,625));
        UiTheme.DrawTextCentered(g,(roll.Check.Skill=="Tehdit"?"TEHDİT":"İKNA")+"  ·  "+_talk!.Data.Person.Name,UiTheme.Heading,UiTheme.Gold,new(92,126,616,45));
        UiTheme.DrawTextCentered(g,$"Zarda en az {roll.Check.Minimum} gelmeli",UiTheme.Body,UiTheme.Text,new(95,182,610,44));
        RollingD20.Draw(g,new(271,237,258,258),roll.Die.RawValue,Math.Max(0,32-ms/55),32);
        _dieNext!.Enabled=ms>=DiceWait.ReadyMs;
        if(ms<DiceWait.ReadyMs)return;
        ContinueMark.Draw(g,new(240,676,320,24));
        UiTheme.DrawTextCentered(g,DieSummary(),UiTheme.Body,roll.Passed?Color.LightGreen:Color.Salmon,new(78,499,644,50));
        string why=roll.Die.IsNaturalOne?"Doğal 1":roll.Die.IsNaturalTwenty?"Doğal 20":"";
        if(_pairDie && roll.Passed)why=roll.Check.Skill=="Tehdit"?"İtibar −3 · Güven −5 · +15 TP":"Ortaklık · İtibar +3 · +15 TP";
        else if(roll.Check.Skill=="Tehdit")why=roll.Passed?"İtibar −3 · Güven −5":"İtibar −5 · Güven −5";
        else if(!roll.Passed && _ledgerDie)why="İmza yok. Defterin sureti sende.";
        else if(!roll.Passed && roll.Check.Skill!="Uzlaşma")why+=(why==""?"":"  ·  ")+"Güven −2";
        UiTheme.DrawTextCentered(g,why,UiTheme.Small,UiTheme.Text,new(100,553,600,39));
    }
}
