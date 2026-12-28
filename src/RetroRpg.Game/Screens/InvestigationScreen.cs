using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Aynı kontrol yerel kapıları, uzak durakları ve odanın içini gösterir.
internal sealed class InvestigationScreen : RoomScreen
{
    private const int PageSize = 6;
    private readonly GameSession _session;
    private readonly bool _fromStory;
    private readonly bool _fromVillage;
    private readonly RoomSite? _local;
    private readonly Dictionary<PixelButton, (string Image, bool Board, string Title, string Detail)> _cards = [];
    private readonly List<PixelButton> _objects = [];
    private ExploreRoom? _room;
    private static readonly ExploreRoom[] InnDoors =
    [
        new("01-01","Hanın ortak salonu","01/han-bg.png"),
        new("01-02","İlan panosu","01/pano-bg.png")
    ];
    private int _selected = -1;
    private PixelButton? _follow;
    private PixelButton? _book;          // Kanıt Defteri. İlk izden sonra görünür.
    private ExploreRoom? _next;
    private RoomSite? _destination;
    internal int SelectedIndex => _selected;
    internal string? RoomId => _room?.Id;
    private bool _routes;
    private int _page;
    private int _pages;
    private string _message = "";
    private StoryProgress Story => _session.Story;

    internal InvestigationScreen(MainGameForm host, GameSession session, bool story, bool village) : base(host)
    {
        _session = session;
        _fromStory = story;
        _fromVillage = village;
        _local = RoomAtlas.Sites.FirstOrDefault(x => x.Hex == session.CurrentHex);
        if (session.CurrentHex == Echoes.GraveHex) Story.SetFlag("echo:grave");
        ListRooms(village || !LocalRooms().Any());
    }

    internal void StartRoom(string id)
    {
        var room = _fromStory ? RoomAtlas.Get(id) : LocalRooms().FirstOrDefault(r => r.Id == id);
        if (room != null) OpenRoom(room);
    }

    private IEnumerable<ExploreRoom> Available(RoomSite site)
    {
        foreach (var room in site.Rooms)
            if (room.Open(Story) && (room.Id != "02-10" || !FlourCartQuest.BakeryClosed(_session))) yield return room;
        if (site.Hex == StoryCatalog.Greenford)
            foreach (var door in InnDoors) yield return door;
    }

    private IEnumerable<ExploreRoom> LocalRooms() => _local == null ? [] : Available(_local);

    private void RouteTo(RoomSite destination)
    {
        Host.ShowMapAt(destination.Hex);
    }

    private void Reset()
    {
        ResetTargets();
        _objects.Clear();
        _cards.Clear();
        _follow = null;
        _book = null;
        _next = null;
        _destination = null;
        _selected = -1;
        _message = "";
    }

    private void Menu(int x, int w, string text, Action action) =>
        Target(new(x,726,w,53),text,action,menu:true);

    private void ListRooms(bool routes, int page = 0)
    {
        if (_fromVillage && !routes) { Host.CloseRooms(); return; }
        Reset();
        _room = null;
        _routes = routes;
        var sites = RoomAtlas.Sites.Where(s => Available(s).Any()).ToList();
        sites.Add(new(WorldLocationCatalog.DeltaVillage,"Sazlık Köyü",[]));
        sites.Add(new(WorldLocationCatalog.GoldPort,"Altın Liman",[]));
        sites.Add(new(WorldLocationCatalog.SaltRoad,"Tuz Yolu Kervansarayı",[]));
        var rooms = LocalRooms().ToList();
        int count = routes ? sites.Count : rooms.Count;
        _pages = Math.Max(1,(count+PageSize-1)/PageSize);
        _page = (page + _pages) % _pages;
        for (int i=0; i<PageSize && _page*PageSize+i<count; i++)
        {
            int index = _page*PageSize+i;
            var site = routes ? sites[index] : _local!;
            Rectangle box = new(30+376*(i%2),107+189*(i/2),364,177);
            if (routes)
            {
                var tile = _session.Map.Get(site.Hex)!;
                var plan = SettlementAtlas.Find(tile,WorldLocationCatalog.FindAt(tile));
                var preview = site.Hex == StoryCatalog.Greenford ? GreenfordArt.FileName :
                    plan?.Asset ?? Available(site).First().Image;
                bool here = site.Hex==_session.CurrentHex;
                var entry=Target(box,site.Name,()=>
                {
                    if (!here) RouteTo(site);
                    else if (_fromVillage) Host.CloseRooms();
                    else ListRooms(false);
                });
                string caption=here ? "BURADASIN" : "ROTA ÇİZ";
                int countHere=Available(site).Count();
                if (countHere>0) caption+=$"  ·  {countHere} mekân";
                _cards.Add(entry,(preview,false,site.Name,caption));
                continue;
            }
            var room = rooms[index];
            int seen = room.Count(Story);
            string detail = room.Id is "07-07" or "07-08" && !_session.Flags.ContainsKey("access:windmill-fort:Barracks") ? "Muhafızla konuş"
                : room.Id == "01-01" ? "Hancı ile konuş" : room.Id == "01-02" ? "İlanları oku"
                : seen == room.Points.Length ? "İncelendi" : $"Bulgu  {seen} / {room.Points.Length}";
            var button=Target(box,room.Name,()=>OpenRoom(room));
            _cards.Add(button,(room.Image,room.Id=="01-02",room.Name,detail));
        }
        Menu(22,158,"GERİ",Back);
        if (_pages > 1)
        {
            Menu(193,148,"ÖNCEKİ",()=>ListRooms(routes,_page-1));
            Menu(355,148,"SONRAKİ",()=>ListRooms(routes,_page+1));
        }
        if (!routes || rooms.Count > 0) Menu(518,258,routes ? "YAKINDAKİLER" : "TÜM DURAKLAR",()=>ListRooms(!routes));
        Invalidate();
    }

