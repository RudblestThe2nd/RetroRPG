# Görev anlatımı raporu

27 Aralık 2026 · Yerel çalışma kopyası. Commit ve push yapılmadı. Kullanıcının isteğiyle yeni sürüm `dist` ve `src/RetroRpg.Game/bin/OpeningTest` klasörlerine kondu, masaüstüne “Kader Yolları” kısayolu eklendi. Eski sürümlerin yedeği `qa/gorev-anlatimi-once/eski-exe` içinde.

## Kısa sonuç

- Yedi han ilanı yeniden yazıldı. Her kâğıt kimin yardım istediğini, ne olduğunu, ne yapılacağını ve ilk durağı söylüyor.
- İlanlar artık okunabilir büyük bir kâğıtta açılıyor. Okumak, Enter’a basıp geçmek ya da filmi atlamak işi kabul ettirmiyor.
- Bağlı yedi bölge zinciri, Son Un Arabası, üç büyük yan görev, iki yoldaş görevi, 17 barıştırma işi ve 40 yerel görev tarandı.
- Günlükte sıradaki adım kiminle, nerede, ne yapılacağını söylüyor. Koordinatlar kaldırıldı, sonraki duraklar önceden görünmüyor.
- Koşul, zar, bayrak, rota, bedel, ödül, itibar ve kayıt biçimi değişmedi. Yazılar çıkarılarak yedekle karşılaştırıldı. Dört JSON dosyasında kurallar birebir aynı.

| | Önce | Sonra |
|---|---|---|
| Derleme | 0 hata, 0 uyarı | 0 hata, 0 uyarı |
| Konsol testi | 399/399 | 402/402 (üçü yeni) |
| Taşan yazı ve eksik görsel | 0 | 0 |

## Yedi ilan

Kabulden sonra günlükteki ilk hedef:

| İlan | İlk hedef |
|---|---|
| `bell-notice` | Saz Bentleri’ndeki değirmene git. Değirmenci Alden’e kayıp balıkçıları sor. |
| `mine-notice` | Arduvaz Ocakları’nın girişine git ve ustabaşı Grum’la konuş. |
| `ash-letter` | Kül Yaylası’ndaki iskeleye git ve salcı Rhea’yı bul. |
| `post-notice` | Buzul Manastırı’na git ve posta masasında Yrsa’yla görüş. |
| `pine-notice` | Ayazçam Geçidi’ne git ve bekçi Haldor’la konuş. |
| `lamp-notice` | Fenerli Maden’e git ve saatçi Nixie’yle konuş. |
| `ford-notice` | Akhuş Geçidi’ndeki köprüye git ve Mabel’le görüş. |

### Suyun Altındaki Çan · `bell-notice`

**Eski** — *İki kayıp balıkçı* · Tomas’ın eşi iki adam için 20 altın öneriyor. Yaşlı balıkçı, “Milo’nun ilanını değirmenci astı. Önce ona git,” diyor. · düğme “İlanı al”

**Yeni başlık** — Saz Bentleri’nde iki balıkçı kayıp

**Önizleme** — Tomas ile Milo üç gecedir Saz Bentleri’nden dönmedi. Tomas’ın eşi, onları bulup getirecek birine 20 altın öneriyor.

**Kâğıt**

> Kocam Tomas’la arkadaşı Milo üç gece önce Saz Bentleri’nden balığa çıktı. İkisi de hâlâ dönmedi.
>
> Onları aramaya gidecek birini arıyorum. Yirmi altınım var. İkisini de eve getirene hepsini vereceğim.
>
> Bir şey gören ya da duyan olursa o da bana haber bıraksın.
>
> *Tomas’ın eşi*
>
> Kâğıdın dibinde başka bir el yazısı: “Kuleye yalnız gitme.”

**Kâğıdı gösteren** — Yan masadaki yaşlı balıkçı: “Milo için de bir kâğıt asıldı. Onu getiren Alden’di, Saz Bentleri’ndeki değirmenci. Ben olsam önce onunla konuşurdum.”

