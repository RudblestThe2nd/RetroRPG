using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Tapınakta konuşan kişi. Art, eldeki yolcu ve meslek çizimlerinden biridir.
public sealed record FaithVoice(string Name, string Art);

// Tapınakta sırayla dinlenen söz. When boşsa her zaman söylenir.
public sealed record FaithTalk(string Text, Func<GameSession, bool>? When = null);

// Bir tanrının oyundaki her şeyi. Konuşma satırları “K|” ile bekçinin, “O|” ile yanındakinin ağzındandır, işaretsiz satır anlatımdır.
// Needs 0 ise söz bir şeyi yapmamaktır, büyükse süre dolmadan o kadar kez yapmaktır. Count ikisinin de tek ölçüsüdür.
public sealed record FaithGod(string Id, string Name, string Realm, string Symbol, string Place, HexCoordinate Hex, string Object)
{
    public required FaithVoice Keeper { get; init; }
    public required FaithVoice Other { get; init; }

    public required string[] Arrive { get; init; }    // İlk gelişte gösterilen satırlar.
    public required string Looks { get; init; }       // Anlatacak bir şeyi olmayan oyuncuya söylenen.
    public required FaithTalk[] Talk { get; init; }
    public required string Unbound { get; init; }     // Söz vermeyene.
    public required string Elsewhere { get; init; }   // Başka tanrıya söz verene.
    public required string Schooled { get; init; }    // Tapınakta okumuş olana.
    public required string DebtLine { get; init; }

    public required string Favor { get; init; }       // Kutsamanın adı.
    public required string Gift { get; init; }        // Tek sayısı.
    public required int Hours { get; init; }
    public required string Sign { get; init; }        // Söz verildiği an görülen küçük işaret. Kesin bir cevap değildir.
    public required string Vow { get; init; }
    public required string How { get; init; }         // Sözün oyunda nasıl tutulduğu.
    public required Func<GameSession, int> Count { get; init; }
    public int Needs { get; init; }
    public required string Broken { get; init; }
    public string Shadow { get; init; } = "";         // Boşsa bozulan sözün gölgesi yoktur.
    public string ShadowText { get; init; } = "";

    public required string Labor { get; init; }
    public required int LaborHours { get; init; }
    public required string LaborDone { get; init; }

    public required string Niche { get; init; }       // Yol tapınağındaki küçük nişin yazısı.
    public required string CampGift { get; init; }    // Kampta taşın yanına bırakılan.
    public required string EndKept { get; init; }
    public required string EndDebt { get; init; }
    public required string EndNew { get; init; }
}

public static partial class Faith
{
    private static HexCoordinate Region(string id) => FrontierRegion.All.Single(r => r.Id == id).Center;
    private const string People = "characters/npc-sprites-v1/sprites/";
    private static FaithVoice Voice(string name, string art) => new(name, art == "" ? "" : $"{People}{art}-npc-v1.png");

    // Sayılar oyunun kendi kayıtlarından okunur. Hiçbiri için ayrı bir puan tutulmaz.
    private static int Thefts(GameSession s) => s.Justice.Cases.Count(x => !x.Innocent);
    private static int Threats(GameSession s) => s.Flags.Keys.Count(x => x.StartsWith("living:fr:deed:threat:", StringComparison.Ordinal));
    private static int LastAsh(GameSession s) => int.TryParse(s.Flags.GetValueOrDefault("camp:trace", "").Split(',')[0], out int hour) ? hour : 0;
    private static int Looked(GameSession s) => s.Story.Flags.Keys.Count(x => x.StartsWith("room:", StringComparison.Ordinal)) +
        s.Flags.Keys.Count(x => x.StartsWith("encounter:", StringComparison.Ordinal));
    private static int Unfinished(GameSession s) => s.Flags.Count(x => x.Key.StartsWith("living:living-", StringComparison.Ordinal) &&
        x.Key.EndsWith(":outcome", StringComparison.Ordinal) && x.Value is "abandoned" or "expired");
    // Ağızdan taşınan sırlar ve birinin adını veren kararlar.
    private static int Betrayed(GameSession s) => s.Flags.Keys.Count(x => x.StartsWith("social:told:", StringComparison.Ordinal)) +
        Named.Count(x => Living(s, x.Quest, x.Outcome)) + (Guild(s, "thieves", "sell") ? 1 : 0) + (Guild(s, "imperials", "leak") ? 1 : 0);
    private static readonly (string Quest, string Outcome)[] Named =
    [
        ("cut-nets", "wren-named"), ("man-in-the-ledger", "handed-over"), ("red-thread-letters", "caldris-handed"), ("nine-ells", "halide-named")
    ];

