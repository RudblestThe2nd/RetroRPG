using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// YG-01. Sonuç yalnız kok:ending bayrağındadır. Yol, fiyat, çizim ve konuşma onu WorldChanges üzerinden okur.
public sealed class RootsQuest() : SideQuest(Key, "Evimiz Dün Buradaydı",
    "Kökiskele’de Fen adlı çocuğun evi bir gecede yer değiştirmiş. Fen evini ve içinde kalan çizmelerini arıyor, ücret olarak bir bakır düğme öneriyor.",
    new QuestObjective("house", "Kırmızı çatılı ev", "Kökiskele’de ÇEVREYİ ARA. İzleri sürüp kırmızı çatılı evi ve Fen’in çizmelerini bul.", Village),
    new QuestObjective("order", "Köklerin yürüyüşü", "Kökiskele’de ÇEVREYİ ARA. Evleri ve ormanı neyin yürüttüğünü öğren.", Village),
    new QuestObjective("decide", "Son fener", "Kökiskele’de ÇEVREYİ ARA. Hazırlığını yap ve kök duvarları meydanda birleşmeden karar ver.", Village),
    new QuestObjective("boots", "Fen’in çizmeleri", "Kökiskele’ye dön ve Fen’i bul. Çizmeleri için verdiğin söz hâlâ duruyor.", Village),
    new QuestObjective("wage", "Kasabanın payı", "Kökiskele’de ÇEVREYİ ARA. Fen’in annesi kasabanın topladığı parayla seni bekliyor.", Village))
{
    public const string Key = "side-root-house";
    public const string Ending = "kok:ending", Hour = "kok:hour";
    public const string Burn = "burn", Boats = "boats", Forget = "forget";
    public const string Boots = "fen-boots", Button = "fen-button";
    public const int Hours = 72, Day = 24, Half = 12, Reward = 45, Poor = 25;
    public static readonly HexCoordinate Village = FrontierRegion.All.Single(r => r.Id == "mangrove-delta").Center;

    private const string Rooms = "assets/final-production-v6/rooms/06/", Life = "assets/final-production-v6/settlements/life/";
    // Aynı kadraj kararın öncesinde ve sonrasında haritanın kendisinden çizilir.
    private static readonly StoryScene Map = StoryScene.Image("assets/final-production-v6/settlements/roots.png") with { LiveMap = true };

    public static bool Has(GameSession s, string id) => s.Story.HasFlag("kok:" + id);
    public static string Result(GameSession s) => s.Story.Flags.GetValueOrDefault(Ending, "");
    public static string Copy(GameSession s) => s.Story.Flags.GetValueOrDefault("kok:copy", "");
    // Elarion başka bir olayda ormandan ayrılırsa üçüncü yolu kurucu kabartması anlatır.
    public static bool ElarionHere(GameSession s) => !s.Story.HasFlag("elarion:away");
    public static bool Carries(GameSession s, string key) => s.Player.Inventory.Items.OfType<QuestItem>().Any(x => x.QuestKey == key);

    // Drakmor sınır davası buradan okur: ağaç, kurtarılan nüsha ya da hiçbiri.
    public static string BorderWitness(GameSession s) => Result(s) != Forget ? "tree" : Copy(s) == "border" ? "copy" : "none";

    private static bool At(GameSession s, string step) => s.Story.Quest(Key).ActiveObjective?.Id == step;
    private static FlagConsequence Flag(string id, string value = "1") => new("kok:" + id, value);
    private static QuestConsequence Done(string id) => new(Key, QuestChange.CompleteObjective, id);
    private static ReputationConsequence Trust(string name, int amount) => new(name, amount);

    public static string Outlook(GameSession s, string ending) => ending switch
    {
        Burn => (Has(s, "warned") ? "Oyma evler uyarıldı. Aileler Kızılburç’a yürüyecek." : "Oyma evler uyarılmadı. Kimin çıkabildiği bilinmeyecek.")
            + (Copy(s) == "" ? " Hiçbir hatıra kopyalanmadı." : $" Kurtulacak tek kayıt: {CopyName(s)}."),
        Boats => (Has(s, "boatmen") ? "Kayıkçılar hazır. Herkes tek seferde çıkar." : "Kayıkçılar dağınık. Son sefer için geri dönmen gerekecek.")
            + (s.World.RootsMoved || !s.Living.HasBridgeWork ? "" : " Köprüdeki yarım işin de orada kalır."),
        Forget => Copy(s) == "" ? "Hiçbir hatıra kopyalanmadı. Koruda tek ses kalmayacak." : $"Kurtulacak tek kayıt: {CopyName(s)}.",
        _ => "Hazırlıkların: " + (Ready(s) is { Length: > 0 } ready ? string.Join(", ", ready) + "." : "henüz yok.") + (Clock.Running(s) ? $" Duvarların birleşmesine {Clock.LeftText(s)} var." : "")
    };

    private static string[] Ready(GameSession s) => new[]
    {
        Has(s, "warned") ? "oyma evler uyarıldı" : "", Has(s, "boatmen") ? "kayıkçılar toplandı" : "",
        Copy(s) != "" ? "bir kayıt kopyalandı" : ""
    }.Where(x => x != "").ToArray();

    private static Deadline Clock => Deadline.Find("kok:due");
    // Fen’in annesini çatıdan indiren oyuncu oyma evlerin yolunu biliyor, uyarı yarım günde biter.
    private static int WarnHours(GameSession s) => s.Story.Flags.GetValueOrDefault("kok:mother") == "down" ? Half : Day;
    public static bool Late(GameSession s) => s.Story.Flags.GetValueOrDefault("kok:rescue") == "late";
    private static bool AtWage(GameSession s) => s.Story.IsActive(Key) && At(s, "wage");
    private static int Pay(GameSession s) => Result(s) == Boats ? Poor : Reward;

    internal static string Fill(GameSession s, string text) => text
        .Replace("{kokuyar}", WarnHours(s) == Half ? "yarım gün" : "1 gün")
        .Replace("{kokpara}", Pay(s).ToString())
        .Replace("{kokson}", Result(s) switch
        {
            Burn when Has(s, "warned") => "“Oyma evlerdekiler de sağ. Kapı kapı saymışsın. Bu para limandan, onların selamı ayrı.”",
            Burn => "“Kasaba ayakta, onun için bu para. Oyma evleri soran olursa ne diyeceğimizi daha bulamadık.”",
            Boats => "“Evler gitti ama herkes şapkaya bir şey attı. Az. Çadır da para istiyor.”",
            _ => "“Evim yerinde duruyor. Geceleri gıcırdamıyor artık. Uyuyamıyorum, alışırım.”"
        })
        .Replace("{kokcizme}", Carries(s, Boots) ? "Fen terlikleriyle karşı kıyıda oturuyordu. Çizmeleri verdin. Giydi, sonra annesinin sesini bekledi." : "Fen terlikleriyle karşı kıyıda oturuyordu. Kimseye evini sormadı.");

    public static string CopyName(GameSession s) => Copy(s) switch
    {
        "house" => "Fen’in hane kaydı", "cradle" => "Seyra’nın beşik türküsü", "border" => "iki ailenin sınır yemini", _ => ""
    };

    // Doku silindiyse İlk Kök’ün içindeki izler de susar. Boş dönerse odanın kendi metni geçerlidir.
    public static string SilentRoot(GameSession s, int point) => Result(s) != Forget ? "" : point switch
    {
        0 => "Lifler gevşemiş. Avucunu yaklaştırıyorsun, hiçbiri kıpırdamıyor.",
        1 => "Kehribar düz ve soluk. Yazıya benzeyen çizgilerin yerinde yalnız odun damarı var.",
        _ => Copy(s) == "" ? "Boş levha rafta duruyor. Artık üstüne alınacak bir kayıt yok." : $"Rafta tek levha var: {CopyName(s)}. Korudan kalan tek ses bu."
    };

    public static string Epilogue(GameSession s)
    {
        string town = Result(s) switch
        {
            Burn when Has(s, "warned") => "Oyma evlerden gelenler bir kışı daha Kızılburç avlusundaki çadırlarda geçirdi. ",
            Burn => "Kökiskele yolunun başında kayıp ilanları bir kış daha asılı kaldı. ",
            Boats => "Kökiskele’nin adı artık karşı kıyıdaki çadırların üstünde yazıyor. ",
            Forget => "Kökiskele’nin iki yakası da yerinde. Ağaçların neyi unuttuğunu bilen kalmadı. ",
            _ => ""
        };
        return town + (Carries(s, Button) ? "Çantanda hâlâ bir bakır düğme var." : "");
    }

    // Only the branch justified by the player's actual preparations enters the tower chain.
    public static string TowerReply(GameSession s) => Result(s) switch
    {
        Burn => Has(s,"warned") ? "roots-ash-warned" : "roots-ash",
        Boats => Has(s,"boatmen") || s.Story.Flags.GetValueOrDefault("kok:rescue")=="saved"
            ? "roots-shore-saved" : "roots-shore",
        Forget => Copy(s)!="" ? "roots-record" : "roots-silence",
        _ => ""
    };

    private static StoryEvent Challenge(string id,string question,string answer,string response) =>
        new DialogueStoryEvent(id,"Vaelor · Kökiskele",
            StoryScene.Image("assets/final-production-v6/story/cinematics/main-story/pixel/lens.png"),
            ["Vaelor, Mercek’te Kökiskele’yi gösteriyor. “"+question+"”"],
            [
                new StoryChoice("answer",answer,response,[new FlagConsequence("kok:tower-reply",id)]),
                new StoryChoice("silent","Cevap verme.","Vaelor elini çekiyor. Suyun üstündeki görüntü dağılıyor.",
                    [new FlagConsequence("kok:tower-reply","silent")])
            ])
        {
            Requirement = s => TowerReply(s)==id && s.Story.HasCompleted("tower-prison") &&
                !s.Story.HasCompleted("fate-lens-chamber") && !Has(s,"tower-reply"),
            Next = ["fate-lens-chamber"]
        };

    private const string AshQuestion="Haritada boş bıraktığın o yerin adını hatırlıyor musun?";
    private const string ShoreQuestion="Bir kasabayı yerinden oynattın. İlk gece nereye gittiklerini biliyor musun?";
    private const string MemoryQuestion="Kökiskele’de kaç kişinin rızasını aldın?";

    public static StoryEvent[] Events() =>
    [
        Challenge("roots-ash-warned",AshQuestion,"Oyma evler. Kapı kapı dolaştım.",
            "“Kızılburç yolunu gösterdim. Hepsinin adını bilmiyorum. Ama o haritada yürüyen insanları gördüm.”"),
        Challenge("roots-ash",AshQuestion,"Oyma evler. Onları uyarmadım.",
            "“İskeleye yetişmeye çalıştım. O evlere dönmedim.” Vaelor bir süre elini külün üstünde tutuyor."),
        Challenge("roots-shore-saved",ShoreQuestion,"Karşı kıyıya. Son kayığı da bekledim.",
            "“Eski meydan hâlâ orada. Kökiskele artık öteki kıyıda.” Mercek’te çadırların ışıkları beliriyor."),
        Challenge("roots-shore",ShoreQuestion,"Karşı kıyıya. Üç kişi geride kaldı.",
            "“Sabah üç ad okudular. Duydum.” Vaelor’un parmağı haritadaki boş iskelede duruyor."),
        Challenge("roots-record",MemoryQuestion,"Herkese soramadım. Bir kayıt sakladım.",
            "“Bir levha.” Vaelor gözlerini kaldırıyor. “Peki, hangi anının kalacağını kim seçti?”"),
        Challenge("roots-silence",MemoryQuestion,"Herkese soramadım. Bedelini biliyorum.",
            "“Evleri kurtardım. Şimdi o ağaçların altında kimse annesinin sesini duyamıyor.”"),
        new DialogueStoryEvent("kok-lot", "Evimiz Dün Buradaydı", StoryScene.Image(Life + "roots-square.png"),
            ["Fen adında bir çocuk, arkasında ev olmayan bir basamakta terlikleriyle oturuyor. “Evimizi kaybettik.” En son nerede gördüğünü sordun. “Üstünde duruyorsun.”"],
            [new("take", "İşi al · ücret bir bakır düğme", "Fen elindeki çizimi uzattı. Yerdeki izler basamaktan ormana doğru gidiyor.",
                [new QuestConsequence(Key, QuestChange.Start)])])
        { Trigger = StoryTrigger.Arrive(Village), Requirement = s => s.Story.Quest(Key).Status == QuestStatus.NotStarted, CanPostpone = true, Next = ["kok-tracks"],
          Details = ["Sana bir çizim gösterdi. Kırmızı çatı, bacada leylek yuvası. “Dün gece buradaydı, sabah yoktu. Annem de içindeydi. Bulur musun? Çizmelerim de orada.”", "Cebini karıştırdı. “Param yok ama bakır düğmem var. İş bitince veririm. Önce verirsem gidersin, abim öyle dedi.”"] },

        new DialogueStoryEvent("kok-tracks", "Üç iz", StoryScene.Image(Life + "clue-roots.png"),
            ["Basamaktan ormana kadar üç iz var. Önce onları oku."],
            [new("groove", "Topraktaki iki oluk", "Oluklar bir ev genişliğinde. Sürüklenmemiş, bir o yanı bir bu yanı ilerlemiş.", [Flag("groove")])
                { Requirement = s => !Has(s, "groove"), RequirementText = "Baktın" },
             new("shirt", "Çalıdaki gömlek", "Gömlek daha ıslak. Ev buradan bu sabah geçmiş.", [Flag("shirt")])
                { Requirement = s => !Has(s, "shirt"), RequirementText = "Baktın" },
             new("rope", "Köke dolanmış çamaşır ipi", "İp kopmamış. Kök ipin içinden geçerek büyümemiş, etrafında dönmüş.", [Flag("rope")])
                { Requirement = s => !Has(s, "rope"), RequirementText = "Baktın" },
             new("follow", "İzlerin gösterdiği yöne git", "", [Flag("tracked")])
                { Requirement = s => Has(s, "groove") && Has(s, "shirt") && Has(s, "rope"), RequirementText = "Önce üç ize bak" }])
        {
            OneShot = false, ResumeAt = Village, CanPostpone = true,
            Requirement = s => At(s, "house") && !Has(s, "tracked"), Next = ["kok-house", "kok-tracks"]
        },

        new DialogueStoryEvent("kok-house", "Yürüyen ev", StoryScene.Image(Rooms + "fen-bg.png"),
            ["Ev yüz adım ötede, bacası tütüyor. Fen’in annesi çatıda, balıkçı halatıyla evi kayaya bağlıyor. Mutfakta bir tencere kapağı titredi. Sonra ev, arkasından bütün orman bir adım attı."],
            [new("down", "Kadını çatıdan indir", "“Batıda da evler var, ağaçların içine oyulmuş. Onlar da yürüyor.” Seni oraya götürdü. Artık her kapının yolunu biliyorsun.", [Flag("mother", "down")]),
             new("mark", "Evin altındaki kökü işaretle", "Kadın halatı bırakmadı. İşaretin iskeledeki fenere doğru kaydı. Artık köklerin akışını okuyabiliyorsun.", [Flag("mother", "mark")])])
        { Requirement = s => Has(s, "tracked") && At(s, "house"), ResumeAt = Village, Next = ["kok-boots"] },

        new DialogueStoryEvent("kok-boots", "Kapının iki yanı", StoryScene.Image(Rooms + "fen-bg.png"),
            ["Çizmelerin teki kapının sağında, teki solunda. Ev bir adım daha atarsa eşik köklerin altında kalacak."],
            [new("take", "Kolunu uzat, çizmeleri al · 2 CAN", "Eşik kolunun üstüne kapandı, çektin, çizmelerle birlikte çıktı.", [new CostConsequence(health: -2), new ItemConsequence(() => new QuestItem("Fen’in Çizmeleri", Boots))]),
             new("leave", "Çizmeleri kapıda bırak", "Eşik, sen dönmeden kapandı.", [])])
        { Requirement = s => Has(s, "mother") && At(s, "house"), ResumeAt = Village, Always = [Done("house")], Next = ["kok-order"] },

        new DialogueStoryEvent("kok-order", "Üç yüz yıllık emir", StoryScene.Image(Rooms + "feneralti-bg.png"),
            ["Kök seni iskelenin başındaki eski kale taşına getirdi. Üstünde bir emir kazılı. “Sınır taşlarının ışığı sönerse sur, son yanan fenerin önünde birleşsin.” Bu orman ağaç değil, surmuş. Sınır taşları geçen hafta söndü."],
            [StoryChoice.Continue("Lambalarla dene")])
        { Requirement = s => At(s, "order"), ResumeAt = Village, Next = ["kok-model"] },
        new DialogueStoryEvent("kok-model", "Üç lamba, bir kupa", StoryScene.Image(Life + "roots-square.png"),
            ["Meydandaki üç lambayı söndürdün, ince kökler dördüncüye yürüdü. Onu da söndürdün, durmadılar. İki kökün arasına koyduğun teneke kupa yassıldı. O iki kökün arasında şimdi bütün kasaba var."],
            [StoryChoice.Continue("Ormancıyı bul")])
        { Requirement = s => At(s, "order") && s.Story.HasCompleted("kok-order"), ResumeAt = Village, Next = ["kok-seyra"] },
        new DialogueStoryEvent("kok-seyra", "İki elli mühür", StoryScene.Image(Life + "clue-roots.png"),
            ["Ormancı Seyra, bir dala bağlı eski bir beşik ipine bakıyor. Elinde ağır bir mühür var. “Bu mühür ormanın alt kuşağını yakar, yürüyüş durur. İki el ister. Ben birini kaldıramadım.”"],
            [new("hear", "Üç gün yeter de", "“Yetsin.” Seyra ipi daldan çözmedi. “Karar verince fenerin yanına gel. Ben buradayım.”", [new StartDeadline("kok:due", Hours)])])
        {
            Details = ["“Kökler gündüz dinleniyor, gece yürüyor. İskeleye üç gecelik yolları kaldı. Üçüncü gece iki kol meydanda birleşecek. Arada kalan duvar da olur, insan da.”",
                "“Orman yanacaksa batıdaki oyma evler de yanar, önce onların uyarılması gerek. Kasaba taşınacaksa kayıkçılar toplanmalı, liman dağınık. İki iş de bütün gün sürer.”",
                "“Emri okuyan sensin. O emri taşa kopyalamışlar, aslı İlk Kök’te yazılı. Oraya inip dönmek de bir gün. Yazılan şey silinir mi, onu bilen ben değilim.”"], Requirement = s => At(s, "order") && s.Story.HasCompleted("kok-model"), ResumeAt = Village, Always = [Done("order")], Next = ["kok-prepare"] },

        // Hazırlıklar saat ilerletmez ve birbirini beklemez.
        new DialogueStoryEvent("kok-prepare", "Karardan önce", Map,
            ["Üç geceye her iş sığmaz. Hangi yolu seçeceksen önce onun hazırlığını yap. {kok}"],
            [new("warn", "Oyma evleri uyar · {kokuyar}", "Kapılara bohçalar kondu. Herkes hangi patikadan çıkacağını biliyor.", [Flag("warned"), new WarnTime()])
                { Requirement = s => !Has(s, "warned"), RequirementText = "Oyma evler uyarıldı" },
             new("boats", "Kayıkçıları topla · 1 gün", "On bir kayık iskeleye bağlandı. Kimse sırasını sormadı.", [Flag("boatmen"), new Wait(Day)])
                { Requirement = s => !Has(s, "boatmen"), RequirementText = "Kayıkçılar iskelede" },
             new("grove", "İlk Kök’e in · 1 gün", "", [Flag("grove"), new GroveTime()]),
             new("decide", "Son fenerin başına geç", "", [Flag("ready")])])
        {
            OneShot = false, ResumeAt = Village, CanPostpone = true,
            Requirement = s => At(s, "decide") && !Has(s, "ready") && !Has(s, "grove"), Always = [new PassTime()],
            Next = ["kok-night", "kok-elarion", "kok-relief", "kok-grove", "kok-choice", "kok-prepare"]
        },

        new DialogueStoryEvent("kok-elarion", "Son tarihçi", StoryScene.Image(Rooms + "kok-bg.png"),
            ["Son tarihçi Elarion köklerin arasında oturuyor. “Emir bu dokuya yazıldı. Dokuyu silersen yürüyüş durur. Köyün üç yüz yıllık bütün tanıklıkları da aynı dokuda. Kule’deki adamın yaptığını burada bir kereliğine sen yaparsın.”"],
            [new("learn", "Elarion’u dinle", "", [Flag("third")])])
        { Requirement = s => Has(s, "grove") && ElarionHere(s) && !Has(s, "third"), ResumeAt = Village, Next = ["kok-grove"] },
        new DialogueStoryEvent("kok-relief", "Kurucu kabartması", StoryScene.Image(Rooms + "feneralti-bg.png"),
            ["Kabartmanın gölgedeki kolu fenerin altından İlk Kök’e iniyor. Ustalar emri nereye yazdıklarını, onu neyin sildiğini de oymuş."],
            [new("learn", "Kolu izle", "", [Flag("third")])])
        { Requirement = s => Has(s, "grove") && !ElarionHere(s) && !Has(s, "third"), ResumeAt = Village, Next = ["kok-grove"] },
        new DialogueStoryEvent("kok-grove", "İlk Kök", StoryScene.Image(Rooms + "kok-bg.png"),
            ["Surun emri ile köyün tanıklıkları aynı dokuda duruyor, biri silinirse öteki de silinir. Bakım rafında tek bir boş levha var. Üstüne yalnız bir kayıt sığar."],
            [new("sample", "Silinecek anılardan birini dinle", "Bir kadın sınır taşının başında yemin ediyor. Bir çocuk adını heceliyor. Doku silinirse ikisi de susacak. Bunu artık bilerek yapabilirsin.", [Flag("sample")]),
             new("copy", "Boş levhaya bir kayıt al", "", [Flag("copying")])
                { Requirement = s => Copy(s) == "", RequirementText = "Levha dolu" },
             new("back", "Hazırlıklara dön", "", [new Leave("grove")])])
        {
            OneShot = false, ResumeAt = Village, Requirement = s => At(s, "decide") && Has(s, "grove") && Has(s, "third") && !Has(s, "copying"),
            Next = ["kok-copy", "kok-prepare", "kok-grove"]
        },
        new DialogueStoryEvent("kok-copy", "Tek levha", StoryScene.Image(Rooms + "kok-bg.png"),
            ["Bir kayıt sığar. Hangisi?"],
            [new("house", "Fen’in hane kaydı", "Levhada doğan çocukların adları var. Son satır Fen.", [Flag("copy", "house"), new Leave("copying")]),
             new("cradle", "Seyra’nın beşik türküsü", "Türkü iki nefes. İkincisinde ip gıcırdıyor.", [Flag("copy", "cradle"), new Leave("copying")]),
             new("border", "İki ailenin sınır yemini", "Bir elf ile bir yarı ork aynı taşa el koymuş. İki ses de seçiliyor.", [Flag("copy", "border"), new Leave("copying")]),
             new("back", "Şimdi seçme", "", [new Leave("copying")])])
        { OneShot = false, ResumeAt = Village, Requirement = s => At(s, "decide") && Has(s, "copying"), Next = ["kok-grove"] },

        new DialogueStoryEvent("kok-choice", "Son fener", Map,
            ["Yollardan yalnız birini seçebilirsin. Onaylamadan önce haritada neyin değişeceğini göreceksin."],
            [new("burn", "Elimi mühre koyuyorum", "", [Flag("weigh", Burn)]),
             new("boats", "Herkesi kayıklara bindirin", "", [Flag("weigh", Boats)]),
             new("forget", "Ağaçlara emri unutturalım", "", [Flag("weigh", Forget)])
                { Requirement = s => Has(s, "sample"), Hidden = true },
             new("back", "Hazırlıklara dön", "", [new Leave("ready")])])
        {
            OneShot = false, ResumeAt = Village, CanPostpone = true,
            Requirement = s => At(s, "decide") && Has(s, "ready") && !Has(s, "weigh"),
            Next = ["kok-sure-burn", "kok-sure-boats", "kok-sure-forget", "kok-prepare"]
        },
        Weigh(Burn, "Alt kuşak yanacak",
            "Yanar: alt kuşak, oyma evler, orman yolu ve kopyalanmamış hatıralar. Kalır: kasaba, şifahane, liman. Ulaşım kayığa, bazı otlar dışarıya kalır.",
            "Mührü birlikte bas", [Trust("Liman", 25), new CarvedHouses()]),
        Weigh(Boats, "Kasaba taşınacak",
            "Kapanır: meydan, pazar, eski iskele. Kalır: orman, oyma evler. Pazar, han ve şifacı karşı kıyıya taşınır. Meydandaki evler geri gelmez.",
            "Fenerden ilk ipi çöz", [Trust("Orman halkı", 20), Trust("Tüccarlar", -10), new LocalReputation(10)]),
        Weigh(Forget, "Koru susacak",
            "Silinir: bu korudaki bütün tanıklıklar, ölenlerin sesleri, sınır yeminleri. Kalır: ağaçlar ve iki yerleşim. Bakım mührü erir, bir daha kullanılamaz.",
            "Dokuyu sil", [Trust("Kökiskele", 10), Trust("Oyma evler", 10), Trust("Elf arşivcileri", -30), new LocalReputation(10)]),

        After("kok-burn-walk", "Kararmış kuşak", Burn, s => Has(s, "warned"),
            "Sur, iskeleye birkaç ev kala çöktü. Uyardığın aileler bohçalarıyla Kızılburç yoluna çıktı. Elarion daha yüksek bir koruya çekildi. Seyra ipin yanan ucunu cebine koydu."),
        After("kok-burn-lost", "Kararmış kuşak", Burn, s => !Has(s, "warned"),
            "Sur, iskeleye birkaç ev kala çöktü. Oyma evlerden kimin çıktığını bilen yok. Elarion daha yüksek bir koruya çekildi. Seyra kapı kapı isim yazıyor."),
        new SkillCheckStoryEvent("kok-rescue", "Son sefer", StoryScene.Image(Life + "roots-square.png"),
            ["Kayıkçılar toplanmadığı için seferler karıştı. Kökler kapanıyor, pazarın çatısında üç kişi kaldı. Tek kayıkla geri dönülebilir."],
            [Row("row", "Akıntıya karşı asıl", BackgroundStat.Strength), Row("steer", "Köklerin arasından süzül", BackgroundStat.Dexterity),
             Row("follow", "Kökün yönünü izle", BackgroundStat.Wisdom),
             new("leave", "Geri dönme", "Kayık dönmedi. Sabah çatıda kimse yoktu. Karşı kıyıda üç ad okundu.", [Flag("rescue", "left"), Trust("Orman halkı", -10), new LocalReputation(-15)])])
        { Requirement = s => Result(s) == Boats && !Has(s, "boatmen") && !Has(s, "rescue"), ResumeAt = Village, Next = ["kok-camp"] },
        After("kok-camp", "Karşı kıyı", Boats, s => Has(s, "boatmen") || Has(s, "rescue"),
            "İki kök duvarı meydanın üstünde birleşti. Eski iskele tabelası en yüksek dalda asılı kaldı. Sabah ilk çadırın önüne birisi “Kökiskele” yazdı."),
        After("kok-silence", "Sessiz koru", Forget, _ => true,
            "Damarlardaki ışık tek tek söndü. Kökler olduğu yerde kaldı. Seyra ağaca kızının adını sordu. Ağaç yalnız hışırdadı. Bir haritacı yola işaret koymaya geldi."),

        Fen(Burn, "Fen iskelede, terlikleri kül içinde. Evin yandığını biliyor. “Çizmeler?” diye sordu. Düğmeyi çoktan çıkarmış."),
        Fen(Boats, "Fen çadırın önündeki sandığın üstünde oturuyor. “Buradan bizim ağacı görebiliyorum.” Avucunda düğme var."),
        Fen(Forget, "Fen bu kez doğru basamakta. “Ev durdu. Ama artık gece hiç gıcırdamıyor.” Avucunda düğme var."),

        new DialogueStoryEvent("kok-wage", "Kasabanın payı", StoryScene.Image(Life + "roots-hat.png"),
            ["Fen’in annesi sana içi bozuk para dolu bir balıkçı şapkası uzattı. {kokson}"],
            [new("pay", "Parayı al · {kokpara} altın", "Şapkayı geri istedi. Kocasınınmış.", [new Wage(), new Settle(true)]),
             new("share", "Parayı kasabaya bırak", "Şapkayı hancının tezgâhına koydu. “Yolda kalana yatak parası bundan. İlk yolcu sensin.”", [Flag("bed"), new Settle(false)])])
        { Trigger = StoryTrigger.Search(Village), ResumeAt = Village, CanPostpone = true, Requirement = AtWage },
        new DialogueStoryEvent("kok-night", "Üçüncü gece", StoryScene.Image(Life + "roots-night.png"),
            ["Karar veren olmadı. Gece yarısı iki kök duvarı meydanın üstünde birleşti. Kasaba uykusundan çatı sesleriyle uyandı, herkes bulduğu kayığa atladı."],
            [new("fen", "Fen’in yanına otur", "{kokcizme}", [new ShowLoss()])])
        {
            Details = ["Sabah karşı kıyıda üç ad okundu. İkisi yaşlıydı, yürüyememişlerdi. Üçüncüsü Fen’in annesiydi. Evi kayaya bağlayan halat elindeydi, bırakmamıştı.",
                "Seyra mührü suya attı. “Tek el yetseydi keşke.” İlk çadırın önüne birisi “Kökiskele” yazdı. Altındaki evleri çizen olmadı."],
            Requirement = s => Late(s) && Has(s, "loss")
        },

        new DialogueStoryEvent("kok-exiles", "Avludaki çadırlar", StoryScene.Image(Life + "citadel-square.png"),
            ["Kızılburç avlusunda oyma evlerden gelen aileler çadır kurmuş. Yaşlı bir kadın kapı düğümünü çadır direğine bağlıyor. “Yolu sen söyledin. Eksik yok.”"],
            [new("listen", "Yanlarında otur", "Bohçalardan birinde kararmış bir dal parçası var. Ekecekleri yeri konuşuyorlar.", [Flag("met-families")])])
        { Trigger = StoryTrigger.Search(StoryCatalog.Redburg), Requirement = s => s.World.FamiliesAtRedburg, CanPostpone = true },
        new DialogueStoryEvent("kok-notices", "Kapıdaki ilanlar", StoryScene.Image(Life + "citadel-square.png"),
            ["Kale kapısında on dört ilan asılı. Hepsinde aynı köyün adı var. Birinin altına çocuk eliyle bir beşik çizilmiş. “Gören olursa Seyra’ya haber versin.”"],
            [new("read", "Adları tek tek oku", "Hiçbirini tanımıyorsun. Kapıdaki asker, her sabah birinin gelip ilanları düzelttiğini söyledi.", [Flag("read-notices")])])
        { Trigger = StoryTrigger.Search(StoryCatalog.Redburg), Requirement = s => s.World.MissingNotices, CanPostpone = true }
    ];

    private static StoryEvent Weigh(string ending, string title, string price, string confirm, StoryConsequence[] results) =>
        new DialogueStoryEvent("kok-sure-" + ending, title, Map, [price + " {kok}"],
            [new("do", confirm + " · geri alınamaz", "", [new Decide(ending), .. results]),
             new("back", "Bir daha düşün", "", [new Leave("weigh")])])
        {
            OneShot = false, ResumeAt = Village, CanPostpone = true,
            Requirement = s => At(s, "decide") && s.Story.Flags.GetValueOrDefault("kok:weigh") == ending,
            Next = ["kok-choice", "kok-burn-walk", "kok-burn-lost", "kok-rescue", "kok-camp", "kok-silence"]
        };

    private static StoryEvent After(string id, string title, string ending, Func<GameSession, bool> when, string text) =>
        new DialogueStoryEvent(id, title, Map, [text], [new("go", "Kıyıya dön", "Fen seni bekliyor.", [Flag("seen")])])
        { Requirement = s => Result(s) == ending && !Has(s, "seen") && when(s), ResumeAt = Village };

    private static StoryChoice Row(string id, string label, BackgroundStat stat) =>
        new(id, label, "Üç kişi de kayıkta. Arkanızdaki boşluk bir el genişliğindeydi.", [Flag("rescue", "saved")])
        {
            // Evin altındaki kökü işaretleyen oyuncu akıntıyı değil kökün yönünü okur.
            Check = new StoryCheck(stat, 12, Bonus: s => s.Story.Flags.GetValueOrDefault("kok:mother") == "mark" ? 2 : 0),
            FailureText = "Kök kayığa çarptı. Üçünü de aldın ama omzun açıldı.",
            Failure = [Flag("rescue", "saved"), new CostConsequence(health: -8)]
        };

    private static StoryEvent Fen(string ending, string text) =>
        new DialogueStoryEvent("kok-fen-" + ending, "Bir bakır düğme", StoryScene.Image(Life + "roots-square.png"), [text],
        [
            new("give", "Çizmeleri ver, düğmeyi al", "“Alacaksın. Yoksa bu yardım olur. Ben seni işe aldım.”",
                [new HandOver(true), Trust("Fen", 15)])
                { Requirement = s => Carries(s, Boots), RequirementText = "Çizmeler sende değil" },
            ending == Burn
                ? new("decline", "Çizmeleri ver, düğmeyi geri uzat", "Fen düğmeyi avucunda çevirdi. “O zaman borçluyum.” Çizmeleri giydi.",
                    [new HandOver(false), Trust("Fen", 15)]) { Requirement = s => Carries(s, Boots), RequirementText = "Çizmeler sende değil" }
                : new("later", "Şimdi değil", "", []),
            new("without", "Çizmeleri getiremediğini söyle", "Fen terliklerine baktı. “O zaman iş bitmedi. Ama akşam oldu.”", [new HandOver(false)])
                { Requirement = s => !Carries(s, Boots), RequirementText = "Çizmeler sende" }
        ])
        {
            Trigger = StoryTrigger.Arrive(Village), OneShot = false, CanPostpone = true,
            Requirement = s => At(s, "boots") && Result(s) == ending && Has(s, "seen"), Next = ["kok-wage"]
        };

    private sealed class Leave(string id) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Flags.Remove("kok:" + id);
    }

    // Tek yazma noktası. İkinci kez çağrılırsa ilk karar korunur.
    private sealed class Decide(string ending) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (Result(s) != "") return;
            Close(s, ending);
            s.Story.Quest(Key).CompleteObjective("decide");
            // Kayık herkesle birlikte seni de geçirir. Bölge kimliği aynı kalır.
            if (ending == Boats) s.PlaceAt(Village);
        }
    }

    private static void Close(GameSession s, string ending)
    {
        s.Story.SetFlag(Ending, ending);
        s.Story.SetFlag(Hour, s.TotalHours.ToString());
        foreach (string id in new[] { "weigh", "ready", "grove", "copying", "due" }) s.Story.Flags.Remove("kok:" + id);
        s.Living.StopBridgeWork();
    }

    // Üç gece dolarsa kimse seçmeden duvarlar birleşir. Dünya, dağınık kaçan kasabayı kayık sonu gibi okur.
    internal static void Lose(GameSession s)
    {
        Close(s, Boats);
        s.Story.SetFlag("kok:rescue", "late");
        s.Story.SetFlag("kok:loss");
        s.Story.Quest(Key).Fail("Üç gece doldu, kök duvarları Kökiskele’nin üstünde birleşti. Üç kişi öldü, biri Fen’in annesiydi.");
        s.Living.ChangeReputation("roots", -4);
        // Meydanda ya da kapanan yolda kalan oyuncu kasabayla birlikte karşı kıyıya geçer.
        if (s.CurrentHex == Village || RoadNetwork.World.Blocked(s.RoadNode, s.Map)) s.PlaceAt(Village);
    }

    private sealed class WarnTime : StoryConsequence
    {
        private int _hours;
        public override void Apply(GameSession s) => new Wait(_hours = WarnHours(s)).Apply(s);
        public override string Summary => new Wait(_hours).Summary;
    }

    // Yol bir kere öğrenilir. İkinci iniş gün yemez.
    private sealed class GroveTime : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (Has(s, "path")) return;
            s.Story.SetFlag("kok:path");
            new Wait(Day).Apply(s);
        }
    }

    private sealed class ShowLoss : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.Story.Flags.Remove("kok:loss");
            if (s.Player.Inventory.Items.OfType<QuestItem>().FirstOrDefault(x => x.QuestKey == Boots) is { } boots) s.Player.Inventory.Remove(boots);
        }
        public override string Summary => "Başarısız: Evimiz Dün Buradaydı · Kökiskele güveni −4";
    }

    private sealed class Wage : StoryConsequence
    {
        private int _gold;
        public override void Apply(GameSession s) => s.Player.Gold += _gold = Pay(s);
        public override string Summary => $"+{_gold} altın";
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.Living.ChangeReputation("roots", 2);
            string town = Result(s) switch
            {
                Burn => "Alt kuşak yandı, kasaba kurtuldu.",
                Boats => "Kasaba karşı kıyıya taşındı, orman kaldı.",
                _ => "Koru sustu, iki yerleşim de yerinde."
            };
            s.Story.Quest(Key).Complete(town + (Has(s, "noboots") ? " Çizmeler evde kaldı." : Carries(s, Button) ? " Fen’in düğmesi sende." : " Düğme Fen’de kaldı.")
                + (pay ? $" Kasaba {Pay(s)} altın topladı." : " Kasabanın parasını almadın, Kökiskele hanında yatak parası ödemezsin."));
        }
        public override string Summary => "Kökiskele güveni +2 · Tamamlandı: Evimiz Dün Buradaydı";
    }

    private sealed class CarvedHouses : StoryConsequence
    {
        private int _loss;
        public override void Apply(GameSession s)
        {
            _loss = Has(s, "warned") ? -10 : -30;
            s.Story.AddTrust("Oyma evler", _loss);
            // Yerleşimin ortak itibarı limanın ve oyma evlerin toplamıdır.
            s.Living.ChangeReputation("roots", 25 + _loss);
        }
        public override string Summary => $"Oyma evler güveni {_loss}";
    }

    private sealed class LocalReputation(int amount) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Living.ChangeReputation("roots", amount);
        public override string Summary => $"Kökiskele itibarı {amount:+#;-#}";
    }

    private sealed class HandOver(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            var boots = s.Player.Inventory.Items.OfType<QuestItem>().FirstOrDefault(x => x.QuestKey == Boots);
            if (boots != null) s.Player.Inventory.Remove(boots);
            if (pay) new ItemConsequence(() => new QuestItem("Bakır Düğme", Button)).Apply(s);
            if (boots == null) s.Story.SetFlag("kok:noboots");
            s.Story.Quest(Key).CompleteObjective("boots");
        }
        public override string Summary => pay ? "+Bakır Düğme" : "";
    }
}
