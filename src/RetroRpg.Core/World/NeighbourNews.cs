namespace RetroRpg.Core.World;

internal record NeighbourResult(string Title,string Local,string Remote,int HomeRep,int AwayRep);
internal record NeighbourRoute(string Town,string To,string Route,NeighbourResult First,NeighbourResult Second);
internal record NeighbourDelivery(Carrier Leg,NeighbourResult Result);

public static partial class NewsCatalog
{
    internal static readonly Dictionary<string,NeighbourDelivery> Deliveries=[];

    static NewsCatalog()
    {
        var lines=Reactions.ToList();
        var residents=ResidentData.All.ToDictionary(x=>x.Person.NpcId,x=>x.Person);
        foreach(var route in Read<NeighbourRoute>("09-NEIGHBOURS","relays"))
        {
            var leg=Routes[route.Route];
            if(!(leg.A==route.Town && leg.B==route.To || leg.BothWays && leg.B==route.Town && leg.A==route.To)
                || leg.EveryDays<1 || leg.TravelHours<1)throw new InvalidDataException(route.Route);
            var source=residents[route.Town+"-yoldas"];
            var master=residents[route.Town+"-yerli"];
            var visitor=residents[route.To+"-yoldas"];
            string prefix="neighbour-"+route.Town+"-";
            Add("first","second",route.First);
            Add("second","first",route.Second);

            void Add(string choice,string other,NeighbourResult result)
            {
                string id=prefix+choice;
                var origin=new NewsSource(source.NpcId,source.Name);
                var recipients=new Recipient[]{
                    new(master.NpcId,new(7,30),["local:"+route.Town]),
                    new(visitor.NpcId,new(7+leg.TravelHours,30+leg.TravelHours+leg.EveryDays*24),[leg.Id])
                };
                Events.Add(id,new(id,"craft",result.Title,new(0,[prefix+other],[],[]),origin,recipients,[origin],
                    new(0),null,0,new("existing",[new("storyFlag","npc:"+source.NpcId+":memory:"+choice,null,false,null)]),
                    [new("confirm","Evet, bunu ben önerdim."),new("explain","Nasıl olduğunu anlatayım."),new("deny","Benim bir ilgim yok.")]));
                Deliveries.Add(id,new(leg,result));
                void Reaction(string who,string line,int rep)=>lines.Add(new(id+"-"+who,who,id,"network",0,[],line,
                    new(Math.Sign(rep),Math.Sign(rep),0),null));
                Reaction(master.NpcId,result.Local,result.HomeRep);
                Reaction(visitor.NpcId,result.Remote,result.AwayRep);
            }
        }
        RegisterDisputes(lines);
        Reactions=lines.ToArray();
    }
}

public sealed partial class SocialNews
{
    public int ReputationImpact(NewsTopic topic)=>
        int.TryParse(Flags.GetValueOrDefault("social:impact:"+Key(topic.Item.Id,topic.Reaction.NpcId)),out int value)?value:0;

    // Çözümün sonucu ertesi sabah belli olur. Aynı sabah kalkan taşıyıcıya yetişebilir.
    private void DeliverNeighbour(NewsItem item,NeighbourDelivery delivery,int began)
    {
        int morning=(began/24+1)*24+6;
        if(Now<morning)return;
        var local=item.CanLearn[0];
        var remote=item.CanLearn[1];
        var leg=delivery.Leg;
        int departure=Departure(leg,morning);
        Arrive(item,local,morning,item.FirstSource!.NpcId!,"face",delivery.Result.HomeRep);
        Arrive(item,remote,departure+leg.TravelHours,leg.Id,leg.Channel,delivery.Result.AwayRep);
    }

    internal static int Departure(Carrier leg,int earliest)
    {
        int period=leg.EveryDays*24;
        return earliest+(period+leg.DepartHour-earliest%period)%period;
    }

    private void Arrive(NewsItem item,Recipient dest,int due,string source,string channel,int amount)
    {
            if(Now<due || _heard.ContainsKey(Key(item.Id,dest.NpcId)))return;
            Learn(item,dest.NpcId,new(due,0,source,channel));
            string town=Residents[dest.NpcId].Person.Settlement;
            int before=_s.Living.Reputation(town);
            _s.Living.ChangeReputation(town,amount);
            Flags["social:impact:"+Key(item.Id,dest.NpcId)]=(_s.Living.Reputation(town)-before).ToString();

    }
}
