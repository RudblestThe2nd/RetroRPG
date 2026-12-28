using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// Defterdeki ejderha sayfası. Page, karşılaşmadan sonra yazılan satırdır.
public sealed record Dragon(string Id, string Name, string Title, string Page, string Picture);

// Bir odadaki söylenti. Ejderhanın yerini öğretir ya da Azrathor’un üç izinden biridir.
public sealed record Rumor(string Dragon, string Room, string Point, string Text);

// 1800 yılında dünyada altı ejderha kalmıştır. Beşiyle karşılaşılabilir. Azrathor hiç görünmez, yalnız izleri bulunur.
// Hiçbiri ana hikâye için gerekli değildir.
public static class Dragons
{
    public const string Art = "assets/final-production-v6/echoes/";
    private const string Boss = "characters/story-boss-sprites-v1/sprites/kharzeth/kharzeth-";
    public static readonly HexCoordinate PeakHex = new(28, -14), CraterHex = new(-10, -13), GroveHex = new(-39, 10);

    public static readonly Dragon[] All =
    [
        new("seralyth", "Seralyth", "İlk Anne", "Her akşam vadiyi dinliyor. Çocukların kaç kişi olduğunu benden iyi biliyor.", "seralyth"),
        new("vhorag", "Vhorag", "Dağların Altındaki Kral", "Dağı sırtında tutuyor, karşılığında defterlerin okunmasını istiyor. Benim defterimi de okudu.", "vhorag"),
        new("naerys", "Naerys", "Batık Kraliçe", "Yirmi yıldır aynı türküyü düzeltiyormuş. Sır tutmayı da biliyor.", "naerys"),
        new("kharzeth", "Kharzeth", "Külün Efendisi", "Tek ağızdan konuşan bir kalabalık. İçlerinden biri hâlâ çocuk.", "kharzeth"),
        new("elarion", "Elarion", "Son Tarihçi", "Ormanın başına geleni benden dinlemek istedi. Kendisi zaten biliyordu.", "elarion"),
        new("azrathor", "Azrathor", "Ölmeyi Reddeden", "Üç yerde izini gördüm, hiçbirinde kendisini. Altıncı hâlâ sayılıyor.", "gok")
    ];

    public static readonly Rumor[] Rumors =
    [
        new("seralyth", "05-10", "Korkuluk", "Akşam çentiklerinin hepsi dörtlü. Dört çocuk sesi duyulmadan çan çalınmıyormuş. En alta biri şunu kazımış: “Yukarıdaki de saydı.”"),
        new("vhorag", "06-18", "Anlaşma masası", "Masada iki imza var. Biri cüce bankasının mührü. Öteki imza değil, taşa bastırılmış bir tırnak ucu. Taş hâlâ ılık."),
        new("kharzeth", "05-06", "Cam ocağı", "Ocakta soğuyan camın içinde yüzler beliriyor. Ustalar bu camı satmıyor. “Kum kraterden geldi” diyorlar. “O kum konuşur.”"),
        new("azrathor", "08-11", "Kara tahta", "Silinmiş çizgilerin altında daha eskisi var. Altı ejderha adı yazılmış, altıncının üstü tebeşir kırılana kadar karalanmış."),
        new("azrathor", "05-07", "Lav nehri", "Akıntı çekilince siyah taşta bir çizgi ortaya çıkıyor. Yanan bir gökyüzü. Altında, bütün pencerelerinden aynı yüz bakan bir saray."),
        new("azrathor", "08-03", "Avlu kemeri", "Kemerin altındaki taşlar yumurta yuvası gibi oyulmuş. Kenarında tek cümle var: “Hiçbirini dışarıda bırakmayın.” Altında hiç ad yok.")
    ];

    public static Dragon Find(string id) => All.Single(x => x.Id == id);
    public static bool Met(StoryProgress story, string id) => story.HasFlag("dragon:met:" + id);
    public static int MetCount(StoryProgress story) => All.Count(x => Met(story, x.Id));
    public static bool Rumored(StoryProgress story, string id) => Rumors.Any(x => x.Dragon == id && Heard(story, x));
    public static bool Heard(StoryProgress story, Rumor rumor) => story.HasFlag($"dragon:rumor:{rumor.Dragon}:{rumor.Room}");
    public static int Traces(StoryProgress story) => Rumors.Count(x => x.Dragon == "azrathor" && Heard(story, x));

