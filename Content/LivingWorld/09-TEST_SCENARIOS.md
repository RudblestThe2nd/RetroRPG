# Test senaryoları

51 senaryo var. Durum sütunları iki ayrı işi gösterir:

- **Motor:** Senaryo motorun proje dışındaki kopyasında, yayımlanan JSON dosyalarıyla koştu.
- **Oyun:** Senaryo gerçek oyunda elle denendi. Bu teslimde hiçbiri denenmedi.

Motor sonucu: 46 geçti, 5 elle denenecek. Motor koşusunda ikinci bölüm açıktır, altın 30’dur ve senaryoda adı geçmeyen olaylar kapatılmıştır.
İki isteğe bağlı boss’un düşman tanımı henüz olmadığı için boss senaryoları geçici bir düşman tanımıyla koştu.

## 01. Sıfır altınla Tuzsuz Balık

- **Alan:** Sıfır altın
- **Hazırlık:** Altın 0. Tuz kervanı 72. saatte.
- **Adımlar:** Erlin’den görevi al, kervanı bul, Vashar’a yükü böldürmeyi dene ve zarı kaçır, çuvalı taşı, Erlin’e teslim et.
- **Beklenen:** Son half-salted. Altın 0 kalır. Tuz çuvalı üstte kalmaz.
- **Motor:** geçti · **Oyun:** denenmedi

## 02. Paran yetmeyen seçenek kapalı görünür

- **Alan:** Sıfır altın
- **Hazırlık:** Altın 7. Tuzsuz Balık’ın kervan aşaması.
- **Adımlar:** Vashar’ın kılavuz seçeneğine bak.
- **Beklenen:** pay-guide görünür, neden olarak “Altın yetersiz” yazar. carry-sack açıktır.
- **Motor:** geçti · **Oyun:** denenmedi

## 03. Bedel tam bir kez düşer

- **Alan:** Ekonomi
- **Hazırlık:** Altın 8. Aynı aşama.
- **Adımlar:** Kılavuzu tut.
- **Beklenen:** Altın 0, son salted, kervan olayı delivered ile biter.
- **Motor:** geçti · **Oyun:** denenmedi

## 04. Son anda kabul edilemeyen görev

- **Alan:** Geç kabul
- **Hazırlık:** Tuz kervanı 217. saatte. Bitişine 119 saat kaldı, sınır 120.
- **Adımlar:** Erlin’le konuş.
- **Beklenen:** Görev missed durumundadır. Kabul düğmesi çıkmaz, geç kalma konuşması açılır.
- **Motor:** geçti · **Oyun:** denenmedi

## 05. Kabul edilebilen son saat

- **Alan:** Geç kabul
- **Hazırlık:** Tuz kervanı 216. saatte.
- **Adımlar:** Erlin’le konuş.
- **Beklenen:** Görev offered durumundadır ve kalan süre 120 saat görünür.
- **Motor:** geçti · **Oyun:** denenmedi

## 06. Kabul edilen görevin süresi dolar

- **Alan:** Süre
- **Hazırlık:** Görev 72. saatte alındı.
- **Adımlar:** Hiçbir şey yapmadan 264 saat bekle.
- **Beklenen:** Son expired. Erlin’in güveni 5 azalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 07. Kabul edilmeyen görev ceza vermez

- **Alan:** Süre
- **Hazırlık:** Görev görüldü, alınmadı.
- **Adımlar:** Olay bitene kadar bekle.
- **Beklenen:** Erlin’in güveni 0 kalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 08. Vazgeçme dünyayı durdurmaz

- **Alan:** Vazgeçme
- **Hazırlık:** Tuzsuz Balık alındı.
- **Adımlar:** Günlükten görevi bırak.
- **Beklenen:** Son abandoned. Kervan olayı kendi süresince sürer.
- **Motor:** geçti · **Oyun:** denenmedi

## 09. Telafi erken açılmaz

- **Alan:** Telafi
- **Hazırlık:** İki Ücret Bordrosu bırakıldı.
- **Adımlar:** 71 saat sonra Zorka’yla konuş.
- **Beklenen:** Telafi konusu listede yoktur.
- **Motor:** geçti · **Oyun:** denenmedi

## 10. Telafi bir kez verilir

