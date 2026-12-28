using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Ateş başında açılan bir konuşma. Who boşsa ikisi birden konuşur.
public sealed record CampTalk(string Who, int Trust, CompanionScene Scene, Func<GameSession, bool>? When = null);

public static partial class CompanionScenes
{
    private static CompanionScene Fire(string id, string title, string[] pages, params StoryChoice[] choices) => new(id, title, CompanionScene.Camp, pages, choices);
    // Defteri okumadan duyulamayacak konuşma.
    private static CompanionScene Secret(string id, string title, string[] pages, params StoryChoice[] choices) => new(id, title, CompanionScene.Camp, pages, choices) { AfterNotebook = true };
    private static QuestConsequence Begin(string quest) => new(quest, QuestChange.Start);
    private static bool Read(GameSession s) => Echoes.Heard(s.Story, 6);
    // Defteri okuyan bilir. Orada olmayana sen göstermeden kimse bir şey bilmez.
    private static bool Knows(GameSession s, string id) => s.Companions.Has(id + ":knows");
    private static CompanionConsequence Knows(string id) => Mark(id + ":knows");
    private static CompanionConsequence Stance(string stance) => Do(x => x.Decide(stance));

    // Sıra önemlidir: bir gecede kişi başına yalnız ilk uygun konuşma açılır.
    public static readonly CampTalk[] Talks =
    [
        // ---- Edda ----
        new(Edda, 0, Fire("edda-count", "Sayım",
            [
                "Edda çantanı boşaltmış, eşyalarını yere dizmiş. Sana sormamış ama hepsini silip temizlemiş.",
                "Edda|Eşyalarını saydım. Bir battaniye var, iki yerinden delik. Üç azık var, biri taş gibi olmuş. Sol çizmenin bağı da kopmak üzere.",
                "Edda|Kusura bakma, saymadan duramıyorum. Dokuz askerimi kaybettiğimi de sayınca anladım. Çizmenin bağını değiştir."
            ],
            Say("thanks", "Bağı hemen değiştir", "“İyi. Bir eksik kapandı,” dedi. Defterine küçük bir çizgi çekti ve hafifçe gülümsedi.", Trust(Edda, 4, "count")),
            Say("joke", "Beni de saydın mı?", "“Saydım. Bir kişi, biraz dağınık.” Bir süre düşündü. “Ama eksiğin yok.”", Trust(Edda, 5, "count")))),
        new(Edda, 25, Fire("edda-roll", "Yedi yoklaması",
            [
                "Şafak vakti Edda ayakta, sırtı ateşe dönük. Kısık sesle dokuz ad okuyor. Beck. Corwin. Dunn. Holloway. Joran. Loxley. Merek. Sella. Yates.",
                "Edda|Uyandırdım seni, kusura bakma. Kaybolan askerlerimin adları. Her sabah okurum. Okumazsam birini daha unuturum diye korkuyorum.",
                "Edda|Kışla, böyle bir devriye hiç olmadı diyor. Kızılburç’taki maaş defterine bakmam gerek. Yalnız gidersem beni içeri almazlar. Benimle gelir misin?"
            ],
            Say("go", "Kızılburç’a birlikte bakalım", "“Yarın yedide çıkarız.” Dokuz adı bitirdikten sonra bir an durdu, sonra senin adını da okudu.", Begin(CompanionQuests.Roll), Trust(Edda, 6, "roll-start")),
            Say("ask", "Yüzlerini neden hatırlamıyorsun?", "“Yol silinince onların yüzü de aklımdan silindi. Adları kaldı, çünkü deftere yazmıştım.” Defteri sana uzattı. “Kızılburç’taki defterde de yazıyor olmalılar.”", Begin(CompanionQuests.Roll), Trust(Edda, 6, "roll-start")))),
        new(Edda, 35, Fire("edda-cows", "Üç inek",
            [
                "Edda|Üç ineğin hikâyesini bilir misin? Valdor’da her çocuğa anlatılır.",
                "Edda|Bir kış herkes açken askerler yaşlı bir kadının üç ineğini çalmış. Enver Pasha inekleri buldurup geri vermiş. Sonra hırsızları kadının önüne getirmiş. “Cezalarına siz karar verin hanımefendi,” demiş.",
                "Edda|Kadın onları bağışlamış. Koca bir general, kararı bir köylüye bırakmış. Ben bu ülke için yirmi yedi yıl kapı bekledim. Taç için değil, bu hikâye için."
            ],
            Say("good", "Güzel hikâye", "“Hikâye değil, kural,” dedi. “Herkes bu kurala uyarsa ülke ayakta kalır.”", Trust(Edda, 5, "cows")),
            Say("else", "Kadın bağışlamasaydı?", "“O zaman da onun dediği olurdu. Mesele zaten bu. Karar, zarar görenindir.”", Trust(Edda, 4, "cows")))),
        new(Edda, 45, Fire("edda-door", "Kapıdaki Hale",
            [
                "Edda boynundaki ipi çıkarıyor. Ucunda küçük, paslı bir kapı sürgüsü parçası var.",
                "Edda|Bu, atam Cedric Hale’den kaldı. Kızıl Gece’de Enver Pasha’nın kapısını korurken öldü. Anıtta adını yazmamışlar.",
                "Edda|Bizim ailede çocuk yürümeyi öğrenince onu kapıya nöbete koyarlar. “Hale’ler kapıyı bırakmaz,” derler. Ben altı yaşımda nöbette uyuyakalmıştım. Babam üstümü örtmüş, uyandırmamış."
            ],
            Say("name", "Onun adını ben hatırlarım", "Sürgü parçasını avucuna koydu. Bir süre sende kalmasına izin verdi.", Trust(Edda, 7, "door")),
            Say("rest", "Bu gece nöbeti ben tutayım, sen uyu", "“Bu gece bırakabilirim,” dedi. Yine de uyumadı. Ama ilk kez kapıya değil, sana dönüp oturdu.", Trust(Edda, 6, "door"))),
            s => !Knows(s, Edda)),
        new(Edda, 0, Secret("edda-told", "Marcus’un defteri",
            [
                "Marcus’un defterini Edda’nın önüne koyuyorsun. Edda okudukça yüzü değişiyor.",
                "Edda|Atam Cedric, Enver’i korurken öldü. Saldıranların parasını da Enver ödemiş. Yani onu Enver öldürtmüş.",
                "Defteri kapatıp sana geri veriyor. Uzun süre elleriyle ne yapacağını bilemiyor."
            ],
            Say("keep", "Zamanı gelene kadar kimseye söylemeyelim", "“Peki, bizde kalsın. Ama sakın yakmamı isteme. Ben kayıt yakmam.”", Knows(Edda), Stance("keep"), Trust(Edda, 6, "notebook")),
            Say("tell", "Bunu herkes bilmeli", "“Bilmeli. Açıkladığın gün kapıda ben dururum. Bu kez neyi koruduğumu bilerek.”", Knows(Edda), Stance("tell"), Trust(Edda, 4, "notebook"))),
            s => Read(s) && !Knows(s, Edda)),
        new(Edda, 40, Fire("edda-lesson", "Omuza bak",
            [
                "Edda|Kalk, sana bir şey göstereceğim. Karşındaki çekiçle vuracak. Önce neresi kıpırdar?",
                "Yanlış cevap veriyorsun. Edda elindeki sopayla kaburgana hafifçe dokunuyor.\nEdda|Omzu. Kolu seni aldatabilir ama omzu aldatmaz. Hep omza bak.",
                "Yarım saat sonra ter içindesin. Edda hiç yorulmamış.\nEdda|Üç vuruşu önceden gördün. Ben yirmi yaşımda bir tane görebiliyordum. İyi gidiyorsun."
            ],
            Say("again", "Bir daha deneyelim", "Birkaç kez daha denediniz. Sonuncusunda sopa sana hiç değmedi. Edda bir şey demedi ama gururlandığı belliydi.", Trust(Edda, 6, "lesson")),
            Say("enough", "Bu kadar yeter, kaburgam ağrıyor", "“İnsan durması gereken yeri bilmeli. Yat, dinlen.”", Trust(Edda, 3, "lesson")))),
        new(Edda, 30, Fire("edda-stripe", "Sökülen şerit",
            [
                "Edda kolundaki çavuş şeridini söküyor. Suçu üstlendiği için kışla rütbesini aldı.",
                "Edda|Bu şeridi yirmi yedi yıl taşıdım. Bir imza yüzünden gitti.",
                "Edda|Ama o imza sayesinde sekiz ailenin maaşı ödendi, Dunn da özgür. Hesapladım, kârdayım."
            ],
            Say("keep", "Şeridi sakla", "Şeridi yoklama defterinin arasına koydu. Dunn’ın adının yazılı olduğu sayfaya.", Trust(Edda, 4, "stripe")),
            Say("call", "Yine de sana çavuş derim", "“Deme, cevap vermem,” dedi. Sabah ona “çavuşum” diye seslendin. Hemen döndü.", Trust(Edda, 6, "stripe"))),
            s => CompanionQuests.RollEnd(s) == CompanionQuests.Order),
        new(Edda, 0, Secret("edda-cedric", "Sürgü",
            [
                "Edda boynundaki sürgü parçasını çıkarmış, elinde tutuyor. Bu gece yoklama defterini hiç açmadı.",
                "Edda|Atam Cedric o kapıyı sonuna kadar korudu. Bu değişmedi. Ama onu öldürten, koruduğu adammış. Bunu nasıl yazacağımı bilmiyorum.",
                "Edda|İçeride ne olduğunu bilmeden kapı bekledi. Bilmediği için onunla gurur duymaya devam edebilir miyim?"
            ],
            Say("no", "O görevini yaptı. Suç Enver’in", "Sürgü parçasını yeniden boynuna taktı. “Görevini yaptı,” dedi. “Tamam. Deftere böyle yazarım.”", Trust(Edda, 8, "cedric")),
            Say("hush", "Yanına otur, bir şey söyleme", "Ateş sönene kadar yan yana oturdunuz. Kalkarken omzuna vurdu. Biraz sert vurdu ama teşekkür ettiği belliydi.", Trust(Edda, 8, "cedric"))),
            s => Knows(s, Edda)),

        // ---- Yurien ----
        new(Yurien, 0, Fire("yurien-lately", "Geçenlerde",
            [
                "Yurien|Geçenlerde bu yoldan geçmiştim. Şurada bir meşe vardı, gölgesinde bir adam peynir satardı. Çok tuzlu bir peynirdi.",
                "Etrafa bakıyorsun, meşe falan yok.\nYurien|Geçenlerde dediğim, iki yüz on yıl önce. Affedersiniz. Yılları söyleyince kendimi yaşlı hissediyorum, o yüzden böyle diyorum.",
                "Konuşurken tencerenin kulpuna bir kâğıt bağlıyor. Üstünde “Sıcak” yazıyor. Her şeyin üstüne ne olduğunu yazmadan duramıyor."
            ],
            Say("cheese", "Peynir güzel miydi?", "“Berbattı. Ama adam her gün gelirdi, ben de üzülmesin diye her gün alırdım.”", Trust(Yurien, 5, "lately")),
            Say("label", "Bana da bir kâğıt yaz", "Düşündü, bir şey yazdı ve koluna bağladı. “İyi yolcu” yazıyordu. Sabaha kadar çıkarmadın.", Trust(Yurien, 6, "lately")))),
        new(Yurien, 25, Fire("yurien-bottle", "Etiketsiz",
            [
                "Yurien çantasının dibinden, beze sarılı bir şişe çıkarıyor. Üstünde yazı olmayan tek şişesi bu.\nYurien|Fark ettiniz ama nezaketten sormadınız.",
                "Yurien|1462 kışıydı. Ustam Sylwen hasta bir çocuk için iki şişe hazırladı. İkisi de aynı renkti. “Hangisi ne, sabah yazarım,” dedi. O gece öldürüldü.",
                "Yurien|Hasta, sekiz yaşında bir kızdı, adı Ilyra. Şişelerden birinin onu iyileştireceğini, ötekinin öldürebileceğini sanıyordum. Sabaha kadar seçemedim. Sonra bir şişeyi alıp kaçtım.",
                "Yurien|O ev Sazlık’ta. Üç yüz otuz sekiz yıldır her gün “Yarın giderim,” diyorum."
            ],
            Say("tomorrow", "Yarın gidelim öyleyse", "Şişeyi yeniden beze sardı. Elleri titriyordu. “Yarın,” dedi. Bu kez gerçekten gideceğini anladın.", Begin(CompanionQuests.Bottle), Trust(Yurien, 7, "bottle-start")),
            Say("yours", "Çocukmuşsun, korkman normal", "“Yüz otuz üç yaşındaydım.” Güldü. “Doğru, bizde o yaş çocuk sayılır.” Haritanda Sazlık’ın üstüne küçük bir kâğıt koydu.", Begin(CompanionQuests.Bottle), Trust(Yurien, 7, "bottle-start")))),
        new(Yurien, 35, Fire("yurien-valley", "Düzlük",
            [
                "Yurien|Savaşta, kaçanlar saklansın diye bir elf gizli bir vadinin haritasını çizmişti. Haritanın arkasında şu yazıyordu: “Çocukların dinlenebileceği düzlük.”",
                "Yurien|Kızım Mirel okumayı yeni öğrenmişti, o satırı bana heceleye heceleye okudu. Eşim Naevia çok güldü. Onlar ikinci kafileyle vadiye gitti. Ben yaralılara bakmak için kaldım.",
                "Yurien|Düşman süvarileri de o düzlüğü bulmuş. Kimse geri dönmedi.",
                "Yurien cebinden bir kâğıt çıkarıyor, bir kelime yazıyor, sana göstermeden geri koyuyor."
            ],
            Say("who", "Haritayı kim çizmiş?", "“Bilmiyorum. Yazısından iyi biri olduğunu düşünmüştüm. Adını hiç öğrenemedim ama o yazıyı görsem tanırım.”", Trust(Yurien, 6, "valley"), Mark("valley")),
            Say("names", "Naevia ile Mirel’i hiç unutmayacağız", "Adlarını senden duyunca başını kaldırdı. Uzun zamandır onları kendisinden başka anan olmamıştı.", Trust(Yurien, 8, "valley"), Mark("valley")))),
        new(Yurien, 45, Fire("yurien-chair", "Boş yer",
            [
                "Yurien ateşin çevresine fazladan bir kütük koymuş. Üstüne kimsenin oturmasını istemiyor gibi.",
                "Yurien|Nymera’nın şifahanelerinde her hasta yatağının yanında boş bir sandalye olur. Ölmek üzere olan kimi istiyorsa o oturur. Kimsesi yoksa bir rahip sabaha kadar yanında kalır.",
                "Yurien|Ben o sandalyeye çok oturdum. Geçenlerde düşündüm, sıra bana gelince yanıma kim oturacak? Bu sefer gerçekten geçenlerde."
            ],
            Say("sit", "Boş kütüğe otur", "Bir süre konuşmadı. Sonra bir kâğıda “Dolu” yazıp oturduğun kütüğe bağladı.", Trust(Yurien, 8, "chair")),
            Say("formal", "Bana “siz” deme artık, dostuz", "“Peki. Sen.” Kelimeyi birkaç kez denedi. “Kısaymış. Alışırım. En fazla yüz yıl sürer.”", Trust(Yurien, 7, "chair")))),
        new(Yurien, 40, Fire("yurien-herbs", "Ne kokuyor?",
            [
                "Yurien gözlerini bağlıyor ve burnuna bir dal uzatıyor.\nYurien|Otları kokusundan tanımayı öğreteceğim. Söyleyin bakalım, bu ne?",
                "Kekik diyorsun, değilmiş. Nane diyorsun, o da değilmiş.\nYurien|Çorabınız. Dalın ucuna sardım. Yola çıkmadan yıkayın lütfen.",
                "Sonra gerçekten öğretiyor. Gecenin sonunda üç otu kokusundan ayırabiliyorsun. Arada çorabını dört kez daha koklattı."
            ],
            Say("learn", "Bunları bir yere yazmalısın", "“Yarın yazarım,” dedi. Sonra ustasının da aynı şeyi söylediğini hatırladı ve sustu. O gece ilk sayfayı yazdı.", Trust(Yurien, 6, "herbs")),
            Say("sock", "Çorabı ona at", "Yakaladı, kokladı ve bayılmış gibi yere yattı. Dört yüz yetmiş bir yaşında birine göre çok iyi oynadı.", Trust(Yurien, 6, "herbs")))),
        new(Yurien, 0, Fire("yurien-hand", "Aynı el yazısı",
            [
                "Yurien bu akşam hiçbir şeyin üstüne kâğıt bağlamadı. Elleri dizlerinde, düşünüyor.",
                "Yurien|Vaelor’un arşivinde eski bir harita gördüm. Üstünde o düzlük işaretliydi. Yazıyı hemen tanıdım. Kızımın okuduğu satırı yazan elin yazısıydı.",
                "Yurien|O vadiyi Vaelor çizmiş. Çocuklar dinlensin diye. Çocuklar orada ölünce, bir daha kimse yolda ölmesin diye bütün yolları silmeye karar vermiş.",
                "Yurien|Onu anlamak istemiyorum. Ama anlıyorum. Beni en çok bu üzüyor."
            ],
            Say("choose", "Karşısına çıkınca ne yapacaksın?", "“O satırı ona okuyacağım, kızımın okuduğu gibi. Sonra ne yapılacağına sen karar ver. Ben yanında olurum.”", Trust(Yurien, 6, "hand"), Mark("hand")),
            Say("stay", "Yanına otur", "Elini tuttun. Bu gece ilk kez elleri titremiyordu.", Trust(Yurien, 8, "hand"), Mark("hand"))),
            s => s.Companions.Has("yurien:saw-archive") && s.Companions.Has("valley")),
        new(Yurien, 0, Secret("yurien-told", "Marcus’un defteri",
            [
                "Defteri Yurien’e uzatıyorsun. Üstüne bağlamak için bir kâğıt çıkarıyor. Okudukça kâğıdı elinde unutuyor.",
                "Yurien|Kızıl Gece’de saldıranlar elfti. Bu yüzden üç yüz kırk yıl utandım. Onlara parayı kimin verdiğini kimse sormadı. Ben de sormadım. Meğer Enver vermiş.",
                "Elindeki kâğıt boş kalıyor. Defterin üstüne ne yazacağını bilmiyor."
            ],
            Say("tell", "Bunu herkes bilmeli", "“Evet,” dedi. Bunu söylemek için yüzyıllardır beklemiş gibiydi.", Knows(Yurien), Stance("tell"), Trust(Yurien, 6, "notebook")),
            Say("keep", "Zamanı gelene kadar kimseye söylemeyelim", "Acı acı güldü. “Ben de her şeyi hep sonraya bıraktım. Peki. Ama hangi gün açıklayacağımızı da yazalım.”", Knows(Yurien), Stance("keep"), Trust(Yurien, -4, "notebook"))),
            s => Read(s) && !Knows(s, Yurien)),
        new(Yurien, 0, Secret("yurien-price", "Parayı kim verdi?",
            [
                "Yurien|Saldıranlar elf olduğu için bana yıllarca kötü davrandılar. Bir handa yerimi değiştirdiler, sustum. Bir köyde ekmek vermediler, haklılar dedim.",
                "Yurien|“Bu adamları kim tuttu?” diye soran olmadı. Ben de sormadım. Enver’e kızgınım. Ama en çok, hiç sormadığım için kendime kızgınım.",
                "Bir kâğıda uzun uzun bir şey yazıyor. Bu kez sana gösteriyor. Kendisi için “Suçlu” yazmış, üstünü çizmiş, altına “Yorgun” yazmış."
            ],
            Say("tear", "Kâğıdı ateşe at", "Kâğıdın yanışını izledi. “Yenisini yazmam gerekecek,” dedi. “Ama bu gece değil.”", Trust(Yurien, 8, "price")),
            Say("rewrite", "Kalemi al, “Hekim” yaz", "Okudu ve koluna bağladı. Üç gün boyunca çıkarmadı.", Trust(Yurien, 9, "price"))),
            s => Knows(s, Yurien)),

        // ---- İkisi birden ----
        new("", 0, Fire("pair-crust", "Tencerenin dibi kimin?",
            [
                "Çorba bitti. Tencerenin dibinde yanık bir kabuk kaldı. İki kaşık birden ona uzanıyor.",
                "Edda|Çek elini, bu benim. Yirmi yedi yıldır dibini ben yerim.\nYurien|Ben dört yüz yıldır yerim.",
                "Yurien|Kızım Mirel çorbanın dibini bilerek yakardı. “Çıtır olsun,” derdi. Ben de kızmış gibi yapardım.\nEdda kaşığını çekiyor. Sonra kabuğu tam ortadan ikiye bölüyor."
            ],
            Say("watch", "Hangi parça daha büyük?", "İkisi de ötekinin parçasını gösterdi. Sonra ikisi de güldü.", Do(x => x.Warm(3))),
            Say("steal", "Araya gir, küçük bir parça kap", "“Hırsız!” dedi Edda. “Yemek çalmak suç sayılmaz,” dedi Yurien. Edda biraz düşündü. “Bu seferlik.”", Do(x => x.Warm(4)))),
            Both),
        new("", 0, Fire("pair-spoon", "Kaşık",
            [
                "Edda çantasını açıyor. Çekicine bir kâğıt bağlanmış, üstünde “Çekiç” yazıyor. Kaşığında da “Kaşık” yazıyor.\nEdda|Bu ne?\nYurien|Kaşık. Üstünde yazıyor.",
                "Edda|Ben kaşığımı tanıyorum.\nYurien|Askerlerinizin yüzünü de tanıyordunuz. Yazmak iyidir, unutsanız bile kalır.",
                "Edda cevap vermiyor. Sonra çantasından yoklama defterini çıkarıp uzatıyor.\nEdda|Bunun üstüne de yaz. “Edda’nın” yaz. Bir gün onu da unutursam diye."
            ],
            Say("laugh", "Bana da bir kaşık yazın", "Artık kaşığında adın yazıyor. Çorba aynı çorba ama bu gece daha güzel geldi.", Do(x => x.Warm(3))),
            Say("quiet", "Bir şey söyleme", "Yurien özenle yazdı, mürekkep kurusun diye üfledi. Edda sessizce bekledi. Sonra teşekkür etti.", Do(x => x.Warm(4)))),
            Both),
        new("", 30, Fire("pair-winter", "Aynı tencere",
            [
                "Edda|Kızıl Gece’yi elfler yaptı, bunu inkâr etme.\nYurien|Etmiyorum. Sessiz Kış’ta da insanlar elf hekimleri öldürdü. Ustamın kapısını çalan adam önce “İyi akşamlar,” demişti.",
                "Uzun süre ikisi de konuşmuyor. Tencere kaynıyor. İkisi de birbirine bakmamaya çalışıyor.",
                "Yurien|Ustamı bir insan öldürdü. Şimdi bir insanla aynı tencereden yemek yiyorum. İkisi de doğru.\nEdda|Benim halkımı da elfler öldürdü. Yine de çorbayı sana ben koydum."
            ],
            Say("both", "İkiniz de haklısınız", "“Aynı anda ikimiz birden haklı olamayız,” dedi Edda. “Olabiliriz,” dedi Yurien. “Zor ama olur.”", Do(x => x.Warm(4))),
            Say("ladle", "Çorbayı birlikte bölüşün diye kepçeyi ortaya koy", "Kepçeyi önce Yurien aldı. İlk kâseyi Edda’ya doldurdu. Edda teşekkür etti.", Do(x => x.Warm(5)))),
            s => Both(s) && !Knows(s, Edda) && !Knows(s, Yurien)),
        new("", 45, Fire("pair-here", "Burada",
            [
                "Şafak vakti Edda kayıp askerlerin adlarını okuyor. Beck. Corwin. Dunn. Holloway.",
                "Yurien’in yatağından bir ses geliyor. Gözleri kapalı, battaniyesi burnuna kadar çekili.\nYurien|Burada.",
                "Edda duruyor, defteri indiriyor. Askerleri kaybolduğundan beri ilk kez bir ada cevap geldi.\nEdda|Holloway’in sesi böyle miydi, hatırlamıyorum.\nYurien|Yarın daha kalın bir sesle denerim."
            ],
            Say("join", "Sıradaki ad okununca sen de “Burada” de", "“Joran.” “Burada.” O sabah dokuz ada da cevap geldi. Edda defteri kapatırken gözlerini sildi.", Do(x => x.Warm(6))),
            Say("listen", "Uyuyor gibi yap, onları dinle", "Ertesi sabah Yurien daha kalın bir sesle bağırdı. Çok kötüydü. Edda gülmemek için defteri yüzüne tuttu.", Do(x => x.Warm(5)))),
            s => Both(s) && !s.Companions.Rift),
        new("", 0, Fire("pair-peace", "Küs iki yoldaş",
            [
                "Edda ile Yurien küs. Ateşin iki yanında oturuyorlar, sen aralarındasın.\nEdda|Ona söyle, tuzu uzatsın.",
                "Yurien|Ona söyler misiniz, isterse kendisi istesin.\nEdda|Ona söyle, istemiyorum artık.\nİkisi de tuzsuz çorbasını karıştırıyor ve sana bakıyor."
            ],
            Say("salt", "Tuzu ortaya koy ve onları yalnız bırak", "Döndüğünde ikisi aynı kütükte oturuyordu. Birbirlerine bakmıyorlardı ama tuzu paylaşmışlardı. Yarın yine birlikte yürürler.", Do(x => x.MakePeace(), "Edda ve Yurien barıştı"), Do(x => x.Warm(3))),
            Say("talk", "İkinizin de acısı büyük. Yarışmayın", "Önce Edda kalktı. Tencerenin dibindeki kabuğu ikiye böldü. “Yarısı senin,” dedi Yurien’e. Yurien de ona tuzu uzattı.", Do(x => x.MakePeace(), "Edda ve Yurien barıştı"), Do(x => x.Warm(4)))),
            s => Both(s) && s.Companions.Rift),
        new("", 0, Secret("pair-after", "Defterden sonra",
            [
                "Marcus’un defteri çantanın en altında duruyor. İkisi de farkında, ikisi de dönüp çantaya bakıyor.",
                "Yurien|Marcus gerçeği yıllar sonra yazmış. Geç kalmış ama yazmış. Ben ondan daha çok geciktim.\nEdda|Kızıl Gece’den dokuz yıl sonra yazmış. Tarihlerine baktım.",
                "Yurien|Dokuz yıl mı? Ben Ilyra’nın kapısına üç yüz otuz sekiz yıl geciktim."
            ],
            Say("write", "Bizim hikâyemizi kim yazacak?", "İkisi de aynı anda birbirini gösterdi. “O yazsın,” dediler.", Do(x => x.Warm(4))),
            Say("sleep", "Bu gece defteri düşünmeyelim", "Edda çantanın ağzını sıkıca bağladı. Yurien düğüme bir kâğıt taktı: “Sabaha kadar açmayın.”", Do(x => x.Warm(4)))),
            s => Both(s) && Knows(s, Edda) && Knows(s, Yurien) && !s.Companions.Rift),

        // ---- Yakınlaşma. İstenmezse hiçbir şey kapanmaz, istenirse sonra geri dönülür. ----
        new(Edda, 75, Fire("edda-near", "Nöbet değişimi",
            [
                "Nöbet sırası Edda’da. Yine de yanına oturuyorsun. Edda ateşe değil, sana bakıyor.",
                "Edda|Böyle şeyleri söylemeyi bilmem, o yüzden kısa keseceğim. Seni seviyorum. Yanında olmayı da görev olduğu için istemiyorum, kendim istiyorum.",
                "Edda|Hayır dersen aramızda hiçbir şey bozulmaz. Yarın yine birlikte yola çıkarız, çorbanı yine ben koyarım."
            ],
            Say("yes", "Elini tut", "Elini tuttun. O gece yoklama defterini hiç açmadı. Sabah ikiniz de geç uyandınız. Edda ilk kez buna aldırmadı.", Mark("near", Edda), Trust(Edda, 5, "near")),
            Say("no", "Seni dost olarak seviyorum", "Başını salladı. “Anladım.” Sonra gerçekten gülümsedi. “İyi dost da kolay bulunmaz. Hadi uyu, nöbet bende.”", Trust(Edda, 3, "near"))),
            s => s.Companions.Near is null && CompanionQuests.RollEnd(s) is not ("" or CompanionQuests.Alone)),
        new(Yurien, 75, Fire("yurien-near", "Koluna bağladığı kâğıt",
            [
                "Yurien yanına oturuyor. Kolunda bir kâğıt var ama yazısı içe dönük, okunmuyor.",
                "Yurien|Sana bir şey yazdım. Üç gündür çıkarıp yeniden bağlıyorum. Okumanı isterim. İstemezsen de darılmam, birlikte güleriz.",
                "Yurien|Benim önümde uzun yıllar var, seninki daha kısa. Bunu biliyorum. Yine de yazdım. Eskiden olsa korkar, yarına bırakırdım."
            ],
            Say("yes", "Kâğıdı çevir, oku", "Kâğıtta yalnız “Yanımda kal,” yazıyordu. Kaldın. O gece ateş kendi kendine söndü, ikiniz de kalkmadınız.", Mark("near", Yurien), Trust(Yurien, 5, "near")),
            Say("no", "Dostun olarak yanındayım", "Kâğıdın arkasına “Dost” yazdı ve yeniden koluna bağladı. “Bu da güzel,” dedi. “Belki daha da güzel.”", Trust(Yurien, 3, "near"))),
            s => s.Companions.Near is null && CompanionQuests.BottleEnd(s) is CompanionQuests.School or CompanionQuests.Road)
    ];

