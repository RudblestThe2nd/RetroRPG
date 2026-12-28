using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// --road-sim: adı olan bütün yerler arasındaki yollar. Eski kuralın zar sayısı, yeni kuralın karşılaşma sayısı.
internal static class RoadReport
{
    internal sealed record Trip(int From, int To, int Hours, int OldRolls, double New, int Most, double Calm);

    // Yolu yürütmeden, her noktaya varılan saati kurup kuralı sorar. Her yol ayrı dünyalarda denenir.
    internal static List<Trip> Trips(Func<GameSession> open, int worlds, Action<GameSession, TravelPlan, List<(int Node, int Hour)>>? check = null)
    {
        var roads = RoadNetwork.World;
        var s = open();
        int[] places = roads.Places(s.Map).Where(id => !roads.Blocked(id, s.Map)).Order().ToArray();
        var trips = new List<Trip>();
        for (int a = 0; a < places.Length; a++)
        for (int b = a + 1; b < places.Length; b++)
        {
            At(s, 24);
            s.PlaceAt(roads.Area(places[a], s.Map));
            var plan = RoutePlanner.Plan(s, places[b]);
            if (plan.Route.Count == 0) continue;
            var steps = Entries(s, plan.Route);
            int all = 0, most = 0, calm = 0;
            for (int world = 1; world <= worlds; world++)
            {
                var found = Walk(s, plan, steps, world, 24 + world * 7);
                check?.Invoke(s, plan, found);
                int met = found.Count;
                all += met; most = Math.Max(most, met); if (met == 0) calm++;
            }
            trips.Add(new(places[a], places[b], plan.Hours, OldRolls(s, steps), all / (double)worlds, most, calm / (double)worlds));
        }
        return trips;
    }

    internal static void At(GameSession s, int hour)
    {
        s.Flags["world:day"] = (hour / 24 + 1).ToString();
        s.Flags["world:hour"] = (hour % 24).ToString();
    }

    // Yolun yeni bir altıgene girdiği noktalar ve yola çıkıştan sonra kaçıncı saatte girildiği.
    internal static List<(int Node, HexCoordinate Hex, int Hour)> Entries(GameSession s, IReadOnlyList<int> route)
    {
        var list = new List<(int, HexCoordinate, int)>();
        var before = RoadNetwork.World.Area(route[0], s.Map);
        int start = s.TotalHours, hour = 0;
        foreach (int node in route.Skip(1))
        {
            var hex = RoadNetwork.World.Area(node, s.Map);
            if (hex != before) list.Add((node, hex, ++hour));
            before = hex;
        }
        return list;
    }

    // Bir yolculukta karşılaşma çıkan noktalar ve saatleri.
    internal static List<(int Node, int Hour)> Walk(GameSession s, TravelPlan plan, List<(int Node, HexCoordinate Hex, int Hour)> steps, int seed, int start)
    {
        foreach (string key in s.Flags.Keys.Where(x => x.StartsWith("road:")).ToArray()) s.Flags.Remove(key);
        s.Flags["social:seed"] = seed.ToString();
        At(s, start);
        s.Road.SetOut(plan);
        var met = new List<(int, int)>();
        foreach (var (node, hex, hour) in steps)
        {
            At(s, start + hour);
            s.PlaceAt(hex);
            if (s.Road.Enter(node, node == plan.Route[^1]) != RoadMeeting.None) met.Add((node, s.TotalHours));
        }
        return met;
    }

    // Eski kural: rotadaki her tehlikeli altıgen bir kez zar attırır. Suda ve adı olan durakta atılmaz.
    private static int OldRolls(GameSession s, List<(int Node, HexCoordinate Hex, int Hour)> steps) => steps
        .Where(x => s.Map.Get(x.Hex) is { IsDangerous: true, IsForcedCombat: false } && !RoadNetwork.World.OnWater(x.Node) && RoadNetwork.World.Name(x.Node, s.Map) is null)
        .Select(x => x.Hex).Distinct().Count();

    internal static string[] Lines(Func<GameSession> open)
    {
        const int worlds = 100;
        // Bilgelik 0 iken 1–9 arası yakalatır.
        const double caught = .45;
        var trips = Trips(open, worlds);
        var roads = RoadNetwork.World;
        var map = open().Map;
        var lines = new List<string> { $"{trips.Count} yol, her biri {worlds} dünyada. Savaş sayısı Bilgelik 0 içindir (%{caught * 100:0} yakalanma)." };
        void Row(string name, List<Trip> group)
        {
            if (group.Count == 0) return;
            lines.Add($"  {name,-34}{group.Count,4} yol · ort. {group.Average(x => x.Hours),5:0.0} saat · eski zar {group.Average(x => x.OldRolls),5:0.0}, savaş {group.Average(x => x.OldRolls) * caught,4:0.0}" +
                $" · yeni karşılaşma {group.Average(x => x.New):0.00}, savaş {group.Average(x => x.New) * caught:0.00}, en çok {group.Max(x => x.Most)}, hiç çıkmayan %{group.Average(x => x.Calm) * 100:0}");
        }
        Row("bütün yollar", trips);
        Row("kısa (12 saatten az)", trips.Where(x => x.Hours < RoadEncounters.ShortTrip).ToList());
        Row("uzun (12 saat ve üstü)", trips.Where(x => x.Hours >= RoadEncounters.ShortTrip).ToList());
        foreach (var (low, high) in new[] { (12, 20), (20, 30), (30, 45), (45, 60), (60, 999) })
            Row($"{low}–{high} saat", trips.Where(x => x.Hours >= low && x.Hours < high).ToList());
        lines.Add("");
        string Name(int id) => roads.Name(id, map)!;
        foreach (var x in trips.OrderBy(x => x.Hours))
            lines.Add($"  {Name(x.From) + " – " + Name(x.To),-48}{x.Hours,4} saat · eski {x.OldRolls,3} zar · yeni ort. {x.New:0.00}, en çok {x.Most}");
        return [.. lines];
    }
}
