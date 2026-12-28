# Korku ve saygı · ikinci tur raporu

Başlangıçta 164 testin tamamı geçiyordu. Bu turun sonunda 176 test geçiyor. Commit, push, yayın, görsel üretimi ya da oyuncu kaydına yazma yapılmadı.

## Bulunan ve düzeltilen sorunlar

1. **Tehdidin kalıcı bonusu.** Başarılı tehdit ilişki kaydına 8 korku yazıyordu ve bu değer hiç azalmadan sonraki tehdidi kolaylaştırıyordu. Artık tehditten gelen pay yalnız zamanla azalan kişisel korku üzerinden sayılıyor. Başka nedenle oluşmuş ilişki korkusu aynen etkili. İlişki kaydı değişmedi.
2. **Birlikte çalışma bağlantısı.** `ArtisanJob.Decide` saygı kaydını hiç çağırmıyordu. Artık yeni ve başarılı yardım ustaya bir kez 6 kişisel saygı yazıyor. Çevre bunu duymuyor.
3. **Ortaklık puanı.** Kişisel saygı bir sonraki saat ilerleyişini bekliyordu. Artık çözüm anında yazılıyor. Bölge haberi yine 6 saat sonra geliyor.
4. **Tilda’nın hesabı.** Başarısız tehditten sonra barışçıl uzlaşma saygı getirmiyordu. Artık getiriyor. Tehditle alınan imza getirmiyor.
5. **Kaçan düşman.** Bütün düşmanlar kaçınca altın veriliyor ve ekranda ZAFER yazıyordu. Artık altın, ganimet, korku ve saygı yok, başlık DÜŞMAN ÇEKİLDİ. Yaralanmadan kaçan düşman deneyim de vermiyor. Meydan okuma yalnız rakip yenilince kazanılıyor.
6. **Rastgele yerleşim ödülü.** Tanımlı yerleşimi olmayan boss savaşı en yakın kasabaya yazılabiliyordu. Bu yol kaldırıldı.
7. **Dükkân.** Stok yazısı satın alma düğmesinin altında kalıyordu. Stok, düğme ve açıklama ayrıldı. Biten üründe artık “Bu ürün tükendi.” yazıyor. Başlıklardaki Türkçe büyük harf hatası (AZıĞı) da düzeldi.

## Kişi ekranı

- 40 kişinin konuşma ekranında adıyla birlikte “Sana karşı korku” ve “saygı” sayıları yazıyor. Satıra tıklayınca nedenler, tepkinin kaynağı ve ayrı olarak yerleşimde konuşulan değerler açılıyor.
- Nedenlerde yalnız o kişinin yaşadığı olaylar görünüyor. Başkasına yapılan özel yardım görünmüyor.
- Değerler seçenekler yenilenince bir kez okunuyor, çizimde okunmuyor. Olay metni bir kez ayrıştırılıyor. Kişi görünümü: 0,294 ms · 755 bayrak, 58 olay.

## Tasarım kararları

- **Kaçırma hedefli görevler.** Yerel görevlerin üçünde düşman kaçabiliyor: Gelgitin Altı Saati, Dört Tabaklık Savaş ve On İkinci Sandalye (`living-six-hours-of-tide`, `living-four-course-war`, `living-twelfth-chair`). Üçünde de amaç düşmanı dağıtmak ya da durdurmak. Düşman kaçınca görev biter, savaş saygısı yazılmaz.
- **Yol savaşı.** Haydutlar kaçınca haritadaki tehlike yine kalkıyor. Bu mevcut kural korundu.
- **Vaelor ve Göz Kulesi.** İlk Vaelor savaşı senaryo gereği yenilgidir ve zafer yazmaz. Final savaşı, Göz Piskoposu ve Zirve Muhafızı için de olayı bir yerleşime taşıyacak tanık ya da haber yolu tanımlı değil. Bu yüzden yerel puan verilmiyor. Dört finalin kilitlerine dokunulmadı.
- **Meydan okuma sınırı 35’ten 25’e indi.** Bu turdaki tek denge değişikliği. 35 ile üç oyuncu 36 günde hiç meydan okuma görmedi. 25 ile yardımsever 4, karma oyuncu 3 kez gördü.
- Koruma kuralları değişmedi. Pella, Zorka, Orren, Nyssara ve güven sağlandığında Neris tehdide kapalı. Engellenen seçenek zar, itibar ya da deneme hakkı harcamıyor.

