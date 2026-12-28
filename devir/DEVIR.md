# RetroRPG • Kod geliştirme devri

**27 Aralık 2026 · Etkin iş** — [Han ilanları ve yan görev anlatımı](gorev-anlatimi/CLAUDE.md). Önce bu görev dosyasını ve [kaynak haritasını](gorev-anlatimi/KAYNAKLAR.md) oku. Önceki işler bu tur için talimat değildir.

22 Aralık tarihli teknik arşiv aşağıda devam ediyor. Güncel denetimde dist yerine kendi yeni derlemeni çalıştır.

## Karakter adları

Bundan sonra oluşturulan karakterlere Türkçe ad veya soyadı verme. İsimleri karakterin halkına, bölgesine ve kültürüne uygun seç. Mevcut karakterlerin adlarını koru.

## Yerleşim haritaları

- Yeşilgeçit dışında sekiz isimli yerleşim ve dokuz bölge merkezi için 17 ayrı çizim var. Gündüz ve gece görünümlerini T ile, bina ipuçlarını H ile, bölgeye özgü geleneği Yöre ile aç. Haritada M veya MEKÂNLAR yakın yerleşime girer. Dükkânlar, izinler ve görev tetikleri eski kimlikleri kullanır. Dışarıda kalan tekil görev durakları ve Kule kendi akışlarını korur.
- `Screens/SettlementScreen.cs` ortak yaklaşma, kontur, klavye ve tedaviyi yönetir. `Screens/RegionalScreen.cs` bina içi seçenekler ve hizmetleri açar. `Screens/SettlementAtlas.cs` merkezleri ve yol yerleşimlerini eşler. Haritadaki 196 isimsiz yer biyom planlarını paylaşır ve kendi hizmetlerini kullanır. Yerel özel görevleri kopyalama.
- `Screens/SettlementDrawings.cs` içinde 512×448 önizleme koordinatları, kırpma, yürüyüş, gece ışıkları, 81 bina ve geçiş bulunur. `SettlementDoor.cs` aynı çokgenle hem kontur hem tıklama testi yapar. `Screens/RegionalArt.cs` efektleri çizer. `Screens/SettlementCustom.cs` içindeki 17 yerel etkileşim seçimden sonra `custom:<plan>` anahtarıyla kaydedilir. Ödül, itibar veya hikâye adımı vermez.
- Oyun yalnız `assets/final-production-v6/settlements` içindeki 17 PNG'yi kullanır. Yerel model tarifleri `D:\gorsel_ciktilar\RetroRPG\yerlesimler` içinde. Kızılburç için citadel.png seçildi. `redburg.png` kullanılmayan adaydır.
- Yeni test için `dist\RetroRpg.Game.exe --towns-qa qa\towns-yeni` çalıştır. Son yayında `qa/rooms-settlements/yerlesimler.html` seçili 149 ekranı gösterir. Galeri yanındaki towns-qa klasörüne bağlıdır.

## Yeşilgeçit yerleşim haritası

- Dünya haritasında Yeşilgeçit'te M, MEKÂNLAR veya Çevreyi Ara üzerinden köye girilir. Han, pano, fırın, çiftçi evi, ambar, yadigâr sahibinin evi, şifacı, pazar kasaları ve değirmen yolu için dokuz hedef var. Değirmenin kendi durağı korundu. Tıklamak rotayı gösterir. T ile ışık değişir. Bu seçim yalnız açık oturumda saklanır ve oyun içi zamanı ilerletmez.
- `GreenfordArt.cs` içindeki Door köşeleri `assets/final-production-v6/rooms/01/yesilgecit.png` üzerinde 1024×896 koordinatlarıyla tanımlandı. Bu tek yerleşim resmi 81 oda fonuna ek olarak üretildi. Elusarca, 12 adım, CFG 2, seed 91042. Tarif ve iki aday `D:\gorsel_ciktilar\RetroRPG\yesilgecit` içinde. Fare testi ile beyaz kontur aynı çokgeni kullanır.
- `Screens/GreenfordScreen.cs` köyü, yaklaşma animasyonunu, fırının kapalı durumunu ve şifacı onayını yönetir. Hareketli ayrıntılar GreenfordArt içinde, yerlerin sesini PlaceSounds seçer, GameAmbience çalar. `--rooms-qa` dokuz tıklamayı, yaklaşmayı, çakışmayı, kapalı fırını, rota ve geri dönüşleri denetler. `--inn-qa` handan doğrudan bu ekrana dönüşü bekler. Diğer merkezlerle paylaşılan giriş kodu SettlementScreen içindedir.

## Han ve araştırılabilir mekânlar

