# Mekânlar ve katmanlar

Bu belge aynı veriyi mekâna göre sıralar. Tam sayılar `yerlesimler.csv` ve `katmanlar.csv` içinde.

Çizim sırası her mekânda aynıdır: fon, arka nesneler, karakter, ön nesneler, ışık tonu, diyalog paneli. Kutular maskenin dış sınırını gösterir. **Fon parçası dikdörtgen olarak kopyalanmaz**, nesnenin kenarı piksel piksel maskelenir. Pazardaki terazinin kefeleri arasından karakter görünmelidir.

## Yeşilgeçit Hanı, saat saat

Takvimde aynı anda handa bulunabilecek en kalabalık durumlar:

| Saat | Kimler | Not |
|---|---|---|
| 0–6 | Marta 258,522 · Tovin 442,560 · Zarek 600,574 · Vark 676,546 | Vark tezgâh arkasında oturur. |
| 6–12 | Marta · Vark · Zarek avlu işiyle 470,606 | Ön masa çizilmez. |
| 12–18 | Marta · Vark | |
| 18–20 | Marta · Tilda 334,502 · Tovin · Vark | Marta ile Tilda aynı masada ama küs. Aralarında 76 piksel var, kolları birbirine değmez. |
| 20–24 | Yukarıdakiler ve Zarek | En kalabalık an, beş kişi. |

Görev tanığı köşe masasındaysa Tilda 384,560, Tovin 500,560 noktasına geçer. Çizim sırası: Vark, Marta, Tilda, köşe masası, Tovin, Zarek, ön masa.

## Mekân mekân

### Fırın

Işık #F2B25A %10. Fırın sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Marta | 0–4 | otur_uyku, O | 572,512 | yok | Alçak ahşap tabure; Taş fırın |
| Marta | 4–12 | is, O | 330,466 | Hamur tezgâhı; Hamur ve un | Ekmek tahtası; Askı |
| Marta | 12–17 | ayakta_idle, O | 440,466 | Hamur tezgâhı; Taze somunlar | Askı; Taş fırın |
| Marta | 17–24 | ayakta_idle, O | 586,524 | Kül kovası ve elek | Taş fırın; Sağ tezgâh |

### Demirci

Işık #FF8A30 %16. Ocak solda, yüzün sol yanı.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Toran Bakırsap | 6–12 | is, Y | 440,566 | Örs ve kütük | Demir ocağı; Kılıç tezgâhı |
| Toran Bakırsap | 18–24 | otur_idle, Y | 600,528 | yok | Alçak ahşap tabure; Alçak kapı |
| Sabine Marr | 6–12 | is, Y | 440,560 | Örs ve kütük; Bakır kâseler | Demir ocağı; Kılıç tezgâhı |

### Şifacı

Işık #E09A50 %12. Mum ve kandil.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Ilvane | 0–6 | otur_idle, Y | 566,520 | yok | Biri boş iki iskemle; Hasta yatağı |
| Ilvane | 6–12 | is, Y | 176,520 | Şifacı masası; Havan ve sargı | İlaç rafı |
| Ilvane | 17–24 | ayakta_idle, Y | 520,598 | yok | Biri boş iki iskemle; Perdeli geçit |

### Han

