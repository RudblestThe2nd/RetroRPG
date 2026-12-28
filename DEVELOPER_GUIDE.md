# Retro RPG — Geliştirici Rehberi

Son güncelleme: 22 Kasım 2026

Bu belge, projeyi devralan geliştiricinin oyunu bozmadan nasıl derleyeceğini, yeni içerik ekleyeceğini ve ana hikâyeyi koda bağlayacağını anlatır. İlk kez gelen biri şu sırayla okumalıdır:

1. `DEVIR.md`
2. Bu dosya
3. `documents/STORY_IMPLEMENTATION_PLAN.md`
4. Değiştirilecek sistemin kaynak kodu ve ilgili testler

## 1. Projenin amacı ve değişmez kurallar

Bu proje C# ve .NET 9 ile yazılmış, Windows Forms üzerinde çalışan 800x800 mantıksal çözünürlüklü retro bir CRPG'dir. Fiziksel pencere monitöre göre yaklaşık %120–%200 büyür; `GameScreen` önce 800×800 ara tuvale çizip tuvali tek parça ölçekler. Aynı zamanda bir sınıf/kalıtım ödevidir. Kodun öğretici, basit ve okunabilir olması; gereksiz mimari karmaşıklıktan daha önemlidir.

Değişmez kurallar:

- Oyun kuralları `RetroRpg.Core`, çizim ve giriş işlemleri `RetroRpg.Game` içinde kalır.
- Kalıtım, gerçek bir “türdür” ilişkisi olduğunda kullanılır. Sadece kod tekrarını azaltmak için yapay sınıf zinciri kurulmaz.
- Tek sorumluluklu, kısa sınıflar tercih edilir. Karmaşık DI konteyneri, event bus, reflection tabanlı kayıt sistemi veya derin generic yapı eklenmez.
- Bütün görsel dosyalar final oyun assetidir; placeholder veya konsept kabul edilmez.
- UI metni PNG'lere gömülmez. Metin oyun tarafından piksel fontuyla çizilir.
- Görseller ölçeklenirken piksel karakteri korunur; büyütmede nearest-neighbor kullanılır.
- Harita tamamen açıktır. Fog of war yoktur; düşman ve gizli tehlikeler haritada gösterilmez.
- Oyuncu ve düşman sprite'larının üstünde can barı çizilmez. Can HUD ve sıra inceleme alanında görünür.
- D20 animasyonunda ekranda görülen ham zar değeri ile kurala uygulanan değer aynı `DiceRoll` nesnesinden gelmelidir.

## 2. Gereksinimler

- Windows 10/11
- .NET 9 SDK
- Çalıştırmak için .NET 9 Desktop Runtime
- İsteğe bağlı: ffmpeg/ffprobe (asset doğrulama ve GIF üretimi)

Çözüm dosyası: `RetroRpg.sln`.

## 3. Derleme, test ve çalıştırma

Komutları `C:\Users\VECTUS\Documents\pc\game_design\RetroRPG` içinde çalıştır:

```powershell
dotnet build RetroRpg.sln
dotnet run --project tests/RetroRpg.Tests
dotnet run --project src/RetroRpg.Game
```

Release exe üretmek için:

```powershell
dotnet publish src/RetroRpg.Game/RetroRpg.Game.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -o dist
```

Ekranları otomatik render edip 800x800 QA yapmak için:

```powershell
dist\RetroRpg.Game.exe --screenshots C:\temp\retro-rpg-qa
```

Başarı ölçütü: derleme 0 hata/0 uyarı, test uygulaması 0 çıkış kodu, ekran görüntüsü modunda eksik asset veya taşan UI bulunmaması.

## 4. Çözüm yapısı

```text
game_design/
├── src/
│   ├── RetroRpg.Core/       Oyun kuralları, modeller, kalıtım aileleri
│   └── RetroRpg.Game/       Windows Forms, ekranlar, çizim, giriş
├── tests/RetroRpg.Tests/    Haricî paket kullanmayan hızlı test uygulaması
├── tools/                   Atlas ve üretim araçları
├── Content/                 JSON tanımları, şemalar ve asset kataloğu
├── assets/                  UI, sahne, efekt ve hikâye assetleri
├── characters/              Portre, sprite, token ve runtime atlasları
├── items/                   Eşya ikonları
├── documents/               Tasarım, araştırma ve hikâye belgeleri
├── qa/                      Otomatik render ve görsel kontrol çıktıları
└── dist/                    Yayınlanan exe
```

