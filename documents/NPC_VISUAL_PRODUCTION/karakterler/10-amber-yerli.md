# Sabine Marr

`amber-yerli` · Kehribar Vahası · insan kadın · Bakırcı · 46 yaşında

## Kim

İnce çekicin ablası Odette’e kaldığını yazan kâğıdı körüğün altında saklıyor.

- **Kişilik:** Sözünün arasına “Tak” koyar, öfkelenince fiyat söyler. Çenesi önde, bileği hızlı.
- **Ekonomik durum:** Dükkân sahibi zanaatkâr, orta hâlli. Takısı yok, bütün bakırı satılık.
- **Yaşın dayanağı:** Babadan kalan dükkânı on bir yıldır küs olduğu ablasından ayrı yürütüyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Güçlü kollar, koyu buğday ten, kalın kaş, siyah saç tepede sıkı topuz, yanakta is lekesi. Sol elinin serçe parmağı eğri kaynamış.
- **Kıyafet:** Kısa kollu turkuaz pamuklu gömlek, deri önlük, bol krem şalvar, sandalet. Alnında ter bandı.
- **Aksesuar:** Kemerinde babasının ince çekici, ayrı bir bezle sarılı sapı. Sırtında ipe dizili üç bakır kâse.
- **Boy:** insan erkeğin 0.94 katı. Y sınıfında 120, O sınıfında 98 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#B46844` |
| Saç | `#221A1C` |
| Gömlek | `#2F7F86` |
| Önlük | `#5E3823` |
| Şalvar | `#D6C39A` |
| Bakır | `#B7603A` |
| Bez | `#A8363A` |

**Her pozda aynı kalacaklar:** kırmızı bezli ince çekiç, turkuaz gömlek, sıkı siyah topuz ve ter bandı, ipe dizili üç kâse.

**Ayna:** Aynalanabilir.

**Eldeki görsel:** Hazır karşılığı yok.

## Pozlar

- **Ayakta:** Bir kâseyi ters tutar, parmağıyla dibine vurur.
- **Oturarak:** Bir dizini yukarı çeker, kâse kucağında, çekici elinin altında.
- **İş başında:** Bakır kâse döver. İnce çekiç omuz hizasında, öbür eli kâseyi çevirir.
- **Beklerken:** Çekicin bezli sapına dokunur, elini geri çeker.
- **Konuşurken:** Boş yumruğunu avucuna bir kez vurur, “Tak”.

## Kareler

Toplam 23 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | O | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | O | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | O | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Çekiç kalkar → Çekiç iner → Kâseye değer, kenar parlar → Kâse çeyrek tur döner |
| harita_piyonu | P | 1 | sabit | Harita piyonu |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Aşağı mahallenin evi (06-11): Aşağı mahalledeki ortak damda uyur | otur_uyku | O | 236,484 (oda 236,412) | evet | yok | Alçak sedir; Dam merdiveni |
| 6–12 | Demirci: Kâse döver, vuruşlarını ablasınınkine uydurmamaya çalışır | is | Y | 440,560 | evet | Örs ve kütük; Bakır kâseler | Demir ocağı; Kılıç tezgâhı |
| 12–18 | Pazar: Havuz başında kâse satar, sıradaki aileye yer açar | ayakta_idle | Y | 330,602 | hayır | Ters bakır kâse | Bakır kâseler |
| 18–24 | Han: İki Kapılı Han’ın yazlık kapısında kalay işi alır | otur_idle | O | 258,522, kesim y 540 | hayır | Köşe masası; Bakır kâseler | Pencere ve perde; Duvar sırası |
| 06-11 kapalıyken | Meydan ve yöre dışı: Meydanda kısa bir mola veriyor. | ayakta_idle | Y | 196,606 | hayır | yok | Vaha havuzu; Yöre zemin şeridi: kum rengi avlu taşı |

- `yedek`: Oda kapalıyken.

Yerleşim haritasında piyonun ayak noktası: Meydan ve yöre dışı 286,430.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92901 ve 92902, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Sabine, a 46 year old human coppersmith woman from a desert oasis, strong arms, warm brown skin, thick eyebrows, black hair in a tight top bun with a sweat band, soot mark on the cheek, turquoise short sleeved cotton shirt with a closed neckline, leather apron, loose cream trousers, sandals, a slim hammer with its handle wrapped in red cloth, three copper bowls strung on a cord at her back. Left: standing and holding a copper bowl upside down in one hand, tapping its base with a finger of the other hand. Middle: sitting on a plain small wooden block, one foot drawn up, a copper bowl in her lap. Right: hammering a copper bowl held in front of her, slim hammer raised to shoulder height, the other hand turning the bowl. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, belly dancer, bare midriff, gold jewellery, veil, war hammer, armor, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92911 ve 92912, başlangıç resmi `kaynak/npc-amber-yerli-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Sabine, a 46 year old human coppersmith woman from a desert oasis, strong arms, warm brown skin, thick eyebrows, black hair in a tight top bun with a sweat band, soot mark on the cheek, turquoise short sleeved cotton shirt with a closed neckline, leather apron, loose cream trousers, sandals, a slim hammer with its handle wrapped in red cloth, three copper bowls strung on a cord at her back, standing and holding a copper bowl upside down in one hand, tapping its base with a finger of the other hand, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, belly dancer, bare midriff, gold jewellery, veil, war hammer, armor, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92921 ve 92922, başlangıç resmi `kaynak/npc-amber-yerli-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Sabine, a 46 year old human coppersmith woman from a desert oasis, strong arms, warm brown skin, thick eyebrows, black hair in a tight top bun with a sweat band, soot mark on the cheek, turquoise short sleeved cotton shirt with a closed neckline, leather apron, loose cream trousers, sandals, a slim hammer with its handle wrapped in red cloth, three copper bowls strung on a cord at her back, sitting on a plain small wooden block, one foot drawn up, a copper bowl in her lap, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, belly dancer, bare midriff, gold jewellery, veil, war hammer, armor, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92931 ve 92932, başlangıç resmi `kaynak/npc-amber-yerli-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Sabine, a 46 year old human coppersmith woman from a desert oasis, strong arms, warm brown skin, thick eyebrows, black hair in a tight top bun with a sweat band, soot mark on the cheek, turquoise short sleeved cotton shirt with a closed neckline, leather apron, loose cream trousers, sandals, a slim hammer with its handle wrapped in red cloth, three copper bowls strung on a cord at her back, hammering a copper bowl held in front of her, slim hammer raised to shoulder height, the other hand turning the bowl, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, belly dancer, bare midriff, gold jewellery, veil, war hammer, armor, two people, crowd, character sheet, duplicate figure
```
