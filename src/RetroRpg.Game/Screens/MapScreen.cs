using System.Diagnostics;
using System.Numerics;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Content;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using System.Drawing.Drawing2D;

namespace RetroRpg.Game.Screens;

// Hareket yol ağına, biyomlar ve görevler kayıtlı dünya hücrelerine bağlıdır.
internal sealed partial class MapScreen : GameScreen
{
    private static readonly RoadNetwork Roads = RoadNetwork.World;
    private const int MapWidth = RoadNetwork.Width, MapHeight = RoadNetwork.Height;
    private const int MapTop = 84;
    private readonly Stopwatch _clock = new();
    private readonly List<(Rectangle Box, int Id)> _labels = [];
    private RoadWalk? _walk;
    private bool _showNames = true;
    private Vector2 PlayerPosition => _walk?.Position ?? Roads[_session.RoadNode];
    protected override bool WideCanvas => true;
    private Rectangle WorldMapBounds => new(VisibleCanvas.Left, 84, VisibleCanvas.Width, 533);
    private float _cameraX;
    private float _cameraY;
    private Point? _dragFrom;
    private float ScrollY => Math.Clamp(_cameraY, 0, MapHeight - WorldMapBounds.Height);
    private float ScrollX
    {
        get
        {
            float limit = Math.Max(0, (MapWidth - WorldMapBounds.Width) / 2f);
            return Math.Clamp(_cameraX, -limit, limit);
        }
    }
    private readonly GameSession _session;
    private readonly Dictionary<string, string> _biomeNames;
    private readonly Stopwatch _messageClock = new();
    private readonly System.Windows.Forms.Timer _travelTimer = new() { Interval = 15 };
    private readonly PixelButton _saveButton;
    private readonly PixelButton _menuButton;
    private readonly PixelButton _confirmButton;
    private readonly PixelButton _cancelButton;
    private readonly PixelButton _namesButton;
    private readonly PixelButton _inventoryButton;
    private readonly PixelButton _characterButton;
    private readonly PixelButton _journalButton;
    private readonly PixelButton _campButton;
    private readonly PixelButton _roomButton;
    private readonly PixelButton _exploreButton;
    private readonly PixelButton _enterLocationButton;
    private readonly PixelButton _closeLocationButton;
    private readonly PixelButton _waitButton;
    private readonly PixelButton _ambushAttack;
    private readonly PixelButton _ambushPass;
    private readonly PixelButton _rollButton;
    private readonly PixelButton _findButton;
    private readonly PixelButton _friendsButton;

    private List<int> _route = [];
    private TravelPlan? _plan;
    private int _target;
    private int? _hovered;
    private bool _isTraveling;
    private bool _stopping;   // DUR dendi, sıradaki yol noktasında durulacak.
    private string _message = "";
    private WorldLocation? _pendingLocation;

    public MapScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        _cameraX = PawnView.X;
        _cameraY = PawnView.Y;
        _findButton = AddButton(new PixelButton(new Rectangle(6, 620, 150, 38), "BENİ BUL · F", FindMe) { Skin = PixelButton.Medium });
        _session.Map.RevealAll();
        ContentDefinitionDocument content = new ContentDefinitionLoader().Load(AssetPath("content.game-data"));
        _biomeNames = content.Biomes.ToDictionary(x => x.Id, x => x.Name, StringComparer.OrdinalIgnoreCase);
        _travelTimer.Tick += (_, _) => TravelTick();
        _viewTimer.Tick += (_, _) => ViewTick();

        _inventoryButton = AddButton(new PixelButton(new Rectangle(9, 666, 121, 52), "ENVANTER", () => Host.ShowInventory()) { Skin = PixelButton.Medium });
        _characterButton = AddButton(new PixelButton(new Rectangle(134, 666, 121, 52), "KARAKTER", () => Host.ShowCharacterRecord()) { Skin = PixelButton.Medium });
        _journalButton = AddButton(new PixelButton(new Rectangle(259, 666, 121, 52), "GÜNLÜK", () => Host.ShowJournal()) { Skin = PixelButton.Medium });
        _campButton = AddButton(new PixelButton(new Rectangle(384, 666, 121, 52), "KAMP", OpenCamp) { Skin = PixelButton.Medium });
        _roomButton = AddButton(new PixelButton(new Rectangle(509,666,123,52), "MEKÂNLAR", () => Host.ShowRooms()) { Skin = PixelButton.Medium });
        _waitButton = AddButton(new PixelButton(new Rectangle(524, 558, 150, 46), "BEKLE", WaitOut) { Skin = PixelButton.Medium, Visible = false });
        _exploreButton = AddButton(new PixelButton(new Rectangle(636, 666, 152, 52), "ÇEVREYİ ARA", Explore) { Skin = PixelButton.Medium });

