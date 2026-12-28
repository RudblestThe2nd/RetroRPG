using System.Numerics;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Çizimde birim 1/10 piksel. Ortak uçlar kavşak, her satır çift yönlü bir patika.
// Kayıtta satır sırası yerine noktanın sabit koordinat anahtarını saklarız.
public sealed class RoadNetwork
{
    public const int Width = 3968, Height = 2220;
    public static RoadNetwork World { get; } = new();
    private readonly Dictionary<int, int> _indices = [];
    private readonly List<int> _keys = [];
    private readonly List<Vector2> _points = [];
    // Fare hareketinde yalnız imlecin çevresindeki noktaları tara.
    private const int CellSize = 32;
    private readonly Dictionary<(int X, int Y), List<int>> _cells = [];
    private readonly List<List<int>> _links = [];
    private readonly Dictionary<HexCoordinate, int> _stops = [];
    private readonly Dictionary<int, HexCoordinate> _sites = [];
    private readonly HashSet<int> _towerRoad = [];
    private readonly Dictionary<int, string> _names = [];
    private readonly List<RoadSection> _sections = [];
    private readonly Dictionary<RoadSection, List<int>> _routes = [];
    private readonly Dictionary<int, SecretPlace> _secrets = [];
    private int _camp;
    public IReadOnlyDictionary<int, string> Names => _names;
    // Çizimdeki patikalar. Olayla açılan kayık ve taş yol noktaları bunların ardına eklenir.
    public int Count { get; private set; }
    public Vector2 this[int id] => _points[id];
    public int Key(int id) => _keys[id];
    public IReadOnlyList<int> Neighbors(int id) => _links[id];