## Denge ölçümü

Üç oyuncu aynı dokuz yerleşimi 36 gün boyunca aynı sabit zar dizisiyle dolaştı.

| Oyuncu | Gün | Bölge korkusu ort. | en çok | Bölge saygısı ort. | en çok |
| --- | --- | --- | --- | --- | --- |
| yardımsever | 6 | 0,3 | 3 | 4,5 | 29 |
| yardımsever | 12 | 0,1 | 1 | 10,8 | 33 |
| yardımsever | 18 | 0,9 | 3 | 12,8 | 59 |
| yardımsever | 24 | 0,1 | 1 | 5,7 | 18 |
| yardımsever | 30 | 0,0 | 0 | 2,6 | 9 |
| yardımsever | 36 | 0,1 | 2 | 0,8 | 5 |
| zorba | 6 | 2,2 | 21 | 0,4 | 3 |
| zorba | 12 | 3,7 | 13 | 0,8 | 5 |
| zorba | 18 | 2,7 | 16 | 1,1 | 5 |
| zorba | 24 | 1,0 | 9 | 0,2 | 2 |
| zorba | 30 | 0,3 | 3 | 0,7 | 5 |
| zorba | 36 | 0,1 | 2 | 0,7 | 5 |
| karma | 6 | 0,6 | 5 | 2,6 | 12 |
| karma | 12 | 0,4 | 2 | 5,7 | 27 |
| karma | 18 | 0,5 | 3 | 6,4 | 25 |
| karma | 24 | 0,1 | 1 | 4,0 | 18 |
| karma | 30 | 0,2 | 4 | 7,0 | 37 |
| karma | 36 | 0,3 | 3 | 6,4 | 25 |

| Oyuncu | Bölge korkusu en çok | Bölge saygısı en çok | Kişi korkusu en çok | Kişi saygısı en çok | Reddedilen alışveriş günü | En uzun kalan kısıt | Yardım | Meydan okuma / zafer | Yol savaşı | Ünün 25 / 35 olduğu yerleşim-gün | Tehdit eşiğinde en çok kolaylaşma |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| yardımsever | 10 | 59 | 0 | 28 | 0 | 0 saat | 4 | 4 / 3 | 31 | 42 / 10 | 0 |
| zorba | 26 | 7 | 38 | 10 | 6 | 66 saat | 0 | 0 / 0 | 31 | 1 / 0 | 1 |
| karma | 11 | 37 | 9 | 28 | 0 | 0 saat | 3 | 3 / 1 | 31 | 15 / 1 | 0 |

- Puanlar 100 sınırına yaklaşmadı. Oyuncu durduktan 50 gün sonra kişisel puanlar ve bölge korkusu sıfırlandı, dükkânlar satışa döndü.
- Aynı işi tekrarlamak puan getirmedi.
- Ayrı bir denemede dört yerleşimden 80 saygılık haber yayıldı. 30 gün boyunca iki duraktan uzaktaki yerleşimlere ulaşmadı, ulaştığı yerde en çok yarısı duyuldu.
- Yardımsever oyuncunun bölge korkusu en çok 10 oldu. Kaynağı kazandığı savaşlar. Dükkân sınırı olan 25’in altında.

**Ölçümün sınırı.** Ortaklık, tartışma, defter, alışveriş, yardım ve zaman gerçek oyun kurallarıyla çalıştı. Birlikte çalışma, muhafız tehdidi ve yol savaşında ekran açılmadı, ekranın çağırdığı kayıt yöntemi doğrudan çağrıldı. Yol savaşları kazanılmış sayıldı, meydan okumaların sonucu zarla belirlendi. Savaşın zorluğu bu ölçümde yok.

