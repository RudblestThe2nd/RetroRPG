using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Yerleşimdeki temsilciler, yoldaki işler ve grup defteri. Kural, bedel ve metin Factions'tadır.
internal sealed class GuildScreen : RoomScreen
{
    private const int RowsPerPage=7;
    private readonly GameSession _session;
    private readonly DiceRoller _dice=new();
    private readonly System.Windows.Forms.Timer _clock=new(){Interval=35};
    private readonly Dictionary<PixelButton,LawAct> _rows=[];
    private readonly Action _leave;
    private string _town="",_group="",_title="",_text="",_foot="",_scene="",_face="",_art="";
    private (string Town,int Reputation,Standing Standing)[] _letters=[];
    private string[] _facts=[];
    private int _page;
    private Action? _back;
    private NewsRoll? _roll;
    private long _dieAt;
    private PixelButton? _dieNext;
    private Action? _afterDie;
    internal int? TestDieMs;
    internal IDiceRoller? TestDice;
    private int DieMs=>TestDieMs??(int)(Environment.TickCount64-_dieAt);
    private IDiceRoller Dice=>TestDice??_dice;
    private Factions Groups=>_session.Factions;

    internal GuildScreen(MainGameForm host,GameSession session,Action leave) : base(host)
    {
        _session=session;
        _leave=leave;
        _clock.Tick+=(_,_)=>Invalidate();
    }

    private static string TownScene(string town)=>town=="greenford"?LocationScreen.ServiceScene(LocationService.Market):RegionalLife.Root+town+"-square.png";
    private static string SeatScene(string id)=>id switch
    {
        "academy"=>LocationScreen.ServiceScene(LocationService.WarRoom),"mercs"=>LocationScreen.ServiceScene(LocationService.Barracks),
        "imperials"=>RegionalLife.Root+"reeds-room.png","drakmor"=>RegionalLife.Root+"slate-room.png","hunters"=>RegionalLife.Root+"frost-room.png",_=>TownScene(Factions.Info(id).Seat)
    };

    private void Page(string title,string text,IEnumerable<(LawAct Act,Action Run)> rows,string exit,Action? back)
    {
        ResetTargets();
        _rows.Clear();
        _letters=[];
        _facts=[];
        _title=title;
        _text=text;
        _back=back;
        var all=rows.ToArray();
        int i=0;
        foreach(var (act,run) in all.Skip(_page*RowsPerPage).Take(RowsPerPage))
        {
            var button=Target(new(64,292+i++*57,672,52),"",run,act.Block==""?"":act.Block+".",menu:true);
            button.Enabled=act.Block=="";
            _rows.Add(button,act);
        }
        void Turn(int step) { _page+=step; Page(title,text,all,exit,back); }
        if(_page>0)Target(new(64,704,165,55),"ÖNCEKİ",()=>Turn(-1),menu:true);
        if((_page+1)*RowsPerPage<all.Length)Target(new(571,704,165,55),"DİĞERLERİ",()=>Turn(1),menu:true);
        if(back!=null)Target(new(250,704,300,55),exit,back,menu:true);
        Invalidate();
    }

    // Sonuç kaydedildikten sonra zar döner. Oyunu kapatmak zarı geri almaz.
    private void Show(GuildResult result,Action next)
    {
        Host.Autosave();
        void Text()
        {
            _page=0;
            _roll=null;
            _clock.Stop();
            Page(_title,result.Text,[],"DEVAM",next);
        }
        if(result.Roll==null) { Text(); return; }
        ResetTargets();
        _rows.Clear();
        _roll=result.Roll;
        _afterDie=Text;
        _dieAt=Environment.TickCount64;
        _clock.Start();
        CombatAudio.Play(CombatSound.Dice);
        _dieNext=Target(new(240,613,320,58),"DEVAM",FinishDie,menu:true);
        _dieNext.Enabled=false;
        Invalidate();
    }
    private void FinishDie() { if(DieMs>=DiceWait.ReadyMs)_afterDie?.Invoke(); }
    protected override bool PressOn()
    {
        if(_roll==null)return false;
        if(DieMs>=DiceWait.ReadyMs)FinishDie(); else _dieAt=DiceWait.Hurry(_dieAt);
        return true;
    }

