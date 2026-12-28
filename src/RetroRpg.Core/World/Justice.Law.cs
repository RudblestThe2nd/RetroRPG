using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Yetkiliyle yüzleşme, hapis ve ödül avcısı.
public sealed partial class Justice
{
    private int Bonus(BackgroundStat stat)=>WorldEncounter.CheckBonus(s.Player,stat);
    private static int Pay(CrimeCase[] cases)=>cases.Sum(c=>c.Fine+Owed(c));
    private int Reduced(CrimeCase[] cases)=>cases.Sum(c=>Math.Max(1,c.Fine*Law(c.Town).ReturnPercent/100));
    private static int Term(CrimeCase[] cases)=>Math.Clamp(Pay(cases)/2,12,72)/6*6;
    private string Short(int price)=>s.Player.Gold<price?$"{price-s.Player.Gold} altın eksik":"";

    // Ana hikâye beklerken, hücredeyken ve son yüzleşmeden sonraki bir gün boyunca kimse durdurmaz.
    public bool Confronts(string town)=>town!="" && Jail==null && s.Story.ActiveNodeId==null && !s.Story.IsFinished &&
        Now>=Number("crime:grace:"+town) && Wanted(town).Length>0 &&
        !StoryCatalog.CampaignEvents.Contains(StoryDirector.EventOnSearch(s,s.CurrentHex));
    private void Grace(string town)=>F["crime:grace:"+town]=(Now+GraceHours).ToString();

    public LawAct[] LawActs(string town,bool stopped)
    {
        var cases=Wanted(town);
        if(cases.Length==0)return [];
        var law=Law(town);
        int full=Pay(cases),reduced=Reduced(cases),bribe=4+cases.Sum(c=>c.Fine)*6/10;
        List<LawAct> acts=[new("pay",$"Hepsini öde · {full} altın",Short(full))];
        if(cases.Any(c=>Owed(c)>0))
        {
            int purse=cases.Where(c=>Owed(c)>0).Sum(c=>c.Gold);
            acts.Add(new("give",$"Malı ver, kalanı öde · {reduced+purse} altın",cases.All(c=>Owed(c)==0 || c.Gold>0 || GoodsOf(c)!=null)?Short(reduced+purse):"Mal sende değil"));
        }
        acts.Add(new("surrender",$"Teslim ol · {Term(cases)} saat"));
        bool argued=cases.All(c=>c.Argued);
        acts.Add(new("argue","Cezaya itiraz et",argued?"İtirazın dinlendi":"",new("İkna",Math.Max(Bonus(BackgroundStat.Charisma),Bonus(BackgroundStat.Intelligence)),
            12+Math.Min(4,2*cases.Max(c=>c.Witnesses.Count(w=>w.Spoken && w.View=="clear")))-(law.Hearing?3:0)-s.Factions.ArgueHelp)));
        acts.Add(new("bribe",law.Bribe?$"Rüşvet ver · {bribe} altın":"Rüşvet öner · burada hoş karşılanmaz",First(F.ContainsKey($"crime:bribe:{town}:{cases[^1].Id}")?"Bir kez denedin":"",law.Bribe?Short(bribe):""),
            law.Bribe?new("İkna",Bonus(BackgroundStat.Charisma),13):null));
        if(stopped)
        {
            if(Masked)acts.Add(new("slip","Yüzün örtülü, başını eğip geç",F.GetValueOrDefault("crime:slip:"+town)==Now.ToString()?"Dikkat çektin":"",new("Çeviklik",Stealth,13-s.Factions.EscapeHelp)));
            acts.Add(new("escape","Kaç","",new("Çeviklik",Stealth,12+s.Living.Settlement(town).Security/25-s.Factions.EscapeHelp)));
        }
        return [.. acts];
    }