Asset kökü çalışma sırasında otomatik bulunur. Oyun farklı bir klasörden çalıştırılacaksa `RETRO_RPG_ASSET_ROOT` ortam değişkeni `game_design` kökünü göstermelidir.

## 5. Temel mimari ve kalıtım

Ana sınıf aileleri:

```text
GameEntity
├── PlayerCharacter
└── Npc
    ├── FriendlyNpc
    └── EnemyNpc
        ├── BiomeEnemyNpc
        ├── MiniBossNpc
        └── MainBossNpc

CharacterClass
├── FighterClass
│   ├── ChampionClass
│   └── BattleMasterClass
├── WizardClass
└── ... 12 ana sınıf / 24 alt sınıf

Item
├── Weapon
├── Armor
│   └── FatebreakerArmor
├── Consumable
└── QuestItem

StatusEffect
├── DamageStatusEffect
│   ├── PoisonEffect
│   ├── BleedingEffect
│   └── BurningEffect
├── ControlStatusEffect
│   ├── StunEffect
│   └── FrozenEffect
└── StatStatusEffect
    ├── ArmorBreakEffect
    ├── BlessingEffect
    └── CurseEffect

EnemyBehavior
├── AggressiveBehavior
├── CowardlyBehavior
├── GuardianBehavior
├── PredatorBehavior
└── CasterBehavior

WeaponTechnique
├── DaggerTechnique
├── SwordTechnique
├── CrushingTechnique
├── GreatWeaponTechnique
├── RangedTechnique
└── NaturalTechnique

WorldLocation
├── VillageLocation
├── TownLocation
└── CastleLocation

WorldEncounter
├── DiscoveryEncounter
├── TravelerEncounter
└── HazardEncounter

DiceRoll
├── D20Roll
│   ├── AttackRoll
│   └── InitiativeRoll

ClassPower
├── AttackClassPower
├── HealingClassPower
└── GuardClassPower

GameScreen
├── MainMenuScreen
├── CharacterCreationScreen
├── MapScreen
├── CombatScreen
└── ...
```

`PlayerCharacter` ve `EnemyNpc`, savaşta `ICombatant` üzerinden polimorfik kullanılır. `EnemyNpc` bir karakter sınıfından türemez; seçilmiş `CharacterClass` nesnesini özellik olarak taşır. Bu ayrım korunmalıdır.

Yeni hikâye kodu şu sade aileleri kullanmalıdır:

```text
StoryEvent
├── DialogueStoryEvent
├── SkillCheckStoryEvent
├── CombatStoryEvent
├── ScriptedDefeatStoryEvent
└── EndingStoryEvent

Quest
├── MainQuest
├── WaystoneQuest
└── SideQuest

StoryConsequence
├── FlagConsequence
├── ItemConsequence
├── ReputationConsequence
├── RouteConsequence
└── EndingConsequence
```

Her alt sınıf yalnız gerekli veriyi ve bir `CanTrigger`/`Apply` davranışını taşımalıdır. Çok katmanlı soyutlama eklenmemelidir.

## 6. Ekran yaşam döngüsü

`MainGameForm` tek pencere ve ekran yöneticisidir. Bütün ekranlar `GameScreen` tabanından türemeli, kendi çizim ve giriş alanlarını yönetmelidir. WinForms düğmeleri veya label'ları eklemek yerine mevcut çizim sistemi kullanılmalıdır.

Yeni ekran ekleme adımları:

1. `src/RetroRpg.Game/Screens/` altında `GameScreen` türevi oluştur.
2. 800x800 mantıksal koordinatlar kullan.
3. Düğmeler için `PixelButton`, metin için `UiTheme` kullan.
4. Görselleri `UiImages` üzerinden yükle; dosya yolu yoksa sessizce gizleme, eksik asset logunu koru.
5. `MainGameForm` içine yalnız gerekli geçiş metodunu ekle.
6. Ekran görüntüsü moduna yeni ekranı ekle.
7. 800x800 ve tam ekran renderını kontrol et.

