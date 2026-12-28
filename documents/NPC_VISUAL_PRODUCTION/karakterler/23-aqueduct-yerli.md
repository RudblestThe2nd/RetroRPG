# Dorna Suyolu

`aqueduct-yerli` · Kızıl Su Kemeri · cüce kadın · Su yolu yürüyücüsü · yaş: orta yaşlı, görünüşü 49

## Kim

Kaçağın Grimvek’in armudunu suladığını biliyor. Deftere iki yıldır “buhar” yazıyor.

- **Kişilik:** Sözünü tekrar eder, tanığını gösterir. Ses arar, herkesi susturur.
- **Ekonomik durum:** Yöre defterinden küçük maaş alır, katırı Çakıl en değerli malı.
- **Yaşın dayanağı:** Defteri yıllardır tutuyor, kaçağı iki yıldır gizliyor, çocukluğunu eski zaman gibi anlatıyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Cüce. Tıknaz, güçlü baldırlı. Kızıl kahve kısa saç, kulak önünde iki ince örgü, güneşte soyulmuş burun, bir kulağı taşa dayanmaktan kızarık.
- **Kıyafet:** Kiremit rengi kısa tunik, kum rengi güneş şalı, kemerde su geçirmez deri kese, uzun yürüyüş çizmesi.
- **Aksesuar:** Boynunda pirinç dinleme borusu, kemer ipinde adım sayım boncukları, kolunun altında mavi kapaklı defter.
- **Boy:** insan erkeğin 0.77 katı. Y sınıfında 99, O sınıfında 80 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#F5A270` |
| Saç | `#7A3A22` |
| Tunik | `#A84C30` |
| Şal | `#D9BC86` |
| Deri | `#6B4529` |
| Pirinç | `#C3903B` |
| Defter | `#2F6386` |

**Her pozda aynı kalacaklar:** pirinç dinleme borusu, kulak önünde iki ince örgü, kum rengi güneş şalı, mavi kapaklı defter.

**Ayna:** Kızarık kulak sağda. Aynada elle taşı ya da iki kulakta da hafif bırak.

**Eldeki görsel:** runtime-v1/dwarf/female oran için örnek.

## Pozlar

- **Ayakta:** Parmağını dudağına götürür ya da defteri açar, başı yana eğik.
- **Oturarak:** Kapı eşiğinde, çizmeleri uzatılmış, defter kucağında.
- **İş başında:** Kulağını taşa dayayıp dinler. Bir avucu taşta, gözü kapalı.
- **Beklerken:** Boncuklardan birini kaydırır, dudağı sayar.
- **Konuşurken:** Avucunu kaldırıp susturur, sonra parmağıyla aşağıyı gösterir.

## Kareler

Toplam 31 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| ayakta_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Avuç taşa değer → Kulak yaklaşır, göz kapanır → Dinler, başka kıpırtı yok → Göz açılır, parmak kalkar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Yerel ev: Çıkış defterinin durduğu evde uyur | otur_uyku | Y | 560,540 | evet | yok | Taş eşik; Çıkış evi; Yöre zemin şeridi: kum ve kızıl basamak |
| 6–13 | Meydan ve yöre dışı: Kemer boyunca yürür, taşa kulağını dayar | is | Y | 236,606 | hayır | yok | Yol işaret taşı; Kızıl kemer; Yöre zemin şeridi: kum ve kızıl basamak |
| 13–18 | Dağıtım odası (06-13): Dağıtım odasında pirinç başlıkları yoklar | ayakta_idle | O | 590,524 (oda 590,452) | hayır | yok | Pirinç başlık; Taş su yolu |
| 18–24 | Giriş evi: Giriş defterini komşu evle karşılaştırır | ayakta_idle | Y | 196,606 | hayır | İki su defteri | Giriş evi; Yöre zemin şeridi: kum ve kızıl basamak |
| 06-13 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 236,606 | hayır | yok | Yol işaret taşı; Kızıl kemer; Yöre zemin şeridi: kum ve kızıl basamak |

- `is`: Kulağını dayadığı taş yakın planda kemer ayağının parçasıdır, işaret taşı nesnesi kızıl tona boyanır.

Yerleşim haritasında piyonun ayak noktası: Yerel ev 238,624, Meydan ve yöre dışı 500,314, Giriş evi 576,630.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 94201 ve 94202, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Dorna, a dwarf aqueduct inspector woman who looks 49, stocky with strong calves, reddish brown short hair with two thin braids in front of the ears, sunburnt nose, one ear reddened, terracotta short tunic over trousers, sand coloured sun shawl, waterproof leather pouch, long walking boots, brass listening horn on a neck cord, string of counting beads on the belt, blue covered ledger under the arm. Left: standing with her head tilted as if listening, one finger near her lips, ledger under the other arm. Middle: sitting on a plain small wooden block, boots stretched forward, blue ledger on her lap. Right: leaning sideways with one ear and one palm pressed against a plain upright stone block, eyes closed, listening. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, beard, warrior, axe, armor, helmet, child, bare legs, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 94211 ve 94212, başlangıç resmi `kaynak/npc-aqueduct-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Dorna, a dwarf aqueduct inspector woman who looks 49, stocky with strong calves, reddish brown short hair with two thin braids in front of the ears, sunburnt nose, one ear reddened, terracotta short tunic over trousers, sand coloured sun shawl, waterproof leather pouch, long walking boots, brass listening horn on a neck cord, string of counting beads on the belt, blue covered ledger under the arm, standing with her head tilted as if listening, one finger near her lips, ledger under the other arm, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, beard, warrior, axe, armor, helmet, child, bare legs, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 94221 ve 94222, başlangıç resmi `kaynak/npc-aqueduct-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Dorna, a dwarf aqueduct inspector woman who looks 49, stocky with strong calves, reddish brown short hair with two thin braids in front of the ears, sunburnt nose, one ear reddened, terracotta short tunic over trousers, sand coloured sun shawl, waterproof leather pouch, long walking boots, brass listening horn on a neck cord, string of counting beads on the belt, blue covered ledger under the arm, sitting on a plain small wooden block, boots stretched forward, blue ledger on her lap, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, beard, warrior, axe, armor, helmet, child, bare legs, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 94231 ve 94232, başlangıç resmi `kaynak/npc-aqueduct-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Dorna, a dwarf aqueduct inspector woman who looks 49, stocky with strong calves, reddish brown short hair with two thin braids in front of the ears, sunburnt nose, one ear reddened, terracotta short tunic over trousers, sand coloured sun shawl, waterproof leather pouch, long walking boots, brass listening horn on a neck cord, string of counting beads on the belt, blue covered ledger under the arm, leaning sideways with one ear and one palm pressed against a plain upright stone block, eyes closed, listening, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, beard, warrior, axe, armor, helmet, child, bare legs, two people, crowd, character sheet, duplicate figure
```
