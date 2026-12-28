using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

using RetroRpg.Core.Common;

public sealed partial class LivingWorld
{
    string Market(string location)=>location.StartsWith("stall:")?location[6..]:db.Towns.Values.FirstOrDefault(x=>location!="" && x.Str("locationId")==location).Str("settlementKey");
    string Category(string offer)=>db.Categories.Values.FirstOrDefault(x=>x.Has("offerIds",offer)).Id();

    IEnumerable<J> Changes(string town,string category)
    {
        foreach(string key in Keys("mod:"))
        {
            var entry=Read(key);
            var effect=entry.At("effect");
            if(entry.Num("until")>Now && effect.Str("priceCategory")==category &&
                (effect.Has("settlementKeys",town) || effect.Str("settlementKey")==town)) yield return effect;
        }
    }

    string Level(string town,string category)
    {
        string[] levels=["none","scarce","plenty","normal"];
        string result=Changes(town,category).Where(x=>x.Str("type")=="changeStock").Select(x=>x.Str("level"))
            .OrderBy(x=>Array.IndexOf(levels,x)).FirstOrDefault() ?? db.Towns.GetValueOrDefault(town).Str("defaultStock");
        return result==""?"normal":result;
    }

    int Cap(string town,string cat)=>db.Limits.At("stockUnits").Num(Level(town,cat),6)+s.Weather.StockShift(town,cat);

    public int Stock(string location,string id)
    {
        string town=Market(location),cat=Category(id);
        if(town=="" || cat=="") return int.MaxValue;
        int cap=Cap(town,cat);
        string key=$"stock:{town}:{id}";
        int since=Now-Number(key+":hour",Now);
        int restored=since/Math.Max(1,db.Limits.Num("restockEveryHours",24))*db.Limits.Num("restockUnits",2);
        int min=db.Categories[cat].Yes("essential") || id=="healing-potion"?1:0;
        return Math.Max(min,cap-Math.Max(0,Number(key)-restored));
    }

    public bool Purchase(ShopService shop,string location,LocationService service,ShopOffer offer,out string message)
    {
        message=TradeRefusal(location,offer.Id);
        if(message!="")return false;
        int stock=Stock(location,offer.Id);
        if(stock<=0) { message="Bu ürün tükendi."; return false; }
        if(!shop.TryPurchase(s.Player,offer,Price(location,service,offer),out message)) return false;
        TakeStock(location,offer.Id);
        return true;
    }

    // Satılan da çalınan da raftan aynı biçimde eksilir.
    internal void TakeStock(string location,string offer)
    {
        int stock=Stock(location,offer);
        if(stock==int.MaxValue)return;
        string town=Market(location);
        string key=$"stock:{town}:{offer}";
        int cap=Cap(town,Category(offer));
        int every=Math.Max(1,db.Limits.Num("restockEveryHours",24));
        Set(key,Math.Max(1,cap-stock+1));
        Set(key+":hour",stock>=cap?Now:Now-(Now-Number(key+":hour",Now))%every);
    }
    internal void ReturnStock(string town,string offer)
    {
        string key=$"stock:{town}:{offer}";
        if(Number(key)>0)Set(key,Number(key)-1);
    }

    public bool Sell(ShopService shop,string location,Item item,out string message)
    {
        message=s.Justice.SellBlock(Market(location),item);
        return message=="" && shop.TrySell(s.Player,item,out message);
    }

    int Adjust(string town,string cat,int price,int raise,int discount)
    {
        var mods=Changes(town,cat).ToArray();
        var changes=mods.Where(x=>x.Str("type")=="changePrice").Select(x=>x.Num("percent")).Append(raise).Append(s.World.PriceRaise(town,cat)).Append(s.Weather.PriceShift(town,cat)).Append(s.Factions.PriceRaise(town,cat)).Append(0).ToArray();
        int delta=Math.Clamp(changes.Max()+changes.Min(),db.Limits.Num("eventPercentMin",-25),db.Limits.Num("eventPercentMax",50));
        int best=mods.Where(x=>x.Str("type")=="grantDiscount").Select(x=>x.Num("percent")).DefaultIfEmpty().Max();
        int sale=Math.Max(discount,Math.Min(best,db.Limits.Num("discountPercentMax",25)));
        int rep=db.Audiences.Values.Where(x=>x.Yes("affectsPrices") && x.Str("settlementKey")==town)
            .Select(x=>Reputation(x.Id())).OrderByDescending(x=>Math.Abs(x)).FirstOrDefault();
        int factor=rep switch { >=80=>80,>=60=>85,>=40=>90,>=20=>95,<=-41=>150,<=-21=>120,_=>100 };
        return Math.Max(1,(int)Math.Ceiling(price*(100m+delta)*factor*(100-sale)/1000000m));
    }

    public int TradePercent(string location)
    {
        string town=Market(location);
        if(town=="greenford")return Meetings().Any(m=>m.Tie=="Ortak")?-10:0;
        if(!Partnership.All.TryGetValue(town,out var p) || Evacuated(town))return 0;
        return PairTie(p) switch {"Ortak"=>-10,"Küs"=>5,"Mesafeli"=>5,_=>0};
    }

    public int RoomPrice(string location)
    {
        // Ücretini köye bırakandan o köyün hanı para almaz.
        if(location=="birch-ford-village" && s.Story.HasFlag("ford:bed") || location=="greenford" && s.Story.HasFlag("flour:shared")
            || location=="root-delta-village" && s.Story.HasFlag("kok:bed"))return 0;
        int discount=location=="greenford"?s.News.InnDiscount:0;
        string town=Market(location);
        return town==""?Math.Max(1,(Inn.Price*(100-discount)+50)/100):Adjust(town,"lodging",Inn.Price,0,discount);
    }

    public int Price(string location,LocationService service,ShopOffer offer)
    {
        string town=Market(location),cat=Category(offer.Id);
        int discount=service==LocationService.Market && F.ContainsKey("discount:market")?20:0;
        bool ration=service==LocationService.Market && offer.Id=="ration";
        int price;
        if(town=="" || cat=="")
        {
            price=Math.Max(1,offer.Price*(100-discount)/100);
            if(ration) price=BellQuest.RationPrice(s,location,price);
        }
        else
        {
            int bell=ration && BellQuest.RationPrice(s,location,100)>100?25:0;
            price=Math.Max(offer.CreateItem().Value/2,Adjust(town,cat,offer.Price,bell,discount));
        }
        price=FlourCartQuest.LocalPrice(s,location,service,offer.Id,price);
        // Lonca payı ortaklıkla toplanmaz, büyük indirim geçer. Küs ortakların zammını da lonca payı karşılar.
        int delta=town==""?TradePercent(location):Math.Min(TradePercent(location),s.Factions.TradePercent==0?TradePercent(location):s.Factions.TradePercent);
        if(delta==0)return price;
        int adjusted=(price*(100+delta)+50)/100;
        return Math.Max(Math.Max(1,offer.CreateItem().Value/2),adjusted);
    }
}
