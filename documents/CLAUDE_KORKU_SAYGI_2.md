# RetroRPG · Korku ve saygı ikinci tur

Bu turda uygulama, entegrasyon, hata düzeltme, dengeleme ve testlerin tamamı sende. İlk turdaki dosya paylaşımı bu tur için sona erdi. Gereken C# ve test dosyalarını düzenleyebilirsin. Aynı projedeki mevcut ve kaydedilmemiş değişiklikleri koru. Yeni bir sistem kurmadan çalışan kodu geliştir. Commit, push, publish, dış SSD, görsel üretimi ve gerçek oyuncu kayıtlarına yazma. Derleme ve QA için ayrı geçici dizinler kullan. Onay beklemeden başla.

Önce Content/FearRespect/RAPOR.md, documents/HALKLAR_VE_ISIMLER.md, LivingWorld.FearRespect.cs, Intimidation.cs, Partnerships.cs, GreenfordLedger.cs, SocialNews.cs, ArtisanJob.cs, ResidentsScreen parçaları, ShopScreen.cs ve FearRespectTests.cs dosyalarını incele. İlk rapordaki 164 testin geçtiğini kendin doğrula. Aşağıdaki bulguları kaynakta kontrol et. Başka biri arada bir maddeyi düzeltmişse regresyon testiyle doğrula, aynı işi tekrar yazma.

## 1. Kişisel değerler ve açıklık

- 40 NPC'nin kendi konuşma ekranına PersonStanding(npc) üzerinden Korku ve Saygı değerlerini okunaklı ekle. Bölgesel puanları kişi puanı diye gösterme. Yalnız renk kullanma. Oyuncu bu sayıların kime ait olduğunu ve tepkisinin yerel bir söylentiden mi kişisel deneyimden mi geldiğini anlayabilsin. Kişisel nedenleri yalnız bilinebiliyorsa göster. Gizli bilgi açığa çıkmasın.
- Konuşma, görev, zar, uzun isim, han ve sokak görünümlerinde taşma olmasın. İkna 12+ ve Tehdit 11+ düzenini, ödeme alternatiflerini ve koruma gerekçelerini koru. Kişisel veri için her çizim karesinde tüm kayıtların JSON ayrıştırmasını tekrarlama. Ölç, gerekirse ekran açıldığında ve durum değiştiğinde yenile.
- ShopScreen'de stok alanı 538–580, satın alma düğmesi 563'te başlıyor. Çakışmayı gider. Uzun ret açıklaması, stok yok, altın yetersiz, al/sat ve fırın görünümünü dene. Ekrandaki ve kasadaki fiyat aynı olsun.

## 2. Mekanik denetimi ve eksik bağlantılar

- Intimidation.Contest eski Relation(npc,"fear") değerine bakıyor. Kişi puanı PersonStanding ile zamanla azalıyor. Gerçek tehdidin başarı eşiğini de etkileyen geçici korkunun kalıcı ikinci bir bonus bırakmadığını doğrula ve gerekirse düzelt. Önceki başka kişisel ilişki verilerini ve eski kayıtları koru. Aynı olay iki kere güç farkına girmesin. Aynı şartlarda önizleme ve gerçek zar birebir eşleşsin. Yüksek saygı kör itaat doğurmasın.
- Pella ve Zorka cesaret, Orren ve Nyssara kurumsal koruma, Neris ise Sabine'nin güveni en az 15 iken koruma alıyor. ThreatBlock bütün yollarda geçerli kalsın. Engellenmiş seçenek zar, ceza, haber veya deneme hakkı tüketmesin. Başarısız gerçek tehdidin ardından barışçıl yollar açık kalsın.
- ArtisanJob.Decide ile 17 ustanın gerçek Birlikte çalış seçimini takip et. RecordCraft(npc,false) sadece testte çağrılıyor gibi görünüyor. Eksikse başarılı ve yeni yardımı tam bir kez kişisel saygıya bağla. Özel yardım çevreye yayılmasın. Mevcut yoldaş kararlarının halka açık etkileriyle aynı işi iki kez sayma. Hatırlama, kayıt yükleme ve başarısız denemeler puan vermesin.
- Ortaklık çözümünden hemen sonra kişi puanı güncellensin. Zaman ilerletmeye ya da kayda bağımlı kalmasın. Barışçıl sonuç, zorlama, tehdit sonrası uzlaşma, mahrem iş, tahliye ve yarım kalmış görevleri doğrula. Haberin bölgeye erken ulaşmasına izin verme.
- Çekilen düşmanın zafer sayıldığı akışları incele. Gerçekten kazanılmamış savaşa korku/saygı, ganimet ya da zorunlu görev başarısı yazılmasın. Bilinçli olarak kaçırma hedefi olan görevleri ve mevcut hikâye kurallarını koru.
- Vaelor ve Göz Kulesi'nde olayın kim tarafından duyulabileceğini incele. Scripted yenilgi asla zafer olmasın. Yalnız gerçek tanık, haber yolu ve oynanabilir sonuç varsa uygun karşılık ekle. Rastgele en yakın kasabayı ödüllendirme ve dört finalin kilitlerini değiştirme. Oynanabilir karşılığı yoksa bunu raporda tasarım kararı olarak açıkla.

## 3. Denge ve doğrulama

- Sabit zarlarla en az 30 oyun günü yardımsever, zorba ve karma davranan üç ayrı oyuncu simüle et. Mevcut oyun eylemlerini kullan. Sadece iç puan ekleyen test yeterli değil. Uzak haber süresi, dükkânların toparlanması, kişisel ve yerel puanların farklılığı, yardım ve rakip bekleme süreleri ile tehdit eşiklerini ölç. Değerlerin kendiliğinden şişmediğini, bağlantısız bölgelerin etkilenmediğini ve aynı olayı tekrarlamanın kazanç sağlamadığını göster. Gereksiz denge değişikliği yapma.
- Gerçek save/load, eski kayıt göçü, doğal 1 ve 20, korunan karakter, özel yardım, ticaret, etkinin azalması ve olay tekrarına regresyon testleri ekle. Hata çıkarsa mevcut testleri zayıflatmadan düzelt.
- dotnet build -c Release ve dotnet run -c Release --no-build --project tests/RetroRpg.Tests çalıştır. Yalnız başarılı derlemenin yeni bin/Release çıktısıyla --fear-respect-qa, --ledger-qa, --disputes-qa, --towns-qa ve --formation kiplerini ayrı klasörlerde çalıştır. Yeni kişi ve stok ekranlarını da QA kapsamına al. PNG'leri gözle incele. Eski dist exe'sini çalıştırma.
- Content/FearRespect/RAPOR-2.md içine değişen dosyaları, kararları, gerçek test sonuçlarını, denge ölçümlerini, kontrol görsellerinin tam yollarını ve açık kalan sorunları yaz. Sonunda sohbete kısa özet bırak. Diğer geliştirici bağımsız kabul kontrolünü ve nihai EXE yayınını üstlenecek.
