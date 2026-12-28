using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 05 · yara yalnız çözülmüş isabetten doğar, cezası her yerde aynı hesaptan okunur, tedavisi hep vardır.
internal static partial class Program
{
    static void InjuryTests()
    {
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static GameSession Fresh(int gold=100)
        {
            var s=PrologueDoneSession();
            s.Player.RestoreProgression(6,0,-1);
            s.Player.Heal(s.Player.MaxHealth);
            s.Player.Gold=gold;
            s.PlaceAt(StoryCatalog.Greenford);
            return s;
        }
        static Weapon Blade(string id)=>(Weapon)ShopCatalog.Blacksmith.First(x=>x.Id==id).CreateItem();
        static void Wear(PlayerCharacter p,string id) { var w=Blade(id); p.Inventory.Add(w); p.Equipment.Equip(w,w.Slot); }
        static Consumable Bandage()=>(Consumable)ShopCatalog.Market.First(x=>x.Id=="bandage").CreateItem();
        // Hasar zarı 20 yüzlüdür. 19 düz isabet, 20 kritik, 1 ıskadır.
        static AttackRoll Hit(PlayerCharacter p,int raw,int die=0)
        {
            var foe=new EnemyNpc("Kül Golemi","enemy.test",30,10,ClassCatalog.Find("fighter"),0) { Weapon=new Weapon("natural-attack","Pençe",0,0,20) };
            return new CombatService(raw==1?new FixedDiceRoller(raw):new FixedDiceRoller(raw,die)).Attack(foe,p);
        }
        // Verilen bölgeye düşen en küçük ağır hasar zarı.
        static int HeavyDie(PlayerCharacter p,BodyPart part,int raw=19) => Enumerable.Range(p.Injuries.HeavyHit,20).First(d=>(raw+d)%4==(int)part);
        static string State(PlayerCharacter p)=>string.Join("|",p.Injuries.All.Select(x=>x.ToString()))+$"#{p.AttackBonus}#{p.FleeBonus}#{WorldEncounter.CheckBonus(p,BackgroundStat.Constitution)}#{p.Health}#{p.Injuries.Scar}";
        static void Same(GameSession s,string step)=>Assert(State(s.Player)==State(Reload(s).Player),step+": kayıt yarayı değiştirdi");
        var parts=Enum.GetValues<BodyPart>();

        Run("Yara · ıska, sıradan isabet ve eşiğin altı yara açmaz",()=>
        {
            var p=Fresh().Player;
            Assert(Hit(p,1) is { IsHit:false,Injury:null } && p.Health==p.MaxHealth,"Iska iz bıraktı");
            int line=p.Injuries.HeavyHit;
            Assert(line==Math.Max(7,(int)Math.Ceiling(p.MaxHealth*.4)),"Eşik canın %40’ı değil");
            for(int die=1;die<line;die++) { p.Heal(99); Assert(Hit(p,19,die) is { IsHit:true,Injury:null } && !p.Injuries.Any,"Hafif isabet yaraladı: "+die); }
            p.Heal(99);
            Assert(Hit(p,19,line).Injury is { Open:false,Left:Injuries.LightHours,Source:"Kül Golemi" } && p.Injuries.All.Count==1,"Ağır darbe yaralamadı");
        });

        Run("Yara · kritik hafif, ağır kritik derin yara açar, dört bölge de çıkar",()=>
        {
            foreach(var part in parts)
            {
                var p=Fresh().Player;
                int light=Enumerable.Range(1,20).First(d=>(20+d)%4==(int)part && d*2<p.Injuries.HeavyHit);
                Assert(Hit(p,20,light).Injury is { Open:false } w && w.Part==part,"Kritik bölgesi "+part);
                p=Fresh().Player;
                int heavy=Enumerable.Range(1,20).First(d=>(20+d)%4==(int)part && d*2>=p.Injuries.HeavyHit);
                Assert(Hit(p,20,heavy).Injury is { Open:true,Left:Injuries.DeepHours } deep && deep.Part==part,"Derin yara "+part);
                p=Fresh().Player;
                Assert(Hit(p,19,HeavyDie(p,part)).Injury?.Part==part,"Ağır darbe bölgesi "+part);
            }
        });

        Run("Yara · savunma yarayı bir derece hafifletir",()=>
        {
            var p=Fresh().Player;
            p.DefenseBonus=2;
            Assert(Hit(p,19,HeavyDie(p,BodyPart.Arm)).Injury==null && !p.Injuries.Any,"Savunurken ağır darbe yaraladı");
            p.Heal(99);
            int deep=Enumerable.Range(1,20).First(d=>d*2>=p.Injuries.HeavyHit);
            Assert(Hit(p,20,deep).Injury is { Open:false },"Savunurken derin yara açıldı");
        });

        Run("Yara · aynı bölge derinleşir, sargı açılır, en çok iki bölge",()=>
        {
            var p=Fresh().Player;
            Hit(p,19,HeavyDie(p,BodyPart.Arm)); p.Heal(99);
            Assert(p.Injuries.At(BodyPart.Arm) is { Open:false },"İlk yara hafif değil");
            Assert(Hit(p,19,HeavyDie(p,BodyPart.Arm)).Injury is { Open:true },"İkinci darbe derinleştirmedi"); p.Heal(99);
            var open=p.Injuries.At(BodyPart.Arm);
            for(int i=0;i<4;i++) { Assert(Hit(p,19,HeavyDie(p,BodyPart.Arm)).Injury==null,"Açık yara yeniden bildirildi"); p.Heal(99); }
            Assert(p.Injuries.At(BodyPart.Arm)==open && p.Injuries.All.Count==1,"Ceza birikti");
            p.Injuries.Tend();
            Assert(Hit(p,19,HeavyDie(p,BodyPart.Arm)).Injury is { Open:true,Left:Injuries.DeepHours },"Sargı açılmadı"); p.Heal(99);
            Assert(Hit(p,19,HeavyDie(p,BodyPart.Leg)).Injury!=null,"İkinci bölge yok"); p.Heal(99);
            Assert(Hit(p,19,HeavyDie(p,BodyPart.Ribs)).Injury==null && Hit(p,1).Injury==null && p.Injuries.All.Count==2,"Üçüncü bölge yaralandı");
        });

        Run("Yara · ölüm, Kaderbozan, zehir ve kader darbesi yara bırakmaz, tek can yaralanabilir",()=>
        {
            var p=Fresh().Player;
            p.RestoreState(5,0);
            Assert(Hit(p,20,20).Injury==null && !p.IsAlive && !p.Injuries.Any,"Ölüm yarası");
            Assert(p.Injuries.Hurt(BodyPart.Leg,true,"x")==null,"Ölü yaralandı");
            p=Fresh().Player;
            var armor=new FatebreakerArmor();
            p.Equipment.Equip(armor,armor.Slot);
            Assert(Hit(p,20,20) is { Injury:null } && p.Health==1 && armor.LastStandCharges==0,"Kaderbozan darbeyi durdurdu ama yara kaldı");
            // Hak bitmişken 1 CAN bırakan gerçek darbe yaralar.
            p.Heal(99);
            var one=Fresh().Player;
            one.RestoreState(HeavyDie(one,BodyPart.Arm)+1,0);
            Assert(Hit(one,19,HeavyDie(one,BodyPart.Arm)).Injury!=null && one.Health==1,"Tek canda kalan yaralanmadı");
            one.StatusEffects.Add(new BleedingEffect());
            one.Heal(9);
            var before=State(one)[..State(one).IndexOf('#')];
            one.StatusEffects.AdvanceTurn(one);
            one.ReceiveDamage(3);
            Assert(State(one).StartsWith(before+"#"),"Kanama ya da kaçış yorgunluğu yara açtı");
            var fate=Fresh();
            fate.Player.FallToFate();
            Assert(!fate.Player.Injuries.Any,"Kaderin Hükmü yara bıraktı");
        });

        Run("Yara · ceza yalnız kendi işine değer ve toplanmaz",()=>
        {
            foreach(bool deep in new[]{false,true})
            {
                int cost=deep?4:2;
                foreach(string id in new[]{"dagger","mace","rapier","greatsword","warhammer","light-crossbow"})
                foreach(var part in parts)
                {
                    var p=Fresh().Player;
                    Wear(p,id);
                    int hit=p.AttackBonus,damage=p.DamageBonus,flee=p.FleeBonus,con=WorldEncounter.CheckBonus(p,BackgroundStat.Constitution),ac=p.ArmorClass;
                    p.Injuries.Hurt(part,deep,"x");
                    bool hinders=part==BodyPart.Arm && id is "greatsword" or "warhammer" && part==BodyPart.Arm || part==BodyPart.Eye && id=="light-crossbow";
                    Assert(p.AttackBonus==hit-(hinders?cost:0),$"{id}/{part}: isabet {hit}→{p.AttackBonus}");
                    Assert(p.DamageBonus==damage && p.ArmorClass==ac,"Hasar ya da AC değişti");
                    Assert(p.FleeBonus==flee-(part is BodyPart.Leg or BodyPart.Ribs?cost:0),"Kaçış "+part);
                    Assert(WorldEncounter.CheckBonus(p,BackgroundStat.Constitution)==con-(part==BodyPart.Ribs?cost:0),"Dayanıklılık "+part);
                    Assert(WorldEncounter.CheckBonus(p,"con")==WorldEncounter.CheckBonus(p,BackgroundStat.Constitution),"İki sohbet zarı ayrıldı");
                    // Ekranda yazan bonus saldırı zarına giren bonustur.
                    var roll=new CombatService(new FixedDiceRoller(2)).Attack(p,new EnemyNpc("Taş","enemy.test",30,40,ClassCatalog.Find("fighter"),0));
                    Assert(roll.Bonus==p.AttackBonus,"Önizleme ayrıldı");
                    Assert(p.Injuries.At(part)!.Effect.Contains("−"+cost),"Ceza yazısı yanlış");
                }
            }
            var both=Fresh().Player;
            int free=both.FleeBonus;
            both.Injuries.Hurt(BodyPart.Leg,true,"x"); both.Injuries.Hurt(BodyPart.Ribs,false,"x");
            Assert(both.FleeBonus==free-4,"Kaçış cezası toplandı");
        });

        Run("Yara · menzilli güç gözden, yakın güç silahtan etkilenir",()=>
        {
            foreach(var type in ClassCatalog.Subclasses)
                if(ClassPowerCatalog.For(type) is AttackClassPower power)
                    foreach(string id in new[]{"dagger","greatsword","light-crossbow"})
                    foreach(var part in new[]{BodyPart.Arm,BodyPart.Eye})
                    {
                        var p=Fresh().Player;
                        Wear(p,id);
                        int hit=p.AttackBonus+power.HitAdjustment(p);
                        p.Injuries.Hurt(part,true,"x");
                        bool hinders=power.IsRanged?part==BodyPart.Eye:part==BodyPart.Arm?id=="greatsword":id=="light-crossbow";
                        Assert(p.AttackBonus+power.HitAdjustment(p)==hit-(hinders?4:0),$"{power.Id}/{id}/{part}");
                    }
        });

        Run("Yara · zorlanan silah kilitlenmez, yedek önerilir, eşya kaybolmaz",()=>
        {
            var s=Fresh();
            var p=s.Player;
            foreach(var w in p.Inventory.Items.OfType<Weapon>().ToArray()) { p.Equipment.Unequip(w); p.Inventory.Remove(w); }
            Wear(p,"greatsword");
            int healthy=p.AttackBonus;
            Assert(p.SpareWeapon==null,"Yedek yokken önerildi");
            p.Injuries.Hurt(BodyPart.Arm,true,"x");
            Assert(p.SpareWeapon==null && p.EquippedWeapon!.AssetId=="greatsword" && p.AttackBonus==healthy-4,"Silah kilitlendi");
            var hammer=Blade("warhammer"); p.Inventory.Add(hammer);
            Assert(p.SpareWeapon==null,"Ağır yedek önerildi");
            var dagger=Blade("dagger"); p.Inventory.Add(dagger);
            var mace=Blade("mace"); p.Inventory.Add(mace);
            Assert(p.SpareWeapon==mace,"En iyi yedek seçilmedi");
            int shown=p.AttackWith(mace);
            p.Equipment.Equip(mace,mace.Slot);
            Assert(p.AttackBonus==shown && p.Inventory.Items.OfType<Weapon>().Count()==4,"Değişince değer ya da çanta kaydı");
            Same(s,"yedek");
            var sword=p.Inventory.Items.OfType<Weapon>().First(x=>x.AssetId=="greatsword");
            p.Equipment.Equip(sword,sword.Slot);
            Same(s,"yeniden ağır");
            p.Injuries.Clear();
            Assert(p.AttackBonus==healthy,"İyileşince asıl değer dönmedi");
        });

        Run("Yara · sargı bir kez harcanır, işe yaramayacaksa çantada kalır",()=>
        {
            var s=Fresh();
            var p=s.Player;
            var cloth=Bandage();
            Assert(!cloth.CanUse(p),"Sağlamken kullanıldı");
            p.Injuries.Hurt(BodyPart.Arm,false,"x");
            Assert(!cloth.CanUse(p),"Hafif yaraya harcanacaktı");
            p.Injuries.Hurt(BodyPart.Leg,true,"x");
            p.StatusEffects.Add(new BleedingEffect());
            int hp=p.Health;
            cloth.Use(p);
            Assert(p.Injuries.At(BodyPart.Leg) is { Tended:true,Penalty:2,Left:48 } && !p.StatusEffects.Has<BleedingEffect>() && p.Health==hp,"Sargı etkisi");
            Assert(!cloth.CanUse(p),"İkinci kez kullanılabiliyor");
            p.StatusEffects.Add(new BleedingEffect());
            Assert(cloth.CanUse(p),"Kanamada kullanılmıyor");
            // Derin yara kendi başına kanama başlatmaz.
            var q=Fresh().Player; q.Injuries.Hurt(BodyPart.Arm,true,"x");
            Assert(q.StatusEffects.Active.Count==0,"İki ayrı kanama");
            p.Inventory.Add(cloth);
            Assert(Reload(s).Player.Inventory.Items.OfType<Consumable>().Single(x=>x.IsBandage) is { Healing:0,Name:Consumable.BandageName },"Sargı kayıtta bozuldu");
        });

        Run("Yara · kamp bakımı üç yoldan, her biri bir kez öder",()=>
        {
            foreach(string kind in new[]{"bandage","herb","cloth"})
            foreach(bool fire in new[]{false,true})
            {
                var s=Fresh(0);
                var p=s.Player;
                foreach(var x in p.Inventory.Items.OfType<Consumable>().ToArray())p.Inventory.Remove(x);
                p.Injuries.Hurt(BodyPart.Ribs,true,"x");
                if(fire)s.Camp.Fire("small",new FixedDiceRoller(20,20,20));
                string id=kind+":Ribs";
                if(kind!="cloth")
                {
                    Assert(s.Camp.CareActs().Single(x=>x.Id==id).Block=="yok","Malzemesiz açık");
                    int at=s.TotalHours;
                    s.Camp.Care(id);
                    Assert(p.Injuries.Open!=null && s.TotalHours==at,"Malzemesiz işledi");
                    for(int i=0;i<2;i++)p.Inventory.Add(kind=="herb"?new Consumable("Şifalı Ot",6,.2,4):Bandage());
                }
                int hours=s.TotalHours,items=p.Inventory.Items.Count;
                string text=s.Camp.Care(id).Text;
                int spent=kind=="bandage"?0:kind=="herb"?1:fire?1:2;
                Assert(s.TotalHours-hours==spent && p.Inventory.Items.Count==items-(kind=="cloth"?0:1),$"{kind} bedeli: {text}");
                Assert(p.Injuries.At(BodyPart.Ribs) is { Tended:true } w && w.Left==(kind=="herb"?24:48) && text.Contains(w.Remedy),kind+" sonucu");
                Assert(s.Camp.Lit==fire,"Bakım ateşi söndürdü");
                Same(s,kind);
                s.Camp.Care(id);
                Assert(p.Inventory.Items.Count==items-(kind=="cloth"?0:1) && s.TotalHours-hours==spent,"İkinci basış yeniden ödedi");
            }
        });

        Run("Yara · uyku yazdığı kadar iyileştirir, soğuk yarı sayar",()=>
        {
            foreach(string plan in new[]{"sleep","watch"})
            foreach(bool snow in new[]{false,true})
            foreach(bool fire in new[]{false,true})
            foreach(string kind in new[]{"light","tended","open"})
            {
                var s=Fresh();
                if(snow)
                {
                    var hex=s.Map.Tiles.Values.First(t=>t.Biome==Biome.Snow && !t.IsLocked && !t.IsForcedCombat).Coordinate;
                    s.PlaceAt(hex);
                }
                s.Flags["camp:last"]=s.TotalHours.ToString(); // Bu gece olaysız.
                if(fire)s.Camp.Fire("small",new FixedDiceRoller(20,20,20));
                var p=s.Player;
                p.Injuries.Hurt(BodyPart.Arm,kind!="light","x");
                if(kind=="tended")p.Injuries.Tend();
                int left=p.Injuries.At(BodyPart.Arm)!.Left,slept=s.Camp.Length(plan)+(s.Camp.Freezing?8:16);
                string told=s.Camp.WoundText(plan);
                string text=s.Camp.Sleep(plan).Text;
                var after=p.Injuries.At(BodyPart.Arm);
                if(kind=="open")Assert(after is { Open:true,Left:48 } && told.Contains("sarılmadan"),"Açık yara uykuda kapandı");
                else if(slept>=left)Assert(after==null && told.Contains("bu gece kapanır") && text.Contains("kapandı"),"Yazılan gece kapanmadı: "+text);
                else Assert(after!.Left==left-slept && told.Contains($"{after.Left} saat kalır"),$"Önizleme {told} · kalan {after.Left}");
                Same(s,"sabah");
            }
        });

        Run("Yara · bölünen gece ve yarım uyku payı bir kez işler",()=>
        {
            int split=0;
            for(int seed=0;seed<60 && split<4;seed++)
            {
                var s=Fresh();
                s.Flags["social:seed"]="yara"+seed;
                s.PlaceAt(s.Map.Tiles.Values.First(t=>t.Biome==Biome.Corrupted && !t.IsLocked && !t.IsForcedCombat || t.Biome==Biome.Forest && t.IsDangerous && !t.IsLocked).Coordinate);
                s.Player.Injuries.Hurt(BodyPart.Leg,true,"x"); s.Player.Injuries.Tend();
                int start=s.TotalHours;
                s.Camp.Sleep("sleep");
                if(s.Camp.Night?.Stage!=CampStage.Event)continue;
                split++;
                Assert(s.Player.Injuries.At(BodyPart.Leg)!.Left==48-(s.TotalHours-start),"Yarıda uyku payı verildi");
                s=Reload(s);
                if(split%2==0)
                {
                    if(s.Camp.EventActs().Any(x=>x.Id=="leave"))s.Camp.Act("leave",new FixedDiceRoller(20)); else s.Camp.End();
                    Assert(s.Player.Injuries.At(BodyPart.Leg)!.Left==48-(s.TotalHours-start),"Bırakılan gece pay verdi");
                    continue;
                }
                var act=s.Camp.EventActs().First(x=>x.Block=="" && x.Id is not ("fight" or "face" or "leave" or "food" or "pay"));
                s.Camp.Act(act.Id,new FixedDiceRoller(20,20));
                if(s.Camp.Night?.Stage!=CampStage.Resolved)continue;
                s=Reload(s);
                s.Camp.Resume();
                int left=s.Player.Injuries.At(BodyPart.Leg)!.Left;
                Assert(left==48-(s.TotalHours-start)-16,"Bölünen gecenin payı "+left);
                s.Camp.Resume();
                Assert(s.Player.Injuries.At(BodyPart.Leg)!.Left==left,"Uyku payı iki kez işledi");
            }
            Assert(split>=2,"Bölünen gece bulunamadı");
        });

        Run("Yara · parasız ve eşyasız oyuncu her yerde bedava iyileşir",()=>
        {
            foreach(var biome in Enum.GetValues<Biome>())
            {
                if(s0().Map.Tiles.Values.FirstOrDefault(t=>t.Biome==biome && !t.IsLocked && !t.IsForcedCombat) is not { } tile)continue;
                var s=s0();
                s.PlaceAt(tile.Coordinate);
                foreach(var x in s.Player.Inventory.Items.ToArray())s.Player.Inventory.Remove(x);
                s.Player.RestoreState(1,0);
                s.Player.Injuries.Hurt(BodyPart.Leg,true,"x"); s.Player.Injuries.Hurt(BodyPart.Ribs,true,"x");
                int start=s.TotalHours;
                foreach(string part in new[]{"Leg","Ribs"})s.Camp.Care("cloth:"+part);
                for(int night=0;night<8 && s.Player.Injuries.Any;night++)
                {
                    s.Flags["camp:last"]=s.TotalHours.ToString();
                    s.Camp.Sleep("sleep");
                    s=Reload(s);
                }
                Assert(!s.Player.Injuries.Any && s.Player.IsAlive && s.TotalHours-start<=60,$"{biome}: {s.TotalHours-start} saatte iyileşmedi");
            }
            static GameSession s0()=>Fresh(0);
        });

        Run("Yara · yürürken de iyileşir, derin yara sarılmayı bekler",()=>
        {
            var s=Fresh();
            s.Player.Injuries.Hurt(BodyPart.Arm,false,"x"); s.Player.Injuries.Hurt(BodyPart.Eye,true,"Çöl Akrebi");
            s.AdvanceHours(23);
            Assert(s.Player.Injuries.At(BodyPart.Arm) is { Left:1 },"Saat sayılmadı");
            s=Reload(s);
            s.AdvanceHours(1);
            Assert(s.Player.Injuries.At(BodyPart.Arm)==null && s.Player.Injuries.At(BodyPart.Eye) is { Open:true,Left:48 },"Süre yanlış");
            s.Player.Injuries.Tend();
            s.AdvanceHours(48);
            Assert(!s.Player.Injuries.Any && s.Player.Injuries.Scar=="Çöl Akrebi" && Reload(s).Player.Injuries.Scar=="Çöl Akrebi","İz kalmadı");
            foreach(var x in s.Player.Background.Choices)s.Flags["camp:memory:"+x.Id]="keep";
            s.Flags["camp:memory:remembered"]="keep"; s.Flags["camp:memory:"+s.Player.Background.Id]="keep";
            Assert(s.Camp.Memory.Contains("kaşındaki ince ize") && s.Camp.Memory.Contains("Çöl Akrebi"),"İz konuşulmuyor");
            var light=Fresh(); light.Player.Injuries.Hurt(BodyPart.Eye,false,"x"); light.AdvanceHours(24);
            Assert(light.Player.Injuries.Scar==null,"Hafif yara iz bıraktı");
        });

        Run("Yara · iyileşen bacaktaki adımlar sonraki yaraya aktarılmaz",()=>
        {
            var s=Fresh();
            s.Player.Injuries.Hurt(BodyPart.Leg,true,"Ayı");
            var roads=RoadNetwork.World;
            var route=roads.FindPath(s.RoadNode,roads.Stop(s.Living.Home("salt")!.Value,s.Map),s.Map);
            foreach(int node in route.Skip(1))
            {
                Assert(s.StepOnRoad(node),"Yol kapalı");
                if(s.ToSaveData().Flags.GetValueOrDefault("injury:steps")=="2") break;
            }
            s=Reload(s);
            Assert(s.ToSaveData().Flags.GetValueOrDefault("injury:steps")=="2","Yükleme adımı sıfırladı");
            Assert(Healer.Treat(s,BodyPart.Leg,out _),"Tedavi başarısız");
            s.Player.Injuries.Hurt(BodyPart.Leg,true,"Kurt");
            Assert(!s.ToSaveData().Flags.ContainsKey("injury:steps"),"Yeni yaraya eski adımlar aktarıldı");
        });

        Run("Yara · bacak yarası yolu uzatır, önizleme yürüyüşle aynı, hiçbir yol kapanmaz",()=>
        {
            var roads=RoadNetwork.World;
            foreach(string kind in new[]{"yok","light","tended","open"})
            foreach(string town in new[]{"salt","windmill","port","citadel"})
            {
                var s=Fresh();
                if(kind!="yok") { s.Player.Injuries.Hurt(BodyPart.Leg,kind!="light","x"); if(kind=="tended")s.Player.Injuries.Tend(); }
                var route=roads.FindPath(s.RoadNode,roads.Stop(s.Living.Home(town)!.Value,s.Map),s.Map);
                Assert(route.Count>1,"Yol yok "+town);
                int plain=roads.Hours(route,s.Map),told=s.RouteHours(route),start=s.TotalHours;
                int back=s.RouteHours(route);
                Assert(told==back,"Önizleme sayaç harcadı");
                foreach(int node in route.Skip(1))
                {
                    Assert(s.StepOnRoad(node),"Yaralı yürüyemedi");
                    if(node%7==0)s=Reload(s);
                }
                Assert(s.TotalHours-start==told,$"{kind}/{town}: yazan {told}, geçen {s.TotalHours-start}");
                Assert(kind=="yok"?told==plain:told>=plain && told<=plain+(plain+2)/3,$"{kind}: {plain}→{told}");
                if(kind=="open")Assert(told>=plain+plain/3,"Derin yara yolu uzatmadı");
            }
        });

        Run("Yara · şifacı yazan bedeli bir kez alır, parasızı bilgilendirir",()=>
        {
            var s=Fresh(17);
            var p=s.Player;
            Assert(!Healer.Heal(s,out _) && !Healer.Treat(s,BodyPart.Arm,out _) && p.Gold==17,"Sağlam oyuncudan altın alındı");
            p.Injuries.Hurt(BodyPart.Arm,true,"x"); p.Injuries.Hurt(BodyPart.Leg,false,"x");
            Assert(Healer.Cost(p.Injuries.At(BodyPart.Arm)!)==12 && Healer.Cost(p.Injuries.At(BodyPart.Leg)!)==6,"Fiyat");
            Assert(Healer.Treat(s,BodyPart.Arm,out _) && p.Gold==5 && p.Injuries.At(BodyPart.Arm)==null,"Tedavi");
            Assert(!Healer.Treat(s,BodyPart.Arm,out _) && p.Gold==5,"İkinci basış altın aldı");
            Assert(!Healer.Treat(s,BodyPart.Leg,out string text) && p.Gold==5 && text.Contains("1 altın eksik") && text.Contains("bedava"),"Eksik altın: "+text);
            p.RestoreState(p.MaxHealth-3,5);
            Assert(Healer.Heal(s,out _) && p.Gold==1 && p.Health==p.MaxHealth && p.Injuries.At(BodyPart.Leg)!=null,"Can tedavisi yarayı da kapattı");
            Same(s,"şifacı");
            var inn=Fresh(50);
            inn.Player.Injuries.Hurt(BodyPart.Arm,false,"x"); inn.Player.Injuries.Hurt(BodyPart.Leg,true,"x");
            Assert(new Inn(inn,"greenford").Rest() && inn.Player.Injuries.All.Single() is { Part:BodyPart.Leg,Open:true },"Han gecesi");
        });

        Run("Yara · eski kayıt yarasız açılır, bozuk kayıt sınırlanır",()=>
        {
            var s=Fresh();
            s.Player.Injuries.Hurt(BodyPart.Arm,true,"Kül Golemi"); s.Player.Injuries.Hurt(BodyPart.Eye,false,"Şahin");
            Same(s,"iki yara");
            Assert(s.ToSaveData().Version==5,"Kayıt sürümü değişti");
            var data=s.ToSaveData();
            var old=GameSession.FromSaveData(data with { Character=data.Character with { Injuries=null,Scar=null } });
            Assert(!old.Player.Injuries.Any && old.Player.Health==s.Player.Health,"Eski kayıt nötr değil");
            // Bu aşamadan önce yazılmış dosyada alanların kendisi yoktur.
            var json=System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(data,Core.Assets.JsonOptions.Default))!;
            var hero=json["Character"]!.AsObject();
            Assert(hero.Remove("Injuries") && hero.Remove("Scar"),"Yara alanı kayda yazılmadı");
            var past=GameSession.FromSaveData(System.Text.Json.JsonSerializer.Deserialize<GameSaveData>(json.ToJsonString(),Core.Assets.JsonOptions.Default)!);
            Assert(!past.Player.Injuries.Any && past.Player.Gold==s.Player.Gold,"Eski dosya açılmadı");
            InjurySaveData[] broken=[null!,new("Arm, Leg",true,false,10,"x"),new("Kuyruk",true,false,9,"x"),new("Arm",true,false,9999,"x"),new("Arm",false,false,3,"x"),new("Leg",false,true,-5,null!),new("Ribs",true,true,10,"x")];
            var fixedUp=GameSession.FromSaveData(data with { Character=data.Character with { Injuries=broken } }).Player.Injuries;
            Assert(fixedUp.All.Count==2 && fixedUp.At(BodyPart.Arm) is { Left:48 } && fixedUp.At(BodyPart.Leg) is { Left:1,Tended:false,Source:"" },"Bozuk yara sınırlanmadı");
        });

