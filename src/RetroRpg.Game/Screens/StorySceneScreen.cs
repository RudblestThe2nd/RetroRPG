using System.Globalization;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal enum StoryScenePhase { Intro, Choosing, Rolling, Outro, Result }

// Hikâye olaylarını oynatır: manifestteki 800x800 PNG kareleri sırayla, altta ahşap metin kutusu,
// seçenekler, d20 ve sonuç. GIF kullanılmaz; dizi loop etmez ve seçim/son karede bekler.
// Yazılı sayfa ve duran zar kendiliğinden geçmez. Tıklama veya Enter bir sonraki sayfaya geçer.
internal sealed class StorySceneScreen : GameScreen
{
    private const int RollTicks = 24;
    private static readonly CultureInfo Turkish = new("tr-TR");
    private static readonly Rectangle TitleBar = new(140, 514, 520, 48);
    private static readonly Rectangle TextBox = new(16, 540, 768, 252);

    private readonly GameSession _session;
    private readonly StoryEvent _event;
    private readonly IReadOnlyList<string> _frames;
    private readonly int _fps;
    private readonly IDiceRoller _dice = new DiceRoller();
    private readonly System.Windows.Forms.Timer _frameTimer = new();
    private readonly System.Windows.Forms.Timer _filmTimer = new() { Interval = 90 };
    private int _filmTick;
    private readonly System.Windows.Forms.Timer _rollTimer = new() { Interval = 90 };
    private readonly List<(StoryChoice Choice, PixelButton Button)> _choiceButtons = [];
    private readonly List<PixelButton> _evidence = [];
    private int _page;
    private readonly PixelButton? _roomButton;
    private readonly PixelButton _continueButton;
    private readonly PixelButton? _postponeButton;
    private readonly PixelButton _backButton;
    private int _detail;        // Seçim karesinde okunan sayfa. Son sayfaya gelmeden seçenekler açılmaz.
    private StoryScenePhase _phase = StoryScenePhase.Intro;
    private int _frame;
    private StoryChoice? _choice;
    private D20Roll? _roll;
    private int _rollTicks;
    private StoryOutcome? _outcome;

    public StorySceneScreen(MainGameForm host, GameSession session, StoryEvent storyEvent) : base(host)
    {
        _session = session;
        _event = storyEvent;
        _frames = host.Cinematics.FramesFor(storyEvent.Scene);
        _fps = storyEvent.Scene.SequenceId is string id ? host.Cinematics.Get(id).Fps : 1;
        _frameTimer.Tick += (_, _) => AdvanceFrame();
        _rollTimer.Tick += (_, _) => AnimateRoll();

        IReadOnlyList<StoryChoice> choices = storyEvent.Choices.Where(x => x.IsShown(session)).ToArray();
        for (int i = 0; i < choices.Count; i++)
        {
            StoryChoice choice = choices[i];
            var button = AddButton(new PixelButton(ChoiceBounds(i, choices.Count), ChoiceText(choice), () => Choose(choice))
            { Skin = PixelButton.MedievalLarge, Font = UiTheme.Small, Visible = false });
            _choiceButtons.Add((choice, button));
        }
        _continueButton = AddButton(new PixelButton(new Rectangle(250, 700, 300, 52), "DEVAM ET  ·  ENTER", Continue)
        { Skin = PixelButton.MedievalLarge, Visible = false });
        if (storyEvent.CanPostpone)
            _postponeButton = AddButton(new PixelButton(new Rectangle(670,514,118,48), AtFord ? "KÖYE GİR" : "UZAKLAŞ", Postpone) { Skin = PixelButton.Medium });
        _backButton = AddButton(new PixelButton(choices.Count > 3 ? new Rectangle(40, 755, 150, 34) : new Rectangle(40, 742, 150, 42), "ÖNCEKİ", () => TurnDetail(-1))
        { Skin = PixelButton.Medium, Font = UiTheme.Small, Visible = false });
        if (storyEvent is TollHearing)
        {
            string[] labels = ["1 · İFADE","2 · YÜK","3 · TARİFE"];
            for (int i=0;i<labels.Length;i++)
            {
                int page=i;
                _evidence.Add(AddButton(new PixelButton(new Rectangle(90+i*210,453,200,50),labels[i],()=>Read(page))
                    { Skin=PixelButton.Medium }));
            }
        }

        if (RoomAtlas.ForEvent(storyEvent.Id) is string room)
            _roomButton = AddButton(new PixelButton(new Rectangle(10,514,120,48), "İNCELE", () => Host.ShowRooms(room,true))
                { Skin = PixelButton.Medium });
        if (ChoiceFrame == 0) _phase = StoryScenePhase.Choosing;
        else StartFrameTimer();
        PageTurned();
        if (storyEvent.Scene.AnimatedSheet)
        {
            _filmTimer.Tick += (_,_) => SetFilmTick(_filmTick+1);
            if (storyEvent.Id is "post-found" or "lamp-guard" or "lamp-apprentice" or "lamp-refund" or "lamp-rent"
                or "ford-verdict"
                || storyEvent.Id.StartsWith("ford-news-")
                || storyEvent.Id=="ford-close" && session.Story.HasCompleted("ford-pension")
                || storyEvent.Id == "flour-bridge" && session.Story.HasFlag("flour:refused"))
                _filmTick = FlourCartFilm.LastTick;
            else _filmTimer.Start();
        }
        UpdateButtons();
    }

