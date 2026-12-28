using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Tanışma, katılma, ayrılık, uyarı, ihanet ve ölümden sonraki sahneler. Ateş başı CompanionScenes.Camp.cs içindedir.
public static partial class CompanionScenes
{
    private const string Rooms = "assets/final-production-v6/rooms/", Echo = "assets/final-production-v6/echoes/";
    internal const string Edda = CompanionCatalog.Edda, Yurien = CompanionCatalog.Yurien;

    internal static StoryChoice Say(string id, string label, string answer, params StoryConsequence[] results) => new(id, label, answer, results);
    internal static TrustConsequence Trust(string who, int amount, string key) => new(who, amount, key);
    internal static CompanionConsequence Do(Action<Companions> run, string summary = "") => new(run, summary);
    internal static CompanionConsequence Mark(string key, string value = "1") => new(x => x.Mark(key, value));
    // Tanışma sahnesinin her seçimi önce tanışmayı yazar, güven ondan sonra işler.
    private static CompanionConsequence Met(string id) => Do(x => x.Offer(id));
    internal static bool With(GameSession s, string id) => s.Companions.Find(id).Walks;
    internal static bool Around(GameSession s, string id) => s.Companions.Find(id).Around;
    internal static bool Both(GameSession s) => Around(s, Edda) && Around(s, Yurien);

    // Haritada ve handa kendiliğinden açılabilen sahneler. StoryCatalog bunları öteki olaylarla birlikte tutar.
    public static StoryEvent[] Events() => [EddaMeets(), EddaJoins(), YurienMeets(), YurienJoins(), AfterFall(), .. CompanionQuests.Events()];

    private static readonly Lazy<Dictionary<string, CompanionScene>> Known = new(() =>
        Events().OfType<CompanionScene>().Concat(Partings()).Concat(Talks.Select(x => x.Scene)).Concat(Notebook()).ToDictionary(x => x.Id));
    public static CompanionScene? Find(string id) => Known.Value.GetValueOrDefault(id);
    public static IEnumerable<CompanionScene> All => Known.Value.Values;

    // ---------------------------------------------------------------- Edda

    // Kızılburç’tan çıkan her yol buradan geçer, enkaza da buradan sapılır.
    public static readonly HexCoordinate WreckTurn = new(2, 0);

    private static CompanionScene EddaMeets() => new("companion-edda-meet", "Dokuz kâse", Echo + "yol-agzi.png",
        [
            "Kervan enkazına ayrılan yolun başında küçük bir ateş yanıyor. Başında zırhlı, kır saçlı bir kadın oturuyor. Önüne dokuz kâse dizmiş, hepsine çorba koymuş. Kendine koymamış.",
            "Kadın|Beck.\nElindeki defterden bir ad okudu, cevap bekliyor. Kimse cevap vermiyor.\nKadın|Corwin.\nYine ses yok. Defterde dokuz ad yazıyor.",
            "Kadın|Dokuz kişi bekliyorum, hiçbiri gelmedi. Sen onlardan değilsin. Yine de otur istersen, çorba soğuyor.",
            "Edda|Ben Edda Hale, Kızılburç’ta yol çavuşuyum. Karlar erirken bu yola dokuz askerimi yolladım. Sonra yol ortadan kayboldu. Askerlerim de onunla birlikte kayboldu.",
            "Edda|Kışla, “Böyle bir devriye hiç olmadı,” diyor. Ama adlarını bu deftere kendi elimle yazmışım. En kötüsü de şu, hiçbirinin yüzünü hatırlamıyorum."
        ],
        Say("map", "Haritandaki silinen yolu göster", "Haritaya uzun süre baktı. “Demek o yol gerçekten vardı. Herkes bana delirdin dedi. Ben de inanmaya başlamıştım.”", Met(Edda), Trust(Edda, 6, "meet")),
        Say("bowl", "Bir kâse al, yanına otur", "“O Merek’in kâsesi. Çorbanın soğuğunu hiç içmezdi.” Sonra şaşırıp durdu. “Yüzünü hatırlamıyorum ama bunu hatırladım.”", Met(Edda), Trust(Edda, 8, "meet")),
        Say("names", "Adları onunla birlikte oku", "Dokuz adı birlikte okudunuz. Sonuncusunda sesi titredi. Sonra tencerenin dibini kazıyıp sana uzattı. “Al, en iyi yeri burasıdır.”", Met(Edda), Trust(Edda, 8, "meet")))
    {
        Trigger = StoryTrigger.Pass(WreckTurn),
        Requirement = s => s.Story.HasFlag("archive:source") && s.Companions.Find(Edda).State == CompanionState.Unmet && !s.Story.IsFinished,
        Next = ["companion-edda-join"]
    };

