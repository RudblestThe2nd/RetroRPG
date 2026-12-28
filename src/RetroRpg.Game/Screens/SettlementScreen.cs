using RetroRpg.Core.Characters;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Bina sınırı, yaklaşma, araç çubuğu ve tedavi bütün yerleşimlerde aynı kuralla çalışır.
internal abstract partial class SettlementScreen : RoomScreen
{
    protected readonly GameSession Session;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
    internal override bool SavesOnLeave => true;
    protected abstract string? TownKey { get; }
    // Uyarı ve tedavi sonucu süreyle kapanmaz. Oyuncu başka bir yere geçince ya da tuşa basınca kapanır.
    private string _message = "";
    private bool _notice;
    private PixelButton? _noticeFrom, _clicked;
    private Action? _enter;
    private long _start;
    private Point _focus;
    private int _hint = -1;
    private int _targets;
    private LocationService? _clinic;
    internal bool Approaching => _enter != null;
    private SettlementState? _overview;
    protected virtual bool InMenu => _clinic != null || _overview != null;
    protected bool Night => Session.Hour is < 6 or >= 18;
    protected virtual bool HasCourtyard => false;
    protected virtual bool HasHourButton => false;
    protected virtual string TimeHint=>$"{Session.Weather.DateText}   ·   {Session.Hour:00}.00   ·   H ipucu   ·   T +12 saat" + (TownKey == null || HasCourtyard ? "" : "   ·   N halk   ·   D durum");
    protected abstract string Place { get; }
    protected abstract void PrepareVillage();
    protected abstract void PaintTown(Graphics g, long tick);
    protected virtual void PaintMenu(Graphics g) { }

    protected SettlementScreen(MainGameForm host, GameSession session) : base(host)
    {
        Session=session;
        _timer.Tick += (_,_)=>Advance();
        _timer.Start();
    }

    protected void ShowVillage()
    {
        _overview=null;
        _clinic=null;
        _notice=false;
        _targets=0;
        _hint=-1;
        ResetTargets();
        if(TownKey is string area) Session.Living.Tick(area);
        PrepareVillage();
        Menu(12,143,"HARİTA",Back);
        if (TownKey is string town) Menu(459,137,"HALK",()=>Host.ShowResidents(town));
        else Menu(459,137,"12 SAAT",ToggleLight);
        Menu(603,185,"TÜM DURAKLAR",()=>Host.ShowRooms());
        if (TownKey != null)
            Target(new(14,707,Math.Clamp(Place.Length*13+26,162,293),28),"Yerleşim durumu",OpenOverview,"D · Yerleşim durumu");
        Invalidate();
    }

    protected void Menu(int x, int w, string text, Action run) => Target(new(x,741,w,48),text,run,menu:true);

    protected void Building(SettlementDoor door,Action open,string? name=null,string? hint=null,bool locked=false)
    {
        var button = Target(door.Bounds,name ?? door.Name,() =>
        {
            if (locked) { open(); return; }
            _focus = door.Inside();
            _start = Environment.TickCount64;
            _enter = open;
            _notice = false;
        },hint ?? door.Tip,outline:door.Outline);
        button.HitTest = door.Contains;
        _targets++;
    }

    private void ToggleLight()
    {
        Session.AdvanceHours(12);
        Host.Autosave();
        if(HasHourButton) ShowVillage(); else Invalidate();
    }

    protected void Message(string text)
    {
        _message = text;
        _notice = true;
        _noticeFrom = _clicked;
        Invalidate();
    }

