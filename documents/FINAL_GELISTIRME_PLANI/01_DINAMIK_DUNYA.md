# 01 • Dinamik dünya ve kalıcı harita değişiklikleri

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. İlk çalışmada mevcut sürümü doğrula. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Kökiskele’ye geri dönen oyuncu kararını haritadan, ulaşımdan, insanların yerinden ve fiyatlardan anlasın. İlk oynanabilir örnek **YG-01 · Evimiz Dün Buradaydı**. documents/GOREVLER_VE_ITIBAR.md bölümler 7 ve 15 ile OYUNCUNUN_HIKAYESI_VE_KISISEL_GOREVLER.md içindeki güneybatı ormanını oku. Mevcut Kökiskele su baskını ve diğer görevlerle çakışmayı önce çöz.

## Uygula

1. World/RoadNetwork.cs, RoadWalk.cs, HexMap.cs, LivingWorld/SettlementState.cs, WorldEffects.cs, Screens/MapScreen.cs, VillageLayers.cs ve RegionalLife.cs üzerinden kalıcı durumun kaynağını belirle. Mevcut sonuç bayraklarından türetilebilen bilgiyi tekrar saklama. Kalıcı ve geçici yol kapanmalarını ayrı nedenlerle izle. Oturumlar arasında paylaşılan RoadNetwork.World verisini değiştirme.
2. Fen’in evini, üç izi, annesini, çizmeleri, savunma düzeneğinin kanıtını ve Seyra’nın teklifini mevcut görev ekranlarına bağla. Uyarı, kayıkçıları toplama ve tek bir anıyı kopyalama hazırlıkları birbirinden bağımsızdır. Çizmeler ayrıca teslim edilir. Son karar öncesinde etkilenecek alanları ve geri dönüşsüzlüğü göster. Menüde beklemek felaket başlatmaz.
3. **Mühür** seçilirse alt kuşağı yak, oyma evleri ve orman yolunu değiştir. Hazırlığa göre Kızılburç’ta göçmen veya kayıp ilanı göster. Kayık ulaşımı, ot ithalatı ve Elarion’un üst koruya çekilmesini işle.
4. **Kayıklar** seçilirse sur kapanır, meydan ve pazar taşınır. Hazırlıksız oyuncuya son kurtarma seferini sun. Karşı kıyıda temel hizmetler erişilir olsun. **İlk Kök** seçilirse yalnız korunun hafızası silinir. Önce örnek anı dinlet. Korunan tek kayıt ve Drakmor’daki sınır davası ileride bu sonucu okuyabilsin. Elarion bulunmadığında kurucu kabartması yolu açar.
5. Artık geçilemeyen yol, otomatik rota, devam eden yürüyüş, tıklama ve eski kayıt konumu aynı geçiş kuralını kullansın. Yeni durum haritada ayrı katmanda çizilsin. Erişimi kapanan zorunlu bir ipucunu uygun kişiye taşı. Eski yollar geri gelse bile yanmış ağaçları diriltme.
6. Aynı yöntemi kodda var olan Kül Yaylası tahliyesine, Saz Bentleri çarkına, Akhuş geçişlerine ve tamiri tanımlı diğer sonuçlara uygula. 18 yerleşim için mevcut olayları tara. Belgede karşılığı olmayan yıkımı icat etme.

## Kabul

- Üç sonu tüm geçerli hazırlık birleşimleriyle sabit girdiler üzerinden dene. İki ayrı kayıtta farklı orman durumları birbirine karışmasın.
- Rotanın ortasında kapanış, kaydet/yükle, dönüş ve tamir sonrası tekrar rota bul. Geçersiz kenardan geçme veya bir anda başka biyoma atlama olmasın.
- Aynı kamera ve yakınlaştırmada önce/sonra görüntüleri, göçmen konumu, fiyat ve görev günlüğü birlikte tutarlı olsun. --roads, --towns-qa, --ash-highlands ve --bell kiplerini ilgili yeni testlerle tamamla.

## Çalışma kaydı

- Durum — Tamam (24 Aralık 2026)
- Başlangıç durumu ve mevcut kod — Derleme 0 uyarı, 0 hata. Testler 176/176. YG-01 kodda yoktu, yol ağı yalnız Güney Kapısı ve kilitli hücreleri tanıyordu.
- Son doğrulanan adım ve değişen dosyalar — Altı uygulama maddesi de bağlandı.
  - Yeni: `World/WorldChanges.cs` (kararların dünyadaki karşılığı), `Story/RootsQuest.cs` (YG-01), `Screens/WorldMapArt.cs` (harita katmanları), `Screens/RootsArt.cs` (yerleşim izleri), `RootsChecks.cs` (`--roots` kipi), `tests/RootsTests.cs`.
  - Bağlantılar: `RoadNetwork`, `HexMap`, `GameSession`, `Residents`, `LivingEconomy`, `LivingQuests`, `SettlementState`, `WorldClock`, `StoryCatalog`, `StoryEvent`, `EndingRules`, `MapScreen`, `StorySceneScreen`, `RegionalScreen`, `RegionalArt`, `RegionalCourtyard`, `RegionalLife`, `ResidentsScreen`, `InvestigationScreen`, `RoomAtlas`, `SettlementAtlas`, `SettlementDrawings`, oyun ve test `Program.cs`, `Content/LivingWorld/12-NEWS.json` (4 haber, 8 tepki).
