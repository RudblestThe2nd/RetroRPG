using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

// --party-sim: aynı oyuncu ve aynı düşmanlarla yalnız, tek ve iki yoldaşlı savaşları karşılaştırır.
// Hedef seçimi, erişim, düşmanın sertleşmesi ve yoldaşın hamlesi oyunun kendi PartyRules metotlarıdır. İksir ve kaçış yoktur.
// Hikâye savaşı kendi olayından kurulur: düşmanın canı, vuruşu ve Yol Taşı ışığı oyundaki CombatStoryEvent'ten gelir.
internal static class PartyReport
{
    internal sealed record Foe(string Name, int Level, Func<EnemyNpc[]> Create, Func<EnemyNpc[]>? Extra = null)
    {
        public string? Story { get; init; }     // Hikâye savaşının olay kimliği.
        public int Stones { get; init; }        // O ana kadar uyanan Yol Taşı.
        public bool Fatebreaker { get; init; }  // Kaderbozan Zırhı kuşanılmış.
    }
    // Oyuncunun donanımı ve oynayışı. Plain: ustalık yok, yalnız normal saldırı. Kit: başlangıç eşyası, oyun gücü ve temel vuruşları kullanır.
    // Ready: demirciden zincir gömlek ve miğfer, silahında Deneyimli.
    internal enum Gear { Plain, Kit, Ready }
    internal sealed record Row(double Wins, double Rounds, double HeroTaken, double FriendTaken, double HeroDown, double Fallen, double Presses);

    private static readonly EnemyCatalog Enemies = EnemyCatalog.Load(Path.Combine("Content", "definitions", "enemies-v1.json"));
    private static EnemyNpc Make(string biome, string id) => EnemyCatalog.Create(Enemies.Enemies.First(x => x.Id == id && x.Biome.ToString() == biome));
    private static EnemyNpc Shooter(string biome, string id) { var x = Make(biome, id); x.Weapon = new Weapon("light-crossbow", "Arbalet", 0, 0, x.DamageDie); return x; }
    private static Foe Boss(string name, int level, string id, int stones = 0, bool fatebreaker = false) =>
        new(name, level, () => []) { Story = id, Stones = stones, Fatebreaker = fatebreaker };
    private static EnemyNpc[] Pack() => [Make("Forest", "wolf"), Shooter("Forest", "bandit-scout")];

    internal static readonly Foe[] Foes =
    [
        new("Tek kurt", 1, () => [Make("Forest", "wolf")], () => [Make("Forest", "wolf"), Shooter("Forest", "bandit-scout")]),
        new("Kurt ve gözcü", 3, () => [Make("Forest", "wolf"), Shooter("Forest", "bandit-scout")], () => [Make("Forest", "dire-boar"), Make("Forest", "wolf")]),
        new("Üçlü grup", 6, () => [Make("Forest", "wolf"), Make("Forest", "dire-boar"), Shooter("Forest", "bandit-scout")], () => [Make("Forest", "wolf")]),
        Boss("Göz Piskoposu", 5, "eye-bishop-fight", 3),
        Boss("İkinci Vaelor", 6, "vaelor-final-fight", 3, true)
    ];

    // Katalogdaki bütün hikâye savaşları. İlk Vaelor yoktur: o savaş yazılı yenilgidir, kazanılmaz.
    internal static readonly Foe[] Bosses =
    [
        Boss("Zirve Muhafızı", 3, "sky-guardian-fight"),
        Boss("Dipdiş", 4, "mine-fight"),
        Boss("Fırtınapençe", 4, "pine-battle"),
        Boss("Ak Ayaz", 4, "post-battle"),
        Boss("Kristal Ana", 5, "lamp-battle"),
        Boss("Bentbekçisi", 5, "ash-titan"),
        Boss("Göz Piskoposu", 5, "eye-bishop-fight", 3),
        Boss("İkinci Vaelor", 6, "vaelor-final-fight", 3, true),
        Boss("Kharzeth", 6, "dragon-kharzeth-battle", 3, true)
    ];

