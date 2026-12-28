using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;

namespace RetroRpg.Core.World;

// Her grubun kendi işi: yük, el çabukluğu, sözleşme ve nöbet, ölçüm ve bellek, iz ve sabır, mektup ve tartışma, güreş ve sınır.
public sealed partial class Factions
{
    public const string CrateName="Mühürlü Sandık", CrateKey="guild:crate";
    private QuestItem? Crate=>s.Player.Inventory.Items.OfType<QuestItem>().FirstOrDefault(x=>x.QuestKey==CrateKey);
    private string CrateEnd=>F.GetValueOrDefault("guild:crate:end","");
    // Sandık teslim edilmediyse ve oyuncuda değilse hâlâ gümrüktedir. Geri verilen ya da el konulan sandık da oraya döner.
    private bool CrateFree=>CrateEnd=="" && Crate==null;
    private NewsCheck Check(string skill,BackgroundStat stat,int dc,int extra=0)=>new(skill,WorldEncounter.CheckBonus(s.Player,stat)+extra,dc);
    private static readonly (string Tell,string Move)[] Holds=[("Sol omzu düştü.","side"),("Soluğunu tuttu.","back"),("Gözü ayağına indi.","in")];
    private int Hold(GuildState n)=>Draw($"güreş{n.Wait}:{n.Count}",3);

    private void TakeCrate(string how)
    {
        var crate=new QuestItem(CrateName,CrateKey);
        F["guild:crate:how"]=how;
        if(how!="paper")
        {
            crate.StolenCase=s.Justice.RecordCargo(CrateName,20,how=="seen");
            F["guild:crate:case"]=crate.StolenCase.ToString();
        }
        s.Player.Inventory.Add(crate);
    }
    private bool Deliver(string to)
    {
        if(Crate is not { } crate || CrateEnd!="")return false;
        s.Player.Inventory.Remove(crate);
        F["guild:crate:end"]=to;
        string how=F.GetValueOrDefault("guild:crate:how","");
        if(to=="merchants" && how!="paper")s.Justice.SettleCargo(Number("guild:crate:case"));
        // Kâğıtla alınan sandığın imzası limanda kalır. Kâğıtsız ve görülmeden alınanı kimseye bağlayan bir iz yoktur.
        if(to=="thieves" && how=="paper")Send("crate","port","merchants",-25,"Loncanın sandığını imzayla aldın ama teslim etmedin.");
        return true;
    }

    private string EntryLine(string id,GuildState n)=>id switch
    {
        "merchants" or "thieves"=>Crate!=null?T(id,"carry"):CrateEnd!="" && CrateEnd!=id?T(id,"lost"):T(id,"entry")+"\n"+T(id,"wait"),
        "mercs"=>n.Data=="cleared"?T(id,"cleared"):T(id,"entry")+"\n"+T(id,"wait"),
        "academy"=>Measures(n) is { Bridge:>=0,Mill:>=0 } m?$"Köprü {m.Bridge:00}.00, değirmen {m.Mill:00}.00.\n"+(Math.Abs(m.Bridge-m.Mill)<=1?"“İki ölçümü de yapmışsın. Ver, hesaplayayım.”":T(id,"mismatch")):T(id,"entry")+"\n"+T(id,"wait"),
        "hunters"=>n.Data.Length>=2?"“İzlere baktın. Sence ne olmuş?”\n"+Clues(n):T(id,"entry")+"\n"+T(id,"wait"),
        "imperials"=>n.Data.Contains("birch") && n.Data.Contains("greenford")?"“İki mektuptan da haber var mı? Anlat.”":T(id,"entry")+"\n"+(n.Data==""?T(id,"wait"):"“Bir mektup daha kaldı.”"),
        _=>n.Count==0?T(id,"entry"):$"{n.Count}. deneme. Kazandığın: {n.Data.Length}. {Holds[Hold(n)].Tell}"
    };
    private static string Clues(GuildState n)=>string.Join(" ",new[]{('g',"Otlar ortadan dışarıya doğru yatmış."),('t',"Taşlar kararmış ama erimemiş."),('k',"Kükürt kokusu yok.")}.Where(x=>n.Data.Contains(x.Item1)).Select(x=>x.Item2));
    private static (int Bridge,int Mill) Measures(GuildState n)
    {
        int Read(char key) { int i=n.Data.IndexOf(key); return i<0?-1:int.Parse(n.Data.Substring(i+1,2)); }
        return (Read('b'),Read('m'));
    }

