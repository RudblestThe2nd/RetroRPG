using System.Globalization;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Sabahın karşılığı. Hepsi küçüktür ve bir kez işler.
public enum DreamGift { None, Calm, Longer, Wounds, Weather, Place, Herb, Lesson, Secrets }

public sealed record DreamChoice(string Id, string Label, string Text, DreamGift Gift);

// Kamp gecesinin sonunda görülen kısa düş. God boşsa kimden geldiği belli değildir ve herkese gelebilir.
public sealed record FaithDream(string Id, string God, string Title, string Picture, Func<GameSession, bool> When, string[] Pages, DreamChoice[] Choices);

// Düş uykunun kendisine dokunmaz. Gecenin olayı önce yaşanır, uyku her zamanki gibi biter, düş en son görülür.
public static partial class Faith
{
    public const int DreamGap = 72;
    private const string DreamKey = "faith:dream", OfferKey = "faith:offer";
    public const string Wake = "wake";

    public static readonly FaithDream[] Dreams =
    [
        new("court", "aharon", "Gölgenin davası", "06/mahkeme-bg", _ => true,
            ["Gölgen seni mahkemeye vermiş. Kumdan bir salon, kumdan üç koltuk. Güneş tavanda asılı, kimse yerinden kımıldamıyor.",
             "Gölgen konuşuyor, senin sesinle, biraz daha yorgun. “Hep arkasından yürüdüm” diyor. “Bir kere dönüp bakmadı.”"],
            [new("look", "Dön, ona bak", "Baktın. O da baktı. İkiniz aynı anda özür dilediniz, hangisinin sanık olduğu belli olmadı.", DreamGift.Longer),
             new("admit", "“Haklı” de", "Koltuklar boşaldı. Güneş bir adım yana çekildi, gölgen ilk kez oturdu.", DreamGift.Calm)]),
        new("ward", "nymera", "Uzun koğuş", "08/konukevi-bg", _ => true,
            ["Ucu görünmeyen bir koğuş. Her yatağın yanında bir sandalye, her sandalyede biri var. Örgü ören, elma soyan, uyuklayan.",
             "En sondaki sandalye boş. Yatakta kimse yok, yorgan ılık. Başucundaki kâğıtta senin yazınla tek kelime: “Geliyorum.”"],
            [new("sit", "Sandalyeye otur", "Oturdun. Beklemek sandığından hafifmiş. Kimin geldiğini görmeden uyandın, ama geldi.", DreamGift.Wounds),
             new("door", "Kapıyı aralık bırak", "Kapıyı araladın. Koridordan sıcak ekmek kokusu geldi, bir de ayak sesi. Tanıdıktı.", DreamGift.Calm)]),
        new("helmet", "tharok", "Ateşin öbür yanı", "03/magara-bg", _ => true,
            ["Bir ateş, iki kütük. Karşındaki miğferini çıkarmıyor. “Beni yendin” diyor. “Ya da ben seni. Sıra karıştı.”",
             "Elinde kırık bir kılıç var. Öbür yarısı sende. İkisi birbirine oturmuyor, ama ikisi de ılık."],
            [new("give", "Yarısını ona ver", "“Şimdi bir kılıcım var, senin de bir hikâyen” dedi ve güldü. Miğferin içi boştu, gülüş yine de oradan geldi.", DreamGift.Longer),
             new("water", "Suyunu paylaş", "İçti. Su miğferin altından ateşe döküldü. Ateş sönmedi, teşekkür eder gibi çıtırdadı.", DreamGift.Wounds)]),
        new("roots", "sylvaera", "Toprağın altındaki sofra", "06/kok-bg", _ => true,
            ["Toprağın altındasın ve korkmuyorsun. Kökler senin hakkında konuşuyor. “Daha olmamış” diyor biri. “Olur” diyor öbürü.",
             "Bir köstebek önüne tabak koyuyor. Tabakta geçen yılın bütün yaprakları var."],
            [new("eat", "Ye", "Tadı yağmur gibiydi. Karnın yeşil yeşil guruldadı.", DreamGift.Herb),
             new("listen", "Kökleri dinle", "Biri adını söyledi, ucu açık kalan bir kelime gibi. Cümle bitmeden sabah oldu.", DreamGift.Longer)]),
        new("answers", "vaelith", "Cevaplar kitabı", "08/kitap-bg", _ => true,
            ["Kitabın her sayfasında bir cevap var. “Yedi.” “Soğan.” “Hayır, soldaki.” Bütün sorular koparılmış.",
             "Son sayfada senin yüzünle biri oturuyor, gözlüğünü siliyor. “Sorular sendeymiş” diyor."],
            [new("seven", "“Yedi”nin sorusunu sor", "“Kaç kere denedin?” dedin. Kitap memnun kapandı.", DreamGift.Lesson),
             new("blank", "Bir sayfayı boş bırak", "Boş sayfa kendini yazmaya başladı. İlk kelimesi seninkiydi, gerisini okuyamadan uyandın.", DreamGift.Longer)]),
        new("table", "morveth", "Maskeli sofra", "07/yoklama-bg", _ => true,
            ["Kalabalık bir sofra. Herkesin yüzünde senin yüzün var. Bir tek sende yok, ama bunu söylemek ayıp olur.",
             "Yanındaki sen eğiliyor. “Şu karşıdaki ben değilim” diye fısıldıyor. Doğru söylüyor gibi."],
            [new("same", "“Ben de değilim” de", "Bütün sofra rahatladı. Biri ekmeği böldü, biri kim olduğunu itiraf etti, kimse dinlemedi.", DreamGift.Secrets),
             new("lend", "Maskeni karşıdakine uzat", "Aldı, taktı, kalkıp gitti. Nereye gittiyse orada artık sen varsın.", DreamGift.Longer)]),
        new("ship", "eryndra", "Ovada yüzen gemi", "07/mavi-bg", _ => true,
            ["Bir gemi otların üstünde yüzüyor. Omurgası toprağa değmiyor, başaklar iki yana açılıyor. Dümende kimse yok, tavuk var.",
             "Tavuk sana bakıyor. “Rota?” der gibi."],
            [new("shore", "Parmağınla ufku göster", "Gemi döndü. Uyandığında avucunda tuz vardı, aklında da bir yer adı.", DreamGift.Place),
             new("hen", "Dümeni tavuğa bırak", "Hiç yanılmadı. Nereye gittiğinizi bilmiyorsun ama vardınız.", DreamGift.Longer)]),
        new("reader", "chronar", "Yarını okuyan çocuk", "07/cocuk-bg", _ => true,
            ["Bir çocuk yüksek sesle günlük okuyor. Günlük senin. Tarih yarının.",
             "“Burayı okuyamadım” diyor, parmağını satırın üstüne koyup. “Hava mı yazıyor, hata mı?”"],
            [new("sky", "“Hava” de", "“O zaman tamam” dedi ve satırı okudu.", DreamGift.Weather),
             new("slip", "“Hata” de", "Satırı sildi, kırıntısını üfledi. Yarın biraz daha açık kaldı.", DreamGift.Calm)]),

        // ---- Kimden geldiği belli olmayanlar ----
        new("ashes", "", "Yürüyen ağaç", "06/oyma-bg", s => RootsQuest.Result(s) == RootsQuest.Burn,
            ["Bir ağaç ovada yürüyor. Dalları yanık, gövdesinde kapılar var. Kapılar açılıp kapanıyor, içeride biri sofra topluyor.",
             "Tam önünde duruyor. Bir kapıdan küçük bir el çıkıyor, avucunu açıyor. Bir kozalak."],
            [new("take", "Kozalağı al", "Sıcaktı. Bazı kozalaklar yalnız yangında açılır. Bunu uykunda bile biliyordun.", DreamGift.Herb),
             new("knock", "Kapıyı üç kere çal", "İçeriden “Gir” dediler. Girdin. Sabah oldu.", DreamGift.Calm)]),
        new("school", "", "Suyun altında ders", "05/kulsinif-bg", s => Done(s, BellQuest.Key),
            ["Suyun altında bir okul. Zil çalınca kabarcık çıkıyor. Öğretmen yoklama alıyor, herkes elini kaldırıyor, ses yok.",
             "Sıra sana geliyor. Ağzını açarsan su dolar, bunu biliyorsun."],
            [new("hand", "Elini kaldır", "Öğretmen adının yanına küçük bir çan çizdi. Teneffüse kadar gülümsedi.", DreamGift.Calm),
             new("speak", "“Buradayım” de", "Su dolmadı. Bütün sınıf döndü, sana baktı, alkışladı. Alkış da kabarcıktı.", DreamGift.Lesson)]),
        new("rollcall", "", "Yoklama", "05/muhur-bg", s => s.Story.Quest(StoryCatalog.PatrolQuest).Status is QuestStatus.Completed or QuestStatus.Failed,
            ["Haritada olmayan bir yolda bir bölük yürüyor. Çavuş ad okuyor. Her adda bir çift çizme duruyor.",
             "Son ad seninki. Çizmenin bağı çözülmüş."],
            [new("here", "“Burada!”", "“Rahat” dedi çavuş. Çizmeler çıkarıldı, yan yana dizildi. Hepsi kuruydu.", DreamGift.Wounds),
             new("lace", "Önce bağcığını bağla", "Bağladın. Çavuş bekledi, bütün bölük bekledi. Kimse acele etmedi.", DreamGift.Calm)]),
        new("doors", "", "Sekiz kapı", "06/vana-bg", s => Current(s) == "" && VisitCount(s) >= 3,
            ["Sekiz kapılı bir avlu. Hepsi aralık, hiçbiri çağırmıyor. Ortada bir semaver kaynıyor, başında kimse yok.",
             "Duvarda bir yazı var: “Çay herkesedir. Bardağını yıka.”"],
            [new("tea", "Çay doldur", "Sekiz kapıdan sekiz rüzgâr girdi, çayı aynı anda soğuttu. Yine de içtin. Kimse sana ne olduğunu sormadı.", DreamGift.Calm),
             new("wash", "Bardakları yıka", "Yıkadıkça çoğaldılar. Yanında biri kuruluyordu. Yüzüne bakmadın, o da sana bakmadı. İyi anlaştınız.", DreamGift.Lesson)])
    ];

