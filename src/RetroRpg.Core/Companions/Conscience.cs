using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Seçimden önce gösterilen itiraz. Cost: oyuncu yine de yaparsa kaybedeceği güven. Warning: güvenden ayrı, bilinen sonuç.
// Blocks: kişi araya girer, o yanındayken bu iş olmaz.
public sealed record CompanionObjection(Companion Who, string Line, int Cost, string Warning = "", bool Blocks = false);

// Yoldaşların neye karşı çıktığı ve neyi beğendiği. Kişi yalnız yanında yürürken gördüğünü bilir.
// Kampta kalanın bir suçu öğrenmesi için resmî bildirimin bulunulan yere ulaşması gerekir.
public static class Conscience
{
    public const string Threat = "threat";
    public const int ThreatCost = 10, CrimeCost = 10, InterveneTrust = 30;
    public static string Crime(string kind) => "crime:" + kind;

    private sealed record View(string Who, int Trust, string Line);
    private static View E(int trust, string line) => new(CompanionCatalog.Edda, trust, line);
    private static View Y(int trust, string line) => new(CompanionCatalog.Yurien, trust, line);

    // Hikâye seçimleri “olay/seçenek” anahtarıyla yazılır. Eksi değer itirazdır ve seçimden önce görünür.
    private static readonly Dictionary<string, View[]> Choices = new()
    {
        ["waystone-root-activation/cleanse"] = [Y(5, "“Suyun rengi değişti. İyi renk.”")],
        ["waystone-root-activation/seize"] = [E(-6, "“O taş bizim değil. Köyün.”"), Y(-6, "“Ruhları dinlemeden mi alacağız?”")],
        ["waystone-sky-activation/protect"] = [E(6, "“Nöbet dediğin böyle tutulur.”")],
        ["waystone-sky-activation/seize"] = [E(-6, "“Muhafızı öldürüp taşı almak nöbet değil, soygun.”")],
        ["waystone-sun-activation/share"] = [E(4, "“İki imza, bir yol. Temiz iş.”"), Y(4, "“İki şehir aynı testiden içecek. Güzel.”")],
        ["waystone-sun-activation/steal"] = [E(-12, "“İlk şartımı hatırlıyor musun? Ben hatırlıyorum.”"), Y(-3, "“Sabah iki şehir birbirini suçlayacak.”")],
        ["corrupted-refugees/remember"] = [E(5, "“Adları deftere de yazdım.”"), Y(6, "“Bir ad, bir yudum su gibidir. Bazen daha çok.”")],
        ["corrupted-refugees/share"] = [Y(5, "“Sıcak çorba hiçbir hastalığı iyi etmez. Yine de verin.”")],
        ["corrupted-refugees/pass"] = [E(-5, "“Kendi adını unutmuş adamı yolda bırakmam ben.”"), Y(-8, "“Çantam dolu. Neden yürüyoruz?”")],
        ["lamp-dawn/share"] = [E(3, "“Işığın parası olmaz. Döşeğin de olmasın.”"), Y(4, "“Karanlıkta oturanın gözü değil, içi yorulur. İyi bıraktınız.”")],
        ["lamp-debt/share"] = [E(3, "“Orin’in kızına gidecek. Orada kalsın.”"), Y(4, "“O eve bu akşam ben de uğrayacağım. Yalnız uğrarım.”")],
        ["lamp-office/deal"] = [E(-6, "“Makbuz delildi. Delili sattın.”"), Y(-4, "“Örümcek itiraz edemez diye mi? Ben ederim.”")],
        ["ford-close/share"] = [E(3, "“Nöbet tuttun, karnını da onlar doyursun demedin. Güzel.”"), Y(4, "“Kırk kişilik katık eder bu.”")],
        ["ford-verdict/take"] = [E(-10, "“Rüşvetin makbuzu olmaz. Ama şahidi olur. Ben gördüm.”"), Y(-5, "“O kadın sana anahtarını emanet etti.”")],
        ["bell-home/leave"] = [E(3, "“Kadın elindekinin hepsini saymıştı. Gördüm.”"), Y(4, "“O evde bu kış bir şey eksik olmasın. Olmaz artık.”")],
        ["bell-prepare/pull"] = [Y(-3, "“Yapmayın. Hatırlamak için ipe ihtiyacınız yok.”")],
        ["flour-bread/share"] = [E(3, "“On bir satır. Saydım. Hepsi temiz.”"), Y(4, "“Borcu silinen insan daha iyi uyur. İlaçtan ucuz.”")],
        ["kok-wage/share"] = [E(3, "“Şapkadaki paranın yarısı bakırdı. Saydım. Bıraktığın iyi oldu.”"), Y(4, "“Evi olmayanın yatağı olsun. Doğru sıradan başladınız.”")],
        ["flour-bridge/mill"] = [E(4, "“Kimse aç kalmıyor. Doğru hesap.”")],
        ["kok-rescue/leave"] = [E(-10, "“Çatıda üç kişi var. Saydım. Üç.”"), Y(-10, "“Kayık boş dönüyor. Bizim bir yerimiz daha vardı.”")],
        ["kok-sure-burn/do"] = [Y(-8, "“Ormanın hatırladıklarını bir daha kimse yazamaz.”")],
        ["kok-sure-boats/do"] = [E(3, "“Ev taşınır. Adam taşınmazsa zor.”")],
        ["kok-sure-forget/do"] = [Y(-6, "“Unutturmak iyileştirmek değildir. Denedim.”")],
        ["ash-dam/spill"] = [E(-4, "“Köy boş olabilir. Yine de köy.”")],
        ["bell-choice/repair"] = [Y(5, "“İki ses de sustuğu yerden sürdü. Bunu bir yere yazacağım.”")],
        ["bell-choice/break"] = [Y(-5, "“O çanda bir çocuğun sesi var.”")],
        ["house-verdict/both"] = [E(5, "“Kapıya iki kilit taktırmazlar inşallah.”"), Y(6, "“Boy çizgisi çekmişler. Yan yana.”")],
        ["house-verdict/return"] = [E(-4, "“On kuşak. Onlar da hırsız değildi.”"), Y(3, "“Babasının kapısı. Bilirim.”")],
        ["house-verdict/stay"] = [E(3, "“Belge belgedir.”"), Y(-4, "“O çizgiyi tanıdı. Gördünüz mü yüzünü?”")],
        ["verse-verdict/chest"] = [E(4, "“Kararı sahibine bırakmak zordur. İyi yaptın.”"), Y(4, "“Denizde kalan herkes için… Bunu yazayım.”")],
        ["patrol-order/rest"] = [E(8, "“Rahat dedin. Yirmi yedi yıl bekledim birinin demesini.”"), Y(4, "“Sekiz kişi uyuyacak bu gece. Ne güzel cümle.”")],
        ["verse-pay/share"] = [E(3, "“Tayfanın parasıydı, tayfada kaldı. Düz hesap.”"), Y(4, "“Pim o tencereyi bir ay kaynatır. İçine ne koyduğunu sormayın.”")],
        ["verse-overboard/dive"] = [E(5, "“Yüzme bilip bilmediğini sormadım. Sen de sormadın.”"), Y(5, "“Islak hâlinizle oturmayın. Önce ateş, sonra kahramanlık.”")],
        ["verse-verdict/deal"] = [E(-5, "“Adam altın istemedi. Adını istedi.”")],
        ["house-pay/share"] = [E(3, "“Ücretini taşa verdi. Yol düz oldu.”"), Y(4, "“İki mezara tek yol. Güzel ölçmüşsünüz.”")],
        ["ash-pay/share"] = [E(3, "“Ev dediğin birlikte onarılır.”"), Y(4, "“Ocağın yeni taşında adınız yazmayacak. Olsun, biz biliyoruz.”")],
        ["post-receipt/share"] = [E(3, "“Posta açık kalsın. Evden haber beklemek zordur.”"), Y(4, "“O döşekte biri mektup beklerken uyuyacak. İyi yaptınız.”")],
        ["pine-flight/share"] = [E(3, "“Üç aylık ekmeğini almadın adamın. Aklımda bu.”"), Y(4, "“O yatakta yolda kalan biri uyuyacak. Belki iki.”")],
        ["mine-report/share"] = [E(3, "“Pay dediğin böyle bölünür.”"), Y(4, "“Çocukların ayakkabısı olacak.”")],
        ["mine-report-cut/share"] = [E(3, "“Pay dediğin böyle bölünür.”"), Y(4, "“Çocukların ayakkabısı olacak.”")],
        ["tower-prison/name"] = [E(3, "“Ad okumanın ne işe yaradığını soranlara bunu anlatırım.”")]
    };

