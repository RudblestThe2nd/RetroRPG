using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// Bir odada bulunan iz. Spots: izin görüldüğü oda ve inceleme noktası. Arşive giremeyen oyuncu aynı izi okuma odasında bulur.
// Year ve People yanlış bağın neden tutmadığını söylemek içindir, oyuncuya doğrudan gösterilmez.
public sealed record Clue(string Id, int Echo, string Title, string Text, int Year, string[] People, params (string Room, string Point)[] Spots);

// Geçmişin bir sahnesi. İki iz bağlanınca açılır. Journal, sahneden sonra günlükte kalan tek satırdır.
public sealed record Echo(int Number, string Title, string First, string Second, string Journal, EchoPage[] Pages);

// Picture: “ates” gibi bir anı resmi ya da “oda:03/ors-bg” gibi bir oda resmi.
public sealed record EchoPage(string Text, string Picture, EchoPlay Play = EchoPlay.None);

// Oyuncunun elinin değdiği anlar: Marcus’un susması, Gorak’ın okuması, alevin korunması, eksik nota.
// Music ezgiyi baştan sona çalar, Stuck son notadan önce durur. Oyuncu ezgiyi Y01’de duyar, Y11’de tamamlar.
public enum EchoPlay { None, Silence, Read, Flame, Tune, Music, Stuck }

public enum LinkResult { Opened, Heard, Wrong }

// Kanıt Defteri: Y02–Y11. Sıra değişmez, hiçbir zar ya da sınıf zinciri kilitlemez.
// Defter yalnız bulunan izi gösterir. Sıradaki yerin adını ve kaç iz kaldığını söylemez.
public static class Echoes
{
    private const string Archive = "01-05", Reading = "08-06", Smithy = "03-08", Registry = "03-09", Voss = "01-04", Clans = "03-10",
        Graveyard = "09-01", Tent = "03-12", School = "03-13";

