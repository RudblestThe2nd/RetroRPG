# Merrin Çıkın

`birch-yerli` · Akhuş Köyü · buçukluk erkek · Kaşık oymacısı · 41 yaşında

## Kim

Dönmeyen Tobbel’in adına her bahar yeni kaşık asıyor, annesi oğlunun uğradığını sanıyor.

- **Kişilik:** Sözünü yonga düşünce keser. Yalan söylerken hızlı zımparalar. Neşesi biraz telaşlı.
- **Ekonomik durum:** Az kazanır, malını bedava dağıtır. Eli bol, cebi boş.
- **Yaşın dayanağı:** Yedi yıldır her bahar Tobbel’in kaşığını oyuyor, Tilda’nın amcaoğlu, çocukları tohum taşıyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Buçukluk. Yuvarlak yüz, kumral dağınık bukle, seyrek favori, hafif sivri kulak. Sol elini kullanır. Çıplak tüylü ayak.
- **Kıyafet:** Huş kabuğu rengi keten gömlek, kahverengi deri yelek, yeşil kuşak, dizde biten pantolon. Kucağında talaş önlüğü.
- **Aksesuar:** Yelek ceplerinden çıkan üç tahta kaşık, kulak arkasında kısa kurşun, belinde kıvrık oyma bıçağı.
- **Boy:** insan erkeğin 0.67 katı. Y sınıfında 86, O sınıfında 70 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#D37042` |
| Saç | `#9A6A3A` |
| Gömlek | `#D9CDB2` |
| Yelek | `#6A4630` |
| Kuşak | `#5E7040` |
| Huş | `#E4D3AC` |
| Bıçak | `#9AA0A4` |

**Her pozda aynı kalacaklar:** ceplerde üç kaşık, bıçak hep sol elde, yeşil kuşak, çıplak tüylü ayak.

**Ayna:** Solaklığı hikâyenin düğümü. İş pozu aynalanmaz, sağa ya da sola dönük iki ayrı çizim yapılır.

**Eldeki görsel:** civilian-street-vendor-male oran ve yüz için örnek.

## Pozlar

- **Ayakta:** Sağ elinde bitmiş kaşığı uzatır, sol eli cebindeki öbür kaşıklarda.
- **Oturarak:** Bağdaşa yakın, dizleri açık, önlüğü talaş dolu.
- **İş başında:** Oturarak kaşık oyar. Bıçak sol elinde, kaşık sağda, yonga öne düşer.
- **Beklerken:** Kaşığın sapını koklar, başparmağını çukurunda gezdirir.
- **Konuşurken:** Kaşığı karşısındakinin eline bırakır gibi uzatır.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Bıçak sapın başında → Bıçak iter → Yonga ayrılır, havada iki piksel → Kaşığı çevirip bakar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Kaşıkçı hanının çatı odasında uyur | otur_uyku | Y | 440,560, kesim y 600 | hayır | Ön masa, InnArt çizimi; Maşrapa | Kat minder (gnom ve buçukluk için) |
| 6–12 | Oyuk ağaç sığınağı (08-04): Oyuk ağacın çevresinde düşmüş dal arar | ayakta_idle | Y | 300,566 (oda 300,494) | hayır | Huş dalları | Huş kökü |
| 12–18 | Pazar: Tahta kaşık satar, almayanın da eline tutuşturur | ayakta_idle | Y | 340,600 | hayır | Kaşık sepeti | Sol sebze tezgâhı |
| 18–24 | Han: Kapının yanında yontar, dönenlere bıçak verir | is | Y | 470,560, kesim y 600 | hayır | Ön masa, InnArt çizimi; Kaşık sepeti | Kat minder (gnom ve buçukluk için) |
| 08-04 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 590,606 | evet | yok | Oyuk ağaç; Yöre zemin şeridi: huş kökü ve papatyalı çim |

- `han-is`: Ön masa dizini örter, eller masa çizgisinin üstünde kalır.
- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 352,470.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92801 ve 92802, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Sadik, a 41 year old adult halfling spoon carver man, short adult proportions, round friendly face with thin sideburns, messy light brown curls, small pointed ears, birch white linen shirt, brown leather vest with three wooden spoons sticking out of the pockets, green sash, knee length trousers, wood shavings on a small apron, short pencil behind the ear, bare hairy feet. Left: standing and offering a finished wooden spoon with his right hand, the left hand on the spoons in his vest pocket. Middle: sitting on a plain small wooden block, knees apart, both hands resting on a wooden spoon in his lap, shavings on the apron. Right: sitting and carving a wooden spoon, small curved knife in his left hand, spoon in his right hand, a curl of wood falling. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sword, dagger fight, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92811 ve 92812, başlangıç resmi `kaynak/npc-birch-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Sadik, a 41 year old adult halfling spoon carver man, short adult proportions, round friendly face with thin sideburns, messy light brown curls, small pointed ears, birch white linen shirt, brown leather vest with three wooden spoons sticking out of the pockets, green sash, knee length trousers, wood shavings on a small apron, short pencil behind the ear, bare hairy feet, standing and offering a finished wooden spoon with his right hand, the left hand on the spoons in his vest pocket, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sword, dagger fight, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92821 ve 92822, başlangıç resmi `kaynak/npc-birch-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Sadik, a 41 year old adult halfling spoon carver man, short adult proportions, round friendly face with thin sideburns, messy light brown curls, small pointed ears, birch white linen shirt, brown leather vest with three wooden spoons sticking out of the pockets, green sash, knee length trousers, wood shavings on a small apron, short pencil behind the ear, bare hairy feet, sitting on a plain small wooden block, knees apart, both hands resting on a wooden spoon in his lap, shavings on the apron, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sword, dagger fight, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92831 ve 92832, başlangıç resmi `kaynak/npc-birch-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Sadik, a 41 year old adult halfling spoon carver man, short adult proportions, round friendly face with thin sideburns, messy light brown curls, small pointed ears, birch white linen shirt, brown leather vest with three wooden spoons sticking out of the pockets, green sash, knee length trousers, wood shavings on a small apron, short pencil behind the ear, bare hairy feet, sitting and carving a wooden spoon, small curved knife in his left hand, spoon in his right hand, a curl of wood falling, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sword, dagger fight, two people, crowd, character sheet, duplicate figure
```