        _friendsButton = AddButton(new PixelButton(new Rectangle(6, 88, 158, 34), session.Companions.Party.Any(x => x.AtRisk) ? "YOLDAŞ YARALI · Y" : "YOLDAŞLAR · Y", () => Host.ShowCompanions()) { Skin = PixelButton.Medium, Visible = session.Companions.Any });
        _saveButton = AddButton(new PixelButton(new Rectangle(12, 736, 126, 52), "KAYDET", Save) { Skin = PixelButton.Medium });
        _menuButton = AddButton(new PixelButton(new Rectangle(142, 736, 146, 52), "ANA MENÜ", () => Host.ShowMainMenu()) { Skin = PixelButton.Medium });
        _confirmButton = AddButton(new PixelButton(new Rectangle(292, 736, 216, 52), "ROTAYI ONAYLA", ConfirmRoute)
        { Skin = PixelButton.Medium, Enabled = false });
        _cancelButton = AddButton(new PixelButton(new Rectangle(512, 736, 132, 52), "İPTAL", CancelOrStop)
        { Skin = PixelButton.Medium, Enabled = false });
        _namesButton = AddButton(new PixelButton(new Rectangle(648, 736, 140, 52), "ADLAR: AÇIK", ToggleNames)
        { Skin = PixelButton.Medium });
        _enterLocationButton = AddModalButton(new PixelButton(new Rectangle(102, 586, 274, 62), "İÇERİ GİR", EnterLocation)
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _ambushAttack = AddModalButton(new PixelButton(new Rectangle(102, 570, 288, 62), "KARŞI SALDIR", AttackAmbush)
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _ambushPass = AddModalButton(new PixelButton(new Rectangle(410, 570, 288, 62), "SESSİZCE GEÇ", PassAmbush)
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _rollButton = AddModalButton(new PixelButton(new Rectangle(250, 544, 300, 56), "DEVAM ET  ·  ENTER", () => PressOn())
        { Skin = PixelButton.MedievalLarge, Visible = false });
        _closeLocationButton = AddModalButton(new PixelButton(new Rectangle(424, 586, 274, 62), "VAZGEÇ", CloseLocation)
        { Skin = PixelButton.MedievalLarge, Visible = false });
    }

    // Zar penceresi açıkken çıkan oyuncu sonuçtan kaçamaz, son kayıttan sürer.
    internal override bool SavesOnLeave => _meeting is null && _ambush is null;

    public override void OnShown()
    {
        base.OnShown();
        RestMouse();
        if (!Host.IsCheck)
        {
            _viewClock.Start();
            _viewTimer.Start();
        }
        ResumeTravel();
        ShowFaithNews();
    }
    // Biten ya da bozulan söz haritada bir kez söylenir. Yolculuk sırasında oyuncu durunca görünür.
    private void ShowFaithNews()
    {
        if (!_isTraveling && Faith.TakeNews(_session) is { Length: > 0 } news) ShowMessage(news);
    }

    // Gizli encounter aynı hexte her zaman aynı düşmanı üretir.
    public static EnemyDefinition EncounterFor(MainGameForm host, HexTile tile) =>
        host.Enemies.PickEncounter(tile.Biome, tile.Coordinate.DistanceTo(new HexCoordinate(0, 0)),
            tile.Coordinate.Q * 31 + tile.Coordinate.R * 17, host.Session?.Player.Level ?? 1);

    private void Save()
    {
        if (Host.SaveGame()) ShowMessage($"Oyun kaydedildi  ·  {SaveSlotsScreen.NameOf(Host.Saves.Current)}");
    }

    // Yazı kendiliğinden kaybolmaz. Okunacak kadar süre geçince oyuncunun ilk hareketi onu kapatır.
    private void ShowMessage(string message)
    {
        _message = message;
        _messageClock.Restart();
        Invalidate();
    }
    private void CloseReadMessage()
    {
        if (_message.Length == 0 || _messageClock.ElapsedMilliseconds < 1500 + 60 * _message.Length) return;
        _message = "";
        Invalidate();
    }

    private PointF ToScreen(Vector2 point) =>
        new(point.X + 400 - MapWidth / 2 - MathF.Round(ScrollX), point.Y + MapTop - MathF.Round(ScrollY));

    private int? RoadAt(Point point)
    {
        if (!WorldMapBounds.Contains(point)) return null;
        foreach (var label in _labels)
            if (label.Box.Contains(point)) return label.Id;
        PointF origin = ToScreen(Vector2.Zero);
        Vector2 world = new(point.X - origin.X, point.Y - origin.Y);
        int node = Roads.Nearest(world, 18, _session.Map);
        // Patika üzerindeki tıklama, yakın durakların simgelerine yapışmaz.
        if (node >= 0 && Vector2.DistanceSquared(Roads[node], world) <= 4) return node;
        // Kulede levha yok. Kapı ve gövdeye tıklamak, yolun tam sonunu seçer.
        int tower = Roads.Stop(HexMap.EyeTower);
        Vector2 offset = world - Roads[tower];
        if (MathF.Abs(offset.X) <= 32 && offset.Y is >= -212 and <= 9) return tower;
        if (node < 0) return null;
        return node;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        CloseReadMessage();
        if (_dragFrom is Point previous && e.Button == MouseButtons.Right)
        {
            Point current = ToLogical(e.Location);
            Pan(previous.X - current.X, previous.Y - current.Y);
            _dragFrom = current;
            return;
        }
        int? hovered = !ModalOpen && !_isTraveling && ButtonAt(e.Location) is null ? RoadAt(ToLogical(e.Location)) : null;
        if (hovered == _hovered) return;
        _hovered = hovered;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Right && WorldMapBounds.Contains(ToLogical(e.Location)))
        {
            _dragFrom = ToLogical(e.Location);
            Capture = true;
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButtons.Right) { _dragFrom = null; Capture = false; }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        // Zar penceresini kapatan tıklama haritada ayrıca yer seçmesin.
        bool busy = ModalOpen || _isTraveling;
        base.OnMouseClick(e);
        if (busy || e.Button != MouseButtons.Left || ButtonAt(e.Location) != null) return;
        if (_finder.Contains(ToLogical(e.Location))) { FindMe(); return; }
        PickDestination(ToLogical(e.Location), ModifierKeys.HasFlag(Keys.Shift));
    }

    private void PickDestination(Point point, bool preview)
    {
        if (!WorldMapBounds.Contains(point)) return;
        if (RoadAt(point) is int target)
        {
            preview |= _labels.Any(label => label.Box.Contains(point));
            SelectRoute(target);
            // Yol değiştiyse ya da ağır hava varsa önce rotayı gör, sonra yola çık.
            if (!preview && _plan is { Rough: false }) ConfirmRoute();
        }
        else
        {
            CancelRoute();
            ShowMessage("Bir patikaya veya yer adına tıkla.");
        }
    }

    private void SelectRoute(int target)
    {
        if (_isTraveling) return;
        if (target == _session.RoadNode)
        {
            CancelRoute();
            ShowMessage("Buradasın. ÇEVREYİ ARA ile incele.");
            return;
        }
        _target = target;
        _plan = RoutePlanner.Plan(_session, target);
        _route = _plan.Route;
        _card.Y = ToScreen(Roads[target]).Y > 465 ? MapTop + 42 : 488;
        _waitButton.Bounds = new(524, _card.Bottom - 56, 150, 46);
        UpdateButtons();
        if (_route.Count == 0)
        {
            if (_plan.Closure is { } closure) { ShowMessage(closure.Reason); return; }
            var tile = _session.Map.Get(Roads.Area(target, _session.Map));
            ShowMessage(tile?.IsLocked == true && !tile.IsSealed ? "Bu geçit henüz açılmadı."
                : "Güney Kapısı için üç Yol Taşı gerekiyor.");
            return;
        }
        _message = "";
        Invalidate();
    }

    internal void PreviewObjective(HexCoordinate hex)
    {
        FocusHex(hex);
        SelectRoute(Roads.Stop(hex, _session.Map));
    }

    internal void PreviewRouteForQa(HexCoordinate target) => SelectRoute(Roads.Stop(target, _session.Map));
    internal void FocusHex(HexCoordinate hex)
    {
        PointF target = ToScreen(Roads[Roads.Stop(hex, _session.Map)]);
        Pan(target.X - 400, target.Y - (MapTop + WorldMapBounds.Height / 2f));
    }

    internal void CheckProvinceForQa(HexCoordinate hex)
    {
        FocusHex(hex);
        _labels.Clear();
        int id = Roads.Stop(hex, _session.Map);
        var center = Point.Round(ToScreen(Roads[id]));
        if (RoadAt(center) != id) throw new InvalidOperationException($"Yol seçilemedi: {hex}");
        SelectRoute(id);
        if (_route.Count == 0 || _route[^1] != id) throw new InvalidOperationException($"Rota bulunamadı: {hex}");
    }

    internal void CheckTravelForQa(Action<string> capture)
    {
        // Her yol noktasını gerçek ekran dönüşümünden ve tam piksele yuvarlamadan geçir.
        // Etiketler ayrı tıklama hedefleri olduğu için önce patikaları tek başına dene.
        Vector2 initial = new(ScrollX, ScrollY);
        _labels.Clear();
        for (int id = 0; id < Roads.Count; id++)
        {
            _cameraX = Roads[id].X - MapWidth / 2f;
            _cameraY = Roads[id].Y - WorldMapBounds.Height / 2f;
            Point click = Point.Round(ToScreen(Roads[id]));
            if (RoadAt(click) is not int found || Vector2.Distance(Roads[found], Roads[id]) > 1.5f)
                throw new InvalidOperationException($"Yol tıklaması kaydı: {id}");
        }
        _cameraX = initial.X;
        _cameraY = initial.Y;
        capture("start");
        foreach (var (id, name) in Roads.Names)
        {
            FocusHex(Roads.Area(id, _session.Map));
            capture($"stop-{id}");
            var box = _labels.Single(x => x.Id == id).Box;
            Point click = new(box.X + box.Width / 2, box.Y + box.Height / 2);
            if (RoadAt(click) != id || _labels.Any(x => x.Id != id && x.Box.IntersectsWith(box)))
                throw new InvalidOperationException("Etiket seçilemedi.");
            if (name == "Saz Bentleri")
            {
                PickDestination(click, false);
                if (_isTraveling || _route.LastOrDefault() != id) throw new InvalidOperationException("Önizleme hatası.");
                capture("reeds");
                CancelRoute();
            }
        }
        PreviewObjective(HexMap.EyeTower);
        Point door = Point.Round(ToScreen(Roads[Roads.Stop(HexMap.EyeTower)]));
        door.Y -= 65;
        if (RoadAt(door) != Roads.Stop(HexMap.EyeTower) || _route.Count != 0)
            throw new InvalidOperationException("Etiketsiz kule seçimi veya kapı kilidi hatalı.");
        capture("tower");
        CancelRoute();
        _message = "";
        foreach (var tile in _session.Map.Tiles.Values) tile.IsDangerous = false;
        var target = FrontierRegion.All.Single(r => r.Id == "coral-crossing").Center;
        _session.PlaceAt(target);
        int west = Roads.Nearest(PlayerPosition + new Vector2(-249,-20));
        int eastId = Roads.Nearest(PlayerPosition + new Vector2(253,5));
        foreach (int id in Roads.FindPath(_session.RoadNode, west, _session.Map).Skip(1))
            if (!_session.StepOnRoad(id)) throw new InvalidOperationException("Batı kıyısı kapalı.");
        FocusHex(target);
        _labels.Clear();
        var east = Point.Round(ToScreen(Roads[eastId]));
        PickDestination(east, true);
        capture("bridge");
        PickDestination(east, false);
        if (!_isTraveling) throw new InvalidOperationException("Tek tıkla yürüyüş başlamadı.");
        _travelTimer.Stop();
        for (int i = 0; i < 360 && _isTraveling; i++)
        {
            AdvanceTravel(1f / 60);
            capture($"walk-{i:000}");
        }
        if (_isTraveling || _session.RoadNode != eastId) throw new InvalidOperationException("Köprü geçilemedi.");
        _session.PlaceAt(StoryCatalog.Greenford);
        FocusHex(StoryCatalog.Greenford);
        int fort = Roads.Stop(StoryCatalog.Redburg);
        SelectRoute(fort);
        ConfirmRoute();
        _travelTimer.Stop();
        for (int i = 0; i < 240 && _isTraveling; i++)
        {
            AdvanceTravel(1f / 60);
            capture($"curve-{i:000}");
        }
        if (_isTraveling || _session.RoadNode != fort) throw new InvalidOperationException("Kale yolunda varış hatası.");
    }

    // Rotayı gerçek yürüyüş adımlarıyla bitirir ya da yolda açılan ekranda durur.
    internal void WalkForQa(HexCoordinate target)
    {
        SelectRoute(Roads.Stop(target, _session.Map));
        ConfirmRoute();
        FinishWalkForQa();
    }
    // Zar penceresi açılırsa orada durur, sonucu denetim seçer.
    internal void FinishWalkForQa()
    {
        _travelTimer.Stop();
        for (int i = 0; i < 20000 && _isTraveling && !ModalOpen && Host.CurrentScreen == this; i++) AdvanceTravel(1f / 30);
    }
    internal TravelPlan? PlanForQa => _plan;
    internal bool Traveling => _isTraveling;
    internal void WaitForQa() { Check(_waitButton.Visible, "Bekleme düğmesi yok"); _waitButton.OnClick(); }
    internal void PreviewNodeForQa(int node) => SelectRoute(node);
    internal void FocusNodeForQa(int node) { PointF p = ToScreen(Roads[node]); Pan(p.X - 400, p.Y - (MapTop + WorldMapBounds.Height / 2f)); }
    // Haritadaki noktaya oyuncu gibi tıklar. Pürüzlü rotada yola çıkmaz, önce kartı gösterir.
    internal void PickForQa(int node)
    {
        _labels.Clear();
        PickDestination(Point.Round(ToScreen(Roads[node])), false);
        if (_isTraveling) _travelTimer.Stop();
    }
    internal void GoForQa()
    {
        ConfirmRoute();
        FinishWalkForQa();
    }
    // --perf: rota planı, yürüyüş adımı ve kare ayrı ayrı ölçülür.
    internal void MeasureWalkForQa(HexCoordinate target, Action<string, Action> time, Action paint)
    {
        for (int i = 0; i < 5; i++) time("rota planı", () => SelectRoute(Roads.Stop(target, _session.Map)));
        ConfirmRoute();
        _travelTimer.Stop();
        for (int i = 0; i < 900 && _isTraveling && Host.CurrentScreen == this; i++)
        {
            int hour = _session.TotalHours;
            var clock = Stopwatch.StartNew();
            AdvanceTravel(1f / 60);
            double spent = clock.Elapsed.TotalMilliseconds;
            time(hour == _session.TotalHours ? "yürüyüş adımı" : "yürüyüş, saat ilerlerken", () => { while (clock.Elapsed.TotalMilliseconds < 2 * spent) { } });
            if (i % 3 == 0) paint();
        }
    }
    internal void StartWalkForQa(HexCoordinate target, int steps)
    {
        SelectRoute(Roads.Stop(target, _session.Map));
        ConfirmRoute();
        _travelTimer.Stop();
        for (int i = 0; i < steps && _isTraveling; i++) AdvanceTravel(1f / 30);
    }
    internal void CheckLabelsForQa()
    {
        using var canvas = new Bitmap(800, 800);
        using var g = Graphics.FromImage(canvas);
        foreach (int id in Roads.Places(_session.Map))
        {
            FocusHex(Roads.Area(id, _session.Map));
            DrawPlaces(g);
            var box = _labels.Single(x => x.Id == id).Box;
            Check(!_labels.Any(x => x.Id != id && x.Box.IntersectsWith(box)), "Levhalar çakıştı: " + Roads.Name(id, _session.Map));
        }
    }
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }
    internal void HoverForQa(HexCoordinate hex) { FocusHex(hex); _hovered = Roads.Stop(hex, _session.Map); Invalidate(); }
    internal void PreviewForQa(HexCoordinate target) => SelectRoute(Roads.Stop(target, _session.Map));
    internal void ExploreForQa() => Explore();
    internal void ShowNamesForQa() { if (!_showNames) ToggleNames(); }

