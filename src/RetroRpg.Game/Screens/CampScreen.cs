using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Ana sayfa mevcut kamp çerçevesidir. Seçim gereken her basamak biyomun gece manzarası üstünde açılır.
// Saat, zar, bedel ve sonuç Camp'tedir. Ekran yalnız gösterir ve seçimi iletir.
internal sealed class CampScreen : RoomScreen
{
    private static readonly Rectangle Window=new(240,120,320,342);
    private readonly GameSession _session;
    private readonly DiceRoller _dice=new();
    private readonly System.Windows.Forms.Timer _clock=new() { Interval=50 };
    private readonly Dictionary<PixelButton,LawAct> _rows=[];
    private readonly List<Consumable> _chosen=[];
    private CampRecipe? _recipe;
    private bool _home;
    private string _title="",_text="",_message="",_guest="";
    private int _tick, _ground=640;
    private CampPose _pose;
    private int _wakeAt;
    private Action? _afterRest;
    private string? _restFire;
    private int? _restHour;
    private Action? _back;
    private NewsRoll? _roll;
    private long _dieAt;
    private PixelButton? _dieNext;
    private Action? _afterDie;
    internal int? TestDieMs;
    internal IDiceRoller? TestDice;
    private int DieMs=>TestDieMs??(int)(Environment.TickCount64-_dieAt);
    private IDiceRoller Dice=>TestDice??_dice;
    private Camp Camp=>_session.Camp;

    public CampScreen(MainGameForm host,GameSession session) : base(host)
    {
        _session=session;
        _clock.Tick+=(_,_)=> { _tick++; if(_afterRest!=null && _tick>=_wakeAt) Wake(); Invalidate(); };
        Open();
    }
    public override void OnShown() { base.OnShown(); _clock.Start(); ShowDream(); }
    // Uyku bitmiş, düş daha seçilmemişse kayıttan da aynı düşle dönülür.
    private void ShowDream() { if(Faith.Dreaming(_session) is { } dream)Host.Cover(new FaithDreamScreen(Host,_session,dream)); }
    private static readonly Rectangle StoneSpot=new(264,414,46,32);
    public override void OnResumed() { base.OnResumed(); if(_home)Home(_message); }

    // Kayıttan ya da savaştan dönüşte gece kaldığı basamaktan sürer.
    private void Open()
    {
        switch(Camp.Night?.Stage)
        {
            case CampStage.Event: ShowEvent(); break;
            case CampStage.Resolved: ShowResolved(Camp.Night.Note); break;
            default: Home(""); break;
        }
    }

