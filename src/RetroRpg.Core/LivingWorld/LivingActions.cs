using System.Text.Json;
using J = System.Text.Json.JsonElement;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Characters;

namespace RetroRpg.Core.World;

public sealed partial class LivingWorld
{
    public EnemyDefinition? ResolveEnemy(EnemyCatalog enemies,string id)
    {
        var proposal=db.Enemies.GetValueOrDefault(id);
        string asset=proposal.Exists()?proposal.Str("visualAssetId"):id;
        if (proposal.Exists() && Enum.TryParse<RetroRpg.Core.Common.Biome>(proposal.Str("biome"),true,out var biome))
            return new EnemyDefinition(asset.Split('.').Last(), biome, proposal.Str("name"), "elite", proposal.Str("classId"))
            {
                IdleArt=proposal.Str("idleArtRef"),
                AttackArt=proposal.Str("attackArtRef"),
                Traits=Enum.TryParse<EnemyTraits>(proposal.Str("traits"),out var traits)?traits:EnemyTraits.None
            };
        return enemies.Enemies.FirstOrDefault(e=>e.Id==asset);
    }

    public EnemyNpc CreateEnemy(LocalBattle fight,string id,EnemyDefinition definition)
    {
        if(fight.QuestId.StartsWith("rival:",StringComparison.Ordinal))return CreateRival(definition);
        if(fight.QuestId.StartsWith("hunter:",StringComparison.Ordinal))return CreateHunter(definition,s.Player.Level);
        EnemyNpc npc=EnemyCatalog.Create(definition);
        if(db.Enemies.TryGetValue(id,out var proposal))
        {
            int hp=Math.Min(proposal.Num("healthCap"),proposal.Num("healthBase")+proposal.Num("healthPerLevel")*s.Player.Level);
            var job=ClassCatalog.All.FirstOrDefault(c=>c.Id==proposal.Str("classId")) ?? npc.Class;
            npc=new BiomeEnemyNpc(proposal.Str("name"),proposal.Str("visualAssetId"),hp,proposal.Num("armorClass"),
                job,proposal.Num("rewardGold"),definition.Biome) { Weapon=npc.Weapon,Behavior=npc.Behavior,Traits=definition.Traits };
        }
        if(id==fight.Boss) npc.ReceiveDamage(npc.Health-Math.Max(1,npc.Health*fight.HealthPercent/100));
        return npc;
    }
    public int BattleGold(string questId,int reward)
    {
        if(questId.StartsWith("hunter:",StringComparison.Ordinal))return 0;
        if(questId.StartsWith("guild:",StringComparison.Ordinal))return 0;
        if(questId.StartsWith("camp:",StringComparison.Ordinal))return Math.Clamp(reward,0,12);
        int cap=db.Quests.GetValueOrDefault(questId).Str("size")=="major"?60:25;
        string key=questId+":budget:gold";
        int granted=Math.Clamp(reward,0,Math.Max(0,cap-Number(key)));
        Set(key,Number(key)+granted);
        return granted;
    }

    void Pay(J cost)
    {
        s.Player.Gold-=cost.Num("gold");
        foreach(var i in cost.List("items"))
        {
            string item=i.Str("itemId");
            int count=i.Num("count");
            int virtualCount=Math.Min(count,Number("item:"+item));
            if(virtualCount>0) Set("item:"+item,Number("item:"+item)-virtualCount);
            foreach(var match in Items(item).Take(count-virtualCount).ToArray()) s.Player.Inventory.Remove(match);
        }
    }

    bool Check(J check,IDiceRoller dice,out string result)
    {
        result="";
        if(!check.Exists()) return true;
        var roll=dice.RollD20(WorldEncounter.CheckBonus(s.Player,check.Str("stat")));
        bool ok=roll.IsNaturalTwenty || !roll.IsNaturalOne && roll.Total>=check.Num("dc");
        result=$"{WorldEncounter.CheckName(check.Str("stat"))} · Zar {roll.RawValue}{(roll.Bonus==0?"":roll.Bonus.ToString(" + #; − #"))} = {roll.Total}, gereken {check.Num("dc")} · {(ok?"Başarılı":"Başarısız")}\n";
        return ok;
    }

    public string Abandon(string id)
    {
        if(id.StartsWith("living-pair-") && Status(id)=="active")
        {
            Set(id+":status","offered");
            return "Arabuluculuğu bıraktın. İstersen daha sonra geri dön.";
        }
        if(id==LedgerId && LedgerStatus=="active")
        {
            Set(id+":status","failed");
            Set(id+":journal","Tilda’nın hesabını araştırmayı bıraktın.");
            return Get(id+":journal");
        }
        if(Status(id)!="active" || !db.Quests.TryGetValue(id,out var q)) return "";
        Finish(q,q.Str("abandonOutcomeId"));
        FlushTime();
        return Get(id+":journal");
    }

