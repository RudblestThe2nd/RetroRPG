# Rhogar Ocaklı

`bay-yerli` · Fener Koyu · ejderdoğan erkek · Ad oymacısı · 47 yaşında

## Kim

Serim’in levhasına “Seril” yazdı. Annesi her cuma gelip yanlış adı öpüyor.

- **Kişilik:** Harf harf düşünür, önemli sözü heceler. Sessizliği uzarsa iri elini taşa koyar.
- **Ekonomik durum:** Şapel ve bağışla geçinir. Üstünde değerli bir şey yok, örgüleri Thessa Ana’dan.
- **Yaşın dayanağı:** Babasının bacaya ad kazıdığı evden ayrılıp şapelde usta olmuş. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Ejderdoğan. Koyu kurşuni mavi pul, açık gri boğaz, aşağı bakan küçük boynuz sırası, geniş çene, bal rengi göz, çok iri eller, uzun kuyruk. Kanadı yok. Pul aralarında taş tozu.
- **Kıyafet:** Kısa kollu bej iş gömleği, uzun taş tozu önlüğü, geniş kuşak. Kuyruğunda dar gelen çizgili örgü. Pençeli ayak çıplak.
- **Aksesuar:** Kemer kılıfında üç keski, ahşap tokmak, sağ başparmağında küçük örgü kılıf.
- **Boy:** insan erkeğin 1.05 katı. Y sınıfında 134, O sınıfında 109 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Pul | `#4A5A70` |
| Boğaz | `#A9AFB4` |
| Boynuz | `#C2B69C` |
| Gömlek | `#C8B48C` |
| Önlük | `#7D7468` |
| Örgü kırmızı | `#A83F3A` |
| Örgü krem | `#DFCFA8` |

**Her pozda aynı kalacaklar:** çizgili dar kuyruk örgüsü, kurşuni mavi pul, sağ başparmakta örgü kılıf, kemerde üç keski.

**Ayna:** Başparmak kılıfı ve aletlerin eli değişir. İş pozu aynalanmaz.

**Eldeki görsel:** runtime-v1/dragonborn/male kızıl. Oran örnek, renk ve boynuz ayrı ki Toran’la karışmasın.

## Pozlar

- **Ayakta:** İri elleri önünde kavuşuk, başı eğik, kuyruk örgüsü yanda görünür.
- **Oturarak:** Alçak taburede sığmaz gibi oturur, kuyruğu yana uzanır, elleri dizinde.
- **İş başında:** Taş levhaya harf kazır. Keski sol elinde, tokmak sağda, yüzü taşa yakın.
- **Beklerken:** Başparmağını bir harfin üstünü örter gibi bastırır.
- **Konuşurken:** Heceyle birlikte parmağını üç kez indirir. Ağız kareleri yavaştır.

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 200 / 200 / 200 / 240 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 200 / 200 / 200 / 240 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_talk | O | 4 | 200 / 200 / 200 / 240 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Keski taşa yerleşir → Tokmak kalkar → Vurur, iki piksellik toz → Başparmağıyla harfi siler |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Yerel ev: Nöbetçi evinde, denize bakan odada uyur | otur_uyku | Y | 200,540 | hayır | yok | Alçak sedir; Nöbetçi evi; Yöre zemin şeridi: kaldırımlı kıyı yolu |
| 6–12 | Kayıp isimler şapeli (08-09): Şapelde boş levhaları düzeltir | is | Y | 560,572 (oda 560,500) | hayır | Boş ad levhaları | Sağ kemer; Boş ad yüzeyi |
| 12–18 | Meydan ve yöre dışı: Sahilde yazıya uygun taş arar | ayakta_idle | Y | 590,606 | evet | yok | Kıyı yolu; Yöre zemin şeridi: kaldırımlı kıyı yolu |
| 18–24 | Fener makine katı (06-10): Fenercinin yanında oturur, kısılacak ışığı bekler | otur_idle | O | 598,496 (oda 598,424) | evet | yok | Alçak ahşap tabure; Işık çarkı; Tuzlu cam |
| 08-09 ya da 06-10 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 590,606 | evet | yok | Kıyı yolu; Yöre zemin şeridi: kaldırımlı kıyı yolu |

- `is`: Keski levhanın yüzüne değer. Levhada okunur harf çizilmez.

Yerleşim haritasında piyonun ayak noktası: Yerel ev 430,366, Meydan ve yöre dışı 330,604.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 94101 ve 94102, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Rhogar, a 47 year old dragonborn stone letter carver man, very large hands, reptilian dragon head with wide jaw, dark slate blue scales with a pale grey throat, a row of small downward horns, honey coloured eyes, long tail wearing a tight striped red and cream knitted tail warmer, clawed bare feet, beige short sleeved work shirt, long stone dusted apron, wide sash with three chisels, wooden mallet, a tiny knitted sleeve on the right thumb. Left: standing with big hands folded in front, head lowered shyly, striped knitted tail warmer visible at his side. Middle: sitting on a plain small wooden block that looks too small for him, hands on his knees, tail stretched to one side. Right: carving into a blank stone slab at chest height, chisel in the left hand and wooden mallet in the right, face close to the stone. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, red scales, warrior, readable letters on stone, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 94111 ve 94112, başlangıç resmi `kaynak/npc-bay-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Rhogar, a 47 year old dragonborn stone letter carver man, very large hands, reptilian dragon head with wide jaw, dark slate blue scales with a pale grey throat, a row of small downward horns, honey coloured eyes, long tail wearing a tight striped red and cream knitted tail warmer, clawed bare feet, beige short sleeved work shirt, long stone dusted apron, wide sash with three chisels, wooden mallet, a tiny knitted sleeve on the right thumb, standing with big hands folded in front, head lowered shyly, striped knitted tail warmer visible at his side, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, red scales, warrior, readable letters on stone, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 94121 ve 94122, başlangıç resmi `kaynak/npc-bay-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Rhogar, a 47 year old dragonborn stone letter carver man, very large hands, reptilian dragon head with wide jaw, dark slate blue scales with a pale grey throat, a row of small downward horns, honey coloured eyes, long tail wearing a tight striped red and cream knitted tail warmer, clawed bare feet, beige short sleeved work shirt, long stone dusted apron, wide sash with three chisels, wooden mallet, a tiny knitted sleeve on the right thumb, sitting on a plain small wooden block that looks too small for him, hands on his knees, tail stretched to one side, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, red scales, warrior, readable letters on stone, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 94131 ve 94132, başlangıç resmi `kaynak/npc-bay-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Rhogar, a 47 year old dragonborn stone letter carver man, very large hands, reptilian dragon head with wide jaw, dark slate blue scales with a pale grey throat, a row of small downward horns, honey coloured eyes, long tail wearing a tight striped red and cream knitted tail warmer, clawed bare feet, beige short sleeved work shirt, long stone dusted apron, wide sash with three chisels, wooden mallet, a tiny knitted sleeve on the right thumb, carving into a blank stone slab at chest height, chisel in the left hand and wooden mallet in the right, face close to the stone, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, red scales, warrior, readable letters on stone, two people, crowd, character sheet, duplicate figure
```
