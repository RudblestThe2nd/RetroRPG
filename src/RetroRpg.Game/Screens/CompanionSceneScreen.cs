using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Yoldaş sahnesi: solda ve sağda konuşanların portresi, altta sırayla gelen sözler, sonunda seçenekler.
// Hiçbir söz kendiliğinden gelmez, her basış tek satır açar.
internal sealed class CompanionSceneScreen : RoomScreen
{
    private enum Step { Lines, Choosing, Rolling, Result }
    private const int RollTicks = 24;
    private static readonly Rectangle TextBox = new(16, 508, 768, 284);
    private readonly GameSession _session;
    private readonly CompanionScene _scene;
    private readonly Action _done;
    private readonly Action? _later;
    private readonly IDiceRoller _dice;
    private readonly System.Windows.Forms.Timer _clock = new() { Interval = 90 };
    private readonly string[] _cast;
    private Step _step;
    private int _page, _spoken, _tick, _rollTicks;
    private StoryChoice? _choice;
    private D20Roll? _roll;
    private StoryOutcome? _outcome;
    private string? _outcomeFace;

    // later boş değilse sahne seçim yapılmadan bırakılabilir ve sonra baştan açılır.
    internal CompanionSceneScreen(MainGameForm host, GameSession session, CompanionScene scene, Action done, Action? later = null, IDiceRoller? dice = null) : base(host)
    {
        _session = session;
        _scene = scene;
        _done = done;
        _later = later;
        _dice = dice ?? new DiceRoller();
        // Sahnede söz alan herkes, ilk konuşma sırasıyla. İki portre yan yana durur.
        _cast = [.. Enumerable.Range(0, scene.Pages.Count).SelectMany(i => Lines(i)).Select(Speaker).Where(x => x != "" && Portrait(x) is not null)
            .Select(Person).Distinct().Take(2)];
        _clock.Tick += (_, _) =>
        {
            _tick++;
            if (_step == Step.Rolling && _rollTicks > 0) _rollTicks--;
            Invalidate();
        };
        Lay();
        PageTurned();
    }
    public override void OnShown() { base.OnShown(); _clock.Start(); }

    private string[] Lines(int page) => CompanionScenes.Fill(_session, _scene.Pages[page]).Split('\n');
    private string[] Current => Lines(_page);
    private static string Speaker(string line) => line.IndexOf('|') is > 0 and var bar ? line[..bar] : "";
    // Adını söylemeden önce konuşan da aynı yüzle görünür.
    private static string Person(string speaker) => speaker switch { "Kadın" => "Edda", "Elf" => "Yurien", "İçeriden" => "Ilyra", _ => speaker };
    private string? Portrait(string speaker)
    {
        if (CompanionCatalog.All.FirstOrDefault(x => x.Name == Person(speaker)) is { } who) return CompanionArt.Portrait(who);
        return _scene.Face != "" && speaker is "Dunn" or "Ilyra" or "İçeriden" ? _scene.Face : null;
    }

    private void Lay()
    {
        ResetTargets();
        if (_later is not null && _step is Step.Lines or Step.Choosing)
            Target(new(650, 14, 136, 46), "SONRA", _later, menu: true, small: true);
        if (_step == Step.Choosing)
        {
            var choices = _scene.Choices;
            int top = 780 - 58 * choices.Count;
            for (int i = 0; i < choices.Count; i++)
            {
                StoryChoice choice = choices[i];
                var button = Target(new(44, top + i * 58, 712, 54), Label(choice), () => Choose(choice), menu: true);
                button.Enabled = choice.IsAvailable(_session);
            }
            // Tek seçenek varsa Enter doğrudan onu seçer.
            if (choices.Count == 1) FocusTarget(_later is null ? 0 : 1);
        }
        Invalidate();
    }

