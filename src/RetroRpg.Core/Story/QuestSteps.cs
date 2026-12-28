using RetroRpg.Core.Common;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

// Bölge görevlerinin kayıttaki hedefi tektir. Günlük, o hedefin içinde şu an ne yapılacağını buradan okur.
// Boş dönerse hedefin kendi metni geçerlidir. Burada hiçbir şey değiştirilmez.
public static class QuestSteps
{
    public static string For(GameSession s, Quest quest) => quest.Status != QuestStatus.Active ? "" : quest.Id switch
    {
        SlateMines.Shift => Mine(s),
        AshHighlands.Main => Ash(s),
        GlacierMonastery.Main => Post(s),
        FrostpinePass.Main => Pine(s),
        LanternSpur.Main => Lamp(s),
        BirchFord.Main => Ford(s),
        BellQuest.Key => Bell(s),
        FlourCartQuest.Key => Deadline.Find("flour:due") is var due && due.Running(s) && quest.ActiveObjective is { } goal ? $"{goal.Text} Fırındaki un {due.LeftText(s)} daha yeter." : "",
        ThirdVerse.Key => Verse(s),
        RootsQuest.Key => Roots(s, quest),
        _ => ""
    };

    private static bool Seen(GameSession s, string id) => s.Story.HasCompleted(id);
    private static bool Open(GameSession s, params string[] ids) => ids.Any(s.Story.IsActive);

    private static string Mine(GameSession s) => !Seen(s, "mine-arrival") ? ""
        : Seen(s, "mine-rescue") ? "Ocağın girişine dön. Grum’a neler yaptığını anlat, sonra ücretini al ya da ailelere bırak."
        : SlateMines.IsClear(s) ? "Çan salonunun kapısı açıldı. Oraya dön, madencileri dışarı çıkar."
        : SlateMines.HallOpen(s) ? s.Story.HasFlag("mine:silent")
            ? "Çanlar sustu. Çan salonuna dön ve Dipdiş’i yenip kapıyı aç."
            : "Girişin batısındaki çan salonuna git. Vardiya çanlarını doğru sırayla çalıp kapıyı aç. Tek hakkın var."
        : (Open(s, SlateMines.Lift), Open(s, SlateMines.Goat)) switch
        {
            (true, true) => "Güney vincindeki Runa’yı indir, ray makasında vagonu durdur. İkisi bitince sarnıçtaki kâtip Brynna’ya git.",
            (true, false) => "Güney vincindeki Runa’yı kafesten indir. Sonra sarnıçtaki kâtip Brynna’ya git.",
            (false, true) => "Kuzeydeki ray makasına git ve vagonu durdur. Sonra sarnıçtaki kâtip Brynna’ya git.",
            _ => "Ocağın sarnıcına git ve kâtip Brynna’yla konuş. Çan salonuna inen yolu o açacak."
        };

    // Yolda da kalan süre yazar. Süre yoksa hedefin kendi metni geçerlidir.
    private static string Ash(GameSession s)
    {
        if (!s.Story.HasFlag("ash:met")) return AshHighlands.Ticking(s) ? $"Kül Yaylası’ndaki iskeleye git ve salcı Rhea’yı bul. Bendin yıkılmasına {AshHighlands.LeftText(s)} kaldı." : "";
        if (AshHighlands.Ended(s)) return "Kül Yaylası’ndaki iskeleye dön. Köy yerinde duruyor, Rhea’yla hesabı kapat.";
        string step = AshHighlands.CanTravel(s) ? (Open(s, AshHighlands.Kiln), Open(s, AshHighlands.Tower)) switch
            {
                (true, true) => "Vesper’den is camını, Orvek’ten zinciri al.",
                (true, false) => "Vesper’den is camını al.",
                (false, true) => "Orvek’ten zinciri al.",
                _ => "Okulun duvarındaki eski planı bul."
            }
            : !s.Story.HasFlag("ash:rhea") ? "Üç iş de bitti. Herkesi sala bindir."
            : "Bende çık ve eski kanalın üç kapağını aç.";
        return $"İskelede ÇEVREYİ ARA. {step} Bendin yıkılmasına {AshHighlands.LeftText(s)} kaldı.";
    }

    private static string Post(GameSession s)
    {
        if (!s.Story.HasFlag("post:dawn")) return "";
        if (GlacierMonastery.Ended(s)) return "Buzul Manastırı’nda Yrsa’nın yanına dön ve hesabı kapat.";
        int left = PostDesk.People.Count(s.Story.IsActive);
        return left == 0 ? "Manastırda ÇEVREYİ ARA. Köprüde duran devle görüş, un yolunu aç."
            : $"Manastırda ÇEVREYİ ARA ve mektupları dağıtmayı sürdür. Kalan mektup: {left}." +
              (GlacierMonastery.Ticking(s) ? $" Mumu kırmızı olan acele, çanın çalmasına {GlacierMonastery.HoursLeft(s)} saat kaldı." : "");
    }

