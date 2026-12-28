using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// --weather-sim: 40 ayrı dünyanın birer tam yılı. Havanın payı, kapanan yollar ve gerçek yolculuklara eklenen süre.
internal static class WeatherReport
{
    private const int Worlds=40, Year=WorldWeather.YearDays*24;

    internal static string[] Lines(Func<GameSession> open)
    {
        WorldWeather.Still=false;
        var lines=new List<string>();
        var climates=Enum.GetValues<Climate>().Where(x=>x!=Climate.None).ToArray();
        GameSession World(int seed) { var s=open(); s.Flags["social:seed"]=seed.ToString(); return s; }
        static void At(GameSession s,int hour) { s.Flags["world:day"]=(hour/24+1).ToString(); s.Flags["world:hour"]=(hour%24).ToString(); }

        var map=open().Map;
        lines.Add("Biyom ve iklim (hücre sayısı)");
        foreach(var biome in map.Tiles.Values.GroupBy(t=>t.Biome).OrderBy(x=>x.Key))
            lines.Add($"  {biome.Key,-12}"+string.Join(", ",biome.GroupBy(t=>WorldWeather.ClimateOf(t.Coordinate)).OrderByDescending(x=>x.Count()).Select(x=>$"{x.Key} {x.Count()}")));

        var hours=new Dictionary<(Climate,Season,string),int>();
        var closed=new Dictionary<(RoadSection,Season),int>();
        int longest=0;
        foreach(int seed in Enumerable.Range(1,Worlds))
        {
            var w=World(seed).Weather;
            foreach(var c in climates)
            {
                int run=0;
                for(int h=0;h<Year;h++)
                {
                    var sky=w.In(c,h); var season=w.SeasonAt(h);
                    hours[(c,season,sky.Name)]=hours.GetValueOrDefault((c,season,sky.Name))+1;
                    run=sky.Severe?run+1:0; longest=Math.Max(longest,run);
                    if(WorldWeather.Weak.FirstOrDefault(x=>x.Climate==c) is { } road && w.Closes(road.Section,h))
                        closed[(road.Section,season)]=closed.GetValueOrDefault((road.Section,season))+1;
                }
            }
        }
        double share=100.0/(Worlds*WorldWeather.SeasonDays*24);
        lines.Add(""); lines.Add("Havanın saat payı, yüzde (mevsim başına 14 gün)");
        foreach(var c in climates)
        foreach(var season in Enum.GetValues<Season>())
            lines.Add($"  {WorldWeather.Name(c),-15}{WorldWeather.Name(season),-10}"+string.Join(", ",Sky.All.Select(x=>(x.Name,Value:hours.GetValueOrDefault((c,season,x.Name))*share)).Where(x=>x.Value>=.5).Select(x=>$"{x.Name} {x.Value:0}")));
        lines.Add(""); lines.Add("Kapalı kalma, mevsim başına ortalama saat (336 saatte)");
        foreach(var road in WorldWeather.Weak)
            lines.Add($"  {road.Section,-12}"+string.Join(", ",Enum.GetValues<Season>().Select(x=>$"{WorldWeather.Name(x)} {closed.GetValueOrDefault((road.Section,x))/(double)Worlds:0.0}")));
        lines.Add($"  Kesintisiz en uzun ağır hava: {longest} saat");

        // Bütün adlandırılmış yerler arasında gerçek rota planları.
        var roads=RoadNetwork.World;
        lines.Add(""); lines.Add("Yolculuk planı (32 yer arasında, mevsim başına 60 yolculuk)");
        foreach(var season in Enum.GetValues<Season>())
        {
            int calm=0,real=0,detours=0,waits=0,lost=0,worst=0;
            for(int i=0;i<60;i++)
            {
                var s=World(i%Worlds+1);
                int[] places=roads.Places(s.Map).Order().ToArray();
                int hour=(int)season*WorldWeather.SeasonDays*24+(i*67+24)%(WorldWeather.SeasonDays*24-24);
                At(s,hour);
                s.PlaceAt(roads.Area(places[i*5%places.Length],s.Map));
                int target=places[(i*11+3)%places.Length];
                if(target==s.RoadNode || roads.Blocked(target,s.Map))continue;
                var plan=RoutePlanner.Plan(s,target);
                WorldWeather.Still=true; var free=RoutePlanner.Plan(s,target); WorldWeather.Still=false;
                if(plan.Route.Count==0) { if(free.Route.Count>0)lost++; continue; }
                calm+=free.Hours; real+=plan.Hours; worst=Math.Max(worst,plan.Hours-free.Hours);
                if(plan.Closure is not null)detours++;
                if(plan.Wait>0)waits++;
            }
            lines.Add($"  {WorldWeather.Name(season),-10}açık havada {calm} saat, havayla {real} saat (%{100.0*(real-calm)/calm:+0;-0;0}), en çok +{worst} saat, dolanan {detours}, beklemesi önerilen {waits}, ulaşılamayan {lost}");
        }
        WorldWeather.Still=true;
        return [.. lines];
    }
}
