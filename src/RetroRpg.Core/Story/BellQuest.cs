using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class BellQuest() : SideQuest(Key, "Suyun Altındaki Çan",
    "Tomas ile Milo balıktan üç gece dönmeyince Tomas’ın eşi ilan astı. İkisini de eve getirene 20 altın verecek. İlanın dibine başka biri “Kuleye yalnız gitme” yazmış.",
    new QuestObjective("mill", "Saz Bentleri", "Saz Bentleri’ndeki değirmene git. Değirmenci Alden’e kayıp balıkçıları sor.", Mill),
    new QuestObjective("pier", "Küçük İskele", "Küçük İskele’ye git. Kayıkla eski çan kulesine geç, Tomas ile Milo’yu ve seslerini geri getir.", Pier),
    new QuestObjective("return", "Değirmene dönüş", "Saz Bentleri’ndeki değirmene dön. Tomas’ın eşi orada seni bekliyor.", Mill))
{
    public const string Key = "side-drowned-bell";
    public const string Offer = "bell-notice";
    public const string Folder = "assets/final-production-v6/story/cinematics/saz-bentleri/v2";
    public const int Hours = 48, Reward = 20, Apprentice = 10, Hoarse = 3;
    public static readonly HexCoordinate Mill = FrontierRegion.All.Single(r => r.Id == "reed-causeway").Center;
    public static readonly HexCoordinate Pier = new(-37, 9);
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Key).Status == QuestStatus.NotStarted;
    private static bool At(GameSession s, string step) => s.Story.Quest(Key).ActiveObjective?.Id == step;
    private static QuestConsequence Done(string id) => new(Key, QuestChange.CompleteObjective, id);
    private static StoryScene Still(string id) => StoryScene.Image($"{Folder}/can-{id}.png");
    private static StoryScene Film(string id) => Still(id) with { PlayReel = true };
    private static FlagConsequence Flag(string id) => new($"bell:{id}");
    private static bool Has(GameSession s, string id) => s.Story.HasFlag($"bell:{id}");
    private static StoryChoice[] Back => [new("back","Biraz daha düşün","",[new ClearFlag("bell:rings")])];
    // Çanın ipini çeken oyuncunun sesi bir fısıltıya düşer. Çan kırılır ya da onarılırsa geri gelir.
    public static bool Voiceless(GameSession s) => Has(s,"pulled") && !Has(s,"broken") && !Has(s,"restored");

    // İlk ziyarette görülen boş sandalye, iki gece sonra dönüşte yeniden görünür.
    public static void Rest(GameSession s)
    {
        if (s.Story.Quest(Key).Status != QuestStatus.Completed || Has(s,"two-nights")) return;
        s.Story.SetFlag(Has(s,"night") ? "bell:two-nights" : "bell:night");
    }

    public static string PierName(GameSession s) => Has(s,"drained") ? "Veyra Taş Yolu" :
        Has(s,"spared") ? "Yas İskelesi" : Has(s,"restored") ? "Çancı Nöbeti" : "Küçük İskele";

    public static int RationPrice(GameSession s, string location, int price)
    {
        if (!Has(s,"closed") && !Has(s,"dead") || location is not ("greenford" or "birch-ford-village" or "root-delta-village")) return price;
        if (location == "greenford" && FlourCartQuest.BreadAvailable(s)) return price;
        return (int)Math.Ceiling(price * 1.25);
    }

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent(Offer, "Saz Bentleri’nde iki balıkçı kayıp", Film("01"),
            ["Tomas ile Milo üç gecedir Saz Bentleri’nden dönmedi. Tomas’ın eşi, ikisini de eve getirene 20 altın verecek."],
            [new("take", "İşi üstlen · balıkçıları ara", "Kâğıdı katlayıp aldın. Günlükteki ROTAYI GÖSTER değirmenin yolunu açar.", [new QuestConsequence(Key, QuestChange.Start)])])
        {
            Requirement = CanRead, CanPostpone = true,
            Notice = new("Kocam Tomas’la arkadaşı Milo üç gece önce Saz Bentleri’nden balığa çıktı. Kayık döndü, onlar dönmedi.\nKöylü gece suya çıkmıyor, ben de tek başıma bulamadım. Onları aramaya gidecek birini arıyorum. Yirmi altınım var. İkisini de eve getirene hepsini vereceğim.\nOnları en son değirmenci Alden görmüş. Bana bir şey anlatmıyor, belki yabancıya anlatır.",
                "Tomas’ın eşi", "Saz Bentleri · değirmenci Alden’le konuş")
            {
                Margin = "Kâğıdın dibinde başka bir el yazısı: “Kuleye yalnız gitme.”",
                Voice = "Yan masadaki yaşlı balıkçı: “O alttaki yazı Alden’in. Yedi yıldır kimseye üç kelimeden fazlasını söylemedi. Bu üç kelimeyi yazmış, hafife alma.”"
            }
        },

        new DialogueStoryEvent("bell-chair", "Saz Bentleri", Film("09a"),
            ["Değirmen gece yarısı çalışıyor ama çuvalların hepsi boş. Değirmenci Alden çarkın başında. Yanındaki boş sandalye suya dönük."],
            [StoryChoice.Continue("Tomas’la Milo’yu sor")])
        {
            Trigger = StoryTrigger.Arrive(Mill), Requirement = s => At(s,"mill"),
            CanPostpone = true, Next = ["bell-mill"]
        },
        new DialogueStoryEvent("bell-mill", "Boş değirmen", Film("02"),
            ["Alden cevap verecekken kanaldan bir kadın ona seslendi. “Alden! Şu değirmeni durdur da sesimi duy!” Alden kolu hemen itti, çarkın gürültüsü sesi bastırdı."],
            [StoryChoice.Continue("Kimdi o?")])
        {
            Requirement = s => s.Story.HasCompleted("bell-chair") && At(s,"mill"), Next = ["bell-wife"]
        },
        new DialogueStoryEvent("bell-wife", "Yedi senedir", Film("02b"),
            ["“Karımın sesi. Yedi yıl önce gömdüm onu. Üç gecedir suyun ötesindeki çan kulesinden sesleniyor. Tomas’la Milo da o gece Küçük İskele’den oraya açıldı.”"],
            [new("read","Önce bent kaydını oku · 2 saat","",[Flag("read"),new Wait(2)]),
             new("go","Doğruca iskeleye git","Sıradaki durağın Küçük İskele. Bent kaydına kuleden de dönebilirsin.",[])])
        {
            Details = ["“O çanın ipini çeken, kaybettiği birinin sesini duyar, kendi sesini de orada bırakırmış. Masal sanırdık. Tomas geçen yıl kızını kaybetti. Milo da onu yalnız bırakmaz.”",
                "“Ben o sesi bastırmak için boş çark çeviriyorum. Taş ısındı, en çok iki gün daha döner. Çark susarsa kuleye ben de giderim. Gitmem demek isterdim.”",
                "“Oraya varınca o sese bir şey sor. Geçen kış değirmeni almaya gelen adama ne cevap verdim? Karım o zaman çoktan ölmüştü. Gerçekten oysa bilir. Değilse ben de bileyim.”"],
            Requirement = s => s.Story.HasCompleted("bell-mill") && At(s,"mill"), Always = [Done("mill"),new StartDeadline("bell:due",Hours),new PassTime()], Next = ["bell-record"]
        },
        new DialogueStoryEvent("bell-record", "Veyra · 1720", Film("03"),
            ["Kayıt, 1720’de sular altında bırakılan Veyra köyünü anlatıyor. Çan, ipini çekenin sesini alırmış. O sesleri geri veren ikinci bir tokmak varmış, selde kaybolmuş. Çizimin kenarında çancının batık atölyesi işaretli."])
        {
            Requirement = s => At(s,"pier") && Has(s,"read") && !Has(s,"drawing"),
            Always = [Flag("drawing")], Next = ["bell-prepare"]
        },
        new SkillCheckStoryEvent("bell-cross", "Küçük İskele", Film("04"),
            ["Suyun ortasında eski bir çan kulesi yükseliyor. Merdiveninde biri kolunu sallıyor. Şamandıralar kuleye doğru sürükleniyor, kabarcıklar ters yöne. Kayığı nasıl geçireceksin?"],
            [Row("row","Akıntıyı yar",BackgroundStat.Strength,12), Row("steer","Kazıkların arasından sıyrıl",BackgroundStat.Dexterity,12),
             Row("follow","Kabarcıkları izle",BackgroundStat.Wisdom,11), Row("raft","Bakım salını çöz",BackgroundStat.Intelligence,12)])
        {
            Trigger = StoryTrigger.Arrive(Pier), Requirement = s => At(s,"pier"), CanPostpone = true,
            Always = [new PassTime()], Next = ["bell-late","bell-landing"]
        },
        new DialogueStoryEvent("bell-landing", "Kırık merdiven", Still("04"),
            ["Tomas ile Milo kulenin merdiveninde. Konuşmaya çalışıyorlar, sesleri çıkmıyor. İkisini kuru sahanlığa çektin. Tomas sıkılı avucunu açtı. İçinde küçük bir kızın mavi kurdelesi var."],
            [StoryChoice.Continue("Ne olduğunu sor")])
        { Requirement = s => s.Story.HasCompleted("bell-cross") && At(s,"pier"), ResumeAt = Pier, Next = ["bell-memory"] },
        new DialogueStoryEvent("bell-memory", "İki emanet", Film("05"),
            ["Tomas cevabı yere, ıslak parmağıyla yazdı. Ölen kızı Lina’yı bir kere daha duymak için çanın ipini çekmiş. Milo onu tutarken öteki ipe asılmış. Çan ikisinin de sesini almış."],
            [StoryChoice.Continue("Kadın sesine Alden’in sorusunu sor")])
        { Requirement = s => s.Story.HasCompleted("bell-landing") && At(s,"pier"), ResumeAt = Pier, Next = ["bell-reply"] },
        new DialogueStoryEvent("bell-reply", "Aynı cevap", Film("06"),
            ["Ses soruyu cevaplamadı, aynı cümleyi bir daha söyledi. Milo cebinden bir resim çıkardı. Ablası Elara, Alden’in karısı. Kuledeki ses Elara değil, Milo’nun onu hatırlayışıymış."],
            [new("stay","Sesleri geri almak için kulede kal","Kayıkçılar iki adamı kıyıya götürdü. Milo giderken önce çanı, sonra kendi boğazını gösterdi.",[])])
        { Requirement = s => s.Story.HasCompleted("bell-memory") && At(s,"pier"), ResumeAt = Pier, Always = [Flag("safe")], Next = ["bell-prepare"] },

        // Çan başında araştırma. Tokmağın yolu ancak bent kaydını okuyana görünür.
        new SkillCheckStoryEvent("bell-prepare","Çanın altında",Still("choice"),
            ["Çandan iki ip sarkıyor. İplerin halkalarından birine mavi, birine kırmızı kurdele bağlı. Alınan sesler o halkaların içinde. Değirmen taşı {bellsure} daha dayanır."],
            [new("mark","Kulağını halkalara daya","Kırmızı kurdeleli halkada bir kadın Alden’i çağırıyor. Mavi kurdeleli halkada bir çocuk gülüyor. “Baba, bir daha!”",[Flag("marked")])
                { Requirement = s => !Has(s,"marked"), RequirementText = "Dinledin" },
             new("pull","İpi çek, {kisi} adını söyle","{kisi} sana seslendi. Cümleyi tanıdın, çan yalnız senin hatırladığını söylüyordu. İpi bıraktığında kendi sesin bir fısıltıya düşmüştü. Karizma denetimlerin −3.",[Flag("pulled")])
                { Requirement = s => !Has(s,"pulled"), RequirementText = "Sesinin yarısı çanda" },
             new("read","Değirmene dönüp bent kaydını oku · 6 saat","",[Flag("read"),new Wait(6)])
                { Requirement = s => !Has(s,"drawing"), Hidden = true },
             new("recover","Çizimdeki batık atölyeye dal","Çamura gömülü bir tezgâh buldun. İkinci tokmağın iki parçası da üstündeydi.",[Flag("parts")])
                { SuccessImage = $"{Folder}/can-dive.png", Requirement = s => Has(s,"drawing") && !Has(s,"parts"), Hidden = true, Check = new StoryCheck(BackgroundStat.Strength,12,BackgroundStat.Dexterity),
                  FailureText = "Nefesin yetmedi, çıkarken kapının pervazına çarptın. Parçalar hâlâ aşağıda.", Failure = [new CostConsequence(health:-4),new Wait(2)] },
             new("decide","Çanın başına geç","",[Flag("ready")])])
        {
            OneShot = false, Requirement = s => At(s,"pier") && Has(s,"safe") && !Has(s,"ready") && !Has(s,"decided"), ResumeAt = Pier, CanPostpone = true,
            Always = [new PassTime()], Next = ["bell-late","bell-record","bell-smith","bell-choice","bell-prepare"]
        },
        new DialogueStoryEvent("bell-smith","İkinci tokmak",Still("03"),
            ["Kıyıdaki demirci iki parçayı çizimin üstüne koydu. “Birleşir. Ya sabaha kadar körüğün başında durursun ya da parasını verirsin, çırağımı uyandırırım.”"],
            [new("help","Körüğün başında dur · 12 saat","Sabaha karşı tokmak tek parça oldu. Usta alnını sildi. “Körüğün fena değil. Şarkın kötü.”",[Flag("fixed"),new Wait(12)]),
             new("pay","Ustaya 6 altın ver · 4 saat","Çırak uykulu uykulu çekiç salladı. Tokmak tek parça oldu.",[new CostConsequence(gold:-6), Flag("fixed"), new Wait(4)])
                { Requirement = s => s.Player.Gold >= 6, RequirementText = "6 altının yok" }])
        { Requirement = s => At(s,"pier") && Has(s,"parts") && !Has(s,"fixed"), ResumeAt = Pier, Always = [new PassTime()], Next = ["bell-late","bell-prepare"] },

        new DialogueStoryEvent("bell-choice","Çanın kaderi",Still("choice"),
            ["Çanı kırarsan içindeki bütün sesler serbest kalır, ama bir daha çalmaz. Halkalardan yalnız birini de kırabilirsin. Kırılan geri gelmez."],
            [new("break","Çanı kır","",[Flag("broken"),Flag("decided")]),
             new("ring","Halkalardan birini kır","",[Flag("rings")]),
             new("repair","İkinci tokmağı çana vur","",[Flag("restored"),Flag("decided")]) { Requirement = s => Has(s,"fixed"), Hidden = true },
             new("back","İplere geri dön","",[new ClearFlag("bell:ready")])])
        {
            OneShot = false, Requirement = s => At(s,"pier") && Has(s,"ready") && !Has(s,"decided") && !Has(s,"rings"), ResumeAt = Pier,
            Next = ["bell-break","bell-rings","bell-repair","bell-prepare"]
        },
        new DialogueStoryEvent("bell-rings","İki halka",Still("choice"),
            ["Birine mavi, birine kırmızı kurdele bağlı. Kırdığın halkanın sesi sahibine döner, sakladığı anı susar."],
            [new("red","Kırmızı kurdeleli halkayı kır","",[Flag("spared"),Flag("decided"),new ClearFlag("bell:rings")]),
             new("blue","Mavi kurdeleli halkayı kır","",[Flag("blue"),Flag("decided"),new ClearFlag("bell:rings")]),
             ..Back])
        {
            OneShot = false, Requirement = s => At(s,"pier") && Has(s,"rings") && !Has(s,"decided"), ResumeAt = Pier,
            Next = ["bell-ring","bell-wrong","bell-choice"]
        },

        new DialogueStoryEvent("bell-break","Kırık çan",Film("07a"),
            ["Kıyıda iki adam aynı anda konuştu. Çandaki çocuk sustu. Tomas sana baktı. “Ben senden bunu istemedim.” Kulenin altındaki eski tahliye vanası şimdi açıkta."],
            [new("open","Vanayı aç, suyu indir","",[Flag("drained")]),new("shut","Vanaya dokunma","",[Flag("high")])])
        {
            Details = ["Vanayı açarsan göl çekilir, batık Veyra’nın taş yolu ortaya çıkar. Kayıkçıların iskelesi de çamurda kalır, yeni kıyıya taşımaları gerekir."],
            Requirement = s => At(s,"pier") && Has(s,"broken"), ResumeAt = Pier,
            Next = ["bell-road","bell-high"]
        },
        new DialogueStoryEvent("bell-road","Veyra Taş Yolu",Film("08v"),
            ["Su çekildi, taş yol ve temeller ortaya çıktı. Kayıkçılar iskelelerini söküp omuzlarında taşıdı. Kimse sana selam vermedi."])
        { Requirement = s => At(s,"pier") && Has(s,"drained"), ResumeAt = Pier, Always = [Done("pier")] },
        new DialogueStoryEvent("bell-high","Sessiz kıyı",Film("08a"),
            ["Göl olduğu gibi kaldı. Akşam iskelenin önünde çiçekler yüzdü. Mavi bir kurdele de vardı aralarında."])
        { Requirement = s => At(s,"pier") && Has(s,"high"), ResumeAt = Pier, Always = [Done("pier")] },

        new DialogueStoryEvent("bell-ring","Tek halka",Film("07b"),
            ["Milo’nun sesi döndü. İlk işi ablasının adını söylemek oldu. Tomas mavi halkaya kimseyi yaklaştırmadı. Kızını duyabilmek için kendi sesinden vazgeçti, eşiyle artık bir tahtaya yazarak konuşuyor."])
        { Requirement = s => At(s,"pier") && Has(s,"spared"), ResumeAt = Pier, Next = ["bell-boats"] },
        new DialogueStoryEvent("bell-boats","Yas kayıkları",Film("08b"),
            ["Başka köylerden de kayıklar gelmeye başladı. Milo iskeleye bir masa koydu. İpi çekmek isteyene önce Tomas’ın tahtasını okutuyor."])
        { Requirement = s => At(s,"pier") && Has(s,"spared"), ResumeAt = Pier, Always = [Done("pier")] },
        new DialogueStoryEvent("bell-wrong","Yanlış halka",Still("blue"),
            ["Mavi halka kırılınca çocuğun gülüşü yarıda kesildi. Kıyıda Tomas konuştu. İlk sözü kızının adı oldu. Cevap gelmedi."],
            [new("shore","Kıyıya dön","Milo seni iskelede bekliyordu. Teşekkür etmek istedi, ağzını açtı, sonra kapattı.",[])])
        {
            Details = ["Kırmızı halka da aynı anda çatladı. İçindeki sesi ne çıkarabildin ne susturabildin. Milo bir daha konuşamayacak. Kız çocuğunun kurdelesi maviydi. Tomas bunu sana göstermişti."],
            Requirement = s => At(s,"pier") && Has(s,"blue"), ResumeAt = Pier, Always = [Done("pier")]
        },

        new DialogueStoryEvent("bell-repair","İkinci tokmak",Film("07c"),
            ["Tokmak vurunca iki ses de sahibine döndü. Çandan son kez Elara konuştu, bu sefer cümlenin gerisini söyledi. Alden kulede kalmak istiyor. “Bu ipi bundan sonra ben tutarım.”"],
            [new("hire","Değirmene çırak bul · 10 altın","",[Flag("apprentice"),new CostConsequence(gold:-Apprentice)])
                { Requirement = s => s.Player.Gold >= Apprentice, RequirementText = "10 altının yok" },
             new("close","Değirmen kapansın","",[Flag("closed")])])
        {
            Details = ["Alden çancı olursa değirmen sahipsiz kalıyor. Çırak ocağı on altın çıraklık parası istiyor. Çırak bulunmazsa un uzaktan gelir, çevredeki köylerde azık pahalanır."],
            Requirement = s => At(s,"pier") && Has(s,"restored"), ResumeAt = Pier, Next = ["bell-watch"]
        },
        new DialogueStoryEvent("bell-watch","Yeni nöbet",Film("08c"),
            ["Alden iplerin önüne bir sürgü taktı. İkinci tokmak kurulmadan artık kimse çanı çalamayacak."])
        { Requirement = s => At(s,"pier") && Has(s,"restored"), ResumeAt = Pier, Next = ["bell-apprentice","bell-lock"] },
        new DialogueStoryEvent("bell-apprentice","Değirmenin çırağı",Film("08u"),
            ["Çırak ilk çuvalı ters taşıdı ama taşıdı. Fırınlara yeniden un gidiyor."])
        { Requirement = s => At(s,"pier") && Has(s,"apprentice"), ResumeAt = Pier, Always = [Done("pier")] },
        new DialogueStoryEvent("bell-lock","Kapalı değirmen",Film("08k"),
            ["Çark durdu, kapıya kilit asıldı. Yeşilgeçit, Akhuş ve Kökiskele’de azık dörtte bir pahalandı."])
        { Requirement = s => At(s,"pier") && Has(s,"closed"), ResumeAt = Pier, Always = [Done("pier")] },

        new DialogueStoryEvent("bell-home","İki kişi döndü",Still("09a"),
            ["{belldonus}"],
            [new("take","20 altını al","Saydı, bir daha saydı, avucuna koydu.",[new CostConsequence(gold:Reward),new FinishBell(false)]),
             new("leave","Altını aileye bırak","Keseyi geri itmedi. Kapının yanına, suya bakmayan bir sandalye koydu. “Yolun düşerse burası senin.”",[Flag("gift"),new FinishBell(true)])])
        {
            Trigger = StoryTrigger.Arrive(Mill), Requirement = s => At(s,"return"), CanPostpone = true
        },
        new DialogueStoryEvent("bell-late","Çark durdu",Still("late"),
            ["Değirmenin taşı çatladı, çark durdu. O gece bütün Saz Bentleri aynı kadın sesini duydu. Alden kayığı tek başına aldı."],
            [new("lock","Değirmenin kapısını kapat","İçeride iki sandalye vardı, ikisi de suya dönüktü.",[new ShowLoss()])])
        {
            Details = ["{bellgec}", "Şimdi çandan iki ses geliyor. Kadın aynı cümleyi söylüyor, erkek her seferinde “Durdurdum” diyor. Köylü geceleri pencerelerini kapatıyor."],
            Requirement = s => Has(s,"dead") && Has(s,"loss")
        },
        new DialogueStoryEvent("bell-empty","İki sandalye",Still("09a"),
            ["Çark duruyor, kapıda bir kilit var. Milo her sabah gelip iki sandalyenin tozunu alıyor. Konuşmuyor, konuşamıyor."])
        { Trigger = StoryTrigger.Search(Mill), OneShot = false, CanPostpone = true, Requirement = s => Has(s,"dead") && !Has(s,"loss") },
        new DialogueStoryEvent("bell-game","İkinci sandalye",Film("09b"),[])
        {
            Trigger = StoryTrigger.Arrive(Mill),
            Requirement = s => Has(s,"two-nights") && s.Story.Quest(Key).Status == QuestStatus.Completed
        },
        new DialogueStoryEvent("bell-seat","Ayrılan sandalye",Still("09a"),
            ["Tomas’ın eşi senin için ayırdığı sandalyeyi gösterdi. Tencerede balık var. “Otur. Bu evde artık kimse suya bakarak yemek yemiyor.”"],
            [new("rest","Otur ve dinlen","Sabaha kadar hiçbir ses duymadan uyudun.",[CostConsequence.FullHeal()])])
        { Trigger = StoryTrigger.Search(Mill), OneShot = false, CanPostpone = true, Requirement = s => Has(s,"gift") && s.Story.Quest(Key).Status == QuestStatus.Completed && (!Has(s,"two-nights") || s.Story.HasCompleted("bell-game")) }
    ];

    private static StoryChoice Row(string id, string label, BackgroundStat stat, int difficulty) =>
        new(id,label,"Kayık kulenin sahanlığına yanaştı.",[])
        {
            Check = new StoryCheck(stat,difficulty),
            FailureText = "Kürek kırıldı, akıntı seni kayalara vurdu. Kuleye kıyıyı dolanarak vardığında dört saat geçmişti.",
            Failure = [Flag("lost-oar"),new CostConsequence(health:-3),new Wait(4)]
        };

    internal static string Fill(GameSession s, string text) => text
        .Replace("{bellsure}", Deadline.Find("bell:due") is { } due && due.Running(s) ? due.LeftText(s) : "biraz")
        .Replace("{belldonus}", Has(s,"broken") ? "Tomas’ın eşi masaya bir kese koydu. “Yirmi altın demiştim. İkisini de getirdin.” Tomas konuşabiliyor ama seninle konuşmadı. Penceresinden suya bakıyordu."
            : Has(s,"spared") ? "Tomas’ın eşi masaya bir kese koydu. “Yirmi altın demiştim. İkisini de getirdin.” Tomas tahtasını çevirip gösterdi. “Teşekkür ederim.” Altına küçük bir “Lina da” eklemişti."
            : Has(s,"blue") ? "Tomas’ın eşi masaya bir kese koydu. “İkisi de eve döndü. Söz verdim.” Milo kapıda durdu, içeri girmedi. Kimse onun adına konuşmaya kalkmadı."
            : "Tomas’ın eşi masaya bir kese koydu. “Yirmi altın demiştim. İkisini de getirdin.” Tomas mutfakta türkü söylüyordu. “Sesi kötüdür,” dedi kadın. “Üç gece bunu özledim.”")
        .Replace("{bellgec}", Has(s,"safe") ? "Sabah çanın üçüncü bir halkası vardı. Alden’i kulenin dibinde buldular. Avucunda karısının tarağı duruyordu. Tomas’la Milo’nun sesi de çanda kaldı."
            : "Tomas’la Milo’yu merdivenden indirip kayığa koymuş, sonra kendisi geri dönmüş. Sabah kıyıya iki sessiz adam yanaştı. Alden’i kulenin dibinde buldular.");

    // Çark durursa Alden sesin peşinden gider.
    internal static void Lose(GameSession s)
    {
        foreach (string flag in new[] {"bell:due","bell:ready","bell:rings"}) s.Story.Flags.Remove(flag);
        foreach (string flag in new[] {"bell:dead","bell:loss"}) s.Story.SetFlag(flag);
        s.Story.Quest(Key).Fail("Değirmenin çarkı durdu, Alden sesin peşinden kuleye gitti ve öldü. Tomas ile Milo eve sessiz döndü.");
        s.Living.ChangeReputation("weir",-3);
    }

    private sealed class ShowLoss : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Flags.Remove("bell:loss");
        public override string Summary => "Başarısız: Suyun Altındaki Çan · Saz Bentleri güveni −3";
    }

    private sealed class FinishBell(bool gift) : StoryConsequence
    {
        private int _trust;
        public override void Apply(GameSession s)
        {
            string note = "Tomas ile Milo’yu eve getirdin. " + (Has(s,"broken") ? "Çanı kırdın, ikisi de konuşuyor, Lina sustu. " + (Has(s,"drained") ? "Su çekildi, Veyra yolu göründü." : "Su yüksek kaldı.")
                : Has(s,"spared") ? "Milo konuşuyor, Tomas kendi sesini çanda bıraktı."
                : Has(s,"blue") ? "Yanlış halkayı kırdın. Tomas konuşuyor, Milo bir daha konuşamayacak."
                : "İkisinin de sesi geri geldi. Alden çanın başında, " + (Has(s,"closed") ? "değirmen kapalı." : "değirmende bir çırak var."));
            _trust = (Has(s,"restored") ? 3 : Has(s,"spared") ? 2 : Has(s,"blue") ? -2 : 0) + (gift ? 1 : 0) - (Has(s,"drained") ? 1 : 0);
            if (_trust != 0) s.Living.ChangeReputation("weir",_trust);
            s.Story.Flags.Remove("bell:due");
            s.Story.Quest(Key).Complete(note + (gift ? " Ücreti aileye bıraktın. Değirmende ÇEVREYİ ARA ile ücretsiz dinlenebilirsin." : " 20 altın aldın."));
        }
        public override string Summary => (_trust == 0 ? "" : $"Saz Bentleri güveni {_trust:+#;−#} · ") + "Tamamlandı: Suyun Altındaki Çan";
    }
}
