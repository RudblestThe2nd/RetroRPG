# Yaşayan Dünya · Veri sözleşmesi

`schemaVersion: 1`. Alan adları, tipler, kök diziler ve enum değerleri bu belgeyle kesinleşti. Sonraki her değişiklik önce [10-INTEGRATION.md](10-INTEGRATION.md) içine yazılır.

`T?` değerin `null` olabileceğini gösterir. Alan yine yazılır. Atlanabilen alanlar yalnız şunlardır: koşulda `negate`, `min`, `max`, `oneOf`, `stageId`; sonuçta `onlyRun`.

## Revizyon 2'ye göre kesinleşen ekler

- `Redemption` artık `cost?` ve `effects[]` taşır. Bunlar olmadan telafinin oyunda karşılığı yoktu.
- Diyalog eylemlerine `redeem` eklendi. `questId` alanındaki görevin telafisini uygular.
- `EnemyProposal` ve `PlaceProposal` alanları kesinleşti.
- `QuestStage.npcId`, `08` dosyasındaki bir kişi önerisini de gösterebilir.

## Dosyalar ve kök diziler

| Dosya | Kök |
|---|---|
| `03-DYNAMIC_QUESTS.json` | `quests` |
| `04-WORLD_EVENTS.json` | `events` |
| `05-SOCIAL_CONFLICTS.json` | `conflicts` |
| `06-ECONOMY.json` | `settlements`, `categories`, `audiences`, `limits` |
| `07-DIALOGUES.json` | `dialogues` |
| `08-NEW_NPC_PROPOSALS.json` | `npcProposals`, `enemyProposals`, `placeProposals` |
| `12-NEWS.json` | `news`, `reactions`, `rumorChains`, `secretShares` |

Hepsinde ayrıca `schemaVersion` bulunur. Klasördeki bütün `.json` dosyaları tamamlanmıştır; hazırlık dosyaları `.tmp` adını taşır.

## Görev

```text
Quest         id, size: side|major, category, title, settlementKey, npcIds[], reason
              start {when: Condition[], discovery: Discovery[]}
              timing: Timing, cancellation: Cancellation?, abandonOutcomeId: metin
              questItems[] {id, name, description}
              counters[] {id, label, start: sayı, min: sayı, max: sayı, visible: doğru/yanlış}
              firstStageId, stages: QuestStage[], outcomes: QuestOutcome[], redemption: Redemption?
QuestStage    id, mode, placeId, npcId?, journalText, goalText, options: QuestOption[]
QuestOption   id, label, when: Condition[], cost: Cost?, check: Check?, combat: Combat?
              maxTries: 1-3, retryAfterHours: sayı?, success: Step, failure: Step?
Cost          gold: sayı, items[] {itemId, count}
Check         stat, dc: sayı
Combat        enemyIds[], bossId?, fleeAllowed: doğru/yanlış, weakenedBy[] {when[], healthPercent}
Step          text, effects: Effect[], nextStageId?, outcomeId?
Discovery     via, npcId?, newsId?, placeId?, dialogueId
Timing        mode, eventId?, limitHours: sayı?, minOfferHours: sayı, warnHoursLeft: sayı[]
              expiredOutcomeId?, lateDialogueId?
Cancellation  when: Condition[], outcomeId?, text
QuestOutcome  id, result, journalText, effects: Effect[]
Redemption    outcomeIds[], afterHours: sayı, when: Condition[], dialogueId, maxUses: 1
              cost: Cost?, effects: Effect[]
```

| Alan | Değerler |
|---|---|
| `category` | `economicCrisis`, `personalDispute`, `politics`, `crimeJustice`, `culture`, `exploration`, `pastDecision` |
| `mode` (aşama) | `talk`, `investigate`, `route`, `combat`, `decision` |
| `mode` (süre) | `none`, `hours`, `worldEvent` |
| `via` | `npcTopic`, `news`, `place` |
| `result` | `success`, `partial`, `failure`, `abandoned`, `expired` |
| `stat` | `str`, `dex`, `con`, `int`, `wis`, `cha` |
| Görev durumu | `locked`, `offered`, `active`, `completed`, `failed`, `missed` |

