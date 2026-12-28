using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class AshQuest(string id, string name, string description, string goal)
    : SideQuest(id, name, description, new QuestObjective("bank", "Kül Yaylası", goal, AshHighlands.Bank))
{
    public override string KindName => Id == AshHighlands.Main ? "BÖLGE" : Id == AshHighlands.Secret ? "GİZLİ" : "YAN GÖREV";
}

// Bent yedi gün dayanır. Ocak ile kule bitince okul, üçü bitince sayım, sayımdan sonra kapaklar açılır.
// Süre dolarsa ya da oyuncu köyü bırakırsa köy kalıcı olarak yok olur.
public static class AshHighlands
{
    public const string Main = "ash-main", Secret = "ash-secret";
    public const string Kiln = "ash-kiln", Tower = "ash-tower", School = "ash-school";
    public const string Folder = "assets/final-production-v6/story/cinematics/ash-highlands";
    public const int Week = 168, Reward = 60;
    private const string Boss = "characters/boss-sprites-v2/volcanic-heart-of-caldera-titan-";
    public static readonly HexCoordinate Bank = FrontierRegion.All.Single(x => x.Id == "ash-highlands").Center;
    public static readonly string[] Sites = [Kiln, Tower, School];

    public static Quest[] Quests() =>
    [
        new AshQuest(Main, "Son Sefer", "Kül Yaylası’nın üstündeki bent çatladı, yedi gün sonra lav köye inecek. Salcı Rhea insanları karşıya geçirebiliyor ama köyü kurtarmak için yardım arıyor.", "Yedi gün dolmadan Kül Yaylası’ndaki iskeleye git ve salcı Rhea’yı bul."),
        new AshQuest(Kiln, "Ateşin Aynası", "Cam ustası Vesper kırk yıllık ocağını yanar bırakıp gidemiyor. Lavın parıltısında kapakları görmek için onun is camı gerek.", "İskeledeki haritada cam ocağını seç. Vesper’den is camını al ve ocağın ne olacağına karar ver."),
        new AshQuest(Tower, "Öteki Uç", "Rhea’nın babası Orvek vinç kulesinden ayrılmıyor. Kapakları kaldıracak zincir onda, ama salı da aynı zincir tutuyor.", "İskeledeki haritada vinç kulesini seç. Orvek’ten zinciri al."),
        new AshQuest(School, "Yoklama", "Eski kanalın planı okulun duvarında, yirmi yıllık çocuk resimlerinin altında. Öğretmen Maura dört öğrencisiyle orada bekliyor.", "İskeledeki haritada okulu seç. Duvardaki planı bul, Maura’yla çocukları iskeleye indir."),
        new AshQuest(Secret, "On Üçüncü Düğüm", "Rhea otuz yıldır herkesi karşıya geçirip kendisi bu yakada kaldı. Halatında on iki düğüm vardı, on üçüncüyü sen saydın.", "Rhea’yı da sala bindir.")
    ];

