using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kampta uykunun sonunda görülen düş. Uyku çoktan bitmiştir, burada yalnız düşün ne bırakacağı seçilir.
internal sealed class FaithDreamScreen : FaithPage
{
    private readonly FaithDream _dream;

    internal FaithDreamScreen(MainGameForm host, GameSession session, FaithDream dream) : base(host, session)
    {
        _dream = dream;
        Say(dream.Pages, Ask);
    }

    protected override string Title => _dream.Title;

    // Esc de uyandırır. Uyanan oyuncunun gecesinden hiçbir şey eksilmez.
    private void Ask() => Choose(_dream.Pages[^1], () => Answer(Faith.Wake),
        [.. _dream.Choices.Select(x => (x.Label, (Action)(() => Answer(x.Id)), "")), ("Uyan", () => Answer(Faith.Wake), "")]);

    private void Answer(string choice)
    {
        string text = Faith.Answer(Session, choice);
        Host.Autosave();
        Say(text.Split('\n'), () => Host.Uncover());
    }

    // Her düş var olan bir odanın bozulmuş hâlidir: rengi kayar, kenarları dalgalanır, içinde ağır ağır tozlar yüzer.
    protected override void DrawScene(Graphics g)
    {
        Color tint = _dream.God switch
        {
            "aharon" => Color.FromArgb(214, 150, 60), "nymera" => Color.FromArgb(96, 110, 170), "tharok" => Color.FromArgb(120, 44, 34), "sylvaera" => Color.FromArgb(44, 104, 74),
            "vaelith" => Color.FromArgb(70, 74, 160), "morveth" => Color.FromArgb(58, 30, 92), "eryndra" => Color.FromArgb(30, 104, 140), "chronar" => Color.FromArgb(150, 140, 170),
            _ => _dream.Id switch { "ashes" => Color.FromArgb(120, 70, 50), "school" => Color.FromArgb(14, 92, 124), "rollcall" => Color.FromArgb(90, 60, 120), _ => Color.FromArgb(140, 110, 80) }
        };
        if (Images.Get("assets/final-production-v6/rooms/" + _dream.Picture + ".png") is not { } image) { UiTheme.DrawMissingBox(g, Scene); return; }
        const int strip = 12;
        for (int y = 0; y < Scene.Height; y += strip)
        {
            int sway = (int)(Math.Sin(y * .021 + Tick * .05) * 5) * 2;
            int source = y * image.Height / Scene.Height, height = strip * image.Height / Scene.Height;
            FaithArt.Tinted(g, image, new(sway - 12, Scene.Y + y, 824, strip), new(0, source, image.Width, height), tint, .5f);
        }
        if (_dream.God != "")
        {
            FaithArt.Glow(g, 400, 300, 190, Color.FromArgb(80, 255, 244, 214));
            FaithArt.Symbol(g, _dream.God, 336, 222 + (int)(Math.Sin(Tick * .06) * 5) * 2, 8, alpha: 150);
        }
        // Sekiz kapı: hepsi aralık, her birinden ayrı renkte bir ışık sızar.
        if (_dream.Id == "doors")
            for (int i = 0; i < 8; i++)
            {
                int x = 118 + i * 72, open = 10 + (int)(Math.Sin(Tick * .05 + i) * 4);
                int light = new[] { 0xffd27a, 0xe8ecff, 0xd86a4a, 0xb8e0a0, 0x9aa8ff, 0x8a6ad0, 0x6ac0e0, 0xf0e0c0 }[i];
                FaithArt.Box(g, 0x1a1118, x, 178, 52, 108); FaithArt.Box(g, 0x1a1118, x + 8, 168, 36, 12);
                FaithArt.Box(g, 0x6a452f, x + 5, 184, 42, 102); FaithArt.Box(g, light, x + 5, 184, open, 102, 230);
                FaithArt.Glow(g, x + 8, 240, 46, Color.FromArgb(120, Color.FromArgb(light)));
            }
        if (_dream.Id == "ship") FaithArt.HenAt(g, 556, 410 + (int)(Math.Sin(Tick * .09) * 3) * 2, 9);
        bool rising = _dream.Id is "school" or "roots";
        for (int i = 0; i < 46; i++)
        {
            int h = unchecked((i + 1) * 48271) & 0x7fffffff, size = 3 + h % 3 * 2;
            int drift = (h / 7 % 540 + Tick * (1 + h % 2)) % 540, x = (h / 3 % 800 + (int)(Math.Sin(Tick * .03 + i) * 14) + 800) % 800;
            FaithArt.Box(g, rising ? 0xd8f4ff : 0xfff0cf, x, Scene.Y + (rising ? 539 - drift : drift), size, size, 90 + h % 90);
        }
        // Kenarlar karanlığa karışır.
        for (int i = 0; i < 9; i++)
        {
            using var edge = new Pen(Color.FromArgb(150 - i * 15, 12, 8, 20), 10);
            g.DrawRectangle(edge, i * 10 + 5, Scene.Y + i * 10 + 5, 790 - i * 20, 530 - i * 20);
        }
    }
}

// Kamptaki küçük taş. İnancın durumu buradan da görülür, taşın yanına bir şey bırakan o gece düş görebilir.
internal sealed class FaithStoneScreen : FaithPage
{
    internal FaithStoneScreen(MainGameForm host, GameSession session) : base(host, session) => Open("");

