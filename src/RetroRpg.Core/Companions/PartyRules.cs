using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Combat;

// Oyuncu tarafındaki bir savaşçı. Oyuncu da yoldaş da aynı bedenle, aynı saldırı ve ustalık kuralıyla dövüşür.
public sealed class PartyMember(PlayerCharacter body, CombatService combat, Companion? who = null)
{
    public PlayerCharacter Body { get; } = body;
    public BattleArts Arts { get; } = new(body, combat);
    public Companion? Who { get; } = who;
    public bool WantsRear { get; init; }
    // Savaşa derin yarayla girdi. Düşerse kalkamaz. Savaşta açılan yara bu savaşta böyle sayılmaz.
    public bool AtRisk { get; init; }
    public bool Sits { get; set; }       // Bu savaşta yok: geride duruyor ya da öldü.
    public int Turn { get; set; } = 1;   // Kendi sırası kaç kez geldi. Teknik beklemeleri buna bakar.
    public bool Standing => Body.IsAlive && !Sits;
    // Arka safta yalnız uzaktan vuran durabilir. Yakın silaha geçen öne çıkar.
    public bool Rear => WantsRear && PartyRules.CanStandBack(Body);
    public bool DrawsBlows => Who?.Data.DrawsBlows == true && Body.DefenseBonus > 0;
}

public enum AutoKind { Attack, Technique, Power, Defend }
// Yoldaşın kendi seçtiği hamle. Target düşman yuvası, Aid ise şifa alacak kişinin sırasıdır.
public sealed record AutoMove(AutoKind Kind, int Target = 0, AttackMove? Move = null, int Aid = 0);

// İki tarafta da birden çok savaşçı varken geçerli kurallar. Savaş ekranı ve denge ölçümü aynı metotları çağırır, hiçbiri zar atmaz.
public static class PartyRules
{
    public static bool CanStandBack(PlayerCharacter body) => body.EquippedWeapon?.Technique is RangedTechnique;

    // Ön safta biri ayaktayken yakın saldırı arka safa ulaşmaz. İki taraf için de aynıdır.
    public static bool Reaches(EnemyNpc enemy, bool enemyRear, PartyMember target, IReadOnlyList<PartyMember> party) =>
        target.Standing && (enemyRear || enemy.AttacksFromRange || !target.Rear || !party.Any(x => x.Standing && !x.Rear));

    // Düşman kime vuracak? Sonuç yalnız görünen duruma bağlıdır. Ekranda yazan hedef ile vurulan hedef bu yüzden aynıdır.
    // grudge: bu düşmana son vuran kişi.
    public static int Target(EnemyNpc enemy, bool enemyRear, IReadOnlyList<PartyMember> party, int turn, int slot, int grudge = -1)
    {
        int[] open = [.. Enumerable.Range(0, party.Count).Where(i => Reaches(enemy, enemyRear, party[i], party))];
        if (open.Length == 0) return 0;
        bool ranged = enemyRear || enemy.AttacksFromRange;
        if (!ranged && open.Where(i => party[i].DrawsBlows).ToArray() is [var shield, ..]) return shield;
        // Avcı en yaralıya gider.
        if (enemy.Behavior is PredatorBehavior) return open.MinBy(i => (double)party[i].Body.Health / party[i].Body.MaxHealth);
        // Baş düşman önce oyuncuya bakar, sonra sırayla herkese döner.
        if (enemy.IsBoss) return open[(turn - 1 + slot) % open.Length];
        if (ranged && open.Where(i => party[i].Rear).ToArray() is { Length: > 0 } back) return back[(turn + slot) % back.Length];
        // Ötekiler son vurana döner, yoksa karşısındakine.
        return open.Contains(grudge) ? grudge : open[slot % open.Length];
    }

    // ---- Kalabalığa göre düşman ----
    // Ödül yalnız yalnız gelseydin karşılaşacağın gruptan gelir. Fazladan gelenler ve eklenen can ödülü artırmaz.

