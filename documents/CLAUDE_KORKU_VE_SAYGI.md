# RetroRPG · Korku ve saygı

Ana geliştirici sensin. Aşağıdaki işi oyuna entegre et ve test et. Başka bir geliştirici eşzamanlı çalışıyor. Önceden yapılan değişiklikleri koru. Commit, push, publish, SSD ve görsel üretimi yapma. Onay beklemeden başla.

Önce documents/HALKLAR_VE_ISIMLER.md, Content/NPCs, Dialogues, Regional, Social, LivingWorld ve ilgili C# dosyalarını oku. 40 NPC ve 18 yerleşim için günlük yaşamı, kişisel geçmişi, mesleği ve kültürü dikkate al. Irktan otomatik cesaret puanı çıkarma. Yeni Türkçe kişi adı kullanma. Enver Aldren kalsın.

## Senin kapsamın

1. Kişisel ve bölgesel korku ile saygıyı ayrı tut. 0–100 aralığı, zamanla azalma, aynı olaydan tekrar puan kazanmayı önleme ve eski kayıt uyumluluğu sağla. Mevcut güven, korku ve itibar etkilerini ikinci kez uygulama. Korku ile saygı aynı kişide yüksek olabilsin.
2. Tehditler, bilinçli yardımlar, barışçıl görev sonuçları ve gerçek savaş başarıları sisteme bağlansın. Haberler mevcut güzergâh ve sürelerle yayılsın. Kimsenin bilmediği olayları sızdırma. Kayıt yüklerken geçmişi tekrar ödüllendirme.
3. Sonuçları oynanabilir yap. Korkan tüccarların geçici hizmet kısıtları, zayıf haydutların geri çekilmesi, güçlü rakiplerin isteğe bağlı meydan okumaları ve saygıyla açılan yardımlar olsun. Ana görevleri, zorunlu bossları, temel ihtiyaçları veya oyuncunun son çıkışını kilitleme. Etkiler gerekçeli ve ölçülü olsun.
4. Yerleşim durum ekranında korku ve saygıyı, son değişim nedenlerini göster. 40 NPC için karaktere özgü kısa tepkiler yaz. Yeni içerik gerekiyorsa Content/FearRespect/ altında tut. Mevcut NPC kimliklerini değiştirme.

## Bağlantı ve dosya paylaşımı

LivingWorld içinde partial void OnPressureResolved(string town,string npc,bool success); bildirimi ve çağrısı hazır. Sen LivingWorld.FearRespect.cs dosyasında gövdesini uygula. Bu çağrı yalnızca gerçekten zar atılan tehditte, mevcut kişisel ve yerel cezalar uygulandıktan sonra bir kere yapılır. Engellenen tehdit bir eylem sayılmaz. LivingWorld.ThreatBlock(string npc) boş string döndürürse tehdit mümkün, aksi halde metin engelin gerekçesidir. Korku bu engelleri aşmamalı. Muhafızlar için gerekiyorsa ayrı bir olay bağla. Başka bağlantı gerekirse raporda belirt.

Pella ve Zorka cesaretleriyle, Orren ve Nyssara kurumlarının desteğiyle korunuyor. Sabine'nin Neris'e güveni en az 15 olunca Neris de korunuyor. Bu durumları yeni kodda tekrar tanımlama.

Şu dosyaları değiştirme. Core/LivingWorld/Intimidation.cs, Partnerships.cs, Game/Screens/ResidentsScreen*.cs, ForgeScene.cs, LocalDisputeScreen.cs, tests/RetroRpg.Tests/PartnershipTests.cs ve Game/SettlementChecks.cs. Bu dosyalar diğer geliştiricide. Diğer dosyalarda mevcut düzenlemeleri koru. Yeni testleri ayrı dosyada yaz ve test çalıştırıcısına bağla.

## Teslim

Testlerde save/load, olay tekrarı, zaman, uzak bölge gecikmesi, gizlilik, zorunlu savaşlar ve korkuyla saygının bağımsızlığı olsun. dotnet build -c Release ve dotnet run -c Release --project tests/RetroRpg.Tests çalıştır. Geçici kopya ekleme. Sonunda değişen dosyaları, sayısal kuralları, test sonuçlarını ve eksikleri Content/FearRespect/RAPOR.md içinde ve sohbette bildir.
