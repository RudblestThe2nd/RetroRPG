# Cora Vael

`port-yerli` · Altın Liman · yarı elf kadın · Kayık izni kâtibi · yaş: 58, görünüşü 48

## Kim

Babasının kayık iznini üç kere kendisi geri çevirdi. Onu da denizde kaybetmekten korkuyor.

- **Kişilik:** Resmî ve düzenli, maddelerle konuşur. Duygulanınca numaraları karışır.
- **Ekonomik durum:** Düzenli maaşlı kâtip. Kıyafeti ucuz kumaştan, ütülü ve eksiksiz.
- **Yaşın dayanağı:** 190 yaşındaki elf babasından yaşlı görünüyor, insan annesini geçen kış kaybetti. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Yarı elf. Hafif sivri kulak, uzunca yüz, göz kenarında çizgiler, tek beyaz tutamlı koyu kahve saç, ensede sıkı topuz. Sağ parmaklarında mürekkep.
- **Kıyafet:** Yüksek yakalı deniz mavisi kâtip ceketi, beyaz yaka, koyu uzun etek, cilalı alçak ayakkabı.
- **Aksesuar:** Yakasında pirinç çivi iğne, ip boyunluklu yuvarlak damga, kolunda siyah kâtip kolluğu.
- **Boy:** insan erkeğin 0.94 katı. Y sınıfında 120, O sınıfında 98 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#F5B18D` |
| Saç | `#4A2F25` |
| Beyaz tutam | `#D9D4CC` |
| Ceket | `#24506B` |
| Yaka | `#E6DFCF` |
| Etek | `#2C2A33` |
| Pirinç | `#C79238` |

**Her pozda aynı kalacaklar:** yakada pirinç çivi, tek beyaz tutam, deniz mavisi yüksek yakalı ceket, boyunda yuvarlak damga.

**Ayna:** Beyaz tutam sol şakakta. Aynada elle geri taşı ya da yalnız sağa dönük kullan.

**Eldeki görsel:** Hazır karşılığı yok.

## Pozlar

- **Ayakta:** Defteri iki koluyla göğsüne bastırır, damga ipinde sallanır.
- **Oturarak:** Sırtı dik, elleri üst üste, önünde tavla ya da kâğıt varmış gibi bakışı aşağıda.
- **İş başında:** Kâğıda damga basar. Bir eli kâğıdı düzler, damgalı el iner.
- **Beklerken:** Pirinç çiviyi düzeltir, damgayı çevirir.
- **Konuşurken:** Parmağıyla havada madde sayar, üçüncüde durur.

## Kareler

Toplam 22 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Damga mürekkepte → Damga kâğıdın üstünde → Basar, omuz iner → Kaldırır, kâğıda üfler |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Yelken hanında babasıyla kiraladıkları odada uyur | otur_uyku | O | 258,522, kesim y 540 | hayır | Köşe masası; Maşrapa | Pencere ve perde; Duvar sırası |
| 6–12 | Pazar: Rıhtım pazarındaki gişede izin yazar | is | Y | 470,602 | evet | Ayaklı gişe masası | Sağ tezgâh |
| 12–18 | Tapınak: Kılavuz tapınağında dönmeyen gemilerin listesini düzeltir | ayakta_idle | Y | 500,600 | evet | Okuma kürsüsü | Sunak ve mumlar |
| 18–24 | Han: Babasıyla tavla oynar, denizden söz açtırmaz | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Tavla tahtası | Pencere ve perde; Duvar sırası |

- `is`: Gişe yolun kenarında ayaklı bir masa. Dükkân tezgâhındaki terazi böylece yüzü kapatmaz.
- `tavla`: Karşı oturak boş kalır. Babası Sairen ayrı bir karakter olarak çizilmez.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93201 ve 93202, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Cora, a half-elf harbour clerk woman who looks 48, upright posture, slightly pointed ears, long face with fine lines around the eyes, dark brown hair in a tight low bun with a single white streak at the left temple, high collared sea blue clerk jacket, white collar, dark long skirt, polished low shoes, black sleeve guards, a brass nail worn as a collar pin, a round wooden stamp on a neck cord, ink stained fingers. Left: standing straight and hugging a ledger to her chest with both arms. Middle: sitting very upright on a plain small wooden block, hands folded on top of each other on her knees. Right: pressing a round wooden stamp down onto a sheet of paper on a small board held at waist height. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young girl, sailor, pirate, glasses, modern office, loose hair, fancy ball gown, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93211 ve 93212, başlangıç resmi `kaynak/npc-port-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Cora, a half-elf harbour clerk woman who looks 48, upright posture, slightly pointed ears, long face with fine lines around the eyes, dark brown hair in a tight low bun with a single white streak at the left temple, high collared sea blue clerk jacket, white collar, dark long skirt, polished low shoes, black sleeve guards, a brass nail worn as a collar pin, a round wooden stamp on a neck cord, ink stained fingers, standing straight and hugging a ledger to her chest with both arms, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young girl, sailor, pirate, glasses, modern office, loose hair, fancy ball gown, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93221 ve 93222, başlangıç resmi `kaynak/npc-port-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Cora, a half-elf harbour clerk woman who looks 48, upright posture, slightly pointed ears, long face with fine lines around the eyes, dark brown hair in a tight low bun with a single white streak at the left temple, high collared sea blue clerk jacket, white collar, dark long skirt, polished low shoes, black sleeve guards, a brass nail worn as a collar pin, a round wooden stamp on a neck cord, ink stained fingers, sitting very upright on a plain small wooden block, hands folded on top of each other on her knees, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young girl, sailor, pirate, glasses, modern office, loose hair, fancy ball gown, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93231 ve 93232, başlangıç resmi `kaynak/npc-port-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Cora, a half-elf harbour clerk woman who looks 48, upright posture, slightly pointed ears, long face with fine lines around the eyes, dark brown hair in a tight low bun with a single white streak at the left temple, high collared sea blue clerk jacket, white collar, dark long skirt, polished low shoes, black sleeve guards, a brass nail worn as a collar pin, a round wooden stamp on a neck cord, ink stained fingers, pressing a round wooden stamp down onto a sheet of paper on a small board held at waist height, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young girl, sailor, pirate, glasses, modern office, loose hair, fancy ball gown, two people, crowd, character sheet, duplicate figure
```
