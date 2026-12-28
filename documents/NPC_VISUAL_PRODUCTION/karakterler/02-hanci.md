# Vark Kırıkzincir

`hanci` · Yeşilgeçit · yarı ork erkek · Hancı · 44 yaşında

## Kim

Hanın asıl sahibi Elspeth Hanım dokuz yıl önce odun almaya gitti. Vark hâlâ kirayı biriktiriyor. Klanı Kırıkzincir tüccarları.

- **Kişilik:** Önce karnın aç mı diye sorar, ücreti özür diler gibi söyler. İri gövdesine rağmen yumuşak duruşludur.
- **Ekonomik durum:** Eli darda değil. Kazandığını sahibinin kirası diye küpe atıyor. Kıyafeti sağlam, sade, sirke kokulu.
- **Yaşın dayanağı:** Dokuz yıldır hanı idare ediyor. Köyde büyüyen kuşağın büyüğü gibi konuşuyor. Oyunda kesin yaş yazmıyor, bu bir öneridir.

## Görünüş

- **Fizik:** Uzun ve iri. Zeytin yeşili ten, alt çenede iki kısa diş, kalın kaş, koyu kızıl kahve göz. Siyah saç geriye taranıp enseden bağlı. Eller ve ön kollar da yüzle aynı yeşil.
- **Kıyafet:** Kolları sıvalı kirli beyaz gömlek, zeytin yeşili yelek, göğüslüklü krem önlük, koyu pantolon, kahverengi çizme.
- **Aksesuar:** Omuzda bardak bezi. Kemerde deri kese ve hanın eski demir anahtarı. Boyunda kopuk bir zincir halkası.
- **Boy:** insan erkeğin 1.00 katı. Y sınıfında 128, O sınıfında 104 kaynak piksel.

| Parça | Orta ton |
|---|---|
| Ten | `#A99462` |
| Saç | `#2A2124` |
| Gömlek | `#D8CDB4` |
| Yelek | `#55583A` |
| Önlük | `#CDB98F` |
| Deri | `#6B4426` |
| Demir | `#7C7F86` |

**Her pozda aynı kalacaklar:** iki kısa alt diş, yeşil el ve ön kollar, omuzda bardak bezi, krem göğüslüklü önlük ve zeytin yelek.

**Ayna:** Bez sol omuzda durur, aynada yer değiştirmesi sorun olmaz.

**Eldeki görsel:** Handa insan gövdesine yarı ork başı eklenmiş geçici karışım kullanılıyor. Kıyafet aynen korunur, eller yeşile döner, baş ve gövde tek çizim olur.

## Pozlar

- **Ayakta:** Bir elinde tahta maşrapa, öbür eli tezgâha dayalı. Başı misafire doğru eğik.
- **Oturarak:** Tezgâhın gerisinde alçak bir yatakta oturur, omuzları görünür, bir kulağı kapıda.
- **İş başında:** Tahta maşrapayı bezle kurular. Bardak göğüs hizasında, bez içinde döner.
- **Beklerken:** Gözünü kapıya kaydırır, sonra geri döner.
- **Konuşurken:** Maşrapalı elini hafifçe misafire uzatır. Alt dişler ağız açılınca da yerinde kalır.

## Kareler

Toplam 22 kare. Kare kare talimat `kareler.csv` içinde.

| Animasyon | Sınıf | Kare | Süreler (ms) | İçerik |
|---|---|---|---|---|
| ayakta_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| ayakta_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_idle | Y | 4 | 640 / 320 / 120 / 640 | Ana poz, Nefes, Göz kırpma, Kişisel hareket |
| otur_talk | Y | 4 | 120 / 120 / 120 / 160 | Ağız kapalı, Ağız yarım, Ağız açık, Vurgu |
| otur_uyku | Y | 2 | 960 / 960 | Uyku, nefes ver, Uyku, nefes al |
| is | Y | 4 | 280 / 160 / 160 / 320 | Bez bardağın ağzında → Bez içe girer, bilek döner → Bardak ışığa kalkar → Bez omuza, bardak aşağı |

## Yerleşim

Koordinatlar 800×800 tuvalde, bağlantı noktasının yeridir. Oda satırlarında parantez içi oda koordinatıdır.

| Saat | Mekân | Poz | Sınıf | Nokta | Ayna | Önünde | Arkasında |
|---|---|---|---|---|---|---|---|
| 0–6 | Han: Tezgâhın arkasındaki yatakta uyur, bir kulağı kapıdadır | otur_uyku | Y | 676,546, kesim y 491 | evet | Han tezgâhı | Şişe rafları |
| 6–12 | Han: Çorbayı kurar, odaları havalandırır | ayakta_idle | Y | 676,548, kesim y 491 | evet | Han tezgâhı; Çorba kazanı | Şişe rafları |
| 12–17 | Han: Tezgâhta durur, bardakları kurular | is | Y | 676,548, kesim y 491 | evet | Han tezgâhı | Şişe rafları |
| 17–24 | Han: Masalar arasında dolaşır, kavga çıkmadan hesap getirir | ayakta_idle | Y | 676,548, kesim y 491 | evet | Han tezgâhı | Şişe rafları |
| 17–24, masalar arasında dolaşırken (isteğe bağlı ikinci nokta) | Han: Aynı etkinlik, başka nokta | ayakta_idle | Y | 522,548, kesim y 600 | hayır | Ön masa, InnArt çizimi; Maşrapa | Tezgâh önü tabureleri |

