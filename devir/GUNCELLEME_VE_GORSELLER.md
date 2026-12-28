# Güncellemeler ve üretilecek görseller

28 Aralık 2026. Bu dosya projeyi devralan ajan içindir. İki bölümü var: oyunda ne değişti, hangi görseller üretilecek ve nereye konacak.

**Kısaca**

- Görevlerin, sohbetlerin, lonca ve kamp konuşmalarının metinleri yenilendi. Hepsi masaüstündeki sürümde. Son koşuda 409 testin hepsi geçti.
- **61 görsel üretilecek.** Hiçbiri henüz yok ve kod hiçbirini aramıyor. PNG'yi klasöre koymak yetmez, sahneye de bağlaman gerekir. Nasıl bağlanacağı bölüm 2.3'te.
- İlk iş 11 görsellik birinci öncelik. O sahnelerde şu anda konuyla uyuşmayan resimler duruyor.

## Başlamadan

- Kök klasör `C:\Users\VECTUS\Documents\pc\game_design\RetroRPG`. Yüzlerce dosya commit edilmedi ve hepsi gerçek iş. Geri alma, temizleme, dal değiştirme, commit ve push yapma.
- `qa/oyuncu-testi` ve gerçek kayıtlara dokunma. Denetim çıktısını her zaman ayrı bir klasöre yaz.
- Kullanıcının açık oyununu kapatma. Masaüstünü yalnız `.\tools\Update-Desktop.ps1` ile güncelle.
- V19 açılışı ve 212 karesi, ana hikâye sinematiği, savaş ekranı ve animasyonları bu işin dışında.
- Mevcut resimlerin üstüne yazma. Yeni resimler yeni adla eklenir.

---

# 1 · Oyunda ne değişti

## 1.1 Metinler

| Alan | Ne yapıldı | Dosyalar | Eski hâli |
|---|---|---|---|
| 15 büyük yan görev | Baştan kuruldu. İşi veren sorunu, sırayı, süreyi ve ücreti baştan söyler. Para sonda. Yanlış kararın gerçek bedeli var. | `src/RetroRpg.Core/Story/*.cs`. Ayrıntı [ONBIR_GOREV.md](gorev-anlatimi/ONBIR_GOREV.md) ve [haritalar](gorev-anlatimi/haritalar) | `qa/*-once` |
| 41 yerel görev, 17 barıştırma işi | Konuşmalar yenilendi, 15 göreve kötü son eklendi. | `Content/LivingWorld`, `Content/Regional/partnerships.json`. Ayrıntı [YEREL_GOREVLER_YENI.md](gorev-anlatimi/YEREL_GOREVLER_YENI.md) | `qa/yerel-once` |
| 40 kişinin sohbeti | Yeniden yazıldı. Sekiz kişi biten yerel görevin sonunu bilerek selam verir. | `Content/Dialogues` | `qa/sohbet-once` |
| Sokak ve haberler | 17 tartışma, 17 atölye işi, 91 kısa sohbet, haber cevapları, tanık ve kanun sözleri. | `Content/Regional`, `Content/Social`, `Content/StreetDraft/talks.json`, `Content/FearRespect`, `Content/Justice` | `qa/sohbet-once` |
| Yedi lonca | Tanışma, iş, sınav, yemin ve karar sözleri. | `Content/Factions/factions.json`, `src/RetroRpg.Core/World/Factions*.cs` | `qa/lonca-once` |
| Kamp | On yer, 48 anı, 7 kâbus, gece olayları. | `Content/Camp/camp.json`, `src/RetroRpg.Core/World/Camp*.cs` | `qa/lonca-once` |
| Edda ve Yurien | Tanışma, ateş başı, ayrılık, mezar ve iki kişisel görev. | `src/RetroRpg.Core/Companions/CompanionScenes*.cs`, `CompanionQuests.cs` | `qa/yoldas-once` |

## 1.2 Koda eklenenler

- **Sohbet koşulları.** `Residents.cs` artık `done:görev`, `end:görev:sonuç`, `flour:bad` ve `flour:purple` anahtarlarını tanır. Yarıda bırakılan görev bitmiş sayılmaz.
- **Yerel savaşın sonu.** `MainGameForm.LeaveLocalBattle` sonuç metnini ekrana getirir. Önceden bu metin görünmüyordu.
- **`learnSecret` etkisi.** `WorldEffects.cs` içinde. Yerel görev bir sırrı öğretebilir.
- **Yeni testler.** `LivingRoutes.cs` 40 yerel görevin bütün yollarını oynar. `ResidentEndings.cs` sohbetlerdeki görev sonlarının gerçekten var olduğunu denetler.
- **Yeni ekran denetimi.** `--quest-lines` ve `ResidentsScreen.CheckText`. Kutusuna sığmayan sohbet, haber ve atölye yazısını yakalar.

## 1.3 Metne dokunursan

- Açık ve somut yaz. Konuşan kim, ne oldu, ne isteniyor anlaşılsın. “Dur hele”, “Tak”, “Mm” gibi ağız alışkanlıklarını geri getirme.
- Gizli yolu ekranda söyleme. İpucu konuşmada ya da kanıtta kalsın.
- `StreetDraft/talks.json` adı taslak olsa da oyun onu okur. Tam 91 sohbet olmalı ve her satır en çok 48 karakter. Bozulursa hepsi sessizce devre dışı kalır.
- Lonca metinlerinde ve defterden önceki yoldaş sözlerinde bazı sözcükler yasaktır, hikâyenin sırrını açar. Listeler `GuildTests.cs` ve `CompanionTests.cs` içinde.

## 1.4 Açık kalanlar

