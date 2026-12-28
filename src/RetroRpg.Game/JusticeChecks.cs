using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --law: Yeşilgeçit pazarından hapse kadar bütün ekranlar, sonra 18 yerleşimin yasası. Kayıtlar QA klasörüne gider.
internal static class JusticeChecks
{
    private static void Check(bool ok,string reason) { if(!ok)throw new InvalidOperationException(reason); }

    internal static void Run(MainGameForm form,Func<GameSession> fresh,Action<string> shot)
    {
        var village=new VillageLocation("greenford","Yeşilgeçit");
        GameSession Start(int hour,int gold=120)
        {
            var s=fresh();
            s.Player.Gold=gold;
            s.PlaceAt(StoryCatalog.Greenford);
            StoryDirector.Finish(s,StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId=null;
            foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            while(s.Hour!=hour)s.AdvanceHours(1);
            form.UseSessionForQa(s);
            return s;
        }
        JusticeScreen Screen()=>form.CurrentScreen as JusticeScreen ?? throw new InvalidOperationException("Kanun ekranı yok: "+form.CurrentScreen);
        void Pick(string id,int raw,string? name=null)
        {
            var screen=Screen();
            screen.TestDice=new FixedDiceRoller(raw);
            screen.ChooseForQa(id);
            if(form.CurrentScreen is not JusticeScreen now)return;
            now.TestDieMs=5000;
            if(name!=null)shot(name+"-zar");
            now.ContinueForQa();
            if(name!=null)shot(name);
        }
        CrimeCase Steal(GameSession s,int raw)
        {
            var offer=ShopCatalog.Market.First(x=>x.Id=="greater-healing");
            return s.Justice.Case(s.Justice.Commit(s.Justice.PlanTheft("greenford",LocationService.Market,offer),new FixedDiceRoller(raw)).CaseId);
        }
        GameSession Wanted(int gold=120)
        {
            var s=Start(14,gold);
            Steal(s,3);
            s.AdvanceHours(3);
            Check(s.Justice.Wanted("greenford").Length==1,"Aranma başlamadı");
            return s;
        }

        // Pazar: gündüz, gece, plan, zar, tanık.
        var day=Start(14);
        form.ShowShop(village,LocationService.Market);
        shot("01-pazar-al");
        ((ShopScreen)form.CurrentScreen!).ShowStealForQa(1);
        shot("02-pazar-cal-gunduz");
        ((ShopScreen)form.CurrentScreen!).BuyForQa();
        shot("03-plan-gunduz");
        Screen().ChooseForQa("mask");
        shot("04-plan-ortulu");
        Screen().ChooseForQa("mask");
        Pick("go",3,"05-goruldun");
        Screen().LeaveForQa();
        shot("06-tanik-listesi");
        Check(Screen().HasForQa("tuccar") && Screen().HasForQa("ciftci"),"Tanıklar listede değil");
        Screen().ChooseForQa("ciftci");
        shot("07-tilda");
        Pick("persuade",2,"08-tilda-ikna");
        Screen().LeaveForQa();
        Screen().ChooseForQa("tuccar");
        shot("09-tovin");
        form.ShowInventory();
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(day.Player.Inventory.Items.First(x=>x.StolenCase>0));
        shot("10-envanter-calinti");
        form.ShowShop(village,LocationService.Market);
        ((ShopScreen)form.CurrentScreen!).ShowSellForQa();
        shot("11-calinti-satis");
        form.ShowResidents("greenford");
        shot("12-halk");
        form.ShowJournal();
        shot("13-gunluk-goruldun");

        Start(22);
        form.ShowShop(village,LocationService.Market);
        shot("14-pazar-gece-kutu");
        ((ShopScreen)form.CurrentScreen!).ShowStealForQa(1);
        shot("15-pazar-cal-gece");
        ((ShopScreen)form.CurrentScreen!).BuyForQa();
        shot("16-plan-gece");
        Pick("go",1,"17-kimse-gormedi");

        // Aranma: girişte durdurma, bütün çözümler.
        var s=Wanted();
        form.ShowLocation(village);
        shot("20-dur");
        Check(!Screen().HasForQa("slip") && Screen().HasForQa("escape"),"Giriş seçenekleri");
        Pick("argue",20,"21-itiraz");
        Screen().LeaveForQa();
        Pick("pay",1,"22-odendi");
        Screen().LeaveForQa();
        Check(form.CurrentScreen is GreenfordScreen,"Ödeyen köye giremedi");
        shot("23-koye-giris");
        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(JournalFilter.Finished,0);
        shot("24-gunluk-kapandi");

        s=Wanted();
        s.Justice.Masked=true;
        form.ShowLocation(village);
        shot("25-dur-ortulu");
        Pick("slip",20,"26-gecti");
        Screen().LeaveForQa();
        Check(form.CurrentScreen is GreenfordScreen && s.Justice.Wanted("greenford").Length==1,"Örtü hesabı sildi");
        form.CurrentScreen!.HandleKey(Keys.D);
        shot("27-durum-ekrani");
        form.ShowJournal();
        shot("28-gunluk-araniyor");
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).HoverForQa(StoryCatalog.Greenford);
        shot("29-harita-araniyor");
        form.ShowShop(village,LocationService.Market);
        ((ShopScreen)form.CurrentScreen!).SelectForQa(4);
        shot("30-tezgah-kapali");

        s=Wanted(0);
        form.ShowLocation(village);
        shot("31-parasiz");
        Pick("bribe",1,"31-rusvet");
        Screen().LeaveForQa();
        Pick("escape",1,"32-kacamadin");
        Screen().LeaveForQa();
        shot("33-hucre");
        Pick("break",2,"34-kilit");
        Screen().LeaveForQa();
        form.Autosave();
        form.LoadSavedGame();
        Check(form.CurrentScreen is JusticeScreen && Screen().HasForQa("wait"),"Hücre kayıttan açılmadı");
        shot("35-hucre-yuklendi");
        Pick("wait",1,"36-cikis");
        Screen().LeaveForQa();
        Check(form.CurrentScreen is MapScreen,"Hücreden çıkılmadı");

        // Fare ve klavye aynı satırı seçer. Kapalı satır tıklanamaz.
        s=Wanted(0);
        form.ShowLocation(village);
        Screen().PointerForQa(400,317,true);
        Check(s.Justice.Wanted("greenford").Length==1 && Screen().HasForQa("pay"),"Kapalı satır tıklandı");
        Screen().HandleKey(Keys.Escape);
        Check(Screen().HasForQa("pay"),"ESC yüzleşmeyi atladı");
        Screen().HandleKey(Keys.Down);
        shot("37-klavye");

        // Avcı ve dövüş.
        s=Wanted();
        s.AdvanceHours(48);
        s.PlaceAt(new(2,1));
        Check(s.Justice.MeetHunter(),"Avcı gelmedi");
        form.ShowMap();
        shot("40-avci");
        Pick("persuade",2,"41-avci-ikna");
        Screen().LeaveForQa();
        shot("42-avci-ikinci");
        var hunterId=s.Justice.Hunter!.Value;
        int fine=s.Justice.Case(hunterId).Fine;
        // Öncelik ve isabet oyuncuda, avcı ıskalar. Hasar silahın kendi zarından gelir.
        int die=s.Player.DamageDie;
        Screen().TestDice=new FixedDiceRoller(20,1,20,die,1,20,die,1,20,die);
        Screen().ChooseForQa("fight");
        Check(form.CurrentScreen is CombatScreen,"Dövüş açılmadı");
        shot("43-avci-dovus");
        ((CombatScreen)form.CurrentScreen).WinHunterForQa(shot);
        Check(form.CurrentScreen is MapScreen && s.Justice.Hunter==null &&
              s.Justice.Case(hunterId).Fine==fine+6 && s.Justice.Case(hunterId).Hunted==2,
              "Avcı yenilince haritaya dönüş veya ceza hatalı");
        shot("43c-avci-donus");

        // Aynı avcı gerçek yürüyüşte, yerleşimlerin dışında çıkar.
        s=Wanted();
        s.AdvanceHours(48);
        foreach(var tile in s.Map.Tiles.Values)tile.IsDangerous=false;
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).WalkForQa(WorldLocationCatalog.GoldPort);
        Check(form.CurrentScreen is JusticeScreen && s.Justice.Hunter!=null && s.Living.TownAt(s.CurrentHex)=="","Yürürken avcı çıkmadı: "+form.CurrentScreen);
        shot("44-avci-yolda");
        Pick("surrender",1,"45-avciyla-gittin");
        Check(s.CurrentHex==StoryCatalog.Greenford && s.Justice.Jail!=null,"Avcı yanlış yere götürdü");

