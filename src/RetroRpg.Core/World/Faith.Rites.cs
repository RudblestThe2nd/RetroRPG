using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Oyuncunun yazabileceği ya da hatırlayabileceği bir satır. Wrong, keşişin defterinde bir ayrıntısı kaymış hâlidir.
public sealed record FaithLine(string Id, string Text, string Wrong = "");

// Sekiz ibadet. Ekran nasıl yapıldığını oynatır, burada yalnız ne seçildiği ve ne duyulduğu durur.
// Hiçbir seçim doğru ya da yanlış değildir, bir sonraki gelişte o seçimin izi görülür.
public static partial class Faith
{
    public const int Candles = 3;

    // Bir tapınakta günde bir kez ibadet edilir. Söz ve anlatma buna bağlı değildir.
    public static bool CanRite(GameSession s, string god) => s.Flags.GetValueOrDefault("faith:rite:day:" + god) != s.Day.ToString();
    public static string LastRite(GameSession s, string god) => s.Flags.GetValueOrDefault("faith:rite:" + god, "");
    private static int RiteHour(GameSession s, string god) => Number(s, "faith:rite:hour:" + god);

    // İbadet biter. İnananla inanmayan arasında fark yoktur: oturan herkes o gece rahat uyur.
    public static string[] Rite(GameSession s, string god, string choice)
    {
        if (!CanRite(s, god)) return ["Bugün burada oturdun."];
        string[] lines = RiteLines(s, god, choice);
        if (lines.Length == 0) throw new InvalidOperationException($"Böyle bir ibadet yok: {god}, {choice}");
        Visit(s, god);
        s.Flags["faith:rite:" + god] = choice;
        s.Flags["faith:rite:day:" + god] = s.Day.ToString();
        s.Flags["faith:rite:hour:" + god] = Now(s).ToString();
        Soothe(s, CalmHours);
        if (god == "nymera") s.AdvanceHours(Hours(choice));
        return lines;
    }

    private static int Hours(string choice) => int.Parse(choice.Split(':')[1]);

