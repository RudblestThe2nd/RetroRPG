# Marta

`emine` · Yeşilgeçit · insan kadın · Fırıncı · 58 yaşında

## Kim

Fırın annesinden, lonca kâğıdı ağabeyinin adına. Komşusunun borcunu gizlice kendi payından siliyor.

- **Kişilik:** Sesini yükseltmez, üzüldüğünde elindeki işi anlatır. Yüzü yumuşak, bakışı dikkatlidir. Gözü kapıya kayar.
- **Ekonomik durum:** Kendi fırını var, nakdi yok. Kıyafeti eski ama temiz ve onarılmış.
- **Yaşın dayanağı:** Bilek ağrısı, annesinden kalan kürek ve handaki yaşlı köylü çizimi. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Kısa boylu, geniş omuzlu, yuvarlak yüzlü. Ensede toplanmış gri saç, iki yanda kaçmış birer tutam. Kalın ön kollar. Sağ bileğinde keten sargı.
- **Kıyafet:** Bordo yün elbise, dirseğe kadar sıvalı kollar, unlu keten önlük, omuzda hardal rengi saçaklı şal. Kahverengi alçak ayakkabı.
- **Aksesuar:** Sağ bilekte Ilvane’nin sardığı keten bez. Önlük kuşağında kırmızı çuval ipi.
- **Boy:** insan erkeğin 0.86 katı. Y sınıfında 110, O sınıfında 89 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#DA8960` |
| Saç | `#A9A6A0` |
| Şal | `#A9742F` |
| Elbise | `#6E2A2C` |
| Önlük | `#D9C7A0` |
| Kırmızı ip | `#B3262B` |
| Ayakkabı | `#5A3A26` |

**Her pozda aynı kalacaklar:** gri topuz ve iki kaçak tutam, hardal saçaklı şal, sağ bilekte keten sargı, kırmızı kuşak ipi.

**Ayna:** Bilek sargısı aynada sol kola geçer. Aynalı karede sargıyı sağ bileğe geri taşı.

**Eldeki görsel:** civilian-villager-elder-female. Han seyircisi onu bu çizimle tanıyor. Saç, şal ve elbise rengi korunur.

## Pozlar

- **Ayakta:** Ağırlığı iki ayağında, elleri önlüğünün üstünde birleşik, başı hafif kapı yönünde.
- **Oturarak:** Sırtı dik değil, omuzları öne düşmüş. İki eli kucağında ya da masada bir kabın çevresinde.
- **İş başında:** Hamur açar. Gövdesi öne eğik, iki avucu hamurun üstünde, dirsekleri kırık.
- **Beklerken:** Bileğindeki sargıyı öbür eliyle bir kez ovar.
- **Konuşurken:** Sağ avucunu yukarı açar, sonra önlüğüne siler.

## Kareler

Toplam 39 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| ayakta_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | O | 4 | 280 / 160 / 160 / 320 | Avuçlar hamurun gerisinde, gövde dik → Gövde öne, avuçlar hamura basar → Hamur öne uzar, dirsekler açılır → Eller hamuru geri katlar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| **un görevi: bekliyor** | | | | | | | |
| 0–6 | Han: Köşe masasında başını koluna dayayıp uyuklar | otur_uyku | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| 6–12 | Han: Kapı her açıldığında başını kaldırır | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| 12–18 | Han: Hancının bakliyatını ayıklar, boş durmaz | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Bakliyat çanağı | Pencere ve perde; Duvar sırası |
| 18–24 | Han: Boş çanağı önünde, araba haberi bekler | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| **un görevi: sürüyor** | | | | | | | |
| 0–6 | Han: Ocağın başında, kapıya yakın sedirde uyur | otur_uyku | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| 6–12 | Meydan ve yöre dışı: Köprü yolunu gören duvarın dibinde bekler | ayakta_idle | Y | 196,606 | hayır | yok | Köprü ve değirmen; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 12–18 | Han: Mayayı besler, kavanozu sıcakta tutar | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Maya kavanozu | Pencere ve perde; Duvar sırası |
| 18–24 | Han: Dönen nöbetçilere arabayı sorar | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| **un görevi: fırın kapalı** | | | | | | | |
| 0–6 | Meydan ve yöre dışı: Fırının kapalı kepengi önündeki sedirde oturur, uyku tutmaz | otur_idle | Y | 560,540 | evet | yok | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 6–12 | Meydan ve yöre dışı: Boş çuvalları yamar | otur_idle | Y | 560,540 | evet | Yamalanan çuval (kucak) | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 12–18 | Meydan ve yöre dışı: Greta’nın iplerini sarar, veresiye tahtasını sayar | otur_idle | Y | 560,540 | evet | İp yumağı (kucak) | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 18–24 | Meydan ve yöre dışı: Mangal başında komşularla oturur | otur_idle | Y | 560,540 | evet | Mangal | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| **un görevi: ekmek çıktı** | | | | | | | |
| 0–4 | Fırın: Fırının üstündeki sıcak odada uyur | otur_uyku | O | 572,512 (oda 572,440) | evet | yok | Alçak ahşap tabure; Taş fırın |
| 4–12 | Fırın: Hamur açar, ilk üç tepsiyi çıkarır | is | O | 330,466 (oda 330,394), kesim y 370 | hayır | Hamur tezgâhı; Hamur ve un | Ekmek tahtası; Askı |
| 12–17 | Fırın: Tezgâhta durur, Tess’e hamur tutmayı gösterir | ayakta_idle | O | 440,466 (oda 440,394), kesim y 370 | hayır | Hamur tezgâhı; Taze somunlar | Askı; Taş fırın |
| 17–24 | Fırın: Külü eler, rafları çentikler | ayakta_idle | O | 586,524 (oda 586,452) | hayır | Kül kovası ve elek | Taş fırın; Sağ tezgâh |
| **öbür planlar uymadığında** | | | | | | | |
| 0–6 | Han: Ocağa yakın sedirde uyur | otur_uyku | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |
| 6–12 | Meydan ve yöre dışı: Komşularla yakacak ayırır | ayakta_idle | Y | 548,606 | evet | Odun destesi | Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 12–18 | Meydan ve yöre dışı: Duvar dibinde maya kavanozunu güneşlendirir | otur_idle | Y | 548,540 | evet | Maya kavanozu | Alçak sedir; Fırın cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 18–24 | Han: Hancıyla günün hesabını konuşur | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Boş çanak | Pencere ve perde; Duvar sırası |