**İşleyiş**

1. `start.when` tutunca görev `offered` olur. Reddetmek durumu değiştirmez. Kabul edince `active` olur.
2. `Step` içinde `nextStageId` ve `outcomeId` alanlarından tam biri doludur. Aynı aşamaya dönmek geçerlidir.
3. `failure`, yalnız `check` varsa ya da `combat.fleeAllowed` doğruysa doludur. Savaşta zafer `success`, kaçış `failure` olur. Bir seçenekte hem `check` hem `combat` bulunmaz. Oyuncu ölürse oyunun mevcut ölüm kuralı işler.
4. Her seçim bir hak harcar; başarı da buna dahildir. `maxTries` dolunca seçenek o görevde kapanır. `retryAfterHours` doluysa sonraki deneme o kadar saat bekler.
5. `cost` seçenek seçilince, zardan önce alınır. Yetmiyorsa seçenek kapalı görünür ve nedenini yazar.
6. `success` ve `partial` sonuçları `completed`, diğerleri `failed` durumuna geçer. `cancellation.outcomeId` boşsa durum `missed` olur ve hiçbir sonuç uygulanmaz.
7. Vazgeçmek her aşamada açıktır ve `abandonOutcomeId` sonucunu uygular.
8. Görev kapanınca yalnız o görevin `questItems` eşyaları silinir. Bu eşyalar satılamaz. Dükkândaki ürünlerle verilen ödüller kalır.
9. Aktif görev sayısında sınır yoktur.
10. Kule finali seçildiğinde yeni görev açılmaz, bekleyen gecikmeli sonuçlar silinir.

**Süre**

- `worldEvent`: Görevin bitişi, olayın `cause: "time"` bitişinin mutlak saatidir. Ayrı sayaç tutulmaz.
- `hours`: Sayaç kabulde başlar.
- Kabul ekranı kalan saati gösterir. Kalan süre `minOfferHours` altındaysa görev teklif edilmez, `lateDialogueId` açılır.
- Hiç kabul edilmemiş görevin süresi dolarsa durum `missed` olur. Kişisel itibar ve ilişki değişmez.
- `expiredOutcomeId` yalnız görevi kabul etmiş oyuncuya uygulanır.

**Zayıflatma:** `weakenedBy` içindeki koşulu tutan her kayıt boss'un başlangıç canından `healthPercent` kadar düşürür. Toplam düşüş en fazla 60 olur.

## Dünya olayı

```text
WorldEvent        id, kind, title, settlementKeys[], stackGroup
                  start {when: Condition[], chancePercentPerDay: 1-100}
                  repeat {maxRuns: sayı, cooldownHours: sayı, stopWhen: Condition[]}
                  stages: WorldEventStage[], endings: WorldEventEnding[], linkedQuestIds[]
WorldEventStage   id, afterHours: sayı, text, effects: Effect[]
WorldEventEnding  id, cause, afterHours: sayı?, text, effects: Effect[]
```

| Alan | Değerler |
|---|---|
| `kind` | `supplyShortage`, `surplus`, `demandSurge`, `tradeBlock`, `socialTension`, `hazard`, `lastingState` |
| `cause` | `time`, `quest`, `condition` |
| Olay durumu | `idle`, `active`, `cooldown`, `retired` |

- `afterHours` olayın başlangıcından sayılır. Yalnız `cause: "time"` bitişinde doludur.
- Başlangıç şansı günde bir kez, gün değişirken atılır. Sonuç kayda yazılır; yükleyince yeniden atılmaz.
- `lastingState` dışındaki her olay kendi kendine biter. `lastingState` bir kez başlar, bitmez ve fiyatı en fazla %25 değiştirir.
- Olay altın, eşya, can, itibar veya oyuncu ilişkisi değiştiremez.
- Bütün `stopWhen` koşulları tutarsa olay `retired` olur. Dizi boşsa bu kural çalışmaz.
- `chancePercentPerDay: 100` ve boş `start.when`, olayın yalnız `startWorldEvent` ile başladığı anlamına gelir. Motor böyle bir olayı kendiliğinden başlatmaz.

