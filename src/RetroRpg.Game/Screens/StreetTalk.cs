using System.Text.Json;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal record StreetLine(string Npc,string Text);
internal record StreetTalk(string Town,string Id,string When,StreetLine[] Lines)
{
    internal static readonly Dictionary<string,ResidentData> People=ResidentData.All.ToDictionary(x=>x.Person.NpcId);
    static StreetTalk[]? loaded;
    internal static StreetTalk[] Read(string root)
    {
        if(loaded!=null)return loaded;
        string path=Path.Combine(root,"Content","StreetDraft","talks.json");
        if(!File.Exists(path))return [];
        try
        {
            var data=JsonSerializer.Deserialize<StreetTalk[]>(File.ReadAllText(path),JsonSerializerOptions.Web);
            if(data is not {Length:91})return [];
            var ids=new HashSet<string>();
            foreach(var t in data)
            {
                if(t?.Lines is not {Length:>=2 and <=5} || string.IsNullOrWhiteSpace(t.Id) || !ids.Add(t.Id)
                   || t.When is not ("daily" or "first" or "second"))return [];
                string? previous=null;
                foreach(var line in t.Lines)
                {
                    if(line?.Npc==null || !People.TryGetValue(line.Npc,out var p) || p.Person.Settlement!=t.Town ||
                       previous==line.Npc || string.IsNullOrWhiteSpace(line.Text) || line.Text.Length>48)return [];
                    previous=line.Npc;
                }
                if(t.Lines.Select(l=>l.Npc).Distinct().Count()!=2)return [];
            }
            return loaded=data;
        }
        catch(Exception ex) when(ex is IOException or JsonException){return [];}
    }

    internal static string Condition(GameSession s,string town,string a)
    {
        string when="daily";
        if(town!="greenford")
            foreach(string choice in new[]{"first","second"})
                if(s.News.Known($"neighbour-{town}-{choice}",a)!=null)when=choice;
        return when;
    }