    // ---- Marcus’un defteri ----
    // Yankı bittikten sonra, defterin başındayken bir kez açılır. Yeniden izlemek bu sahneyi açmaz.
    private static readonly string VossHouse = Rooms + "01/voss-bg.png";
    private static CompanionScene[] Notebook() =>
    [
        new("notebook-both", "İki okur", VossHouse,
            [
                "Defter masada açık duruyor. Edda aynı satırı bir daha okuyor. Yurien arkasını dönmüş, pencereden dışarı bakıyor.",
                "Edda|Atam Cedric, Enver’i korurken öldü. Saldıranların parasını da Enver ödemiş.\nBoynundaki sürgü parçasını çıkarıp masaya koyuyor.",
                "Yurien|Üç yüz kırk yıldır her handa aynı sözü duydum. “Sizinkiler yaptı.” Hep başımı eğdim, Edda. Onlara parayı kim verdi diye soran olmadı. Ben de sormadım.",
                "Edda|Bu defter Kızılburç’ta okunursa Enver’in anıtını yıkarlar. Sonra herkes birbirini suçlar. Üç ülkenin barışı bu yalana dayanıyor. Yeni bir savaş çıkabilir.",
                "Yurien|Yalana dayanan barış zaten bir gün bozulur.\nEdda|Bozulunca kimler ölecek, onu da düşün."
            ],
            Say("keep", "Edda haklı. Zamanı gelene kadar söylemeyelim", "Edda defteri kapatıp bağını iki kez düğümledi. Yurien arkasını dönmedi. “Zamanı gelince,” dedi. “Bunu bana çok söylediler.”",
                Knows(Edda), Knows(Yurien), Stance("keep"), Trust(Edda, 8, "notebook"), Trust(Yurien, -8, "notebook"), new StrainConsequence()),
            Say("tell", "Yurien haklı. Herkesin bilmeye hakkı var", "Yurien sana teşekkür eder gibi başını eğdi. Edda sürgü parçasını masadan aldı. “O zaman kapıyı ben beklerim,” dedi. “Bunu duyunca kızıp gelenler olacak.”",
                Knows(Edda), Knows(Yurien), Stance("tell"), Trust(Yurien, 8, "notebook"), Trust(Edda, -8, "notebook"), new StrainConsequence()),
            Say("wait", "Bu gece karar vermeyelim. İkinizi de dinleyeceğim", "Sabaha kadar konuştular. Bir ara ikisi de ağladı. Sabah defteri birlikte kapattılar.",
                Knows(Edda), Knows(Yurien), Stance("wait"), Trust(Edda, 3, "notebook"), Trust(Yurien, 3, "notebook"))) { AfterNotebook = true },

        new("notebook-edda", "Sürgü dili", VossHouse,
            [
                "Edda aynı satırı bir daha okuyor. Sonra boynundaki sürgü parçasını çıkarıp masaya koyuyor.",
                "Edda|Atam Cedric, Enver’i korurken öldü. Saldıranların parasını da Enver ödemiş.",
                "Edda|Yeni gelen her askere Enver’in üç inek hikâyesini anlattım. Yirmi yedi yıl boyunca. Hepsi ona inandı. Şimdi onlara ne diyeceğim?"
            ],
            Say("keep", "Zamanı gelene kadar kimseye söylemeyelim", "“Peki, bizde kalsın. Ama sakın yakmamı isteme. Ben kayıt yakmam.” Defterin bağını iki kez düğümledi.", Knows(Edda), Stance("keep"), Trust(Edda, 8, "notebook")),
            Say("tell", "Bunu herkes bilmeli", "“Bilmeli,” dedi. “O gün kapıda ben dururum. Bu kez neyi koruduğumu bilerek.”", Knows(Edda), Stance("tell"), Trust(Edda, 4, "notebook"))) { AfterNotebook = true },

        new("notebook-yurien", "Kimse sormadı", VossHouse,
            [
                "Yurien defterin başında ayakta duruyor. Son satıra dokunmadan bakıyor.",
                "Yurien|Kızıl Gece’de saldıranlar elfti. Bu yüzden üç yüz kırk yıl utandım. Onlara parayı kimin verdiğini kimse sormadı. Ben de sormadım. Meğer Enver vermiş.",
                "Yurien|Her şeyin üstüne ne olduğunu yazarım. Bunun üstüne ne yazacağımı bilmiyorum."
            ],
            Say("tell", "Bunu herkes bilmeli", "“Evet,” dedi. Bunu söylemek için yüzyıllardır beklemiş gibiydi.", Knows(Yurien), Stance("tell"), Trust(Yurien, 8, "notebook")),
            Say("keep", "Zamanı gelene kadar kimseye söylemeyelim", "Acı acı güldü. “Ben de Ilyra’nın kapısı için hep doğru zamanı bekledim. Peki. Ama hangi gün açıklayacağımızı yazalım.”", Knows(Yurien), Stance("keep"), Trust(Yurien, -4, "notebook"))) { AfterNotebook = true }
    ];