    internal void OpenLocationForQa(WorldLocation location)
    {
        _pendingLocation = location;
        ModalOpen = true;
        _enterLocationButton.Visible = _closeLocationButton.Visible = true;
        Invalidate();
    }

    private void ConfirmRoute()
    {
        if (_route.Count < 2 || _isTraveling) return;
        if (_plan is not null) _session.SetOut(_plan);
        PointF pawn = ToScreen(PlayerPosition);
        StartWalk(Rectangle.Inflate(WorldMapBounds, -75, -80).Contains(Point.Round(pawn)) ? 0 : .42f);
    }

    // Kamera önce verilen sürede piyona döner, sonra yürüyüş başlar.
    private void StartWalk(float pause)
    {
        _isTraveling = true;
        _stopping = false;
        _hovered = null;
        _walk = new RoadWalk(_route);
        StartGlide(pause);
        UpdateButtons();
        _message = "";
        _travelTimer.Interval = 15;
        _clock.Restart();
        _travelTimer.Start();
        Invalidate();
    }

    private void CancelRoute()
    {
        if (_isTraveling) return;
        _route = [];
        _plan = null;
        UpdateButtons();
        ShowMessage("Rota iptal edildi.");
    }

    private void CancelOrStop()
    {
        if (_isTraveling) AskToStop();
        else CancelRoute();
    }

