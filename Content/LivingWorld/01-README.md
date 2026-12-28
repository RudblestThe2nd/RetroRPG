# LivingWorld içerik paketi

Bu klasör oyunun yerel görevlerini, dünya olaylarını, kişiler arasındaki anlaşmazlıkları ve ekonomi verisini tutar.
JSON dosyaları `RetroRpg.Core` içine gömülür. Bu yüzden klasöre yarım bir `.json` bırakılmaz: dosya önce `.tmp` adıyla yazılır, denetlenir, sonra adı değiştirilir.

## Dosyalar

| Dosya | İçerik |
|---|---|
| `02-SCHEMA.md` | Alan adları, tipler, enum değerleri ve sınırlar |
| `03-DYNAMIC_QUESTS.json` | 40 görev: 30 küçük, 10 büyük |
| `04-WORLD_EVENTS.json` | 40 olay: 29 ekonomik ya da toplumsal olay, 11 kalıcı görev sonucu |
| `05-SOCIAL_CONFLICTS.json` | 28 anlaşmazlık |
| `06-ECONOMY.json` | Yerleşimler, mal grupları, itibar toplulukları ve sınırlar |
| `07-DIALOGUES.json` | 80 görev konuşması |
| `08-NEW_NPC_PROPOSALS.json` | Öneri: 18 kişi, 2 düşman, 11 mekân |
| `09-TEST_SCENARIOS.md` | 51 test senaryosu |
| `10-INTEGRATION.md` | Motora bağlama notları ve açık bağlantılar |
| `11-SOURCES_AND_CONFLICTS.md` | Kaynaklar, uyuşmazlıklar ve bilinçli dışarıda bırakılanlar |
| `12-NEWS.json` | 41 haber, 80 tepki, 4 sır aktarımı |

## Küçük görevler

Ekonomi 6, Kişisel 5, Siyaset 4, Suç ve adalet 4, Kültür 4, Keşif 3, Geçmiş karar 4.

| Görev | Kimlik | Başladığı yer | Tür | Aşama | Olumlu ya da kısmi son |
|---|---|---|---|---|---|
| Tuzsuz Balık | `living-unsalted-fish` | Sazlık Köyü | Ekonomi | 3 | 3 |
| Buhar Yazan Defter | `living-vapor-ledger` | Tuz Yolu Kervansarayı | Kişisel | 4 | 4 |
| Dönmeyen Çark | `living-idle-wheel` | Saz Bentleri | Ekonomi | 4 | 3 |
| Kimin Demiri | `living-whose-iron` | Kızılburç | Ekonomi | 3 | 4 |
| İnce Tabanlı Kâseler | `living-thin-bowls` | Vaha Pazarı | Ekonomi | 3 | 3 |
| Acı Kök | `living-bitter-root` | Kökiskele | Ekonomi | 3 | 4 |
| Fenerin Yağı | `living-lantern-oil` | Fener Koyu | Ekonomi | 3 | 3 |
| On İki Gündür Dönmeyen At | `living-twelve-days-horse` | Yelhisar | Kişisel | 4 | 3 |
| Dördüncü Dilekçe | `living-fourth-petition` | Altın Liman | Kişisel | 3 | 4 |
| Kırk Yılın Ablası | `living-forty-year-sister` | Kül Yaylası | Kişisel | 4 | 4 |
| Küpteki Kira | `living-rent-in-the-jar` | Yeşilgeçit | Kişisel | 3 | 3 |
| Köprünün İki Gişesi | `living-two-tollbooths` | Kökiskele | Siyaset | 4 | 3 |
| Aynı Yolun İki Haritası | `living-two-maps` | Tuz Yolu Kervansarayı | Siyaset | 4 | 4 |
| İki Ücret Bordrosu | `living-two-payrolls` | Arduvaz | Siyaset | 3 | 3 |
| Kapanmayan Geçit | `living-unclosed-pass` | Ayazçam | Siyaset | 4 | 4 |
| Dokuz Arşın | `living-nine-ells` | Kızılburç | Suç ve adalet | 3 | 4 |
| Mühürsüz Sandık | `living-left-shoe-crate` | Altın Liman | Suç ve adalet | 4 | 4 |
| Sahte Işık Fişi | `living-false-lamp-slips` | Fenerli Maden | Suç ve adalet | 4 | 3 |
| Gece Kesilen Ağ | `living-cut-nets` | Sazlık Köyü | Suç ve adalet | 4 | 4 |
| Dokuzuncu Avuç | `living-ninth-handful` | Akhuş | Kültür | 3 | 4 |
| Boş İskemle | `living-empty-chair` | Mercan Köprüleri | Kültür | 4 | 4 |
| Alçak Kapı | `living-low-door` | Kül Yaylası | Kültür | 3 | 4 |
| Sandalyede Kim Oturacak | `living-who-takes-the-chair` | Buzul Manastırı | Kültür | 3 | 4 |
| Kabukların İzinde | `living-follow-the-shells` | Kızıl Su Kemeri | Keşif | 4 | 3 |
| Tavanda Biten Merdiven | `living-stair-into-the-ceiling` | Arduvaz | Keşif | 4 | 4 |
| Yer Değiştiren Şamandıra | `living-wandering-buoy` | Fener Koyu | Keşif | 4 | 3 |
| Yamanın Altı | `living-under-the-patch` | Akhuş | Geçmiş karar | 4 | 4 |
| Yukarı Yoldan Gelenler | `living-upper-road-families` | Yeşilgeçit | Geçmiş karar | 3 | 4 |
| Tomas’ın Tahtası | `living-tomas-slate` | Saz Bentleri | Geçmiş karar | 4 | 4 |
| Sönen Kol | `living-dark-branch` | Vaha Pazarı | Geçmiş karar | 4 | 5 |

