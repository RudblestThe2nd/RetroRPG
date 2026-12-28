# Kader Yolları · 06’dan 10’a toplu rapor

**Kime:** Bağımsız kabulü ve EXE yayınını yapan geliştiriciye.
**Kapsam:** Aşama 06 Silah ustalığı ile başlayan bütün işler. Kullanıcı tek dosyada toplanmasını istedi.
**Durum:** 25 Aralık 2026. 06, 07, 08, 09 ve 10 denetime hazır. 09 ile 10 kullanıcının isteğiyle yan yana, ayrı iki çalışma kopyasında yapıldı, sonra asıl projede birleştirilip birlikte denetlendi. Planda 10’un 09’un kabulünden sonra başlaması yazıyordu, sırayı kullanıcı değiştirdi.

Sayı tabloları ve küçük kararlar ilgili aşama dosyasının çalışma kaydındadır. Bu rapor tek başına okunabilir, ayrıntı gerektiğinde oraya bağlanır.

## Önce bunu oku

- **`git clean`, `git reset --hard`, `git checkout .` ve `git stash` çalıştırma.** 06’dan 10’a kadar yapılan işlerin tamamı commit edilmedi, yalnız çalışma klasöründe duruyor. Bu komutlar işi siler ya da yerinden kaldırır.
- **EXE’yi kipsiz başlatma.** Gerçek oyunu ve gerçek kaydı açar. Denetim komutları bölüm 9’da.
- **Kızıl Gece açılışına dokunma.** Görsellerini ve sahnesini kullanıcı kendisi değiştirecek.
- **Senden beklenen:** 06, 07, 08, 09 ve 10’un bağımsız kabulü. Nereye bakılacağı bölüm 10’da, kalan işler bölüm 11’de. Yeni EXE ancak kabulden sonra yayımlanır.

## 1. Özet

| Aşama | Ne geldi | Durum | Test sayısı |
|---|---|---|---|
| 06 Silah ustalığı | 7 silah ailesi, 5 seviye, 14 teknik, tek hesaplı önizleme | Denetime hazır | 266 → 296 |
| 07 Hava ve mevsimler | 4 mevsim, 7 iklim, 10 hava, kapanan yollar, savaş ve kamp etkisi | Denetime hazır | 296 → 319 |
| Ara işler | Sesler, müzik, yazı tipi, patikalar, karşılaşma sıklığı, harita kamerası, kayıt sistemi, hata avı | Bitti. Surat, saç ve sakal **başarısız**, geri alındı | 319 → 328 |
| 08 Gizli hikâyeler | Kanıt Defteri, Y01–Y11, altı ejderha, iki yan görev | Denetime hazır | 328 → 344 |
| 09 Tanrılar ve inanç | Sekiz tapınak, 96 davranış, söz ve kefaret, on iki düş | Denetime hazır | 344 → 365 |
| 10 Yoldaşlar | İki yoldaş, grup savaşı, itiraz, kişisel görevler, final yankıları | Denetime hazır | 365 → 394 (dördü iki işi birlikte dener, biri bütün sahneleri) |

- Son derleme Release, 0 uyarı, 0 hata. 394 testin tamamı geçiyor.
- SaveVersion 5 kaldı. Eski kayıtlar açılıyor.
- Commit, push, yeni dal ve yayın yok. HEAD `76ab03c`, dal `main`. `dist` klasöründeki yedi dosya değişmedi, yani oradaki EXE bu işlerin hiçbirini içermiyor.

**Git çıktısını okurken dikkat:** Çalışma klasöründe 77 değişmiş ve 268 izlenmeyen kayıt var. Bunların bir bölümü 06’dan önceki aşamalardan kalma. Bu işlerin dosyaları aşağıda aşama aşama yazılı.

## 2. Kullanıcının sonradan değiştirdiği kurallar

İlk görev metnindeki bazı yasakları kullanıcı kendisi kaldırdı:

| İlk kural | Şimdi |
|---|---|
| Yeni görsel üretme | Gerektiğinde serbest |
| Yerel üretim aracını çalıştırma, harici SSD’ye erişme | Yalnız görsel üretimi için serbest. SSD’de başka klasöre bakılmaz, bir şey silinmez ya da kurulmaz |
| Yeni ses üretme | Ses kodla üretilmez. Gerçek CC0 kayıtlar bulunur, kullanıcı dinleyip seçer |
| Yeni rapor dosyası açma | Bu dosya için kullanıcı açıkça istedi |

Geçerli kalanlar: başkasının değişikliğini geri alma, `reset --hard`, `git clean`, dal, commit, push, publish yok. `dist` ve gerçek kayıtlara dokunma yok. Gereksiz paket yok. “Tamam” işaretini yalnız bağımsız denetim koyar.

Sonradan gelen kalıcı istekler:
- Yazılar ve zarlar kendiliğinden geçmez, oyuncu tıklayınca ilerler.
- Belgelerde, commit’lerde ve kredilerde üretim aracı adı geçmez.
- Savaşta üç düşmanlı turda en az dört basış normaldir, tempo değişmeyecek.

## 3. Aşama 06 · Silah ustalığı

Ayrıntı ve sayılar: [06 çalışma kaydı](06_SILAH_USTALIGI.md).

**Oyuncu ne görüyor**
- Yedi aile: hançer, meç, gürz, savaş çekici, büyük kılıç, arbalet, silahsız. Beş seviye: Acemi 0, Çırak 12, Deneyimli 40, Usta 90, Büyük Usta 160 puan.
- Her ailenin avantajı belirli bir hedefe karşı çalışır. Örneğin meç silahlı, gürz zırhlı hedefe karşı güçlüdür.
- Her ailede iki etkin teknik var. İlki Çırak, ikincisi Deneyimli seviyesinde açılır. Sınıf gücü harcamaz.
- Kapalı teknik nedenini yazar ve hiçbir şey harcatmaz.

