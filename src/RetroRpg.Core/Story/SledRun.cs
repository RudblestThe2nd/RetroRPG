using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

// İz 0, 1 veya 2. Kayıtta her kapı için yalnızca kızağın vardığı iz tutulur.
public sealed class SledRun : StoryEvent
{
    public static readonly int[] Wind = [1,-1,1,0,-1];
    public static readonly int[] Gates = [2,0,1,2,0];
    public SledRun() : base("pine-run","Ayazçam parkuru",StoryScene.Image($"{FrostpinePass.Folder}/runway.png"),[])
    {
        OneShot = false;
        Requirement = FrostpinePass.CanRide;
        ResumeAt = FrostpinePass.Ridge;
        Next = ["pine-guard","pine-crash","pine-grounded","pine-shot"];
    }

    public static string Track(GameSession s) => s.Story.Flags.GetValueOrDefault("pine:track") ?? "";
    public static int Turn(GameSession s) => Track(s).Length;
    public static int Lane(GameSession s) => Turn(s) == 0 ? 1 : Track(s)[^1]-'0';
    public static int Score(GameSession s) => Track(s).Where((lane,i) => lane-'0' == Gates[i]).Count();
    public static int Guide(GameSession s) => Math.Clamp(Gates[Turn(s)] - Lane(s) - Wind[Turn(s)],-1,1);
    public override StoryOutcome Resolve(GameSession s,StoryChoice choice,D20Roll? roll)
    {
        if (!CanTrigger(s)) throw new InvalidOperationException("Parkur kapalı.");
        int steer = choice.Id switch
        {
            "left" => -1, "straight" => 0, "right" => 1,
            _ => throw new InvalidOperationException("Geçersiz kızak yönü.")
        };
        int turn = Turn(s);
        int lane = Math.Clamp(Lane(s)+steer+Wind[turn],0,2);
        s.Story.SetFlag("pine:track",Track(s)+lane);
        bool success = Gates[turn] == lane;
        if (success) return new(true,"Bayrak sende!",[],null);
        if (!FrostpinePass.HuntersOnRidge(s)) return new(false,"Kapı kaçtı.",[],null);
        // Hikâye okları oyuncuyu öldürmez, en az 1 can bırakır.
        s.Player.ReceiveDamage(Math.Min(2,s.Player.Health-1));
        return new(false,"Kapı kaçtı, bir ok geldi. −2 CAN",[],null);
    }
}