**İlk durak satırı** — Saz Bentleri · değirmenci Alden’le konuş

**Düğme** — “İşi üstlen · balıkçıları ara” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-bell-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-bell-notice-9-gunluk-varinca.png)

### Son Vardiya · `mine-notice`

**Eski** — *Kayıp Vardiya* · Bir ilan asılı. “Arduvaz Ocakları'nda üç kişi kayıp. Çan dilinden anlayana ücret ödenir. Keçiyi getirmeyin. — Grum” · düğme “İlanı al” · sonra: Yolu günlüğüne işledin. ROTAYI GÖSTER ile ocağı bulabilirsin.

**Yeni başlık** — Arduvaz’da üç madenci kayıp

**Önizleme** — Arduvaz Ocakları’nda üç madenci vardiyadan çıkmadı. Ustabaşı Grum onları aramaya inecek birini arıyor, ücretini ödeyecek.

**Kâğıt**

> Arduvaz Ocakları’nda üç madencim son vardiyadan çıkmadı. Vagon defalarca geldi, içinde hiçbiri yoktu.
>
> Aşağıdaki salonun kapısı kapalı. O kapı vardiya çanlarıyla açılır, zorlamakla açılmaz. Çanların dilinden anlayan ya da öğrenmeye niyeti olan birini arıyorum.
>
> Adamlarımı çıkarana ücretini kendi elimle öderim. Ocağın girişindeyim, vagonun başında beni sorun.
>
> Keçinizi getirmeyin. Bir tane var, yetiyor.
>
> *Ustabaşı Grum*

**Kâğıdı gösteren** — Hancı kâğıdın ısırılmış köşesini gösterdi. “Ücreti… kaç altın, yazmamış. Keçi kısmı doğruymuş.”

**İlk durak satırı** — Arduvaz Ocakları’nın girişi · ustabaşı Grum’la konuş

**Düğme** — “İşi üstlen · madencileri ara” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-mine-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-mine-notice-9-gunluk-varinca.png)

### Son Sefer · `ash-letter`

**Eski** — *İs kokan mektup* · “Rhea, dün gece dağdaki kar eridi. Bu sabah taşlar da erimeye başladı. Salı getir.” Mektubun altında dört küçük el izi var. · düğme “İskeleye git” · sonra: Hancı kuzey yolunu gösterdi. “Rhea senden önce yola çıktı. Yetiş ona.”

**Yeni başlık** — Kül Yaylası’nda tahliye yardımı

**Önizleme** — Kül Yaylası’nda lav köye yükseliyor. Salcı Rhea yola çıktı. İskelede ona yetişip köyü boşaltmasına yardım edecek biri gerek.

**Kâğıt**

> Rhea, dün gece dağdaki kar eridi. Bu sabah taşlar da erimeye başladı.
>
> Lav köye doğru yükseliyor. Camcılar ocağın başında, çocuklar okulda, baban vinç kulesinde. Kimse kendi başına karşıya geçemez.
>
> Bizi buradan ancak senin salın çıkarır. Salı getir.
>
> *İmza yok, dört küçük el izi var.*

**Kâğıdı gösteren** — Hancı: “Mektup Kül Yaylası’nın salcısı Rhea’ya gelmişti. ‘As şunu, eli iş tutan biri görsün’ deyip çıktı. Ücretini… sormaya vakit olmadı.”

**İlk durak satırı** — Kül Yaylası’ndaki iskele · salcı Rhea’yı bul

**Düğme** — “İşi üstlen · tahliyeye yardım et” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-ash-letter-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-ash-letter-9-gunluk-varinca.png)

### İade Adresi · `post-notice`

**Eski** — *Postacı aranıyor* · Hancının önünde ıslak bir ilan var. “Okuması olan, yokuş çıkabilen, kuşla tartışmayacak birini arıyoruz. Ücret teslimde.” Altına bir pençe basılmış. · düğme “İlanı al” · sonra: “Sonuncusu kuşla mı tartıştı?” Hancı başını salladı. “Kaybetti.”

**Yeni başlık** — Buzul Manastırı postacı arıyor

