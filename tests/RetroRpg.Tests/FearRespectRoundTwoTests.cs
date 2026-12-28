using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    static GameSession TravelReady()
    {
        var s=new GameSession(Player("Gezgin"));
        s.Player.Gold=600;
        s.AdvanceHours(130);
        return s;
    }

    static void FearRespectRoundTwoTests()
    {
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static int Deeds(GameSession s)=>s.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:"));

        Run("Tehdit eşiği · korku geçicidir, kalıcı bonus kalmaz",()=>
        {
            var s=TravelReady();
            var w=s.Living;
            int before=w.Contest("tuccar").Opponent;
            Assert(w.PressureDispute("greenford",false,new FixedDiceRoller(20))!=null,"Tehdit");
            Assert(w.Relation("tuccar","fear")==8 && w.Contest("tuccar").Opponent==before-1,"Taze korku "+w.Contest("tuccar").Opponent);
            s=Reload(s);
            Assert(s.Living.Contest("tuccar").Opponent==before-1,"Kayıtta değişti");
            // Destek bağı köyün kendi işleriyle değişir. Yalnız tehdidin payını ölçmek için geri alınır.
            int bond=s.Living.Bond("hanci","tuccar","trust");
            s.AdvanceHours(24*36);
            s.Living.ChangeBond("hanci","tuccar","trust",bond-s.Living.Bond("hanci","tuccar","trust"));
            Assert(s.Living.PersonStanding("tuccar").Fear==0 && s.Living.Relation("tuccar","fear")==8,"Azalma");
            Assert(s.Living.Contest("tuccar").Opponent==before,"Kalıcı bonus "+s.Living.Contest("tuccar").Opponent);
        });

        Run("Tehdit eşiği · başka nedenle oluşan korku ve eski kayıt korunur",()=>
        {
            var s=TravelReady();
            int before=s.Living.Contest("tuccar").Opponent;
            s.Flags["social:relation:tuccar:fear"]="20";
            Assert(s.Living.Contest("tuccar").Opponent==before-4,"Eski ilişki");
            s.Living.PressureDispute("greenford",false,new FixedDiceRoller(20));
            Assert(s.Living.Relation("tuccar","fear")==28 && s.Living.Contest("tuccar").Opponent==before-5,"Tehdit iki kez sayıldı");
            foreach(string key in s.Flags.Keys.Where(k=>k.StartsWith("living:fr:")).ToArray())s.Flags.Remove(key);
            s=Reload(s);
            Assert(s.Living.Relation("tuccar","fear")==28 && s.Living.PersonStanding("tuccar")==new Standing(0,0),"Eski kayıt değişti");
        });

        Run("Tehdit · önizleme zarla aynı, saygı itaat getirmez, doğal 1 ve 20",()=>
        {
            foreach(string town in Partnership.All.Keys.Append("greenford"))
            foreach(bool side in new[]{true,false})
            for(int face=1;face<=20;face++)
            {
                var s=new GameSession(Player("Gezgin"));
                string target=town=="windmill"?side?"windmill-yoldas":"windmill-yerli":side?LocalDispute.All[town].B:LocalDispute.All[town].A;
                var contest=s.Living.Contest(target);
                if(!contest.CanRoll)break;
                int need=contest.Check.Minimum;
                bool want=face==20 || face!=1 && face>=need;
                var roll=s.Living.PressureDispute(town,side,new FixedDiceRoller(face))!;
                Assert(roll.Check.Minimum==need && roll.Passed==want,$"{target} {face}");
            }
            var kind=TravelReady();
            int plain=kind.Living.Contest("tuccar").Opponent;
            for(int i=0;i<12;i++)kind.Living.RecordPeace("s"+i,"greenford","Sınama",10,"tuccar");
            kind.AdvanceHours(1);
            Assert(kind.Living.PersonStanding("tuccar").Respect==100 && kind.Living.Contest("tuccar").Opponent==plain,"Saygı eşiği düşürdü");
        });

        Run("Koruma · engel hiçbir hak tüketmez, başarısız tehditten sonra barış açık",()=>
        {
            foreach(var p in Partnership.All.Values)
            {
                var s=TravelReady();
                var w=s.Living;
                Assert(w.AcceptPair(p),p.Id);
                int deeds=Deeds(s),rep=w.Reputation(p.Town),trust=w.Relation(p.B,"trust");
                bool blocked=w.ThreatBlock(p.B)!="";
                w.ResolvePair(p,"threat",blocked?new FixedDiceRoller():new FixedDiceRoller(1),out var roll);
                if(blocked)Assert(roll==null && !w.Tried(p,"threat") && Deeds(s)==deeds && w.Reputation(p.Town)==rep && w.Relation(p.B,"trust")==trust,p.Id+" bedel");
                else Assert(roll!=null && w.PersonStanding(p.B).Fear==6 && w.Status(p.Id)=="active",p.Id+" ret");
                w.ResolvePair(p,"peace",new FixedDiceRoller(20),out var peace);
                Assert(peace?.Passed==true && w.Outcome(p.Id)=="peace" && w.PersonStanding(p.B).Respect==12,p.Id+" barış");
            }
        });

        Run("Ortaklık · puan çözüm anında, haber zamanında, zorla gelen sonuç saygısız",()=>
        {
            var p=Partnership.All["birch"];
            var s=TravelReady();
            var w=s.Living;
            w.AcceptPair(p);
            w.ResolvePair(p,"pay",new FixedDiceRoller(),out _);
            Assert(w.PersonStanding(p.A).Respect==12 && w.PersonStanding(p.B).Respect==12,"Anında değil");
            Assert(w.TownStanding(p.Town).Respect==0 && w.StandingNews(p.Town).Length==0,"Haber erken");
            int deeds=Deeds(s);
            s=Reload(s);
            s.AdvanceHours(5);
            Assert(Deeds(s)==deeds && s.Living.TownStanding(p.Town).Respect==0,"Tekrar veya erken haber");
            s.AdvanceHours(1);
            Assert(s.Living.TownStanding(p.Town).Respect==8,"Haber gelmedi");
            var hard=Partnership.All["reeds"];
            s=TravelReady();
            s.Living.AcceptPair(hard);
            s.Living.ResolvePair(hard,"threat",new FixedDiceRoller(20),out _);
            s.AdvanceHours(24);
            Assert(s.Living.PersonStanding(hard.A).Respect==0 && s.Living.PersonStanding(hard.B)==new Standing(34,0),"Zorlama saygı verdi "+s.Living.PersonStanding(hard.B));
            var gone=Partnership.All["ash"];
            s=TravelReady();
            s.Living.AcceptPair(gone);
            s.Story.SetFlag("ash:ending","spill");
            s.Living.ResolvePair(gone,"pay",new FixedDiceRoller(),out _);
            s.AdvanceHours(48);
            Assert(s.Living.Status(gone.Id)=="retired" && s.Living.PersonStanding(gone.A)==new Standing(0,0) && Deeds(s)==0,"Tahliye");
            s=TravelReady();
            s.Living.AcceptPair(p);
            s=Reload(s);
            s.AdvanceHours(48);
            Assert(s.Living.Status(p.Id)=="active" && Deeds(s)==0,"Yarım görev puan verdi");
        });

        Run("Tilda’nın hesabı · boşa çıkan tehdit uzlaşmayı kapatmaz",()=>
        {
            GameSession Merchant()
            {
                var s=new GameSession(Player("Gezgin"));
                for(int i=0;i<240 && !s.Living.LedgerOffered;i++)s.AdvanceHours(1);
                Assert(s.Living.AcceptLedger(),"Teklif");
                s.PlaceAt(StoryCatalog.Greenford);
                for(int i=0;i<3;i++)s.Living.InspectLedger(i);
                return s;
            }
            var s=Merchant();
            Assert(s.Living.PressureLedger(new FixedDiceRoller(1)) is { Passed:false } && !s.Living.CanPressureLedger,"Ret");
            Assert(s.Living.AskLedgerSignature(true,new FixedDiceRoller(20)) is { Passed:true } && s.Living.SettleLedger("private"),"İkna yolu");
            Assert(s.Living.PersonStanding("ciftci").Respect==10,"Uzlaşma sayılmadı");
            s.AdvanceHours(48);
            Assert(s.Living.StandingNews("greenford").All(x=>x.Respect==0),"Gizli ödeme duyuldu");
            s=Merchant();
            Assert(s.Living.PressureLedger(new FixedDiceRoller(20)) is { Passed:true } && s.Living.SettleLedger("public"),"Zorla imza");
            Assert(s.Living.PersonStanding("ciftci").Respect==0,"Zorla imza saygı verdi");
        });

        Run("Özel yardım · yalnız ustanın bildiği tek olay",()=>
        {
            var s=TravelReady();
            foreach(var p in Partnership.All.Values)
            {
                s.Living.RecordCraft(p.A,false);
                s.Living.RecordCraft(p.A,false);
                Assert(s.Living.PersonStanding(p.A)==new Standing(0,6) && s.Living.PersonStanding(p.B)==new Standing(0,0),p.A);
            }
            Assert(Deeds(s)==17,"Tekrar");
            s=Reload(s);
            s.AdvanceHours(24*8);
            Assert(Deeds(s)==17 && Partnership.All.Keys.All(t=>s.Living.TownStanding(t)==new Standing(0,0)),"Yayıldı");
        });

        Run("Kişi görünümü · kişisel puan ile söylenti ayrı",()=>
        {
            var s=TravelReady();
            var w=s.Living;
            Assert(w.StandingOf("hanci") is { Source:"",Reaction:"",Reasons.Length:0 },"Boş görünüm");
            w.PressureDispute("greenford",false,new FixedDiceRoller(20));
            var victim=w.StandingOf("tuccar");
            Assert(victim.Own.Fear==35 && victim.Town.Fear==0 && victim.Source=="kendi yaşadıkları" && victim.Reasons.Single().Fear==35,"Kendi yaşadığı");
            Assert(w.StandingOf("hanci").Source=="","Haber gelmeden biliyor");
            s.AdvanceHours(6);
            var other=w.StandingOf("hanci");
            Assert(other.Own==new Standing(0,0) && other.Town.Fear==18 && other.Source=="çevrede duydukları" && other.Reasons.Length==0,"Söylenti kişisel sayıldı");
            w.RecordCraft("bay-yerli",false);
            Assert(w.StandingOf("bay-yerli").Reasons.Length==1 && w.StandingOf("bay-yoldas").Reasons.Length==0,"Gizli neden göründü");
        });

        Run("Savaş · kaçan düşman zafer değildir, dağıtma görevi biter",()=>
        {
            var chase=new HashSet<string>{"living-six-hours-of-tide","living-four-course-war","living-twelfth-chair"};
            var enemies=EnemyCatalog.Load(Path.Combine("Content","definitions","enemies-v1.json")).Enemies.GroupBy(x=>x.Id).ToDictionary(x=>x.Key,x=>x.First());
            var found=new HashSet<string>();
            using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine("Content","LivingWorld","03-DYNAMIC_QUESTS.json")));
            void Walk(System.Text.Json.JsonElement x,string quest)
            {
                if(x.ValueKind==System.Text.Json.JsonValueKind.Array)foreach(var y in x.EnumerateArray())Walk(y,quest);
                if(x.ValueKind!=System.Text.Json.JsonValueKind.Object)return;
                if(x.TryGetProperty("combat",out var fight) && fight.ValueKind==System.Text.Json.JsonValueKind.Object)
                    foreach(var id in fight.GetProperty("enemyIds").EnumerateArray())
                        if(enemies.TryGetValue(id.GetString()!,out var foe) && EnemyBehaviorCatalog.For(foe) is CowardlyBehavior)found.Add(quest);
                foreach(var p in x.EnumerateObject())Walk(p.Value,quest);
            }
            foreach(var q in json.RootElement.GetProperty("quests").EnumerateArray())Walk(q,q.GetProperty("id").GetString()!);
            Assert(found.SetEquals(chase),"Amacı dağıtmak olmayan görevde kaçan düşman: "+string.Join(", ",found.Except(chase)));
            foreach(var rival in FearRespectData.Current.Rivals.Values)
                Assert(EnemyBehaviorCatalog.For(enemies[rival.EnemyId]) is not CowardlyBehavior,rival.Town+" rakibi kaçıyor");
        });

        Run("Göz Kulesi · tanıksız savaş yerel puan vermez",()=>
        {
            var s=TravelReady();
            int count=Deeds(s);
            foreach(string town in Partnership.All.Keys)
            {
                s.PlaceAt(s.Living.Destination("living-pair-"+town)!.Value);
                foreach(string id in new[]{"vaelor-first-fight","vaelor-final-fight","eye-bishop-fight","sky-guardian-fight"})s.Living.RecordBoss(id,id);
            }
            Assert(Deeds(s)==count,"Yakındaki yerleşim ödüllendirildi");
        });

        Run("Fiyat · ekrandaki ve kasadaki tutar 18 yerleşimde aynı",()=>
        {
            var s=TravelReady();
            s.Player.Gold=100000;
            var shop=new ShopService();
            foreach(string town in Partnership.All.Keys.Append("greenford"))
            foreach(var offer in ShopCatalog.Market)
            {
                string place=s.Living.TradeLocation(town);
                if(s.Living.Stock(place,offer.Id)<=0 || shop.AlreadyOwned(s.Player,offer))continue;
                int price=s.Living.Price(place,LocationService.Market,offer),gold=s.Player.Gold;
                Assert(s.Living.Purchase(shop,place,LocationService.Market,offer,out var why) && gold-s.Player.Gold==price,$"{town} {offer.Id} {why}");
            }
        });

        Run("Denge · 36 günde üç oyuncu, şişme ve sızıntı yok",()=>
        {
            foreach(string origin in new[]{"greenford","glacier","coral","ash"})
            {
                var one=TravelReady();
                var far=FearRespectSimulation.Unreachable(origin);
                one.Living.RecordPeace("tek",origin,"Sınama",80);
                int peak=0;
                for(int day=0;day<30;day++)
                {
                    one.AdvanceHours(24);
                    Assert(far.All(t=>one.Living.TownStanding(t)==new Standing(0,0)),origin+" bağlantısız yere sızdı");
                    peak=Math.Max(peak,Partnership.All.Keys.Append("greenford").Where(t=>t!=origin).Max(t=>one.Living.TownStanding(t).Respect));
                }
                Assert(far.Length>0 && peak is >0 and <=40,$"{origin} uzak haber {far.Length} {peak}");
            }
            var all=new[]{"yardımsever","zorba","karma"}.ToDictionary(x=>x,x=>FearRespectSimulation.Play(x,TravelReady()));
            var good=all["yardımsever"];var bad=all["zorba"];var mix=all["karma"];
            // Kazandığı yol savaşları ve meydan okumalar az korku yazar. Dükkân sınırının yarısına ulaşmamalı.
            Assert(good.MaxTownFear<LivingWorld.TownTradeFear/2 && good.MaxOwnFear==0 && good.Refusals==0 && good.Aids>0,"Yardımsever");
            Assert(bad.MaxOwnRespect<=10 && bad.MaxOwnFear>=35 && bad.Refusals>0 && bad.Aids==0,"Zorba");
            Assert(good.Rivals>0 && good.RivalWins<=good.Rivals && mix.Rivals>0,"Meydan okuma hiç açılmadı");
            Assert(mix.MaxOwnFear>0 && mix.MaxOwnRespect>0,"Karma");
            foreach(var x in all.Values)
            {
                Assert(!x.RepeatGain && x.Split>0,x.Style+" tekrar");
                Assert(x.MaxTownFear<100 && x.MaxTownRespect<100 && x.LongestRefusal<=LivingWorld.TradeFearHours && x.EasiestShift<=8,x.Style+" şişti");
                var later=Reload(x.Session);
                later.AdvanceHours(24*50);
                Assert(Partnership.People.Keys.All(n=>later.Living.PersonStanding(n)==new Standing(0,0)) &&
                    Partnership.All.Keys.All(t=>later.Living.TownStanding(t).Fear==0 && later.Living.TradeRefusal(later.Living.TradeLocation(t),"lockpicks")==""),x.Style+" toparlanmadı");
            }
        });
    }
}
