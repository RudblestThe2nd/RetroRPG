# Yerleşim durumlarının görsel planı

Bu belge üretim taslağıdır. Yeni görsel üretilmedi, oyuna katman eklenmedi. Üretim satırları `local-prompts.csv`, sayılar `settlement-rules.json` içindedir.

## 1. Üretim kuralları

- **Ölçü:** `sourceWidth` ve `sourceHeight` tek karenin ölçüsüdür. Hareketli parçada kareler yan yana dizilir.
- **Harita:** Yeşilgeçit resmi 1024 × 896, öteki 17 resim 896 × 784 pikseldir. Hepsi oyunda 800 × 700 alana çizilir.
- **Anchor:** `taban;harita:x,y;est` biçimindedir. `map1024` Yeşilgeçit’in kaynak ölçüsü, `map512` kodun 512 × 448 önizleme ölçüsüdür. Bölge resimlerinde önizleme birimi 1,75 ile çarpılır. `est` değerin haritaya bakarak yapılmış tahmin olduğunu gösterir. Bütün ölçü ve konumlar tahmindir.
- **Piksel yoğunluğu:** Mevcut haritalarda tam sayı katlı düzenli bir piksel ızgarası yok. Üretilen parça ızgaraya değil, harita kesitinin yanına konup karşılaştırılmalı.
- **Hız:** Harita çizimi saniyede 20 adım sayıyor. Bu yüzden hızlar 4 ve 5 kare/sn seçildi, her kare 5 ya da 4 adım kalır.
- **Çıktı:** Şeffaf PNG. Model alfa üretemezse düz `#FF00FF`, pembe ve mor ağırlıklı haritalarda `#00FF00` arka plan kullanılır. Arka plan temizlenince kenarda renk halkası kalmamalı.
- **Sabit gövde:** Direk, baca, araba ve bina durağan katmandır. Yalnız kumaş, duman, alev, su üstündeki cisim ve hayvan hareket eder.
- **Yazı yok:** Ad ve sayı taşıyan nesnelerde okunmaz çizgi kullanılır. Gerçek metni oyun yazar.

**Tetik yazımı:** `quest:<görev>=<sonuç>|<sonuç>`, `event:<olay>`, `state:<değer>>=start+8`, `days>=n`, `time:night`. `AND` önce, `OR` sonra değerlendirilir. `days`, görevin bitişinden sayılır. Bunlar plan notudur, motorda bu yazımı okuyan bir çözümleyici yok.

## 2. Üç ayrı katman türü

| Tür | Ne zaman görünür | Ne zaman kalkar |
|---|---|---|
| Kalıcı sonuç | Görev belirtilen sonuçla bitince | Kalkmaz |
| Süreli olay | Dünya olayı `active` iken | Olay bitince ya da emekli olunca |
| Durum ipucu | Değer başlangıçtan belirgin ayrılınca | Değer geri dönünce |

Çizim sırası: harita resmi, zemin ve arka katmanlar, öndeki bina maskesi, mevcut su ve bayrak hareketi, yürüyen kişiler, gece karartması, ışıklar, parçacıklar.

## 3. Yeşilgeçit

### Han avlusu

| Durum | Görünüm | Satır |
|---|---|---|
| `living-upper-road-arrivals` sürüyor | Dolu avlu, çamaşır | `gf-yard-wagons-all`, `gf-yard-laundry` |
| `on-the-list` | Aynı dolu avlu | Aynı satırlar |
| `wagons-ready` | Beş araba gitmiş, altısı kalmış | `gf-yard-wagons-six`, `gf-yard-laundry` |
| `fallow-settled`, `oven-row` | Avlu boş | Yok |
| `abandoned` | Olay sürüyorsa dolu, bitince boş | Aynı satırlar |

Han ile değirmen arasındaki boşluk yaklaşık 85 piksel geniş. On bir araba sığmaz. İki araba dolu avluyu, bir araba altı arabayı temsil eder. Kesin sayı metinde kalır.

### Tarla · yalnız `fallow-settled`

| Gün | Satır | Görünüm |
|---|---|---|
| 0–2 | `gf-fallow-d00` | Altı çadır, kereste ve taş yığını |
| 3–6 | `gf-fallow-d03` | Altı temel, ilk direkler |
| 7–13 | `gf-fallow-d07` | Yarım duvarlar, açık çatılar |
| 14–20 | `gf-fallow-d14` | Altı ev, birinin kapısı alçak |
| 21 ve sonrası | `gf-fallow-d21` | Bahçe, çit, çamaşır |

