using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using static RetroRpg.Core.World.CompanionScenes;

namespace RetroRpg.Core.World;

// Yoldaşların kişisel görevleri. Sahibi giderse görev eşyası oyuncuda kalır ve aynı yerde yalnız da bitirilir.
public static class CompanionQuests
{
    public const string Roll = "companion-roll", Bottle = "companion-bottle";
    // Yoklama’nın sonları.
    public const string Law = "law", Mercy = "mercy", Order = "order", Lost = "lost";
    // Aynı Renk İki Şişe’nin sonları.
    public const string School = "school", Road = "road", Unsaid = "unsaid", Grief = "grief";
    // Sahibi olmadan bitirilen iki görevin ortak sonu.
    public const string Alone = "alone";
    private const string Rooms = "assets/final-production-v6/rooms/", Faces = "characters/face-variants-v1/";

    public static string RollEnd(GameSession s) => s.Companions.Note("roll:end");
    public static string BottleEnd(GameSession s) => s.Companions.Note("bottle:end");
    private static bool At(GameSession s, string quest, string step) => s.Story.IsActive(quest) && s.Story.Quest(quest).ActiveObjective?.Id == step;
    private static QuestConsequence Done(string quest, string step) => new(quest, QuestChange.CompleteObjective, step);
    private static QuestConsequence Close(string quest, string note) => new(quest, QuestChange.Complete, note: note);

    public static Quest[] Quests() =>
    [
        new SideQuest(Roll, "Yoklama",
            "Edda’nın defterinde kaybolan dokuz askerin adı yazıyor. Kışla böyle bir devriyenin hiç olmadığını söylüyor. Edda askerlerine ne olduğunu öğrenmek istiyor.",
            new QuestObjective("ledger", "Maaş defteri", "Kızılburç’a git. Kışlanın maaş defterinde kayıp dokuz askerin kaydını ara.", StoryCatalog.Redburg),
            new QuestObjective("dunn", "Rıhtımdaki imza", "Altın Liman’a git. Dunn, devriye kaybolduktan sonra maaşını orada almış. Onu rıhtımda bul.", WorldLocationCatalog.GoldPort)),
        new SideQuest(Bottle, "Aynı Renk İki Şişe",
            "Yurien 1462 kışında hasta bir çocuğun başındaydı. İki şişeden hangisinin ilaç olduğunu bilemedi, birini alıp kaçtı. Şimdi o eve dönmek istiyor.",
            new QuestObjective("reeds", "Sazlık’taki ev", "Sazlık Köyü’ne git. Yurien’in yıllar önce kaçtığı evi bul.", WorldLocationCatalog.DeltaVillage))
    ];

    public static StoryEvent[] Events() => [Ledger(), LedgerAlone(), Quay(), Chase(), Dunn(), Silence(), DunnAlone(), Bridge(), Reeds(), Cork(), Grieving(), ReedsAlone()];

    // ---------------------------------------------------------------- Edda · Yoklama

    private static readonly string LedgerPicture = Rooms + "08/karakol-bg.png";
    private const string LedgerFound = "Dokuz askerin de satırı var ama adları silinmiş. Sekizi maaşını hiç almamış. Dokuzuncusu ise devriye kaybolduktan üç gün sonra Altın Liman rıhtımında almış. İmzası okunuyor: “Dunn.” D harfini ters yazmış.";

