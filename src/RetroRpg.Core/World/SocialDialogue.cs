using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;

namespace RetroRpg.Core.World;

public record NewsCheck(string Skill,int Bonus,int Dc)
{
    // Natural 1 always fails and natural 20 always succeeds.
    public static int RequiredRoll(int dc,int bonus)=>Math.Clamp(dc-bonus,2,20);
    public int Minimum=>RequiredRoll(Dc,Bonus);
    public string Label=>$"{Skill} {Minimum}+";
}
public record NewsRoll(NewsCheck Check,D20Roll Die,bool Passed);

public sealed partial class SocialNews
{
    public NewsTopic[] Topics(string npc)
    {
        Sync();
        var resident=Residents[npc];
        var topics=new List<NewsTopic>();
        IEnumerable<NewsReaction> lines=NewsCatalog.Reactions.Where(x=>x.NpcId==npc);
        if(npc=="birch-yerli")
            lines=lines.Append(new NewsReaction("re-birch-scale-direct",npc,"news-scale-confessed","network",0,[],
                "Demek yanlış terazideymiş. Akhuş’ta da herkes fırıncı Marta’yı suçlamıştı.",new(0,0,0),null));
        foreach(var group in lines.GroupBy(x=>x.EventId))
        {
            string key=Key(group.Key,npc);
            if(!_start.ContainsKey(group.Key) || Flags.ContainsKey("social:stance:"+key) && !Flags.ContainsKey("social:lied:"+key) ||
                Flags.ContainsKey("social:obsolete:"+key)) continue;
            var item=NewsCatalog.Events[group.Key];
            var heard=Known(item.Id,npc);
            bool share=heard==null;
            bool secret=item.Secrecy.Level==4 && item.FirstSource?.NpcId!=npc;
            // Doğrulamadığımız söylentileri ve gizli görev sonuçlarını oyuncuya menüden sızdırma.
            if(share && (_heard.ContainsKey(key) || !secret && item.Id is not
                ("news-bread-home" or "news-bread-both" or "news-scale-confessed" or "news-ayda-letters" or "news-sarp-letter"))) continue;
            var shares=LivingCatalog.Default.Shares.Values.Where(x=>x.Str("newsId")==item.Id && x.Str("toNpcId")==npc).ToArray();
            if(share && shares.Length>0) continue; // Yeni sırlar yalnız görev veya anlaşmazlık seçimiyle aktarılır.
            int version=heard?.Version ?? 0;
            var choices=group.Where(x=>x.HeardFrom==(secret?"player":"network") && resident.Matches(_s,x.When))
                .OrderByDescending(x=>x.When.Length).ToArray();
            if(choices.Length==0) continue;
            var reaction=choices.FirstOrDefault(x=>x.HeardVersion==version);
            string? line=reaction?.Text;
            if(line==null)
            {
                var retold=NewsCatalog.Chains.GetValueOrDefault(item.Id)?.Versions.FirstOrDefault(x=>x.Version==version);
                if(retold==null) continue;
                line="“"+retold.Text+"” Böyle duydum. Doğru mu?";
                reaction=choices[0] with { Text=line, RelationEffect=new(0,0,0), Effect=null };
            }
            if(Flags.ContainsKey("social:lied:"+key))
                line="Geçen sefer anlattığın hikâyede bir şeyler eksik. Aslında ne oldu?";
            topics.Add(new(item,reaction!,line,share,secret));
        }
        return topics.OrderBy(x=>x.Share).ThenByDescending(x=>Known(x.Item.Id,npc)?.Hour)
            .ThenBy(x=>x.Item.Secrecy.Level).ToArray();
    }

    public bool CanCorrect(NewsTopic topic) =>
        Flags.ContainsKey("social:lied:"+Key(topic.Item.Id,topic.Reaction.NpcId));

    public void Tell(NewsTopic topic)
    {
        string npc=topic.Reaction.NpcId;
        if(!topic.Share || !Topics(npc).Any(t=>t.Share && t.Item==topic.Item && t.Reaction.Id==topic.Reaction.Id && t.Secret==topic.Secret)) throw new InvalidOperationException("Bu haber aktarılamaz.");
        string id=topic.Item.Id;
        Learn(topic.Item,npc,new(Now,0,"player","face"));
        Flags["social:told:"+Key(id,npc)]="1";
        if(topic.Secret) Modify(topic.Item.FirstSource!.NpcId!,new(-25,-15,0));
    }

