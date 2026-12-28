using RetroRpg.Core.Game;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;

namespace RetroRpg.Core.World;

public record HeardNews(int Hour,int Version,string Source,string Channel);
public record NewsTopic(NewsItem Item,NewsReaction Reaction,string Text,bool Share,bool Secret)
{
    public PositionReply[] Responses=>Reaction.PlayerResponses ?? Item.PlayerResponses;
}
public sealed partial class SocialNews
{
    private readonly GameSession _s;
    public SocialNews(GameSession s) => _s=s;
    private readonly Dictionary<string,int> _start=[];
    private readonly Dictionary<string,HeardNews> _heard=[];
    private readonly Dictionary<string,int> _deadlines=[];
    private static string Key(string id,string npc)=>id+":"+npc;
    private int Now=>_s.TotalHours;
    private Dictionary<string,string> Flags=>_s.Flags;
    private static readonly Dictionary<string,ResidentData> Residents=ResidentData.All.ToDictionary(x=>x.Person.NpcId);

    // Gidiş süresi ve aktarım zarları kaydet/yükle sırasında değişmez.
    private int Draw(string key,int range)
    {
        uint h=2166136261;
        foreach(char c in Flags["social:seed"]+key) h=unchecked((h^c)*16777619);
        return (int)(h%range);
    }

    internal void Restore()
    {
        bool legacy=!Flags.ContainsKey("social:seed");
        foreach(var pair in Flags)
        {
            if(pair.Key.StartsWith("social:event:")) _start[pair.Key[13..]]=int.Parse(pair.Value);
            if(pair.Key.StartsWith("social:known:"))
                _heard[pair.Key[13..]]=System.Text.Json.JsonSerializer.Deserialize<HeardNews>(pair.Value)!;
        }
        Sync(legacy);
    }

    internal void StartManual(string id)
    {
        if(!NewsCatalog.Events.TryGetValue(id,out var item) || item.Trigger.Status!="manual" ||
            item.Story.MinChapter>_s.Story.Chapter || item.Story.ExclusiveWith.Any(_start.ContainsKey) || !_start.TryAdd(id,Now)) return;
        Flags["social:event:"+id]=Now.ToString();
        Sync();
    }

    internal void Transfer(System.Text.Json.JsonElement share)
    {
        var item=NewsCatalog.Events[share.Str("newsId")];
        string npc=share.Str("toNpcId");
        bool owner=share.Str("teller")=="owner";
        if(owner && _start.TryAdd(item.Id,Now))
        {
            Flags["social:event:"+item.Id]=Now.ToString();
            string origin=share.Str("ownerNpcId");
            Learn(item,origin,new(Now,0,origin,"firstHand"));
        }
        Learn(item,npc,new(Now,0,owner?share.Str("ownerNpcId"):"player",owner?"letter":"face"));
        if(!owner)
        {
            Flags["social:told:"+Key(item.Id,npc)]="1";
            if(share.Str("breach")=="existingPenalty") Modify(share.Str("ownerNpcId"),new(-25,-15,0));
        }
    }

    public void Battle(IEnumerable<string?> defeated)
    {
        var ids=defeated.Where(id=>id is "highway-bandit" or "bandit-scout" or "mountain-bandit" or "dune-bandit").ToArray();
        if(ids.Length==2 && !Flags.ContainsKey("social:bandits")) Flags["social:bandits"]=string.Join(",",ids);
    }

    private bool Ready(NewsItem item)
    {
        if(item.Trigger.Status!="existing" || item.Story.MinChapter>_s.Story.Chapter ||
            item.CanLearn.Length==0 || item.Story.ExclusiveWith.Any(_start.ContainsKey)) return false;
        string? proof=item.Id switch
        {
            "news-road-bandits"=>"social:bandits",
            "news-archive-seen"=>"archive:seen",
            "news-grave-dug"=>"social:witnessed:forgotten-grave",
            "news-refugees-names" or "news-refugees-passed"=>"social:refugees-returned",
            _=>null
        };
        return (proof==null || Flags.ContainsKey(proof) || _s.Story.HasFlag(proof)) && item.Trigger.All.All(c=>c.Matches(_s));
    }

