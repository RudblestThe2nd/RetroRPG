using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

// TEKNİKLER penceresi, çok hedefli savuruş, karşı hamle ve ustalık bildirimi.
// Kurallar BattleArts içindedir. Bu dosya yalnız seçimi, sırayı ve çizimi bağlar.
internal sealed partial class CombatScreen
{
    private static readonly Rectangle TechniquePanel = new(108, 74, 584, 648);
    private readonly PixelButton[] _useTechnique = new PixelButton[2];
    private PixelButton _techniquesButton = null!, _techniquesBack = null!;
    private StrikeResult? _strikeResult;
    private StatusEffect[]? _effectsBefore;
    private StatusEffect[] _playerEffectsBefore = [];
    private Action? _afterStrike;
    private IReadOnlyList<MasteryGain> _masteryGains = [];

    private void BuildTechniqueButtons()
    {
        _techniquesButton = AddModal("TEKNİKLER", new(210, 480, 380, 50), () => OpenModal(CombatModal.Techniques));
        for (int i = 0; i < _useTechnique.Length; i++)
        {
            int index = i;
            _useTechnique[i] = AddModal("KULLAN", new(526, 200 + i * 222, 134, 46), () => UseTechnique(index));
        }
        _techniquesBack = AddModal("GERİ", new(304, 650, 192, 52), () => OpenModal(CombatModal.Attack));
    }

    // ---- Savaş alanı bilgisi ----

    private bool FatePending => _battle?.FateStrikeEventId is not null && !_session.Story.ScriptedDefeatPlayed;

    // Yakın silahla ulaşılan yuvalar. Ön saf ayaktayken arka saf bu listeye girmez.
    private int[] ReachableSlots()
    {
        bool front = _members.Any(x => x.Present && !x.Rear);
        return Enumerable.Range(0, _members.Length).Where(i => _members[i].Present && (!front || !_members[i].Rear)).ToArray();
    }

    private BattleSpot Spot => new(_side == 0 ? _turn : _party[_side].Turn, _members.Count(x => x.Present), _members[FocusSlot].Rear,
        _acting < 0 && !WeaponRanged ? Blocker?.Npc.Name : null)
    {
        HitBonus = StoryAttackBonus,
        DamageBonus = StoryDamageBonus,
        Reachable = ReachableSlots().Length,
        MeleeThreat = _members.Any(x => x.Present && StrikesUpClose(x)),
        Air = _air,
        Ambush = _ambush
    };
    private bool _ambush;
    private string? AmbushText => _ambush ? $"Pusu · isabet +{BattleSpot.AmbushHit}, hasar +{BattleSpot.AmbushDamage} dahil" : null;
    private int FleeBonus => Hero.FleeBonus + _air.Flee;

    // İsabeti düşüren yara ve hava. Gereken zar bunları zaten içerir.
    private string HitNote(bool ranged, Injury? wound)
    {
        int toll = _arts.AirToll(Spot, ranged);
        return string.Join(" · ", new[] { wound is null ? "" : $"{wound.Name} −{wound.Penalty}", toll == 0 ? "" : $"{_air.Name} −{toll}" }.Where(x => x != ""));
    }

    // Sahnenin köşesinde savaşın havası ve iki tarafa işleyen bedeli.
    private void DrawAirChip(Graphics g)
    {
        if (_ambush)
        {
            string opening = $"PUSU · bu tur isabet +{BattleSpot.AmbushHit}, hasar +{BattleSpot.AmbushDamage}";
            var strip = new Rectangle(Scene.Left + 10, Scene.Top + (_air.BattleText == "" ? 10 : 46), (int)Math.Ceiling(g.MeasureString(opening, UiTheme.Small).Width) + 24, 30);
            using var dark = new SolidBrush(Color.FromArgb(215, 16, 34, 30));
            using var gold = new Pen(UiTheme.Gold, 1.5f);
            g.FillRectangle(dark, strip);
            g.DrawRectangle(gold, strip);
            UiTheme.DrawTextCentered(g, opening, UiTheme.Small, UiTheme.Success, strip);
        }
        if (_air.BattleText == "") return;
        string text = $"{_air.Name}: {_air.BattleText}";
        int width = (int)Math.Ceiling(g.MeasureString(text, UiTheme.Small).Width) + 44;
        var chip = new Rectangle(Scene.Left + 10, Scene.Top + 10, width, 30);
        using var back = new SolidBrush(Color.FromArgb(205, 24, 16, 20));
        using var edge = new Pen(Color.FromArgb(200, 181, 142, 84), 1.5f);
        g.FillRectangle(back, chip);
        g.DrawRectangle(edge, chip);
        WeatherArt.Icon(g, new(chip.X + 7, chip.Y + 5, 20, 20), _air);
        UiTheme.DrawTextCentered(g, text, UiTheme.Small, UiTheme.Text, new(chip.X + 30, chip.Y, width - 34, chip.Height));
    }

