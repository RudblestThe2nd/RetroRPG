using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// Mor kapının ardındaki iki iş. Mültecilere adları birer kez söylenir, yanlış ad onları siler.
// Köprünün çancısı adını bulursa devriyenin parolasını verir.
public static class ErasedPeople
{
    private const string Refugees = StoryCatalog.RefugeesQuest, Patrol = StoryCatalog.PatrolQuest;
    private static readonly string[] People = ["woman", "man", "child"];
    private static readonly StoryScene Camp = StoryScene.Meaning("corrupted-region-v1", "forgotten-refugees"), Bridge = StoryScene.Meaning("corrupted-region-v1", "erased-patrol");

    private static bool Asked(GameSession s, string who) => s.Story.HasFlag("names:" + who);
    private static bool Found(GameSession s, string who) => s.Story.Flags.GetValueOrDefault("names:" + who) == "right";
    public static int Returned(GameSession s) => People.Count(x => Found(s, x));
    private static bool Naming(GameSession s) => s.Story.IsActive(Refugees) && s.Story.HasFlag("names:open");
    private static readonly string[] Onward = ["names-woman", "names-man", "names-child", "names-done"];

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("corrupted-refugees", "Adını Unutanlar", Camp,
            ["Kapının ardında küçük bir mülteci kampı var. Yüzlerin çizgileri siliniyor, çoğu kendi adını bilmiyor. Yaşlı bir adam sana ıslak bir defter uzattı. “Hepimizi yazmıştım. Şimdi okuyorum, kimse kendini bulamıyor.”"],
            [new("remember", "Adları sahiplerine geri ver", "Ateşin başında üç kişi oturuyor. Dördüncü battaniye boş.", [new QuestConsequence(Refugees, QuestChange.Start), Mark("open")]),
             new("share", "Önce erzağını paylaş", "Küçük kız sıcak kâseyi iki eliyle tuttu. Üçüncü yudumda durdu. “Ben Neva’yım,” dedi. “Annem nerede?”",
                [new CostConsequence(supplies: 1), new QuestConsequence(Refugees, QuestChange.Start), Mark("open"), Mark("child", "right")])
                { Requirement = s => s.Player.Inventory.Find<Consumable>() is not null, RequirementText = "Paylaşacak erzağın yok" },
             new("pass", "Defteri geri ver, yoluna git", "Adam defteri aldı, ilk sayfayı açtı ve baştan okumaya başladı.",
                [new QuestConsequence(Refugees, QuestChange.Fail, note: "Mültecileri geride bıraktın.")])])
        {
            Trigger = StoryTrigger.Pass(HexMap.PurpleGate), Requirement = s => s.Story.PurpleGateOpen,
            Details = ["Defterde dört satır okunuyor. “Orsa, dokumacı. Tavin, köprünün çancısı. Halvar, çoban, sınırda öldü. Neva, Orsa’nın kızı.”",
                "“Adını doğru duyan geri geliyor,” dedi adam. “Yanlışını duyan ona inanıyor, kendi adı da gidiyor. Kimseye iki kere söylenmez. Önce bak, sonra söyle.”"],
            Always = [new QuestConsequence(StoryCatalog.MainThree, QuestChange.CompleteObjective, "gate")], Next = Onward
        },
        Person("woman", "Postu yoklayan kadın",
            "Bir kadın kucağında eski bir koyun postu tutuyor. Elleri durmuyor. Dikişleri tek tek yokluyor, kaçan bir ilmeği bulup tırnağıyla yerine geçiriyor.",
            ("halvar", "“Halvar.”"), ("orsa", "“Orsa.”"), ("neva", "“Neva.”"), "orsa",
            "“Orsa” dedi, sonra bir daha, daha yüksek. Yüzüne renk geldi. Parmakları ilk kez durdu.",
            "Kadın başını salladı. “Evet. Ben oyum.” Yüzündeki son çizgi de düzleşti. Post kucağından kaydı."),
        Person("man", "Avuçları açık adam",
            "Zayıf bir adam avuçlarını yukarı çevirmiş oturuyor. İçlerinde eski halat yanıkları var. Arada bir kulaklarını kapatıyor. Hiçbir şey çalmıyor.",
            ("halvar", "“Halvar.”"), ("orsa", "“Orsa.”"), ("tavin", "“Tavin.”"), "tavin",
            "“Tavin” dedi, avuçlarına baktı, güldü. “Köprüdeki devriyeye çanı ben çalardım. Hâlâ bekliyorlardır. ‘Yol biterse?’ diye sorarlar. ‘Biz yol oluruz’ diyeceksin.”",
            "Adam başını salladı. “Evet. Ben oyum.” Ellerini kapattı. Yanıkların yerinde düz deri vardı."),
        Person("child", "Bileği ipli çocuk",
            "Küçük bir kız ateşten uzakta oturuyor. Bileğinde bir parça yün ip bağlı, koyun postunun ucundan sökülmüş. Sana değil, postu tutan kadına bakıyor.",
            ("neva", "“Neva.”"), ("orsa", "“Orsa.”"), ("halvar", "“Halvar.”"), "neva",
            "{isimneva}",
            "Kız başını salladı. “Peki,” dedi. İpi bileğinden çözdü, ateşe attı. Kadına bir daha bakmadı."),
        new DialogueStoryEvent("names-done", "Ateşin başında", Camp,
            ["{isimson}"], [new("close", "Defteri yaşlı adama geri ver", "{isimdefter}", [new CloseNames()])])
        { Requirement = s => Naming(s) && People.All(x => Asked(s, x)), ResumeAt = HexMap.PurpleGate },