    // Yankı bitti. Yanında kim varsa onun sahnesi, kimse yoksa ya da sahne oynandıysa null.
    public static CompanionScene? AfterEcho(GameSession s, int echo)
    {
        if (echo != 6 || s.Companions.Note("notebook") != "") return null;
        bool edda = With(s, Edda), yurien = With(s, Yurien);
        return edda && yurien ? Find("notebook-both") : edda ? Find("notebook-edda") : yurien ? Find("notebook-yurien") : null;
    }

    // ---- Ateş başında kim ne söyler ----

    private static string Night(GameSession s) => (s.Camp.Night?.Id ?? 0).ToString();
    private static bool Told(GameSession s, CampTalk talk) => s.Story.HasCompleted(talk.Scene.Id);

    // Bu gece bu kişiyle açılacak konuşma. Kişi başına gecede bir konuşma, ikisi için ayrıca bir tane.
    public static CampTalk? Tonight(GameSession s, string who)
    {
        if (!s.Camp.Lit || s.Camp.Night is not { Stage: CampStage.Camp } || s.Companions.Note("talked:" + who) == Night(s)) return null;
        if (who != "" && !Around(s, who) || who == "" && !Both(s)) return null;
        // Barışmamış iki kişi ortak başka bir şey konuşmaz.
        return Talks.FirstOrDefault(x => x.Who == who && (who != "" || !s.Companions.Rift || x.Scene.Id == "pair-peace") && !Told(s, x) && (x.When?.Invoke(s) ?? true) &&
            (who == "" ? s.Companions.Fellowship.All(c => c.Trust >= x.Trust) : s.Companions.Find(who).Trust >= x.Trust));
    }