    private static CompanionScene Ledger() => new("companion-roll-ledger", "Yoklama", LedgerPicture,
        [
            "Kışlanın maaş odasındasınız. Edda kapıda duruyor, içeri girmiyor.\nEdda|Yirmi yedi yıl bu kapıdan selam vererek geçtim. Şimdi izin istemem gerekiyor.",
            "Kâtip maaş defterini açıyor. Dokuz satır var ama adların yerinde yalnız soluk lekeler kalmış. Buna kâtip de şaşırıyor.",
            "Edda|Bu satırları ben yazdım. Altlarını hep cetvelle çizerim, başka kimse çizmez. Bak, çizgiler duruyor. Demek o devriye gerçekten vardı."
        ],
        new StoryChoice("read", "Defteri ışığa tut, lekelerin altını okumaya çalış", LedgerFound, [Done(Roll, "ledger"), Trust(Edda, 5, "ledger")])
        {
            Check = new StoryCheck(BackgroundStat.Intelligence, 11),
            FailureText = LedgerFound + " Bunu bulman iki saat sürdü. Kâtip de omzunun üstünden okudu ve limana giden ulağa bir şey fısıldadı.",
            Failure = [Done(Roll, "ledger"), Mark("roll:warned"), Do(x => x.Spend(2), "2 saat geçti"), Trust(Edda, 5, "ledger")]
        },
        Say("edda", "Defteri Edda’ya uzat", "Edda sonunda içeri girdi. Kâtip ses çıkarmadı. " + LedgerFound + " “Dunn D harfini hep ters yazar,” dedi Edda. Sonra şaşırdı. “Bunu hatırladım!”", Done(Roll, "ledger"), Trust(Edda, 8, "ledger")))
    {
        Trigger = StoryTrigger.Arrive(StoryCatalog.Redburg), CanPostpone = true,
        Requirement = s => At(s, Roll, "ledger") && With(s, Edda)
    };

    // Edda gittiyse defterini sen açtırırsın. İpucu kimseyle birlikte kaybolmaz.
    private static CompanionScene LedgerAlone() => new("companion-roll-ledger-alone", "Yoklama", LedgerPicture,
        ["Edda’nın yoklama defterini kışlanın maaş defterinin yanına koyuyorsun. İki defterde de satırların altı aynı cetvelle çizilmiş. Edda haklıymış, o devriye gerçekten varmış."],
        Say("read", "Dokuz satırı tek tek karşılaştır", LedgerFound, Done(Roll, "ledger")))
    {
        Trigger = StoryTrigger.Arrive(StoryCatalog.Redburg), CanPostpone = true,
        Requirement = s => At(s, Roll, "ledger") && !Around(s, Edda) && s.Companions.Keepsake(CompanionCatalog.Find(Edda)) is not null
    };

    private static readonly string Pier = Rooms + "06/quay.png", DunnFace = Faces + "human/portraits/male/human-male-face-08-v1.png";

    private static bool AtPier(GameSession s) => At(s, Roll, "dunn") && With(s, Edda);
    private static bool PierIs(GameSession s, string how) => s.Companions.Note("roll:pier") == how;

    // Dunn korkarsa kaçar. Edda’nın her sabah okuduğu yoklama onu yerinde durdurur.
    private static CompanionScene Quay() => new("companion-roll-quay", "Rıhtımdaki imza", Pier,
        [
            "Rıhtım kalabalık. Üç genç gelen balyaları deftere yazıyor, üçü de kızıl saçlı. En sondaki, harflerden birini ters yazıyor.",
            "Edda kolunu tutuyor.\nEdda|Sondaki Dunn olabilir ama emin değilim, yüzünü hatırlamıyorum. Ona ne diyeceğimi de bilmiyorum. Sen bir yol bul.",
            "{dunn-haber}"
        ],
        Say("shout", "“Dunn!” diye bağır", "Üçü birden döndü. En sondaki genç sizi görünce elindekini bıraktı ve kaçmaya başladı.", Mark("roll:pier", "run")),
        new StoryChoice("grab", "Arkasından sessizce yaklaş, kolunu tut", "Kolunu tuttun. Titriyordu ama kaçmaya çalışmadı. “Kaçmaktan yoruldum,” dedi.", [Mark("roll:pier", "caught")])
        {
            Check = new StoryCheck(BackgroundStat.Dexterity, 12, Bonus: s => s.Companions.Has("roll:warned") ? -3 : 0),
            FailureText = "Ayağının altında bir tahta gıcırdadı. Genç döndü, önce seni, sonra Edda’yı gördü. Kaçmaya başladı.", Failure = [Mark("roll:pier", "run")]
        },
        Say("call", "Edda’dan sabah yoklamasını okumasını iste", "“Beck. Corwin. Dunn,” diye okudu Edda. En sondaki genç hiç düşünmeden “Burada!” dedi. Sonra ne yaptığını anladı, kalemi elinden düştü.", Mark("roll:pier", "called"), Trust(Edda, 6, "quay")))
    {
        Trigger = StoryTrigger.Arrive(WorldLocationCatalog.GoldPort), CanPostpone = true,
        Requirement = s => AtPier(s) && s.Companions.Note("roll:pier") == "", Next = ["companion-roll-chase", "companion-roll-dunn"]
    };