    public static readonly Clue[] Clues =
    [
        new("sefer-haritasi", 2, "Mühürlü sefer haritası", "Mührü açılmış bir sefer haritası. Alt köşesine biri gümüş para bastırmış, izi hâlâ belli. Kenarında küçük çarpılar var.",
            1431, ["Enver", "Gorak"], (Archive, "Harita masası"), (Reading, "Kitap sehpası")),
        new("maas-defteri", 2, "Boş kalan maaş satırı", "Aynı bölüğün maaş defteri. Enver Aldren, iki gümüş. Altındaki satırda Gorak’ın adı var, karşısı boş.",
            1431, ["Enver", "Gorak"], (Archive, "Taş niş"), (Reading, "Kitap rafları")),

        new("carpilar", 3, "Haritadaki çarpılar", "Çarpıları bir daha saydım. Hiçbiri bir şehrin üstünde değil. Yanlarında köprü, kitaplık ve şifahane işaretleri duruyor.",
            1462, ["Ustalar"], (Archive, "Harita masası"), (Reading, "Kitap sehpası")),
        new("isim-levhasi", 3, "İsimlerin levhası", "Adlar alfabeye göre değil, güne göre dizilmiş. Hepsi 1462’nin aynı kışından. Yanlarında yaşları yazıyor: 912, 784, 846, 698, 955.",
            1462, ["Ustalar"], (Archive, "Grifonlu kapı"), (Reading, "Küçük oturak")),

        new("paylasim-belgesi", 4, "Paylaşım belgesi", "1468. Bir ülke ikiye ayrılmış. Enver’in adının yanında unvan için yer bırakılmış, o yer boş.",
            1468, ["Enver", "Gorak"], (Archive, "Taş niş"), (Reading, "Kitap rafları")),
        new("iki-muhur", 4, "Aynı mumdan iki mühür", "İki mührün mumu tek seferde dökülmüş. Biri ötekinin kenarına binmiş, sahipleri omuz omuza durmuş olmalı.",
            1468, ["Enver", "Gorak"], (Archive, "Kitaplık"), (Reading, "Kitap sehpası")),

        new("ors-yildizi", 5, "Örsün altındaki yıldız", "Örsün altında bir yıldız damgası var. Bu ocakta nal, menteşe ve saban demiri dövülmüş. Tek bir kılıç kalıbı yok.",
            1468, ["Enver"], (Smithy, "Örs")),
        new("arazi-kaydi", 5, "Yıldız damgalı arazi kaydı", "Aynı yıldız damgası bir arazi devrinin altında. Alan kişi Helena Voss. Yer, Ayazçam Geçidi’nin batısı.",
            1468, ["Enver", "Helena"], (Registry, "Sicil çekmeceleri")),

        new("iki-mezar", 6, "Pencereden görünen iki taş", "Bahçede yan yana iki mezar taşı var. Marcus ve Helena. Pencerenin iç pervazına da aynı iki ad kazınmış.",
            1470, ["Marcus", "Helena"], (Voss, "Pencere")),
        new("cift-dipli-cekmece", 6, "Çift dipli çekmece", "Tapu Helena Voss adına. Altındaki tahta tok ses vermiyor. Çekmecenin ikinci bir dibi var ve içinde el yazması bir defter duruyor.",
            1469, ["Marcus", "Helena"], (Voss, "Çekmece")),

        new("davet", 7, "Defterin arasındaki davet", "Tek satırlık bir davet: “Yalnız gel, Gorak.” Marcus imzasını atmış, sonra adını bir kez daha yazmış.",
            1469, ["Marcus", "Gorak"], (Voss, "Çekmece")),
        new("masadaki-oluk", 7, "Masadaki ince oluk", "Tahtada satır boyunca giden ince bir oluk var. Biri burada bütün gece, harfleri tek tek parmağıyla izleyerek okumuş.",
            1469, ["Gorak"], (Voss, "Yemek masası")),

        new("oturum-gunu", 8, "Mektubun arkasındaki gün", "Davetin arkasında başka bir el var: “Dokuz Klan yarın toplanacak.” Harfler iri, sonradan öğrenilmiş gibi.",
            1469, ["Gorak"], (Voss, "Çekmece")),
        new("cekilme-tutanagi", 8, "Çekilme tutanağı", "O günün tutanağı bir kralın sözüyle bitiyor. Sonraki sayfa boş, ondan sonraki de.",
            1469, ["Gorak"], (Clans, "Meclis kürsüsü")),

        new("kroki", 9, "Marcus’un krokisi", "Çekmecenin dibinde eski bir sefer krokisi kalmış. İki dağ tepesi ve bir para izi. Yanına tek kelime yazılmamış.",
            1431, ["Enver", "Gorak", "Marcus"], (Voss, "Çekmece")),
        new("oyuktaki-gumus", 9, "Oyuktaki gümüş", "Dördüncü taşın korunaklı oyuğunda eski bir gümüş duruyor. Kenarı boyunda taşınmaktan aşınmış. Oyuğun içine aynı paranın izi oyulmuş.",
            1431, ["Enver", "Gorak"], (Graveyard, "Dördüncü taş")),

        new("kutudaki-defter", 10, "Metal kutudaki defter", "Kutunun mührü sağlam. İçinde el yazması bir defter var. Harfler sayfa sayfa büyüyor. Kapağında bir başparmak izi kalmış.",
            1469, ["Gorak"], (Tent, "Katlı bez")),

        new("fazladan-yildiz", 11, "Fazladan bir yıldız", "Boyaların arasında çok eski bir çocuk resmi saklanmış. Gökyüzünde bir yıldız fazla. Kâğıdın köşesinde küçük bir L var.",
            1460, ["Lilia", "Elenor"], (School, "Kitaplık")),
        new("takilan-kutu", 11, "Takılan müzik kutusu", "Taburenin altında bir müzik kutusu var. Kurulunca hep aynı yerde takılıyor. Tarağın bir dişi kırık.",
            1460, ["Lilia", "Elenor"], (School, "Alçak tabure"))
    ];

    // Y01. Yeni oyunda kervandan önce kendiliğinden oynar, iz istemez. Yalnız herkesin bildiği geceyi gösterir.
    public static readonly Echo Opening = new(1, "Kızıl Gece", "", "", "Haritamda bir yol var. Yeşilgeçit’te onu hatırlayan birini bulmalıyım.",
        OpeningPages());