    private void Home(string message)
    {
        ResetTargets();
        _rows.Clear();
        _home=true;
        _recipe=null;
        _guest="";
        _back=null;
        _message=message;
        PixelButton Side(int i,string text,Action run,string tip)=>Target(new(66,160+i*50,164,45),text,run,tip,menu:true,small:true);
        string sit=Camp.SitBlock;
        Side(0,"ATEŞ",ShowFire,Camp.OnWater?Camp.FireBlock:"Yak, büyüt, küçült ya da söndür.").Enabled=!Camp.OnWater;
        Side(1,"YEMEK",ShowRecipes,Camp.OnWater?Camp.FireBlock:Camp.Lit?"Malzemeyi kendin seçersin. Onaylamadan hiçbir şey harcanmaz.":"Yemek için önce ateş yak.").Enabled=!Camp.OnWater;
        Side(2,"ATEŞ BAŞI",ShowSit,sit==""?"Geçmişinden bir an.":sit+".").Enabled=sit=="";
        Side(3,"GECEYİ GEÇİR",ShowNight,"Nasıl uyuyacağını seç, gece neler olabileceğini gör.");
        var wounds=_session.Player.Injuries;
        Side(4,"YARALAR",ShowWounds,!wounds.Any?"Yaran yok.":wounds.Open!=null?"Derin yaran sarılmayı bekliyor.":"Yaraların uyudukça kapanır.").Enabled=wounds.Any;
        Side(5,"ENVANTER",()=>Host.ShowInventory(),"Çantana bak.");
        var pack=Camp.PackActs();
        for(int i=0;i<pack.Length;i++)
        {
            var act=pack[i];
            string text=pack.Length==1?"KAMPI TOPLA VE HARİTAYA DÖN":act.Id=="clean"?"İZLERİ SİL · 1 SAAT":"HEMEN TOPLA";
            Target(pack.Length==1?new(167,687,465,54):new(155+i*258,685,232,54),text,()=>PackUp(act.Id),act.Label+".",menu:true,small:pack.Length>1);
        }
        if(_session.Companions.Any)Target(new(290,742,220,42),"YOLDAŞLAR",()=>Host.ShowCompanions(),"Yanındakilerle konuş, yaralarına bak, nöbeti düşün.",menu:true,small:true);
        // Manzaradaki eşyalar aynı sayfaları açar.
        Rectangle On(Rectangle r)
        {
            float k=Window.Width/800f;
            return Rectangle.Intersect(Window,new((int)(Window.X+r.X*k),(int)(Window.Bottom-Window.Width*.86f+r.Y*k),(int)(r.Width*k),(int)(r.Height*k)));
        }
        if(!Camp.OnWater)
        {
            Target(On(CampArt.TentSpot),"Çadır",ShowNight,"Geceyi geçir.");
            Target(On(CampArt.FireSpot),"Ateş",ShowFire,"Ateşle ilgilen.");
        }
        if(Camp.Lit)Target(On(CampArt.PotSpot),"Tencere",ShowRecipes,"Yemek hazırla.");
        Target(On(Camp.OnWater?CampArt.BoatBag:CampArt.BagSpot),"Çanta",()=>Host.ShowInventory(),"Çantana bak.");
        if(!Camp.OnWater)Target(StoneSpot,"Adak taşı",()=>Host.Cover(new FaithStoneScreen(Host,_session)),"İnancına, sözüne ve bildiğin tapınaklara bak.");
        CompanionCamp.Targets(Host,_session,(area,name,run,tip)=>Target(On(area),name,run,tip));
        Invalidate();
    }

    private void PackUp(string act)
    {
        Camp.Pack(act);
        Host.Autosave();
        Host.ShowMap();
    }

    private void Page(string title,string text,IEnumerable<(LawAct Act,Action Run)> rows,string exit="",Action? back=null,CampPose pose=CampPose.Standing)
    {
        ResetTargets();
        _rows.Clear();
        _home=false;
        _pose=pose;
        _title=title;
        _text=text;
        _back=back;
        var all=rows.ToArray();
        int y=(back==null?765:706)-57*all.Length;
        _ground=Math.Min(640,y-10);
        foreach(var (act,run) in all)
        {
            var b=Target(new(64,y,672,52),"",run,act.Block==""?"":act.Block+".",menu:true);
            b.Enabled=act.Block=="";
            _rows.Add(b,act);
            y+=57;
        }
        if(back!=null)Target(new(250,711,300,52),exit,back,menu:true);
        Invalidate();
    }

