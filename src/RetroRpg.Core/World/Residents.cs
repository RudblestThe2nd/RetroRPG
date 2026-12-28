using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public record Resident(string NpcId, string Name, string Job, string Race, string Settlement);
public record Routine(int From, int To, string Place, string Activity);
public record DayPlan(string[] When, Routine[] Slots);
public record Greeting(string[] When, string Node);
public record Speech(string Id, string Dialogue, Reply[] Choices);
public record TestRoll(string Stat, int Dc)
{
    public int Bonus(PlayerCharacter player)=>WorldEncounter.CheckBonus(player,Stat);
}
public record Reply(string Text, string[] When, TestRoll? Check, Answer Success, Answer? Failure);
public record Answer(string? Next, string? Remember, string? Action);
public record ConversationData(string NpcId, Greeting[] Entries, Speech[] Nodes);
public record ScheduleData(string NpcId, DayPlan[] Plans);

public sealed record ResidentData(Resident Person, ConversationData Talk, ScheduleData Schedule)
{
    public static readonly ResidentData[] All = Load();

    private static ResidentData[] Load()
    {
        var assembly = typeof(ResidentData).Assembly;
        T Read<T>(string file)
        {
            using var stream = assembly.GetManifestResourceStream(file) ?? throw new InvalidDataException(file);
            return JsonSerializer.Deserialize<T>(stream, JsonSerializerOptions.Web) ?? throw new InvalidDataException(file);
        }
        return assembly.GetManifestResourceNames().Where(x=>x.StartsWith("NPCs.")).Order().Select(file =>
        {
            var person = Read<Resident>(file);
            var talk = Read<ConversationData>("Dialogues." + file[5..]);
            var schedule = Read<ScheduleData>("Schedules." + file[5..]);
            if (person.NpcId != talk.NpcId || person.NpcId != schedule.NpcId) throw new InvalidDataException(file);
            return new ResidentData(person, talk, schedule);
        }).ToArray();
    }

    internal string Flag(string key) => $"npc:{Person.NpcId}:{key}";
    public bool Matches(GameSession s, string[] conditions)
    {
        bool Has(string key) => key switch
        {
            "ash:spill" => s.Story.Flags.GetValueOrDefault("ash:ending")=="spill",
            "bell:drained" => s.Story.HasFlag("bell:drained"),
            "next-day" => int.TryParse(s.Story.Flags.GetValueOrDefault(Flag("decision-day")),out int day) && s.Day>day,
            "seen" => s.Story.HasFlag(Flag(key)),
            "flour:waiting" => FlourCartQuest.BakerWaiting(s),
            "flour:active" => s.Story.IsActive(FlourCartQuest.Key),
            "flour:closed" => FlourCartQuest.BakeryClosed(s),
            "flour:bread" => FlourCartQuest.BreadAvailable(s),
            "flour:sponsor" => FlourCartQuest.HasSponsor(s),
            "flour:bad" => s.Story.HasFlag("flour:bad"),
            "flour:purple" => s.Story.Flags.GetValueOrDefault("flour:bad")=="purple",
            // Sonuca bağlanan yerel görev: "done:görev" ya da belli bir sonu, "end:görev:sonuç". Kötü son da sayılır, yarıda bırakmak sayılmaz.
            _ when key.StartsWith("done:") => s.Living.Outcome("living-"+key[5..]) is not ("" or "abandoned" or "expired"),
            _ when key.StartsWith("end:") && key.Split(':') is [_,var quest,var ending] => s.Living.Outcome("living-"+quest)==ending,
            _ when key.StartsWith("memory:") => s.Story.HasFlag(Flag(key)),
            _ => throw new InvalidDataException(key)
        };
        return conditions.All(k => k.StartsWith('!') ? !Has(k[1..]) : Has(k));
    }

    // Ağır havada meydandaki işi olan, hanı varsa hana sığınır. Tezgâhlar ve görev yerleri açık kalır.
    public Routine Now(GameSession s)
    {
        var slot=Usual(s);
        if(Person.Settlement=="greenford" && slot.Place=="square" && GreenfordDay.Raining(s))
            return Person.NpcId switch
            {
                "sifaci"=>slot with {Place="healer",Activity="Yağmur dinene kadar şifahanede otları ayıklıyor."},
                "yolcu" or "ciftci"=>slot with {Place="inn",Activity="Yağmur geçene kadar hana sığındı."},
                _=>slot
            };
        if(Person.Settlement=="greenford" || slot.Place is not ("square" or "pier") || s.Weather.Town(Person.Settlement) is not { Severe:true } sky)return slot;
        bool inn=Schedule.Plans.SelectMany(x=>x.Slots).Any(x=>x.Place=="inn");
        return slot with { Place=inn?"inn":slot.Place,Activity=$"{sky.Name} dinene kadar bekliyor." };
    }

    // Günün asıl programı. Ortak buluşmaları ve elden haberler buna bakar, fırtına bir işi ertesi güne atmaz.
    internal Routine Usual(GameSession s)
    {
        if (Person.Settlement == "ash" && s.Story.Flags.GetValueOrDefault("ash:ending") == "spill")
            return new(0,24,"square","Tahliye edilen ailelerin yanında bekliyor.");
        var slot=Schedule.Plans.First(p=>Matches(s,p.When)).Slots.Single(t=>t.From<=s.Hour && t.To>s.Hour);
        return s.World.Relocate(Person.Settlement,slot);
    }
}

public sealed class ResidentTalk
{
    private readonly GameSession _session;
    public ResidentData Data { get; }
    public Speech? Current { get; private set; }
    public Reply[] Options => Current?.Choices.Where(c=>Data.Matches(_session,c.When)).ToArray() ?? [];
    public D20Roll? Roll { get; private set; }
    public bool Passed { get; private set; }

    public ResidentTalk(GameSession session, ResidentData data)
    {
        _session = session;
        Data = data;
        string start = data.Talk.Entries.First(e=>data.Matches(session,e.When)).Node;
        Current = data.Talk.Nodes.Single(n=>n.Id==start);
        session.Story.SetFlag(data.Flag("seen"));
    }

    public string? Choose(Reply choice, IDiceRoller dice)
    {
        if (!Options.Contains(choice)) throw new InvalidOperationException("Bu seçenek artık geçerli değil.");
        Roll = null;
        Passed = true;
        if (choice.Check is { } check)
        {
            Roll = dice.RollD20(check.Bonus(_session.Player));
            Passed = Roll.IsNaturalTwenty || (!Roll.IsNaturalOne && Roll.Total >= check.Dc);
        }
        var result = Passed ? choice.Success : choice.Failure!;
        if (result.Remember != null)
        {
            _session.Story.SetFlag(Data.Flag("memory:"+result.Remember));
            if(Data.Person.NpcId.EndsWith("-yoldas",StringComparison.Ordinal))
            {
                _session.Story.SetFlag(Data.Flag("decision-day"),_session.Day.ToString());
                _session.News.Sync();
                if(result.Remember is "first" or "second")_session.Living.RecordCraft(Data.Person.NpcId,true);
            }
        }
        Current = result.Next == null ? null : Data.Talk.Nodes.Single(n=>n.Id==result.Next);
        return result.Action;
    }
}
