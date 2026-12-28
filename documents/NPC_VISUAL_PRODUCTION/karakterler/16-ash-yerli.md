# Ivara Közal

`ash-yerli` · Kül Yaylası · tiefling kadın · Ebe · 72 yaşında

## Kim

İkizlerden hangisinin önce doğduğunu bilmiyor, mavi boncuğu rastgele taktı.

- **Kişilik:** Herkesi doğumundan tanıtır, en utandırıcı ayrıntıyı en tatlı sesle söyler. Gözü güler.
- **Ekonomik durum:** Emeği boncuk, yemek ve çorapla ödenir. Eşyası az, hepsi kullanışlı.
- **Yaşın dayanağı:** Kırk yıl önceki doğumda zaten ebeydi, ikizler bugün kırk yaşında. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Yaşlı tiefling. Solmuş gül kurusu ten, derin gülme çizgileri, aşınmış küt iki boynuz, kalın gri örgü. Hafif kambur, elleri iri ve sağlam. İnce kuyruk.
- **Kıyafet:** Kül grisi yün elbise, mor bordo hırka, geniş cepli beyaz önlük, keçe çizme.
- **Aksesuar:** Boynunda bir dizi mavi cam boncuk, çapraz asılı deri ebe çantası, boynuzuna sarılı küçük kundak bağı.
- **Boy:** insan erkeğin 0.88 katı. Y sınıfında 113, O sınıfında 92 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#C1604F` |
| Boynuz | `#4C3B40` |
| Saç | `#A7A2A0` |
| Elbise | `#5E5A5F` |
| Hırka | `#6A2F43` |
| Önlük | `#DDD3C0` |
| Boncuk | `#3E86C8` |

**Her pozda aynı kalacaklar:** mavi cam boncuk dizisi, aşınmış küt boynuz, kalın gri örgü, çapraz deri çanta.

**Ayna:** Çanta yön değiştirir, kabul edilir.

**Eldeki görsel:** Hazır karşılığı yok.

## Pozlar

- **Ayakta:** Hafif öne eğik, bir eli çantasında, öbürü karşısındakinin yanağına uzanacak gibi.
- **Oturarak:** Dizlerini bitiştirir, kucağında boncuk kesesi ya da bez.
- **İş başında:** Bir kolunda kundak, öbür elinde mavi boncuğu ışığa tutar.
- **Beklerken:** Boncukları sayar, birinde durur.
- **Konuşurken:** İki elini yana açıp bir bebeğin boyunu gösterir.

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| ayakta_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | O | 4 | 280 / 160 / 160 / 320 | Boncuk avuçta → Göz hizasına kalkar → Mavi parıltı, göz kısılır → Kundağın yanına iner |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Tahliye edilen okul (05-08): Okulun boş odasında uyur, çantası başucundadır | otur_uyku | O | 250,438 (oda 250,366) | hayır | yok | Öğretmen iskemlesi; Öğretmen masası |
| 6–12 | Meydan ve yöre dışı: Kapı kapı dolaşıp gebelerin ayağına bakar | ayakta_idle | Y | 596,606 | evet | yok | Ocak ve ateş; Yöre zemin şeridi: küllü taş yol |
| 12–18 | Cam ocağı (05-06): Cam ocağının yanında boncuk seçer | is | O | 520,538 (oda 520,466) | hayır | Mavi boncuk kesesi | Kum tezgâhı; Cam ocağı |
| 18–24 | Tahliye edilen okul (05-08): Kundak yıkar, ikizleri ayrı ayrı dinler | is | O | 440,532 (oda 440,460) | evet | Kundak leğeni | Uzun sıra |
| 05-08 ya da 05-06 kapalıyken, ayrıca lav sonunda bütün gün | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 596,606 | evet | yok | Ocak ve ateş; Yöre zemin şeridi: küllü taş yol |

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 366,546.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93501 ve 93502, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Ivara, a 72 year old tiefling midwife woman, slightly stooped, faded rose red skin with deep laugh lines, two worn blunt horns, thick grey braid, large steady hands, thin tail, ash grey wool dress, plum burgundy cardigan, white apron with wide pockets, felt boots, a string of blue glass beads around the neck, leather midwife bag worn across the body. Left: standing slightly bent forward with a warm smile, one hand on her bag, the other hand reaching out gently. Middle: sitting on a plain small wooden block, knees together, sorting blue glass beads in her lap. Right: cradling a small bundled swaddle of cloth in one arm while lifting a blue glass bead towards the light with the other hand. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, demon, evil witch, fire, wings, pitchfork, blood, crystal ball, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93511 ve 93512, başlangıç resmi `kaynak/npc-ash-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Ivara, a 72 year old tiefling midwife woman, slightly stooped, faded rose red skin with deep laugh lines, two worn blunt horns, thick grey braid, large steady hands, thin tail, ash grey wool dress, plum burgundy cardigan, white apron with wide pockets, felt boots, a string of blue glass beads around the neck, leather midwife bag worn across the body, standing slightly bent forward with a warm smile, one hand on her bag, the other hand reaching out gently, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, demon, evil witch, fire, wings, pitchfork, blood, crystal ball, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93521 ve 93522, başlangıç resmi `kaynak/npc-ash-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Ivara, a 72 year old tiefling midwife woman, slightly stooped, faded rose red skin with deep laugh lines, two worn blunt horns, thick grey braid, large steady hands, thin tail, ash grey wool dress, plum burgundy cardigan, white apron with wide pockets, felt boots, a string of blue glass beads around the neck, leather midwife bag worn across the body, sitting on a plain small wooden block, knees together, sorting blue glass beads in her lap, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, demon, evil witch, fire, wings, pitchfork, blood, crystal ball, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93531 ve 93532, başlangıç resmi `kaynak/npc-ash-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Ivara, a 72 year old tiefling midwife woman, slightly stooped, faded rose red skin with deep laugh lines, two worn blunt horns, thick grey braid, large steady hands, thin tail, ash grey wool dress, plum burgundy cardigan, white apron with wide pockets, felt boots, a string of blue glass beads around the neck, leather midwife bag worn across the body, cradling a small bundled swaddle of cloth in one arm while lifting a blue glass bead towards the light with the other hand, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, demon, evil witch, fire, wings, pitchfork, blood, crystal ball, two people, crowd, character sheet, duplicate figure
```