    protected override string Title => "Adak taşı";

    private void Open(string said)
    {
        string god = Faith.Current(Session);
        string state = god == "" ? "Yolcuların bıraktığı yassı bir taş. Kimin taşı olduğu yazmıyor." :
            Faith.Vow(Session) is { } vow ? $"{Faith.Find(vow.God).Name} · {Faith.Find(vow.God).Favor}, {Faith.TimeLeft(Session, vow.Until)}. “{Faith.Find(vow.God).Vow}” {Faith.VowState(Session, vow)}"
            : Faith.Owes(Session, god) ? $"{Faith.Find(god).Name}: {Faith.Find(god).Broken} Kefareti: {Faith.Find(god).Labor}, {Faith.Find(god).Place}." : $"{Faith.Find(god).Name} inancındasın. Süren bir sözün yok.";
        bool offered = Faith.Offered(Session);
        Choose(said == "" ? state : said, () => Host.Uncover(),
            (god == "" ? "Taşı düzelt" : "Taşın yanına küçük bir şey bırak", () => { string text = Faith.Offer(Session); Host.Autosave(); Open(text); }, offered ? "bu gece için tamam" : ""),
            ("Bildiğin tapınakları düşün", Places, ""), ("Geri dön", () => Host.Uncover(), ""));
    }

    private void Places()
    {
        var known = Faith.All.Where(x => Faith.Knows(Session, x.Id)).ToArray();
        Say(known.Length == 0 ? ["Daha hiçbir tapınağın yerini bilmiyorsun. Yol kasabalarındaki tapınaklarda sekiz küçük niş olur, sorulur."]
            : known.Select(x => $"{x.Name}. {x.Realm}.\n{x.Place}.{(Faith.Kept(Session, x.Id) > 0 ? " Burada tuttuğun bir söz var." : "")}"), () => Open(""));
    }

    protected override void DrawScene(Graphics g)
    {
        CampArt.Draw(g, Images, Host, Session, new(0, 0, 800, 800), Tick, ground: 500, pose: Session.Camp.Lit ? CampPose.Sitting : CampPose.Standing);
        UiTheme.Shade(g, new(0, 0, 800, 800), 40);
        FaithArt.Glow(g, 160, 430, 130, Color.FromArgb(80, 255, 214, 140));
        FaithArt.CampStone(g, new(76, 380, 168, 122), Faith.Current(Session), Faith.Offered(Session));
    }
}

// Yol kasabalarındaki tapınak. Tek bir tanrının değildir: duvarda sekiz küçük niş vardır, her biri asıl tapınağın yerini söyler.
internal sealed class FaithNichesScreen : FaithPage
{
    internal FaithNichesScreen(MainGameForm host, GameSession session) : base(host, session) => Open();

    protected override string Title => "Yol tapınağı  ·  Sekiz niş";

    private static Rectangle Niche(int i) => new(92 + i % 4 * 160, 118 + i / 4 * 214, 136, 176);
    private void Open()
    {
        Stand("Yolcu kiminle konuşacağını bilmeyebilir. Bu yüzden sekizini birden yan yana koymuşlar. Dokunup bakabilirsin.", () => Host.Uncover());
        for (int i = 0; i < Faith.All.Length; i++)
        {
            var god = Faith.All[i];
            Target(Niche(i), god.Name, () =>
            {
                bool fresh = !Faith.Knows(Session, god.Id);
                Faith.Learn(Session, god.Id);
                Host.Autosave();
                if (fresh) CombatAudio.Play(CombatSound.PageForward);
                Say([$"{god.Name}. {god.Realm}.", god.Niche], Open);
            }, god.Realm + (Faith.Knows(Session, god.Id) ? ". " + god.Place : "."));
        }
        Low(250, 300, "GERİ", () => Host.Uncover());
    }

    protected override void DrawScene(Graphics g)
    {
        if (Images.Get("assets/final-production-v5/scenes/settlements/08-temple-interior-v1.png") is { } image) g.DrawImage(image, Scene, new Rectangle(0, 40, 800, 540), GraphicsUnit.Pixel);
        UiTheme.Shade(g, Scene, 120);
        for (int i = 0; i < Faith.All.Length; i++)
        {
            var r = Niche(i);
            bool known = Faith.Knows(Session, Faith.All[i].Id);
            FaithArt.Box(g, 0x14101a, r.X, r.Y + 16, r.Width, r.Height - 16);
            FaithArt.Box(g, 0x14101a, r.X + 16, r.Y, r.Width - 32, 20);
            FaithArt.Box(g, 0x37303c, r.X + 6, r.Y + 22, r.Width - 12, r.Height - 40);
            FaithArt.Box(g, 0x37303c, r.X + 22, r.Y + 6, r.Width - 44, 18);
            FaithArt.Box(g, 0x7c7480, r.X, r.Bottom - 18, r.Width, 18);
            FaithArt.Box(g, 0x9c94a0, r.X, r.Bottom - 18, r.Width, 4);
            if (known) FaithArt.Glow(g, r.X + r.Width / 2, r.Y + 92, 74, Color.FromArgb(110, 255, 206, 120));
            FaithArt.Symbol(g, Faith.All[i].Id, r.X + r.Width / 2 - 40, r.Y + 62, 5);
        }
    }
}
