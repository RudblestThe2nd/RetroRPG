using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 02 · suç, bilinmesi ve teşhis üç ayrı durumdur.
internal static partial class Program
{
    static void JusticeTests()
    {
        static GameSession Fresh(int hour=14,bool known=true,int gold=200)
        {
            var s=PrologueDoneSession();
            s.PlaceAt(StoryCatalog.Greenford);
            s.Player.Gold=gold;
            if(known)foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            while(s.Hour!=hour)s.AdvanceHours(1);
            return s;
        }
        static ShopOffer Offer(string id)=>ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).First(x=>x.Id==id);
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static FixedDiceRoller Die(int raw)=>new(raw);
        static CrimeCase Steal(GameSession s,int raw,string id="greater-healing",string location="greenford")
        {
            var result=s.Justice.Commit(s.Justice.PlanTheft(location,LocationService.Market,Offer(id)),Die(raw));
            Assert(result.CaseId>0,"Olay açılmadı: "+result.Text);
            return s.Justice.Case(result.CaseId);
        }
        static string Snapshot(GameSession s)=>string.Join("\n",s.Flags.Where(x=>x.Key!="autosave:utc").OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+"="+x.Value))
            +"|"+s.Player.Gold+"|"+string.Join(",",s.Player.Inventory.Items.Select(x=>x.Name+x.StolenCase))+"|"+s.TotalHours;
        // Teşhis edilmiş, ilanı çıkmış bir olay.
        static CrimeCase Named(GameSession s,string id="greater-healing")
        {
            var c=Steal(s,3,id);
            s.AdvanceHours(3);
            c=s.Justice.Case(c.Id);
            Assert(c.Stage==CrimeStage.Named,"Teşhis bekleniyordu: "+c.Stage);
            return c;
        }

        Run("Kanun · yerleşime özgü hücreler ve avcının iki duruşu",()=>
        {
            var images=new HashSet<string>();
            void CheckArt(string file, int size, byte colorType)
            {
                Assert(File.Exists(file) && PngSize(file)==(size,size),"Görsel yok veya boyutu hatalı: "+file);
                var data=File.ReadAllBytes(file);
                Assert(data[25]==colorType,"PNG renk tipi hatalı: "+file);
                Assert(images.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(data))),"Aynı görsel tekrarlandı: "+file);
            }
            foreach(string town in JusticeData.Current.Towns.Keys)
                CheckArt($"assets/justice-v1/cells/{town}.png",800,2);
            foreach(string pose in new[]{"idle","attack"})
                CheckArt($"characters/justice-v1/hunter-{pose}.png",256,6);
        });

        Run("Suç · yasa verisi 18 yer, 40 tanık ve gerçek programlarla uyumlu",()=>
        {
            Assert(JusticeData.Current.Towns.Count==18 && JusticeData.Current.People.Count==40,"Kadro");
            foreach(var law in JusticeData.Current.Towns.Values)
            {
                var owner=ResidentData.All.Single(x=>x.Person.NpcId==law.Home.Owner);
                Assert(owner.Person.Settlement==law.Town,law.Town+" sahibi");
                var places=owner.Schedule.Plans[^1].Slots.Select(x=>x.Place).ToArray();
                Assert(places.Contains(law.Home.Room) && places.Any(x=>x!=law.Home.Room),law.Town+" evi hiç boş kalmıyor ya da hep boş");
                Assert(law.Bribe==(law.BribeLine=="") && law.Testimonies is 1 or 2,law.Town+" yasası");
            }
            Assert(JusticeData.Current.Towns.Values.Where(x=>x.HomePercent>100).Select(x=>x.Town).SequenceEqual(["roots"]),"Kökiskele'de ev dokunulmazlığı");
            Assert(JusticeData.Current.Towns.Values.Select(x=>x.Custom).Distinct().Count()==18 &&
                JusticeData.Current.People.Values.Select(x=>x.Saw).Distinct().Count()==40,"Kopya metin");
        });

        Run("Suç · planlamak, bakmak ve satın almak suç değildir, eski kayıt temizdir",()=>
        {
            var s=Fresh();
            string before=Snapshot(s);
            foreach(var offer in ShopCatalog.Market) { var p=s.Justice.PlanTheft("greenford",LocationService.Market,offer); s.Justice.Risks(p); s.Justice.Check(p); }
            foreach(var x in ResidentData.All)s.Justice.PlanPurse(x.Person.NpcId);
            foreach(string town in JusticeData.Current.Towns.Keys) { s.Justice.PlanHome(town); s.Justice.LawActs(town,true); s.Justice.Learn(town); }
            Assert(!s.Justice.JournalQuests().Any() && Snapshot(s)==before,"Bakmak durumu değiştirdi");
            Assert(s.Living.Purchase(new ShopService(),"greenford",LocationService.Market,Offer("ration"),out _) && s.Justice.Cases.Length==0,"Satın alma suç sayıldı");
            var old=Reload(s);
            Assert(old.Justice.Cases.Length==0 && old.Player.Inventory.Items.All(x=>x.StolenCase==0) && old.Justice.Jail==null,"Eski kayıt");
            Assert(!s.Justice.CanSteal("castle-9-9") && !s.Justice.CanSteal("stall:greenford"),"Tanığı olmayan yol yerleşimi");
        });

        Run("Suç · tanıksız: gece boş tezgâhta zar yok, eksik sonra bulunur, ceza doğmaz",()=>
        {
            var s=Fresh(22);
            var plan=s.Justice.PlanTheft("greenford",LocationService.Market,Offer("greater-healing"));
            Assert(plan.Watchers.Length==0 && s.Justice.Check(plan)==null && !s.Justice.Attended("greenford",LocationService.Market),"Tezgâh boş değil");
            int stock=s.Living.Stock("greenford","greater-healing");
            var c=Steal(s,1);
            Assert(c is { Taken:true,Stage:CrimeStage.Hidden,Witnesses.Length:0 } && s.Living.Stock("greenford","greater-healing")==stock-1,"Alınan mal");
            Assert(s.Player.Inventory.Items.Single(x=>x.StolenCase==c.Id).Name.StartsWith("Güçlü"),"Kaynak izlenmiyor");
            int rep=s.Living.Reputation("greenford");
            while(s.Hour!=10)s.AdvanceHours(1);
            Assert(s.Justice.Case(c.Id).Stage==CrimeStage.Hidden,"Sahibi dönmeden fark edildi");
            s.AdvanceHours(2);
            Assert(s.Justice.Case(c.Id).Stage==CrimeStage.Found,"Sahibi eksiği görmedi");
            s.AdvanceHours(24*10);
            Assert(s.Justice.Case(c.Id) is { Stage:CrimeStage.Found,Fine:0 } && s.Living.Reputation("greenford")==rep && s.Justice.Wanted("greenford").Length==0
                && !s.Flags.ContainsKey("social:crime:theft"),"Tanıksız suça ceza yazıldı");
            s.AdvanceHours(24*21);
            Assert(s.Justice.Case(c.Id) is { Stage:CrimeStage.Closed,Fate:"cold" },"Olay hiç soğumadı");
        });

        Run("Suç · gündüz aynı eylem zar ister, önizleme sonuçla aynıdır",()=>
        {
            for(int raw=1;raw<=20;raw++)
            {
                var s=Fresh();
                var plan=s.Justice.PlanTheft("greenford",LocationService.Market,Offer("greater-healing"));
                var check=s.Justice.Check(plan)!;
                Assert(plan.Watchers.Any(x=>x.Npc=="tuccar" && x.Near) && plan.Watchers.All(x=>x.Npc is not "hanci"),"Handaki Vark pazarı görüyor");
                var result=s.Justice.Commit(plan,Die(raw));
                bool unseen=result.CaseId>0 && s.Justice.Case(result.CaseId).Witnesses.Length==0;
                Assert(result.Roll!.Check==check && result.Roll.Passed==(raw>=check.Minimum) && unseen==(raw>=check.Minimum),$"Zar {raw}, gereken {check.Minimum}");
                Assert(s.Justice.Case(result.CaseId).Taken==(raw!=1),"Doğal 1");
                Assert(s.Justice.Commit(plan,Die(20)).CaseId==0,"Aynı plan iki kez işledi");
            }
        });

        Run("Suç · tek tanık: teşhis, ceza, itibar ve haber bir kez yazılır",()=>
        {
            var s=Fresh();
            int rep=s.Living.Reputation("greenford"),trust=s.Living.Relation("tuccar","trust");
            var c=Named(s);
            Assert(s.Living.Reputation("greenford")==rep-8 && s.Living.Relation("tuccar","trust")==trust-10 && s.Flags.ContainsKey("social:event:news-market-theft")==false,"İlk etki");
            int fine=c.Fine;
            Assert(fine==4+18,"Ceza "+fine);
            string before=Snapshot(s);
            for(int i=0;i<5;i++) { s.Justice.LawActs("greenford",true); s.Justice.Wanted("greenford"); s.Justice.JournalQuests().ToArray(); s.Justice.Bill("greenford"); }
            Assert(Snapshot(s)==before,"Ekran açmak kaydı değiştirdi");
            s.AdvanceHours(48);
            Assert(s.Justice.Case(c.Id).Fine==fine && s.Living.Reputation("greenford")==rep-8 && s.Living.Relation("tuccar","trust")==trust-10,"Yeni ifadeler cezayı büyüttü");
            Assert(s.Flags.ContainsKey("social:event:news-market-theft"),"Haber başlamadı");
            Assert(s.Living.TownStanding("greenford").Fear==0 && s.Living.PersonStanding("tuccar").Fear==0,"Aranma korkuya karıştı");
            Assert(s.Living.TradeRefusal("greenford","lockpicks")!="" && s.Living.TradeRefusal("greenford","ration")=="" && s.Living.TradeRefusal("greenford","torch")=="","Tezgâh kuralı");
        });

        Run("Suç · çelişkili tanık: iki farklı ifade ceza doğurmaz, itirazla ya da zamanla düşer",()=>
        {
            GameSession? found=null;
            for(int seed=0;seed<40 && found==null;seed++)
            {
                var s=Fresh(11,false);
                s.AdvanceHours(24); // İkinci gün yağmurlu, Tilda handadır.
                s.Story.SetFlag("npc:tuccar:seen");
                s.Flags["social:seed"]=seed.ToString();
                var c=Steal(s,3);
                if(!c.Witnesses.Any(w=>w is { Npc:"ciftci",View:"wrong",Suspect:"yolcu" }))continue;
                Assert(c.Witnesses.Single(w=>w.Npc=="tuccar").View=="clear","Tovin tanımadı");
                // İki ifade aynı saatte verilsin.
                s.Flags["crime:case:"+c.Id]=System.Text.Json.JsonSerializer.Serialize(c with { Witnesses=c.Witnesses.Select(w=>w with { Intent="report",Due=s.TotalHours+3 }).ToArray() });
                found=s;
            }
            Assert(found!=null,"Tilda hiç yanılmadı");
            found!.AdvanceHours(3);
            int id=found.Justice.Cases.Single().Id;
            Assert(found.Justice.Case(id).Stage==CrimeStage.Disputed && found.Justice.Wanted("greenford").Length==0,"Çelişki teşhise döndü");
            var late=Reload(found);
            late.AdvanceHours(Justice.DoubtHours);
            Assert(late.Justice.Case(id) is { Stage:CrimeStage.Found,Dropped:true,Fine:0 },"Şüphe düşmedi");
            var act=found.Justice.CaseActs(id).Single(x=>x.Id=="argue");
            Assert(found.Justice.ActCase(id,"argue",Die(act.Check!.Minimum)).Roll!.Passed && found.Justice.Case(id).Stage==CrimeStage.Found,"İtiraz");
        });

        Run("Suç · yanlış teşhis düzelir: suçsuz Zarek aklanır, doğruyu söyleyenin cezası yarımdır",()=>
        {
            GameSession Wrong()
            {
                for(int seed=0;seed<60;seed++)
                {
                    var s=Fresh(7);
                    s.Flags["social:seed"]=seed.ToString();
                    s.Justice.Masked=true;
                    var c=Steal(s,2);
                    if(!c.Witnesses.Any(w=>w.View=="wrong"))continue;
                    s.AdvanceHours(25);
                    Assert(s.Justice.Case(c.Id).Stage==CrimeStage.Misnamed,"Yanlış ifade "+s.Justice.Case(c.Id).Stage);
                    s.Justice.Learn("greenford");
                    Assert(s.Justice.Status(s.Justice.Case(c.Id)).Contains("Zarek") && s.Justice.Wanted("greenford").Length==0,"Suçlanan kişi");
                    return s;
                }
                throw new InvalidOperationException("Yanlış teşhis çıkmadı");
            }
            var clue=Wrong();
            int id=clue.Justice.Cases.Single().Id;
            Assert(clue.Justice.ActCase(id,"clue",Die(20)).Roll!.Passed && clue.Justice.Case(id) is { Stage:CrimeStage.Found,Dropped:true },"İz");
            var honest=Wrong();
            int rep=honest.Living.Reputation("greenford");
            honest.Justice.ActCase(id,"confess",Die(20));
            honest.Justice.ActCase(id,"confess",Die(20));
            Assert(honest.Justice.Case(id) is { Stage:CrimeStage.Named,Fine:11 } && honest.Living.Reputation("greenford")==rep,"İtiraf cezası "+honest.Justice.Case(id).Fine);
            honest.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(honest.Living.TownStanding("greenford").Respect==4,"İtiraf saygısı bir kez");
        });

        Run("Suç · oyuncuya atılan suç: heybe açılınca aklanır, gerçek çalıntı saklanamaz",()=>
        {
            GameSession Blamed()
            {
                var s=Fresh();
                s.AdvanceHours(24*5);
                Assert(s.Justice.Cases.Single() is { Innocent:true,Stage:CrimeStage.Disputed },"Suçlama gelmedi");
                return s;
            }
            var s=Blamed();
            int gold=s.Player.Gold,rep=s.Living.Reputation("greenford"),id=s.Justice.Cases.Single().Id;
            s=Reload(s);
            Assert(!s.Justice.Confronts("greenford") && s.Justice.CaseActs(id).All(x=>x.Id!="confess"),"Suçsuz oyuncu yakalandı");
            s.Justice.ActCase(id,"bag",Die(1));
            Assert(s.Justice.Case(id) is { Stage:CrimeStage.Closed,Fate:"cleared",Fine:0 } && s.Player.Gold==gold && s.Living.Reputation("greenford")==rep,"Aklanma");
            s.AdvanceHours(24*20);
            Assert(s.Justice.Cases.Length==1,"Suçlama tekrarlandı");
            var wait=Blamed();
            wait.AdvanceHours(Justice.DoubtHours);
            Assert(wait.Justice.Case(id).Fate=="cleared","Bekleyen aklanmadı");
            var guilty=Blamed();
            while(guilty.Hour!=22)guilty.AdvanceHours(1);
            var theft=Steal(guilty,1);
            guilty.Justice.ActCase(id,"bag",Die(1));
            Assert(guilty.Justice.Case(theft.Id).Stage==CrimeStage.Named,"Heybedeki çalıntı görülmedi");
        });

        Run("Suç · kanıt: kimlik bağı olmayan iz teşhis getirmez, tanıdığın iz 12 saat sonra getirir",()=>
        {
            GameSession Break(bool known,bool masked,out int id)
            {
                var s=Fresh(21,known);
                s.Player.Inventory.Add(Offer("lockpicks").CreateItem());
                s.Player.Stats.Dexterity=24;
                s.Justice.Masked=masked;
                var plan=s.Justice.PlanHome("greenford");
                Assert(plan.Watchers.Length==0 && plan.Lock==10,"Ambar "+plan.Lock);
                var r=s.Justice.Commit(plan,Die(4));
                id=r.CaseId;
                Assert(id>0 && s.Player.Inventory.Items.OfType<Valuable>().Single().StolenCase==id,"Eve girilemedi: "+r.Text);
                while(s.Justice.Case(id).Stage==CrimeStage.Hidden)s.AdvanceHours(1);
                Assert(s.Justice.Case(id).Stage==CrimeStage.Found && s.Hour==6,"Tovin ambara altıda gelir");
                return s;
            }
            var tied=Break(true,false,out int id);
            tied.AdvanceHours(11);
            Assert(tied.Justice.Case(id).Stage==CrimeStage.Found,"İz erken bağlandı");
            tied.AdvanceHours(1);
            Assert(tied.Justice.Case(id).Stage==CrimeStage.Named,"Tanıdık iz bağlanmadı");
            foreach(var (known,masked) in new[]{(false,false),(true,true)})
            {
                var loose=Break(known,masked,out id);
                loose.AdvanceHours(100);
                Assert(loose.Justice.Case(id) is { Stage:CrimeStage.Found,Fine:0 } && loose.Justice.Wanted("greenford").Length==0,"Kimliksiz iz ceza getirdi");
            }
        });

        Run("Suç · haber ulaşmadan başka yerleşimde tutuklama yok, küçük ceza yayılmaz",()=>
        {
            var s=Fresh();
            var c=Named(s);
            int due=s.Justice.NoticeHour(c,"citadel");
            Assert(due>s.TotalHours && due<int.MaxValue,"Kale ilanı "+due);
            while(s.TotalHours<due)
            {
                Assert(s.Justice.Wanted("citadel").Length==0 && s.Living.TradeRefusal("quest-castle","lockpicks")=="","Haberden önce arandı");
                s.PlaceAt(StoryCatalog.Redburg);
                Assert(!s.Justice.Confronts("citadel"),"Haberden önce durduruldu");
                s.AdvanceHours(1);
            }
            Assert(s.Justice.Wanted("citadel").Length==1,"İlan ulaştı ama aranmadı");
            // Kalede bekleyen ana görev önce gelir, bitince nöbetçi durdurur.
            Assert(StoryDirector.EventOnSearch(s,StoryCatalog.Redburg)?.Id=="redburg-archive" && !s.Justice.Confronts("citadel"),"Ana görev kesildi");
            StoryDirector.Finish(s,StoryCatalog.Find("redburg-archive")!);
            s.Story.ActiveNodeId=null;
            Assert(s.Justice.Confronts("citadel"),"Nöbetçi durdurmadı");
            var small=Fresh();
            var ration=Named(small,"ration");
            Assert(ration.Fine<Justice.NoticeFine && small.Justice.NoticeHour(ration,"citadel")==int.MaxValue,"Bir azık için kale ilanı çıktı");
            s.AdvanceHours(Justice.NoticeHours);
            Assert(s.Justice.Case(c.Id).Fate=="lapsed" && s.Justice.Wanted("greenford").Length==0,"Bildirim süresi");
        });

        Run("Tanık · ikna, sus payı, tehdit ve koruma; aynı şahitlik bir kez işler",()=>
        {
            GameSession Seen(out int id) { var s=Fresh(); id=Steal(s,3).Id; return s; }
            for(int raw=1;raw<=20;raw++)
            {
                var s=Seen(out int id);
                var act=s.Justice.WitnessActs(id,"ciftci").Single(x=>x.Id=="persuade");
                var r=s.Justice.ActWitness(id,"ciftci","persuade",Die(raw));
                Assert(r.Roll!.Passed==(raw>=act.Check!.Minimum) && (s.Justice.Case(id).Witnesses.Single(w=>w.Npc=="ciftci").Intent=="silent")==r.Roll.Passed,"İkna "+raw);
                Assert(s.Justice.ActWitness(id,"ciftci","persuade",Die(20)).Roll==null,"İkinci deneme");
            }
            var pay=Seen(out int paid);
            int gold=pay.Player.Gold;
            pay.Justice.ActWitness(paid,"ciftci","pay",Die(1));
            pay.Justice.ActWitness(paid,"ciftci","pay",Die(1));
            Assert(pay.Player.Gold==gold-13 && pay.Justice.WitnessActs(paid,"tuccar").Single(x=>x.Id=="pay").Block!="","Sus payı "+(gold-pay.Player.Gold));
            var threat=Seen(out int bold);
            int rep=threat.Living.Reputation("greenford");
            threat.Justice.ActWitness(bold,"ciftci","threat",Die(20));
            threat.Justice.ActWitness(bold,"ciftci","threat",Die(20));
            Assert(threat.Living.PersonStanding("ciftci").Fear==35 && threat.Living.Reputation("greenford")==rep-3 &&
                threat.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:threat:ciftci"))==1,"Tehdit iki kez yazıldı");
            // Garnizonun koruduğu Orren için tehdit zarı atılmaz.
            var guard=Fresh();
            guard.PlaceAt(StoryCatalog.Redburg);
            guard.Justice.Commit(guard.Justice.PlanPurse("citadel-yoldas"),Die(1));
            int orren=guard.Justice.Cases.Single().Id;
            var option=guard.Justice.WitnessActs(orren,"citadel-yoldas").Single(x=>x.Id=="threat");
            string before=Snapshot(guard);
            Assert(option.Check==null && option.Block.Contains("Orren") && guard.Justice.ActWitness(orren,"citadel-yoldas","threat",Die(20)).Roll==null && Snapshot(guard)==before,"ThreatBlock aşıldı");
        });

        Run("Tanık · kişilik, bağ ve korku kararı değiştirir; gizli tanığın adı sızmaz",()=>
        {
            var s=Fresh();
            Assert(s.Justice.Tendency("ciftci","tuccar","greenford")>s.Justice.Tendency("sifaci","tuccar","greenford")+20,"Tilda ile Ilvane aynı davranıyor");
            Assert(s.Justice.Tendency("glacier-yerli","glacier-yoldas","glacier")<30,"Kethri hemen anlatıyor");
            int calm=s.Justice.Tendency("ciftci","tuccar","greenford");
            s.Flags["social:relation:ciftci:trust"]="60";
            Assert(s.Justice.Tendency("ciftci","tuccar","greenford")<=calm-15,"Güven etkisiz");
            GameSession? hidden=null;
            for(int hour=6;hour<18 && hidden==null;hour++)
            {
                var x=Fresh(hour);
                x.Player.Stats.Wisdom=3;
                var c=Steal(x,2);
                if(c.Witnesses.Any(w=>!w.Spotted))hidden=x;
            }
            Assert(hidden!=null,"Gizli tanık çıkmadı");
            var olay=hidden!.Justice.Cases.Single();
            foreach(var w in olay.Witnesses.Where(w=>!w.Spotted))
            {
                string name=ResidentData.All.Single(r=>r.Person.NpcId==w.Npc).Person.Name;
                hidden.AdvanceHours(30);
                hidden.Justice.Learn("greenford");
                Assert(hidden.Justice.CaseWith(w.Npc)==null && !hidden.Justice.JournalQuests().Any(q=>(q.Description+q.Note+q.ActiveObjective?.Text).Contains(name)) &&
                    !hidden.Justice.WitnessNote(hidden.Justice.Case(olay.Id)).Contains(name),name+" adı sızdı");
            }
        });

        Run("Kanun · ifadeden önce, hapiste ve iadeden sonra yükleme her şeyi bir kez değiştirir",()=>
        {
            var s=Fresh();
            int start=s.Player.Gold;
            var c=Steal(s,3);
            string before=Snapshot(s);
            s=Reload(Reload(s));
            Assert(Snapshot(s)==before,"İfade öncesi kayıt değişti");
            var back=Reload(s);
            Assert(back.Justice.GiveBack(c.Id).CaseId==c.Id && back.Player.Inventory.Items.All(x=>x.StolenCase==0),"İade");
            back=Reload(back);
            int rep=back.Living.Reputation("greenford"),stock=back.Living.Stock("greenford","greater-healing");
            back.Justice.GiveBack(c.Id);
            back.AdvanceHours(48);
            Assert(back.Player.Gold==start && back.Justice.Case(c.Id).Fate=="returned" && back.Living.Reputation("greenford")==rep && stock==back.Living.Stock("greenford","greater-healing"),"İade sonrası");
            s.AdvanceHours(3);
            int hour=s.TotalHours;
            s.Justice.ActLaw("greenford","surrender",true,Die(1));
            var term=s.Justice.Jail!;
            Assert(term.Until-hour is >=12 and <=72 && s.TotalHours==hour && s.Player.Inventory.Items.All(x=>x.StolenCase==0),"Hücreye giriş");
            s=Reload(Reload(s));
            Assert(s.Justice.Jail is { } same && same.Until==term.Until && same.Cases.SequenceEqual(term.Cases),"Hücre kaydı");
            s.Justice.ActJail("wait",Die(1));
            Assert(s.TotalHours==term.Until && s.Justice.Jail==null && s.Player.Gold==start && s.Justice.Case(c.Id).Fate=="served","Süre ya da para iki kez değişti");
            s=Reload(s);
            s.Justice.ActJail("wait",Die(1));
            Assert(s.TotalHours==term.Until && !s.Justice.Confronts("greenford"),"İkinci hapis");
        });

        Run("Kanun · ödeme, iade, rüşvet, itiraz, kaçış ve parasız çıkış",()=>
        {
            GameSession Caught(int gold=200) { var s=Fresh(gold:gold); Named(s); return s; }
            var pay=Caught();
            Assert(pay.Justice.Bill("greenford")==40 && pay.Justice.ActLaw("greenford","pay",true,Die(1)).Roll==null && pay.Player.Gold==160 &&
                pay.Player.Inventory.Items.Count(x=>x.Name.StartsWith("Güçlü") && x.StolenCase==0)==1,"Öde");
            pay.Justice.ActLaw("greenford","pay",true,Die(1));
            Assert(pay.Player.Gold==160 && pay.Justice.Wanted("greenford").Length==0,"İki kez ödendi");
            pay.AdvanceHours(1);
            Assert(pay.Living.TradeRefusal("greenford","lockpicks")=="" && pay.Flags.ContainsKey("social:event:news-market-returned"),"Tezgâh açılmadı");
            var give=Caught();
            int rep=give.Living.Reputation("greenford");
            give.Justice.ActLaw("greenford","give",true,Die(1));
            Assert(give.Player.Gold==192 && give.Living.Reputation("greenford")==rep+3 && give.Player.Inventory.Items.All(x=>x.StolenCase==0),"İade indirimi "+give.Player.Gold);
            var used=Caught();
            used.Player.Inventory.Remove(used.Player.Inventory.Items.Single(x=>x.StolenCase>0));
            Assert(used.Justice.LawActs("greenford",true).Single(x=>x.Id=="give").Block!="" && used.Justice.Bill("greenford")==40,"Kullanılan mal bedelsiz kaldı");
            var poor=Caught(0);
            var acts=poor.Justice.LawActs("greenford",true);
            Assert(acts.Single(x=>x.Id=="pay").Block!="" && acts.Single(x=>x.Id=="surrender").Block=="","Parasız çıkış yok");
            poor.Player.ReceiveDamage(poor.Player.Health-3);
            poor.Justice.ActLaw("greenford","surrender",true,Die(1));
            Assert(poor.Justice.JailActs().Single(x=>x.Id=="wait").Block=="" && poor.Justice.JailActs().Single(x=>x.Id=="work").Block!="" ,"Yaralı mahkûm");
            poor.Justice.ActJail("wait",Die(1));
            Assert(poor.Justice.Wanted("greenford").Length==0 && poor.Player.Gold==0 && poor.Player.Health==3,"Parasız oyuncu çıkamadı");
            var bribe=Caught();
            Assert(bribe.Justice.ActLaw("greenford","bribe",true,Die(20)) is { Roll:null } no && no.Text.Contains("Garrick") && bribe.Player.Gold==200 &&
                bribe.Justice.Wanted("greenford").Single().Fine==22 && bribe.Justice.LawActs("greenford",true).Single(x=>x.Id=="bribe").Block!="","Garrick rüşvet aldı");
            var argue=Caught();
            argue.Justice.ActLaw("greenford","argue",true,Die(20));
            argue.Justice.ActLaw("greenford","argue",true,Die(20));
            Assert(argue.Justice.Wanted("greenford").Single().Fine==11,"İtiraz iki kez indirdi");
            var run=Caught();
            run.Justice.ActLaw("greenford","escape",true,Die(20));
            Assert(run.Justice.Wanted("greenford").Single().Fine==26 && !run.Justice.Confronts("greenford"),"Kaçış");
            run.AdvanceHours(Justice.GraceHours);
            Assert(run.Justice.Confronts("greenford"),"Ertesi gün unutuldu");
            run.Justice.ActLaw("greenford","escape",true,Die(1));
            Assert(run.Justice.Jail!=null,"Başarısız kaçış");
            int until=run.Justice.Jail!.Until;
            run.Justice.ActJail("break",Die(1));
            run.Justice.ActJail("break",Die(20));
            Assert(run.Justice.Jail!.Until==until+12,"Kilit iki kez denendi");
        });

        Run("Kanun · rüşvet geçen yer, iki defterli yer ve kültür farkı",()=>
        {
            var port=Fresh();
            port.PlaceAt(WorldLocationCatalog.GoldPort);
            while(port.Hour!=8)port.AdvanceHours(1);
            var c=Steal(port,2,"greater-healing","gold-port");
            port.AdvanceHours(24);
            Assert(port.Justice.Case(c.Id).Stage==CrimeStage.Named && port.Justice.Case(c.Id).Fine==26,"Liman cezası "+port.Justice.Case(c.Id).Fine);
            var bribe=port.Justice.LawActs("port",true).Single(x=>x.Id=="bribe");
            var failed=Reload(port);
            failed.Justice.ActLaw("port","bribe",true,Die(2));
            Assert(failed.Player.Gold==port.Player.Gold && failed.Justice.Case(c.Id).Fine==32 && failed.Justice.LawActs("port",true).Single(x=>x.Id=="bribe").Block!="","Geri çevrilen rüşvet");
            port.Justice.ActLaw("port","bribe",true,Die(bribe.Check!.Minimum));
            Assert(port.Justice.Case(c.Id).Fate=="bribed" && port.Player.Gold==200-19,"Rüşvet "+port.Player.Gold);
            // Kızıl Su Kemeri'nde tek ifade yetmez.
            var aq=Fresh(8);
            var r=aq.Justice.Commit(aq.Justice.PlanPurse("aqueduct-yoldas"),Die(1));
            var both=aq.Justice.Case(r.CaseId);
            Assert(both.Witnesses.Length==2,"İki kâtip de meydanda");
            aq.Flags["crime:case:"+both.Id]=System.Text.Json.JsonSerializer.Serialize(both with { Witnesses=[both.Witnesses[0] with { Intent="report",Due=aq.TotalHours+2 },both.Witnesses[1] with { Intent="report",Due=aq.TotalHours+5 }] });
            aq.AdvanceHours(2);
            Assert(aq.Justice.Case(both.Id).Stage==CrimeStage.Disputed && aq.Justice.Wanted("aqueduct").Length==0,"Tek defterle suçlandı");
            aq.AdvanceHours(3);
            Assert(aq.Justice.Case(both.Id).Stage==CrimeStage.Named,"İki defter tutunca suçlanmadı");
        });

        Run("Kanun · boşalan ve taşınan karakol, ana hikâye ve tutuklama döngüsü",()=>
        {
            var ash=Fresh();
            ash.PlaceAt(ash.Map.Tiles.Values.Single(t=>t.Region?.Id=="ash-highlands" && t.Region.Center==t.Coordinate).Coordinate);
            var id=ash.Justice.Commit(ash.Justice.PlanPurse("ash-yoldas"),Die(1)).CaseId;
            ash.AdvanceHours(6);
            Assert(ash.Justice.Case(id).Stage==CrimeStage.Named && ash.Justice.Wanted("ash").Length==1,"Kül Yaylası");
            ash.Story.SetFlag("ash:ending","spill");
            Assert(ash.Justice.Wanted("ash").Length==0 && ash.Justice.Seat("ash")=="greenford" && ash.Justice.Wanted("greenford").Length==1 && ash.Justice.PlanHome("ash").Block!="","Boş karakol");
            ash.PlaceAt(StoryCatalog.Greenford);
            ash.Justice.ActLaw("greenford","pay",false,Die(1));
            Assert(ash.Justice.Case(id).Fate=="paid","Hesap taşınmadı");
            var roots=RootsReady(true,true,"",true);
            RootsEnd(roots,RootsQuest.Boats);
            Assert(roots.Justice.SeatLabel("roots").Contains("çadır") && roots.Justice.PlanHome("roots").Block=="","Taşınan meclis");

            // Bekleyen ana görev varken köy girişinde kimse durdurmaz.
            var story=new GameSession(Player("Gezgin")) { StorySlotId=StorySlotCatalog.MainStoryId };
            story.Player.Gold=0;
            foreach(var x in ResidentData.All)story.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            while(story.Hour!=14)story.AdvanceHours(1);
            Named(story);
            bool waiting=StoryDirector.EventOnSearch(story,story.CurrentHex) is { } e && StoryCatalog.CampaignEvents.Contains(e);
            Assert(story.Justice.Confronts("greenford")==!waiting,"Ana görev kesildi");
            story.Story.ActiveNodeId=StoryCatalog.PrologueId;
            Assert(!story.Justice.Confronts("greenford") && !story.Justice.MeetHunter(),"Yarım kalan sahne kesildi");
            // Zarı tutmasa bile oyuncu en çok bir kez hapse girer ve hesap kapanır.
            var loop=Fresh(gold:0);
            Named(loop);
            int arrests=0;
            for(int i=0;i<10 && loop.Justice.Confronts("greenford");i++)
            {
                loop.Justice.ActLaw("greenford","escape",true,Die(1));
                arrests++;
                loop.Justice.ActJail("wait",Die(1));
                loop.AdvanceHours(Justice.GraceHours+1);
            }
            Assert(arrests==1 && loop.Justice.Wanted("greenford").Length==0,"Tutuklama döngüsü "+arrests);
        });

        Run("Kanun · çal, sat ve geri al döngüsü kapalı",()=>
        {
            var s=Fresh(22);
            var c=Steal(s,1);
            var item=s.Player.Inventory.Items.Single(x=>x.StolenCase==c.Id);
            var shop=new ShopService();
            Assert(shop.SellPrice(item)==4 && !s.Living.Sell(shop,"greenford",item,out _) && s.Player.Gold==200,"Sahibine geri satıldı");
            Assert(s.Justice.PlanTheft("greenford",LocationService.Market,Offer("healing-potion")).Block!="","Aynı gece ikinci mal");
            Assert(s.Living.Sell(shop,"gold-port",item,out _) && s.Player.Gold==204,"Uzak satış");
            s.AdvanceHours(Justice.WatchedHours);
            Assert(s.Justice.PlanTheft("greenford",LocationService.Market,Offer("greater-healing")).Block!="" && !s.Justice.HasGoods(c),"Açık hesaplı mal yeniden çalındı");
            Assert(s.Justice.GiveBack(c.Id).Text.Contains("verilemez"),"Satılan mal iade edildi");
            // Bir yıl boyunca her gece dene: kazanç aynı sürede satılan normal ganimetin çok altında kalmalı.
            var year=Fresh(22,gold:0);
            for(int day=0;day<60;day++)
            {
                foreach(var offer in ShopCatalog.Market)
                {
                    var plan=year.Justice.PlanTheft("greenford",LocationService.Market,offer);
                    if(plan.Block=="")year.Justice.Commit(plan,Die(20));
                }
                foreach(var loot in year.Player.Inventory.Items.Where(x=>x.StolenCase>0 && x.CanBeSold).ToArray())year.Living.Sell(shop,"gold-port",loot,out _);
                year.AdvanceHours(24);
            }
            Assert(year.Player.Gold<=30,"60 günlük kazanç "+year.Player.Gold);
        });

        Run("Ödül avcısı · büyük ceza, iki gün, en çok iki kez, kayıttan aynı yerde",()=>
        {
            GameSession Hunted()
            {
                var s=Fresh();
                Named(s);
                Assert(!s.Justice.MeetHunter(),"Avcı hemen geldi");
                s.AdvanceHours(48);
                s.PlaceAt(new(2,1));
                Assert(s.Justice.MeetHunter(),"Avcı gelmedi");
                return s;
            }
            var s=Reload(Hunted());
            Assert(s.Justice.Hunter is int id && s.Justice.Case(id).Hunted==1 && s.Justice.HunterActs().Single(x=>x.Id=="surrender").Block=="","Bekleyen avcı");
            var paid=Reload(s);
            paid.Justice.ActHunter("pay",Die(1));
            paid.Justice.ActHunter("pay",Die(1));
            Assert(paid.Player.Gold==200-46 && paid.Justice.Hunter==null && paid.Justice.Wanted("greenford").Length==0,"Avcıya ödeme "+paid.Player.Gold);
            var jail=Reload(s);
            jail.Justice.ActHunter("surrender",Die(1));
            Assert(jail.CurrentHex==StoryCatalog.Greenford && jail.Justice.Jail!=null,"Avcı yanlış yere götürdü");
            var fight=s.Justice.HunterBattle()!;
            fight.Resolve(true);
            fight.Resolve(true);
            Assert(s.Justice.Hunter==null && s.Justice.Cases.Single() is { Hunted:2,Fine:28 },"Dövüş sonucu iki kez işledi");
            s.AdvanceHours(200);
            Assert(!s.Justice.MeetHunter(),"Üçüncü avcı");
            var small=Fresh();
            Named(small,"ration");
            small.AdvanceHours(200);
            Assert(!small.Justice.MeetHunter(),"Azık için avcı");
        });

        Run("Adli kayıt · günlük yalnız öğrenileni, bedeli, yetkiliyi ve süreyi gösterir",()=>
        {
            var s=Fresh();
            var c=Steal(s,3);
            s.PlaceAt(StoryCatalog.Redburg);
            s.AdvanceHours(4);
            Assert(s.Justice.Case(c.Id).Stage==CrimeStage.Named && s.Justice.JournalQuests().Single().Description.StartsWith("Görüldün"),"Uzaktaki oyuncu ifadeyi bildi");
            s.PlaceAt(StoryCatalog.Greenford);
            s.Justice.Learn("greenford");
            var q=s.Justice.JournalQuests().Single();
            Assert(q.KindName=="ADLİ KAYIT" && q.Description.Contains("Ceza 22") && q.Description.Contains("Yeşilgeçit") && q.Note!.Contains("30 gün") && q.ActiveObjective!.Text.Contains("Garrick") &&
                q.ActiveObjective.Site==StoryCatalog.Greenford,q.Description+" / "+q.Note+" / "+q.ActiveObjective?.Text);
            s.Justice.ActLaw("greenford","pay",false,Die(1));
            s.Justice.Learn("greenford");
            Assert(s.Justice.JournalQuests().Single().Status==QuestStatus.Completed,"Kapanan kayıt");
        });
    }
}
