using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class TollQuest(string id, string name, string description, string goal)
    : SideQuest(id,name,description,new QuestObjective("bridge","Akhuş Geçidi",goal,BirchFord.Bridge))
{
    public override string KindName => Id == BirchFord.Main ? "BÖLGE" : Id == BirchFord.Secret ? "GİZLİ" : "YAN GÖREV";
}

// İfade, yük ve tarife serbestçe incelenir. Kararı verince dosya kapanır, her kararın kendi sonucu vardır.
public sealed class TollHearing : StoryEvent
{
    private readonly string _answer;
    private readonly string _note;
    public IReadOnlyList<string> Evidence { get; }
    public override IReadOnlyList<StoryChoice> Choices { get; }

    public TollHearing(string id, string title, StoryScene scene, string statement, string cargo, string law,
        string answer, string note, string free, string tax, string hold, params string[] next)
        : base(id,title,scene,[statement])
    {
        Evidence=[statement,cargo,law];
        _answer=answer;
        _note=note;
        Choices=
        [
            new("free","Ücretsiz geçir",free,[]),
            new("tax","Geçiş ücreti al",tax,[]),
            new("hold","Yüke el koy",hold,[])
        ];
        Requirement=s=>s.Story.IsActive(id);
        CanPostpone=true;
        ResumeAt=BirchFord.Bridge;
        Next=next;
    }
    public override StoryOutcome Resolve(GameSession s,StoryChoice choice,D20Roll? roll)
    {
        if (!CanTrigger(s) || Choices.All(c=>c.Id!=choice.Id)) throw new InvalidOperationException("Geçersiz geçiş kararı.");
        bool right=choice.Id==_answer;
        s.Story.SetFlag(Id+":verdict",choice.Id);
        if (right) s.Story.Quest(Id).Complete(_note);
        else s.Story.Quest(Id).Fail((Id==BirchFord.Coffin ? "" : "Defterde yanlış bir satır kaldı. ")+Choices.Single(c=>c.Id==choice.Id).SuccessText);
        if (s.Story.Quests.ContainsKey(Next[0])) s.Story.Quest(Next[0]).Start();
        // Geçirilen tabutun ne taşıdığı ancak akşam anlaşılır.
        bool quiet=right || Id==BirchFord.Coffin;
        return new(quiet,Choices.Single(c=>c.Id==choice.Id).SuccessText+(quiet ? "" : " (Yanlış satır, yevmiyeden −5)"),[],null);
    }
}

// Bir günlük nöbet, dört yolcu. Her yanlış karar yevmiyeden düşer, bazıları başka şeylere de mal olur.
public static class BirchFord
{
    public const string Main="ford-main", Cheese="ford-cheese", Boots="ford-boots", Coffin="ford-coffin", Baron="ford-baron", Secret="ford-secret";
    public const string Folder="assets/final-production-v6/story/cinematics/birch-ford";
    public const int Reward=30, Fine=5, Bribe=20;
    public static readonly FrontierRegion Region=FrontierRegion.All.Single(x=>x.Id=="birch-ford");
    private static readonly string[] Hearings=[Cheese,Boots,Coffin,Baron];
    public static HexCoordinate Bridge => Region.Center;
    public static bool CanRead(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Main).Status==QuestStatus.NotStarted;
    internal static StoryScene Film(string name) => StoryScene.Image($"{Folder}/{name}.png") with { AnimatedSheet=true };
    private static StoryScene Still(string name,int frame) => StoryScene.Image($"{Folder}/{name}.png") with { Still=frame };
    private static string End(GameSession s) => s.Story.Flags.GetValueOrDefault("ford:end","");
    public static bool Right(GameSession s,string id) => s.Story.Quest(id).Status==QuestStatus.Completed;
    public static int Witnesses(GameSession s) => (Right(s,Cheese) ? 1 : 0)+(Right(s,Boots) ? 1 : 0);
    public static int Mistakes(GameSession s) => Hearings.Count(id=>s.Story.Quest(id).Status==QuestStatus.Failed);
    public static int Pay(GameSession s) => Math.Max(0,Reward-Fine*Mistakes(s));
    // Zift taşıyan tabut geçtiyse köprü o akşam yanar.
    private static bool Pitch(GameSession s) => s.Story.Quest(Coffin).Status==QuestStatus.Failed;
    private static bool AtHearing(GameSession s) => s.Story.IsActive(Main) && s.Story.HasCompleted(Baron) && End(s)=="";
    public static bool PashaDead(GameSession s) => End(s)=="burnt";
    private static FlagConsequence Ending(string path) => new("ford:end",path);

