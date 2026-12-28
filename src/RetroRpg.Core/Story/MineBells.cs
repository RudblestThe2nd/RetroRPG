using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

public sealed class MineBells : StoryEvent
{
    public MineBells() : base("mine-bells", "Vardiya Çanları", StoryScene.Image($"{SlateMines.Folder}/bells.png"), [])
    {
        OneShot = false;
        ResumeAt = SlateMines.Hall;
        Next = ["mine-fight", "mine-cache", "mine-rescue"];
        Requirement = s => s.Story.HasFlag("mine:ring") ||
            (SlateMines.IsClear(s) && !s.Story.IsActive(SlateMines.Shift) && s.Story.IsActive(SlateMines.Vault)
             && !s.Story.HasFlag("mine:cache"));
    }

    // Aynı kahraman yüklemeden sonra da aynı dört notayı duyar.
    public static string Tune(GameSession session) => (session.Player.Name.Sum(c => (int)c) % 4) switch
    {
        0 => "1321", 1 => "2132", 2 => "3123", _ => "2312"
    };

    public override StoryOutcome Resolve(GameSession session, StoryChoice choice, D20Roll? roll)
    {
        if (!CanTrigger(session)) throw new InvalidOperationException("Çan salonu şu anda kapalı.");
        string tune = Tune(session);
        // Ters sırayı oyun söylemez. Oyuncu kendi bulursa gizli bölme açılır.
        bool secret = choice.Id == new string(tune.Reverse().ToArray());
        if (secret) session.Story.SetFlag("mine:cache");
        if (secret || (choice.Id == tune && !SlateMines.IsClear(session)))
        {
            session.Story.Flags.Remove("mine:ring");
            session.Story.SetFlag("mine:open");
            return new(true, secret ? "Duvarın içinde bir kilit döndü." : "Dipdiş başını eğdi. Kapı açılıyor.", [], null);
        }
        if (!SlateMines.IsClear(session))
        {
            session.Story.Flags.Remove("mine:ring");
            session.Story.SetFlag("mine:fight");
            session.Story.SetFlag("mine:silent");
        }
        return new(false, SlateMines.IsClear(session) ? "Köprünün altından boğuk bir ses geldi."
            : "Köprünün altından boğuk bir ses geldi. Dipdiş kuyruğuyla köprüyü kapattı.", [], null);
    }
}