    private static EchoPage[] OpeningPages()
    {
        using var stream = typeof(Echoes).Assembly.GetManifestResourceStream("Opening.tr.json")!;
        var captions = System.Text.Json.JsonSerializer.Deserialize<string[]>(stream);
        if (captions is not { Length: 212 }) throw new InvalidDataException("Açılış için 212 kare bekleniyor.");
        return captions.Select((text, index) => new EchoPage(text, $"opening-v19/{index + 1}",
            (index + 1) switch { 76 => EchoPlay.Music, 110 => EchoPlay.Stuck, _ => EchoPlay.None })).ToArray();
    }

    // Konuşma satırları “Ad|söz” biçimindedir. Ekran adı altın renkle yazar.
    public static readonly Echo[] All =
    [
        new(2, "Bir gümüş ve bir harita", "sefer-haritasi", "maas-defteri", "Haritanın kenarındaki çarpılar birer şehir işareti olamayacak kadar sık.",
        [
            new("Haritadaki para izi parlıyor. Oda soğuyor. Kâğıdın yerinde karlı bir ordugâh var.", "ates"),
            new("Genç bir yarı ork maaş sırasından eli boş dönüyor. Önündeki asker kendi avucuna bakıyor. İki gümüşü var. Birini uzatıyor.", "ates"),
            new("Gorak|Bunu sana geri vereceğim.\nEnver|Önce şu kâğıtta adının nerede yazdığını öğrenelim. Gelecek ay ikimizin maaşını da sen alırsın.", "ates"),
            new("Yıllar geçiyor. Aynı iki adam sobanın başında bir haritaya eğilmiş. Masada küçük bir kızın saç bağı duruyor.", "soba"),
            new("Gorak|Bana bir şey yaptıracağı zaman önce sakalımı çekerdi.\nEnver|Sesini duymuyor numarası yapardın.\nGorak|Bir daha çeksin diye.", "soba"),
            new("Enver|Burası senin halkının olacak.\nGorak|Burası elflerin toprağı.\nEnver|Şimdilik.", "soba"),
            new("Soba sönüyor. Gorak o gümüşü hiç harcamamış. Boynunda taşıyor.", "soba")
        ]),
        new(3, "Sessiz Kış", "carpilar", "isim-levhasi", "Savaşı bitiren belgenin altında iki eski dostun mührü var.",
        [
            new("Levhadaki ilk ad kararıyor. 1462. Uzakta bir kubbenin ışığı titriyor.", "kubbe"),
            new("Nöbetçi, ustasından ezberlediği koruma sözlerini tekrarlıyor. Kubbenin yalnız bir köşesi aydınlanıyor.", "kubbe"),
            new("Bir çırak iki şişe tutuyor. İkisi de aynı renk. Hastaya bakıyor, kapıya bakıyor. Cevabı bilen kişi artık gelmeyecek.", "kubbe"),
            new("Ağaç köprü o sabah açılmıyor. İki kıyıdan insanlar birbirine bakıyor.", "kopru"),
            new("Haritadaki her çarpı bir insanmış. Her biriyle birlikte bir bilgi dalı da susmuş.", "kopru"),
            new("Üç yıl sonra bir elf imparator sarayından çıkıyor. Hazineleri geride kalmış. Elindeki ruloda çocuk işi, fazladan bir yıldız var.", "surgun")
        ]),
        new(4, "Çizgi yerinden oynamadı", "paylasim-belgesi", "iki-muhur", "Yelhisar’da bir demirci dükkânına kadar izini sürebiliyorum.",
        [
            new("Mum yeniden yumuşuyor. İki el aynı anda mühür basıyor.", "muhur"),
            new("Gorak’ın parmağı sınırın üstünde geziyor. Yıllar önce soba başında çizilen çizgi yerinden oynamamış.", "muhur"),
            new("Drakmor doğuyor. Bir yarı ork ailesi ilk evinin anahtarını alıyor. Anne kapıyı kapatınca duruyor.", "oda:06/boy-bg"),
            new("Kapının iç yüzünde boy çizgileri var. Daha önce burada büyümüş bir çocuğunki.", "oda:06/boy-bg"),
            new("Enver tacı eline alıyor, tartar gibi bakıyor, masaya geri koyuyor. Unvan için bırakılan yer boş kalıyor.", "tac")
        ]),
        new(5, "Taç ve örs", "ors-yildizi", "arazi-kaydi", "Kızıl Gece’den sağ çıkan muhafız, Ayazçam’ın batısına taşınmış.",
        [
            new("Enver|Bir şehri kaç günde alabileceğimi söyleyebilirim. İçinde doğacak bir çocuğun nasıl yaşayacağını benden çok daha iyi bilen biri var.", "tac"),
            new("Taç masada kalıyor. Bir çekiç örse iniyor.", "demirci"),
            new("Mahalleli selam verip geçiyor. Demirci bir menteşeyi suya daldırıyor. Artık kılıç dövmüyor.", "demirci"),
            new("Kancada eski bir kılıç asılı. Bir asker çocuğunu ondan uzak tutuyor.\nAsker|Ağzına dokunma. Son Hüküm kestiği yeri iyileştirmez.", "demirci"),
            new("Kapıda yaşlı bir adam duruyor. Koltuğunun altında bir tapu var. Demirciyle göz göze geliyorlar. İkisi de selam vermiyor.", "demirci")
        ]),
        new(6, "Son Tanık", "iki-mezar", "cift-dipli-cekmece", "Marcus bunu yıllarca saklamış. Defterin sonunda bir davet var.",
        [
            new("Defteri açıyorsun. Mürekkep, masanın altına yayılan şaraba dönüşüyor. 1460. Müzik kutusu son notasında takılıyor.", "gece", EchoPlay.Stuck),
            new("Artık Marcus’un gözlerinden görüyorsun. Ev sessiz. Saren yerde, hâlâ nefes alıyor. Enver’i görünce eli gevşiyor.", "gece"),
            new("Enver yanına diz çöküyor. Tek kelime etmeden onu öldürüyor.", "diz"),
            new("Enver|Marcus, senden bir ricam olacak. Saren’i benim öldürdüğümü kimseye söyleme.\nMarcus|O adam seni kurtarmak için kapıya koştu.\nEnver|Biliyorum.", "diz"),
            new("Marcus|Kimdi bunlar?\nEnver|Paralarını ben ödedim.", "diz"),
            new("İlk cenaze. İmparator Elenor özür diliyor. Kalabalığın içinde sensin, Marcus’un yerinde. Bir adım öne çıkıyorsun.", "cenaze", EchoPlay.Silence),
            new("Yıllar sonra, cephe gerisinde.\nMarcus|Kaç kişi öldü, biliyor musun?\nEnver|Biliyorum.\nMarcus|Hayır. Sayısını biliyorsun.", "cenaze"),
            new("Marcus askerliği bırakıyor. Helena’yla dağa çekiliyor. Deftere yalnız gördüklerini, duyduklarını ve kendi seçimini yazıyor.", "oda:01/voss-bg")
        ]),
        new(7, "Mektup", "davet", "masadaki-oluk", "Gorak’ın eve döndüğünde verdiği ilk emri Kharad’da aramalıyım.",
        [
            new("1469. Aynı oda, yeni bir mum. Marcus el yazmasını masaya koyuyor. Karşısındaki sandalye gıcırdıyor.", "mum"),
            new("Gorak parmağını ilk satırın altına koyuyor. Bir zamanlar arkadaşının ona öğrettiği gibi.", "mum", EchoPlay.Read),
            new("Gorak|O gece orada mıydın?\nMarcus|Evet.\nGorak|Bana geldiğinde saçımda hâlâ kızın ördüğü ip vardı.", "mum"),
            new("Gorak mektubu katlıyor. Boynundaki gümüşü avucunda sıkıyor. Nereye gideceğini söylemeden çıkıyor.", "mum"),
            new("Sabah Helena kapıda iki soğuk çay buluyor.", "oda:01/voss-bg")
        ]),
        new(8, "Bir kralın son emri", "oturum-gunu", "cekilme-tutanagi", "Yanına asker almamış. Yelhisar ile Ayazçam arasındaki aile mezarlığına gitmiş olabilir.",
        [
            new("Bakır ateşlikler yanıyor. Dokuz klan ayakta. Bir görevli sefer haritasını açmaya davranıyor. Gorak eliyle durduruyor.", "kral"),
            new("Gorak|Bir dostumla konuşmaya gidiyorum. Oradan sağ dönemeyebilirim.", "kral"),
            new("Gorak|Benim şahsi meselem yüzünden bu ülkenin tek bir evine asker haberi gitmeyecek.", "kral"),
            new("Tahtın işaretini masaya bırakıyor. Ordu kalıyor, muhafızlar kalıyor. Sade kıyafetleriyle, yalnız kendi baltasıyla çıkıyor.", "kral"),
            new("Kapı kapanıyor. Kâtip kalemini kaldırıyor. Bundan sonrasını gören kimse yok.", "oda:03/klan-bg")
        ]),
        new(9, "Dördüncü taş", "kroki", "oyuktaki-gumus", "Bu oyuğu daha önce gördüm. Krokideki iki tepeyi mezar taşının hizasına getirmeliyim.",
        [
            new("Gümüşü krokideki işaretin üstüne koyuyorsun. Tam oturuyor. Rüzgâr sertleşiyor.", "firtina"),
            new("Fırtınaya yakalanmış iki genç asker bir kaya saçağının altına sokuluyor. Biri kâğıda iki tepe çiziyor.", "firtina"),
            new("Gorak|Bunu ne yapacaksın?\nEnver|Bir gün yine kaybolursak lazım olur.\nGorak|Ben kaybolmam. Sen kaybolursun.", "firtina"),
            new("Çizimin altına yazı yerine bir para izi basıyorlar. Nerede olduğunu ikisi de biliyor, başka kimsenin bilmesine gerek yok.", "firtina")
        ]),
        new(10, "Bir gümüş borç", "kutudaki-defter", "oyuktaki-gumus", "Yüzyıllardır ikisini yan yana yontuyoruz. O dağda ne olduğunu artık biliyorum.",
        [
            new("Defterin kapağında bir başparmak izi var. İz, karın üstüne düşen küle dönüşüyor. Dördüncü taş henüz yerinde değil.", "uc-mezar"),
            new("Enver|Hoş geldin, Gorak.\nEnver|Bir kralın bu dağa tek başına çıkması biraz tedbirsizce değil mi?\nGorak|Öyle. Onun için tahtı bıraktım.", "uc-mezar"),
            new("Enver|Sırf benimle konuşmak için mi?\nGorak|Burada bir kral ölürse savaş çıkar, Enver. Ben ölürsem… bir mezar daha kazarsın.", "uc-mezar"),
            new("Gorak|Bana Marcus’un yalan söylediğini söyle.", "uc-mezar"),
            new("Enver derin bir iç çekiyor. İlk kez bütünüyle dönüyor.\nEnver|Dostum Marcus ne söylediyse doğrudur.", "uc-mezar"),
            new("Sigara yere düşmeden Gorak vuruyor. Gençken aynı el onu yerden kaldırırdı. İkisi de yaşlanmış. Nefesleri çabuk bozuluyor.", "celik"),
            new("Enver|Görüyorum ki geçen yıllar senden pek bir şey götürmemiş.\nKılıcını önce Enver çekiyor. Gorak ancak çeliği görünce baltasına uzanıyor.", "celik"),
            new("Küçük mezarın önünde Gorak baltasını son anda yana kırıyor. Balta kara gömülüyor. Son Hüküm açıklığı buluyor.", "celik"),
            new("Gorak baltayı bırakıyor. Bir eliyle kılıcı kırıyor. Kırık parça Enver’e dönüyor. İkisi yan yana kara düşüyor.", "celik"),
            new("Enver sigarasını yakamıyor. Rüzgâr alevi yatırıyor. Gorak elini uzatıyor.", "sigara", EchoPlay.Flame),
            new("Gorak|Lilia’ya bir söz vermiştim. Sekizinci yaş gününde ona küçük bir at alacaktım.\nEnver|Atlardan korkardı.\nGorak|Ben yanındayken korkmazdı.", "sigara"),
            new("Gorak|O geceye geri dönebilsen… Yine yapar mıydın?\nEnver|Evet.", "sigara"),
            new("Gorak|Sana hâlâ bir gümüş borcum var, dostum.\nEnver|Hatırlıyorum.\nGorak|Otuz sekiz yıldır boynumda taşıyorum.\nEnver|O hâlde artık senin sayılır.", "sigara"),
            new("Şafakta Gorak dördüncü mezarı kazıyor. Gümüşü boynundan çıkarıp taşın oyuğuna bırakıyor. Bu kez uzanan ikinci bir avuç yok.", "safak"),
            new("Gorak|Dövüş bittiğinden beri iki kez kustum. Ellerimde kuvvet kalmadı. Sabah yola çıkacağım. Birkaç dönüm yer bulabilirsem at yetiştiririm. Küçük olanlardan.", "oda:03/cadir-bg"),
            new("Yazı burada bitiyor. Kutunun kapağı kapanıyor. Çadırın ipi gerilip gevşiyor. Biri sakalını hafifçe çekiyor.", "oda:03/cadir-bg"),
            new("Lilia|Gorak Amca?\nGorak|Şimdi duydum.\nLilia|Hadi. Bana bir söz vermiştin.", "at"),
            new("Gorak|Korkuyor musun?\nLilia|Sen yanımdasın ya.", "at"),
            new("Dışarıda hâlâ kar yağıyor. Sabah çığ mağaranın ağzını örtecek. Elinde tuttuğun kutu üç yüz otuz bir yıldır kapalıydı.", "oda:03/cadir-bg")
        ]),
        new(11, "Hâlâ bekleyen imparator", "fazladan-yildiz", "takilan-kutu", "İmparator hâlâ o akşamı düşünüyor. Ona ne söyleyeceğime karar vermeliyim.",
        [
            new("Kutuyu kuruyorsun. Ezgi aynı yerde takılıyor. Ressamın fırçası da aynı anda duruyor.", "ressam", EchoPlay.Tune),
            new("Son nota odaya yayılıyor. Çocuklar susuyor. Yaşlı ressam o sesi bir kez daha duymayı üç yüz kırk yıldır bekliyormuş.", "ressam"),
            new("Bir çocuk|Usta, bunu yarın da anlatır mısın?\nElenor|Şimdi sen yaz. Yarın ben unutursam bana sen anlatırsın.", "ressam"),
            new("Raflar dolusu el yazması. Bir ustayla birlikte bir bilgi dalı daha ölmesin diye her gün biri tamamlanmış. Elenor Aelthir yaşıyor. O geceyi hâlâ ertelediği reformun bedeli sanıyor.", "ressam")
        ])
    ];

