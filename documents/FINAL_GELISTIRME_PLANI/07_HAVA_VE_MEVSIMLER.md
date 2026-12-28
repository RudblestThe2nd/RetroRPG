# 07 • Hava durumu ve mevsimler

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](06_SILAH_USTALIGI.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Aynı yol yazın ve kışın farklı kararlar gerektirsin. Yola çıkmadan önce beklenen koşulu, kapalı kesimi ve ulaşılabilir alternatifi görmek mümkün olsun. Gerçek dünyadaki bilgisayar tarihi oyunu etkilemesin.

## Uygula

1. GameSession.Day, Hour, TotalHours, LivingWorld/WorldClock.cs, RegionalDay.Weather, RegionalLife, RoadNetwork, RoadWalk, Residents ve ilgili ekonomi kurallarını incele. Önce evrendeki takvimi ara. Mevsim süresi tanımlı değilse ayarlanabilir kısa bir oyun takvimi kullan ve varsayımı raporla. 1800 başlangıcıyla tarih anlatımını karıştırma.
2. Aynı kayıt, bölge ve zaman diliminde aynı koşulu üret. Sabit dünya tohumu veya kaydedilmiş sonuç kullan. Çizim sırasında zar atma. Bölge geçişlerinde hava titreşmesin. Uzak bölge hesaplarının performansını ölç.
3. Ova yağmuru ve çamur, dağda kar ve tipi, çölde kum fırtınası, kıyıda sis veya sert rüzgâr gibi bölgesel farklar getir. Onaylı geçişlerde donmuş su geçici yol olabilir. Serbest arazi yürüyüşü, ateşte donan lav veya kışın açılan hikâye kapısı oluşmasın.
4. 01’deki kalıcı engel ile hava engelini ayrı değerlendir. Kar eriyince yıkık köprü onarılmasın. Hareket sırasında yol kapanırsa güvenli son noktada dur ve yeni rotayı açıklayarak hesapla. Başka seçenek yoksa güvenli bekleme sun.
5. Kamp güvenliği, NPC çalışma yeri, tarım ürünü ve fiyat üzerinde sınırlı, açıklanabilir etkiler kur. Görevi mevsim yüzünden tamamen kaçırmayı önle. Haber taşıyıcısının kaydedilmiş varışını geri alma. Özgün biyom görünümü ve harita etiketlerinin okunabilirliği korunsun.

## Kabul

- Dört mevsimi, son günden ilk güne geçişi ve en az bir tam takvim döngüsünü simüle et. Tek uzun bekleme ile saatlik ilerleme aynı sonucu vermeli.
- Tipide alternatif güzergâh, çözülmekte olan buzda kayıt, kalıcı yangın alanında yağmur ve gizli kule girişini dene. Tüm zorunlu hedeflere geçerli erişim sağla.
- Aynı kayıt ve aynı kamerayla iki farklı mevsim görüntüsü al. --roads ve --regional-days ile rota ve günlük yaşamı denetle.

## Çalışma kaydı

- Durum — Tamam
- Başlangıç durumu ve mevcut kod —
  - Takvim yoktu, yalnız gün ve saat vardı. Evren belgelerinde yıllar ve adı olan kışlar geçiyor, ay ya da mevsim uzunluğu geçmiyor.
  - Hava, `GreenfordDay.Raining` içindeki yedi günlük sabit yağmur kalıbıydı ve bütün dünya için aynıydı. Yola, kampa, fiyata ve savaşa etkisi yoktu.
  - Başlangıçta derleme 0 uyarı, testler 296/296.
- Son doğrulanan adım ve değişen dosyalar —
  - Son adım: sıfırdan Release derlemesi, 317 test, 38 ekran kipi, `dist` özet karşılaştırması.
  - Yeni çekirdek: `World/WorldWeather.cs` (takvim, iklimler, hava tanımları, zayıf yollar, fiyat payı), `World/TravelPlan.cs` (`RoutePlanner`).
  - Yeni oyun dosyaları: `SeasonArt.cs` (mevsim boyaması), `WeatherArt.cs` (yağış, sis, kum, simgeler), `WeatherChecks.cs`. Yeni testler: `WeatherTests.cs`, `WeatherReport.cs`.
  - Değişen çekirdek: `RoadNetwork`, `WorldChanges`, `GameSession`, `Camp`, `Camp.Night`, `Residents`, `GreenfordDay`, `SocialNews`, `Partnerships`, `GreenfordHelp`, `LivingEconomy`, `WorldClock`, `BattleArts`, `EnemyTurns`.
  - Değişen ekranlar: harita, kamp, savaş, pazar, Yeşilgeçit, bölge yerleşimleri ve avluları.
- Alınan kararlar ve kayıt uyumluluğu —
  - **Takvim varsayımı**: mevsim 14 gün, yıl 56 gün, oyun ilkbaharın ilk günü başlar. Süre `WorldWeather.SeasonDays` içinde tek sayıdır. Bilgisayar tarihi ve yıl anlatımı kullanılmaz.
  - **Belirlilik**: hava altı saatlik dilimlerde, kaydın var olan dünya tohumundan hesaplanır ve yazılmaz. Çizimde zar yoktur. İlk gün her yer açıktır, ağır hava en çok 12 saat sürer.
  - **Bölge**: yedi iklim (ova, sazlık ve orman, kıyı, çöl, buzul, çam geçidi, kül yaylası). Maden, mor bölge ve kule havasızdır. Sınırlar sabittir.

| Hava | Yol: her 3 bölgeden | Ateş zorluğu | Savaş: uzak / yakın / kaçış | Kapattığı yol |
|---|---|---|---|---|
| Yağmur | 1’i +1 saat | +2 | −1 / 0 / 0 | |
| Sağanak (ağır) | 2’si | +4 | −2 / 0 / −1 | Tarla yolu, şelale geçidi |
| Çamur (sağanaktan sonra) | 1’i | | 0 / 0 / −1 | |
| Sis | | | −2 / 0 / +2, pusu sezme −2 | |
| Sert rüzgâr (ağır) | 1’i | +3 | −2 / 0 / 0 | Kıyı yolu |
| Kar (soğuk) | 1’i | +2 | −1 / 0 / −1 | |
| Tipi (ağır, soğuk) | 2’si | +4 | −3 / −1 / −2 | Dağ eteği, ırmak boyu |
| Kum fırtınası (ağır) | 2’si | +3 | −3 / −1 / −1 | Kervan yolu |
| Sıcak dalgası (öğle) | 1’i | | 0 / 0 / −1 | |
| Kül yağışı | 1’i | | −1 / 0 / 0 | |

  - **Yol**: altı kesim ölçülerek seçildi, hepsinin dolanması var ve hiçbirinde durak yok. Hava engeli kalıcı engelin üstüne eklenir, onu kaldırmaz.
  - **Rota kartı** nedeni, kaç saat sonra açılacağını, yoldaki havayı ve gecikmeyi yazar. Beklemek dolanmaktan kısaysa BEKLE düğmesi çıkar. Önizleme ile yürüyüş aynı saatleri harcar. Yolda kesilirse oyuncu son güvenli noktada durur, yeni rota çizilir.
  - **Buz geçidi**: belgelerde adı konmuş onaylı bir geçiş yoktu. Manastırın batısındaki kırık kemer ile Gök Taşı patikasının iki çıkmaz ucu seçildi. Kışın 3. gününden son 12 saate kadar açıktır, 34 saatlik yolu 3 saate indirir. Üstünde kamp kurulmaz. Eriyen buzdaki kayıt en yakın kıyıda açılır.
  - **Süreli görevler**: havanın yaptırdığı gecikme, dolanma ve bekleme, süren olayın bitişine eklenir (`LostToWeather`). Görev yalnız hava yüzünden kaçmaz.
  - **Kamp**: ateş her havada yakılabilir. Gecenin soğuğu uyku başlarken ölçülür, sonradan dönen hava verilen sözü değiştirmez. Ağır havada baskın ve ziyaret azalır.
  - **Sakinler**: ağır havada meydandaki kişi, programında han varsa hana gider. Tezgâhlar açık kalır. Ortak buluşmaları ve haberler asıl programa bakar, hava onları geciktirmez.
  - **Pazar**: yalnız yiyecek. Sonbaharda eken köylerde −%25 ve 3 fazla stok, kışın +%10, kuzeyde +%30. Neden, ürün açıklamasında yazar.
  - **Savaş**: hava savaş başlarken ölçülür ve iki tarafa da işler. Göz yarasıyla toplanmaz, ağır olan geçer. Hikâye savaşları ve yer altı havasızdır.
  - **Kayıt**: SaveVersion 5 kaldı. Yalnız `season:start` ve olay başına `air` bayrağı eklendi. Eski kayıt yüklendiği gün ilkbaharın ilk gününden başlar.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release --no-incremental` 0 uyarı, 0 hata. Testler 317/317 (296 eski, 21 yeni). Eski testlerden yalnız sabit saatli Yeşilgeçit yağmuru yeni havaya uyarlandı.
  - Yıl simülasyonu (`-- --weather-sim <dosya>`, 40 dünya, birer tam yıl): yolculuklar açık havaya göre ilkbaharda %9, yazın %7, sonbahar ve kışın %10 uzuyor. Ulaşılamayan yer yok, kesintisiz en uzun ağır hava 12 saat.
  - Süre: yedi bölgenin bir yılı 1,5 ms, rota planı 27 ms. Kış haritasının ilk boyaması 2,5 saniye sınırının altında, sonrası hazır görüntüden çizilir.
  - Yeni kipler: `--weather` 111, `--weather-battle` 157 görüntü. `--roads` 227 ve `--regional-days` 221 dahil öteki 36 kip de hatasız bitti. Eksik görsel ve metin taşması yok. Eski kipler ve eski testler sakin havada koşar (`WorldWeather.Still`).
  - Aynı kayıt ve kamerayla dört mevsim: `weather/01-ova-1…4.png` ve altı başka yer. Haritalar, 18 yerleşim, kamp, pazar ve savaş kareleri açılıp gözle incelendi.
  - Kanıt: `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-asama07-92e20d77` (`weather-sim.txt` ile birlikte). `dist` özetleri başta ve sonda aynı.
  - **Gerçek kayıt değişti**: 25 Aralık 04.13’teki ilk denemede `--weather` kipi henüz tanımlı değildi, program gerçek oyunu açtı. O oturumda `slot-1.json` 04.15’te sürüm 5 olarak yeniden yazıldı. Önceki kayıt `slot-1.v3-backup.json` içinde aynı özetle duruyor. Tanınmayan kip artık oyunu açmadan 2 koduyla çıkar.
- Oyunda nasıl denenir —
  1. Haritanın sağ üstünde mevsim, gün, saat ve hava yazar. Levhaların yanında o yerin hava simgesi durur.
  2. İkinci günden sonra uzak bir yer seç. Kart yoldaki havayı ve gecikmeyi gösterir.
  3. Kışın Ayazçam ırmak boyu ya da sonbaharda Kervan Enkazı–Yeşilgeçit tarla yolu kapanınca rotanın dolandığını gör, BEKLE’yi dene.
  4. Yağmurda kamp kur, ateşin zarına bak. Tipide ateşsiz uykunun yarı dinlendirdiğini gör.
  5. Siste arbaletle, sonra kılıçla savaş. Gereken zar, köşedeki etiket ve kaçış penceresi aynı havayı yazar.
  6. Sonbaharda Yeşilgeçit’ten yol azığı al, kışın Altın Liman fiyatıyla karşılaştır.
- Eksik, engel veya devam adımı —
  - Yeni görsel üretilmedi, yerel üretime gerek kalmadı. Hazır yağmur ve kar kareleri kullanıldı, sis, kum, rüzgâr ve mevsim renkleri kodla çiziliyor.
  - Hava ve yer sesleri gerçek kayıttır.
  - Yer seslerini kullanıcı dinleyip seçti. Kesim yerleri ve ses düzeyleri ölçümle ayarlandı, oyunun içinde kulakla dinlenmedi. EXE yayımı ve commit yapılmadı.
- Kullanıcı isteğiyle sonradan yapılanlar (25 Aralık) —
  - **Irk ekranı ilk adım**: sıra artık ırk, kimlik, sınıf, geçmiş. Portreler seçilen ırka göre gelir.
  - **Sebepsiz kanama**: düşmanın kanama etkisi zar dönerken çiziliyordu. Artık vuruş değince başlar. Can götürmeyen vuruş kanama ya da zehir bırakmaz (`EnemyTurns.Strike`).
  - **Pusuyu fark etme**: yol zarında doğal 20 gelince pencere açılır ve savaşta çıkacak düşmanları gösterir. KARŞI SALDIR ile ilk sıra oyuncunundur, düşman davranana kadar isabet +10, hasar +5. SESSİZCE GEÇ ile yolculuk sürer. Kip: `--ambush` (21 görüntü).
  - **Takılma**: tam ekranda harita çizimi 24 ms’den 4–6 ms’ye indi. Büyük harita menüdeyken arka planda yüklenir. Mevsim yalnız görünen kareye boyanır. Kip: `--perf` (`perf.txt`).
  - **Hava sesleri**: yağmur, sağanak, iki gök gürültüsü, sert rüzgâr, tipi, kar, kum fırtınası, sis, sıcak dalgası ve kül yağışı için 11 gerçek doğa kaydı (Freesound, CC0). Dosyalar ve kaynak listesi `assets/final-production-v6/audio/weather` içinde, toplam 8,8 MB. Dışarıda tam, savaşta %80, odada %35 duyulur. Menüde ve sinematikte susar. Ayarlardaki müzik düzeyine bağlıdır. Kip: `--sounds`.
  - **İlkbahar ve yaz**: ilkbaharda çayır tazelenir ve öbek öbek çiçek açar, yazın otlar saman rengine döner. Harita, meydanlar, avlular, kamp ve savaş arka planları aynı kuralı kullanır.
  - **Lonca, adalet ve avcı sahneleri** ile köy avluları mevsime uyar (`SeasonArt.Place`). Odalar değişmez.
  - **Mevsim geçişi**: kış haritasının ilk karesi tam ekranda 490 ms’den 35 ms’ye indi.
  - **Yer sesleri**: hava açıkken de duyulan 31 dosya. Kullanıcının seçtiği 30 gerçek kayıttan kesildi (Freesound, CC0), `assets/final-production-v6/audio/places` içinde. Kodla üretilen eski arka plan sesleri kaldırıldı.
    - Hangi yerde, hangi saatte ne duyulacağı `PlaceSounds.cs` içindedir. Horoz yalnız 6–10 arasında, kuş, demirci ve martı yalnız 6–18 arasında duyulur. Gece cırcır böceği, kurbağa ve uzak köpekler gelir. Kışın böcek ve kurbağa susar, rüzgâr kalır (kıyı ve çöl dışında).
    - Vaha Pazarı’nda ezan 18–22 arasında bir kez okunur, ardından çarşı sürer. Kervansarayda at çanlarının arasına uzaktan iki anırma karışır. Manastırda çanlar 6–22 arasında çalar.
    - Yerleşimde ve yolda tam, savaşta %60, envanterde %50, odada %35 duyulur. Handa meyhane 11–23 arasındadır, öteki saatlerde ocak duyulur.
    - Hava ve yer sesi aynı çaları kullanır: `SoundLayer.cs`.
  - Son durum: testler 319/319, 41 görüntü kipi ve ses kipi hatasız. `--weather` 147, `--weather-battle` 173 görüntü.
- Kullanıcının oynanış notları ve yapılanlar (25 Aralık) —
  1. **Karşılaşmalar çok sık, oyunu oynanmaz kılıyor.** Her tehlikeli altıgen ayrı zar attırıyor (`MapScreen.EnterPoint`), yolculuk başına sınır yok. Ölçüm: 406 rotada ortalama 13,4 zar. Altın Liman–Vaha Pazarı 12 zar, yaklaşık 5 savaş. Yerleşimlerin çevresinde (1–2 altıgen) hiç çıkmamalı. **Yapıldı:** kural `RoadEncounters.cs` içinde. Yolculuk başına en çok 2 karşılaşma, arada en az 18 oyun saati, durakların çevresinde hiç. Sayaç kayda yazılır, rotayı yeniden başlatmak yeni zar vermez.
     - 406 yolda ortalama zar 13,4 → 1,01, savaş 6,0 → 0,45. Altın Liman–Vaha Pazarı 12 → 0,76 zar. Rapor: `RetroRpg.Tests.dll --road-sim <dosya>`.
     - Savaştan sonra yolculuk aynı hedefe kendiliğinden sürer. Kamptaki gece baskınları kampın kendi kuralındadır.
  2. **Yazılar ve zarlar kendiliğinden geçmesin**, oyuncu tıklayınca ilerlesin: hikâye sayfaları (2,6 sn), harita zarı (1,6 sn), savaşta vurulan hasar. **Yapıldı:** hepsi tıklama, Enter ya da Boşluk bekler, tek basış tek adım ilerletir (`Waiting.cs`, `CombatScreen.Result.cs`). Filmi Esc ya da SAHNEYİ GEÇ atlar. Denetim: `--wait-qa`.
     - Üç düşmanlı bir turda en az dört basış gerekir. Köy sokağındaki halk konuşmaları hâlâ süreyle geçer.
  3. **Harita kullanımı**: piyon görünmüyor, oyuncu kendini bulamıyor. Kuzey ve güney düğmesi yok. Yola çıktıktan sonra durdurulamıyor (İPTAL yalnız yola çıkmadan açık). **Yapıldı:** fare kenara yaklaşınca harita dört yöne kayar, piyon parlak çizgili ve halkalı, BENİ BUL ve DUR düğmeleri var (`MapScreen.Camera.cs`). Kayma hızı gerçek fareyle denenmedi.
  4. **Müzik**: giriş ve yerleşim müzikleri değişecek. Bütün parçalar aynı tarifle üretilen 8 saniyelik döngüler. **Yapıldı:** kullanıcının seçtiği 12 gerçek parça (OpenGameArt, CC0), `assets/final-production-v6/audio/music` içinde, kaynakları `KAYNAKLAR.txt` dosyasında. Kodla üretilen müzik kaldırıldı.
     - Çöl şehirlerinin ve limanların ayrı müziği var. Kar ve dağ, karanlık yerler, ova ve orman haritada ayrı duyulur (`GameMusic.ForTown`, `ForBiome`).
     - Müzik ekran değişince baştan başlamaz, kaldığı yerden sürer. `--sounds` bunu ve bütün döngüleri gerçek çalarda denetler.
  5. **Yazı tipi** zor okunuyor. Büyük B harfi G gibi, Ç harfi Q gibi, 2 rakamı Z gibi görünüyor. **Yapıldı:** oyuna özel yazı tipi `ui/assets/fonts/KaderYollari.ttf`. Harfler `tools/KaderFont.py` içinde elle çizili, 127 karakter, bütün Türkçe harfler dahil.
  6. **Patikalar** haritaya yakışmıyor. Köprü–Un Değirmeni yolu göze batıyor, yollar resimle uyuşmuyor. **Yapıldı:** yol ağı resimdeki boyalı yollara oturtuldu (`Roads.txt`, `RoadNetwork.cs`, `WorldMapArt.cs`). Un Değirmeni’ne ana yoldan ve köyün batısından gidilir. Irmak yalnız köprü, iskele ve taş geçitten geçilir.
     - Adlı yerler arasındaki ortalama yolculuk 59,5 → 64 saat. En çok uzayan Buzul Manastırı–Güneş Taşı (43 → 79 saat). Eski kayıtta kaldırılan yoldaki oyuncu en yakın yola alınır.
  7. **Portre**: SAKAL ve SAÇ düğmeleri yalnız sıradaki hazır portreye geçiyor (`CycleFacialStyle`, `CycleHair`). Yüz, ten, saç ve sakal ayrı katman olsun. Yerel modelle ya da başka bir araçla üretilebilir. **Askıda:** denenen katmanlı portreler kullanıcıya çok kötü göründü ve oyundan çıkarıldı. Bütün ırklar yine 12 hazır portreyi kullanır, iki yanıltıcı düğmenin yerinde tek PORTRE düğmesi var.
     - Fikir olarak duruyor: yüz, ten, saç, saç rengi ve sakal ayrı seçilsin, her biri 10 çeşit olsun. Kodla kesilip birleştirilen yüzler beğenilmedi, yeniden ele alınırsa parçalar baştan bu iş için çizilmeli.
     - Denemenin kodu, parçaları ve örnek föyleri `qa/askida-portreler` klasöründe. `qa` git dışındadır.
  - Beğendikleri: MEKÂNLAR listesi, rota çizimi, handa kalıp zaman geçirme. Bunlar korunacak.
- Hata avı ve kayıt sistemi (25 Aralık, kullanıcı isteği) —
  - **Bulunan ve düzeltilen hatalar**: bozuk kayıt dosyası oyunu çökertiyordu. Fare ekranın en üstüne gidince harita kuzeye kaymıyordu. Yolda avcı çıkınca pazar müziği çalıyordu. Oyun arka plandayken harita işlemci harcıyordu. Savaş günlüğünde “ZEHİR” yanlış büyütülüyordu. Denetim kipleri oyuncunun ses ayarı dosyasına yazabiliyordu.
  - **Rastgele oynayan denetim**: `--soak <klasör-tohum>` oyunu bir dakika rastgele tıklama ve tuşlarla oynar, çökme, kilitlenen ekran ve bozuk kayıt arar.
  - **Kayıt sistemi**: beş ayrı kayıt yeri (`SaveGameService.cs`, `SaveSlotsScreen.cs`). Yeni oyun boş yere gider, yerler doluysa oyuncu seçer. DEVAM ET son oynananı açar, OYUN YÜKLE listeyi gösterir.
    - Kayıt önce ayrı dosyaya yazılır, sonra eskisinin yerine geçer. Bozulursa bir önceki (`slot-1.onceki.json`) kendiliğinden açılır.
    - Oyun açılırken en az bir saat geride bir yedek tutulur (`slot-1.yedek.json`). Silinen oyunun son hâli `slot-1.silinen.json` dosyasında kalır.
    - Ana menüye dönünce ve pencere kapanınca oyun kaydolur. Savaşın ve zarın ortasında kaydolmaz.
    - Eski tek kayıt (`slot-1.json`) birinci yer olarak aynen açılır. SaveVersion 5 kaldı. Denetim: `--saves`.
- Bağımsız denetimde özellikle bakılacaklar —
  1. Mevsim uzunluğu ve buz geçidinin yeri benim seçimim. Evrene uymuyorsa ikisi de tek yerden değişir.
  2. Uzun bir gerçek oyunda havanın sıkıcı olup olmadığı. Sayılar simülasyonla ölçüldü, elle uzun oynanış yapılmadı.
  3. Yağmurlu Yeşilgeçit artık yardım ve haber saatlerini değiştirmez, önceden değiştiriyordu.
  4. Uyumlu ekran kartı olmayan bir bilgisayarda sis ve kum katmanının akıcılığı.
- Son düzeltme oturumu, 25 Aralık 2026 —
  - Savaş çizimi bütün havalarda yaklaşık iki kat hızlandı. Yağış ve sis parçaları ölçü ve saydamlığa göre bir kez hazırlanıp saklanıyor (`PaintCache.cs`). Ölçümler [toplu raporun](RAPOR_06_10.md) 13. bölümünde.
  - Dokuz savaş arka planının alt %28’indeki koyu bant yüklerken geri alınıyor. Dosyalar değişmedi.
- Bağımsız kabul sonucu — 28 Aralık 2026. Takvim, yol süreleri, kapanan geçitler ve hava etkileri testleri geçti. Ekran sayıları --weather 148, --weather-battle 173, --roads 228, --regional-days 221. Gerçek oynanış performansı ayrıca ölçülecek. Release derlemesi hatasız ve uyarısız. 409/409 test geçti. Yerel denetim çıktıları `qa/kapanis-test` altında. Görseller örnekleme ile incelendi.

Kabulden sonra sıradaki dosya [Gizli dünya hikâyeleri ve keşifler](08_GIZLI_DUNYA_HIKAYELERI.md).