    private static CompanionScene Chase() => new("companion-roll-chase", "Kalkan gemi", Pier,
        ["Bir gemi rıhtımdan ayrılıyor. Dunn gemiye atlayıp kaçmak için koşuyor. Gemiyle rıhtımın arası gittikçe açılıyor."],
        new StoryChoice("tackle", "Koşup onu yakala, yere düşür", "Onu yakaladın, birlikte balyaların arasına yuvarlandınız. Gemi gitti. Dunn yerden kalkmadı, yüzünü elleriyle kapattı.", [Mark("roll:pier", "caught")])
        {
            Check = new StoryCheck(BackgroundStat.Dexterity, 13, BackgroundStat.Strength),
            FailureText = "Yetişemedin. Dunn gemiye atladı ama tutunamadı. Gemiyle rıhtımın arasına düştü.", Failure = [Mark("roll:pier", "dead")]
        },
        Say("stop", "“Dur, atlama!” diye bağır", "Tam atlarken sesini duyup döndü, adımı kısa kaldı. Gemiyle rıhtımın arasına düştü.", Mark("roll:pier", "dead")))
    {
        ResumeAt = WorldLocationCatalog.GoldPort, Requirement = s => AtPier(s) && PierIs(s, "run"), Next = ["companion-roll-dunn", "companion-roll-silence"]
    };

    private static CompanionScene Silence() => new("companion-roll-silence", "Dokuzuncu ad", Pier,
        [
            "Dunn’ı sudan iki hamal çıkardı. Edda yanına diz çöktü, uzun süre nabzını aradı. Dunn ölmüştü.",
            "Edda|Demek yüzü böyleymiş.\nDefterini açtı, Dunn’ın adının yanına bir çizgi çekti. İlk kez cetvel kullanmadı.",
            "Edda|Öteki sekiz askerimin yüzünü bir tek o hatırlıyordu. Artık onları bana anlatacak kimse kalmadı."
        ],
        Say("carry", "Karısına haberi birlikte götürün", "Kapıyı kucağında kızıl saçlı bir bebekle genç bir kadın açtı. Edda miğferini çıkardı, Dunn’ın adını söyledi, gerisini söyleyemedi. Kadın yine de anladı.",
            Mark("roll:end", Lost), Close(Roll, "Dunn kaçarken gemiyle rıhtımın arasına düşüp öldü. Kayıp sekiz askerin yüzünü hatırlayan kimse kalmadı."), Trust(Edda, -15, "roll")))
    {
        ResumeAt = WorldLocationCatalog.GoldPort, Requirement = s => AtPier(s) && PierIs(s, "dead")
    };