    public LawResult ActLaw(string town,string act,bool stopped,IDiceRoller dice)
    {
        var option=LawActs(town,stopped).FirstOrDefault(x=>x.Id==act);
        if(option==null)return new("Açık hesabın kalmadı.");
        if(option.Block!="")return new(option.Block+".");
        var cases=Wanted(town);
        string seat=SeatLabel(town);
        switch(act)
        {
            case "pay":
                s.Player.Gold-=Pay(cases);
                foreach(var c in cases)
                {
                    if(GoodsOf(c) is { } bought)bought.StolenCase=0;
                    Close(c with { Settled=true },"paid");
                }
                return new($"{seat} parayı saydı, kaydın üstünü çizdi.");
            case "give":
                s.Player.Gold-=Reduced(cases);
                foreach(var c in cases)
                {
                    if(Owed(c)>0)Restore(c);
                    s.Living.ChangeReputation(c.Town,3);
                    Close(c with { Settled=true },"returned-late");
                }
                return new($"Mal sahibine gitti. {seat} cezanın kalanını aldı.");
            case "surrender": return Arrest(town,cases,0,"Ellerini uzattın.");
            case "argue":
            {
                var roll=LivingWorld.Check(option.Check!,dice);
                foreach(var c in cases)Store(c with { Argued=true,Fine=roll.Passed?Math.Max(1,c.Fine/2):c.Fine });
                return new(roll.Passed?"İtirazın yerinde bulundu. Ceza yarıya indi.":"İtirazın dinlendi. Ceza değişmedi.",roll);
            }
            case "bribe":
            {
                F[$"crime:bribe:{town}:{cases[^1].Id}"]="1";
                if(!Law(town).Bribe)return new(LawNow(town).BribeLine+" Ceza değişmedi.");
                var roll=LivingWorld.Check(option.Check!,dice);
                if(!roll.Passed)
                {
                    foreach(var c in cases)Store(c with { Fine=c.Fine+Math.Max(1,c.Fine/4) });
                    return new("Paran geri itildi. Teklifin cezaya eklendi.",roll);
                }
                s.Player.Gold-=4+cases.Sum(c=>c.Fine)*6/10;
                foreach(var c in cases)Close(c with { Settled=true },"bribed");
                return new("Kâğıt masadan kayboldu. Kimse bir şey sormadı.",roll);
            }
            case "slip":
            {
                var roll=LivingWorld.Check(option.Check!,dice);
                if(roll.Passed)Grace(town); else F["crime:slip:"+town]=Now.ToString();
                return new(roll.Passed?"Yüzüne bakmadılar. Hesabın hâlâ açık.":"“Dur bakalım. Yüzünü aç.”",roll);
            }
            default:
            {
                var roll=LivingWorld.Check(option.Check!,dice);
                Grace(town);
                if(!roll.Passed)return Arrest(town,cases,12,"Kaçamadın.") with { Roll=roll };
                foreach(var c in cases)Store(c with { Escapes=c.Escapes+1,Fine=c.Fine+(c.Escapes<2?4:0) });
                return new("Kalabalığın arasından çıktın. Kaçışın cezaya yazıldı.",roll);
            }
        }
    }

    // Henüz teşhis edilmemiş ya da haksız olaylar için yerleşimde yapılabilecekler.
    public LawAct[] CaseActs(int id)
    {
        var c=Case(id);
        List<LawAct> acts=[];
        if(c.Stage is CrimeStage.Closed or CrimeStage.Named)return [];
        int dc=Law(c.Town).Hearing?9:12;
        if(c.Innocent)acts.Add(new("bag","Heybeni aç",""));
        else if(Owed(c)>0)acts.Add(new("return",c.Gold>0?$"{c.Gold} altını geri bırak":"Malı yerine koy",HasGoods(c)?"":"Mal sende değil"));
        if(c.Stage==CrimeStage.Disputed)acts.Add(new("argue","İfadelerin çeliştiğini göster",c.Argued?"İtirazın dinlendi":"",
            new("İkna",Math.Max(Bonus(BackgroundStat.Charisma),Bonus(BackgroundStat.Intelligence)),dc)));
        if(c.Stage==CrimeStage.Misnamed)acts.Add(new("clue","Suçsuzu aklayan bir iz bırak",c.Argued?"Bir kez denedin":"",new("Zekâ",Bonus(BackgroundStat.Intelligence),12)));
        if(!c.Innocent && c.Stage!=CrimeStage.Hidden)acts.Add(new("confess","Doğruyu söyle · ceza yarıya iner"));
        return [.. acts];
    }

    public LawResult ActCase(int id,string act,IDiceRoller dice)
    {
        var option=CaseActs(id).FirstOrDefault(x=>x.Id==act);
        var c=Case(id);
        if(option==null)return new("Bu hesap değişti.",null,id);
        if(option.Block!="")return new(option.Block+".",null,id);
        switch(act)
        {
            case "return": return GiveBack(id);
            case "bag":
                var found=Cases.Where(x=>x.Town==c.Town && x.Stage is not (CrimeStage.Closed or CrimeStage.Named) && !x.Innocent && x.Gold==0 && GoodsOf(x)!=null).ToArray();
                Close(c,"cleared");
                foreach(var x in found)Store(Name(x));
                return new(found.Length>0?"Kantar taşı çıkmadı. Ama heybende bu köyün başka malı vardı."
                    :"Heybende kantar taşı yok. Tilda çuvalı kaldırdı, taş altındaydı. “Bir çuvalmış. Yarım çuval özür dilerim.”",null,id);
            case "confess":
                s.Living.RecordConfession(c.Id,c.Town);
                Store(Name(c,true));
                return new("Doğruyu söyledin. "+(c.Stage==CrimeStage.Misnamed?NameOf(c.Witnesses.First(w=>w.View=="wrong").Suspect)+" serbest kaldı. ":"")+"Cezan yarıya indi.",null,id);
        }
        var roll=LivingWorld.Check(option.Check!,dice);
        if(!roll.Passed)Store(c with { Argued=true });
        else if(c.Innocent)Close(c,"cleared");
        else Store(c with { Argued=true,Stage=CrimeStage.Found,Dropped=true });
        return new(roll.Passed?act=="clue"?"İz bulundu. Suçsuz kişi aklandı, yapan yine bilinmiyor.":"İki ifade birbirini tutmadı. Şüphe kalktı."
            :act=="clue"?"Kimse izi fark etmedi.":"Söylediklerin yetmedi. Şüphe sürüyor.",roll,id);
    }