        new SkillCheckStoryEvent("erased-patrol", "Silinmiş Devriye", Bridge,
            ["Köprüde yarısı silinmiş sekiz asker yürüyor. Önlerinde yol yok, yine de adım sayıyorlar. En öndeki mızrağını sana indirdi. “Dur. Yol biterse?” Parolanın gerisini bekliyor."],
            [
                new StoryChoice("oath", "Asker yemininden bir cevap uydur", "Yarısını sen söyledin, yarısını o tamamladı. “Biz yol oluruz.” Mızraklar kalktı.", [new FlagConsequence("patrol:answered")])
                {
                    Check = new StoryCheck(BackgroundStat.Wisdom, 14, Bonus: s => StoryCatalog.HasChoice(s, "family-soldiers", "profession-guard", "education-military", "soldier-family") ? 2 : 0),
                    FailureText = "“Yanlış” dedi asker. Sekiz mızrak birden geldi. Sis kapandığında köprüde kimse kalmamıştı.",
                    Failure = [new QuestConsequence(Patrol, QuestChange.Fail, note: "Devriye silindi."), new CostConsequence(health: -5)]
                },
                new StoryChoice("word", "“Biz yol oluruz”", "Mızrak kalktı. Arkadaki yedi mızrak da kalktı. “Geç kaldın,” dedi asker. “Olsun. Geldin.”", [new FlagConsequence("patrol:answered")])
                    { Requirement = s => Found(s, "man"), Hidden = true },
                new StoryChoice("sneak", "Korkuluğun dışından geç", "Taşlara tutuna tutuna geçtin. Arkanda adımları saymaya devam ettiler.",
                    [new QuestConsequence(Patrol, QuestChange.Fail, note: "Devriyeyi geride bıraktın.")])
                {
                    Check = new StoryCheck(BackgroundStat.Dexterity, 12),
                    FailureText = "Bir mızrak omzunu buldu ama karşı tarafa geçtin. Arkandan kimse gelmedi, nöbet yerini bırakmıyorlar.",
                    Failure = [new QuestConsequence(Patrol, QuestChange.Fail, note: "Devriyeyi geride bıraktın."), new CostConsequence(health: -4)]
                }
            ])
        {
            Trigger = StoryTrigger.Pass(StoryCatalog.PatrolSite), Requirement = s => s.Story.PurpleGateOpen,
            Next = ["patrol-order", "companion-roll-bridge"], Always = [new QuestConsequence(Patrol, QuestChange.Start)]
        },
        new DialogueStoryEvent("patrol-order", "Son emir", Bridge,
            ["Asker hazır ola geçti. “Emrimiz neydi? Yol gittiğinden beri kimse gelip söylemedi.” Sekizi de sana bakıyor. Ne dersen onu yapacaklar."],
            [new("march", "“Kuleye kadar benimle yürüyün”", "Sekiz mızrak arkana dizildi. Her adımda biraz daha siliniyorlar ama sıralarını bozmuyorlar. Göz Piskoposu’na onlarla varacaksın.",
                [new QuestConsequence(Patrol, QuestChange.Complete, note: "Devriye sana katıldı."), new FlagConsequence("ally:erased-patrol")]),
             new("rest", "“Nöbet bitti. Rahat”", "Sekizi birden nefes verdi. Mızraklarını korkuluğa dayadılar, omuz omuza sisin içine yürüdüler. Geride dolu bir matara kaldı. İçtin, ağrın dindi.",
                [new QuestConsequence(Patrol, QuestChange.Complete, note: "Devriye nöbetini bitirdi, evine yürüdü."), new ReputationConsequence("refugees", 1), CostConsequence.FullHeal()])])
        { Requirement = s => s.Story.IsActive(Patrol) && s.Story.HasFlag("patrol:answered"), ResumeAt = StoryCatalog.PatrolSite, Next = ["companion-roll-bridge"] }
    ];

    private static FlagConsequence Mark(string id, string value = "1") => new("names:" + id, value);

    private static StoryEvent Person(string who, string title, string look, (string Id, string Label) a, (string Id, string Label) b, (string Id, string Label) c, string right, string yes, string no) =>
        new DialogueStoryEvent("names-" + who, title, StoryScene.Image($"assets/final-production-v6/story/cinematics/erased-people/camp-{who}.png"), [look],
            [.. new[] { a, b, c }.Select(x => new StoryChoice(x.Id, x.Label, x.Id == right ? yes : no, [Mark(who, x.Id == right ? "right" : "wrong")]))])
        { Requirement = s => Naming(s) && !Asked(s, who), ResumeAt = HexMap.PurpleGate, Next = Onward };

    internal static string Fill(GameSession s, string text) => text
        .Replace("{isimneva}", Found(s, "woman") ? "“Neva” dedi. Kadının yanına gitti, hiçbir şey sormadan oturdu. Kadın postu ikisinin üstüne örttü."
            : "“Neva” dedi. Kadının yanına gitti, elini tuttu. Kadın eline baktı, sonra ona. “Kimin çocuğusun sen?”")
        .Replace("{isimson}", Returned(s) switch
        {
            3 => "Üç kişi birbirinin adını söylüyor. Önce fısıltıyla, sonra gülerek. Yaşlı adam onları dinlerken elini cebine attı, bir şişe çıkardı.",
            0 => "Üç kişi de sana inandı. Şimdi yanlış adlarla oturuyorlar ve birbirlerini tanımıyorlar. Sis ateşin yanına kadar sokuldu.",
            _ => "Adını bulanlar ötekilere kendi adlarını tekrarlıyor, belki tutar diye. Tutmuyor. Yine de bırakmıyorlar."
        })
        .Replace("{isimdefter}", Returned(s) switch
        {
            3 => "En alta bir satır daha yazdı. “Corin.” Başını kaldırdı. “Benimmiş. Unuttuğumu bile unutmuştum.”",
            0 => "Adam satırların üstünü çizdi. “Senin suçun değil,” dedi. Yüzüne bakmadan söyledi.",
            _ => "Adam doğru bulunanların yanına bir nokta koydu. Ötekilerin satırına uzun süre baktı."
        });

    private sealed class CloseNames : StoryConsequence
    {
        private string _summary = "";
        public override void Apply(GameSession s)
        {
            int found = Returned(s);
            StoryConsequence[] results = found switch
            {
                3 => [new QuestConsequence(Refugees, QuestChange.Complete, note: "Mülteciler adlarını hatırladı."), new ReputationConsequence("refugees", 2), new ItemConsequence(() => new Consumable("İyileştirme İksiri", 10, .5, 6))],
                0 => [new QuestConsequence(Refugees, QuestChange.Fail, note: "Adlar sisle silindi."), new CostConsequence(health: -2)],
                _ => [new QuestConsequence(Refugees, QuestChange.Complete, note: $"Üç kişiden {(found == 2 ? "ikisi" : "biri")} adını buldu."), new ReputationConsequence("refugees", 1)]
            };
            foreach (var result in results) result.Apply(s);
            _summary = string.Join(" · ", results.Select(x => x.Summary).Where(x => x != ""));
        }
        public override string Summary => _summary;
    }
}