    public LocalTopic Choose(LocalTopic topic,string town,string npc,string choice,IDiceRoller dice,
        bool confirmed=false,Func<LocalBattle,bool>? battle=null)
    {
        string id=topic.Id;
        var current=Topics(town,npc).FirstOrDefault(t=>t.Id==id);
        if(current==null || current.Dialogue!=topic.Dialogue || topic.Dialogue=="" && current!=topic)
            throw new InvalidOperationException("Artık bu aşamada değilsin.");
        var selected=Choices(topic,town,npc).Single(x=>x.Id==choice);
        if(selected.Reason!="" || selected.Warning!="" && !confirmed) throw new InvalidOperationException("Seçim kapalı.");
        if(topic.Node=="travel" && topic.Dialogue=="")
        {
            string place=db.Quests[id].Find("stages",Get(id+":stage")).Str("placeId");
            Set(id+":visit",place);
            s.AdvanceHours(db.Places[place].Num("hoursFromAnchor"));
            return Topics(town,npc).FirstOrDefault(t=>t.Id==id) ?? new("",topic.Title,Get(id+":journal"));
        }
        if(topic.Dialogue!="")
        {
            var data=db.Dialogues[topic.Dialogue];
            var action=data.Find("nodes",topic.Node).Find("choices",choice);
            if(action.Str("action")=="none") return Node(id,topic.Title,data,action.Str("nextNodeId"));
            if(action.Str("action")=="leave") return new("","","");
            if(action.Str("action")=="redeem")
            {
                var remedy=db.Quests[id].At("redemption");
                Pay(remedy.At("cost"));
                Set(id+":redeemed",1);
                Apply(id,remedy);
                FlushTime();
                return new("",topic.Title,"Telafi için verdiğin sözü tuttun.");
            }
        }
        if(Status(id)=="offered")
        {
            Begin(db.Quests[id]);
            return new("",topic.Title,Get(id+":journal"));
        }
        J option=Options(id,town,npc).Single(x=>x.Id()==choice);
        string key=id+":used:"+choice;
        void Commit()
        {
            Pay(option.At("cost"));
            Set(key,Number(key)+1);
            Set(key+":retry",Now+option.Num("retryAfterHours"));
        }
        string Resolve(bool passed)
        {
            var branch=option.At(passed?"success":"failure");
            Apply(id,branch);
            if(db.Conflicts.ContainsKey(id))
            {
                if(Status(id)=="open" && passed)
                {
                    Set(id+":status",option.Str("next"));
                    Set(id+":next",Now+db.Conflicts[id].Num("reopenAfterHours"));
                }
            }
            else if(branch.Str("outcomeId")!="") Finish(db.Quests[id],branch.Str("outcomeId"));
            else Move(db.Quests[id],branch.Str("nextStageId"));
            FlushTime();
            Tick(town);
            return branch.Str("text");
        }
        var fight=option.At("combat");
        if(fight.Exists())
        {
            int hp=100-Math.Min(60,fight.List("weakenedBy").Where(x=>Match(x,town)).Sum(x=>x.Num("healthPercent")));
            var ids=fight.List("enemyIds").Select(x=>x.GetString()!).ToList();
            if(fight.Str("bossId") is {Length:>0} boss && !ids.Contains(boss)) ids.Add(boss);
            bool done=false;
            LocalBattle? started=null;
            void End(bool won)
            {
                if(done) return;
                done=true;
                string end=Resolve(won);
                started!.After=new("",Summary(topic),end);
                started.Town=town;
                if(won && !started.DrivenOff)RespectFight(id,town,choice,ids.ToArray());
            }
            started=new(id,ids.ToArray(),fight.Str("bossId"),Math.Clamp(hp,1,100),fight.Yes("fleeAllowed"),End);
            if(battle==null || !battle(started))
                return new("",topic.Title,"Bu karşılaşma henüz hazır değil.");
            Commit();
            return new("combat","","");
        }
        Commit();
        bool passed=Check(option.At("check"),dice,out string roll);
        string text=roll+Resolve(passed);
        return new("",Summary(topic),text);
    }

    // Görev bittiyse başlığın yerine sonucu ve elde edilenleri yazar.
    string Summary(LocalTopic topic)
    {
        if(!db.Quests.TryGetValue(topic.Id,out var q) || Status(topic.Id)=="active")return topic.Title;
        var end=q.Find("outcomes",Outcome(topic.Id));
        if(!end.Exists())return topic.Title;
        var effects=end.List("effects").ToArray();
        int gold=effects.Where(x=>x.Str("type")=="changeGold").Sum(x=>x.Num("amount"));
        List<string> parts=[end.Str("result") switch {"success"=>"Görev tamamlandı","partial"=>"Görev eksik tamamlandı",_=>"Görev başarısız"}];
        if(gold>0)parts.Add($"+{gold} altın");
        foreach(var x in effects.Where(x=>x.Str("type")=="giveItem"))
            parts.Add((x.Num("count",1)>1?x.Num("count")+" ":"")+(Products.GetValueOrDefault(x.Str("itemId"))?.Name??"Eşya"));
        if(effects.Any(x=>x.Str("type")=="grantDiscount"))parts.Add("Çarşıda indirim");
        return string.Join(" · ",parts);
    }
}
