using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Bir tanrının evi. Ortadaki nesne ibadeti başlatır, iki kişiyle konuşulur, sonra oyuncu isterse yaptığı bir şeyi anlatıp söz verir.
// Kurallar Faith’tedir. Bu ekran yalnız gösterir ve seçimi iletir.
internal sealed partial class FaithScreen : FaithPage
{
    // Resim, iki kişinin durduğu yer ve ortadaki nesnenin tıklama alanı. Resimler oyunda var olan odalardır.
    private sealed record Stage(string Picture, Rectangle Keeper, Rectangle Other, Rectangle Object, int Top = 0);
    private const string Rooms = "assets/final-production-v6/rooms/";
    private static readonly Dictionary<string, Stage> Stages = new()
    {
        ["aharon"] = new("assets/final-production-v5/scenes/settlements/08-temple-interior-v1.png", new(590, 338, 210, 210), new(4, 338, 210, 210), new(180, 104, 440, 268), 130),
        ["nymera"] = new(Rooms + "08/sapel-bg.png", new(556, 330, 220, 220), new(66, 330, 220, 220), new(336, 366, 128, 176)),
        ["tharok"] = new(Rooms + "08/karakol-bg.png", new(80, 286, 226, 226), new(500, 286, 226, 226), new(236, 470, 128, 112)),
        ["sylvaera"] = new(Rooms + "08/oyuk-bg.png", new(4, 310, 220, 220), new(166, 322, 210, 210), new(420, 356, 128, 128)),
        ["vaelith"] = new(Rooms + "08/arastirma-bg.png", new(-6, 344, 226, 226), new(590, 356, 210, 210), new(344, 332, 112, 96)),
        ["morveth"] = new(Rooms + "05/sarnic-bg.png", new(566, 214, 200, 200), new(0, 0, 0, 0), new(336, 196, 128, 128)),
        ["eryndra"] = new(Rooms + "06/liman-bg.png", new(-14, 330, 222, 222), new(0, 0, 0, 0), new(236, 350, 470, 180)),
        ["chronar"] = new(Rooms + "05/cem-bg.png", new(540, 330, 220, 220), new(196, 336, 214, 214), new(392, 300, 128, 128))
    };

    private readonly FaithGod _god;
    private readonly Stage _stage;
    private int _keeperLine, _otherLine, _page;
    private string? _leaving;
    // Çığdan sonra çan kulesinde Edrik yoktur, kum saatinin başında Osmund tek başına bekler.
    private readonly bool _alone;

    internal FaithScreen(MainGameForm host, GameSession session, string god) : base(host, session)
    {
        _god = Faith.Find(god);
        _stage = Stages[god];
        _alone = god == "chronar" && session.Story.Flags.GetValueOrDefault("post:ending") == "avalanche";
        ResetRite();
        _tilt = Lean;
        string[] welcome = Faith.Welcome(session, god);
        Faith.Visit(session, god);
        if (_alone) welcome = ["Köylüler çanı ayakta kalan çatının altına asmış, ipini takmamış. Osmund kum saatinin başında yalnız. Edrik’in yeri boş.", .. welcome.Where(x => !x.StartsWith("O|") && !x.StartsWith("Çan kulesinin korkuluğunda"))];
        Say(welcome, Hub);
    }

    protected override string Title => $"{_god.Name}  ·  {_god.Place}";
    protected override string NameOf(char voice) => voice == 'O' ? _god.Other.Name : _god.Keeper.Name;