**Önizleme** — Buzul Manastırı’nın postanesi, yirmi yıl gecikmiş üç mektubu sahiplerine ulaştıracak birini arıyor. Ücret teslimde.

**Kâğıt**

> Yirmi yıl önce çığ altında kalan posta çantamız bulundu. İçinden üç mektup çıktı.
>
> Üstlerindeki isimler akmış, yalnız birer satır tarif okunuyor. O tariflerden kimin mektubu olduğunu çıkarıp kapı kapı dağıtacak biri lazım. Okuması olsun, yokuştan da yılmasın.
>
> Ücret teslimde ödenir. Yanlış kapıyı çalan bahşişten olur.
>
> Buzul Manastırı’na varınca posta masasında beni bulun. Kuzgunumuz da orada olacak. Onunla tartışmayın.
>
> *Postacı Yrsa ve bir pençe izi*

**Kâğıdı gösteren** — Hancı ıslak kâğıdı ocağın yanına tuttu. “Bu işe senden önce biri gitmişti. İki günde döndü, mektuplar orada kalmış.”

**İlk durak satırı** — Buzul Manastırı · posta masasında Yrsa’yla görüş

**Düğme** — “İşi üstlen · mektupları dağıt” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-post-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-post-notice-9-gunluk-varinca.png)

### Yokuş Yukarı Uçulur · `pine-notice`

**Eski** — *Bekçinin ilanı* · “Ayazçam'da kanatlı canavar var. Ödül on altın. Lütfen ok getirmeyin. Geçen sefer biri getirdi, hâlâ çıkarmaya çalışıyoruz.” · düğme “İlanı katla” · sonra: Kâğıdın arkasına aceleyle eklenmiş. “Ok kapıda. Canavar iyi.”

**Yeni başlık** — Ayazçam’da kanatlı yaratık

**Önizleme** — Ayazçam Geçidi’ne kanatlı bir yaratık indi. Bekçi Haldor ona zarar vermeden yardım edecek birini arıyor. Ödül on altın.

**Kâğıt**

> Ayazçam Geçidi’ne kanatlı bir yaratık indi. Avcılar canavar diyor, vurmaya geliyorlar.
>
> Ben her sabah yanındayım, bana bir şey yapmadı. Bence başı dertte ve tek başıma yetemiyorum.
>
> Ona zarar vermeden bana yardım edecek birini arıyorum. İşin sonunda on altın veririm.
>
> Geçitteki bekçi kulübesine gelin. Lütfen ok getirmeyin. Geçen sefer biri getirdi, hâlâ kapıdan çıkarmaya çalışıyoruz.
>
> *Bekçi Haldor*

**Kâğıdı gösteren** — Hancı kâğıdı düzeltti. “Dün iki avcı aynı yaratığı anlattı. Biri ev kadar dedi, öteki tavuk kadar. Haldor’a sorsan iyi olur.”

**İlk durak satırı** — Ayazçam Geçidi · bekçi Haldor’la konuş

**Düğme** — “İşi üstlen · bekçiye yardım et” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-pine-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-pine-notice-9-gunluk-varinca.png)

### Güneşi Kiraya Veren Adam · `lamp-notice`

**Eski** — *Fenerli Maden* · “Bir sabah satın alınacaktır. İkinci el olur.” Hancı kâğıdı ters çevirdi. “Arkasında da fenerin saatlik tarifesi var.” · düğme “İlanı al” · sonra: İmza, saatçi Nixie'ye ait. Adresin altına küçük bir güneş çizmiş.

**Yeni başlık** — Fenerli Maden’de gün ışığı kesildi

**Önizleme** — Fenerli Maden’e on bir gündür gün ışığı ulaşmıyor. Saatçi Nixie, ışığı aşağı taşıyan aynaları incelemek için yardım arıyor.

**Kâğıt**