    public NewsCheck? CheckFor(NewsTopic topic,string stance)
    {
        string npc=topic.Reaction.NpcId;
        var heard=Known(topic.Item.Id,npc);
        if(heard==null || heard.Channel=="firstHand" || CanCorrect(topic))return null;
        var version=NewsCatalog.Chains.GetValueOrDefault(topic.Item.Id)?.Versions.FirstOrDefault(x=>x.Version==heard.Version);
        bool accurate=version==null || version.Accuracy=="accurate";
        if(!(stance=="deny" && accurate || stance=="confirm" && !accurate || stance=="exploit"))return null;
        int trust=_s.Living.Relation(npc,"trust");
        int dc=10+NewsCatalog.People[npc].Traits.Skepticism/10-Math.Clamp(trust/20,-3,3);
        return new("İkna",new PersuasionApproach().Bonus(_s.Player),dc+(stance=="exploit"?2:0));
    }

    public string Respond(NewsTopic topic,string stance,IDiceRoller dice)=>Respond(topic,stance,dice,out _);

    public string Respond(NewsTopic topic,string stance,IDiceRoller dice,out NewsRoll? check)
    {
        check=null;
        string npc=topic.Reaction.NpcId;
        string id=topic.Item.Id;
        string key=Key(id,npc);
        var heard=Known(id,npc);
        if(heard==null || !Topics(npc).Any(t=>t.Item.Id==id && t.Reaction==topic.Reaction) ||
            !topic.Responses.Any(x=>x.Stance==stance))
            throw new InvalidOperationException("Geçersiz veya yanıtlanmış haber.");
        _s.Living.Heard(id);
        var speaker=NewsCatalog.Replies[npc];
        if(CanCorrect(topic))
        {
            if(stance!="explain") throw new InvalidOperationException("Yalnızca açıklama yapabilirsin.");
            Learn(topic.Item,npc,heard with { Version=0,Source="player",Channel="face" });
            ResolveLie(id,npc);
            Flags["social:stance:"+key]=stance;
            return speaker.Explain;
        }
        var version=NewsCatalog.Chains.GetValueOrDefault(id)?.Versions.FirstOrDefault(x=>x.Version==heard.Version);
        bool accurate=version==null || version.Accuracy=="accurate";
        if(CheckFor(topic,stance) is { } test)
        {
            var die=dice.RollD20(test.Bonus);
            check=new(test,die,die.IsNaturalTwenty || !die.IsNaturalOne && die.Total>=test.Dc);
        }
        Flags["social:stance:"+key]=stance;
        Flags["social:reacted:"+topic.Reaction.Id]="1";
        if(check is {Passed:false})
        {
            Modify(npc,new(-2,0,0));
            return "Bunu bana anlatan kişiye güveniyorum. Anlattığın hikâye pek tutmuyor.";
        }
        if(stance=="deny" && accurate && heard.Channel=="firstHand")
            return "Ben oradaydım. Gözümle gördüğümü inkâr edemem.";
        Modify(npc,topic.Reaction.RelationEffect);
        if(topic.Reaction.Effect is {Service:"inn-room",Percent: int discount} && accurate)
        {
            Flags["social:inn-discount"]=Math.Max(InnDiscount,discount).ToString();
            Flags["social:inn-until"]=(Now+24).ToString();
        }
        switch(stance)
        {
            case "confirm":
                if(accurate) Modify(npc,new(2,0,0));
                else Flags["social:lied:"+key]="1";
                return speaker.Confirm;
            case "deny" when accurate:
                Flags["social:obsolete:"+key]="1";
                return speaker.Deny;
            case "explain":
            case "deny":
                Learn(topic.Item,npc,heard with {Version=0,Source="player",Channel="face"});
                ResolveLie(id,npc);
                return stance=="explain" ? speaker.Explain : speaker.Deny;
            case "exploit":
                if(!accurate) Flags["social:lied:"+key]="1";
                return speaker.Exploit;
            default: throw new InvalidOperationException(stance);
        }
    }

    public int InnDiscount => int.TryParse(Flags.GetValueOrDefault("social:inn-until"),out int until) &&
        Now<until && int.TryParse(Flags.GetValueOrDefault("social:inn-discount"),out int pct) ? pct : 0;
}
