# Tilda Karaharman

`ciftci` · Yeşilgeçit · buçukluk kadın · Ortakçı çiftçi · 34 yaşında

## Kim

Dokuz kişilik hasat ekibinin bir eksiğini arıyor. Öğütme sırasında adını Marta’nın üstüne yazmış.

- **Kişilik:** Çabuk konuşan, avuçla sayan, pazarlıkçı. Suçlu hissedince gözünü kaçırıp ters davranır.
- **Ekonomik durum:** Ortakçı, toprağı kendinin değil. Kıyafeti yamalı ama çalışmaya uygun, kemeri yeni.
- **Yaşın dayanağı:** Sekiz kişilik ekip kuruyor, ağabeyinin yanındaki çocukluğunu geride kalmış bir dönem gibi anlatıyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Buçukluk. Kısa, kemikli değil kaslı. Güneş yanığı yüz, çilli burun, hafif sivri kulak, iki örgülü kestane saç. Çıplak, tüylü ayaklar.
- **Kıyafet:** Yeşil yelek, sıvalı krem gömlek, diz altında biten toprak rengi etek, iki farklı kumaşla yamanmış önlük. Ayakkabı yok.
- **Aksesuar:** Geniş hasır şapka, şeridine iliştirilmiş dokuz başak. Kemerde küçük tohum kesesi.
- **Boy:** insan erkeğin 0.70 katı. Y sınıfında 90, O sınıfında 73 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#DD814F` |
| Saç | `#6B3B22` |
| Hasır | `#D3A345` |
| Yelek | `#47603A` |
| Gömlek | `#DCCFAE` |
| Etek | `#6A5136` |
| Yama | `#8E4A34` |

**Her pozda aynı kalacaklar:** dokuz başaklı hasır şapka, iki kestane örgü, çıplak tüylü ayaklar, iki renk yamalı önlük.

**Ayna:** Simetrik, aynalanabilir.

**Eldeki görsel:** profession-farmer-female insan oranında. Şapka, örgü ve yeşil üst korunur, beden buçukluğa indirilir.

## Pozlar

- **Ayakta:** Bir eli belinde, öbür elinin parmaklarıyla sayar. Ayakları yere geniş basar.
- **Oturarak:** Dizleri ayrık, dirsekleri dizinde, öne eğilmiş. Ayakları yere yetişmezse sallanır.
- **İş başında:** Başağı iki avucu arasında ovar, taneyi üfler. Baş öne eğik.
- **Beklerken:** Parmaklarıyla sekize kadar sayar, dokuzuncuda durur.
- **Konuşurken:** Açık avucunu öne uzatır, pay böler gibi keser.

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
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Başak iki avuç arasında → Avuçlar birbirine sürter → Avuç açılır, taneler görünür → Hafifçe üfler, kabuk uçar |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–5 | Tüccar ambarı (07-02): Çuvallarının üstünde yatar, Tovin’in anahtar sesini dinler | otur_uyku | O | 262,476 (oda 262,404) | hayır | yok | Alçak sedir; Çuval yığını |
| 5–12 | Meydan ve yöre dışı: Tarla yolunun başında başakları yoklar | is | Y | 196,606 | hayır | yok | Buğday tarlası; Yöre zemin şeridi: toprak yol ve çim kenarı |
| 12–18 | Pazar: Pazar tezgâhının yanında ırgat arar | ayakta_idle | Y | 306,596 | hayır | yok | Sol sebze tezgâhı |
| 18–24 | Han: Hasat için adam toplar, bir tabağı dokuza böler | otur_idle | O | 334,502, kesim y 540 | evet | Köşe masası; Dokuza bölünmüş tabak | Kat minder (gnom ve buçukluk için); Duvar sırası |
| 18–24, görev tanığı köşe masasındayken | Han: Aynı etkinlik, başka nokta | otur_idle | Y | 384,560, kesim y 600 | evet | Ön masa, InnArt çizimi; Dokuza bölünmüş tabak | Kat minder (gnom ve buçukluk için) |
| 07-02 kapalıyken 0–5 (mevcut meydan noktası) | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | is | Y | 196,606 | hayır | yok | Buğday tarlası; Yöre zemin şeridi: toprak yol ve çim kenarı |

- `ambar`: Sedir yerine alçak bir çuval da kullanılabilir. Çuvallar aynı renkte kesilir.
- `han-tanik`: Köşe masasında görev tanığı varken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 66,262.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92201 ve 92202, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Tilda, a 34 year old adult halfling farmer woman, short sturdy adult proportions, about two thirds of human height, sun tanned freckled face, small pointed ears, two chestnut braids, wide straw hat with nine wheat ears tucked in the band, cream shirt with rolled sleeves, moss green vest, earth brown skirt ending below the knee, work apron patched with two different cloths, small seed pouch on the belt, bare hairy feet. Left: standing with feet planted wide, one hand on the hip, the other hand raised at chest height counting on her fingers. Middle: sitting on a plain small wooden block, knees apart under the skirt, elbows on knees, leaning forward to bargain. Right: rubbing a ripe wheat ear between both palms at chest height, looking down at the grains. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sickle, deep neckline, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92211 ve 92212, başlangıç resmi `kaynak/npc-ciftci-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Tilda, a 34 year old adult halfling farmer woman, short sturdy adult proportions, about two thirds of human height, sun tanned freckled face, small pointed ears, two chestnut braids, wide straw hat with nine wheat ears tucked in the band, cream shirt with rolled sleeves, moss green vest, earth brown skirt ending below the knee, work apron patched with two different cloths, small seed pouch on the belt, bare hairy feet, standing with feet planted wide, one hand on the hip, the other hand raised at chest height counting on her fingers, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sickle, deep neckline, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92221 ve 92222, başlangıç resmi `kaynak/npc-ciftci-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Tilda, a 34 year old adult halfling farmer woman, short sturdy adult proportions, about two thirds of human height, sun tanned freckled face, small pointed ears, two chestnut braids, wide straw hat with nine wheat ears tucked in the band, cream shirt with rolled sleeves, moss green vest, earth brown skirt ending below the knee, work apron patched with two different cloths, small seed pouch on the belt, bare hairy feet, sitting on a plain small wooden block, knees apart under the skirt, elbows on knees, leaning forward to bargain, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sickle, deep neckline, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92231 ve 92232, başlangıç resmi `kaynak/npc-ciftci-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Tilda, a 34 year old adult halfling farmer woman, short sturdy adult proportions, about two thirds of human height, sun tanned freckled face, small pointed ears, two chestnut braids, wide straw hat with nine wheat ears tucked in the band, cream shirt with rolled sleeves, moss green vest, earth brown skirt ending below the knee, work apron patched with two different cloths, small seed pouch on the belt, bare hairy feet, rubbing a ripe wheat ear between both palms at chest height, looking down at the grains, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, child, toddler, childlike face, shoes, boots, tall human proportions, sickle, deep neckline, two people, crowd, character sheet, duplicate figure
```