Her gün için yalnız en yüksek uygun aşama çizilir. Aşamalar motordaki metinle aynı sınırları kullanır.

Önerilen yer sol üstteki çitli tarladır. Altı ev buraya ancak çiftçi evinin yarısından küçük boyda sığar. İlk denemede ölçek kötü durursa evler ayrı bir tarla görünümüne taşınmalı, haritada yalnız çatılar kalmalı.

Çiftçi evinin çatısı tarlanın önündedir. Mevcut resimden `07-01` kapı sınırıyla kesilmiş bir maske gerekir. Bu maske modelle üretilmez.

Alçak kapı Kül Yaylası’nda çocukların söveye yetişmesi için kurulan bir ev âdetidir. Altı evden yalnız birinde bulunur. Bütün aileler aynı halktanmış gibi gösterilmez.

### Fırın · yalnız `oven-row`

- `gf-oven-second-chimney`: yayladan sökülüp getirilen ince, isli baca. Üstünde okunmayan çentikler var.
- `gf-oven-row-homes`: fırının sırtını paylaşan iki dar ev.
- `gf-oven-window-glow`: gece karartmasından sonra çizilen pencere ışığı.
- `shared-chimney-smoke`: ikinci bacanın dumanı. Marta’nın bacasının dumanını kod zaten çiziyor.

`fallow-settled` ile `oven-row` aynı `living:upper-families=settled` bayrağını yazar. Görsel bu bayrağa değil, görevin sonucuna bağlanmalı.

### Eşeğe Kalan Ev

`gf-barnaby-idle` üç sonuçta ortak kullanılır. `house-opened` dalında boynuna `gf-barnaby-key` eklenir. `sold-fairly` dalında Barnaby katmanı yerine `gf-eared-fountain` görünür. Wendel’in evi haritada işaretli değil, bu yüzden ev için katman önermedim.

### Mevcut çizimle çakışmalar

- **Kapalı fırın:** `flour:bread` yokken kod kepenk çizer, dumanı ve ışığı kapatır. `oven-row` aynı anda oluşabilir. Öneri: iki bacada da duman çizme, yeni evler görünsün, fırın kapısı kapalı kalsın.
- **Metin farkı:** Görevde Marta ekmek pişiriyor ama görevin başlangıcı fırının açık olmasını istemiyor. Karar entegrasyona kalıyor.
- **Gece:** Yeni gövdeler karartmadan önce, pencere ve fener ışıkları sonra çizilmeli.
- **Tıklama:** Kapı sınırları değişmez. Yeni katmanlar tıklanmaz. Arabalar hanın yan basamağına yakındır, ilk yerleştirmede kontrol edilmeli.
- **Yürüyenler:** Doğu ve batı köylü yolları açık kalmalı. Barnaby ile meydan ipi bu yollara yakındır.
- **Kepenk karışıklığı:** Düşük refah için tahta kepenk kullanılmamalı, oyuncu bunu kapalı fırın sanır.

## 4. Öteki 17 yerleşim

| Yerleşim | Kalıcı sonuç | Süreli olay | Korunacak yerel çizgi |
|---|---|---|---|
| Kızılburç | Örtülü makine, açık demir satışı | Demir siparişi için yeni resim gerekmez | Kırmızı çatı, gri sur, iki komutanın ortak anıtı |
| Yelhisar | Kış otlağında atlar, yol bayrağı, kervan arabası | At pazarında otlaktaki atlar yeniden kullanılır | Mavi bez, koyu ahşap, altın bozkır |
| Vaha Pazarı | Bakır ayna ya da yol kandili, çırak tezgâhı | Kum yığını Tuz Yolu satırından | Kumtaşı, turkuaz çini, dövme bakır |
| Altın Liman | Adlar taşı, harita panosu, öz sandıkları | Kayıkçı durgunluğu metinde kalır | Yeşil kiremit, beyaz taş, pirinç |
| Kökiskele | Set, sulu mahalle, iki kilitli kutu | Acı kökün sararması yakın planda gösterilir | Canlı kök ile perçinli demir yan yana |
| Akhuş Köyü | Yeni kiriş ya da banklı yaya köprüsü | Köprü direği, düğün sofrası | Huş, saman çatı, kırmızı panjur, oyma kaşık |
| Sazlık Köyü | Tütsü sehpası, kabak işaretleri | Kesik ağlar | Saz çatı, ahşap iskele, asılı ağ |
| Tuz Yolu | Kabuklu yol işareti | Kum yığını | Pembe taş, kemerli avlu, ortak kuyu |
| Arduvaz | Merdivene inen gün ışığı, madenci vagonu | Gerekmez | Mavi taş, turuncu ocak, iki ailenin aynı bacası |
| Fenerli Maden | Ad duvarı, derslik kandili | Gerekmez | Bakır, camgöbeği ışık, mor kristal |
| Kül Yaylası | Saklanan eski söve | Gerekmez | Bacadaki ad, cam boncuk, alçak kapı |
| Buzul Manastırı | İki eşit sandalye | Gerekmez | Karlı çatı, çan, sıcak revak |
| Ayazçam Geçidi | Dokuz yol feneri | Mevcut kar yoğunluğu artırılabilir | Çam ev, taş işaret, yanan soba |
| Saz Bentleri | Un çuvalları, dönen çark | Un kuyruğunda aynı çuvallar | Bent taşı, kayık, geceleri sessizlik |
| Mercan Köprüleri | Aç gelene ayrılan iskemle | Gerekmez | Turuncu çatı, düğümlü ip, taş köprü |
| Fener Koyu | Çanlı şamandıra | Yağ azalınca kodda daha sönük fener | Şapel, boş levhalar, dönen ışık |
| Kızıl Su Kemeri | Kabuk izli kil levha | Kum yığını Tuz Yolu satırından | Kırmızı taş, iki defter evi, ince kanal |