    private void SetFilmTick(int tick)
    {
        _filmTick = Math.Clamp(tick,0,FlourCartFilm.LastTick);
        if (_event.Id == "mine-arrival" && tick == 13) CombatAudio.Play(CombatSound.CartBrake);
        if (_event.Id == "mine-hall" && tick == 16) CombatAudio.Play(CombatSound.Roar);
        if (_event.Id == "mine-rescue" && tick == 8) CombatAudio.Play(CombatSound.Gate);
        if (_event.Id == "ash-ferry" && tick == 16) CombatAudio.Play(CombatSound.Gate);
        if (_event.Id == "ash-dam" && tick == 16) CombatAudio.Play(CombatSound.Roar);
        if (_event.Id == AshHighlands.Tower && tick == 9) CombatAudio.Play(CombatSound.CartBrake);
        if (_event.Id == AshHighlands.Kiln && tick == 24) CombatAudio.Play(CombatSound.BellHigh);
        if (_event.Id == "ash-home" && tick == 22) CombatAudio.Play(CombatSound.BellMid);
        if (_event.Id == "post-arrival" && tick == 9) CombatAudio.Play(CombatSound.CartBrake);
        if (_event.Id == GlacierMonastery.Baker && tick == 16) CombatAudio.Play(CombatSound.BellHigh);
        if (_event.Id == GlacierMonastery.Ringer && tick == 1) CombatAudio.Play(CombatSound.BellLow);
        if (_event.Id == "post-guard" && tick == 16) CombatAudio.Play(CombatSound.Roar);
        if (_event.Id == "post-rest" && tick == 17) CombatAudio.Play(CombatSound.BellMid);
        if (_event.Id == "pine-arrival" && tick == 16) CombatAudio.Play(CombatSound.Miss);
        if (_event.Id == "pine-guard" && tick == 16) CombatAudio.Play(CombatSound.Roar);
        if (_event.Id == "pine-flight" && tick == 9) CombatAudio.Play(CombatSound.Swing);
        if (_event.Id == "pine-flight" && tick == 24) CombatAudio.Play(CombatSound.BellHigh);
        if (_event.Id == "lamp-arrival" && tick == 16) CombatAudio.Play(CombatSound.Miss);
        if (_event.Id == LanternSpur.Square && tick == 16) CombatAudio.Play(CombatSound.BellHigh);
        if (_event.Id == LanternSpur.Office && tick == 8) CombatAudio.Play(CombatSound.Block);
        if (_event.Id == LanternSpur.Nest && tick == 16) CombatAudio.Play(CombatSound.Roar);
        if (_event.Id == "lamp-weave" && tick == 16) CombatAudio.Play(CombatSound.BellMid);
        if (_event.Id == "lamp-dawn" && tick == 16) CombatAudio.Play(CombatSound.Victory);
        if (_event.Id == "ford-arrival" && tick == 24) CombatAudio.Play(CombatSound.Block);
        if (_event.Id == BirchFord.Cheese && tick == 24) CombatAudio.Play(CombatSound.BellHigh);
        if (_event.Id == BirchFord.Boots && tick == 16) CombatAudio.Play(CombatSound.Miss);
        if (_event.Id == BirchFord.Baron && tick == 16) CombatAudio.Play(CombatSound.BellMid);
        if ((_event.Id is "ford-pension" or "ford-close") && tick == 24) CombatAudio.Play(CombatSound.Gate);
        if (_filmTick == FlourCartFilm.LastTick) { _filmTimer.Stop(); UpdateButtons(); }
        Invalidate();
    }