    // Yürüyüş başlamadıysa hemen, başladıysa sıradaki yol noktasında durulur.
    private void AskToStop()
    {
        if (_walk is null || _stopping || ModalOpen) return;
        _stopping = true;
        UpdateButtons();
        if (_walk.Distance == 0) StopHere();
    }

    private void StopHere()
    {
        int goal = _target;
        StopTravel();
        _session.Road.Stop(goal);
        Host.Autosave();
        ShowMessage($"Durdun. Saat {_session.Hour:00}.00. Yola çıkmak için yeniden bir yer seç.");
    }

    private void UpdateButtons()
    {
        _saveButton.Enabled = !_isTraveling;
        _menuButton.Enabled = !_isTraveling;
        _confirmButton.Enabled = !_isTraveling && _route.Count > 0;
        _cancelButton.Text = _isTraveling ? "DUR · ESC" : "İPTAL";
        _cancelButton.Enabled = _isTraveling ? !_stopping : _route.Count > 0 || _plan is { Wait: > 0 };
        _findButton.Enabled = !_isTraveling;
        _namesButton.Enabled = !_isTraveling;
        _friendsButton.Enabled = !_isTraveling;
        _inventoryButton.Enabled = !_isTraveling;
        _characterButton.Enabled = !_isTraveling;
        _journalButton.Enabled = !_isTraveling;
        _campButton.Enabled = !_isTraveling;
        _exploreButton.Enabled = _roomButton.Enabled = !_isTraveling;
        _waitButton.Visible = !_isTraveling && _plan is { Wait: > 0 };
        if (_plan is { Wait: > 0 } plan) _waitButton.Text = $"{plan.Wait} SAAT BEKLE";
    }

    private void OpenCamp()
    {
        if (_session.Camp.OnIce) ShowMessage("Buzun üstünde kamp kurulmaz.");
        else Host.ShowCamp();
    }

