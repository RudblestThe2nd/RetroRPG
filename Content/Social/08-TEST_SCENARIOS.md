# Uçtan uca test senaryoları

Saatler olay anından sayılır ve `03-NEWS_EVENTS.json` içindeki `arrival` alanından alınmıştır. Testler henüz çalıştırılmadı, çünkü sistem kodlanmadı. Her biri yeni kayıtla ve sabit zar tohumuyla başlamalıdır.

| No | Hazırlık ve adımlar | Beklenen |
|---|---|---|
| 1 | Unu köye teslim et. Vark’la 14 saat sonra konuş. | Vark `news-bread-home` haberini bilir. |
| 2 | Aynı kayıtta Merrin’e 40. saatte, sonra 261. saatten sonra git. | İlkinde bilmez. İkincisinde bilir. Oyuncu haberi kendisi söylerse hemen öğrenir. |
| 3 | Unu kışlaya bırak. | `news-bread-castle` doğar. `news-bread-home`, `news-bread-both` ve azık indirimi haberi doğmaz. |
| 4 | Eski değirmendeki ikinci yükü bul, iki yere de un ver. | Yalnız `news-bread-both` doğar. Marta ilk elden bilir, Agnes 24 ile 66 saat arasında öğrenir. |
| 5 | Komutan unu vermeyi reddetsin, sonra un köye ulaşsın. | `news-flour-refused` konuşulmaz olur, yerini un haberi alır. |
| 6 | Oyuna başla, Marta’yla konuş. | Marta su söylentisini bilmez. Vark ve Zarek en geç 14. saatte bilir. |
| 7 | Tovin’e yanlışı meydanda anlattır. | Marta, Tilda ve Vark hemen, Zarek 5, Ilvane 12 saat içinde öğrenir. Marta hakkındaki söylenti onlarda kapanır. |
| 8 | Tovin gizlice ödesin. | `news-scale-confessed` doğmaz. Tilda fazla çıkan iki avuç yüzünden Tovin’den şüphelenir. |
| 9 | 7. testte Akhuş’a 63. saatten önce var, Merrin’e doğrusunu söyle. | Merrin’in kaynağı oyuncu olur. Taşıyıcı sonradan gelince yeni tepki ya da ikinci puan doğmaz. |
| 10 | Yolda iki haydudu yen. Vark, Tovin, Agnes ve Erlin’le sırayla konuş. | Her kişi kendi duyduğu sürüme göre konuşur. Görev kaydında haydut sayısı iki kalır. |
| 11 | Aynı yerde kurtlarla dövüş. | Haydut haberi doğmaz. |
| 12 | Erlin orduyu durdurduğunu sorunca “Açıkla” de. | Erlin sürüm 0’a döner. Vashar daha önce duyduğu sürümü korur. |
| 13 | Erlin’in ordu hikâyesini doğrula, kazanç iste. Sonra gerçeği ona ulaştır. | Yalan kaydı oluşur. Gerçek ulaşınca güven 10, yakınlık 5 azalır. Hiçbir görev değişmez. |
| 14 | Marta’nın çentik sırrını öğren, 30 gün bekle. | Tilda öğrenmez. |
| 15 | 14. testte sırrı Tilda’ya söyle. | Tilda tepki verir. Haber ondan başkasına geçmez. |
| 16 | Rhogar’ın harf sırrını Cora’ya söyle, 10 gün bekle. | Yalnız Cora ve Rhogar bilir. Cora düzeltilmiş listeyi götürmeni ister. |
| 17 | Kethri’ye mektupları yollat. | Zarek haberi 188 ile 524 saat arasında mektuptan alır. Öncesinde Kethri’yi ölü bilir. |
| 18 | 17. testte Zarek’e mektuptan önce var ve “Merdiven temiz” de. | Kaynak oyuncu olur. Mektup sonra gelince Zarek bunu ilk kez duymuş gibi konuşmaz. |
| 19 | Akşam 17.00 ile 20.00 arasında meydandan geçen hacı Buzul’a varsın. | Kethri, adı “ayva” olarak duyabilir. Zarek’in kimi çağırdığını kendiliğinden anlamaz. |
| 20 | Çanı onar, değirmene çırak bul. | Nell 12, Vark 126 ile 342 saat arasında öğrenir. Azık zammı haberi doğmaz. |
| 21 | Alden çancı olsun, çırak bulunmasın. | `news-mill-closed` doğar. Marta’nın iki altınlık fiyat sözü varsa Yeşilgeçit’te korunur. |
| 22 | Tomas sesinden vazgeçsin. | Çanın onarıldığı ve kırıldığı haberler doğmaz. Tomas hiçbir metinde sesli konuşmaz. |
| 23 | Akhuş’ta peynirci Marta’ya haksız vergi kes. Yeşilgeçit’e dön, 285 saat geçir. | Fırıncı Marta adının karıştığını duyar, iki adı ayıracak kâğıdı ister. Hiçbir puanı düşmez. |
| 24 | Arşive ikna yoluyla gir, sonra ayrı bir kayıtta gizlice girerken yakalan. | İlkinde kışla yüzünü bilmez. İkincisinde Agnes 19 saat içinde öğrenir. |
| 25 | 1. ve 2. bölümde bütün NPC’lerle konuş. | Mor kapı haberi açılmaz. 1. bölümde taş haberleri de açılmaz. Metinlerde yasak konuların hiçbiri geçmez. |
| 26 | Silinmiş devriyeyi kimse görmeden geç. 60 gün bekle. | Hiçbir NPC bunu bilmez. |

## Ek denetimler

- Haber taşınırken kaydet, yükle, aynı saatleri yeniden geçir. Varış saati ve sürüm değişmemeli.
- `AdvanceHours(8)` ile sekiz kez `AdvanceHours(1)` aynı sonucu vermeli.
- Eski bir kayıt açılınca art arda onlarca tepki gelmemeli.
- Güneş Taşı’nı çaldıktan sonra yemek, tedavi, yatak ve ana yol açık kalmalı.
- En uzun NPC satırı ve en uzun oyuncu cevabı gerçek ekranda kutuya sığmalı.
