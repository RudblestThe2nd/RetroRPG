using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --camp: on biyomda ateşsiz ve ateşli kamp, yemek, ateş başı, altı gece olayı ve gerçek bir baskın savaşı. Kayıtlar QA klasörüne gider.
internal static class CampChecks
{
    private static void Check(bool ok,string reason) { if(!ok)throw new InvalidOperationException(reason); }

    // Yol üstünde, yerleşimsiz bir alan. Mor bölgede böyle bir yol noktası yoksa biyomun ilk boş alanı kullanılır.
    private static HexCoordinate Wild(GameSession s,Biome biome)
    {
        var free=s.Map.Tiles.Values.Where(t=>t.Biome==biome && !t.IsForcedCombat && !t.IsPermanentObstacle && !t.HasQuest && t.Region==null &&
            WorldLocationCatalog.FindAt(t)==null && !FrontierRegion.IsOpenWater(t.Coordinate) && StoryDirector.EventOnSearch(s,t.Coordinate)==null)
            .OrderBy(t=>t.Coordinate.Q).ThenBy(t=>t.Coordinate.R).Select(t=>t.Coordinate).ToArray();
        return free.Where(hex=>RoadNetwork.World.Area(RoadNetwork.World.Resolve(null,hex,s.Map),s.Map)==hex).Append(free[0]).First();
    }