**Kurallar**
- `CombatService.Forecast` hem önizlemeyi hem atılan zarı besler, iki sayı ayrışamaz.
- Puan yalnız kazanılan savaşın sonunda, XP ile birlikte işlenir. Kaçış, ölüm ve ilk Vaelor yenilgisi puan bırakmaz.
- Kontrol etkileri sınırlıdır. İri ve bedensiz hedef sarsılmaz, baş düşman tur kaybetmez, aynı etki birikmez.
- Kaderin Hükmü bütün tekniklerden önce çözülür.

**Dosyalar:** `WeaponFamily.cs`, `WeaponMastery.cs`, `ActiveTechnique.cs`, `BattleArts.cs`, `EnemyTurns.cs`, `CombatScreen.Techniques.cs`, `CombatScreen.Mastery.cs`, `MasteryChecks.cs`, `MasteryTests.cs`, `MasteryReport.cs`. Veri: `enemies-v1.json` ve `08-NEW_NPC_PROPOSALS.json` içine `traits`.

**Ölçüm:** Sekiz düşman kurulumu, satır başına 1000 dövüş. Acemiden Büyük Usta’ya tur başı hasar artışı ailelere göre %5 ile %34 arasında. Kazanma oranı her ailede arttı.

**Eksik:** Tekniklerin kendi çizimleri yok, işaretler kodla çiziliyor. Gereken on çizim grubunun ölçüsü ve yolu 06 kaydında.

## 4. Aşama 07 · Hava ve mevsimler

Ayrıntı ve tablo: [07 çalışma kaydı](07_HAVA_VE_MEVSIMLER.md).

**Oyuncu ne görüyor**
- Mevsim 14 gün, yıl 56 gün. Süreyi kullanıcı onayladı, `WorldWeather.SeasonDays` içinde tek sayıdır.
- Yağmur, sağanak, çamur, sis, sert rüzgâr, kar, tipi, kum fırtınası, sıcak dalgası, kül yağışı. Hava bölgeye göre değişir.
- Ağır hava altı yolu geçici kapatır. Rota kartı nedeni, süreyi ve gecikmeyi yazar, BEKLE seçeneği sunar.
- Kışın Buzul Manastırı ile Gök Taşı arasında buz geçidi açılır.
- Hava ateş yakmayı, uykuyu, uzak ve yakın saldırıyı, kaçışı ve yiyecek fiyatını etkiler.
- Harita, yerleşimler, kamp ve savaş arka planları mevsime göre boyanır.

**Kurallar**
- Hava dünya tohumundan hesaplanır ve kayda yazılmaz. Kaydet-yükle havayı değiştirmez.
- Hava yüzünden kaybedilen süre, süren görevlerin bitişine eklenir. Görev yalnız hava yüzünden kaçmaz.
- Hikâye savaşları ve yer altı havasızdır.

**Dosyalar:** `WorldWeather.cs`, `TravelPlan.cs`, `SeasonArt.cs`, `WeatherArt.cs`, `WeatherChecks.cs`, `WeatherTests.cs`, `WeatherReport.cs`. Değişenler 07 kaydında.

**Ölçüm:** 40 dünya, birer tam yıl. Yolculuklar açık havaya göre %7 ile %10 uzuyor. Ulaşılamayan yer yok, en uzun kesintisiz ağır hava 12 saat.

## 5. Kullanıcının oynayıp istediği ara işler

Patikalar, harita ve karşılaşmalar ile bekleyen yazılar yan oturumlarda yapıldı, bu klasörde birleştirildi ve birlikte denetlendi.

| İstek | Yapılan | Dosya |
|---|---|---|
| Irk seçimi ilk adım olsun | Sıra ırk, kimlik, sınıf, geçmiş | `CharacterCreationScreen.cs` |
| Vurulmadan kanama görünüyor | Kanama vuruş değince başlar, can götürmeyen vuruş etki bırakmaz | `EnemyTurns.cs` |
| Pusuyu fark edince karşılık | Yol zarında doğal 20 ile ilk sıra oyuncunun, isabet +10, hasar +5 | `AmbushChecks.cs` |
| Takılma | Tam ekran harita çizimi 24 ms’den 4–6 ms’ye indi | `PerfChecks.cs` |
| Gerçek hava sesleri | 11 doğa kaydı | `GameWeatherSound.cs` |
| Yerlere özgü sesler | Kullanıcının seçtiği 30 kayıttan 31 dosya. Horoz ve kuş gece ötmez, Vaha Pazarı’nda akşam ezanı bir kez okunur | `PlaceSounds.cs` |
| Müzik değişsin | Kullanıcının seçtiği 12 parça, ekran değişince baştan başlamaz | `GameMusic.cs` |
| Yazı tipi okunmuyor | Oyuna özel yazı tipi, 127 karakter | `KaderYollari.ttf`, `tools/KaderFont.py` |
| Patikalar resme uymuyor | Yol ağı boyalı yollara oturtuldu. Ortalama yolculuk 59,5 → 64 saat | `Roads.txt`, `WorldMapArt.cs` |
| Karşılaşma çok sık | Yolculuk başına en çok 2, arada en az 18 oyun saati. Ortalama zar 13,4 → 1,01 | `RoadEncounters.cs` |
| Piyon bulunmuyor, harita kaymıyor | Kenara gelince kayma, BENİ BUL, DUR | `MapScreen.Camera.cs` |
| Yazı ve zar kendiliğinden geçiyor | Hepsi tıklama bekler, tek basış tek adım | `Waiting.cs`, `CombatScreen.Result.cs` |
| Kayıt sistemi | Beş kayıt yeri, bozulmaya karşı önceki kayıt, yedek, silineni saklama | `SaveGameService.cs`, `SaveSlotsScreen.cs` |
| Hata avı | Bozuk kayıt çökmesi, kuzeye kaymayan harita, yanlış müzik, arka planda harcanan işlemci, yanlış büyütülen “ZEHİR” | `SoakChecks.cs` |

