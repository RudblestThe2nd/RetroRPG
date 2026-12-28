using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Dört finalin altına eklenen kişisel sonuçlar. Final koşullarına bakmaz, onları değiştirmez.
// Ölen ve ayrılan kişi yanındaymış gibi anlatılmaz.
public static class CompanionEpilogue
{
    public sealed record Line(CompanionData Who, string Text);

    public static Line[] For(GameSession s, string ending)
    {
        var lines = s.Companions.All.Where(x => x.State != CompanionState.Unmet)
            .Select(x => new Line(x.Data, x.Id == CompanionCatalog.Edda ? Edda(s, x, ending) : Yurien(s, x, ending))).ToArray();
        return lines;
    }

    // İkisi de sonuna kadar yanındaysa ortak satır.
    public static string Pair(GameSession s) => s.Companions.Fellowship.Count < 2 ? ""
        : s.Companions.Rift ? "Edda ile Yurien bir daha aynı ateşe oturmadı. Tuzu ikisi de hâlâ ötekinden bekliyor."
        : "Haftada bir gün aynı tencereden yiyorlar. Dibini kimin alacağı hâlâ çözülmedi.";

    private static string Join(params string[] parts) => string.Join(" ", parts.Where(x => x != ""));

    private static string Edda(GameSession s, Companion c, string ending)
    {
        string end = CompanionQuests.RollEnd(s);
        string book = end == CompanionQuests.Alone ? "Yoklama defterini Dunn tutuyor. Onuncu satıra onun adını yazmış."
            : s.Companions.Keepsake(c.Data) is not null ? "Yoklama defteri hâlâ sende. Dokuz ad okunmayı bekliyor." : "";
        switch (c.State)
        {
            case CompanionState.Dead:
                return Join("Edda Hale o yolda kaldı. Mezarının başında bir çekiç duruyor, sapı kuzeye dönük. Yoldan geçenler kapı sanıp önünde bir an bekliyormuş.", book);
            case CompanionState.Betrayed:
                return Join("Edda seni nöbetçiye anlattığı günden sonra karşına çıkmadı. Kızılburç’ta her sabah yedide biri hâlâ yoklama okuyormuş.", book);
            case CompanionState.Gone:
                return Join("Edda’dan bir daha haber almadın. Senin kâseni ocağın yanında bırakmıştı, onu hâlâ taşıyorsun.", book);
            case CompanionState.Left or CompanionState.Offered:
                return Join("Edda sen kuledeyken Kızılburç kapısındaydı. Haberi bir ulaktan aldı, deftere geçirdi, altını cetvelle çizdi.", book);
        }
        return Join(ending switch
        {
            EndingRules.Restore => "Yollar dönünce Edda o yolu baştan sona yürüdü. Her taşta bir ad okudu.",
            EndingRules.Share => "Geçit nöbetlerini kuran mecliste Edda’nın da bir masası var. Üstünde yalnız bir cetvel duruyor.",
            EndingRules.Destroy => "Yol ağı çökünce haberi atla taşıyan ilk birliği Edda kurdu. Dokuz kişiyle başladı.",
            _ => "Edda kulenin kapısında duruyor. İçeri gireni yazıyor. Çıkmayanı da."
        }, end switch
        {
            CompanionQuests.Law => "Dunn hücreden çıktığı gün kapıda bir kâse sıcak çorba buldu.",
            CompanionQuests.Mercy => "Altın Liman’dan her bahar bir mektup geliyor. D’leri ters.",
            CompanionQuests.Lost => "Her ay başı Altın Liman’a yarım maaşını yolluyor. Kızıl saçlı bir çocuk o parayla okula başladı.",
            CompanionQuests.Order => "Çavuş şeridi defterin arasında. Soran olursa “kârdayım” diyor.",
            _ => "Defterindeki dokuz adın hâlâ yüzü yok. Yine de her sabah okuyor."
        }, !s.Companions.Has("edda:knows") ? "" : s.Companions.Note("notebook") switch
        {
            "keep" => "Marcus’un defteri onun sandığında, iki düğümle bağlı.",
            "tell" => "Marcus’un defteri okunduğu gün kapıda o durdu. Bu kez içeride ne olduğunu biliyordu.",
            "wait" => "Marcus’un defterini ayda bir açıyor, bir satır okuyor, kapatıyor.",
            _ => ""
        }, s.Companions.Near == c ? "Evinizin kapısında iki sürgü var. İkisini de takmayı unutuyor." : "");
    }

