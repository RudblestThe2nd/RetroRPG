# Entegrasyon notları

Bu belge kodu yazacak geliştirici içindir. Bu teslimatta C# koduna dokunulmadı.

## 1. Dosyaları yüklemek

`RetroRpg.Core.csproj` bugün yalnız `NPCs`, `Dialogues` ve `Schedules` klasörlerini gömüyor. Eklenecek satır:

```xml
<EmbeddedResource Include="../../Content/Social/*.json" LogicalName="Social.%(Filename).json" />
```

Alan adları camelCase’tir, mevcut `JsonSerializerOptions.Web` ile okunur. Kaynak adları `Social.02-RELATIONSHIPS.json` biçiminde olur.

## 2. Bugün kodda var olanlar

| Ne | Nerede | Nasıl kullanılıyor |
|---|---|---|
| Saat | `Session.Flags["world:hour"]`, `GameSession.AdvanceHours` | Okunur. `AdvanceHours` saati 24’e göre sarar, geçen günü saymaz |
| Hikâye bayrakları | `Session.Story.Flags`, `HasFlag`, `SetFlag` | `storyFlag` koşulu |
| Dünya bayrakları | `Session.Flags` | `sessionFlag` ve `sessionFlagPrefix` koşulu |
| Görev durumu | `Session.Story.Quest(id)` | `questStatus` koşulu |
| Biten hikâye olayı | Tamamlanan olay kaydı | `storyEventCompleted` koşulu |
| Bölüm | `StoryProgress.Chapter` | `story.minChapter` ikinci kilittir |
| Kişinin anısı | `npc:<npcId>:memory:<anı>` | Haber tetikleyicisi ve tepki koşulu |
| Kişinin yeri | `ResidentData.Now(session)` | Aynı yerde olma kuralı |
| Yol karşılaşması sonucu | `encounter:<id>` = `<id>:careful` ya da `bold`, sonra `:success` ya da `:failure` | `sessionFlag` koşulu |
| Temizlenen yol | `cleared:q,r`, `ClearDanger` yazar | Yalnız savaş kazanıldığını söyler |
| Var olan indirimler | `discount:market`, `FlourCartQuest.LocalPrice` | Sosyal sistem bunları değiştirmez |

`trigger.status` değeri `existing` olan 86 haberin tetikleyicisi bu listedekilerle kurulur. Bir haberin `existing` olması bütün gereksinimleri kodda var demek değildir. Eksikler `uncodedRequirements` alanındadır.

## 3. Önerilen, bugün kodda olmayan bayraklar

| Bayrak | Yeri | Amaç |
|---|---|---|
| `world:day` | `Session.Flags` | Geçen gün. `AdvanceHours` gece yarısını geçtikçe artar |
| `social:event:<eventId>` | `Session.Flags` | Olayın mutlak saati. Bir kez yazılır |
| `social:known:<npcId>:<eventId>` | Ayrı kayıt | Sürüm, öğrenme saati, kaynak kişi, kanal |
| `social:told:<eventId>:<npcId>` | `Session.Flags` | Haberi ya da sırrı oyuncu söyledi |
| `social:stance:<eventId>:<npcId>` | `Session.Flags` | Oyuncunun seçtiği cevap |
| `social:lied:<eventId>:<npcId>` | `Session.Flags` | Oyuncu yanlış bir sürümü doğruladı ya da doğruyu yalanladı |
| `social:reacted:<reactionId>` | `Session.Flags` | Satır söylendi, yineleme yok |
| `social:relation:<npcId>:trust`, `:closeness`, `:fear` | `Session.Flags` | NPC’nin oyuncuya karşı değerleri, başlangıç 0 |
| `social:witnessed:<encounterId>` | `Session.Flags` | Yol olayında tanık vardı |
| `social:archive-entry-seen` | `Session.Flags` | Oyuncu arşive sızarken görüldü. Bugün ikna ile sızma başarısızlığı ayrılmıyor |
| `social:last-defeated-enemy` | `Session.Flags` | Yenilen düşmanın kimliği ve sayısı. `ClearDanger` bunu saklamıyor |
| `social:crime:theft` | `Session.Flags` | Oyuncu Yeşilgeçit pazarındaki hırsızlıkta teşhis edildi |
| `social:crime:settled` | `Session.Flags` | Aynı hesap kapandı |
| `social:crime:murder` | `Session.Flags` | Yalnız taslak haber için |