    internal static void Run(MainGameForm form,Func<GameSession> fresh,Action<string> shot)
    {
        GameSession Start(Biome biome,int hour=20,int gold=60)
        {
            var s=fresh();
            StoryDirector.Finish(s,StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId=null;
            s.Player.Gold=gold;
            while(s.Hour!=hour)s.AdvanceHours(1);
            s.PlaceAt(Wild(s,biome));
            foreach(string id in new[]{"ration","ration","ration"})s.Player.Inventory.Add(ShopCatalog.Market.First(x=>x.Id==id).CreateItem());
            s.Player.Inventory.Add(new Consumable("Yabani Bal",5,.3,4));
            s.Player.Inventory.Add(new Consumable("Şifalı Ot",6,.2,4));
            s.Player.ReceiveDamage(8);
            s.Player.TrySpendPowerPoint();
            form.UseSessionForQa(s);
            return s;
        }
        CampScreen Screen()=>form.CurrentScreen as CampScreen ?? throw new InvalidOperationException("Kamp ekranı yok: "+form.CurrentScreen);
        void Pick(string id,int raw=20,string? name=null)
        {
            var screen=Screen();
            screen.TestDice=new FixedDiceRoller(raw);
            screen.ChooseForQa(id);
            if(form.CurrentScreen is not CampScreen now)return;
            if(id=="start")shot("30b-uyku");
            now.TestDieMs=5000;
            if(name!=null)shot(name+"-zar");
            now.ContinueForQa();
        }
        // Aynı yerde istenen olayı veren tohumu bulur. Olasılıklar değiştirilmez.
        GameSession Night(string kind,Biome biome,string fire,string plan,Action<GameSession>? setup=null)
        {
            for(int seed=0;seed<600;seed++)
            {
                var s=Start(biome);
                setup?.Invoke(s);
                s.Flags["social:seed"]=seed.ToString();
                if(fire!="")s.Camp.Fire(fire,new FixedDiceRoller(20));
                s.Camp.Sleep(plan);
                if(s.Camp.Night?.Event!=kind)continue;
                form.ShowMap();
                Check(form.CurrentScreen is CampScreen,"Gece olayı haritada kayboldu");
                return s;
            }
            throw new InvalidOperationException("Olay çıkmadı: "+kind);
        }

        foreach(var biome in Enum.GetValues<Biome>())
        {
            string key=biome.ToString().ToLowerInvariant();
            var s=Start(biome);
            form.ShowCamp();
            Screen().TickForQa(40);
            shot("10-"+key+"-atessiz");
            Screen().OpenForQa("fire");
            shot("11-"+key+"-ates-sec");
            Pick("big",20);
            Check(s.Camp.Lit && Screen().AtHomeForQa,"Ateş yanmadı "+biome);
            Screen().TickForQa(70);
            shot("12-"+key+"-atesli");
            Screen().OpenForQa("food");
            shot("13-"+key+"-tarif");
            Screen().OpenForQa("night");
            shot("14-"+key+"-gece");
        }

        // Yemek: seç, vazgeç, seç, pişir.
        var cook=Start(Biome.Plains);
        form.ShowCamp();
        Screen().OpenForQa("food");
        Check(!Screen().HasForQa("cook0"),"Ateşsiz yemek açık");
        shot("20-yemek-atessiz");
        cook.Camp.Fire("small",new FixedDiceRoller());
        form.ShowMap();
        int before=cook.Player.Inventory.Items.Count;
        Screen().OpenForQa("food");
        Pick("cook1");
        shot("21-malzeme-bir");
        Pick("item0");
        shot("22-malzeme-iki");
        Pick("item1");
        shot("23-onay");
        Screen().HandleKey(Keys.Escape);
        Check(cook.Player.Inventory.Items.Count==before && Screen().HasForQa("cook1"),"Vazgeçince malzeme gitti");
        Pick("cook1"); Pick("item0"); Pick("item1"); Pick("confirm");
        Check(cook.Player.Inventory.Items.Count==before-1 && cook.Hour==21,"Yemek sonucu");
        shot("24-pisti");
        form.ShowInventory();
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(cook.Player.Inventory.Items.Last());
        shot("25-envanter-yemek");
        form.CurrentScreen!.HandleKey(Keys.Escape);
        Check(form.CurrentScreen is CampScreen,"Çantadan kampa dönülmedi");
        Screen().OpenForQa("sit");
        var preview=cook.ToSaveData();
        shot("26-ates-basi");
        Pick("tell");
        shot("27-anlatti");

        // Aynı sahnede her iki pozun gerçek ırk ve cinsiyet yolundan geldiğini doğrula.
        foreach(var race in RaceCatalog.All)
        foreach(var gender in Enum.GetValues<Gender>())
        {
            var avatar=preview.Character with { RaceId=race.Id,Gender=gender };
            var model=GameSession.FromSaveData(preview with { Character=avatar });
            form.UseSessionForQa(model);
            form.ShowCamp();
            Screen().TickForQa(40);
            string key=race.Id+"-"+gender.ToString().ToLowerInvariant();
            Screen().OpenForQa("sit");
            shot("80-sit-"+key);
            Screen().OpenForQa("night");
            Pick("sleep");
            shot("81-sleep-"+key);
        }

        // Sakin gece, uyanış ve toplanma.
        for(int seed=0;;seed++)
        {
            Check(seed<200,"Sakin gece çıkmadı");
            var s=Start(Biome.Forest,22);
            s.Flags["social:seed"]=seed.ToString();
            s.Camp.Fire("small",new FixedDiceRoller());
            form.ShowMap();
            Screen().OpenForQa("night");
            Pick("sleep");
            shot("30-uyku-onay");
            Pick("start");
            if(!Screen().AtHomeForQa)continue;
            Check(s.Player.Health==s.Player.MaxHealth && s.Hour==6 && s.Day==2,"Sakin gece");
            shot("31-sabah");
            Screen().PointerForQa(270,712,false);
            shot("32-toplama");
            Screen().PointerForQa(270,712,true);
            Check(form.CurrentScreen is MapScreen && s.Camp.Night==null && s.Hour==7 && !s.Flags.ContainsKey("camp:trace"),"Kamp toplanmadı");
            break;
        }
        // Manzaradaki ateşin üstüne gelince beyaz çerçeve ve ad görünür, tıklayınca sayfası açılır.
        Start(Biome.Tropical);
        form.ShowCamp();
        Screen().PointerForQa(400,425,false);
        shot("33-ates-vurgu");
        Screen().PointerForQa(400,425,true);
        Check(Screen().HasForQa("big"),"Manzaradaki ateş açılmadı");
        Screen().HandleKey(Keys.Escape);
        Screen().HandleKey(Keys.Escape);
        Check(form.CurrentScreen is MapScreen,"ESC kamptan çıkarmadı");

        // Olaylar.
        foreach(var biome in Enum.GetValues<Biome>())
        {
            string key=biome.ToString().ToLowerInvariant();
            Night("beast",biome,"","sleep");
            shot("40-hayvan-"+key);
            if(CampData.Current.Places[biome].Outlaw!="") { Night("outlaw",biome,"big","watch"); shot("41-haydut-"+key); }
            if(CampData.Current.Places[biome].Visitor!="") { Night("visitor",biome,"big","watch"); shot("42-ziyaretci-"+key); }
        }
        var guest=Night("visitor",Biome.Mountain,"big","sleep");
        Pick("food");
        shot("43-paylasti");
        Pick("resume");
        Check(guest.Player.Health==guest.Player.MaxHealth && guest.Player.Inventory.Items.Count(x=>x.Name=="Şifalı Ot")==2,"Ziyaretçi sabahı");
        shot("44-ziyaretci-sabah");
        Night("nightmare",Biome.Swamp,"small","sleep");
        shot("45-kabus");
        Pick("breathe",2,"46-kabus");
        shot("46-kabus-uzadi");
        var talk=Night("outlaw",Biome.Desert,"big","sleep");
        Pick("talk",2,"47-konusma");
        shot("47-konusma-tutmadi");
        Check(!Screen().HasForQa("threat") && Screen().HasForQa("leave") && talk.Camp.Night!.Surprised,"İkinci söz açık kaldı");

        // Baskın savaşı: kaydet, yükle, dövüş, kampa dön, uykuyu bitir.
        var raid=Night("beast",Biome.Forest,"","watch");
        form.Autosave();
        form.LoadSavedGame();
        raid=form.Session!;
        Check(form.CurrentScreen is CampScreen && Screen().HasForQa("fight"),"Baskın kayıttan açılmadı");
        int gold=raid.Player.Gold,hour=raid.TotalHours;
        Screen().TestDice=new TurnDice();
        Screen().ChooseForQa("fight");
        Check(form.CurrentScreen is CombatScreen,"Baskın savaşı açılmadı");
        ((CombatScreen)form.CurrentScreen!).WinRaidForQa(shot);
        Check(form.CurrentScreen is CampScreen && raid.Camp.Night?.Stage==CampStage.Resolved && raid.TotalHours==hour,"Savaştan kampa dönülmedi: "+form.CurrentScreen);
        Check(raid.Player.Gold-gold is >0 and <=12,"Baskın altını "+(raid.Player.Gold-gold));
        shot("51-savas-sonrasi");
        int after=raid.Player.Gold;
        form.Autosave();
        form.LoadSavedGame();
        raid=form.Session!;
        Check(Screen().HasForQa("resume") && !Screen().HasForQa("fight") && raid.Player.Gold==after,"Yükleme savaşı geri getirdi");
        Pick("resume");
        Check(raid.TotalHours==hour+5 && raid.Player.Health==raid.Player.MaxHealth && raid.Player.Gold==after,"Kalan uyku");
        shot("52-uyandi");

        // Aranma: devriye ve avcı.
        void Wanted(GameSession s,int wait)
        {
            s.PlaceAt(StoryCatalog.Greenford);
            foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            while(s.Hour!=14)s.AdvanceHours(1);
            var offer=ShopCatalog.Market.First(x=>x.Id=="greater-healing");
            s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,offer),new FixedDiceRoller(3));
            s.AdvanceHours(wait);
        }
        var chased=Night("patrol",Biome.Plains,"big","sleep",s=>Wanted(s,6));
        shot("60-devriye");
        Pick("hide",2,"61-saklan");
        shot("61-saklanamadi");
        Pick("face");
        Check(form.CurrentScreen is JusticeScreen,"Devriye ekranı yok");
        shot("62-devriye-yuzlesme");
        ((JusticeScreen)form.CurrentScreen!).ChooseForQa("pay");
        ((JusticeScreen)form.CurrentScreen!).LeaveForQa();
        Check(form.CurrentScreen is CampScreen && Screen().HasForQa("resume") && chased.Justice.Wanted("greenford").Length==0,"Ödeyen kampa dönmedi: "+form.CurrentScreen);
        shot("63-devriye-gitti");