    // Konuşma bitti: bir daha açılmaz, o geceki hakkı kullanılır.
    public static void Finish(GameSession s, CompanionScene scene)
    {
        scene.Complete(s);
        if (Talks.FirstOrDefault(x => x.Scene == scene) is { } talk) s.Companions.Mark("talked:" + talk.Who, Night(s));
        s.Companions.Drop(scene.Id);
    }

    // Söyleyecek yeni bir şeyi yoksa ateş başındaki küçük hâli.
    public static string Idle(GameSession s, string who)
    {
        int turn = s.Camp.Night?.Id ?? s.Day;
        string[] lines = who == Edda
            ? ["Edda çizmeleri çift çift diziyor. Hepsinin burnu yola dönük, acele çıkmak gerekirse diye.", "Edda tencerenin dibini kazıyor. Sana da bir parça ayırmış ama söylemiyor.", "Edda odunları boyuna göre sıralıyor. Bitirince bir daha sayıyor."]
            : ["Yurien bir çakıl taşının üstüne “Çakıl” yazıp cebine koyuyor.", "Yurien arbaletinin kirişini gevşetiyor. “Geceleri o da dinlensin,” diyor.", "Yurien çorbayı kokluyor, içine bir ot ekliyor, ne eklediğini de kaşığın sapına yazıyor."];
        // Ölen birini anan satır, ötekinin yokluğunda bir kez değil arada bir gelir.
        string lost = who == Edda ? Yurien : Edda;
        if (s.Companions.Find(lost).State == CompanionState.Dead && turn % 2 == 0)
            return who == Edda ? "Edda dokuz askerin adını okudu. Sonra Yurien’in adını da okudu. Bir süre cevap bekledi." : "Yurien çorbayı dağıtırken fazladan bir kâse koydu. İçine, üstünde “Edda’nın” yazan kaşığı bıraktı.";
        return lines[turn % lines.Length];
    }
}
