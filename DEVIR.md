# DEVIR — Retro RPG

**27 Aralık 2026 · Etkin iş** — [Han ilanları ve yan görev anlatımı](devir/gorev-anlatimi/CLAUDE.md). Önce bu görev dosyasını ve [kaynak haritasını](devir/gorev-anlatimi/KAYNAKLAR.md) oku. Önceki işler bu tur için talimat değildir.

Devir notları 27 Aralık 2026 tarihinde güncellendi. Aşağıdaki eski işlerin teknik ayrıntılarını çalışan koddan doğrula.

Bu dosya projeye yeni başlayan biri (insan ya da yapay zekâ) için durum belgesidir. Önce bunu, sonra kökteki `DEVELOPER_GUIDE.md` dosyasını oku.

## Karakter adları

Bundan sonra oluşturulan karakterlere Türkçe ad veya soyadı verme. İsimleri karakterin halkına, bölgesine ve kültürüne uygun seç. Mevcut karakterlerin adlarını koru.

## Durum özeti

- C# / .NET 9 Windows Forms, 800 x 800 mantıksal tuval kullanan, tam ekranda açılan ve yeniden boyutlandırılabilen retro piksel RPG.
- Oynanabilir akış: ana menü → kimlik → ırk → sınıf/alt sınıf → 7 aşamalı geçmiş → 3 puanlık özellik dağıtımı → karakter özeti → 3 yuvalı hikâye seçimi → **Kader Yolları V19 · 212 kare** → Haritadan Silinen Yol → patikalı dünya haritası → Bölüm I → üç Yol Taşı → mor bölge → Göz Kulesi → scripted yenilgi → Kalpaklı Süvari → gerçek Vaelor savaşı → dört finalden biri.
- Bütün ekranlar hazır assetlerle çiziliyor. Windows Forms kontrolü kullanılmıyor; harita ekran genişliğine, diğer ekranlar 800 x 800 mantıksal alana çiziliyor.
- **Son Un Arabası** yan görevi Yeşilgeçit hanındaki MARTA İLE KONUŞ seçeneğinden başlar. Köprüde (1,-1) ikna, kaleye refakat veya değirmen (-2,2) seçilir. Kızılburç kışlası için kefalet ve Yeşilgeçit'te 2 altınlık azık teslimata göre açılır. Görev kuralları `FlourCartQuest.cs`, ara sahneler `assets/final-production-v6/story/cinematics/flour-cart` altındadır. Altı sahneyi ve araba katmanını denetlemek için `--flour-cart <çıktı-klasörü>` kullanılır.
- **Arduvaz Ocakları** için Yeşilgeçit hanında MADEN İLANI seçilir veya doğrudan (-24,-13) konumuna gidilir. Günlükte ROTAYI GÖSTER hedefe yürüyüş önerir. Son Vardiya üç yan görev ve gizli Tersine Ninni ile bağlantılıdır. Çanlar fare veya 1/2/3 tuşlarıyla çalınır. Bölge kuralları `SlateMines.cs`, ezgi `MineBells.cs`, kontroller `MineBellScreen.cs` içindedir. Görsel ve ses kontrolü için `--slate-mines <çıktı-klasörü>` çalıştırılır.
- **Kül Yaylası** için Yeşilgeçit hanında KÜL YAYLASI seçilir veya doğrudan (-7,-12) iskelesine gidilir. Son Sefer'de dört adım var. Fare, 1/2/3 veya yön tuşlarıyla yer seçilir, YOLA ÇIK veya Enter ile adım harcanır. Esc ile çıkınca iskelede ÇEVREYİ ARA seçimi kaldığın yerden sürdürür. Aynı işlem görevden sonra kurtarılanlarla konuşmayı açar. Bölgenin görevleri ve sonuçları `AshHighlands.cs`, yol seçimi `AshRoutes.cs`, harita `AshRouteScreen.cs` içindedir. Sekiz adet dört kareli sahne ve harita `assets/final-production-v6/story/cinematics/ash-highlands/` altındadır. Görsel ve ses kontrolü için `--ash-highlands <çıktı-klasörü>` çalıştırılır.
- **Buzul Manastırı** görevine Yeşilgeçit hanındaki BUZUL POSTASI ilanından veya (23,-12) konumundan girilir. İade Adresi'nde zarfı 1/2/3, alıcıyı A/S/D ile seçebilirsin. Fareyle de oynanır. Yanlış kapı mektubu tüketmez, 6 altınlık bahşişi kuzgun alır. Karakter geçmişi dördüncü mektubun göndericisini belirler. Gönderdiğin yanıta karşılık almak için manastıra dönüp ÇEVREYİ ARA seçilir. Kurallar `GlacierMonastery.cs` ve `PostDesk.cs`, ekran `PostDeskScreen.cs` içindedir. Test modu `--glacier <çıktı-klasörü>`.
- **Ayazçam Geçidi** Yeşilgeçit hanındaki AYAZÇAM ilanından veya (41,-12) konumundan başlar. Kızak sol, yukarı ve sağ oklarla, A/W/D veya fare ile yönetilir. Her hamlenin yönü ve rüzgâr birlikte uygulanır. Üç kapı yeterli, beş kapı gizli yolu açar. İlk dört kapıdaki ilerleme otomatik kaydedilir. Esc ile çıkınca geçitte ÇEVREYİ ARA ile devam edilir. Kurallar `FrostpinePass.cs` ve `SledRun.cs`, ekran `SledScreen.cs` içindedir. Test modu `--frostpine <çıktı-klasörü>`.
- **Fenerli Maden** görevine Yeşilgeçit hanındaki FENERLİ MADEN ilanından veya (-32,-6) konumundan girilir. Güneşi Kiraya Veren Adam'da altı aynayı fare veya 1–6 tuşlarıyla çevir. H tek hamlelik ipucu verir, Enter ışığı hedefe yollar. Esc ile çıkınca aynı yerde ÇEVREYİ ARA ile düzeneğe dönülür. Üç karara bağlı olarak Kristal Ana ile barış, sürgüyü açma veya savaş mümkündür. Madene dönüşte hesabı kapatmak için ÇEVREYİ ARA seçilir. Kurallar `LanternSpur.cs` ve `MirrorBoard.cs`, ekran `MirrorScreen.cs` içindedir. Altı sahne ve düzenek arka planı `lantern-spur` dizinindedir. Test modu `--lantern <çıktı-klasörü>`.
- Çanta 25 eşyalık sayfalara ayrılır. Fareyle, sol ve sağ oklarla veya Page Up / Page Down ile sayfa değişir.
- **Gizli hikâyeler (Aşama 08).** Yeni oyunda V19 açılışı tıklamayla ilerler. Görseller assets/opening-v19 altında, metinler src/RetroRpg.Core/Story/Opening.tr.json içindedir. Bunları koru. Kızılburç arşivinden sonra odalarda bulunan izler Kanıt Defteri’ne girer (odalarda DEFTER, günlükte İZLER). İki iz iple bağlanınca geçmişin sahnesi açılır. Zincir Yelhisar, Ayazçam, Kharad, Aldren Mezarlığı, saklı mağara ve Akhuş’taki okulla biter. Beş ejderhayla karşılaşılır, altıncının yalnız izleri vardır. Yan görevler: Fener Koyu’nda Üçüncü Kıtayı Kim Söyledi?, Arduvaz’da Babamın Evi. Resimler `assets/final-production-v6/echoes` içindedir.
- **İnanç (Aşama 09).** Sekiz tanrının sekiz tapınağı var. Oyuncu yaptığı bir şeyi anlatır, süreli bir kutsama alır ve söz verir. Durum karakter ekranında İNANÇ, günlükte ve kamptaki adak taşında görünür. İnanmadan da oynanır.
- **Yoldaşlar (Aşama 10).** Edda Kızılburç’tan çıkan yolda, Yurien Yeşilgeçit Hanı’nda, ikisi de arşiv bölümünden sonra. Haritada `Y` YOLDAŞLAR sayfasını açar. En çok iki kişi yürür, savaşta SEN YÖNET ya da KENDİ BİLİR seçilir.
- **Akhuş Geçidi** Yeşilgeçit hanındaki AKHUŞ GEÇİDİ ilanından veya (-33,1) konumunda başlar. Mühür Kimde? görevinde üç yolcu için İFADE, YÜK ve TARİFE sekmelerini fareyle veya 1–3 tuşlarıyla aç. Her doğru karar hesap günündeki d20 kontrolüne +2 verir. İki tanık ve köprü kesesi bir araya gelirse gizli Emeklilik Dilekçesi açılır. Esc köye geçer. NÖBETE DÖN veya haritada ÇEVREYİ ARA kaldığın dosyayı açar. Nöbet bittiğinde Akhuş Köyü hanında KÖPRÜDEN HABER dört sonuçtan birini bir kez gösterir. Kurallar `BirchFord.cs`, sekmeler `StorySceneScreen.cs` ve beş ara sahne `birch-ford` dizinindedir. Test modu `--birch <çıktı-klasörü>`.
- 13 yeni bölgeden 6'sının görevleri hazır. Sıradaki bölge Saz Bentleri. Ana hikâye için bölge görevleri isteğe bağlıdır.
- **Görseller** `assets/final-production-v6/story/cinematics` içinde. Güncel ana hikâye, final, Arduvaz ve un arabası görselleri kendi klasörlerinin `pixel` alt dizininden okunur. Eski sürümler korunur. `ash-highlands`, `glacier-monastery` ve `frostpine-pass` doğrudan kullanılır. Yeni karelerde okul sahnesini stil referansı olarak kullan. Ana hikâye ile finalde 46 kare bulunur. Bölge ara sahneleri 2×2 dizilir. Görev ve kayıt kimliklerini değiştirmen gerekmez.
- Release derlemesi 0 hata ve 0 uyarıyla tamamlandı. Prologdan finale uzanan kontrol dahil 95 test geçti.
- **Karakter Gelişimi 2.0:** savaş zaferleri XP verir; oyuncu 10. seviyeye kadar çıkar, azami canı ve sınıf gücü kapasitesi artar. 12 ana sınıfın ve 24 alt sınıfın tamamında saldırı, iyileştirme veya koruma türünde aktif sınıf gücü vardır.
- **Okunabilirlik.** Oyun tam ekranda açılır. `F11` tam ekranı, `Ctrl + / -` pencere boyutunu değiştirir. `F8` veya Ayarlar üzerinden gövde metni ve düğmeler için sade yazı tipi seçilebilir. Tercih kayıt dizinindeki `reading-mode.txt` ile saklanır. Başlıklar piksel yazıyla kalır. Metin ve gölgesi aynı tuvale çizilir. Küçültmede ve sade yazı modunda ara piksel örneklemesi kullanılır.
- **Karakter ve günlük.** `CreationLayout.cs` ortak portreyi, adım göstergesini ve başlangıç ekipmanlı önizlemeyi çizer. Kimlikten özete kadar 12 adım vardır. Puanlar geri dönüşte korunur. `JournalScreen.cs` sıradaki hedefi gösterir. Tab filtreyi değiştirir, yön tuşları görev seçer, Enter varsa rotayı açar. Pazar ve demircide önceki ve sonraki sayfaya Page Up ve Page Down ile geçilir.
- **Denge.** İlk iki seviyede mor bölge dışındaki rastgele savaşlarda grup ve seçkin düşman çıkmaz. İkili gruplar 3. seviyede, üçlüler 5. seviyede açılır. Hikâye savaşları ayrı kuralları izler. Sınıfın ana niteliği, silah eğitimi ve teknik bonusları `PlayerCharacter.cs` içinde hesaplanır. Sıradan ganimet şansı %40, seçkin ganimet şansı %65. Son düşman kaçsa da yenilenler arasından en yüksek azami cana sahip düşman için tek ganimet zarı atılır.
- **Tekrar kontrol.** Oyun `--screenshots`, `--screenshots-720`, `--screenshots-reading` ve `--creation-qa` seçeneklerinden biri ve ardından bir çıktı klasörüyle çalıştırılabilir. Son seçenek 11 ırkı, 24 alt sınıfı ve 42 geçmiş seçeneğini iki yazı tipinde gösterir. `text-overflow.log` ve `missing.log` kontrol edilir. Test uygulamasında `--balance qa/balance.csv` aynı başlangıç koşullarında her alt sınıf ve iki düşman kademesi için 1.000'er normal saldırı simülasyonu çalıştırır. Büyüler, özel hamleler, durum etkileri ve iksirler bu ölçümün dışındadır.
- **Savaş geri bildirimi:** d20 yuvarlanmasından sonra modal kapanır; saldıran karakter hedefe hamle yapar. Darbe anında kısa ekran sarsıntısı, kesme/kritik parlaması, parçacıklar ve yükselen `ISKA / BLOK / -CAN / KRİTİK` yazısı oynar. Zar, savurma, isabet, kritik, ıskalama, blok, iyileştirme ve zafer için ayrı retro sesler vardır. Düşman saldırıları da aynı zamanlanmış akışı kullanır; savaş sesi AYARLAR'dan kapatılabilir.
- **Durum etkileri:** `StatusEffect` ailesinde zehir, kanama, yanma, sersemleme, donma, zırh kırma, kutsama ve lanet vardır. Tur hasarı, tur atlama ve saldırı/savunma değiştiricileri ortak `StatusEffectCollection` üzerinden ilerler. Panzehir zehri temizler; durumlar savaş bitince sıfırlanır.
- **Düşman davranışları:** normal düşmanlar saldırgan, korkak, muhafız, avcı veya büyücü davranışından birini kullanır. Niyet savaş HUD'ında görünür; davranış düşmanın canına, turuna, biyomuna ve oyuncunun durumuna göre saldırı, korunma, kaçış veya durum büyüsü seçer.
- **Silah teknikleri:** hançer 19–20 kritik, kılıç kanama, çekiç zırh kırma, ağır silah güçlü ama daha az isabetli darbe, menzilli silah daha isabetli ama düşük hasarlı atış kullanır. Teknik saldırı seçiminde gösterilir.
- **Ganimet ve nadirlik:** zaferden sonra sıradan, sıra dışı, nadir, destansı veya efsanevi eşya üretilebilir. Nadirlik envanter/mağaza renklerine, fiyat ve geliştirme bonusuna yansır; ganimet zafer penceresinde gösterilir ve autosave'e yazılır.
- **Müzik ve ortam sesi:** menü, 10 biyom, savaş, yerleşim, han, kamp, hikâye ve ölüm için 12 gerçek parça çalar (`assets/final-production-v6/audio/music`). Bölge, yerleşim, han ve kamp için ikinci katman gerçek ses kayıtlarıdır, saate ve mevsime göre değişir. Müzik+ortam ve efekt sesleri AYARLAR'dan ayrı ayrı %100/%75/%50/%25/%0 seviyelerinde değişir.
- Pencere başlığı `Retro RPG`; ana menüdeki merkez ve flama göz logolarının tamamı kaldırıldı.
- `world-map-continent.png` üzerinde `RoadNetwork` çift yönlü yol ağını kullanır. Patikaya tıklandığında piyon en kısa yoldan hemen yürür. Yer adı, günlük veya Shift ile seçilen patika rotayı önizler. Enter onaylar. H etiketleri açıp kapatır. Göz Kulesi etiketsizdir. `RoadWalk` geçen süreyle ilerler, `RoadKey` kayıt noktasını korur.
- İki düz bariyer kaldırıldı. Engeller mor bölge sınırı, dağ kayalıkları, lav gölleri, bataklık çukurları, çöl kanyonları, buz uçurumları ve mağara çökmeleri biçiminde düzensiz kümelerdir. Mor bölgenin tek girişi `(-5,-3)` güney kapısıdır (`(-3,-4)` editör engelidir); kapı üç Yol Taşı tamamlanınca açılır. Keşiş/halat köprü kısa dağ geçidini; maden asansörü yeraltı kısayolunu açar.
- **Git:** Depo kökü `game_design`, uzak depo `https://github.com/RudblestThe2nd/RetroRPG` (`main`). Word belgeleri, `qa/`, `handoff/`, `prompts/`, `dist/` ve derleme çıktıları `.gitignore` ile dışarıda; diskte durur ama repoya girmez. Üst klasördeki (`Documents\pc`) eski boş depo bu projeyi takip etmez.

