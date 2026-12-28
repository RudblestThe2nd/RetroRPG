using System.Drawing.Drawing2D;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal enum CombatModal { None, Attack, Power, Dice, Inventory, Escape, FleeDice, Victory, FateStrike, Techniques, Report, Risk }

// Eylemler önce kendi penceresini açar. Eşya saldırı yapmaz; kaçıştan önce düşman vurur.
// Hikâye savaşları (Göz Piskoposu, Vaelor) aynı ekranı CombatStoryEvent ile kullanır.
internal sealed partial class CombatScreen : GameScreen
{
    private const int FeedbackDuration = 12;
    private const int ImpactTick = 7;
    private const string DiceFolder = "assets/final-production-v2/combat/dice/";
    private static readonly Rectangle Scene = new(16, 203, 594, 454);
    private static readonly Color StatsInk = Color.FromArgb(14, 14, 14);
    private static readonly Color LogInk = Color.FromArgb(19, 19, 18);
    private static readonly int[] InitiativeCards = [50, 115, 189, 259, 331, 395, 464, 532];
    private static readonly System.Globalization.CultureInfo Turkish = new("tr-TR");
    private readonly GameSession _session;
    private readonly HexTile _tile;
    private readonly CombatStoryEvent? _battle;
    private readonly LocalBattle? _localFight;
    internal Sky Air => _air;
    internal Biome Ground => _tile.Biome;
    private readonly Sky _air;   // Savaş başlarken ölçülür, savaş bitene kadar değişmez.
    internal CombatScreen(MainGameForm host, GameSession session, HexTile tile, LocalBattle fight, IDiceRoller? combatDice = null)
        : this(host,session,tile,null,combatDice,fight) { }
    private EnemyNpc _enemy => _members[FocusSlot].Npc;
    private readonly CombatService _combat;
    private readonly DiceRoller _dice = new();
    private readonly List<string> _log = [];
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 90 };
    private readonly PixelButton[] _actions;
    private readonly List<PixelButton> _modalActions = [];
    private readonly bool _playerFirst;
    private EnemyAction _enemyIntent { get => _members[FocusSlot].Intent; set => _members[FocusSlot].Intent = value; }
    private CombatModal _modal;
    private int _turn = 1, _rollTicks, _feedbackTicks, _deathTicks = -1, _lastRoll = 20, _lastDamage, _hoveredInitiative = -1;
    private string _lastAttackName = "NORMAL SALDIRI";
    private string _impactArt = "slash";
    private bool _rapidHit;
    private AttackRoll? _lastAttack;
    private DamageResult? _rollingDamage;
    private int _damageTicks;
    private D20Roll? _fleeRoll;
    private int _fleeDamage;
    private bool _defending, _pendingPlayerFeedback;
    private bool _feedbackFromPlayer, _feedbackHit, _feedbackCritical, _feedbackBlocked, _feedbackSoundPlayed;
    private int _feedbackDamage;
    private Action? _afterFeedback;
    private int _victoryExperience, _levelsGained;
    private Item? _loot;
    private bool _enemyFled, _drivenOff;

    // ambush: haritada 20 atıp pusuyu önce gören oyuncunun savaşı. İlk sıra ve ilk saldırının bonusu onundur.
    public CombatScreen(MainGameForm host, GameSession session, HexTile tile, IDiceRoller? combatDice = null, bool ambush = false)
        : this(host, session, tile, battle: null, combatDice, null, ambush) { }

    public CombatScreen(MainGameForm host, GameSession session, CombatStoryEvent battle)
        : this(host, session, session.Map.Get(session.CurrentHex)!, battle, null) { }

    private CombatScreen(MainGameForm host, GameSession session, HexTile tile, CombatStoryEvent? battle, IDiceRoller? combatDice, LocalBattle? localFight=null, bool ambush=false) : base(host)
    {
        _session = session; _tile = tile; _battle = battle; _localFight=localFight;
        // Hikâye savaşlarının sahnesi yazılıdır, hava onlara işlemez.
        _air = battle is null ? session.Weather.Over(tile) : Sky.Clear;
        _combat = new CombatService(combatDice ?? _dice);
        _party = MakeParty();
        _members = MakeFormation(host, tile, battle);
        if (battle is null && localFight is null)
            foreach (var m in _members.Where(m => session.Living.OutlawsYield(tile, m.Definition!)))
                m.Npc.Behavior = new FrightenedBehavior();
        // Kaderin Hükmü’yle biten ilk savaşta düşman sertleşmez, o savaş zaten kazanılmaz.
        if (battle?.FateStrikeEventId is null) PartyRules.Harden([.. _members.Select(x => x.Npc)], _party.Length - 1);
        foreach (var member in _party) { member.Body.StatusEffects.Clear(); member.Body.DefenseBonus = 0; }
        for (int i = 0; i < _members.Length; i++) { _selected = i; PrepareEnemyIntent(1); }
        _selected = 0;
        _timer.Tick += (_, _) => Tick();
        _flashTimer.Tick += (_, _) => { _flashTimer.Stop(); Invalidate(); };
        _visualTimer.Tick += (_, _) =>
        {
            _visualFrame = (_visualFrame + 1) % 240;
            if (!ModalOpen || Reporting || _modal == CombatModal.Victory) Invalidate();
        };
        _actions =
        [
            AddButton(new PixelButton(new Rectangle(55, 682, 128, 86), "", () => OpenModal(CombatModal.Attack))),
            AddButton(new PixelButton(new Rectangle(195, 682, 126, 86), "", () => OpenModal(CombatModal.Power))),
            AddButton(new PixelButton(new Rectangle(332, 682, 126, 86), "", OpenBattleBag)),
            AddButton(new PixelButton(new Rectangle(470, 682, 128, 86), "", Defend)),
            AddButton(new PixelButton(new Rectangle(612, 682, 124, 86), "", () => OpenModal(CombatModal.Escape)))
        ];
        AddModal("", new(210, 302, 180, 80), () => ChooseAttack(_arts.Basics[0]));
        AddModal("", new(410, 302, 180, 80), () => ChooseAttack(_arts.Basics[1]));
        AddModal("", new(210, 390, 180, 80), () => ChooseAttack(_arts.Basics[2], "critical"));
        AddModal("", new(410, 390, 180, 80), () => ChooseAttack(_arts.Basics[3], "slash", rapid: true));
        AddModal("GERİ", new(304, 510, 192, 58), CloseModal);
        AddModal("DEVAM · ENTER", new(596, 742, 176, 46), ContinueReport);
        AddModal("KULLAN", new(114, 624, 173, 47), UseSelectedItem);
        AddModal("VAZGEÇ", new(515, 624, 173, 47), CloseModal);
        AddModal("KAÇ", new(210, 480, 180, 62), ConfirmFlee);
        AddModal("SAVAŞA DÖN", new(410, 480, 180, 62), CloseModal);
        AddModal(battle is not null ? "DEVAM ET" : localFight?.QuestId.StartsWith("camp:", StringComparison.Ordinal) == true ? "KAMPA DÖN" : "HARİTAYA DÖN", new(304, 520, 192, 68), LeaveAfterVictory);
        AddModal("DEVAM · ENTER", new(290, 573, 220, 55), FinishFlee);
        AddModal("DEVAM ET", new(300, 528, 200, 62), () => Host.FinishStory(_battle!));
        AddModal("KULLAN", new(210, 500, 180, 62), UsePower);
        AddModal("GERİ", new(410, 500, 180, 62), CloseModal);
        BuildBagButtons();
        BuildTechniqueButtons();
        BuildPartyButtons();
        // -1 oyuncu, -2 ve -3 yoldaşlar, sıfırdan büyükler düşman.
        _order = Enumerable.Range(-_party.Length, _party.Length + _members.Length)
            .OrderByDescending(i => _combat.RollInitiative(i < 0 ? _party[-i - 1].Body : _members[i].Npc).Total).ToArray();
        int[] friends = [.. Enumerable.Range(1, _party.Length).Select(i => -i)];
        if (battle?.FateStrikeEventId is not null) _order = [.. friends, 0];
        _ambush = ambush;
        if (ambush) _order = [.. friends, .. _order.Where(i => i >= 0)];
        _playerFirst = _order[0] < 0;
        _cursor = _playerFirst ? 0 : -1;
        _side = _playerFirst ? -_order[0] - 1 : 0;
        if (ambush) AddLog("PUSUYU ÖNCE SEN GÖRDÜN");
        AddLog($"İLK SIRA: {(_playerFirst ? Player.Name : _members[_order[0]].Npc.Name)}");
        UpdateActions();
        PageTurned();
    }

    public override void OnShown()
    {
        base.OnShown();
        _visualTimer.Start();
        if (!Hero.IsAlive) { BeginInvoke(() => Host.ShowDeath(_enemy.Name)); return; }
        void StartTurns() { if (!AskRisk(FirstTurn)) FirstTurn(); }
        if (_battle?.Id == "vaelor-final-fight") PlayBeat(CombatBeat.Unveil, StartTurns);
        else StartTurns();
    }
    private PixelButton AddModal(string text, Rectangle bounds, Action action)
    {
        var b = AddModalButton(new PixelButton(bounds, text, action) { Skin = PixelButton.MedievalLarge, Visible = false });
        _modalActions.Add(b); return b;
    }
    private int HitBonus => Player.AttackBonus + Player.StatusEffects.AttackModifier + StoryAttackBonus + Spot.OpeningHit - _arts.AirToll(Spot, WeaponRanged);
    // Yeni yara vuruşun temas karesine kadar panelde görünmez.
    private (int Hit, string Status)? _beforeStrike;
    private Injury? _strikeInjury;
    private int _swapButton;
    private bool _swapping;
    private bool StrikeHidden => _beforeStrike.HasValue && (_enemyStrike.HasValue || (_feedbackTicks > ImpactTick && !_feedbackFromPlayer));
    private int DamageBonus(int extra = 0) => Math.Max(0, Player.DamageBonus + Player.StatusEffects.DamageModifier + StoryDamageBonus + Spot.OpeningDamage + extra);
    private string AttackLabel(string name, AttackMove move)
    {
        AttackForecast f = _arts.Preview(move, _enemy, Spot);
        return $"{name}\nİSABET {f.Needed}+\nHASAR {f.Lowest}-{f.Highest}";
    }

    // Üç Yol Taşı'nın ışığı yalnız hikâye savaşlarında isabet ve hasar ekler; seçimden önce görünür.
    // Taşların parçaları oyuncunun cebindedir, ışıkları yalnız onun koluna uzanır.
    private int StoryAttackBonus => _side == 0 ? _battle?.PlayerAttackBonus?.Invoke(_session) ?? 0 : 0;
    private int StoryDamageBonus => _side == 0 ? _battle?.PlayerDamageBonus?.Invoke(_session) ?? 0 : 0;

    private Image? EnemyImage(string pose, int? slot = null, bool trim = false)
    {
        if (_members[slot ?? FocusSlot].Npc.VisualAssetId == LivingWorld.HunterVisualId)
            return Images.Get(CharacterArt.HunterFrame(pose), trim: trim);
        string path = _battle is null
            ? Host.Enemies.SpritePath(_members[slot ?? FocusSlot].Definition!, pose)
            : pose == "attack" ? _battle.EnemyAttackSprite : _battle.EnemySprite;
        // Biyom düşmanları ve eski boss atlasları sağa, Vaelor'un iki formu sola saldırır.
        return Images.Get(path, trim: trim || _battle is not null, mirror: !path.Contains("/vaelor/", StringComparison.OrdinalIgnoreCase));
    }

    private static Rectangle FitBottom(Image image, Rectangle area)
    {
        float scale = Math.Min((float)area.Width / image.Width, (float)area.Height / image.Height);
        int width = (int)(image.Width * scale), height = (int)(image.Height * scale);
        return new Rectangle(area.X + (area.Width - width) / 2, area.Bottom - height, width, height);
    }

    private void LeaveAfterVictory()
    {
        if (_battle is null) Host.LeaveLocalBattle(_localFight);
        else Host.FinishStory(_battle);
    }
    private void OpenModal(CombatModal modal) { _modal = modal; ModalOpen = true; ConfigureModalButtons(); UpdateActions(); }
    internal void OpenAttackForQa() => OpenModal(CombatModal.Attack);
    internal void OpenPowerForQa() => OpenModal(CombatModal.Power);
    internal void ShowDiceResultForQa()
    {
        _lastAttackName = "NORMAL SALDIRI";
        _lastAttack = new AttackRoll(18, Player.AttackBonus, _enemy.ArmorClass);
        _lastDamage = Math.Min(8, _enemy.Health);
        _lastRoll = 18;
        _rollTicks = 0;
        _modal = CombatModal.Dice;
        _report = PlayerReport();
        ModalOpen = true;
        ConfigureModalButtons();
        UpdateActions();
    }
    internal void ShowImpactForQa()
    {
        _log.Clear();
        _lastRoll = 20;
        _enemy.ReceiveDamage(Math.Min(8, _enemy.Health));
        AddLog($"SEN d20:20+{Player.AttackBonus}={20 + Player.AttackBonus}");
        AddLog($"AC {_enemy.ArmorClass}: KRİTİK -8");
        _modal = CombatModal.None;
        ModalOpen = false;
        _feedbackTicks = ImpactTick - 1;
        _feedbackFromPlayer = true;
        _feedbackHit = true;
        _feedbackCritical = true;
        _feedbackDamage = 8;
        _feedbackSoundPlayed = true;
        ConfigureModalButtons();
    }
    internal void ShowStatusesForQa()
    {
        _feedbackTicks = 0;
        _log.Clear();
        AddLog("DURUMLAR AKTİF");
        Player.StatusEffects.Add(new BlessingEffect());
        _enemy.StatusEffects.Add(new PoisonEffect());
        _enemyIntent = new EnemyAction("DURUM BÜYÜSÜ", EffectOnHit: () => new CurseEffect());
        _modal = CombatModal.None;
        ModalOpen = false;
        ConfigureModalButtons();
    }
    internal void ShowLootVictoryForQa()
    {
        _loot = LootGenerator.Create(ItemRarity.Epic, 8);
        _victoryExperience = 48;
        _levelsGained = 0;
        _enemyFled = false;
        _modal = CombatModal.Victory;
        ModalOpen = true;
        _rollTicks = 0;
        ConfigureModalButtons();
    }
    private void CloseModal()
    {
        if (_timer.Enabled) return;
        _modal = CombatModal.None; ModalOpen = false; ConfigureModalButtons(); UpdateActions();
    }
    private void ConfigureModalButtons()
    {
        foreach (var b in _modalActions) { b.Visible = false; b.Enabled = true; }
        switch (_modal)
        {
            case CombatModal.Attack:
                string[] names = ["NORMAL", "KESİN", "GÜÇLÜ", "HIZLI"];
                for (int i = 0; i < names.Length; i++) _modalActions[i].Text = AttackLabel(names[i], _arts.Basics[i]);
                for (int i = 0; i <= 4; i++) { _modalActions[i].Visible = true; _modalActions[i].Enabled = i == 4 || CanReach(WeaponRanged); }
                bool strained = Player.Injuries.Weapon(Player.EquippedWeapon) > 0;
                _modalActions[4].Bounds = strained ? new(410, 540, 180, 60) : new(304, 540, 192, 60);
                _techniquesButton.Visible = true;
                _modalActions[_swapButton].Visible = strained;
                if (strained) _modalActions[_swapButton].Text = SwapLabel();
                break;
            case CombatModal.Risk: _stayButton.Visible = _sitButton.Visible = true; break;
            case CombatModal.Power:
                _modalActions[13].Visible = _modalActions[14].Visible = true;
                var power = ClassPowerCatalog.For(Player.Class);
                if (power is HealingClassPower) ShowAidButton(new(230, 366, 340, 42));
                _modalActions[13].Enabled = Player.PowerPoints >= power.Cost && PowerAllowed(power);
                break;
            case CombatModal.Dice: case CombatModal.Report: _modalActions[5].Visible = Reporting; UpdatePartyButtons(); break;
            case CombatModal.Inventory:
                _modalActions[6].Visible = _modalActions[7].Visible = true;
                _modalActions[6].Enabled = SelectedSupply?.CanUse(Aid) == true;
                ShowAidButton(new(300, 580, 200, 40));
                ConfigureBagButtons();
                break;
            case CombatModal.Escape: _modalActions[8].Visible = _modalActions[9].Visible = true; break;
            case CombatModal.FleeDice: _modalActions[11].Visible = _rollTicks <= 0; break;
            case CombatModal.Victory: _modalActions[10].Visible = true; break;
            case CombatModal.FateStrike: _modalActions[12].Visible = true; break;
            case CombatModal.Techniques: ConfigureTechniqueButtons(); break;
        }
        Invalidate();
    }
    private void ChooseAttack(string name, int attackAdjust, int damageDie, int damageAdjust) =>
        ChooseAttack(new AttackMove(name, attackAdjust, damageDie, damageAdjust));
    private void ChooseAttack(AttackMove move, string? impactArt = null, bool rapid = false)
    {
        if (!CanReach(WeaponRanged)) return;
        _rangedPower = false;
        _impactArt = impactArt ?? (WeaponRanged ? "projectile" : "slash");
        _rapidHit = rapid;
        StartStrike(move.Name, () => _arts.Strike(move, _enemy, Spot));
    }

    // Oyuncunun her vuruşu buradan geçer: zar bir kez çözülür, animasyon ve günlük aynı sonucu gösterir.
    private void StartStrike(string name, Func<StrikeResult?> strike)
    {
        StatusEffect[] before = _enemy.StatusEffects.Active.ToArray();
        if (strike() is not { } result) return;
        _effectsBefore = before;
        _strikeResult = result;
        _lastAttackName = name.ToUpper(Turkish);
        _lastAttack = result.Roll;
        _lastDamage = result.Lost;
        _lastRoll = result.Roll.RawValue;
        if (result.Lost > 0) _members[FocusSlot].Grudge = _side;
        LogRoll(ActorName, result.Roll, result.Lost);
        foreach (StatusEffect effect in result.Effects) AddLog($"DURUM: {effect.Name.ToUpper(Turkish)}");
        _pendingPlayerFeedback = true;
        CombatAudio.Play(CombatSound.Dice);
        _modal = CombatModal.Dice;
        ModalOpen = true;
        _rollTicks = 24;
        ConfigureModalButtons();
        _timer.Start();
        UpdateActions();
    }

    private void UsePower()
    {
        ClassPower power = ClassPowerCatalog.For(Player.Class);
        if (!PowerAllowed(power)) return;
        _rangedPower = power is AttackClassPower { IsRanged: true };
        if (!Player.TrySpendPowerPoint(power.Cost)) return;
        if (power is AttackClassPower attack)
        {
            _impactArt = attack.Id switch
            {
                "dragon-breath" or "hell-ray" => "fire",
                "dark-ray" or "chaos-bolt" => "dark",
                "thorn-burst" or "nature-magic" => "poison",
                "marked-shot" => "projectile",
                _ => attack.IsRanged ? "lightning" : "slash"
            };
            _rapidHit = attack.Id is "flurry" or "open-hand-flurry";
            StartStrike(attack.Name, () => _arts.StrikePower(attack, _enemy, Spot));
            SaveTurn();
            return;
        }

        if (power is HealingClassPower healing)
        {
            int amount = _dice.Roll(healing.DieSides) + healing.FixedBonus + Math.Max(0, Player.PrimaryModifier);
            PlayBeat(CombatBeat.Heal, FinishSupportTurn, () =>
            {
                FaceAid();
                int before = Player.Health;
                Player.Heal(amount);
                ReportSupport(power.Name, $"+{Player.Health - before} CAN", CombatSound.Heal);
            });
        }
        else if (power is GuardClassPower guard)
        {
            PlayBeat(CombatBeat.Bless, FinishSupportTurn, () =>
            {
                Player.DefenseBonus = guard.ArmorBonus;
                ReportSupport(power.Name, $"AC +{guard.ArmorBonus}", CombatSound.Block);
            });
        }
    }

    private void CompletePlayerResolution()
    {
        if (_rollTicks > 0 || _damageTicks > 0 || _pendingPlayerFeedback) return;
        // Geniş Savuruş sıradaki hedefe, Karşı Hamle düşman sırasına döner. Ötekiler oyuncunun turunu bitirir.
        Action next = _afterStrike ?? EndPlayerAction;
        _afterStrike = null;
        if (!_enemy.IsAlive) ResolveDeparture(false, next);
        else next();
    }
    private void EndPlayerAction() => EnemyTurn(() =>
    {
        if (EnemyTurnEndedCombat()) return;
        Player.DefenseBonus = 0;
        _arts.EndRound();
        NewTurn();
        CloseModal();
        ActAlone();
    });
    private void FinishSupportTurn()
    {
        void Enemies() => EnemyTurn(() =>
        {
            Player.DefenseBonus = 0;
            _defending = false;
            _arts.EndRound();
            if (EnemyTurnEndedCombat()) return;
            NewTurn();
            SaveTurn();
            CloseModal();
            ActAlone();
        });
        if (_supportResult.Length == 0) { Enemies(); return; }
        ShowReport(SupportReport(), Enemies);
    }
    private void Defend()
    {
        PlayBeat(CombatBeat.PlayerGuard, FinishSupportTurn, () =>
        {
            _defending = !Party; // Grupta siper yalnız alan kişinindir, AC payı bunu zaten gösterir.
            Player.DefenseBonus = 2 - Player.Injuries.Guard;
            _arts.Guard();
            ReportSupport("Savunma", $"AC +{Player.DefenseBonus}", CombatSound.Block);
        });
    }

    // Düşman sırasından sonra savaş bitti mi? Kaderin Hükmü hikâye penceresini, gerçek yenilgi ölüm ekranını açar.
    // Scripted yenilgi normal ölüm sayılmaz; DeathScreen açılmaz ve can 0 iken autosave alınmaz.
    private bool EnemyTurnEndedCombat()
    {
        if (_modal == CombatModal.FateStrike) return true;
        if (_party.Any(x => x.Standing)) return false;
        Host.ShowDeath(_enemy.Name);
        return true;
    }
    private void ConfirmFlee()
    {
        _side = 0; // Kararı ve zarı oyuncu verir, grup birlikte çekilir.
        _fleeRoll = _dice.RollD20(FleeBonus);
        _lastRoll = _fleeRoll.RawValue;
        _fleeDamage = 0;
        _modal = CombatModal.FleeDice;
        _rollTicks = 24;
        CombatAudio.Play(CombatSound.Dice);
        ConfigureModalButtons();
        _timer.Start();
        UpdateActions();
    }

    private void FinishFlee()
    {
        if (_modal != CombatModal.FleeDice || _fleeRoll is null || _rollTicks > 0) return;
        bool success = FleeSucceeds;
        // Başarılı kaçış son canı götürmez. Yoksa 1 canla girilen hikâye savaşından hiç çıkılamazdı.
        _fleeDamage = success ? Math.Min(1, Player.Health - 1) : _dice.Roll(4);
        Player.ReceiveDamage(_fleeDamage);
        AddLog($"KAÇIŞ DAYANIKLILIK: {_fleeRoll.Total}/{Injuries.FleeDifficulty}");
        AddLog($"YORGUNLUK: -{_fleeDamage} CAN");
        void LeaveCombat()
        {
            if (EnemyTurnEndedCombat()) return;
            SettleParty();
            _battle?.Flee(_session);
            _localFight?.Resolve(false);
            Host.Autosave();
            Host.LeaveLocalBattle(_localFight);
        }
        void Leave()
        {
            if (success || !Player.IsAlive) { LeaveCombat(); return; }
            if (Group) { _acting = _members.ToList().FindIndex(x => x.Present); RunEnemyAction(LeaveCombat); }
            else EnemyTurn(LeaveCombat);
        }
        if (!success && Player.IsAlive) AddLog("BAŞARISIZ: SERBEST SALDIRI");
        ShowReport(new(success ? "Kaçış başarılı" : "Kaçış başarısız", $"−{_fleeDamage} CAN")
        {
            Target = Player,
            Text = _fleeDamage == 0 ? "Son gücünle uzaklaştın" : "Kaçarken yoruldun",
            Note = success || !Player.IsAlive ? "" : "Düşman serbest bir saldırı yapacak."
        }, Leave);
    }
    private bool FleeSucceeds => _fleeRoll!.IsNaturalTwenty || (!_fleeRoll.IsNaturalOne && _fleeRoll.Total >= Injuries.FleeDifficulty);
    private void EnemyTurn(Action afterFeedback)
    {
        if (Group) NextGroupActor(afterFeedback);
        else RunEnemyAction(afterFeedback);
    }

    private void RunEnemyAction(Action afterFeedback)
    {
        _ambush = false; // Düşman davrandı, baskın bitti.
        if (Party) _side = AimOf(FocusSlot);
        LastAimForQa = Player.Name;
        string hurt = "";
        // Kaderin Hükmü hiçbir etkiye bakmaz: sersemletme, silahsızlandırma ya da karşılık onu geciktiremez.
        if (!FatePending)
        {
            var (step, statuses) = EnemyTurns.Begin(_enemy, _enemyIntent);
            foreach (StatusTurnResult status in statuses) AddLog(status.Text);
            hurt = StatusSummary(statuses);
            // Vurmayan düşmanın ne yaptığı da kartta yazar.
            void Tell(string outcome, string text, Action next) =>
                ShowReport(new(_enemy.Name, outcome) { Target = _enemy, Text = text, Note = hurt, Good = step != EnemyStep.Guards }, next);
            switch (step)
            {
                case EnemyStep.Falls:
                    Tell($"−{statuses.Sum(x => x.Damage)} CAN", $"{_enemy.Name} düştü", () => ResolveDeparture(false, afterFeedback));
                    return;
                case EnemyStep.Skips:
                    AddLog($"{_enemy.Name.ToUpper(Turkish)} TURU ATLADI");
                    PrepareEnemyIntent(_turn + 1);
                    PlayBeat(CombatBeat.EnemyStun, () => Tell("TUR GEÇTİ", "Sersemledi, bu turu kaçırdı", () => FinishEnemyAction(afterFeedback)));
                    return;
                case EnemyStep.Flees:
                    AddLog($"{_enemy.Name.ToUpper(Turkish)} KAÇTI");
                    PlayBeat(CombatBeat.Retreat, () =>
                    {
                        _members[FocusSlot].Fled = true;
                        Tell("KAÇTI", "Savaş alanından çekildi", () => ResolveDeparture(true, afterFeedback));
                    });
                    return;
                case EnemyStep.Guards:
                    AddLog("DÜŞMAN SAVUNMA: AC +2");
                    PrepareEnemyIntent(_turn + 1);
                    PlayBeat(CombatBeat.Guard, () => Tell("AC +2", "Savunmaya geçti", () => FinishEnemyAction(afterFeedback)));
                    return;
            }
        }

        int before = Player.Health, lastStand = LastStandCharges();
        _beforeStrike = (HitBonus, PlayerStatus());
        _playerEffectsBefore = [.. Player.StatusEffects.Active];
        AttackRoll roll;
        StatusEffect? effect = null;
        if (_battle is null) (roll, effect) = EnemyTurns.Strike(_enemy, Player, _enemyIntent, _combat, _air.Toll(_enemy.AttacksFromRange));
        else
        {
            EnemyTurnResult result = _battle.EnemyTurn(_session, _enemy, _combat, Player);
            if (result.Kind == EnemyTurnKind.ScriptedDefeat)
            {
                AddLog("VAELOR: KADERİN HÜKMÜ");
                PlayBeat(CombatBeat.Judgment, OpenFateStrike);
                return;
            }
            roll = result.Roll!;
        }
        int damage = before - Player.Health;
        LogRoll("DÜŞMAN", roll, damage);
        _strikeInjury = roll.Injury;
        if (_strikeInjury is { } wound) AddLog(wound.Name.ToUpper(Turkish));
        if (effect is not null) AddLog($"DURUM: {effect.Name.ToUpper(Turkish)}");
        _armorIntercept = LastStandCharges() < lastStand;
        if (_armorIntercept) AddLog("KADERBOZAN: 1 CAN'DA DURDU");
        _castAttack = _enemy.Behavior is CasterBehavior || _enemy.Weapon?.AssetId == "fate-ray";
        PrepareEnemyIntent(_turn + 1);
        _enemyStrike = (roll, damage, () => ShowReport(EnemyReport(roll, damage, effect, hurt), () => AfterEnemyStrike(roll, afterFeedback)));
        _modal = CombatModal.None;
        ModalOpen = false;
        _rollTicks = 18;
        CombatAudio.Play(CombatSound.Dice);
        ConfigureModalButtons();
        _timer.Start();
        UpdateActions();
    }

    private void PrepareEnemyIntent(int turn)
    {
        _enemy.PrepareTurn(turn);
        _enemyIntent = _battle is null
            ? _enemy.Behavior.Choose(_enemy, _party[AimOf(FocusSlot)].Body, Math.Max(1, turn))
            : new EnemyAction(_enemy is MiniBossNpc mini ? mini.SpecialAttack.ToUpper(Turkish) : "HİKÂYE SALDIRISI");
    }

    private void FinishEnemyAction(Action continuation)
    {
        if (Group)
        {
            if (Player.IsAlive) continuation();
            else if (Party) AllyFalls(continuation);
            else Host.ShowDeath(_enemy.Name);
            return;
        }
        IReadOnlyList<StatusTurnResult> statuses = AdvancePlayerStatuses();
        ReportPlayerStatuses(statuses, () =>
        {
            if (!Player.IsAlive) { Host.ShowDeath(_enemy.Name); return; }
            if (statuses.Any(x => x.SkipsTurn))
            {
                AddLog("SERSEMLEDİN: TUR ATLADI");
                _arts.EndRound();
                _turn++;
                PlayBeat(CombatBeat.PlayerStun, () => EnemyTurn(continuation));
                return;
            }
            continuation();
        });
    }

    private IReadOnlyList<StatusTurnResult> AdvancePlayerStatuses()
    {
        IReadOnlyList<StatusTurnResult> results = Player.StatusEffects.AdvanceTurn(Player);
        foreach (StatusTurnResult result in results) AddLog(result.Text);
        return results;
    }

    private void BeginVictory(bool fled = false)
    {
        _side = 0;
        SettleParty();
        _enemyFled = fled;
        // Hepsi kaçtıysa savaş kazanılmadı: altın ve ganimet yok. Yara almadan kaçan deneyim de vermez.
        _drivenOff = _members.All(m => m.Fled);
        static bool Hurt(Member m) => m.Npc.Health < m.Npc.MaxHealth;
        // Sonradan katılan düşmanın altını yoldaşların payıdır, deneyimi de sayılmaz.
        var prize = _members.Where(m => !m.Extra).ToArray();
        _victoryGold = _drivenOff ? 0 : prize.Sum(m => !m.Fled ? m.Npc.RewardGold : Hurt(m) ? m.Npc.RewardGold / 2 : 0);
        if(_localFight!=null) _victoryGold=_session.Living.BattleGold(_localFight.QuestId,_victoryGold);
        Player.Gold += _victoryGold;
        _victoryExperience = prize.Sum(m => !m.Fled ? m.Npc.RewardExperience : Hurt(m) ? Math.Max(1, m.Npc.RewardExperience / 2) : 0);
        _levelsGained = Player.AddExperience(_victoryExperience);
        _masteryGains = _arts.Practice.Finish(Player, !_drivenOff);
        PracticeFriends(!_drivenOff);
        _session.Companions.MatchLevels();
        if(_localFight!=null)
        {
            _localFight.DrivenOff = _drivenOff;
            // Meydan okuma ancak rakip yenilince kazanılır. Görevdeki düşmanı dağıtmak ise görevin amacıdır.
            _localFight.Resolve(!_drivenOff || !_localFight.QuestId.StartsWith("rival:", StringComparison.Ordinal));
            Host.Autosave();
        }
        else if (_battle is null)
        {
            // Son düşman kaçsa da yenilmiş olanlar arasından tek ganimet zarı atılır.
            var defeated = prize.Where(m => !m.Fled && !m.Npc.IsAlive)
                .OrderByDescending(m => m.Npc.MaxHealth).FirstOrDefault();
            if (defeated != null)
            {
                _loot = LootGenerator.Roll(defeated.Npc, Player.Level, StableLootSeed(defeated.Npc));
                if (_loot is not null) Player.Inventory.Add(_loot);
            }
            _session.News.Battle(_members.Where(m=>!m.Fled && !m.Npc.IsAlive).Select(m=>m.Definition?.Id));
            _session.Living.RecordVictory(_tile.Coordinate,
                prize.Where(m=>!m.Fled && !m.Npc.IsAlive).Select(m=>m.Definition!),
                prize.Where(m=>m.Fled).Select(m=>m.Definition!));
            _session.ClearDanger(_tile.Coordinate);
            Host.Autosave();
        }
        else _battle.Victory(_session);
        Player.StatusEffects.Clear();
        _enemy.StatusEffects.Clear();
        bool kneels = _battle?.EnemyRemainsOnDefeat == true;
        _deathTicks = fled || kneels ? -1 : 0;
        if (!fled)
        {
            PlayBeat(kneels ? CombatBeat.Kneel : CombatBeat.Dissolve, OpenVictory);
            return;
        }
        OpenVictory();
    }

    private void OpenVictory()
    {
        _modal = CombatModal.Victory;
        ModalOpen = true;
        _lootTicks = 0;
        CombatAudio.Play(CombatSound.Victory);
        ConfigureModalButtons();
        _timer.Start();
        UpdateActions();
    }

    private int StableLootSeed(EnemyNpc enemy)
    {
        int name = 17;
        foreach (char c in enemy.Name) name = unchecked(name * 31 + c);
        return unchecked(name + _tile.Coordinate.Q * 397 + _tile.Coordinate.R * 997 + Player.Level * 53);
    }
    private int LastStandCharges() => (Player.Equipment.Get(EquipmentSlot.StoryLayer) as FatebreakerArmor)?.LastStandCharges ?? 0;
    private void LogRoll(string who, AttackRoll roll, int damage)
    {
        _lastRoll = roll.RawValue; string result = !roll.IsHit ? "ISKA" : roll.IsCritical ? "KRİTİK" : "İSABET";
        AddLog($"{who} d20:{roll.RawValue}{roll.Bonus:+#;-#;+0}={roll.Total}");
        AddLog($"AC {roll.TargetArmorClass}: {result}" + (roll.IsHit ? $" −{damage}" : ""));
    }
    private void AddLog(string line) { _log.Add(line); if (_log.Count > 6) _log.RemoveAt(0); }
    private void Tick()
    {
        if (_beat != CombatBeat.None)
        {
            _beatTick++;
            if (_beatTick == SupportImpact)
            {
                var effect = _beatEffect;
                _beatEffect = null;
                effect?.Invoke();
            }
            if (_beat == CombatBeat.Dissolve) _deathTicks = _beatTick;
            if (_beatTick >= 9)
            {
                _timer.Stop();
                _beat = CombatBeat.None;
                Action? done = _afterBeat;
                _afterBeat = null;
                done?.Invoke();
            }
        }
        else if (_rollTicks > 0)
        {
            _rollTicks--;
            if (_rollTicks == 0)
            {
                if (_pendingPlayerFeedback && _lastAttack is not null)
                {
                    if (_lastAttack.Damage is { } damage) StartDamageRoll(damage);
                    else BeginPlayerImpact();
                }
                else if (_enemyStrike is { } strike)
                {
                    if (strike.Roll.Damage is { } damage) StartDamageRoll(damage);
                    else BeginEnemyImpact();
                }
                else { _timer.Stop(); ConfigureModalButtons(); }
            }
        }
        else if (_damageTicks > 0)
        {
            if (--_damageTicks == 0)
            {
                if (_pendingPlayerFeedback) BeginPlayerImpact();
                else if (_enemyStrike.HasValue) BeginEnemyImpact();
            }
        }
        else if (_feedbackTicks > 0)
        {
            _feedbackTicks--;
            _timer.Interval = _feedbackTicks == 0 ? 90 : PoseMilliseconds(FeedbackDuration - _feedbackTicks);
            if (_feedbackTicks == ImpactTick + 2) CombatAudio.Play(CombatSound.Swing);
            if (!_feedbackSoundPlayed && _feedbackTicks <= ImpactTick)
            {
                PlayImpactSound();
                if (_feedbackHit && _feedbackDamage > 0)
                {
                    _flashTimer.Start();
                    Refresh();
                }
            }
            if (_feedbackTicks == 0)
            {
                Action? finished = _afterFeedback;
                _afterFeedback = null;
                _timer.Stop();
                finished?.Invoke();
            }
        }
        else if (_modal == CombatModal.Victory && _lootTicks < 9) _lootTicks++;
        else _timer.Stop();
        Invalidate();
    }

    private (AttackRoll Roll, int Damage, Action Finished)? _enemyStrike;

    private void BeginEnemyImpact()
    {
        var strike = _enemyStrike!.Value;
        _enemyStrike = null;
        BeginFeedback(false, strike.Roll, strike.Damage, strike.Finished);
    }

    private void StartDamageRoll(DamageResult damage)
    {
        _rollingDamage = damage;
        _damageTicks = RollingDamageDie.Duration;
        CombatAudio.Play(CombatSound.Dice);
    }

    private void BeginPlayerImpact()
    {
        _pendingPlayerFeedback = false;
        BeginFeedback(true, _lastAttack!, _lastDamage, ShowPlayerResult);
    }

    private void BeginFeedback(bool fromPlayer, AttackRoll roll, int damage, Action finished)
    {
        if (fromPlayer) { _armorIntercept = false; _strikeInjury = null; }
        _feedbackFromPlayer = fromPlayer;
        _feedbackHit = roll.IsHit;
        _feedbackCritical = roll.IsHit && roll.IsCritical;
        _feedbackBlocked = !fromPlayer && !roll.IsHit && (_defending || Player.DefenseBonus > 0);
        _feedbackDamage = damage;
        _strikePoint = Point.Empty;
        _feedbackSoundPlayed = false;
        _feedbackTicks = FeedbackDuration;
        _afterFeedback = finished;
        _modal = CombatModal.None;
        ModalOpen = false;
        ConfigureModalButtons();
        _timer.Interval = PoseMilliseconds(0);
        _timer.Start();
        UpdateActions();
    }

    private void ShowPlayerResult()
    {
        _modal = CombatModal.Dice;
        _report = PlayerReport();
        ModalOpen = true;
        ConfigureModalButtons();
        UpdateActions();
    }

    private static string DamageFormula(DamageResult damage)
    {
        string raw=$"{damage.DieValue}{(damage.IsCritical ? "×2" : "")}{(damage.Bonus > 0 ? $"+{damage.Bonus}" : "")}";
        return damage.Shielded ? $"({raw})/2" : raw;
    }

    private void PlayImpactSound()
    {
        _feedbackSoundPlayed = true;
        CombatAudio.Play(_feedbackBlocked ? CombatSound.Block
            : !_feedbackHit ? CombatSound.Miss
            : _feedbackCritical ? CombatSound.Critical
            : CombatSound.Hit);
    }
    // Beşinci düğmenin BİTİR yazısı resmin içindedir. Adı değiştiğinde yeni ad simgenin değil o yazının üstüne gelir.
    protected override void DrawButton(Graphics g, PixelButton button)
    {
        string name = button.Text;
        if (button != _actions[4] || name == "") { base.DrawButton(g, button); return; }
        button.Text = "";
        base.DrawButton(g, button);
        button.Text = name;
        var band = new Rectangle(button.Bounds.X + 9, 742, button.Bounds.Width - 18, 21);
        using var cover = new SolidBrush(Color.FromArgb(30, 18, 52));
        g.FillRectangle(cover, band);
        UiTheme.DrawTextCentered(g, name, UiTheme.Small, UiTheme.Text, band);
    }

    private void UpdateActions()
    {
        bool ready = !_timer.Enabled && _enemy.IsAlive && Player.IsAlive && !ModalOpen;
        if (_localFight != null) _actions[4].Text = _enemy.CanEscapeAt(_turn) ? "KAÇ" : "KÖK SARMA";
        _actions[0].Enabled = ready;
        _actions[1].Enabled = ready && Player.PowerPoints > 0;
        _actions[2].Enabled = ready; _actions[3].Enabled = ready;
        _actions[4].Enabled = ready && _enemy.CanEscapeAt(_turn) && (_localFight?.FleeAllowed ?? _battle?.FleeAllowed ?? true);
        UpdatePartyButtons();
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        DrawFrame(g);
        DrawScene(g); DrawPlayerPanel(g); DrawInitiative(g); DrawEnemyPanel(g); DrawLog(g);
    }
    private void DrawFrame(Graphics g)
    {
        if (Images.Get(AssetPath("ui.combat.simple")) is { } frame) PaintCache.DrawFixed(g, frame, new(Point.Empty, frame.Size), CanvasRectangle);
        else UiTheme.DrawMissingBox(g, CanvasRectangle);
    }
    internal static string BackgroundFor(Biome biome) => biome == Biome.Forest
        ? "assets/final-production-v4/scenes/combat-backgrounds/forest-combat-background-pixel-v2.png"
        : $"assets/final-production-v1/scenes/combat-backgrounds/{biome.ToString().ToLowerInvariant()}-combat-background-v1.png";

    // Yatay büyümede savaşçılar ve silahlar kare piksel oranını korur.
    private float ArenaAspect => Math.Max(1f, ClientSize.Width / (float)Math.Max(1,ClientSize.Height));
    private Rectangle StageBounds(Rectangle box)
    {
        box.X += (int)Math.Round((box.X + box.Width / 2 - Scene.Left) * (ArenaAspect - 1));
        return box;
    }
    private Rectangle StageArea => new(Scene.Left, Scene.Top, (int)Math.Round(Scene.Width * ArenaAspect), Scene.Height);

    private void DrawScene(Graphics g)
    {
        string background = ArenaPath(_previewArena ?? _tile.Biome);
        GraphicsState state = g.Save(); g.SetClip(Scene);
        var climate = _previewArena.HasValue || _tile.Biome is Biome.Underground or Biome.Corrupted ? Climate.None : WorldWeather.ClimateOf(_tile.Coordinate);
        if ((climate == Climate.None ? Images.Get(background) : SeasonArt.Scene(Images, background, _session.Weather.Now, climate)) is Image scene)
        { g.InterpolationMode = InterpolationMode.NearestNeighbor; PaintCache.DrawFixed(g, scene, new(Point.Empty,scene.Size), Scene); }
        else UiTheme.DrawMissingBox(g, Scene);
        // Havanın örtüsü savaşçıların arkasında kalır, yağış önlerinden geçer.
        WeatherArt.Back(g, Scene, _air, AirTick);
        bool animating = _feedbackTicks > 0;
        var arenaState = g.Save();
        g.TranslateTransform(Scene.Left,0);
        g.ScaleTransform(1f/ArenaAspect,1f);
        g.TranslateTransform(-Scene.Left,0);
        int elapsed = FeedbackDuration - _feedbackTicks;
        bool falling = VisibleHealth(Player) <= 0 && (_beat != CombatBeat.Judgment || _beatTick >= 4);
        CharacterAnimation pose = falling ? CharacterAnimation.Death
            : _beat == CombatBeat.UseItem ? CharacterAnimation.UseItem
            : _beat == CombatBeat.Heal || (animating && _feedbackFromPlayer && Casting) ? CharacterAnimation.Cast
            : _beat is CombatBeat.Bless or CombatBeat.PlayerGuard ? CharacterAnimation.Defend
            : animating && _feedbackFromPlayer ? CharacterAnimation.Attack
            : _defending || Player.DefenseBonus > 0 ? CharacterAnimation.Defend : CharacterAnimation.Idle;
        bool swinging = animating && _feedbackFromPlayer;
        bool holding = pose == CharacterAnimation.Attack || (pose == CharacterAnimation.Idle && Player.EquippedWeapon is not null);
        GripPose grip = PlayerGripPose(elapsed, swinging);
        var playerWounds = WoundsFor(Player);
        var bodyId = $"{Player.Race.Id}-{Player.Gender.ToString().ToLowerInvariant()}";
        bool evading = !_feedbackFromPlayer && IsDodgePose;
        string frame = holding
            ? CharacterArt.FramePath(Host, Player.Race.Id, Player.Gender, CharacterAnimation.Attack, grip.Direction, grip.Frame)
            : CharacterArt.FramePath(Host, Player.Race.Id, Player.Gender, pose, Direction.East, animating ? elapsed / 3 : _beat != CombatBeat.None ? _beatTick / 2
                : falling && Party ? CharacterArt.FrameCount(Host, Player.Race.Id, Player.Gender, pose, Direction.East) - 1 : 0);
        var playerRect = StageBounds(AllyBounds(_side));
        var enemyRect = StageBounds(SlotBounds(FocusSlot));
        PositionFighters(ref playerRect, ref enemyRect);
        ref Rectangle defender = ref (_feedbackFromPlayer ? ref enemyRect : ref playerRect);
        Point dodge = DodgeOffset(defender);
        defender.Offset(dodge);
        if (evading) frame = DodgeFrame(bodyId, elapsed);
        bool armored = Player.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor;
        Image? playerSprite = null;
        Image? OriginalFrame() => armored ? Images.ArmoredBody(frame, holding && !evading && grip.Direction == Direction.South)
            : Skin(frame);
        if (_side == 0)
        {
            var look = FighterLook.From(Hero, _session.PortraitIndex);
            if (swinging && Shooting) look = look with { Weapon = "light-crossbow", Skill = Hero.Mastery.Rank(WeaponFamilyCatalog.Crossbow) };
            var move = falling ? FighterMove.Down : evading ? FighterMove.Dodge : pose switch
            {
                CharacterAnimation.Cast => FighterMove.Cast,
                CharacterAnimation.UseItem => FighterMove.Drink,
                CharacterAnimation.Defend => FighterMove.Guard,
                CharacterAnimation.Attack => FighterPose.Attack(elapsed, look.Skill),
                _ => FighterMove.Ready
            };
            if (Images.Fighter(look, move, out var handGrip) is { } fighter)
            {
                playerSprite = fighter;
                grip = handGrip;
            }
        }
        playerSprite ??= OriginalFrame();
        if (_side != 0 && evading && playerSprite is Bitmap dodgeBody)
        {
            var bounds = DodgeBounds(dodgeBody);
            grip = new(0, bounds.Left + bounds.Width * 67 / 100, bounds.Top + bounds.Height * 39 / 100);
        }
        // Vuruş yönünde kademeli sendeleme. Silah da aynı el noktasını izler.
        int stagger = animating && !_feedbackFromPlayer && _feedbackHit && _feedbackDamage > 0
            ? (ImpactTick - _feedbackTicks) switch { 0 => 2, 1 => 4, 2 => 3, 3 => 2, 4 => 1, _ => 0 } : 0;
        if ((playerWounds.Stage > 0 || stagger > 0) && !falling && playerSprite is Bitmap action)
        {
            var wounded = Images.InjuredAction(action, playerWounds.Stage, 1, _defending || evading, stagger);
            var hand = wounded.Pose.Map(grip.X,grip.Y);
            grip = grip with { X = Math.Clamp(hand.X,6,249), Y = Math.Clamp(hand.Y,6,249) };
            playerSprite = wounded.Frame;
        }
        // Gölgeler sıçrama sırasında yerde kalır.
        var playerGround = playerRect;
        var enemyGround = enemyRect;
        if (_feedbackFromPlayer) enemyGround.Offset(-dodge.X,-dodge.Y);
        else playerGround.Offset(-dodge.X,-dodge.Y);
        FootShadow(g, playerGround, true);
        if (!_members[FocusSlot].Fled && (_enemy.IsAlive || _deathTicks < 6))
            FootShadow(g, enemyGround, false);
        if (Group)
        {
            UiTheme.Shade(g, StageArea, 45);
            if (Party) DrawFriends(g);
            for (int i = _members.Length - 1; i >= 0; i--)
            {
                if (!_members[i].Present) continue;
                Rectangle area = i == FocusSlot ? enemyRect : StageBounds(SlotBounds(i));
                if (i == _selected)
                {
                    using var ring = new Pen(UiTheme.Gold, 3);
                    using var shadow = new Pen(Color.FromArgb(170, 26, 15, 5), 7);
                    g.DrawEllipse(shadow, area.X + area.Width / 5, area.Bottom - 17, area.Width * 3 / 5, 13);
                    g.DrawEllipse(ring, area.X + area.Width / 5, area.Bottom - 17, area.Width * 3 / 5, 13);
                    int x = area.X + area.Width / 2;
                    g.FillPolygon(Brushes.Black, new Point[] { new(x-10,area.Y-7), new(x+10,area.Y-7), new(x,area.Y+5) });
                    g.FillPolygon(Brushes.Gold, new Point[] { new(x-7,area.Y-6), new(x+7,area.Y-6), new(x,area.Y+2) });
                }
                if (i == FocusSlot) continue;
                var member = _members[i].Npc;
                FootShadow(g, area, false);
                DrawEnemyBody(g, "idle", i, area);
                DrawStatuses(g, member.StatusEffects.Active, new(area.X + area.Width / 2, area.Y + area.Height / 2));
            }
        }
        DrawDodgeTrail(g, defender, dodge);
        UiTheme.DrawPixelatedSprite(g, playerSprite, playerRect, _side == 0 || armored || evading ? 2 : 3, falling ? default : playerWounds);
        var enemyBody = enemyRect;
        if ((!_members[FocusSlot].Fled || _beat == CombatBeat.Retreat) && (_enemy.IsAlive || _deathTicks < 0))
        {
            string enemyPose = (animating && !_feedbackFromPlayer && elapsed is >= 2 and <= 7) || _beat == CombatBeat.Judgment ? "attack" : "idle";
            enemyBody = DrawEnemyBody(g, enemyPose, FocusSlot, enemyRect);
        }
        else if (_deathTicks is >= 0 and < 8 && EnemyImage("idle") is Image fading)
            DrawDissolve(g, fading, _battle is null ? enemyRect : FitBottom(fading, enemyRect), _deathTicks);
        Point target = new(enemyBody.X + enemyBody.Width / 2, enemyBody.Y + enemyBody.Height / 2);
        Point? launchHand = null;
        string? visibleWeapon = swinging && Shooting ? "light-crossbow" : Player.EquippedWeapon?.AssetId;
        _contact = null;
        if (holding && visibleWeapon is null && swinging && playerSprite is Bitmap boxer)
            Punch(g,boxer,playerRect,grip,elapsed);
        if (holding && visibleWeapon is not null)
        {
            Point hand = new(playerRect.X + grip.X, playerRect.Y + grip.Y*playerRect.Height/256);
            launchHand = hand;
            Point aim = target;
            if (swinging) aim.Offset(-dodge.X, -dodge.Y);
            DrawWeapon(g, visibleWeapon, hand, aim, 1,
                swinging ? elapsed : -1, playerSprite as Bitmap, grip);
        }
        if (pose == CharacterAnimation.Cast && playerSprite is Bitmap caster)
        {
            Rectangle bounds = DodgeBounds(caster);
            launchHand = new(playerRect.X + bounds.Right - 8, playerRect.Y + bounds.Top + bounds.Height / 3);
        }
        Point chest = new(playerRect.X + playerRect.Width / 2, playerRect.Y + playerRect.Height * 132 / 256);
        using var effects = g.Transform;
        g.Restore(arenaState);
        WeatherArt.Front(g, Images, Scene, _air, AirTick);
        DrawAirChip(g);
        g.Transform = effects;
        DrawBattleMotion(g, chest, target, enemyBody.Bottom, dodge, launchHand);
        if (animating) DrawImpactFeedback(g, playerRect, enemyRect);
        // Sprite üstlerinde can barı yok; can yalnız HUD ve sıra incelemesindedir.
        g.Restore(state);
    }

    private Rectangle DrawEnemyBody(Graphics g, string pose, int slot, Rectangle area)
    {
        var member = _members[slot];
        var wounds = WoundsFor(member.Npc);
        bool focus = slot == FocusSlot;
        bool evading = focus && _feedbackFromPlayer && IsDodgePose;
        bool guard = member.Npc.ShieldRaised || member.Npc.DefenseBonus > 0 || (focus && _beat == CombatBeat.Guard);
        bool hunter = member.Npc.VisualAssetId == LivingWorld.HunterVisualId || EnemyBodyId(slot) == "snow-white-maw-titan";
        Image? sprite = evading && !hunter ? Images.Get(DodgeFrame(EnemyBodyId(slot), FeedbackDuration-_feedbackTicks), mirror: true)
            : EnemyImage(pose, slot);
        if (wounds.Stage > 0 && sprite is Bitmap action)
            sprite = Images.InjuredAction(action,wounds.Stage,-1,guard || evading).Frame;
        if (_battle is not null && sprite is not null && !evading) area = FitBottom(sprite, area);
        bool vaelor = _battle?.EnemySprite.Contains("/vaelor/", StringComparison.OrdinalIgnoreCase) == true;
        UiTheme.DrawPixelatedSprite(g, sprite, area, vaelor ? 2 : 3, wounds);
        return area;
    }

    private void DrawImpactFeedback(Graphics g, Rectangle playerRect, Rectangle enemyRect)
    {
        if (_feedbackTicks > ImpactTick) return;
        Rectangle target = _feedbackFromPlayer ? enemyRect : playerRect;
        int age = ImpactTick - _feedbackTicks;

        string result = _feedbackBlocked ? "BLOK"
            : !_feedbackHit ? "ISKA"
            : _feedbackCritical ? $"KRİTİK!  -{_feedbackDamage}"
            : $"-{_feedbackDamage} CAN";
        Color color = _feedbackBlocked ? Color.LightSteelBlue
            : !_feedbackHit ? UiTheme.Muted
            : _feedbackCritical ? Color.FromArgb(255, 230, 75) : Color.White;
        int rise = age * 4;
        var badge = new Rectangle(Math.Clamp(target.X + target.Width / 2 - 78, Scene.Left+4, StageArea.Right-160),
            Math.Max(Scene.Top+44, target.Y - 26 - rise),156,32);
        using var backing = new SolidBrush(Color.FromArgb(220, 10, 17, 35));
        g.FillRectangle(backing, badge);
        using var edge = new SolidBrush(_feedbackCritical ? Color.Orange : Color.SteelBlue);
        g.FillRectangle(edge, badge.Left, badge.Bottom-2, badge.Width, 2);
        UiTheme.DrawWrappedFit(g, result, UiTheme.Heading, UiTheme.Small, color, badge);
        // Yeni yara ya da tekniğin bıraktığı etki, hasar yazısının üstünde ayrı bir şeritte çıkar.
        string? note = _feedbackFromPlayer ? StrikeNote : _strikeInjury?.Name;
        if (string.IsNullOrEmpty(note)) return;
        var label = new Rectangle(Math.Clamp(target.X - 10, Scene.X + 6, StageArea.Right - 256), badge.Y - 32, 250, 28);
        using var ink = new SolidBrush(_feedbackFromPlayer ? Color.FromArgb(225, 16, 34, 30) : Color.FromArgb(225, 46, 12, 10));
        g.FillRectangle(ink, label);
        UiTheme.DrawTextCentered(g, note.ToUpper(Turkish), UiTheme.Body, _feedbackFromPlayer ? UiTheme.Success : Color.FromArgb(255, 190, 140), label);
    }
    private void DrawPlayerPanel(Graphics g)
    {
        g.FillRectangle(Brushes.Black,48,20,90,88);
        UiTheme.DrawImageFit(g, Images.Get(PortraitOf(_side)), new(48, 20, 90, 88));
        using var ink = new SolidBrush(StatsInk); g.FillRectangle(ink, 188, 22, 274, 86); g.FillRectangle(ink, 160, 52, 27, 26);
        UiTheme.DrawImageFit(g, Images.Get("assets/final-production-v2/ui/combat-indicators/runtime-128/action-icon-v1.png"), new(161, 53, 24, 24));
        int hp = VisibleHealth(Player);
        UiTheme.DrawText(g, "CAN", UiTheme.Body, UiTheme.Text, 194, 27); UiTheme.DrawBar(g, new(258, 29, 136, 15), hp, Player.MaxHealth, UiTheme.Danger);
        UiTheme.DrawText(g, $"{hp}/{Player.MaxHealth}", UiTheme.Body, UiTheme.Text, 402, 27);
        UiTheme.DrawText(g, "ATAK", UiTheme.Body, UiTheme.Text, 194, 55); UiTheme.DrawTextCentered(g, $"d20{(StrikeHidden ? _beforeStrike!.Value.Hit : HitBonus):+#;-#;+0}  HASAR d{Player.DamageDie}{DamageBonus():+#;-#;''}", UiTheme.Body, UiTheme.Success, new(252, 51, 218, 27));
        UiTheme.DrawText(g, "AC", UiTheme.Body, UiTheme.Text, 194, 83); UiTheme.DrawBar(g, new(258, 85, 136, 15), Player.ArmorClass, 20, Color.FromArgb(170, 170, 170));
        UiTheme.DrawText(g, Player.ArmorClass.ToString(), UiTheme.Body, UiTheme.Text, 402, 83);
        string playerStatuses = StrikeHidden ? _beforeStrike!.Value.Status : PlayerStatus();
        if (playerStatuses.Length > 0)
        {
            using var statusInk = new SolidBrush(Color.FromArgb(220, 18, 14, 20));
            g.FillRectangle(statusInk, 188, 108, 370, 22);
            UiTheme.DrawTextCentered(g, Shorten(playerStatuses, 44), UiTheme.Small, playerStatuses.Contains("YARA") ? UiTheme.Gold : UiTheme.Success, new Rectangle(190, 108, 366, 22));
        }
        using var turnInk = new SolidBrush(Color.FromArgb(20, 14, 10)); g.FillRectangle(turnInk, 579, 38, 24, 22); UiTheme.DrawText(g, _turn.ToString(), UiTheme.Heading, Color.FromArgb(250, 220, 60), 580, 37);
    }
    private void DrawInitiative(Graphics g)
    {
        if (Party) { DrawPartyOrder(g); return; }
        if (Group) { DrawGroupOrder(g); return; }
        Image? player = Images.Get(CharacterArt.PortraitPath(Player.Race.Id, Player.Gender, _session.PortraitIndex));
        Image? enemy = EnemyImage("idle", trim: true);
        using var ink = new SolidBrush(Color.FromArgb(26, 3, 50)); int active = ActiveInitiativeCard();
        for (int i = 0; i < InitiativeCards.Length; i++)
        {
            var card = new Rectangle(InitiativeCards[i], 140, 44, 42); g.FillRectangle(ink, card);
            bool mine = (i % 2 == 0) == _playerFirst; UiTheme.DrawImageFit(g, mine ? player : enemy, card);
            if (i == active || i == _hoveredInitiative) { using var p = new Pen(i == _hoveredInitiative ? Color.White : UiTheme.Gold, 2); g.DrawRectangle(p, card); }
        }
        int inspected = _hoveredInitiative >= 0 ? _hoveredInitiative : active; bool isPlayer = (inspected % 2 == 0) == _playerFirst;
        string name = isPlayer ? Player.Name : _enemy.Name; int hp = VisibleHealth(isPlayer ? Player : _enemy), max = isPlayer ? Player.MaxHealth : _enemy.MaxHealth;
        var area = new Rectangle(210, 184, 260, 18); using var b = new SolidBrush(Color.FromArgb(235, 12, 10, 16)); g.FillRectangle(b, area);
        UiTheme.DrawTextCentered(g, $"{name.ToUpper(Turkish)} · CAN {hp}/{max}", UiTheme.Small, UiTheme.Text, area);
    }
    private int ActiveInitiativeCard() => ((_playerFirst ? 0 : 1) + (_turn - 1) * 2) % InitiativeCards.Length;
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e); Point p = ToLogical(e.Location); int hit = -1;
        for (int i = 0; i < (Group ? _order.Length : InitiativeCards.Length); i++)
            if ((Group ? TurnCard(i) : new Rectangle(InitiativeCards[i], 140, 44, 42)).Contains(p)) { hit = i; break; }
        if (hit != _hoveredInitiative) { _hoveredInitiative = hit; Invalidate(); }
    }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hoveredInitiative = -1; Invalidate(); }
    private void DrawEnemyPanel(Graphics g)
    {
        int slot = Group && Inspected >= 0 ? Inspected : FocusSlot;
        var inspected = _members[slot];
        bool inspectingPlayer = Group && Inspected < 0;
        ICombatant npc = inspectingPlayer ? _party[-Inspected - 1].Body : inspected.Npc;
        using var nameInk = new SolidBrush(Color.FromArgb(44, 4, 64)); g.FillRectangle(nameInk, 640, 144, 138, 42);
        Font font = g.MeasureString(npc.Name.ToUpper(Turkish), UiTheme.Body).Width > 126 ? UiTheme.Small : UiTheme.Body;
        UiTheme.DrawWrappedCentered(g, npc.Name.ToUpper(Turkish), font, UiTheme.Text, new(640, 144, 138, 42));
        using var portraitInk = new SolidBrush(Color.FromArgb(30, 28, 34)); g.FillRectangle(portraitInk, 646, 204, 124, 108);
        Image? portrait = inspectingPlayer
            ? Images.Get(PortraitOf(-Inspected - 1), trim: true)
            : EnemyImage("idle", slot, trim: true);
        UiTheme.DrawImageFit(g, portrait, new(650, 206, 116, 104));
        using var ink = new SolidBrush(LogInk); g.FillRectangle(ink, 662, 340, 118, 36); UiTheme.DrawText(g, "CAN", UiTheme.Small, UiTheme.Text, 666, 340);
        int hp = VisibleHealth(npc);
        UiTheme.DrawBar(g, new(665, 360, 111, 12), hp, npc.MaxHealth, UiTheme.Danger);
        UiTheme.DrawTextCentered(g,$"{hp}/{npc.MaxHealth}",UiTheme.Small,UiTheme.Text,new(704,338,76,21));
        g.FillRectangle(ink, 740, 384, 40, 22); UiTheme.DrawText(g, npc.ArmorClass.ToString(), UiTheme.Body, UiTheme.Text, 752, 385);
        g.FillRectangle(ink, 636, 414, 144, 32); UiTheme.DrawImageFit(g, Images.Get($"{DiceFolder}runtime-256/d{npc.DamageDie}-icon-v1.png"), new(640, 416, 26, 26));
        UiTheme.DrawText(g, $"HASAR d{npc.DamageDie}", UiTheme.Small, UiTheme.Text, 672, 422);
        using var intentInk = new SolidBrush(Color.FromArgb(28, 24, 30)); g.FillRectangle(intentInk, 636, 446, 144, 48);
        string status = StatusText(VisibleEffects(npc));
        if (Group && status.Length == 0 && !inspectingPlayer) status = AimText(slot) is { Length: > 0 } aim ? aim : inspected.Rear ? "ARKA · MENZİL" : "ÖN SAF";
        string intent = ShownIntent(inspected).Name;
        if (intent == "HİKÂYE SALDIRISI") intent = "SALDIRI";
        if (intent == "KAÇMAYA HAZIRLANIYOR" && status.Length > 0) intent = "KAÇACAK"; // Durum satırıyla birlikte tek satır kalır.
        UiTheme.DrawTextCentered(g, inspectingPlayer ? Inspected == -1 ? "OYUNCU" : _party[-Inspected - 1].Rear ? "ARKA SAF" : "ÖN SAF" : intent, UiTheme.Small, UiTheme.Gold,
            new Rectangle(637, 446, 142, status.Length > 0 ? 23 : 46));
        if (status.Length > 0)
            UiTheme.DrawTextCentered(g, Shorten(status, 16), UiTheme.Small, UiTheme.Danger, new Rectangle(637, 469, 142, 23));
    }
    private void DrawLog(Graphics g)
    {
        using var ink = new SolidBrush(LogInk); g.FillRectangle(ink, 636, 494, 142, 154); var die = new Rectangle(686, 495, 42, 42);
        int ticks = _rollTicks;
        int duration = _enemyStrike.HasValue ? 18 : 24;
        if (_damageTicks > 0 && _rollingDamage is { } damage)
        {
            RollingDamageDie.Draw(g, die, damage.Sides, damage.DieValue, _damageTicks);
            UiTheme.DrawTextCentered(g, $"HASAR d{damage.Sides}", UiTheme.Small, UiTheme.Gold, new(638, 535, 138, 24));
            return;
        }
        RollingD20.Draw(g, die, _lastRoll, ticks, duration);
        if (!RollingD20.Landed(ticks) || _pendingPlayerFeedback || _enemyStrike.HasValue || _feedbackTicks > ImpactTick) return;
        int bottom = 648;
        for (int i = _log.Count-1; i >= 0; i--)
        {
            string line = _log[i];
            int height = (int)Math.Ceiling(g.MeasureString(line, UiTheme.Small, 126).Height);
            int top = bottom - height;
            if (top < 536) break;
            Color color = line.Contains("ISKA") ? UiTheme.Muted :
                line.Contains("İSABET") || line.Contains("KRİTİK") ? UiTheme.Success : UiTheme.Text;
            UiTheme.DrawText(g, "›", UiTheme.Small, UiTheme.Gold, 640, top);
            UiTheme.DrawWrapped(g, line, UiTheme.Small, color, new(650, top, 126, height));
            bottom = top - 3;
        }
    }
    protected override void DrawModal(Graphics g)
    {
        if (Reporting) { DrawReport(g); return; }
        UiTheme.Shade(g, CanvasRectangle, 170);
        const string modals = "assets/final-production-v5/ui/modals/runtime-800/";
        if (_modal == CombatModal.Inventory)
            UiTheme.DrawImage(g, Images.Get(modals + "combat-inventory-panel-v1.png"), BagPanel);
        else if (_modal is CombatModal.Dice or CombatModal.FleeDice)
            UiTheme.DrawImage(g, Images.Get(modals + "dice-result-panel-v1.png"), new(150, 100, 500, 570));
        else if (_modal == CombatModal.Techniques)
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, TechniquePanel);
        else
        {
            UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(158, 143, 484, 476));
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(180, 161, 440, 77));
        }
        if (_modal == CombatModal.Attack)
        {
            UiTheme.DrawTextCentered(g, Group ? $"HEDEF · {_enemy.Name}" : "SALDIRI SEÇ", Group ? UiTheme.Heading : UiTheme.Title, UiTheme.Gold, new(200, 175, 400, 50));
            UiTheme.DrawTextCentered(g, !CanReach(WeaponRanged) && Blocker is Member guard ? $"Ön safı aşmalısın · {guard.Npc.Name}" : HitNote(WeaponRanged, Player.Injuries.Hindering(Player.EquippedWeapon)) is { Length: > 0 } note ? $"{note} dahil · {CriticalText}" : $"{CriticalText}: hasar zarı iki kat.",
                UiTheme.Small, CanReach(WeaponRanged) && HitNote(WeaponRanged, Player.Injuries.Hindering(Player.EquippedWeapon)) != "" ? UiTheme.Danger : UiTheme.Text, new(190, 243, 420, 27));
            if (AmbushText is { } opening)
                UiTheme.DrawTextCentered(g, opening, UiTheme.Small, UiTheme.Success, new(190, 270, 420, 27));
            else if (EdgeText is { } edge)
                UiTheme.DrawTextCentered(g, edge, UiTheme.Small, UiTheme.Success, new(190, 270, 420, 27));
            else if (Player.EquippedWeapon is Weapon weapon)
                UiTheme.DrawTextCentered(g, $"{weapon.Technique.Name.ToUpper(Turkish)} · {weapon.Technique.Description}",
                    UiTheme.Small, UiTheme.Gold, new(190, 270, 420, 27));
        }
        else if (_modal == CombatModal.Power)
        {
            ClassPower power = ClassPowerCatalog.For(Player.Class);
            UiTheme.DrawTextCentered(g, "SINIF GÜCÜ", UiTheme.Title, UiTheme.Gold, new(200, 175, 400, 50));
            UiTheme.DrawTextCentered(g, power.Name.ToUpper(Turkish), UiTheme.Heading, UiTheme.Success, new(205, 245, 390, 42));
            string description = !PowerAllowed(power) && Blocker is Member protector
                ? $"Ön safı aşmalısın · {protector.Npc.Name}" : power.Description;
            if (Group && power is AttackClassPower) description = $"Hedef: {_enemy.Name}\n{description}";
            UiTheme.DrawWrappedCentered(g, description, UiTheme.Body, UiTheme.Text, Party && power is HealingClassPower ? new(205, 288, 390, 72) : new(225, 305, 350, 90));
            string detail = power switch
            {
                AttackClassPower a => PowerText(a),
                HealingClassPower h => $"İYİLEŞTİRME d{h.DieSides}+{h.FixedBonus + Math.Max(0, Player.PrimaryModifier)}",
                GuardClassPower guard => $"BİR SALDIRI BOYUNCA AC +{guard.ArmorBonus}",
                _ => ""
            };
            UiTheme.DrawTextCentered(g, detail, UiTheme.Small, UiTheme.Gold, new(205, 410, 390, 34));
            if (Party && power is HealingClassPower) UiTheme.DrawTextCentered(g, "Yere düşeni de ayağa kaldırır.", UiTheme.Small, UiTheme.Success, new(205, 474, 390, 24));
            Injury? strain = power is AttackClassPower { IsRanged: true } ? Player.Injuries.At(BodyPart.Eye)
                : power is AttackClassPower ? Player.Injuries.Hindering(Player.EquippedWeapon) : null;
            string weather = power is AttackClassPower strike ? HitNote(strike.IsRanged, null) : "";
            string hinder = string.Join(" · ", new[] { strain is null ? "" : $"{strain.Name} · {strain.Effect}", weather == "" ? "" : weather + " dahil" }.Where(x => x != ""));
            if (power is AttackClassPower && AmbushText is { } opening)
                UiTheme.DrawTextCentered(g, opening, UiTheme.Small, UiTheme.Success, new(190, hinder == "" ? 386 : 364, 420, 26));
            if (hinder != "") UiTheme.DrawTextCentered(g, hinder, UiTheme.Small, UiTheme.Danger, new(190, 386, 420, 26));
            UiTheme.DrawTextCentered(g, $"GÜÇ {Player.PowerPoints}/{Player.MaxPowerPoints} · BEDEL {power.Cost}",
                UiTheme.Small, Player.PowerPoints >= power.Cost ? UiTheme.Success : UiTheme.Danger, new(205, 450, 390, 30));
        }
        else if (_modal == CombatModal.Dice)
        {
            UiTheme.DrawTextCentered(g, _lastAttackName, UiTheme.Heading, UiTheme.Gold, new(291, 151, 218, 33));
            if (_damageTicks > 0 && _rollingDamage is { } damage)
            {
                RollingDamageDie.Draw(g, new(305, 215, 190, 190), damage.Sides, damage.DieValue, _damageTicks);
                DrawRollRow(g, 0, "İSABET d20", _lastAttack!.RawValue.ToString());
                bool landed = _damageTicks <= RollingDamageDie.LandedTick;
                DrawRollRow(g, 1, $"HASAR d{damage.Sides}", landed ? damage.DieValue.ToString() : "…");
                if (landed)
                    DrawRollRow(g, 2, DamageFormula(damage), damage.Total.ToString());
                return;
            }
            bool reveal = DrawRollingDie(g, _lastAttack?.RawValue);
            if (reveal && _lastAttack is { } roll)
            {
                // Hasar henüz atılmadı. Sayısı kendi zarıyla, tamamı sonuç kartında görünür.
                DrawRollRow(g, 0, "ZAR", roll.RawValue.ToString());
                DrawRollRow(g, 1, $"TOPLAM ({roll.Bonus:+0;-0;+0})", roll.Total.ToString());
                DrawRollRow(g, 2, "HEDEF AC", roll.TargetArmorClass.ToString());
                UiTheme.DrawTextCentered(g, !roll.IsHit ? "ISKA" : roll.IsCritical ? "KRİTİK" : "İSABET", UiTheme.Body,
                    roll.IsHit ? UiTheme.Success : UiTheme.Text, new(287, 531, 226, 36));
            }
            else UiTheme.DrawTextCentered(g, "ZAR ATILIYOR...", UiTheme.Body, UiTheme.Gold, new(288, 532, 224, 37));
        }
        else if (_modal == CombatModal.Inventory)
        {
            DrawBattleBag(g);
        }
        else if (_modal == CombatModal.Escape)
        {
            UiTheme.DrawTextCentered(g, "KAÇIŞ", UiTheme.Title, UiTheme.Gold, new(200, 175, 400, 50));
            UiTheme.DrawTextCentered(g, $"Dayanıklılık {NewsCheck.RequiredRoll(Injuries.FleeDifficulty, FleeBonus)}+", UiTheme.Heading, UiTheme.Gold, new(200, 247, 400, 40));
            string flight = string.Join(" · ", new[] { Hero.Injuries.HinderingFlight is { } slow ? $"{slow.Name} · zar −{slow.Penalty}" : "",
                _air.Flee == 0 ? "" : $"{_air.Name} · zar {(_air.Flee > 0 ? "+" : "−")}{Math.Abs(_air.Flee)}" }.Where(x => x != ""));
            if (flight != "") UiTheme.DrawTextCentered(g, flight, UiTheme.Small, Player.Injuries.HinderingFlight is null && _air.Flee > 0 ? UiTheme.Success : UiTheme.Danger, new(200, 284, 400, 26));
            UiTheme.DrawWrapped(g, "Başarıda 1 can kaybedersin. Başarısızlıkta d4 can kaybedersin ve düşman bir kez saldırır.\nAyakta kalırsan iki durumda da uzaklaşırsın.", UiTheme.Body, UiTheme.Text, new(220, 318, 360, 145));
        }
        else if (_modal == CombatModal.FleeDice)
        {
            UiTheme.DrawTextCentered(g, "KAÇIŞ KONTROLÜ", UiTheme.Heading, UiTheme.Gold, new(291, 151, 218, 33));
            bool reveal = DrawRollingDie(g, _fleeRoll?.RawValue);
            if (reveal && _fleeRoll is not null)
            {
                DrawRollRow(g, 0, "ZAR", _fleeRoll.RawValue.ToString());
                DrawRollRow(g, 1, $"TOPLAM ({_fleeRoll.Bonus:+0;-0;+0})", _fleeRoll.Total.ToString());
                DrawRollRow(g, 2, "ZORLUK", Injuries.FleeDifficulty.ToString());
                UiTheme.DrawTextCentered(g, FleeSucceeds ? "BAŞARILI" : "BAŞARISIZ", UiTheme.Body, FleeSucceeds ? UiTheme.Success : UiTheme.Text, new(287, 531, 226, 36));
            }
            else UiTheme.DrawTextCentered(g, "ZAR ATILIYOR...", UiTheme.Body, UiTheme.Gold, new(288, 532, 224, 37));
        }
        else if (_modal == CombatModal.Victory)
        {
            bool kneels = _battle?.EnemyRemainsOnDefeat == true;
            UiTheme.DrawTextCentered(g, kneels ? "DİZ ÇÖKTÜ" : _drivenOff ? "DÜŞMAN ÇEKİLDİ" : "ZAFER", UiTheme.Title, UiTheme.Gold, new(200, 175, 400, 50));
            string reward = _enemyFled
                ? $"{_enemy.Name} kaçtı · +{_victoryGold} ALTIN · +{_victoryExperience} XP"
                : $"{_enemy.Name} yenildi · +{_victoryGold} ALTIN · +{_victoryExperience} XP";
            if (Group) reward = $"Çatışma bitti · +{_victoryGold} ALTIN · +{_victoryExperience} XP";
            if (kneels)
                UiTheme.DrawWrappedCentered(g, $"{_enemy.Name} sıfır cana indi ama ölmedi. Kaderine sen karar vereceksin.",
                    UiTheme.Body, UiTheme.Success, new(215, 300, 370, 120));
            else if (_loot is not null)
            {
                var iconArea = new Rectangle(350, 250, 100, 100);
                DrawLootGlow(g, iconArea, InventoryScreen.RarityColor(_loot.Rarity));
                iconArea.Offset(0, LootOffset[Math.Min(_lootTicks, LootOffset.Length - 1)]);
                UiTheme.DrawImageFit(g, Images.Get(InventoryScreen.ItemIcon(_loot)), Rectangle.Inflate(iconArea, -6, -6));
                using var rarityPen = new Pen(InventoryScreen.RarityColor(_loot.Rarity), 4);
                g.DrawRectangle(rarityPen, iconArea);
                UiTheme.DrawWrappedFit(g, $"{LootGenerator.RarityLabel(_loot.Rarity)} · {_loot.Name}", UiTheme.Body, UiTheme.Small,
                    InventoryScreen.RarityColor(_loot.Rarity), new Rectangle(230, 358, 340, 52));
                UiTheme.DrawTextCentered(g, reward, UiTheme.Small, UiTheme.Success, new Rectangle(185, 411, 430, 42));
            }
            else UiTheme.DrawWrappedCentered(g, reward, UiTheme.Body, UiTheme.Success, new(215, 300, 370, 120));
            DrawVictoryNotes(g);
        }
        else if (_modal == CombatModal.Techniques) DrawTechniques(g);
        else if (_modal == CombatModal.Risk) DrawRisk(g);
        else if (_modal == CombatModal.FateStrike)
        {
            // Kaçış paneli: kırmızı başlık, sol üst büyük kutuda Vaelor, ortada açıklama, altta can.
            UiTheme.DrawTextCentered(g, "KADERİN HÜKMÜ", UiTheme.Title, UiTheme.Gold, new(225, 178, 350, 44));
            UiTheme.DrawImageFit(g, EnemyImage("attack"), new(254, 243, 82, 84));
            UiTheme.DrawWrappedCentered(g, "AC, zırh ve savunma yok sayıldı.", UiTheme.Small, UiTheme.Text, new(352, 252, 214, 70));
            UiTheme.DrawWrappedCentered(g, "Vaelor'un darbesi bedenine değil yazgına indi. Bu bir zar değil, kaderin hükmü.",
                UiTheme.Body, UiTheme.Text, new(226, 356, 348, 92));
            UiTheme.DrawTextCentered(g, $"CAN {Player.Health}/{Player.MaxHealth}", UiTheme.Heading, UiTheme.Danger, new(236, 472, 328, 40));
        }
    }

    // Yalnız --screenshots QA akışı kullanır: ilk Vaelor savaşında oyuncu eylemi sonrası kader darbesi.
    internal void ShowFateStrikeForQa()
    {
        if (_battle?.FateStrikeEventId is null) return;
        EnemyTurn(() => { });
        if (_beat == CombatBeat.Judgment) { _beat = CombatBeat.None; _afterBeat = null; _timer.Stop(); OpenFateStrike(); }
    }
    private string PlayerStatus()
    {
        string wounds = string.Join(", ", Player.Injuries.All.Select(x => (x.Open ? "DERİN " : "") + x.Region.ToUpper(Turkish)));
        return string.Join(" · ", new[] { wounds.Length > 0 ? "YARA: " + wounds : "", StatusText(Player.StatusEffects.Active) }.Where(x => x.Length > 0));
    }
    private static string StatusText(IEnumerable<StatusEffect> effects) => string.Join(" · ",
        effects.Select(x => $"{x.Name.ToUpper(Turkish)} {x.RemainingTurns}"));
    private static string Shorten(string text, int length) => text.Length <= length ? text : text[..Math.Max(1, length - 1)] + "…";
    protected override void Dispose(bool disposing)
    {
        if (disposing) { _flashTimer.Dispose(); _visualTimer.Dispose(); _timer.Dispose(); }
        base.Dispose(disposing);
    }
}
