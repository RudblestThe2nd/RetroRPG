# 08 • Gizli dünya hikâyeleri ve keşifler

## Claude için uygulama promptu

RetroRPG üzerinde bu aşamanın ana geliştiricisisin. Önce [ana planı](00_ANA_PLAN.md) oku. [Önceki aşamanın](07_HAVA_VE_MEVSIMLER.md) kabul kaydını kontrol et. Görevini koda, mevcut oyun ekranlarına ve kayıt sistemine bağla. Gerçek testleri çalıştır ve sonucu aşağıya yaz. Bu dosyayı okumak veya yalnız tasarım yazmak işi tamamlamaz.

## Oyuncunun göreceği sonuç

Merak eden oyuncu bir ev, defter, taş veya unutulmuş işaretten tarihin peşine düşebilsin. Dünyayı serbest gezmek sırların yanlış sırada açılmasına yol açmasın.

## Uygula

1. GOREVLER_VE_ITIBAR.md bölümler 4, 9 ve 12, HIKAYE_VE_SINEMATIKLER.md bölümler 6 ve 15, SINEMATIKLER_VE_SANAT_YONETIMI.md, oda atlası, StoryDirector ve mevcut sahne kataloğunu karşılaştır. Y01–Y11 için mevcut durum, eksik tetik, gereken kanıt, oyun içi erişim ve geri dönüş yolunu çalışma kaydına özetle. Çalışan sahneyi çoğaltma.
2. Kızılburç arşivinden Drakmor paylaşımına, en az bir taş sonrasında Yelhisar’daki demirhaneye, Ayazçam batısındaki Voss evine, Marcus’un defterine ve mektubuna ilerle. Y07’de ikinci taş ve Kırık Arşiv koşullarını koru. Ardından Kharad tutanağı, Aldren mezarlığı, gizli çadır ve sürgündeki ressamın okuluna ulaş.
3. Oyuncu yalnız bulduğu kanıtı günlüğünde görsün. Gizli çadırı önceden haritada işaretleme. Önce ziyaret edilmiş bir yer yeni bilgiyle anlam kazansın. Defter açıldığında uygun mevcut sinematiği başlat. Atla, tekrar izle, yarıda kaydet ve dönüş yolları tek seferlik etkileri çoğaltmasın. Marcus düellonun görgü tanığı olmasın. Son anlatının kaynağı Gorak’ın kendi kayıtlarıdır.
4. Hayatta kalan altı ejderhayla ilgili özgün izleri ve belgede kesinleşmiş karşılaşmaları işle. Seralyth gerçek yaşı varsa onu kullanır. Vhorag maden anlaşmasıyla, Naerys gemici sohbetleriyle, Elarion değişmiş ormanla ilişkilidir. Kharzeth isteğe bağlı ve gerçek ikinci Vaelor savaşından zor olmalı. Azrathor’un bedenine veya Mercek bağlantısına dair açık kararı zorla sabitleme.
5. Elenor Aelthir hayatta ve sürgündedir. Enver Aldren’in ve Gorak’ın hikâyesi güncel belgeyle tutarlı kalsın. Pano, çekmece, oyuk ve gizli nesneler mevcut beyaz fare vurgusuyla etkileşsin. Gizli hedefe rota ancak konumu öğrenilince açılsın.

## Kabul

- Erken mezarlık ziyareti, ters sırada araştırma ve gerekli taşlardan sonra geri dönüşü dene. Kapalı bilgiyi seçenek, dosya etiketi, NPC tepkisi veya günlük sızdırmasın.
- Ormanın üç sonucu altında alternatif kanıt yolu çalışsın. Altı ejderhanın kimliklerini say. Kharzeth’e girmeden ana hikâye bitsin.
- Y01–Y11 zincirini doğal tetiklerle geç. Hazır olmayan sinematikleri, kullanılan geçici anlatımı ve gerçek dosya durumunu ayrı ayrı raporla.

