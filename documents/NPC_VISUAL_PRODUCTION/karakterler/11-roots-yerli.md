# Liora Köksaran

`roots-yerli` · Kökiskele · elf kadın · Kök köprü ustası · yaş: yaklaşık 340, görünüşü 38

## Kim

Çırağı Rowan’a geceleri gizlice ders veriyor. Övülen düğümü o attı.

- **Kişilik:** Kızdığı kişiye ağaç adı takar. Bitkiden söz ederken hızlanır, insandan söz ederken yavaşlar.
- **Ekonomik durum:** Usta geliri ve saygınlığı var. Suda çalıştığı için gösterişsiz giyinir, aletleri birinci sınıf.
- **Yaşın dayanağı:** Yüz kırk yaşındaki köke çocuk diyor, kırk yıl çıraklık bekledi, Erlin’in ablası. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Uzun ince, buğday ten, uzun sivri kulak, bal rengi uzun saç kök lifleriyle tek kalın örgüde. Elleri çizik, tırnak araları yeşil. Etek ucu hep ıslak.
- **Kıyafet:** Yosun yeşili dar kollu tunik, eteği bele toplanıp kuşağa sokulmuş, altında kahverengi dar pantolon, yumuşak su çizmesi.
- **Aksesuar:** Kemer kılıfında budama makası, omuzda ıslak saz ipi, sol bileğinde kapı düğümü bileklik.
- **Boy:** insan erkeğin 0.98 katı. Y sınıfında 125, O sınıfında 102 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#E4926C` |
| Saç | `#C79A4E` |
| Tunik | `#4C6B3F` |
| Kuşak | `#7A4B6A` |
| Pantolon | `#5B4431` |
| İp | `#A88F58` |
| Makas | `#8C9298` |

**Her pozda aynı kalacaklar:** lif örülü tek kalın bal rengi örgü, bele toplanmış ıslak etek, mor kuşak, budama makası.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** profession-fisher-female elf yüzü ve halat için örnek.

## Pozlar

- **Ayakta:** Bir elinin tersi yanındaki köke ya da korkuluğa değer, başı yana eğik.
- **Oturarak:** Islak halat kangalında oturur, iki eli arasında yarım bir düğüm.
- **İş başında:** Canlı lifi parmaklarıyla tarar, öbür elinde kapalı budama makası.
- **Beklerken:** Bilekliğindeki düğümü çözüp aynı yerden bağlar.
- **Konuşurken:** Elini havada yavaşça büker, dal yönlendirir gibi.

## Kareler

Toplam 39 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| ayakta_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | O | 4 | 280 / 160 / 160 / 320 | Parmaklar lifin başında → Aşağı doğru tarar → Lif ayrılır, makas yaklaşır → Lifi yeni yöne yatırır |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Batıdaki oyma evler (06-02): Oyma evlerin en üstünde uyur | otur_uyku | O | 330,502 (oda 330,430) | hayır | yok | Alçak ahşap tabure; Çekmeceli dolap |
| 6–12 | İlk Kök’ün içi (06-03): İlk Kök’ün bakım rafında lifleri tarar | is | O | 500,512 (oda 500,440) | hayır | Canlı kök lifleri | Bakım rafı; Kehribar doku |
| 12–18 | Pazar: Yüzer çarşıda köprü ipi ve makas bakar | ayakta_idle | Y | 470,604 | evet | yok | Sağ tezgâh; Islak halat kangalı |
| 18–24 | Fenerin altındaki kabartma (06-04): Fenerli iskelede ıslak halat üstünde düğüm gösterir | otur_idle | Y | 590,528 (oda 590,456) | evet | İskele tahtaları ön şeridi | Islak halat kangalı; Kök düğümü |
| 06-02, 06-03 ya da 06-04 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 196,606 | hayır | yok | İlk Kök; Yöre zemin şeridi: ıslak iskele tahtası |

- `is`: Lif demeti elin üstünden geçer, bu yüzden önde.
- `iskele`: Oda yakın plan. Zemin yok, bu yüzden iskele tahtası zorunlu.
- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 290,494.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93001 ve 93002, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Liora, an elf root bridge master woman who looks 38, tall and slender, light tan skin, long pointed ears, honey blonde hair in one thick braid woven with thin root fibres, scratched hands with green stained fingers, moss green long sleeved tunic, the skirt hem wet and tucked up into a plum purple sash, brown fitted trousers under it, soft waterproof boots, pruning shears in a belt sheath, damp reed rope over the shoulder, knotted cord bracelet. Left: standing with her head tilted, one hand held out low as if resting on a living root. Middle: sitting on a plain small wooden block, tying a half finished rope knot between both hands. Right: combing a hanging bundle of thin living root fibres with her fingers at chest height, closed pruning shears in the other hand. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, elf princess, tiara, white gown, bow and arrows, bare legs, glowing magic, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93011 ve 93012, başlangıç resmi `kaynak/npc-roots-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Liora, an elf root bridge master woman who looks 38, tall and slender, light tan skin, long pointed ears, honey blonde hair in one thick braid woven with thin root fibres, scratched hands with green stained fingers, moss green long sleeved tunic, the skirt hem wet and tucked up into a plum purple sash, brown fitted trousers under it, soft waterproof boots, pruning shears in a belt sheath, damp reed rope over the shoulder, knotted cord bracelet, standing with her head tilted, one hand held out low as if resting on a living root, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, elf princess, tiara, white gown, bow and arrows, bare legs, glowing magic, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93021 ve 93022, başlangıç resmi `kaynak/npc-roots-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Liora, an elf root bridge master woman who looks 38, tall and slender, light tan skin, long pointed ears, honey blonde hair in one thick braid woven with thin root fibres, scratched hands with green stained fingers, moss green long sleeved tunic, the skirt hem wet and tucked up into a plum purple sash, brown fitted trousers under it, soft waterproof boots, pruning shears in a belt sheath, damp reed rope over the shoulder, knotted cord bracelet, sitting on a plain small wooden block, tying a half finished rope knot between both hands, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, elf princess, tiara, white gown, bow and arrows, bare legs, glowing magic, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93031 ve 93032, başlangıç resmi `kaynak/npc-roots-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Liora, an elf root bridge master woman who looks 38, tall and slender, light tan skin, long pointed ears, honey blonde hair in one thick braid woven with thin root fibres, scratched hands with green stained fingers, moss green long sleeved tunic, the skirt hem wet and tucked up into a plum purple sash, brown fitted trousers under it, soft waterproof boots, pruning shears in a belt sheath, damp reed rope over the shoulder, knotted cord bracelet, combing a hanging bundle of thin living root fibres with her fingers at chest height, closed pruning shears in the other hand, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, elf princess, tiara, white gown, bow and arrows, bare legs, glowing magic, two people, crowd, character sheet, duplicate figure
```