    private static CompanionScene EddaJoins() => new("companion-edda-join", "Üç şart", Echo + "yol-agzi.png",
        [
            "Edda|Sen silinen yolları arıyorsun. Ben de o yollardan birinde kaybolan dokuz askerimi arıyorum. Birlikte gidelim.",
            "Edda|Üç şartım var. Kimsenin malını çalma. Verdiğin sözü tut. Bir de çorbaya karışma, çorbayı ben yaparım.",
            "Dokuz kâseyi iç içe koyup çantasına kaldırıyor. Çekicini sırtına alıyor ve cevabını bekliyor."
        ],
        Say("join", "Üç şartı da kabul et", "“Anlaştık. Kâseleri de sen yıkarsın.”", Do(x => x.Join(Edda), "Edda sana katıldı")) with
        { Requirement = s => s.Companions.JoinBlock(Edda) is null, RequirementText = "Önce açık suç hesabını kapat" },
        Say("later", "Şimdi olmaz", "“Kızılburç kapısında olurum. Her sabah yedide orada askerlerimin adlarını okurum. Fikrin değişirse gel.”", Do(_ => { }, "Edda Kızılburç kapısında bekleyecek")))
    {
        Requirement = s => s.Story.HasCompleted("companion-edda-meet") && s.Companions.Find(Edda).State == CompanionState.Offered,
        ResumeAt = WreckTurn
    };

    // ---------------------------------------------------------------- Yurien

    private static CompanionScene YurienMeets() => new("companion-yurien-meet", "Etiketler", Rooms + "01/han-bg.png",
        [
            "Vark’ın rafındaki bütün şişelerin boynuna birer kâğıt bağlanmış. Tezgâhın ucunda örgülü saçlı bir elf oturmuş, bir kâğıt daha yazıyor.",
            "Elf|Bu sirke, bu da sirke. Şu eskiden elma şarabıymış ama çok beklemiş, o da sirke olmuş. Üstüne yazdım, kimse şarap sanıp içmesin.",
            "Vark|Adı Yurien, hekimmiş. Üç gündür handa ne varsa üstüne adını yazıyor. Merdivene bile “Merdiven” yazdı.\nYurien|Bir gün karanlıkta yanlış şişeye uzanırsanız bana teşekkür edeceksiniz.",
            "Üst kattan bir çığlık geliyor. Handa kalan bir ailenin oğlu ateşler içinde titriyor. Yurien çantasını kapıp merdiveni koşarak çıkıyor.",
            "Çantasından aynı renkte iki şişe çıkarıyor. Üstlerindeki kâğıtlar yağmurda silinmiş, hangisi ilaç belli değil. Yurien iki şişeye bakıp donup kalıyor. Çocuk hâlâ titriyor."
        ],
        new StoryChoice("smell", "Şişeleri kokla", "Biri nane, öteki tuz kokuyordu. Nane kokanı verdin. Çocuk içti, biraz sonra titremesi geçti.", [Met(Yurien), Trust(Yurien, 6, "meet")])
        {
            Check = new StoryCheck(BackgroundStat.Wisdom, 11),
            FailureText = "Kokularını ayıramadın. “Hangisi naneli?” diye sordun. Sesini duyunca Yurien kendine geldi ve doğru şişeyi açtı.",
            Failure = [Met(Yurien), Trust(Yurien, 4, "meet")]
        },
        Say("name", "Omzuna dokun, adını söyle", "“Yurien,” dedin. Birden kendine geldi. Şişeleri kokladı ve doğru olanı çocuğa içirdi. Odadakiler bir şey fark etmedi ama sen ne kadar korktuğunu gördün.", Met(Yurien), Trust(Yurien, 8, "meet")),
        Say("herb", "Çantandaki Şifalı Ot’u ver", "Otu ezip suyla çocuğa içirdin. Ateşi düşmeye başladı. Yurien iki şişeyi de çantasına geri koydu. Elleri hâlâ titriyordu.",
            Do(x => x.SpendHerb(), "−1 Şifalı Ot"), Met(Yurien), Trust(Yurien, 7, "meet")) with
        { Requirement = s => s.Companions.Herb is not null, RequirementText = "Çantanda Şifalı Ot yok" })
    {
        Trigger = StoryTrigger.Inn("greenford"),
        Requirement = s => s.Story.HasFlag("archive:source") && s.Companions.Find(Yurien).State == CompanionState.Unmet && !s.Story.IsFinished,
        Next = ["companion-yurien-join"]
    };