    // ---- Kamptaki taş ----
    // İnanan oyuncu taşın yanına küçük bir şey bırakır, o gece kendi tanrısından bir düş gelebilir. Eşya harcanmaz.
    public static bool Offered(GameSession s) => s.Flags.ContainsKey(OfferKey);
    public static string Offer(GameSession s)
    {
        if (Offered(s)) return "Bıraktığın yerinde duruyor.";
        s.Flags[OfferKey] = "1";
        return Current(s) is { Length: > 0 } god ? Find(god).CampGift : "Taşı düzelttin, üstündeki toprağı sildin. O sana bir şey sormadı, sen de ona. İyi anlaştınız.";
    }

    // ---- Düşün gelmesi ----
    private static bool Seen(GameSession s, FaithDream dream) => s.Flags.ContainsKey("faith:dreamed:" + dream.Id);
    public static FaithDream? Due(GameSession s)
    {
        if (s.Story.IsFinished || s.Flags.ContainsKey(DreamKey)) return null;
        if (s.Flags.ContainsKey("faith:dream:last") && Now(s) - Number(s, "faith:dream:last") < DreamGap) return null;
        var waiting = Dreams.Where(x => !Seen(s, x) && x.When(s)).ToArray();
        return (Offered(s) && Vow(s) is { } vow ? waiting.FirstOrDefault(x => x.God == vow.God) : null) ?? waiting.FirstOrDefault(x => x.God == "");
    }
    public static string NightHint(GameSession s) => Due(s) is null ? "" : "Göz kapakların ağır, bu gece bir düş gelebilir.";

