using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Tests;

// Sabit tohum, aynı insan geçmişi, ana niteliğe üç puan ve yalnız normal saldırı.
// Büyü, iksir, durum etkileri ve özel düşman hamleleri olmadan başlangıç kitlerini karşılaştırır.
internal static class BalanceReport
{
    private const int Samples=1000;

    public static IEnumerable<string> Lines()
    {
        yield return "subclass,commonWins,uncommonWins";
        foreach(var type in ClassCatalog.Subclasses)
            yield return $"{type.SubclassId},{Wins(type,"common")},{Wins(type,"uncommon")}";
    }

    private static int Wins(CharacterClass type,string tier)
    {
        var definition=new EnemyDefinition("dummy",Biome.Plains,"Nöbetçi",tier);
        int wins=0;
        var background=BackgroundCatalog.Create(BackgroundCatalog.DefaultPath());
        for(int i=0;i<Samples;i++)
        {
            var service=new CombatService(new DiceRoller(new Random(397*i+19)));
            var stats=new CharacterStats();
            switch (type.PrimaryAbility)
            {
                case "Strength": stats.Strength+=3; break;
                case "Dexterity": stats.Dexterity+=3; break;
                case "Intelligence": stats.Intelligence+=3; break;
                case "Wisdom": stats.Wisdom+=3; break;
                case "Charisma": stats.Charisma+=3; break;
                default: throw new InvalidOperationException(type.PrimaryAbility);
            }
            var player=new PlayerCharacter("Gezgin",Gender.Female,RaceCatalog.Find("human"),type,background,stats);
            ItemCatalog.GiveStartingKit(player);
            var npc=EnemyCatalog.Create(definition);
            bool mine=service.RollInitiative(player).Total>=service.RollInitiative(npc).Total;
            for(int action=0;action<100 && npc.IsAlive && player.IsAlive;action++)
            {
                if(mine) service.Attack(player,npc,0,player.DamageDie,0,player.EquippedWeapon!.CriticalThreshold);
                else service.Attack(npc,player);
                mine=!mine;
            }
            if(!npc.IsAlive) wins++;
        }
        return wins;
    }
}