Işık #F0A050 %10. Sıcak ocak ışığı solda. Gece aynı.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Marta | 0–6 | otur_uyku, O | 258,522 | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| Marta | 6–12 | otur_idle, O | 258,522 | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| Marta | 12–18 | otur_idle, O | 258,522 | Köşe masası; Bakliyat çanağı | Pencere ve perde; Duvar sırası |
| Marta | 18–24 | otur_idle, O | 258,522 | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| Marta | 12–18 | otur_idle, O | 258,522 | Köşe masası; Maya kavanozu | Pencere ve perde; Duvar sırası |
| Vark Kırıkzincir | 0–6 | otur_uyku, Y | 676,546 | Han tezgâhı | Şişe rafları |
| Vark Kırıkzincir | 6–12 | ayakta_idle, Y | 676,548 | Han tezgâhı; Çorba kazanı | Şişe rafları |
| Vark Kırıkzincir | 12–17 | is, Y | 676,548 | Han tezgâhı | Şişe rafları |
| Vark Kırıkzincir | 17–24 | ayakta_idle, Y | 676,548 | Han tezgâhı | Şişe rafları |
| Tilda Karaharman | 18–24 | otur_idle, O | 334,502 | Köşe masası; Dokuza bölünmüş tabak | Kat minder (gnom ve buçukluk için); Duvar sırası |
| Tovin Çeyrek | 0–6 | otur_uyku, Y | 442,560 | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |
| Tovin Çeyrek | 18–24 | otur_idle, Y | 442,560 | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |
| Zarek Zerha | 0–6 | otur_uyku, Y | 600,574 | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| Zarek Zerha | 6–12 | ayakta_idle, Y | 470,606 | Balta ve kütük | Tezgâh önü tabureleri; Odun destesi |
| Zarek Zerha | 20–24 | otur_idle, Y | 600,574 | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| Toran Bakırsap | 0–6 | otur_uyku, Y | 470,574 | Ön masa, InnArt çizimi; Maşrapa | yok |
| Merrin Çıkın | 0–6 | otur_uyku, Y | 440,560 | Ön masa, InnArt çizimi; Maşrapa | Kat minder (gnom ve buçukluk için) |
| Merrin Çıkın | 18–24 | is, Y | 470,560 | Ön masa, InnArt çizimi; Kaşık sepeti | Kat minder (gnom ve buçukluk için) |
| Sabine Marr | 18–24 | otur_idle, O | 258,522 | Köşe masası; Bakır kâseler | Pencere ve perde; Duvar sırası |
| Erlin Sazdamar | 0–5 | otur_uyku, Y | 560,574 | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| Erlin Sazdamar | 18–24 | otur_idle, Y | 560,574 | Ön masa, InnArt çizimi; Ekmek tabağı | Tezgâh önü tabureleri |
| Cora Vael | 0–6 | otur_uyku, O | 258,522 | Köşe masası; Maşrapa | Pencere ve perde; Duvar sırası |
| Cora Vael | 18–24 | otur_idle, O | 258,522 | Köşe masası; Tavla tahtası | Pencere ve perde; Duvar sırası |
| Vashar Sekizyol | 0–6 | otur_uyku, Y | 470,574 | Ön masa, InnArt çizimi; Maşrapa | yok |
| Vashar Sekizyol | 17–24 | ayakta_idle, Y | 470,606 | On ikinci şişe | Tezgâh önü tabureleri; Tuz kalıpları |
| Vark Kırıkzincir | 17–24, masalar arasında dolaşırken (isteğe bağlı ikinci nokta) | ayakta_idle, Y | 522,548 | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| Tilda Karaharman | 18–24, görev tanığı köşe masasındayken | otur_idle, Y | 384,560 | Ön masa, InnArt çizimi; Dokuza bölünmüş tabak | Kat minder (gnom ve buçukluk için) |
| Tovin Çeyrek | 0–6 ve 18–24, görev tanığı köşe masasındayken | otur_idle, Y | 500,560 | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |

### Pazar

Işık #FFF0C8 %8. Gün ışığı sol üst.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Tilda Karaharman | 12–18 | ayakta_idle, Y | 306,596 | yok | Sol sebze tezgâhı |
| Tovin Çeyrek | 11–18 | is, O | 640,450 | Sağ tezgâh; Pirinç terazi | Sağ sundurma |
| Toran Bakırsap | 12–18 | ayakta_idle, Y | 330,604 | yok | Sakin iş atı |
| Agnes Ward | 6–12 | ayakta_idle, Y | 560,606 | Kumaş topları | Kumaş tezgâhı |
| Merrin Çıkın | 12–18 | ayakta_idle, Y | 340,600 | Kaşık sepeti | Sol sebze tezgâhı |
| Sabine Marr | 12–18 | ayakta_idle, Y | 330,602 | Ters bakır kâse | Bakır kâseler |
| Liora Köksaran | 12–18 | ayakta_idle, Y | 470,604 | yok | Sağ tezgâh; Islak halat kangalı |
| Erlin Sazdamar | 5–12 | is, Y | 400,580 | Balık kasaları | Basamak sandığı; Pazar kemeri |
| Cora Vael | 6–12 | is, Y | 470,602 | Ayaklı gişe masası | Sağ tezgâh |
| Vashar Sekizyol | 6–12 | is, Y | 470,602 | Tuz kalıpları | Sağ tezgâh |

### Tapınak

Işık #D9A05A %12. Mum, arkadan mavi vitray.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Cora Vael | 12–18 | ayakta_idle, Y | 500,600 | Okuma kürsüsü | Sunak ve mumlar |