## 1 Kasım — Ana hikâye koda bağlandı

- **Çekirdek (`src\RetroRpg.Core\Story\`):** `StoryEvent` → `DialogueStoryEvent` / `SkillCheckStoryEvent` / `CombatStoryEvent` / `ScriptedDefeatStoryEvent` / `EndingStoryEvent`; `Quest` → `MainQuest` / `WaystoneQuest` / `SideQuest`; `StoryConsequence` → `FlagConsequence` / `ItemConsequence` / `ReputationConsequence` / `RouteConsequence` / `EndingConsequence` (+ `QuestConsequence`, `CostConsequence`). Bütün olay ve görevler `StoryCatalog.cs` içinde sabit kimliklerle; tetik ve zincir seçimi `StoryDirector.cs`; finaller `EndingRules.cs`; manifest okuyucu `CinematicLibrary.cs`; durum `StoryProgress.cs`.
- **Tetikler:** `Start` (prolog), `Arrive` (rota o hexte biterse veya ÇEVREYİ ARA), `Pass` (geçerken, mor bölge ve kule), `Search` (kervan enkazı), `Inn` (Yeşilgeçit hanı, `TANIKLARI DİNLE`), `Chain` (önceki olayın ardından). Yarım kalan zincir `StoryProgress.ActiveNodeId` ile kayda yazılır; autosave'den yükleyince aynı düğümden sürer.
- **Koordinatlar:** Yeşilgeçit `(0,0)`, kervan enkazı `(1,0)`, Kızılburç `(2,-1)`, Kök Taşı `(-4,-1)`, Gök Taşı `(4,-3)`, Güneş Taşı `(3,3)`, mor kapı `(-5,-3)`, devriye `(-5,-4)`, köprü/anı/Piskopos `(-4,-5)`, Göz Kulesi `(-3,-5)`.
- **Mor bölge:** Eski kodda mor bölgeye üç yerden girilebiliyordu. Artık editör engelleri (8 hex, test sabit) dışındaki bütün mor hexler `HexTile.IsSealed` ile mühürlü. Üç taş tamamlanınca `HexMap.OpenPurpleGate()` yalnız `(-5,-3) → (-5,-4) → (-4,-5)` yolunu açar; diğer mor sınırlar kapalı kalır, kapı yolunda rastgele savaş yoktur.
- **Kayıt sürüm 5:** `GameSaveData.Story`, seviye/XP/sınıf gücü yanında eşya nadirliği, silah geliştirme bonusu ve tüketilebilir durum temizleme kimliğini kaydeder. Sürüm 1/2/3/4 kayıtlar güvenli varsayılanlarla açılır. Eski sürüm dosyasının üzerine ilk kez yazılmadan önce `slot-1.v{N}-backup.json` yedeği alınır; eski dosya içeriği hiç değiştirilmez.
- **Ekranlar:** `StorySceneScreen` (PNG kare oynatıcı, metin kutusu, seçenek, d20, sonuç; tıklama/Enter sonraki kare), `EndingScreen` (Vaelor'un kaderi → dört final → epilog), gerçek görevleri gösteren `JournalScreen`. `CombatScreen` hikâye savaşlarını `CombatStoryEvent` ile oynatır; ilk Vaelor savaşında oyuncu ilk eylemi yapar, sonra `Kaderin Hükmü` modalı açılır ve ölüm ekranı açılmaz.
- **Gök Taşı savaş dalı:** `Muhafızla savaş` seçimi uyanış karelerini oynatmaz (`StoryChoice.PlaysAfterFrames = false`). Uyanış yalnız muhafız yenilince `sky-waystone-seized` olayında oynar; kaçışta oynamaz ve taş seçenekleri yeniden açılır.
- **Paylaştırma finali:** Yüksek güven yalnız `EndingRules.TrustRegions` içindeki taş bölgelerinde sayılır (`swamp`, `mountain`, `desert`). Yeşilgeçit ve mülteci güveni tutulur ama bölge sayılmaz.
- **Kaderbozan Zırhı:** `Core\Items\LegendaryArmor.cs`, `Armor` alt sınıfı, yeni `EquipmentSlot.StoryLayer` yuvası (göğüs zırhı yerinde kalır), +1 AC, Kaderin Hükmü'nü kırar, bir kez ölümcül darbeyi 1 CAN'da durdurur, satılamaz.
- **Final hikâye görselleri:** Kaderbozan artık envanterde kendine ait ikonu kullanır (`items\item-pack-01\icons\armor\25-fatebreaker-armor-v1.png`); güney/idle ekipman katmanı da gelecek katman birleştiricisi için hazırdır. Mevcut çalışma zamanı karakter çizicisi henüz giyilebilir katmanları ana gövdeye birleştirmez. Vaelor için iki ayrı final sprite çifti vardır: ilk karşılaşmadaki iki kollu Baş Haritacı formu ile gerçek final savaşındaki çok kollu Kader Gözü formu (`characters\story-boss-sprites-v1`). Göz Piskoposu kendi `eye-bishop` sprite'ını kullanır. Kule arşivi/hapishanesi/kapısı için mevcut v1/v5 sahneleri kullanılmaya devam eder.
- **Ekran görüntüsü modu** artık kendi kayıt klasörünü kullanır (`<çıktı>\qa-saves`); oyuncunun gerçek kaydına yazmaz. `text-overflow.log` iki yazı boyutuna da sığmayan metinleri listeler.

## 31 Ekim tamamlanma güncellemesi

- Final Production V5 tamamlandı: 42 anlamlı geçmiş ikonu, 7 runtime ekranı, 6 modal, 11 yerleşim/iç mekân ve 50 savaş dışı encounter sahnesi.
- Karakter oluşturma sonunda üç özellik puanı dağıtılır, karakter özeti görülür; haritaya doğrudan atlanmaz.
- Harita menüsünden envanter, karakter kaydı, günlük ve kamp açılır. `ÇEVREYİ ARA` mevcut hexte yerleşim bulursa giriş onayı, aksi hâlde biyoma uygun savaş dışı encounter açar.
- Köy, kasaba ve kale `WorldLocation` tabanından; keşif, gezgin ve tehlike encounterları `WorldEncounter` tabanından türetilmiştir. Bu yapı ödevin kalıtım hedefini görünür ve okunabilir tutar.
- Savaşta saldırı türü seçilmeden önce isabet bonusu ve hasar aralığı görünür. D20 ara kareleri `?` ile maskelenir; ekrandaki ve uygulanan ham değer aynı nesneden gelir. Kaçış Dayanıklılık d20 kontrolü, yorgunluk hasarı ve başarısızlıkta serbest saldırı kullanır. Sprite üstü can barları kaldırılmıştır.
- Göz Kulesi hexinde encounter zarı yoktur. Ana hikâyede kuleye girişi hikâye olayları yönetir; mor kapı açılınca kule rastgele savaştan temizlenir. Haritada düşman/tehlike görünmez.
- Yenilgi gerçek ölüm ekranına gider; `AUTOSAVE YÜKLE` son otomatik kaydı geri açar. Rota bitimi, savaş/encounter ve yerleşim işlemleri autosave üretir.
- Bütün 50 savaş dışı encounter iki seçenek taşır. Seçeneklerin statı, zorluğu, başarı ödülü ve başarısızlık cezası ayrıdır; tam liste `documents\RANDOM_ENCOUNTERS.md` içindedir.
- Pazar ve demirci satın alma/satma sekmeleri açar. Kuşanılmış eşya satılırken otomatik çıkarılır; görev/kimlik eşyaları satılmaz. Envanterde `KUŞAN/ÇIKAR` geçişi vardır.
- Hana girmek ücretsizdir; ücret yalnız oyuncu dinlenmeyi seçince alınır. Han söylentileri hikâye encounterları için kanca bırakır. Kışla ve savaş odası muhafızlıdır; İkna, Güç/Gözdağı veya uygun geçmiş kimliği gerekir.
- Başlangıç ekipmanı sınıf + geçmiş + hikâye seçimine göre kurulur. Kamp yemeği altın değil gerçek malzeme tüketir.
- Gereksiz tam-vücut gösterimleri karakter oluşturma/özellik/özet/envanterden kaldırıldı. Saç ve sakal/yüz detayı varyantları aktiftir; savaş sprite'ı daha sert pikselleştirilir.
- Ortak merkezleme rutini ve ekran bazlı koordinatlar yenilendi; özellik, özet, envanter, karakter, günlük, POI, encounter ve mağaza metinleri 800 x 800 QA ile düzeltildi.
- Güncel görsel dosya listesi `asset-files-v5.csv`; V5 manifesti `assets\final-production-v5\manifest.csv`; düzensiz engelleri ve mor bölgenin tek girişini içeren son QA renderları `qa\screenshots-organic-final-v9\`. Araştırma ve kararlar `documents\MECHANICS_RESEARCH.md` içindedir.

## Dosya konumları

| Ne | Nerede |
|---|---|
| Proje kökü (asset kökü) | `C:\Users\VECTUS\Documents\pc\game_design\RetroRPG` |
| Çözüm | `RetroRpg.sln` |
| Rehber belgesi (hedef) | `documents\word\Retro_RPG_Mega_Prompt_Asset_Rehberi_v9.docx` (önceki sürümler silinmedi) |
| Kod notları | `README-CODE.md` |
| Tam geliştirici rehberi | `DEVELOPER_GUIDE.md` |
| Asset envanteri | `ASSET_INVENTORY.md`, `asset-files-v1.csv`, `VISUAL_PRODUCTION_PROGRESS.md` |
| Yayınlanmış exe | `dist\RetroRpg.Game.exe` |
| Masaüstü kısayolu | `C:\Users\VECTUS\Desktop\Göz Kulesi (Retro RPG).lnk` → `dist\RetroRpg.Game.exe` |
| Kayıt dosyası | `%LocalAppData%\RetroRpg\Saves\slot-1.json` … `slot-5.json`. `.onceki` bir önceki kayıt, `.yedek` eski hâl, `.silinen` son silinen |
| Eksik asset logu | `%LocalAppData%\RetroRpg\missing-assets.log` |
| İçerik verisi | `Content\definitions\game-data-v1.json` (ırk, sınıf, alt sınıf, geçmiş, biyom adları, eşya) |
| Düşman verisi | `Content\definitions\enemies-v1.json` (120 düşman, Türkçe ad, tier, sınıf) |
| Merkezi asset kataloğu | `Content\manifests\asset-catalog-v1.json` |
| İçerik şeması | `Content\schemas\game-data-v1.schema.json` |

## Çalıştırma

`game_design` klasöründe:

```powershell
dotnet build RetroRpg.sln
dotnet run --project tests/RetroRpg.Tests
dotnet run --project src/RetroRpg.Game
```

Exe'yi yeniden üretmek için:

```powershell
dotnet publish src/RetroRpg.Game/RetroRpg.Game.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -o dist
```

Ekran görüntüsü modu, ekranları tıklamadan kontrol etmek için. Pencere ve tam ekran görünümlerini PNG olarak kaydeder:

```powershell
dist\RetroRpg.Game.exe --screenshots C:\bir\klasor
```

Çıktı 91 PNG'dir: eski ekranlar (ana menü/ayarlar/tam ekran, karakter oluşturma, özellik, özet, hikâye seçimi, harita, envanter, karakter, günlük, kamp, encounter, kasaba, mağaza, han, muhafız, savaş, zar, darbe geri bildirimi, durum/niyet, nadir ganimet, ölüm) ve `22-` ile `42-` arası ana hikâye: prolog (anlatım, seçim, zar, sonuç), han tanığı, kervan enkazı, Kızılburç arşivi, görev günlüğü, üç Yol Taşı, zirve muhafızı savaşı, Kırık Arşiv, mor kapı, mor bölge olayları, Göz Piskoposu, kule katları, ilk Vaelor savaşı ve Kaderin Hükmü, kuleden düşüş, Süvari, Kaderbozan envanteri, zırhlı dönüş, Vaelor ikinci form ve final savaşı, final kararı ve dört epilog. Ana menü ile batı ve doğu haritalarının tam ekran örnekleri monitör çözünürlüğündedir.

**Exe neden yerinden taşınmamalı:** Exe `game_design` klasörünün içinde durmalı. Açılırken üst klasörlerde `assets` ve `characters` klasörlerini arar. Başka yerde çalışacaksa `RETRO_RPG_ASSET_ROOT` ortam değişkeni proje kökünü göstermeli. Exe .NET 9 runtime ister.

## Kod yapısı

### `src\RetroRpg.Core` — oyun kuralları (ekrandan bağımsız)

**`Entities\GameEntity.cs`** — Her şeyin atası. `Id` ve `Name` burada.

**`Characters\`**
- `PlayerCharacter.cs` — `GameEntity` ve `ICombatant`'tan türüyor. Irk, sınıf, geçmiş, stat, envanter ve ekipman tutuyor. `DefenseBonus`, "Savun" seçildiğinde bir tur için AC'ye eklenen değer.
- Karakter, ırk, sınıf, alt sınıf, geçmiş ve NPC dosyalarının tamamı yeni başlayanların kolay bulabilmesi için doğrudan bu klasördedir. Hepsi `RetroRpg.Core.Characters` namespace'ini kullanır; alt klasör yoktur.
- `Npc.cs`, `FriendlyNpc.cs`, `EnemyNpc.cs`, `BiomeEnemyNpc.cs`, `MiniBossNpc.cs`, `MainBossNpc.cs` — NPC kalıtım zinciri.
- `EnemyCatalog.cs` — `enemies-v1.json` dosyasını okuyor. Hangi hexte hangi düşmanın çıkacağını seçiyor; aynı hexte hep aynı düşman çıkıyor ve güç merkezden uzaklaştıkça artıyor. Düşmanın sprite ve token yollarını veriyor, tier'a göre can, AC ve hasar değeri olan düşman üretiyor.
- Karakter sınıfı kalıtımı:
  - Soyut `CharacterClass` taban sınıf.
  - Her ana sınıf ayrı bir dosyada. Örneğin `FighterClass.cs` içinde iki alt sınıfı (`ChampionClass` ve `BattleMasterClass`) da duruyor.
  - `ClassCatalog` 12 ana sınıfı ve 24 alt sınıfı tutuyor.
- `CharacterRace.cs` — 11 ırk ve `RaceCatalog`.
- `CharacterBackground.cs` — köken, aile, çocukluk, eğitim, meslek, dönüm noktası ve amaç olmak üzere 7 aşama; her aşamada 6 seçenek. Seçimler stat ve başlangıç altınını etkiler. `CompositeBackground`, seçilen yolu tek nesnede ve tek kayıt kimliğinde birleştirir; eski 6 geçmiş kaydı açılmaya devam eder.

**`Combat\`**
- `ICombatant` — oyuncu ve düşman bunun üzerinden savaşıyor.
- `CombatService` — saldırı ve inisiyatif zarlarını atıyor, savaş günlüğünü tutuyor.
- `DiceRoller` (gerçek zar) ve `FixedDiceRoller` (testlerde sabit sonuç).
- `DiceRoll → D20Roll → AttackRoll / InitiativeRoll`
- `StatusEffect → DamageStatusEffect / ControlStatusEffect / StatStatusEffect`; sekiz somut etki `StatusEffect.cs` içindedir.
- `EnemyBehavior → AggressiveBehavior / CowardlyBehavior / GuardianBehavior / PredatorBehavior / CasterBehavior`; seçim ve katalog `EnemyBehavior.cs` içindedir.

**`World\`**
- `HexMap.CreateDemoMap()` — dünya görselinin küçük hücre ölçeğine göre 81 sütun x 32 satırdan oluşan 2592 hexlik harita; biyom merkezleri resimdeki bölgelerle hizalıdır. `IsDangerous`, `HasQuest` ve `IsLocked` burada belirlenir. Harita `RevealAll()` ile tamamen açık başlar.
- `RoadNetwork.FindPath()` Dijkstra ile açık yolları uzunluklarına göre karşılaştırır. `HexMap.FindPath()` eski hücre testleri için korunur.
- `HexTile.Reveal()` eski kayıt uyumluluğu için duruyor; çalışma zamanı haritasında fog of war çizilmiyor.
- `WorldEncounter` → `DiscoveryEncounter` / `TravelerEncounter` / `HazardEncounter`; katalogda 50 savaş dışı encounter bulunur.
- `WorldLocation` → `VillageLocation` / `TownLocation` / `CastleLocation`; hizmetler han, pazar, demirci, şifacı, tapınak, kışla, savaş odası ve zindandır.
- `AccessApproach` → `PersuasionApproach` / `IntimidationApproach` / `CredentialApproach`; muhafız erişimi bu basit kalıtım ailesiyle çözülür.

**`Game\GameSession.cs`**
- Hareketi yönetiyor ve oturumu kayda çeviriyor.
- `PortraitIndex` (seçilen portre) ve `ClearDanger` (temizlenen hex) bilgileri kayıttaki `Flags` sözlüğünde tutuluyor.

**`Story\`** — ana hikâye; ayrıntı yukarıdaki 1 Kasım bölümünde.

**`Persistence\`**
- Kayıt modeli sürüm 5 (hikâye ilerlemesi, seviye, XP, sınıf gücü, eşya nadirliği ve geliştirme bonusu); sürüm 1/2/3/4 açılır.
- `ItemSaveMapper` envanteri ve takılı eşyayı kayda yazıyor.
- Eşya bilgisi olmayan sürüm 1 kayıtlar yüklenince karakter başlangıç eşyalarını alıyor.

**`Items\`**
- `Item → Weapon / Armor / Consumable / QuestItem`
- `WeaponTechnique` ve alt türleri silah kimliğini özel isabet/hasar/kritik/durum kuralına bağlar.
- `LootGenerator` beş nadirlikte deterministik test edilebilen savaş ganimeti üretir.
- `StartingKitPackage` → savaşçı/uzman/büyücü paketleri. `ItemCatalog.GiveStartingKit` sınıf, geçmiş ve hikâye seçimini birleştiriyor.

**`Rendering\`**
- `CharacterAtlasRuntime` — `characters\runtime-v1` manifestleri.
- `HexTilesetCatalog` — tileset manifestlerinden biyom karosunu seçiyor.
- `EquipmentAnchorCatalog` — ekipman ankrajları.

### `src\RetroRpg.Game` — ekranlar

| Dosya | Ne yapar |
|---|---|
| `MainGameForm.cs` | 800 x 800 mantıksal tuval; büyük/yeniden boyutlandırılabilir pencere; ekran değiştirme; `Ctrl + / -` ölçek ve `F11` tam ekran geçişi. Kare oyun alanı oranı bozulmadan büyür ve boşluklarda ortalanır. |
| `Program.cs` | Giriş noktası; `--screenshots` modu. |
| `UiImages.cs` | Görsel önbelleği. Eksik dosyayı loglar ve ekranda gösterir. Şeffaf kenardaki kırıntıları kırpar. İmleci oluşturur. |
| `PixelButton.cs` | Çizilen düğme: normal, hover, pressed ve disabled durumları. Ana menüde Final Production V4 ahşap-kırmızı setini kullanır. |
| `UiTheme.cs` | Bütün çalışma zamanı metinlerini `ui\assets\fonts\KaderYollari.ttf` ile çizer. Yazı tipi oyuna özeldir, harf çizimleri `tools/KaderFont.py` içindedir. Renkler ve dokuz parçalı panel yardımcıları da buradadır. |
| `CharacterArt.cs` | Oyuncu portresi, token ve runtime animasyon karesi yolları. |
| `Screens\GameScreen.cs` | Bütün ekranların tabanı; fare ve düğme durumu, modal pencere desteği. |
| `Screens\MainMenuScreen.cs` | Ana menü. |
| `CombatAudio.cs` | Zar, savurma, isabet, kritik, ıskalama, blok, iyileştirme ve zafer için bellekte üretilen kısa retro sesler. Ses aygıtı yoksa savaş kesilmez. |
| `GameMusic.cs` | Ekrana, bölgeye ve şehre uyan müzik parçasını çalar. Parça kaldığı yerden sürer. |
| `GameAmbience.cs` | Yerin gerçek ses kaydını müzikten bağımsız ikinci kanalda çalar. Kaydı `PlaceSounds.cs` seçer, döngüyü `SoundLayer.cs` kurar. |
| `Screens\SettingsScreen.cs` | Pencere boyutu, tam ekran, müzik ve efekt ses seviyelerini gösterir. |
| `Screens\CharacterCreationScreen.cs` | Kimlik → saç/sakal-yüz detayı → ırk → sınıf → 7 aşamalı geçmiş. Ana menüyle aynı V4 ahşap, demir, altın ve kırmızı kumaş çerçevesini kullanır; ayrıntı panellerinde portre gösterir. |
| `Screens\MapScreen.cs` | Tek parça dünya görseli üstünde görünmez/toggle edilebilir 180 küçük hex; rota ve smoothstep yürüyüş; envanter/karakter/günlük/kamp/çevre araştırma. Düşman ve tehlike işareti çizmez. |
| `Screens\CombatScreen.cs` | Önceden görünen isabet/hasar ve silah tekniği, maskeli d20, durumlar, düşman niyeti/davranışı, nadir ganimet, zamanlanmış saldırı hamlesi, darbe sarsıntısı/parçacığı/hasar yazısı, savaş envanteri, savunma ve Dayanıklılık kontrollü kaçış. Oyuncu ve düşman sprite'ının üstünde can barı yoktur; can HUD/sıra incelemesindedir. |
| `Screens\EncounterScreen.cs` | 50 savaş dışı encounterı oynatır; her olayda iki stat/zorluk seçeneği, ayrı ödül/ceza, d20 animasyonu ve autosave vardır. |
| `Screens\LocationScreen.cs` | Köy/kasaba/kale ve hizmet sahneleri; han, mağaza, iyileştirme ve muhafızlı alanlara yönlendirme. `InnScreen`, `ShopScreen` ve `GuardDialogueScreen` ayrı sorumluluk taşır. |
| `Screens\ShopScreen.cs` | Pazar ve demirci ürünlerini fiyat, ikon ve açıklamayla gösterir; satın alınanı envantere ekler. |
| `Screens\InventoryScreen.cs` / `CharacterRecordScreen.cs` / `JournalScreen.cs` / `CampScreen.cs` | Haritadan açılan çalışan RPG menüleri. |
| `Screens\AttributeAllocationScreen.cs` / `CharacterSummaryScreen.cs` / `StorySelectionScreen.cs` | Karakter oluşturma kapanış adımları. |
| `Screens\EvidenceScreen.cs` / `EchoScreen.cs` / `PeaksScreen.cs` | Kanıt Defteri panosu, geçmişin sahneleri ve mezarlıktaki kroki bulmacası. |
| `Screens\DeathScreen.cs` | Ölüm, autosave yükleme, ana menü ve çıkış. |

### Diğer projeler

- **`tests\RetroRpg.Tests\Program.cs`:** 68 test. Ana hikâyenin uçtan uca akışına ek olarak XP/seviye, 24 alt sınıf gücü, sekiz durum etkisi, silah teknikleri, düşman davranışları, nadir ganimet, kayıt sürümü 5 ve eski kayıt göçü doğrulanır.
- **`tools\RetroRpg.AtlasTool`:** 22 karakter atlasını `characters\runtime-v1` altında 256 x 256 karelere bölen araç.

## Ekran ↔ asset eşleşmesi

| Ekran | Kullanılan assetler |
|---|---|
| Ana menü | `assets\final-production-v4\ui\screens\runtime-800\main-menu-background-wood-red-v1.png`, `assets\final-production-v4\ui\controls\buttons\large\button-large_{state}.png`, imleç `ui\assets\cursors\cursor-default_f00.png`. Merkezde ve flamalarda göz logosu kullanılmaz. |
| Karakter oluşturma | `assets\final-production-v4\ui\screens\runtime-800\character-creation-wood-red-v1.png`; portreler `characters\face-variants-v1\{ırk}\portraits\{beden}\`; ikonlar `ui\assets\icons\races\`, `ui\assets\icons\classes\`, `assets\final-production-v1\ui\icons\background\`; sprite `characters\runtime-v1\` |
| Hex harita | 2D parşömen dünya zemini `maps\hex\world-map-continent.png`; seçim, rota, görev ve isteğe bağlı hex çizgileri çalışma zamanında ayrı katman; oyuncu tokenı `characters\map-tokens-v1\tokens\players\`; encounter zarı `assets\final-production-v2\combat\dice\d20-roll-v1\`; çerçeve `ui\assets\frames\tooltips\tooltip-black-gold-small.png`; düğmeler `ui\assets\controls\buttons\medium\`. Düşman ve tehlike tokenı haritada çizilmez. |
| Savaş | çerçeve `assets\final-production-v2\ui\screens\runtime-800\combat-screen-simple-d20-v1.png`; orman sahnesi `assets\final-production-v4\scenes\combat-backgrounds\forest-combat-background-pixel-v2.png`, diğer biyomlar `assets\final-production-v1\scenes\combat-backgrounds\{biyom}-combat-background-v1.png`; düşman `characters\biome-enemies-v1\{biyom}\sprites\{id}\` (kurt v2, diğerleri v1); zar `assets\final-production-v2\combat\dice\`; ölüm efekti `assets\final-production-v2\effects\combat-reactions\enemy-death-dissolve-v1\`; sonuç penceresi `ui\assets\frames\panels\panel-purple-header.png` |

### Henüz oyunda kullanılmayan asset klasörleri

- `ui\mockups\screens\runtime-800\`: envanter, karakter, günlük ve kamp ekranları. Savaş ekranının ilk sürümü de burada ama savaşta v2 kullanılıyor.
- `assets\final-production-v1\ui\screens\runtime-800\`: dükkân, ganimet, crafting, büyü kitabı, kayıt/yükleme, duraklatma, ölüm, zafer ve yardım ekranları. Tam ekran ayarı çalışan kodla bağlandı; hazır ayarlar mockup'ı kullanılmıyor.
- **Karakterler:** `characters\boss-sprites-v1`, `characters\npc-sprites-v1`, `characters\class-outfits-v1`, `characters\class-animation-layers-v1`.
- **Eşyalar:** `items\item-pack-01`, `items\item-pack-02` (eşya ikonları).
- **Ekipman ve efekt:** `assets\final-production-v1\equipment` ve `assets\final-production-v2\equipment\weapons-extended` (karakter üstüne silah katmanı), `assets\final-production-v1\effects`.
- **Sahne ve harita:** `assets\final-production-v1\scenes\` (rota, iç mekân, kamp, hava durumu); `tilesets\transitions-v1` (biyom geçişleri) ve tilesetlerin `connections` / `poi` karoları. Eski `maps\hex\world-map-hex-2d-v1.png` ile izometrik dünya haritası artık çalışma zamanı zemini değildir; güncel zemin Final Production V4 içindeki parşömen haritasıdır.
- **Encounter:** `assets\final-production-v3\scenes\encounters\kalpakli-suvari-encounter-v1.png`.
- **Final Production V4:** Ortaçağ ahşap panolu ana menü, aynı görsel dilde karakter oluşturma çerçevesi ve ahşap-kırmızı dört durumlu ana menü düğmeleri.
- **Piksel-art savaş yenilemesi:** Orman savaş arka planı ile kurdun bekleme/saldırı kareleri gerçek blok piksel kümeleriyle v2 olarak üretildi. Oyun çiziminde tüm küçültmeler nearest-neighbor kullanır; eski karakter kareleri savaşta renk paleti ve piksel ızgarası bakımından normalize edilir.

## Belgeden bilinçli sapmalar

- **`Name`:** Belge onu `Npc`'ye koyuyor, kodda `GameEntity`'de duruyor. Eşyalar ve dünya nesneleri de ad kullanıyor.
- **`RewardGold`:** Belge onu yalnız `MiniBossNpc`'ye koyuyor, kodda `EnemyNpc`'de. Bütün düşmanlar altın veriyor.
- **Karakter oluşturma çerçevesi:** Yeni V4 görselinde yazı gömülü değildir. Başlıklar, seçenekler ve ayrıntılar çalışma zamanında Türkçe piksel fontuyla çizilir.
- **Savaştaki BİTİR düğmesi:** Kaçış onayı açar; düşman bir serbest saldırı yaptıktan sonra hayattaysa oyuncu haritaya döner. Eski BÜYÜ alanı artık sınıfa göre değişen `SINIF GÜCÜ` penceresini açar.
- **Yenilgi:** Can sıfıra indiğinde ölüm ekranı açılır; otomatik iyileştirme yapılmaz.

## Bilinçli kapsam sınırı

1. Ana hikâye prologdan dört finale kadar oynanabilir. Hikâye II ve III yuvaları kilitlidir. Kaderbozan savaşta oyuncunun etkin pozuna giydirilir. Kaçınma çizimleri `characters/combat-poses-v1` içindedir. Yaralı eylemde gövde ve silah eli birlikte eğilir. İsabetten sonra hasar zarının yüzü savaş hesabındaki ham atıştan gelir. `--battle-art <klasör>` ve `--dice-qa <klasör>` bu akışları denetler.
2. Tam D&D büyü listesi yoktur. Bunun yerine ödev için daha okunabilir olan üç alt türden oluşan sade `ClassPower` sistemi kullanılır.
3. Yerelleştirme/string tablosu zorunlu oynanış eksiği değildir; çalışma zamanı metinleri Türkçedir.
4. Kod, görsel ve test tarafında bilinen kritik eksik yoktur.

Savaş çantası tüketilebilir eşyaları 16'lı sayfalarla gösterir. Seçim ve vazgeçme ücretsizdir. Kullanım, şifa ve savunma eylemlerinin etkisi animasyonun dördüncü adımında uygulanır. `--support-actions <klasör>` boş ve dolu çantayı, panzehri, destek güçlerini, büyü ve işaretli atış akışlarını gerçek savaş ekranında sınar.

## Tuzaklar

- **Ekran koordinatları elle ölçüldü.** Savaş ekranında görselin üstüne yazılan değerlerin yerleri (`CombatScreen.cs` içindeki dikdörtgenler) ve karakter oluşturmadaki yuva ve düğme yerleri (`CharacterCreationScreen.Option` / `Slot`) görsellerden ölçüldü. Görsel değişirse bunlar da güncellenmeli.
- **Bazı UI görsellerinde kırıntı var.** Şeffaf kenarlarda komşu parçalardan kalan kırıntılar bulunuyor. Çerçeve ve düğmeler `Images.Get(path, trim: true)` ile yüklenmeli. Küçük düğme (`small`), sekme (`tab-primary`) ve slot görselleri kırpınca bozuluyor, kullanılmadı.
- **İmleç sıcak noktası:** `cursor-animations-v1.json` içindeki değerler görselle uyuşmuyor. Kod sıcak noktayı ilk opak pikselden hesaplıyor.
- **Düşman spriteları sağa bakıyor.** Savaşta oyuncuya dönmeleri için yatay aynalanıyor.
- **Ölçekleme:** Görsel büyütülürken nearest neighbor, küçültülürken yumuşak örnekleme kullanılıyor (`UiTheme.DrawImageFit`).
- **Bash ters eğik çizgi:** Bash ile `sed` kullanırken Windows yolundaki ters eğik çizgiler kayboluyor. Dosya düzenlemelerinde Edit aracını kullan.
- **Word belgesi render:** Makinede LibreOffice ve pdftoppm yok. Word COM ile PDF, Windows.Data.Pdf ile PNG üretilebiliyor.