    private RoadNetwork()
    {
        using var stream = typeof(RoadNetwork).Assembly.GetManifestResourceStream("Roads.txt")!;
        using var reader = new StreamReader(stream);
        while (reader.ReadLine() is string line)
        {
            int previous = -1;
            foreach (string pair in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] xy = pair.Split(',');
                int x = int.Parse(xy[0]), y = int.Parse(xy[1]);
                int key = x * 10000 + y;
                if (!_indices.TryGetValue(key, out int id))
                {
                    id = _points.Count;
                    _indices.Add(key, id);
                    _keys.Add(key);
                    _points.Add(FromDrawing(x / 10f, y / 10f));
                    var cell = ((int)this[id].X / CellSize, (int)this[id].Y / CellSize);
                    if (!_cells.TryGetValue(cell, out var ids)) _cells[cell] = ids = [];
                    ids.Add(id);
                    _links.Add([]);
                    _sections.Add(RoadSection.None);
                }
                if (previous >= 0 && previous != id && !_links[id].Contains(previous))
                {
                    _links[id].Add(previous);
                    _links[previous].Add(id);
                }
                previous = id;
            }
        }
        Count = _points.Count;
        AddPlaces();
        AddSections();
    }

    // Burada yalnız geometri var. Bir kesimin açık olup olmadığını her oturumun RoadState değeri söyler.
    private void AddSections()
    {
        void Section(RoadSection section, int left, int top, int right, int bottom)
        {
            for (int id = 0; id < Count; id++)
                if (_keys[id] / 10000 is int x && x >= left && x <= right && _keys[id] % 10000 is int y && y >= top && y <= bottom)
                    _sections[id] = section;
        }
        Section(RoadSection.RootForest, 600, 7420, 1700, 8380);
        Section(RoadSection.RootVillage, 0, 8381, 2200, 9300);
        Section(RoadSection.AshRoad, 5150, 700, 5450, 1200);
        Section(RoadSection.WinterGate, 14900, 1180, 15750, 1560);

        // Ağır havada kapanan kesimler: verilen noktadan iki yana, ilk kavşağa ya da en çok reach nokta öteye kadar.
        // Kavşaklar açık kalır.
        void Stretch(RoadSection section, float x, float y, int reach = 45)
        {
            int middle = Nearest(FromDrawing(x, y));
            _sections[middle] = section;
            foreach (int side in _links[middle])
                for (int before = middle, id = side, step = 0; step < reach && _links[id].Count == 2 && !_sites.ContainsKey(id) && _sections[id] == RoadSection.None; step++)
                {
                    _sections[id] = section;
                    (before, id) = (id, _links[id][0] == before ? _links[id][1] : _links[id][0]);
                }
        }
        Stretch(RoadSection.SnowSlope, 1038, 317, 32);
        Stretch(RoadSection.PineRiver, 1484, 160);
        Stretch(RoadSection.FieldRoad, 864, 448);
        Stretch(RoadSection.MarshFalls, 588, 390, 20);
        Stretch(RoadSection.DuneRoad, 1262, 637);
        Stretch(RoadSection.CoastRoad, 730, 621, 25);

        // İlk ve son nokta var olan patikaya bağlanır, aradakiler iki piksel arayla örülür.
        // Gizli yerlerde son nokta yolun bittiği yerdir, başka patikaya bağlanmaz.
        void Route(RoadSection section, params (int X, int Y)[] line) => Lay(section, false, line);
        void Lay(RoadSection section, bool deadEnd, (int X, int Y)[] line)
        {
            int start = Nearest(FromDrawing(line[0].X / 10f, line[0].Y / 10f)), end = deadEnd ? -1 : Nearest(FromDrawing(line[^1].X / 10f, line[^1].Y / 10f));
            line[0] = (_keys[start] / 10000, _keys[start] % 10000);
            if (!deadEnd) line[^1] = (_keys[end] / 10000, _keys[end] % 10000);
            var route = _routes[section] = [start];
            int previous = start;
            for (int i = 1; i < line.Length; i++)
            {
                Vector2 a = new(line[i - 1].X, line[i - 1].Y), b = new(line[i].X, line[i].Y);
                int steps = (int)MathF.Ceiling(Vector2.Distance(a, b) / 8);
                for (int step = 1; step <= steps; step++)
                {
                    int id = end;
                    if (deadEnd || i < line.Length - 1 || step < steps)
                    {
                        Vector2 p = Vector2.Lerp(a, b, step / (float)steps);
                        int key = (int)MathF.Round(p.X) * 10000 + (int)MathF.Round(p.Y);
                        if (_indices.ContainsKey(key)) continue;
                        id = _points.Count;
                        _indices.Add(key, id);
                        _keys.Add(key);
                        _points.Add(FromDrawing(key / 10000 / 10f, key % 10000 / 10f));
                        _links.Add([]);
                        _sections.Add(section);
                    }
                    _links[previous].Add(id);
                    _links[id].Add(previous);
                    route.Add(previous = id);
                }
            }
        }
        Route(RoadSection.SupplyBoat, (1680, 9030), (1790, 8960), (2150, 8950), (2500, 8985), (2900, 8992),
            (3080, 9015), (3400, 8992), (3677, 8983));
        Route(RoadSection.TitanBridge, (6000, 770), (6060, 880), (6180, 980), (6320, 1060), (6450, 1090));
        // Kırık kemerin ucundan, donmuş şalelenin basamaklarıyla Gök Taşı patikasına.
        Route(RoadSection.FrozenFall, (10640, 1100), (10640, 1222), (10600, 1310), (10555, 1382), (10470, 1440));
        Route(RoadSection.VeyraRoad, (480, 6510), (500, 6640), (600, 6800), (900, 6890), (1220, 6840));
        _camp = Nearest(FromDrawing(367.7f, 898.3f));
        foreach (var secret in SecretPlaces.All)
        {
            int id;
            if (secret.Trail.Length == 1) id = Nearest(FromDrawing(secret.Trail[0].X / 10f, secret.Trail[0].Y / 10f));
            else { Lay(secret.Section, true, [.. secret.Trail]); id = _routes[secret.Section][^1]; }
            _stops.Add(secret.Hex, id);
            _sites.Add(id, secret.Hex);
            _secrets.Add(id, secret);
        }
    }

    public RoadSection Section(int id) => _sections[id];
    public IReadOnlyList<int> Route(RoadSection section) => _routes[section];
    public bool OnWater(int id) => _sections[id] == RoadSection.SupplyBoat;
    public bool OnIce(int id) => _sections[id] == RoadSection.FrozenFall;
    public bool Has(int id) => id >= 0 && id < _points.Count;

    private static Vector2 FromDrawing(float x, float y) => new(x * Width / 1672f, y * Height / 941f);

    private void AddPlaces()
    {
        void Place(HexCoordinate hex, int x, int y, string? name = null)
        {
            int id = Nearest(FromDrawing(x, y));
            _stops.Add(hex, id);
            _sites.Add(id, hex);
            if (name != null) _names.Add(id, name);
        }
        void Region(string key, int x, int y)
        {
            var area = FrontierRegion.All.Single(r => r.Id == key);
            Place(area.Center, x, y, area.Settlement?.Name ?? area.Name);
        }
        Region("slate-mines", 240, 82);
        Region("ash-highlands", 570, 55);
        Region("glacier-monastery", 1183, 105);
        Region("frostpine-pass", 1592, 103);
        Region("lantern-spur", 116, 250);
        Region("birch-ford", 264, 401);
        Region("reed-causeway", 206, 612);
        Place(BellQuest.Pier, 92, 648, "Küçük İskele");
        Region("windmill-steppe", 1524, 347);
        Region("amber-oasis", 1497, 674);
        Region("mangrove-delta", 165, 847);
        Region("coral-crossing", 763, 852);
        Region("lantern-bay", 1100, 830);
        Region("red-aqueduct", 1501, 744);
        Place(StoryCatalog.Greenford, 829, 439, "Yeşilgeçit");
        Place(StoryCatalog.Redburg, 853, 413, "Kızılburç Kalesi");
        Place(StoryCatalog.CaravanWreck, 881, 444, "Kervan Enkazı");
        Place(FlourCartQuest.Bridge, 911, 438, "Taş Köprü");
        Place(FlourCartQuest.Mill, 854, 481, "Un Değirmeni");
        Place(StoryCatalog.RootSite, 553, 411, "Kök Taşı");
        Place(StoryCatalog.SkySite, 1052, 247, "Gök Taşı");
        Place(StoryCatalog.SunSite, 1216, 517, "Güneş Taşı");
        Place(SlateMines.Hall, 184, 46, "Çan Salonu");
        Place(SlateMines.Cage, 264, 122, "Güney Vinci");
        Place(SlateMines.Rails, 263, 25, "Ray Makası");
        Place(SlateMines.Cistern, 157, 141, "Sarnıç");
        Place(WorldLocationCatalog.DeltaVillage, 598, 668, "Sazlık Köyü");
        Place(WorldLocationCatalog.GoldPort, 874, 678, "Altın Liman");
        Place(WorldLocationCatalog.SaltRoad, 1140, 675, "Tuz Yolu Kervansarayı");
        Place(new(3,-2), 1049, 311, "Dağ Geçidi");
        Place(new(-6,0), 492, 316, "Yeraltı Geçidi");
        Place(HexMap.PurpleGate, 703, 350, "Güney Kapısı");
        Place(StoryCatalog.PatrolSite, 693, 341);
        Place(StoryCatalog.BridgeSite, 729, 316);
        Place(HexMap.EyeTower, 718, 298);

        // Kapının arkasındaki her nokta aynı kilide tabi, ara noktaya tıklayarak geçilemez.
        int last = -1, node = _stops[HexMap.EyeTower];
        var corridor = new List<int>();
        while (_towerRoad.Add(node))
        {
            corridor.Add(node);
            if (node == _stops[HexMap.PurpleGate]) break;
            int next = _links[node].Single(n => n != last);
            last = node;
            node = next;
        }
        corridor.Reverse();
        HexCoordinate site = HexMap.PurpleGate;
        foreach (int id in corridor)
        {
            if (_sites.TryGetValue(id, out var current)) site = current;
            else _sites[id] = site;
        }
    }

    // Harita açılmış bir kayık hattını da seçebilsin. Kapalı hat denizde görünmez bir engel sayılmaz.
    public int Nearest(Vector2 point, float radius, HexMap map)
    {
        int land = Nearest(point, radius);
        float best = land < 0 ? radius * radius : Vector2.DistanceSquared(point, this[land]);
        var state = map.Roads;
        foreach (var (section, route) in _routes)
        {
            if (state.IsClosed(section)) continue;
            foreach (int id in route)
            {
                float distance = Vector2.DistanceSquared(point, this[id]);
                if (distance >= best) continue;
                best = distance;
                land = id;
            }
        }
        return land;
    }

    public int Nearest(Vector2 point, float radius = float.PositiveInfinity)
    {
        float best = radius * radius;
        int result = -1;
        if (radius <= CellSize)
        {
            int cx = (int)point.X / CellSize, cy = (int)point.Y / CellSize;
            for (int x = cx - 1; x <= cx + 1; x++)
            for (int y = cy - 1; y <= cy + 1; y++)
            {
                if (!_cells.TryGetValue((x, y), out var candidates)) continue;
                foreach (int id in candidates)
                {
                    float d = Vector2.DistanceSquared(point, this[id]);
                    if (d > best) continue;
                    best = d;
                    result = id;
                }
            }
            return result;
        }
        for (int i = 0; i < Count; i++)
        {
            float distance = Vector2.DistanceSquared(point, this[i]);
            if (distance > best) continue;
            best = distance;
            result = i;
        }
        return result;
    }

    public int Stop(HexCoordinate hex)
    {
        if (_stops.TryGetValue(hex, out int id)) return id;
        // Eski kayıtlar için parşömen üzerindeki eski hücrenin en yakın yolunu bul.
        return Nearest(HexCenter(hex));
    }

    // Taşınan bir yerleşim aynı bölge kimliğini korur, durağı değişir.
    public int Stop(HexCoordinate hex, HexMap map) =>
        map.Roads.RootsMoved && hex == RootsQuest.Village ? _camp : Stop(hex);
    public string? Name(int id, HexMap map) => map.Roads.RootsMoved && id == _camp ? "Kökiskele"
        : map.Roads.RootsMoved && id == _stops[RootsQuest.Village] ? "Eski Kökiskele"
        : _secrets.TryGetValue(id, out var secret) ? map.Roads.IsClosed(secret.Section) ? null : secret.Name : _names.GetValueOrDefault(id);
    public IEnumerable<int> Places(HexMap map)
    {
        var state = map.Roads;
        var known = _secrets.Where(x => !state.IsClosed(x.Value.Section)).Select(x => x.Key);
        return state.RootsMoved ? _names.Keys.Append(_camp).Concat(known) : _names.Keys.Concat(known);
    }

    private static Vector2 HexCenter(HexCoordinate h) =>
        new(Width / 2f + 48 * (h.Q + h.R / 2f), 1023 + 66 * h.R);

    private bool Locked(int id, HexMap map) =>
        _towerRoad.Contains(id) && map.Get(HexMap.PurpleGate)!.IsLocked ||
        _sites.TryGetValue(id, out var hex) && map.Get(hex)!.IsLocked;

    public bool Blocked(int id, HexMap map) => Blocked(id, map, map.Roads);
    private bool Blocked(int id, HexMap map, RoadState state) => state.IsClosed(_sections[id]) || Locked(id, map);

    // Yol oyuncu üzerindeyken kapanırsa aynı kesimin iki ucuna da yürüyebilir. Dışarıdan kimse giremez.
    public bool CanStep(int from, int to, HexMap map) => _links[from].Contains(to) && CanStep(from, to, map, map.Roads);
    private bool CanStep(int from, int to, HexMap map, RoadState state) =>
        !Locked(to, map) && (!state.IsClosed(_sections[to]) || _sections[to] == _sections[from] && state.IsClosed(_sections[from]));

    public int Resolve(int? key, HexCoordinate hex, HexMap map)
    {
        var state = map.Roads;
        // Geçici kapanan yolda kalan yolcu yerinde durur. Yok olan yoldaki ya da eriyen buzdaki kayıt en yakın açık yola alınır.
        bool Lost(int i) => Blocked(i, map, state) && (Locked(i, map) || _sections[i] != RoadSection.WinterGate && WorldWeather.WeakRoad(_sections[i]) is null);
        if (key is int k && _indices.TryGetValue(k, out int saved) && !Lost(saved)
            && Area(saved, map) == hex) return saved;
        // Taşınan bir patikadaki kayıt hücre merkezine veya yanından geçilen
        // görev durağına sıçramasın. Durakların kendi sabit konumu önceliklidir.
        if (key is > 0)
        {
            Vector2 old = FromDrawing(key.Value / 10000 / 10f, key.Value % 10000 / 10f);
            if (_stops.ContainsKey(hex) && Stop(hex, map) is int stop && !Lost(stop))
            {
                // Kule koridorunda birden çok yol noktası aynı hikâye adımını paylaşır.
                if (!_towerRoad.Contains(stop)) return stop;
                return _towerRoad.Where(i => _sites[i] == hex)
                    .MinBy(i => Vector2.DistanceSquared(old, this[i]));
            }
            if (!_stops.ContainsKey(hex) && old.X <= Width && old.Y <= Height)
            {
                int near = Nearest(old, CellSize);
                if (near >= 0 && !_sites.ContainsKey(near) && !Lost(near)) return near;
                return Enumerable.Range(0, Count).Where(i => !_sites.ContainsKey(i) && !Lost(i))
                    .MinBy(i => Vector2.DistanceSquared(old, this[i]));
            }
        }
        int id = Stop(hex, map);
        if (!Lost(id)) return id;
        if (_towerRoad.Contains(id)) return Stop(StoryCatalog.Greenford);
        return Enumerable.Range(0, Count).Where(i => !Lost(i))
            .MinBy(i => Vector2.DistanceSquared(this[i], HexCenter(hex)));
    }

    // Hücreler sadece biyom, karşılaşma ve hikâye için. Bir mekânın yanından
    // geçen başka bir yol, o mekânın görevini yanlışlıkla tetiklemesin.
    public HexCoordinate Area(int id, HexMap map)
    {
        bool moved = map.Roads.RootsMoved;
        if (moved && id == _camp) return RootsQuest.Village;
        if (_sites.TryGetValue(id, out var site) && !(moved && site == RootsQuest.Village)) return site;
        Vector2 p = this[id];
        int row = (int)Math.Round((p.Y - 1023) / 66);
        int q = (int)Math.Round((p.X - Width / 2f) / 48 - row / 2f);
        var hex = new HexCoordinate(q, row);
        if (!_stops.ContainsKey(hex) && map.Get(hex) is { IsLocked: false }) return hex;
        // En yakın açık hücre genellikle birkaç hücre ötededir. Önce yakındakilere bakılır, yoksa bütün harita taranır.
        const float Sure = 180;
        float best = Sure * Sure;
        HexCoordinate? near = null;
        for (int r = row - 3; r <= row + 3; r++)
        for (int column = -5; column <= 5; column++)
        {
            var other = new HexCoordinate(q + column - (r - row) / 2, r);
            float distance = Vector2.DistanceSquared(p, HexCenter(other));
            if (distance >= best || _stops.ContainsKey(other) || map.Get(other) is not { IsLocked: false }) continue;
            best = distance;
            near = other;
        }
        if (near is { } open) return open;
        return map.Tiles.Values.Where(t => !t.IsLocked && !_stops.ContainsKey(t.Coordinate))
            .MinBy(t => Vector2.DistanceSquared(p, HexCenter(t.Coordinate)))!.Coordinate;
    }

    // Dijkstra: daha çok virajı olan bir patika da toplam mesafede kısa olabilir.
    public List<int> FindPath(int start, int end, HexMap map) => FindPath(start, end, map, map.Roads);

    // Kapanan bir kesim yolu uzattıysa nedeni döner. Harita bunu yola çıkmadan önce gösterir.
    public RoadSection Detour(List<int> route, HexMap map) => Detour(route, map, map.Roads);
    internal RoadSection Detour(List<int> route, HexMap map, RoadState state)
    {
        if (route.Count < 2 || state.Closed == RoadState.Original.Closed) return RoadSection.None;
        var direct = FindPath(route[0], route[^1], map, RoadState.Original);
        return direct.Select(id => _sections[id]).FirstOrDefault(section => state.IsClosed(section));
    }

    public int Hours(IReadOnlyList<int> route, HexMap map)
    {
        int hours = 0;
        var area = Area(route[0], map);
        foreach (int id in route.Skip(1))
        {
            var next = Area(id, map);
            if (next != area) hours++;
            area = next;
        }
        return hours;
    }

    internal List<int> FindPath(int start, int end, HexMap map, RoadState state)
    {
        if (Locked(start, map) || Locked(end, map)) return [];
        var distances = new float[_points.Count];
        Array.Fill(distances, float.PositiveInfinity);
        var previous = new int[_points.Count];
        var queue = new PriorityQueue<int, float>();
        queue.Enqueue(start, 0);
        distances[start] = 0;
        while (queue.TryDequeue(out int node, out float distance))
        {
            if (distance > distances[node]) continue;
            if (node == end)
            {
                var route = new List<int> { node };
                while (node != start) route.Add(node = previous[node]);
                route.Reverse();
                return route;
            }
            foreach (int next in _links[node])
            {
                float cost = distance + Vector2.Distance(this[node], this[next]);
                if (cost >= distances[next] || !CanStep(node, next, map, state)) continue;
                previous[next] = node;
                distances[next] = cost;
                queue.Enqueue(next, cost);
            }
        }
        return [];
    }
}