    private static string[] RiteLines(GameSession s, string god, string choice) => (god, choice.Split(':')[0]) switch
    {
        ("aharon", "equal") => ["Kefeler sustu. Üç tas orada, üç tas burada.",
            "K|“Üç üç. Terazi sustu. Susması hep iyi bir şey mi, onu da ben bilmem.”", "O|“Bizde üç hane var, onlarda iki deve. Eşit dedikleri bu işte.”"],
        ("aharon", "need") => ["Kefe aşağı mahalleye yattı. Su kenara kadar geldi, dökülmedi.",
            "K|“Kervanbaşı gelip itiraz edecek. Haklı bir yanı da olacak. Sen gitmiş olacaksın.”", "O|“Bugün çorbanın suyu ayrı, çamaşırın suyu ayrı. Biz buna bayram deriz.”"],
        ("aharon", "paid") => ["Kefe kervandan yana indi. Parayı veren suyu aldı.",
            "K|“Kervan ödedi, payını aldı. Defterde yanlış yok.”", "O|“Defterde yok, doğru. Testide de yok.”"],

        ("nymera", "person" or "nobody" or "you") when Hours(choice) == Candles => [Vigil[^1],
            "K|“Sabaha çıktı” diyor rahibe. “Bazen çıkarlar. Kahvaltıda senden söz etti, adını yanlış söyledi.”"],
        ("nymera", "person" or "nobody" or "you") when Hours(choice) is >= 0 and < Candles => ["Sandalyeden kalkarken ses çıkarmamaya çalıştın. Sandalye çıkardı.",
            "K|“Gitmen gerekiyorsa git. Gerisini ben tutarım, işim bu.”"],

        ("tharok", "toward") => [$"{Arm(s)} masada duruyor. Uzanan, senden önce tutar.",
            "K|“Bize dönük bıraktın. İstersem onu ben çekerim. Bunu bilerek koydun.”", "O|“Ya da hiç düşünmedin. İkisi de cesaret sayılır, biri daha kısa sürer.”"],
        ("tharok", "self") => [$"{Arm(s)} önünde, sana dönük. Masada, ama hâlâ senin.",
            "O|“İşte nöbet böyle tutulur.”", "K|“Korkan da böyle koyar, tedbirli olan da. Hangisi olduğunu gürültü çıkınca öğreniriz.”"],
        ("tharok", "across") => [$"{Arm(s)} ne sana ne onlara bakıyor. Masanın ortasında bir sınır gibi.",
            "K|“Kimseye dönük değil. Masanın kendisiyle dövüşüyor.”", "O|“Bardağımı koyacak yer kalmadı.”"],

        ("sylvaera", "bury") => ["Armudu toprağa bıraktın, üstünü avucunla örttün. Toprak ılıktı.",
            "K|“Sen unutursun, toprak hatırlatır.”", "O|“Çekirdekten yabani çıkar, ekşi olur. Reçeli güzeldir ama, baştan söyleyeyim.”"],
        ("sylvaera", "eat") => ["Isırdın. Fazla yumuşak, biraz mayhoş, çenenden aktı. Uzun zamandır yediğin en iyi armuttu.",
            "K|“Boşa gitmedi. Çekirdeğini cebine koy, nereye gideceğini o bilir.”", "O|“Kurtluydu o.”"],
        ("sylvaera", "leave") => ["Armudu oyuğun ağzına bıraktın. İçeriden bir burun çıktı, çekildi, yine çıktı.",
            "K|“Adını bilmediğin birinin karnı doyacak.”", "O|“Kirpi o. Adı da var, Çıtçıt.”"],

        ("vaelith", "fact") when Facts(s).Any(x => x.Id == Tail(choice)) => [$"Kalem senin elinde yavaşladı. “{Facts(s).Single(x => x.Id == Tail(choice)).Text}”",
            "K|“Bunu yaşayarak öğrenmişsin. Harflerin yorgun.”", "O|“Kaç kez denendi? Bir mi? Bir kere olan şeye biz anı diyoruz. Yine de kalsın.”"],
        ("vaelith", "ask") => ["Sayfaya tek bir soru yazdın: “Bunu ilk kim merak etti?”",
            "O|“Cevabı yok bunun. Demek ki bir satır daha açmam lazım.”", "K|“En iyi sayfalar zaten böyle biter.”"],

        ("morveth", "whisper") => ["Son kelimeyi de söyledin. Yankı ilk kez geri gelmedi. Su bile kıpırdamadı.",
            "K|“Duymadım. Duyduysam unuttum. Unutmadıysam da senden duymadım.”"],
        ("morveth", "nothing") => ["Eğildin, ağzını açtın, kapattın. Maske de sustu. İkiniz bir süre böyle durdunuz.",
            "K|“Bu da bir sır. Hem en iyi saklananı.”"],

        ("eryndra", "hide") => ["“Burada herkes arkadaş” dedin. Adamlar sıraya tek tek baktı. Beş kişi, bir tavuk. Hiçbiri ötekinden daha suçlu durmuyordu.",
            "K|“Yalan söylemedin. Tavuk hariç hepsi arkadaş sayılır.”", "O|“Tavuk da arkadaş.”"],
        ("eryndra", "open") => ["“Burada” dedin. “Ama çıkarmak size düşmez.” Uzun olanı eşiğe baktı, çizmesinin burnunu geri çekti. “Sabah nasılsa çıkar.”",
            "K|“Çıkar tabii. Arka tarafımız deniz.”"],
        ("eryndra", "sit") => ["Hiçbir şey demeden yanına oturdun. Sen oturunca tayfa doğruldu, kadın doğruldu. Kimse ayağa kalkmadı. Adamlar bir süre bekledi, sonra gitti.",
            "K|“Bizim en uzun duamız budur. Kimse kalkmaz.”", "O|“Ben zaten kalkamazdım, sandık kucağımda.”"],

        ("chronar", "keep") when Memories(s).Any(x => x.Id == Tail(choice)) => ["Saati çevirdin. Kum aktı. O sırada yalnız seçtiğin senindi. Ötekiler sonra geri geldi, biraz soğumuş olarak.",
            "K|“Seçtiğini defterime yazdım. Bir gün sorarım, doğru mu hatırlıyorsun diye.”", "O|“Bana da sormuştu. Günü tutturdum, havayı tutturamadım.”"],
        _ => []
    };

