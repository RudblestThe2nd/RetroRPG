# Zarek Zerha

`yolcu` · Yeşilgeçit · githyanki erkek · Eski kafile kılavuzu · 50 yaşında

## Kim

Siste kaybolan Kethri’nin yerine “burada” dedi. Her akşam emanet adı meydanda sesleniyor.

- **Kişilik:** Bulunduğu yerdekileri sayar. Az hareket eder, hep çıkışa yakın durur.
- **Ekonomik durum:** Parası yok, odasını odun kırarak öder. Kıyafeti pahalı değil, dağa dayanıklı.
- **Yaşın dayanağı:** Eski kafile kılavuzu, geçidi Borga’yla birlikte açmış. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Uzun, kuru yapılı. Sarı ten, alın ve şakakta koyu benekler, kısa kesilmiş kırlaşmış siyah saç, çökük yanak, uzun sivri kulak. Dudağı rüzgârdan çatlak.
- **Kıyafet:** Solmuş yeşil dağ pelerini, kürk astarlı deri yelek, gri yün pantolon, hiç çıkarmadığı ağır çivili çizmeler.
- **Aksesuar:** Belinde on dört düğümlü sayım ipi, on beşinci yeri boş. Omuzda sarılı halat. Boynunda küçük pirinç düdük.
- **Boy:** insan erkeğin 0.98 katı. Y sınıfında 125, O sınıfında 102 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#D5A047` |
| Benek | `#8E6426` |
| Saç | `#4B4848` |
| Pelerin | `#46573F` |
| Deri | `#6A4529` |
| Halat | `#B79A63` |
| Çizme | `#3D2B22` |

**Her pozda aynı kalacaklar:** on dört düğümlü ip, solmuş yeşil pelerin, benekli sarı yüz ve kır saç, çivili ağır çizme.

**Ayna:** Halat aynada omuz değiştirir, kabul edilir.

**Eldeki görsel:** civilian-traveler-male sarışın bir elf. Yalnız yeşil pelerin fikri korunur, baş ve ten githyankiye döner.

## Pozlar

- **Ayakta:** Ağırlığı arkadaki ayağında, bir eli sayım ipinde, yüzü yola dönük.
- **Oturarak:** Oturağın ucunda, ayakları kalkmaya hazır basar. Pelerini hâlâ üstünde.
- **İş başında:** Elini ağzına siper edip uzağa seslenir, öbür eli ipteki boş yeri tutar.
- **Beklerken:** Başparmağı bir düğümden ötekine geçer.
- **Konuşurken:** İki parmağıyla odadakileri sayar gibi işaret eder.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | El ağza kalkar → Göğüs dolar, ağız açılır → Seslenir, pelerin ucu oynar → El iner, başını yana eğip dinler |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Pencereye en yakın yatakta uyur, çizmeleri ayağındadır | otur_uyku | Y | 600,574, kesim y 600 | evet | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |
| 6–12 | Han: Avluda Vark için odun kırar | ayakta_idle | Y | 470,606 | hayır | Balta ve kütük | Tezgâh önü tabureleri; Odun destesi |
| 12–17 | Meydan ve yöre dışı: Yol ağzında gelenleri sayar | ayakta_idle | Y | 196,606 | hayır | yok | Yol ağzı; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 17–20 | Meydan ve yöre dışı: Gün batarken emanet adı seslenir, cevap bekler | is | Y | 196,606 | hayır | yok | Yol ağzı; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 20–24 | Han: Kapıya yakın masada oturur | otur_idle | Y | 600,574, kesim y 600 | evet | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |

- `han-gece`: 0–6 arası Tovin de handaysa ön masa soldan 330’da başlar.
- `avlu`: Han çiziminde avlu yok. Odunu içeri taşımış, balta kütüğü önünde. Ön masa çizilmez.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 62,654.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92501 ve 92502, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Zarek, a 50 year old githyanki former mountain guide man, tall and lean, yellow ochre skin with dark brown spots on the forehead and temples, hollow cheeks, long pointed ears, short cropped greying black hair, weathered face, faded moss green mountain cloak, fur lined leather vest, grey wool trousers, heavy hobnailed boots, coil of rope over one shoulder, a long counting cord with many knots hanging from the belt, small brass whistle on the neck. Left: standing with weight on the back foot, one hand touching the knotted cord on his belt, looking into the distance. Middle: sitting on the edge of a plain small wooden block, boots flat as if ready to stand up, cloak still on, hands loosely together. Right: calling out a name into the distance with one hand cupped beside his open mouth, the other hand holding the knotted cord. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, blond hair, pale skin, elf prince, handsome youth, sword, armor, bow, clean new clothes, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92511 ve 92512, başlangıç resmi `kaynak/npc-yolcu-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Zarek, a 50 year old githyanki former mountain guide man, tall and lean, yellow ochre skin with dark brown spots on the forehead and temples, hollow cheeks, long pointed ears, short cropped greying black hair, weathered face, faded moss green mountain cloak, fur lined leather vest, grey wool trousers, heavy hobnailed boots, coil of rope over one shoulder, a long counting cord with many knots hanging from the belt, small brass whistle on the neck, standing with weight on the back foot, one hand touching the knotted cord on his belt, looking into the distance, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, blond hair, pale skin, elf prince, handsome youth, sword, armor, bow, clean new clothes, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92521 ve 92522, başlangıç resmi `kaynak/npc-yolcu-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Zarek, a 50 year old githyanki former mountain guide man, tall and lean, yellow ochre skin with dark brown spots on the forehead and temples, hollow cheeks, long pointed ears, short cropped greying black hair, weathered face, faded moss green mountain cloak, fur lined leather vest, grey wool trousers, heavy hobnailed boots, coil of rope over one shoulder, a long counting cord with many knots hanging from the belt, small brass whistle on the neck, sitting on the edge of a plain small wooden block, boots flat as if ready to stand up, cloak still on, hands loosely together, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, blond hair, pale skin, elf prince, handsome youth, sword, armor, bow, clean new clothes, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92531 ve 92532, başlangıç resmi `kaynak/npc-yolcu-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Zarek, a 50 year old githyanki former mountain guide man, tall and lean, yellow ochre skin with dark brown spots on the forehead and temples, hollow cheeks, long pointed ears, short cropped greying black hair, weathered face, faded moss green mountain cloak, fur lined leather vest, grey wool trousers, heavy hobnailed boots, coil of rope over one shoulder, a long counting cord with many knots hanging from the belt, small brass whistle on the neck, calling out a name into the distance with one hand cupped beside his open mouth, the other hand holding the knotted cord, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, blond hair, pale skin, elf prince, handsome youth, sword, armor, bow, clean new clothes, two people, crowd, character sheet, duplicate figure
```