- Oyun sonundaki Edda ve Yurien satırları (`CompanionEpilogue.cs`) eski üslupta.
- Aynı adı taşıyan iki çift kişi var. Çoban Wendel ile Wendel Harrow, balıkçı Maelis ile Rahibe Maelis. Kullanıcı karar vermeden adları değiştirme.
- Yeni görevler otomatik testlerden ve ekran denetimlerinden geçti ama baştan sona elle oynanmadı.

---

# 2 · Üretilecek görseller

## 2.1 Ölçü ve üslup

| Nereye | Boy | Ekranda nasıl görünür |
|---|---|---|
| Son Vardiya (`slate-mines/pixel`) | **800×800**, RGB PNG | Sütunların arasında, 516×516 çerçevede |
| Öteki bütün sahneler | **800×540**, RGB PNG, saydamlık yok | Ekranın üst kısmını tam kaplar |

- Yatay resim 800×540 alana **esnetilir**. Oranı farklı olursa bozuk görünür. 400×270 çizip en yakın komşu yöntemiyle iki kat büyütmek, eski karelerin iri piksel görünümünü korur.
- Her dosya **tek resimdir**. Klasörlerdeki eski 600×400 dosyalar dört kareli film tabakasıdır, yenileri öyle yapma.
- Alt 30 piksele önemli bir şey koyma. Başlık kutusu orta alta, düğmeler alt köşelere biner.
- Yoldaş sahnelerinde (`quay`, `bottles`) alt köşelerde yüz çerçeveleri var. Kabaca x 35–225 ve 575–765, y 300–490 arası kapanır. Önemli olanı üst orta bölümde tut.
- Üslubu hedef klasördeki resimlerden al: kalın koyu kontur, iri piksel, aynı renk düzeni. Aynı kişi aynı yüz, saç ve giysiyle çizilir.
- Resmin içinde okunur yazı, harf ya da rakam olmaz. Kan ve ölü beden gösterilmez. Oyuncunun yüzü görünmez, çünkü her oyuncunun karakteri farklı.

## 2.2 Öncelik

1. **Birinci öncelik, 11 görsel.** Sahnede şu an yanlış ya da çelişen resim duruyor.
2. **İkinci öncelik, 25 görsel.** Sahnede genel ya da tekrar kullanılan bir resim var. Yenisi sahneyi doğrudan anlatır.
3. **Üçüncü öncelik, 25 görsel.** Seçimden sonraki sonucu gösterir. Oyun bunun için önce küçük bir kod eki ister (2.3, B).

Kullanıcı bu resimleri tek tek onaylamadı. Önce birinci önceliği üretip göster, beğenirse devam et.

**Birinci öncelik listesi:** `kiln-intro.png`, `tower-intro.png`, `school-intro.png`, `kael-found.png`, `avalanche.png`, `night-map.png`, `hunter-camp.png`, `scarf-in-snow.png`, `coffin.png`, `can-late.png`, `can-blue.png`.

## 2.3 Sahneye nasıl bağlanır

Tablolardaki **Tür** sütunu bağlama yolunu söyler. Satır numaraları 28 Aralık 2026'ya ait. Dosya değiştiyse sahne kimliğini ara.

İki yol da projenin ayrı bir kopyasında, eldeki resimlerle denendi ve ekranda çalıştı. Asıl koda henüz eklenmedi.

### A · Sahnenin resmini değiştir

Sahnenin tanımında `Film(...)` ya da `Still(...)` yerine tek resmi ver.

```csharp
// eski
new SkillCheckStoryEvent("pine-camp","Kapıdaki Ok",StoryScene.Image($"{Folder}/runway.png"),
// yeni
new SkillCheckStoryEvent("pine-camp","Kapıdaki Ok",StoryScene.Image($"{Folder}/hunter-camp.png"),
```

**Dikkat:** `Film` ve `Still` dört kareli tabaka bekler. Yeni tek resmi onlara verirsen yalnız sol üst çeyreği görünür. Her zaman `StoryScene.Image` kullan. Tek istisna `BellQuest.cs`: oradaki `Still("late")` doğrudan `can-late.png` dosyasını açar ve doğrudur.

Özel durumlar:

- **`kiln-intro`, `tower-intro`, `school-intro`:** `Visit(...)` yardımcısı resmi `Still(film)` ile açıyor. O satırı `StoryScene.Image($"{Folder}/{film}.png")` yap ve üç çağrıya yeni adları ver.
- **`village-lost`, `rhea-rope`:** İkisi aynı satırda. `dead` doğruysa `rhea-rope`, değilse `village-lost`.
- **`three-gates`, `giant-kneels`:** `GateScreen.cs` resmi film olarak çiziyor. Sonuç yokken `three-gates`, `_result.Success` ise `giant-kneels` çizilsin. Yanlış sırada bugünkü film kalsın.
- **`night-map`:** `PostDeskScreen.cs` oda resmi çiziyor. O çağrıya yeni dosyanın yolunu ver.
- **`roots-night`:** Sahne şimdi canlı haritayı kullanıyor. Yalnız `kok-night` olayında `Map` yerine `StoryScene.Image(Life + "roots-night.png")` yaz. `Map` sabitini değiştirme, başka sahneler de kullanıyor.
- **`tobin`, `house-fire`, `bottles`:** `Sea`, `Door` ve `Hut` sabitlerini başka sahneler de kullanıyor. Yalnız tablodaki olayı değiştir.
- **`quay`:** `Pier` sabitini değiştirebilirsin, bütün rıhtım sahneleri onu kullanıyor.
- **`camp-woman`, `camp-man`, `camp-child`:** Üçü tek satırdan geliyor. `Camp` yerine `StoryScene.Image($"assets/final-production-v6/story/cinematics/erased-people/camp-{who}.png")` yaz.

