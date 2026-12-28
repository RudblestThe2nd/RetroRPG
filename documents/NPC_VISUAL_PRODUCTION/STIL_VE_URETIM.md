# Stil ve üretim kuralları

## 1. Şu an ne eksik

`qa/han-final` ekranları ve sprite dosyaları ölçüldü.

- **Gerçek piksel ızgarası yok.** `npc-sprites-v1` içindeki 48 çizimin her birinde 17.000 ile 27.000 arası renk ve yaklaşık 250 saydamlık düzeyi var. Han fonu ise tam 2×2 ızgarada. Karakterler bu yüzden yumuşak duruyor.
- **Ölçek tam sayı değil.** Handa 0,72 ile 1,0 arasında küçültülüyorlar. Bu da pikselleri bozuyor.
- **Ayak noktası tutmuyor.** Belgede 128,238 yazıyor, çizimler ise karenin altına kadar iniyor.
- **Halklar yanlış.** Tilda ve Tovin insan boyunda, Zarek sarışın elf, Vark'ın elleri insan elleri.
- **Han dışında yer yok.** Cevap satırları y 268'den başladığı için karakter konacak alan kalmıyor.

## 2. Stil kilidi

- Yüz dahil her şey piksel çizim. Kaynak çizim 1×, oyunda tam 2× büyütülür. Başka ölçek, döndürme ve yumuşatma yok.
- Karakter başına en çok 32 renk. Malzeme başına üç ton, yüzde en çok dört. Kırçıl geçiş yok.
- Saydamlık yalnız var ya da yok. Yarı saydam kenar pikseli bırakılmaz.
- 1 piksel koyu dış çizgi. Saf siyah yerine en koyu gölge tonu. Yüz içinde kalın çizgi yok.
- Işık sol üstten ve sıcak. Mekân rengi çizime işlenmez, üstüne hafif bir ton olarak biner.
- Yere düşen gölge ayrı katmandır: ayak altında 2 piksel yüksekliğinde koyu elips.
- Yüz, Y sınıfında yaklaşık 19 kaynak piksel yüksekliktedir. Göz 2×2, içinde 1 piksel parıltı. Ağız 3 ya da 4 piksel. Kaş ifadenin asıl taşıyıcısıdır.

## 3. Boylar ve bağlantı noktaları

| Sınıf | Kare (kaynak) | Oyunda | İnsan boyu | Ayak noktası | Oturak noktası | Nerede |
|---|---|---|---|---|---|---|
| Y, yakın | 160×160 | 320×320 | 128 → 256 | 80,148 | 80,112 | Ön plan, meydan yakın planı |
| O, orta | 130×130 | 260×260 | 104 → 208 | 65,120 | 65,91 | Odaların derini, köşe masası |
| P, harita piyonu | 48×48 | 48×48 | yaklaşık 40 | 24,44 | yok | Yöre haritası |

- Oturan karakterde bağlantı noktası kalçanın oturağa değdiği yerdir. Ayakta duranda iki ayağın ortası.
- `yerlesimler.csv` içindeki `tuval_x, tuval_y` bu noktanın yeridir. `sprite_sol_ust` sütunları çizimin doğrudan konacağı köşeyi verir.
- Boy oranları (insan erkek 1,00): cüce yaklaşık 0,78 · buçukluk 0,67–0,70 · gnom 0,62–0,64 · ejderdoğan 1,04. Kısa halklar küçültülmüş insan değildir, baş ve el oranı büyür.
- Bir karakter iki sınıfta da görünüyorsa O sınıfı aynı ham resimden ayrıca küçültülür ve yüzü yeniden temizlenir. Oyunda Y'den küçültme yapılmaz.

## 4. Kimliği koruma

1. **Kimlik föyü.** Tek 1216×832 resimde aynı kişi üç pozda: ayakta, oturarak, iş başında. Model üçünü birlikte çizdiği için yüz ve kıyafet en tutarlı burada çıkar. İki tohum üretilir, biri seçilir.
2. **Föy yeterliyse pozlar föyden kesilir.** Bir poz bozuksa yalnız o poz, föyden kesilen parça başlangıç resmi yapılarak tek başına üretilir. Strength değeri `istemler.csv` içinde yazar. Yüz kayıyorsa 0,05 düşür.
3. **Kalıp yüz.** Seçilen föyden tek bir baş temizlenir. Ayakta, oturarak ve iş pozlarına aynı baş elle yerleştirilir. Yeniden çizilmez.
4. **Kilitli palet.** Karakter dosyasındaki orta tonlar esas alınır, her birine bir koyu ve bir açık ton eklenir. Bütün kareler bu palete indirgenir.
5. **Kilit parçalar.** Her karakterin dört kimlik işareti var. Bir karede biri eksikse kare geri çevrilir.
6. **Ayna kuralı.** Aynalanınca yanlış tarafa geçen parça elle taşınır. Merrin'in ve Rhogar'ın iş pozu hiç aynalanmaz.

Model yalnız ana pozları üretir: karakter başına üç, toplam 69. Nefes, göz kırpma, ağız ve el kareleri ana kareden birkaç piksel değiştirilerek yapılır. Her kareyi modele çizdirmek yüzü her seferinde değiştirir.

## 5. Yerel model