    private static CompanionScene Dunn() => new("companion-roll-dunn", "Dunn’ın anlattıkları", Pier,
        [
            "Kızıl saçlı genç, Edda’nın karşısında asker gibi dimdik duruyor.\nDunn|Çavuşum.",
            "Edda|Adını söyle.\nDunn|Dunn, çavuşum. Beni tanımadınız mı?\nEdda|Yüzünü hatırlamıyorum. Seni imzandan bulduk. D harfini ters yazıyorsun.",
            "Dunn|O gece karım doğum yapıyordu. Beck bana, “Git, sabah yoklamada senin yerine ben cevap veririm,” dedi. Gizlice eve gittim. Sabah yol da yoktu, arkadaşlarım da.",
            "Dunn|Hepsini hatırlıyorum. Merek soğuk çorba içmezdi. Sella uykusunda sayı sayardı. Holloway sizin sesinizi taklit ederdi, çok da iyi yapardı.",
            "Edda|Görev yerini bırakmanın cezası iki yıl hapis.\nKalemi elinde ama bir şey yazmıyor.\nEdda|Kışlada anlatırsa o devriyenin var olduğu kabul edilir, sekiz aile maaşını alır. Anlatmazsa evine döner ama o aileler aç kalır. Ne yapalım?"
        ],
        Say("law", "Kışlada anlatsın, sekiz aile maaşını alsın", "Dunn kışlada her şeyi anlattı ve iki yıl hapis cezası aldı. Aynı gün sekiz aileye maaşları gitti, silinen adlar yeniden yazıldı. Edda her sabah Dunn’a sıcak çorba götürüyor.",
            Mark("roll:end", Law), Close(Roll, "Kayıp askerlerin adları yeniden deftere yazıldı, aileleri maaşlarını aldı. Dunn iki yıl hapis yatacak."), Trust(Edda, 8, "roll")),
        Say("mercy", "Bırak, evine dönsün. Önce arkadaşlarını sana anlatsın", "Dunn sabaha kadar arkadaşlarını anlattı, Edda hepsini deftere yazdı. Sonra Dunn karısının yanına döndü. Kışla o devriyeyi hâlâ kabul etmiyor. Sekiz aile o kış da maaş alamadı.",
            Mark("roll:end", Mercy), Close(Roll, "Dunn evine döndü. Edda kayıp askerlerini artık hatırlıyor ama sekiz aile hâlâ maaş alamıyor."), Trust(Edda, 10, "roll")),
        Say("order", "Edda, “Ona ben izin verdim,” diyebilirsin", "Edda eski tarihli bir izin kâğıdı yazıp imzaladı. Dunn ceza almadı, sekiz aile de maaşını aldı. Suçu üstlendiği için kışla Edda’nın çavuşluğunu aldı. “Yirmi yedi yılda söylediğim ilk yalan,” dedi.",
            Mark("roll:end", Order), Close(Roll, "Edda suçu üstlendi ve çavuşluğunu kaybetti. Dunn özgür kaldı, sekiz aile maaşını aldı."), Trust(Edda, 14, "roll")) with
        { Requirement = s => s.Companions.Find(Edda).Trust >= 55, RequirementText = "Edda sana güvenmeli (55)" })
    {
        ResumeAt = WorldLocationCatalog.GoldPort, CanPostpone = true, Face = DunnFace,
        Requirement = s => AtPier(s) && (PierIs(s, "caught") || PierIs(s, "called"))
    };

    private static CompanionScene DunnAlone() => new("companion-roll-dunn-alone", "Rıhtımdaki imza", Pier,
        [
            "Kızıl saçlı bir genç balyaları sayıyor. Elindeki yoklama defterini görünce donup kalıyor.\nDunn|O defter çavuşum Edda’nın. Onu kimseye vermezdi. Edda nerede?",
            "{dunn-soru}"
        ],
        Say("read", "Defterdeki dokuz adı ona oku", "Her adın ardından o arkadaşını anlattı. Kendi adını duyunca “Burada,” dedi. Defteri ona bıraktın. Kışlaya gidip silinen kayıtları düzelttirecek.",
            Mark("roll:end", Alone), Do(x => x.TakeKeepsake(CompanionCatalog.Find(Edda)), "−Yoklama Defteri"), Close(Roll, "Yoklama defteri artık Dunn’da. Silinen kayıtları o düzelttirecek.")))
    {
        Trigger = StoryTrigger.Arrive(WorldLocationCatalog.GoldPort), CanPostpone = true, Face = DunnFace,
        Requirement = s => At(s, Roll, "dunn") && !Around(s, Edda) && s.Companions.Keepsake(CompanionCatalog.Find(Edda)) is not null
    };

    // Köprüdeki silinmiş devriye kendi yolunu bekler. Edda yüzleri öğrendiyse yoklamayı bu kez onlara okur.
    private static CompanionScene Bridge() => new("companion-roll-bridge", "Burada", "assets/final-production-v6/story/cinematics/main-story/pixel/gate.png",
        [
            "Edda köprünün öteki ucunda duruyor. Sisin içine yürüyen askerlere bakıyor ve onları tanıyor. Defterini açıyor ama bu kez bakmadan okuyor.",
            "Edda|Merek, soğuk çorba içmezdi. Sella, uykusunda sayı sayardı. Holloway, sesimi benden iyi taklit ederdi.",
            "Sisin içinden sekiz ses teker teker cevap veriyor.\nSisin içinden|Burada."
        ],
        Say("wait", "Yanında dur", "Sekizinci sesten sonra defterini kapattı. “Tamam,” dedi. “Hepsi burada.” Hem ağlıyor hem gülümsüyordu.", Trust(Edda, 6, "bridge")))
    {
        Requirement = s => s.Story.HasCompleted("erased-patrol") && s.Story.Quest(StoryCatalog.PatrolQuest).Status == QuestStatus.Completed &&
            With(s, Edda) && RollEnd(s) is Law or Mercy or Order
    };