    internal static StreetLine[] Choose(MainGameForm host,GameSession s,string town,string a,string b)
    {
        string when=Condition(s,town,a);
        if((town!="greenford" || a=="tuccar" && b=="yolcu") &&
           s.News.DecisionFor(town) is string path &&
           s.News.Known($"dispute-{town}-{path}",a) is { } known &&
           (s.TotalHours-known.Hour<6 || (s.Day+s.Hour/3)%4==1))
        {
            if(path=="both")
            {
                (string ask,string reply)=town switch
                {
                    "windmill"=>("Deri hâlâ yerinde mi?","Tay başını kaldırmadan geçti, usta."),
                    "greenford"=>("Köprüye baktın mı, Zarek?","Çiviyi çaktım. Unun hepsi burada."),
                    "citadel"=>("Sol düğmeni göreyim.","Yerinde. Kayış da rahat artık."),
                    "amber"=>("Şu tasları üst üste koyuver.","Dur, araya keçe sereyim."),
                    "birch"=>("Kaşıkları sana bırakayım mı?","Şu çorbadan içmeden gidemezsin."),
                    "roots"=>("İkinci düğümü sen atar mısın?","Elimi alıştırdım bile."),
                    "reeds"=>("Sepeti tartalım mı?","Son damlası da düştü. Al bakalım."),
                    "port"=>("Bir çan daha duydum.","O yankı. Artık onu saymıyorum."),
                    "coral"=>("İpi nereye kadar saldın?","Suya değdi. Şimdi sayıyorum."),
                    "salt"=>("Halatları sen mi serdin?","Evet. Şu kuru olanları al."),
                    "ash"=>("Bir de şu şişeye baksana.","Altına beyaz bez serdim bile."),
                    "slate"=>("Freni sen dener misin?","Önce şu kuşağı içeri sokayım."),
                    "glacier"=>("Oluk tıkanmış mı?","Açtım. Sen de biraz içeri gir."),
                    "frost"=>("İşaret aşağıdan seçiliyor mu?","Evet. Bir taş da ben koydum."),
                    "weir"=>("Huniyi doğru taktım mı?","Doğru. Giren balık artık çıkamıyor."),
                    "lantern"=>("Kuşun sesi geliyor mu?","Geliyor. Şimdi susturabilir misin?"),
                    "bay"=>("Adı buradan okuyabiliyor musun?","Son harfine kadar."),
                    _=>("Taş eşikten kaç okudun?","Seninle aynı. Defteri kapatabiliriz.")
                };
                return [new(a,ask),new(b,reply)];
            }
            if(path is "a" or "b")
            {
                var (x,y)=path=="a"?(a,b):(b,a);
                if(s.Living.Bond(y,x,"trust")<0)
                    return [new(x,"Yine aynı konuyu mu açacaksın?"),new(y,"Hayır. Sen beni dinlemiyorsun zaten.")];
                return [new(y,"Bu sefer önce beni dinler misin?"),new(x,"Peki. Sen anlat.")];
            }
        }
        if(town=="windmill" && s.News.DisputeResult=="" && s.Hour is >=12 and <15)
            return s.News.HeardRattle?
                [new(a,"Sen de duydun mu o şakırtıyı?"),new(b,"Tay duydu. Bak, kulakları dimdik.")]:
                [new(b,"Usta, bir dakika! Çekici bırak!"),new(a,"Gün boyu at mı bekleyeceğim?")];
        // İlk iki gün haberi önceliklendir, ardından gündelik sohbetlerle dönüşümlü anlat.
        if(when!="daily" && s.News.Known($"neighbour-{town}-{when}",a) is { } report &&
            s.TotalHours-report.Hour>=48 && (s.Day+s.Hour/3)%4!=0)when="daily";
        var pool=Read(host.GameDesignRoot).Where(t=>t.Town==town &&
            t.Lines.All(l=>l.Npc==a || l.Npc==b)).ToArray();
        var matches=pool.Where(t=>t.When==when).ToArray();
        if(matches.Length==0)matches=pool.Where(t=>t.When=="daily").ToArray();
        if(matches.Length>0)return matches[(s.Day+s.Hour/3)%matches.Length].Lines;
        string[] words=town switch
        {
            "windmill"=>["Usta, bu nal yine eğri olmuş.","Atın ayağı da eğri, gördün mü?","Gördüm.","O zaman nal doğru."],
            "amber"=>["Kâseyi dövdüm. Sesine bak.","O ses komşunun kapısı. Biraz ara ver."],
            "aqueduct"=>["Kaç damla yazayım?","Yazma daha. Önce sızıntıyı bulalım."],
            "ash"=>["Boncuğu beşiğe asayım mı?","Annesine ver. Rengini o seçsin."],
            "bay"=>["Fenerden de okunur mu bu yazı?","Okunur. Harfleri büyük yazdım."],
            "birch"=>["Kaşık yine tencerenin içine düştü.","Bu kez sapını sen ölç."],
            "citadel"=>["Bir düğme fazla çıkmış.","Ceplere bak. Yedeğini de diktim."],
            "coral"=>["İpe kaç düğüm atıyorduk?","Sen say. Ben nefesimi tutayım."],
            "frost"=>["Tipide taşı nasıl bulayım?","Tepesine şapkanı geçir. Kırmızı ya."],
            "glacier"=>["Kar yine izleri örtmüş.","Küreği getir. İkinci tur senin."],
            "lantern"=>["Kuş niye geri geri gidiyor?","Yayı hangi yöne sardın bakalım?"],
            "port"=>["Kayığın adı değişti. İzin de değişir mi?","Sahibi de değiştiyse sıraya gir."],
            "reeds"=>["Bu balığa kaç verirsin?","Mezatta seninle pazarlık mı edeceğim?"],
            "roots"=>["Bu düğümü kim çözecek?","Köprüdeyken kimse, umarım."],
            "salt"=>["Bir tutam tuz daha?","Yükü sen taşıyacaksan buyur."],
            "slate"=>["Mektupları öne mi koyayım?","Freni çekince zaten öne gelirler."],
            "weir"=>["Sepetin ağzı dar olmamış mı?","Elini sokma. Yılan balığına göre o."],
            _=>["Sen de duydun mu o sesi?","Karnımdı. Sabah hiçbir şey yemedim."]
        };
        return words.Select((text,i)=>new StreetLine(i%2==0?b:a,text)).ToArray();
    }
}