Tabloyu yeniden üretmek için: `dotnet run -c Release --no-build --project tests/RetroRpg.Tests -- --fear-respect-sim <dosya>`

## Testler

| Denetim | Sonuç |
| --- | --- |
| `dotnet build -c Release` | 0 uyarı, 0 hata |
| `tests/RetroRpg.Tests` | 176/176 geçti, 12 yeni test |
| `--fear-respect-qa` | Geçti, 142 görsel |
| `--ledger-qa` | Geçti, 50 görsel |
| `--disputes-qa` | Geçti, 489 görsel |
| `--towns-qa` | Geçti, 354 görsel |
| `--formation` | Geçti, 3 görsel |

Beş kipte de metin taşması ve eksik görsel günlüğü boş. QA kapsamına 40 kişinin iki ekranı, ortaklık, zar, han, uzun ret, biten stok, yetersiz altın, satış, fırın ve demirci eklendi. 17 ustanın “Birlikte çalış” seçimi `--towns-qa` içinde gerçek düğmeyle deneniyor ve saygının bir kez yazıldığı doğrulanıyor. Pazardaki fiyatın kasada aynı olduğu 18 yerleşimde test ediliyor.

Gözle bakılanlar: konuşma ve kişi ekranlarının çoğu, bütün dükkân görünümleri, 17 usta ekranı, meydan okumalar, geri çekilme ve defter görevinin ilk 20 görseli. `--disputes-qa` ve `--formation` görsellerine tek tek bakılmadı, onlar otomatik denetimden geçti.

## Kontrol görselleri

Geçici klasördedir, bilgisayar temizliğinde silinebilir.

- `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/fear-respect-qa/`
  - `person-tuccartehdit.png`, `bond-tuccartehdit.png`: tehdit edilen kişi
  - `inn-talk.png`, `inn-bond.png`: han ve söylenti
  - `pair-birch.png`, `pair-paid-birch.png`, `pair-die.png`, `pair-after-die.png`: ortaklık ve zar
  - `shop-refusal-full.png`, `shop-empty.png`, `shop-poor.png`, `shop-sell.png`, `shop-bakery.png`: dükkân
  - `retreat-02.png`: çekilen düşman
- `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/ledger-qa/`
- `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/disputes-qa/`
- `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/towns-qa/`
- `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/formation/`
- Toplu levhalar: `C:/Users/VECTUS/AppData/Local/Temp/RetroRPG-QA-2/levhalar/`

## Değişen dosyalar

- `src/RetroRpg.Core/LivingWorld/`: `Intimidation.cs`, `LivingWorld.FearRespect.cs`, `Partnerships.cs`, `GreenfordLedger.cs`, `LivingActions.cs`, `LivingQuests.cs`
- `src/RetroRpg.Game/Screens/`: `ArtisanJob.cs`, `CombatScreen.cs`, `CombatScreen.Retreat.cs`, `ResidentsScreen.cs`, `ResidentsScreen.Bond.cs` (yeni), `ShopScreen.cs`
- `src/RetroRpg.Game/`: `FearRespectChecks.cs`, `SettlementChecks.cs`
- `tests/RetroRpg.Tests/`: `Program.cs`, `FearRespectRoundTwoTests.cs` (yeni), `FearRespectSimulation.cs` (yeni)
- `Content/FearRespect/RAPOR-2.md` (yeni)

## Açık kalanlar

- Yol Azığı ve Maymuncuk Takımı simgelerinin kenarında komşu simgeden kalma küçük bir parça görünüyor. Görsel dosyasından geliyor, bu turda görsel üretimi yasak olduğu için dokunulmadı.
- Korku ve saygı sistemi eklenmeden önce yapılmış tehditlerin olay kaydı yok. O eski kayıtlarda tehditten kalan ilişki korkusu diğer nedenlerden ayrılamıyor ve etkisi sürüyor.
- Nihai EXE yayını ve bağımsız kabul kontrolü diğer geliştiricide.
