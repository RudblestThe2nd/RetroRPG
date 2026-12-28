namespace RetroRpg.Core.World;

internal record DisputeReport(string Town,string A,string B,string Both,string Leave);
internal record DisputeDecision(string Town,string A,string B,string Path);

public static partial class NewsCatalog
{
    internal static readonly Dictionary<string,DisputeDecision> Disputes=[];

    private static void RegisterDisputes(List<NewsReaction> lines)
    {
        var relays=Read<NeighbourRoute>("09-NEIGHBOURS","relays").ToDictionary(r=>r.Town);
        var people=ResidentData.All.ToDictionary(x=>x.Person.NpcId,x=>x.Person);
        foreach(var report in Read<DisputeReport>("10-DISPUTES","reports"))
        {
            string town=report.Town;
            bool forge=town=="windmill";
            var scene=forge?null:LocalDispute.All[town];
            string a=scene?.A??"windmill-yerli", b=scene?.B??"windmill-yoldas";
            string flag=forge?"social:windmill:third-blow":"social:dispute:"+town;
            var recipients=new List<Recipient>();
            void Route(string route,string who)
            {
                var leg=Routes[route];
                string to=people[who].Settlement;
                if(!(leg.A==town && leg.B==to || leg.BothWays && leg.B==town && leg.A==to)
                    || leg.EveryDays<1 || leg.TravelHours<1)throw new InvalidDataException(route);
                recipients.Add(new(who,new(leg.TravelHours,leg.TravelHours+leg.EveryDays*24-1),[leg.Id]));
            }
            if(town=="greenford")Route("gezici-esnaf","port-yoldas");
            else
            {
                var relay=relays[town];
                Route(relay.Route,relay.To+"-yoldas");
                if(town=="port")Route("gezici-esnaf","hanci");
            }
            void Add(string path,string value,string text)
            {
                string id=$"dispute-{town}-{path}";
                var origin=new NewsSource(a,people[a].Name);
                PositionReply[] replies=path=="leave"
                    ? [new("confirm","Evet, karışmadım."),new("explain","Neden çekildiğimi anlatayım.")]
                    : [new("confirm","Evet, o kararı ben verdim."),new("explain","Nasıl karar verdiğimi anlatayım."),new("deny","Bunu ben yapmadım.")];
                Events.Add(id,new(id,"dispute",scene?.Title??"Üçüncü vuruş",new(0,[],[],[]),origin,
                    recipients.ToArray(),[origin,new(b,people[b].Name)],new(0),null,0,
                    new("existing",[new("sessionFlag",flag,[value],false,null)]),replies));
                Disputes.Add(id,new(town,a,b,path));
                foreach(var dest in recipients)
                    lines.Add(new(id+"-"+dest.NpcId,dest.NpcId,id,"network",0,[],text,
                        new(path=="both"?1:0,0,0),null));
            }
            Add("a",forge?"toran":"a",report.A);
            Add("b",forge?"varesh":"b",report.B);
            Add("both",forge?"chain":"both",report.Both);
            Add("leave","leave",report.Leave);
        }
    }
}

public sealed partial class SocialNews
{
    public string? DecisionFor(string town)=>town=="windmill"
        ? DisputeResult switch {"chain"=>"both","toran"=>"a","varesh"=>"b","leave"=>"leave",_=>null}
        : LocalOutcome(town) is {Length:>0} value?value:null;

    // Olayın ilk kaydı aynı zamanda eski kayıtlar için tek seferlik geçiştir.
    private void ApplyBond(DisputeDecision d)
    {
        void Shift(string from,string to,int trust,int closeness)
        {
            _s.Living.ChangeBond(from,to,"trust",trust);
            _s.Living.ChangeBond(from,to,"closeness",closeness);
        }
        if(d.Path=="both")
        {
            Shift(d.A,d.B,5,3);
            Shift(d.B,d.A,5,3);
        }
        else if(d.Path=="leave")
        {
            // Bazı ikililer oyuncu çekilince kendi aralarında iş bölümü yapıyor.
            if(d.Town is "windmill" or "greenford" or "frost" or "bay" or "roots")
            {
                Shift(d.A,d.B,1,1);
                Shift(d.B,d.A,1,1);
            }
        }
        else
        {
            var (winner,other)=d.Path=="a"?(d.A,d.B):(d.B,d.A);
            Shift(other,winner,-4,-2);
            Shift(winner,other,-1,-1);
        }
    }

    private void DeliverDispute(NewsItem item,DisputeDecision d,int began)
    {
        if(!_heard.ContainsKey(Key(item.Id,d.B)))Learn(item,d.B,new(began,0,d.B,"firstHand"));
        foreach(var dest in item.CanLearn)
        {
            var leg=NewsCatalog.Routes[dest.Path[0]];
            int due=Departure(leg,began)+leg.TravelHours;
            Arrive(item,dest,due,leg.Id,leg.Channel,d.Path=="both"?1:0);
        }
    }
}