Kökiskele’de `houses-moved` ve `bed-saved` aynı su altı katmanını kullanır. Aradaki fark halk metninde anlatılır. Haritadaki altı bina ayakta kalır, batan kırk ev kadraj dışındaki aşağı mahalledir.

### Hikâyeye bağlı mevcut durumlar

- **Saz Bentleri:** Haritadaki çark yalnız `bell:drained` ile duruyor. `bell:closed` değirmeni kapatır ama çark dönmeye devam eder. Yeni kural `bell:closed` iken çarkı durdurmalı, `orhan-teaches` ve `village-turns` sonucunda yeniden döndürmeli. `bell:drained` her zaman öncelikli kalmalı.
- **Kül Yaylası:** `ash:ending=spill` sonunda lav sokaklara akıyor ve aileler tahliye ediliyor. Harita resmi ise köyü aynı gösteriyor. Bu durumda Kül Yaylası’na refah veya kutlama katmanı çizilmemeli.
- **Fenerli Maden ve Arduvaz:** `lamp:end=silk` ışını, maden temizliği de ocak ışığını değiştiriyor. Yeni ışıklar bunların üstüne parlaklık eklememeli.
- **İsimsiz yol yerleşimleri:** Aynı harita resimleri başka duraklarda da kullanılıyor. Yeni katmanlar yalnız `TownKey` doluyken çizilmeli.

## 5. Dört değerin ipuçları

Öneri: Değer başlangıçtan en az 8 ayrıldığında ipucu göster. Yalnız 30 ve 70 gibi sabit sınırlar kullanılırsa bugünkü içerikte birçok değişim hiç görünmez.

| Değer | Düşük | Yüksek |
|---|---|---|
| Refah | Boş tezgâh, az yük | Dolu çuval, sandık ve odun |
| Güvenlik | Sönük yol feneri, ip çekilmiş geçit | Yanan fener, onarılmış korkuluk |
| Nüfus | Daha az pencere ışığı ve yürüyen | Çamaşır, oyuncak, ek pencere ışığı |
| Memnuniyet | Boş ortak sofra, süpürülmemiş yaprak | Sade bez ip, dolu ortak sofra |

Yıkık ev, çöp yığını ya da silahlı nöbetçi genel ipucu olarak kullanılmaz. Bir değer düşükken halkın suçlu, tembel veya tehlikeli olduğu izlenimi verilmez.

| Mimari grup | Yerleşimler | Ortak malzeme |
|---|---|---|
| Ahşap ve saman | Yeşilgeçit, Akhuş, Sazlık, Saz Bentleri | Çuval, sepet, bez, kandil |
| Taş kale ve ova | Kızılburç, Yelhisar | Sandık, araba, sancak direği |
| Çöl | Vaha, Tuz Yolu, Kızıl Su Kemeri | Testi, gölgelik, bakır, kandil |
| Su kıyısı | Kökiskele, Altın Liman, Mercan, Fener Koyu | İp, fıçı, kayık küreği, fener |
| Dağ ve yeraltı | Arduvaz, Fenerli Maden, Kül Yaylası, Buzul, Ayazçam | Kömür sepeti, metal kandil, battaniye |