    // Arka saftan ya da uzaktan vuran düşmana karşılık verilemez.
    private static bool StrikesUpClose(Member member) => !member.Rear && !member.Npc.AttacksFromRange;

    // Tekniğin bıraktığı etki, zar ve hamle bitip vuruş değene kadar hedefte görünmez.
    // Düşmanın bıraktığı kanama da vuruş oyuncuya değene kadar damlamaz.
    private IReadOnlyList<StatusEffect> VisibleEffects(ICombatant actor) =>
        actor == Player ? StrikeHidden ? _playerEffectsBefore : Player.StatusEffects.Active :
        _effectsBefore is not null && actor == _enemy && (_pendingPlayerFeedback || (_feedbackFromPlayer && _feedbackTicks > ImpactTick))
            ? _effectsBefore : actor.StatusEffects.Active;

    // Çivili düşmanın kaçış niyeti, bu sıra gerçekten kaçamayacaksa saldırı olarak yazılır.
    private static EnemyAction ShownIntent(Member member) =>
        member.Npc.StatusEffects.Active.Any(x => x is PinnedEffect && x.RemainingTurns > 1)
            ? EnemyTurns.Actual(member.Npc, member.Intent) : member.Intent;

    private string StrikeNote => _strikeResult is not { } result ? ""
        : string.Join(" · ", new[] { result.Resisted }.Concat(result.Effects.Select(x => (string?)x.Name)).Where(x => x is not null));

    private string CriticalText => Player.EquippedWeapon?.CriticalThreshold is < 20 and int from ? $"{from}-20 zarı kritik" : "20 zarı kritik";

    private string? EdgeText
    {
        get
        {
            if (_arts.Family is not { } family || !_arts.HasEdge(_enemy, Spot)) return null;
            return $"{family.Name} ustalığı · isabet +1" + (_arts.Rank >= MasteryRank.Skilled ? $", hasar +{family.EdgeDamage} dahil" : " dahil");
        }
    }

    private string PowerText(AttackClassPower power)
    {
        AttackForecast f = _arts.PreviewPower(power, _enemy, Spot);
        return $"İSABET {f.Needed}+ · HASAR {f.Lowest}-{f.Highest}";
    }

    // ---- Kullanım ----

    private void ConfigureTechniqueButtons()
    {
        IReadOnlyList<ActiveTechnique> techniques = _arts.Techniques;
        for (int i = 0; i < _useTechnique.Length; i++)
        {
            _useTechnique[i].Visible = i < techniques.Count;
            if (i >= techniques.Count) continue;
            _useTechnique[i].Enabled = _members[_selected].Present && _arts.Block(techniques[i], _enemy, Spot) is null;
            _useTechnique[i].Text = techniques[i].Kind == TechniqueKind.Aim ? _arts.Aimed(_enemy) ? "ATEŞ ET" : "NİŞAN AL" : "KULLAN";
        }
        _techniquesBack.Visible = true;
    }

    private void UseTechnique(int index)
    {
        if (_modal != CombatModal.Techniques || _arts.Techniques.ElementAtOrDefault(index) is not { } technique) return;
        if (!_members[_selected].Present || _arts.Block(technique, _enemy, Spot) is not null) return;
        if (technique.Kind == TechniqueKind.Counter || (technique.Kind == TechniqueKind.Aim && !_arts.Aimed(_enemy)))
        {
            bool counter = technique.Kind == TechniqueKind.Counter;
            PlayBeat(counter ? CombatBeat.PlayerGuard : CombatBeat.Aim, FinishSupportTurn, () =>
            {
                if (!_arts.Use(technique, _enemy, Spot)) return;
                _defending = !Party && Player.DefenseBonus > 0;
                ReportSupport(technique.Name, counter ? $"KARŞILIK HAZIR · AC +{Player.DefenseBonus}" : "NİŞAN HAZIR", counter ? CombatSound.Block : CombatSound.Dice);
            });
            return;
        }
        AttackMove move = _arts.MoveOf(technique);
        if (!_arts.Use(technique, _enemy, Spot)) return;
        if (Player.DefenseBonus < 0) AddLog($"SAVUNMAN AÇIK: AC −{-Player.DefenseBonus}");
        if (technique.Kind == TechniqueKind.Sweep) Sweep(move);
        else SwingTechnique(move, move.Name);
    }

