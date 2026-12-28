# Kod haritası

**Görev metinleri** — [Yedi ilan, olaylar, sinematik altyazıları ve günlük](gorev-anlatimi/KAYNAKLAR.md).

Tüm yollar `RetroRPG` kökünden başlar. Aşağıda Core, `src/RetroRpg.Core` klasörünü, Game ise `src/RetroRpg.Game` klasörünü ifade eder.

## Oyun akışı ve sorumluluklar

| İş | Önce oku | Birlikte kontrol et |
|---|---|---|
| Başlangıç, pencere, geçiş | Game/Program.cs, Game/MainGameForm.cs | Game/Screens/GameScreen.cs, Game/GameDesignRootLocator.cs |
| Oturum ve ilerleme | Core/Game/GameSession.cs | Core/Story/StoryProgress.cs, Core/Persistence/SaveModels.cs |
| Karakter oluşturma | Game/Screens/CharacterCreationScreen.cs, CharacterCreationDraft.cs, CreationLayout.cs, CreationStats.cs | AttributeAllocationScreen.cs, CharacterSummaryScreen.cs, StorySelectionScreen.cs |
| Irk, sınıf, geçmiş, NPC | Core/Characters/CharacterRace.cs, ClassCatalog.cs, CharacterBackground.cs, EnemyCatalog.cs | CharacterClass.cs, PlayerCharacter.cs, CharacterStats.cs, ilgili *Class.cs |
| Harita ve yolculuk | Core/World/RoadNetwork.cs, RoadWalk.cs, Roads.txt | Game/Screens/MapScreen.cs, Core/World/HexMap.cs, HexTile.cs, FrontierRegion.cs |
| Karşılaşma, yerleşim, muhafız | Core/World/WorldEncounter.cs, EncounterChoice.cs, WorldLocation.cs, SocialAccess.cs | Game/Screens/EncounterScreen.cs, LocationScreen.cs, GuardDialogueScreen.cs, InnScreen.cs |
| Savaş kuralları | Core/Combat/CombatService.cs, DiceRoll.cs, DiceRoller.cs, ClassPower.cs | EnemyBehavior.cs, StatusEffect.cs, ICombatant.cs, Core/Items/WeaponTechnique.cs |
| Savaş çizimi ve seçim | Game/Screens/CombatScreen.cs ve .Formation.cs, .Bag.cs, .Animation.cs | Game/RollingD20.cs, RollingDamageDie.cs, CombatAudio.cs, BattleWounds.cs, InjuredPose.cs, WeaponGrip.cs |
| Envanter ve alışveriş | Core/Items/Inventory.cs, Item.cs, ItemCatalog.cs, ShopCatalog.cs, LootGenerator.cs | Game/Screens/InventoryScreen.cs, ShopScreen.cs, CampScreen.cs, Core/Persistence/ItemSaveMapper.cs |
| Görev ve seçim | Core/Story/StoryCatalog.cs, StoryDirector.cs, StoryEvent.cs, StoryConsequence.cs, Quest.cs | StoryProgress.cs, StoryModels.cs, EndingRules.cs, RememberedPerson.cs |
| Hikâye ekranları | Game/Screens/StorySceneScreen.cs, StoryReelScreen.cs, JournalScreen.cs, EndingScreen.cs | MainGameForm.ShowStory, Core/Story/CinematicLibrary.cs |
| Görüntü ve ses | Game/UiTheme.cs, PixelButton.cs, UiImages.cs, CharacterArt.cs, CombatOutfit.cs | Core/Rendering, Game/GameMusic.cs, GameAmbience.cs, CombatAudio.cs |
| İçerik ve asset kökü | Core/Assets/DefaultAssetCatalog.cs, AssetCatalog.cs, Core/Content/ContentDefinitionLoader.cs | Content/manifests/asset-catalog-v1.json, assets, characters, items, maps, scenes, tilesets, ui |

## Kalıtımı takip et

