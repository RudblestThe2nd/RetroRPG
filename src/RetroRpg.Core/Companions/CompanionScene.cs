using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Yoldaşlarla konuşma. Tanışma, ateş başı, görev, tartışma ve veda aynı biçimi kullanır.
// Sayfadaki “Ad|söz” satırları sırayla gelir, her satır oyuncunun basışını bekler.
public sealed class CompanionScene(string id, string title, string place, string[] pages, params StoryChoice[] choices)
    : StoryEvent(id, title, StoryScene.Image(place == Camp ? "assets/final-production-v6/echoes/yol-agzi.png" : place), pages)
{
    // Sahne kampta geçiyorsa resim yerine kampın kendisi çizilir.
    public const string Camp = "kamp";
    public string Place { get; } = place;
    // Oyuncunun Marcus’un defterini okuduktan sonra duyabileceği konuşma. Denetim bu işareti okur.
    public bool AfterNotebook { get; init; }
    // Mektup bırakıp gitmiş kişi. Kampta oturuyormuş gibi çizilmez.
    public string Absent { get; init; } = "";
    // Konuşan üçüncü kişinin portresi.
    public string Face { get; init; } = "";
    public override IReadOnlyList<StoryChoice> Choices { get; } = choices.Length > 0 ? choices : [StoryChoice.Continue()];

    public override StoryOutcome Resolve(GameSession session, StoryChoice choice, D20Roll? roll)
    {
        if (choice.Check is not { } check) return Apply(session, true, choice.SuccessText, choice.Success, null);
        if (roll is null) throw new InvalidOperationException("Bu seçim d20 kontrolü gerektirir.");
        bool success = SkillCheckStoryEvent.Succeeds(roll, check.Difficulty);
        return Apply(session, success, success ? choice.SuccessText : choice.FailureText, success ? choice.Success : choice.Failure, roll);
    }
}

// Güveni bir kez değiştirir. Sahne yeniden açılsa da aynı anahtar ikinci kez sayılmaz.
public sealed class TrustConsequence(string id, int amount, string key) : StoryConsequence
{
    public string Who => id;
    public int Amount => amount;
    public override void Apply(GameSession session) => session.Companions.ChangeTrust(id, amount, key);
    public override string Summary => $"{CompanionCatalog.Find(id).Name}: güven {(amount > 0 ? "+" : "−")}{Math.Abs(amount)}";
}

// Defter konuşmasında taraf tutmanın sonucu. Araları açıldıysa kimin kampta kaldığını yazar.
public sealed class StrainConsequence : StoryConsequence
{
    private string _summary = "";
    public override void Apply(GameSession session)
    {
        session.Companions.Strain();
        _summary = !session.Companions.Rift ? "" : "Araları açıldı. " + string.Join(", ", session.Companions.Fellowship.Where(x => !x.Walks).Select(x => x.Name)) + " kampta kalıyor";
    }
    public override string Summary => _summary;
}

// Yoldaşın durumunu değiştiren tek adımlık iş.
public sealed class CompanionConsequence(Action<Companions> run, string summary = "") : StoryConsequence
{
    public override void Apply(GameSession session) => run(session.Companions);
    public override string Summary => summary;
}
