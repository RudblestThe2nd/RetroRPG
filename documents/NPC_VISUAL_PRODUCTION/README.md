# NPC görsel üretim planı

23 karakterin görünüşü, pozları, animasyon kareleri, mekândaki yeri ve yerel modele verilecek istemler. Bu klasörde görsel yok, yalnız plan var. Kod ve mevcut içerik değişmedi.

## Dosyalar

| Dosya | İçinde ne var |
|---|---|
| [STIL_VE_URETIM.md](STIL_VE_URETIM.md) | Stil kuralları, boylar, kimliği koruma yöntemi, kare düzeni, kabul ölçütleri, koda gereken değişiklikler |
| [MEKANLAR.md](MEKANLAR.md) | Mekâna göre kim, ne zaman, nerede, neyin önünde ve arkasında |
| `karakterler/` | Her karakter için tek dosya: tanım, renkler, pozlar, kareler, yerleşim, dört istem |
| `karakterler.csv` | Karakter tanımları, 23 satır |
| `istemler.csv` | İngilizce istemler ve negatifler, 92 satır (karakter başına 4) |
| `kareler.csv` | Kare kare talimat, süre, pivot ve dosya adı, 640 satır |
| `yerlesimler.csv` | Takvimdeki 109 dilim ve 18 yedek durum, 127 satır |
| `katmanlar.csv` | Her noktada çizim sırası ve nesne kutuları, 401 satır |
| `nesneler.csv` | Üretilecek 57 nesne ve 16 zemin şeridi, istemleriyle |

CSV dosyaları UTF-8 ve virgüllüdür. Türkçe Excel hepsini tek sütunda açarsa Veri > Metinden/CSV'den yolunu kullan.

## Karakterler

| # | Karakter | Yer | Halk | Meslek | Yaş önerisi | İlk bakışta tanıtan |
|---|---|---|---|---|---|---|
| 1 | [Marta](karakterler/01-emine.md) | Yeşilgeçit | insan | Fırıncı | 58 | gri topuz ve iki kaçak tutam |
| 2 | [Vark Kırıkzincir](karakterler/02-hanci.md) | Yeşilgeçit | yarı ork | Hancı | 44 | iki kısa alt diş |
| 3 | [Tilda Karaharman](karakterler/03-ciftci.md) | Yeşilgeçit | buçukluk | Ortakçı çiftçi | 34 | dokuz başaklı hasır şapka |
| 4 | [Tovin Çeyrek](karakterler/04-tuccar.md) | Yeşilgeçit | gnom | Pazar tüccarı ve ambarcı | 47 | pirinç gözlük |
| 5 | [Ilvane](karakterler/05-sifaci.md) | Yeşilgeçit | drow | Şifacı | yaklaşık 310, görünüşü 45 | sol yanakta beyaz un çizgisi |
| 6 | [Zarek Zerha](karakterler/06-yolcu.md) | Yeşilgeçit | githyanki | Eski kafile kılavuzu | 50 | on dört düğümlü ip |
| 7 | [Toran Bakırsap](karakterler/07-windmill-yerli.md) | Yelhisar | ejderdoğan | Nalbant | 52 | bakır pul ve açık karın |
| 8 | [Agnes Ward](karakterler/08-citadel-yerli.md) | Kızılburç | insan | Kaput dikicisi | 53 | altı renkli kırpıntı yelek |
| 9 | [Merrin Çıkın](karakterler/09-birch-yerli.md) | Akhuş Köyü | buçukluk | Kaşık oymacısı | 41 | ceplerde üç kaşık |
| 10 | [Sabine Marr](karakterler/10-amber-yerli.md) | Kehribar Vahası | insan | Bakırcı | 46 | kırmızı bezli ince çekiç |
| 11 | [Liora Köksaran](karakterler/11-roots-yerli.md) | Kökiskele | elf | Kök köprü ustası | yaklaşık 340, görünüşü 38 | lif örülü tek kalın bal rengi örgü |
| 12 | [Erlin Sazdamar](karakterler/12-reeds-yerli.md) | Sazlık Köyü | elf | Balık mezatçısı | yaklaşık 200, görünüşü 34 | sarı fular |
| 13 | [Cora Vael](karakterler/13-port-yerli.md) | Altın Liman | yarı elf | Kayık izni kâtibi | 58, görünüşü 48 | yakada pirinç çivi |
| 14 | [Vashar Sekizyol](karakterler/14-salt-yerli.md) | Tuz Yolu | tiefling | Tuzcu ve kervan kilercisi | 42 | sol boynuzda tuz lekesi ve mavi iplik |
| 15 | [Zorka Taşomuz](karakterler/15-slate-yerli.md) | Arduvaz | yarı ork | Vagon frencisi ve mektupçu | 36 | göğüste kapaklı mektup çantası |
| 16 | [Ivara Közal](karakterler/16-ash-yerli.md) | Kül Yaylası | tiefling | Ebe | 72 | mavi cam boncuk dizisi |
| 17 | [Kethri Ruhan](karakterler/17-glacier-yerli.md) | Buzul Manastırı | githyanki | Yol süpürücüsü | 35 | üç kat gri atkı |
| 18 | [Borga Taşyolu](karakterler/18-frost-yerli.md) | Ayazçam Geçidi | cüce | Yol taşçısı | orta yaşlı, görünüşü 56 | çakıl bağlı iki sakal örgüsü |
| 19 | [Brindle Zemberek](karakterler/19-lantern-yerli.md) | Fenerli Maden | gnom | Oyuncakçı | 68 | omuzda tahta kuş |
| 20 | [Nell Reed](karakterler/20-weir-yerli.md) | Saz Bentleri | insan | Yılan balığı sepetçisi | 61 | dar ağızlı balık sepeti |
| 21 | [Neyra](karakterler/21-coral-yerli.md) | Mercan Köprüleri | drow | Dalgıç | yaklaşık 120, görünüşü 27 | çene hizasında ıslak beyaz saç |
| 22 | [Rhogar Ocaklı](karakterler/22-bay-yerli.md) | Fener Koyu | ejderdoğan | Ad oymacısı | 47 | çizgili dar kuyruk örgüsü |
| 23 | [Dorna Suyolu](karakterler/23-aqueduct-yerli.md) | Kızıl Su Kemeri | cüce | Su yolu yürüyücüsü | orta yaşlı, görünüşü 49 | pirinç dinleme borusu |