    // Sonuç kaydedildikten sonra zar döner. Oyunu kapatmak zarı geri almaz.
    private void Show(CampResult result,Action next)
    {
        Host.Autosave();
        if(result.Roll==null) { next(); return; }
        ResetTargets();
        _rows.Clear();
        _roll=result.Roll;
        _dieAt=Environment.TickCount64;
        _afterDie=()=> { _roll=null; next(); };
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

    private void ShowFire()=>Page("Ateş",$"{Camp.FireNote} {(Camp.Lit?"":Camp.AirNote)}".TrimEnd(),Camp.FireActs().Select(a=>(a,(Action)(()=>
    {
        var result=Camp.Fire(a.Id,Dice);
        Show(result,()=>Home(result.Text));
    }))),"GERİ DÖN",()=>Home(""));

    private void ShowRecipes()
    {
        _recipe=null;
        _chosen.Clear();
        Page("Yemek","Tarifi seç. Malzemeyi sonra sen belirlersin, onaylamadan hiçbir şey harcanmaz.",Camp.Recipes.Select((r,i)=>
        {
            string parts=string.Join(" + ",r.Slots.Select(x=>string.Join(" / ",x.Where(n=>n!="Azık"))));
            string gain=$"+{r.Healing} CAN"+(r.Hours>0?$", {r.Hours} saat":", süre almaz")+(r.Effect==""?"":", "+Camp.EffectText(r.Effect));
            return (new LawAct("cook"+i,$"{r.Name} · {(i==0?"bir malzeme":parts)} → {gain}",Camp.RecipeBlock(r)),(Action)(()=> { _recipe=r; PickIngredient(); }));
        }),"GERİ DÖN",()=>Home(""));
    }

    private void PickIngredient()
    {
        var r=_recipe!;
        if(_chosen.Count==r.Slots.Length)
        {
            Page(r.Name,$"{r.Text}\nHarcanacak: {string.Join(", ",_chosen.Select(NameOf))}.{(r.Hours>0?$" Pişmesi {r.Hours} saat sürer.":"")}",
                [(new("confirm","Pişir"),()=>
                {
                    var used=_chosen.ToArray();
                    _chosen.Clear();
                    var result=Camp.Cook(r,used);
                    Show(result,()=>Home(result.Text));
                })],"VAZGEÇ",ShowRecipes);
            return;
        }
        Page(r.Name,$"{r.Text}\n{(r.Slots.Length>1?$"{_chosen.Count+1}. malzemeyi seç.":"Hangi malzemeyi kullanacaksın?")}",Camp.Options(r,_chosen).Select((x,i)=>(new LawAct("item"+i,
            $"{NameOf(x)} · {Camp.Count(x,_chosen)} adet"+(x.Name=="Şifalı Ot" && r!=Camp.Basic?" · yemek zehri de temizler":"")),(Action)(()=> { _chosen.Add(x); PickIngredient(); }))),"VAZGEÇ",ShowRecipes);
    }
    private static string NameOf(Consumable x)=>x.Name+(x.StolenCase>0?" (çalıntı)":"");

    private void ShowWounds()
    {
        var wounds=_session.Player.Injuries.All;
        if(wounds.Count==0) { Home("Yaran yok."); return; }
        Page("Yaralar",string.Join("\n",wounds.Select(w=>$"{w.Name}: {w.Effect}. {w.Remedy}.")),Camp.CareActs().Select(a=>(a,(Action)(()=>
        {
            var result=Camp.Care(a.Id);
            CombatAudio.Play(CombatSound.Heal);
            Show(result,()=>Home(result.Text));
        }))),"GERİ DÖN",()=>Home(""));
    }

    private void ShowSit()=>Page("Ateş başı",Camp.Memory,Camp.SitActs().Select(a=>(a,(Action)(()=>
    {
        var result=Camp.Sit(a.Id);
        Show(result,()=>Home(result.Text));
    }))),"GERİ DÖN",()=>Home(""),CampPose.Sitting);

    private void ShowNight()=>Page("Geceyi geçir",(Camp.Followed?"Önceki kampında iz bıraktın, seni takip edebilirler. ":"")+(Camp.Lit?"":"Ateş yok. ")+(Camp.Air.Severe || Camp.Air==Sky.Fog?Camp.Air.Name+". ":"")+Camp.OddsText("sleep")+" "+Faith.NightHint(_session)+(Camp.WoundText("sleep") is { Length:>0 } hurt?"\n"+hurt:""),
        Camp.Plans.Select(p=>(new LawAct(p.Id,$"{p.Label} · {Camp.RestText(p.Id)}"),(Action)(()=>{ _session.Companions.Watcher=null; ConfirmSleep(p); }))).Concat(CompanionCamp.Watches(_session,()=>ConfirmSleep(Camp.Plans[0]))),"GERİ DÖN",()=>Home(""));

    private void ConfirmSleep(CampPlan p)=>Page(p.Label,$"{CompanionCamp.WatchText(_session) ?? p.Text}\n{Camp.OddsText(p.Id)}\n{Camp.WoundText(p.Id)}".TrimEnd(),
        [(new("start","Uyu · "+Camp.RestText(p.Id)),()=>
        {
            Rest(()=>Camp.Sleep(p.Id));
        })],"VAZGEÇ",ShowNight,CampPose.Sleeping);

    // Önce sonucu kaydet. Geçişi atlamak veya oyunu kapatmak yeni bir gece başlatmaz.
    private void Rest(Func<CampResult> resolve)
    {
        _restHour=_session.Hour;
        _restFire=Camp.Night?.Fire ?? "";
        var result=resolve();
        Host.Autosave();
        _guest="";
        Page("Dinleniyorsun","",[],pose:CampPose.Sleeping);
        _wakeAt=_tick+32;
        _afterRest=()=>
        {
            if(Camp.Night?.Stage==CampStage.Event) { Open(); return; }
            Home(result.Text);
            ShowDream();
        };
    }

    private void Wake()
    {
        var next=_afterRest;
        _afterRest=null;
        _restFire=null;
        _restHour=null;
        next?.Invoke();
    }

    private void ShowEvent()
    {
        var n=Camp.Night!;
        _guest=n.Event switch
        {
            "visitor"=>$"characters/npc-sprites-v1/sprites/{Camp.Place.VisitorArt}-npc-v1.png",
            "patrol"=>"characters/npc-sprites-v1/sprites/profession/male/profession-town-guard-male-npc-v1.png",
            "hunter"=>CharacterArt.HunterFrame("idle"),
            "beast" or "outlaw"=>Host.Enemies.SpritePath(_session.Living.ResolveEnemy(Host.Enemies,Camp.Enemies[0])!,"idle"),
            _=>""
        };
        Page(Camp.Title,Camp.EventText,Camp.EventActs().Select(a=>(a,(Action)(()=>
        {
            if(a.Id=="face") { FaceLaw(); return; }
            if(a.Id=="fight")
            {
                if(Camp.Battle() is { } fight)Host.StartLocalBattle(fight,TestDice);
                return;
            }
            var result=Camp.Act(a.Id,Dice);
            Show(result,()=>
            {
                if(Camp.Night is not { } now) { Page("Kamp",result.Text,[(new("map","Haritaya dön"),Host.ShowMap)]); return; }
                if(now.Stage==CampStage.Resolved)ShowResolved(result.Text);
                else
                {
                    ShowEvent();
                    _text=result.Text;
                }
            });
        }))));
    }

    private void FaceLaw()
    {
        if(Camp.Night is { Event:"patrol" } n)Host.ShowPatrol(n.Town);
        else Host.ShowMap();
    }

    private void ShowResolved(string text)
    {
        if(Camp.Night?.Event!="visitor")_guest="";
        Page("Gece sürüyor",text,[
            (new("resume",$"Uykuya dön · {Camp.Night!.Left} saat kaldı"),()=>
            {
                Rest(Camp.Resume);
            }),
            (new("pack","Kampı topla · uyku yarım kalır"),()=>PackUp("go"))]);
    }

    internal void ChooseForQa(string id)
    {
        var row=_rows.First(x=>x.Value.Id==id);
        if(!row.Key.Enabled)throw new InvalidOperationException(id+": "+row.Value.Block);
        ClickButton(row.Key);
    }
    internal bool HasForQa(string id)=>_rows.Values.Any(x=>x.Id==id && x.Block=="");
    internal void OpenForQa(string page)
    {
        switch(page) { case "fire": ShowFire(); break; case "food": ShowRecipes(); break; case "sit": ShowSit(); break; case "night": ShowNight(); break; case "wounds": ShowWounds(); break; default: Home(""); break; }
    }
    internal void ContinueForQa() { if(_afterRest!=null)Wake(); else if(_roll!=null) { TestDieMs=5000; FinishDie(); } }
    internal void TickForQa(int tick) { _tick=tick; Invalidate(); }
    internal bool AtHomeForQa=>_home;

    protected override void Back()
    {
        if(_afterRest!=null)Wake();
        else if(_roll!=null)FinishDie();
        else if(_home)PackUp("go");
        else _back?.Invoke();
    }

    protected override void DrawButton(Graphics g,PixelButton button)
    {
        if(button.Skin==null) { DrawMarker(g,button); return; }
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
        if(_home) { DrawHome(g); return; }
        CampArt.Draw(g,Images,Host,_session,new(0,0,800,800),_tick,_guest,_ground,_pose,_restFire,_restHour);
        if(_afterRest!=null)return;
        if(_roll!=null) { DrawDie(g,_roll); return; }
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(32,18,736,184));
        UiTheme.DrawTextCentered(g,$"{_title}    ·    {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(50,34,700,40));
        UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(64,78,672,104));
    }

