# İlanı okuyan oyuncu ne bilmeli?

27 Aralık 2026 · Yerel RetroRPG çalışma kopyası. Bu notlar yazar içindir. Son sütunu ilan metnine aynen taşıma.

## Yeşilgeçit panosunun gerçek yedi kaydı

Kaynak dizini `src/RetroRpg.Core/Story/`. Başlık ile günlükteki ad farklıysa oyuncunun ikisini eşleştireceği ortak bir yer, kişi veya iş kullan.

| Kimlik ve dosya | Günlük | İlanda açıkça söyle | İlk varışa veya keşfe bırak |
|---|---|---|---|
| bell-notice · BellQuest.cs | Suyun Altındaki Çan | Tomas ile Milo üç gecedir dönmedi. Tomas’ın eşi yardım istiyor. İlk durak Saz Bentleri’ndeki değirmen. Alden’le konuş. | Çarkın neden döndüğü, sudaki sesler ve ailelerin kararları. Teklif edilen parayla gerçekten ödeneni ayır. |
| mine-notice · SlateMines.cs | Son Vardiya | Ustabaşı Grum Arduvaz Ocakları’nda kaybolan üç işçiyi arıyor. Ocak girişine git. Çan işaretlerinin neden önemli olduğunu oyuncunun bildiği kadarıyla söyle. | Çan dizisi, son vagonun sırrı ve gizli dal. Keçi şakası açıklamanın önüne geçmesin. |
| ash-letter · AshHighlands.cs | Son Sefer | Kül Yaylası’nda lav yükseliyor. Rhea salı götürmüş. İskelede ona yetişip insanları tahliye etmeye yardım et. | Mektubu yazanla muhatabını karıştırma. Taşıma sırası, salın sınırı ve hamle bedeli karar anında net olsun. |
| post-notice · GlacierMonastery.cs | İade Adresi | Buzul Manastırı’nda eski mektupları sahiplerine ulaştıracak okuryazar biri aranıyor. Posta masasında Yrsa’yla görüş. | Adreslerin doğru eşleşmeleri ve kişisel mektup. Kuzgunun esprisini görev anlaşıldıktan sonra kullan. |
| pine-notice · FrostpinePass.cs | Yokuş Yukarı Uçulur | Ayazçam Geçidi’ndeki bekçi Haldor kanatlı bir yaratık için yardım arıyor. Önce bekçiyle görüş. Avcıların iddiasını gerçek gibi yazma. | Yavrunun kimliği ve kızak çözümü. Oyuncuya öldürme emri verme. |
| lamp-notice · LanternSpur.cs | Güneşi Kiraya Veren Adam | Fenerli Maden’e on bir gündür gün ışığı ulaşmıyor. Saatçi Nixie eski ayna düzeneğini incelemek için yardım istiyor. Madene git. | Arızanın nedeni, suçlu ve çözüm. Fennik’in iddiası kanıt değildir. |
| ford-notice · BirchFord.cs | Mühür Kimde? | Akhuş Köprüsü’nde bir günlük nöbet için okuryazar biri aranıyor. Geçenlerin yükünü ve tarifeyi kontrol edeceksin. Köprüde Mabel’le görüş. | Müfettişin kimliği ve mühür şakası. Okuryazarlık oyunda sınanmıyorsa mekanik şart gibi sunma. |

## Nerede ne gösteriliyor?

- `src/RetroRpg.Core/World/Inn.cs` içindeki Notices ve AvailableNotices güncel listedir. Pano yalnız Yeşilgeçit’te bu yedi işi sunar. Koşullar uygun değilse daha az ilan görünür. Başka hanlara bu listeyi kopyalama.
- `src/RetroRpg.Game/Screens/InnScreen.cs` içindeki View.Board doğrudan notice.Pages[0] metnini önizleme olarak kullanıyor. Read okundu işaretini kaydedip ShowInnStory çağırıyor. Uzun ayrıntı metnini aynı küçük alana sıkıştırma. `InnArt.cs` kâğıtların yerlerini belirler.
- `MainGameForm.ShowStory` → `StoryReelScreen.cs` veya `StorySceneScreen.cs`. Film ayrı JSON altyazısı okuyabilir. StorySceneScreen metni görüntü karesine göre seçer. Pages dizisine satır eklemek tek başına yeni ekrana geçildiğini kanıtlamaz. Kabul öncesi ayrıntıyı film geçildiğinde de erişilebilir tut. Mevcut sinematiği kaldırma.
- `StoryEvent.cs`, `StoryDirector.cs`, `StoryCatalog.cs`, `Quest.cs`, `StoryConsequence.cs` ve ilgili görev sınıfında tetikleyiciyi, adı, değişkenleri, kabulü ve gerçek sonuçları izle. Yer adıyla görev konumunu doğrula. Harita sabitlerini metin hatasını gidermek için oynatma.
- `Screens/JournalScreen.cs` içindeki ListedQuests farklı sistemleri birleştiriyor. DrawDetails etkin hedefi, notu ve açıklamayı farklı kutularda gösteriyor. Açıklama alanı 358×111. Metni kırpmadan sığdır. Kabulden sonra ilk hedef, ara aşamalar ve bitiş notu ayrı ayrı okunmalı.
- Son Un Arabası bir pano ilanı değil. `FlourCartQuest.cs` ve InnScreen üzerinden Marta’yla konuşmadan başlar. Köprüde kimin neden beklediğini ve ilk adımı kontrol et. `RootsQuest.cs` ve StoryCatalog ile diğer oynanabilir yan görevleri de tara.
- Yerel işler için `src/RetroRpg.Core/LivingWorld/LivingQuests.cs`, `Content/LivingWorld/03-DYNAMIC_QUESTS.json` ve `07-DIALOGUES.json` birlikte okunmalı. [40 görevlik başlangıç dizini](YEREL_GOREVLER.md) yalnız bir envanterdir. Üretim dosyasını doğrula. Draft klasörleri eski önerilerdir.
- Evren ve halklar için documents/EVRENIN_HIKAYESI.md ve HALKLAR_VE_ISIMLER.md. Yazar taslaklarında sonlar açıkça yazılıdır. İlan yazarı bunların tamamını bilemez. Oyuncunun seçtiği kule adı Nerat. Kodda eski Göz Kulesi adı da kalmış. Bu işte genel isim değişikliğine girişme.
- Önceki belgelerde Orhan ve Emine görebilirsin. Bu akışta değirmenci Alden, Yeşilgeçit fırıncısı Marta. Akhuş’taki peynirci Marta ile fırıncıyı birleştirme. Aynı adı taşıyanları yer ve kimlikle ayır. Enver adını koru.
