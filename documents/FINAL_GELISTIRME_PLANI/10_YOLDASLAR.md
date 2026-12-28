# 10 • Yoldaşlar

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](09_TANRILAR_VE_INANC.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Oyuncu en fazla iki etkin yoldaşla dolaşabilsin. Her biri geçmişi, sınırları ve sesi olan bir kişi gibi davransın. Bu son özellik aşamasıdır. Yeni bir geliştirme listesi açma.

## Uygula

1. Önce mevcut karakter ve görev kadrosunu, savaş taraflarını, kampı, harita piyonunu ve kayıt biçimini incele. Mevcut yerleşim çalışanlarını görevleri aksayacak biçimde yanına alma. İlk pilot için Enver’in kurduğu düzene inanan biri ile iç savaşta ailesini kaybetmiş uzun ömürlü bir elf tasarla. Bu ikisi tasarım önerisidir. Kanonda ters düşen ayrıntıyı düzelt. Önceki konuşmadaki 8–10 kişilik öneriyi zorunlu kadro sayma. İki kişiyi tam oynanabilir yap, kadro genişlemesini yalnız mevcut onaylı karakterlere uygula.
2. Her yoldaş için farklı tanışma, katılma koşulu, kişisel amaç, savaş rolü, ahlaki sınır, sadakat kırılması, en az iki sonuçlu kişisel görev ve final yankısı oluştur. İlişki güvene dayansın. Uygun yetişkin karakterlerde karşılıklı rızaya dayalı yakınlaşma isteğe bağlıdır. Reddetmek temel ilerlemeyi kapatmasın.
3. Teklif, katılma, kampta bekleme, etkin grup değişimi, gönüllü ayrılık, çatışma, önceden işaret edilmiş ihanet ve kalıcı ölüm durumlarını sakla. Aynı kişi hem evde hem grupta bulunmasın. Görev eşyasının tek taşıyıcısı ayrılırsa güvenli teslim yolu üret. Ayrılan, ölen veya haberi duymayan biri sahnede konuşmasın.
4. Grup savaşında sıra, hedef, ön ve arka hat, erişim, isabet, alan hasarı, iyileştirme, yaralanma, ekipman ve ustalık kurallarını gerçek taraflarla uygula. Oyuncuya yoldaşın hedefini ve hamlesini anlayabileceği kontrol ver. İki, üç ve daha çok düşmanla portreler çakışmasın. Kaçış, ganimet, TP ve görev sonucu savaş başına bir kez işlensin.
5. Kampta nöbet, ateş başı konuşmaları ve iki yoldaşın birbirine tepkisi olsun. Haritada tıklamayı kapatan ek piyonlar oluşturma. Vicdani itirazı olan biri tehdide müdahale edebilsin. Oyuncu itirazı ve bilinen bedeli görsün. Gizli kararı yalnız gerçekten oradaysa ya da haber ulaştıysa bilsin.
6. Marcus’un defteri bu iki yoldaşın farklı görüşlerini ortaya çıkarsın. Y06 öncesi gerçeği bilmesinler. Vaelor’un planlı ilk darbesini oyuncu alır. Yoldaşlar diriltmeyi engellemez, senaryo yüzünden kalıcı ölmez ve ikinci savaşa yanlışlıkla çoğalarak dönmez. Kalıcı kayıp riski önceden bildirilsin. Dört ana finalin üstüne kısa kişisel sonuçlar ekle.

## Kabul ve kapanış

- Yalnız, tek yoldaş ve iki yoldaş ile aynı ana görev ve savaşı dene. Üçüncü etkin üye, tekrar katılma ve çift ödül açıklarını kontrol et.
- Kampa bırakma, kayıt yükleme, düşük güven, çatışma, ayrılık, ölüm ve kişisel görev yarıda kaldığında zorunlu ipucunun ulaşılır olduğunu doğrula.
- İki yoldaşla Voss evine gir. Defter sahnesini oynat ve yeniden izle. Anı ve ilişki puanı yinelenmesin. Ölen yoldaş epilogda canlı görünmesin.
- 00 dosyasındaki son kabulü uygula. Özellikle eski kayıt, Kule’ye tek giriş, iki Vaelor karşılaşması ve dört finalin durumunu raporla. Kalan gerçek hataları önem sırasına diz. Onaylı özellik listesi burada kapanır.

## Çalışma kaydı

- Durum — Denetime hazır (teknik denetim geçti, son kabul açık)
- Başlangıç durumu ve mevcut kod —
  - Oyunda yoldaş yoktu. Savaş ekranı yalnız tek oyuncuya karşı bir ya da üç düşmanı biliyordu, kampta tek kişi oturuyordu.
  - Hazır olanlar: `PlayerCharacter` yara, ustalık, ekipman ve etkileri kendi içinde taşıyordu. `BattleArts` tek savaşçıya bağlıydı. Bu yüzden yoldaş ayrı bir sınıf değil, aynı bedeni kullanan ikinci ve üçüncü savaşçı oldu.
- Kadro —
  - **Edda Hale**, insan, kır saçlı yol çavuşu. Tharok’a inanır. Cedric Hale’in soyundan gelir, Enver’in kurduğu düzene “usul” diye inanır. Kısa konuşur, sayar, rapor verir. Susunca eşya toplar. Ön safta durur, siper alınca yakın saldırılar ona gelir.
  - **Yurien Aevaris**, 471 yaşında elf hekim. Nymera’ya inanır. Eşi Naevia ile kızı Mirel iç savaşta gizli vadide kaldı. Uzun ve nazik konuşur, “geçenlerde” dediği iki yüz yıldır, her şeye kâğıt bağlar. Susunca bir kelime yazıp cebine koyar. Arka saftan arbaletle vurur, şifasını istediğin kişiye verir, yere düşeni kaldırır.
  - İkisi yanık tencere dibi için kavga eder, Kızıl Gece ile Sessiz Kış’ı tartışır, bir sabah Yurien yoklamada olmayan askerin yerine “burada” der.
- Ne nerede —
  - **Tanışma**: Edda, arşiv bölümünden sonra Kızılburç’tan çıkan yolda (2,0), dokuz kâseyle. Katılmak için açık suç hesabı olmamalı. Yurien, aynı bölümden sonra Yeşilgeçit Hanı’nda. Katılmak için bir Yol Taşı uyanmalı. Reddedilen teklif açık kalır, YOLDAŞLAR sayfasındaki ÇAĞIR o yerde çalışır.
  - **YOLDAŞLAR sayfası**: haritada `Y` ya da sol üstteki düğme, kampta alttaki düğme. Yanıma gel, kampta kalsın, saf, kendi bilir, ekipman, yara sarma, ayrılık, yakınlığı bitirme.
  - **Kişisel görevler**: Yoklama (Kızılburç, sonra Altın Liman; üç son) ve Aynı Renk İki Şişe (Sazlık; üç son). Sahibi ölür ya da dostça ayrılırsa görev eşyası oyuncuya kalır ve aynı yerlerde yalnız da biter. Küserek giden eşyasını götürür, görevi kapanır.
  - **İtiraz**: tehdit, suç ve 24 hikâye seçiminde zar atılmadan önce açılır. Sözü, güven bedelini ve bilinen sonucu yazar. Yurien güveni 30’un altındaysa tehdidin önünde durur, kampa yollanmadan tehdit işlemez.
  - **İhanet**: Edda ilk suçta uyarır, uyarısı sayfada durur. Sonraki suçun itiraz penceresi “seni nöbetçiye bildirir” diye yazar. Yine de yapılırsa gider ve gördüğü olaylarda ifade verir.
  - **Çatışma**: Marcus’un defterinde taraf tutmak karşıdakine 8 güven kaybettirir, tuttuğuna 8 kazandırır. Sonunda birinin güveni 30’un altında kalıyorsa araları açılır, seçenek bunu önceden yazar. O sırada ikisi birlikte yürümez. Kampta tuz sahnesi barıştırır.
  - **Defter (Y06)**: yankı bitince yanındakilere göre üç ayrı sahne. Orada olmayan bilmez, kampta sen gösterince öğrenir. Yeniden izlemek sahne ve güven getirmez.
  - **Final**: epilogdan sonra ayrı bir sayfa. Dört final, görev sonu, defter ve Vaelor kararı satırları değiştirir.
- Son doğrulanan adım ve değişen dosyalar —
  - **Yeni, kurallar** (`src/RetroRpg.Core/Companions`): `CompanionData.cs`, `Companion.cs`, `Companions.cs` (durum, güven, ekipman, dinlenme, bekleyen sahne, kayıt), `CompanionScene.cs`, `CompanionScenes.cs`, `CompanionScenes.Camp.cs`, `CompanionQuests.cs`, `Conscience.cs` (itiraz, beğeni, haber, ihbar), `PartyRules.cs` (erişim, hedef, sertleşme, kendi başına hamle), `CompanionEpilogue.cs`.
  - **Yeni, ekranlar**: `CombatScreen.Party.cs`, `CompanionScreen.cs`, `CompanionSceneScreen.cs`, `CompanionObjectionScreen.cs`, `CompanionCamp.cs`, `CompanionArt.cs`, `CompanionChecks.cs`.
  - **Yeni, testler**: `CompanionTests.cs`, `PartyReport.cs` (`--party-sim <dosya>`).
  - **Kısa ekler**: `GameSession` (alan, saat, kayıt), `SaveModels` (`Companions` alanı), `ItemSaveMapper.Single`, `EnemyNpc.Harden`, `StoryEvent.EnemyTurn` (isteğe bağlı hedef), `StoryConsequence` (tam tedavi), `StoryCatalog` (görevler, olaylar, iki `Next`), `Camp.Night`, `Inn.Rest`, `CampScreen`, `CampArt`, `MapScreen` (düğme ve `Y`), `EchoScreen` (tek satır), `StorySceneScreen` (itiraz ve beğeni), `JusticeScreen`, `GuardDialogueScreen`, `ForgeScene`, `LocalDisputeScreen`, `ResidentsScreen.Pair/Ledger` (itiraz kapısı), `EndingScreen`, `SoakChecks`, iki `Program.cs`.
  - **Savaş ekranı**: `CombatScreen.cs` ve `Formation`, `Techniques`, `Bag`, `Result`, `Animation` parçaları sırası gelen kişiyle çalışır.
  - `MainGameForm`: `ShowStory` (yoldaş sahnesi), `ShowMap` (bekleyen sahne), `ShowCompanions`, `ShowAfterEcho`, `ShowMapAt`. Beş ekran haritanın hemen açıldığını varsayıp dönüştürme yapıyordu, araya sahne girince çöküyordu. Rastgele oyun denetimi buldu, hepsi `ShowMapAt` kullanıyor (`EvidenceScreen`, `GreenfordScreen`, `InvestigationScreen`, `PeaksScreen`, `RegionalScreen`).
- Alınan kararlar ve kayıt uyumluluğu —
  - **Beden**: yoldaş seviyesi oyuncununkine eşittir, ayrıca deneyim almaz. Kendi eşyası geçmez, verdiklerin ayrılınca ve ölünce döner. Çalıntı malı ikisi de almaz.
  - **Sıra**: herkes kendi inisiyatifini atar. Panelde düşmanın o an kime vuracağı yazar, hedef yalnız görünen duruma bağlıdır. Avcı en yaralıya, uzaktan vuran arka safa, baş düşman sırayla herkese, ötekiler son vurana gider.
  - **Arka saf** iki taraf için aynıdır ve uzaktan vuran silah ister. Yakın silaha geçen öne çıkar.
  - **Oyuncu düşünce savaş bitmez**, ayakta biri kaldıkça sürer. Kimse kalmazsa bilinen ölüm ekranı açılır. Yalnız oyuncuda hiçbir şey değişmedi. Oyuncu yerdeyken herkes KENDİ BİLİR durumundaysa yönetim düğmeleri sonuç kartında durur, yoksa bir daha geri alınamazdı.
  - **Kalıcı ölüm** yalnız sarılmamış derin yarayla savaşa giren biri düşerse olur. Savaş başlamadan pencere sorar: yanımda dövüşsün ya da geride dursun. Savaşın içinde açılan yara o savaşta ölüm getirmez. Hikâye savaşlarında kimse kalıcı ölmez.
  - **Düşman**: yoldaşla birlikte can, isabet ve hasar artar. Seviye 3’ten sonra iki yoldaşla yolda bir düşman daha katılır (en çok dört). Altın, deneyim, ganimet ve görev sayımı yalnız asıl gruptan gelir, üç durumda da aynıdır.
  - **Meydan okuma** teke tektir. Üç Yol Taşı’nın savaş bonusu yalnız oyuncunundur.
  - **Vaelor**: ilk savaşta oyuncu önce davranır, hüküm yalnız ona iner, o savaşta düşman sertleşmez. Süvari’yi yoldaşlar görmez. Diriltmeden sonra ikisi de iyileşmiş olarak bir kez döner.
  - **Kayıt**: SaveVersion 5 kaldı. `Companions` isteğe bağlı alandır, kimseyle tanışılmadıysa yazılmaz. Öteki izler `companion:` önekli hikâye bayraklarıdır. Tanınmayan kişi, bozuk durum ve aşırı sayı güvenli okunur.
  - **Belgeden çıkarım**: Cedric’in soyunun sürdüğü, Sylwen’in çırağının Yurien olduğu ve Edda’nın devriyesinin köprüdeki silinmiş devriye olabileceği oyuna bu aşamada eklendi. Belgede bunlara ters bir satır yok. Kullanıcı üçünü de 25 Aralık 2026’da onayladı. Vaelor’un vadi haritası `EVRENIN_HIKAYESI.md` VIII. bölüme dayanır, yalnız arşivi Yurien’le gezen oyuncu duyar.
- Denge — `--party-sim`, dört sınıf, satır başına 4 × 600 dövüş. İki taraf da kural dışı bonus almaz, iksir ve kaçış yoktur, yoldaşlar kendi bildiğini yapar.

| Savaş | Sv. | Yoldaş | Kazanma % (en düşük–en yüksek sınıf) | Tur | Oyuncu hasarı | Yoldaş hasarı | Oyuncu düştü % | Düşen yoldaş |
|---|---|---|---|---|---|---|---|---|
| Tek kurt | 1 | 0 | 84–97 | 1,8 | 3,7 | 0,0 | 0,0 | 0,00 |
| Tek kurt | 1 | 1 | 98,2–99,5 | 1,8 | 3,8 | 0,4 | 6,3 | 0,01 |
| Tek kurt | 1 | 2 | 100–100 | 1,8 | 3,1 | 0,3 | 4,6 | 0,00 |
| Kurt ve gözcü | 3 | 0 | 68,3–96 | 4,0 | 10,7 | 0,0 | 0,0 | 0,00 |
| Kurt ve gözcü | 3 | 1 | 98,5–100 | 3,4 | 4,9 | 5,8 | 2,6 | 0,01 |
| Kurt ve gözcü | 3 | 2 | 92,8–99,5 | 4,5 | 8,1 | 11,9 | 2,6 | 0,15 |
| Üçlü grup | 6 | 0 | 42,7–93,2 | 5,7 | 22,5 | 0,0 | 0,0 | 0,00 |
| Üçlü grup | 6 | 1 | 95,7–99,8 | 4,7 | 14,7 | 8,9 | 5,3 | 0,02 |
| Üçlü grup | 6 | 2 | 86,7–98,8 | 6,0 | 15,3 | 30,8 | 2,5 | 0,24 |
| Göz Piskoposu | 5 | 0 | 99–100 | 2,3 | 4,8 | 0,0 | 0,0 | 0,00 |
| Göz Piskoposu | 5 | 1 | 100–100 | 2,6 | 6,7 | 3,6 | 0,2 | 0,00 |
| Göz Piskoposu | 5 | 2 | 100–100 | 2,8 | 8,0 | 8,4 | 0,0 | 0,00 |
| İkinci Vaelor | 6 | 0 | 99,5–100 | 2,8 | 5,9 | 0,0 | 0,0 | 0,00 |
| İkinci Vaelor | 6 | 1 | 100–100 | 3,1 | 7,7 | 4,5 | 0,0 | 0,00 |
| İkinci Vaelor | 6 | 2 | 100–100 | 3,4 | 8,0 | 11,1 | 0,0 | 0,00 |

- Tablonun okunması — yalnız oyuncuda düşmek yenilgidir, o yüzden düşme sütunu orada sıfırdır. Tek yoldaş çoğu savaşta en rahat seçim, iki yoldaşta düşman da kalabalıklaştığı için kazanma biraz iner ama yalnız oyuncunun altına düşmez. İki baş düşman, tam canla başlayan yalnız oyuncuya karşı bu ölçümde zaten %99’un üstünde kaybediyor. Bu zorluk eskiden beri böyle, burada değiştirilmedi.
- Basış — gerçek ekranda, rastgele hamleyle, üç düşmana karşı tur başına ortalama basış (koşul başına 6 savaş): yalnız 6,5, bir yoldaş KENDİ BİLİR 5,8 ya da SEN YÖNET 7,3, iki yoldaş KENDİ BİLİR 6,8 ya da SEN YÖNET 9,1. Bir kare iki yoldaşla ortanca 27 ms, yalnızken 23 ms.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - Release derlemesi 0 uyarı, 0 hata. 368 testin tamamı geçti, 24’ü bu aşamada eklendi.
  - `--companions`: 368 görüntü, eksik resim ve taşan yazı yok. Son derlemede arka arkaya 7 kez temiz geçti.
  - Eski kipler, hepsi hatasız: `mastery formation dodge combat-motion wounds injuries support-actions battle-art ambush wait-qa camp screenshots echoes law saves guilds roots street-qa forge-qa disputes-qa ledger-qa inn-qa fear-respect-qa`.
  - `--soak` 27–42: on altı rastgele oyun, toplam 26396 hamle, çökme ya da bozuk kayıt yok. Artık yoldaşlı savaş, küslük, yara ve kayıt karşılaştırması da rastgele oynanıyor.
  - Yalnız oyuncunun destek hamlesi kareleri bu aşamadan önceki koşuyla bit bit aynı (52/52).
  - Eski kayıt, iki Vaelor savaşı ve dört final: `CompanionTests.cs` içinde yalnız, tek ve iki yoldaşla prologdan finale oynanıyor. Final koşulları ve asıl epilog metinleri değişmedi.
- Oyunda nasıl denenir —
  1. Arşiv bölümünü bitir, Kızılburç’tan herhangi bir yöne çık. Yol ağzında Edda var.
  2. Yeşilgeçit Hanı’na gir, Yurien’le tanış. Bir Yol Taşı uyandırıp hana dön, haritada `Y`, ÇAĞIR.
  3. Bir savaşa gir. Sağ üstteki düğmelerle her birini SEN YÖNET ya da KENDİ BİLİR yap. Yurien’in sırasında BÜYÜ, KİME düğmesiyle şifayı seç.
  4. Kampta ateş yak, oturanlardan birine tıkla. İkisi de varsa aralarına da tıkla. GECEYİ GEÇİR içinde nöbeti birine ver.
  5. Edda yanındayken bir kese yokla, sonra vazgeç. Yurien yanındayken kışla nöbetçisini tehdit et.
  6. Voss evinde Y06’yı ikisiyle birlikte dinle.
- Eksik, engel veya devam adımı —
  - Engel yok. Elle baştan sona oynanmadı, akış ve denge gerçek oyunda görülmeli.
  - Çizim geçici: iki yoldaş da hazır oyuncu bedeniyle çiziliyor, saç ve kıyafet rengi kodla değişiyor. Portreyle beden tam benzemiyor. İstenirse gereken kareler: Edda ve Yurien için ayrı ayrı 256×256 savaş karesi (hazır, saldırı, siper, isabet, düşme, üç yaralı, kaçınma), kampta oturma ve uyuma. Sahne resmi olarak da yol ağzındaki dokuz kâse ve Sazlık’taki ev (800×540) iyi durur. Şimdi kervan resmi ve Fen’in evi kullanılıyor.
  - Yoldaşların sesi yok, sokakta ve yerleşim çizimlerinde görünmezler.
- Birleştirme (asıl projede) —
  - İnanç işiyle beş ortak dosyada iki ekleme yan yana durdu, ikisi de korundu. Ortak testler `TogetherTests.cs`: aynı kayıt, aynı gece düş ve nöbet, tapınakta yoldaş, zorunlu yenilgi ve finaller.
  - Edda’nın sahneleri Kızıl Gece’nin kervan resmini kullanıyordu. Kullanıcı o resimleri değiştireceği için ayrı kopyaya alındı (`echoes/yol-agzi.png`).
  - Yerel dövüşlerde KAÇ yazısı düğmenin simgesine biniyordu, bu aşamadan eski bir kusurdu, düzeltildi.
- Son düzeltme oturumu, 25 Aralık 2026 —
  - Baş düşman baskısı yoldaş başına %90 candan %100 cana çıktı, isabet +1 ve hasar +3 aynı kaldı. İki yoldaş hiçbir sınıfta kazanma oranını düşürmüyor.
  - Yukarıdaki denge tablosundaki Göz Piskoposu ve ikinci Vaelor satırları eskidir. O ölçüm düşmana oyunda hiç kullanmadığı ağır saldırıyı yaptırıyordu. Güncel tablo [toplu raporun](RAPOR_06_10.md) 13. bölümünde.
  - Son savaşa oyuncu ve yoldaşlar tam güçle girer. Önceden az canla kaydedilen oyun orada kilitlenebiliyordu.
- Bağımsız kabul sonucu — 28 Aralık 2026. Yoldaş katılımı, ayrılık, kişisel görevler, defter, ekip büyüklüğü ve dört epilog için otomatik testler geçti. --companions 400 görüntü üretti. Teknik denetim geçti. Son kabul için 00 dosyasındaki elle oynama kontrolleri bekleniyor. Release derlemesi hatasız ve uyarısız. 409/409 test geçti. Yerel denetim çıktıları `qa/kapanis-test` altında. Görseller örnekleme ile incelendi.

Sonraki adım [ana plandaki son kabul](00_ANA_PLAN.md).

28 Aralık 2026 — Teknik kabul tamamlandı. Önceki yoldaş denetimi ve son savaşın ardından dört ayrı kayıtla final doğrulaması ana planda kayıtlı. Son savaş tek karakterle oynatıldı. Bu koşuda yoldaşlı savaş tekrarlanmadı.