- **Alan:** Telafi ve tekrar
- **Hazırlık:** Aynı görev bırakıldı, 72 saat geçti.
- **Adımlar:** Telafiyi kabul et, kaydet, yükle, yeniden konuş.
- **Beklenen:** Zorka’nın yakınlığı 5 artar. Konu bir daha görünmez.
- **Motor:** geçti · **Oyun:** denenmedi

## 11. Bedelli telafi parasızken kapalı

- **Alan:** Telafi
- **Hazırlık:** Dokuz Arşın’da Agnes’in adı verildi. Altın 0, 72 saat geçti.
- **Adımlar:** Agnes’le konuş.
- **Beklenen:** Telafi seçeneği “Altın yetersiz” der. 8 altınla açılır ve altın 0’a iner.
- **Motor:** geçti · **Oyun:** denenmedi

## 12. Kötü seçim kalıcı iz bırakır

- **Alan:** Karar sonucu
- **Hazırlık:** Dokuz Arşın, rapor aşaması.
- **Adımlar:** Agnes’in adını ver.
- **Beklenen:** 15 altın gelir. Agnes’in güveni 15, Kızılburç itibarı 10 azalır, garnizon itibarı 5 artar.
- **Motor:** geçti · **Oyun:** denenmedi

## 13. Kayıttan sonra ikinci ödül yok

- **Alan:** Kayıt
- **Hazırlık:** Dokuz Arşın halide-named ile bitti.
- **Adımlar:** Kaydet, yükle, 200 saat bekle.
- **Beklenen:** Altın 15 ve ilişki değerleri aynı kalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 14. Görev ortasında kayıt

- **Alan:** Kayıt
- **Hazırlık:** Tuz çuvalı alındı.
- **Adımlar:** Kaydet, yükle, teslim et.
- **Beklenen:** Çuval kayıttan sonra durur, teslimle silinir.
- **Motor:** geçti · **Oyun:** denenmedi

## 15. Doğal 1 her zaman kaçar

- **Alan:** Başarısız zar
- **Hazırlık:** On İki Gündür Dönmeyen At, iz aşaması.
- **Adımlar:** İzleri 1 atarak oku.
- **Beklenen:** Aşama değişmez, seçenek “Denedin” olur, call-out açık kalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 16. Doğal 20 her zaman başarır

- **Alan:** Zar
- **Hazırlık:** Dokuz Arşın, rapor aşaması. Cep ipucu bulundu.
- **Adımlar:** Resmî cebi 20 atarak öner.
- **Beklenen:** Son pocket-official, garnizon itibarı 10.
- **Motor:** geçti · **Oyun:** denenmedi

## 17. Gidiş ve dönüş saati

- **Alan:** Uzak mekân
- **Hazırlık:** At izi bulundu.
- **Adımlar:** Kuru Ağıl’a git, atı sar.
- **Beklenen:** Gidiş ve dönüşte aynı saat eklenir. Aynı aşamada ikinci yolculuk istenmez.
- **Motor:** geçti · **Oyun:** denenmedi

## 18. Paylaşılan sır önce bedelini gösterir

- **Alan:** Sır
- **Hazırlık:** Dorna’nın sırrı biliniyor, anlaşmazlık açık.
- **Adımlar:** Vashar’a anlatma seçeneğine bak, onaylama.
- **Beklenen:** Uyarı metni görünür. Onaysız seçim uygulanmaz.
- **Motor:** geçti · **Oyun:** denenmedi

## 19. Sırrı onaylayarak anlatmak

- **Alan:** Sır
- **Hazırlık:** Aynı durum.
- **Adımlar:** Uyarıyı onayla.
- **Beklenen:** Dorna’nın güveni 25, yakınlığı 15 azalır. Vashar haberi oyuncudan bilir.
- **Motor:** geçti · **Oyun:** denenmedi

## 20. Aynı kişiye ikinci ceza yok

- **Alan:** Sır ve tekrar
- **Hazırlık:** Sır Vashar’a anlatıldı.
- **Adımlar:** Kaydet, yükle, aynı aktarımı yeniden dene.
- **Beklenen:** Aktarım kapalıdır. Dorna’nın güveni -25 kalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 21. Aynı sır ikinci kişiye

