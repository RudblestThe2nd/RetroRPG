using System.Drawing.Drawing2D;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal enum EvidenceTab { Clues, Echoes, Dragons }

// Kanıt Defteri. Bulunan izler panoya iğnelenir. İki iz seçilince aralarına kırmızı ip gerilir:
// doğru bağ bir yankı açar, yanlış bağda ip kopar ve karakter nedenini söyler.
internal sealed class EvidenceScreen : RoomScreen
{
    private const int PerPage = 8, RowsPerPage = 4;
    private readonly GameSession _session;
    private readonly Dictionary<PixelButton, Clue> _cards = [];
    private readonly Dictionary<PixelButton, Dragon> _dragons = [];
    private readonly Dictionary<PixelButton, Echo> _rows = [];
    private readonly System.Windows.Forms.Timer _thread = new() { Interval = 40 };
    private EvidenceTab _tab;
    private int _page, _pages;
    private string? _first, _second;
    private LinkResult _result;
    private string _message = "";
    private int _pull;                   // İpin gerilme ya da kopma anı.
    private StoryProgress Story => _session.Story;

    internal override bool SavesOnLeave => true;

    internal EvidenceScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        _thread.Tick += (_, _) => { if (++_pull >= 14) _thread.Stop(); Invalidate(); };
        Build(EvidenceTab.Clues, int.MaxValue);
    }

    // Defterde yazacak bir şey yoksa günlükte ve odalarda düğmesi de görünmez.
    internal static bool Has(StoryProgress story) => Echoes.Found(story).Length > 0 || Dragons.All.Any(x => Dragons.Met(story, x.Id) || Dragons.Rumored(story, x.Id));
    // Bağlanmayı bekleyen iki iz varsa düğmede küçük bir ışık yanar. Sayı ya da yer adı verilmez.
    internal static bool Ready(StoryProgress story) => Echoes.Next(story) is { } next && Echoes.Has(story, next.First) && Echoes.Has(story, next.Second);

    internal static void DrawLight(Graphics g, Point p)
    {
        using var glow = new SolidBrush(Color.FromArgb(90, 255, 214, 130));
        using var core = new SolidBrush(Color.FromArgb(255, 240, 190));
        g.FillEllipse(glow, p.X - 10, p.Y - 10, 20, 20);
        g.FillEllipse(core, p.X - 4, p.Y - 4, 8, 8);
    }

    public override void OnResumed()
    {
        base.OnResumed();
        Build(_tab, _page);
    }

    private void Build(EvidenceTab tab, int page)
    {
        ResetTargets();
        _cards.Clear();
        _dragons.Clear();
        _rows.Clear();
        _tab = tab;
        _first = _second = null;
        _message = "";
        int x = 40;
        void Tab(EvidenceTab which, string name)
        {
            var button = Target(new(x, 98, 170, 46), name, () => Build(which, int.MaxValue), small: true);
            button.Selected = which == tab;
            x += 180;
        }
        Tab(EvidenceTab.Clues, "İZLER");
        if (Echoes.Watched(Story).Length > 0) Tab(EvidenceTab.Echoes, "YANKILAR");
        if (Dragons.All.Any(d => Dragons.Met(Story, d.Id) || Dragons.Rumored(Story, d.Id))) Tab(EvidenceTab.Dragons, "EJDERHALAR");
        if (tab == EvidenceTab.Clues) BuildClues(page);
        else if (tab == EvidenceTab.Echoes) BuildEchoes(page);
        else BuildDragons();
        Target(new(40, 730, 160, 50), "GERİ", Back, menu: true);
        if (_pages > 1)
        {
            Target(new(470, 730, 140, 50), "ÖNCEKİ", () => Build(_tab, _page - 1), small: true).Enabled = _page > 0;
            Target(new(620, 730, 140, 50), "SONRAKİ", () => Build(_tab, _page + 1), small: true).Enabled = _page < _pages - 1;
        }
        Invalidate();
    }

    private void Paging(int count, int size, int page)
    {
        _pages = Math.Max(1, (count + size - 1) / size);
        _page = Math.Clamp(page, 0, _pages - 1);
    }

    // Son sayfada en yeni izler durur. Yer değiştirmeyen kartlar panoda ezberlenebilir.
    private void BuildClues(int page)
    {
        var clues = Echoes.Found(Story);
        // Son sayfa tek satır kalmasın diye bir önceki satırla birlikte açılır.
        int rows = (clues.Length + 3) / 4;
        _pages = Math.Max(1, rows - 1);
        _page = Math.Clamp(page, 0, _pages - 1);
        for (int i = 0; i < PerPage && _page * 4 + i < clues.Length; i++)
        {
            var clue = clues[_page * 4 + i];
            var card = Target(CardAt(i), clue.Title, () => Pick(clue.Id));
            _cards.Add(card, clue);
        }
        // Yarım kalan yankı kaldığı yerden sürer.
        if (Echoes.Next(Story) is { } next && Story.HasFlag("echo:page:" + next.Number)) Offer(next, "YANKIYA DÖN");
    }

    private static Rectangle CardAt(int i) => new(44 + i % 4 * 180, 158 + i / 4 * 186, 172, 174);

    private void Offer(Echo echo, string label) => Target(new(210, 730, 250, 50), label, () => Host.Cover(new EchoScreen(Host, _session, echo)), menu: true);

    private void Pick(string id)
    {
        if (_second is not null) { _first = id; _second = null; _message = ""; _pull = 0; Mark(); return; }
        if (_first == id) { _first = null; Mark(); return; }
        if (_first is null) { _first = id; Mark(); return; }
        _second = id;
        (_result, var echo, _message) = Echoes.Link(_session, _first, id);
        _pull = 0;
        _thread.Start();
        CombatAudio.Play(_result switch { LinkResult.Opened => CombatSound.BellMid, LinkResult.Wrong => CombatSound.Miss, _ => CombatSound.PageBack });
        if (_result == LinkResult.Opened && echo is not null)
        {
            _message = "İp gerildi. Oda bir an soğudu.";
            Offer(echo, "YANKIYI DİNLE");
        }
        Mark();
    }

    private void Mark()
    {
        foreach (var (button, clue) in _cards) button.Selected = clue.Id == _first || clue.Id == _second;
        Invalidate();
    }

    private void BuildEchoes(int page)
    {
        var heard = Echoes.Watched(Story);
        Paging(heard.Length, RowsPerPage, page);
        for (int i = 0; i < RowsPerPage && _page * RowsPerPage + i < heard.Length; i++)
        {
            var echo = heard[_page * RowsPerPage + i];
            _rows.Add(Target(new(566, 206 + i * 138, 178, 50), "YENİDEN İZLE", () => Host.Cover(new EchoScreen(Host, _session, echo)), small: true), echo);
        }
    }

    private void BuildDragons()
    {
        _pages = 1;
        _page = 0;
        for (int i = 0; i < Dragons.All.Length; i++)
        {
            var dragon = Dragons.All[i];
            // Yeri bilinen ama görülmemiş ejderhanın kartı rotayı haritada gösterir.
            var button = Target(new(44 + i % 3 * 240, 158 + i / 3 * 282, 232, 272), Dragons.Met(Story, dragon.Id) ? dragon.Name : "Bir iz", () => ShowRoute(dragon));
            button.Enabled = Dragons.Met(Story, dragon.Id) || Dragons.Lair(_session, dragon.Id) is not null || dragon.Id == "azrathor" && Dragons.Traces(Story) > 0;
            _dragons.Add(button, dragon);
        }
    }

    private void ShowRoute(Dragon dragon)
    {
        if (Dragons.Met(Story, dragon.Id) || Dragons.Lair(_session, dragon.Id) is not { } hex) return;
        Host.ShowMapAt(hex);
    }

    protected override void Back() => Host.Uncover();

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (_cards.TryGetValue(button, out var clue)) DrawCard(g, button, clue);
        else if (_dragons.TryGetValue(button, out var dragon)) DrawDragon(g, button, dragon);
        else base.DrawButton(g, button);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get("assets/final-production-v6/rooms/08/kitap-bg.png"), new(-140, 0, 1186, 800));
        UiTheme.Shade(g, CanvasRectangle, 168);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(40, 20, 720, 66));
        UiTheme.DrawTextCentered(g, "KANIT DEFTERİ", UiTheme.Title, UiTheme.Gold, new(60, 30, 680, 46));
        if (_tab == EvidenceTab.Clues) DrawBoard(g);
        else if (_tab == EvidenceTab.Echoes) DrawEchoes(g);
    }

    private void DrawBoard(Graphics g)
    {
        // Mantar pano.
        using (var cork = new SolidBrush(Color.FromArgb(94, 58, 34))) g.FillRectangle(cork, 34, 148, 732, 384);
        for (int i = 0; i < 420; i++)
        {
            int h = unchecked(i * 7919 + 13) & 0x7fffffff;
            using var grain = new SolidBrush(i % 3 == 0 ? Color.FromArgb(120, 78, 46) : Color.FromArgb(76, 45, 27));
            g.FillRectangle(grain, 38 + h % 722, 152 + h / 722 % 374, 3, 2);
        }
        using (var rim = new Pen(Color.FromArgb(48, 27, 17), 6)) g.DrawRectangle(rim, 34, 148, 732, 384);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(34, 540, 732, 180));
        var shown = _cards.FirstOrDefault(x => x.Key.IsHovered).Value ?? (_first is null ? null : Echoes.Find(_second ?? _first));
        if (_message != "" && !_cards.Any(x => x.Key.IsHovered && x.Value.Id != _first && x.Value.Id != _second))
        {
            var color = _result switch { LinkResult.Opened => UiTheme.Gold, LinkResult.Wrong => UiTheme.Muted, _ => UiTheme.Text };
            UiTheme.DrawWrappedFit(g, _message, UiTheme.Body, UiTheme.Small, color, new(60, 600, 680, 80));
            return;
        }
        if (shown is null)
        {
            // Son yankının günlükte bıraktığı satır, nereye bakılacağını hatırlatır.
            if (Echoes.Watched(Story).LastOrDefault(x => x != Echoes.Opening) is { } last) UiTheme.DrawWrappedFit(g, last.Journal, UiTheme.Body, UiTheme.Small, UiTheme.Gold, new(60, 566, 680, 62));
            UiTheme.DrawWrappedFit(g, "Bir iz seç, sonra onu açıklayan ikinci izi. Aralarına ip geriyorum.", UiTheme.Body, UiTheme.Small, UiTheme.Text, new(60, 636, 680, 62));
            return;
        }
        UiTheme.DrawTextCentered(g, shown.Title, UiTheme.Heading, UiTheme.Gold, new(60, 556, 680, 30));
        UiTheme.DrawWrappedFit(g, shown.Text, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(60, 594, 680, 112));
    }

    private void DrawCard(Graphics g, PixelButton button, Clue clue)
    {
        var b = button.Bounds;
        int tilt = clue.Title.Length % 3 - 1;
        if (button.IsHovered || button.Selected) b.Offset(0, -4);
        using (var shadow = new SolidBrush(Color.FromArgb(90, 0, 0, 0))) g.FillRectangle(shadow, b.X + 5, b.Y + 7, b.Width, b.Height);
        using (var paper = new SolidBrush(Color.FromArgb(232, 211, 164))) g.FillRectangle(paper, b);
        using (var edge = new Pen(button.IsHovered || button.Selected ? Color.White : Color.FromArgb(132, 98, 60), button.Selected ? 3 : 2)) g.DrawRectangle(edge, b);
        // Fotoğraf yerine izin görüldüğü köşe.
        var photo = new Rectangle(b.X + 9, b.Y + 16, b.Width - 18, 92);
        DrawSpot(g, clue, photo);
        using (var frame = new Pen(Color.FromArgb(70, 43, 28), 2)) g.DrawRectangle(frame, photo);
        UiTheme.DrawInkCentered(g, clue.Title, UiTheme.Small, Color.FromArgb(58, 30, 20), new(b.X + 6, b.Y + 116, b.Width - 12, 54));
        var pin = Pin(button, tilt);
        using var head = new SolidBrush(Echoes.Heard(Story, clue.Echo) ? Color.FromArgb(222, 178, 82) : Color.FromArgb(196, 44, 40));
        g.FillEllipse(head, pin.X - 6, pin.Y - 6, 12, 12);
        g.FillRectangle(Brushes.White, pin.X - 3, pin.Y - 4, 3, 3);
    }

    private static Point Pin(PixelButton button, int tilt = 0) => new(button.Bounds.X + button.Bounds.Width / 2 + tilt * 12, button.Bounds.Y + 6 - (button.IsHovered || button.Selected ? 4 : 0));

    private void DrawSpot(Graphics g, Clue clue, Rectangle target)
    {
        // Arşive giremeyen oyuncu izi okuma odasında bulmuştur.
        bool archive = Story.Flags.GetValueOrDefault("archive:source") == "archive";
        var (room, point) = clue.Spots[archive ? 0 : ^1];
        var place = RoomAtlas.Get(room);
        if (Images.Get(place.Image) is not Image image) return;
        var p = place.Points.Single(x => x.Name == point);
        float sx = image.Width / 400f, sy = image.Height / 270f, ratio = target.Width / (float)target.Height;
        float h = Math.Clamp(Math.Max(p.Height, p.Width / ratio) * 1.25f, 60, 270), w = Math.Min(400, h * ratio);
        float x = Math.Clamp(p.X + p.Width / 2f - w / 2, 0, 400 - w), y = Math.Clamp(p.Y + p.Height / 2f - h / 2, 0, 270 - h);
        g.DrawImage(image, target, new RectangleF(x * sx, y * sy, w * sx, h * sy), GraphicsUnit.Pixel);
    }

    protected override void DrawTop(Graphics g)
    {
        if (_tab != EvidenceTab.Clues) return;
        var state = g.Save();
        g.SmoothingMode = SmoothingMode.None;
        // Eskiden bağlanmış izlerin ipi soluk durur.
        foreach (var echo in Echoes.All.Where(e => Echoes.Heard(Story, e.Number)))
            if (Card(echo.First) is { } a && Card(echo.Second) is { } b) Thread(g, a, b, 1, Color.FromArgb(150, 150, 46, 40), 2);
        if (_first is not null && _second is not null && Card(_first) is { } from && Card(_second) is { } to)
        {
            float pull = Math.Min(1, _pull / 7f);
            if (_result == LinkResult.Wrong && _pull > 7)
            {
                // İp ortadan kopar, iki ucu aşağı düşer.
                int fall = (_pull - 7) * 9;
                using var loose = new Pen(Color.FromArgb(Math.Max(0, 255 - fall * 4), 214, 48, 42), 3);
                g.DrawLine(loose, from.X, from.Y, from.X + 12, from.Y + 26 + fall);
                g.DrawLine(loose, to.X, to.Y, to.X - 12, to.Y + 26 + fall);
            }
            else
            {
                if (_result == LinkResult.Opened && _pull >= 7) Thread(g, from, to, pull, Color.FromArgb(70, 255, 214, 130), 9);
                Thread(g, from, to, pull, _result == LinkResult.Opened && _pull >= 7 ? Color.FromArgb(255, 226, 150) : Color.FromArgb(222, 44, 38), 4);
            }
        }
        g.Restore(state);
        PixelButton? Found(string id) => _cards.FirstOrDefault(x => x.Value.Id == id).Key;
        Point? Card(string id) => Found(id) is { } button ? Pin(button, Echoes.Find(id).Title.Length % 3 - 1) : null;
    }

    private static void Thread(Graphics g, Point a, Point b, float part, Color color, float width)
    {
        Point end = new((int)(a.X + (b.X - a.X) * part), (int)(a.Y + (b.Y - a.Y) * part));
        int sag = part < 1 ? 52 : 26;
        using var pen = new Pen(color, width);
        g.DrawBezier(pen, a, new(a.X + (end.X - a.X) / 3, a.Y + (end.Y - a.Y) / 3 + sag), new(a.X + (end.X - a.X) * 2 / 3, a.Y + (end.Y - a.Y) * 2 / 3 + sag), end);
    }

    private void DrawEchoes(Graphics g)
    {
        foreach (var (button, echo) in _rows)
        {
            int y = button.Bounds.Y - 46;
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(34, y, 732, 130));
            var picture = new Rectangle(52, y + 14, 150, 101);
            UiTheme.DrawImage(g, Images.Get(EchoScreen.PictureFile(echo.Pages[0].Picture)), picture);
            using (var rim = new Pen(UiTheme.Gold, 2)) g.DrawRectangle(rim, picture);
            UiTheme.DrawTextCentered(g, echo.Title, UiTheme.Heading, UiTheme.Gold, new(214, y + 12, 540, 32));
            UiTheme.DrawWrappedFit(g, echo.Journal, UiTheme.Body, UiTheme.Small, UiTheme.Text, new(218, y + 48, 336, 74));
        }
    }

    private void DrawDragon(Graphics g, PixelButton button, Dragon dragon)
    {
        var b = button.Bounds;
        bool met = Dragons.Met(Story, dragon.Id), rumor = Dragons.Rumored(Story, dragon.Id) || Dragons.Lair(_session, dragon.Id) is not null;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, b);
        var picture = new Rectangle(b.X + 14, b.Y + 14, b.Width - 28, 124);
        if (met)
        {
            var art = Images.Get(Dragons.Art + dragon.Picture + ".png");
            if (art is not null) g.DrawImage(art, picture, new RectangleF(0, art.Height * .08f, art.Width, art.Width * picture.Height / (float)picture.Width), GraphicsUnit.Pixel);
        }
        else
        {
            using var dark = new SolidBrush(Color.FromArgb(24, 20, 26));
            g.FillRectangle(dark, picture);
            UiTheme.DrawTextCentered(g, rumor ? "?" : "—", UiTheme.Title, rumor ? UiTheme.Gold : Color.FromArgb(90, 80, 84), picture);
        }
        UiTheme.DrawTextCentered(g, met ? dragon.Name : rumor ? "Bir söylenti" : "", UiTheme.Heading, UiTheme.Gold, new(b.X + 10, b.Y + 142, b.Width - 20, 26));
        if (met) UiTheme.DrawTextCentered(g, dragon.Title, UiTheme.Small, UiTheme.Muted, new(b.X + 10, b.Y + 166, b.Width - 20, 22));
        string text = met ? dragon.Page : dragon.Id == "azrathor" && rumor ? "Bir gökyüzü yanıyor. Kimin gökyüzü olduğunu bilmiyorum." : Dragons.Lair(_session, dragon.Id) is not null ? "Yerini duydum. Haritada bak." : "";
        UiTheme.DrawWrappedFit(g, text, UiTheme.Small, UiTheme.Small, UiTheme.Text, new(b.X + 12, b.Y + 190, b.Width - 24, 76));
        if (button.IsHovered || button.Selected)
        {
            using var pen = new Pen(Color.White, 2);
            g.DrawRectangle(pen, b.X + 2, b.Y + 2, b.Width - 4, b.Height - 4);
        }
    }

    internal void PickForQa(string id) => ClickButton(_cards.Single(x => x.Value.Id == id).Key);
    internal bool ShowsForQa(string id) => _cards.Any(x => x.Value.Id == id);
    internal void OpenForQa(EvidenceTab tab, int page = 0) => Build(tab, page);
    internal void SettleForQa() { _thread.Stop(); _pull = 14; Invalidate(); }
    internal int PagesForQa => _pages;

    protected override void Dispose(bool disposing)
    {
        if (disposing) _thread.Dispose();
        base.Dispose(disposing);
    }
}