- Önayar: **Elusarca Pixel Art (Z-Image)**, 12 adım, CFG 2, iki tohum. Yöre ve oda resimlerinde onaylanan tarifle aynı.
- İstemin başına "pixel art" yazma, önayar kendisi ekliyor.
- Zemin düz macenta ya da yeşildir, karaktere göre değişir. Model gerçek saydam zemin vermez, renk sonradan silinir.
- Oturan pozlarda model küçük bir tahta blok çizer. Blok silinir, yerine sahnedeki iskemle ya da sedir gelir.
- İş pozunda büyük eşyalar (işaret taşı, fren kolu, taş levha) karakterden ayrılıp `nesneler.csv` içindeki nesneyle değiştirilir. Elde tutulanlar kalır.
- Çıktı klasörü önceki işlerle aynı düzende: `D:\gorsel_ciktilar\RetroRPG\` altında `ham`, `kaynak`, `2x` ve `isler.json`. Onaylı dosyaların üstüne yazma.
- **Denenmedi:** FLUX.2 klein önayarı referans resimle poz değiştirmede daha iyi olabilir. Şimdiki sunucu ona referans resim göndermiyor. Pilotta föy yöntemi yetmezse denenir.

Ham resimden oyuna: zemini sil → Nearest Neighbor ile hedef boya indir → palete indirge → kenarı ikili yap → kalıp yüzü yerleştir → dış çizgiyi düzelt → kareleri üret → tam 2× büyüt.

## 6. Animasyon

| Animasyon | Kare | Süre (ms) | Kural |
|---|---|---|---|
| ayakta_idle, otur_idle | 4 | 640, 320, 120, 640 | Nefes 1 piksel. Göz kırpma her turda değil, 3 ile 6 saniyede bir. Kişisel hareket 8 ile 14 saniyede bir. |
| ayakta_talk, otur_talk | 4 | 120, 120, 120, 160 | Yazı akarken döner, yazı bitince ağzı kapalı karede durur. |
| otur_uyku | 2 | 960, 960 | Yatarak uyuma çizilmez. Karakter yatak ya da oturak kenarında uyuklar, seslenince uyanır. |
| is | 4 | 280, 160, 160, 320 | Konuşma açılınca iş durur, aynı noktada konuşma karesine geçer. |

- Süreler 40 ms'nin katıdır, handaki zamanlayıcı böyle çalışıyor.
- Ayak ya da kalça hiçbir karede oynamaz.
- Herkes aynı anda nefes almaz. Başlangıç gecikmesi kişiden kişiye 0 ile 1200 ms arasında değişir.
- Yedi karakterin konuşması bilerek farklı: Agnes iğneyi çıkarınca ağzını açar, Erlin hızlı, Rhogar yavaş, Kethri ağzını tam açmaz, Nell gülünce ağzını örter, Neyra önce susar, Brindle sonda yavaşlar.

Dosya adı: `npc-<kimlik>-<animasyon>-<sınıf>-<kare>.png`. Örnek: `npc-hanci-ayakta_talk-y-03.png`.

## 7. Kabul ölçütleri

- [ ] Kaynak karede yarı saydam piksel yok, renk sayısı en çok 32.
- [ ] 2× dosyada her 2×2 blok tek renk.
- [ ] Bağlantı noktası bütün karelerde aynı pikselde.
- [ ] Dört kimlik işareti her pozda görünüyor ya da neyin arkasında kaldığı belli.
- [ ] Üç pozdaki baş üst üste konunca göz, burun ve saç çizgisi tutuyor.
- [ ] Halk doğru: kulak, boynuz, diş, ten, boy.
- [ ] Siluet tek renge boyanınca karakter tanınıyor.
- [ ] Baş diyalog panelinin altında kalmıyor (tuval y 262'den aşağıda), ayak cevap satırlarına girmiyor (y 614'ten yukarıda).
- [ ] Yanındaki karakterle karışmıyor.
- [ ] Elde fazla parmak ya da ikinci bir alet yok.

## 8. Koda gereken değişiklikler

Bunlar öneridir, hiçbiri yapılmadı.

1. **Han düzeni her yerde kullanılmalı.** Han dışındaki konuşmalarda cevap satırları y 268'den başlıyor ve karakteri örtüyor. Handaki gibi y 614'e inmeli.
2. **Oda resimleri konuşma ekranında y 72'den çizilmeli.** İnceleme ekranı zaten böyle. Plandaki oda satırları buna göre hesaplandı. Oda y 0'da kalırsa `oda_x, oda_y` sütunları kullanılır, ama bazı başlar panelin altına girer.
3. **Sınıf, bağlantı noktası, ayna ve kesim çizgisi `yerlesimler.csv` dosyasından okunmalı.** `kesim_y` doluysa çizimin o satırdan aşağısı gösterilmez.
4. **Meydan sahneleri iki parçalıdır.** Yöre haritasında küçük piyon görünür. Konuşma açılınca aynı çizimin önüne zemin şeridi ve yakın plan karakter gelir. Yöre çizimindeki kapılar 30 ile 45 piksel, bu yüzden büyük karakter haritaya doğrudan konamaz.
5. **Kapalı odalar.** Oda henüz açılmadıysa oyun karakteri meydana alıyor. Bunun için 15 yedek satır var. Kalan 3 yedek satır handaki değişik oturma düzenleridir.
6. **Konuşan kişinin parlak kenarı** elle çizilmiş çokgen yerine çizimin kendi kenarından üretilmeli.

## 9. Kaynaklar

Karakter profilleri, konuşmalar ve takvimler (`Content/NPCs`, `Content/Dialogues`, `Content/Schedules`), Halklar belgesi, `qa/han-final` ekranları, oda ve yöre çizimleri, `npc-sprites-v1` ve `runtime-v1` çizimleri, önceki görsel üretim standardı.