    private LawAct[] EntryActs(string id,GuildState n)
    {
        switch(id)
        {
            case "merchants":
                return CrateEnd=="thieves"?[new("labour","Yük taşı · 12 saat")]:
                    [new("deliver","Sandığı teslim et · "+(F.ContainsKey("guild:crate:open")?"mührü kırık, 6 altın":"12 altın"),Crate==null?"Sandık sende değil":""),Peek()];
            case "thieves":
                if(CrateEnd=="merchants")return [new("labour","İskeleyi gözle · 6 saat")];
                return Crate!=null?[new("deliver","Sandığı fenerin altına koy · 8 altın"),Peek()]:
                    [new("steal","Gümrükten sandığı al · suç, görülürsen dosya açılır","",Check("Çeviklik",BackgroundStat.Dexterity,13,s.Player.Class.Id=="rogue"?2:0))];
            case "mercs": return [new("report","Yolun açıldığını bildir · 15 altın",n.Data=="cleared"?"":"Yol hâlâ kapalı")];
            case "academy":
            {
                var m=Measures(n);
                return [new("submit","Ölçümleri ver",m.Bridge<0 || m.Mill<0?"İki ölçüm gerek":Math.Abs(m.Bridge-m.Mill)>1?"Saatler tutmuyor":"")];
            }
            case "hunters":
            {
                string few=n.Data.Length<2?"Önce en az iki işarete bak":Waiting(n);
                return [new("say:dragon","“Bir ejderha yakmış.”",few),new("say:lightning","“Yıldırım düşmüş.”",few),new("say:camp","“Biri ateşi söndürmemiş.”",few)];
            }
            case "imperials": return [new("report","Mektupları anlat",n.Data.Contains("birch") && n.Data.Contains("greenford")?"":"Verilmemiş mektup var")];
            default:
                return n.Wait>Now?[new("ring","Yeniden çembere gir",Waiting(n))]:n.Count==0 && n.Data==""?[new("ring","Çembere gir · her kaybettiğin deneme −2 CAN",s.Player.Health*2<s.Player.MaxHealth?"Önce iyileş":"")]:
                    [new("side","Yana kay"),new("back","Geri çekil"),new("in","İçeri gir")];
        }
    }
    private LawAct Peek()=>new("peek","Sandığın mührünü kır, içine bak",Crate==null?"Sandık sende değil":F.ContainsKey("guild:crate:open")?"Mühür zaten kırık":"");