    internal static PlayerCharacter Hero(string subclass, int level, Gear gear = Gear.Kit)
    {
        var stats = new CharacterStats { Strength = 13, Dexterity = 13, Constitution = 12, Intelligence = 13, Wisdom = 13, Charisma = 13 };
        var p = new PlayerCharacter("Gezgin", Gender.Female, RaceCatalog.Find("human"), ClassCatalog.FindSubclass(subclass), BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), stats);
        ItemCatalog.GiveStartingKit(p);
        if (gear == Gear.Ready)
        {
            foreach (string id in new[] { "chain-shirt", "iron-helmet" })
            {
                var piece = (Armor)ShopCatalog.Blacksmith.First(x => x.Id == id).CreateItem();
                p.Inventory.Add(piece); p.Equipment.Equip(piece, piece.Slot);
            }
            if (WeaponFamilyCatalog.Of(p.EquippedWeapon) is { } family) p.Mastery.Add(family, WeaponMastery.Thresholds[(int)MasteryRank.Skilled]);
        }
        p.RestoreProgression(level, 0, -1);
        p.Heal(p.MaxHealth);
        return p;
    }

    internal static Row Measure(string subclass, Foe foe, int companions, int samples, Gear gear = Gear.Kit)
    {
        int wins = 0, rounds = 0, hero = 0, friends = 0, down = 0, fallen = 0, presses = 0;
        // Oturum kurmak savaştan çok daha uzun sürer. Aynı kişiler bir kez toplanır, her savaştan önce tam sağlıkla başlar.
        var ready = new Dictionary<string, GameSession>();
        GameSession Gather(string[] who)
        {
            string key = string.Join("+", who);
            if (!ready.TryGetValue(key, out var made))
            {
                ready[key] = made = new GameSession(Hero(subclass, foe.Level, gear));
                foreach (var stone in made.Story.Quests.Values.OfType<WaystoneQuest>().Take(foe.Stones)) { stone.Start(); stone.Complete(); }
                foreach (string id in who) made.Companions.JoinForTest(id);
            }
            foreach (var body in made.Companions.Party.Select(x => x.Body).Prepend(made.Player))
            {
                body.Injuries.Clear();
                body.StatusEffects.Clear();
                body.DefenseBonus = 0;
                body.RestoreProgression(body.Level, 0, -1);
                body.Heal(body.MaxHealth);
            }
            if (foe.Fatebreaker) { var armor = new FatebreakerArmor(); made.Player.Equipment.Equip(armor, armor.Slot); }
            return made;
        }
        for (int i = 0; i < samples; i++)
        {
            string[] who = companions == 1 ? [i % 2 == 0 ? CompanionCatalog.Edda : CompanionCatalog.Yurien] : [CompanionCatalog.Edda, CompanionCatalog.Yurien];
            var s = Gather([.. who.Take(companions)]);
            var result = Fight(s, foe, new Random(7919 * i + 31), gear == Gear.Plain);
            if (result.Won) wins++;
            rounds += result.Rounds; hero += result.Hero; friends += result.Friends; down += result.Won && !s.Player.IsAlive ? 1 : 0; fallen += result.Fallen; presses += result.Presses;
        }
        double A(double x) => Math.Round(x / samples, 2);
        return new(Math.Round(100.0 * wins / samples, 1), A(rounds), A(hero), A(friends), Math.Round(100.0 * down / samples, 1), A(fallen), A(presses));
    }

    // Bir savaş. Sıra, hedef ve hamle ekrandaki kurallarla ilerler.
    internal static (bool Won, int Rounds, int Hero, int Friends, int Fallen, int Presses) Fight(GameSession s, Foe foe, Random random, bool plain = false)
    {
        var dice = new DiceRoller(random);
        var combat = new CombatService(dice);
        var story = foe.Story is { } id0 ? (CombatStoryEvent)StoryCatalog.Find(id0)! : null;
        var enemies = story is null ? foe.Create().ToList() : [story.CreateEnemy(s)];
        int stoneHit = story?.PlayerAttackBonus?.Invoke(s) ?? 0, stoneDamage = story?.PlayerDamageBonus?.Invoke(s) ?? 0;
        int friendsCount = s.Companions.Party.Count, own = enemies.Count;
        if (foe.Extra is { } extra) enemies.AddRange(extra().Take(PartyRules.Reinforcements(own, friendsCount, s.Player.Level)));
        PartyRules.Harden(enemies, friendsCount);
        List<PartyMember> party = [new(s.Player, combat), .. s.Companions.Party.Select(x => new PartyMember(x.Body, combat, x) { WantsRear = x.Rear, AtRisk = x.AtRisk })];
        bool Shoots(EnemyNpc x) => x.Weapon?.AssetId == "light-crossbow";
        var gone = new HashSet<EnemyNpc>();
        bool Here(EnemyNpc x) => x.IsAlive && !gone.Contains(x);
        bool Rear(EnemyNpc x) => enemies.Count > 1 && Shoots(x);
        var grudge = enemies.ToDictionary(x => x, _ => -1);
        var order = Enumerable.Range(-party.Count, party.Count + enemies.Count)
            .OrderByDescending(i => combat.RollInitiative(i < 0 ? party[-i - 1].Body : enemies[i]).Total).ToArray();
        int start = s.Player.Health, startFriends = party.Skip(1).Sum(x => x.Body.Health), presses = 0;
        int[] Reach(PartyMember me)
        {
            bool front = enemies.Any(x => Here(x) && !Rear(x)), ranged = me.Body.EquippedWeapon?.Technique is RangedTechnique;
            return [.. Enumerable.Range(0, enemies.Count).Where(i => Here(enemies[i]) && (ranged || !front || !Rear(enemies[i])))];
        }
        int round = 0;
        while (round < 80 && party.Any(x => x.Standing) && enemies.Any(Here))
        {
            round++;
            foreach (int id in order)
            {
                if (!party.Any(x => x.Standing) || !enemies.Any(Here)) break;
                if (id < 0)
                {
                    var me = party[-id - 1];
                    if (!me.Standing) continue;
                    me.Body.DefenseBonus = 0;
                    var statuses = me.Body.StatusEffects.AdvanceTurn(me.Body);
                    if (!me.Body.IsAlive || statuses.Any(x => x.SkipsTurn)) { presses++; continue; }
                    int[] reach = Reach(me);
                    BattleSpot Spot(int slot) => new(me.Turn, enemies.Count(Here), Rear(enemies[slot]))
                    { HitBonus = me.Who is null ? stoneHit : 0, DamageBonus = me.Who is null ? stoneDamage : 0, Reachable = reach.Length, MeleeThreat = enemies.Any(y => Here(y) && !y.AttacksFromRange) };
                    var move = plain && me.Who is null && reach.Length > 0 ? new AutoMove(AutoKind.Attack, reach[0], me.Arts.Basics[0]) : PartyRules.Decide(me, party, enemies, reach, Spot);
                    // Yalnız oyuncu da sınıf gücünü kullanır, yoksa karşılaştırma yoldaşların lehine kayar.
                    var power = ClassPowerCatalog.For(me.Body.Class);
                    if (!(plain && me.Who is null) && power is AttackClassPower strike && me.Body.PowerPoints > 0 && reach.Length > 0 && (strike.IsRanged || reach.Contains(move.Target)) && move.Kind == AutoKind.Attack)
                    {
                        me.Body.TrySpendPowerPoint();
                        me.Arts.StrikePower(strike, enemies[move.Target], Spot(move.Target));
                        grudge[enemies[move.Target]] = -id - 1;
                    }
                    else switch (move.Kind)
                    {
                        case AutoKind.Attack: case AutoKind.Technique:
                            if (move.Move!.Technique is { } technique) me.Arts.Use(technique, enemies[move.Target], Spot(move.Target));
                            if (me.Arts.Strike(move.Move, enemies[move.Target], Spot(move.Target)) is { Lost: > 0 }) grudge[enemies[move.Target]] = -id - 1;
                            break;
                        case AutoKind.Power:
                            me.Body.TrySpendPowerPoint();
                            if (power is HealingClassPower heal) party[move.Aid].Body.Heal(dice.Roll(heal.DieSides) + heal.FixedBonus + Math.Max(0, me.Body.PrimaryModifier));
                            else if (power is GuardClassPower guard) me.Body.DefenseBonus = guard.ArmorBonus;
                            break;
                        default: me.Body.DefenseBonus = 2 - me.Body.Injuries.Guard; break;
                    }
                    me.Turn++;
                    presses += me.Who is null ? 3 : 1; // Oyuncu iki pencere ve bir sonuç kartı, kendi bildiğini yapan yoldaş bir kart.
                }
                else
                {
                    var enemy = enemies[id];
                    if (!Here(enemy)) continue;
                    enemy.PrepareTurn(round);
                    int target = PartyRules.Target(enemy, Rear(enemy), party, round, id, grudge[enemy]);
                    var intent = story is null ? enemy.Behavior.Choose(enemy, party[target].Body, round) : new EnemyAction("HİKÂYE SALDIRISI");
                    var (step, _) = EnemyTurns.Begin(enemy, intent);
                    presses++;
                    if (step == EnemyStep.Flees) gone.Add(enemy);
                    if (step != EnemyStep.Strikes) continue;
                    if (story is null) EnemyTurns.Strike(enemy, party[target].Body, intent, combat);
                    else story.EnemyTurn(s, enemy, combat, party[target].Body);
                }
            }
        }
        return (party.Any(x => x.Standing) && !enemies.Any(Here), round, Math.Max(0, start - s.Player.Health), startFriends - party.Skip(1).Sum(x => x.Body.Health), party.Skip(1).Count(x => !x.Body.IsAlive), presses);
    }

    // --boss-sim: bütün hikâye savaşları, aynı tohumlar. Vaelor ve Kharzeth aynı seviye ve donanımla yan yana ölçülür.
    public static IEnumerable<string> BossLines(int samples = 600)
    {
        yield return "donanim,sinif,savas,seviye,yoldas,kazanma,tur,oyuncu_hasari,oyuncu_dustu";
        var rows = new List<(Gear Gear, string Type, Foe Foe, int With)>();
        foreach (var gear in Enum.GetValues<Gear>())
            foreach (string type in new[] { "champion", "hunter", "evocation", "life-cleric", "thief", "devotion-paladin" })
                foreach (var foe in Bosses.SelectMany(x => x.Fatebreaker ? new[] { 4, 6, 8, 10 }.Select(level => x with { Level = level }) : [x]))
                    for (int n = 0; n <= (gear == Gear.Kit ? 2 : 0); n++) rows.Add((gear, type, foe, n));
        foreach (string line in rows.AsParallel().AsOrdered().WithDegreeOfParallelism(Math.Max(1, Environment.ProcessorCount / 2)).Select(x =>
        {
            var r = Measure(x.Type, x.Foe, x.With, samples, x.Gear);
            return FormattableString.Invariant($"{x.Gear},{x.Type},{x.Foe.Name},{x.Foe.Level},{x.With},{r.Wins},{r.Rounds},{r.HeroTaken},{r.HeroDown}");
        })) yield return line;
    }

    public static IEnumerable<string> Lines(int samples = 600)
    {
        yield return "sinif,savas,seviye,yoldas,kazanma,tur,oyuncu_hasari,yoldas_hasari,oyuncu_dustu,dusen_yoldas,basis";
        foreach (string type in new[] { "champion", "hunter", "evocation", "life-cleric" })
            foreach (var foe in Foes)
                for (int n = 0; n <= 2; n++)
                {
                    var r = Measure(type, foe, n, samples);
                    yield return FormattableString.Invariant($"{type},{foe.Name},{foe.Level},{n},{r.Wins},{r.Rounds},{r.HeroTaken},{r.FriendTaken},{r.HeroDown},{r.Fallen},{r.Presses}");
                }
    }
}