- **Alan:** Sır
- **Hazırlık:** Sır Vashar’a anlatıldı. Tanıklı Nal açık.
- **Adımlar:** Toran’a da anlat ve onayla.
- **Beklenen:** Dorna’nın güveni toplam 50, yakınlığı toplam 30 azalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 22. Sahibinin gönderdiği mektup

- **Alan:** Sır ve zaman
- **Hazırlık:** Buhar Yazan Defter pear-share ile bitti.
- **Adımlar:** 36 saat bekle, kaydet, yükle, bir saat daha bekle.
- **Beklenen:** Vashar haberi 37. saatte Dorna’dan öğrenir. Dorna’nın güveni düşmez.
- **Motor:** geçti · **Oyun:** denenmedi

## 23. Bilinmeyen sır konuşulmaz

- **Alan:** Sır
- **Hazırlık:** Rhogar’ın sırrı bilinmiyor.
- **Adımlar:** 10. günde Cora ve Rhogar’la konuş.
- **Beklenen:** Kimin Yazısı anlaşmazlığı açılmaz. Sır öğrenilince açılır.
- **Motor:** geçti · **Oyun:** denenmedi

## 24. Haber kişilere ulaşmadan anlaşmazlık açılmaz

- **Alan:** Haber
- **Hazırlık:** Yeni oyun. Söylenti yeni başladı.
- **Adımlar:** Haberi oyuncuya dinlet, Tovin öğrenene kadar her gün denetle.
- **Beklenen:** “Marta Su Serpiyor” ancak Tovin de haberi öğrendiğinde açılır. Marta’nın sözü söylentiyi bildiğini göstermez.
- **Motor:** geçti · **Oyun:** denenmedi

## 25. Anlaşmazlık soğur ve bir kez daha açılır

- **Alan:** Anlaşmazlık
- **Hazırlık:** Eğri Kapının Fiyatı açık.
- **Adımlar:** Tovin’e soruyu yasakla, 240 saat bekle.
- **Beklenen:** Önce cooling, sonra yeniden open. Kullanılan seçenek geri gelmez.
- **Motor:** geçti · **Oyun:** denenmedi

## 26. Çözülen anlaşmazlık bağı değiştirir

- **Alan:** Anlaşmazlık
- **Hazırlık:** Aynı anlaşmazlık.
- **Adımlar:** Bir aylık kirayı menteşeye saydır.
- **Beklenen:** Durum resolved. Tovin’in Vark’a güveni 66’dan 74’e çıkar.
- **Motor:** geçti · **Oyun:** denenmedi

## 27. Başarısız arabuluculuk

- **Alan:** Anlaşmazlık ve zar
- **Hazırlık:** Sıranın Sonundaki Çuval açık.
- **Adımlar:** Tilda’dan sıra değiştirmesini iste, zarı kaçır.
- **Beklenen:** Anlaşmazlık açık kalır, o seçenek kapanır, çuvalı taşıma yolu açıktır.
- **Motor:** geçti · **Oyun:** denenmedi

## 28. Kıtlık fiyatı

- **Alan:** Ekonomi
- **Hazırlık:** Kıyı ateşi spread aşamasında.
- **Adımlar:** Altın Liman’da İyileştirme İksiri fiyatına bak.
- **Beklenen:** 10 yerine 15 altın. Stok 2.
- **Motor:** geçti · **Oyun:** denenmedi

## 29. Kıtlık kendiliğinden geçer

- **Alan:** Ekonomi
- **Hazırlık:** Aynı olay, görev alınmadı.
- **Adımlar:** 192. saate kadar bekle.
- **Beklenen:** Fiyat 10’a, stok 6’ya döner.
- **Motor:** geçti · **Oyun:** denenmedi

## 30. İki zam üst üste binmez

- **Alan:** Ekonomi
- **Hazırlık:** Kıyı ateşi ve şişe kıtlığı birlikte sürüyor.
- **Adımlar:** Aynı iksirin fiyatına bak.
- **Beklenen:** Fiyat 15 altını aşmaz.
- **Motor:** geçti · **Oyun:** denenmedi

## 31. Son ürün bitmez, zorunlu mal kalır