    private GuildResult EntryAct(string id,string act,LawAct option,IDiceRoller dice)
    {
        var n=State(id);
        switch(act)
        {
            case "peek":
                F["guild:crate:open"]="1";
                return new("Mührü kırdın. İçinde kırk şişe ateş düşürücü ilaç var. Şişelerin fiyatı iki kez yazılmış, ikincisi çok daha yüksek.");
            case "steal":
            {
                var roll=LivingWorld.Check(option.Check!,dice);
                TakeCrate(roll.Passed?"dark":"seen");
                return new(roll.Passed?"Sandığı aldın. Kimse seni görmedi.":"Sandığı aldın ama gişenin camında bir yüz belirdi. Cora Vael seni gördü.",roll);
            }
            case "deliver":
                return !Deliver(id)?new("Sandık sende değil."):Enter(id,id=="thieves"?8:F.ContainsKey("guild:crate:open")?6:12);
            case "labour":
                s.AdvanceHours(id=="merchants"?12:6);
                return Enter(id,0,id=="merchants"?"On iki saat boyunca kırk çuval taşıdın. Sırtın ağrıyor.":"Altı saat iskeleyi gözledin. Bir kaptan, iki sarhoş ve bir kedi geçti. Hepsini anlattın.");
            case "report" when id=="mercs": return Enter(id,15);
            case "report": return Enter(id,0,n.Data.Contains("door")?T(id,"doored"):"");
            case "submit": return Enter(id,0);
            case "say:lightning": return Enter(id,0);
            case "say:dragon": case "say:camp":
                Change(id,-5,"Görmediğin bir şeyi görmüş gibi anlattın.");
                Store(State(id) with { Wait=Now+TrialHours });
                return new(T(id,"wrong"));
            case "ring":
                Store(n with { Count=1,Data="",Wait=0 });
                return new("Çembere girdin. Çavuş karşına geçti, elleri hazır.");
        }
        // Güreş: söylenen kural doğru okunursa tutuş kazanılır. Üç tutuşun ikisi yeter.
        bool won=Holds[Hold(n)].Move==act;
        if(!won)s.Player.ReceiveDamage(Math.Min(2,s.Player.Health-1));
        n=n with { Count=n.Count+1,Data=won?n.Data+"+":n.Data };
        if(n.Count<=3) { Store(n); return new(won?"Doğru yaptın. Çavuş bir adım geriledi.":"Yanlış hamle. Yere düştün. −2 CAN."); }
        if(n.Data.Length>=2)return Enter(id,0);
        Store(n with { Count=0,Data="",Wait=Now+12 });
        return new(T(id,"lostRing"));
    }

    // ---- Yoldaki ve uzak yerleşimdeki basamaklar ----
    public string SiteLine(GuildPlace p)
    {
        var n=State(p.Id);
        return p.Title switch
        {
            "Gümrükteki sandık"=>s.Hour is >=6 and <20?"Gişedeki memur sana mühürlü sandığı gösteriyor. “Kâğıdınız tamam. Şuraya imza atın, sandığı alın.”":"Gişe kapalı. Memur sabah altıda geliyor.",
            "Merrin’in mektubu"=>"Merrin tezgâhının başında kaşık oyuyor. Zarfı görünce bıçağını bırakıyor.",
            "Zarek’in mektubu"=>"Zarek hanın köşesinde oturuyor. Zarfın üstündeki mührü görünce yüzü asılıyor.",
            "Devrik araba" or "Yanık yamaç" or "Sınır taşı"=>T(p.Id,n.Data=="talked"?"moved":"site"),
            "Kartal yuvası"=>n.Count switch { 0=>T(p.Id,"nest"),1=>"Yuvadan küçük bir baş çıktı. Gagası başından büyük.",2=>"Büyük kartal uzakta dönüp duruyor. Seni gördü, yuvaya inmiyor.",_=>"" },
            _=>$"Elinde dört karışlık bir çubuk var. {(s.Hour is >=7 and <18?"Güneş var, gölge belirgin.":"Güneş yok, gölge de yok. Gündüz gelmelisin.")}"
        };
    }