    // İkinci satırda zar kuralı, kilit nedeni ya da bilinen bedel yazar.
    private string Label(StoryChoice choice)
    {
        string label = StoryText.Format(_session, choice.Label);
        if (!choice.IsAvailable(_session)) return label + "\n" + choice.RequirementText;
        if (choice.Check is { } check)
        {
            int bonus = SkillCheckStoryEvent.CheckBonus(_session, check);
            return $"{label}\n{EncounterReport.StatName(check.Stat)} {Math.Clamp(check.Difficulty - bonus, 2, 20)}+ · d20 {bonus:+#;-#;+0}";
        }
        var cost = choice.Success.OfType<TrustConsequence>().Where(x => x.Amount < 0).ToArray();
        if (cost.Length == 0) return label;
        return label + "\n" + string.Join(" · ", cost.Select(x => x.Summary + (_scene.Id == "notebook-both" && _session.Companions.WouldStrain(x.Who) ? " · ikisinin arası açılır" : "")));
    }

    private void Choose(StoryChoice choice)
    {
        if (_step != Step.Choosing || !choice.IsAvailable(_session)) return;
        _choice = choice;
        if (choice.Check is { } check)
        {
            _roll = _dice.RollD20(SkillCheckStoryEvent.CheckBonus(_session, check));
            _rollTicks = RollTicks;
            _step = Step.Rolling;
            CombatAudio.Play(CombatSound.Dice);
            Lay();
            return;
        }
        Resolve();
    }

    private void Resolve()
    {
        _outcomeFace = _cast.Length == 1 ? _cast[0] : null;
        _outcome = _scene.Resolve(_session, _choice!, _roll);
        _step = Step.Result;
        PageTurned();
        // Yazısı ve sonucu olmayan seçim için boş bir sayfa açılmaz.
        if (Result().Length == 0) { _done(); return; }
        Lay();
    }

    private string Result() => _outcome is not { } o ? "" : string.Join("\n", new[]
    {
        CompanionScenes.Fill(_session, o.Text), string.Join(" · ", o.Consequences.Select(x => x.Summary).Where(x => x.Length > 0))
    }.Where(x => x.Length > 0));

    protected override bool PressOn()
    {
        switch (_step)
        {
            case Step.Lines:
                if (_spoken < Current.Length - 1) _spoken++;
                else if (_page < _scene.Pages.Count - 1) { _page++; _spoken = 0; }
                else { _step = Step.Choosing; Lay(); PageTurned(); }
                break;
            case Step.Rolling:
                if (_rollTicks > 0) _rollTicks = DiceWait.Hurry(_rollTicks);
                else Resolve();
                break;
            case Step.Result: _done(); return true;
            default: return false;
        }
        Invalidate();
        return true;
    }

    protected override void Back() { if (_step is Step.Lines or Step.Choosing) _later?.Invoke(); }

