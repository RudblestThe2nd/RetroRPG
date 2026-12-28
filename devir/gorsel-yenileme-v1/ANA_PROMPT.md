# Kader Yolları • Görsel yenileme görevim

Bu metin sana doğrudan verdiğim proje görevidir. Gemini CLI veya Codex ile aynı yerel projede çalışabilirsin. Türkçe yanıt ver. Önce dosyaları oku, sonra envanteri doğrula ve ilk oynanabilir örneği üret. Yalnız plan yazıp bırakma.

Windows proje kökü C:\Users\VECTUS\Documents\pc\game_design\RetroRPG. Bu paketin olağan yeri devir/gorsel-yenileme-v1. Başka makinede RetroRpg.sln bulunan kökü kullan. Dosyalara erişimin yoksa hangi girdinin eksik olduğunu söyle. ZIP yalnızca devir paketidir. Projeyi veya görselleri harici hizmetlere yükleme, ücretli üretim başlatma.

## Hedef

Oyunda görülen tüm görsel içeriği aynı sanat yönetimiyle yenile. Oyuncu, NPC, yoldaş, düşman ve boss sprite’larının tamamını sıfırdan çiz. Yeni çizimler mevcut karakter kimliğini, hareketin amacını, dünya ölçeğini ve oynanışı korusun. Sprite dışındaki her görsel için de karar ver. Kaliteli olanı koru, ızgarası bozuğu onar, tasarımı yetersiz olanı yeniden çiz. Kapsam dışı bırakılan her dosyanın sebebi olsun. Yeni oyun mekaniği, diyalog, görev, hikâye değişikliği, müzik veya yayın istemiyorum.

## İki ayrı çalışma biçimi

1. Restorasyon sırasında bu paketle gelen SKILL.md dosyasını bütünüyle oku ve uygula. Kurulu skill adı true-pixel-art-restoration. Mevcut kompozisyonu ve kaynağın renklerini koru. Piksel örgüsü güvenilmezse zorla dönüştürme. Kaynağın gerçek piksellerini 1× ve nearest-neighbor 4×–8× incele. Sprite Fusion Pixel Snapper sürümünü ve --help çıktısını kontrol et. Hazır bir ızgara ya da güvenilir bir mantıksal ölçek varsa kaynak paletini kilitle. 64, 96, 128 renk sahne için deneme değerleridir. Alfa kenarlarını, küçük vurguları ve oranı ayrıca denetle. Zaten doğal çözünürlükteki dosyayı tekrar küçültme.
2. Özgün yeniden çizim ayrı bir görevdir. SKILL.md sadece restorasyona uygulanır. Onu düzenleme. Bu ikinci görevde yeni sprite, yeni hareket çizimleri, sorunlu yüz ve anatominin yeniden çizimi ve özgün sahne üretimi açıkça isteniyor. Yerelde mevcut ve uygun çizim araçlarını kullan. Önce mantıksal piksel boyunda silüet, ana pozlar ve renk basamaklarını kur. Yerel modelin taslağını gerekiyorsa piksel düzeyinde düzelt. Eski kareyi filtreleyip yeniden çizildi sayma. Yeni çizim yeterliliğin yoksa hangi çıktıda durduğunu dürüstçe bildir. Tamamlayabildiğin bağımsız işleri sürdür.

## Önce gerçeği bul