- `han-is`: Eller masadaki çanağın hizasında. Ayrı iş çizimi gerekmez.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 544,372, Meydan ve yöre dışı 262,576, Meydan ve yöre dışı 292,522, Meydan ve yöre dışı 300,512.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92001 ve 92002, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Marta, a 58 year old human village baker woman, short and broad shouldered, round kind face with soft wrinkles, grey hair in a low bun with two loose strands, strong forearms, burgundy wool dress with sleeves rolled to the elbow, flour dusted cream linen apron, fringed mustard yellow shawl over the shoulders, a strip of white linen wrapped around her right wrist, a thin bright red cord tied at the apron waist, plain brown shoes. Left: standing with both hands folded over her apron, weight even, head turned slightly as if watching a door. Middle: sitting on a plain small wooden block, shoulders a little rounded, both hands resting together in her lap. Right: leaning forward and kneading a lump of pale bread dough at waist height with both palms, elbows bent. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, slim figure, blonde hair, crown, jewellery, baker hat, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92011 ve 92012, başlangıç resmi `kaynak/npc-emine-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Marta, a 58 year old human village baker woman, short and broad shouldered, round kind face with soft wrinkles, grey hair in a low bun with two loose strands, strong forearms, burgundy wool dress with sleeves rolled to the elbow, flour dusted cream linen apron, fringed mustard yellow shawl over the shoulders, a strip of white linen wrapped around her right wrist, a thin bright red cord tied at the apron waist, plain brown shoes, standing with both hands folded over her apron, weight even, head turned slightly as if watching a door, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, slim figure, blonde hair, crown, jewellery, baker hat, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92021 ve 92022, başlangıç resmi `kaynak/npc-emine-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Marta, a 58 year old human village baker woman, short and broad shouldered, round kind face with soft wrinkles, grey hair in a low bun with two loose strands, strong forearms, burgundy wool dress with sleeves rolled to the elbow, flour dusted cream linen apron, fringed mustard yellow shawl over the shoulders, a strip of white linen wrapped around her right wrist, a thin bright red cord tied at the apron waist, plain brown shoes, sitting on a plain small wooden block, shoulders a little rounded, both hands resting together in her lap, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, slim figure, blonde hair, crown, jewellery, baker hat, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92031 ve 92032, başlangıç resmi `kaynak/npc-emine-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Marta, a 58 year old human village baker woman, short and broad shouldered, round kind face with soft wrinkles, grey hair in a low bun with two loose strands, strong forearms, burgundy wool dress with sleeves rolled to the elbow, flour dusted cream linen apron, fringed mustard yellow shawl over the shoulders, a strip of white linen wrapped around her right wrist, a thin bright red cord tied at the apron waist, plain brown shoes, leaning forward and kneading a lump of pale bread dough at waist height with both palms, elbows bent, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, slim figure, blonde hair, crown, jewellery, baker hat, two people, crowd, character sheet, duplicate figure
```
