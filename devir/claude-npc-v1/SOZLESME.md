# NPC içerik sözleşmesi v1

Bu biçim ileride yazılacak C# okuyucusu içindir. Şu an oyun JSON dosyalarını okumuyor. Proje kökünden çalış. Her kişi için Content altında NPCs, Dialogues ve Schedules klasörlerine aynı adlı <npcId>.json koy. Bütün alanlar için ornek altındaki Marta dosyalarına bak. Türkçe içerik, UTF-8, sürüm 1. Kimliklerde küçük ASCII harf, rakam ve tek tire kullan.

## Kimlikler

Yeşilgeçit için greenford ve altı sabit içerik kimliği kullan. Bunlar emine, hanci, ciftci, tuccar, sifaci ve yolcu. Bunlar görünen isimlerden bağımsızdır. Diğer yerleşimlerde npcId olarak yerleşim anahtarına -yerli ekle. Her birine bir kişi yaz.

SettlementDrawings anahtarları windmill, citadel, birch, amber, roots, reeds, port, salt, slate, ash, glacier, frost, lantern, weir, coral, bay, aqueduct. Bunları WorldLocation kimliği olarak kullanma. Halk kodları human, elf, dwarf, halfling, gnome, half-elf, drow, half-orc, tiefling, dragonborn, githyanki. Kaynağın belirlemediği bir halkı öneri olarak açıkça kaydet. İlişkilerde bu 23 kişi için npcId kullan. Kadro dışındaki kişiler için npcId null ve name dolu olsun.

## Konuşma

entries yukarıdan aşağı taranır. when içindeki koşulların tümü doğru olan ilk satırın node alanından başla. En son satır boş when ile varsayılan olsun. Seçeneklerde de aynı koşul mantığı var. Her düğümde en az bir koşulsuz seçim bırak. Koşullarda baştaki ! değili ifade eder.

- seen bu NPC ile daha önce konuşulduğunu belirtir. İlk karşılama seçildikten sonra sonraki ziyaret için saklanır.
- memory:<id> sadece bu kişinin önceki bir seçimle hatırladığı bilgidir. remember alanına yalnız id kısmı yazılır. Boş etki için null kullan. Ödül ve görev bayrağı yazma.
- flour:bread ve flour:sponsor gerçek bayraklardır. flour:waiting, flour:active ve flour:closed hesaplanan takma adlardır. Sırayla FlourCartQuest.BakerWaiting, side-flour-cart durumunun Active olması ve FlourCartQuest.BakeryClosed anlamına gelir. Kefalet ile ekmek aynı anda doğru olabilir. Kefalet tek başına sonuç belirlemez.
- Başka koşul ekleme. Desteklenmeyen görev, itibar, köken veya sır koşullarını ENTEGRASYON.md içinde öner. Gizli bilgiyi varsayılan diyaloğa taşıma.

Her seçimde text, when, check, success ve failure bulunur. Zarsız seçimde check ve failure null. Zarlı seçimde check örneği `{"stat":"cha","dc":12}` ve iki sonuç da dolu olmalı. Stat str, dex, con, int, wis veya cha. Zar oyun tarafında atılacak. Her sonuçta next, action, remember var. next aynı dosyadaki bir düğüme gider. next null konuşmayı bitirir. action yalnız bitişte null, offer_flour veya open_bakery olabilir. Son ikisi Marta'ya özel bağlantı istekleridir. Seçenek when içinde sırasıyla flour:waiting veya flour:bread zorunlu. Eylemler oyunda yeniden doğrulanacak. Kalan hizmetleri mevcut ekrana bırak.

## Takvim

plans içinde ilk uyan when kazanır. Son plan koşulsuzdur. slots tam gün boyunca boşluksuz, çakışmasız ve saat sırasıyla [from,to) aralığını kaplar. 0 ile başla, 24 ile bitir. Normal planda dört zaman dilimi kullan. place önerilen sahne içi noktadır. square erişilebilir dış alan, inn han ve bakery fırındır. Diğer noktalar için var olan bina veya oda karşılığını doğrula ve ENTEGRASYON.md içinde yaz. Olmayan bir binayı açma. Marta beklerken handa, kapalı fırın durumunda dışarıda kalır.

## Kontrol

`node devir/claude-npc-v1/kontrol.cjs` yalnız örneği sınar. Sonuna Content eklemek üretim verisini denetler. Content --full tüm kadroyu zorunlu tutar. Ara kontrolde başka bir planlı NPC henüz yazılmamış olabilir. Denetleyici biçim ve temel bağlantı hatalarını arar. Anlatı, oyun mantığı ve sahne erişimi için ayrıca inceleme gerekir.
