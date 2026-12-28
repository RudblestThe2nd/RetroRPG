using System.Globalization;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Final kararı: önce Vaelor'un kaderi, sonra dört finalden biri, en son endings-v1 karesiyle dinamik epilog.
// Kilitli final pasif görünür ve gerekçesini gösterir; seçim tek bir zara bağlı değildir.
internal sealed class EndingScreen : GameScreen
{
    private static readonly CultureInfo Turkish = new("tr-TR");
    private static readonly Rectangle TextBox = new(16, 470, 768, 322);

    private readonly GameSession _session;
    private readonly List<PixelButton> _fateButtons = [];
    private readonly List<PixelButton> _endingButtons = [];
    private readonly PixelButton _menuButton;
    private readonly PixelButton _mapButton;
    private VaelorState? _fate;
    private EndingStoryEvent? _chosen;
    private string _epilogue = "";
    // Epilogdan sonraki ikinci sayfa: yoldaşlar ve inanç. İkisi de yoksa açılmaz.
    private string _faith = "";
    private CompanionEpilogue.Line[] _friends = [];
    private string _pair = "";
    private bool _friendsPage;
    private readonly PixelButton _nextButton;

    public EndingScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        (VaelorState Fate, string Label, string Rule)[] fates =
        [
            (VaelorState.Killed, "ÖLDÜR", "Zar yok"),
            (VaelorState.Persuaded, "İKNA ET", EndingRules.CanPersuadeVaelor(session.Story) ? "Zar yok" : "Tanık veya uzlaşma gerekir"),
            (VaelorState.Imprisoned, "HAPSET", "Zar yok")
        ];
        for (int i = 0; i < fates.Length; i++)
        {
            VaelorState fate = fates[i].Fate;
            _fateButtons.Add(AddButton(new PixelButton(new Rectangle(42 + i * 243, 600, 230, 56), $"{fates[i].Label}\n{fates[i].Rule}", () => ChooseFate(fate))
            {
                Skin = PixelButton.MedievalLarge,
                Font = UiTheme.Small,
                Enabled = fate != VaelorState.Persuaded || EndingRules.CanPersuadeVaelor(session.Story)
            }));
        }
        for (int i = 0; i < StoryCatalog.Endings.Count; i++)
        {
            EndingStoryEvent ending = StoryCatalog.Endings[i];
            bool unlocked = ending.IsUnlocked(session.Story);
            _endingButtons.Add(AddButton(new PixelButton(new Rectangle(i % 2 == 0 ? 42 : 408, 590 + i / 2 * 64, 350, 56),
                $"{ending.Title}\n{(unlocked ? "Açık" : ending.RequirementText)}", () => ChooseEnding(ending))
            { Skin = PixelButton.MedievalLarge, Font = UiTheme.Small, Enabled = unlocked, Visible = false }));
        }
        _menuButton = AddButton(new PixelButton(new Rectangle(120, 724, 260, 52), "ANA MENÜ", () => Host.ShowMainMenu())
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _mapButton = AddButton(new PixelButton(new Rectangle(420, 724, 260, 52), "HARİTADA KAL", () => Host.ShowMap())
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _nextButton = AddButton(new PixelButton(new Rectangle(270, 724, 260, 52), "YOLDAŞLARIN SONU", ShowFriends)
        { Skin = PixelButton.MedievalLarge, Font = UiTheme.Small, Visible = false });
        PageTurned();
    }

    private void ShowFriends()
    {
        _friendsPage = true;
        _nextButton.Visible = false;
        _menuButton.Visible = _mapButton.Visible = true;
        PageTurned();
        Invalidate();
    }
    protected override bool PressOn()
    {
        if (!_nextButton.Visible) return false;
        ShowFriends();
        return true;
    }
    public override void HandleKey(Keys key) { if (IsPressKey(key)) PressOn(); }

    private void ChooseFate(VaelorState fate)
    {
        _fate = fate;
        foreach (PixelButton button in _fateButtons) button.Visible = false;
        foreach (PixelButton button in _endingButtons) button.Visible = true;
        PageTurned(); // Aynı yerde beliren son, çift tıklamayla seçilmesin.
        Invalidate();
    }

    private void ChooseEnding(EndingStoryEvent ending)
    {
        if (_fate is not VaelorState fate || !ending.IsUnlocked(_session.Story)) return;
        _epilogue = StoryDirector.ChooseEnding(_session, fate, ending).Text;
        _chosen = ending;
        Host.Autosave();
        foreach (PixelButton button in _endingButtons) button.Visible = false;
        _friends = CompanionEpilogue.For(_session, ending.EndingId);
        _pair = CompanionEpilogue.Pair(_session);
        _faith = Faith.Epilogue(_session);
        _nextButton.Text = _friends.Length > 0 ? "YOLDAŞLARIN SONU" : "SENİN SONUN";
        _nextButton.Visible = _friends.Length > 0 || _faith != "";
        _menuButton.Visible = _mapButton.Visible = !_nextButton.Visible;
        PageTurned();
        Invalidate();
    }

    private static string FateName(VaelorState fate) => fate switch
    {
        VaelorState.Killed => "öldürüldü",
        VaelorState.Persuaded => "ikna edildi",
        _ => "kendi kulesine hapsedildi"
    };

    protected override void Draw(Graphics g)
    {
        string background = _chosen is not null
            ? Host.Cinematics.FramesFor(_chosen.Scene)[0]
            : _fate is null
                ? "assets/final-production-v6/story/cinematics/main-story/pixel/07-fate-lens-v1/vaelor-kneeling.png"
                : "assets/final-production-v6/story/cinematics/main-story/pixel/07-fate-lens-v1/roads-choice.png";
        if (_friendsPage) { DrawFriends(g, background); return; }
        Rectangle box = _chosen is null ? TextBox : new Rectangle(16, 540, 768, 252);
        UiTheme.DrawStoryPicture(g,Images,background,box.Top);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, box);
        var titleBar = new Rectangle(140,box.Top-26,520,48);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, titleBar);
        string title = _chosen?.Title ?? (_fate is null ? "VAELOR DİZ ÇÖKTÜ" : "YOLLARIN KADERİ");
        UiTheme.DrawTextCentered(g, title.ToUpper(Turkish), UiTheme.Heading, UiTheme.Gold, titleBar);
        if (_chosen is not null)
            UiTheme.DrawWrappedFit(g, _epilogue, UiTheme.Body, UiTheme.Small, UiTheme.Text, new Rectangle(56, 572, 688, 142));
        else if (_fate is null)
            UiTheme.DrawWrappedFit(g, "Vaelor Mercek'in önünde diz çöktü; ikinci biçimi dağılıyor. Önce onun kaderine karar ver. " +
                $"Kurtarılan tanık: {(_session.Story.PrisonerRescued ? "var" : "yok")} · Uzlaşmacı taş kararı: {EndingRules.CompromiseCount(_session.Story)}/3",
                UiTheme.Body, UiTheme.Small, UiTheme.Text, new Rectangle(56, 502, 688, 86));
        else
            UiTheme.DrawWrappedFit(g, $"Vaelor {FateName(_fate.Value)}. Şimdi Kader Merceği'nin ve yolların kaderini seç.\n" +
                $"Yüksek güvenli bölge: {EndingRules.HighTrustRegions(_session.Story)} · Uzlaşmacı taş kararı: {EndingRules.CompromiseCount(_session.Story)}/3",
                UiTheme.Body, UiTheme.Small, UiTheme.Text, new Rectangle(56, 500, 688, 80));
    }

    private void DrawFriends(Graphics g, string background)
    {
        int people = 176 * _friends.Length + (_pair == "" ? 0 : 40), height = people + (_faith == "" ? 0 : 92) + 118;
        var box = new Rectangle(16, 792 - height, 768, height);
        UiTheme.DrawStoryPicture(g, Images, background, box.Top);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, box);
        var titleBar = new Rectangle(140, box.Top - 24, 520, 48);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, titleBar);
        UiTheme.DrawTextCentered(g, _friends.Length > 0 ? "YOL ARKADAŞLARI" : "VERİLEN SÖZ", UiTheme.Heading, UiTheme.Gold, titleBar);
        for (int i = 0; i < _friends.Length; i++)
        {
            int y = box.Top + 32 + i * 176;
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(44, y, 148, 148));
            var face = new Rectangle(54, y + 10, 128, 128);
            UiTheme.DrawImageFit(g, Images.Get(CompanionArt.Portrait(_friends[i].Who)), face, trimEdges: true);
            // Artık yanında olmayan kişinin portresi soluk durur.
            if (!_session.Companions.Find(_friends[i].Who.Id).Around) UiTheme.Shade(g, face, 140);
            UiTheme.DrawText(g, _friends[i].Who.FullName, UiTheme.Heading, UiTheme.Gold, 210, y + 2);
            UiTheme.DrawLeft(g, _friends[i].Text, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(210, y + 32, 544, 118));
        }
        if (_pair != "") UiTheme.DrawTextCentered(g, _pair, UiTheme.Small, UiTheme.Gold, new(44, box.Top + 32 + _friends.Length * 176, 712, 28));
        // İnancın ya da inançsızlığın son paragrafı. Kimin ne düşündüğünü söyler, finali değiştirmez.
        if (_faith != "") UiTheme.DrawWrappedFit(g, _faith, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(52, box.Top + 34 + people, 696, 82));
    }

    // Yalnız --screenshots QA akışı kullanır.
    internal void ChooseFateForQa(VaelorState fate) => ChooseFate(fate);
    internal void ChooseEndingForQa(string endingId) => ChooseEnding(StoryCatalog.Endings.Single(x => x.EndingId == endingId));
}
