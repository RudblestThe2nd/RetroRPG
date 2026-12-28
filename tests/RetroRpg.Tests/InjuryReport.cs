using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Tests;

// Yaraların ne sıklıkla açıldığını ve kazanma oranını ne kadar değiştirdiğini aynı tohumlarla ölçer.
// Oyuncu hiç savunmaz, eşya ve güç kullanmaz. Gerçek oyunda sıklık bundan düşüktür.
internal static class InjuryReport
{
    internal sealed record Row(string Class,int Level,string Tier,double Wins,double WinsWithout,double Hurt,double Deep,double Two);

    internal static Row Measure(string subclass,int level,string tier,int samples)
    {
        int wins=0,clean=0,hurt=0,deep=0,two=0;
        for(int i=0;i<samples;i++)
        {
            var with=Fight(subclass,level,tier,i,true);
            if(with.IsAlive)wins++;
            // Ölen oyuncunun yarası oyuna taşınmaz.
            if(with.IsAlive && with.Injuries.Any)hurt++;
            if(with.IsAlive && with.Injuries.Open!=null)deep++;
            if(with.IsAlive && with.Injuries.All.Count==2)two++;
            if(Fight(subclass,level,tier,i,false).IsAlive)clean++;
        }
        double P(int n)=>Math.Round(100.0*n/samples,1);
        return new(subclass,level,tier,P(wins),P(clean),P(hurt),P(deep),P(two));
    }

    private static PlayerCharacter Fight(string subclass,int level,string tier,int seed,bool wounds)
    {
        var dice=new CombatService(new DiceRoller(new Random(397*seed+19)));
        var type=ClassCatalog.FindSubclass(subclass);
        var stats=new CharacterStats { Strength=13,Dexterity=13,Constitution=12,Intelligence=13,Wisdom=13,Charisma=13 };
        var p=new PlayerCharacter("Gezgin",Gender.Female,RaceCatalog.Find("human"),type,BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()),stats);
        p.RestoreProgression(level,0,-1);
        p.Heal(p.MaxHealth);
        ItemCatalog.GiveStartingKit(p);
        var foe=EnemyCatalog.Create(new EnemyDefinition("dummy",Biome.Plains,"Nöbetçi",tier));
        for(int turn=1;turn<200 && p.IsAlive && foe.IsAlive;turn++)
        {
            dice.Attack(p,foe,0,p.DamageDie,0,p.EquippedWeapon!.CriticalThreshold);
            if(!foe.IsAlive)break;
            var act=foe.Behavior.Choose(foe,p,turn);
            dice.Attack(foe,p,act.AttackAdjustment,Math.Max(2,foe.DamageDie+act.DamageDieAdjustment),act.DamageBonusAdjustment,foe.Weapon!.CriticalThreshold);
            if(!wounds)p.Injuries.Clear();
        }
        return p;
    }

    public static IEnumerable<string> Lines()
    {
        yield return "sinif,seviye,dusman,kazanma,yarasiz_kazanma,yarali_cikan,derin,iki_bolge";
        foreach(string type in new[]{"champion","hunter","evocation","life-cleric"})
            foreach(var (level,tier) in new[]{(1,"common"),(3,"uncommon"),(5,"elite"),(8,"rare")})
            {
                var r=Measure(type,level,tier,4000);
                yield return FormattableString.Invariant($"{r.Class},{r.Level},{r.Tier},{r.Wins},{r.WinsWithout},{r.Hurt},{r.Deep},{r.Two}");
            }
    }
}