    // Azrathor’un izleri başka bir ejderhayı tanıyan oyuncuya bir şey söyler. Öncesinde o nokta sıradan bir taştır.
    public static Rumor? At(GameSession s, string room, string point) => !StoryDirector.UsesMainStory(s) ? null :
        Rumors.FirstOrDefault(x => x.Room == room && x.Point == point && (x.Dragon != "azrathor" || All.Any(d => d.Id != "azrathor" && Met(s.Story, d.Id))));

    // Söylenti ilk kez duyulduysa true döner. Üçüncü iz Azrathor’un sayfasını açar.
    public static bool Hear(GameSession s, Rumor rumor)
    {
        if (Heard(s.Story, rumor)) return false;
        s.Story.SetFlag($"dragon:rumor:{rumor.Dragon}:{rumor.Room}");
        if (Traces(s.Story) == 3) s.Story.SetFlag("dragon:met:azrathor");
        return true;
    }

    // Söylentisi duyulmuş ama görülmemiş ejderhanın gidilecek yeri. Bilinmiyorsa null.
    public static HexCoordinate? Lair(GameSession s, string id) => id switch
    {
        "seralyth" when Rumored(s.Story, id) => PeakHex,
        "kharzeth" when Rumored(s.Story, id) => CraterHex,
        "vhorag" when Rumored(s.Story, id) => SlateMines.Entrance,
        "elarion" when s.Story.Flags.ContainsKey(RootsQuest.Ending) => GroveHex,
        _ => null
    };

    private static FlagConsequence Meet(string id) => new("dragon:met:" + id);
    private static FlagConsequence Flag(string id, string value = "1") => new("dragon:" + id, value);
    private static bool Has(GameSession s, string id) => s.Story.HasFlag("dragon:" + id);
    private static StoryScene Picture(string name) => StoryScene.Image(Art + name + ".png");
    private static bool Kin(GameSession s) => s.Player.Race.Id == "dragonborn";
    private static bool Rested(GameSession s, string key) => !int.TryParse(s.Story.Flags.GetValueOrDefault("dragon:" + key), out int day) || s.Day > day;

    public static IReadOnlyList<StoryEvent> Events() => [.. Seralyth(), .. Vhorag(), .. Kharzeth(), .. Elarion()];

    // Kör ejderha oyuncuyu sesinden tanır ve vadideki çocukları sayar. Kayıp çocuk her yolda bulunur.
    private static IEnumerable<StoryEvent> Seralyth()
    {
        StoryChoice[] Ways(string listen) =>
        [
            new("listen", "Yanına otur, dinle", listen, [Meet("seralyth"), Flag("seralyth:count")]),
            new("leave", "Ses çıkarmadan in", "Üç adım attın. Arkandan alçak bir ses geldi: “Botunun sol teki su alıyor.”", [new Rest("seralyth:away")])
        ];
        yield return new DialogueStoryEvent("dragon-seralyth-kin", "Kör Zirve", Picture("seralyth"),
            ["Kar tepesi sandığın şey başını kaldırıyor. Göz kapakları kapalı. “Dur. Bir daha nefes al.” Yüzünü pullu eline yaklaştırıyor. “Kaelthar da böyle nefes alırdı.”"],
            Ways("“Size savaş için yaratıldığınızı söylediler, değil mi? O yavruyu ben kabuğunun içinde sakladım. Çıkınca ilk sözü ‘Anne’ oldu. Soru gibi söyledi.”"))
        { Trigger = StoryTrigger.Arrive(PeakHex), CanPostpone = true, OneShot = false, Requirement = s => Kin(s) && !Met(s.Story, "seralyth") && Rested(s, "seralyth:away"), Next = ["dragon-seralyth-count"] };
        yield return new DialogueStoryEvent("dragon-seralyth", "Kör Zirve", Picture("seralyth"),
            ["Kar tepesi sandığın şey başını kaldırıyor. Göz kapakları kapalı. “Kaç yaşındasın küçüğüm? Yok, söyleme. Sesinden bulurum.”"],
            Ways("Ben çoktan yetişkin oldum, dedin. Güldü. Zirvedeki kar aşağı kaydı. “Hepiniz öyle dersiniz. Otur. Vadi birazdan konuşmaya başlar.”"))
        { Trigger = StoryTrigger.Arrive(PeakHex), CanPostpone = true, OneShot = false, Requirement = s => !Kin(s) && !Met(s.Story, "seralyth") && Rested(s, "seralyth:away"), Next = ["dragon-seralyth-count"] };
        yield return new SkillCheckStoryEvent("dragon-seralyth-count", "Dört ses", Picture("seralyth"),
            ["“Aşağıdaki çocuklar uyumadan önce birbirine seslenir. Bir, iki, üç.” Kulağındaki pullar kıpırdıyor. “Her akşam dört olurlardı.”"],
            [
                new("ask", "Eksik olan nasıl güler?", "“Önce hıçkırır, sonra güler.” Rüzgâr dönünce o hıçkırığı sen de duydun. Kaya kovuğundaki kardan kalenin kapısı içeriden kapanmıştı.", [Flag("seralyth:child")]),
                new("tracks", "Kardaki izleri sür", "Küçük izler zirveye değil, bir kuzunun peşine gidiyormuş. İkisini aynı kovukta buldun. Kuzu daha sakindi.", [Flag("seralyth:child"), new CostConsequence(gold: 15)])
                    { Check = new StoryCheck(BackgroundStat.Wisdom, 13, BackgroundStat.Dexterity),
                      FailureText = "Tipi izleri sildi. Seralyth vadiye doğru alçak bir ses çıkardı. Bütün yamaç titredi, tek bir kovuk titremedi. Çocuk oradaydı.", Failure = [Flag("seralyth:child"), new CostConsequence(health: -3)] }
            ])
        { Requirement = s => Has(s, "seralyth:count") && !Has(s, "seralyth:child"), ResumeAt = PeakHex, Next = ["dragon-seralyth-four"] };
        yield return new DialogueStoryEvent("dragon-seralyth-four", "Dört ses", Picture("seralyth"),
            ["Gece indi. Vadiden sırayla geldi: bir, iki, üç. Uzun bir sessizlik. Sonra bir hıçkırık, sonra dördüncü ses. Seralyth başını kara bıraktı. “Şimdi uyuyabilirim.”"],
            [new("rest", "Yanında uyu", "Bütün gece üşümedin. Sabah avucunda, el kadar beyaz bir pul vardı.", [CostConsequence.FullHeal(), new ItemConsequence(() => new Armor(Scale, 60, 1, 1, EquipmentSlot.Back, ItemRarity.Epic))])])
        { Requirement = s => Has(s, "seralyth:child"), ResumeAt = PeakHex };
    }
    public const string Scale = "Seralyth’in Pulu";