## Sosyal anlaşmazlık

```text
Conflict        id, title, partyNpcIds[], cause, positions[] {npcId, says, authorNote}
                start {when: Condition[]}, linkedNewsIds[], linkedQuestId?
                maxOpenings: sayı, reopenAfterHours: sayı, fadeAfterHours: sayı, choices: ConflictChoice[]
ConflictChoice  id, atNpcId, label, when: Condition[], cost: Cost?, check: Check?, uses: 1, next
                success {text, effects[]}, failure? {text, effects[]}
```

- `next`: `open`, `cooling`, `resolved`. Yalnız başarıda uygulanır. Başarısız zarda anlaşmazlık açık kalır, seçenek kapanır.
- Durumlar: `dormant`, `open`, `cooling`, `inQuest`, `resolved`, `faded`.
- `atNpcId`, seçeneğin hangi kişiyle konuşurken çıktığını belirler.
- `cooling` durumu `reopenAfterHours` sonra yeniden açılır. Kullanılmış seçenek geri gelmez. Açılış hakkı biter veya `fadeAfterHours` dolarsa `faded` olur; sonuç uygulanmaz.
- Bağlı görev kabul edilince durum `inQuest` olur ve seçenekler kapanır. Görev kapanınca `resolved` olur.
- `authorNote` oyuncuya gösterilmez.

## Ekonomi ve itibar

```text
EconomySettlement   settlementKey, locationId?, hasTrade, linkedMarketKey?, categories[], defaultStock
EconomyCategory     id, name, service: Market|Blacksmith|Inn, offerIds[], essential
ReputationAudience  id, name, kind: settlement|faction|profession, settlementKey?, npcIds[], affectsPrices
EconomyLimits       eventPercentMin, eventPercentMax, discountPercentMax
                    stockUnits {none, scarce, normal, plenty}, restockEveryHours, restockUnits
                    questReputationMax, questRelationMax, questGoldMax {side, major}
```

**Fiyat sırası (yalnız isimli dokuz ticaret yeri)**

1. Mevcut taban fiyat
2. Etkin olaylardan aynı `stackGroup` içinde en güçlü artış ve en güçlü düşüş; gruplar arasında yine en güçlü artış ile en güçlü düşüş. İkisi toplanır, sonuç −%25 ile +%50 arasında tutulur. Çan görevinin azık zammı bu artışlardan biri sayılır.
3. Tek itibar katsayısı: +20 → 0,95; +40 → 0,90; +60 → 0,85; +80 → 0,80; −21 → 1,20; −41 → 1,50
4. En iyi tek indirim. Mevcut pazar indirimi, han indirimi ve `grantDiscount` birbirine çarpılmaz.
5. Yukarı yuvarlama, sonra satış fiyatı ve 1 altın tabanı
6. Son Un Arabası'nın yerel azık sözü: söz geçerliyse azık en çok 2 altındır. Diğer bütün adımlardan sonra uygulanır.

İsimsiz yerlerde mevcut fiyatlar aynen kalır.

**Stok:** `stockUnits` ürün başına adettir. Her ürün `restockEveryHours` saatte `restockUnits` kadar, seviyesinin adedine kadar dolar. Aynı kategoride birden çok seviye varsa öncelik `none`, `scarce`, `plenty`, `normal` sırasındadır. Stok seviyesi fiyatı kendi başına değiştirmez. `essential` kategorilerde `none` kullanılmaz. `lodging` için stok tutulmaz.

**İtibar:** −100 ile +100 arasında, `Story.Trust` alanından ayrı tutulur. Bir görev bir toplulukta en çok ±25, bir kişinin tek ilişki boyutunda en çok ±15 değiştirir. Mevcut sır ihlali cezası bu sınırın dışındadır.

