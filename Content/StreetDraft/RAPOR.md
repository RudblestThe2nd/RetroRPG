# Sokak sohbetleri

[talks.json](talks.json) içinde 91 kayıt var. 17 bölgenin her birinde 3 daily, 1 first ve 1 second, Yeşilgeçit’te her çift için 2 daily bulunuyor. Yalnız bu klasöre yazıldı.

## Doğrulama

`node Content/StreetDraft/dogrula.mjs`

```
Kayıt            91/91
Yerleşim         18/18
Tür              daily 57/57, first 17/17, second 17/17
Eşsiz id         91/91
Replik           368, en uzunu 43/48 karakter
Konuşmacı        39/39 gerçek kişi
Karar kaynağı    34/34
Bozuk örnek      24/24 yakalandı

SONUÇ: GEÇTİ, 0 hata
```

Betik ayrıca alan adlarını, id biçimini, konuşma sırasını, yinelenen ve mevcut diyaloglardan alınmış replikleri, tanınmayan adları denetler. Sır ve zaman denetimi sözcük listesine dayanır. İma yakalamaz, bu yüzden metinler ayrıca baştan sona okundu.

Bütün replikler konuşma kutusunun 470 × 72 piksellik alanında oyun yazı tipiyle ve okunaklı yazı tipiyle ayrıca ölçüldü. Taşan yok.

## Kararlar

Seçim metinleri `Content/Dialogues/<yerleşim>-yoldas.json`, ustanın duyduğu haber `Content/Social/09-NEIGHBOURS.json` ile karşılaştırıldı.

| Yerleşim | Çift | first | second |
|---|---|---|---|
| Yelhisar | Toran, Varesh | Deriyi avucuna sar, parmakların açık kalsın. → `windmill-avucluk` | Değirmenin vuruşları arasında mırıldan. → `windmill-ninni` |
| Kızılburç | Agnes, Orren | Keçeyi askıya dik. Tarafını kendileri seçsin. → `citadel-aski-tokasi` | Delikleri alayın kırmızı şeridiyle kapat. → `citadel-kirmizi-serit` |
| Akhuş Köyü | Merrin, Pella | Çorbaya batırıp ilk tabağı geline ver. → `birch-gelinin-kasiklari` | Çocuklar kapıda yolculara dağıtsın. → `birch-kucuk-ascilar` |
| Vaha Pazarı | Sabine, Neris | Küçüğünküne iki kez vur. → `amber-iki-vurus` | Aynı anda çağır, suyu iki tasa böl. → `amber-iki-tas` |
| Kökiskele | Liora, Sylven | Farklı renklerle örüp örneği yanına ver. → `roots-renkli-dugum` | Onu öğretmen yap. Düğümü sana öğretsin. → `roots-ucuncu-yanlis` |
| Sazlık Köyü | Erlin, Maelis | Uzun notayı tek başına çal. → `reeds-uzun-nota` | Mezat açılınca ilk çağrıyı sen yap. → `reeds-sekizinci-kayik` |
| Altın Liman | Cora, Cael | Martı yaz. Kayığın sicilini de ekle. → `port-tasit-hanesi` | İki kıyıyı da yaz, araya rotanı çiz. → `port-duvardaki-rota` |
| Tuz Yolu | Vashar, Veyra | Su dağıtma işini ona ver, ilk tadı o alsın. → `salt-kucuk-sucu` | Kervanı bu kez arkadan başlayarak sula. → `salt-sondan-sulama` |
| Arduvaz | Zorka, Brakka | Bir tahtaya çentiklerin eşini çıkar. → `slate-komur-izi` | Ortak vagon durağına takmayı öner. → `slate-kaskli-olcu` |
| Kül Yaylası | Ivara, Rhez | İkinciyi de aynı sesle yap. Renkleri ayrı kalsın. → `ash-ayni-tikirti` | Tek boncuğu iki beşiğin arasına asın. → `ash-besik-ipi` |
| Buzul Manastırı | Kethri, Zhevi | Yarısını ters çevir, dikişleri dışarıda kalsın. → `glacier-ters-eldiven` | İkişer kişilik odun sırası kur. Herkes sağdan tutsun. → `glacier-iki-kisi-odun` |
| Ayazçam | Borga, Dorrik | Halkayı kendi kütüğünün üstüne bırak. → `frost-bakir-halka` | Sabah aşağıda bekle. Yolu o açsın. → `frost-ikinci-sira` |
| Fenerli Maden | Brindle, Pivvik | Kurma yayı boşalırken kanatları açıp kilitle. → `lantern-omuzdaki-kus` | Dönüş yoluna bir tünek as. → `lantern-tunekteki-kuslar` |
| Saz Bentleri | Nell, Odel | Sazlığa geri bırak. → `weir-davulcu-gitti` | Sepeti kıyıdan uzak tut, işaret bitince aç. → `weir-ucuncu-vurus` |
| Mercan Köprüleri | Neyra, Nyssara | Pencereyi seyir işareti olarak kaydet. → `coral-isikli-pencere` | Bir tanık daha bekle. Sayfayı açık bırak. → `coral-yuzen-kandil` |
| Fener Koyu | Rhogar, Khorren | Yalnız koya bakan cama siper tak. → `bay-kendi-golgesi` | Kayığa kapalı bir el feneri gönder. → `bay-kapaktaki-igne` |
| Kızıl Su Kemeri | Dorna, Veldra | Yola bir suluk koy, ortak paydan ölç. → `aqueduct-kizgin-kaz` | İki uçta da suyu bakır ölçüyle sayın. → `aqueduct-kucuk-olcucu` |

## Yazarken gözetilenler

- Günlük sohbetler yoldaşın karar konusuna değinmez. Karardan önce de sonra da duyulabilir.
- Ustaların sırları ve bu sırların sonuçları anılmaz.
- Kül Yaylası’nda dağ, ocak ve yayla geçmez. Saz Bentleri’nde çark, su seviyesi ve o an çalışan sepet geçmez. İkisi de bölge değiştikten sonra geçerli kalır.
- Yeşilgeçit’te un, ekmek ve fırın geçmez. Fırın kapalıyken de açıkken de uyar.
- Pilot nal şakası kullanılmadı.

## Eksikler ve şüpheli noktalar

1. Oyun açılmadı, derleme yapılmadı. Sohbetler ekranda ve sesle denenmedi.
2. Usta haberi duyunca `StreetTalk.Condition` artık yalnız first ya da second döndürüyor. Bu türden birer kayıt olduğu için o yerleşimde üç daily bir daha çıkmıyor, hep aynı sohbet duyuluyor. Metinler tekrara uygun yazıldı. Çeşit istenirse motor haberden birkaç gün sonra daily havuzuna dönebilir.
3. Marta ile Tilda’nın profilinde öğütme sırası yüzünden konuşmadıkları yazıyor. Sözleşme bu çift için sohbet istediğinden iki kısa, iğneli konuşma yazıldı. Sıra tahtası anılmadı.
4. `ash-esneyen-usta` ve `ash-tencere`, Rhez’i Ivara’nın doğurttuğunu varsayar. Profillerde bunu doğrulayan ya da yalanlayan bir bilgi yok.
5. `birch-borek-payi`, Merrin’in Pella’dan küçük olduğunu söyler. Yaşları kaynaklarda yok.
