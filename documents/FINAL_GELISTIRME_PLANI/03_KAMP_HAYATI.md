# 03 • Kamp hayatı

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](02_SUC_TANIK_ARANMA.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Kamp, keşif arasında bir karar anı olsun. Oyuncu yiyecek hazırlayabilsin, nöbet alabilsin, ateş başında geçmişiyle yüzleşebilsin ve geceyi geçirmek için neyi riske attığını görebilsin.

## Uygula

1. Screens/CampScreen.cs, GameSession.AdvanceHours, Story/BellQuest.cs, World/WorldEncounter.cs, envanter ve otomatik kayıt akışını incele. Var olan sekiz saatlik dinlenme, can ve sınıf gücü yenilenmesi, BellQuest.Rest bağlantısı ve çıkış tuşunu koru. Yeni kurallardan etkileniyorsa farkı önceden göster.
2. Ateş, yemek, nöbet, dinlenme ve kampı toplama işlevlerini çalışır seçeneklere ayır. Var olan kamp görseli ve üslubunu kullan. Yol kenarı, orman, yüksek dağ ve kıyıda ses, metin veya çevre ayrıntısıyla yer hissi oluştur. Mevcut kaynağı olmayan çizim ve ses dosyası uydurma.
3. Mevcut IsCookingIngredient işaretini ve gerçek envanteri kullan. Oyuncu hangi malzemeyi tükettiğini seçsin. Mevcut yemeği koru, bölgesel tariflerde malzeme, kazanım ve süreyi önceden göster. Eksik eşya, iptal ve tekrar tıklamada tüketim olmasın.
4. Kişisel geçmişe bağlı ateş başı anlatısı, ziyaretçi, nöbet, kâbus, sessiz gece ve uygun koşulda baskın ekle. Bir geceye bir ana olay yeter. Her gece saldırı olmasın. Tahliye, aranma ve yerel olayları kontrol et. Gizli hikâye bilgisi erkenden açıklanmasın.
5. Geceyi başlangıç, varsa kesinti ve kalan dinlenme şeklinde kaydet. Savaş sonrası kalan süreyi, iyileşmeyi ve malzemeyi iki kez işletme. Uyku süresini etkileyen sonucu açıkla. Kaydı yükleyerek aynı gecenin zarını yeniden üretme.
6. Oyun bugün tek kişiyle tamamlanabilsin. Aşama 05 tedaviyi, 07 hava koşulunu, 09 rüyaları, 10 gerçek yoldaşları ekleyecek. Şimdiden sahte grup üyeleri ve bağımsız bir zaman sistemi oluşturma.

## Kabul

- Tam ve yaralı canla uyku, malzemesiz kamp, nöbet, gece yarısı gün değişimi, ziyaretçi ve kesilen baskın tek tek denenir.
- Suyun Altındaki Çan ilerleyişi, kayıp saatler ve haber varışları sekiz saatlik normal akışla karşılaştırılır.
- Oyuncu yalnız, parasız ve erzağı tükenmişken bile haritaya dönebilir. Gece olayının ortasında yüklemede ödül ve dövüş çoğalmaz.

## Çalışma kaydı

- Durum — Tamam (24 Aralık 2026)
- Başlangıç durumu ve mevcut kod — Aşama 02 kabul edilmişti. Derleme 0 uyarı, 0 hata, testler 204/204. Kampta yalnız sekiz saatlik uyku ve ilk bulunan malzemeyi harcayan tek yemek vardı.
- Son doğrulanan adım ve değişen dosyalar — Altı uygulama maddesi de bağlandı.
  - Yeni: `Content/Camp/camp.json` (10 biyom, 10 tarif, 48 anı, 7 kâbus), `World/Camp.cs` (ateş, yemek, ateş başı, toplama), `World/Camp.Night.cs` (uyku, olaylar, baskın), `Screens/CampArt.cs` (manzara), `CampChecks.cs` (`--camp` kipi), `tests/CampTests.cs`.
  - Yenilenen: `Screens/CampScreen.cs`. Mevcut kamp çerçevesi, çıkış tuşu ve yemek korundu.
  - Bağlantılar: `GameSession`, `PlayerCharacter`, `LivingActions`, `LivingWorld.FearRespect`, `Justice.Law`, `MainGameForm`, `CombatScreen`, `CombatScreen.Retreat`, `InventoryScreen`, `JusticeScreen`, `RoomScreen`, `Program`.
- Alınan kararlar ve kayıt uyumluluğu —
  - **Uyku**: derin uyku 8, nöbetli uyku 10 saat. İkisi de canı ve sınıf gücünü tamamen doldurur. Kar ve dağda ateşsiz uyku eksiğin yarısını doldurur, ekran bunu önceden yazar. Ateş her yerde bedava yakılır.
  - **Ateş**: gizli, harlı ya da sönük. Altı biyomda Bilgelik zarı vardır: sazlık, çöl, kar, dağ, yeraltı ve mor bölge. Zar tutmazsa ateş yine yanar ama 1 saat geçer. Meşale zarı 3 kolaylaştırır ve harcanmaz.
  - **Yemek**: Kamp Yemeği aynı kaldı (bir malzeme, +5 CAN, süresiz), artık ateş ister. Her biyomda gecede bir kez pişen bir yöre tarifi var: 1 saat, +7 ile +10 CAN ve geceye bir etki. Malzemeyi oyuncu seçer, onaya kadar hiçbir şey harcanmaz. Malzemeler mevcut `IsCookingIngredient` listesindendir.
  - **Gece**: en çok bir olay. Hayvan, haydut, ziyaretçi, kâbus, devriye ya da ödül avcısı. Ekrandaki yüzde ile geceyi belirleyen sayı aynıdır, toplam %80’i geçmez. İki baskın arasında 72, iki olay arasında 16 saat vardır.
  - **Aranma**: aranıyorsan ve ceza yakın yerleşime ulaştıysa devriye ihtimali ateşsiz %5, gizli ateşte %20, harlı ateşte %40. Avcı Aşama 02 kurallarıyla gelir, en çok iki kez. Yüzleşme mevcut kanun ekranında çözülür, sonra uyku sürer. Hücreye giren ya da kaçan oyuncunun kampı kapanır.
  - **Toplama**: iz silmek 1 saat alır. Silinmeyen iz iki gün boyunca 6 alan içindeki kamplarda haydut ve devriye ihtimalini 10 artırır.
  - **Ateş başı**: gecede bir anı, karakterin yedi geçmiş seçiminden sırayla. Yüksek sesle anlatmak 1 saat alır ve o geceki kâbusu önler. Metinlerde gizli hikâye adları geçmez, bunu test denetler.
  - Yerleşimde, kayıkta, bekleyen ana görevde, zorunlu savaş alanında ve finalden sonra baskın yoktur. Haydut, adı duyulmuş oyuncuya yaklaşmaz. Boşalan Kül Yaylası’ndan yolcu gelmez.
  - Yolcu yalnız geldiği en yakın yerin bildiğini anlatır. Azık paylaşmak o biyomda bir kez 4 saygı getirir.
  - Gece tek kayıttır (`camp:night`): başlangıç, kesinti, kalan uyku. Saat, iyileşme, malzeme ve savaş sonucu her basamakta bir kez işler. SaveVersion 5 kaldı, eski kayıtlar kampsız açılır.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 219/219 (204 eski, 15 yeni). Beş paralel parçada koştu: `-- --shard 1/5` … `5/5`.
  - Sakin gece, aynı kayıttan başlatılan eski sekiz saatlik uykuyla karşılaştırıldı: çan görevi, haber varışları, saat, can ve güç birebir aynı.
  - Son sürümle temiz biten kipler: `--camp` 108, `--law` 161, `--roots` 76, `--roads` 227, `--bell` 71, `--screenshots` 93, `--inn-qa` 39, `--fear-respect-qa` 142, `--battle-art` 67, `--rooms-qa` 273 görüntü. Çıkış kodu 0, taşan metin ve eksik görsel yok.
  - `--camp` içinde baskın savaşı kaydedilip yüklendi, gerçek vuruşlarla kazanıldı, kampa dönüldü ve kalan uyku bitirildi.
  - Görsel incelemede düzeltilenler: düğmelerin örttüğü ateş, kopuk gölge, ateşsiz kampta ateşten söz eden metinler, devriyenin kışlada görünmesi, kenardan kesik iki hayvan çizimi.
  - Bir test arada bir düşüyordu. Nedeni testin dünya tohumunu oyun ortasında değiştirmesiydi, düzeltildi ve dört tekrarda aynı sonuç alındı.
  - Gerçek kayıt klasörü koşulardan önce ve sonra aynı. `RetroRpg.Game.exe --camp <boş klasör>` görüntüleri yeniden üretir.
  - Ölçülen denge: güvenli ormanda 20.00’de ateşsiz gece %16 hayvan, harlı ateşte %11 haydut ve %34 ziyaretçi. 3.000 çekilişte ölçülen oranlar ekrandakinden en çok 3,5 puan sapıyor. Baskın altını en çok 12. Yöre yemeğini satmak malzemesini satmaktan kazançlı değildir.
- Oyunda nasıl denenir —
  1. Haritada yerleşim dışında bir yerde K ile kamp kur. Ateşe, tencereye ve çadıra manzaradan da tıklanır.
  2. ATEŞ → harlı ya da gizli. GECEYİ GEÇİR ekranında yüzdelerin değiştiğini gör.
  3. YEMEK → yöre tarifi, malzemeleri seç, VAZGEÇ. Çantan aynı kalır. Sonra pişir.
  4. ATEŞ BAŞI → anlat. Kâbus ihtimali listeden kalkar.
  5. Uyu. Olay çıkarsa oyunu kapatıp yükle, aynı olay aynı hâlde sürer.
  6. Yeşilgeçit pazarında çalarken yakalan, köyün yanında harlı ateş yak ve uyu. Devriyeyi, sonra aynı geceyi ateşsiz dene.
- Eksik, engel veya devam adımı —
  - Görsel güncelleme: `characters/camp-poses-v1/` içinde 11 ırk ve iki cinsiyet için 44 oturma ve uyuma karesi (256 × 256). Saç ve donanım ayrı uyarlanmaz. `--camp` denetimi 153 görüntü üretti.
  - Kayıkta mevcut 08/kayik-bg.png sahnesi gece ışığıyla kullanılıyor.
  - Mevcut Tünel Goblini çiziminin sol kenarında komşu kareden kalan küçük bir parça var. Eski savaş ekranında da görünür, dosyaya dokunulmadı.
  - Ses için yeni dosya eklenmedi. Ateşsiz kampta biyomun, ateşli kampta mevcut kamp ateşinin sesi çalar. Sesler denetimde kapalıydı, kulakla dinlenmedi.
  - EXE yayımı ve commit yapılmadı.
## Bağımsız kabul sonucu

**Geçti.** Camp.Night.cs içinde kayıkta kara devriyesi ve ödül avcısı engellendi. Yüksek riskte olayların toplamı %80 ile sınırlandı. CampTests.cs içinde aranma, açık kayık hattı, tehlikeli bölge ve kamp izi birlikte sınandı. CampArt.cs ve CampScreen.cs kayıkta çadır ve ateş alanlarını kaldırıyor. RootsChecks.cs artık erzak kayığı rotasında kamp ekranını da açıyor.

Release 0 hata, 0 uyarı. 219/219 test geçti. dist/RetroRpg.Game.exe güncellendi. Yayımlanan sürümde --camp 108, --roots 77, --law 161 ve --bell 71 görüntü verdi. Toplam 417 görüntü, çıkış kodları 0, hata, taşma veya eksik görsel kaydı yok. Ses kulakla denetlenmedi. Commit ve push yapılmadı.

Kabulden sonra sıradaki dosya [Loncalar ve siyasi gruplar](04_LONCALAR_VE_SIYASI_GRUPLAR.md).