    public static IEnumerable<string> Keys => Choices.Keys;
    public static IEnumerable<string> Lines => Choices.Values.SelectMany(x => x).Select(x => x.Line);

    private static View[] Views(GameSession s, string key) => key.StartsWith(Threat, StringComparison.Ordinal)
        ? [Y(-ThreatCost, "“Elleri boş. Sesinizi alçaltın lütfen. Korkan insan doğruyu söylemez, kurtulmayı söyler.”")]
        : key.StartsWith("crime:", StringComparison.Ordinal)
        ? [E(-CrimeCost, "“Üç şartım vardı. Birincisi buydu.”"), Y(-3, "“Bunun sahibini yarın da göreceğiz.”")]
        : Choices.GetValueOrDefault(key, []);

    // Edda’nın kaç suça göz yumacağı. Güveniyorsa bir kez daha uyarır.
    internal static int Patience(Companion edda) => edda.Trust >= 60 ? 2 : 1;

    // Yanında yürüyenlerin itirazı. Önizlemedir, hiçbir şeyi değiştirmez.
    public static CompanionObjection[] Against(GameSession s, string key)
    {
        if (s.Companions.Party.Count == 0) return [];
        var list = new List<CompanionObjection>();
        foreach (var view in Views(s, key).Where(x => x.Trust < 0))
        {
            var c = s.Companions.Find(view.Who);
            if (!c.Walks) continue;
            bool blocks = view.Who == CompanionCatalog.Yurien && key.StartsWith(Threat, StringComparison.Ordinal) && c.Trust < InterveneTrust;
            string warning = "";
            if (blocks) warning = "Yurien araya giriyor. O yanındayken tehdit işlemez.";
            else if (view.Who == CompanionCatalog.Edda && key.StartsWith("crime:", StringComparison.Ordinal))
                warning = s.Companions.Count("edda:crimes") >= Patience(c) ? "Yaparsan Edda gruptan ayrılır ve seni nöbetçiye bildirir."
                    : "Bir kez susar. Bir daha görürse seni nöbetçiye kendi götürür.";
            else if (c.Trust + view.Trust < Companions.BreakTrust) warning = $"Güveni biter. {c.Name} ilk gece ayrılır.";
            list.Add(new(c, view.Line, -view.Trust, warning, blocks));
        }
        return [.. list];
    }

