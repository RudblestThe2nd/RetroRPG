using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Assets;
using RetroRpg.Core.Content;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Rendering;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private static int _passed;
    private static int _total;

    private static int Main(string[] args)
    {
        // Havadan önce yazılmış testler sakin ilkbaharda koşar. WeatherTests kendi testlerinde bunu kapatır.
        WorldWeather.Still = true;
        if(args.Length==2 && args[0]=="--fear-respect-sim")
        {
            File.WriteAllLines(args[1],FearRespectSimulation.Report(TravelReady));
            return 0;
        }
        if(args.Length==2 && args[0]=="--injury-sim")
        {
            File.WriteAllLines(args[1],InjuryReport.Lines());
            return 0;
        }
        if(args.Length==2 && args[0]=="--mastery-sim")
        {
            File.WriteAllLines(args[1],MasteryReport.Lines());
            return 0;
        }
        if(args.Length==2 && args[0]=="--weather-sim")
        {
            File.WriteAllLines(args[1],WeatherReport.Lines(()=>GateOpenSession()));
            return 0;
        }
        if(args.Length==2 && args[0]=="--party-sim")
        {
            File.WriteAllLines(args[1],PartyReport.Lines());
            return 0;
        }
        if(args.Length==2 && args[0]=="--boss-sim")
        {
            File.WriteAllLines(args[1],PartyReport.BossLines());
            return 0;
        }
        if(args.Length==2 && args[0]=="--road-sim")
        {
            File.WriteAllLines(args[1],RoadReport.Lines(PrologueDoneSession));
            return 0;
        }
        if(args.Length==2 && args[0]=="--balance")
        {
            File.WriteAllLines(args[1],BalanceReport.Lines());
            return 0;
        }
        if (args.Length == 2 && args[0] == "--encounter-report")
        {
            string? directory = Path.GetDirectoryName(Path.GetFullPath(args[1]));
            if (directory is not null) Directory.CreateDirectory(directory);
            File.WriteAllText(args[1], EncounterReport.BuildMarkdown());
            Console.WriteLine(Path.GetFullPath(args[1]));
            return 0;
        }
        // --shard 1/4: takım parçalar hâlinde aynı anda koşabilir. --only metin: yalnız adı eşleşen testler.
        if (args.Length == 2 && args[0] == "--shard") _shard = (int.Parse(args[1].Split('/')[0]) - 1, int.Parse(args[1].Split('/')[1]));
        if (args.Length == 2 && args[0] == "--only") _only = args[1];
        Run("Yerleşim sakinleri, saat ve 24 saatlik programlar", ResidentPrograms);
        RootsTests();
        JusticeTests();
        CampTests();
        GuildTests();
        InjuryTests();
        MasteryTests();
        WeatherTests();
        AmbushTests();
        RoadTests();
        PartnershipTests();
        SaveTests();
        EchoTests();
        HiddenStoryTests();
        FaithTests();
        CompanionTests();
        TogetherTests();
        FearRespectTests();
        FearRespectRoundTwoTests();
        Run("NPC adları · eski günlüğü dönüştür, oyuncu adını koru",()=>
        {
            var s=new GameSession(Player("Filiz"));
            const string journal="living:living-greenford-ledger:journal";
            s.Flags[journal]="Filiz’in payını Fikret’ten aldın.";
            s.Story.Remember(new RememberedPerson("family-envoy","Elçi Kaan","kardeşin"));
            s.Story.AddTrust("Orhan",25);
            var old=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(old.Player.Name=="Filiz" && old.Story.TrustIn("Alden")==25 &&
                old.Story.Remembered?.Name=="Elçi Lucan" &&
                old.Flags[journal]=="Tilda’nın payını Tovin’den aldın.", "Eski kayıtta ad dönüşümü");
        });
        Run("On Sekiz Avuç · kanıtlar, eski kararlar, imza ve tek ödeme",()=>
        {
            var start=new GameSession(Player("Gezgin"));
            Assert(!start.Living.AcceptLedger(),"Küslükten önce açıldı");
            start.AdvanceHours(3);
            Assert(start.Living.LedgerOffered && start.Living.AcceptLedger() && !start.Living.AcceptLedger(),"Teklif");
            start.Living.InspectLedger(1);
            start.Living.InspectLedger(1);
            start.Living.InspectLedger(2);
            Assert(start.Living.LedgerEvidence==6 && !start.Living.SettleLedger("public"),"Kanıt atlandı");
            var save=JsonRoundTrip(start.ToSaveData());
            var abandoned=GameSession.FromSaveData(save);
            abandoned.Living.Abandon(LivingWorld.LedgerId);
            Assert(abandoned.Living.LedgerStatus=="failed" && !abandoned.Living.AcceptLedger(),"Vazgeçme");
            foreach(string method in new[]{"public","private"})
            foreach(bool prior in new[]{true,false})
            foreach(int face in new[]{0,1,20})
            {
                var s=GameSession.FromSaveData(JsonRoundTrip(save));
                var w=s.Living;
                if(prior)s.Story.SetFlag("npc:tuccar:memory:"+(method=="public"?"ilan":"gizli-odeme"));
                w.InspectLedger(0);
                Assert(w.LedgerStep=="merchant" && w.LedgerCheck.Dc==(prior?10:14),"İmza öncesi");
                w.AskLedgerSignature(face!=0,new FixedDiceRoller(face));
                Assert(w.AskLedgerSignature(true,new FixedDiceRoller())==null,"İkinci zar");
                int gold=s.Player.Gold;
                if(prior)Assert(!w.SettleLedger(method=="public"?"private":"public"),"Eski karar bozuldu");
                Assert(w.SettleLedger(method) && w.LedgerMethod==method,"Sonuç");
                var loaded=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(!loaded.Living.SettleLedger(method) && loaded.Player.Gold==gold+(face==20?8:5),"Ödeme");
                Assert(loaded.Living.JournalQuests().Single(q=>q.Id==LivingWorld.LedgerId).Status==QuestStatus.Completed,"Günlük");
                Assert(loaded.Living.Meetings().Single(m=>m.Job.To=="ciftci").Tie==(face==20?"Barıştı":"Mesafeli"),"İlişki");
            }
        });
        Run("Yeşilgeçit · bağımsız yardım, dostluk, küslük ve ortaklık",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            s.Flags["world:hour"]="8";
            s.AdvanceHours(7);
            VillageMeeting Pair(string from,string to)=>s.Living.Meetings().Single(m=>m.Job.From==from && m.Job.To==to);
            Assert(Pair("hanci","yolcu").Tie=="Dost" && Pair("tuccar","ciftci").Tie=="Küs","Köy ilişkileri");
            Assert(Pair("tuccar","yolcu").State=="asked","İstek kaydı");
            s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            s.AdvanceHours(1);
            var pair=Pair("tuccar","yolcu");
            Assert(pair.State=="done","Otomatik yardım tamamlanmadı");
            s.AdvanceHours(0);
            Assert(Pair("tuccar","yolcu")==pair,"Aynı iş iki kez yapıldı");
            s.AdvanceHours(48);
            Assert(Pair("tuccar","yolcu").Tie=="Ortak","Ortaklık kurulmadı");
            s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(Pair("tuccar","yolcu").Tie=="Ortak","Kayıt sonrası ortaklık");
        });
        Run("Haber · inkâr zarı, doğal sonuçlar ve Karizma",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            s.News.ListenLocal("greenford");
            s.News.DecideLocal("greenford","both");
            s.AdvanceHours(225);
            const string npc="port-yoldas";
            foreach(int face in new[]{1,20,12})
            foreach(int cha in new[]{6,20})
            {
                var copy=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                copy.Player.Stats.Charisma=cha;
                var t=copy.News.Topics(npc).Single(x=>x.Item.Id=="dispute-greenford-both");
                var check=copy.News.CheckFor(t,"deny")!;
                Assert(copy.News.CheckFor(t,"confirm")==null && copy.News.CheckFor(t,"explain")==null &&
                    check.Bonus==CharacterStats.Modifier(cha),"Hatalı haber bonusu");
                int trust=copy.Living.Relation(npc,"trust");
                copy.News.Respond(t,"deny",new FixedDiceRoller(face),out var result);
                bool pass=face==20 || face!=1 && face+check.Bonus>=check.Dc;
                Assert(result!=null && result.Die.RawValue==face && result.Passed==pass && result.Check==check,"Yanlış d20 sonucu");
                Assert(pass || copy.Living.Relation(npc,"trust")==trust-2,"Yalan cezası");
                Assert(!copy.News.Topics(npc).Any(x=>x.Item==t.Item),"Yeniden zar atılabildi.");
            }
        });
        Run("Eski tartışma kayıtlarında bağlar bir kez güncellenir",()=>
        {
            var s=new GameSession(Player("Gezgin"));
            s.Flags["social:windmill:third-blow"]="chain";
            s.Flags["social:dispute:greenford"]="a";
            int trust=s.Living.Bond("windmill-yerli","windmill-yoldas","trust");
            int other=s.Living.Bond("yolcu","tuccar","trust");
            int rep=s.Living.Reputation("windmill");
            for(int i=0;i<2;i++)
            {
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(s.Living.Bond("windmill-yerli","windmill-yoldas","trust")==trust+5 &&
                    s.Living.Bond("yolcu","tuccar","trust")==other-4 &&
                    s.Living.Reputation("windmill")==rep,"Önceki karar yinelendi veya kayboldu.");
                Assert(s.News.Known("dispute-windmill-both","citadel-yoldas")==null,"Haber erken ulaştı.");
            }
        });
        Run("18 tartışma · 72 sonuç, karşılıklı bağ ve taşıyıcı saatleri",()=>
        {
            Assert(NewsCatalog.Disputes.Count==72,"Haber sayısı");
            foreach(string path in new[]{"a","b","both","leave"})
            {
                var s=new GameSession(Player("Gezgin"));
                int start=s.TotalHours;
                var checks=new List<(string Id,string Npc,int Due)>();
                var snapshots=new List<(string From,string To,int Trust,int Close)>();
                foreach(var (id,d) in NewsCatalog.Disputes.Where(x=>x.Value.Path==path))
                {
                    int oldA=s.Living.Bond(d.A,d.B,"trust"), oldB=s.Living.Bond(d.B,d.A,"trust");
                    int closeA=s.Living.Bond(d.A,d.B,"closeness");
                    if(d.Town=="windmill")
                    {
                        if(path=="both")s.News.ListenAtForge();
                        Assert(s.News.ResolveForge(path switch {"a"=>"toran","b"=>"varesh","both"=>"chain",_=>"leave"}),id);
                    }
                    else
                    {
                        if(path=="both")s.News.ListenLocal(d.Town);
                        Assert(s.News.DecideLocal(d.Town,path),id);
                    }
                    Assert(s.News.DecisionFor(d.Town)==path && s.News.Known(id,d.A)!=null && s.News.Known(id,d.B)!=null,id);
                    int a=s.Living.Bond(d.A,d.B,"trust"),b=s.Living.Bond(d.B,d.A,"trust");
                    int close=s.Living.Bond(d.A,d.B,"closeness");
                    Assert(path switch {
                        "both"=>a==oldA+5 && b==oldB+5 && close==closeA+3,
                        "a"=>a==oldA-1 && b==oldB-4 && close==closeA-1,
                        "b"=>a==oldA-4 && b==oldB-1 && close==closeA-2,
                        _=>a>=oldA && b>=oldB},id+" bağlar");
                    snapshots.Add((d.A,d.B,a,close));
                    foreach(var dest in NewsCatalog.Events[id].CanLearn)
                    {
                        var leg=NewsCatalog.Routes[dest.Path[0]];
                        int depart=start;
                        while(depart%(24*leg.EveryDays)!=leg.DepartHour)depart++;
                        checks.Add((id,dest.NpcId,depart+leg.TravelHours));
                        Assert(!s.News.Topics(dest.NpcId).Any(t=>t.Item.Id==id),id+" erken");
                    }
                }
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                foreach(var group in checks.GroupBy(x=>x.Due).OrderBy(g=>g.Key))
                {
                    s.AdvanceHours(group.Key-s.TotalHours-1);
                    foreach(var c in group)Assert(s.News.Known(c.Id,c.Npc)==null,c.Id+" erken varış");
                    s.AdvanceHours(1);
                    var beforeReplies=snapshots.Select(p=>(p.From,p.To,Trust:s.Living.Bond(p.From,p.To,"trust"),Close:s.Living.Bond(p.From,p.To,"closeness"))).ToArray();
                    foreach(var c in group)
                    {
                        var topic=s.News.Topics(c.Npc).Single(t=>t.Item.Id==c.Id);
                        Assert(s.News.Known(c.Id,c.Npc)?.Hour==c.Due && s.News.ReputationImpact(topic)==(path=="both"?1:0),c.Id);
                        s.News.Respond(topic,"confirm",new FixedDiceRoller(18));
                    }
                    // Mesai sırasında tüm yerleşimlerde bağ değişebilir. Haberi yanıtlamak ise bağı etkilememeli.
                    foreach(var p in beforeReplies)
                        Assert(s.Living.Bond(p.From,p.To,"trust")==p.Trust && s.Living.Bond(p.From,p.To,"closeness")==p.Close,"İlgisiz bağ değişti");
                }
                snapshots=snapshots.Select(p=>(p.From,p.To,s.Living.Bond(p.From,p.To,"trust"),s.Living.Bond(p.From,p.To,"closeness"))).ToList();
                int rep=s.Living.Reputation("citadel");
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(s.Living.Reputation("citadel")==rep && checks.All(c=>!s.News.Topics(c.Npc).Any(t=>t.Item.Id==c.Id)),"Haber tekrarı");
                foreach(var p in snapshots)Assert(s.Living.Bond(p.From,p.To,"trust")==p.Trust &&
                    s.Living.Bond(p.From,p.To,"closeness")==p.Close,"Bağ kaybı");
            }
        });
        Run("17 yerleşim · karar, ipucu, kayıt ve itibar",()=>
        {
            Assert(LocalDispute.All.Count==17,"Eksik yerleşim");
            foreach(var d in LocalDispute.All.Values)
            foreach(string path in new[]{"a","b","both","leave"})
            {
                var s=new GameSession(Player("Gezgin"));
                string town=d.Town;
                Assert(!s.News.DecideLocal(town,"both") && !s.News.DecideLocal(town,"?"),town);
                if(path=="both")
                {
                    Assert(s.News.ListenLocal(town) && !s.News.ListenLocal(town),town);
                    s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                    Assert(s.News.HeardLocalClue(town),town);
                }
                int trust(string id)=>s.Living.Relation(id,"trust");
                int a=trust(d.A),b=trust(d.B),r=s.Living.Reputation(town);
                Assert(s.News.DecideLocal(town,path),town);
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(s.News.LocalOutcome(town)==path && !s.News.DecideLocal(town,"a") && !s.News.ListenLocal(town),town);
                Assert(trust(d.A)-a==(path=="leave"?0:path=="b"?-1:2) &&
                    trust(d.B)-b==(path=="leave"?0:path=="a"?-1:2) &&
                    s.Living.Reputation(town)-r==(path=="both"?2:0),town+" "+path);
            }
        });
        Run("Yelhisar · dinleme, taraf seçimi ve kalıcı sonuçlar",()=>
        {
            foreach(var path in new[]{"toran","varesh","leave","chain"})
            {
                var s=new GameSession(Player("Gezgin"));
                Assert(!s.News.ResolveForge("chain") && !s.News.ResolveForge("invalid"),"İpucu olmadan ortak çözüm açıldı.");
                if(path=="chain")
                {
                    Assert(s.News.ListenAtForge() && !s.News.ListenAtForge(),"İpucu bir kez edinilmeli.");
                    s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                    Assert(s.News.HeardRattle,"İpucu kayıtta kayboldu.");
                }
                int trust(string id)=>s.Living.Relation("windmill-"+id,"trust");
                int a=trust("yerli"),b=trust("yoldas"),r=s.Living.Reputation("windmill");
                Assert(s.News.ResolveForge(path),"Karar verilemedi.");
                s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(s.News.DisputeResult==path && !s.News.ResolveForge("toran") && !s.News.ListenAtForge(),"Karar tekrarlandı.");
                Assert(trust("yerli")-a==(path=="leave"?0:path=="varesh"?-1:2) &&
                    trust("yoldas")-b==(path=="leave"?0:path=="toran"?-1:2) &&
                    s.Living.Reputation("windmill")-r==(path=="chain"?2:0),"Yanlış sosyal sonuç.");
            }
        });
        Run("17 yardımcı, 34 karar ve ertesi gün hatırlama", NeighbourTalks);
        Run("Yardımcı haberleri, varış saatleri, itibar ve kayıt", NeighbourNews);
        Run("Marta, iki yük ve fırın erişimi", ResidentFlour);
        Run("Halkın sohbeti görev sonlarını izler", ResidentEndings);
        Run("Yeşilgeçit vardiyası ve yağmur",GreenfordHours);
        Run("Sohbet zarının iki sonucu ve kalıcı anılar", ResidentMemory);
        Run("Sosyal haberler ve kayıt", NewsDelivery);
        Run("Söylenti ve düzeltme", NewsCorrection);
        Run("Sır ve güven", NewsSecret);
        Run("Mektup ve haydutlar", NewsEvidence);
        Run("Un ve arşiv haberleri", NewsBranches);
        Run("Han indirimi ve eski kayıt", NewsRoom);
        Run("Söylentiye sonradan itiraz", NewsLie);
        Run("LivingWorld görev ve teslim", TestLivingQuest);
        Run("LivingWorld son tarih", TestLivingTime);
        Run("LivingWorld ekonomi", TestLivingMarket);
        Run("LivingWorld sır ve mektup", TestLivingSecret);
        Run("LivingWorld özel düşmanlar", TestLivingBosses);
        Run("LivingWorld duyulan haber ve araç kaydı", TestLivingKnowledge);
        Run("Yerleşim göstergeleri, süre ve kayıt", TestSettlementState);
        Run("LivingWorld sözleşmesi", TestLivingSchema);
        Run("LivingWorld gerçek içerik", TestLivingProduction);
        Run("LivingWorld çapraz denetim", AuditLiving);
        Run("LivingWorld bütün görev yolları", LivingRoutes);
        Run("LivingWorld tuz kervanı", RealCaravan);
        Run("LivingWorld Dorna mektubu", RealLetter);
        Run("LivingWorld Borga", RealBorga);
        Run("LivingWorld görev savaşı ve ödül sınırı", LocalCombatTest);
        Run("LivingWorld zamanlı iptal", LivingDelays);
        Run("Natural 20 kritik ve isabet", NaturalTwentyIsCritical);
        Run("Natural 1 kesin başarısızlık", NaturalOneAlwaysMisses);
        Run("Saldırı hasarı uygular", AttackDealsDamage);
        Run("Hex yalnızca komşuya hareket eder", HexMovementUsesNeighbors);
        Run("Yol ağı, çift yönlü bağlantılar ve tek kapı", RoadConnections);
        Run("Kesintisiz yürüyüş ve ara noktada kayıt", RoadMovement);
        Run("Bütün patikalarda ara nokta seçimi ve çift yönlü yürüyüş", RoadPointSelection);
        Run("Her patikayı iki yönde virajlarıyla birlikte yürü", WalkEveryTrail);
        Run("Eski patika kaydında konum, bölge ve mühürler", RestoreTrailPosition);
        Run("Mercan köprüsünün iki ucu ve oyuncu piyonları", CoralBridgeAndMapPawns);
        Run("Dış bölgeler ve kıyı geçişleri", FrontierTravel);
        Run("Güney kıyısına yürünür ve konum kaydedilir", SouthCoastTravel);
        Run("Merkez haritadaki 180 biyom yerini korur", OriginalBiomesStayInPlace);
        Run("Harita tamamen açık ve rota bulur", OpenMapFindsWalkingRoute);
        Run("Irk ve sınıf kalıtımı çalışır", InheritanceCatalogsWork);
        Run("Eşya yuvası doğrulanır", EquipmentSlotsAreValidated);
        Run("JSON kayıt yazılır ve okunur", SaveRoundTripWorks);
        Run("Eşyasız eski kayıt başlangıç eşyası alır", OldSaveGetsStartingKit);
        Run("Asset kataloğu gerçek dosyaları çözer", AssetCatalogResolvesFiles);
        Run("İçerik JSON'u okunur", ContentJsonLoads);
        Run("Runtime karakter atlası kare seçer", RuntimeAtlasSelectsFrame);
        Run("Irk ve beden ekipman ankrajı okunur", EquipmentAnchorsLoad);
        Run("Npc listesi dost ve düşmanı taşır", NpcListHoldsFriendsAndEnemies);
        Run("EnemyNpc bir Npc'dir, CharacterClass'a sahiptir", EnemyNpcHasCharacterClass);
        Run("Alt sınıf ana sınıfı override eder", SubclassOverridesMainClass);
        Run("MainBossNpc EnemyNpc can davranışını kullanır", MainBossUsesEnemyHealth);
        Run("XP seviye ve can artışı sağlar", ExperienceRaisesLevel);
        Run("24 alt sınıf aktif sınıf gücü taşır", EverySubclassHasClassPower);
        Run("Seviye ve sınıf gücü kayıtta korunur", ProgressionSaveRoundTrip);
        Run("Sekiz durum etkisi ortak kalıtımla çalışır", StatusEffectsWork);
        Run("Silah türleri farklı teknikler uygular", WeaponTechniquesWork);
        Run("Düşman davranışları farklı hamle seçer", EnemyBehaviorsWork);
        Run("Nadir ganimet kayıt ve yüklemede korunur", LootRaritySaveRoundTrip);
        Run("Smoke: oluştur, yürü, savaş, kaydet, yükle", SmokeFlowWorks);
        Run("Düşman ve hex karo görselleri çözülür", EnemyAndTileAssetsResolve);
        Run("Her savaş karakterinin üç yaralı pozu vardır", WoundedPosesCoverCombatRoster);
        Run("Geçmiş yolu yedi aşamayı ve kaydı korur", BackgroundPathHasSevenStages);
        Run("50 savaş dışı encounter ve görselleri hazır", EncounterCatalogIsComplete);
        Run("Yerleşimler ortak sınıftan türer ve hizmet taşır", LocationInheritanceWorks);
        Run("Göz Kulesi zorunlu savaştır", EyeTowerForcesCombat);
        Run("Saldırı türü zar ve isabet ayarını uygular", AttackVariantWorks);
        Run("Her encounter iki sonuçlu seçenek taşır", EncounterChoicesHaveConsequences);
        Run("Pazar ve demirci satın alma katalogları hazır", ShopCatalogsWork);
        Run("24 alt sınıfta başlangıç silahı ve kayıt sonrası savaş değerleri", StartingStatsRoundTrip);
        Run("İlk seviye ve mor bölge düşman grupları", EncounterLevels);
        Run("Kalıcı araçlar tekrar alınmaz, indirimle satış kârı oluşmaz", MarketLimits);
        Run("Sıradan ve seçkin düşmanların ganimet sıklığı", LootFrequency);
        Run("Kuşanılan eşya çıkarılabilir", EquipmentCanBeUnequipped);
        Run("Pazar ve demirci eşya satın alır", ShopCanBuyFromPlayer);
        Run("Sınıf geçmiş ve hikâye başlangıç paketini değiştirir", StartingKitsUseCharacterChoices);
        Run("Muhafız erişimi kalıtımlı sosyal yaklaşımları kullanır", SocialAccessUsesApproaches);
        Run("Keşif sonucu kilitli geçidi açar", EncounterUnlocksRoute);
        Run("Encounter ödülleri temaya uygundur", EncounterRewardsAreThematic);
        Run("Editörde seçilen mor biyom engelleri haritaya uygulanır", TerrainBarriersForceChokePoints);
        Run("Hikâye seçimi prologu başlatır, haritaya atlamaz", StorySelectionStartsPrologue);
        Run("Prolog Kara Harita Parçası verir ve ana görevi başlatır", PrologueGivesBlackMapAndStartsQuest);
        Run("Hatırlanan kişi geçmiş önceliğine göre seçilir", RememberedPersonFollowsBackgroundPriority);
        Run("Üç Yol Taşı istenen sırada tamamlanır", WaystonesCompleteInAnyOrder);
        Run("İkinci taş Kırık Arşiv mesajını yalnız bir kez tetikler", SecondWaystoneTriggersArchiveOnce);
        Run("Üç taş olmadan mor kapı ve kule rotası kapalıdır", PurpleGateStaysClosedBeforeThreeStones);
        Run("Üç taş yalnız güney kapısını açar", ThreeStonesOpenOnlySouthGate);
        Run("Başarısız kontrol ana hikâyeyi kilitlemez", FailedChecksNeverLockMainStory);
        Run("Göz Piskoposu olayı tek sefer çalışır", EyeBishopRunsOnce);
        Run("İlk Vaelor savaşı scripted yenilgi üretir", FirstVaelorFightIsScriptedDefeat);
        Run("Scripted yenilgi ölüm ekranını tetiklemez", ScriptedDefeatDoesNotOpenDeathScreen);
        Run("Diriltme tam canla döndürür ve Kaderbozan verir", RiderRevivalRestoresHealthAndGrantsArmor);
        Run("Kaderbozan göğüs ekipmanını kaybettirmez", FatebreakerKeepsChestArmor);
        Run("Kaderbozan ikinci Kaderin Hükmü'nü engeller", FatebreakerBlocksSecondFateStrike);
        Run("İkinci Vaelor savaşı kazanılabilir ve normal ölüm kullanır", SecondVaelorFightIsWinnableWithNormalDeath);
        Run("Sürüm 1-4 kayıtları sürüm 5 modeline yüklenir", OldSavesLoadIntoVersionFive);
        Run("Kayıt/yükleme tek-seferlik olayları tekrarlamaz", SaveLoadDoesNotRepeatOneShotEvents);
        Run("Dört final belirlenmiş durumlarla açılır", AllFourEndingsAreReachable);
        Run("Paylaştırma finali uzlaşma ve güven ister", ShareEndingRequiresCompromiseAndTrust);
        Run("Manifest kareleri gerçek 800x800 dosyalara çözülür", CinematicFramesResolveToRealFiles);
        Run("Gök Taşı savaş dalında uyanış yalnız zaferden sonra oynar", SkyAwakeningPlaysOnlyAfterGuardianVictory);
        Run("Mülteci güveni ve tek bölge paylaştırma finalini açmaz", RefugeeTrustDoesNotUnlockShareEnding);
        Run("Uçtan uca: prologdan finale bütün olaylar tek oturumda", FullStoryPlaysFromPrologueToEnding);
        Run("Son Un Arabası üç rotayı ve yerel sonuçları korur", FlourCartRoutes);
        Run("Arduvaz: kurtarma, yanlış nota, keçi ve gizli ödül", MineRescue);
        Run("Arduvaz: savaştan kaçış, dönüş ve geç bulunan gizli bölme", MineCombat);
        Run("Arduvaz: doğrudan ezgiyle savaşsız geçiş", MineSong);
        Run("Kül Yaylası: yedi gün, sıralı işler, sayım ve ücret", AshReturn);
        Run("Kül Yaylası: süre dolunca köy, geride kalan Rhea ve eski kayıt", AshSpill);
        Run("Kül Yaylası: yanlış kapak, kaçış, zincir ve bağış", AshFight);
        Run("Buzul: gece dağıtımı, gizli ad ve kuzgun", PostReturn);
        Run("Buzul: yanlış kapı, Kael’in ölümü ve ücretsiz kapanış", PostFight);
        Run("Buzul: uydurma ad, bağış ve boş zarf", PostSign);
        Run("Buzul: geciken kırmızı mum, çığ, uzaktan haber ve eski kayıt", PostAvalanche);
        Run("Ayazçam: ok ucu, ara kayıt, beş bayrak ve ücret", PinePerfect);
        Run("Ayazçam: ikinci şafak, bağış ve vurulan yavru", PineStay);
        Run("Ayazçam: ipi bırakan, anacı öldüren ve eski kayıtlar", PineBattle);
        Run("Ayazçam: üç akşamda 243 yön dizisi", PineAllPaths);
        Run("Mor bölge: mültecilerin adları, devriyenin parolası ve son emir", RefugeeNames);
        Run("Fenerli Maden: 64 ayna düzeni ve yedi hedef kümesi", LampPaths);
        Run("Fenerli Maden: sıralı duraklar, kayıt, gizli usta ve ücret", LampSecret);
        Run("Fenerli Maden: sus payı, başarısız sürgü, kaçış ve savaş", LampBattle);
        Run("Fenerli Maden: rüşvet, dolan süre ve eski kayıt", LampLift);
        Run("Fenerli Maden: çantada saklanan fener takılı aksesuarı değiştirmez", LampPack);
        Run("Han · ilanlar, tanıklar ve kayıt", InnBoardState);
        Run("Han · her ilan işi ve ilk durağı söyler", NoticeTexts);
        Run("Günlük · yan görev hedefleri ve bölge adımları", QuestStepTexts);
        Run("Günlük · 40 yerel görevin her aşamasında hedef", LocalGoalTexts);
        Run("Han · azık ve ücretli dinlenme", InnServices);
        Run("Suyun Altındaki Çan · Veyra yolu", () => BellRoute("break","open",false));
        Run("Suyun Altındaki Çan · yüksek su", () => BellRoute("break","shut",true));
        Run("Suyun Altındaki Çan · tek halka", () => BellRoute("ring","continue",false));
        Run("Suyun Altındaki Çan · yanlış halka", () => BellRoute("wrong","shore",false));
        Run("Suyun Altındaki Çan · duran çark", BellLate);
        Run("Suyun Altındaki Çan · çırak", () => BellRoute("repair","hire",true));
        Run("Suyun Altındaki Çan · kapalı değirmen", () => BellRoute("repair","close",false));
        Run("Akhuş: 81 karar dizisi, tanıklar ve kayıt", FordDecisions);
        Run("Akhuş: gizli emeklilik, han ve tek ödül", FordAudit);
        Run("Akhuş: itiraz, yama, sus payı, yangın ve el değiştiren köprü", FordOutcomes);
        Run("Akhuş ve Fenerli Maden: ara sahne dosyaları", FordArt);
        Console.WriteLine(_skipped == 0 ? $"Tüm testler geçti: {_passed}/{_total}"
            : $"Seçilen testler geçti: {_passed}/{_total} · bu parçada atlanan {_skipped}");
        return 0;
    }

    private static (int Index, int Count) _shard = (0, 1);
    private static string _only = "";
    private static int _skipped;
    private static void Run(string name, Action test)
    {
        if ((_total + _skipped) % _shard.Count != _shard.Index || !name.Contains(_only, StringComparison.OrdinalIgnoreCase)) { _skipped++; return; }
        _total++;
        try { test(); _passed++; Console.WriteLine($"PASS {name}"); }
        catch (Exception ex) { Console.Error.WriteLine($"FAIL {name}: {ex.Message}"); Environment.ExitCode = 1; throw; }
    }

    private static void NaturalTwentyIsCritical()
    {
        var roll = new AttackRoll(20, -5, 99);
        Assert(roll.IsCritical && roll.IsHit, "Doğal 20 her hedefte isabet etmelidir.");
    }

    private static void NaturalOneAlwaysMisses()
    {
        var roll = new AttackRoll(1, 99, 2);
        Assert(!roll.IsHit, "Doğal 1 bonus ne olursa olsun ıskalamalıdır.");
    }

    private static void AttackDealsDamage()
    {
        PlayerCharacter attacker = Player("Saldıran");
        PlayerCharacter defender = Player("Savunan");
        var combat = new CombatService(new FixedDiceRoller(15, 4));
        int before = defender.Health;
        AttackRoll roll = combat.Attack(attacker, defender);
        Assert(roll.IsHit && defender.Health < before, "Başarılı saldırı can azaltmalıdır.");
    }

    private static void HexMovementUsesNeighbors()
    {
        var session = new GameSession(Player("Gezgin"));
        Assert(session.TryMove(new HexCoordinate(1, 0)), "Komşu hexe yürünebilmelidir.");
        Assert(!session.TryMove(new HexCoordinate(3, 0)), "Uzak hexe tek adımda yürünmemelidir.");
    }

    private static void RoadConnections()
    {
        var roads = RoadNetwork.World;
        var session = new GameSession(Player("Yolcu"));
        var map = session.Map;
        int start = session.RoadNode;
        int tower = roads.Stop(HexMap.EyeTower);
        Assert(!roads.Names.ContainsKey(tower), "Kulenin adı gizli olmalı.");
        Assert(roads.Nearest(new(-50,-50), 18) == -1, "Yol dışı hedef seçildi.");
        Assert(!session.StepOnRoad(tower) && roads.FindPath(start,tower,map).Count == 0, "Kuleye kaçak giriş.");
        void CheckConnectivity()
        {
            var seen = new HashSet<int> { start };
            var queue = new Queue<int>();
            queue.Enqueue(start);
            while (queue.TryDequeue(out int node))
                foreach (int next in roads.Neighbors(node))
                    if (!roads.Blocked(next, map) && seen.Add(next)) queue.Enqueue(next);
            Assert(Enumerable.Range(0, roads.Count).All(i => seen.Contains(i) || roads.Blocked(i, map)),
                "Açık bir patika ana ağdan kopmuş.");
        }
        CheckConnectivity();
        // Un Değirmeni'ne ana yoldan sapılır, köprünün üstünde kavşak yoktur.
        int bridge = roads.Stop(FlourCartQuest.Bridge);
        Assert(roads.Neighbors(bridge).Count == 2 && !roads.FindPath(start, roads.Stop(FlourCartQuest.Mill), map).Contains(bridge),
            "Değirmen yolu köprünün üstünden sapmamalı.");
        for (int i = 0; i < roads.Count; i++)
        foreach (int j in roads.Neighbors(i))
        {
            Assert(roads.Neighbors(j).Contains(i), "Tek yönlü kenar.");
            Assert((roads[i] - roads[j]).Length() < 5f, "Yol üzerinde atlama.");
        }
        foreach (var (id, name) in roads.Names)
        {
            if (roads.Blocked(id,map)) continue;
            var outward = roads.FindPath(start,id,map);
            var back = roads.FindPath(id,start,map);
            Assert(outward.Count > 0 && back.Count > 0, name + " erişilemiyor.");
            double Length(List<int> route) => route.Zip(route.Skip(1), (a,b) => (double)(roads[a]-roads[b]).Length()).Sum();
            Assert(Math.Abs(Length(outward) - Length(back)) < .1, name + " dönüş yolu eşit değil.");
        }
        map.OpenPurpleGate();
        session.ApplyUnlock("unlock:mountain-pass");
        session.ApplyUnlock("unlock:cave-route");
        CheckConnectivity();
        var route = roads.FindPath(start,tower,map);
        int index = 0;
        foreach (var site in new[] {HexMap.PurpleGate, StoryCatalog.PatrolSite, StoryCatalog.BridgeSite, HexMap.EyeTower})
        {
            int next = route.IndexOf(roads.Stop(site));
            Assert(next > index, "Kapı ve kule sırası hatalı.");
            index = next;
        }
    }

    private static void RoadPointSelection()
    {
        var roads = RoadNetwork.World;
        for (int a = 0; a < roads.Count; a++)
        {
            Assert(roads.Nearest(roads[a], 18) == a, $"Yol noktası seçilemiyor: {a}");
            foreach (int b in roads.Neighbors(a))
            {
                var middle = (roads[a] + roads[b]) / 2;
                int target = roads.Nearest(middle, 18);
                Assert(target >= 0 && (roads[target] - middle).Length() <= 1.1f, $"Aralık geniş: {a}-{b}");
                var walk = new RoadWalk([a, b]);
                walk.Advance(.05f, (id, end) => id == b && end);
                Assert(walk.Finished && walk.Position == roads[b], "Kenar geçilemedi.");
            }
        }
    }

    private static void WalkEveryTrail()
    {
        var roads = RoadNetwork.World;
        var nodes = Enumerable.Range(0, roads.Count).ToDictionary(roads.Key);
        using var file = typeof(RoadNetwork).Assembly.GetManifestResourceStream("Roads.txt")!;
        using var reader = new StreamReader(file);
        int trail = 0;
        while (reader.ReadLine() is string line)
        {
            trail++;
            var path = new List<int>();
            foreach (string pair in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] xy = pair.Split(',');
                path.Add(nodes[int.Parse(xy[0]) * 10000 + int.Parse(xy[1])]);
            }
            Assert(path.Count >= 2, $"Patika {trail} eksik.");
            Walk(path);
            path.Reverse();
            Walk(path);
        }

        void Walk(List<int> path)
        {
            var walk = new RoadWalk(path);
            const float dt = 1f / 60;
            int reached = 0;
            while (!walk.Finished)
            {
                var previous = walk.Position;
                float distance = walk.Distance;
                walk.Advance(dt, (node, last) =>
                {
                    int from = path[reached++];
                    Assert(node == path[reached] && roads.Neighbors(from).Contains(node)
                        && last == (reached == path.Count - 1), $"Patika {trail} kopuk.");
                    return true;
                });
                Assert(walk.Distance > distance && (previous - walk.Position).Length() <= RoadWalk.Speed * dt + .002f,
                    $"Patika {trail} üzerinde durma veya sıçrama.");
            }
            Assert(reached == path.Count - 1 && walk.Position == roads[path[^1]], $"Patika {trail} yarım kaldı.");
        }
    }

    private static void RestoreTrailPosition()
    {
        var roads = RoadNetwork.World;
        var session = new GameSession(Player("Yolcu"));
        var save = session.ToSaveData();
        // HD haritadan önceki kıyı ve kuzey yolu üzerinde iki gerçek koordinat. Yollar resimdeki yola taşındı,
        // eski nokta yanındaki yola alınır: en çok yarım harita hücresi (24 birim) öteye.
        foreach (var (key, q, r) in new[] { (87937639, -3, 11), (151360083, 41, -14) })
        {
            var loaded = GameSession.FromSaveData(save with { RoadKey = key, CurrentQ = q, CurrentR = r });
            float x = key / 10000 * RoadNetwork.Width / 16720f;
            float y = key % 10000 * RoadNetwork.Height / 9410f;
            Assert((roads[loaded.RoadNode] - new System.Numerics.Vector2(x, y)).Length() < 24,
                "Piyon eski kayıt noktasından uzaklaştı.");
            Assert(loaded.CurrentHex == roads.Area(loaded.RoadNode, loaded.Map), "Karşılaşma bölgesi hatalı.");
            var again = GameSession.FromSaveData(JsonRoundTrip(loaded.ToSaveData()));
            Assert(again.RoadNode == loaded.RoadNode && again.CurrentHex == loaded.CurrentHex,
                "Kayıt tekrar açıldığında piyon kaydı.");
        }
        var tower = HexMap.EyeTower;
        var locked = GameSession.FromSaveData(save with
        {
            RoadKey = roads.Key(roads.Stop(tower)), CurrentQ = tower.Q, CurrentR = tower.R
        });
        Assert(locked.CurrentHex == StoryCatalog.Greenford && locked.RoadNode == roads.Stop(StoryCatalog.Greenford),
            "Kule mühürlüyken kayıt güvenli bir bölgeye taşınmadı.");
        session.ApplyUnlock("unlock:purple-gate");
        var corridor = GameSession.FromSaveData(session.ToSaveData() with
        {
            RoadKey = 72683187, CurrentQ = -5, CurrentR = -4
        });
        var position = new System.Numerics.Vector2(7268 * RoadNetwork.Width / 16720f, 3187 * RoadNetwork.Height / 9410f);
        Assert(corridor.CurrentHex == StoryCatalog.PatrolSite && (roads[corridor.RoadNode] - position).Length() < 10,
            "Kule koridorunda piyon devriyenin başına döndü.");
    }

    private static void RoadMovement()
    {
        var roads = RoadNetwork.World;
        var session = new GameSession(Player("Yolcu"));
        var route = roads.FindPath(session.RoadNode, roads.Stop(WorldLocationCatalog.GoldPort), session.Map);
        var walk = new RoadWalk(route);
        var slowFrames = new RoadWalk(route);
        for (int i = 0; i < 60; i++) walk.Advance(1f / 60, (id, _) => session.StepOnRoad(id));
        for (int i = 0; i < 25; i++) slowFrames.Advance(1f / 25, (_, _) => true);
        Assert((walk.Position - slowFrames.Position).Length() < .01f && Math.Abs(walk.Distance - RoadWalk.Speed) < .02f,
            "Kare hızına göre konum değişti.");
        var loaded = GameSession.FromSaveData(JsonRoundTrip(session.ToSaveData()));
        Assert(session.RoadNode == loaded.RoadNode && session.CurrentHex == loaded.CurrentHex, "Kayıt yolda kaydı.");
        var old = session.ToSaveData() with { RoadKey = roads.Key(session.RoadNode) + 1 };
        var migrated = GameSession.FromSaveData(JsonRoundTrip(old));
        Assert((roads[migrated.RoadNode] - roads[session.RoadNode]).Length() < 1f, "Eski yol konumu bulunamadı.");
        walk.Advance(90, (id, _) => session.StepOnRoad(id));
        Assert(walk.Finished && session.CurrentHex == WorldLocationCatalog.GoldPort && walk.Position == roads[route[^1]], "Hedefe varılamadı.");
    }

    private static void OriginalBiomesStayInPlace()
    {
        // One row per original map row, west to east, captured before the expansion.
        string[] rows =
        [
            "Corrupted Corrupted Corrupted Volcanic Volcanic Volcanic Volcanic Volcanic Mountain Mountain Snow Snow Snow Snow Snow",
            "Corrupted Corrupted Corrupted Volcanic Volcanic Volcanic Volcanic Volcanic Mountain Mountain Snow Snow Snow Snow Snow",
            "Corrupted Corrupted Corrupted Volcanic Volcanic Volcanic Volcanic Volcanic Mountain Mountain Mountain Snow Snow Snow Snow",
            "Corrupted Swamp Swamp Swamp Volcanic Volcanic Plains Mountain Mountain Mountain Mountain Mountain Snow Snow Snow",
            "Underground Swamp Swamp Swamp Swamp Forest Forest Plains Plains Mountain Mountain Mountain Mountain Snow Snow",
            "Underground Swamp Swamp Swamp Forest Forest Forest Plains Plains Plains Mountain Mountain Desert Desert Desert",
            "Underground Underground Swamp Swamp Forest Forest Forest Plains Plains Plains Plains Plains Desert Desert Desert",
            "Underground Swamp Swamp Swamp Forest Forest Forest Plains Plains Plains Desert Desert Desert Desert Desert",
            "Underground Underground Swamp Swamp Forest Forest Forest Plains Plains Plains Desert Desert Desert Desert Desert",
            "Underground Underground Swamp Forest Forest Forest Plains Plains Tropical Tropical Desert Desert Desert Desert Desert",
            "Underground Underground Underground Forest Forest Forest Plains Tropical Tropical Tropical Tropical Desert Desert Desert Desert",
            "Underground Underground Underground Forest Forest Tropical Tropical Tropical Tropical Tropical Tropical Tropical Desert Desert Desert",
        ];
        HexMap map = HexMap.CreateDemoMap();
        for (int row = 0; row < rows.Length; row++)
        {
            int r = row - 6;
            string[] biomes = rows[row].Split(' ');
            for (int col = 0; col < biomes.Length; col++)
            {
                var coordinate = new HexCoordinate(col - 7 - (int)Math.Floor(r / 2d), r);
                Assert(map.Get(coordinate)?.Biome.ToString() == biomes[col], $"Eski biyom değişti: {coordinate}");
            }
        }
    }

    private static void CoralBridgeAndMapPawns()
    {
        HexMap map = HexMap.CreateDemoMap();
        for (int q = -14; q < -8; q++)
            Assert(map.CanMove(new(q, 15), new(q + 1, 15)), "Taş köprü baştan sona yürünebilmeli.");
        foreach (var race in RaceCatalog.All)
            foreach (var gender in Enum.GetValues<Gender>())
                Assert(File.Exists($"characters/map-pawns/{race.Id}-{gender.ToString().ToLowerInvariant()}.png"),
                    $"{race.Id} / {gender} piyon görseli bulunmalı.");
        foreach (var cls in ClassCatalog.All)
            Assert(File.Exists($"ui/assets/icons/classes/class-{cls.Id}_normal.png"), $"{cls.Id} sınıf arması bulunmalı.");
    }

    private static void FrontierTravel()
    {
        var session = new GameSession(Player("Gezgin"));
        HexMap map = session.Map;
        Assert(map.Tiles.Values.Count(x => x.Region is null) == 720, "Eski kıta korunmalı.");
        Assert(FrontierRegion.All.Select(x => x.Id).Distinct().Count() == FrontierRegion.All.Count, "Bölge kimlikleri benzersiz olmalı.");
        foreach (FrontierRegion region in FrontierRegion.All)
        {
            HexTile tile = map.Get(region.Center)!;
            Assert(tile.Region == region && tile.Biome == region.Biome, "Keşif merkezi kendi bölgesinde olmalı.");
            var route = map.FindPath(session.CurrentHex, region.Center);
            Assert(route.Count > 1, "Her merkeze yürünebilmeli.");
            foreach (var step in route.Skip(1)) Assert(session.TryMove(step), "Rota adımları geçerli olmalı.");
            Assert(WorldLocationCatalog.FindAt(tile) == region.Settlement, "Yerleşim, bölge tanımıyla eşleşmeli.");
        }
        Assert(GameSession.FromSaveData(session.ToSaveData()).CurrentHex == session.CurrentHex, "Dış bölgede kaydedilen konum korunmalı.");
        Assert(map.Get(new(5, 13)) is { IsLocked: true } && map.FindPath(new(0, 0), new(5, 13)).Count == 0,
            "Koydaki açık su yürüyüş rotasına alınmamalı.");
        Assert(map.FindPath(FrontierRegion.All[0].Center, HexMap.EyeTower).Count == 0, "Kuzeyden kuleye kestirme olmamalı.");
    }

    private static void SouthCoastTravel()
    {
        var session = new GameSession(Player("Gezgin"));
        HexMap original = HexMap.CreateDemoMap(45, 12);
        foreach (HexTile old in original.Tiles.Values)
        {
            HexTile? tile = session.Map.Get(old.Coordinate);
            Assert(tile != null && tile.Biome == old.Biome && tile.IsLocked == old.IsLocked &&
                tile.HasQuest == old.HasQuest && tile.SceneId == old.SceneId, "Eski hücre korunmalı.");
        }
        foreach (var (target, id) in new[] {
            (WorldLocationCatalog.DeltaVillage, "reed-delta"), (WorldLocationCatalog.GoldPort, "gold-port"),
            (WorldLocationCatalog.SaltRoad, "salt-road-caravanserai") })
        {
            var path = session.Map.FindPath(session.CurrentHex, target);
            Assert(path.Count > 1, "Güney yerleşimleri karadan bağlı olmalı.");
            foreach (var step in path.Skip(1)) Assert(session.TryMove(step), "Rota adımı yürünebilir olmalı.");
            var location = WorldLocationCatalog.FindAt(session.Map.Get(session.CurrentHex)!);
            Assert(location?.LocationId == id && location.Services.Contains(LocationService.Market), "Pazar erişilebilir olmalı.");
            session = GameSession.FromSaveData(session.ToSaveData());
            Assert(session.CurrentHex == target, "Güneydeki kayıt doğru konumu açmalı.");
        }
    }

    private static void OpenMapFindsWalkingRoute()
    {
        HexMap map = HexMap.CreateDemoMap();
        Assert(map.Tiles.Count == 2592, "Genişletilmiş harita 2592 hex içermelidir.");
        Assert(map.FindPath(new(-22,0), new(22,0)).Count >= 45, "Batı ve doğu uçları bağlı olmalıdır.");
        Assert(map.Tiles.Values.All(x => x.Discovery == DiscoveryState.Discovered), "Fog of war kaldırılmalı; bütün hexler açık olmalıdır.");

        var start = new HexCoordinate(0, 0);
        HexCoordinate target = map.Tiles.Values.First(x => x.Coordinate.DistanceTo(start) == 4 && !x.IsLocked).Coordinate;
        IReadOnlyList<HexCoordinate> path = map.FindPath(start, target);
        Assert(path.Count > 1 && path[0] == start && path[^1] == target, "Rota başlangıçtan seçilen hedefe ulaşmalıdır.");
        Assert(path.Zip(path.Skip(1)).All(x => x.First.DistanceTo(x.Second) == 1), "Rota yalnız komşu hex adımlarından oluşmalıdır.");
        Assert(path.All(x => map.Get(x)?.IsLocked == false), "Rota kilitli hexlerden geçmemelidir.");
    }

    private static void InheritanceCatalogsWork()
    {
        Assert(RaceCatalog.All.All(x => x is CharacterRace), "Irklar CharacterRace'ten türemelidir.");
        Assert(ClassCatalog.All.All(x => x is CharacterClass && !x.IsSubclass), "Ana sınıflar CharacterClass'tan türemelidir.");
        Assert(ClassCatalog.Subclasses.Count == 24, "Alt sınıf kataloğu eksik.");
        foreach (CharacterClass subclass in ClassCatalog.Subclasses)
        {
            CharacterClass mainClass = ClassCatalog.Find(subclass.Id);
            Assert(mainClass.GetType().IsInstanceOfType(subclass), $"{subclass.GetType().Name}, {mainClass.GetType().Name} sınıfından türemelidir.");
        }
    }

    private static void NpcListHoldsFriendsAndEnemies()
    {
        List<Npc> npcs =
        [
            new FriendlyNpc("Köy Muhtarı", "npc.village.elder", "dialogue.elder.greeting"),
            ForestRaider()
        ];
        Assert(npcs.All(x => x.VisualAssetId.Length > 0), "Her NPC'nin görsel kimliği olmalıdır.");
        Assert(npcs[0].Interact() != npcs[1].Interact(), "Dost ve düşman Interact metodunu farklı override etmelidir.");
    }

    private static void EnemyNpcHasCharacterClass()
    {
        object enemy = ForestRaider();
        Assert(enemy is Npc && enemy is EnemyNpc, "BiomeEnemyNpc hem EnemyNpc hem Npc olmalıdır.");
        Assert(enemy is not CharacterClass, "EnemyNpc bir CharacterClass türü olmamalıdır.");
        Assert(((EnemyNpc)enemy).Class is FighterClass, "EnemyNpc sınıfını Class özelliğinde taşımalıdır.");
    }

    private static void SubclassOverridesMainClass()
    {
        FighterClass fighter = new FighterClass();
        FighterClass champion = new ChampionClass();
        Assert(champion.AttackBonus() == fighter.AttackBonus() + 1, "ChampionClass, FighterClass saldırı bonusunu override etmelidir.");
        Assert(champion.SignatureAction == fighter.SignatureAction, "Alt sınıf ana sınıfın imza hareketini devralmalıdır.");
        Assert(new AssassinClass().UsesDexterity && new ThiefClass().UsesDexterity, "Rogue alt sınıfları Dexterity kullanımını devralmalıdır.");
    }

    private static void MainBossUsesEnemyHealth()
    {
        var boss = new MainBossNpc("Kül Lordu", "boss.volcanic.lord", 40, 14, new FighterClass(), 100, 2);
        int firstPhaseBonus = boss.AttackBonus;
        var combat = new CombatService(new FixedDiceRoller(15, 3));
        AttackRoll roll = combat.Attack(Player("Kahraman"), boss);
        Assert(roll.IsHit && boss.Health < boss.MaxHealth, "Boss, EnemyNpc'den gelen can davranışıyla hasar almalıdır.");
        boss.ReceiveDamage(boss.Health - boss.MaxHealth / 2);
        Assert(boss.CurrentPhase == 2 && boss.AttackBonus == firstPhaseBonus + 2, "Boss canı yarıya inince ikinci aşamaya geçmelidir.");
    }

    private static void ExperienceRaisesLevel()
    {
        PlayerCharacter player = Player("Acemi");
        int oldHealth = player.MaxHealth;
        int levels = player.AddExperience(100);
        Assert(levels == 1 && player.Level == 2, "100 XP ilk seviyeyi artırmalıdır.");
        Assert(player.MaxHealth > oldHealth && player.Experience == 0, "Seviye atlamak azami canı artırıp XP eşiğini tüketmelidir.");
        Assert(player.PowerPoints == player.MaxPowerPoints, "Seviye atlayınca sınıf gücü yenilenmelidir.");
    }

    private static void EverySubclassHasClassPower()
    {
        ClassPower[] powers = ClassCatalog.Subclasses.Select(ClassPowerCatalog.For).ToArray();
        Assert(powers.Length == 24 && powers.All(x => x.Name.Length > 0 && x.Description.Length > 0),
            "24 alt sınıfın tamamında açıklamalı aktif güç bulunmalıdır.");
        Assert(powers.Any(x => x is AttackClassPower) && powers.Any(x => x is HealingClassPower) && powers.Any(x => x is GuardClassPower),
            "Saldırı, iyileştirme ve koruma güçleri kalıtım ailesinde birlikte bulunmalıdır.");

        PlayerCharacter player = Player("Güç Kullanıcısı");
        int before = player.PowerPoints;
        Assert(player.TrySpendPowerPoint() && player.PowerPoints == before - 1, "Sınıf gücü puanı harcanmalıdır.");
        player.RestorePowerPoints();
        Assert(player.PowerPoints == player.MaxPowerPoints, "Uzun dinlenme sınıf gücünü yenilemelidir.");
    }

    private static void StatusEffectsWork()
    {
        StatusEffect[] effects =
        [
            new PoisonEffect(), new BleedingEffect(), new BurningEffect(), new StunEffect(),
            new FrozenEffect(), new ArmorBreakEffect(), new BlessingEffect(), new CurseEffect()
        ];
        Assert(effects.Length == 8 && effects.All(x => x is StatusEffect), "Sekiz etkinin tamamı StatusEffect tabanından gelmelidir.");
        Assert(effects.OfType<DamageStatusEffect>().Count() == 3, "Zehir, kanama ve yanma hasar ailesinde olmalıdır.");
        Assert(effects.OfType<ControlStatusEffect>().Count() == 2, "Sersemleme ve donma kontrol ailesinde olmalıdır.");
        Assert(effects.OfType<StatStatusEffect>().Count() == 3, "Zırh kırma, kutsama ve lanet stat ailesinde olmalıdır.");

        PlayerCharacter player = Player("Durum Hedefi");
        player.StatusEffects.Add(new PoisonEffect());
        player.StatusEffects.Add(new StunEffect());
        int before = player.Health;
        IReadOnlyList<StatusTurnResult> results = player.StatusEffects.AdvanceTurn(player);
        Assert(player.Health == before - 2, "Zehir tur başında 2 hasar vermelidir.");
        Assert(results.Any(x => x.SkipsTurn), "Sersemleme bir turu engellemelidir.");
        Assert(!player.StatusEffects.Has<StunEffect>() && player.StatusEffects.Has<PoisonEffect>(), "Süreleri farklı etkiler ayrı ayrı bitmelidir.");

        new Consumable("Panzehir", 8, 0.2, 0, curesStatusId: "poison").Use(player);
        Assert(!player.StatusEffects.Has<PoisonEffect>(), "Panzehir zehir durumunu temizlemelidir.");
    }

    private static void WeaponTechniquesWork()
    {
        var dagger = new Weapon("dagger", "Hançer", 8, 1, 4);
        var rapier = new Weapon("rapier", "İnce Kılıç", 20, 2, 8);
        var hammer = new Weapon("warhammer", "Savaş Çekici", 18, 5, 8);
        var crossbow = new Weapon("light-crossbow", "Hafif Arbalet", 25, 5, 8);
        var greatsword = new Weapon("greatsword", "Büyük Kılıç", 30, 7, 12);
        Assert(new AttackRoll(19, 0, 30, dagger.CriticalThreshold).IsCritical, "Hançer 19 zarında kritik vurmalıdır.");
        Assert(rapier.Technique.EffectOnHit(new AttackRoll(17, 0, 10)) is BleedingEffect, "İnce kılıç kanama uygulamalıdır.");
        Assert(hammer.Technique.EffectOnHit(new AttackRoll(15, 0, 10)) is ArmorBreakEffect, "Çekiç zırh kırmalıdır.");
        Assert(crossbow.AttackBonus == 2 && crossbow.DamageBonus == -1, "Menzilli silah isabet karşılığında hasardan vazgeçmelidir.");
        Assert(greatsword.AttackBonus == -1 && greatsword.DamageBonus == 2, "Büyük kılıç ağır darbe tekniğini kullanmalıdır.");
    }

    private static void EnemyBehaviorsWork()
    {
        PlayerCharacter target = Player("Hedef");
        var enemy = new BiomeEnemyNpc("Goblin", "enemy.test", 12, 10, new FighterClass(), 3, Biome.Forest);
        enemy.ReceiveDamage(10);
        Assert(new CowardlyBehavior().Choose(enemy, target, 2).Kind == EnemyActionKind.Flee, "Yaralı korkak düşman kaçmalıdır.");
        Assert(new GuardianBehavior().Choose(enemy, target, 1).Kind == EnemyActionKind.Guard, "Muhafız ilk döngüde siper almalıdır.");
        Assert(new CasterBehavior(Biome.Volcanic).Choose(enemy, target, 2).EffectOnHit?.Invoke() is BurningEffect,
            "Volkanik büyücü yanma uygulamalıdır.");
        target.ReceiveDamage(target.Health / 2 + 1);
        Assert(new PredatorBehavior().Choose(enemy, target, 2).AttackAdjustment > 0, "Avcı yaralı hedefe daha isabetli saldırmalıdır.");
    }

    private static void LootRaritySaveRoundTrip()
    {
        PlayerCharacter player = Player("Ganimetçi");
        Item loot = LootGenerator.Create(ItemRarity.Epic, 8);
        player.Inventory.Add(loot);
        if (loot is Weapon weapon) player.Equipment.Equip(weapon, weapon.Slot);
        GameSession loaded = GameSession.FromSaveData(JsonRoundTrip(new GameSession(player).ToSaveData()));
        Item restored = loaded.Player.Inventory.Items.First(x => x.Name == loot.Name);
        Assert(restored.Rarity == ItemRarity.Epic, "Nadirlik kayıtta korunmalıdır.");
        if (loot is Weapon original && restored is Weapon copy)
            Assert(copy.EnhancementBonus == original.EnhancementBonus, "Silah geliştirme bonusu kayıtta korunmalıdır.");
        Assert(Enum.GetValues<ItemRarity>().All(x => LootGenerator.Create(x, (int)x + 10).Rarity == x),
            "Beş nadirlik seviyesinin tamamı üretilebilmelidir.");
    }

    private static void ProgressionSaveRoundTrip()
    {
        PlayerCharacter player = Player("Tecrübeli");
        player.AddExperience(250);
        player.TrySpendPowerPoint();
        GameSession loaded = GameSession.FromSaveData(new GameSession(player).ToSaveData());
        Assert(loaded.Player.Level == player.Level && loaded.Player.Experience == player.Experience,
            "Seviye ve XP kayıt/yüklemede korunmalıdır.");
        Assert(loaded.Player.PowerPoints == player.PowerPoints && loaded.Player.MaxHealth == player.MaxHealth,
            "Sınıf gücü ve azami can kayıt/yüklemede korunmalıdır.");
    }

    private static void SmokeFlowWorks()
    {
        CharacterClass rogue = ClassCatalog.SubclassesOf("rogue").First();
        var player = new PlayerCharacter("Gölge", Gender.Male, RaceCatalog.All.First(), rogue,
            BackgroundCatalog.All.First(), new CharacterStats());
        var session = new GameSession(player);
        Assert(session.TryMove(new HexCoordinate(1, 0)), "Haritada komşu hexe yürünemedi.");

        EnemyNpc enemy = ForestRaider();
        var combat = new CombatService(new DiceRoller(new Random(7)));
        for (int round = 0; round < 100 && player.IsAlive && enemy.IsAlive; round++)
        {
            combat.Attack(player, enemy);
            if (enemy.IsAlive) combat.Attack(enemy, player);
        }
        Assert(!player.IsAlive || !enemy.IsAlive, "Savaş 100 turda bitmedi.");
        Assert(combat.Log.Count > 0 && combat.Log.All(x => x.Text.Contains("d20") || x.Text.StartsWith("Hasar")), "Savaş günlüğü zar ayrıntısı göstermiyor.");

        GameSession loaded = GameSession.FromSaveData(session.ToSaveData());
        Assert(loaded.Player.Class.SubclassId == rogue.SubclassId && loaded.CurrentHex == session.CurrentHex, "Kayıt sınıfı veya konumu korumadı.");
    }

    private static BiomeEnemyNpc ForestRaider() =>
        new("Orman Yağmacısı", "enemy.forest.raider", 13, 10, new FighterClass(), 12, Biome.Forest);

    private static void EquipmentSlotsAreValidated()
    {
        Weapon dagger = ItemCatalog.StartingWeapons.First();
        var set = new EquipmentSet();
        Assert(set.CanEquip(dagger, EquipmentSlot.MainHand), "Hançer ana ele takılabilmelidir.");
        Assert(!set.CanEquip(dagger, EquipmentSlot.Head), "Hançer baş yuvasına takılmamalıdır.");
    }

    private static void SaveRoundTripWorks()
    {
        string directory = Path.Combine(Path.GetTempPath(), "retro-rpg-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var service = new SaveGameService(directory);
            PlayerCharacter saved = Player("Kayıtçı");
            saved.Inventory.Add(new Consumable("İyileştirme İksiri", 10, 0.5, 6));
            GameSaveData expected = new GameSession(saved).ToSaveData();
            service.Save(expected);
            GameSaveData actual = service.Load();
            Assert(actual.Character.Name == expected.Character.Name, "Kayıt karakteri geri okunamadı.");
            PlayerCharacter loaded = GameSession.FromSaveData(actual).Player;
            Assert(loaded.Class is ChampionClass, "Kayıttan alt sınıf geri yüklenemedi.");
            Assert(loaded.Equipment.Get(EquipmentSlot.MainHand) is Weapon { AssetId: "dagger" } && loaded.DamageDie == 4,
                "Kayıttan takılı silah geri yüklenemedi.");
            Assert(loaded.Inventory.Find<Consumable>() is { Healing: 6 } && loaded.Inventory.Items.Count == 2,
                "Kayıttan envanter geri yüklenemedi.");
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    private static void OldSaveGetsStartingKit()
    {
        GameSaveData save = new GameSession(Player("Eski Kayıt")).ToSaveData();
        GameSaveData oldSave = save with { Version = 1, Character = save.Character with { Items = null } };
        PlayerCharacter loaded = GameSession.FromSaveData(oldSave).Player;
        Assert(loaded.Equipment.Get(EquipmentSlot.MainHand) is Weapon { AssetId: "greatsword" },
            "Eşyasız eski kayıt sınıfın başlangıç silahını almalıdır.");
        Assert(loaded.Inventory.Find<Consumable>() is not null, "Eşyasız eski kayıt iksir almalıdır.");
    }

    private static void WoundedPosesCoverCombatRoster()
    {
        string folder = Path.Combine("characters", "wounded-poses-v1");
        var hands = JsonNode.Parse(File.ReadAllText(Path.Combine(folder, "weapon-hands.json")))!;
        var ids = new HashSet<string>();
        foreach (var race in RaceCatalog.All)
        foreach (var gender in Enum.GetValues<Gender>())
        {
            string id = $"{race.Id}-{gender.ToString().ToLowerInvariant()}";
            ids.Add(id);
            Assert(hands[id] is JsonArray { Count: 3 }, $"{id} el ankrajları eksik.");
            foreach (var point in hands[id]!.AsArray())
                Assert((int)point!["X"]! is >= 4 and <= 249 && (int)point["Y"]! is >= 4 and <= 249, $"{id} el ankrajı sınır dışında.");
        }
        var catalog = EnemyCatalog.Load(Path.Combine("Content", "definitions", "enemies-v1.json"));
        foreach (var enemy in catalog.Enemies)
            ids.Add($"{enemy.Biome.ToString().ToLowerInvariant()}-{enemy.Id}");
        foreach (var battle in StoryCatalog.All.OfType<CombatStoryEvent>())
            ids.Add(Path.GetFileNameWithoutExtension(battle.EnemySprite).Replace("-idle-v1", ""));
        foreach (string id in ids)
        {
            string dodge = Path.Combine("characters", "combat-poses-v1", $"{id}-dodge.png");
            Assert(File.Exists(dodge) && PngSize(dodge) == (256, 256), $"Kaçınma karesi: {dodge}");
        }
        foreach (string id in ids)
        for (int stage = 1; stage <= 3; stage++)
        {
            string path = Path.Combine(folder, $"{id}-injured-{stage}.png");
            Assert(File.Exists(path) && PngSize(path) == (256, 256), $"Yaralı kare eksik veya ölçüsü yanlış: {path}");
        }
    }

    private static void EnemyAndTileAssetsResolve()
    {
        string root = Environment.CurrentDirectory;
        EnemyCatalog enemies = EnemyCatalog.Load(Path.Combine(root, "Content", "definitions", "enemies-v1.json"));
        Assert(enemies.Enemies.Count == 120, "Düşman tanımı sayısı 120 olmalıdır.");
        foreach (EnemyDefinition enemy in enemies.Enemies)
        {
            Assert(File.Exists(Path.Combine(root, enemies.SpritePath(enemy, "idle"))), $"{enemy.Id} sprite dosyası yok.");
            Assert(File.Exists(Path.Combine(root, enemies.TokenPath(enemy))), $"{enemy.Id} token dosyası yok.");
        }

        HexTilesetCatalog tiles = HexTilesetCatalog.Load(root);
        foreach (HexTile tile in HexMap.CreateDemoMap().Tiles.Values)
            Assert(File.Exists(Path.Combine(root, tiles.BaseTilePath(tile.Biome, tile.Coordinate))), $"{tile.Biome} karosu yok.");

        var session = new GameSession(Player("Temizleyen"));
        HexTile danger = session.Map.Tiles.Values.First(x => x.IsDangerous);
        session.ClearDanger(danger.Coordinate);
        GameSession loaded = GameSession.FromSaveData(session.ToSaveData());
        Assert(!loaded.Map.Get(danger.Coordinate)!.IsDangerous, "Temizlenen hex kayıttan sonra güvenli kalmalıdır.");
    }

    private static void AssetCatalogResolvesFiles()
    {
        AssetCatalog catalog = DefaultAssetCatalog.Create(Environment.CurrentDirectory);
        Assert(File.Exists(catalog.Resolve("dice.d20")), "D20 asset yolu çözülemedi.");
        Assert(File.Exists(catalog.Resolve("character.human.female")), "Karakter manifesti çözülemedi.");
        Assert(File.Exists(catalog.Resolve("ui.main-menu.background.wood-red-v1")), "Ahşap-kırmızı ana menü asseti çözülemedi.");
        Assert(File.Exists(catalog.Resolve("scene.combat.forest.pixel-v2")), "Piksel-art orman savaş sahnesi çözülemedi.");
        foreach (string id in catalog.Entries.Keys)
            Assert(File.Exists(catalog.Resolve(id)), $"Asset kataloğundaki dosya çözülemedi: {id}");
    }

    private static void ContentJsonLoads()
    {
        string path = Path.Combine(Environment.CurrentDirectory, "Content", "definitions", "game-data-v1.json");
        ContentDefinitionDocument data = new ContentDefinitionLoader().Load(path);
        Assert(data.Races.Count == 11 && data.Classes.Count == 12 && data.Subclasses.Count == 24, "İçerik sayıları beklenen değerlerde değil.");
    }

    private static void RuntimeAtlasSelectsFrame()
    {
        string root = Path.Combine(Environment.CurrentDirectory, "characters", "runtime-v1");
        string manifest = Path.Combine(root, "human", "female", "manifest.json");
        CharacterAtlasRuntime runtime = CharacterAtlasRuntime.Load(manifest, root);
        RuntimeFrame frame = runtime.Select(CharacterAnimation.Idle, Direction.South);
        Assert(File.Exists(runtime.ResolvePath(frame)), "Idle karakter karesi çözülemedi.");
    }

    private static void EquipmentAnchorsLoad()
    {
        string path = Path.Combine(Environment.CurrentDirectory, "assets", "final-production-v1", "equipment", "manifests", "equipment-runtime-v1.json");
        EquipmentAnchorCatalog anchors = EquipmentAnchorCatalog.Load(path);
        EquipmentAnchorProfile human = anchors.For("human", Gender.Female);
        Assert(human.Hands.ContainsKey(Direction.South) && anchors.Profiles.Count == 22, "Ekipman ankraj profilleri eksik.");
    }

    private static void BackgroundPathHasSevenStages()
    {
        BackgroundStageChoice[] choices = BackgroundCatalog.Stages
            .Select(stage => BackgroundCatalog.OptionsFor(stage)[1])
            .ToArray();
        CompositeBackground background = BackgroundCatalog.Create(choices);
        Assert(background.Choices.Count == 7, "Geçmiş yedi aşamadan oluşmalıdır.");
        Assert(background.Id.StartsWith("path/") && BackgroundCatalog.Find(background.Id).Choices.Count == 7,
            "Geçmiş yolu kimliğinden yeniden kurulamadı.");

        var player = new PlayerCharacter("Yolcu", Gender.Female, new HumanRace(), new ChampionClass(),
            background, new CharacterStats());
        GameSession loaded = GameSession.FromSaveData(new GameSession(player).ToSaveData());
        Assert(loaded.Player.Background.Id == background.Id && loaded.Player.Background.Choices.Count == 7,
            "Yedi aşamalı geçmiş kayıt ve yüklemede korunmadı.");
    }

    private static void EncounterCatalogIsComplete()
    {
        Assert(EncounterCatalog.All.Count == 50, "Encounter kataloğunda 50 kayıt olmalıdır.");
        Assert(EncounterCatalog.All.Select(x => x.EncounterId).Distinct().Count() == 50, "Encounter kimlikleri benzersiz olmalıdır.");
        Assert(EncounterCatalog.All.All(x => x is DiscoveryEncounter or TravelerEncounter or HazardEncounter),
            "Encounterlar WorldEncounter alt sınıflarından oluşmalıdır.");
        foreach (WorldEncounter encounter in EncounterCatalog.All)
            Assert(File.Exists(Path.Combine(Environment.CurrentDirectory, encounter.AssetPath)), $"Encounter görseli yok: {encounter.AssetPath}");
    }

    private static void LocationInheritanceWorks()
    {
        WorldLocation[] locations = [new VillageLocation("v", "Köy"), new TownLocation("t", "Kasaba"), new CastleLocation("c", "Kale")];
        Assert(locations.All(x => x.Services.Count >= 3), "Her yerleşimde en az üç hizmet olmalıdır.");
        Assert(locations[2] is CastleLocation && locations[2].Services.Contains(LocationService.Dungeon), "Kale zindan hizmetini taşımalıdır.");
        Assert(locations.All(x => File.Exists(Path.Combine(Environment.CurrentDirectory, x.SceneAsset))), "Yerleşim dış görünüşü eksik.");
        WorldLocation tower = WorldLocationCatalog.FindAt(HexMap.CreateDemoMap().Get(new HexCoordinate(-3, -5))!)!;
        Assert(tower is EyeTowerLocation && File.Exists(Path.Combine(Environment.CurrentDirectory, tower.SceneAsset)),
            "Göz Kulesi savaş sonrasında keşfedilebilir bir konum olmalıdır.");
    }

    private static void EyeTowerForcesCombat()
    {
        HexTile tower = HexMap.CreateDemoMap().Get(new HexCoordinate(-3, -5))!;
        Assert(tower.IsForcedCombat && tower.IsDangerous && !tower.IsLocked, "Göz Kulesi geçilebilir ve zorunlu savaş olmalıdır.");
    }

    private static void AttackVariantWorks()
    {
        PlayerCharacter attacker = Player("Varyant");
        PlayerCharacter defender = Player("Hedef");
        var combat = new CombatService(new FixedDiceRoller(10, 6));
        int before = defender.Health;
        AttackRoll roll = combat.Attack(attacker, defender, 5, 12, 2);
        Assert(roll.Damage is { Sides: 12, DieValue: 6, IsCritical: false }, "Ekran için gerçek hasar zarı kaybedildi.");
        var critical = new CombatService(new FixedDiceRoller(20, 3)).Attack(attacker, Player("Kritik hedef"), 0, 14);
        Assert(critical.Damage is { Sides: 14, DieValue: 3, IsCritical: true } damage && damage.Total == 6 + damage.Bonus,
            "Kritik çarpanı ham zar yüzünü değiştirdi.");
        var miss = new CombatService(new FixedDiceRoller(1)).Attack(attacker, defender);
        Assert(miss.Damage is null, "Iskada hasar zarı üretildi.");
        Assert(roll.Bonus == attacker.AttackBonus + 5 && defender.Health < before, "Özel saldırı isabet ve hasar ayarını uygulamalıdır.");
    }

    private static void EncounterChoicesHaveConsequences()
    {
        foreach (WorldEncounter encounter in EncounterCatalog.All)
        {
            Assert(encounter.Choices.Count == 2, $"{encounter.Name} iki seçenek taşımıyor.");
            Assert(encounter.Choices.All(x => x.Difficulty > 0 && x.Success.Summary.Length > 0 && x.Failure.Summary.Length > 0),
                $"{encounter.Name} seçenek sonuçları eksik.");
        }
    }

    private static void StartingStatsRoundTrip()
    {
        foreach (var type in ClassCatalog.Subclasses)
        {
            var hero = new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("human"), type,
                BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
            ItemCatalog.GiveStartingKit(hero);
            Assert(hero.EquippedWeapon?.AssetId == ItemCatalog.StartingWeaponFor(type.Id).AssetId, type.SubclassName);
            if (type.Id == "wizard")
            {
                int hit = hero.AttackBonus, damage = hero.DamageBonus;
                hero.Stats.Intelligence += 2;
                Assert(hero.AttackBonus == hit + 1 && hero.DamageBonus == damage + 1, "Zekâ savaş değerlerine yansımadı.");
            }
            var saved = new GameSession(hero).ToSaveData();
            var loaded = GameSession.FromSaveData(saved).Player;
            Assert((hero.DamageDie, hero.DamageBonus, hero.AttackBonus, hero.ArmorClass) ==
                (loaded.DamageDie, loaded.DamageBonus, loaded.AttackBonus, loaded.ArmorClass), type.SubclassId);
        }
    }

    private static void EncounterLevels()
    {
        var catalog = EnemyCatalog.Load(Path.Combine("Content", "definitions", "enemies-v1.json"));
        foreach (Biome biome in Enum.GetValues<Biome>())
        {
            if (biome == Biome.Corrupted) continue;
            for (int seed = -12; seed <= 12; seed++)
            {
                Assert(EnemyCatalog.GroupSize(biome, 10, seed, 2) == 1, "Erken grup savaşı");
                Assert(catalog.PickEncounter(biome, 10, seed, 2).Tier is "common" or "uncommon", "Erken seçkin düşman");
            }
        }
        Assert(EnemyCatalog.GroupSize(Biome.Forest, 7, 4, 3) == 2, "İkili grup çıkmalı.");
        Assert(EnemyCatalog.GroupSize(Biome.Forest, 7, 4, 5) == 3, "Üçlü grup çıkmalı.");
        Assert(EnemyCatalog.GroupSize(Biome.Corrupted, 7, 4, 1) == 3, "Mor bölge zor kalmalı.");
    }

    private static void MarketLimits()
    {
        var shop = new ShopService();
        var hero = Player("Gezgin");
        hero.Gold = 100;
        var torch = ShopCatalog.Market.Single(x => x.Id == "torch");
        Assert(shop.TryPurchase(hero, torch, out _), "Meşale alınamadı.");
        int gold = hero.Gold;
        Assert(!shop.TryPurchase(hero, torch, out _) && hero.Gold == gold, "İkinci meşaleye ücret kesildi.");
        var bread = ShopCatalog.Market.Single(x => x.Id == "ration");
        Assert(shop.TryPurchase(hero, bread, 2, out _) && hero.Gold == gold - 2, "Köy fiyatı korunmalı.");
        Assert(shop.TrySell(hero, hero.Inventory.Items.Last(), out _) && hero.Gold == gold, "Azık satışında hatalı bakiye.");
        foreach (var offer in ShopCatalog.Market.Concat(ShopCatalog.Blacksmith))
            if (offer.CreateItem().CanBeSold)
                Assert(shop.SellPrice(offer.CreateItem()) <= offer.Price * 80 / 100, offer.Name);
    }

    private static void LootFrequency()
    {
        int Count(string tier)
        {
            var enemy = EnemyCatalog.Create(new EnemyDefinition("qa", Biome.Plains, "Nöbetçi", tier));
            return Enumerable.Range(0, 1000).Count(seed => LootGenerator.Roll(enemy, 3, seed) != null);
        }
        Assert(Count("common") is >= 370 and <= 430, "Sıradan ganimet sıklığı");
        Assert(Count("elite") is >= 620 and <= 680, "Seçkin ganimet sıklığı");
    }

    private static void ShopCatalogsWork()
    {
        Assert(ShopCatalog.For(LocationService.Market).Count >= 6, "Pazar kataloğu eksik.");
        Assert(ShopCatalog.For(LocationService.Blacksmith).Count >= 8, "Demirci kataloğu eksik.");
        Assert(ShopCatalog.For(LocationService.Market).Concat(ShopCatalog.For(LocationService.Blacksmith))
            .All(x => x.Price > 0 && x.CreateItem() is Item), "Satın alma teklifleri geçerli eşya üretmelidir.");
        PlayerCharacter buyer = Player("Alıcı");
        buyer.Gold = 20;
        ShopOffer offer = ShopCatalog.Market[0];
        int itemCount = buyer.Inventory.Items.Count;
        Assert(new ShopService().TryPurchase(buyer, offer, out _) && buyer.Gold == 10 && buyer.Inventory.Items.Count == itemCount + 1,
            "Satın alma altını düşürüp eşyayı envantere eklemelidir.");
    }

    private static void EquipmentCanBeUnequipped()
    {
        PlayerCharacter player = Player("Çıkaran");
        Item weapon = player.Equipment.Get(EquipmentSlot.MainHand)!;
        Assert(player.Equipment.IsEquipped(weapon), "Başlangıç silahı takılı olmalıdır.");
        Assert(player.Equipment.Unequip(weapon) && player.Equipment.Get(EquipmentSlot.MainHand) is null,
            "Kuşanılan silah çıkarılamadı.");
    }

    private static void ShopCanBuyFromPlayer()
    {
        PlayerCharacter seller = Player("Satıcı");
        Item weapon = seller.Inventory.Items.OfType<Weapon>().First();
        int before = seller.Gold;
        var shop = new ShopService();
        Assert(shop.TrySell(seller, weapon, out _) && seller.Gold == before + shop.SellPrice(weapon),
            "Satış altını artırmalıdır.");
        Assert(!seller.Inventory.Items.Contains(weapon) && !seller.Equipment.IsEquipped(weapon),
            "Satılan eşya envanterden ve ekipmandan çıkarılmalıdır.");
    }

    private static void StartingKitsUseCharacterChoices()
    {
        BackgroundStageChoice[] noblePath = BackgroundCatalog.DefaultPath().ToArray();
        noblePath[(int)BackgroundStage.Family] = BackgroundCatalog.OptionsFor(BackgroundStage.Family)
            .First(x => x.Id == "family-nobles");
        var paladin = new PlayerCharacter("Soylu", Gender.Female, new HumanRace(), new DevotionPaladinClass(),
            BackgroundCatalog.Create(noblePath), new CharacterStats());
        ItemCatalog.GiveStartingKit(paladin, "story-slot-1");
        Assert(paladin.Equipment.Get(EquipmentSlot.MainHand) is Weapon { AssetId: "warhammer" },
            "Paladin savaş çekiciyle başlamalıdır.");
        Assert(paladin.Inventory.Items.OfType<QuestItem>().Any(x => x.QuestKey == "credential:noble"),
            "Soylu geçmiş aile mührü vermelidir.");
        Assert(paladin.Inventory.Items.OfType<QuestItem>().Any(x => x.QuestKey == "story:frontier-map"),
            "Hikâye seçimi hikâye eşyası vermelidir.");
    }

    private static void SocialAccessUsesApproaches()
    {
        Assert(AccessApproachCatalog.All.Count == 3 && AccessApproachCatalog.All.All(x => x is AccessApproach),
            "Sosyal yaklaşımlar ortak tabandan türemelidir.");
        BackgroundStageChoice[] noblePath = BackgroundCatalog.DefaultPath().ToArray();
        noblePath[(int)BackgroundStage.Family] = BackgroundCatalog.OptionsFor(BackgroundStage.Family)
            .First(x => x.Id == "family-nobles");
        var noble = new PlayerCharacter("Soylu", Gender.Female, new HumanRace(), new ChampionClass(),
            BackgroundCatalog.Create(noblePath), new CharacterStats());
        AccessApproach credential = AccessApproachCatalog.All.OfType<CredentialApproach>().Single();
        Assert(credential.CanAttempt(noble, LocationService.WarRoom) && credential.AutomaticSuccess(noble, LocationService.WarRoom),
            "Soylu kimliği savaş odasında geçerli olmalıdır.");
    }

    private static void EncounterUnlocksRoute()
    {
        var session = new GameSession(Player("Kaşif"));
        HexTile pass = session.Map.Get(new HexCoordinate(3, -2))!;
        Assert(pass.IsLocked && pass.LockReason is not null, "Dağ geçidi başlangıçta gerekçesiyle kilitli olmalıdır.");
        session.ApplyUnlock("unlock:mountain-pass");
        Assert(!pass.IsLocked && pass.LockReason is null, "Keşif sonucu dağ geçidini açmalıdır.");
    }

    private static void TerrainBarriersForceChokePoints()
    {
        var session = new GameSession(Player("Yolcu"));
        HashSet<HexCoordinate> expected =
        [
            new(2, -6), new(1, -5),
            new(-4, -4), new(-3, -4), new(-2, -4), new(0, -4),
            new(-3, -3), new(-2, -3)
        ];
        HashSet<HexCoordinate> actual = session.Map.Tiles.Values
            .Where(x => x.IsPermanentObstacle)
            .Select(x => x.Coordinate)
            .ToHashSet();

        Assert(actual.SetEquals(expected),
            "Haritadaki kalıcı engeller editörde kaydedilen sekiz mor biyom koordinatıyla aynı olmalıdır.");
        Assert(expected.All(x => session.Map.Get(x) is { IsLocked: true, IsPermanentObstacle: true }),
            "Seçilen her dağ hex'i rota bulmada gerçekten geçilmez olmalıdır.");
    }

    private static void EncounterRewardsAreThematic()
    {
        WorldEncounter monk = EncounterCatalog.All.First(x => x.EncounterId == "mountain-monk");
        Assert(monk.Choices[0].Success.Stat == BackgroundStat.Wisdom && monk.Choices[0].Success.GoldDelta == 0,
            "Keşiş öğüdü altın değil Bilgelik vermelidir.");
        WorldEncounter bridge = EncounterCatalog.All.First(x => x.EncounterId == "rope-bridge");
        Assert(bridge.Choices.All(x => x.Success.GoldDelta == 0 && x.Success.UnlockFlag is not null),
            "Köprüyü aşmak altın değil rota açmalıdır.");
    }

    // ------------------------------------------------------------------ Ana hikâye testleri

    private static void StorySelectionStartsPrologue()
    {
        Assert(StorySlotCatalog.Slots[0].Title == "Kader Yolları" && !StorySlotCatalog.Slots[0].IsLocked &&
               StorySlotCatalog.Slots.Skip(1).All(x => x.IsLocked), "Yalnız ilk yuva Kader Yolları olarak açık olmalıdır.");
        GameSession session = StorySession();
        StoryEvent? first = StoryDirector.ResumeEvent(session);
        Assert(first is { Id: StoryCatalog.PrologueId } && first.Scene.SequenceId == "caravan-prologue-v1",
            "Hikâye seçiminden sonra harita değil kervan prologu açılmalıdır.");
        Assert(session.Story.Chapter == 0 && !session.Story.PrologueCompleted, "Prolog bitmeden bölüm başlamamalıdır.");
    }

    private static void PrologueGivesBlackMapAndStartsQuest()
    {
        GameSession session = StorySession();
        session.TryMove(new HexCoordinate(1, 0));
        Assert(HasQuestItem(session, "story:frontier-map"), "Başlangıç paketi eski Sınır Yolu Haritası'nı vermelidir.");
        Play(session, StoryCatalog.PrologueId, "save-survivor", 20);
        Assert(session.Player.Inventory.Items.OfType<QuestItem>().Count(x => x.QuestKey == "story:black-map") == 1 &&
               !HasQuestItem(session, "story:frontier-map"), "Prolog tek bir Kara Harita Parçası vermeli ve eski haritanın yerine geçmelidir.");
        Assert(session.Story.IsActive(StoryCatalog.MainOne) && session.Story.Chapter == 1, "main-01-silinen-yol başlamalıdır.");
        Assert(session.CurrentHex == new HexCoordinate(0, 0), "Oyuncu Yeşilgeçit'te (0,0) başlamalıdır.");
        Assert(session.Story.Remembered is not null && session.Story.HasFlag("prologue:survivor-saved"),
            "Hatırlanan kişi ve prolog seçimi kaydedilmelidir.");
        Assert(StoryDirector.ResumeEvent(session) is null, "Prolog ikinci kez açılmamalıdır.");
    }

    private static void RememberedPersonFollowsBackgroundPriority()
    {
        (string[] Choices, string Type)[] cases =
        [
            (["turning-loss", "family-soldiers", "goal-protect"], "lost-friend"),
            (["turning-oath", "family-nobles"], "sworn-ward"),
            (["goal-protect"], "sworn-ward"),
            (["profession-guard", "family-nobles"], "forgotten-commander"),
            (["family-nobles", "profession-scribe"], "family-envoy"),
            (["profession-scribe", "childhood-caravan"], "lost-mentor"),
            (["childhood-caravan"], "caravan-leader"),
            ([], "lost-traveler")
        ];
        foreach ((string[] choices, string type) in cases)
        {
            RememberedPerson person = RememberedPerson.From(PathWith(choices));
            Assert(person.Type == type && person.Name.Length > 0 && person.Relation.Length > 0,
                $"{string.Join(",", choices)} geçmişi {type} üretmelidir; {person.Type} üretti.");
        }
        Assert(RememberedPerson.From(BackgroundCatalog.Find("soldier-family")).Type == "forgotten-commander",
            "Eski asker ailesi kaydı unutulan komutanı hatırlamalıdır.");
    }

    private static void WaystonesCompleteInAnyOrder()
    {
        GameSession session = ChapterTwoSession();
        Assert(StoryDirector.EventOnStep(session, StoryCatalog.SunSite, routeEnd: false) is null,
            "Yol Taşı olayı yalnız rota orada bitince açılmalıdır.");
        StoryEvent? sun = StoryDirector.EventOnStep(session, StoryCatalog.SunSite, routeEnd: true);
        Assert(sun?.Id == "waystone-sun-activation", "Güneş Taşı ilk sırada oynanabilmelidir.");
        Play(session, sun!.Id, "share", 20);
        Assert(Play(session, "waystone-root-activation", "cleanse", 20)?.Id == "broken-archive-message", "İkinci taş arşivi açmalıdır.");
        Assert(Play(session, "broken-archive-message", "continue") is null, "Arşiv mesajından sonra zincir sürmemelidir.");

        StoryEvent? fight = Play(session, "waystone-sky-activation", "seize");
        Assert(fight is CombatStoryEvent { Id: "sky-guardian-fight" }, "Muhafızla savaş seçimi gerçek savaşı açmalıdır.");
        StoryEvent? awakening = WinBattle(session, (CombatStoryEvent)fight!);
        Assert(awakening?.Id == "sky-waystone-seized", "Muhafız yenilince önce Gök Taşı'nın uyanışı oynamalıdır.");
        StoryEvent? gate = Play(session, awakening!.Id, "continue");
        Assert(gate?.Id == "purple-gate-opening", "Üçüncü taş mor kapı olayını açmalıdır.");

        Assert(new[] { StoryCatalog.RootQuest, StoryCatalog.SkyQuest, StoryCatalog.SunQuest }
                .All(x => session.Story.Quest(x).Status == QuestStatus.Completed), "Üç taş görevi tamamlanmalıdır.");
        Assert(session.Story.WaystoneMode("sun") == "share" && session.Story.WaystoneMode("root") == "cleanse" &&
               session.Story.WaystoneMode("sky") == "seize", "Her taşın karar modu kaydedilmelidir.");
        Assert(new[] { "story:waystone-root", "story:waystone-sky", "story:waystone-sun" }.All(x => HasQuestItem(session, x)),
            "Her taş kendi parçasını vermelidir.");
        Assert(session.Flags.ContainsKey("unlock:mountain-pass"), "Gök Taşı mevcut dağ geçidi bayrağını kullanmalıdır.");
    }

    private static void SecondWaystoneTriggersArchiveOnce()
    {
        GameSession session = ChapterTwoSession();
        Assert(Play(session, "waystone-root-activation", "bind", 20) is null, "İlk taş arşiv mesajını açmamalıdır.");
        StoryEvent? message = Play(session, "waystone-sun-activation", "faction-a");
        Assert(message?.Id == "broken-archive-message", "İkinci taş Kırık Arşiv mesajını açmalıdır.");
        Assert(message!.Scene is { SequenceId: "archive-gate-v1", FirstFrame: 0, FrameCount: 2 }, "Mesaj arşiv paketinin ilk iki karesini kullanmalıdır.");
        Play(session, message.Id, "continue");
        Assert(session.Story.Quest(StoryCatalog.ArchiveMessageQuest).Status == QuestStatus.Completed &&
               session.Story.HasFlag("archive:message"), "Arşiv görevi tamamlanmalıdır.");
        Assert(!message.CanTrigger(session), "Arşiv mesajı ikinci kez tetiklenmemelidir.");
        StoryEvent? third = Play(session, "waystone-sky-activation", "protect", 20);
        Assert(third?.Id == "purple-gate-opening", "Üçüncü taş arşiv mesajını değil mor kapıyı açmalıdır.");
    }

    private static void PurpleGateStaysClosedBeforeThreeStones()
    {
        GameSession session = ChapterTwoSession();
        Assert(session.Map.FindPath(session.CurrentHex, HexMap.EyeTower).Count == 0, "Başlangıçta kuleye rota olmamalıdır.");
        Play(session, "waystone-root-activation", "cleanse", 20);
        Play(session, "broken-archive-message", "continue", requireTrigger: false);
        Play(session, "waystone-sun-activation", "share", 20);
        Play(session, "broken-archive-message", "continue");
        Assert(session.Map.Get(HexMap.PurpleGate)!.IsLocked && HexMap.PurpleCorridor.All(x => session.Map.Get(x)!.IsLocked),
            "İki taşla mor kapı açılmamalıdır.");
        Assert(session.Map.FindPath(session.CurrentHex, HexMap.EyeTower).Count == 0, "İki taşla kuleye rota bulunmamalıdır.");
        Assert(session.Map.Get(HexMap.PurpleGate)!.LockReason!.Contains("Üç Yol Taşı"), "Kapı kilidi gerekçesini göstermelidir.");
    }

    private static void ThreeStonesOpenOnlySouthGate()
    {
        GameSession session = GateOpenSession();
        IReadOnlyList<HexCoordinate> path = session.Map.FindPath(new HexCoordinate(0, 0), HexMap.EyeTower);
        HashSet<HexCoordinate> allowed = [HexMap.PurpleGate, .. HexMap.PurpleCorridor, HexMap.EyeTower];
        Assert(path.Count > 0 && path.Contains(HexMap.PurpleGate), "Üç taştan sonra kuleye yalnız güney kapısından ulaşılmalıdır.");
        Assert(path.Where(x => session.Map.Get(x)!.Biome == Biome.Corrupted).All(allowed.Contains), "Rota mor bölgede yalnız kapı yolunu kullanmalıdır.");
        HexTile[] sealedBorder = session.Map.Tiles.Values
            .Where(x => x.Biome == Biome.Corrupted && !x.IsPermanentObstacle && !allowed.Contains(x.Coordinate)).ToArray();
        Assert(sealedBorder.Length >= 4 && sealedBorder.All(x => x.IsLocked && x.IsSealed), "Diğer mor sınırlar geçilmez kalmalıdır.");
        Assert(allowed.All(x => !session.Map.Get(x)!.IsDangerous), "Kapı yolunda rastgele savaş yerine sabit olaylar olmalıdır.");
        GameSession loaded = GameSession.FromSaveData(session.ToSaveData());
        Assert(!loaded.Map.Get(HexMap.PurpleGate)!.IsLocked && loaded.Story.PurpleGateOpen, "Mor kapı kayıttan sonra açık kalmalıdır.");
    }

    private static void FailedChecksNeverLockMainStory()
    {
        GameSession session = PrologueDoneSession();
        StoryEvent? alternative = Play(session, "redburg-archive", "persuade", 1);
        var mainOne = (MainQuest)session.Story.Quest(StoryCatalog.MainOne);
        Assert(alternative?.Id == "archive-alternative" && mainOne.Status == QuestStatus.Active && mainOne.UsingAlternative &&
               mainOne.ActiveObjective?.Id == "archive-alternative", "Arşiv başarısızlığı alternatif hedef açmalıdır.");
        Play(session, alternative!.Id, "plaque", 1);
        Assert(mainOne.Status == QuestStatus.Completed && session.Story.IsActive(StoryCatalog.RootQuest) && session.Player.IsAlive,
            "Alternatif kaynak başarısız olsa bile bölüm bitmeli ve taş görevleri açılmalıdır.");

        Play(session, "waystone-root-activation", "seize", 1);
        Assert(session.Story.Quest(StoryCatalog.RootQuest).Status == QuestStatus.Completed, "Başarısız taş kontrolü taşı kilitlememelidir.");

        StoryEvent fight = Play(session, "waystone-sky-activation", "seize")!;
        ((CombatStoryEvent)fight).Flee(session);
        Assert(StoryDirector.EventOnStep(session, StoryCatalog.SkySite, routeEnd: true)?.Id == "waystone-sky-activation",
            "Muhafız savaşından kaçış, taş seçeneklerini yeniden açmalıdır.");

        session.Player.ReceiveDamage(session.Player.Health - 1);
        new CostConsequence(health: -6).Apply(session);
        Assert(session.Player.Health == 1, "Hikâye bedeli oyuncuyu öldürmemelidir.");
    }

    // Üç mülteciye defterdeki adını verir. Harf sırası kadın, çancı ve çocuk için doğru (1) ya da yanlış (0) adı seçer.
    private static void NameRefugees(GameSession s, string right = "111", string first = "remember")
    {
        Play(s, "corrupted-refugees", first);
        foreach (var (id, name, i) in new[] { ("names-woman", "orsa", 0), ("names-man", "tavin", 1), ("names-child", "neva", 2) })
            if (first != "share" || i != 2) Play(s, id, right[i] == '1' ? name : "halvar");
        Play(s, "names-done", "close");
    }

    private static void RefugeeNames()
    {
        foreach (string right in new[] { "111", "110", "011", "100", "000" })
        foreach (string first in new[] { "remember", "share" })
        {
            var s = GateOpenSession();
            s.Player.Inventory.Add(new Consumable("Yol Azığı", 2, .2, 3));
            int found = right[..2].Count(x => x == '1') + (first == "share" || right[2] == '1' ? 1 : 0), bags = s.Player.Inventory.Items.OfType<Consumable>().Count(x => x.Name == "İyileştirme İksiri");
            NameRefugees(s, right, first);
            Assert(ErasedPeople.Returned(s) == found && s.Story.Quest(StoryCatalog.RefugeesQuest).Status == (found == 0 ? QuestStatus.Failed : QuestStatus.Completed), $"{right}/{first}: adlar");
            Assert(s.Story.TrustIn("refugees") == (found switch { 3 => 2, 0 => 0, _ => 1 }), $"{right}/{first}: güven");
            var patrol = StoryCatalog.Find("erased-patrol")!;
            Assert(patrol.Choices.Single(x => x.Id == "word").IsShown(s) == (right[1] == '1'), "Parolayı yalnız çancı verir.");
            Play(s, "erased-patrol", "oath", right[1] == '1' ? 20 : 1);
            if (right[1] == '1') Play(s, "patrol-order", first == "share" ? "rest" : "march");
            Assert(s.Story.HasFlag("ally:erased-patrol") == (right[1] == '1' && first != "share") && s.Story.Quest(StoryCatalog.PatrolQuest).Status == (right[1] == '1' ? QuestStatus.Completed : QuestStatus.Failed), $"{right}/{first}: devriye");
        }
    }

    private static void EyeBishopRunsOnce()
    {
        GameSession session = GateOpenSession();
        Assert(StoryDirector.EventOnStep(session, HexMap.PurpleGate, routeEnd: false)?.Id == "corrupted-refugees",
            "Kapıdan geçerken mülteci olayı oynamalıdır.");
        NameRefugees(session);
        Play(session, "erased-patrol", "word");
        Play(session, "patrol-order", "march");
        StoryEvent? bishop = Play(session, "memory-echo", "hold", 20);
        Assert(bishop?.Id == "eye-bishop-confrontation" && bishop.Scene.FrameMeaning == "eye-bishop",
            "Anı yankısından sonra Göz Piskoposu gelmeli ve frameMeanings karesini kullanmalıdır.");
        Assert(Play(session, bishop!.Id, "persuade", 20) is null, "İkna edilen Piskopos savaş açmamalıdır.");
        Assert(session.Story.Quest(StoryCatalog.BishopQuest).Status == QuestStatus.Completed, "Piskopos sonucu kaydedilmelidir.");
        Assert(StoryDirector.EventOnStep(session, StoryCatalog.BridgeSite, routeEnd: true) is null, "Piskopos olayı tekrar oynamamalıdır.");
        GameSession loaded = GameSession.FromSaveData(session.ToSaveData());
        Assert(StoryDirector.EventOnStep(loaded, StoryCatalog.BridgeSite, routeEnd: true) is null, "Kayıttan sonra da tekrar etmemelidir.");
    }

    private static void FirstVaelorFightIsScriptedDefeat()
    {
        GameSession session = TowerSession();
        var battle = (CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
        Assert(battle.CanTrigger(session) && battle.FateStrikeEventId == "tower-fall" && !battle.FleeAllowed,
            "İlk Vaelor savaşı kaçışsız scripted savaş olmalıdır.");
        EnemyNpc vaelor = battle.CreateEnemy(session);
        var combat = new CombatService(new FixedDiceRoller(15, 3));
        combat.Attack(session.Player, vaelor);
        Assert(vaelor.Health < vaelor.MaxHealth, "Oyuncu en az bir gerçek eylem yapabilmelidir.");
        session.Player.DefenseBonus = 30;
        EnemyTurnResult result = battle.EnemyTurn(session, vaelor, combat);
        Assert(result.Kind == EnemyTurnKind.ScriptedDefeat && !session.Player.IsAlive && session.Story.ScriptedDefeatPlayed,
            "Kaderin Hükmü AC'yi yok sayıp scripted yenilgi üretmelidir.");
        Assert(vaelor.IsAlive && session.Story.VaelorState == VaelorState.FirstVictory, "İlk savaşta Vaelor ölmemelidir.");
    }

    private static void ScriptedDefeatDoesNotOpenDeathScreen()
    {
        GameSession session = TowerSession();
        var battle = (CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
        EnemyTurnResult scripted = battle.EnemyTurn(session, battle.CreateEnemy(session), new CombatService(new FixedDiceRoller()));
        Assert(!scripted.OpensDeathScreen, "Scripted yenilgi ölüm ekranı açmamalıdır.");
        Assert(StoryDirector.Finish(session, battle) is ScriptedDefeatStoryEvent { Id: "tower-fall" } && !battle.SaveAfter,
            "Scripted yenilgiden sonra kuleden düşüş oynamalı ve can 0 iken kayıt alınmamalıdır.");

        GameSession normal = GateOpenSession();
        var bishop = (CombatStoryEvent)StoryCatalog.Find("eye-bishop-fight")!;
        normal.Player.ReceiveDamage(normal.Player.Health - 1);
        EnemyTurnResult real = bishop.EnemyTurn(normal, bishop.CreateEnemy(normal), new CombatService(new FixedDiceRoller(20, 6)));
        Assert(real.Kind == EnemyTurnKind.PlayerDown && real.OpensDeathScreen, "Gerçek savaştaki yenilgi normal ölüm sayılmalıdır.");
    }

    private static void RiderRevivalRestoresHealthAndGrantsArmor()
    {
        GameSession session = RevivedSession();
        Assert(session.Player.Health == session.Player.MaxHealth, "Süvari oyuncuyu tam canla diriltmelidir.");
        Assert(session.Player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor && session.Story.FatebreakerGranted,
            "Kaderbozan Zırhı verilmeli ve hikâye katmanında kuşanılmalıdır.");
        Assert(session.CurrentHex == StoryCatalog.BridgeSite && session.Story.IsActive(StoryCatalog.ReturnQuest),
            "Oyuncu kulenin dibinde uyanmalı ve dönüş görevi başlamalıdır.");
        StoryEvent rider = StoryCatalog.Find("rider-revival")!;
        Assert(rider.Pages.Contains(StoryCatalog.RiderLine) && rider.Scene.SequenceId == "rider-revival-v1",
            "Süvari yalnız istenen kısa mesajı söylemelidir.");
        foreach (StoryEvent other in StoryCatalog.All.Where(x => x != rider))
        {
            string text = string.Join(" ", other.Pages.Concat(other.AfterPages).Concat(other.Choices.Select(x => x.Label + x.SuccessText)));
            Assert(!text.Contains("Süvari", StringComparison.OrdinalIgnoreCase) && !text.Contains("süvari"),
                $"Kalpaklı Süvari {other.Id} olayında görünmemelidir.");
        }
        Assert(StoryDirector.ResumeEvent(session) is null && StoryCatalog.Find("tower-fall")!.CanTrigger(session) == false,
            "Diriltmeden sonra düşüş tekrar oynamamalıdır.");
    }

    private static void FatebreakerKeepsChestArmor()
    {
        PlayerCharacter player = Player("Zırhlı");
        var chain = new Armor("Zincir Gömlek", 30, 10, 2, EquipmentSlot.Torso);
        player.Inventory.Add(chain);
        player.Equipment.Equip(chain, EquipmentSlot.Torso);
        int before = player.ArmorClass;
        var session = new GameSession(player);
        new ItemConsequence(() => new FatebreakerArmor(), equip: true).Apply(session);
        Assert(player.Equipment.Get(EquipmentSlot.Torso) == chain && player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor,
            "Kaderbozan göğüs zırhını çıkarmamalıdır.");
        Assert(player.ArmorClass == before + 1, "Kaderbozan normal düşmanlara karşı yalnız +1 AC vermelidir.");

        string directory = Path.Combine(Path.GetTempPath(), "retro-rpg-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var saves = new SaveGameService(directory);
            saves.Save(session.ToSaveData());
            PlayerCharacter loaded = GameSession.FromSaveData(saves.Load()).Player;
            Assert(loaded.Equipment.Get(EquipmentSlot.Torso) is Armor { Name: "Zincir Gömlek" } &&
                   loaded.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor { LastStandCharges: 1 },
                "Kayıt iki zırhı da korumalıdır.");
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }

        foreach (CharacterRace race in RaceCatalog.All)
        {
            var wearer = new PlayerCharacter("Yolcu", Gender.Male, race, new ChampionClass(), BackgroundCatalog.Find("soldier-family"), new CharacterStats());
            var armor = new FatebreakerArmor();
            Assert(wearer.Equipment.CanEquip(armor, armor.Slot), $"{race.DisplayName} Kaderbozan Zırhı'nı kuşanabilmelidir.");
        }
        Assert(!new ShopService().TrySell(player, player.Inventory.Find<FatebreakerArmor>()!, out _), "Kaderbozan satılamamalıdır.");
    }

    private static void FatebreakerBlocksSecondFateStrike()
    {
        GameSession session = RevivedSession();
        session.Player.Equipment.Unequip(EquipmentSlot.StoryLayer);
        StoryEvent? back = StoryDirector.EventOnStep(session, HexMap.EyeTower, routeEnd: false);
        Assert(back is ScriptedDefeatStoryEvent { Id: "fatebreaker-return" } && back.Scene.SequenceId == "fatebreaker-return-v1",
            "Kuleye dönüş zırhlı dönüş sahnesini açmalıdır.");
        int health = session.Player.Health;
        StoryOutcome outcome = back!.Resolve(session, back.Choices[0], null);
        Assert(outcome.Success && session.Player.Health == health && session.Player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor,
            "Kaderbozan Zırhı ikinci Kaderin Hükmü'nü kırmalıdır.");

        session.Player.ReceiveDamage(session.Player.Health - 3);
        session.Player.ReceiveDamage(50);
        Assert(session.Player.Health == 1, "Zırh ölümcül darbeyi bir kez 1 CAN'da durdurmalıdır.");
        session.Player.ReceiveDamage(50);
        Assert(!session.Player.IsAlive, "Son direniş yalnız bir kez çalışmalıdır.");
    }

    private static void SecondVaelorFightIsWinnableWithNormalDeath()
    {
        GameSession session = FinalFightSession();
        var battle = (CombatStoryEvent)StoryDirector.ResumeEvent(session)!;
        Assert(battle.Id == "vaelor-final-fight" && !battle.FleeAllowed && battle.EnemyRemainsOnDefeat,
            "Gerçek final savaşı kaldığı yerden açılmalıdır.");
        EnemyNpc vaelor = battle.CreateEnemy(session);
        var combat = new CombatService(new FixedDiceRoller(20, 4, 20, 4, 20, 4));
        for (int i = 0; i < 3 && vaelor.IsAlive; i++)
            combat.Attack(session.Player, vaelor, battle.PlayerAttackBonus!(session), session.Player.DamageDie, battle.PlayerDamageBonus!(session));
        Assert(!vaelor.IsAlive, "İkinci Vaelor savaşı normal saldırılarla kazanılabilmelidir.");
        StoryEvent? next = WinBattle(session, battle);
        Assert(next is EndingStoryEvent && session.Story.VaelorState == VaelorState.Defeated && !session.Story.IsFinished,
            "Vaelor sıfır cana inince oyun bitmemeli, final kararı açılmalıdır.");
        Assert(session.Story.UnlockedEndings.Contains(EndingRules.Restore) && session.Story.UnlockedEndings.Contains(EndingRules.Destroy),
            "Genel finaller açılmalıdır.");

        GameSession losing = FinalFightSession();
        ((FatebreakerArmor)losing.Player.Equipment.Get(EquipmentSlot.StoryLayer)!).TryUseLastStand();
        losing.Player.ReceiveDamage(losing.Player.Health - 1);
        var finalBattle = (CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!;
        EnemyTurnResult death = finalBattle.EnemyTurn(losing, finalBattle.CreateEnemy(losing), new CombatService(new FixedDiceRoller(20, 6)));
        Assert(death.OpensDeathScreen && losing.Story.ActiveNodeId == "vaelor-final-fight",
            "Gerçek savaşta ölüm ölüm ekranını açmalı ve autosave final savaşından devam etmelidir.");
    }

    private static void OldSavesLoadIntoVersionFive()
    {
        string directory = Path.Combine(Path.GetTempPath(), "retro-rpg-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var saves = new SaveGameService(directory);
            GameSaveData current = new GameSession(Player("Eski")).ToSaveData();
            foreach (int version in new[] { 1, 2, 3, 4 })
            {
                GameSaveData old = current with
                {
                    Version = version,
                    Character = version == 1 ? current.Character with { Items = null } : current.Character
                };
                JsonObject json = JsonSerializer.SerializeToNode(old, JsonOptions.Default)!.AsObject();
                if (version <= 2) json.Remove("Story");
                if (version == 1) json["Character"]!.AsObject().Remove("Items");
                json["Character"]!.AsObject().Remove("Level");
                json["Character"]!.AsObject().Remove("Experience");
                json["Character"]!.AsObject().Remove("PowerPoints");
                if (json["Character"]!["Items"] is JsonArray oldItems)
                    foreach (JsonNode? node in oldItems)
                        if (node is JsonObject item) { item.Remove("Rarity"); item.Remove("Bonus"); }
                Directory.CreateDirectory(directory);
                File.WriteAllText(Path.Combine(directory, "slot-1.json"), json.ToJsonString());

                GameSession loaded = GameSession.FromSaveData(saves.Load());
                if (version <= 2)
                {
                    Assert(loaded.Story.CompletedEvents.Count == 0 && loaded.Story.Quests.Values.All(x => x.Status == QuestStatus.NotStarted),
                        $"Sürüm {version} kaydı güvenli hikâye varsayılanlarıyla açılmalıdır.");
                    Assert(StoryDirector.ResumeEvent(loaded)?.Id == StoryCatalog.PrologueId, $"Sürüm {version} kaydı prologdan başlamalıdır.");
                }
                Assert(loaded.ToSaveData() is { Version: 5, Story: not null }, "Yeni kayıt sürüm 5 olmalıdır.");
                Assert(loaded.Player is { Level: 1, Experience: 0 } && loaded.Player.PowerPoints == loaded.Player.MaxPowerPoints,
                    $"Sürüm {version} kaydı güvenli gelişim varsayılanlarıyla açılmalıdır.");
                Assert(loaded.Player.Equipment.Get(EquipmentSlot.MainHand) is Weapon, $"Sürüm {version} kaydı silahı korumalı veya başlangıç paketi almalıdır.");
            }
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    private static void SaveLoadDoesNotRepeatOneShotEvents()
    {
        string directory = Path.Combine(Path.GetTempPath(), "retro-rpg-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            var saves = new SaveGameService(directory);
            GameSession revived = RevivedSession();
            saves.Save(revived.ToSaveData());
            GameSession loaded = GameSession.FromSaveData(saves.Load());
            Assert(loaded.Story.PrologueCompleted && StoryDirector.ResumeEvent(loaded) is null, "Prolog kayıttan sonra tekrar açılmamalıdır.");
            Assert(StoryDirector.EventOnStep(loaded, HexMap.PurpleGate, routeEnd: true) is null &&
                   StoryDirector.EventOnStep(loaded, StoryCatalog.BridgeSite, routeEnd: true) is null,
                "Mor bölge olayları kayıttan sonra tekrar etmemelidir.");
            Assert(StoryDirector.EventOnStep(loaded, HexMap.EyeTower, routeEnd: true)?.Id == "fatebreaker-return" &&
                   loaded.Story.ScriptedDefeatPlayed, "Scripted yenilgi kayıttan sonra tekrar oynamamalıdır.");
            Assert(loaded.Story.Remembered == revived.Story.Remembered && loaded.Story.TrustIn("swamp") == revived.Story.TrustIn("swamp") &&
                   loaded.Story.Quests.Values.All(x => x.Status == revived.Story.Quest(x.Id).Status) &&
                   loaded.Story.WaystoneMode("root") == revived.Story.WaystoneMode("root"),
                "Görev, güven, karar ve hatırlanan kişi kayıtta korunmalıdır.");

            GameSession beforeFinal = FinalFightSession();
            saves.Save(beforeFinal.ToSaveData());
            Assert(StoryDirector.ResumeEvent(GameSession.FromSaveData(saves.Load()))?.Id == "vaelor-final-fight",
                "Final savaşı öncesi autosave doğrudan savaşa dönmelidir.");
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    private static void AllFourEndingsAreReachable()
    {
        (string Ending, VaelorState Fate)[] cases =
        [
            (EndingRules.Restore, VaelorState.Killed),
            (EndingRules.Share, VaelorState.Persuaded),
            (EndingRules.Destroy, VaelorState.Imprisoned),
            (EndingRules.Watcher, VaelorState.Killed)
        ];
        foreach ((string endingId, VaelorState fate) in cases)
        {
            GameSession session = DefeatedVaelorSession(compromise: true);
            EndingStoryEvent ending = StoryCatalog.Endings.Single(x => x.EndingId == endingId);
            Assert(session.Story.UnlockedEndings.Contains(endingId), $"{endingId} uygun duruma açılmalıdır.");
            StoryOutcome outcome = StoryDirector.ChooseEnding(session, fate, ending);
            Assert(session.Story.ChosenEnding == endingId && session.Story.IsFinished && session.Story.VaelorState == fate &&
                   outcome.Text.Length > 40 && session.Story.Quest(StoryCatalog.FinalChoiceQuest).Status == QuestStatus.Completed,
                $"{endingId} finali seçilebilmeli ve epilog üretmelidir.");
            Assert(StoryDirector.ResumeEvent(session) is null, "Biten hikâye kayıttan sonra yeniden başlamamalıdır.");
        }
        GameSession watcher = DefeatedVaelorSession(compromise: false);
        StoryDirector.ChooseEnding(watcher, VaelorState.Killed, StoryCatalog.Endings.Single(x => x.EndingId == EndingRules.Watcher));
        Assert(EndingRules.Epilogue(watcher, EndingRules.Watcher).Contains("Gözcü") || EndingRules.Epilogue(watcher, EndingRules.Watcher).Contains("hükümdar"),
            "Yeni Gözcü epilogu sınıf, amaç ve kararlardan ton almalıdır.");
    }

    private static void ShareEndingRequiresCompromiseAndTrust()
    {
        GameSession session = DefeatedVaelorSession(compromise: false);
        EndingStoryEvent share = StoryCatalog.Endings.Single(x => x.EndingId == EndingRules.Share);
        Assert(!share.IsUnlocked(session.Story) && !session.Story.UnlockedEndings.Contains(EndingRules.Share),
            "Zorla alınan taşlarla paylaştırma finali açılmamalıdır.");
        Assert(Throws(() => StoryDirector.ChooseEnding(session, VaelorState.Killed, share)), "Kilitli final seçilememelidir.");
        session.Story.AddTrust("swamp", 5);
        session.Story.AddTrust("desert", 5);
        Assert(!share.IsUnlocked(session.Story), "Güven tek başına yetmemeli; uzlaşmacı taş kararları da gerekir.");
        Assert(!EndingRules.CanPersuadeVaelor(session.Story) || session.Story.PrisonerRescued,
            "Vaelor'u ikna etmek tanık veya uzlaşma gerektirmelidir.");
        Assert(DefeatedVaelorSession(compromise: true).Story.UnlockedEndings.Contains(EndingRules.Share),
            "Uzlaşma ve yüksek güvenle paylaştırma finali açılmalıdır.");
    }

    private static void CinematicFramesResolveToRealFiles()
    {
        string root = Environment.CurrentDirectory;
        CinematicLibrary library = CinematicLibrary.Load(root);
        string[] expected = ["caravan-prologue-v1", "root-waystone-v1", "sky-waystone-v1", "sun-waystone-v1", "archive-gate-v1",
            "corrupted-region-v1", "fate-lens-v1", "endings-v1", "tower-fall-v1", "rider-revival-v1", "fatebreaker-return-v1"];
        Assert(expected.All(x => library.Sequences.Any(s => s.Id == x)) && library.Sequences.Sum(x => x.Frames.Count) == 46,
            "İki manifest 11 dizi ve 46 kare vermelidir.");
        foreach (string frame in library.Sequences.SelectMany(x => x.Frames))
        {
            string path = Path.Combine(root, frame);
            Assert(frame.EndsWith(".png") && File.Exists(path), $"Sinematik kare yok: {frame}");
            Assert(PngSize(path) == (800, 800), $"Sinematik kare 800x800 değil: {frame}");
        }
        foreach (StoryEvent story in StoryCatalog.All)
        {
            IReadOnlyList<string> frames = library.FramesFor(story.Scene);
            Assert(frames.Count > 0 && frames.All(x => File.Exists(Path.Combine(root, x))), $"{story.Id} sahnesi çözülemedi.");
            // Yoldaş sahneleri sayfalarını kendi ekranında, tek resmin üstünde çevirir.
            Assert(story is CompanionScene || story.Scene.ChoiceFrame < frames.Count && story.Pages.Count <= story.Scene.ChoiceFrame + 1 &&
                   story.AfterPages.Count <= frames.Count - 1 - story.Scene.ChoiceFrame,
                $"{story.Id} sayfa ve kare sayısı uyuşmuyor; fazla sayfa ekranda hiç görünmez.");
            if (story is CombatStoryEvent battle)
                Assert(File.Exists(Path.Combine(root, battle.EnemySprite)) && File.Exists(Path.Combine(root, battle.EnemyAttackSprite)),
                    $"{story.Id} düşman görseli yok.");
        }
        string[] finalStoryAssets =
        [
            "items/item-pack-01/icons/armor/25-fatebreaker-armor-v1.png",
            "assets/final-production-v6/equipment/wearables/story/fatebreaker/south/fatebreaker-story-layer-south-idle-v1.png"
        ];
        Assert(finalStoryAssets.All(x => File.Exists(Path.Combine(root, x)) && PngSize(Path.Combine(root, x)) == (256, 256)),
            "Kaderbozan final ikon veya ekipman katmanı eksik ya da 256x256 değil.");
        for (int i = 0; i < StoryCatalog.Endings.Count; i++)
            Assert(library.FramesFor(StoryCatalog.Endings[i].Scene)[0].EndsWith($"endings-frame-0{i}-v1.png"),
                $"{StoryCatalog.Endings[i].Title} doğru final karesini kullanmalıdır.");
    }

    private static void SkyAwakeningPlaysOnlyAfterGuardianVictory()
    {
        GameSession session = ChapterTwoSession();
        StoryEvent sky = StoryCatalog.Find("waystone-sky-activation")!;
        StoryEvent awakening = StoryCatalog.Find("sky-waystone-seized")!;
        Assert(!sky.Choices.Single(x => x.Id == "seize").PlaysAfterFrames && sky.Choices.Where(x => x.Id != "seize").All(x => x.PlaysAfterFrames),
            "Yalnız muhafızla savaş seçimi uyanış karelerini savaştan önce oynatmamalıdır.");

        StoryEvent? fight = Play(session, sky.Id, "seize");
        Assert(fight is CombatStoryEvent { Id: "sky-guardian-fight" } && session.Story.WaystoneMode("sky") is null &&
               !HasQuestItem(session, "story:waystone-sky") && !awakening.CanTrigger(session),
            "Savaş seçimi taşı uyandırmamalı; uyanış savaştan önce tetiklenmemelidir.");

        ((CombatStoryEvent)fight!).Flee(session);
        Assert(!awakening.CanTrigger(session) && session.Story.IsActive(StoryCatalog.SkyQuest) &&
               StoryDirector.EventOnStep(session, StoryCatalog.SkySite, routeEnd: true) == sky,
            "Kaçışta uyanış oynamamalı ve taş seçenekleri yeniden açılmalıdır.");

        StoryEvent? next = WinBattle(session, (CombatStoryEvent)Play(session, sky.Id, "seize")!);
        Assert(next == awakening && awakening.Scene is { SequenceId: "sky-waystone-v1", FirstFrame: 1, FrameCount: 3 } &&
               awakening.Pages.SequenceEqual(sky.AfterPages) && session.Story.WaystoneMode("sky") == "seize",
            "Uyanış kareleri ve metinleri muhafız yenildikten sonra oynamalıdır.");
        Play(session, awakening.Id, "continue");
        Assert(!awakening.CanTrigger(session) && StoryDirector.EventOnStep(session, StoryCatalog.SkySite, routeEnd: true) is null,
            "Uyanış bir kez oynamalı ve Gök Taşı tekrar açılmamalıdır.");
    }

    private static void RefugeeTrustDoesNotUnlockShareEnding()
    {
        Assert(EndingRules.TrustRegions.SequenceEqual(["swamp", "mountain", "desert"]), "Sayılan güven bölgeleri yalnız taş bölgeleri olmalıdır.");
        GameSession session = ChapterTwoSession();
        Play(session, "waystone-root-activation", "cleanse", 20);
        Play(session, "waystone-sun-activation", "share", 1);
        Play(session, "broken-archive-message", "continue");
        WinBattle(session, (CombatStoryEvent)Play(session, "waystone-sky-activation", "seize")!);
        Play(session, "sky-waystone-seized", "continue");
        Play(session, "purple-gate-opening", "continue");
        NameRefugees(session);
        StoryProgress story = session.Story;
        Assert(story.TrustIn("refugees") >= EndingRules.HighTrust && story.TrustIn("swamp") >= EndingRules.HighTrust &&
               story.TrustIn("desert") < EndingRules.HighTrust && story.TrustIn("mountain") < EndingRules.HighTrust &&
               EndingRules.CompromiseCount(story) == 2, "Test durumu: iki uzlaşma kararı, mülteciler ve tek taş bölgesinde güven.");

        EndingConsequence.UnlockAvailable().Apply(session);
        Assert(EndingRules.HighTrustRegions(story) == 1 && !EndingRules.CanShare(story) && !story.UnlockedEndings.Contains(EndingRules.Share),
            "Mülteci güveni bölge sayılmamalı; mülteciler + tek bölge paylaştırma finalini açmamalıdır.");
        story.AddTrust("greenford", 5);
        Assert(!EndingRules.CanShare(story), "Yeşilgeçit güveni de taş bölgesi sayılmamalıdır.");
        story.AddTrust("desert", 1);
        EndingConsequence.UnlockAvailable().Apply(session);
        Assert(EndingRules.CanShare(story) && story.UnlockedEndings.Contains(EndingRules.Share),
            "İkinci taş bölgesi yüksek güvene ulaşınca paylaştırma açılmalıdır.");
    }

    // Prologdan finale kadar her olayı tek oturumda oynatır. Hedeflere haritadaki gibi BFS rotasıyla
    // adım adım yürünür ve olaylar aynı tetik kurallarıyla (han, ÇEVREYİ ARA, geçiş, varış, zincir) açılır.
    private static void FullStoryPlaysFromPrologueToEnding()
    {
        GameSession session = StorySession();
        var played = new List<string>();
        var chapters = new List<int> { session.Story.Chapter };
        var plan = new Dictionary<string, (string Choice, int Roll)>
        {
            [StoryCatalog.PrologueId] = ("save-survivor", 20),
            ["greenford-witness"] = ("survivor", 0),
            ["caravan-wreck-search"] = ("search", 20),
            ["redburg-archive"] = ("persuade", 1),
            ["archive-alternative"] = ("officer", 20),
            ["waystone-root-activation"] = ("cleanse", 20),
            ["waystone-sun-activation"] = ("share", 20),
            ["waystone-sky-activation"] = ("seize", 0),
            ["corrupted-refugees"] = ("remember", 0),
            ["names-woman"] = ("orsa", 0),
            ["names-man"] = ("tavin", 0),
            ["names-child"] = ("neva", 0),
            ["erased-patrol"] = ("oath", 20),
            ["memory-echo"] = ("hold", 20),
            ["eye-bishop-confrontation"] = ("fight", 0),
            ["tower-prison"] = ("name", 20),
            ["fate-lens-chamber"] = ("share", 0),
            ["rider-revival"] = ("armor", 0)
        };

        // Bir olayı ve ardından gelen zinciri oynatır; finale gelirse final olayını döndürür.
        EndingStoryEvent? RunChain(StoryEvent? story)
        {
            while (story is not null and not EndingStoryEvent)
            {
                Assert(story.CanTrigger(session), $"{story.Id} sırası geldiğinde tetiklenemedi.");
                StoryDirector.Begin(session, story);
                played.Add(story.Id);
                if (story is CombatStoryEvent battle) Fight(session, battle);
                else
                {
                    (string choiceId, int roll) = plan.GetValueOrDefault(story.Id, (story.Choices[0].Id, 20));
                    StoryChoice choice = story.Choices.Single(x => x.Id == choiceId);
                    Assert(choice.IsAvailable(session), $"{story.Id} için {choiceId} seçilemiyor.");
                    D20Roll? d20 = choice.Check is StoryCheck check
                        ? new FixedDiceRoller(roll).RollD20(SkillCheckStoryEvent.CheckBonus(session, check))
                        : null;
                    story.Resolve(session, choice, d20);
                }
                story = StoryDirector.Finish(session, story);
                chapters.Add(session.Story.Chapter);
            }
            return story as EndingStoryEvent;
        }

        RunChain(StoryDirector.ResumeEvent(session));
        Assert(session.CurrentHex == StoryCatalog.Greenford, "Prolog Yeşilgeçit'te bitmelidir.");
        RunChain(StoryDirector.EventAtInn(session, "greenford"));
        Assert(Travel(session, StoryCatalog.CaravanWreck) is null, "Kervan enkazı geçişte değil ÇEVREYİ ARA ile açılmalıdır.");
        RunChain(StoryDirector.EventOnSearch(session, StoryCatalog.CaravanWreck));
        RunChain(Travel(session, StoryCatalog.Redburg));
        RunChain(Travel(session, StoryCatalog.RootSite));
        RunChain(Travel(session, StoryCatalog.SunSite));
        RunChain(Travel(session, StoryCatalog.SkySite));
        Assert(session.Story.PurpleGateOpen, "Üç taştan sonra mor kapı açık olmalıdır.");

        EndingStoryEvent? ending = null;
        for (int leg = 0; leg < 8 && ending is null; leg++)
        {
            StoryEvent? found = Travel(session, HexMap.EyeTower);
            Assert(found is not null, "Kuleye giden yolda sıradaki hikâye olayı bulunamadı.");
            ending = RunChain(found);
        }
        Assert(ending is not null, "Hikâye final kararına ulaşmadı.");
        StoryOutcome finale = StoryDirector.ChooseEnding(session, VaelorState.Persuaded,
            StoryCatalog.Endings.Single(x => x.EndingId == EndingRules.Share));
        chapters.Add(session.Story.Chapter);

        string[] expected =
        [
            StoryCatalog.PrologueId, "greenford-witness", "caravan-wreck-search", "redburg-archive", "archive-alternative",
            "waystone-root-activation", "waystone-sun-activation", "broken-archive-message", "waystone-sky-activation",
            "sky-guardian-fight", "sky-waystone-seized", "purple-gate-opening", "corrupted-refugees", "names-woman", "names-man", "names-child", "names-done",
            "erased-patrol", "patrol-order", "memory-echo", "eye-bishop-confrontation", "eye-bishop-fight", "tower-gate-rest", "tower-archive", "tower-prison",
            "fate-lens-chamber", "vaelor-first-fight", "tower-fall", "rider-revival", "fatebreaker-return",
            "vaelor-second-form", "vaelor-final-fight"
        ];
        Assert(played.SequenceEqual(expected), $"Olay sırası beklenenden farklı: {string.Join(" > ", played)}");
        Assert(StoryCatalog.CampaignEvents.Where(x => x is not EndingStoryEvent).All(x => played.Contains(x.Id)),
            "Finaller dışındaki bütün hikâye olayları oynanmalıdır.");
        Assert(chapters[0] == 0 && chapters[^1] == 5 && chapters.Zip(chapters.Skip(1)).All(x => x.First <= x.Second),
            "Bölümler 0'dan 5'e geri gitmeden ilerlemelidir.");
        Assert(session.Story.Quests.Values.Where(x => x is not FlourCartQuest and not MineQuest and not AshQuest and not PostQuest and not PassQuest and not LampQuest and not TollQuest and not BellQuest and not RootsQuest
            && x.Id is not (ThirdVerse.Key or FathersHouse.Key or CompanionQuests.Roll or CompanionQuests.Bottle)).All(x => x.Status == QuestStatus.Completed), "Ana hikâye rotasındaki bütün görevler tamamlanmalıdır.");
        Assert(session.Story.Quests.Values.OfType<TollQuest>().All(x => x.Status == QuestStatus.NotStarted), "Akhuş bağımsız kalmalı.");
        Assert(session.Story.Quests.Values.OfType<LampQuest>().All(x => x.Status == QuestStatus.NotStarted), "Fenerli Maden bağımsız kalmalı.");
        Assert(session.Story.Quests.Values.OfType<PassQuest>().All(x => x.Status == QuestStatus.NotStarted), "Geçit bağımsız kalmalı.");
        Assert(session.Story.Quests.Values.OfType<PostQuest>().All(x => x.Status == QuestStatus.NotStarted), "Manastır bağımsız kalmalı.");
        Assert(session.Story.Quests.Values.OfType<AshQuest>().All(x => x.Status == QuestStatus.NotStarted), "Kül Yaylası bağımsız kalmalı.");
        Assert(session.Story.Quests.Values.OfType<MineQuest>().All(x => x.Status == QuestStatus.NotStarted), "Ocaklar bağımsız kalmalı.");
        Assert(session.Story.Quest(FlourCartQuest.Key).Status == QuestStatus.NotStarted, "Fırıncıyla konuşmadan yan görev başlamamalı.");
        Assert(session.Story.IsFinished && session.Story.ChosenEnding == EndingRules.Share && session.Story.VaelorState == VaelorState.Persuaded &&
               finale.Text.Length > 40, "Paylaştırma finali seçilmeli ve epilog üretmelidir.");
        Assert(session.Player.IsAlive && session.Player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor &&
               new[] { "story:black-map", "story:waystone-root", "story:waystone-sky", "story:waystone-sun" }.All(x => HasQuestItem(session, x)) &&
               !HasQuestItem(session, "story:frontier-map"), "Görev eşyaları ve Kaderbozan Zırhı envanterde olmalıdır.");

        GameSession loaded = GameSession.FromSaveData(JsonRoundTrip(session.ToSaveData()));
        Assert(StoryDirector.ResumeEvent(loaded) is null && loaded.Story.ChosenEnding == EndingRules.Share &&
               loaded.Story.CompletedEvents.Count == session.Story.CompletedEvents.Count,
            "Biten hikâye kayıttan aynen yüklenmeli ve yeniden başlamamalıdır.");
    }

    // ------------------------------------------------------------------ Hikâye test yardımcıları

    // Oyunla aynı yol noktalarında geçiş ve varış olaylarını dene.
    private static StoryEvent? Travel(GameSession session, HexCoordinate target)
    {
        var roads = RoadNetwork.World;
        var path = roads.FindPath(session.RoadNode, roads.Stop(target), session.Map);
        Assert(path.Count > 1, $"{session.CurrentHex} konumundan {target} hedefine yürüyüş rotası yok.");
        for (int i = 1; i < path.Count; i++)
        {
            HexCoordinate previous = session.CurrentHex;
            Assert(session.StepOnRoad(path[i]), $"{path[i]} yol noktasına yürünemedi.");
            if (i < path.Count - 1 && previous == session.CurrentHex) continue;
            // İsteğe bağlı yoldaş karşılaşmaları CompanionTests içindedir, ana yol onlarsız da tamamlanır.
            if (StoryDirector.EventOnStep(session, session.CurrentHex, i == path.Count - 1) is StoryEvent story and not CompanionScene) return story;
        }
        return null;
    }

    // Sabit zarla hikâye savaşı: oyuncu her tur doğal 20 atar, düşman doğal 1 ile ıskalar.
    // Scripted savaşta düşman sırası Kaderin Hükmü'dür ve savaş orada biter.
    private static void Fight(GameSession session, CombatStoryEvent battle)
    {
        EnemyNpc enemy = battle.CreateEnemy(session);
        for (int round = 0; round < 30; round++)
        {
            int die = session.Player.DamageDie;
            new CombatService(new FixedDiceRoller(20, die)).Attack(session.Player, enemy,
                battle.PlayerAttackBonus?.Invoke(session) ?? 0, die, battle.PlayerDamageBonus?.Invoke(session) ?? 0);
            if (!enemy.IsAlive)
            {
                battle.Victory(session);
                return;
            }
            EnemyTurnResult turn = battle.EnemyTurn(session, enemy, new CombatService(new FixedDiceRoller(1)));
            if (turn.Kind == EnemyTurnKind.ScriptedDefeat) return;
            Assert(!turn.OpensDeathScreen, $"{battle.Id} sırasında oyuncu öldü.");
        }
        throw new InvalidOperationException($"{battle.Id} 30 turda bitmedi.");
    }

    private static GameSaveData JsonRoundTrip(GameSaveData data) =>
        JsonSerializer.Deserialize<GameSaveData>(JsonSerializer.Serialize(data, JsonOptions.Default), JsonOptions.Default)!;

    // Ekranın yaptığını aynen yapar: başlat, (gerekirse sabit zarla) çöz, bitir ve sıradaki olayı döndür.
    private static StoryEvent? Play(GameSession session, string eventId, string choiceId, int roll = 0, bool requireTrigger = true)
    {
        StoryEvent story = StoryCatalog.Find(eventId) ?? throw new InvalidOperationException($"Olay yok: {eventId}");
        if (requireTrigger) Assert(story.CanTrigger(session), $"{eventId} şu anda tetiklenemiyor.");
        else if (!story.CanTrigger(session)) return null;
        StoryDirector.Begin(session, story);
        StoryChoice choice = story.Choices.First(x => x.Id == choiceId);
        D20Roll? d20 = choice.Check is StoryCheck check
            ? new FixedDiceRoller(roll).RollD20(SkillCheckStoryEvent.CheckBonus(session, check))
            : null;
        story.Resolve(session, choice, d20);
        return StoryDirector.Finish(session, story);
    }

    private static StoryEvent? WinBattle(GameSession session, CombatStoryEvent battle)
    {
        battle.Victory(session);
        return StoryDirector.Finish(session, battle);
    }

    private static void VisitMine(GameSession session, HexCoordinate target, string expected)
    {
        var path = session.Map.FindPath(session.CurrentHex, target);
        Assert(path.Count > 0, $"Yol bulunamadı: {target}");
        foreach (var step in path.Skip(1)) Assert(session.TryMove(step), "Rota kesildi.");
        Assert(StoryDirector.EventOnStep(session, target, true)?.Id == expected, $"Olay tetiklenmedi: {expected}");
    }

    private static StoryEvent? RingBells(GameSession session, string tune)
    {
        var bells = (MineBells)StoryCatalog.Find("mine-bells")!;
        StoryDirector.Begin(session, bells);
        bells.Resolve(session, new StoryChoice(tune, "", "", []), null);
        return StoryDirector.Finish(session, bells);
    }

    // Grum’la tanışır ve üç işi bitirir; çan salonu ancak bundan sonra açılır.
    private static GameSession MineReady(string wagon, string winch)
    {
        var s = PrologueDoneSession();
        Play(s, "mine-notice", "take");
        Assert(StoryDirector.Markers(s).Any(x => x.Hex == SlateMines.Entrance), "İlan ocağı işaretlemeli.");
        VisitMine(s, SlateMines.Entrance, "mine-arrival");
        Play(s, "mine-arrival", "help");
        var echo = s.Story.Quest(SlateMines.Echo);
        VisitMine(s, SlateMines.Hall, "mine-hall-shut");
        VisitMine(s, SlateMines.Cistern, "mine-song-wait");
        VisitMine(s, SlateMines.Rails, "mine-switch");
        Play(s, "mine-switch", wagon);
        Assert(echo.Status == QuestStatus.NotStarted, "Sarnıç işi erken başladı.");
        VisitMine(s, SlateMines.Cistern, "mine-song-wait");
        VisitMine(s, SlateMines.Cage, "mine-winch");
        Play(s, "mine-winch", winch, 1);
        Assert(echo.Status == QuestStatus.Active, "Vinç ve vagon bitince sarnıç açılmalı.");
        VisitMine(s, SlateMines.Hall, "mine-hall-shut");
        VisitMine(s, SlateMines.Cistern, "mine-song");
        Play(s, "mine-song", "listen");
        Assert(s.Story.Quest(SlateMines.Vault).Status == QuestStatus.NotStarted, "Gizli görev önceden yazıldı.");
        Assert(s.Story.Quest(SlateMines.Shift).ActiveObjective!.Id == "door", "Günlük çan salonunu göstermeli.");
        VisitMine(s, SlateMines.Hall, "mine-hall");
        return s;
    }

    private static void MineRescue()
    {
        var s = MineReady("hay", "catch");
        Assert(s.Story.HasFlag("mine:guide"), "Vinçteki ipucu kayboldu.");
        Assert(Play(s, "mine-hall", "ring") is MineBells, "Çanlar açılmalı.");
        string song = MineBells.Tune(s);
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(StoryDirector.ResumeEvent(s) is MineBells && MineBells.Tune(s) == song, "Çanlar kayıtta değişti.");
        Assert(RingBells(s, new string(song.Reverse().ToArray()))?.Id == "mine-cache", "Ters ezgi gizli bölmeyi açmalı.");
        Assert(Play(s, "mine-cache", "keep")?.Id == "mine-rescue", "Gizli ödül kurtarmayı engelledi.");
        int gold = s.Player.Gold, trust = s.Living.Reputation("slate");
        Play(s, "mine-rescue", "back");
        Assert(s.Player.Gold == gold && s.Story.IsActive(SlateMines.Shift) && s.Living.Reputation("slate") == trust+2, "Kurtarma para verdi, görevi bitirdi ya da güveni artırmadı.");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        VisitMine(s, SlateMines.Entrance, "mine-report");
        Play(s, "mine-report", "share");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(s.Player.Gold == gold && s.Story.Quests.Values.OfType<MineQuest>().Count(x => x.Status == QuestStatus.Completed) == 5, "Beş görev bitmeli, para gelmemeli.");
        var hammer = s.Player.Inventory.Items.OfType<Weapon>().Single(x => x.Name == "Yankıçekici");
        Assert(hammer.EnhancementBonus == 3 && hammer.DamageDie == 12, "Çekiç kayboldu.");
        Assert(StoryDirector.EventOnSearch(s, SlateMines.Entrance)?.Id == "mine-camp", "Yatak açılmadı.");
        Assert(StoryDirector.EventOnSearch(s, SlateMines.Hall) is null, "Ödül tekrarladı.");
    }

    private static void MineCombat()
    {
        var s = MineReady("wall", "slow");
        Play(s, "mine-hall", "ring");
        var battle = (CombatStoryEvent)RingBells(s, "1111")!;
        Assert(battle.Id == "mine-fight" && battle.PlayerDamageBonus!(s) == 3 && battle.FleeAllowed, "Yanlış ezgi savaşa çekmeli, dişli işe yaramalı.");
        battle.Flee(s);
        var hall = StoryDirector.EventOnSearch(s, SlateMines.Hall)!;
        Assert(hall.Id == "mine-hall" && !hall.Choices[0].IsAvailable(s) && hall.Choices[1].IsAvailable(s), "Kaçıştan sonra yalnız savaş kalmalı.");
        battle = (CombatStoryEvent)Play(s, "mine-hall", "fight")!;
        Fight(s, battle);
        Assert(StoryDirector.Finish(s, battle)?.Id == "mine-rescue", "Dipdiş yenilince kapı açılmalı.");
        Play(s, "mine-rescue", "back");
        VisitMine(s, SlateMines.Entrance, "mine-report-cut");
        int gold = s.Player.Gold;
        Play(s, "mine-report-cut", "pay");
        Assert(s.Player.Gold == gold+45 && s.Story.Quest(SlateMines.Shift).Status == QuestStatus.Completed, "Grum duvarın parasını kesmeli.");
        Assert(StoryDirector.EventOnSearch(s, SlateMines.Entrance)?.Id is not ("mine-report" or "mine-report-cut"), "Ücret iki kez verildi.");

        // Eski kayıt: sarnıç önce bitmiş, yanlış ezgi alarmı açık kalmış.
        s = PrologueDoneSession();
        Play(s, "mine-arrival", "help");
        foreach (string id in new[] { SlateMines.Lift, SlateMines.Goat, SlateMines.Echo }) s.Story.Quest(id).Complete();
        s.Story.SetFlag("mine:angry");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(StoryDirector.EventOnSearch(s, SlateMines.Hall)?.Id == "mine-fight", "Eski alarm savaşa dönmeli.");
        Assert(s.Story.Quest(SlateMines.Shift).ActiveObjective!.Id == "door", "Eski kayıtta hedef takıldı.");
    }

    private static GameSession OpenFord()
    {
        var s=PrologueDoneSession();
        Play(s,"ford-notice","take");
        Assert(StoryDirector.Markers(s).Any(x=>x.Hex==BirchFord.Bridge),"Akhuş işareti yok.");
        VisitMine(s,BirchFord.Bridge,"ford-arrival");
        Assert(Play(s,"ford-arrival","accept")?.Id==BirchFord.Cheese,"Nöbet başlamadı.");
        return s;
    }

    private static readonly string[] FordOrder=[BirchFord.Cheese,BirchFord.Boots,BirchFord.Coffin,BirchFord.Baron];

    // Doğru kararlar: ücretsiz, ücret, el koy, el koy. Dört yolcu yalnız sırayla gelir.
    private static GameSession HearCases(string next,params string[] choices)
    {
        var s=OpenFord();
        for(int i=0;i<4;i++)
        {
            string id=FordOrder[i];
            if(i%2==1) s=Reload(s);
            Assert(StoryDirector.ResumeEvent(s)?.Id==id,"Dosya kayıtta değişti.");
            StoryDirector.Postpone(s);
            Assert(StoryDirector.EventOnSearch(s,BirchFord.Bridge)?.Id==id,"Köyden nöbete dönülmedi.");
            Play(s,id,choices[i]);
            Assert(!StoryCatalog.Find(id)!.CanTrigger(s),"Karar tekrarlanıyor.");
        }
        Assert(StoryDirector.ResumeEvent(s)?.Id==next,"Akşam yanlış bitti: "+StoryDirector.ResumeEvent(s)?.Id);
        return s;
    }

    private static void FordDecisions()
    {
        string[] options=["free","tax","hold"];
        var start=OpenFord().ToSaveData();
        foreach (string a in options) foreach (string b in options) foreach (string c in options) foreach (string d in options)
        {
            var s=GameSession.FromSaveData(start);
            foreach(var (id,choice) in FordOrder.Zip(new[]{a,b,c,d})) Play(s,id,choice);
            int witnesses=(a=="free"?1:0)+(b=="tax"?1:0), wrong=4-witnesses-(c=="hold"?1:0)-(d=="hold"?1:0);
            string expected=c!="hold" ? "ford-fire" : wrong>=3 ? "ford-seized" : "ford-verdict";
            Assert(s.Story.ActiveNodeId==expected && BirchFord.Mistakes(s)==wrong && BirchFord.Pay(s)==30-5*wrong,$"{a}/{b}/{c}/{d}: {s.Story.ActiveNodeId}");
            if(expected!="ford-verdict") continue;
            var hearing=StoryCatalog.Find("ford-verdict")!;
            Assert(hearing.Choices[0].IsShown(s)==(witnesses==2 && d=="hold"),"Gizli hesaplaşma koşulu hatalı.");
            Assert(hearing.Choices[1].Check!.Bonus!(s)==2*witnesses+(d=="hold"?2:0)+1,"Kanıtlar zara yanlış yansıdı.");
        }
    }

    private static void FordNews(GameSession s,string path)
    {
        string village=BirchFord.Region.Settlement!.LocationId;
        s=Reload(s);
        Assert(StoryDirector.EventOnSearch(s,BirchFord.Bridge)==null,"Köy girişi kapalı.");
        Assert(StoryDirector.EventAtInn(s,village)?.Id=="ford-news-"+path,"Köprü haberi yanlış.");
        int count=s.Player.Inventory.Items.Count;
        s.Player.ReceiveDamage(1);
        Play(s,"ford-news-"+path,"listen");
        Assert(StoryDirector.EventAtInn(s,village)==null,"Haber tekrarlanıyor.");
        Assert(s.Player.Inventory.Items.Count==count+(path=="audit"?1:0),"Aşevi ödülü yanlış.");
        Assert((s.Player.Health==s.Player.MaxHealth)==(path=="repair"),"Ücretsiz konaklama hatası.");
    }

    private static void FordAudit()
    {
        var s=HearCases("ford-verdict","free","tax","hold","hold");
        int gold=s.Player.Gold;
        Assert(Play(s,"ford-verdict","audit")?.Id=="ford-pension","Paşa emekli olamadı.");
        Play(s,"ford-pension","sign");
        s=Reload(s);
        Assert(StoryDirector.ResumeEvent(s)?.Id=="ford-close" && s.Player.Gold==gold,"Nöbet başlamış gibi görünüyor ya da para erken geldi.");
        Play(s,"ford-close","paid");
        Assert(s.Story.Quests.Values.OfType<TollQuest>().Count(q=>q.Status==QuestStatus.Completed)==6 && s.Player.Gold==gold+30,"Dosyalar ya da yevmiye eksik.");
        Assert(s.Player.Inventory.Items.Count(x=>x.Name=="Paşa'nın Mührü")==1 && s.Living.Reputation("birch")==2,"Mühür kayboldu.");
        FordNews(s,"audit");
    }

    private static void FordOutcomes()
    {
        foreach (var (choice,roll,path) in new[] {("argue",20,"repair"),("argue",1,"patch"),("take",0,"bribe")})
        {
            var s=HearCases("ford-verdict","hold","free","hold","hold");
            int gold=s.Player.Gold;
            var next=Play(s,"ford-verdict",choice,roll);
            if(path!="bribe")
            {
                Assert(next?.Id=="ford-close","Yanlış kararlar görevi kilitledi.");
                Play(s,"ford-close",path=="patch"?"share":"paid");
            }
            Assert(s.Player.Gold==gold+(path switch{"repair"=>20,"bribe"=>20,_=>0}),"Yevmiye yanlış.");
            Assert(s.Story.Quest(BirchFord.Main).Status==(path=="bribe"?QuestStatus.Failed:QuestStatus.Completed) && s.Living.Reputation("birch")==(path switch{"repair"=>2,"patch"=>1,_=>-3}),"Nöbetin sonucu yanlış.");
            Assert(!s.Player.Inventory.Items.Any(x=>x.Name=="Paşa'nın Mührü"),"Haksız mühür.");
            Assert(s.Living.RoomPrice(BirchFord.Region.Settlement!.LocationId)==0==(path=="patch"),"Bağış oda parasını düşürmeli.");
            FordNews(s,path);
        }
        // Zift taşıyan tabut köprüyü yakar, üç yanlış satır köprüyü barona verir.
        foreach (var (choices,scene,option,path) in new[] {(new[]{"free","tax","free","hold"},"ford-fire","hat","burnt"),(new[]{"tax","hold","hold","free"},"ford-seized","key","seized")})
        {
            var s=HearCases(scene,choices);
            int gold=s.Player.Gold;
            Play(s,scene,option);
            Assert(s.Story.Quest(BirchFord.Main).Status==QuestStatus.Failed && s.Player.Gold==gold && s.World.FordRepaired==false && BirchFord.PashaDead(s)==(path=="burnt"),path);
            FordNews(s,path);
        }
    }

    private static void FordArt()
    {
        foreach(var scene in BirchFord.Events().Concat(LanternSpur.Events()).Select(x=>x.Scene).Where(x=>x.AnimatedSheet))
            Assert(PngSize(scene.ImagePath!)==(600,400),"Yanlış sahne boyutu: "+scene.ImagePath);
        Assert(PngSize(LanternSpur.Folder+"/board.png")==(400,266),"Düzenek boyutu yanlış.");
    }

    private static GameSession OpenLamps()
    {
        var s=PrologueDoneSession();
        Play(s,"lamp-notice","take");
        Assert(StoryDirector.Markers(s).Any(x=>x.Hex==LanternSpur.Gate),"Fenerli Maden işareti yok.");
        VisitMine(s,LanternSpur.Gate,"lamp-arrival");
        Assert(Play(s,"lamp-arrival","help") is MirrorBoard,"Düzenek açılmadı.");
        return s;
    }

    private static void LampPaths()
    {
        Assert(MirrorBoard.Trace("000000").Target==LanternSpur.Square,"Üst kapı.");
        Assert(MirrorBoard.Trace("010100").Target==LanternSpur.Office,"Sağ kapı.");
        Assert(MirrorBoard.Trace("001011").Target==LanternSpur.Nest,"Alt kapı.");
        for(int subset=1;subset<8;subset++)
        {
            var s=OpenLamps();
            for(int bit=0;bit<3;bit++)
                if ((subset & (1<<bit))==0) s.Story.Quest(MirrorBoard.Targets[bit]).Complete();
                else s.Story.Quest(MirrorBoard.Targets[bit]).Start();
            for(int value=0;value<64;value++)
            {
                string setting=Convert.ToString(value,2).PadLeft(6,'0');
                s.Story.SetFlag("lamp:mirrors",setting);
                for(int step=0;step<6;step++)
                {
                    int hint=MirrorBoard.Hint(s);
                    if(hint<0) break;
                    s.Story.SetFlag("lamp:mirrors",MirrorBoard.Rotate(MirrorBoard.Setting(s),hint));
                }
                Assert(MirrorBoard.Trace(MirrorBoard.Setting(s)).Target is string id && s.Story.IsActive(id),
                    $"İpucu geçerli hedefe ulaşmadı: {setting}/{subset}");
            }
        }
    }

    // order her durakta 0 doğru, 1 kolay seçeneği alır. Dönüşler gerçek hak ve bekleme kurallarıyla yapılır.
    private static GameSession LampTour(string order)
    {
        var s=OpenLamps();
        var board=(MirrorBoard)StoryCatalog.Find("lamp-board")!;
        var shine=new StoryChoice("shine","","",[]);
        Assert(s.Hour==MirrorBoard.Noon && Deadline.Find("lamp:due").Left(s)==LanternSpur.Hours,"İş öğleyin üç öğle süreyle başlamalı.");
        Assert(!board.Resolve(s,shine,null).Success,"Kapalı duvar geçit açtı.");
        for(int goal=0;goal<3;goal++)
        {
            string dest=MirrorBoard.Targets[goal], target=new[] {"000000","010100","001011"}[goal];
            Assert(MirrorBoard.Targets.Skip(goal+1).All(id=>s.Story.Quest(id).Status==QuestStatus.NotStarted),"Sıradaki durak erken açıldı.");
            for(int i=0;i<6;i++)
            {
                if(MirrorBoard.Setting(s)[i]==target[i]) continue;
                if(MirrorBoard.MustWait(s)) board.Resolve(s,new StoryChoice("wait","","",[]),null);
                Assert(board.Resolve(s,new StoryChoice(i.ToString(),"","",[]),null).Success,"Ayna dönmedi.");
            }
            s=Reload(s);
            Assert(StoryDirector.ResumeEvent(s) is MirrorBoard && MirrorBoard.Setting(s)==target,"Ayna kaydı değişti.");
            StoryDirector.Postpone(s);
            Assert(StoryDirector.EventOnSearch(s,LanternSpur.Gate) is MirrorBoard,"Madene dönülemedi.");
            StoryDirector.Begin(s,board);
            Assert(board.Resolve(s,shine,null).Success && StoryDirector.Finish(s,board)?.Id==dest,"Yanlış hedef.");
            Play(s,dest,StoryCatalog.Find(dest)!.Choices[order[goal]-'0'].Id);
        }
        Assert(StoryDirector.ResumeEvent(s)?.Id=="lamp-guard","Kapağa gelinmedi.");
        return s;
    }

    private static void LampSecret()
    {
        var s=LampTour("000");
        int gold=s.Player.Gold;
        Assert(StoryCatalog.Find("lamp-guard")!.Choices[0].IsShown(s) && Play(s,"lamp-guard","silk")?.Id=="lamp-weave","İpek hattı açılmadı.");
        int before=s.Player.ArmorClass;
        Assert(Play(s,"lamp-weave","wear")?.Id=="lamp-dawn" && s.Player.Gold==gold,"Güneş doğmadı ya da para erken geldi.");
        Play(s,"lamp-dawn","pay");
        s=Reload(s);
        Assert(s.Player.Equipment.Get(EquipmentSlot.Accessory)?.Name=="Şafak Feneri" && s.Player.ArmorClass==before+2,"Fener kuşanılmadı veya savunma kayboldu.");
        Assert(s.Story.Quests.Values.OfType<LampQuest>().Count(q=>q.Status==QuestStatus.Completed)==5,"Görev eksik.");
        Assert(s.Player.Gold==gold+LanternSpur.Reward && s.Living.Reputation("lantern")==2,"Ücret yanlış.");
        Assert(StoryDirector.EventOnSearch(s,LanternSpur.Gate)?.Id=="lamp-refund","Ayna silicisi gelmedi.");
        Play(s,"lamp-refund","nod");
        Assert(s.Player.Gold==gold+LanternSpur.Reward,"Ücret ikinci kez verildi.");
    }

    private static void LampPack()
    {
        var s=LampTour("000");
        var old=new Armor("Bakır toka",10,.3,1,EquipmentSlot.Accessory);
        s.Player.Inventory.Add(old);
        s.Player.Equipment.Equip(old,old.Slot);
        int before=s.Player.ArmorClass;
        Play(s,"lamp-guard","silk");
        Play(s,"lamp-weave","pack");
        Play(s,"lamp-dawn","share");
        s=Reload(s);
        Assert(s.Player.Equipment.Get(old.Slot)?.Name==old.Name && s.Player.ArmorClass==before,"Toka çıkarıldı.");
        Assert(s.Player.Inventory.Items.Single(x=>x.Name=="Şafak Feneri") is Armor { ArmorBonus: 2 },"Fener çantada değil.");
        Assert(StoryDirector.EventOnSearch(s,LanternSpur.Gate)!.Choices.Single(x=>x.Id=="rest").IsShown(s),"Bağış yatağı açmadı.");
    }

    private static void LampBattle()
    {
        var s=LampTour("101");
        Assert(!StoryCatalog.Find("lamp-guard")!.Choices[0].IsShown(s),"Eksik ipuçlarıyla gizli yol göründü.");
        var boss=(CombatStoryEvent)Play(s,"lamp-guard","lift",1)!;
        Assert(boss.PlayerDamageBonus!(s)==3,"Kristal parçası işlemedi.");
        boss.Flee(s);
        Assert(StoryDirector.EventOnSearch(s,LanternSpur.Gate)?.Id=="lamp-guard","Kaçıştan sonra örümcek kayboldu.");
        boss=(CombatStoryEvent)Play(s,"lamp-guard","fight")!;
        Fight(s,boss);
        Assert(StoryDirector.Finish(s,boss)?.Id=="lamp-fallen" && Play(s,"lamp-fallen","light")?.Id=="lamp-debt","Kapak düşmedi.");
        int gold=s.Player.Gold;
        Assert(!StoryCatalog.Find("lamp-dawn")!.CanTrigger(s),"Orin’in payı kesilmedi.");
        Play(s,"lamp-debt","part");
        Assert(s.Player.Gold==gold+15 && s.Living.Reputation("lantern")==-1 && !s.Player.Inventory.Items.Any(item=>item.Name=="Şafak Feneri"),"Savaşın bedeli yanlış.");
    }

    private static void LampLift()
    {
        // Sus payı alan Nixie’den ücret alamaz.
        var s=LampTour("010");
        Assert(Play(s,"lamp-guard","lift",20)?.Id=="lamp-debt","Sürgü açılmadı.");
        int gold=s.Player.Gold;
        Assert(StoryCatalog.Find("lamp-debt")!.Choices.Single(x=>x.IsShown(s)).Id=="leave","Sus payından sonra ücret önerildi.");
        Play(s,"lamp-debt","leave");
        Assert(s.Player.Gold==gold && s.Living.Reputation("lantern")==-2 && StoryDirector.EventOnSearch(s,LanternSpur.Gate)?.Id=="lamp-rent","Sus payı unutuldu.");

        // Üç öğle boşa geçerse yuva yanar.
        s=OpenLamps();
        var board=(MirrorBoard)StoryCatalog.Find("lamp-board")!;
        for(int i=0;i<MirrorBoard.Turns;i++) Assert(board.Resolve(s,new StoryChoice("0","","",[]),null).Success,"Hak eksik.");
        Assert(MirrorBoard.MustWait(s) && !board.Resolve(s,new StoryChoice("0","","",[]),null).Success,"Güneş geçti ama ayna döndü.");
        for(int i=0;i<3;i++) board.Resolve(s,new StoryChoice("wait","","",[]),null);
        Assert(StoryDirector.Finish(s,board)?.Id=="lamp-burned" && s.Story.Quest(LanternSpur.Main).Status==QuestStatus.Failed,"Süre dolunca yuva yanmalı.");
        s=Reload(s);
        Assert(StoryDirector.Urgent(s)?.Id=="lamp-burned","Yanan yuva kayıtta kayboldu.");
        Play(s,"lamp-burned","close");
        Assert(StoryDirector.Urgent(s) is null && s.Living.Reputation("lantern")==-3 && StoryDirector.EventOnSearch(s,LanternSpur.Gate)?.Id=="lamp-dark","Karanlık maden gösterilmedi.");

        // Eski kayıtta yarım kalan iş baştan anlatılır.
        s=PrologueDoneSession();
        foreach(string id in new[] {LanternSpur.Main,LanternSpur.Office,LanternSpur.Nest}) s.Story.Quest(id).Start();
        s.Story.MarkCompleted("lamp-arrival");
        s=Reload(s);
        Assert(StoryDirector.EventOnSearch(s,LanternSpur.Gate)?.Id=="lamp-arrival" && s.Story.Quest(LanternSpur.Office).Status==QuestStatus.NotStarted,"Eski kayıt başa dönmedi.");
    }

    // Akşamı geçirir ve şafakta kızağa bindirir.
    private static GameSession OpenRun(string freya, string camp, int roll = 20)
    {
        var s = PrologueDoneSession();
        s.Player.Gold = 50;
        Play(s,"pine-notice","take");
        VisitMine(s,FrostpinePass.Ridge,"pine-arrival");
        Assert(Play(s,"pine-arrival","help")?.Id=="pine-evening","Akşam başlamadı.");
        var hunters = StoryCatalog.Find("pine-camp")!;
        Assert(!hunters.Choices.Single(x=>x.Id=="arrow").IsShown(s),"Ok ucu bulunmadan göründü.");
        Assert(Play(s,"pine-evening","freya")?.Id==FrostpinePass.Scarf,"Freya bulunamadı.");
        Assert(Play(s,FrostpinePass.Scarf,freya)?.Id=="pine-evening","Avcılar atlandı.");
        s = Reload(s);
        Assert(!StoryCatalog.Find("pine-evening")!.Choices[0].IsAvailable(s),"Freya iki kez çalıştı.");
        Assert(Play(s,"pine-evening","camp")?.Id=="pine-camp" && hunters.Choices.Single(x=>x.Id=="arrow").IsShown(s)==(freya=="stitch"),"Ok ucu yanlış göründü.");
        Assert(Play(s,"pine-camp",camp,roll)?.Id=="pine-ramp" && s.Hour==6,"Şafak sökmedi.");
        Assert(Play(s,"pine-ramp","ride") is SledRun,"Parkur açılmadı.");
        return s;
    }

    private static GameSession Ride(GameSession s, string turns, string next)
    {
        var run = (SledRun)StoryCatalog.Find("pine-run")!;
        foreach (char turn in turns)
        {
            string id = turn switch { 'L' => "left", 'R' => "right", _ => "straight" };
            run.Resolve(s,new StoryChoice(id,"","",[]),null);
            if (SledRun.Turn(s) != 2) continue;
            string track = SledRun.Track(s);
            s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(StoryDirector.ResumeEvent(s) is SledRun && SledRun.Track(s)==track,"Kızak kayıttan sürmedi.");
            StoryDirector.Postpone(s);
            Assert(StoryDirector.EventOnSearch(s,FrostpinePass.Ridge) is SledRun,"Parkur kapandı.");
            StoryDirector.Begin(s,run);
        }
        Assert(StoryDirector.Finish(s,run)?.Id==next,"Parkur sonucu yanlış.");
        return s;
    }

    private static void PineAllPaths()
    {
        var run = (SledRun)StoryCatalog.Find("pine-run")!;
        foreach (var (freya, camp, need) in new[] {("stitch","pay",3),("ribbon","pay",4),("stitch","leave",3)})
        {
            var s = OpenRun(freya,camp);
            int[] counts = new int[6];
            for (int path=0; path<243; path++)
            {
                s.Story.Flags.Remove("pine:track");
                s.Player.Heal(s.Player.MaxHealth);
                int code=path;
                for (int turn=0; turn<5; turn++)
                {
                    string move = (code%3) switch { 0=>"left",1=>"straight",_=>"right" };
                    code/=3;
                    run.Resolve(s,new StoryChoice(move,"","",[]),null);
                    Assert(SledRun.Lane(s) is >=0 and <=2 && SledRun.Turn(s)==turn+1,"Kızak pist dışına çıktı.");
                }
                int score=SledRun.Score(s);
                counts[score]++;
                Assert(s.Player.IsAlive && s.Player.Health==(camp=="leave" ? Math.Max(1,s.Player.MaxHealth-2*(5-score)) : s.Player.MaxHealth),"Ok hasarı yanlış.");
                Assert(StoryDirector.Finish(s,run)?.Id==(score>=need ? "pine-guard" : camp=="leave" ? "pine-shot" : "pine-crash"),"Rampa eşiği bozuk.");
            }
            Assert(counts[5]>0 && counts[0]>0 && counts.Sum()==243,"Parkur olasılıkları eksik.");
        }
    }

    private static void PinePerfect()
    {
        // Sökülen ok ucu avcıları zarsız gönderir, beş bayrak birlikte atlatır.
        var s = OpenRun("stitch","arrow");
        s = Ride(s,"SLSRL","pine-guard");
        Assert(SledRun.Score(s)==5 && StoryCatalog.Find("pine-guard")!.Choices.Single(x=>x.Id=="leap").IsShown(s),"Rüzgâr hesabı hatalı.");
        int gold = s.Player.Gold;
        Assert(Play(s,"pine-guard","leap")?.Id=="pine-flight" && s.Player.Gold==gold,"Uçuş kilitli ya da para erken geldi.");
        Play(s,"pine-flight","pay");
        s = Reload(s);
        Assert(s.Story.Quests.Values.OfType<PassQuest>().Count(q=>q.Status==QuestStatus.Completed)==6,"Altı görev bitmedi.");
        Assert(s.Player.Gold==gold+35 && s.Player.Inventory.Items.Count(x=>x.Name=="Rüzgâr Çizmeleri")==1 && s.Living.Reputation("frost")==2,"Ödül yanlış.");
        Assert(StoryDirector.EventOnSearch(s,FrostpinePass.Ridge)?.Id=="pine-return","Sabah sahnesi eksik.");
    }

    private static void PineStay()
    {
        // Avcılar gittiyse bir şafak daha var, üçüncüsü yok.
        var s = Ride(OpenRun("ribbon","trail"),"SSSSL","pine-crash");
        Assert(SledRun.Score(s)==3 && FrostpinePass.Needed(s)==4,"Sarılan kanat dört bayrak istemeli.");
        int day = s.Day;
        Assert(Play(s,"pine-crash","again")?.Id=="pine-ramp" && s.Day==day+1 && SledRun.Turn(s)==0,"İkinci şafak açılmadı.");
        Assert(Play(s,"pine-ramp","ride") is SledRun,"İkinci iniş başlamadı.");
        var second = Reload(s);
        s = Ride(s,"RRRRR","pine-grounded");
        Assert(Play(s,"pine-grounded","home")?.Id=="pine-nest","Kulübeye dönülmedi.");
        Play(s,"pine-nest","stay");
        Assert(s.Story.Quest(FrostpinePass.Main).Status==QuestStatus.Failed && s.Living.Reputation("frost")==0 && StoryDirector.EventOnSearch(s,FrostpinePass.Ridge)?.Id=="pine-visit","Çığ kulübede kalmalı.");
        StoryDirector.Begin(second,StoryCatalog.Find("pine-run")!);
        second = Ride(second,"SLSRS","pine-guard");
        Assert(!StoryCatalog.Find("pine-guard")!.Choices.Single(x=>x.Id=="leap").IsShown(second),"Gizli atlayış eksik bayrakla göründü.");
        Assert(Play(second,"pine-guard","launch")?.Id=="pine-flight","Yavru uçmadı.");
        Play(second,"pine-flight","share");
        Assert(StoryDirector.EventOnSearch(second,FrostpinePass.Ridge)!.Choices.Single(x=>x.Id=="rest").IsShown(second),"Bağış yatağı açmadı.");

        // Avcılar sırttaysa yavaş kalmak yavruyu öldürür.
        s = Ride(OpenRun("stitch","trail",1),"RRRRR","pine-shot");
        Play(s,"pine-shot","give");
        s = Reload(s);
        Assert(s.Story.Quest(FrostpinePass.Main).Status==QuestStatus.Failed && s.Living.Reputation("frost")==-2 && StoryDirector.EventOnSearch(s,FrostpinePass.Ridge)?.Id=="pine-empty","Vurulan yavru eksik yazıldı.");
    }

    private static void PineBattle()
    {
        var s = Ride(OpenRun("stitch","pay"),"SLSRL","pine-guard");
        var battle = (CombatStoryEvent)Play(s,"pine-guard","fight")!;
        var fled = Reload(s);
        battle.Flee(fled);
        Assert(StoryDirector.Urgent(fled)?.Id=="pine-snatched","Anaç yavrusunu almadı.");
        Assert(Play(fled,"pine-snatched","continue")?.Id=="pine-flight","İpi bırakan kaybetmemeli.");
        Fight(s,battle);
        Assert(StoryDirector.Finish(s,battle)?.Id=="pine-fallen","Anacın ölümü gösterilmedi.");
        Assert(Play(s,"pine-fallen","continue")?.Id=="pine-nest","Çığ kayboldu.");
        int gold = s.Player.Gold;
        Play(s,"pine-nest","read");
        Assert(s.Player.Gold==gold && s.Story.Quest(FrostpinePass.Mother).Status==QuestStatus.Failed && s.Living.Reputation("frost")==-2,"Anacı öldürmek cezasız kaldı.");

        // Eski kayıtlar: parkurun ortasında kalan akşama döner, ücreti sabaha kalan parasını alır.
        s = PrologueDoneSession();
        foreach (string id in new[] {FrostpinePass.Main,FrostpinePass.Flags,FrostpinePass.Mother}) s.Story.Quest(id).Start();
        s.Story.Quest(FrostpinePass.Scarf).Complete();
        s.Story.MarkCompleted("pine-arrival");
        s.Story.SetFlag("pine:track","21");
        s = Reload(s);
        Assert(StoryDirector.EventOnSearch(s,FrostpinePass.Ridge)?.Id=="pine-arrival" && SledRun.Turn(s)==0,"Eski kayıt akşama dönmedi.");
        Assert(Play(s,"pine-arrival","help")?.Id=="pine-evening" && s.Story.IsActive(FrostpinePass.Scarf),"Eski kayıtta Freya kapalı kaldı.");
        s = PrologueDoneSession();
        s.Story.Quest(FrostpinePass.Main).Complete();
        s.Story.SetFlag("pine:end","shelter");
        gold = s.Player.Gold;
        Play(s,"pine-return","wave");
        Play(s,"pine-return","wave");
        Assert(s.Player.Gold==gold+10,"Eski ücret bir kez ödenmeli.");
    }

    private static GameSession Reload(GameSession s) => GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));

    private static GameSession OpenDesk()
    {
        var s = PrologueDoneSession();
        Play(s,"post-notice","take");
        Assert(StoryDirector.Markers(s).Any(x => x.Hex == GlacierMonastery.Gate), "Posta haritada yok.");
        VisitMine(s,GlacierMonastery.Gate,"post-arrival");
        Assert(Play(s,"post-arrival","start") is PostDesk && s.Hour == 23 && GlacierMonastery.HoursLeft(s) == 7, "Gece 23.00’te başlamalı.");
        return s;
    }

    // Harf sırası zarfları gösterir: 0 sarı, 1 kırmızı, 2 mavi. slow uzun işi seçer.
    private static GameSession SortPost(GameSession s, string order, bool slow)
    {
        foreach (char seal in order)
        {
            int i = seal - '0';
            var desk = (PostDesk)StoryDirector.ResumeEvent(s)!;
            string id = PostDesk.Letters[i].Recipient;
            Assert(desk.Deliver(s,i,id).Success, "Yanlış alıcı.");
            if (GlacierMonastery.Ended(s)) { StoryDirector.Finish(s,desk); return s; }
            Assert(StoryDirector.Finish(s,desk)?.Id == id, "Kapı açılmadı.");
            s = Reload(s);
            Assert(StoryDirector.ResumeEvent(s)?.Id == id, "Teslimat unutuldu.");
            Play(s,id,StoryCatalog.Find(id)!.Choices[slow ? 0 : 1].Id);
            Assert(GlacierMonastery.Delivered(s,id), "Alıcı kayboldu.");
        }
        return s;
    }

    private static void PostReturn()
    {
        foreach (string order in new[] {"120","102","210","012"})
        {
            var s = SortPost(OpenDesk(),order,true);
            Assert(StoryDirector.ResumeEvent(s)?.Id == "post-guard" && s.Hour is >= 6 and < 12, "Köprüye sabah çıkılmalı.");
            Assert(s.Story.Quest(GlacierMonastery.Secret).Status == QuestStatus.NotStarted, "Gizli görev önceden yazıldı.");
            Assert(Play(s,"post-guard","name")?.Id == "post-rest", "Nöbet bitmedi.");
            Play(s,"post-rest","continue");
            int gold = s.Player.Gold;
            Assert(Play(s,"post-receipt","pay")?.Id == "post-letter", "Zarf açılmadı.");
            Play(s,"post-letter","send");
            s = Reload(s);
            Assert(s.Player.Gold == gold+40 && s.Player.Inventory.Items.Count(x=>x.Name == "Kuryenin Pelerini")==1, "Ödül kayboldu.");
            Assert(s.Story.Quests.Values.OfType<PostQuest>().Count(q=>q.Status == QuestStatus.Completed)==5, "Posta görevleri eksik.");
            Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate) is null, "Kuzgun bir gün beklemeli.");
            s.AdvanceHours(24);
            Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate)?.Id == "post-answer", "Kuzgun dönmedi.");
            Play(s,"post-answer","collect");
            Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate) is null, "Kuzgun iki kez döndü.");
        }
    }

    private static void PostFight()
    {
        var s = OpenDesk();
        var desk = (PostDesk)StoryDirector.ResumeEvent(s)!;
        foreach (int letter in new[] {0,1,2})
            foreach (string door in PostDesk.People.Where(x => x != PostDesk.Letters[letter].Recipient))
            {
                var probe = Reload(s);
                var outcome = ((PostDesk)StoryDirector.ResumeEvent(probe)!).Deliver(probe,letter,door);
                Assert(!outcome.Success && outcome.Text.Length > 20 && GlacierMonastery.HoursLeft(probe) == 6 && GlacierMonastery.Pay(probe) == 35, "Yanlış kapı bir saat ve beş altın almalı.");
            }
        Assert(!desk.Deliver(s,0,GlacierMonastery.Baker).Success, "Yanlış zarf kabul edildi.");
        StoryDirector.Postpone(s);
        Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate) is PostDesk, "Haritaya dönülemedi.");
        StoryDirector.Begin(s,desk);
        s = SortPost(s,"102",false);
        var guard = StoryCatalog.Find("post-guard")!;
        Assert(!guard.Choices.Single(x => x.Id == "name").IsShown(s), "Gizli yol görünüyor.");
        var boss = (CombatStoryEvent)Play(s,"post-guard","sign",1)!;
        Assert(boss.PlayerDamageBonus!(s)==3,"Tokmak etkisiz.");
        boss.Flee(s);
        Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate)?.Id=="post-guard" && !guard.Choices.Single(x => x.Id == "sign").IsAvailable(s),"Kaçınca defter buzda kalmalı.");
        boss = (CombatStoryEvent)Play(s,"post-guard","fight")!;
        Fight(s,boss);
        Assert(StoryDirector.Finish(s,boss)?.Id == "post-found","Kael bulunmadı.");
        Assert(Play(s,"post-found","continue")?.Id == "post-receipt","Hesap açılmadı.");
        var receipt = StoryCatalog.Find("post-receipt")!;
        Assert(receipt.Choices.Where(x => x.IsShown(s)).Select(x => x.Id).SequenceEqual(["pay"]), "Kael ölünce bağış olmaz.");
        int gold = s.Player.Gold;
        Assert(Play(s,"post-receipt","pay") is null && s.Player.Gold == gold+35, "Mektup suya dönmeliydi ya da ücret yanlış.");
        Assert(!s.Player.Inventory.Items.Any(x=>x.Name is "Kuryenin Pelerini" or "Un Lekeli Mektup") && s.Living.Reputation("glacier") == -2,"Kael’in ölümü cezasız kaldı.");

        // Kim olduğunu bile bile öldüren ücret alamaz.
        s = SortPost(OpenDesk(),"120",true);
        boss = (CombatStoryEvent)Play(s,"post-guard","fight")!;
        Fight(s,boss);
        StoryDirector.Finish(s,boss);
        Play(s,"post-found","continue");
        gold = s.Player.Gold;
        Assert(receipt.Choices.Where(x => x.IsShown(s)).Select(x => x.Id).SequenceEqual(["leave"]), "Ücret seçeneği kaldı.");
        Play(s,"post-receipt","leave");
        Assert(s.Player.Gold == gold && s.Story.Quest(GlacierMonastery.Main).Status == QuestStatus.Completed, "Görev kapanmadı.");
    }

    private static void PostSign()
    {
        var s = SortPost(OpenDesk(),"210",false);
        Assert(Play(s,"post-guard","sign",20)?.Id == "post-receipt","Uydurma ad kabul edilmedi.");
        Play(s,"post-receipt","share");
        Play(s,"post-letter","keep");
        s = Reload(s);
        Assert(s.Player.Inventory.Items.OfType<QuestItem>().Count(x=>x.QuestKey=="post:letter")==1, "Mektup eksik.");
        Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate)?.Id == "post-camp", "Yatak açılmadı.");
    }

    private static void PostAvalanche()
    {
        // Kırmızı mumu sona bırakıp iki uzun iş yapan kuleye tam altıda varır.
        var s = SortPost(OpenDesk(),"201",true);
        Assert(s.Story.Flags["post:ending"] == "avalanche" && s.Hour == 6, "Çan çalmadı.");
        s = Reload(s);
        Assert(StoryDirector.ResumeEvent(s)?.Id == "post-avalanche", "Çığ gösterilmedi.");
        Assert(Play(s,"post-avalanche","dig")?.Id == "post-tower", "Kule sahnesi yok.");
        Play(s,"post-tower","continue");
        Assert(s.Story.Quest(GlacierMonastery.Main).Status == QuestStatus.Failed && s.Story.Quest(GlacierMonastery.Baker).Status == QuestStatus.Completed
            && s.Living.Reputation("glacier") == -2 && StoryDirector.Urgent(s) is null, "Başarısızlık eksik yazıldı.");

        // Köyden ayrılmak geceyi durdurmaz, haber yolda ulaşır.
        s = OpenDesk();
        StoryDirector.Postpone(s);
        s.PlaceAt(new HexCoordinate(0,0));
        s.AdvanceHours(8);
        var news = StoryDirector.EventOnStep(s,s.CurrentHex,false)!;
        Assert(news.Id == "post-avalanche" && news.Choices.Single(x => x.IsShown(s)).Id == "far", "Uzaktaki oyuncu haber almadı.");
        Assert(Play(s,"post-avalanche","far") is null, "Uzaktan kuleye gidildi.");

        // Eski kayıt: masaya oturmuş, bir mektup dağıtmış.
        s = PrologueDoneSession();
        foreach (string id in new[] {GlacierMonastery.Main,GlacierMonastery.Baker,GlacierMonastery.Sexton,GlacierMonastery.Ringer}) s.Story.Quest(id).Start();
        s.Story.MarkCompleted("post-arrival");
        s.Story.Quest(GlacierMonastery.Baker).Complete();
        s.Story.SetFlag("post:target",GlacierMonastery.Sexton);
        s = Reload(s);
        Assert(StoryDirector.EventOnSearch(s,GlacierMonastery.Gate)?.Id == "post-arrival", "Yrsa kuralı yeniden anlatmalı.");
        Assert(Play(s,"post-arrival","start") is PostDesk && GlacierMonastery.Delivered(s,GlacierMonastery.Baker), "Dağıtılmış mektup geri geldi.");
    }

    private static StoryEvent? AshStop(GameSession s, string site, string choice)
    {
        var routes = (AshRoutes)StoryCatalog.Find("ash-routes")!;
        StoryDirector.Begin(s, routes);
        routes.Resolve(s, new StoryChoice(site, "", "", []), null);
        Assert(StoryDirector.Finish(s, routes)?.Id == site, "Yanlış yere gidildi.");
        return Play(s, site, choice);
    }

    private static StoryEvent? OpenGates(GameSession s, string order)
    {
        var gates = (AshGates)Play(s, "ash-dam", "open")!;
        gates.Resolve(s, new StoryChoice(order, "", "", []), null);
        return StoryDirector.Finish(s, gates);
    }

    // Üç işi bitirir ve herkesi sala bindirir.
    private static GameSession AshBoarded(string kiln, string tower, string school, string count)
    {
        var s = PrologueDoneSession();
        Play(s, "ash-letter", "take");
        Assert(StoryDirector.Markers(s).Any(x => x.Hex == AshHighlands.Bank) && AshHighlands.HoursLeft(s) == 168, "Yedi gün başlamadı.");
        VisitMine(s, AshHighlands.Bank, "ash-ferry");
        Assert(AshHighlands.HoursLeft(s) < 168, "Yol süreden düşmedi.");
        Assert(Play(s, "ash-ferry", "begin") is AshRoutes && !AshHighlands.Reachable(s, AshHighlands.School), "Okul en sona kalmalı.");
        int left = AshHighlands.HoursLeft(s);
        Assert(AshStop(s, AshHighlands.Tower, tower) is AshRoutes && !AshHighlands.Reachable(s, AshHighlands.School), "Ocak bitmeden okul açıldı.");
        s = Reload(s);
        AshStop(s, AshHighlands.Kiln, kiln);
        Assert(AshHighlands.Reachable(s, AshHighlands.School), "Okul açılmadı.");
        Assert(AshStop(s, AshHighlands.School, school)?.Id == "ash-count", "Sayım açılmadı.");
        int spent = (kiln == "cool" ? 24 : 2) + (tower == "stones" ? 24 : 2) + (school == "plan" ? 12 : 1);
        Assert(AshHighlands.HoursLeft(s) == left - spent, "Harcanan süre yanlış.");
        Play(s, "ash-count", count);
        return s;
    }

    private static void AshReturn()
    {
        var s = AshBoarded("cool", "stones", "plan", "thirteen");
        Assert(StoryDirector.ResumeEvent(s)?.Id == "ash-return" && s.Story.Quest(AshHighlands.Secret).Status == QuestStatus.NotStarted, "Sal Rhea için dönmedi.");
        Assert(Play(s, "ash-return", "continue")?.Id == "ash-dam", "Bende çıkılmadı.");
        Assert(OpenGates(s, AshGates.Order)?.Id == "ash-home", "Doğru sıra köyü kurtarmalı.");
        int gold = s.Player.Gold;
        Assert(Play(s, "ash-home", "visit")?.Id == "ash-pay" && s.Player.Gold == gold && s.Living.Reputation("ash") == 2, "Para erken verildi ya da güven artmadı.");
        Play(s, "ash-pay", "pay");
        s = Reload(s);
        Assert(s.Player.Gold == gold+60 && s.Story.Quests.Values.OfType<AshQuest>().Count(q => q.Status == QuestStatus.Completed) == 5, "Beş görev bitmedi.");
        Assert(s.Player.Inventory.Items.Count(i => i.Name == "Rhea'nın Düğümü") == 1 && s.Player.Inventory.Items.Any(i => i.Name == "Köz Aynası"), "Ödül kayboldu veya çoğaldı.");
        var bank = StoryDirector.EventOnSearch(s, AshHighlands.Bank)!;
        Assert(bank.Id == "ash-bank" && !bank.Choices.Single(c => c.Id == "rest").IsShown(s), "Yatak bağışsız açıldı.");
        s.AdvanceHours(200);
        Assert(StoryDirector.Urgent(s) is null, "Biten iş yeniden süre saydı.");

        // Taş asılmadan on üç demek Rhea’yı kurtarmaz.
        s = AshBoarded("bucket", "trap", "scrape", "thirteen");
        Assert(StoryDirector.ResumeEvent(s)?.Id == "ash-dam" && s.Story.Flags["ash:rhea"] == "behind" && AshHighlands.Pay(s) == 45, "Halatı bırakan olmamalı.");
    }

    private static void AshSpill()
    {
        // Süre yolda dolar: köy gider, kimse ölmez, haber yolda ulaşır.
        var s = PrologueDoneSession();
        Play(s, "ash-letter", "take");
        s.AdvanceHours(167);
        Assert(StoryDirector.Urgent(s) is null, "Köy erken yok oldu.");
        s.AdvanceHours(1);
        s = Reload(s);
        var news = StoryDirector.EventOnStep(s, s.CurrentHex, false)!;
        Assert(news.Id == "ash-exile" && news.Choices.Single(c => c.IsShown(s)).Id == "far" && s.Story.Quest(AshHighlands.Main).Status == QuestStatus.Failed, "Yedinci gün köyü almadı.");
        Play(s, "ash-exile", "far");
        Assert(StoryDirector.Urgent(s) is null && s.Living.Evacuated("ash") && s.Living.Reputation("ash") == -2, "Kayıp eksik yazıldı.");
        Assert(StoryDirector.EventOnSearch(s, AshHighlands.Bank)?.Id == "ash-ruins", "Yıkıntılar açılmadı.");

        // Rhea geride kaldıysa köyü bırakmak onu öldürür.
        s = AshBoarded("bucket", "trap", "scrape", "twelve");
        Assert(Play(s, "ash-dam", "spill")?.Id == "ash-rope", "Rhea’nın sonu gösterilmedi.");
        Play(s, "ash-rope", "look");
        s = Reload(s);
        Assert(AshHighlands.RheaDead(s) && StoryDirector.EventOnSearch(s, AshHighlands.Bank)?.Id == "ash-pier", "Boş iskele açılmadı.");

        // Karşıya geçtiyse yaşar.
        s = AshBoarded("bucket", "stones", "scrape", "thirteen");
        Play(s, "ash-return", "continue");
        Assert(Play(s, "ash-dam", "spill")?.Id == "ash-exile" && !AshHighlands.RheaDead(s), "Rhea karşı kıyıdayken öldü.");

        // Süre bir işin ortasında dolarsa biten iş sayılır, okul başlamaz.
        s = PrologueDoneSession();
        Play(s, "ash-ferry", "begin");
        s.AdvanceHours(150);
        Assert(AshStop(s, AshHighlands.Kiln, "cool")?.Id == "ash-exile" && AshHighlands.Saved(s, AshHighlands.Kiln)
            && s.Story.Quest(AshHighlands.Tower).Status == QuestStatus.Failed, "Süre işin ortasında yanlış doldu.");

        // Eski kayıt: dört adımlık sürümde yarım kalmış, bent önünde bekliyor.
        s = PrologueDoneSession();
        foreach (string id in new[] {AshHighlands.Main,AshHighlands.Kiln,AshHighlands.Tower,AshHighlands.School,AshHighlands.Secret}) s.Story.Quest(id).Start();
        s.Story.Quest(AshHighlands.Kiln).Complete();
        s.Story.MarkCompleted("ash-ferry");
        s.Story.SetFlag("ash:time","0");
        s.Story.SetFlag("ash:battle");
        s = Reload(s);
        Assert(AshHighlands.HoursLeft(s) == 168 && StoryDirector.EventOnSearch(s, AshHighlands.Bank)?.Id == "ash-ferry", "Eski kayıt yeni süreyle başlamadı.");
        Play(s, "ash-ferry", "begin");
        Assert(AshHighlands.Saved(s, AshHighlands.Kiln) && AshHighlands.Reachable(s, AshHighlands.Tower) && !AshHighlands.Reachable(s, AshHighlands.School), "Eski ziyaret sayılmadı.");
    }

    private static void AshFight()
    {
        foreach (string order in new[] {"gbk","kgb","kbg","bgk","bkg"})
        {
            var x = AshBoarded("bucket", "trap", "plan", "twelve");
            Assert(OpenGates(x, order)?.Id == "ash-titan", order + " devi uyandırmalı.");
        }
        var s = AshBoarded("cool", "trap", "scrape", "twelve");
        var boss = (CombatStoryEvent)OpenGates(s, "bkg")!;
        Assert(boss.PlayerDamageBonus!(s) == 3, "Zincir çalışmadı.");
        var fled = Reload(s);
        boss.Flee(fled);
        Assert(StoryDirector.Urgent(fled)?.Id == "ash-rope" && AshHighlands.VillageLost(fled), "Kaçınca köy gitmeli.");
        Fight(s,boss);
        Assert(StoryDirector.Finish(s,boss)?.Id == "ash-home", "Köy kurtulmadı.");
        Play(s, "ash-home", "visit");
        int gold = s.Player.Gold;
        Play(s, "ash-pay", "share");
        Assert(s.Player.Gold == gold && StoryDirector.EventOnSearch(s, AshHighlands.Bank)!.Choices.Single(c => c.Id == "rest").IsShown(s), "Bağış yatağı açmadı.");
        Assert(!s.Player.Inventory.Items.Any(i => i.Name == "Rhea'nın Düğümü"), "Gizli ödül koşulsuz verildi.");
    }

    private static void MineSong()
    {
        var s = MineReady("hay", "slow");
        Play(s, "mine-hall", "ring");
        Assert(RingBells(s, MineBells.Tune(s))?.Id == "mine-rescue", "Ezgiyi tekrarlamak kapıyı açmalı.");
        Assert(!s.Story.HasFlag("mine:slain") && !s.Story.HasFlag("mine:cache"), "Gereksiz savaş veya ganimet.");
        int gold = s.Player.Gold;
        Play(s, "mine-rescue", "back");
        VisitMine(s, SlateMines.Entrance, "mine-report");
        Play(s, "mine-report", "pay");
        Assert(s.Player.Gold == gold+50 && !s.Story.HasFlag("mine:bed"), "Ücret ile yatak birbirine karıştı.");
        Assert(s.Story.Quest(SlateMines.Vault).Status == QuestStatus.NotStarted, "Bulunmayan gizli görev günlüğe girdi.");
    }

    private static void FlourCartRoutes()
    {
        var ration = ShopCatalog.For(LocationService.Market).Single(x => x.Id == "ration");
        Assert(ration.CreateItem() is Consumable { IsCookingIngredient: true }, "Fırın azığı kampta kullanılabilmeli.");
        foreach (string sheet in new[] { "inn", "bridge", "mill", "fort", "bread", "shutters", "wagon" })
            Assert(PngSize(Path.Combine(FlourCartQuest.FilmFolder, sheet + ".png")) == (1200, 800), $"Ara sahne ölçüsü yanlış: {sheet}");
        foreach (string route in new[] { "persuade", "escort", "wall", "door", "shelf" })
        {
            GameSession session = PrologueDoneSession();
            var quest = session.Story.Quest(FlourCartQuest.Key);
            bool mill = route is "wall" or "door" or "shelf", bad = route is "door" or "shelf", bread = route is "persuade" or "wall";
            Assert(FlourCartQuest.BakerWaiting(session), "Fırıncı görevi sunmalı.");
            Play(session, FlourCartQuest.Offer, "accept");
            Assert(Deadline.Find("flour:due").Left(session) == 72 && StoryDirector.EventOnStep(session, FlourCartQuest.Bridge, true)?.Id == "flour-bridge", "Köprü tetiklenmeli.");
            if (route == "escort")
            {
                Assert(Play(session, "flour-bridge", "persuade", 1)?.Id == "flour-bridge", "Başarısız ikna diğer seçenekleri açık bırakmalı.");
                Assert(session.Story.HasFlag("flour:refused") && quest.ActiveObjective?.Id == "bridge", "Yük teslim edilmemeli.");
            }
            Play(session, "flour-bridge", mill ? "mill" : route, 20);
            Assert(StoryProgress.FromSaveData(session.Story.ToSaveData()).Quest(quest.Id).ActiveObjective == quest.ActiveObjective, "Yüklemede hedef değişti.");
            if (mill)
            {
                Assert(session.Map.FindPath(FlourCartQuest.Bridge, FlourCartQuest.Mill).Count > 0, "Değirmen erişilebilir olmalı.");
                Assert(StoryDirector.EventOnSearch(session, FlourCartQuest.Mill)?.Id == "flour-mill", "Değirmen aranabilmeli.");
                Assert(Play(session, "flour-mill", "cross", 1)?.Id == "flour-sacks", "Yığınlar gösterilmedi.");
                session = Reload(session);
                quest = session.Story.Quest(FlourCartQuest.Key);
                Assert(StoryDirector.ResumeEvent(session)!.Choices.Select(c => c.SuccessText).Distinct().Count() == 1, "Yanlış yığın seçilirken belli oldu.");
                Play(session, "flour-sacks", route);
            }
            if (route != "persuade")
            {
                string delivery = mill ? "flour-two-loads" : "flour-garrison";
                Assert(StoryDirector.EventOnStep(session, StoryCatalog.Redburg, true)?.Id == delivery, "Kapıda yük boşaltılmalı.");
                Play(session, delivery, "deliver");
                Assert(StoryDirector.EventOnSearch(session, StoryCatalog.Redburg)?.Id == "redburg-archive", "Arşive girilebilmeli.");
            }
            int gold = session.Player.Gold;
            if (route != "escort")
            {
                string home = bad ? "flour-spoiled" : "flour-bread";
                Assert(StoryDirector.EventOnStep(session, StoryCatalog.Greenford, true)?.Id == home, "Fırında yanlış sahne açıldı.");
                Play(session, home, bad ? "own" : route == "wall" ? "share" : "deliver");
            }
            else
            {
                Play(session, FlourCartQuest.ClosedShop, "continue");
                Assert(!StoryCatalog.Find(FlourCartQuest.ClosedShop)!.CanTrigger(session), "Kepenk sahnesi tekrarladı.");
            }
            Assert(session.Player.Gold == gold + (route == "persuade" ? 20 : 0), "Marta’nın ücreti yanlış.");
            Assert(quest.Status == (bad ? QuestStatus.Failed : QuestStatus.Completed) && !FlourCartQuest.BakerWaiting(session) && FlourCartQuest.BakeryClosed(session) == !bread, "Görev kapanmalı.");
            Assert(session.Living.Reputation("greenford") == route switch { "persuade" => 2, "wall" => 3, "escort" => -2, "door" => -1, _ => -4 }, "Köy güveni yanlış: " + route);
            Assert(session.Living.RoomPrice("greenford") == 0 == (route == "wall"), "Bağış yatak parasını kaldırmalı.");
            Assert(FlourCartQuest.LocalPrice(session,"greenford",LocationService.Market,"ration",4) == (bread ? 2 : 4), "Köy fiyatı yanlış.");
            Assert(FlourCartQuest.LocalPrice(session,"quest-castle",LocationService.Market,"ration",4) == 4, "Köy indirimi kaleye taşındı.");
            Assert(FlourCartQuest.SponsoredAccess(session,"quest-castle",LocationService.Barracks) == (route != "persuade"), "Kışla izni yanlış.");
            Assert(!FlourCartQuest.SponsoredAccess(session,"quest-castle",LocationService.WarRoom), "Savaş odası açıldı.");
        }
        var late = PrologueDoneSession();
        Play(late, FlourCartQuest.Offer, "accept");
        late.AdvanceHours(72);
        late = Reload(late);
        Assert(StoryDirector.Urgent(late)?.Id == "flour-late" && FlourCartQuest.BakeryClosed(late), "Üç gün sonra fırın sönmeli.");
        Play(late, "flour-late", "close");
        Assert(StoryDirector.Urgent(late) is null && late.Living.Reputation("greenford") == -2, "Sönen fırın iki kez gösterildi.");
    }

    private static void NoticeTexts()
    {
        var s = PrologueDoneSession();
        foreach (var n in new Inn(s,"greenford").AvailableNotices())
        {
            var paper = n.Notice ?? throw new InvalidOperationException(n.Id + " kâğıdı yok.");
            Assert(n.IsOffer && n.Pages.Count == 1 && n.Pages[0].Length is > 60 and < 170, n.Id + " önizlemesi panoya sığmaz.");
            Assert(paper.Letter.Count(c => c is '.' or '?') >= 4 && paper.Signature != "" && paper.FirstStop.Contains(" · "), n.Id + " işi anlatmıyor.");
            Assert(n.Choices.Single().Label.StartsWith("İşi üstlen"), n.Id + " düğmesi neyi kabul ettirdiğini söylemiyor.");
            // İlk durak, kabulden sonra günlükteki ilk hedefle aynı yeri söyler.
            Play(s, n.Id, "take");
            string goal = s.Story.Quests.Values.Last(q => q.Status == QuestStatus.Active && q is SideQuest).ActiveObjective!.Text;
            Assert(goal.Contains(paper.FirstStop.Split(' ')[0]), n.Id + " günlükte başka yere gönderiyor: " + goal);
            foreach (var q in s.Story.Quests.Values.Where(q => q is SideQuest && q.Status == QuestStatus.Active)) q.Complete();
        }
    }

    private static void QuestStepTexts()
    {
        var coordinate = new System.Text.RegularExpressions.Regex(@"\(-?\d+, ?-?\d+\)");
        foreach (var q in StoryCatalog.CreateQuests().Where(q => q is SideQuest))
            Assert(!coordinate.IsMatch(q.Description + string.Join(" ", q.Objectives.Select(o => o.Text))) && q.Objectives.All(o => o.Text.Length > 15), q.Id + " hedefi koordinatla ya da eksik yazılmış.");
        foreach (var (quest, arrival) in new[] { (SlateMines.Shift,"mine-arrival"), (AshHighlands.Main,"ash-ferry"), (GlacierMonastery.Main,"post-arrival"),
            (FrostpinePass.Main,"pine-arrival"), (LanternSpur.Main,"lamp-arrival"), (BirchFord.Main,"ford-arrival") })
        {
            var s = PrologueDoneSession();
            var q = s.Story.Quest(quest);
            Assert(QuestSteps.For(s,q) == "", quest + " başlamadan adım yazdı.");
            q.Start();
            Assert(QuestSteps.For(s,q) == "", quest + " varmadan ilk hedefi değiştirdi.");
            Play(s, arrival, StoryCatalog.Find(arrival)!.Choices[0].Id);
            string State() => string.Join("|", s.Story.Flags.OrderBy(x => x.Key)) + string.Join("|", s.Story.Quests.Values.Select(x => x.Status + string.Join(",", x.CompletedObjectives)));
            string state = State();
            string step = QuestSteps.For(s,q);
            Assert(step.Length > 30 && step != q.ActiveObjective!.Text, quest + " varınca aynı hedefi yineliyor.");
            Assert(State() == state, quest + " günlüğü okumak kaydı değiştirdi.");
        }
    }

    private static void LocalGoalTexts()
    {
        foreach (var q in LivingCatalog.Default.Quests.Values)
        {
            Assert(q.Str("reason").Length is > 60 and < 240, q.Id() + " özeti");
            foreach (var stage in q.List("stages"))
                Assert(stage.Str("goalText").Length is > 25 and < 150, q.Id() + "/" + stage.Id() + " hedefi");
            foreach (var end in q.List("outcomes"))
                Assert(end.Str("journalText").Length > 25, q.Id() + "/" + end.Id() + " sonucu");
        }
    }

    private static void InnBoardState()
    {
        var s = PrologueDoneSession();
        var inn = new Inn(s,"greenford");
        var other = new Inn(s,"other");
        Assert(!other.AvailableNotices().Any() && !other.BakerHere && !other.HasFood, "Yeşilgeçit içerikleri başka hana taşındı.");
        var notices = inn.AvailableNotices().ToList();
        Assert(notices.Select(n => n.Id).Distinct().Count()==7 && inn.BakerHere && inn.Conversation!=null,"Han hedefleri eksik.");
        Assert(!inn.MarkRead("unknown") && !other.MarkRead(BellQuest.Offer), "Yanlış ilan okunmuş.");
        foreach (var n in notices)
        {
            Assert(inn.MarkRead(n.Id) && !inn.MarkRead(n.Id), "İlan iki kez kaydedildi.");
            StoryDirector.Begin(s,n);
            StoryDirector.Postpone(s);
        }
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        inn = new Inn(s,"greenford");
        Assert(inn.AvailableNotices().Count()==7 && notices.All(n=>inn.WasRead(n.Id)), "Ertelenen ilan kayıtta kayboldu.");
        foreach (var n in notices) Play(s,n.Id,"take");
        Assert(!inn.AvailableNotices().Any() && inn.BakerHere && inn.Conversation!=null, "İlanlar ana görevi veya fırıncıyı engelledi.");
    }

    private static void InnServices()
    {
        var s = PrologueDoneSession();
        s.Player.Gold = 2;
        s.Player.ReceiveDamage(2);
        int health = s.Player.Health, count = s.Player.Inventory.Items.Count;
        var inn = new Inn(s,"greenford");
        Assert(!inn.Rest() && s.Player.Gold==2 && s.Player.Health==health,"Yetersiz altınla oda tutuldu.");
        Assert(!inn.TakeFood() && !inn.AskAboutHearth(), "Araştırmadan azık alındı.");
        var success = new Inn(GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData())),"greenford");
        Assert(success.SearchHearth(new FixedDiceRoller(20))?.RawValue==20 && success.TakeFood(),"Doğal 20 ile azık bulunamadı.");
        Assert(inn.SearchHearth(new FixedDiceRoller(1))?.RawValue==1 && !inn.TakeFood(),"Doğal 1 ile azık alındı.");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        inn = new Inn(s,"greenford");
        Assert(inn.SearchHearth(new FixedDiceRoller())==null && inn.AskAboutHearth(),"Başarısız arama kayboldu.");
        Assert(inn.TakeFood() && !inn.TakeFood() && s.Player.Inventory.Items.Count==count+1,"Azık tekrar alınabildi.");
        inn.Listen();
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        inn = new Inn(s,"greenford");
        Assert(inn.HeardRumor && !inn.TakeFood() && s.Player.Inventory.Items.Count==count+1,"Han kaydı geri yüklenemedi.");
        Assert(!new Inn(s,"other").HeardRumor,"Söylenti başka hana taşındı.");
        s.Player.Gold = 3;
        Assert(inn.Rest() && s.Player.Gold==0 && s.Player.Health==s.Player.MaxHealth && !inn.Rest(),"Oda ücreti veya iyileşme yanlış.");
    }

    private static void BellRoute(string ending, string option, bool gift)
    {
        var s = PrologueDoneSession();
        Assert(BellQuest.CanRead(s), "Kayıp ilanı yok.");
        string? witnesses = StoryDirector.EventAtInn(s,"greenford")?.Id;
        StoryEvent? next = Play(s,BellQuest.Offer,"take");
        Assert(next == null && !BellQuest.CanRead(s) && witnesses == StoryDirector.EventAtInn(s,"greenford")?.Id,
            "İlan ana görevle çakıştı.");
        void Visit(HexCoordinate site, string expected)
        {
            Assert(StoryDirector.Markers(s).Any(x => x.Hex == site), "İşaret bulunamadı.");
            next = Travel(s,site);
            Assert(next?.Id == expected, $"Yolun sonunda {expected} yerine {next?.Id} geldi.");
            Assert(StoryDirector.EventOnSearch(s,site)?.Id == expected, "Aramayla devam edilemedi.");
        }
        void Step(string id, string choice = "continue", int roll = 20)
        {
            Assert(next?.Id == id, $"Beklenen {id}, gelen {next?.Id}");
            Assert(next!.Choices.Single(c => c.Id == choice).IsAvailable(s), $"Seçim kilitli: {id}/{choice}");
            next = Play(s,id,choice,roll);
            if (next != null)
            {
                s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
                Assert(StoryDirector.ResumeEvent(s)?.Id == next.Id, "Kayıttan dönemedi: " + next.Id);
            }
        }

        Visit(BellQuest.Mill,"bell-chair");
        Step("bell-chair");
        Step("bell-mill");
        bool early = option == "hire";
        Step("bell-wife",early ? "read" : "go");
        if (early) Step("bell-record");
        Assert(next == null && Deadline.Find("bell:due").Left(s) == BellQuest.Hours - (early ? 2 : 0), "Değirmen taşının süresi yanlış.");
        Visit(BellQuest.Pier,"bell-cross");
        int before = s.TotalHours, health = s.Player.Health;
        Step("bell-cross",gift ? "follow" : "steer",gift ? 1 : 20);
        Assert(s.Story.HasFlag("bell:lost-oar") == gift && s.TotalHours == before + (gift ? 4 : 0) && s.Player.Health == health - (gift ? 3 : 0),"Zar sonucu yanlış.");
        Step("bell-landing");
        Step("bell-memory");
        Step("bell-reply","stay");
        Assert(next!.Choices.Single(c => c.Id == "recover").IsShown(s) == early, "Batık atölye çizimi görmeden açıldı.");
        if (ending == "repair")
        {
            var talk = new StoryCheck(BackgroundStat.Charisma,10);
            int voice = SkillCheckStoryEvent.CheckBonus(s,talk);
            Step("bell-prepare","pull");
            Assert(SkillCheckStoryEvent.CheckBonus(s,talk) == voice-3, "İpi çekmenin bedeli yok.");
            if (!early)
            {
                Step("bell-prepare","read");
                Step("bell-record");
            }
            health = s.Player.Health;
            Step("bell-prepare","recover",1);
            Assert(next?.Id == "bell-prepare" && s.Player.Health == health-4, "Boş dalışın bedeli yok.");
            Step("bell-prepare","recover");
            s.Player.Gold = early ? 0 : 6;
            Assert(next!.Choices.Single(c => c.Id == "pay").IsAvailable(s) != early, "Demirci ücreti yanlış.");
            Step("bell-smith",early ? "help" : "pay");
            Assert(s.Player.Gold == 0, "Ocak ücreti yanlış.");
            Step("bell-prepare","decide");
            s.Player.Gold = 10;
            Step("bell-choice","repair");
            Assert(SkillCheckStoryEvent.CheckBonus(s,talk) == voice, "Onarılan çan sesi geri vermedi.");
        }
        else
        {
            Step("bell-prepare","mark");
            Step("bell-prepare","decide");
            Assert(!next!.Choices.Single(c => c.Id == "repair").IsShown(s), "Gizli tokmak göründü.");
            Step("bell-choice","back");
            Step("bell-prepare","decide");
            if (ending == "break") Step("bell-choice","break");
            else
            {
                Step("bell-choice","ring");
                Step("bell-rings","back");
                Step("bell-choice","ring");
                Step("bell-rings",ending == "ring" ? "red" : "blue");
            }
        }
        string film = ending switch { "break" => "can-07a", "ring" => "can-07b", "repair" => "can-07c", "wrong" => "can-blue", _ => throw new ArgumentOutOfRangeException(nameof(ending)) };
        Assert(next!.Scene.ImagePath!.EndsWith(film+".png"), "Yanlış karar filmi.");
        Step("bell-"+ending,option);
        if (ending == "break") Step(option == "open" ? "bell-road" : "bell-high");
        else if (ending == "ring") Step("bell-boats");
        else if (ending == "repair")
        {
            Step("bell-watch");
            Step(early ? "bell-apprentice" : "bell-lock");
            Assert(s.Player.Gold == (early ? 0 : 10) && BellQuest.RationPrice(s,"greenford",4)==(early ? 4 : 5),"Çırak ya da azık fiyatı yanlış.");
            s.Story.SetFlag("flour:bread");
            Assert(FlourCartQuest.LocalPrice(s,"greenford",LocationService.Market,"ration",BellQuest.RationPrice(s,"greenford",4))==2,"Marta’nın indirimi kayboldu.");
        }
        Assert(next == null, "Dönüşte harita açılmadı.");
        s.AdvanceHours(BellQuest.Hours);
        Assert(!s.Story.HasFlag("bell:dead"), "Karardan sonra süre işledi.");
        Visit(BellQuest.Mill,"bell-home");
        int gold = s.Player.Gold;
        Step("bell-home", gift ? "leave" : "take");
        s = Reload(s);
        int trust = (ending switch { "repair" => 3, "ring" => 2, "wrong" => -2, _ => 0 }) + (gift ? 1 : 0) - (option == "open" ? 1 : 0);
        Assert(s.Story.Quest(BellQuest.Key).Status == QuestStatus.Completed && !StoryCatalog.Find("bell-home")!.CanTrigger(s)
            && s.Player.Gold == gold+(gift?0:20) && s.Living.Reputation("weir")==trust, "Teslim veya ödül yanlış.");
        BellQuest.Rest(s);
        Assert(StoryDirector.EventOnSearch(s,BellQuest.Mill)?.Id==(gift ? "bell-seat" : null),"Tavla sahnesi erken başladı.");
        BellQuest.Rest(s);
        next = StoryDirector.EventOnSearch(s,BellQuest.Mill);
        Step("bell-game");
        Assert(StoryDirector.EventOnSearch(s,BellQuest.Mill)?.Id==(gift ? "bell-seat" : null),"Tavla tekrarlandı.");
    }

    // Çark durunca Alden kuleye gider. İki adamın bulunmuş olması onu kurtarmaz.
    private static void BellLate()
    {
        foreach (bool found in new[] { false, true })
        {
            var s = PrologueDoneSession();
            Play(s,BellQuest.Offer,"take");
            s.AdvanceHours(400);
            Assert(s.Story.IsActive(BellQuest.Key), "Alden’le konuşmadan süre işledi.");
            foreach (string id in new[] { "bell-chair", "bell-mill" }) Play(s,id,"continue");
            Play(s,"bell-wife","go");
            if (found)
            {
                Play(s,"bell-cross","row",20);
                foreach (string id in new[] { "bell-landing", "bell-memory" }) Play(s,id,"continue");
                Play(s,"bell-reply","stay");
            }
            s.AdvanceHours(BellQuest.Hours-1);
            Assert(!s.Story.HasFlag("bell:dead"), "Taş erken çatladı.");
            s.AdvanceHours(1);
            s = Reload(s);
            Assert(StoryDirector.Urgent(s)?.Id == "bell-late" && s.Story.Quest(BellQuest.Key).Status == QuestStatus.Failed && s.World.WheelStopped, "Çark durmadı.");
            Assert(StoryText.Format(s,"{bellgec}").Contains(found ? "üçüncü" : "merdivenden"), "Alden’in son gecesi yanlış anlatıldı.");
            Assert(StoryDirector.Urgent(s)?.Scene.ImagePath?.EndsWith("can-late.png") == true, "bell-late: can-late.png");
            Play(s,"bell-late","lock");
            Assert(StoryDirector.Urgent(s) is null && s.Living.Reputation("weir") == -3 && BellQuest.RationPrice(s,"greenford",4) == 5 &&
                StoryDirector.EventOnSearch(s,BellQuest.Mill)?.Id == "bell-empty", "Boş değirmen gösterilmedi.");
        }
    }

    private static void NeighbourNews()
    {
        var helpers=ResidentData.All.Where(p=>p.Person.NpcId.EndsWith("-yoldas")).ToArray();
        var dice=new FixedDiceRoller(20);
        var destinations=new HashSet<string>();
        foreach(var branch in new[]{"first","second"})
        {
            var s=PrologueDoneSession();
            foreach(var p in helpers)
            {
                var talk=new ResidentTalk(s,p);
                talk.Choose(talk.Options.Single(c=>c.Success.Next=="choice"),dice);
                talk.Choose(talk.Options.Single(c=>c.Success.Next==branch),dice);
            }
            var items=NewsCatalog.Events.Values.Where(x=>x.Type=="craft" && x.Id.EndsWith("-"+branch)).ToArray();
            Assert(items.Length==17,"Bölgesel haber sayısı");
            var morning=s.Day*24+6;
            s.AdvanceHours(morning-s.TotalHours-1);
            foreach(var item in items)
            {
                var local=item.CanLearn[0].NpcId;
                Assert(s.News.Known(item.Id,local)==null && !s.News.Topics(local).Any(x=>x.Item==item),"Erken sızıntı");
            }
            s.AdvanceHours(1);
            var baseline=new Dictionary<string,int>();
            foreach(var item in items)
            {
                string town=ResidentData.All.Single(x=>x.Person.NpcId==item.CanLearn[0].NpcId).Person.Settlement;
                baseline[town]=s.Living.Reputation(town);
                Assert(baseline[town]>0 && s.News.Known(item.Id,item.CanLearn[0].NpcId)?.Hour==morning,"Yerel haber");
                Assert(s.News.Known(item.Id,item.CanLearn[1].NpcId)==null,"Uzak alıcı erken öğrendi");
            }
            var loaded=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            foreach(var pair in baseline)Assert(loaded.Living.Reputation(pair.Key)==pair.Value,"Tekrarlanan yerel itibar");
            loaded.AdvanceHours(24*20);
            foreach(var item in items)
            {
                var remote=item.CanLearn[1];
                var h=loaded.News.Known(item.Id,remote.NpcId)!;
                destinations.Add(remote.NpcId);
                Assert(h.Hour>morning && h.Source==remote.Path.Single(),"Güzergâh");
                if(item.Id=="neighbour-citadel-"+branch)
                {
                    Assert(h.Hour==4*24+6+87,"Doğu devriyesi saati");
                    Assert(loaded.Living.Reputation("windmill")==baseline["windmill"]+(branch=="first"?2:-1),"Yelhisar itibarı");
                }
                foreach(var dest in item.CanLearn)
                {
                    var topic=loaded.News.Topics(dest.NpcId).Single(x=>x.Item.Id==item.Id);
                    Assert(!topic.Share && topic.Text.Length>10,"Tepki metni");
                    if(item.Id=="neighbour-citadel-second" && dest==remote)
                        Assert(loaded.News.ReputationImpact(topic)==-1,"Haber etkisi toplam itibardan ayrı");
                    string answer=loaded.News.Respond(topic,branch=="first"?"confirm":"explain",dice);
                    Assert(answer.Length>0 && !loaded.News.Topics(dest.NpcId).Any(x=>x.Item==item),"İkinci yanıt");
                }
            }
            var again=GameSession.FromSaveData(JsonRoundTrip(loaded.ToSaveData()));
            foreach(var pair in baseline)Assert(again.Living.Reputation(pair.Key)==loaded.Living.Reputation(pair.Key),"Tekrarlanan uzak itibar");
            foreach(var npc in destinations)Assert(!again.News.Topics(npc).Any(t=>t.Item.Type=="craft"),"Kayıtta tekrar");
        }
        Assert(helpers.All(p=>destinations.Contains(p.Person.NpcId)),"Haber almayan yardımcı");
    }

    private static void NeighbourTalks()
    {
        var helpers=ResidentData.All.Where(p=>p.Person.NpcId.EndsWith("-yoldas")).ToArray();
        Assert(helpers.Length==17 && helpers.Select(p=>p.Person.Settlement).Distinct().Count()==17,"Yardımcılar");
        var dice=new FixedDiceRoller(10);
        foreach(var branch in new[]{"first","second"})
        {
            var s=PrologueDoneSession();
            foreach(var p in helpers)
            {
                var talk=new ResidentTalk(s,p);
                void Go(string id)=>talk.Choose(talk.Options.Single(x=>x.Success.Next==id),dice);
                Go("work"); Go("custom"); Go("choice"); Go(branch);
                Assert(new ResidentTalk(s,p).Current!.Id==branch,p.Person.Name);
            }
            var loaded=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            loaded.AdvanceHours(24);
            foreach(var p in helpers)
            {
                var talk=new ResidentTalk(loaded,p);
                Assert(talk.Current!.Id==branch+"-later",p.Person.Name);
                talk.Choose(talk.Options[0],dice);
                Assert(!talk.Options.Any(c=>c.Success.Next=="choice"),"Karar tekrarı");
            }
            loaded.Story.SetFlag("ash:ending","spill");
            loaded.Story.SetFlag("bell:drained");
            foreach(var p in helpers.Where(p=>p.Person.Settlement is "ash" or "weir"))
                Assert(new ResidentTalk(loaded,p).Current!.Id=="changed","Dünya değişimi");
        }
    }

    private static void ResidentPrograms()
    {
        var people = ResidentData.All;
        Assert(people.Length==40 && people.Select(p=>p.Person.Settlement).Distinct().Count()==18,"Kadro");
        var s=PrologueDoneSession();
        foreach(var p in people)
        {
            for(int i=0;i<24;i++)
            {
                var slot=p.Now(s);
                Assert(slot.From<=s.Hour && slot.To>s.Hour,p.Person.Name);
                s.AdvanceHours(1);
            }
            Assert(new ResidentTalk(s,p).Options.Length>0,p.Person.Name);
        }
        Assert(s.Hour==12,"Eski kayıtta öğlen");
        s.Story.SetFlag("ash:ending","spill");
        Assert(people.Where(p=>p.Person.Settlement=="ash").All(p=>p.Now(s).Place=="square"),"Lavda tahliye");
        s.AdvanceHours(9);
        Assert(people.Single(p=>p.Person.NpcId=="frost-yerli").Now(s).Place=="08-17","Borga");
        s.Player.Gold=10;
        Assert(new Inn(s,"greenford").Rest() && s.Hour==5,"Han gece yarısı");
    }

    private static void GreenfordHours()
    {
        var s=PrologueDoneSession();
        var baker=ResidentData.All.Single(p=>p.Person.NpcId=="emine");
        var farmer=ResidentData.All.Single(p=>p.Person.NpcId=="ciftci");
        s.Flags["world:day"]="1";
        s.Flags["world:hour"]="4";
        // Yağmur ikinci gün 10.00–15.00 arasında kurulur. Gerçek takvim WeatherTests içinde sınanır.
        s.Weather.Script=(_,hour)=>hour is >=34 and <39?Sky.Rain:Sky.Clear;
        Assert(!GreenfordDay.Baking(s) && !GreenfordDay.Selling(s),"Un gelmeden üretim");
        s.Story.Quest(FlourCartQuest.Key).Complete();
        s.Story.SetFlag("flour:bread");
        Assert(GreenfordDay.Baking(s) && !GreenfordDay.Selling(s),"İlk tepsi");
        s.AdvanceHours(2);
        Assert(GreenfordDay.Selling(s) && baker.Now(s).Place=="bakery","Açılış");
        s.AdvanceHours(12);
        Assert(!GreenfordDay.Baking(s) && !GreenfordDay.Selling(s) && baker.Now(s).Place=="inn","Paydos");
        s.AdvanceHours(3);
        Assert(baker.Now(s).Place=="bakery","Eve dönüş");
        s.AdvanceHours(12);
        Assert(!GreenfordDay.Raining(s) && farmer.Now(s).Place=="square","Açık hava");
        s.AdvanceHours(1);
        Assert(GreenfordDay.Raining(s) && farmer.Now(s).Place=="inn","Yağmurda han");
        s.AdvanceHours(5);
        Assert(!GreenfordDay.Raining(s) && farmer.Now(s).Place=="market","Pazara dönüş");
    }

    private static void ResidentFlour()
    {
        var s=PrologueDoneSession();
        var e=ResidentData.All.Single(p=>p.Person.NpcId=="emine");
        ResidentTalk Talk()=>new(s,e);
        var a=Talk();
        Assert(a.Current!.Id=="teklif" && e.Now(s).Place=="inn","İlk selam");
        Assert(a.Choose(a.Options.First(c=>c.Success.Action=="offer_flour"),new FixedDiceRoller())=="offer_flour","Teklif");
        Assert(Talk().Current!.Id=="teklif-yine","İkinci selam");
        var q=s.Story.Quest(FlourCartQuest.Key);
        q.Start();
        Assert(Talk().Current!.Id=="yolda","Yol");
        s.Story.SetFlag("flour:sponsor");
        Assert(Talk().Current!.Id=="yolda-kefil","Kefil");
        q.Complete();
        Assert(Talk().Current!.Id=="kapali" && e.Now(s).Place=="square","Kapalı");
        s.Story.SetFlag("flour:bread");
        Assert(Talk().Current!.Id=="iki-sofra","İki yük");
        s.Story.Flags.Remove("flour:sponsor");
        var b=Talk();
        Assert(b.Current!.Id=="acik" && b.Choose(b.Options.First(c=>c.Success.Action=="open_bakery"),new FixedDiceRoller())=="open_bakery","Fırın");
    }

    private static void ResidentMemory()
    {
        foreach(int raw in new[]{1,20})
        {
            var s=PrologueDoneSession();
            s.AdvanceHours(11);
            s.Story.Quest(FlourCartQuest.Key).Complete();
            s.Story.SetFlag("flour:sponsor");
            var e=ResidentData.All.Single(p=>p.Person.NpcId=="emine");
            var talk=new ResidentTalk(s,e);
            var dice=new FixedDiceRoller(raw);
            talk.Choose(talk.Options.Single(c=>c.Success.Next=="kapali-is"),dice);
            talk.Choose(talk.Options.Single(c=>c.Check!=null),dice);
            Assert(talk.Roll!.RawValue==raw && talk.Passed==(raw==20),"Gerçek zar");
            var loaded=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
            Assert(loaded.Hour==23 && new ResidentTalk(loaded,e).Current!.Id==(raw==20?"kapali-iyi":"kapali-ip"),"Hatırlanan sonuç");
        }
    }

    private static void NewsDelivery()
    {
        Assert(NewsCatalog.Events.Count>=88 && NewsCatalog.Reactions.Length>=331,"Haber paketi eksik");
        var s=PrologueDoneSession();
        int start=s.TotalHours;
        s.Story.SetFlag("flour:bread");
        s.AdvanceHours(14);
        Assert(s.News.Known("news-bread-home","hanci")!=null,"Han habersiz");
        s.AdvanceHours(26);
        Assert(s.News.Known("news-bread-home","birch-yerli")==null,"Haber erken");
        var copy=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        s.AdvanceHours(221);
        copy.AdvanceHours(221);
        var heard=copy.News.Known("news-bread-home","birch-yerli");
        Assert(copy.TotalHours==start+261 && heard!=null && heard==s.News.Known("news-bread-home","birch-yerli"),"Yüklemede haber değişti");
        foreach(var data in ResidentData.All) _=copy.News.Topics(data.Person.NpcId);
    }

    private static void NewsCorrection()
    {
        var s=PrologueDoneSession();
        s.AdvanceHours(14);
        Assert(s.News.Known("news-emine-water","emine")==null && s.News.Known("news-emine-water","hanci")!=null,"Su söylentisi");
        s.Story.SetFlag("npc:tuccar:memory:ilan");
        var topic=s.News.Topics("birch-yerli").Single(x=>x.Item.Id=="news-scale-confessed");
        Assert(topic.Share && s.News.Known("news-emine-water","hanci")==null,"Düzeltme");
        s.News.Tell(topic);
        s.News.Respond(topic,"explain",new FixedDiceRoller(20));
        s.AdvanceHours(261);
        Assert(s.News.Known(topic.Item.Id,"birch-yerli")?.Source=="player" &&
            !s.News.Topics("birch-yerli").Any(x=>x.Item==topic.Item),"İkinci puan");
    }

    private static void NewsSecret()
    {
        var s=PrologueDoneSession();
        s.Story.SetFlag("npc:emine:memory:centik-sirri");
        s.AdvanceHours(720);
        var topic=s.News.Topics("ciftci").Single(x=>x.Item.Id=="news-notch-secret");
        Assert(topic.Secret && topic.Share && s.News.Known(topic.Item.Id,"ciftci")==null,"Sır yayıldı");
        s.News.Tell(topic);
        s=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        s.News.Respond(topic,"confirm",new FixedDiceRoller(20));
        Assert(s.Flags["social:relation:emine:trust"]=="-25" && s.News.Known(topic.Item.Id,"hanci")==null,"Güven");
    }

    private static void NewsEvidence()
    {
        var s=PrologueDoneSession();
        s.Flags["cleared:0,0"]="1";
        s.News.Battle(["wolf","wolf"]);
        s.Story.SetFlag("npc:glacier-yerli:memory:adi-yolla");
        s.AdvanceHours(187);
        Assert(s.News.Known("news-road-bandits","hanci")==null && s.News.Known("news-ayda-letters","yolcu")==null,"Erken haber");
        s.News.Battle(["highway-bandit","bandit-scout"]);
        s.AdvanceHours(8);
        Assert(s.News.Known("news-road-bandits","hanci")!=null,"Haydut haberi");
        s.AdvanceHours(329);
        Assert(s.News.Known("news-ayda-letters","yolcu") is { Version:0, Channel:"letter" },"Mektup");
    }

    private static void NewsBranches()
    {
        foreach(bool both in new[]{true,false})
        {
            var s=PrologueDoneSession();
            s.Story.Quest(FlourCartQuest.Key).Complete();
            s.Story.SetFlag("flour:sponsor");
            if(both) s.Story.SetFlag("flour:bread");
            s.Story.SetFlag("archive:source","officer");
            if(both) s.Story.SetFlag("archive:seen");
            s.AdvanceHours(66);
            Assert(s.Flags.ContainsKey("social:event:news-bread-both")==both &&
                s.Flags.ContainsKey("social:event:news-bread-castle")!=both &&
                !s.Flags.ContainsKey("social:event:news-bread-home"),"Un sonuçları karıştı");
            Assert((s.News.Known("news-archive-seen","citadel-yerli")!=null)==both,"Arşiv tanığı");
        }
    }

    private static void NewsRoom()
    {
        var s=PrologueDoneSession();
        s.Flags["cleared:0,0"]="1";
        s.News.Battle(["highway-bandit","bandit-scout"]);
        s.AdvanceHours(8);
        var topic=s.News.Topics("hanci").Single(t=>t.Item.Id=="news-road-bandits");
        s.News.Respond(topic,"confirm",new FixedDiceRoller(20));
        var inn=new Inn(s,"greenford");
        int gold=s.Player.Gold;
        Assert(inn.RoomPrice==2 && inn.Rest() && s.Player.Gold==gold-2 && inn.RoomPrice==3,"İndirim");
        s.Story.SetFlag("flour:bread");
        var save=s.ToSaveData();
        save=save with { Flags=save.Flags.Where(k=>!k.Key.StartsWith("social:") && k.Key!="world:day").ToDictionary() };
        var old=GameSession.FromSaveData(JsonRoundTrip(save));
        Assert(old.Day==1 && old.News.Known("news-bread-home","birch-yerli")?.Channel=="legacy","Eski haber");
    }

    private static void NewsLie()
    {
        var s=PrologueDoneSession();
        s.Flags["cleared:0,0"]="1";
        s.News.Battle(["highway-bandit","bandit-scout"]);
        s.AdvanceHours(389);
        var save=s.ToSaveData();
        string key="social:known:news-road-bandits:reeds-yerli";
        save=save with { Flags=new Dictionary<string,string>(save.Flags) { [key]=System.Text.Json.JsonSerializer.Serialize(new HeardNews(s.TotalHours,3,"carrier","gossip")) } };
        s=GameSession.FromSaveData(JsonRoundTrip(save));
        var topic=s.News.Topics("reeds-yerli").Single(t=>t.Item.Id=="news-road-bandits");
        var dice=new FixedDiceRoller(20);
        s.News.Respond(topic,"confirm",dice);
        int trust=int.Parse(s.Flags["social:relation:reeds-yerli:trust"]);
        Assert(s.News.CanCorrect(topic),"Yanlış doğrulama kaydı yok");
        s.News.Respond(topic,"explain",dice);
        Assert(!s.News.CanCorrect(topic) && s.News.Known(topic.Item.Id,"reeds-yerli")?.Version==0 &&
            int.Parse(s.Flags["social:relation:reeds-yerli:trust"])==trust-10,"Yalan düzeltme");
    }

    private static GameSession StorySession(PlayerCharacter? player = null)
    {
        player ??= Player("Kahraman");
        StartingKitCatalog.AddStoryItem(player, StorySlotCatalog.MainStoryId);
        var session = new GameSession(player);
        StoryDirector.ResumeEvent(session);
        return session;
    }

    private static GameSession PrologueDoneSession()
    {
        GameSession session = StorySession();
        Play(session, StoryCatalog.PrologueId, "study-fragment", 20);
        return session;
    }

    private static GameSession ChapterTwoSession()
    {
        GameSession session = PrologueDoneSession();
        Play(session, "redburg-archive", "persuade", 20);
        return session;
    }

    private static GameSession GateOpenSession(bool compromise = true)
    {
        GameSession session = ChapterTwoSession();
        Play(session, "waystone-root-activation", compromise ? "cleanse" : "seize", 20);
        Play(session, "waystone-sun-activation", compromise ? "share" : "steal", 20);
        Play(session, "broken-archive-message", "continue");
        if (compromise) Play(session, "waystone-sky-activation", "protect", 20);
        else
        {
            WinBattle(session, (CombatStoryEvent)Play(session, "waystone-sky-activation", "seize")!);
            Play(session, "sky-waystone-seized", "continue");
        }
        Play(session, "purple-gate-opening", "continue");
        return session;
    }

    private static GameSession TowerSession(bool compromise = true)
    {
        GameSession session = GateOpenSession(compromise);
        NameRefugees(session);
        Play(session, "erased-patrol", "word");
        Play(session, "patrol-order", "march");
        Play(session, "memory-echo", "hold", 20);
        Play(session, "eye-bishop-confrontation", "persuade", 20);
        Play(session, "tower-gate-rest", "rest");
        Play(session, "tower-archive", "continue");
        Play(session, "tower-prison", "name", compromise ? 20 : 1);
        Play(session, "fate-lens-chamber", "share");
        return session;
    }

    private static GameSession RevivedSession(bool compromise = true)
    {
        GameSession session = TowerSession(compromise);
        var battle = (CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
        battle.EnemyTurn(session, battle.CreateEnemy(session), new CombatService(new FixedDiceRoller()));
        StoryDirector.Finish(session, battle);
        Play(session, "tower-fall", "continue");
        Play(session, "rider-revival", "armor");
        return session;
    }

    private static GameSession FinalFightSession(bool compromise = true)
    {
        GameSession session = RevivedSession(compromise);
        Play(session, "fatebreaker-return", "continue");
        Play(session, "vaelor-second-form", "continue");
        return session;
    }

    private static GameSession DefeatedVaelorSession(bool compromise)
    {
        GameSession session = FinalFightSession(compromise);
        WinBattle(session, (CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!);
        return session;
    }

    private static CompositeBackground PathWith(params string[] choiceIds)
    {
        BackgroundStageChoice[] path = BackgroundCatalog.DefaultPath().ToArray();
        foreach (string id in choiceIds)
        {
            BackgroundStageChoice choice = BackgroundCatalog.Stages.SelectMany(BackgroundCatalog.OptionsFor).First(x => x.Id == id);
            path[(int)choice.Stage] = choice;
        }
        return BackgroundCatalog.Create(path);
    }

    private static bool HasQuestItem(GameSession session, string questKey) =>
        session.Player.Inventory.Items.OfType<QuestItem>().Any(x => x.QuestKey == questKey);

    private static bool Throws(Action action)
    {
        try { action(); return false; }
        catch (InvalidOperationException) { return true; }
    }

    private static (int Width, int Height) PngSize(string path)
    {
        using FileStream stream = File.OpenRead(path);
        byte[] header = new byte[24];
        stream.ReadExactly(header);
        int Read(int offset) => header[offset] << 24 | header[offset + 1] << 16 | header[offset + 2] << 8 | header[offset + 3];
        return (Read(16), Read(20));
    }

    private static PlayerCharacter Player(string name)
    {
        var player = new PlayerCharacter(name, Gender.Female, new HumanRace(), new ChampionClass(),
            BackgroundCatalog.Find("soldier-family"), new CharacterStats());
        Weapon weapon = ItemCatalog.StartingWeapons.First(x => x.AssetId == "dagger");
        player.Inventory.Add(weapon);
        player.Equipment.Equip(weapon, EquipmentSlot.MainHand);
        return player;
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
