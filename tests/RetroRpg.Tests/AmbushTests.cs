using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Tests;

// Yolda 20 atıp pusuyu önce gören oyuncunun ilk turu, yara bırakmayan vuruşun etkisi.
internal static partial class Program
{
    static void AmbushTests()
    {
        static EnemyNpc Foe(int ac=16)=>new("Nöbetçi","enemy.test",200,ac,ClassCatalog.Find("fighter"),0) { Weapon=new Weapon("natural-attack","Doğal Saldırı",0,0,8) };
        Run("Pusu · ilk saldırı isabet +10, hasar +5, önizleme atılan zarla aynı",()=>
        {
            var p=PrologueDoneSession().Player;
            var calm=new BattleSpot(); var spot=calm with { Ambush=true };
            foreach(int raw in new[]{2,5,10,19,20})
            {
                var arts=new BattleArts(p,new CombatService(new FixedDiceRoller(raw,3)));
                foreach(var move in arts.Basics)
                {
                    var before=arts.Preview(move,Foe(),calm); var now=arts.Preview(move,Foe(),spot);
                    Assert(now.HitBonus==before.HitBonus+10 && now.DamageBonus==before.DamageBonus+5,move.Name+" bonusu");
                    var roll=new BattleArts(p,new CombatService(new FixedDiceRoller(raw,3))).Strike(move,Foe(),spot)!.Roll;
                    Assert(roll.IsHit==(raw>=now.Needed) && roll.Bonus==now.HitBonus && (roll.Damage is null || roll.Damage.Bonus==now.DamageBonus),$"{move.Name} zar {raw}");
                }
            }
            var ranger=new PlayerCharacter("Gezgin",RetroRpg.Core.Common.Gender.Female,RaceCatalog.Find("elf"),ClassCatalog.FindSubclass("hunter"),BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()),new CharacterStats());
            if(ClassPowerCatalog.For(ranger.Class) is AttackClassPower power)
            {
                var arts=new BattleArts(ranger,new CombatService(new FixedDiceRoller(10,3)));
                var before=arts.PreviewPower(power,Foe(),calm); var now=arts.PreviewPower(power,Foe(),spot);
                Assert(now.HitBonus==before.HitBonus+10 && now.DamageBonus==before.DamageBonus+5,"Sınıf gücü");
                var roll=arts.StrikePower(power,Foe(),spot).Roll;
                Assert(roll.Bonus==now.HitBonus && (roll.Damage is null || roll.Damage.Bonus==now.DamageBonus),"Güç zarı");
            }
            else throw new InvalidOperationException("Avcının saldırı gücü yok");
        });
        Run("Kanama · ıska ve can götürmeyen vuruş etki bırakmaz, isabet bırakır",()=>
        {
            var claw=new EnemyAction("PENÇE",EffectOnHit:()=>new BleedingEffect(2));
            foreach(var (raw,hits) in new[]{(1,false),(20,true)})
            {
                var p=PrologueDoneSession().Player; p.Heal(p.MaxHealth); p.StatusEffects.Clear();
                int hp=p.Health;
                var (roll,effect)=EnemyTurns.Strike(Foe(),p,claw,new CombatService(raw==1?new FixedDiceRoller(raw):new FixedDiceRoller(raw,2)));
                Assert(roll.IsHit==hits && (effect is not null)==hits && p.StatusEffects.Has<BleedingEffect>()==hits && (p.Health<hp)==hits,"Zar "+raw);
            }
            // Kaderbozan 1 canda durdurduğunda can değişmez, kanama da başlamaz.
            var last=PrologueDoneSession().Player; last.StatusEffects.Clear();
            var armor=new FatebreakerArmor(); last.Inventory.Add(armor); last.Equipment.Equip(armor,armor.Slot);
            last.RestoreState(1,0);
            var (held,none)=EnemyTurns.Strike(Foe(),last,claw,new CombatService(new FixedDiceRoller(20,8)));
            Assert(held.IsHit && last.Health==1 && none is null && !last.StatusEffects.Has<BleedingEffect>(),"Durdurulan vuruş kanattı");
        });
    }
}