    // Oyuncu itiraza rağmen yaptı. Bedel burada bir kez ödenir.
    public static void Insist(GameSession s, string key)
    {
        // Tehdit ve suç yinelenebilir, her biri kendi numarasıyla bir kez sayılır. Hikâye seçimi zaten tektir.
        string once = key;
        if (Repeats(key))
        {
            int act = s.Companions.Count("acts") + 1;
            s.Companions.Mark("acts", act.ToString());
            once = $"{key}:{act}";
        }
        foreach (var objection in Against(s, key).Where(x => !x.Blocks))
        {
            var c = objection.Who;
            // Sabır, güven düşmeden önce ölçülür. Oyuncunun penceresinde yazan sonuç ile olan aynıdır.
            bool last = s.Companions.Count("edda:crimes") >= Patience(c);
            if (!s.Companions.ChangeTrust(c.Id, -objection.Cost, once)) continue;
            if (c.Id == CompanionCatalog.Edda && key.StartsWith("crime:", StringComparison.Ordinal)) SawCrime(s, last);
            Check(s, c);
        }
    }
    private static bool Repeats(string key) => key.StartsWith(Threat, StringComparison.Ordinal) || key.StartsWith("crime:", StringComparison.Ordinal);

    // Edda bir suçu gördü ya da duydu. Önce söyler, sınırı aşılınca gider. Uyarmadan ihanet etmez.
    private static void SawCrime(GameSession s, bool last)
    {
        s.Companions.Mark("edda:crimes", (s.Companions.Count("edda:crimes") + 1).ToString());
        if (last && s.Companions.Has("edda:warned"))
        {
            s.Companions.Mark("edda:betrays");
            s.Companions.Wait("edda-betray");
        }
        else if (!s.Companions.Has("edda:warned"))
        {
            s.Companions.Mark("edda:warned");
            s.Companions.Wait("edda-warn");
        }
    }