        Run("Yara · hikâye darbesi, diriltme ve hikâye savaşı aynı kurala uyar",()=>
        {
            var s=Fresh();
            s.Player.Injuries.Hurt(BodyPart.Arm,true,"x");
            Assert(((ScriptedDefeatStoryEvent)StoryCatalog.Find("tower-fall")!).Strike(s)==FateStrikeResult.Fallen && s.Player.Health==0 && s.Player.Injuries.All.Count==1,"Kaderin Hükmü yaraya dokundu");
            CostConsequence.FullHeal().Apply(s);
            Assert(s.Player.Health==s.Player.MaxHealth && !s.Player.Injuries.Any,"Diriltme yarayı bıraktı");
            var fight=(CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!;
            var foe=fight.CreateEnemy(s);
            s.Story.SetFlag(StoryFlags.ScriptedDefeat);
            var turn=fight.EnemyTurn(s,foe,new CombatService(new FixedDiceRoller(20,2)));
            Assert(turn.Roll is { IsCritical:true,Injury:not null } && s.Player.Injuries.All.Count==1,"Son savaş yara kuralının dışında");
            new CostConsequence(health:-3).Apply(s);
            Assert(s.Player.Injuries.All.Count==1,"Hikâye bedeli yara açtı");
        });

        Run("Yara · düşme önizlemesi zırhı harcamaz, Kaderbozan yarayı önler",()=>
        {
            var s=Fresh();
            var p=s.Player;
            var armor=new FatebreakerArmor();
            p.Equipment.Equip(armor,armor.Slot);
            p.RestoreState(1,0);
            var fall=new EncounterOutcome("Düşüş",HealthDelta:-4,Injury:BodyPart.Leg);
            var preview=fall.Preview(p);
            Assert(preview.Contains("Kaderbozan") && armor.LastStandCharges==1,"Önizleme hakkı harcadı");
            Assert(fall.ApplyHealth(p,"Köprü")==preview && armor.LastStandCharges==0 && p.Health==1 && !p.Injuries.Any,"Ölümcül düşüş yara açtı");
            Assert(!Reload(s).Player.Injuries.Any,"Korunan yara kayda girdi");
            fall.ApplyHealth(p,"Köprü");
            Assert(!p.IsAlive && !p.Injuries.Any,"Ölüm yara açtı");
        });

        Run("Yara · düşme sonucu hafif, derin ve değişmeyen yarayı ayırır",()=>
        {
            var p=Fresh().Player;
            var fall=new EncounterOutcome("Düşüş",HealthDelta:-4,Injury:BodyPart.Ribs);
            foreach(string end in new[]{"kaburga yarası","derin kaburga yarası","-4 CAN"})
            {
                p.Heal(99);
                var preview=fall.Preview(p);
                Assert(preview.EndsWith(end) && fall.ApplyHealth(p,"Maden")==preview && p.Health==p.MaxHealth-4,"Önizleme yanlış: "+preview);
            }
            Assert(p.Injuries.Open is {Source:"Maden"},"Derin yara kaynağı");
            p.Injuries.Hurt(BodyPart.Arm,false,"x");
            var third=fall with { Injury=BodyPart.Leg };
            Assert(third.ApplyHealth(p,"Köprü").EndsWith("-4 CAN") && p.Injuries.At(BodyPart.Leg)==null,"Üçüncü yara gösterildi");
        });

        Run("Yara · iki düşme olayı bölgesini seçimden önce yazar",()=>
        {
            var falls=EncounterCatalog.All.SelectMany(e=>e.Choices).Where(c=>c.Failure.Injury!=null || c.Success.Injury!=null).ToArray();
            Assert(falls.Length==2 && falls.All(c=>c.Success.Injury==null),"Düşme olayları");
            Assert(falls.Single(x=>x.Id=="rope-bridge:bold").Failure.Summary.EndsWith("bacak yarası") && falls.Single(x=>x.Id=="mine-elevator:bold").Failure.Summary.EndsWith("kaburga yarası"),"Yazılmayan yara");
        });

        Run("Yara · sargı ekonomide ilaçtır, kâr ettirmez, çalınca Fener duyar",()=>
        {
            var offer=ShopCatalog.Market.First(x=>x.Id=="bandage");
            var shop=new ShopService();
            foreach(string town in new[]{"greenford","salt","port","citadel","windmill"})
            {
                var s=Fresh();
                s.Flags["discount:market"]="1";
                int price=s.Living.Price(town,LocationService.Market,offer);
                Assert(price>=shop.SellPrice(Bandage()) && price<=8,$"{town}: {price}");
            }
            Assert(offer.CreateItem() is Consumable { IsCookingIngredient:false },"Sargı pişiyor");
            var thief=Fresh();
            thief.Factions.StageForQa("thieves","idle1",1);
            for(int i=0;i<200 && !(thief.Hour==14 && thief.Justice.PlanTheft("greenford",LocationService.Market,offer).Block=="");i++)thief.AdvanceHours(1);
            int trust=thief.Factions.Standing("thieves");
            thief.Justice.Commit(thief.Justice.PlanTheft("greenford",LocationService.Market,offer),new FixedDiceRoller(3));
            thief.AdvanceHours(3);
            Assert(thief.Factions.Standing("thieves")==trust-10,"Fener çalınan sargıyı duymadı");
        });

        Run("Yara · sıklık ölçülü, kazanma oranı en çok üç puan oynar",()=>
        {
            foreach(string type in new[]{"champion","hunter","evocation"})
                foreach(var (level,tier) in new[]{(1,"common"),(5,"elite"),(8,"rare")})
                {
                    var r=InjuryReport.Measure(type,level,tier,1500);
                    Assert(r.Hurt is >1 and <28 && r.Deep<8 && r.Two<4 && r.WinsWithout-r.Wins<3,r.ToString());
                }
        });
    }
}