## Diyalog

```text
Dialogue        id, npcId, entries[] {when: Condition[], nodeId}, nodes: DialogueNode[]
DialogueNode    id, text, choices: DialogueChoice[]
DialogueChoice  id, text, when: Condition[], action, questId?, nextNodeId?
```

`action`: `none`, `acceptQuest`, `leave`, `redeem`. İlk uyan giriş açılır, son girişin `when` dizisi boştur. `none` dışındaki eylemler konuşmayı kapatır. Yalnız `none` için `nextNodeId` doludur.

## Haber

```text
NewsDefinition  03-NEWS_EVENTS.json kaydının motorun okuduğu alanları:
                id, type, title, trueEvent, story {minChapter, exclusiveWith[], supersedes[], corrects[]}
                firstSource {npcId?, name}, canTell[] {npcId?, name}
                canLearn[] {npcId, arrival {minHours, maxHours}, path[]}
                secrecy {level: 0-4}, forgetAfterDays: sayı?, distortionChance: 0-100
                trigger {status: "manual", all: []}, playerResponses[4] {stance, text}
NewsReaction    id, npcId, eventId, heardFrom: network|player, heardVersion, kind, when: metin[], text
                relationEffect {trust, closeness, fear}, effect?, playerResponses?
RumorChain      eventId, versions[] {version, text, accuracy: accurate|distorted|legend, minRetellings}
SecretShare     id, newsId, teller: player|owner, ownerNpcId, toNpcId, reactionId, when: Condition[]
                breach: existingPenalty|none, warningText?
```

- `stance`: `confirm`, `deny`, `explain`, `exploit`. `playerResponses` tepkide `null` ise haberdeki dört cevap kullanılır.
- Haberdeki `type` ve tepkideki `kind`, `Content/Social` içindeki mevcut değerlerdir.
- `manual` haber kendiliğinden başlamaz, `startNews` ile bir kez başlar. İkinci `startNews` etkisizdir.
- Tepkideki `when` mevcut `ResidentData.Matches` sözlüğünü kullanır, `Condition` değildir.
- `arrival` değerleri mevcut yol tablosundan hesaplandı. Kişi haberi varış saatinden önce bilmez.

**Sır aktarımı**

1. Gizliliği 4 olan haber yalnız bir `secretShares` kaydıyla yeni kişiye geçer.
2. `teller: "player"` için oyuncunun sırrı öğrenmiş olması gerekir. `ownerNpcId`, haberin ilk kaynağıyla aynıdır.
3. Alıcı sırrı biliyorsa aktarım uygulanmaz ve ikinci ceza verilmez. Farklı alıcı ayrı sonuç doğurur.
4. `when`, hem seçenek gösterilirken hem uygulanırken denetlenir. Aynı seçimde önce sonuçlar, sonra durum değişikliği işlenir.
5. `warningText` seçimden önce gösterilir ve onay istenir. `existingPenalty`, `SocialNews.Tell` içindeki −25 güven ve −15 yakınlık cezasıdır.
6. `teller: "owner"` ceza vermez, kaynağı sahibin kendisidir. Haber henüz başlamamışsa bu aktarım onu başlatır.
7. Yeni tepki listeye eklendiği için sır, `secretShares` izin vermeden kişinin haber menüsünde görünmemelidir.

## Öneriler

```text
NPCProposal    id, status: "proposal", name, race, settlementKey, job, goal, secret, voice, knowledge
               relationships[] {npcId, note}, questIds[], fallbackNpcId?, artNote
EnemyProposal  id, status: "proposal", name, visualAssetId, idleArtRef, attackArtRef, biome
               healthBase, healthPerLevel, healthCap, armorClass, classId, ability, rewardGold, note
PlaceProposal  id, status: "proposal", name, anchorSettlementKey, hoursFromAnchor, biome, description, artRef
```