    public static Quest[] Quests() =>
    [
        new TollQuest(Main,"Mühür Kimde?","Akhuş Köprüsü üç gündür kapalı. Mabel, baronun kâtibi defteri saymaya gelmeden önce geçişleri doğru yazacak bir günlük nöbetçi arıyor.","Akhuş Geçidi’ndeki köprüye git ve Mabel’le görüş."),
        new TollQuest(Cheese,"Peynirin Deliği","Peynirci Marta, peyniri aşevine götürdüğünü söylüyor ama bunu gösteren pulu bulamıyor.","İfadeyi, yükü ve tarifeyi oku. Marta’nın geçişine karar ver."),
        new TollQuest(Boots,"İki Sol Çizme","Bir kunduracı iki çizmenin de kendisine ait olduğunu söylüyor. Çizmelerin ikisi de sol.","Çizmelerin ne için taşındığını anla ve tarifeyi uygula."),
        new TollQuest(Coffin,"Ağır Cenaze","Siyahlar giymiş iki adam amcalarının tabutunu karşı yakaya geçirmek istiyor.","İfadeyi, yükü ve tarifeyi oku. Tabutun geçişine karar ver."),
        new TollQuest(Baron,"Baronun Kesesi","Baron ağır bir keseyle köprüden geçmek istiyor. Paranın dededen kaldığını söylüyor.","Kesedeki işareti tarifeyle karşılaştır ve kesenin kime ait olduğuna karar ver."),
        new TollQuest(Secret,"Emeklilik Dilekçesi","Köprünün en kıdemli memuru, kaz Müfettiş Paşa, sekiz yıldır maaş almamış. Tanıklar ve köprünün kesesi bunu kanıtladı.","Paşa’nın emeklilik dilekçesine mühür bas.")
    ];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("ford-notice","Akhuş’a günlük köprü nöbetçisi",Film("seal"),
            ["Akhuş Köprüsü bir günlüğüne okuması olan bir nöbetçi arıyor. Geçenlerin yükünü tarifeyle karşılaştırıp karar vereceksin. Yevmiye otuz altın."],
            [new("take","İşi üstlen · köprüde nöbet tut","Hancı bileğine bir bez sardı. “Kaz için.” Günlükteki ROTAYI GÖSTER köprünün yolunu açar.",[new QuestConsequence(Main,QuestChange.Start)])])
        {
            Requirement=CanRead, CanPostpone=true,
            Notice=new("Akhuş Köprüsü üç gündür kapalı, iki yakada da insanlar bekliyor. Köprü açılınca baronun kâtibi defterimizi saymaya gelecek. Yanlış satır bulursa ceza yazıyor. Yeterince bulursa köprüyü barona verecek.\nBenim gözlerim artık tarifeyi seçmiyor. Okuması olan, acele etmeyen bir günlük nöbetçi arıyorum. Geçenin sözünü dinleyecek, yüküne bakacak, tarifeyi okuyacak, sonra karar verecek.\nYevmiyesi otuz altındır, nöbet bitince ödenir. Her yanlış karar için beş altın düşerim, çünkü cezasını köprü ödüyor.\nKöprüde Mabel’i sorun. Kaza elinizi uzatmayın.",
                "Mabel", "Akhuş Geçidi’ndeki köprü · Mabel’le görüş")
            { Margin="Kâğıdın altında perdeli bir ayak izi var.", Voice="Hancı: “Kazın adı Müfettiş Paşa. Rüşvet almaz derler. Ekmek alıyormuş, ona rüşvet demiyorlar.”" }
        },
        new DialogueStoryEvent("ford-arrival","Mühür Kimde?",Film("seal"),
            ["Köprünün iki yakasında insanlar bekliyor. Yaşlı bir kadın, şapkalı bir kazın gagasından köprü mührünü çekmeye çalışıyor. “Müfettiş Paşa,” dedi nefes nefese. “O. Ben Mabel.”"],
            [new("accept","Kabul et · nöbete geç","Paşa mührü masaya bıraktı. Gözünü bırakmadı ama mührü bıraktı.",[])])
        {
            Trigger=StoryTrigger.Arrive(Bridge), CanPostpone=true, OneShot=false, Next=[Cheese],
            Requirement=s=>!s.Story.HasFlag("ford:met") && End(s)=="" && s.Story.Quest(Cheese).Status==QuestStatus.NotStarted && s.Story.Quest(Main).Status is (QuestStatus.NotStarted or QuestStatus.Active),
            Always=[new QuestConsequence(Main,QuestChange.Start),new QuestConsequence(Cheese,QuestChange.Start),new FlagConsequence("ford:met")],
            Details=["“Üç gün önce baronun adamları mührü almaya geldi. Paşa mührü kapıp çatıya çıktı, o günden beri kimseyi geçirmiyor. Kızıyorum ama haklı. Mühür baronda olsaydı bu masada o otururdu.”",
                "“Akşam baronun kâtibi gelip defteri sayacak. Köprüyü almak için bahane arıyor. Vermeyelim.”",
                "“Sırada dört yolcu var. Önce ne dediğini dinle, sonra yüküne bak, sonra tarifeyi oku. Üçü birbirini tutmuyorsa biri yalan söylüyordur. Tarife söylemez, onu ben yazdım.”",
                "“Akşam otuz altının hazır. Her yanlış satır için beş altın düşerim. Bazı yanlışların cezası paradan ağır olur. Yükün altına da bak, üstüne de.”"]
        },

