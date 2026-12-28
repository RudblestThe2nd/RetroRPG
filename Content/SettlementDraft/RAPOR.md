# Yerleşim taslağı raporu

Taslak 23 Aralık 2026’da hazırlandı. Yalnız `Content/SettlementDraft/` altında dosya oluşturuldu. Oyun açılmadı, derleme ve oyun testleri çalıştırılmadı, görsel üretilmedi.

## Dosyalar

| Dosya | İçerik |
|---|---|
| `settlement-rules.json` | 18 yerleşimin başlangıç değerleri, 202 görev sonucu |
| `visual-plan.md` | Yeşilgeçit öncelikli katman planı, çakışmalar, 40 olay ve 28 anlaşmazlık taraması |
| `local-prompts.csv` | 54 üretim satırı, 15’i hareketli, 18 yerleşimin hepsi |
| `dogrula.mjs` | Salt okunur denetim |
| `RAPOR.md` | Bu rapor |

Denetim komutu: `node Content/SettlementDraft/dogrula.mjs`

## Sayılar

- 40 görevin 202 sonucu birer kez var. 113 sonuç değer değiştiriyor, 89 sonuç değiştirmiyor.
- Etkisiz 89 kaydın 40’ı vazgeçme, 13’ü sürenin dolması, 36’sı kişisel ya da yerel etkisi kanıtlanmamış karardır.
- Bir değer hiçbir sırayla 0’ın altına inmiyor, 100’ü geçmiyor.
- Başlangıçta 35–70 dışındaki tek değer Ayazçam’ın 30 olan nüfusu. Voss evi yıllardır karanlık, geçitte yalnız birkaç seyrek kulübe var.
- Küçük görevlerde 6’yı aşan tek değişim, belgede verilen `fallow-settled` nüfus artışı (+8).

## Pilot dallar

| Sonuç | Refah | Güvenlik | Nüfus | Memnuniyet | Görünüm |
|---|---|---|---|---|---|
| `fallow-settled` | 3 | 0 | 8 | 5 | Tarlada altı ev, beş aşama |
| `oven-row` | 4 | 0 | 6 | 3 | Fırının çevresinde iki bitişik ev, ikinci baca |
| `wagons-ready` | 0 | 0 | 2 | 2 | Beş araba gitti, altısı avluda |
| `on-the-list` | 0 | 0 | 0 | -3 | Avlu dolu |
| `abandoned` | 0 | 0 | 0 | 0 | Görev sonucu katman açmaz |

## Doğrulama çıktısı

```text
Yerleşim: 18/18
Görev: 40, sonuç: 202/202
Etkili: 113, etkisiz: 89 (vazgeçme 40, süre dolması 13, diğer 36)
CSV: 54 kayıt, 15 hareketli, 18 yerleşim

Erişilebilir aralık (en düşük < başlangıç < en yüksek): refah | güvenlik | nüfus | memnuniyet
  greenford  50<50<60 | 50<50<50 | 50<50<61 | 47<50<64
  citadel    55<58<69 | 68<68<80 | 64<64<64 | 34<47<64
  windmill   51<55<79 | 50<52<69 | 54<54<54 | 47<54<81
  amber      60<60<70 | 55<55<60 | 60<60<60 | 54<54<62
  port       66<66<74 | 52<54<65 | 68<68<68 | 37<48<71
  roots      33<46<57 | 38<46<63 | 52<52<52 | 40<52<70
  birch      52<52<56 | 51<54<60 | 48<48<48 | 60<60<74
  reeds      42<42<51 | 46<46<49 | 45<45<45 | 50<50<60
  salt       50<50<63 | 45<45<53 | 36<36<36 | 53<53<61
  slate      46<48<55 | 42<42<47 | 52<57<57 | 41<45<60
  lantern    47<47<55 | 40<45<52 | 50<50<50 | 34<42<58
  ash        40<40<40 | 37<37<37 | 41<41<41 | 52<52<55
  glacier    41<41<41 | 52<52<55 | 35<35<35 | 56<56<60
  frost      36<38<43 | 40<44<58 | 30<30<30 | 48<50<59
  weir       43<43<48 | 41<45<48 | 46<46<46 | 39<44<57
  coral      57<57<57 | 50<50<50 | 60<60<60 | 55<55<64
  bay        42<42<48 | 43<46<57 | 40<40<40 | 46<49<60
  aqueduct   48<48<50 | 55<55<57 | 38<38<38 | 50<50<53
0–100 dışına taşan toplam: 0

Bozuk örnek denemesi: 20/20 yakalandı
UYARI istisna başlangıç: frost population=30
UYARI küçük görevde 6 üstü değişim: living-upper-road-families/fallow-settled greenford
SONUÇ: 0 hata
```

