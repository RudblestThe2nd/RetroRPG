# Sosyal dünya: ilişkiler, haberler ve söylentiler

Bu klasör 23 mevcut NPC’nin birbirini nasıl tanıdığını, bir haberi kimden ve ne zaman öğrendiğini, öğrenince oyuncuya ne söylediğini anlatır. Oyun bu dosyaları henüz okumaz. Klasörün burada durması mevcut oyunu etkilemez.

## Dosyalar

| Dosya | İçerik |
|---|---|
| `02-RELATIONSHIPS.json` | 23 NPC’nin çevresi, 67 tek yönlü ilişki, kimin ne konuda yanıldığı |
| `03-NEWS_EVENTS.json` | 88 haber olayı, 15 haber türü, her olayda dört oyuncu cevabı |
| `04-NEWS_ROUTES.json` | 11 haberleşme kanalı, 41 taşıyıcı yolu, 15 mektup hattı, Yeşilgeçit’te buluşma saatleri |
| `05-REACTIONS.json` | 331 NPC tepkisi, her NPC için dört kısa karşılık, 20 görev önerisi |
| `06-RUMOR_VARIATIONS.json` | 72 söylenti zinciri, 172 sürüm, bozulma kuralı, 23 anlatım biçimi |
| `07-INTEGRATION.md` | Koda bağlama, var olan ve önerilen bayraklar, örnek akışlar |
| `08-TEST_SCENARIOS.md` | 26 uçtan uca test |

Alan adları İngilizce, oyuncunun okuyacağı metinler Türkçedir. Bütün JSON dosyaları UTF-8’dir.

## Temel fikir

1. Oyunda bir şey olur. `03` dosyasındaki `trigger` bunu mevcut bayraklardan anlar.
2. Tanık ya da ilk kaynak haberi bilir. Kimse görmediyse ve iz kalmadıysa haber doğmaz.
3. Haber bir yolla taşınır. Aynı köyde iki kişinin saati ve yeri örtüşmelidir. Köyler arasında `04` dosyasındaki bir taşıyıcı gerekir.
4. Aktarılırken bazen değişir. Değişmiş sürüm `06` dosyasındadır, gerçek olay hiç değişmez.
5. Oyuncu konuşunca kişi, kendi duyduğu sürüme göre tepki verir. Oyuncu haberi doğrular, reddeder, açıklar ya da kendi çıkarına kullanır.

## Oyuncuya gösterilen ve gösterilmeyen alanlar

| Gösterilir | Yalnız geliştirici içindir |
|---|---|
| `reactions[].text` | `trueEvent` |
| `stanceAnswers[]` | `wrongAbout[].truth` |
| `playerResponses[].text` | `playerReaction` |
| `versions[].text` | `basis`, `rule`, `note` alanları |
| `tellers[].sample` | `reputationSuggestion[].condition` |
| `proposedQuests[].summary` | `uncodedRequirements` |

## Gizlilik basamakları

| Düzey | Anlamı | Kim öğrenebilir |
|---|---|---|
| 0 | Herkese açık | Kanalın ulaştığı, `canLearn` listesindeki herkes |
| 1 | Yerel çevrede konuşulur | Aynı. Yalnız suçlanan kişinin yüzüne söylenmez |
| 2 | Çekinerek söylenir | Yalnız güvenilen kişi ya da mektubun sahibi |
| 3 | Sır paylaşılan kişiye | Bağında `canShareSecret` olan kişi. Şu an bu düzeyde haber yok, ileride kullanılabilir |
| 4 | Mühürlü | Sahibi ve sırrı öğrenen oyuncu. Oyuncu söylemezse kimseye geçmez |

Düzey 4’te sekiz haber var. Yedisi NPC’lerin kendi sırları. Sekizincisi oyuncunun yardım edemediği silinmiş devriye. Onu gören kimse kalmadığı için hiçbir NPC öğrenmez ve tepkisi bilerek yazılmamıştır.

## Hikâye güvenliği

Aşağıdaki konular bu klasördeki hiçbir metinde geçmez: Enver Aldren’in Kızıl Gece’deki rolü, Marcus’un günlüğü, Enver ile Gorak’ın son karşılaşması, Elenor Aelthir’in akıbeti, Vaelor’un geçmişi, oyuncunun neden hatırlayabildiği, Kalpaklı Süvari’nin kimliği ve ejderhaların gerçek tarihi. NPC’ler bunları bilmez, tahmin de yürütmez. Bu konulara ileride bir haber eklenecekse kendi hikâye bölümü `minChapter` alanına yazılmalı ve düzey 4 ile başlamalıdır.

Taşlarla ilgili haberler 2. bölümden, mor kapıyla ilgili haberler 3. bölümden önce açılmaz. Kapının neden kapalı olduğunu hiçbir NPC açıklamaz.

## Ayrıntılı işlenen hikâyeler

- **Marta, Tilda ve Tovin:** Tilda çuvalların ağır geldiğini görür, Marta’dan şüphelenir. Asıl sebep Tovin’in terazisidir. Söylenti Marta’nın yüzüne söylenmez. Tovin meydanda anlatırsa haber düzelir, Tilda yanlış konuştuğu üç kişiye doğrusunu götürmek ister. Tovin gizlice öderse çuvallar bu kez fazla gelir ve şüphe Tovin’e döner.
- **Vark’ın hanı:** Yeşilgeçit’e gelen taşıyıcılar önce hana uğrar. Vark bu yüzden 88 haberin çoğunu ilk duyan kişidir. Kaynağının adını vermez.
- **Zarek ve Kethri:** Zarek onu öldü sanır, Kethri sesini yitirmiş olarak yaşıyor. Haber yalnız mektup ya da oyuncu yoluyla geçer. Hacı ağızdan getirirse Kethri’nin adı “ayva” olur.
- **Ilvane:** Duyduğu sırrı başkasına taşımaz. Kendi sırrını yalnız oyuncu yeğeni Neyra’ya götürebilir. Kimseyi tedavisiz bırakmaz.
- **Suyun Altındaki Çan:** Çanın onarılması, değirmenin kapanması, Tomas’ın susması, çanın kırılması ve suyun boşalması ayrı haberlerdir. Alden’in yerine çırak bulunup bulunmadığı un fiyatına ve tepkilere yansır.
- **Kızılburç kışlası:** Un, arşiv, haydutlar, kayıp kumaş ve kapı nöbeti Agnes ile devriyeler üzerinden yürür. Agnes kışladan duyduğunu komutana taşımaz.
- **Un arabası:** Un köye, un kışlaya, un ikisine ve komutanın reddi dört ayrı sonuçtur. İlk üçü aynı oyunda birlikte görünmez.

## Benim eklediğim, sizin karar vereceğiniz noktalar

- İlişki kayıtlarında `source: "profile"` olanlar mevcut NPC dosyalarına dayanır. `source: "socialDesign"` olanlar yeni öneridir.
- İtibar puanlarının çoğu görev ve itibar belgesindeki sayılardır, bugün kodda işlenmez.
- `proposed:` ile başlayan 20 görev yalnız fikirdir. Kodda karşılıkları yoktur.
- `news-market-theft` oyuncu teşhis edilince, `news-market-returned` hesap kapanınca başlar. `news-civilian-killed` taslaktır, oyunda sivil öldürme eylemi bulunmaz.
- Taşıyıcı adları ve sefer günleri yeni içeriktir. Yol saatleri oyunun yol verisinden hesaplandı.
