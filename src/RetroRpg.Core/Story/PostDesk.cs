using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

public sealed record PostLetter(string Seal, string Address, string Recipient);

// Köyün gece haritası. Her kapı bir saat alır. Yanlış kapıda zarf açılmaz ama saat ve ücret gider.
public sealed class PostDesk : StoryEvent
{
    public static readonly PostLetter[] Letters =
    [
        new("Sarı ip", "“Kış gelince en sessiz komşunun boynuna bunu dolarsın. Huşun altındaki taşı unutma.”", GlacierMonastery.Sexton),
        new("Kırmızı mum", "“Bütün köyü tek elinle kaldırıyorsun. Yarın bırak, biraz daha uyusunlar.”", GlacierMonastery.Ringer),
        new("Mavi leke", "“Duvardaki ilk denemeni atmadığını biliyorum. Sakın ısırma. İçinde diş kıracak bir şey var.”", GlacierMonastery.Baker)
    ];
    public static readonly string[] People = [GlacierMonastery.Baker, GlacierMonastery.Sexton, GlacierMonastery.Ringer];

    public PostDesk() : base("post-desk","Üç zarf",GlacierMonastery.Film("post"),[])
    {
        OneShot = false;
        Requirement = s => GlacierMonastery.AtDesk(s) && !GlacierMonastery.AllDelivered(s);
        ResumeAt = GlacierMonastery.Gate;
        Next = ["post-avalanche", .. People];
    }

    public StoryOutcome Deliver(GameSession s, int letter, string recipient) =>
        Resolve(s, new StoryChoice($"{letter}:{recipient}", "", "", []), null);

    public override StoryOutcome Resolve(GameSession s, StoryChoice choice, D20Roll? roll)
    {
        var parts = choice.Id.Split(':',2);
        string recipient = parts.Last();
        if (!CanTrigger(s) || !int.TryParse(parts[0], out int letter) || letter < 0 || letter >= Letters.Length || !People.Contains(recipient)
            || !s.Story.IsActive(Letters[letter].Recipient) || !s.Story.IsActive(recipient))
            throw new InvalidOperationException("Bu teslimat artık yapılamaz.");
        bool right = Letters[letter].Recipient == recipient;
        if (!right) s.Story.SetFlag("post:miss", (GlacierMonastery.Misses(s) + 1).ToString());
        s.AdvanceHours(1);
        // Yolda şafak söktüyse çan çalmış, kapı artık açılmaz.
        if (right && !GlacierMonastery.Ended(s)) s.Story.SetFlag("post:target",recipient);
        return new(right, right ? "" : Refusal(Letters[letter].Recipient, recipient),[],null);
    }

    private static string Refusal(string owner, string door) => (owner, door) switch
    {
        (GlacierMonastery.Ringer, GlacierMonastery.Baker) => "“Bütün köyü tek elle kaldırmak mı? Ben iki elle bir teknelik hamuru zor kaldırıyorum. Başka kapı çal.”",
        (GlacierMonastery.Sexton, GlacierMonastery.Baker) => "“En sessiz komşum fırın kedisi, onun da boynuna bir şey dolanmaz. Başka kapı çal.”",
        (GlacierMonastery.Ringer, _) when door == GlacierMonastery.Sexton => "“Ben kimseyi kaldırmam. Benim işim yatırmak. Başka kapı çal.”",
        (GlacierMonastery.Baker, GlacierMonastery.Sexton) => "“Duvarımda bir tek kürek asılı. Onu da ısırmam. Başka kapı çal.”",
        (GlacierMonastery.Sexton, _) => "“Huşun altı mezarlık. Oraya ben değil, Ylva bakar.”",
        _ => "“Duvarımda çan ipi var. Isırdığım olmadı. Bir de fırına sor.”"
    };
}