    private int ChoiceFrame => Math.Min(_event.Scene.ChoiceFrame, _frames.Count - 1);

    private static Rectangle ChoiceBounds(int index, int count)
    {
        const int width = 350, height = 52;
        int top = count <= 2 ? 680 : 640;
        bool alone = count == 1 || (count % 2 == 1 && index == count - 1);
        int x = alone ? 225 : index % 2 == 0 ? 42 : 408;
        return new Rectangle(x, top + index / 2 * 60, width, height);
    }

    // Zar kontrolü olan olaylarda kuralı, kilitli seçenekte gerekçeyi ikinci satırda gösterir.
    private string ChoiceText(StoryChoice choice)
    {
        string label = StoryText.Format(_session, choice.Label);
        if (!choice.IsAvailable(_session)) return label + "\n" + choice.RequirementText;
        if (choice.Check is StoryCheck check) return label + "\n" + RuleText(check);
        return _event is SkillCheckStoryEvent ? label + "\nZar yok" : label;
    }

    private string RuleText(StoryCheck check)
    {
        int bonus = SkillCheckStoryEvent.CheckBonus(_session, check);
        string stat = EncounterReport.StatName(check.Stat) +
                      (check.AlternateStat is { } alternate ? "/" + EncounterReport.StatName(alternate) : "");
        // Zarda görülmesi gereken en küçük yüz. 1 her zaman başarısız, 20 her zaman başarılı.
        return $"{stat} {Math.Clamp(check.Difficulty - bonus, 2, 20)}+ · d20 {bonus:+#;-#;+0}";
    }

    // Yeni yazı taşıyan kare ve dizinin son karesi oyuncuyu bekler. Yalnız yazısı olmayan ya da
    // önceki yazıyı sürdüren canlandırma kareleri kendi hızında oynar.
    private void StartFrameTimer()
    {
        _frameTimer.Stop();
        if (WaitsForPlayer) return;
        _frameTimer.Interval = Math.Max(150, 1000 / _fps);
        _frameTimer.Start();
    }

    private bool WaitsForPlayer
    {
        get
        {
            bool outro = _phase == StoryScenePhase.Outro;
            IReadOnlyList<string> pages = outro ? _event.AfterPages : _event.Pages;
            int page = outro ? _frame - ChoiceFrame - 1 : _frame;
            bool newText = page >= 0 && page < pages.Count && pages[page].Length > 0;
            bool end = outro && _frame >= _frames.Count - 1 && (_outcome is null || _outcome.Summary.Length == 0);
            return newText || end;
        }
    }

    private void AdvanceFrame()
    {
        _frameTimer.Stop();
        if (_phase == StoryScenePhase.Intro)
        {
            if (_frame < ChoiceFrame) _frame++;
            if (_frame >= ChoiceFrame) _phase = StoryScenePhase.Choosing;
            else StartFrameTimer();
        }
        else if (_phase == StoryScenePhase.Outro)
        {
            // Son kare de kendi anlatımıyla gösterilir; sonuç yazısı ondan sonra gelir.
            if (_frame >= _frames.Count - 1)
            {
                EnterResult();
                return;
            }
            _frame++;
            StartFrameTimer();
        }
        UpdateButtons();
        Invalidate();
    }

    private void Choose(StoryChoice choice)
    {
        if (_phase != StoryScenePhase.Choosing || !choice.IsAvailable(_session)) return;
        // Yanındaki biri karşı çıkıyorsa zar atılmadan önce söyler.
        if (_choice != choice && Conscience.Against(_session, $"{_event.Id}/{choice.Id}").Length > 0)
        {
            CompanionObjectionScreen.Ask(Host, _session, $"{_event.Id}/{choice.Id}", () => { _choice = choice; Choose(choice); });
            return;
        }
        _choice = choice;
        if (choice.Check is StoryCheck check)
        {
            // Ekranda gösterilen ve kurala uygulanan ham değer bu tek D20Roll nesnesinden gelir.
            _roll = _dice.RollD20(SkillCheckStoryEvent.CheckBonus(_session, check));
            _rollTicks = RollTicks;
            _phase = StoryScenePhase.Rolling;
            UpdateButtons();
            _rollTimer.Start();
            Invalidate();
            return;
        }
        Resolve();
    }

    private void AnimateRoll()
    {
        // Zar durunca atılan yüz, bonus, zorluk ve sonuç oyuncu basana kadar ekranda kalır.
        if (--_rollTicks <= 0) _rollTimer.Stop();
        Invalidate();
    }

