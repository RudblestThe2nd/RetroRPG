using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    // Aşama 09 ile 10 ayrı yapıldı. Burada ikisi aynı oyunda, aynı gecede ve aynı kayıtta denenir.
    private static void TogetherTests()
    {
        static GameSession Reload(GameSession s) => GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        static GameSession Start(string god, params string[] with)
        {
            var s = PrologueDoneSession();
            s.Story.Flags["archive:source"] = "archive";
            s.Story.Quest(StoryCatalog.MainOne).Complete();
            foreach (string id in with) Assert(s.Companions.JoinForTest(id), id + " katılamadı.");
            if (god == "") return s;
            s.Story.SetFlag("dragon:kharzeth:free");
            s.Story.SetFlag("dragon:seralyth:child");
            if (god == "aharon") s.Story.SetFlag("waystone:sun:mode", "share");
            var deed = Faith.Stories(s, god).First(x => x.For(god)!.Good);
            Assert(Faith.Swear(s, god, deed.Id), god + " sözü verilemedi.");
            return s;
        }

        Run("Birlikte: söz, kutsama ve yoldaş aynı kayıttan döner", () =>
        {
            var s = Start("tharok", "edda", "yurien");
            s.Companions.Find("edda").Body.ReceiveDamage(4);
            int hit = s.Player.AttackBonus, health = s.Companions.Find("edda").Body.Health;
            var loaded = Reload(s);
            Assert(Faith.Current(loaded) == "tharok" && loaded.Player.AttackBonus == hit && Companions.Active(loaded).Count == 2 && loaded.Companions.Find("edda").Body.Health == health, "Kayıtta biri kayboldu.");
            // Kutsama söz verenindir, yanındakine geçmez.
            var plain = Start("", "edda", "yurien");
            Assert(hit == plain.Player.AttackBonus + 1 && s.Companions.Find("edda").Body.AttackBonus == plain.Companions.Find("edda").Body.AttackBonus, "Kutsama yanlış kişiye işledi.");
        });

        Run("Birlikte: nöbet yoldaştayken de düş bir kez gelir, herkes bir kez dinlenir", () =>
        {
            var s = Start("tharok", "edda", "yurien");
            while (s.Hour != 21) s.AdvanceHours(1);
            s.PlaceAt(new HexCoordinate(-2, 1));
            Faith.Offer(s);
            foreach (int seed in Enumerable.Range(0, 900))
            {
                s.Flags["social:seed"] = seed.ToString();
                if (s.Camp.PickForTest("sleep") == "") break;
            }
            s.Player.ReceiveDamage(5);
            foreach (var c in s.Companions.Party) c.Body.ReceiveDamage(10);
            var watcher = s.Companions.Find("yurien");
            int hurt = watcher.Body.Health, hour = s.TotalHours, length = s.Camp.Length("sleep");
            s.Companions.Watcher = watcher;
            s.Camp.Sleep("sleep");
            Assert(Faith.Dreaming(s) is { } dream && s.TotalHours == hour + length && s.Player.Health == s.Player.MaxHealth, "Düş gelmedi ya da uyku değişti.");
            Assert(watcher.Body.Health == hurt + 5 && s.Companions.Find("edda").Body.Health == s.Companions.Find("edda").Body.MaxHealth, "Yoldaşlar yanlış dinlendi.");
            s = Reload(s);
            Assert(Faith.Dreaming(s) is not null, "Düş kayıtta kayboldu.");
            Faith.Answer(s, Faith.Dreaming(s)!.Choices[0].Id);
            Assert(Faith.Dreaming(s) is null && s.TotalHours == hour + length && s.Companions.Find("yurien").Body.Health == hurt + 5, "Düş ikinci bir dinlenme getirdi.");
        });

        Run("Birlikte: aynı inançtan yoldaş tapınakta yalnız yanındayken anılır", () =>
        {
            foreach (var (god, id, name) in new[] { ("tharok", "edda", "Edda"), ("nymera", "yurien", "Yurien") })
            {
                var s = Start("", id);
                Assert(s.Companions.Find(id).Faith == god && Faith.Talks(s, god, false).Any(x => x.Contains(name)), name + " anılmadı.");
                s.Companions.Bench(s.Companions.Find(id));
                Assert(!Faith.Talks(s, god, false).Any(x => x.Contains(name)), name + " kamptayken tapınakta görüldü.");
                Assert(!Faith.Talks(Start(""), god, false).Any(x => x.Contains(name)), "Tanışılmayan kişi anıldı.");
            }
        });

        Run("Birlikte: kutsama ve yoldaş zorunlu yenilgiyi, finalleri değiştirmez", () =>
        {
            foreach (string god in new[] { "tharok", "" })
            {
                var s = Start(god, "edda", "yurien");
                var first = (CombatStoryEvent)StoryCatalog.Find("vaelor-first-fight")!;
                var strike = first.EnemyTurn(s, first.CreateEnemy(s), new CombatService(new FixedDiceRoller()), s.Companions.Find("edda").Body);
                Assert(strike.Kind == EnemyTurnKind.ScriptedDefeat && s.Player.Health == 0, "Hüküm atlatıldı.");
            }
            var both = Start("tharok", "edda", "yurien");
            var none = Start("");
            Assert(EndingRules.Available(both.Story).SequenceEqual(EndingRules.Available(none.Story)), "Final koşulları değişti.");
            Assert(Faith.Epilogue(both) != "" && Faith.Epilogue(none) == "", "İnanç sonu yanlış.");
        });

        Run("Birlikte: aynı hırsızlık sözü ve güveni yalnız bir kez bozar", () =>
        {
            var s = Start("aharon", "edda", "yurien");
            s.PlaceAt(StoryCatalog.Greenford);
            int Trust(string id) => s.Companions.Find(id).Trust;
            int edda = Trust("edda"), yurien = Trust("yurien"), broken = Faith.Broke(s, "aharon");
            // Oyuncunun penceresinde yazan bedel, sonra olanın aynısı.
            var told = Conscience.Against(s, Conscience.Crime("purse"));
            Assert(told.Length == 2 && Trust("edda") == edda && Faith.Vow(s) is not null, "Uyarı okumak bir şeyi değiştirdi.");
            var plan = s.Justice.PlanPurse("ciftci");
            Conscience.Insist(s, Conscience.Crime("purse"));
            Conscience.Witnessed(s, s.Justice.Commit(plan, new FixedDiceRoller(20)).CaseId);
            s.AdvanceHours(1);
            void Settled(string when)
            {
                Assert(Trust("edda") == edda - told.Single(x => x.Who.Id == "edda").Cost && Trust("yurien") == yurien - told.Single(x => x.Who.Id == "yurien").Cost, when + ": güven iki kez düştü ya da hiç düşmedi.");
                Assert(Faith.Broke(s, "aharon") == broken + 1 && Faith.Owes(s, "aharon") && Faith.Vow(s) is null, when + ": söz bir kez bozulmadı.");
                Assert(s.Justice.Cases.Count(x => !x.Innocent) == 1, when + ": olay sayısı değişti.");
            }
            Settled("İlk saat");
            s = Reload(s);
            Settled("Yükleme");
            s.AdvanceHours(24 * 6);
            Conscience.Hear(s);
            Settled("Haber yayılınca");
            s = Reload(s);
            s.AdvanceHours(24);
            Settled("İkinci yükleme");
        });

        Run("Birlikte: beğenilen hikâye seçimi bir kez güven, bir kez ödül getirir", () =>
        {
            var s = Start("vaelith", "edda", "yurien");
            foreach (string key in Conscience.Keys)
            {
                var story = StoryCatalog.Find(key.Split('/')[0]);
                var choice = story?.Choices.FirstOrDefault(x => x.Id == key.Split('/')[1]);
                Assert(choice is not null, "Oyunda olmayan seçim: " + key);
                var run = Reload(s);
                foreach (var c in run.Companions.Party) c.SetTrustForQa(50);
                var against = Conscience.Against(run, key);
                Conscience.Insist(run, key);
                Conscience.Comment(run, key, new StoryOutcome(true, "", [], null));
                int[] once = [.. run.Companions.All.Select(x => x.Trust)];
                Assert(run.Companions.All.Any(x => x.Trust != 50), key + " kimseyi etkilemedi.");
                foreach (var x in against) Assert(run.Companions.Find(x.Who.Id).Trust == 50 - x.Cost, key + ": yazan bedel ile olan ayrı.");
                run = Reload(run);
                Conscience.Insist(run, key);
                Conscience.Comment(run, key, new StoryOutcome(true, "", [], null));
                Assert(run.Companions.All.Select(x => x.Trust).SequenceEqual(once), key + " iki kez işledi.");
            }
        });

        Run("Birlikte: son savaş az canla ya da yüklenen kayıtla kilitlenmez", () =>
        {
            var s = FinalFightSession();
            foreach (string id in new[] { "edda", "yurien" }) s.Companions.JoinForTest(id);
            var fight = StoryDirector.ResumeEvent(s)!;
            Assert(fight is CombatStoryEvent { Id: "vaelor-final-fight", FleeAllowed: false, EntersRested: true }, "Son savaş tam güçle başlamıyor.");
            for (int attempt = 0; attempt < 3; attempt++)
            {
                s.Player.RestoreState(1, s.Player.Gold);
                s.Player.Injuries.Hurt(BodyPart.Leg, true, "deneme");
                while (s.Player.TrySpendPowerPoint()) { }
                foreach (var c in s.Companions.Party) c.Body.ReceiveDamage(500);
                s = Reload(s);
                StoryDirector.Begin(s, StoryDirector.ResumeEvent(s)!);
                Assert(s.Player.Health == s.Player.MaxHealth && !s.Player.Injuries.Any && s.Player.PowerPoints == s.Player.MaxPowerPoints, "Oyuncu toparlanmadı.");
                Assert(s.Companions.Party.Count == 2 && s.Companions.Party.All(x => x.Body.Health == x.Body.MaxHealth), "Yoldaşlar toparlanmadı ya da çoğaldı.");
            }
            // Kaçışı olmayan başka kazanılabilir savaş yoktur. Olursa o da tam güçle başlamalı.
            foreach (var battle in StoryCatalog.All.OfType<CombatStoryEvent>().Where(x => !x.FleeAllowed && x.FateStrikeEventId is null))
                Assert(battle.EntersRested, battle.Id + " oyuncuyu kilitleyebilir.");
        });
    }
}