- Alınan kararlar ve kayıt uyumluluğu —
  - Yol durumu kaydedilmez. `kok:ending`, `ash:ending`, `bell:drained` ve Ayazçam görev sonucundan her seferinde okunur. SaveVersion 5 kaldı, eski kayıt özgün haritayla açılır. `RoadNetwork.World` kurulduktan sonra değişmez.
  - Tıklama, rota, adım ve kayıt yükleme tek kuralı kullanır. Kapalı kesime girilemez. Yol üzerindeyken kapanırsa oyuncu aynı kesimden çıkabilir. Kalıcı kapanan yoldaki kayıt en yakın açık yola alınır.
  - **Mühür**: orman yolu kapanır, erzak kayığı hattı açılır, han iskeleye geçer, ot %20 pahalanır. 72 saat sonra Kızılburç’ta uyarıldıysa çadırlar, uyarılmadıysa ilanlar görünür. Elarion’un üst koruya çekilmesi metinde işlenir.
  - **Kayıklar**: aynı yerleşim kimliği karşı kıyıdaki durağa taşınır. Pazar, han ve şifacı çadırdadır. Yiyecek iki hafta %15 pahalıdır. Köprüdeki yarım işler cezasız düşer. Karar ekranı bunu önceden yazar.
  - **İlk Kök**: yol kapanmaz. Tek kopya `kok:copy` içindedir. Sınır davası `RootsQuest.BorderWitness` ile `tree`, `copy` veya `none` okur. Elarion’un yokluğu `elarion:away` bayrağıyla bildirilir, o durumda kabartma yolu açar.
  - Diğer sonuçlar: Kül Yaylası’nda lav alt yolu kapatır, devin gövdesi köprü olur. Bent boşalınca Veyra Taş Yolu yürünür. Ayazçam’da kış kapanması 456 saatlik nöbetle biter, çan kararı kapıyı 20.00–06.00 arasında kapatır. Akhuş yayaya açık kalır, köprünün hâli haritada görünür. Taranan diğer olaylarda belgeli yol yıkımı yoktu, eklenmedi.
  - Zar etiketleri bütün hikâye sahnelerinde gereken ham zarı gösterir. Örnek: `BİLGELİK 11+ · d20 +1`.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 183/183 (yeni 7). Üç son × uyarı × kayıkçı × dört kopya hâli × çizme = 96 birleşim aynı testte oynanır.
  - Testler dört paralel parçada koştu: `-- --shard 1/4` … `4/4`. Parametresiz komut hepsini sırayla koşar.
  - Son sürümle temiz biten kipler: `--roots` 72, `--roads` 227, `--towns-qa` 354, `--ash-highlands` 248, `--bell` 71, `--rooms-qa` 273 görüntü. Çıkış kodu 0, taşan metin ve eksik görsel yok. Son metin düzeltmesinden önceki sürümle `--glacier`, `--frostpine`, `--lantern`, `--birch`, `--slate-mines` ve `--flour-cart` da temizdi.
  - İlk `--roots` koşusunda taş köprü ve Veyra yolu çizimi “Overflow error” penceresi açtı. İşaretsiz sayı hatasıydı, düzeltildi. Kip artık çizim hatasını `failure.log` dosyasına yazar ve 1 ile çıkar.
  - Görüntüler geçici klasöre yazıldı, repoya eklenmedi. `RetroRpg.Game.exe --roots <boş klasör>` aynı kareleri yeniden üretir. Koşular gerçek kayıt klasörünü değiştirmedi.
- Oyunda nasıl denenir — Kökiskele’ye git, Fen’in işini al, üç ize bak, eve gir, çizmeleri al. Levha, model ve Seyra’dan sonra “Karardan önce” ekranı açılır. Burada kaydet. Üç sonu aynı kayıttan dene: karar ekranında kırmızı kapanacak yeri, sarı yeni yolu gösterir. Sonra haritada Yeşilgeçit’e rota çiz, Kökiskele’ye girip pazara ve Fen’e bak. Mühür’den üç gün sonra Kızılburç’ta ÇEVREYİ ARA.
- Eksik, engel veya devam adımı —
  - Eksik çizim: Fen, annesi, Seyra ve Elarion için sahne kareleri (800 × 540, kişi katmanı ayrı). Şimdilik oda ve meydan görselleri kullanılıyor.
  - Eksik çizim: çadırlı Kökiskele için özgün yerleşim resmi (896 × 784). Şimdilik meydan görseli ve mevcut çadırlar birleşiyor.
  - Drakmor sınır davası henüz yok. Yalnız okuyacağı sonuç hazır.
## Bağımsız kabul sonucu

**Geçti.** Kule hapishanesiyle Mercek arasına Vaelor’un üç farklı suçlaması eklendi. Hazırlıklara bağlı cevaplar ve susma seçeneği var. Görevi çözmemiş oyuncu doğrudan Mercek’e geçiyor. RootsQuest.cs ve StoryCatalog.cs akışı, RootsChecks.cs ekran örneklerini, RootsTests.cs kayıt sonrası dalları kapsıyor.

Release testleri 184/184 geçti. roots, roads, towns-qa, ash-highlands, bell ve rooms-qa toplam 1.249 görüntü üretti. Hata, eksik görsel veya taşma kaydı yok. Kökiskele görüntüleri toplu olarak incelendi. dist/RetroRpg.Game.exe güncellendi ve --roots tekrar 76 görüntüyle temiz tamamlandı. Yukarıdaki özel çizim ve Drakmor notları geçerli.

Kabulden sonra sıradaki dosya [Suç, tanık ve aranma](02_SUC_TANIK_ARANMA.md).