    private static string Yurien(GameSession s, Companion c, string ending)
    {
        string end = CompanionQuests.BottleEnd(s);
        string bottle = end == CompanionQuests.Alone ? "Sazlık’ta bir pencerede iki şişe yan yana duruyor. Kapının sürgüsü artık takılı."
            : s.Companions.Keepsake(c.Data) is not null ? "Etiketsiz şişe hâlâ sende. Sazlık’ta bir kapı hâlâ aralık." : "";
        switch (c.State)
        {
            case CompanionState.Dead:
                return Join("Yurien Aevaris hastasını beklerken öldü. Taşına bağladığın kâğıt ilk yağmurda silindi. Sonra biri yenisini bağlamış. Kim olduğunu öğrenemedin.", bottle);
            case CompanionState.Betrayed or CompanionState.Gone:
                return Join("Yurien’i bir daha görmedin. Bazı hanlarda şişelerin boynunda kâğıtlar varmış. Yazısı eğikmiş.", bottle);
            case CompanionState.Left or CompanionState.Offered:
                return Join("Yurien haberi Yeşilgeçit Hanı’nda, sirke rafının yanında aldı. O gece raftaki her şeye yeni tarih atmış.", bottle);
        }
        return Join(ending switch
        {
            EndingRules.Restore => "Vadi haritaya döndü. Yurien düzlükte bir gece kaldı. Dönüşte cebinde hiç kâğıt yoktu.",
            EndingRules.Share => "Taşların çevresine kurulan şifahanelerde her yatağın yanında boş bir sandalye var. Hepsini Yurien dizdi.",
            EndingRules.Destroy => "Mercek kırılınca vadi bir daha bulunamadı. Yurien yerini bir kâğıda yazdı, kâğıdı bir çocuğa verdi.",
            _ => "Yurien kulenin her basamağına bir kâğıt bağladı. Sonuncusunda “yeter” yazıyor."
        }, end switch
        {
            CompanionQuests.School => "Sazlık’ta her sabah on iki çocuk bir ot kokluyor. Masanın ayağı düzeldi.",
            CompanionQuests.Road => "Her handa bir şişenin boynunda bir tarif asılı. Hancılar okumazmış. Okuyorlar.",
            CompanionQuests.Grief => "Artık her şişenin yazısını üç yere birden yazıyor. Kâğıda, cama, mantarın altına.",
            CompanionQuests.Unsaid => "Sazlık yolunun başına üç kere gitti, üçünde de döndü.",
            _ => "Etiketsiz şişe çantasının dibinde. Yarın gidecek."
        }, !s.Companions.Has("hand") ? "" : s.Story.VaelorState switch
        {
            VaelorState.Killed => "Vaelor’un taşına tek satır yazdı. “Çocukların dinlenebileceği düzlük.”",
            VaelorState.Persuaded => "Vaelor’un yeni haritalarını ilk o okuyor. Bazen bir satırın altını çiziyor.",
            VaelorState.Imprisoned => "Ayda bir kuleye çıkıyor, Vaelor’un kapısında o satırı heceleyerek okuyor.",
            _ => ""
        }, s.Companions.Near == c ? "Yılların kısa, onunkiler uzun. Bunu bir kâğıda yazdı, sonra yaktı." : "");
    }
}
