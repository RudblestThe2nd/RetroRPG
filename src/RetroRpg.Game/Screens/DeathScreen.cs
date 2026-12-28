using RetroRpg.Core.Game;

namespace RetroRpg.Game.Screens;

internal sealed class DeathScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly string _cause;

    public DeathScreen(MainGameForm host, GameSession session, string cause) : base(host)
    {
        _session = session;
        _cause = cause;
        AddButton(new PixelButton(new Rectangle(43, 649, 212, 82), "KAYDI YÜKLE", Load) { Skin = PixelButton.MedievalLarge });
        AddButton(new PixelButton(new Rectangle(285, 649, 230, 82), "ANA MENÜ", () => Host.ShowMainMenu()) { Skin = PixelButton.MedievalLarge });
        AddButton(new PixelButton(new Rectangle(545, 649, 212, 82), "ÇIKIŞ", () => Host.Close()) { Skin = PixelButton.MedievalLarge });
    }

    private void Load()
    {
        try { Host.LoadSavedGame(); }
        catch (Exception ex) when (MainGameForm.IsLoadProblem(ex))
        { MessageBox.Show(ex.Message, "Kayıt yüklenemedi", MessageBoxButtons.OK, MessageBoxIcon.Information); }
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get("assets/final-production-v5/ui/screens/runtime-800/death-screen-wood-red-v2.png"), CanvasRectangle);
        UiTheme.DrawTextCentered(g, "YOLCULUK SONA ERDİ", UiTheme.Title, UiTheme.Text, new Rectangle(150, 41, 500, 58));
        UiTheme.DrawWrappedCentered(g, $"{_session.Player.Name}, {_cause} nedeniyle yenildi.", UiTheme.Body, UiTheme.Text,
            new Rectangle(102, 512, 596, 104));
    }
}