    private static CompanionScene YurienJoins() => new("companion-yurien-join", "Merdiven", Rooms + "01/han-bg.png",
        [
            "Çocuk uyudu. Yurien, üstünde “Merdiven” yazan basamakta oturuyor.\nYurien|Donup kaldığımı gördünüz ama nedenini sormadınız. Teşekkür ederim.",
            "Yurien|Bir vadi arıyorum, hiçbir haritada yok. Savaşta çocuklar oradan kaçardı. Vark, silinmiş yolları görebildiğinizi söyledi. Belki o vadiyi de bulursunuz.",
            "Yurien|Sizinle gelmek isterim. Yalnız bilin, silahsız birini korkutursanız susmam. Üstelik uzun konuşurum."
        ],
        Say("join", "Yola birlikte çıkalım", "“Önce çantanıza bakayım. Bu bildiğimiz kekik. Şifalı ot diye mi taşıyordunuz?” Güldü ve üstüne “Kekik” yazdı.", Do(x => x.Join(Yurien), "Yurien sana katıldı")) with
        { Requirement = s => s.Companions.JoinBlock(Yurien) is null, RequirementText = "Önce bir Yol Taşı uyanmalı" },
        Say("later", "Seni burada bulurum", "“Bir Yol Taşı uyanınca gelin. O vadinin yolu ancak o zaman görünür. Beni burada, sirke rafının yanında bulursunuz.”", Do(_ => { }, "Yurien handa bekleyecek")))
    {
        Requirement = s => s.Story.HasCompleted("companion-yurien-meet") && s.Companions.Find(Yurien).State == CompanionState.Offered,
        ResumeAt = StoryCatalog.Greenford
    };

    // ---------------------------------------------------------------- Kuleden düşüşten sonra

    // Yoldaşlar düşüşü yukarıdan gördü, aşağıya koştu. Süvari’yi görmediler, diriltmeye karışmadılar.
    private static CompanionScene AfterFall() => new("companion-after-fall", "Merdivenden inenler", "assets/final-production-v6/story/cinematics/main-story/pixel/gate.png",
        ["{dususu-goren}", "{suvariyi-sormak}"],
        Say("rider", "Atlı biri beni kurtardı", "{suvari-cevap}"),
        Say("quiet", "Sonra anlatırım. Vaelor bekliyor", "{sus-cevap}"))
    {
        Requirement = s => s.Story.FatebreakerGranted && s.Companions.Party.Count > 0
    };

    // ---------------------------------------------------------------- Uyarı, ayrılık, ihanet, ölüm

