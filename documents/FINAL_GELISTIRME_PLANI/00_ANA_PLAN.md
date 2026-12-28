# RetroRPG • Son geliştirme planı

Proje **Kader Yolları · Göz Kulesi**. Bu klasör tek bir uygulama sırası, on iş paketi ve ortak kabul ölçütlerini içerir. Sahibi kapsamı kapattı. 10’dan sonra yeni özellik önerme veya ekleme.

## Claude’a gönderilecek başlangıç mesajı

> RetroRPG deposunda documents/FINAL_GELISTIRME_PLANI/00_ANA_PLAN.md dosyasını baştan sona oku. Ana geliştirici sensin. Durum tablosunda sıradaki işi bul, dosyasını oku ve uygula. İlk çalışmada 01’den başla. Plan yazıp bekleme. Kod, içerik, arayüz, kayıt uyumluluğu, testler ve kanıtlar senin sorumluluğunda. Oynanabilir bölümü bitirip kendi denetimini yap. Bu çağrıda yalnız seçili aşamayı işle. Kaldığın yeri aynı dosyalara kaydet.

**Devam mesajı** — “00_ANA_PLAN.md içindeki tabloyu ve ilgili dosyanın çalışma kaydını oku. Mevcut kodu doğrula, ilk tamamlanmamış adımdan sürdür. Sırayı değiştirme.”

## Sıra ve durum

Bu tablo yeni iş paketlerini izler. “Bekliyor” mevcut oyunda o konuda hiç kod olmadığı anlamına gelmez.

| Sıra | Uygulama promptu | Önce doğrula | Durum |
|---|---|---|---|
| 01 | [Dinamik dünya ve kalıcı harita değişiklikleri](01_DINAMIK_DUNYA.md) | Mevcut kayıt ve görev durumları | Tamam |
| 02 | [Suç, tanık ve aranma](02_SUC_TANIK_ARANMA.md) | Kalıcı konum ve geçişler | Tamam |
| 03 | [Kamp hayatı](03_KAMP_HAYATI.md) | Saat, suç ve tanıklar | Tamam |
| 04 | [Loncalar ve siyasi gruplar](04_LONCALAR_VE_SIYASI_GRUPLAR.md) | Yardım, suç ve itibar | Tamam |
| 05 | [Yaralanma ve uzuv sistemi](05_YARALANMA_VE_UZUVLAR.md) | Kamp ve tedavi hizmetleri | Tamam |
| 06 | [Silah ustalığı ve savaş teknikleri](06_SILAH_USTALIGI.md) | Yaralar ve hedef kuralları | Tamam |
| 07 | [Hava durumu ve mevsimler](07_HAVA_VE_MEVSIMLER.md) | Rota, saat, kamp ve savaş | Tamam |
| 08 | [Gizli dünya hikâyeleri ve keşifler](08_GIZLI_DUNYA_HIKAYELERI.md) | Dünya sonuçları ve erişim | Tamam |
| 09 | [Tanrılar ve inanç](09_TANRILAR_VE_INANC.md) | Keşif ve sır eşikleri | Tamam |
| 10 | [Yoldaşlar](10_YOLDASLAR.md) | 01–09 kabul kayıtları | Tamam |

**Son düzeltme oturumu, 25 Aralık 2026.** Savaş hızı, sokak konuşmaları, baş düşman dengesi, son savaştaki kilitlenme ve düşman çizimleri düzeltildi. 06–10’un durumu değişmedi, bağımsız kabul bekliyor. Bulgular, ölçümler, eksik görsel listesi ve kalan riskler [toplu raporun](RAPOR_06_10.md) 13. bölümünde.

Durumlar **Bekliyor → Çalışılıyor → Denetime hazır → Tamam**. Gerçek engelde **Bloklu** yaz ve nedenini kaydet. Claude uygulama ve ilk testleri yürütür. Codex bağımsız kabul kontrolünü, kritik düzeltmeyi ve nihai EXE yayınını üstlenir. İkinci denetim yapılmadan “Tamam” işaretleme. Önceki iş denetimden dönmüşse onu düzelt. Kullanıcı birden çok aşamayı kesintisiz yürütmeni açıkça isterse her birinin testlerini ayrı kaydet, bağımsız kontrolü yapılmamış olanları denetime hazır bırak.

## Başlangıç ve kapsam

