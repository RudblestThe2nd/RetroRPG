# Erlin Sazdamar

`reeds-yerli` · Sazlık Köyü · elf erkek · Balık mezatçısı · yaş: yaklaşık 200, görünüşü 34

## Kim

Sazlıkta doğdu ama hiç kayığa binmedi, yüzme bilmediğini de yalnız Seliane biliyor.

- **Kişilik:** Mezat hızıyla konuşur, sayarak bitirir. Korkunca yavaşlar. Suya sırtını dönmez.
- **Ekonomik durum:** Mezadın komisyonuyla iyi geçinir. Parlak düğme ve temiz yaka sever, paçası her zaman kuru.
- **Yaşın dayanağı:** İki yüz yıldır sazlıkta, çocuklar ona “dede” diyor, Liora’nın küçük kardeşi. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** İnce uzun, açık ten, uzun sivri kulak, ablasınınkiyle aynı bal rengi saç, ama ensede kısa atkuyruğu. Hareketli kaş, geniş ağız.
- **Kıyafet:** Balık pulu gibi parlayan mavi gri yelek, krem gömlek, boyunda sarı fular, dizine kadar temiz çizme.
- **Aksesuar:** Elinde küçük mezat tokmağı, kulak arkasında beyaz tüy kalem, kemerde fiyat çentiği atılmış çubuklar.
- **Boy:** insan erkeğin 0.99 katı. Y sınıfında 127, O sınıfında 103 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#F2AD80` |
| Saç | `#C79A4E` |
| Yelek | `#5D7C8C` |
| Gömlek | `#E1D7BE` |
| Fular | `#D2A02F` |
| Çizme | `#5B3C28` |
| Tokmak | `#8A5A34` |

**Her pozda aynı kalacaklar:** sarı fular, pullu mavi gri yelek, kulak arkasında tüy kalem, ablasıyla aynı saç ve burun.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** Hazır karşılığı yok. Yüz Liora’nın föyünden türetilir.

## Pozlar

- **Ayakta:** Bir ayağı önde, tokmaklı eli dirsekten kırık, öbür eli kalabalığa açık.
- **Oturarak:** Bacak bacak üstüne atar, tokmağı dizinde tıklatır.
- **İş başında:** Mezat açar. Bir eli yukarıda parmak sayar, tokmaklı eli iner.
- **Beklerken:** Kaşı kalkar, parmağıyla sessizce iki sayar.
- **Konuşurken:** Tokmağı küçük küçük öne atar. Ağız kareleri öbürlerinden hızlı döner.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 80 / 80 / 80 / 120 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 80 / 80 / 80 / 120 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Parmak bir → Parmak iki, gövde öne → Tokmak iner → Kol açılır, “sattım” |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–5 | Han: Hasır damlı handa, suya bakmayan odada uyur | otur_uyku | Y | 560,574, kesim y 600 | evet | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| 5–12 | Pazar: Mezadı açar, balıkçıları sesinden tanır | is | Y | 400,580 | hayır | Balık kasaları | Basamak sandığı; Pazar kemeri |
| 12–18 | Meydan ve yöre dışı: İskelenin kuru tarafında ağ sayar | ayakta_idle | Y | 590,606 | evet | yok | Asılı ağ; Yöre zemin şeridi: iskele tahtası ve kum |
| 18–24 | Han: Yolculara gidip görmediği yerleri sorar | otur_idle | Y | 560,574, kesim y 600 | evet | Ön masa, InnArt çizimi; Ekmek tabağı | Tezgâh önü tabureleri |

- `is`: Basamak sandığının üstünde durur.
- `ag`: Yüzü ağa, sırtı suya dönük değil. Suya yakın çizilmez.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 400,458.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93101 ve 93102, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Erlin, an elf fish auctioneer man who looks 34, tall and thin, fair skin, long pointed ears, honey blonde hair in a short low ponytail, lively raised eyebrow, wide mouth, clean shaven, blue grey vest patterned like fish scales, cream shirt, yellow neckerchief, clean dry knee high boots, small wooden auction gavel, white quill behind the ear, notched tally sticks on the belt. Left: standing with one foot forward, gavel hand bent at the elbow, the other hand open towards the viewer. Middle: sitting cross legged on a plain small wooden block, gavel resting on his knee, grinning. Right: calling an auction, one arm raised counting two with his fingers, the other hand bringing the small gavel down. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, fishing rod, wet clothes, elf prince, long loose hair, armor, bow, beard, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93111 ve 93112, başlangıç resmi `kaynak/npc-reeds-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Erlin, an elf fish auctioneer man who looks 34, tall and thin, fair skin, long pointed ears, honey blonde hair in a short low ponytail, lively raised eyebrow, wide mouth, clean shaven, blue grey vest patterned like fish scales, cream shirt, yellow neckerchief, clean dry knee high boots, small wooden auction gavel, white quill behind the ear, notched tally sticks on the belt, standing with one foot forward, gavel hand bent at the elbow, the other hand open towards the viewer, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, fishing rod, wet clothes, elf prince, long loose hair, armor, bow, beard, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93121 ve 93122, başlangıç resmi `kaynak/npc-reeds-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Erlin, an elf fish auctioneer man who looks 34, tall and thin, fair skin, long pointed ears, honey blonde hair in a short low ponytail, lively raised eyebrow, wide mouth, clean shaven, blue grey vest patterned like fish scales, cream shirt, yellow neckerchief, clean dry knee high boots, small wooden auction gavel, white quill behind the ear, notched tally sticks on the belt, sitting cross legged on a plain small wooden block, gavel resting on his knee, grinning, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, fishing rod, wet clothes, elf prince, long loose hair, armor, bow, beard, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93131 ve 93132, başlangıç resmi `kaynak/npc-reeds-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Erlin, an elf fish auctioneer man who looks 34, tall and thin, fair skin, long pointed ears, honey blonde hair in a short low ponytail, lively raised eyebrow, wide mouth, clean shaven, blue grey vest patterned like fish scales, cream shirt, yellow neckerchief, clean dry knee high boots, small wooden auction gavel, white quill behind the ear, notched tally sticks on the belt, calling an auction, one arm raised counting two with his fingers, the other hand bringing the small gavel down, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, fishing rod, wet clothes, elf prince, long loose hair, armor, bow, beard, two people, crowd, character sheet, duplicate figure
```
