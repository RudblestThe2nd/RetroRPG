# Paralel iş · Yerleşimlerde kararların görsel sonuçları

RetroRPG kökünde çalış. Kullanıcı refah, güvenlik, nüfus ve halk memnuniyeti göstergelerini onayladı. Senin görevin içerik ve görsel üretim planı. Diğer geliştirici C# motoru, ekran, kayıt, test ve entegrasyon üzerinde çalışıyor. Önce aşağıdaki kaynakları oku, kısa bir kapsam özeti yaz ve bu sınırlar içinde çalışmaya başla.

## Dosya sınırı

Yalnızca Content/SettlementDraft/ altında yeni dosyalar oluştur. Klasör yoksa oluştur. Başkasının değişikliklerini koru. C#, proje dosyaları, mevcut JSON, devir, görseller, dist ve kayıtlar salt okunur. Derleme, Git değişikliği, commit, push, model indirme, üretim, ücretli servis ve harici diske yazma yok. Kendi doğrulayıcını kendi klasöründe çalıştırabilirsin. Yeni karakterlere Türkçe isim verme. Mevcut kişi ve yer adlarını değiştirme.

## Kaynaklar

Önce devir/LIVING_WORLD_2026-12-23.md, devir/CLAUDE_HALKLAR.md, Content/LivingWorld/01-README.md, 02-SCHEMA.md ve 10-INTEGRATION.md oku. Aynı dizindeki 03–08, 11 ve 12 dosyalarını esas al. Content/NPCs/KAYNAKLAR.md, documents altındaki evren, görev, itibar ve sanat yönü belgelerini, src/RetroRpg.Game/Screens içindeki GreenfordScreen, RegionalArt, SettlementDrawings ve SettlementScreen dosyalarını incele. Anahtarları gerçek veriden al. Anlaşmazlıkları raporla. Bir halkın doğasına dair genelleme yapma. Yerel mimariyi, ticareti ve yaşam tarzlarını dikkate al.

## 1. settlement-rules.json

UTF-8, yorum yok. Tam biçim örneği aşağıda. İlk kayıtlar örnektir. 18 yerleşim ve 40 görevin 202 sonucunun her birini kapsa, sayıları güncel dosyalardan doğrula.

```json
{
  "schemaVersion": 1,
  "towns": [
    {"settlementKey":"greenford","prosperity":50,"security":50,"population":50,"morale":50}
  ],
  "outcomes": [
    {"questId":"living-upper-road-families","outcomeId":"fallow-settled","changes":[
      {"settlementKey":"greenford","prosperity":3,"security":0,"population":8,"morale":5}
    ],"reason":"Altı aile tarla çevresine yerleşti."}
  ]
}
```

Her yerleşim için tek başlangıç kaydı. 0–100 arası tam sayı. Nüfus yerin kapasitesine göre doluluk endeksi, kişi sayısı değil. Refah üretim ve geçim, güvenlik yol ve can güvenliği, memnuniyet halkın yaşamından memnuniyeti. Oyuncu itibarı ayrı kalır. Başlangıçlar genelde 35–70, istisnaları not et. Her görev ve sonuç çifti tek kayıt. changes içindeki her yerleşim en fazla bir kez, dört değer de zorunlu, işaretli tam sayı, olağan ±1–6, büyük sonuç ±7–15, kesin sınır ±15. Yalnız kanıtlı yerel etkiyi yaz. Etkisiz kişisel kararlarda changes boş dizi ve açıklayıcı reason kullan. İptal ve sürenin dolması otomatik ceza değildir. Aynı sonucu event ve quest üzerinden iki kere sayma. Yeni ekonomik cezalar, otomatik köy kapanması veya görev kilitleri ekleme.

İlk pilot living-upper-road-families. greenford için fallow-settled [3,0,8,5], oven-row [4,0,6,3], wagons-ready [0,0,2,2], on-the-list [0,0,0,-3], abandoned boş. Bu sırayla refah, güvenlik, nüfus, memnuniyet. Tarlaya altı ev yapılmasıyla fırın çevresine yerleşme ayrı. Beş araba gidince altısı avluda kalır. Paylaşılan settled bayrağı tek başına yeterli değildir.

## 2. visual-plan.md ve local-prompts.csv

Önce Yeşilgeçit, sonra diğer 17 yerleşim. Görev sonuçlarına bağlı kalıcı katmanları, süresi dolan olayları ve dört değerin düşük/yüksek görsel ipuçlarını ayrı belirt. Mevcut fırın kapanması, gece/gündüz, bölgesel hikâye değişiklikleri ve tıklama alanlarıyla çakışmaları yaz. Görev ekranında sırrı erken açıklama. Her sonuç için yeni resim isteme. Tekrar kullanılabilen katmanları grupla. 40 olay ve 28 anlaşmazlığı tara, yalnız görünür etkisi olanları öner. Bunları settlement-rules.json içine ekleme.

CSV başlıkları aynen assetId,settlementKey,trigger,stage,layer,sourceWidth,sourceHeight,frames,fps,anchor,prompt,negativePrompt,qa. UTF-8, standart CSV kaçışları. Öncelik Yeşilgeçit han avlusu, tarla ve fırın. Tarla için gün 0, 3, 7, 14, 21. Görseller özgün piksel art, yerleşim haritasıyla aynı açı ve piksel yoğunluğu, tek nesne veya grup, gömülü yazı ve UI yok. İngilizce üretim tarifleri. Şeffaf PNG hedefle, model alfa üretemiyorsa kolay ayrılan tek renk arka plan öner. Hareketli parçaları sabit gövdeden ayır, kare sayısı, hız, sabit taban noktası ve döngü kontrolü yaz. Duman, bayrak ve çamaşır örnekleri. Yerel modelle üretim sonraki aşama. Ölçü ve konum tahminlerini işaretle.

## 3. Kontrol

Kendi klasöründe doğrulama betiği ve RAPOR.md bırak. Gerçek anahtarlar, tam kapsam, benzersizlik, aralıklar, etkisiz dallar, uç değerler ve CSV kolonlarını test et. Sonuçta değişen dosyaları, sayıları, pilot dalları, belirsizlikleri ve test çıktılarını bildir. Oyun içinde doğrulanmamış hiçbir şeyi oynandı diye raporlama. Teslimden sonra dosyaları üretim klasörüne taşıma. Entegrasyon ve bağımsız kontrol diğer geliştiricide.
