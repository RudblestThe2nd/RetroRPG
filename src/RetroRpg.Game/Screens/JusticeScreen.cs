using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Suç planı, tanık, yetkili, hücre ve ödül avcısı aynı düzeni kullanır. Kural ve metin Justice'ten gelir.
internal sealed class JusticeScreen : RoomScreen
{
    private const int RowsPerPage=7;
    private readonly GameSession _session;
    private readonly DiceRoller _dice=new();
    private readonly System.Windows.Forms.Timer _clock=new(){Interval=35};
    private readonly Dictionary<PixelButton,LawAct> _rows=[];
    private readonly Action _back;
    private string _town="",_title="",_text="",_scene="",_face="",_icon="";
    private bool _hunter, _cell;
    internal bool OnRoad; // Devriye kampta durdurdu, arkada kışla değil yol görünür.
    private int _page;
    private NewsRoll? _roll;
    private long _dieAt;
    private PixelButton? _dieNext;
    private Action? _afterDie,_exit;
    internal int? TestDieMs;
    internal IDiceRoller? TestDice;
    private int DieMs=>TestDieMs??(int)(Environment.TickCount64-_dieAt);
    private IDiceRoller Dice=>TestDice??_dice;
    private Justice Law=>_session.Justice;

    internal JusticeScreen(MainGameForm host,GameSession session,Action back) : base(host)
    {
        _session=session;
        _back=back;
        _clock.Tick+=(_,_)=>Invalidate();
    }

    private static string Service(LocationService service)=>LocationScreen.ServiceScene(service);
    private static string RoomScene(string town,string place)=>char.IsDigit(place[0])?RoomAtlas.Get(place).Image
        :place=="inn"?"assets/final-production-v6/rooms/01/han-bg.png":place=="local" && town!="greenford"?RegionalLife.Root+town+"-room.png"
        :town!="greenford"?RegionalLife.Root+town+"-square.png":Service(LocationService.Market);

    private void Page(string title,string text,IEnumerable<(LawAct Act,Action Run)> rows,string exit,Action? leave)
    {
        ResetTargets();
        _rows.Clear();
        _title=title;
        _text=text;
        _exit=leave;
        var all=rows.ToArray();
        int firstY=_cell || _hunter ? 765-57*all.Length : 292;
        int i=0;
        foreach(var (act,run) in all.Skip(_page*RowsPerPage).Take(RowsPerPage))
        {
            var button=Target(new(64,firstY+i++*57,672,52),"",run,act.Block==""?"":act.Block+".",menu:true);
            button.Enabled=act.Block=="";
            _rows.Add(button,act);
        }
        void Turn(int step) { _page+=step; Page(title,text,all,exit,leave); }
        if(_page>0)Target(new(64,704,165,55),"ÖNCEKİ",()=>Turn(-1),menu:true);
        if((_page+1)*RowsPerPage<all.Length)Target(new(571,704,165,55),"DİĞERLERİ",()=>Turn(1),menu:true);
        if(leave!=null)Target(new(250,704,300,55),exit,leave,menu:true);
        Invalidate();
    }