Metin veya assetleri fiziksel pencere boyutuna göre elle büyütme. Bütün ekranlar mantıksal 800×800
koordinatlarını kullanır. `GameScreen` ara tuvali monitöre göre ölçekler; böylece piksel fontunun gölge
ve mürekkep kenarları kesirli koordinata düşmez. `Ctrl + / -` pencere ölçeğini, `F11` tam ekranı değiştirir.

Metinler küçük kutuya sığmıyorsa fontu rastgele küçültme. Önce kısa metin, satır kırma, iç boşluk ve kutu boyutu düzenlenmelidir. Metin çizimi tam piksel koordinatına oturmalıdır.

## 7. Dünya haritası ve hareket

Oyun `maps/hex/world-map-continent.png` görselini kullanır. Patikalar `src/RetroRpg.Core/World/Roads.txt` dosyasından derleme sırasında Core içine alınır.

- Her satır çift yönlü bir patikadır. 1672 × 941 referansındaki koordinatları ondalık basamaktan kurtarmak için 10 ile çarparak yaz. Kavşak için iki patikada aynı noktayı kullan. Yol ayrımları arasında noktaları en fazla iki referans pikseli arayla yerleştir.
- `RoadNetwork.AddPlaces` yer adlarını ve eski hikâye koordinatlarını duraklara bağlar. `H` adları gizler. Kule etiketsiz kalır.
- `RoadNetwork.FindPath` Dijkstra ile en kısa mesafeyi bulur. `RoadWalk` süreye göre ilerler. `GameSession.StepOnRoad` bağlantı ve kilitleri denetler. Kayıttaki `RoadKey` yol noktasını saklar. 81 × 32 hücre biyomlar, olaylar ve eski kayıtlar için kullanılır.
- Patikaya tıklamak yürüyüşü başlatır. Etikete tıklamak, Shift ile seçim veya günlükten hedef göstermek rotayı önizler. Enter onaylar.
- Seçim, rota ve görev işaretleri ayrı çalışma zamanı katmanlarıdır.
- Düşman ve gizli tehlike tokenı çizilmez.
- Yürüyüş sadece kayıtlı bağlantılar üzerinden yapılır. Kırmızı ve siyah kılavuzlar ekrana çizilmez.
- Mor bölgenin tek girişi güney kapısıdır. Üç Yol Taşı tamamlanmadan açılmaz.
- Göz Kulesi hexinde rastgele encounter yoktur; hikâye/boss olayı zorunludur.

Yeni geçit eklerken `HexMap` kilidini ve `RoadNetwork` durağını birlikte tanımla. `--roads qa/roads-test` yer adlarını, köprüyü ve kale yolunu geçici kayıtlarla sınar.

## 8. D20 ve savaş kuralları

Oyun tam D&D kopyası değildir; basit d20 çekirdeği kullanır:

- Saldırı: `d20 + saldırı bonusu >= ArmorClass` ise isabet.
- Doğal 20 kritik, doğal 1 kesin başarısızlık.
- Hasar, seçilen saldırının zar ifadesinden ayrı atılır.
- Saldırı seçilmeden önce isabet bonusu ve hasar aralığı görünür.
- Kaçış Dayanıklılık kontrolüdür; başarısızlıkta düşman serbest saldırı yapar.
- Scripted yenilgi normal ölüm değildir ve `DeathScreen` açmamalıdır.
- Zafer, düşmanın canı ve altın ödülünden türetilen XP verir. Seviye sınırı 10'dur.
- Her alt sınıf `ClassPowerCatalog` üzerinden saldırı, iyileştirme veya koruma gücü alır.
- Sınıf gücü puanları uzun dinlenmede ve seviye atlamada yenilenir.
- Durumlar `StatusEffectCollection` içinde tutulur. Aynı kimlik yeniden uygulanırsa iki kopya oluşturmak yerine süresi yenilenir.
- Hançer 19–20 kritik; kılıç kanama; çekiç zırh kırma; ağır silah hasar karşılığı isabet; menzilli silah isabet karşılığı hasar takası yapar.
- Normal düşman turu `EnemyBehavior.Choose` sonucuyla saldırı, korunma veya kaçış seçer. Hikâye savaşlarının özel akışı korunur.
- Zafer ganimeti `LootGenerator` ile üretilir. Beş `ItemRarity` değeri envanter ve mağazada renkli gösterilir.