Bütün hava, yer ve müzik dosyaları CC0’dır. Kaynakları `assets/final-production-v6/audio` altındaki `KAYNAKLAR.txt` dosyalarındadır.

Karakter ekranını büyütme fikri yalnız araştırıldı, kullanıcı vazgeçti. Oyunda karşılığı yok.

### Başarısız olan iş · Surat, saç ve sakal

**İstenen.** Eski ekrandaki SAÇ ve SAKAL düğmeleri aslında yalnız sıradaki hazır portreye geçiyordu. Kullanıcı yüz, ten, saç, saç rengi ve sakalın gerçekten ayrı seçilmesini istedi, her biri on çeşit olacaktı.

**Denenen iki yol da olmadı.**

1. **Hazır portrenin üstüne saç ve sakal ürettirmek.** Yalnız saç ya da sakal değişmesi gerekirken adamın yüzü ve ten rengi de değişti. Kullanıcı bunu fark edip itiraz etti, yol bırakıldı.
2. **Portreyi katmanlara bölüp kodla birleştirmek.** Beş ayrı seçim teknik olarak çalıştı, sonuç kötü göründü. Kullanıcının sözü: “İnanılmaz berbat duruyor.”
   - On yüzün onu da aynı adama benziyor. Fark kaşta, çilde ve ağızda kalıyor.
   - Saçlar kafadan çıkmıyor, peruk gibi üstüne konmuş duruyor. On saçın çoğu aynı saçın uzunu.
   - Ten yalnız renk katmanı. En açık ve en koyu tonda yüz düz boya gibi, saç dibindeki sınır belli oluyor.
   - Çizim oyunun eski portrelerinden daha pürüzsüz, yanlarında yabancı kalıyor.
   - Yalnız insan kadın ve erkek hazırlandı. Öteki ırklara hiç geçilmedi.

**Hata neredeydi.** Çeşit sayısı tutturulmaya çalışıldı, tek bir iyi yüz onaylatılmadan yüzlerce parça üretildi. Görünüş kullanıcıya ancak iş bitince soruldu.

**Şimdiki durum.** Hepsi oyundan çıkarıldı. Bütün ırklar yine 12 hazır portreyi kullanıyor. İki yanıltıcı düğmenin yerinde tek PORTRE düğmesi var. Yani **istenen özellik oyunda yok.** Denemenin kodu, parçaları ve örnek sayfaları `qa/askida-portreler` içinde, `qa` git dışındadır.

**Yeniden ele alınırsa.** Önce tek bir ırk ve cinsiyet için iki üç portre çizilsin ve kullanıcı onaylasın. Parçalar baştan birbirine göre çizilsin, hazır bir resimden kesilmesin. Onay gelmeden çoğaltılmasın.

## 6. Aşama 08 · Gizli hikâyeler ve keşifler

Ayrıntı: [08 çalışma kaydı](08_GIZLI_DUNYA_HIKAYELERI.md).

**Kanıt Defteri.** Oyuncu odalarda iz bulur, iki izi iple bağlar. Doğru bağ geçmişten bir sahne açar. Yanlış bağ ceza vermez, nedenini söyler. Defter kaç iz kaldığını ve sonraki yerin adını yazmaz.

**Y01–Y11.** Sıra belgedeki gibidir. Y05 bir Yol Taşı, Y07 iki taş ve Kırık Arşiv ister. Arşivi reddeden oyuncu aynı izleri okuma odasında bulur. Erken gidilen yer sır vermez, sonradan dönünce anlam kazanır. Atlanan sahne izlenmiş sayılır, yarım kalan aynı sayfadan sürer, yeniden izlemek ödül vermez.

**Oyunlu anlar.** Marcus’un susması, Gorak’ın mektubu parmakla okuması, krokinin dağlara oturtulması, alevin korunması, müzik kutusunun eksik notası. Hiçbiri kaybedilmez, hepsi klavyeyle de yapılır.

**Gizli yerler.** Aldren Mezarlığı, Saklı Mağara, Kör Zirve, Sesli Krater, Yüksek Koru. Yeri öğrenilmeden adı ve yolu haritada görünmez.

**Ejderhalar.** Seralyth, Vhorag, Naerys, Kharzeth ve Elarion’la karşılaşılır. Azrathor yalnız üç izdir. Kharzeth isteğe bağlıdır: aynı kahraman düz saldırıyla ikinci Vaelor’u %65, Kharzeth’i %24 yendi.

**Yan görevler.** Üçüncü Kıtayı Kim Söyledi? (YG-03) ve Babamın Evi (YG-06), üçer sonuçla.

**Dosyalar:** `Echoes.cs`, `Dragons.cs`, `ThirdVerse.cs`, `FathersHouse.cs`, `PainterVisit.cs`, `SecretPlaces.cs`, `EvidenceScreen.cs`, `EchoScreen.cs`, `EchoScreen.Play.cs`, `PeaksScreen.cs`, `EchoChecks.cs`, `EchoTests.cs`, `HiddenStoryTests.cs`. Resimler `assets/final-production-v6/echoes` ve `rooms/09`, Kharzeth’in altı karesi `characters` altında.