    private static string Tail(string choice) => choice[(choice.IndexOf(':') + 1)..];
    // Masaya konan silah oyuncunun gerçekten kuşandığıdır.
    public static string Arm(GameSession s) => s.Player.EquippedWeapon?.Name ?? "Boş elin";

    // ---- Nymera’nın mumu. Her basışta bir saat ----
    public static readonly (string Id, string Label, string Text)[] Waits =
    [
        ("person", "“{kisi}.”", "Adını söyledin. Yaşlı adam başını salladı, tanıyormuş gibi. “Öyleyse kapıyı aralık bırakalım” dedi."),
        ("nobody", "“Kimseyi beklemiyorum.”", "“İyi” dedi. “Ben de. İkimiz de yalan söylüyorsak gece daha çabuk geçer.”"),
        ("you", "“Seni bekliyorum.”", "Güldü, öksürdü, yine güldü. “Geç kaldın” dedi. “Ben seksen yıldır buradayım.”")
    ];
    public static readonly string[] Vigil =
    [
        "Birinci saat. Yaşlı adam denizi anlatıyor. Hep aynı gemi, her seferinde başka renk.",
        "İkinci saat. Uyudu. Elini bırakırsan uyanır mı, bilmiyorsun. Bırakmıyorsun.",
        "Üçüncü saat. Mum dibine indi. Rüzgâr yokken perde bir kere kıpırdadı. Adam hâlâ nefes alıyor."
    ];

    // ---- Eryndra’nın dar sırası ----
    public static readonly (string Name, string Text)[] Sleepers =
    [
        ("Sandıklı tayfa", "“Sandık benimle yatar.” Sandığı kucağına aldı. İki karış yer açıldı."),
        ("Şallı kadın", "“Tavuk da yolcu.” Tavuğu şalının içine soktu. Bir karış daha."),
        ("Uyuyan çocuk", "Uyanmadan yana devrildi, başı kadının omzuna geldi. Yarım karış, ama en zoru buydu.")
    ];
    public const string Stranger = "Islak çizmeli biri açtığın yere oturdu. Bileğinde ip izi var. Az sonra eşikte iki adam belirdi. “Arkadaşımızı arıyoruz” diyor uzun olanı. Arkadaş gibi aramıyor.";
    public static readonly (string Id, string Label)[] Answers =
    [
        ("hide", "“Burada herkes arkadaş.”"), ("open", "“Burada. Ama çıkarmak size düşmez.”"), ("sit", "Hiçbir şey söyleme, yanına otur")
    ];

    // ---- Aharon’un tasları: soldaki kervan, sağdaki aşağı mahalle. İki kefede de en az bir tas kalır ----
    public const int Cups = 6;
    public static string Share(int caravan) => caravan * 2 == Cups ? "equal" : caravan * 2 < Cups ? "need" : "paid";

    // ---- Vaelith’in boş satırı. Yalnız yaşanmış şeyler yazılabilir ----
    private static readonly (FaithLine Line, Func<GameSession, bool> When)[] AllFacts =
    [
        (new("lamps", "Kökler, son yanan fenere yürür."), s => s.Story.HasCompleted("kok-model")),
        (new("serpent", "Dipdiş’e dört ses yeter. Beşincisi fazla."), s => Has(s, "mine:open") && !Has(s, "mine:slain")),
        (new("bell", "Çan sesi alır, ikinci tokmak geri verir."), s => Has(s, "bell:drawing")),
        (new("ledger", "Eski ayarlı terazi, çuval başına iki avuç çalar."), s => s.Living.LedgerStatus == "completed"),
        (new("mirrors", "Altı ayna doğru dizilirse yerin altında sabah olur."), s => Has(s, "lamp:end")),
        (new("goose", "Kaz, ısırmadan önce para sayar."), s => Has(s, "ford:end")),
        (new("chick", "Uçmayı öğrenen önce iki karış batar."), s => Has(s, "pine:end")),
        (new("cold", "Soğukta ateşsiz uyuyan, yarım uyanır."), s => Number(s, "camp:count") > 0),
        (new("flour", "Marta’nın çuvalları kızıl iple bağlanır."), s => s.Story.Quest(FlourCartQuest.Key).Status != QuestStatus.NotStarted),
        (new("road", "Haritada duran bir yol, yerinde olmayabilir."), _ => true),
        (new("socks", "Islak çorap ertesi güne bırakılmaz."), _ => true)
    ];
    public static FaithLine[] Facts(GameSession s) => [.. AllFacts.Where(x => x.When(s)).Take(2).Select(x => x.Line)];