Yeni zar kuralı eklerken üretim kodu `IDiceRoller`, test kodu `FixedDiceRoller` kullanmalıdır. UI kendi başına ikinci bir rastgele sayı üretmemelidir.

## 9. Kayıt, yükleme ve sürümleme

Kayıt yolu: `%LocalAppData%\RetroRpg\Saves\slot-1.json` … `slot-5.json`. Her oyunun kendi yeri vardır, kuralları `SaveGameService.cs` içindedir.

Mevcut kayıt sürümü 5'tir (`GameSession.SaveVersion`). Sürüm 5; eşya nadirliği, silah geliştirme bonusu ve tüketilebilir durum temizleme kimliğini ekler. Seviye, XP ve sınıf gücü sürüm 4'ten; ana hikâye `GameSaveData.Story` (`StoryProgressSaveData`) alanından devam eder. Sürüm 1–4 kayıtları güvenli varsayılanlarla açılır. Eski sürüm dosyasının üzerine ilk kez yazılmadan önce `slot-1.v{N}-backup.json` yedeği alınır.

Önerilen `StoryProgress` alanları:

- Aktif bölüm ve aktif düğüm kimliği.
- Başlatılan/tamamlanan görev kimlikleri.
- Kök, Gök ve Güneş Taşı karar modu.
- Mor kapı ve Göz Kulesi kilit durumu.
- İlk Vaelor scripted yenilgisinin oynanıp oynanmadığı.
- Kaderbozan Zırhı'nın verilip verilmediği.
- Hatırlanan kişi tipi ve kurtarılma durumu.
- Yerleşim güvenleri.
- Uygun final kimlikleri ve seçilmiş final.

Sürüm 1–4 kayıtları açılmaya devam etmelidir. Eksik hikâye/eşya alanları güvenli varsayılanlarla oluşturulmalı; eski save dosyası doğrudan değiştirilmemelidir.

Autosave şu noktalarda alınır: rota bitimi, encounter sonucu, yerleşim işlemi, hikâye düğümü sonucu, boss öncesi ve boss sonrası. Sinematik karesinin ortasında kayıt alınmaz.

## 10. Ana hikâyeyi koda bağlama

Ana tasarım: `documents/STORY_IMPLEMENTATION_PLAN.md`.

Uygulama sırası:

1. `StoryEvent`, `Quest`, `StoryConsequence` ve `StoryProgress` sınıflarını ekle.
2. `StoryCatalog` içinde bütün olayları sabit kimliklerle tanımla.
3. `StorySceneScreen` ile resim, anlatım, seçenek ve d20 akışını oluştur.
4. Karakter özetinden sonra doğrudan haritaya değil prologa geç.
5. Yeşilgeçit ve Kızılburç görevlerini bağla.
6. Kök Taşı görevini uçtan uca bitir ve test et; ardından Gök ve Güneş taşlarını ekle.
7. Üç taş tamamlanınca mor bölgenin tek kapısını aç.
8. Mor bölgedeki sabit olayları ve Göz Piskoposu'nu bağla.
9. Kule içi, ilk Vaelor savaşı, scripted yenilgi, kuleden düşüş, Süvari diriltmesi ve Kaderbozan dönüşünü bağla.
10. Gerçek final savaşını ve dört `EndingStoryEvent` varyantını ekle.

Sinematik manifestleri:

- Genel hikâye: `assets/final-production-v6/story/cinematics/main-story/manifest.json`
- Final boss: `assets/final-production-v6/story/cinematics/final-boss/manifest.json`

Olay eşlemesi:

| Hikâye olayı | Asset kimliği |
|---|---|
| Kervan prologu ve Kara Harita Parçası | `caravan-prologue-v1` |
| Kök Taşı | `root-waystone-v1` |
| Gök Taşı | `sky-waystone-v1` |
| Güneş Taşı | `sun-waystone-v1` |
| Kırık Arşiv ve mor kapı | `archive-gate-v1` |
| Mülteciler/devriye/Piskopos/anı | `corrupted-region-v1` |
| Kader Merceği ve Vaelor ikinci form | `fate-lens-v1` |
| Scripted düşüş | `tower-fall-v1` |
| Kalpaklı Süvari diriltmesi | `rider-revival-v1` |
| Zırhlı dönüş | `fatebreaker-return-v1` |
| Dört epilog | `endings-v1` |