        new TollHearing(Cheese,"1 / 4 · Peynirin Deliği",Film("milk"),
            "“Bu peynir aşevine gidiyor, ücretsiz geçmem lazım. Kırmızı pulum buradaydı.” Marta cebini üç kere ters çevirdi. “Karşıda kırk kişi öğle yemeği bekliyor.”",
            "Bir teker peynir. Deliklerinden birinin kenarı kırmızıya boyanmış. Paşa gagasını o deliğe soktu, ıslak bir pul çıkardı. Pulun üstünde bir kepçe resmi var.",
            "Aşevi erzağı kepçeli kırmızı pulla ücretsiz geçer. Pulsuz yiyecekten iki bakır alınır. Yüke ancak çalıntıysa ya da köprüye zarar verecekse el konur.",
            "free","Peynir aşevine vaktinde yetişti. Marta akşam sana tanıklık edecek.",
            "Marta koşarak geçti, çorba soğumadan yetişti. “Akşam kâtip gelirse tanığın benim.”",
            "Marta iki bakırı bıraktı, dönüp bakmadı. Mabel ıslak pulu masadan kaldırdı. “Bu aşevinin. Yoksuldan geçiş parası almışız.”",
            "Peynir emanet dolabına girdi. O öğle aşevinde kırk kişi çorbasını katıksız içti. Marta öteki köprüye yürüdü.",Boots),
        new TollHearing(Boots,"2 / 4 · İki Sol Çizme",Film("boots"),
            "“Kendi çizmelerim.” Genç kunduracı onları arkasına çekti. “Biri ıslanırsa ötekini giyerim.” Bunu ayaklarına bakarak söyledi.",
            "Çizmelerin ikisi de sol. Birinin tabanında “Borun”, ötekinde “Pip” yazıyor. İçlerinden iki sipariş fişi çıktı, ikisi de kunduracının el yazısıyla. Kendi ayağında üçüncü bir çift var.",
            "Yolcunun kendi eşyası ücretsizdir. Satmaya ya da teslim etmeye götürülen maldan iki bakır alınır. Çalıntı mala el konur.",
            "tax","Kunduracı ücretini ödedi, makbuzunu aldı. Akşam sana tanıklık edecek.",
            "Kunduracı şaşırdı, sonra hızlı hızlı yürüdü. Mabel masada kalan fişleri gösterdi. “Teslim malı. İki bakır eksik yazdık.”",
            "Kunduracı iki bakırı saydı. “Makbuz mu? İlk defa alıyorum. Baronun adamı her gün altı alır, kâğıt vermezdi.” Akşama kadar köprüde kaldı.",
            "“Onları ben diktim!” Kunduracı eli boş döndü. O gün Borun ile Pip köprüden birer ayakları çıplak geçti.",Coffin),
        new TollHearing(Coffin,"3 / 4 · Ağır Cenaze",StoryScene.Image($"{Folder}/coffin.png"),
            "Siyahlı iki adam bir tabut indirdi. Uzun olanı şapkasını çıkardı. “Amcamız Edmund. Karşı yakaya gömülecek.” Kısa olanı başını salladı. “Edgar amca çok iyi adamdı.”",
            "Tabutun çivileri yeni, tahtası eski. Altından koyu, yapışkan bir damla süzülüp köprüye düştü. Paşa damlayı kokladı ve hapşırdı. Çam reçinesi gibi kokuyor.",
            "Cenaze ücretsiz geçer. Tabutta mal taşıyandan iki bakır alınır. Yağ, zift ve barut köprüye sokulmaz, hepsine el konur. Kapak ancak şüphe varsa açtırılır.",
            "hold","Tabuttan dört fıçı zift çıktı. Fıçılarda baronun ambar mührü vardı.",
            "Cenaze köprünün ortasında bir süre durdu, sonra karşıya geçti. Adamlar dönüşte tabutu taşımıyordu. Mezarlık öbür yöndeydi.",
            "İki bakırı hiç itiraz etmeden verdiler. Mabel arkalarından baktı. “Cenazeden para alınca kızmayan ilk kişiler.” Dönüşte tabut yanlarında yoktu.",
            "Kapağı açtırdın. İçinden dört fıçı zift, bir de çakmak taşı çıktı. Adamlar amcalarını bırakıp kaçtı. Mabel fıçının mührünü okudu. “Baronun ambarı.”",Baron),
        new TollHearing(Baron,"4 / 4 · Baronun Kesesi",Film("baron"),
            "Baron kesesini masaya bıraktı. “Dedemden kalma para. Kişisel eşyamdır, ücret ödemem.” Bunu Mabel’e değil, köprüye bakarak söyledi.",
            "Kesedeki her akçenin arkasında bir kaz ayağı damgası var. Kesenin astarına “Akhuş Köprü Sandığı” işlenmiş. Baronun kemerinde boş bir makbuz koçanı sallanıyor.",
            "Kişisel para ücretsizdir. Kaz ayağı damgalı akçe köprünündür, kimin cebinden çıkarsa çıksın emanete alınır. Çalıntı mala el konur.",
            "hold","Köprü sandığından alınan keseyi emanete kilitledin.",
            "Baron keseyi kaptığı gibi arabasına bindi. Mabel içini çekti. “Köprünün kışlık kerestesi gitti.”",
            "Baron iki bakırı güle güle verdi. Mabel paraya baktı. Arkasında kaz ayağı vardı. “Ücreti bize bizim paramızla ödedi.”",
            "Keseyi emanet dolabına kilitledin. Baron ağzını açtı. Paşa da açtı. Baron kapattı.","ford-fire","ford-seized","ford-verdict"),

