using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// YG-06. Bir kapı, iki tapu. İki tapu da kendi döneminde geçerlidir. Hükmün altına tek bir gerekçe yazılır.
// Gerekçe hükmü taşımıyorsa kaybeden inanmaz ve ev o gece yanar.
public static class FathersHouse
{
    public const string Key = "side-fathers-house", Ending = "house:end";
    public const string Stay = "stay", Return = "return", Both = "both", Burnt = "burnt";
    public const int Half = 15;
    private static readonly HexCoordinate Kharad = SlateMines.Entrance;
    private static readonly StoryScene Door = StoryScene.Image("assets/final-production-v6/rooms/06/boy-bg.png");

    public static Quest Quest() => new SideQuest(Key, "Babamın Evi",
        "Kharad’daki bir ev için iki kişi tapu gösteriyor. Zhara’nın ailesi on kuşaktır orada yaşıyor, Ithriel ise çocukluğunu o evde geçirmiş. Klan salonu iki tapuyu da doğru bulmuş.",
        new QuestObjective("look", "Kapıdaki çizgiler", "Arduvaz Ocakları’nda MEKÂNLAR’dan iki ailenin evine gir. Kapıyı, elf oymasını ve bahçe yolunu incele.", Kharad),
        new QuestObjective("decide", "Bir kapı, iki aile", "Arduvaz Ocakları’nda ÇEVREYİ ARA. Zhara ile Ithriel’i dinle, hükmünü ve gerekçesini söyle.", Kharad));

    public static bool Has(GameSession s, string id) => s.Story.HasFlag("house:" + id);
    public static string Result(GameSession s) => s.Story.Flags.GetValueOrDefault(Ending, "");
    private static string Verdict(GameSession s) => s.Story.Flags.GetValueOrDefault("house:verdict", "");
    private static bool At(GameSession s, string step) => s.Story.IsActive(Key) && s.Story.Quest(Key).ActiveObjective?.Id == step;
    private static bool Deciding(GameSession s) => At(s, "decide") && Result(s) == "";
    private static FlagConsequence Flag(string id, string value = "1") => new("house:" + id, value);
    // Kaybeden taraf ücretin yarısını ödemez.
    private static int Pay(GameSession s) => Result(s) == Both ? 2 * Half : Half;
    // Her hükmün dayanabileceği tek iz: mezarların bakımı, oymadaki ad, aynı pervazdaki iki ailenin çizgileri.
    public static string Ground(string verdict) => verdict switch { Stay => "garden", Return => "carving", _ => "marks" };