    // Marcus’un el yazması. Gorak satırları parmağıyla izleyerek okur.
    public static readonly string[] Letter =
    [
        "1460 gecesi ben de oradaydım.",
        "Saren onu kurtarmak için kapıya koştu.",
        "Enver onu kendi eliyle öldürdü.",
        "Gelenlerin parasını Enver ödemişti.",
        "Sustum. Sana söylemem gerekirdi."
    ];

    // Müzik kutusunun ezgisi, tarağın hangi dişinin çaldığı. Son diş kırık olduğu için kutu orada takılır.
    public static readonly int[] Tune = [0, 2, 4, 2, 3, 1, 2, 0];

    public static Echo Find(int number) => number == 1 ? Opening : All.Single(x => x.Number == number);
    // Günlükteki sıra. Açılış da yeniden izlenir.
    public static Echo[] Watched(StoryProgress story) => [.. All.Prepend(Opening).Where(x => Heard(story, x.Number))];
    // Yarım kalan ya da hiç oynamamış açılış yalnız kervandan önce gösterilir.
    public static bool OpeningWaits(GameSession s) => StoryDirector.UsesMainStory(s) && !Heard(s.Story, 1) && !s.Story.HasCompleted(StoryCatalog.PrologueId);
    public static Clue Find(string id) => Clues.Single(x => x.Id == id);
    public static bool Has(StoryProgress story, string clue) => story.HasFlag("echo:clue:" + clue);