    private void DrawHome(Graphics g)
    {
        UiTheme.DrawImage(g,Images.Get("assets/final-production-v5/ui/screens/runtime-800/camp-wood-red-v1.png"),CanvasRectangle);
        CampArt.Draw(g,Images,Host,_session,Window,_tick,pose:Camp.Lit?CampPose.Sitting:CampPose.Standing);
        if(!Camp.OnWater)FaithArt.CampStone(g,StoneSpot,Faith.Current(_session),Faith.Offered(_session));
        UiTheme.DrawTextCentered(g,"KAMP",UiTheme.Title,UiTheme.Gold,new(260,30,280,48));
        var p=_session.Player;
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(56,112,184,356));
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(569,117,167,350));
        UiTheme.DrawTextCentered(g,$"{_session.Weather.DateText} · {_session.Hour:00}.00",UiTheme.Body,UiTheme.Gold,new(62,124,172,32));
        UiTheme.DrawImageFit(g,Images.Get(CharacterArt.PortraitPath(p.Race.Id,p.Gender,_session.PortraitIndex)),new(594,130,117,117),trimEdges:true);
        int food=p.Inventory.Items.OfType<Consumable>().Count(x=>x.IsCookingIngredient);
        string fire=Camp.Night?.Fire switch { "small"=>"Ateş gizli","big"=>"Ateş harlı",_=>"Ateş yok" };
        string[] details=[$"Can {p.Health}/{p.MaxHealth}",$"Sınıf gücü {p.PowerPoints}/{p.MaxPowerPoints}",$"Altın {p.Gold}",$"Eşya {p.Inventory.Items.Count}",p.Injuries.Any?$"Yara {p.Injuries.All.Count}":$"Malzeme {food}",fire];
        for(int i=0;i<details.Length;i++)
            UiTheme.DrawTextCentered(g,details[i],UiTheme.Body,i is 2 or 5?UiTheme.Gold:UiTheme.Text,new(575,254+34*i,155,33));
        UiTheme.DrawTextCentered(g,Camp.PlaceName,UiTheme.Heading,UiTheme.Gold,new(104,518,592,34));
        string scene=Camp.Lit?Camp.Place.Lit:Camp.OnWater?"Kayık yavaşça sallanıyor. Su her yanda.":Camp.Place.Unlit;
        string text=_message!=""?_message:string.Join(" ",new[]{scene,Camp.LocalNote,Camp.AirNote}.Where(x=>x!=""));
        UiTheme.DrawWrappedFit(g,Hint(text),UiTheme.Body,UiTheme.Small,UiTheme.Text,new(98,554,604,102));
    }

    private void DrawDie(Graphics g,NewsRoll roll)
    {
        int ms=DieMs;
        UiTheme.Shade(g,CanvasRectangle,130);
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