> Eskiden altı ayna, güneş ışığını kuyudan aşağıdaki meydana kadar taşırdı. On bir gündür öğle vakti bile fener yakıyoruz.
>
> Ben saatçiyim. Karanlıkta bir gölge saatini nasıl onaracağımı hâlâ bulamadım.
>
> Aynaların nerede aksadığını görmek için kuyuya ineceğim, yanımda biri daha olsun istiyorum. Gelecek olan Fenerli Maden’de beni bulsun.
>
> Satılık sabahı olan varsa ayrıca görüşürüz. İkinci el de olur.
>
> *Saatçi Nixie*

**Kâğıdı gösteren** — Hancı kâğıdı ters çevirdi. “Ücret yazmamış. Arkasında bir fenercinin saatlik tarifesi var. Orada ışığı parayla veriyorlarmış.”

**İlk durak satırı** — Fenerli Maden · saatçi Nixie’yle konuş

**Düğme** — “İşi üstlen · Nixie’ye yardım et” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-lamp-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-lamp-notice-9-gunluk-varinca.png)

### Mühür Kimde? · `ford-notice`

**Eski** — *Akhuş'ta açık kadro* · “Bir günlük köprü nöbeti. Okur yazar olacak. Isırılınca elini çekmeyecek.” Kâğıdın altında perdeli bir ayak izi var. · düğme “İlanı al” · sonra: Hancı bileğine bir bez sardı. “Tedbir.”

**Yeni başlık** — Akhuş’a günlük köprü nöbetçisi

**Önizleme** — Akhuş Köprüsü bir günlüğüne nöbetçi arıyor. Geçenlerin yüküne bakıp ücrete sen karar vereceksin. Yevmiye altı altın.

**Kâğıt**

> Akhuş Köprüsü’nde bir günlük nöbet için okuması olan biri aranıyor.
>
> Köprü üç gündür kapalı, iki yakada da bekleyenler var. Nöbetçi geçenin sözünü dinleyecek, yüküne bakacak, tarifeyi okuyacak. Sonra bedava mı geçecek, ücret mi ödeyecek, yüküne mi el konacak, buna karar verecek.
>
> Yevmiye altı altındır, nöbet bitince ödenir.
>
> Köprüde Mabel’i sorun. Isırılınca elini çekmeyen tercih edilir.
>
> *Mabel*
>
> Kâğıdın altında perdeli bir ayak izi var.

**Kâğıdı gösteren** — Hancı: “Üç gündür o yakadan gelen yolcu yok. Odalarım boş. Şu işi biri alsa… yani, yolcular rahat etse.”

**İlk durak satırı** — Akhuş Geçidi’ndeki köprü · Mabel’le görüş

**Düğme** — “İşi üstlen · köprüde nöbet tut” ya da “Panoya geri as”

**Ekranlar** — [önizleme](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-1-onizleme.png) · [kâğıt](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-2-ilan.png) · [kâğıt, okuma yazısı](../../qa/gorev-anlatimi/quest-notices/okuma-ford-notice-2-ilan.png) · [karar](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-3-karar.png) · [kabul](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-4-kabul.png) · [günlük](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-5-gunluk.png) · [varış](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-7-varis-1.png) · [varınca günlük](../../qa/gorev-anlatimi/quest-notices/piksel-ford-notice-9-gunluk-varinca.png)


## Arayüzde değişen

- **İlan kâğıdı** — `NoticeScreen.cs` yeni. Pano önizlemesi ile ayrıntı ayrıldı. Çan ilanının filmi yerinde, bitince ya da atlanınca kâğıt açılıyor. Kâğıt varış filminin son karesinin üstünde duruyor.
- **Kazara kabul yok** — İlanda ve yeni görev başlatan tekliflerde Enter tek başına seçmez. Önce yön tuşuyla düğme seçilir ya da fareyle tıklanır.
- **Sayfalı sahne** — Bölgeye ilansız gelen oyuncuya bağlam veren ikinci sayfa eklendi. Seçenekler son sayfada açılıyor, ÖNCEKİ ile geri dönülüyor.
- **Günlük** — Sıradaki adım, özet ve kalan süre ayrı yerlerde. Yan işte yalnız biten ve şimdiki duraklar listeleniyor.
- **Bölge adımları** — `QuestSteps.cs` yeni. Bölgeye varınca hedef “git” demeyi bırakıp o anki işi yazıyor. Yalnız okur, kaydı değiştirmez.
- **Yerel işler** — Kabul düğmesinde “işi üstlen” yazıyor. Seçimden sonra günlüğe yazılan yeni adım aynı ekranda görünüyor.
- **Pano** — Okunmadı mührü köşeye alındı, başlığın son harfini örtmüyor.