    public LawAct[] SiteActs(GuildPlace p)
    {
        var n=State(p.Id);
        string tried=n.Wait>Now?$"{n.Wait-Now} saat sonra yeniden dene":"";
        return p.Title switch
        {
            "Gümrükteki sandık"=>[new("take","İmzala, sandığı al · adın kayda geçer",s.Hour is >=6 and <20?"":"Gişe kapalı")],
            "Merrin’in mektubu"=>[new("give","Mektubu ver")],
            "Zarek’in mektubu"=>[new("back","Mektubu geri götür"),new("door","İstemese de kapısına bırak · başkası bulabilir")],
            "Devrik araba"=>[new("fight","Dövüş"),new("talk","Yolu bırakmasını iste",tried,Check("İkna",BackgroundStat.Charisma,13)),new("threat","Tehdit et",tried,new PowerContest(s.Living.OverallPower,16).Check)],
            "Yanık yamaç"=>[new("g","Otların yönüne bak",n.Data.Contains('g')?"Baktın":""),new("t","Taşları yokla",n.Data.Contains('t')?"Baktın":""),new("k","Havayı kokla",n.Data.Contains('k')?"Baktın":"")],
            "Kartal yuvası"=>[new("wait","Kıpırdamadan bekle · 1 saat"),new("shoot","Yayını ger")],
            "Sınır taşı"=>n.Data=="talked" || n.Data=="struck"?[new("lift","Taşı yerine geri taşı · zar tutmazsa 3 saat ve −2 CAN","",Check("Güç",BackgroundStat.Strength,13))]:
                [new("calm","Onu sakinleştir, derdini sor"),new("strike","Yakasından tut, kenara çek")],
            _=>[new("measure","Gölgeyi ölç",s.Hour is >=7 and <18?"":"Gölge yok")]
        };
    }

    public LocalBattle? SiteBattle(GuildPlace p)
    {
        if(p.Title!="Devrik araba" || State(p.Id).Data=="cleared")return null;
        bool done=false;
        return new("guild:raider",["plains-raider"],"",100,true,won=>
        {
            if(done)return;
            done=true;
            var n=State("mercs");
            if(n is not { Status:"candidate",Step:"entry" } || n.Data=="cleared")return;
            if(won)Store(n with { Data="cleared" });
            else if(F.TryAdd("guild:rule:mercs:fled","1"))Change("mercs",-3,"Yolu kesen hayduttan kaçtın.");
        });
    }

    public GuildResult ActSite(GuildPlace asked,string act,IDiceRoller dice)
    {
        if(Places(asked.Id).FirstOrDefault(x=>x.Title==asked.Title) is not { } p || SiteActs(p).FirstOrDefault(x=>x.Id==act) is not { } option)return new("Burada yapacak bir şey kalmadı.");
        if(option.Block!="")return new(option.Block+".");
        var n=State(p.Id);
        NewsRoll? roll=option.Check is { } check?LivingWorld.Check(check,dice):null;
        switch(act)
        {
            case "take": TakeCrate("paper"); return new("İmzaladın, sandığı aldın. Beklediğinden ağır, içinden cam sesi geliyor.");
            case "give": Store(n with { Data=n.Data+"birch " }); return new(T(p.Id,"birch"));
            case "back": Store(n with { Data=n.Data+"greenford " }); return new(T(p.Id,"greenford"));
            case "door":
                Store(n with { Data=n.Data+"greenford door " });
                Send("letter","greenford","town:citadel",-4,"Zarek’in kapısına bıraktığın mektubu nöbetçiler buldu.");
                return new("Zarfı kapının önüne bıraktın. Zarek kapıyı açmadı. Avludaki bir adam zarfa bakıyordu.");
            case "talk": case "threat":
                if(roll!.Passed) { Store(n with { Data="cleared" }); return new(act=="talk"?"Baltasını indirdi. “Araba zaten boştu,” dedi ve çekip gitti. Yol açıldı.":"Sana baktı, geri çekildi, sonra koşarak uzaklaştı. Yol açıldı.",roll); }
                Store(n with { Wait=Now+TrialHours });
                return new("Sana güldü ve arabanın gölgesine geri oturdu.",roll);
            case "g": case "t": case "k":
                n=Store(n with { Data=n.Data+act });
                return new(act switch { "g"=>"Otlar ortadan dışarıya doğru yatmış. Yukarıdan bir şey çarpmış gibi.","t"=>"Taşlar kararmış ama erimemiş. Sıcaklık çok kısa sürmüş.",_=>"Kükürt kokusu yok. Yağmur ve taze çam kokusu var." });
            case "wait":
                s.AdvanceHours(1);
                n=Store(State(p.Id) with { Count=n.Count+1 });
                return n.Count<3?new(SiteLine(p)):Prove(p.Id,"Anne kartal yuvaya indi, yavrusunu kanadının altına aldı. Boynunda halka yok. Sen de geri döndün. "+T(p.Id,"right"));
            case "shoot":
                Change(p.Id,-8,"Yuvaya ok attın.");
                Store(State(p.Id) with { Count=0 });
                return new("Ok kayaya çarptı. Yuvadan korkmuş bir yavrunun sesi geldi. Anne kartal kaçtı, baştan beklemen gerekecek.");
            case "calm": Store(n with { Data="talked" }); return new("“Kimse sana diz çök demiyor,” diyorsun. “Taşı neden oynattınız?” Genç yere bakıyor. “Hayvanlara otlak yetmiyor,” diyor sonunda.");
            case "strike":
                Change(p.Id,-8,"Sınırda Drakmorlu bir gence el kaldırdın.");
                Store(State(p.Id) with { Data="struck" });
                return new("Genç yere düştü ve bir daha konuşmadı. Taş hâlâ yanlış yerde.");
            case "lift":
                if(!roll!.Passed) { s.Player.ReceiveDamage(Math.Min(2,s.Player.Health-1)); s.AdvanceHours(3); }
                Store(State(p.Id) with { Data=n.Data=="struck"?"moved struck":"moved" });
                return new(roll.Passed?"Taşı yirmi adım geri taşıdın, eski çukuruna oturttun.":"Üç saat uğraştın, iki parmağın ezildi. Ama taş yerinde.",roll);
            default:
            {
                char key=p.Hex==Bridge?'b':'m';
                int at=n.Data.IndexOf(key);
                string kept=at<0?n.Data:n.Data.Remove(at,3);
                Store(n with { Data=kept+key+s.Hour.ToString("00") });
                return new(string.Format(T("academy","site"),2+Math.Abs(12-s.Hour))+$" Saat {s.Hour:00}.00. Bunu yazdın.");
            }
        }
    }