### Dokuz Klan salonu (03-10)

Işık #D08A40 %16. İki yan kandil. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Zorka Taşomuz | 13–18 | otur_idle, O | 640,470 | Mektup ve yazı tahtası | Sağ klan sıraları |

### Bent kontrol kulübesi (04-03)

Işık #4E8C80 %18. Kandil sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Nell Reed | 0–6 | otur_uyku, Y | 500,512 | yok | Alçak ahşap tabure; Kontrol kürsüsü |
| Nell Reed | 18–24 | ayakta_idle, Y | 470,562 | Çorba kazanı | Kontrol kürsüsü; Duvar kandili |

### Cam ocağı (05-06)

Işık #F07A28 %18. Ocak sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Ivara Közal | 12–18 | is, O | 520,538 | Mavi boncuk kesesi | Kum tezgâhı; Cam ocağı |

### Tahliye edilen okul (05-08)

Işık #8A3A3A %18. Kızıl pencere sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Ivara Közal | 0–6 | otur_uyku, O | 250,438 | yok | Öğretmen iskemlesi; Öğretmen masası |
| Ivara Közal | 18–24 | is, O | 440,532 | Kundak leğeni | Uzun sıra |

### Bram’ın fırını (05-09)

Işık #F0D090 %8. Pencere ve fırın. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Kethri Ruhan | 12–18 | ayakta_idle, O | 566,566 | Odun destesi | Ekmek fırını; Odunlu tezgâh |

### Bekçinin kulübesi (05-12)

Işık #5C78C0 %20. Soğuk gece, kapı sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Borga Taşyolu | 13–17 | otur_idle, O | 92,428 | Yolcu defteri | Duvar sırası |

### Yeraltı meydanı (05-14)

Işık #6A8A78 %16. Yeraltı ışığı, fener sağda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Brindle Zemberek | 13–18 | ayakta_idle, Y | 576,546 | Tahta kuş | Saat kaidesi; Devrik fener |

### Batıdaki oyma evler (06-02)

Işık #6FA05E %20. Yeşil odun ışığı. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Liora Köksaran | 0–6 | otur_uyku, O | 330,502 | yok | Alçak ahşap tabure; Çekmeceli dolap |

### İlk Kök’ün içi (06-03)

Işık #C08040 %14. Kehribar zemin. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Liora Köksaran | 6–12 | is, O | 500,512 | Canlı kök lifleri | Bakım rafı; Kehribar doku |

### Fenerin altındaki kabartma (06-04)

Işık #C79A62 %14. Fener solda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Liora Köksaran | 18–24 | otur_idle, Y | 590,528 | İskele tahtaları ön şeridi | Islak halat kangalı; Kök düğümü |

### Yük kayıt bürosu (06-08)

Işık #A0D0E0 %10. Deniz ışığı arkadan. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Neyra | 12–18 | ayakta_idle, O | 610,564 | yok | Gişe masası; Çıkarılmış yük parçaları |

### Fener makine katı (06-10)

Işık #D8D8B8 %10. Pencereler arkada. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Rhogar Ocaklı | 18–24 | otur_idle, O | 598,496 | yok | Alçak ahşap tabure; Işık çarkı; Tuzlu cam |

### Aşağı mahallenin evi (06-11)

Işık #D8D2C4 %8. Damdan düşen ışık. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Sabine Marr | 0–6 | otur_uyku, O | 236,484 | yok | Alçak sedir; Dam merdiveni |

### Dağıtım odası (06-13)

Işık #E08A58 %14. Kızıl sıva yansıması. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Dorna Suyolu | 13–18 | ayakta_idle, O | 590,524 | yok | Pirinç başlık; Taş su yolu |

### İki ailenin evi (06-16)

Işık #C8D2D8 %8. Dışarıdan gelen gün. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Zorka Taşomuz | 0–6 | otur_uyku, Y | 300,542 | yok | Eşik basamağı; Bahçe yolu |
| Zorka Taşomuz | 18–24 | ayakta_idle, Y | 606,560 | yok | Kapı kanadı; Sağ kanat |

### Tüccar ambarı (07-02)

Işık #B07A3A %18. Loş ambar. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Tilda Karaharman | 0–5 | otur_uyku, O | 262,476 | yok | Alçak sedir; Çuval yığını |
| Tovin Çeyrek | 6–11 | is, O | 470,496 | yok | Kâtip masası; Ambar terazisi |

