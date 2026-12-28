using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed class InnScreen : RoomScreen
{
    private enum View { Hall, Board, Table, Counter, Hearth }
    private readonly GameSession _session;
    private readonly WorldLocation _location;
    private readonly Inn _inn;
    private readonly StoryEvent? _talk;
    private readonly StoryEvent[] _notices;
    private readonly Dictionary<PixelButton, StoryEvent> _papers = [];
    private readonly System.Windows.Forms.Timer _animation = new() { Interval = 40 };
    private View _view;
    private string _message = "";
    private List<InnGuest> _guests = [];
    private int _tick;
    private int _approach;
    private D20Roll? _roll;
    private int _rollTicks;
    private IDiceRoller _dice = new DiceRoller();
    internal bool DieOpenForQa => _roll != null;
    internal void UseDiceForQa(IDiceRoller dice) => _dice = dice;

    public InnScreen(MainGameForm host, GameSession session, WorldLocation location, bool board = false) : base(host)
    {
        _session = session;
        _location = location;
        _inn = new Inn(session, location.LocationId);
        _talk = _inn.Conversation;
        _notices = _inn.AvailableNotices().ToArray();
        Open(board ? View.Board : View.Hall);
        _animation.Tick += (_, _) => Advance();
        _animation.Start();
    }

    internal void Advance()
    {
        if (_view == View.Board && _approach == 0) return;
        if (_approach > 0) _approach--;
        _tick++;
        if (_rollTicks > 0) _rollTicks--;
        Invalidate();
    }

    // Duran zar basılana kadar açık kalır. Kapanınca ocağın sonucu yazar.
    protected override bool PressOn()
    {
        if (_roll == null) return false;
        if (_rollTicks > 0) _rollTicks = DiceWait.Hurry(_rollTicks);
        else
        {
            _roll = null;
            Open(View.Hearth);
        }
        return true;
    }

    private void Search()
    {
        _roll = _inn.SearchHearth(_dice);
        if (_roll == null) return;
        Host.Autosave();
        ResetTargets();
        _rollTicks = 24;
        CombatAudio.Play(CombatSound.Dice);
    }

    private void Open(View view, string? message = null)
    {
        ResetTargets();
        _papers.Clear();
        _view = view;
        var talk = _talk;
        _approach = 0;
        bool news = talk?.Id.StartsWith("ford-news-") == true;
        switch (view)
        {
            case View.Hall:
                _guests=InnGuest.Seat(_session,_inn.IsGreenford,talk!=null);
                _message = talk != null ? (news ? "Hancı köprüden haber getirdi. Masaya otur." :
                    "Kervanı görenler köşe masasında. Yanlarına oturabilirsin.") :
                    _inn.BakerHere ? "Fırıncı Marta köşe masasında bekliyor." :
                    "Bir yere tıkla ya da yön tuşlarıyla seçip Enter’a bas.";
                Target(new(308,228,209,152), "İlan panosu", () => { Open(View.Board); _approach = 6; },
                    _inn.IsGreenford ? "Asılı ilanları oku. Okuduğun işi hemen almak zorunda değilsin, kâğıt panoda kalır." : "Hanın duyurusunu oku.");
                Target(new(176,414,224,211), "Köşe masası", () => Open(View.Table),
                    talk != null || _inn.BakerHere ? _message : "Yan masadan konuşma sesleri geliyor.",
                    outline: [new(198,528),new(245,511),new(249,503),new(266,503),new(267,511),
                        new(273,511),new(273,499),new(295,499),new(295,511),new(304,511),
                        new(305,502),new(324,502),new(325,511),new(378,511),new(378,521),new(350,544),new(198,544)]);
                Target(new(543,472,251,64),"Tezgâh",()=>Open(View.Counter),"Oda kirala veya iş sor.",
                    outline:[new(543,473),new(794,508),new(794,536),new(543,498)]);
                Target(new(1,370,176,255), "Şömine", () => Open(View.Hearth),
                    _inn.HasFood ? "Ocağın sağında taşa kazınmış bir işaret var." : "Ateşin başında biraz ısın.",
                    outline: [new(1,369),new(148,369),new(184,398),new(184,420),new(158,420),new(167,588),
                        new(176,591),new(176,603),new(108,624),new(2,624)]);
                foreach(var guest in _guests)
                {
                    var data=guest.Person;
                    bool keeper=data?.Person.NpcId=="hanci" || guest==_guests[0];
                    string name=data?.Person.Name ?? (keeper ? "Hancı" : "Tanık");
                    var target=Target(guest.Bounds,name,()=>
                    {
                        if(data!=null) Host.ShowResidents("greenford",_location,data);
                        else Open(keeper ? View.Counter : View.Table);
                    },data?.Now(_session).Activity ?? (keeper ? "Oda kirala veya iş sor." : _message),outline:guest.Outline);
                    target.HitTest=guest.Contains;
                }
                string? town = _inn.IsGreenford ? "greenford" : SettlementAtlas.IsNamed(_location)
                    ? SettlementAtlas.Find(_session,_location)?.Key : null;
                if (town != null && ResidentData.All.Any(r=>r.Person.Settlement==town && r.Now(_session).Place=="inn"))
                    Option(0,"SOHBET",()=>Host.ShowResidents(town,_location));
                if (_inn.IsGreenford) Option(1,"ODA VE İŞ",()=>Open(View.Counter));
                break;

            case View.Board:
                foreach (var notice in _notices)
                {
                    var sheet = Target(InnArt.Area(notice.Id), notice.Title, () => Read(notice), notice.Pages[0]);
                    _papers.Add(sheet,notice);
                }
                _message = !_inn.IsGreenford ? "Hancı, iş arayanları Yeşilgeçit’teki ilan panosuna yönlendiriyor." :
                    _papers.Count == 0 ? "Panoda almadığın ilan kalmadı." :
                    "İlanı açıp okumak işi kabul etmek değildir. Kırmızı mühür, henüz okumadığın ilanları gösterir.";
                break;

            case View.Table:
                _message = talk != null ? (news ? "Hancı sana doğru eğiliyor. “Köprüden bir haber var.”" :
                    "Kervanı görenler konuşmayı kesip sana yer açıyor.") :
                    _inn.BakerHere ? "Marta, önündeki boş çanağı iki eliyle tutuyor." : "Bir tabure çekip masaya oturdun.";
                if (talk != null)
                    Option(0,news ? "KÖPRÜDEN HABER" : "TANIKLARI DİNLE", () => Host.ShowInnStory(_location, talk, false));
                else
                    Option(0,"ORTAMI DİNLE", () =>
                    {
                        bool first = !_inn.HeardRumor;
                        Open(View.Table, _inn.Listen());
                        if (first) Host.Autosave();
                    });
                if (_inn.BakerHere)
                    Option(1,"MARTA İLE KONUŞ", () => Host.ShowInnStory(_location, StoryCatalog.Find(FlourCartQuest.Offer)!, false));
                break;

            case View.Counter:
                _message = $"“Üst katta bir odam boş. Sekiz saat dinlenmek ister misin?”\nCan {_session.Player.Health}/{_session.Player.MaxHealth}";
                Option(0,_inn.RoomPrice==0 ? "DİNLEN · ÜCRETSİZ" : $"DİNLEN · {_inn.RoomPrice} ALTIN",Rest);
                if (_inn.HasFood && _inn.Searched && !_inn.Found)
                {
                    Option(1,"İŞARETİ SOR", () =>
                    {
                        if (_inn.AskAboutHearth()) Host.Autosave();
                        Open(View.Hall,"“O başak, yolcu payı demek. Ocağın sağındaki gevşek taşı çek.”");
                    });
                    break;
                }
                Option(1,"İŞ SOR", () => Open(View.Counter, !_inn.IsGreenford ? "“Yeşilgeçit’e uğra. Her yolcu önce o panoya bakar.”" :
                    _inn.BakerHere ? "“Fırıncıyı gördün mü? Köşedeki masada. Bir derdi var, sabahtan beri tek lokma yemedi.”" :
                    _inn.AvailableNotices().Any() ? "“Şu avizenin altındaki kâğıtlara bir bak. Beğendiğin işi al.”" :
                    "“Bugünlük herkes birini buldu. Şimdi biraz da kendi işlerine bak.”"));
                break;

            case View.Hearth:
                if (_inn.HasFood && !_inn.Searched)
                {
                    _message = $"Taşa ince çizgiler kazınmış. Külün altını incele.\nAlgı · Zarda en az {NewsCheck.RequiredRoll(Inn.Difficulty,_inn.Perception)} gelmeli.";
                    Option(0,"OCAĞI İNCELE",Search);
                    break;
                }
                if (_inn.HasFood && !_inn.Found)
                {
                    _message = "Külü silince bir başak deseni çıktı. Ne anlama geldiğini hancıya sorabilirsin.";
                    Option(0,"HANCIYA GİT",() => Open(View.Counter));
                    break;
                }
                _message = _inn.HasFood ? "Çıkına bir not iliştirilmiş. “Yolcu, açsan al. Bir gün sen de başka bir ocakta birine bırakırsın.”" :
                    _inn.IsGreenford ? "Çıkının yerinde yalnızca bir parça sicim kalmış. Ateşte bir odun çatırdıyor." :
                    "Islak çizmelerinden buhar tütüyor. Yağmurun sesi ateşin çıtırtısına karışıyor.";
                if (_inn.HasFood) Option(0,"AZIĞI AL", () =>
                {
                    if (!_inn.TakeFood()) return;
                    Host.Autosave();
                    Open(View.Hearth,"Çıkını çantana koydun. Envanterine 1 Yol Azığı eklendi.");
                });
                break;
        }
        if (message != null) _message = message;
        Option(2,view == View.Hall ? "YERLEŞİME DÖN" : "HANA DÖN",Back);
        Invalidate();
    }

    private void Option(int slot, string label, Action click) =>
        Target(new(30+slot*250,725,238,54),label,click,menu:true);

    private void Read(StoryEvent notice)
    {
        if (_inn.MarkRead(notice.Id)) Host.Autosave();
        Host.ShowInnStory(_location,notice,true);
    }

    internal void RestForQa() => Rest();
    private void Rest()
    {
        int before = _session.Player.Health;
        int price=_inn.RoomPrice;
        var hurt=_session.Player.Injuries.All.ToArray();
        if (!_inn.Rest()) { Open(View.Counter,$"“Oda {price} altın. Paran yetmiyorsa ateşin yanı boş.”"); return; }
        Host.Autosave();
        Open(View.Hall,$"Dinlendin. {_session.Player.Health-before} can yeniledin. {(price==0 ? "Oda parası almadılar." : $"Oda için {price} altın ödedin.")}"+string.Concat(hurt.Select(x=>_session.Player.Injuries.At(x.Part) is { } left?
            left.Open?$" {left.Name} sarılmayı bekliyor.":$" {left.Name}: {left.Left} saat kaldı.":$" {x.Name} kapandı.")));
    }

    protected override void Back()
    {
        if (PressOn()) return;
        CombatAudio.Play(CombatSound.PageBack);
        if (_view == View.Hall) Host.ShowLocation(_location);
        else Open(View.Hall);
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (button.Skin != null) { base.DrawButton(g,button); return; }
        if (_papers.TryGetValue(button,out var notice))
        {
            if (_approach == 0) InnArt.DrawPaper(g,button,notice.Id,_inn.WasRead(notice.Id));
            return;
        }
        DrawMarker(g,button);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get("assets/final-production-v6/rooms/01/han-bg.png"), CanvasRectangle);
        InnArt.DrawSmall(g,_notices,_inn);
        if (_view != View.Board || _approach > 0)
        {
            InnArt.DrawGuests(g,Images,_guests);
            InnArt.DrawFire(g,_tick,_inn.HasFood && _inn.Found);
        }
        if (_view == View.Board)
        {
            float t = _approach * _approach / 36f;
            UiTheme.Shade(g,CanvasRectangle,(int)(175*(1-t)));
            var state = g.Save();
            g.TranslateTransform(314*t,214*t);
            g.ScaleTransform(1-.75f*t,1-.75f*t);
            UiTheme.DrawImage(g,Images.Get("assets/final-production-v6/rooms/01/pano-bg.png"),new(0,78,800,540));
            if (_approach > 0)
                foreach (var (button,notice) in _papers)
                    InnArt.DrawPaper(g,button,notice.Id,_inn.WasRead(notice.Id));
            if (_papers.Count == 0)
                UiTheme.DrawInkCentered(g,_inn.IsGreenford ? "Yeni ilan yok." : "İş arayan yolcular Yeşilgeçit hanına başvursun.",
                    UiTheme.Heading,UiTheme.Ink,new(137,282,514,118));
            g.Restore(state);
        }
        else if (_view != View.Hall)
        {
            DrawLabel(g,_view switch
                {
                    View.Hearth => "Şömine", View.Counter => "Hancı", _ => "Köşe masası"
                },_view switch { View.Hearth => new(90,384), View.Counter => new(667,265), _ => new(288,397) },150);
        }
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(22,14,756,62));
        UiTheme.DrawTextCentered(g,_view == View.Board ? "İLAN PANOSU" : $"HAN · {_location.Name} · {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(39,23,538,44));
        UiTheme.DrawTextCentered(g,$"{_session.Player.Gold} ALTIN",UiTheme.Body,UiTheme.Text,new(590,23,165,44));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(22,626,756,92));
        UiTheme.DrawWrappedFit(g,Hint(_message),UiTheme.Body,UiTheme.Small,UiTheme.Text,new(44,635,712,74));
        if (_view == View.Board || (_view == View.Hall && !_inn.IsGreenford && !SettlementAtlas.IsNamed(_location)))
            UiTheme.DrawTextCentered(g,_view == View.Board && _inn.IsGreenford ?
                $"{_papers.Count} İLAN   ·   {_notices.Count(n => !_inn.WasRead(n.Id))} OKUNMADI" :
                "Yön tuşları · Enter ile seç · Esc ile dön",UiTheme.Small,UiTheme.Text,new(28,730,490,42));
    }

    protected override bool IsButtonInput(MouseEventArgs e) => _approach == 0 && base.IsButtonInput(e);

    protected override void DrawTop(Graphics g)
    {
        if (_roll == null) return;
        UiTheme.Shade(g,CanvasRectangle,155);
        UiTheme.DrawSkillCheck(g,Images,"Algı · Şömine",_roll,Inn.Difficulty,_rollTicks);
        if (_rollTicks == 0) DiceWait.Footer(g,Images,_roll);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _animation.Dispose();
        base.Dispose(disposing);
    }
}