`social:last-defeated-enemy` yazılmadan `news-road-bandits` açılmamalı. Aksi hâlde bir kurtla dövüş de haydut haberi doğurur.

Birkaç haber ayrıca sahne ister: mülteci kafilesinin mor kapıdan çıkması ve iki Marta haberinin kişiler arasında taşınması.

## 4. Veri yapısı

### İlişki

`relations[]` tek yönlüdür. `trust`, `closeness` ve `fear` ayrı tutulur, −100 ile +100 arasındadır. Korkunun eksi olması kişinin yanında rahat ettiğini gösterir.

`ties` değerleri: `closeFriend`, `trusted`, `distrusted`, `trade`, `familyOrPast`, `canShareSecret`, `hearsFrom`, `tellsNews`, `rival`.

`people[]` aynı bilgiyi kişi başına listeler. `otherContacts` içindekilerin profili yoktur, `npcId` değerleri boştur. Tess, Garrick ve Milo gibi kişiler böyledir.

### Haber

| Alan | Anlamı |
|---|---|
| `trigger.all` | Hepsi gerekir. `negate` koşulu tersine çevirir, `oneOf` izin verilen değerleri verir |
| `origin` | Olayın yerleşimi, yeri ve ilk kaynağın haberi getirme süresi |
| `canLearn[].arrival` | Olay anından sayılan en erken ve en geç saat |
| `canLearn[].path` | Geçtiği yollar. `firstHand`, `local:<yerleşim>`, taşıyıcı kimliği ya da `letter:a>b` |
| `story.exclusiveWith` | Aynı oyunda birlikte doğru olamayan haberler |
| `story.supersedes` | Bu haber öğrenilince konuşulması bırakılan eski haber |
| `story.corrects` | Kişinin yanlış sürümünü düzelten haber |
| `forgetAfterDays` | Kişinin öğrendiği günden sayılır. Boşsa unutulmaz |
| `distortionChance` | Bozulma ihtimalinin başlangıç değeri |

### Koşul türleri

`always`, `storyFlag`, `questStatus`, `storyEventCompleted`, `sessionFlag`, `sessionFlagPrefix`, `proposedFlag`, `anyOf`.

`ResidentData.Matches` tanımadığı anahtarda hata verir. Haber koşullarını ona göndermeyin, küçük ve ayrı bir değerlendirici yazın. Tepkilerdeki `when` alanı ise yalnız `memory:<anı>` ve `!memory:<anı>` kullanır, doğrudan `Matches` ile çalışır.

## 5. Akış

```text
Saat ilerledi ya da hikâye değişti
  1. Koşulu yeni sağlanan haber için social:event yaz
  2. Tanık ve ilk kaynağa sürüm 0 ver
  3. Geçen her saat için
       aynı yerdeki iki kişiyi eşleştir
       yola çıkan ve varan taşıyıcıları işle
  4. Her aktarımda gizliliği, canLearn listesini ve bozulmayı denetle
  5. Süresi geçen bilgiyi unut
Oyuncu konuştu
  6. Kişinin bildiği haberlerden bir tepki seç
  7. Oyuncunun cevabını işle
```

`AdvanceHours(12)` tek adımda işlenirse aradaki buluşmalar kaçar. Saatleri birer birer dolaşın.

Daha basit bir ilk sürüm de mümkündür. Olay anına `arrival` aralığından seçilmiş sabit bir saat eklenir, o saat gelince kişi haberi bilmiş sayılır. Seçim `eventId`, `npcId` ve kayıt tohumundan üretilirse kayıt yeniden yüklenince değişmez. Bu sürümde taşıyıcı benzetimi gerekmez.

### Eski kayıtlar

Eski bir kayıtta birçok haber koşulu baştan doğru olabilir. İlk açılışta bunları tek tek “şimdi oldu” saymayın. Hepsini eski haber olarak işaretleyin, kişilere sürüm 0 verin, bir konuşmada en çok bir sosyal tepki gösterin.

Yeni alanlar için kayıt sürümünü artırmak gerekebilir. Bugünkü değer `GameSession.SaveVersion = 5`.

## 6. Tepki seçimi

1. Mevcut diyalog girişinde yeni bir hikâye haberi varsa önce o söylenir.
2. Kişinin bildiği en yeni haber seçilir. Yerine geçilmiş haber atlanır.
3. `when` koşulu tutmayan satırlar elenir.
4. Duyduğu sürüme eşit satır aranır, yoksa küçüğe inilir.
5. Tepkiden sonra `playerResponses` dört seçenek olarak gösterilir.
6. Karşılık `stanceAnswers` içinden gelir.