    public void Sync(bool legacy=false)
    {
        if(!Flags.ContainsKey("social:seed")) Flags["social:seed"]=Random.Shared.Next().ToString();
        foreach(var item in NewsCatalog.Events.Values)
        {
            if(!_start.TryGetValue(item.Id,out int began))
            {
                if(!Ready(item)) continue;
                if(NewsCatalog.Disputes.TryGetValue(item.Id,out var decision)) ApplyBond(decision);
                began=Now;
                if(NewsCatalog.Deliveries.ContainsKey(item.Id) &&
                    int.TryParse(_s.Story.Flags.GetValueOrDefault("npc:"+item.FirstSource!.NpcId+":decision-day"),out int day)
                    && day>0 && day<_s.Day) began=(day-1)*24;
                Flags["social:event:"+item.Id]=began.ToString();
                _start.Add(item.Id,began);
            }
            if(item.FirstSource?.NpcId is string source && !_heard.ContainsKey(Key(item.Id,source)))
                Learn(item,source,new(began,0,source,"firstHand"));
            if(NewsCatalog.Disputes.TryGetValue(item.Id,out var dispute))
            {
                DeliverDispute(item,dispute,began);
                continue;
            }
            if(NewsCatalog.Deliveries.TryGetValue(item.Id,out var delivery))
            {
                DeliverNeighbour(item,delivery,began);
                continue;
            }
            foreach(var dest in item.CanLearn)
            {
                string key=Key(item.Id,dest.NpcId);
                if(_heard.ContainsKey(key)) continue;
                if(legacy || dest.Path[0]=="firstHand")
                {
                    Learn(item,dest.NpcId,new(began,0,dest.NpcId,legacy ? "legacy":"firstHand"));
                    continue;
                }
                if(item.Secrecy.Level>=4 || Now-began<dest.Arrival.MinHours) continue;
                if(!_deadlines.TryGetValue(key,out int due))
                {
                    var a=dest.Arrival;
                    due=began+a.MinHours+Draw(key,a.MaxHours-a.MinHours+1);
                    if(NewsCatalog.Routes.TryGetValue(dest.Path[0],out var leg))
                    {
                        int period=Math.Max(1,leg.EveryDays)*24;
                        int wait=(period+leg.DepartHour-began%period)%period;
                        due=Math.Min(began+a.MaxHours,began+a.MinHours+wait+Draw(key,Math.Max(1,a.MaxHours-a.MinHours-wait+1)));
                    }
                    _deadlines[key]=due;
                }
                if(Now<due)
                {
                    if(!dest.Path[0].StartsWith("local:") || item.Secrecy.Level>1) continue;
                    var listener=Residents[dest.NpcId];
                    var place=listener.Usual(_s).Place;
                    var teller=item.CanTell.Select(x=>x.NpcId).FirstOrDefault(id=>id!=null && id!=dest.NpcId &&
                        Residents[id].Person.Settlement==listener.Person.Settlement && Residents[id].Usual(_s).Place==place &&
                        Known(item.Id,id) is { } known && known.Hour<Now);
                    if(teller==null) continue;
                    var before=Known(item.Id,teller)!;
                    string medium=place=="inn" ? "inn":"face";
                    Learn(item,dest.NpcId,new(Now,Retell(item,dest.NpcId,teller,medium,before.Version,1),teller,medium));
                }
                else Deliver(item,dest);
            }
        }
    }

    private void Deliver(NewsItem item,Recipient dest)
    {
        // Kurtulan arabacı olayı handa bizzat anlatır.
        if(item.Id=="news-road-bandits" && dest.NpcId=="hanci")
        {
            Learn(item,"hanci",new(Now,0,item.FirstSource!.Name,"face"));
            return;
        }
        string who=item.FirstSource?.NpcId ?? item.FirstSource?.Name ?? item.Id;
        int version=0,hops=0;
        string channel="face";
        foreach(string step in dest.Path)
        {
            if(step.StartsWith("letter:")) { channel="letter"; break; }
            if(NewsCatalog.Routes.TryGetValue(step,out var leg)) channel=leg.Channel;
            else channel=item.Secrecy.Level>=2 ? "face" : "gossip";
            version=Retell(item,dest.NpcId,who,channel,version,++hops);
            if(leg!=null) who=leg.Id;
        }
        Learn(item,dest.NpcId,new(Now,version,who,channel));
    }

    private int Retell(NewsItem item,string listener,string teller,string channel,int version,int hops)
    {
        if(!NewsCatalog.Chains.TryGetValue(item.Id,out var chain) || channel is "letter" or "official" or "face" ||
           !chain.Versions.Any(x=>x.Version==version+1 && x.MinRetellings<=hops)) return version;
        var person=NewsCatalog.People.GetValueOrDefault(teller);
        if(person?.Traits.Skepticism>=80 && version>=2) return version;
        int trust=_s.Living.Bond(listener,teller,"trust");
        double chance=item.DistortionChance*NewsCatalog.Channels[channel].DistortionFactor/.35*
            (.5+(person?.Traits.Embellishment ?? 50)/100d)*(1.2-trust/200d)*
            (person?.Interests.Contains(item.Type)==true ? .8 : 1.1);
        return Draw(Key(item.Id,listener)+channel+hops,100)<Math.Clamp(chance,0,95) ? version+1 : version;
    }

    private void Learn(NewsItem item,string npc,HeardNews heard)
    {
        string key=Key(item.Id,npc);
        _heard[key]=heard;
        Flags["social:known:"+key]=System.Text.Json.JsonSerializer.Serialize(heard);
        foreach(var id in item.Story.Supersedes.Concat(item.Story.Corrects))
            Flags["social:obsolete:"+Key(id,npc)]="1";
        foreach(var id in item.Story.Corrects) ResolveLie(id,npc);
    }

    public HeardNews? Known(string id,string npc)
    {
        string key=Key(id,npc);
        if(!_heard.TryGetValue(key,out var h) || Flags.ContainsKey("social:obsolete:"+key)) return null;
        return NewsCatalog.Events[id].ForgetAfterDays is int days && Now-h.Hour>=days*24 ? null : h;
    }

    private void Modify(string npc,RelationChange delta)
    {
        void Add(string kind,int change)
        {
            string key=$"social:relation:{npc}:{kind}";
            int.TryParse(Flags.GetValueOrDefault(key),out int value);
            Flags[key]=Math.Clamp(value+change,-100,100).ToString();
        }
        Add("trust",delta.Trust);Add("closeness",delta.Closeness);Add("fear",delta.Fear);
    }

    private void ResolveLie(string id,string npc)
    {
        if(Flags.Remove("social:lied:"+Key(id,npc))) Modify(npc,new(-10,-5,0));
    }
}