    private void Resolve()
    {
        _outcome = Conscience.Comment(_session, $"{_event.Id}/{_choice!.Id}", _event.Resolve(_session, _choice, _roll));
        // Savaş başlatan seçim sonraki kareleri (taşın uyanışı) oynatmaz; sonuç seçim karesinde kalır.
        if (_choice!.PlaysAfterFrames && _frame < _frames.Count - 1)
        {
            _phase = StoryScenePhase.Outro;
            _frame++;
            UpdateButtons();
            StartFrameTimer();
            return;
        }
        EnterResult();
    }

    // Sonuç yazısı yoksa (yalnız anlatım) doğrudan sıradaki olaya geçilir.
    private void EnterResult()
    {
        _phase = StoryScenePhase.Result;
        if (_outcome is null || _outcome.Summary.Length == 0)
        {
            Host.FinishStory(_event);
            return;
        }
        UpdateButtons();
        Invalidate();
    }

    private void Continue()
    {
        if (_phase == StoryScenePhase.Result) Host.FinishStory(_event);
    }

    private bool Reading => _phase == StoryScenePhase.Choosing && _detail < _event.Details.Count;

    private void TurnDetail(int step)
    {
        _detail = Math.Clamp(_detail + step, 0, _event.Details.Count);
        PageTurned();
        UpdateButtons();
    }

    private bool AtFord => _event.Id is "ford-arrival" or "ford-verdict" || _event is TollHearing;

    private void Read(int page)
    {
        if (_phase!=StoryScenePhase.Choosing || _filmTimer.Enabled || page<0 || page>=_evidence.Count) return;
        _page=page;
        UpdateButtons();
    }

    private void Postpone()
    {
        if (_phase is not (StoryScenePhase.Intro or StoryScenePhase.Choosing)) return;
        StoryDirector.Postpone(_session);
        if (AtFord)
        {
            Host.Autosave();
            Host.ShowLocation(BirchFord.Region.Settlement!);
            return;
        }
        Host.ReturnFromStory();
    }

    private void UpdateButtons()
    {
        for(int i=0;i<_evidence.Count;i++)
        {
            _evidence[i].Visible=_phase==StoryScenePhase.Choosing && !_filmTimer.Enabled;
            _evidence[i].Selected=i==_page;
        }
        foreach ((StoryChoice choice, PixelButton button) in _choiceButtons)
        {
            button.Visible = _phase == StoryScenePhase.Choosing && !_filmTimer.Enabled && !Reading;
            button.Enabled = choice.IsAvailable(_session);
        }
        if (_roomButton != null)
            _roomButton.Visible = _event.Id == "redburg-archive"
                ? _phase == StoryScenePhase.Result && RoomAtlas.Get("01-05").Open(_session.Story)
                : _phase == StoryScenePhase.Choosing && !_filmTimer.Enabled;
        _continueButton.Visible = _phase == StoryScenePhase.Result;
        _backButton.Visible = _phase == StoryScenePhase.Choosing && !_filmTimer.Enabled && _detail > 0;
        if (_postponeButton is not null) _postponeButton.Visible = _phase is StoryScenePhase.Intro or StoryScenePhase.Choosing;
        Invalidate();
    }

    // Her basış tek iş yapar: film biter, sayfa çevrilir, dönen zar durur ya da duran zar çözülür.
    protected override bool PressOn()
    {
        if (_filmTimer.Enabled) SetFilmTick(FlourCartFilm.LastTick);
        else if (_phase is StoryScenePhase.Intro or StoryScenePhase.Outro) AdvanceFrame();
        else if (Reading) TurnDetail(1);
        else if (_phase == StoryScenePhase.Rolling)
        {
            if (_rollTicks > 0) _rollTicks = DiceWait.Hurry(_rollTicks);
            else Resolve();
        }
        else if (_phase == StoryScenePhase.Result && _roomButton?.Visible != true) Continue();
        else return false;
        return true;
    }

