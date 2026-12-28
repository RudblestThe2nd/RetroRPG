# Zanaat avluları, taslak raporu

17 yerleşim, 17 iş, 34 seçim. Yeşilgeçit kapsam dışında. Metinler `crafts.json` içinde, denetim `dogrula.mjs` içinde. Kod, mevcut içerik, görsel, kuyruk ve Git değişmedi.

## Oyundaki karşılığı

Çalışma sırasında kodda bir avlu ekranı olduğunu gördüm (`src/RetroRpg.Game/Screens/RegionalCourtyard.cs` ve `RegionalCraft.cs`). Oradaki alanlar taslakla bire bir eşleşiyor.

| `crafts.json` | `RegionalCraft` |
|---|---|
| `observation` | `Detail` |
| `choices[0]` label, result, revisit | `First`, `FirstResult`, `FirstMemory` |
| `choices[1]` label, result, revisit | `Second`, `SecondResult`, `SecondMemory` |

Avlu başlığı (`Title`) istenen alanlar arasında yoktu, koddaki başlıklar kalabilir. Koddaki metinlere dokunmadım. Taslak onların yerine geçerse bütün işler değişir.

## İşler ve yerlinin programı

Saatler, yerlinin bu işe en uygun olduğu aralık. Avlu ise 06.00–18.00 arasında açık.

| Yerleşim | Yerli | İş | Saat ve yer | İki sonucun farkı |
|---|---|---|---|---|
| citadel | Agnes Ward | Aşınan kaput dirseği | 12–18, mahalle mutfağı | Görünmeyen yama, sert ama dayanıklı yama |
| windmill | Toran Bakırsap | Çatlak toynak | 06–12, eski ocaklar | Bugün yola çıkar, bir gece dinlenir |
| birch | Merrin Çıkın | Yaş huş dalı | 06–12, Oyuk ağaç | İki kepçe, kaymayan bıçak sapı |
| amber | Sabine Marr | Ağzı dalgalı kâse | 06–12, bakırcı | Büyük kâse, çocuk kâsesi |
| roots | Liora Köksaran | Kapıya uzanan lif | 06–12, İlk Kök | Yavaş ve kendiliğinden, hızlı ama her gün bakım ister |
| reeds | Erlin Sazdamar | Balık sepetine kapak | 12–18, iskelenin kuru yanı | Ağır ve gölgeli, hafif ama ıslatmak gerekir |
| port | Cora Vael | Uçuşan kayık izinleri | 06–12, rıhtım gişesi | Kuru ama yavaş, hızlı ama köşesi ıslanır |
| salt | Vashar Sekizyol | Çatlak tuz kalıbı | 06–12, tuz revakı | İki denk yük, bütün ama ağır kalıp |
| slate | Zorka Taşomuz | Kayan fren takozu | 06–13, vagon hattı | Gürültülü uyarı, sessiz fren ve kupa |
| ash | Ivara Közal | Küllü kundak bezleri | 06–12, meydan | Yumuşak ama kuruması beklenir, hazır ama sert |
| glacier | Kethri Ruhan | Buzlu basamak | 06–12, avlu | Tutunacak kar duvarı, geniş ama isli yol |
| frost | Borga Taşyolu | Devrilen işaret taşı | 06–13, patika | Eski yerinde sağlam, yeni yerinde çift taş |
| lantern | Brindle Zemberek | Hep sola dönen köstebek | 06–13, oyuncakçı | Düz ve yavaş, kenarda geri dönen |
| weir | Nell Reed | Yılan balığı sepeti | 12–18, bent kıyısı | Yavru kaçar, sepet dolar ve yavru elle seçilir |
| coral | Neyra | Suyu süzmeyen dalış sepeti | 06–12, iskele başı | Hafif ama küçük midye düşer, eksiksiz ama emekli |
| bay | Rhogar Ocaklı | Adsız levha için taş | 12–18, sahil | İçeriye ince taş, dışarıya kalın taş |
| aqueduct | Dorna Suyolu | Gıcırdayan pirinç başlık | 13–18, dağıtım odası | Su kısa süre kesilir, kesilmez ama başlık ağırlaşır |

## Aynı halk, başka hayat