- Mekân dosyalarının güncel listesi `D:\gorsel_ciktilar\RetroRPG\v4_final\MEKANLAR.csv`. 81 onaylı arka plan var. 6 ilk grup, 42 doğrudan seçim, 26 düzeltilen ve 7 yeniden çizilen kart. 75 yeni kartın karşılaştırması `uretim_tur2\inceleme.html` içinde. `CIKTI_LISTESI.md` üretim sırasındaki önerileri gösterir. Son seçimler için MEKANLAR.csv geçerli. Atlasın kalan 33 kartı 20 mevcut sahne ve 13 türetme planıdır. Bunlar ayrı teslim edilmiş görseller olarak sayılmadı.
- Çalışan örnek [InnScreen.cs](../src/RetroRpg.Game/Screens/InnScreen.cs). [RoomScreen.cs](../src/RetroRpg.Game/Screens/RoomScreen.cs) içindeki `Target` yöntemi fare ve klavye için aynı işlemi kaydeder. Nesneye fareyle gelince veya ok tuşlarıyla odaklanınca beyaz kontur ve ad görünür. Odak kaybolunca ikisi de gider. Menü değişiminde `ResetTargets` çağrılır. Enter ve Boşluk seçer, Esc bir önceki görünüme döner.
- Han çizimi `Screens/InnArt.cs`, kurallar `RetroRpg.Core/World/Inn.cs` içinde. Handa açılan hikâyeden dönmek için `MainGameForm.ShowInnStory` ve `ReturnFromStory` akışını izle. Panodan gelen oyuncu panoya dönmeli. Dinlenme ücretini hana girişte alma.
- 81 onaylı fonun tümü `assets/final-production-v6/rooms/` altında. Oyun üretim dizinine bağımlı değil. Han 800×800, yatay sahneler 800×540. Görseli kareye esnetme. İşaretleme ve tıklama aynı ölçek ve ofseti kullanmalı.
- Haritada M veya MEKÂNLAR yakın kapıları ve diğer duraklara rota önizlemesini açar. İlgili hikâye adımında İNCELE aynı sahneye dönüşü korur. Odada H ipucu verir, oklar ve Enter ya da numara tuşları nesne seçer. Harita üzerinden yapılan inceleme kaydedilir. Hikâyede mevcut kayıt noktaları korunur.
- `Screens/RoomAtlas.cs` 24 durak, erişim koşulları, nesne bağlantıları ve olay eşlemelerini içerir. Haritada ayrı noktası bulunmayan adresler yakın bir durakta gruplandı. Örneğin Voss ve Gorak Ayazçam'da, Kharad Arduvaz'da. Örs, sicil, Voss, Dokuz Klan, mağara ve kamp sıralı keşif verir. Bu keşifler henüz yazılmamış görevleri tamamlamaz.
- `Screens/InvestigationScreen.cs` oda listesi ve görsel inceleme ekranıdır. `RoomDetails.cs` 38, `RegionalDetails.cs` 41 odanın etkileşimlerini tutar. Han ve ilan panosu kendi ekranında çalışır. Kayıt anahtarı `room:{oda kimliği}:{sıfırdan başlayan sıra}` olduğundan mevcut nesne sırasını kayıt göçü olmadan değiştirme. Yerler 400×270 ölçüsünde tanımlanır. `InspectPoint.Bounds` bunu ikiye katlar ve 72 piksel başlık payı ekler. Çan ve zarfları `RoomProps.cs` çizer.
- Tasarım ve nesne katmanları [oda atlasında](../documents/oda-atlasi/ODALAR.md). Görsel kökü `D:\gorsel_ciktilar\RetroRPG`. Onaylı kaynak `v4_final/2x`. İlk tur adayları `uretim_tur1`, kararlar `uretim_tur2/KARARLAR.json`. H hazır, D düzeltme, Y yeni çizim. Adayın varlığı tek başına onay anlamına gelmez. 02-11 eski ambar için birinci adayın merdivensiz düzeni, 05-04 için ikinci adayın üç askısı seçildi. Çanlar etkileşimli ayrı nesneler.
- Posta odası görevi verilirse önce `Screens/PostDeskScreen.cs`, `RetroRpg.Core/Story/PostDesk.cs` ve `GlacierMonastery.cs` dosyalarını oku. Üç zarfın sırası alıcıların sırasından farklıdır. Kararı `PostDesk.Deliver` verir. Yanlış teslim zarfı tüketmez. Teslim edilmiş zarfı tekrar kullandırma. Yrsa'nın gizli mektubunu masaya koyma.
- Oda denetimi için `dist\RetroRpg.Game.exe --rooms-qa qa\oda-yeni` komutuna her koşuda boş bir çıktı klasörü ver. Başarılı çalışmada rooms.txt içinde 79 oda, 238 etkileşim ve 24 durak raporlanır. Önce koşullardan bağımsız tüm noktalar fareyle sınanır. Ardından izinler verilerek gerçek duraklardan giriş, yol bağlantıları ve klavye denetlenir. Kışla ve arşiv için ayrıca izinsiz erişim engeli sınanır. Her görev için doğal ilerleyişin yerini tutmaz.
- Han için `--inn-qa`, posta için `--glacier` seçeneklerini ayrı yeni QA klasörleriyle kullan. Önceki `qa/inn-v4` çalışmasında 31 PNG üretildi. `missing.log` ve `text-overflow.log` boştu. 22 Aralık'ta mevcut Release çıktısıyla konsol testleri tekrar çalıştırıldı ve 107/107 geçti.

