using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// YG-03. Üç kıta önce toplanır, sonra gece geminin başında doğru sıraya konur: dalga, ip, iskele.
// Her yanlış dalgayı büyütür, ikinci yanlışta miço Tobin suya düşer. Sandık sayısı kâtibe bir kez söylenir.
public static class ThirdVerse
{
    public const string Key = "side-third-verse", Ending = "verse:end";
    public const string Trial = "trial", Deal = "deal", Chest = "chest";
    public const int Reward = 40, Collected = 25;
    public static readonly HexCoordinate Bay = FrontierRegion.All.Single(r => r.Id == "lantern-bay").Center;
    public static readonly HexCoordinate Bridges = FrontierRegion.All.Single(r => r.Id == "coral-crossing").Center;
    private const string Rooms = "assets/final-production-v6/rooms/06/";
    private static readonly StoryScene Sea = StoryScene.Image(Dragons.Art + "naerys.png"), Cabin = StoryScene.Image(Rooms + "kamara-bg.png"),
        Office = StoryScene.Image(Rooms + "liman-bg.png"), Lighthouse = StoryScene.Image(Rooms + "koyfener-bg.png");

    public static Quest Quest() => new SideQuest(Key, "Üçüncü Kıtayı Kim Söyledi?",
        "Kaptan Halden’in tayfası gemiye binmiyor. Her gece denizin altından biri türkülerine katılıyormuş. Halden, sesin ne istediğini öğrenecek birini arıyor.",
        new QuestObjective("verses", "Üç kıta", "Fener Koyu’nda ÇEVREYİ ARA. Türkünün üç kıtasını onu bilen üç kişiden dinle.", Bay),
        new QuestObjective("night", "Gece türküsü", "Mercan Köprüleri’ndeki gemiye git. Üç kıtayı doğru sırayla söyle.", Bridges),
        new QuestObjective("count", "On dört sandık", "Mercan Köprüleri’nde yük kayıtlarını ve kaptanın kamarasını karşılaştır.", Bridges),
        new QuestObjective("decide", "Dümencinin adı", "Mercan Köprüleri’nde ÇEVREYİ ARA. Yirmi yıldır suçlanan dümenci Brennar’ın adına ne olacağına karar ver.", Bridges));

    public static readonly (string Id, string Who, string Lines)[] Verses =
    [
        ("wave", "Aşçı Pim", "“Dalga dedi ver birini, rüzgâr aldı bizden seni. Koy karanlık, gece derin, deniz yuttu sesimizi.”"),
        ("rope", "Eski yolcu Sorrel", "“Sancaktan at, uzun olsun, tutan elin güçlü olsun. İpin ucu suya değsin, adını duyan tutunsun.”"),
        ("pier", "Yaşlı dümenci Brennar", "“Akıntı getirdi bize, iskeleden çektik seni. Say bakalım kaç kişiyiz, eksik değil bir tekimiz.”")
    ];

    public static bool Has(GameSession s, string id) => s.Story.HasFlag("verse:" + id);
    public static string Result(GameSession s) => s.Story.Flags.GetValueOrDefault(Ending, "");
    public static bool At(GameSession s, string step) => s.Story.IsActive(Key) && s.Story.Quest(Key).ActiveObjective?.Id == step;
    private static FlagConsequence Flag(string id, string value = "1") => new("verse:" + id, value);
    private static QuestConsequence Done(string id) => new(Key, QuestChange.CompleteObjective, id);
    private static string Sung(GameSession s) => s.Story.Flags.GetValueOrDefault("verse:sung", "");
    private static bool TobinDead(GameSession s) => s.Story.Flags.GetValueOrDefault("verse:tobin") == "dead";
    private static bool Overboard(GameSession s) => s.Story.Flags.GetValueOrDefault("verse:tobin") == "sea";
    private static int Pay(GameSession s) => Result(s) == Trial ? Collected : Reward;
    private static readonly string[] AfterSong = ["verse-overboard", "verse-sing-3", "verse-sing-2", "verse-sing-1"];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("verse-captain", "Türkü bilen aranıyor", Lighthouse,
            ["Kaptan Halden limanda tek başına halat sarıyor. “Tayfam gemiye binmiyor. Gece denizin altından biri türkümüze katılıyormuş. Ölü sanıyorlar. Ben ölüden korkmam, liman vergisinden korkarım.”"],
            [new("take", "İşi üstlen · türküyü öğren", "“Üç kıtayı da bilen kalmadı. Koyda üç kişi var, her biri kendi kıtasını biliyor.”", [new QuestConsequence(Key, QuestChange.Start)])])
        { Trigger = StoryTrigger.Arrive(Bay), CanPostpone = true, Requirement = s => s.Story.Quest(Key).Status == QuestStatus.NotStarted && s.Story.HasFlag("archive:source"), Next = ["verse-learn"],
          Details = ["“Gemi Mercan Köprüleri’nde bağlı. Türküyü öğren, bir gece küpeştede benimle söyle. Ses ne istiyorsa öğrenelim, tayfam da işine dönsün.”",
              "“Türkü denize düşen bir adamı anlatır. Sırasını karıştırma. Ses her yanlışta kızıyor, dalga küpeşteyi aşıyor. Geçen sefer iki fıçı gitti.”",
              "“İş bitince kırk altının var. Vergi parasıydı. Bir de şu var. Ses sana bir şey sorarsa önce bana söyle. Kimseye değil, bana.” Halatı üçüncü kez aynı yerden sardı."] },