- Önerilen kişinin programı ve bağımsız diyaloğu yoktur. Yalnız görev aşamasında adıyla görünür.
- Önerilen mekân haritaya yeni konum eklemez. Görev içinden, bağlı yerden `hoursFromAnchor` saatte gidilir ve aynı sürede dönülür.
- `artRef` mevcut bir görseli gösterir. Yeni görsel üretilmedi.
- Boss canı `min(healthCap, healthBase + healthPerLevel × seviye)` olur. Savaş ödülü `rewardGold` değeridir ve görevin altın sınırına dahildir.

## Koşullar (31)

Her koşulda `kind` bulunur. `negate: true` sonucu ters çevirir. Bir dizideki koşulların hepsi gerekir; boş dizi doğrudur. Bilinmeyen `kind` yükleme hatasıdır. `min` ve `max` sınırları dahildir ve en az biri yazılır.

| `kind` | Alanlar | Anlamı |
|---|---|---|
| `always` | | Her zaman doğru |
| `storyFlag` | `key`, `oneOf?` | `Story.Flags` |
| `sessionFlag` | `key`, `oneOf?` | `Session.Flags` |
| `sessionFlagPrefix` | `key` | Bu metinle başlayan bir anahtar var |
| `storyEventCompleted` | `key` | Hikâye olayı bitmiş |
| `questStatus` | `key`, `oneOf` | Mevcut C# görevinin durumu |
| `anyOf`, `allOf` | `conditions[]` | Biri veya hepsi |
| `chapter`, `dayCount` | `min?`, `max?` | Bölüm, gün |
| `hourRange` | `from`, `to` | `from` dahil, `to` hariç. `from > to` gece yarısını geçer. Eşitlik hatadır. |
| `playerInSettlement` | `settlementKey` | Oyuncu bu yerde |
| `playerGold` | `min?`, `max?` | Altın |
| `playerItem` | `itemId`, `min` | Dükkân ürünü ya da görev eşyası |
| `playerTrait` | `trait: race\|class`, `oneOf` | Halk veya sınıf kimliği |
| `storyTrust` | `region`, `min?`, `max?` | Yalnız okunur |
| `npcMemory` | `npcId`, `memory` | `npc:<id>:memory:<anı>` |
| `npcRelation` | `npcId`, `dimension`, `min?`, `max?` | Kişinin oyuncuya bakışı |
| `npcKnowsNews` | `npcId`, `newsId`, `maxVersion?` | Haber kişiye ulaşmış |
| `playerKnowsNews` | `newsId` | Haber başlamış (`social:event:<id>`) |
| `livingFlag` | `key`, `oneOf?` | `living:` bayrağı |
| `livingQuestStatus` | `questId`, `oneOf` | Yaşayan görev durumu |
| `livingQuestOutcome` | `questId`, `oneOf` | Yaşayan görevin sonucu |
| `worldEventActive` | `eventId`, `stageId?` | Olay sürüyor; aşama yazılırsa o anki aşama budur |
| `worldEventEnded` | `eventId`, `oneOf?` | Son seferin bitiş kimliği |
| `conflictStatus` | `conflictId`, `oneOf` | Anlaşmazlık durumu |
| `reputation` | `audienceId`, `min?`, `max?` | Topluluk itibarı |
| `npcBond` | `fromNpcId`, `toNpcId`, `dimension`, `min?`, `max?` | Mevcut değer + kayıtlı değişim |
| `stockLevel` | `settlementKey`, `priceCategory`, `oneOf` | O anki stok seviyesi |
| `clue` | `clueId` | Bu görevde bulunmuş ipucu |
| `counter` | `counterId`, `min?`, `max?` | Bu görevin sayacı |

`dimension`: `trust`, `closeness`, `fear`.

## Sonuçlar (23)

Her sonuçta `id` ve `type` bulunur. `id` kendi kaydı içinde benzersizdir.