    private void OpenRoom(ExploreRoom room)
    {
        if (room.Id is "07-07" or "07-08" && !_session.Flags.ContainsKey("access:windmill-fort:Barracks"))
        {
            var fort = FrontierRegion.All.Single(r => r.Id == "windmill-steppe").Settlement!;
            Host.ShowGuardDialogue(fort, LocationService.Barracks);
            return;
        }
        if (room.Id is "01-01" or "01-02")
        {
            Host.ShowInn(new VillageLocation("greenford","Yeşilgeçit"),room.Id == "01-02");
            return;
        }
        Reset();
        _room = room;
        for (int i=0;i<room.Points.Length;i++)
        {
            int index = i;
            var p = room.Points[i];
            _objects.Add(Target(p.Bounds,p.Name,()=>Inspect(index)));
        }
        if (!_fromStory && FaithDoor.InRoom(room.Id) is { } shrine)
            Target(shrine.Spot,shrine.Name,()=>Host.Cover(shrine.Open(Host,_session)));
        Menu(20,178,_fromStory ? "SAHNEYE DÖN" : _fromVillage ? "GERİ DÖN" : "GERİ",Back);
        Menu(211,173,"İPUCU",HintNext);
        if (!_fromStory)
        {
            if (room.Id == "02-10" && GreenfordDay.Selling(_session))
                Menu(403,371,"EKMEK SATIN AL",()=>Host.ShowShop(new VillageLocation("greenford","Yeşilgeçit"),LocationService.Market,true));
            else if (StoryDirector.EventOnSearch(_session,_session.CurrentHex) is { } e && RoomAtlas.ForEvent(e.Id) == room.Id)
                Menu(403,371,"GÖREVE DEVAM ET",()=>Host.ShowStory(e));
            else if (room.Id == "09-01" && Echoes.Heard(Story,9) && !Echoes.PathOpen(Story))
                Menu(403,371,"KROKİYİ IŞIĞA TUT",()=>Host.Cover(new PeaksScreen(Host,_session)));
            else _follow = Target(new(403,726,371,53),"TÜM DURAKLAR",Follow,menu:true);
        }
        if (!_fromStory && EvidenceScreen.Has(Story))
            _book = Target(new(14,12,122,48),"DEFTER",()=>Host.Cover(new EvidenceScreen(Host,_session)),small:true);

        Invalidate();
    }

    private void Follow()
    {
        if (_next == null || _destination == null) ListRooms(true);
        else if (_destination == _local) OpenRoom(_next);
        else RouteTo(_destination);
    }

    private void UpdateExit()
    {
        if (_follow == null) return;
        string? link = RoomAtlas.LeadsTo(_room!.Id,_selected,Story);
        _destination = RoomAtlas.Sites.FirstOrDefault(s=>s.Rooms.Any(r=>r.Id==link && r.Open(Story)));
        _next = _destination?.Rooms.Single(r=>r.Id==link);
        _follow.Text = _next == null ? "TÜM DURAKLAR" : _destination == _local
            ? "GİT · " + _next.Name : "ROTA · " + _destination!.Name;
    }

