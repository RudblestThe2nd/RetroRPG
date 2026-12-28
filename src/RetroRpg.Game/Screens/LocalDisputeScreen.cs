using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal abstract partial class SettlementScreen
{
    private LocalDispute? _local;
    private YelSpeech? _localVoice;
    private Action? _returnLocal;
    protected Action? _openLocal;
    internal bool InDispute=>_local!=null;
    private string? _speaker;
    private string _line="";
    private long _lineAt;
    private bool _inspect;
    private bool _recall;

    protected void OfferLocal(Action back,bool yard)
    {
        if(TownKey==null || !LocalDispute.All.TryGetValue(TownKey,out var d) ||
            !_actors.ContainsKey(d.A) || !_actors.ContainsKey(d.B))return;
        _openLocal=()=>
        {
            _local=d;
            _returnLocal=back;
            _voices?.Dispose();
            _voices=null;
            _actors.Clear();
            _recall=Session.News.LocalOutcome(d.Town)!="";
            if(_recall)LocalResult();
            else Say(d.A,d.Opening,("DEVAM",()=>Say(d.B,d.Reply,LocalOptions())));
        };
        Target(yard?new(276,631,248,48):new(357,705,184,32),
            Session.News.LocalOutcome(d.Town)==""?"TARTIŞMA · K":"KARARIN · K",_openLocal,menu:true);
    }

    private void CloseLocal()
    {
        _localVoice?.Dispose();
        _localVoice=null;
        _local=null;
        _returnLocal!();
    }

    private void Say(string? id,string text,params (string Name,Action Run)[] options)
    {
        _localVoice?.Dispose();
        _speaker=id;
        _line=text;
        _inspect=id==null && text==_local!.Clue;
        _lineAt=Environment.TickCount64;
        _localVoice=id==null?null:new YelSpeech(Host,id,text);
        _localVoice?.Play();
        ResetTargets();
        int n=0;
        foreach(var option in options)
            Target(new(70,605+58*n++,660,49),option.Name,option.Run,menu:true);
        FocusTarget(0);
        Invalidate();
    }

    private (string,Action)[] LocalOptions()
    {
        var d=_local!;
        bool heard=Session.News.HeardLocalClue(d.Town);
        return [(heard?d.Solution:"Dinle ve incele",()=>{if(heard)ChooseLocal("both");else Listen();}),
            ("Araya gir",()=>Say(null,"Kimin tarafını tutacaksın?",
                (d.SupportA,()=>ChooseLocal("a")),(d.SupportB,()=>ChooseLocal("b")),(Session.Living.CanPressureDispute(d.Town)?"Tehdit et veya dinle":"İkisini de dinle",More))),

            ("Uzaklaş",()=>ChooseLocal("leave"))];

        void More()
        {
            if(!Session.Living.CanPressureDispute(d.Town)){Listen();return;}
            List<(string,Action)> options=[];
            string reason="";
            void Offer(string npc,bool supportA)
            {
                var contest=Session.Living.Contest(npc);
                if(!contest.CanRoll){reason=contest.BlockReason;return;}
                string name=Partnership.People[npc].Person.Name.Split(' ')[0];
                options.Add((name+" · "+contest.Label,()=>CompanionObjectionScreen.Ask(Host,Session,Conscience.Threat,()=>Force(supportA))));
            }
            Offer(d.B,true);
            Offer(d.A,false);
            options.Add(("İkisini de dinle",Listen));
            Say(null,(reason==""?"Kimi geri adım atmaya zorluyorsun?":reason)+" Tehdit itibar ve güven kaybettirir.",options.ToArray());
        }
        void Force(bool a)
        {
            var r=Session.Living.PressureDispute(d.Town,a,new RetroRpg.Core.Combat.DiceRoller());
            if(r==null)return;
            Host.Autosave();
            Say(null,$"Tehdit · Zar {r.Die.RawValue} · Gereken {r.Check.Minimum}+ · "+
                (r.Passed?"Geri adım attı. İtibar −3":"Boyun eğmedi. İtibar −5"),
                ("DEVAM",()=>{if(r.Passed)LocalResult();else Say(d.B,d.Reply,LocalOptions());}));
        }
        void Listen()=>Say(d.A,d.Ask,("DEVAM",()=>Say(d.B,d.Detail,("İNCELE",()=>
        {
            if(Session.News.ListenLocal(d.Town))Host.Autosave();
            Say(null,d.Clue,LocalOptions());
        }))));
    }

    private void ChooseLocal(string path)
    {
        if(Session.News.DecideLocal(_local!.Town,path))Host.Autosave();
        LocalResult();
    }

    private void LocalResult()
    {
        var d=_local!;
        (string,Action) back=("GERİ DÖN",CloseLocal);
        switch(Session.News.LocalOutcome(d.Town))
        {
            case "a":Say(d.B,d.AnswerA,back);break;
            case "b":Say(d.A,d.AnswerB,back);break;
            case "both":Say(d.A,d.BothA,("DEVAM",()=>Say(d.B,d.BothB,back)));break;
            default:Say(null,d.Leave,back);break;
        }
    }

    protected void DrawBond(Graphics g,string a,string b,int y)
    {
        string Name(string id)=>StreetTalk.People[id].Person.Name.Split(' ')[0];
        string Score(string from,string to)=>Session.Living.Bond(from,to,"trust").ToString("+0;-0;0");
        string label=$"Güven   {Name(a)} > {Name(b)}  {Score(a,b)}     ·     {Name(b)} > {Name(a)}  {Score(b,a)}";
        UiTheme.DrawTextCentered(g,label,UiTheme.Small,UiTheme.Text,new(32,y,736,32));
    }

    private void PaintLocal(Graphics g)
    {
        var d=_local!;
        int ms=(int)(Environment.TickCount64-_lineAt);
        string art=_inspect?RegionalLife.Root+"clue-"+d.Town+".png":
            d.Town=="greenford"?"assets/final-production-v6/rooms/01/han-bg.png":RegionalLife.Root+d.Town+"-room.png";
        UiTheme.DrawImage(g,Images.Get(art),d.Town=="greenford" && !_inspect?new(0,-320,800,800):new(0,-4,800,470));
        if(!_inspect)
        {
            UiTheme.Shade(g,new(0,0,800,464),70);
            Actor(d.A,false);
            Actor(d.B,true);
        }
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(200,10,400,52));
        UiTheme.DrawTextCentered(g,d.Title,UiTheme.Heading,UiTheme.Gold,new(206,15,388,40));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,463,800,337));
        string name=_speaker!=null?StreetTalk.People[_speaker].Person.Name:_inspect?"İpucu":"Karar";
        UiTheme.DrawTextCentered(g,name,UiTheme.Heading,UiTheme.Gold,new(30,475,740,35));
        UiTheme.DrawWrappedFit(g,_line,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(53,514,694,72));

        string result=Session.News.LocalOutcome(d.Town);
        if(result!="")
        {
            string first=StreetTalk.People[d.A].Person.Name.Split(' ')[0];
            string second=StreetTalk.People[d.B].Person.Name.Split(' ')[0];
            string note=result switch
            {
                "both"=>"İkisinin de güveni arttı  ·  Yerel itibar +2",
                "leave"=>"Karışmadın. İlişkiler değişmedi.",
                _=>$"{(result=="a"?first:second)} sana daha çok, {(result=="a"?second:first)} daha az güveniyor."
            };
            UiTheme.DrawTextCentered(g,(_recall?"Önceki kararın  ·  ":"")+note,
                UiTheme.Small,UiTheme.Gold,new(35,685,730,40));
            DrawBond(g,d.A,d.B,733);
        }

        void Actor(string id,bool left)
        {
            bool talk=_speaker==id;
            var img=Images.Get(RegionalLife.Root+ResidentProfile.Sprite(id)+".png")!;
            int x=left?598:202,h=Math.Min(344,310*img.Height/img.Width),w=img.Width*h/img.Height;
            using var shade=new SolidBrush(Color.FromArgb(130,24,12,16));
            g.FillEllipse(shade,x-78,434,156,20);
            var state=g.Save();
            g.TranslateTransform(x,445);
            float lean=(float)Math.Sin(Math.Clamp((ms-(talk?0:640))/650d,0,1)*Math.PI);
            g.RotateTransform((left?-1:1)*lean*(talk?2.8f:1.6f));
            YelFace.Draw(g,Images,id,left,new(-w/2,-h,w,h),talk?_localVoice!.Jaw(ms):0,ms+(left?820:0),false);
            g.Restore(state);
        }
    }
}
