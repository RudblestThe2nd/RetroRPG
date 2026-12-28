using RetroRpg.Core.Combat;

namespace RetroRpg.Game.Screens;

// Her hamlenin sonucu sahnenin altında kart olarak kalır: kim kime vurdu, zar, hasar, kalan can ve yara.
// Oyuncu DEVAM'a, boş yere, Enter'a ya da Boşluk'a basmadan sıra ilerlemez.
internal sealed partial class CombatScreen
{
    private sealed record Report(string Title, string Outcome)
    {
        public AttackRoll? Roll { get; init; }
        public string Text { get; init; } = "";      // Zar olmayan hamlelerin açıklaması.
        public string Note { get; init; } = "";      // Yara, bırakılan etki, zehir ve kanama.
        public ICombatant? Target { get; init; }     // Kalan canı yazılan savaşçı.
        public bool Good { get; init; }              // Oyuncunun işine yarayan sonuç.
    }

    private static readonly Rectangle ReportCard = new(12, 652, 776, 144);
    private Report? _report;
    private Action? _afterReport;
    private string _supportName = "";
    private bool Rolling => _rollTicks > 0 || _damageTicks > 0;
    // Oyuncunun vuruşu Dice penceresinde, ötekilerin hamlesi Report penceresinde bekler.
    private bool Reporting => _report is not null && (_modal == CombatModal.Report || (_modal == CombatModal.Dice && !Rolling && !_pendingPlayerFeedback));

    private void ShowReport(Report report, Action next)
    {
        _report = report;
        _afterReport = next;
        _modal = CombatModal.Report;
        ModalOpen = true;
        ConfigureModalButtons();
        UpdateActions();
    }

    // Hasar, ödül ve sıra kart açılmadan önce işlendi. Basış kartı kapatır ve sıradaki adımı bir kez çalıştırır.
    private void ContinueReport()
    {
        if (!Reporting) return;
        PageTurned();
        if (_modal == CombatModal.Dice) { CompletePlayerResolution(); return; }
        Action next = _afterReport!;
        _afterReport = null;
        _report = null;
        _modal = CombatModal.None;
        ModalOpen = false;
        ConfigureModalButtons();
        next();
    }

    // Dönen zara basmak yalnız o zarı durdurur. Vuruş canlandırması kısadır, basış onu etkilemez.
    protected override bool PressOn()
    {
        if (_beat != CombatBeat.None || _feedbackTicks > 0) return false;
        if (_rollTicks > 0) _rollTicks = DiceWait.Hurry(_rollTicks);
        else if (_damageTicks > 0) _damageTicks = Math.Min(_damageTicks, RollingDamageDie.LandedTick);
        else if (Reporting) ContinueReport();
        else return false;
        return true;
    }

    public override void HandleKey(Keys key)
    {
        if (!IsPressKey(key) || PressOn()) return;
        // Tek düğmesi olan pencerelerde Enter o düğmeye basar.
        int only = _modal switch
        {
            CombatModal.FleeDice => 11,
            CombatModal.Victory when _lootTicks >= 9 => 10,
            CombatModal.FateStrike => 12,
            _ => -1
        };
        if (only >= 0 && _modalActions[only].Visible) _modalActions[only].OnClick();
    }

    private Report PlayerReport() => new($"{Player.Name} → {_enemy.Name}", StrikeOutcome(_lastAttack!, _lastDamage, false))
    {
        Roll = _lastAttack,
        Target = _enemy,
        Good = _lastAttack!.IsHit,
        Note = Join(_lastAttackName, StrikeNote, _enemy.IsAlive || _battle?.EnemyRemainsOnDefeat == true ? "" : $"{_enemy.Name} düştü")
    };

    private Report EnemyReport(AttackRoll roll, int damage, StatusEffect? effect, string statuses) =>
        new($"{_enemy.Name} → {Player.Name}", StrikeOutcome(roll, damage, _feedbackBlocked))
    {
        Roll = roll,
        Target = Player,
        Good = !roll.IsHit,
        Note = Join(roll.Injury is { } wound ? $"YARA: {wound.Name}, {wound.Effect}" : "", effect is null ? "" : $"{effect.Name} bıraktı",
            _armorIntercept ? "Kaderbozan seni 1 canda tuttu" : "", statuses == "" ? "" : $"{_enemy.Name}: {statuses}")
    };

    private static string StrikeOutcome(AttackRoll roll, int damage, bool blocked) =>
        roll.IsHit ? damage > 0 ? $"−{damage} CAN" : "HASAR YOK" : blocked ? "BLOK" : "ISKA";

    // Zehir, kanama ve sersemleme gibi tur başı etkileri. Bir şey olmadıysa kart açılmaz.
    private static string StatusSummary(IReadOnlyList<StatusTurnResult> statuses) => Join(
        [.. statuses.Where(x => x.Damage > 0).Select(x => $"{StatusName(x)} −{x.Damage} can")]);
    // Günlük satırı "ZEHİR: -2 CAN" biçimindedir, kartta yalnız adı kullanılır.
    private static string StatusName(StatusTurnResult status) => status.Text[..1] + status.Text[1..status.Text.IndexOf(':')].ToLower(Turkish);

