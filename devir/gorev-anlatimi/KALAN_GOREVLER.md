# Yan görevlerin durumu

27 Aralık 2026. Ana hikâye, lonca işleri ve ejderha karşılaşmaları bu listede yok.

## Biten 15 büyük görev

1. Son Vardiya
2. Son Sefer
3. İade Adresi
4. Yokuş Yukarı Uçulur
5. Güneşi Kiraya Veren Adam
6. Mühür Kimde?
7. Suyun Altındaki Çan
8. Son Un Arabası
9. Evimiz Dün Buradaydı
10. Üçüncü Kıtayı Kim Söyledi?
11. Babamın Evi
12. Adını Unutanlar
13. Silinmiş Devriye
14. Yoklama
15. Aynı Renk İki Şişe

Son on birinin adım adım anlatımı: [ONBIR_GOREV.md](ONBIR_GOREV.md)

## Biten 41 yerel görev ve 17 barıştırma işi

Hepsinin adımları, seçimleri, dayanakları ve sonuçları: [YEREL_GOREVLER_YENI.md](YEREL_GOREVLER_YENI.md)

- 40 yerel görev baştan yazıldı. 15’ine, kanıtı görmezden gelen oyuncunun varacağı kötü bir son, 2’sine de yarım başarı eklendi.
- On Sekiz Avuç görevinin konuşmaları açıklaştırıldı, işleyişi aynı kaldı.
- 17 barıştırma işinin bütün konuşmaları yeniden yazıldı, kuralları aynı kaldı.
- 28 küçük anlaşmazlık ve 88 haber tepkisi de aynı üslupla yenilendi.
- Beş görevin adı değişti: Kalaysız Kâseler, Karanlık Yol, Çatlayan Kiriş, İki Sözleşme, Yılda Bir Açan Çiçek.

Bu listede kalan iş yok.

Halkın günlük sohbetleri de 27 Aralık 2026'da yeniden yazıldı. Görevlere dokunulmadı. Kapsam:

- 40 kişinin sohbeti (`Content/Dialogues`). Bazıları artık biten yerel görevin sonunu bilerek selam verir (`done:görev`, `end:görev:sonuç` koşulları, `Residents.cs`).
- 17 sokak tartışması ve başka kasabalara ulaşan haberleri (`Regional/disputes.json`, `Social/10-DISPUTES.json`), 17 atölye işi (`Regional/crafts.json`), komşu kasaba haberleri (`Social/09-NEIGHBOURS.json`).
- 100 haber için söylentiler, oyuncunun karşılıkları ve halkın verdiği cevaplar (`Social/03`, `05`, `06`).
- 91 kısa sokak sohbeti (`StreetDraft/talks.json`; klasör adı taslak olsa da oyun bunu okur), korku ve saygı sözleri, suça tanık olanların sözleri, kasaba kanunları.

Eski metinler `qa/sohbet-once/` içinde.

Aynı gün lonca ve kamp konuşmaları da yeniden yazıldı. İşleyiş, zarlar ve ödüller değişmedi. Kapsam:

- Yedi grubun bütün sözleri, sınavları ve kararları (`Content/Factions/factions.json`, `Factions*.cs`). İşi veren artık ücreti baştan söyler.
- On kamp yeri, 48 anı, 7 kâbus ve gece olayları (`Content/Camp/camp.json`, `Camp*.cs`).
- Edda ile Yurien’in ateş başı sohbetleri, uyarı, ayrılık ve mezar sahneleri (`CompanionScenes.Camp.cs`, `CompanionScenes.cs`).

Eski metinler `qa/lonca-once/` içinde.

28 Aralık 2026'da Edda ile Yurien’in tanışma sahneleri, düşüşten sonraki sahne ve iki kişisel görevi (Yoklama, Aynı Renk İki Şişe) de yeniden yazıldı (`CompanionScenes.cs`, `CompanionQuests.cs`). Metin dışında kod değişmedi. Eski metinler `qa/yoldas-once/` içinde. Oyun sonundaki yoldaş satırları (`CompanionEpilogue.cs`) eski hâliyle duruyor.
