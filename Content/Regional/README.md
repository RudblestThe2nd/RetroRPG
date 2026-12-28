# Zanaat avluları

Yeşilgeçit kendi batı mahalle sistemini kullanır. Diğer 17 merkezde B avluyu açar. Yol üstü duraklarında avlu bulunmaz.

- Avludaki bağımsız işler RegionalCraft.cs içinde. Sonuç craft:<yerleşim> ve craft:<yerleşim>:day alanlarında tutulur. Eski, tarihsiz kararlar hatırlanır.
- Halk menüsündeki işlerin oyun kopyası crafts.json dosyasıdır. Kaynak taslak Content/RegionalDraft altında. Kaynaklardaki program aralıkları oyun kopyasında from, to ve place alanlarına ayrılmıştır. Saat aralığının sonu hariçtir. Her iş gerçek NPC programı ve açık oda ile karşılaştırılır.
- ArtisanJob.cs kararın kimliğini artisan:<npcId> alanına, gününü ayrı :day alanına kaydeder. Aynı gün sonuç, sonraki günlerde hatırlama repliği görünür. Bu küçük işler ana hikâye ve ekonomi puanı vermez.
- Bölgesel görev sonuçları RegionalLife.Changes içinde. 34 görsel değişiklik görev veya olay durumuna göre gösterilir. Çizim noktaları haritanın 512 × 448 ölçeğinde taban merkezidir.
- Yerel üretimden paketlenen PNG dosyaları assets/final-production-v6/settlements/life altında. Model çıktıları ve deneyler qa/region-life altında tutulur. Yerel kaynaklar varsa araç tools/PackRegionalLife.ps1 ile yeniden paketler.

## Kontrol

Proje kökünde Release derlemesini al. RetroRpg.Game.exe --towns-qa komutuna yeni bir çıktı klasörü ver. Denetim bu klasörde ayrı bir kayıt oluşturur. Görev katmanlarının görünümünü denemek için sonuç bayrakları geçici olarak ayarlanır. Tam görev zincirleri bu kontrolde oynanmaz. Yerleşim, metin taşması ve eksik dosya raporlarını kontrol et.