        // Sohbetten yankesicilik, sonra aynı kişiyle gördüğü şey.
        s=Start(14);
        form.ShowResidents("greenford",null,ResidentData.All.Single(x=>x.Person.NpcId=="ciftci"));
        ((ResidentsScreen)form.CurrentScreen!).RowForQa("Kesesini yokla");
        shot("46-kese-plani");
        Pick("go",2,"47-kese");
        form.ShowResidents("greenford",null,ResidentData.All.Single(x=>x.Person.NpcId=="ciftci"));
        ((ResidentsScreen)form.CurrentScreen!).RowForQa("Gördüğün şeyi konuşalım");
        shot("48-kese-tanigi");
        int purse=s.Player.Gold;
        Pick("return",1,"49-kese-iade");
        Check(s.Player.Gold==120 && purse>120 && s.Justice.Cases.Single().Fate=="returned","Kese iadesi");

        // Haksız suçlama ve yanlış teşhis.
        s=Start(14);
        s.AdvanceHours(120);
        form.ShowLaw("greenford",()=>form.ShowMap());
        shot("50-kanun-suclama");
        Screen().ChooseForQa("case");
        shot("51-suclama");
        Pick("bag",1,"52-aklandin");

        // 18 yerleşimin yasası ve kilitli yeri, 40 tanığın sözü.
        foreach(string town in JusticeData.Current.Towns.Keys)
        {
            s=Start(14);
            form.ShowLaw(town,()=>form.ShowMap());
            shot("60-kanun-"+town);
            if(!Screen().HasForQa("home"))throw new InvalidOperationException(town);
            Screen().ChooseForQa("home");
            shot("61-kilitli-"+town);
            s.Flags["crime:jail"]=System.Text.Json.JsonSerializer.Serialize(new JailTerm(town,s.TotalHours,s.TotalHours+12,[]));
            form.ShowMap();
            Check(form.CurrentScreen is JusticeScreen && Screen().HasForQa("work"),"Hücre açılmadı: "+town);
            shot("62-hucre-"+town);
        }
        foreach(var person in ResidentData.All)
        {
            s=Start(14);
            string npc=person.Person.NpcId;
            int id=s.Justice.Commit(s.Justice.PlanPurse(npc),new FixedDiceRoller(2)).CaseId;
            form.ShowWitness(id,npc,()=>form.ShowMap());
            shot("70-tanik-"+npc);
        }
    }
}