    // Güven azaldıysa kişi önce konuşur, bittiyse gider.
    internal static void Check(GameSession s, Companion c)
    {
        if (!c.Around || s.Companions.Has(c.Id + ":betrays")) return;
        if (c.Trust < Companions.BreakTrust) s.Companions.Wait(c.Id + "-leave");
        else if (c.Trust < Companions.WarnTrust && c.Id == CompanionCatalog.Yurien && !s.Story.HasCompleted("yurien-warn")) s.Companions.Wait("yurien-warn");
    }

    // Yapılan hikâye seçimine yanındakilerin sözü. Beğeni burada güvene dönüşür, itirazın bedeli Insist’te ödenmiştir.
    public static StoryOutcome Comment(GameSession s, string key, StoryOutcome outcome)
    {
        // Arşivdeki el yazısını yalnız o gün orada olan görür.
        if (key.StartsWith("tower-archive/", StringComparison.Ordinal) && s.Companions.Find(CompanionCatalog.Yurien).Walks) s.Companions.Mark("yurien:saw-archive");
        foreach (var view in Views(s, key).Where(x => x.Trust > 0))
        {
            if (!s.Companions.Find(view.Who).Walks || !s.Companions.ChangeTrust(view.Who, view.Trust, key)) continue;
            string line = $"{s.Companions.Find(view.Who).Name}: {view.Line}";
            outcome = outcome with { Text = outcome.Text.Length == 0 ? line : outcome.Text + " " + line };
        }
        return outcome;
    }

    // Kampta kalan kişi suçu ancak bildirim bulunduğunuz yere ulaşınca duyar. Her olay için bir kez.
    internal static void Hear(GameSession s)
    {
        if (s.Companions.Fellowship.Count == 0) return;
        string town = s.Living.NearestTown(s.CurrentHex) is { Distance: <= 6 } near ? near.Town : "";
        if (town == "") return;
        foreach (var c in s.Justice.Wanted(town).Where(x => !x.Innocent))
            foreach (var who in s.Companions.Fellowship.Where(x => !x.Walks).ToArray())
            {
                // Kampta duyulan haber, yüz yüze uyarı oynamadan son damla sayılmaz.
                bool last = s.Companions.Count("edda:crimes") >= Patience(who) && s.Story.HasCompleted("edda-warn");
                if (s.Companions.Has($"{who.Id}:saw-case:{c.Id}") || !s.Companions.ChangeTrust(who.Id, who.Id == CompanionCatalog.Edda ? -CrimeCost : -3, "case:" + c.Id)) continue;
                s.Companions.Mark($"{who.Id}:saw-case:{c.Id}");
                if (who.Id == CompanionCatalog.Edda) SawCrime(s, last);
                Check(s, who);
            }
    }

    // Suç işlenince yanında yürüyenler olayı görmüş olur. Sonradan gelen haber onlara yeniden işlemez.
    public static void Witnessed(GameSession s, int caseId)
    {
        if (caseId <= 0) return;
        foreach (var c in s.Companions.Party) s.Companions.Mark($"{c.Id}:saw-case:{caseId}");
    }
}

public sealed partial class Justice
{
    // Yoldaşın ifadesi teşhis yerine geçer. Yalnız Edda’nın gördüğü, daha adı konmamış olaylara işler.
    internal bool NamedBy(string companion)
    {
        bool named = false;
        foreach (var c in Cases.Where(x => !x.Innocent && x.Stage is not (CrimeStage.Closed or CrimeStage.Named) && s.Companions.Has($"{companion}:saw-case:{x.Id}")))
        {
            Store(Name(c));
            named = true;
        }
        return named;
    }
}