    // Tamamlanan uykunun sonunda bir kez çağrılır. Kâbus gören o gece başka düş görmez, bekleyen düş ertesi geceye kalır.
    internal static void Slept(GameSession s, bool nightmare)
    {
        if (nightmare) return;
        if (Due(s) is { } dream)
        {
            s.Flags[DreamKey] = dream.Id;
            s.Flags["faith:dream:last"] = Now(s).ToString();
        }
        s.Flags.Remove(OfferKey);
    }

    // Görülmekte olan düş. Oyun bu sırada kapanırsa kayıt aynı düşle açılır.
    public static FaithDream? Dreaming(GameSession s) => s.Flags.TryGetValue(DreamKey, out string? id) ? Dreams.FirstOrDefault(x => x.Id == id) : null;

    public static string Answer(GameSession s, string choice)
    {
        if (Dreaming(s) is not { } dream) return "";
        var picked = dream.Choices.FirstOrDefault(x => x.Id == choice);
        s.Flags.Remove(DreamKey);
        s.Flags["faith:dreamed:" + dream.Id] = picked?.Id ?? Wake;
        return picked is null ? "Uyandın. Düş parmaklarının arasından kaydı, geriye bir tek tadı kaldı." : $"{picked.Text}\n{Morning(s, picked.Gift)}";
    }

