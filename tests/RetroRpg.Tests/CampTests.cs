using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 03 · gece başlangıç, en çok bir kesinti ve kalan uyku olarak tek kez işler.
internal static partial class Program
{
    static void CampTests()
    {
        Run("Kamp · her ırk ve cinsiyet için benzersiz oturma ve uyuma kareleri",()=>
        {
            var unique=new HashSet<string>();
            foreach(var race in RaceCatalog.All)
            foreach(var gender in Enum.GetValues<Gender>())
            foreach(string pose in new[]{"sit","sleep"})
            {
                string path=$"characters/camp-poses-v1/{race.Id}-{gender.ToString().ToLowerInvariant()}-{pose}.png";
                Assert(File.Exists(path) && PngSize(path)==(256,256),path);
                var bytes=File.ReadAllBytes(path);
                Assert(bytes[25]==6 && unique.Add(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))),"Saydamlık veya yinelenen poz: "+path);
            }
        });

        static Consumable Food(string name)=>name=="Yol Azığı"?(Consumable)ShopCatalog.Market.First(x=>x.Id=="ration").CreateItem():new(name,5,.3,4);
        static HexCoordinate Wild(GameSession s,Biome biome,bool danger=false)
        {
            var free=s.Map.Tiles.Values.Where(t=>t.Biome==biome && !t.IsForcedCombat && !t.IsPermanentObstacle && !t.HasQuest && t.Region==null && WorldLocationCatalog.FindAt(t)==null &&
                !FrontierRegion.IsOpenWater(t.Coordinate) && StoryDirector.EventOnSearch(s,t.Coordinate)==null).OrderBy(t=>t.Coordinate.Q).ThenBy(t=>t.Coordinate.R).Select(t=>t.Coordinate).ToArray();
            var hex=free.Where(h=>RoadNetwork.World.Area(RoadNetwork.World.Resolve(null,h,s.Map),s.Map)==h).Append(free[0]).First();
            s.Map.Get(hex)!.IsDangerous=danger;
            return hex;
        }
        static GameSession Out(Biome biome=Biome.Forest,int hour=20,int hurt=8,params string[] food)
        {
            var s=PrologueDoneSession();
            s.Player.Gold=50;
            while(s.Hour!=hour)s.AdvanceHours(1);
            s.PlaceAt(Wild(s,biome));
            foreach(var x in s.Player.Inventory.Items.OfType<Consumable>().Where(x=>x.IsCookingIngredient).ToArray())s.Player.Inventory.Remove(x);
            foreach(string name in food)s.Player.Inventory.Add(Food(name));
            s.Player.ReceiveDamage(hurt);
            if(hurt>0)s.Player.TrySpendPowerPoint();
            return s;
        }
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static FixedDiceRoller Die(params int[] raw)=>new(raw);
        static string Snapshot(GameSession s)=>string.Join("\n",s.Flags.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+"="+x.Value))+"|"+s.Player.Gold+"|"+s.Player.Health+"|"+
            s.Player.PowerPoints+"|"+string.Join(",",s.Player.Inventory.Items.Select(x=>x.Name))+"|"+s.TotalHours;
        // Olasılıkları değiştirmeden, istenen olayı veren dünya tohumunu arar.
        static GameSession Night(string kind,Func<GameSession> make,string fire="big",string plan="sleep")
        {
            for(int seed=0;seed<900;seed++)
            {
                var s=make();
                s.Flags["social:seed"]=seed.ToString();
                // Haber varışları tohumdan hesaplanıp bellekte tutulur. Yeni tohum ancak yüklemeyle bütün oyuna işler.
                s=Reload(s);
                if(fire!="")s.Camp.Fire(fire,Die(20));
                s.Camp.Sleep(plan);
                if((s.Camp.Night?.Event ?? "")==kind && (kind!="" || s.Camp.Night?.Stage!=CampStage.Event))return s;
            }
            throw new InvalidOperationException("Olay çıkmadı: "+kind);
        }

        Run("Kamp · içerik on biyomu, 48 geçmişi ve gerçek düşmanları kapsar, gizli hikâyeyi açmaz",()=>
        {
            string root=AppContext.BaseDirectory;
            while(!File.Exists(Path.Combine(root,"RetroRpg.sln")))root=Path.GetDirectoryName(root)!;
            var enemies=EnemyCatalog.Load(Path.Combine(root,"Content","definitions","enemies-v1.json"));
            foreach(var (biome,place) in CampData.Current.Places)
            {
                foreach(string id in place.Beasts.Append(place.Outlaw).Where(x=>x!=""))
                    Assert(enemies.Enemies.Any(e=>e.Id==id && e.Biome==biome && e.Tier is "common" or "uncommon"),biome+" düşmanı "+id);
                Assert(place.Beasts.Length==2 && place.Quiet.Length==2 && place.Gift is "honey" or "herb",biome+" kaydı");
                foreach(var slot in place.Recipe.Slots)
                    Assert(slot.Length>0 && slot.All(x=>new Consumable(x,1,1,1).IsCookingIngredient),biome+" malzemesi mevcut işarete uymuyor");
                Assert(!new Consumable(place.Recipe.Name,1,1,1).IsCookingIngredient && Camp.EffectText(place.Recipe.Effect)!="",biome+" tarifi");
            }
            Assert(CampData.Current.Places.Values.Select(x=>x.Recipe.Name).Distinct().Count()==10 && CampData.Current.Places.Values.Select(x=>x.Lit).Distinct().Count()==10,"Kopya yer");
            var past=BackgroundCatalog.Stages.SelectMany(BackgroundCatalog.OptionsFor).Select(x=>x.Id).Concat(BackgroundCatalog.All.Select(x=>x.Id)).ToArray();
            Assert(past.Length==48 && past.All(CampData.Current.Memories.ContainsKey),"Eksik anı");
            Assert(BackgroundCatalog.OptionsFor(BackgroundStage.TurningPoint).All(x=>CampData.Current.Nightmares.ContainsKey(x.Id)),"Eksik kâbus");
            string all=File.ReadAllText(Path.Combine(root,"Content","Camp","camp.json"));
            foreach(string secret in new[]{"Vaelor","Enver","Elenor","Gorak","Gözcü","Mercek","Aharon","Kaderbozan","Süvari"})
                Assert(!all.Contains(secret,StringComparison.OrdinalIgnoreCase),"Kamp metni gizli adı söylüyor: "+secret);
        });

        Run("Kamp · bakmak durumu değiştirmez, eski kayıt temiz açılır",()=>
        {
            var s=Out(Biome.Snow,food:["Yol Azığı"]);
            string before=Snapshot(s);
            for(int i=0;i<3;i++)
            {
                s.Camp.FireActs(); s.Camp.PackActs(); s.Camp.SitActs(); _=s.Camp.Memory; _=s.Camp.PlaceName; _=s.Camp.LocalNote; s.Camp.EventActs();
                foreach(var r in s.Camp.Recipes) { s.Camp.RecipeBlock(r); s.Camp.Options(r,[]); }
                foreach(var p in Camp.Plans) { s.Camp.Odds(p.Id); s.Camp.OddsText(p.Id); s.Camp.RestText(p.Id); }
                s.Camp.Settle();
            }
            Assert(Snapshot(s)==before && s.Camp.Night==null && Reload(s).Camp.Night==null,"Bakmak kaydı değiştirdi");
        });

        Run("Kamp · sakin uyku eski sekiz saatlik dinlenmeyle aynıdır: çan, haber, saat ve gün",()=>
        {
            // İki akış aynı kayıttan başlar. Haber tohumu oyunda rastgele kurulduğu için iki ayrı oyun kıyaslanamaz.
            var shared=First();
            GameSession Make()=>Reload(shared);
            static GameSession First()
            {
                var s=Out(hour:22);
                s.Story.Quest(BellQuest.Key).Start();
                s.Story.Quest(BellQuest.Key).Complete("Bitti");
                // Yolda bekleyen haberler aynı saatte varsın.
                s.Living.RecordPeace("kamp-deneme","greenford","Deneme",20,"tuccar");
                return s;
            }
            static void OldRest(GameSession s)
            {
                s.Player.Heal(s.Player.MaxHealth);
                s.Player.RestorePowerPoints();
                s.AdvanceHours(8);
                BellQuest.Rest(s);
            }
            // Bitmiş çan görevi kampta bir düş getirebilir. Düş kampın kendi kaydıdır, dünyaya dokunmaz.
            static string World(GameSession s)=>string.Join("\n",s.Flags.Where(x=>!x.Key.StartsWith("camp:") && !x.Key.StartsWith("faith:dream")).OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+"="+x.Value))+
                string.Join(",",s.Story.Flags.OrderBy(x=>x.Key,StringComparer.Ordinal))+s.TotalHours+"/"+s.Player.Health+"/"+s.Player.PowerPoints+"/"+s.Living.TownStanding("greenford");
            var old=Make();
            OldRest(old);
            Assert(old.Day==2 && old.Hour==6 && old.Story.HasFlag("bell:night"),"Eski akış");
            var calm=Make();
            // Olay tohumdan gelir; sakin geceyi zorlamak için az önceki hareketli gece işaretlenir.
            calm.Flags["camp:last"]=calm.TotalHours.ToString();
            var r=calm.Camp.Sleep("sleep");
            Assert(r.Text.Contains("+8 CAN"),r.Text);
            Assert(World(calm)==World(old),"Sakin gece eski dinlenmeden ayrıldı: "+string.Join(" | ",World(calm).Split('\n').Except(World(old).Split('\n')).Take(3))+" <> "+string.Join(" | ",World(old).Split('\n').Except(World(calm).Split('\n')).Take(3)));
            OldRest(old);
            calm.Flags["camp:last"]=calm.TotalHours.ToString();
            calm.Camp.Sleep("sleep");
            Assert(old.Story.HasFlag("bell:two-nights") && World(calm)==World(old),"İkinci gece");
            // Kesilen gece aynı sekiz saatte biter ve çan gecesini bir kez sayar.
            var cut=Night("nightmare",Make);
            Assert(!cut.Story.HasFlag("bell:night"),"Yarım uyku gece sayıldı");
            int start=cut.TotalHours-4;
            cut=Reload(cut);
            cut.Camp.Act("breathe",Die(20));
            cut=Reload(cut);
            cut.Camp.Resume();
            cut.Camp.Resume();
            Assert(cut.TotalHours==start+8 && cut.Day==2 && cut.Hour==6 && cut.Story.HasFlag("bell:night") && !cut.Story.HasFlag("bell:two-nights"),"Kesilen gece");
            Assert(cut.Living.TownStanding("greenford")==Old().Living.TownStanding("greenford"),"Haber varışı");
            GameSession Old() { var x=Make(); OldRest(x); return x; }
        });

        Run("Kamp · tam canla, yaralı, nöbetli, malzemesiz ve soğukta uyku önizlemeyle aynıdır",()=>
        {
            var full=Out(hurt:0);
            full.Flags["camp:last"]=full.TotalHours.ToString();
            Assert(full.Camp.Sleep("sleep").Text.Contains("Zaten tamamen") && full.Hour==4,"Tam can");
            var poor=Out();
            poor.Player.Gold=0;
            foreach(var x in poor.Player.Inventory.Items.ToArray())poor.Player.Inventory.Remove(x);
            poor.Flags["camp:last"]=poor.TotalHours.ToString();
            Assert(poor.Camp.Recipes.All(r=>poor.Camp.RecipeBlock(r)!="") && poor.Camp.Fire("small",Die()).Text.Contains("Ateş yandı"),"Parasız ateş");
            Assert(poor.Camp.RecipeBlock(Camp.Basic).Contains("eksik"),"Malzemesiz yemek");
            poor.Camp.Sleep("watch");
            Assert(poor.Hour==6 && poor.Day==2 && poor.Player.Health==poor.Player.MaxHealth && poor.Player.PowerPoints==poor.Player.MaxPowerPoints,"Nöbetli uyku");
            poor.Camp.Pack("go");
            Assert(poor.Camp.Night==null && !poor.Camp.Settle(),"Haritaya dönüş");
            foreach(var biome in new[]{Biome.Snow,Biome.Mountain})
            {
                var cold=Out(biome);
                cold.Flags["camp:last"]=cold.TotalHours.ToString();
                int missing=cold.Player.MaxHealth-cold.Player.Health;
                Assert(cold.Camp.Freezing && cold.Camp.RestText("sleep").Contains("yarısı"),"Soğuk uyarısı");
                cold.Camp.Sleep("sleep");
                Assert(cold.Player.MaxHealth-cold.Player.Health==missing-(missing+1)/2,"Soğukta iyileşme");
                var warm=Out(biome);
                warm.Flags["camp:last"]=(warm.TotalHours+1).ToString();
                warm.Camp.Fire("small",Die(1));
                Assert(!warm.Camp.Freezing && warm.Hour==21,"Tutmayan kıvılcım bir saat alır ama ateş yanar");
                warm.Camp.Sleep("sleep");
                Assert(warm.Player.Health==warm.Player.MaxHealth,"Ateşle tam uyku");
            }
        });

        Run("Ateş · zar önizlemeyle aynı, bir kez atılır, boyu bedelsiz değişir",()=>
        {
            for(int raw=1;raw<=20;raw++)
            {
                var s=Out(Biome.Snow);
                var check=s.Camp.FireCheck!;
                var r=s.Camp.Fire("small",Die(raw));
                Assert(r.Roll!.Passed==(raw>=check.Minimum) && s.Camp.Lit && s.Hour==(raw>=check.Minimum?20:21),"Kıvılcım "+raw);
                Assert(s.Camp.FireCheck==null && s.Camp.Fire("big",Die()).Roll==null && s.Camp.Fire("out",Die()).Roll==null && !s.Camp.Lit,"İkinci zar");
                Assert(s.Camp.Fire("small",Die()).Roll==null && s.Camp.Fire("small",Die()).Text.Contains("Şimdi böyle"),"Köz");
            }
            var torch=Out(Biome.Corrupted);
            int before=torch.Camp.FireCheck!.Minimum;
            torch.Player.Inventory.Add(ShopCatalog.Market.First(x=>x.Id=="torch").CreateItem());
            Assert(torch.Camp.FireCheck!.Minimum==before-3 && Out(Biome.Forest).Camp.FireCheck==null,"Meşale");
            var kept=Out(Biome.Snow);
            kept.Camp.Fire("big",Die(1));
            kept=Reload(kept);
            Assert(kept.Camp.Lit && kept.Hour==21 && kept.Camp.Settle(),"Yanan ateş kayıttan açılmadı");
            kept.AdvanceHours(1);
            Assert(kept.Camp.Night==null,"Başka yolla geçen saatte eski kamp sürdü");
            var moved=Out(Biome.Plains);
            moved.Camp.Fire("big",Die());
            moved.PlaceAt(StoryCatalog.Redburg);
            Assert(moved.Camp.Night==null,"Kamp oyuncuyla taşındı");
        });

        Run("Yemek · seçilen malzeme bir kez harcanır, vazgeçme, eksik ve tekrar tıklama bedelsizdir",()=>
        {
            var s=Out(Biome.Plains,food:["Yol Azığı","Yol Azığı","Yabani Bal","Şifalı Ot"]);
            var local=s.Camp.Place.Recipe;
            string cold=Snapshot(s);
            var ration=s.Player.Inventory.Items.OfType<Consumable>().First(x=>x.Name=="Yol Azığı");
            Assert(s.Camp.Cook(Camp.Basic,[ration]).Text.Contains("Önce ateş") && Snapshot(s)==cold,"Ateşsiz pişti");
            s.Camp.Fire("small",Die());
            string lit=Snapshot(s);
            var herb=s.Camp.Options(local,[ration]).Single(x=>x.Name=="Şifalı Ot");
            Assert(s.Camp.Options(local,[]).Length==1 && s.Camp.Options(local,[ration]).Length==2 && s.Camp.Count(ration,[])==2,"Seçenekler");
            Assert(s.Camp.Cook(local,[ration]).Text.Contains("harcanmadı") && s.Camp.Cook(local,[ration,ration]).Text.Contains("harcanmadı") &&
                s.Camp.Cook(local,[herb,ration]).Text.Contains("harcanmadı") && s.Camp.Cook(local,[ration,Food("Şifalı Ot")]).Text.Contains("harcanmadı") && Snapshot(s)==lit,"Yanlış malzeme harcandı");
            s.Camp.Cook(local,[ration,herb]);
            Assert(s.Hour==21 && s.Player.Inventory.Items.Count(x=>x.Name=="Yol Azığı")==1 && s.Player.Inventory.Items.All(x=>x.Name!="Şifalı Ot") &&
                s.Player.Inventory.Items.Count(x=>x.Name=="Yabani Bal")==1 && s.Player.Inventory.Items.OfType<Consumable>().Single(x=>x.Name==local.Name) is { Healing:9,CuresStatusId:"poison" },"Bölge yemeği");
            string cooked=Snapshot(s);
            Assert(s.Camp.Cook(local,[ration,herb]).Text.Contains("Bu gece pişirdin") && s.Camp.Cook(Camp.Basic,[ration]).Text.Contains("harcanmadı") && Snapshot(s)==cooked,"Tekrar tıklama");
            var honey=s.Player.Inventory.Items.OfType<Consumable>().Single(x=>x.Name=="Yabani Bal");
            s.Camp.Cook(Camp.Basic,[honey]);
            Assert(s.Hour==21 && s.Player.Inventory.Items.OfType<Consumable>().Single(x=>x.Name==Camp.MealName).Healing==5 && s.Player.Inventory.Items.Count(x=>x.Name=="Yol Azığı")==1,"Mevcut kamp yemeği");
            s=Reload(s);
            Assert(s.Camp.Night is { Meal.Length:>0,Effect:"share" } && s.Player.Inventory.Items.OfType<Consumable>().Any(x=>x.Name==local.Name && x.CuresStatusId=="poison"),"Yemek kaydı");
            foreach(var biome in Enum.GetValues<Biome>())
            {
                var x=Out(biome,food:["Yol Azığı","Yol Azığı","Yabani Bal","Şifalı Ot"]);
                x.Camp.Fire("small",Die(20));
                var r=x.Camp.Place.Recipe;
                List<Consumable> chosen=[];
                while(chosen.Count<r.Slots.Length)chosen.Add(x.Camp.Options(r,chosen).Last());
                Assert(x.Camp.RecipeBlock(r)=="" && x.Camp.Cook(r,chosen).Text.Contains("+"+r.Healing) && x.Player.Inventory.Items.OfType<Consumable>().Count(i=>i.IsCookingIngredient)==4-r.Slots.Length,biome+" tarifi pişmedi");
                // Pişirip satmak malzemeyi satmaktan kazançlı değildir.
                var shop=new ShopService();
                Assert(shop.SellPrice(x.Player.Inventory.Items.Single(i=>i.Name==r.Name))<=chosen.Sum(shop.SellPrice),biome+" tarifi para basıyor");
            }
        });

        Run("Gece · yüzdeler gerçeği anlatır, en az beşte biri sakindir, art arda baskın gelmez",()=>
        {
            foreach(var (fire,danger) in new[]{("",true),("small",false),("big",true)})
            {
                var probe=Out(Biome.Forest);
                probe.Map.Get(probe.CurrentHex)!.IsDangerous=danger;
                if(fire!="")probe.Camp.Fire(fire,Die());
                var odds=probe.Camp.Odds("sleep");
                Assert(odds.Total<=80,"Toplam "+odds.Total);
                Dictionary<string,int> seen=[];
                const int nights=3000;
                string saved=System.Text.Json.JsonSerializer.Serialize(probe.ToSaveData());
                // Aynı kayıttan yalnız tohumu değiştir. Zarı değil, geceyi dağıtan sayıyı ölçer.
                for(int i=0;i<nights;i++)
                {
                    probe.Flags["social:seed"]=i.ToString();
                    string kind=probe.Camp.PickForTest("sleep");
                    seen[kind]=seen.GetValueOrDefault(kind)+1;
                }
                void Near(string kind,int percent)=>Assert(Math.Abs(seen.GetValueOrDefault(kind)*100.0/nights-percent)<3.5,$"{fire}/{kind}: beklenen %{percent}, ölçülen %{seen.GetValueOrDefault(kind)*100.0/nights:0.0}");
                Near("beast",odds.Beast); Near("outlaw",odds.Outlaw); Near("visitor",odds.Visitor); Near("nightmare",odds.Nightmare); Near("",100-odds.Total);
                Assert(saved.Length>0,"");
            }
            var dark=Out(); var bright=Out();
            bright.Camp.Fire("big",Die());
            Assert(dark.Camp.Odds("sleep") is { Beast:16,Outlaw:0,Visitor:0 } && bright.Camp.Odds("sleep") is { Beast:0,Outlaw:11,Visitor:34 },$"Ateş kararı {dark.Camp.Odds("sleep")} {bright.Camp.Odds("sleep")}");
            Assert(Out(hour:8).Camp.Odds("sleep").Beast==0,"Gündüz hayvan baskını");
            // Otuz gece üst üste kamp.
            int raids=0,quiet=0,last=-100;
            var life=Out();
            life.Flags["social:seed"]="77";
            for(int night=0;night<30;night++)
            {
                while(life.Hour!=20)life.AdvanceHours(1);
                life.Player.Heal(99);
                life.Camp.Sleep("watch");
                if(life.Camp.Night is not { Stage:CampStage.Event } n) { quiet++; continue; }
                if(n.Event is "beast" or "outlaw") { Assert(life.TotalHours-last>=Camp.RaidGap-12,"Art arda baskın"); last=life.TotalHours; raids++; }
                life.Camp.Act(n.Event=="nightmare"?"rise":n.Event=="visitor"?"refuse":"leave",Die());
                if(life.Camp.Night?.Stage==CampStage.Resolved)life.Camp.Resume();
            }
            Assert(raids is >=1 and <=8 && quiet>=12,$"Otuz gecede {raids} baskın, {quiet} sakin");
        });

        Run("Gece · yerleşimde, kayıkta, ana görev beklerken ve finalden sonra baskın yok",()=>
        {
            var town=Out();
            town.PlaceAt(StoryCatalog.Greenford);
            Assert(town.Camp.Odds("sleep") is { Beast:0,Outlaw:0,Visitor:0,Law:0 } && town.Camp.PlaceName.Contains("Yeşilgeçit"),"Köy kenarı");
            // Mühür sonrası açılan erzak kayığı hattında, suyun ortasında.
            var burned=RootsReady(true,true,"",true);
            RootsEnd(burned,RootsQuest.Burn);
            var roads=RoadNetwork.World;
            int water=Enumerable.Range(0,100000).TakeWhile(roads.Has).First(i=>roads.OnWater(i) && burned.Living.TownAt(roads.Area(i,burned.Map))=="" && roads.Neighbors(i).All(roads.OnWater));
            var spot=roads.Area(water,burned.Map);
            var boat=GameSession.FromSaveData(JsonRoundTrip(burned.ToSaveData() with { CurrentQ=spot.Q,CurrentR=spot.R,RoadKey=roads.Key(water) }));
            Assert(boat.Camp.OnWater && boat.Camp.Fire("big",Die()).Text.Contains("Kayıkta") && !boat.Camp.Lit && boat.Camp.Odds("sleep") is { Beast:0,Outlaw:0,Visitor:0 } && boat.Camp.PlaceName=="Kayık üstü","Kayık");
            boat.Camp.Sleep("sleep");
            if(boat.Camp.Night!=null)boat.Camp.Act("leave",Die());
            Assert(!boat.Camp.Settle(),"Kayıktan haritaya dönüş");
            var story=Out();
            story.PlaceAt(StoryCatalog.Redburg);
            Assert(StoryDirector.EventOnSearch(story,story.CurrentHex)!=null && story.Camp.Odds("sleep").Total==story.Camp.Odds("sleep").Nightmare,"Ana görev");
            var done=Out();
            done.Story.ChosenEnding="ending-share-roads";
            Assert(done.Camp.Odds("sleep").Total==0,"Final sonrası");
            var feared=Out(Biome.Plains);
            feared.Map.Get(feared.CurrentHex)!.IsDangerous=true;
            feared.Camp.Fire("big",Die());
            Assert(feared.Camp.Odds("sleep").Outlaw>0,"Haydut yok");
            feared.PlaceAt(new(1,1));
            for(int i=0;i<5;i++)feared.Living.RecordPeace("ün-"+i,"greenford","Ün",10,"tuccar");
            feared.AdvanceHours(LivingWorld.LocalNewsHours);
            Assert(feared.Camp.Odds("sleep").Outlaw==0,"Ünü duyan haydut geldi");
            var ash=Out(Biome.Volcanic);
            ash.Story.SetFlag("ash:ending","spill");
            ash.PlaceAt(ash.Map.Tiles.Values.Single(t=>t.Region?.Id=="ash-highlands" && t.Region.Center==t.Coordinate).Coordinate);
            Assert(ash.Camp.LocalNote.Contains("boşaltıldı"),"Tahliye notu");
        });

        Run("Baskın · hazırlıksız, nöbetli ve tok uyku farkı; yarım uyku bir kez işler",()=>
        {
            GameSession Danger(string? food=null) { var s=Out(Biome.Forest,food:["Yol Azığı"]); s.Map.Get(s.CurrentHex)!.IsDangerous=true; return s; }
            var deep=Night("beast",()=>Danger(),"");
            int max=deep.Player.MaxHealth;
            Assert(deep.Camp.Night is { Surprised:true,Left:4,Healed:4 } && deep.Player.Health==max-8+4-3 && deep.Hour==0 && deep.Day==2,$"Derin uyku {deep.Player.Health}/{max} {deep.Hour}");
            var watch=Night("beast",()=>Danger(),"","watch");
            Assert(watch.Camp.Night is { Surprised:false,Left:5 } && watch.Player.Health==max-4 && watch.Hour==1,"Nöbet");
            int easy=watch.Camp.EventActs().Single(x=>x.Id=="hide").Check!.Minimum,hard=deep.Camp.EventActs().Single(x=>x.Id=="hide").Check!.Minimum;
            Assert(hard==easy+3,"Hazırlıksız zar");
            var fed=Night("beast",()=>{ var s=Out(Biome.Mountain,food:["Yol Azığı","Yol Azığı"]); s.Map.Get(s.CurrentHex)!.IsDangerous=true; s.Camp.Fire("small",Die(20));
                var r=s.Camp.Place.Recipe; var a=s.Player.Inventory.Items.OfType<Consumable>().Where(x=>x.Name=="Yol Azığı").Take(2).ToArray(); s.Camp.Cook(r,a); return s; },"");
            Assert(fed.Camp.Night is { Effect:"alert",Surprised:false },"Kor Ekmeği uyanık tutmadı");
            for(int raw=1;raw<=20;raw++)
            {
                var s=Reload(watch);
                var r=s.Camp.Act("hide",Die(raw));
                Assert(r.Roll!.Passed==(raw>=easy) && (s.Camp.Night!.Stage==CampStage.Resolved)==r.Roll.Passed,"Zar "+raw);
                Assert(r.Roll.Passed || s.Camp.Act("scare",Die(20)).Roll==null && s.Camp.EventActs().Count(x=>x.Block=="")==3,"İkinci deneme");
            }
            string before=Snapshot(deep);
            for(int i=0;i<3;i++) { deep=Reload(deep); Assert(deep.Camp.Settle() && deep.Camp.Sleep("sleep").Text.Contains("çoktan") && deep.Camp.Resume().Text.Contains("bitti") && deep.Camp.Pack("go").Text.Contains("Önce"),"Olay atlandı"); }
            Assert(Snapshot(deep)==before,"Yükleme yarım uykuyu yeniden işletti: "+string.Join(" | ",Snapshot(deep).Split('\n').Except(before.Split('\n')).Take(4))+" <> "+string.Join(" | ",before.Split('\n').Except(Snapshot(deep).Split('\n')).Take(4)));
            var feed=Reload(deep);
            feed.Camp.Act("food",Die());
            feed.Camp.Act("food",Die());
            Assert(feed.Player.Inventory.Items.All(x=>x.Name!="Yol Azığı") && feed.Camp.Night!.Stage==CampStage.Resolved,"Azık");
            feed.Camp.Resume();
            Assert(feed.Player.Health==max && feed.Hour==4 && feed.TotalHours==deep.TotalHours+4,"Kalan uyku");
            var leave=Reload(deep);
            Assert(leave.Camp.Act("leave",Die()).Text.Contains("+4 CAN") && leave.Camp.Night==null && leave.Player.Health==max-7 && leave.TotalHours==deep.TotalHours,"Kampı bırakma");
            Assert(leave.Camp.Odds("sleep") is { Beast:0,Outlaw:0,Nightmare:0 },"Aynı gece ikinci baskın");
            var frail=Night("beast",()=>{ var s=Danger(); s.Player.ReceiveDamage(s.Player.Health-1); return s; },"");
            Assert(frail.Player.IsAlive && frail.Player.Health>=1,"Uykuda ölüm");
        });

        Run("Baskın · savaş, yükleme ve kaçışta ödül, süre ve dövüş çoğalmaz",()=>
        {
            var raid=Night("outlaw",()=>{ var s=Out(Biome.Plains); s.Map.Get(s.CurrentHex)!.IsDangerous=true; return s; });
            int hour=raid.TotalHours;
            var reloaded=Reload(raid);
            var fight=reloaded.Camp.Battle()!;
            Assert(fight.Enemies.SequenceEqual(new[]{"highway-bandit"}) && fight.FleeAllowed && Reload(reloaded).Camp.Battle()!.QuestId==fight.QuestId,"Aynı savaş");
            fight.Resolve(true);
            fight.Resolve(true);
            Assert(reloaded.Camp.Night!.Stage==CampStage.Resolved && reloaded.Camp.Battle()==null && Reload(reloaded).Camp.Battle()==null && reloaded.TotalHours==hour,"Savaş geri geldi");
            Assert(reloaded.Living.BattleGold(fight.QuestId,60)==12 && reloaded.Living.BattleGold(fight.QuestId,8)==8,"Kamp ganimeti");
            reloaded.Player.ReceiveDamage(3);
            reloaded.Camp.Resume();
            Assert(reloaded.TotalHours==hour+4 && reloaded.Player.Health==reloaded.Player.MaxHealth,"Savaş sonrası uyku");
            var flee=Reload(raid);
            var lost=flee.Camp.Battle()!;
            lost.Resolve(false);
            lost.Resolve(true);
            Assert(flee.Camp.Night==null && flee.TotalHours==hour && !flee.Camp.Settle(),"Kaçış");
            // Geçersiz bir savaş nesnesi sonraki geceyi çözemez.
            var stale=Reload(raid);
            var old=stale.Camp.Battle()!;
            stale.Camp.Act("leave",Die());
            old.Resolve(true);
            Assert(stale.Camp.Night==null,"Eski savaş yeni geceyi açtı");
            var pay=Reload(raid);
            int gold=pay.Player.Gold;
            pay.Camp.Act("pay",Die());
            pay.Camp.Act("pay",Die());
            Assert(gold-pay.Player.Gold==4+2*pay.Player.Level,"Haraç iki kez alındı");
            var strong=Reload(raid);
            strong.Player.AddExperience(5000);
            Assert(strong.Camp.Battle()!.Enemies.Length==2,"Seviye");
        });

        Run("Ziyaretçi · azık karşılık bulur, saygı bir kez yazılır, haber yalnız bilen yerden gelir",()=>
        {
            var guest=Night("visitor",()=>{ var s=Out(Biome.Plains,food:["Yol Azığı"]); s.PlaceAt(new(1,1)); return s; });
            guest.Camp.Act("food",Die());
            guest.Camp.Act("food",Die());
            Assert(guest.Player.Inventory.Items.Count(x=>x.Name=="Yabani Bal")==1 && guest.Player.Inventory.Items.All(x=>x.Name!="Yol Azığı"),"Karşılık");
            guest.Camp.Resume();
            guest.AdvanceHours(24);
            Assert(guest.Living.TownStanding(guest.Living.NearestTown(guest.CurrentHex).Town).Respect==4 && guest.Flags.Keys.Count(k=>k.StartsWith("living:fr:deed:camp:"))==1,"Paylaşma saygısı");
            var empty=Night("visitor",()=>{ var s=Out(Biome.Forest); foreach(var x in s.Player.Inventory.Items.ToArray())s.Player.Inventory.Remove(x); return s; });
            Assert(empty.Camp.EventActs().Single(x=>x.Id=="food").Block!="" && empty.Camp.EventActs().Count(x=>x.Block=="")==3,"Yiyeceksiz ziyaret");
            // Yolcu en yakın yerden gelir. Aynı gece Kızılburç tarafında bu haber henüz bilinmez.
            GameSession Talked(bool stolen,string near="greenford")
            {
                var s=Night("visitor",()=>
                {
                    var x=Out(Biome.Plains,food:["Yol Azığı"]);
                    x.PlaceAt(StoryCatalog.Greenford);
                    foreach(var r in ResidentData.All)x.Story.SetFlag($"npc:{r.Person.NpcId}:seen");
                    while(x.Hour!=14)x.AdvanceHours(1);
                    if(stolen)x.Justice.Commit(x.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(o=>o.Id=="ration")),Die(3));
                    x.PlaceAt(x.Map.Tiles.Values.Where(t=>WorldLocationCatalog.FindAt(t)==null && !t.IsLocked && !t.IsForcedCombat && StoryDirector.EventOnSearch(x,t.Coordinate)==null &&
                        x.Living.NearestTown(t.Coordinate) is var close && close.Town==near && close.Distance is 1 or 2).OrderBy(t=>t.Coordinate.Q).ThenBy(t=>t.Coordinate.R).First().Coordinate);
                    x.AdvanceHours(8);
                    return x;
                });
                return s;
            }
            var news=Talked(true);
            Assert(news.Justice.Cases.Single() is { Stage:CrimeStage.Named,Told:CrimeStage.Hidden },"Oyuncu uzakta öğrendi");
            string told=news.Camp.Act("news",Die(20)).Text;
            Assert(told.Contains("Aranıyorsun") && news.Justice.Cases.Single().Told==CrimeStage.Named,"Yolcu haberi "+told);
            var far=Talked(true,"citadel");
            far.Camp.Act("news",Die(20));
            Assert(far.Justice.Cases.Single().Told==CrimeStage.Hidden,"Haber ulaşmayan yerden gelen yolcu bildi");
            var none=Talked(false);
            Assert(none.Camp.Act("news",Die(20)).Text==none.Camp.Place.Proverb,"Olmayan haber uyduruldu");
        });

        Run("Aranma · görünür ateş devriye çeker, gizli ateş ve karanlık azaltır, yüzleşme kampa bağlanır",()=>
        {
            GameSession Wanted()=>MakeWanted(Out(Biome.Plains));
            GameSession MakeWanted(GameSession s)
            {
                s.Player.Gold=200;
                s.PlaceAt(StoryCatalog.Greenford);
                foreach(var r in ResidentData.All)s.Story.SetFlag($"npc:{r.Person.NpcId}:seen");
                while(s.Hour!=14)s.AdvanceHours(1);
                s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,ShopCatalog.Market.First(o=>o.Id=="greater-healing")),Die(3));
                s.AdvanceHours(6);
                return s;
            }
            var tracked=Wanted();
            tracked.AdvanceHours(48);
            tracked.PlaceAt(Wild(tracked,Biome.Forest,true));
            tracked.Flags["camp:trace"]=$"{tracked.TotalHours},{tracked.CurrentHex.Q+1},{tracked.CurrentHex.R}";
            tracked.Camp.Fire("big",Die());
            var risk=tracked.Camp.Odds("sleep");
            Assert(risk.Law==50 && risk.Total<=80,$"İzli gecede sakin kalma olasılığı: {risk}");
            var roads=RoadNetwork.World;
            int water=Enumerable.Range(0,100000).TakeWhile(roads.Has).First(i=>roads.OnWater(i) && roads.Neighbors(i).All(roads.OnWater));
            var spot=roads.Area(water,tracked.Map);
            var burned=RootsReady(true,true,"",true);
            RootsEnd(burned,RootsQuest.Burn);
            var fugitive=MakeWanted(burned);
            fugitive.AdvanceHours(48);
            var afloat=GameSession.FromSaveData(JsonRoundTrip(fugitive.ToSaveData() with { CurrentQ=spot.Q,CurrentR=spot.R,RoadKey=roads.Key(water) }));
            Assert(afloat.Camp.OnWater && afloat.Justice.HunterDue && afloat.Camp.Odds("watch").Law==0,$"Kayık {afloat.Camp.OnWater}, avcı {afloat.Justice.HunterDue}, risk {afloat.Camp.Odds("watch").Law}");
            var odds=Wanted();
            int dark=odds.Camp.Odds("sleep").Law;
            odds.Camp.Fire("small",Die());
            int small=odds.Camp.Odds("sleep").Law;
            odds.Camp.Fire("big",Die());
            Assert(dark==5 && small==20 && odds.Camp.Odds("sleep").Law==40 && odds.Camp.OddsText("sleep").Contains("devriye"),"Ateş ve devriye");
            var law=Night("patrol",Wanted);
            Assert(law.Camp.EventText.Contains("40 altın") && law.Camp.Settle() && law.Camp.Night!.Stage==CampStage.Event,"Devriye");
            var hide=Reload(law);
            hide.Camp.Act("hide",Die(20));
            Assert(hide.Camp.Night!.Stage==CampStage.Resolved && hide.Justice.Wanted("greenford").Length==1,"Saklanmak hesabı sildi");
            var pay=Reload(law);
            pay.Justice.ActLaw("greenford","pay",true,Die(1));
            Assert(pay.Camp.Settle() && pay.Camp.Night!.Stage==CampStage.Resolved,"Ödeyen uyuyamadı");
            var run=Reload(law);
            run.Justice.ActLaw("greenford","escape",true,Die(20));
            Assert(!run.Camp.Settle() && run.Camp.Night==null,"Kaçan aynı kampta uyudu");
            var jail=Reload(law);
            jail.Justice.ActLaw("greenford","surrender",true,Die(1));
            jail.Justice.ActJail("break",Die(20));
            Assert(jail.Justice.Jail==null && jail.Camp.Night==null && !jail.Flags.ContainsKey("camp:night"),"Hücreden kampa dönüldü");
            // Ana görev beklerken devriye de gelmez.
            var story=Wanted();
            story.Story.ActiveNodeId="redburg-archive";
            Assert(story.Camp.Odds("sleep").Law==0,"Hikâye kesildi");
            var hunter=Night("hunter",()=>{ var s=Wanted(); s.AdvanceHours(48); s.PlaceAt(Wild(s,Biome.Forest)); return s; });
            int id=hunter.Justice.Hunter!.Value;
            Assert(hunter.Justice.Case(id).Hunted==1 && Reload(hunter).Justice.Case(id).Hunted==1,"Avcı sayısı");
            hunter.Justice.HunterBattle()!.Resolve(true);
            Assert(hunter.Camp.Settle() && hunter.Camp.Night!.Stage==CampStage.Resolved,"Avcı sonrası kamp");
        });

        Run("İz · hemen toplamak iz bırakır, silmek bir saat alır, uzakta ya da iki gün sonra etkisizdir",()=>
        {
            GameSession Camped() { var s=Out(Biome.Plains); s.PlaceAt(new(1,1)); s.Camp.Fire("small",Die()); return s; }
            var hot=Camped();
            Assert(hot.Camp.PackActs().Length==2,"Toplama seçenekleri");
            hot.Camp.Pack("go");
            Assert(!hot.Camp.Followed,"Aynı yerde kendi izi");
            hot.PlaceAt(new(3,1));
            Assert(hot.Camp.Followed && Reload(hot).Camp.Followed,"İz");
            hot.AdvanceHours(Camp.TraceHours);
            Assert(!hot.Camp.Followed,"İz soğumadı");
            var clean=Camped();
            int hour=clean.TotalHours;
            clean.Camp.Pack("clean");
            clean.PlaceAt(new(3,1));
            Assert(!clean.Camp.Followed && clean.TotalHours==hour+1,"Silinen iz");
            var none=Out(Biome.Plains);
            Assert(none.Camp.PackActs().Single().Id=="go" && none.Camp.Pack("go").Text!="" && !none.Flags.ContainsKey("camp:trace"),"Ateşsiz kamp iz bıraktı");
        });

        Run("Ateş başı · gecede bir anı, yedisi sırayla ve birer kez, sonra hatırlanan kişi",()=>
        {
            var s=Out(Biome.Forest);
            int past=s.Player.Background.Choices.Count>0?s.Player.Background.Choices.Count:1;
            HashSet<string> told=[];
            for(int night=0;night<past+(s.Story.Remembered!=null?1:0);night++)
            {
                s.Camp.Fire("small",Die());
                string memory=s.Camp.Memory;
                Assert(told.Add(memory),"Anı tekrarlandı: "+memory);
                bool speak=night%2==0;
                int hour=s.TotalHours;
                s.Camp.Sit(speak?"tell":"keep");
                Assert(s.TotalHours==hour+(speak?1:0) && s.Camp.SitActs().Length==0 && s.Camp.Night!.Calm==speak,"Ateş başı bedeli");
                Assert(!speak || s.Camp.Odds("sleep").Nightmare==0,"Anlatılan gece kâbus");
                string before=Snapshot(s);
                s.Camp.Sit("tell");
                Assert(Snapshot(s)==before,"İkinci anlatım");
                s=Reload(s);
                s.Camp.Pack("go");
                s.AdvanceHours(24);
            }
            s.Camp.Fire("small",Die());
            Assert(s.Camp.Memory.Contains("yeni bir şey gelmedi"),"Anılar bitmedi");
            Assert(s.Story.Remembered==null || told.Any(x=>x.Contains(s.Story.Remembered.Name)),"Hatırlanan kişi");
        });

        Run("Kâbus · uzayan uyku söylenir, her olaydan parasız ve aç çıkılır",()=>
        {
            var dream=Night("nightmare",()=>Out(Biome.Swamp),"small");
            int hour=dream.TotalHours;
            Assert(dream.Camp.Act("breathe",Die(2)).Text.Contains("2 saat") && dream.Camp.Night!.Left==6,"Uzama");
            dream=Reload(dream);
            dream.Camp.Resume();
            Assert(dream.TotalHours==hour+6 && dream.Player.Health==dream.Player.MaxHealth,"Uzayan uyku");
            GameSession Broke(Biome biome) { var s=Out(biome); s.Player.Gold=0; foreach(var x in s.Player.Inventory.Items.ToArray())s.Player.Inventory.Remove(x); s.Map.Get(s.CurrentHex)!.IsDangerous=true; return s; }
            foreach(string kind in new[]{"beast","outlaw","visitor","nightmare"})
            {
                var s=Night(kind,()=>Broke(Biome.Plains),kind=="beast"?"":"big");
                if(kind is "beast" or "outlaw")s.Camp.Act(kind=="beast"?"hide":"talk",Die(1));
                string exit=kind=="visitor"?"refuse":"leave";
                Assert(s.Camp.EventActs().Single(x=>x.Id==exit).Block=="",kind+" çıkışı kapalı");
                s.Camp.Act(exit,Die());
                if(s.Camp.Night!=null)s.Camp.Pack("go");
                Assert(s.Camp.Night==null && !s.Camp.Settle(),kind+" haritaya bırakmadı");
            }
        });
    }
}