    public JailTerm? Jail=>F.TryGetValue("crime:jail",out var raw)?JsonSerializer.Deserialize<JailTerm>(raw):null;
    private void Store(JailTerm? term) { if(term==null)F.Remove("crime:jail"); else F["crime:jail"]=JsonSerializer.Serialize(term); }

    private LawResult Arrest(string town,CrimeCase[] cases,int extra,string line)
    {
        foreach(var c in cases)
        {
            // Üstünde çıkan mal sahibine döner. Harcanan altın süreye sayılır, eksiye düşülmez.
            if(c.Gold==0 && Owed(c)>0)Restore(c);
            Store(c with { Settled=true });
        }
        // Hücreye giren kampını geride bırakır.
        s.Camp.End();
        Store(new JailTerm(town,Now,Now+Term(cases)+extra,cases.Select(c=>c.Id).ToArray()));
        return new($"{line} {Law(town).Cell} seni bekliyor. Süre {Jail!.Until-Now} saat.");
    }

    public LawAct[] JailActs()
    {
        if(Jail is not { } term)return [];
        int left=Math.Max(0,term.Until-Now),half=(left+1)/2;
        return [
            new("wait",left==0?"Dışarı çık":$"Süreni bekle · {left} saat"),
            new("work",$"{Law(term.Town).Labour} · {half} saat, −4 can",left==0?"Süren doldu":s.Player.Health<=4?"Bunun için gücün yok":""),
            new("break","Kilidi zorla",left==0?"Süren doldu":term.Tried?"Kilidi değiştirdiler":"",new("Çeviklik",Stealth,15-(HasPicks?3:0)))
        ];
    }

    public LawResult ActJail(string act,IDiceRoller dice)
    {
        if(Jail is not { } term)return new("Serbestsin.");
        var option=JailActs().Single(x=>x.Id==act);
        if(option.Block!="")return new(option.Block+".");
        int left=Math.Max(0,term.Until-Now);
        if(act=="break")
        {
            var roll=LivingWorld.Check(option.Check!,dice);
            if(!roll.Passed)
            {
                Store(term with { Tried=true,Until=term.Until+12 });
                return new("Anahtar sesi yaklaştı. Süren 12 saat uzadı.",roll);
            }
            Store((JailTerm?)null);
            foreach(int id in term.Cases)if(Case(id) is { Stage:CrimeStage.Named } c)Store(c with { Fine=c.Fine+6,Escapes=c.Escapes+1 });
            Grace(term.Town);
            return new("Kapı açıldı. Dışarıdasın, ama aranman sürüyor.",roll);
        }
        int hours=act=="work"?(left+1)/2:left;
        if(act=="work")s.Player.ReceiveDamage(4);
        s.AdvanceHours(hours);
        foreach(int id in term.Cases)if(Case(id) is { Stage:CrimeStage.Named } c)Close(c,"served");
        Store((JailTerm?)null);
        Grace(term.Town);
        return new($"Süren doldu. {hours} saat geçti. Kaydın kapandı.");
    }

    // Avcı yalnız büyük ve ilanı dolaşan bir ceza için gelir, her kayıtta en çok iki kez.
    public int? Hunter=>int.TryParse(F.GetValueOrDefault("crime:hunter"),out int id) && F.ContainsKey(Key+id) && Case(id).Stage==CrimeStage.Named?id:null;
    private CrimeCase? Huntable=>Jail!=null || s.Story.ActiveNodeId!=null || s.Story.IsFinished || s.Map.Get(s.CurrentHex) is not { IsForcedCombat:false,Biome:not Biome.Corrupted }?null:
        Cases.FirstOrDefault(c=>c.Stage==CrimeStage.Named && c.Fine>=20 && Now-c.NamedHour>=48 && c.Hunted<2 && (c.HuntHour<0 || Now-c.HuntHour>=96));
    internal bool HunterDue=>Hunter!=null || Huntable!=null;
    public bool MeetHunter()
    {
        if(Hunter!=null)return true;
        if(Huntable is not { } c)return false;
        F["crime:hunter"]=c.Id.ToString();
        Store(c with { Hunted=c.Hunted+1,HuntHour=Now });
        return true;
    }
    private void HunterGone()=>F.Remove("crime:hunter");
    private PowerContest HunterPower=>new(s.Living.OverallPower,18);

