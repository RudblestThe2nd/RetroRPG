using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --guilds: sandığın iki ucu ekrandan uçtan uca, sonra yedi grubun tanışma, iş, sınav, yemin, karar ve hizmet sayfaları.
internal static class GuildChecks
{
    private static void Check(bool ok,string reason) { if(!ok)throw new InvalidOperationException(reason); }

    internal static void Run(MainGameForm form,Func<GameSession> fresh,Action<string> shot)
    {
        GameSession Start(int gold=120)
        {
            var s=fresh();
            StoryDirector.Finish(s,StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId=null;
            s.Player.Gold=gold;
            foreach(var x in ResidentData.All)s.Story.SetFlag($"npc:{x.Person.NpcId}:seen");
            var blade=ShopCatalog.Blacksmith.First(x=>x.Id=="dagger").CreateItem();
            s.Player.Inventory.Add(blade);
            s.Player.Equipment.Equip(blade,EquipmentSlot.MainHand);
            s.Flags["camp:slept:Mountain"]="1";
            form.UseSessionForQa(s);
            return s;
        }
        GuildScreen Screen()=>form.CurrentScreen as GuildScreen ?? throw new InvalidOperationException("Grup ekranı yok: "+form.CurrentScreen);
        void Pick(string id,int die=20,string? name=null)
        {
            var screen=Screen();
            screen.TestDice=new FixedDiceRoller(die);
            screen.ChooseForQa(id);
            if(form.CurrentScreen is not GuildScreen now)return;
            now.TestDieMs=5000;
            if(name!=null)shot(name+"-zar");
            now.ContinueForQa();
        }
        void Until(GameSession s,Func<bool> ready) { for(int i=0;i<400 && !ready();i++)s.AdvanceHours(1); Check(ready(),"Saat gelmedi"); }
        void Town(GameSession s,string town,Func<bool> ready)
        {
            s.PlaceAt(s.Living.TownAtForQa(town));
            Until(s,ready);
            form.ShowGuilds(town);
        }
        void Seat(GameSession s,string id)
        {
            if(id=="thieves")s.Justice.Masked=true;
            Town(s,Factions.Info(id).Seat,()=>s.Factions.Open(id));
            Screen().ChooseForQa("seat:"+id);
        }
        // Yoldaki iş oyuncunun bastığı aynı ÇEVREYİ ARA düğmesinden açılır.
        void Road(GameSession s,string id,string title,Func<bool>? ready=null)
        {
            var place=s.Factions.Places(id).First(x=>x.Title==title);
            s.PlaceAt(place.Hex);
            if(ready!=null)Until(s,ready);
            form.ShowMap();
            ((MapScreen)form.CurrentScreen!).ExploreForQa();
            Check(form.CurrentScreen is GuildScreen,title+" haritadan açılmadı: "+form.CurrentScreen);
        }

        // Halk ekranındaki yeni düğme ve boş yerleşim.
        var s=Start();
        form.ShowResidents("greenford");
        shot("01-halk-gruplar");
        form.ShowGuilds("greenford");
        shot("02-yesilgecit-grup-yok");
        Screen().ChooseForQa("book");
        shot("03-defter");
        Screen().HandleKey(Keys.Escape); Screen().HandleKey(Keys.Escape);
        Check(form.CurrentScreen is ResidentsScreen,"ESC halka dönmedi");

        // Aynı sandık: lonca kâğıdıyla al, sönük fenere götür, haberi bekle.
        Seat(s,"merchants");
        shot("10-lonca-tanisma");
        Pick("join"); shot("11-lonca-is");
        Screen().LeaveForQa(); shot("12-lonca-bekliyor");
        Town(s,"port",()=>s.Hour==10);
        shot("13-liman-gunduz");
        Pick("step"); shot("14-gumruk");
        Pick("take"); shot("15-sandik-alindi");
        form.ShowInventory();
        ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(s.Player.Inventory.Items.First(x=>x.Name==Factions.CrateName));
        shot("16-envanter-sandik");
        s.Justice.Masked=false;
        Town(s,"port",()=>s.Hour==22);
        shot("17-liman-gece-gizli");
        Screen().ChooseForQa("seat:thieves"); shot("18-fener-yuz-acik");
        Check(!Screen().HasForQa("join"),"Yüzü açık oyuncu kabul edildi");
        Seat(s,"thieves");
        Pick("join"); Screen().LeaveForQa(); shot("19-fener-sandik-istiyor");
        Pick("peek"); shot("20-sandik-ici"); Screen().LeaveForQa();
        Pick("deliver"); shot("21-fener-teslim");
        Check(s.Factions.Rank("thieves")==1 && s.Player.Inventory.Items.All(x=>x.Name!=Factions.CrateName),"Teslim");
        Seat(s,"merchants"); shot("22-lonca-bilmiyor");
        form.Autosave(); form.LoadSavedGame(); s=form.Session!;
        Until(s,()=>s.Factions.Standing("merchants")==-25);
        Seat(s,"merchants"); shot("23-lonca-ogrendi");
        Screen().ChooseForQa("logs"); shot("24-lonca-kayit");
        form.ShowJournal(); shot("25-gunluk");
        // Gece gizlice alma, görülme zarı.
        s=Start(); s.Justice.Masked=true;
        Seat(s,"thieves"); Pick("join"); Screen().LeaveForQa(); shot("26-gizlice-al");
        s.Justice.Masked=false;
        Pick("steal",2,"27-goruldun"); shot("27-goruldun");

        // Boş Kın: devrik araba, gerçek dövüş, haftalık iş.
        s=Start(); Seat(s,"mercs"); shot("30-kin-tanisma"); Pick("join");
        Road(s,"mercs","Devrik araba"); shot("31-araba");
        Pick("talk",2,"32-araba-soz"); shot("32-araba-soz"); Screen().LeaveForQa(); shot("33-araba-ikinci");
        Screen().TestDice=new TurnDice();
        Screen().ChooseForQa("fight");
        Check(form.CurrentScreen is CombatScreen,"Araba dövüşü açılmadı");
        ((CombatScreen)form.CurrentScreen!).WinRaidForQa(name=>shot("34-araba-"+name));
        Check(form.CurrentScreen is MapScreen && s.Factions.Places("mercs").Length==0,"Dövüşten sonra yol açılmadı: "+form.CurrentScreen);
        Seat(s,"mercs"); shot("35-kin-rapor");

        // Bütün grupların kalan sayfaları. Güven ve basamak kuralları testlerde oynanır, burada ekran denetlenir.
        foreach(string id in Factions.All)
        {
            s=Start();
            Seat(s,id);
            shot($"40-{id}-tanisma");
            Screen().ChooseForQa("about"); shot($"41-{id}-hakkinda"); Screen().LeaveForQa();
            Pick(s.Factions.Acts(id).First(x=>x.Id.StartsWith("join") && x.Block=="").Id);
            shot($"42-{id}-aday");
            foreach(var place in s.Factions.Places(id))
            {
                if(place.Town!="")Town(s,place.Town,()=>s.Hour is >=8 and <17); else Road(s,id,place.Title,()=>s.Hour is >=8 and <17);
                if(place.Town!="")Screen().ChooseForQa("step");
                shot($"43-{id}-{place.Title.Split(' ')[0].Split('’')[0].ToLowerInvariant()}");
            }
            s.Factions.StageForQa(id,"idle1",1); Seat(s,id); shot($"44-{id}-cirak");
            Pick("trial"); Screen().LeaveForQa(); shot($"45-{id}-sinav");
            if(id=="academy") { Pick("read"); Screen().LeaveForQa(); shot("46-academy-tarif"); Pick("hide"); Screen().LeaveForQa(); shot("47-academy-kopya"); }
            if(id=="imperials") { Pick("sit"); Screen().LeaveForQa(); shot("46-imperials-itiraz"); }
            foreach(var place in s.Factions.Places(id).Where(x=>x.Town=="")) { Road(s,id,place.Title); shot($"48-{id}-sinav-yeri"); }
            s.Factions.StageForQa(id,"oath",1); Seat(s,id); shot($"49-{id}-yemin");
            Screen().ChooseForQa("oath"); shot($"50-{id}-yemin-onay");
            Pick("yes"); shot($"51-{id}-uye"); Screen().LeaveForQa(); shot($"52-{id}-karar");
            var verdict=Factions.Verdicts(id).First(v=>v.Up);
            Screen().ChooseForQa("verdict:"+verdict.Id); shot($"53-{id}-karar-onay");
            Pick("yes"); shot($"54-{id}-sonuc"); Screen().LeaveForQa(); shot($"55-{id}-kidemli");
            Check(s.Factions.Rank(id)==3,id+" kıdem ekranı");
        }
        // Yemin çatışması ve mektup ağı.
        s=Start();
        s.Factions.StageForQa("imperials","done",2); s.Factions.StageForQa("drakmor","oath",1);
        Seat(s,"drakmor"); shot("60-yemin-catismasi");
        Check(!Screen().HasForQa("oath"),"Çatışan yemin açık");
        Seat(s,"imperials"); Pick("svc:letters"); Screen().LeaveForQa(); shot("61-mektup-agi");
        // Hizmetin mağazadaki izi ve kovulma.
        s.Factions.StageForQa("merchants","done",3);
        form.ShowShop(new TownLocation("gold-port","Altın Liman"),LocationService.Market); shot("62-lonca-payi");
        s=Start(); s.Factions.StageForQa("thieves","idle2",2); Seat(s,"thieves");
        Screen().ChooseForQa("verdict:sell"); Pick("yes"); shot("63-liste-satildi"); Screen().LeaveForQa(); shot("64-kovuldun");
        form.ShowJournal();
        ((JournalScreen)form.CurrentScreen!).SelectForQa(JournalFilter.Finished,0); shot("65-gunluk-kovuldu");
        s=Start(); s.Factions.StageForQa("hunters","idle2",2); Seat(s,"hunters"); Screen().ChooseForQa("verdict:hand"); Pick("yes");
        form.ShowInventory(); ((InventoryScreen)form.CurrentScreen!).SelectItemForQa(s.Player.Inventory.Items.Last()); shot("66-kanca");
    }

    private sealed class TurnDice : IDiceRoller
    {
        private bool _enemy;
        public int Roll(int sides)=>sides;
        public D20Roll RollD20(int bonus=0) { _enemy=!_enemy; return new(_enemy?20:1,bonus); }
    }
}