1. Kök dizin, RetroRpg.sln dosyasının bulunduğu klasör. Bu bilgisayardaki konum C:/Users/VECTUS/Documents/pc/game_design/RetroRPG. Başka kopyada çalışmadığını doğrula. Git durumunu, mevcut düzenlemeleri ve varsa proje yönergelerini oku. Başkasının işini geri alma. Yeni dal, commit, push veya yayın için ayrıca talimat bekle.
2. 01 öncesinde korku ve saygı ikinci turunun durumunu Content/FearRespect, documents/CLAUDE_KORKU_SAYGI_2.md ve gerçek koddan kontrol et. Rapor eksikliği tek başına engel değildir. Aynı dosyada süren çalışma varsa çakışmayı önle. Eski devir dosyalarının yazma kısıtları kendi turları içindir.
3. Başta derle ve testleri çalıştır. Önceden var olan hataları ayır. İşle ilgili kaynakları incele. Önce çalışan öğeleri listele, yalnız eksikleri tamamla. Belgede tasarlanan bir davranışı oyunda çalışıyor sayma.
4. Kaynak önceliği kullanıcı kararları, bu kilitli sıra, güncel hikâye ve görev belgeleri, eski taslaklardır. Kayıt kimliklerinde çalışan kodu esas al. Kararsız hikâye ayrıntısını kesin gerçek gibi yazma. Sayısal öneriler denge başlangıcıdır. Küçük tercihleri kendin çöz ve raporla. Geri dönüşü olmayan gerçek kullanıcı verisi işlemlerinde dur.
5. On görev dışında yeni sistem, motor değişimi, genel yeniden yazım veya kapsamlı klasör taşıması yapma. Mevcut hikâye, sinematik, İngilizce desteği ve sürüm temizliğindeki eksikleri kapanış notu olarak tut. Bunları on birinci geliştirme işi yapma.

## Ortak mühendislik kuralları

- C# ve .NET 9. Kural ve durum src/RetroRpg.Core, çizim ve giriş src/RetroRpg.Game, içerik Content, testler tests/RetroRpg.Tests. Basit sınıflar ve okunabilir Türkçe metin kullan. Yeni içerik dosyasını dağıtımda da yükle. Yeni paket veya ikinci kayıt/veri motoru ekleme.
- Tek oyun saati GameSession.AdvanceHours. Gerçek zaman, çizim döngüsü, ekranı açma veya yükleme kararı tekrarlamasın. Bir defalık olaylara sabit kimlik koy. Aynı ödül, haber, bedel veya ceza iki kez işlenmesin. Devam eden seçimi kayda al. Eski kayıtlar nötr ve güvenli başlasın. Oyuncu profilini, bilinen kayıtlarını ve harici SSD’yi test için kullanma.
- World, LivingWorld, Story, SocialNews, mevcut itibar ve kişisel/bölgesel korku-saygı ayrı anlamlar taşır. Şahit olmayan, haberi ulaşmayan kişi gizli sonucu bilemez. Etkiyi bir kez üret ve ilgili ekranlardan oku. Türkçe görünen isimlerle teknik kimlikleri karıştırma.
- documents/HALKLAR_VE_ISIMLER.md, EVRENIN_HIKAYESI.md, GOREVLER_VE_ITIBAR.md ve ilgili sahne için HIKAYE_VE_SINEMATIKLER.md esas alınır. Enver Aldren korunur. Yeni Türkçe kişi adı kullanma. Irk otomatik cesaret, suçluluk veya ahlak belirlemez. Yerel meslek ve geçmiş replikte hissedilsin.
- Oyuncuya seçimden önce gereken ham zar, harcanacak eşya ve bilinen risk gösterilsin. “İkna 12+” gibi kısa etiket kullan. Önizleme ve gerçek çözüm aynı hesabı kullansın. Tehdit uygun yerde güç farkına dayanır. ThreatBlock varsa zar, ceza ve sahte başarı ihtimali yoktur. Barışçıl yol kalsın.
- Mevcut piksel sanatı, kaydırma, yakınlaştırma, tam ekran ve fare/klavye akışını koru. Etkileşimli nesne üstüne gelince beyaz vurgu ve ad göster. Gömülü UI yazısı üretme. Mevcut varlıkları değerlendir. Eksik görsel için doğru ölçü ve katmanı çalışma kaydında belirt. Harici üretim, ücretli servis veya büyük indirme kendiliğinden başlatma.
- Göz Kulesi kapısı, zorunlu savaşlar, Vaelor’un ilk yenilgisi, Süvari, Kaderbozan, ikinci savaş ve dört final korunur. Hiçbir opsiyonel karar ilerlemeyi sessizce kilitlemesin. Eski biyomları, özgün haritayı ve kayıt yollarını koru.

## Her aşamanın çıkış kontrolü

Kökten PowerShell ile çalıştır. Bu depoda testler çalıştırılabilir bir projedir. Yalnız dotnet test yeterli değildir.

```powershell
dotnet build .\RetroRpg.sln -c Release
if ($LASTEXITCODE -ne 0) { throw "Derleme başarısız" }
dotnet run -c Release --no-build --project .\tests\RetroRpg.Tests
if ($LASTEXITCODE -ne 0) { throw "Testler başarısız" }
```

Her yeni testin gerçekten çağrıldığını doğrula. Program.cs içinden desteklenen ekran denetimi kiplerini kontrol et. Yalnız yeni derlemenin doğru EXE’sini ve benzersiz geçici QA klasörünü kullan. Gerçek kayıtlardan ayrıldığını doğrulamadan ekran kipini başlatma. Örnek denetim:

