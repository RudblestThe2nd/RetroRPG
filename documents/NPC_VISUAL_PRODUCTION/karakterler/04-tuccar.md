# Tovin Çeyrek

`tuccar` · Yeşilgeçit · gnom erkek · Pazar tüccarı ve ambarcı · 47 yaşında

## Kim

Babasının terazisi her çuvalda iki avuç eksik gösteriyormuş. Düzeltti ve kimseye söyleyemiyor.

- **Kişilik:** Kendi cümlesini kesirle düzeltir, sıkışınca eşya satmaya başlar. Hareketi çabuk, gülüşü biraz fazla geniş.
- **Ekonomik durum:** Ambarı ve tezgâhı var. İyi giyinir, ama satılacak malı da üstünde taşır.
- **Yaşın dayanağı:** Yedi yaşındaki boy çizgisi han kapısında duruyor, teraziyi babasından otuz yıllık hatayla devraldı. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Gnom. Kısa boy, gövdeye göre büyük baş, uzun sivri kulak, iri burun, alnı açılmış kızıl kıvırcık saç, kısa sakal. Sağ başparmağının ucu vida sıkmaktan kızarık.
- **Kıyafet:** Kırmızı yün yelek, geniş kollu beyaz gömlek, lacivert kısa kaftan, tokalı ayakkabı.
- **Aksesuar:** Burnunda pirinç gözlük, kolunun altında deri defter, kemerinde küçük pirinç ağırlıklar ve ayar anahtarı.
- **Boy:** insan erkeğin 0.64 katı. Y sınıfında 82, O sınıfında 67 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#F48D57` |
| Saç | `#A8481F` |
| Yelek | `#8C2A2B` |
| Gömlek | `#E2D8C0` |
| Kaftan | `#2E3A57` |
| Pirinç | `#C08A35` |
| Defter | `#6E4428` |

**Her pozda aynı kalacaklar:** pirinç gözlük, kırmızı yelek, uzun sivri kulak ve kızıl kıvırcık saç, kemerde pirinç ağırlıklar.

**Ayna:** Kızarık başparmak sağ elde. Aynada tek pikselse bırak, daha büyükse elle taşı.

**Eldeki görsel:** profession-merchant-male insan bedeninde. Kırmızı üst ve defter korunur, beden gnoma döner, pelerin çıkar.

## Pozlar

- **Ayakta:** Defter göğsünde, öbür eli bir malı gösterir gibi açık.
- **Oturarak:** Kat minderin üstünde dik oturur, defteri dizinde. Ayakları havada kalır.
- **İş başında:** Terazi kefesine küçük ağırlık koyar. Yüzü kefeye yakın, gözlüğün üstünden bakar.
- **Beklerken:** Gözlüğünü iter, başparmağına bakar.
- **Konuşurken:** Elini yarıya bölünmüş gibi iki kez indirir.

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
| is | O | 4 | 280 / 160 / 160 / 320 | Ağırlık iki parmağında, kefenin üstünde → Ağırlığı bırakır, kefe iner → Eğilip ibreye bakar → Defterine çentik atar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Kiralık odasında defteriyle uyur | otur_uyku | Y | 442,560, kesim y 600 | hayır | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |
| 6–11 | Tüccar ambarı (07-02): Ambarı açar, terazinin vidasını siler | is | O | 470,496 (oda 470,424) | hayır | yok | Kâtip masası; Ambar terazisi |
| 11–18 | Pazar: Tezgâhta satış yapar, her malı iki kere tartar | is | O | 640,450, kesim y 436 | evet | Sağ tezgâh; Pirinç terazi | Sağ sundurma |
| 18–24 | Han: Vark’a kapı kataloğu gösterir | otur_idle | Y | 442,560, kesim y 600 | hayır | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |
| 0–6 ve 18–24, görev tanığı köşe masasındayken | Han: Aynı etkinlik, başka nokta | otur_idle | Y | 500,560, kesim y 600 | hayır | Ön masa, InnArt çizimi; Meşe kapı numunesi | Kat minder (gnom ve buçukluk için) |
| 6–11, ambar odası henüz kapalıysa oyun meydana alır | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 590,606 | evet | yok | Ambar cephesi; Yöre zemin şeridi: toprak yol ve çim kenarı |

- `pazar`: Boyu yetmediği için tezgâh arkasında görünmeyen bir basamakta durur. Ayak noktası buna göre yukarıdadır. Yüzü fondaki terazinin üstünde kalır.
- `han-tanik`: Köşe masasında görev tanığı varken.
- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 566,600.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#00FF00`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92301 ve 92302, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Tovin, a 47 year old adult gnome merchant man, short stout adult proportions, large head, long pointed ears, big nose, receding curly ginger hair, short ginger beard, small round brass spectacles, red wool vest, white wide sleeved shirt, short navy blue coat, buckled shoes, leather ledger, belt with tiny brass scale weights and a small key wrench. Left: standing with the ledger held against his chest under one arm, the other hand open as if offering goods, eager smile. Middle: sitting upright on a plain tall wooden block, ledger open on his knees, feet not touching the ground. Right: placing a tiny brass weight between two fingers at chest height, bending close to look over his spectacles. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, long cape, wizard hat, garden gnome, white beard, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92311 ve 92312, başlangıç resmi `kaynak/npc-tuccar-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Tovin, a 47 year old adult gnome merchant man, short stout adult proportions, large head, long pointed ears, big nose, receding curly ginger hair, short ginger beard, small round brass spectacles, red wool vest, white wide sleeved shirt, short navy blue coat, buckled shoes, leather ledger, belt with tiny brass scale weights and a small key wrench, standing with the ledger held against his chest under one arm, the other hand open as if offering goods, eager smile, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, long cape, wizard hat, garden gnome, white beard, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92321 ve 92322, başlangıç resmi `kaynak/npc-tuccar-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Tovin, a 47 year old adult gnome merchant man, short stout adult proportions, large head, long pointed ears, big nose, receding curly ginger hair, short ginger beard, small round brass spectacles, red wool vest, white wide sleeved shirt, short navy blue coat, buckled shoes, leather ledger, belt with tiny brass scale weights and a small key wrench, sitting upright on a plain tall wooden block, ledger open on his knees, feet not touching the ground, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, long cape, wizard hat, garden gnome, white beard, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92331 ve 92332, başlangıç resmi `kaynak/npc-tuccar-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Tovin, a 47 year old adult gnome merchant man, short stout adult proportions, large head, long pointed ears, big nose, receding curly ginger hair, short ginger beard, small round brass spectacles, red wool vest, white wide sleeved shirt, short navy blue coat, buckled shoes, leather ledger, belt with tiny brass scale weights and a small key wrench, placing a tiny brass weight between two fingers at chest height, bending close to look over his spectacles, three quarter view facing right, centered with empty margin on all sides, plain flat solid bright green background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, tall human proportions, long cape, wizard hat, garden gnome, white beard, two people, crowd, character sheet, duplicate figure
```
