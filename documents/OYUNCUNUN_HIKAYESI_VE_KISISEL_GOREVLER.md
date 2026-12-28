# Unutulmuş Yolcu · Oyuncunun hikâyesi ve kişisel görevler

**Kader Yolları · Göz Kulesi | 1800 | Yazar ve görev tasarımı dosyası**

[Beş bağımsız yan görevin ve altı aile hikâyesinin sahnelerini oku](YAN_GOREVLER_VE_AILE_HIKAYELERI.md)

[Evrenin hikâyesi](EVRENIN_HIKAYESI.md) tekerleğin hâlâ döndüğü yerde biter. Burada yolcu gözlerini açar. [Ana senaryo dosyası](HIKAYE_VE_SINEMATIKLER.md#yolcu) aynı anın kamera arkasını ve kimlerin gerçeği ne zaman öğrendiğini saklar.

**Kararlaştırılan yön.** Kahramanı bir yakını kurtarmıştır. Yedi geçmiş tercihi yolculuğa yansır. Her biten görev dünyada iz bırakır ve sonraki bir olayı değiştirir. Dört ana finalde daha önce verilen kararların karşılığı görülür.

**Bu dosyanın kapsamı.** Aşağıdaki görev adları, yeni kişiler, yollar, seçimler ve epilog varyantları yazım önerisidir. Mevcut oyunda yedi aşamalı geçmiş, hatırlanan kişi, Yol Taşları ve dört final vardır. Yeni görevlerin ve kalıcı harita değişikliklerinin uygulanması ayrı bir geliştirme işidir.

## İçindekiler

1. [Enkazdan son karara](#yolculuk)
2. [Kervanda yanımızda kim vardı?](#bag)
3. [Yedi kişisel görev ve 42 başlangıç seçeneği](#kisisel)
4. [Üç görevin sahne sahne işlenişi](#sahneler)
5. [Dünyada kalan izler ve değişen yollar](#harita)
6. [Aynı kahramanın iki ayrı hayatı](#iki)
7. [Dört finalin değişen son sahneleri](#son)
8. [Süreklilik ve uygulama kontrol listesi](#kontrol)

<a id="yolculuk"></a>
## 1. Enkazdan son karara

**İlk ses.** “Beni unutma.” Kahraman kendi adını, nasıl büyüdüğünü ve kimin sesini duyduğunu bilir. Elini bırakan kişinin son hareketini hatırlamaz. Ekranda duran üç seçenek, düştüğü dünyada ilk olarak neye önem verdiğini gösterir.

| Durak | O anda oyun | Bir sonraki karşılık |
|---|---|---|
| Yeşilgeçit dışı | Yaralıyı kurtar, haritayı incele veya izleri sür. | Kurtarılan yolcu seni enkazdan sonra tanıyan ilk kişidir. Diğer yollar erken bilgi veya enkazda bulunan bir iz sağlar. |
| Han ve enkaz | Tanıkları dinle, eksik sayfaları bul. | Kervanı herkes hatırlar. Birinin senin eskiden oturduğun yeri boş tarif etmesi ilk şüpheyi yaratır. Köken görevi açılır. |
| Kızılburç | Arşive gir veya subayla levhadan birine ulaş. | Doğum kaydında isim yerinde mürekkep izi bulursun. Aile ve çocukluk görevlerinin izleri görünür. Arşiv kapandıysa kopya levhada veya subayın defterindedir. |
| Üç taşın ilki | Bataklık, dağ veya çölde ilk kararını ver. | Eğitim ve meslek görevleri açılır. İlk kurtardığın veya geride bıraktığın topluluğun haberi başka bir hana ulaşır. |
| İkinci taş | Kırık Arşivin Mesajı, yakınını Kule’ye bağlar. | Dönüm noktası görevi açılır. Y06 tamamlandıysa Marcus’un mektubu okunabilir. |
| Üçüncü taş | Güney kapısı açılır. | Amaç görevi açılır. Günlük, dönüşü olmayan seçime varmadan önce hâlâ yardım edebileceğin kişileri gösterir. |
| Eski savaşın izi | Yelhisar → Voss evi → Kharad → mezarlık → gizli çadır → sürgündeki ressam. | Tarih olayları [Y01–Y11 sırasıyla](HIKAYE_VE_SINEMATIKLER.md#sira) öğrenilir. Taşları hangi sırada aldığın düelloyu erkene çekmez. Elenor’la görüştüysen geçmişindeki kesintiyi fark eder. |
| Mor bölge | Mülteciler, devriye, anı yankısı, Piskopos, dinlenme noktası. | Verdiğin önceki sözler hangi tanığın burada olduğunu değiştirir. İsimleri geri vermenin bedelini görürsün. |
| Kule | Arşiv → boş hücre → yol arkadaşın → tam kervan hatırası → kurtarma girişimi. | Hücre 7482 senindir. Kurtarma başarısız olsa bile niçin hatırladığın artık açıktır. |
| Vaelor | İlk yenilgi → düşüş → Kalpaklı Süvari → Kaderbozan → ikinci savaş. | Süvari tek sahnede kalır. Geçmiş seçimleri ikinci savaşın öncesindeki konuşmaya ve yardım biçimine yansır. |
| Mercek | Önce Vaelor’un, sonra yolların kaderini seç. | Son sözden sonra değişmiş haritaya ve yolcunun hayatında en çok iz bıraktığı yere dönülür. |

**Serbestlik.** Yedi kişisel görev kişinin önüne farklı yerlerde çıkar. Hepsi isteğe bağlıdır. Görülmeyen bir görev için oyuncuya suç yüklenmez. Kabul edilip süresi olan bir görevde sonuç doğuracak eşik, seçim yapılmadan önce söylenir. Bir taşı erkenden aldıysan sonradan bulduğun ipucu kaybolmaz.

<a id="bag"></a>
## 2. Kervanda yanımızda kim vardı?

Kahraman başına bir kişi seçilir. Mevcut [RememberedPerson.cs](../src/RetroRpg.Core/Story/RememberedPerson.cs) sırasındaki ilk eşleşme geçerlidir. Geri kalan tercihler yedi kişisel görevi yine oluşturur. Örneğin soylu bir muhafızın yol arkadaşı Cedric olabilir. Soylu aile mirası görevi de yaşamaya devam eder.

| Sıra | Koşul | Kervandaki bağ | Kervanda duyulan söz ve hücrede karşılığı |
|---|---|---|---|
| 1 | Birini Kaybettin | Aven, çocukluk arkadaşın | Çocukken kaybolduğunuzda kullandığınız iki kısa ıslık. Hücreden üçüncü sesi bekler. Önceki kaybın Aven olduğu varsayılmaz. |
| 2 | Yemin Ettin veya Birilerini Korumak | Mira, korumaya yemin ettiğin kişi | “Bir gün de sen arkama saklansan?” Hücrede, seni dışarı iterken ilk kez sözünün dinlendiğini söyler. |
| 3 | Asker Ailesi veya Muhafız | Komutan Cedric | “Son adam çıkmadan sayımı kapatma.” Boş hücreyi gösterir. “Bir kişiyi eksik bildirdim.” |
| 4 | Soylu Aile | Elçi Lucan, kardeşin | Evdeki iki anahtardan birini sana atar. Hücrede ilk sorduğu şey kapının hâlâ tutukluk yapıp yapmadığıdır. |
| 5 | Akademi, Kâtip veya Bilgiyi Bulmak | Usta Elowen | Kâğıdın boşluğuna adını yazmanı ister. Hücrede yazıyı tanır. “Hâlâ son harfe yer ayırmıyorsun.” |
| 6 | Tüccar Ailesi, Tüccar veya Kervanda | Kervanbaşı Alaric | İki kişilik geçiş ücretini kendi kesesinden verir. “Bir kişilik yer çıkacağını bilsem pazarlık ederdim.” |
| 7 | Kalan geçmişler | Yolcu Lyra, memleketinden biri | Eve dönüşte hangi yoldan gideceğinizi konuşursunuz. “Yokuşun başındaki ağacı bulabildin mi?” |

**İki ayrı tanık.** Prologda kurtarılabilen yaralı, bu tablodaki tutsakla aynı kişi olamaz. Hiçbir kişisel görev için tutsak Kule’den önce fiziksel olarak köyde görünmez. Kardeşin Lucan ise miras duruşmasında kendisi gelmez, çocukken sakladığı anahtar ve bıraktığı mühür kullanılır.

<a id="kisisel"></a>
## 3. Yedi kişisel görev ve 42 başlangıç seçeneği

Her satır [karakter oluşturmadaki](../src/RetroRpg.Core/Characters/CharacterBackground.cs) bir tercihe karşılık gelir. Bir karakter her tablodan bir satır alır. Böylece her yolculukta yedi kişisel mesele vardır. Satırlardaki iki sonucun da iki karşılığı bulunur. Önce dünyada somut bir şey değişir. Sonra başka bir sahnede biri o değişikliğe göre davranır.

### I · Köken — Eve Giden Yolu Kim Çizdi?

**Günlük.** “Bu yolu karanlıkta da bulurum. Yolun sonundakiler beni bulabilir mi?”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Kırsal Köken · `origin-village` · Yeşilgeçit’in kurumuş arkı | Suyu köy bostanına çevir. Bahçeler yeşerir. Aile duruşmasına bahçıvan tohum defteri getirir. | Suyu değirmene ver. Çark döner. Kışın ilk ununu değirmenci sığınan ailelere yollar. |
| Şehir Kökeni · `origin-city` · Kızılburç’un örülü kapısı | Çocukluğundaki pazarı yeniden aç. Satıcılar sokağa döner. Bir satıcı arşivden çıkan mührü tanır. | Avluyu konukevine ver. Pazar başka sokağa taşınır. İleride kaçan bir tanık burada saklanır. |
| Sınır Boyu · `origin-frontier` · Yelhisar karakolu | İşaret ateşini yak. Gece devriyesi başlar. Sonraki kafileye muhafız eşlik eder. | Feneri aşağıdaki geçide taşı. Dağ yolu karanlık kalır. Sınırdan geçen aileler seni yeni yerlerinde ağırlar. |
| Kıyı Halkı · `origin-coast` · Fener Koyu’nun susan feneri | Büyük feneri onar. Ticaret gemileri döner. Alaric’in eski tayfası sana yük defterini açar. | Küçük iskeleye sis çanı kur. Kayıkçılar gece çalışır. Kayıp balıkçı aramasına bir kayık gelir. |
| Dağ Yurdu · `origin-mountain` · Ayazçam’ın yıkık geçidi | Halat köprüsünü yenile. Yaya kestirmesi açılır. Manastırın kuryesi mektubu bizzat getirir. | Alt yoldaki sığınağı onar. Uzun yol güvenli hâle gelir. Fırtınada bir aile burada hayatta kalır. |
| Tapınak Bölgesi · `origin-temple` · Buzul Manastırı’nın avlusu | Ziyaretçi kapısını aç. Hacılar döner. Bir ziyaretçi eski adının işlendiği bezi getirir. | Avluyu şifahaneye ayır. Hastalar içeri alınır. Bir hemşire daha sonra silinen geçitten gelenleri tanır. |

### II · Aile — İkinci Tabak

**Günlük.** “Kapıdaki çizginin tarihini biliyorum. Boyumu ölçen el beni tanımıyor.”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Çiftçi Ailesi · `family-farmers` · Yeşilgeçit’te haciz günü | Aile evini ve tarlayı geri al. Çatı onarılır. Final sofrası eski evde kurulur. | Araziyi ortak ambara devret. Eve tahıl çuvalları gelir. Aile komşularla aynı uzun sofrada buluşur. |
| Zanaatkâr Ailesi · `family-artisans` · Yelhisar’da sökülen ocak | Atölyeyi aile adına işlet. Eski damga geri gelir. Demirci kırık bir yadigârı ücretsiz onarır. | Ocağı çıraklara aç. Avluya tezgâhlar kurulur. Bir öğrenci son yolculuğun için kendi yaptığı tokayı verir. |
| Tüccar Ailesi · `family-merchants` · Vaha Pazarı’nda mühürlü depo | Eski ortaklık payını iste. Aile dükkânı açılır. Kervanbaşı ileride sana bir araba ayırır. | Depoyu borçlu esnafa bölüştür. Küçük tezgâhlar çoğalır. Bir satıcı kayıp kervanın sandığını bulur. |
| Asker Ailesi · `family-soldiers` · Yelhisar’ın eksik yoklaması | Birliğin itibarını iade ettir. Bayrak yeniden asılır. Darius senin için nizamiye kapısında kefil olur. | Emir defterini ailelere ver. Anma duvarı yapılır. Dul eşlerden biri geri çekilme emrinin tanığını bulur. |
| Soylu Aile · `family-nobles` · Kızılburç’ta mühürlü konak | Mirası üstlen. Konak ve bahçe kapısı açılır. Sonraki duruşmaya aile sıfatıyla girersin. | Kullanım hakkını içeride yaşayanlara bırak. Konak sığınağa dönüşür. Son geçişe ev halkı erzak yollar. |
| Göçebe Aile · `family-wanderers` · Yel Değirmeni Ovası’nda boş çadır halkası | Kervana kalıcı kışlak kur. Kuyunun çevresinde evler belirir. Dağdan gelen kafile burada konaklar. | Eski göç hakkını al. Mevsimlik çadırlar yeniden görünür. Ailen finalde seni yol kenarında karşılar. |

### III · Çocukluk — Bunu İkimizden Başka Kimse Bilmezdi

**Günlük.** “Bir çocukken sakladığım şeyi arıyorum. Bulursam bana kimin inanacağını bilmiyorum.”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Ormanlarda · `childhood-woods` · Akhuş’ta içi oyuk ağaç | İşaretleri köylülerle paylaş. Kılavuz patikası açılır. Kayıp çocukları devriye geri getirir. | Sığınağı saklı tut. Orada yaşayanlar yerlerini korur. Sürgün görevinde sana gizli geceleme yeri açarlar. |
| Sokaklarda · `childhood-streets` · Kızılburç’ta tebeşir izleri | Geçidi sokak çocuklarına bırak. Dam uçlarına ipler gerilir. Çocuklar bir tutanağın kopyasını getirir. | Geçidi kaçakçılara kapat. Karakol kurulur. Geceleri açık kalan dükkân sahibi mahkemeye gelir. |
| Kitaplarla · `childhood-books` · Kütüphanedeki yarım masal | Son sayfayı yazıp çocuklara oku. Okuma odası dolar. Sonraki han gecesinde çocuklar senin sonunu oynar. | Adı silinmiş yazarı ara. Eseri onun adıyla bastır. Bir kâtip araştırmandaki aynı kalemi tanır. |
| Atölyede · `childhood-workshop` · Fenerli Maden’de kırık oyuncak | Oyuncağı onarıp sahibine ver. Vitrinde hareket eder. Çocuk, yapan kişinin el işaretini gösterir. | Çarkını maden alarmına tak. Girişte çan çalışır. Daha sonra işçiler göçüğü önceden haber alır. |
| Kışlada · `childhood-barracks` · Yelhisar talim avlusu | Eski oyunu yeniden öğret. Avlu çocuklara açılır. Darius seni hareketinden tanıdığını sanıp duraksar. | Oyunun gizli kaçış yolunu askerlere göster. Tahliye kapısı açılır. Bir sonraki alarmda yaralılar dışarı taşınır. |
| Kervanda · `childhood-caravan` · Mercan Köprüleri’nde yarım ezgi | Tayfayla şarkıyı tamamla. Limanda akşam korosu kurulur. Naerys sonraki seferde eksik kıtayı söyler. | Ezgiyi yalnız eski arabacılara öğret. Gizli çağrı geri döner. Fırtınada kayıp kervan sana cevap verir. |

### IV · Eğitim — Silinmiş İmza

**Günlük.** “Ben bu satırı yazarken mürekkebi döktüğümü bile hatırlıyorum. Altında başka birinin adı var.”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Kendi Kendine · `education-self` · Akhuş’ta bozuk su saati | Çözümü meydanda göster. Saat yeniden çalışır. Köylüler sonraki olaya zamanında yetişir. | Çırağa söktürüp kendisine kurdur. Bir okul tezgâhı açılır. Çırak sonradan uzaktaki ikinci saati onarır. |
| Lonca Eğitimi · `education-guild` · Yelhisar’da iki usta damgası | Eserini tescil ettir. Ruhsatlı tezgâh açılır. Usta lonca mahkemesine sana kefil gelir. | Kalıbı paylaş. Seyyar tamirciler gelir. Savaş sonrası kasabalarda onarımlar hızlanır. |
| Tapınak Eğitimi · `education-temple` · Nymera şapelindeki eksik adlar | Ölülerin adlarını ailelere ulaştır. Mezarlar işaretlenir. Bir aile sana bir emanet bırakır. | İsimsiz sığınanları koru. Kapalı bölüm hizmete girer. Kaçan bir tanık orada güvende kalır. |
| Askerî Eğitim · `education-military` · Kuşatma sınıfında eski plan | Gedik bilgisini garnizona ver. Sur güçlenir. Nöbetçi sonraki baskında halkı içeri alır. | Tahliye çizimini mahalleye dağıt. Çıkış levhaları asılır. Aileler askeri beklemeden kaçar. |
| Akademi · `education-academy` · İki isimli araştırma | Yazarlığını kanıtla. Araştırma odası açılır. Kule arşivinde kendi işaretlerinle ek bir satırı çözersin. | Yöntemi herkese yayımla. Köy okullarına kopyalar gider. Bir öğrenci silinmiş bir ismi okumayı öğrenir. |
| Saray Eğitimi · `education-court` · Kızılburç’ta değişen antlaşma | Aslına dönülmesini sağla. Eski elçilik açılır. Müzakere masasına resmî tanık gelir. | Yeni metne halkın imzasını ekle. Dilekçe masası kurulur. Sürgünler adına bir sözcü seçilir. |

### V · Meslek — Bensiz Geçen Vardiya

**Günlük.** “Bir işin kime ait olduğunu defterden silebilirsin. O işi kimin nasıl yaptığını bazen bir düğüm ele veriyor.”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Avcı · `profession-hunter` · Akhuş’ta boş kapanlar | Av sahasını döngüyle kullan. Sınır taşları dikilir. Köyde kışlık et bulunur. | Alanı yavrulara ayır. Kapanlar sökülür. Yeni sürünün izleri kayıp bir avcıya götürür. |
| Muhafız · `profession-guard` · Kızılburç’ta adını taşımayan anahtar | Eski görevi yeniden üstlen. Bir kuleye nöbetçi gelir. Arşiv tanığına güvenli refakat sağlanır. | Anahtarı halk meclisine ver. Gece kapısı sivillere açılır. Bir kaçak aile yeniden birleşir. |
| Şifacı · `profession-healer` · Saz Bentleri’nde tek kayık | Kayığı gezici şifahaneye çevir. İskeleye tedavi çadırı kurulur. Alden bir hastayı yanında getirir. | Kayığı acil nakle ayır. Karşı kıyıda sedye yolu açılır. Yaralı balıkçı kıyıya vaktinde ulaşır. |
| Tüccar · `profession-trader` · Kehribar Vahası’nda son su yükü | Resmî kervana katıl. Pazar düzenli su alır. Uzak obadan yeni bir talep gelir. | Suyu küçük obalara götür. Kuyu başında seyyar pazar kurulur. Oba sana su kemerinin eski yolunu gösterir. |
| İzci · `profession-scout` · Kül Yaylası’nda iki iz | Güvenli sırtı işaretle. Taşıyıcılar yeni yol kullanır. Dönerken bir kafilenin sağ geçtiğini görürsün. | Sessiz geçidi koru. Mülteci rehberleri kalır. Son yürüyüşte bir aile kayıp izciyi getirir. |
| Kâtip · `profession-scribe` · Kızılburç’ta ikinci defter | Sahte kayıtları açıkla. Vergi dairesinin önü kalabalıklaşır. Haksız borçların biri silinir. | Tanıkları saklayarak kapalı soruşturma başlat. Memur görevden alınır. Bir muhbir sana yeni belge getirir. |

### VI · Dönüm noktası — Unutulmanın Bedeli

**Günlük.** “Birinin beni unuttuğunu ilk kez kendi lehime kullanabilirim.”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Baskından Kurtuldun · `turning-raid` · Boşaltılan mahalle | Yıkıntılara geri dönüp nöbet kur. Evlerin ışıkları yanar. Eski komşular sonraki sefer orada toplanır. | Sağ kalanları güvenli bir yere taşı. Harabe kalır. Yeni mahallede çocuklar eski sokağın adını yaşatır. |
| Sürgün Edildin · `turning-exile` · Kalenin kayıtsız emri | Kendi davanı yeniden aç. Mahkeme kararı kapıya asılır. Başka bir sürgün de başvurur. | Yeni adınla başkalarının çıkışını sağla. Sınırda gece kafilesi görünür. Eski evine resmî dönüşten vazgeçersin. |
| Bir Kalıntı Buldun · `turning-relic` · Kökiskele’de yankı | Eski kalıntıyı koruyuculara ver. Sarnıç kapısı mühürlenir. Bekçiler taşın öyküsünü anlatır. | İncelemeye aç. Küçük kazı kampı kurulur. Bir öğrenci aynı işareti gözlemevinde bulur. |
| Borçlandın · `turning-debt` · Boş isimli senet | Borcu tanı, taksit için çalış. Kefilin dükkânını korur. Kule yoluna malzeme yollar. | Borcu inkâr et. Kefilin tezgâhı kapanır. Onu sonra hamallar sırasında bulursun. |
| Yemin Ettin · `turning-oath` · Mira’nın açık bıraktığı kapı | Onun başladığı nöbeti sürdür. Sığınak açık kalır. Mira kurtulursa ilk sorduğu çocukları karşısında bulur. | Nöbeti tek kişiden mahalleye devret. Ortak bir avlu kurulur. Kurtarma başarısız olsa bile insanlar onun sözünü yaşatır. |
| Birini Kaybettin · `turning-loss` · Aven’le saklanan eski hatıra | Kaybettiğiniz kişinin adını anı taşına işle. Meydanda anma gecesi yapılır. Aven’in ıslığını başkaları öğrenir. | Yadigârı son sahibine ulaştır. Evde küçük bir ocak yeniden yanar. Aile Aven’in sana son mektubunu verir. |

**Kural.** Geçmişte bulunan kalıntı, prologda edinilen Kara Harita Parçası’ndan farklıdır. Ailedeki kayıp, baskın ve sürgün bütün evlere aynı sahneyi uygulamak için kullanılmaz. Oturulamaz durumdaki evin görevi geçici yerleşime veya tapu kaydına taşınır. Kimsenin ölmüş bir yakını kendiliğinden kapıyı açmaz.

### VII · Amaç — Beni Hangi Adla Anacaklar?

**Günlük.** “Bir adım daha atarsam Kule görünecek. Dönmezsem ardımda ne bırakmış olacağım?”

| Geçmiş ve tetik | Birinci yol | İkinci yol |
|---|---|---|
| Şan Kazanmak · `goal-glory` · Kızılburç’ta zafer ilânı | Kendi adınla sorumluluğu al. Tören düzenlenir. Sonunda halk ya seni çağırır ya da isimsiz bir sancak taşır. | Kurtarılanların adlarını yazdır. Duvar ortak anıta dönüşür. Son söz bir çocuğun okuduğu isimlerdir. |
| Servet Edinmek · `goal-wealth` · Kervan hesabı | Kazancı dükkâna yatır. Ticaret evi açılır. Finalde devralanın kim olduğu görülür. | Ulaşımı finanse et. Ücretsiz sefer kurulur. Aileler ilk kez birbirine ücret ödemeden gider. |
| Bilgiyi Bulmak · `goal-knowledge` · Son kopya | Tek aslı korumaya al. Muhafızlı arşiv kurulur. Finalde anahtarı kime verdiğin görülür. | Kopyaları dağıt. Köylerde okuma masaları kurulur. Mercek kırılırsa bile metnin okunabilen kısmı yaşar. |
| İntikam Almak · `goal-revenge` · Hesap günü | Faili herkesin önünde yargılat. Mahkeme açılır. Zarar gören başkaları da konuşabilir. | Hesabı doğrudan kapat. Adamın adamları dağılır. Ardında bıraktığı geçidin başına kimin geçtiği gösterilir. |
| Birilerini Korumak · `goal-protect` · Son güvenli yer | Halkı tahliye et. Bölge boşalır. Önceden hazırladığın sığınaklar dolmaya başlar. | Yerel savunmayı örgütle. Barikatlar kurulur. Nöbeti kimlerin üstlendiğini epilogda görürsün. |
| Özgür Olmak · `goal-freedom` · Geçiş mührü | Mührü yok et. Serbest geçiş açılır. Kafileler ilk yolculuğuna çıkar. | Yetkiyi sınırlı süreyle seçilmiş kılavuzlara ver. Paylaşımlı karakol kurulur. İlk görev değişimi finalde yaşanır. |

Amaç, karakterin yola çıkarken ne istediğini belirler. Nasıl birine dönüştüğünü son kararı gösterir. İntikam için yola çıkan biri, yargıyı seçerek ilk niyetinden uzaklaşabilir. Bu ayrıntı Yeni Gözcü’nün tonuna eklenebilir. Mevcut sınıf ve amaç hesabını değiştirmek ayrıca kararlaştırılacak.

<a id="sahneler"></a>
## 4. Üç görevin sahne sahne işlenişi

### İkinci Tabak · Soylu Aile · Kızılburç

**1. Kapı.** Yağmur yağıyor. Elin, zile uzanmadan önce kapıyı dizinle kaldırıyor. Kapı açılıyor. İçerideki kadın şaşırıyor.

> **Kadın** — Bunu nereden bildin?
>
> **Yolcu** — Kışın hep şişer. Babam üç kere rendeledi.

Duvarlarda aile portrelerinden daha açık renkli dikdörtgenler kalmış. Salonda çamaşır ipleri var. Konakta yedi aile barınıyor. Tapu memuru evin sahibinin bulunamadığını, ertesi sabah satış yapılacağını söylüyor.

**2. İkinci anahtar.** Merdiven altındaki bölmede, iki kardeşin boylarını yan yana çizdiği bir tahta var. Çizgilerden birinin üstü boş. Altında yedek anahtar duruyor. Aradığın kişi Lucan ise anahtarı çevirdiğinde onun kervandaki sözü bir an duyulur. Diğer bağlarda aynı işlevi aile mührü görür.

**3. Duruşma.** Eğitimine göre kâtipteki yazım hatasını bulabilir, saray usulüyle itiraz edebilir veya bir ustaya kilidin yaşını inceletebilirsin. Zar başarısızsa tanık bulmak için ikinci bir yolculuk gerekir. Başarısız zar sonucu senin yerine tapuyu devretmez.

**4. Karar.** Evin hakkını alırsan aile arması geri asılır. Bahçe içinden kaleye kısa bir yol açılır. Yedi aile yer değiştirmek zorundadır. Önceden açtığın konukevi varsa aileler oraya taşınır, yoksa sur dışında çadır kurarlar. Konağı onlara bırakırsan avluda ortak sofra kurulur. Bahçe kestirmesi kapanır. Kule yolunda yardım, sığınan ailelerden gelir.

**5. Dönüş.** Yeni sahibi olduğun konakta soğuk bir oda ve eski bir çocuk yatağı bulabilirsin. Konağı bıraktıysan aynı yatakta bir çocuk uyur. Kapı yine şişmiştir. Bu sefer içeriden bir ses gelir.

> “Dizini altına koyup biraz kaldır. Bizim kapı böyle.”

### Eksik Yoklama · Asker Ailesi · Yelhisar

**1. Nöbetçi.** Darius seni tanımaz. Aynı alayda olduğunuzu söylediğinde silahına davranır. Sonraki cümleni tahmin ettiği eski bir nöbet türküsünü mırıldanmaya başladığında eli kılıcından iner.

> **Darius** — O kıtayı yasaklamışlardı.
>
> **Yolcu** — Sonra da ceza diye kırk tur koşturmuşlardı.
>
> **Darius** — Kırk bir. Sonuncuyu saymamıştık.

**2. Sayım.** Masaya yedi erzak tası, altı ad ve eski bir nöbet çizelgesi gelir. Oyuncu boş tası doğru vardiyaya yerleştirir. Her yanlış deneme yeni bir ipucu verir. Darius, kervandan sonra başına gelenleri çözemez ama eskiden taburda bir kişinin daha olduğunu kabul eder.

**3. Bedel.** Asıl defterde, sivillerin geçebilmesi için geri çekilmeyi geciktiren birliğin emre karşı geldiği görülür. Karargâh, son sayfa saklanırsa alayın itibarını iade etmeyi önerir. Sancağın geri dönmesiyle kışla yardım yollar. Sayfayı ailelere verirsen komutan soruşturulur, askerî destek gecikir, anıt duvarına sivillerin adı da kazınır.

**4. Sonraki sahne.** Çocukluğunu da kışlada geçirdiysen daha önce açtığın tahliye kapısı ikinci yolun bedelini azaltır. Asker gelmeden aileler dışarı çıkar. Bu seçim yoksa onları çok daha uzaktaki sığınakta bulursun.

### Silinmiş İmza · Akademi · Kızılburç

**1. Ders.** Bir öğretim görevlisi, yıllar önce yazdığın yol ölçme yöntemini kendi adıyla anlatmaktadır. İlk örnekteki hatayı o daha tahtaya yazmadan söylersin.

> **Hoca** — Daha o satıra gelmedim.
>
> **Yolcu** — Ben geldim. O yüzden ikinci sayfayı yırttım.

**2. Kanıt.** Koparılmış sayfanın altına sinen çizgilerle iki haritayı üst üste getir. Eski hocanın sakladığı ilk çizimde de aynı hata vardır. Araştırmayı sahiplenen kişi eseri yıllardır korumuştur. Gerçek yazarı anımsayamadığında çalışmayı çöpe gitmekten kurtarmak için kendi adıyla kayda geçirmiştir.

**3. Karar.** Yazarlığını geri alırsan araştırma odasına girebilir ve Vaelor’un ikinci nüshasındaki silinmiş bir açıklamayı okuyabilirsin. Eseri serbestçe dağıtırsan okul çocukları kayıp yolları izlemeyi öğrenir. Sonradan üçüncü bir köyde, kendi haritasını elinde tutan bir çocuk seni düzeltir.

> “Oradan geçemezsin. Geçen ay su yükseldi. Ben yeni yolunu çizdim.”

Bu cümle, başka bir görevde gerçekten suyu yükselttiysen oynar. Su seviyesi değişmediyse çocuk henüz çizilmemiş bir dinlenme yerini ekler. Kişisel görev metni haritadaki son durumu okumalıdır.

<a id="harita"></a>
## 5. Dünyada kalan izler ve değişen yollar

Bir olayın üç kez karşılığını görürüz. **Karar anında** ne yaptığımız anlaşılır. **Bir sonraki ziyarette** yeni düzenle karşılaşırız. **Daha sonra** başka biri o düzene göre hareket eder. Her görev için dönüp bakılabilecek bir yer ya da insan bulunur. Küçük olaylar da en az bir sonraki konuşmayı, hizmeti veya başka bir olayın koşulunu değiştirir.

### Bölge örnekleri

| Olay | Haritaya bakınca | İçeri girince | Sonraki etkisi |
|---|---|---|---|
| Son Un Arabası · yalnız garnizon | Fırının kepengi kapalı | Komutan kefil olur. Marta’nın ekmek tezgâhı boştur. | Kışla açılır. Köyde azık indirimi yoktur. Aile sofrasına köy ekmeği konmaz. |
| Son Un Arabası · yalnız köy | Fırın bacası tüter | Yol azığı 2 altındır. | Kışlada başka yoldan izin gerekir. Sofrada sıcak somun vardır. |
| Son Un Arabası · değirmen üzerinden iki teslimat | Fırın açık, kale avlusunda erzak arabası | İki hizmet de açıktır. | Yeni ortak ambara askerler de un bırakabilir. |
| Saz Bentleri · su çekilmiş | Eski çan kulesinin temeli görünür. Dar bir yaya geçidi açılır. | Kayıkçı iskelesini taşır. Eski evlerin adları okunur. | Alden’in ve balıkçıların tanıklığına göre hatıra gecesi veya sessiz bir anma düzenlenir. |
| Saz Bentleri · su yüksek | İskele işler. Kara kestirmesi su altındadır. | Kayıkçılar hangi seslerin kendilerine ait olduğundan emin değildir. | Fener Koyu’nda sis çanı seçildiyse geceleri bir kayık daha ulaşır. |
| Kül Yaylası · okul kurtarıldı | Karşı kıyıda yeni bir sınıf çadırı | Çocuklar hangi ailelerin eksildiğini sorar. | Akademi araştırmasını paylaştıysan okulda harita dersi açılır. |
| Kızılburç · konak sığınak oldu | Avluda çamaşırlar ve yanan ocak | Halk mutfağı, yatak ve haber masası | Başka bir bölgedeki tahliyede aileler çadır yerine burada kalabilir. |
| Drakmor · Babamın Evi | Kapıda değişen arma veya iki ayrı ad | Hangi ailenin orada yaşadığı ve mezarlara kimin erişebildiği görülür. | Elenor’la eski haklar konuşulurken yaşanan karar anılır. Hüküm seçenekleri henüz açık. |

Son Un Arabası’nın kefalet, kepenk ve azık sonuçları oyunda var. Buradaki yeni harita gösterimleri, sahneler arası bağlantılar ve Saz Bentleri’nin olası su seviyeleri taslaktır.

### Güneybatı ormanı · değişim örneği

Ormanı yakma görevinin kimin tarafından verileceği, sebepleri ve kesin sonları açık kalır. Aşağıdaki örnek, ağır bir harita kararının hangi noktaları etkilemesi gerektiğini gösterir.

- **Karardan önce.** Ormanla bağlantısı bulunan kişiler ve kullanılmaz hâle gelebilecek geçitler sahnede anlaşılır. Oyuncu seçimden sonra bir daha eski hâline dönmeyecek bir kararı onaylar.
- **Hemen sonra.** Haritanın sadece etkilenen kısmında duman ve kararmış ağaçlar görünür. Orman patikası kapanırsa yolcu tehlikenin dışındaki son güvenli noktada kalır. Eski rota yeniden hesaplanır. Suya ya da dağın üzerinden kestirme çizilmez.
- **Bir sonraki yerleşimde.** Göç edenlerin nereye gittiği aranabilir. Daha önce konukevi veya konak açıldıysa oraya, yoksa sur dışına yerleşirler. Orman ürünleri azalır. Bir tüccar yeni yolundan ötürü fiyat değişikliğini açıklar.
- **İleride.** Elarion’un akıbeti ayrıca yazılacak. Yokluğunda bir ana ipucu yalnız ona bağlı kalmaz. Ormandaki çocukluk görevini henüz yapmamış kişi, ağacın oyuntusundan kurtarılan eşyayı artık göç eden ailenin yanında arar.
- **Finalde.** Eski yollar geri gelse bile yanmış ağaçlar geçmişe dönmez. Yerleşenler ve sonradan yapılan onarımlar seçilen gelecekte görünür.

### Aynı kararın iki farklı konuşması

Orman halkı Kızılburç’a gelirken konak açıksa bir çocuk mutfakta üçüncü tencereyi ocağa koyar.

> “Dün yedi aileydik. Bu sabah gelenlerle dokuz. Kepçeyi biraz küçülttük.”

Konak özel mülkte ve başka konukevi yoksa aynı çocuğu sur dışında çadır ipi tutarken buluruz.

> “Aşağıdaki evin kapısını açmayı biliyorum. Ama artık anahtarı başka birindeymiş.”

Bu iki ihtimalin arasındaki farkı belirleyen karar, orman görevinden saatler önce verilmiştir.

### Çakışma kuralları

- Bir binanın sahibi ile fiziksel durumu ayrı ele alınır. Yanmış bir dükkân aynı anda açık gösterilmez. Tamir sahnesi yaşanırsa faaliyet yeni binada sürer.
- Bir kişinin yaşayıp yaşamadığı, bulunduğu yer ve kimi hatırladığı ayrı sorulardır. Ölü birine masada replik verilmez. Taşınan bir kişi eski köyde de belirmez. Unutan biri daha sonra edindiği bilgileri korur.
- Görev teslimi sırasında yol kapanıyorsa yolcu başka yere ışınlanmaz. Yeni hedef, ulaşılabilir yol ağına bağlanır. Rota uzunluğu değişince onaydan önce gösterilir. Mor bölgenin tek güney girişi korunur.
- Gereken ana ipucunun en az bir erişilebilir kaynağı bulunur. Bir köprü yıkıldıysa kayık, çevre yolu veya açık bir onarım görevi gerekir. Bir defter yanmışsa ikinci nüsha veya tanık yeni hedef olur.
- Bir önceki karar sonraki görevin kolay yolunu kapatabilir. Bu durum görünür bir bedeldir. Alternatif yoldan aynı ödülün tamamı otomatik verilmez.
- Kader Merceği kayıp bağlar üzerinde etkilidir. Geride kalan ekonomik, siyasi ve fiziksel değişiklikler ancak ayrıca yaşanan bir olayla değişir.

<a id="iki"></a>
## 6. Aynı kahramanın iki ayrı hayatı

**Örnek karakter.** Şehir Kökeni → Soylu Aile → Kışlada → Akademi → Muhafız → Borçlandın → Birilerini Korumak. Geçmiş kurallarına göre Mira’yı arar. Mira’nın “Bir gün de sen arkama saklansan?” sözü, Kule’ye kadar bir şaka sanılır.

| Karar | Birinci yolculuk | İkinci yolculuk |
|---|---|---|
| Köken | Şehirdeki pazar geri gelir. | Avlu konukevi olur. |
| Aile | Konak yedi aileye kalır. | Yolcu mirasını alır. Yedi aile konukevine taşınır. |
| Çocukluk | Askerlere eski tahliye yolu gösterilir. | Avlu çocuklara açılır. |
| Eğitim | Araştırma yayımlanır. | Yazarlık geri alınır. |
| Meslek | Anahtar mahalleye verilir. | Kuleye resmî nöbetçi konur. |
| Dönüm noktası | Kefil kurtulur. | Kefilin tezgâhı kapanır. |
| Amaç | Mahalle tahliye edilir. | Mahallede savunma kurulur. |
| Kule | Mira kurtulur. Mercek kırılır. | Mira kurtulur. Mercek kırılır. |
| Son görüntü | Gece kapısında eski kefil yiyecek dağıtır. Mira çocuklarla konakta yeni bir haritaya eğilir. Yolcu boş bir yere kendi adını yazar. | Eski muhafız kulesinden avluya bakarız. Hamallardan biri kapıda bekler. Mira kapıyı kaldırıp açar. Eski kefilin yolcuyla konuşmak istediği anlaşılır. |

İki yolculukta da Mira kurtuldu ve Mercek kırıldı. İlkinde geriye bir mahalle sofrası kaldı. İkincisinde anahtar geri alındı, borç hâlâ kapıda bekliyor.

<a id="son"></a>
## 7. Dört finalin değişen son sahneleri

### Önce dünya, sonra bir ev

1. **Vaelor.** Öldürme, hapsetme veya uygun koşulda ikna. Onu ikna etmek için tutsak kurtarılmış olmalı veya en az iki uzlaşmacı taş kararı bulunmalı.
2. **Mercek.** Dört ana karardan biri. Paylaştırma için iki uzlaşmacı taş ve bataklık, dağ, çöl arasından en az iki bölgede 2 veya üzeri güven gerekir. Yeni kişisel görevler bu hesabı sessizce değiştirmez.
3. **Bölge.** Oyuncunun değiştirdiği iki veya üç yer kısa görüntülerle gösterilir. Önce kalıcı yıkım veya göç, sonra karşılığı ödenmiş bir söz ve bir küçük ayrıntı seçilir. Diğer bitmiş görevler son günlükte yer alır.
4. **Yakın.** Kurtarılan tutsak Kule’den çıkabilir. Başarısız kurtarmada kişi özgür bir yol arkadaşı olarak gösterilmez. Her iki durumda da geri dönen hatıra ile birinin bedenen kurtulması ayrı sonuçlardır.
5. **Kişisel kapanış.** Ailenin son adresi, yaşayan tanık ve kahramanın bıraktığı eser birlikte değerlendirilir. Son cümleden sonra sonuç özetiyle sahnenin anlamı açıklanmaz.

| Seçim | Geçmişe ne olur? | Aile yerinde kaldıysa | Ev yitirildiyse veya aile yoksa |
|---|---|---|---|
| Eski Yolları Geri Getir | Eski yakınlar yolcuyu hatırlar. Kaybolan güzergâhların yerini yeniden bilirler. | Kapı açılmadan içeriden adı söylenir. | Hayatta kalanlar yeni adreslerinde onu karşılar. Kimse kalmadıysa eski bir dost anma taşındaki boşluğu onun adıyla tamamlar. |
| Yolları Halklara Paylaştır | Hatıralar bölgelerin kendi yollarını açma sırasıyla geri gelir. | İlk mektup en çok yardım edilen açık bölgeden gelir. İkinci mektupta tanıdık bir el yazısı vardır. | Göç edenler yeni yerleşimlerini tarif eden el çizimi bir harita gönderir. |
| Kader Merceği’ni Yok Et | Eski bağlar silik kalır. Enkazdan sonraki dostluklar sürer. | Annesi hayattaysa ikinci tabak sahnesi oynar. | Sığınakta yabancıya bir tabak uzatılır. Eski evden kimse kalmadıysa kurtarılan birinin “Yolunu gözlüyorduk” sözüyle yeni bağ görünür. |
| Yeni Gözcü Ol | Kahramanın adı insanların hafızasından çekilir. Eskiden ve enkazdan sonra kurduğu bağlar bu bedelden etkilenir. | Masada niçin konduğunu kimsenin bilmediği ikinci tabak kalır. | Yeni semtte çocuklar kimin açtığını bilmedikleri kapıyı dizleriyle kaldırarak geçer. |

**Mira ve Gözcü örneği.** Mira kurtarıldıysa Kule’den çıkar. Kapıdan geçerken teşekkür etmek için arkasına döner. İsim aklına gelmez. Elinde tuttuğu haritayı bağrına basar ve bir başkası için kapıyı açık tutar. Mira kurtarılamadıysa o kapı boş kalır. Karakter bu sahnede görünmez.

**Her durumda kalan küçük ayrıntı.** Son Un Arabası’nda köyü doyurduysan ikinci tabak sahnesinde sıcak ekmek vardır. Yalnız kaleye yardım ettiysen masaya çorba gelir. İki tarafı da kurtardıysan ekmek, kışladan geri gönderilen işaretli bezin içindedir.

### Bir bölgenin kaderi nasıl gerçekten değişir?

**Örnek · Kızılburç’a sığınan orman halkı.** Orman zarar gördüyse son bölge sahnesini yalnız Mercek seçimine göre yazma. Önce hangi ailelerin güvenli bir yere vardığına, sonra gelecek yıl nasıl geçineceklerine bak.

| Oyun boyunca oluşan durum | Ertesi bahar |
|---|---|
| Orman korundu, göç yaşanmadı | Aileler kendi köyündedir. Göç sahnesi hiç gösterilmez. |
| Orman zarar gördü, konak veya konukevi açık, bir de ortak ambar var | İlk kışın erzağı yetti. Kül sınırında fidanlık kuruldu. Haritanın yanmış bölümü içinde küçük yeşil sıralar görünür. |
| Orman zarar gördü, barınak var, ortak erzak yok | Aileler şehirde yeni bir mahalle kurdu. Orman yolundaki eski köy boş kalır. Pazar sabahı eski köyün adıyla tezgâh açılır. |
| Orman zarar gördü, barınak yok, serbest geçiş veya ücretsiz sefer var | Aileler kıyıya ulaştı. Eski kayıkhaneyi atölyeye çevirdiler. Fener Koyu’nda yeni bir iskele görünür. |
| Orman zarar gördü, ne barınak ne çıkış sağlandı | Şehir dışındaki geçici kamp bir kış daha yerinde kaldı. Eski yolun başına yakınlarını arayanların ilanları asıldı. |

Yukarıdan aşağıya ilk uygun satır seçilir. Kafile sonradan taşınmışsa son adresi esas alınır. Ardından Mercek kararı o bölgenin anılarını etkiler. Böylece iki kişi Eski Yolları Geri Getir’i seçtiğinde biri köye dönen bir halk, diğeri kıyıda kök salmış yeni bir topluluk görebilir.

<a id="kontrol"></a>
## 8. Süreklilik ve uygulama kontrol listesi

- [ ] Yeni karakterde yedi aşamanın her biri bir görev üretir. Aynı karaktere tablonun altı satırı birden verilmez. Birden çok yakın adayı varsa mevcut öncelik korunur.
- [ ] Eski tek parçalı geçmişlerde yalnız bilinen bağlar kullanılır. Eksik bir geçmiş yüzünden oyuncuya hiç seçmediği bir suç, aile veya ölüm dayatılmaz.
- [ ] Bir seçim tamamlanınca yeri, sonucu, orada yaşayan kişilerin yeni durumu ve sonraki karşılığı birlikte kaydedilir. Tekrar izleme ve yükleme ikinci kez sonuç uygulamaz.
- [ ] Tetikler hem varışta hem daha önce ziyaret edilen yerde ipucu açıldığında çalışır. Kişisel görevler, ana görev veya tarih araştırmasının son ipucunu silemez.
- [ ] Önce sığınak sonra göç ve önce göç sonra sığınak sıraları denenir. İkinci sırada insanlar taşınma sahnesiyle yer değiştirir.
- [ ] Kapanan patikada hem seçili rota hem hareket eden piyon sınanır. Ana harita, yerleşim görseli ve ziyaret seçenekleri aynı durumu gösterir.
- [ ] Boş hücrede girilen isim, ırk ve sınıf okunur. Yedi yakının her biriyle kurtarma başarısı ve başarısızlığı denenir.
- [ ] Dört Mercek kararı, iki tutsak durumu ve en az üç ev durumu birlikte sınanır. Ev ayakta, halk göç etmiş ve aileden sağ kalan yok örneklerinde aynı replik tekrar etmez.
- [ ] Kapanmış her görev için “Dünyada ne kaldı?” ve “Daha sonra kim neyi farklı yaptı?” sorularının ikisine de bir cevap verilir. Yalnız ödül, günlük tiki veya geçici ekran efekti yeterli değildir.