    // Seçmeden önce görünmez, sabah ne olduğu tek satırda yazar.
    private static string Morning(GameSession s, DreamGift gift)
    {
        switch (gift)
        {
            case DreamGift.Longer when Vow(s) is { } vow:
                Write(s, VowKey, vow with { Until = vow.Until + 24 });
                return $"Sabah: {Find(vow.God).Favor} 24 saat uzadı.";
            case DreamGift.Wounds when s.Player.Injuries.All.Any(x => !x.Open):
                s.Player.Injuries.Pass(12);
                return "Sabah: yaraların 12 saat daha iyileşmiş.";
            case DreamGift.Weather: return "Sabah: " + Tomorrow(s);
            case DreamGift.Place when All.FirstOrDefault(x => !Knows(s, x.Id)) is { } god:
                Learn(s, god.Id);
                return $"Sabah: {Of(god.Id)} tapınağını biliyorsun. {god.Place}.";
            case DreamGift.Herb:
                s.Player.Inventory.Add(new Consumable("Şifalı Ot", 6, .2, 4));
                return "Sabah: başucunda bir demet şifalı ot bitmiş. +1 Şifalı Ot.";
            case DreamGift.Lesson:
                bool rose = s.Player.AddExperience(8) > 0;
                return "Sabah: +8 TP." + (rose ? " Seviye atladın." : "");
            case DreamGift.Secrets: return "Sabah: " + Whispers(s);
            default:
                Soothe(s, 48);
                return "Sabah: iki gün boyunca kâbus gelmez.";
        }
    }

    // Yarının havası gerçekten hesaplanan havadır.
    private static string Tomorrow(GameSession s)
    {
        string Air(int ahead) => s.Weather.At(s.CurrentHex, Now(s) + ahead).Name.ToLower(CultureInfo.GetCultureInfo("tr-TR"));
        int storm = Enumerable.Range(1, 48).FirstOrDefault(x => s.Weather.At(s.CurrentHex, Now(s) + x).Severe);
        return $"yarın bu saatte burada hava {Air(24)}. " + (storm > 0 ? $"{storm} saat sonra {Air(storm)} var." : "İki gün ağır hava yok.");
    }

    // Hesabı açık olan oyuncu, dosyasının gerçekten ne durumda olduğunu öğrenir.
    private static string Whispers(GameSession s)
    {
        foreach (string town in JusticeData.Current.Towns.Keys) s.Justice.Learn(town);
        return s.Justice.Cases.LastOrDefault(x => x.Stage != CrimeStage.Closed) is { } open
            ? $"{Justice.Title(open)}. {s.Justice.Status(open)}" : "hiçbir yerde senin adın fısıldanmıyor.";
    }
}
