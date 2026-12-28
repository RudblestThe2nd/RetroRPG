using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Haritanın kamerası ve piyon: kenara yaklaşan fareyle kayma, BENİ BUL, piyonun parlaması ve kenardaki yön işareti.
internal sealed partial class MapScreen
{
    private const int EdgeZone = 80;        // fare kenara bu kadar yaklaşınca harita kaymaya başlar
    private const int ScreenRim = 4;        // ekranın en üst ve en alt çizgisi
    private const float EdgeSpeed = 760;    // tam kenarda saniyede kaç piksel
    private static readonly Size PawnSize = new(80, 95);
    private const int PawnEdge = 5;
    private readonly System.Windows.Forms.Timer _viewTimer = new() { Interval = 15 };
    private readonly Stopwatch _viewClock = new();
    private Vector2 _drift;
    private Point? _restingMouse;
    private Vector2 _glideFrom;
    private float _glideLeft, _glideTime = 1;
    private int _pulseStep;
    private Bitmap? _pawnArt;
    private Rectangle _finder;

    private Vector2 View => new(ScrollX, ScrollY);
    // Piyonu ortaya alan, harita sınırını aşmayan görüş.
    private Vector2 PawnView
    {
        get
        {
            float limit = Math.Max(0, (MapWidth - WorldMapBounds.Width) / 2f);
            return new(Math.Clamp(PlayerPosition.X - MapWidth / 2, -limit, limit),
                Math.Clamp(PlayerPosition.Y - WorldMapBounds.Height / 2f, 0, MapHeight - WorldMapBounds.Height));
        }
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        RestMouse();
    }

    // Denetim kiplerinde bu saat hiç çalışmaz, gerçek fare görüntüyü etkilemez.
    private void ViewTick()
    {
        float dt = Math.Min(.05f, (float)_viewClock.Elapsed.TotalSeconds);
        _viewClock.Restart();
        if (!Visible) return;
        if (!_isTraveling && !Glide(dt)) Drift(MousePull(), dt);
        Pulse();
    }

    // Harita açılınca ya da BENİ BUL'dan sonra kenarda duran fare haritayı kaydırmasın. Önce oynaması gerekir.
    private void RestMouse() => _restingMouse = Cursor.Position;

    private Vector2 MousePull()
    {
        if (Form.ActiveForm != Host) return Vector2.Zero;
        Point mouse = Cursor.Position;
        if (_restingMouse is { } rest)
        {
            if (Math.Abs(mouse.X - rest.X) + Math.Abs(mouse.Y - rest.Y) < 8) return Vector2.Zero;
            _restingMouse = null;
        }
        return EdgePull(ToLogical(PointToClient(mouse)));
    }

    // Kaymanın yönü ve gücü: kenardan uzakta sıfır, tam kenarda bir. Düğme, üst şerit ve açık pencere üstünde hep sıfır.
    private Vector2 EdgePull(Point mouse)
    {
        Rectangle map = WorldMapBounds;
        if (_isTraveling || ModalOpen || _dragFrom is not null) return Vector2.Zero;
        // Fareyi ekranın en üstüne ya da en altına dayayan oyuncu da kuzeye ve güneye bakar. Oralarda düğme yoktur.
        if (mouse.X >= map.Left && mouse.X < map.Right)
        {
            if (mouse.Y is >= 0 and < ScreenRim) return new(0, -1);
            if (mouse.Y is >= 800 - ScreenRim and < 800) return new(0, 1);
        }
        if (!map.Contains(mouse) || CardOpen && _card.Contains(mouse) || _finder.Contains(mouse)) return Vector2.Zero;
        static float Near(int gap)
        {
            float t = Math.Clamp(1 - gap / (float)EdgeZone, 0, 1);
            return t * t;
        }
        return new(Near(map.Right - 1 - mouse.X) - Near(mouse.X - map.Left), Near(map.Bottom - 1 - mouse.Y) - Near(mouse.Y - map.Top));
    }

    private void Drift(Vector2 pull, float dt)
    {
        _drift = pull == Vector2.Zero ? pull : Vector2.Lerp(_drift, pull * EdgeSpeed, 1 - MathF.Exp(-8 * dt));
        if (_drift != Vector2.Zero) Pan(_drift.X * dt, _drift.Y * dt);
    }