    // Vhorag oyuncunun gerçek hesabını okur. Son soru kesesindeki altını sorar, doğru cevabın yeri her gün değişir.
    private static IEnumerable<StoryEvent> Vhorag()
    {
        var here = StoryTrigger.Search(SlateMines.Entrance);
        yield return new DialogueStoryEvent("dragon-vhorag", "Hesap günü", Picture("vhorag"),
            ["Sütun sandığın şey, tavanı tutan bir pençeymiş. “Otur, sayfan kısa. {hesap}”"],
            [
                new("deal", "Bu dağı neden tutuyorsun?", "“Banka her kış bana bütün defterleri yüksek sesle okur. Kim kime ne sözü vermiş, unutulmaz. Karşılığında tavan inmez. Faiz dedikleri, borcunu hatırlayan birinin olmasıdır.”", [Meet("vhorag"), Flag("vhorag:deal")]),
                new("count", "Hesabımda yanlış var", "“Yanlış mı?” Kaşının pulları kalktı. “O hâlde sen söyle.”", [Meet("vhorag"), Flag("vhorag:doubt")]),
                new("leave", "Hesabı kapatıp çık", "“Gidebilirsin. Yol da tavan da yerinde duruyor. Çıkarken kapıyı çekme, menteşesi borçla alındı.”", [new Rest("vhorag:away")])
            ])
        { Trigger = here, CanPostpone = true, OneShot = false, Requirement = s => Rumored(s.Story, "vhorag") && !Met(s.Story, "vhorag") && Rested(s, "vhorag:away"),
          Next = ["dragon-vhorag-purse-0", "dragon-vhorag-purse-1", "dragon-vhorag-purse-2"] };
        for (int turn = 0; turn < 3; turn++)
        {
            int day = turn;
            StoryChoice right = new("right", "{altin} altın", "“Kesesini bilen insan.” Bir kâğıt kopardı, altına tırnağını bastırdı. “Khardum’da bir çay bedava. Bunu herkese vermem.”", [Flag("vhorag:asked"), new CostConsequence(gold: 20)]),
                more = new("more", "{altin+} altın", "“Fazla söyledin. Umut da bir borç türüdür, ama ben onu yazmam.” Sayfanı çevirdi, yine de gülümsüyordu.", [Flag("vhorag:asked")]),
                less = new("less", "{altin-} altın", "“Eksik söyledin. Birileri seni kendinden bile para saklamaya alıştırmış.” Sayfanı dikkatle kapattı.", [Flag("vhorag:asked")]);
            StoryChoice[] order = day switch { 0 => [more, right, less], 1 => [right, less, more], _ => [less, more, right] };
            yield return new DialogueStoryEvent("dragon-vhorag-purse-" + day, "Tek soru", Picture("vhorag"),
                ["“Defterim yanılmaz ama insanlar kendi kesesini hep yanlış bilir. Bakmadan söyle. Şu an üstünde kaç altın var?”"], order)
            { ResumeAt = SlateMines.Entrance, Requirement = s => Has(s, "vhorag:doubt") && !Has(s, "vhorag:asked") && s.Day % 3 == day };
        }
    }

