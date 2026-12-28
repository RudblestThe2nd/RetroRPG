# LivingWorld devir notu · 23 Aralık 2026

## Durum

Claude uygulamasındaki Göz Kulesi teslimi ve Content/LivingWorld altındaki 12 dosya kontrol edildi. İçerik Release derlemesine gömüldü. JSON değişirse yeniden derleyip yayımla. 40 görev, 40 olay, 28 anlaşmazlık, 80 konuşma ve 41 haber çapraz denetimden geçti.

## Nereden başlanır

Yerleşimde HALK ekranını aç. Bir kişiyle konuşup YEREL İŞLER seçeneğini veya kişiye bağlı olmayan işler için YÖREYİ ARAŞTIR seçeneğini dene. Teklifler konuma, saate ve oyuncunun bildiklerine bağlı. Görev günlüğünde hedef ve vazgeçme seçeneklerini kontrol et. İlk deneme için Yeşilgeçit ve tuz kervanı akışını kullan. Koşullar Content/LivingWorld/09-TEST_SCENARIOS.md içinde.

## Kod

- src/RetroRpg.Core/LivingWorld altında katalog, koşullar, konuşma ve görev adımları, savaş sonuçları, zamanlı etkiler, itibar, stok ve fiyatlar bulunuyor. Kalıcı durum kayıt bayraklarında living: öneki kullanır.
- ResidentsScreen giriş noktasıdır. Sosyal haber ve diyalog sistemi oyuncunun duyduğu haberi kaydeder. Gizli bilgi koşullarını ayrıca kontrol et.
- Halvard Grehn üçüncü turlarda ilk isabete karşı kalkan alır. Kan Orkidesi ilk iki tur kaçışı engeller. İki düşman mevcut görselleri kullanır. Tanımlar görev verisinden okunur.
- Meşale ve maymuncuk envanterde tanınır. İçerikte daha önce 5 altına dönüştürülmüş bedeller korundu. Eşya bedelleri seçimde adetle gösterilir. Borga haberinin anı anahtarı düzeltildi.

## Doğrulama

Release derlemesi 0 hata ve 0 uyarı. 131/131 test geçti. tests/RetroRpg.Tests/LivingAudit.cs ve LivingWorldTests.cs içinde içerik ilişkileri, tuz kervanı, Dorna mektubu, Borga, savaşlar, kayıt, maliyetler ve zaman denetleniyor. dist/RetroRpg.Game.exe güncellendi. Core ve Game DLL dosyalarının SHA256 değerleri derlemeyle aynı.

## Sonraki kontrol

40 görevin tüm dalları arayüzde oynanmadı. 09-TEST_SCENARIOS.md listesini gerçek kayıtta, özellikle hikâye sonlarına bağlı beş görev ve uzak mekân dönüşleri için dene. Uzun seçenek metinlerini ve savaşta kaçış düğmesini gözle kontrol et. Önerilen 18 kişi henüz bağımsız portre ve günlük programa sahip değil. 11 uzak mekân bağlı yerleşim üzerinden süreli ziyaret olarak işleniyor. Yeni görsel üretilmedi. Commit ve push yapılmadı.