    public const int MostEnemies = 4;
    // Yolda karşılaşılan gruba, iki yoldaşla yürüyen deneyimli bir gezgin için bir kişi daha eklenir.
    public static int Reinforcements(int enemies, int companions, int level) =>
        companions >= CompanionCatalog.MostActive && level >= 3 && enemies < MostEnemies ? 1 : 0;

    // Eklenen can yüzdesi, isabet ve hasar. enemies: savaştaki düşman sayısı.
    // Baş düşman turda bir kez vurur, karşısında üç kişi varken daha dayanıklı ve ağır olmalıdır. Ölçümü: --boss-sim.
    public static (int Health, int Hit, int Damage) Pressure(int enemies, int companions, bool boss) =>
        companions <= 0 ? (0, 0, 0) : boss ? (100 * companions, companions, 3 * companions) : (companions * (enemies == 1 ? 60 : enemies == 2 ? 45 : 30), companions, 2 * companions);

    public static void Harden(IReadOnlyCollection<EnemyNpc> enemies, int companions)
    {
        foreach (var enemy in enemies)
        {
            var (health, hit, damage) = Pressure(enemies.Count, companions, enemy.IsBoss);
            enemy.Harden(enemy.MaxHealth * health / 100, hit, damage);
        }
    }

    // ---- Kendi bildiğini yapan yoldaş ----

    private static double Average(AttackForecast f, int health)
    {
        double sum = 0;
        for (int die = 1; die <= f.DamageDie; die++) sum += Math.Min(health, Math.Max(1, (die + f.DamageBonus) / (f.Halved ? 2 : 1)));
        return f.HitChance * sum / f.DamageDie;
    }

    // Basit ve öngörülebilir: önce şifa, sonra siper, sonra düşürebileceği düşman, sonra en çok can götüreceği vuruş.
    // reach: bu savaşçının vurabildiği düşman yuvaları. spot: o yuva için savaş alanı bilgisi.
    public static AutoMove Decide(PartyMember me, IReadOnlyList<PartyMember> party, IReadOnlyList<EnemyNpc> enemies, IReadOnlyList<int> reach, Func<int, BattleSpot> spot)
    {
        var power = ClassPowerCatalog.For(me.Body.Class);
        bool ready = me.Body.PowerPoints >= power.Cost;
        if (ready && power is HealingClassPower)
        {
            // Yere düşen de kaldırılır, en önce o.
            var hurt = Enumerable.Range(0, party.Count).Where(i => !party[i].Sits && party[i].Body.Health * 100 <= party[i].Body.MaxHealth * 45)
                .OrderBy(i => party[i].Body.Health * 100 / party[i].Body.MaxHealth).ToArray();
            if (hurt.Length > 0) return new(AutoKind.Power, Aid: hurt[0]);
        }
        bool friendDown = party.Any(x => x != me && x.Standing && x.Body.Health * 100 <= x.Body.MaxHealth * 35);
        if (me.Who?.Data.DrawsBlows == true && friendDown && me.Body.Health * 100 > me.Body.MaxHealth * 40)
            return ready && power is GuardClassPower ? new(AutoKind.Power) : new(AutoKind.Defend);
        if (reach.Count == 0) return new(AutoKind.Defend);

        AutoMove best = new(AutoKind.Attack, reach[0], me.Arts.Basics[0]);
        double value = -1;
        foreach (int slot in reach)
        {
            var target = enemies[slot];
            var at = spot(slot);
            void Offer(AutoKind kind, AttackMove move, double extra = 0)
            {
                var f = me.Arts.Preview(move, target, at);
                double worth = Average(f, target.Health) + extra + (f.Lowest >= target.Health ? 5 * f.HitChance : 0) - target.Health * .01;
                if (worth > value) (best, value) = (new(kind, slot, move), worth);
            }
            foreach (var move in me.Arts.Basics) Offer(AutoKind.Attack, move);
            // Nişan ve karşılık iki tur ister, savuruş hedef seçmez. Kendi başına yalnız tek vuruşluk teknik kullanır.
            foreach (var technique in me.Arts.Techniques.Where(x => x.Kind == TechniqueKind.Strike && me.Arts.Block(x, target, at) is null))
                Offer(AutoKind.Technique, me.Arts.MoveOf(technique), 1);
        }
        return best;
    }
}