## Diğer görevler

### Değişti

| Görev | Hangi ekranda ne çözüldü |
|---|---|
| `side-drowned-bell` | Değirmende Tomas ile Milo’nun nereye gittiği hiç söylenmiyordu, bağlandı. Çanın kuralı, Elara ile Milo’nun yakınlığı ve üç kararın sonucu açık yazıldı. Bitiş notu ne yaptığını söylüyor. |
| `mine-shift`, `-lift`, `-goat`, `-echo`, `-vault` | Varışta kapı, çan ve göl açıklandı. Dört hedef koordinat yerine yer ve iş söylüyor. |
| `ash-main`, `-kiln`, `-tower`, `-school`, `-secret` | Varışta sal, basamaklar ve bent sayfalara ayrıldı. Günlük kalan adımı yazıyor. |
| `post-main`, `-oven`, `-grave`, `-bell`, `-secret` | Zarfların nasıl dağıtılacağı masadan önce anlatılıyor. Günlük kalan mektubu yazıyor. |
| `pine-main`, `-scarf`, `-flags`, `-mother`, `-secret` | Yavrunun neden burada olduğu ve kızağın ne işe yaradığı varışta anlatılıyor. |
| `lamp-main`, `-square`, `-office`, `-nest`, `-secret` | Günlük hangi noktaların karanlık kaldığını yazıyor. Bitiş notu ışığın döndüğünü söylüyor. |
| `ford-main`, `-cheese`, `-boots`, `-baron`, `-secret` | Üç karar ve yevmiye nöbetten önce söyleniyor. “Defteri kapat” düğmesine rüşvet olduğu yazıldı. |
| `side-flour-cart` | Marta neden yardım istediğini ve kiminle konuşulacağını söylüyor. Köprüdeki üç seçenek unun nereye gideceğini yazıyor. |
| `side-root-house` | Fen’in ne istediği ve ücreti ikinci sayfada. Hedefler ÇEVREYİ ARA’yı söylüyor. |
| `side-third-verse` | Kanıtların hangi odada olduğu yazıldı. Üç son aynı notla bitiyordu, artık her biri kendi sonucunu anlatıyor. |
| `side-fathers-house` | Günlük evin Arduvaz’da, MEKÂNLAR altında olduğunu söylüyor. Üç hüküm notu netleşti. |
| `companion-roll`, `companion-bottle` | Yalnız günlük özeti ve hedefleri. |
| 17 barıştırma işi (`living-pair-*`) | Günlük, karşı tarafın cevabını önceden açıyordu. Yerine kiminle ve ne için konuşulacağı yazıldı. |

### Kontrol edildi, korundu

- Çan: `bell-road`, `bell-high`, `bell-ring`, `bell-boats`, `bell-watch`, `bell-apprentice`, `bell-lock`, `bell-home`, `bell-game`.
- Bölgeler: kurtarma, savaş ve kapanış sahnelerinin çoğu. Örnek `ash-knot`, `ash-home`, `ash-exile`, `post-name`, `post-receipt`, `pine-flight`, `pine-nest`, `lamp-dawn`, `lamp-refund`, `lamp-rent`, üç köprü duruşması ve dört han haberi.
- `kok-lot` dışındaki Kökiskele sahneleri, türkünün üç kıtası ve gece sahnesi, yoldaş sahneleri, 17 işin teklif ve cevap konuşmaları.
- `side-forgotten-refugees`, `side-erased-patrol`, `living-greenford-ledger`. İşi yeterince anlatıyorlar.
- 40 yerel görevin aşama sahneleri, seçenekleri ve zar sonuçları. Yazıları aynı.
- Ana hikâye, lonca, suç ve inanç kayıtlarına dokunulmadı. Günlük düzenini paylaşıyorlar.