**Geçici olanlar**
- Y01–Y11’in hiçbirinin oyunda animasyonu yok. Hepsi yazılı sabit resimdir.
- **Kızıl Gece (Y01)** kullanıcının işidir. Konsepti beğendi, görselleri ve sahneyi baştan kendisi değiştirecek. Belgede olup oyunda olmayan olayların listesi 08 kaydında. Bu sahneye dokunulmayacak.
- Y10 düellosunun filmleri `qa/Y10-Tam-Duello-TR` içinde ayrı bir işte duruyor, oyuna bağlanmadı.
- Müzik kutusunun sesi kodla üretildi. Kullanıcının gerçek kayıt kuralına uymuyor, değişecek.

## 7. Aşama 09 · Tanrılar ve inanç

Ayrıntı: [09 çalışma kaydı](09_TANRILAR_VE_INANC.md).

**Oyuncu ne görüyor**
- Sekiz tanrının sekiz ayrı yerde tapınağı ve elle yapılan ayrı bir ibadeti var. Aharon’da su terazide bölünür, Nymera’da boş sandalyede nöbet tutulur, Morveth’te söylenmeyen maskeye fısıldanır, Eryndra’da dar sırada bir yabancıya yer açılır.
- Puan yok. Oyuncu gerçekten yaptığı bir şeyi anlatır, tek ve süreli bir kutsama alır, karşılığında söz verir. Bozulan söz borç olur, yalnız kefaretle kapanır.
- 96 davranış oyunun kendi kayıtlarından okunur. Aynı davranışa iki tapınak farklı bakar, aynı tapınaktaki iki kişi de çoğu zaman aynı fikirde değildir.
- Kampta on iki düş. Önce gecenin olayı yaşanır, sonra uyku biter, düş en son gelir.
- Hiç inanmayan oyuncunun ayrı karşılamaları, kendi düşü ve kendi son paragrafı var.

**Kurallar**
- Söz yalnız oyun saati ilerleyince değerlendirilir. Yükleme ya da ekran açma söz bozmaz.
- İnancı değiştirmek ya da bırakmak kutsamayı ve gölgeyi götürür. Suç, itibar ve borç kalır.
- Zar ve isabet bonusu tek noktadadır (`PlayerCharacter.Favor`), önizleme ile vuruş aynı sayıyı kullanır.
- Tanrı hiçbir yerde konuşmaz ve onay vermez. Enver’in imzasız adağı Y06’dan, Nymera rahibesinin sözü Y10’dan sonra duyulur, ikisi de ad vermez.

**Dosyalar:** `Faith.cs`, `Faith.Gods.cs`, `Faith.Deeds.cs`, `Faith.Rites.cs`, `Faith.Dreams.cs`, `Favor.cs`, `FaithPage.cs`, `FaithScreen.cs`, `FaithScreen.Rites.cs`, `FaithDreamScreen.cs`, `FaithDoor.cs`, `FaithArt.cs`, `FaithPageArt.cs`, `FaithChecks.cs`, `FaithTests.cs`.

**Değişen eski test:** `CampTests` içindeki sakin uyku karşılaştırması düş kayıtlarını saymıyor. Bitmiş çan görevi o gece düş getirebiliyor. Dünya, can, saat ve görev karşılaştırması aynı.

**Eksik:** Tapınak ve düş resimleri oyundaki odalardan ödünç alındı. Gereken yedi çizimin listesi 09 kaydında. Kutsama sayılarının dengesi uzun oyunda denenmedi.

## 8. Aşama 10 · Yoldaşlar

Ayrıntı ve denge tablosu: [10 çalışma kaydı](10_YOLDASLAR.md).

**İki yoldaş**
- **Edda Hale**, insan, eski yol çavuşu. Enver’in kurduğu düzene inanır. Kısa konuşur, sayar, rapor verir. Ön safta durur, siper alınca saldırıyı üstüne çeker.
- **Yurien Aevaris**, 471 yaşında elf hekim. Eşini ve kızını iç savaşta kaybetti. Nazik ve uzun konuşur, “geçenlerde” dediği iki yüz yıldır. Arka saftan vurur, yere düşeni kaldırır.

**Oyuncu ne görüyor**
- Her birinin ayrı tanışması, katılma koşulu, sınırı, üç sonlu kişisel görevi ve final yankısı var. Ateş başında 24 konuşma, ikisinin birbirine takıldığı sahneler.
- En çok iki kişi yürür. Kampta bekleme, grup değişimi, ayrılık, küslük, önceden uyarılan ihanet ve kalıcı ölüm kayda yazılır.
- Savaşta yoldaşın hedefini ve hamlesini oyuncu seçer ya da KENDİ BİLİR der. Panelde düşmanın kime vuracağı yazar.
- Tehdit, suç ve 24 hikâye seçiminde yoldaş zardan önce itiraz eder. Güven bedeli ve bilinen sonucu yazılıdır.
- Marcus’un defteri yanındakilere göre üç ayrı sahne açar. Orada olmayan bilmez, yeniden izlemek bir şey eklemez.

**Kurallar**
- Yoldaş oyuncuyla aynı bedeni kullanır: yara, ustalık, ekipman ve etkiler ortak kurallarla işler.
- Oyuncu düşünce savaş ayakta biri kaldıkça sürer. Yalnız oyuncuda hiçbir şey değişmedi.
- Kalıcı ölüm yalnız sarılmamış derin yarayla savaşa giren için vardır ve savaştan önce sorulur. Hikâye savaşlarında yoktur.
- Kaderin Hükmü yalnız oyuncuya iner. Diriltmeden sonra aynı iki kişi bir kez döner. Dört finalin koşulları aynı.
- Yoldaşla düşman da sertleşir, ödül değişmez.