Kare gösterici PNG'leri sırayla oynatmalı, son karede beklemeli ve kendiliğinden loop etmemelidir. GIF yalnız geliştirici önizlemesidir. Diyalog ve seçenek metni görselin üzerine gömülmemeli, ayrı UI katmanında çizilmelidir.

## 11. Final boss için zorunlu akış

1. Vaelor salonundan önce autosave.
2. İlk savaş normal savaş ekranında başlar; oyuncu en az bir gerçek eylem yapar.
3. Vaelor ilk turun sonunda `Kaderin Hükmü` kullanır. Bu, AC ve normal savunmayı yok sayan `ScriptedDefeatStoryEvent` sonucudur.
4. Normal ölüm ekranı açılmaz; `tower-fall-v1` oynar.
5. `rider-revival-v1` oynar; Kalpaklı Süvari oyuncuyu diriltir ve Kaderbozan Zırhı verir.
6. Temizlenen kule yeniden düşmanla doldurulmaz.
7. Dönüşte `fatebreaker-return-v1` oynar; zırh ikinci kader saldırısını kırar.
8. Gerçek, kazanılabilir d20 savaşı başlar. Bu savaşta ölüm normal `DeathScreen` akışıdır.
9. Vaelor sıfır cana geldiğinde doğrudan yok edilmez; final kararı açılır.

Kalpaklı Süvari daha önceki bölümlere eklenmez, sürekli görev NPC'sine dönüştürülmez ve epilog hesabını değiştirmez.

## 12. Yeni içerik ekleme reçeteleri

### Yeni sınıf veya alt sınıf

1. `CharacterClass` veya uygun ana sınıftan türet.
2. Kısa, okunabilir özellikleri override et.
3. `ClassCatalog` kaydı ekle.
4. Başlangıç ekipman paketini belirle.
5. İkon/portre yolunu asset kataloğuna ekle.
6. Katalog ve başlangıç kiti testi ekle.

### Yeni eşya

1. `Weapon`, `Armor`, `Consumable` veya `QuestItem` türünü seç.
2. `ItemCatalog`/mağaza kataloğuna tanımla.
3. İkonu doğru final asset klasörüne koy.
4. Gerekirse `ItemSaveMapper` uyumluluğunu kontrol et.
5. Alış, satış, kuşanma/çıkarma ve save/load testi ekle.

### Yeni düşman veya boss

1. Uygun `EnemyNpc` alt türünü seç.
2. `Content/definitions/enemies-v1.json` kaydı ekle.
3. Sprite ve token yollarını asset kataloğuna ekle.
4. Can, AC, saldırı bonusu ve hasarı mevcut tier aralığında tut.
5. Savaş, ödül, ölüm ve deterministic seçim testi ekle.

### Yeni random encounter

1. Uygun `WorldEncounter` alt türünü seç.
2. İki anlamlı seçenek tanımla.
3. Her seçeneğe stat, DC, başarı ödülü ve başarısızlık cezası ver.
4. Ödül/ceza olayın bağlamıyla mantıklı olmalı; koşmak sebepsiz altın vermemeli, öğüt dinlemek sebepsiz para üretmemelidir.
5. Sahne assetini ekle ve katalog/test sayısını güncelle.

### Yeni yerleşim hizmeti

1. `WorldLocation` üzerinden hizmeti erişilebilir yap.
2. Ücret girişte değil gerçek işlem sırasında alınır.
3. Kısıtlı alanlar `AccessApproach` ailesiyle İkna/Gözdağı/Kimlik kontrolü yapar.
4. Pazar ve demirci satın alma/satma ekranına gider; doğrudan altın düşmez.

### Yeni hikâye olayı

1. Kararlı bir kebab-case olay kimliği seç.
2. Uygun `StoryEvent` alt sınıfını kullan.
3. Tetik koşulunu ve tek-sefer bayrağını tanımla.
4. Sonucu `StoryConsequence` alt sınıflarıyla uygula.
5. Görsel asset kimliğini manifestten seç.
6. Sonuçtan sonra autosave al.
7. Başarı, başarısızlık, save/load ve tekrar tetiklenmeme testi ekle.

