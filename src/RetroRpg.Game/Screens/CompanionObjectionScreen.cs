using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Seçim işlemeden önce açılan itiraz. Kim ne diyor, yaparsan ne kaybedersin, hepsi karar vermeden görünür.
internal sealed class CompanionObjectionScreen : RoomScreen
{
    private readonly GameSession _session;
    private readonly string _key;
    private readonly Action _act;
    private readonly CompanionObjection[] _objections;

    private CompanionObjectionScreen(MainGameForm host, GameSession session, string key, Action act, CompanionObjection[] objections) : base(host)
    {
        _session = session;
        _key = key;
        _act = act;
        _objections = objections;
        bool blocked = objections.Any(x => x.Blocks);
        Target(new(64, 690, 216, 60), "VAZGEÇ", Back, "Hiçbir şey olmaz, seçimine dönersin.", menu: true);
        if (blocked)
        {
            var who = objections.First(x => x.Blocks).Who;
            Target(new(292, 690, 444, 60), $"{who.Name.ToUpper(new System.Globalization.CultureInfo("tr-TR"))} KAMPA DÖNSÜN, SONRA YAP", SendAway, $"{who.Name} kampta bekler. Sen o yokken yaparsın.", menu: true);
        }
        else Target(new(520, 690, 216, 60), "YİNE DE YAP", Insist, "Yazan bedeli ödersin.", menu: true);
        PageTurned();
    }

    // İtiraz yoksa iş hemen yapılır. Bütün tehdit, suç ve hikâye seçimleri bu tek kapıdan geçer.
    internal static void Ask(MainGameForm host, GameSession session, string key, Action act)
    {
        var objections = Conscience.Against(session, key);
        if (objections.Length == 0) act();
        else host.Cover(new CompanionObjectionScreen(host, session, key, act, objections));
    }

    protected override void Back() => Host.Uncover();

    private void Insist()
    {
        Conscience.Insist(_session, _key);
        Host.Uncover();
        _act();
    }

    private void SendAway()
    {
        foreach (var objection in _objections.Where(x => x.Blocks)) _session.Companions.Bench(objection.Who);
        Conscience.Insist(_session, _key);
        Host.Uncover();
        _act();
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(CreationLayout.Balcony), CanvasRectangle);
        UiTheme.Shade(g, CanvasRectangle, 120);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(44, 40, 712, 66));
        UiTheme.DrawTextCentered(g, _objections.Any(x => x.Blocks) ? "ÖNÜNDE DURUYOR" : "BİR DAKİKA", UiTheme.Title, UiTheme.Gold, new(54, 44, 692, 58));
        int height = _objections.Length == 1 ? 300 : 266;
        for (int i = 0; i < _objections.Length; i++)
        {
            var o = _objections[i];
            var card = new Rectangle(44, 122 + i * (height + 12), 712, height);
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, card);
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(card.X + 18, card.Y + 24, 196, 196));
            UiTheme.DrawImageFit(g, Images.Get(CompanionArt.Portrait(o.Who.Data)), new(card.X + 30, card.Y + 36, 172, 172), trimEdges: true);
            int x = card.X + 232, wide = card.Width - 254;
            UiTheme.DrawText(g, o.Who.Name, UiTheme.Heading, UiTheme.Gold, x, card.Y + 26);
            UiTheme.DrawLeft(g, o.Line, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(x, card.Y + 58, wide, 84));
            UiTheme.DrawText(g, o.Blocks ? "Araya girdi" : $"Yaparsan güven −{o.Cost}  ·  şimdi {o.Who.Trust}", UiTheme.Body, UiTheme.Danger, x, card.Y + 148);
            UiTheme.DrawLeft(g, o.Warning, UiTheme.Small, UiTheme.Small, UiTheme.Gold, new(x, card.Y + 178, wide, 60));
        }
        UiTheme.DrawTextCentered(g, Hint(""), UiTheme.Small, UiTheme.Text, new(60, 752, 680, 28));
    }

    internal void AnswerForQa(string button) => ButtonsForQa.Single(x => x.Text.EndsWith(button, StringComparison.Ordinal)).OnClick();
    internal CompanionObjection[] ObjectionsForQa => _objections;
}
