using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --mastery: teknik pencereleri, kilitler, hedef kuralları, karşı hamle, yara cezaları, ustalık sayfası, çanta ve bildirimler.
internal static class MasteryChecks
{
    // Atılan zarları sayar. Pencere açmak ve çizmek zar harcamamalıdır.
    private sealed class ScriptDice : IDiceRoller
    {
        private readonly Queue<int> _next = new([20, 1, 1, 1]); // Önce oyuncunun inisiyatifi.
        public int Rolled { get; private set; }
        public void Push(int[] values) { _next.Clear(); foreach (int x in values) _next.Enqueue(x); }
        public int Roll(int sides) { Rolled++; return Math.Min(sides, _next.Count > 0 ? _next.Dequeue() : 1); }
        public D20Roll RollD20(int bonus = 0) => new(Roll(20), bonus);
    }
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException(reason); }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, Action<string> shot)
    {
        GameSession Start(string weapon, MasteryRank rank, int level = 4)
        {
            var s = fresh();
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            s.Player.RestoreProgression(level, 0, -1);
            s.Player.RestoreState(s.Player.MaxHealth, 60);
            foreach (var w in s.Player.Inventory.Items.OfType<Weapon>().ToArray()) { s.Player.Equipment.Unequip(w); s.Player.Inventory.Remove(w); }
            if (ItemCatalog.StartingWeapons.FirstOrDefault(x => x.AssetId == weapon) is { } blade) { s.Player.Inventory.Add(blade); s.Player.Equipment.Equip(blade, blade.Slot); }
            s.Player.Mastery.Add(WeaponFamilyCatalog.Find(weapon)!, WeaponMastery.Thresholds[(int)rank]);
            var hex = s.Map.Tiles.Values.Where(t => t.Biome == Biome.Forest && !t.IsLocked && !t.IsForcedCombat).OrderBy(t => t.Coordinate.DistanceTo(default)).First().Coordinate;
            s.PlaceAt(hex);
            form.UseSessionForQa(s);
            return s;
        }
        (CombatScreen Screen, ScriptDice Dice) Fight(params string[] enemies)
        {
            var dice = new ScriptDice();
            Check(form.StartLocalBattle(new LocalBattle("camp:99", enemies, "", 100, true, _ => { }), dice), "Savaş açılmadı: " + enemies[0]);
            var screen = (CombatScreen)form.CurrentScreen!;
            screen.SettleNowForQa();
            return (screen, dice);
        }

        // 1) Her ailenin Acemi ve Büyük Usta penceresi. Hedef o aileye uygun gerçek düşmandır.
        var foes = new Dictionary<string, string>
        {
            ["dagger"] = "highway-bandit", ["rapier"] = "corrupted-knight", ["mace"] = "corrupted-knight", ["warhammer"] = "dust-skeleton",
            ["greatsword"] = "wolf", ["light-crossbow"] = "wolf", ["unarmed"] = "tribal-raider"
        };
        foreach (var family in WeaponFamilyCatalog.All)
        foreach (var rank in new[] { MasteryRank.Novice, MasteryRank.Grandmaster })
        {
            Start(family.Id, rank);
            var (page, die) = Fight(foes[family.Id]);
            int rolled = die.Rolled;
            page.TechniquePageForQa($"01-{family.Id}-{(rank == MasteryRank.Novice ? "acemi" : "buyuk-usta")}", shot);
            Check(die.Rolled == rolled, "Önizleme zar harcadı");
            if (rank == MasteryRank.Novice) page.RefusedForQa(0, "Çırak seviyesine");
            page.AttackPageForQa($"02-{family.Id}-saldiri-{(int)rank}", shot, false);
        }

        // 2) Uygun olmayan hedefler. Kapalı düğme tur, zar ve bekleme harcamaz.
        Start("rapier", MasteryRank.Skilled);
        var (fight, dice) = Fight("wolf");
        fight.RefusedForQa(1, "silah taşımıyor");
        fight.TechniquePageForQa("03-kurt-silahsiz", shot);
        Start("unarmed", MasteryRank.Skilled);
        (fight, _) = Fight("stone-golem");
        fight.RefusedForQa(0, "fazla büyük");
        fight.RefusedForQa(1, "silah taşımıyor");
        fight.TechniquePageForQa("03-golem-iri", shot);
        Start("light-crossbow", MasteryRank.Skilled);
        (fight, _) = Fight("nightmare-wraith");
        fight.RefusedForQa(1, "bedeni yok");
        fight.TechniquePageForQa("03-hayalet-bedensiz", shot);
        Start("dagger", MasteryRank.Skilled);
        (fight, _) = Fight("wolf");
        fight.RefusedForQa(1, "açık vermiyor");

        // 3) Ön ve arka saf, ardından iki hedefe Geniş Savuruş. İkinci vuruş ıskadır, tur bir kez ilerler.
        Start("greatsword", MasteryRank.Skilled, 6);
        (fight, dice) = Fight("wolf", "dire-boar", "reed-stalker");
        fight.TechniquePageForQa("04-arka-saf-korunan", shot, 2);
        fight.RefusedForQa(0, "Ön saftaki düşmanı aşmalısın");
        fight.SelectForQa(0);
        fight.TechniquePageForQa("04-on-saf", shot);
        int turn = fight.TurnForQa;
        var first = fight.StrikeForQa(1, dice.Push, [15, 2, 1, 1, 1, 1, 1], "05-savurus-1", shot, finish: false);
        fight.ContinueForQa();
        fight.CaptureNowForQa("05-savurus-2-basladi", shot);
        fight.SettleNowForQa();
        fight.CaptureNowForQa("05-savurus-2-sonuc", shot);
        fight.ContinueForQa();
        fight.SettleNowForQa();
        Check(first.Roll.IsHit && fight.TurnForQa == turn + 1, "Savuruş sırası");
        fight.RefusedForQa(1, "tur bekle");
        fight.TechniquePageForQa("05-savurus-bekleme", shot);

        // 4) Karşı Hamle: ıskalayan yakın düşmana tek karşılık. Sonuç sonrası sıra tek kez ilerler.
        Start("rapier", MasteryRank.Expert);
        (fight, dice) = Fight("highway-bandit");
        fight.StanceForQa(0, dice.Push, [2, 20, 3], "06-karsi-hamle", shot);
        fight.RiposteForQa(20, "06-karsilik", shot);
        // İsabet eden saldırıya karşılık yoktur.
        Start("rapier", MasteryRank.Apprentice);
        (fight, dice) = Fight("highway-bandit");
        turn = fight.TurnForQa;
        fight.StanceForQa(0, dice.Push, [20, 1], "06-karsi-hamle-yenen-darbe", shot);
        fight.SettleNowForQa();
        fight.NoRiposteForQa(turn);

        // Arka saftaki atıcı kaldıysa karşılanacak yakın saldırı yoktur.
        Start("rapier", MasteryRank.Grandmaster);
        (fight, _) = Fight("wolf", "reed-stalker");
        fight.SelectForQa(0);
        fight.TargetForQa.ReceiveDamage(99);
        fight.SelectForQa(1);
        fight.RefusedForQa(0, "Yakından saldıran");

        // 5) Kritik, ıska, etki şeridi, boss direnci.
        Start("rapier", MasteryRank.Skilled);
        (fight, dice) = Fight("corrupted-knight");
        Check(fight.StrikeForQa(1, dice.Push, [15, 1, 1], "07-silahsizlandirma", shot).Effects.Any(x => x is DisarmedEffect), "Silah düşmedi");
        Check(fight.TargetForQa.DamageDie == 4, "Silahsız düşmanın zarı");
        fight.RefusedForQa(1, "tur bekle");
        fight.TechniquePageForQa("07-silahsiz-dusman", shot);
        Start("mace", MasteryRank.Skilled);
        (fight, dice) = Fight("highway-bandit");
        fight.StrikeForQa(1, dice.Push, [14, 1, 1], "08-sersemleten", shot);
        fight.CaptureNowForQa("08-tur-atladi", shot);
        Start("dagger", MasteryRank.Skilled);
        (fight, dice) = Fight("highway-bandit");
        fight.StrikeForQa(0, dice.Push, [14, 1, 1], "09-hizli-kesik", shot);
        fight.TechniquePageForQa("09-gedik-acik", shot);
        Check(fight.StrikeForQa(1, dice.Push, [19, 1, 1], "09-acik-yakala-kritik", shot).Roll.IsCritical, "19 kritik değil");
        Start("warhammer", MasteryRank.Skilled);
        (fight, dice) = Fight("dust-skeleton");
        Check(!fight.StrikeForQa(1, dice.Push, [1, 1], "10-ezici-iska", shot).Roll.IsHit, "Doğal 1 vurdu");
        Start("greatsword", MasteryRank.Skilled);
        (fight, dice) = Fight("highway-bandit");
        fight.StrikeForQa(0, dice.Push, [12, 1, 1], "10-guclu-yarma", shot);
        Start("unarmed", MasteryRank.Skilled);
        (fight, dice) = Fight("tribal-raider");
        fight.StrikeForQa(0, dice.Push, [14, 1, 1], "10-denge-bozma", shot);

        // 6) Nişan, nişanlı atış ve çivileme.
        Start("light-crossbow", MasteryRank.Expert);
        (fight, dice) = Fight("highway-bandit");
        fight.StanceForQa(0, dice.Push, [1], "11-nisan", shot);
        fight.TechniquePageForQa("11-nisan-hazir", shot);
        fight.StrikeForQa(0, dice.Push, [13, 1, 1], "11-hedefli-atis", shot);
        fight.StrikeForQa(1, dice.Push, [15, 1, 1], "11-sabitleyici", shot);

        // 7) Yara cezası ustalıkla aynı anda, bir kez yazılır.
        var s = Start("greatsword", MasteryRank.Grandmaster);
        s.Player.Injuries.Hurt(BodyPart.Arm, true, "Kaya Golemi");
        (fight, _) = Fight("highway-bandit");
        fight.TechniquePageForQa("12-derin-kol", shot);
        fight.AttackPageForQa("12-derin-kol-saldiri", shot, true);
        s = Start("light-crossbow", MasteryRank.Grandmaster);
        s.Player.Injuries.Hurt(BodyPart.Eye, false, "Çöl Akrebi");
        (fight, _) = Fight("shadow-cultist");
        fight.TechniquePageForQa("12-goz", shot);

        // 8) Seviye atlama zafer penceresinde yazar. Savaş bitmeden puan geçmez.
        s = Start("rapier", MasteryRank.Skilled);
        s.Player.Mastery.Restore([("rapier", WeaponMastery.Thresholds[2] - 1)]);
        (fight, dice) = Fight("wolf");
        fight.TargetForQa.ReceiveDamage(fight.TargetForQa.Health - 1);
        Check(s.Player.Mastery.Points(WeaponFamilyCatalog.Rapier) == WeaponMastery.Thresholds[2] - 1, "Puan savaş bitmeden geçti");
        fight.FinishBlowForQa(dice.Push, [15, 5]);
        Check(fight.VictoryForQa && s.Player.Mastery.Rank(WeaponFamilyCatalog.Rapier) == MasteryRank.Skilled, "Seviye atlanmadı");
        fight.CaptureNowForQa("13-seviye-atladi", shot);

        // 9) İlk Vaelor karşılaşması: karşılık hazırken de Kaderin Hükmü iner, karşılık çıkmaz.
        s = Start("rapier", MasteryRank.Grandmaster, 6);
        form.ShowStory(StoryCatalog.Find("vaelor-first-fight")!);
        fight = (CombatScreen)form.CurrentScreen!;
        fight.SettleNowForQa();
        fight.FateForQaAfterDefend();
        Check(fight.FateForQa && !s.Player.IsAlive && s.Story.ScriptedDefeatPlayed, "Kaderin Hükmü engellendi");
        fight.CaptureNowForQa("14-kaderin-hukmu", shot);

        // Bütün aileler ve gruplar gerçek düğmelerle, rastgele seçimlerle savaş bitene dek oynanır.
        var all = form.Enemies.Enemies.Select(x => x.Id).Distinct().ToArray();
        int wins = 0;
        var seen = new HashSet<string>();
        for (int seed = 0; seed < 140; seed++)
        {
            var random = new Random(seed);
            var family = WeaponFamilyCatalog.All[seed % 7];
            s = Start(family.Id, (MasteryRank)(1 + seed / 7 % 4), 9);
            if (seed % 5 == 0) s.Player.Injuries.Hurt((BodyPart)(seed / 5 % 4), seed % 2 == 0, "Denetim");
            int points = s.Player.Mastery.Points(family);
            var battle = new LocalBattle("camp:99", Enumerable.Range(0, 1 + seed % 3).Select(_ => all[random.Next(all.Length)]).ToArray(), "", 100, true, _ => { });
            Check(form.StartLocalBattle(battle, new DiceRoller(random)), "Rastgele savaş açılmadı");
            string end;
            try { end = ((CombatScreen)form.CurrentScreen!).PlayOutForQa(random); }
            catch (Exception ex) { throw new InvalidOperationException($"Tohum {seed}, {family.Id}, {string.Join("+", battle.Enemies)}", ex); }
            int gained = s.Player.Mastery.Points(family) - points;
            foreach (string id in end[(end.IndexOf(':') + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries)) seen.Add(id);
            if (end.StartsWith("ölüm")) { Check(gained == 0, "Ölüm puan verdi"); continue; }
            wins++;
            Check(gained <= battle.Enemies.Length * 6 + BattlePractice.VictoryPoints, "Savaş sınırı aşıldı");
        }
        Check(wins > 40 && seen.Count == 14, $"Rastgele oyun: {wins} zafer, {seen.Count}/14 teknik");

        // 10) Ustalık sayfası ve çanta, iki yazı tipinde.
        foreach (bool reading in new[] { false, true })
        {
            UiTheme.ReadingMode = reading;
            string tag = reading ? "-okuma" : "";
            foreach (var family in WeaponFamilyCatalog.All)
            {
                s = Start(family.Id, reading ? MasteryRank.Grandmaster : MasteryRank.Skilled);
                s.Player.Mastery.Add(WeaponFamilyCatalog.Dagger, 13); s.Player.Mastery.Add(WeaponFamilyCatalog.Mace, 95); s.Player.Mastery.Add(WeaponFamilyCatalog.Crossbow, 160);
                s.Player.Injuries.Hurt(BodyPart.Arm, true, "Kaya Golemi"); s.Player.Injuries.Hurt(BodyPart.Eye, false, "Çöl Akrebi");
                form.ShowCharacterRecord();
                ((CharacterRecordScreen)form.CurrentScreen!).ShowMastery(family);
                shot($"20-ustalik-{family.Id}{tag}");
                if (family == WeaponFamilyCatalog.Unarmed) continue;
                var worn = ItemCatalog.StartingWeapons.First(x => x.AssetId == family.Id);
                var rare = new Weapon(worn.AssetId, LootGenerator.RarityName(worn.Name, ItemRarity.Rare), 90, 4, worn.DamageDie, rarity: ItemRarity.Rare, enhancementBonus: 2);
                s.Player.Inventory.Add(rare);
                form.ShowInventory();
                ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(rare);
                shot($"21-canta-{family.Id}{tag}");
            }
            s = Start("greatsword", MasteryRank.Novice);
            form.ShowCharacterRecord();
            shot("22-karakter" + tag);
            ((CharacterRecordScreen)form.CurrentScreen!).ShowMastery();
            shot("22-ustalik-acemi" + tag);
            Start("warhammer", MasteryRank.Skilled);
            (fight, _) = Fight("ancient-bark-brute");
            fight.TechniquePageForQa("23-uzun-ad" + tag, shot);
            fight.AttackPageForQa("23-uzun-ad-saldiri" + tag, shot, false);
        }
        UiTheme.ReadingMode = false;
    }
}
