using RetroRpg.Core.Game;

namespace RetroRpg.Core.World;

// Rotanın bir iklimden geçen parçası ve oraya varıldığında beklenen hava.
public sealed record RouteLeg(Climate Climate, Sky Sky, int After);

// Yola çıkmadan önce bilinen her şey. Yürüyüş aynı saatleri harcar.
// Wait: beklemek dolanmaktan kısaysa kaç saat bekleneceği. WaitTotal, bekleme dahil varış süresidir.
// Around: yalnız hava yüzünden dolanılan fazladan saat.
public sealed record TravelPlan(List<int> Route, int Hours, int AirHours, int LimpHours, RoadClosure? Closure,
    IReadOnlyList<RouteLeg> Legs, int Wait = 0, int WaitTotal = 0, int Around = 0)
{
    public bool Rough => Closure is not null || Legs.Any(x => x.Sky.Severe);
}

public static class RoutePlanner
{
    private const int LongestWait = 2 * WorldWeather.BlockHours + 6;

    public static TravelPlan Plan(GameSession session, int target)
    {
        // Yeni oyunda dünyanın tohumu ilk saatle atılır. Önizleme de aynı tohumla hesaplansın.
        session.News.Sync();
        RoadNetwork roads = RoadNetwork.World;
        RoadState state = session.Map.Roads;
        List<int> route = roads.FindPath(session.RoadNode, target, session.Map, state);
        // Sen varana kadar kapanacak kesimi baştan dolan. Dolanacak yol yoksa bugünkü rota geçer.
        RoadSection early = RoadSection.None;
        for (int i = 0; i <= WorldWeather.Weak.Count && Blocked(session, route, session.TotalHours) is { } next; i++)
        {
            List<int> around = roads.FindPath(session.RoadNode, target, session.Map, state.Close(next));
            if (around.Count == 0) break;
            (state, route, early) = (state.Close(next), around, next);
        }
        if (route.Count == 0) return Shut(session, target);

        // Hava olmasaydı yürünecek yol. Hangi kesimin dolandığı buradan anlaşılır.
        List<int> direct = roads.FindPath(session.RoadNode, target, session.Map, session.World.Settled);
        RoadSection cut = direct.Select(roads.Section).FirstOrDefault(x => state.IsClosed(x));
        if (cut == RoadSection.None) cut = early == RoadSection.FrozenFall ? early : roads.Detour(route, session.Map, state);
        RoadClosure? closure = cut == early && !session.Map.Roads.IsClosed(cut) ? session.World.Expected(cut) : session.World.Closure(cut);
        var (hours, air, limp) = session.RouteCost(route, session.TotalHours);
        var plan = new TravelPlan(route, hours, air, limp, closure, Legs(session, route));
        if (WorldWeather.WeakRoad(cut) is null) return plan;
        plan = plan with { Around = Math.Max(0, roads.Hours(route, session.Map) - roads.Hours(direct, session.Map)) };

        // Beklemek ancak dolanmaktan gerçekten kısaysa önerilir.
        for (int wait = 1; direct.Count > 0 && wait <= LongestWait; wait++)
        {
            int start = session.TotalHours + wait;
            if (Blocked(session, direct, start) is not null) continue;
            int total = wait + session.RouteCost(direct, start).Hours;
            return total < hours ? plan with { Wait = wait, WaitTotal = total } : plan;
        }
        return plan;
    }

    // Hedefin kendisi havanın kapattığı kesimdeyse tek seçenek beklemektir.
    private static TravelPlan Shut(GameSession session, int target)
    {
        RoadSection section = RoadNetwork.World.Section(target);
        var closed = new TravelPlan([], 0, 0, 0, session.World.Closure(section), []);
        if (WorldWeather.WeakRoad(section) is null) return closed;
        for (int wait = 1; wait <= LongestWait; wait++)
            if (!session.Weather.Closes(section, session.TotalHours + wait)) return closed with { Wait = wait };
        return closed;
    }

    // Rotada, varıldığı saatte havanın kapatmış olacağı ilk kesim.
    private static RoadSection? Blocked(GameSession session, IReadOnlyList<int> route, int start)
    {
        RoadNetwork roads = RoadNetwork.World;
        RoadSection before = route.Count > 0 ? roads.Section(route[0]) : RoadSection.None;
        foreach (var (node, hour) in session.Walk(route, start))
        {
            RoadSection section = roads.Section(node);
            if (section != before && session.Weather.Closes(section, hour)) return section;
            before = section;
        }
        return null;
    }

    private static List<RouteLeg> Legs(GameSession session, IReadOnlyList<int> route)
    {
        RoadNetwork roads = RoadNetwork.World;
        var legs = new List<RouteLeg>();
        foreach (var (node, hour) in session.Walk(route, session.TotalHours))
        {
            Climate climate = WorldWeather.ClimateOf(roads.Area(node, session.Map));
            Sky sky = session.Weather.In(climate, hour);
            if (legs.Count == 0 || legs[^1].Climate != climate || legs[^1].Sky != sky) legs.Add(new(climate, sky, hour - session.TotalHours));
        }
        return legs;
    }
}