        // Avcı ateşin başına gelir, kendi ekranında çözülür ve uyku kaldığı yerden sürer.
        for(int seed=0;;seed++)
        {
            Check(seed<200,"Avcı kampa gelmedi");
            var s=Start(Biome.Forest);
            Wanted(s,54);
            s.PlaceAt(Wild(s,Biome.Forest));
            s.Flags["social:seed"]=seed.ToString();
            s.Camp.Fire("big",new FixedDiceRoller());
            s.Camp.Sleep("sleep");
            if(s.Camp.Night?.Event!="hunter")continue;
            form.ShowCamp();
            shot("64-avci-ates-basinda");
            Pick("face");
            var law=(JusticeScreen)form.CurrentScreen!;
            law.ChooseForQa("pay");
            law.LeaveForQa();
            Check(form.CurrentScreen is CampScreen && Screen().HasForQa("resume") && s.Justice.Hunter==null,"Avcıdan kampa dönülmedi: "+form.CurrentScreen);
            shot("65-avci-gitti");
            break;
        }
    }

    // Öncelik ve her vuruş oyuncunun, düşman ıskalar.
    private sealed class TurnDice : IDiceRoller
    {
        private bool _enemy;
        public int Roll(int sides)=>sides;
        public D20Roll RollD20(int bonus=0) { _enemy=!_enemy; return new(_enemy?20:1,bonus); }
    }
}