## Nerede çalışıyoruz?

- Proje kökü `C:\Users\VECTUS\Documents\pc\game_design\RetroRPG`. Üstteki `game_design` altında eski proje de var. Çözümü bu klondan aç.
- Dal `main`, devir sırasında HEAD `76ab03c`. Çok sayıda düzenlenmiş ve henüz izlenmeyen dosya var. Bunların tamamını yerel projenin parçası kabul et. Yeni işten önce `git status -sb` ve hedef dosyaların farklarına bak. Başka sohbetin değişikliklerini geri alma. Kullanıcı ayrıca istemedikçe dal, commit veya push oluşturma.
- Bu sohbetin işi oyun kodu. Kullanıcı hangi özelliği isterse onunla başla. Diğer sohbet Gorak ve Enver düellosunu üretiyor. `qa/Y10-*` altındaki klipler, sesler, ara dosyalar, üretim kayıtları ve yönetmen metinleri orada yönetiliyor. Aynı klipleri üretme, temizleme veya üzerine yazma. Kod testleri için ayrı ve yeni bir QA klasörü seç.
- Türkçe iletişim kur. Bu bir C# kalıtım ödevi. Öğrencinin sınıfta açıklayabileceği net sınıflar, doğrudan metotlar ve kısa koşullar kullan. Var olan davranışı koru. Yeni soyutlama eklemeden önce benzer özelliği bul.

## İlk beş dakika

1. [Kod yolları ve geliştirme örnekleri](KOD_HARITASI.md) ile istediğin sistemi bul.
2. [Görevler, kararlar ve açık işler](DURUM.md) içinde kodda çalışanlarla tasarımdakileri ayır.
3. [Derleme ve test](TEST.md) ile değişiklik öncesi durumu kontrol et. [Başlangıç raporu](BASLANGIC.txt) devir anındaki Git durumunu ve kaynak dosyaları gösterir.
4. İlgili sınıfı, onu çağıran ekranı ve `tests/RetroRpg.Tests/Program.cs` içindeki örneği birlikte incele. Hata varsa önce tekrar üret. Dar kapsamlı değişiklik yap, ilgili senaryoyu test et, ardından tüm testleri çalıştır.
5. Sonuçta değişen dosyaları, oyunda nasıl deneneceğini, geçen testleri ve kontrol edemediğin noktaları bildir. Tasarım belgesinin varlığı özelliğin çalıştığı anlamına gelmez.

## 21 Aralık başlangıç durumu

- .NET SDK 9.0.316, C# ve Windows Forms. Release derlemesi 0 hata, 0 uyarı. Konsol testleri **105/105**. Saz Bentleri denetimi 71 PNG üretti. İki hata günlüğü boş. Bu kontrolün kapsamı [TEST.md](TEST.md) içinde.
- Ana senaryo, dört son, yol ağı, çok düşmanlı savaş ve Suyun Altındaki Çan mevcut. Yeni evren tarihçesinin tüm bölümleri oynanabilir değil. Özellikle Y10 için oyunda bir Enver–Gorak olay zinciri bulamadım.
- Kökteki [eski DEVIR.md](../DEVIR.md), [geliştirici rehberi](../DEVELOPER_GUIDE.md) ve [kod açıklamaları](../README-CODE.md) tarihsel bağlam sağlar. Eski 95 test, sürüm 3 kayıt ve “sıradaki bölge Saz Bentleri” ifadeleri güncel kodun gerisinde. Bugün `GameSession.SaveVersion = 5`.
- Bu paket aynı diskteki klonu kullanır. Kod kopyası oluşturulmadı. Takip edilmeyen yerel dosyalar GitHub'daki yeni bir klonda bulunmayabilir.