        new DialogueStoryEvent("verse-learn", "Üç kıta", Lighthouse,
            ["Türküyü bilen üç kişi koyda. Gemi aşçısı Pim, eski yolcu Sorrel ve yaşlı dümenci Brennar. Kıtaları iyi dinle, gemide kâğıda bakamayacaksın."],
            [.. Verses.Select(x => new StoryChoice(x.Id, x.Who, x.Lines, [Flag("learn:" + x.Id), new AllLearned()])
                { Requirement = s => !Has(s, "learn:" + x.Id), RequirementText = "Kıtasını öğrendin" })])
        { Trigger = StoryTrigger.Search(Bay), CanPostpone = true, OneShot = false, ResumeAt = Bay, Requirement = s => At(s, "verses"), Next = ["verse-learn"] },

        new DialogueStoryEvent("verse-sing-1", "Küpeştede", Sea,
            ["Gece. Tayfa iskelede bekliyor. Gemide sen, kaptan ve halatı tutan miço Tobin varsınız. Deniz düz. Hangi kıta önce söylenir?"],
            [Wrong("rope", "“Sancaktan at, uzun olsun”", "Derinden bir ses geldi. “Kime atıyorsunuz ipi? Daha kimse düşmedi.” Dalga küpeşteyi aştı."),
             Sing("wave", "“Dalga dedi ver birini”"),
             Wrong("pier", "“Akıntı getirdi bize”", "Su kabardı. “Hiç düşmemiş bir adamı çekiyorsunuz. Zavallı evinde uyuyordu.” Dalga küpeşteyi aştı.")])
        { Trigger = StoryTrigger.Arrive(Bridges), CanPostpone = true, OneShot = false, ResumeAt = Bridges, Requirement = s => At(s, "night") && Sung(s) == "" && !Overboard(s), Next = AfterSong },
        new DialogueStoryEvent("verse-sing-2", "Küpeştede", Sea,
            ["Dalgalar durdu. Biri dinliyor. Teknenin altından, boyu gemiden uzun, yeşil bir ışık geçti. Sıradaki kıta?"],
            [Wrong("pier", "“Akıntı getirdi bize”", "“Önce ipi atarsınız, sonra adamı çekersiniz. Sizin türkünün sonunda zavallı hâlâ suyun altında.” Dalga güverteyi süpürdü."),
             Sing("rope", "“Sancaktan at, uzun olsun”")])
        { OneShot = false, ResumeAt = Bridges, Requirement = s => At(s, "night") && Sung(s) == "wave" && !Overboard(s), Next = AfterSong },
        new DialogueStoryEvent("verse-sing-3", "Küpeştede", Sea,
            ["Suyun içinde kocaman bir göz açıldı. Yalnız sana bakıyor. Son kıtayı ikiniz birlikte söyleyeceksiniz galiba."],
            [new("pier", "“Akıntı getirdi bize”", "Ses seninkine karıştı. Bitince su üç kere güldü. “Naerys” dedi. “Adımı tayfaya söyleme. Bir de şunu sor kaptanına. O gece listede olmayan on iki nefes vardı. Onları kim saydı?” Halden bu soruya hiç bakmadı.",
                [Flag("sung", "all"), new FlagConsequence("dragon:met:naerys"), Done("night")])])
        { OneShot = false, ResumeAt = Bridges, Requirement = s => At(s, "night") && Sung(s) == "rope" && !Overboard(s) },
        new SkillCheckStoryEvent("verse-overboard", "Denizde bir kişi", StoryScene.Image(Dragons.Art + "tobin.png"),
            ["İkinci dalga daha büyüktü. Tobin’in tuttuğu halat boşa çıktı, miço karanlığa düştü. Artık yalnız sesi var. Türküdeki adam gibi."],
            [new StoryChoice("rope", "İpi at, uzun bırak", "İpin ucu suya değdi. Tobin adını duydu ve tutundu. Üçünüz birden çektiniz.", [Flag("tobin", "saved")])
                { Check = new StoryCheck(BackgroundStat.Strength, 12, BackgroundStat.Dexterity), FailureText = "İp kısa düştü. Bir daha attın, bir daha. Üçüncüde karşıdan ses gelmiyordu.", Failure = [Flag("tobin", "dead")] },
             new("dive", "Arkasından atla · 8 CAN", "Su seni iki kere dibe çekti. Halden’in kancası yakana takıldığında kolun hâlâ Tobin’in belindeydi.", [new CostConsequence(health: -8), Flag("tobin", "saved")])])
        { OneShot = false, ResumeAt = Bridges, Requirement = s => At(s, "night") && Overboard(s), Always = [new ClearFlag("verse:wrong"), new Wait(24), new PassTime()], Next = ["verse-sing-3", "verse-sing-2", "verse-sing-1"] },

