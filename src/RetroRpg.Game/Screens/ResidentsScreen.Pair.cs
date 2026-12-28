using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen
{
    private void PairLog(Partnership p)
    {
        var world=_session.Living;
        string status=world.Status(p.Id);
        List<(string,Action)> choices=[];
        _newsText="Henüz haber yok. Gün içinde yeniden uğra.";
        if(world.PairMeeting(p) is {} m)
        {
            _newsText=m.State switch
            {
                "asked"=>m.Job.Ask,
                "settled"=>world.Outcome(p.Id) switch {"coerced"=>p.Coerced,"funded"=>p.Funded,_=>p.Peace},
                "refused"=>m.Job.No,
                _=>m.Job.Done
            };
            choices.Add(($"{ShortName(p.A)} ve {ShortName(p.B)} · {m.Tie}",()=>
            {
                ReadMeeting(m);
                if(m.State=="settled")
                {
                    _newsText=p.Title+" · "+m.Tie;
                    _meeting=m with {Job=m.Job with {Done=world.Outcome(p.Id) switch
                        {"coerced"=>p.Coerced,"funded"=>p.Funded,_=>p.Peace}}};
                }
            }));
        }
        if(status is "offered" or "active")
        {
            string npc=status=="offered"?p.A:p.B;
            _newsText=status=="offered"?p.Offer:p.Reply;
            choices.Add(($"{p.Title} · {ShortName(npc)} ile konuş",()=>
            {
                _villageLog=false;
                _result="";
                Start(Partnership.People[npc]);
                PairTalk(p,npc);
            }));
        }
        choices.Add(("Bir saat bekle",()=>{_session.AdvanceHours(1);Host.Autosave();VillageLog();}));
        ShowChoices(choices,"HALKA DÖN",ListPeople);
    }

    private void AddPairChoice(List<(string,Action)> choices,string id)
    {
        if(!Partnership.All.TryGetValue(_town,out var p) || _session.Living.Evacuated(_town))return;
        string status=_session.Living.Status(p.Id);
        if(status=="offered" && id==p.A || status=="active" && id==p.B)
            choices.Add(("Görev · "+p.Title,()=>PairTalk(p,id)));
    }

    private void PairTalk(Partnership p,string id)
    {
        var world=_session.Living;
        _page=0;
        _result=p.Title;
        _newsText=_spokenNews=id==p.A?p.Offer:p.Reply;
        List<(string,Action)> choices=[];
        if(id==p.A)
            choices.Add(("Üstlen · "+ShortName(p.B)+" ile konuş",()=>
            {
                if(world.AcceptPair(p))Host.Autosave();
                _result="Günlüğe eklendi · "+ShortName(p.B)+" ile konuş";
                ShowChoices([],"SOHBETE DÖN",ReturnLocal);
            }));
        else
        {
            var contest=world.Contest(id);
            _result=world.Tried(p,"threat")?p.Title:contest.CanRoll?p.Title+" · Tehdit itibar düşürür":contest.BlockReason;
            var c=world.PairCheck(p);
            if(!world.Tried(p,"peace"))
                choices.Add(($"İkna {c.Minimum}+ · "+p.Reconcile,()=>Resolve("peace")));
            choices.Add(($"{LivingWorld.MaterialCost} altın · "+p.Pay,()=>Resolve("pay")));
            if(contest.CanRoll && !world.Tried(p,"threat"))
                choices.Add((contest.Label+" · "+p.Threaten,()=>CompanionObjectionScreen.Ask(Host,_session,Conscience.Threat,()=>Resolve("threat"))));
        }
        ShowChoices(choices,"SOHBETE DÖN",ReturnLocal);

        void Resolve(string action)
        {
            string line=world.ResolvePair(p,action,_dice,out var roll);
            Host.Autosave();
            if(roll!=null){StartNewsDie(roll,line,pair:true);return;}
            _newsText=_spokenNews=line;
            _result=world.Status(p.Id)=="completed"?"Ortaklık kuruldu · +15 TP · İtibar +4":p.Title;
            ShowChoices([],"SOHBETE DÖN",ReturnLocal);
        }
    }
}