    // ---- Chronar’ın kumu. Keşiş bir sonraki gelişte satırı okur, bazen bir ayrıntısını kaçırır ----
    private static readonly (FaithLine Line, Func<GameSession, bool> When)[] AllMemories =
    [
        (new("button", "Fen’in önerdiği ücret bir bakır düğmeydi.", "Fen’in önerdiği ücret bir gümüş düğmeydi."), s => s.Story.Quest(RootsQuest.Key).Status != QuestStatus.NotStarted),
        (new("chair", "Alden’in boş sandalyesi suya dönüktü.", "Alden’in boş sandalyesi kapıya dönüktü."), s => s.Story.HasCompleted("bell-chair")),
        (new("coal", "Pusulayı yiyen keçinin adı Kömür’dü.", "Pusulayı yiyen keçinin adı Kül’dü."), s => Has(s, "mine:open")),
        (new("chick", "Uçamayan yavrunun adı Çığ’dı.", "Uçamayan yavrunun adı Tipi’ydi."), s => Has(s, "pine:end")),
        (new("eleven", "Fenerli Maden’de on bir gündür sabah olmuyordu.", "Fenerli Maden’de on üç gündür sabah olmuyordu."), s => Has(s, "lamp:end")),
        (new("goose", "Baronun akçelerinde kaz ayağı vardı.", "Baronun akçelerinde at nalı vardı."), s => Has(s, "ford:end")),
        (new("rope", "Marta’nın çuvalları kızıl iple bağlıydı.", "Marta’nın çuvalları mavi iple bağlıydı."), s => s.Story.Quest(FlourCartQuest.Key).Status != QuestStatus.NotStarted),
        (new("breath", "Enkazın gölgesinde bir yolcu nefes alıyordu.", "Enkazın gölgesinde iki yolcu nefes alıyordu."), _ => true),
        (new("map", "Harita parçası avucuna değince altın çizgiler kıpırdadı.", "Harita parçası avucuna değince gümüş çizgiler kıpırdadı."), _ => true),
        (new("line", "Günlüğün son satırı “Yol Taşları uyanmalı” diyordu.", "Günlüğün son satırı “Yol Taşları uyumalı” diyordu."), _ => true)
    ];
    public static FaithLine[] Memories(GameSession s) => [.. AllMemories.Where(x => x.When(s)).Take(3).Select(x => x.Line)];
    private static FaithLine? Memory(GameSession s) => LastRite(s, "chronar") is { Length: > 0 } last ? AllMemories.FirstOrDefault(x => x.Line.Id == Tail(last)).Line : null;

    // Defterdeki satır doğru mu okunuyor? Aynı günde aynı cevap geçerlidir.
    public static (string Text, bool True)? Quiz(GameSession s)
    {
        if (Memory(s) is not { } line || s.Flags.GetValueOrDefault("faith:quiz") == s.Day.ToString() || !CanRite(s, "chronar")) return null;
        bool right = (s.Day + line.Id.Length) % 2 == 0;
        return (right ? line.Text : line.Wrong, right);
    }
    public static string AnswerQuiz(GameSession s, bool saysTrue)
    {
        if (Quiz(s) is not { } quiz) return "";
        s.Flags["faith:quiz"] = s.Day.ToString();
        return (quiz.True, saysTrue) switch
        {
            (true, true) => "K|“Güzel” dedi keşiş. “Zaman seni kandıramadı. Beni sık sık kandırıyor.”",
            (false, false) => "K|“Öyle mi yazmışım?” Satırı çizdi, düzeltti. “Demek ki hatırlayan sensin, yazan ben. Böylesi daha sağlam.”",
            (true, false) => "K|“Emin misin?” Defteri çevirdi. Satır kendi el yazınla düzeltilmişti. Ne zaman düzelttiğini hatırlamıyorsun.",
            _ => "K|“Doğru mu?” Başını eğdi. “Peki, öyle kalsın.” Merdivenden inerken doğrusu aklına geldi. Geri dönmedin."
        };
    }

