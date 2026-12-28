using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Çizim noktaları 512 × 448 önizlemeye aittir. Aynı kadrajı hem tıklama hem çizim için kullan.
internal sealed class SettlementPlan
{
    internal string Key { get; }
    internal string Name { get; }
    internal string Tale { get; }
    internal Biome Biome { get; }
    internal string Asset { get; init; }
    internal Rectangle Crop { get; }
    internal Point[] Walk { get; }
    internal Point[] Lights { get; }
    internal SettlementDoor[] Doors { get; }

    internal SettlementPlan(string key,string name,Biome biome,string tale,Rectangle crop,
        Point[] walk,Point[] lights,(string Id,string Name,string Tip,(int X,int Y)[] Points)[] doors)
    {
        Key=key;
        Asset=$"assets/final-production-v6/settlements/{key}.png";
        Name=name;
        Tale=tale;
        Biome=biome;
        Crop=crop;
        Walk=walk.Select(p=>SettlementDoor.Project(crop,p)).ToArray();
        Lights=lights;
        Doors=doors.Select(d=>new SettlementDoor(crop,d.Id,d.Name,d.Tip,d.Points)).ToArray();
    }
}

internal static class SettlementAtlas
{
    private static readonly Dictionary<string,string> Named = new()
    {
        ["quest-castle"]="citadel", ["windmill-fort"]="windmill", ["amber-market"]="amber",
        ["root-delta-village"]="roots", ["birch-ford-village"]="birch", ["gold-port"]="port",
        ["reed-delta"]="reeds", ["salt-road-caravanserai"]="salt"
    };

    private static readonly Dictionary<string,string> Regions = new()
    {
        ["slate-mines"]="slate", ["ash-highlands"]="ash", ["glacier-monastery"]="glacier",
        ["frostpine-pass"]="frost", ["lantern-spur"]="lantern", ["reed-causeway"]="weir",
        ["coral-crossing"]="coral", ["lantern-bay"]="bay", ["red-aqueduct"]="aqueduct"
    };

    internal static bool IsNamed(WorldLocation location) => Named.ContainsKey(location.LocationId);

    internal static SettlementPlan? Find(GameSession session,WorldLocation? location)
        => Find(session.Map.Get(session.CurrentHex),location) is { } plan ? location==null || IsNamed(location) ? Today(session,plan) : plan : null;

    // Aynı yerleşim, bugünkü planı. Kimlik ve sakinler değişmez, kapılar ve kadraj değişir.
    internal static SettlementPlan Today(GameSession session,SettlementPlan plan) =>
        plan.Key!="roots" ? plan : session.World.RootsMoved ? SettlementDrawings.RootsCamp
            : session.World.ForestBurned ? SettlementDrawings.RootsBurned : plan;

    internal static SettlementPlan? Find(HexTile? tile,WorldLocation? location)
    {
        if (location == null)
        {
            if (tile?.Region is not { } region || region.Center != tile.Coordinate ||
                !Regions.TryGetValue(region.Id,out var area)) return null;
            return SettlementDrawings.All[area];
        }
        if (location is EyeTowerLocation || location.LocationId=="greenford") return null;
        if (Named.TryGetValue(location.LocationId,out var key)) return SettlementDrawings.All[key];
        // Yol üzerindeki isimsiz yerleşimlerde bölgenin mimarisi ve o yerin gerçek hizmetleri kullanılır.
        bool fort=location is CastleLocation;
        string local=tile?.Biome switch
        {
            Biome.Forest => "birch",
            Biome.Swamp => fort ? "roots" : "reeds",
            Biome.Snow => "glacier",
            Biome.Mountain => "frost",
            Biome.Underground => fort ? "slate" : "lantern",
            Biome.Tropical => "port",
            Biome.Volcanic => "ash",
            Biome.Desert => fort ? "salt" : "amber",
            Biome.Corrupted => "slate",
            _ => fort ? "windmill" : "citadel"
        };
        return SettlementDrawings.All[local];
    }

    internal static bool Extra(string key) => key is "kok-before" or "cage" or "hall" or "cistern" or "rails" or "pier" or "local" or "valve";

    // Yol yerleşimlerinde hikâyeye ait özel adresler ve kişiler çoğaltılmaz.
    internal static Dictionary<SettlementDoor,string[]> Destinations(SettlementPlan plan,WorldLocation? location,RoomSite? site)
    {
        bool roadside=location!=null && !IsNamed(location);
        var groups=plan.Doors.ToDictionary(d=>d,_=>new List<string>());
        foreach (var door in plan.Doors)
        {
            foreach (string id in door.Actions)
            {
                if (Enum.TryParse<LocationService>(id,out var service))
                {
                    if (location?.Services.Contains(service)==true) groups[door].Add(id);
                }
                else if (!roadside && (Extra(id) || site?.Rooms.Any(r=>r.Id==id)==true)) groups[door].Add(id);
            }
        }
        if (roadside)
        {
            foreach(var service in location!.Services)
            {
                string key=service.ToString();
                if (groups.Values.Any(g=>g.Contains(key))) continue;
                groups.Values.MinBy(g=>g.Count)!.Add(key);
            }
            if (site!=null)
                foreach(var room in site.Rooms) groups.Values.MinBy(g=>g.Count)!.Add(room.Id);
        }
        return groups.ToDictionary(p=>p.Key,p=>p.Value.ToArray());
    }
}
