using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class PostQuest(string id, string name, string description, string goal)
    : SideQuest(id, name, description, new QuestObjective("post", "Buzul Manastırı", goal, GlacierMonastery.Gate))
{
    public override string KindName => Id == GlacierMonastery.Main ? "BÖLGE" : Id == GlacierMonastery.Secret ? "GİZLİ" : "YAN GÖREV";
}

// Üç mektup bir gecede dağıtılır. Kırmızı mumlu olan şafaktan önce çancıya ulaşmazsa çan çalar ve çığ iner.
public static class GlacierMonastery
{
    public const string Main = "post-main", Secret = "post-secret";
    public const string Baker = "post-oven", Sexton = "post-grave", Ringer = "post-bell";
    public const string Folder = "assets/final-production-v6/story/cinematics/glacier-monastery";
    public const int NightHours = 7, Reward = 40;
    public static readonly HexCoordinate Gate = FrontierRegion.All.Single(x => x.Id == "glacier-monastery").Center;
    private const string Giant = "characters/boss-sprites-v2/snow-white-maw-titan-";
    private static bool Has(GameSession s, string flag) => s.Story.HasFlag(flag);
    private static string Ending(GameSession s) => s.Story.Flags.GetValueOrDefault("post:ending", "");
    public static bool Ended(GameSession s) => Has(s, "post:ending");
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Main).Status == QuestStatus.NotStarted;
    public static bool Delivered(GameSession s, string id) => s.Story.Quest(id).Status == QuestStatus.Completed;
    public static bool AtDesk(GameSession s) => s.Story.IsActive(Main) && Has(s, "post:dawn") && !Has(s, "post:target") && !Ended(s);
    public static bool AllDelivered(GameSession s) => Delivered(s,Baker) && Delivered(s,Sexton) && Delivered(s,Ringer);
    public static int Misses(GameSession s) => int.TryParse(s.Story.Flags.GetValueOrDefault("post:miss"), out int n) ? n : 0;
    public static bool KnowsName(GameSession s) => Has(s, "post:book") && Has(s, "post:stone") && Has(s, "post:quiet");
    // Kim olduğunu bile bile öldürdüyse ücret yoktur.
    public static int Pay(GameSession s) => Ending(s) == "battle" && KnowsName(s) ? 0 : Math.Max(10, Reward - 5 * Misses(s));

    // Çan yalnız kırmızı mumlu mektup yerine ulaşmadıysa çalar.
    public static bool Ticking(GameSession s) => s.Story.IsActive(Main) && Has(s, "post:dawn") && !Ended(s) && !Delivered(s, Ringer);
    public static int HoursLeft(GameSession s) => int.TryParse(s.Story.Flags.GetValueOrDefault("post:dawn"), out int dawn) ? Math.Max(0, dawn - s.TotalHours) : NightHours;

    public static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet = true };
    private static QuestConsequence Start(string id) => new(id, QuestChange.Start);
    private static QuestConsequence End(string id, string note) => new(id, QuestChange.Complete, note: note);
    private static FlagConsequence Mark(string key, string value = "1") => new(key, value);

    public static Quest[] Quests() =>
    [
        new PostQuest(Main, "İade Adresi", "Yirmi yıl önce çığ altında kalan posta çantası Buzul Manastırı’nın kapısına bırakıldı. Postacı Yrsa, içindeki üç mektubu dağıtacak birini arıyor. Çantayı taşıyan kurye ağabeyiydi.", "Buzul Manastırı’na git ve posta masasında Yrsa’yla görüş."),
        new PostQuest(Baker, "Sert Kabuk", "Üç mektuptan biri fırıncı Bram’a yazılmış. Bram annesinden kalan kilitli sandığı yirmi yıldır tabure olarak kullanıyor.", "Zarfların üstündeki satırları oku. Bram’a ait olanı fırına götür."),
        new PostQuest(Sexton, "Sarı Atkı", "Üç mektuptan biri mezarcı Ylva’ya yazılmış. Ylva her kış huşun altındaki taşları kardan temizliyor.", "Zarfların üstündeki satırları oku. Ylva’ya ait olanı mezarlığa götür."),
        new PostQuest(Ringer, "Bir Dakika Sessizlik", "Üç mektuptan biri çancı Edrik’e yazılmış. Edrik her sabah altıda büyük çanı çalar, köy onunla kalkar.", "Zarfların üstündeki satırları oku. Edrik’e ait olanı çan kulesine götür."),
        new PostQuest(Secret, "Dördüncü Zarf", "Köprüdeki dev, yirmi yıl önce çığda kaybolan kurye Kael’di. Elindeki son mektubu teslim etmeden nöbetini bırakamıyordu.", "Köprüdeki deve adıyla seslen.")
    ];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("post-notice","Buzul Manastırı postacı arıyor", Film("post"),
            ["Buzul Manastırı’nın postanesi, yirmi yıl gecikmiş üç mektubu sahiplerine götürecek birini arıyor. Ücret kırk altın, iş bitince elden."],
            [new("take","İşi üstlen · mektupları dağıt","Kâğıdı kuzgun izinden katladın. Günlükteki ROTAYI GÖSTER manastırın yolunu açar.",[Start(Main)])])
        {
            Requirement = CanRead, CanPostpone = true,
            Notice = new("Yirmi yıl önce çığ altında kalan posta çantamızı geçen hafta biri gece vakti kapımıza bırakmış. İçinden üç mektup çıktı. Su adları silmiş, zarfların üstünde yalnız birer satır okunuyor.\nKendim dağıtırdım. Ama o çantayı taşıyan kurye ağabeyimdi ve çantayla birlikte o dönmedi. Zarflara baktıkça elim titriyor. Bana dışarıdan, sağlam bir çift el lazım.\nÜcret kırk altın, iş bitince elden. Gece vakti çalınan her yanlış kapı için beş altın keserim. Kuzgunumuzla tartışmayın.",
                "Postacı Yrsa ve bir pençe izi", "Buzul Manastırı · posta masasında Yrsa’yla görüş")
            { Voice = "Hancı: “Senden önce biri gitti, iki günde döndü. ‘Köprüde bir şey duruyor’ dedi. Bir daha da o lafı açmadı.”" }
        },
        new DialogueStoryEvent("post-arrival","İade Adresi",Film("post"),
            ["Yrsa masaya buz tutmuş bir çanta koydu. “Kimin bıraktığını görmedim. Yalnız karda ayak izi vardı. İçine ben sığardım.”"],
            [new("start","Çantayı al · gece 23.00’te yola çık","Kuzgun omzuna kondu. Yrsa kapıyı arkandan kilitlemedi. “Alışkanlık,” dedi. “Yirmi yıldır kilitlemem.”",[])])
        {
            Trigger = StoryTrigger.Arrive(Gate), CanPostpone = true, OneShot = false, Next = ["post-desk", "post-guard"],
            Requirement = s => !Has(s, "post:dawn") && !Ended(s) && s.Story.Quest(Main).Status is (QuestStatus.NotStarted or QuestStatus.Active),
            Always = [Start(Main),Start(Baker),Start(Sexton),Start(Ringer),new Nightfall()],
            Details = ["“Gönderi fişi duruyor. Biri fırıncı Bram’ın, biri mezarcı Ylva’nın, biri çancı Edrik’in. Hangisi hangisinin, üstlerindeki satırdan çıkaracaksın.”",
                "“Postanın tek kuralı var. Mumu kırmızıysa aceledir, önce o gider. Yirmi yıl olmuş, acelesi kaldı mı bilmem. Kural yine kural.”",
                "“Üçünü de ancak gece bulursun. Bram hamuru gece yoğurur, Ylva ateşinin başında bekler, Edrik kulede yatar. Altıda büyük çanı çalar, köy onunla kalkar. Dünden beri kar yağıyor, omuz boyunu buldu. Yolun ortasından yürü.”",
                "“Bir de köprü var, unumuz o yoldan gelir. Çanta bırakıldığından beri üstünde bir dev duruyor, araba geçemiyor. Boynunda ağabeyimin çantasının kayışı asılı. Ona ne yaptığını sormama gerek yok. Mektuplar bitsin, sabah onunla da görüşürüz.”"]
        },
        new PostDesk(),
        Letter(Baker,"Sert Kabuk","oven","Bram mektubunu aldı. Annesinin sandığını yirmi yıl sonra açtı.",
            "Bram zarfı okudu, sonra duvarda süs diye asılı duran taş gibi somuna baktı. “Annem vadiden yazmış. Sandığın anahtarını ilk somunumun içine saklamış.” Oturduğu tabureden kalktı. Tabure değilmiş, sandıkmış.", [],
            new("book","Sandıktaki defteri kurut · 2 saat","Annesi postanenin defterini tutarmış. Son sayfa çığ gününündü. “Üç mektup. Kurye Kael. Yemini: Teslim etmeden dönmem.” Bram omuz silkti. “Her kurye o yemini eder. Tutanını görmedim.”",[Mark("post:book"),new Wait(2)]) { SuccessImage = $"{Folder}/oven-ledger.png" },
            new("bread","Yolluk iste","Bram iki somun sardı. “Isırmadan önce yokla. Ailede huymuş.”",[new ItemConsequence(Ration),new ItemConsequence(Ration)])),
        Letter(Sexton,"Sarı Atkı","grave","Ylva mektubunu aldı. Sarı atkıyı babasının taşına doladı.",
            "Zarftan sarı bir atkı çıktı. Ylva onu huşun altındaki taşın boynuna doladı. “Babam. Annem vadideyken üşümesin diye örmüş.” Hemen yanında üstü yazısız bir taş daha duruyordu.", [],
            new("stone","Adsız taşı sor, karını temizle · 2 saat","“Altı boş. Annem çığdan sonra karda bir posta ceketi bulmuş. Düğmeleri ilikliymiş, içinde kimse yokmuş.” Küreğine dayandı. “Yrsa’ya söyleyemedik, umudu kalsın dedik. Yirmi yıl oldu, hâlâ söyleyemiyorum.”",[Mark("post:stone"),new Wait(2)]) { SuccessImage = $"{Folder}/grave-empty.png" },
            new("stay","Ateşinde ısın","Ylva omuzlarına bir battaniye örttü. “Burada herkes susar. Rahatına bak.”",[CostConsequence.FullHeal()])),
        Letter(Ringer,"Bir Dakika Sessizlik","bell","Edrik mektubunu aldı. Büyük çan o sabah çalmadı.",
            "Edrik mektubu iki kez okudu. “Babam yazmış. ‘Kar omuz boyunu geçti. Büyük çanı çalma, sesi yamacı indirir. Köy bir sabah geç uyansın, yeter ki uyansın.’”",
            ["İp elinden düştü. “On yaşındaydım. O vadide kar ölçüyordu, çanı bana bırakmıştı. O sabah çaldım.” Pencereden dışarı baktı. Kar yine omuz boyuydu."],
            new("quiet","Sessizliği birlikte dinleyin · 2 saat","Edrik çanın dilini bezle sardı. Kule yıllar sonra ilk kez sustu. Köprüden kalın bir ses geldi. “Bir mektup kaldı. Adımı bilen var mı?” Edrik yutkundu. “Yirmi yıldır rüzgâr sanıyordum.”",[Mark("post:quiet"),new Wait(2)]) { SuccessImage = $"{Folder}/bell-silent.png" },
            new("brass","Çanın tokmağını al","Edrik pirinç tokmağı söküp sana verdi. “Bende durursa alışkanlıktan asılırım. Buzu da iyi kırar.” Deve vuruşların +3 hasar verir.",[Mark("post:hammer")]) { SuccessImage = $"{Folder}/bell-clapper.png" }),
        Guard(),
        new CombatStoryEvent("post-battle","Ak Ayaz",
            s => new MiniBossNpc("Ak Ayaz","boss.snow.white-maw-titan",20 + s.Player.Level*2,12,new FighterClass(),0,"Kırağı")
                { Weapon = new Weapon("ice","Kırağı",0,0,6), Traits = EnemyTraits.Large },
            Giant+"idle-v1.png",Giant+"attack-v1.png",[Mark("post:ending","battle"),new ClearFlag("post:battle")])
        {
            Requirement = s => Has(s, "post:battle") && !Ended(s),
            FleeAllowed = true, FleeClearsFlag = "post:battle", ResumeAt = Gate,
            OnFlee = s => s.Story.SetFlag("post:ledger-lost"),
            PlayerDamageBonus = s => Has(s, "post:hammer") ? 3 : 0, Next = ["post-found"]
        },
        new DialogueStoryEvent("post-found","Buzun içindeki",StoryScene.Image($"{Folder}/kael-found.png"),
            ["Buz boydan boya çatladı. İçinden genç bir adam çıktı, boynunda kayış asılıydı. Yrsa dizlerinin üstüne çöktü. “Ağabeyim. Ben yirmi yıl yaşlandım, o hiç.” Kael’in avucundaki zarf suya dönmüştü. Üstündeki adını artık sen de okuyamadın."])
        { Requirement = s => Ending(s) == "battle" && s.Story.IsActive(Main), ResumeAt = Gate, Next = ["post-receipt"] },
        new DialogueStoryEvent("post-rest","Nöbet değişimi",Film("thaw"),
            ["Dev imzalı teslim fişini posta kutusuna kendi eliyle attı. Yrsa eldivenini çıkarıp o kocaman avuca elini soktu. “Geç kaldın,” dedi. “Ekmek soğudu.”"])
        {
            Details = ["Dev önce bir dizini, sonra başını kara koydu. “Uyu. Yarın ben dağıtırım.” Güneş vurunca buz çözüldü. Altındaki delikanlı yirmi yıl önceki yaşındaydı ve gülümsüyordu. Akşama Ylva adsız taşa dört harf kazıdı."],
            Requirement = s => Ending(s) == "name" && s.Story.IsActive(Main), ResumeAt = Gate, Next = ["post-receipt"]
        },
        new DialogueStoryEvent("post-receipt","Yrsa’yla hesap",Film("reply"),
            ["{postahesap}"],
            [new("pay","Ücretini al · {postaucret} altın","{postaodeme}",[new Settle(true)]) { Requirement = s => Pay(s) > 0, Hidden = true },
             new("share","Ücretini postaneye bırak","Yrsa parayı yem kutusuna koydu. “Memur beyin maaşı.” Sonra sobanın yanındaki döşeği gösterdi. “Bu da senin.”",[Mark("post:bed"),new Settle(false)]) { Requirement = s => Ending(s) != "battle", Hidden = true },
             new("leave","Postaneden çık","Yrsa kapıyı arkandan kilitledi.",[new Settle(false)]) { Requirement = s => Pay(s) == 0, Hidden = true }])
        { Requirement = s => s.Story.IsActive(Main) && Ended(s) && Ending(s) != "avalanche", ResumeAt = Gate, Next = ["post-letter"] },
        new DialogueStoryEvent("post-letter","Boş zarf",StoryScene.Image($"{Folder}/blank-letter.png"),
            ["“Dönüşte ekmek al. Bir tane yeter.” İmzanın yanında bir un lekesi vardı. {kisi}."],
            [new("keep","Mektubu sakla","Kâğıdı eski kat yerlerinden katlayıp cebine koydun.",[new ItemConsequence(() => new QuestItem("Un Lekeli Mektup","post:letter")),new ClearFlag("post:envelope")]),
             new("send","Cevap yaz","“İki tane aldım. Sende kaç var?” Yrsa boş gördüğü kâğıdı katlayıp kuzguna verdi. “Adresi sen söyle, o bulur.”",[Mark("post:sent"),new SendRaven(),new ClearFlag("post:envelope")])])
        {
            Details = ["Yrsa omzunun üstünden baktı. “Kâğıt boş.” Değildi. Dünya {kisi} adını unutunca mektuptaki mürekkebi de unutmuştu. Okuyabilen tek kişi sendin. Damgası bu yılındı. Dağ yolunda kaybolan her mektup gibi o da Kael’in eline düşmüştü."],
            Requirement = s => Has(s, "post:envelope"), ResumeAt = Gate, CanPostpone = true
        },
        new DialogueStoryEvent("post-answer","Kuzgun döndü",Film("post"),
            ["Mektup hâlâ kuzgunun ayağındaydı. Ama gagasında taze bir ekmek kırıntısı vardı. Yrsa kuşa uzun uzun baktı. “Kapıyı bulmuş, içeri girememiş. Demek ki bir kapı var.”"],
            [new("collect","Kırıntıyı avucuna al","Kuzgun mektubu geri vermedi. Bir daha deneyecekmiş.",[])])
        { Trigger = StoryTrigger.Search(Gate), Requirement = s => Delivered(s,Main) && Has(s, "post:sent") && s.TotalHours >= SentAt(s) + 24 },
        new DialogueStoryEvent("post-camp","Sobanın yanı",Film("reply"),
            ["Yrsa döşeği sobaya biraz daha yaklaştırdı. “Kuzgun horlar. Alışırsın.”"],
            [new("sleep","Dinlen","Mühür sesiyle uyandın. Yrsa sabah postasını damgalıyordu.",[CostConsequence.FullHeal()])])
        { Trigger = StoryTrigger.Search(Gate), Requirement = s => Delivered(s,Main) && Has(s, "post:bed"), OneShot = false, CanPostpone = true },
        // Çığ, oyuncu nerede olursa olsun bir sonraki adımda görülür. StoryDirector.Urgent bunu öne alır.
        new DialogueStoryEvent("post-avalanche","Çan çaldı",StoryScene.Image($"{Folder}/avalanche.png"),
            ["Saat altıda büyük çan çaldı. İkinci vuruşta yamaç yerinden oynadı."],
            [new StoryChoice("dig","Karı kaz","Öğleye kadar kazdınız. Edrik’i çanın altında buldunuz, ip hâlâ elindeydi. Senin çantanda kırmızı mumlu zarf hâlâ kapalıydı.",Buried()) { Requirement = s => s.CurrentHex == Gate, Hidden = true },
             new StoryChoice("far","Çantana bak","Haber sana yolda ulaştı. Edrik’i çanın altında bulmuşlar, ip hâlâ elindeymiş. Senin çantanda kırmızı mumlu zarf hâlâ kapalıydı.",Buried()) { Requirement = s => s.CurrentHex != Gate, Hidden = true }])
        { Details = ["Köprüdeki dev koştu, evlerin önüne geçip kollarını açtı. Kar onun üstünde ikiye bölündü. Köy ayakta kaldı. Kule kalmadı."], Requirement = s => Has(s, "post:loss"), Next = ["post-tower"] },
        new DialogueStoryEvent("post-tower","Susan kule",StoryScene.Image($"{Folder}/fallen-tower.png"),
            ["Yrsa kırmızı mumu kırdı. “‘Çanı çalma’ yazıyor.” Kâğıdı sana uzattı. “Mumu kırmızıysa aceledir demiştim. Neden böyle bir kural koyduklarını hiç sormamışım.”"])
        {
            Details = ["Devin durduğu yerden bir kemer tokası çıktı. Üstünde Kael yazıyordu. “Ağabeyim,” dedi Yrsa. “Yirmi yıldır köyün önünde duruyormuş.”"],
            Trigger = StoryTrigger.Search(Gate), CanPostpone = true, OneShot = false, Requirement = s => Ending(s) == "avalanche" && !Has(s, "post:loss") && s.CurrentHex == Gate
        }
    ];

    private static StoryConsequence[] Buried() => [new ClearFlag("post:loss","Başarısız: İade Adresi · Buzul Manastırı güveni −2")];
    private static Consumable Ration() => new("Yol Azığı", 5, .3, 4);
    private static StoryEvent Letter(string id, string title, string film, string note, string text, string[] details, params StoryChoice[] choices) =>
        new DialogueStoryEvent(id,title,Film(film),[text],choices)
        {
            Details = details,
            Requirement = s => s.Story.Flags.GetValueOrDefault("post:target") == id && s.Story.IsActive(id),
            ResumeAt = Gate, Always = [End(id,note),new ClearFlag("post:target"),new PassTime(),new Morning()],
            Next = ["post-avalanche","post-desk","post-guard"]
        };

    private static StoryEvent Guard() => new SkillCheckStoryEvent("post-guard","Köprüdeki dev",Film("beast"),
        ["Sabah dev hâlâ köprüdeydi. Boynunda posta çantasının kopuk kayışı, uzattığı avucunda bir zarf vardı. Yrsa zarfa uzaktan baktı. “Üstü bomboş.” Sen baktığında kendi adını okudun."],
        [
            new StoryChoice("name","“Getiren Kael. Alan benim.”","Yrsa’nın elindeki kalem durdu. Dev başını eğdi ve yirmi yıldır sıktığı avucunu açtı. Zarf senin eline düştü.",
                [Mark("post:ending","name"),Mark("post:envelope"),End(Secret,"Kael adını duydu, son mektubunu teslim etti. Nöbeti bitti."),new ItemConsequence(() => new Armor("Kuryenin Pelerini",46,1,2,EquipmentSlot.Cloak,ItemRarity.Epic))])
                { Requirement = KnowsName, Hidden = true },
            new StoryChoice("sign","Getiren satırına uydurma bir ad yaz","Dev deftere uzun uzun baktı. Yirmi yıl sonra kendi adından o da emin değildi. Zarfı bıraktı, dağa doğru yürüdü.",[Mark("post:ending","sign"),Mark("post:envelope")])
                { SuccessImage = $"{Folder}/ledger-sign.png", Check = new StoryCheck(BackgroundStat.Charisma,13,BackgroundStat.Wisdom), Requirement = s => !Has(s, "post:ledger-lost"), RequirementText = "Teslim defteri buzda kaldı.",
                  FailureText = "Dev satırı tırnağıyla kazıdı. Adını unutmuştu ama bunun olmadığını biliyordu. Buz köprüyü sardı.", Failure = [new CostConsequence(health:-2),Mark("post:battle")] },
            new("fight","Köprüyü zorla","Yrsa seni durdurmadı. “Ağabeyim için,” dedi.",[Mark("post:battle")])
        ])
        {
            Details = ["Yrsa teslim defterini açtı. “Bir teslimde iki ad olur. Alan ve getiren. İkisi de yazılmadan kurye görevinden kalkmaz. Alan sensin diyelim. Getiren kim, bu mu?” Sesi titredi. “Bu ağabeyimi benden aldı.”"],
            Requirement = s => AtDesk(s) && AllDelivered(s) && !Has(s, "post:battle"),
            CanPostpone = true, OneShot = false, ResumeAt = Gate, Next = ["post-battle","post-rest","post-receipt"]
        };

    internal static void Tick(GameSession s)
    {
        if (!Ticking(s) || HoursLeft(s) > 0) return;
        s.Story.SetFlag("post:ending", "avalanche");
        s.Story.SetFlag("post:loss");
        s.Story.Flags.Remove("post:target");
        foreach (string id in new[] { Baker, Sexton, Ringer }.Where(s.Story.IsActive))
            s.Story.Quest(id).Fail(id == Ringer ? "Kırmızı mumlu mektup yerine ulaşmadan çan çaldı. Edrik öldü." : "Çığdan sonra kalan mektupları Yrsa kendi dağıttı.");
        s.Story.Quest(Main).Fail("Kırmızı mumlu mektup şafaktan önce çancıya ulaşmadı. Çan çaldı, çığ indi, Edrik öldü.");
        s.Living.ChangeReputation("glacier", -2);
    }

    // Eski sürümde yarım kalan işte Yrsa kuralı yeniden anlatır. Dağıtılmış mektuplar sayılır.
    internal static void Restore(GameSession s)
    {
        if (!s.Story.IsActive(Main) || Has(s, "post:dawn") || Ended(s)) return;
        foreach (string flag in new[] { "post:target", "post:battle" }) s.Story.Flags.Remove(flag);
        if (s.Story.IsActive(Secret)) s.Story.Quest(Secret).Restore(QuestStatus.NotStarted, [], null, false);
    }

    private static int SentAt(GameSession s) => int.TryParse(s.Story.Flags.GetValueOrDefault("post:sent-at"), out int hour) ? hour : -24;

    internal static string Fill(GameSession s, string text)
    {
        if (text.Contains("{postaucret}")) text = text.Replace("{postaucret}", Pay(s).ToString());
        if (text.Contains("{postaodeme}")) text = text.Replace("{postaodeme}", Ending(s) == "battle"
            ? "Parayı saydın. Yrsa başını kaldırmadı." : "Yrsa keseyi masanın üstünden itti. Kuzgun arkasından uzun uzun baktı.");
        if (!text.Contains("{postahesap}")) return text;
        string misses = Misses(s) == 0 || Pay(s) == 0 ? "" : " “Gece yarısı kimi uyandırdığını Bram anlattı, Ylva anlattı, kuzgun da anlattı. Kapı başına beş altın.”";
        return text.Replace("{postahesap}", Ending(s) switch
        {
            "name" => "“Yirmi yıldır kapıyı kilitlemiyordum, belki gelir diye. Bu gece kilitleyeceğim. Borcum bu keseden fazla ama kesem bu kadar.”",
            "battle" when KnowsName(s) => "“Defteri okumuşsun. Boş mezarı görmüşsün. Sesini duymuşsun. Biliyordun ve bana söylemedin.” Yrsa keseyi çekmeceye geri koydu.",
            "battle" => "“Seni köprüye ben yolladım. Bunu ikimiz de biliyoruz. Paran masada. Sayamadım, sen say.”",
            _ => "“Köprü açıldı, un geldi. Ücretin burada, söz verdiğim gibi. Yalnız geceleri dağdan hâlâ ayak sesi geliyor. Kim olduğunu bir bilsem.”"
        } + misses);
    }

    // Yola gece 23.00’te çıkılır, şafak yedi saat sonradır.
    private sealed class Nightfall : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.AdvanceHours((23 - s.Hour + 24) % 24);
            s.Story.SetFlag("post:dawn", (s.TotalHours + NightHours).ToString());
        }
    }

    // Son mektup da yerini bulduysa köprüye sabah çıkılır.
    private sealed class Morning : StoryConsequence
    {
        public override void Apply(GameSession s) { if (AllDelivered(s) && !Ended(s)) s.AdvanceHours(HoursLeft(s)); }
    }

    private sealed class SendRaven : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.SetFlag("post:sent-at", s.TotalHours.ToString());
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            bool killed = Ending(s) == "battle";
            if (pay) s.Player.Gold += Pay(s);
            s.Living.ChangeReputation("glacier", killed ? -2 : 2);
            s.Story.Quest(Main).Complete(Ending(s) switch
            {
                "name" => "Üç mektubu dağıttın. Köprüdeki dev, Yrsa’nın kayıp ağabeyi Kael’miş. Nöbeti bitti.",
                "battle" => "Üç mektubu dağıttın, köprüdeki devi öldürdün. Buzun içinden Yrsa’nın ağabeyi Kael çıktı.",
                _ => "Üç mektubu dağıttın. Deftere uydurma bir ad yazdın, köprüdeki dev dağa çekildi."
            } + (pay ? $" Yrsa {Pay(s)} altın ödedi." : killed ? " Ücret almadın." : " Ücretini postaneye bıraktın. Manastırda ÇEVREYİ ARA ile ücretsiz dinlenebilirsin."));
        }
        public override string Summary => "Tamamlandı: İade Adresi";
    }
}
