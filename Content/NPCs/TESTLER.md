# Testler

Bu senaryolar JSON dosyaları üzerinde bir betikle oynatıldı. **Oyunun içinde denenmedi**, çünkü motor bağlantısı henüz yok. “Kayıt sonrası” satırları, anılar yüklenmiş sayılarak denendi. Gerçek kayıt ve yükleme sınanmadı.

## Marta’nın beş durumu

| No | Başlangıç | Seçim | Beklenen sonuç | Tekrar ziyaret ve kayıt sonrası |
|---|---|---|---|---|
| E1 | `waiting` | “Unun başına ne geldi?” | `teklif`, ardından `offer_flour` | Görev alınmadıysa `teklif-yine` açılır, teklif yine alınabilir. |
| E2 | `active` | “Daha belli bir şey yok.” | `yolda` → `yolda-bekle`. Peşin teşekkür ya da suçlama yok. | Un gelene kadar `yolda` |
| E3 | `bread` | “Ne pişirdin?” | `acik`, ardından `open_bakery` | Tess kararı verildiyse `naz-sonuc` |
| E4 | `closed` + `sponsor` | “Yapılacak bir iş var mı?” → iğne, zar başarılı | `kapali` → `kapali-is` → `dikis-iyi`, `cuval-iyi` yazılır | `kapali-iyi` |
| E4b | Aynı, zar başarısız | “Tutuyorum, konuşmuyorum.” | `dikis-kotu`, `cuval-ip` yazılır | `kapali-ip` |
| E4c | Aynı | Özür dile | `kapali-ozur`, `ozur` yazılır | Aynı özür yeniden çıkmaz, yerine “Özrüm hâlâ rafta mı?” gelir. |
| E5 | `bread` + `sponsor` | İki sofra | `iki-sofra`. Yolda pay sorulduysa ek seçenek çıkar. | `naz-sonuc` içinde kışla sorusu da açılır. |

**İkinci yük yoldayken kefillik.** `active` + `sponsor` ile `yolda-kefil` açılır. Marta fırının kapandığını söylemez, teşekkür de etmez. Yalnız `sponsor` gören hiçbir giriş yoktur.

## Marta ve Tess

| Başlangıç | Seçim | Sonuç |
|---|---|---|
| `bread` | “Bugün küreği ona ver.” (Karizma 12, başarısız) | `naz-hayir`, `naz-bekler`. O konuşmada ikinci deneme yok. |
| `bread` + `naz-bekler` | “Kürek onda dursun, sen yanında dur.” | `naz-evet`, `naz-kurek` |
| `bread` + `kurek-sirri` | “Sapa beşinci adı kazımanın vakti geldi.” | Zarsız `naz-evet`. Bilgi yolu. |
| `naz-kurek` | Tekrar ziyaret | `naz-sonuc` |

## Sırlar

| Sır | İlk ziyaret | Sonraki ziyaret | Kalıcı sonuç |
|---|---|---|---|
| Marta’nın sildiği borç | Bilgelik 12 başarısız → `centik-kacamak` | Greta’nın para vermediğini söyle → `centik` | “Greta nasıl?” seçeneği açılır. |
| Vark’ın hanı | Bilgelik 12 başarısız → `kup-kacti` | Küpü sor → `kup` → mektup | `kup-mektup` girişi |
| Tilda’nın sırası | Bilgelik 11 başarılı → `sira` → itiraf | `itiraf-sonuc` | Un gelirse `acik-itiraf`, fırın kapanırsa `kapali-itiraf` |
| Tovin’in terazisi | Korkutma, Güç 14 başarısız → `sir-guldu` | Eski ağırlığı sor → `sir` | İlan edilirse `acikladi` |
| Neyra’nın taşı | Dayanıklılık 12 başarısız → `nefes-bitti` | Taşı sor → `tas` → kapalı bırak | `tas-kapali`. Sonradan açılabilir. |

17 yerleşimin kişilerinde de aynı kural geçer. Zarın ya da ilk nazik sorunun ardından kaçamak cevap gelir, sır en erken sonraki konuşmada açılır. Sabine’de ayrıca iki adımlı, zarsız bir bilgi yolu vardır.

## Un haberi

| Başlangıç | Beklenen | Tekrar |
|---|---|---|
| Hancı, `bread` + `sponsor` | `haber-iki` | `un-haberi` yazıldıktan sonra `yine` |
| Hancı, `closed` | `haber-kapali` → “Un benim yanımda gitti kaleye.” → `haber-agir` | `yine` |

Haber, kişinin kendi kararından önce ve yalnız bir kere söylenir. Oyuncu bu kişiyle un işi bittikten sonra tanışırsa önce tanışma, sonraki ziyarette haber gelir.

## Gece erişimi

| Kişi | Gece yeri | Denenecek durum |
|---|---|---|
| Marta, `bread` | `bakery` | Kapı gece kilitlenecekse konuşma da kapanmalı. |
| Marta, `closed` | `square` | Kapalı fırının içinde asla görünmemeli. |
| Marta, `waiting` | `inn` | Görev günün 24 saati alınabilmeli. |
| Tilda | `07-02` (00–05), `inn` (18–24) | Gece ambara girilemiyorsa akşam handa bulunur. |
| Ilvane | `healer` | Tedavi hizmeti gece de sürmeli. |
| Dokuz sınır yerleşimi | Oda ya da ev | Buralarda han hizmeti yok, kişi yalnız o odanın kapısı açılıyorsa bulunur. |

## Kendi denetimim

Bütün girişler, seçenekler, zar sonuçları ve anı birikimleri gezildi. Un durumu “bekliyor → yolda → sonuç” sırasıyla ilerletildi.

- Ulaşılamayan düğüm, seçenek ya da giriş yok.
- Seçeneksiz kalan düğüm yok. Her düğümde koşulsuz bir seçenek var, her düğümden çıkışa varılıyor.
- Hiçbir başarısız zar, aynı konuşmada başarının sonucunu vermiyor.
- Verilmiş karar yeniden sorulmuyor. Bazı yumuşak kararlar sonradan açık itirafa dönebilir, tersi olmaz.
- Yazılan her anı en az bir koşulda okunuyor.
- Aynı metni taşıyan iki düğüm yok.
- Vaelor, Kalpaklı Süvari, Elenor’un sağ oluşu, 1469 düellosu, Seralyth, Kaelthar, Saren, Marcus ve hatırlanan yedi kişinin adı hiçbir diyalogda geçmiyor. Bu tarama ad üzerinden yapıldı.