    private void SwingTechnique(AttackMove move, string title)
    {
        _rangedPower = false;
        _rapidHit = move.Technique?.Id == "quick-cut";
        _impactArt = WeaponRanged ? "projectile" : move.Technique?.Id is "crushing-blow" or "great-cleave" or "find-opening" or "stunning-blow" ? "critical" : "slash";
        StartStrike(title, () => _arts.Strike(move, _enemy, Spot));
    }

    // Her hedefe ayrı d20 ve ayrı hasar zarı atılır, her sonuç kendi penceresinde görünür. Seçili hedef ilk sıradadır.
    private void Sweep(AttackMove move)
    {
        int chosen = _selected, swing = 0;
        int[] targets = ReachableSlots().OrderBy(i => i == chosen ? 0 : 1).ToArray();
        void Next()
        {
            if (swing == targets.Length)
            {
                if (_members[chosen].Present) _selected = chosen;
                EndPlayerAction();
                return;
            }
            _selected = targets[swing++];
            _afterStrike = Next;
            SwingTechnique(move, $"{move.Name} {swing}/{targets.Length}");
        }
        Next();
    }

    // Seni ıskalayan yakın saldırıya, düşmanın hamlesi bittikten sonra tek karşılık. Sonra düşman sırası kaldığı yerden sürer.
    private void AfterEnemyStrike(AttackRoll roll, Action afterFeedback)
    {
        if (!StrikesUpClose(_members[FocusSlot]) || _arts.Counter(_enemy, roll) is not { } riposte)
        {
            FinishEnemyAction(afterFeedback);
            return;
        }
        _afterStrike = () => FinishEnemyAction(afterFeedback);
        SwingTechnique(riposte, riposte.Name);
    }

    // ---- Çizim ----

    private static string BodyText(EnemyNpc enemy)
    {
        var parts = new List<string>();
        if (enemy.Has(EnemyTraits.Armed)) parts.Add(enemy.StatusEffects.Has<DisarmedEffect>() ? "silahı düştü" : "silahlı");
        if (enemy.Has(EnemyTraits.Shield)) parts.Add("kalkanlı");
        if (enemy.Has(EnemyTraits.Armored)) parts.Add("zırhlı");
        if (enemy.Has(EnemyTraits.Large)) parts.Add("iri");
        if (enemy.Has(EnemyTraits.Formless)) parts.Add("bedensiz");
        if (enemy.Guarding) parts.Add("siperde");
        return parts.Count == 0 ? "silahsız" : string.Join(", ", parts);
    }