    public override void HandleKey(Keys key)
    {
        if (IsPressKey(key))
        {
            if (PressOn()) return;
            if (_phase == StoryScenePhase.Choosing && _event.IsOffer) PickOffer();
            else if (_phase == StoryScenePhase.Choosing && _choiceButtons.Count == 1) Choose(_choiceButtons[0].Choice);
            else if (_phase == StoryScenePhase.Result) Continue();
        }
        else if (key == Keys.Left && _backButton.Visible) TurnDetail(-1);
        else if (key is Keys.Up or Keys.Down or Keys.Right && _event.IsOffer && _choiceButtons[0].Button.Visible)
        {
            _choiceButtons[0].Button.Selected = key != Keys.Up;
            _postponeButton!.Selected = key == Keys.Up;
            Invalidate();
        }
        else if (key == Keys.M && _roomButton?.Visible == true) ClickButton(_roomButton);
        else if (key == Keys.Escape && _postponeButton is not null) Postpone();
        else if (key>=Keys.D1 && key<=Keys.D3 && _event is TollHearing) Read(key-Keys.D1);
    }

    // İş teklifinde Enter, yön tuşuyla seçilen düğmeye basar. Sayfaları hızla geçmek işi kabul ettirmez.
    private void PickOffer()
    {
        if (_choiceButtons[0].Button.Selected) Choose(_choiceButtons[0].Choice);
        else if (_postponeButton!.Selected) Postpone();
    }

    private string CurrentPage()
    {
        if (_phase == StoryScenePhase.Outro || (_phase == StoryScenePhase.Result && _outcome is null))
        {
            int index = _frame - ChoiceFrame - 1;
            return index >= 0 && index < _event.AfterPages.Count ? StoryText.Format(_session, _event.AfterPages[index]) : "";
        }
        if (_event is TollHearing hearing) return hearing.Evidence[_page];
        if (_event.Pages.Count == 0) return "";
        if (_detail > 0) return StoryText.Format(_session, _event.Details[_detail - 1]);
        return StoryText.Format(_session, _event.Pages[Math.Min(_frame, _event.Pages.Count - 1)]);
    }

    private (string Text, Color Color) CurrentText()
    {
        if (_phase != StoryScenePhase.Result || _outcome is null) return (CurrentPage(), UiTheme.Text);
        string prefix = _outcome.Roll is D20Roll roll
            ? $"{(_outcome.Success ? "BAŞARI" : "BAŞARISIZLIK")} · d20 {roll.RawValue} {roll.Bonus:+#;-#;+0} = {roll.Total} · Zorluk {_choice!.Check!.Difficulty}\n"
            : "";
        if (_event.Id == "post-receipt" && _choice?.Id == "pay") prefix = $"+{GlacierMonastery.Pay(_session)} altın\n";
        if (_event.Id == "ash-pay" && _choice?.Id == "pay") prefix = $"+{AshHighlands.Pay(_session)} altın\n";
        return (prefix + _outcome.Summary, _outcome.Success && !_outcome.Summary.Contains("Başarısız:") ? UiTheme.Success : UiTheme.Gold);
    }

    private Rectangle NarrationArea() => _phase switch
    {
        StoryScenePhase.Choosing when Reading => new Rectangle(56, 576, 688, 144),
        StoryScenePhase.Choosing or StoryScenePhase.Rolling when _choiceButtons.Count > 2 => new Rectangle(56, 572, 688, 62),
        StoryScenePhase.Choosing or StoryScenePhase.Rolling => new Rectangle(56, 574, 688, 100),
        StoryScenePhase.Result => new Rectangle(56, 574, 688, 118),
        _ => new Rectangle(56, 576, 688, 144)
    };

    internal string? ResultImage => _phase == StoryScenePhase.Result && _outcome is not null
            ? (_outcome.Success ? _choice?.SuccessImage : _choice?.FailureImage)
            : null;

