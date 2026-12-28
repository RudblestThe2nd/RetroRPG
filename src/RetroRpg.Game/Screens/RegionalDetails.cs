namespace RetroRpg.Game.Screens;

// 06, 07 ve 08 grubu odaların incelenebilir nesneleri. Konumlar 400x270 kaynak resme göredir.
internal static class RegionalDetails
{
    internal static InspectPoint[] For(string id) => id switch
    {
        // Kökiskele • Fen'in yürüyen evi
        "06-01" => [
            new("Döküm soba", "Közler hâlâ kızıl. Soba yere çivilenmemiş, ayaklarının çevresinde taze sürtünme izleri var.", 30, 158, 96, 70),
            new("Açık kapı", "Orman eşiğe kadar sokulmuş. Kapının önünde ne basamak kalmış ne de bahçe yolu.", 165, 78, 80, 118),
            new("Döşemedeki kök", "Kök tahtaları alttan kaldırmış. Kırıkların rengi açık, bu iş yeni olmuş.", 254, 150, 80, 56)
        ],
        // Kökiskele • Batıdaki oyma evler
        "06-02" => [
            new("Çekmeceli dolap", "Çekmecelerin kulpları elden parlamış. Dolabın arkası duvarın kavisine göre yontulmuş.", 92, 155, 35, 34),
            new("Yaş halkaları", "Duvar, ağacın kendi halkaları. Evi oyanlar damarları kesmemek için odayı yuvarlak bırakmış.", 150, 78, 104, 90),
            new("Ahşap panjur", "Panjurun altındaki küçük raf nemden yeşermiş. Dışarıdan ağır ağır gerilen köklerin sesi geliyor.", 293, 96, 21, 62)
        ],
        // Kökiskele • İlk Kök'ün içi
        "06-03" => [
            new("Canlı lifler", "Lifler birbirine örülmüş. Avucunu yaklaştırınca en incesi belli belirsiz titriyor.", 4, 60, 58, 140),
            new("Kehribar doku", "Soluk çizgiler odunun içinde dağılmış. Bir yerden sonra damardan çok el yazısını andırıyorlar.", 150, 94, 112, 80),
            new("Bakım rafı", "Birileri buraya düzenli gelirmiş. Rafın kenarı, hep aynı yere dayanan dirseklerle aşınmış.", 263, 149, 102, 30)
        ],
        // Kökiskele • Fenerin altındaki kabartma
        "06-04" => [
            new("Işık alan taşlar", "Fener ışığı bu yana vuruyor. Taşların arası sıkı, kabartma kaideyle birlikte yapılmış olmalı.", 6, 155, 88, 70),
            new("Köklerin düğümü", "Bütün kollar burada birleşiyor. Usta, dağınık bir ormanı tek gövde gibi oymuş.", 178, 120, 74, 70),
            new("Gölgedeki kol", "Bu kol ötekilerden ayrılıp aşağı iniyor. Ucu, fenerin temeline doğru kayboluyor.", 274, 150, 48, 112)
        ],
        // Kökiskele • Eski sarnıç kapısı
        "06-05" => [
            new("Örülü niş", "Nişin içi sonradan taşla kapatılmış. Önündeki çıkıntı, bir şey koymak için bırakılmış gibi.", 93, 82, 71, 87),
            new("Yuvarlak kapı", "Tek parça taş. Ortasındaki dört köşe oyuk, anahtardan çok bir mühre uyacak biçimde.", 200, 60, 124, 111),
            new("Durgun su", "Su o kadar durgun ki kapının yansıması bozulmuyor. Yüzeyde ne yaprak var ne böcek.", 92, 194, 232, 38)
        ],
        // Mercan Köprüleri • Kaptanın kamarası
        "06-07" => [
            new("Lomboz", "Dalga ışığı camdan içeri vuruyor. Çerçevedeki tuz, son fırtınanın buraya kadar çıktığını gösteriyor.", 3, 101, 37, 90),
            new("Sabit masa", "Masa duvara vidalı, tek çekmecesi kapalı. Pirinç kulpun çevresi parmak izinden kararmış.", 115, 156, 168, 64),
            new("Pirinç kanca", "Kanca boş, zinciri hafifçe sallanıyor. Ağırlık taşımaktan ucu biraz açılmış.", 284, 62, 17, 76)
        ],
        // Liman • Yük kayıt bürosu
        "06-08" => [
            new("Ahşap kapak", "Gişenin fırtına kapağı. Alt kenarındaki su çizgisi, iskelenin en yüksek gelgitini gösteriyor.", 11, 108, 42, 94),
            new("Gişe masası", "İki yanında rulolar bekliyor. Denizden gelen her yük önce bu masanın önünde durur.", 135, 140, 135, 72),
            new("Tartı kefesi", "Kefe boşken bile bir yana yatıyor. Kâtibe sorsan suçu rüzgâra atar.", 360, 26, 30, 118)
        ],
        // Ortak • Duruşma salonu
        "06-09" => [
            new("Dar pencere", "Salonun tek ışığı kürsünün üstünden geliyor. Karar verenlerin yüzü hep gölgede kalıyor.", 190, 47, 20, 42),
            new("Üç koltuk", "Ortadaki biraz daha yüksek. Yandakilerin kolçakları ise daha çok aşınmış.", 155, 128, 90, 38),
            new("Tanık yeri", "Taş soğuk, basamağı dar. Burada uzun konuşmayı kimse istemez.", 296, 125, 38, 66)
        ],
        // Fener Koyu • Fener makine katı
        "06-10" => [
            new("Döner merdiven", "Korkuluğun bakırı yalnız iç yanda parlak. Fenerci çıkarken hep aynı eliyle tutunmuş.", 75, 58, 64, 128),
            new("Tuzlu camlar", "Tuz, camın kenarlarını buz gibi sarmış. Fener yansa bile ışığın yarısı burada kalır.", 149, 71, 104, 66),
            new("Işık yatağı", "Koca pirinç çember kıpırdamıyor. Göbeğindeki yağ kurumuş, dişlerin arasına kum dolmuş.", 140, 168, 123, 50)
        ],
        // Kehribar Vahası • Aşağı mahallenin evi
        "06-11" => [
            new("Dam merdiveni", "Ortası çukurlaşmış basamaklar dama çıkıyor. Bu evde gökyüzüne sık bakılıyor.", 84, 69, 52, 103),
            new("Alçak masa", "Masanın üstünde iç içe geçmiş halka izleri var. Hepsi aynı büyüklükte bir şişeden kalmış.", 155, 163, 96, 43),
            new("Taş bölme", "Önü açık, içi boş. Çöl evinde beklenmeyecek kadar serin bir hava geliyor.", 276, 147, 52, 26)
        ],
        // Kızıl Su Kemeri • Dağıtım odası
        "06-13" => [
            new("Kızıl sıva", "Sıva yer yer açılmış. Öğle sıcağında duvarın içinden ince çıtırtılar duyuluyor.", 80, 62, 170, 60),
            new("Pirinç başlık", "Dağıtım düzeninin başlığı. Metal elini yakacak kadar sıcak, altındaki taş ise serin.", 285, 93, 47, 38),
            new("Üç su yolu", "Üç kemer, üç ayrı kol. Taşlardaki kireç çizgileri suyun eskiden nereye kadar çıktığını anlatıyor.", 72, 152, 254, 46)
        ],
        // Yel Değirmeni Ovası • Mezat ve kuşatma masası
        "06-14" => [
            new("Çizgili tente", "Rüzgâr saçakları dövüyor. Mezatçı en iyi yeri kapmış, güneş tam masanın ortasına düşüyor.", 102, 46, 204, 20),
            new("Uzak değirmen", "Pazar tezgâhlarının ardında bir değirmen yükseliyor. Köylüler yönü ona bakıp buluyor.", 239, 67, 36, 41),
            new("Mezat masası", "Bu kadar geniş masaya bir ülke sığar. Tahtaların arasına kurumuş çamur sıkışmış.", 90, 112, 220, 58)
        ],
        // Kharad • İki ailenin evi
        "06-16" => [
            new("Bahçe yolu", "Yol kapının içinden bahçeye uzanıyor. Otlar basılmaktan yatmış, buradan her gün geçen var.", 90, 145, 106, 76),
            new("Kalın kapı", "Kanat kemerden çok sonra yapılmış. Kalın tahta, zarif taşın yanına kabaca ama sağlam oturtulmuş.", 212, 40, 67, 177),
            new("Elf oyması", "Yaprakların içine ince kıvrımlar saklanmış. Sonradan gelenler oymanın üstünü kapatmamış.", 345, 45, 37, 80)
        ],
        // Khardum • Maden altındaki anlaşma mahzeni
        "06-18" => [
            new("İkiz sütun", "Cüce işi. Sütunların dibinde çatlak yok, oysa üstlerinde koca bir dağ duruyor.", 6, 40, 50, 146),
            new("Anlaşma masası", "Bu dev salonda insan boyuna göre yapılmış tek şey bu masa. Çevresindeki taş ılık.", 172, 154, 54, 24),
            new("Karanlık gözler", "Kemerlerin altı zifirî. Sesin yankısı geri dönerken biraz gecikiyor.", 338, 108, 60, 74)
        ],

        // Yeşilgeçit • Çiftçi evi
        "07-01" => [
            new("Tarla kapısı", "Başaklar eşiğe kadar gelmiş. Hasat vakti geçiyor ama tarlada kimse görünmüyor.", 28, 78, 46, 130),
            new("Sofra", "Örtü yeni silkelenmiş. Yalnız iki kişilik yer aşınmış, masanın kalanı neredeyse yeni.", 131, 156, 135, 54),
            new("Tohum sandığı", "İçi altın sarısı tohum dolu. Tahtalarında eski ölçülerin çentikleri duruyor.", 285, 172, 85, 65)
        ],
        // Yeşilgeçit • Tüccar ambarı
        "07-02" => [
            new("Çuval yığını", "Bazı çuvalların köşesini fareler kemirmiş. Ağızları aynı düğümle bağlanmamış.", 16, 76, 102, 78),
            new("Kâtip masası", "Üstünde yalnız ince bir kitapçık var. Mürekkep lekeleri hep sağ kenarda toplanmış.", 160, 133, 79, 45),
            new("Ambar terazisi", "Kefesine un tozu sinmiş. Gövdesindeki ayar vidası yakın zamanda oynatılmış.", 262, 124, 30, 55)
        ],
        // Yelhisar • Ailenin sökülen atölyesi
        "07-03" => [
            new("Boş raflar", "Tozun içinde alet biçiminde temiz yerler kalmış. Raflar aceleyle boşaltılmış.", 20, 72, 68, 140),
            new("Duvardaki iz", "Büyük körük burada asılıymış. Söküldüğü yerde isin örtmediği damla biçimi kalmış.", 178, 34, 68, 68),
            new("Usta tezgâhı", "Tezgâhta yan yana iki tutma izi var. Biri derin, öteki daha dar ve farklı bir açıda.", 129, 132, 142, 65)
        ],
        // Vaha Pazarı • Mühürlü ilaç deposu
        "07-05" => [
            new("Yan raflar", "Kemerlerin ardı bomboş. Hava yine de kekik, kâfur ve acı kök kokuyor.", 20, 55, 55, 122),
            new("Çivit kapı", "İki kanat sıkıca kapalı. Pirinç kulpların çevresindeki boya, bir mührün altında solmadan kalmış.", 157, 53, 85, 89),
            new("Depo zemini", "Taşlarda sandıkların sürüklendiği çizgiler var. Ağır yükün bırakacağı kadar derin değiller.", 120, 155, 160, 78)
        ],
        // Vaha Pazarı • Ticaret evi ve kervan yazıhanesi
        "07-06" => [
            new("Kafesli pencere", "Kafesin arkasından pazar görünür, pazardan içerisi görünmez. Tüccar pazarlığa buradan başlar.", 34, 99, 53, 66),
            new("Pirinç terazi", "Kefeler tam denk duruyor. Masadaki en temiz eşya bu, herkes önce ona baksın istenmiş.", 190, 119, 105, 48),
            new("Kervan kapısı", "Kapının altı tekerlek göbeklerinden çizilmiş. Dışarıdan toz ve deve kokusu geliyor.", 319, 98, 47, 120)
        ],
        // Yelhisar • Yedinci Alay yemekhanesi
        "07-07" => [
            new("Orman açıklığı", "Masaya oturan herkes arka açıklıktan ormanı görebilir. Yalnız kapının dibindeki yerin görüşü dar.", 160, 97, 82, 38),
            new("Uzun masa", "Kenardaki tas izleri eşit aralıklı. Kapıya yakın uçta aralık biraz genişliyor.", 88, 137, 180, 82),
            new("Kışla kapısı", "Eşik, gece nöbetine koşan çizmelerle oyulmuş. Kapı karanlığa açık bırakılmış.", 330, 73, 42, 130)
        ],
        // Yelhisar • Üçüncü kat sürgüsü
        "07-08" => [
            new("Mazgal", "Aşağıdaki kızıl kapı buradan bütünüyle görünüyor. Burada duran, kimin girdiğini de görür.", 120, 74, 56, 117),
            new("Zincirli kol", "İki halkadan tutulan demir kol duvara yaslı. Onu indirmek için kapıdan uzakta biri gerek.", 328, 112, 56, 37),
            new("Karşı ağırlık", "Demir kuşaklı koca silindir. Yerinden oynarsa aşağıdaki kapının kanatları da oynar.", 252, 150, 114, 81)
        ],
        // Kızılburç • Konağın girişi ve salonu
        "07-09" => [
            new("Şişmiş kapı", "Nem ahşabı kabartmış. Alt kenar defalarca rendelenmiş, yine de eşiğe sürtüyor.", 6, 56, 64, 168),
            new("Çamaşır ipi", "Küçük gömlekler, büyük çarşaflar. Aynı ipe birden fazla evin çamaşırı asılmış.", 286, 104, 113, 52),
            new("Basamak tahtası", "İlk basamağa gömülü tahtanın bir ucu kalkmış. Üzerine basınca altından tok bir ses geliyor.", 275, 209, 62, 18)
        ],
        // Konak • Eski çocuk odası
        "07-11" => [
            new("Soğuk pencere", "Pervaz alçak. Buradan dışarı bakmak için çocuğun parmak ucunda yükselmesi yetermiş.", 54, 70, 31, 90),
            new("Kısa karyola", "Ayaklarından biri ötekilere benzemiyor. Onu onaran kişi işini sevgiyle ama acemice yapmış.", 86, 141, 110, 62),
            new("Tahta parçası", "Karyolanın dibinde küçük bir tahta. Kenarları düzgün, ortasında koyu bir budak var.", 197, 184, 16, 20)
        ],
        // Konak • Mahalle mutfağı
        "07-12" => [
            new("Geniş ocak", "Taşları konağın ilk günlerinden kalma. İçine tek ailenin değil, bir sokağın kazanı sığar.", 4, 92, 106, 140),
            new("Beş kepçe", "Beşi de aynı boyda. Biri ötekilerden daha parlak, belli ki hep o seçiliyor.", 143, 115, 63, 37),
            new("Servis penceresi", "Tezgâhın ardındaki oymalı kanat eski konaktan kalmış. Önünden tabak geçirmek için alçak bir raf var.", 334, 95, 56, 130)
        ],
        // Konak • Bahçeye açılan geçit
        "07-14" => [
            new("Sarmaşık", "Yapraklar sıvayı tutmuş, bırakmıyor. En kalın dal, geçitten daha yaşlı görünüyor.", 26, 50, 50, 172),
            new("Kör kemer", "Duvarın içine kadar oyulmuş dar bir kemer. Yağmurdan kaçan bir çocuk rahatça sığar.", 81, 84, 27, 132),
            new("Demir kapı", "Aralık kanatların ardında kale surları seçiliyor. Menteşeler paslı, yol ise temiz.", 153, 112, 93, 72)
        ],
        // Yel Değirmeni Ovası • Dördüncü mavi çadır
        "07-15" => [
            new("Taş kuyu", "Bileziği ip izleriyle dolu. Çevresi açık, kuyuya yaklaşan herkes uzaktan seçiliyor.", 121, 146, 38, 29),
            new("Yel değirmeni", "Dört kanadı ufukta ağır ağır dönüyor. Ovada yer tarif eden herkes sözü ona getirir.", 291, 111, 40, 51),
            new("Karşılıklı kilim", "İki kilim yüz yüze serilmiş, ortası boş. Dokumaları ilk bakışta benziyor, kenar düğümleri ayrı.", 30, 183, 110, 48)
        ],

        // Kızılburç • Konukevi
        "08-01" => [
            new("Keten perdeler", "Perdeler yatakları birbirinden ayırıyor. Işık vurunca arkasında duran herkes gölgesiyle kendini ele verir.", 18, 22, 64, 146),
            new("Avlu kapısı", "Panjurlu iki kanat ardına kadar açık. Ortak avludan taş yola sabah güneşi düşüyor.", 171, 68, 63, 66),
            new("Duvar askıları", "Her yatağa bir askı düşüyor. Şimdi boşlar ama ahşapta heybe kayışlarının izi kalmış.", 278, 74, 115, 34)
        ],
        // Sınır • Yelhisar karakolu ve ortak nöbet
        "08-02" => [
            new("Nöbet feneri", "Fitili yeni kesilmiş. Fenerin kancası, onu alıp taşımak isteyen için kolay çıkıyor.", 54, 71, 32, 50),
            new("Gece geçidi", "Taş yol karanlığa uzanıyor. İki yandaki korkuluklar soluk ışıkta diş gibi parlıyor.", 166, 115, 72, 92),
            new("Anahtar kancaları", "İki sıra pirinç kanca. Hepsi boş, bazılarının altındaki tahta çok daha fazla çizilmiş.", 316, 93, 52, 48)
        ],
        // Buzul Manastırı • Şifa revakı
        "08-03" => [
            new("Rüzgâr perdesi", "Ağır keten, kıvrım kıvrım toplanmış. Etekleri donmuş, rüzgâr esince tahta gibi ses çıkarıyor.", 2, 38, 92, 135),
            new("Avlu kemeri", "Kar içeri kadar yürümüş. Üstünde tek ayak izi yok, avludan bugün gelen olmamış.", 152, 112, 57, 62),
            new("Tuğla ocak", "Sıcak tuğlalar taşı kurutmuş. Önündeki sıraya üşüyen birkaç kişi yan yana sığar.", 326, 90, 66, 120)
        ],
        // Akhuş • Oyuk ağaç sığınağı
        "08-04" => [
            new("Yosunlu taş", "Yosun bir yanda ezilmiş. İçeri giren, elini hep bu taşa dayamış.", 14, 188, 58, 32),
            new("Akhuş kabuğu", "Kabuğun ince siyah çizgileri arasına elle yapılmış bir işaret saklansa zor seçilir.", 298, 90, 24, 100),
            new("Yan oyuk", "Dışarıdan bakınca görünmüyor. İçerisi kuru, bir çocuk dizlerini çekip geceyi burada geçirebilir.", 324, 134, 50, 88)
        ],
        // Kızılburç • Çocukların geçidi
        "08-05" => [
            new("Sol duvar", "Tuğlalar çocuk boyunda daha temiz. Buraya çizilen her şey silinip yeniden çizilmiş olmalı.", 4, 60, 80, 100),
            new("Işıklı merdiven", "Basamaklar damlara doğru daralarak çıkıyor. Büyükler yavaşlar, çocuklar koşar geçer.", 148, 108, 94, 100),
            new("Demir basamak", "Duvarın üstünden sarkan ince demirler erken bitiyor. Yetişmek için birinin omzuna basmak gerek.", 282, 70, 18, 50)
        ],
        // Kütüphane • Okuma odası
        "08-06" => [
            new("Kitap rafları", "En çok okunanlar çocukların uzanabildiği gözlerde. Sırtlarındaki yazılar parmaktan silinmiş.", 20, 45, 92, 105),
            new("Küçük oturak", "Büyüklere göre değil. Yüzeyi yıllarca sabırsızlanan çocuklarla cilalanmış.", 100, 188, 33, 28),
            new("Kitap sehpası", "Pencerenin önünde açık bir kitaba yetecek kadar yer var. Işık tam sayfanın geleceği yere düşüyor.", 150, 157, 102, 42)
        ],
        // Fenerli Maden • Oyuncakçı atölyesi
        "08-07" => [
            new("İnce çark aleti", "Dişleri neredeyse tırnak kadar. Yanında kesilmiş metal parçaları duruyor, usta işini yarıda bırakmış.", 14, 104, 68, 73),
            new("Cam vitrin", "İçindeki yuvarlak kaide boş. Mavi cevher ışığı, üstünde bir şey dönüyormuş gibi oynuyor.", 152, 108, 98, 72),
            new("El aletleri", "Sapları küçük ellere göre inceltilmiş. En alttaki tahta kalıp hâlâ reçine kokuyor.", 350, 86, 38, 88)
        ],
        // Nymera • Kayıp isimler şapeli
        "08-09" => [
            new("Adak mumları", "Kimi yeni yakılmış, kimi dibine kadar erimiş. Aralarında boş bırakılmış yerler de var.", 0, 145, 106, 85),
            new("Boş ad yüzeyi", "Taş, yazı için düzeltilmiş ama tek harf kazınmamış. Kenarına bir parmak mum sürülmüş.", 138, 118, 34, 46),
            new("Perdeli kemer", "Perde yere kadar iniyor. Rüzgâr olmadığı hâlde eteği ara sıra kımıldıyor.", 356, 60, 42, 152)
        ],
        // Askerî okul • Kuşatma sınıfı
        "08-10" => [
            new("Plan panosu", "Çerçeve boş, yüzeyi iğne delikleriyle dolu. En sık delikler sol alt köşede toplanmış.", 163, 108, 73, 42),
            new("Ders masası", "Tahtaya bıçakla sur çizgileri kazınmış. Bir öğrenci kapının yerini üç kez değiştirmiş.", 118, 153, 167, 74),
            new("Mazgal pencere", "Pencereler ok mazgalı gibi dar. Ders dinlerken bile savunmayı düşün diye böyle yapılmış.", 354, 50, 23, 104)
        ],
        // Kızılburç • Akademi dersliği
        "08-11" => [
            new("Kara tahta", "Temiz silinmiş, yine de ışık yandan gelince eski çizgilerin izi seçiliyor.", 50, 53, 246, 100),
            new("Hoca masası", "Masa sıraların tam ortasına bakıyor. Arka sıradaki fısıltı bile buradan duyulur.", 155, 160, 85, 22),
            new("Ölçü çubukları", "Tavandan zemine uzanıyorlar. Birinin üstünde düzenli çentikler var, öteki dümdüz.", 302, 30, 32, 158)
        ],
        // Akademi • Araştırma odası
        "08-12" => [
            new("Yıldız cetveli", "Yayın üstündeki çentikler gökyüzünü dilimlere ayırıyor. Orta kol tam tepeyi gösteriyor.", 139, 41, 123, 34),
            new("Çekmeceler", "Hiçbirinin üstünde etiket yok. Burada çalışan, neyin nerede olduğunu ezbere bilirmiş.", 110, 84, 181, 50),
            new("Pafta masası", "Yüzeyi ışığı geçirecek kadar soluk. Üst üste konan iki çizim burada rahatça karşılaştırılır.", 46, 137, 312, 65)
        ],
        // Kızılburç • Eski elçilik
        "08-13" => [
            new("Solgun perde", "Güneş ipeğin rengini almış. Kıvrımların içinde eski kızıl hâlâ duruyor.", 26, 22, 63, 188),
            new("Elçi koltuğu", "Karşısındaki koltukla aynı boyda, aynı oymada. Kimse ötekinden yüksekte otursun istenmemiş.", 93, 146, 24, 60),
            new("Antlaşma masası", "Yuvarlak masanın baş köşesi yok. Ortasındaki çukur, iki tarafın eli yetişsin diye açılmış.", 118, 157, 145, 56)
        ],
        // Saz Bentleri • Tedavi çadırı ve üstü kapalı kayık
        "08-14" => [
            new("Keten tente", "Bez yağmura karşı mumlanmış. Altına uzanan birinin yüzüne güneş gelmez.", 70, 10, 120, 55),
            new("Bağlama halkası", "Halka bordaya sağlam cıvatalanmış. Ne bağlanırsa bağlansın dalgada kaymasın istenmiş.", 244, 158, 26, 36),
            new("Sazlık", "Sazlar bordadan yüksek. Kayıkçı yolu gözüyle değil, sazların hışırtısıyla buluyor.", 272, 104, 124, 50)
        ],
        // Mira'nın sığınağı
        "08-17" => [
            new("Lamba halkası", "Kapının üstünde kararmış bir halka. Buraya asılan ışık patikanın başından görülür.", 194, 65, 18, 24),
            new("Aralık kapı", "Kilidin dili yıllardır yuvasına girmemiş. Patikadaki taşlar doğruca bu eşiğe geliyor.", 169, 90, 67, 94),
            new("Boş tabure", "Yatağın yanında, yüzü kapıya dönük. Gece burada oturan hem çocukları hem yolu görür.", 150, 170, 18, 24)
        ],
        // Yadigâr sahibinin evi
        "08-18" => [
            new("Sönük ocak", "Kül soğumuş, tuğlalar hâlâ isli. Bu ev bir zamanlar sesini bu ocağın başında toplarmış.", 62, 100, 146, 82),
            new("Temiz iz", "İsin içinde küçük, açık renkli bir yer. Uzun süre burada duran bir şey artık yok.", 130, 183, 36, 16),
            new("Emanet sehpası", "Üstünde hiçbir şey yok ama tozu alınmış. Birileri yerini hazır tutuyor.", 292, 172, 76, 28)
        ],
        _ => []
    };
}