    private void Pan(float dx, float dy = 0)
    {
        if (_isTraveling || ModalOpen) return;
        _glideLeft = 0;
        LookAt(View + new Vector2(dx, dy));
    }

    private void LookAt(Vector2 view)
    {
        Point before = Point.Round(ToScreen(Vector2.Zero));
        _cameraX = view.X;
        _cameraY = view.Y;
        (_cameraX, _cameraY) = (ScrollX, ScrollY);
        Point after = Point.Round(ToScreen(Vector2.Zero));
        if (after == before) return;
        // Yeni kare çizilene kadar levhalar da haritayla birlikte kayar, tıklama yanlış yere gitmez.
        for (int i = 0; i < _labels.Count; i++)
        {
            Rectangle box = _labels[i].Box;
            box.Offset(after.X - before.X, after.Y - before.Y);
            _labels[i] = (box, _labels[i].Id);
        }
        _hovered = null;
        Invalidate();
    }

    private void StartGlide(float seconds)
    {
        _glideFrom = View;
        _glideLeft = _glideTime = seconds;
    }

    // Kamerayı yumuşakça piyona götürür. Kayma sürüyorsa true döner.
    private bool Glide(float dt)
    {
        if (_glideLeft <= 0) return false;
        _glideLeft = Math.Max(0, _glideLeft - dt);
        float t = 1 - _glideLeft / _glideTime;
        LookAt(Vector2.Lerp(_glideFrom, PawnView, t * t * (3 - 2 * t)));
        return true;
    }

    private void FindMe()
    {
        if (_isTraveling || ModalOpen) return;
        RestMouse();
        StartGlide(.6f);
        HexTile tile = _session.Map.Get(_session.CurrentHex)!;
        ShowMessage("Buradasın  ·  " + (Roads.Name(_session.RoadNode, _session.Map) is string name ? PlaceName(name) : tile.Region?.Name ?? BiomeName(tile.Biome)));
    }

    // ---- Piyon ----
    // Halka saniyede on kez, yalnız piyonun çevresi yenilenerek parlar.
    private float Glow => (1 - MathF.Cos(_pulseStep * MathF.PI / 9)) / 2;
    private void Pulse()
    {
        int step = (int)(Environment.TickCount64 / 100 % 18);
        if (step == _pulseStep) return;
        _pulseStep = step;
        // Oyun arka plandayken piyon parlamaz, işlemci boşuna çalışmaz.
        if (_isTraveling || ModalOpen || !Host.IsCheck && Form.ActiveForm != Host) return;
        Point p = Point.Round(ToScreen(PlayerPosition));
        Rectangle area = Rectangle.Intersect(new(p.X - 56, p.Y - 104, 112, 136), WorldMapBounds);
        if (!area.IsEmpty) Invalidate(OnWindow(area));
    }

    private Rectangle OnWindow(Rectangle area)
    {
        float scale = Math.Min(ClientSize.Width, ClientSize.Height) / 800f;
        float left = (ClientSize.Width - 800 * scale) / 2, top = (ClientSize.Height - 800 * scale) / 2;
        return Rectangle.Inflate(Rectangle.Round(new RectangleF(left + area.X * scale, top + area.Y * scale, area.Width * scale, area.Height * scale)), 2, 2);
    }

