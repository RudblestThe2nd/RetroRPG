# Korku ve saygı raporu

Tarih: 24 Aralık 2026

## Nasıl çalışır

Oyuncunun her işi kayda bir kez yazılır. Korku ve saygı bu kayıtlardan hesaplanır, bu yüzden kaydı açmak ya da ekrana bakmak puan kazandırmaz. Kişisel ve bölgesel değerler ayrıdır. Korku saygıyı düşürmez, saygı da korkuyu düşürmez.

Mevcut güven, korku, yakınlık ve itibar değerlerine yeni sistem dokunmaz. `social:relation:<npc>:fear` eski ilişki korkusudur ve tehdit zarını eskisi gibi etkiler. Yeni değerler zar hesabına girmez.

## Sayısal kurallar

| Kural | Değer |
| --- | --- |
| Aralık | 0–100 |
| Korku azalması | Her olay için 24 saatte 1 |
| Saygı azalması | Her olay için 48 saatte 1 |
| Yerel haberin duyulması | 6 saat |
| Uzak haber | Mevcut güzergâhın kalkış ve yol süresi. Birinci durakta puanın yarısı, ikinci durakta dörtte biri. Daha uzağa gitmez. |

| Olay | Kişisel | Bölgesel |
| --- | --- | --- |
| Başarılı tehdit | korku 35 | korku 18 |
| Boşa çıkan tehdit | korku 6 | korku 3 |
| Aynı kişiye 7 gün içinde yeni tehdit | yarısı | yarısı |
| Muhafızı sindirmek / başaramamak | yok | korku 8 / 2 |
| Ortaklık görevi, barış / ödeme | saygı 12 | saygı 10 / 8 |
| Yerel anlaşmazlıkta iki tarafı uzlaştırmak | saygı 10 | saygı 8 |
| Tilda’nın hesabı, açık / gizli | saygı 10 | saygı 8 / 0 |
| Yerel görev, tam başarı | saygı 8 | saygı 10, büyük görevde 14 |
| Yerel görev, kısmi başarı | saygı 4 | saygı 4 |
| Bölge hikâyesi | yok | saygı 12 |
| Zanaat önerisi | saygı 8 | saygı 5, ertesi sabah 06.00 |
| Yolda yardım (6 yolcu karşılaşması) | yok | saygı 6 |
| Yol savaşı | yok | düşmana göre 2–7, toplam en çok 8 saygı. Haydut varsa korku 3. |
| Yerel görev savaşı | yok | saygı 4, haydut varsa korku 2 |
| Bölge bossu | yok | saygı 12, korku 5 |
| Meydan okumayı kazanmak | yok | saygı 10, korku 4 |

## Gizlilik

- Yerleşimin duymadığı görev sonucu yalnız ilgili kişide kalır.
- Yerleşimin itibarını düşüren sonuç bölgesel saygı vermez.
- Yol savaşı, yerleşime 2 alan yakınsa sabah bulunur. Bir haydut kaçtıysa sınır 6 alandır. Daha uzağı kimse bilmez.
- Mektup ve resmî ilan sokak haberi taşımaz.
- Uzak haber kişisel anıya dönüşmez.

## Oyundaki sonuçlar

- **Tüccar kısıtı.** Kişisel korku 30, ya da bölgesel korku 25 olur ve saygıyı geçerse, satıcı 72 saat boyunca temel olmayan ürünü satmaz. Yiyecek, ilaç, oda, tedavi, meşale, hançer ve oyuncunun satışı hep açıktır. Dükkân nedeni ve kalan saati yazar.
- **Haydutlar.** Yerleşime 8 alan yakındaki yol savaşında, korku ile saygının yarısı toplam 20 olunca zayıf haydut bir tur savunur, sonra çekilir. Mevcut kaçış kuralı gibi yarım altın ve deneyim verir. Zorunlu savaş, görev savaşı, boss ve güçlü düşman bundan etkilenmez.
- **Meydan okuma.** Korku ya da saygı 35 olunca durum ekranında çıkar. Reddedilebilir, savaştan kaçılabilir. Kaçınca 72 saat sonra yeniden gelir. Her yerleşimde bir kez kazanılır. Rakibin canı oyuncunun her seviyesi için 4 artar.
- **Yardım.** 25 saygıda, 7 günde bir istenir. Bir yol azığı ve en fazla 8 can verir.
- **Tepkiler.** 40 kişinin korku, saygı ve ikisi birden için ayrı sözü vardır, toplam 120. İlgili değer 10 olunca YEREL İŞLER altında “Hakkında ne düşünüyor?” açılır.
- **Durum ekranı.** Korku, saygı ve son üç neden görünür.

