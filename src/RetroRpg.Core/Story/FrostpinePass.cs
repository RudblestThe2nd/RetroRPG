using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class PassQuest(string id, string name, string description, string goal)
    : SideQuest(id, name, description, new QuestObjective("ridge","Ayazçam Geçidi",goal,FrostpinePass.Ridge))
{
    public override string KindName => Id == FrostpinePass.Main ? "BÖLGE" : Id == FrostpinePass.Secret ? "GİZLİ" : "YAN GÖREV";
}

// Akşam terzi ve avcılar, şafakta tek kızak inişi. Avcılar sırttayken yavaş kalınırsa yavru vurulur.
public static class FrostpinePass
{
    public const string Main = "pine-main", Scarf = "pine-scarf", Hunters = "pine-hunters", Flags = "pine-flags", Mother = "pine-mother", Secret = "pine-secret";
    public const string Folder = "assets/final-production-v6/story/cinematics/frostpine-pass";
    public const int Reward = 35, Bribe = 20;
    private const string Boss = "characters/boss-sprites-v2/mountain-stormclaw-matriarch-";
    public static readonly HexCoordinate Ridge = FrontierRegion.All.Single(x => x.Id == "frostpine-pass").Center;
    private static bool Has(GameSession s, string flag) => s.Story.HasFlag(flag);
    private static string End(GameSession s) => s.Story.Flags.GetValueOrDefault("pine:end", "");
    private static bool Done(GameSession s, string id) => s.Story.Quest(id).Status == QuestStatus.Completed;
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Main).Status == QuestStatus.NotStarted;
    private static bool Pending(GameSession s) => s.Story.IsActive(Main) && Has(s, "pine:met") && !Has(s, "pine:end") && !Has(s, "pine:battle");
    public static bool EveningOver(GameSession s) => Done(s, Scarf) && Done(s, Hunters);
    public static bool CanRide(GameSession s) => Pending(s) && Has(s, "pine:ramp") && SledRun.Turn(s) < 5;
    // Dikilen kanat üç bayrakla uçar, yalnız sarılan kanat dört ister.
    public static int Needed(GameSession s) => Has(s, "pine:strong") ? 3 : 4;
    public static bool HuntersOnRidge(GameSession s) => s.Story.Flags.GetValueOrDefault("pine:hunters") == "ridge";
    private static bool RanOut(GameSession s) => Pending(s) && SledRun.Turn(s) == 5;
    private static bool Fast(GameSession s) => SledRun.Score(s) >= Needed(s);

    private static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet = true };
    private static StoryScene Still(string name, int frame) => StoryScene.Image($"{Folder}/{name}.png") with { Still = frame };
    private static QuestConsequence Start(string id) => new(id,QuestChange.Start);
    private static QuestConsequence Finish(string id,string note) => new(id,QuestChange.Complete,note:note);
    private static FlagConsequence Mark(string key,string value="1") => new(key,value);

    public static Quest[] Quests() =>
    [
        new PassQuest(Main,"Yokuş Yukarı Uçulur","Bekçi Haldor üç haftadır kulübesinde bir grifon yavrusu saklıyor. Avcılar gelmeden onu anasına kavuşturacak birini arıyor.","Ayazçam Geçidi’ne git ve bekçi Haldor’la konuş."),
        new PassQuest(Scarf,"Bir Karış Kırmızı","Yavru Çığ’ın kanadında bir şey var, dokununca bağırıyor. Terzi Freya’nın bir iğnesi, bir de gecesi var.","Kulübede Freya’ya git. Gecesini neye harcayacağına karar ver."),
        new PassQuest(Hunters,"Kapıdaki Ok","Avcılar geçidin altında kamp kurdu. Şafakta sırta çıkıp Çığ’ı bekleyecekler.","Avcıların kampına in ve onları şafakta sırttan uzak tut."),
        new PassQuest(Flags,"Rüzgârı Oku","Çığ’ın havalanması için hız gerekiyor. Kızak beş bayrağın yanından geçip rampanın ucuna yetişmeli.","Şafakta kızağa bin ve bayrakları topla."),
        new PassQuest(Mother,"Gölgenin Sahibi","Fırtınapençe her şafakta sırtın üstünden geçip yavrusunu çağırıyor. Konarsa kalkacak düzlük bulamıyor.","Rampanın ucunda Çığ’ı anasına kavuştur."),
        new PassQuest(Secret,"Gökyüzündeki İz","Fırtınapençe yavrusunu ipinden yakaladı. İpin öbür ucunda sen vardın.","Çığ’la birlikte atla.")
    ];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("pine-notice","Ayazçam’da kanatlı yaratık",Film("start"),
            ["Bekçi Haldor, avcılar gelmeden bir grifon yavrusunu anasına kavuşturacak birini arıyor. Ücret otuz beş altın."],
            [new("take","İşi üstlen · yavruyu anasına götür","Kâğıdın arkasına aceleyle eklenmiş. “Ok kapıda. Canavar iyi.” Günlükteki ROTAYI GÖSTER geçidin yolunu açar.",[Start(Main)])])
        {
            Requirement=CanRead, CanPostpone=true,
            Notice=new("Ayazçam Geçidi’ne düşen canavar diye bir şey yok. Bir yavru var. Üç haftadır kulübemde saklıyorum, battaniyemi yedi.\nAvcılar başına ödül konduğunu duymuş, toplanıyorlar. Yavruyu anasına kavuşturmam lazım. Tek başıma yapamam, çünkü biri kızağı iterken birinin de kızakta olması gerekiyor.\nYükseklikten korkmayan birini arıyorum. Otuz beş altın veririm. Üç aylığım budur.\nGeçitteki kulübeye gelin. Ok getirmeyin. Geçen sefer biri getirdi, hâlâ kapıdan çıkarmaya çalışıyoruz.",
                "Bekçi Haldor", "Ayazçam Geçidi · bekçi Haldor’la konuş")
            { Voice="Hancı: “Dün iki avcı aynı canavarı anlattı. Biri ev kadar dedi, öteki tavuk kadar. İkisi de yemin etti.”" }
        },
        new DialogueStoryEvent("pine-arrival","Haldor’un kulübesi",Film("start"),
            ["Kanatlı bir yavru karda çırpınıyor. Bir karış yükseldi, iki karış gömüldü. Haldor iç çekti. “Avcıların canavarı bu. Adı Çığ. Kendi çıkardığı sesten ötürü.”"],
            [new("help","Kabul et · Çığ’ı yukarı çıkaralım","“İyi. Şapkana dikkat et. Benimkini iki kere yedi.”",[])])
        {
            Trigger=StoryTrigger.Arrive(Ridge), CanPostpone=true, OneShot=false, Next=["pine-evening"],
            Requirement=s=>!Has(s,"pine:met") && !Has(s,"pine:end") && s.Story.Quest(Main).Status is (QuestStatus.NotStarted or QuestStatus.Active),
            Always=[Start(Main),Start(Scarf),Start(Hunters),Mark("pine:met")],
            Details=["“Yuvası karşı kayalıkta. Anası her şafakta sırtın üstünden geçip onu çağırıyor ama inemez. O boyda bir grifon buraya konarsa kalkacak düzlüğü bulamaz. Yani o aşağı gelmeyecek, biz yukarı çıkaracağız.”",
                "“Kanatlı olan yokuş yukarı havalanır, rüzgârı karşısına alır. Yukarı sırtta bir rampa var. Kızakla hızlanır, rampanın ucunda bırakırsan anası onu havada kapar. İpinden yakalar. İpi bırakmayanı da kaldırır, çocukken denedim.”",
                "“İki derdimiz var. Kanadında bir şey var, tutunca bağırıyor. Terzi Freya baksın. Bir de avcılar aşağıda kamp kurdu, şafakta sırtta olacaklar. Onlar oradayken yavruyu havaya bırakmak, hedef uçurmak olur.”",
                "“İkisini de bu akşam hallet. Şafakta tek iniş hakkımız var. İş bitince yanıma gel, otuz beş altının hazır.”"]
        },
        new DialogueStoryEvent("pine-evening","Geçitte akşam",Still("nest",0),
            ["Kulübenin arka odasında Freya’nın mumu, geçidin altında avcıların ateşi yanıyor. Şafaktan önce ikisine de uğraman gerek."],
            [new StoryChoice("freya","Freya’nın yanına git","",[Mark("pine:target",Scarf)]) { Requirement=s=>s.Story.IsActive(Scarf), RequirementText="Freya işini bitirdi." },
             new StoryChoice("camp","Avcıların kampına in","",[Mark("pine:target",Hunters)]) { Requirement=s=>s.Story.IsActive(Hunters), RequirementText="Avcılarla işin bitti." }])
        {
            Requirement=s=>Pending(s) && !Has(s,"pine:target") && !EveningOver(s), OneShot=false, CanPostpone=true, ResumeAt=Ridge,
            Next=[Scarf,"pine-camp"]
        },
        new DialogueStoryEvent(Scarf,"Bir Karış Kırmızı",Film("wing"),
            ["Freya kanadı mum ışığına tuttu. “İçinde ok ucu kalmış. Demek düşmemiş, vurulmuş.” Çığ’ın boynuna kırmızı bir atkı doladı. “Bulutta da görünsün.”"],
            [new("stitch","Oku çıkar, kanadı dik","Çığ bir kez bağırdı, sonra Freya’nın önlüğünü ısırıp sustu. Freya ok ucunu silip avucuna bıraktı. “Kimin olduğunu bulursan geri ver.”",[Mark("pine:strong")]) { SuccessImage = $"{Folder}/wing-stitched.png" },
             new("ribbon","Kanadı sar, bayrakları iple","Freya kanadı sıkıca sardı, feneri alıp çıktı. Gece yarısı her bayrağın ucunda bir kırmızı ip vardı. “Rüzgâr nereye çekerse ip oraya kaçar. Sen tersine bas.”",[Mark("pine:guide")]) { SuccessImage = $"{Folder}/flag-ribbons.png" }])
        {
            Details=["“İğnem bir, gecem bir. Ya oku çıkarıp kanadı dikerim ya da bayraklara rüzgâr ipi bağlarım, yolu görürsün. Kanadı yalnız sararsam uçmak için daha çok hız ister. İkisini birden yetiştiremem.”"],
            Requirement=s=>Has(s,"pine:target") && s.Story.Flags["pine:target"]==Scarf && s.Story.IsActive(Scarf), ResumeAt=Ridge, OneShot=false,
            Always=[Finish(Scarf,"Freya gecesini Çığ için harcadı. Kırmızı atkı yavrunun boynunda."),new ClearFlag("pine:target"),new Evening()], Next=["pine-evening","pine-ramp"]
        },
        new SkillCheckStoryEvent("pine-camp","Kapıdaki Ok",StoryScene.Image($"{Folder}/hunter-camp.png"),
            ["Avcıbaşı ateşe bir odun attı. “Ben ev kadar gördüm, arkadaşım tavuk kadar. Ortasını alıp ona göre ok getirdik.”"],
            [new StoryChoice("arrow","Ok ucunu ateşin yanına bırak","Avcıbaşı ucu çevirdi, kendi çentiğini tanıdı. Uzun süre konuşmadı. “Tavuk kadar diyen haklıymış.” Şafaktan önce kampı topladılar.",[Mark("pine:hunters","gone")]) { SuccessImage = $"{Folder}/arrowhead.png", Requirement=s=>Has(s,"pine:strong"), Hidden=true },
             new StoryChoice("trail","Yanlış iz bırak","Çığ’ın döktüğü tüyleri doğu yamacına serptin. Avcılar gece yarısı fenerlerle o tarafa yürüdü.",[Mark("pine:hunters","lured")])
                { Check=new StoryCheck(BackgroundStat.Dexterity,12,BackgroundStat.Wisdom), Failure=[Mark("pine:hunters","ridge")],
                  FailureText="Avcıbaşı tüyü eline aldı. “Canavar yamaca çıkmış, yanında da senin botların.” Şafakta sırtta olacaklar." },
             new StoryChoice("pay","Yirmi altın ver, avı bıraksınlar","Avcıbaşı parayı saydı. “Altmış altınlık canavarı yirmiye sattım. Kimseye söyleme, mesleğe ayıp.”",[new CostConsequence(gold:-Bribe),Mark("pine:hunters","paid")])
                { Requirement=s=>s.Player.Gold>=Bribe, RequirementText="Yirmi altının yok." },
             new("leave","Hiçbir şey söylemeden dön","Ateşin başında kimse arkandan bakmadı. Şafakta sırtta olacaklar.",[Mark("pine:hunters","ridge")])])
        {
            Details=["“Köy canavarın başına altmış altın koydu. Üç koyun gitmiş. Kimse koyunları sormadı, o ayrı.” Yayını gerdi. “Yavruya ok atmayız ama. Avcının bir onuru var, bir de cezası.”"],
            Requirement=s=>Has(s,"pine:target") && s.Story.Flags["pine:target"]==Hunters && s.Story.IsActive(Hunters), ResumeAt=Ridge, OneShot=false,
            Always=[Finish(Hunters,"Avcıların kampına indin. Şafakta nerede olacakları belli."),new ClearFlag("pine:target"),new Evening()], Next=["pine-evening","pine-ramp"]
        },
        new DialogueStoryEvent("pine-ramp","Rüzgârı Oku",Still("start",0),
            ["Gün ağardı. Haldor kızağı rampanın başına dayadı. “Beş bayrak, beş dönemeç. Bayrağa değdikçe hızlanırsın. Bu kanatla en az {pinebayrak} bayrak ister. Yavaş varırsan uçmaz, düşersiniz.” Gökte uzun bir çağrı duyuldu. Çığ cevap verdi."],
            [new("ride","Kızağa bin","",[Mark("pine:ramp")])])
        {
            Details=["{pinesirt}"],
            Requirement=s=>Pending(s) && EveningOver(s) && !Has(s,"pine:ramp"), OneShot=false, CanPostpone=true, ResumeAt=Ridge, Next=["pine-run"]
        },
        new SledRun(),
        new DialogueStoryEvent("pine-crash","Yarım kalan iniş",Still("start",3),
            ["Kızak rampanın ortasında durdu, yan yattı. Çığ burnuna kar kaçınca hapşırdı. Haldor kızağa baktı. “Bir şafağımız daha var. Üçüncüsü yok, anası o kadar beklemez.”"],
            [new("again","Bir gün bekle, yeniden dene","Bütün gün kızağı onardınız. Çığ yardım etti, iki çivi yuttu.",[new CostConsequence(health:-2),Mark("pine:second"),new ClearFlag("pine:track"),new ClearFlag("pine:ramp"),new Wait(24)])])
        { Requirement=s=>RanOut(s) && !Fast(s) && !HuntersOnRidge(s) && !Has(s,"pine:second"), OneShot=false, ResumeAt=Ridge, Always=[new PassTime()], Next=["pine-ramp"] },
        new DialogueStoryEvent("pine-grounded","Üçüncü şafak yok",Still("start",3),
            ["Kızak yine yetişmedi. Gölge sırtın üstünden bir kez daha geçti, bu sefer çağırmadı. Çığ akşama kadar rampanın ucunda bekledi."],
            [new("home","Çığ’ı kulübeye götür","",[Mark("pine:end","grounded")])])
        { Requirement=s=>RanOut(s) && !Fast(s) && !HuntersOnRidge(s) && Has(s,"pine:second"), ResumeAt=Ridge, Next=["pine-nest"] },
        new DialogueStoryEvent("pine-shot","Çığ’ın atkısı",StoryScene.Image($"{Folder}/scarf-in-snow.png"),
            ["Kızak yavaşladı. Çığ kanatlarını açtı, bir karış yükseldi. Tam o anda yay sesi geldi. Haldor yavruyu kucağına aldı. Kırmızı atkı karda her yerden görünüyordu."],
            [new("give","Atkıyı Haldor’a ver","Haldor atkıyı boynuna doladı. “Freya bulutta da görünsün demişti. Göründü.”",[new Lose("shot","Başarısız: Yokuş Yukarı Uçulur · Ayazçam güveni −2")])])
        {
            Details=["Avcıbaşı yaklaştı, yayını indirdi. “Bu… tavuk kadarmış.” Kimse cevap vermedi. Altmış altını almaya da gitmedi.",
                "Fırtınapençe üç gün geçidin üstünde döndü. Üçüncü gece Haldor’un çatısını söktü, içeri baktı, yavrusunu bulamadı ve gitti."],
            Requirement=s=>RanOut(s) && !Fast(s) && HuntersOnRidge(s), ResumeAt=Ridge
        },
        new DialogueStoryEvent("pine-guard","Gölgenin Sahibi",Film("mother"),
            ["Kızak son dönemeçten ok gibi çıktı. Tepene dev bir gölge düştü. Fırtınapençe önce yavrusunu gördü, sonra yavrusunun ipini tutan seni."],
            [new("launch","İpi bırak","İp parmaklarından kaydı. Çığ boşluğa düştü, bir nefes boyunca hiçbir şey olmadı. Sonra anası altından geçti.",[Mark("pine:end","launch")]) { SuccessImage = $"{Folder}/caught-midair.png" },
             new StoryChoice("leap","İpi bırakma, birlikte atla","Anaç ipi havada yakaladı. Ucunda yavrusu, onun ucunda sen vardın. Bütün geçidi yukarıdan gördün. Sonra seni Haldor’un çatısına, pek nazik olmadan bıraktı.",
                [Mark("pine:end","leap"),Finish(Secret,"Uçurumdan Çığ’la birlikte atladın. Fırtınapençe ikinizi de kaldırdı."),new ItemConsequence(() => new Armor("Rüzgâr Çizmeleri",48,1,2,EquipmentSlot.Feet,ItemRarity.Epic))])
                { SuccessImage = $"{Folder}/carried-together.png", Requirement=s=>SledRun.Score(s)==5, Hidden=true },
             new("fight","Çığ’ı kendine çek, silahını al","Çığ bağırdı. Anacın kararsızlığı orada bitti.",[Mark("pine:battle")])])
        {
            Details=["Haldor arkadan bağırdı. “Seni hırsız sanıyor! Ne yapacaksan şimdi yap!”"],
            Requirement=s=>RanOut(s) && Fast(s), ResumeAt=Ridge, OneShot=false,
            Always=[Finish(Flags,"Rampanın ucuna yeterince hızlı vardınız."),Start(Mother)], Next=["pine-battle","pine-flight"]
        },
        new CombatStoryEvent("pine-battle","Fırtınapençe",
            s=>new MiniBossNpc("Fırtınapençe","boss.mountain.stormclaw-matriarch",22+s.Player.Level*2,13,new FighterClass(),0,"Kanat Darbesi")
                { Weapon = new Weapon("talon","Pençe",0,0,6), Traits = EnemyTraits.Large },
            Boss+"idle-v1.png",Boss+"attack-v1.png",[Mark("pine:end","driven"),new ClearFlag("pine:battle")])
        {
            Requirement=s=>Has(s,"pine:battle") && !Has(s,"pine:end"), ResumeAt=Ridge, FleeAllowed=true, FleeClearsFlag="pine:battle",
            // Anaç yalnız yavrusunu istiyor. İpi bırakıp kaçan onu durdurmuyor.
            OnFlee=s=>{ s.Story.SetFlag("pine:end","launch"); s.Story.SetFlag("pine:fled"); }, Next=["pine-fallen"]
        },
        new DialogueStoryEvent("pine-snatched","Gölge geçti",Film("flight"),
            ["İpi bırakıp kendini kara attın. Anaç üstünden geçti, yavrusunu kaptı ve dönüp bakmadı bile."])
        { Requirement=s=>Has(s,"pine:fled") && s.Story.IsActive(Main), Next=["pine-flight"] },
        new DialogueStoryEvent("pine-fallen","Cevap vermeyen dağ",StoryScene.Image($"{Folder}/matriarch-falls.png"),
            ["Fırtınapençe uçurumdan aşağı süzüldü, kanadını toplayamadı. Çığ kenara kadar koştu ve öttü. Dağ bu kez cevap vermedi."])
        { Requirement=s=>End(s)=="driven" && s.Story.IsActive(Main), ResumeAt=Ridge, Next=["pine-nest"] },
        new DialogueStoryEvent("pine-flight","Haldor’la hesap",Film("flight"),
            ["Haldor burnunu çekti. “Şimdi dönecek. Bir şey unutmuştur.” Çığ döndü, Haldor’un şapkasını kapıp gitti. “Dedim.”"],
            [new("pay","Ücretini al · 35 altın","Haldor keseyi verdi, sonra başını kaşıdı. “Şapka ücrete dahil değildi. Olsun.”",[new CostConsequence(gold:Reward),new Settle(true)]),
             new("share","Ücretini kulübeye bırak","“Üç aylığımı bana geri mi veriyorsun?” Haldor sobanın yanına ikinci bir yatak kurdu. “Bu senin. Battaniye yok. Yendi.”",[Mark("pine:bed"),new Settle(false)])])
        {
            Details=["{pinehesap}"],
            Requirement=s=>s.Story.IsActive(Main) && End(s) is ("leap" or "launch"), ResumeAt=Ridge
        },
        new DialogueStoryEvent("pine-nest","İki kişilik kahvaltı",Film("nest"),
            ["{pineyuva}Haldor iki tabak çıkardı. Çığ tabağına bakmadı, pencereye baktı."],
            [new StoryChoice("read","Masalı baştan oku","Üçüncü sayfada uyudu. Uykusunda kanatlarını açtı.",[new Lose("driven","Başarısız: Yokuş Yukarı Uçulur · Ayazçam güveni −2")]) { Requirement=s=>End(s)=="driven", Hidden=true },
             new StoryChoice("stay","Masalı baştan oku","Üçüncü sayfada uyudu. Uykusunda kanatlarını açtı.",[new Lose("grounded","Başarısız: Yokuş Yukarı Uçulur")]) { Requirement=s=>End(s)!="driven", Hidden=true }])
        { Requirement=s=>s.Story.IsActive(Main) && End(s) is ("driven" or "grounded"), ResumeAt=Ridge },
        new DialogueStoryEvent("pine-return","Ertesi sabahlar",Film("flight"),
            ["İki gölge sırtın üstünden geçti. Küçüğünün başında bir şapka vardı."],
            [new("wave","Arkalarından el salla","Haldor yeni şapkasını iki eliyle tuttu.",[new OldWage()]),
             new StoryChoice("rest","Kulübede dinlen","Haldor masal okudu. Üçüncü sayfada ikiniz de uyudunuz.",[CostConsequence.FullHeal()]) { Requirement=s=>Has(s,"pine:bed"), Hidden=true }])
        { Trigger=StoryTrigger.Search(Ridge), OneShot=false, CanPostpone=true, Requirement=s=>Done(s,Main) && End(s) is ("leap" or "launch" or "shelter") },
        new DialogueStoryEvent("pine-visit","Ertesi sabahlar",Film("nest"),
            ["Haldor yeni bir masal kitabı almış. “İçinde kuş yok,” dedi. “Üzülüyor.” Çığ başını kaldırdı, seni tanıdı ve pencereye döndü."])
        { Trigger=StoryTrigger.Search(Ridge), OneShot=false, CanPostpone=true, Requirement=s=>End(s) is ("driven" or "grounded") && !s.Story.IsActive(Main) },
        new DialogueStoryEvent("pine-empty","Ertesi sabahlar",StoryScene.Image($"{Folder}/runway.png"),
            ["Kulübenin çatısı açık, içi kar dolu. Haldor, Borga’nın sığınağına taşınmış. Kapıda okun çıktığı delikten rüzgâr giriyor."])
        { Trigger=StoryTrigger.Search(Ridge), OneShot=false, CanPostpone=true, Requirement=s=>End(s)=="shot" && !s.Story.IsActive(Main) }
    ];

    // Eski sürümde yarım kalan iş akşamdan yeniden başlar. Uçuşu bitmiş olan hesabını görür.
    internal static void Restore(GameSession s)
    {
        if (!s.Story.IsActive(Main) || Has(s,"pine:met") || End(s) is ("leap" or "launch" or "driven")) return;
        foreach (string flag in new[] {"pine:end","pine:track","pine:battle","pine:guide"}) s.Story.Flags.Remove(flag);
        foreach (string id in new[] {Scarf,Hunters,Flags,Mother,Secret}) s.Story.Quest(id).Restore(QuestStatus.NotStarted,[],null,false);
    }

    internal static string Fill(GameSession s, string text) => text
        .Replace("{pinebayrak}", Needed(s) == 3 ? "üç" : "dört")
        .Replace("{pinesirt}", s.Story.Flags.GetValueOrDefault("pine:hunters") switch
        {
            "ridge" => "Karşı sırtta iki karaltı çömelmiş. Biri yayını kaldırdı. Haldor sesini alçalttı. “Geç kaldık. Kaçırdığın her bayrakta bir ok gelir. Sakın yavaşlama.”",
            "gone" => "Karşı sırt boştu. Avcıların ateşinden yalnız ince bir duman kalmıştı.",
            "lured" => "Doğu yamacında iki fener küçülüyordu. Avcılar hâlâ tüy topluyordu.",
            _ => "Karşı sırt boştu. Avcılar yirmi altınla handa bir hafta canavar anlatacaktı."
        })
        .Replace("{pinehesap}", Has(s,"pine:fled") ? "“Yere yatmak iyi fikirdi. Bana sorsan baştan söylerdim.”"
            : s.Story.Flags.GetValueOrDefault("pine:hunters") switch
            {
                "gone" => "“Avcıbaşı kapıya uğradı. Oku kapıdan kendi çıkardı. Üç haftadır uğraşıyordum, meğer çevirmek gerekiyormuş.”",
                "ridge" => "“Kızakta ok aradım. Bir daha avcı varsa önce söyle, yüreğim bir tane.”",
                _ => "“Freya ağlamadığını söylüyor. Mum tütmüş. Mum yanmıyordu.”"
            })
        .Replace("{pineyuva}", End(s) == "driven" ? "“Ben senden anasını getirmeni istedim. Getirdin de.” Haldor keseyi masadan alıp cebine koydu. " : "");

    // Kızağa şafakta binilir.
    private sealed class Evening : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (!EveningOver(s)) return;
            s.AdvanceHours((6 - s.Hour + 24) % 24);
            s.Story.Quest(Flags).Start();
        }
    }

    private sealed class Lose(string end, string summary) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.Story.SetFlag("pine:end", end);
            foreach (string id in new[] {Flags,Mother}.Where(s.Story.IsActive))
                s.Story.Quest(id).Fail(id == Flags ? "Kızak rampanın ucuna yetişemedi." : "Fırtınapençe öldü, Çığ öksüz kaldı.");
            s.Story.Quest(Main).Fail(end switch
            {
                "shot" => "Avcılar sırttayken kızak yavaş kaldı. Çığ vuruldu.",
                "driven" => "Fırtınapençe’yi öldürdün. Çığ kulübede kaldı, bir daha uçmadı.",
                _ => "Kızak iki şafakta da yetişemedi. Çığ kulübede kaldı, bir daha uçmadı."
            });
            if (end != "grounded") s.Living.ChangeReputation("frost", -2);
        }
        public override string Summary => summary;
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.Story.Quest(Mother).Complete("Çığ artık anasının yanında uçuyor.");
            s.Living.ChangeReputation("frost", 2);
            s.Story.Quest(Main).Complete("Çığ’ı anasına kavuşturdun. " + (pay ? $"Haldor {Reward} altın ödedi." : "Ücretini kulübeye bıraktın. Geçitte ÇEVREYİ ARA ile ücretsiz dinlenebilirsin."));
        }
        public override string Summary => "Ayazçam güveni +2 · Tamamlandı: Yokuş Yukarı Uçulur";
    }

    // Eski sürümde yavru geceyi kulübede geçirdiyse ücret ertesi sabaha kalmıştı.
    private sealed class OldWage : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            if (End(s) != "shelter") return;
            s.Story.SetFlag("pine:end", "launch");
            if (!s.Story.HasCompleted("pine-return")) s.Player.Gold += 10;
        }
    }
}