- `yatak`: Tezgâh dizleri örter. Yalnız baş, omuz ve göğüs görünür.
- `masalar`: Oturanların arkasından geçer, önce o çizilir. Onaylı han örneğinde Vark akşam da tezgâhta duruyor.

## Görsel istemleri

Önayar: Elusarca Pixel Art (Z-Image), 12 adım, CFG 2. Zemin rengi `#FF00FF`.

### Kimlik föyü, üç poz bir arada (`FOY`)

Boyut 1216x832, tohum 92101 ve 92102, başlangıç resmi yok.

```text
one and the same person drawn three times side by side in three poses, identical face, identical hair, identical clothes and identical colours in every pose. Vark, a 44 year old half-orc innkeeper man, tall and heavy built, olive green skin on face, neck, forearms and hands alike, two short lower tusks, thick brows, dark reddish brown eyes, black hair combed back and tied at the nape, clean shaven, off-white shirt with rolled sleeves, olive green vest, cream bib apron, dark trousers, brown boots, a folded cloth over his left shoulder, leather pouch and one old iron key on the belt, a single broken chain link on a cord around his neck. Left: standing relaxed, holding a wooden mug at chest height in one hand, the other hand open at his side, head tilted kindly. Middle: sitting on a plain small wooden block, big hands resting on his knees, leaning a little forward as if listening. Right: drying a wooden mug with a cloth, mug held at chest height in one hand and the cloth pushed inside it with the other. All three full body from head to feet, same scale, same ground line, three quarter view facing right, wide empty space between the poses, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, pink hands, pale arms, beard, bald, angry face, warrior, long tusks, different faces, different hairstyles, different clothes, different body sizes, overlapping figures
```

### Ayakta duruş (`AYAKTA`)

Boyut 1024x1024, tohum 92111 ve 92112, başlangıç resmi `kaynak/npc-hanci-foy-ayakta.png`, strength 0.45.

```text
full body from head to feet, one single person, Vark, a 44 year old half-orc innkeeper man, tall and heavy built, olive green skin on face, neck, forearms and hands alike, two short lower tusks, thick brows, dark reddish brown eyes, black hair combed back and tied at the nape, clean shaven, off-white shirt with rolled sleeves, olive green vest, cream bib apron, dark trousers, brown boots, a folded cloth over his left shoulder, leather pouch and one old iron key on the belt, a single broken chain link on a cord around his neck, standing relaxed, holding a wooden mug at chest height in one hand, the other hand open at his side, head tilted kindly, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, pink hands, pale arms, beard, bald, angry face, warrior, long tusks, two people, crowd, character sheet, duplicate figure
```

### Oturuş (`OTURMA`)

Boyut 1024x1024, tohum 92121 ve 92122, başlangıç resmi `kaynak/npc-hanci-foy-oturma.png`, strength 0.50.

```text
full body from head to feet, one single person, Vark, a 44 year old half-orc innkeeper man, tall and heavy built, olive green skin on face, neck, forearms and hands alike, two short lower tusks, thick brows, dark reddish brown eyes, black hair combed back and tied at the nape, clean shaven, off-white shirt with rolled sleeves, olive green vest, cream bib apron, dark trousers, brown boots, a folded cloth over his left shoulder, leather pouch and one old iron key on the belt, a single broken chain link on a cord around his neck, sitting on a plain small wooden block, big hands resting on his knees, leaning a little forward as if listening, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, pink hands, pale arms, beard, bald, angry face, warrior, long tusks, two people, crowd, character sheet, duplicate figure
```

### İş pozu (`IS`)

Boyut 1024x1024, tohum 92131 ve 92132, başlangıç resmi `kaynak/npc-hanci-foy-is.png`, strength 0.55.

```text
full body from head to feet, one single person, Vark, a 44 year old half-orc innkeeper man, tall and heavy built, olive green skin on face, neck, forearms and hands alike, two short lower tusks, thick brows, dark reddish brown eyes, black hair combed back and tied at the nape, clean shaven, off-white shirt with rolled sleeves, olive green vest, cream bib apron, dark trousers, brown boots, a folded cloth over his left shoulder, leather pouch and one old iron key on the belt, a single broken chain link on a cord around his neck, drying a wooden mug with a cloth, mug held at chest height in one hand and the cloth pushed inside it with the other, three quarter view facing right, centered with empty margin on all sides, plain flat solid magenta background with nothing else in it, 1990s adventure game sprite, true pixel art, large crisp square pixels, limited colour palette, one pixel dark outline, flat colour blocks with three tones per material, warm light from the upper left, face drawn in pixels with small two pixel eyes
```

Negatif:

```text
photo, realistic, 3d render, smooth shading, airbrush, painting, anime, vector art, blurry, soft edges, noise, dithering, gradient background, scenery, room, floor, ground shadow, text, letters, numbers, logo, watermark, frame, border, cropped feet, cut off head, extra arms, extra fingers, extra legs, close-up portrait, modern clothes, nudity, revealing clothes, human skin, pink hands, pale arms, beard, bald, angry face, warrior, long tusks, two people, crowd, character sheet, duplicate figure
```