    // ---------------------------------------------------------------- Yurien · Aynı Renk İki Şişe

    private static readonly string Hut = Rooms + "06/fen-bg.png", IlyraFace = Faces + "elf/portraits/female/elf-female-face-11-v1.png";

    private static bool AtHut(GameSession s) => At(s, Bottle, "reeds") && With(s, Yurien);
    private static bool Dose(GameSession s, string how) => s.Companions.Note("bottle:dose") == how;

    // Ustanın yazısı mantarın altında. Bakmadan içirilen şişe iki katı doz verir.
    private static CompanionScene Reeds() => new("companion-bottle-reeds", "Kilitlenmeyen kapı", Rooms + "06/bottles.png",
        [
            "Kapı aralık. Yurien çalmak için elini kaldırıyor, vazgeçiyor, sonra bir daha kaldırıyor. İçeriden bir ses geliyor.\nİçeriden|Kapı açık. Üç yüz otuz sekiz yıldır kilitlemiyorum.",
            "Gümüş örgülü bir elf, yatakta yatan genç bir adamın alnını siliyor.\nIlyra|Bir gün dönersin diye kapıyı hiç kilitlemedim.",
            "Yurien|Sen o hasta çocuksun. Yaşıyorsun!\nIlyra|O sabah ateşim kendiliğinden düştü. Uyandığımda başucumda bir şişe vardı, sen yoktun. O şişeyi hiç açmadım.",
            "Ilyra|Bu da oğlum Soren. Onda da aynı hastalık var, üç gecedir ateşi düşmüyor. Şişen hâlâ bende. Ama ilaç mı, zehir mi bilmediğim için ona içiremedim.",
            "Yurien kendi şişesini çıkarıp ötekinin yanına koyuyor. İkisi de aynı renkte.\nYurien|Ustam, “Hangisi ne, sabah yazarım,” demişti. O gece öldürüldü.",
            "Ilyra|Ustan o gece bana, “Kâğıt kaybolur, ben hep kapağın altına yazarım,” demişti. Çocuktum, hangi kapak olduğunu anlamadım."
        ],
        Say("mine", "Soren’e Yurien’in şişesini içir", "Yurien’in elleri titriyordu, şişeyi sen tuttun. Soren hepsini içti. Gece yarısı ateşi düştü. Ama sonra vücudu soğumaya devam etti.", Mark("bottle:dose", "wrong")),
        Say("hers", "Soren’e Ilyra’nın şişesini içir", "Ilyra oğlunun başını kaldırdı, Soren hepsini içti. Gece yarısı ateşi düştü. Ama sonra vücudu soğumaya devam etti.", Mark("bottle:dose", "wrong")),
        Say("cork", "Önce iki şişenin mantarını çıkar, altına bak", "İki mantarın altında da ustanın küçük yazısı var. Yurien’inkinde “Yarısı akşam,” Ilyra’nınkinde “Yarısı sabah,” yazıyor. Demek zehir yokmuş, ikisi de aynı ilaçmış.", Mark("bottle:dose", "right")))
    {
        Trigger = StoryTrigger.Arrive(WorldLocationCatalog.DeltaVillage), CanPostpone = true, Face = IlyraFace,
        Requirement = s => AtHut(s) && s.Companions.Note("bottle:dose") == "", Next = ["companion-bottle-cork", "companion-bottle-grief"]
    };

    private static CompanionScene Grieving() => new("companion-bottle-grief", "Kilitlenen kapı", Hut,
        [
            "Sabah Soren uyanmadı. Yurien yatağın yanında oturuyor, hiç kıpırdamıyor.",
            "Ilyra boş şişeyi eline aldı, mantarın altındaki yazıyı o zaman gördü.\nIlyra|“Yarısı,” yazıyor. Yalnız yarısını içirmemiz gerekiyormuş.",
            "Yurien|Bu şişeyi üç yüz otuz sekiz yıl yanımda taşıdım. Bir kez bile açıp mantarın altına bakmadım. Baksaydım Soren yaşardı."
        ],
        Say("leave", "Yurien’i dışarı çıkar", "Ilyra bir şey demedi. Siz çıkınca arkanızdan kapıyı kilitledi. Üç yüz otuz sekiz yıldır ilk kez.",
            Mark("bottle:end", Grief), Close(Bottle, "Mantarın altındaki yazıya bakmadan ilacın hepsini içirdin. Ilyra’nın oğlu Soren öldü."), Trust(Yurien, -15, "bottle")))
    {
        ResumeAt = WorldLocationCatalog.DeltaVillage, Face = IlyraFace, Requirement = s => AtHut(s) && Dose(s, "wrong")
    };

