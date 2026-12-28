# Agnes Ward

`citadel-yerli` · Kızılburç · insan kadın · Kaput dikicisi · 53 yaşında

## Kim

Her kaputun astarına gizli bir cep dikip içine iki akçe ve boş kâğıt koyuyor.

- **Kişilik:** Ağzında iğneyle kısa konuşur, iğneyi çıkarınca susmaz. Gözü karşısındakinin dikişinde.
- **Ekonomik durum:** Kışlaya günde iki kaput. Zengin değil, kumaşın iyisini tanır. Kıyafeti kırpıntıdan ama kusursuz dikilmiş.
- **Yaşın dayanağı:** Askerden dönmüş yetişkin bir oğlu var, gözü dikişten zayıflamış. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Orta boylu, zayıf, dik boyunlu. Uzun burun, kısık göz, koyu kumral saç yemeninin altında, şakakta ağarmış tel. Parmak uçları iğneden sert.
- **Kıyafet:** Gri mavi uzun elbise, üstünde altı ayrı kırpıntıdan dikilmiş renkli kısa yelek, koyu önlük, bilekte iğnelik. Kiremit yemeni.
- **Aksesuar:** Dudak köşesinde iğne ve kısa iplik, boynundan sarkan şerit mezura, kemerde büyük terzi makası.
- **Boy:** insan erkeğin 0.92 katı. Y sınıfında 118, O sınıfında 96 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#D07E55` |
| Saç | `#4A3024` |
| Yemeni | `#A34A32` |
| Elbise | `#53657A` |
| Yelek kırmızı | `#84303A` |
| Yelek hardal | `#B58A3A` |
| Çelik | `#A7ABB0` |

**Her pozda aynı kalacaklar:** altı renkli kırpıntı yelek, kiremit yemeni, boyunda mezura, dudakta iğne.

**Ayna:** Makas kemerde yer değiştirir, kabul edilir.

**Eldeki görsel:** Hazır karşılığı yok.

## Pozlar

- **Ayakta:** Mezurayı iki elinde gergin tutar, karşısındakini ölçer gibi bakar.
- **Oturarak:** Dizinde katlı kaput, ayakları bitişik, başı kumaşa eğik.
- **İş başında:** Oturarak kaput astarı diker. İğneli eli omuz hizasına kadar ipliği çeker.
- **Beklerken:** Dudağındaki iğneyi bir köşeden ötekine geçirir.
- **Konuşurken:** İğneyi ağzından alır, onunla işaret eder. İğne eldeyken ağız tam açılır.

## Kareler

Toplam 35 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | İğne kumaşa girer → İplik omuza kadar çekilir → İplik gerilir, baş eğilir → El dikişi düzler |
| is | O | 4 | 280 / 160 / 160 / 320 | İğne kumaşa girer → İplik omuza kadar çekilir → İplik gerilir, baş eğilir → El dikişi düzler |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Konukevi (08-01): Konukevinin ortak odasında uyur, makası yastığının altındadır | otur_uyku | Y | 214,444 (oda 214,372) | hayır | yok | Sol yatak; Keten perdeler |
| 6–12 | Pazar: Kumaş pazarında ilk arşını vergiye ayırır | ayakta_idle | Y | 560,606 | evet | Kumaş topları | Kumaş tezgâhı |
| 12–18 | Mahalle mutfağı (07-12): Mahalle mutfağının ışıklı köşesinde kaput diker | is | O | 470,424 (oda 470,352) | evet | yok | Uzun sıra; Kaput yığını; Beş kepçe |
| 18–24 | Konukevi (08-01): Avluya bakan yatağında astar sürfiler | is | Y | 214,444 (oda 214,372) | hayır | yok | Sol yatak; Kaput yığını |
| 08-01 ya da 07-12 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 590,606 | evet | yok | İç kale; Yöre zemin şeridi: açık renk kaldırım taşı |

- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 400,378.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92701 ve 92702, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Agnes, a 53 year old human military coat seamstress woman, thin with a straight neck, long nose, narrowed eyes, dark brown hair with grey at the temple under a brick red headscarf, grey blue long dress, short fitted vest sewn from six different coloured cloth scraps, dark apron, pincushion on the wrist, measuring tape around the neck, large tailor scissors on the belt, a sewing needle with short thread held at the corner of her lips. Left: standing and holding the measuring tape stretched between both hands, judging someone's size with her eyes. Middle: sitting on a plain small wooden block with a folded dark red military coat on her lap, feet together. Right: sitting and sewing the lining of a dark red military coat on her lap, needle hand pulling the thread up to shoulder height. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, noble gown, modern sewing machine, loose hair, blood, soldier, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92711 ve 92712, başlangıç resmi `kaynak/npc-citadel-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Agnes, a 53 year old human military coat seamstress woman, thin with a straight neck, long nose, narrowed eyes, dark brown hair with grey at the temple under a brick red headscarf, grey blue long dress, short fitted vest sewn from six different coloured cloth scraps, dark apron, pincushion on the wrist, measuring tape around the neck, large tailor scissors on the belt, a sewing needle with short thread held at the corner of her lips, standing and holding the measuring tape stretched between both hands, judging someone's size with her eyes, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, noble gown, modern sewing machine, loose hair, blood, soldier, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92721 ve 92722, başlangıç resmi `kaynak/npc-citadel-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Agnes, a 53 year old human military coat seamstress woman, thin with a straight neck, long nose, narrowed eyes, dark brown hair with grey at the temple under a brick red headscarf, grey blue long dress, short fitted vest sewn from six different coloured cloth scraps, dark apron, pincushion on the wrist, measuring tape around the neck, large tailor scissors on the belt, a sewing needle with short thread held at the corner of her lips, sitting on a plain small wooden block with a folded dark red military coat on her lap, feet together, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, noble gown, modern sewing machine, loose hair, blood, soldier, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92731 ve 92732, başlangıç resmi `kaynak/npc-citadel-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Agnes, a 53 year old human military coat seamstress woman, thin with a straight neck, long nose, narrowed eyes, dark brown hair with grey at the temple under a brick red headscarf, grey blue long dress, short fitted vest sewn from six different coloured cloth scraps, dark apron, pincushion on the wrist, measuring tape around the neck, large tailor scissors on the belt, a sewing needle with short thread held at the corner of her lips, sitting and sewing the lining of a dark red military coat on her lap, needle hand pulling the thread up to shoulder height, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, young woman, noble gown, modern sewing machine, loose hair, blood, soldier, two people, crowd, character sheet, duplicate figure
```