NPC satırları en çok 160, oyuncu cevapları en çok 78 karakterdir. Mevcut halk ekranındaki kutulara göre yazıldı, gerçek ekranda denenmedi.

`heardFrom: "player"` olan tepkiler yalnız oyuncu bir sırrı o kişiye söylediğinde kullanılır. Sır sahibi bunu öğrenirse oyuncuya güveni 25, yakınlığı 15 azalmalı. Bu iki sayı öneridir.

## 7. Bozulma

Formül `06` dosyasında `distortionRule` alanındadır. Yüz yüze konuşma, mektup ve resmî duyuru haberi bozmaz. Bir aktarımda sürüm en çok bir artar.

Söylenti sürümü yalnız `social:known` kaydında yaşar. Şunlara asla yazmaz: görev durumu, hikâye bayrağı, ödül, `Trust` puanları, harita.

## 8. İtibar, indirim ve hizmet reddi

- Aynı haber aynı gruba bir kez puan verir. Grup, haber ve karar birlikte saklanmalı.
- `accuracy` değeri `accurate` olmayan sürüm itibar vermez.
- `social:relation` ile bölge itibarı ayrı şeylerdir.
- İndirimler çarpılmaz. Oyuncu için en iyi olan uygulanır.
- Ret en çok 7 gün sürer. Açıklama, iade ya da telafi onu kaldırır.
- Ana görev, tedavi, yemek, yatak ve ana yol hiçbir zaman reddedilmez. Vark kimseyi kapıda çevirmez.

## 9. Örnek akış: iki haydut

1. Oyuncu Yeşilgeçit yolunda iki haydudu yener. Kurtulan arabacı görmüştür.
2. 8 saat sonra arabacı handa anlatır. Vark sürüm 0’ı bilir: “Oyuncu iki haydudu etkisiz hâle getirdi.”
3. Akşam Tovin aynı masadadır, sürüm 1’i duyar: “Gezgin iki haydudu tek başına yendi.”
4. Haber 32 ile 74 saat arasında kışlaya varır. Agnes sürüm 2’yi duymuşsa kampın yerini soran komutanı anlatır.
5. Erlin haberi en erken 134. saatte alır. Sürüm 3’te oyuncuya kaç kişilik orduyu durdurduğunu sorar.
6. Oyuncu açıklarsa Erlin sürüm 0’a döner ve bundan sonra onu anlatır. Başkalarının bildiği değişmez.

## 10. Örnek akış: terazi

1. `news-emine-water` baştan etkindir. Tilda ve Tovin bilir, Vark ile Zarek handa duyar. Marta listede yoktur.
2. Oyuncu Tovin’in sırrını öğrenir ve onu anlatmaya ikna eder. `npc:tuccar:memory:ilan` yazılır.
3. `news-scale-confessed` doğar. Meydandaki herkes ilk elden öğrenir. Eski söylenti bu kişilerde kapanır.
4. Merrin haberi 63 ile 261 saat arasında alır. O zamana kadar eski söylentiyi anlatmayı sürdürebilir.
5. Tilda düzeltme görevini önerir. Oyuncu Akhuş’a önce varırsa Merrin doğruyu ondan öğrenir.

## 11. Örnek akış: mühürlü sır

1. Oyuncu Rhogar’ın yanlış harfini öğrenir. `news-halil-secret` doğar, bilen yalnız Rhogar’dır.
2. Günler geçse de kimse öğrenmez.
3. Oyuncu Cora’ya söyler. `social:told:news-halil-secret:port-yerli` yazılır, Cora tepkisini verir.
4. Cora bunu başkasına aktarmaz. Düzey 4 haber ikinci kişiye geçmez.
5. Rhogar levhayı düzeltirse `news-name-corrected` ayrı ve açık bir haber olarak yayılır.

## 12. Uygulama sırası önerisi

1. `world:day` ve saat saat ilerleme
2. Yükleyici, koşul değerlendirici ve kimlik denetimi
3. Sabit varış saatiyle haber kaydı
4. Tepki ve dört oyuncu cevabı
5. Söylenti sürümleri
6. İtibar, indirim ve ret
7. İstenirse taşıyıcı benzetimi ve önerilen görevler