## Eski kayıtlar

Kayıt sürümü değişmedi. Eski kayıt 0 korku ve 0 saygıyla açılır. O kayıtta bitmiş ortaklıklar ve bölge hikâyeleri bir kez işaretlenir, puan vermez.

## Değişen dosyalar

Yeni:

- `src/RetroRpg.Core/LivingWorld/LivingWorld.FearRespect.cs`
- `src/RetroRpg.Game/Screens/SettlementScreen.FearRespect.cs`
- `src/RetroRpg.Game/Screens/CombatScreen.Retreat.cs` (yalnız denetim)
- `src/RetroRpg.Game/FearRespectChecks.cs` (yalnız denetim)
- `tests/RetroRpg.Tests/FearRespectTests.cs`
- `Content/FearRespect/fear-respect.json`, `Content/FearRespect/RAPOR.md`

Küçük bağlantı eklenenler:

- Core: `RetroRpg.Core.csproj`, `Game/GameSession.cs`, `Combat/EnemyBehavior.cs`, `Story/StoryEvent.cs`
- Core/LivingWorld: `WorldClock.cs`, `LivingQuests.cs`, `LivingActions.cs`, `LivingEconomy.cs`, `GreenfordLedger.cs`
- Core/World: `NeighbourNews.cs`, `LocalDispute.cs`, `YelhisarDispute.cs`, `Residents.cs`
- Game: `Program.cs`, `Screens/SettlementScreen.cs`, `ShopScreen.cs`, `GuardDialogueScreen.cs`, `EncounterScreen.cs`, `CombatScreen.cs`
- Test: `Program.cs`

Diğer geliştiriciye ayrılan dosyalar değiştirilmedi.

## Ek bağlantılar

- `OnPressureResolved` gövdesi yazıldı. `ThreatBlock` olduğu gibi kullanıldı, korunan kişiler yeniden tanımlanmadı.
- Muhafız tehdidi ayrı `RecordGuardThreat` olayıdır. Aynı kapıda aynı sonuç bir kez sayılır.
- `SocialNews.Departure` artık `internal`. Yeni kod aynı kalkış hesabını kullanır.

## Yol üstünde düzeltilen hata

`Destination("citadel")` Kızılburç yerine Göz Kulesi’ni döndürüyordu. Kızılburç ortaklık görevinin harita hedefi zorunlu savaş alanını gösteriyordu. `LivingQuests.cs` içinde düzeltildi ve teste eklendi.

## Test sonuçları

- `dotnet build -c Release`: 0 hata, 0 uyarı.
- `dotnet run -c Release --project tests/RetroRpg.Tests`: 164/164. Başlangıçta 149 test vardı, 15 yeni test eklendi.
- `--fear-respect-qa`: 18 yerleşimin durum ekranı, dükkân kısıtı, yardım, meydan okuma, zorunlu savaş ve haydut geri çekilmesi geçti. Taşan yazı ve eksik görsel yok.
- `--towns-qa`, `--disputes-qa`, `--ledger-qa`, `--formation`: geçti.

## Eksikler ve bilinen sınırlar

- Puanlar ve eşikler uzun bir oyunda denenmedi. Denge için oynayarak bakmak gerekir.
- Kişisel değerler sayı olarak görünmez, yalnız kişinin sözünden anlaşılır. Kişi ekranı diğer geliştiricide olduğu için değiştirilmedi.
- Vaelor savaşları yerel korku ve saygı vermez.
- Göz Kulesi ana görevlerinin barışçıl sonuçları bağlanmadı. Belirli bir yerleşimde geçmiyorlar.
- Kaçan görev düşmanı, mevcut savaş kuralına uyarak zafer sayılır.
- Dükkânda “Stok” yazısının alt kenarı SATIN AL düğmesinin altında kalıyor. Bu işten önce de vardı, dokunulmadı.