### B · Seçimin sonucunu göster

Bugün oyun, seçimden sonra giriş resmini göstermeye devam ediyor. Önce şu küçük eki yap:

1. `StoryEvent.cs` içindeki `StoryChoice` kaydına iki alan ekle.

   ```csharp
   // Sonuç ekranında giriş resminin yerine geçer. Boşsa resim değişmez.
   public string? SuccessImage { get; init; }
   public string? FailureImage { get; init; }
   ```

2. `StorySceneScreen.Draw` başında, resim seçilmeden önce sonucu denetle.

   ```csharp
   string? after = _phase == StoryScenePhase.Result && _outcome is not null
       ? (_outcome.Success ? _choice!.SuccessImage : _choice!.FailureImage) : null;
   if (after is not null) UiTheme.DrawStoryPicture(g, Images, after, TextBox.Top);
   else if (_event.Scene.LiveMap) // … bugünkü dallar aynen sürer
   ```

3. Seçime resmi ver. Örnek: `new StoryChoice("catch", …) { SuccessImage = $"{Folder}/winch-catch.png", FailureImage = $"{Folder}/winch-shoulder.png" }`.

Bu ek kayıt biçimini değiştirmez. Zarlara, ödüllere ve sonuç metinlerine dokunma.

## 2.4 Görseller

Her başlığın altındaki klasöre, tablodaki adla koy. **Kod** sütunu bağlanacak satırı açar.

### 1 · Son Vardiya · Arduvaz Ocakları