## Büyük maceralar

Keşif 3, Kişisel 1, Siyaset 3, Suç ve adalet 2, Kültür 1.

| Görev | Kimlik | Başladığı yer | Tür | Aşama | Olumlu ya da kısmi son |
|---|---|---|---|---|---|
| Aynaların Arkasındaki Kat | `living-floor-behind-mirrors` | Fenerli Maden | Keşif | 6 | 4 |
| Gelgitin Altı Saati | `living-six-hours-of-tide` | Mercan Köprüleri | Keşif | 6 | 4 |
| Deftere Yazılan Adam | `living-man-in-the-ledger` | Ayazçam | Kişisel | 6 | 4 |
| Çamurlu Ayaklar | `living-muddy-feet` | Kökiskele | Siyaset | 6 | 3 |
| Dört Tabaklık Savaş | `living-four-course-war` | Kızılburç | Siyaset | 6 | 4 |
| On İkinci Sandalye | `living-twelfth-chair` | Yelhisar | Siyaset | 6 | 4 |
| Ödenmemiş Muhafızlar | `living-unpaid-guards` | Yelhisar | Suç ve adalet | 6 | 5 |
| Yılda Bir Açan | `living-once-a-year-bloom` | Altın Liman | Keşif | 6 | 3 |
| Kırmızı İplikli Mektuplar | `living-red-thread-letters` | Arduvaz | Suç ve adalet | 6 | 4 |
| Eşeğe Kalan Ev | `living-house-left-to-a-donkey` | Yeşilgeçit | Kültür | 6 | 4 |

## Doğrulama özeti

- Yapı denetimi 0 hata verdi. Kimlikler, bağlantılar, görev çıkışları, ödül sınırları ve sır metinleri tarandı.
- Motorun proje dışındaki bir kopyasında LivingWorld testlerinin 12’si bu içerikle geçti.
- Aynı kopyada görevler 761 kez rastgele oynandı. Takılan görev, ikinci ödül, eksi altın ya da kapanışta kalan görev eşyası çıkmadı.
- 52 ayrı dünyada 13.694 seçim yapıldı. Çalışma hatası çıkmadı.
- 51 senaryonun 46’sı motor kopyasında geçti. 5 senaryo oyunu elle açmayı gerektiriyor ve denenmedi.
- **Oyunun kendisi açılmadı.** Ekran görünümü, savaş ekranı ve harita işareti denenmedi.

Bekleyen işler `10-INTEGRATION.md` içindedir.
