# Vashar Sekizyol

`salt-yerli` · Tuz Yolu · tiefling erkek · Tuzcu ve kervan kilercisi · 42 yaşında

## Kim

Kervan için saklanan on ikinci şişeyi kızının doğduğu gece içti. Dokuz yıldır içinde boyalı su var.

- **Kişilik:** Fiyat sorulunca hikâyeden başlar, pazarlıkta karşı tarafı tutar. Eli kolu geniş.
- **Ekonomik durum:** Kervan işiyle geçinir, elindekini misafire harcar. Kumaşı iyi, uçları tuzdan solmuş.
- **Yaşın dayanağı:** Dokuz yaşında bir kızı var, kileri babaannesinden devralmış. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Tiefling. Kiremit kırmızısı ten, kıvrık iki boynuz, sol boynuzun ucunda beyaz tuz lekesi. Kısa düzgün sakal, siyah kıvırcık saç, kuyruk. Kızı Nyra’nın bağladığı mavi iplik boynuzunda.
- **Kıyafet:** Kum rengi uzun gömlek, lacivert kolsuz kaftan, geniş kırmızı kuşak, uçları tuzdan ağarmış.
- **Aksesuar:** Kuşağında küçük tuz terazisi ve kiler anahtarı. Boynuzların arasında ıslak bez.
- **Boy:** insan erkeğin 1.00 katı. Y sınıfında 128, O sınıfında 104 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#CC433A` |
| Boynuz | `#5B3A3E` |
| Saç | `#231A1D` |
| Gömlek | `#D8BE8E` |
| Kaftan | `#2F3E63` |
| Kuşak | `#A5313A` |
| Tuz | `#EFE9DD` |

**Her pozda aynı kalacaklar:** sol boynuzda tuz lekesi ve mavi iplik, kum gömlek ve lacivert kaftan, kırmızı kuşak, kısa siyah sakal.

**Ayna:** Mavi iplik ve tuz lekesi sol boynuzda. Aynada elle taşı.

**Eldeki görsel:** runtime-v1/tiefling/male oran ve boynuz için örnek.

## Pozlar

- **Ayakta:** Bir eli göğsünde, öbürüyle gölgeye davet eder.
- **Oturarak:** Geniş, rahat oturur, bir kolu sırtlıkta, kuyruğu yana iner.
- **İş başında:** Tuz kalıbı tartar. El terazisini göz hizasına kaldırır, öbür eliyle tuz ekler.
- **Beklerken:** Boynuzundaki mavi ipliği düzeltir.
- **Konuşurken:** İki elini genişçe açar, hikâyeyi çizer gibi.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Terazi göğüs hizasında → Göz hizasına kalkar → Tuz eklenir, kefe iner → Kefeyi alıcının yanına yatırır |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Kervan odalarının kapıya en yakınında, kızının yanında uyur | otur_uyku | Y | 470,574, kesim y 600 | hayır | Ön masa, InnArt çizimi; Maşrapa | yok |
| 6–12 | Pazar: Tuz tartar, ilk kâseyi yola döker | is | Y | 470,602 | evet | Tuz kalıpları | Sağ tezgâh |
| 12–17 | Meydan ve yöre dışı: Avluda deve gölgesinde yük sayar | ayakta_idle | Y | 196,606 | hayır | yok | Çökmüş deve; Kervansaray avlusu; Yöre zemin şeridi: pembe avlu taşı |
| 17–24 | Han: Kilerin kapısında geç kalan kervanı bekler | ayakta_idle | Y | 470,606 | hayır | On ikinci şişe | Tezgâh önü tabureleri; Tuz kalıpları |

- `is`: Tuz yolun kenarında, bez üstünde satılır.
- `kiler`: Şişe oyuncuyla Vashar arasında, tek başına durur. Ön masa çizilmez.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 330,446.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 93301 ve 93302, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Vashar, a 42 year old tiefling salt trader man, friendly face, brick red skin, two curled dark horns, the tip of the left horn stained white with salt and tied with a thin blue thread, black curly hair, short neat black beard, thin tail, sand coloured long shirt, sleeveless navy blue caftan with edges bleached by salt, wide red sash, small hand scale and a cellar key on the sash, a folded damp cloth between the horns. Left: standing with one hand on his chest, the other arm open in a welcoming gesture. Middle: sitting wide and relaxed on a plain small wooden block, one hand on his knee, tail hanging to one side. Right: weighing white salt, small hand scale lifted to eye level in one hand, the other hand adding a pinch of salt. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, devil, demon, fire, evil grin, pitchfork, wings, bare chest, armor, weapon, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 93311 ve 93312, başlangıç resmi `kaynak/npc-salt-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Vashar, a 42 year old tiefling salt trader man, friendly face, brick red skin, two curled dark horns, the tip of the left horn stained white with salt and tied with a thin blue thread, black curly hair, short neat black beard, thin tail, sand coloured long shirt, sleeveless navy blue caftan with edges bleached by salt, wide red sash, small hand scale and a cellar key on the sash, a folded damp cloth between the horns, standing with one hand on his chest, the other arm open in a welcoming gesture, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, devil, demon, fire, evil grin, pitchfork, wings, bare chest, armor, weapon, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 93321 ve 93322, başlangıç resmi `kaynak/npc-salt-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Vashar, a 42 year old tiefling salt trader man, friendly face, brick red skin, two curled dark horns, the tip of the left horn stained white with salt and tied with a thin blue thread, black curly hair, short neat black beard, thin tail, sand coloured long shirt, sleeveless navy blue caftan with edges bleached by salt, wide red sash, small hand scale and a cellar key on the sash, a folded damp cloth between the horns, sitting wide and relaxed on a plain small wooden block, one hand on his knee, tail hanging to one side, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, devil, demon, fire, evil grin, pitchfork, wings, bare chest, armor, weapon, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 93331 ve 93332, başlangıç resmi `kaynak/npc-salt-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Vashar, a 42 year old tiefling salt trader man, friendly face, brick red skin, two curled dark horns, the tip of the left horn stained white with salt and tied with a thin blue thread, black curly hair, short neat black beard, thin tail, sand coloured long shirt, sleeveless navy blue caftan with edges bleached by salt, wide red sash, small hand scale and a cellar key on the sash, a folded damp cloth between the horns, weighing white salt, small hand scale lifted to eye level in one hand, the other hand adding a pinch of salt, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, devil, demon, fire, evil grin, pitchfork, wings, bare chest, armor, weapon, two people, crowd, character sheet, duplicate figure
```
