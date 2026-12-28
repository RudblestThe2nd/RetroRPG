using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

// Köyün kuşbakışı haritası. Bina seçmek süre harcamaz, süreyi oradaki seçim belirler.
public sealed class AshRoutes : StoryEvent
{
    public AshRoutes() : base("ash-routes", "Kül Yaylası", StoryScene.Image($"{AshHighlands.Folder}/map.png"), [])
    {
        OneShot = false;
        Requirement = AshHighlands.ShowMap;
        ResumeAt = AshHighlands.Bank;
        Next = AshHighlands.Sites;
    }

    public override StoryOutcome Resolve(GameSession session, StoryChoice choice, D20Roll? roll)
    {
        if (!CanTrigger(session) || !AshHighlands.Reachable(session, choice.Id))
            throw new InvalidOperationException("Bu yol artık açık değil.");
        session.Story.SetFlag("ash:target", choice.Id);
        return new(true, "", [], null);
    }
}

// Üç kapak bir kez denenir. Lavın gideceği yer açılmadan bent açılırsa köye taşar ve dev ayağa kalkar.
public sealed class AshGates : StoryEvent
{
    public const string Order = "gkb";   // göl, kanal, bent

    public AshGates() : base("ash-gates", "Üç kapak", StoryScene.Image($"{AshHighlands.Folder}/titan.png") with { AnimatedSheet = true }, [])
    {
        OneShot = false;
        Requirement = s => s.Story.HasFlag("ash:gates") && s.Story.IsActive(AshHighlands.Main) && !AshHighlands.Ended(s);
        ResumeAt = AshHighlands.Bank;
        Next = ["ash-titan", "ash-home"];
    }

    public override StoryOutcome Resolve(GameSession session, StoryChoice choice, D20Roll? roll)
    {
        if (!CanTrigger(session) || choice.Id.Length != 3 || Order.Except(choice.Id).Any())
            throw new InvalidOperationException("Kapaklar şu anda açılamaz.");
        session.Story.Flags.Remove("ash:gates");
        bool right = choice.Id == Order;
        session.Story.SetFlag(right ? "ash:ending" : "ash:battle", right ? "kneel" : "1");
        return new(right, right
            ? "Göl kapağı açıldı, kanal boşaldı, bent en son yol verdi. Lav köyün yanından geçip göle indi. Dev kanalın üstüne diz çöktü ve yüz yıl sonra ilk kez sırtını dağa dayadı."
            : "Lav kapalı kapağa çarpıp geri döndü, köy yoluna taştı. Dev ayağa kalktı ve taşkını kimin başlattığına baktı.", [], null);
    }
}