- **Klasör:** `assets/final-production-v6/story/cinematics/slate-mines/pixel`
- **Boy:** 800×800
- **Örnek alınacak resimler:** Runa `winch.png` (kızıl örgü, lambalı baret, deri önlük) · Grum `camp.png` (kızıl sakallı cüce, bordo pelerin) · Kömür `goat.png` (siyah beyaz keçi, çan)
- **Denetim:** `--slate-mines`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `grum-report.png` | 2 | A | Grum’a rapor | Ocak girişi, gündüz. Grum elinde para kesesiyle oyuncuya bakıyor. Arkada üç madenci fenerleriyle dışarı çıkmış, Kömür kesenin ipini kokluyor. | `camp.png` | [SlateMines.cs:150](../src/RetroRpg.Core/Story/SlateMines.cs#L150) |
| `winch-catch.png` | 3 | B | “Halatı yakala”<br>`mine-winch`<br>`catch` seçimi, zar tuttu | Oyuncunun eldivenli elleri kopan halatı son anda yakalamış, halat gergin. Kafes havada dengede. Runa parmaklığa tutunmuş, gülüyor. | `winch.png` | [SlateMines.cs:78](../src/RetroRpg.Core/Story/SlateMines.cs#L78) |
| `winch-shoulder.png` | 3 | B | “Halatı yakala”, başarısız<br>`mine-winch`<br>`catch` seçimi, zar tutmadı | Kafes yan yatmış. Oyuncu altına girip omzuyla tutuyor, yüzü görünmüyor. Runa kapıdan atlamak üzere. Kopuk halat yukarıda sallanıyor. | `winch.png` | [SlateMines.cs:79](../src/RetroRpg.Core/Story/SlateMines.cs#L79) |
| `winch-gear.png` | 3 | B | “Dişliyi sök”<br>`mine-winch`<br>seçim: `slow` | Kafes yere inmiş. Runa elinde paslı büyük bir dişli tutuyor. Yanındaki taşa bir yılan çizmiş, zırhındaki çatlakları işaretliyor. | `winch.png` | [SlateMines.cs:80](../src/RetroRpg.Core/Story/SlateMines.cs#L80) |
| `goat-hay.png` | 3 | B | “Samanlığa sür”<br>`mine-switch`<br>seçim: `hay` | Vagon saman yığınına gömülmüş, saman uçuşuyor. Kömür tepede, ağzında kayış. | `goat.png` | [SlateMines.cs:87](../src/RetroRpg.Core/Story/SlateMines.cs#L87) |
| `goat-wall.png` | 3 | B | “Vezneye yönlendir”<br>`mine-switch`<br>seçim: `wall` | Vagon veznenin duvarını delmiş, kasa kırık. Veznedar tezgâhın ardından deliğe bakıyor. | `goat.png` | [SlateMines.cs:88](../src/RetroRpg.Core/Story/SlateMines.cs#L88) |

### 2 · Son Sefer · Kül Yaylası

- **Klasör:** `assets/final-production-v6/story/cinematics/ash-highlands`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Rhea `ferry.png`, `return.png` · Vesper `kiln.png` · Orvek `rope.png` · Maura ve Finn `school.png` · taş dev `titan.png`
- **Denetim:** `--ash-highlands`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `kiln-intro.png` | 1 | A | Ateşin Aynası, giriş<br>`ash-kiln` | Yanan ocak. Vesper altıncı bardağı tezgâhta ters çeviriyor, rafta koyu is camı duruyor. | `kiln.png`, eski ayna işaretini gösteriyor | [AshHighlands.cs:105](../src/RetroRpg.Core/Story/AshHighlands.cs#L105) |
| `tower-intro.png` | 1 | A | Öteki Uç, giriş<br>`ash-tower` | Vinç kulesinin içi. Orvek bir eliyle gergin zinciri, öbürüyle çayını tutuyor. Pencereden sal görünüyor. | `rope.png`, yıkılan kuleyi gösteriyor | [AshHighlands.cs:113](../src/RetroRpg.Core/Story/AshHighlands.cs#L113) |
| `school-intro.png` | 1 | A | Yoklama, giriş<br>`ash-school` | Sınıf. Duvar üst üste asılmış balık resimleriyle dolu. Finn elini kaldırmış, Maura defteri tutuyor. | `school.png`, damdaki mavi ipi gösteriyor | [AshHighlands.cs:122](../src/RetroRpg.Core/Story/AshHighlands.cs#L122) |
| `three-gates.png` | 2 | A | Üç kapak ekranı<br>`ash-gates` | Yukarıda oturan taş dev, dizinin dibinden göle inen kanal ve üç taş kapak. Köy yanda. **Önemli her şey üst 420 pikselde kalsın**, alt yarıyı panel kapatıyor. | `titan.png` | [GateScreen.cs:89](../src/RetroRpg.Game/Screens/GateScreen.cs#L89) |
| `giant-kneels.png` | 2 | A | Üç kapak, sonuç<br>`ash-gates`<br>doğru sıra | Dev kanalın üstüne diz çökmüş, sırtı dağa dayalı. Altından lav göle akıyor, köy sağlam. Yine üst 420 piksel. | `titan.png` | [GateScreen.cs:89](../src/RetroRpg.Game/Screens/GateScreen.cs#L89) |
| `village-lost.png` | 2 | A | Süre doldu | Okul, ocak ve kule lavın içinde. Önde Rhea’nın arkası dönük, elinde halat. | `exile.png` | [AshHighlands.cs:196](../src/RetroRpg.Core/Story/AshHighlands.cs#L196) |
| `rhea-rope.png` | 2 | A | Süre doldu, Rhea geride kaldı | Sal gölün ortasında. Uzaktaki iskelede Rhea tek başına halata asılmış, arkasında köye inen lav. | `return.png` ilk kare | [AshHighlands.cs:196](../src/RetroRpg.Core/Story/AshHighlands.cs#L196) |
| `empty-pier.png` | 2 | A | Boş iskele<br>`ash-pier` | Karşı kıyı, gri sabah. Orvek kopuk halatı dizine koymuş, Finn açık defterle yanında. | `return.png` yakın plan | [AshHighlands.cs:186](../src/RetroRpg.Core/Story/AshHighlands.cs#L186) |
| `rhea-pay.png` | 2 | A | Rhea’yla hesap<br>`ash-pay` | Akşam iskelesi, arkada ayakta duran köy. Rhea para kesesini uzatıyor. | `ferry.png` | [AshHighlands.cs:173](../src/RetroRpg.Core/Story/AshHighlands.cs#L173) |
| `kiln-cooled.png` | 3 | B | “Ocağı ağır ağır soğut”<br>`ash-kiln`<br>seçim: `cool` | Gece. Ocağın kapağı neredeyse kapalı, içeride tek kor. Vesper oyuncunun koluna cam bir kalkan bağlıyor. | giriş resmi | [AshHighlands.cs:109](../src/RetroRpg.Core/Story/AshHighlands.cs#L109) |
| `kiln-cracked.png` | 3 | B | “Kovayı dök”<br>`ash-kiln`<br>seçim: `bucket` | Ocak boydan boya çatlamış, her yer buhar. Boş kova yerde. Vesper elini çatlağa koymuş. | giriş resmi | [AshHighlands.cs:111](../src/RetroRpg.Core/Story/AshHighlands.cs#L111) |
| `tower-stones.png` | 3 | B | “Zincirin yerine taş as”<br>`ash-tower`<br>seçim: `stones` | Dört değirmen taşı halatın ucunda asılı. Orvek çayını iki eliyle tutuyor, taşlara bakıyor. | giriş resmi | [AshHighlands.cs:118](../src/RetroRpg.Core/Story/AshHighlands.cs#L118) |
| `tower-chain.png` | 3 | B | “Zinciri hemen sök”<br>`ash-tower`<br>seçim: `trap` | Bendin dibi, arkada yük hattının sepeti. Orvek zinciri dev ayağın bileğine doluyor. Dev bir gözünü aralamış, ona bakıyor. | giriş resmi | [AshHighlands.cs:120](../src/RetroRpg.Core/Story/AshHighlands.cs#L120) |
| `school-plan.png` | 3 | B | “Resimleri tek tek indir”<br>`ash-school`<br>seçim: `plan` | Duvarda ortaya çıkan eski kanal planı. Çocuklar balık resimlerini kucaklarında taşıyor. | giriş resmi | [AshHighlands.cs:127](../src/RetroRpg.Core/Story/AshHighlands.cs#L127) |
| `school-scraped.png` | 3 | B | “Duvarı kazı”<br>`ash-school`<br>seçim: `scrape` | Yarı dökülmüş duvar, yerde boya parçaları ve balık kuyrukları. Finn kollarını kavuşturmuş. | giriş resmi | [AshHighlands.cs:129](../src/RetroRpg.Core/Story/AshHighlands.cs#L129) |

### 3 · İade Adresi · Buzul Manastırı

- **Klasör:** `assets/final-production-v6/story/cinematics/glacier-monastery`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Yrsa ve kuzgun `post.png` · Bram `oven.png` · Ylva `grave.png` · Edrik `bell.png` · dev `beast.png`
- **Denetim:** `--glacier`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `kael-found.png` | 1 | A | Ak Ayaz kazanılınca<br>`post-found` | Çatlamış buzun içinde genç bir kurye. Yrsa dizlerinin üstünde, yüzünü elleriyle kapatmış. Kan yok. | `thaw.png`, başka anın resmi | [GlacierMonastery.cs:102](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L102) |
| `avalanche.png` | 1 | A | Çan çaldı<br>`post-avalanche` | Köyün önünde kollarını açmış dev, kar üstünde ikiye bölünüyor. Kule yıkılıyor. | `beast.png` ilk kare, başka anın resmi | [GlacierMonastery.cs:134](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L134) |
| `night-map.png` | 1 | A | Üç zarf ekranı<br>`post-desk` | Gece, karlı köy kuşbakışı. Işığı yanan üç yer: fırın, mezarlıktaki ateş ve çan kulesi. Köprüde iri bir gölge. **Üst 370 piksel görünür**, altını panel kapatıyor. | `01-03` odasının arka planı | [PostDeskScreen.cs:95](../src/RetroRpg.Game/Screens/PostDeskScreen.cs#L95) |
| `fallen-tower.png` | 2 | A | Susan kule<br>`post-tower` | Karın içinde yan yatmış çan. Yrsa elinde açık kırmızı mumlu mektup tutuyor. | `reply.png` | [GlacierMonastery.cs:139](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L139) |
| `blank-letter.png` | 2 | A | Boş zarf<br>`post-letter` | Soba ışığı. Oyuncunun eldivenli elleri mektubu tutuyor, köşesinde un lekesi. Yazı yerine soluk çizgiler. | `reply.png` | [GlacierMonastery.cs:117](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L117) |
| `oven-ledger.png` | 3 | B | “Defteri kurut”<br>seçim: `book` | Açık sandık. Bram ıslak defterin sayfalarını ateşe tutuyor. | `oven.png` | [GlacierMonastery.cs:80](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L80) |
| `grave-empty.png` | 3 | B | “Adsız taşı sor”<br>seçim: `stone` | Atkılı taşın yanında karı temizlenmiş, yazısız ikinci taş. Ylva küreğine dayanmış. | `grave.png` | [GlacierMonastery.cs:84](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L84) |
| `bell-silent.png` | 3 | B | “Sessizliği dinle”<br>seçim: `quiet` | Dili bezle sarılı çan. Edrik ve oyuncu korkulukta, uzakta köprü. Oyuncunun yüzü görünmüyor. | `bell.png` | [GlacierMonastery.cs:89](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L89) |
| `bell-clapper.png` | 3 | B | “Tokmağı al”<br>seçim: `brass` | Edrik pirinç tokmağı uzatıyor, arkasında dilsiz çan. | `bell.png` | [GlacierMonastery.cs:90](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L90) |
| `ledger-sign.png` | 3 | B | Köprüdeki dev, uydurma ad<br>`post-guard`<br>seçim: `sign` | Dev eğilmiş, Yrsa’nın tuttuğu açık deftere bakıyor. | `beast.png` | [GlacierMonastery.cs:164](../src/RetroRpg.Core/Story/GlacierMonastery.cs#L164) |

### 4 · Yokuş Yukarı Uçulur · Ayazçam Geçidi

- **Klasör:** `assets/final-production-v6/story/cinematics/frostpine-pass`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Haldor ve Çığ `start.png` · Freya `wing.png` · Fırtınapençe `mother.png`
- **Denetim:** `--frostpine`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `hunter-camp.png` | 1 | A | Kapıdaki Ok<br>`pine-camp` | Gece, geçidin altında kamp ateşi. İki avcı, kürkler ve dayalı yaylar. Avcıbaşı ateşe odun atıyor. | `runway.png`, boş karlı yamaç | [FrostpinePass.cs:92](../src/RetroRpg.Core/Story/FrostpinePass.cs#L92) |
| `scarf-in-snow.png` | 1 | A | Çığ’ın atkısı<br>`pine-shot` | Karda yalnız kırmızı atkı. Haldor diz çökmüş. Yavru görünmüyor. | `start.png` üçüncü kare, yavru hâlâ görünüyor | [FrostpinePass.cs:122](../src/RetroRpg.Core/Story/FrostpinePass.cs#L122) |
| `matriarch-falls.png` | 2 | A | Fırtınapençe yenilince<br>`pine-fallen` | Anaç sisin içine süzülüyor. Kenarda Çığ, sırtı bize dönük. | `mother.png` ilk kare | [FrostpinePass.cs:154](../src/RetroRpg.Core/Story/FrostpinePass.cs#L154) |
| `arrowhead.png` | 3 | B | “Ok ucunu ateşin yanına bırak”<br>`pine-camp`<br>seçim: `arrow` | Avcıbaşının avucunda küçük ok ucu. Yüzü ateşe değil, uca dönük. | kamp resmi | [FrostpinePass.cs:94](../src/RetroRpg.Core/Story/FrostpinePass.cs#L94) |
| `wing-stitched.png` | 3 | B | “Oku çıkar”<br>seçim: `stitch` | Freya kanadı dikiyor. Çığ önlüğünü ısırmış. Masada ok ucu. Kan görünmüyor. | `wing.png` | [FrostpinePass.cs:85](../src/RetroRpg.Core/Story/FrostpinePass.cs#L85) |
| `flag-ribbons.png` | 3 | B | “Bayrakları iple”<br>seçim: `ribbon` | Gece karı. Freya fenerle bir bayrağa kırmızı ip bağlıyor. | `wing.png` | [FrostpinePass.cs:86](../src/RetroRpg.Core/Story/FrostpinePass.cs#L86) |
| `caught-midair.png` | 3 | B | “İpi bırak”<br>`pine-guard`<br>seçim: `launch` | Uçurumun altı. Anaç yavruyu ipinden yakalıyor, kırmızı atkı dalgalanıyor. | `mother.png` | [FrostpinePass.cs:132](../src/RetroRpg.Core/Story/FrostpinePass.cs#L132) |
| `carried-together.png` | 3 | B | “Birlikte atla”<br>`pine-guard`<br>seçim: `leap` | Anaç, ipin ucunda Çığ ve ona tutunan oyuncu. Altta kulübe. Oyuncunun yüzü görünmüyor. | `mother.png` | [FrostpinePass.cs:133](../src/RetroRpg.Core/Story/FrostpinePass.cs#L133) |

### 5 · Güneşi Kiraya Veren Adam · Fenerli Maden

- **Klasör:** `assets/final-production-v6/story/cinematics/lantern-spur`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Kristal Ana ve yuva `web.png` · Nixie `rent.png`, `sun.png`
- **Denetim:** `--lantern`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `hatch-falls.png` | 2 | A | Gevşeyen halat<br>`lamp-fallen` | Kuyunun dibinde düşmüş demir kapak, kopuk ipek halat. Yarım bir güneş ışığı. Nixie defterini tutuyor. Ölen işçi görünmez, yalnız bareti. | `web.png` ilk kare | [LanternSpur.cs:110](../src/RetroRpg.Core/Story/LanternSpur.cs#L110) |
| `nest-burned.png` | 2 | A | Dördüncü öğle<br>`lamp-burned` | Yanmış yuva, kırık altı ayna. Nixie küllerin yanında diz çökmüş, tozda sekiz nokta. | `web.png` ikinci kare, sağlam yuva | [LanternSpur.cs:133](../src/RetroRpg.Core/Story/LanternSpur.cs#L133) |
| `dark-mine.png` | 2 | A | Karanlık madene dönüş<br>`lamp-dark` | Boş meydan, tek fener, kapıda duran bir saat. | `rent.png` son kare | [LanternSpur.cs:149](../src/RetroRpg.Core/Story/LanternSpur.cs#L149) |
| `notebook.png` | 3 | B | Kristal Ana, gizli yol<br>`lamp-guard`<br>seçim: `silk` | Dev örümcek bir ayağını mürekkebe batırmış, Nixie’nin açık defterine basıyor. | `web.png` | [LanternSpur.cs:92](../src/RetroRpg.Core/Story/LanternSpur.cs#L92) |

### 6 · Mühür Kimde? · Akhuş Köprüsü

- **Klasör:** `assets/final-production-v6/story/cinematics/birch-ford`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Mabel ve kaz Müfettiş Paşa `seal.png`
- **Denetim:** `--birch`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `coffin.png` | 1 | A | Tabut sahnesi | Köprüde siyahlı iki adam ve bir tabut. Altından koyu bir damla sızıyor, kaz onu kokluyor. Resmin altındaki y=450–505 bandına üç düğme biner. | `retire.png` ilk kare, tabut yok | [BirchFord.cs:129](../src/RetroRpg.Core/Story/BirchFord.cs#L129) |
| `bridge-fire.png` | 2 | A | Köprünün altındaki duman<br>`ford-fire` | Akşam, köprünün ayakları arasından yükselen kara duman. Kaz çatıda kanat çırpıyor. | `seal.png` üçüncü kare | [BirchFord.cs:146](../src/RetroRpg.Core/Story/BirchFord.cs#L146) |
| `clerk.png` | 2 | A | Hesap günü<br>`ford-verdict` | Baronun kâtibi deftere eğilmiş, Mabel karşısında, kaz sayfayı çeviriyor. | `seal.png` son kare | [BirchFord.cs:158](../src/RetroRpg.Core/Story/BirchFord.cs#L158) |
| `hat.png` | 3 | B | Yangının sabahı<br>`ford-fire`<br>seçim: `hat` | Kıyıda küçük memur şapkası, arkada ortası çökmüş köprü. | duman sahnesi | [BirchFord.cs:148](../src/RetroRpg.Core/Story/BirchFord.cs#L148) |

### 7 · Suyun Altındaki Çan · Saz Bentleri

- **Klasör:** `assets/final-production-v6/story/cinematics/saz-bentleri/v2`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Klasördeki `can-*.png` kareleri. Çan ve halkalar `can-choice.png`
- **Denetim:** `--bell`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `can-late.png` | 1 | A | Çark durdu<br>`bell-late` | Duran değirmen çarkı, içeride suya dönük iki boş sandalye. | `can-choice.png`, sağlam çan | [BellQuest.cs:212](../src/RetroRpg.Core/Story/BellQuest.cs#L212) |
| `can-blue.png` | 1 | A | Yanlış halka<br>`bell-wrong` | Kırık halka ve suya düşen mavi kurdele. Milo elini boğazına koymuş. | `can-choice.png`, iki halka da sağlam | [BellQuest.cs:178](../src/RetroRpg.Core/Story/BellQuest.cs#L178) |
| `can-dive.png` | 3 | B | Batık atölye<br>`bell-prepare`<br>seçim: `recover` | Su altında çamura gömülü tezgâh, üstünde tokmağın iki parçası. | `can-choice.png` | [BellQuest.cs:122](../src/RetroRpg.Core/Story/BellQuest.cs#L122) |

### 8 · Son Un Arabası · Yeşilgeçit

- **Klasör:** `assets/final-production-v6/story/cinematics/flour-cart/pixel`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Değirmen `mill.png` · Marta `bread.png`, `inn.png`
- **Denetim:** `--flour-cart`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `sacks.png` | 2 | A | Üç yığın<br>`flour-sacks` | Ambarın içi. Kapının yanında, duvar dibinde ve rafta üç ayrı çuval yığını. Rafta bembeyaz un, tek tük mor kırıntı. | `mill.png` son kare | [FlourCartQuest.cs:88](../src/RetroRpg.Core/Story/FlourCartQuest.cs#L88) |
| `ledger.png` | 3 | B | Ücreti veresiyeye say<br>`flour-bread`<br>seçim: `share` | Marta defterde satırların üstünü çiziyor. | `bread.png` | [FlourCartQuest.cs:110](../src/RetroRpg.Core/Story/FlourCartQuest.cs#L110) |

### 9 · Evimiz Dün Buradaydı · Kökiskele

- **Klasör:** `assets/final-production-v6/settlements/life`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Meydan `roots-square.png`, kasaba `../roots.png`
- **Denetim:** `--roots`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `roots-night.png` | 2 | A | Üçüncü gece<br>`kok-night` | İki kök duvarı meydanda birleşiyor, insanlar kayıklara koşuyor. | canlı harita (`Map`, `LiveMap`) | [RootsQuest.cs:285](../src/RetroRpg.Core/Story/RootsQuest.cs#L285) |
| `roots-hat.png` | 2 | A | Kasabanın payı<br>`kok-wage` | Fen’in annesi içi bozuk para dolu bir balıkçı şapkası uzatıyor. | `roots-square.png` | [RootsQuest.cs:280](../src/RetroRpg.Core/Story/RootsQuest.cs#L280) |

### 10 · Üçüncü Kıtayı Kim Söyledi? · Fener Koyu

- **Klasör:** `assets/final-production-v6/echoes`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Gemi ve deniz `naerys.png`
- **Denetim:** `--echoes`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `tobin.png` | 2 | A | Denizde bir kişi<br>`verse-overboard` | Gece denizi, küpeşteden atılan ip, suda bir el. | `naerys.png` | [ThirdVerse.cs:78](../src/RetroRpg.Core/Story/ThirdVerse.cs#L78) |

### 11 · Babamın Evi · Arduvaz

- **Klasör:** `assets/final-production-v6/rooms/06`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Ev ve pervaz `boy-bg.png`
- **Denetim:** `--echoes`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `house-fire.png` | 2 | A | Kapıya asılan hüküm<br>`house-fire` | Yanan ev, dışarı uzatılan kapı pervazı, üstünde boy çizgileri. | `boy-bg.png` | [FathersHouse.cs:66](../src/RetroRpg.Core/Story/FathersHouse.cs#L66) |

### 12 · Yoldaş görevleri · Edda ve Yurien

- **Klasör:** `assets/final-production-v6/rooms/06`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Yüzler ayrı çizilir, arka planda onları tekrar etme
- **Denetim:** `--companions`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `quay.png` | 2 | A | Rıhtımdaki imza | Kalabalık rıhtım. Üç kızıl saçlı genç balyaları deftere yazıyor. Yüzleri uzak ve belirsiz kalsın. | `liman-bg.png`, liman bürosu | [CompanionQuests.cs:72](../src/RetroRpg.Core/Companions/CompanionQuests.cs#L72) |
| `bottles.png` | 2 | A | Kilitlenmeyen kapı<br>`companion-bottle-reeds` | Masada yan yana iki aynı şişe, mantarları kapalı. Arkada yatakta hasta bir genç. | `fen-bg.png` | [CompanionQuests.cs:173](../src/RetroRpg.Core/Companions/CompanionQuests.cs#L173) |

### 13 · Adını Unutanlar · mor bölge

- **Klasör:** `assets/final-production-v6/story/cinematics/erased-people`
- **Boy:** 800×540
- **Örnek alınacak resimler:** Kamp: `main-story/pixel/06-corrupted-region-v1` kareleri. **Klasör yok, sen açacaksın.** Ana hikâye klasörüne dosya ekleme
- **Denetim:** `--quest-scenes`

| Dosya | Öncelik | Tür | Ne zaman görünür | Resimde ne var | Şu anki resim | Kod |
|---|---|---|---|---|---|---|
| `camp-woman.png` | 2 | A | Kadınla konuşma<br>`names-woman` | Kucağında eski bir koyun postu tutan kadın, parmakları dikişlerin üstünde, gözleri boş. | kampın genel resmi | [ErasedPeople.cs:93](../src/RetroRpg.Core/Story/ErasedPeople.cs#L93) |
| `camp-man.png` | 2 | A | Adamla konuşma<br>`names-man` | Zayıf bir adam avuçlarını yukarı açmış. Avuçlarında eski halat yanıkları belli oluyor. | kampın genel resmi | [ErasedPeople.cs:93](../src/RetroRpg.Core/Story/ErasedPeople.cs#L93) |
| `camp-child.png` | 2 | A | Çocukla konuşma<br>`names-child` | Ateşten uzakta oturan küçük bir kız. Bileğinde yün ip bağlı, uzaktaki kadına bakıyor. | kampın genel resmi | [ErasedPeople.cs:93](../src/RetroRpg.Core/Story/ErasedPeople.cs#L93) |

## 2.5 Yerel görevler

**Portre üretme.** Projede hazır 264 yüz var: `characters/face-variants-v1/<ırk>/portraits/<female|male>/`, 256×256 ve saydam zeminli. On bir ırkın her birinde 12 kadın, 12 erkek yüzü bulunur. Aşağıdaki 18 kişiye buradan yüz seçmek yeter. Dunn ve Ilyra'nın yüzleri de bu klasörden geliyor.

| Kişi | Irk klasörü | İşi | Yer | Görev | Metinde geçen cinsiyet |
|---|---|---|---|---|---|
| Osric Pell | `human` | Alacak toplayıcısı | Yeşilgeçit | Küpteki Kira | belirtilmemiş |
| Saelith Orne | `elf` | Köprü kökü gişecisi | Kökiskele | Köprünün İki Gişesi | belirtilmemiş |
| Fenwick Dindle | `gnome` | Karşı ağırlık gişecisi | Kökiskele | Köprünün İki Gişesi | belirtilmemiş |
| Murga Dath | `half-orc` | Drakmorlu ocak tüccarı | Arduvaz | İki Sözleşme | belirtilmemiş |
| Corvane Hask | `human` | Tek ayakkabı kaçakçısı | Altın Liman | Mühürsüz Sandık | belirtilmemiş |
| Tikka Brasswhistle | `gnome` | Kalıp oymacısı | Fenerli Maden | Sahte Işık Fişi | belirtilmemiş |
| Wren Sallow | `half-elf` | Gece kayıkçısı | Saz Bentleri | Gece Kesilen Ağ | belirtilmemiş |
| Rahibe Maelis | `human` | Gezgin Nymera rahibesi | Buzul Manastırı | Sandalyede Kim Oturacak | kadın |
| Marrow Quill | `half-elf` | Emekli koy kılavuzu | Fener Koyu | Yer Değiştiren Şamandıra | erkek |
| Ilario Penn | `half-elf` | Batık yağmacısı | Mercan Köprüleri | Gelgitin Altı Saati | erkek |
| Joss Arden | `human` | Kaçak kervan muhafızı | Ayazçam | Deftere Yazılan Adam | erkek |
| Thaeron Mossway | `elf` | Ot yetiştiricisi | Kökiskele | Çamurlu Ayaklar | belirtilmemiş |
| Aldous Merrin | `human` | Demir tüccarı | Kızılburç | Dört Tabaklık Savaş | belirtilmemiş |
| Urzha Keld | `half-orc` (ork için ayrı klasör yok) | Kharzug elçisi | Yelhisar | On İkinci Sandalye | belirtilmemiş |
| Halvard Grehn | `human` | Eski muhafız komutanı | Yelhisar | Ödenmemiş Muhafızlar | belirtilmemiş |
| Ysmere Talloch | `elf` | Emekli ot toplayıcısı | Fener Koyu | Yılda Bir Açan Çiçek | belirtilmemiş |
| Caldris Venn | `half-elf` | Eski posta taşıyıcısı | Altın Liman | Kırmızı İplikli Mektuplar | belirtilmemiş |
| Crispin Loame | `human` | Arsa simsarı | Yeşilgeçit | Eşeğe Kalan Ev | belirtilmemiş |

Yerel görev ekranı bugün bu kişilerin yüzünü çizmiyor. Yüzleri göstermek ayrı bir arayüz işidir, başlamadan kullanıcıya sor.

**Beş sahne resmi isteğe bağlı.** Bu görevler kasaba görünümüyle açılıyor ve aksayan bir yer yok. Oyunda bu resimleri gösterecek bir yer de henüz yok. Yukarıdakiler bitmeden başlama.

- **Klasör:** `assets/final-production-v6/story/cinematics/local-quests` (yok, sen açacaksın)
- **Boy:** 800×540

| Dosya | Görev | Resimde ne var |
|---|---|---|
| `broken-bridge.png` | Çatlayan Kiriş | Ortası çökmüş köprü, suda yan yatmış hasat arabası. |
| `dike-overflow.png` | Çamurlu Ayaklar | Gece, setin üstünden akan su, çatılara çıkan aileler. |
| `dry-spring.png` | Kabukların İzinde | Çatlamış çamur, deve izleri, ters dönmüş kabuk. |
| `last-course.png` | Dört Tabaklık Savaş | Uzun masa, kapalı kapılar, bal tabağının yanında dizili kâğıtlar. |
| `eleven-inks.png` | Kırmızı İplikli Mektuplar | Çatı katında bir masa, üstünde etiketli on bir şişe ve kırmızı ip. Etiketlerin yazısı okunmasın. |

## 2.6 Bitince denetle

Her görsel için:

1. Dosya adı, klasörü ve boyu tabloyla aynı.
2. Bağlandığı sahnede açılıyor. Yalnız dosyaya değil, denetimin çektiği ekran görüntüsüne bak.
3. Çıktı klasöründeki `missing.log` ve `text-overflow.log` boş.

```powershell
$qa = Join-Path $PWD ('qa/gorsel-' + (Get-Date -Format yyyyMMdd-HHmmss))
dotnet build src/RetroRpg.Game -c Release -o "$qa/bin"
Start-Process "$qa/bin/RetroRpg.Game.exe" -ArgumentList "--frostpine `"$qa/frostpine`"" -Wait
Get-ChildItem "$qa/frostpine" -Filter *.log | Select-Object Name, Length
```

`--frostpine` yerine başka bir kip yazabilirsin:

- **`--quest-scenes`** A türündeki yan görev sahnelerinin çoğunu tek seferde açar (`olay-<sahne kimliği>-1.png`). İşe bununla başla.
- **Üç kapak ekranı** yalnız `--ash-highlands` içinde (`gates-*.png`), **üç zarf ekranı** yalnız `--glacier` içinde (`desk-*.png`) çıkar.
- **Yoldaş sahneleri** `--companions` içindedir (`sahne-companion-*.png`).
- **B türü sonuç resimleri** bölge kiplerinde `sonuc` ya da `result` adıyla çıkar. Orada göremediğin seçimi oyunda açıp gözünle doğrula.

Sonunda bütün testleri çalıştır:

```powershell
dotnet run --project tests/RetroRpg.Tests -c Release
```

Hepsi temizse `.\tools\Update-Desktop.ps1` ile masaüstünü güncelle ve kullanıcıya hangi görsellerin eklendiğini yaz.
