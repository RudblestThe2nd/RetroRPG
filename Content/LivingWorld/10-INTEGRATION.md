# Entegrasyon notları

Sözleşme `02-SCHEMA.md` içindedir ve `schemaVersion` 1 kaldı. Bu dosya sonradan çıkan farkları ve açık bağlantıları listeler.
Notlar 23 Aralık 2026 günü okunan motor kaynağına dayanır.

## Önce yapılacaklar

### 1. İki boss’un düşman tanımı yok

`ResolveEnemy`, `visualAssetId` değerinin son parçasını `enemies-v1.json` içinde arıyor. Şu iki tanım dosyada yok:

| Öneri | Aranan tanım | Görev | Sonuç |
|---|---|---|---|
| `living-enemy-halvard-grehn` | `warband-khan` | `living-unpaid-guards` | “Bu karşılaşma henüz hazır değil.” |
| `living-enemy-blood-orchid` | `blood-orchid-queen` | `living-once-a-year-bloom` | Aynı |

İki görev de savaşsız bitirilebiliyor, bu yüzden oyuncu kilitlenmez. Savaş seçenekleri tanım eklenene kadar çalışmaz.
Can, zırh ve ödül öneri kaydında duruyor: en çok 22 can, 11 zırh, tek aşama. Kayıttaki `ability` alanını motor okumuyor, yalnız tasarım notudur.

### 2. Meşale bedel olarak ödenemiyor

`LivingWorld.Items` yalnız `CanBeSold` olan eşyaları sayıyor. `torch` bir `QuestItem` olduğu için oyuncunun çantasındaki meşale 0 görünüyor.
İçerikteki sekiz meşale bedelini altına çevirdim (meşale başına 5 altın), yani bugün kilitli bir seçenek yok.
Motor düzelirse bu bedeller yeniden meşaleye dönebilir. O zamana kadar `cost.items` ve `playerItem` içinde `torch` kullanılmamalı.

### 3. Oyuncunun duymadığı haber “biliniyor” sayılıyor

`PlayerKnows`, haberi yalnız başlamış olsa da doğru döndürüyor. Sözleşmede `playerKnowsNews` “oyuncu bu haberi duydu ya da kendisi yaptı” demektir.
Kendiliğinden başlayan `news-emine-water` bu yüzden ilk günden biliniyor görünüyor.
`living-water-in-the-flour` için ayrıca Tovin’in haberi öğrenmesini koşul yaptım. Oyuncunun duyma koşulu motor düzelince kendiliğinden doğru çalışır.

### 4. `news-borga-bard`

Bu hata Sosyal klasöründeydi ve Codex’e bırakıldı. Dosyaya dokunmadım. `LivingWorld Borga` testi kopyada geçti.

## Motorun beklediği kurallar

- İpucu ve sayaç kimlikleri bütün pakette tektir, çünkü motor bunları görevden bağımsız saklıyor.
- Bir görevdeki seçenek kimlikleri bütün aşamalarda tektir. `maxTries` 1’den büyükse `retryAfterHours` de gerekir.
- `hourRange` 0 ile 23 arasında yazılır.
- `endings` içinde `cause: "condition"` kullanılacaksa motor `when` alanını okuyor. Şemada bu alan yok ve hiçbir kayıt kullanmıyor.
- `via: "news"` ile bulunan görevde motor `npcId` bekliyor. Hiçbir görev bu yolu kullanmıyor.
- `stopWhen` ile kapanan olay `retired` olur ama bitiş kimliği yazılmaz.
- Görevden gelen itibar en çok ±25, kişi ilişkisi en çok ±15 değişir. Sır cezası (-25 ve -15) bu sınırın dışındadır.
- Savaş altını da görev sınırına girer: küçükte 25, büyükte 60. Bedeli karşılıklı düşülmez.

## Sır aktarımı

Paylaşımlar `12-NEWS.json` içindeki `secretShares` listesindedir. Dorna’nın sırrı iki kişiye anlatılabilir ve her biri kendi cezasını doğurur:

| Paylaşım | Alıcı | Ceza |
|---|---|---|
| `living-share-vapor-to-mahur` | Vashar | Bir kez |
| `living-share-vapor-to-toran` | Toran | Bir kez |
| `living-share-halil-to-defne` | Cora | Bir kez |
| `living-share-vapor-by-dorna` | Vashar, Dorna’nın kendi mektubuyla | Yok |

Ekran, `Warning` doluysa bedeli gösterip onay istiyor. Alıcı haberi zaten biliyorsa seçenek kapanıyor.

## Öneri olan kayıtlar

`08-NEW_NPC_PROPOSALS.json` içindeki her kaydın `status` değeri `proposal`. Bunlar mevcut 23 kişiye ya da haritaya eklenmiş sayılmaz.

- **Kişiler (18):** Osric Pell, Saelith Orne, Fenwick Dindle, Murga Dath, Corvane Hask, Tikka Brasswhistle, Wren Sallow, Rahibe Maelis, Marrow Quill, Ilario Penn, Joss Arden (Aldric Vane), Thaeron Mossway, Aldous Merrin, Urzha Keld, Halvard Grehn, Ysmere Talloch, Caldris Venn, Crispin Loame. Motor onları kişisiz görev konusu olarak gösteriyor. Portreleri ve günlük programları yok.
- **Mekânlar (11):** Kuru Ağıl, Kabuklu Çukur, Tavandaki Merdiven, Gezen Kumluk, Aynaların Arkasındaki Kat, Kum Üstündeki Gemi, Borga’nın Sığınağı, Kamış Arkası, Merrin’in Evi, Üç Ateş Ordugâhı, Orkide Adası. Hepsi bir yerleşime bağlı ve gidiş saati var. Arka planlar mevcut görsellere referanstır.
- **Düşmanlar (2):** Halvard Grehn, Kan Orkidesi.

## Bilinen küçük eksikler

- `living:pear-share` bayrağı yazılıyor ama hiçbir kayıt okumuyor. Pilot kayıtları sabit tutmak için bıraktım.
- Ödül olarak verilen eşya satılabilir. Altın sınırı yalnız doğrudan verilen altını ve savaş altınını sayar.
- Hikâye sonucuna bağlı beş görev (`bell:closed`, `bell:spared`, `ford:end`, `ash:ending`, `lamp-main`) motor kopyasında bayraklar elle kurularak denendi. Ana hikâye baştan sona oynanmadı.
