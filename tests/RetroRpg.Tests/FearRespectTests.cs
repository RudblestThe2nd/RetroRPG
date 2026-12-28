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
    static void FearRespectTests()
    {
        string[] Towns=[..Partnership.All.Keys,"greenford"];
        static GameSession Fresh()
        {
            var s=new GameSession(Player("Gezgin"));
            s.AdvanceHours(12);
            return s;
        }
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static EnemyDefinition Foe(string id,string tier="uncommon",Biome biome=Biome.Plains)=>
            new(id,biome,id,tier);
        static ShopOffer Offer(string id)=>ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).First(x=>x.Id==id);
        // Tovin tehdit edilir, sonra haber yerleşime yayılır.
        static GameSession Threatened()
        {
            var s=Fresh();
            Assert(s.Living.PressureDispute("greenford",false,new FixedDiceRoller(20))!=null,"Tehdit atılmadı");
            return s;
        }

        Run("Korku · tehdit bir kez sayılır, mevcut cezalar aynı kalır",()=>
        {
            var s=Threatened();
            var w=s.Living;
            Assert(w.PersonStanding("tuccar")==new Standing(35,0),"Kişisel korku");
            // Güven: tehdit -5, zorla alınan karar -1. İkisi de eski kuraldır.
            Assert(w.Relation("tuccar","fear")==8 && w.Relation("tuccar","trust")==-6 && w.Reputation("greenford")==-3,
                $"Ceza {w.Relation("tuccar","fear")} {w.Relation("tuccar","trust")} {w.Reputation("greenford")}");
            Assert(w.TownStanding("greenford").Fear==0 && w.StandingNews("greenford").Length==0,"Haber anında duyuldu");
            Assert(w.PressureDispute("greenford",false,new FixedDiceRoller())==null && w.PersonStanding("tuccar").Fear==35,"İkinci tehdit");
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(w.TownStanding("greenford").Fear==18 && w.StandingNews("greenford").Single().Reason.Contains("Tovin"),"Yerel haber");
            var slate=Fresh();
            foreach(string town in LocalDispute.All.Keys)
                foreach(bool side in new[]{true,false})
                {
                    string target=side?LocalDispute.All[town].B:LocalDispute.All[town].A;
                    if(slate.Living.ThreatBlock(target)=="")continue;
                    slate.Living.PressureDispute(town,side,new FixedDiceRoller());
                    Assert(slate.Living.PersonStanding(target).Fear==0,target+" korunmadı");
                }
            Assert(!slate.Flags.Keys.Any(k=>k.StartsWith("living:fr:deed:")),"Engellenen tehdit kaydedildi");
        });

        Run("Korku ve saygı · bağımsızlık ve üst sınır",()=>
        {
            var s=Threatened();
            var w=s.Living;
            for(int i=0;i<30;i++)w.RecordPeace("sinama-"+i,"greenford","Sınama",10,"tuccar");
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            var own=w.PersonStanding("tuccar");
            var town=w.TownStanding("greenford");
            Assert(own.Fear==35 && own.Respect==100 && town.Fear==18 && town.Respect==100,$"{own} {town}");
            Assert(w.ReactionOf("tuccar")==FearRespectData.Current.Reactions["tuccar"].Both,"Karma tepki");
        });

        Run("Korku ve saygı · zamanla azalır, sıfırın altına inmez",()=>
        {
            var s=Threatened();
            var w=s.Living;
            w.RecordCraft("tuccar",true);
            s.AdvanceHours(LivingWorld.FearHoursPerPoint*2);
            Assert(w.PersonStanding("tuccar")==new Standing(33,7),w.PersonStanding("tuccar").ToString());
            s.AdvanceHours(LivingWorld.FearHoursPerPoint*40);
            Assert(w.PersonStanding("tuccar")==new Standing(0,0) && w.TownStanding("greenford")==new Standing(0,0),"Azalma");
            Assert(!w.RecordVictory(default,[],[]),"Boş zafer");
        });

        Run("Korku ve saygı · kayıt aynı değerleri verir, yükleme puan kazandırmaz",()=>
        {
            var s=Threatened();
            s.Living.RecordPeace("sinama","greenford","Sınama",8,"tuccar");
            s.AdvanceHours(30);
            var person=s.Living.PersonStanding("tuccar");
            var town=s.Living.TownStanding("greenford");
            int deeds=s.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:"));
            for(int i=0;i<3;i++)s=Reload(s);
            Assert(s.Living.PersonStanding("tuccar")==person && s.Living.TownStanding("greenford")==town,"Değer değişti");
            Assert(s.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:"))==deeds,"Olay tekrarlandı");
            s.Living.RecordPeace("sinama","greenford","Sınama",8,"tuccar");
            Assert(s.Living.PersonStanding("tuccar")==person,"Aynı olay ikinci kez puan verdi");
        });

        Run("Eski kayıt · bitmiş işler puansız açılır, yeni iş sayılır",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            s.Player.Gold=500;
            s.AdvanceHours(130);
            var p=Partnership.All["birch"];
            Assert(s.Living.AcceptPair(p),"Görev");
            s.Living.ResolvePair(p,"pay",new FixedDiceRoller(),out _);
            s.Story.Quest(FlourCartQuest.Key).Start();
            s.Story.Quest(FlourCartQuest.Key).Complete("Bitti");
            foreach(string key in s.Flags.Keys.Where(k=>k.StartsWith("living:fr:")).ToArray())s.Flags.Remove(key);
            var old=Reload(s);
            old.AdvanceHours(48);
            foreach(string town in Towns)
                Assert(old.Living.TownStanding(town)==new Standing(0,0),town+" geçmişi ödüllendirdi");
            Assert(old.Living.PersonStanding(p.A)==new Standing(0,0),"Kişi geçmişi");
            var next=Partnership.All["reeds"];
            Assert(old.Living.AcceptPair(next),"Yeni görev");
            old.Living.ResolvePair(next,"pay",new FixedDiceRoller(),out _);
            old.AdvanceHours(LivingWorld.LocalNewsHours+1);
            Assert(old.Living.TownStanding("reeds").Respect==8 && old.Living.PersonStanding(next.A).Respect==12,"Yeni iş sayılmadı");
        });

        Run("Haber · uzak yerleşim taşıyıcı varmadan bilmez",()=>
        {
            var s=Threatened();
            int open=s.TotalHours+LivingWorld.LocalNewsHours;
            var leg=NewsCatalog.Routes["kisla-nobet"];
            int due=SocialNews.Departure(leg,open)+leg.TravelHours;
            while(s.TotalHours<due)
            {
                Assert(s.Living.TownStanding("citadel").Fear==0 && s.Living.StandingNews("citadel").Length==0,"Erken haber "+s.TotalHours);
                s.AdvanceHours(1);
            }
            Assert(s.Living.TownStanding("citadel").Fear==9,"Kızılburç duymadı");
            Assert(s.Living.PersonStanding("citadel-yerli")==new Standing(0,0),"Uzak haber kişisel anı oldu");
            Assert(s.Living.TownStanding("glacier").Fear==0,"Buzul erken duydu");
        });

        Run("Gizlilik · kapalı kalan iş yalnız ilgilisinde kalır",()=>
        {
            var s=Fresh();
            var w=s.Living;
            w.RecordPeace("gizli","greenford","Kapalı iş",0,"ciftci");
            w.RecordCraft("bay-yerli",false);
            for(int day=1;day<=20;day++)
            {
                s.AdvanceHours(24);
                Assert(Towns.All(t=>w.TownStanding(t)==new Standing(0,0) && w.StandingNews(t).Length==0),"Sızıntı");
                if(day==5)Assert(w.PersonStanding("ciftci").Respect==8 && w.PersonStanding("tuccar").Respect==0 && w.ReactionOf("tuccar")=="","Başkası biliyor");
            }
            var far=s.Map.Tiles.Values.First(t=>Towns.All(k=>
                (k=="greenford"?StoryCatalog.Greenford:w.Destination("living-pair-"+k)!.Value).DistanceTo(t.Coordinate)>6)).Coordinate;
            Assert(!w.RecordVictory(far,[Foe("highway-bandit")],[Foe("bandit-scout")]),"Tanıksız savaş duyuldu");
        });

        Run("Zafer · bir savaş bir kez, kaçış sayılmaz",()=>
        {
            var s=Fresh();
            var w=s.Living;
            var hex=StoryCatalog.Greenford;
            Assert(!w.RecordVictory(hex,[],[Foe("highway-bandit")]),"Kaçan düşman zafer sayıldı");
            Assert(w.RecordVictory(hex,[Foe("war-ogre","rare")],[]) && !w.RecordVictory(hex,[Foe("war-ogre","rare")],[]),"Tekrar");
            s.AdvanceHours(30);
            Assert(w.TownStanding("greenford")==new Standing(0,7),w.TownStanding("greenford").ToString());
            var help=EncounterCatalog.All.First(x=>x.EncounterId=="wounded-messenger");
            s.PlaceAt(hex);
            Assert(!w.RecordEncounter(help,"wounded-messenger:careful",false) && !w.RecordEncounter(help,"wounded-messenger:bold",true),"Yardım olmayan seçim");
            Assert(help.Choices.Any(c=>c.Id=="wounded-messenger:careful") && w.RecordEncounter(help,"wounded-messenger:careful",true) &&
                !w.RecordEncounter(help,"wounded-messenger:careful",true),"Yardım tekrarı");
        });

        Run("Ticaret · korku geçicidir, temel ihtiyaç ve satış açık kalır",()=>
        {
            var s=Threatened();
            var w=s.Living;
            var shop=new ShopService();
            s.Player.Gold=900;
            var blocked=ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).Where(o=>w.TradeRefusal("greenford",o.Id)!="").ToArray();
            Assert(blocked.Length>0 && blocked.All(o=>o.Id is not ("ration" or "healing-potion" or "greater-healing" or "antidote" or "torch" or "dagger")),"Temel ürün kapandı");
            var item=blocked[0];
            var service=ShopCatalog.Market.Contains(item)?LocationService.Market:LocationService.Blacksmith;
            Assert(!w.Purchase(shop,"greenford",service,item,out var why) && why.Contains("Tovin") && s.Player.Gold==900,"Kısıt uygulanmadı");
            Assert(w.Purchase(shop,"greenford",LocationService.Market,Offer("ration"),out _),"Azık satılmadı");
            Assert(shop.TrySell(s.Player,s.Player.Inventory.Items.First(x=>x.CanBeSold),out _),"Satış kapandı");
            Assert(w.RoomPrice("greenford")==Fresh().Living.RoomPrice("greenford"),"Oda");
            s.AdvanceHours(LivingWorld.TradeFearHours);
            Assert(w.TradeRefusal("greenford",item.Id)=="" && w.PersonStanding("tuccar").Fear>=30,"Kısıt süresiz");
            var kind=Threatened();
            for(int i=0;i<4;i++)kind.Living.RecordPeace("k"+i,"greenford","Sınama",8,"tuccar");
            Assert(kind.Living.TradeRefusal("greenford",item.Id)=="","Saygı korkuyu dengelemedi");
        });

        Run("Haydut · zayıf olan çekilir, zorunlu savaş ve güçlü düşman kalır",()=>
        {
            var s=Fresh();
            var w=s.Living;
            var weak=Foe("highway-bandit");
            var road=new HexTile(StoryCatalog.Greenford,Biome.Plains){IsDangerous=true};
            Assert(!w.OutlawsYield(road,weak),"Ünsüz oyuncudan kaçtı");
            for(int i=0;i<5;i++)w.RecordPeace("z"+i,"greenford","Sınama",10);
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(w.OutlawsYield(road,weak),"Çekilmedi");
            Assert(!w.OutlawsYield(road,Foe("war-ogre","rare")) && !w.OutlawsYield(road,Foe("bandit-lord","elite")),"Güçlü düşman çekildi");
            Assert(!w.OutlawsYield(new HexTile(StoryCatalog.Greenford,Biome.Plains){IsForcedCombat=true},weak),"Zorunlu savaş atlandı");
            var npc=new BiomeEnemyNpc("Haydut","highway-bandit",10,10,new FighterClass(),1,Biome.Plains);
            var fear=new FrightenedBehavior();
            Assert(fear.Choose(npc,s.Player,1).Kind==EnemyActionKind.Guard && fear.Choose(npc,s.Player,2).Kind==EnemyActionKind.Flee,"Davranış");
        });

        Run("Boss · hikâye savaşı aynı kalır, zafer bir kez duyulur",()=>
        {
            var s=Fresh();
            foreach(var battle in StoryCatalog.All.OfType<CombatStoryEvent>())
            {
                var enemy=battle.CreateEnemy(s);
                Assert(enemy.Behavior is not FrightenedBehavior,battle.Id+" çekiliyor");
            }
            s.Living.RecordBoss("vaelor-first-fight","Vaelor");
            Assert(!s.Flags.Keys.Any(k=>k.StartsWith("living:fr:deed:")),"Kurgulu yenilgi zafer sayıldı");
            s.Living.RecordBoss("mine-fight","Ocak");
            s.Living.RecordBoss("mine-fight","Ocak");
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(s.Living.TownStanding("slate")==new Standing(5,12),s.Living.TownStanding("slate").ToString());
        });

        Run("Meydan okuma ve yardım · isteğe bağlı, süreli, tek ödül",()=>
        {
            var s=Fresh();
            var w=s.Living;
            Assert(w.RivalFor("greenford")==null && w.RivalBattle("greenford")==null && !w.AskAid("greenford",out _),"Erken açıldı");
            for(int i=0;i<4;i++)w.RecordPeace("m"+i,"greenford","Sınama",10);
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            int packs=s.Player.Inventory.Items.Count;
            Assert(w.AskAid("greenford",out _) && s.Player.Inventory.Items.Count==packs+1 && !w.AskAid("greenford",out _),"Yardım süresi");
            var fight=w.RivalBattle("greenford")!;
            Assert(fight.FleeAllowed && fight.Boss=="","Kaçış kapalı");
            fight.Resolve(false);
            fight.Resolve(true);
            Assert(w.RivalFor("greenford")==null && w.TownStanding("greenford").Respect==40,"Kaçış ödül verdi");
            s=Reload(s);
            s.AdvanceHours(LivingWorld.RivalHours);
            fight=s.Living.RivalBattle("greenford")!;
            fight.Resolve(true);
            fight.Resolve(true);
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(s.Living.RivalFor("greenford")==null && s.Living.StandingNews("greenford")[0].Respect==10,"Zafer kaydı");
            s.AdvanceHours(LivingWorld.AidHours);
            Assert(s.Living.AidBlock("greenford")=="" ,"Yardım yenilenmedi");
        });

        Run("Muhafız · ayrı olay, aynı kapıdan tekrar puan yok",()=>
        {
            var s=Fresh();
            Assert(s.Living.Destination("living-pair-citadel")==StoryCatalog.Redburg,"Kızılburç hedefi "+s.Living.Destination("living-pair-citadel"));
            for(int i=0;i<4;i++)s.Living.RecordGuardThreat("quest-castle",LocationService.WarRoom,true);
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(s.Living.TownStanding("citadel").Fear==8 && s.Living.Reputation("citadel")==0,"Muhafız korkusu");
            Assert(s.Living.PersonStanding("citadel-yoldas").Fear==0,"Orren'e kişisel korku yazıldı");
        });

        Run("Görev ve uzlaşma · gerçek akış kapalı işi sızdırmaz",()=>
        {
            var s=Local();
            s.Player.Gold=0;
            AcceptFish(s);
            foreach(var (town,choice) in new[]{("reeds","smoke-fish"),("reeds","find-caravan"),("salt","split-load"),("salt","carry-sack"),("reeds","hand-over")})
                Talk(s,town,choice);
            Assert(s.Living.Outcome(Fish)=="half-salted" && s.Living.PersonStanding("reeds-yerli").Respect is 4 or 8,"Görev saygısı");
            s.AdvanceHours(24);
            Assert(s.Living.TownStanding("reeds").Respect==0,"Kapalı görev duyuldu");
            s=Fresh();
            var d=LocalDispute.All.Values.First(x=>x.Town!="greenford");
            s.News.ListenLocal(d.Town);
            Assert(s.News.DecideLocal(d.Town,"both") && !s.News.DecideLocal(d.Town,"both"),"Uzlaşma");
            Assert(s.Living.PersonStanding(d.A).Respect==10 && s.Living.PersonStanding(d.B).Respect==10,"Tarafların saygısı");
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(s.Living.TownStanding(d.Town).Respect==8,"Yerel saygı");
            var side=Fresh();
            side.News.DecideLocal(d.Town,"a");
            side.AdvanceHours(24);
            Assert(side.Living.TownStanding(d.Town)==new Standing(0,0),"Taraf tutmak saygı verdi");
        });

        Run("Tepkiler · 40 kişi, 120 ayrı kısa söz, 18 rakip",()=>
        {
            var data=FearRespectData.Current;
            var ids=ResidentData.All.Select(x=>x.Person.NpcId).Order().ToArray();
            Assert(ids.Length==40 && data.Reactions.Keys.Order().SequenceEqual(ids),"Kadro");
            var lines=data.Reactions.Values.SelectMany(x=>new[]{x.Fear,x.Respect,x.Both}).ToArray();
            Assert(lines.Distinct().Count()==120 && lines.All(x=>x.Trim().Length is >=12 and <=110),"Söz uzunluğu veya tekrar");
            Assert(data.Rivals.Keys.Order().SequenceEqual(Towns.Order()),"Rakip yerleşimleri");
            var s=Fresh();
            foreach(string id in ids)
            {
                string town=ResidentData.All.Single(x=>x.Person.NpcId==id).Person.Settlement;
                Assert(s.Living.ReactionOf(id)=="" && s.Living.Topics(town,id).All(t=>t.Title!="Hakkında ne düşünüyor?"),id+" nedensiz tepki");
            }
            foreach(string town in data.Rivals.Keys)
                for(int i=0;i<2;i++)s.Living.RecordPeace($"t{i}:{town}",town,"Sınama",10);
            s.AdvanceHours(LivingWorld.LocalNewsHours);
            foreach(string id in ids)
            {
                string town=ResidentData.All.Single(x=>x.Person.NpcId==id).Person.Settlement;
                Assert(s.Living.Topics(town,id).Single(t=>t.Title=="Hakkında ne düşünüyor?").Text==data.Reactions[id].Respect,id+" tepki");
            }
        });
    }
}