- **Alan:** Ekonomi
- **Hazırlık:** Tuz kervanı gecikti. Altın 100.
- **Adımlar:** Sazlık Köyü’nde iki azık al.
- **Beklenen:** Stok 1’in altına inmez. 24 saat sonra yükselir.
- **Motor:** geçti · **Oyun:** denenmedi

## 32. Bolluk zarar ettirmez

- **Alan:** Ekonomi
- **Hazırlık:** İnce kâse bolluğu glut aşamasında. Altın 100.
- **Adımlar:** Vaha Pazarı’nda meşale al ve fiyatı izle.
- **Beklenen:** Fiyat düşer ama eşyanın satış değerinin altına inmez.
- **Motor:** geçti · **Oyun:** denenmedi

## 33. Görev başına altın üst sınırı

- **Alan:** Ödül sınırı
- **Hazırlık:** Ödenmemiş Muhafızlar, büyük görev.
- **Adımlar:** 50 altınlık savaş ödülünü iki kez iste.
- **Beklenen:** İlk istekte 50, ikincide 10 verilir. Toplam 60.
- **Motor:** geçti · **Oyun:** denenmedi

## 34. Üç ordugâh ayrılınca Halvard

- **Alan:** İsteğe bağlı boss
- **Hazırlık:** Seviye 1. Bordro bulundu.
- **Adımlar:** Kuzey ateşine bordroyu oku, yaralılara ilaç ver, savaş.
- **Beklenen:** Halvard 15 yerine 10 canla başlar. Kaçış açıktır.
- **Motor:** geçti · **Oyun:** denenmedi

## 35. Halvard’dan kaçış görevi bitirmez

- **Alan:** İsteğe bağlı boss
- **Hazırlık:** Aynı görev, hazırlıksız.
- **Adımlar:** Savaşa gir ve kaybet ya da kaç.
- **Beklenen:** halvard-again aşaması açılır. Kılıçsız konuşma yolu durur.
- **Motor:** geçti · **Oyun:** denenmedi

## 36. Muhafızlar işe alınınca yol açılır

- **Alan:** Dünya sonucu
- **Hazırlık:** Halvard’la anlaşıldı.
- **Adımlar:** Kervancıların peşin ödemesini seç.
- **Beklenen:** Baskınlar biter, refakatli yol olayı başlar, living:unpaid-guards hired olur.
- **Motor:** geçti · **Oyun:** denenmedi

## 37. Orkideyi savaşmadan sağmak

- **Alan:** İsteğe bağlı boss
- **Hazırlık:** Altın 4. Kıyı ateşi spread aşamasında.
- **Adımlar:** Rüzgâr kuralını öğren, balık al, rüzgâra karşı dolan, sağ, yolu öğret.
- **Beklenen:** Son yearly-harvest. Ateş biter, yıllık hasat başlar. Zam kalkar, hasat ve 20 itibar birlikte iksiri 8 altına indirir.
- **Motor:** geçti · **Oyun:** denenmedi

## 38. Ölen çiçek her yıl açmaz

- **Alan:** Karar sonucu
- **Hazırlık:** Orkide savaşta öldü.
- **Adımlar:** Limana dön.
- **Beklenen:** share-yearly görünmez. give-all açıktır.
- **Motor:** geçti · **Oyun:** denenmedi

## 39. Barnaby binmene izin verir

- **Alan:** Sayaç
- **Hazırlık:** Azık 1.
- **Adımlar:** Azık ver, ekmeği heybeye koy, ahıra git.
- **Beklenen:** Keyif 5 olur ve ride-barnaby açılır.
- **Motor:** geçti · **Oyun:** denenmedi

## 40. Barnaby’yi çekmek

- **Alan:** Sayaç
- **Hazırlık:** Yeni görev.
- **Adımlar:** İpinden çek, süreyi say.
- **Beklenen:** Keyif 0 olur. ride-barnaby görünmez, görev öteki yollarla sürer.
- **Motor:** geçti · **Oyun:** denenmedi

## 41. Hızlı iz sürmek

- **Alan:** Zamana karşı kanıt
- **Hazırlık:** Kırmızı İplikli Mektuplar.
- **Adımlar:** Hemen çık, kapıyı çalma, gece yola çık, yukarı çık.
- **Beklenen:** trail-days 0 kalır, caught-timing açılır. hand-over için kanıt eksiktir.
- **Motor:** geçti · **Oyun:** denenmedi