    private void DrawTechniques(Graphics g)
    {
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(128, 88, 544, 48));
        UiTheme.DrawTextCentered(g, $"TEKNİKLER · {_arts.Family?.Name.ToUpper(Turkish) ?? "BİLİNMEYEN SİLAH"}", UiTheme.Heading, UiTheme.Gold, new(138, 94, 524, 38));
        if (_arts.Family is not { } family)
        {
            UiTheme.DrawWrappedCentered(g, "Bu silahın ustalığı yok. Yalnız temel saldırılar kullanılabilir.", UiTheme.Body, UiTheme.Text, new(150, 260, 500, 80));
            return;
        }
        string progress = Player.Mastery.Next(family) is int next ? $"{Player.Mastery.Points(family)}/{next}" : "son seviye";
        UiTheme.DrawTextCentered(g, $"{WeaponMastery.RankName(_arts.Rank)} · {progress}", UiTheme.Small, UiTheme.Success, new(128, 139, 544, 22));
        UiTheme.DrawTextCentered(g, $"Hedef: {_enemy.Name} · {BodyText(_enemy)}", UiTheme.Small, UiTheme.Text, new(128, 161, 544, 24));
        for (int i = 0; i < _arts.Techniques.Count; i++) DrawTechniqueCard(g, _arts.Techniques[i], new(128, 188 + i * 222, 544, 216));
    }

    private void DrawTechniqueCard(Graphics g, ActiveTechnique technique, Rectangle card)
    {
        BattleSpot spot = Spot;
        // Nişan ve karşılık bu turda vurmaz, pusu bonusu onlara yetişmez.
        if (technique.Kind == TechniqueKind.Counter || technique.Kind == TechniqueKind.Aim && !_arts.Aimed(_enemy)) spot = spot with { Ambush = false };
        string? block = _arts.Block(technique, _enemy, spot);
        bool open = block is null, learned = _arts.Rank >= technique.Needs;
        UiTheme.DrawPanel(g, Images, open ? PanelStyle.StoneWood : PanelStyle.Stone, card);
        int x = card.X + 16, width = card.Width - 32;
        UiTheme.DrawWrapped(g, technique.Name.ToUpper(Turkish), UiTheme.Heading, open ? UiTheme.Gold : UiTheme.Muted, new(x, card.Y + 14, 370, 30));

        AttackForecast f = _arts.Preview(_arts.MoveOf(technique), _enemy, spot);
        Color ink = open ? UiTheme.Text : UiTheme.Muted;
        UiTheme.DrawWrapped(g, $"İsabet {f.Needed}+ · Hasar {f.Lowest}-{f.Highest}", UiTheme.Body, open ? UiTheme.Success : UiTheme.Muted, new(x, card.Y + 47, 370, 26));
        string cost = $"Maliyet {technique.Turns} tur" + (technique.Wait > 0 ? $" · Bekleme {technique.Wait} tur" : "");
        UiTheme.DrawWrapped(g, $"{cost} · Kritik {(f.CriticalFrom == 20 ? "20" : $"{f.CriticalFrom}-20")} zarında {f.CriticalLowest}-{f.CriticalHighest}", UiTheme.Small, ink, new(x, card.Y + 74, width, 24));
        UiTheme.DrawWrapped(g, technique.Description, UiTheme.Small, ink, new(x, card.Y + 98, width, 66));

        var notes = new List<string>();
        string hinder = HitNote(WeaponRanged, Player.Injuries.Hindering(Player.EquippedWeapon));
        if (hinder != "") notes.Add(hinder + " dahil");
        if (technique.Kind != TechniqueKind.Counter && technique.Resisted(_enemy) is { } resisted) notes.Add(resisted);
        if (spot.Ambush && AmbushText is { } opening) notes.Add(opening);
        else if (EdgeText is { } edge) notes.Add(edge);
        if (notes.Count > 0)
            UiTheme.DrawWrapped(g, string.Join(" · ", notes), UiTheme.Small, hinder != "" ? UiTheme.Danger : UiTheme.Success,
                new(x, card.Y + 164, width, 24));
        string state = block ?? (technique.Kind == TechniqueKind.Aim && _arts.Aimed(_enemy) ? "Nişan hazır. Ateş edebilirsin." : "Hazır");
        UiTheme.DrawWrapped(g, learned ? state : $"KİLİTLİ · {state}", UiTheme.Small, open ? UiTheme.Success : UiTheme.Danger, new(x, card.Y + 188, width, 24));
    }

    // Seviye atlama ve ustalık kazancı zafer penceresinin altında yazar, ayrı pencere açılmaz.
    private void DrawVictoryNotes(Graphics g)
    {
        var notes = new List<(string Text, Color Ink)>();
        if (_levelsGained > 0) notes.Add(($"SEVİYE {Player.Level}! CAN VE SINIF GÜCÜ ARTTI.", UiTheme.Gold));
        MasteryGain[] ranks = _masteryGains.Where(x => x.RankUp).ToArray();
        // Tek aile yükseldiyse iki açık satır, birden çok aile yükseldiyse kısa tek satır.
        if (ranks.Length == 1)
        {
            notes.Add(($"{ranks[0].Family.Name} kullanımında {WeaponMastery.RankName(ranks[0].After)} seviyesine ulaştın.", UiTheme.Success));
            notes.Add((LearnedText(ranks[0]), UiTheme.Success));
        }
        else if (ranks.Length > 1)
            notes.Add((string.Join(" · ", ranks.Select(x => $"{x.Family.Name}: {WeaponMastery.RankName(x.After)}")), UiTheme.Success));
        string gains = string.Join(" · ", _masteryGains.Where(x => x.Points > 0 && !x.RankUp)
            .Select(x => $"{x.Family.Name} ustalığı +{x.Points}{(Player.Mastery.Next(x.Family) is int next ? $" ({Player.Mastery.Points(x.Family)}/{next})" : "")}"));
        if (gains.Length > 0) notes.Add((gains, UiTheme.Text));
        // Düşen, ölen ve seviye atlayan yoldaş en üstte yazar.
        notes.InsertRange(0, _partyNotes.Select(x => (x, x.EndsWith("öldü.", StringComparison.Ordinal) ? UiTheme.Danger : UiTheme.Gold)));
        for (int i = 0; i < Math.Min(3, notes.Count); i++)
            UiTheme.DrawTextCentered(g, notes[i].Text, UiTheme.Small, notes[i].Ink, new(176, 447 + i * 23, 448, 23));
    }

    private static string LearnedText(MasteryGain gain)
    {
        string learned = string.Join(", ", ActiveTechniqueCatalog.For(gain.Family, gain.After)
            .Where(x => x.Needs > gain.Before && x.Needs <= gain.After).Select(x => x.Name));
        return learned.Length > 0 ? $"{learned} tekniğini öğrendin." : gain.Family.PerkText(gain.After) + ".";
    }
}
