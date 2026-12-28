# 02 • Suç, tanık ve aranma

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](01_DINAMIK_DUNYA.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Oyuncu, suçu kimin gördüğünü, hangi yerleşimde arandığını ve sorunu hangi yoldan çözebileceğini anlayabilsin. İlk uçtan uca örnek Yeşilgeçit pazarında bir eşya ve tanığın ifadesi olsun. Sonra aynı kuralları gerçek mağaza ve ev etkileşimleri bulunan bölgelere taşı.

## Uygula

1. World/Residents.cs, SocialNews.cs, SocialDialogue.cs, SocialAccess.cs, LivingWorld.FearRespect.cs, LivingEconomy.cs, ShopScreen.cs ve GuardDialogueScreen.cs dosyalarını incele. Mevcut hırsızlık haberlerinin taslak koşullarını doğrula. Suç, suçun bilinmesi ve oyuncunun teşhis edilmesi ayrı durumlar olsun.
2. Sahibi belirli eşyalarda hırsızlık, yankesicilik ve eve/dükkâna izinsiz girme eylemlerini açık seçimlerle ekle. Normal inceleme, görev eşyasını alma veya sahipsiz sandık otomatik suç olmasın. Çalınan eşyanın kaynağını envanterde izle. Sonsuz çalma, satma ve geri alma döngüsünü engelle.
3. Olay anındaki yer, program, erişim, görünürlük ve kimlik bilgisini kullan. Her NPC aynı anda tanık sayılmaz. Tanık yoksa otomatik ödül koyma. Sonradan bulunan kanıt önce olayı ortaya çıkarır. Kimlik bağı yoksa oyuncuya doğrudan ceza verme. Kılık değiştirme tanınmayı etkileyebilir, mevcut dosyayı silmez.
4. Tanık susabilir, ifade verebilir veya yardım isteyebilir. İkna, ödeme, tehdit ve itiraf yollarında uygun zar ve bedelleri göster. Cesaret ve korumayı mevcut ThreatBlock üzerinden denetle. Korku, saygı ve haberleşme sonuçları bir kez işlensin. Aynı şahitlik her ekran açıldığında para ödülünü büyütmesin.
5. Yerel arama, bildirimin ulaştığı diğer bölgeler, ödül avcıları ve yüzleşme akışını kur. Ceza ödeme, mal iadesi, teslim olma, uygun rüşvet, hapiste zaman geçirme ve kaçışın farklı sonuçları olsun. Parasız oyuncuya uygulanabilir çıkış bırak. Zorunlu hikâyede arka arkaya tutuklama döngüsü oluşmasın.
6. Günlükte bilinen suç, yetkili bölge, bedel, çözüm yolu ve sürenin anlamı görünsün. Gizli tanığın adını sızdırma. Aranma ile kişisel korkuyu tek sayıya dönüştürme.

## Kabul

- Tanıksız, tek tanıklı, çelişkili tanıklı, kanıtlı fakat kimliği belirsiz ve yanlış teşhis düzeltilen örnekler çalışsın.
- Aynı eylem gündüz ve boş dükkânda farklı sonuç verebilsin. Haber ulaşmadan diğer yerleşimde tutuklama olmasın.
- İfade öncesi, hapiste ve mal iadesi sonrası yükleme yap. Para, eşya, ceza ve oyun saati tam bir defa değişsin. Kapanmış veya taşınmış karakol için güvenli alternatif sağla.

## Çalışma kaydı

- Durum — Tamam (24 Aralık 2026)
- Başlangıç durumu ve mevcut kod — Aşama 01 kabul edilmişti, testler 184/184. Pazar hırsızlığı haberi taslaktı ve hiç başlamıyordu. Suç, tanık, aranma ve hapis kodu yoktu.
- Son doğrulanan adım ve değişen dosyalar — Altı uygulama maddesi de bağlandı.
  - Yeni: `Content/Justice/justice.json` (18 yerin yasası, 40 tanığın sözü), `World/Justice.cs` (kayıt, tanıklık, teşhis, günlük), `World/Justice.Acts.cs` (plan, eylem, tanıkla konuşma, iade), `World/Justice.Law.cs` (yetkili, hücre, avcı), `Screens/JusticeScreen.cs`, `JusticeChecks.cs` (`--law` kipi), `tests/JusticeTests.cs`.
  - Bağlantılar: `GameSession`, `LivingEconomy`, `LivingActions`, `LivingWorld.FearRespect`, `NewsCatalog`, `Item`, `ShopCatalog`, `ItemSaveMapper`, `SaveModels`, `Quest`, `MainGameForm`, `ShopScreen`, `ResidentsScreen`, `InventoryScreen`, `JournalScreen`, `MapScreen`, `SettlementScreen.FearRespect`, `Content/Social` altındaki haber, tepki ve belge dosyaları.
- Alınan kararlar ve kayıt uyumluluğu —
  - Suç, bilinmesi ve teşhis ayrı durumlardır: fark edilmedi, eksik bulundu, ifadeler çelişiyor, başkası suçlanıyor, teşhis edildi, kapandı. Ceza ve itibar kaybı (−8) yalnız teşhis anında bir kez yazılır.
  - Üç açık eylem var: tezgâhtan çalma (pazar ve demirci), sohbette kese alma, yerleşimin kilitli yerine girme. PLANLA ekranı kimin görebileceğini, gereken zarı ve riski gösterir. Bakmak, satın almak ve oda incelemek suç değildir.
  - Tanık yalnız o saatte orada olan kişidir. Gündüz meydandaki biri uzaktan görebilir. Gece boş tezgâhta zar yoktur, eksiği sahibi dönünce fark eder. Alışveriş o saatte kutuya bırakılan parayla sürer.
  - Zarda Çeviklik kullanılır, düzenbaz +2 alır. Maymuncuk kilidi 3 kolaylaştırır. Tanığın dikkati, konuşkanlığı, sır tutması, abartısı, oyuncuyla bağı, korkusu ve saygısı kararını değiştirir. Irk hesaba girmez.
  - Yasalar yerleşimlerin yazılı âdetinden gelir. Arduvaz, Fener Koyu ve Kızıl Su Kemeri’nde teşhis için iki ifade gerekir. Kökiskele’de eve girmenin cezası ağırdır. Rüşvet yalnız Yelhisar, Altın Liman, Tuz Yolu ve Mercan Köprüleri’nde işler.
  - Tehdit mevcut `Pressure` ve `ThreatBlock` yolunu kullanır, korku kaydı bir kez oluşur. Aranma, korku ve saygıdan ayrı tutulur.
  - Bildirim yalnız muhafız, ilan, mektup ve loncayla, en çok iki durak yayılır. 10 altının altındaki ceza köyde kalır. Bildirim 30 gün sonra düşer.
  - Çalıntı mal sahibini ve olayını taşır, dörtte bir fiyata satılır, çalındığı yerde satılmaz. Aynı tezgâh 72 saat, aynı ev ve kişi 12 gün yeniden denenemez.
  - Ana görev beklerken, yarım kalan sahnede ve son yüzleşmeden sonraki 24 saatte kimse durdurmaz. Boşalan Kül Yaylası’nın hesabı Yeşilgeçit’e geçer. Taşınan Kökiskele’de yetkili çadırdadır.
  - SaveVersion 5 kaldı. Olaylar oturum bayraklarındadır, eşyaya isteğe bağlı `Stolen` alanı eklendi. Eski kayıtlar suçsuz açılır.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 203/203 (184 eski, 19 yeni). Beş paralel parçada koştu: `-- --shard 1/5` … `5/5`.
  - Son sürümle temiz biten kipler: `--law` 140, `--towns-qa` 354, `--street-qa` 109, `--village-life-qa` 417, `--roads` 227, `--disputes-qa` 489, `--ledger-qa` 50, `--fear-respect-qa` 142, `--rooms-qa` 273, `--roots` 76 görüntü. Çıkış kodu 0, taşan metin ve eksik görsel yok. Son metin ve denetim eklerinden önceki sürümde `--forge-qa`, `--inn-qa` ve `--greenford-day` de temizdi.
  - `--law` görüntüleri toplu incelendi. İncelemede bozuk Türkçe ekler, eksik sayılan tanık ve yarım kalan kese olayında yanlış söz bulundu, düzeltildi.
  - Gerçek kayıt klasörü koşulardan önce ve sonra karşılaştırıldı, değişmedi. Görüntüler geçici klasördeydi, `RetroRpg.Game.exe --law <boş klasör>` yeniden üretir.
  - Ölçülen denge: güçlü iksir için ceza Yeşilgeçit 22, Kızılburç 33, Akhuş 17, Buzul Manastırı 15 altın. Yeşilgeçit’te teslim olmak 18 saat. 60 gün her gece çalıp satan oyuncu en çok 30 altın kazanır.
- Oyunda nasıl denenir —
  1. Yeşilgeçit’e saat 14.00’te gir, PAZAR → ÇAL → Güçlü İyileştirme → PLANLA. Çevredekileri ve gereken zarı gör, malı al.
  2. Görülürsen Tovin veya Tilda ile konuş. Geri ver, bedelini öde, ikna et ya da bırak.
  3. Üç saat bekle, haritaya çıkıp köye yeniden gir. Garrick durdurur. Kaydet ve öde, malı ver, teslim ol, kaç yollarını ayrı ayrı dene.
  4. Aynısını 22.00’de yap. Zar istenmez, Tovin ertesi gün 11.00’de eksiği görür, sana ceza gelmez.
  5. HALK → KANUN ekranında yerel yasa, açık olaylar, kilitli yer ve yüz örtme bulunur. Günlükte ADLİ KAYIT görünür.
- Eksik, engel veya devam adımı —
  - Ödül avcısının bekleme ve saldırı çizimleri tamamlandı.
  - 18 hücre tamamlandı. Yetkili görüşmelerinde ortak kışla kullanılıyor.
  - İsimsiz yol kasabalarında kayıtlı sakin olmadığı için hırsızlık sunulmaz. Yeşilgeçit’in altı yeni evine izinsiz girme de yok.
## Bağımsız kabul sonucu

**Geçti.** Release derlemesi 0 hata, 0 uyarı. 203/203 test geçti. Tanıksız olay, çelişkili ifade, yanlış teşhis ve ifade öncesi, hapiste, iade sonrası kayıt testleri dahil.

JusticeChecks.cs içindeki --law akışı sabit zarlarla ödül avcısını normal saldırılarla yenip haritaya dönüyor. JusticeScreen, MainGameForm ve CombatScreen denetim zarını savaşa aktarıyor. CombatScreen.Retreat.cs içindeki ekran denetimi her vuruşun ardından Devam Et adımını yürütüyor. Zaferde altın ödülü sıfır, avcı karşılaşması kapanıyor ve ceza tam 6 altın artıyor. Görüntüler 43-avci-dovus, 43b-avci-zafer ve 43c-avci-donus.

dist/RetroRpg.Game.exe güncellendi. Yayımlanan sürümde law (142), roots (76), towns-qa (354), roads (227), ledger-qa (50), fear-respect-qa (142) toplam 991 görüntü üretti. Tümü 0 koduyla kapandı. Hata, taşma veya eksik görsel kaydı yok. Yukarıdaki çizim ve erişim sınırlamaları geçerli. Commit ve push yapılmadı.

## Görsel teslim

Yerel Elusarca ile üretilen 18 farklı hücre `assets/justice-v1/cells/{town}.png` altında (800 × 800 RGB). Yerleşim anahtarı cezanın çekildiği yerden gelir. Ödül avcısının iki karesi `characters/justice-v1/hunter-{idle,attack}.png` altında (256 × 256 RGBA). Karşılaşma yürüyüş biyomunu kullanır. Yaralanma ve sıyrılma hareketleri aynı figüre uygulanır. Yerel deneme ve galeriler `qa/law-art` altında, oyunun bunlara veya modele ihtiyacı yok.

Güncel sürüm 204/204 testten geçti. Yayımlanan EXE ile --law 161, --fear-respect-qa 142 görüntü verdi. Eksik görsel veya taşma yok. 62-hucre-* ekranları 18 yerleşimi, 43a-avci-saldiri saldırı anını gösterir.

Kabulden sonra sıradaki dosya [Kamp hayatı](03_KAMP_HAYATI.md).
