# Toran Bakırsap

`windmill-yerli` · Yelhisar · ejderdoğan erkek · Nalbant · 52 yaşında

## Kim

Çırağı Drazek’in son çivisinin eğri girdiğini gördü ve söylemedi. At on iki gündür dönmedi.

- **Kişilik:** İnsanla da at sakinleştirir gibi konuşur. Ağır, yumuşak, elini önce gösterir.
- **Ekonomik durum:** Kışlanın işi düzenli, geçimi iyi. Önlüğünü değiştirmeye kıyamadığı için iki yamalı.
- **Yaşın dayanağı:** Dayısı köprüde ölen üç yüz muhafızdan, ustalığı bir çırak yetiştirecek kadar eski. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Ejderdoğan. Bakır pullu, geniş gövdeli, geriye yatık iki kısa boynuz, küt burun, kehribar göz, kalın kuyruk. Kanadı yok. Ellerinde yanık izleri.
- **Kıyafet:** Kalın deri nalbant önlüğü, iki ayrı renk yama, kolsuz kaba keten üst, koyu kısa pantolon. Pençeli ayak çıplak.
- **Aksesuar:** Kemer halkasında nal çivileri, kısa saplı çekiç, sağ boynuzda ince deri kordon.
- **Boy:** insan erkeğin 1.04 katı. Y sınıfında 133, O sınıfında 108 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Pul | `#B8653A` |
| Karın pulu | `#D99A63` |
| Boynuz | `#C9B28A` |
| Önlük | `#6A3F25` |
| Yama 1 | `#3F5470` |
| Yama 2 | `#8A7A4C` |
| Çelik | `#8E949B` |

**Her pozda aynı kalacaklar:** bakır pul ve açık karın, mavi ve haki iki yama, geriye yatık kısa boynuz, kemerde nal çivileri.

**Ayna:** Boynuz kordonu yön belirtir ama hikâyede geçmez, aynalanabilir.

**Eldeki görsel:** runtime-v1/dragonborn/male kızıl. Oran ve baş yapısı örnek, renk bakıra döner.

## Pozlar

- **Ayakta:** Eller açık ve aşağıda, avuç içi görünür. Kuyruk arkada yere değer.
- **Oturarak:** Geniş oturur, önlük iki dizin arasında sarkar, kuyruk sol yana kıvrılır.
- **İş başında:** Örste nal çivisi döver. Çekiç omuz hizasında, öbür elinde kıskaç.
- **Beklerken:** Kuyruğunun ucu bir kez oynar, bir kulak çivisi gibi başını çevirir.
- **Konuşurken:** Avucunu yavaşça aşağı bastırır, “Dur hele” der gibi.

## Kareler

Toplam 22 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Çekiç kalkar → Çekiç iner → Örse değer, iki piksellik kıvılcım → Kıskaç çiviyi çevirir |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Değirmen hanında, ahıra bakan yatakta uyur | otur_uyku | Y | 470,574, kesim y 600 | hayır | Ön masa, InnArt çizimi; Maşrapa | yok |
| 6–12 | Demirci: Ocağı yakar, çivileri boya göre dizer | is | Y | 440,566 | evet | Örs ve kütük | Demir ocağı; Kılıç tezgâhı |
| 12–18 | Pazar: Ova pazarında at ayağına bakar | ayakta_idle | Y | 330,604 | hayır | yok | Sakin iş atı |
| 18–24 | Demirci: Alçak kapının önünde oturup toynak sesi bekler | otur_idle | Y | 600,528 | evet | yok | Alçak ahşap tabure; Alçak kapı |

- `han`: Kuyruk sola kıvrılır, ön masa ucunu örter.
- `ocak`: Örs figürün solunda ve biraz önünde. Çekiç yayı örsün üstüne iner.
- `pazar`: At aynı katmanda, figürün sağında ve bir adım arkada.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92601 ve 92602, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Toran, a 52 year old dragonborn farrier man, broad and heavy, reptilian dragon head with blunt snout, copper brown scales with a lighter sandy throat and belly, two short horns swept backwards, amber eyes, thick tail, clawed bare feet, thick leather farrier apron with one blue patch and one khaki patch, sleeveless rough linen shirt, dark knee length trousers, horseshoe nails on a belt ring, short handled hammer. Left: standing with open palms low and visible as if calming a horse, tail resting behind him on the ground. Middle: sitting broadly on a plain small wooden block, apron hanging between the knees, forearms on the thighs, tail curled to one side. Right: hammering a small horseshoe nail, hammer raised to shoulder height in one hand and iron tongs in the other. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, bright red scales, warrior, cape, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92611 ve 92612, başlangıç resmi `kaynak/npc-windmill-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Toran, a 52 year old dragonborn farrier man, broad and heavy, reptilian dragon head with blunt snout, copper brown scales with a lighter sandy throat and belly, two short horns swept backwards, amber eyes, thick tail, clawed bare feet, thick leather farrier apron with one blue patch and one khaki patch, sleeveless rough linen shirt, dark knee length trousers, horseshoe nails on a belt ring, short handled hammer, standing with open palms low and visible as if calming a horse, tail resting behind him on the ground, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, bright red scales, warrior, cape, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92621 ve 92622, başlangıç resmi `kaynak/npc-windmill-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Toran, a 52 year old dragonborn farrier man, broad and heavy, reptilian dragon head with blunt snout, copper brown scales with a lighter sandy throat and belly, two short horns swept backwards, amber eyes, thick tail, clawed bare feet, thick leather farrier apron with one blue patch and one khaki patch, sleeveless rough linen shirt, dark knee length trousers, horseshoe nails on a belt ring, short handled hammer, sitting broadly on a plain small wooden block, apron hanging between the knees, forearms on the thighs, tail curled to one side, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, bright red scales, warrior, cape, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92631 ve 92632, başlangıç resmi `kaynak/npc-windmill-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Toran, a 52 year old dragonborn farrier man, broad and heavy, reptilian dragon head with blunt snout, copper brown scales with a lighter sandy throat and belly, two short horns swept backwards, amber eyes, thick tail, clawed bare feet, thick leather farrier apron with one blue patch and one khaki patch, sleeveless rough linen shirt, dark knee length trousers, horseshoe nails on a belt ring, short handled hammer, hammering a small horseshoe nail, hammer raised to shoulder height in one hand and iron tongs in the other, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, wings, human face, human hair, beard, fire breath, bright red scales, warrior, cape, two people, crowd, character sheet, duplicate figure
```
