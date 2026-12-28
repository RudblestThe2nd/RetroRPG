# Neyra

`coral-yerli` · Mercan Köprüleri · drow kadın · Dalgıç · yaş: yaklaşık 120, görünüşü 27

## Kim

Bir hatırasını taşa verdi, hangisi olduğunu bilmiyor. Taşın üstünde kendi yazısı var.

- **Kişilik:** Uzun susar, sonra her şeyi tek nefeste söyler. Mizahı ani, bakışı uzaklara kayar.
- **Ekonomik durum:** Çıkardığı parça başına kazanır. Aletine para verir, kıyafeti eski yelken bezinden.
- **Yaşın dayanağı:** Ilvane’nin yeğeni, dalgıçlıkta kendi düzenini kuracak kadar eski. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Drow. Mavimsi mor ten, geniş göğüs kafesi, yüzücü omuzları, çene hizasında ıslak beyaz saç, uzun sivri kulak, gri göz. Ellerinde ip yanığı. Teyzesiyle aynı burun.
- **Kıyafet:** Boynu kapalı, dizde biten koyu yeşil dalış tulumu, üstüne yelken bezi kısa ceket, çıplak ayak.
- **Aksesuar:** Belinde düğümlü dalış ipi, taş ağırlık, boynunda deri kesede avuç içi kadar gri taş.
- **Boy:** insan erkeğin 0.95 katı. Y sınıfında 122, O sınıfında 99 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#7C78A0` |
| Saç | `#DCE4EC` |
| Tulum | `#23494A` |
| Yelken bezi | `#C9B48C` |
| İp | `#B08A52` |
| Mercan | `#D9604A` |
| Hatıra taşı | `#7F8794` |

**Her pozda aynı kalacaklar:** çene hizasında ıslak beyaz saç, boyunda deri kesede taş, düğümlü ip ve taş ağırlık, koyu yeşil kapalı tulum.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** Hazır karşılığı yok. Burun ve kulak Ilvane’nin föyünden türetilir.

## Pozlar

- **Ayakta:** İp kangalı elinde, ağırlığı topuğunda, saçından su damlar.
- **Oturarak:** Dizlerini kendine çeker, kesesini avucunda tutar.
- **İş başında:** Dalmadan önce ipe düğüm atar. İki eli göğüs hizasında, ucu dişinde değil elinde.
- **Beklerken:** Yanaklarını şişirip nefes tutar, yavaş bırakır.
- **Konuşurken:** Önce kapalı ağızla iki kare bekler, sonra ağız kareleri hızla döner.

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 360 / 80 / 80 / 120 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| ayakta_talk | O | 4 | 360 / 80 / 80 / 120 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 360 / 80 / 80 / 120 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | İp iki elde → Halka oluşur → Uç halkadan geçer → Çekip sıkar, taş ağırlık sallanır |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Yerel ev: Dalgıçlar evinde, ipinin sarılı olduğu ranzada uyur | otur_uyku | Y | 590,540 | evet | yok | Alçak sedir; Dalgıçlar evi; Yöre zemin şeridi: beyaz iskele taşı |
| 6–12 | Meydan ve yöre dışı: İskele başından dalar, her inişe bir düğüm atar | is | Y | 590,606 | evet | Dalış ipi ve ağırlık | İskele başı; Yöre zemin şeridi: beyaz iskele taşı |
| 12–18 | Yük kayıt bürosu (06-08): Yük kayıt bürosunda çıkardıklarını yazdırır | ayakta_idle | O | 610,564 (oda 610,492) | evet | yok | Gişe masası; Çıkarılmış yük parçaları |
| 18–24 | Yerel ev: Düğümleri sayar, yastığın altındaki taşa bakar | otur_idle | Y | 590,540 | evet | Dalış ipi ve ağırlık | Alçak sedir; Dalgıçlar evi; Yöre zemin şeridi: beyaz iskele taşı |
| 06-08 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 590,606 | evet | Dalış ipi ve ağırlık | İskele başı; Yöre zemin şeridi: beyaz iskele taşı |

Yerleşim haritasında piyonun ayak noktası: Yerel ev 118,452, Meydan ve yöre dışı 252,518.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 94001 ve 94002, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Neyra, a drow salvage diver woman who looks 27, athletic swimmer shoulders, bluish violet skin, chin length wet white hair, long pointed ears, grey eyes, dark green high necked long sleeved diving suit ending at the knee, short sailcloth jacket over it, bare feet, knotted diving rope around the waist with a round stone weight, a small leather pouch on a neck cord. Left: standing with a coil of knotted rope in one hand, calm face, a few water drops falling from the hair. Middle: sitting on a plain small wooden block with knees drawn up, holding the small neck pouch in one palm. Right: tying a knot into a thick diving rope held at chest height with both hands. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, swimsuit, bikini, bare midriff, cleavage, modern diving mask, mermaid, red eyes, weapon, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 94011 ve 94012, başlangıç resmi `kaynak/npc-coral-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Neyra, a drow salvage diver woman who looks 27, athletic swimmer shoulders, bluish violet skin, chin length wet white hair, long pointed ears, grey eyes, dark green high necked long sleeved diving suit ending at the knee, short sailcloth jacket over it, bare feet, knotted diving rope around the waist with a round stone weight, a small leather pouch on a neck cord, standing with a coil of knotted rope in one hand, calm face, a few water drops falling from the hair, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, swimsuit, bikini, bare midriff, cleavage, modern diving mask, mermaid, red eyes, weapon, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 94021 ve 94022, başlangıç resmi `kaynak/npc-coral-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Neyra, a drow salvage diver woman who looks 27, athletic swimmer shoulders, bluish violet skin, chin length wet white hair, long pointed ears, grey eyes, dark green high necked long sleeved diving suit ending at the knee, short sailcloth jacket over it, bare feet, knotted diving rope around the waist with a round stone weight, a small leather pouch on a neck cord, sitting on a plain small wooden block with knees drawn up, holding the small neck pouch in one palm, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, swimsuit, bikini, bare midriff, cleavage, modern diving mask, mermaid, red eyes, weapon, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 94031 ve 94032, başlangıç resmi `kaynak/npc-coral-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Neyra, a drow salvage diver woman who looks 27, athletic swimmer shoulders, bluish violet skin, chin length wet white hair, long pointed ears, grey eyes, dark green high necked long sleeved diving suit ending at the knee, short sailcloth jacket over it, bare feet, knotted diving rope around the waist with a round stone weight, a small leather pouch on a neck cord, tying a knot into a thick diving rope held at chest height with both hands, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, swimsuit, bikini, bare midriff, cleavage, modern diving mask, mermaid, red eyes, weapon, two people, crowd, character sheet, duplicate figure
```