    // Yerleşimin grup sayfası: buradaki temsilciler, bu yerdeki iş basamakları ve defter.
    internal void OpenTown(string town)
    {
        _town=town;
        _group=_face=_art="";
        _foot=$"{_session.Day}. gün";
        _scene=TownScene(town);
        _page=0;
        List<(LawAct,Action)> rows=[];
        foreach(var place in Groups.StepsIn(town))
            rows.Add((new("step","İş · "+place.Title),()=>OpenPlace(place,()=>OpenTown(town))));
        var seats=Groups.Seats(town);
        foreach(string id in seats)
            rows.Add((new("seat:"+id,$"{Groups.SeatName(id)} · {(Groups.State(id).Status==""?Groups.Hours(id):Groups.RankName(id))}",Groups.Open(id)?"":"Şimdi kapalı, "+Groups.Hours(id)),()=>OpenGroup(id)));
        rows.Add((new("book","Grup defteri · bildiğin gruplar"),OpenBook));
        string hint=string.Join("\n",seats.Where(id=>Factions.Info(id).Secret && Groups.State(id).Status=="").Select(id=>Factions.Info(id).Hint));
        Page("Gruplar · "+Justice.TownName(town),hint!=""?hint:seats.Length==0?"Burada temsilcisi olan bir grup yok.":"Kiminle konuşmak istersin?",rows,"GERİ DÖN",_leave);
    }

    private void OpenBook()
    {
        _group=_face=_art="";
        _page=0;
        Page("Grup defteri","Burada her gruptaki rütben ve güvenin yazar. Şehir itibarın bunlardan ayrıdır.",Groups.Known.Select(id=>(new LawAct("about:"+id,
            $"{Factions.Info(id).Name} · {Groups.RankName(id)} · güven {Groups.Standing(id):+0;-0;0} · {Justice.TownName(Factions.Info(id).Seat)}"),(Action)(()=>OpenAbout(id,OpenBook)))),"GERİ DÖN",()=>OpenTown(_town));
    }

    private void Meet(string id)
    {
        var g=Factions.Info(id);
        _group=id;
        _scene=SeatScene(id);
        _face=g.NpcId;
        _art=g.Art;
        string own=g.NpcId==""?"":$"   ·   Kişisel saygı {_session.Living.PersonStanding(g.NpcId).Respect}";
        _foot=$"{Groups.RankName(id)}   ·   Güven {Groups.Standing(id):+0;-0;0}   ·   {Justice.TownName(g.Seat)} itibarı {_session.Living.Reputation(g.Seat):+0;-0;0}{own}";
    }

    internal void OpenGroup(string id)
    {
        Groups.Learn(id);
        Meet(id);
        _page=0;
        var rows=Groups.Acts(id).Select(a=>(a,(Action)(()=>Choose(id,a)))).Append((new LawAct("about","Hakkında · amaç, yemin, rütbeler"),()=>OpenAbout(id,()=>OpenGroup(id))));
        if(Groups.Logs(id).Length>0)rows=rows.Append((new LawAct("logs","Kayıtlar · güvenin neden değişti"),()=>OpenLogs(id)));
        Page(Groups.State(id).Status==""?Groups.SeatName(id):Factions.Info(id).Name,Groups.Line(id),rows,"GERİ DÖN",()=>OpenTown(Factions.Info(id).Seat));
    }

    private void Choose(string id,LawAct act)
    {
        // Geri dönüşü olmayan kararlar bir kez daha sorulur.
        if(act.Id is "oath" or "leave" || act.Id.StartsWith("verdict:"))
        {
            _page=0;
            string clash=Factions.Info(id).Clash is { Length:>0 } other?$" Bu yemin {Factions.Info(other).Name} yeminiyle birlikte tutulamaz.":"";
            Page(Factions.Info(id).Name,act.Id switch { "oath"=>$"“{Factions.Info(id).Oath}”{clash}","leave"=>"Rütbeni ve grubun hizmetlerini kaybedersin. Üç gün sonra dönebilirsin ama en yüksek rütben geri verilmez.",_=>act.Label+". Bu karar bir kez verilir." },
                [(act with { Id="yes",Label=act.Id=="oath"?"Yemin ediyorum":"Onayla" },()=>Do(id,act.Id))],"VAZGEÇ",()=>OpenGroup(id));
            return;
        }
        if(act.Id=="svc:contract")
        {
            if(Groups.ContractBattle() is { } fight)Host.StartLocalBattle(fight,TestDice);
            return;
        }
        Do(id,act.Id);
    }

    private void Do(string id,string act)
    {
        var result=Groups.Act(id,act,Dice);
        Meet(id);
        Show(result,()=> { if(act=="svc:letters")OpenLetters(id); else if(Groups.Open(id))OpenGroup(id); else OpenTown(_town); });
    }