    public static StoryEvent[] Events() =>
    [
        Meeting("house-door-known", s => Echoes.Heard(s.Story, 4),
            "Bu kapıyı tanıyorsun. Anahtarını ilk çeviren kadının soyundan Zhara Taşeşik eşikte duruyor. Karşısında dört yüz yaşında bir elf, Ithriel. Parmağını en alttaki boy çizgisine koymuş. “Bu benim.”"),
        Meeting("house-door", s => !Echoes.Heard(s.Story, 4),
            "Bir kapının önünde iki kişi birbirine tapu gösteriyor. Zhara Taşeşik’in ailesi on kuşaktır burada. Karşısında dört yüz yaşında bir elf, Ithriel. Parmağını en alttaki boy çizgisine koymuş. “Bu benim.”"),
        new DialogueStoryEvent("house-verdict", "Babamın Evi", Door,
            ["İki tapu yan yana duruyor. Biri babadan kalma, öteki 1468’de klanların verdiği tahsis. {sinir} Ev kimin?"],
            [new("stay", "Zhara’nın ailesi kalsın", "", [Flag("verdict", Stay)]),
             new("return", "Ev Ithriel’e dönsün", "", [Flag("verdict", Return)]),
             new("both", "Evi ikiye böl, avlu ortak kalsın", "", [Flag("verdict", Both)])
                { Requirement = s => Has(s, "ask:zhara") && Has(s, "ask:ithriel"), Hidden = true },
             new("talk", "Biraz daha konuşayım", "", [new ClearFlag("house:ready")])])
        { Trigger = StoryTrigger.Search(Kharad), CanPostpone = true, OneShot = false, ResumeAt = Kharad, Requirement = s => Deciding(s) && Has(s, "ready") && Verdict(s) == "", Next = ["house-reason", "house-talk"] },
        new DialogueStoryEvent("house-reason", "Hükmün altındaki satır", Door,
            ["{househukum} Kâtip kalemini kaldırdı. “Tek gerekçe yazarım. Kaybeden okuyunca inanırsa evine gider. İnanmazsa gece geri gelir.”"],
            [new("marks", "Pervazdaki on bir boy çizgisi", "{housekarar}", [new Rule("marks")]),
             new("carving", "Oymanın içine saklanan ad", "{housekarar}", [new Rule("carving")]),
             new("garden", "Bahçedeki iki mezarın çiçekleri", "{housekarar}", [new Rule("garden")]),
             new("back", "Hükmü geri al", "", [new ClearFlag("house:verdict")])])
        { OneShot = false, ResumeAt = Kharad, Requirement = s => Deciding(s) && Verdict(s) != "", Next = ["house-fire", "house-pay", "house-verdict"] },
        new DialogueStoryEvent("house-talk", "Eşikte", Door,
            ["Zhara ocağın yanında, Ithriel bahçe taşlarının başında. İkisi de sana ötekinin ne dediğini soruyor, gidip kendisi sormuyor."],
            [Ask("zhara", "Zhara’yla konuş", "“İlk giren ninemiz bahçedeki elf mezarını bulmuş. Sahibi gelene kadar bizim demiş. On kuşaktır iki mezara da aynı gün çiçek koyarız. Şimdi sahibi geldi. Utanmıyorum ama uyuyamıyorum da.”"),
             Ask("ithriel", "Ithriel’le konuş", "“Oymayı babam yaptı, adımı içine sakladı. Kapı benim için kesildi. Yine de evi istemiyordum aslında. Ölçüldüğüm yere bir kere daha yaslanacaktım. Kapıyı açan çocuk ‘Sen de mi ölçülüyorsun?’ dedi.”"),
             new("go", "Hükmünü söyle", "", [Flag("ready")])])
        { Trigger = StoryTrigger.Search(Kharad), CanPostpone = true, OneShot = false, ResumeAt = Kharad, Requirement = s => Deciding(s) && !Has(s, "ready"), Next = ["house-verdict", "house-talk"] },

        new DialogueStoryEvent("house-pay", "Hakem ücreti", Door,
            ["{housesonuc}"],
            [new("pay", "Ücretini al · {housepara} altın", "Kâtip makbuz kesti. Hüküm yerine “ölçü” yazmış, düzeltmedi.", [new Wage(), new Settle(true)]),
             new("share", "Ücretini bahçedeki taşlara bırak", "Para iki mezarın arasına yeni bir taş yol oldu. Zhara ocağın yanındaki sediri gösterdi. “Yolun düşerse kapı açık. Kilidi zaten bozuk.”", [Flag("bed"), new Settle(false)])])
        { Trigger = StoryTrigger.Search(Kharad), CanPostpone = true, ResumeAt = Kharad, Requirement = s => At(s, "decide") && Result(s) is Stay or Return or Both },
        new DialogueStoryEvent("house-fire", "Kapıya asılan hüküm", StoryScene.Image("assets/final-production-v6/rooms/06/house-fire.png"),
            ["Hükmü kapıya astılar. İki kere okundu, kimse inanmadı. Gece bir taraf kapıyı sökmeye, öteki pervazı kurtarmaya geldi. Fener karanlıkta devrildi."],
            [new("look", "Küllerin başında dur", "Zhara iki mezara da çiçek koydu. Sonra üçüncü bir taş için yer ölçtü.", [new ShowLoss()])])
        {
            Details = ["Ev sabaha kadar yandı. Ithriel boy çizgilerinin olduğu pervazı dışarı uzattı, Zhara’nın oğlu tuttu. Çatı ondan sonra çöktü. Ithriel içerideydi.",
                "Pervaz sağlam. Üstünde on bir çizgi var. Altında artık kapı yok."],
            ResumeAt = Kharad, Requirement = s => Result(s) == Burnt && Has(s, "loss")
        },
        new DialogueStoryEvent("house-visit", "Aynı kapı", Door,
            ["{houseziyaret}"],
            [new("go", "Selam ver, geç", "", []),
             new StoryChoice("rest", "Ocağın yanında dinlen", "Sabah bir çocuk seni pervaza yaslayıp ölçtü. “Uzamamışsın,” dedi.", [CostConsequence.FullHeal()])
                { Requirement = s => Has(s, "bed"), Hidden = true }])
        { Trigger = StoryTrigger.Search(Kharad), CanPostpone = true, OneShot = false, Requirement = s => Has(s, "bed") && !s.Story.IsActive(Key) }
    ];