### 40 yerel görev

Hepsinde özet, teklif konuşması, her aşamanın günlük hedefi ve bütün sonuç notları yeniden yazıldı. Toplam 167 hedef ve 202 sonuç.

| Kimlik | Başlık | Hedef | Sonuç | Nasıl denendi |
|---|---|---|---|---|
| `living-unsalted-fish` | Tuzsuz Balık | 3 | 5 | konsol testi |
| `living-vapor-ledger` | Buhar Yazan Defter | 4 | 5 | konsol testi |
| `living-idle-wheel` | Dönmeyen Çark | 4 | 4 | ekranda çizildi |
| `living-whose-iron` | Kimin Demiri | 3 | 6 | ekranda çizildi |
| `living-thin-bowls` | İnce Tabanlı Kâseler | 3 | 5 | ekranda çizildi |
| `living-bitter-root` | Acı Kök | 3 | 6 | ekranda çizildi |
| `living-lantern-oil` | Fenerin Yağı | 3 | 5 | ekranda çizildi |
| `living-twelve-days-horse` | On İki Gündür Dönmeyen At | 4 | 4 | düğmelerle kabul |
| `living-fourth-petition` | Dördüncü Dilekçe | 3 | 5 | ekranda çizildi |
| `living-forty-year-sister` | Kırk Yılın Ablası | 4 | 5 | ekranda çizildi |
| `living-rent-in-the-jar` | Küpteki Kira | 3 | 4 | ekranda çizildi |
| `living-two-tollbooths` | Köprünün İki Gişesi | 4 | 5 | ekranda çizildi |
| `living-two-maps` | Aynı Yolun İki Haritası | 4 | 6 | ekranda çizildi |
| `living-two-payrolls` | İki Ücret Bordrosu | 3 | 4 | ekranda çizildi |
| `living-unclosed-pass` | Kapanmayan Geçit | 4 | 6 | ekranda çizildi |
| `living-nine-ells` | Dokuz Arşın | 3 | 5 | ekranda çizildi |
| `living-left-shoe-crate` | Mühürsüz Sandık | 4 | 5 | ekranda çizildi |
| `living-false-lamp-slips` | Sahte Işık Fişi | 4 | 5 | ekranda çizildi |
| `living-cut-nets` | Gece Kesilen Ağ | 4 | 6 | ekranda çizildi |
| `living-ninth-handful` | Dokuzuncu Avuç | 3 | 5 | ekranda çizildi |
| `living-empty-chair` | Boş İskemle | 4 | 5 | ekranda çizildi |
| `living-low-door` | Alçak Kapı | 3 | 5 | ekranda çizildi |
| `living-who-takes-the-chair` | Sandalyede Kim Oturacak | 3 | 5 | ekranda çizildi |
| `living-follow-the-shells` | Kabukların İzinde | 4 | 4 | ekranda çizildi |
| `living-stair-into-the-ceiling` | Tavanda Biten Merdiven | 4 | 5 | ekranda çizildi |
| `living-wandering-buoy` | Yer Değiştiren Şamandıra | 4 | 5 | ekranda çizildi |
| `living-under-the-patch` | Yamanın Altı | 4 | 5 | ekranda çizildi |
| `living-upper-road-families` | Yukarı Yoldan Gelenler | 3 | 5 | ekranda çizildi |
| `living-tomas-slate` | Tomas’ın Tahtası | 4 | 5 | ekranda çizildi |
| `living-dark-branch` | Sönen Kol | 4 | 6 | ekranda çizildi |
| `living-floor-behind-mirrors` | Aynaların Arkasındaki Kat | 6 | 5 | ekranda çizildi |
| `living-six-hours-of-tide` | Gelgitin Altı Saati | 6 | 5 | ekranda çizildi |
| `living-man-in-the-ledger` | Deftere Yazılan Adam | 6 | 5 | ekranda çizildi |
| `living-muddy-feet` | Çamurlu Ayaklar | 6 | 4 | ekranda çizildi |
| `living-four-course-war` | Dört Tabaklık Savaş | 6 | 5 | ekranda çizildi |
| `living-twelfth-chair` | On İkinci Sandalye | 6 | 5 | ekranda çizildi |
| `living-unpaid-guards` | Ödenmemiş Muhafızlar | 6 | 7 | ekranda çizildi |
| `living-once-a-year-bloom` | Yılda Bir Açan | 6 | 5 | ekranda çizildi |
| `living-red-thread-letters` | Kırmızı İplikli Mektuplar | 6 | 5 | ekranda çizildi |
| `living-house-left-to-a-donkey` | Eşeğe Kalan Ev | 6 | 5 | ekranda çizildi |