        new DialogueStoryEvent("verse-count", "On dört sandık", Office,
            ["Liman kâtibi eski dosyayı açtı. Yirmi yıl önce dümenci Brennar’ı on dört sandığı denize atmakla suçlamışlar. “Doğrusu neyse söyle, bir kere yazarım. Yanlış söylersen dosya kapanır.” Fırtınada kaç sandık atıldı?"],
            [Count("14", "On dört"),
             new("12", "On iki", "Kâtip çizelgeye, sonra satış fişine baktı. “İkisi kalkmadan satılmış. Parayı alan, Halden.” Kalemi durdu. “Öteki on ikisinin yerinde on iki kaçak yolcu varmış. Yük atılmasa gemi batarmış. Brennar onları saklamak için yirmi yıl susmuş.”", [Done("count")]),
             Count("2", "İki")])
        { Trigger = StoryTrigger.Search(Bridges), CanPostpone = true, OneShot = false, ResumeAt = Bridges, Requirement = s => At(s, "count") && Has(s, "chart") && Has(s, "slip"), Next = ["verse-ask"] },

        new DialogueStoryEvent("verse-ask", "İki kişinin izni", Cabin,
            ["{versekapi}"],
            [Ask("brennar", "Brennar’a sor", "“Param geri gelmese de olur. O gece küçük bir kız elimi bırakmadı. Onun adı bir kâğıtta okunacaksa önce ona sorun.”"),
             Ask("sorrel", "Sorrel’e sor", "“O elini bırakmayan kız bendim. Yeni bir adım, bir de dükkânım var. Yine de anlatırım. Ötekilere bu gece haber veririm, isteyen gelir.”"),
             new("go", "Karara geç", "", [Flag("ready")])])
        { Trigger = StoryTrigger.Search(Bridges), OneShot = false, CanPostpone = true, ResumeAt = Bridges, Requirement = s => At(s, "decide") && !Has(s, "ready"), Next = ["verse-verdict", "verse-ask"] },
        new DialogueStoryEvent("verse-verdict", "Dümencinin adı", StoryScene.Image(Rooms + "mahkeme-bg.png"),
            ["Halden şapkasını elinde çeviriyor. “Yirmi yıl oldu. Kime ne faydası var şimdi?” Brennar’ın adı dosyada hâlâ hırsız diye yazılı. Ne olacak?"],
            [new("trial", "Liman mahkemesinde duruşma iste", "{versedava}", [Flag("end", Trial), new Verdict()])
                { Requirement = s => !Has(s, "miscount"), RequirementText = "Kâtip dosyayı kapattı" },
             new("deal", "Halden’le sessizce anlaş", "Halden borcu kendi payından ödedi. Mahkeme kaydı yerinde kaldı. Brennar parayı saydı, cebine koydu. “Adım da burada mıydı?” diye sordu. Yoktu.", [Flag("end", Deal), new Verdict()]),
             new("chest", "Kararı Brennar’la Sorrel’e bırak", "İkisi uzun uzun konuştu. Brennar geri alınan payı bir sandığa koydu, üstüne “Denizde kalan herkes için” yazdı. Halden ilk seferini parasız yapacak. Kaydı da kendi eliyle düzeltti.", [Flag("end", Chest), new Verdict()])
                { Requirement = s => Has(s, "ask:brennar") && Has(s, "ask:sorrel") && !Has(s, "miscount"), Hidden = true }])
        { Always = [new Today()], ResumeAt = Bridges, Requirement = s => At(s, "decide") && Has(s, "ready") && Result(s) == "", Next = ["verse-pay"] },
        new DialogueStoryEvent("verse-pay", "Türkünün ücreti", Office,
            ["{verseucret}"],
            [new("pay", "Ücretini al · {versepara} altın", "Paranın yarısı tuz kokuyordu.", [new Wage(), new Settle(true)]),
             new("share", "Ücretini denizcilere bırak", "Pim parayı saymadan tencerenin yanına koydu. “Geminin ön kamarası bundan sonra senin. Horlayan yok. Ben varım, ben güvertede yatarım.”", [Flag("bed"), new Settle(false)])])
        { Trigger = StoryTrigger.Search(Bridges), CanPostpone = true, ResumeAt = Bridges, Requirement = s => At(s, "decide") && Result(s) != "" },

