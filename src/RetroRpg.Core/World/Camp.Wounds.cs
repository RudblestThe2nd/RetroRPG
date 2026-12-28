using RetroRpg.Core.Characters;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.World;

// Kampta ilk yardım. Bez her zaman bulunur, sargı ve ot yalnız zamandan kazandırır.
public sealed partial class Camp
{
    public const int HerbHours=24;
    public int ClothHours=>Lit?1:2;
    private Consumable? Bandage=>s.Player.Inventory.Items.OfType<Consumable>().Where(x=>x.IsBandage).OrderBy(x=>x.StolenCase>0?1:0).FirstOrDefault();
    private Consumable? Herb=>Pantry.Where(x=>x.Name=="Şifalı Ot").OrderBy(x=>x.StolenCase>0?1:0).FirstOrDefault();

    public LawAct[] CareActs()=>[.. s.Player.Injuries.All.Where(x=>x.Open).SelectMany(w=>
    {
        string late=Night is { Stage:not CampStage.Camp }?"Gece başladı":"";
        string Need(Consumable? item)=>late!=""?late:item==null?"yok":"";
        return new LawAct[]
        {
            new("bandage:"+w.Part,$"{w.Region} · Temiz Sargı ile bağla · hemen",Need(Bandage)),
            new("herb:"+w.Part,$"{w.Region} · Şifalı Ot bas · 1 saat, iyileşme {HerbHours} saat kısalır",Need(Herb)),
            new("cloth:"+w.Part,$"{w.Region} · gömleğinden şerit yırt · bedava, {ClothHours} saat",late)
        };
    })];

    public CampResult Care(string id)
    {
        if(CareActs().FirstOrDefault(x=>x.Id==id) is not { } act)return new("Sarılacak derin yaran yok. Hiçbir şey harcanmadı.");
        if(act.Block!="")return new(act.Block+".");
        string kind=id.Split(':')[0];
        var part=Enum.Parse<BodyPart>(id.Split(':')[1]);
        var n=Current;
        var item=kind switch { "bandage"=>Bandage,"herb"=>Herb,_=>null };
        if(item!=null)s.Player.Inventory.Remove(item);
        Pass(kind switch { "bandage"=>0,"herb"=>1,_=>ClothHours });
        var wound=s.Player.Injuries.Tend(part,kind=="herb"?HerbHours:0)!;
        Store(n);
        return new($"{(item==null?"Kumaşı kaynatıp sıktın.":item.Name+" harcandı.")} {wound.Name}: {wound.Effect}. {wound.Remedy}.");
    }

    // Uyku planında görünen satır. Aynı kural geceyi de kapatır.
    public string WoundText(string plan)
    {
        var list=s.Player.Injuries.All;
        if(list.Count==0)return "";
        int slept=Length(plan)+(Freezing?Injuries.RestBonus/2:Injuries.RestBonus)+Faith.WoundHours(s,Now+Length(plan));
        return string.Join(" ",list.Select(w=>w.Open?$"{w.Name} sarılmadan iyileşmez.":w.Left<=slept?$"{w.Name} bu gece kapanır.":$"{w.Name}: sabaha {w.Left-slept} saat kalır."));
    }
}

// Şifacı ve tapınak. Can yenilemek eski fiyatındadır, yara tedavisi ayrı seçilir ve yarayı hemen kapatır.
public static class Healer
{
    public const int Price=4, Healing=8;
    public static int Cost(Injury wound)=>6*wound.Level;
    public static bool Treat(GameSession s,BodyPart part,out string message)
    {
        var p=s.Player;
        if(p.Injuries.At(part) is not { } wound) { message="Tedavi edilecek yara yok. Şifacı altın almadı."; return false; }
        int cost=Cost(wound);
        if(p.Gold<cost) { message=$"{cost-p.Gold} altın eksik. Kampta yaranı bedava sarabilirsin."; return false; }
        p.Gold-=cost;
        p.Injuries.Heal(part);
        message=$"{wound.Name} iyileşti. {cost} altın ödedin.";
        return true;
    }
    public static bool Heal(GameSession s,out string message)
    {
        var p=s.Player;
        if(p.Health==p.MaxHealth) { message=p.Injuries.Any?"Canın dolu. Yaranın tedavisi ayrı ücretlidir, kampta bedava sarılır.":"Canın dolu. Şifacı altın almadı."; return false; }
        if(p.Gold<Price) { message=$"Bunun için {Price} altın gerekiyor."; return false; }
        int before=p.Health;
        p.Gold-=Price;
        p.Heal(Healing);
        message=$"Canın yenilendi. +{p.Health-before} CAN · {p.Gold} altın kaldı.";
        return true;
    }
}