    // ---- Ana sahne ----
    private void Hub()
    {
        ResetRite();
        _leaving = null;
        bool rite = Faith.CanRite(Session, _god.Id), owes = Faith.Owes(Session, _god.Id);
        var vow = Faith.Vow(Session);
        Stand(owes ? "Burada ödenmemiş bir sözün var. Kefaretini ödersen gölge kalkar, yeniden söz verebilirsin."
            : vow?.God == _god.Id ? $"Buraya verdiğin söz sürüyor. {Faith.TimeLeft(Session, vow.Until)}."
            : rite ? $"{_god.Object} seni bekliyor. İstersen yalnız oturur, dinlersin." : "Bugün burada oturdun. Yaptığın bir şeyi anlatabilir ya da dinleyebilirsin.", GoOut);
        Target(_stage.Object, _god.Object, () => { if (Faith.CanRite(Session, _god.Id)) StartRite(); else Say(["Bugün burada oturdun. Yarın yine beklenir."], Hub); }, rite ? $"{_god.Realm}. Günde bir kez." : "Bugün oturdun.");
        Target(_stage.Keeper, _god.Keeper.Name, () => Talk(false), "Konuş.");
        if (_stage.Other.Width > 0 && !_alone) Target(_stage.Other, _god.Other.Name, () => Talk(true), "Konuş.");
        if (owes) Low(30, 240, "KEFARETİNİ ÖDE", Debt, $"{Upper(_god.Labor)} · {_god.LaborHours} saat");
        else Low(30, 240, "BİR ŞEY ANLAT", Tell, vow?.God == _god.Id ? "Önce verdiğin söz tamamlansın." : "Yaptığın bir şeyi anlat. Karşılığında söz verip kutsama alabilirsin.").Enabled = Faith.CanSwear(Session, _god.Id);
        if (Faith.Current(Session) != "") Low(280, 240, "SÖZÜN", ShowVow, "Kutsamanı, sözünü ve kalan süreyi gör.");
        Low(530, 240, "ÇIK", GoOut);
    }

    private static string Upper(string text) => char.ToUpper(text[0], System.Globalization.CultureInfo.GetCultureInfo("tr-TR")) + text[1..];
    private void GoOut() => Host.Uncover();

    private void Talk(bool other)
    {
        string[] lines = Faith.Talks(Session, _god.Id, other);
        if (lines.Length == 0) return;
        ref int next = ref other ? ref _otherLine : ref _keeperLine;
        Say([lines[next++ % lines.Length]], Hub);
    }

    // ---- Anlatma ve söz ----
    private void Tell()
    {
        var fresh = Faith.Stories(Session, _god.Id);
        var heard = Faith.Echoed(Session, _god.Id);
        if (fresh.Length + heard.Length == 0) { Say(["K|" + _god.Looks], Hub); return; }
        const int size = 3;
        var all = fresh.Concat(heard).ToArray();
        int pages = (all.Length + size - 1) / size;
        _page %= pages;
        var rows = all.Skip(_page * size).Take(size).Select(x => (Row(x), (Action)(() => Hear(x)), "")).ToList();
        if (pages > 1) rows.Add(($"Başka bir şey · {_page + 1}/{pages}", () => { _page++; Tell(); }, ""));
        rows.Add(("Şimdi değil", Hub, ""));
        Choose(fresh.Length > 0 ? "Neyi anlatacaksın? Bir davranış yalnız bir kez, tek bir tapınakta söze dönüşür." : "Bunları başka bir tapınakta anlattın. Buranın da bir diyeceği olabilir.", Hub, [.. rows]);
    }

    private string Row(FaithDeed deed) => Faith.ToldTo(Session, deed.Id) is { Length: > 0 } told && told != "" ? $"{deed.Title} · {Faith.Find(told).Name} duydu" : deed.Title;

    // İki yorum da dinlenir. Vazgeçen oyuncunun davranışı harcanmaz, başka tapınakta anlatabilir.
    private void Hear(FaithDeed deed)
    {
        var reading = deed.For(_god.Id)!;
        string[] beats = [$"Anlattın: “{deed.Title}.”", "K|" + reading.Keeper, reading.Other == "" || _alone ? "" : "O|" + reading.Other];
        if (Faith.ToldTo(Session, deed.Id) != "") Say(beats, Hub);
        else if (Faith.Open(Session, deed, _god.Id)) Say(beats, () => Offer(deed));
        else Say(beats, () => Choose($"Bunun için söz yetmiyor, önce emek isteniyor: {_god.Labor}. Sonra istersen söz verirsin.", Hub,
            ($"{Upper(_god.Labor)} · {_god.LaborHours} saat", () => Work(deed), ""), ("Şimdi değil", Hub, "")));
    }

    private void Work(FaithDeed deed)
    {
        Faith.Atone(Session, _god.Id, deed.Id);
        Host.Autosave();
        Say([_god.LaborDone], () => Offer(deed));
    }