    // ---- Dönüşte görülen iz ----
    // Gömülen armut iki gün sonra filizlenir. Ekran fidanı da buradan çizer.
    public static bool Sprouted(GameSession s) => LastRite(s, "sylvaera") == "bury" && Now(s) - RiteHour(s, "sylvaera") >= 48;

    private static string Trace(GameSession s, string god) => (god, LastRite(s, god).Split(':')[0]) switch
    {
        ("aharon", "equal") => "K|“Geçen sefer üç üç bölmüştün. Kervanbaşı da şikâyet etti, mahalle de. Aynı cümleyle.”",
        ("aharon", "need") => "K|“Kervanbaşı geldi, gürledi, su içti, gitti. Mahalle ona testisini ödünç vermiş.”",
        ("aharon", "paid") => "K|“Aşağı mahalle kendi kuyusunu kazıyor. Dört arşın oldu. Küs değiller, yalnız kürek sesi var.”",
        ("nymera", "person") => "K|“Fener bekçisi seni sordu. ‘Beklediği geldi mi?’ dedi. Yolda dedim. Yolda mı?”",
        ("nymera", "nobody") => "K|“Fener bekçisi kalktı, yürüyor. ‘Kimseyi beklemeyen o yalancı nerede?’ diyor.”",
        ("nymera", _) when LastRite(s, god) != "" => "Yatağın başına bir kâğıt iğnelenmiş: “Beni bekleyene. Kalktım, fenerdeyim. Merdiven çok, acele etme.”",
        ("tharok", "toward") => "K|“Bıraktığın yönü bozmadık. Geceleri biri uzanıp tutuyor, sonra geri koyuyor. Ben değilim.”",
        ("tharok", "self") => "O|“Senin gibi koyan üç kişi daha geldi. Üçünün de çayı soğudu, gözleri kapıdaydı.”",
        ("tharok", "across") => "O|“Masaya çentik atmışsın. Şimdi sınır orası. Bardaklar iki yanında.”",
        ("sylvaera", "bury") => Sprouted(s) ? "Fidanın önünde parmak boyunda yeni bir filiz var. Çevresine üç çakıl dizilmiş. Bir de tabela: BASMA." : "O|“Yeni gömdün onu. Bana bakma, ben de hızlandıramıyorum.”",
        ("sylvaera", "eat") => "K|“Çekirdek cebinden düşmüş, geri getirdiler. Kendine yer seçememiş. Olur öyle.”",
        ("sylvaera", "leave") => "Oyuğun ağzında armudun sapı duruyor, yanına bir palamut bırakılmış. Tansy buna ödeme diyor.",
        ("vaelith", "ask") => "Sorunun altında dört ayrı el yazısı var. Dördü de başka bir soru sormuş. Nackle hepsini numaralamış.",
        ("vaelith", "fact") => $"Satırın yerinde: “{AllFacts.FirstOrDefault(x => x.Line.Id == Tail(LastRite(s, god))).Line?.Text}” Altına biri eklemiş: “Denedim, doğru. Ters de denedim, yine doğru.”",
        ("morveth", "whisper") => "Maskenin önündeki taş, eğildiğin yerde biraz daha aşınmış. Bekçi selam verirken adını sormuyor. Bunu kibarlık sayıyor.",
        ("morveth", "nothing") => "K|“Geçen sefer söylemediğini hâlâ söylemedim.”",
        ("eryndra", "hide") => "Sıradaki yerinde bir yumurta var. Cerys: “Tavuk sana bırakmış. Adını sen koyacakmışsın.”",
        ("eryndra", "open") => "K|“O uzun adam dün yalnız geldi, sıraya oturdu. Ne aradığını kimse sormadı. Yer açtık.”",
        ("eryndra", "sit") => "Eşikte bir çift ıslak çizme kurumuş. İçinden kâğıt çıktı: “Sana bırakıyorum. Bana küçüktü, yalın ayak daha hızlıyım.”",
        ("chronar", "keep") => "K|“Hah. Tam seni düşünüyordum. Ya da birazdan düşünecektim, burada fark etmiyor.”",
        _ => ""
    };

