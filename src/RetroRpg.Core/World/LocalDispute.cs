using System.Text.Json;

namespace RetroRpg.Core.World;

public sealed record LocalDispute(string Town,string Title,string Opening,string Reply,string Ask,
    string Detail,string Clue,string SupportA,string SupportB,string Solution,string AnswerA,
    string AnswerB,string BothA,string BothB,string Leave)
{
    public string A=>Town=="greenford"?"tuccar":Town+"-yerli";
    public string B=>Town=="greenford"?"yolcu":Town+"-yoldas";
    public static IReadOnlyDictionary<string,LocalDispute> All {get;}=Read();

    private static Dictionary<string,LocalDispute> Read()
    {
        using var stream=typeof(LocalDispute).Assembly.GetManifestResourceStream("LocalDisputes.json")!;
        return JsonSerializer.Deserialize<LocalDispute[]>(stream,JsonSerializerOptions.Web)!.ToDictionary(d=>d.Town);
    }
}

public sealed partial class SocialNews
{
    private static string LocalKey(string town)=>"social:dispute:"+town;
    public string LocalOutcome(string town)=>Flags.GetValueOrDefault(LocalKey(town),"");
    public bool HeardLocalClue(string town)=>Flags.ContainsKey(LocalKey(town)+":clue");
    public bool ListenLocal(string town)
    {
        if(!LocalDispute.All.ContainsKey(town) || LocalOutcome(town)!="" || HeardLocalClue(town))return false;
        Flags[LocalKey(town)+":clue"]="1";
        return true;
    }

    public bool DecideLocal(string town,string choice)
    {
        if(!LocalDispute.All.TryGetValue(town,out var d) || LocalOutcome(town)!="")return false;
        switch(choice)
        {
            case "a": case "b":
                Modify(choice=="a"?d.A:d.B,new(2,1,0));
                Modify(choice=="a"?d.B:d.A,new(-1,0,0));
                break;
            case "both" when HeardLocalClue(town):
                Modify(d.A,new(2,1,0));
                Modify(d.B,new(2,1,0));
                _s.Living.ChangeReputation(town,2);
                _s.Living.RecordPeace("dispute:"+town,town,d.Title,8,d.A,d.B);
                break;
            case "leave":break;
            default:return false;
        }
        Flags[LocalKey(town)]=choice;
        Sync();
        return true;
    }
}