**Ölçüm:** Üçlü grupta kazanma, sınıfa göre yalnız %43–93, tek yoldaşla %96–100, iki yoldaşla %87–99. Üç düşmana karşı tur başına basış: yalnız 6,5, iki yoldaş KENDİ BİLİR 6,8, SEN YÖNET 9,1.

**Dosyalar:** `src/RetroRpg.Core/Companions` klasörünün tamamı, `CombatScreen.Party.cs`, `CompanionScreen.cs`, `CompanionSceneScreen.cs`, `CompanionObjectionScreen.cs`, `CompanionCamp.cs`, `CompanionArt.cs`, `CompanionChecks.cs`, `CompanionTests.cs`, `PartyReport.cs`, `TogetherTests.cs`. Değişen eski dosyalar 10 kaydında.

**Belgelerde olmayan üç ekleme.** Kullanıcı 25 Aralık 2026’da onayladı, artık hikâyenin parçası:
1. Cedric Hale’in soyu sürüyor, Edda onun soyundan. Sürgü dili, “Hale’ler kapıyı bırakmaz” sözü ve anıtta adının olmaması da bu eklemeye ait.
2. Sylwen’in aynı renk iki şişeyle bekleyen çırağı Yurien.
3. Edda’nın kaybolan devriyesi, köprüdeki silinmiş devriye olabilir.

Hikâye belgelerine henüz yazılmadılar. Ayrıca oyunda iki Cedric var: 1460’ta ölen muhafız Cedric Hale ile asker ya da muhafız geçmişli oyuncunun kervanda kaybettiği Komutan Cedric (`RememberedPerson.cs`). Karışabileceği kullanıcıya söylendi, ad değişikliği istenmedi.

**Eksik:** Yoldaşlar hazır oyuncu bedeniyle çiziliyor, portreleriyle tam benzemiyor. Sesleri yok, yerleşim çizimlerinde görünmüyorlar. Gereken çizimler 10 kaydında.

## 9. Denetim nasıl tekrarlanır

```powershell
dotnet build .\RetroRpg.sln -c Release
dotnet run -c Release --no-build --project .\tests\RetroRpg.Tests
```

- Testler parçalı koşar: `-- --shard 1/8` … `8/8`. Tek konu için `-- --only "Yankılar"`.
- Ekran denetimi: `RetroRpg.Game.exe --<kip> <boş klasör>`. Her kip kendi `qa-saves` klasörünü kullanır. Hata olursa `failure.log` yazar ve 1 ile çıkar.
- Bu işlerle gelen kipler: `--mastery`, `--weather`, `--weather-battle`, `--ambush`, `--sounds`, `--perf`, `--wait-qa`, `--saves`, `--soak`, `--echoes`, `--faith`, `--companions`.
- Raporlar: test projesinde `--mastery-sim <dosya>`, `--weather-sim <dosya>`, `--road-sim <dosya>`, `--party-sim <dosya>`.
- **EXE’yi kipsiz ya da yalnız klasör adıyla başlatmayın.** O zaman gerçek oyun ve gerçek kayıt açılır.

**Son koşu, 25 Aralık 2026**
- Testler: 394/394.
- Ekran kipleri: birleşmiş oyunda 47 kipin hepsi 0 koduyla bitti, 8074 görüntü. Eksik görsel ve taşan yazı yok. `--dice-qa` bu iki günlüğü yazmaz, görüntülerinden örneklere ayrıca bakıldı. Kiplerden sonra yalnız rastgele oyun denetimi ve bir test değişti.
- Rastgele oynayan denetim: son hâliyle 12 oyun (tohum 61–72), 21.199 hamle, çökme ya da bozuk kayıt yok. Önceki koşularda iki oyun çöktü (tohum 42 ve 62): denetim, Ayazçam ve Akhuş görevlerinin kapanışını görev oynanmadan açıyordu. Oyunda bu sahneler koşula bağlıdır. Denetim düzeltildi, iki tohum da temiz geçti. Ayrıca açılabilen her sahnenin her seçimini çözen bir test eklendi.

## 10. Özellikle bakılması gerekenler

1. **Hikâye savaşlarının zorluğu.** 06’dan sonra düşman etkileri bu savaşlarda da işliyor, önceden kanama vurmuyor ve zırh kırılması bitmiyordu. Sekiz savaştan yalnız Göz Piskoposu ve ikinci Vaelor simülasyonda ölçüldü.
2. **`traits` değerleri.** Çizime bakılarak verildi. Mağara Trolü silahlı sayılmadı, asa taşıyan büyücüler sayıldı.
3. **Uzun gerçek oyun.** Hiçbir aşama elle baştan sona oynanmadı. Prologdan dört finale giden yol yalnız, tek ve iki yoldaşla testte oynanıyor. Havanın sıkıcı olup olmadığı, 08 zincirinin akışı, ustalık eşikleri, kutsamaların gücü ve yoldaşların temposu gerçek oyunda görülmeli.
   - **Baş düşmanlar kolay.** Seviye 6’daki yalnız oyuncu ikinci Vaelor’u tam canla başlarsa ölçümde %99’un üstünde, yaklaşık üç turda yeniyor. Bu 10’dan önce de böyleydi, değiştirilmedi. Kharzeth’in 08’deki %24’ü zırhsız ve teknik kullanmayan bir kahramanla ölçüldü, gerçek oyunda daha kolay olacaktır.
4. **Buz geçidinin yeri** belgede yoktu, seçim uygulamada yapıldı.
5. **08’de bilgi sızıntısı.** Zincirin kendi yazıları testle denetleniyor. Oyunun öteki metinleri bir kez elle tarandı, Enver’in sırrı başka yerde geçmiyor. 09 ve 10’un bütün metinleri aynı sır için testle denetleniyor.
6. **Sesler** ölçümle ayarlandı, oyunun içinde kulakla dinlenmedi.
7. **Harita kenar kayması** gerçek fareyle ölçülmedi.