### Yeni yankı, iz veya gizli yer

- Geçmişin sahneleri `Core/Story/Echoes.cs` içindedir. `Clue` izin hangi odada ve hangi noktada bulunduğunu, `Echo` sahnenin sayfalarını ve günlük satırını tutar. Noktanın adı `RoomDetails` içindeki adla aynı olmalı. Arşive giremeyen oyuncu için ikinci bir yer ver.
- Konuşma satırı `Ad|söz` biçiminde yazılır. Sayfa resmi `echoes` klasöründeki dosya adı ya da `oda:03/ors-bg` gibi bir oda resmidir. Oyunlu an için `EchoPlay` değeri ekle ve çizimini `EchoScreen.Play.cs` içinde yap. Oyunlu an kaybedilmemeli, klavyeyle de bitmeli.
- Odadaki noktanın o an ne söyleyeceğine `RoomNotes.Read` karar verir. Sıra: yeni iz, ejderha söylentisi, açık görev, sonradan anlam kazanan yer. Erken gelen oyuncuya sır verme.
- Haritada yeri öğrenilene kadar görünmeyecek durak `Core/World/SecretPlaces.cs` içine yazılır. Yeni bir `RoadSection` değeri ister, yolu ve adı o kesim açılınca belirir.
- Ejderhalar `Dragons.cs`, türkü görevi `ThirdVerse.cs`, Kharad’daki kapı `FathersHouse.cs` içindedir. `--echoes` hepsini ekrandan oynar.

### İnanç ve yoldaşlar

- Tanrılar, sözler ve son paragraflar `Core/World/Faith.Gods.cs`, oyuncunun anlatabildiği davranışlar `Faith.Deeds.cs`, düşler `Faith.Dreams.cs` içindedir. Yeni davranış oyunun var olan bir kaydından okunmalı ve `FaithTests` içindeki `Did` listesine eklenmeli, yoksa test düşer.
- Zar ve isabet kutsaması yalnız `PlayerCharacter.Favor` üzerinden geçer. İkinci bir bonus yeri açma.
- Yoldaşların kuralları `Core/Companions` klasöründedir. Yeni konuşma `CompanionScenes.Camp.cs`, itiraz `Conscience.cs`, final satırı `CompanionEpilogue.cs` içine yazılır. Defterden önce duyulamayacak söz `Secret` ile yazılır.
- Haritayı bir hedefle açarken `Host.ShowMapAt(hex)` kullan. Haritadan önce bir yoldaş sahnesi açılabilir, `CurrentScreen` hemen `MapScreen` olmayabilir.
- `--faith` ve `--companions` iki sistemi ekrandan oynar, `TogetherTests.cs` ikisini birlikte dener.

## 13. Asset üretim ve entegrasyon standardı

- Tam ekran sahne ve sinematik kare: 800x800 PNG.
- Sprite/ikon: gerçek alfa; renkli veya siyah sahte arka plan yok.
- Dosya adı: küçük harf, kebab-case, son ek `-v1`, `-v2`.
- Mevcut dosya yeniden adlandırılmaz; değişiklik yeni sürüm olarak eklenir.
- Her paket `manifest.json`/`manifest.csv` ve üretim notu taşımalıdır.
- Animasyon karesinde pivot ve hücre boyutu bütün karelerde sabit olmalıdır.
- UI yazısı asset içine çizilmez.
- Ana hikâye sinematiklerinde oyuncu saf siyah silüettir; böylece bütün ırk, beden ve sınıflar aynı sahneyi kullanır.
- Oyun GIF oynatmaz; PNG kare dizisini oynatır.

Asset ekledikten sonra dosyanın gerçekten yüklendiğini `%LocalAppData%\RetroRpg\missing-assets.log` ve ekran görüntüsü moduyla doğrula.

## 14. Test ve QA kontrol listesi

Her anlamlı değişiklikten sonra:

