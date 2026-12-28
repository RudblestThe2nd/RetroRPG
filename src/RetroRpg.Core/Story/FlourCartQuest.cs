using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

public sealed class FlourCartQuest() : SideQuest(Key, "Son Un Arabası",
    "Yeşilgeçit’in son un arabasını askerler Taş Köprü’de durdurdu. Fırıncı Marta’nın üç günlük unu kaldı.")
{
    public const string Key = "side-flour-cart";
    public const int Hours = 72, Reward = 20;
    public const string Offer = "flour-offer";
    public const string ClosedShop = "flour-shutters";
    public const string FilmFolder = "assets/final-production-v6/story/cinematics/flour-cart/pixel";
    public static readonly HexCoordinate Bridge = new(1,-1);
    public static readonly HexCoordinate Mill = new(-2,2);
    private static readonly QuestObjective AtBridge = new("bridge","Taş Köprü","Taş Köprü’ye git. Arabayı durduran komutanla konuş.",Bridge);
    private static readonly QuestObjective AtMill = new("mill","Eski değirmen","Yeşilgeçit yakınındaki eski değirmene git. Ambarında kalan sağlam unu köy için seç.",Mill);
    private static readonly QuestObjective AtFort = new("fort","Kale kapısı","Un arabasına Kızılburç’un kapısına kadar eşlik et.",StoryCatalog.Redburg);
    private static readonly QuestObjective AtVillage = new("village","Yeşilgeçit fırını","Unu Yeşilgeçit’e, Marta’nın fırınına götür.",StoryCatalog.Greenford);

    // Only the route actually chosen is listed and restored in the journal.
    public override IReadOnlyList<QuestObjective> Objectives => IsObjectiveDone("mill-road") ? [AtBridge,AtMill,AtFort,AtVillage]
        : IsObjectiveDone("castle-road") ? [AtBridge,AtFort]
        : IsObjectiveDone("village-road") ? [AtBridge,AtVillage] : [AtBridge];

    public static bool BreadAvailable(GameSession s) => s.Story.HasFlag("flour:bread");
    public static bool HasSponsor(GameSession s) => s.Story.HasFlag("flour:sponsor");
    public static bool SponsoredAccess(GameSession s, string location, LocationService service) =>
        location == "quest-castle" && service == LocationService.Barracks && HasSponsor(s);
    public static int LocalPrice(GameSession s, string location, LocationService service, string item, int price) =>
        location == "greenford" && service == LocationService.Market && item == "ration" && BreadAvailable(s)
            ? Math.Min(2, price) : price;
    public static bool BakeryClosed(GameSession s) => s.Story.Quest(Key).Status is (QuestStatus.Completed or QuestStatus.Failed) && !BreadAvailable(s);
    public static bool BakerWaiting(GameSession s) => StoryDirector.UsesMainStory(s) && s.Story.Quest(Key).Status == QuestStatus.NotStarted;
    private static bool At(GameSession s,string objective) => s.Story.Quest(Key).ActiveObjective?.Id == objective;
    private static QuestConsequence Done(string id) => new(Key,QuestChange.CompleteObjective,id);
    private static StoryScene Film(string name,bool cart=false) =>
        StoryScene.Image($"{FilmFolder}/{name}.png") with { AnimatedSheet=true, MovingCart=cart };

    private static StoryScene Still(string name,int frame) => StoryScene.Image($"{FilmFolder}/{name}.png") with { Still=frame };
    private static bool Has(GameSession s,string id) => s.Story.HasFlag("flour:"+id);
    private static string Bad(GameSession s) => s.Story.Flags.GetValueOrDefault("flour:bad","");
    private static FlagConsequence Flag(string id,string value="1") => new("flour:"+id,value);
    // Yükün içine bakılmadığı, ancak fırında anlaşılır.
    private const string Loaded = "Çuvalları arabaya yükledin. Kızıl ipin yoktu, ağızlarını kendi kemerinle bağladın. Artık bu yük köyün.";

    public static IReadOnlyList<StoryEvent> Events() =>
    [
        new DialogueStoryEvent(Offer,"Son Un Arabası",Film("inn"),
            ["Fırıncı Marta tahta çanağı ters çevirdi, masaya bir tutam un döküldü. “Üç günlük unum kaldı. Son üç çuvalımı askerler Taş Köprü’de tutmuş.”"],
            [new("accept","İşi üstlen · köprüye git","Taş Köprü, Yeşilgeçit’ten Kızılburç’a çıkan yolun üzerinde. Üç günün var.",
                [new QuestConsequence(Key,QuestChange.Start),new StartDeadline("flour:due",Hours)])])
        {
            Requirement=BakerWaiting, CanPostpone=true,
            Details=["“Neden tuttuklarını söyleyen yok. Köprüye gidip başlarındaki komutanla konuşur musun? Ben gidersem bağırırım, iş uzar. Çuvallarımın ağzı kızıl iple bağlıdır.”",
                "“Bir yerden un alırsan önce elini içine sok. Soğuksa sağlamdır. Ilıksa içi canlanmıştır, ekşir. Mor kırıntı görürsen hiç dokunma. Onu yiyen yanar, sabaha da çıkmayabilir.”",
                "“Unu üç gün içinde getirirsen yirmi altının hazır. Baca için biriktirmiştim. Fırın yanmayacaksa bacayı ne yapayım.”"]
        },

        new SkillCheckStoryEvent("flour-bridge","Taş Köprü",Film("bridge",true),
            ["{flourkopru}"],
            [
                new StoryChoice("persuade","Komutanı ikna et · un köye gitsin","Komutan bir süre köprünün taşına baktı. “Köyde çocuk var. Bizde yok.” Dizginleri sana verdi, kendi ekmeğini de yaralıların en gencine.",
                    [Done("bridge"),Done("village-road")])
                {
                    Check=new(BackgroundStat.Charisma,13),
                    Requirement=s=>!Has(s,"refused"),RequirementText="Komutan kararını verdi",
                    FailureText="Komutan başını salladı. “Onlara boş elle dönemem.” Bu konuyu bir daha konuşmayacak.",
                    Failure=[Flag("refused")]
                },
                new("escort","Arabaya eşlik et · un kaleye gitsin","Çuvalları yaralıların arabasına bağladınız. Komutan kaleye kadar seninle yürüyecek.",[Done("bridge"),Done("castle-road")]),
                new("mill","Eski değirmende başka un ara","Komutan başını eğdi. “Bulursan kaleye uğra. Kızıl ipli çuvalları biz indiririz, bulduğun yük köyün olur.”",[Done("bridge"),Done("mill-road")])
            ])
        { Trigger=StoryTrigger.Arrive(Bridge),Requirement=s=>At(s,"bridge"),OneShot=false,CanPostpone=true,Next=["flour-bridge"],
          Details=["“Köyün fırını da sönecek” dedin. Komutan çuvallara baktı. “Üç çuval. Altı yaralı, on iki yürüyen adam, bir köy. Bölsem herkes iki gün sonra yine aç. Birimiz bekleyecek.”",
              "Arabanın seyisi sesini alçalttı. “Aşağıdaki eski değirmende un vardı. Değirmenci iki kış önce öldü. Ambar kuru kaldıysa hâlâ durur. İçine bakmadan alma ama.”"] },

        new SkillCheckStoryEvent("flour-mill","Çürük Savak",Film("mill"),
            ["Eski değirmenin çarkı boşa dönüyor. Ambar karşı kıyıda, aralık kapağından çuvallar görünüyor. Aradaki tahta geçit suyla kabarmış."],
            [
                new StoryChoice("cross","Geçidi dengede aş","Tahtaların yalnız çivili yerlerine bastın. Geçit gıcırdadı ama tuttu.",[])
                { Check=new(BackgroundStat.Dexterity,12),FailureText="Tahta kırıldı, çarkın dibine kadar sürüklendin. Kıyıya çıktığında ambarın arka kapısının önündeydin.",Failure=[new CostConsequence(health:-4)] },
                new("wade","Sığlıktan yürü · 2 CAN","Su beline kadar geldi, soğuğu kemiğine işledi. Yine de ayakta geçtin.",[new CostConsequence(health:-2)])
            ])
        { Trigger=StoryTrigger.Arrive(Mill),Requirement=s=>At(s,"mill") && !Has(s,"crossed"),CanPostpone=true,Always=[Flag("crossed")],Next=["flour-sacks"] },
        new DialogueStoryEvent("flour-sacks","Üç yığın",StoryScene.Image($"{FilmFolder}/sacks.png"),
            ["Kapının yanındaki un ılık, hafif mayalı kokuyor. Duvar dibindeki soğuk ve biraz sarı. Raftaki en beyazı, o da soğuk. Avucunda tek tük mor kırıntı kaldı."],
            [
                new("door","Kapının yanındaki yığını yükle",Loaded,[Flag("bad","sour")]),
                new("wall","Duvar dibindeki yığını yükle",Loaded,[]),
                new("shelf","Raftaki beyaz yığını yükle",Loaded,[Flag("bad","purple")])
            ])
        { Requirement=s=>At(s,"mill") && Has(s,"crossed"),ResumeAt=Mill,Always=[Done("mill")] },

        new DialogueStoryEvent("flour-garrison","Kızılburç'un Sofrası",Film("fort",true),
            ["Araba kapının altından geçti. Komutan ilk somunu ikiye böldü, yarısını sargılı askere verdi. “Nöbetçi adını biliyor artık. Kışlanın kapısı sana açık.”"],
            [new("deliver","Yükü teslim et","Altı yaralı da o akşam doydu. Yeşilgeçit’te ise fırın üç gün sonra sönecek. Marta sana ücret ödemeyecek.",[Flag("sponsor"),new Finish("castle")])])
        { Trigger=StoryTrigger.Arrive(StoryCatalog.Redburg),Requirement=s=>At(s,"fort") && s.Story.Quest(Key).IsObjectiveDone("castle-road") },

        new DialogueStoryEvent("flour-two-loads","Kapıdaki Pay",Film("fort",true),
            ["Askerler kızıl ipli çuvalları indirdi. Komutan değirmenden getirdiğin yüke elini sürmedi. “O köyün payı. Kışlanın kapısı da bundan sonra sana açık.”"],
            [new("deliver","Köyün yükünü alıp yola çık","İkinci yükü Marta’nın fırınına götür.",[Flag("sponsor"),Done("fort")])])
        { Trigger=StoryTrigger.Arrive(StoryCatalog.Redburg),Requirement=s=>At(s,"fort") && s.Story.Quest(Key).IsObjectiveDone("mill-road") },

        new DialogueStoryEvent("flour-bread","İlk Somun",Film("bread"),
            ["Marta küreği fırından çekti. Kapının önünde bekleyen çocuk sıcak somunu iki eliyle tuttu, yanmasına rağmen bırakmadı. “Yol azığın bundan sonra iki altın,” dedi Marta. “Sana özel değil. Herkese.”"],
            [new("deliver","Ücretini al · 20 altın","Keseyi unlu eliyle uzattı. “Bacayı da ben üflerim artık.”",[Flag("bread"),new CostConsequence(gold:Reward),new Finish("pay")]),
             new("share","Ücretini veresiye defterine say","Marta defteri açtı, on bir satırın üstünü çizdi. “Bunlar duymasın, utanırlar. Vark’a söylerim, handa senden yatak parası almaz.”",[Flag("bread"),Flag("shared"),new Finish("share")]) { SuccessImage = $"{FilmFolder}/ledger.png" }])
        { Trigger=StoryTrigger.Arrive(StoryCatalog.Greenford),Requirement=s=>At(s,"village") && Bad(s)=="",Details=["{flourkisla}"] },
        new DialogueStoryEvent("flour-spoiled","Bakılmayan çuval",Still("shutters",3),
            ["Marta çuvalı senden aldı, içine bakmadı. “Elini soktun, değil mi?” Başını salladın."],
            [new("own","Söyleyecek bir şey bulama","{flourson}",[new Finish("spoiled")])])
        { Trigger=StoryTrigger.Arrive(StoryCatalog.Greenford),Requirement=s=>At(s,"village") && Bad(s)!="",Details=["{flourbozuk}"] },

        new DialogueStoryEvent("flour-late","Üçüncü sabah",Still("shutters",3),
            ["Üçüncü sabah Yeşilgeçit’te fırın yanmadı. {flourgec}"],
            [new("close","Marta’nın kepengi indirişini izle","Kepenk yarı yolda takıldı. Eliyle itti, bir daha itti. Yardım istemedi.",[new ShowLoss()])])
        { Requirement=s=>Has(s,"loss") },
        new DialogueStoryEvent(ClosedShop,"Soğuk Fırın",Film("shutters"),
            ["Marta boş ekmek tahtasını içeri aldı. Çocuklar kepengin önünde biraz bekledi, sonra birer birer gitti. Kışlaya dönen iki asker ekmek kokuyordu."])
        { Trigger=StoryTrigger.Arrive(StoryCatalog.Greenford),Requirement=s=>s.Story.Quest(Key).Status==QuestStatus.Completed && !BreadAvailable(s) }
    ];

    internal static string Fill(GameSession s,string text) => text
        .Replace("{flourkopru}", Has(s,"refused") ? "Komutan arkasını döndü, yaralıların sargısını kontrol ediyor. Un hâlâ arabada. Ya kaleye gidecek ya da köy başka un bulacak."
            : "Marta’nın kızıl ipli çuvalları arabada duruyor. Köprünün duvarına altı yaralı asker yaslanmış. Komutan dizindeki sargıyı sıktı. “Kalenin ambarı boş. Bu un onlara gidiyor.”")
        .Replace("{flourkisla}", Has(s,"sponsor") ? "“Kaleden de haber geldi,” dedi Marta. “Altı yaralının altısı da ekmek istemiş. İsteyen adam ölmez.”"
            : "Akşam köprüden bir asker geçti. Yaralıların en genci kaleye varamamış. “Açlıktan değil,” dedi asker. Biraz düşündü. “Yalnız açlıktan değil.”")
        .Replace("{flourbozuk}", Bad(s)=="sour" ? "Hamur bir saatte kabardı, iki saatte çöktü. Fırından gri, ekşi somunlar çıktı. Köpekler bile koklayıp geçti."
            : "İlk somunlar o akşam bitti. Gece yarısı dört evde ateş yükseldi. Şifacı kapı kapı koştu, üçünü kurtardı. Çoban Wendel sabaha çıkmadı.")
        .Replace("{flourson}", Bad(s)=="sour" ? "Marta küreği duvara dayadı. “Soğuk mu, ılık mı? Sana bir tek bunu sormuştum.” Başka un yoktu."
            : "Marta küreği dizinde kırıp ateşe attı. “Mor dedim. Mor demiştim sana.” Fırını bir daha yakmadı.")
        .Replace("{flourgec}", s.Story.Quest(Key).IsObjectiveDone("bridge") ? "Yük yolda kaldı, köy beklemekten yoruldu. Komşu köylere giden ilk aileler sabah yola çıktı."
            : "Köprüde bekleyen araba, sahibi gelmeyince kaleye gitti. Marta kızıl ipleri geri istedi. Onları yolladılar.");

    // Üç gün dolarsa fırın söner.
    internal static void Lose(GameSession s)
    {
        s.Story.Flags.Remove("flour:due");
        s.Story.SetFlag("flour:loss");
        s.Story.Quest(Key).Fail("Un üç günde Marta’ya ulaşmadı. Yeşilgeçit’in fırını söndü.");
        s.Living.ChangeReputation("greenford",-2);
    }

    private sealed class ShowLoss : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.Flags.Remove("flour:loss");
        public override string Summary => "Başarısız: Son Un Arabası · Yeşilgeçit güveni −2";
    }

    private sealed class Finish(string how) : StoryConsequence
    {
        private string _summary="";
        public override void Apply(GameSession s)
        {
            Quest quest=s.Story.Quest(Key);
            bool both=Has(s,"sponsor"), purple=Bad(s)=="purple";
            int village=how switch { "castle" => -2, "spoiled" => purple ? -4 : -1, _ => both ? 3 : 2 };
            s.Living.ChangeReputation("greenford",village);
            if (both) s.Living.ChangeReputation("citadel",2);
            s.Story.Flags.Remove("flour:due");
            if (how=="castle") quest.Complete("Unu kaledeki yaralılara götürdün. Kızılburç kışlasına girebilirsin. Marta’nın fırını kapandı.");
            else if (how=="spoiled") quest.Fail(purple ? "Marta’ya mor kırıntılı un getirdin. Dört ev hastalandı, çoban Wendel öldü." : "Marta’ya ekşimiş un getirdin. Yeşilgeçit’in fırını söndü.");
            else quest.Complete((both ? "Un hem kaleye hem köye ulaştı." : "Unu Marta’ya yetiştirdin, yaralı askerler unsuz kaldı.")+" Köyde yol azığı 2 altın."+(how=="share" ? " Ücretini köyün borcuna saydın, Yeşilgeçit hanında yatak parası ödemezsin." : ""));
            _summary=$"Yeşilgeçit güveni {village:+#;−#}"+(both ? " · Kızılburç güveni +2" : "")+(how=="spoiled" ? " · Başarısız: Son Un Arabası" : " · Tamamlandı: Son Un Arabası");
        }
        public override string Summary => _summary;
    }
}