    private void OpenAbout(string id,Action back)
    {
        var g=Factions.Info(id);
        _page=0;
        string Rank(int i)=>$"{(Groups.Rank(id)==i+1?"Şu an · ":"")}{g.Ranks[i].Name} · {g.Ranks[i].Perk}";
        Page(g.Name,g.History,[],"GERİ DÖN",back);
        _facts=["Amaç · "+g.Aim,"Değerler · "+g.Values,"Rakip · "+g.RivalText,"Şart · "+g.Require,Rank(0),Rank(1),Rank(2)];
    }

    private void OpenLogs(string id)
    {
        _page=0;
        Page(Factions.Info(id).Name,$"Grup güveni {Groups.Standing(id):+0;-0;0}. Yaptıkların buraya haber ulaşınca yazılır.",[],"GERİ DÖN",()=>OpenGroup(id));
        _facts=Groups.Logs(id).Take(7).Select(x=>$"{x.Hour/24+1}. gün · {x.Amount:+0;−0;0} · {x.Reason}").ToArray();
    }

    private void OpenLetters(string id)
    {
        _page=0;
        Page("Mektup ağı","Her yerdeki itibarını, senden ne kadar korkulduğunu ve sana ne kadar saygı duyulduğunu gösterir.",[],"GERİ DÖN",()=>OpenGroup(id));
        _letters=Groups.Letters;
    }

    // Yoldaki basamak haritadan, uzak yerleşimdeki basamak o yerin grup sayfasından açılır.
    internal void OpenPlace(GuildPlace place,Action back)
    {
        _group=place.Id;
        _town=place.Town;
        _face=place.Title switch { "Merrin’in mektubu"=>"birch-yerli","Zarek’in mektubu"=>"yolcu",_=>"" };
        _art=place.Title switch
        {
            "Devrik araba"=>Host.Enemies.SpritePath(_session.Living.ResolveEnemy(Host.Enemies,"plains-raider")!,"idle"),
            "Kartal yuvası"=>Host.Enemies.SpritePath(_session.Living.ResolveEnemy(Host.Enemies,"giant-eagle")!,"idle"),
            "Sınır taşı"=>CharacterArt.FramePath(Host,"half-orc",Gender.Male,CharacterAnimation.Idle,Direction.East),_=>""
        };
        _scene=place.Town!=""?TownScene(place.Town):CombatScreen.BackgroundFor(_session.Map.Get(_session.CurrentHex)!.Biome);
        _foot=Factions.Info(place.Id).Name+" için";
        _page=0;
        Page(place.Title,Groups.SiteLine(place),Groups.SiteActs(place).Select(a=>(a,(Action)(()=>
        {
            if(a.Id=="fight")
            {
                if(Groups.SiteBattle(place) is { } fight)Host.StartLocalBattle(fight,TestDice);
                return;
            }
            Show(Groups.ActSite(place,a.Id,Dice),()=>
            {
                if(Groups.Places(place.Id).Any(x=>x.Title==place.Title) && Groups.SiteActs(place).Any(x=>x.Block=="") && place.Town=="")OpenPlace(place,back);
                else back();
            });
        }))),"UZAKLAŞ",back);
    }

    internal void ChooseForQa(string id)
    {
        while(true)
        {
            if(_rows.FirstOrDefault(x=>x.Value.Id==id) is { Key:not null } row)
            {
                if(!row.Key.Enabled)throw new InvalidOperationException(id+": "+row.Value.Block);
                ClickButton(row.Key);
                return;
            }
            if(ButtonAt(new(650,730)) is not { Text:"DİĞERLERİ" } next)throw new InvalidOperationException("Satır yok: "+id);
            ClickButton(next);
        }
    }
    internal bool HasForQa(string id)=>_rows.Values.Any(x=>x.Id==id && x.Block=="");
    internal void ContinueForQa() { if(_roll!=null) { TestDieMs=5000; FinishDie(); } }
    internal void LeaveForQa()=>_back?.Invoke();

    protected override void Back()
    {
        if(_roll!=null)FinishDie();
        else _back?.Invoke();
    }

