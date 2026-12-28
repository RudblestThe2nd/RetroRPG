using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 04 · üyelik, sır, haber ve ihanetin her biri bir kez işler. Şehir itibarı ile grup güveni ayrıdır.
internal static partial class Program
{
    static void GuildTests()
    {
        string[] all=["merchants","thieves","mercs","academy","hunters","imperials","drakmor"];
        string[] secrets=["Elenor","Marcus","Gorak","Enver","Saren","Aharon","Evelyn","Lilia","Helena","Cedric","Vaelor","Gözcü","Mercek","Kaderbozan","düello","zehir",
            "Seralyth","Vhorag","Naerys","Kharzeth","Elarion","Azrathor","altı ejderha","Kızıl Gece"];
        static FixedDiceRoller Die(params int[] raw)=>new(raw);
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static GameSession Fresh(int gold=100)
        {
            var s=PrologueDoneSession();
            s.Player.Gold=gold;
            if(s.Player.EquippedWeapon==null)
            {
                var blade=ShopCatalog.Blacksmith.First(x=>x.Id=="dagger").CreateItem();
                s.Player.Inventory.Add(blade);
                s.Player.Equipment.Equip(blade,EquipmentSlot.MainHand);
            }
            foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            s.PlaceAt(StoryCatalog.Greenford);
            return s;
        }
        static void Until(GameSession s,Func<bool> ready) { for(int i=0;i<400 && !ready();i++)s.AdvanceHours(1); Assert(ready(),"Saat gelmedi"); }
        static void Seat(GameSession s,string id) { s.PlaceAt(s.Living.Home(Factions.Info(id).Seat)!.Value); Until(s,()=>s.Factions.Open(id)); if(id=="thieves")s.Justice.Masked=true; }
        static string Do(GameSession s,string id,string act,int die=20)
        {
            var option=s.Factions.Acts(id).FirstOrDefault(x=>x.Id==act);
            Assert(option is { Block:"" },$"{id}/{act} kapalı: {option?.Block ?? "yok"} · {s.Factions.State(id).Status}/{s.Factions.State(id).Step}");
            return s.Factions.Act(id,act,Die(die)).Text;
        }
        static string Site(GameSession s,string id,string title,string act,int die=20)
        {
            var place=s.Factions.Places(id).FirstOrDefault(x=>x.Title==title) ?? throw new InvalidOperationException(id+" yeri yok: "+title);
            s.PlaceAt(place.Hex);
            if(place.Town=="")Assert(s.Factions.StepHere?.Title==title,title+" haritadan açılmıyor");
            else Assert(s.Factions.StepsIn(place.Town).Any(x=>x.Title==title),title+" yerleşimde görünmüyor");
            Until(s,()=>s.Factions.SiteActs(place).Any(x=>x.Id==act && x.Block==""));
            return s.Factions.ActSite(place,act,Die(die)).Text;
        }
        static void Camped(GameSession s,Biome biome,string plan)
        {
            var hex=s.Map.Tiles.Values.Where(t=>t.Biome==biome && !t.IsForcedCombat && !t.IsPermanentObstacle && t.Region==null && WorldLocationCatalog.FindAt(t)==null && !t.IsLocked &&
                StoryDirector.EventOnSearch(s,t.Coordinate)==null).OrderBy(t=>t.Coordinate.Q).ThenBy(t=>t.Coordinate.R).First().Coordinate;
            s.PlaceAt(hex);
            s.Flags["camp:last"]=s.TotalHours.ToString();
            s.Camp.Sleep(plan);
        }
        static void Purse(GameSession s,string npc="weir-yoldas")
        {
            // Tanığı olmayan bir anda gerçek hırsızlık kuralıyla al ve geri koy.
            s.PlaceAt(StoryCatalog.Greenford);
            Until(s,()=>s.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(x=>x.Id=="torch")) is { Watchers.Length:0,Block:"" });
            var r=s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(x=>x.Id=="torch")),Die());
            Assert(s.Justice.GiveBack(r.CaseId).Text.Contains("kimse görmeden"),"Sessiz iade");
        }
        // Girişten istenen basamağa kadar oynar. reload her eylemden sonra kaydı yükler.
        static GameSession Play(GameSession s,string id,string until="oath",bool reload=false)
        {
            void R() { if(reload)s=Reload(s); }
            var g=s.Factions.State(id);
            if(g.Status=="")
            {
                if(id=="hunters")Camped(s,Biome.Mountain,"sleep");
                Seat(s,id);
                string join=s.Factions.Acts(id).First(x=>x.Id.StartsWith("join") && x.Block=="").Id;
                Do(s,id,join); R();
            }
            if(until=="entry")return s;
            switch(id)
            {
                case "merchants":
                    if(s.Factions.Places(id).Length>0) { Site(s,id,"Gümrükteki sandık","take"); R(); }
                    Seat(s,id); Do(s,id,s.Factions.Acts(id).Any(x=>x.Id=="labour")?"labour":"deliver"); break;
                case "thieves":
                    if(s.Factions.Acts(id).Any(x=>x.Id=="steal")) { Do(s,id,"steal"); R(); }
                    Seat(s,id); Do(s,id,s.Factions.Acts(id).Any(x=>x.Id=="labour")?"labour":"deliver"); break;
                case "mercs": Site(s,id,"Devrik araba","talk"); R(); Seat(s,id); Do(s,id,"report"); break;
                case "academy":
                    Site(s,id,"Taş Köprü’de ölçüm","measure"); R(); int at=s.Hour;
                    s.PlaceAt(new(-2,2)); Until(s,()=>s.Hour==at); Site(s,id,"Un Değirmeni’nde ölçüm","measure"); R();
                    Seat(s,id); Do(s,id,"submit"); break;
                case "hunters": Site(s,id,"Yanık yamaç","g"); R(); Site(s,id,"Yanık yamaç","k"); Seat(s,id); Do(s,id,"say:lightning"); break;
                case "imperials": Site(s,id,"Merrin’in mektubu","give"); R(); Site(s,id,"Zarek’in mektubu","back"); Seat(s,id); Do(s,id,"report"); break;
                default:
                    Do(s,id,"ring");
                    for(int i=0;i<3;i++) { R(); Do(s,id,Read(s)); }
                    break;
            }
            R();
            Assert(s.Factions.Rank(id)==1 && s.Factions.Standing(id)==10,$"{id} giriş: rütbe {s.Factions.Rank(id)}, güven {s.Factions.Standing(id)}");
            if(until=="rank1")return s;
            Seat(s,id); Do(s,id,"trial"); R();
            switch(id)
            {
                case "merchants": Do(s,id,"sum:share"); break;
                case "thieves": Purse(s); R(); Seat(s,id); Do(s,id,"prove"); break;
                case "mercs": Camped(s,Biome.Plains,"watch"); R(); Seat(s,id); Do(s,id,"prove"); break;
                case "academy":
                    Do(s,id,"read"); string text=s.Factions.Line(id); R(); Do(s,id,"hide"); R();
                    Do(s,id,s.Factions.Acts(id).First(x=>x.Id.StartsWith("copy:") && text.Contains(x.Label)).Id); break;
                case "hunters": for(int i=0;i<3;i++) { Site(s,id,"Kartal yuvası","wait"); R(); } break;
                case "imperials":
                    Do(s,id,"sit");
                    for(int i=0;i<3;i++) { R(); Do(s,id,s.Factions.Acts(id).First(x=>x.Label.Contains(GuildData.Current.Objections[i].Good)).Id); }
                    break;
                default: Site(s,id,"Sınır taşı","calm"); R(); Site(s,id,"Sınır taşı","lift"); Seat(s,id); Do(s,id,"prove"); break;
            }
            R();
            Assert(s.Factions.State(id).Step=="oath" && s.Factions.Standing(id)==25,$"{id} sınavı: {s.Factions.State(id).Step}, {s.Factions.Standing(id)}");
            if(until=="trial")return s;
            Seat(s,id); Do(s,id,"oath"); R();
            Assert(s.Factions.Rank(id)==2,"Yemin "+id);
            return s;
        }
        static string Read(GameSession s)
        {
            string line=s.Factions.Line("drakmor");
            return line.Contains("omzu")?"side":line.Contains("Soluğunu")?"back":"in";
        }
        static string Snapshot(GameSession s)=>string.Join("\n",s.Flags.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+"="+x.Value))+"|"+s.Player.Gold+"|"+s.Player.Health+"|"+
            string.Join(",",s.Player.Inventory.Items.Select(x=>x.Name))+"|"+s.TotalHours+"|"+s.Player.Experience;

        Run("Gruplar · yedi grup, karşılıklı yemin, ayrı rakip ve gerçek temsilci",()=>
        {
            Assert(Factions.All.SequenceEqual(all),"Kadro "+string.Join(",",Factions.All));
            string root=AppContext.BaseDirectory;
            while(!File.Exists(Path.Combine(root,"RetroRpg.sln")))root=Path.GetDirectoryName(root)!;
            foreach(string id in all)
            {
                var g=Factions.Info(id);
                Assert(JusticeData.Current.Towns.ContainsKey(g.Seat) && g.Rival!=id && g.Ranks.Length==3 && g.Ranks.Select(x=>x.Perk).Distinct().Count()==3,id+" kaydı");
                Assert(g.NpcId!=""?ResidentData.All.Any(x=>x.Person.NpcId==g.NpcId && x.Person.Settlement==g.Seat):g.Art==$"characters/guild-portraits-v1/{id}.png" && File.Exists(Path.Combine(root,g.Art)) && PngSize(Path.Combine(root,g.Art))==(256,256),id+" temsilcisi");
                Assert(g.Clash=="" || Factions.Info(g.Clash).Clash==id,id+" yemini tek taraflı");
                Assert(Factions.Verdicts(id).Length==3 && Factions.Verdicts(id).Any(v=>v.Up) && Factions.Verdicts(id).Any(v=>!v.Up),id+" kararları");
                foreach(var v in Factions.Verdicts(id))
                    foreach(var e in v.Echoes ?? [])
                        Assert(e.To!=id && all.Contains(e.To) && Factions.Arrival(e.From,Factions.Info(e.To).Seat,0) is >=0 and <24*40,$"{id}/{v.Id} haberi {Factions.Arrival(e.From,Factions.Info(e.To).Seat,0)}");
            }
            Assert(all.Count(id=>Factions.Info(id).Clash=="")==3 && all.Select(id=>Factions.Info(id).Seat).Distinct().Count()==7,"Her grup ötekine düşman");
            string text=File.ReadAllText(Path.Combine(root,"Content","Factions","factions.json"));
            foreach(string secret in secrets)Assert(!text.Contains(secret,StringComparison.OrdinalIgnoreCase),"Metin sırrı açıyor: "+secret);
        });

        Run("Gruplar · bakmak durumu değiştirmez, eski kayıt nötr açılır",()=>
        {
            var s=Reload(Fresh());
            Assert(all.All(id=>s.Factions.State(id).Status=="" && s.Factions.Standing(id)==0 && s.Factions.Rank(id)==0) && !s.Factions.JournalQuests().Any(),"Eski kayıt");
            for(int hour=0;hour<24;hour++)
            {
                string before=Snapshot(s);
                foreach(string town in JusticeData.Current.Towns.Keys) { s.Factions.Seats(town); s.Factions.StepsIn(town); s.Factions.PriceRaise(town,"food"); s.Factions.SettlementChange(town); }
                foreach(string id in all) { s.Factions.Acts(id); s.Factions.Line(id); s.Factions.Learn(id); s.Factions.SeatName(id); }
                Assert(Snapshot(s)==before,"Bakmak kaydı değiştirdi");
                s.AdvanceHours(1);
            }
            Assert(s.Factions is { TradePercent:0,ArgueHelp:0,EscapeHelp:0,TrackBonus:0,GuardHelp:0,Power:0,KnowsBeasts:false,OutlawsKeepAway:false } && s.Factions.WatchHours==Camp.WatchHours,"Üye olmayana hizmet");
            var night=Fresh();
            Until(night,()=>night.Hour==12);
            Assert(!night.Factions.Seats("port").Contains("thieves") && !night.Factions.Known.Contains("thieves") && !night.Factions.Known.Contains("imperials"),"Gizli grup gündüz görünüyor");
            Until(night,()=>night.Hour==22);
            Assert(night.Factions.Seats("port").Contains("thieves") && !night.Factions.SeatName("thieves").Contains("Fener ") && night.Factions.SeatName("thieves")!=Factions.Info("thieves").Name,"Gizli ad açık");
        });

        foreach(string id in all)
            Run($"Gruplar · {Factions.Info(id).Name}: giriş, sınav, yemin ve karar her basamakta yüklenerek biter",()=>
            {
                foreach(var verdict in Factions.Verdicts(id))
                {
                    var s=Play(Fresh(),id,reload:true);
                    Seat(s,id);
                    int gold=s.Player.Gold,trust=s.Factions.Standing(id),wit=s.Player.Stats.Intelligence;
                    Do(s,id,"verdict:"+verdict.Id);
                    s=Reload(s);
                    var n=s.Factions.State(id);
                    Assert(n.Verdict==verdict.Id && n.Step=="done" && s.Player.Gold==gold+verdict.Gold && s.Factions.Standing(id)==trust+verdict.Standing,$"{verdict.Id}: {n.Step}, altın {s.Player.Gold-gold}, güven {s.Factions.Standing(id)-trust}");
                    Assert(verdict.Betray?n is { Status:"expelled",Betrayed:true }:s.Factions.Rank(id)==(verdict.Up?3:2),verdict.Id+" rütbesi");
                    string after=Snapshot(s);
                    foreach(var v in Factions.Verdicts(id))s.Factions.Act(id,"verdict:"+v.Id,Die(20));
                    foreach(string act in new[]{"join","trial","oath","deliver","report","prove","submit"})s.Factions.Act(id,act,Die(20));
                    Assert(Snapshot(s)==after,verdict.Id+" ikinci kez ödüllendi");
                    if(id=="academy")Assert(s.Player.Stats.Intelligence==wit+(verdict.Up?1:0),"Zekâ");
                    if(id=="hunters")Assert(s.Player.Inventory.Items.Count(x=>x.Name==Factions.HookName)==(verdict.Up?1:0),"Kanca");
                }
            });

        Run("Gruplar · vazgeçme, ret, ayrılma ve dönüş hizmetleri kapatır, ödülü tekrarlamaz",()=>
        {
            foreach(string id in all)
            {
                var quit=Play(Fresh(),id,"entry");
                Seat(quit,id);
                int gold=quit.Player.Gold;
                Do(quit,id,"quit");
                Assert(quit.Factions.State(id).Status=="" && quit.Factions.Standing(id)==0 && quit.Player.Gold==gold && quit.Factions.Acts(id).Any(x=>x.Id.StartsWith("join")),id+" vazgeçme");
                var s=Play(Fresh(),id);
                Seat(s,id);
                Do(s,id,"verdict:"+Factions.Verdicts(id).First(v=>v.Up).Id);
                int wit=s.Player.Stats.Intelligence;
                Seat(s,id);
                Do(s,id,"leave");
                Assert(s.Factions.Rank(id)==0 && s.Factions.Acts(id).Single().Block!="" && s.Factions is { TradePercent:0,ArgueHelp:0,EscapeHelp:0,TrackBonus:0,GuardHelp:0,Power:0,OutlawsKeepAway:false,KnowsBeasts:false },id+" ayrıldı ama hizmet açık");
                s=Reload(s);
                s.AdvanceHours(Factions.RejoinHours);
                Seat(s,id);
                Do(s,id,"rejoin");
                Assert(s.Factions.Rank(id)==2 && s.Factions.State(id).Step=="done" && s.Factions.Acts(id).All(x=>!x.Id.StartsWith("verdict") && x.Id!="trial") && s.Player.Stats.Intelligence==wit &&
                    s.Player.Inventory.Items.Count(x=>x.Name==Factions.HookName)<=1,id+" dönüşü");
            }
        });

        Run("Sandık · iki grup aynı yükü ister, biri alır; ikinci teslim, ikinci ödül ve kopya sandık yok",()=>
        {
            GameSession Both()
            {
                var s=Play(Fresh(),"merchants","entry");
                return Play(s,"thieves","entry");
            }
            var s=Both();
            Site(s,"merchants","Gümrükteki sandık","take");
            Assert(s.Player.Inventory.Items.Count(x=>x.Name==Factions.CrateName)==1 && s.Factions.Places("merchants").Length==0 && !s.Living.Sell(new ShopService(),"gold-port",s.Player.Inventory.Items.First(x=>x.Name==Factions.CrateName),out _),"Tek sandık");
            s=Reload(s);
            var fence=Reload(s);
            Seat(s,"merchants");
            Do(s,"merchants","deliver");
            Seat(s,"thieves");
            Assert(s.Player.Inventory.Items.All(x=>x.Name!=Factions.CrateName) && s.Factions.Acts("thieves").All(x=>x.Id is not ("deliver" or "steal")),"İkinci teslim");
            int gold=s.Player.Gold;
            Do(s,"thieves","labour");
            Assert(s.Player.Gold==gold && s.Factions.Rank("thieves")==1,"Karşılıksız giriş");
            // Aynı sandık öteki uca: imza limanda kaldığı için haber sonra Tuz Yolu'na varır.
            Seat(fence,"thieves");
            Do(fence,"thieves","deliver");
            var news=fence.Factions.News.Single();
            Assert(news is { To:"merchants",Applied:false } && news.Due>fence.TotalHours,"Haber hemen vardı");
            while(fence.TotalHours<news.Due)
            {
                Assert(fence.Factions.Standing("merchants")==0,"Haberden önce güven düştü");
                if(fence.Factions.Open("merchants"))Assert(fence.Factions.Line("merchants").Contains("bilmiyorum") && !fence.Factions.Line("merchants").Contains("Fener"),"Lonca sırrı bildi");
                fence.AdvanceHours(1);
                fence=Reload(fence);
            }
            Assert(fence.Factions.Standing("merchants")==-25,"Haber "+fence.Factions.Standing("merchants"));
            fence.AdvanceHours(300);
            Assert(fence.Factions.Standing("merchants")==-25,"Haber iki kez işledi");
            Seat(fence,"merchants");
            Assert(fence.Factions.Acts("merchants").Single(x=>x.Id=="labour").Block!="","Güvenini yitiren aday çalıştı");
            Do(fence,"merchants","atone-work");
            Do(fence,"merchants","labour");
            Assert(fence.Factions.Rank("merchants")==1 && fence.Factions.Acts("merchants").All(x=>!x.Id.StartsWith("atone")),"Telafi bir kez");
        });

        Run("Sandık · görülmeden alınan bilinmez, görülen dosyaya girer, geri verilen gümrüğe döner",()=>
        {
            GameSession Night(int die)
            {
                var s=Play(Play(Fresh(),"merchants","entry"),"thieves","entry");
                Seat(s,"thieves");
                s.Justice.Masked=false;
                Do(s,"thieves","steal",die);
                return s;
            }
            var dark=Night(20);
            Do(dark,"thieves","deliver");
            dark.AdvanceHours(24*20);
            Assert(dark.Justice.Cases.Single(c=>!c.Innocent) is { Stage:CrimeStage.Found,Fine:0 } && dark.Factions.Standing("merchants")==0 && dark.Factions.News.Length==0,"Tanıksız iş loncaya ulaştı");
            var seen=Night(2);
            Do(seen,"thieves","deliver");
            seen.AdvanceHours(LivingWorld.LocalNewsHours);
            var c=seen.Justice.Cases.Single();
            Assert(c.Stage==CrimeStage.Named && seen.Justice.Wanted("port").Length==1,"Görülen hırsızlık "+c.Stage);
            int due=seen.Justice.NoticeHour(c,"salt");
            Assert(due<int.MaxValue && seen.Factions.Standing("merchants")==0,"İlan yolu");
            seen.AdvanceHours(due-seen.TotalHours);
            Assert(seen.Factions.Standing("merchants")==-25,"İlan loncaya varmadı");
            var back=Night(20);
            int id=back.Justice.Cases.Single().Id;
            back.Justice.GiveBack(id);
            Assert(back.Player.Inventory.Items.All(x=>x.Name!=Factions.CrateName) && back.Factions.Places("merchants").Single().Title=="Gümrükteki sandık","Sandık gümrüğe dönmedi");
            var honest=Night(20);
            Seat(honest,"merchants");
            Do(honest,"merchants","peek");
            int gold=honest.Player.Gold;
            Do(honest,"merchants","deliver");
            Assert(honest.Player.Gold==gold+6 && honest.Justice.Cases.Single().Fate=="returned","Kırık mühür ve kapanan dosya");
        });

        Run("Gruplar · ayrıyken güven kaybı, telafi ve geri dönüş süresi",()=>
        {
            const string id="merchants";
            var s=Play(Fresh(),id);
            Seat(s,id);
            Do(s,id,"leave");
            s.Living.ChangeReputation("guild:"+id,-100);
            var early=Reload(s);
            early.Player.Gold=30;
            Do(early,id,"atone-gold");
            Assert(early.Player.Gold==10 && early.Factions.Rank(id)==0 && early.Factions.Acts(id).Single(x=>x.Id=="rejoin").Block!="","Telafi beklemeyi kaldırdı");
            s.AdvanceHours(Factions.RejoinHours);
            Seat(s,id);
            s.Factions.Act(id,"rejoin",Die(20));
            Assert(s.Factions.State(id).Status=="left" && s.Factions.TradePercent==0,"Güvensiz dönüş reddedilmedi");
            Do(s,id,"atone-work");
            s=Reload(s);
            Seat(s,id);
            Assert(s.Factions.Rank(id)==0 && s.Factions.Acts(id).All(x=>!x.Id.StartsWith("atone")),"Telafi üyeliği açtı ya da tekrarlanıyor");
            Do(s,id,"rejoin");
            Assert(s.Factions.TradePercent==-5,"Telafi sonrası hizmet dönmedi");
        });

        Run("Yemin · yalnız iki çift çatışır, önceden söylenir, öteki gruplar birlikte tutulur",()=>
        {
            foreach(var (a,b) in new[]{("merchants","thieves"),("thieves","merchants"),("imperials","drakmor"),("drakmor","imperials")})
            {
                var s=Play(Play(Fresh(),a),b,"trial");
                Seat(s,b);
                Assert(s.Factions.Acts(b).Single(x=>x.Id=="oath").Block.Contains(Factions.Info(a).Name),$"{a}/{b} çatışması yok");
                string before=Snapshot(s);
                s.Factions.Act(b,"oath",Die(20));
                Assert(Snapshot(s)==before && s.Factions.Rank(b)==1,"Çatışan yemin edildi");
                // Karşı taraf öteki üyeliği bilmez.
                Assert(!s.Factions.Line(b).Contains(Factions.Info(a).Name),"Temsilci gizli üyeliği söyledi");
                Seat(s,a);
                Do(s,a,"leave");
                Seat(s,b);
                Do(s,b,"oath");
                s.AdvanceHours(Factions.RejoinHours);
                Seat(s,a);
                Assert(s.Factions.Rank(b)==2 && s.Factions.Acts(a).Single(x=>x.Id=="rejoin").Block!="","Eski yemine arka kapı");
                s.Living.ChangeReputation("guild:"+a,-100);
                s.Factions.Act(a,"atone-work",Die(20));
                Assert(s.Factions.Rank(a)==0 && !s.Factions.State(a).Atoned,"Telafi yemin çatışmasını atladı");
            }
            var many=Fresh();
            foreach(string id in new[]{"merchants","mercs","academy","hunters","drakmor"})many=Play(many,id);
            Assert(new[]{"merchants","mercs","academy","hunters","drakmor"}.All(id=>many.Factions.Rank(id)==2),"Uyumlu gruplar birlikte tutulamadı");
        });

        Run("Karar · sonucu yalnız haber götürür, gizli karar kimseye ulaşmaz, dünya bir kez değişir",()=>
        {
            foreach(string id in all)
                foreach(var v in Factions.Verdicts(id))
                {
                    var s=Play(Fresh(),id);
                    Seat(s,id);
                    var others=all.Where(x=>x!=id).ToDictionary(x=>x,s.Factions.Standing);
                    Do(s,id,"verdict:"+v.Id);
                    Assert(others.All(x=>s.Factions.Standing(x.Key)==x.Value),v.Id+" kararı anında duyuldu");
                    var news=s.Factions.News.Where(x=>x.Key.StartsWith("verdict:")).ToArray();
                    Assert(news.Length==(v.Echoes?.Length ?? 0) && (v.Known=="" || news.Length==0),v.Id+" haber sayısı");
                    s=Reload(s);
                    if(news.Length>0)s.AdvanceHours(news.Max(x=>x.Due)-s.TotalHours);
                    foreach(var other in others)
                        Assert(s.Factions.Standing(other.Key)==other.Value+(v.Echoes ?? []).Where(e=>e.To==other.Key).Sum(e=>e.Amount),$"{v.Id} → {other.Key}: {s.Factions.Standing(other.Key)}");
                }
            var salt=Play(Fresh(),"merchants");
            Seat(salt,"merchants");
            var ration=ShopCatalog.Market.First(x=>x.Id=="ration");
            var before=salt.Living.Settlement("salt");
            int raised=salt.Factions.PriceRaise("salt","food");
            Do(salt,"merchants","verdict:sign");
            Assert(raised==0 && salt.Factions.PriceRaise("salt","food")==15 && salt.Factions.PriceRaise("port","food")==0 && salt.Living.Settlement("salt").Morale==before.Morale-6,"Tarifenin izi");
            Assert(Reload(salt).Living.Settlement("salt")==salt.Living.Settlement("salt"),"İz yüklemede birikti");
            // Tutmayan ikna kararı kapatmaz, aynı sözü ikinci kez denetmez.
            var third=Play(Fresh(),"merchants");
            Seat(third,"merchants");
            Do(third,"merchants","verdict:third",2);
            Assert(third.Factions.State("merchants") is { Step:"idle2",Rank:2 } && third.Factions.Acts("merchants").Single(x=>x.Id=="verdict:third").Block!="" && third.Factions.Acts("merchants").Single(x=>x.Id=="verdict:refuse").Block=="","Tutmayan söz");
        });

        Run("Rütbe · hırsızlık ilanı düşürür, kovulana hizmet kapanır, telafi bir kez, ihanetin dönüşü yok",()=>
        {
            GameSession Trader(bool senior) { var s=Play(Fresh(),"merchants"); Seat(s,"merchants"); if(senior)Do(s,"merchants","verdict:sign"); return s; }
            void Steal(GameSession s)
            {
                s.PlaceAt(StoryCatalog.Greenford);
                s.Justice.Masked=false;
                Until(s,()=>s.Hour==14 && s.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(x=>x.Id=="greater-healing")).Block=="");
                s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(x=>x.Id=="greater-healing")),Die(3));
                s.AdvanceHours(3);
                Assert(s.Justice.Cases.Last().Stage==CrimeStage.Named,"Teşhis");
            }
            var senior=Trader(true);
            Steal(senior);
            int due=senior.Justice.NoticeHour(senior.Justice.Cases.Last(),"salt");
            if(due==int.MaxValue)
            {
                // Yeşilgeçit ilanı iki durakta Tuz Yolu'na varmaz. Liman ilanı varır.
                Assert(senior.Factions.Rank("merchants")==3,"Ulaşmayan ilan rütbe düşürdü");
                senior.Justice.RecordCargo("Kumaş Topu",30,true);
                senior.AdvanceHours(LivingWorld.LocalNewsHours);
                due=senior.Justice.NoticeHour(senior.Justice.Cases.Last(),"salt");
            }
            Assert(due<int.MaxValue && senior.Factions.Rank("merchants")==3,"İlan yolu");
            senior.AdvanceHours(Math.Max(0,due-senior.TotalHours));
            Assert(senior.Factions.Rank("merchants")==2 && senior.Factions.ArgueHelp==0 && senior.Factions.TradePercent==-5,"Rütbe "+senior.Factions.Rank("merchants"));
            senior.AdvanceHours(200);
            Assert(senior.Factions.Rank("merchants")==2,"Aynı ilan iki kez düşürdü");
            Seat(senior,"merchants");
            Do(senior,"merchants","atone-gold");
            Assert(senior.Factions.Rank("merchants")==3,"Telafi rütbeyi vermedi");
            void Again() { senior.Justice.RecordCargo("Kumaş Topu",30,true); senior.AdvanceHours(24*12); }
            Again(); Assert(senior.Factions.Rank("merchants")==2,"İkinci düşüş");
            Again(); Assert(senior.Factions.State("merchants").Status=="expelled" && senior.Factions.TradePercent==0,"Kovulma");
            Seat(senior,"merchants");
            Assert(senior.Factions.Acts("merchants").Length==0 && Reload(senior).Factions.TradePercent==0 && senior.Factions.Line("merchants").Contains("çizgi"),"Kovulana hizmet");
            var traitor=Play(Fresh(),"thieves");
            Seat(traitor,"thieves");
            Do(traitor,"thieves","verdict:sell");
            Assert(traitor.Factions.State("thieves").Betrayed && traitor.Factions.Acts("thieves").Length==0,"İhanetin telafisi var");
            // Sönük Fener ilaç ve ekmek hırsızlığını affetmez, lonca malını affeder.
            var lamp=Play(Fresh(),"thieves");
            Steal(lamp);
            Assert(lamp.Factions.State("thieves").Status=="expelled","İlaç çalan Fitilsiz kaldı");
            Seat(lamp,"thieves");
            lamp.Player.Gold=0;
            Do(lamp,"thieves","atone-work");
            Assert(lamp.Factions.Rank("thieves")==2,"Parasız telafi");
        });

        Run("Hizmet · indirim ortaklıkla toplanmaz, al-sat kazandırmaz, süreler ve sınırlar tutar",()=>
        {
            var s=Play(Fresh(500),"merchants");
            var shop=new ShopService();
            foreach(var (town,location) in s.Living.TradeTowns)
                foreach(var offer in ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).Where(x=>x.CreateItem().CanBeSold))
                    Assert(s.Living.Price(location,LocationService.Market,offer)>=shop.SellPrice(offer.CreateItem()),$"{town}/{offer.Id} alıp satmak kazandırıyor");
            var potion=ShopCatalog.Market.First(x=>x.Id=="greater-healing");
            int member=s.Living.Price("gold-port",LocationService.Market,potion);
            Seat(s,"merchants");
            Do(s,"merchants","leave");
            int plain=s.Living.Price("gold-port",LocationService.Market,potion);
            Assert(member==(plain*95+50)/100,$"Lonca payı {member}/{plain}");
            var pair=Partnership.All["port"];
            s.Flags[$"living:{pair.Id}:tie"]="Ortak";
            Assert(s.Living.Price("gold-port",LocationService.Market,potion)==(plain*90+50)/100,"Ortaklık indirimi");
            s.AdvanceHours(Factions.RejoinHours);
            Seat(s,"merchants");
            Do(s,"merchants","rejoin");
            // Fiyatlar günden güne oynar. İki hâl aynı saatte kıyaslanır.
            s.Flags[$"living:{pair.Id}:tie"]="Ortak"; // Üç günde ikilinin arası değişebilir.
            int together=s.Living.Price("gold-port",LocationService.Market,potion);
            string state=s.Flags["guild:state:merchants"];
            s.Flags.Remove("guild:state:merchants");
            int partner=s.Living.Price("gold-port",LocationService.Market,potion);
            s.Flags["guild:state:merchants"]=state;
            s.Flags[$"living:{pair.Id}:tie"]="Tanışık";
            Assert(s.Factions.TradePercent==-5 && together==partner && s.Living.Price("gold-port",LocationService.Market,potion)>together,$"İndirimler toplandı: birlikte {together}, ortaklık {partner}, lonca {s.Living.Price("gold-port",LocationService.Market,potion)}");
            Assert(Do(s,"merchants","svc:prices").Contains("Yol Azığı"),"Fiyat tahtası");

            var lamp=Play(Fresh(),"thieves");
            Until(lamp,()=>lamp.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(x=>x.Id=="torch")).Block=="" && lamp.Hour==22);
            var loot=new Valuable("Deneme",30);
            lamp.Player.Inventory.Add(loot);
            loot.StolenCase=lamp.Justice.RecordCargo("Deneme",30,false);
            Seat(lamp,"thieves");
            int gold=lamp.Player.Gold;
            Do(lamp,"thieves","svc:fence");
            Assert(lamp.Player.Gold==gold+10 && !lamp.Player.Inventory.Items.Contains(loot) && lamp.Factions.Acts("thieves").Single(x=>x.Id=="svc:fence").Block!="","Karanlık tezgâh");

            var guard=Play(Fresh(),"mercs");
            Assert(guard.Camp.Length("watch")==9 && Fresh().Camp.Length("watch")==10,"Nöbet eğitimi");
            Seat(guard,"mercs");
            gold=guard.Player.Gold;
            var job=guard.Factions.ContractBattle()!;
            job.Resolve(true); job.Resolve(true);
            Assert(guard.Player.Gold==gold+12 && guard.Factions.ContractBattle()==null && Reload(guard).Factions.ContractBattle()==null && guard.Living.BattleGold(job.QuestId,50)==0,"Haftalık iş");
            guard.AdvanceHours(168);
            Until(guard,()=>guard.Factions.Open("mercs"));
            var lost=guard.Factions.ContractBattle()!;
            lost.Resolve(false);
            Assert(guard.Player.Gold==gold+12 && guard.Factions.ContractBattle()!=null,"Kaybedilen iş");
            Do(guard,"mercs","verdict:village");
            guard.PlaceAt(new(34,-3));
            guard.Map.Get(guard.CurrentHex)!.IsDangerous=true;
            guard.Camp.Fire("big",Die());
            Assert(guard.Camp.Odds("sleep").Outlaw==0,"Kın işareti");

            var school=Play(Fresh(),"academy");
            int lessons=0;
            for(int i=0;i<8;i++)
            {
                Seat(school,"academy");
                if(school.Factions.Acts("academy").Single(x=>x.Id=="svc:lesson").Block=="") { Do(school,"academy","svc:lesson"); lessons++; Assert(school.Factions.Acts("academy").All(x=>x.Id!="svc:lesson" || x.Block!=""),"Aynı hafta ikinci ders"); }
                school.AdvanceHours(168);
            }
            Assert(lessons==5,"Ders sayısı "+lessons);
            Seat(school,"academy");
            Do(school,"academy","svc:maps");
            Assert(school.Map.Get(school.Living.Home("glacier")!.Value)!.Discovery==DiscoveryState.Discovered,"Harita odası");

            var track=Play(Fresh(),"hunters");
            Assert(track.Factions.TrackBonus==2 && track.Factions.KnowsBeasts,"İz okuma");
            track.PlaceAt(new(39,-11));
            Until(track,()=>track.Hour==20);
            track.Flags.Remove("camp:raid"); track.Flags.Remove("camp:last");
            int half=track.Camp.Odds("sleep").Beast;
            track.Flags["guild:state:hunters"]=track.Flags["guild:state:hunters"].Replace("\"Rank\":2","\"Rank\":1");
            Assert(half>0 && half==track.Camp.Odds("sleep").Beast/2,"Koku bilgisi "+half);

            var seal=Play(Fresh(),"imperials");
            Assert(seal.Factions.Letters.Length==18 && seal.Factions.GuardHelp==0,"Mektup ağı");
            Seat(seal,"imperials");
            seal.Player.ReceiveDamage(5);
            int hour=seal.TotalHours;
            Do(seal,"imperials","svc:house");
            Assert(seal.Player.Health==seal.Player.MaxHealth && seal.TotalHours==hour+8,"Güvenli ev");
            Seat(seal,"imperials");
            Do(seal,"imperials","verdict:redraw");
            Assert(seal.Factions.GuardHelp==3,"Eski mühür");

            var ring=Fresh();
            int power=ring.Living.OverallPower;
            ring=Play(ring,"drakmor");
            ring.Player.Heal(99);
            Assert(ring.Factions.Power==1,"Kurt dişi");
            Seat(ring,"drakmor");
            Do(ring,"drakmor","svc:table");
            Assert(ring.Factions.Acts("drakmor").Single(x=>x.Id=="svc:table").Block!="","Sofra günde bir");
            Do(ring,"drakmor","verdict:truth");
            Assert(ring.Factions.Power==2 && power>0,"Sınır işareti");
        });

        Run("Hizmet · itiraz, kaçış ve nöbetçi iknasında aynı sayı hem gösterilir hem çözülür",()=>
        {
            void Caught(GameSession s)
            {
                s.Justice.Masked=false;
                s.Justice.RecordCargo("Kumaş Topu",30,true);
                s.AdvanceHours(LivingWorld.LocalNewsHours);
                s.Justice.Masked=true;
            }
            int Need(GameSession s,string act)=>s.Justice.LawActs("port",true).Single(x=>x.Id==act).Check!.Dc;
            var plain=Fresh();
            Caught(plain); plain.Justice.Masked=true;
            var lamp=Play(Fresh(),"thieves");
            Seat(lamp,"thieves"); Do(lamp,"thieves","verdict:burn");
            int stale=lamp.Justice.Cases.Length;
            Caught(lamp);
            Assert(Need(lamp,"slip")==Need(plain,"slip")-3 && lamp.Justice.Cases.Length==stale+1,"Gece yolu");
            var trade=Play(Fresh(),"merchants");
            Seat(trade,"merchants"); Do(trade,"merchants","verdict:sign");
            Caught(trade);
            Assert(Need(trade,"argue")==Need(plain,"argue")-3,"Kefil senedi");
        });

        Run("Ölçüm · iş yanlış yapılınca süre ve güven bedeli bir kez, doğru yol hep açık kalır",()=>
        {
            var sum=Play(Fresh(),"merchants","rank1");
            Seat(sum,"merchants"); Do(sum,"merchants","trial");
            Do(sum,"merchants","sum:equal");
            Assert(sum.Factions.Standing("merchants")==7 && sum.Factions.Acts("merchants").Single(x=>x.Id=="sum:share").Block!="","Yanlış hesap");
            sum.AdvanceHours(Factions.TrialHours); Seat(sum,"merchants"); Do(sum,"merchants","sum:share");
            var time=Play(Fresh(),"academy","entry");
            Site(time,"academy","Taş Köprü’de ölçüm","measure");
            int first=time.Hour;
            time.PlaceAt(new(-2,2));
            Until(time,()=>Math.Abs(time.Hour-first)>=3 && time.Hour is >=7 and <18);
            Site(time,"academy","Un Değirmeni’nde ölçüm","measure");
            Seat(time,"academy");
            Assert(time.Factions.Acts("academy").Single(x=>x.Id=="submit").Block.Contains("tutmuyor") && time.Factions.Line("academy").Contains("Gölgeler tutmuyor"),"Farklı saat kabul edildi");
            time.PlaceAt(new(1,-1));
            int second=int.Parse(time.Factions.State("academy").Data[^2..]);
            Until(time,()=>time.Hour==second);
            Site(time,"academy","Taş Köprü’de ölçüm","measure");
            Seat(time,"academy"); Do(time,"academy","submit");
            var copy=Play(Fresh(),"academy","rank1");
            Seat(copy,"academy"); Do(copy,"academy","trial"); Do(copy,"academy","read");
            string recipe=copy.Factions.Line("academy");
            Do(copy,"academy","hide");
            Assert(!copy.Factions.Acts("academy").Where(x=>x.Id.StartsWith("copy:")).All(x=>recipe.Contains(x.Label)) && copy.Factions.Acts("academy").Count(x=>x.Id.StartsWith("copy:") && recipe.Contains(x.Label))==1 &&
                !copy.Factions.Line("academy").Contains("Kök, "),"Tarif yazarken görünüyor");
            Do(copy,"academy",copy.Factions.Acts("academy").First(x=>x.Id.StartsWith("copy:") && !recipe.Contains(x.Label)).Id);
            Assert(copy.Factions.State("academy") is { Step:"trial",Data:"" } && copy.Factions.Standing("academy")==7,"Yanlış kopya");
            var fall=Play(Fresh(),"drakmor","entry");
            int hp=fall.Player.Health;
            Do(fall,"drakmor","ring");
            for(int i=0;i<3;i++) { string right=Read(fall); Do(fall,"drakmor",new[]{"side","back","in"}.First(x=>x!=right)); }
            Assert(fall.Player.Health==Math.Max(1,hp-6) && fall.Factions.Rank("drakmor")==0 && fall.Factions.Acts("drakmor").Single(x=>x.Id=="ring").Block!="","Kaybedilen güreş");
            var shot=Play(Fresh(),"hunters","rank1");
            Seat(shot,"hunters"); Do(shot,"hunters","trial");
            Site(shot,"hunters","Kartal yuvası","wait"); Site(shot,"hunters","Kartal yuvası","shoot");
            Assert(shot.Factions.State("hunters").Count==0 && shot.Factions.Standing("hunters")==2,"Atılan ok");
            var strike=Play(Fresh(),"drakmor","rank1");
            Seat(strike,"drakmor"); Do(strike,"drakmor","trial");
            Site(strike,"drakmor","Sınır taşı","strike"); Site(strike,"drakmor","Sınır taşı","lift",2);
            Seat(strike,"drakmor"); Do(strike,"drakmor","prove");
            Assert(strike.Factions.Standing("drakmor")==9 && strike.Factions.State("drakmor").Step=="oath","Yarım sayılan sınav "+strike.Factions.Standing("drakmor"));
            var door=Play(Fresh(),"imperials","entry");
            Site(door,"imperials","Merrin’in mektubu","give"); Site(door,"imperials","Zarek’in mektubu","door");
            int rep=door.Living.Reputation("citadel");
            var news=door.Factions.News.Single();
            door.AdvanceHours(news.Due-door.TotalHours-1);
            Assert(door.Living.Reputation("citadel")==rep,"Mektup erken bulundu");
            door.AdvanceHours(1);
            Assert(door.Living.Reputation("citadel")==rep-4,"Bulunan mektup");
        });

        Run("Bölük · araba başında dövüş, kaçış ve söz; silahsıza tehdit haberi",()=>
        {
            var s=Play(Fresh(),"mercs","entry");
            s.PlaceAt(new(34,-3));
            var place=s.Factions.StepHere!;
            var fight=s.Factions.SiteBattle(place)!;
            fight.Resolve(false); fight.Resolve(true);
            Assert(s.Factions.Standing("mercs")==-3 && s.Factions.Places("mercs").Length==1,"Kaçış");
            var again=s.Factions.SiteBattle(place)!;
            again.Resolve(false);
            Assert(s.Factions.Standing("mercs")==-3,"Kaçış iki kez yazıldı");
            Assert(s.Factions.ActSite(place,"talk",Die(2)).Roll is { Passed:false } && s.Factions.SiteActs(place).Single(x=>x.Id=="talk").Block!="" && s.Factions.SiteActs(place).Single(x=>x.Id=="fight").Block=="","Tutmayan söz");
            var win=s.Factions.SiteBattle(place)!;
            win.Resolve(true);
            Assert(s.Factions.Places("mercs").Length==0 && s.Factions.SiteBattle(place)==null && Reload(s).Factions.StepHere==null,"Açılan yol");
            var rude=Play(Fresh(),"mercs","entry");
            rude.Living.PressureDispute("greenford",false,Die(20));
            rude.AdvanceHours(24*20);
            Assert(rude.Factions.Standing("mercs") is 0 or -6,"Tehdit haberi "+rude.Factions.Standing("mercs"));
            int once=rude.Factions.Standing("mercs");
            rude.AdvanceHours(24*20);
            Assert(rude.Factions.Standing("mercs")==once,"Aynı tehdit iki kez");
            rude.Living.PressureDispute("windmill",true,Die(20));
            rude.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(rude.Factions.Standing("mercs")==once-6,"Yelhisar’daki tehdit duyulmadı");
        });

        Run("Günlük · her basamakta yer ve rütbe doğru, gizli tarih hiçbir metinde yok",()=>
        {
            List<string> seen=[];
            void Collect(GameSession s,string id)
            {
                foreach(var q in s.Factions.JournalQuests())seen.Add(q.Title+" "+q.Description+" "+q.Note+" "+q.ActiveObjective?.Text);
                seen.Add(s.Factions.Line(id));
                seen.AddRange(s.Factions.Acts(id).Select(x=>x.Label+x.Block));
                seen.AddRange(s.Factions.Places(id).SelectMany(p=>s.Factions.SiteActs(p).Select(x=>x.Label).Append(p.Title).Append(s.Factions.SiteLine(p))));
                seen.AddRange(s.Factions.Logs(id).Select(x=>x.Reason));
            }
            foreach(string id in all)
            {
                foreach(string step in new[]{"entry","rank1","trial","oath"})
                {
                    var s=Play(Fresh(),id,step);
                    Seat(s,id);
                    s.Factions.Learn(id);
                    Collect(s,id);
                    var q=s.Factions.JournalQuests().Single();
                    Assert(q.KindName=="GRUP KAYDI" && q.Description.StartsWith(s.Factions.RankName(id)) && q.ActiveObjective!.Site!=null,id+" günlüğü");
                    if(s.Factions.Places(id).FirstOrDefault() is { } p)Assert(q.ActiveObjective!.Site==p.Hex,id+" hedefi");
                }
                foreach(var v in Factions.Verdicts(id)) { seen.Add(v.Text+v.Outcome+v.Fail+v.Label+Factions.Price(v)+string.Join(" ",(v.Echoes ?? []).Select(e=>e.Reason))); }
            }
            foreach(string secret in secrets)
                Assert(!seen.Any(x=>x.Contains(secret,StringComparison.OrdinalIgnoreCase)),"Sır göründü: "+secret+" · "+seen.FirstOrDefault(x=>x.Contains(secret,StringComparison.OrdinalIgnoreCase)));
        });

        Run("Ana hikâye · hiçbir grup kapı değildir, bekleyen ana olay grup işinden önce açılır",()=>
        {
            var s=Fresh();
            Assert(StoryDirector.EventOnSearch(s,StoryCatalog.Redburg)!=null,"Ana görev yok");
            var before=StoryCatalog.CampaignEvents.Select(x=>x.CanTrigger(s)).ToArray();
            foreach(string id in all)s=Play(s,id,"entry");
            Assert(before.SequenceEqual(StoryCatalog.CampaignEvents.Select(x=>x.CanTrigger(s))),"Adaylık ana görevi değiştirdi");
            var broke=Fresh(0);
            foreach(string id in all)
            {
                var x=Play(Fresh(0),id,"rank1");
                Assert(x.Factions.Rank(id)==1,id+" parasız girilemiyor");
            }
        });
    }
}
