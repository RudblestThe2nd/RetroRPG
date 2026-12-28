# Oynanabilir durum ve tasarım sınırı

**27 Aralık 2026 · Etkin iş** — [Han ilanları ve yan görev anlatımı](gorev-anlatimi/CLAUDE.md). Önce bu görev dosyasını ve [kaynak haritasını](gorev-anlatimi/KAYNAKLAR.md) oku. Önceki işler bu tur için talimat değildir.

## Şu anda korunacak akış

- Yeni oyun → kimlik → ırk → sınıf ve alt sınıf → yedi aşamalı geçmiş → üç puan → özet → hikâye seçimi → V19 (212 kare) → kervan prologu. Üç hikâye yuvasından ana senaryo etkin. Metinler Türkçe.
- Yeşilgeçit hanındaki tanıklar, kervan enkazı ve Kızılburç arşivinden sonra üç Yol Taşı serbest sırada. Arşivde başarısızlık alternatif yolu açık bırakmalı. Gök Taşı’nda muhafızla savaşı seçmek taşı uyandırmaz. Zaferde uyanış bir kez oynar, kaçışta seçenekler geri gelir.
- Mor bölge ve kule erişimi hikâye durumuna bağlı. İlk Vaelor karşılaşmasındaki zorunlu yenilgi ölüm ekranına gitmez. Kalpaklı Süvari, Kaderbozan, dönüş ve gerçek dövüş sırasını koru. Son savaşta normal ölüm mümkün.
- [EndingRules.cs](../src/RetroRpg.Core/Story/EndingRules.cs) dört finali belirler. Paylaştırma için iki uzlaşmacı taş kararı ve `swamp`, `mountain`, `desert` grubundan en az iki bölgede 2 veya üstü güven gerekir. Diğer güvenleri bu sayıya katma.
- Harita açık. Rota patika üzerinden seçilip onaylanır. Piyon yolu izler. Düşman ve tehlike katmanlarını açma. Hareket sırasında `Pass`, rota bitince `Arrive`, ÇEVREYİ ARA ile `Search` ve uygun ertelenmiş hedefler devreye girer.
- Savaş sıra tabanlı ve sade d20 esaslı. Karakter üstüne can barı koyma. Ön sıra, arka sıra ve menzil kurallarını koru. Kaçış, eşya, savunma, saldırı ve tur bitirme ayrı eylemler. Var olan yaralı pozları, ıska, ses ve ekipman tutuşu görsel geri bildirim sağlar.

## Bölgeler

[FrontierRegion.All](../src/RetroRpg.Core/World/FrontierRegion.cs) altında 13 bölge tanımlı. Aşağıdaki yedisinin Core/Story altında ayrı görev kodu var. Ayrıca Son Un Arabası için `FlourCartQuest.cs` bulunur.

| Bölge | Merkez | Görev ve mekanik dosyası | Kontrol |
|---|---|---|---|
| Arduvaz Ocakları | -24, -13 | SlateMines.cs, MineBells.cs | --slate-mines |
| Kül Yaylası | -7, -12 | AshHighlands.cs, AshRoutes.cs | --ash-highlands |
| Buzul Manastırı | 23, -12 | GlacierMonastery.cs, PostDesk.cs | --glacier |
| Ayazçam Geçidi | 41, -12 | FrostpinePass.cs, SledRun.cs | --frostpine |
| Fenerli Maden | -32, -6 | LanternSpur.cs, MirrorBoard.cs | --lantern |
| Akhuş Geçidi | -33, 1 | BirchFord.cs | --birch |
| Saz Bentleri | -34, 7 | BellQuest.cs | --bell |

Diğer merkezler Yel Değirmeni Ovası (36,-4), Kehribar Vahası (30,7), Kökler Deltası (-35,14), Mercan Köprüleri (-12,14), Fener Koyu (8,14) ve Kızıl Su Kemeri (26,12). Yeni içerik talebi gelirse bunların mevcut yerleşimlerini, bağlantılarını ve tasarım metnini kontrol et. Bu liste otomatik görev ataması sayılmaz.

### Suyun Altındaki Çan örneği

Han → KAYIP BALIKÇILAR → `bell-notice` → `side-drowned-bell` → değirmen → Küçük İskele (-37,9) → dönüş. `bell-chair` ardından `bell-mill` gelir. İki gece dinlenme, iskele adları ve kapalı değirmenin azık fiyatlarına etkisi gibi sonuçları `BellQuest` yönetir. `assets/final-production-v6/story/cinematics/saz-bentleri/v2` kullanılır. Görevi sıfırdan oluşturma.

## Hikâye eklenirken

- [Görevler ve itibar](../documents/GOREVLER_VE_ITIBAR.md) oyun tasarımı için ana başvuru. 4. bölüm Y01–Y11, 7–11 yan görevler, 13–14 kişisel geçmişler, 16 karşılaşmalar, 18 olay ve zar cetveli, 19 kabul testleri. Her kararı uygulamadan önce koddaki karşılığını kontrol et.
- [Evren](../documents/EVRENIN_HIKAYESI.md), [oyuncu geçmişi](../documents/OYUNCUNUN_HIKAYESI_VE_KISISEL_GOREVLER.md), [yan görevler](../documents/YAN_GOREVLER_VE_AILE_HIKAYELERI.md), [sinematikler](../documents/SINEMATIKLER_VE_SANAT_YONETIMI.md) ve [genel hikâye](../documents/HIKAYE_VE_SINEMATIKLER.md) aynı olayları farklı ayrıntıda işler. Güncel kullanıcı kararı eski anlatımı geçersiz kılabilir.
- 1460 Kızıl Gece, 1469 düello, 1800 oyuncunun dönemi. Enver Aldren ve Gorak Demirkıran eski silah arkadaşları. Gorak kişisel meselesi savaşa dönüşmesin diye tahtı bırakır. Üçüncü kişi düelloya tanık olmaz. Oyuncu bu geçmişi Gorak’ın gizli çadırındaki defterden öğrenir. Olayı başlangıçta açma. Gorak Enver’i gömer ve son kampına gider. Y10 düello, Y11 son kamp ayrımını koru.
- Yeni yan görevler kalıcı ve anlaşılır sonuçlar doğurmalı. Ödül, fiyat, güven, yeni diyalog, yol veya harita etkisini kayıt ve tekrar ziyaretle doğrula. Örneğin orman yangını kapsamlı bir dünya değişikliği tasarımıdır. Kullanıcı bu konuyu açmadan haritayı değiştirme.
