using System.Text.Json;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.World;

public record NewsCondition(string Kind,string? Key,string[]? OneOf,bool Negate,NewsCondition[]? Conditions)
{
    public bool Matches(GameSession s)
    {
        bool Value(string? value) => value!=null && (OneOf==null || OneOf.Contains(value));
        return Negate != (Kind switch
        {
            "always"=>true,
            "storyFlag"=>Value(s.Story.Flags.GetValueOrDefault(Key!)),
            "sessionFlag"=>Value(s.Flags.GetValueOrDefault(Key!)),
            "sessionFlagPrefix"=>s.Flags.Keys.Any(k=>k.StartsWith(Key!,StringComparison.Ordinal)),
            "storyEventCompleted"=>s.Story.HasCompleted(Key!),
            "questStatus"=>Value(s.Story.Quests.GetValueOrDefault(Key!)?.Status.ToString()),
            "anyOf"=>Conditions!.Any(c=>c.Matches(s)),
            "proposedFlag"=>false,
            _=>throw new InvalidDataException(Kind)
        });
    }
}
public record TriggerData(string Status,NewsCondition[] All);
public record StoryGate(int MinChapter,string[] ExclusiveWith,string[] Supersedes,string[] Corrects);
public record NewsSource(string? NpcId,string Name);
public record Arrival(int MinHours,int MaxHours);
public record Recipient(string NpcId,Arrival Arrival,string[] Path);
public record Privacy(int Level);
public record PositionReply(string Stance,string Text);
public record NewsItem(string Id,string Type,string Title,StoryGate Story,NewsSource? FirstSource,
    Recipient[] CanLearn,NewsSource[] CanTell,Privacy Secrecy,int? ForgetAfterDays,int DistortionChance,
    TriggerData Trigger,PositionReply[] PlayerResponses);
public record RelationChange(int Trust,int Closeness,int Fear);
public record ReactionEffect(string Type,string? Service,int? Percent);
public record NewsReaction(string Id,string NpcId,string EventId,string HeardFrom,int HeardVersion,string[] When,
    string Text,RelationChange RelationEffect,ReactionEffect? Effect,PositionReply[]? PlayerResponses=null);
public record Attitudes(string NpcId,string Confirm,string Deny,string Explain,string Exploit);
public record SocialTraits(int Skepticism,int Embellishment,int Curiosity=50,int Talkativeness=50,int Discretion=50);
public record Contact(string NpcId,SocialTraits Traits,string[] Interests);
public record Bond(string FromNpcId,string ToNpcId,int Trust,int Closeness,int Fear);
public record Carrier(string Id,string Channel,int DepartHour,int EveryDays,string A,string B,bool BothWays,int TravelHours);
public record Medium(string Id,double DistortionFactor);
public record Retelling(int Version,string Text,string Accuracy,int MinRetellings);
public record Chain(string EventId,Retelling[] Versions);

public static partial class NewsCatalog
{
    private static IEnumerable<T> Extra<T>(List<JsonElement> array) =>
        array.Select(x=>x.Deserialize<T>(JsonSerializerOptions.Web)!);
    private static T[] Read<T>(string file,string key)
    {
        using var stream=typeof(NewsCatalog).Assembly.GetManifestResourceStream("Social."+file+".json")
            ?? throw new InvalidDataException(file);
        using var json=JsonDocument.Parse(stream);
        return json.RootElement.GetProperty(key).Deserialize<T[]>(JsonSerializerOptions.Web)!;
    }
    public static readonly Dictionary<string,NewsItem> Events=Read<NewsItem>("03-NEWS_EVENTS","events").Concat(Extra<NewsItem>(LivingCatalog.Default.News)).ToDictionary(e=>e.Id);
    public static readonly NewsReaction[] Reactions=Read<NewsReaction>("05-REACTIONS","reactions").Concat(Extra<NewsReaction>(LivingCatalog.Default.Reactions)).ToArray();
    internal static readonly Dictionary<string,Attitudes> Replies=Read<Attitudes>("05-REACTIONS","stanceAnswers").Concat(Read<Attitudes>("09-NEIGHBOURS","people")).ToDictionary(a=>a.NpcId);
    internal static readonly Dictionary<string,Contact> People=Read<Contact>("02-RELATIONSHIPS","people").Concat(Read<Contact>("09-NEIGHBOURS","people")).ToDictionary(a=>a.NpcId);
    internal static readonly Dictionary<(string,string),Bond> Bonds=Read<Bond>("02-RELATIONSHIPS","relations").ToDictionary(a=>(a.FromNpcId,a.ToNpcId));
    internal static readonly Dictionary<string,Carrier> Routes=Read<Carrier>("04-NEWS_ROUTES","legs").ToDictionary(a=>a.Id);
    internal static readonly Dictionary<string,Medium> Channels=Read<Medium>("04-NEWS_ROUTES","channels").ToDictionary(a=>a.Id);
    internal static readonly Dictionary<string,Chain> Chains=Read<Chain>("06-RUMOR_VARIATIONS","chains").Concat(Extra<Chain>(LivingCatalog.Default.Chains)).ToDictionary(a=>a.EventId);
}