    protected override void DrawButton(Graphics g,PixelButton button)
    {
        base.DrawButton(g,button);
        if(!_rows.TryGetValue(button,out var act))return;
        var box=Rectangle.Inflate(button.Bounds,-21,-4);
        Color color=act.Block!=""?UiTheme.Muted:button.IsHovered || button.Selected?UiTheme.Gold:UiTheme.Text;
        string label=act.Label+(act.Block==""?"":" · "+act.Block);
        if(act.Check is { } check && act.Block=="")
        {
            var badge=new Rectangle(box.X,box.Y,158,box.Height);
            UiTheme.DrawTextCentered(g,check.Label,UiTheme.Body,UiTheme.Gold,badge);
            using var divider=new Pen(Color.FromArgb(140,UiTheme.Gold),2);
            g.DrawLine(divider,badge.Right,box.Top+6,badge.Right,box.Bottom-6);
            box=new(badge.Right+12,box.Y,box.Right-badge.Right-12,box.Height);
        }
        UiTheme.DrawWrappedFit(g,label,UiTheme.Body,UiTheme.Small,color,box);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g,SeasonArt.Place(Images,_scene,_session),CanvasRectangle);
        if(_roll!=null) { DrawDie(g,_roll); return; }
        UiTheme.Shade(g,CanvasRectangle,98);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(41,32,718,248));
        UiTheme.DrawTextCentered(g,$"{_title}    ·    {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(65,46,670,38));
        var area=new Rectangle(74,88,652,150);
        if(_face!="") { YelFace.Draw(g,Images,_face,false,new(62,92,134,134),0,0,true); area=new(206,88,526,150); }
        else if(_art!="") { UiTheme.DrawImageFit(g,Images.Get(_art),new(58,88,146,146)); area=new(210,88,522,150); }
        UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,area);
        UiTheme.DrawTextCentered(g,_foot,UiTheme.Small,UiTheme.Gold,new(65,241,670,28));
        if(_letters.Length>0)DrawLetters(g);
        if(_facts.Length==0)return;
        // Okunacak satırlar düğme gibi görünmez.
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(41,288,718,24+_facts.Length*56));
        for(int i=0;i<_facts.Length;i++)
            UiTheme.DrawWrappedFit(g,_facts[i],UiTheme.Body,UiTheme.Small,i is >=4 and <=6 && _facts.Length==7 && _facts[0].StartsWith("Amaç")?UiTheme.Gold:UiTheme.Text,new(66,300+i*56,668,50));
    }

    private void DrawLetters(Graphics g)
    {
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(41,288,718,408));
        for(int side=0;side<2;side++)
            UiTheme.DrawTextCentered(g,"İtibar  ·  Korku  ·  Saygı",UiTheme.Small,UiTheme.Gold,new(222+side*342,300,178,26));
        for(int i=0;i<_letters.Length;i++)
        {
            var (town,reputation,standing)=_letters[i];
            int x=62+i/9*342,y=330+i%9*38;
            UiTheme.DrawTextCentered(g,Justice.TownName(town),UiTheme.Small,UiTheme.Text,new(x,y,168,32));
            UiTheme.DrawTextCentered(g,$"{reputation:+0;-0;0}  ·  {standing.Fear}  ·  {standing.Respect}",UiTheme.Small,reputation<0?UiTheme.Danger:UiTheme.Gold,new(x+160,y,178,32));
        }
    }

    private void DrawDie(Graphics g,NewsRoll roll)
    {
        int ms=DieMs;
        UiTheme.Shade(g,CanvasRectangle,175);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(68,86,664,625));
        UiTheme.DrawTextCentered(g,roll.Check.Skill.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))+"  ·  "+_title,UiTheme.Heading,UiTheme.Gold,new(92,126,616,45));
        UiTheme.DrawTextCentered(g,$"Zarda en az {roll.Check.Minimum} gelmeli",UiTheme.Body,UiTheme.Text,new(95,182,610,44));
        RollingD20.Draw(g,new(271,237,258,258),roll.Die.RawValue,Math.Max(0,32-ms/55),32);
        _dieNext!.Enabled=ms>=DiceWait.ReadyMs;
        if(ms<DiceWait.ReadyMs)return;
        UiTheme.DrawTextCentered(g,DiceWait.Result(roll.Die,roll.Check.Dc,roll.Passed),
            UiTheme.Body,roll.Passed?Color.LightGreen:Color.Salmon,new(78,499,644,50));
        UiTheme.DrawTextCentered(g,DiceWait.Natural(roll.Die),UiTheme.Small,UiTheme.Text,new(100,553,600,39));
        ContinueMark.Draw(g,new(240,676,320,24));
    }

    protected override void Dispose(bool disposing)
    {
        if(disposing)_clock.Dispose();
        base.Dispose(disposing);
    }
}
