using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class RegionalScreen : SettlementScreen
{
    private readonly SettlementPlan _plan;
    private readonly WorldLocation? _location;
    private readonly bool _roadside;
    private readonly Dictionary<SettlementDoor,string[]> _groups;
    private readonly StoryEvent? _quest;
    private string? _panel;
    private string _text="";
    private LocationService? _service;
    private int _options;
    protected override bool InMenu => _panel!=null || base.InMenu;
    protected override string? TownKey => _roadside ? null : _plan.Key;
    protected override string Place => _location?.Name ?? _plan.Name;
    internal string? Panel => _panel;
    internal int? PreviewTick;
    protected override bool HasHourButton=>HasCourtyard;
    protected override string TimeHint
    {
        get
        {
            if(!HasCourtyard)return base.TimeHint;
            string weather=RegionalDay.Weather(_plan.Key,Session);
            string label=weather==""?RegionalDay.Activity(_plan.Key,Session):weather;
            return $"{Session.Weather.DateText} · {Session.Hour:00}.00 · {label}";
        }
    }

    private void NextHour()
    {
        Session.AdvanceHours(1);
        ShowVillage();
        Host.Autosave();
    }

    internal string MapKey => _plan.Key;

    internal RegionalScreen(MainGameForm host,GameSession session,SettlementPlan plan,WorldLocation? location,
        LocationService? entered=null,string? message=null) : base(host,session)
    {
        _plan=plan;
        _location=location;
        var site=RoomAtlas.Sites.FirstOrDefault(s=>s.Hex==session.CurrentHex);
        _roadside=location!=null && !SettlementAtlas.IsNamed(location);
        _groups=SettlementAtlas.Destinations(plan,location,site);
        _quest=StoryDirector.EventOnSearch(Session,Session.CurrentHex);
        ShowVillage();
        if (entered is LocationService service) Visit(service,message);
    }

    private string Label(string key) => key switch
    {
        "custom"=>Custom.Action, "memory"=>"O günü hatırla",
        "Inn"=>"Han", "Market"=>"Pazar", "Healer"=>"Şifacı", "Temple"=>"Tapınak",
        "Blacksmith"=>"Demirci", "Barracks"=>"Kışla", "WarRoom"=>"Savaş odası", "Dungeon"=>"Zindan",
        "kok-before"=>Session.World.RootsMoved ? "Eski Kökiskele" : "Yanan oyma evler",
        "cage"=>"Güney Vinci", "hall"=>"Çan Salonu", "cistern"=>"Sarnıç", "rails"=>"Ray Makası",
        "pier"=>"Küçük İskele", "local"=>"Yöre", "valve"=>"Giriş defteri",
        _=>RoomAtlas.Get(key).Name
    };

    internal string[] Available(SettlementDoor door) => _groups[door].Where(id=>
        Enum.TryParse<LocationService>(id,out _) || SettlementAtlas.Extra(id) || RoomAtlas.Get(id).Open(Session.Story)).ToArray();

    private SettlementCustom Custom => SettlementCustom.For(_plan.Key);
    private string CustomKey => "custom:"+_plan.Key;

    internal void ResumeTown() => ShowVillage();

    protected override void PrepareVillage()
    {
        _panel=null;
        _service=null;
        _courtyard=false;
        foreach (var door in _plan.Doors)
        {
            var options=Available(door);
            if (options.Length==0) continue;
            string label=_roadside ? Label(options[0]) : door.Id=="pier" ? BellQuest.PierName(Session) : door.Name;
            if (_roadside && options.Length>1) label+=" ve çevresi";
            string tip=_roadside ? string.Join(" · ",options.Select(Label)) : door.Tip;
            if (tip.Length>48) tip="İçerideki bölümleri görmek için seç.";
            Building(door,()=>EnterBuilding(label,tip,options),label,tip);
        }
        if(HasCourtyard)
        {
            Target(new(548,705,102,32),"G +1 Saat",NextHour,"Bir saat bekle · T ile 12 saat",menu:true);
            Target(new(661,705,124,32),"AVLU · B",OpenCourtyard,menu:true);
        }
        Menu(162,132,"YÖRE",()=>PanelFor(_plan.Name,_plan.Tale,
            _roadside ? [] : [Session.Story.HasFlag(CustomKey) ? "memory" : "custom"]));
        if (_quest!=null)
            Menu(301,151,_plan.Key=="birch" ? "NÖBETE DÖN" : "GÖREV",()=>Host.ShowStory(_quest));
        else if (_location!=null)
            Menu(301,151,"HİZMETLER",()=>PanelFor(Place,"Nereye gitmek istersin?",
                _location.Services.Select(s=>s.ToString()).ToArray()));
        else Menu(301,151,"İPUCU",HintDoor);
        PreparePair();
    }

    private void EnterBuilding(string title,string tip,string[] options)
    {
        if (options.Length==1) Choose(options[0]);
        else PanelFor(title,tip,options);
    }

    private void Choose(string key)
    {
        if (key is "custom" or "memory")
        {
            if (!Session.Story.HasFlag(CustomKey))
            {
                Session.Story.SetFlag(CustomKey);
                Host.Autosave();
            }
            PanelFor(_plan.Name,Custom.Result,[]);
            return;
        }
        if (key is "local" or "valve")
        {
            PanelFor(Label(key),key=="local" ? _plan.Tale :
                "Defterin bugünkü sayfasında iki farklı el yazısı var. Biri suyun gelişini çizgilerle saymış. Diğeri yanlarına suyu bekleyen ailelerin adlarını yazmış.",[]);
            return;
        }
        if (key=="kok-before")
        {
            PanelFor(Label(key),Session.World.RootsMoved
                ? "Eski meydan iki kök duvarının arasında. Kıyıdan yalnız çatılar ve en yüksek daldaki iskele tabelası seçiliyor."
                : RootsQuest.Has(Session,"warned")
                    ? "Eşiklerdeki düğümler çözülmüş. Aileler onları bohçalarına koyup Kızılburç yoluna çıktı."
                    : "Eşiklerdeki düğümler hâlâ bağlı. Seyra her kapının yanına bir isim yazmış. Bazılarının yanında soru işareti var.",[]);
            return;
        }
        if (SettlementAtlas.Extra(key))
        {
            var destination=key switch
            {
                "cage"=>SlateMines.Cage, "hall"=>SlateMines.Hall, "cistern"=>SlateMines.Cistern,
                "rails"=>SlateMines.Rails, _=>BellQuest.Pier
            };
            Host.ShowMapAt(destination);
            return;
        }
        if (Enum.TryParse<LocationService>(key,out var service))
        {
            _panel=null;
            Visit(service);
        }
        else Host.ShowRooms(key);
    }

    private void Visit(LocationService service,string? message=null)
    {
        if (_location==null || !_location.Services.Contains(service)) return;
        switch (service)
        {
            case LocationService.Inn: Host.ShowInn(_location); return;
            case LocationService.Market:
            case LocationService.Blacksmith: Host.ShowShop(_location,service); return;
            case LocationService.Healer:
            case LocationService.Temple: Clinic(service); return;
            case LocationService.Barracks:
            case LocationService.WarRoom:
                bool sponsored=FlourCartQuest.SponsoredAccess(Session,_location.LocationId,service);
                if (!sponsored && !Session.Flags.ContainsKey($"access:{_location.LocationId}:{service}"))
                {
                    Host.ShowGuardDialogue(_location,service);
                    return;
                }
                message ??= sponsored ? "Komutanın kefaletiyle kışlaya girdin." :
                    service==LocationService.Barracks ? "Nöbetçi geçmene izin verdi. Alayın sancakları içeride asılı." :
                    "Komutanların haritasında geçitlere giden yollar işaretli.";
                break;
            case LocationService.Dungeon:
                message ??= "Zindanın kilitli geçidini keşfettin.";
                break;
        }
        Session.Flags[$"location:{_location.LocationId}:{service}"]="visited";
        Host.Autosave();
        _service=service;
        PanelFor(Label(service.ToString()),message ?? "",[]);
    }

    private void PanelFor(string title,string description,string[] options)
    {
        ResetTargets();
        _panel=title;
        _text=description;
        _options=options.Length;
        for(int i=0;i<options.Length;i++)
        {
            string key=options[i];
            Target(new(144,286+57*i,512,50),Label(key),()=>Choose(key),menu:true);
        }
        Target(new(254,_service!=null ? 693 : 312+57*options.Length,292,52),"GERİ DÖN",ShowVillage,menu:true);
        Invalidate();
    }

    protected override void PaintMenu(Graphics g)
    {
        if(_panel==ForgePanel){PaintForge(g);return;}
        if(_courtyard) { DrawCourtyard(g); return; }
        if (_service!=null)
        {
            UiTheme.DrawImage(g,Images.Get(LocationScreen.ServiceScene(_service.Value)),CanvasRectangle);
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(36,530,728,240));
            UiTheme.DrawTextCentered(g,_panel!,UiTheme.Heading,UiTheme.Gold,new(65,552,670,36));
            UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(72,595,656,78));
            return;
        }
        UiTheme.Shade(g,CanvasRectangle,128);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(91,92,618,300+57*_options));
        UiTheme.DrawTextCentered(g,_panel!,UiTheme.Heading,UiTheme.Gold,new(109,118,582,40));
        UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(129,166,542,114));
    }

    protected override void PaintTown(Graphics g,long tick)
    {
        if(_panel==ForgePanel)return;
        RegionalArt.Draw(g,Images,_plan,Session,Night,PreviewTick??tick,!_roadside,PairActive);
        if(!_courtyard)DrawPair(g,false);
    }

    protected override void Dispose(bool disposing)
    {
        if(disposing)_forgeVoice?.Dispose();
        base.Dispose(disposing);
    }
}