### Mahalle mutfağı (07-12)

Işık #7A3E66 %20. Mor gölge, sıcak zemin. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Agnes Ward | 12–18 | is, O | 470,424 | yok | Uzun sıra; Kaput yığını; Beş kepçe |

### Konukevi (08-01)

Işık #E8B070 %12. Kapıdan gün ışığı. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Agnes Ward | 0–6 | otur_uyku, Y | 214,444 | yok | Sol yatak; Keten perdeler |
| Agnes Ward | 18–24 | is, Y | 214,444 | yok | Sol yatak; Kaput yığını |

### Şifa revakı (08-03)

Işık #5A78B0 %18. Soğuk mavi, ocak sağda sıcak. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Kethri Ruhan | 0–6 | otur_uyku, O | 560,502 | yok | Alçak sedir; Tuğla ocak |
| Kethri Ruhan | 18–24 | ayakta_idle, O | 262,542 | yok | Rüzgâr perdesi |

### Oyuk ağaç sığınağı (08-04)

Işık #4E6A5C %20. Orman gölgesi. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Merrin Çıkın | 6–12 | ayakta_idle, Y | 300,566 | Huş dalları | Huş kökü |

### Oyuncakçı atölyesi (08-07)

Işık #5AA8C0 %20. Mavi cevher. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Brindle Zemberek | 0–6 | otur_uyku, Y | 656,516 | yok | Fıçı tabure; Çalışma tezgâhı |
| Brindle Zemberek | 6–13 | ayakta_idle, Y | 262,546 | yok | Basamak sandığı; Cam vitrin; Çalışma tezgâhı |
| Brindle Zemberek | 18–24 | is, Y | 656,516 | Eğe ve dişliler | Fıçı tabure; Çalışma tezgâhı |

### Kayıp isimler şapeli (08-09)

Işık #5070A8 %20. Mavi, mum solda. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Rhogar Ocaklı | 6–12 | is, Y | 560,572 | Boş ad levhaları | Sağ kemer; Boş ad yüzeyi |

### Mira’nın sığınağı (08-17)

Işık #C89A50 %16. Kapı ışığı arkadan. Oda resmi tuvalde y 72’den başlar.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Borga Taşyolu | 0–6 | otur_uyku, O | 590,434 | yok | Sağ yatak; Aralık kapı |
| Borga Taşyolu | 17–24 | ayakta_idle, O | 420,572 | yok | Küçük soba ve iki tabak; Aralık kapı |

### Akhuş Köyü, yöre çizimi üstünde

Ön zemin şeridi: huş kökü ve papatyalı çim, tuvalde 0,566 ile 800,614 arası. Işık #E8E0A0 %8, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Merrin Çıkın | 08-04 kapalıyken | ayakta_idle, Y | 590,606 | yok | Oyuk ağaç; Yöre zemin şeridi: huş kökü ve papatyalı çim |

### Arduvaz, yöre çizimi üstünde

Ön zemin şeridi: mavi gri taş döşeme, tuvalde 0,566 ile 800,614 arası. Işık #4A6A8C %22, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Zorka Taşomuz | 6–13 | is, Y | 560,606 | Vagon fren kolu | Vagonlar; Yöre zemin şeridi: mavi gri taş döşeme |
| Zorka Taşomuz | 06-16 ya da 03-10 kapalıyken (mevcut meydan noktası) | is, Y | 560,606 | Vagon fren kolu | Vagonlar; Yöre zemin şeridi: mavi gri taş döşeme |

### Ayazçam Geçidi, yöre çizimi üstünde

Ön zemin şeridi: çakıllı dağ patikası, tuvalde 0,566 ile 800,614 arası. Işık #4A6078 %24, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Borga Taşyolu | 6–13 | is, Y | 196,606 | Yol işaret taşı | Dağ patikası; Yöre zemin şeridi: çakıllı dağ patikası |
| Borga Taşyolu | 08-17 ya da 05-12 kapalıyken | is, Y | 196,606 | Yol işaret taşı | Dağ patikası; Yöre zemin şeridi: çakıllı dağ patikası |

### Buzul Manastırı, yöre çizimi üstünde