| `type` | Alanlar | Kural |
|---|---|---|
| `changeGold` | `amount` | Yalnız pozitif |
| `loseGold` | `amount` | En çok oyuncudaki kadar alır |
| `changeHealth` | `amount` | En az 1 can bırakır |
| `giveItem` | `itemId`, `count` | Dükkân ürünü veya görev eşyası |
| `advanceHours` | `hours` | Zaman ilerler |
| `tellNews` | `shareId` | `secretShares` kaydını uygular |
| `startNews` | `newsId` | Yalnız `12-NEWS.json` haberleri |
| `changeNpcRelation` | `npcId`, `dimension`, `amount` | Yalnız mevcut 23 kişi |
| `changeNpcBond` | `fromNpcId`, `toNpcId`, `dimension`, `amount` | Yalnız mevcut 67 ilişki; −100/+100 |
| `changeReputation` | `audienceId`, `amount`, `reasonText` | |
| `changePrice` | `settlementKeys[]`, `priceCategory`, `percent`, `durationHours?` | Yalnız olayda |
| `changeStock` | `settlementKeys[]`, `priceCategory`, `level`, `durationHours?` | Yalnız olayda |
| `grantDiscount` | `settlementKey`, `priceCategory`, `percent`, `durationHours` | Oyuncuya özel, 1–25 |
| `setLivingFlag` | `key`, `value` | `living:` ile başlar |
| `addClue` | `clueId` | Yalnız görevde |
| `changeCounter` | `counterId`, `amount` | Yalnız görevde; sınırlar içinde kalır |
| `learnSecret` | `npcId`, `memory` | Görevde öğrenilen sırrı sohbette öğrenilmiş sayar |
| `startWorldEvent` | `eventId` | Etkin veya emekli olayda etkisiz |
| `endWorldEvent` | `eventId`, `endingId` | Etkin değilse etkisiz |
| `startQuest` | `questId` | Görevi teklif eder, kabul etmez |
| `startConflict`, `endConflict` | `conflictId` | `endConflict` durumu `resolved` yapar |
| `scheduleEffects` | `afterHours`, `cancelWhen[]`, `effects[]` | İç içe kullanılmaz |
| `cancelScheduled` | `effectId` | Bekleyen sonucu siler |

`durationHours: null` yalnız olay aşamasında geçerlidir ve olay bitene kadar sürer. Yeni bir aşama öncekinin etkilerini kaldırmaz.

**Tek uygulama:** Sonuç uygulanınca `living:applied:<kayıt>:<sonuç>` yazılır. Dünya olayında araya sefer sayısı girer: `living:applied:<kayıt>:<sefer>:<sonuç>`. Aynı anahtar varsa sonuç yeniden uygulanmaz. `onlyRun` yazılmışsa sonuç yalnız o seferde çalışır.

**Gecikmeli sonuç:** Zamanı gelince `cancelWhen` doluysa ve bütün koşulları tutuyorsa silinir. Boş `cancelWhen` iptal etmez. Uyku gibi uzun atlamalarda, vadesi gelenler saat sırasıyla uygulanır.

**Aynı saatte sıra:** oyuncunun seçimi, gecikmeli sonuçlar, olay aşamaları, olay bitişleri, görev süreleri.

## Kimlikler

- Yeni kayıtlar `living-`, bayraklar `living:` ile başlar. Kelimeler İngilizce ve kebab-case yazılır.
- Kayıt kimlikleri bütün oyunda benzersizdir. Aşama, seçenek, sonuç, ipucu, sayaç ve etki kimlikleri kendi kaydında benzersizdir.
- `settlementKey`, NPC dosyalarındaki 18 yerleşim anahtarıdır. Harita kimliği `06-ECONOMY.json` içinde `locationId` alanındadır.
- `placeId` bir yerleşim anahtarı ya da `08` dosyasındaki mekân önerisidir.

## Dokunulmayanlar

Hiçbir kayıt `Story.Trust`, `Story.Flags`, ana görev, final veya Yol Taşı verisini değiştirmez.