    // Olduğun yerde havanın dinmesini bekler, sonra aynı hedefe yeniden rota çizer.
    private void WaitOut()
    {
        if (_isTraveling || _plan is not { Wait: > 0 } plan) return;
        _session.WaitForRoad(plan);
        Host.Autosave();
        SelectRoute(_target);
        ShowMessage($"{plan.Wait} saat bekledin. Saat {_session.Hour:00}.00.");
    }

    private void Explore()
    {
        if (_isTraveling) return;
        // Hikâye olayı bu hexte bekliyorsa (kervan enkazı, ertelenmiş Yol Taşı) önce o açılır.
        if (StoryDirector.EventOnSearch(_session, _session.CurrentHex) is StoryEvent story)
        {
            Host.ShowStory(story);
            return;
        }
        // Mezarlıkta ve saklı mağarada rastgele karşılaşma değil, yerin kendisi incelenir.
        if (_session.CurrentHex == Echoes.GraveHex || _session.CurrentHex == Echoes.CaveHex && Echoes.PathOpen(_session.Story)) { Host.ShowRooms(); return; }
        if (_session.Factions.StepHere is { } step) { Host.ShowGuildStep(step); return; }
        HexTile tile = _session.Map.Get(_session.CurrentHex)!;
        _pendingLocation = WorldLocationCatalog.FindAt(tile);
        if (_pendingLocation is not null)
        {
            ModalOpen = true;
            _enterLocationButton.Visible = _closeLocationButton.Visible = true;
            Invalidate();
            return;
        }
        int seed = tile.Coordinate.Q * 997 + tile.Coordinate.R * 313 + _session.Flags.Count * 17;
        Host.ShowEncounter(EncounterCatalog.Pick(tile.Biome, seed));
    }

    private void EnterLocation()
    {
        if (_pendingLocation is null) return;
        WorldLocation location = _pendingLocation;
        CloseLocation();
        Host.ShowLocation(location);
    }

    private void CloseLocation()
    {
        ModalOpen = false;
        _enterLocationButton.Visible = _closeLocationButton.Visible = false;
        _pendingLocation = null;
        Invalidate();
    }

    private void ToggleNames()
    {
        if (_isTraveling) return;
        _showNames = !_showNames;
        _labels.Clear();
        _namesButton.Text = _showNames ? "ADLAR: AÇIK" : "ADLAR: KAPALI";
        Invalidate();
    }

    private void TravelTick()
    {
        if (_meeting is not null) { RollTick(); return; }
        float dt = Math.Min(.05f, (float)_clock.Elapsed.TotalSeconds);
        _clock.Restart();
        AdvanceTravel(dt);
    }

    private void AdvanceTravel(float dt)
    {
        if (_walk is null) return;
        if (!Glide(dt))
        {
            _walk.Advance(dt, EnterPoint);
            if (_walk is null) return;
            PointF point = ToScreen(_walk.Position);
            float ease = 1 - MathF.Exp(-10 * dt);
            _cameraX = ScrollX + ease * (point.X - Math.Clamp(point.X, WorldMapBounds.Left + 155, WorldMapBounds.Right - 155));
            _cameraY = ScrollY + ease * (point.Y - Math.Clamp(point.Y, MapTop + 165, WorldMapBounds.Bottom - 125));
            if (_walk.Finished && _meeting is null) FinishRoute();
        }
        Invalidate();
    }

    private bool EnterPoint(int id, bool end)
    {
        HexCoordinate previous = _session.CurrentHex;
        if (!_session.StepOnRoad(id))
        {
            // Son güvenli noktada dur, nedenini söyle ve aynı hedefe yeni rota çıkar.
            string reason = _session.World.Closure(Roads.Section(id))?.Reason ?? "Bu geçit kapandı.";
            int goal = _target;
            StopTravel();
            Host.Autosave();
            SelectRoute(goal);
            ShowMessage(reason);
            return false;
        }
        // DUR denmişse yolculuk bu noktada biter.
        bool last = end || _stopping;
        HexCoordinate destination = _session.CurrentHex;
        if (!last && previous == destination) return true;
        if (StoryDirector.EventOnStep(_session, destination, last) is StoryEvent story)
        {
            StopTravel();
            Host.Autosave();
            Host.ShowStory(story);
            return false;
        }
        HexTile tile = _session.Map.Get(destination)!;
        if (tile.IsForcedCombat && tile.IsDangerous)
        {
            StopTravel();
            Host.Autosave();
            Host.ShowCombat(tile);
            return false;
        }
        if (previous != destination && MeetOnRoad(id, last)) return false;
        if (end || !_stopping) return true;
        StopHere();
        return false;
    }

    private void FinishRoute()
    {
        StopTravel();
        _session.Road.Arrive();
        Host.Autosave();
        ShowMessage("Hedefe ulaşıldı.");
        ShowFaithNews();
    }

    private void StopTravel()
    {
        _travelTimer.Stop();
        _isTraveling = _stopping = false;
        _route = [];
        _plan = null;
        _walk = null;
        _clock.Stop();
        RestMouse();
        UpdateButtons();
    }

    public override void HandleKey(Keys key)
    {
        if (_ambush is not null)
        {
            if (key is Keys.Enter or Keys.Space) AttackAmbush();
            else if (key == Keys.Escape) PassAmbush();
            return;
        }
        if (IsPressKey(key) && PressOn()) return;
        if (ModalOpen) return;
        if (_isTraveling)
        {
            if (key == Keys.Escape) AskToStop();
            return;
        }
        CloseReadMessage();
        if (key == Keys.Left) Pan(-144);
        else if (key == Keys.Right) Pan(144);
        else if (key == Keys.Up) Pan(0, -120);
        else if (key == Keys.Down) Pan(0, 120);
        else if (key is Keys.Enter or Keys.Space) ConfirmRoute();
        else if (key == Keys.Escape) CancelRoute();
        else if (key == Keys.H) ToggleNames();
        else if (key is Keys.F or Keys.Home) FindMe();
        else if (key == Keys.I) Host.ShowInventory();
        else if (key == Keys.C) Host.ShowCharacterRecord();
        else if (key == Keys.J) Host.ShowJournal();
        else if (key == Keys.K) OpenCamp();
        else if (key == Keys.B && _waitButton.Visible) WaitOut();
        else if (key == Keys.M) Host.ShowRooms();
        else if (key == Keys.Y && _friendsButton.Visible) Host.ShowCompanions();
        else if (key == Keys.E) Explore();
    }

