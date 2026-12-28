using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;
using RetroRpg.Core.Items;
using RetroRpg.Core.Common;

namespace RetroRpg.Tests;

internal static partial class Program
{
    static void PartnershipTests()
    {
        GameSession Ready()
        {
            var s=new GameSession(Player("Gezgin"));
            s.Player.Gold=1200;
            s.AdvanceHours(130);
            return s;
        }

        Run("Ortaklık · 17 program, görev, ödeme, günlük ve yerel fiyat",()=>
        {
            var s=Ready();
            Assert(Partnership.All.Count==17,"Kadro");
            foreach(var p in Partnership.All.Values)
            {
                var w=s.Living;
                string location=w.TradeLocation(p.Town);
                Assert(w.PairMeeting(p)?.Tie=="Küs" && w.TradePercent(location)==5 && w.AcceptPair(p),p.Town+" buluşamadı");
                Assert(w.Destination(p.Id)!=null && w.JournalQuests().Single(q=>q.Id==p.Id).Status==QuestStatus.Active,p.Town+" günlük");
                var offer=ShopCatalog.Market.OrderByDescending(x=>x.Price).First();
                int before=w.Price(location,LocationService.Market,offer);
                int gold=s.Player.Gold;
                w.ResolvePair(p,"pay",new FixedDiceRoller(),out _);
                w.ResolvePair(p,"pay",new FixedDiceRoller(),out _);
                Assert(s.Player.Gold==gold-6 && w.TradePercent(location)==-10 && w.Price(location,LocationService.Market,offer)<before,p.Town+" ekonomi");
            }
            s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(s.Living.JournalQuests().Count(q=>q.Id.StartsWith("living-pair-") && q.Status==QuestStatus.Completed)==17,"Kayıt");
        });

        Run("Önce ortak iş · ret, yeni deneme, kendiliğinden barış ve tahliye",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            var p=Partnership.All["windmill"];
            var w=s.Living;
            w.ChangeBond(p.B,p.A,"trust",-100);
            s.AdvanceHours(25);
            Assert(w.PairMeeting(p)?.State=="refused" && !w.AcceptPair(p),"Retten sonra erken görev");
            s.AdvanceHours(48);
            Assert(w.PairMeeting(p)?.State=="done" && w.Status(p.Id)=="locked","Ön iş");
            s.AdvanceHours(48);
            Assert(w.Status(p.Id)=="offered","Görev açılmadı");
            int trust=w.Bond(p.A,p.B,"trust");
            s.AdvanceHours(168);
            Assert(w.Bond(p.A,p.B,"trust")>trust && w.Status(p.Id)=="locked","Barışma");
            s=Ready();
            p=Partnership.All["ash"];
            Assert(s.Living.AcceptPair(p),"Tahliyeden önce");
            s.Story.SetFlag("ash:ending","spill");
            s.AdvanceHours(1);
            Assert(s.Living.PairMeeting(p)==null && s.Living.Status(p.Id)=="retired" &&
                s.Living.TradePercent(s.Living.TradeLocation("ash"))==0,"Tahliye");
        });

        Run("Tehdit · güç farkı, d20 olasılığı, iki doğal sınır",()=>
        {
            Assert(NewsCheck.RequiredRoll(12,0)==12 && new PowerContest(13,12).Check.Minimum==11 &&
                NewsCheck.RequiredRoll(12,4)==8 && NewsCheck.RequiredRoll(12,-2)==14,"Görünen zar hedefi");
            foreach(int diff in Enumerable.Range(-20,41))
            {
                var c=new PowerContest(25+diff,25);
                int hits=Enumerable.Range(1,20).Count(x=>LivingWorld.Check(c.Check,new FixedDiceRoller(x)).Passed);
                Assert(5*hits==c.Chance && hits is >=1 and <=19,"Yüzde");
            }
            Assert(new PowerContest(15,15).Chance==45 && new PowerContest(23,15).Chance==85,"Güç farkı");
        });