    public static readonly FaithGod[] All =
    [
        new("aharon", "Aharon", "Güneş, adalet ve düzen", "Altın terazi", "Firuze tapınağı, Kehribar Vahası", Region("amber-oasis"), "Altın terazi")
        {
            Keeper = Voice("Su sayıcı Edwyn", "profession/male/profession-priest-male"), Other = Voice("Saka Bettany", "civilian/female/civilian-dockworker-female"),
            Arrive = ["İlk ezgiden önce burada herkes fısıldıyor. Sunağın üstünde insan boyunda altın bir terazi duruyor. Kefelerinde para yerine su tasları var.",
                "K|“Dua eden sağdan girer, davası olan soldan. Çoğu iki kapıyı da dener.”"],
            Looks = "“Aharon’a anlatılacak şey, bir hükmün önünde ne yaptığındır. Senin üstünde daha yol tozu var. Bir haksızlığa rastla, sonra gel.”",
            Talk =
            [
                new("K|“Aharon’a güneş derler. Güneş haklıya da vurur haksıza da. Adalet gölgede başlıyor, o kısmı bize bırakmış.”"),
                new("K|“Kızılburç’ta taç giyen, elini bir teraziye basar. Enver Aldren de bu inançtandı. Terazi bunu bilmez, o yalnız ağırlık bilir.”"),
                new("K|“Eski bir adak levhası var, imzasız. ‘Cezası yalnız bana’ yazıyor. Cevap hanesi boş. Burada boş bırakılmış tek hane o.”", s => Echoes.Heard(s.Story, 6)),
                new("O|“Ben tanrıdan önce tenekeyi tartarım. Dibi delik mi, değil mi. Çoğu dava oradan çıkıyor.”")
            ],
            Unbound = "K|“Söz vermeden de tartılır insan. Gün batınca kefeleri indiririz, hepsi bu.”",
            Elsewhere = "K|“Başka kapıya söz vermişsin. Olsun. Su, kimin tanrısı kim diye sormuyor.”",
            Schooled = "K|“Tapınakta okumuşsun, basamağı atlayışından belli. Üçüncüsü hep yüksektir.”",
            DebtLine = "K|“Kefe sana doğru eğik duruyor. Kimse itmedi.”",
            Favor = "Denk kefe", Gift = "İkna ve karizma zarları +2", Hours = 72,
            Sign = "Yüksek pencereden düşen ışık boş kefeye kaydı. Kefe bir parmak indi. Edwyn yukarı bakıyor. “Buluttur” diyor, pek inanmadan.",
            Vow = "Kimsenin malına el uzatmayacağım.", How = "Süre dolana kadar çalma.", Count = Thefts,
            Broken = "Söz verdin, sonra başkasının malına elini uzattın.", Shadow = "Eğik kefe", ShadowText = "İkna ve karizma zarları −1",
            Labor = "aşağı mahalleye su taşı", LaborHours = 4,
            LaborDone = "Otuz iki testi taşıdın. Sonuncusunu verdiğin kadın “Dünkü adam daha hızlıydı” dedi. Dün kimse gelmemişti.",
            Niche = "Nişte iki parmak boyunda bir terazi var. Altında: “Asıl büyüğü Kehribar Vahası’nda, Firuze tapınağında. Orada su tartar.”",
            CampGift = "Matarandan iki yudum su döktün, taşın iki yanına, elinden geldiği kadar eşit.",
            EndKept = "Vahadaki terazide su hâlâ ilk ezgiden önce sayılıyor. Hasta düşen sayıcının yerine geçen, ilk gün hep senin nasıl böldüğünü anlatıyor.",
            EndDebt = "Firuze tapınağında bir kefe hâlâ parmak kadar eğik duruyor. Edwyn onu düzeltmiyor. “Sahibi gelsin” diyor.",
            EndNew = "Aharon’a verdiğin söz yarım kalmadı, yalnız sınanmadı. Edwyn defterinde adının yanını boş bırakmış."
        },
        new("nymera", "Nymera", "Ölüm, huzur ve ruhlar", "Beyaz kuzgun", "Kayıp isimler şapeli, Fener Koyu", Region("lantern-bay"), "Boş sandalye")
        {
            Keeper = Voice("Rahibe Solenne", "civilian/female/civilian-pilgrim-female"), Other = Voice("Ağcı Hesper", "profession/female/profession-fisher-female"),
            Arrive = ["Mumların arasından geçiyorsun. Perdenin ardında bir yatak, yatakta yaşlı bir fener bekçisi var. Yanındaki sandalye boş. Yanlışlıkla boş değil.",
                "K|“Kapıyı aralık bırak” diyor rahibe. “Beklediği kişi yolunu bulsun.” Sana mı söyledi, dua mı ediyor, belli değil."],
            Looks = "“Birinin yanında durduğun bir geceyi anlatırsın burada. Daha öyle bir gecen yoksa acele etme. Kimse etmez.”",
            Talk =
            [
                new("K|“Önce kimi beklediğini sorarız. İsim verirse haber yollarız. Gelen olmazsa sandalyeye biz otururuz. Din dediğin burada aşağı yukarı bu kadar.”"),
                new("K|“Derler ki Nymera, insanın en güvende hissettiği yüzle gelirmiş. Kimi anasını görür, kimi eski bir arkadaşını. Gördüm diyeni çok dinledim. Bilen görmedim.”"),
                new("K|“Bazısının kapısını sevdiği biri açar gibi olur. Ruh muydu, düş müydü, bana sorma. Ben sandalyeye bakarım.”", s => Echoes.Heard(s.Story, 10)),
                // Aynı inançtan bir yoldaş yanındaysa rahip onu da görür.
                new("K|“Arkadaşınız sandalyeyi yatağa iki parmak yaklaştırdı” diyor rahibe. “Yıllardır yanlış yerde duruyormuş.” Yurien özür diler gibi bakıyor.", s => s.Companions.Party.Any(x => x.Faith == "nymera")),
                new("O|“Kuzgunu beyaz yapmışlar ki karanlıkta görünsün. Ben olsam fener balığı koyardım.”")
            ],
            Unbound = "K|“Sandalye inananı ayırmaz, yorulanı ayırır. Otur.”",
            Elsewhere = "K|“Sözün başka yerdeymiş. Hastalar bunu sormuyor. Elin sıcak mı, ona bakıyorlar.”",
            Schooled = "K|“Duayı bizden düzgün söylüyorsun. Biz yıllardır ikinci kelimeyi yutuyoruz.”",
            DebtLine = "K|“Kızmıyoruz. Sandalye seni bekliyor, o kadar. Sandalyelerin sabrı bizimkinden iyi.”",
            Favor = "Aralık kapı", Gift = "Kamp uykusu yaralardan 12 saat daha siler, kâbus gelmez", Hours = 72,
            Sign = "Sönük mumlardan biri kendi kendine yandı. Solenne gidip üfledi. “Fitili sıcak kalmıştır” dedi. Mum sabahtan beri sönüktü.",
            Vow = "Bir geceyi nöbet tutarak geçireceğim.", How = "Kampta “Bölerek uyu, arada nöbet tut” seçeneğiyle bir gece geçir.", Count = s => Number(s, "faith:watched"), Needs = 1,
            Broken = "Nöbet sözü verdin, bütün geceleri uyudun.",
            Labor = "sabaha kadar sandalyede otur", LaborHours = 8,
            LaborDone = "Yaşlı bir marangozun yanında oturdun. Bütün gece tavandaki kirişi eleştirdi. Gün doğarken sustu. Uyumuş, horluyordu.",
            Niche = "Nişte beyaz bir kuzgun, önünde oyuncak kadar bir sandalye var. Altında: “Büyüğü Fener Koyu’nda, kayıp isimler şapelinde.”",
            CampGift = "Ateşin yanında bir kişilik yer ayırdın. Heyben oraya kaymak istedi, izin vermedin.",
            EndKept = "Fener Koyu’ndaki şapelde bir sandalyenin arkalığında senin sırtının izi var. Rahibe Solenne yenisini istemiyor.",
            EndDebt = "Kayıp isimler şapelinde bir sandalye hâlâ boş duruyor. Üstüne kimse heybe koymuyor.",
            EndNew = "Nymera’nın şapelinde adını soran olursa Solenne “Gelir” diyor. Başka bir şey eklemiyor."
        },
        new("tharok", "Tharok", "Savaş, cesaret ve fedakârlık", "Kırık kılıç", "Ortak nöbet karakolu, Yelhisar", Region("windmill-steppe"), "Kırık kılıç")
        {
            Keeper = Voice("Çavuş Dragha", "profession/female/profession-blacksmith-female"), Other = Voice("Onbaşı Wystan", "profession/male/profession-town-guard-male"),
            Arrive = ["Sınırın iki yakasından iki nöbetçi aynı masada oturuyor. Aralarında, ortadan kırılmış bir kılıç yatıyor. İkisi de ona değmeden önce eldivenini çıkarıyor.",
                "K|“Çay sıcak, kılıç ikimizden de yaşlı. Hangisine önce uzanırsan uzan, yavaş.”"],
            Looks = "“Tharok’a zafer anlatılmaz, onu meyhanede anlatırsın. Gücün yeterken durduğun ya da yetmezken durmadığın bir an olsun, sonra otur.”",
            Talk =
            [
                new("K|“Kılıç neden kırık? Bizim yakada, son vuruşu yapmamak için kendi dizinde kırmış derler.”"),
                new("O|“Bizim yakada demir ucuzdu derler.”"),
                new("K|“Gorak Demirkıran da bu inançtandı. Teslim olana dokunma, sözünü tut, düşmanının mezarından ot yol. Üçü de dövüşmekten zordur.”"),
                new("K|“Çavuşun kılıca bakmadan eldivenini çıkardı” diyor Dragha. “Söylemeden yapanı severim.” Edda çoktan bardakları saymış. Biri eksikmiş.", s => s.Companions.Party.Any(x => x.Faith == "tharok")),
                new("O|“Nöbeti onunla tutuyorum diye köyde laf ettiler. Gelsinler, onlarla da tutarım.”")
            ],
            Unbound = "K|“Söz vermiyorsan iyi. Tutamayacağı sözü bu masada bırakan çok oldu, süpürmesi bana düşüyor.”",
            Elsewhere = "K|“Başkasına söz verdin demek. Onu tut. Tharok, tutulan sözün kime verildiğine bakmaz.”",
            Schooled = "O|“Tapınak çocuğu musun sen? Selamın fazla düzgün. Burada başını eğmen yeter.”",
            DebtLine = "K|“Birini korkutmuşsun. Biliyorum, çünkü korkutulan hep buraya gelir. Seni şikâyet etmedi. Yalnız çayını bitiremedi.”",
            Favor = "Kırık ağız", Gift = "Savaşta isabet +1", Hours = 48,
            Sign = "Fener titredi. Duvarda kılıcın iki yarısının gölgesi bir an tek parça göründü. Wystan gözünü ovuşturuyor. Dragha çay koyuyor.",
            Vow = "Silahsız kimseye gözdağı vermeyeceğim.", How = "Süre dolana kadar yerleşimlerde tehdit etme.", Count = Threats,
            Broken = "Silahsız birini korkuttun.", Shadow = "Kör ağız", ShadowText = "Savaşta isabet −1",
            Labor = "sınırdaki eski mezarların otunu yol", LaborHours = 5,
            LaborDone = "On dokuz mezar. Yarısında Kızılburç harfi var, yarısında Drakmor. Ot hiçbirinde taraf tutmamış.",
            Niche = "Nişte iki parça bir kılıç var, arası bilerek boş. Altında: “Eşi Yelhisar karakolunda. İki yaka birlikte bekler.”",
            CampGift = "Silahını taşın yanına koydun, kabzası karanlığa dönük. Gelen önce tutabilsin.",
            EndKept = "Yelhisar karakolunda kırık kılıcın yanında üçüncü bir bardak duruyor. Yabancı biri uzanınca Wystan “O dolu” diyor. Boş.",
            EndDebt = "Dragha’nın masasında senin koyduğun yer hâlâ boş. Üstüne ekmek kırıntısı bile düşürmüyorlar.",
            EndNew = "Karakolun defterinde adın yazıyor. Karşısında “söz verdi” diyor. Gerisini Tharok’a bırakmışlar."
        },
        new("sylvaera", "Sylvaera", "Doğa, yaşam ve bereket", "Gümüş ağaç", "Oyuk ağaç, Akhuş Geçidi", Region("birch-ford"), "Gümüş fidan")
        {
            Keeper = Voice("Druid Faelwen", "profession/female/profession-healer-apothecary-female"), Other = Voice("Bahçıvan Tansy", "profession/female/profession-farmer-female"),
            Arrive = ["Oyuk ağacın içi reçine ve yağmur kokuyor. Taşın çatlağından gümüş yapraklı, kol boyunda bir fidan çıkmış.",
                "K|“Ayağını oraya basma. Orası geçen yılın yaprağı, gelecek yılın toprağı.”"],
            Looks = "“Bir ağaca, bir hayvana, bir ırmağa ne yaptın? Hiçbir şey mi? O da olur. Hiçbir şey yapmamak da bazen iyidir, ama anlatması kısa sürer.”",
            Talk =
            [
                new("K|“Doğuma herkes gelir, ekmek getirir. Çürümeye kimse gelmez. Oysa ekmeği o yapıyor.”"),
                new("K|“Orman yanınca ağlarım, sonra mantar toplarım. İkisi de ibadet.”"),
                new("O|“Fidan her yıl bir dalını kendi düşürür. Hangisi diye bahse giriyoruz. Bu yıl kazandım. Üçüncü dal, güney yanı.”"),
                new("K|“Ben bahse girmem. İzlerim.”")
            ],
            Unbound = "K|“Ağaç da kimseye söz vermedi. Yine de her bahar geliyor.”",
            Elsewhere = "K|“Başka kapıdan gelmişsin, kokusu üstünde. Sarmaşığa bak, o da tek duvara tutunmaz.”",
            Schooled = "O|“Kitapta ‘bereket’ yazar, değil mi? Elini toprağa sok. Yazmadıkları kısım o.”",
            DebtLine = "K|“Ardında açık köz kalmış. Bir karınca yolu değişti. Küçük şey. Karıncaya sorarsan büyük.”",
            Favor = "Gümüş dal", Gift = "Kampına vahşi hayvan gelmez", Hours = 72,
            Sign = "Rüzgâr yokken tek bir yaprak düştü, omzuna kondu. Gümüş sandın, avucuna alınca yeşildi. Faelwen geri istemedi.",
            Vow = "Kampımdan ayrılırken külümü örteceğim.", How = "Kampı toplarken “Ateşi örtüp izleri sil” seçeneğini kullan.", Count = LastAsh,
            Broken = "Kampından ayrıldın, külün açık kaldı.", Shadow = "Küskün toprak", ShadowText = "Kampta hayvan ihtimali %6 artar",
            Labor = "yanık toprağa fidan dik", LaborHours = 3,
            LaborDone = "On iki fidan diktin. Tansy üçünü söküp düzgün dikti. Dokuzu senin.",
            Niche = "Nişte gümüş yapraklı minik bir ağaç var. Altında: “Canlısı Akhuş Geçidi’nde, oyuk ağacın içinde. Üstüne basma.”",
            CampGift = "Taşın dibine bir ekmek ufağı gömdün. Karıncalar çoktan haber almış.",
            EndKept = "Akhuş’taki oyuk ağacın önünde bir sıra küçük filiz var. Tansy hangisinin seninki olduğunu biliyor, söylemiyor, bahis açıyor.",
            EndDebt = "Bir kamp yerinde açık bıraktığın kül hâlâ görünüyor. Ortasında tek bir ot çıkmış. Faelwen onu her hafta ziyaret ediyor.",
            EndNew = "Gümüş fidan bu yıl da bir dalını düşürdü. Faelwen onu sana ayırdı, gelirsin diye."
        },
        new("vaelith", "Vaelith", "Bilgi, büyü ve merak", "Açık kitap", "Mavi Akademi’nin araştırma odası, Kızılburç", StoryCatalog.Redburg, "Açık kitap")
        {
            Keeper = Voice("Usta Zilvra", "profession/female/profession-scholar-scribe-female"), Other = Voice("Nackle Ondalık", "civilian/male/civilian-villager-elder-male"),
            Arrive = ["Geniş masada iki defter yan yana açık duruyor. Biri mürekkeple ve sabırla yazılmış, öteki kurşunkalemle ve öfkeyle. Aralarındaki büyük kitabın sayfası boş.",
                "K|“Hoş geldin. Şu an tartışmıyoruz.”\nO|“Tartışıyoruz.”"],
            Looks = "“Öğrendiğin bir şeyi birine verdiğin oldu mu? Olmadıysa üzülme, çoğumuz önce topluyoruz. Kitap bekler, sayfası bol.”",
            Talk =
            [
                new("K|“Vaelith’in kitabı hep açıktır. Kapatan olursa yer ayracını saklar, gücenir.”"),
                new("O|“Elli dokuz kez dua ettim, otuz birinde yağmur yağdı. Dua etmediğim elli dokuz günde de otuz bir. Araştırma sürüyor.”"),
                new("K|“Bildiğini saklayan bir ustam vardı. Öldüğünde neyi kaybettiğimizi bile yazamadık.”"),
                new("O|“O usta bendim diyecek diye bekliyorum her seferinde. Ben ölmedim.”")
            ],
            Unbound = "O|“Kararsızlık da bir sonuçtur.” Gerçekten yazıyor.",
            Elsewhere = "K|“Başka bir tanrıya bağlıymışsın. Not düşelim, karşılaştırırken işe yarar.”",
            Schooled = "K|“Tapınak eğitimi almışsın. Dipnota önce bakışından anladım.”",
            DebtLine = "K|“Merak borcun var. Faizi yok, can sıkıntısı var.”",
            Favor = "Açık sayfa", Gift = "Zekâ zarları +2", Hours = 72,
            Sign = "Kitabın sayfası kendi kendine çevrildi. Nackle pencereyi kapattı, sayfa bir daha çevrildi. “İlginç” dedi, üçüncü deneme için pencereyi açtı.",
            Vow = "Daha önce bakmadığım üç şeye bakacağım.", How = "Odalarda incelemediğin nesneleri ya da yoldaki yeni karşılaşmaları say.", Count = Looked, Needs = 3,
            Broken = "Merak sözü verdin, üç gün önüne baktın.",
            Labor = "bir sayfayı on kez çoğalt", LaborHours = 5,
            LaborDone = "On kopya çıkardın. Yedincide bir harf atladın, cümle güzelleşti. Nackle yanlış olanı, Zilvra doğru olanları sakladı.",
            Niche = "Nişte tırnak kadar açık bir kitap var. Altında: “Okunacak boyu Kızılburç’ta, akademinin araştırma odasında.”",
            CampGift = "Toprağa parmağınla bir soru yazdın. Rüzgâr önce soru işaretini aldı.",
            EndKept = "Kızılburç’taki açık kitapta senin satırının altında kırk bir ayrı el yazısı var. Nackle otuz sekizinin doğru olduğunu söylüyor.",
            EndDebt = "Açık kitapta senin adına ayrılmış yarım sayfa duruyor. Zilvra kimseye yazdırmıyor.",
            EndNew = "Açık kitabın sayfası senin satırında kaldı. Nackle her sabah bakıyor, çevrilmiş mi diye."
        },
        new("morveth", "Morveth", "Karanlık, sırlar ve aldatma", "Siyah maske", "Yankılı sarnıç, Kharad’ın altı", SlateMines.Cistern, "Siyah maske")
        {
            Keeper = Voice("Bekçi", "civilian/female/civilian-refugee-female"), Other = Voice("Yankı", ""),
            Arrive = ["Sarnıçta her ses üç kere geri geliyor. Kemerin altında siyah bir maske asılı. Önünde durunca kendi nefesini bile duymuyorsun.",
                "K|“Adını söyleme. Sormadım zaten.”"],
            Looks = "“Bir sır getir demiyorum. Birinin sırrını taşımadığın bir gün olsun, yeter. O zaman konuşuruz. Yani susarız.”",
            Talk =
            [
                new("K|“Buraya hırsız da gelir, hırsızdan kaçan da. Maske ikisini ayırmaz. Ben de ayırmam, karanlık.”"),
                new("K|“Her gerçek, söylenmeyi hak etmez.”\nO|“…etmez… mez… ez…”"),
                new("K|“Zulümden kaçan bir kadın burada kırk yıl başka adla yaşadı. Gerçek adını giderken bana bıraktı. Hâlâ bende. Soran olmadı.”"),
                new("O|“…olmadı… madı… dı…”")
            ],
            Unbound = "K|“Söz vermiyorsun. Akıllıca. Bunu da kimseye söyleme.”",
            Elsewhere = "K|“Başka bir tanrıya söz verdiğini biliyorum. O senin burada olduğunu bilmiyor. Benden duymaz.”",
            Schooled = "K|“Tapınaklarda bizi hızlı geçerler. ‘Aldatma’ der, sayfayı çevirirler.”",
            DebtLine = "K|“Bir sır taşınmış. Kimin taşıdığını söylemem. Sana bile.”",
            Favor = "Örtülü yüz", Gift = "Çeviklik zarları +2", Hours = 72,
            Sign = "Maskenin göz yerinden bir damla su süzüldü. Nemdir. Burası sarnıç, hep nemdir.",
            Vow = "Bana emanet edilen sırrı kimseye taşımayacağım.", How = "Süre dolana kadar gizli haberleri aktarma, kimsenin adını verme.", Count = Betrayed,
            Broken = "Sana söyleneni başkasına taşıdın.", Shadow = "Açık yüz", ShadowText = "Çeviklik zarları −1",
            Labor = "karanlıkta kimseye seslenmeden bekle", LaborHours = 6,
            LaborDone = "Altı saat kimseye seslenmedin. Yanında biri daha varmış. Çıkarken öğrendin.",
            Niche = "Nişte siyah bir maske var. Altındaki yazı kazınmış. Parmağını sürünce okunuyor: “Kharad’ın altı. Sarnıç. Yalnız gel.”",
            CampGift = "Taşa bir şey fısıldadın. Taş kimseye söylemedi.",
            EndKept = "Kharad’ın altındaki maske yerinde duruyor. Bekçiye seni soran olmuş. “Öyle birini tanımam” demiş. Çok nazikçe.",
            EndDebt = "Sarnıçta artık bir ses dört kere geri geliyor. Dördüncüsü seninki.",
            EndNew = "Morveth’e bir söz verdin. Hangi söz olduğunu bilen iki kişi var, ikisi de susuyor."
        },
        new("eryndra", "Eryndra", "Deniz, yolculuk ve özgürlük", "Mavi pusula", "Kılavuz tapınağı, Altın Liman", WorldLocationCatalog.GoldPort, "Dar sıra")
        {
            Keeper = Voice("Kapıcı Cerys", "profession/female/profession-innkeeper-female"), Other = Voice("Tayfa Ferrol", "civilian/male/civilian-dockworker-male"),
            Arrive = ["Tapınağın deniz yanında duvar yok. Eşikten sonra üç basamak iniyor, gerisi su. Dar bir sırada üç kişi uyukluyor, bir tavuk nöbet tutuyor.",
                "K|“Ayaklarını sil, gerisi serbest. Kapıyı arıyorsan yok. Kilitleyemeyelim diye söktük.”"],
            Looks = "“Burada anlatılan şey, birinin yoluna devam edebilmesidir. Senin henüz öyle bir hikâyen yoksa sıra orada. Dinle, uyu, tavuğu sev.”",
            Talk =
            [
                new("K|“Mavi pusula kuzeyi göstermez. İlk kaçıp gelen, iğnesini eşiğe çevirmiş. Düzelten olmadı.”"),
                new("K|“Sığınanı geri veren rahip görevini bırakır. Benden önceki öyle gitti. Kendi yürüdü, o da bir yolculuk.”"),
                new("O|“Ben uyumuyorum, gemimi bekliyorum. Dokuz gündür.”"),
                new("K|“Eryndra denize bakar derler. Bence iskeleye bakıyor, geç kalan var mı diye.”")
            ],
            Unbound = "K|“Verme zaten. Bağlanmadan gelen çok, hepsine yer var. Derdimiz söz değil, sıra. Dar.”",
            Elsewhere = "K|“Başka tanrının yolcususun. Olur. Liman burası, herkes başka yerden gelir.”",
            Schooled = "K|“Tapınakta okuyan ilk gün kapıyı çalıyor. Kapı yok, yine çalıyor.”",
            DebtLine = "K|“Kapına geleni geri yollamışsın. Bizim kapı sana yine açık. Borcunu içeride konuşuruz.”",
            Favor = "Açık deniz", Gift = "Kötü hava yolunu uzatmaz", Hours = 72,
            Sign = "Pusulanın iğnesi döndü, bir an sana durdu, sonra yine eşiğe. Cerys “Gemi yanaşıyor, demirindendir” dedi. Ufukta gemi yoktu.",
            Vow = "Ateşime gelen yolcuyu geri çevirmeyeceğim.", How = "Kampına gelen ziyaretçiyi yola geri yollama.", Count = s => Number(s, "faith:refused"),
            Broken = "Ateşine geleni karanlığa geri yolladın.",
            Labor = "bir gece iskelede fener tut", LaborHours = 6,
            LaborDone = "Altı saat fener tuttun. Tek bir kayık yanaştı, o da yön sormaya. Teşekkür etmeden gitti. Doğru yöne gitti.",
            Niche = "Nişte mavi bir pusula var, iğnesi sana dönük. Altında: “Eşi Altın Liman’da, Kılavuz tapınağında. Kapı arama.”",
            CampGift = "Çizmelerini taşın iki yanına kapı gibi dizdin, burunları dışarı.",
            EndKept = "Altın Liman’daki sıra o kış iki karış uzatıldı. Ucundaki yere kimse heybesini koymuyor. “Biri açtı orayı” diyorlar.",
            EndDebt = "Kılavuz tapınağının kapısı hâlâ yok. Cerys eşikte bazen durup bakıyor. Geri yolladığın yolcu gelir diye değil, sen gelirsin diye.",
            EndNew = "Eryndra’ya söz verdiğin gün Ferrol’un gemisi geldi. Seninle ilgisi yok diyor. Yine de tayfaya anlatıyor."
        },
        new("chronar", "Chronar", "Zaman, hafıza ve kader", "Kum saati", "Çan kulesi, Buzul Manastırı", Region("glacier-monastery"), "Kum saati")
        {
            Keeper = Voice("Keşiş Osmund", "civilian/male/civilian-pilgrim-male"), Other = Voice("Çancı Edrik", "civilian/male/civilian-villager-adult-male"),
            Arrive = ["Çan kulesinin korkuluğunda, karın üstünde bir kum saati duruyor. Kumu beyaz. Belki de kardır.",
                "K|“Geç kalmadın. Erken de gelmedin. Bunu herkese söylerim, herkes rahatlar.”"],
            Looks = "“Kaybolacakken tuttuğun bir şey var mı? Bir ad, bir ses, bir gün. Yoksa bekleriz. Burada en iyi yaptığımız iş o.”",
            Talk =
            [
                new("K|“Chronar bütün ihtimalleri görür derler. Hangisini seçeceğini görmek için o da bekler. Beklerken ne yapıyor, onu yazmamışlar.”"),
                new("K|“Geçmişi değiştirmek isteyen çok gelir. Saati ters çeviririm. Kum yine aşağı akar.”"),
                new("O|“Zaman onun işi, gürültü benim.”"),
                new("K|“Bir tanıklık kaybolunca takvim eksilmez. Eksilen biziz.”")
            ],
            Unbound = "K|“Daha karar vermemişsin. Bunu görmek güzel. Bu kulede seyredecek az şey var.”",
            Elsewhere = "K|“Başkasına söz vermişsin. Ne kadar sürer diye sorma, biliyormuş gibi yaparım.”",
            Schooled = "K|“Tapınaklarda Chronar’ı en sona bırakırlar. Ders hep yetişmez.”",
            DebtLine = "K|“Yarım kalan bir iş var. Ben söylemedim, kum söyledi. Yarısında durmuş.”",
            Favor = "Geri verilen saat", Gift = "Kampta uyku 2 saat kısalır, dinlenme tam kalır", Hours = 72,
            Sign = "Kumun son tanesi havada asılı kaldı. Gözünü kırpınca düştü. Osmund o sırada başka yere bakıyordu, ya da öyle diyor.",
            Vow = "Aldığım süreli işi yarım bırakmayacağım.", How = "Yerleşimlerde aldığın bir işi bırakma, vaktini de geçirme.", Count = Unfinished,
            Broken = "Aldığın bir iş yarım kaldı.",
            Labor = "kum saatini yedi kez çevir", LaborHours = 4,
            LaborDone = "Yedi kez çevirdin. Hiçbiri ötekiyle aynı sürmedi. Osmund bunu bilerek mi söylemedi, soramadın.",
            Niche = "Nişte bir kum saati var, kumu yarıda durmuş. Altında: “Akanı Buzul Manastırı’nda, çanın yanında.”",
            CampGift = "Avucundaki külü yavaş yavaş taşın üstüne boşalttın. Saymadın.",
            EndKept = "Buzul Manastırı’nda bir defterde, senin seçtiğin gün kendi el yazınla duruyor. Osmund arada bir okuyor, yanlış okuyup düzeltiyor.",
            EndDebt = "Çan kulesindeki kum saati yan yatmış duruyor. Edrik düzeltecek oluyor, Osmund bırakmıyor. “Yarım kalan onun” diyor.",
            EndNew = "Keşiş Osmund defterini kapatmadan önce hep aynı satıra bakıyor. Senin satırın. Sonunda nokta yok."
        }
    ];
}