    private static CompanionScene[] Partings() =>
    [
        new("edda-warn", "Bir kez uyarırım", CompanionScene.Camp,
            [
                "Edda sessizce ateşin karşısına oturuyor. Yüzü çok ciddi.",
                "Edda|Sana üç şartım vardı, birini bozdun. Arkandan iş çevirmem, o yüzden yüzüne söylüyorum.",
                "Edda|Bir suçunu daha görürsem seni nöbetçiye kendim anlatırım. İstemeyerek yaparım ama yaparım."
            ],
            Say("promise", "Bir daha olmayacak", "“Bunu unutmayacağım,” dedi. Sana inanmak istediği belliydi.", Trust(Edda, 4, "warn-answer")),
            Say("need", "Mecburdum", "“Herkes öyle der. Yakaladığım hırsızların yarısı mecburdu.”"))
        { Requirement = s => Around(s, Edda) && s.Companions.Has("edda:warned") },

        new("edda-betray", "Edda gitmiş", CompanionScene.Camp,
            [
                "Sabah Edda’nın yatağı toplanmış. Verdiğin bütün eşyaları battaniyesinin üstüne dizmiş, hiçbirini almamış.",
                "Kâsenin altına bir kâğıt bırakmış. Yazısı düzgün, satırları cetvelle çizilmiş gibi.",
                "Edda|“Seni uyarmıştım. Nöbetçiye gidip gördüğümü anlattım. Kaçarsan peşinden gelmem. Teslim olursan kapıda seni beklerim. Çorban ocakta.”"
            ],
            Say("read", "Kâğıdı katla", "Ocaktaki çorba hâlâ sıcaktı.", Do(x => x.Testify())))
        { Requirement = s => Around(s, Edda) && s.Companions.Has("edda:betrays"), Absent = Edda },

        new("edda-leave", "Edda ayrılıyor", CompanionScene.Camp,
            [
                "Edda|Seni çok düşündüm. Artık sana güvenemiyorum. Güvenmediğim biriyle yola çıkmam.",
                "Dokuz kâsesini toplayıp çantasına koyuyor. Senin kâseni ocağın yanında bırakıyor."
            ],
            Say("go", "Yolun açık olsun", "“Senin de,” dedi ve arkasına bakmadan gitti.", Do(x => x.Break(x.Find(Edda)), "Edda ayrıldı ve geri dönmeyecek")))
        { Requirement = s => Around(s, Edda) && s.Companions.Find(Edda).Trust < Companions.BreakTrust },

        new("yurien-warn", "Yanlış çıkan kâğıtlar", CompanionScene.Camp,
            [
                "Yurien küçük bir kâğıda bir şey yazıyor, okuyor, ateşe atıyor. Sonra yeni bir kâğıt alıyor.",
                "Yurien|Her şeyin üstüne ne olduğunu yazarım, bilirsiniz. Sizin için “İyi biri” yazdım. Son yaptıklarınızdan sonra doğru mu, emin değilim.",
                "Yurien|Ben bir gece sessizce çekip gidebilirim. Bunu daha önce yaptım, hâlâ pişmanım. Bir daha yapmak istemiyorum. Bana bunu yaptırmayın."
            ],
            Say("ask", "Orada ne yazmasını isterdin?", "Uzun uzun baktı. “Merhametli,” dedi. “Umarım yakında gerçekten yazabilirim.”", Trust(Yurien, 4, "warn-answer")),
            Say("shrug", "Yolda böyle şeyler olur", "“Yol kimseye kötülük yaptırmaz,” dedi. “İnsan kendi seçer.”"))
        { Requirement = s => Around(s, Yurien) && s.Companions.Find(Yurien).Trust < Companions.WarnTrust },

        new("yurien-leave", "Boş yatak", CompanionScene.Camp,
            [
                "Sabah Yurien yok. Gitmeden önce çantandaki her şeyin üstüne ne olduğunu yazmış. “Azık.” “Sargı.” “İğne, dikkat, batar.”",
                "Kendi yattığı yere de bir kâğıt bırakmış. Üstünde “Özür dilerim, kalamadım,” yazıyor."
            ],
            Say("keep", "Kâğıdı cebine koy", "Mürekkebi daha kurumamıştı. Çok uzaklaşmış olamazdı ama peşinden gitmedin.", Do(x => x.Break(x.Find(Yurien)), "Yurien ayrıldı ve geri dönmeyecek")))
        { Requirement = s => Around(s, Yurien) && s.Companions.Find(Yurien).Trust < Companions.BreakTrust, Absent = Yurien },

        new("edda-grave", "Edda’nın mezarı", CompanionScene.Camp,
            [
                "Mezarın taşlarını kendi ellerinle dizdin. Çekicini başucuna diktin, sapını onun sevdiği gibi kuzeye çevirdin.",
                "Çantasından dokuz askerinin kâseleri çıktı. En altta onuncu bir kâse daha vardı. İçine senin adını kazımış. Bunu sana hiç söylememişti.",
                "{mezarda-yurien}"
            ],
            Say("roll", "Adını yüksek sesle oku", "“Edda Hale,” dedin ve biraz bekledin. Cevap gelmedi. Defterinin son satırına onun adını sen yazdın."),
            Say("soup", "Dokuz kâseye çorba koy", "Onun yaptığı gibi dokuz kâseye çorba koydun, kendine koymadın. Tencerenin dibindeki en sevdiği yeri mezarının başına bıraktın."))
        { Requirement = s => s.Companions.Find(Edda).State == CompanionState.Dead },

        new("yurien-grave", "Etiketsiz", CompanionScene.Camp,
            [
                "Yurien’in yüzü sakin. Yüzyıllardır ilk kez hiçbir şey için acele etmiyor.",
                "Cebinden yolda yazdığı onlarca küçük kâğıt çıktı. “İyi su.” “Kaygan taş.” Birinde senin adın var. Altına “Dost” yazmış.",
                "{mezarda-edda}"
            ],
            Say("chair", "Başında bir yer boş bırak", "Şifahanelerdeki gibi yanında bir yer ayırdın ve sabaha kadar sen oturdun. Yalnız kalmadı."),
            Say("label", "Taşa bir kâğıt bağla", "Kâğıda “Yurien Aevaris. Hastasını hiç yalnız bırakmadı,” yazdın. Yağmurda silinecek. O zaman yenisini yazarsın."))
        { Requirement = s => s.Companions.Find(Yurien).State == CompanionState.Dead }
    ];