// Sokakta duyulan kısa konuşma. Satırı süre değil oyuncu geçirir. Süre yalnız ağzı ve sesi yönetir.
internal sealed class StreetVoices : IDisposable
{
    internal const int Greeting=2200;   // İki kişi buluşana kadar geçen süre.
    private const int Never=int.MaxValue/2;
    internal static readonly Rectangle BubbleArea=new(78,0,644,154);
    internal readonly List<(int Start,YelSpeech Voice)> Cues=[];
    // Konuşma bitip kişilerin ayrılmaya başladığı an. Oyuncu son satırı geçene kadar gelmez.
    internal int End=>Preview?_timeline:_finishedAt+310;
    // Denetim filmi. Her satır sesi bitince geçilmiş gibi zaman çizgisinden okunur.
    internal bool Preview {get;set;}
    readonly int _timeline;
    int _finishedAt=Never,_line=-1,_since;
    bool _silent;
    // Kalınan satır oturum boyunca tutulur. Ekrandan çıkıp dönünce konuşma başa sarmaz, duyulan ses yinelenmez.
    // Kişiler üç saatte bir yeni konu açar, aynı konu o üç saat içinde ikinci kez başlamaz.
    // Kayda yazılmaz: sohbetin oyuna etkisi yoktur.
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<GameSession,Dictionary<string,(int Shift,int Line)>> Heard=new();
    readonly Dictionary<string,(int Shift,int Line)> _history;
    readonly string _key;
    readonly int _shift;

    internal StreetVoices(MainGameForm host,GameSession session,StreetLine[] lines)
    {
        _history=Heard.GetOrCreateValue(session);
        _key=string.Join("|",lines.Select(l=>l.Npc+":"+l.Text));
        _shift=session.TotalHours/3;
        int start=Greeting;
        foreach(var line in lines)
        {
            var voice=new YelSpeech(host,line.Npc,line.Text);
            Cues.Add((start,voice));
            start+=voice.Duration+(line.Text=="Gördüm."?870:500);
        }
        _timeline=start+310;
        if(!_history.TryGetValue(_key,out var last) || last.Shift!=_shift)return;
        if(last.Line>=Cues.Count){_line=Cues.Count;_finishedAt=Greeting;}
        else {_line=last.Line;_silent=true;}
    }

    // Ekranda okunmayı bekleyen satır var mı?
    internal bool Waiting(int elapsed)=>!Preview && elapsed>=Greeting && _line>=0 && _line<Cues.Count;
    internal int LineForQa=>_line;
    internal bool FinishedForQa=>_line>=Cues.Count;

    internal (YelSpeech? Voice,int Jaw) At(int elapsed)
    {
        if(Preview)
        {
            int i=Cues.FindIndex(c=>elapsed>=c.Start && elapsed<c.Start+c.Voice.Duration+450);
            return i<0?(null,0):(Cues[i].Voice,Cues[i].Voice.Jaw(elapsed-Cues[i].Start));
        }
        if(elapsed<Greeting || _line>=Cues.Count)return (null,0);
        if(_line<0)Begin(0,elapsed);
        var voice=Cues[_line].Voice;
        return (voice,_silent?0:voice.Jaw(elapsed-_since));
    }

    void Begin(int line,int elapsed)
    {
        _line=line;
        _since=elapsed;
        _silent=false;
        _history[_key]=(_shift,line);
        Cues[line].Voice.Play();
    }

    // Kapıları deneyen denetim sohbeti hemen bitirir.
    internal void FinishForQa(int elapsed)
    {
        foreach(var cue in Cues)cue.Voice.Stop();
        _line=Cues.Count;
        _finishedAt=Math.Min(elapsed,Greeting);
        _history[_key]=(_shift,_line);
    }

    // Tek basış tek satır geçirir. Son satırdan sonra kişiler ayrılır.
    internal void Next(int elapsed)
    {
        if(!Waiting(elapsed))return;
        Cues[_line].Voice.Stop();
        if(_line+1<Cues.Count){Begin(_line+1,elapsed);return;}
        _line=Cues.Count;
        _finishedAt=elapsed;
        _history[_key]=(_shift,_line);
    }

    internal static void Bubble(Graphics g,UiImages images,YelSpeech voice,int jaw,int elapsed,int top)
    {
        var area=BubbleArea with { Y=top };
        UiTheme.DrawPanel(g,images,PanelStyle.GoldFrame,area);
        YelFace.Draw(g,images,voice.Speaker,false,new(99,top+14,126,126),jaw,elapsed,true);
        string name=StreetTalk.People[voice.Speaker].Person.Name.Split(' ')[0];
        UiTheme.DrawTextCentered(g,name,UiTheme.Heading,UiTheme.Gold,new(222,top+20,472,40));
        UiTheme.DrawWrappedFit(g,voice.Text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(224,top+57,470,64));
        ContinueMark.Draw(g,new(224,top+122,470,24));
    }
    public void Dispose(){foreach(var cue in Cues)cue.Voice.Dispose();}
}