- `GameEntity → Npc → EnemyNpc → BiomeEnemyNpc`. Ad ile görsel bilgisi ortak tabanda. `FriendlyNpc` de `Npc` üzerinden gelir. `EnemyNpc` savaş sözleşmesi `ICombatant` uygular.
- `CharacterClass → FighterClass → ChampionClass / BattleMasterClass`. Sınıf ailesinin örneği [FighterClass.cs](../src/RetroRpg.Core/Characters/FighterClass.cs). On iki sınıf ailesinin seçimlerini `ClassCatalog` üzerinden izle. Irkların on bir uygulaması ve `RaceCatalog` tek [CharacterRace.cs](../src/RetroRpg.Core/Characters/CharacterRace.cs) içinde.
- `Quest → SideQuest → BellQuest`. Bir görev içinde kararların sonuçlarını `StoryConsequence` sınıflarıyla uygula. Ekrandaki metin, envanter, güven ve görev durumu aynı değişimi anlatmalı.
- `Armor → FatebreakerArmor` için Core/Items/LegendaryArmor.cs dosyasına bak. Öykü zırhı ayrı `StoryLayer` yuvasını kullanır.

## Yeni bir görevi bağlama sırası

1. [BellQuest.cs](../src/RetroRpg.Core/Story/BellQuest.cs) gibi tek bir dosyada sabit kimlikleri, konumu, hedefleri, olayları, koşulları ve sonuçları tanımla. Metin değişirken kayıt kimlikleri sabit kalsın.
2. [StoryCatalog.cs](../src/RetroRpg.Core/Story/StoryCatalog.cs) içinde görevin ve olaylarının kaydını kontrol et. [StoryDirector.cs](../src/RetroRpg.Core/Story/StoryDirector.cs) içindeki `EventOnStep`, `EventOnSearch`, `EventAtInn`, `Markers` ve `ResumeEvent` akışlarından ilgili olanları izle. Han ilanlarını ayrıca `InnScreen` oluşturur.
3. `MainGameForm.ShowStory` ve sahne ekranı üzerinden oynat. Karar uygulaması tek kez olmalı. Varış, arama, yarıda kayıt, tekrar giriş, ödülün ikinci kez verilememesi ve günlüğün yeni hedefi test edilmeli.
4. Koordinat, patika ve erişim kuralını birlikte test et. Yalnız haritaya simge koymak rota sağlamaz. `Roads.txt` Core projesine gömülü kaynaktır. `StepOnRoad` komşuluğu ve engeli doğrular. Kayıt `RoadKey` saklar. Eski konumu yükleyince `Resolve` ile geçerli noktaya dönüşü kontrol et.
5. Çoğu ekran 800×800 mantıksal tuvalde çizilir. Harita geniş ekranı kullanır. Piksel görünümünü, Türkçe harfleri, uzun metni, okuma modunu ve fare isabet alanlarını kontrol et. Zar animasyonunda sonuç için ikinci rastgele sayı üretme.

## Sinematikleri oyuna bağlama sınırı

[StoryReelScreen.cs](../src/RetroRpg.Game/Screens/StoryReelScreen.cs) 24 kare/sn, 400×270 piksel ve tek bitmap kullanır. `PlayReel=true` olan olayda PNG ile aynı kökte JSON (Frames, Subtitles), MP3 ve ZLib bekler. ZLib akışında önce tam kare, sonra 32 bit piksel XOR farkları var. Atlamak karar seçmemeli. Ses açılmazsa da zaman ilerlemeli.

Y10’un MP4 montajı `qa/Y10-Tam-Duello-TR` altında. Bu dosyayı tek başına bir görsel yoluna yazmak oynatmaz. Kullanıcı entegrasyon isterse onaylı masterı, 3:2 oranını ve 400×270 hedefini, ses seviyesini, altyazı zamanlarını, oynatmayı atlama ve otomatik kayıt koşullarını beraber değerlendir. Mevcut Saz Bentleri örneğinin yolunu koru.
