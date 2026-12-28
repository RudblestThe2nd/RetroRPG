# Borga Taşyolu

`frost-yerli` · Ayazçam Geçidi · cüce erkek · Yol taşçısı · yaş: orta yaşlı, görünüşü 56

## Kim

Odun payı kesilmesin diye deftere uydurma yolcular yazıyor. Her akşam ikinci tabağı koyuyor.

- **Kişilik:** Yargısını taş üstünden verir, “oturmuş” der. Saydığı her şeye tanık ister. Misafire açtır.
- **Ekonomik durum:** Payını odun olarak alır, para görmez. Kıyafeti kalın, taş tozu içinde, onarımı kendi eli.
- **Yaşın dayanağı:** Geçidi Zarek’le birlikte açmış, yolun işaret taşlarını kendi dikmiş. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Cüce. Fıçı gövde, kumral kır sakal iki kalın örgü, kaşlarda buz kırağısı, kalın burun, çatlak eller. Bir kaşının ortası taş yarasıyla bölük.
- **Kıyafet:** Koyun postu yakalı kahverengi palto, gri mavi örgü başlık, diz üstü deri tozluk, demir kabaralı bot.
- **Aksesuar:** Kemerde taşçı tokmağı ve su terazisi, göğsünde ipe bağlı yolcu defteri, sakal bağlarında iki yuvarlak çakıl.
- **Boy:** insan erkeğin 0.78 katı. Y sınıfında 100, O sınıfında 81 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#EB9468` |
| Sakal | `#8B6A48` |
| Kır | `#BDB6AA` |
| Palto | `#5F4530` |
| Post | `#CFC3AB` |
| Başlık | `#4F6478` |
| Taş | `#83888C` |

**Her pozda aynı kalacaklar:** çakıl bağlı iki sakal örgüsü, gri mavi başlık, göğüste ipli defter, bölük kaş.

**Ayna:** Bölük kaş sol tarafta. Aynada elle taşı.

**Eldeki görsel:** civilian-villager-elder-male cüce oranı için örnek.

## Pozlar

- **Ayakta:** Ayakları sabit, iki eli kemerinde, taş yoklar gibi hafif sallanır.
- **Oturarak:** Defter dizinde açık, parmağı satırda. Ayakları yere tam basar.
- **İş başında:** İşaret taşını yerine oturtur. Tokmak omuzda, öbür eli taşın başında.
- **Beklerken:** Başını eğip dinler, sakal çakılları bir piksel oynar.
- **Konuşurken:** Yumruğunu avucuna oturtur, “Oturmuş”.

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
| is | Y | 4 | 280 / 160 / 160 / 320 | Tokmak kalkar → Tokmak iner → Taş bir piksel iner, toz → Avucuyla taşı yoklar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Mira’nın sığınağı (08-17): Sığınağın kapısına yakın yatakta uyur | otur_uyku | O | 590,434 (oda 590,362) | evet | yok | Sağ yatak; Aralık kapı |
| 6–13 | Meydan ve yöre dışı: Patikada devrilen işaret taşlarını diker | is | Y | 196,606 | hayır | Yol işaret taşı | Dağ patikası; Yöre zemin şeridi: çakıllı dağ patikası |
| 13–17 | Bekçinin kulübesi (05-12): Bekçi kulübesinde yolcu defterini Haldor’a okur | otur_idle | O | 92,428 (oda 92,356) | hayır | Yolcu defteri | Duvar sırası |
| 17–24 | Mira’nın sığınağı (08-17): Sobayı yakar, ikinci tabağı da koyar | ayakta_idle | O | 420,572 (oda 420,500) | hayır | yok | Küçük soba ve iki tabak; Aralık kapı |
| 08-17 ya da 05-12 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 196,606 | hayır | Yol işaret taşı | Dağ patikası; Yöre zemin şeridi: çakıllı dağ patikası |

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 476,470.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93701 ve 93702, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Borga, a dwarf road mason man who looks 56, barrel shaped body, thick nose, light brown beard streaked with grey in two heavy braids each tied with a round pebble, frost on the eyebrows, a small scar splitting the left eyebrow, brown coat with sheepskin collar, grey blue knitted cap, leather gaiters, hobnailed boots, mason mallet and a small level on the belt, a traveller ledger hanging on a cord at the chest. Left: standing solidly with both thumbs in his belt, feet planted. Middle: sitting on a plain small wooden block, an open ledger on his knees, one finger following a line. Right: setting a waist high waymarker stone, mallet raised in one hand, the other palm on top of the stone. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, warrior, battle axe, helmet with horns, armor, red beard, child, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93711 ve 93712, başlangıç resmi `kaynak/npc-frost-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Borga, a dwarf road mason man who looks 56, barrel shaped body, thick nose, light brown beard streaked with grey in two heavy braids each tied with a round pebble, frost on the eyebrows, a small scar splitting the left eyebrow, brown coat with sheepskin collar, grey blue knitted cap, leather gaiters, hobnailed boots, mason mallet and a small level on the belt, a traveller ledger hanging on a cord at the chest, standing solidly with both thumbs in his belt, feet planted, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, warrior, battle axe, helmet with horns, armor, red beard, child, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93721 ve 93722, başlangıç resmi `kaynak/npc-frost-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Borga, a dwarf road mason man who looks 56, barrel shaped body, thick nose, light brown beard streaked with grey in two heavy braids each tied with a round pebble, frost on the eyebrows, a small scar splitting the left eyebrow, brown coat with sheepskin collar, grey blue knitted cap, leather gaiters, hobnailed boots, mason mallet and a small level on the belt, a traveller ledger hanging on a cord at the chest, sitting on a plain small wooden block, an open ledger on his knees, one finger following a line, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, warrior, battle axe, helmet with horns, armor, red beard, child, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93731 ve 93732, başlangıç resmi `kaynak/npc-frost-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Borga, a dwarf road mason man who looks 56, barrel shaped body, thick nose, light brown beard streaked with grey in two heavy braids each tied with a round pebble, frost on the eyebrows, a small scar splitting the left eyebrow, brown coat with sheepskin collar, grey blue knitted cap, leather gaiters, hobnailed boots, mason mallet and a small level on the belt, a traveller ledger hanging on a cord at the chest, setting a waist high waymarker stone, mallet raised in one hand, the other palm on top of the stone, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, warrior, battle axe, helmet with horns, armor, red beard, child, two people, crowd, character sheet, duplicate figure
```
