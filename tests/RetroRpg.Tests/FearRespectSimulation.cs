using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Üç oyuncu aynı yolu, aynı zarlarla ve gerçek oyun eylemleriyle dolaşır.
internal static class FearRespectSimulation
{
    internal const int Days=36;
    internal sealed record Result(string Style,GameSession Session,int MaxTownFear,int MaxTownRespect,int MaxOwnFear,int MaxOwnRespect,
        int Refusals,int LongestRefusal,int Aids,int Rivals,int RivalWins,int Fights,int EasiestShift,int Split,bool RepeatGain,
        int[] Fame,string[] Lines);

    private static readonly EnemyCatalog Enemies=EnemyCatalog.Load(Path.Combine("Content","definitions","enemies-v1.json"));

    private sealed class CycleDice : IDiceRoller
    {
        private static readonly int[] Faces=[12,7,18,4,15,10,20,3,14,9,17,1];
        private int _at;
        public int Roll(int sides)=>(Faces[_at++%Faces.Length]-1)%sides+1;
        public D20Roll RollD20(int bonus=0)=>new(Roll(20),bonus);
    }

    // Kıyı ve orta yol. Her yerleşime 18 günde bir dönülür.
    private static readonly string[] Route=["greenford","citadel","port","reeds","weir","salt","amber","aqueduct","windmill"];

    internal static Result Play(string style,GameSession s)
    {
        var w=s.Living;
        var dice=new CycleDice();
        var shop=new ShopService();
        s.Player.Gold=600;
        List<string> lines=[];
        int townFear=0,townRespect=0,ownFear=0,ownRespect=0,refusals=0,longest=0,aids=0,rivals=0,wins=0,shift=0,split=0,fights=0;
        int[] open=new int[2];
        bool gain=false;
        var start=Partnership.People.Keys.ToDictionary(x=>x,x=>w.Contest(x).Opponent);
        int Count()=>s.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:"));
        void Act(string town,bool kind)
        {
            var pair=Partnership.All.GetValueOrDefault(town);
            if(pair!=null && (w.AcceptPair(pair) || w.Status(pair.Id)=="active"))
            {
                if(kind)
                {
                    w.ResolvePair(pair,"peace",dice,out _);
                    if(w.Status(pair.Id)=="active")w.ResolvePair(pair,"pay",dice,out _);
                }
                else w.ResolvePair(pair,"threat",dice,out _);
            }
            if(kind)
            {
                if(town=="windmill")s.News.ResolveForge("chain");
                else { s.News.ListenLocal(town); s.News.DecideLocal(town,"both"); }
                if(pair!=null)w.RecordCraft(pair.A,false);
            }
            else
            {
                w.PressureDispute(town,true,dice);
                w.PressureDispute(town,false,dice);
                if(town=="citadel")w.RecordGuardThreat("quest-castle",LocationService.WarRoom,dice.Roll(20)>=11);
            }
            if(town=="greenford")
            {
                w.AcceptLedger();
                for(int i=0;i<3;i++)w.InspectLedger(i);
                if(kind)w.AskLedgerSignature(true,dice);
                else if(w.PressureLedger(dice) is { Passed:false })w.AskLedgerSignature(false,dice);
                w.SettleLedger(kind?"public":"private");
            }
        }
        for(int day=0;day<Days;day++)
        {
            string town=Route[day/2%Route.Length];
            bool kind=style=="yardımsever" || style=="karma" && day/2%2==0;
            s.PlaceAt(town=="greenford"?StoryCatalog.Greenford:w.Destination("living-pair-"+town)!.Value);
            s.AdvanceHours(12);
            Act(town,kind);
            // Haritadaki savaşın çağırdığı kayıt. Yerleşim çevresindeki her tehlikeli alan bir kez temizlenir.
            var road=s.Map.Tiles.Values.Where(x=>x.IsDangerous && !x.IsForcedCombat && x.Coordinate.DistanceTo(s.CurrentHex)<=2)
                .OrderBy(x=>x.Coordinate.Q).ThenBy(x=>x.Coordinate.R).FirstOrDefault();
            if(road!=null)
            {
                var foe=Enemies.PickEncounter(road.Biome,road.Coordinate.DistanceTo(default),Math.Abs(road.Coordinate.Q*31+road.Coordinate.R*17),s.Player.Level);
                w.RecordVictory(road.Coordinate,[foe],[]);
                w.RecordVictory(road.Coordinate,[foe],[]);
                s.ClearDanger(road.Coordinate);
                fights++;
            }
            // Aynı işi hemen yinelemek yeni olay yazmamalı.
            int before=Count();
            var held=w.TownStanding(town);
            if(kind)Act(town,true);
            if(w.TownStanding(town)!=held || kind && Count()!=before)gain=true;
            if(kind && w.AskAid(town,out _))aids++;
            if(w.RivalBattle(town) is { } fight){rivals++;bool won=dice.Roll(20)>=11;fight.Resolve(won);if(won)wins++;}
            string market=w.TradeLocation(town);
            var goods=ShopCatalog.Market.First(x=>x.Id=="lockpicks");
            if(w.TradeRefusal(market,goods.Id)!="")
            {
                refusals++;
                if(w.Purchase(shop,market,LocationService.Market,goods,out _) || !w.Purchase(shop,market,LocationService.Market,
                    ShopCatalog.Market.First(x=>x.Id=="ration"),out _))throw new InvalidOperationException("Kısıt "+town);
            }
            s.AdvanceHours(12);
            foreach(string t in Partnership.All.Keys.Append("greenford"))
            {
                var region=w.TownStanding(t);
                for(int i=0;i<2;i++)if(Math.Max(region.Fear,region.Respect)>=25+10*i)open[i]++;
                townFear=Math.Max(townFear,region.Fear);townRespect=Math.Max(townRespect,region.Respect);
                string why=w.TradeRefusal(w.TradeLocation(t),goods.Id);
                if(why!="")longest=Math.Max(longest,int.Parse(why[(why.IndexOf('.')+1)..].Trim().Split(' ')[0]));
            }
            foreach(var x in Partnership.People)
            {
                var own=w.PersonStanding(x.Key);
                ownFear=Math.Max(ownFear,own.Fear);ownRespect=Math.Max(ownRespect,own.Respect);
                shift=Math.Max(shift,start[x.Key]-w.Contest(x.Key).Opponent);
                if(own!=w.TownStanding(x.Value.Person.Settlement))split++;
            }
            if(day%6==5)
            {
                var all=Partnership.All.Keys.Append("greenford").Select(w.TownStanding).ToArray();
                lines.Add($"| {style} | {day+1} | {all.Average(x=>x.Fear):0.0} | {all.Max(x=>x.Fear)} | {all.Average(x=>x.Respect):0.0} | {all.Max(x=>x.Respect)} |");
            }
        }
        return new(style,s,townFear,townRespect,ownFear,ownRespect,refusals,longest,aids,rivals,wins,fights,shift,split,gain,open,[..lines]);
    }

