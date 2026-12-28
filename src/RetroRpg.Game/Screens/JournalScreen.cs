using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal enum JournalFilter { Active, Finished, All }

// Günlük, StoryProgress içindeki gerçek görevleri gösterir: sol listede başlıklar, parşömende açıklama,
// aktif hedef ve not; alt panelde hedefler, sağ altta üç Yol Taşı'nın durumu.
internal sealed class JournalScreen : GameScreen
{
    private const int RowsPerPage = 7;
    private readonly GameSession _session;
    private readonly List<PixelButton> _rows = [];
    private readonly PixelButton[] _tabs;
    private readonly PixelButton _previous;
    private readonly PixelButton _next;
    private readonly PixelButton _route;
    private readonly PixelButton _abandon;
    private readonly PixelButton? _book;
    private string? _confirmId;
    private JournalFilter _filter = JournalFilter.Active;
    private int _page;
    private int _selected;

    internal override bool SavesOnLeave => true;
    public JournalScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        for (int i = 0; i < RowsPerPage; i++)
        {
            int index = i;
            _rows.Add(AddButton(new PixelButton(new Rectangle(52,188+i*65,283,58),"",()=>Select(_page*RowsPerPage+index))
                { Skin=PixelButton.Medium,Font=UiTheme.Body }));
        }
        string[] tabNames = ["AKTİF", "BİTEN", "TÜMÜ"];
        // İlk iz bulunana kadar defterin düğmesi de yoktur.
        bool book = EvidenceScreen.Has(session.Story);
        int step = book ? 72 : 96;
        if (book) _book = AddButton(new PixelButton(new Rectangle(268,130,67,46),"İZLER",()=>Host.Cover(new EvidenceScreen(Host,_session)))
            { Skin=PixelButton.Medium,Font=UiTheme.Small });
        _tabs = new PixelButton[tabNames.Length];
        for (int i = 0; i < tabNames.Length; i++)
        {
            var filter = (JournalFilter)i;
            _tabs[i] = AddButton(new PixelButton(new Rectangle(52+i*step,130,step-5,46),tabNames[i],()=>SetFilter(filter))
                { Skin=PixelButton.Medium,Font=UiTheme.Small });
        }
        _previous = AddButton(new PixelButton(new Rectangle(52, 650, 129, 50), "ÖNCEKİ", () => Turn(-1)) { Skin = PixelButton.Medium });
        _next = AddButton(new PixelButton(new Rectangle(206, 650, 129, 50), "SONRAKİ", () => Turn(1)) { Skin = PixelButton.Medium });
        AddButton(new PixelButton(new Rectangle(545, 710, 210, 54), "HARİTAYA DÖN", () => Host.ShowMap()) { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _abandon = AddButton(new PixelButton(new Rectangle(52,708,283,48),"GÖREVİ BIRAK",Abandon)
            { Skin=PixelButton.Medium,Font=UiTheme.Small });
        _route = AddButton(new PixelButton(new Rectangle(356, 710, 182, 54), "ROTAYI GÖSTER", PreviewRoute) { Skin = PixelButton.Medium });
        RefreshRows();
    }

    private QuestObjective? Target()
    {
        var quest=ListedQuests.ElementAtOrDefault(_selected);
        if(quest?.ActiveObjective is not { } objective) return null;
        if(QuestSteps.For(_session,quest) is { Length:>0 } step) objective=objective with {Text=step};
        if(quest.Id!=StoryCatalog.MainTwo) return objective;
        // Üç taşın ana kaydı da ilk eksik taşın yolunu gösterebilir.
        return objective.Id switch {
            "root"=>objective with {Site=StoryCatalog.RootSite},
            "sky"=>objective with {Site=StoryCatalog.SkySite},
            "sun"=>objective with {Site=StoryCatalog.SunSite},
            _=>objective
        };
    }

    private void PreviewRoute()
    {
        if(Target()?.Site is not { } target) return;
        Host.ShowMap();
        if (Host.CurrentScreen is MapScreen map) map.PreviewObjective(target);
    }

    private void Select(int index)
    {
        _selected=Math.Clamp(index,0,Math.Max(0,ListedQuests.Count-1));
        _page=_selected/RowsPerPage;
        RefreshRows();
    }

    // Aktif görevler önce ana görevler gelecek biçimde, katalog sırasıyla listelenir.
    private IReadOnlyList<Quest> ListedQuests => _session.Story.Quests.Values.Concat(_session.Living.JournalQuests()).Concat(_session.Justice.JournalQuests()).Concat(_session.Factions.JournalQuests()).Concat(RetroRpg.Core.World.Faith.JournalQuests(_session)).Where(x => _filter switch
    {
        JournalFilter.Active => x.Status == QuestStatus.Active,
        JournalFilter.Finished => x.Status is QuestStatus.Completed or QuestStatus.Failed,
        _ => x.Status != QuestStatus.NotStarted
    }).ToArray();

    private void SetFilter(JournalFilter filter)
    {
        _filter = filter;
        _page = 0;
        _selected = 0;
        RefreshRows();
    }

    private void Turn(int step)
    {
        int pages = Math.Max(1, (ListedQuests.Count + RowsPerPage - 1) / RowsPerPage);
        _page = Math.Clamp(_page + step, 0, pages - 1);
        _selected = _page * RowsPerPage;
        RefreshRows();
    }

    private void Abandon()
    {
        if(ListedQuests.ElementAtOrDefault(_selected) is not {} quest || !_abandon.Visible) return;
        if(_confirmId!=quest.Id)
        {
            _confirmId=quest.Id;
            _abandon.Text="BIRAKMAYI ONAYLA";
            Invalidate();
            return;
        }
        _session.Living.Abandon(quest.Id);
        Host.Autosave();
        Select(_selected);
    }

    private void RefreshRows()
    {
        var quests=ListedQuests;
        _confirmId=null;
        _abandon.Text="GÖREVİ BIRAK";
        _abandon.Visible=quests.ElementAtOrDefault(_selected) is {Status:QuestStatus.Active} active &&
            active.Id.StartsWith("living-",StringComparison.Ordinal);
        _route.Visible=Target()?.Site!=null;
        for(int i=0;i<RowsPerPage;i++)
        {
            int index=_page*RowsPerPage+i;
            var row=_rows[i];
            row.Visible=index<quests.Count;
            row.Selected=index==_selected;
            if(row.Visible) row.Text=quests[index].Title;
        }
        for(int i=0;i<_tabs.Length;i++) _tabs[i].Selected=(int)_filter==i;
        _previous.Enabled=_page>0;
        _next.Enabled=(_page+1)*RowsPerPage<quests.Count;
        Invalidate();
    }

    public override void HandleKey(Keys key)
    {
        if (key==Keys.Escape) Host.ShowMap();
        else if(key==Keys.Up) Select(_selected-1);
        else if(key==Keys.Down) Select(_selected+1);
        else if(key==Keys.Enter) PreviewRoute();
        else if(key==Keys.PageUp) Turn(-1);
        else if(key==Keys.PageDown) Turn(1);
        else if(key==Keys.Tab) SetFilter((JournalFilter)(((int)_filter+1)%3));
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g,Images.Get(CreationLayout.Balcony),CanvasRectangle);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(40,38,720,70));
        UiTheme.DrawText(g,"GÖREV GÜNLÜĞÜ",UiTheme.Title,UiTheme.Gold,61,52);
        DrawWaystones(g);
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(40,117,307,649));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(356,117,404,584));
        var quests=ListedQuests;
        int pages=Math.Max(1,(quests.Count+RowsPerPage-1)/RowsPerPage);
        if(!_abandon.Visible) UiTheme.DrawTextCentered(g,$"{quests.Count} görev   ·   Sayfa {_page+1}/{pages}",UiTheme.Small,UiTheme.Text,new(51,711,284,40));
        if (quests.Count==0)
            UiTheme.DrawWrappedCentered(g,"Bu listede henüz görev yok.",UiTheme.Body,UiTheme.Text,new(380,310,350,112));
        else DrawDetails(g,quests[_selected]);
    }

    private void DrawDetails(Graphics g,Quest quest)
    {
        UiTheme.DrawImageFit(g,Images.Get(QuestIcon(quest)),new(375,140,68,68));
        UiTheme.DrawWrappedCentered(g,quest.Title,UiTheme.Heading,UiTheme.Gold,new(447,130,293,62));
        Color status=quest.Status==QuestStatus.Failed ? UiTheme.Danger : quest.Status==QuestStatus.Completed ? UiTheme.Success : UiTheme.Muted;
        UiTheme.DrawTextCentered(g,$"{quest.KindName} · {quest.StatusName}",UiTheme.Small,status,new(446,193,298,29));
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new(372,236,372,157));
        var target=Target();
        string heading=target==null ? "SONUÇ" : "SIRADAKİ ADIM";
        string info=target?.Text ?? quest.Note ?? (quest.Status==QuestStatus.Failed ? "Görev başarısız oldu." : "Görevi tamamladın.");
        UiTheme.DrawTextCentered(g,heading,UiTheme.Body,UiTheme.Gold,new(380,245,356,31));
        UiTheme.DrawWrappedCentered(g,Format(info),UiTheme.Body,UiTheme.Text,new(387,276,342,107));

        IReadOnlyList<QuestObjective> objectives=quest.Objectives;
        if(quest is MainQuest { UsingAlternative:true, Alternative:QuestObjective alternative }) objectives=[.. objectives,alternative];
        // Yan işte sıradaki durak bilinir, ondan sonrası oraya varınca öğrenilir.
        if(quest is SideQuest) objectives=[.. objectives.Where(x=>quest.IsObjectiveDone(x.Id) || x.Id==target?.Id)];
        objectives=[.. objectives.Take(4)];
        int list=690-objectives.Count*39;
        string note=target!=null && quest.Note!=null ? Format(quest.Note) : "";
        UiTheme.DrawTextCentered(g,"ÖZET",UiTheme.Small,UiTheme.Gold,new(379,400,358,24));
        var about=new Rectangle(379,424,358,list-430);
        string story=Format(quest.Description);
        if(note!="")
        {
            // Üstte özet, altta kalan süre, taşınan eşya ya da son not durur.
            int last=UiTheme.TextHeight(g,note,UiTheme.Small,358)+4;
            UiTheme.DrawWrappedCentered(g,note,UiTheme.Small,UiTheme.Gold,new(379,about.Bottom-last,358,last));
            about.Height-=last+6;
        }
        int height=UiTheme.TextHeight(g,story,UiTheme.Body,358)+4;
        about.Height=Math.Min(about.Height,height<=about.Height ? height : UiTheme.TextHeight(g,story,UiTheme.Small,358)+4);
        UiTheme.DrawWrappedFit(g,story,UiTheme.Body,UiTheme.Small,UiTheme.Text,about);
        int row=0;
        foreach(var item in objectives)
        {
            bool done=quest.IsObjectiveDone(item.Id);
            bool current=item.Id==target?.Id;
            int y=list+row++*39;
            Color color=done ? UiTheme.Success : current ? UiTheme.Gold : UiTheme.Muted;
            using var brush=new SolidBrush(color);
            using var outline=new Pen(color,2);
            if(done) g.FillRectangle(brush,395,y+12,12,12);
            else g.DrawRectangle(outline,395,y+12,12,12);
            UiTheme.DrawTextCentered(g,Format(item.Label),UiTheme.Small,color,new(421,y,304,36));
        }
    }

    private void DrawWaystones(Graphics g)
    {
        string[] ids=[StoryCatalog.RootQuest,StoryCatalog.SkyQuest,StoryCatalog.SunQuest];
        UiTheme.DrawTextCentered(g,$"Yol Taşları {_session.Story.CompletedWaystones}/3",UiTheme.Body,UiTheme.Text,new(387,50,190,43));
        for(int i=0;i<ids.Length;i++)
        {
            Quest stone=_session.Story.Quest(ids[i]);
            var area=new Rectangle(582+i*55,47,48,48);
            UiTheme.DrawImageFit(g,Images.Get(QuestIcon(stone)),area);
            if(stone.Status!=QuestStatus.Completed) UiTheme.Shade(g,area,125);
        }
    }

    protected override void DrawTop(Graphics g)
    {
        if (_book is not null && EvidenceScreen.Ready(_session.Story)) EvidenceScreen.DrawLight(g,new(_book.Bounds.Right-8,_book.Bounds.Y+8));
    }

    private string Format(string text) => StoryText.Format(_session, text);

    internal static string QuestIcon(Quest quest) => quest switch
    {
        PostQuest => "items/item-pack-02/icons/quest-relics/21-sealed-letter.png",
        PassQuest => "items/item-pack-02/icons/quest-relics/07-phoenix-feather.png",
        LampQuest => "items/item-pack-02/icons/camp-tools/14-lantern.png",
        TollQuest => "items/item-pack-02/icons/quest-relics/03-royal-seal.png",
        AshQuest { Id: AshHighlands.Kiln } => "items/item-pack-02/icons/quest-relics/15-cursed-mirror.png",
        AshQuest => "items/item-pack-02/icons/camp-tools/18-climbing-rope.png",
        WaystoneQuest { StoneId: "root" } => "items/item-pack-02/icons/quest-relics/18-forest-seed.png",
        WaystoneQuest { StoneId: "sky" } => "items/item-pack-02/icons/quest-relics/13-storm-pearl.png",
        WaystoneQuest => "items/item-pack-02/icons/quest-relics/09-sun-medallion.png",
        RetroRpg.Core.World.FaithRecord => "items/item-pack-02/icons/quest-relics/09-sun-medallion.png",
        RetroRpg.Core.World.GuildRecord => "items/item-pack-02/icons/quest-relics/03-royal-seal.png",
        RetroRpg.Core.World.LawRecord => "items/item-pack-02/icons/quest-relics/22-blood-contract.png",
        SideQuest => "items/item-pack-02/icons/quest-relics/14-haunted-locket.png",
        _ when quest.Id == StoryCatalog.MainOne => "items/item-pack-02/icons/quest-relics/24-world-map-fragment.png",
        _ => "items/item-pack-02/icons/quest-relics/02-eye-sigil.png"
    };

    // Yalnız --screenshots QA akışı kullanır.
    internal void SelectForQa(JournalFilter filter, int index)
    {
        SetFilter(filter);
        Select(index);
    }
}
