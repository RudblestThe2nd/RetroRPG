using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class MineQuest(string id, string name, string description, params QuestObjective[] objectives)
    : SideQuest(id, name, description, objectives)
{
    public override string KindName => Id == SlateMines.Shift ? "BÖLGE" : Id == SlateMines.Vault ? "GİZLİ" : "YAN GÖREV";
}

public static class SlateMines
{
    public const string Shift = "mine-shift", Lift = "mine-lift", Goat = "mine-goat", Echo = "mine-echo", Vault = "mine-vault";
    public const string Folder = "assets/final-production-v6/story/cinematics/slate-mines/pixel";
    public static readonly HexCoordinate Entrance = FrontierRegion.All.Single(x => x.Id == "slate-mines").Center;
    public static readonly HexCoordinate Hall = new(-26, -13);
    public static readonly HexCoordinate Cage = new(-24, -12);
    public static readonly HexCoordinate Rails = new(-25, -14);
    public static readonly HexCoordinate Cistern = new(-26, -12);
    private const string Boss = "characters/boss-sprites-v2/underground-deepstone-leviathan-";
    private static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet = true };
    private static QuestConsequence Start(string id) => new(id, QuestChange.Start);
    private static QuestConsequence End(string id, string note) => new(id, QuestChange.Complete, note: note);
    public static bool CanReadNotice(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Shift).Status == QuestStatus.NotStarted;
    public static bool IsClear(GameSession s) => s.Story.HasFlag("mine:open");
    private static bool Done(GameSession s, string id) => s.Story.Quest(id).Status == QuestStatus.Completed;
    // Çan salonu ancak vinç, vagon ve sarnıç işleri bitince açılır.
    public static bool HallOpen(GameSession s) => Done(s, Lift) && Done(s, Goat) && Done(s, Echo);
    private static bool Working(GameSession s) => s.Story.IsActive(Shift) && s.Story.HasCompleted("mine-arrival") && !IsClear(s);

    public static Quest[] Quests() =>
    [
        new MineQuest(Shift, "Son Vardiya", "Arduvaz Ocakları’nda üç madenci son vardiyadan çıkmadı. Ustabaşı Grum onların hâlâ kurtarılabileceğini düşünüyor. Aşağıdaki kapıyı yalnız vardiya çanları açıyor.",
            new QuestObjective("arrive", "Ocak girişi", "Arduvaz Ocakları’nın girişine git ve ustabaşı Grum’la konuş.", Entrance),
            new QuestObjective("jobs", "Grum’un üç işi", "Güney vincindeki Runa’yı indir, ray makasında vagonu durdur. Sonra sarnıçtaki kâtip Brynna’ya git."),
            new QuestObjective("door", "Çan salonu", "Girişin batısındaki çan salonuna git. Vardiya çanlarını doğru sırayla çalıp kapıyı aç.", Hall),
            new QuestObjective("report", "Grum’a rapor", "Ocağın girişine dön. Grum’a neler yaptığını anlat ve ücretini konuş.", Entrance)),
        new MineQuest(Lift, "Askıda Bir Usta", "Ocağın çırağı Runa güney vincindeki kafeste asılı kaldı, halat kopmak üzere. Vardiya çanlarının sırasını o biliyor.",
            new QuestObjective("lever", "Güney vinci", "Ocağın güney vincine git ve Runa’yı kafesten indir.", Cage)),
        new MineQuest(Goat, "Freni Kim Yedi?", "Kömür adlı keçi, cevher vagonunun fren kayışını kapıp kaçtı. Freni olmayan vagon yokuştan aşağı kayıyor.",
            new QuestObjective("rails", "Ray makası", "Ocağın kuzeyindeki ray makasına git. Makası çevirip vagonu durdur.", Rails)),
        new MineQuest(Echo, "Duvarın Öte Yanı", "Ocağın kâtibi Brynna, su dolu sarnıcın altından bir çocuk şarkısı duyduğunu söylüyor.",
            new QuestObjective("echo", "Sarnıç", "Ocağın sarnıcına git ve Brynna’yla suyun altından gelen sesi dinle.", Cistern)),
        new MineQuest(Vault, "Tersine Ninni", "Madenin altındaki eski şehrin ustaları aletlerini duvardaki bir bölmeye saklamış. Kapıyı açan ezgi tersten çalınınca o bölme de açılıyor.",
            new QuestObjective("reverse", "Gizli bölme", "Çan salonunda dört sesi sondan başa doğru çal.", Hall))
    ];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("mine-notice", "Arduvaz’da üç madenci kayıp", Film("entrance"),
            ["Arduvaz Ocakları’nda üç madenci vardiyadan çıkmadı. Ustabaşı Grum onları aramaya inecek birini arıyor, ücretini ödeyecek."],
            [new("take", "İşi üstlen · madencileri ara", "Kâğıdı katlayıp aldın. Günlükteki ROTAYI GÖSTER ocağın yolunu açar.", [Start(Shift)])])
        {
            Requirement = CanReadNotice, CanPostpone = true,
            Notice = new("Arduvaz Ocakları’nda üç madencim son vardiyadan çıkmadı. Vagon defalarca geldi, içinde hiçbiri yoktu.\nAşağıdaki salonun kapısı kapalı. O kapı vardiya çanlarıyla açılır, zorlamakla açılmaz. Çanların dilinden anlayan ya da öğrenmeye niyeti olan birini arıyorum.\nAdamlarımı çıkarana ücretini kendi elimle öderim. Ocağın girişindeyim, vagonun başında beni sorun.\nKeçinizi getirmeyin. Bir tane var, yetiyor.",
                "Ustabaşı Grum", "Arduvaz Ocakları’nın girişi · ustabaşı Grum’la konuş")
            { Voice = "Hancı kâğıdın ısırılmış köşesini gösterdi. “Ücreti… kaç altın, yazmamış. Keçi kısmı doğruymuş.”" }
        },

        new DialogueStoryEvent("mine-arrival", "Son Vardiya", Film("entrance"),
            ["Vagon raylarda çığlık atarak durdu. İçinden bir keçi çıktı. Ustabaşı Grum gözlerini kıstı. “Üç madenci bekliyordum. Bu dördüncü kez geliyor.”"],
            [new("help", "Kabul et · üç işi de çöz", "“Runa güney vincinde, keçi kuzeydeki ray makasında. Hangisinden başlarsan başla. İkisi de bekletilmez.”",
                [new QuestConsequence(Shift, QuestChange.CompleteObjective, "arrive"), Start(Lift), Start(Goat)])])
        {
            Trigger = StoryTrigger.Arrive(Entrance), CanPostpone = true,
            Details = ["“Üç adamım son vardiyadan çıkmadı. Batıdaki çan salonunun kapısı kapandı, arkasında kaldılar. Ama önce yukarısı düzelecek. Çırağım Runa güney vincinde asılı, kafesin halatı kopmak üzere. Şu keçi de cevher vagonunun fren kayışını yemiş, vagon yokuşta durmuyor.”",
                "“İkisini hallet, sonra sarnıçtaki kâtibim Brynna’ya git. Suyun altından bir ses duyuyormuş. Çan salonuna inen yolu da o açar.”",
                "“Hepsini çözüp adamlarımı çıkarırsan sana elli altın veririm. İş bitince yanıma gel, ne yaptığını anlat, paranı benden al.”"]
        },

        new SkillCheckStoryEvent("mine-winch", "Askıda Bir Usta", StoryScene.Image($"{Folder}/winch.png"),
            ["Çırak Runa, halatı kopmak üzere olan kafesin içinden bağırdı. “Kırmızı kolu çek! Hayır, kırmızı dediğim paslı olan. İkisi de mi paslı?”"],
            [
                new StoryChoice("catch", "Halatı yakala", "Runa sağ salim indi. Sana çanların sırasını gösteren bir kol manivelası bağladı.", [new FlagConsequence("mine:guide")])
                { SuccessImage = $"{Folder}/winch-catch.png", FailureImage = $"{Folder}/winch-shoulder.png", Check = new(BackgroundStat.Strength, 11, BackgroundStat.Dexterity), FailureText = "Kafesi omzunla tuttun. Runa indi, manivelayı onardı.", Failure = [new CostConsequence(health:-2), new FlagConsequence("mine:guide")] },
                new("slow", "Dişliyi sök · +3 hasar", "Runa indi. Dişliyle Dipdiş'in zırhındaki çatlakları işaretledi. Vuruşların +3 hasar verir.", [new FlagConsequence("mine:teeth")]) { SuccessImage = $"{Folder}/winch-gear.png" }
            ])
        { Requirement = s => s.Story.IsActive(Lift), Trigger = StoryTrigger.Arrive(Cage), CanPostpone = true, Always = [End(Lift, "Runa’yı kafesten sağ salim indirdin."), new Unlock()] },

        new DialogueStoryEvent("mine-switch", "Freni Kim Yedi?", StoryScene.Image($"{Folder}/goat.png"),
            ["Kömür fren kayışını çiğniyor. Boşalan cevher vagonu hızlanıyor. Makası çevirirsen ya keçinin samanlığına ya da veznenin duvarına girecek."],
            [
                new("hay", "Samanlığa sür", "Saman yağdı. Kömür sana takıldı.", [new FlagConsequence("mine:goat")]) { SuccessImage = $"{Folder}/goat-hay.png" },
                new("wall", "Vezneye yönlendir", "Veznedarın aylardır açamadığı kasa da kırıldı. Veznedar duvardaki deliğe uzun uzun baktı.", [new FlagConsequence("mine:wall")]) { SuccessImage = $"{Folder}/goat-wall.png" }
            ])
        { Requirement = s => s.Story.IsActive(Goat), Trigger = StoryTrigger.Arrive(Rails), CanPostpone = true, Always = [End(Goat, "Kaçan vagonu durdurdun. Fren kayışını keçinin ağzından kurtaramadın."), new Unlock()] },

        new DialogueStoryEvent("mine-song", "Duvarın Öte Yanı", StoryScene.Image($"{Folder}/song.png"),
            ["Brynna suya bir taş attı. Yankı, son sesi önce geri verdi. “Burası bir maden değil. Koca bir şehir. Ustalar çekiçlerini nereye saklamış, biliyor musun?”"],
            [
                new("listen", "Yankıyı takip et", "Yankı seni bir duvar kabartmasına götürdü. Üç çan ve bir çekiç oyulmuş. Altında yazı yok.", []),
                new("dive", "Suyun dibine dal", "Islak bir çizim ve ustaların bıraktığı keseyi buldun. Çizimde üç çan ve bir çekiç var.", [new CostConsequence(health:-2, gold:8)])
            ])
        { Requirement = s => s.Story.IsActive(Echo) && Done(s, Lift) && Done(s, Goat), Trigger = StoryTrigger.Arrive(Cistern), CanPostpone = true, Always = [End(Echo, "Sesin, madenin altındaki eski şehirden yankılandığını öğrendin. Brynna çan salonuna inen yolu açtı."), new Unlock()] },
        new DialogueStoryEvent("mine-song-wait", "Sarnıç", StoryScene.Image($"{Folder}/song.png"),
            ["Brynna başını sudan kaldırmadı. “Önce Runa’yı indir, vagonu da durdur. Yukarıda gürültü varken aşağıdaki sesi duyamıyorum.”"])
        { Requirement = s => Working(s) && !Done(s, Echo) && !(Done(s, Lift) && Done(s, Goat)), Trigger = StoryTrigger.Arrive(Cistern), CanPostpone = true, OneShot = false },
        new DialogueStoryEvent("mine-hall-shut", "Çan salonu", StoryScene.Image($"{Folder}/bells.png"),
            ["Çan salonuna inen yol kapalı. Grum, bu yolu sarnıçtaki Brynna’nın açacağını söylemişti."])
        { Requirement = s => Working(s) && !HallOpen(s) && !s.Story.HasFlag("mine:ring") && !s.Story.HasFlag("mine:fight"), Trigger = StoryTrigger.Arrive(Hall), CanPostpone = true, OneShot = false },

        new DialogueStoryEvent("mine-hall", "Dipdiş", Film("leviathan"),
            ["Çan salonunun köprüsü titredi. Suda yatan dev yılan Dipdiş, çanlardan gelen dört sese kulak kabarttı. Kapalı kapının ardından kazma sesleri geliyor. Madenciler hayatta."],
            [new StoryChoice("ring", "Çanları çal", "", [new FlagConsequence("mine:ring")])
                { Requirement = s => !s.Story.HasFlag("mine:silent"), RequirementText = "Çanlar sustu. Dipdiş bir daha dinlemez." },
             new("fight", "Dipdiş ile savaş", "Yılan köprünün üstüne kıvrıldı.", [new FlagConsequence("mine:fight"), new FlagConsequence("mine:silent")])])
        {
            Trigger = StoryTrigger.Arrive(Hall), CanPostpone = true, OneShot = false,
            Requirement = s => Working(s) && HallOpen(s) && !s.Story.HasFlag("mine:fight") && !s.Story.HasFlag("mine:ring"),
            Next = ["mine-fight", "mine-bells"]
        },
        new MineBells(),
        new CombatStoryEvent("mine-fight", "Dipdiş",
            s => new MiniBossNpc("Dipdiş", "boss.underground.deepstone-leviathan", 16 + 2*s.Player.Level, 12, new FighterClass(), 20, "Kristal Diş")
                { Weapon = new Weapon("fang", "Kristal Diş", 0, 0, 6), Traits = EnemyTraits.Armored | EnemyTraits.Large },
            Boss+"idle-v1.png", Boss+"attack-v1.png",
            [new FlagConsequence("mine:open"), new FlagConsequence("mine:slain")])
        {
            FleeAllowed = true, FleeClearsFlag = "mine:fight", ResumeAt = Hall,
            Requirement = s => s.Story.HasFlag("mine:fight") && !IsClear(s),
            PlayerDamageBonus = s => s.Story.HasFlag("mine:teeth") ? 3 : 0, Next = ["mine-rescue"]
        },
        new DialogueStoryEvent("mine-cache", "Tersine Ninni", StoryScene.Image($"{Folder}/hammer.png"),
            ["Duvar dönüyor. Taş ustasının çekici yüzlerce yıldır ilk kez bir ele değdi. Sapında bir çocuğun boy ölçüleri kazılı."],
            [new("keep", "Çekici al", "Çekici kuşanmak için envanterini aç.",
                [new ItemConsequence(() => new Weapon("warhammer", "Yankıçekici", 48, 5, 12, rarity:ItemRarity.Epic, enhancementBonus:3)), End(Vault, "Ezgiyi tersten çalıp duvardaki bölmeyi açtın. Taş ustasının çekici artık sende.")])])
        { Requirement = s => s.Story.HasFlag("mine:cache") && !Done(s, Vault), ResumeAt = Hall, Next = ["mine-rescue"] },
        new DialogueStoryEvent("mine-rescue", "Gün Işığı", Film("rescue"),
            ["Bronz kapı yükseldi. İlk madenci fenerini kaldırdı. “Bizi nasıl buldun? Vagona pusula koymuştum.” Arkasındaki işçi iç çekti. “Keçi onu da yedi.”"],
            [new("back", "Grum’a dön", "Üç madenci önden yürüdü. Grum ocağın girişinde bekliyor.",
                [new Unlock(), new QuestConsequence(Shift, QuestChange.CompleteObjective, "door"), new TownTrust(2)])])
        {
            Details = ["Üçü de elini sıktı. “Sağ ol. Aşağıda adını soran olursa biz anlatırız. Grum yukarıda bekliyor, hadi gidelim.”"],
            Requirement = s => IsClear(s) && s.Story.IsActive(Shift), ResumeAt = Hall
        },
        Report("mine-report", 50, "“Demek keçi yedi, sen de vagonu samanlığa soktun. Samanın hesabı olmaz. Söz verdiğim gibi, elli altın.”"),
        Report("mine-report-cut", 45, "“Keçi yedi, sen de vagonu veznenin duvarına soktun. O duvarı ben ördüreceğim. Beş altın keserim, kırk beş kaldı.”"),
        new DialogueStoryEvent("mine-camp", "Gece Vardiyası", StoryScene.Image($"{Folder}/camp.png"),
            ["Grum ateşi harladı. “Kömür'ü dışarı bağladık. Bu gece botların güvende.”"],
            [new("sleep", "Dinlen", "Vardiya düdüğüyle uyandın.", [CostConsequence.FullHeal()])])
        { Trigger = StoryTrigger.Search(Entrance), Requirement = s => s.Story.HasFlag("mine:bed"), OneShot = false, CanPostpone = true }
    ];

    // Ücret yalnız burada ödenir. Vagon vezneye girdiyse Grum duvarın parasını keser.
    private static StoryEvent Report(string id, int pay, string verdict) =>
        new DialogueStoryEvent(id, "Grum’a rapor", StoryScene.Image($"{Folder}/grum-report.png"),
            ["“Üçü de sağ. Gözümle gördüm, yine de saydım. Şimdi baştan anlat. Runa’yı nasıl indirdin, şu freni kim yedi?”"],
            [
                new("pay", $"Ücretini al · {pay} altın", "Grum üç ismin üstünü çizip keseyi sana bıraktı.",
                    [new CostConsequence(gold:pay), End(Shift, $"Üç madenciyi kapının ardından çıkardın, hepsi evine döndü. Grum {pay} altın ödedi.")]),
                new("share", "Ücretini ailelere bırak", "Madenciler senin için vinç başına bir yatak kurdu. Ocak girişinde ücretsiz dinlenebilirsin.",
                    [new FlagConsequence("mine:bed"), End(Shift, "Üç madenciyi çıkardın, ücretini ailelerine bıraktın. Ocak girişinde ÇEVREYİ ARA ile ücretsiz dinlenebilirsin.")])
            ])
        {
            Details = [verdict], Trigger = StoryTrigger.Arrive(Entrance), CanPostpone = true,
            Requirement = s => s.Story.IsActive(Shift) && s.Story.HasCompleted("mine-rescue") && s.Story.HasFlag("mine:wall") == (pay == 45)
        };

    // Eski kayıtta yanlış çalınmış ezgi artık doğrudan savaşa çıkar, önceden bitmiş işler sayılır.
    internal static void Restore(GameSession s)
    {
        if (s.Story.Flags.Remove("mine:angry")) { s.Story.SetFlag("mine:fight"); s.Story.SetFlag("mine:silent"); }
        if (s.Story.IsActive(Shift) && s.Story.HasCompleted("mine-arrival")) new Unlock().Apply(s);
    }

    // Vinç ve vagon bitince sarnıcı, üçü bitince çan salonunu açar.
    private sealed class Unlock : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (Done(s, Lift) && Done(s, Goat)) s.Story.Quest(Echo).Start();
            if (s.Story.IsActive(Shift) && (HallOpen(s) || IsClear(s))) s.Story.Quest(Shift).CompleteObjective("jobs");
        }
    }

    private sealed class TownTrust(int amount) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Living.ChangeReputation("slate", amount);
        public override string Summary => $"Arduvaz güveni +{amount}";
    }
}