## Denetim

- `--quest-notices` yedi ilanı iki yazı biçiminde oynar: oku, ertele, kayıttan yükle, yeniden aç, kabul et, günlük, rota, varış, ilk eylem. Altın değişmediğini, kabulün kayda yazıldığını ve ilanın panodan düştüğünü doğrular.
- `--quest-scenes` 11 görevin sahne sayfalarını, seçenek sonuçlarını, yan görev günlüklerini ve 17 barıştırma işini çizer.
- `--quest-local` 40 görevin teklifini, 167 aşamasını ve 202 sonucunu çizer. Bir görevi düğmelerle oynar.
- Diğer kipler, hepsi hatasız: inn-qa, bell, flour-cart, slate-mines, ash-highlands, glacier, frostpine, lantern, birch, wait-qa, talk-qa, street-qa, disputes-qa, ledger-qa, roots, companions, echoes.
- `--inn-qa` sıkılaştırıldı. Eskiden Enter’a art arda basmak ilanı kabul ediyordu ve denetim bunu bekliyordu. Şimdi bunun kabul **ettirmediğini** arıyor.
- Yedi bölgenin ve un arabasının farklı sonları, başarısızlıkları ve kayıttan dönüşleri konsol testlerinde oynanıyor.

### Denenemeyenler

- 40 yerel görevin 37’si baştan sona oynanmadı. Yazıları ekranda çizildi, kuralları yedekle aynı.
- 202 sonuç notu taşma için çizildi, her görevden biri görüntü olarak kaydedildi. Hepsi gözle incelenmedi.
- Görüntüleri tek tek açarak değil, okunur boyda toplu sayfalar hâlinde inceledim. Yedi ilanın kâğıdı, 40 teklif, 167 yerel hedef, 17 barıştırma işi ve metni değişen sahnelerin çoğu bunların içinde.
- Gerçek fare ve sesle uzun bir oyun oturumu yapılmadı.

## Bulunan tutarsızlıklar

1. **Saz Bentleri’ne ilansız gelen oyuncuya hiçbir şey olmuyor.** `bell-chair` görevin başlamış olmasını istiyor. Koşul değiştirmek yasak olduğu için bırakıldı. Diğer altı bölge ilansız da başlıyor.
2. **Ayazçam’da on altın her yolda ödenmiyor.** Anaçla savaşıp onu kaçıran oyuncu ücret almıyor. Mekanik korundu, ilan “işin sonunda” diyor.
3. **Sığınaktaki adamın gerçek adı erken görünüyordu.** Kişi kaydında ad “Joss Arden (Aldric Vane)” yazıyordu. Görünen ad “Joss Arden” oldu, gerçek adı görev içinde öğreniliyor.
4. **“Yılda Bir Açan” aynı gece bitmeli gibi konuşuyordu** ama işin 480 saati var. “Açacağı gece yakın” oldu.
5. **Olayları bağlamak için birkaç cümle ekledim.** Alden’in balıkçıların Küçük İskele’den açıldığını söylemesi, hancının ilan yorumları ve Nixie’nin, Haldor’un, Grum’un mektuplarındaki bağ cümleleri. Yeni kişi ya da olay eklenmedi.
6. **Saz Bentleri’nin ilk sahnesi** gece yarısını anlatıyor, resmi gündüz. Görsel kapsam dışı olduğu için kaldı.