## Çalışma kaydı

- Durum — Tamam
- Başlangıç durumu ve mevcut kod —
  - **Hazır olanlar**: zincirin yerleri oda olarak vardı (arşiv `01-05`, okuma odası `08-06`, demirhane `03-08`, sicil `03-09`, Voss evi `01-04`, klan salonu `03-10`, mağara `03-11`, çadır `03-12`, okul `03-13`, iki ailenin evi `06-16`, anlaşma mahzeni `06-18`).
  - **Eksikler**: Y01–Y11 sahnelerinin hiçbiri, günlükteki yeri, altı ejderhadan beşi, YG-03 ve YG-06 oyunda yoktu.
  - **Kapatılan bilgi sızıntıları**: Voss evindeki pencere ve çekmece, sicil, klan kürsüsü ve örs koşulsuz konuşuyordu. Oda adları ve Ayazçam çizimindeki iki kapı mağarayı ve kampı ele veriyordu.
- Y01–Y11 özeti —

| Sahne | Nerede ve nasıl açılır | Eksik kalan |
|---|---|---|
| Y01 Kızıl Gece | Yeni oyunda kervandan önce kendiliğinden | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y02, Y03, Y04 | Arşivde ya da okuma odasında iki iz ve bağ | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y05 Taç ve örs | En az bir Yol Taşı. Demirhane ile şehir sicili | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y06 Son Tanık | Voss evi. Pencere ile çift dipli çekmece | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y07 Mektup | İki taş ve Kırık Arşiv. Aynı ev | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y08 Bir kralın son emri | Voss evi ile Kharad’daki kürsü | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y09 Dördüncü taş | Marcus’un krokisi ile mezarlıktaki gümüş, sonra kroki bulmacası | Animasyon ve seslendirme yok, geçici resimli anlatım |
| Y10 Bir gümüş borç | Saklı mağaradaki kutu ile mezardaki gümüş | Geçici anlatım: resimli sahne. Düello filmi `qa/Y10-*` altında ayrı işte, hazır olunca `EchoScreen` yerine bağlanabilir |
| Y11 Hâlâ bekleyen imparator | Akhuş’taki okul. Çocuk resmi ile takılan müzik kutusu | Animasyon ve seslendirme yok, geçici resimli anlatım. Müzik kutusunun sesi kodla üretildi, kullanıcının gerçek kayıt kuralına uymuyor, değişecek |

- Son doğrulanan adım ve değişen dosyalar —
  - **Kurallar**: `Core/Story/Echoes.cs` (iz, bağ, sahne, sıra), `Dragons.cs`, `ThirdVerse.cs` (YG-03), `FathersHouse.cs` (YG-06), `PainterVisit.cs` (Elenor’un kararı ve odadaki noktanın o an ne söylediğini seçen `RoomNotes`), `Core/World/SecretPlaces.cs` (beş gizli yer). `RoadNetwork.cs` ve `WorldChanges.cs` bu yerlerin adını ve yolunu öğrenilene kadar saklar.
  - **Ekranlar**: `EvidenceScreen.cs` (pano, ip, yankılar, ejderhalar), `EchoScreen.cs` ile `EchoScreen.Play.cs` (sahne ve oyunlu anlar), `PeaksScreen.cs` (kroki). `MainGameForm.Cover` ve `Uncover` üst üste açılan ekranları ve müziği korur. `InvestigationScreen`, `RoomAtlas`, `RoomDetails`, `JournalScreen`, `MapScreen`, `WorldMapArt`, `SettlementDrawings` bunlara bağlandı.
  - **Resimler**: 33 anı ve ejderha resmi `assets/final-production-v6/echoes` ve `rooms/09/mezarlik-bg.png`. Kharzeth’in savaş, kaçınma ve üç yaralı karesi `characters` altında.
  - **Testler**: `EchoTests.cs`, `HiddenStoryTests.cs`. Ekran denetimi: `EchoChecks.cs`. `SoakChecks.cs` gizli hikâyeleri de rastgele oynar.
