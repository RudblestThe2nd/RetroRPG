# 06 • Silah ustalığı ve savaş teknikleri

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](05_YARALANMA_VE_UZUVLAR.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Oyuncu gerçekten kullandığı silah ailesinde ustalaşsın. Yetenek seçerken isabet şansını, hasar aralığını, tur ve kaynak maliyetini ve özel etkiyi karşılaştırabilsin.

## Uygula

1. Items/WeaponTechnique.cs, WeaponTechniqueCatalog, Combat/CombatService.cs, ClassPower.cs, DiceRoll.cs, CombatScreen parçaları ve WeaponGrip.cs dosyalarını oku. Hançer, meç, gürz, savaş çekici, büyük kılıç ve hafif arbalet gibi gerçek kimlikleri katalogdan doğrula. Aynı silahın kalite sürümleri aynı aileyi paylaşsın.
2. Mevcut doğuştan silah etkilerini koru. Yeni aktif tekniklerin kilidini geçerli savaşlarda anlamlı kullanımla aç. Tek düşmana boşa saldırı, kendi tarafına saldırma, eğitim menüsü veya kayıt tekrarı sınırsız ilerleme vermesin. Sınıf becerilerini bedelsiz kopyalama.
3. Kılıçta karşı hamle, ağır darbede kalkan veya zırh kırma, hançerde açık yakalama, menzillide hedefli atış, silahsız dövüşte denge bozma ve silahı olan hedefte silahsızlandırma tasarla. Mızrak, balta ve yay katalogda varsa ilgili tekniği bağla. Eksik silah türünü arayüzde çalışıyormuş gibi sunma.
4. Teknik için uygun hedef, hasar hesabı ve uygulanabilirlik tek kaynaktan gelsin. Öndeki düşman dururken arkadaki menzilliye yakın dövüşle ulaşılamasın. Karşı saldırı sonsuz karşılık döngüsü başlatmasın. Silahsız veya devasa hedeflerde mantıksız etkileri engelle ve gerekçeyi göster.
5. Yaralı kol, görüş kaybı ve beceri kısıtları önizlemede yer alsın. Gerçek zar yalnız bir kez atılsın. Animasyondaki yüz, günlük ve sonuç aynı ham değeri göstersin. İsabet, ıska, sıyrılma ve kritik ayrışsın. Vuruş sesi ve hareket için mevcut varlıkları kullan.

## Kabul

- Her ailede başlangıç, eşik, kilit açma, silah değişimi ve eski kayda dönüş testleri yaz. Sahip olunmayan teknik kullanılamasın.
- Doğal 1 ve 20, yüksek kritik eşiği, zırhlı hedef, çoklu düşman, ölü hedef, kaçış ve sınıf gücüyle birleşimi kontrol et.
- Sabit düşmanlarda eşit tur ve kaynakla teknikleri karşılaştır. Normal saldırıyı tamamen gereksiz kılan baskın bir seçenek bırakma. --formation, --dodge ve --combat-motion kiplerini çalıştır.

## Çalışma kaydı

- Durum — Tamam
- Başlangıç durumu ve mevcut kod — Aşama 05 kabul kaydı doğrulandı. Release 0 uyarı, 0 hata, testler 266/266, kayıt sürümü 5. Altı silahın doğuştan etkisi, dört temel saldırı, sınıf güçleri ve ön/arka saf vardı. Ustalık, etkin teknik ve düşmanın silahlı, zırhlı ya da iri olduğunu söyleyen veri yoktu.
- Son doğrulanan adım ve değişen dosyalar — Beş uygulama maddesi de bağlandı, son derlemeyle doğrulandı.
  - Yeni çekirdek: `Items/WeaponFamily.cs` (aile ve avantajlar), `Characters/WeaponMastery.cs` (puan, seviye, kalıcı bonus), `Combat/ActiveTechnique.cs` (14 teknik), `Combat/BattleArts.cs` (`BattleArts`: seçim, bekleme, nişan, karşılık. `BattlePractice`: savaş defteri), `Combat/EnemyTurns.cs` (düşman sırasının kuralları, ekrandan çekirdeğe alındı).
  - Yeni ekran ve test: `Screens/CombatScreen.Techniques.cs`, `Screens/CombatScreen.Mastery.cs` ve `MasteryChecks.cs` (`--mastery`), `tests/MasteryTests.cs`, `tests/MasteryReport.cs` (`--mastery-sim`).
  - Değişen: `CombatService` (`AttackForecast`), `StatusEffect` (Açık, Dengesiz, Silahsız, Çivili), `ClassPower`, `PlayerCharacter`, `EnemyNpc` (`EnemyTraits`), `EnemyCatalog`, `GameSession`, `SaveModels`, `LivingActions`, `LivingWorld.FearRespect`, `Justice.Law`, yedi hikâye düşmanının tanımı, `CombatScreen` ve `.Animation`, `.Bag`, `.Formation`, `CharacterRecordScreen`, `InventoryScreen`, iki `Program.cs`.
  - Veri: `enemies-v1.json` ve `08-NEW_NPC_PROPOSALS.json` içine `traits` alanı. 120 düşmanın çizimine tek tek bakılarak yazıldı, 76’sında silah, kalkan, zırh, iri ya da bedensiz özelliği var.
- Alınan kararlar ve kayıt uyumluluğu —

**Seviyeler** — Acemi 0, Çırak 12, Deneyimli 40, Usta 90, Büyük Usta 160 puan. Tek silahla ortalama 4, 11, 21 ve 35. savaş, Büyük Usta karakterin 5–6. seviyesine denk gelir.

**Puan** — Can götüren isabet 1, teknik ya da karşılık isabeti 2. Düşman başına üst sınır `2 + can/10`, en az 3, en çok 6. En az bir düşman yenildiyse 2 puan zafer payı. Pay, vuruş ağırlığına göre ailelere bölünür, son darbe ayrıca sayılmaz. Iska, ölü ya da korunan hedef, kanama hasarı, kuşanıp çıkarma ve ekran açma puan vermez. Puan yalnız kazanılan savaşın sonunda, XP ile aynı anda geçer. Kaçış, ölüm, ilk Vaelor yenilgisi ve yarıda kalan savaş puan bırakmaz.

| Aile | Çırak: isabet +1, Deneyimli: ayrıca hasar | Usta | Büyük Usta |
|---|---|---|---|
| Hançer | Açık ya da canı yarının altındaki hedef, +1 | Hızlı Kesik’in gediği 1 tur uzar | Kritik hedefi açık bırakır |
| Meç | Silah taşıyan hedef, +2 | Karşı Hamle +2 hasar | Savun’da da karşılık verir |
| Gürz | Zırhlı hedef, +2 | Sersemleten Darbe 1 tur erken | Zırhı kırık hedefe +2 hasar |
| Savaş Çekici | Siperdeki, kalkanlı ya da iri hedef, +1 | Ezici Darbe 1 tur erken | 17+ isabet dengeyi bozar |
| Büyük Kılıç | İki ya da daha çok düşman ayakta, +1 | Güçlü Yarma AC −2 yerine −1 | Doğuştan −1 isabet kalkar |
| Arbalet | İlk tur, arka saf, uzaktan saldıran, +2 | Nişan alırken AC +2 | Her atış +1 hasar |
| Silahsız | Dengesiz ya da silahı düşmüş hedef, +1 | Denge Bozma iri hedefe de işler | Yumruk d4 yerine d6 |

**Teknikler** — Sayılar normal saldırıya göre farktır. İlk teknik Çırak, ikinci Deneyimli seviyesinde açılır. Hiçbiri sınıf gücü harcamaz.

| Aile | Teknik | İsabet · zar · hasar | Etki | Bedel |
|---|---|---|---|---|
| Hançer | Hızlı Kesik | +2 · 0 · −2 | Açık: AC −1, 1 turun | 1 tur, bekleme 2 |
| Hançer | Açık Yakala | +1 · +2 · +3 | Vurunca gedik kapanır | 1 tur, yalnız açık hedef |
| Meç | Karşı Hamle | +2 · 0 · +2 | AC +2, ıskalayan yakın saldırıya tek karşılık | Saldırı turu, bekleme 2 |
| Meç | Silahsızlandırma | −1 · −2 · 0 | 2 saldırıda isabet −2, zar en çok d4 | 1 tur, bekleme 4 |
| Gürz | Zırh Kırma | +1 · 0 · 0 | AC −2, 2 turun | 1 tur, bekleme 2, yalnız zırhlı |
| Gürz | Sersemleten Darbe | −1 · 0 · 0 | Hedef 1 tur kaybeder, baş düşman yalnız dengesizleşir | 1 tur, bekleme 4 |
| Savaş Çekici | Kalkan Kırma | 0 · 0 · +2 | Siper ve kalkan yok sayılır, AC −2, 1 turun | 1 tur, bekleme 2, yalnız siper ya da kalkan |
| Savaş Çekici | Ezici Darbe | −3 · +4 · +3 | Yüksek hasar | 1 tur, bekleme 3 |
| Büyük Kılıç | Güçlü Yarma | −3 · +4 · +3 | Yüksek hasar | 1 tur, bekleme 2, düşman turunda AC −2 |
| Büyük Kılıç | Geniş Savuruş | −1 · −4 · −1 | Ulaşılan her hedefe ayrı zar | 1 tur, bekleme 2, en az iki hedef |
| Arbalet | Hedefli Atış | +4 · +4 · +4 | Nişan hedefe bağlıdır | 2 tur |
| Arbalet | Sabitleyici Atış | −1 · −2 · 0 | 2 tur kaçamaz, isabet −3 | 1 tur, bekleme 3 |
| Silahsız | Denge Bozma | +1 · 0 · 0 | Sıradaki saldırısı −3, sonraki turunda AC −2 | 1 tur, bekleme 1 |
| Silahsız | Silahsızlandırma | −1 · 0 · 0 | Meçteki gibi, iri hedefe olmaz | 1 tur, bekleme 4 |

  - **Tek hesap**: `CombatService.Forecast` hem önizlemeyi hem atılan zarı besler. Pencerelerde gereken ham zar ve hasar aralığı yazar, kritik aralığı ayrıdır. Önizleme zar harcamaz.
  - **Tek kapı**: `BattleArts.Block` düğmeyi, gerekçeyi ve kuralı aynı yerden verir. Kapalı teknik tur, zar, bekleme ya da puan harcamaz.
  - **Kontrol sınırı**: sersemletme bekleme yüzünden 4 turda en çok 1 kez olur. İri ve bedensiz hedef sarsılmaz, baş düşman tur kaybetmez. Aynı etki yenilenir, birikmez.
  - **Sınıf gücü** sayılarını korur, hedef avantajı ona eklenmez. Silahla vuran güç eldeki aileyi çalıştırır. Büyü çalıştırmaz, İşaretli Atış yalnız elde arbalet varken sayılır.
  - **Yara** cezası ve Büyük Usta bonusu `AttackWith` içinde her okumada yeniden hesaplanır. Pencerede “Derin kol yarası −4 dahil” yazar.
  - **Kaderin Hükmü** düşman etkilerinden ve karşılıktan önce çözülür, hiçbir teknik onu geciktirmez.
  - **Kayıt**: SaveVersion 5 kaldı. `Character.Mastery` isteğe bağlı aile ve puan listesidir. Eski kayıt Acemi açılır. Bilinmeyen aile atlanır, puan 0–160 arasında tutulur, yinelenen satırın yükseği geçer. Bekleme ve nişan savaşa aittir, yazılmaz. Yükleme savaşı baştan başlatır.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 296/296 (266 eski, 30 yeni), sekiz parçada: `-- --shard 1/8` … `8/8`.
  - Denge (`-- --mastery-sim <dosya>`): aynı savaşçı, sekiz gerçek düşman kurulumu, her satır 1000 dövüş. İksir ve sınıf gücü yok. Acemi temel saldırı → Büyük Usta teknikli, sekiz düşman ortalaması:

| Aile | Tur başı hasar | Alınan hasar | Kazanma % | Savaş süresi (tur) | İsabet % | Kritik % | Kontrol / tur % | Teknik payı % |
|---|---|---|---|---|---|---|---|---|
| Hançer | 3,73 → 4,31 | 9,6 → 7,7 | 92,5 → 96,7 | 4,2 → 3,8 | 73 → 85 | 9,7 → 9,6 | 0 | 72 |
| Meç | 4,51 → 5,25 | 6,9 → 5,8 | 96,8 → 97,1 | 3,5 → 3,1 | 72 → 76 | 5,0 → 4,9 | 1 | 13 |
| Gürz | 4,16 → 4,35 | 8,2 → 6,9 | 95,0 → 95,4 | 3,9 → 3,7 | 73 → 76 | 4,8 → 4,7 | 14 | 37 |
| Savaş Çekici | 4,54 → 5,34 | 7,2 → 5,7 | 96,3 → 97,2 | 3,6 → 3,1 | 73 → 75 | 4,9 → 5,0 | 7 | 49 |
| Büyük Kılıç | 5,70 → 6,21 | 5,1 → 4,1 | 98,5 → 99,5 | 2,9 → 2,6 | 79 → 82 | 5,0 → 5,0 | 0 | 11 |
| Arbalet | 3,86 → 5,16 | 9,5 → 7,0 | 90,5 → 94,4 | 4,0 → 3,1 | 74 → 80 | 5,0 → 5,0 | 0 | 5 |
| Silahsız | 3,64 → 4,21 | 10,0 → 7,4 | 91,8 → 95,9 | 4,3 → 3,8 | 72 → 81 | 4,9 → 5,0 | 39 | 69 |

  - Büyük Kılıç, bu aşamadan önce de d12+2 ile her düşmanda öndeydi. Doğuştan değeri korundu, tek düşmanda ustalıktan en az o kazanır. Büyük Usta’da öteki aileler kendi hedefinde ona yaklaşır: kalkanlı şövalyede çekiç 5,80 / 5,80, haydutta meç 5,91 / 6,15, golemde çekiç 6,09 / 6,41, büyücüde arbalet 5,48 / 5,91. Üçlü grupta 6,97 ile açık ara öndedir, orası onun alanıdır.
  - Son sürümle temiz biten kipler: `--mastery` 115, `--formation` 3, `--dodge` 48, `--combat-motion` 84, `--wounds` 12, `--injuries` 51, `--support-actions` 52, `--battle-art` 67, `--screenshots` 93, `--screenshots-reading` 92, `--law` 161, `--camp` 153, `--guilds` 133, `--roots` 77, `--fear-respect-qa` 142, `--dice-qa` 44, `--slate-mines` 212, `--ash-highlands` 248, `--glacier` 346, `--frostpine` 295, `--lantern` 372 görüntü. Çıkış kodu 0, `failure.log` yok, eksik görsel ve taşan metin yok.
  - `--mastery` ayrıca 140 tohumlu savaşı gerçek düğmelerle, rastgele seçimlerle sona kadar oynar. Takılan sıra, sızan savunma ya da biriken etki bulunmadı, 14 tekniğin hepsi kullanıldı.
  - Kanıt: `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-asama06-e06dd19b` (her kip ayrı klasörde, `mastery-sim.csv` ile birlikte). Gerçek kayıt klasörü ve `dist` özetleri başta ve sonda aynı.
- Oyunda nasıl denenir —
  1. KARAKTER → USTALIK. Yedi aile, puan çubuğu, avantajlar ve kilitli teknikler görünür.
  2. Meç kuşanıp üç dört savaş kazan. Zafer penceresi puanı, eşikte “Karşı Hamle tekniğini öğrendin.” yazar.
  3. SALDIR → TEKNİKLER. Kurda karşı Silahsızlandırma gridir ve nedeni yazar. Yol Kesen’e karşı açılır.
  4. Karşı Hamle seç. Düşman ıskalarsa karşılık penceresi kendiliğinden gelir, vurursa gelmez.
  5. Üç düşmanlı savaşta büyük kılıçla arka safı seç, Güçlü Yarma kapalıdır. Geniş Savuruş ön saftakilere ayrı ayrı zar atar.
  6. Kol yarasıyla büyük kılıcın gereken zarına bak, hançere geçince cezanın kalktığını gör. Kaydet, yükle, USTALIK aynı kalmalı.
- Eksik, engel veya devam adımı —
  - Yeni görsel ve ses üretilmedi. Durum işaretleri kodla çizilen küçük şekillerdir. Gereken çizimler, hepsi saydam PNG (alfa kanallı) ve yazısız:

| Teknik | Gereken | Kare ve ölçü | Şimdiki karşılığı | Önerilen yol |
|---|---|---|---|---|
| Karşı Hamle | Savuşturma, ardından kısa saplama. Oyuncu bedenleriyle hizalı | 4 kare, 256×256 | Turuncu kalkan çizgisi ve normal saldırı | `characters/combat-poses-v1/<beden>-riposte-00.png` |
| Silahsızlandırma (iki aile) | Yere düşen silah | 4 kare, 256×256 | Ayak ucunda çizgi bıçak. Düşmanın kendi çizimi silahını tutmaya devam eder | `assets/final-production-v1/effects/frames/disarm/disarm-00-v1.png` |
| Hızlı Kesik, Açık Yakala | Açılan gedik işareti ve saplama izi | 4’er kare, 256×256 | İki altın ok, kesme ve kritik efekti | `…/effects/frames/opening/opening-00-v1.png` |
| Zırh Kırma, Kalkan Kırma | Çatlayan plaka ve kopan kalkan parçası | 4’er kare, 256×256 | Gri kırıntılar, kesme efekti | `…/effects/frames/shatter/shatter-00-v1.png` |
| Ezici Darbe, Güçlü Yarma | Baş üstünden ağır iniş ve yer sarsıntısı | 4 kare, 256×256 | Kritik efekti | `…/effects/frames/heavy-impact/heavy-impact-00-v1.png` |
| Geniş Savuruş | Birden çok hedefi geçen geniş yay | 4 kare, 512×256 | Her hedefe ayrı normal savuruş | `…/effects/frames/wide-arc/wide-arc-00-v1.png` |
| Hedefli Atış | Diz çökmüş nişan duruşu | 1 kare, 256×256 | Bekleme duruşu ve kodla çizilen nişangâh | `characters/combat-poses-v1/<beden>-aim.png` |
| Sabitleyici Atış | Ayağı yere çivileyen ok | 1 kare, 256×256 | İki çizgi | `…/effects/frames/pinned/pinned-00-v1.png` |
| Denge Bozma | Sendeleme tozu | 4 kare, 256×256 | Ayak altında iki yay | `…/effects/frames/stagger/stagger-00-v1.png` |
| Silahsız Dövüş ailesi | Sargılı yumruk simgesi | 1 kare, 128×128 | Keşiş sınıf simgesi | `items/item-pack-01/icons/weapons/25-hand-wraps.png` |

  - Bilinen sınırlar: HIZLI temel saldırısı bu aşamadan önce de KESİN’in zayıf hâliydi, değiştirilmedi. Piksel yazıda 2, 5 ve S birbirine benzer, F8 sade yazı ayrımı netleştirir. Sesler mevcut efektlerdir, kulakla dinlenmedi. EXE yayımı ve commit yapılmadı.
- Bağımsız denetimde özellikle bakılacaklar —
  1. **Hikâye savaşlarında düşman etkileri artık işliyor.** Önceden kanama vurmuyor, zırh kırılması hiç bitmiyordu. Meç baş düşmana karşı güçlendi, gürz ve çekiç zayıfladı. Sekiz hikâye savaşının zorluğunu elle dene, bu savaşlardan yalnız Göz Piskoposu simülasyonda ölçüldü.
  2. Karşılığın son düşmanı öldürmesi, grup ortasında gelmesi ve arka saf varken davranışı (`AfterEnemyStrike`, `_afterStrike`).
  3. `traits` değerleri çizime göre verildi. Tartışmalı olanlar: Mağara Trolü kaya tutuyor ama silahlı sayılmadı, asa taşıyan büyücüler silahlı sayıldı.
  4. Eşikler sıradan karşılaşma karışımıyla ölçüldü. Yalnız ana hikâyeyi izleyen oyuncunun Usta seviyesine varıp varmadığı gerçek oynanışla görülmeli.
- Son düzeltme oturumu, 25 Aralık 2026 —
  - `traits` etiketleri 120 düşmanın çizimiyle toplu sayfada yeniden karşılaştırıldı. Yanlış etiket bulunmadı. Savaş Devi ve Zırhlı Dev’in sopası bekleme karesinde aşağıda ve küçük duruyor, saldırı karesinde açıkça görünüyor.
  - Hikâye savaşlarının dokuzu da ölçüldü (`--boss-sim`). Göz Piskoposu ve ikinci Vaelor çok kolaydı, düzeltildi. Sayılar [toplu raporun](RAPOR_06_10.md) 13. bölümünde.
  - 240 düşman karesinin 133’ünde yandaki çizimden kalan parçalar vardı. Oyun bunları yüklerken siliyor (`ArtRepair.cs`), dosyalar değişmedi.
  - Yukarıdaki on çizim grubu hâlâ eksik.
- Bağımsız kabul sonucu — 28 Aralık 2026. Silah aileleri, teknik kilitleri, kritikler, kayıt dönüşü ve denge testleri geçti. Ekran sayıları --mastery 115, --formation 3, --dodge 48, --combat-motion 94. Release derlemesi hatasız ve uyarısız. 409/409 test geçti. Yerel denetim çıktıları `qa/kapanis-test` altında. Görseller örnekleme ile incelendi.

Kabulden sonra sıradaki dosya [Hava durumu ve mevsimler](07_HAVA_VE_MEVSIMLER.md).