    // ---- Sorumluluk sınavı ----
    private string Formula(GuildState n)=>GuildData.Current.Formulas[(Draw("tarif",4)+n.Count)%GuildData.Current.Formulas.Length];
    private string[] Copies(GuildState n)
    {
        var words=Formula(n).Split(", ");
        string Swap(int a,int b) { var x=words.ToArray(); (x[a],x[b])=(x[b],x[a]); return string.Join(", ",x); }
        // Üç kopyanın yalnız biri doğrudur. Yeri tariften tarife değişir.
        var wrong=Enumerable.Range(0,4).Select(i=>Swap(i,i+1)).Append(Swap(0,4)).Where(x=>x!=Formula(n)).Distinct().Take(2).ToList();
        wrong.Insert(Draw("sıra"+n.Count,3),Formula(n));
        return [.. wrong];
    }
    private string[] Replies(int i)
    {
        var o=GuildData.Current.Objections[i];
        var list=o.Bad.ToList();
        list.Insert(Draw("itiraz"+i,3),o.Good);
        return [.. list];
    }

    private string TrialLine(string id,GuildState n)=>id switch
    {
        "academy" when n.Data=="reading"=>"Kâğıtta sırasıyla beş malzeme yazıyor:\n"+Formula(n)+".",
        "academy" when n.Data=="writing"=>"Okutman kâğıdı aldı. “Şimdi sen yaz,” dedi. Doğru sıra hangisiydi?",
        "imperials" when n.Data.StartsWith("talk")=>$"{n.Count+1}. itiraz. {GuildData.Current.Objections[Math.Min(n.Count,2)].Text}",
        "drakmor" when n.Data.StartsWith("moved")=>"“Taş yerinde mi? Orada ne oldu, anlat.”",
        _=>T(id,"trial")
    };