    // Aldren aile mezarlığı ile saklı mağaranın yeri. Mağara haritada yalnız tepeler hizalanınca belirir.
    public static readonly HexCoordinate GraveHex = new(41, -8), CaveHex = new(44, -9);
    public static bool PathOpen(StoryProgress story) => story.HasFlag("echo:path");
    public static bool OpenPath(StoryProgress story)
    {
        if (!Heard(story, 9) || PathOpen(story)) return false;
        story.SetFlag("echo:path");
        return true;
    }
    public static bool Heard(StoryProgress story, int number) => story.HasFlag("echo:heard:" + number);

    // Sıradaki yankı. Hepsi bittiyse null.
    public static Echo? Next(StoryProgress story) => All.FirstOrDefault(x => !Heard(story, x.Number));

    // Bir önceki yankıya ek koşul. Taş eşiği önceden geçildiyse yankı geriye dönük açılır.
    public static bool Ready(GameSession s, Echo echo) => echo.Number switch
    {
        2 => s.Story.Flags.ContainsKey("archive:source"),
        5 => s.Story.CompletedWaystones >= 1,
        10 => PathOpen(s.Story),
        7 => s.Story.CompletedWaystones >= 2 && s.Story.HasCompleted("broken-archive-message"),
        _ => true
    };