    protected override Color CanvasColor => Color.Transparent;

    // Yalnızca kameradaki araziyi ekran çözünürlüğünde çiz. Yol, piyon ve tıklama
    // aynı dünya koordinatlarını kullanmaya devam eder.
    protected override void DrawBackdrop(Graphics output, Rectangle destination)
    {
        Rectangle view = WorldMapBounds;
        PointF origin = ToScreen(Vector2.Zero);
        RectangleF source = WorldMapArt.ToDraft(new(view.Left - origin.X, view.Top - origin.Y, view.Width, view.Height));
        int ScreenY(int y) => destination.Top + (int)Math.Round(y * destination.Height / 800.0);
        Rectangle target = Rectangle.FromLTRB(destination.Left, ScreenY(view.Top), destination.Right, ScreenY(view.Bottom));
        WorldMapArt.Draw(output, Images, _session, source, target);
    }

    protected override void Draw(Graphics g)
    {
        var state = g.Save();
        g.SetClip(WorldMapBounds);
        DrawRoute(g);
        DrawPlaces(g);
        DrawPawn(g);
        DrawFinder(g);
        g.Restore(state);
        DrawHud(g);
        DrawSky(g);
        DrawRouteCard(g);
    }

    // Takvim, saat ve bulunulan yerin havası.
    private string SkyText => $"{_session.Weather.DateText} · {_session.Hour:00}.00" + (_session.Weather.Here is var sky && sky == Sky.Clear ? "" : " · " + sky.Name)
        + (AshHighlands.Ticking(_session) ? $" · Bent {AshHighlands.LeftText(_session)}" : "") + (GlacierMonastery.Ticking(_session) ? $" · Çan {GlacierMonastery.HoursLeft(_session)} saat" : "") + Deadline.Chip(_session);
    private Rectangle SkyChip(Graphics g)
    {
        int width = (int)Math.Ceiling(g.MeasureString(SkyText, UiTheme.Small).Width) + 46;
        return new(VisibleCanvas.Right - width - 8, MapTop + 5, width, 30);
    }
    private void DrawSky(Graphics g)
    {
        var chip = SkyChip(g);
        using var back = new SolidBrush(Color.FromArgb(230, 34, 21, 17));
        using var edge = new Pen(Color.FromArgb(232, 181, 108), 1.5f);
        g.FillRectangle(back, chip);
        g.DrawRectangle(edge, chip);
        WeatherArt.Icon(g, new(chip.X + 7, chip.Y + 5, 20, 20), _session.Weather.Here);
        UiTheme.DrawTextCentered(g, SkyText, UiTheme.Small, UiTheme.Text, new(chip.X + 30, chip.Y, chip.Width - 34, chip.Height));
    }