        Run("Ortaklık · reddedilen tehditten sonra barış, zorla iş ve kayıt",()=>
        {
            var s=Ready();
            foreach(var p in Partnership.All.Values)
            {
                var w=s.Living;
                Assert(w.AcceptPair(p),p.Id);
                int rep=w.Reputation(p.Town);
                if(!w.Contest(p.B).CanRoll)
                {
                    var explanation=w.ResolvePair(p,"threat",new FixedDiceRoller(),out var blocked);
                    Assert(blocked==null && explanation==w.ThreatBlock(p.B) && !w.Tried(p,"threat") &&
                        w.Reputation(p.Town)==rep && w.Status(p.Id)=="active",p.Id+" engellenen tehdit");
                    w.ResolvePair(p,"peace",new FixedDiceRoller(20),out var alternative);
                    Assert(alternative?.Passed==true && w.PairTie(p)=="Ortak",p.Id+" alternatif");
                    continue;
                }
                bool force=p.Town=="windmill";
                w.ResolvePair(p,"threat",new FixedDiceRoller(force?20:1),out var r);
                Assert(r?.Passed==force && w.Reputation(p.Town)==rep-(force?3:5),p.Id);
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                w=s.Living;
                w.ResolvePair(p,"threat",new FixedDiceRoller(),out var again);
                Assert(again==null,"Tehdit tekrarı");
                if(force)Assert(w.PairTie(p)=="Mesafeli" && w.TradePercent(w.TradeLocation(p.Town))==5,p.Id);
                else
                {
                    w.ResolvePair(p,"peace",new FixedDiceRoller(20),out var peace);
                    Assert(peace?.Passed==true && w.PairTie(p)=="Ortak",p.Id);
                }
            }
        });

        Run("Cesaret ve koruma · zarsız engel, güven eşiği ve kayıt",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            s.Player.RestoreProgression(10,0,2);
            foreach(string npc in new[]{"slate-yerli","birch-yoldas","citadel-yoldas","coral-yoldas"})
            {
                s.Flags["social:relation:"+npc+":fear"]="100";
                var contest=s.Living.Contest(npc);
                Assert(contest.Player>contest.Opponent && !contest.CanRoll && contest.Chance==0 && !contest.Label.Contains('+'),npc);
                string town=Partnership.People[npc].Person.Settlement;
                Assert(s.Living.PressureDispute(town,npc.EndsWith("-yoldas"),new FixedDiceRoller())==null &&
                    s.Living.Reputation(town)==0 && s.Living.Relation(npc,"fear")==100 && s.News.LocalOutcome(town)=="",town);
            }
            const string mentor="amber-yerli",apprentice="amber-yoldas";
            var w=s.Living;
            w.ChangeBond(mentor,apprentice,"trust",14-w.Bond(mentor,apprentice,"trust"));
            Assert(w.Contest(apprentice).CanRoll,"Neris henüz korunmuyor");
            w.ChangeBond(mentor,apprentice,"trust",1);
            s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(!s.Living.Contest(apprentice).CanRoll && s.Living.ThreatBlock(apprentice).Contains("Sabine"),"Usta desteği");
            s.Living.ChangeBond(mentor,apprentice,"trust",-1);
            Assert(s.Living.Contest(apprentice).CanRoll,"Usta desteği geri çekildi");
        });

        Run("Tartışma · 18 bölgede iki tarafa baskı ve barışçıl dönüş",()=>
        {
            foreach(bool support in new[]{true,false})
            foreach(bool win in new[]{true,false})
            {
                var s=new GameSession(Player("Gezgin"));
                foreach(string town in LocalDispute.All.Keys.Append("windmill"))
                {
                    var r=s.Living.PressureDispute(town,support,new FixedDiceRoller(win?20:1));
                    string target=town=="windmill"?support?"windmill-yoldas":"windmill-yerli":
                        support?LocalDispute.All[town].B:LocalDispute.All[town].A;
                    if(s.Living.ThreatBlock(target)!="")
                    {
                        Assert(r==null && s.Living.CanPressureDispute(town) && s.News.ListenLocal(town),town+" söz hakkı");
                        continue;
                    }
                    Assert(r?.Passed==win && !s.Living.CanPressureDispute(town),town);
                    if(win)Assert(s.News.DecisionFor(town)==(support?"a":"b"),town);
                    else Assert(town=="windmill"?s.News.ListenAtForge():s.News.ListenLocal(town),town);
                }
            }
        });
    }
}