    // Bu noktada şimdi görülebilecek iz. Sırası gelmemiş iz için null döner, oyuncu olağan yazıyı okur.
    // Böylece erken gelinen yer sır vermez, sonradan dönünce anlam kazanır.
    public static Clue? At(GameSession s, string room, string point) =>
        Next(s.Story) is { } next && Ready(s, next)
            ? Clues.Where(x => x.Echo == next.Number && x.Spots.Contains((room, point))).OrderBy(x => Has(s.Story, x.Id)).FirstOrDefault()
            : null;

    // Günlük oyuncuyu buraya yolladı ama taş henüz uyanmadı. Neyin eksik olduğunu söyler, izin kendisini göstermez.
    public static string? Waits(GameSession s, string room, string point) =>
        Next(s.Story) is not { } next || Ready(s, next) || !Clues.Any(x => x.Echo == next.Number && x.Spots.Contains((room, point))) ? null : next.Number switch
        {
            5 => "Bir damganın ucu görünüyor, gerisi sislenmiş gibi. Yolların hafızası uyuyor. Önce bir Yol Taşı’nı uyandırmalıyım.",
            7 => "Defterin son sayfaları birbirine yapışmış, harfler silik. İkinci Yol Taşı uyanıp Kırık Arşiv konuşunca yeniden bakmalıyım.",
            _ => null
        };