    private static string Pine(GameSession s) => !s.Story.HasFlag("pine:met") ? ""
        : s.Story.HasFlag("pine:end") ? "Ayazçam Geçidi’nde Haldor’un yanına dön ve hesabı kapat."
        : !FrostpinePass.EveningOver(s) ? "Geçitte ÇEVREYİ ARA. " + ((Open(s, FrostpinePass.Scarf), Open(s, FrostpinePass.Hunters)) switch
            {
                (true, true) => "Şafaktan önce hem terzi Freya’ya hem avcıların kampına uğra.",
                (true, false) => "Şafaktan önce terzi Freya’ya uğra.",
                _ => "Şafaktan önce avcıların kampına in."
            })
        : SledRun.Turn(s) < 5 ? $"Geçitte ÇEVREYİ ARA ve kızağa bin. Rampayı aşmak için beş bayraktan en az {(FrostpinePass.Needed(s) == 3 ? "üçü" : "dördü")} gerek."
        : "Geçitte ÇEVREYİ ARA. Yavrunun annesi sırtta bekliyor.";

    private static string Roots(GameSession s, Quest quest) =>
        Deadline.Find("kok:due") is var due && due.Running(s) && quest.ActiveObjective is { } goal ? $"{goal.Text} Kalan süre: {due.LeftText(s)}." : "";

    private static string Bell(GameSession s)
    {
        if (s.Story.Quest(BellQuest.Key).ActiveObjective?.Id != "pier") return "";
        string step = !s.Story.HasFlag("bell:safe") ? "Küçük İskele’ye git. Kayıkla çan kulesine geç, Tomas ile Milo’yu bul."
            : "Küçük İskele’de ÇEVREYİ ARA ile çan kulesine dön ve iki adamın sesini geri al.";
        return step + (Deadline.Find("bell:due") is var due && due.Running(s) ? $" Değirmen taşı {due.LeftText(s)} daha dayanır." : "");
    }

    private static string Lamp(GameSession s)
    {
        if (!s.Story.HasFlag("lamp:met")) return "";
        if (s.Story.HasFlag("lamp:end")) return "Fenerli Maden’de Nixie’nin yanına dön ve hesabı kapat.";
        string left = $" Kapağın dayanacağı süre: {Deadline.Find("lamp:due").LeftText(s)}.";
        string dark = s.Story.IsActive(LanternSpur.Square) ? "üstteki meydana" : s.Story.IsActive(LanternSpur.Office) ? "sağdaki saymanlığa" : s.Story.IsActive(LanternSpur.Nest) ? "alttaki örümcek yuvasına" : "";
        return (dark != "" ? $"Madende ÇEVREYİ ARA ile ayna düzeneğine dön ve öğle ışığını {dark} ulaştır."
            : "Madende ÇEVREYİ ARA. Demir kapağı aç, dibinde dev bir örümcek bekliyor.") + left;
    }

    private static string Ford(GameSession s) => !Seen(s, "ford-arrival") ? ""
        : s.Story.HasFlag("ford:end") ? "Akhuş Köprüsü’nde Mabel’e nöbeti devret ve yevmiyeni al."
        : Open(s, BirchFord.Cheese, BirchFord.Boots, BirchFord.Coffin, BirchFord.Baron)
            ? "Köprüde ÇEVREYİ ARA ile nöbete dön. Sıradaki yolcunun ifadesini, yükünü ve tarifeyi okuyup karar ver."
            : "Köprüde ÇEVREYİ ARA. Baronun kâtibi köprü defterini saymaya geldi.";

    // Kayıt bürosu ile kamaradaki kanıtlar MEKÂNLAR'dan bulunur, sayım ondan sonra yapılır.
    private static string Verse(GameSession s)
    {
        if (!ThirdVerse.At(s, "count")) return "";
        bool chart = ThirdVerse.Has(s, "chart"), slip = ThirdVerse.Has(s, "slip");
        if (chart && slip) return "Mercan Köprüleri’nde ÇEVREYİ ARA. Bulduğun kayıtlara göre denize kaç sandık atıldığını söyle.";
        string left = chart ? "Kaptanın kamarasında satış fişini" : slip ? "Yük kayıt bürosunda çizelgeyi"
            : "Yük kayıt bürosunda çizelgeyi, kaptanın kamarasında satış fişini";
        return $"Mercan Köprüleri’nde MEKÂNLAR’ı aç. {left} ara.";
    }
}
