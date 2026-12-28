using RetroRpg.Core.Characters;
using RetroRpg.Core.Assets;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.Rendering;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

internal sealed class MainGameForm : Form
{
    public const int ScreenSize = 800;
    private static readonly int[] WindowSizes = [800, 960, 1200, 1600];
    private GameScreen? _currentScreen;
    private Keys _heldKey;
    private Rectangle _windowedBounds;
    private FormWindowState _windowedState;
    private readonly bool _qaMode;
    private readonly string _audioSettingsPath;
    private readonly string _readingFile;

    // saveDirectory QA'nın oyuncunun gerçek kaydına yazmasını engeller; fixedLogicalSize 800x800 karşılaştırma üretir.
    // play: ayrı klasörde elle oynanan oyun. Ses, fare ve saat gerçek oyundaki gibi çalışır.
    public MainGameForm(string? saveDirectory = null, bool fixedLogicalSize = false, bool play = false)
    {
        _qaMode = fixedLogicalSize;
        IsCheck = saveDirectory is not null && !play;
        GameDesignRoot = GameDesignRootLocator.Locate();
        UiTheme.Initialize(GameDesignRoot);
        Text = "Retro RPG";
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = _qaMode ? FormBorderStyle.FixedSingle : FormBorderStyle.Sizable;
        int initialSize = _qaMode ? ScreenSize : LargestComfortableWindowSize();
        ClientSize = new Size(initialSize, initialSize);
        MinimumSize = new Size(ScreenSize + 16, ScreenSize + 39);
        MaximizeBox = !_qaMode;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = UiTheme.Background;
        KeyPreview = true;

        Assets = DefaultAssetCatalog.Create(GameDesignRoot);
        string dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RetroRpg");
        // Denetim kipleri oyuncunun ayarını ve günlüğünü de değiştirmez.
        _audioSettingsPath = Path.Combine(saveDirectory ?? dataFolder, "audio-settings.json");
        _readingFile=Path.Combine(saveDirectory ?? dataFolder,"reading-mode.txt");
        UiTheme.ReadingMode=File.Exists(_readingFile);
        AudioSettingsData audio = GameMusic.LoadSettings(_audioSettingsPath);
        CombatAudio.SuppressPlayback = IsCheck;
        CombatAudio.SetVolume(audio.EffectsVolume);
        Music = new GameMusic(Path.Combine(GameDesignRoot, GameMusic.Folder), suppressPlayback: IsCheck);
        Music.SetVolume(audio.MusicVolume);
        Ambience = new GameAmbience(Path.Combine(GameDesignRoot, GameAmbience.Folder), suppressPlayback: IsCheck, HeardPlace);
        Ambience.SetVolume(audio.MusicVolume);
        WeatherSound = new GameWeatherSound(Path.Combine(GameDesignRoot, GameWeatherSound.Folder), suppressPlayback: IsCheck, HeardWeather, Ambience.MakeRoom);
        WeatherSound.SetVolume(audio.MusicVolume);
        Saves = new SaveGameService(saveDirectory ?? Path.Combine(dataFolder, "Saves"));
        Images = new UiImages(GameDesignRoot, Path.Combine(saveDirectory ?? dataFolder, "missing-assets.log"));
        WoundedHands = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Point[]>>(
            File.ReadAllText(Path.Combine(GameDesignRoot, CharacterArt.WoundFolder, "weapon-hands.json")))!;
        Tilesets = HexTilesetCatalog.Load(GameDesignRoot);
        Enemies = EnemyCatalog.Load(Path.Combine(GameDesignRoot, "Content", "definitions", "enemies-v1.json"));
        Cinematics = CinematicLibrary.Load(GameDesignRoot);
        GameCursor = Images.CreateCursor("ui/assets/cursors/cursor-default_f00.png");
        Cursor = GameCursor;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F8)
            {
                ToggleReading();
                e.SuppressKeyPress=true;
                return;
            }
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullscreen();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            if (e.Control && e.KeyCode is Keys.Oemplus or Keys.Add)
            {
                ResizeWindow(1);
                e.Handled = true;
                return;
            }
            if (e.Control && e.KeyCode is Keys.OemMinus or Keys.Subtract)
            {
                ResizeWindow(-1);
                e.Handled = true;
                return;
            }
            // Basılı tutulan Enter sayfaları ardı ardına geçmesin. Her basış tek iş yapar.
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                if (_heldKey == e.KeyCode) return;
                _heldKey = e.KeyCode;
            }
            _currentScreen?.HandleKey(e.KeyCode);
        };
        KeyUp += (_, e) => { if (e.KeyCode == _heldKey) _heldKey = Keys.None; };
        Deactivate += (_, _) => _heldKey = Keys.None;
        KeyPress += (_, e) => _currentScreen?.HandleChar(e.KeyChar);
        if (!IsCheck) Shown += (_, _) => ToggleFullscreen();
        ShowMainMenu();
        Screens.WorldMapArt.Preload(Images);
    }

    // Denetim kipi. Gerçek fare konumu ve duvar saati görüntüyü etkilemez.
    internal bool IsCheck { get; }
    public string GameDesignRoot { get; }
    public AssetCatalog Assets { get; }
    public SaveGameService Saves { get; }
    public UiImages Images { get; }
    public IReadOnlyDictionary<string, Point[]> WoundedHands { get; }
    public HexTilesetCatalog Tilesets { get; }
    public EnemyCatalog Enemies { get; }
    public CinematicLibrary Cinematics { get; }
    public Cursor GameCursor { get; }
    public GameMusic Music { get; }
    public GameAmbience Ambience { get; }
    public GameWeatherSound WeatherSound { get; }
    // Açık ekranda duyulan hava. Oda ve dükkânda kısık gelir, menüde ve sinematikte susar.
    internal (Sky Sky, double Share) HeardWeather()
    {
        if (Session is not { } s || _currentScreen is null) return (Sky.Clear, 0);
        return _currentScreen switch
        {
            MainMenuScreen or SettingsScreen or CreationScreen or StorySceneScreen or StoryReelScreen or NoticeScreen or EndingScreen or DeathScreen or SledScreen => (Sky.Clear, 0),
            CombatScreen fight => (fight.Air, .8),
            CampScreen => (s.Camp.Air, 1),
            FaithDreamScreen => (Sky.Clear, 0),
            InnScreen or ShopScreen or LocationScreen or GuildScreen or JusticeScreen or ResidentsScreen or GuardDialogueScreen or InvestigationScreen
                or MineBellScreen or MirrorScreen or PostDeskScreen or FaithPage => (s.Weather.Here, .35),
            InventoryScreen or JournalScreen or CharacterRecordScreen => (s.Weather.Here, .5),
            _ => (s.Weather.Here, 1)
        };
    }
    // Açık ekranda duyulan yer. Saat ilerleyince ses de kendiliğinden değişir.
    internal (string Track, double Share) HeardPlace()
    {
        if (Session is not { } s || _currentScreen is null) return ("", 0);
        string wild = PlaceSounds.Wild(s, s.Map.Get(s.CurrentHex)?.Biome ?? Biome.Plains);
        return _currentScreen switch
        {
            MainMenuScreen or SettingsScreen or CreationScreen or StorySceneScreen or StoryReelScreen or NoticeScreen or EndingScreen or SledScreen => ("", 0),
            DeathScreen => ("eerie", .6),
            CombatScreen fight => (PlaceSounds.Wild(s, fight.Ground), .6),
            CampScreen => (s.Camp.Lit ? "campfire" : wild, 1),
            InnScreen => (PlaceSounds.Inn(s.Hour), 1),
            FaithStoneScreen => (s.Camp.Lit ? "campfire" : wild, 1),
            ShopScreen or LocationScreen or GuildScreen or JusticeScreen or ResidentsScreen or GuardDialogueScreen or InvestigationScreen
                or MineBellScreen or MirrorScreen or PostDeskScreen or FaithPage => (PlaceSounds.Here(s), .35),
            InventoryScreen or JournalScreen or CharacterRecordScreen => (wild, .5),
            SettlementScreen => (PlaceSounds.Here(s), 1),
            _ => (wild, 1)
        };
    }
    public GameSession? Session { get; private set; }
    public GameScreen? CurrentScreen => _currentScreen;
    public bool IsFullscreen { get; private set; }
    public int WindowScalePercent => (int)Math.Round(Math.Min(ClientSize.Width, ClientSize.Height) * 100d / ScreenSize);
    public int MusicVolume => Music.Volume;
    public int EffectsVolume => CombatAudio.Volume;

    public bool HasSave => Saves.Latest() is not null;

    // Yeni oyun ve kayıt yükleme aynı yoldan geçer: yarım hikâye düğümü veya prolog varsa önce o açılır.
    // Bütün yerler doluyken yeni oyunun geçeceği yer. Oyuncu kayıt ekranında seçer, eski oyun ancak yenisi başlarken kalkar.
    internal string? NewGameSlot;

    // Yeni oyun boş bir kayıt yerinde başlar. Eski oyunların üstüne yazmaz.
    public void StartGame(GameSession session)
    {
        if (NewGameSlot is { } chosen) Saves.Delete(chosen);
        Saves.Current = Saves.FirstEmpty() ?? Saves.Current;
        NewGameSlot = null;
        Session = session;
        Autosave();
        ResumeStoryOrMap();
    }

    // Kayıtlı oyunu ya da yedeğini açar. Bundan sonra bütün kayıtlar o oyunun yerine yazılır.
    public void OpenGame(string slot, bool backup = false)
    {
        var data = backup ? Saves.LoadBackup(slot) : Saves.Load(slot);
        var session = GameSession.FromSaveData(data);
        if (!backup) Saves.KeepBackup(slot, data);
        Saves.Current = slot;
        NewGameSlot = null;
        Session = session;
        ResumeStoryOrMap();
    }
    // Kayıt açılamayınca gösterilen nedenler. Bunların dışındaki hata gerçek bir kusurdur, gizlenmez.
    internal static bool IsLoadProblem(Exception e) => e is IOException or UnauthorizedAccessException or InvalidDataException or KeyNotFoundException or InvalidOperationException or ArgumentException or FormatException;

    internal void ResumeStoryOrMap()
    {
        if (Echoes.OpeningWaits(RequireSession())) Switch(new EchoScreen(this, RequireSession(), Echoes.Opening));
        else if (StoryDirector.ResumeEvent(RequireSession()) is StoryEvent pending) ShowStory(pending);
        else ShowMap();
    }

    // Yalnız handan açılan konuşma veya ilan, sinematik bitince bulunduğu yere döner.
    private (WorldLocation Location, bool Board)? _innReturn;

    internal void ShowInnStory(WorldLocation location, StoryEvent storyEvent, bool board)
    {
        _innReturn = (location, board);
        ShowStory(storyEvent);
    }

    internal void ReturnFromStory()
    {
        if (_innReturn is { } inn) ShowInn(inn.Location, inn.Board);
        else ShowMap();
    }

    public void ShowStory(StoryEvent storyEvent)
    {
        GameSession session = RequireSession();
        StoryDirector.Begin(session, storyEvent);
        if (storyEvent.Scene.PlayReel)
        {
            Music.Pause();
            Switch(new StoryReelScreen(this, storyEvent));
            return;
        }
        Music.Play(storyEvent is CombatStoryEvent ? MusicTrack.Combat : MusicTrack.Story);
        switch (storyEvent)
        {
            case MirrorBoard board:
                Switch(new MirrorScreen(this,session,board));
                break;
            case SledRun run:
                Switch(new SledScreen(this,session,run));
                break;
            case PostDesk desk:
                Switch(new PostDeskScreen(this,session,desk));
                break;
            case AshRoutes routes:
                Switch(new AshRouteScreen(this, session, routes));
                break;
            case AshGates gates:
                Switch(new GateScreen(this, session, gates));
                break;
            case MineBells bells:
                Switch(new MineBellScreen(this, session, bells));
                break;
            case CombatStoryEvent battle:
                Switch(new CombatScreen(this, session, battle));
                break;
            case EndingStoryEvent:
                Switch(new EndingScreen(this, session));
                break;
            case CompanionScene scene:
                Switch(new CompanionSceneScreen(this, session, scene, () => FinishStory(scene), scene.CanPostpone ? () => { StoryDirector.Postpone(session); ReturnFromStory(); } : null));
                break;
            default:
                Switch(SceneFor(storyEvent));
                break;
        }
    }

    internal void ShowReelChoices(StoryEvent storyEvent)
    {
        Music.Play(MusicTrack.Story);
        Switch(SceneFor(storyEvent));
    }

    // Pano kâğıtları okunabilir büyük bir sayfada, diğer olaylar resmin altında açılır.
    private GameScreen SceneFor(StoryEvent storyEvent) => storyEvent.Notice is { } notice
        ? new NoticeScreen(this, RequireSession(), storyEvent, notice)
        : new StorySceneScreen(this, RequireSession(), storyEvent);

    // Sinematik ortasında değil, olay bittiğinde autosave alınır.
    public void FinishStory(StoryEvent storyEvent)
    {
        GameSession session = RequireSession();
        StoryEvent? next = StoryDirector.Finish(session, storyEvent);
        if (storyEvent.SaveAfter) Autosave();
        if (next is null) ReturnFromStory();
        else ShowStory(next);
    }

    public void ShowMainMenu() { if (_currentScreen is { SavesOnLeave: true } && Session is not null) Autosave(); Music.Play(MusicTrack.Menu); Switch(new MainMenuScreen(this)); }
    public void ToggleReading()
    {
        UiTheme.ReadingMode=!UiTheme.ReadingMode;
        _currentScreen?.Invalidate();
        try
        {
            if(UiTheme.ReadingMode)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_readingFile)!);
                File.WriteAllText(_readingFile,"on");
            }
            else File.Delete(_readingFile);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Tercih yazılamasa da bu oturumda okunaklı metin kullanılabilir.
        }
    }

    internal void ShowSaves(bool newGame) { Music.Play(MusicTrack.Menu); Switch(new SaveSlotsScreen(this, newGame)); }
    public void ShowSettings() { Music.Play(MusicTrack.Menu); Switch(new SettingsScreen(this)); }
    public void ShowCharacterCreation(CharacterCreationDraft? draft = null) { Music.Play(MusicTrack.Menu); Switch(new CharacterCreationScreen(this, draft)); }
    public void ShowAttributeAllocation(CharacterCreationDraft draft) { Music.Play(MusicTrack.Menu); Switch(new AttributeAllocationScreen(this, draft)); }
    public void ShowCharacterSummary(CharacterCreationDraft draft) { Music.Play(MusicTrack.Menu); Switch(new CharacterSummaryScreen(this, draft)); }
    public void ShowStorySelection(CharacterCreationDraft draft) { Music.Play(MusicTrack.Story); Switch(new StorySelectionScreen(this, draft)); }
    public void ShowMap()
    {
        GameSession s = RequireSession();
        // Hücre ve yolda bekleyen avcı kayıttan aynı yerde sürer.
        if (s.Justice.Jail is not null) { OpenJustice(ShowMap).OpenJail(); return; }
        if (s.Justice.Hunter is not null) { ShowHunter(); return; }
        // Süresi dolan işin sonucu harita açılmadan görülür.
        if (StoryDirector.Urgent(s) is { } urgent) { ShowStory(urgent); return; }
        // Toplanmamış kamp savaş, yüzleşme, çanta ve yükleme sonrasında kaldığı yerden açılır.
        if (s.Camp.Settle() || Faith.Dreaming(s) is not null) { ShowCamp(); return; }
        // Savaşın ya da bir kararın ardından bekleyen yoldaş konuşması haritadan önce açılır.
        if (s.Companions.NextWaiting() is { } waiting)
        {
            Music.Play(MusicTrack.Story);
            Switch(new CompanionSceneScreen(this, s, waiting, () => { CompanionScenes.Finish(s, waiting); Autosave(); ShowMap(); }));
            return;
        }
        PlayMapMusic(s);
        var map = new MapScreen(this, s);
        Switch(map);
        if (_mapGoal is { } goal && _currentScreen == map) map.PreviewObjective(goal);
        _mapGoal = null;
    }
    // Haritayı seçilen hedefle açar. Araya bir yoldaş konuşması ya da kamp girerse hedef sonraki haritada durur.
    private RetroRpg.Core.World.HexCoordinate? _mapGoal;
    internal void ShowMapAt(RetroRpg.Core.World.HexCoordinate goal)
    {
        _mapGoal = goal;
        ShowMap();
    }
    // Yankı biter bitmez yanındakiler konuşur. Kapanınca defterin açık olduğu ekrana dönülür.
    internal void ShowAfterEcho(CompanionScene scene)
    {
        Uncover();
        Cover(new CompanionSceneScreen(this, RequireSession(), scene, () => { CompanionScenes.Finish(RequireSession(), scene); Autosave(); Uncover(); }));
    }
    // Harita ve kamp yoldaşların sayfasını kendi üstünde açar.
    internal void ShowCompanions() => Cover(new CompanionScreen(this, RequireSession()));
    private JusticeScreen OpenJustice(Action back)
    {
        PlayTownMusic();
        var screen = new JusticeScreen(this, RequireSession(), back);
        Switch(screen);
        return screen;
    }
    internal void ShowHunter() => OpenJustice(ShowMap).OpenHunter();
    internal void ShowGuilds(string town)
    {
        PlayTownMusic();
        var screen = new GuildScreen(this, RequireSession(), () => ShowResidents(town));
        Switch(screen);
        screen.OpenTown(town);
    }
    internal void ShowGuildStep(GuildPlace place)
    {
        var screen = new GuildScreen(this, RequireSession(), ShowMap);
        Switch(screen);
        screen.OpenPlace(place, ShowMap);
    }
    internal void ShowPatrol(string town)
    {
        var screen = OpenJustice(ShowMap);
        screen.OnRoad = true;
        screen.OpenLaw(town, true);
    }
    internal void ShowCrime(CrimePlan plan, Action back) => OpenJustice(back).OpenPlan(plan);
    internal void ShowWitness(int caseId, string npc, Action back) => OpenJustice(back).OpenWitness(caseId, npc);
    internal void ShowLaw(string town, Action back) => OpenJustice(back).OpenTown(town);

    // Aranan oyuncu yerleşimin girişinde durdurulur. Hikâye sahneleri bu yoldan geçmez.
    private bool Stopped(Action enter)
    {
        var s = RequireSession();
        string town = s.Living.TownAt(s.CurrentHex);
        if (town != "") s.Justice.Learn(town);
        if (!s.Justice.Confronts(town)) return false;
        OpenJustice(enter).OpenLaw(town, true);
        return true;
    }
    public void ShowCombat(HexTile tile, RetroRpg.Core.Combat.IDiceRoller? combatDice = null, bool ambush = false)
    {
        Music.Play(MusicTrack.Combat);
        Switch(new CombatScreen(this, RequireSession(), tile, combatDice, ambush));
    }
    public void ShowInventory() { PlayMapMusic(RequireSession()); Switch(new InventoryScreen(this, RequireSession())); }
    public void ShowCharacterRecord() { PlayMapMusic(RequireSession()); Switch(new CharacterRecordScreen(this, RequireSession())); }
    public void ShowJournal() { PlayMapMusic(RequireSession()); Switch(new JournalScreen(this, RequireSession())); }
    public void ShowCamp() { Music.Play(MusicTrack.Camp); Switch(new CampScreen(this, RequireSession())); }
    public void ShowEncounter(WorldEncounter encounter) { PlayMapMusic(RequireSession()); Switch(new EncounterScreen(this, RequireSession(), encounter)); }
    public void ShowLocation(WorldLocation location, LocationService? openedService = null, string? message = null)
    {
        if (openedService == null && Stopped(() => ShowLocation(location))) return;
        if (location.LocationId == "greenford" && RequireSession().CurrentHex == StoryCatalog.Greenford && openedService == null)
        {
            ShowGreenford();
            return;
        }
        PlayTownMusic();
        if (SettlementAtlas.Find(RequireSession(),location) is { } plan)
        {
            Switch(new RegionalScreen(this,RequireSession(),plan,location,openedService,message));
            return;
        }
        Switch(new LocationScreen(this, RequireSession(), location, openedService, message));
    }

    // Yerleşim çizimi olmayan konumların sade ekranı yalnız denetimde doğrudan açılır.
    internal void ShowPlainLocationForQa(WorldLocation location) => Switch(new LocationScreen(this, RequireSession(), location));

    internal bool StartLocalBattle(LocalBattle fight) => StartLocalBattle(fight, null);
    internal bool StartLocalBattle(LocalBattle fight, RetroRpg.Core.Combat.IDiceRoller? combatDice)
    {
        if(fight.Enemies.Length is <1 or >3 || fight.Enemies.Any(id=>RequireSession().Living.ResolveEnemy(Enemies,id)==null)) return false;
        var s=RequireSession();
        Music.Play(MusicTrack.Combat);
        Switch(new CombatScreen(this,s,s.Map.Get(s.CurrentHex)!,fight,combatDice));
        return true;
    }

    // Görev savaşı bitince sonuç metni okunur, sonra yerleşimde kalınır. Görevsiz savaşlar haritaya döner.
    internal void LeaveLocalBattle(LocalBattle? fight)
    {
        if (fight?.After is not { } after) { ShowMap(); return; }
        PlayTownMusic();
        ShowResidents(fight.Town);
        ((ResidentsScreen)CurrentScreen!).AfterBattle(after, fight.QuestId);
    }

    internal void ShowResidents(string town, WorldLocation? inn = null, ResidentData? guest = null) =>
        Switch(new ResidentsScreen(this, RequireSession(), town, inn, guest));
    private void ShowGreenford()
    {
        PlayTownMusic();
        Switch(new GreenfordScreen(this, RequireSession()));
    }
    internal void ShowPairShop(string town)
    {
        var s=RequireSession();
        var stall=new VillageLocation(s.Living.TradeLocation(town),"Ortak tezgâh");
        Switch(new ShopScreen(this,s,stall,LocationService.Market,returnTown:town));
    }
    public void ShowShop(WorldLocation location, LocationService service, bool bakery = false)
    { PlayTownMusic(); Switch(new ShopScreen(this, RequireSession(), location, service, bakery)); }
    public void ShowInn(WorldLocation location, bool board = false)
    {
        Music.Play(MusicTrack.Inn);
        Switch(new InnScreen(this, RequireSession(), location, board));
    }
    public void ShowGuardDialogue(WorldLocation location, LocationService service) =>
        ShowGuardDialogueWithMusic(location, service);
    public void ShowDeath(string cause) { Music.Play(MusicTrack.Death); Switch(new DeathScreen(this, RequireSession(), cause)); }

    private void ShowGuardDialogueWithMusic(WorldLocation location, LocationService service)
    { PlayTownMusic(); Switch(new GuardDialogueScreen(this, RequireSession(), location, service)); }

    // Yerleşim dışında açılan pencerede (yolda çıkan avcı gibi) bölgenin müziği sürer.
    private void PlayTownMusic()
    {
        var session = RequireSession();
        string town = session.Living.TownAt(session.CurrentHex);
        if (town == "") PlayMapMusic(session);
        else Music.Play(GameMusic.ForTown(town));
    }

    private void PlayMapMusic(GameSession session)
    {
        Biome biome = session.Map.Get(session.CurrentHex)?.Biome ?? Biome.Plains;
        Music.Play(GameMusic.ForBiome(biome));
    }

    public void CycleMusicVolume()
    {
        Music.SetVolume(NextVolume(Music.Volume));
        Ambience.SetVolume(Music.Volume);
        WeatherSound.SetVolume(Music.Volume);
        SaveAudioSettings();
    }

    public void CycleEffectsVolume()
    {
        CombatAudio.SetVolume(NextVolume(CombatAudio.Volume));
        SaveAudioSettings();
    }

    private void SaveAudioSettings() =>
        GameMusic.SaveSettings(_audioSettingsPath, new AudioSettingsData(Music.Volume, CombatAudio.Volume));

    private static int NextVolume(int volume) => volume switch
    {
        >= 100 => 75,
        >= 75 => 50,
        >= 50 => 25,
        >= 25 => 0,
        _ => 100
    };

    public void LoadSavedGame() => OpenGame(Saves.Current);

    public void Autosave()
    {
        if (Session is null) return;
        Session.Flags["autosave:utc"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        SaveGame();
    }

    private bool _saveProblem;
    // Disk doluysa ya da dosya kilitliyse oyun çökmez. Uyarı, kayıt yeniden çalışana kadar bir kez gösterilir.
    internal bool SaveGame()
    {
        try
        {
            Saves.Save(RequireSession().ToSaveData());
            _saveProblem = false;
            return true;
        }
        catch (Exception e) when (!IsCheck && e is IOException or UnauthorizedAccessException)
        {
            if (!_saveProblem) MessageBox.Show("Oyun kaydedilemedi. Oynamaya devam edebilirsin, ama çıkmadan önce diskte yer aç.\n\n" + e.Message, "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _saveProblem = true;
            return false;
        }
    }

    // Haritada, yerleşimde ya da çantada kapanan oyun son hâliyle kaydolur. Savaşın ve zarın ortasında kaydolmaz.
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_currentScreen is { SavesOnLeave: true } && Session is not null) Autosave();
        base.OnFormClosing(e);
    }

    public void ToggleFullscreen()
    {
        SuspendLayout();
        if (!IsFullscreen)
        {
            _windowedState = WindowState;
            _windowedBounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            Rectangle monitor = Screen.FromControl(this).Bounds;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = Size.Empty;
            Bounds = monitor;
            IsFullscreen = true;
        }
        else
        {
            WindowState = FormWindowState.Normal;
            FormBorderStyle = _qaMode ? FormBorderStyle.FixedSingle : FormBorderStyle.Sizable;
            MinimumSize = new Size(Math.Min(816, _windowedBounds.Width), Math.Min(839, _windowedBounds.Height));
            Bounds = _windowedBounds;
            WindowState = _windowedState;
            IsFullscreen = false;
        }
        ResumeLayout();
        _currentScreen?.Invalidate();
    }

    public void ResizeWindow(int direction)
    {
        if (_qaMode || IsFullscreen || direction == 0) return;
        int current = Math.Min(ClientSize.Width, ClientSize.Height);
        int[] available = AvailableWindowSizes();
        int index = direction > 0
            ? Array.FindIndex(available, x => x > current)
            : Array.FindLastIndex(available, x => x < current);
        if (index < 0) return;
        int size = available[index];
        ClientSize = new Size(size, size);
        CenterToScreen();
        _currentScreen?.Invalidate();
    }

    public bool CanResizeWindow(int direction)
    {
        if (_qaMode || IsFullscreen || direction == 0) return false;
        int current = Math.Min(ClientSize.Width, ClientSize.Height);
        return direction > 0
            ? AvailableWindowSizes().Any(x => x > current)
            : AvailableWindowSizes().Any(x => x < current);
    }

    private int[] AvailableWindowSizes()
    {
        int maximum = MaximumClientSize();
        return WindowSizes.Where(x => x <= maximum).Append(maximum).Distinct().Order().ToArray();
    }

    private int LargestComfortableWindowSize()
    {
        int maximum = MaximumClientSize();
        int preset = WindowSizes.LastOrDefault(x => x <= maximum);
        // 1080p ekranda 800'e geri düşmek yerine kullanılabilir alanı dolduran yaklaşık 960px kullanılır.
        return preset > ScreenSize ? preset : Math.Max(ScreenSize, maximum);
    }

    private int MaximumClientSize()
    {
        Rectangle area = Screen.FromPoint(Cursor.Position).WorkingArea;
        return Math.Max(ScreenSize, Math.Min(1600, Math.Min(area.Width - 80, area.Height - 64)));
    }

    private GameSession RequireSession() => Session ?? throw new InvalidOperationException("Oturum yok.");

    // Yalnız --screenshots QA akışı: hazır hikâye durumunu autosave almadan etkin oturum yapar.
    internal void UseSessionForQa(GameSession session) => Session = session;

    // İncelemeden dönünce hikâye seçimi, harita kamerası ve rota olduğu gibi kalır.
    private readonly Stack<(GameScreen Screen, MusicTrack? Track)> _under = new();   // Odanın, defterin ya da yankının altında bekleyen ekranlar.
    internal void ShowRooms(string? roomId = null, bool story = false)
    {
        if (_currentScreen == null || _under.Count > 0) return;
        bool village = _currentScreen is SettlementScreen;
        if (!village && !story && roomId == null)
        {
            var session=RequireSession();
            var tile=session.Map.Get(session.CurrentHex);
            var location=tile==null ? null : WorldLocationCatalog.FindAt(tile);
            if (Stopped(() => ShowRooms())) return;
            if (location?.LocationId=="greenford") { ShowGreenford(); return; }
            if (SettlementAtlas.Find(session,location) is { } plan)
            {
                PlayTownMusic();
                Switch(new RegionalScreen(this,session,plan,location));
                return;
            }
        }
        var view = new InvestigationScreen(this, RequireSession(), story, village);
        Cover(view);
        if (roomId != null) view.StartRoom(roomId);
    }

    // Yeni ekran açılır, alttaki olduğu gibi bekler.
    internal void Cover(GameScreen view)
    {
        _currentScreen!.Hide();
        _under.Push((_currentScreen, Music.Current));
        _currentScreen = view;
        Controls.Add(view);
        view.BringToFront();
        view.OnShown();
    }

    internal void CloseRooms() => Uncover();
    internal void Uncover()
    {
        if (_under.Count == 0) return;
        _currentScreen?.Dispose();
        (_currentScreen, Music.Current) = _under.Pop();
        if (_currentScreen is RegionalScreen town) town.ResumeTown();
        _currentScreen.Show();
        _currentScreen.OnResumed();
        _currentScreen.Invalidate();
    }

    private void Switch(GameScreen screen)
    {
        while (_under.Count > 0) _under.Pop().Screen.Dispose();
        if (screen is not (StorySceneScreen or StoryReelScreen or NoticeScreen)) _innReturn = null;
        SuspendLayout();
        _currentScreen?.Dispose();
        Controls.Clear();
        _currentScreen = screen;
        Controls.Add(screen);
        ResumeLayout();
        screen.OnShown();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { WeatherSound.Dispose(); Ambience.Dispose(); Music.Dispose(); Images.Dispose(); }
        base.Dispose(disposing);
    }
}