        new DialogueStoryEvent("verse-knocks", "Üç tıkırtı", Sea,
            ["Yeni tayfa türküyü başından sonuna doğru söyledi. Denizin altından ses gelmedi. Yalnız küpeşteye üç kere, nazikçe vuruldu."],
            [new("answer", "Sen de üç kere vur", "Çok derinden dördüncü bir tıkırtı geldi. Dalga çekilince güvertede ıslak bir kese duruyordu. İçinde yirmi yıllık on altın vardı.", [new CostConsequence(gold: 10)])])
        { Trigger = StoryTrigger.Arrive(Bridges), CanPostpone = true, Requirement = s => Result(s) != "" && !s.Story.IsActive(Key) && s.Story.Flags.GetValueOrDefault("verse:day") != s.Day.ToString() },
        new DialogueStoryEvent("verse-deck", "Halden’in gemisi", Cabin,
            ["{versegemi}"],
            [new("go", "Güverteye çık", "", []),
             new StoryChoice("rest", "Ön kamarada dinlen", "Gemi sabaha kadar seni salladı. Pim gerçekten güvertede yattı.", [CostConsequence.FullHeal()]) { Requirement = s => Has(s, "bed"), Hidden = true }])
        { Trigger = StoryTrigger.Search(Bridges), CanPostpone = true, OneShot = false, Requirement = s => Result(s) != "" && !s.Story.IsActive(Key) }
    ];

    // Kayıt bürosu ile kamaradaki üç kanıt. Çizelge ve fiş birlikte sayıyı verir.
    internal static string? Note(GameSession s, string room, string point)
    {
        if (!At(s, "count")) return null;
        (string? flag, string text) = (room, point) switch
        {
            ("06-08", "Gişe masası") => ("chart", "Yirmi yıllık yük çizelgesi. Limanda on dört sandık yazılmış, varışta sıfır. Kenarına “dümenci attı” notu düşülmüş."),
            ("06-07", "Sabit masa") => ("slip", "Çekmecede mühürlü bir satış fişi var. Kalkıştan bir saat önce iki sandık teslim edilmiş. Parayı alan Kaptan Halden."),
            ("06-07", "Lomboz") => (null, "Camdan batık şamandıra görünüyor. Dibinde fırtınada atılan sandıklar duruyor. Hepsini saymak için su fazla bulanık."),
            _ => (null, "")
        };
        if (text == "") return null;
        if (flag is not null) s.Story.SetFlag("verse:" + flag);
        return text;
    }

    internal static string Fill(GameSession s, string text) => text
        .Replace("{versekapi}", Has(s, "miscount") ? "Kâtip dosyayı mühürleyip rafa kaldırdı. Brennar kapıda bekliyordu, sayıyı duydu. “On iki” dedi yavaşça. “On ikiydi.” Yanında o gecenin yolcularından Sorrel var."
            : "Brennar şapkasını dizine koydu. O gecenin yolcularından Sorrel kapıda bekliyor. İkisi de senin ne söyleyeceğine bakıyor. Karar vermeden önce onlara sorabilirsin.")
        .Replace("{versedava}", Has(s, "ask:sorrel") ? "Yolculardan yedisi kendi isteğiyle geldi. Brennar’ın adı temizlendi, payı geri verildi. Halden’in ruhsatı askıya alındı."
            : "Brennar’ın adı temizlendi, Halden’in ruhsatı askıya alındı. Ama duruşmada on iki kaçak yolcunun adı da okundu. Sorrel o gece dükkânını kapattı. Yolculardan ikisini bir daha gören olmadı.")
        .Replace("{verseucret}", Result(s) switch
        {
            Trial => "Halden’in kesesi mahkemede kaldı. Tayfa şapka dolaştırdı. “Kırk demişti, yirmi beş çıktı,” dedi Pim. “Türküyü artık doğru söylüyoruz, o da bizden.”",
            Deal => "Halden kırk altını masaya saydı. “Bir de susman için teşekkür ederim.” Bunu kimse duymasın diye söyledi. Pim duydu.",
            _ => "Halden kırk altını masaya saydı, sonra şapkasını çıkardı. “Vergiyi ödeyemeyeceğim. Yirmi yıldır ilk kez bundan korkmuyorum.”"
        } + (TobinDead(s) ? " Tobin’in kaşığı masanın ucunda duruyordu. Kimse yerini değiştirmedi." : ""))
        .Replace("{versepara}", Pay(s).ToString())
        .Replace("{versegemi}", (Result(s) switch
        {
            Trial => "Dümende Brennar var. Hızlı gidemiyor, düz gidiyor. Tayfa ona “kaptan” diyor, o da her seferinde arkasına bakıyor.",
            Deal => "Brennar o kış öldü. Mezar taşına “dümenci” yazmışlar, adını yazmamışlar. Adı hâlâ dosyada, hırsızın yanında duruyor.",
            _ => "Direğin dibinde bir sandık duruyor. Üstünde “Denizde kalan herkes için” yazıyor. Kilidi yok, kimse de el sürmüyor."
        }) + (TobinDead(s) ? " Küpeştede boş bir halat bağlı. Tobin’in yeriymiş." : ""));

    private static StoryChoice Sing(string id, string label) => new(id, label, "", [Flag("sung", id)]);
    private static StoryChoice Wrong(string id, string label, string text) => new(id, label, text, [new Mistake()]);
    private static StoryChoice Count(string id, string label) => new(id, label, "Kâtip bir satır yazdı, mührü bastı. “Kayıtlarla tutmuyor. Dosya kapandı.” Bir daha açtıramazsın.", [Flag("miscount"), Done("count")]);
    private static StoryChoice Ask(string id, string label, string text) => new(id, label, text, [Flag("ask:" + id)])
        { Requirement = s => !Has(s, "ask:" + id), RequirementText = "Konuştun" };

    // Bir gecede ilk yanlış ıslatır, ikincisi miçoyu denize düşürür.
    private sealed class Mistake : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            new CostConsequence(health: -4).Apply(s);
            if (!Has(s, "wrong")) { s.Story.SetFlag("verse:wrong"); return; }
            if (!TobinDead(s)) s.Story.SetFlag("verse:tobin", "sea");
        }
        public override string Summary => "-4 CAN";
    }

    private sealed class Today : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.SetFlag("verse:day", s.Day.ToString());
    }

    private sealed class AllLearned : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (Verses.All(x => Has(s, "learn:" + x.Id))) s.Story.Quest(Key).CompleteObjective("verses");
        }
    }

    // Yolculara sorulmadan açılan duruşma onların saklandığı adları da okutur.
    private sealed class Verdict : StoryConsequence
    {
        private int _trust;
        public override void Apply(GameSession s)
        {
            _trust = (Result(s) switch { Trial => Has(s, "ask:sorrel") ? 3 : 0, Chest => 3, _ => -1 }) - (TobinDead(s) ? 2 : 0);
            if (_trust != 0) s.Living.ChangeReputation("coral", _trust);
        }
        public override string Summary => _trust == 0 ? "" : $"Mercan Köprüleri güveni {_trust:+#;−#}";
    }

    private sealed class Wage : StoryConsequence
    {
        private int _gold;
        public override void Apply(GameSession s) => s.Player.Gold += _gold = Pay(s);
        public override string Summary => $"+{_gold} altın";
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Quest(Key).Complete(Result(s) switch
            {
                Trial => Has(s, "ask:sorrel") ? "Brennar’ın adı duruşmada temizlendi, Kaptan Halden’in ruhsatı askıda." : "Brennar’ın adı temizlendi ama saklanan yolcuların adları da okundu.",
                Deal => "Kaptan Halden borcunu sessizce ödedi. Brennar’ın adı dosyada hâlâ hırsız diye duruyor.",
                _ => "Kararı Brennar ile Sorrel verdi. Geri alınan pay, denizde kalanlar için bir sandıkta."
            } + (TobinDead(s) ? " Miço Tobin denizde kaldı." : "") + (pay ? $" {Pay(s)} altın aldın." : " Ücretini denizcilere bıraktın. Mercan Köprüleri’nde ÇEVREYİ ARA ile ücretsiz dinlenebilirsin."));
        public override string Summary => "Tamamlandı: Üçüncü Kıtayı Kim Söyledi?";
    }
}
