using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen : RoomScreen
{
    private readonly GameSession _session;
    private readonly WorldLocation? _inn;
    private readonly string _town;
    private readonly DiceRoller _dice = new();
    private readonly bool _direct;
    private readonly bool _street;
    private YelSpeech? _speech;
    private long _speechStart;
    internal int? PreviewMs;
    internal YelSpeech? PreviewSpeech=>_speech;
    internal bool ReturnToYard;
    private readonly System.Windows.Forms.Timer _faceClock=new(){Interval=35};
    private readonly List<InnGuest> _guests=[];
    private string _picture="";
    internal string PictureForQa=>_picture;
    private (string Id, string Name) _visitor = ("", "");
    private int _page;
    private bool _canAsk;
    private string? _newsText;
    private string? _spokenNews;
    private ResidentTalk? _talk;
    private ResidentData? _artisan;
    private string _result = "";
    private readonly Dictionary<PixelButton,string> _rows = [];

    public ResidentsScreen(MainGameForm host, GameSession session, string town, WorldLocation? inn, ResidentData? guest) : base(host)
    {
        _session=session;
        _town=town;
        _inn=inn;
        _faceClock.Tick+=(_,_)=>Invalidate();
        _street=inn==null && guest?.Person.Settlement==town;
        _direct=guest!=null && inn!=null && guest.Person.Settlement==town && guest.Now(session).Place=="inn";
        if (_direct)
        {
            _guests=InnGuest.Seat(session,true,new Inn(session,inn!.LocationId).Conversation!=null);
            Start(guest!);
        }
        else if(_street)Start(guest!);
        else ListPeople();
    }

    protected override void Dispose(bool disposing)
    {
        if(disposing){_speech?.Dispose();_faceClock.Dispose();}
        base.Dispose(disposing);
    }

    private Routine Place(ResidentData person)
    {
        var slot=person.Now(_session);
        if (char.IsDigit(slot.Place[0]) && !RoomAtlas.Get(slot.Place).Open(_session.Story))
            return slot with { Place="square", Activity="Meydanda kısa bir mola veriyor." };
        return slot;
    }

    private static string Label(string place) => place switch
    {
        "inn"=>"Han", "market"=>"Pazar", "square"=>"Meydan", "bakery"=>"Fırın",
        "healer"=>"Şifacı", "blacksmith"=>"Demirci", "temple"=>"Tapınak",
        "pier"=>"İskele", "valve"=>"Giriş defteri", "local"=>"Yöre",
        _=>RoomAtlas.Get(place).Name
    };

    private void Reset()
    {
        ResetTargets();
        _rows.Clear();
        _bondStrip=null;
        Invalidate();
    }

    private void Row(int index, string title, Action run, string tip="")
    {
        var button=Target(new(64,(_direct ? 614 : _picture!="" ? 501 : 268)+index*59,672,55),"",run,tip,menu:true);
        _rows.Add(button,title);
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (button!=_bondStrip) base.DrawButton(g,button);
        if (button==_bondStrip) PaintBond(g,button);
        else if (_rows.TryGetValue(button,out string? title))
            DrawRow(g,title,button.IsHovered || button.Selected ? UiTheme.Gold : UiTheme.Text,button.Bounds);
    }

    private static void DrawRow(Graphics g,string title,Color color,Rectangle bounds)
    {
        var box=Rectangle.Inflate(bounds,-21,-4);
        int split=title.IndexOf(" · ",StringComparison.Ordinal);
        if(split>0 && (title[split-1]=='+' || title[..split].EndsWith(" altın")))
        {
            var badge=new Rectangle(box.X,box.Y,158,box.Height);
            UiTheme.DrawTextCentered(g,title[..split],UiTheme.Body,UiTheme.Gold,badge);
            using var divider=new Pen(Color.FromArgb(140,UiTheme.Gold),2);
            g.DrawLine(divider,badge.Right,box.Top+6,badge.Right,box.Bottom-6);
            var line=new Rectangle(badge.Right+12,box.Y,box.Right-badge.Right-12,box.Height);
            UiTheme.DrawWrappedFit(g,title[(split+3)..],UiTheme.Body,UiTheme.Small,color,line);
            return;
        }
        if(title.Length>60) UiTheme.DrawWrappedFit(g,title,UiTheme.Small,UiTheme.Small,color,box);
        else UiTheme.DrawTextCentered(g,title,title.Length>47 ? UiTheme.Small : UiTheme.Body,color,box);
    }

    internal void RefreshForQa()=>ListPeople();
    internal void TopicForQa(LocalTopic topic,string npc,string resolvedQuest="")
    {
        var person=ResidentData.All.FirstOrDefault(d=>d.Person.NpcId==npc);
        _talk=person==null?null:new(_session,person);
        LocalScene(topic,npc,"",resolvedQuest);
    }
    // Metni ve düğme yazılarını koşula bakmadan çizer. Taşan yazıyı bulmak için kullanılır.
    internal void LinesForQa(string text,string npc,string[] rows)
    {
        var person=ResidentData.All.FirstOrDefault(d=>d.Person.NpcId==npc);
        _talk=person==null?null:new(_session,person);
        _page=0;
        _newsText=text;
        _spokenNews=person==null?null:text;
        ShowChoices([.. rows.Select(r=>(r,(Action)(()=>{})))],"DEVAM",ReturnLocal);
    }
    internal void RowForQa(string title)
    {
        for(int page=0;page<4;page++)
        {
            if(_rows.FirstOrDefault(x=>x.Value.Contains(title)).Key is { } row) { ClickButton(row); return; }
            if(ButtonAt(new(650,730)) is not { Text:"DİĞERLERİ" } next)break;
            ClickButton(next);
        }
        throw new InvalidOperationException("Satır yok: "+title);
    }

    private void ListPeople()
    {
        _picture="";
        _visitor=("", "");
        Reset();
        _speech?.Dispose();_speech=null;_faceClock.Stop();
        _talk=null;
        _villageLog=false;
        _meeting=null;
        _artisan=null;
        _closeBond=null;
        _result="";
        int i=0;
        foreach(var data in ResidentData.All.Where(d=>d.Person.Settlement==_town))
        {
            var slot=Place(data);
            if (_inn!=null && slot.Place!="inn") continue;
            var p=data.Person;
            Row(i++, $"{p.Name} · {p.Job}   —   {Label(slot.Place)}",()=>Start(data),slot.Activity);
            if(_inn==null && ArtisanJob.All.TryGetValue(_town,out var job) && job.NpcId==p.NpcId)
            {
                bool open=job.Available(_session,data);
                string title=open ? job.Done(_session)==null ? "Birlikte çalış" : "İşi hatırla" : "Çalışma saati";
                Row(i++, $"{title} · {Label(job.Place)} · {job.From:00}–{job.To:00}",()=>
                {
                    if(open) OpenJob(data,job);
                    else
                    {
                        _result=$"Usta {job.From:00}.00–{job.To:00}.00 arasında çalışıyor.";
                        Invalidate();
                    }
                });
            }
        }
        _newsText=null;
        if(_inn==null && _session.Living.Topics(_town,"").Any())
            Row(i++,"YÖREYİ ARAŞTIR",()=>OpenTopics(""));
        if(_inn==null && !_session.Living.Evacuated(_town))
        {
            if(_town=="greenford")Target(new(494,201,246,41),"KÖYDE BUGÜN",VillageLog,menu:true);
            else if(Partnership.All.TryGetValue(_town,out var pair))
            {
                string status=_session.Living.Status(pair.Id);
                string label=status switch {"offered"=>"Yeni görev · ","active"=>"Görev · ",_=>"Bugün · "};
                Row(i++,label+(status is "active" or "offered"?pair.Title:_session.Living.PairTie(pair)),VillageLog);
                if(_session.Living.PairTie(pair)=="Ortak")
                    Row(i++,"Ortak tezgâh · %10 indirim",()=>Host.ShowPairShop(_town));
            }
        }
        if(_inn==null)
        {
            bool wanted=_session.Justice.Wanted(_town).Length>0;
            Target(new(58,203,130,38),wanted?"ARANIYOR":"KANUN",()=>Host.ShowLaw(_town,()=>Host.ShowResidents(_town)),
                "Yerin yasası, açık olaylar ve kilitli yer.",menu:true,small:true);
            Target(new(192,203,130,38),"GRUPLAR",()=>Host.ShowGuilds(_town),"Loncalar, siyasi gruplar ve buradaki temsilcileri.",menu:true,small:true);
        }
        Target(new(64,704,270,55),"GERİ DÖN",Back,menu:true);
        if (_inn==null)
        {
            Target(new(350,704,187,55),"1 SAAT BEKLE",()=>Wait(1),menu:true);
            Target(new(542,704,194,55),"6 SAAT BEKLE",()=>Wait(6),menu:true);
        }
    }

    private void OpenJob(ResidentData person,ArtisanJob job)
    {
        _page=0;
        _artisan=person;
        _newsText=job.Line(_session);
        _result=person.Person.Job;
        List<(string,Action)> choices=[];
        if(job.Done(_session)==null)
            foreach(var c in job.Choices)
                choices.Add((c.Label,()=>
                {
                    if(job.Decide(_session,person,c)) Host.Autosave();
                    OpenJob(person,job);
                }));
        ShowChoices(choices,"HALKA DÖN",ListPeople);
    }

    private void Wait(int hours)
    {
        _session.AdvanceHours(hours);
        Host.Autosave();
        ListPeople();
    }

    private void Start(ResidentData person)
    {
        _talk=new(_session,person);
        _page=0;
        _canAsk=true;
        var incoming=_session.News.Topics(person.Person.NpcId).FirstOrDefault(t=>!t.Share && t.Item.Type is "craft" or "dispute");
        if(incoming!=null) Discuss(incoming);
        else Replies();
        Host.Autosave();
    }

    private static string Stat(string key) => key switch
    {
        "str"=>"Güç", "dex"=>"Çeviklik", "con"=>"Dayanıklılık",
        "int"=>"Zekâ", "wis"=>"Bilgelik", _=>"Karizma"
    };

    private string ChoiceLabel(Reply choice) => choice.Check is { } test
        ? $"{Stat(test.Stat)} {NewsCheck.RequiredRoll(test.Dc,test.Bonus(_session.Player))}+ · {choice.Text}" : choice.Text;

    private static void DrawLine(Graphics g,string text,int up=0) =>
        UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(74,94-up,652,108));

    internal void CheckText()
    {
        using var bitmap=new Bitmap(800,800);
        using var g=Graphics.FromImage(bitmap);
        foreach (var person in ResidentData.All)
        {
            foreach(var node in person.Talk.Nodes)
            {
                UiTheme.DrawWrappedFit(g,node.Dialogue,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(200,88,535,118));
                foreach(var choice in node.Choices)
                    DrawRow(g,ChoiceLabel(choice),UiTheme.Text,new(64,268,672,55));
            }
            foreach(var slot in person.Schedule.Plans.SelectMany(p=>p.Slots))
            {
                DrawLine(g,slot.Activity);
                DrawRow(g,$"{person.Person.Name} · {person.Person.Job}   —   {Label(slot.Place)}",UiTheme.Text,new(64,268,672,55));
            }
        }
        // Haberlere verilen cevaplar, oyuncunun karşılıkları ve atölye işleri de aynı kutulara sığmalı.
        void Spoken(string text)=>UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(200,88,535,118));
        foreach(var reaction in NewsCatalog.Reactions)Spoken(reaction.Text);
        foreach(var news in NewsCatalog.Events.Values)
            foreach(var answer in news.PlayerResponses)
                DrawRow(g,"Karizma 12+ · Çıkar sağla · "+answer.Text,UiTheme.Text,new(64,268,672,55));
        foreach(var job in ArtisanJob.All.Values)
        {
            DrawLine(g,job.Observation);
            foreach(var choice in job.Choices)
            {
                DrawLine(g,choice.Result);
                DrawLine(g,choice.Revisit);
                DrawRow(g,choice.Label,UiTheme.Text,new(64,268,672,55));
            }
        }
    }

    private void ShowChoices(List<(string Label,Action Select)> choices,string exit,Action back)
    {
        Reset();
        int limit=_direct ? 2 : _picture!="" ? 3 : 7;
        int y=_direct ? 734 : 704;
        int i=0;
        foreach(var choice in choices.Skip(_page*limit).Take(limit))
            Row(i++,choice.Label,choice.Select);
        void Move(int delta) { _page+=delta; ShowChoices(choices,exit,back); }
        if (_page>0) Target(new(64,y,165,52),"ÖNCEKİ",()=>Move(-1),menu:true);
        if ((_page+1)*limit<choices.Count) Target(new(571,y,165,52),"DİĞERLERİ",()=>Move(1),menu:true);
        Target(new(232,y,336,52),exit,back,menu:true);
        AddBond(()=>ShowChoices(choices,exit,back));
    }

    private void Replies()
    {
        _picture="";
        _visitor=("", "");
        _page=0;
        _newsText=null;
        List<(string,Action)> choices=[];
        string exit="SOHBETİ BİTİR";
        AddPairChoice(choices,_talk!.Data.Person.NpcId);
        AddLedgerChoice(choices,_talk!.Data.Person.NpcId);
        foreach(var reply in _talk!.Options)
        {
            if(_talk.Data.Person.NpcId.EndsWith("-yoldas",StringComparison.Ordinal)
                && reply.Check==null && reply.Success is { Next:null, Remember:null, Action:null })
            {
                exit=reply.Text;
                continue;
            }
            choices.Add((ChoiceLabel(reply),()=>Answer(reply)));
        }
        if(_canAsk && _session.News.Topics(_talk.Data.Person.NpcId).Length>0)
            choices.Add(("HABERLER",Headlines));
        if(_canAsk && _session.Living.Topics(_town,_talk.Data.Person.NpcId).Any())
            choices.Add(("YEREL İŞLER",()=>OpenTopics(_talk.Data.Person.NpcId)));
        string npc=_talk.Data.Person.NpcId;
        if(_session.Justice.CaseWith(npc) is { } seen)
            choices.Add(("Gördüğün şeyi konuşalım",()=>Host.ShowWitness(seen.Id,npc,()=>Host.ShowResidents(_town))));
        if(_canAsk && _session.Justice.PlanPurse(npc) is { Block:"" } purse)
            choices.Add(($"{_session.Justice.Check(purse)!.Label} · Kesesini yokla",()=>Host.ShowCrime(purse,()=>Host.ShowResidents(_town))));
        ShowChoices(choices,exit,Back);
    }

    private void ReturnLocal()
    {
        _picture="";
        _visitor=("", "");
        _result="";
        if(_talk==null) ListPeople();
        else Replies();
    }

    private void OpenTopics(string npc)
    {
        _result="";
        _page=0;
        _newsText="Hangi konuyla ilgilenmek istersin?";
        List<(string,Action)> choices=[];
        foreach(var topic in _session.Living.Topics(_town,npc))
            choices.Add((topic.Title,()=>LocalScene(topic,npc)));
        ShowChoices(choices,"GERİ DÖN",ReturnLocal);
    }

    // step doluysa seçimden sonra günlüğe yazılan yeni adım da gösterilir.
    private void LocalScene(LocalTopic topic,string npc,string step="",string resolvedQuest="")
    {
        _page=0;
        _picture=_session.Living.LocalPicture(topic,resolvedQuest);
        _visitor=_session.Living.VisitingSpeaker(topic);
        string prefix=_visitor.Name+" · ";
        _newsText=_visitor.Id!="" && topic.Text.StartsWith(prefix,StringComparison.Ordinal)
            ? topic.Text[prefix.Length..] : topic.Text;
        _result=topic.Title;
        if(topic.Id=="")
        {
            if(topic.Text=="") ReturnLocal();
            else ShowChoices(step==""?[]:[("Günlük: "+step,ReturnLocal)],"DEVAM",ReturnLocal);
            return;
        }
        List<(string,Action)> choices=[];
        foreach(var option in _session.Living.Choices(topic,_town,npc))
        {
            void Take()
            {
                string before=_session.Living.NextStep(topic.Id);
                var next=_session.Living.Choose(topic,_town,npc,option.Id,_dice,true,Host.StartLocalBattle);
                if(next.Id=="combat") return;
                Host.Autosave();
                string step=_session.Living.NextStep(topic.Id);
                LocalScene(next,npc,step==before?"":step,topic.Id);
            }
            choices.Add((option.Label+(option.Reason==""?"":" · "+option.Reason),()=>
            {
                if(option.Reason!="") return;
                if(option.Warning=="") { Take(); return; }
                _newsText=option.Warning;
                _page=0;
                ShowChoices([("Onayla",Take)],"VAZGEÇ",()=>LocalScene(topic,npc));
            }));
        }
        if(_session.Living.Status(topic.Id)=="active")
            choices.Add(("Görevi bırak",()=>
            {
                _newsText="Görevi bırakmak istediğine emin misin?";
                _page=0;
                ShowChoices([("Evet, bırak",()=>
                {
                    _newsText=_session.Living.Abandon(topic.Id);
                    Host.Autosave();
                    ShowChoices([],"DEVAM",ReturnLocal);
                })],"VAZGEÇ",()=>LocalScene(topic,npc));
            }));
        ShowChoices(choices,"GERİ DÖN",ReturnLocal);
    }

    // Görev savaşının sonucunu ve sıradaki adımı gösterir.
    internal void AfterBattle(LocalTopic result,string quest)=>LocalScene(result,"",_session.Living.NextStep(quest),quest);

    private void Headlines()
    {
        _page=0;
        _newsText="Hangi konuyu konuşmak istiyorsun?";
        List<(string,Action)> choices=[];
        foreach(var topic in _session.News.Topics(_talk!.Data.Person.NpcId))
        {
            string label=!topic.Share ? "Dinle" : topic.Secret ? "Sır paylaş" : "Anlat";
            choices.Add(($"{label} · {topic.Item.Title}",()=>Discuss(topic)));
        }
        ShowChoices(choices,"SOHBETE DÖN",Replies);
    }

    private void Discuss(NewsTopic topic)
    {
        _page=0;
        if(topic.Share)
        {
            _newsText=topic.Item.Title+"\n"+(topic.Secret
                ? "Sırrı verirsen sana emanet eden kişinin güveni 25, yakınlığı 15 azalacak."
                : "Bu haberi senden duyacak. Anlatmak istiyor musun?");
            ShowChoices([("Anlat",()=>{ _session.News.Tell(topic); Host.Autosave(); Discuss(topic with {Share=false}); })],
                "VAZGEÇ",Headlines);
            return;
        }
        _session.Living.Heard(topic.Item.Id);
        _newsText=_spokenNews=topic.Text;
        List<(string,Action)> choices=[];
        foreach(var answer in topic.Responses)
        {
            if(_session.News.CanCorrect(topic) && answer.Stance!="explain") continue;
            string label=answer.Stance switch { "confirm"=>"Doğrula", "deny"=>"Reddet", "explain"=>"Açıkla", _=>"Çıkar sağla" };
            if(_session.News.CheckFor(topic,answer.Stance) is { } test)
                label=test.Label+" · "+label;
            choices.Add(($"{label} · {answer.Text}",()=>
            {
                string answerText=_session.News.Respond(topic,answer.Stance,_dice,out var roll);
                _canAsk=false;
                _page=0;
                Host.Autosave();
                if(roll!=null)StartNewsDie(roll,answerText);
                else
                {
                    _newsText=_spokenNews=answerText;
                    ShowChoices([],"SOHBETE DÖN",ReturnLocal);
                }
            }));
        }
        if(topic.Item.Type is "craft" or "dispute")
        {
            _result=$"{topic.Item.Title} · İtibar etkisi {_session.News.ReputationImpact(topic):+0;-0;0} · Toplam {_session.Living.Reputation(_town)}";
            ShowChoices(choices,"SOHBETE DÖN",ReturnLocal);
        }
        else ShowChoices(choices,"HABERLERE DÖN",Headlines);
    }

    private void Answer(Reply reply)
    {
        _canAsk=false;
        _page=0;
        var talk=_talk!;
        string? action=talk.Choose(reply,_dice);
        Host.Autosave();
        _result="";
        if(talk.Roll is { } roll)
        {
            CombatAudio.Play(CombatSound.Dice);
            _result=$"Zar {roll.RawValue}   ·   Gereken {NewsCheck.RequiredRoll(reply.Check!.Dc,roll.Bonus)}+   ·   {(talk.Passed ? "Başarılı" : "Başarısız")}";
        }
        if (talk.Current!=null) { Replies(); return; }
        if (talk.Data.Person.NpcId=="emine")
        {
            var village=new VillageLocation("greenford","Yeşilgeçit");
            if(action=="offer_flour" && FlourCartQuest.BakerWaiting(_session))
            {
                Host.ShowInnStory(village,StoryCatalog.Find(FlourCartQuest.Offer)!,false);
                return;
            }
            if(action=="open_bakery" && FlourCartQuest.BreadAvailable(_session))
            {
                if(!GreenfordDay.Selling(_session))
                {
                    _newsText="Tezgâh kapandı. Sabah altıda ilk tepsiyi çıkarırım.";
                    _page=0;
                    ShowChoices([],"GERİ DÖN",Back);
                    return;
                }
                Host.ShowShop(village,LocationService.Market,true);
                return;
            }
        }
        Back();
    }

    protected override void Back()
    {
        if(_newsDie!=null){FinishNewsDie();return;}
        if(_closeBond!=null){_closeBond();return;}
        if(_villageLog){ListPeople();return;}
        if (_newsText!=null && _talk is { Current:null }) _newsText=null;
        if (_newsText!=null) { ReturnLocal(); return; }
        if (_street)
        {
            Host.ShowRooms();
            if(ReturnToYard && Host.CurrentScreen is RegionalScreen town)town.HandleKey(Keys.B);
        }
        else if (_direct) Host.ShowInn(_inn!);
        else if (_talk!=null) ListPeople();
        else if (_inn!=null) Host.ShowInn(_inn);
        else Host.ShowRooms();
    }

    protected override void Draw(Graphics g)
    {
        if(_newsDie!=null){DrawNewsDie(g);return;}
        bool night=_session.Hour is <6 or >=18;
        string place=_artisan!=null ? Place(_artisan).Place : _talk==null ? (_inn==null ? "square" : "inn") : Place(_talk.Data).Place;
        if (place=="bakery") place="02-10";
        bool helper=_talk?.Data.Person.NpcId.EndsWith("-yoldas",StringComparison.Ordinal)==true;
        if (helper && place is "square" or "local" && !RegionalLife.Evacuated(_town,_session))
            UiTheme.DrawImage(g,SeasonArt.Place(Images,RegionalLife.Root+_town+(place=="square"?"-square.png":"-room.png"),_session),new(-57,0,914,800));
        else if (_artisan!=null && place=="square")
            UiTheme.DrawImage(g,SeasonArt.Place(Images,RegionalLife.Root+_town+"-square.png",_session),new(-57,0,914,800));
        else if (char.IsDigit(place[0]))
            UiTheme.DrawImage(g,Images.Get(RoomAtlas.Get(place).Image),
                _artisan==null ? new(0,0,800,540) : new(-193,0,1186,800));
        else if(place=="inn")
            UiTheme.DrawImage(g,Images.Get("assets/final-production-v6/rooms/01/han-bg.png"),CanvasRectangle);
        else if(Enum.TryParse<LocationService>(place,true,out var service))
            UiTheme.DrawImage(g,Images.Get(LocationScreen.ServiceScene(service)),CanvasRectangle);
        else if(_town=="greenford")
            GreenfordArt.Draw(g,Images,night,FlourCartQuest.BakeryClosed(_session),0,_session);
        else RegionalArt.Draw(g,Images,SettlementAtlas.Today(_session,SettlementDrawings.All[_town]),_session,night,0);
        if (_direct)
        {
            var inn=new Inn(_session,_inn!.LocationId);
            InnArt.DrawSmall(g,inn.AvailableNotices().ToArray(),inn);
            InnArt.DrawGuests(g,Images,_guests);
            var active=_guests.First(x=>x.Person==_talk!.Data);
            using var pen=new Pen(Color.FromArgb(230,255,222,159),2);
            g.DrawPolygon(pen,active.Outline);
        }
        UiTheme.Shade(g,CanvasRectangle,_direct ? 24 : 98);
        if(helper && !_direct)
        {
            var sprite=Images.Get(RegionalLife.Root+RegionalDay.Neighbour(_town)+".png");
            int h=Math.Min(196,RegionalLife.Height(_town)*4);
            UiTheme.DrawImageFit(g,sprite,new(317,693-h,166,h));
        }
        if(_artisan!=null)
        {
            using var shade=new SolidBrush(Color.FromArgb(110,24,12,24));
            g.FillEllipse(shade,330,669,140,21);
            int h=Math.Min(276,RegionalLife.Height(_town)*6);
            UiTheme.DrawImageFit(g,Images.Get(RegionalLife.Root+_town+"-local.png"),new(286,681-h,228,h));
        }
        string title=_visitor.Id!="" ? _visitor.Name : _artisan!=null ? _artisan.Person.Name+" · "+Label(place) : _talk is { } chat ? chat.Data.Person.Name+" · "+Label(place)
            : _inn!=null ? "Handakiler" : _town=="greenford" ? "Yeşilgeçit" : SettlementDrawings.All[_town].Name;
        // Kişiyle konuşurken panel yukarı uzar, alttaki boşluğa kişisel değerler gelir.
        int up=Bonded!=null ? 25 : 0;
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(41,32-up,718,224+up));
        UiTheme.DrawTextCentered(g,$"{title}    ·    {_session.Hour:00}.00",UiTheme.Heading,UiTheme.Gold,new(65,49-up,670,38));
        string text=_newsText ?? _talk?.Current?.Dialogue ?? Hint("Birini seçerek konuş. Nerede olduğunu adının yanında görebilirsin.");
        if(_talk!=null && (_newsText==null?_talk.Current!=null:_newsText==_spokenNews))
        {
            string speaker=_talk.Data.Person.NpcId;
            if(_speech?.Text!=text || _speech.Speaker!=speaker)
            {
                _speech?.Dispose();
                _speech=new YelSpeech(Host,speaker,text);
                _speechStart=Environment.TickCount64;
                _faceClock.Start();
                _speech.Play();
            }
            int ms=PreviewMs??(int)(Environment.TickCount64-_speechStart);
            YelFace.Draw(g,Images,speaker,false,new(62,85-up,126,126),_speech.Jaw(ms),ms,true);
            UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(200,88-up,535,118));
        }
        else
        {
            _faceClock.Stop();
            _speech?.Dispose();
            _speech=null;
            if (_visitor.Id!="")
            {
                UiTheme.DrawImageFit(g,Images.Get($"characters/portraits-v2/{_visitor.Id}.png"),new(59,76-up,138,138));
                UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(205,86-up,524,122));
            }
            else DrawLine(g,text,up);
        }
        if(_picture!="")
        {
            var frame=new Rectangle(232,262,336,227);
            UiTheme.DrawImageFit(g,Images.Get($"assets/final-production-v6/story/cinematics/local-quests/{_picture}.png"),frame);
            using var border=new Pen(UiTheme.Gold);
            g.DrawRectangle(border,frame);
        }
        if(_meeting!=null)PaintMeeting(g,_meeting);
        UiTheme.DrawTextCentered(g,_result!="" ? _result : _talk==null ? $"Gün {_session.Day}" : _talk.Data.Person.Job,
            UiTheme.Small,UiTheme.Gold,new(65,209-up,670,31));
    }
}