    internal void ClinicForQa() => Clinic(LocationService.Healer);
    protected void Clinic(LocationService service)
    {
        _clinic=service;
        _notice=false;
        ResetTargets();
        var wounds=Session.Player.Injuries.All;
        Target(new(40,701,wounds.Count==0?303:170,62),"GERİ DÖN",ShowVillage,menu:true);
        if(wounds.Count==0)Target(new(362,701,395,62),$"TEDAVİ OL · {Healer.Price} ALTIN",Heal,menu:true);
        else
        {
            Target(new(218,701,wounds.Count==1?250:172,62),$"+{Healer.Healing} CAN · {Healer.Price} ALTIN",Heal,menu:true,small:true);
            for(int i=0;i<wounds.Count;i++)
            {
                var wound=wounds[i];
                int w=wounds.Count==1?280:178;
                Target(new((wounds.Count==1?478:398)+i*184,701,w,62),$"{wound.Region.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))} · {Healer.Cost(wound)} ALTIN",()=>TreatWound(wound.Part),$"{wound.Name} hemen iyileşir.",menu:true,small:true);
            }
        }
        if(service==LocationService.Temple)
        {
            var shrine=FaithDoor.InTemple(TownKey);
            Target(shrine.Spot,shrine.Name,()=>Host.Cover(shrine.Open(Host,Session)),shrine.Tip);
        }
        Invalidate();
    }

    private void Heal()
    {
        if(Healer.Heal(Session,out string text)) Treated();
        Message(text);
    }

    private void TreatWound(BodyPart part)
    {
        if(Healer.Treat(Session,part,out string text))
        {
            Treated();
            Clinic(_clinic!.Value);
        }
        Message(text);
    }

    private void Treated()
    {
        Host.Autosave();
        CombatAudio.Play(CombatSound.Heal);
    }

    private const int Duration = 490;
    private void Advance()
    {
        if (!Visible) return;
        if (_clinic != null) return;
        if (Approaching && Environment.TickCount64-_start >= Duration) { FinishApproach(); return; }
        Invalidate();
    }

    internal void FinishApproach()
    {
        var enter = _enter;
        _enter = null;
        enter?.Invoke();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (Approaching) return;
        base.OnMouseMove(e);
        if (_notice && _clinic == null && ButtonAt(e.Location) is { } other && other != _noticeFrom) _notice = false;
    }

    protected override void ClickButton(PixelButton button)
    {
        if (Approaching) return;
        _clicked = button;
        base.ClickButton(button);
    }

    protected void HintDoor()
    {
        if (_targets>0) FocusTarget(_hint=(_hint+1)%_targets);
    }

    protected override void Back()
    {
        if (InMenu) ShowVillage(); else Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        if(InDispute)
        {
            if(key==Keys.Escape)CloseLocal(); else base.HandleKey(key);
            return;
        }
        if (Approaching)
        {
            if (key == Keys.Escape) _enter = null;
            return;
        }
        if (_clinic == null) _notice = false;
        if (_overview != null && key == Keys.D) { ShowVillage(); return; }
        if (InMenu) { base.HandleKey(key); return; }
        if (key == Keys.D && TownKey != null) { OpenOverview(); return; }
        if (key == Keys.M) Back();
        else if (key == Keys.H) HintDoor();
        else if (key == Keys.T) ToggleLight();
        else if (key == Keys.N && TownKey is string town) Host.ShowResidents(town);
        else base.HandleKey(key);
    }

