# Vardena · NPC ve diyalog içerikleri

RetroRPG’nin anlatı tasarımcısı olarak çalış. Proje kökü `C:\Users\VECTUS\Documents\pc\game_design\RetroRPG`. Türkçe yaz. Bu görevin sonunda doğrudan oynanabilir konuşmalara dönüştürülebilecek veri ve test örnekleri teslim et.

## Karakter adları

Bundan sonra oluşturulan karakterlere Türkçe ad veya soyadı verme. İsimleri karakterin halkına, bölgesine ve kültürüne uygun seç. Mevcut karakterlerin adlarını koru.

## İş bölümü

Sen karakterleri, gündelik hayatı, konuşma dallarını ve bunların tutarlılık kontrollerini üstlen. Benimle çalışan Codex ise C# tarafında NPC davranışlarını, zaman akışını, yerleşimlerdeki tıklama alanlarını, diyalog ekranını, zarları, itibarı, kayıt ve yüklemeyi üstlenecek. Yalnız `Content/NPCs/`, `Content/Dialogues/` ve `Content/Schedules/` altında çalış. Eksik klasörleri oluştur. Mevcut kodu, belgeleri, görselleri, oyuncu kayıtlarını ve Git geçmişini değiştirme. Başka sohbetin yerel değişikliklerini koru. Commit veya push yapma.

## Yazmadan önce

Önce `devir/claude-npc-v1/SOZLESME.md` ve `ornek/` altındaki üç dosyayı oku. Örnek biçimi sabit, metinler taslaktır. Örneği teslim klasörüne olduğu gibi kopyalama.

1. `devir/DEVIR.md` ve `devir/DURUM.md` ile oyunda çalışan kısmı öğren.
2. `documents/EVRENIN_HIKAYESI.md` dosyasını baştan sona oku. Ardından `devir/CLAUDE_HALKLAR.md` içindeki 13 bölümün tamamını oku. Bunlar genişletilmiş kitaptaki gündelik hayat öyküleri. Her halk için bir somut âdet, bir kişisel örnek ve bir yanlış anlaşılma çıkar.
3. `documents/GOREVLER_VE_ITIBAR.md`, `documents/OYUNCUNUN_HIKAYESI_VE_KISISEL_GOREVLER.md` ve `documents/HIKAYE_VE_SINEMATIKLER.md` içinde ilgili görevleri ve sırların ne zaman açıldığını doğrula. Taslak seçenekleri tarihsel gerçek gibi yazma.
4. `src/RetroRpg.Core/Characters/` altında CharacterRace, CharacterBackground, FriendlyNpc ve Npc sınıflarını oku. `src/RetroRpg.Core/Story/` içinde StoryCatalog, StoryDirector, FlourCartQuest ve BellQuest ile `src/RetroRpg.Core/World/Inn.cs` dosyalarını incele. Diğer bölgeye geçerken kendi görev dosyasını da kontrol et.
5. `src/RetroRpg.Game/Screens/` içinde SettlementDrawings, SettlementCustom, RoomAtlas, GreenfordScreen, InnScreen ve RegionalScreen üzerinden gerçek adresleri, hizmetleri ve yöre etkileşimlerini eşleştir.

Kaynaklar çelişirse mevcut oyun davranışını koru, farkı kaynak ve gerekçesiyle raporla. Kodda yer almayan bir koşulu öneri olarak işaretle.

## Dünyanın sınırları

- Yıl 1800. Yeşilgeçit yolunda karşılıklı hatırlama bağı çok özel şartlarda korunuyor. Sıradan bir köylü oyuncunun niçin hatırladığını açıklayamaz. Vaelor, hatırlanan kişi ve Süvari hakkındaki sırları erken verme.
- 1460 Kızıl Gece ile başlayan iç savaşın halk arasındaki anlatısı ile perde arkasındaki gerçek ayrıdır. Enver Aldren ve Gorak Demirkıran’ın son düellosu halkın bildiği bir olay değil. Marcus’un günlüğü ve Gorak’ın kayıtları ancak ilgili keşiflerden sonra anlam kazanır. Elenor Aelthir’in akıbetini herkes bilmez. Bir NPC’nin bildiği her kritik bilgi için nasıl öğrendiğini göster.
- Enver’in ayrılıkçıları bütün insanları temsil etmiyor. İmparatorlukta farklı halklar aynı tarafta savaştı. Orklarla yarı orkların ayrı tarihlerini koru. Ejderdoğanların öz kökeniyle kendilerine öğretilen anlatıyı ayır. Tam orkları ve ejderhaları yeni oyuncu ırkı olarak tanımlama.
- Uzun yaşayan bir elf ustanın bilgisini aktarmaktaki gecikmesini bir çırağın bekleyişiyle gösterebilirsin. Aynı halktan ikinci bir usta bunu değiştirmeye çalışabilir. Hiçbir halkı tek kişilik, ahlak, zekâ ya da aksan kalıbına sıkıştırma.
- Kültürü sofrada kimin önce su aldığı, borcun nasıl tutulduğu, cenazede kimin şarkı söylediği veya iş aletinin kime miras kaldığı gibi davranışlarda göster. Karakterin mesleği, kuşağı, mahallesi ve kişisel çıkarı konuşmasına yansısın. Kitaptaki anlatıcının gözlemi bütün bir halk için mutlak kural değildir.

