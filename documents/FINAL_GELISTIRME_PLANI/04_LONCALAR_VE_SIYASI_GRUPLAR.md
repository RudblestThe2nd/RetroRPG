# 04 • Loncalar ve siyasi gruplar

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](03_KAMP_HAYATI.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Bir grubun güvenini kazanmak oyuncuya yerel bir kapı açsın, başka bir grubun çıkarıyla çatıştığında anlaşılır bir bedel doğursun. Hangi bilginin kimlere ulaşabildiği üyelik kadar önemli olsun.

## Uygula

1. EVRENIN_HIKAYESI.md, HIKAYE_VE_SINEMATIKLER.md, GOREVLER_VE_ITIBAR.md, bölgesel NPC ve haber verilerini oku. Mevcut kurum ve kişileri yeniden kullan. 1460’taki askerî birliklerle 1800’de yaşayan siyasi hareketleri ayır. Enver’in bütün insanları temsil ettiği veya bütün yarı orkların aynı görüşte olduğu varsayımını kullanma.
2. Önceden konuşulan yedi odağı ele al. Hırsızlar, paralı askerler, büyücüler akademisi, tüccarlar, ejderha avcıları, imparatorluk yanlıları ve Drakmor savaşçıları. Mevcut kurum adlarını önceliklendir. Drakmor’un siyasi bağımsızlığını koru. Avcılar altı ejderhanın yerini baştan bilmez.
3. Her grup için tarihsel amaç, merkezi veya temsilcisi, üyelik şartı, giriş işi, sorumluluk sınavı ve sonuç kararı tanımla. İlk örnekte tüccarlarla hırsızların aynı kargoya zıt taleplerini kur. Aynı görev eşyası iki kez teslim edilemesin. Diğer gruplarda farklı oynanış ve mesleki beceriler kullan.
4. Adaylık, üyelik, terfi, ayrılma, kovulma ve mümkünse telafi akışını sade tut. Uyumsuz yeminleri karar öncesi belirt. Her grubu diğer altısına düşman yapma. Gizli üyelik kanıt veya tanık yokken doğrudan başka tarafın ekranına düşmesin.
5. Her rütbe en az bir somut erişim, eğitim, hizmet veya bilgi farkı yaratsın. Şehir itibarı, kişisel saygı ve grup rütbesi ayrı okunabilsin. Mağaza indirimi ve ortaklık birlikte sınırsız kazanç üretmesin. Hiçbir lonca ana hikâyenin zorunlu kapısı olmasın.

## Kabul

- Her grupta girişten sonuç kararına kadar bir başarılı ve bir ayrılma/ret yolu dene. Yemin çatışması, iki taraflı teslim ve ikinci kez ödül alma engellensin.
- Tanıksız iş, sonradan ulaşan haber, rütbeden düşme, kayıt yükleme ve kovulma sonrası hizmetler doğrulansın.
- Elenor, Marcus ve Gorak’ın sırları tarihsel keşif sırası gelmeden görev adında, günlükte veya söylentide görünmesin.

## Çalışma kaydı

- Durum — Tamam (24 Aralık 2026)
- Başlangıç durumu ve mevcut kod — Aşama 03 kabul edilmişti. Derleme 0 uyarı, 0 hata, testler 219/219. Üyelik, rütbe ve grup güveni kodu yoktu. Haberlerde meslek loncaları, görevlerde kervan loncası, belgelerde Mekharis Akademisi ve Kurtçenesi klanı geçiyordu.
- Son doğrulanan adım ve değişen dosyalar — Beş uygulama maddesi de bağlandı.
  - Yeni: `Content/Factions/factions.json` (tarih, amaç, yemin, rütbe ve iş metinleri), `World/Factions.cs` (üyelik, güven, haber, kurallar, günlük), `World/Factions.Jobs.cs` (giriş işleri ve sınavlar), `World/Factions.Verdicts.cs` (kararlar, dünyadaki iz, hizmetler), `Screens/GuildScreen.cs`, `GuildChecks.cs` (`--guilds` kipi), `tests/GuildTests.cs`.
  - Bağlantılar: `GameSession`, `LivingEconomy`, `LivingActions`, `Intimidation`, `SettlementState`, `Justice`, `Justice.Law`, `Camp.Night`, `MainGameForm`, `ResidentsScreen`, `MapScreen`, `JournalScreen`, `InventoryScreen`, `ShopScreen`, `GuardDialogueScreen`, `Program`.
- Alınan kararlar ve kayıt uyumluluğu —

| Grup | Yer ve temsilci | Giriş işi | Sınav | Rakip |
|---|---|---|---|---|
| Kervan Loncası | Tuz Yolu, Vashar Sekizyol | Gümrükteki sandığı getir | Kayıp yükü paylaştır | Sönük Fener (yemin çatışır) |
| Sönük Fener | Altın Liman, gece, Fenerci | Aynı sandığı fenere bırak | Çal, görülmeden geri koy | Kervan Loncası |
| Boş Kın Bölüğü | Yelhisar, bölük kâtibi | Devrik arabadaki akıncı | Yolda nöbetli bir gece | Kurtçenesi |
| Mekharis Akademisi | Kızılburç, okutman | İki yerde aynı saatte ölçüm | Tarifi bellekten kopyala | Avcılar |
| Yedi Gün Avcıları | Ayazçam, iz ustası | Yanık yamacı oku | Yuvada bekle, ok atma | Akademi |
| On Bir Sandalye | Sazlık, akşam, mühür bekçisi | İki mektup | Üç itiraza cevap | Kurtçenesi (yemin çatışır) |
| Kurtçenesi Bölüğü | Arduvaz, çavuş | Güreşte üç tutuş | Sınır taşını yerine koy | On Bir Sandalye |

  - **Tarih**: Mekharis, Kurtçenesi ve kervan loncası mevcut adlardır. Sönük Fener, Boş Kın, Yedi Gün Avcıları ve On Bir Sandalye bu aşamada yazıldı. 1460’ın Saf Taç Cemiyeti 1800’e taşınmadı, On Bir Sandalye ondan ayrıldığını söyler ve eski düzenin ayrımcılığını kabul etmeden sınav geçilmez. Kurtçenesi kimseyi Drakmor yurttaşı yapmaz, yalnız yol kardeşi yapar. Avcılar hiçbir ejderhanın adını, sayısını veya yerini bilmez.
  - **Akış**: aday, giriş işiyle 1. rütbe, sınav ve yeminle 2. rütbe, sonuç kararıyla 3. rütbe. Biten basamağa dönülmez. Vazgeçmek bedelsizdir. Ayrılan üç gün sonra en çok 2. rütbeyle döner.
  - **Yemin**: yalnız iki çift çatışır. Çatışma yeminden önce yazılır. Her çiftten biri seçilerek en çok beş grup birlikte tutulabilir. Karşıdaki temsilci gizli üyeliği söylemez.
  - **Sandık**: tek eşyadır. İmzayla alınıp Fener’e giderse haber limandan Tuz Yolu’na varınca lonca güveni 25 düşer. Görülmeden alınırsa kimse öğrenmez. Görülürse Aşama 02 dosyası açılır. Geri verilirse gümrüğe döner.
  - **Haber**: başka grubu etkileyen karar gerçek taşıyıcıların kalkış ve yol saatiyle gider, bir kez işler. Kimsenin görmediği karar hiç gitmez.
  - **Düşme ve kovulma**: hırsızlık ilanı Tuz Yolu’na varınca lonca rütbesi, ekmek ya da ilaç çalınınca Fener rütbesi düşer. Silahsıza tehdit Boş Kın güvenini 6 azaltır. Telafi bir kezdir: 20 altın ya da 24 saat çalışma. Listeyi satmanın ve haritayı sızdırmanın dönüşü yoktur.
  - **Hizmetler**: her rütbe ayrı bir fark yaratır ve üyelik bitince kapanır. Lonca payı %5’tir, ortaklıkla toplanmaz, büyük olan geçer. Hiçbir malı alıp satmak kazandırmaz.
  - **Dünyadaki iz**: kararlar Tuz Yolu’nda ve Yelhisar’da yiyecek, Yeşilgeçit’te ilaç fiyatını, sekiz yerleşimin durum çubuklarını değiştirir.
  - Rütbe, grup güveni, şehir itibarı ve temsilcinin kişisel saygısı ekranda ayrı yazılır. SaveVersion 5 kaldı, eski kayıtlar nötr açılır. Hiçbir grup ana görev şartı değildir.
  - Aşama 02’den kalan bir kusur düzeltildi: haksız suçlama, oyuncu duymadan günlükte “Görüldün” diye görünüyordu.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 240/240 (219 eski, 21 yeni). Altı paralel parçada koştu: `-- --shard 1/6` … `6/6`. Yeni testler farklı dünya tohumlarıyla dört kez tekrarlandı, düşen olmadı.
  - Yedi grubun üç kararı da, her eylemden sonra kayıt yüklenerek baştan sona oynandı: 21 tam yol.
  - Son sürümle temiz biten kipler: `--guilds` 133, `--law` 161, `--camp` 108, `--roots` 77, `--roads` 227, `--towns-qa` 354, `--street-qa` 109, `--disputes-qa` 489, `--ledger-qa` 50, `--fear-respect-qa` 142, `--inn-qa` 39, `--screenshots` 93, `--battle-art` 67 görüntü. Çıkış kodu 0, taşan metin ve eksik görsel yok.
  - `--guilds` sandığın iki ucunu ve devrik araba dövüşünü ekrandan gerçekten oynar. Öteki grupların ileri basamak sayfaları denetimde doğrudan açılır, oynanışları testlerdedir.
  - Test, ilk rütbe adı “Gözcü”nün finaldeki gizli adla çakıştığını yakaladı. Ad “Rıhtım Kulağı” oldu. Metinlerde 24 gizli ad ve söz aranıyor.
  - Gerçek kayıt klasörü koşulardan önce ve sonra aynı. `RetroRpg.Game.exe --guilds <boş klasör>` görüntüleri yeniden üretir.
- Oyunda nasıl denenir —
  1. Tuz Yolu’nda HALK → GRUPLAR → Kervan Loncası, adaylığa başla. Altın Liman’da gündüz GRUPLAR → Gümrükteki sandık, imzala.
  2. Kaydet. Birinde sandığı Vashar’a götür. Ötekinde gece yüzünü ört (HALK → KANUN), Sönük Fener’e bırak.
  3. İkinci kayıtta hemen Tuz Yolu’na git: Vashar bilmiyor. Birkaç gün bekle: güven −25, KAYITLAR nedeni yazıyor.
  4. Yelhisar’da Boş Kın’a gir. Güneyde ÇEVREYİ ARA ile devrik arabayı bul, konuş ya da dövüş. Sınav için yolda nöbetli uyu.
  5. İki çatışan gruba birden girmeyi dene. Yemin satırı hangi yemini bırakman gerektiğini söyler.
- Eksik, engel veya devam adımı —
  - Görsel güncelleme: Fenerci, bölük kâtibi, okutman, iz ustası, mühür bekçisi ve çavuş için `characters/guild-portraits-v1/` içinde altı yeni portre kullanılıyor. Vashar mevcut yüzünü koruyor. `--guilds` denetimi 133 görüntü üretti.
  - Drakmor başkenti Kharad haritada yok. Kurtçenesi’nin misafir bölüğü Arduvaz’da. Babamın Evi davası ve darbe fikri işlenmedi.
  - Grup işleri sesli değil, temsilcilerin seslendirmesi yok.
## Bağımsız kabul sonucu

**Geçti.** Factions.cs içinde ayrıldıktan sonra güveni −20 altına düşen oyuncunun dönüşü artık önceden engelleniyor. Eski üye için telafi yalnız güveni düzeltir. Yeniden katılım üç gün ve uyumlu yemin gerektirir. GuildTests.cs içinde bekleme, güven kaybı, tek kullanımlık telafi, kayıt sonrası indirim ve dört yönde çatışan yemin kontrol edildi.

Release derlemesi 0 hata, 0 uyarı. Testler 241/241 geçti. dist/RetroRpg.Game.exe güncellendi. Yayımlanan sürümde --guilds 133, --camp 108, --law 161, --fear-respect-qa 142 ve --roads 227 görüntü verdi. Toplam 771 görüntü, çıkış kodları 0. Eksik görsel ve taşma kaydı yok. Yedi grubun sonuç ekranları ve çatışma, indirim, kovulma ekranları görsel olarak kontrol edildi. Yukarıdaki temsilci ve Drakmor notları geçerli. Commit ve push yapılmadı.

Kabulden sonra sıradaki dosya [Yaralanma ve uzuv sistemi](05_YARALANMA_VE_UZUVLAR.md).