    // Kapıdan girince duyulanlar. İlk gelişte yer anlatılır, sonra geçen seferin izi, borç ve inancın durumu söylenir.
    public static string[] Welcome(GameSession s, string id)
    {
        var god = Find(id);
        var lines = new List<string>();
        if (!Visited(s, id))
        {
            lines.AddRange(god.Arrive);
            if (Schooled(s)) lines.Add(god.Schooled);
        }
        else if (Trace(s, id) is { Length: > 0 } trace) lines.Add(trace);
        if (Owes(s, id)) lines.Add(god.DebtLine);
        else if (Current(s) is { Length: > 0 } now && now != id) lines.Add(god.Elsewhere);
        else if (Current(s) == "" && Visited(s, id)) lines.Add(god.Unbound);
        return [.. lines];
    }

    // Bekçinin ve yanındakinin sırayla söyledikleri. İkinci kişi yalnız kendi satırlarını söyler.
    public static string[] Talks(GameSession s, string id, bool other) =>
        [.. Find(id).Talk.Where(x => x.When?.Invoke(s) ?? true).Select(x => x.Text).Where(x => x.StartsWith("O|", StringComparison.Ordinal) == other)];

    // ---- Dünyada öğrenilen yerler. Daha önce bakılmış bir nesneye ikinci bakış ----
    private static readonly (string Room, string Point, int Index, string God, string Text)[] Hints =
    [
        ("07-01", "Tohum sandığı", 2, "sylvaera", "Kapağın içine gümüş yapraklı bir ağaç çizilmiş. Altında Tilda’nın yazısı var: “Akhuş Geçidi, oyuk ağaç. Ekimden önce uğra.”"),
        ("05-17", "Mühür masası", 0, "aharon", "Masanın altına küçük bir terazi kabartılmış. Yanında tek satır: “Ayarı Kehribar Vahası’ndaki Firuze tapınağından.”"),
        ("05-12", "Kapı", 1, "tharok", "Kapının üstünde kabzasız, kırık bir kılıç ucu asılı. Bekçi, öteki yarısının Yelhisar’daki ortak karakolda olduğunu söylüyor."),
        ("08-01", "Duvar askıları", 2, "nymera", "En dipteki askının altında boş bir iskemle var. Sırtına beyaz bir kuzgun kazınmış, altına da “Fener Koyu’nda eşi çok.”"),
        ("08-07", "El aletleri", 2, "vaelith", "Kutunun kapağında açık bir kitap damgası var. İçine not düşülmüş: “Hatalı ölçümleri Kızılburç’a, araştırma odasına yolla. Orada seviniyorlar.”"),
        ("08-13", "Solgun perde", 0, "morveth", "Perdenin arka yüzüne siyah bir maske çizilmiş. Altında dört kelime var: “Kharad’ın altı. Sarnıç. Sorma.”"),
        ("06-10", "Döner merdiven", 0, "eryndra", "Tırabzanın ucuna mavi bir pusula kakılmış. İğnesi kuzeyi değil Altın Liman’ı gösteriyor. Fenerci, bozuk olmadığına yemin ediyor."),
        ("05-14", "Saat kaidesi", 0, "chronar", "Kaidenin arkasında küçük bir kum saati oyması var. “Eşi Buzul Manastırı’nda, çanın yanında. Acelesi olmayana.”")
    ];

    private static string Of(string god) => Find(god).Name + god switch
    { "aharon" or "tharok" => "’un", "nymera" or "sylvaera" or "eryndra" => "’nın", "chronar" => "’ın", _ => "’in" };

    // Yalnız o nesneye daha önce bakmış ve tapınağı henüz bilmeyen oyuncuya görünür.
    public static RoomNotes.Note? Note(GameSession s, string room, string point)
    {
        foreach (var hint in Hints)
        {
            if (hint.Room != room || hint.Point != point || !s.Story.HasFlag($"room:{room}:{hint.Index}") || Visited(s, hint.God)) continue;
            bool fresh = !Knows(s, hint.God);
            Learn(s, hint.God);
            return new(hint.Text, fresh ? Of(hint.God) + " tapınağı" : "");
        }
        return null;
    }
}
