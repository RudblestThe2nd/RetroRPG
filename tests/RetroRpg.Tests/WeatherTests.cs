using System.Diagnostics;
using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 07 · takvim, bölge havası, geçici yollar ve havanın kamp, sakin, pazar ve savaştaki sınırlı etkisi.
internal static partial class Program
{
    static void WeatherTests()
    {
        const int Year=WorldWeather.YearDays*24, SeasonHours=WorldWeather.SeasonDays*24;
        var roads=RoadNetwork.World;
        var climates=Enum.GetValues<Climate>().Where(x=>x!=Climate.None).ToArray();
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static GameSession Fresh(int seed=7)
        {
            var s=PrologueDoneSession();
            s.Flags["social:seed"]=seed.ToString();
            return Reload(s);
        }
        // Haberleri ve görevleri yürütmeden yalnız saati ileri alır.
        static GameSession At(int hour,int seed=7,Action<GameSession>? setup=null)
        {
            var s=PrologueDoneSession();
            setup?.Invoke(s);
            s.Flags["social:seed"]=seed.ToString();
            s.Flags["world:day"]=(hour/24+1).ToString();
            s.Flags["world:hour"]=(hour%24).ToString();
            return GameSession.FromSaveData(JsonRoundTrip(Starting(s.ToSaveData(),"1")));
        }
        // Kaydın mevsim başlangıcını değiştirir. null, havadan önce yazılmış kayıttır.
        static GameSaveData Starting(GameSaveData save,string? day)
        {
            var flags=save.Flags.Where(x=>x.Key!="season:start").ToDictionary(x=>x.Key,x=>x.Value);
            if(day!=null)flags["season:start"]=day;
            return save with { Flags=flags };
        }
        // Dağ Geçidi ve Göz Kulesi yolunun açıldığı dönem.
        static GameSession Open(int hour=60)
        {
            var s=GateOpenSession();
            s.Flags["social:seed"]="7"; s.Flags["world:day"]=(hour/24+1).ToString(); s.Flags["world:hour"]=(hour%24).ToString();
            return GameSession.FromSaveData(JsonRoundTrip(Starting(s.ToSaveData(),"1")));
        }
        static string Text(GameSession s)=>JsonSerializer.Serialize(s.ToSaveData() with { SavedAt=default });
        static Func<Climate,int,Sky?> Only(Climate climate,Sky sky)=>(c,_)=>c==climate?sky:Sky.Clear;
        void Weathered(string name,Action test)=>Run("Hava · "+name,()=>
        {
            WorldWeather.Still=false;
            try { test(); } finally { WorldWeather.Still=true; }
        });
        int[] Nodes(RoadSection section)=>Enumerable.Range(0,roads.Count).Where(i=>roads.Section(i)==section).ToArray();
        // Kesimin iki yanındaki kavşaklar.
        int[] Ends(RoadSection section)=>Nodes(section).SelectMany(roads.Neighbors).Where(i=>roads.Section(i)!=section).Distinct().ToArray();
        void Put(GameSession s,int node) { s.PlaceAt(roads.Area(node,s.Map)); foreach(int id in roads.FindPath(s.RoadNode,node,s.Map).Skip(1))Assert(s.StepOnRoad(id),"Başlangıca yürünemedi"); }

        Weathered("dört mevsim, ay sonu ve yıl dönümü",()=>
        {
            string[] names=["İlkbahar","Yaz","Sonbahar","Kış"];
            for(int year=0;year<2;year++)
            for(int season=0;season<4;season++)
            {
                int first=year*Year+season*SeasonHours;
                var start=At(first); var last=At(first+SeasonHours-1);
                Assert(start.Weather.DateText==names[season]+" 1",$"İlk gün {first}: {start.Weather.DateText}");
                Assert(last.Weather.DateText==names[season]+" 14",$"Son gün {last.Weather.DateText}");
                last.AdvanceHours(1);
                Assert(last.Weather.DateText==names[(season+1)%4]+" 1" && last.Hour==0,"Son günden ilk güne geçiş: "+last.Weather.DateText);
            }
            Assert(new GameSession(Player("Gezgin")).Weather.DateText=="İlkbahar 1","Yeni oyun ilkbaharda başlamalı");
        });

        Weathered("havadan önce yazılmış kayıt yüklendiği gün ilkbaharda başlar, sonra korunur",()=>
        {
            var s=PrologueDoneSession();
            s.AdvanceHours(24*30+5);
            var save=s.ToSaveData();
            Assert(save.Flags["season:start"]=="1" && !s.Flags.ContainsKey("season:start"),"Mevsim başı yalnız kayda yazılmalı");
            var old=GameSession.FromSaveData(JsonRoundTrip(Starting(save,null)));
            Assert(old.Day==s.Day && old.Hour==s.Hour && old.Weather.DateText=="İlkbahar 1","Eski kayıt: "+old.Weather.DateText);
            Assert(climates.All(c=>old.Weather.In(c,old.TotalHours)==Sky.Clear),"Eski kayıt açık havada başlamalı");
            old.AdvanceHours(24*15);
            var again=Reload(old);
            Assert(again.Weather.DateText==old.Weather.DateText && old.Weather.DateText=="Yaz 2","Takvim kayıtla kaydı: "+old.Weather.DateText);
            foreach(string broken in new[]{"","x","-4","99999"})
                Assert(GameSession.FromSaveData(JsonRoundTrip(Starting(save,broken))).Weather.DateText=="İlkbahar 1","Bozuk değer: "+broken);
        });

        Weathered("aynı kayıt, bölge ve dilim hep aynı havayı verir, okumak kaydı değiştirmez",()=>
        {
            var a=Fresh(); var b=Fresh();
            string before=Text(a);
            int hours=Year+48;
            foreach(var c in climates)
            {
                var forward=Enumerable.Range(0,hours).Select(h=>a.Weather.In(c,h).Id).ToArray();
                var backward=Enumerable.Range(0,hours).Reverse().Select(h=>b.Weather.In(c,h).Id).Reverse().ToArray();
                Assert(forward.SequenceEqual(backward),"Okuma sırası sonucu değiştirdi: "+c);
                for(int h=0;h<hours;h+=WorldWeather.BlockHours)
                    Assert(forward.Skip(h).Take(WorldWeather.BlockHours).Distinct().Count()==1,$"{c} dilim içinde değişti: {h}");
            }
            Assert(Text(a)==before,"Havaya bakmak kaydı değiştirdi");
            Assert(climates.Any(c=>Enumerable.Range(24,Year-24).Any(h=>Fresh(8).Weather.In(c,h)!=a.Weather.In(c,h))),"Her kaydın havası aynı");
            // Tohumu henüz atılmamış kayıtta hava açıktır ve tohum atılmaz. Haber sistemi eski kaydı bundan tanır.
            var bare=PrologueDoneSession(); bare.Flags.Remove("social:seed");
            Assert(climates.All(c=>bare.Weather.In(c,500)==Sky.Clear) && !bare.Flags.ContainsKey("social:seed"),"Hava tohum attı");
        });

        Weathered("bölgeler karakterini korur, ağır hava en çok 12 saat sürer",()=>
        {
            var seen=climates.ToDictionary(c=>c,_=>new Dictionary<Season,HashSet<string>>());
            foreach(int seed in Enumerable.Range(1,25))
            {
                var w=Fresh(seed).Weather;
                foreach(var c in climates)
                {
                    int severe=0;
                    for(int h=0;h<Year;h++)
                    {
                        var sky=w.In(c,h);
                        if(h<24)Assert(sky==Sky.Clear,"İlk gün açık olmalı");
                        severe=sky.Severe?severe+1:0;
                        Assert(severe<=12,$"{c} ağır hava uzadı, tohum {seed}, saat {h}");
                        var season=w.SeasonAt(h);
                        if(!seen[c].TryGetValue(season,out var set))seen[c][season]=set=[];
                        set.Add(sky.Id);
                        if(sky==Sky.Heat)Assert(h%24 is >=12 and <18,"Sıcak dalgası öğle dışında");
                    }
                }
            }
            bool Has(Climate c,Season s,Sky sky)=>seen[c][s].Contains(sky.Id);
            Assert(Has(Climate.Plains,Season.Spring,Sky.Rain) && Has(Climate.Plains,Season.Spring,Sky.Mud),"Ovada yağmur ve çamur");
            Assert(Has(Climate.North,Season.Winter,Sky.Blizzard) && Has(Climate.Pines,Season.Winter,Sky.Blizzard) && !Has(Climate.North,Season.Summer,Sky.Blizzard),"Dağda tipi");
            Assert(seen[Climate.Desert].Values.All(x=>x.Contains("sandstorm")) && !seen[Climate.Desert].Values.Any(x=>x.Contains("snow")),"Çölde kum fırtınası, kar yok");
            Assert(Has(Climate.Coast,Season.Autumn,Sky.Gale) && Has(Climate.Coast,Season.Winter,Sky.Fog),"Kıyıda rüzgâr ve sis");
            Assert(climates.Where(c=>c!=Climate.Desert).All(c=>!seen[c].Values.Any(x=>x.Contains("sandstorm"))),"Kum fırtınası çöl dışında");
            Assert(climates.Where(c=>c is not (Climate.North or Climate.Pines)).All(c=>!seen[c].Values.Any(x=>x.Contains("blizzard"))),"Tipi dağ dışında");
        });

        Weathered("sınırlar sabit, yerleşim iklimi haritadaki yeriyle aynı",()=>
        {
            var s=Fresh();
            foreach(string town in new[]{"greenford","citadel","windmill","birch","weir","reeds","port","coral","bay","amber","salt","aqueduct","glacier","frost","ash","lantern","slate"})
            {
                var hex=town=="greenford"?StoryCatalog.Greenford:s.Living.TownAtForQa(town);
                Assert(WorldWeather.ClimateOf(town)==WorldWeather.ClimateOf(hex),$"{town}: {WorldWeather.ClimateOf(town)} ama haritada {WorldWeather.ClimateOf(hex)}");
            }
            foreach(var road in WorldWeather.Weak)
                Assert(Nodes(road.Section).All(i=>WorldWeather.ClimateOf(roads.Area(i,s.Map))==road.Climate),road.Section+" başka iklimde");
            Assert(WorldWeather.ClimateOf(HexMap.EyeTower)==Climate.None,"Kule mor bölgede, havası yok");
        });

        Weathered("tek uzun bekleme saat saat ilerlemeyle aynı",()=>
        {
            var one=Fresh(); var many=Reload(one);
            const int hours=24*17+5;
            one.AdvanceHours(hours);
            for(int i=0;i<hours;i++)many.AdvanceHours(1);
            Assert(Text(one)==Text(many),"Kayıtlar farklı");
            Assert(one.Map.Roads==many.Map.Roads && climates.All(c=>one.Weather.In(c,one.TotalHours)==many.Weather.In(c,many.TotalHours)),"Hava ya da yol farklı");
        });

        Weathered("haber varışını, görev günlüklerini ve saatleri değiştirmez",()=>
        {
            HashSet<string> Life()
            {
                var s=Fresh(11);
                s.AdvanceHours(24*20);
                return s.Flags.Select(x=>x.Key+"="+x.Value).ToHashSet();
            }
            var stormy=Life();
            WorldWeather.Still=true;
            stormy.SymmetricExceptWith(Life());
            Assert(stormy.Count==0,"Hava dünya bayraklarını değiştirdi: "+string.Join(" | ",stormy));
        });

        Weathered("geçici kesimler durak içermez, hepsi birden kapansa da her yere yol kalır",()=>
        {
            foreach(var road in WorldWeather.Weak)
            {
                var line=Nodes(road.Section);
                Assert(line.Length>=8 && Ends(road.Section).Length==2,$"{road.Section}: {line.Length} nokta, {Ends(road.Section).Length} uç");
                Assert(line.All(i=>roads.Neighbors(i).Count==2 && !roads.Names.ContainsKey(i)),road.Section+" durak ya da kavşak içeriyor");
            }
            // Dağ Geçidi ve kule yolu hikâyeyle açılır. Üç dönem de ayrı ayrı sınanır.
            foreach(var era in new Func<GameSession>[]{PrologueDoneSession,ChapterTwoSession,()=>GateOpenSession()})
            foreach(string ending in new[]{RootsQuest.Burn,RootsQuest.Boats,RootsQuest.Forget,""})
            foreach(string ash in new[]{"spill","victory",""})
            foreach(bool gate in new[]{true,false})
            {
                var s=era();
                if(ending!="")s.Story.SetFlag(RootsQuest.Ending,ending);
                if(ash!="")s.Story.SetFlag("ash:ending",ash);
                if(gate) { s.Flags["living:living-unclosed-pass:outcome"]="winter-depot"; s.Flags["living:living-unclosed-pass:finished"]=s.TotalHours.ToString(); }
                var open=roads.Places(s.Map).Where(id=>roads.FindPath(s.RoadNode,id,s.Map).Count>0 || id==s.RoadNode).ToArray();
                s.Weather.Script=(c,_)=>WorldWeather.Weak.FirstOrDefault(x=>x.Climate==c)?.Closing;
                Assert(WorldWeather.Weak.All(x=>s.Map.Roads.IsClosed(x.Section)),"Kesimler kapanmadı");
                foreach(int id in open)
                    Assert(id==s.RoadNode || roads.FindPath(s.RoadNode,id,s.Map).Count>0,$"{roads.Name(id,s.Map)} ulaşılmaz: {ending}/{ash}/{gate}");
                // Hava kalıcı engeli kaldırmaz.
                s.Weather.Script=(_,_)=>Sky.Clear;
                Assert(s.Map.Roads.IsClosed(RoadSection.RootForest)==(ending==RootsQuest.Burn) && s.Map.Roads.IsClosed(RoadSection.AshRoad)==(ash=="spill"),"Kalıcı engel havayla değişti");
            }
        });

        Weathered("tipide başka yol önerir, nedenini ve bekleme süresini söyler",()=>
        {
            foreach(var road in WorldWeather.Weak)
            {
                var ends=Ends(road.Section);
                var s=Open();
                s.Weather.Script=(_,_)=>Sky.Clear;
                Put(s,ends[0]);
                var calm=RoutePlanner.Plan(s,ends[1]);
                Assert(calm.Closure is null && calm.Route.Any(i=>roads.Section(i)==road.Section) && !calm.Rough,road.Section+" açık havada kullanılmıyor");
                int start=s.TotalHours;
                s.Weather.Script=(c,h)=>c==road.Climate && h<start+5?road.Closing:Sky.Clear;
                var plan=RoutePlanner.Plan(s,ends[1]);
                Assert(plan.Route.Count>0 && !plan.Route.Any(i=>roads.Section(i)==road.Section),road.Section+" kapalıyken geçildi");
                Assert(plan.Closure is { Permanent:false } c && c.Reason.StartsWith(road.Reason) && plan.Rough,"Neden yok: "+plan.Closure?.Reason);
                Assert(5+calm.Hours<plan.Hours?plan.Wait==5 && plan.WaitTotal==5+calm.Hours:plan.Wait==0,$"{road.Section} bekleme {plan.Wait}/{plan.WaitTotal}, dolanma {plan.Hours}");
                // Kesimin kendisi hedefse tek seçenek beklemektir.
                var shut=RoutePlanner.Plan(s,Nodes(road.Section)[3]);
                Assert(shut.Route.Count==0 && shut.Wait==5 && shut.Closure is not null,"Kapalı hedefte bekleme yok");
                s.AdvanceHours(5);
                Assert(RoutePlanner.Plan(s,ends[1]).Route.Any(i=>roads.Section(i)==road.Section),road.Section+" hava dinince açılmadı");
            }
        });

        Weathered("yürürken kapanan yolda son güvenli noktada durulur, içeride kalan çıkabilir",()=>
        {
            foreach(var road in WorldWeather.Weak)
            {
                var ends=Ends(road.Section); var line=Nodes(road.Section);
                var s=Open(); s.Weather.Script=(_,_)=>Sky.Clear;
                Put(s,ends[0]);
                var route=RoutePlanner.Plan(s,ends[1]).Route;
                s.Weather.Script=Only(road.Climate,road.Closing);
                Assert(!s.StepOnRoad(route[1]) && s.RoadNode==ends[0],road.Section+" kapalı kesime girildi");
                s.Weather.Script=(_,_)=>Sky.Clear;
                foreach(int id in route.Skip(1).Take(4))Assert(s.StepOnRoad(id),"Kesime girilemedi");
                int inside=s.RoadNode;
                Assert(line.Contains(inside),"Oyuncu kesimde değil");
                s.Weather.Script=Only(road.Climate,road.Closing);
                // Kayıt kapalı kesimde açılır, oyuncu yerinde kalır. Yüklenen kayıt kendi havasını okur, yol durumu burada elle kurulur.
                Assert(roads.Resolve(roads.Key(inside),s.CurrentHex,s.Map)==inside,road.Section+" kayıt yerini değiştirdi");
                foreach(int end in ends)
                {
                    var way=roads.FindPath(inside,end,s.Map);
                    Assert(way.Count>0 && way.Zip(way.Skip(1)).All(x=>roads.CanStep(x.First,x.Second,s.Map)),road.Section+" içinden çıkılamıyor");
                }
            }
        });

        Weathered("rota önizlemesi yürünen süreyle aynı, araya kayıt girse de",()=>
        {
            var stops=roads.Names.Keys.Order().ToArray();
            int slowed=0,detours=0;
            for(int trip=0;trip<36;trip++)
            {
                var s=trip%2==0?At(trip*37%Year+24,trip+1):Open(trip*61%Year+24);
                if(trip%3==0)s.Player.Injuries.Hurt(BodyPart.Leg,trip%2==0,"x");
                int target=stops[trip*7%stops.Length];
                if(target==s.RoadNode || roads.Blocked(target,s.Map))continue;
                var plan=RoutePlanner.Plan(s,target);
                Assert(plan.Hours==s.RouteHours(plan.Route) && plan.Hours>=plan.AirHours+plan.LimpHours,"Süre parçaları tutmuyor");
                int start=s.TotalHours,half=plan.Route.Count/2;
                for(int i=1;i<plan.Route.Count;i++)
                {
                    Assert(s.StepOnRoad(plan.Route[i]),$"Yol {trip} yürürken kapandı: {roads.Section(plan.Route[i])}, saat {s.TotalHours-start}");
                    if(i!=half)continue;
                    int left=RoutePlanner.Plan(s,target).Hours;
                    s=Reload(s);
                    Assert(RoutePlanner.Plan(s,target).Hours==left,"Kayıt kalan süreyi değiştirdi");
                }
                Assert(s.TotalHours-start==plan.Hours,$"Yol {trip}: önizleme {plan.Hours}, yürüyüş {s.TotalHours-start}");
                if(plan.AirHours>0)slowed++;
                if(plan.Closure is not null)detours++;
            }
            Assert(slowed>5,"Hava hiçbir yolu uzatmadı: "+slowed);
            // Yeni oyunun ilk yolculuğu: tohum henüz yokken yapılan önizleme de tutar.
            var first=PrologueDoneSession(); first.Flags.Remove("social:seed");
            var trail=RoutePlanner.Plan(first,roads.Stop(first.Living.TownAtForQa("port")));
            int from=first.TotalHours;
            foreach(int id in trail.Route.Skip(1))Assert(first.StepOnRoad(id),"İlk yolculuk kesildi");
            Assert(first.TotalHours-from==trail.Hours,$"İlk yolculuk: önizleme {trail.Hours}, yürüyüş {first.TotalHours-from}");
        });

        Weathered("buz geçidi yalnız kışın açılır, erirken kayıt güvenli kıyıya alınır",()=>
        {
            int winter=3*SeasonHours,open=winter+(WorldWeather.FreezeDay-1)*24,close=winter+SeasonHours-WorldWeather.ThawHours;
            var line=roads.Route(RoadSection.FrozenFall);
            int a=line[0],b=line[^1],middle=line[line.Count/2];
            foreach(var (hour,expected) in new[]{(0,false),(winter-1,false),(winter,false),(open-1,false),(open,true),(close-1,true),(close,false),(winter+SeasonHours,false)})
                Assert(At(hour).Map.Roads.IsClosed(RoadSection.FrozenFall)!=expected,"Buz saati "+(hour-winter));
            var s=At(open+10); s.Weather.Script=(_,_)=>Sky.Clear; Put(s,a);
            var plan=RoutePlanner.Plan(s,b);
            Assert(plan.Route.Any(roads.OnIce) && plan.Hours<=5,"Buz geçidi kısaltmıyor: "+plan.Hours);
            foreach(int id in line.Skip(1).Take(line.Count/2))Assert(s.StepOnRoad(id),"Buza adım");
            Assert(roads.OnIce(s.RoadNode) && s.Camp.OnIce,"Oyuncu buzda değil");
            // Erime anı: üstündeki oyuncu iki kıyıya da çıkabilir. Kayıt yüklenince en yakın kıyıdadır.
            s.AdvanceHours(close-s.TotalHours);
            Assert(s.Map.Roads.IsClosed(RoadSection.FrozenFall) && roads.FindPath(s.RoadNode,a,s.Map).Count>0 && roads.FindPath(s.RoadNode,b,s.Map).Count>0,"Eriyen buzda kalındı");
            var back=Reload(s);
            Assert(!roads.OnIce(back.RoadNode) && !roads.Blocked(back.RoadNode,back.Map) && (roads[back.RoadNode]-roads[middle]).Length()<70,"Kayıt kıyıya alınmadı");
            Assert(roads.FindPath(back.RoadNode,roads.Stop(StoryCatalog.Greenford),back.Map).Count>0,"Kıyıdan dönüş yok");
            // Varış erime saatinden sonraysa buz planlanmaz.
            var late=At(close-2); late.Weather.Script=(_,_)=>Sky.Clear; Put(late,roads.Stop(late.Living.TownAtForQa("glacier")));
            if(late.TotalHours<close) { var way=RoutePlanner.Plan(late,b); Assert(way.Route.Count>0 && !session_ice(late,way),"İnce buza geç kalındı"); }
            bool session_ice(GameSession x,TravelPlan p)=>x.Walk(p.Route,x.TotalHours).Any(n=>roads.OnIce(n.Node) && !x.Weather.IceHolds(n.Hour));
        });

        Weathered("kış ne kuleyi ne hikâye kapısını ne lavı açar",()=>
        {
            HashSet<int> Shut(int hour,Action<GameSession>? setup=null)
            {
                var s=At(hour,7,setup);
                return Enumerable.Range(0,roads.Count).Where(i=>roads.Section(i)==RoadSection.None || roads.Section(i)<=RoadSection.VeyraRoad).Where(i=>roads.Blocked(i,s.Map)).ToHashSet();
            }
            void Spill(GameSession s)=>s.Story.SetFlag("ash:ending","spill");
            foreach(var setup in new Action<GameSession>?[]{null,Spill})
            {
                var spring=Shut(12,setup);
                foreach(int season in new[]{1,2,3})
                    Assert(Shut(season*SeasonHours+24*6,setup).SetEquals(spring),"Mevsim hikâye yolunu değiştirdi: "+season);
            }
            int tower=roads.Stop(HexMap.EyeTower);
            foreach(int season in new[]{0,1,2,3})
            {
                int hour=season*SeasonHours+24*6;
                Assert(RoutePlanner.Plan(At(hour),tower).Route.Count==0,"Kapalı kuleye rota çıktı");
                var s=GateOpenSession(); s.Flags["world:day"]=(hour/24+1).ToString(); s=Reload(s);
                Assert(!roads.Blocked(tower,s.Map) && RoutePlanner.Plan(s,tower).Route.Count>0,"Açılmış kapı kapandı: "+season);
            }
        });

        Weathered("yanan ormanda yağmur kapalı yolu onarmaz",()=>
        {
            var s=PrologueDoneSession(); s.Story.SetFlag(RootsQuest.Ending,RootsQuest.Burn);
            s.Weather.Script=Only(Climate.Wetland,Sky.Rain);
            Assert(s.World.ForestBurned && s.Map.Roads.IsClosed(RoadSection.RootForest) && s.World.Closure(RoadSection.RootForest) is { Permanent:true },"Yanık yol açıldı");
            Assert(!s.Map.Roads.IsClosed(RoadSection.MarshFalls),"Yağmur sağanak sayıldı");
            s.Weather.Script=Only(Climate.Wetland,Sky.Downpour);
            Assert(s.Map.Roads.IsClosed(RoadSection.RootForest) && s.World.Closure(RoadSection.MarshFalls) is { Permanent:false },"Geçici ve kalıcı neden karıştı");
        });

        Weathered("kamp soğukta ateş ister, ateş her havada yanabilir",()=>
        {
            foreach(var sky in Sky.All)
            {
                var s=Fresh(); s.Weather.Script=(_,_)=>sky;
                s.PlaceAt(s.Map.Tiles.Values.Where(t=>t.Biome==Biome.Plains && t.Region==null && !t.IsForcedCombat && WorldLocationCatalog.FindAt(t)==null).OrderBy(t=>t.Coordinate.Q).ThenBy(t=>t.Coordinate.R).First().Coordinate);
                Assert(s.Camp.Freezing==sky.Cold,sky.Name+" soğuğu");
                Assert(s.Camp.FireCheck is null==(sky.Fire==0) && s.Camp.FireCheck is not { Minimum: >17 },$"{sky.Name} ateşi {s.Camp.FireCheck?.Minimum}+");
                Assert((s.Camp.AirNote!="")==(sky.Fire>0 || sky.Cold || sky==Sky.Fog),sky.Name+" kamp notu");
                foreach(string fire in new[]{"","small","big"})
                {
                    if(fire!="")s.Camp.Fire(fire,new FixedDiceRoller(20));
                    var o=s.Camp.Odds("sleep");
                    Assert(o.Law+o.Beast+o.Outlaw+o.Visitor+o.Nightmare<=80,$"{sky.Name} gece olasılığı");
                    if(fire!="")Assert(!s.Camp.Freezing,"Ateş başında donuyor");
                }
            }
            // Uykuya dalarken soğuktu, gece yarısı dindi. Söylenen dinlenme değişmez.
            var night=Fresh();
            night.PlaceAt(night.Map.Tiles.Values.First(t=>t.Biome==Biome.Plains && t.Region==null && !t.IsForcedCombat && WorldLocationCatalog.FindAt(t)==null).Coordinate);
            int from=night.TotalHours;
            night.Weather.Script=(_,h)=>h<=from+1?Sky.Blizzard:Sky.Clear;
            Assert(night.Camp.RestText("sleep").Contains("yarısı"),"Soğuk uyku söylenmedi");
            night.Camp.Sleep("sleep");
            if(night.Camp.Night is { } n)Assert(n.Cold==true && night.Camp.Freezing,"Gecenin soğuğu unutuldu");
        });

        Weathered("ağır havada sakinler sığınır, tezgâhlar ve görev yerleri açık kalır",()=>
        {
            int moved=0;
            foreach(var sky in new[]{Sky.Clear,Sky.Rain,Sky.Downpour,Sky.Blizzard,Sky.Gale,Sky.Sandstorm})
            for(int hour=0;hour<24;hour++)
            {
                var calm=At(hour+48); calm.Weather.Script=(_,_)=>Sky.Clear;
                var s=At(hour+48); s.Weather.Script=(_,_)=>sky;
                foreach(var data in ResidentData.All.Where(x=>x.Person.Settlement!="greenford"))
                {
                    var was=data.Now(calm); var now=data.Now(s);
                    if(was.Place==now.Place)continue;
                    moved++;
                    Assert(sky.Severe && was.Place is "square" or "pier" && now.Place=="inn",$"{data.Person.NpcId} {sky.Name}: {was.Place} -> {now.Place}");
                    Assert(data.Schedule.Plans.SelectMany(x=>x.Slots).Any(x=>x.Place=="inn"),data.Person.NpcId+" olmayan hana gitti");
                }
            }
            Assert(moved>0,"Kimse sığınmadı");
        });

        Weathered("fiyatlar yalnız yiyecekte ve sınırlı oynar, görev ölçüsü değişmez",()=>
        {
            string[] towns=["greenford","citadel","windmill","birch","weir","reeds","port","coral","bay","amber","salt","aqueduct","glacier","frost","ash","lantern","slate"];
            var ration=ShopCatalog.Market.First(x=>x.Id=="ration");
            foreach(string town in towns)
            {
                var prices=new List<int>();
                foreach(int season in new[]{0,1,2,3})
                {
                    var s=At(season*SeasonHours+30);
                    int shift=s.Weather.PriceShift(town,"food");
                    Assert(shift is >=-25 and <=30 && s.Weather.PriceShift(town,"weapons")==0,"Fiyat sınırı "+town);
                    Assert((s.Weather.PriceNote(town,"food")!="")==(shift!=0),"Açıklama yok "+town);
                    if(season<2)Assert(shift==0,"İlkbahar ve yaz etkisiz olmalı");
                    if(season==2)Assert(shift==(WorldWeather.ClimateOf(town) is Climate.Plains or Climate.Wetland?-25:0),"Hasat "+town);
                    if(season==3)Assert(shift>0,"Kış "+town);
                    prices.Add(s.Living.Price(town,LocationService.Market,ration));
                }
                Assert(prices.All(p=>p>0) && prices[3]>=prices[0] && prices[2]<=prices[0],town+": "+string.Join("/",prices));
            }
            var spring=At(30); var autumn=At(2*SeasonHours+30);
            Assert(autumn.Living.Stock("greenford","ration")==spring.Living.Stock("greenford","ration")+3,"Hasat stoğu");
        });

        Weathered("savaşta gereken zar önizlemesi ile vuruş aynı, göz yarasıyla toplanmaz",()=>
        {
            static EnemyNpc Foe(int ac=12)=>new("Nöbetçi","enemy.test",200,ac,ClassCatalog.Find("fighter"),0) { Weapon=new Weapon("natural-attack","Doğal Saldırı",0,0,8) };
            static void Hold(PlayerCharacter p,string id)
            {
                if(p.EquippedWeapon is { } old)p.Equipment.Unequip(old);
                var w=(Weapon)ShopCatalog.Blacksmith.First(x=>x.Id==id).CreateItem(); p.Inventory.Add(w); p.Equipment.Equip(w,w.Slot);
            }
            foreach(var sky in Sky.All)
            foreach(string weapon in new[]{"light-crossbow","greatsword"})
            foreach(bool hurt in new[]{false,true})
            {
                var p=Fresh().Player; Hold(p,weapon);
                if(hurt)p.Injuries.Hurt(BodyPart.Eye,false,"x");
                bool ranged=weapon=="light-crossbow";
                var arts=new BattleArts(p,new CombatService(new FixedDiceRoller(10,4)));
                var calm=new BattleSpot(); var spot=calm with { Air=sky };
                var move=new AttackMove("Normal",0,p.DamageDie,0);
                int toll=arts.AirToll(spot,ranged),needed=arts.Preview(move,Foe(),spot).Needed;
                Assert(needed-arts.Preview(move,Foe(),calm).Needed==toll,$"{sky.Name} {weapon}: gereken zar");
                Assert(toll==(ranged?Math.Max(0,sky.Ranged-(hurt?p.Injuries.Ranged:0)):sky.Melee),$"{sky.Name} {weapon} toplandı");
                // Zar tam gerektiği kadar gelince vurur, bir eksik gelince ıskalar.
                bool Hits(int raw)=>new BattleArts(p,new CombatService(new FixedDiceRoller(raw,4))).Strike(move,Foe(),spot)?.Roll.IsHit==true;
                Assert(needed is >2 and <20 && Hits(needed) && !Hits(needed-1),$"{sky.Name} {weapon}: {needed}+ tutmadı");
            }
            // Aynı hava düşmanı da bağlar.
            foreach(var sky in Sky.All)
            foreach(bool ranged in new[]{false,true})
            {
                var p=Fresh().Player; var foe=Foe();
                int bonus(int toll)=>EnemyTurns.Strike(foe,p,new EnemyAction("SALDIRI"),new CombatService(new FixedDiceRoller(10,3)),toll).Roll.Bonus;
                Assert(bonus(0)-bonus(sky.Toll(ranged))==(ranged?sky.Ranged:sky.Melee),sky.Name+" düşman");
            }
            // Yer altı ve mor bölge savaşları havasızdır.
            var world=Fresh(); world.Weather.Script=(_,_)=>Sky.Blizzard;
            foreach(var tile in world.Map.Tiles.Values)
                Assert((world.Weather.Over(tile)==Sky.Clear)==(tile.Biome is Biome.Underground or Biome.Corrupted || WorldWeather.ClimateOf(tile.Coordinate)==Climate.None),tile.Coordinate+" "+tile.Biome);
        });

        Weathered("süreli görev havada kaybedilen saati geri alır, yalnız hava yüzünden kaçmaz",()=>
        {
            // Kuralın izin verdiği en sık fırtına: 12 saat ağır, 6 saat yağışlı, hiç açılmadan.
            static Sky? Worst(Climate c,int h)=>WorldWeather.Weak.FirstOrDefault(x=>x.Climate==c) is not { } road?Sky.Ash:h%18<12?road.Closing:Sky.Rain;
            var atlas=Open(); // Deneme kataloğunda köylerin yeri yok.
            GameSession Run(Func<Climate,int,Sky?> sky,bool wait,out int left)
            {
                var s=Local(); s.Flags["social:seed"]="7";
                s.Weather.Script=(_,_)=>Sky.Clear;
                AcceptFish(s);
                s.PlaceAt(atlas.Living.TownAtForQa("reeds"));
                s.Weather.Script=sky;
                foreach(string town in new[]{"salt","reeds"})
                {
                    int target=roads.Stop(atlas.Living.TownAtForQa(town),s.Map);
                    while(s.RoadNode!=target)
                    {
                        var plan=RoutePlanner.Plan(s,target);
                        if(wait && plan.Wait>0) { s.WaitForRoad(plan); continue; }
                        s.SetOut(plan);
                        foreach(int id in plan.Route.Skip(1))if(!s.StepOnRoad(id))break;
                    }
                }
                left=s.Living.Remaining(Fish);
                return s;
            }
            var calm=Run((_,_)=>Sky.Clear,false,out int free);
            foreach(bool wait in new[]{false,true})
            {
                var storm=Run(Worst,wait,out int left);
                Assert(storm.TotalHours>calm.TotalHours+20,"Fırtına yolu uzatmadı");
                Assert(left>=free && storm.Living.Status(Fish)=="active",$"Hava görevin süresini yedi: açık havada {free}, fırtınada {left}");
                var again=Local(storm);
                Assert(again.Living.Remaining(Fish)==left,"Geri verilen süre kayıtta kayboldu");
                storm.AdvanceHours(left);
                Assert(storm.Living.Outcome(Fish)=="expired","Süre sonunda görev bitmeli");
            }
            // Bütün süreli görevlerin yolu: hava payı düşülünce açık havadaki süreyle aynı.
            var worst=Open(); worst.Weather.Script=Worst;
            var clear=Open(); clear.Weather.Script=(_,_)=>Sky.Clear;
            int legs=0;
            foreach(var q in LivingCatalog.Default.Quests.Values.Where(x=>x.At("timing").Num("minOfferHours")>0))
            {
                // Uzak görev yerine bağlı olduğu köyden sabit sürede gidilir, hava işlemez.
                string[] stops=[q.Str("settlementKey"),.. q.List("stages").Select(x=>x.Str("placeId")).Select(x=>LivingCatalog.Default.Places.TryGetValue(x,out var remote)?remote.Str("anchorSettlementKey"):x)];
                foreach(var (from,to) in stops.Zip(stops.Skip(1)).Where(x=>x.First!=x.Second).Distinct())
                {
                    foreach(var s in new[]{worst,clear})s.PlaceAt(s.Living.TownAtForQa(from));
                    int target=roads.Stop(worst.Living.TownAtForQa(to),worst.Map);
                    var plan=RoutePlanner.Plan(worst,target); var direct=RoutePlanner.Plan(clear,target);
                    Assert(plan.Route.Count>0 && plan.Hours-plan.AirHours-plan.Around<=direct.Hours,$"{q.Id()} {from}-{to}: {plan.Hours}-{plan.AirHours}-{plan.Around}, açık {direct.Hours}");
                    legs++;
                }
            }
            Assert(legs>=15,"Süreli görev yolları okunamadı: "+legs);
        });

        Weathered("bir tam yıl boyunca her adlandırılmış yere her saat yol var",()=>
        {
            // Yol durumu yalnız kapalı kesimlere bağlıdır. Aynı durum bir kez ölçülür.
            var known=new HashSet<(RoadState,int)>();
            var names=roads.Names.Keys.ToArray();
            int[]? always=null;
            foreach(int seed in new[]{3,19})
            {
                var s=Open(); s.Flags["social:seed"]=seed.ToString(); s=Reload(s);
                for(int hour=0;hour<Year;hour+=6)
                {
                    // Yalnız saati değiştirir. Takvim ve hava bu iki bayraktan okunur.
                    s.Flags["world:day"]=(hour/24+1).ToString(); s.Flags["world:hour"]=(hour%24).ToString();
                    if(!known.Add((s.Map.Roads,0)))continue;
                    var reach=names.Where(id=>id==s.RoadNode || roads.FindPath(s.RoadNode,id,s.Map).Count>0).ToArray();
                    always??=reach;
                    Assert(reach.SequenceEqual(always),$"Tohum {seed}, saat {hour}: ulaşılan yerler değişti");
                }
            }
            Assert(known.Count>5,"Yollar yıl boyunca değişmedi: "+known.Count);
        });

        Weathered("uzak bölgelerin hesabı hızlı",()=>
        {
            var s=Fresh(5);
            foreach(var c in climates)s.Weather.In(c,40);
            var clock=Stopwatch.StartNew();
            foreach(var c in climates)for(int h=0;h<Year;h++)s.Weather.In(c,h);
            double year=clock.Elapsed.TotalMilliseconds;
            clock.Restart();
            for(int i=0;i<20000;i++)_=s.Map.Roads;
            double state=clock.Elapsed.TotalMilliseconds/20000*1000;
            clock.Restart();
            foreach(int id in roads.Names.Keys.Take(10))RoutePlanner.Plan(s,id);
            double plan=clock.Elapsed.TotalMilliseconds/10;
            Console.WriteLine($"     yedi bölge bir yıl {year:0.0} ms · yol durumu {state:0.00} µs · rota planı {plan:0} ms");
            Assert(year<400 && state<100 && plan<400,"Hava hesabı yavaş");
        });
    }
}