Ön zemin şeridi: süpürülmüş karlı taş, tuvalde 0,566 ile 800,614 arası. Işık #C0E0FF %12, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Kethri Ruhan | 6–12 | is, Y | 590,606 | Kar yığını ve izi | Manastır revakı; Yöre zemin şeridi: süpürülmüş karlı taş |
| Kethri Ruhan | 08-03 ya da 05-09 kapalıyken | is, Y | 590,606 | Kar yığını ve izi | Manastır revakı; Yöre zemin şeridi: süpürülmüş karlı taş |

### Fener Koyu, yöre çizimi üstünde

Ön zemin şeridi: kaldırımlı kıyı yolu, tuvalde 0,566 ile 800,614 arası. Işık #4A3A78 %24, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Rhogar Ocaklı | 0–6 | otur_uyku, Y | 200,540 | yok | Alçak sedir; Nöbetçi evi; Yöre zemin şeridi: kaldırımlı kıyı yolu |
| Rhogar Ocaklı | 12–18 | ayakta_idle, Y | 590,606 | yok | Kıyı yolu; Yöre zemin şeridi: kaldırımlı kıyı yolu |
| Rhogar Ocaklı | 08-09 ya da 06-10 kapalıyken | ayakta_idle, Y | 590,606 | yok | Kıyı yolu; Yöre zemin şeridi: kaldırımlı kıyı yolu |

### Fenerli Maden, yöre çizimi üstünde

Ön zemin şeridi: gri meydan taşı, tuvalde 0,566 ile 800,614 arası. Işık #E09050 %14, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Brindle Zemberek | 08-07 ya da 05-14 kapalıyken | ayakta_idle, Y | 196,606 | yok | Oyuncakçı cephesi; Yöre zemin şeridi: gri meydan taşı |

### Kehribar Vahası, yöre çizimi üstünde

Ön zemin şeridi: kum rengi avlu taşı, tuvalde 0,566 ile 800,614 arası. Işık #FFC060 %10, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Sabine Marr | 06-11 kapalıyken | ayakta_idle, Y | 196,606 | yok | Vaha havuzu; Yöre zemin şeridi: kum rengi avlu taşı |

### Kökiskele, yöre çizimi üstünde

Ön zemin şeridi: ıslak iskele tahtası, tuvalde 0,566 ile 800,614 arası. Işık #5A8C88 %18, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Liora Köksaran | 06-02, 06-03 ya da 06-04 kapalıyken | ayakta_idle, Y | 196,606 | yok | İlk Kök; Yöre zemin şeridi: ıslak iskele tahtası |

### Kül Yaylası, yöre çizimi üstünde

Ön zemin şeridi: küllü taş yol, tuvalde 0,566 ile 800,614 arası. Işık #D06030 %18, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Ivara Közal | 6–12 | ayakta_idle, Y | 596,606 | yok | Ocak ve ateş; Yöre zemin şeridi: küllü taş yol |
| Ivara Közal | 05-08 ya da 05-06 kapalıyken, ayrıca lav sonunda bütün gün | ayakta_idle, Y | 596,606 | yok | Ocak ve ateş; Yöre zemin şeridi: küllü taş yol |

### Kızıl Su Kemeri, yöre çizimi üstünde

Ön zemin şeridi: kum ve kızıl basamak, tuvalde 0,566 ile 800,614 arası. Işık #FF9A60 %12, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Dorna Suyolu | 0–6 | otur_uyku, Y | 560,540 | yok | Taş eşik; Çıkış evi; Yöre zemin şeridi: kum ve kızıl basamak |
| Dorna Suyolu | 6–13 | is, Y | 236,606 | yok | Yol işaret taşı; Kızıl kemer; Yöre zemin şeridi: kum ve kızıl basamak |
| Dorna Suyolu | 18–24 | ayakta_idle, Y | 196,606 | İki su defteri | Giriş evi; Yöre zemin şeridi: kum ve kızıl basamak |
| Dorna Suyolu | 06-13 kapalıyken | is, Y | 236,606 | yok | Yol işaret taşı; Kızıl kemer; Yöre zemin şeridi: kum ve kızıl basamak |

### Kızılburç, yöre çizimi üstünde

Ön zemin şeridi: açık renk kaldırım taşı, tuvalde 0,566 ile 800,614 arası. Işık #FFE0A0 %8, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Agnes Ward | 08-01 ya da 07-12 kapalıyken | ayakta_idle, Y | 590,606 | yok | İç kale; Yöre zemin şeridi: açık renk kaldırım taşı |