- [ ] `dotnet build RetroRpg.sln` 0 hata/0 uyarı.
- [ ] `dotnet run --project tests/RetroRpg.Tests` başarılı.
- [ ] Yeni sınıfın kalıtım testi var.
- [ ] Eski sürüm 1/2 save dosyası açılıyor.
- [ ] Autosave doğru anda alınıyor.
- [ ] D20'nin görünen ve uygulanan ham değeri aynı.
- [ ] 800x800 ekranda yazı taşmıyor, kaymıyor ve butonlara ortalanıyor.
- [ ] Tam ekranda kare oyun alanı oranı bozulmuyor.
- [ ] Eksik asset logu boş.
- [ ] Haritada fog of war ve görünür düşman/tehlike yok.
- [ ] Sprite üstü can barı yok.
- [ ] Envanterde kuşan/çıkar, satma ve save/load çalışıyor.
- [ ] Hikâye olayı ikinci kez istenmeden tetiklenmiyor.
- [ ] Başarısız kontrol ana hikâyeyi kalıcı olarak kilitlemiyor; yalnız bedel veya alternatif yol üretiyor.
- [ ] Dört finalin her biri test verisiyle ulaşılabiliyor.

## 15. Önerilen geliştirme sırası

1. Hikâye çekirdek sınıfları ve kayıt sürümü 4.
2. `StorySceneScreen` ve PNG kare oynatıcı.
3. Kervan prologu ve Kara Harita Parçası.
4. Yeşilgeçit/Kızılburç görev zinciri.
5. Kök Taşı uçtan uca; sonra Gök ve Güneş taşları.
6. Mor bölge kapısı ve sabit hikâye encounterları.
7. Göz Kulesi ve Kader Merceği.
8. İki aşamalı Vaelor akışı, scripted yenilgi ve Kaderbozan Zırhı.
9. Dört final ve dinamik epilog.
10. Save migration, ekran görüntüsü QA, performans ve son dengeleme.

Bir aşama kabul ölçütlerini geçmeden sonraki aşamaya geçilmemelidir. En kritik hedef, önce tek bir dar akışı uçtan uca oynanabilir hâle getirmek; sonra aynı basit kalıpla yeni içerik eklemektir.

## 16. Bilinen mevcut durum

- Karakter oluşturma, ırk/sınıf/geçmiş, özellik puanı, özet ve hikâye seçimi çalışır.
- 2D parşömen dünya haritası, küçük görünmez hexler, rota seçimi ve yürüyüş çalışır.
- Savaş, d20 animasyonu, saldırı türleri, sekiz durum etkisi, beş düşman davranışı, silah teknikleri, nadir ganimet, kaçış, ölüm ve autosave çalışır.
- Menü/biyom/savaş/yerleşim/han/kamp/hikâye/ölüm müzikleri, biyom ve mekân ortam katmanları ile savaş efektleri çalışır; müzik+ortam ve efekt sesleri ayrı ayarlanır. Hava, yer sesleri ve müzik gerçek kayıttır, `assets/final-production-v6/audio` altındaki `weather`, `places` ve `music` klasörlerinden çalar.
- 50 savaş dışı encounter, yerleşimler, mağaza, han ve muhafız erişimi çalışır.
- Kader Yolları: Göz Kulesi prologdan dört finale kadar oynanabilir; 46 sinematik karenin tamamı `StorySceneScreen`/`EndingScreen` içinde kullanılır.
- Hikâye kodu `src/RetroRpg.Core/Story/` altındadır: olaylar ve görevler `StoryCatalog`, tetik/zincir/işaretler `StoryDirector`, final kuralları `EndingRules`, durum `StoryProgress`. Yeni olay eklerken `StoryCatalog` içine aynı kalıpla ekle; aynı hexteki olaylarda liste sırası önceliği belirler.
- `CombatScreen` hikâye savaşlarını `CombatStoryEvent` ile oynatır. Scripted yenilgi `EnemyTurnResult.OpensDeathScreen == false` döner.
- Kaderbozan Zırhı mantıksal olarak tamdır (`EquipmentSlot.StoryLayer`) ve özel ikon/katman assetine sahiptir; ekipman katmanını oyuncu gövdesiyle çalışma zamanında birleştirme animasyon aşamasına bırakılmıştır. Vaelor iki ayrı final formu sprite'ını kullanır.
- `StoryModels.cs` artık yalnız hikâye yuvalarını (`StorySlotCatalog`) tutar.

Kod değişikliğine başlamadan önce `git status --short` ile çalışma ağacını kontrol et. Depo kökü bir üst klasördür ve kullanıcının başka dosyalarını da içerir; alakasız dosyalara dokunma.