- Alınan kararlar ve kayıt uyumluluğu —
  - **Kanıt Defteri**: oyuncu odalardaki izleri toplar, doğru ikisini iple bağlar. Yanlış bağ ceza vermez, nedenini söyler. Defter kaç iz kaldığını ve sonraki yerin adını yazmaz, yalnız son günlük satırını hatırlatır.
  - **Sıra ve koşul**: zar, sınıf ya da reddedilen arşiv zinciri kilitlemez. Yol Taşı eksikse o nokta neyin eksik olduğunu söyler. Koşul önceden geçildiyse sahne geriye dönük açılır.
  - **Oyunlu anlar**: Y01’de ezgi bütün çalar, Y06’da KONUŞ düğmesi silinir ve Marcus susar, Y07’de mektup parmakla okunur, Y09’da kroki dağlara oturtulur, Y10’da alev avuçla korunur, Y11’de ezginin son notası bulunur. Hiçbiri kaybedilmez, hepsi klavyeyle de yapılır.
  - **İzleme**: atlanan sahne izlenmiş sayılır, yarım kalan aynı sayfadan sürer. YENİDEN İZLE hiçbir şey eklemez. Lilia’nın son sahnesi yalnız seyirciye gösterilir, defterde kanıt olarak geçmez.
  - **Mezarlık ve mağara**: mezarlık patikanın üstündedir, bilmeden de gidilir ama taşlar bir şey açıklamaz. Mağaranın yolu ancak tepeler hizalanınca haritada belirir.
  - **Elenor**: bütün defter +25, yalnız askerî kayıtlar +10, susmak 0 ve ertesi gün yeniden sorulabilir. Finalleri değiştirmediği testle sabittir.
  - **Ejderhalar**: Seralyth, Vhorag, Naerys, Kharzeth ve Elarion’la karşılaşılır. Azrathor yalnız üç izdir, bedeni ve çekirdeği açık bırakıldı. Oyunda yaş alanı olmadığı için Seralyth yetişkinlik cümlesini kullanır. Kharzeth isteğe bağlıdır. Aynı kahraman düz saldırıyla ikinci Vaelor’u %65, Kharzeth’i %24 yendi.
  - **Kayıt**: `echo:`, `dragon:`, `verse:`, `house:` bayrakları ve iki yan görev eklendi. SaveVersion 5 kaldı. Kervanı geçmiş eski kayıt açılışa dönmez.
  - **Yazı akışı (kullanıcı isteği)**: geçmiş sahnelerinde hiçbir söz kendiliğinden gelmez ya da geçmez. Her tıklama bir söz getirir, son sözden sonra sayfayı geçirir.
  - **Kızıl Gece (Y01) kullanıcının işi**: kullanıcı konsepti beğendi, görselleri ve sahneyi baştan kendisi değiştirecek. Bu iş burada yapılmayacak, şimdiki resimler yer tutucudur. Belgede olup oyunda olmayanlar:
    - Atölye: Elenor’un müzik kutusunun son dişlisini takması, Lilia’nın yıldızına ad koyması.
    - Meclis: Enver’in maaş defterini açması, pencere altında ailelerine kavuşan askerler, kapıda bekleyen Saren, Cedric ve Marcus. Elenor’un “Çocuklarımız bu masaya aynı kavgayla oturmasın.” sözü.
    - Sofra: Evelyn’in fazladan tabağı, Marcus’un kılıcının sandalyeye takılması, kutunun ikinci dönüşü.
    - Saldırının tamamı: Cedric’in kapıyı tutması, Marcus’un masanın altında kalması, Saren’in düşmesi, Enver’in dövüşü, devrilen lamba, ocak önündeki son.
    - Sonrası: Evelyn’in eli, devrik şah, kurma anahtarı, diz çöken Enver. Yazıda var, resimde boş bir sofra duruyor.
    - Kutunun çarkının kervan tekerine dönüşmesi.
    - İki belge ayrışıyor: `HIKAYE_VE_SINEMATIKLER.md` ezginin açılışta eksiksiz duyulduğunu, `SINEMATIKLER_VE_SANAT_YONETIMI.md` son notanın gelmediğini yazıyor. Oyunda eksiksiz çalıyor, çünkü oyuncu Y11’de bu notayı hatırlıyor.
  - **Belgeden sapma**: Y01’in süreye bağlı film kurgusu yerine oyuncunun geçtiği on sayfa var. Voss evinin eski kısa bağlantıları kaldırıldı, yönü artık yankılar gösteriyor.
