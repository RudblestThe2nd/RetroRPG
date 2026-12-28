using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// WorldEncounter taban sınıfının tüm alt türlerini aynı akışla oynatır.
internal sealed class EncounterScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly WorldEncounter _encounter;
    private readonly DiceRoller _dice = new();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 90 };
    private readonly PixelButton[] _choiceButtons;
    private readonly PixelButton _leave;
    private D20Roll? _roll;
    private EncounterChoice? _selectedChoice;
    private int _ticks;
    private bool _dieOpen;      // Zar penceresi oyuncu basana kadar açık kalır.
    private string _result = "";

    public EncounterScreen(MainGameForm host, GameSession session, WorldEncounter encounter) : base(host)
    {
        _session = session;
        _encounter = encounter;
        _timer.Tick += (_, _) => AnimateRoll();
        _choiceButtons = encounter.Choices.Select((choice, index) =>
            AddButton(new PixelButton(new Rectangle(32 + index * 254, 714, 240, 58), choice.Label, () => BeginCheck(choice))
            { Skin = PixelButton.MedievalLarge, Font = UiTheme.Small })).ToArray();
        _leave = AddButton(new PixelButton(new Rectangle(540, 714, 228, 58), "UZAKLAŞ", ReturnToMap)
        { Skin = PixelButton.MedievalLarge });
    }

    private void BeginCheck(EncounterChoice choice)
    {
        if (_roll is not null || _result.Length > 0) return;
        _selectedChoice = choice;
        _roll = _dice.RollD20(WorldEncounter.CheckBonus(_session.Player, choice.CheckStat));
        _ticks = 24;
        _dieOpen = true;
        foreach (PixelButton button in _choiceButtons) button.Enabled = false;
        _leave.Enabled = false;
        _timer.Start();
        Invalidate();
    }

    private void AnimateRoll()
    {
        _ticks--;
        if (_ticks > 0) { Invalidate(); return; }
        _timer.Stop();
        D20Roll roll = _roll!;
        EncounterChoice choice = _selectedChoice!;
        bool success = roll.IsNaturalTwenty || (!roll.IsNaturalOne && roll.Total >= choice.Difficulty);
        EncounterOutcome outcome = success ? choice.Success : choice.Failure;
        string summary = outcome.ApplyHealth(_session.Player, _encounter.Name);
        Apply(outcome);
        _result = $"{(success ? "BAŞARI" : "BAŞARISIZLIK")}: {summary}";
        _session.Flags[$"encounter:{_encounter.EncounterId}"] = $"{choice.Id}:{(success ? "success" : "failure")}";
        _session.Living.RecordEncounter(_encounter, choice.Id, success);
        Host.Autosave();
        _leave.Text = _session.Player.IsAlive ? "YOLUNA DEVAM ET" : "DEVAM ET";
        _leave.Bounds = new Rectangle(270, 714, 260, 58);
        _leave.Visible = false;
        foreach (PixelButton button in _choiceButtons) button.Visible = false;
        Invalidate();
    }

    // Sonuç zar durunca bir kez uygulanıp kaydedildi. Basış yalnız pencereyi kapatır.
    protected override bool PressOn()
    {
        if (!_dieOpen) return false;
        if (_ticks > 0) _ticks = DiceWait.Hurry(_ticks);
        else
        {
            _dieOpen = false;
            _leave.Visible = _leave.Enabled = true;
        }
        Invalidate();
        return true;
    }

    internal (bool Open, int Dice, string Result) StateForQa => (_dieOpen, _ticks, _result);

    private void Apply(EncounterOutcome outcome)
    {
        _session.Player.Gold = Math.Max(0, _session.Player.Gold + outcome.GoldDelta);
        if (outcome.AddPotion)
            _session.Player.Inventory.Add(new Consumable("İyileştirme İksiri", 10, .5, 6));
        if (outcome.Stat is BackgroundStat stat && outcome.StatDelta != 0)
            ChangeStat(stat, outcome.StatDelta);
        if (outcome.UnlockFlag is string flag)
            _session.ApplyUnlock(flag);
        if (outcome.ItemId is string itemId)
            _session.Player.Inventory.Add(CreateRewardItem(itemId));
    }

    private void ChangeStat(BackgroundStat stat, int amount)
    {
        var stats = _session.Player.Stats;
        switch (stat)
        {
            case BackgroundStat.Strength: stats.Strength += amount; break;
            case BackgroundStat.Dexterity: stats.Dexterity += amount; break;
            case BackgroundStat.Constitution: stats.Constitution += amount; break;
            case BackgroundStat.Intelligence: stats.Intelligence += amount; break;
            case BackgroundStat.Wisdom: stats.Wisdom += amount; break;
            case BackgroundStat.Charisma: stats.Charisma += amount; break;
        }
    }

    private static Item CreateRewardItem(string id) => id switch
    {
        "ration" => new Consumable("Yol Azığı", 4, .4, 3),
        "honey" => new Consumable("Yabani Bal", 5, .3, 4),
        "herb" => new Consumable("Şifalı Ot", 6, .2, 4),
        "lockpicks" => new QuestItem("Maymuncuk Takımı", "tool:lockpicks"),
        "torch" => new QuestItem("Maceracı Meşalesi", "tool:torch"),
        _ => new QuestItem("Keşif Hatırası", $"encounter:{id}")
    };

    private void ReturnToMap()
    {
        if (!_session.Player.IsAlive) Host.ShowDeath(_encounter.Name);
        else Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        if (IsPressKey(key)) { if (!PressOn() && _result.Length > 0) ReturnToMap(); }
        else if (key == Keys.Escape && _leave.Enabled) ReturnToMap();
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(_encounter.AssetPath), CanvasRectangle);
        UiTheme.DrawPanel(g, Images, PanelStyle.PurpleHeader, new Rectangle(26, 448, 748, 254));
        UiTheme.DrawTextCentered(g, _encounter.Name.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), UiTheme.Title, UiTheme.Gold,
            new Rectangle(55, 460, 690, 38));
        UiTheme.DrawTextCentered(g, _encounter.Description, UiTheme.Small, UiTheme.Text, new Rectangle(60, 505, 680, 36));
        if (_result.Length == 0 || _dieOpen)
        {
            DrawChoice(g, _encounter.Choices[0], 550);
            DrawChoice(g, _encounter.Choices[1], 616);
        }
        else
        {
            UiTheme.DrawWrappedCentered(g, _result, UiTheme.Body,
                _session.Player.IsAlive ? UiTheme.Success : UiTheme.Danger, new Rectangle(80, 548, 640, 84));
            UiTheme.DrawTextCentered(g, $"{DiceWait.Sum(_roll!)}   ·   Zorluk {_selectedChoice!.Difficulty}", UiTheme.Small, UiTheme.Text, new Rectangle(80, 636, 640, 26));
            ContinueMark.Draw(g, new Rectangle(80, 668, 640, 24), "ENTER");
        }
    }

    private void DrawChoice(Graphics g, EncounterChoice choice, int y)
    {
        var player = _session.Player;
        int bonus = WorldEncounter.CheckBonus(player, choice.CheckStat);
        string rule = $"{choice.Label} · {EncounterReport.StatName(choice.CheckStat)} {NewsCheck.RequiredRoll(choice.Difficulty, bonus)}+";
        if (choice.CheckStat == BackgroundStat.Constitution && player.Injuries.Endurance > 0)
            rule += $" · Kaburga −{player.Injuries.Endurance} dahil";
        UiTheme.DrawText(g, rule, UiTheme.Small, UiTheme.Gold, 66, y);
        UiTheme.DrawWrappedCentered(g, $"Başarı: {choice.Success.Preview(player)}", UiTheme.Small, UiTheme.Success, new Rectangle(58, y + 18, 322, 44));
        UiTheme.DrawWrappedCentered(g, $"Başarısızlık: {choice.Failure.Preview(player)}", UiTheme.Small, UiTheme.Danger, new Rectangle(420, y + 18, 322, 44));
    }

    protected override void DrawTop(Graphics g)
    {
        if (_roll is null || !_dieOpen) return;
        UiTheme.Shade(g, CanvasRectangle, 165);
        UiTheme.DrawSkillCheck(g, Images, _selectedChoice!.Label, _roll, _selectedChoice.Difficulty, _ticks);
        if (_ticks <= 0) DiceWait.Footer(g, Images, _roll);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