    public LawAct[] HunterActs()
    {
        if(Hunter is not int id)return [];
        var c=Case(id);
        int price=c.Fine+Owed(c)+6;
        return [
            new("pay",$"Cezayı ve payını öde · {price} altın",Short(price)),
            new("surrender",$"Onunla git · {Term([c])} saat"),
            new("persuade","Bir gün iste","",new("İkna",Bonus(BackgroundStat.Charisma),14)),
            new("threat","Gözdağı ver","",HunterPower.Check),
            new("fight","Dövüş")
        ];
    }

    public LawResult ActHunter(string act,IDiceRoller dice)
    {
        if(Hunter is not int id)return new("Avcı gitti.");
        var c=Case(id);
        var option=HunterActs().Single(x=>x.Id==act);
        if(option.Block!="")return new(option.Block+".");
        if(act=="pay")
        {
            s.Player.Gold-=c.Fine+Owed(c)+6;
            if(GoodsOf(c) is { } bought)bought.StolenCase=0;
            Close(c with { Settled=true },"paid");
            HunterGone();
            return new("Avcı kâğıdı yırttı, yarısını sana verdi.");
        }
        if(act=="surrender")
        {
            string town=Seat(c.Town);
            HunterGone();
            if(s.Living.Home(town) is { } home)s.PlaceAt(home);
            return Arrest(town,[Case(id)],0,"Avcı seni kapıya kadar götürdü.");
        }
        if(option.Check is not { } check)return new("Avcı silahını çekti.");
        var roll=LivingWorld.Check(check,dice);
        // Başarısız sözün bedeli dövüş ya da teslimdir. Aynı sözü yeniden denemek için avcı beklemez.
        if(roll.Passed)HunterGone();
        else F["crime:hunter:tried"]=id+":"+c.Hunted;
        return new(roll.Passed?act=="threat"?"Avcı kâğıdı katladı. “Bu paraya değmez.”":"Avcı güneşe baktı. “Yarın bu yoldan geçmem.”":"Avcı yolu bırakmadı.",roll);
    }
    public bool HunterRefused=>Hunter is int id && F.GetValueOrDefault("crime:hunter:tried")==id+":"+Case(id).Hunted;

    public LocalBattle? HunterBattle()
    {
        if(Hunter is not int id)return null;
        bool done=false;
        return new("hunter:"+id,["highway-bandit"],"",100,true,won=>
        {
            if(done)return;
            done=true;
            HunterGone();
            if(won && Case(id) is { Stage:CrimeStage.Named } c)Store(c with { Hunted=2,Fine=c.Fine+6 });
        });
    }
}

public sealed partial class LivingWorld
{
    // Tanığa yapılan tehdit, öteki tehditlerle aynı korku ve ilişki kaydına bir kez girer.
    internal NewsRoll? PressWitness(string town,string npc,IDiceRoller dice)=>Pressure(town,npc,dice);
    internal void RecordConfession(int id,string town)=>
        Record("confess:"+id,new(town,Now,Now+LocalNewsHours,0,4,"Doğruyu söyledi",[]));
    internal string ShopTown(string location)=>location.StartsWith("stall:")?"":Market(location);
    internal HexCoordinate? Home(string town)=>TownHexes.TryGetValue(town,out var hex)?hex:null;
    public string TownAt(HexCoordinate hex)=>TownHexes.FirstOrDefault(x=>x.Value==hex).Key ?? "";
    public const string HunterVisualId = "enemy.justice.bounty-hunter";
    internal static BiomeEnemyNpc CreateHunter(EnemyDefinition definition,int level)
    {
        var npc=EnemyCatalog.Create(definition);
        return new("Ödül Avcısı",HunterVisualId,npc.MaxHealth+3*level,npc.BaseArmorClass,npc.Class,0,definition.Biome) { Weapon=npc.Weapon,Behavior=npc.Behavior,Traits=EnemyTraits.Armed };
    }
}

public sealed partial class SocialNews
{
    internal void Blame(string npc)=>Modify(npc,new(-10,-4,0));
}