- Derleme, test sayıları, ekran denetimi ve kanıt yolları —
  - Release derlemesi 0 uyarı, 0 hata. 344 testin tamamı geçti, 16’sı bu aşamada eklendi.
  - `--echoes`: 230 görüntü, eksik resim ve taşan yazı yok. Diğer 44 denetim kipi hatasız.
  - `--soak` 1–12: on iki rastgele oyun, toplam 20350 hamle, çökme ya da bozuk kayıt yok.
- Oyunda nasıl denenir —
  1. Yeni oyun başlat, Kızıl Gece’nin geçici resimli açılışını geç.
  2. Kızılburç’ta arşiv olayını bitir. MEKÂNLAR içinden Yol arşivi ve harita masasını aç, harita masasını ve taş nişi incele.
  3. Sol üstteki DEFTER düğmesinden iki izi bağla, YANKIYI DİNLE.
  4. Günlükte İZLER bölümü aynı defteri açar. Oradan önceki sahneler yeniden izlenir.
  5. Ejderhalar için Buzul Manastırı çan kulesindeki korkuluğa, Kül Yaylası cam ocağına ve Kharad’daki anlaşma masasına bak.
  6. Fener Koyu’na gidince türkü görevi, Arduvaz’da ÇEVREYİ ARA ile kapı görevi açılır.
- Eksik, engel veya devam adımı — Engel yok. Oyunda Y01–Y11’in hiçbir animasyonu yok, hepsi yazılı sabit resim. Y10 düellosunun filmleri ayrı işte (`qa/Y10-*`), oyuna bağlanmadı. Müzik kutusuna gerçek kayıt konacak, adayları kullanıcı dinleyip seçecek.
- Son düzeltme oturumu, 25 Aralık 2026 —
  - Kharzeth artık 28 + 5 × seviye can, zırh 13 ve d10 vuruş taşır, çocuğa cevap verilirse canı 6 azdır. İkinci Vaelor’dan her sınıfta daha zordur. İkisi aynı donanım, seviye ve tohumla ölçülür. Yukarıdaki %65 ve %24 eski ölçümdür.
  - Y10 filmi izlendi. Konuşmalar ve olay sırası oyundaki Y10 ile aynı. Dağıtım hakkı kaydı bulunmadığı için oyuna eklenmedi. Ayrıntı [toplu raporun](RAPOR_06_10.md) 13. bölümünde.
  - Y02–Y09 ve Y11 hâlâ sabit resimdir. Y01 kullanıcıdadır.
- Bağımsız kabul sonucu — 28 Aralık 2026. Erken keşif, bilgi sırası, alternatif yollar ve ejderha testleri geçti. --echoes 448 görüntü üretti. Açılış 212 kare kullanıyor. Sabit anlatımları animasyon olarak saymadık. Mevcut müzik kutusu sesi kullanıcı kararıyla kalıyor. Release derlemesi hatasız ve uyarısız. 409/409 test geçti. Yerel denetim çıktıları `qa/kapanis-test` altında. Görseller örnekleme ile incelendi.

Kabulden sonra sıradaki dosya [Tanrılar ve inanç](09_TANRILAR_VE_INANC.md).