## 42. Yavaş ve kanıtlı iz

- **Alan:** Zamana karşı kanıt
- **Hazırlık:** Aynı görev.
- **Adımlar:** Yazıları ayır, para izini sor, balyayı ara, adı kayıtla karşılaştır.
- **Beklenen:** find-son ve hand-over açılır.
- **Motor:** geçti · **Oyun:** denenmedi

## 43. Kapanan yaygın sorun geri gelmez

- **Alan:** Olay
- **Hazırlık:** Tuzsuz Balık tütsü ocağıyla bitti.
- **Adımlar:** 1000 saat bekle.
- **Beklenen:** Tuz kervanı olayı retired kalır.
- **Motor:** geçti · **Oyun:** denenmedi

## 44. Defterin ailelere gitmesi

- **Alan:** Dünya sonucu
- **Hazırlık:** Gelgitin Altı Saati, son karar.
- **Adımlar:** Adları kapı kapı götür.
- **Beklenen:** Kavuşan yolcular olayı başlar, living:tide-ledger families olur, duran vapur olayı artık açılmaz.
- **Motor:** geçti · **Oyun:** denenmedi

## 45. Merrin’le anlaşmanın sonradan gelen bedeli

- **Alan:** Karar sonucu
- **Hazırlık:** Merrin’le sessizce anlaşıldı.
- **Adımlar:** 12. günden sonra Kızılburç’ta Agnes’le konuş.
- **Beklenen:** Kapıda Bir Tüccar anlaşmazlığı açılır.
- **Motor:** geçti · **Oyun:** denenmedi

## 46. Harcanan panzehir geri gelmez

- **Alan:** Eşya
- **Hazırlık:** Panzehir 2. Acı Kök, hasta aşaması.
- **Adımlar:** İki panzehiri ver.
- **Beklenen:** Çantada panzehir kalmaz. Ödül olarak panzehir verilmez, Kökiskele itibarı 8, şifacı itibarı 6 artar.
- **Motor:** geçti · **Oyun:** denenmedi

## 47. Ana hikâye bittikten sonra

- **Alan:** Ana hikâye
- **Hazırlık:** Finali tamamlanmış kayıt.
- **Adımlar:** Yerleşimleri gez.
- **Beklenen:** Yeni yerel görev ve anlaşmazlık çıkmaz, bekleyen sonuçlar işlemez. Final metni değişmez.
- **Motor:** koşmadı, elle denenecek · **Oyun:** denenmedi

## 48. Görev eşyası satılmaz

- **Alan:** Eşya
- **Hazırlık:** Tuz çuvalı ya da bordro üstte.
- **Adımlar:** Dükkânda satış listesini aç.
- **Beklenen:** Görev eşyası listede yoktur. Günlükte görünür.
- **Motor:** koşmadı, elle denenecek · **Oyun:** denenmedi

## 49. Eski kayıt

- **Alan:** Kayıt
- **Hazırlık:** LivingWorld’den önceki bir kayıt.
- **Adımlar:** Kaydı yükle, bir gün geç, yeniden kaydet.
- **Beklenen:** Kayıt açılır. Olaylar o günden başlar, geçmişe dönük ödül ya da ceza gelmez.
- **Motor:** koşmadı, elle denenecek · **Oyun:** denenmedi

## 50. Uzun metin ve küçük pencere

- **Alan:** Arayüz
- **Hazırlık:** 1280×720 pencere. Kırmızı İplikli Mektuplar, choice aşaması.
- **Adımlar:** Dört seçeneği ve sonuç metnini oku.
- **Beklenen:** Metin taşmaz, bütün düğmelere fareyle ve klavyeyle ulaşılır, zar ve bedel seçimden önce görünür.
- **Motor:** koşmadı, elle denenecek · **Oyun:** denenmedi

## 51. Haritadaki hedef

- **Alan:** Arayüz
- **Hazırlık:** Tuzsuz Balık kervan aşamasında.
- **Adımlar:** Günlükten görevi izle.
- **Beklenen:** İşaret Tuz Yolu’nu gösterir, aşama değişince Sazlık Köyü’ne döner.
- **Motor:** koşmadı, elle denenecek · **Oyun:** denenmedi