    private void ReportPlayerStatuses(IReadOnlyList<StatusTurnResult> statuses, Action next)
    {
        int lost = statuses.Sum(x => x.Damage);
        bool skips = statuses.Any(x => x.SkipsTurn);
        if (lost == 0 && !skips) { next(); return; }
        ShowReport(new(Player.Name, lost > 0 ? $"−{lost} CAN" : "TUR GEÇTİ")
        {
            Target = Player,
            Text = Join(StatusSummary(statuses), skips && Player.IsAlive ? "Sersemledin, bu turu kaçırdın" : "")
        }, next);
    }

    private static string Join(params string?[] parts) => string.Join(" · ", parts.Where(x => !string.IsNullOrEmpty(x)));

    private void DrawReport(Graphics g)
    {
        Report report = _report!;
        Color ink = report.Good ? UiTheme.Success : report.Roll is not null || report.Outcome.StartsWith('−') ? UiTheme.Danger : UiTheme.Gold;
        if (report.Target is { } struck)
        {
            // Sonuç, vurulan savaşçının başının üstünde de durur.
            Rectangle body = SideOf(struck) is >= 0 and var side ? AllyBounds(side) : SlotBounds(FocusSlot);
            var label = new Rectangle(Math.Clamp(body.X + body.Width / 2 - 85, Scene.X + 6, Scene.Right - 176), Math.Max(Scene.Y + 6, body.Y - 44), 170, 38);
            using var dark = new SolidBrush(Color.FromArgb(215, 24, 16, 20));
            g.FillRectangle(dark, label);
            UiTheme.DrawTextCentered(g, report.Outcome, UiTheme.Heading, ink, label);
        }

        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, ReportCard);
        int left = ReportCard.X + 16;
        if (report.Roll is { } roll)
        {
            RollingD20.Draw(g, new(left, ReportCard.Y + 12, 88, 88), roll.RawValue, 0);
            UiTheme.DrawTextCentered(g, "d20", UiTheme.Small, UiTheme.Gold, new(left, ReportCard.Y + 104, 88, 24));
            if (roll.Damage is { } die)
            {
                RollingDamageDie.Draw(g, new(left + 92, ReportCard.Y + 12, 88, 88), die.Sides, die.DieValue, 0);
                UiTheme.DrawTextCentered(g, $"d{die.Sides}", UiTheme.Small, UiTheme.Gold, new(left + 92, ReportCard.Y + 104, 88, 24));
            }
            left += roll.Damage is null ? 100 : 192;
        }
        int width = 580 - left;
        UiTheme.DrawTextCentered(g, report.Title, UiTheme.Heading, UiTheme.Gold, new(left, ReportCard.Y + 10, width, 30));
        int y = ReportCard.Y + 42;
        foreach (string line in ReportLines(report))
        {
            UiTheme.DrawTextCentered(g, line, UiTheme.Small, UiTheme.Text, new(left, y, width, 24));
            y += 25;
        }
        UiTheme.DrawWrappedCentered(g, report.Note, UiTheme.Small, report.Good ? UiTheme.Muted : UiTheme.Gold, new(left, y, width, ReportCard.Bottom - 8 - y));

        UiTheme.DrawTextCentered(g, report.Outcome, UiTheme.Title, ink, new(588, ReportCard.Y + 8, 192, 38));
        if (report.Target is not { } target) return;
        UiTheme.DrawTextCentered(g, $"Kalan can {target.Health}/{target.MaxHealth}", UiTheme.Small, UiTheme.Text, new(588, ReportCard.Y + 46, 192, 22));
        UiTheme.DrawBar(g, new(600, ReportCard.Y + 70, 168, 13), target.Health, target.MaxHealth, UiTheme.Danger);
    }

    private static IEnumerable<string> ReportLines(Report report)
    {
        if (report.Roll is not { } roll)
        {
            if (report.Text != "") yield return report.Text;
            yield break;
        }
        yield return $"{DiceWait.Sum(roll)} · AC {roll.TargetArmorClass} · {(!roll.IsHit ? "ISKA" : roll.IsCritical ? "KRİTİK" : "İSABET")}";
        if (roll.Damage is not { } damage) yield break;
        string formula = DamageFormula(damage);
        yield return $"Hasar d{damage.Sides}: {formula}" + (formula == damage.Total.ToString() ? "" : $" = {damage.Total}");
    }

    // ---- Denetim ----

    // Denetimler sırayı oyuncunun yolundan yürütür: canlandırma ilerler, açık karta basılır.
    // Oyuncunun kendi vuruş sonucu ve soru pencereleri burada geçilmez.
    private bool StepForQa()
    {
        if (IsDisposed) return false;
        if (_timer.Enabled || _beat != CombatBeat.None || Rolling || _feedbackTicks > 0) { Tick(); return true; }
        if (_modal != CombatModal.Report) return false;
        ContinueReport();
        return true;
    }

    internal bool ReportForQa => Reporting;
    internal string ReportTextForQa => _report is null ? "" : Join([_report.Title, _report.Outcome, .. ReportLines(_report), _report.Note]);
    internal bool PlayerReadyForQa => _modal == CombatModal.None && _actions[0].Enabled;
    internal (int Health, int Enemy, int Turn, int Dice) StateForQa => (Player.Health, _enemy.Health, _turn, _rollTicks);
    internal void AttackForQa() { OpenModal(CombatModal.Attack); _modalActions[0].OnClick(); }
    internal void FleeForQa() { OpenModal(CombatModal.Escape); _modalActions[8].OnClick(); }
    internal bool FleeDieForQa => _modal == CombatModal.FleeDice && _rollTicks <= 0;
    internal void DefendForQa() => Defend();
}