    // İsteğe bağlı savaş. Kule’deki son savaştan ağırdır, kaçılabilir, tekrar denenebilir.
    private static IEnumerable<StoryEvent> Kharzeth()
    {
        yield return new DialogueStoryEvent("dragon-kharzeth", "Sesli Krater", Picture("kharzeth"),
            ["Duman bir çocuk sesiyle konuşuyor. “Kapıyı aç. Burası çok sıcak.” Aynı ağız bu kez emir veriyor. “Geri çekilen vurulur.” Lav kabarıyor. Bu savaş Kule’dekinden ağır olur."],
            [
                new("back", "Geri dön", "Krater seni üç ayrı sesle uğurladı. Biri dua etti, biri sövdü. Üçüncüsü yalnız “Gitme” dedi.", [Meet("kharzeth"), new Rest("kharzeth:away")]),
                new("answer", "Çocuğa cevap ver", "“Adın ne?” dedin. Duman durdu. Uzun süre kimse konuşmadı. “Bilmiyorum” dedi en küçüğü. Ejderhanın pençesi bir an lavın içinde kaldı.", [Meet("kharzeth"), Flag("kharzeth:calm"), Flag("kharzeth:fight")]),
                new("fight", "Silahını çek", "Bütün sesler aynı anda sustu. Sonra hepsi aynı anda bağırdı.", [Meet("kharzeth"), Flag("kharzeth:fight")])
            ])
        { Trigger = StoryTrigger.Arrive(CraterHex), CanPostpone = true, OneShot = false, Requirement = s => !Has(s, "kharzeth:won") && !Has(s, "kharzeth:fight") && Rested(s, "kharzeth:away"), Next = ["dragon-kharzeth-battle"] };
        yield return new CombatStoryEvent("dragon-kharzeth-battle", "Kharzeth, Külün Efendisi", Ash,
            Boss + "idle-v1.png", Boss + "attack-v1.png", [Flag("kharzeth:won")])
        { ResumeAt = CraterHex, FleeAllowed = true, FleeClearsFlag = "dragon:kharzeth:fight", Requirement = s => Has(s, "kharzeth:fight") && !Has(s, "kharzeth:won"), Next = ["dragon-kharzeth-voices"] };
        yield return new DialogueStoryEvent("dragon-kharzeth-voices", "Kalanlar", Picture("kharzeth"),
            ["Beden çöküyor, sesler çökmüyor. Teker teker adlarını söyleyip dumandan ayrılıyorlar. Bir general, iki kardeş, bir aşçı. En son çocuk kalıyor. “Kapı açık mıymış?”"],
            [new("open", "“Hep açıktı.”", "Krater ilk kez rüzgâr gibi ses çıkarıyor. Yaylada biri bugünün tarihini cama yazacak.", [Flag("kharzeth:free"), new ReputationConsequence("Kül Yaylası", 15)])])
        { ResumeAt = CraterHex, Requirement = s => Has(s, "kharzeth:won") };
    }

    // İkinci Vaelor'dan ağırdır: canı ve zırhı biraz fazladır, üstelik burada Yol Taşı'nın ışığı yoktur. Çocuğa cevap veren daha az canla karşılaşır.
    public static EnemyNpc Ash(GameSession s) => new MainBossNpc("Kharzeth, Külün Efendisi", "boss.story.kharzeth", (Has(s, "kharzeth:calm") ? 22 : 28) + 5 * s.Player.Level, 13, new FighterClass(), 150, 2)
        { Weapon = new Weapon("ash-jaw", "Kül Çene", 0, 0, 10), Traits = EnemyTraits.Large | EnemyTraits.Armored };