    private bool PurseReturned(GuildState n)=>s.Justice.Cases.Any(c=>c is { Innocent:false,Fate:"returned",NamedHour:<0,FoundHour:<0 } && c.Goods!=CrateName && c.Hour>=n.Since && !c.Witnesses.Any(w=>w.Npc!=""));
    private LawAct[] TrialActs(string id,GuildState n)
    {
        string wait=Waiting(n);
        return id switch
        {
            "merchants"=>[new("sum:equal","Her biri birer yük kaybetsin",wait),new("sum:share","Sırayla bir buçuk, bir ve yarım yük kaybetsinler",wait),new("sum:small","En az yükü olan ikisini de kaybetsin, kalan birini ötekiler bölüşsün",wait),
                new("hint","Hesabı küçük taşlarla yap",n.Count>0?"Yaptın":"",Check("Zekâ",BackgroundStat.Intelligence,11))],
            "thieves"=>[new("prove","Birinin malını aldım ve geri koydum",PurseReturned(n)?"":"Daha kimse görmeden geri koyduğun bir mal yok")],
            "mercs"=>[new("prove","Geceyi anlat",Number("camp:watched",-1)>=n.Since?"":"Yolda nöbet tutarak bir gece geçirmedin")],
            "academy"=>n.Data switch { "reading"=>[new("hide","Kâğıdı geri ver")],"writing"=>Copies(n).Select((x,i)=>new LawAct("copy:"+i,x)).ToArray(),_=>[new("read","Tarifi oku",wait)] },
            "imperials"=>n.Data.StartsWith("talk")?Replies(n.Count).Select((x,i)=>new LawAct("reply:"+i,"“"+x+"”")).ToArray():[new("sit","Oturuma gir",wait)],
            "drakmor"=>[new("prove","Sınırda olanları anlat",n.Data.StartsWith("moved")?"":"Taş hâlâ yanlış yerde")],
            _=>[]
        };
    }

    private GuildResult TrialAct(string id,string act,LawAct option,IDiceRoller dice)
    {
        var n=State(id);
        GuildResult Wrong(int amount,string reason)
        {
            Change(id,amount,reason);
            Store(State(id) with { Wait=Now+TrialHours,Data="",Count=id=="academy"?n.Count+1:0 });
            return new(T(id,"wrong"));
        }
        switch(act)
        {
            case "sum:share": return Prove(id);
            case "sum:equal": case "sum:small": return Wrong(-3,"Hesabı yanlış yaptın.");
            case "hint":
            {
                var roll=LivingWorld.Check(option.Check!,dice);
                Store(n with { Count=1 });
                return new(roll.Passed?"On iki taş dizdin, üçünü aldın. Demek ki her dört yükten biri kaybolmuş. Altı yükü olanın payı bir buçuk eder.":"Taşları karıştırdın, hesap çıkmadı. Vashar gülmemeye çalışıyor.",roll);
            }
            case "prove" when id=="drakmor" && n.Data.Contains("struck"): return Prove(id,T(id,"wrong"),7);
            case "prove": return Prove(id);
            case "read": Store(n with { Data="reading" }); return new(TrialLine(id,State(id)));
            case "hide": Store(n with { Data="writing" }); return new("Okutman kâğıdı aldı ve sana boş bir kâğıt verdi.");
            case "sit": Store(n with { Data="talk",Count=0 }); return new("On bir sandalyenin yedisi dolu. Kapıyı kapattılar, ilk soru geliyor.");
        }
        if(act.StartsWith("copy:"))return Copies(n)[act[5]-'0']==Formula(n)?Prove(id):Wrong(-3,"Tarifi yanlış yazdın.");
        bool heard=Replies(n.Count)[act[6]-'0']==GuildData.Current.Objections[n.Count].Good;
        n=n with { Count=n.Count+1,Data=n.Data+(heard?"+":"") };
        if(n.Count<3) { Store(n); return new(heard?"Salondakiler sana döndü. Cevabını dikkatle dinlediler.":"Kimse bir şey demedi. Cevabını beğenmediler."); }
        return n.Data.Count(c=>c=='+')>=2?Prove(id):Wrong(-3,"Toplantıdaki soruları geçiştirdin.");
    }
}
