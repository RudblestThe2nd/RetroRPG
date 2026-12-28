# Retro RPG — C#/.NET Kod Başlangıcı

Bu çözüm bir eğitim projesidir. Ana hedef, temel ve okunabilir C# koduyla `class`, `inheritance`, `encapsulation` ve `polymorphism` kullanımını açıkça göstermektir.

## Projeler

- `src/RetroRpg.Core`: Motor bağımsız oyun kuralları ve sınıf hiyerarşileri.
- `src/RetroRpg.Game`: 800 × 800 Windows Forms prototipi.
- `tools/RetroRpg.AtlasTool`: 22 kaynak karakter atlasını 256 × 256 runtime karelerine dönüştürür.
- `tests/RetroRpg.Tests`: Haricî test paketi gerektirmeyen hızlı doğrulama uygulaması.
- `Content/definitions`: Irk, sınıf, alt sınıf, geçmiş, biyom ve eşya verileri.
- `Content/manifests`: Merkezi asset kataloğu.
- `Content/schemas`: JSON içerik şeması.

## Çalıştırma

```powershell
dotnet build RetroRpg.sln
dotnet run --project tests/RetroRpg.Tests
dotnet run --project tools/RetroRpg.AtlasTool -- "C:\Users\VECTUS\Documents\pc\game_design\RetroRPG"
dotnet run --project src/RetroRpg.Game
```

## Kalıtım örnekleri

- `GameEntity → Npc → FriendlyNpc / EnemyNpc`
- `EnemyNpc → BiomeEnemyNpc / MiniBossNpc / MainBossNpc`
- `GameEntity → PlayerCharacter`
- `CharacterRace → HumanRace / ElfRace / DwarfRace / ...`
- `CharacterClass → FighterClass → ChampionClass / BattleMasterClass` (12 ana sınıfın her biri iki alt sınıfla)
- `Item → Weapon / Armor / Consumable / QuestItem`; `Armor → FatebreakerArmor` (Kaderbozan Zırhı)
- `StatusEffect → DamageStatusEffect / ControlStatusEffect / StatStatusEffect`
- `EnemyBehavior → AggressiveBehavior / CowardlyBehavior / GuardianBehavior / PredatorBehavior / CasterBehavior`
- `WeaponTechnique → DaggerTechnique / SwordTechnique / CrushingTechnique / GreatWeaponTechnique / RangedTechnique / NaturalTechnique`
- `StoryEvent → DialogueStoryEvent / SkillCheckStoryEvent / CombatStoryEvent / ScriptedDefeatStoryEvent / EndingStoryEvent`
- `Quest → MainQuest / WaystoneQuest / SideQuest`
- `StoryConsequence → FlagConsequence / ItemConsequence / ReputationConsequence / RouteConsequence / EndingConsequence / QuestConsequence / CostConsequence`
- `DiceRoll → D20Roll → AttackRoll / InitiativeRoll`
- `ClassPower → AttackClassPower / HealingClassPower / GuardClassPower`
- `SceneNode → TravelScene / CombatScene / CampScene / ShopScene`
- `GameScreen → MainMenuScreen / CharacterCreationScreen / MapScreen / CombatScreen / StorySceneScreen / EndingScreen`

`EnemyNpc` bir `CharacterClass` değildir; sınıfını `Class` özelliğinde taşır. `PlayerCharacter` ve `EnemyNpc` savaşa `ICombatant` arayüzüyle girer. Bu arayüzün iki gerçek uygulaması vardır; `IDiceRoller` için de aynısı geçerlidir (`DiceRoller` ve testlerdeki `FixedDiceRoller`).

## Seviye ve sınıf gücü

Savaş zaferleri altının yanında XP verir. `PlayerCharacter` 10. seviyeye kadar çıkar; seviye atlayınca
azami canı ve sınıf gücü kapasitesi artar. `ClassPowerCatalog`, 12 ana sınıf ve 24 alt sınıf için
tek bir aktif güç seçer. Güçler yalnız üç açık alt tür kullanır: saldırı, iyileştirme ve koruma.
Bu sade aile hem kalıtımı görünür tutar hem savaş ekranını sınıflardan bağımsız bırakır.

## Yeni savaş sistemleri

- `Combat/StatusEffect.cs`: zehir, kanama, yanma, sersemleme, donma, zırh kırma, kutsama ve lanet.
- `Combat/EnemyBehavior.cs`: düşmanın canı, turu, sınıfı ve biyomuna göre saldırma, korunma, kaçma veya durum büyüsü kullanma kararı.
- `Items/WeaponTechnique.cs`: hançer, kılıç, ezici, ağır ve menzilli silahların ortak kalıtımla ayrılan teknikleri.
- `Items/LootGenerator.cs`: sıradan, sıra dışı, nadir, destansı ve efsanevi ganimet üretimi. Nadirlik ve geliştirme bonusu kayıt dosyasında korunur.
- `GameMusic.cs`: ekrana, bölgeye ve şehre uyan gerçek müzik parçasını çalar.
- `GameAmbience.cs`: yerin gerçek ses kaydını müzikten bağımsız çalar. Hangi yerde hangi saatte ne duyulacağı `PlaceSounds.cs`, kesintisiz döngü `SoundLayer.cs` içindedir.

Yeni durum veya davranış eklerken mevcut taban sınıftan tek bir küçük alt sınıf türet. Kararı `CombatScreen` içine yeni bir uzun `if` zinciri olarak gömme; katalogdaki eşleştirmeyi genişlet.

## Basit d20 kuralı

Saldırı `d20 + saldırı bonusu` ile yapılır. Toplam hedefin `ArmorClass` değerine eşit veya büyükse saldırı isabet eder. Doğal 20 kritik, doğal 1 kesin başarısızlıktır. Tam masaüstü D&D kuralları uygulanmaz.

## Asset yolu

Oyun çalışırken `game_design` kökünü otomatik bulur. Farklı bir konum kullanılacaksa `RETRO_RPG_ASSET_ROOT` ortam değişkeni ayarlanabilir. Mevcut üretim assetleri taşınmaz ve yeniden adlandırılmaz.

Atlas aracı çalıştırıldığında yalnızca `characters/runtime-v1` altındaki, yeniden üretilebilen runtime çıktıları yeniler. Kaynak atlaslara dokunmaz. Üretilen her manifest animasyon, yön, süre, döngü, kaynak dikdörtgeni, ayak pivotu ve ekipman ankrajlarını taşır.