    protected override void Draw(Graphics g)
    {
        if (_scene.Place == CompanionScene.Camp)
            CampArt.Draw(g, Images, Host, _session, new(0, 0, 800, 800), _tick, ground: 500, pose: CampPose.Sitting, fireAtRest: _session.Camp.Night is { Fire.Length: > 0 } night ? night.Fire : "small", absent: _scene.Absent);
        else UiTheme.DrawStoryPicture(g, Images, _scene.Place, TextBox.Top + 20);
        string now = _step == Step.Lines ? Person(Speaker(Current[_spoken])) : _step == Step.Result ? _outcomeFace ?? "" : "";
        for (int i = 0; i < _cast.Length; i++) DrawFace(g, _cast[i], new(i == 0 ? 34 : 574, 300, 192, 192), now == "" || now == _cast[i]);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, TextBox);
        var bar = new Rectangle(200, 484, 400, 44);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, bar);
        UiTheme.DrawTextCentered(g, _scene.Title.ToUpper(new System.Globalization.CultureInfo("tr-TR")), UiTheme.Heading, UiTheme.Gold, bar);
        switch (_step)
        {
            case Step.Lines:
                DrawLines(g, Current, _spoken + 1, new(52, 540, 696, 206));
                ContinueMark.Draw(g, new(56, 756, 688, 24));
                break;
            case Step.Choosing:
                string last = Current[^1];
                int space = 780 - 58 * _scene.Choices.Count - 540;
                UiTheme.DrawWrappedFit(g, last[(last.IndexOf('|') + 1)..], UiTheme.Body, UiTheme.Small, UiTheme.Muted, new(56, 534, 688, space));
                break;
            case Step.Result:
                UiTheme.DrawWrappedFit(g, Result(), UiTheme.Body, UiTheme.Small, UiTheme.Text, new(56, 540, 688, 206));
                ContinueMark.Draw(g, new(56, 756, 688, 24));
                break;
        }
    }

    private void DrawFace(Graphics g, string name, Rectangle frame, bool speaking)
    {
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, frame);
        var inside = Rectangle.Inflate(frame, -12, -12);
        UiTheme.DrawImageFit(g, Images.Get(Portrait(name)!), inside, trimEdges: true);
        if (!speaking) UiTheme.Shade(g, inside, 130);
    }

    // “Ad|söz” satırında ad altın renkte durur. Anlatım satırı bütün genişliği kullanır.
    private static void DrawLines(Graphics g, string[] lines, int shown, Rectangle area)
    {
        const int name = 118;
        bool talk = lines.Any(x => x.Contains('|'));
        int[] heights = [.. lines.Select(x =>
        {
            int bar = x.IndexOf('|');
            return (int)Math.Ceiling(g.MeasureString(x[(bar + 1)..], UiTheme.Body, (bar < 0 ? area.Width : area.Width - name) - 8).Height) + 6;
        })];
        if (heights.Sum() > area.Height)
        {
            // Uzun sayfa küçük yazıyla tek parça basılır, hiçbir satır kaybolmaz.
            UiTheme.DrawWrappedFit(g, string.Join("\n", lines.Take(shown).Select(x => x.Replace("|", ": "))), UiTheme.Body, UiTheme.Small, UiTheme.Text, area);
            return;
        }
        int y = area.Y + (area.Height - heights.Sum()) / 2;
        for (int i = 0; i < shown; i++)
        {
            int bar = lines[i].IndexOf('|');
            if (bar < 0)
            {
                if (talk) UiTheme.DrawLeft(g, lines[i], UiTheme.Body, UiTheme.Small, UiTheme.Muted, new(area.X, y, area.Width, heights[i]));
                else UiTheme.DrawWrappedFit(g, lines[i], UiTheme.Body, UiTheme.Small, UiTheme.Text, new(area.X, y, area.Width, heights[i]));
            }
            else
            {
                UiTheme.DrawText(g, lines[i][..bar], UiTheme.Body, UiTheme.Gold, area.X, y);
                UiTheme.DrawLeft(g, lines[i][(bar + 1)..], UiTheme.Body, UiTheme.Small, UiTheme.Text, new(area.X + name, y, area.Width - name, heights[i]));
            }
            y += heights[i];
        }
    }

    protected override void DrawTop(Graphics g)
    {
        if (_step != Step.Rolling || _roll is null || _choice?.Check is not { } check) return;
        UiTheme.Shade(g, CanvasRectangle, 165);
        UiTheme.DrawSkillCheck(g, Images, _choice.Label, _roll, check.Difficulty, _rollTicks);
        if (_rollTicks <= 0) DiceWait.Footer(g, Images, _roll);
    }

    // ---- Denetim ----
    internal CompanionScene SceneForQa => _scene;
    internal (string Step, int Page, int Line) StateForQa => (_step.ToString(), _page, _spoken);
    internal bool ChoosingForQa => _step == Step.Choosing;
    internal string ResultForQa => Result();
    internal void ChooseForQa(string id) => Choose(_scene.Choices.Single(x => x.Id == id));
    internal void TickForQa(int count) { for (int i = 0; i < count; i++) { _tick++; if (_step == Step.Rolling && _rollTicks > 0) _rollTicks--; } Invalidate(); }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _clock.Dispose();
        base.Dispose(disposing);
    }
}
