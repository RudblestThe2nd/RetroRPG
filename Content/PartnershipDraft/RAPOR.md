# Yardımlaşma ve ilişki görevleri raporu

`stories.json` içinde 17 yerleşim için birer görev var. Yeşilgeçit kapsam dışında. Yalnız `Content/PartnershipDraft/` altına yazıldı. Derleme yapılmadı, oyun açılmadı.

## Varsayılan akış

1. İlk kişi yardım ister (`ask`), ikinci kişi kabul eder (`yes`) ya da geri çevirir (`no`).
2. Kabul edilen iş biter (`done`). Bu işten bir kırgınlık doğar.
3. İlk kişi oyuncuya gelir (`offer`), ikinci kişi itirazını söyler (`reply`).
4. Oyuncu uzlaşma önerir, masrafı karşılar ya da tehdit eder.

`offer` metinleri kabul edilen yardımın sonrasını anlatır. `no` cevabının ardından doğrudan açılırlarsa tutarsız olurlar.

`peace` ve `funded` birlikte çalışmayla biter. `coerced` cevabında ikinci kişi istenen işi yapar ama ortaklığı geri çevirir. `resisted` cevabı konuşma kapısını açık bırakır.

## Görevler

| Kimlik | Kişiler | Kırgınlığın sebebi |
|---|---|---|
| citadel | Agnes, Orren | Seferdekilerin kaputlarını kısaltmak |
| windmill | Toran, Varesh | Atların yalağında söndürülen kızgın nal |
| birch | Merrin, Pella | Haber verilmeden boş kalan sofra |
| amber | Sabine, Neris | Parlatırken silinen aile çentiği |
| port | Cora, Cael | Dümen işareti olan çatının kırmızıya dönmesi |
| roots | Liora, Sylven | Ödünç halatı kökün sarması |
| reeds | Erlin, Maelis | Biçilecek sazdaki turna yuvası |
| salt | Vashar, Veyra | Anneden kalan kurdelelerin deveyle gitmesi |
| slate | Zorka, Brakka | Mektup beklerken kaçan vagon |
| lantern | Brindle, Pivvik | Hatıra olan bozuk makinenin onarılması |
| ash | Ivara, Rhez | Müşterinin önünde anlatılan bebeklik hikâyesi |
| glacier | Kethri, Zhevi | Kethri'nin tıklayarak konuştuğu sapın kırılması |
| frost | Borga, Dorrik | Bileğe göre yontulmuş baltanın takoz yapılması |
| weir | Nell, Odel | Aile düğümünün ocakta yanması |
| coral | Neyra, Nyssara | Özel sözlerin rıhtım defterine geçmesi |
| bay | Rhogar, Khorren | Yaşayan birinin adının taşa kazınması |
| aqueduct | Dorna, Veldra | İki defterin aynı evde kalması |

## Doğrulama

Denetim betikle yapıldı. Betik projeye eklenmedi.

| Kontrol | Sonuç |
|---|---|
| Kayıt ve eşsiz kimlik | 17/17, `Content/NPCs` ile eşleşiyor |
| Alanlar | Her kayıtta 15 dolu string alan, fazlası yok |
| Başlık | En uzun 21, sınır 26 |
| Oyuncu seçenekleri | En uzun 36, sınır 36 |
| `ask`, `yes`, `no`, `done` | En uzun 58, sınır 65 |
| Diğer metinler | En uzun 118, sınır 125 |
| Rakam, yüzde, akçe, zar, ödül sözcüğü | Yok |
| `LegacyNpcNames.json` içindeki eski adlar | Yok |
| Başka yerleşimin yerlisi veya yoldaşı | Yok |
| Yinelenen metin | Yok |
| `NPCs`, `Dialogues`, `Regional`, `Social`, `LivingWorld` ile birebir aynı başlık veya replik | Yok |

Anlam benzerliği, özel ad ekleri ve kişilerin sesi betikle değil okunarak kontrol edildi.

## Değişen durumlar

- **Kül Yaylası:** Lav sokaklara inerse aileler taşınıyor. Metinde sokak, ev veya ocak konumu geçmiyor. Yine de Rhez'in çalışmayı ve müşteri görmeyi sürdürdüğü varsayılıyor.
- **Saz Bentleri:** Su boşaltılabiliyor. Görev su seviyesinden, çarktan ve balıktan söz etmiyor. Kulübenin eşiğindeki çamur iki durumda da olabilir.
- **Kökiskele:** Aşağıdaki evler su altında kalabiliyor. Görev yalnız genç kökte ve çarşının kayıklarında geçiyor.

## Emin olunmayan noktalar

1. **`done` sınırı:** İstekte açık yazmıyor. Yardım metni sayılıp 65 karakterde tutuldu.
2. **Yeni ayrıntılar:** Brindle'ın sakladığı sınav makinesi, Odel'in aile düğümü, Rhez'in bebekliği, Fener Koyu'nda yas çorbası ve iki defterin aynı evde durmaması kaynaklarda bu hâliyle yok. Son ikisi mevcut âdetlerden türetildi.
3. **Kethri'nin yolculuğu:** Bir konuşma sonucunda Kethri yol açılınca manastırdan ayrılacağını söylüyor. Ayrılık oyunda uygulanırsa görev ondan önce bitmeli.
4. **Mevsim:** Sazlık'taki yuva ve yumurtalar kışın garip durur. Görev ilkbahar veya yaza bağlanabilir.
5. **Yan kişiler:** Tuz Yolu'nda Nyra, Mercan Köprüleri'nde Vaeris anılıyor. İkisi de mevcut kişi, yeni kişi eklenmedi.
6. **Enver Aldren:** Hiçbir göreve gerekmediği için metinlerde geçmiyor.
7. **Ekranda görünüm:** Satır kayması ve düğme genişliği oyunda denenmedi.