    // Sonuç önce kaydedilir, zar sonra döner. Yeniden yükleme aynı zarı tekrar attırmaz.
    private void Show(LawResult result,Action next,string label="DEVAM")
    {
        Host.Autosave();
        void Text()
        {
            _page=0;
            _roll=null;
            _clock.Stop();
            Page(_title,result.Text,[],label,next);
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
    internal void FinishDie() { if(DieMs>=DiceWait.ReadyMs)_afterDie?.Invoke(); }
    protected override bool PressOn()
    {
        if(_roll==null)return false;
        if(DieMs>=DiceWait.ReadyMs)FinishDie(); else _dieAt=DiceWait.Hurry(_dieAt);
        return true;
    }

    internal void OpenPlan(CrimePlan asked)
    {
        var plan=Law.Refresh(asked);
        _town=plan.Town;
        _face="";
        _icon=plan.Offer?.IconPath ?? "";
        _scene=plan.Kind=="theft"?Service(plan.Place=="blacksmith"?LocationService.Blacksmith:LocationService.Market):RoomScene(plan.Town,plan.Place);
        string title=plan.Kind switch { "purse"=>"Kese · "+StreetTalk.People[plan.Victim].Person.Name,"home"=>plan.Target,_=>plan.Goods };
        string act=plan.Kind switch { "purse"=>"Keseyi al","home"=>"Kapıyı zorla ve gir",_=>"Malı al" };
        string text=string.Join("\n",Law.Risks(plan))+(Law.Check(plan)==null?"\nZar gerekmiyor.":"");
        Page(title,text,[
            (new("go",act+" · suç",plan.Block,Law.Check(plan)),()=>CompanionObjectionScreen.Ask(Host,_session,Conscience.Crime(plan.Kind),()=>
            {
                var result=Law.Commit(plan,Dice);
                Conscience.Witnessed(_session,result.CaseId);
                Show(result,()=>After(result.CaseId),"UZAKLAŞ");
            })),
            Mask(()=>OpenPlan(plan))
        ],"VAZGEÇ",_back);
    }

    private (LawAct,Action) Mask(Action again)=>(new("mask",Law.Masked?"Yüzünü aç":"Yüzünü ört"),()=>
    {
        Law.Masked=!Law.Masked;
        Host.Autosave();
        again();
    });

    // Görüldüysen tanık hâlâ karşındadır. Konuşmak için ayrıca aramak gerekmez.
    private void After(int id)
    {
        if(id==0) { _back(); return; }
        var c=Law.Case(id);
        var near=c.Witnesses.Where(w=>w.Npc!="" && w.Spotted).ToArray();
        if(near.Length==0 || c.Stage==CrimeStage.Closed) { _back(); return; }
        _face="";
        _page=0;
        Page(Justice.Title(c),"Seni görenlerle şimdi konuşabilirsin. İfade vermeleri için biraz zaman var.",
            near.Select(w=>(new LawAct(w.Npc,StreetTalk.People[w.Npc].Person.Name+" ile konuş"),(Action)(()=>OpenWitness(id,w.Npc)))),"UZAKLAŞ",_back);
    }

    internal void OpenWitness(int id,string npc)
    {
        var c=Law.Case(id);
        _town=c.Town;
        _face=npc;
        _icon="";
        _scene=RoomScene(c.Town,c.Place is "market" or "blacksmith"?"square":c.Place);
        _page=0;
        Page(StreetTalk.People[npc].Person.Name,Law.WitnessLine(c,npc),Law.WitnessActs(id,npc).Select(a=>(a,(Action)(()=>
            CompanionObjectionScreen.Ask(Host,_session,a.Id=="threat"?Conscience.Threat:"",()=>Show(Law.ActWitness(id,npc,a.Id,Dice),()=>After(id)))))),"UZAKLAŞ",_back);
    }

    internal void OpenTown(string town)
    {
        _town=town;
        _face=_icon="";
        _scene=Service(LocationService.Barracks);
        _page=0;
        Law.Learn(town);
        var law=Justice.Law(town);
        List<(LawAct,Action)> rows=[];
        var wanted=Law.Wanted(town);
        if(wanted.Length>0)rows.Add((new("bill",$"Aranıyorsun · Hesap {Law.Bill(town)} altın"),()=>OpenLaw(town,false)));
        foreach(var c in Law.Cases.Where(c=>c.Town==town && c.Stage is not (CrimeStage.Closed or CrimeStage.Named)).Reverse())
            rows.Add((new("case","Açık olay · "+Justice.Title(c)),()=>OpenCase(c.Id)));
        var home=Law.PlanHome(town);
        rows.Add((new("home","Kilitli yer · "+home.Target,home.Block,home.Block==""?Law.Check(home):null),()=>OpenPlan(home)));
        rows.Add(Mask(()=>OpenTown(town)));
        string text=_session.Justice.LawNow(town).Custom+(Law.Seat(town)!=town?$"\nBuradaki karakol boşaldı. Yeni yetkili: {Justice.TownName(Law.Seat(town))}, {Law.SeatLabel(Law.Seat(town))}.":$"\nYetkili: {Law.SeatLabel(town)}.")
            +(law.Testimonies>1?$" Teşhis için {law.Testimonies} ifade gerekir.":"")+(wanted.Length==0?" Burada aranmıyorsun.":"");
        Page("Kanun · "+Justice.TownName(town),text,rows,"GERİ DÖN",_back);
    }

    private void OpenCase(int id)
    {
        var c=Law.Case(id);
        _page=0;
        Page(Justice.Title(c),(Law.Status(c)+" "+Law.WitnessNote(c)).TrimEnd(),Law.CaseActs(id).Select(a=>(a,(Action)(()=>
            Show(Law.ActCase(id,a.Id,Dice),()=>OpenTown(_town))))),"GERİ DÖN",()=>OpenTown(_town));
    }

    // stopped: oyuncu yerleşime girerken durduruldu. Çıkış yalnız seçeneklerdendir, teslim olmak her zaman açıktır.
    internal void OpenLaw(string town,bool stopped)
    {
        _town=town;
        _face=_icon="";
        _scene=OnRoad?CombatScreen.BackgroundFor(_session.Map.Get(_session.CurrentHex)!.Biome):Service(LocationService.Barracks);
        _page=0;
        Law.Learn(town);
        var cases=Law.Wanted(town);
        if(cases.Length==0) { if(stopped)_back(); else OpenTown(town); return; }
        string text=(stopped?$"{Law.SeatLabel(town)} yolunu kesti. ":"")+$"{string.Join(", ",cases.Take(3).Select(Justice.Title))}. "
            +$"Ceza {cases.Sum(c=>c.Fine)}, mal bedeli {cases.Sum(Justice.Owed)} altın. Sende {_session.Player.Gold} altın var.";
        Page(stopped?"Dur!":"Hesabın",text,Law.LawActs(town,stopped).Select(a=>(a,(Action)(()=>
            Show(Law.ActLaw(town,a.Id,stopped,Dice),()=>
            {
                if(Law.Jail!=null)OpenJail();
                else if(stopped && a.Id=="escape")Host.ShowMap();
                else if(stopped && !Law.Confronts(town))_back();
                else OpenLaw(town,stopped);
            })))),"GERİ DÖN",stopped?null:()=>OpenTown(town));
    }

    internal void OpenJail()
    {
        if(Law.Jail is not { } term) { Host.ShowMap(); return; }
        _town=term.Town;
        _face=_icon="";
        _cell=true;
        _hunter=false;
        _scene=$"assets/justice-v1/cells/{_town}.png";
        _page=0;
        int left=Math.Max(0,term.Until-_session.TotalHours);
        Page(Justice.Law(term.Town).Cell,$"Çıkışına {left} saat var. Süren dolunca adli dosyan kapanır. Oyundan çıkarsan süren aynı kalır.",
            Law.JailActs().Select(a=>(a,(Action)(()=>Show(Law.ActJail(a.Id,Dice),OpenJail)))),"",null);
    }

    internal void OpenHunter()
    {
        if(Law.Hunter is not int id) { Host.ShowMap(); return; }
        var c=Law.Case(id);
        _hunter=true;
        _face=_icon="";
        _scene=CombatScreen.BackgroundFor(_session.Map.Get(_session.CurrentHex)!.Biome);
        _page=0;
        bool refused=Law.HunterRefused;
        Page("Ödül Avcısı",$"Avcı bir kâğıt açtı. “{Justice.TownName(c.Town)} seni arıyor. {Justice.What(c)}.” Sende {_session.Player.Gold} altın var.",
            Law.HunterActs().Select(a=>refused && a.Check!=null?a with { Block="Sözün bitti" }:a).Select(a=>(a,(Action)(()=>
            {
                if(a.Id=="fight")
                {
                    if(Law.HunterBattle() is { } fight)Host.StartLocalBattle(fight, TestDice);
                    return;
                }
                Show(Law.ActHunter(a.Id,Dice),()=> { if(Law.Jail!=null)OpenJail(); else OpenHunter(); });
            }))),"",null);
    }

    internal void ChooseForQa(string id)
    {
        var row=_rows.First(x=>x.Value.Id==id);
        if(!row.Key.Enabled)throw new InvalidOperationException(id+": "+row.Value.Block);
        ClickButton(row.Key);
    }
    internal bool HasForQa(string id)=>_rows.Values.Any(x=>x.Id==id);
    internal void ContinueForQa() { if(_roll!=null) { TestDieMs=5000; FinishDie(); } }
    internal bool DieOpenForQa=>_roll!=null;
    internal void LeaveForQa()=>_exit?.Invoke();

    protected override void Back()
    {
        if(_roll!=null)FinishDie();
        else _exit?.Invoke();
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
        // Yolun zemini seçeneklerin üzerinde kalsın.
        UiTheme.DrawImage(g,SeasonArt.Place(Images,_scene,_session),_hunter ? new Rectangle(0,-190,800,800) : CanvasRectangle);
        if (_hunter)
        {
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,464,800,336));
            using var shade=new SolidBrush(Color.FromArgb(110,15,10,16));
            g.FillEllipse(shade,328,434,144,24);
            UiTheme.DrawPixelatedSprite(g,Images.Get(CharacterArt.HunterFrame("idle")),new(272,201,256,256));
        }
        if(_roll!=null) { DrawDie(g,_roll); return; }
        if (_hunter && _rows.Count==0)
        {
            UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(64,510,672,150));
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(32,18,736,92));
            UiTheme.DrawTextCentered(g,_title,UiTheme.Heading,UiTheme.Gold,new(50,34,700,60));
            return;
        }
        if (_cell || _hunter)
        {
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(32,18,736,176));
            UiTheme.DrawTextCentered(g,$"{_title}    ·    {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(50,34,700,40));
            UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(64,80,672,92));
            return;
        }
        UiTheme.Shade(g,CanvasRectangle,98);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(41,32,718,248));
        UiTheme.DrawTextCentered(g,$"{_title}    ·    {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(65,46,670,38));
        var area=new Rectangle(74,92,652,140);
        if(_face!="")
        {
            YelFace.Draw(g,Images,_face,false,new(62,92,134,134),0,0,true);
            area=new(206,92,526,140);
        }
        else if(_icon!="")
        {
            UiTheme.DrawImageFit(g,Images.Get(_icon),new(72,102,116,116));
            area=new(200,92,532,140);
        }
        UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,area);
        UiTheme.DrawTextCentered(g,$"{_session.Player.Gold} altın   ·   {(Law.Masked?"Yüzün örtülü":"Yüzün açık")}   ·   {_session.Day}. gün",UiTheme.Small,UiTheme.Gold,new(65,238,670,30));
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