    protected override void Draw(Graphics g)
    {
        string? resultImage = ResultImage;
        if (resultImage is not null) UiTheme.DrawStoryPicture(g, Images, resultImage, TextBox.Top);
        else if (_event.Scene.LiveMap)
            WorldMapArt.Draw(g, Images, _session, WorldMapArt.RootsView, new(0, 0, 800, 540),
                _event.Id.StartsWith("kok-sure-") && RootsQuest.Result(_session) == "" ? _event.Id[9..] : "");
        else if (_event.Scene.AnimatedSheet) FlourCartFilm.Draw(g,Images,_event.Scene,_filmTick);
        else if (_event.Scene.Still is int still)
        {
            var clip = g.Save();
            g.SetClip(new Rectangle(0,0,800,540));
            FlourCartFilm.DrawCell(g,Images.Get(_event.Scene.ImagePath!),still,_event.Scene.Closeup ? new(0,-300,1244,840) : new(0,0,800,540));
            g.Restore(clip);
        }
        else if (_event.Id.StartsWith("bell-")) UiTheme.DrawImageFit(g,Images.Get(_frames[_frame]),new(0,0,800,540));
        else UiTheme.DrawStoryPicture(g,Images,_frames[_frame],TextBox.Top);
        RootsArt.Scene(g, Images, _event.Id);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, TextBox);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, TitleBar);
        UiTheme.DrawTextCentered(g, _event.Title.ToUpper(Turkish), UiTheme.Heading, UiTheme.Gold, TitleBar);
        (string text, Color color) = CurrentText();
        UiTheme.DrawWrappedFit(g, text, UiTheme.Body, UiTheme.Small, color, NarrationArea());
        if (_event.Scene.AnimatedSheet && _filmTick < FlourCartFilm.LastTick)
            UiTheme.DrawTextCentered(g,"ENTER · SAHNEYİ GEÇ",UiTheme.Small,UiTheme.Muted,new Rectangle(240,715,320,36));
        else if (_phase is StoryScenePhase.Intro or StoryScenePhase.Outro)
            ContinueMark.Draw(g, new Rectangle(56, 728, 688, 24), $"{ContinueMark.Press}  ·  {_frame + 1}/{_frames.Count}");
        else if (Reading)
            ContinueMark.Draw(g, new Rectangle(56, 738, 688, 24), $"{ContinueMark.Press}  ·  {_detail + 1}/{_event.Details.Count + 1}");
        else if (_phase == StoryScenePhase.Choosing && _event.IsOffer)
            UiTheme.DrawTextCentered(g, "Yön tuşuyla seç   ·   Enter", UiTheme.Small, UiTheme.Muted, new Rectangle(200, 738, 400, 24));
        else if (_phase == StoryScenePhase.Choosing && _choiceButtons.Count == 1)
            ContinueMark.Draw(g, new Rectangle(56, 738, 688, 24), "ENTER");
    }

    protected override void DrawTop(Graphics g)
    {
        if (_phase != StoryScenePhase.Rolling || _roll is null || _choice?.Check is not StoryCheck check) return;
        UiTheme.Shade(g, CanvasRectangle, 165);
        UiTheme.DrawSkillCheck(g, Images, _choice.Label, _roll, check.Difficulty, _rollTicks);
        if (_rollTicks <= 0) DiceWait.Footer(g, Images, _roll);
    }

    internal (StoryScenePhase Phase, int Frame, int Dice, string Text) StateForQa => (_phase, _frame, _rollTicks, CurrentText().Text);
    internal void ChooseForQa(int index) => Choose(_choiceButtons[index].Choice);

    // Yalnız --screenshots QA akışı kullanır.
    internal void ShowChoiceForQa()
    {
        if (_event.Scene.AnimatedSheet) SetFilmTick(FlourCartFilm.LastTick);
        _frameTimer.Stop();
        _frame = ChoiceFrame;
        _phase = StoryScenePhase.Choosing;
        _detail = _event.Details.Count;
        UpdateButtons();
    }

    internal void FilmTickForQa(int tick)
    {
        _filmTimer.Stop();
        SetFilmTick(tick);
    }

    internal void ShowRollForQa(int choiceIndex, int raw)
    {
        ShowChoiceForQa();
        _choice = _choiceButtons[choiceIndex].Choice;
        _roll = new FixedDiceRoller(raw).RollD20(SkillCheckStoryEvent.CheckBonus(_session, _choice.Check!));
        _rollTicks = 0;
        _phase = StoryScenePhase.Rolling;
        UpdateButtons();
    }

    internal void ShowResultForQa(int choiceIndex, int raw)
    {
        ShowChoiceForQa();
        _choice = _choiceButtons[choiceIndex].Choice;
        _roll = _choice.Check is StoryCheck check ? new FixedDiceRoller(raw).RollD20(SkillCheckStoryEvent.CheckBonus(_session, check)) : null;
        _outcome = _event.Resolve(_session, _choice, _roll);
        _frame = _choice.PlaysAfterFrames ? _frames.Count - 1 : ChoiceFrame;
        _phase = StoryScenePhase.Result;
        UpdateButtons();
    }

    internal void ShowFrameForQa(int frame)
    {
        _frameTimer.Stop();
        _frame = Math.Clamp(frame, 0, _frames.Count - 1);
        _phase = _frame > ChoiceFrame ? StoryScenePhase.Outro : _frame == ChoiceFrame ? StoryScenePhase.Choosing : StoryScenePhase.Intro;
        UpdateButtons();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _frameTimer.Dispose();
            _filmTimer.Dispose();
            _rollTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