    // Tek yerleşimden iki durakta varılamayan yerler.
    internal static string[] Unreachable(string origin)
    {
        HashSet<string> seen=[origin];
        for(int i=0;i<2;i++)
        {
            var edge=seen.ToArray();
            foreach(var leg in NewsCatalog.Routes.Values.Where(x=>x.Channel is not ("letter" or "official")))
            {
                if(edge.Contains(leg.A))seen.Add(leg.B);
                if(leg.BothWays && edge.Contains(leg.B))seen.Add(leg.A);
            }
        }
        return Partnership.All.Keys.Append("greenford").Except(seen).ToArray();
    }

    internal static IEnumerable<string> Report(Func<GameSession> create)
    {
        yield return "| Oyuncu | Gün | Bölge korkusu ort. | en çok | Bölge saygısı ort. | en çok |";
        yield return "| --- | --- | --- | --- | --- | --- |";
        var all=new[]{"yardımsever","zorba","karma"}.Select(x=>Play(x,create())).ToArray();
        foreach(string line in all.SelectMany(x=>x.Lines))yield return line;
        yield return "";
        yield return "| Oyuncu | Bölge korkusu en çok | Bölge saygısı en çok | Kişi korkusu en çok | Kişi saygısı en çok | Reddedilen alışveriş günü | En uzun kalan kısıt | Yardım | Meydan okuma / zafer | Yol savaşı | Ünün 25 / 35 olduğu yerleşim-gün | Tehdit eşiğinde en çok kolaylaşma |";
        yield return "| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |";
        foreach(var x in all)yield return $"| {x.Style} | {x.MaxTownFear} | {x.MaxTownRespect} | {x.MaxOwnFear} | {x.MaxOwnRespect} | {x.Refusals} | {x.LongestRefusal} saat | {x.Aids} | {x.Rivals} / {x.RivalWins} | {x.Fights} | {x.Fame[0]} / {x.Fame[1]} | {x.EasiestShift} |";
        // Konuşma ekranı bu görünümü yalnız seçenekler yenilenince ister.
        var s=all[0].Session;
        var npcs=Partnership.People.Keys.ToArray();
        foreach(string npc in npcs)s.Living.StandingOf(npc);
        var watch=System.Diagnostics.Stopwatch.StartNew();
        for(int i=0;i<25;i++)foreach(string npc in npcs)s.Living.StandingOf(npc);
        yield return "";
        yield return $"Kişi görünümü: {watch.Elapsed.TotalMilliseconds/25/npcs.Length:0.000} ms · {s.Flags.Count} bayrak, {s.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:"))} olay";
    }
}
