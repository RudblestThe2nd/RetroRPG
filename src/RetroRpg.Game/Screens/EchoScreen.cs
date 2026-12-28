using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

// Geçmişin bir sahnesi. Bulunulan oda kararır, aynı yerde eski gün oynar.
// Hiçbir yazı kendiliğinden gelmez ve geçmez, her söz oyuncunun tıklamasını bekler. Atlanan sahne izlenmiş sayılır, yarım bırakılan kaldığı sayfadan sürer.
internal sealed partial class EchoScreen : GameScreen
{
    private const int FadeTicks = 16;
    private static readonly Rectangle Picture = new(0, 0, 800, 540), TextBox = new(16, 540, 768, 252);
    private readonly GameSession _session;
    private readonly Echo _echo;
    private readonly bool _replay;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 45 };
    private readonly PixelButton _skip, _leave;
    private int _page, _ticks;
    private int _spoken;                  // Sayfada görünen son sözün sırası.
    private string _before;              // Geçilen sayfanın resmi, yenisi onun üstüne açılır.
    private bool _ended;                 // Günlüğe düşen satır gösteriliyor.
    private StoryProgress Story => _session.Story;
    private EchoPage Page => _echo.Pages[_page];
    private bool Chronicle => _echo == Echoes.Opening;
    private string Bookmark => Chronicle ? "echo:page:1:v19" : "echo:page:" + _echo.Number;
    private Image? _frame;
    private int _loadedPage = -1;

    internal override bool SavesOnLeave => true;

    internal EchoScreen(MainGameForm host, GameSession session, Echo echo) : base(host)
    {
        _session = session;
        _echo = echo;
        _replay = Echoes.Heard(session.Story, echo.Number);
        if (Chronicle && !_replay) Story.Flags.Remove("echo:page:1");
        if (!_replay && int.TryParse(Story.Flags.GetValueOrDefault(Bookmark), out int page)) _page = Math.Clamp(page, 0, echo.Pages.Length - 1);
        _before = echo.First == "" ? echo.Pages[0].Picture : "oda:" + RoomAtlas.Get(Echoes.Find(echo.Second).Spots[^1].Room).File[..^4];
        _skip = AddButton(new PixelButton(new Rectangle(670, 14, 116, 46), "GEÇ", End) { Skin = PixelButton.Medium });
        _leave = AddButton(new PixelButton(new Rectangle(14, 14, 116, 46), "DEFTER", LeaveScene) { Skin = PixelButton.Medium });
        // Açılışın altında dönülecek ekran yoktur.
        _leave.Visible = !Opens;
        host.Music.Play(MusicTrack.Story);
        BuildPlay();
        Begin();
        _timer.Tick += (_, _) => Step();
        _timer.Start();
    }

    // Anı resimleri tek klasörde durur, “oda:” ile başlayanlar bugünkü odaların kendisidir.
    internal static string PictureFile(string picture) => picture.StartsWith("opening-v19/", StringComparison.Ordinal)
        ? "assets/" + picture + ".png" : picture.StartsWith("oda:", StringComparison.Ordinal)
        ? "assets/final-production-v6/rooms/" + picture[4..] + ".png" : Dragons.Art + picture + ".png";

    private bool Opens => !_replay && _echo == Echoes.Opening;
    private string[] Lines => Page.Text.Split('\n');
    private bool AllShown => _ticks >= FadeTicks && _spoken >= Lines.Length - 1;

    private void Begin()
    {
        _ticks = Chronicle ? FadeTicks : 0;
        _spoken = 0;
        if (!_replay && !_ended) Story.SetFlag(Bookmark, _page.ToString());
        StartPlay();
        Invalidate();
    }

    private void Step()
    {
        _ticks++;
        StepPlay();
        Invalidate();
    }

    // Her basış tek iş yapar: sıradaki söz gelir, sonra varsa oyuncunun işi biter, en son sayfa geçer.
    protected override bool PressOn()
    {
        if (_ended) { Close(); return true; }
        if (!AllShown)
        {
            // Resim daha açılıyorsa basış önce onu tamamlar.
            if (_ticks < FadeTicks) _ticks = FadeTicks;
            else _spoken++;
            Invalidate();
            return true;
        }
        if (PressPlay()) return true;
        if (_page == _echo.Pages.Length - 1) { End(); return true; }
        _before = Page.Picture;
        _page++;
        Begin();
        return true;
    }

    private void End()
    {
        if (_ended) return;
        _ended = true;
        StartPlay();
        _skip.Visible = _leave.Visible = false;
        if (!_replay)
        {
            Story.Flags.Remove(Bookmark);
            Echoes.Hear(_session, _echo);
            Host.Autosave();
            CombatAudio.Play(CombatSound.PageForward);
        }
        PageTurned();
        Invalidate();
    }

    private void LeaveScene()
    {
        if (!_replay) Host.Autosave();
        if (!Opens) Host.Uncover();
    }

    private void Close()
    {
        if (Opens) { Host.ResumeStoryOrMap(); return; }
        // Ressamın yanındaysan karar hemen gelir, uzaktaysan okula dönünce.
        if (!_replay && _echo.Number == 11 && StoryDirector.EventOnSearch(_session, _session.CurrentHex) is { Id: "echo-painter" } painter) Host.ShowStory(painter);
        else if (!_replay && Core.World.CompanionScenes.AfterEcho(_session, _echo.Number) is { } talk) Host.ShowAfterEcho(talk);
        else Host.Uncover();
    }

    public override void HandleKey(Keys key)
    {
        if (key == Keys.Escape) { if (_ended) Close(); else LeaveScene(); }
        else if (Chronicle && !_ended && key == Keys.Left)
        {
            if (_page > 0) { _page--; Begin(); }
        }
        else if (Chronicle && !_ended && key == Keys.Right) PressOn();
        else if (KeyPlay(key)) Invalidate();
        else if (IsPressKey(key)) PressOn();
    }

    protected override void Draw(Graphics g)
    {
        if (Chronicle)
        {
            // Yalnız ekrandaki kareyi tut. 212 tam boy görsel genel önbelleği doldurmasın.
            if (_loadedPage != _page)
            {
                _frame?.Dispose();
                string path = Path.Combine(Host.GameDesignRoot, PictureFile(Page.Picture));
                _frame = File.Exists(path) ? Image.FromFile(path) : null;
                _loadedPage = _page;
            }
            g.Clear(Color.FromArgb(15, 20, 33));
            UiTheme.DrawImageFit(g, _frame ?? Images.Get(PictureFile(Page.Picture)), Picture);
            if (!_ended)
            {
                g.DrawLine(Pens.Peru, 0, 540, 800, 540);
                if (Page.Text.Length > 0)
                    UiTheme.DrawWrappedFit(g, Page.Text, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(40, 552, 720, 128));
                UiTheme.DrawTextCentered(g, $"{_page + 1} / {_echo.Pages.Length}", UiTheme.Small, UiTheme.Gold, new(0, 698, 800, 32));
                ContinueMark.Draw(g, new(56, 752, 688, 24));
                return;
            }
        }
        else DrawPicture(g);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, TextBox);
        if (_ended) { DrawEnd(g); return; }
        DrawLines(g);
        DrawPlay(g);
        if (_ticks >= FadeTicks && !(AllShown && PlayWaits)) ContinueMark.Draw(g, new(56, 752, 688, 24));
    }

    private void DrawPicture(Graphics g)
    {
        string now = Page.Picture;
        bool fading = _ticks < FadeTicks && _before != now;
        PaintScene(g, fading ? _before : now, 1);
        if (fading) PaintScene(g, now, _ticks / (float)FadeTicks);
        Weather(g, now);
        g.DrawImage(Vignette(), 0, 0);
        if (now.StartsWith("oda:", StringComparison.Ordinal)) UiTheme.Shade(g, Picture, 60);
    }

    // Resim ekrandan biraz geniş tutulur ve çok yavaş kayar.
    private void PaintScene(Graphics g, string picture, float alpha)
    {
        if (Images.Get(PictureFile(picture)) is not Image image) { UiTheme.DrawImage(g, null, Picture); return; }
        // Alev sahnesinde resim durur, oyuncunun eli aynı yeri korur.
        int margin = 20, shift = Play == EchoPlay.Flame ? margin : (int)(margin * (1 - Math.Cos(_ticks / 90d)));
        var source = new Rectangle(_page % 2 == 0 ? shift : margin * 2 - shift, 13, image.Width - margin * 2, image.Height - 27);
        if (alpha >= 1) { g.DrawImage(image, Picture, source, GraphicsUnit.Pixel); return; }
        using var fade = new ImageAttributes();
        fade.SetColorMatrix(new ColorMatrix { Matrix33 = alpha });
        g.DrawImage(image, Picture, source.X, source.Y, source.Width, source.Height, GraphicsUnit.Pixel, fade);
    }

    private static Bitmap? _vignette;
    private static Bitmap Vignette()
    {
        if (_vignette is not null) return _vignette;
        var image = new Bitmap(800, 540, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(image);
        for (int i = 0; i < 26; i++)
        {
            using var edge = new Pen(Color.FromArgb(150 - i * 6 > 0 ? 150 - i * 6 : 0, 10, 6, 14), 4);
            g.DrawRectangle(edge, i * 4 + 2, i * 4 + 2, 800 - i * 8 - 4, 540 - i * 8 - 4);
        }
        return _vignette = image;
    }

    // Karlı sahnede kar, ateşli sahnede kıvılcım, odada toz.
    private void Weather(Graphics g, string picture)
    {
        bool snow = picture is "cenaze" or "firtina" or "uc-mezar" or "celik" or "sigara" or "safak" or "kubbe";
        bool sparks = picture is "ates" or "demirci" or "kral" or "soba";
        int count = picture is "firtina" ? 120 : snow ? 60 : sparks ? 26 : 22;
        for (int i = 0; i < count; i++)
        {
            int h = unchecked((i + 1) * 48271) & 0x7fffffff;
            int size = 2 + h % 2 * 2, x, y;
            Color color;
            if (snow)
            {
                int speed = 2 + h % 3 + (picture == "firtina" ? 4 : 0);
                y = (h / 7 % 540 + _ticks * speed) % 540;
                x = (h / 3 % 800 + (picture == "firtina" ? _ticks * 7 : (int)(Math.Sin((_ticks + i * 9) / 16d) * 9)) + 800) % 800;
                color = Color.FromArgb(200, 226, 236, 246);
            }
            else if (sparks)
            {
                y = 470 - (h / 7 % 300 + _ticks * 3) % 300;
                x = 260 + h / 3 % 280 + (int)(Math.Sin((_ticks + i * 11) / 9d) * 12);
                color = Color.FromArgb(Math.Clamp((y - 150) / 2, 0, 210), 255, 170 + h % 60, 80);
            }
            else
            {
                y = (h / 7 % 540 + _ticks / 3) % 540;
                x = (h / 3 % 800 + _ticks / 4) % 800;
                color = Color.FromArgb(70, 255, 236, 200);
            }
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, x, y, size, size);
        }
    }

    // “Ad|söz” satırında ad solda altın durur. Satırlar sırayla belirir.
    private void DrawLines(Graphics g)
    {
        string[] lines = PlayText?.Split('\n') ?? Lines;
        int shown = PlayText is not null ? lines.Length : _spoken + 1;
        bool talk = lines.Any(x => x.Contains('|'));
        if (!talk)
        {
            UiTheme.DrawWrappedFit(g, string.Join("\n", lines.Take(shown)), UiTheme.Body, UiTheme.Small, UiTheme.Text, new(60, 580, 680, 162));
            return;
        }
        const int name = 130, left = 52, width = 696 - name;
        int[] heights = lines.Select(x => (int)Math.Ceiling(g.MeasureString(x[(x.IndexOf('|') + 1)..], UiTheme.Body, x.Contains('|') ? width : 680).Height) + 6).ToArray();
        int y = 566 + Math.Max(0, (184 - heights.Sum()) / 2);
        for (int i = 0; i < shown; i++)
        {
            int bar = lines[i].IndexOf('|');
            if (bar < 0) UiTheme.DrawWrappedFit(g, lines[i], UiTheme.Body, UiTheme.Small, UiTheme.Muted, new(60, y, 680, heights[i]));
            else
            {
                UiTheme.DrawText(g, lines[i][..bar], UiTheme.Body, UiTheme.Gold, left, y);
                UiTheme.DrawLeft(g, lines[i][(bar + 1)..], UiTheme.Body, UiTheme.Small, UiTheme.Text, new(left + name, y, width, heights[i]));
            }
            y += heights[i];
        }
    }

    private void DrawEnd(Graphics g)
    {
        UiTheme.Shade(g, Picture, 120);
        UiTheme.DrawTextCentered(g, _echo.Title, UiTheme.Title, UiTheme.Gold, new(60, 230, 680, 60));
        UiTheme.DrawTextCentered(g, "GÜNLÜK", UiTheme.Small, UiTheme.Gold, new(60, 574, 680, 28));
        UiTheme.DrawWrappedFit(g, _echo.Journal, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(70, 616, 660, 110));
        ContinueMark.Draw(g, new(56, 752, 688, 24));
    }

    internal (int Page, bool Ended, bool Waits) StateForQa => (_page, _ended, PlayWaits);
    internal bool MoreForQa => !_ended && !AllShown;
    internal void AdvanceForQa(int ticks) { for (int i = 0; i < ticks; i++) Step(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { _timer.Dispose(); _frame?.Dispose(); }
        base.Dispose(disposing);
    }
}