## 11. Kalan işler

On maddenin özellikleri oyunda. Kalanlar:

| İş | Durum | Kimde |
|---|---|---|
| Bağımsız kabul, 06–10 | Bekliyor | Sende |
| Yeni EXE | `dist` eski, kabulden sonra | Sende |
| Hız | Tipide ve kum fırtınasında savaş yaklaşık 20 kare/sn. Kullanıcı en az iki katını istiyor, başlanmadı | Sahibi belli değil |
| Kızıl Gece’nin görselleri ve animasyonu | Şimdiki resimler yer tutucu, saldırının kendisi hiç yok | Kullanıcıda |
| Y10 düello filmi | `qa/Y10-Tam-Duello-TR` içinde duruyor, oyuna bağlanmadı | Sahibi belli değil |
| Y02–Y09 ve Y11 animasyonları | Yazılı sabit resim | Sahibi belli değil |
| Müzik kutusunun sesi | Kodla üretildi, gerçek kayıtla değişecek. Adayları kullanıcı dinleyip seçer | Sahibi belli değil |
| Çizimler | Yoldaşların kendi bedenleri, tapınak ve düş resimleri, 06 tekniklerinin on çizim grubu. Listeler aşama kayıtlarında | Sahibi belli değil |
| Köy sokağındaki halk konuşmaları | Hâlâ süreyle geçiyor, kullanıcının tıklama kuralına uymuyor | Sahibi belli değil |
| Surat, saç ve sakal | İki deneme de başarısız, kullanıcı askıya aldı (bölüm 5) | Kullanıcı isterse |

## 12. Olan aksaklıklar

- **Gerçek kayıt bir kez açıldı.** 25 Aralık 04.13’te henüz tanımlı olmayan bir kipin adıyla başlatılan program gerçek oyunu açtı ve `slot-1.json` 04.15’te sürüm 5 olarak yeniden yazıldı. Önceki hâli `slot-1.v3-backup.json` içinde aynen duruyor. Tanınmayan kip artık oyunu açmadan 2 koduyla çıkar.
- **SSD’de bir klasör izinden önce listelendi.** Harici olduğu anlaşılınca kullanıcıya söylendi, izin sonra geldi. Yalnız listelendi, bir şey değişmedi.
- **09 denetiminde bir kez kural dışı başlatma.** Okunaklı yazı denemesinde oyun hazır komut yerine elle, ama kip ve klasör verilerek açıldı. Gerçek kaydın saati değişmedi.
- **08 ilk teslimde yanlış anlatıldı.** Açılış animasyon gibi sunuldu, oysa sabit resimdi. Konuşma satırları da kendiliğinden beliriyordu. Kayıtlardaki anlatım düzeltildi, satırlar artık tıklama bekliyor. Animasyon hâlâ yok.

## 13. Son düzeltme oturumu · 25 Aralık 2026

Yukarıdaki bölümler o günkü hâlleriyle duruyor. Bu bölümle çelişen sayıda bu bölüm geçerlidir. Yeni mekanik eklenmedi. Commit, push ve yayın yok, `dist` ve gerçek kayıtlar değişmedi. Kanıtlar `qa/son-duzeltme` içinde, `qa` git dışındadır.

### 13.1 Düzeltilenler

| Bulgu | Tekrar adımı | Önce | Sonra | Yer | Test ve kanıt |
|---|---|---|---|---|---|
| Savaş çizimi yavaş | `--perf-battle`, 1920×1080 | 33–46 ms | 15–19 ms | `GameScreen.cs:129`, `PaintCache.cs`, `UiTheme.cs:257`, `WeatherArt.cs` | `hiz/`, üçer koşu |
| Sokaktaki konuşma süreyle geçiyor | Yeşilgeçit’e gir, dokunma | Satır ses bitince değişiyor, yarıda bırakılan konuşma dinlendi sayılıyor | Satır basılana kadar durur, ağız ses bitince kapanır, dönüşte aynı satırdan sessiz sürer | `StreetTalk.cs:128`, `SettlementScreen.cs:210` | `--talk-qa`, `konusma/` |
| Son savaşta oyun kilitlenebiliyor | Vaelor’a az canla gir ya da savaşta güç kullanıp yenil, KAYDI YÜKLE | Yaralı hâl kaydoluyor, her yükleme aynı yenilgiye dönüyor, kaçış yok | Savaşa tam güçle girilir, hikâye savaşının ortası kaydolmaz | `StoryDirector.cs:52`, `CombatScreen.Party.cs:185` | `--saves`, “son savaş az canla ya da yüklenen kayıtla kilitlenmez” |
| 1 canla girilen hikâye savaşından kaçılamıyor | 1 canla kaç, zar tutsun | Başarılı kaçış son canı alıyor | Son canı almaz | `CombatScreen.cs:439` | Kodda düzeltildi, ayrı testi yok |
| İkinci Vaelor ve Göz Piskoposu çok kolay | `--boss-sim` | Vaelor her sınıfta %99–100 | 13.3’teki tablo | `StoryCatalog.cs:647`, `:818`, `Dragons.cs:161`, `PartyRules.cs:66` | “son savaş kolay geçilmez, kimseyi de kilitlemez” |
| Simülasyon oyundan farklı vuruyordu | Eski `--party-sim` | Baş düşman ağır saldırı yapıyor, Kaderbozan hesaba katılmıyor | Savaş kendi olayından kurulur | `PartyReport.cs` | “ölçüm katalogdaki bütün savaşları oyundaki vuruşla oynatır” |
| Düşman karelerinde yandaki çizimin parçaları | Bataklıkta Çamur Goblini | 240 karenin 133’ü, yanında timsah başı görünüyor | Yüklerken siliniyor, dosyalar aynı | `ArtRepair.cs:40` | `gorsel/kirinti-isaretli.png` |
| Baş düşmanların gövdesi kenarda kesik | Ak Ayaz, Dipdiş, Bentbekçisi savaşı | 256’lık ızgara figürlere oturmuyor | Sekiz düşmanın 16 karesi aynı kaynaktan yeniden kesildi | `characters/boss-sprites-v2`, `tools/boss_kesim.ps1` | `gorsel/bosslar.png` |
| Savaş sahnesinin altında düz koyu bant | Dağda ya da karda savaş | Dokuz arka planda %28 karartma | Yüklerken geri alınıyor | `ArtRepair.cs:22` | `gorsel/zemin.png` |