### Mercan Köprüleri, yöre çizimi üstünde

Ön zemin şeridi: beyaz iskele taşı, tuvalde 0,566 ile 800,614 arası. Işık #FFF0D0 %8, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Neyra | 0–6 | otur_uyku, Y | 590,540 | yok | Alçak sedir; Dalgıçlar evi; Yöre zemin şeridi: beyaz iskele taşı |
| Neyra | 6–12 | is, Y | 590,606 | Dalış ipi ve ağırlık | İskele başı; Yöre zemin şeridi: beyaz iskele taşı |
| Neyra | 18–24 | otur_idle, Y | 590,540 | Dalış ipi ve ağırlık | Alçak sedir; Dalgıçlar evi; Yöre zemin şeridi: beyaz iskele taşı |
| Neyra | 06-08 kapalıyken | is, Y | 590,606 | Dalış ipi ve ağırlık | İskele başı; Yöre zemin şeridi: beyaz iskele taşı |

### Saz Bentleri, yöre çizimi üstünde

Ön zemin şeridi: kırmızımsı toprak ve saz, tuvalde 0,566 ile 800,614 arası. Işık #8C7060 %18, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Nell Reed | 6–12 | ayakta_idle, Y | 196,606 | Yılan balığı sepeti ve kova | Bent iskelesi; Yöre zemin şeridi: kırmızımsı toprak ve saz |
| Nell Reed | 12–18 | is, Y | 566,540 | Saz demetleri | Alçak ahşap tabure; Kıyı sazları; Yöre zemin şeridi: kırmızımsı toprak ve saz |
| Nell Reed | 04-03 kapalıyken | is, Y | 566,540 | Saz demetleri | Alçak ahşap tabure; Kıyı sazları; Yöre zemin şeridi: kırmızımsı toprak ve saz |

### Sazlık Köyü, yöre çizimi üstünde

Ön zemin şeridi: iskele tahtası ve kum, tuvalde 0,566 ile 800,614 arası. Işık #F0D890 %8, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Erlin Sazdamar | 12–18 | ayakta_idle, Y | 590,606 | yok | Asılı ağ; Yöre zemin şeridi: iskele tahtası ve kum |

### Tuz Yolu, yöre çizimi üstünde

Ön zemin şeridi: pembe avlu taşı, tuvalde 0,566 ile 800,614 arası. Işık #F0A0A0 %12, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Vashar Sekizyol | 12–17 | ayakta_idle, Y | 196,606 | yok | Çökmüş deve; Kervansaray avlusu; Yöre zemin şeridi: pembe avlu taşı |

### Yeşilgeçit, yöre çizimi üstünde

Ön zemin şeridi: toprak yol ve çim kenarı, tuvalde 0,566 ile 800,614 arası. Işık #C08A50 %14, yöre çiziminin rengi.

| Kim | Saat ya da durum | Animasyon | Tuval noktası | Önünde | Arkasında |
|---|---|---|---|---|---|
| Marta | 6–12 | ayakta_idle, Y | 196,606 | yok | Köprü ve değirmen; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 0–6 | otur_idle, Y | 560,540 | yok | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 6–12 | otur_idle, Y | 560,540 | Yamalanan çuval (kucak) | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 12–18 | otur_idle, Y | 560,540 | İp yumağı (kucak) | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 18–24 | otur_idle, Y | 560,540 | Mangal | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 6–12 | ayakta_idle, Y | 548,606 | Odun destesi | Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Marta | 12–18 | otur_idle, Y | 548,540 | Maya kavanozu | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Tilda Karaharman | 5–12 | is, Y | 196,606 | yok | Buğday tarlası; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Ilvane | 12–17 | ayakta_idle, Y | 200,606 | Ot sepeti | Dere ve değirmen; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Zarek Zerha | 12–17 | ayakta_idle, Y | 196,606 | yok | Yol ağzı; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Zarek Zerha | 17–20 | is, Y | 196,606 | yok | Yol ağzı; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Tovin Çeyrek | 6–11, ambar odası henüz kapalıysa oyun meydana alır | ayakta_idle, Y | 590,606 | yok | Ambar cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| Tilda Karaharman | 07-02 kapalıyken 0–5 (mevcut meydan noktası) | is, Y | 196,606 | yok | Buğday tarlası; Yöre zemin şeridi: toprak yol ve çim kenarı |
