using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen
{
    private PixelButton? _bondStrip;
    private StandingView? _bond;
    private Action? _closeBond;
    internal bool BondOpen=>_bondOpen;
    internal void OpenPairForQa(Partnership pair)=>PairTalk(pair,pair.B);
    private bool _bondOpen=>_closeBond!=null;
    private ResidentData? Bonded=>_artisan ?? _talk?.Data;
    private string BondLine=>$"{ShortName(Bonded!.Person.NpcId)}  ·  Sana karşı korku {_bond!.Own.Fear}  ·  saygı {_bond.Own.Respect}  ·  Neden?";

    // Seçenekler her yenilendiğinde bir kez okunur. Çizim sırasında kayıt taranmaz.
    private void AddBond(Action restore)
    {
        if(Bonded is not { } person || _villageLog)return;
        _bond=_session.Living.StandingOf(person.Person.NpcId);
        if(_bondOpen)return;
        _bondStrip=Target(new(65,212,670,34),"Kişisel korku ve saygı",()=>OpenBond(restore));
    }

    private void OpenBond(Action restore)
    {
        var view=_bond!;
        var (news,result,page)=(_newsText,_result,_page);
        string own=view.Reasons.Length==0?"Aranızda bunu değiştiren bir olay geçmedi.":
            string.Join("\n",view.Reasons.Select(x=>$"{x.Hour/24+1}. gün · {x.Reason} · {Gain(x)}"));
        _newsText=own+"\n"+(view.Source==""?"Şimdilik bir tepkisi yok.":$"Tepkisinin kaynağı: {view.Source}.")+
            $"\nYerleşimde konuşulan ayrı tutulur: korku {view.Town.Fear}, saygı {view.Town.Respect}.";
        _result=$"Kişisel korku {view.Own.Fear}  ·  Kişisel saygı {view.Own.Respect}";
        _page=0;
        _closeBond=()=>
        {
            _closeBond=null;
            (_newsText,_result,_page)=(news,result,page);
            restore();
        };
        ShowChoices([],"GERİ DÖN",_closeBond);
    }

    private static string Gain(StandingChange x)=>string.Join(", ",
        new[]{x.Fear>0?$"korku {x.Fear}":"",x.Respect>0?$"saygı {x.Respect}":""}.Where(t=>t!=""));

    private void PaintBond(Graphics g,PixelButton strip)
    {
        using var line=new Pen(Color.FromArgb(120,UiTheme.Gold));
        g.DrawLine(line,strip.Bounds.Left+20,strip.Bounds.Top,strip.Bounds.Right-20,strip.Bounds.Top);
        UiTheme.DrawTextCentered(g,BondLine,UiTheme.Small,strip.IsHovered || strip.Selected?UiTheme.Gold:UiTheme.Text,
            new(strip.Bounds.X,strip.Bounds.Y+3,strip.Bounds.Width,28));
    }
}