    // Daha önce bakılmış nokta yeni bir iz taşıyor olabilir.
    private bool News(int point) => Echoes.At(_session,_room!.Id,_room.Points[point].Name) is { } clue && !Echoes.Has(Story,clue.Id)
        || Dragons.At(_session,_room.Id,_room.Points[point].Name) is { } rumor && !Dragons.Heard(Story,rumor);

    // Yankıdan ya da krokiden dönünce oda yeni bilgiyle açılır.
    public override void OnResumed()
    {
        base.OnResumed();
        if (_room != null) OpenRoom(_room);
    }

    private void HintNext()
    {
        int i = Enumerable.Range(0,_objects.Count).FirstOrDefault(n => !_room!.Found(Story,n) || News(n),-1);
        if (i<0) i = (_selected+1)%_objects.Count;
        FocusTarget(i);
        _selected = -1;
        UpdateExit();
        _message = "İşaretli nesneyi incelemek için tıkla veya Enter’a bas.";
    }

    private void DrawLedger(Graphics g)
    {
        // Küçük defter masanın üzerindedir. Açılan kayıt diğer bulguları kapatmaz.
        void Box(int color,int x,int y,int w,int h)=>GreenfordArt.Box(g,color,x,y,w,h);
        Box(0x301414,367,332,58,18);
        Box(0xa73427,369,331,54,15);
        Box(0xefa949,371,334,50,2);
        Box(0xf5cd89,373,343,49,4);
        Box(0x54211b,376,331,4,16);
        Box(0xbd8736,395,336,9,5);
        if(_selected!=1)return;
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(142,102,516,196));
        UiTheme.DrawTextCentered(g,"HASAT DEFTERİ",UiTheme.Heading,UiTheme.Gold,new(160,118,480,34));
        UiTheme.DrawTextCentered(g,"Tilda Karaharman    ·    9 çuval",UiTheme.Body,UiTheme.Text,new(162,161,476,32));
        Box(0x956639,174,201,452,2);
        UiTheme.DrawTextCentered(g,"Eski ayar    ·    Çuval başına −2 avuç",UiTheme.Small,UiTheme.Text,new(154,209,492,30));
        UiTheme.DrawTextCentered(g,"Eksik pay    ·    18 avuç",UiTheme.Body,UiTheme.Gold,new(154,244,492,32));
    }

    private string _found = "";   // Az önce deftere giren izin adı.
    private void Inspect(int index)
    {
        _found = "";
        var room = _room!;
        _selected = index;
        _message = room.Points[index].Text;
        if (room.Id=="06-03" && RootsQuest.SilentRoot(_session,index) is { Length: > 0 } silent) _message=silent;
        if (!_fromStory && room.Id=="07-02" && _session.Living.InspectLedger(index) is string evidence)
        {
            _message=evidence;
            if(room.Found(Story,index))Host.Autosave();
        }
        // Sırası gelen iz deftere girer. Aynı nokta daha önce başka bir şey söylemiş olabilir.
        if (RoomNotes.Read(_session, room.Id, room.Points[index].Name) is { } note)
        {
            // Yeni iz defterin düğmesini ya da sıradaki görev adımını açabilir, düğmeler yeniden kurulur.
            OpenRoom(room);
            _selected = index;
            _message = note.Text;
            _found = note.Found;
            if (_found != "") CombatAudio.Play(CombatSound.PageForward);
            if (!_fromStory) Host.Autosave();
        }
        if (room.Id == "05-04")
            CombatAudio.Play(new[] { CombatSound.BellLow,CombatSound.BellMid,CombatSound.BellHigh }[index]);
        if (!room.Found(Story,index))
        {
            Story.SetFlag($"room:{room.Id}:{index}");
            // Hikâye olayının kendi kayıt sınırını koru.
            if (!_fromStory) Host.Autosave();
        }
        UpdateExit();
        Invalidate();
    }

    protected override void Back()
    {
        if (_fromStory || _fromVillage) { Host.CloseRooms(); return; }
        if (_room != null) { ListRooms(false,LocalRooms().ToList().IndexOf(_room)/PageSize); return; }
        if (_routes && LocalRooms().Any()) { ListRooms(false); return; }
        Host.CloseRooms();
    }

    public override void HandleKey(Keys key)
    {
        if (key == Keys.M) Host.CloseRooms();
        else if (_room != null && key == Keys.H) HintNext();
        else if (_room != null && key >= Keys.D1 && key - Keys.D1 < _objects.Count) Inspect(key-Keys.D1);
        else if (_room == null && key is Keys.PageUp or Keys.PageDown) ListRooms(_routes,_page+(key == Keys.PageUp ? -1 : 1));
        else base.HandleKey(key);
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (button.Skin != null)
        {
            base.DrawButton(g,button);
            if (button == _book && EvidenceScreen.Ready(Story)) EvidenceScreen.DrawLight(g,new(button.Bounds.Right-12,button.Bounds.Y+10));
            return;
        }
        if (!_cards.TryGetValue(button,out var card)) { DrawMarker(g,button,72); return; }
        var b = button.Bounds;
        bool active = button.Selected || button.IsHovered;
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,b);
        var pic = new Rectangle(b.X+11,b.Y+10,b.Width-22,100);
        if (Images.Get(card.Image) is Image image)
        {
            int h = image.Width*pic.Height/pic.Width;
            g.DrawImage(image,pic,new Rectangle(0,(image.Height-h)/2,image.Width,h),GraphicsUnit.Pixel);
        }
        if (card.Board)
        {
            var inn = new Inn(_session,"greenford");
            var state = g.Save();
            g.SetClip(pic,System.Drawing.Drawing2D.CombineMode.Intersect);
            g.TranslateTransform(pic.X+96-330,pic.Y+2-270);
            InnArt.DrawSmall(g,inn.AvailableNotices().ToArray(),inn);
            g.Restore(state);
        }
        if (active) g.DrawRectangle(Pens.White,Rectangle.Inflate(pic,1,1));
        else UiTheme.Shade(g,pic,40);
        UiTheme.DrawTextCentered(g,card.Title,UiTheme.Body,active ? Color.White : UiTheme.Gold,new(b.X+10,b.Y+110,b.Width-20,29));
        UiTheme.DrawTextCentered(g,card.Detail,UiTheme.Small,UiTheme.Text,new(b.X+12,b.Y+138,b.Width-24,24));
    }

    protected override void Draw(Graphics g)
    {
        if (_room == null)
        {
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(24,12,752,82));
            string title = _routes ? "YOL DURAKLARI" : _local!.Name;
            UiTheme.DrawTextCentered(g,title,UiTheme.Heading,UiTheme.Gold,new(50,22,700,34));
            UiTheme.DrawTextCentered(g,_routes ? "Bir durak seç, ardından rotanı haritada onayla." : "İçeri girmek için bir mekân seç.",
                UiTheme.Small,UiTheme.Text,new(42,54,716,27));
            UiTheme.DrawTextCentered(g,$"{_page+1} / {_pages}",UiTheme.Body,UiTheme.Gold,new(310,680,180,35));
            return;
        }
        var room = _room;
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,0,800,72));
        UiTheme.DrawTextCentered(g,room.Name,UiTheme.Heading,UiTheme.Gold,_book == null ? new(16,12,592,48) : new(140,12,466,48));
        UiTheme.DrawTextCentered(g,$"BULGU  {room.Count(Story)} / {room.Points.Length}",UiTheme.Small,UiTheme.Text,new(610,13,170,45));
        UiTheme.DrawImage(g,Images.Get(room.Image),new(0,72,800,540));
        if (room.Id == "05-04") RoomProps.Bells(g,72);
        FaithDoor.DrawRoom(g,room.Id);
        if(room.Id=="07-02" && _session.Living.LedgerStatus=="active")DrawLedger(g);
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(0,612,800,188));
        string text = _message.Length>0 ? _message : "Nesnelerin üzerine gel ve incele. Yön tuşlarıyla seçebilir, Enter ile bakabilirsin.";
        if(room.Id=="07-02" && _session.Living.LedgerStep=="inspect" && _selected<0)
            text="On Sekiz Avuç · Çuvalları, kâtip masasını ve teraziyi incele.";
        if (_selected>=0)
        {
            string label=room.Points[_selected].Name;
            if(room.Id=="07-02" && _session.Living.LedgerStep=="merchant")label+="   ·   Kanıtlar tamam, Tovin’le konuş";
            if(_found!="")label="DEFTERE YAZILDI   ·   "+_found;
            UiTheme.DrawTextCentered(g,label,UiTheme.Small,UiTheme.Gold,new(28,622,744,26));
            UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(35,648,730,68));
        }
        else UiTheme.DrawWrappedFit(g,text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(45,628,710,83));
    }
}
