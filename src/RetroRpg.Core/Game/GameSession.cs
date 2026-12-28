using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Game;

public sealed class GameSession
{
    public GameSession(PlayerCharacter player)
    {
        Player = player;
        Map.Changes = World = new WorldChanges(this);
    }

    public PlayerCharacter Player { get; }
    public HexMap Map { get; } = HexMap.CreateDemoMap();
    // Kararların yollarda ve yerleşimlerdeki kalıcı karşılığı.
    public WorldChanges World { get; }
    public HexCoordinate CurrentHex { get; private set; } = new(0, 0);
    private int? _roadNode;
    public int RoadNode => _roadNode ??= RoadNetwork.World.Resolve(null, CurrentHex, Map);

    // Eski kayıtlarda ilk ziyaret öğlen başlar.
    public int Hour => int.TryParse(Flags.GetValueOrDefault("world:hour"), out int h) && h is >= 0 and < 24 ? h : 12;
    private LivingWorld? _living;
    internal void UseLivingCatalog(LivingCatalog catalog) => _living=new(this,catalog);
    public LivingWorld Living=>_living ??= new(this,LivingCatalog.Default);
    private SocialNews? _news;
    public SocialNews News => _news ??= new(this);
    private Factions? _factions;
    public Factions Factions => _factions ??= new(this);
    private Camp? _camp;
    public Camp Camp => _camp ??= new(this);
    private WorldWeather? _weather;
    public WorldWeather Weather => _weather ??= new(this);
    private Justice? _justice;
    public Justice Justice => _justice ??= new(this);
    private Companions? _companions;
    public Companions Companions => _companions ??= new(this);
    private RoadEncounters? _road;
    public RoadEncounters Road => _road ??= new(this);
    public int Day => int.TryParse(Flags.GetValueOrDefault("world:day"),out int day) && day>0 ? day : 1;
    public int TotalHours => (Day-1)*24+Hour;
    public void AdvanceHours(int hours)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(hours);
        News.Sync();
        Living.Tick();
        for(int i=0;i<hours;i++)
        {
            int next=Hour+1;
            if(next==24) Flags["world:day"]=(Day+1).ToString();
            Flags["world:hour"]=(next%24).ToString();
            News.Sync();
            Living.Tick();
            Player.Injuries.Pass(1);
            Companions.Pass(1);
            Justice.Tick();
            Factions.Tick();
            Faith.Tick(this);
            AshHighlands.Tick(this);
            GlacierMonastery.Tick(this);
            Deadline.Tick(this);
        }
    }

    // Bacak yarası yalnız yolu uzatır, hiçbir yolu kapatmaz. Kayıkta yürünmez.
    private Dictionary<string,string> SaveFlags()
    {
        var flags = new Dictionary<string,string>(Flags);
        if (Player.Injuries.LimpSteps > 0) flags["injury:steps"] = Player.Injuries.LimpSteps.ToString();
        flags["season:start"] = Weather.StartDay.ToString();
        return flags;
    }
    // Yeni bölgeye geçiş bir saattir. Bacak yarası ve hava ayrı ayrı birer saat ekleyebilir. Kayıkta ikisi de işlemez.
    private (int Limp, int Air) StepDelay(int node, HexCoordinate area, ref int steps, int passed, int hour)
    {
        if (RoadNetwork.World.OnWater(node)) return (0, 0);
        int limp = Player.Injuries.At(BodyPart.Leg) is not null && Player.Injuries.Limps(++steps, passed) ? 1 : 0;
        return (limp, Weather.Slows(area, hour) && !Faith.SmoothRoad(this, hour) ? 1 : 0);
    }
    public int RouteHours(IReadOnlyList<int> route) => RouteCost(route, TotalHours).Hours;

    // Verilen saatte başlanan rotanın süresi ve gecikmelerin payı.
    internal (int Hours, int Air, int Limp) RouteCost(IReadOnlyList<int> route, int start)
    {
        var area = RoadNetwork.World.Area(route[0], Map);
        int hours = 0, air = 0, limp = 0, steps = Player.Injuries.LimpSteps, waited = start - TotalHours;
        foreach (int id in route.Skip(1))
        {
            var next = RoadNetwork.World.Area(id, Map);
            if (next != area)
            {
                var delay = StepDelay(id, next, ref steps, waited + hours, start + hours);
                hours += 1 + delay.Limp + delay.Air;
                limp += delay.Limp;
                air += delay.Air;
            }
            area = next;
        }
        return (hours, air, limp);
    }

    // Onaylanan rota. Havanın yaptırdığı dolanma süreli işlerin saatinden düşülmez.
    public void SetOut(TravelPlan plan) => Living.LostToWeather(Road.SetOut(plan));
    // Yol açılana kadar olduğu yerde bekler.
    public void WaitForRoad(TravelPlan plan)
    {
        Living.LostToWeather(plan.Wait);
        AdvanceHours(plan.Wait);
    }

    // Rotadaki her noktaya adım atılacak saat.
    internal IEnumerable<(int Node, int Hour)> Walk(IReadOnlyList<int> route, int start)
    {
        if (route.Count == 0) yield break;
        var area = RoadNetwork.World.Area(route[0], Map);
        int hours = 0, steps = Player.Injuries.LimpSteps, waited = start - TotalHours;
        yield return (route[0], start);
        foreach (int id in route.Skip(1))
        {
            yield return (id, start + hours);
            var next = RoadNetwork.World.Area(id, Map);
            if (next != area)
            {
                var delay = StepDelay(id, next, ref steps, waited + hours, start + hours);
                hours += 1 + delay.Limp + delay.Air;
            }
            area = next;
        }
    }

    public bool StepOnRoad(int next)
    {
        RoadNetwork roads = RoadNetwork.World;
        if (!roads.CanStep(RoadNode, next, Map)) return false;
        _roadNode = next;
        var area = roads.Area(next, Map);
        if (area != CurrentHex)
        {
            int steps = Player.Injuries.LimpSteps;
            var delay = StepDelay(next, area, ref steps, 0, TotalHours);
            Player.Injuries.LimpSteps = steps;
            Living.LostToWeather(delay.Air);
            AdvanceHours(1 + delay.Limp + delay.Air);
        }
        CurrentHex = area;
        return true;
    }
    public Dictionary<string, string> Flags { get; } = [];
    public string StorySlotId { get; set; } = "story-slot-1";
    public StoryProgress Story { get; private set; } = new();

    // Hikâye geçişleri oyuncuyu yürütmeden taşır: prolog sonrası Yeşilgeçit, düşüş sonrası kulenin dibi.
    public void PlaceAt(HexCoordinate coordinate)
    {
        if (Map.Get(coordinate) is null) return;
        CurrentHex = coordinate;
        _roadNode = null;
        Map.RevealAround(CurrentHex);
    }

    public bool TryMove(HexCoordinate target)
    {
        if (!Map.CanMove(CurrentHex, target)) return false;
        AdvanceHours(1);
        CurrentHex = target;
        _roadNode = null;
        Map.RevealAround(CurrentHex);
        return true;
    }

    // Karakter oluşturmada seçilen yüz varyantı. Kayıt biçimi değişmesin diye bayraklarda tutulur.
    public int PortraitIndex
    {
        get => Flags.TryGetValue("portrait", out string? value) && int.TryParse(value, out int index) ? index : 1;
        set => Flags["portrait"] = value.ToString();
    }

    // Kazanılan savaştan sonra hex güvenli olur; kayıttan yüklenince de güvenli kalır.
    public void ClearDanger(HexCoordinate coordinate)
    {
        if (Map.Get(coordinate) is not HexTile tile) return;
        tile.IsDangerous = false;
        Flags[$"cleared:{coordinate.Q},{coordinate.R}"] = "1";
    }

    public void ApplyUnlock(string flag)
    {
        Flags[flag] = "1";
        if (flag == "unlock:purple-gate")
        {
            Map.OpenPurpleGate();
            return;
        }
        HexCoordinate? coordinate = flag switch
        {
            "unlock:mountain-pass" => new HexCoordinate(3, -2),
            "unlock:cave-route" => new HexCoordinate(-6, 0),
            _ => null
        };
        if (coordinate is HexCoordinate hex && Map.Get(hex) is HexTile tile)
        {
            tile.IsLocked = false;
            tile.LockReason = null;
        }
    }

    public const int SaveVersion = 5;

    public GameSaveData ToSaveData()
    {
        News.Sync();
        Living.Tick();
        return new(
        SaveVersion,
        new CharacterSaveData(Player.Name, Player.Gender, Player.Race.Id, Player.Class.Id, Player.Class.SubclassId,
            Player.Background.Id, Player.Stats.Strength, Player.Stats.Dexterity, Player.Stats.Constitution,
            Player.Stats.Intelligence, Player.Stats.Wisdom, Player.Stats.Charisma, Player.Health, Player.Gold,
            ItemSaveMapper.ToSaveData(Player.Inventory, Player.Equipment), Player.Level, Player.Experience, Player.PowerPoints,
            Player.Injuries.All.Select(x => new InjurySaveData(x.Part.ToString(), x.Deep, x.Tended, x.Left, x.Source)).ToArray(), Player.Injuries.Scar,
            WeaponFamilyCatalog.All.Where(x => Player.Mastery.Points(x) > 0).Select(x => new MasterySaveData(x.Id, Player.Mastery.Points(x))).ToArray()),
        CurrentHex.Q,
        CurrentHex.R,
        Map.Tiles.Values.Where(x => x.Discovery == Common.DiscoveryState.Discovered)
            .Select(x => $"{x.Coordinate.Q},{x.Coordinate.R}").ToArray(),
        SaveFlags(),
        StorySlotId,
        DateTimeOffset.UtcNow,
        Story.ToSaveData(), _roadNode is int id ? RoadNetwork.World.Key(id) : null, Companions.Save());
    }

    public static GameSession FromSaveData(GameSaveData save)
    {
        CharacterSaveData data = save.Character;
        var stats = new CharacterStats
        {
            Strength = data.Strength,
            Dexterity = data.Dexterity,
            Constitution = data.Constitution,
            Intelligence = data.Intelligence,
            Wisdom = data.Wisdom,
            Charisma = data.Charisma
        };
        var player = new PlayerCharacter(data.Name, data.Gender, RaceCatalog.Find(data.RaceId),
            ClassCatalog.FindSubclass(data.SubclassId),
            BackgroundCatalog.Find(data.BackgroundId), stats, applyRaceBonuses: false);
        player.RestoreProgression(data.Level, data.Experience, data.PowerPoints);
        player.RestoreState(data.Health, data.Gold);
        if (data.Items is null) ItemCatalog.GiveStartingKit(player, save.StorySlotId);
        else ItemSaveMapper.Restore(data.Items, player.Inventory, player.Equipment);
        player.Injuries.Restore((data.Injuries ?? []).Where(x => x is not null && Enum.TryParse<BodyPart>(x.Part, out var part) && part.ToString() == x.Part)
            .Select(x => new Injury(Enum.Parse<BodyPart>(x.Part), x.Deep, x.Tended, x.Left, x.Source ?? "")), data.Scar);
        player.Mastery.Restore((data.Mastery ?? []).Where(x => x is not null).Select(x => ((string?)x.Family, x.Points)));
        var session = new GameSession(player)
        {
            CurrentHex = new HexCoordinate(save.CurrentQ, save.CurrentR),
            StorySlotId = save.StorySlotId,
            // Sürüm 1/2 kayıtlarında Story yoktur; güvenli başlangıç değerleri kurulur.
            Story = StoryProgress.FromSaveData(save.Story)
        };
        foreach (KeyValuePair<string, string> flag in save.Flags)
        {
            if (flag.Key == "injury:steps")
            {
                if (player.Injuries.At(BodyPart.Leg) != null && int.TryParse(flag.Value, out int steps) && steps > 0)
                    player.Injuries.LimpSteps = steps % 15; // 3 ve 5 adımlık iki döngünün ortak periyodu
                continue;
            }
            if (flag.Key == "season:start") continue;
            session.Flags[flag.Key] = flag.Key.StartsWith("living:",StringComparison.Ordinal) && flag.Key.EndsWith(":journal",StringComparison.Ordinal)
                ? LegacyNpcNames.Update(flag.Value) : flag.Value;
            if (flag.Key.StartsWith("cleared:") && TryParseHex(flag.Key["cleared:".Length..], out HexCoordinate cleared))
                session.ClearDanger(cleared);
            else if (flag.Key.StartsWith("unlock:", StringComparison.OrdinalIgnoreCase))
                session.ApplyUnlock(flag.Key);
        }
        // Havadan önce yazılmış kayıt, yüklendiği gün ilkbaharın ilk gününden başlar.
        session.Weather.Restore(save.Flags.GetValueOrDefault("season:start"), session.Day);
        foreach (string coordinate in save.DiscoveredHexes)
        {
            if (!TryParseHex(coordinate, out HexCoordinate hex)) continue;
            session.Map.Get(hex)?.Discover();
            foreach (HexCoordinate neighbor in hex.Neighbors()) session.Map.Get(neighbor)?.Reveal();
        }
        // Eski bir kayıt artık mühürlü bir mor hexte kalmışsa oyuncu güvenle Yeşilgeçit'e alınır.
        if (session.Map.Get(session.CurrentHex) is not { IsLocked: false }) session.CurrentHex = new HexCoordinate(0, 0);
        if (save.RoadKey != null)
        {
            var roads = RoadNetwork.World;
            int node = roads.Resolve(save.RoadKey, session.CurrentHex, session.Map);
            session._roadNode = node;
            // Yeni yol eski hücrenin sınırını aşmışsa olaylar piyonun olduğu yerde çalışsın.
            session.CurrentHex = roads.Area(node, session.Map);
        }
        session.Map.RevealAround(session.CurrentHex);
        SlateMines.Restore(session);
        AshHighlands.Restore(session);
        GlacierMonastery.Restore(session);
        FrostpinePass.Restore(session);
        LanternSpur.Restore(session);
        session.News.Restore();
        session.Companions.Load(save.Companions);
        session.Living.BeginFearRespect();
        Faith.Restore(session);
        return session;
    }

    private static bool TryParseHex(string text, out HexCoordinate coordinate)
    {
        coordinate = default;
        string[] parts = text.Split(',');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int q) || !int.TryParse(parts[1], out int r)) return false;
        coordinate = new HexCoordinate(q, r);
        return true;
    }
}
