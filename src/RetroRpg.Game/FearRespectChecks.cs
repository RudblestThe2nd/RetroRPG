using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// Korku ve saygı ekranlarını gerçek düğmelerle dolaşır.
internal static class FearRespectChecks
{
    private static void People(MainGameForm form,GameSession s,Action<string> shot,string npc,string note)
    {
        var person=Partnership.People[npc];
        form.ShowResidents(person.Person.Settlement,guest:person);
        var view=(ResidentsScreen)form.CurrentScreen!;
        shot("person-"+npc+note);
        view.PointerForQa(400,228,true);
        if(!view.BondOpen)throw new InvalidOperationException(npc+" kişi değerleri");
        shot("bond-"+npc+note);
        view.HandleKey(Keys.Escape);
        if(view.BondOpen || form.CurrentScreen!=view)throw new InvalidOperationException(npc+" geri dönüş");
    }

    internal static void Run(MainGameForm form,GameSession s,Action<string> shot)
    {
        static void Require(bool ok,string step){if(!ok)throw new InvalidOperationException(step);}
        var w=s.Living;
        s.Player.Gold=500;
        s.AdvanceHours(12);
        var places=new Dictionary<string,HexCoordinate>{["greenford"]=StoryCatalog.Greenford};
        foreach(var x in s.Map.Tiles.Values)
        {
            var location=WorldLocationCatalog.FindAt(x);
            if(location!=null && !SettlementAtlas.IsNamed(location))continue;
            if(SettlementAtlas.Find(x,location) is { } plan)places.TryAdd(plan.Key,x.Coordinate);
        }
        Require(places.Count==18,"Yerleşim sayısı");
        SettlementScreen Town(string town)
        {
            s.PlaceAt(places[town]);
            form.ShowMap();
            if(WorldLocationCatalog.FindAt(s.Map.Get(places[town])!) is { } location)form.ShowLocation(location);
            else form.ShowRooms();
            return (SettlementScreen)form.CurrentScreen!;
        }
        Town("greenford").HandleKey(Keys.D);
        shot("overview-empty");

        w.PressureDispute("greenford",false,new FixedDiceRoller(20));
        var shop=WorldLocationCatalog.FindAt(s.Map.Get(StoryCatalog.Greenford)!)!;
        form.ShowShop(shop,LocationService.Market);
        void Buy(LocationService service,int index,string name,bool sold)
        {
            var offers=ShopCatalog.For(service);
            var view=(ShopScreen)form.CurrentScreen!;
            view.SelectForQa(index);
            int price=w.Price(shop.LocationId,service,offers[index]),gold=s.Player.Gold;
            shot(name);
            view.BuyForQa();
            Require(gold-s.Player.Gold==(sold?price:0),"Kasa fiyatı "+name);
        }
        string refusal="";
        for(int i=0;i<ShopCatalog.Market.Count && refusal=="";i++)
        {
            refusal=w.TradeRefusal(shop.LocationId,ShopCatalog.Market[i].Id);
            if(refusal!="")((ShopScreen)form.CurrentScreen!).SelectForQa(i);
        }
        Require(refusal!="","Dükkân kısıtı görünmedi");
        shot("shop-refusal");
        int at(string id)=>ShopCatalog.Market.ToList().FindIndex(x=>x.Id==id);
        Buy(LocationService.Market,at("lockpicks"),"shop-refusal-full",false);
        Buy(LocationService.Market,at("ration"),"shop-ration",true);
        for(int i=0;i<12 && w.Stock(shop.LocationId,"antidote")>0;i++)
            if(!w.Purchase(new ShopService(),shop.LocationId,LocationService.Market,ShopCatalog.Market[at("antidote")],out _))break;
        s.Flags["living:stock:greenford:torch"]="99";
        s.Flags["living:stock:greenford:torch:hour"]=s.TotalHours.ToString();
        Require(w.Stock(shop.LocationId,"torch")==0,"Stok bitmedi");
        Buy(LocationService.Market,at("torch"),"shop-empty",false);
        s.Flags.Remove("living:stock:greenford:torch");s.Flags.Remove("living:stock:greenford:torch:hour");
        int purse=s.Player.Gold;
        s.Player.Gold=1;
        Buy(LocationService.Market,at("greater-healing"),"shop-poor",false);
        s.Player.Gold=purse;
        ((ShopScreen)form.CurrentScreen!).ShowSellForQa();
        shot("shop-sell");
        form.ShowShop(shop,LocationService.Market,bakery:true);
        var bread=ShopCatalog.Market[at("ration")];
        int bakeryPrice=w.Price(shop.LocationId,LocationService.Market,bread);
        purse=s.Player.Gold;
        ((ShopScreen)form.CurrentScreen!).BuyForQa();
        Require(purse-s.Player.Gold==bakeryPrice,"Fırın fiyatı");
        shot("shop-bakery");
        form.ShowShop(shop,LocationService.Blacksmith);
        shot("shop-smith");
        People(form,s,shot,"tuccar","tehdit");
        People(form,s,shot,"hanci","habersiz");

        foreach(string town in FearRespectData.Current.Rivals.Keys)
            for(int i=0;i<5;i++)w.RecordPeace($"qa{i}:{town}",town,i==0?"Üç Kuşağın Unuttuğu Uzun Su Yolu":"Sınama",10);
        s.AdvanceHours(6);
        foreach(string town in FearRespectData.Current.Rivals.Keys)
        {
            var view=Town(town);
            view.HandleKey(Keys.D);
            shot("overview-"+town);
            view.PointerForQa(544,634,true);
            shot("rival-"+town);
            view.PointerForQa(544,634,true);
        }
        // Kırk kişinin gözünde değerler, söylenti ve en uzun sayılar.
        foreach(var person in ResidentData.All)
        {
            s.PlaceAt(places[person.Person.Settlement]);
            People(form,s,shot,person.Person.NpcId,"");
        }
        s.PlaceAt(places["birch"]);
        s.AdvanceHours(130);
        var pair=Partnership.All["birch"];
        foreach(string town in new[]{"birch","port"})
        {
            pair=Partnership.All[town];
            Require(w.AcceptPair(pair),"Ortaklık "+town);
            s.PlaceAt(places[town]);
            form.ShowResidents(town,guest:Partnership.People[pair.B]);
            var talk=(ResidentsScreen)form.CurrentScreen!;
            talk.OpenPairForQa(pair);
            shot("pair-"+town);
            talk.PointerForQa(396,295+59,true);
            shot("pair-paid-"+town);
            Require(w.PersonStanding(pair.B).Respect>=12,"Çözüm anında saygı");
        }
        pair=Partnership.All["reeds"];
        w.AcceptPair(pair);
        s.PlaceAt(places["reeds"]);
        form.ShowResidents("reeds",guest:Partnership.People[pair.B]);
        var die=(ResidentsScreen)form.CurrentScreen!;
        die.OpenPairForQa(pair);
        die.TestDieMs=2000;
        die.PointerForQa(396,295+59*2,true);
        shot("pair-die");
        die.PointerForQa(400,642,true);
        shot("pair-after-die");
        s.Flags["world:hour"]="20";
        var guest=ResidentData.All.First(x=>x.Person.Settlement=="greenford" && x.Now(s).Place=="inn");
        s.PlaceAt(places["greenford"]);
        form.ShowResidents("greenford",shop,guest);
        shot("inn-talk");
        ((ResidentsScreen)form.CurrentScreen!).PointerForQa(400,228,true);
        shot("inn-bond");
        s.Flags["world:hour"]="12";
        var home=Town("greenford");
        home.HandleKey(Keys.D);
        int packs=s.Player.Inventory.Items.Count;
        home.PointerForQa(256,634,true);
        Require(s.Player.Inventory.Items.Count==packs+1,"Yardım düğmesi");
        shot("aid-given");
        form.ShowResidents("greenford");
        ((ResidentsScreen)form.CurrentScreen!).CheckText();
        shot("residents");

        home=Town("greenford");
        home.HandleKey(Keys.D);
        home.PointerForQa(544,634,true);
        home.PointerForQa(256,634,true);
        Require(form.CurrentScreen is CombatScreen,"Meydan okuma başlamadı");
        shot("rival-fight");

        var tile=s.Map.Tiles.Values.Where(t=>t.IsDangerous && !t.IsForcedCombat && t.Coordinate!=HexMap.EyeTower)
            .Where(t=>w.OutlawsYield(t,MapScreen.EncounterFor(form,t)))
            .OrderBy(t=>EnemyCount(t)).ThenBy(t=>t.Coordinate.DistanceTo(default)).First();
        int EnemyCount(HexTile t)=>RetroRpg.Core.Characters.EnemyCatalog.GroupSize(t.Biome,t.Coordinate.DistanceTo(default),
            Math.Abs(t.Coordinate.Q*31+t.Coordinate.R*17),s.Player.Level);
        tile.IsForcedCombat=true;
        form.ShowCombat(tile);
        Require(((CombatScreen)form.CurrentScreen!).FrightenedForQa==0,"Zorunlu savaşta düşman ürktü");
        tile.IsForcedCombat=false;
        form.ShowCombat(tile);
        ((CombatScreen)form.CurrentScreen!).CheckRetreat(shot);
    }
}