    // Rotanın neden değiştiği, yol boyunca beklenen hava ve gecikme. Söylenecek bir şey yoksa çıkmaz.
    // Hedef alttaysa kart yukarıda açılır, seçilen yeri örtmez.
    private Rectangle _card = new(112, 488, 576, 126);
    private bool CardOpen => !_isTraveling && _plan is { } plan &&
        (plan.Closure is not null || plan.AirHours > 0 || plan.Legs.Any(x => x.Sky != Sky.Clear) || plan.Route.Any(Roads.OnIce));
    private void DrawRouteCard(Graphics g)
    {
        if (_isTraveling || _plan is not { } plan) return;
        var rough = plan.Legs.Where(x => x.Sky != Sky.Clear).DistinctBy(x => (x.Climate, x.Sky)).OrderByDescending(x => x.Sky.Severe).ThenBy(x => x.After).Take(4).OrderBy(x => x.After).ToArray();
        bool ice = plan.Route.Any(Roads.OnIce);
        if (!CardOpen) return;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, _card);
        int x = _card.X + 18, y = _card.Y + 10, wide = _card.Width - 36;
        string title = plan.Closure?.Reason ?? (ice ? $"Yol donmuş şaleleden geçiyor. Buz {_session.Weather.IceText} daha tutar." : "Yolda beklenen hava");
        UiTheme.DrawWrappedFit(g, title, UiTheme.Body, UiTheme.Small, plan.Closure is null ? UiTheme.Gold : UiTheme.Danger, new(x, y, wide, 44));
        int right = plan.Wait > 0 ? 400 : wide;
        for (int i = 0; i < rough.Length; i++)
        {
            var leg = rough[i];
            int column = i % 2 * (right / 2), row = y + 46 + i / 2 * 22;
            WeatherArt.Icon(g, new(x + column, row + 1, 18, 18), leg.Sky);
            UiTheme.DrawWrapped(g, $"{leg.Sky.Name} · {(leg.After == 0 ? "şimdi" : $"{leg.After} saat sonra")}", UiTheme.Small, leg.Sky.Severe ? UiTheme.Danger : UiTheme.Text, new(x + column + 24, row, right / 2 - 26, 22));
        }
        var delays = new List<string>();
        if (plan.AirHours > 0) delays.Add($"hava +{plan.AirHours} saat");
        if (plan.LimpHours > 0) delays.Add($"bacak yarası +{plan.LimpHours} saat");
        string line = plan.Wait > 0 && plan.WaitTotal > 0 ? $"Dolanmak {plan.Hours}, bekleyip gitmek {plan.WaitTotal} saat"
            : plan.Route.Count == 0 ? "Oraya giden başka yol yok." : delays.Count == 0 ? "Gecikme yok" : "Gecikme: " + string.Join(", ", delays);
        UiTheme.DrawWrapped(g, line, UiTheme.Small, UiTheme.Gold, new(x, y + 90, right, 22));
    }

    private void DrawPlaces(Graphics g)
    {
        _labels.Clear();
        var sky = SkyChip(g);
        var pawn = PawnBox;
        var markers = StoryDirector.Markers(_session).Select(x => Roads.Stop(x.Hex, _session.Map)).ToHashSet();
        using var back = new SolidBrush(Color.FromArgb(230, 34, 21, 17));
        using var ink = new Pen(Color.FromArgb(235, 27, 15, 11), 4);
        using var gold = new Pen(Color.FromArgb(232, 181, 108), 1.5f);
        using var active = new Pen(Color.FromArgb(255, 224, 110), 2.5f);
        foreach (int id in Roads.Places(_session.Map))
        {
            string name = Roads.Name(id, _session.Map)!;
            bool quest = markers.Contains(id);
            if (!_showNames) continue;
            Point p = Point.Round(ToScreen(Roads[id]));
            if (!Rectangle.Inflate(WorldMapBounds, 160, 155).Contains(p)) continue;
            Pen edge = quest ? active : gold;
            string place = PlaceName(name);
            string label = quest ? "!  " + place : place;
            Sky air = _session.Weather.At(Roads.Area(id, _session.Map), _session.TotalHours);
            int icon = air == Sky.Clear ? 0 : 22;
            int width = (int)Math.Ceiling(g.MeasureString(label, UiTheme.Small).Width) + 22 + icon;
            // Yakın yerlerin levhaları ayrı taraflarda durur, kamera kayarken yer değiştirmez.
            (int dx, int dy) = name switch
            {
                "Yeşilgeçit" => (-62, -93),
                "Kızılburç Kalesi" => (18, -96),
                "Kervan Enkazı" => (34, 48),
                "Taş Köprü" => (72, -67),
                "Un Değirmeni" => (-59, 39),
                "Ray Makası" => (44, -30),
                "Çan Salonu" => (-18, -48),
                "Sarnıç" => (-30, -74),
                "Güney Kapısı" => (-88, 42),
                "Saz Bentleri" => (76, -103),
                "Küçük İskele" => (0, 49),
                "Saklı Mağara" => (-34, -62),
                "Aldren Mezarlığı" => (-56, -96),
                "Yüksek Koru" => (30, 48),
                _ => (0, -96)
            };
            var box = new Rectangle(p.X + dx - width / 2, p.Y + dy - 14, width, 28);
            box.Y = Math.Max(box.Y, MapTop + 4 - (int)ScrollY);
            if (!_isTraveling && box.IntersectsWith(pawn)) box = BesidePawn(box, pawn, p.X >= PawnMiddle(pawn));
            if (box.IntersectsWith(sky)) box.Y = sky.Bottom + 3;
            if (!WorldMapBounds.Contains(box) || !WorldMapBounds.Contains(p)) continue;
            Point tip = new(Math.Clamp(p.X, box.Left + 8, box.Right - 8), dy < 0 ? box.Bottom : box.Top);
            g.DrawLine(ink, p, tip);
            g.DrawLine(edge, p, tip);
            g.FillEllipse(back, p.X - 5, p.Y - 5, 10, 10);
            g.DrawEllipse(edge, p.X - 5, p.Y - 5, 10, 10);
            g.FillRectangle(back, box);
            g.DrawRectangle(edge, box);
            UiTheme.DrawTextCentered(g, label, UiTheme.Small, quest ? UiTheme.Gold : Color.FromArgb(255,235,194), new(box.X + icon, box.Y, box.Width - icon, box.Height));
            if (icon > 0) WeatherArt.Icon(g, new(box.X + 7, box.Y + 5, 18, 18), air);
            _labels.Add((box, id));
        }
        foreach (int id in markers.Where(i => !_showNames || Roads.Name(i, _session.Map) is null))
        {
            var p = ToScreen(Roads[id]);
            g.DrawEllipse(active, p.X - 10, p.Y - 10, 20, 20);
        }
    }

    private void DrawRoute(Graphics g)
    {
        if (_route.Count > 1)
        {
            var points = new List<PointF> { ToScreen(PlayerPosition) };
            for (int i = _walk?.Next ?? 1; i < _route.Count; i++) points.Add(ToScreen(Roads[_route[i]]));
            if (points.Count > 1)
            {
                using var shadow = new Pen(Color.FromArgb(205, 48, 23, 12), 6f) { LineJoin = LineJoin.Round };
                using var line = new Pen(Color.FromArgb(255, 222, 105), 3f) { LineJoin = LineJoin.Round };
                PointF[] trail = points.ToArray();
                g.DrawLines(shadow, trail);
                g.DrawLines(line, trail);
            }
            DrawRing(g, _route[^1], 12, UiTheme.Gold);
        }
        if (_hovered is int hovered) DrawRing(g, hovered, 8, Color.White);
    }

    private void DrawRing(Graphics g, int id, int radius, Color color)
    {
        PointF p = ToScreen(Roads[id]);
        using var shadow = new Pen(Color.FromArgb(220, 39, 20, 10), 5f);
        using var ring = new Pen(color, 2f);
        g.DrawEllipse(shadow, p.X - radius, p.Y - radius, radius * 2, radius * 2);
        g.DrawEllipse(ring, p.X - radius, p.Y - radius, radius * 2, radius * 2);
    }

    private void DrawHud(Graphics g)
    {
        var player = _session.Player;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(VisibleCanvas.Left+6, 6, VisibleCanvas.Width-12, 76));
        UiTheme.DrawPanel(g, Images, PanelStyle.Stone, new Rectangle(15, 11, 66, 66));
        UiTheme.DrawImageFit(g, Images.Get(CharacterArt.PortraitPath(player.Race.Id, player.Gender, _session.PortraitIndex)), new Rectangle(18, 14, 60, 60));
        UiTheme.DrawText(g, player.Name, UiTheme.Heading, UiTheme.Gold, 88, 14);
        UiTheme.DrawText(g, $"{player.Race.DisplayName} · {player.Class.DisplayName} / {player.Class.SubclassName}", UiTheme.Small, UiTheme.Text, 88, 44);

        UiTheme.DrawText(g, "CAN", UiTheme.Small, UiTheme.Text, 360, 18);
        UiTheme.DrawBar(g, new Rectangle(396, 18, 150, 14), player.Health, player.MaxHealth, UiTheme.Danger);
        UiTheme.DrawText(g, $"{player.Health}/{player.MaxHealth}", UiTheme.Small, UiTheme.Text, 554, 18);
        int potions = player.Inventory.Items.OfType<Consumable>().Count();
        UiTheme.DrawText(g, $"ALTIN {player.Gold}   İKSİR {potions}   AC {player.ArmorClass}{(player.Injuries.Any ? $"   YARA {player.Injuries.All.Count}" : "")}", UiTheme.Small,
            player.Injuries.Open is null ? UiTheme.Gold : UiTheme.Danger, 360, 46);

        HexTile current = _session.Map.Get(_session.CurrentHex)!;
        UiTheme.DrawWrappedCentered(g, current.Region?.Name ?? BiomeName(current.Biome), UiTheme.Body,
            UiTheme.Text, new Rectangle(610, 8, 172, 40));
        UiTheme.DrawText(g, $"{_session.CurrentHex.Q},{_session.CurrentHex.R}", UiTheme.Small, UiTheme.Muted, 650, 46);

        string text = _message.Length > 0 ? _message : HoverText();
        var info = new Rectangle(160, 620, 634, 38);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, info);
        UiTheme.DrawTextCentered(g, text, UiTheme.Small, _message.Length > 0 ? UiTheme.Success : UiTheme.Text, info);

        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(VisibleCanvas.Left+6, 658, VisibleCanvas.Width-12, 138));
    }

    private string HoverText()
    {
        if (_route.Count > 0)
        {
            string target = PlaceName(Roads.Name(_route[^1], _session.Map) ?? "Patika");
            if (_isTraveling) return _stopping ? "Duruyorsun..." : $"Yolda  ·  {target}  ·  Esc ile dur";
            int slower = _plan?.LimpHours ?? 0;
            string length = $"{_plan?.Hours} saat" + (slower > 0 ? $" (bacak yarası +{slower})" : "");
            return $"{target}  ·  {length}  ·  Enter ile yola çık";
        }
        if (_hovered is not int id) return ActiveGoalText();
        if (_session.World.Closure(Roads.Section(id)) is { } closure) return closure.Reason;
        if (Roads.Blocked(id, _session.Map)) return "Bu geçit kilitli.";
        if (Roads.OnWater(id)) return "Erzak kayığı  ·  Rota seç";
        if (Roads.OnIce(id)) return $"Donmuş şalele geçidi  ·  Buz {_session.Weather.IceText} daha tutar";
        Sky sky = _session.Weather.At(Roads.Area(id, _session.Map), _session.TotalHours);
        string air = sky == Sky.Clear ? "" : "  ·  " + sky.Name;
        if (Roads.Name(id, _session.Map) is string name)
            return _session.Justice.Wanted(_session.Living.TownAt(Roads.Area(id, _session.Map))) is { Length: > 0 } wanted
                ? $"{PlaceName(name)}  ·  Aranıyorsun, ceza {wanted.Sum(c => c.Fine)} altın" : _session.World.PlaceNote(name) is { Length: > 0 } note ? $"{PlaceName(name)}  ·  {note}" : PlaceName(name) + air;
        HexTile tile = _session.Map.Get(Roads.Area(id, _session.Map))!;
        return $"{tile.Region?.Name ?? BiomeName(tile.Biome)}{air}  ·  Rota seç";
    }

    private string PlaceName(string name) => name == "Küçük İskele" ? BellQuest.PierName(_session) : name;

    // Boşta iken bilgi çubuğu aktif ana görev hedefini gösterir.
    private string ActiveGoalText()
    {
        Quest? main = _session.Story.Quests.Values.FirstOrDefault(x => x is MainQuest && x.Status == QuestStatus.Active && x.ActiveObjective is not null);
        return main is null || !StoryDirector.UsesMainStory(_session)
            ? "Patika seç · Fareyi kenara götür, harita kayar"
            : $"Görev: {main.Title} · {StoryText.Format(_session, main.ActiveObjective!.Label)}";
    }

    protected override void DrawModal(Graphics g)
    {
        if (_meeting is not null)
        {
            UiTheme.Shade(g, VisibleCanvas, 155);
            DrawRoll(g);
            return;
        }
        if (_ambush is not null)
        {
            UiTheme.Shade(g, VisibleCanvas, 165);
            DrawAmbush(g);
            return;
        }
        if (_pendingLocation is null) return;
        UiTheme.Shade(g, VisibleCanvas, 165);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(80, 118, 640, 546));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(100, 232, 310, 310));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(418, 232, 282, 310));
        UiTheme.DrawTextCentered(g, _pendingLocation.KindName, UiTheme.Title, UiTheme.Gold, new Rectangle(100, 126, 600, 82));
        UiTheme.DrawImageFit(g, Images.Get(_pendingLocation.SceneAsset), new Rectangle(108, 246, 294, 286));
        UiTheme.DrawWrappedCentered(g, _pendingLocation.Name.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), UiTheme.Heading, UiTheme.Text, new Rectangle(435, 248, 258, 92));
        string services = string.Join("  ·  ", _pendingLocation.Services.Select(ServiceName));
        UiTheme.DrawWrappedCentered(g, services, UiTheme.Small, UiTheme.Gold, new(434, 337, 250, 90));
        UiTheme.DrawWrappedCentered(g, _pendingLocation.Description, UiTheme.Body, UiTheme.Text, new(434, 431, 250, 100));
    }

    private static string ServiceName(LocationService service) => service switch
    {
        LocationService.Inn => "HAN",
        LocationService.Market => "PAZAR",
        LocationService.Blacksmith => "DEMİRCİ",
        LocationService.Healer => "ŞİFACI",
        LocationService.Temple => "TAPINAK",
        LocationService.Barracks => "KIŞLA",
        LocationService.WarRoom => "SAVAŞ ODASI",
        _ => "ZİNDAN"
    };

    private string BiomeName(Biome biome) => _biomeNames.GetValueOrDefault(biome.ToString(), biome.ToString());

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _travelTimer.Dispose();
            _viewTimer.Dispose();
            _pawnArt?.Dispose();
        }
        base.Dispose(disposing);
    }
}