    private void Offer(FaithDeed deed)
    {
        var old = Faith.Vow(Session);
        string swap = old is not null && old.God != _god.Id ? $" {Faith.Find(old.God).Name} ile sözün ve “{Faith.Find(old.God).Favor}” kalkar." : "";
        string risk = _god.Shadow == "" ? "Bozarsan kutsama biter, kefaretini burada ödersin." : $"Bozarsan {_god.Shadow.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))}: {_god.ShadowText}, {Faith.ShadowHours} saat ya da kefarete kadar.";
        Choose($"“{_god.Vow}” {_god.How}\n{_god.Favor}, {_god.Hours} saat: {_god.Gift}.\n{risk}{swap}", Hub,
            ("Söz ver", () => Swear(deed), ""), ("Söz verme", () => Say([_god.Unbound], Hub), ""));
    }

    private void Swear(FaithDeed deed)
    {
        if (!Faith.Swear(Session, _god.Id, deed.Id)) { Hub(); return; }
        Host.Autosave();
        CombatAudio.Play(CombatSound.Heal);
        Say([_god.Sign, $"{_god.Favor}: {_god.Gift}. {_god.Hours} saat sürer. Karakter ekranında ve günlükte görürsün."], Hub);
    }

    private void Debt() => Choose($"{_god.Broken} Kefareti belli: {_god.Labor}. Bitince borç da gölge de kalkar.", Hub,
        ($"{Upper(_god.Labor)} · {_god.LaborHours} saat", () =>
        {
            Faith.Atone(Session, _god.Id);
            Host.Autosave();
            Say([_god.LaborDone], Hub);
        }, ""), ("Şimdi değil", Hub, ""));

    private void ShowVow()
    {
        string name = Faith.Find(Faith.Current(Session)).Name;
        string state = Faith.Vow(Session) is { } vow
            ? $"{name} · {Faith.Find(vow.God).Favor}: {Faith.Find(vow.God).Gift}. {Faith.TimeLeft(Session, vow.Until)}.\n“{Faith.Find(vow.God).Vow}” {Faith.VowState(Session, vow)}\nKaynağı: {Faith.Source(Session, vow)}"
            : $"{name} inancındasın. Şu an süren bir sözün yok.";
        Choose(state, Hub, (_leaving is null ? "Artık kimseye bağlı kalmak istemiyorum" : "Eminim, bırakıyorum · kutsama ve gölge kalkar, borç kalır", () =>
        {
            if (_leaving is null) { _leaving = name; ShowVow(); return; }
            Faith.Leave(Session);
            Host.Autosave();
            Say([_god.Unbound], Hub);
        }, ""), ("Geri", Hub, ""));
    }

    // Denetim: bir davranışın iki yorumunu ve söz sayfasını, oyunun durumunu değiştirmeden gösterir.
    internal void ReadForQa(FaithDeed deed)
    {
        var reading = deed.For(_god.Id)!;
        Say([$"Anlattın: “{deed.Title}.”", "K|" + reading.Keeper, reading.Other == "" ? "" : "O|" + reading.Other], () => Offer(deed));
    }
    internal void SayForQa(string text) => Say([text], Hub);

    // ---- Çizim ----
    protected override void DrawTitle(Graphics g)
    {
        base.DrawTitle(g);
        FaithArt.Symbol(g, _god.Id, 24, 11, 2);
        FaithArt.Symbol(g, _god.Id, 744, 11, 2);
    }

    protected override void DrawScene(Graphics g)
    {
        if (Images.Get(_stage.Picture) is { } image) g.DrawImage(image, Scene, new Rectangle(0, _stage.Top, 800, 540), GraphicsUnit.Pixel);
        else UiTheme.DrawMissingBox(g, Scene);
        DrawRite(g);
    }

    private void DrawPeople(Graphics g)
    {
        if (_stage.Other.Width > 0 && !_alone) FaithArt.Person(g, Images, _god.Other, _stage.Other, Speaker == _god.Other.Name);
        FaithArt.Person(g, Images, _god.Keeper, _stage.Keeper, Speaker == _god.Keeper.Name);
    }
}