```powershell
$exe = Get-ChildItem .\src\RetroRpg.Game\bin\Release -Filter RetroRpg.Game.exe -Recurse |
    Where-Object { $_.FullName -notmatch '\\publish\\' } |
    Sort-Object LastWriteTime -Descending | Select-Object -First 1
if (!$exe) { throw "Yeni EXE bulunamadı" }
$out = Join-Path $env:TEMP ("RetroRPG-" + [guid]::NewGuid())
New-Item -ItemType Directory -Path $out | Out-Null
$proc = Start-Process -FilePath $exe.FullName -ArgumentList '--ledger-qa', ('"' + $out + '"') -WindowStyle Hidden -Wait -PassThru
if ($proc.ExitCode -ne 0) { throw "QA başarısız" }
Get-ChildItem $out -Filter *.log | Where-Object Length -gt 0
(Get-ChildItem $out -Filter *.png).Count
```

Örnekteki kipi işin gerçek ekranına göre değiştir. Mevcut kip kapsamıyorsa izole bir QA yolu ekle. PNG oluşmasını ve günlükleri denetle. En uzun Türkçe metni, tıklama alanlarını ve yükleme sonrasını görerek kontrol et. Çalıştırmadığın testi geçmiş gösterme.

**Teslim** — Her aşamanın sonunda yalnız ilgili dosyanın çalışma kaydını ve bu tabloyu güncelle. Yeni rapor MD’si açma. Dosya yollarını, gerçek test sayılarını, ölçülen dengeyi, kalan sorunu ve tekrarlanabilir bir oynama tarifini yaz. Sonraki oturum yarım kalmış işi ilk doğrulanmamış adımdan alabilsin.

**Son kabul** — 10 sonrasında yeni oyunla prologdan finale ilerle. Kullanıcının 28 Aralık kararıyla eski kayıt testi kapsamdan çıkarıldı. Dört finali dallanma öncesi ayrı test kopyalarıyla doğrula. Kritik ilerleme, ölüm, kayıt ve arayüz hatalarını kapat. Kullanıcıya kalan yayın kusurlarını bildir. Bu noktada yeni özellik ekleme.

## 28 Aralık 2026 — bağımsız teknik denetim

06–09 teknik kabulü tamamlandı. 10 için yoldaş denetimi geçti, son kabul açık. Release derlemesi 0 hata ve 0 uyarıyla tamamlandı. 409 test geçti. 11 ekran kipinde 2.316 PNG üretildi. Eksik görsel ve metin taşması günlükleri boş. Her kipten örnek görüntü incelendi.

- Kullanıcı yeni karakterle oynanışı ve performansı kontrol edecek. Eski kayıtla baştan sona ilerleme de açık.
- Son Vaelor savaşı ve dört final birlikte oynanacak. Otomatik ekran denetimi savaşı atladı. Karar öncesi test kaydı yeniden yüklenebildi ve dört son açıldı.
- Müzik kutusunun mevcut sesi kalacak. Yeni kayıt gerekmiyor. Görsel ve animasyon işleri sonraya bırakıldı.

## 28 Aralık 2026 — Yoldaşlar ve final denetimi

10. aşamanın teknik kabulü tamamlandı. Önceki bağımsız yoldaş denetimine ek olarak iki Vaelor savaşı ve dört final, oyunun savaş ve kayıt koduyla otomatik olarak sınandı. Eski kayıt kontrolü kullanıcı isteğiyle kaldırıldı. Yeni karakterle prologdan sona kesintisiz elle oynanış ve uzun süreli performans bu denemeyle doğrulanmadı.

- Seviye 6 insan savaşçı, portre 13, Güç 16, Dayanıklılık 14. Baş Haritacı ilk turda Kaderin Hükmü ile savaşı bitirdi. Süvariden zırh alındı, kuleye dönüldü. İkinci faz dördüncü turda 34 canla kazanıldı. Zafer doğrudan tetiklenmedi.
- Karar öncesi kayıt 2–5 numaralı yuvalara kopyalandı. Her biri ayrı açıldı. Eski yollar, paylaşım, merceğin yok edilmesi ve yeni Gözcü sonuçları ile Vaelor kararları diskten okundu. Dört kayıtta da hikâye tamamlandı.
- Yerel deneme için qa/final-play/c/before içindeki ayrı kopyalardan birini test kayıt dizininde aç ve Vaelor kararından sonra finali seç. Sessiz ekran kayıtları qa/final-play/video altında. Bu dosyalar Git kapsamı dışında.
- Bazı düşüş ve kuleye dönüş karelerinde eski Vaelor tasarımı sürüyor. Savaş arayüzü, portreler ve sahne çizimlerinde yeni sürüm derleme denetimi hatasız geçti.