Bu denetim içerik ve biçimi sınar. Oyunun dosyayı yüklediğini veya katmanların doğru göründüğünü kanıtlamaz.

Konumlar ayrıca harita resimlerinin üstüne kutu çizilerek gözle kontrol edildi. Ölçü ve konumlar yine de tahmindir.

## Karar gereken noktalar

1. **Ailelerin arabaları:** `on-the-list` sonrasında olay 720 saatte `scattered` olup “Aileler köylere dağıldı” diyor. Pilot metin arabaları avluda tutmaya devam ediyor. Öneri: `scattered` olunca avlu boşalsın, metin de değişsin.
2. **Kapalı fırın:** Aile görevi fırının açık olmasını istemiyor. Fırın kapalıyken `oven-row` seçilebilir ama metinde Marta ekmek pişiriyor. Öneri: bu seçenek yalnız fırın açıkken sunulsun.
3. **Saz Bentleri çarkı:** Görev `bell:closed` ile çarkı durmuş sayıyor. Harita çarkı yalnız `bell:drained` olunca durduruyor.
4. **Kül Yaylası:** `ash:ending=spill` sonunda sokaklar lavla doluyor. Harita ve başlangıç değerleri bunu göstermiyor. Şemada hikâyeye bağlı başlangıç alanı yok.
5. **Telafi:** 27 görevdeki 39 sonuç telafi edilebiliyor. Kural dosyasında telafinin değerleri geri getireceği bir alan yok.
6. **Kökiskele nüfusu:** Kırk evin su altında kaldığı yazıyor, kaç kişinin köyden ayrıldığı yazmıyor. Nüfus değişimini 0 bıraktım. Haritada bu kırk ev de görünmüyor.
7. **Nüfus genelde sabit:** Kanıt yalnız Yeşilgeçit ve Arduvaz’da nüfus değişimini destekliyor. Öteki 16 yerleşimde nüfus bugünkü görevlerle hiç değişmiyor.
8. **Görsel eşik:** 30 ve 70 gibi sabit sınırlar bugünkü değişimlerin çoğunu göstermez. Planda başlangıçtan 8 puan ayrılma önerildi.

## Entegrasyon notları

- Aileler için `living:upper-families=settled` iki farklı sonucu birleştiriyor. Kural ve görsel, görev sonucunu okumalı.
- Bölge haritalarının resimleri isimsiz yol yerleşimlerinde de kullanılıyor. Yeni katmanlar yalnız gerçek yerleşimde çizilmeli.
- Borga’nın Sığınağı ve Wendel’in evi haritada işaretli değil. Bunlar için konum uydurulmadı.
- `fixed-buoy` olayı bitiriyor ama kumluk yerinde kalıyor. Kural Fener Koyu’nun güvenliğini 3 düşürüyor.
- Süresi dolan bazı görevlerin metninde kayıp geçiyor. Belgedeki kurala uyarak bunlara ek ceza yazmadım.
- CSV’deki tetik yazımı plan notudur. Motorda çözümleyicisi yok.
- Taslak kurallar üretim klasörüne taşınmadı. `Content/SettlementState/` değişmedi.