## Dokunulan dosyalar

- **Yeni** — `src/RetroRpg.Core/Story/QuestSteps.cs`, `src/RetroRpg.Game/Screens/NoticeScreen.cs`, `src/RetroRpg.Game/QuestTextChecks.cs`
- **Görev metni** — `Core/Story` içinde BellQuest, SlateMines, AshHighlands, GlacierMonastery, FrostpinePass, LanternSpur, BirchFord, FlourCartQuest, RootsQuest, ThirdVerse, FathersHouse. Ayrıca `Core/Companions/CompanionQuests.cs`
- **Veri** — `Content/LivingWorld` içinde 02, 03, 07 ve 08. `Content/Regional/partnerships.json`
- **Bağlama** — StoryEvent, StoryConsequence, LivingQuests, Partnerships, MainGameForm, UiTheme, StorySceneScreen, JournalScreen, InnScreen, InnArt, ResidentsScreen, Program
- **Test ve belge** — `tests/RetroRpg.Tests/Program.cs`, `devir/TEST.md`

Değişiklik öncesi kaynaklar `qa/gorev-anlatimi-once/kaynak` içinde, eski ekranlar yanında.

## Oyunu denemek

Ayrı kayıt klasörüyle açılır, gerçek kaydına dokunmaz:

```powershell
& 'C:\Users\VECTUS\Documents\pc\game_design\RetroRPG\qa\gorev-anlatimi\bin\RetroRpg.Game.exe' --oyna 'C:\Users\VECTUS\Documents\pc\game_design\RetroRPG\qa\gorev-anlatimi\deneme'
```

## Sonraki değişiklik · Son Vardiya

Bu görevin akışı 27 Aralık 2026’da kullanıcının anlatımıyla değişti. Güncel hâli [haritada](haritalar/02-son-vardiya-yeni.html), eski hâli [önceki haritada](haritalar/02-son-vardiya.html). Eski kaynak dosyaları ve EXE’ler `qa/son-vardiya-once` klasöründe. Üretilecek görseller [ayrı listede](GORSEL_LISTESI.md).

## Sonraki değişiklik · Son Sefer ve İade Adresi

İki görevin akışı 27 Aralık 2026’da kullanıcının onayladığı haritalara göre yenilendi: [Son Sefer](haritalar/03-son-sefer-yeni.html), [İade Adresi](haritalar/04-iade-adresi-yeni.html). Son Sefer’in önceki akışı [03-son-sefer.html](haritalar/03-son-sefer.html), İade Adresi’ninki [04-iade-adresi.html](haritalar/04-iade-adresi.html).

- Süreli işlerin sonucu `StoryDirector.Urgent` ile gösterilir. Oyuncu uzaktaysa haber yolda ulaşır.
- Seçimlerin harcadığı saatler `StoryTime.cs` içindeki `Wait` ve `PassTime` ile geçer.
- `StoryChoice.Hidden` olan seçenek koşulu tutmuyorsa hiç görünmez.
- Yarım kalmış eski kayıtlar yüklenirken yeni akışa geçirilir, bitmiş ziyaretler sayılır.
- Yeni hikâyeye uymayan eski filmlerin yalnız uygun karesi gösterilir (`StoryScene.Still`). Yeni görseller [listede](GORSEL_LISTESI.md).
- Eski kaynak dosyaları `qa/son-sefer-iade-once` klasöründe.

## Sonraki değişiklik · Yokuş Yukarı Uçulur

Görev 27 Aralık 2026’da kullanıcının onayladığı [haritaya](haritalar/05-yokus-yukari-yeni.html) göre yenilendi. Yeni alt görev `pine-hunters` eklendi. Haldor başka görevlerde de yaşadığı için Çığ ölünce bekçiliği bırakmıyor, kulübesini bırakıp Borga’nın sığınağına taşınıyor. Eski kaynak dosyaları `qa/yokus-once` klasöründe.