Oyunda karakterlerin kesin yaşı yazmıyor. Yaşlar, konuşmalardaki ipuçlarından çıkarılmış önerilerdir ve dayanağı her karakter dosyasında yazar. Konuşmalarda geçmeyen yara, takı ve kıyafet ayrıntıları da tasarım önerisidir.

## Üretim sırası

1. **Pilot: Marta, Vark, Zarek.** Üçü de handa görünüyor ve üç ayrı zorluğu sınıyor: eski çizimi koruma, yarı ork elleri, yeni ten. Pilot han ekranında denenmeden öbürlerine geçme.
2. **Yeşilgeçit'in kalanı:** Tilda, Tovin, Ilvane.
3. **Akrabalar.** Yüz benzerliği için önce soldaki biter, sağdaki ona bakılarak yapılır: Vark → Zorka, Tovin → Brindle, Ilvane → Neyra, Liora → Erlin.
4. **Karışmaması gerekenler yan yana denetlenir:** Toran ile Rhogar, Zarek ile Kethri, Vashar ile Ivara, Borga ile Dorna.
5. **Kalan yöreler:** Agnes, Sabine, Merrin, Cora, Nell.
6. **Nesneler ve zemin şeritleri**, kullanıldıkları karakterle aynı turda üretilir.

## Senin kararına kalanlar

- **Cora ve Vashar'ın pazar yeri.** İkisini tezgâhın arkasına değil yolun kenarına koydum, çünkü fondaki büyük terazi yüzlerini kapatıyor.
- **Vark'ın akşamı.** Takvim onu masalar arasında gezdiriyor, onaylı han örneği tezgâhta tutuyor. Ana nokta tezgâh, `masalar` isteğe bağlı ikinci nokta.
- **Zarek'in odun kırması.** Han çiziminde avlu yok. Plan onu içeride, balta kütüğünün yanında gösteriyor. Ayrı bir avlu resmi istersen bu satır değişir.
- **Rhogar'ın rengi.** Toran'la karışmaması için kurşuni mavi seçtim. Oyunda pul rengi belirtilmiyor.
