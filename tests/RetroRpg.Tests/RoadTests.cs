using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Yol karşılaşmaları: sayı sınırı, ara, sakin çevre, kayıt ve zarın sonucu.
internal static partial class Program
{
    static void RoadTests()
    {
        Run("Yol karşılaşması · 406 yolda sınır, ara, sakin çevre ve ortalama",()=>
        {
            var roads=RoadNetwork.World;
            var trips=RoadReport.Trips(PrologueDoneSession,12,(s,plan,met)=>
            {
                Assert(met.Count<=(plan.Hours<RoadEncounters.ShortTrip?1:2),"Yolculukta çok karşılaşma: "+met.Count);
                for(int i=1;i<met.Count;i++)Assert(met[i].Hour-met[i-1].Hour>=RoadEncounters.Gap,"Ara kısa");
                // Kuraldan ayrı ölçü: iki altıgen yatayda 96 pikseldir. Altıgen sınırındaki noktalar da bunun dışında kalmalı.
                foreach(var (node,_) in met)
                    Assert(roads.Places(s.Map).All(p=>System.Numerics.Vector2.Distance(roads[p],roads[node])>=96),"Durağın dibinde karşılaşma");
            });
            Assert(trips.Count>=400,"Yol sayısı "+trips.Count);
            var far=trips.Where(x=>x.Hours>=RoadEncounters.ShortTrip).Average(x=>x.New);
            Assert(far is >.7 and <1.4,$"Uzun yol ortalaması {far:0.00}");
            Assert(trips.Where(x=>x.Hours<RoadEncounters.ShortTrip).Average(x=>x.Calm)>.6,"Kısa yollar sakin değil");
        });
        Run("Yol karşılaşması · iptal, kayıt ve yeniden başlatma yeni zar vermez",()=>
        {
            var s=PrologueDoneSession();
            s.Flags["social:seed"]="7";
            var plan=RoutePlanner.Plan(s,RoadNetwork.World.Stop(WorldLocationCatalog.GoldPort));
            s.Road.SetOut(plan);
            int met=0,area=0;
            foreach(int node in plan.Route.Skip(1))
            {
                var before=s.CurrentHex;
                Assert(s.StepOnRoad(node),"Yol kapandı");
                if(s.CurrentHex==before)continue;
                area++;
                var copy=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                copy.Road.SetOut(plan);
                var first=s.Road.Enter(node,false);
                Assert(copy.Road.Enter(node,false)==first && copy.Road.Roll().RawValue==s.Road.Roll().RawValue,"Yüklenen oyun başka zar attı");
                if(first==RoadMeeting.None)continue;
                met++;
                var again=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                again.Road.SetOut(plan);
                Assert(again.Road.Met==met && again.Road.Enter(node,false)==RoadMeeting.None,"Aynı yerde ikinci karşılaşma");
            }
            Assert(area>10,"Yol kısa");
            s.Road.Arrive();
            Assert(s.Road.Met==0,"Varınca sayaç kapanmadı");
        });
        Run("Yol karşılaşması · doğal 1, zorluk ve doğal 20, bölünen yolculuk",()=>
        {
            RoadOutcome At(int raw,int bonus)=>RoadEncounters.Outcome(new D20Roll(raw,bonus));
            Assert(At(1,20)==RoadOutcome.Caught && At(9,0)==RoadOutcome.Caught && At(10,0)==RoadOutcome.Avoided && At(7,3)==RoadOutcome.Avoided &&
                At(12,-3)==RoadOutcome.Caught && At(20,-9)==RoadOutcome.Spotted,"Zar sonucu");
            var s=PrologueDoneSession();
            s.Road.Interrupt(5,false);
            Assert(s.Road.TakeResume()?.Goal==5 && s.Road.TakeResume()==null,"Yolculuk bir kez sürmeli");
            s.Road.Interrupt(5,false);
            s.AdvanceHours(1);
            Assert(s.Road.TakeResume()==null,"Zaman geçince kendiliğinden yürüdü");
        });
        Run("Yol karşılaşması · ödül avcısı aynı çevreye ve araya uyar, hareketli kamp gecesi aradan sayılır",()=>
        {
            var roads=RoadNetwork.World;
            GameSession Wanted()
            {
                var s=PrologueDoneSession();
                s.PlaceAt(StoryCatalog.Greenford);
                foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
                var goods=ShopCatalog.Market.First(x=>x.Id=="greater-healing");
                s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,goods),new FixedDiceRoller(3));
                s.AdvanceHours(60);
                foreach(var tile in s.Map.Tiles.Values)tile.IsDangerous=false;
                return s;
            }
            RoadMeeting At(GameSession s,Func<int,bool> place)
            {
                var plan=RoutePlanner.Plan(s,roads.Stop(WorldLocationCatalog.GoldPort));
                int node=plan.Route.Skip(1).First(place);
                s.Road.SetOut(plan);
                s.PlaceAt(roads.Area(node,s.Map));
                return s.Road.Enter(node,false);
            }
            var near=Wanted();
            Assert(At(near,near.Road.NearStop)==RoadMeeting.None && near.Justice.Hunter==null,"Avcı köyün dibinde çıktı");
            var far=Wanted();
            Assert(At(far,x=>!far.Road.NearStop(x))==RoadMeeting.Hunter && far.Road.Met==1,"Avcı yolda çıkmadı");
            foreach(string key in new[]{"road:last","camp:last"})
            {
                var tired=Wanted();
                tired.Flags[key]=(tired.TotalHours-RoadEncounters.Gap+1).ToString();
                Assert(At(tired,x=>!tired.Road.NearStop(x))==RoadMeeting.None && tired.Justice.Hunter==null,"Ara dolmadan avcı: "+key);
            }
        });
    }
}
