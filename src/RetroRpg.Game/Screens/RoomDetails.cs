namespace RetroRpg.Game.Screens;

// Ölçüler 400 × 270 kaynak resim üzerinde. Ekrana dönüşümü tek yerde yapıyoruz.
internal sealed record InspectPoint(string Name, string Text, int X, int Y, int Width, int Height)
{
    public Rectangle Bounds => new(2 * X, 72 + 2 * Y, 2 * Width, 2 * Height);
}

internal static class RoomDetails
{
    public static InspectPoint[] For(string id) => id switch
    {
        "01-03" => [
            new("Pencere", "Taş pervazın üstünde üç pençe izi var. Dördüncü izin yerinde, donmuş bir damla mühür mumu.", 24, 75, 50, 99),
            new("Posta gözleri", "Üç gözün önünde toz yok. Tahtaya bir kürek, bir somun, bir de çan kazımışlar.", 273, 65, 55, 95),
            new("Yazı tezgâhı", "Üç ayrı iz kalmış. Sarı bir iplik, kırmızı balmumu ve kâğıttan tahtaya geçen mavi bir leke.", 116, 160, 204, 51),
        ],
        "01-04" => [
            new("Pencere", "Bahçede kar tutmuş iki taş yan yana duruyor. Birileri aralarındaki yolu yıllarca süpürmüş.", 34, 92, 106, 53),
            new("Çekmece", "Çekmecenin kulpu elden parlamış. İçinde kurumuş bir çiçek ve ince bir toz tabakası var.", 305, 177, 53, 60),
            new("Yemek masası", "Bıçağın tahtaya açtığı çizikler arasında ince bir oluk var. Biri burada yıllarca kâğıt katlamış.", 94, 158, 151, 36),
        ],
        "01-05" => [
            new("Grifonlu kapı", "İki kanadın da mührü sağlam. Kapıdaki kuşların pençeleri farklı yönlere bakıyor.", 141, 68, 117, 93),
            new("Harita masası", "Tahtada pergelin sivri ucundan kalma delikler var. Üçü de aynı noktaya eşit uzaklıkta.", 110, 163, 179, 69),
            new("Taş niş", "Taşın üstünde köşeli bir iz kalmış. Burada uzun süre ağır, yassı bir şey saklanmış.", 315, 91, 47, 54),
            new("Kitaplık", "Yelhisar defterleri en alt rafta. Sırtlarında yıl yerine küçük şekiller var.", 22, 49, 73, 137),
        ],
        "01-06" => [
            new("Çark kapağı", "Tahta tok. Kolu elinle tutunca bile arkasındaki çarkın vuruşu bileğine kadar geliyor.", 98, 144, 72, 69),
            new("Su arkı", "Su kıyıya vurunca bir anlığına insan sesi duyuluyor. Çark bir tur daha atınca ses kesiliyor.", 13, 137, 68, 83),
            new("Un çuvalları", "Ağızları gevşek. En büyük çuvalı bile tek elle kaldırabilirsin. Bu kadar gürültüye karşılık öğütülen un pek az.", 285, 197, 99, 60),
        ],
        "02-10" => [
            new("Taş fırın", "Kemerin en üst tuğlasında bir el izi var. Bir çocuk, kil daha kurumadan avucunu bastırmış.", 230, 85, 98, 58),
            new("Ekmek tahtası", "Tahtanın kenarında kırmızı bir iplik takılı kalmış. Marta’nın çuvalları böyle bağlanır.", 93, 144, 168, 48),
            new("Raflar", "Rafların her birinde somun saymak için küçük çentikler var. En alttaki sıra yarıda kesilmiş.", 18, 85, 60, 108),
        ],
        "02-11" => [
            new("Islak geçit", "Son iki kalas yerinden oynamış. Sol uçları suya batıp çıkıyor. Bir araba burada geçemez.", 15, 176, 78, 53),
            new("Taş eşik", "Suyun bıraktığı yosun çizgisi tam eşiğin altında bitiyor. Yukarıdaki döşeme hâlâ kuru.", 109, 217, 201, 29),
            new("Ambar kapısı", "Demir kuşağa yapışan un kurumamış. Kapının öte yanında bir şey tahtaya sürtünüyor.", 332, 89, 46, 128),
        ],
        "03-02" => [
            new("Payanda", "Direğin tabanı sağlam. Çatlaklar, tavanı tutan çapraz kirişin birleştiği yerde başlıyor.", 95, 46, 42, 178),
            new("Buz yarığı", "Buzdan kopan bir parça aşağıda iki kez sekiyor. Sonra uzun bir sessizlik.", 159, 110, 107, 95),
            new("Taş eşik", "Kırağının altında yük arabası tekerlerinin bıraktığı iki paralel oluk uzanıyor.", 189, 227, 131, 35),
        ],
        "03-03" => [
            new("Güneş halkası", "Altın çemberin iç yüzünde karşılıklı iki oyuk var. Birinin içi sıcak, diğeri buz gibi.", 147, 85, 110, 87),
            new("Sol geçit", "Güneş yükseldikçe gölge soldaki taşın üzerinden çekiliyor. Aşınmış kadran ortaya çıkıyor.", 67, 104, 31, 88),
            new("Tavan gözü", "Gökyüzünü gösteren açıklığın kenarında eski bir döner kapak izi var.", 151, 1, 101, 38),
        ],
        "03-05" => [
            new("Arşiv masası", "Masayı boydan boya geçen çizgide aralıklı kesikler var. Tam bir sayfa boyunda.", 174, 92, 50, 87),
            new("Boş raflar", "Kitapların sırtları tahtaya iz bırakmış. Ciltler gitmiş, aralarına konan ayraçlar bile toplanmış.", 247, 74, 105, 85),
            new("Arka geçit", "Kendi adımlarının sesini duyuyorsun. Sen durunca sonuncusu bir an daha gecikiyor.", 170, 55, 63, 35),
        ],
        "03-06" => [
            new("Boş hücre", "Taş sedirin üstünde baş hizasına denk gelen kısım yıllarca sürtünmekten parlamış.", 63, 83, 77, 110),
            new("Numara levhası", "Pasın altından dört rakam çıkıyor. 7482. Altındaki isim satırı kazınmış.", 147, 106, 53, 55),
            new("Parmaklık", "Demirin öte yanında ince bir zincir sürünüyor. Işık aralıklardan içeri düşüyor.", 216, 78, 117, 117),
        ],
        "03-07" => [
            new("Mercek yuvası", "Yukarıdaki halkanın iç yüzünde derin bir oyuk dönüp dolaşıp aynı noktaya geliyor.", 107, 35, 189, 54),
            new("Taş çember", "Halkanın içine uzattığın elin gölgesi, elinden bir an önce taşın üstüne düşüyor.", 111, 142, 184, 25),
            new("Geçit", "Döşeme iki yandan daralıyor. En aşınmış taşlar tam ortada.", 174, 175, 51, 84),
        ],
        "03-08" => [
            new("Örs", "Örsün ortası çökmüş. Burada yıllarca aynı iş yapılmış.", 162, 153, 85, 53),
            new("Çekiçler", "Üçünün de sapı aynı yerden aşınmış. Ağır olanın başında küçücük bir gümüş lekesi var.", 259, 83, 53, 49),
            new("Demir çubuklar", "Boyları farklı, uçları aynı açıyla kesilmiş. Arada bir kapı menteşesi yarım bırakılmış.", 19, 63, 61, 147),
        ],
        "03-09" => [
            new("Sicil çekmeceleri", "Arazi devirleri mahalle mahalle ayrılmış. Bazı kayıtlarda yazı yerine küçük damgalar kullanılmış.", 106, 72, 188, 73),
            new("Merdiven", "Üst basamağa kurum bulaşmış. En yukarıdaki gözlere erişmek için merdiveni duvar boyunca kaydırmak gerekiyor.", 302, 105, 35, 114),
            new("Yazı masası", "Masanın derisinde küçük harflerin kabartısı kalmış. Yazıcı satır sonlarında kalemini çok bastırmış.", 95, 149, 198, 47),
        ],
        "03-10" => [
            new("Meclis kürsüsü", "Kalın ciltler taş ağırlıkla açık tutuluyor. Hangi günü aradığını bilmeyen biri için yalnız eski tarihler.", 178, 139, 45, 34),
            new("Klan sıraları", "Her sıra başına ayrı bir işaret oyulmuş. Son sıradaki oyma, parmaklar değdikçe neredeyse silinmiş.", 39, 158, 108, 57),
            new("Meşaleler", "İs tabakasında ince beyaz bir şerit var. Bir zamanlar burada uzun sancaklar asılıymış.", 309, 71, 59, 81),
        ],
        "03-11" => [
            new("Buz yarığı", "Dışarıdan yalnız kar görünen yerde bir karışlık açıklık kalmış. Soğuk hava bu aralıktan giriyor.", 58, 76, 60, 87),
            new("Çadır eteği", "Bezin ucu bir taşın altına kıstırılmış. Sırtın rüzgâr almayan tarafında eski bir kamp saklı.", 268, 133, 119, 63),
            new("Sönmüş ocak", "Külün içinden çıkan son odun parçası hâlâ kömür karası. Üstü ince bir buz tabakasıyla kaplı.", 157, 174, 100, 28),
        ],
        "03-12" => [
            new("Katlı bez", "Kumaşın altında mühürlü bir kutu duruyor. Defterin son satırlarında kalem iki kez kâğıttan kaymış.", 115, 173, 68, 23),
            new("Taş sedir", "Başucunda kurumamış mürekkep sandığın iz, derin bir bıçak çentiği çıkıyor.", 190, 194, 171, 25),
            new("Çadır girişi", "Kar ışığı bezin altından sızıyor. Diz çöktüğünde taşların arasındaki dar yolu görebiliyorsun.", 23, 119, 63, 88),
        ],
        "09-01" => [
            new("Üç eski taş", "Üç taş yan yana. Yosunun altından yalnız soyadı okunuyor: Aldren.", 60, 180, 120, 60),
            new("Dördüncü taş", "Ötekilerden sonra dikilmiş, daha sade. Enver Aldren · 1409–1469. Arkasında rüzgâr almayan bir oyuk var.", 293, 191, 40, 47),
            new("İki tepe", "Biri yüksek, biri alçak iki sivri tepe. Rüzgâr aralarından geçerken tek bir ses çıkarıyor.", 180, 20, 180, 90),
        ],
        "03-13" => [
            new("Boya kâseleri", "Maviyi karıştıran el, kâsenin kenarına bir dizi küçük yelkenli çizmiş.", 308, 59, 85, 79),
            new("Alçak tabure", "Ayakları iki kere kısaltılmış. Altında kömürle yapılmış yarım bir at resmi var.", 79, 188, 42, 48),
            new("Kitaplık", "Boyaların arasına sıkışmış kâğıtta aynı ağacın dört ayrı mevsimi çizili.", 6, 57, 84, 114),
        ],
        "04-01" => [
            new("Balık ağı", "Yırtığı kapatan son düğüm içeriden bağlanmış. İnce parmaklara göre küçük bir düğüm.", 21, 34, 71, 115),
            new("Masa", "Su lekesinin ortasında kuru kalan ince bir halka var. Tas yakın zamanda kaldırılmış.", 147, 163, 123, 48),
            new("Pencere", "Buradan suyun kıvrımını ve iskeleye yaklaşan her kayığı görebiliyorsun.", 312, 76, 35, 81),
        ],
        "04-02" => [
            new("Resim kancası", "Kancanın çevresindeki sıva duvarın geri kalanından daha açık. Buradan küçük bir resim alınmış.", 185, 82, 34, 45),
            new("İki tas", "Birinin kenarı çatlak. Belli ki biri tasları her seferinde yan yana dizmeye özen gösteriyor.", 14, 107, 70, 27),
            new("Mutfak kapısı", "Eşikte ıslak ayak izleri var. Dışarı giden izler içeridekilerden daha derin.", 329, 75, 41, 166),
        ],
        "04-03" => [
            new("Bent zinciri", "Baklalardan biri iki kez kaynaklanmış. Aşağıdan sert bir çekiş gelince zincir duvara çarpıyor.", 60, 40, 77, 128),
            new("Kontrol kürsüsü", "Çekmecenin altında suyun yükseldiği geceler işaretlenmiş. İşaretlerin yanına küçük çanlar çizilmiş.", 290, 145, 93, 71),
            new("Su kanalı", "Köpükler bir an duruyor. Sonra akıntının tersine dizilip karanlığa gidiyor.", 27, 219, 69, 44),
        ],
        "04-04" => [
            new("Atölye kapısı", "Kapının altından ince bir bakır teli sarkıyor. Sahanlığın öte yanında taş bir duvar başlıyor.", 278, 68, 42, 58),
            new("Kuru duvar", "Su izi burada bitiyor. Kirişin altında iki tokmağın yan yana çizildiği kuru bir tahta parçası var.", 120, 85, 130, 54),
            new("Su çizgisi", "Her dalgada tahtaların altına sıkışan hava kısa bir çınlamayla kaçıyor.", 92, 195, 184, 36),
        ],
        "04-05" => [
            new("Döküm kalıbı", "Tortunun altındaki kalıbın içi iki parmak genişliğinde. Kenarında kırılmış bir tokmak izi var.", 134, 194, 69, 44),
            new("Eğik tezgâh", "Su tezgâhın bir ayağını çürütmüş. Metal tozu hep aynı köşede birikmiş.", 3, 177, 120, 62),
            new("Işık yarığı", "Yukarıdaki yarıktan süzülen ışık, kabarcıkların akıntıya ters gittiğini gösteriyor.", 165, 20, 97, 82),
        ],
        "04-06" => [
            new("Kayık", "İskeleye değen küreğin sapında iki ayrı düğüm izi var.", 24, 118, 62, 37),
            new("Kuru sahanlık", "Döşemenin kuru kalan ucunda iki kişinin yan yana oturabileceği kadar yer var.", 153, 121, 112, 31),
            new("Kırık merdiven", "Sağ kenardaki kıymıklar dışa doğru açılmış. Son basamağın altı suyla oyulmuş.", 278, 60, 100, 75),
        ],
        "05-01" => [
            new("Kuyu ağzı", "Bir taş düşürüyorsun. Uzun bir bekleyişin ardından aşağıdan demire çarpan taşın sesi geliyor.", 147, 111, 108, 111),
            new("Sağ direk", "Demir kuşağa bakınca daha önce iki kez sıkıldığını görüyorsun. Üçüncü delik boş.", 337, 79, 42, 152),
            new("Buz duvarı", "Aşağı sızan su duvarı cam gibi kaplamış. Sol tarafta bir elin tutunacağı kadar açık kaya kalmış.", 133, 28, 135, 57),
        ],
        "05-02" => [
            new("Ray makası", "Tek yol burada iki kola ayrılıyor. Sağ rayın iç yüzünde daha yeni bir sürtünme izi var.", 143, 184, 112, 57),
            new("Vezne", "Tezgâhın altından bakınca sıraya dizilmiş boş fiş gözleri görüyorsun.", 309, 130, 62, 37),
            new("Samanlık", "Kuru samanın içinde metal tozu parlıyor. Çuvallar buraya rayın üzerinden taşınmış.", 2, 115, 88, 64),
        ],
        "05-03" => [
            new("Su yüzeyi", "Parmağını suya değdiriyorsun. Dalgalar karşı duvardan dönmeden yan kemerin altında ikinci bir halka açılıyor.", 78, 167, 237, 64),
            new("Kemerler", "Bir ıslık üç ayrı yükseklikte geri geliyor. En ince ses en sağdaki kemerden.", 93, 52, 159, 80),
            new("Kıyı feneri", "Fitilin ucu suya doğru yatmış. Sarnıcın bir yerinden hafifçe hava geliyor.", 363, 86, 31, 48),
        ],
        "05-04" => [
            new("Pes çan", "İlk vuruşu ayak tabanlarında hissediyorsun. Taşların arasından toz kalkıyor.", 94, 101, 48, 53),
            new("Orta çan", "İkinci çan kapının tokmaklarıyla aynı tonda çınlıyor.", 178, 101, 44, 47),
            new("Tiz çan", "İnce ses kesildiğinde bile sağdaki askı bir süre daha titriyor.", 262, 101, 42, 40),
        ],
        "05-06" => [
            new("Cam ocağı", "Sıcağa yaklaştıkça kolundaki tüyler kıvrılıyor. Ateşin içinde ince bir cam damlası uzuyor.", 330, 123, 52, 70),
            new("Üfleme boruları", "Bir boru diğerlerinden daha kısa. Ağız kısmındaki bez çocuk eline göre sarılmış.", 18, 87, 56, 142),
            new("Kum tezgâhı", "Beyaz kumun üstünde parmakla çizilmiş bir yol görüyorsun. Sonunda bir okul var.", 181, 154, 141, 38),
        ],
        "05-07" => [
            new("Lav nehri", "Akıntının yaptığı virajın iç tarafında siyah bir kabuk oluşmuş. Bir nefes sonra yeniden açılıyor.", 152, 116, 111, 58),
            new("Vinç kirişi", "Kirişin altı simsiyah. İpin geçtiği oyuk çevresindeki isi kazımış.", 131, 12, 135, 37),
            new("Sağ ayak", "Cıvatalardan biri her sarsıntıda bir parmak yukarı çıkıp yerine oturuyor.", 328, 180, 47, 50),
        ],
        "05-08" => [
            new("Öğretmen masası", "Külün altında kalemle çizilmiş bir sıra küçük el var. Sonuncusu yarım kalmış.", 30, 149, 81, 59),
            new("Yanık kapı", "Kapının iki yanı da isli. Demir menteşenin arasındaki tahta hâlâ kızıl.", 32, 60, 41, 85),
            new("Devrik sıra", "Sıranın altındaki çizikleri saymayı bırakıyorsun. Aynı isim tekrar tekrar kazınmış.", 277, 165, 80, 54),
        ],
        "05-09" => [
            new("Kilitli sandık", "Kilit unla kaplı. Anahtar deliğinin çevresinde taze bir parmak izi var.", 154, 141, 88, 39),
            new("Ekmek fırını", "İlk denemeden kalma bir somun, tuğlanın üstünde taş gibi sertleşmiş.", 310, 101, 85, 120),
            new("Demir kanca", "Kancanın kıvrımında mavi bir ip parçası sallanıyor.", 187, 78, 28, 48),
        ],
        "05-10" => [
            new("Küçük çan", "Çanın ağzı epey aşınmış. Çevredeki herkesin uykusu bu küçük tokmağa bağlı.", 23, 45, 51, 71),
            new("Korkuluk", "Günlerin sayısı buraya çentiklenmiş. Bazı sabahların karşısında birer küçük yıldız var.", 121, 180, 167, 28),
            new("Tavan kirişi", "Düğüm yerindeki ahşap yumuşamış. Direk, çan her vurduğunda hafifçe eğiliyor.", 106, 46, 182, 38),
        ],
        "05-12" => [
            new("Ayak izleri", "İzlerin arası eşit değil. Kapıdan gelen kişi sağ ayağını sürümüş.", 223, 204, 89, 53),
            new("Kapı", "Eşikteki kar henüz erimemiş. Kapı kısa süre önce aralanmış olmalı.", 350, 79, 44, 117),
            new("Yatak", "Battaniyenin üstü dümdüz. Yatağın altına bir çift ıslak çizme itilmiş.", 162, 145, 82, 32),
        ],
        "05-13" => [
            new("Sol ağız", "Basamakta duran küçük bir cam kıymığı tavandaki ışığı duvara taşıyor.", 22, 139, 40, 95),
            new("Üst ağız", "Açıklığın üstündeki taş, yıllarca aynı çizgide ısınmaktan renk değiştirmiş.", 345, 89, 32, 61),
            new("Alt ağız", "Diz çökünce bu kanalın öteki ikisinden daha derine gittiği görülüyor.", 345, 166, 32, 69),
        ],
        "05-14" => [
            new("Saat kaidesi", "Taşın çevresindeki işaretler eşit aralıklı. Birinin üstünden iki kez geçilmiş.", 136, 140, 132, 48),
            new("Karanlık sokak", "Sokaktan bir kapı sesi geliyor. Eşiğin yanında yere çizilmiş soluk bir ok var.", 251, 96, 87, 30),
            new("Fener", "Kapağın altında azıcık yağ kalmış. Taşın üzerinde uzayan leke hâlâ parlak.", 337, 126, 36, 31),
        ],
        "05-15" => [
            new("Hesap çekmecesi", "En alt göz çok ağır. Ahşabın iç yüzeyinde üst üste yığılmış paraların izleri var.", 112, 161, 46, 58),
            new("Defterler", "Ciltlerin sırtları tarihe göre sıralı. Aynı ay için iki ayrı defter tutulmuş.", 203, 62, 96, 41),
            new("Masa lambası", "Lambanın ışığında masaya bastırılarak yazılmış rakamların izi seçiliyor.", 258, 107, 39, 48),
        ],
        "05-16" => [
            new("Kırık dişliler", "Dişlerden birinin ucuna sıkışan ince lif, elini yaklaştırdığında hafifçe geriliyor.", 22, 145, 143, 84),
            new("Yan cep", "Gözün karanlığa alışınca duvarın arkasına kıvrılan dar bir girinti seçiyorsun.", 119, 64, 133, 74),
            new("Kristal damar", "Soğuk mavi ışık kayadan kayaya geçiyor. Her parlayışta uzaktan bir tıkırtı geliyor.", 271, 147, 84, 70),
        ],
        "05-17" => [
            new("Mühür masası", "Tahtanın üzerinde bir mühür çapında aşınma var. Oyuk son yıllarda biraz daha derinleşmiş.", 130, 152, 165, 33),
            new("Yol", "Patika yamacı dönerken ikiye ayrılıyor. Ağır arabaların açtığı teker izleri sağa sapmış.", 310, 108, 59, 42),
            new("Huş gövdeleri", "Gövdelerin üstünde aynı yükseklikte ip izleri var. Bir zamanlar burada da bir bariyer kurulmuş.", 17, 78, 65, 72),
        ],
        _ => RegionalDetails.For(id)
    };
}

