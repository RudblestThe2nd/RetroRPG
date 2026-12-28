using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen
{
    private bool _villageLog;
    private VillageMeeting? _meeting;
    private static string ShortName(string id)=>StreetTalk.People[id].Person.Name.Split(' ')[0];

    private void VillageLog()
    {
        _meeting=null;
        _villageLog=true;
        _page=0;
        _result=$"Gün {_session.Day}  ·  {_session.Hour:00}.00";
        if(Partnership.All.TryGetValue(_town,out var p))
        {
            PairLog(p);
            return;
        }
        var entries=_session.Living.Meetings().OrderByDescending(x=>x.Started).ToArray();
        _newsText=entries.Length==0?"Henüz bir yardım isteği yok. Köylüler kendi işleriyle meşgul.":
            "Köyde kim kimin elinden tuttu? Son konuşmaları görmek için bir ikili seç.";
        List<(string,Action)> choices=[];
        foreach(var m in entries)
        {
            var j=m.Job;
            string title=m.State=="asked"?"Yardım istedi":m.Tie;
            if(j.To=="ciftci" && _session.Living.LedgerOffered)title="Görev · Tilda’yla konuş";
            choices.Add(($"{ShortName(j.From)} ve {ShortName(j.To)}  ·  {title}",()=>ReadMeeting(m)));
        }
        choices.Add(("Bir saat bekle",()=>{_session.AdvanceHours(1);Host.Autosave();VillageLog();}));
        ShowChoices(choices,"HALKA DÖN",ListPeople);
    }

    private void ReadMeeting(VillageMeeting m)
    {
        _meeting=m;
        var j=m.Job;
        string a=ShortName(j.From),b=ShortName(j.To);
        _result=$"Gün {m.Started/24+1}  ·  {m.Started%24:00}.00  ·  {m.Tie}";
        _newsText=$"{a}  ·  {j.Ask}\n{b}  ·  "+(m.State=="asked"?"Yanıt bekleniyor…":m.State is "done" or "settled"?j.Yes:j.No);
        ShowChoices([],_town=="greenford"?"KÖYDE BUGÜN":"BUGÜNE DÖN",VillageLog);
    }

    private void PaintMeeting(Graphics g,VillageMeeting meeting)
    {
        var j=meeting.Job;
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(41,271,718,400));
        void Person(string id,string other,int trust,int x,bool left)
        {
            YelFace.Draw(g,Images,id,left,new(x-78,292,156,156),0,0,true);
            UiTheme.DrawTextCentered(g,ShortName(id),UiTheme.Heading,UiTheme.Gold,new(x-150,449,300,36));
            int close=_session.Living.Bond(id,other,"closeness");
            UiTheme.DrawTextCentered(g,$"Güven {trust:+0;-0;0}   ·   Yakınlık {close:+0;-0;0}",
                UiTheme.Small,UiTheme.Text,new(x-163,493,326,32));
        }
        Person(j.From,j.To,meeting.Trust,226,false);
        Person(j.To,j.From,meeting.Reverse,574,true);
        string note=meeting.State switch
        {
            "asked"=>"Yanıt bir saat içinde gelecek.",
            "refused"=>"İş yarım kaldı. İkisi de bir süre kendi işine bakacak.",
            _=>j.Done
        };
        UiTheme.DrawWrappedFit(g,note,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(87,543,626,97));
    }
}