`--oyna <klasör>` eklendi. Oyunun tamamını ayrı klasördeki kayıtla açar, elle deneme gerçek kayda dokunmadan yapılabilir.

### 13.2 Hız

AMD Ryzen 7 7840HS, fişe takılı, Dengeli güç planı. Her sütun üç koşu, her koşuda satır başına 60 kare. İlk sayı ortanca, ikincisi üç koşunun en kötü %95’i, milisaniye. “Sonra” sütunu bu oturumun son derlemesidir. Ondan önce eski ve yeni sürüm dönüşümlü üçer kez koşturuldu, orada da hız yaklaşık iki kattı. Sayılar çizim süresidir, oyundaki kare hızı değildir. Canlandırmanın hızı değişmedi.

| Savaş, vuruş ilerlerken | Önce | Sonra |
|---|---|---|
| Açık | 36,1 · 48,3 | 15,1 · 21,0 |
| Yağmur | 36,8 · 53,4 | 17,0 · 23,8 |
| Sağanak | 38,3 · 52,5 | 17,7 · 24,0 |
| Sis | 40,6 · 48,4 | 18,3 · 30,6 |
| Tipi | 39,9 · 50,8 | 16,1 · 26,4 |
| Kum fırtınası | 39,6 · 54,0 | 17,5 · 27,6 |
| Tipi, üç düşman ve iki yoldaş | 45,1 · 54,1 | 18,7 · 28,4 |

- Hedef 25 ms’di. Ortanca her havada altında. En yavaş %5’lik dilim sis, tipi ve kum fırtınasında 26–31 ms’ye çıkıyor.
- Doğrudan pencereye boyama 31–41 ms’den 11–14 ms’ye indi.
- Asıl yük havada değil, kenar dekoru ile tuvalin her karede yeniden büyütülmesindeydi (13–17 ms). Karakter gövdeleri 5–6 ms, hava katmanları 2–5 ms tutuyordu.
- Görüntü korundu: 240 karşılaştırma karesinin 128’i birebir aynı. Kalanlar sis, kum ve okunaklı yazı kipinde, en büyük fark 255 üzerinden 13 ton.
- Kamp ve yerleşim de hızlandı, kamp tipide 30,9’dan 16,4 ms’ye. Harita aynı, 21–25 ms.

### 13.3 Baş düşman dengesi

600 savaş, aynı tohumlar, başlangıç eşyası, iksir yok. Hücreler kazanma yüzdesi ve ortalama tur.

| Savaş | Şampiyon | Avcı | Çağırma büyücüsü | Yaşam rahibi | Hırsız | Adanmışlık paladini |
|---|---|---|---|---|---|---|
| İkinci Vaelor Sv. 6, önce | 100 · 2,3 | 100 · 3,1 | 100 · 2,6 | 100 · 3,0 | 100 · 3,7 | 100 · 3,4 |
| İkinci Vaelor Sv. 6, sonra | 99 · 4,8 | 96 · 7,1 | 87 · 5,9 | 100 · 7,7 | 77 · 8,1 | 97 · 7,6 |
| Aynısı, bir yoldaş | 100 · 6,9 | 97 · 9,4 | 94 · 8,8 | 100 · 9,0 | 89 · 10,6 | 99 · 9,1 |
| Aynısı, iki yoldaş | 100 · 8,1 | 98 · 10,4 | 98 · 9,7 | 100 · 9,9 | 95 · 11,1 | 99 · 10,0 |
| Kharzeth Sv. 6, önce | 100 · 4,1 | 100 · 6,7 | 99 · 5,3 | 100 · 6,0 | 95 · 8,4 | 100 · 7,0 |
| Kharzeth Sv. 6, sonra | 91 · 7,8 | 53 · 11,3 | 46 · 9,3 | 96 · 13,3 | 19 · 11,3 | 66 · 12,2 |
| Göz Piskoposu Sv. 5, önce | 100 · 1,9 | 100 · 2,4 | 100 · 2,4 | 100 · 2,5 | 100 · 3,2 | 100 · 2,9 |
| Göz Piskoposu Sv. 5, sonra | 100 · 3,0 | 99 · 4,1 | 94 · 3,6 | 100 · 4,5 | 89 · 5,1 | 99 · 4,8 |

- Yeni değerler: Vaelor 26 + 5 × seviye can, zırh 12, d10. Kharzeth 28 + 5 × seviye, zırh 13, d10. Piskopos 18 + 3 × seviye, d8. Yoldaş başına baş düşmana %100 can, +1 isabet, +3 hasar.
- Seviye 4’te, yalnız normal vuran ve ustalığı olmayan oyuncu Vaelor’u en zayıf sınıfta bile yarıdan fazla geçiyor. Yenilen, aynı savaşa tam güçle girer.
- Yaşam rahibi hâlâ hiç kaybetmiyor ama savaş 7,7 tur sürüyor ve 15 can götürüyor. Hırsız her baş düşmanda en zayıf sınıf. Bu iki uç sınıfların kendisinden geliyor, dokunulmadı.
- Dipdiş, Fırtınapençe, Ak Ayaz, Kristal Ana, Bentbekçisi ve Zirve Muhafızı değişmedi, yalnız oyuncuyla %63–100. İlk Vaelor savaşı yazılı yenilgidir, ölçüme girmez.