- **Ejderdoğan.** Toran bozkırda canlı bir hayvanla ve yolcunun acelesiyle uğraşır. Rhogar deniz kıyısında kimsenin henüz istemediği bir taşı bekler.
- **İnsan.** Agnes surda aşınan asker kumaşını onarır. Sabine çölde bir yudum suyun hesabını yapar. Nell bataklıkta sazın gözünü balığa göre ayarlar.
- **Elf.** Liora bir lifin yön değiştirmesini günlerce bekler. Erlin balık bozulmadan önce kapak yetiştirir.
- **Cüce.** Borga donan toprağın üstünde taşı oturtur. Dorna sıcak pirincin içindeki kumu kulağıyla bulur.
- **Tiefling.** Vashar kervan yükünü dengeler ve alıcının tarafını tutar. Ivara volkan külünü bebekten uzak tutar.

## Durumlar

- **Kül Yaylası tahliyesi.** Metin ev, okul, ocak ya da sokak adı vermez. Tahliyeden sonra program Ivara’yı gün boyu meydana alır (`Residents.cs`). Ekranda ise tahliyeden sonra atölyeye girilemiyor, iş o hâlde hiç görünmez. Tahliyede de oynanması isteniyorsa karar kod tarafında.
- **Saz Bentleri.** İş çarktan, undan ve su seviyesinden bağımsız. Çark dursa da dönse de metin doğru kalır.
- Hiçbir metin ödül, para, itibar ya da görev başlangıcı vermez. Yerlilerin sırları ve görevlerin sonuçları geçmez.
- Yeni kişi adı yok. Metinlerde yalnız mevcut yerliler, Bram ve Dorna’nın katırı Çakıl geçer.

## Doğrulama

`node Content/RegionalDraft/dogrula.mjs`

```
Yerleşim: 17/17
Seçim: 34/34
Gerçek NPC eşleşmesi: 17/17
Bozuk örnek yakalandı: 21/21
SONUÇ: GEÇTİ, 0 hata
```

Betik ayrıca şunlara bakar: sırları ele verecek sözcükler, tanınmayan adlar, kaynak dosyalar, programdaki saat ve yer, konuşma düğümleri. Sır denetimi sözcük listesiyle çalışır, imayı yakalayamaz. İma için metinleri baştan sona ayrıca okudum.

Yazıların sığmasını oyunun yazı tipiyle, avlu panelinin 714 × 102 ölçüsünde hesapladım. 85 metin hem normal hem okuma yazısında en büyük boyda sığıyor. 34 düğme etiketi büyük harfle 244 pikselin altında, düğmenin genişliği 260. Bu, ayrı bir ölçümdü ve betiğin parçası değil. Oyunu açıp ekranda denemedim.

## Şüpheli noktalar

1. **Yerlinin iki yerde görünmesi.** Avlu ekranı yerliyi 06–18 arasında hep atölyede çiziyor. Programa göre günün yarısında başka yerde. Tablodaki saatler dışında yerliyi çizmemek ya da işi kapatmak bunu çözer. Metinlere bina adı yazmadım, bu yüzden iki çözüme de uyarlar.
2. **Eski kayıtlar.** Seçim `craft:<yerleşim>` altında `first` ya da `second` olarak saklanıyor. Koddaki eski işi yapmış bir kayıt, taslaktaki başka bir işin hatırlama sözünü görür. Yeni bir anahtar adı gerekebilir.
3. **Hatırlama sözü çok erken gelebilir.** Atölyeden çıkıp hemen dönünce de `revisit` okunuyor. Kuruyan dal, çalınan halka gibi sözler en az bir gün geçince daha doğru durur.
4. **Kim konuşuyor?** Koddaki hatırlama metinleri anlatıcının sesiyle. Taslakta istenen kısa replik olduğu için yerlinin kendi sesiyle ve tırnaksız. Panelde adını göstermek iyi olur.
5. **Atölye başlıkları.** Fenerli Maden ve Saz Bentleri başlıkları yeni işlere uyuyor. Kül Yaylası’nda “Köz evi”, Kızıl Su Kemeri’nde “Su ölçüm evi” başlığı işle gevşek bağlı.
6. **Saz Bentleri’nde çark.** Harita çizimi ile `bell:closed` durumunun metni önceki okumamda uyuşmuyordu. Yeni `RegionalLife.WheelStopped` ikisini birlikte ele alıyor. Metinleri etkilemez.
7. **Adlar.** Vaha Pazarı ile Kehribar Vahası aynı yer için kullanılıyor. `08-17` odası bir yerde Mira’nın sığınağı, programda yalnız sığınak. İkisini de metne koymadım.