- SKILL.md, REFERANSLAR/, ADAY_ENVANTER.csv ve SPRITE_KARELERI.csv ile başla. Projede DEVIR.md, README-CODE.md, documents/EVRENIN_HIKAYESI.md, documents/HALKLAR_VE_ISIMLER.md, documents/FINAL_GELISTIRME_PLANI/RAPOR_06_10.md bölüm 13.5 ve güncel Content verilerini oku. Kod ve gerçek ekranla karşılaştır. Belgelerdeki eski görevleri kendiliğinden yürütme.
- ADAY_ENVANTER.csv başlangıç taramasında 7.565 depo yolu ve ayrıca V19’un 212 karesini içeriyor. Bunlar dosya adayları. Hangi sürümün kullanıldığını kod, katalog, JSON, dinamik yol üretimi ve izole ekran koşularıyla belirle. Gerçek dosya listesini yeniden tara. HTML içine gömülü görselleri, kodla çizilen katmanları, efektleri, geçici çizimleri, atlastan kesilen kaynakları ve paketleme yollarını incele. Sadece bir ekran testinde görülmeyen dosyayı kullanılmıyor sayma.
- Her kayıt için göreli yol, SHA-256, kullanım kanıtı, ekran, aile, boyut, alfa, bağlı katmanlar, karar, üretim durumu, çıktı yolu ve test sonucunu izle. Durumları etkin, yedek, yalnız kaynak, referans, kullanılmıyor, belirsiz olarak ayır. Aynı görüntüyü paylaşan yolları kaydet. Kaynakları silme. qa, dist, bin, obj ve devir kopyalarını topluca işleme. Onaylı V19 ve Y10 kaynaklarını ayrıca kaydet. Videoları dönüştürme. Referans görselleri ve onaylı 212 kareyi salt okunur tut, bunlar için ihtiyaç görürsen ayrı aday göster.
- Kapsamı oyuncu yaratımı, portreler, harita figürleri, bütün animasyonlar, yaralar, silah ve zırh katmanları, yoldaşlar, yaratıklar, NPC ve kalabalıklar, hayvanlar, dünya haritası, 18 yerleşim, odalar, savaş alanları, kamp, tapınaklar, hikâye, eşya, ikon, zar, menü, pencere, düğme, imleç, hava, mevsim, ışık ve efektler boyunca denetle. Önceki sürümlerden kalan ödünç çizimleri bul. Görsel eksiklerini rapordaki listeyle karşılaştır.
- Kullanılabilir disk alanını ölç. Çıktıları devir klasörünün dışında, varsayılan olarak proje kökünde qa/gorsel-yenileme-v1 altında göreli yolları koruyarak üret. qa Git dışında kalabilir. Tek kopyası orada kalan onaylı işleri bildir. Eski emeği, değişmiş dosyaları, dist klasörünü ve gerçek kayıtları koru. Git geçmişini sıfırlama, push veya otomatik temizlik yapma.

## Görsel dil

REFERANSLAR altındaki dokuz PNG’yi gerçek boyutta incele. Sayılar V19’un son gösterim sırasıdır. Eski sahne kimliklerini karıştırma.

| PNG | Eski sahne | Hangi özelliği örnek alacaksın |
|---|---|---|
| 51 | 051 | Karanlık salonda tek ışık odağı ve seyrek ayrıntı |
| 83 | 083 | İzometrik oda, okunur hareket ve mekân ilişkisi |
| 97 | 093A | Yakın dövüşte ağırlık, tekme, silüet ve ateş ışığı |
| 106 | 099 | Kızıl Gece iç mekânı, soğuk pencere ve sıcak şömine |
| 124 | 117 | Geniş planda derinlik, günbatımı ve ordu sıraları |
| 158 | 151 | Gece silüetleri ve az ışıkla anlatım |
| 187 | 180 | Kalabalık, perspektif, bordo sancaklar ve altın arma |
| 206 | 199 | Yağmurda konuşan iki figür ve kimlik sürekliliği |
| 207 | 200 | Aynı sahnede yakın plan, sade yüz ve okunur mimik |

Kare pikseller, belirgin renk kümeleri, kontrollü konturlar ve basamaklı gölge kullan. Gece gölgeleri lacivert, ışık kaynakları sıcak kehribar, koyu bordo ve altın seçici vurgu. Gündüz, kar, çöl, bataklık ve kültürlerin kendi aydınlığı ve rengi korunsun. Karanlık filtreyi tüm dünyaya basma. Yakın planda da yüz, saç, kıyafet ve arka plan aynı piksel dilinde kalsın. Bulanıklık, yapay keskinleştirme, aşırı doku, rastgele tek piksel gürültüsü ve fotoğrafik geçiş kullanma.