## İlk teslim · Yeşilgeçit

Önce Marta, hancı, bir çiftçi, bir tüccar, şifacı ve bir yolcu için altı karakter yaz. Önceden adı veya rolü belirlenmiş kişileri koru. Yeni adları ve bağları öneri olarak belirt. Herkesi birbirine bağlayan en az iki gündelik anlaşmazlık oluştur. Oyuncu meşgul değilken de bu insanlar bir iş yapıyor olmalı.

Her karakter için sabah, öğle, akşam, gece konumu ve faaliyeti, geçim kaynağı, istediği bir şey, sakladığı bir şey, iki ilişki ve ayırt edici bir konuşma alışkanlığı yaz. Oyuncunun ilk gelişi, tekrar gelişi ve yakın zamanda verdiği karar için farklı karşılamalar hazırla. Karakterleri aynı saatte iki mekâna yerleştirme. Mevcut görev veren NPC’nin takvimi ilerlemeyi kilitlemesin.

Marta’yı özellikle sınayacağın durumlar

- Görev başlamadan handa bekliyor. Mevcut teklifi yeniden yazmadan ona geçiş ver.
- Un yoldayken sonuç belli değil. Oyuncuya peşinen teşekkür etmesin veya onu suçlamasın.
- Köye un ulaştığında fırın açık, fiyat ve ürünler oyun kodundan gelir.
- Kale tek başına payı aldıysa fırın kapalı. Marta’ya erişilebilir bir dış konum öner. Kapalı fırının içinde konuşma başlatma.
- İkinci yükle iki taraf da pay alabilir. Komutanın kefaleti tek başına fırının kapandığını kanıtlamaz. BreadAvailable, BakeryClosed, HasSponsor ve BakerWaiting kurallarını ayrı kontrol et.

Her birinde en az bir anlamlı konuşma ağacı kur. İki farklı yaklaşım ve hatırlanan bir sonuç olsun. İkna, gözdağı, bilgi, meslek veya geçmiş seçeneklerini doğal olduklarında ekle. Zar gerekirse yeteneği, zorluk derecesini, başarı ve başarısızlık repliklerini, bedeli ve alternatif ilerlemeyi yaz. Zarı oyun atacak. Sıradan sohbetler otomatik altın veya kalıcı özellik artışı vermesin.

## Sonraki kapsam

Aynı teslimde 17 diğer merkez için birer ana NPC, gündelik rutin, yerel gelenekle ilişkisi ve en az bir kısa dallanan sohbet hazırla. Merkez listesini SettlementDrawings üzerinden al. Aynı işlevli iki karakteri farklılaştır. İsimsiz yol yerleşimlerinde özel hikâye karakterlerini çoğaltma. 11 oynanabilir halkın temsilini denetle, zoraki dağılım yapma. Yerel gelenek zaten işlendiğinde aynı sonucu ikinci defa verme.

## Teslim sırası

1. Önce kendi kaynak notlarını ve Yeşilgeçit’in altı karakterini tamamla. Her kişi için üç JSON yaz. `node devir/claude-npc-v1/kontrol.cjs Content` çalıştır. Hataları düzelt. Onay beklemeden diğer 17 merkeze devam et.
2. Her merkezi tamamladıkça aynı kontrolü çalıştır. En sonunda `node devir/claude-npc-v1/kontrol.cjs Content --full` ile 23 kişi ve 69 JSON'u denetle. Sözleşmeyi ve denetleyiciyi değiştirme.
3. `Content/NPCs/KAYNAKLAR.md` içinde 13 bölümün her biri için kaynak, âdet, örnek kişi ve olası yanlış anlaşılma yaz. Hangi NPC'de nasıl kullandığını ya da neden kullanmadığını belirt. Yeni isimleri, çıkarımları, kültürler arası ilişkileri ve her önerilen konumun oyun içindeki karşılığını listele.
4. `Content/NPCs/TESTLER.md` içinde başlangıç durumu, seçilen dal, beklenen sonuç, tekrar ziyaret ve kayıt sonrası tepkiyi yaz. Marta'nın beş durumunu, ikinci yük yoldayken kefaleti, en az iki sır sızıntısı senaryosunu ve gece erişimini kapsa. Koşul önceliğini, ulaşılamayan dalları, çıkışsız döngüleri ve bilgi sınırlarını ayrıca kendin denetle.
5. `Content/NPCs/ENTEGRASYON.md` içinde öneri olan etkileri, eksik koşulları, adres eşleştirmelerini ve çelişkileri kaynaklarıyla bildir. Başka klasöre dosya yazma. UTF-8 kullan. Önceden var olan ilgisiz dosyalara dokunma.

Son mesajında dosya yollarını, gerçek karakter ve düğüm sayılarını, kontrol çıktılarını ve açık sorunları bildir. Kod entegrasyonunu veya oyun içi testleri yapılmış gibi raporlama.
