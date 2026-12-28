using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class LampQuest(string id, string name, string description, string goal)
    : SideQuest(id,name,description,new QuestObjective("mine","Fenerli Maden",goal,LanternSpur.Gate))
{
    public override string KindName => Id == LanternSpur.Main ? "BÖLGE" : Id == LanternSpur.Secret ? "GİZLİ" : "YAN GÖREV";
}

// Kapağın kenarından sızan ışık üç yeri sırayla aydınlatır, sonra kapak açılır.
// Üç öğle içinde bitmezse yuva yanar ve maden bir daha güneş görmez.
public static class LanternSpur
{
    public const string Main="lamp-main", Square="lamp-square", Office="lamp-office", Nest="lamp-nest", Secret="lamp-secret";
    public const string Folder="assets/final-production-v6/story/cinematics/lantern-spur";
    public const int Reward=35, Hush=18, Fine=20, Hours=72;
    private const string Spider="characters/boss-sprites-v2/underground-crystal-broodmother-";
    public static readonly HexCoordinate Gate = FrontierRegion.All.Single(x=>x.Id=="lantern-spur").Center;
    private static bool Has(GameSession s,string flag) => s.Story.HasFlag(flag);
    private static string End(GameSession s) => s.Story.Flags.GetValueOrDefault("lamp:end","");
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Main).Status==QuestStatus.NotStarted;
    public static bool Together(GameSession s) => Has(s,"lamp:frame") && Has(s,"lamp:proof") && Has(s,"lamp:eggs");
    private static bool AtHub(GameSession s) => s.Story.IsActive(Main) && MirrorBoard.Targets.All(id=>s.Story.Quest(id).Status==QuestStatus.Completed)
        && !Has(s,"lamp:fight") && !Has(s,"lamp:end");
    private static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet=true };
    private static StoryScene Still(string name,int frame) => StoryScene.Image($"{Folder}/{name}.png") with { Still=frame };
    private static QuestConsequence Start(string id) => new(id,QuestChange.Start);
    private static QuestConsequence Done(string id,string note) => new(id,QuestChange.Complete,note:note);
    private static FlagConsequence Mark(string key,string value="1") => new(key,value);
    private static Armor DawnLamp() => new("Şafak Feneri",44,.4,2,EquipmentSlot.Accessory,ItemRarity.Epic);

    public static Quest[] Quests() =>
    [
        new LampQuest(Main,"Güneşi Kiraya Veren Adam","Fenerli Maden’e on bir gündür gün ışığı inmiyor, fenerci Fennik feneri saatle kiralıyor. Saatçi Nixie ışığı kimin kestiğini bulmak istiyor.","Fenerli Maden’e git ve saatçi Nixie’yle konuş."),
        new LampQuest(Square,"Öğle Paydosu","Meydandaki gölge saati ışık kesilince durdu. Nixie, saatin aynasında bir iz arıyor.","Ayna düzeneğinde ışığı üstteki meydana ulaştır."),
        new LampQuest(Office,"Üç Kuruşluk Gece","Aynayı testereyle kesmişler. Nixie, Fennik’in hesap defterine gün ışığında bakmak istiyor.","Ayna düzeneğinde ışığı sağdaki saymanlığa ulaştır."),
        new LampQuest(Nest,"İnce İş","Fennik’e göre güneşi örümcekler kesti. Yuvada ne ördüklerini görmek için ışık gerek.","Ayna düzeneğinde ışığı alttaki örümcek yuvasına ulaştır."),
        new LampQuest(Secret,"Sekiz Kollu Usta","Nixie, kendisine bu işi öğreten ustayı hiç görmemişti. Defterindeki sekiz nokta bir ayak iziymiş.","Defteri sahibine göster.")
    ];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("lamp-notice","Fenerli Maden’de gün ışığı kesildi",Film("rent"),
            ["Fenerli Maden’e on bir gündür gün ışığı inmiyor. Saatçi Nixie ışığı kimin kestiğini bulmak için yardım arıyor. Ücret otuz beş altın."],
            [new("take","İşi üstlen · Nixie’ye yardım et","Kâğıdı katlayıp aldın. Nixie, adının yanına küçük bir güneş çizmiş. Günlükteki ROTAYI GÖSTER madenin yolunu açar.",[Start(Main)])])
        {
            Requirement=CanRead, CanPostpone=true,
            Notice=new("Fenerli Maden yerin altındadır ama karanlık değildi. Kuyudan giren güneşi altı ayna sırayla taşır, evlerimizin önüne kadar indirirdi. On bir gündür ışık gelmiyor.\nFenerci Fennik, aynaları örümceklerin bozduğunu söylüyor. Bu arada feneri saatle kiralıyor. Çocuğuna gece masal okumak isteyen, önce ışığın parasını veriyor.\nBen saatçiyim. Işığı kimin kestiğini bulmak istiyorum ama kuyudaki iş iki kişilik. Otuz beş altın veririm. Fennik’e kaptırmamak için sakladığım paradır.\nGelen, madenin kapısında beni sorsun.",
                "Saatçi Nixie", "Fenerli Maden · saatçi Nixie’yle konuş")
            { Voice="Hancı kâğıdı ters çevirdi. “Arkasına Fennik’in tarifesini basmışlar. Bir saat ışık, iki bakır. Biri altına ‘Gözümü kapatsam kaça olur?’ yazmış.”" }
        },
        new DialogueStoryEvent("lamp-arrival","Güneşi Kiraya Veren Adam",Film("rent"),
            ["Maden on bir gündür karanlık. Nixie son bakırını fenerci Fennik’in tezgâhına koydu. Fennik feneri yine de söndürdü. “O dünkü ışığın parasıydı.”"],
            [new("help","Kabul et · kuyuya inelim","Öğleyi beklediniz. Işık kapağın kenarından ince bir iplik gibi aşağı indi.",[])])
        {
            Trigger=StoryTrigger.Arrive(Gate), CanPostpone=true, OneShot=false, Next=["lamp-board"],
            Requirement=s=>!Has(s,"lamp:met") && !Has(s,"lamp:end") && s.Story.Quest(Main).Status is (QuestStatus.NotStarted or QuestStatus.Active),
            Always=[Start(Main),Start(Square),Mark("lamp:met"),new FirstNoon()],
            Details=["Nixie sana döndü. “Bu adamı az önce aklımdan iki kere öldürdüm. Gel, yukarı bak.” Kuyunun ağzındaki demir kapak kapalı. Kenarından parmak kalınlığında bir ışık sızıyor.",
                "“Güneş o kapaktan girerdi, altı ayna da onu aşağı taşırdı. Kapak on bir gün önce kapandı. Fennik örümcekleri suçluyor. Üç gün sonra adam toplayıp yuvalarını yakacak.”",
                "“Yakmadan önce bakalım istiyorum. Sızan o ışık bize fener olur. Aynaları çevirip üç yeri sırayla aydınlatacağız. Önce meydandaki saat, sonra Fennik’in saymanlığı, en son yuva. Suçunu kimse karanlıkta göstermez.”",
                "“Güneş kuyuya yalnız öğleyin vuruyor. O arada aynaları altı kere çevirmeye vaktimiz olur, gerisi yarına kalır. Üç öğlemiz var. Yetişirsek kapağı açarız, otuz beş altının da hazır.”",
                "Cebinden eski bir defter çıkardı. “Aynaları bana öğreten ustamı hiç görmedim. Defteri akşam sepetle kuyuya sarkıtırdım, sabah yanlışlarım düzeltilmiş olurdu. İmza yerine de sekiz nokta. Yazı yazmayı sevmezdi herhalde.”"]
        },
        new MirrorBoard(),
        Destination(Square,"Öğle Paydosu","beam",
            "Işık meydandaki aynaya vurdu. Paydos düdüğü on bir gün gecikmeyle öttü. Nixie aynanın kolunu yokladı, demiri yarısına kadar kesilmişti. “Testere izi. Testere kullanan örümcek gördün mü hiç?”",
            ["“Kolu onarırsak ayna yerinde kalır, kapak açılınca çok işimize yarar. Bir de şu var.” Aynanın köşesinden kırılmış kristali gösterdi. “Canavar kabuğunu deler. Ama o parça aynanın ağırlığı. Onu alırsan ayna yarım çalışır.”"],
            "Meydandaki saat yeniden çalıştı. Aynanın kolunda testere izi bulundu.",Office,
            new("fix","Aynanın kolunu onar","Nixie kasnağı tuttu, sen pimi çaktın. Ayna artık tek parmakla dönüyor.",[Mark("lamp:frame")]),
            new("shard","Kristali söküp silahına tak","Kristal silahının ucuna oturdu. Örümceğe karşı +3 hasar. Nixie yamuk duran aynaya baktı. “Bunu her sabah elle çevireceğiz artık.”",[Mark("lamp:shard")])),
        Destination(Office,"Üç Kuruşluk Gece","book",
            "Işık içeri girince Fennik defterin üstüne oturdu. Altından bir makbuz sarkıyordu. “Işık kuyusunun kapatılması. İki işçi, bir testere.” Nixie bir daha okudu. “Bunu da kiramıza eklemişsin.”",
            ["Fennik kesesini çözdü. “Karanlık bedava mı sanıyorsunuz? Yağı var, fitili var. Bak yolcu, on sekiz altın. Makbuz bende kalsın, suçlu da örümcek olsun. İtiraz edecek hâli yok zaten.”"],
            "Saymanlık aydınlandı. Kapağı Fennik’in kapattırdığı ortaya çıktı.",Nest,
            new("proof","Makbuzu alıp işçilere göster","Testereyi tutan iki işçi imzasını tanıdı. Orin’in eli titredi. “Bize kışlık kepenk demişti. Benim kızım karanlıktan korkuyor. Feneri ondan ben de kiraladım.”",[Mark("lamp:proof")]),
            new("deal","On sekiz altını al, makbuzu bırak","Fennik makbuzu lambaya tutup külünü silkeledi. Nixie bir şey demedi. Defterini cebine koydu ve bir daha çıkarmadı.",[new CostConsequence(gold:Hush)])),
        Destination(Nest,"İnce İş","web",
            "Işık yuvaya girdi. Dev bir örümcek önüne geçti ama saldırmadı, gövdesiyle yumurtalarını gölgeledi. Arkasından kalın bir ipek halat yukarı, demir kapağa çıkıyor. Halat gergin.",
            ["Nixie halatı parmağıyla yokladı. “Kapağın zincirini kesmişler ama kapak düşmemiş. Onu bu halat tutuyor.” Biraz sustu. “On bir gündür tutuyor.”"],
            "Yuva aydınlandı. Zinciri kesilen kapağı örümceğin halatı tutuyor.",null,
            new("shade","Ceketini ışığın önüne ger","Yuva gölgede kaldı. Örümcek ağır ağır geri çekildi. Bastığı yerde, tozun içinde sekiz küçük nokta duruyordu.",[Mark("lamp:eggs")]),
            new("cut","İpekten kesip yaralarını sar","İpek kanı hemen durdurdu. Yukarıda kapak bir karış kaydı, bütün aynalar titredi. Örümcek ilk kez dişlerini gösterdi.",[CostConsequence.FullHeal(),Mark("lamp:cut")])),
        new SkillCheckStoryEvent("lamp-guard","Kristal Ana",Still("web",3),
            ["Geriye kapak kaldı. Örümcek halatın dibinde, yumurtalarının önünde bekliyor. Nixie fısıldadı. “Zincir yok. Kapağı ya elle açarız ya da…” Gerisini getirmedi."],
            [
                new StoryChoice("silk","Nixie’nin defterini örümceğe aç","Örümcek sayfaya uzun uzun baktı. Bir ayağını mürekkebe batırıp son çizimdeki yanlışı düzeltti, altına da sekiz nokta bastı. Nixie’nin sesi zor çıktı. “Usta?”",[Mark("lamp:end","silk"),Done(Secret,"Nixie’nin ustası Kristal Ana’ymış. Aynaları yeniden onun ipeği döndürüyor.")])
                    { SuccessImage = $"{Folder}/notebook.png", Requirement=Together, Hidden=true },
                new StoryChoice("lift","Sürgüyü sessizce çek","Sürgü ses çıkarmadı. Kapak açıldı, güneş kuyudan aşağı döküldü. Örümcek halatını topladı ve gölgede kalan tünele çekildi.",[Mark("lamp:end","lift")])
                    { Check=new StoryCheck(BackgroundStat.Dexterity,13,BackgroundStat.Strength,s=>(Has(s,"lamp:frame") ? 2 : 0)-(Has(s,"lamp:cut") ? 3 : 0)),
                      FailureText="Sürgü elinden kaydı, sesi bütün kuyuda çınladı. Örümcek yumurtalarının önünde dikildi.", Failure=[Mark("lamp:fight")] },
                new("fight","Örümceği öldür, yolu aç","Örümcek kaçmadı. Kaçsa yumurtaları açıkta kalacaktı.",[Mark("lamp:fight")])
            ])
        { Requirement=AtHub, OneShot=false, CanPostpone=true, ResumeAt=Gate, Next=["lamp-battle","lamp-weave","lamp-dawn","lamp-debt"],
          Details=["{lampkapak}"] },
        new CombatStoryEvent("lamp-battle","Kristal Ana",
            s=>new MiniBossNpc("Kristal Ana","boss.underground.crystal-broodmother",22+s.Player.Level*2,13,new FighterClass(),24,"Kristal Isırık")
                { Weapon=new Weapon("fang","Kristal Isırık",0,0,6), Traits=EnemyTraits.Armored | EnemyTraits.Large },
            Spider+"idle-v1.png",Spider+"attack-v1.png",[Mark("lamp:end","battle")])
        {
            Requirement=s=>Has(s,"lamp:fight") && !Has(s,"lamp:end"),
            FleeAllowed=true, FleeClearsFlag="lamp:fight", ResumeAt=Gate, Next=["lamp-fallen"],
            PlayerDamageBonus=s=>Has(s,"lamp:shard") ? 3 : 0
        },
        new DialogueStoryEvent("lamp-fallen","Gevşeyen halat",StoryScene.Image($"{Folder}/hatch-falls.png"),
            ["Örümcek ölünce halat gevşedi. Asılı duran kapak koptu ve kuyunun dibine düştü. Altında işçi Orin vardı. On bir gün önce o kapağın zincirini de o kesmişti."],
            [new("light","Yukarı bak","Güneş girdi. Kapak düşerken iki aynayı kırmıştı, ışık evlerin ancak yarısına yetti.",[])])
        {
            Details=["Karısı o gece Fennik’ten bir fener kiraladı. Cenaze o ışıkta yıkandı.",
                "Nixie yumurtaların önündeki ayak izlerini saydı. Sekiz nokta. Cebindeki defteri çıkardı, son sayfasına baktı ve kapattı."],
            Requirement=s=>End(s)=="battle" && s.Story.IsActive(Main), ResumeAt=Gate, Next=["lamp-debt"]
        },
        new DialogueStoryEvent("lamp-weave","Işığın dokusu",Film("silk"),
            ["Usta halatı kasnağa bağladı, altı ayna birden döndü. Sonra ipin ucuna küçük bir fener astı ve onu sana doğru itti. Yavrular taşa düşen yedi rengin üstünden teker teker geçti."],
            [
                new("wear","Feneri kemerine tak · AC +2","İçinde yağ yok, gündüzden kalan bir ışık var.",[new ItemConsequence(DawnLamp,equip:true)]),
                new("pack","Feneri çantana koy","Nixie güldü. “Ağzını sıkı bağla. Gece ışık sızarsa Fennik kira ister.”",[new ItemConsequence(DawnLamp)])
            ])
        { Requirement=s=>End(s)=="silk" && s.Story.IsActive(Main), ResumeAt=Gate, Next=["lamp-dawn","lamp-debt"] },
        Account("lamp-dawn",Film("sun"),"Güneş yeniden meydana indi. Nixie boş fenerine toprak doldurup içine bir avuç tohum ekti. “Buna başka iş bulmam gerekiyordu.”",s=>Has(s,"lamp:proof") && End(s) is ("silk" or "lift"),
            new("pay","Ücretini al · 35 altın","“Say. Karanlıkta biriktirdim, içinde düğme çıkabilir.” Çıktı da.",[new CostConsequence(gold:Reward),new Settle(true)]),Share),
        Account("lamp-debt",Still("sun",0),"Güneş yeniden meydana indi. Nixie boş fenerine toprak doldurup içine bir avuç tohum ekti. Seni görünce elini durdurdu.",s=>!Has(s,"lamp:proof") || End(s)=="battle",
            new StoryChoice("part","Kalan ücretini al · 15 altın","Nixie otuz beş altını saydı, yirmisini geri çekti. “Bu Orin’in karısına.”",[new CostConsequence(gold:Reward-Fine),new Settle(true)])
                { Requirement=s=>Has(s,"lamp:proof"), Hidden=true },
            Share,
            new StoryChoice("leave","Ücretini sor","“Sana ücretini Fennik ödedi.” Tohumları sulamaya devam etti. Meydandaki hiç kimse başını kaldırmadı.",[new Settle(false)])
                { Requirement=s=>!Has(s,"lamp:proof"), Hidden=true }),
        new DialogueStoryEvent("lamp-burned","Dördüncü öğle",StoryScene.Image($"{Folder}/nest-burned.png"),
            ["{lampyandi}"],
            [new("close","Nixie’nin yanında dur","Meydandaki saati kendi eliyle durdurdu. “Karanlıkta hepsi doğru gösterir zaten.”",[new ShowLoss()])])
        {
            Details=["Nixie küllerin yanında bir ayak izi buldu. Yan yana sekiz nokta. Defterinin son sayfasını açtı, izin yanına koydu. Uzun süre kalkmadı.",
                "Hafta bitmeden on dört aile madenden taşındı. Kalanlara Fennik feneri aylık kiralıyor. Toptan alınca ucuz oluyormuş."],
            Requirement=s=>End(s)=="dark" && Has(s,"lamp:loss")
        },
        new DialogueStoryEvent("lamp-refund","Yeni ayna silicisi",Still("book",3),
            ["İşçiler kiralarını geri aldı. Fennik’e de iş buldular, sabahları aynaları siliyor. Saat başına iki bakır alıyor. “Az,” dedi. İşçilerden biri önüne kendi tarifesini koydu."],
            [new("nod","Kolay gelsin de","Cevap vermedi. Aynayı bir daha sildi.",[new OldRefund()]),
             new StoryChoice("rest","Güneşin altında dinlen","Nixie sana meydanın en aydınlık döşeğini verdi. Öğle paydosuna kadar uyudun.",[CostConsequence.FullHeal()]) { Requirement=s=>Has(s,"lamp:bed"), Hidden=true }])
        { Trigger=StoryTrigger.Search(Gate), CanPostpone=true, OneShot=false, Requirement=s=>Finished(s) && Has(s,"lamp:proof") },
        new DialogueStoryEvent("lamp-rent","Yeni tarife",Still("rent",0),
            ["Fennik dükkânın üstüne bir tente germiş, bu kez gölgeyi saatle kiralıyor. Nixie seni görünce yolun öbür tarafına geçti."])
        { Trigger=StoryTrigger.Search(Gate), CanPostpone=true, OneShot=false, Requirement=s=>Finished(s) && !Has(s,"lamp:proof") },
        new DialogueStoryEvent("lamp-dark","Tek fener",StoryScene.Image($"{Folder}/dark-mine.png"),
            ["Madenin girişinde tek fener yanıyor. Evlerin yarısı boş. Nixie dükkânını kapatmış, kapıya duran bir saat asmış."])
        { Trigger=StoryTrigger.Search(Gate), CanPostpone=true, OneShot=false, Requirement=s=>End(s)=="dark" && !Has(s,"lamp:loss") }
    ];

    private static StoryChoice Share => new("share","Ücretini madene bırak","{lampbagis}",[Mark("lamp:bed"),new Settle(false)]) { Requirement=s=>Has(s,"lamp:proof"), Hidden=true };
    private static StoryEvent Account(string id,StoryScene scene,string text,Func<GameSession,bool> when,params StoryChoice[] choices) =>
        new DialogueStoryEvent(id,"Nixie’yle hesap",scene,[text],choices)
        {
            Details=["{lamphesap}"], ResumeAt=Gate,
            Requirement=s=>s.Story.IsActive(Main) && End(s) is ("silk" or "lift" or "battle") && (End(s)!="silk" || s.Story.HasCompleted("lamp-weave")) && when(s)
        };

    private static bool Finished(GameSession s) => s.Story.Quest(Main).Status==QuestStatus.Completed;
    private static StoryEvent Destination(string id,string title,string sheet,string text,string[] details,string note,string? next,params StoryChoice[] choices) =>
        new DialogueStoryEvent(id,title,Film(sheet),[text],choices)
        {
            Details=details,
            Requirement=s=>s.Story.IsActive(id) && s.Story.Flags.GetValueOrDefault("lamp:target")==id,
            ResumeAt=Gate, Always=[Done(id,note),new ClearFlag("lamp:target"),..(next is null ? Array.Empty<StoryConsequence>() : [Start(next)])],
            Next=["lamp-board","lamp-guard"]
        };

    internal static string Fill(GameSession s,string text) => text
        .Replace("{lampkapak}", Has(s,"lamp:proof") ? "İşçiler kuyunun başında toplanmış, Fennik’i yanlarından ayırmıyorlar. Orin seslendi. “Kapağı biz kestik. Siz açın, biz tutarız.”"
            : "Fennik kuyunun başından bağırdı. “Gördünüz mü? Güneşi o saklıyor! Öldürün, hepimiz kurtulalım!” Arkasındaki işçiler meşalelerini kaldırdı.")
        .Replace("{lamphesap}", End(s) switch
        {
            "silk" => "“Yirmi yıl bana ders verdi, bir kere bile sesini yükseltmedi. Meğer sesi yokmuş.” Yukarıda aynalar kendi kendine döndü. “Yarın yeni bir sayfa bırakacağım.”",
            "battle" => "“Orin’in kızı artık karanlıktan korkmuyor. Işık yarım ama var.” Nixie elindeki defteri fenerin altına, görünmeyecek yere koydu.",
            _ when Has(s,"lamp:proof") => "“Aynaları işçiler sırayla çevirecek. İlk nöbeti Fennik aldı. Aldı derken, verdiler.”",
            _ => "“Aynaları işçiler sırayla çevirecek. Parasını da Fennik topluyor. Kapağı kimin kapattırdığını üç kişi biliyor. Biri para verdi, biri para aldı.” Sana baktı. “Biri de ben.”"
        })
        .Replace("{lampbagis}", End(s)=="battle" ? "“Hepsini Orin’in karısına vereceğim. Senden geldiğini söylemem. Sorarsa söylerim.”"
            : "“Bu parayla meydana döşek alırım. Öğle uykusu on bir gündür birikti.” Birini senin için ayırdı.")
        .Replace("{lampyandi}", Has(s,"lamp:proof") ? "Fennik’i dinleyen kalmamıştı ama halat dördüncü öğleye dayanmadı. Demir kapak kuyunun dibine düştü, altı aynayı da kırdı. Örümcek yumurtalarının üstüne kapanmıştı."
            : "Dördüncü öğle Fennik meşaleleri dağıttı. Yuva bir saat yandı. İpek halat tutuşunca tuttuğu demir kapak da düştü, altı aynanın altısını kırdı.");

    // Üçüncü öğle de geçerse yuva yanar, güneş bir daha inmez.
    internal static void Lose(GameSession s)
    {
        s.Story.SetFlag("lamp:end","dark");
        s.Story.SetFlag("lamp:loss");
        foreach (string flag in new[] {"lamp:target","lamp:fight","lamp:due","lamp:turns"}) s.Story.Flags.Remove(flag);
        foreach (string id in MirrorBoard.Targets.Where(s.Story.IsActive)) s.Story.Quest(id).Fail("Işık buraya vaktinde ulaşmadı.");
        s.Story.Quest(Main).Fail("Üç öğle yetmedi. Aynalar kırıldı, Fenerli Maden’e bir daha güneş inmeyecek.");
        s.Living.ChangeReputation("lantern",-3);
    }

    // Eski sürümde yarım kalan iş Nixie’yle konuşmadan yeniden başlar. Kapağı açmış olan hesabını görür.
    internal static void Restore(GameSession s)
    {
        if (!s.Story.IsActive(Main) || Has(s,"lamp:met") || Has(s,"lamp:end")) return;
        foreach (string flag in new[] {"lamp:target","lamp:fight","lamp:mirrors","lamp:frame","lamp:shard","lamp:proof","lamp:eggs"}) s.Story.Flags.Remove(flag);
        foreach (string id in new[] {Square,Office,Nest,Secret}) s.Story.Quest(id).Restore(QuestStatus.NotStarted,[],null,false);
    }

    // Işık yalnız öğleyin vurur. İlk öğleden sonra üç öğlelik süre işler.
    private sealed class FirstNoon : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.AdvanceHours((MirrorBoard.Noon-s.Hour+24)%24);
            new StartDeadline("lamp:due",Hours).Apply(s);
        }
    }

    private sealed class ShowLoss : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Flags.Remove("lamp:loss");
        public override string Summary => "Başarısız: Güneşi Kiraya Veren Adam · Fenerli Maden güveni −3";
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        private int _trust;
        public override void Apply(GameSession s)
        {
            bool proof=Has(s,"lamp:proof");
            string note=End(s) switch
            {
                "silk"=>"Güneş madene döndü, aynaları Nixie’nin ustası Kristal Ana’nın ipeği çeviriyor.",
                "battle"=>"Örümceği öldürdün. Tuttuğu kapak düştü, işçi Orin öldü. Işık evlerin yarısına ulaşıyor.",
                _=>"Güneş madene döndü. Örümcek tüneline çekildi, aynaları işçiler sırayla çeviriyor."
            };
            if (s.Story.IsActive(Secret)) s.Story.Quest(Secret).Fail("Kapağı başka yoldan açtın.");
            _trust=!proof ? -2 : End(s)=="battle" ? -1 : 2;
            s.Living.ChangeReputation("lantern",_trust);
            s.Story.Flags.Remove("lamp:fight");
            s.Story.Flags.Remove("lamp:due");
            s.Story.Quest(Main).Complete(note+(!proof ? " Fennik’in parasını aldığın için Nixie ücret vermedi." : pay ? $" Nixie {(End(s)=="battle" ? Reward-Fine : Reward)} altın ödedi."
                : " Ücretini madene bıraktın. Madende ÇEVREYİ ARA ile ücretsiz dinlenebilirsin."));
        }
        public override string Summary => $"Fenerli Maden güveni {_trust:+#;−#} · Tamamlandı: Güneşi Kiraya Veren Adam";
    }

    // Eski sürümde ücretin bir kısmı bu ziyarete kalmıştı.
    private sealed class OldRefund : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (!Has(s,"lamp:met") && !s.Story.HasCompleted("lamp-refund")) s.Player.Gold+=12;
        }
    }
}
