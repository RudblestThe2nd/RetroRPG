# Nell Reed

`weir-yerli` · Saz Bentleri · insan kadın · Yılan balığı sepetçisi · 61 yaşında

## Kim

Korkuluğa vuranın su samuru olduğunu biliyor. Çocuklar suya inmesin diye korkunç hikâyeyi büyütüyor.

- **Kişilik:** Korkunç şeyi yemek tarifi gibi anlatır. Gülünce ağzını eliyle kapatır.
- **Ekonomik durum:** Sepet ve yılan balığıyla geçinir, kirasını ördeğin yumurtası bile öder. Kıyafeti sudan solmuş.
- **Yaşın dayanağı:** Köy çocuklarının hikâye ninesi gibi konuşuyor, Milo’yu küçük bir çocuk olarak anlatıyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Ufak yapılı, küçük ayaklı. Yanık ten, düz burun, gülünce kapanan göz, ağarmış kızıl saç iki yana ayrılıp ensede örgülü. Parmaklarında saz kesikleri.
- **Kıyafet:** Yağlı keten önlük, soluk çivit mavisi elbise, saz örgü omuzluk, küçük tahta altlı pabuç.
- **Aksesuar:** Sırtında dar ağızlı yılan balığı sepeti, kemerinde saz bıçağı ve düğümlü ip, başında geniş saz şapka, ensede asılı.
- **Boy:** insan erkeğin 0.88 katı. Y sınıfında 113, O sınıfında 92 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#C97A52` |
| Saç | `#A7735A` |
| Elbise | `#4B6078` |
| Önlük | `#A99B78` |
| Saz | `#B59A4E` |
| Islak saz | `#6F7440` |
| Pabuç | `#5A3F2C` |

**Her pozda aynı kalacaklar:** dar ağızlı balık sepeti, saz omuzluk, iki yana ayrılmış ağarmış kızıl saç, küçük tahta pabuç.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** Hazır karşılığı yok.

## Pozlar

- **Ayakta:** Sepeti kalçasında, bir eli korkulukta gibi önde.
- **Oturarak:** Dizleri bitişik, yarım sepet kucağında.
- **İş başında:** Oturarak sepet örer. İki elinin arasında saz bükülür, sepet dizinde döner.
- **Beklerken:** İki kez tıklar gibi parmağını oynatır, kulağını kıyıya verir.
- **Konuşurken:** Eli ağzını kapatır. Dördüncü konuşma karesinde ağız görünmez, göz güler.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Gülüş |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Gülüş |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Saz sepet kenarında → Saz öne bükülür → Çekip sıkar → Sepet çeyrek tur döner |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Bent kontrol kulübesi (04-03): Bent kulübesinin üst ranzasında uyur | otur_uyku | Y | 500,512 (oda 500,440) | hayır | yok | Alçak ahşap tabure; Kontrol kürsüsü |
| 6–12 | Bent iskelesi: Sepetleri çeker, balıkları kovaya sayar | ayakta_idle | Y | 196,606 | hayır | Yılan balığı sepeti ve kova | Bent iskelesi; Yöre zemin şeridi: kırmızımsı toprak ve saz |
| 12–18 | Meydan ve yöre dışı: Kıyıda saz döver, yeni sepet örer | is | Y | 566,540 | evet | Saz demetleri | Alçak ahşap tabure; Kıyı sazları; Yöre zemin şeridi: kırmızımsı toprak ve saz |
| 18–24 | Bent kontrol kulübesi (04-03): Kulübe önünde çorba kaynatır, korkulukta ses bekler | ayakta_idle | Y | 470,562 (oda 470,490) | hayır | Çorba kazanı | Kontrol kürsüsü; Duvar kandili |
| 04-03 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 566,540 | evet | Saz demetleri | Alçak ahşap tabure; Kıyı sazları; Yöre zemin şeridi: kırmızımsı toprak ve saz |

Yerleşim haritasında piyonun ayak noktası: Bent iskelesi 640,612, Meydan ve yöre dışı 218,452.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93901 ve 93902, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Gulsum, a 61 year old human eel basket weaver woman, small build with small feet, tanned skin, laughing narrow eyes, faded red hair turning grey parted in the middle and braided at the nape, faded indigo dress, oiled linen apron, woven reed shoulder cape, small wooden soled shoes, narrow necked eel basket on her back, reed knife and knotted rope on the belt, wide reed hat hanging behind the neck. Left: standing with a narrow necked wicker eel basket on her hip, the other hand slightly forward as if resting on a railing. Middle: sitting on a plain small wooden block, knees together, hands resting on a half woven basket in her lap. Right: sitting and weaving a half finished wicker eel basket on her lap, bending a long reed with both hands. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, witch, monster, snake, wet clothes, big boots, fishing rod, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93911 ve 93912, başlangıç resmi `kaynak/npc-weir-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Gulsum, a 61 year old human eel basket weaver woman, small build with small feet, tanned skin, laughing narrow eyes, faded red hair turning grey parted in the middle and braided at the nape, faded indigo dress, oiled linen apron, woven reed shoulder cape, small wooden soled shoes, narrow necked eel basket on her back, reed knife and knotted rope on the belt, wide reed hat hanging behind the neck, standing with a narrow necked wicker eel basket on her hip, the other hand slightly forward as if resting on a railing, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, witch, monster, snake, wet clothes, big boots, fishing rod, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93921 ve 93922, başlangıç resmi `kaynak/npc-weir-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Gulsum, a 61 year old human eel basket weaver woman, small build with small feet, tanned skin, laughing narrow eyes, faded red hair turning grey parted in the middle and braided at the nape, faded indigo dress, oiled linen apron, woven reed shoulder cape, small wooden soled shoes, narrow necked eel basket on her back, reed knife and knotted rope on the belt, wide reed hat hanging behind the neck, sitting on a plain small wooden block, knees together, hands resting on a half woven basket in her lap, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, witch, monster, snake, wet clothes, big boots, fishing rod, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93931 ve 93932, başlangıç resmi `kaynak/npc-weir-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Gulsum, a 61 year old human eel basket weaver woman, small build with small feet, tanned skin, laughing narrow eyes, faded red hair turning grey parted in the middle and braided at the nape, faded indigo dress, oiled linen apron, woven reed shoulder cape, small wooden soled shoes, narrow necked eel basket on her back, reed knife and knotted rope on the belt, wide reed hat hanging behind the neck, sitting and weaving a half finished wicker eel basket on her lap, bending a long reed with both hands, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, witch, monster, snake, wet clothes, big boots, fishing rod, two people, crowd, character sheet, duplicate figure
```