    private static bool Gone(GameSession s, string id) => s.Companions.Find(id).State == CompanionState.Dead;

    // Sahnenin kimlerle oynandığına göre değişen satırlar. Orada olmayan kişi konuşmaz.
    public static string Fill(GameSession s, string text)
    {
        if (!text.Contains('{')) return text;
        bool edda = With(s, Edda), yurien = With(s, Yurien);
        string Pick(string both, string onlyEdda, string onlyYurien) => edda && yurien ? both : edda ? onlyEdda : onlyYurien;
        text = text.Replace("{dususu-goren}", Pick(
                "Edda ile Yurien merdivenden koşarak geliyor.\nEdda|Dört yüz on iki basamak indim. Sen yukarıdan düştün. Nasıl ayaktasın?\nYurien nabzına iki kez bakıyor.\nYurien|Kalbiniz durmuştu, yukarıdan gördük. Bir şey söyleyin lütfen, iyi olduğunuzu bileyim.",
                "Edda merdivenden koşarak geliyor. Miğferi elinde.\nEdda|Dört yüz on iki basamak indim. Sen yukarıdan düştün. Nasıl ayaktasın?\nEdda|Seni de kaybettim sandım. Adını kayıp askerlerimin yanına yazacaktım.",
                "Yurien merdivenden koşarak geliyor, yanına çöküp nabzına iki kez bakıyor.\nYurien|Kalbiniz durmuştu, eminim. Dört yüz yıldır hekimim. Duran bir kalbin yeniden attığını hiç görmedim.")
            ).Replace("{suvariyi-sormak}", Pick(
                "Edda|Üstündeki bu zırhı sana kim giydirdi?\nYurien|Ben de böylesini ilk kez görüyorum.",
                "Edda|Üstündeki bu zırh kimin? Kışlada böylesi yok. Başka hiçbir yerde de görmedim.",
                "Yurien|Üstünüzdeki bu zırhı ben giydirmedim. Bağları çok eski usul. Ben gelmeden önce burada kim vardı?")
            ).Replace("{suvari-cevap}", Pick(
                "“Yerde nal izi yok,” dedi Edda. “Ama burası at kokuyor,” dedi Yurien. İkisi de sana inandı ve başka soru sormadı.",
                "Çevreyi iki kez dolaştı. “Yerde nal izi yok,” dedi. “Yine de sana inanıyorum.”",
                "Havayı kokladı. “Burada gerçekten bir at varmış. Çok uzaktan gelmiş.” Başka soru sormadı.")
            ).Replace("{sus-cevap}", Pick(
                "Edda çekicini sıkıca kavradı. “Bu sefer önce ben girerim,” dedi. Yurien çantasını kapattı. “Dönüşte de merdivenden ineriz,” dedi.",
                "“O beklesin. Bu sefer kapıdan önce ben girerim,” dedi ve çekicini kavradı.",
                "“Peki. Ama bu akşam nabzınıza üç kez daha bakacağım. İtiraz istemem.”")
            ).Replace("{mezarda-yurien}", Around(s, Yurien)
                ? "Yurien mezarın başına bir kâğıt bağlıyor. Üstünde “Kapıyı hiç bırakmadı,” yazıyor."
                : "Yoklama defterinde dokuz adın altında boş bir satır var. Hep orada dururmuş.")
            .Replace("{dunn-haber}", s.Companions.Has("roll:warned")
                ? "Genç ikide bir dönüp rıhtımın girişine bakıyor. Ayağının dibinde bağlı bir bohça var. Birinin onu aradığını duymuş, kaçmaya hazırlanıyor."
                : "Genç sizi daha görmedi. Yazarken dudakları kıpırdıyor. Kendi kendine birtakım adlar sayıyor.")
            .Replace("{dunn-soru}", Gone(s, Edda)
                ? "Edda’nın öldüğünü söylüyorsun. Ne kadarını anlatırsan anlat, genç hepsini yüzünden okuyor.\nDunn|Her sabah yedide adlarımızı okurdu. Yağmurda bile okurdu."
                : "Edda’nın Kızılburç kapısında olduğunu söylüyorsun.\nDunn|Hâlâ her sabah adlarımızı okuyor mu? Yağmurda bile mi?\nBaşını sallıyorsun. Dunn gözlerini siliyor, toz kaçtığını söylüyor.")
            .Replace("{ilyra-soru}", Gone(s, Yurien)
                ? "Yurien’in öldüğünü söylüyorsun. Ilyra uzun süre kapıya bakıyor.\nIlyra|Üç yüz otuz sekiz yıl onu bekledim. Şişesi geldiğine göre, demek sonunda o da gelmek istemiş."
                : "Yurien’in Yeşilgeçit’te olduğunu söylüyorsun.\nIlyra|Yine gelmeye cesaret edememiş. Olsun. Bu sefer hiç değilse şişesi geldi.")
            .Replace("{mezarda-edda}", Around(s, Edda)
                ? "Edda|Yurien Aevaris.\nBekliyor, bir daha okuyor. Cevap gelmeyince defterini kapatıyor ve çantasını düzeltmeye başlıyor. Ağladığını sana göstermek istemiyor."
                : "Arbaletinin kirişini gevşettin. O her gece böyle yapar, “O da dinlensin,” derdi.");
        return StoryText.Format(s, text);
    }
}