    // Orman hangi yoldan kurtulduysa ya da kurtulmadıysa Elarion başka bir şey sorar. Sürgündeki imparatoru adıyla anmaz.
    private static IEnumerable<StoryEvent> Elarion()
    {
        StoryEvent Grove(string ending, string picture, string page, params StoryChoice[] choices) => new DialogueStoryEvent("dragon-elarion-" + ending, "Yüksek Koru", Picture(picture), [page], choices)
        { Trigger = StoryTrigger.Arrive(GroveHex), CanPostpone = true, Requirement = s => s.Story.Flags.GetValueOrDefault(RootsQuest.Ending) == ending && !Has(s, "elarion:told") };
        StoryChoice Tell(string id, string label, string text) => new(id, label, text, [Meet("elarion"), Flag("elarion:told", id)]);
        yield return Grove(RootsQuest.Burn, "elarion-sirt",
            "Sırtındaki yosunun yarısı kül rengi. “Bu orman daha önce de yandı. İlk kez kimin yaktığını biliyorum. Bana kaybolan tek bir şeyi anlat, onu ben tutarım.”",
            Tell("houses", "Oyma evleri anlat", "Kapıların boyunu, pencerelerin yönünü sordu. Akşama kadar sürdü. Sonunda gözünü kapattı. “Oldu. Artık yalnız senin hatan değil, benim de hatıram.”"),
            Tell("lullaby", "Beşik türküsünü söyle", "İkinci nefeste sesin takıldı. O devam etti. Meğer türküyü zaten biliyormuş. Yalnız senin de bildiğini duymak istemiş."),
            Tell("silent", "Anlatacak yüzüm yok", "“Bunu da yazarım” dedi. “Utanmayı bilenler azaldı. Bir öğrencim vardı, hâlâ tek bir akşama utanır. Şimdi çocuklara yıldız çizdiriyor.”"));
        yield return Grove(RootsQuest.Boats, "elarion",
            "“Kayıkları saydım. Ormanı bırakıp insanları aldın. Ağaçlar kırgın değil, yalnız akşamları kimse türkü söylemiyor.” Gözü iki kök arasındaki boş meydana kayıyor.",
            Tell("song", "Bir akşam türküsü söyle", "Sesin kötüydü. Kuşlar bile kaçmadı. Elarion’un sırtındaki eğreltiler ritim tuttu. “Yarın gelmesen de olur. Ben tekrarlarım.”"),
            Tell("news", "Karşı kıyıdan haber ver", "Kim evlenmiş, kimin çatısı akıyor, hepsini sordu. “Bir öğrencim de böyledir. Büyük haberleri dinlemez, hangi çocuğun dişi düşmüş onu sorar.”"));
        yield return Grove(RootsQuest.Forget, "elarion",
            "“Bugün ağaçlara günaydın dedim, cevap veren olmadı. Unuttular. Unutmamayı kabul eden bir ben kaldım.” Yosunlu başını yaklaştırıyor. “Sen de hatırlıyor musun?”",
            Tell("remember", "Hepsini hatırlıyorum", "“O hâlde iki kişiyiz.” Bir yaprağı avucuna düşürdü. “Bir öğrencim olsa üç olurduk. Her gün birine bir şey yazdırıyor. Kendi unutmaktan korktuğu için değil, tek başına hatırlamaktan yorulduğu için.”"),
            Tell("doubt", "Belki unutmak daha iyi", "Uzun süre düşündü. Bir ağaç kadar uzun. “Belki” dedi. “Ama bunu söylediğini ben hatırlayacağım.”"));
    }

    // Oyuncunun sayfası. Yalnız gerçekten yaşanmış şeyleri yazar.
    public static string Ledger(GameSession s)
    {
        var lines = new List<string> { $"{s.Day} gündür yoldasın." };
        var open = s.Justice.Cases.Where(x => !x.Innocent && x.Fine > 0 && x.Stage == CrimeStage.Named).ToArray();
        int fights = s.Flags.Keys.Count(x => x.StartsWith("cleared:", StringComparison.Ordinal));
        if (open.Length > 0) lines.Add($"Ödenmemiş {open.Sum(x => x.Fine)} altın cezan var. Kaçmak faizi durdurmaz.");
        else if (s.Justice.Cases.Any(x => !x.Innocent)) lines.Add("Kapanmış bir suçun var. Kapanmış yazıyorum, silinmiş değil.");
        else if (fights > 0) lines.Add($"{fights} ayrı yerde silah çekmişsin. Karşı tarafların defteri burada kapanıyor.");
        else lines.Add("Üstünde ne suç var ne kan. Şüpheli bir sayfa.");
        return string.Join(" ", lines);
    }

    // Ejderha bugün aynı kişiyi bir daha rahatsız etmez. Ertesi gün yeniden konuşulur.
    private sealed class Rest(string key) : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.SetFlag("dragon:" + key, s.Day.ToString());
    }
}