    private static bool Has(GameSession s, string flag) => s.Story.HasFlag(flag);
    private static string Flag(GameSession s, string flag) => s.Story.Flags.GetValueOrDefault(flag, "");
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Main).Status == QuestStatus.NotStarted;
    public static bool Saved(GameSession s, string id) => s.Story.Quest(id).Status == QuestStatus.Completed;
    public static bool AllDone(GameSession s) => Sites.All(id => Saved(s, id));
    public static int Seats(GameSession s) => (Saved(s, Kiln) ? 6 : 0) + (Saved(s, Tower) ? 1 : 0) + (Saved(s, School) ? 5 : 0);
    public static bool Ended(GameSession s) => Has(s, "ash:ending");
    public static bool VillageLost(GameSession s) => Flag(s, "ash:ending") == "spill";
    public static bool RheaDead(GameSession s) => Flag(s, "ash:rhea") == "dead";

    // Süre işi üstlenince, ilansız gelen için Rhea’yla konuşunca başlar.
    public static bool Ticking(GameSession s) => s.Story.IsActive(Main) && Has(s, "ash:due") && !Ended(s);
    public static int HoursLeft(GameSession s) => int.TryParse(Flag(s, "ash:due"), out int due) ? Math.Max(0, due - s.TotalHours) : Week;
    public static int Spans(GameSession s) => (HoursLeft(s) + 23) / 24;
    public static string LeftText(GameSession s)
    {
        int days = HoursLeft(s) / 24, hours = HoursLeft(s) % 24;
        return days == 0 ? $"{hours} saat" : hours == 0 ? $"{days} gün" : $"{days} gün {hours} saat";
    }

    public static bool Reachable(GameSession s, string site) => Sites.Contains(site) && s.Story.IsActive(site)
        && (site != School || Saved(s, Kiln) && Saved(s, Tower));
    public static bool CanTravel(GameSession s) => Sites.Any(site => Reachable(s, site));
    private static bool AtBank(GameSession s) => s.Story.IsActive(Main) && Has(s, "ash:met") && !Has(s, "ash:target") && !Has(s, "ash:battle") && !Ended(s);
    public static bool ShowMap(GameSession s) => AtBank(s) && CanTravel(s);
    private static bool AtDam(GameSession s) => AtBank(s) && AllDone(s) && Has(s, "ash:rhea");
    public static int Pay(GameSession s) => Reward - (Has(s, "ash:cracked") ? 10 : 0) - (Has(s, "ash:scraped") ? 5 : 0);

    private static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet = true };
    // Eski film yeni sahneyi anlatmıyorsa yalnız uyan karesi durur.
    private static StoryScene Still(string name, bool close = false) => StoryScene.Image($"{Folder}/{name}.png") with { Still = 0, Closeup = close };
    private static QuestConsequence Start(string id) => new(id, QuestChange.Start);
    private static QuestConsequence Finish(string id, string note) => new(id, QuestChange.Complete, note: note);
    private static FlagConsequence Mark(string key, string value = "1") => new(key, value);
    private static readonly string[] Onward = ["ash-exile", "ash-rope", "ash-routes", "ash-count", "ash-return", "ash-dam"];

    private static StoryEvent Visit(string id, string title, string film, string text, string[] details, string note, params StoryChoice[] choices) =>
        new DialogueStoryEvent(id, title, StoryScene.Image($"{Folder}/{film}.png"), [text], choices)
        {
            Details = details,
            Requirement = s => Flag(s, "ash:target") == id && s.Story.IsActive(id),
            ResumeAt = Bank, Always = [Finish(id, note), new ClearFlag("ash:target"), new OpenSchool(), new PassTime()], Next = Onward
        };

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("ash-letter", "Kül Yaylası yardım arıyor", StoryScene.Image($"{Folder}/map.png"),
            ["Kül Yaylası’nın bendi yedi gün sonra yıkılacak. Salcı Rhea köyü lavdan kurtarmak için yardım arıyor, köy yerinde kalırsa ücret ödeyecek."],
            [new("take", "İşi üstlen · yedi günün var", "Yedi günlük süre başladı. Günlükteki ROTAYI GÖSTER iskelenin yolunu açar.", [Start(Main), new StartClock()])])
        {
            Requirement = CanRead, CanPostpone = true,
            Notice = new("Kül Yaylası’nın üstündeki bent çatladı. Çatlak her gün bir karış uzuyor. Babam ölçtü, geriye yedi karış kaldı. Yedi gün sonra bent açılacak, arkasındaki lav köye inecek.\nİnsanları salımla karşıya geçirebilirim. Köyü geçiremem. Lavı eski kanala çevirirsek köy de kurtulur ama bunun için dışarıdan bir çift el lazım.\nEli iş tutan, yokuştan yılmayan biri varsa iskelede beni bulsun. Ücretini köy yerinde kalırsa öderim. Kalmazsa ödeyecek evim de olmaz.",
                "Salcı Rhea", "Kül Yaylası’ndaki iskele · salcı Rhea’yı bul")
            { Margin = "Dört küçük el izi ve tek bir sözcük: “Lütfen.”", Voice = "Hancı: “Yayla altmış iki saat çeker. Yedi günün neredeyse üçü yolda gider. Çorbanı içeceksen sıcak iç.”" }
        },
        new DialogueStoryEvent("ash-ferry", "Son Sefer", Film("ferry"),
            ["Sal kıyıda bağlı duruyor, halatında on iki düğüm var. Rhea başıyla köyün üstündeki bendi gösterdi. “Geriye {ashkaris} karış kaldı.”"],
            [new("begin", "Kabul et · köyü de kurtaralım", "“İyi. Acele et ama koşma. Koşan adam yokuşta iki kere yorulur.”", [])])
        {
            Details = ["“O gördüğün duvar değil, nöbetçi. Köyü kuranlar lavın önüne taştan bir dev oturtmuş. Yüz yıldır sırtıyla tutuyor. Şimdi sırtı çatladı.”",
                "“Köylünün çoğunu karşıya taşıdım. On iki kişi kaldı. Vesper ocağını, babam vincini, Maura okulunu bırakmıyor. Kızamıyorum da, köyü kurtaracak üç şey onların elinde.”",
                "“Eskiden lavı bir kanal göle indirirmiş. Kanalın üç kapağı var. Parıltıda onları görmek için Vesper’in is camı, kaldırmak için babamın zinciri, yerlerini bilmek için okulun duvarındaki eski plan gerek.”",
                "“Önce ocakla kuleye git, hangisinden başlarsan başla. Okul en sona kalsın. Maura, iskele hazır olmadan çocukları yola çıkarmaz. Herkes karşıya geçmeden de kapaklara dokunma. Lav göle dökülünce su kaynar.”",
                "“Köy yerinde kalırsa altmış altın veririm. Her işin usulü de var, kestirmesi de. Usulü zaman yer, kestirmesi bir şey kırar. Kırılanı ücretinden düşerim.”"],
            Trigger = StoryTrigger.Arrive(Bank), CanPostpone = true, OneShot = false,
            Requirement = s => !Has(s, "ash:met") && !Ended(s) && s.Story.Quest(Main).Status is (QuestStatus.NotStarted or QuestStatus.Active),
            Always = [Start(Main), new StartClock(), Mark("ash:met"), Start(Kiln), Start(Tower), new OpenSchool()], Next = Onward
        },
        new AshRoutes(),
        Visit(Kiln, "Ateşin Aynası", "kiln-intro",
            "Vesper tezgâhtaki altı bardaktan beşini ustalarına dağıttı. Sonuncusunu ters çevirdi. “Dönünce tozunu almayayım.”",
            ["“İs camı rafta, al. Onunla lavın içine bile bakarsın. Benim derdim ocak. Yanar bırakırsam çatıyı alır, birden söndürürsem taşı çatlar. Kırk yıllık taş bu, altı kişi ondan ekmek yiyor.”"],
            "Vesper’den is camını aldın. Altı camcı iskeleye indi.",
            new("cool", "Ocağı ağır ağır soğut · 1 gün", "Kapağı bütün gün parmak parmak kapattınız. Gece yarısı ateş kendiliğinden uyudu. Vesper boş durmamış, koluna camdan bir kalkan bağladı.",
                [Mark("ash:cooled"), new ItemConsequence(() => new Armor("Köz Aynası", 32, 1, 2, EquipmentSlot.OffHand, ItemRarity.Rare)), new Wait(24)]) { SuccessImage = $"{Folder}/kiln-cooled.png" },
            new("bucket", "Kovayı dök · 2 saat", "Ocak gürledi, sonra boydan boya çatladı. Vesper uzun süre sustu. “Haklısın. Köy giderse ocak da giderdi. Yine de sesini duymasaydım iyiydi.”",
                [Mark("ash:cracked"), new Wait(2)]) { SuccessImage = $"{Folder}/kiln-cracked.png" }),
        Visit(Tower, "Öteki Uç", "tower-intro",
            "Orvek tek eliyle zinciri tutuyor, öbürüyle çayını. “Kızım nerede?” İskelede olduğunu söyledin. “Yine mi? Bu vinci ona, bir gün bu köyden gidebilsin diye yapmıştım. Otuz yıldır herkesi götürdü, kendisi kaldı.”",
            ["“Kapakları bu zincir kaldırır, helal olsun. Kulenin yük hattı bendin dibine kadar çıkar. Otuz yıldır her bahar o hatla gidip devin sırtını yamarım. Beni tanır, sesini çıkarmaz.”",
                "“Yalnız şu an salı da bu zincir tutuyor. Çekip alırsan halatın ucunda Rhea’nın kolları kalır.”"],
            "Orvek zinciri bendin dibine gönderdi ve iskeleye indi.",
            new("stones", "Zincirin yerine taş as · 1 gün", "Kuyudan dört değirmen taşı çektiniz. Orvek hattı bıraktı, sal kıpırdamadı. “Bu taş durdukça kimsenin tutması gerekmez.” Boş kalan ellerine baktı, sonra çayını iki eliyle içti.",
                [Mark("ash:stones"), new Wait(24)]) { SuccessImage = $"{Folder}/tower-stones.png" },
            new("trap", "Zinciri hemen sök · 2 saat", "Aşağıda Rhea halata iki koluyla asıldı. Bende çıktınız, Orvek zincirin ucunu devin ayağına doladı. Dev bir gözünü araladı, onu görünce geri kapadı. “Otuz yıllık komşuya yapılacak iş değil. Umarım gerekmez.”",
                [Mark("ash:trap"), new Wait(2)]) { SuccessImage = $"{Folder}/tower-chain.png" }),
        Visit(School, "Yoklama", "school-intro",
            "Maura yoklamayı bitirip duvarı gösterdi. “Kanalın planı orada. Yirmi yıldır her sınıf üstüne resim yaptı. Bir kanalımız var, bir de üç yüz balığımız.”",
            ["Küçük Finn elini kaldırdı. “Kapakların şarkısı var. Önce sofrayı kur, sonra koridoru süpür, kapıyı en son aç. Misafir aç gelir.” Maura kalakaldı. “Ben onu yıllardır görgü dersi diye öğretiyorum.”",
                "Finn yoklama defterine uzandı. “Bir kişiyi daha yazmadınız. Bizi götürecek teyzeyi.”"],
            "Kapakların yerini öğrendin. Maura ve dört öğrenci iskeleye indi.",
            new("plan", "Resimleri tek tek indir · 12 saat", "Çocuklar her resmin arkasına sahibinin adını yazdı. En alttan kanal çıktı. Üç kapağın yanında bir, iki, üç yazıyordu.",
                [Mark("ash:plan"), new Wait(12)]) { SuccessImage = $"{Folder}/school-plan.png" },
            new("scrape", "Duvarı kazı · 1 saat", "Balıklarla birlikte rakamlar da döküldü. Kapakların yeri kaldı, sırası gitti. Maura yine de yanıklarını sardı, cebine iki şişe koydu. “Çocuklar sana kızgın. Haklılar ama geçer.”",
                [Mark("ash:scraped"), CostConsequence.FullHeal(), new ItemConsequence(Potion), new ItemConsequence(Potion), new Wait(1)]) { SuccessImage = $"{Folder}/school-scraped.png" }),
        new DialogueStoryEvent("ash-count", "Sayım", Film("ferry"),
            ["Altı camcı, okuldan beş kişi ve Orvek iskelede toplandı. Her biri halattaki bir düğümü tuttu. Rhea başını kaldırmadan sordu. “Düğüm sayısı belli. Sen say, kaç kişiyiz?”"],
            [
                new("twelve", "“On iki.”", "“On iki düğüm, on iki el.” Sal karşıya vardı, Rhea bu yakada kaldı. “Sen kapaklara git. Ters giderse koş gel, seni karşıya çekerim.” Onu kimin çekeceğini söylemedi.", [new Count(12), new Wait(2)]),
                new("thirteen", "“On üç.”", "{ashsayim}", [new Count(13), new Wait(2)])
            ])
        { Requirement = s => AtBank(s) && AllDone(s) && !Has(s, "ash:rhea"), ResumeAt = Bank, CanPostpone = true, Always = [new PassTime()], Next = Onward },
        new DialogueStoryEvent("ash-return", "Dönüş seferi", Film("return"),
            ["Rhea son yolcusunu her zamanki gibi eliyle uğurladı. Bu defa kıyıdakiler dağılmadı. Boş sal ona döndü. Otuz yıldır ilk kez kendi salına yolcu olarak bindi."])
        {
            Requirement = s => AtDam(s) && Flag(s, "ash:rhea") == "across", ResumeAt = Bank, Next = ["ash-dam"],
            Always = [Finish(Secret, "Rhea’yı da saydın. Otuz yıldır ilk kez kendi salına yolcu olarak bindi."), new ItemConsequence(() => new Armor("Rhea'nın Düğümü", 40, .1, 1, EquipmentSlot.Accessory, ItemRarity.Epic))]
        },
        new DialogueStoryEvent("ash-dam", "Üç kapak", Film("titan"),
            ["Taş dev gözlerini araladı. Sırtındaki çatlaktan lav sızıyor. Tek işi var, köye lav sokmamak. Taştığını görürse kimin yaptığına bakmaz."],
            [
                new("open", "Kapakları aç", "", [Mark("ash:gates")]),
                new("spill", "Köyü bırak, iskeleye koş", "Zinciri kapağın üstünde bıraktın ve koştun. Arkanda taş çatırdadı.", [new Abandon()])
            ])
        {
            Details = ["İs camının ardında üç kapak belirdi. Göl kapağı en aşağıda, suyun kıyısında. Kanal kapağı ortada, köyün yanında. Bent kapağı yukarıda, devin dizinin dibinde."],
            Requirement = s => AtDam(s) && !Has(s, "ash:gates") && (Flag(s, "ash:rhea") != "across" || s.Story.HasCompleted("ash-return")),
            OneShot = false, ResumeAt = Bank, CanPostpone = true, Next = ["ash-gates", "ash-exile", "ash-rope"]
        },
        new AshGates(),
        new CombatStoryEvent("ash-titan", "Bentbekçisi",
            s => new MiniBossNpc("Bentbekçisi", "boss.volcanic.heart-of-caldera-titan", 18 + s.Player.Level*2, 12,
                new FighterClass(), 22, "Kor Yumruk") { Weapon = new Weapon("ember", "Kor Yumruk", 0, 0, 6), Traits = EnemyTraits.Armored | EnemyTraits.Large },
            Boss+"idle-v1.png", Boss+"attack-v1.png", [Mark("ash:ending", "victory"), new ClearFlag("ash:battle")])
        {
            Requirement = s => Has(s, "ash:battle") && !Ended(s), FleeAllowed = true, ResumeAt = Bank,
            // Dev kaçanın peşinden gelmez, önünde kalan köye yürür.
            OnFlee = s => Lose(s, "fled"),
            PlayerDamageBonus = s => Has(s, "ash:trap") ? 3 : 0, Next = ["ash-home"]
        },
        new DialogueStoryEvent("ash-home", "Köy yerinde", Film("home"),
            ["Akşam bentten duman yerine buhar çıktı. Köylüler salla geri döndü. Herkes kendi evine baktı, sonra komşusununkine."],
            [new("visit", "Rhea’nın yanına git", "İskeleye inene kadar üç kişi elini sıktı. Adını sormadılar, biliyorlardı.", [new TownTrust("ash", "Kül Yaylası", 2)])])
        {
            Details = ["{ashdugum}"],
            Requirement = s => Ended(s) && !VillageLost(s) && s.Story.IsActive(Main), ResumeAt = Bank, Next = ["ash-pay"]
        },
        new DialogueStoryEvent("ash-pay", "Rhea’yla hesap", StoryScene.Image($"{Folder}/rhea-pay.png"),
            ["“Babam taşları, Vesper ocağı, Maura duvarı anlattı. Üçü de seni başka biriymiş gibi anlattı. Gel hesabı birlikte yapalım.”"],
            [
                new("pay", "Ücretini al · {ashucret} altın", "Rhea keseyi uzattı. “Köy yerinde. Sen de hak ettin. İkisi her zaman bir arada olmaz.”", [new Settle(true)]),
                new("share", "Ücretini köyün onarımına bırak", "Rhea keseyi geri bağlamadı, Vesper’e attı. Sonra salın başına bir döşek serdi. “Bu iskelede sana gece parası yok.”", [Mark("ash:bed"), new Settle(false)])
            ])
        {
            Details = ["{ashhesap}"],
            Requirement = s => s.Story.IsActive(Main) && s.Story.HasCompleted("ash-home"), ResumeAt = Bank, CanPostpone = true
        },
        Loss("ash-exile", false, "Köye son kez bak", "Dönecek ev kalmadı. Rhea’nın salı karşı kıyıda bağlı duruyor."),
        Loss("ash-rope", true, "Halatı topla", "Halatın ucunu Orvek’e verdin. Kimse konuşmadı."),
        Reunion(false), Reunion(true),
        new DialogueStoryEvent("ash-pier", "Boş iskele", StoryScene.Image($"{Folder}/empty-pier.png"),
            ["Orvek halatın kopuk ucunu dizine koymuş. “Vinci kızım bir gün gidebilsin diye yapmıştım. Otuz yıl ne zaman gideceğini sordum. Bir kere olsun, onu kim çekecek diye sormadım.”"])
        {
            Details = ["{ashkayip}Finn defterini açtı. On üçüncü satırda Rhea’nın adı yazılıydı. “Bir kişiyi yazmadınız demiştim.”"],
            Trigger = StoryTrigger.Search(Bank), CanPostpone = true, OneShot = false, Requirement = s => RheaDead(s) && !Has(s, "ash:loss")
        }
    ];

    // Köyün yok oluşu nerede olunursa olunsun bir sonraki adımda görülür. StoryDirector.Urgent bunu öne alır.
    private static StoryEvent Loss(string id, bool dead, string choice, string result) =>
        new DialogueStoryEvent(id, "Köy gitti", StoryScene.Image($"{Folder}/{(dead ? "rhea-rope" : "village-lost")}.png"), ["{ashson}"],
            [new StoryChoice("look", choice, result, Fallen()) { Requirement = s => !Has(s, "ash:away"), Hidden = true },
             new StoryChoice("far", "Kâğıdı katla", "Yetişemediğin köyün adı haritada duruyor.", Fallen()) { Requirement = s => Has(s, "ash:away"), Hidden = true }])
        { Details = ["Lav önce okula indi, sonra ocağa, en son kuleye. {ashrhea}"], Requirement = s => Has(s, "ash:loss") && RheaDead(s) == dead };

    private static StoryConsequence[] Fallen() => [new ClearFlag("ash:loss", "Başarısız: Son Sefer · Kül Yaylası güveni −2")];

    private static StoryEvent Reunion(bool flooded) =>
        new DialogueStoryEvent(flooded ? "ash-ruins" : "ash-bank", "Kül Yaylası", flooded ? Film("exile") : StoryScene.Image($"{Folder}/map.png"),
            [flooded ? "Rhea yıkılan evlerin kapılarını sudan toplamış. Üçünü yan yana yatırıp bir sofra kurmuş. “Şarkıdaki sırayı şimdi anladım. Sofra varmış, kapı varmış. Arası gitmiş.”"
                : "Rhea iskelede bir çaydanlık kaynatıyor. Suyun üstünde hâlâ ince bir kül tabakası var. Kimin yanına oturacaksın?"],
            [Talk(Kiln, "Vesper", flooded ? "Vesper avucuna siyah bir cam parçası koydu. “O bardaktan kalan bu. Yeni ocağın ilk bardağına katacağım.”" : "{ashvesper}"),
             Talk(Tower, "Orvek", flooded ? "“Otuz yıl o vinci çevirdim. Şimdi ellerimi nereye koyacağımı bilmiyorum.”"
                : "“Kızım bu sabah geç kaldı. Ne güzel şeymiş birinin uyuyakalmasına sevinebilmek.”"),
             Talk(School, "Finn", "Finn defterini uzattı. “Seni de yazdım. Hep birini unutuyorlar.” Son satırda adının yanında küçük bir kayık var."),
             new StoryChoice("rest", "Döşekte dinlen", "Dalga sesiyle uyudun, çaydanlık sesiyle uyandın.", [CostConsequence.FullHeal()]) { Requirement = s => Has(s, "ash:bed"), Hidden = true }])
        { Trigger = StoryTrigger.Search(Bank), CanPostpone = true, OneShot = false, Requirement = s => s.Story.Quest(Main).Status is (QuestStatus.Completed or QuestStatus.Failed) && VillageLost(s) == flooded && !RheaDead(s) && !Has(s, "ash:loss") };

    private static Consumable Potion() => new("İyileştirme İksiri", 10, .3, 6);
    private static StoryChoice Talk(string id, string name, string text) => new(name, name, text, [])
        { Requirement = s => Saved(s, id), RequirementText = "Yukarı yoldan gitti." };

    // Saat her ilerlediğinde bakılır.
    internal static void Tick(GameSession s)
    {
        if (Ticking(s) && HoursLeft(s) == 0) Lose(s, "late");
    }

    internal static void Lose(GameSession s, string how)
    {
        if (Ended(s) || !s.Story.IsActive(Main)) return;
        s.Story.SetFlag("ash:ending", "spill");
        s.Story.SetFlag("ash:end", how);
        s.Story.SetFlag("ash:loss");
        if (s.CurrentHex != Bank) s.Story.SetFlag("ash:away");
        if (Flag(s, "ash:rhea") == "behind") s.Story.SetFlag("ash:rhea", "dead");
        else if (!Has(s, "ash:rhea")) s.Story.SetFlag("ash:upper");
        foreach (string flag in new[] { "ash:target", "ash:gates", "ash:battle" }) s.Story.Flags.Remove(flag);
        foreach (string site in Sites.Where(s.Story.IsActive)) s.Story.Quest(site).Fail("Bent açılmadan yetişemedin. Oradakiler yukarı yoldan kaçıp kurtuldu.");
        s.Story.Quest(Main).Fail(RheaDead(s) ? "Köy lavın altında kaldı. Halatın başında bekleyen Rhea öldü." : "Köy lavın altında kaldı. İnsanlar kurtuldu, dönecek evleri yok.");
        s.Living.ChangeReputation("ash", -2);
    }

    // Eski sürümde yarım kalan iş yeni süreyle başa sarılır, bitmiş ziyaretler sayılır.
    internal static void Restore(GameSession s)
    {
        if (!s.Story.IsActive(Main)) return;
        if (VillageLost(s) && !Has(s, "ash:end")) { s.Story.Flags.Remove("ash:ending"); Lose(s, "left"); return; }
        if (Ended(s) || Has(s, "ash:due")) return;
        foreach (string flag in new[] { "ash:target", "ash:battle", "ash:time", "ash:mirror", "ash:rope", "ash:wheel" }) s.Story.Flags.Remove(flag);
        foreach (string id in new[] { School, Secret }) if (s.Story.IsActive(id)) s.Story.Quest(id).Restore(QuestStatus.NotStarted, [], null, false);
        s.Story.SetFlag("ash:due", (s.TotalHours + Week).ToString());
    }

    // Metinlerdeki {ash...} yerleri, oyuncunun yaptıklarına göre dolar.
    internal static string Fill(GameSession s, string text)
    {
        bool away = Has(s, "ash:away"), late = Flag(s, "ash:end") is "late" or "", stones = Has(s, "ash:stones"), across = Flag(s, "ash:rhea") == "across";
        const string haunt = "“İnsanı taşırım, köyü taşıyamam demiştim. Haklı çıkmanın bu kadar ağır olduğunu bilmiyordum.”";
        bool cracked = Has(s, "ash:cracked"), scraped = Has(s, "ash:scraped");
        foreach (var (key, value) in new (string, Func<string>)[]
        {
            ("{ashkaris}", () => Spans(s) switch { 1 => "bir", 2 => "iki", 3 => "üç", 4 => "dört", 5 => "beş", 6 => "altı", _ => "yedi" }),
            ("{ashucret}", () => Pay(s).ToString()),
            ("{ashsayim}", () => stones ? "Rhea dönüp kimi unuttuğunu aradı. Finn parmağıyla onu gösterdi. Halatı taş tutuyordu. İlk kez kimsenin kalması gerekmiyordu."
                : "“Doğru saydın. Ama halat bende. Bırakırsam on ikisi gider.” Sal onsuz geçti. “Sen kapaklara git. Ters giderse koş gel, seni karşıya çekerim.” Onu kimin çekeceğini söylemedi."),
            ("{ashdugum}", () => across ? "Finn halatta on iki düğüm saydı. On üçüncüyü Rhea’yla birlikte attılar. “Bir dahaki sefere en başta kendini say.”"
                : "Finn düğümleri iki kez saydı. “On iki. Biz on üç kişiyiz.” Rhea halatı topladı. “Biliyorum. Ben hep sonradan sayılırım.”"),
            ("{ashhesap}", () => (cracked, scraped) switch
            {
                (false, false) => "“Kesecek bir şey bulamadım. İki kere baktım, huyumdur. Altmış altın.”",
                (true, false) => "“Ocağın taşı çatladı. Köy durduğu için sana kızamıyorlar, onların yerine ben on altın kesiyorum. Elli kaldı.”",
                (false, true) => "“Duvarda yirmi yılın balığı vardı. Beş altın kesiyorum, boya alacağım. Çocuklar yenisine seni de çizecekmiş. Balık olarak.”",
                _ => "“Ocağın taşı çatladı, ona on altın. Duvardaki yirmi yıllık balıklar da gitti, boyaya beş. Kırk beş kaldı. Çocuklar yenisine seni de çizecekmiş. Balık olarak.”"
            }),
            ("{ashvesper}", () => cracked ? "“Yeni ocağın ilk taşını koydum. Eskisinden bir parça da içinde. Yenisi nereden geldiğini bilsin diye.”"
                : "“Bardağı ters çevirmiştim ya. İçinde bir uğur böceği buldum.” Vesper gülümsedi. “İkimiz de ocağı terk etmeye hevesli değilmişiz.”"),
            ("{ashson}", () => (away ? "Haber sana yolda ulaştı. " : "") + (late ? "Çatlak son karışını da yürüdü. Dev ayağa kalktı, çünkü artık sırtını dayayacak bir şey kalmamıştı."
                : "Bent o gece açıldı. Kapakların başında kimse yoktu.")),
            ("{ashrhea}", () => RheaDead(s)
                ? (stones ? "Kule yıkılınca halatı tutan taşlar düştü, boşalan halatı Rhea yakaladı. " : "") + (late
                    ? "Son ana kadar halatın başında seni bekledi. Karşı kıyıdakiler halatın gevşediğini gördü."
                    : "Rhea seni sala itti ve halata asıldı. Karşı kıyıya vardığında halat gevşedi. Öbür ucunda çeken kimse kalmamıştı.")
                : (Has(s, "ash:upper") ? "Rhea kalanları yukarı yoldan çıkardı. " : "") + (away ? "Gönderdiği kâğıt kısaydı. " : "Köye değil, halatına baktı. ") + haunt),
            ("{ashkayip}", () => stones ? "“O gün halatı taş tutuyordu. Kimsenin kalması gerekmiyordu. Ben de saymadım.” " : "")
        })
            if (text.Contains(key)) text = text.Replace(key, value());
        return text;
    }

    private sealed class StartClock : StoryConsequence
    {
        public override void Apply(GameSession s) { if (!Has(s, "ash:due")) s.Story.SetFlag("ash:due", (s.TotalHours + Week).ToString()); }
    }

    private sealed class OpenSchool : StoryConsequence
    {
        public override void Apply(GameSession s) { if (Saved(s, Kiln) && Saved(s, Tower)) s.Story.Quest(School).Start(); }
    }

    // On üç demek, halatı Rhea’nın yerine taş tutuyorsa işe yarar.
    private sealed class Count(int people) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.SetFlag("ash:rhea", people == 13 && Has(s, "ash:stones") ? "across" : "behind");
    }

    private sealed class Abandon : StoryConsequence
    {
        public override void Apply(GameSession s) => Lose(s, "left");
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (pay) s.Player.Gold += Pay(s);
            string how = Flag(s, "ash:ending") == "victory" ? "Bentbekçisi’ni yendin, lav kanala döndü." : "Lavı eski kanaldan göle indirdin.";
            s.Story.Quest(Main).Complete($"{how} Kül Yaylası yerinde duruyor. " + (pay ? $"Rhea {Pay(s)} altın ödedi." : "Ücretini köyün onarımına bıraktın. İskelede ÇEVREYİ ARA ile ücretsiz dinlenebilirsin."));
        }
        public override string Summary => "Tamamlandı: Son Sefer";
    }
}
