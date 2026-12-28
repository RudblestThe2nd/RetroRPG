# Ilvane

`sifaci` · Yeşilgeçit · drow kadın · Şifacı · yaş: yaklaşık 310, görünüşü 45

## Kim

Vel’Shara’dan gelme. Hastaların nefesini düzenlediği ezginin sahibi onu geri istedi, mektup üç aydır cebinde.

- **Kişilik:** Ölçülü, sakin, kuru mizahlı. Soruyu nefese böler. Üzüldüğünde elini yıkar.
- **Ekonomik durum:** Un ve helva karşılığı da çalışır. Kıyafeti sade, tek değerli eşyası dikiş takımı.
- **Yaşın dayanağı:** “Benim o kadar vaktim var” diyor, Neyra’nın teyzesi, uzun yıllardır şifacı. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** İnce uzun, külrengi mor ten, omuza inmeyen beyaz saç örgüsü, açık leylak göz, uzun sivri kulak. Sol yanağında beyaz bir un çizgisi. Elleri çok yıkanmaktan soluk.
- **Kıyafet:** Kapalı yakalı koyu patlıcan elbise, gri yeşil şifacı önlüğü, dirseğe kadar bağlanmış beyaz keten kolluk, yumuşak deri ayakkabı.
- **Aksesuar:** Boynunda kemik düğmeli iğnelik. Sol önlük cebinden ucu görünen katlı mektup. Kemerde küçük makas.
- **Boy:** insan erkeğin 0.96 katı. Y sınıfında 123, O sınıfında 100 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#8A7498` |
| Saç | `#E6E4EC` |
| Elbise | `#3B2A44` |
| Önlük | `#6D7A66` |
| Keten | `#DAD5C6` |
| Un çizgisi | `#F2EEE4` |
| Mektup | `#D8BE86` |

**Her pozda aynı kalacaklar:** sol yanakta beyaz un çizgisi, beyaz tek örgü, cepte katlı mektup, beyaz keten kolluklar.

**Ayna:** Un çizgisi hikâyede geçiyor. Aynalı karede çizgiyi ve mektubu elle sol tarafa geri taşı.

**Eldeki görsel:** Hazır karşılığı yok. profession-scholar-scribe-female yalnız drow teni için örnek.

## Pozlar

- **Ayakta:** Elleri önünde kuru bezle kavuşuk, ağırlığı tek bacağında.
- **Oturarak:** Sandalyenin ucunda dik oturur, iki parmağı dizinde ritim tutar.
- **İş başında:** Havanda ot ezer, öbür eli kabı tutar. Omuzları gevşek.
- **Beklerken:** Dört sayımlık nefes alır, omuz bir piksel yükselir, parmağı iki kez vurur.
- **Konuşurken:** Avucunu aşağı çevirip yavaşça indirir, nefesi yavaşlatır gibi.

## Kareler

Toplam 21 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| is | Y | 4 | 280 / 160 / 160 / 320 | Tokmak havanın içinde solda → Tokmak döner, sağda → Tokmak kalkar, toz görünür → Kabı eğip bakar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Şifacı: Son hastanın başında oturur, nefesini sayar | otur_idle | Y | 566,520 | hayır | yok | Biri boş iki iskemle; Hasta yatağı |
| 6–12 | Şifacı: Sargı kaynatır, sıradaki hastaya bakar | is | Y | 176,520, kesim y 378 | hayır | Şifacı masası; Havan ve sargı | İlaç rafı |
| 12–17 | Meydan ve yöre dışı: Dere kıyısından ot toplar, yaşlıları kapıda yoklar | ayakta_idle | Y | 200,606 | hayır | Ot sepeti | Dere ve değirmen; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 17–24 | Şifacı: Pencereyi aralar, handaki gürültünün bitmesini bekler | ayakta_idle | Y | 520,598 | evet | yok | Biri boş iki iskemle; Perdeli geçit |

- `pencere`: Boş iskemle bu gece de yanında durur.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 512,262.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92401 ve 92402, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Ilvane, a drow healer woman who looks 45, slender and tall, ash violet skin, white hair in one braid resting on the shoulder, pale lilac eyes, long pointed ears, one short streak of white flour on her left cheek, high collared dark aubergine dress, grey green healer apron, white linen wraps from wrist to elbow, soft leather shoes, a small needle case on a neck cord, a folded letter sticking out of the left apron pocket, small scissors on the belt. Left: standing calmly with both hands folded in front holding a clean linen cloth. Middle: sitting upright on the edge of a plain small wooden block, two fingers tapping on her knee as if counting breaths. Right: grinding herbs in a small stone mortar held at waist height, one hand on the pestle and one steadying the bowl. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, red eyes, evil expression, spider, bare shoulders, cleavage, armor, purple robe with gold, war paint, scar, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92411 ve 92412, başlangıç resmi `kaynak/npc-sifaci-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Ilvane, a drow healer woman who looks 45, slender and tall, ash violet skin, white hair in one braid resting on the shoulder, pale lilac eyes, long pointed ears, one short streak of white flour on her left cheek, high collared dark aubergine dress, grey green healer apron, white linen wraps from wrist to elbow, soft leather shoes, a small needle case on a neck cord, a folded letter sticking out of the left apron pocket, small scissors on the belt, standing calmly with both hands folded in front holding a clean linen cloth, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, red eyes, evil expression, spider, bare shoulders, cleavage, armor, purple robe with gold, war paint, scar, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92421 ve 92422, başlangıç resmi `kaynak/npc-sifaci-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Ilvane, a drow healer woman who looks 45, slender and tall, ash violet skin, white hair in one braid resting on the shoulder, pale lilac eyes, long pointed ears, one short streak of white flour on her left cheek, high collared dark aubergine dress, grey green healer apron, white linen wraps from wrist to elbow, soft leather shoes, a small needle case on a neck cord, a folded letter sticking out of the left apron pocket, small scissors on the belt, sitting upright on the edge of a plain small wooden block, two fingers tapping on her knee as if counting breaths, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, red eyes, evil expression, spider, bare shoulders, cleavage, armor, purple robe with gold, war paint, scar, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92431 ve 92432, başlangıç resmi `kaynak/npc-sifaci-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Ilvane, a drow healer woman who looks 45, slender and tall, ash violet skin, white hair in one braid resting on the shoulder, pale lilac eyes, long pointed ears, one short streak of white flour on her left cheek, high collared dark aubergine dress, grey green healer apron, white linen wraps from wrist to elbow, soft leather shoes, a small needle case on a neck cord, a folded letter sticking out of the left apron pocket, small scissors on the belt, grinding herbs in a small stone mortar held at waist height, one hand on the pestle and one steadying the bowl, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, red eyes, evil expression, spider, bare shoulders, cleavage, armor, purple robe with gold, war paint, scar, two people, crowd, character sheet, duplicate figure
```