    private static DialogueStoryEvent Meeting(string id, Func<GameSession, bool> when, string page) => new(id, "Babamın Evi", Door, [page],
        [new("take", "Hakem olmayı kabul et", "Zhara çizgileri, Ithriel oymayı, ikisi de bahçedeki taşları gösterdi. “Önce bak,” dediler aynı anda. MEKÂNLAR’dan iki ailenin evine girebilirsin.", [new QuestConsequence(Key, QuestChange.Start)])])
        { Trigger = StoryTrigger.Search(Kharad), CanPostpone = true, Requirement = s => when(s) && s.Story.HasFlag("archive:source") && s.Story.Quest(Key).Status == QuestStatus.NotStarted,
          Details = ["Klan salonunun kâtibi dosyayı koltuğunun altına aldı. “İki tapu da doğru. Biri dört yüz yıllık, öteki üç yüz. Salon bu yüzden karar veremedi. İki taraf da dışarıdan bir hakeme razı oldu.”",
              "“Hakem önce eve bakar, sonra iki tarafı dinler, sonra hükmünü söyler. Altına da tek bir gerekçe yazarım. Hükümden çok o satır önemlidir. İnsan kaybettiğine değil, inanmadığına kızar.”",
              "“Ücret otuz altın, yarısını Zhara, yarısını Ithriel ödeyecek.” İkisi de ötekine baktı. “Hükümden sonra,” dediler."] };

    // Kök dokusunda ya da kopyada sınır yemini kaldıysa hüküm ona da bakar.
    public static string Border(GameSession s) => RootsQuest.Result(s) == "" ? "Sınırı gören başka tanık yok." : RootsQuest.BorderWitness(s) switch
    {
        "tree" => "Kökiskele’nin ağaçları iki ailenin aynı taşa el koyduğunu hatırlıyor.",
        "copy" => "Kurtardığın levhada iki ses aynı sınır yeminini ediyor.",
        _ => "Sınır yeminini hatırlayan ağaçlar sustu. Elde eski bir vergi krokisi var."
    };

    internal static string Fill(GameSession s, string text) => text
        .Replace("{househukum}", Verdict(s) switch
        {
            Stay => "“Zhara’nın ailesi kalsın.” Ithriel başını eğdi.",
            Return => "“Ev Ithriel’e dönsün.” Zhara çocuklarının omzunu tuttu.",
            _ => "“Ev bölünsün, avlu ortak kalsın.” İkisi de aynı anda itiraz edecek oldu."
        })
        .Replace("{housekarar}", Result(s) switch
        {
            Stay => "Ithriel satırı okudu. “Babamın mezarına on kuşak çiçek koymuşlar.” Tapusunu katladı. “O hâlde ev bakanındır.”",
            Return => "Zhara satırı okudu, oymanın içindeki ada parmağıyla dokundu. “Kapı senin için kesilmiş. Biz yalnız tozunu almışız.” O gece eşyaları toplamaya başladı.",
            Both => "İkisi pervaza birlikte baktı. En altta elf çizgisi, üstünde on kuşak. Aynı kapı, aynı duvar, aynı çocuk boyu. Kâtip satırı iki kere altını çizerek yazdı.",
            _ => "Kâtip satırı yazdı. Kaybeden taraf okudu, bir daha okudu. “Bu benim sorumun cevabı değil,” dedi. Hüküm yine de kapıya asıldı."
        })
        .Replace("{housesonuc}", Result(s) switch
        {
            Stay => "Zhara ücretin yarısını saydı. Ithriel öteki yarıyı ödemedi. “Kaybeden taraf hakem beslemez.” Yine de akşam bahçeye geldiğinde kapıyı çalmadı. Çalması gerekmiyordu, açıktı.",
            Return => "Ithriel ücretin yarısını saydı. Zhara’nın ailesi üç arabayla konukevine taşınmıştı, öteki yarı yok. İlk gece evde ışık yanmadı. Sabah on kuşağın çizgileri pervazda duruyordu.",
            _ => "İkisi de payını saydı. Pervaza yeni bir çizgi çekildi. Zhara’nın en küçüğü, Ithriel’in o yaştaki boyundan iki parmak uzunmuş. Ithriel buna çok güldü."
        })
        .Replace("{housepara}", Pay(s).ToString())
        .Replace("{houseziyaret}", Result(s) switch
        {
            Return => "Kapıyı Ithriel açtı. İçerisi sessiz. Pervazdaki on kuşağın önüne bir mum koymuş.",
            Both => "Avluda iki sofra yan yana duruyor. Tuz ortada, kimin olduğu belli değil.",
            _ => "Zhara ocağın başında, Ithriel bahçede. İkisi de ötekine seslenmek için seni kullanıyor."
        });

