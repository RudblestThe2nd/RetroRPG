using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// Aşama 06 · ustalık gerçek isabetten doğar, teknikler tek kuraldan açılır, önizleme atılan zarla aynı hesaptır.
internal static partial class Program
{
    static void MasteryTests()
    {
        static GameSession Reload(GameSession s)=>GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static GameSession Fresh()
        {
            var s=PrologueDoneSession();
            s.Player.RestoreProgression(6,0,-1);
            s.Player.Heal(s.Player.MaxHealth);
            return s;
        }
        static Weapon Blade(string id)=>(Weapon)ShopCatalog.Blacksmith.First(x=>x.Id==id).CreateItem();
        static void Wear(PlayerCharacter p,string id)
        {
            if(p.EquippedWeapon is { } old)p.Equipment.Unequip(old);
            if(id=="unarmed")return;
            var w=Blade(id); p.Inventory.Add(w); p.Equipment.Equip(w,w.Slot);
        }
        // Eli verilen aileyle dolu, o ailede verilen seviyede oyuncu.
        static PlayerCharacter Expert(WeaponFamily family,MasteryRank rank)
        {
            var p=Fresh().Player;
            Wear(p,family.Id);
            p.Mastery.Add(family,WeaponMastery.Thresholds[(int)rank]);
            return p;
        }
        static EnemyNpc Foe(EnemyTraits traits=EnemyTraits.None,int hp=30,int ac=12,string visual="enemy.test")=>
            new("Nöbetçi",visual,hp,ac,ClassCatalog.Find("fighter"),0) { Traits=traits,Weapon=new Weapon("natural-attack","Doğal Saldırı",0,0,8) };
        static BattleArts Arts(PlayerCharacter p,params int[] rolls)=>new(p,new CombatService(new FixedDiceRoller(rolls)));
        static ActiveTechnique Technique(string id)=>WeaponFamilyCatalog.All.SelectMany(f=>ActiveTechniqueCatalog.For(f,MasteryRank.Novice)).Single(x=>x.Id==id);
        // Tekniğin kabul ettiği bir hedef.
        static EnemyNpc Suits(ActiveTechnique t)
        {
            var foe=Foe(t.Id switch { "armor-crush"=>EnemyTraits.Armored,"shield-break"=>EnemyTraits.Shield,"rapier-disarm" or "grapple-disarm"=>EnemyTraits.Armed,_=>EnemyTraits.None });
            if(t.Id=="find-opening")foe.StatusEffects.Add(new ExposedEffect());
            return foe;
        }
        static string[] Effects(EnemyNpc foe)=>foe.StatusEffects.Active.Select(x=>x.Id).Order().ToArray();
        var spot=new BattleSpot();
        var pair=new BattleSpot(Standing:2) { Reachable=2 };
        var ranks=Enum.GetValues<MasteryRank>();
        var techniques=WeaponFamilyCatalog.All.SelectMany(f=>ActiveTechniqueCatalog.For(f,MasteryRank.Novice)).ToArray();

        Run("Ustalık · yeni karakter Acemi başlar, önceki karakterden bir şey taşımaz",()=>
        {
            var first=Fresh().Player;
            first.Mastery.Add(WeaponFamilyCatalog.Dagger,99);
            var next=Fresh().Player;
            foreach(var family in WeaponFamilyCatalog.All)
            {
                Assert(next.Mastery.Points(family)==0 && next.Mastery.Rank(family)==MasteryRank.Novice,"Taşınan ustalık "+family.Id);
                Wear(next,family.Id);
                var arts=Arts(next);
                Assert(arts.Family==family && arts.Techniques.Count==2 && arts.Techniques.All(t=>arts.Block(t,Suits(t),pair)!=null),"Acemi teknik kullanıyor "+family.Id);
            }
            Assert(techniques.Length==14 && techniques.Select(x=>x.Id).Distinct().Count()==14 && techniques.All(x=>x.Name!="" && x.Description!="" && x.Turns>=1),"Teknik tanımları");
        });

        Run("Ustalık · aile silah kimliğinden gelir, kalite ve ad aileyi değiştirmez",()=>
        {
            foreach(var w in ItemCatalog.StartingWeapons.Concat(ShopCatalog.Blacksmith.Select(x=>x.CreateItem()).OfType<Weapon>()))
                Assert(WeaponFamilyCatalog.Of(w)?.Id==w.AssetId,w.Name);
            foreach(var rarity in Enum.GetValues<ItemRarity>())
                for(int seed=0;seed<60;seed++)
                    if(LootGenerator.Create(rarity,seed) is Weapon loot)Assert(WeaponFamilyCatalog.Of(loot)?.Id==loot.AssetId,loot.Name);
            var named=new Weapon("warhammer","Yankıçekici",48,5,12,rarity:ItemRarity.Epic,enhancementBonus:3);
            Assert(WeaponFamilyCatalog.Of(named)==WeaponFamilyCatalog.Warhammer && WeaponFamilyCatalog.Of(null)==WeaponFamilyCatalog.Unarmed,"Özel çekiç ya da boş el");
            // Katalogda olmayan silah, adı tanıdık olsa da ustalık vermez ve teknik göstermez.
            var p=Fresh().Player;
            foreach(string id in new[]{"longbow","unarmed","Hançer",""})
            {
                var odd=new Weapon(id,"Hançer",5,1,8);
                Assert(WeaponFamilyCatalog.Of(odd)==null,"Bilinmeyen kimlik aileye girdi: "+id);
                p.Equipment.Equip(odd,odd.Slot);
                var arts=Arts(p,15,8);
                Assert(arts.Techniques.Count==0 && arts.Strike(arts.Basics[0],Foe(),spot)!.Roll.IsHit && arts.Practice.Finish(p,true).Count==0,"Bilinmeyen silah puan verdi");
            }
        });

        Run("Ustalık · ilerleme kişiye aittir, silah satılınca ve değişince kalır",()=>
        {
            var s=Fresh();
            var p=s.Player;
            Wear(p,"rapier");
            p.Mastery.Add(WeaponFamilyCatalog.Rapier,44);
            var fine=new Weapon("rapier","Efsunlu İnce Kılıç",60,2,8,rarity:ItemRarity.Epic,enhancementBonus:3);
            p.Inventory.Add(fine);
            p.Equipment.Equip(fine,fine.Slot);
            Assert(Arts(p).Rank==MasteryRank.Skilled,"Aynı aile paylaşılmıyor");
            foreach(var w in p.Inventory.Items.OfType<Weapon>().ToArray())Assert(new ShopService().TrySell(p,w,out _),"Satılamadı");
            Assert(p.EquippedWeapon==null && p.Mastery.Points(WeaponFamilyCatalog.Rapier)==44 && Reload(s).Player.Mastery.Points(WeaponFamilyCatalog.Rapier)==44,"Silahla birlikte ustalık gitti");
            for(int i=0;i<50;i++) { Wear(p,"mace"); Wear(p,"unarmed"); }
            Assert(p.Mastery.Points(WeaponFamilyCatalog.Mace)==0,"Kuşanıp çıkarmak puan verdi");
        });

        Run("Ustalık · yalnız can götüren isabet sayılır, ölü ve korunan hedefe zar atılmaz",()=>
        {
            var p=Expert(WeaponFamilyCatalog.Dagger,MasteryRank.Novice);
            var foe=Foe(hp:10);
            var arts=Arts(p,1,2,15,4);
            Assert(!arts.Strike(arts.Basics[0],foe,spot)!.Roll.IsHit && !arts.Strike(arts.Basics[0],foe,spot)!.Roll.IsHit,"Iska beklendi");
            Assert(arts.Strike(arts.Basics[0],foe,spot) is { Lost:>0 },"İsabet");
            // Zar kuyruğu boş: aşağıdakiler zar atsa hata verirdi.
            Assert(arts.Strike(arts.Basics[0],foe,new BattleSpot(Blocker:"Kurt"))==null,"Korunan hedefe vuruldu");
            foe.ReceiveDamage(99);
            Assert(arts.Strike(arts.Basics[0],foe,spot)==null,"Ölüye vuruldu");
            Assert(p.Mastery.Points(WeaponFamilyCatalog.Dagger)==0,"Savaş bitmeden puan yazıldı");
            var gain=arts.Practice.Finish(p,true).Single();
            Assert(gain is { Points:1+BattlePractice.VictoryPoints } && gain.Family==WeaponFamilyCatalog.Dagger,"Iska ya da geçersiz hedef sayıldı: "+gain.Points);
            Assert(arts.Practice.Finish(p,true).Count==0 && p.Mastery.Points(WeaponFamilyCatalog.Dagger)==3,"Aynı savaş iki kez öğretti");
            var idle=Arts(p,1);
            idle.Strike(idle.Basics[0],Foe(),spot);
            Assert(idle.Practice.Finish(p,true).Count==0,"Hiç isabet etmeyen savaş puan verdi");
        });

        Run("Ustalık · zayıf düşmanı oyalamak sınırı aşmaz",()=>
        {
            foreach(var (hp,limit) in new[]{(1,3),(10,3),(14,3),(20,4),(26,4),(44,6),(500,6)})
            {
                Assert(BattlePractice.Limit(Foe(hp:hp))==limit,$"{hp} can sınırı");
                var p=Expert(WeaponFamilyCatalog.Mace,MasteryRank.Novice);
                var foe=Foe(hp:hp);
                var practice=new BattlePractice();
                for(int i=0;i<200;i++)practice.Record(WeaponFamilyCatalog.Mace,foe,new AttackRoll(15,5,10),1,true);
                Assert(practice.Finish(p,true).Single().Points==limit+BattlePractice.VictoryPoints,"Oyalama puan verdi");
            }
        });

        Run("Ustalık · her silah kullanıldığı ölçüde öğrenir, son darbe hepsini almaz",()=>
        {
            var p=Fresh().Player;
            var foe=Foe(hp:44);
            var practice=new BattlePractice();
            void Hits(WeaponFamily family,int count) { for(int i=0;i<count;i++)practice.Record(family,foe,new AttackRoll(15,5,10),4,false); }
            Hits(WeaponFamilyCatalog.Greatsword,7);
            Hits(WeaponFamilyCatalog.Dagger,1);
            var gains=practice.Finish(p,true);
            int sword=p.Mastery.Points(WeaponFamilyCatalog.Greatsword),knife=p.Mastery.Points(WeaponFamilyCatalog.Dagger);
            Assert(sword==7 && knife==1 && gains.Sum(x=>x.Points)==BattlePractice.Limit(foe)+BattlePractice.VictoryPoints,$"Paylaşım {sword}/{knife}");
            // Gerçek akış: savaş ortasında silah değişir, her vuruş eldeki aileye yazılır.
            Wear(p,"greatsword");
            var arts=Arts(p,15,1,15,1,15,1);
            var target=Foe(hp:30);
            arts.Strike(arts.Basics[0],target,spot); arts.Strike(arts.Basics[0],target,spot);
            Wear(p,"dagger");
            arts.Strike(arts.Basics[0],target,spot);
            arts.Practice.Finish(p,true);
            Assert(p.Mastery.Points(WeaponFamilyCatalog.Greatsword)-sword==3 && p.Mastery.Points(WeaponFamilyCatalog.Dagger)-knife==2,"Silah değişince pay");
        });

        Run("Ustalık · eşiğin altı, tam eşik ve son seviye",()=>
        {
            Assert(WeaponMastery.Thresholds.Zip(WeaponMastery.Thresholds.Skip(1)).All(x=>x.First<x.Second),"Eşikler artmıyor");
            foreach(var family in WeaponFamilyCatalog.All)
            for(int i=1;i<WeaponMastery.Thresholds.Count;i++)
            {
                var m=new WeaponMastery();
                m.Add(family,WeaponMastery.Thresholds[i]-1);
                Assert(m.Rank(family)==(MasteryRank)(i-1) && m.Next(family)==WeaponMastery.Thresholds[i],"Eşiğin altı");
                var gain=m.Add(family,1);
                Assert(gain.RankUp && gain.After==(MasteryRank)i && m.Rank(family)==(MasteryRank)i,"Tam eşik");
                Assert(!m.Add(family,0).RankUp && !m.Add(family,-50).RankUp && m.Points(family)==WeaponMastery.Thresholds[i],"Seviye yeniden bildirildi");
            }
            var top=new WeaponMastery();
            top.Add(WeaponFamilyCatalog.Mace,int.MaxValue);
            Assert(top.Points(WeaponFamilyCatalog.Mace)==WeaponMastery.Highest && top.Next(WeaponFamilyCatalog.Mace)==null && top.Add(WeaponFamilyCatalog.Mace,9).Points==0,"Üst sınır");
        });

        Run("Ustalık · her teknik kendi seviyesinde açılır, kapalıyken hiçbir şey harcamaz",()=>
        {
            foreach(var t in techniques)
            foreach(var rank in ranks)
            {
                var p=Expert(t.Family,rank);
                var arts=Arts(p);
                var technique=arts.Techniques.Single(x=>x.Id==t.Id);
                var foe=Suits(t);
                int points=p.PowerPoints;
                string? block=arts.Block(technique,foe,pair);
                Assert((block==null)==(rank>=t.Needs),$"{t.Id}/{rank}: {block}");
                if(rank<t.Needs)
                {
                    Assert(block!.Contains(WeaponMastery.RankName(t.Needs)),"Kilit nedeni "+block);
                    Assert(!arts.Use(technique,foe,pair) && p.DefenseBonus==0 && !arts.CounterReady && !arts.Aimed(foe) && arts.WaitLeft(technique,1)==0,"Kapalı teknik bedel aldı");
                }
                else Assert(arts.Use(technique,foe,pair) && p.PowerPoints==points,"Açık teknik kullanılamadı ya da güç harcadı");
            }
        });

        Run("Ustalık · bekleme süresi yazdığı kadardır, savaşla biter",()=>
        {
            foreach(var t in techniques.Where(x=>x.Wait>0))
            foreach(var rank in new[]{MasteryRank.Skilled,MasteryRank.Expert})
            {
                var p=Expert(t.Family,rank);
                var arts=Arts(p);
                var technique=arts.Techniques.Single(x=>x.Id==t.Id);
                BattleSpot At(int turn)=>pair with { Turn=turn };
                Assert(arts.Use(technique,Suits(t),At(3)),"İlk kullanım");
                for(int i=1;i<=technique.Wait;i++)
                    Assert(arts.Block(technique,Suits(t),At(3+i))==$"Tekrar kullanmak için {technique.Wait-i+1} tur bekle." && !arts.Use(technique,Suits(t),At(3+i)),$"{t.Id} bekleme {i}");
                Assert(arts.Block(technique,Suits(t),At(4+technique.Wait))==null,t.Id+" zamanında açılmadı");
                Assert(Arts(p).Block(technique,Suits(t),At(1))==null,"Bekleme sonraki savaşa taştı");
            }
            Assert(ActiveTechniqueCatalog.For(WeaponFamilyCatalog.Mace,MasteryRank.Expert)[1].Wait==3 && Technique("stunning-blow").Wait==4 &&
                ActiveTechniqueCatalog.For(WeaponFamilyCatalog.Warhammer,MasteryRank.Expert)[1].Wait==2 && Technique("crushing-blow").Wait==3,"Usta kısaltması");
        });

        Run("Ustalık · önizleme her zar yüzünde gerçek saldırıyla aynı, zar harcamaz",()=>
        {
            foreach(var family in WeaponFamilyCatalog.All)
            foreach(var rank in new[]{MasteryRank.Novice,MasteryRank.Skilled,MasteryRank.Grandmaster})
            foreach(var wound in new BodyPart?[]{null,BodyPart.Arm,BodyPart.Eye})
            foreach(var traits in new[]{EnemyTraits.None,EnemyTraits.Armed|EnemyTraits.Shield|EnemyTraits.Armored,EnemyTraits.Large})
            for(int kind=0;kind<6;kind++)
            {
                var p=Expert(family,rank);
                if(wound is { } part)p.Injuries.Hurt(part,true,"x");
                p.StatusEffects.Add(new BlessingEffect());
                var where=pair with { HitBonus=2,DamageBonus=1 };
                for(int raw=1;raw<=20;raw++)
                {
                    var foe=Foe(traits,hp:90);
                    if(raw%2==0)foe.DefenseBonus=2;
                    if(raw%3==0)foe.StatusEffects.Add(new ArmorBreakEffect());
                    var arts=Arts(p,raw,3);
                    var move=kind<4?arts.Basics[kind]:arts.MoveOf(arts.Techniques[kind-4]);
                    var before=Effects(foe);
                    int ac=foe.ArmorClass;
                    var shown=arts.Preview(move,foe,where);
                    Assert(shown==arts.Preview(move,foe,where) && Effects(foe).SequenceEqual(before) && foe.ArmorClass==ac && foe.Health==90,"Önizleme durumu değiştirdi");
                    var roll=arts.Strike(move,foe,where)!.Roll;
                    string at=$"{family.Id}/{rank}/{move.Name}/{raw}";
                    Assert(roll.RawValue==raw && roll.Bonus==shown.HitBonus && roll.TargetArmorClass==shown.ArmorClass,at+" isabet");
                    Assert(roll.IsHit==(raw!=1 && (raw==20 || raw>=shown.Needed)) && (roll.IsHit && roll.IsCritical)==(raw>=shown.CriticalFrom),at+" gereken zar");
                    Assert(roll.IsHit==(roll.Damage!=null),at+" hasar zarı");
                    if(roll.Damage is { } d)
                        Assert(d.Sides==shown.DamageDie && d.Bonus==shown.DamageBonus && d.Total>=(d.IsCritical?shown.CriticalLowest:shown.Lowest) && d.Total<=(d.IsCritical?shown.CriticalHighest:shown.Highest),at+" hasar");
                }
            }
            var calm=new AttackForecast(5,12,8,3,20,false);
            Assert(calm.Needed==7 && calm.HitChance==.7 && calm.Lowest==4 && calm.Highest==11 && calm.CriticalHighest==19,"Olasılık ve aralık");
            Assert(new AttackForecast(-9,30,8,0,19,false) is { Needed:20,CriticalFrom:20,HitChance:.05 } && new AttackForecast(50,5,8,0,20,false) is { Needed:2,HitChance:.95 },"Doğal 1 ve 20");
        });

        Run("Ustalık · doğal 1, doğal 20 ve hançerin 19 eşiği",()=>
        {
            foreach(var t in techniques.Where(x=>x.Kind is TechniqueKind.Strike or TechniqueKind.Aim or TechniqueKind.Sweep))
            {
                var p=Expert(t.Family,MasteryRank.Skilled);
                var miss=Arts(p,1);
                Assert(miss.Strike(miss.MoveOf(t),Suits(t),pair) is { Lost:0,Roll.IsHit:false,Effects.Count:0 },t.Id+" doğal 1");
                var hit=Arts(p,20,2);
                var foe=Foe(EnemyTraits.Armed|EnemyTraits.Armored|EnemyTraits.Shield,hp:90,ac:60);
                Assert(hit.Strike(hit.MoveOf(t),foe,pair)!.Roll is { IsHit:true,IsCritical:true,Damage.DieValue:2 },t.Id+" doğal 20");
            }
            foreach(var family in WeaponFamilyCatalog.All)
            {
                var p=Expert(family,MasteryRank.Grandmaster);
                var arts=Arts(p,19,2);
                bool critical=arts.Strike(arts.Basics[0],Foe(hp:90),spot)!.Roll.IsCritical;
                Assert(critical==(family==WeaponFamilyCatalog.Dagger),"Kritik eşiği iki kez düştü: "+family.Id);
            }
            // 19, zırha yetmiyorsa kritik değil ıskadır.
            var knife=Expert(WeaponFamilyCatalog.Dagger,MasteryRank.Skilled);
            var weak=Arts(knife,19);
            var plate=Foe(ac:40);
            Assert(weak.Preview(weak.Basics[0],plate,spot).CriticalFrom==20 && weak.Strike(weak.Basics[0],plate,spot) is { Roll.IsHit:false,Lost:0 },"19 ıskası kritik sayıldı");
        });

        Run("Ustalık · silahın kendi bonusu bir kez işler, kritik yalnız zarı katlar",()=>
        {
            foreach(string id in new[]{"greatsword","light-crossbow","dagger","rapier","mace","warhammer"})
            {
                var family=WeaponFamilyCatalog.Find(id)!;
                var p=Expert(family,MasteryRank.Novice);
                var w=p.EquippedWeapon!;
                var arts=Arts(p,20,3);
                var f=arts.Preview(arts.Basics[0],Foe(),spot);
                Assert(f.HitBonus==p.AttackBonus && f.DamageBonus==p.DamageBonus && f.DamageDie==w.DamageDie,id+" temel sayı");
                var d=arts.Strike(arts.Basics[0],Foe(hp:90),spot)!.Roll.Damage!;
                Assert(d.Total==6+p.DamageBonus,id+" kritik hesabı");
                p.Mastery.Add(family,999);
                int hit=p.AttackBonus-f.HitBonus,damage=p.DamageBonus-f.DamageBonus;
                Assert(hit==(id=="greatsword"?1:0) && damage==(id=="light-crossbow"?1:0),$"{id} Büyük Usta {hit}/{damage}");
            }
            Assert(Expert(WeaponFamilyCatalog.Unarmed,MasteryRank.Expert).DamageDie==4 && Expert(WeaponFamilyCatalog.Unarmed,MasteryRank.Grandmaster).DamageDie==6,"Yumruk zarı");
        });

        Run("Ustalık · aile avantajı yalnız kendi hedefinde, seviyesi gelince işler",()=>
        {
            (string Id,EnemyNpc Good,BattleSpot Where)[] cases=
            [
                ("dagger",Wounded(),spot),("rapier",Foe(EnemyTraits.Armed),spot),("mace",Foe(EnemyTraits.Armored),spot),("warhammer",Foe(EnemyTraits.Large),spot),
                ("greatsword",Foe(),pair),("light-crossbow",Foe(),spot with { Turn=4,Rear=true }),("unarmed",Shaken(),spot)
            ];
            static EnemyNpc Wounded() { var x=Foe(); x.ReceiveDamage(20); return x; }
            static EnemyNpc Shaken() { var x=Foe(); x.StatusEffects.Add(new OffBalanceEffect()); return x; }
            foreach(var (id,good,where) in cases)
            foreach(var rank in ranks)
            {
                var family=WeaponFamilyCatalog.Find(id)!;
                var p=Expert(family,rank);
                var arts=Arts(p);
                var plain=CombatService.Forecast(p,good,0,p.DamageDie,0,p.EquippedWeapon?.CriticalThreshold ?? 20);
                var with=arts.Preview(arts.Basics[0],good,where);
                Assert(with.HitBonus-plain.HitBonus==(rank>=MasteryRank.Apprentice?1:0) && with.DamageBonus-plain.DamageBonus==(rank>=MasteryRank.Skilled?family.EdgeDamage:0),$"{id}/{rank} avantaj");
                var other=Foe();
                var late=spot with { Turn=4 };
                Assert(!arts.HasEdge(other,late) && arts.Preview(arts.Basics[0],other,late)==CombatService.Forecast(p,other,0,p.DamageDie,0,p.EquippedWeapon?.CriticalThreshold ?? 20),id+" her hedefte avantajlı");
            }
        });

        Run("Ustalık · kanama ve zırh kırma birikmez",()=>
        {
            var p=Expert(WeaponFamilyCatalog.Rapier,MasteryRank.Grandmaster);
            var foe=Foe(EnemyTraits.Armed,hp:90);
            var arts=Arts(p,18,1,18,1,19,1);
            for(int i=0;i<3;i++)Assert(arts.Strike(i==1?arts.MoveOf(arts.Techniques[1]):arts.Basics[0],foe,spot)!.Effects.Count(x=>x is BleedingEffect)==1,"Kanama");
            Assert(foe.StatusEffects.Active.Count(x=>x is BleedingEffect)==1,"İki kanama");
            int hp=foe.Health;
            foe.StatusEffects.AdvanceTurn(foe);
            Assert(hp-foe.Health==1,"Kanama iki kez işledi");

            var q=Expert(WeaponFamilyCatalog.Mace,MasteryRank.Skilled);
            var shell=Foe(EnemyTraits.Armored,hp:90,ac:14);
            var crush=Arts(q,18,1,18,1,18,1,18,1);
            for(int i=0;i<4;i++)crush.Strike(i%2==0?crush.MoveOf(crush.Techniques[0]):crush.Basics[0],shell,spot);
            Assert(shell.StatusEffects.Active.Count==1 && shell.StatusEffects.ArmorModifier==-2 && crush.Preview(crush.Basics[0],shell,spot).ArmorClass==12,"Zırh kırma birikti");
            shell.StatusEffects.AdvanceTurn(shell); shell.StatusEffects.AdvanceTurn(shell);
            Assert(shell.StatusEffects.ArmorModifier==-2,"Zırh Kırma iki tur sürmeli");
            shell.StatusEffects.AdvanceTurn(shell);
            Assert(shell.StatusEffects.Active.Count==0,"Zırh kırma kalıcı oldu");
        });

        Run("Ustalık · silahsızlandırma yalnız gerçekten silahı olana, ikinci kez işlemez",()=>
        {
            var catalog=EnemyCatalog.Load(Path.Combine("Content","definitions","enemies-v1.json"));
            foreach(var (family,index) in new[]{(WeaponFamilyCatalog.Rapier,1),(WeaponFamilyCatalog.Unarmed,1)})
            {
                var p=Expert(family,MasteryRank.Skilled);
                foreach(var definition in catalog.Enemies)
                {
                    var foe=EnemyCatalog.Create(definition);
                    string? block=Arts(p).Block(Arts(p).Techniques[index],foe,spot);
                    if(!foe.Has(EnemyTraits.Armed))Assert(block=="Bu hedef silah taşımıyor.",foe.Name+": "+block);
                    else Assert((block==null)==(family==WeaponFamilyCatalog.Rapier || !foe.Has(EnemyTraits.Large)),foe.Name+": "+block);
                }
                var arts=Arts(p,15,1,15,1);
                var bandit=Foe(EnemyTraits.Armed);
                int die=bandit.DamageDie,attack=CombatService.Forecast(bandit,p,0,bandit.DamageDie).HitBonus;
                arts.Strike(arts.MoveOf(arts.Techniques[index]),bandit,spot);
                Assert(bandit.DamageDie==4 && die==8 && CombatService.Forecast(bandit,p,0,bandit.DamageDie).HitBonus==attack-2,"Silahsız düşman zayıflamadı");
                Assert(bandit.Weapon!=null && arts.Block(arts.Techniques[index],bandit,spot)!.Contains("zaten"),"Silah yok edildi ya da yeniden düşürüldü");
                int weak=0;
                while(EnemyTurns.Begin(bandit,new("SALDIRI")).Step==EnemyStep.Strikes && bandit.DamageDie==4)weak++;
                Assert(weak==2 && bandit.DamageDie==8,"Etki iki saldırı sürmeli: "+weak);
            }
            foreach(string id in new[]{"wolf","cave-bear","jungle-panther","stone-golem","giant-spider"})
                Assert(!catalog.Enemies.First(x=>x.Id==id).Traits.HasFlag(EnemyTraits.Armed),id+" silahlı sayıldı");
            foreach(string id in new[]{"corrupted-knight","highway-bandit","dust-skeleton","tundra-raider","storm-shaman"})
                Assert(catalog.Enemies.First(x=>x.Id==id).Traits.HasFlag(EnemyTraits.Armed),id+" silahsız sayıldı");
        });

        Run("Ustalık · düşman özellikleri yerel savaş, avcı ve hikâye düşmanlarına taşınır",()=>
        {
            var s=Fresh();
            var catalog=EnemyCatalog.Load(Path.Combine("Content","definitions","enemies-v1.json"));
            EnemyNpc Make(string quest,string id)=>s.Living.CreateEnemy(new LocalBattle(quest,[id],"",100,true,_=>{}),id,s.Living.ResolveEnemy(catalog,id)!);
            Assert(Make("camp:1","dust-skeleton").Traits==(EnemyTraits.Armed|EnemyTraits.Shield),"Kamp düşmanı");
            Assert(Make("rival:1","highway-bandit").Has(EnemyTraits.Armed) && Make("hunter:1","wolf").Traits==EnemyTraits.Armed,"Rakip ya da avcı");
            var khan=Make("q","living-enemy-halvard-grehn");
            Assert(khan.Has(EnemyTraits.Shield) && khan.Has(EnemyTraits.Large) && khan.IsBoss,"Kağan");
            Assert(Make("q","living-enemy-blood-orchid") is { Traits:EnemyTraits.Large,IsBoss:true },"Orkide");
            foreach(var (id,trait) in new[]{("sky-guardian-fight",EnemyTraits.Large),("eye-bishop-fight",EnemyTraits.Armed),("ash-titan",EnemyTraits.Large),("mine-fight",EnemyTraits.Armored)})
                Assert(((CombatStoryEvent)StoryCatalog.Find(id)!).CreateEnemy(s) is { IsBoss:true } boss && boss.Has(trait),id);
        });

        Run("Ustalık · iri ve bedensiz hedef sarsılmaz, baş düşman tur kaybetmez",()=>
        {
            var golem=Foe(EnemyTraits.Large|EnemyTraits.Armored);
            var ghost=Foe(EnemyTraits.Formless);
            string? Try(string id,EnemyNpc foe,MasteryRank rank=MasteryRank.Skilled)
            {
                var arts=Arts(Expert(Technique(id).Family,rank));
                return arts.Block(arts.Techniques.Single(x=>x.Id==id),foe,spot);
            }
            foreach(string id in new[]{"stunning-blow","off-balance","pinning-shot"})
                Assert(Try(id,golem)!=null && Try(id,ghost)!=null && Try(id,Foe())==null,id);
            Assert(Try("off-balance",golem,MasteryRank.Expert)==null && Try("off-balance",ghost,MasteryRank.Expert)!=null,"Usta iri hedefi sarsabilmeli, hayaleti sarsamamalı");

            var arts=Arts(Expert(WeaponFamilyCatalog.Mace,MasteryRank.Skilled),14,1,14,1);
            var boss=new MiniBossNpc("Lider","boss.test",40,12,new FighterClass(),0,"Darbe") { Weapon=new Weapon("claw","Pençe",0,0,6) };
            var soldier=Foe();
            var hit=arts.Strike(arts.MoveOf(arts.Techniques[1]),boss,spot)!;
            Assert(hit.Resisted!=null && hit.Effects.Single() is OffBalanceEffect && EnemyTurns.Begin(boss,new("SALDIRI")).Step==EnemyStep.Strikes,"Baş düşman sersemledi");
            Assert(arts.Strike(arts.MoveOf(arts.Techniques[1]),soldier,spot) is { Resisted:null } && EnemyTurns.Begin(soldier,new("SALDIRI")).Step==EnemyStep.Skips &&
                EnemyTurns.Begin(soldier,new("SALDIRI")).Step==EnemyStep.Strikes,"Sersemleme bir tur sürmeli");
            // En hızlı kullanımda bile düşman dört turun en az üçünde oynar.
            var expert=Arts(Expert(WeaponFamilyCatalog.Mace,MasteryRank.Grandmaster),Enumerable.Repeat(new[]{14,1},40).SelectMany(x=>x).ToArray());
            var victim=Foe(hp:999);
            int lost=0;
            for(int turn=1;turn<=40;turn++)
            {
                var stun=expert.Techniques[1];
                var now=spot with { Turn=turn };
                if(expert.Use(stun,victim,now))expert.Strike(expert.MoveOf(stun),victim,now);
                if(EnemyTurns.Begin(victim,new("SALDIRI")).Step==EnemyStep.Skips)lost++;
            }
            Assert(lost==10,"Kontrol zinciri: 40 turda "+lost);
        });

        Run("Ustalık · çivili düşman kaçamaz, süre bitince kaçar",()=>
        {
            var arts=Arts(Expert(WeaponFamilyCatalog.Crossbow,MasteryRank.Skilled),15,1);
            var foe=Foe();
            var flee=new EnemyAction("KAÇIYOR",EnemyActionKind.Flee);
            arts.Strike(arts.MoveOf(arts.Techniques[1]),foe,spot);
            Assert(EnemyTurns.Begin(foe,flee).Step==EnemyStep.Strikes && EnemyTurns.Begin(foe,flee).Step==EnemyStep.Strikes && EnemyTurns.Begin(foe,flee).Step==EnemyStep.Flees,"Çivileme süresi");
        });

        Run("Ustalık · karşı hamle yalnız ıskalayan yakın saldırıya, turda bir kez",()=>
        {
            var miss=new AttackRoll(3,0,15);
            var struck=new AttackRoll(18,0,15);
            BattleArts Ready(MasteryRank rank,params int[] dice)
            {
                var p=Expert(WeaponFamilyCatalog.Rapier,rank);
                var arts=Arts(p,dice);
                Assert(arts.Use(arts.Techniques[0],Foe(),spot) && arts.CounterReady && p.DefenseBonus==2,"Hazırlık");
                return arts;
            }
            var a=Ready(MasteryRank.Apprentice,15,1);
            var foe=Foe();
            Assert(a.Counter(foe,struck)==null && a.CounterReady,"Yenen darbeye karşılık verildi");
            var move=a.Counter(foe,miss)!;
            Assert(move.Technique!.Kind==TechniqueKind.Counter && a.Strike(move,foe,spot)!.Roll.RawValue==15 && !a.CounterReady,"Karşılık çıkmadı");
            for(int i=0;i<5;i++)Assert(a.Counter(foe,miss)==null,"Karşılık döngüsü");
            Assert(ActiveTechniqueCatalog.For(WeaponFamilyCatalog.Rapier,MasteryRank.Expert)[0].Damage==move.Damage+2,"Usta karşılığı");
            var caster=Foe(); caster.Behavior=new CasterBehavior(Biome.Snow);
            var archer=Foe(); archer.Weapon=new Weapon("light-crossbow","Arbalet",0,0,6);
            var b=Ready(MasteryRank.Skilled);
            Assert(b.Counter(caster,miss)==null && b.Counter(archer,miss)==null,"Uzaktan saldırıya karşılık verildi");
            var dead=Foe(); dead.ReceiveDamage(99);
            Assert(b.Counter(dead,miss)==null,"Ölüye karşılık");
            b.EndRound();
            Assert(b.Counter(foe,miss)==null,"Hazırlık turdan sonra sürdü");
            Assert(b.Block(b.Techniques[0],foe,spot with { Turn=9,MeleeThreat=false })!.Contains("Yakından"),"Yakın saldırgan yokken açık");
            foreach(var rank in ranks)
            {
                var c=Arts(Expert(WeaponFamilyCatalog.Rapier,rank));
                c.Guard();
                Assert(c.CounterReady==(rank==MasteryRank.Grandmaster),"Savun karşılığı "+rank);
            }
            var hammer=Arts(Expert(WeaponFamilyCatalog.Warhammer,MasteryRank.Grandmaster)); hammer.Guard();
            Assert(!hammer.CounterReady,"Çekiçle karşılık");
        });

        Run("Ustalık · ön saf yakın tekniği keser, arbalet geçer, ön saf düşünce yol açılır",()=>
        {
            var covered=new BattleSpot(Standing:3,Rear:true,Blocker:"Kurt") { Reachable=2 };
            foreach(var t in techniques)
            {
                var arts=Arts(Expert(t.Family,MasteryRank.Skilled));
                bool ranged=t.Family==WeaponFamilyCatalog.Crossbow;
                string? block=arts.Block(t,Suits(t),ranged?covered with { Blocker=null }:covered);
                // Karşı hamle hedef seçmez. Savuruş ön safa vurur.
                if(ranged || t.Kind is TechniqueKind.Counter or TechniqueKind.Sweep)Assert(block==null,t.Id+": "+block);
                else Assert(block=="Ön saftaki düşmanı aşmalısın: Kurt." && !arts.Use(t,Suits(t),covered),t.Id+": "+block);
                Assert(t.Kind==TechniqueKind.Sweep || arts.Block(t,Suits(t),covered with { Blocker=null })==null,"Yol açılmadı "+t.Id);
            }
        });

        Run("Ustalık · geniş savuruş iki hedef ister, her hedefe ayrı zar atar",()=>
        {
            var p=Expert(WeaponFamilyCatalog.Greatsword,MasteryRank.Skilled);
            var arts=Arts(p,15,3,1,20,2);
            var sweep=arts.Techniques[1];
            Assert(arts.Block(sweep,Foe(),spot)=="Ulaşabildiğin ikinci bir düşman yok." && arts.Block(sweep,Foe(),spot with { Standing=3 })!=null,"Tek hedefe savuruş");
            var row=new[]{Foe(),Foe(),Foe()};
            var where=new BattleSpot(Standing:3) { Reachable=3 };
            Assert(arts.Use(sweep,row[0],where),"Savuruş açılmadı");
            var results=row.Select(x=>arts.Strike(arts.MoveOf(sweep),x,where)!).ToArray();
            Assert(results.Select(x=>x.Roll.RawValue).SequenceEqual([15,1,20]) && results[0].Roll.Damage!.DieValue==3 && results[1].Lost==0 && results[2].Roll.IsCritical,"Ayrı sonuç");
            Assert(row.Zip(results).All(x=>x.First.MaxHealth-x.First.Health==x.Second.Lost),"Hasar yanlış hedefe yazıldı");
            Assert(arts.MoveOf(sweep).Die<p.DamageDie && arts.Block(sweep,row[0],where with { Turn=2 })!=null,"Savuruş bedelsiz");
        });

        Run("Ustalık · nişan tek atışlıktır, hedef değişince bozulur",()=>
        {
            var p=Expert(WeaponFamilyCatalog.Crossbow,MasteryRank.Expert);
            var arts=Arts(p,10,1,10,1);
            var aim=arts.Techniques[0];
            var first=Foe(); var second=Foe();
            Assert(!arts.Aimed(first) && arts.Use(aim,first,spot) && arts.Aimed(first) && !arts.Aimed(second) && p.DefenseBonus==2,"Nişan");
            p.DefenseBonus=0;
            Assert(arts.Use(aim,first,spot) && arts.Strike(arts.MoveOf(aim),first,spot)!.Roll.IsHit && !arts.Aimed(first) && p.DefenseBonus==0,"Nişanlı atış");
            arts.Use(aim,second,spot);
            arts.Strike(arts.Basics[0],second,spot);
            Assert(!arts.Aimed(second),"Başka atış nişanı bozmadı");
            arts.Use(aim,second,spot);
            second.ReceiveDamage(99);
            Assert(!arts.Aimed(second) && arts.Block(aim,second,spot)=="Bu düşman yerde.","Ölü hedefte nişan");
        });

        Run("Ustalık · hançer gediği açar ve vurunca kapatır, çekiç siperi dağıtır",()=>
        {
            var arts=Arts(Expert(WeaponFamilyCatalog.Dagger,MasteryRank.Skilled),12,1,2,12,1);
            var foe=Foe(hp:60,ac:11);
            var open=arts.Techniques[1];
            Assert(arts.Block(open,foe,spot)!.Contains("Hızlı Kesik"),"Kapalı hedefe açık");
            arts.Strike(arts.MoveOf(arts.Techniques[0]),foe,spot);
            Assert(foe.IsOpen && arts.Block(open,foe,spot)==null && foe.StatusEffects.ArmorModifier==-1,"Gedik açılmadı");
            Assert(!arts.Strike(arts.MoveOf(open),foe,spot)!.Roll.IsHit && foe.IsOpen,"Iska gediği kapattı");
            arts.Strike(arts.MoveOf(open),foe,spot);
            Assert(!foe.IsOpen && arts.Block(open,foe,spot)!=null,"Aynı gedik iki kez kullanıldı");

            var p=Expert(WeaponFamilyCatalog.Warhammer,MasteryRank.Skilled);
            var smash=Arts(p,14,4,14,4);
            var break_=smash.Techniques[0];
            Assert(smash.Block(break_,Foe(),spot)!=null,"Sipersiz hedefe kalkan kırma");
            var guard=Foe(EnemyTraits.Armed); guard.DefenseBonus=2;
            var shown=smash.Preview(smash.MoveOf(break_),guard,spot);
            Assert(shown.ArmorClass==guard.BaseArmorClass && guard.DefenseBonus==2,"Önizleme siperi bozdu");
            smash.Strike(smash.MoveOf(break_),guard,spot);
            Assert(!guard.Guarding && guard.StatusEffects.Has<ArmorBreakEffect>(),"Siper dağılmadı");
            var khan=new EnemyNpc("Kağan","boss.plains.warband-khan",40,11,new FighterClass(),0) { Traits=EnemyTraits.Shield };
            khan.PrepareTurn(3);
            Assert(khan.ShieldRaised && smash.Preview(smash.Basics[0],khan,spot).Halved && !smash.Preview(smash.MoveOf(break_),khan,spot).Halved,"Kalkan önizlemesi");
            var blow=smash.Strike(smash.MoveOf(break_),khan,spot)!;
            Assert(blow.Roll.Damage is { Shielded:false } && !khan.ShieldRaised,"Kalkan hasarı yarıya indirdi");
        });

        Run("Ustalık · yara cezası ustalıkla birlikte bir kez işler, silah değişince ve tedaviyle kalkar",()=>
        {
            foreach(var (id,part) in new[]{("greatsword",BodyPart.Arm),("warhammer",BodyPart.Arm),("light-crossbow",BodyPart.Eye)})
            foreach(bool deep in new[]{false,true})
            {
                var s=Fresh();
                var p=s.Player;
                Wear(p,id);
                int novice=p.AttackBonus;
                p.Mastery.Add(WeaponFamilyCatalog.Find(id)!,999);
                int healthy=p.AttackBonus;
                Assert(healthy==novice+(id=="greatsword"?1:0),"Ustalık bonusu");
                p.Injuries.Hurt(part,deep,"x");
                int cost=deep?4:2;
                var arts=Arts(p);
                Assert(p.AttackBonus==healthy-cost,"Yara cezası");
                foreach(var move in arts.Basics.Concat(arts.Techniques.Select(arts.MoveOf)))
                {
                    var hurt=arts.Preview(move,Foe(),pair);
                    var q=GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData())).Player;
                    Assert(Arts(q).Preview(move,Foe(),pair)==hurt,"Yükleme hesabı değiştirdi");
                    q.Injuries.Clear();
                    Assert(Arts(q).Preview(move,Foe(),pair).HitBonus==hurt.HitBonus+cost,$"{id}/{move.Name}: ceza iki kez ya da hiç");
                }
                Wear(p,"dagger");
                int dagger=p.AttackBonus;
                p.Injuries.Clear();
                Assert(p.AttackBonus==dagger,"Hafif silahta ceza kaldı");
                Wear(p,id);
                p.Injuries.Hurt(part,deep,"x");
                p.Injuries.Tend();
                Assert(p.AttackBonus==healthy-2,"Sarılı yara");
                p.Injuries.Clear();
                Assert(p.AttackBonus==healthy,"Tedaviden sonra ceza kaldı");
            }
            var cross=Expert(WeaponFamilyCatalog.Crossbow,MasteryRank.Grandmaster);
            int sound=cross.AttackBonus;
            cross.Injuries.Hurt(BodyPart.Arm,true,"x");
            Assert(cross.AttackBonus==sound,"Kol yarası arbaleti etkiledi");
            var ribs=Expert(WeaponFamilyCatalog.Rapier,MasteryRank.Skilled);
            ribs.Injuries.Hurt(BodyPart.Ribs,true,"x");
            var guard=Arts(ribs); guard.Use(guard.Techniques[0],Foe(),spot);
            Assert(ribs.DefenseBonus==1,"Kaburga yarası Karşı Hamle savunmasını düşürmedi");
        });

        Run("Ustalık · silahla vuran sınıf gücü çalıştırır, saf büyü çalıştırmaz",()=>
        {
            string[] spells=["thorn-burst","nature-magic","chaos-bolt","dragon-breath","arcane-bolt","hell-ray","dark-ray","evocation-bolt"];
            foreach(var type in ClassCatalog.Subclasses)
            {
                if(ClassPowerCatalog.For(type) is not AttackClassPower power)continue;
                foreach(var family in WeaponFamilyCatalog.All)
                {
                    var p=Fresh().Player;
                    Wear(p,family.Id);
                    var arts=Arts(p,15,2);
                    var foe=Foe(EnemyTraits.Armed);
                    var shown=arts.PreviewPower(power,foe,spot);
                    var roll=arts.StrikePower(power,foe,spot).Roll;
                    Assert(roll.IsHit && roll.Bonus==shown.HitBonus && roll.Damage!.Bonus==shown.DamageBonus && roll.Damage.Sides==shown.DamageDie,"Güç önizlemesi "+power.Id);
                    var gains=arts.Practice.Finish(p,true);
                    bool trains=!spells.Contains(power.Id) && (power.Id!="marked-shot" || family==WeaponFamilyCatalog.Crossbow);
                    Assert(gains.Count==(trains?1:0) && (!trains || gains[0].Family==family),$"{power.Id}/{family.Id}: {gains.Count}");
                }
            }
            // Güç kendi sayısını korur. Ustalığın hedef avantajı ona ikinci bonus olarak eklenmez, gücü biten de tekniğe başvurabilir.
            var expert=Expert(WeaponFamilyCatalog.Rapier,MasteryRank.Skilled);
            var strike=(AttackClassPower)ClassPowerCatalog.For(expert.Class);
            var a=Arts(expert);
            var armed=Foe(EnemyTraits.Armed);
            Assert(a.HasEdge(armed,spot) && a.PreviewPower(strike,armed,spot)==CombatService.Forecast(expert,armed,strike.HitAdjustment(expert),strike.DamageDie(expert),strike.DamageBonusAdjustment),"Güç ustalıkla yığıldı");
            while(expert.TrySpendPowerPoint()) { }
            Assert(expert.PowerPoints==0 && a.Use(a.Techniques[1],armed,spot),"Gücü biten teknik kullanamadı");
        });

        Run("Ustalık · kaçış, ölüm ve yarıda kalan savaş puan bırakmaz",()=>
        {
            var s=Fresh();
            Wear(s.Player,"rapier");
            s.Player.Mastery.Add(WeaponFamilyCatalog.Rapier,20);
            var arts=Arts(s.Player,18,1,18,1);
            var foe=Foe(EnemyTraits.Armed);
            arts.Strike(arts.Basics[0],foe,spot); arts.Strike(arts.Basics[0],foe,spot);
            // Savaş ortasındaki autosave (sınıf gücü ya da savunma sonrası) yalnız eski puanı taşır.
            var middle=Reload(s);
            Assert(middle.Player.Mastery.Points(WeaponFamilyCatalog.Rapier)==20 && s.Player.Mastery.Points(WeaponFamilyCatalog.Rapier)==20,"Yarıda kalan savaş puan verdi");
            s.Player.ReceiveDamage(9999);
            Assert(!s.Player.IsAlive && middle.Player.IsAlive && middle.Player.Mastery.Points(WeaponFamilyCatalog.Rapier)==20,"Ölüm sonrası yükleme");
            // Zafer kaydından sonra yeniden yüklemek ikinci ödül vermez.
            var won=Reload(middle);
            var fight=Arts(won.Player,18,1);
            fight.Strike(fight.Basics[0],Foe(),spot);
            fight.Practice.Finish(won.Player,true);
            int total=won.Player.Mastery.Points(WeaponFamilyCatalog.Rapier);
            Assert(total==23 && Reload(Reload(won)).Player.Mastery.Points(WeaponFamilyCatalog.Rapier)==23,"Yükleme puan üretti");
            // Bütün düşmanlar kaçtıysa zafer payı yoktur, gerçek isabetler sayılır.
            var chased=Arts(won.Player,18,1);
            chased.Strike(chased.Basics[0],Foe(),spot);
            Assert(chased.Practice.Finish(won.Player,false).Single().Points==1,"Kaçan düşman zafer payı verdi");
        });

        Run("Ustalık · Kaderbozan ve gerçek ölüm açık savunmada da aynı kalır",()=>
        {
            foreach(bool armored in new[]{true,false})
            {
                var p=Expert(WeaponFamilyCatalog.Greatsword,MasteryRank.Skilled);
                if(armored) { var armor=new FatebreakerArmor(); p.Equipment.Equip(armor,armor.Slot); }
                var arts=Arts(p);
                int ac=p.ArmorClass;
                Assert(arts.Use(arts.Techniques[0],Foe(),spot) && p.ArmorClass==ac-2,"Güçlü Yarma savunmayı açmadı");
                p.RestoreState(3,0);
                var foe=Foe();
                var (roll,_)=EnemyTurns.Strike(foe,p,new("SALDIRI"),new CombatService(new FixedDiceRoller(20,8)));
                Assert(p.IsAlive==armored && p.Health==(armored?1:0) && roll.Injury==null,"Ölümcül darbe "+armored);
            }
        });

        Run("Ustalık · hiçbir teknik ilk Vaelor darbesini durdurmaz",()=>
        {
            foreach(var family in WeaponFamilyCatalog.All)
            {
                var session=TowerSession();
                var p=session.Player;
                Wear(p,family.Id);
                p.Mastery.Add(family,999);
                var battle=(CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
                var vaelor=battle.CreateEnemy(session);
                var combat=new CombatService(new FixedDiceRoller(20,1));
                var arts=new BattleArts(p,combat);
                foreach(var t in arts.Techniques)arts.Use(t,vaelor,spot);
                arts.Guard();
                vaelor.StatusEffects.Add(new StunEffect()); vaelor.StatusEffects.Add(new DisarmedEffect()); vaelor.StatusEffects.Add(new PinnedEffect());
                p.DefenseBonus=30;
                Assert(battle.EnemyTurn(session,vaelor,combat).Kind==EnemyTurnKind.ScriptedDefeat && !p.IsAlive && session.Story.ScriptedDefeatPlayed && vaelor.IsAlive,family.Id+" Kaderin Hükmü'nü engelledi");
            }
            // Son savaş gerçek savaştır: Vaelor'un ışını uzaktandır, karşılık almaz; sersemletme tur kaybettirmez.
            var final=FinalFightSession();
            var last=((CombatStoryEvent)StoryCatalog.Find("vaelor-final-fight")!).CreateEnemy(final);
            Wear(final.Player,"mace"); final.Player.Mastery.Add(WeaponFamilyCatalog.Mace,999);
            var mace=Arts(final.Player,14,1);
            mace.Strike(mace.MoveOf(mace.Techniques[1]),last,spot);
            Assert(last is { IsBoss:true,AttacksFromRange:true } && EnemyTurns.Begin(last,new("HİKÂYE SALDIRISI")).Step==EnemyStep.Strikes,"Son savaşta Vaelor tur kaybetti");
        });

        Run("Ustalık · kayıt gidiş dönüşü, eski dosya ve bozuk satırlar",()=>
        {
            var s=Fresh();
            foreach(var (family,i) in WeaponFamilyCatalog.All.Select((x,i)=>(x,i)))s.Player.Mastery.Add(family,i*27);
            var data=s.ToSaveData();
            Assert(data.Version==5,"Kayıt sürümü değişti");
            var back=Reload(s).Player.Mastery;
            Assert(WeaponFamilyCatalog.All.All(x=>back.Points(x)==s.Player.Mastery.Points(x) && back.Rank(x)==s.Player.Mastery.Rank(x)),"Gidiş dönüş");
            // Bu aşamadan önce yazılmış dosyada alanın kendisi yoktur.
            var json=System.Text.Json.Nodes.JsonNode.Parse(System.Text.Json.JsonSerializer.Serialize(data,Core.Assets.JsonOptions.Default))!;
            Assert(json["Character"]!.AsObject().Remove("Mastery"),"Alan yazılmadı");
            var old=GameSession.FromSaveData(System.Text.Json.JsonSerializer.Deserialize<GameSaveData>(json.ToJsonString(),Core.Assets.JsonOptions.Default)!);
            Assert(WeaponFamilyCatalog.All.All(x=>old.Player.Mastery.Points(x)==0) && old.Player.Level==s.Player.Level && old.Player.EquippedWeapon?.AssetId==s.Player.EquippedWeapon?.AssetId,"Eski kayıt");
            MasterySaveData[] broken=[null!,new(null!,9),new("longbow",90),new("Meç",90),new("dagger",-5),new("mace",int.MaxValue),new("rapier",30),new("rapier",45),new("rapier",12),new("unarmed",int.MinValue)];
            var fixedUp=GameSession.FromSaveData(data with { Character=data.Character with { Mastery=broken } }).Player.Mastery;
            Assert(fixedUp.Points(WeaponFamilyCatalog.Dagger)==0 && fixedUp.Points(WeaponFamilyCatalog.Unarmed)==0 && fixedUp.Points(WeaponFamilyCatalog.Mace)==WeaponMastery.Highest &&
                fixedUp.Points(WeaponFamilyCatalog.Rapier)==45 && fixedUp.Points(WeaponFamilyCatalog.Crossbow)==0,"Bozuk satırlar sınırlanmadı");
            // Büyük Usta bonusu kayda sayı olarak yazılmaz, yüklenince iki kez eklenmez.
            Wear(s.Player,"greatsword"); s.Player.Mastery.Add(WeaponFamilyCatalog.Greatsword,999);
            Assert(Reload(Reload(s)).Player.AttackBonus==s.Player.AttackBonus,"Yükleme bonusu biriktirdi");
        });

        Run("Ustalık · denge: Büyük Usta hissedilir, normal saldırı ölmez, hiçbir aile her yerde açık ara değil",()=>
        {
            var foes=MasteryReport.Foes.Where(x=>!x.Name.StartsWith("Kurt")).ToArray();
            var cells=(from foe in foes from family in WeaponFamilyCatalog.All select (foe,family)).AsParallel().Select(x=>(x.foe,x.family,
                Old:MasteryReport.Measure(x.family,MasteryRank.Novice,MasteryReport.Play.Basic,x.foe,300),
                New:MasteryReport.Measure(x.family,MasteryRank.Grandmaster,MasteryReport.Play.Arts,x.foe,300))).ToArray();
            foreach(var c in cells)
            {
                double gain=c.New.Dpt/c.Old.Dpt;
                Assert(gain is >.9 and <1.75,$"{c.family.Name}/{c.foe.Name}: hasar oranı {gain:0.00}");
                Assert(c.New.Arts<97 && c.New.Control<60,$"{c.family.Name}/{c.foe.Name}: teknik {c.New.Arts}, kontrol {c.New.Control}");
                Assert(c.New.Wins>=c.Old.Wins-4 && c.New.Taken<=c.Old.Taken*1.1+.3,$"{c.family.Name}/{c.foe.Name}: ustalık zarar verdi");
            }
            foreach(var family in WeaponFamilyCatalog.All)
            {
                double gain=cells.Where(c=>c.family==family).Average(c=>c.New.Dpt/c.Old.Dpt);
                Assert(gain>1.03,$"{family.Name} ustalığı hissedilmiyor: {gain:0.00}");
            }
            // Ustalık aileler arasındaki farkı açmaz: en iyi ile en zayıf arasındaki oran her düşmanda Acemi'dekinden büyük olmamalı.
            double Gap(Func<(MasteryReport.Foe foe,WeaponFamily family,MasteryReport.Row Old,MasteryReport.Row New),double> dpt)=>foes.Average(foe=>
                cells.Where(c=>c.foe==foe).Max(dpt)/cells.Where(c=>c.foe==foe).Min(dpt));
            Assert(Gap(c=>c.New.Dpt)<=Gap(c=>c.Old.Dpt)+.1,$"Fark büyüdü: {Gap(c=>c.Old.Dpt):0.00} → {Gap(c=>c.New.Dpt):0.00}");
        });
    }
}
