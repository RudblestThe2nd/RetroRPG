using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --injuries: yaranın savaşta açılışı, silah değiştirme, sargı, kamp, şifacı, han, karakter, çanta ve harita sayfaları.
internal static class InjuryChecks
{
    private sealed class ScriptDice : IDiceRoller
    {
        private readonly Queue<int> _next = new([20, 1]); // Önce oyuncunun inisiyatifi.
        public void Push(int[] values) { _next.Clear(); foreach (int x in values) _next.Enqueue(x); }
        public int Roll(int sides) => Math.Min(sides, _next.Count > 0 ? _next.Dequeue() : 1);
        public D20Roll RollD20(int bonus = 0) => new(Roll(20), bonus);
    }
    private static void Check(bool ok,string reason) { if(!ok)throw new InvalidOperationException(reason); }

    internal static void Run(MainGameForm form,Func<GameSession> fresh,Action<string> shot)
    {
        GameSession Start(PlayerCharacter? player=null,int gold=60)
        {
            var s=player==null?fresh():new GameSession(player);
            StoryDirector.Finish(s,StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId=null;
            s.Player.RestoreProgression(2,0,-1);
            s.Player.RestoreState(s.Player.MaxHealth,gold);
            s.PlaceAt(StoryCatalog.Greenford);
            form.UseSessionForQa(s);
            return s;
        }
        void Give(GameSession s,params string[] ids)
        {
            foreach(string id in ids)
            {
                var item=ShopCatalog.Market.Concat(ShopCatalog.Blacksmith).First(x=>x.Id==id).CreateItem();
                s.Player.Inventory.Add(item);
                if(item is Weapon w && s.Player.EquippedWeapon==null)s.Player.Equipment.Equip(w,w.Slot);
            }
        }
        (CombatScreen Screen,ScriptDice Dice) Fight(GameSession s)
        {
            var hex=s.Map.Tiles.Values.Where(t=>t.Biome==Biome.Forest && !t.IsLocked && !t.IsForcedCombat).OrderBy(t=>t.Coordinate.DistanceTo(default)).First().Coordinate;
            s.PlaceAt(hex);
            var dice=new ScriptDice();
            Check(form.StartLocalBattle(new LocalBattle("camp:99",["wolf"],"",100,true,_=>{}),dice),"Savaş açılmadı");
            return ((CombatScreen)form.CurrentScreen!,dice);
        }
        WorldLocation Place(HexCoordinate hex)=>WorldLocationCatalog.FindAt(form.Session!.Map.Get(hex)!)!;
        void Press(int x,int y) => ((RoomScreen)form.CurrentScreen!).PointerForQa(x,y,true);

        // 1) Ağır silah, derin kol yarası, yedek silah ve sargı aynı dövüşte.
        var s=Start();
        Give(s,"greatsword","dagger","bandage","bandage");
        var (fight,dice)=Fight(s);
        fight.AttackPageForQa("01-saglam-saldiri",shot,false);
        fight.StruckForQa(dice.Push,20,4,"02-kol",shot);
        Check(s.Player.Injuries.At(BodyPart.Arm) is { Open:true },"Kol yarası açılmadı");
        s.Player.Heal(99);
        fight.AttackPageForQa("03-yarali-saldiri",shot,true);
        fight.SwapForQa(dice.Push,"04-yedek",shot);
        fight.AttackPageForQa("05-hancerle-saldiri",shot,false);
        fight.StruckForQa(dice.Push,20,3,"06-goz",shot);
        Check(s.Player.Injuries.All.Count==2,"İkinci bölge");
        s.Player.Heal(99);
        s.Player.Injuries.Heal(BodyPart.Eye);
        fight.BandageForQa(dice.Push,"07-sargi",shot);
        s.Player.Injuries.Hurt(BodyPart.Ribs,true,"Orman Kurdu");
        fight.EscapePageForQa("08-kacis",shot);
        fight.GuardForQa(dice.Push,"09-savunma",shot);

        // 2) Yedeği olmayan oyuncu silahı bırakabilir. Çıplak elde ikinci silah çizilmez.
        s=Start();
        foreach(var w in s.Player.Inventory.Items.OfType<Weapon>().ToArray()) { s.Player.Equipment.Unequip(w); s.Player.Inventory.Remove(w); }
        Give(s,"warhammer");
        s.Player.Injuries.Hurt(BodyPart.Arm,false,"Kaya Golemi");
        (fight,dice)=Fight(s);
        fight.AttackPageForQa("10-yedeksiz",shot,true);
        fight.SwapForQa(dice.Push,"11-ciplak-el",shot);

        // 3) Menzilli güç gözden etkilenir, düğmede yazan sayı da düşer.
        s=Start(new PlayerCharacter("Gezgin",Gender.Male,RaceCatalog.Find("human"),ClassCatalog.FindSubclass("evocation"),BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()),new CharacterStats()));
        Give(s,"dagger");
        (fight,dice)=Fight(s);
        fight.PowerPageForQa("12-guc-saglam",shot);
        s.Player.Injuries.Hurt(BodyPart.Eye,true,"Kum Akrebi");
        fight.PowerPageForQa("13-guc-yarali",shot);

        // 4) Karakter kaydı ve çanta.
        s=Start();
        Give(s,"greatsword","bandage");
        form.ShowCharacterRecord();
        shot("20-karakter-saglam");
        ((CharacterRecordScreen)form.CurrentScreen!).Show(true);
        shot("21-karakter-yara-yok");
        s.Player.Injuries.Hurt(BodyPart.Arm,true,"Kristal Mutant Lideri"); s.Player.Injuries.Hurt(BodyPart.Leg,false,"İp Köprü");
        form.ShowCharacterRecord();
        shot("22-karakter-iki-yara");
        ((CharacterRecordScreen)form.CurrentScreen!).Show(false);
        shot("23-karakter-gecmis");
        form.ShowInventory();
        var bag=(InventoryScreen)form.CurrentScreen!;
        bag.SelectItemForQa(s.Player.Inventory.Items.First(x=>x is Weapon { AssetId:"greatsword" }));
        shot("24-canta-silah");
        bag.SelectItemForQa(s.Player.Inventory.Items.First(x=>x is Consumable { IsBandage:true }));
        shot("25-canta-sargi");
        bag.UseForQa();
        Check(s.Player.Injuries.At(BodyPart.Arm) is { Tended:true } && !s.Player.Inventory.Items.OfType<Consumable>().Any(x=>x.IsBandage),"Çantadan sargı");
        shot("26-canta-sarildi");

        // 5) Kamp: iki derin yara, malzemeli ve malzemesiz bakım, uyku planı ve sabah.
        s=Start(gold:0);
        Give(s,"bandage");
        s.PlaceAt(s.Map.Tiles.Values.First(t=>t.Biome==Biome.Forest && !t.IsLocked && !t.IsDangerous && !t.IsForcedCombat).Coordinate);
        form.ShowCamp();
        shot("30-kamp-yarasiz");
        s.Player.Injuries.Hurt(BodyPart.Leg,true,"Bataklık Yılanı"); s.Player.Injuries.Hurt(BodyPart.Ribs,true,"Savaş Kağanı");
        s.Camp.Fire("small",new FixedDiceRoller(20));
        form.ShowCamp();
        var camp=(CampScreen)form.CurrentScreen!;
        shot("31-kamp-yarali");
        camp.OpenForQa("wounds");
        shot("32-kamp-yaralar");
        camp.ChooseForQa("bandage:Leg");
        shot("33-kamp-sargi");
        camp.OpenForQa("wounds");
        shot("34-kamp-tek-yara");
        int hour=s.TotalHours;
        camp.ChooseForQa("cloth:Ribs");
        Check(s.TotalHours==hour+1 && s.Player.Injuries.Open==null,"Bez bakımı");
        camp.OpenForQa("wounds");
        shot("35-kamp-sarili");
        s.Flags["camp:last"]=s.TotalHours.ToString();
        camp.OpenForQa("night");
        shot("36-kamp-uyku");
        camp.ChooseForQa("sleep");
        shot("37-kamp-uyku-onay");
        camp.ChooseForQa("start");
        shot("38-kamp-sabah");

        // 6) Şifacı: can ve yara ayrı düğme, yazan bedel alınır.
        s=Start(gold:22);
        s.Player.ReceiveDamage(5);
        s.Player.Injuries.Hurt(BodyPart.Arm,true,"Kül Golemi"); s.Player.Injuries.Hurt(BodyPart.Eye,false,"Şahin");
        while(s.Hour!=12)s.AdvanceHours(1);
        s.Player.Injuries.Hurt(BodyPart.Eye,false,"Şahin");
        form.ShowLocation(Place(StoryCatalog.Greenford));
        ((SettlementScreen)form.CurrentScreen!).ClinicForQa();
        shot("40-sifaci-iki-yara");
        int before=s.Player.Gold,cost=Healer.Cost(s.Player.Injuries.All[0]);
        Press(480,732);
        Check(s.Player.Gold==before-cost && s.Player.Injuries.All.Count==1,$"Şifacı {before}→{s.Player.Gold}, bedel {cost}");
        shot("41-sifaci-tedavi");
        before=s.Player.Gold;
        Press(340,732);
        Check(s.Player.Gold==before-Healer.Price && s.Player.Health==s.Player.MaxHealth,"Can tedavisi");
        s.Player.Gold=1;
        Press(600,732);
        Check(s.Player.Injuries.All.Count==1 && s.Player.Gold==1,"Parasız tedavi");
        shot("42-sifaci-parasiz");
        s.Player.Injuries.Clear();
        ((SettlementScreen)form.CurrentScreen!).ClinicForQa();
        shot("43-sifaci-yarasiz");
        foreach(bool rich in new[]{true,false})
        {
            var place=Place(StoryCatalog.Greenford);
            s.Player.Gold=rich?40:5;
            s.Player.Injuries.Hurt(BodyPart.Ribs,true,"Taş Dev");
            form.ShowPlainLocationForQa(place);
            shot(rich?"44-eski-konum-yarali":"45-eski-konum-parasiz");
        }

        // 7) Pazar, han, harita ve düşme olayı.
        s=Start(gold:40);
        s.Player.Injuries.Hurt(BodyPart.Leg,true,"Buz Kurdu"); s.Player.Injuries.Hurt(BodyPart.Arm,false,"Haydut");
        var town=Place(StoryCatalog.Greenford);
        while(s.Hour!=10)s.AdvanceHours(1);
        form.ShowShop(town,LocationService.Market);
        ((ShopScreen)form.CurrentScreen!).SelectForQa(ShopCatalog.Market.ToList().FindIndex(x=>x.Id=="bandage"));
        shot("50-pazar-sargi");
        form.ShowInn(town);
        ((InnScreen)form.CurrentScreen!).RestForQa();
        shot("51-han-sabah");
        form.ShowMap();
        ((MapScreen)form.CurrentScreen!).PreviewForQa(s.Living.TownAtForQa("salt"));
        shot("52-harita-rota");
        form.ShowEncounter(EncounterCatalog.All.First(x=>x.EncounterId=="rope-bridge"));
        shot("53-ip-kopru");
        form.ShowEncounter(EncounterCatalog.All.First(x=>x.EncounterId=="mine-elevator"));
        shot("54-asansor");
        s=Start();
        s.Player.Injuries.Hurt(BodyPart.Ribs,false,"Düşüş");
        form.ShowEncounter(EncounterCatalog.All.First(x=>x.EncounterId=="mine-elevator"));
        shot("55-derin-kaburga");
        form.ShowEncounter(EncounterCatalog.All.First(x=>x.EncounterId=="sudden-storm"));
        shot("55b-dayaniklilik");
        form.ShowEncounter(EncounterCatalog.All.First(x=>x.EncounterId=="mine-elevator"));
        s.Player.RestoreState(1,0);
        var armor=new FatebreakerArmor();
        s.Player.Equipment.Equip(armor,armor.Slot);
        shot("56-kaderbozan");
        Check(armor.LastStandCharges==1,"Önizleme zırh hakkını tüketti");
    }
}