    // Piyon toprakla aynı renkte. Çevresine önce koyu, sonra parlak bir çizgi çekilir. Kar da orman da onu gizleyemez.
    private Bitmap PawnArt()
    {
        if (_pawnArt is not null) return _pawnArt;
        var player = _session.Player;
        Image? pawn = Images.Get(CharacterArt.PawnPath(player.Race.Id, player.Gender));
        _pawnArt = new Bitmap(PawnSize.Width + 2 * PawnEdge, PawnSize.Height + 2 * PawnEdge, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(_pawnArt);
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        var body = new Rectangle(new(PawnEdge, PawnEdge), PawnSize);
        if (pawn is not null)
        {
            Outline(g, pawn, body, 5, Color.FromArgb(38, 16, 10));
            Outline(g, pawn, body, 3, Color.FromArgb(255, 246, 196));
        }
        UiTheme.DrawImage(g, pawn, body);
        return _pawnArt;
    }

    // Resmin tek renge boyanmış kopyasını çevresine basar.
    private static void Outline(Graphics g, Image image, Rectangle area, int width, Color color)
    {
        using var paint = new ImageAttributes();
        paint.SetColorMatrix(new ColorMatrix
        {
            Matrix00 = 0, Matrix11 = 0, Matrix22 = 0,
            Matrix40 = color.R / 255f, Matrix41 = color.G / 255f, Matrix42 = color.B / 255f
        });
        for (int i = 0; i < 16; i++)
        {
            var (sin, cos) = MathF.SinCos(i * MathF.PI / 8);
            var box = area;
            box.Offset((int)MathF.Round(cos * width), (int)MathF.Round(sin * width));
            g.DrawImage(image, box, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, paint);
        }
    }

    // Piyonun haritada kapladığı yer, dış çizgisi dahil.
    private Rectangle PawnBox
    {
        get
        {
            Point p = Point.Round(ToScreen(PlayerPosition));
            return new(p.X - PawnSize.Width / 2 + 6, p.Y + 6 - PawnSize.Height - PawnEdge, PawnSize.Width - 12, PawnSize.Height + PawnEdge);
        }
    }

    private static int PawnMiddle(Rectangle pawn) => pawn.X + pawn.Width / 2;

    // Duran piyonun örttüğü levha başının üstüne ya da yanına çekilir. Öteki levhalara binmeyen ilk yer seçilir.
    private Rectangle BesidePawn(Rectangle box, Rectangle pawn, bool onRight)
    {
        var above = box with { Y = pawn.Top - 30 };
        var right = box with { X = pawn.Right + 2 };
        var left = box with { X = pawn.Left - box.Width - 2 };
        Rectangle[] places = onRight ? [above, right, left] : [above, left, right];
        foreach (var place in places)
            if (WorldMapBounds.Contains(place) && !_labels.Any(x => x.Box.IntersectsWith(place))) return place;
        return box;
    }

    private void DrawPawn(Graphics g)
    {
        Point p = Point.Round(ToScreen(PlayerPosition));
        float traveled = _walk?.Distance ?? 0;
        int lift = (int)Math.Round(1.6f * (1 - MathF.Cos(traveled / 8)));
        bool boat = Roads.OnWater(_session.RoadNode);

        // Ayağının altındaki halka. Dıştaki çizgi yavaşça açılıp solar.
        float grow = 7 * Glow;
        using (var glow = new SolidBrush(Color.FromArgb(70 + (int)(70 * Glow), 255, 226, 110))) g.FillEllipse(glow, p.X - 34, p.Y - 13, 68, 26);
        using (var dark = new Pen(Color.FromArgb(225, 38, 16, 10), 6)) g.DrawEllipse(dark, p.X - 34, p.Y - 13, 68, 26);
        using (var ring = new Pen(Color.FromArgb(255, 226, 110), 3)) g.DrawEllipse(ring, p.X - 34, p.Y - 13, 68, 26);
        using (var wave = new Pen(Color.FromArgb(230 - (int)(170 * Glow), 255, 246, 196), 2)) g.DrawEllipse(wave, p.X - 38 - grow, p.Y - 16 - grow / 2, 76 + 2 * grow, 32 + grow);

        if (boat)
        {
            lift = 6;
            if (WorldMapArt.Boat(Images) is { } art) UiTheme.DrawImage(g, art, new Rectangle(p.X - 34, p.Y - 27, 68, 42));
        }
        if (_session.Story.Quest(Core.Story.FlourCartQuest.Key).ActiveObjective?.Id is "village" or "fort")
            FlourCartFilm.DrawWagon(g, Images, (int)(traveled / 9) % 4, new(p.X - 65, p.Y - 30, 47, 32));
        Bitmap pawn = PawnArt();
        g.DrawImage(pawn, new Rectangle(p.X - pawn.Width / 2, p.Y + 6 + PawnEdge - pawn.Height - lift, pawn.Width, pawn.Height));
        UiTheme.DrawImageFit(g, Images.Get($"ui/assets/icons/classes/class-{_session.Player.Class.Id}_normal.png", trim: true),
            new Rectangle(p.X - 9, p.Y - 13 - lift, 18, 18));
    }

    // Piyon görünmüyorsa haritanın kenarında onu gösteren küçük bir işaret durur. Tıklanınca BENİ BUL gibi çalışır.
    private void DrawFinder(Graphics g)
    {
        _finder = Rectangle.Empty;
        PointF pawn = ToScreen(PlayerPosition);
        pawn.Y -= PawnSize.Height / 2f;
        if (_isTraveling || WorldMapBounds.Contains(Point.Round(pawn))) return;
        Rectangle area = Rectangle.Inflate(WorldMapBounds, -40, -40);
        Vector2 middle = new(area.X + area.Width / 2f, area.Y + area.Height / 2f);
        Vector2 way = new Vector2(pawn.X, pawn.Y) - middle;
        Vector2 spot = middle + way * Math.Min(area.Width / 2f / Math.Max(1, Math.Abs(way.X)), area.Height / 2f / Math.Max(1, Math.Abs(way.Y)));
        var badge = new Rectangle((int)spot.X - 24, (int)spot.Y - 24, 48, 48);
        // Takvim ve rota kartı işareti örtmesin.
        Rectangle sky = SkyChip(g);
        if (badge.IntersectsWith(Rectangle.Inflate(sky, 14, 14))) badge.Y = sky.Bottom + 16;
        if (CardOpen && badge.IntersectsWith(Rectangle.Inflate(_card, 14, 14))) badge.Y = _card.Y > 300 ? _card.Top - 64 : _card.Bottom + 16;
        _finder = badge;

        PointF center = new(badge.X + 24, badge.Y + 24);
        float angle = MathF.Atan2(pawn.Y - center.Y, pawn.X - center.X);
        PointF At(float turn, float far) => new(center.X + far * MathF.Cos(angle + turn), center.Y + far * MathF.Sin(angle + turn));
        PointF[] arrow = [At(0, 40), At(.55f, 25), At(-.55f, 25)];
        using var back = new SolidBrush(Color.FromArgb(240, 34, 21, 17));
        using var gold = new SolidBrush(Color.FromArgb(255, 226, 110));
        using var dark = new Pen(Color.FromArgb(38, 16, 10), 5) { LineJoin = LineJoin.Round };
        using var ring = new Pen(Color.FromArgb(255, 226, 110), 3);
        g.DrawPolygon(dark, arrow);
        g.DrawEllipse(dark, badge);
        g.FillPolygon(gold, arrow);
        g.FillEllipse(back, badge);
        g.DrawEllipse(ring, badge);
        UiTheme.DrawImageFit(g, PawnArt(), Rectangle.Inflate(badge, -4, -4));
    }

    // ---- Denetim ----
    internal Vector2 ViewForQa => View;
    internal Rectangle MapAreaForQa => WorldMapBounds;
    internal Rectangle FinderForQa => _finder;
    // Piyon bir yerde dururken yerin adı okunur ve hiçbir levha başka levhaya binmez.
    internal bool LabelsClearForQa()
    {
        using var canvas = new Bitmap(800, 800);
        using var g = Graphics.FromImage(canvas);
        DrawPlaces(g);
        return _labels.Any(x => x.Id == _session.RoadNode) && _labels.All(x => !x.Box.IntersectsWith(PawnBox))
            && _labels.All(x => _labels.All(y => y.Id == x.Id || !y.Box.IntersectsWith(x.Box)));
    }
    // Oyundaki saat döngüsünü verilen süre gerçekten çalıştırır. Halkanın bir yenilenmesinin ortalama süresini verir.
    internal double RunViewForQa(int milliseconds)
    {
        var total = Stopwatch.StartNew();
        double painting = 0;
        int pulses = 0;
        while (total.ElapsedMilliseconds < milliseconds)
        {
            int step = _pulseStep;
            ViewTick();
            var paint = Stopwatch.StartNew();
            Update();
            if (step != _pulseStep) { painting += paint.Elapsed.TotalMilliseconds; pulses++; }
            Thread.Sleep(5);
        }
        return painting / Math.Max(1, pulses);
    }
    // Verilen noktadaki fareyle haritayı istenen süre kaydırır. Gerçek fare okunmaz.
    internal void DriftForQa(Point mouse, float seconds)
    {
        _drift = Vector2.Zero;
        for (float t = 0; t < seconds; t += 1f / 60)
            if (!Glide(1f / 60)) Drift(EdgePull(mouse), 1f / 60);
    }
}
