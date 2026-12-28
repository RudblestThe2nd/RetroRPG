using System.Text.Json;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal record ArtisanChoice(string Id,string Label,string Result,string Revisit);

internal record ArtisanJob(string SettlementKey,string NpcId,int From,int To,string Place,
    string Observation,ArtisanChoice[] Choices)
{
    internal static readonly Dictionary<string,ArtisanJob> All=Load();

    private static Dictionary<string,ArtisanJob> Load()
    {
        using var stream=typeof(ArtisanJob).Assembly.GetManifestResourceStream("RegionalCrafts.json")!;
        return JsonSerializer.Deserialize<ArtisanJob[]>(stream,JsonSerializerOptions.Web)!
            .ToDictionary(x=>x.SettlementKey);
    }

    private string Key=>"artisan:"+NpcId;
    internal bool Available(GameSession session,ResidentData person) =>
        person.Person.NpcId==NpcId && session.Hour>=From && session.Hour<To &&
        person.Now(session).Place==Place && (!char.IsDigit(Place[0]) || RoomAtlas.Get(Place).Open(session.Story));

    internal ArtisanChoice? Done(GameSession s)=>Choices.FirstOrDefault(c=>c.Id==s.Story.Flags.GetValueOrDefault(Key));

    internal string Line(GameSession s)
    {
        if(Done(s) is not { } choice) return Observation;
        return int.TryParse(s.Story.Flags.GetValueOrDefault(Key+":day"),out int day) && s.Day>day
            ? choice.Revisit : choice.Result;
    }

    internal bool Decide(GameSession s,ResidentData person,ArtisanChoice choice)
    {
        if(!Available(s,person) || !Choices.Contains(choice) || s.Story.HasFlag(Key)) return false;
        s.Story.SetFlag(Key,choice.Id);
        s.Story.SetFlag(Key+":day",s.Day.ToString());
        s.Living.RecordCraft(NpcId,false);
        return true;
    }
}
