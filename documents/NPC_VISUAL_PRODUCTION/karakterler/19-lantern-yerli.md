# Brindle Zemberek

`lantern-yerli` · Fenerli Maden · gnom erkek · Oyuncakçı · 68 yaşında

## Kim

Tilly yine gelsin diye tahta kuşun dişini bilerek ince bırakıyor.

- **Kişilik:** Hızlı başlar, sonda yavaşlar. Lafı bitmeyince ensesini kurar gibi yapar. Yalnızlığını işe çevirir.
- **Ekonomik durum:** Çocuklara bedava onarır, geçimi Zorka gibi yay müşterilerinden. Kıyafeti eski, aletleri parlak.
- **Yaşın dayanağı:** Tovin’in dayısı, on yıldır atölyede yalnız. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Gnom. Ufak tefek, tepesi açık, iki yana fırlamış beyaz saç, pos bıyık, çok uzun sivri kulak, kemerli burun. Tovin’le aynı burun ve kulak.
- **Kıyafet:** Petrol mavisi iş önlüğü, dirsekleri yamalı hardal hırka, kısa paçalı pantolon, keçe terlik.
- **Aksesuar:** Alnına kalkmış tek camlı büyüteç, önlük göğsünde sıra sıra eğe ve küçük çarklar, omzunda tahta kuş.
- **Boy:** insan erkeğin 0.62 katı. Y sınıfında 79, O sınıfında 64 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#F09A6A` |
| Saç | `#E4E0D8` |
| Önlük | `#2C5A66` |
| Hırka | `#B0832F` |
| Pirinç | `#C99540` |
| Tahta kuş | `#B5713B` |
| Cevher ışığı | `#69C7D6` |

**Her pozda aynı kalacaklar:** omuzda tahta kuş, iki yana fırlamış beyaz saç ve pos bıyık, alında tek camlı büyüteç, petrol mavisi önlük.

**Ayna:** Kuş omuz değiştirir, kabul edilir.

**Eldeki görsel:** Hazır karşılığı yok. Burun ve kulak Tovin’in föyünden türetilir.

## Pozlar

- **Ayakta:** Tahta kuşu iki avucunda tutar, parmak ucunda yükselir.
- **Oturarak:** Fıçı taburede, ayakları halkasında, dirsekleri dizinde.
- **İş başında:** Oturarak küçük dişi eğeler. Büyüteç gözünde, parça iki parmak arasında.
- **Beklerken:** Elini ensesine götürüp görünmez anahtarı iki kez çevirir.
- **Konuşurken:** Parmakları çark gibi döner, son karede yavaşlar.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 80 / 80 / 120 / 240 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 80 / 80 / 120 / 240 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Eğe dişin üstünde → Eğe ileri → Eğe geri, tek kıvılcım → Dişi ışığa tutar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Oyuncakçı atölyesi (08-07): Atölyenin tezgâh altı yatağında uyur | otur_uyku | Y | 656,516 (oda 656,444) | evet | yok | Fıçı tabure; Çalışma tezgâhı |
| 6–13 | Oyuncakçı atölyesi (08-07): Vitrindeki kaideyi siler, kırık oyuncak bekler | ayakta_idle | Y | 262,546 (oda 262,474) | hayır | yok | Basamak sandığı; Cam vitrin; Çalışma tezgâhı |
| 13–18 | Yeraltı meydanı (05-14): Yeraltı meydanında çocuklara kuş uçurtur | ayakta_idle | Y | 576,546 (oda 576,474) | evet | Tahta kuş | Saat kaidesi; Devrik fener |
| 18–24 | Oyuncakçı atölyesi (08-07): Küçük dişleri eğeler, birini biraz ince bırakır | is | Y | 656,516 (oda 656,444) | evet | Eğe ve dişliler | Fıçı tabure; Çalışma tezgâhı |
| 08-07 ya da 05-14 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 196,606 | hayır | yok | Oyuncakçı cephesi; Yöre zemin şeridi: gri meydan taşı |

- `is`: Dişliler tezgâhın ön kenarında durur.
- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 520,388.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93801 ve 93802, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Brindle, a 68 year old adult gnome toymaker man, tiny adult proportions, bald on top with white hair sticking out at both sides, bushy white moustache, very long pointed ears, hooked nose, petrol blue work apron with rows of small files and brass gears in the chest pockets, mustard cardigan with patched elbows, short trousers, felt slippers, a single lens magnifier pushed up on the forehead, a small carved wooden bird sitting on his shoulder. Left: standing on tiptoe and holding a small wooden bird in both cupped hands. Middle: sitting on a plain tall wooden block, elbows on knees, feet off the ground. Right: sitting and filing a tiny brass gear held between two fingers, magnifier lowered over one eye. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, garden gnome, red pointed hat, long beard, robot, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93811 ve 93812, başlangıç resmi `kaynak/npc-lantern-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Brindle, a 68 year old adult gnome toymaker man, tiny adult proportions, bald on top with white hair sticking out at both sides, bushy white moustache, very long pointed ears, hooked nose, petrol blue work apron with rows of small files and brass gears in the chest pockets, mustard cardigan with patched elbows, short trousers, felt slippers, a single lens magnifier pushed up on the forehead, a small carved wooden bird sitting on his shoulder, standing on tiptoe and holding a small wooden bird in both cupped hands, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, garden gnome, red pointed hat, long beard, robot, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93821 ve 93822, başlangıç resmi `kaynak/npc-lantern-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Brindle, a 68 year old adult gnome toymaker man, tiny adult proportions, bald on top with white hair sticking out at both sides, bushy white moustache, very long pointed ears, hooked nose, petrol blue work apron with rows of small files and brass gears in the chest pockets, mustard cardigan with patched elbows, short trousers, felt slippers, a single lens magnifier pushed up on the forehead, a small carved wooden bird sitting on his shoulder, sitting on a plain tall wooden block, elbows on knees, feet off the ground, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, garden gnome, red pointed hat, long beard, robot, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93831 ve 93832, başlangıç resmi `kaynak/npc-lantern-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Brindle, a 68 year old adult gnome toymaker man, tiny adult proportions, bald on top with white hair sticking out at both sides, bushy white moustache, very long pointed ears, hooked nose, petrol blue work apron with rows of small files and brass gears in the chest pockets, mustard cardigan with patched elbows, short trousers, felt slippers, a single lens magnifier pushed up on the forehead, a small carved wooden bird sitting on his shoulder, sitting and filing a tiny brass gear held between two fingers, magnifier lowered over one eye, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, garden gnome, red pointed hat, long beard, robot, two people, crowd, character sheet, duplicate figure
```