    private static CompanionScene Cork() => new("companion-bottle-cork", "Mantarın altındaki yazı", Hut,
        [
            "Soren’e akşam bir şişenin yarısını, sabah öteki şişenin yarısını içirdiniz. Öğleye doğru uyandı ve çorba istedi.",
            "Yurien hem gülüyor hem ağlıyor.\nIlyra|Demek boşuna korkmuşuz. İkisi de ilaçmış.\nYurien|Ustam yazmış. Ben kapağını açmaya korktuğum için üç yüz otuz sekiz yıl kaçmışım.",
            "Ilyra|Köyümüzde hâlâ hekim yok. Çocuklara hangi otun neye iyi geldiğini öğretecek kimse de yok.\nYurien sana bakıyor. Yardım etmek istiyor ama nasıl yapacağını bilmiyor."
        ],
        Say("school", "Burada bir okul kur. Yolculuk bitince dönüp öğretirsin", "Ilyra köşedeki eski masayı gösterdi. “Önce ayağını düzelt, sonra burada ders verirsin,” dedi. Yurien o gün ilk dersi yazdı: “Önce kapağın altına bakın.”",
            Mark("bottle:end", School), Close(Bottle, "Yurien Sazlık’ta çocuklara hekimlik öğretecek. İlk dersini yazdı."), Trust(Yurien, 10, "bottle")),
        Say("road", "Bildiklerini yolda yaz, her handa bir sayfa bırak", "“Hancılar okumaz ki,” dedi. “Şişelerin boynuna bağlarsın,” dedin. Çok sevindi. O akşamdan beri kaldığı her handa bir ilaç tarifi bırakıyor.",
            Mark("bottle:end", Road), Close(Bottle, "Yurien bildiklerini yazıyor, kaldığı her handa bir ilaç tarifi bırakıyor."), Trust(Yurien, 10, "bottle")),
        Say("leave", "Geç kaldık, gitmemiz gerek", "Yurien kalktı. Ilyra’dan özür dilemek istedi ama söyleyemedi. Siz çıkınca Ilyra kapıyı kilitledi. Artık onu beklemiyor.",
            Mark("bottle:end", Unsaid), Close(Bottle, "Soren iyileşti. Ama Yurien, Ilyra’dan özür dileyemeden ayrıldı."), Trust(Yurien, -12, "bottle")))
    {
        ResumeAt = WorldLocationCatalog.DeltaVillage, CanPostpone = true, Face = IlyraFace,
        Requirement = s => AtHut(s) && Dose(s, "right")
    };

    private static CompanionScene ReedsAlone() => new("companion-bottle-reeds-alone", "Kilitlenmeyen kapı", Hut,
        [
            "Kapı aralık. İçeride gümüş örgülü bir elf ağ onarıyor. Elindeki şişeyi görünce işini bırakıyor.\nIlyra|O şişenin eşi bende. Onu taşıyan hekim nerede?",
            "{ilyra-soru}"
        ],
        Say("open", "İki şişenin mantarını birlikte açın", "İki mantarın altında da aynı el yazısı vardı: “Yarısı akşam.” “Yarısı sabah.” İkisi de aynı ilaçmış. Ilyra şişeleri yan yana pencereye koydu. O akşam kapısını ilk kez kilitledi.",
            Mark("bottle:end", Alone), Do(x => x.TakeKeepsake(CompanionCatalog.Find(Yurien)), "−Etiketsiz Şişe"), Close(Bottle, "İki şişede de aynı ilaç varmış. Artık Ilyra’nın penceresinde yan yana duruyorlar.")))
    {
        Trigger = StoryTrigger.Arrive(WorldLocationCatalog.DeltaVillage), CanPostpone = true, Face = IlyraFace,
        Requirement = s => At(s, Bottle, "reeds") && !Around(s, Yurien) && s.Companions.Keepsake(CompanionCatalog.Find(Yurien)) is not null
    };
}