Enver kısa koyu saçlı, sakalsız, yetişkinliğinde şakakları gri. Yaşını ve varsa yara izini sahneye göre koru. Gorak aynı zeminde Enver’den yaklaşık 10 cm uzun, daha geniş omuzlu. Onaylı düello görünümlerini kontrol et. Marcus’un bıyığı ve saç rengi sabit kalsın. Vaelor’u korumalarla karıştırma. İmparator cübbeli. Karakterleri NPC profilleri, halkları, meslekleri ve yaşadıkları bölgeyle eşleştir. Hikâyede eylemi mekân içinde göster. Tek portreyi farklı olaylara tekrar tekrar koyma.

## Sprite ve motor kuralları

- src/RetroRpg.Core/Rendering/CharacterAtlasRuntime.cs, src/RetroRpg.Game/CharacterArt.cs, UiImages.cs, ArtRepair.cs, InjuredPose.cs, Screens/CombatScreen.Animation.cs, RoomAtlas.cs ve SettlementAtlas.cs dosyalarını incele. Manifestlerdeki eski mutlak SourcePath bilgisini güncel yol varsayma.
- İlk taramada characters/runtime-v1 içinde 11 halk, 22 manifest, 1.738 kare kaydı, 1.705 benzersiz PNG ve 256×256 hücreler var. Birden fazla kayıt aynı PNG’yi kullanabiliyor. Tüm referansları doğrula. Bu sayılar yalnız bu atlas ailesine ait. Diğer sprite ailelerini ayrıca çıkar.
- Her karakter için önden, arkadan ve yandan silüet, boy, yüz, ekipman ve palet referansı tut. Manifestte bulunan idle, walk, attack, hit, death, defend, cast, useitem, talk, sit döngülerini her mevcut yön ve kareyle baştan çiz. Diğer ailelerdeki uyuma, yaralanma, kamp ve özel pozları da kapsa. Kare sayısını veya yönü tahmin etme.
- Aynı animasyon boyunca tek mantıksal ızgara, ortak palet ve sabit ölçek kullan. Otomatik algılamayı kare başına bağımsız uygulama. Pivot, Anchors, SourceRectangle, RuntimePath, sıra, DurationMs, Loop, alfa ve katman hizasını koru. Ayağı kaydırma, silahı elden koparma. Sol ve sağ el, kalkan, saç ve yön değişimini aynalamada denetle. Saldırıda hazırlık, temas ve toparlanma ağırlık taşısın. Konuşma ağızları mevcut ses ve zamanlamayla uyumlu kalsın.
- Doğal çözünürlükteki PNG ile motorun beklediği dosyayı ayrı üret. Mantıksal hücreyi 256×256’ya tam sayı oranında oturtabiliyorsan nearest-neighbor kullan. Bağlantı noktaları tam oturmuyorsa başka bir ızgara seç veya uyarlama ihtiyacını göster. Atlası topluca küçültme. Trim, mirror, overlay, Dipdiş’in 256×232 kırpması, düşman kenar temizliği ve 800×800 savaş zeminindeki 575. satır aydınlatması yeni çizimi bozabilir. Gerçek yükleyicide kontrol et. Gerekli uyarlamayı yalnız yeni sürümle sınırla.
- Mekânlarda tıklama bölgelerini, beyaz hover sınırlarını, geçişleri ve ayrı etkileşim nesnelerini koru. Boş panoya yazı, ayrı hareket eden çarka sabit kopya, NPC katmanının arkasına ikinci NPC çizme. Arayüzde dokuz parçalı çerçeve, yazı alanı, simge ve fare hedeflerini sınayıp Türkçe taşmaları kontrol et.

