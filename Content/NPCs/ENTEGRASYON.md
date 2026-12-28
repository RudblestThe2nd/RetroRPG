# Entegrasyon notları

Bu dosyalar yalnız içeriktir. Kod bağlanmadı. Hiçbir diyalog altın, eşya, can ya da kalıcı özellik vermez.

## Bağlarken dikkat edilecekler

1. **Anı, zar atılır atılmaz kaydedilmeli.** Pencere kapanınca kaydedilirse oyuncu kötü zardan kaçabilir.
2. **Zaman gerekiyor.** Karar sonuçları “üç gün sustu” gibi süre anlatır, ama sözleşmede süre koşulu yok. Şu hâliyle sonuç bir sonraki tıklamada görünür. Öneri: kararın sonuç girişi bir han dinlenmesinden sonra açılsın.
3. **Program için saat gerekiyor.** Oyunda zaman ilerlemiyor, `T` yalnız ışığı değiştiriyor. Saat gelene kadar 12–18 dilimi gündüz, 18–24 dilimi gece için kullanılabilir.
4. **`offer_flour`** mevcut teklif sahnesini açmalı. O sahnenin metni burada yeniden yazılmadı.
5. **`open_bakery`** mevcut fırın ekranını açmalı. Diyaloglarda erzak fiyatı geçmez.
6. **`seen`** ilk selam seçildikten sonra yazılmalı.

## Dört un bayrağı

| Oyundaki bilgi | Koşul |
|---|---|
| `BakerWaiting` | `flour:waiting` |
| Un görevi sürüyor | `flour:active` |
| `BreadAvailable` | `flour:bread` |
| `BakeryClosed` | `flour:closed` |
| `HasSponsor` | `flour:sponsor` |

Bunlar birbirinden türetilmemeli. `sponsor` hem yolda hem iki sonuçta doğru olabilir. Ana hikâye dışındaki kiplerde hepsi yanlışsa Marta genel selamına düşer.

## Eksik koşul önerileri

| Öneri | Nerede işe yarar |
|---|---|
| Başka kişinin anısı | **Zarek ve Kethri.** İkisi de mektup yazar ya da yola çıkar ama birbirlerinden haber alamaz. İki karar da verildiyse buluşma sahnesi yazılabilir. |
| Başka kişinin anısı | Tilda itiraf ederse ya da Tovin teraziyi açıklarsa Marta bunu bilmeli. Şu an yalnız Tilda ve Tovin anlatır. |
| Görev durumu | Bölge görevlerinin sonuçları (aşağıdaki liste) |
| Halk, geçmiş, meslek | Toran’da demirci, Ilvane’de şifacı, Agnes’te asker ailesi seçeneği. Sözleşmede koşulu olmadığı için bu seçenekler yazılmadı. |
| İtibar | Yeşilgeçit altılısı için olumlu ve soğuk selam |

## Önerilen etkiler

Hiçbiri sözleşmede yok, uygulanmadı.

- Vark’ın küpünden odun alınırsa han ocağının görseli gürleşebilir.
- Borga lambayı asarsa `08-17` kapısındaki halkada ışık yanabilir.
- Nell ipi gererse iskele yoluna ip çizilebilir.
- Tilda ya da Tovin doğruyu söylerse Yeşilgeçit itibarı biraz artabilir.

## Kaynaklarla çelişkiler ve sınırlar

| Konu | Durum ve öneri |
|---|---|
| Kül Yaylası | Görevin bir sonunda lav köye iner. Ivara’nın `05-06` ve `05-08` programı o sonda yanlış olur. Görev bitince `square` kullanılmalı. |
| Fenerli Maden, Arduvaz, Saz Bentleri, Buzul, Ayazçam, Akhuş | Diyaloglar görev sonucunu bilerek söylemez. Görev koşulu gelince her birine bir haber girişi eklenebilir. |
| Kızıl Su Kemeri | Yerel âdette mahalle fenerle kaçak arar. Dorna’nın hikâyesinde kaçağın yeri bellidir. Âdetin sonucu tek seferlik kalmalı, Dorna ikinci ödül vermemeli. |
| Akhuş, Fener Koyu, Mercan, Tuz Yolu | Kişiler yerel âdeti anlatır, sonucunu yeniden vermez. |
| Ayazçam `08-17` | Oda “Mira’nın sığınağı” adını taşıyor. Borga burada onarım için kalıyor, sahibi değil. **Onay ister.** |
| Yelhisar `03-08` | Enver’in eski demirhanesi. Toran bu yüzden `blacksmith` hizmetine yerleştirildi. |
| Kökiskele `06-01` | Çizimde şifacı, tasarım belgesinde Fen adlı çocuğun evi. Bu yere kimse konmadı. |
| Ejderdoğan adı | Kodda “Dragonborn”, belgelerde “Ejderdoğan”. Diyalog Türkçesini kullanır. |
| Sınır yerleşimleri | Arduvaz, Kül, Buzul, Ayazçam, Fenerli, Saz Bentleri, Mercan, Fener Koyu ve Kemer’de han hizmeti yok. Kimsenin programına `inn` yazılmadı. |
| Neris | Halklar belgesi Yeşilgeçit’te bir kayık geçidi anlatır, haritada karşılığı yok. Kadroya alınmadı. |
| Yeşilgeçit çiftçi ailesi | AG-01 aile görevi yalnız belirli bir geçmişe ait. Tilda o aileden değildir. |
| Yeşilgeçit yolcusu | Zarek prologda kurtarılan kişi değildir, kervanı görmediğini açıkça söyler. |

## Adres kuralı

`inn`, `market`, `healer`, `blacksmith` ve `temple` yerleşimin hizmetleridir. `local`, `valve`, `pier` ve `NN-NN` biçimindeki kimlikler çizimdeki kapılardır. `square` kapısız açık alandır ve her yerleşimde bir durma noktası ister. Tam eşleme [KAYNAKLAR.md](KAYNAKLAR.md) içindeki “Kullanılan yerler” tablosundadır.
