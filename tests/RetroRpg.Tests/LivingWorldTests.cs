using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;
using System.Text.Json;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private const string Fish = "living-unsalted-fish", Caravan = "living-salt-caravan-late", Dispute = "living-vapor-ledger-dispute";
    private static LivingCatalog Pilot()
    {
        using var r = new StreamReader(typeof(Program).Assembly.GetManifestResourceStream("LivingPilot.json")!);
        return new LivingCatalog([r.ReadToEnd()]);
    }
    private static GameSession Local(GameSession? old = null)
    {
        var s = old == null ? PrologueDoneSession() : GameSession.FromSaveData(JsonRoundTrip(old.ToSaveData()));
        s.UseLivingCatalog(Pilot());
        s.Living.Tick();
        return s;
    }
    private static LocalTopic Talk(GameSession s, string town, string choice, int roll = 1, string id = Fish, bool confirm = false)
    {
        string npc = town + "-yerli";
        var w = s.Living;
        var topic = w.Topics(town, npc).Single(x => x.Id == id);
        return w.Choose(topic, town, npc, choice, new FixedDiceRoller(roll), confirm);
    }

    private static void AcceptFish(GameSession s)
    {
        s.AdvanceHours(72);
        var next = Talk(s, "reeds", "ask");
        s.Living.Choose(next, "reeds", "reeds-yerli", "help", new FixedDiceRoller(20));
        Assert(s.Living.Status(Fish) == "active", "Görev kabul edilmedi");
    }

    private static void TestLivingQuest()
    {
        var s = Local();
        s.Player.Gold = 0;
        AcceptFish(s);
        Talk(s, "reeds", "smoke-fish");
        Talk(s, "reeds", "find-caravan");
        Talk(s, "salt", "split-load");
        var w = s.Living;
        var topic = w.Topics("salt", "salt-yerli").Single(x => x.Id == Fish);
        Assert(w.Choices(topic, "salt", "salt-yerli").Count(x => x.Reason == "") == 1, "Bedel ve başarısızlık");
        Talk(s, "salt", "carry-sack");
        s = Local(s);
        Assert(s.Living.Journal().Single(x => x.Id == Fish).Text.Contains("Yarım tuz"), "Çuval kayboldu");
        Talk(s, "reeds", "hand-over");
        s = Local(s);
        Assert(s.Living.Outcome(Fish) == "half-salted" && !s.Flags.ContainsKey("living:item:living-item-salt-sack")
            && s.Living.Relation("reeds-yerli", "closeness") == 8, "Teslim sonucu");
        s.AdvanceHours(1100);
        Assert(s.Living.Status(Fish) == "completed" && s.Living.Relation("reeds-yerli", "closeness") == 8, "Tekrar ödülü");
    }

    private static void TestLivingTime()
    {
        var s = Local();
        s.AdvanceHours(216);
        Assert(s.Living.Status(Fish) == "offered" && s.Living.Remaining(Fish) == 120, "Teklif sınırı");
        s.AdvanceHours(1);
        Assert(s.Living.Status(Fish) == "missed", "Geç teklif");
        s.AdvanceHours(119);
        Assert(s.Living.Status(Caravan) == "cooldown" && s.Living.Relation("reeds-yerli", "trust") == 0, "Kabul edilmemiş ceza");
        s.AdvanceHours(792);
        Assert(s.Living.Status(Fish) == "offered", "İkinci sefer");
        s = Local();
        AcceptFish(s);
        s.AdvanceHours(264);
        Assert(s.Living.Outcome(Fish) == "expired" && s.Living.Relation("reeds-yerli", "trust") == -5, "Süre sonu");
        s = Local();
        AcceptFish(s);
        Talk(s, "reeds", "smoke-fish", 20);
        Assert(s.Living.Status(Caravan) == "retired", "Tütsü ocağı");
    }

    private static void TestLivingMarket()
    {
        var s = Local();
        s.Player.Gold = 100;
        var shop = new ShopService();
        var offer = ShopCatalog.Market.Single(x => x.Id == "ration");
        var w = s.Living;
        const string place = "reed-delta";
        AcceptFish(s);
        Assert(w.Stock(place, "ration") == 2 && w.Price(place, LocationService.Market, offer) == 5, "Kıtlık");
        Assert(w.Purchase(shop, place, LocationService.Market, offer, out _) && s.Player.Gold == 95 && w.Stock(place, "ration") == 1, "Satın alma");
        s.AdvanceHours(24);
        Assert(w.Stock(place, "ration") == 2, "Yenilenme");
        Talk(s, "reeds", "find-caravan");
        Talk(s, "salt", "pay-guide");
        Assert(w.Reputation("reeds") == 10 && s.Player.Gold == 87 && w.Price(place, LocationService.Market, offer) == 3, "İndirim");
        s.AdvanceHours(240);
        Assert(w.Price(place, LocationService.Market, offer) == 4, "İndirim süresi");
    }

    private static void TestLivingSecret()
    {
        foreach (bool letter in new[] { true, false })
        {
            var s = Local();
            s.Story.SetFlag("npc:aqueduct-yerli:memory:armut-sirri");
            s.AdvanceHours(144);
            s.Living.Tick("salt");
            if (letter)
            {
                Talk(s, "aqueduct", "ask-dorna", 20, Dispute);
                s.AdvanceHours(36);
                s = Local(s);
                Assert(s.News.Known("news-buhar-secret", "salt-yerli") == null, "Erken mektup");
                s.AdvanceHours(1);
            }
            else
            {
                bool blocked = false;
                try { Talk(s, "salt", "tell-mahur", 1, Dispute); }
                catch (InvalidOperationException) { blocked = true; }
                Assert(blocked, "Onaysız sır");
                Talk(s, "salt", "tell-mahur", 1, Dispute, true);
            }
            s = Local(s);
            Assert(s.News.Known("news-buhar-secret", "salt-yerli")?.Source == (letter ? "aqueduct-yerli" : "player") &&
                s.Living.Relation("aqueduct-yerli", "trust") == (letter ? 0 : -25), "Sır sonucu");
        }
    }

    private static void TestLivingProduction()
    {
        const string ledger = "living-vapor-ledger";
        Assert(LivingCatalog.Default.Quests.ContainsKey(ledger), "Üretim verisi gömülmedi");
        foreach (bool redeem in new[] { true, false })
        {
            var s = PrologueDoneSession();
            s.Story.SetFlag("npc:aqueduct-yerli:memory:armut-sirri");
            s.AdvanceHours(144);
            var w = s.Living;
            var detail = Talk(s, "salt", "ask", 1, ledger);
            w.Choose(detail, "salt", "salt-yerli", "accept", new FixedDiceRoller(1));
            Assert(w.Status(Dispute) == "inQuest", "Göreve geçiş");
            if (redeem)
            {
                w.Abandon(ledger);
                s.AdvanceHours(72);
                s.Player.Gold = 10;
                Talk(s, "salt", "leave", 1, ledger);
                Talk(s, "salt", "redeem", 1, ledger);
                Assert(s.Player.Gold == 0 && !w.Topics("salt", "salt-yerli").Any(t => t.Id == ledger), "Telafi");
                continue;
            }
            Talk(s, "salt", "go-now", 1, ledger);
            Talk(s, "aqueduct", "already-know", 1, ledger);
            Talk(s, "aqueduct", "return-truth", 1, ledger);
            var current = w.Topics("salt", "salt-yerli").Single(t => t.Id == ledger);
            Assert(w.Choices(current, "salt", "salt-yerli").Single(x => x.Id == "say-it").Warning != "", "Uyarı yok");
            Talk(s, "salt", "say-it", 1, ledger, true);
            Assert(w.Status(Dispute) == "resolved" && s.News.Known("news-buhar-secret", "salt-yerli")?.Source == "player", "Sır ulaşmadı");
            var news = s.News.Topics("salt-yerli").Single(x => x.Item.Id == "news-buhar-secret");
            Assert(news.Responses.Length == 4 && news.Responses != news.Item.PlayerResponses, "Vashar yanıtları");
        }
    }

    private static void RealCaravan()
    {
        var s = PrologueDoneSession();
        s.Flags["social:seed"] = "425";
        s.Living.Tick();
        for (int i = 0; i < 60 && s.Living.Status(Caravan) == "idle"; i++) s.AdvanceHours(12);
        Assert(s.Living.Status(Caravan) == "active" && s.Day >= 4, "Kervan takvimi");
        s.AdvanceHours(72);
        var detail = Talk(s, "reeds", "ask");
        s.Living.Choose(detail, "reeds", "reeds-yerli", "accept", new FixedDiceRoller(1));
        Talk(s, "reeds", "find-caravan");
        Assert(s.Living.Destination(Fish) == WorldLocationCatalog.SaltRoad, "Kervan hedefi yanlış");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        s.AdvanceHours(42);
        Talk(s, "salt", "split-load", 20);
        Assert(s.Living.Outcome(Fish) == "salted" && s.Living.Outcome(Caravan) == "delivered" &&
            s.Living.Reputation("reeds") == 10 && s.Flags.ContainsKey("social:event:living-news-salt-arrived"), "Teslim etkileri eksik");
        Assert(s.Living.JournalQuests().Single(q => q.Id == Fish).Note != null, "Teslim sonucu günlükte yok");
    }

    private static void RealLetter()
    {
        const string ledger = "living-vapor-ledger";
        var s = PrologueDoneSession();
        s.AdvanceHours(144);
        var detail = Talk(s, "salt", "ask", 1, ledger);
        s.Living.Choose(detail, "salt", "salt-yerli", "accept", new FixedDiceRoller(1));
        Talk(s, "salt", "go-now", 1, ledger);
        Talk(s, "aqueduct", "ask-dorna", 20, ledger);
        Talk(s, "aqueduct", "open-share", 20, ledger);
        s.AdvanceHours(36);
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(s.News.Known("news-buhar-secret", "salt-yerli") == null, "Haber erken");
        s.AdvanceHours(1);
        Assert(s.News.Known("news-buhar-secret", "salt-yerli")?.Source == "aqueduct-yerli" &&
            s.Living.Relation("aqueduct-yerli", "trust") == 12, "Dorna kendi söyledi");
    }

    private static void RealBorga()
    {
        var s = PrologueDoneSession();
        s.Story.SetFlag("npc:frost-yerli:memory:deftere-dogru");
        Assert(NewsCatalog.Events["news-borga-bard"].Trigger.All.Any(c => c.Key == "npc:frost-yerli:memory:deftere-dogru" && !c.Matches(s)), "Defter düzeltmesi algılanmadı");
    }

    private static void LocalCombatTest()
    {
        var catalog = RetroRpg.Core.Characters.EnemyCatalog.Load("Content/definitions/enemies-v1.json");
        var enemy = catalog.Enemies.First(x => x.Tier == "elite");
        foreach (bool victory in new[] { true, false })
        {
            var s = PrologueDoneSession();
            string json = """
            {"schemaVersion":1,"quests":[{"id":"test","size":"side","title":"Köprü","firstStageId":"go",
              "start":{"when":[],"discovery":[{"via":"place","placeId":"reeds"}]},"abandonOutcomeId":"lost",
              "stages":[{"id":"go","placeId":"reeds","options":[{"id":"fight","label":"Savaş","combat":{
              "enemyIds":[],"bossId":"BOSS","fleeAllowed":true,"weakenedBy":[{"when":[],"healthPercent":80}]},
              "success":{"outcomeId":"won"},"failure":{"outcomeId":"lost"}}]}],
              "outcomes":[{"id":"won","result":"success","effects":[{"id":"loot","type":"changeGold","amount":20}]},
              {"id":"lost","result":"failure","effects":[]}]}]}
            """.Replace("BOSS", enemy.Id);
            s.UseLivingCatalog(new([json]));
            var w = s.Living;
            int gold = s.Player.Gold;
            var dice = new FixedDiceRoller(1);
            w.Choose(w.Topics("reeds", "").Single(), "reeds", "", "accept", dice);
            LocalBattle? pending = null;
            w.Choose(w.Topics("reeds", "").Single(), "reeds", "", "fight", dice, false, x => { pending = x; return true; });
            var boss = w.CreateEnemy(pending!, enemy.Id, enemy);
            Assert(boss.Health == boss.MaxHealth * 40 / 100 && pending!.FleeAllowed, "Zayıflatma sınırı");
            if (victory) s.Player.Gold += w.BattleGold("test", 20);
            pending!.Resolve(victory);
            pending.Resolve(!victory);
            Assert(w.Outcome("test") == (victory ? "won" : "lost") && s.Player.Gold == gold + (victory ? 25 : 0), "Savaş sonucu iki kez uygulandı");
        }
    }

    private static void LivingDelays()
    {
        var s = PrologueDoneSession();
        s.UseLivingCatalog(new(["""
        {"schemaVersion":1,"events":[{"id":"test","start":{"when":[{"kind":"always"}],"chancePercentPerDay":100},
         "stages":[{"id":"one","afterHours":0,"effects":[{"type":"scheduleEffects","id":"wait","afterHours":3,
         "cancelWhen":[{"kind":"sessionFlag","key":"cancel"}],
         "effects":[{"type":"setLivingFlag","id":"result","key":"living:wrong","value":"1"}]}]}],
         "endings":[{"cause":"time","id":"done","afterHours":5,"effects":[]}]}]}
        """]));
        s.AdvanceHours(2);
        s.Flags["cancel"] = "1";
        s.AdvanceHours(10);
        Assert(!s.Flags.ContainsKey("living:wrong") && s.Living.Status("test") == "retired", "İptal saati");
    }

    private static void TestLivingBosses()
    {
        var s = PrologueDoneSession();
        var catalog = RetroRpg.Core.Characters.EnemyCatalog.Load("Content/definitions/enemies-v1.json");
        foreach (var id in new[] { "living-enemy-halvard-grehn", "living-enemy-blood-orchid" })
        {
            var def = s.Living.ResolveEnemy(catalog, id) ?? throw new Exception(id);
            foreach (var pose in new[] { "idle", "attack" })
                Assert(File.Exists(catalog.SpritePath(def, pose)), id + " " + pose);
            var boss = s.Living.CreateEnemy(new LocalBattle("test", [id], id, 100, true, _ => { }), id, def);
            if (id.EndsWith("orchid"))
            {
                Assert(!boss.CanEscapeAt(1) && !boss.CanEscapeAt(2) && boss.CanEscapeAt(3), "Orkide kaçış süresi");
                continue;
            }
            boss.PrepareTurn(2);
            Assert(!boss.ShieldRaised, "Erken kalkan");
            boss.PrepareTurn(3);
            var combat = new CombatService(new FixedDiceRoller(1, 20, 4, 20, 4));
            combat.Attack(s.Player, boss, 0, 6);
            Assert(boss.ShieldRaised, "Iskada kalkan kalktı");
            Assert(combat.Attack(s.Player, boss, 0, 6, -99).Damage?.Total == 4, "Kalkanlı kritik");
            boss.PrepareTurn(3);
            Assert(combat.Attack(s.Player, boss, 0, 6, -99).Damage?.Total == 8, "Kalkan tekrarlandı");
        }
    }

    private static void TestLivingKnowledge()
    {
        var s = PrologueDoneSession();
        s.AdvanceHours(14);
        const string news = "news-emine-water";
        Assert(!s.Living.PlayerKnows(news), "Dinlenmeyen haber biliniyor");
        s.Living.Heard(news);
        foreach (var id in new[] { "torch", "lockpicks" })
            s.Player.Inventory.Add(ShopCatalog.Market.Single(x => x.Id == id).CreateItem());
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(s.Living.PlayerKnows(news), "Haber unutuldu");
        foreach (var itemId in new[] { "torch", "lockpicks" })
            Assert(s.Living.Test(JsonSerializer.SerializeToElement(new { kind = "playerItem", itemId, min = 1 })), itemId);
    }

    private static void TestSettlementState()
    {
        var s = PrologueDoneSession();
        var towns = LivingCatalog.Default.Towns.Keys;
        Assert(towns.Count == 18, "Yerleşim sayısı");
        foreach (var town in towns)
            Assert(s.Living.Settlement(town).Bounded() == s.Living.Settlement(town),town);
        Assert(new SettlementState(102,-1,50,45).Bounded() == new SettlementState(100,0,50,45),"Sınır");
        var start = s.Living.Settlement("greenford");
        var far = s.Living.Settlement("port");
        const string prefix = "living:living-upper-road-families:";
        s.Flags[prefix+"outcome"]="fallow-settled";
        s.Flags[prefix+"finished"]=s.TotalHours.ToString();
        Assert(s.Living.Settlement("port") == far,"Başka yerleşim değişti");
        var expected = start.Plus(new(3,0,8,5)).Bounded();
        Assert(s.Living.Settlement("greenford")==expected,"Yerleşim sonucu");
        s = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        Assert(s.Living.Settlement("greenford")==expected,"Çifte puan");
        var stages = new HashSet<string>();
        foreach (var day in new[] {0,3,7,14,21})
        {
            s.Flags[prefix+"finished"]=(s.TotalHours-day*24).ToString();
            Assert(stages.Add(s.Living.SettlementScene("greenford")), "Aynı aşama");
        }
        s.Flags[prefix+"outcome"]="oven-row";
        Assert(s.Living.Settlement("greenford")==start.Plus(new(4,0,6,3)).Bounded(),"Fırın dalı");
        Assert(s.Living.SettlementScene("greenford").Contains("fırın"),"Ortak bayrak karıştı");
        Assert(s.Living.Layer("greenford")==VillageLayer.Bakery,"Fırın katmanı");
        s.Flags[prefix+"outcome"]="wagons-ready";
        Assert(s.Living.Layer("greenford")==VillageLayer.Departures,"Arabalar");
        s.Flags[prefix+"outcome"]="on-the-list";
        Assert(s.Living.Layer("greenford")==VillageLayer.Waiting,"İskân listesi");
        var wait = GameSession.FromSaveData(JsonRoundTrip(s.ToSaveData()));
        const string arrivals = "living:living-upper-road-arrivals:";
        wait.Flags[arrivals+"status"]="active";
        wait.Flags[arrivals+"start"]=(wait.TotalHours-719).ToString();
        wait.AdvanceHours(1);
        Assert(wait.Living.Outcome("living-upper-road-arrivals")=="scattered" &&
            wait.Living.Layer("greenford")==VillageLayer.Unchanged,"Dağılan ailelerin arabaları kaldı");
        var bakery=PrologueDoneSession();
        bakery.Flags[prefix+"status"]="active";
        bakery.Flags[prefix+"stage"]="choice";
        bakery.Flags["living:clue:second-oven"]="1";
        bool CanBuild() => bakery.Living.Choices(new LocalTopic("living-upper-road-families","",""),"greenford","")
            .Any(c=>c.Id=="oven-street");
        Assert(CanBuild(),"Açık fırın seçilemiyor");
        bakery.Story.Quest(RetroRpg.Core.Story.FlourCartQuest.Key).Complete();
        Assert(!CanBuild(),"Kapalı fırın seçilebiliyor");
        s.Flags[prefix+"outcome"]="fallow-settled";
        s.Flags[prefix+"finished"]=(s.TotalHours-71).ToString();
        Assert(s.Living.Layer("greenford")==VillageLayer.Camp,"Erken temel");
        s.AdvanceHours(1);
        Assert(s.Living.Layer("greenford")==VillageLayer.Foundations,"Üç günlük temel");
        Assert(s.Living.Layer("port")==VillageLayer.Unchanged,"Başka bölgeye taşan katman");
    }

    private static void TestLivingSchema()
    {
        var s = Local();
        s.AdvanceHours(10);
        var night = JsonSerializer.Deserialize<JsonElement>("""{"kind":"hourRange","from":22,"to":5}""");
        Assert(s.Living.Test(night), "Gece aralığı");
        s.AdvanceHours(7);
        Assert(!s.Living.Test(night), "Aralık sonu");
        try { _ = new LivingCatalog(["""{"schemaVersion":1,"effects":[{"type":"unknown"}]}"""]); }
        catch (InvalidDataException) { return; }
        throw new InvalidOperationException("Bilinmeyen sonuç kabul edildi");
    }
}