        new DialogueStoryEvent("ford-fire","Köprünün altındaki duman",StoryScene.Image($"{Folder}/bridge-fire.png"),
            ["Akşamüstü köprünün altından kara bir duman yükseldi. Ziftli fıçılar iki ayağın arasına sıkıştırılmıştı. Paşa çatıda bağırdı, bağırdı. Herkes onun sesine koştu."],
            [new("hat","Şapkayı Mabel’e ver","Mabel şapkanın suyunu sıktı, kurusun diye mührün yanına koydu. “Ona yüzme bilir derdim. Ateşi söylemeyi unutmuşum.”",[new Lose("burnt","Başarısız: Mühür Kimde? · Akhuş güveni −3")]) { SuccessImage = $"{Folder}/hat.png" }])
        {
            Details=["Köprüdeki yolcuları indirdiniz. İki kemer kurtuldu, ortadaki çöktü. Paşa son yolcu inene kadar yerinden kalkmadı.",
                "Mabel gece boyunca suya seslendi. Sabah kıyıda yalnız küçük bir şapka vardı. Baronun kâtibi o gün hiç gelmedi. Sayılacak köprü kalmamıştı."],
            Requirement=s=>AtHearing(s) && Pitch(s), ResumeAt=Bridge
        },
        new DialogueStoryEvent("ford-seized","Üç yanlış satır",Still("seal",3),
            ["Akşam baronun kâtibi defteri açtı, parmağıyla saydı. “Peynir. Çizme. Kese. Üç yanlış satır.” Gülümsedi. “Köprü bu akşamdan sonra baronundur.”"],
            [new("key","Mabel’in anahtarı bırakmasını izle","Anahtarı masaya koydu, kırk yıllık şalını topladı. Paşa kâtibin elini ısırdı. Bu bir şeyi değiştirmedi ama iyi geldi.",[new Lose("seized","Başarısız: Mühür Kimde? · Akhuş güveni −2")])])
        { Requirement=s=>AtHearing(s) && !Pitch(s) && Mistakes(s)>=3, ResumeAt=Bridge },
        new SkillCheckStoryEvent("ford-verdict","Hesap günü",StoryScene.Image($"{Folder}/clerk.png"),
            ["Akşam baronun kâtibi defteri açtı. Köprü sandığında sekiz yıllık bir açık var. “Demek Mabel çalmış,” dedi. “Köprü barona geçer.” Paşa gagasıyla bir sayfa geri çevirdi."],
            [
                new StoryChoice("audit","Keseyi ve iki tanığı masaya getir","Marta aşevini, kunduracı her gün verdiği altı bakırı anlattı. Sen keseyi açtın, kaz ayaklı akçeler deftere döküldü. Kâtip sekiz yıllık borcu kendi eliyle yazdı.",[Ending("audit"),new QuestConsequence(Secret,QuestChange.Start)])
                    { Requirement=s=>Witnesses(s)==2 && Right(s,Baron), Hidden=true },
                new StoryChoice("argue","Açığı baronun kapattığını kanıtla","Açığın tarihleri baronun geçtiği günlerle aynıydı. Kâtip defteri kapattı. “Kereste parası yarın gelir.” Geldi.",[Ending("repair")])
                    { Check=new StoryCheck(BackgroundStat.Charisma,15,BackgroundStat.Intelligence,s=>2*Witnesses(s)+(Right(s,Baron) ? 2 : 0)+(Right(s,Coffin) ? 1 : 0)),
                      FailureText="Kâtip iki tarihi karıştırdığını yakaladı ve defteri kapattı. Köprü Mabel’de kaldı ama kereste parası çıkmadı. Bu kış da yamayla geçecek.", Failure=[Ending("patch")] },
                new("take","Yirmi altını al, açığı Mabel’e yaz","Kâtip keseyi eline bıraktı. Mabel anahtarı masaya koydu ve bir şey sormadı. Paşa seninle göz göze gelmedi.",[new CostConsequence(gold:Bribe),new Lose("bribe","Başarısız: Mühür Kimde? · Akhuş güveni −3")])
            ])
        { Details=["Kâtip seni kenara çekti, avucunda küçük bir kese vardı. “Yirmi altın. Açığı Mabel’e yazarız, sen de yoluna gidersin. Kaz okuma bilmiyor nasılsa.”"],
          Requirement=s=>AtHearing(s) && !Pitch(s) && Mistakes(s)<3, ResumeAt=Bridge, CanPostpone=true, Next=["ford-pension","ford-close"] },
        new DialogueStoryEvent("ford-pension","Emeklilik Dilekçesi",Film("retire"),
            ["Mabel sekiz yıllık maaşı saydı. Paşa bir somun seçti, geri kalanını gagasıyla aşevinin kutusuna itti. Sonra şapkasını sana uzattı."],
            [new("sign","Dilekçeye mühür bas","Paşa şapkayı geri aldı. Meğer altındaki mührü veriyormuş.",
                [new ItemConsequence(()=>new Armor("Paşa'nın Mührü",38,.1,2,EquipmentSlot.Accessory,ItemRarity.Epic)),
                 new QuestConsequence(Secret,QuestChange.Complete,note:"Paşa sekiz yıllık maaşını alıp emekli oldu. Parayı aşevine bağışladı, mührünü sana verdi.")])])
        { Requirement=s=>s.Story.IsActive(Secret), ResumeAt=Bridge, Next=["ford-close"] },
        new DialogueStoryEvent("ford-close","Paydos",Still("retire",3),
            ["Köprü açıldı, iki yaka birbirine karıştı. Mabel masanın çekmecesinden bir kese çıkardı. “Parmakların tam mı?”"],
            [new("paid","Yevmiyeni al · {fordyevmiye} altın","{fordhesap}",[new Wage(),new Settle(true)]),
             new("share","Yevmiyeni aşevine bırak","Mabel keseyi peynirci Marta’nın sepetine koydu. “Köy hanında yatağının parasını da ben veririm. Paşa’ya sorma, vermem der.”",[new FlagConsequence("ford:bed"),new Settle(false)])])
        { Requirement=s=>s.Story.IsActive(Main) && End(s) is ("audit" or "repair" or "patch") && !s.Story.IsActive(Secret), ResumeAt=Bridge },
        News("audit","Hancı kapıyı açtı. “Emekli oldu diyorlar.” Paşa, aşevi sırasında öne geçen birinin paçasına asılıyordu. “Ona söyleyen olmamış.”",new ItemConsequence(()=>new Consumable("Yol Azığı",3,.3,5))),
        News("repair","Köprünün yeni tahtaları gıcırdamıyor. Paşa, haber vermeden geçenlerin arkasından koşmaktan yorulmuş. Bu gece odan köyden.",CostConsequence.FullHeal()),
        News("patch","Köprünün çürük tahtasının üstüne bir kapı çakmışlar. Hancı tokmağını gösterdi. “Geçmeden önce vuruyorsun.”"),
        News("bribe","Hancı sana kâtipten gelen bir makbuz uzattı. “Sus payı, yirmi altın. Şahit, bir kaz.” Geçiş artık altı bakır. Parayı baron topluyor, köprüyü kimse onarmıyor."),
        News("seized","Geçiş altı bakır olmuş. Hancı kapıdaki kaşıkları gösterdi. “Merrin yeni yolcuya kaşık asmıyor. Yeni yolcu gelmiyor.”"),
        News("burnt","Köprünün ortası halatla bağlanmış, yükler kayıkla geçiyor. Hancı tezgâhın altından küçük bir şapka çıkardı, tozunu alıp yerine koydu.")
    ];

    private static StoryEvent News(string path,string text,params StoryConsequence[] effects) =>
        new DialogueStoryEvent("ford-news-"+path,"Köprüden haber",path is "burnt" ? StoryScene.Image("assets/final-production-v6/rooms/05/muhur-bg.png") : Still("retire",3),[text],
            [new("listen","Hancıyı dinle",path is "burnt" ? "Mabel suyun kenarına her akşam bir somun bırakıyormuş. Sabaha kalmıyormuş." : path is "bribe" or "seized" ? "Mabel’in penceresi köprüye bakıyor. Perdesi kapalı."
                : "Mabel yeni ilanı duvara asmış. “Köprüye bekçi aranıyor. Uçabilen tercih edilir.”",effects)])
        { Trigger=StoryTrigger.Inn(Region.Settlement!.LocationId), Requirement=s=>s.Story.Quest(Main).Status is (QuestStatus.Completed or QuestStatus.Failed) && End(s)==path };

    internal static string Fill(GameSession s,string text) => text
        .Replace("{fordyevmiye}",Pay(s).ToString())
        .Replace("{fordhesap}",Mistakes(s) switch
        {
            0 => "“Tek yanlış satır yok. Kırk yıldır bu masadayım, benim bile bir tane vardı.”",
            1 => "“Bir yanlış satır, beş altın eksik. Köprü ayakta. Ben bu hesaba razıyım.”",
            _ => "“İki yanlış satır. Köprü ayakta ama senin yüzünden değil, kazın yüzünden.”"
        });

    private sealed class Lose(string path,string summary) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            s.Story.SetFlag("ford:end",path);
            s.Living.ChangeReputation("birch",path is "seized" ? -2 : -3);
            s.Story.Quest(Main).Fail((path switch
            {
                "burnt" => "Zift taşıyan tabutu geçirdin. Köprünün ortası yandı, herkesi uyandıran Paşa öldü.",
                "seized" => "Defterde üç yanlış satır çıktı. Köprü baronun oldu.",
                _ => "Kâtibin yirmi altınını aldın, açık Mabel’e yazıldı. Köprü baronun oldu."
            })+" Sonrasını Akhuş Köyü hanında dinleyebilirsin.");
        }
        public override string Summary => summary;
    }

    private sealed class Wage : StoryConsequence
    {
        private int _gold;
        public override void Apply(GameSession s) => s.Player.Gold+=_gold=Pay(s);
        public override string Summary => $"+{_gold} altın";
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        private int _trust;
        public override void Apply(GameSession s)
        {
            _trust=End(s)=="patch" ? 1 : 2;
            s.Living.ChangeReputation("birch",_trust);
            string note=End(s) switch {
                "audit"=>"Nöbeti bitirdin, köprünün hesabını kanıtladın. Paşa sekiz yıllık maaşını alıp emekli oldu.",
                "repair"=>"Nöbeti bitirdin. Baronun açığını kanıtladın, köprünün kerestesini o ödedi.",
                _=>"Nöbeti bitirdin ama baronun açığını kanıtlayamadın. Köprü bu kış da yamalı."
            };
            s.Story.Quest(Main).Complete(note+(pay ? $" Mabel {Pay(s)} altın ödedi." : " Yevmiyeni aşevine bıraktın. Akhuş Köyü hanında oda parası ödemezsin.")+" Haberleri köy hanında dinleyebilirsin.");
        }
        public override string Summary => $"Akhuş güveni {_trust:+#;−#} · Tamamlandı: Mühür Kimde?";
    }
}