    // İzi deftere yazar. Yeni bulunduysa true döner.
    public static bool Collect(GameSession s, Clue clue)
    {
        if (Has(s.Story, clue.Id)) return false;
        s.Story.SetFlag("echo:clue:" + clue.Id);
        return true;
    }

    // Defterde görünen izler, bulunuş sırasına göre değil hikâye sırasına göre.
    public static Clue[] Found(StoryProgress story) => [.. Clues.Where(x => Has(story, x.Id))];

    // İki izi bağlar. Yanlış bağ ceza vermez, neden tutmadığını söyler.
    public static (LinkResult Result, Echo? Echo, string Why) Link(GameSession s, string first, string second)
    {
        if (first == second) return (LinkResult.Wrong, null, "Aynı ize iki kere bakıyorum.");
        if (!Has(s.Story, first) || !Has(s.Story, second)) throw new InvalidOperationException("Bulunmamış iz bağlanamaz.");
        var echo = All.FirstOrDefault(x => x.First == first && x.Second == second || x.First == second && x.Second == first);
        if (echo is not null) return Heard(s.Story, echo.Number) ? (LinkResult.Heard, echo, "Bu ikisini zaten bağladım.") : (LinkResult.Opened, echo, "");
        Clue a = Find(first), b = Find(second);
        int years = Math.Abs(a.Year - b.Year);
        return (LinkResult.Wrong, null, years > 0
            ? $"Arada {years} yıl var. Biri bırakıldığında öteki daha ortada yoktu."
            : a.People.Intersect(b.People).Any() ? "Aynı günlerden kalmışlar ama biri ötekini açıklamıyor."
            : "Aynı günlerden kalmışlar. Ortak bir el göremiyorum.");
    }

    // Sahne bitti ya da atlandı. Günlük satırı bir kez açılır, tekrar izlemek hiçbir şey eklemez.
    public static bool Hear(GameSession s, Echo echo)
    {
        if (Heard(s.Story, echo.Number)) return false;
        if (echo != Opening && Next(s.Story) != echo) throw new InvalidOperationException("Yankı sırası bozuldu.");
        s.Story.SetFlag("echo:heard:" + echo.Number);
        return true;
    }
}