### 13.4 Son koşu

- Derleme Release, 0 uyarı, 0 hata. Testler 399/399, beşi yeni.
- 49 ekran kipi 0 koduyla bitti, eksik görsel ve taşan yazı yok. Son turda `--companions` bir kez düştü: denetim, son savaşı rastgele zarla hep kazanacağını varsayıyordu. Denetim düzeltildi, ardından üç koşuda da geçti. `--rooms-qa` da konuşma kutusunu önce geçecek biçimde güncellendi.
- 16 rastgele oyun (`--soak`, tohum 101–112 ve 201–204) çökmeden bitti.
- **Temiz klon:** izlenen ve izlenmeyen 8.589 dosya (2,2 GB) boş bir klasöre kopyalandı, orada derlendi. 399 test ve üç ekran kipi yalnız o kopyayla geçti. Ignore edilen üretim dosyası yok. En büyük dosya 47 MB.
- **Elle denenmeyenler:** gerçek fareyle harita kenarı, oyun içinde seslerin kulakla dinlenmesi, prologdan finale kesintisiz elle oynama. Bunlar yalnız otomatik denetimden geçti.

### 13.5 Eksik görsel ve sesler

| Nerede | Eksik | Ölçü | Oyunda şimdi |
|---|---|---|---|
| Geçmiş sahneleri | Y02–Y09 ve Y11 canlandırması, dokuz sahne | 800×540 | Yazılı sabit resim |
| Geçmiş sahneleri | Y01 Kızıl Gece | – | Kullanıcı yapıyor |
| Savaş teknikleri | On çizim grubu, listesi [06 kaydında](06_SILAH_USTALIGI.md) | 128×128 ile 512×256 | Kodla çizilen işaretler |
| Yoldaşlar | Edda ve Yurien için dokuzar savaş, ikişer kamp karesi, toplam 22 | 256×256 | Yeniden boyanmış oyuncu bedeni |
| Yoldaşlar | Yol ağzındaki dokuz kâse, Sazlık’taki ev | 800×540 | Kervan resmi ve Fen’in evi |
| Tapınak ve düşler | Altı resim: Kılavuz tapınağının arkası, Firuze tapınağının içi, sekiz nişli duvar, ovada yüzen gemi, yürüyen ağaç, sekiz kapı | 800×540 | Ödünç odalar |
| Tapınak ve düşler | Uyuklayan üç yolcu | 256×256 | Hazır köylüler |
| Yaralar | Sargı simgesi, dört bölgenin hafif, derin ve sarılı simgeleri (12) | 256×256 ve 128×128 | Keten simgesi ve yazı |
| Yaralar | Kol, bacak, gövde ve göz sargısı katmanları, kaş izi, yara sarma pozu | 256×256 | Yok |
| Ak Ayaz | Üç yaralı kare ve sıyrılma karesi. Şimdikilerde Batık Firavun’un asası var | 256×256 | Kendi karesi kodla eğiliyor |
| Savaş zemini | Dağda oyuncu bulutun, bataklıkta suyun üstünde duruyor | 800×800 | Aynı resimler |
| Ses | Müzik kutusunun gerçek ve izinli kaydı | – | Kodla üretilmiş ezgi |
| Ses | Yoldaşların sesi, ibadet sesleri | – | Yok, genel sesler |

`qa/injury-art` içindekiler ham adaydır, oyuna bağlanmadı.

### 13.6 Gorak ve Enver filmi

- `qa/Y10-Tam-Duello-TR`, 232 saniye, 768×512, H.264 ve AAC. 40 karesine ve altyazısına bakıldı, dosya hatasız çözülüyor. Sesi kulakla dinlenmedi. Sözler ve olay sırası oyundaki Y10’un ilk on dört sayfasıyla ve `EVRENIN_HIKAYESI.md` ile aynı.
- **Eklenmedi.** Görüntüler ücretli bir çevrim içi video servisinde üretilmiş (`generation_plan_216.json`). O hesabın oyun içinde dağıtıma izin verdiğini gösteren bir kayıt yok. Rüzgâr kaydının kaynağı da yazılı değil.
- Teknik engel yok. Oyunda film için gereken ses ve görüntü bileşeni zaten var, yeni paket gerekmez. Film gelirse ondan sonraki beş sayfa aynen sürer, alevi avuçla koruma anı filmin içinde kalır.

### 13.7 İlk teslimdeki durum

28 Aralık güncellemesi — Aşağıdaki tablo tarihsel kayıttır. Güncel durum için [ana plana](00_ANA_PLAN.md) bakın. Müzik kutusunun sesi kabul edildi ve 212 karelik açılış bağlandı.

| Konu | Engel mi |
|---|---|
| 06–10’un bağımsız kabulü | Evet |
| Kızıl Gece’nin son görselleri, kullanıcıda | Evet, yer tutucuyla yayımlanmayacaksa |
| Müzik kutusunun gerçek kaydı | Evet, kullanıcının ses kuralı |
| Baştan sona bir kez elle oynama ve sesleri dinleme | Evet |
| Y10 filminin dağıtım hakkı | Hayır, sabit resimli anlatım çalışıyor |
| 13.5’teki öteki çizimler | Hayır, hepsinin oyunda karşılığı var |
| Bütün işin commit edilmemiş olması (`git status` 350 satır) | Hayır, ama tek kopya bu diskte |