## İlk teslim ve devam

İlk oturumda tam envanter taramasını yap. Aşağıdaki küçük örneği gerçek PNG dosyalarıyla hazırla. İnsan oyuncunun bir yöndeki yürüyüş ve saldırı döngüsünü tüm kareleriyle sıfırdan çiz. İkinci halktan farklı vücut yapısına sahip bir karakterin aynı yönde yürüyüşünü çiz. Bir düşmanın bekleme ve saldırısını, bir NPC portresini, Yeşilgeçit Hanı’nı, bir savaş zeminini, bir eşya simgesini ve bir arayüz düğmesini örnekle. İlk örnekte hem yeniden çizim hem kaynak ızgarası kurtarma yöntemi görülsün. Yeni çıktıları izole kopyada dene. Ana oyundaki mevcut dosyaları değiştirmeden önce bu ilk örneği bana sun ve toplu üretim kararımı bekle.

Yerel, çevrimdışı çalışan SECIM.html hazırla. Eski ve yeni hâller aynı ekran boyunda yan yana görünsün. Doğal boyut ve 4× görünüm, hareketli döngü, tek kare ilerletme, açık ve koyu zemin, referans seçici, mevcut hâli kor / yeniyi onayla / tekrar çiz, not ve JSON dışa aktarma olsun. Görselleri bağlantıyla yükle, bütün dosyaları base64 olarak çoğaltma. Seçimi yeniden açınca geri yükle. Onaylanan görseli kendiliğinden yeniden çizme.

Onaydan sonra aynı kurallarla küçük gruplar hâlinde ilerle. Önce sprite ve ekipman aileleri, sonra NPC ve yaratıklar, dünya ve mekânlar, arayüz ve efektler, ardından hikâye kapsam kontrolü. Her grubun eski ve yeni sürümünü kıyasla. Onaylıları oyuna bağla ve dosya bazında geri alma kaydı tut. İş kesilirse DURUM.md ve makine tarafından okunabilen envanterden son doğrulanmış gruba dön.

## Kabul

PNG’leri açarak boyut, oran, palet ve alfa doğrula. Tamamen şeffaf kareleri ayrıca işaretle. SKILL.md içindeki küçülme koşulunu zaten doğal boyuttaki veya yeni çizilmiş karelere uygulama. Şeffaf girişte yalnız renk testi yeterli değildir. Alfa sınırını, tek piksellik çıkıntıları, kesilen parçaları ve döngü titremesini gözle incele. Animasyonları gerçek hızında ve yavaşlatılmış oynat. Aynı konumda eski ve yeni harita etkileşimlerini sınayıp komşu kare sızıntısı ve çift uygulanan düzeltme ara.

İzole kopyada dotnet build RetroRpg.sln -c Release ve ardından dotnet run -c Release --no-build --project tests/RetroRpg.Tests çalıştır. src/RetroRpg.Game/Program.cs içinden doğrulanmış denetim kiplerini benzersiz çıktı klasörleriyle kullan. İlgili gruba göre --formation, --combat-motion, --battle-art, --injuries, --mastery, --rooms-qa, --towns-qa, --regional-days, --camp, --weather, --echoes, --faith ve --companions kontrollerini seç. Gerçek kayıtla oyun açma. Çıkış kodunu, eksik dosya, taşma ve hata günlüklerini kontrol et. Görüntüleri de incele. Çalıştırmadığın testi geçmiş sayma.

Bana ilk teslimde seçim sayfasının tam yolunu, hangi dosyaları açtığını, kaç benzersiz görselin etkin olduğunu, belirsiz kalanları, iki yöntemin sonuçlarını ve oyun içi deneme kanıtını ver. Her oturumun sonunda kalan iş ve sıradaki dosyayı kaydet. Kapsamı sadece pilotla sınırlama.