    internal static string? Note(GameSession s, string room, string point)
    {
        if (room != "06-16") return null;
        if (point == "Kalın kapı" && Result(s) == Both) return "En üstte iki çizgi yan yana. Birinin yanında “Zhara’nın küçüğü”, ötekinin yanında “Ithriel, tekrar” yazıyor.";
        // İzler hüküm yazılana kadar yeniden okunabilir.
        if (!At(s, "look") && !Deciding(s)) return null;
        (string flag, string text) = point switch
        {
            "Kalın kapı" => ("marks", "Pervazda on bir boy çizgisi var. En alttaki elf harfleriyle, 1412. Üstündekiler Drakmor harfleriyle. İki aile de çocuklarını aynı kapıda ölçmüş."),
            "Elf oyması" => ("carving", "Kıvrımların arasına bir çocuk adı saklanmış: Ithriel. Oyma kapıyla birlikte yapılmış. Kapı bu ad için kesilmiş."),
            "Bahçe yolu" => ("garden", "Yol iki mezar taşına gidiyor. Biri elf, biri yarı ork. Önlerindeki çiçekler aynı gün, aynı elle konmuş. Elf mezarının taşı on kuşaktır temizleniyor."),
            _ => ("", "")
        };
        if (flag == "") return null;
        s.Story.SetFlag("house:" + flag);
        if (Has(s, "marks") && Has(s, "carving") && Has(s, "garden")) s.Story.Quest(Key).CompleteObjective("look");
        return text;
    }

    private static StoryChoice Ask(string id, string label, string text) => new(id, label, text, [Flag("ask:" + id)])
        { Requirement = s => !Has(s, "ask:" + id), RequirementText = "Konuştun" };

    private sealed class Rule(string ground) : StoryConsequence
    {
        public override void Apply(GameSession s)
        {
            bool stands = Ground(Verdict(s)) == ground;
            s.Story.SetFlag(Ending, stands ? Verdict(s) : Burnt);
            if (stands) return;
            s.Story.SetFlag("house:loss");
            s.Living.ChangeReputation("slate", -3);
            s.Story.Quest(Key).Fail("Hükmün gerekçesine kimse inanmadı. O gece ev yandı, Ithriel boy çizgilerini kurtarırken öldü.");
        }
    }

    private sealed class ShowLoss : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Flags.Remove("house:loss");
        public override string Summary => "Başarısız: Babamın Evi · Arduvaz güveni −3";
    }

    private sealed class Wage : StoryConsequence
    {
        private int _gold;
        public override void Apply(GameSession s) => s.Player.Gold += _gold = Pay(s);
        public override string Summary => $"+{_gold} altın";
    }

    private sealed class Settle(bool pay) : StoryConsequence
    {
        private int _trust;
        public override void Apply(GameSession s)
        {
            _trust = Result(s) == Both ? 3 : 1;
            s.Living.ChangeReputation("slate", _trust);
            s.Story.Quest(Key).Complete(Result(s) switch
            {
                Stay => "Ev Zhara’nın ailesinde kaldı. Bahçedeki mezarların yolu Ithriel’e de açık.",
                Return => "Ev Ithriel’e döndü, Zhara’nın ailesi konukevine taşındı. On kuşağın çizgileri pervazda duruyor.",
                _ => "Ev iki aile arasında bölündü, avlu ortak kaldı. Pervazda yeni bir boy çizgisi var."
            } + (pay ? $" {Pay(s)} altın hakem ücreti aldın." : " Ücretini mezar yoluna bıraktın. Arduvaz Ocakları’nda ÇEVREYİ ARA ile o evde dinlenebilirsin."));
        }
        public override string Summary => $"Arduvaz güveni {_trust:+#;−#} · Tamamlandı: Babamın Evi";
    }
}
