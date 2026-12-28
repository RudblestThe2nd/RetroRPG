using System.Globalization;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Panodan alınan kâğıt. Önce iş okunur, sonra üstlenilir ya da kâğıt panoya geri asılır.
// Enter tek başına kabul etmez: önce yön tuşuyla bir düğme seçilir.
internal sealed class NoticeScreen : RoomScreen
{
    private static readonly CultureInfo Turkish = new("tr-TR");
    private static readonly Rectangle Sheet = new(64, 20, 672, 486);
    private static readonly Rectangle Panel = new(16, 518, 768, 272);
    private readonly GameSession _session;
    private readonly StoryEvent _story;
    private readonly StoryNotice _notice;
    private StoryOutcome? _taken;

    public NoticeScreen(MainGameForm host, GameSession session, StoryEvent story, StoryNotice notice) : base(host)
    {
        _session = session;
        _story = story;
        _notice = notice;
        var take = story.Choices[0];
        Target(new(42, 652, 350, 56), take.Label, () => Take(take), menu: true);
        Target(new(408, 652, 350, 56), "Panoya geri as", Back, menu: true);
        PageTurned();
    }

    private void Take(StoryChoice choice)
    {
        if (_taken != null) return;
        _taken = _story.Resolve(_session, choice, null);
        ResetTargets();
        Target(new(225, 652, 350, 56), "DEVAM", Back, menu: true);
        PageTurned();
        Invalidate();
    }

    protected override void Back()
    {
        if (_taken != null) { Host.FinishStory(_story); return; }
        CombatAudio.Play(CombatSound.PageBack);
        StoryDirector.Postpone(_session);
        Host.ReturnFromStory();
    }

    protected override void Draw(Graphics g)
    {
        string picture = _story.Scene.ImagePath!;
        if (_story.Scene.AnimatedSheet) FlourCartFilm.Draw(g, Images, _story.Scene, FlourCartFilm.LastTick);
        else UiTheme.DrawImageFit(g, Images.Get(picture), new(0, 0, 800, 540));
        UiTheme.Shade(g, new(0, 0, 800, 540), 105);

        InnArt.DrawSheet(g, Sheet, _story.Id);
        UiTheme.DrawInkCentered(g, _story.Title.ToUpper(Turkish), UiTheme.Heading, InnArt.PaperRed, new(Sheet.X + 34, Sheet.Y + 68, Sheet.Width - 68, 38));
        int bottom = Sheet.Bottom - (_notice.Margin == "" ? 54 : 104);
        DrawLetter(g, new(Sheet.X + 42, Sheet.Y + 124, Sheet.Width - 84, bottom - Sheet.Y - 128));
        UiTheme.DrawInkCentered(g, _notice.Signature, UiTheme.Body, InnArt.PaperInk, new(Sheet.X + 300, bottom, Sheet.Width - 342, 34));
        if (_notice.Margin != "")
            UiTheme.DrawInkCentered(g, _notice.Margin, UiTheme.Body, InnArt.PaperRed, new(Sheet.X + 42, Sheet.Bottom - 62, Sheet.Width - 84, 40));

        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, Panel);
        if (_taken != null)
        {
            UiTheme.DrawWrappedFit(g, _taken.Text, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(56, 532, 688, 70));
            UiTheme.DrawTextCentered(g, string.Join(" · ", _taken.Consequences.Select(x => x.Summary)), UiTheme.Body, UiTheme.Success, new(56, 606, 688, 34));
            ContinueMark.Draw(g, new(56, 722, 688, 28), "ENTER");
            return;
        }
        UiTheme.DrawWrappedFit(g, _notice.Voice, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(56, 532, 688, 70));
        UiTheme.DrawTextCentered(g, "İlk durak: " + _notice.FirstStop, UiTheme.Body, UiTheme.Gold, new(56, 606, 688, 34));
        UiTheme.DrawTextCentered(g, "Yön tuşlarıyla seç   ·   Enter   ·   Esc panoya döner", UiTheme.Small, UiTheme.Muted, new(56, 722, 688, 28));
    }

    // Paragraflar arasına, yer varsa yarım satır boşluk bırakır.
    private void DrawLetter(Graphics g, Rectangle area)
    {
        string[] parts = _notice.Letter.Split('\n');
        Font font = UiTheme.Body;
        int[] heights = Measure(font);
        if (heights.Sum() > area.Height) heights = Measure(font = UiTheme.Small);
        int gap = Math.Clamp((area.Height - heights.Sum()) / Math.Max(1, parts.Length - 1), 0, 14);
        for (int i = 0, y = area.Y; i < parts.Length; y += heights[i++] + gap)
            UiTheme.DrawLeft(g, parts[i], font, UiTheme.Small, InnArt.PaperInk, new(area.X, y, area.Width, Math.Min(heights[i], area.Bottom - y)), ink: true);

        int[] Measure(Font f) => parts.Select(x => UiTheme.TextHeight(g, x, f, area.Width)).ToArray();
    }

    internal bool TakenForQa => _taken != null;
    internal string TextForQa => string.Join("\n", _story.Title, _notice.Letter, _notice.Signature, _notice.Margin, _notice.Voice, _notice.FirstStop, _taken?.Summary);
}
