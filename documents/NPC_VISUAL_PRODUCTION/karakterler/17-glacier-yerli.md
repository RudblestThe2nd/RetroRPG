# Kethri Ruhan

`glacier-yerli` · Buzul Manastırı · githyanki kadın · Yol süpürücüsü · 35 yaşında

## Kim

Siste adı okununca bağırmak istedi, sesi çıkmadı. Zarek yerine “burada” dedi ve kafile yürüdü.

- **Kişilik:** Sesi kısık, sözü seçilmiş. Kalanını süpürge sapıyla tıklar. Bakışı dolaysız.
- **Ekonomik durum:** Manastırın ekmeği ve odasıyla yaşar. Kendi malı yalnız sayım ipi ve süpürgesi.
- **Yaşın dayanağı:** Zarek’le aynı kafilede kılavuz, geçen kış kayboldu. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Githyanki. Açık sarı ten, elmacıkta seyrek benek, uzun sivri kulak, yandan örülmüş kısa siyah saç. Burun ucu ve kulaklar soğuktan kızarık. Boğazında kalın sargı.
- **Kıyafet:** Lacivert keşiş paltosu, bir beden büyük. Gri yün atkı boğazda üç kat, parmaksız eldiven, kürklü bot.
- **Aksesuar:** Boyundan uzun çalı süpürgesi, sapında tıklamaktan açılmış iki çentik. Bileğinde Zarek’inkinin eşi düğümlü ip.
- **Boy:** insan erkeğin 0.95 katı. Y sınıfında 122, O sınıfında 99 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#EDBB50` |
| Benek | `#A5782C` |
| Saç | `#26222A` |
| Palto | `#2B3A5C` |
| Atkı | `#8C9199` |
| Süpürge | `#A8854A` |
| Kızarıklık | `#D9764A` |

**Her pozda aynı kalacaklar:** üç kat gri atkı, iki çentikli uzun süpürge, yandan kısa siyah örgü, Zarek’inkinin eşi düğümlü ip.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** runtime-v1/githyanki/female oran ve ten için örnek.

## Pozlar

- **Ayakta:** İki eliyle süpürge sapına yaslanır, çenesi atkının içinde.
- **Oturarak:** Süpürge dizine çapraz, elleri bir bardağa sarılı gibi birleşik.
- **İş başında:** Karı uzun yaylarla süpürür. Gövde dönük, ayaklar açık.
- **Beklerken:** Süpürgenin sapına iki kez vurur. Hareket bir pikseldir.
- **Konuşurken:** Ağız az açılır, atkıyı bir parmağıyla indirir. Tam açık ağız karesi yoktur.

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız az açık, Vurgu |
| ayakta_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız az açık, Vurgu |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız az açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Süpürge sağda → Yayın ortası, kar kalkar → Süpürge solda → Geri dönüş |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Şifa revakı (08-03): Tuğla ocağın karşısındaki sedirde uyur | otur_uyku | O | 560,502 (oda 560,430) | hayır | yok | Alçak sedir; Tuğla ocak |
| 6–12 | Meydan ve yöre dışı: Avlunun ve basamakların karını süpürür | is | Y | 590,606 | evet | Kar yığını ve izi | Manastır revakı; Yöre zemin şeridi: süpürülmüş karlı taş |
| 12–18 | Bram’ın fırını (05-09): Bram’ın fırınında odun istifler, boğazını buhara tutar | ayakta_idle | O | 566,566 (oda 566,494) | hayır | Odun destesi | Ekmek fırını; Odunlu tezgâh |
| 18–24 | Şifa revakı (08-03): Rüzgâr perdesinin arkasında kısık sesle ad çalışır | ayakta_idle | O | 262,542 (oda 262,470) | hayır | yok | Rüzgâr perdesi |
| 08-03 ya da 05-09 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 590,606 | evet | Kar yığını ve izi | Manastır revakı; Yöre zemin şeridi: süpürülmüş karlı taş |

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 262,456.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93601 ve 93602, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Kethri, a 35 year old githyanki monastery path sweeper woman, lean, pale yellow skin with sparse brown spots on the cheekbones, long pointed ears reddened by cold, short black hair braided to the side, direct gaze, navy blue monk coat one size too large, thick grey wool scarf wrapped three times around the throat, fingerless gloves, fur boots, a birch twig broom taller than she is, knotted cord around the wrist. Left: standing and leaning on the tall broom with both hands, chin inside the scarf. Middle: sitting on a plain small wooden block, broom laid across her knees, hands held together for warmth. Right: sweeping in a wide arc with the long twig broom, body turned, feet apart. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, witch, flying broom, bare arms, summer clothes, sword, armor, open shouting mouth, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93611 ve 93612, başlangıç resmi `kaynak/npc-glacier-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Kethri, a 35 year old githyanki monastery path sweeper woman, lean, pale yellow skin with sparse brown spots on the cheekbones, long pointed ears reddened by cold, short black hair braided to the side, direct gaze, navy blue monk coat one size too large, thick grey wool scarf wrapped three times around the throat, fingerless gloves, fur boots, a birch twig broom taller than she is, knotted cord around the wrist, standing and leaning on the tall broom with both hands, chin inside the scarf, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, witch, flying broom, bare arms, summer clothes, sword, armor, open shouting mouth, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93621 ve 93622, başlangıç resmi `kaynak/npc-glacier-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Kethri, a 35 year old githyanki monastery path sweeper woman, lean, pale yellow skin with sparse brown spots on the cheekbones, long pointed ears reddened by cold, short black hair braided to the side, direct gaze, navy blue monk coat one size too large, thick grey wool scarf wrapped three times around the throat, fingerless gloves, fur boots, a birch twig broom taller than she is, knotted cord around the wrist, sitting on a plain small wooden block, broom laid across her knees, hands held together for warmth, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, witch, flying broom, bare arms, summer clothes, sword, armor, open shouting mouth, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93631 ve 93632, başlangıç resmi `kaynak/npc-glacier-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Kethri, a 35 year old githyanki monastery path sweeper woman, lean, pale yellow skin with sparse brown spots on the cheekbones, long pointed ears reddened by cold, short black hair braided to the side, direct gaze, navy blue monk coat one size too large, thick grey wool scarf wrapped three times around the throat, fingerless gloves, fur boots, a birch twig broom taller than she is, knotted cord around the wrist, sweeping in a wide arc with the long twig broom, body turned, feet apart, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, witch, flying broom, bare arms, summer clothes, sword, armor, open shouting mouth, two people, crowd, character sheet, duplicate figure
```
