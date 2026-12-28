using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

// Uzun süren bir seçim. Saatler, olayın bütün sonuçları yazıldıktan sonra PassTime ile geçer.
// Böylece süre tam bu sırada dolarsa biten iş bitmiş sayılır.
internal sealed class Wait(int hours) : StoryConsequence
{
    internal const string Flag = "story:wait";
    public override void Apply(GameSession s) => s.Story.SetFlag(Flag, hours.ToString());
    public override string Summary => hours == 24 ? "1 gün geçti" : $"{hours} saat geçti";
}

internal sealed class PassTime : StoryConsequence
{
    public override void Apply(GameSession s)
    {
        if (s.Story.Flags.Remove(Wait.Flag, out string? hours)) s.AdvanceHours(int.Parse(hours));
    }
}

// Süresi olan işler. Bitiş saati görev bayrağında durur, dolunca o işin kaybı bir kez yazılır.
// Label harita çubuğunda kalan sürenin önünde görünür.
public sealed record Deadline(string Flag, string Label, Func<GameSession, bool> Open, Action<GameSession> Expire)
{
    public static readonly Deadline[] All =
    [
        new("lamp:due", "Yuva", s => s.Story.IsActive(LanternSpur.Main) && !s.Story.HasFlag("lamp:end"), LanternSpur.Lose),
        new("bell:due", "Değirmen", s => s.Story.IsActive(BellQuest.Key) && s.Story.Quest(BellQuest.Key).ActiveObjective?.Id == "pier" && !s.Story.HasFlag("bell:decided"), BellQuest.Lose),
        new("flour:due", "Fırın", s => s.Story.IsActive(FlourCartQuest.Key) && !s.Story.Quest(FlourCartQuest.Key).IsObjectiveDone("castle-road"), FlourCartQuest.Lose),
        new("kok:due", "Kökler", s => s.Story.IsActive(RootsQuest.Key) && RootsQuest.Result(s) == "", RootsQuest.Lose)
    ];

    public static Deadline Find(string flag) => All.Single(x => x.Flag == flag);
    public bool Running(GameSession s) => s.Story.HasFlag(Flag) && Open(s);
    public int Left(GameSession s) => int.TryParse(s.Story.Flags.GetValueOrDefault(Flag), out int due) ? Math.Max(0, due - s.TotalHours) : 0;
    public string LeftText(GameSession s) => Text(Left(s));

    public static string Text(int hours) => hours < 24 ? $"{hours} saat" : hours % 24 == 0 ? $"{hours / 24} gün" : $"{hours / 24} gün {hours % 24} saat";
    // Çubukta en yakın iki süre görünür, hepsi günlükte yazar.
    public static string Chip(GameSession s) => string.Concat(All.Where(x => x.Running(s)).OrderBy(x => x.Left(s)).Take(2).Select(x => $" · {x.Label} {x.LeftText(s)}"));

    // Saat her ilerlediğinde bakılır.
    internal static void Tick(GameSession s)
    {
        foreach (Deadline x in All)
            if (x.Running(s) && x.Left(s) == 0) x.Expire(s);
    }
}

internal sealed class StartDeadline(string flag, int hours) : StoryConsequence
{
    public override void Apply(GameSession s)
    {
        if (!s.Story.HasFlag(flag)) s.Story.SetFlag(flag, (s.TotalHours + hours).ToString());
    }
}

// Kasabanın ortak itibarı. Lose olaylarında puan zaten yazılmıştır, burada yalnız gösterilir.
internal sealed class TownTrust(string town, string name, int amount) : StoryConsequence
{
    public override void Apply(GameSession s) => s.Living.ChangeReputation(town, amount);
    public override string Summary => $"{name} güveni {amount:+#;−#}";
}

internal sealed class ClearFlag(string key, string summary = "") : StoryConsequence
{
    public override void Apply(GameSession s) => s.Story.Flags.Remove(key);
    public override string Summary => summary;
}