    // Sokak konuşması yalnız kendi sahnesi açıkken ilerler. Boş yere, konuşma kutusuna ya da Enter'a basmak bir satır geçirir.
    protected abstract bool TalkVisible { get; }
    protected virtual int TalkTop => 22;
    private bool TalkWaits => TalkVisible && _voices?.Waiting(Elapsed(null)) == true;
    protected override bool PicksFirst => true;
    protected override bool Covers(Point logical) => TalkWaits && (StreetVoices.BubbleArea with { Y = TalkTop }).Contains(logical);
    protected override bool PressOn()
    {
        if (!TalkWaits) return false;
        _voices!.Next(Elapsed(null));
        Invalidate();
        return true;
    }
    internal StreetVoices? TalkForQa => TalkVisible ? _voices : null;
    internal bool TalkWaitsForQa => TalkWaits;
    internal void EndTalkForQa() => _voices?.FinishForQa(Elapsed(null));
    // Şu an görünen satır ve ağız. Süre ilerlese de satır değişmemeli.
    internal (string Text, int Jaw) TalkLineForQa => TalkForQa?.At(Elapsed(null)) is { Voice: { } voice, Jaw: var jaw } ? (voice.Text, jaw) : ("", 0);
    internal bool FreeForQa(Point window) => ButtonAt(window) is null;
    internal Rectangle BubbleForQa => StreetVoices.BubbleArea with { Y = TalkTop };

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (_actors.ContainsValue(button)) return;
        if (button.Skin != null) base.DrawButton(g,button);
        else if (!Approaching) DrawMarker(g,button);
    }

    protected override void Draw(Graphics g)
    {
        if(InDispute){PaintLocal(g);return;}
        if (_clinic is LocationService service)
        {
            UiTheme.DrawImage(g,Images.Get(LocationScreen.ServiceScene(service)),CanvasRectangle);
            if(service==LocationService.Temple)FaithDoor.DrawTemple(g,TownKey);
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(12,584,776,205));
            var player=Session.Player;
            UiTheme.DrawTextCentered(g,$"{(service==LocationService.Temple ? "Tapınak" : "Şifacı")}   ·   Can {player.Health}/{player.MaxHealth}   ·   {player.Gold} altın",UiTheme.Heading,UiTheme.Gold,new(35,603,730,38));
            string offer=player.Injuries.All is { Count:>0 } wounds ? string.Join("   ·   ",wounds.Select(w=>w.Open?w.Name+", sarılmadan iyileşmez":$"{w.Name}, {w.Left} saat kaldı"))
                : $"{Healer.Price} altın karşılığında en fazla {Healer.Healing} can yenilenir.";
            UiTheme.DrawWrappedFit(g,_notice ? _message+"\n"+offer : offer,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(35,645,730,46));
            return;
        }
        var state = g.Save();
        g.SetClip(new Rectangle(0,0,800,700),System.Drawing.Drawing2D.CombineMode.Intersect);
        float zoom = 0;
        if (Approaching)
        {
            float t = Math.Clamp((Environment.TickCount64-_start)/(float)Duration,0,1);
            zoom = t*t*(3-2*t);
            float scale = 1 + .68f*zoom;
            g.TranslateTransform(Math.Clamp((400-_focus.X*1.68f)*zoom,800*(1-scale),0),
                Math.Clamp((350-_focus.Y*1.68f)*zoom,700*(1-scale),0));
            g.ScaleTransform(scale,scale);
        }
        PaintTown(g,Environment.TickCount64/50);
        g.Restore(state);
        if (_overview != null) { DrawOverview(g,_overview); return; }
        if (InMenu) { PaintMenu(g); return; }
        if (zoom>.68f) UiTheme.Shade(g,new(0,0,800,700),(int)(210*(zoom-.68f)/.32f));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,699,800,101));
        string line = _notice ? _message : Hint(TimeHint);
        if(HasHourButton && (HasCourtyard || _openLocal!=null) && line!=TimeHint)
        {
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(72,648,656,46));
            UiTheme.DrawTextCentered(g,line,UiTheme.Small,UiTheme.Text,new(86,655,628,31));
            line=TimeHint;
        }
        int width = Math.Clamp(Place.Length*13+26,162,_openLocal!=null?264:293);
        UiTheme.DrawTextCentered(g,Place,Place.Length>18 ? UiTheme.Small : UiTheme.Body,UiTheme.Gold,new(14,707,width,28));
        if(_openLocal!=null)
        {
            UiTheme.DrawTextCentered(g,width>202?$"{Session.Hour:00}.00":$"{Session.Weather.DateText} · {Session.Hour:00}.00",UiTheme.Small,UiTheme.Text,new(width+16,706,335-width,29));
            return;
        }
        int room=(HasCourtyard && HasHourButton ? 525 : HasCourtyard || HasHourButton ? 635 : 765)-width;
        // Dar yerde saat ve vardiya kalır, tarih haritada ve kampta okunur.
        if(line==TimeHint && g.MeasureString(line,UiTheme.Small).Width>room)line=line[(line.IndexOf(" · ")+3)..];
        UiTheme.DrawTextCentered(g,line,UiTheme.Small,UiTheme.Text,new(width+19,706,room,29));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _timer.Dispose(); _actor.Dispose(); _localVoice?.Dispose(); _voices?.Dispose(); }
        base.Dispose(disposing);
    }
}
