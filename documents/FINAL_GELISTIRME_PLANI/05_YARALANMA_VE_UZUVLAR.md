# 05 • Yaralanma ve uzuv sistemi

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](04_LONCALAR_VE_SIYASI_GRUPLAR.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Ağır bir darbenin etkisi dinlenme ve tedavi kararına kadar sürebilsin. Sıradan her isabet kalıcı sakatlık yaratmasın. Uzuv sistemi işlev kaybı ve iyileşme üzerinden çalışsın. Kalıcı uzuv kaybı ekleme.

## Uygula

1. Combat/CombatService.cs, StatusEffect.cs, ICombatant.cs, Characters/PlayerCharacter.cs, Game/BattleWounds.cs ve InjuredPose.cs dosyalarını incele. Mevcut can yüzdesine bağlı görünüşü, savaş içi geçici etkileri ve savaş sonrası yaralanmayı ayır. Tek kanamayı iki ayrı sistemden uygulama.
2. Ağır darbe, kritik isabet ve düşme gibi doğrulanmış sonuçlar için ortak tetikleyici belirle. Iska, engellenmiş hasar, sunum karesi ve ekran tekrarından yara doğmasın. Aynı bölgede birden çok yara varsa şiddeti güncelle, sınırsız ceza biriktirme.
3. Kol yarası ağır silahları, bacak kaçışı ve yürüyüşü, kaburga dayanıklılığı, göz menzilli isabeti etkilesin. Derin yara ilk yardım gerektirsin. İyileşmiş yüz izi isteğe bağlı bir konuşma ayrıntısı olabilir. Bunları yeni bir karakter editörüne dönüştürme.
4. Yara, şiddet, kaynağı, kalan süre, net ceza ve tedavi yolunu mevcut karakter ve kamp ekranlarında göster. Kullanılamayan ekipmanı silme. Geçerli alternatif sun. Hem silah değiştirme hem yükleme sonrasında özellikler asıl değerlerden yeniden hesaplansın.
5. Sargı, kamp bakımı, şifacı ve uygun dinlenmeyi birbirine bağla. Gerçek malzemeyi bir kere tüket. Parasız karakter de iyileşebilsin. Güvenli bölgede kontrolsüz ölüm veya yol alamama döngüsü oluşturma.
6. Vaelor’un ilk darbesi ve Süvari’nin diriltmesi senaryoya bağlı kalsın. Kaderbozan’ın ölümcül darbeyi karşılaması, gerçek ölüm ve kaçış hasarıyla çakışmayı önle. Mevcut düşman yaralı çizimlerini koru.

## Kabul

- Sabit zarlarla ıskayı, normal hasarı, ağır yarayı, aynı yarayı tekrar almayı, tedaviyi ve tam iyileşmeyi ölç.
- Yaralıyken silah değiştirme, kayıt yükleme, kaçış ve kamp sonrası gösterilen değerle gerçek hesabı karşılaştır. Can sıfır, tek can ve tam can sınırlarını dene.
- --wounds, --formation ve --combat-motion çıktılarında yön, tutuş ve yaralı pozlarını kontrol et. Karakterlerin fazladan uzvu veya iki kez çizilen silahı olmasın.

## Çalışma kaydı

- Durum — Tamam (bağımsız kabul sonrası)
- Başlangıç durumu ve mevcut kod — Aşama 04 kabul kaydı doğrulandı. Derleme 0 uyarı, 0 hata, testler 241/241. Can yüzdesine bağlı yaralı pozlar ile kanama, zehir gibi savaş içi durumlar vardı. Savaştan sonra süren yara, sargı ve yara tedavisi yoktu.
- Son doğrulanan adım ve değişen dosyalar — Altı uygulama maddesi de bağlandı.
  - Yeni: `Characters/Injuries.cs` (yara, tetikleyici, cezalar), `World/Camp.Wounds.cs` (kamp bakımı, şifacı), `Screens/CombatScreen.Injuries.cs` ve `InjuryChecks.cs` (`--injuries` kipi), `tests/InjuryTests.cs`, `tests/InjuryReport.cs` (`--injury-sim`).
  - Bağlantılar: `CombatService`, `DiceRoll`, `ClassPower`, `PlayerCharacter`, `Item`, `ShopCatalog`, `WeaponTechnique`, `SaveModels`, `GameSession`, `StoryConsequence`, `WorldEncounter`, `EncounterChoice`, `Residents`, `LivingActions`, `Factions`, `Camp`, `Camp.Night`, `Inn`, `06-ECONOMY.json`; savaş, çanta, karakter, kamp, yerleşim, konum, han, harita ve karşılaşma ekranları; `RANDOM_ENCOUNTERS.md`.
- Alınan kararlar ve kayıt uyumluluğu —

| Bölge | Hafif ya da sarılı | Derin | Oyuncunun seçeneği |
|---|---|---|---|
| Kol | Büyük Kılıç ve Savaş Çekici isabeti −2 | −4 | Hafif silaha geç ya da silahı bırak (1 tur) |
| Göz | Arbalet ve menzilli güç isabeti −2 | −4 | Yakın silah |
| Bacak | Kaçış zarı −2, her 5. bölgede +1 saat | −4, her 3. bölgede | Kayık, dinlenme |
| Kaburga | Dayanıklılık ve kaçış zarı −2, Savun’da AC −1 | −4, AC −1 | Sargı, geri çekilme |

  - **Tetikleyici** tektir: `CombatService.Attack` içinde çözülmüş isabet. Kritik ya da tek darbede canın %40’ı (en az 7) hafif, ikisi birden derin yara açar. Savunurken yara bir derece hafifler. Bölgeyi atılmış iki zar belirler, yeni zar atılmaz.
  - **Yara açmayanlar**: ıska, blok, kanama ve zehir hasarı, kaçış yorgunluğu, hikâye bedeli, ölümcül darbe, Kaderbozan’ın durdurduğu darbe, Kaderin Hükmü.
  - **Düşme**: İp Köprü’yü koşarak geçmek bacak, maden asansörünün frenini bırakmak kaburga yarası açar. İkisi de seçimden önce yazılır.
  - **Birikme yok**: aynı bölge derinleşir ya da sargısı açılır. En çok iki bölge yaralanır. Bacak ve kaburga aynı zarda toplanmaz, ağır olan geçer.
  - **Ayrım**: yaralı çizimler hâlâ yalnız can yüzdesinden gelir. Derin yara kanama başlatmaz. Yaranın cezası temas karesinden önce panelde görünmez.
  - **İyileşme**: hafif yara 24, sarılmış derin yara 48 saat. Tam uyku geçen saate 16 saat ekler, ateşsiz soğukta 8. Bir gece hafif, iki gece sarılı derin yarayı kapatır. Derin yara sarılmadan iyileşmez.
  - **Tedavi**: Temiz Sargı (5 altın, savaşta 1 tur, kampta hemen), Şifalı Ot (1 saat, süre 24 saat kısalır), gömlek şeridi (bedava, ateşte 1, ateşsiz 2 saat), şifacı ve tapınak (6 ya da 12 altın, anında). Fayda etmeyecekse sargı harcanmaz.
  - **Ekipman** silinmez, kilitlenmez. Ceza niteliğe yazılmaz, her okumada asıl değerden hesaplanır.
  - Süvari’nin diriltmesi ve canı tamamen dolduran hikâye sahneleri yaraları da kapatır.
  - İyileşen derin göz yarası ince bir iz bırakır. İz yalnız kampta, ateş başında anılır.
  - SaveVersion 5 kaldı. Yaralar isteğe bağlı iki alandır, eski kayıt yarasız açılır, bozuk değerler sınırlanır.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - `dotnet build -c Release` 0 uyarı, 0 hata. Testler 262/262 (241 eski, 21 yeni), altı parçada: `-- --shard 1/6` … `6/6`.
  - Denge (`-- --injury-sim <dosya>`, 16 eşleşme, her biri 4000 dövüş, oyuncu hiç savunmuyor): dövüşlerin %3,8–19,9’undan yaralı, %0,6–5’inden derin yaralı çıkılıyor. Kazanma oranı en çok 1 puan düşüyor.
  - Son sürümle temiz biten kipler: `--injuries` 48, `--wounds` 12, `--formation` 3, `--combat-motion` 84, `--dodge` 48, `--battle-art` 67, `--support-actions` 52, `--camp` 108, `--law` 161, `--guilds` 133, `--roots` 77, `--roads` 227, `--inn-qa` 39, `--screenshots` 93, `--towns-qa` 354, `--street-qa` 109, `--fear-respect-qa` 142, `--disputes-qa` 489, `--ledger-qa` 50 görüntü. Çıkış kodu 0, taşan metin ve eksik görsel yok.
  - `--wounds`, `--formation` ve `--combat-motion` görüntülerinde yön ve tutuş doğru, fazladan uzuv ya da ikinci silah yok.
  - `--battle-art` geliştirme sırasında boş durum yazısından doğan bir çizim hatası yakaladı, düzeltildi. Denetim kiplerindeki hata artık pencere açmadan `failure.log` dosyasına yazılır.
  - Bir denetim denemesinde eski EXE yeni kipi tanımayıp oyunu normal açtı ve kapatıldı. Gerçek kayıt klasörü bundan sonra ve son koşuların ardından karşılaştırıldı, değişmemiş.
- Oyunda nasıl denenir —
  1. Pazardan Temiz Sargı ve Hançer al, Büyük Kılıç kuşan. KARAKTER → YARALAR yaranın nasıl açıldığını ve eşiği yazar.
  2. Yara alana kadar dövüş. Kol yarasında SALDIR penceresi cezayı ve YEDEK SİLAH düğmesini gösterir. EŞYA içinden sargıyı kullan.
  3. Bacak ya da kaburga yarasıyla KAÇ’a bak, gereken zar yükselir. Bacak yarasıyla haritada rota seç, eklenen saat yazar.
  4. Kaydet, yükle, KARAKTER’de değerlerin aynı kaldığına bak.
  5. KAMP → YARALAR’da derin yarayı şeritle sar, GECEYİ GEÇİR’de kalan süreyi gör, uyu. Aynı yarayı şifacıda altınla da kapatabilirsin.
- Eksik, engel veya devam adımı —
  - Yaralar yalnız oyuncuya işler. Düşmanda bölge yarası ve bölge hedefleme yok.
  - Yaranın kalan süresi savaş ekranındaki durum satırına sığmaz, KARAKTER ve KAMP’ta yazar.
  - Ses kulakla dinlenmedi, sargı mevcut iyileşme sesini kullanıyor. EXE yayımı ve commit yapılmadı.
  - Yeni görsel üretilmedi. Gereken çizimler, hepsi saydam PNG ve yazısız:

| Görsel | Ölçü ve katman | Şimdiki karşılığı |
|---|---|---|
| Temiz Sargı simgesi, rulo bez ve ucu açık şerit | 256×256, `items/item-pack-02/icons/materials` ile aynı kenar payı | Katlı keten simgesi |
| Dört bölge simgesi: kol, bacak, kaburga, göz | 128×128, `combat-indicators/runtime-128` stilinde. Her biri hafif, derin ve sarılı, 12 dosya | Durum satırında yazı |
| Oyuncu bedenlerinde kol sargısı | 256×256, `CharacterArt` bedenlerinin bekleme, saldırı, savunma ve yaralı kareleriyle aynı hizada ayrı katman. Silahın altında, bedenin üstünde | Yok |
| Aynı bedenlerde bacak, gövde ve göz sargısı | Aynı ölçü ve kare hizası, üç ayrı katman | Yok |
| Portrede ince kaş izi | Portre ölçüsünde saydam katman, ırk ve cinsiyete göre hizalı | Yalnız kamp metni |
| Kampta yara sarma karesi, oturan figür | 256×256, kamp figürüyle aynı taban çizgisi | Ayakta bekleyen figür |

- Bağımsız kabul sonucu — Tamam. Düşüşte Kaderbozan ölümcül hasarı karşıladığında artık yara açılmaz. Karşılaşma önizlemesi ile sonuç aynı yara kuralını kullanır. Gereken ham zar kaburga cezasını içerir. Bozuk kayıt satırları atlanır. Bacak iyileşince adım sayacı silinir, aynı yarayla yüklemede korunur.
  - Değişen dosyalar: Injuries.cs, GameSession.cs, EncounterChoice.cs, EncounterScreen.cs, InjuryChecks.cs ve InjuryTests.cs. Üç yeni test ve genişletilen bozuk kayıt testi. Kayıt sürümü değişmedi.
  - Release 0 hata, 0 uyarı. Testler 266/266. --injuries 51, --wounds 12, --formation 3, --combat-motion 84, --camp 153. Çıktılar `C:/Users/VECTUS/AppData/Local/Temp/guild-rest-ec37ad09-e302-4209-ac66-5c44fbf791d9`. Yerel dist/RetroRpg.Game.exe ile --injuries ayrıca 51 görüntü, hata günlüğü yok.
  - Deneme: Maden Asansörü'nde hafif kaburga yarasıyla fren seçiminin derin yara uyarısını, 1 CAN ve kullanılmamış Kaderbozan ile koruma uyarısını kontrol et. Ani Fırtına'da Dayanıklılık zarı kaburga cezasını gösterir. Yukarıdaki özel görsel katmanlar ve sesin kulakla kontrolü açık kalıyor.

Kabulden sonra sıradaki dosya [Silah ustalığı ve savaş teknikleri](06_SILAH_USTALIGI.md).