Gövde ortak kalabilir, renk ve malzeme yerel resme uyarlanır. Yeşilgeçit’te yalnız refah, nüfus ve memnuniyetin yüksek hâli bugünkü sonuçlarla +8’e ulaşıyor. CSV’de bu üçü var. Diğer ipuçları için pencere ışığı, mevcut lambalar ve yürüyen sayısı önce kodla denenmeli.

## 6. Dünya olayları

| Olaylar | Karar |
|---|---|
| `upper-road-arrivals`, `pilgrim-week`, `birch-weddings`, `cracked-ford-bridge`, `net-cutting`, `sandstorm-week` | CSV’de süreli katman var |
| `horse-fair`, `silent-mill-queue`, `lamp-oil-short`, `early-frost`, `pass-watch`, `drifting-buoy`, `wolf-winter` | Mevcut at, çuval, ışık, kar, fener, şamandıra ve çit kullanılır |
| `lantern-new-gallery`, `citadel-siege-works`, `reunited-crossings`, `finished-swamp-dike`, `merrin-iron-ruin`, `reserved-winter-grass`, `escorted-steppe-road`, `yearly-orchid-harvest`, `barnaby-house` | Kalıcı olay görevin sonucuyla aynı şeydir. Katman yalnız görev sonucundan çizilir |
| `manned-winter-shelter` | Borga’nın Sığınağı haritada yok. Mira’nın sığınağının dumanı bunun yerine kullanılmaz |
| `merrin-iron-hold`, `salt-caravan-late`, `garrison-iron-order`, `thin-bowl-flood`, `bitter-root-blight`, `eel-run`, `port-tariff`, `double-toll`, `fever-week`, `bottle-shortage`, `miners-payday`, `ferry-stoppage`, `lamp-slip-copies`, `lost-caravan-back`, `dark-branch-road`, `caravan-raids`, `scholars-visit` | Fiyat, stok, konuşma ya da metin yeterli |

Tabloda `living-` ön eki yazılmadı. Toplam 40 olay var. Olaylar `settlement-rules.json` içine eklenmedi.

## 7. Anlaşmazlıklar

28 kaydın çoğu iki kişinin konuşmasıdır ve haritada iz bırakmaz. Görünür karşılığı olan dokuz kayıt:

| Anlaşmazlık | Öneri |
|---|---|
| `living-the-crooked-door` | Han kapısının yakın planında onarım |
| `living-seventh-stool-noise` | Han içinde bir iskemle ya da fıçı |
| `living-nights-beside-the-scale` | Ambar içindeki yatak kalkar |
| `living-the-spring-has-two-names` | `st-shell-marker` yeniden kullanılır |
| `living-whose-eel-sold` | Kapı üstünde çentikli saz |
| `living-light-for-whose-seat` | Vagonda bir ayna veya meşale |
| `living-the-singing-bird` | Vagondaki tahta kuş |
| `living-swept-away-marks` | Yol kenarındaki işaret taşları |
| `living-a-stone-not-asked-for` | İskemledeki hatıra taşı |

Bunlar oda ya da yakın plan önerisidir, üretim önceliği değildir. CSV’ye yeni satır eklemedim.

## 8. Sırlar

- Kapalı kat, gizli ot yatağı, gezen kumluk, orkide adası ve bekçisiz sığınak görevden önce haritada gösterilmez.
- `kept-trail` sonucunda pınar için işaret çizilmez.
- Ağları kesenin, kumaşı alanın ve sandığı getirenin kimliği görselden anlaşılmaz.
- Dorna’nın su hesabı ve Liora’nın kayığı için ipucu katmanı yok.
- Görev teklif ekranında olası sonuçların resmi gösterilmez.

## 9. Üretim sırası

1. `gf-yard-wagons-all`, `gf-yard-wagons-six` ve çamaşır. Ölçek ve konum burada kesinleşir.
2. `gf-fallow-d14`. Beğenilirse öteki dört gün aynı planla çizilir.
3. Fırın bacası, bitişik evler ve duman.
4. Barnaby ve Yeşilgeçit’in durum ipuçları.
5. Büyük değişimler: Kökiskele seti ve su, Akhuş köprüsü, Yelhisar otlağı.
6. Kalan küçük katmanlar.

Her parça harita üstünde %100 ve %200 ölçekte, gündüz ve gece kontrol edilir. Hareketli parçada ilk ve son kare arka arkaya açılır, taban noktası karşılaştırılır.
