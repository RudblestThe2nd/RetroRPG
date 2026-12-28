# Zorka Taşomuz

`slate-yerli` · Arduvaz · yarı ork kadın · Vagon frencisi ve mektupçu · 36 yaşında

## Kim

Madencilerin mektuplarındaki kötü haberleri eve okurken çıkarıyor.

- **Kişilik:** Kısa cümle kurar, fren çeker gibi durur. Okurken sesi incelir, duruşu yumuşar.
- **Ekonomik durum:** Maden ücreti düzenli ama düşük. İş kıyafeti tek, mektup kâğıdına para harcar.
- **Yaşın dayanağı:** Vark’ın teyzesinin kızı, fren hattında usta, yıllardır mektup okuyup yazıyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Yarı ork. Geniş omuz, yeşil ten, iki kısa alt diş, siyah saç yüksek atkuyruğunda, yanakta taş tozu. Vark’la aynı kaş ve çene.
- **Kıyafet:** Kömür grisi kalın gömlek, sırtta çapraz deri askı, sağ omuzda deri omuzluk, kalın eldivenler kemerde, demir burunlu çizme.
- **Aksesuar:** Göğüste kapaklı deri mektup çantası, alında küçük madenci feneri, kulakta kısa kurşun.
- **Boy:** insan erkeğin 0.99 katı. Y sınıfında 127, O sınıfında 103 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#B49E67` |
| Saç | `#262024` |
| Gömlek | `#44474F` |
| Deri | `#70482B` |
| Fener | `#E0A33A` |
| Kâğıt | `#D9C595` |
| Taş tozu | `#8B8F98` |

**Her pozda aynı kalacaklar:** göğüste kapaklı mektup çantası, sağ omuzda deri omuzluk, alında küçük fener, yüksek siyah atkuyruğu.

**Ayna:** Omuzluk yer değiştirir. Aynalı karede sağ omza geri çiz.

**Eldeki görsel:** profession-blacksmith-female yarı ork gövdesi için örnek.

## Pozlar

- **Ayakta:** Bir eli çantanın kapağında, omuzları karşısındakine dönük, ayakları sabit.
- **Oturarak:** Bir dizini yükseltip üstüne mektup tahtası koyar, dili dişinin arasında yazar.
- **İş başında:** Vagon fren kolunu çeker. Gövde geriye, iki eli kolda, ayağı takozda.
- **Beklerken:** Kurşunu kulağından alır, geri koyar.
- **Konuşurken:** Avucunu düz tutup durdurur, “Tamam. Dur.”

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Eller kolda, kol dik → Gövde geriye yaslanır → Kol iner, ayakta iki piksellik toz → Kolu bırakmadan başını çevirir |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | İki ailenin evi (06-16): İki ailenin evinde, elf komşularıyla ortak odada uyur | otur_uyku | Y | 300,542 (oda 300,470) | hayır | yok | Eşik basamağı; Bahçe yolu |
| 6–13 | Meydan ve yöre dışı: Vagon hattında fren kolunun başında durur | is | Y | 560,606 | evet | Vagon fren kolu | Vagonlar; Yöre zemin şeridi: mavi gri taş döşeme |
| 13–18 | Dokuz Klan salonu (03-10): Dokuz Klan salonunun taş sırasında mektup yazar | otur_idle | O | 640,470 (oda 640,398) | evet | Mektup ve yazı tahtası | Sağ klan sıraları |
| 18–24 | İki ailenin evi (06-16): Kapının iç yüzünde çocukların boyunu ölçer, mektup okur | ayakta_idle | Y | 606,560 (oda 606,488) | evet | yok | Kapı kanadı; Sağ kanat |
| 06-16 ya da 03-10 kapalıyken (mevcut meydan noktası) | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 560,606 | evet | Vagon fren kolu | Vagonlar; Yöre zemin şeridi: mavi gri taş döşeme |

- `boy`: Bir eli kapı kanadındaki çizgide. Çizgiler ayrı küçük katman.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 262,444.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93401 ve 93402, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Zorka, a 36 year old half-orc mine cart brake operator woman, broad shoulders, olive green skin, two short lower tusks, thick brows, black hair in a high ponytail, stone dust on the cheek, thick charcoal grey work shirt with closed collar, crossed leather straps, leather shoulder guard on the right shoulder, work gloves tucked in the belt, iron toed boots, flapped leather letter satchel on the chest, small brass miner lamp on a headband, short pencil behind the ear. Left: standing firmly with one hand on the flap of her letter satchel. Middle: sitting on a plain small wooden block, one knee raised with a small writing board on it, writing a letter with a pencil. Right: pulling a long iron brake lever with both hands, body leaning back, one boot braced. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, bare arms, tank top, pickaxe, warrior, axe, angry face, long tusks, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93411 ve 93412, başlangıç resmi `kaynak/npc-slate-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Zorka, a 36 year old half-orc mine cart brake operator woman, broad shoulders, olive green skin, two short lower tusks, thick brows, black hair in a high ponytail, stone dust on the cheek, thick charcoal grey work shirt with closed collar, crossed leather straps, leather shoulder guard on the right shoulder, work gloves tucked in the belt, iron toed boots, flapped leather letter satchel on the chest, small brass miner lamp on a headband, short pencil behind the ear, standing firmly with one hand on the flap of her letter satchel, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, bare arms, tank top, pickaxe, warrior, axe, angry face, long tusks, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93421 ve 93422, başlangıç resmi `kaynak/npc-slate-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Zorka, a 36 year old half-orc mine cart brake operator woman, broad shoulders, olive green skin, two short lower tusks, thick brows, black hair in a high ponytail, stone dust on the cheek, thick charcoal grey work shirt with closed collar, crossed leather straps, leather shoulder guard on the right shoulder, work gloves tucked in the belt, iron toed boots, flapped leather letter satchel on the chest, small brass miner lamp on a headband, short pencil behind the ear, sitting on a plain small wooden block, one knee raised with a small writing board on it, writing a letter with a pencil, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, bare arms, tank top, pickaxe, warrior, axe, angry face, long tusks, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93431 ve 93432, başlangıç resmi `kaynak/npc-slate-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Zorka, a 36 year old half-orc mine cart brake operator woman, broad shoulders, olive green skin, two short lower tusks, thick brows, black hair in a high ponytail, stone dust on the cheek, thick charcoal grey work shirt with closed collar, crossed leather straps, leather shoulder guard on the right shoulder, work gloves tucked in the belt, iron toed boots, flapped leather letter satchel on the chest, small brass miner lamp on a headband, short pencil behind the ear, pulling a long iron brake lever with both hands, body leaning back, one boot braced, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, bare arms, tank top, pickaxe, warrior, axe, angry face, long tusks, two people, crowd, character sheet, duplicate figure
```
