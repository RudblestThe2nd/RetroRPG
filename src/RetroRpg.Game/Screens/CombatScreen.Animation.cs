using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

internal sealed partial class CombatScreen
{
    private enum CombatBeat { None, Guard, PlayerGuard, UseItem, Retreat, Heal, Bless, EnemyStun, PlayerStun, Aim, Judgment, Unveil, Kneel, Dissolve }
    private const int SupportImpact = 4;
    private Action? _beatEffect;
    private string _supportResult = "";
    private readonly System.Windows.Forms.Timer _visualTimer = new() { Interval = 120 };
    private readonly System.Windows.Forms.Timer _flashTimer = new() { Interval = 55 };
    private CombatBeat _beat;
    private Action? _afterBeat;
    private int _beatTick, _visualFrame, _lootTicks = 9;
    private bool _armorIntercept, _castAttack;
    private static readonly int[] LootOffset = [-42, -39, -32, -21, -7, 0, -6, -3, 0];
    private static readonly int[] ReachPercent = [0, -3, -6, 9, 57, 100, 102, 93, 73, 41, 12, 0];
    private static readonly int[] HammerArc = [-38, -57, -84, -106, -55, 12, 44, 52, 33, 6, -21, -38];

    private void PlayBeat(CombatBeat beat, Action done, Action? effect = null)
    {
        _beat = beat;
        _beatTick = 0;
        _afterBeat = done;
        _beatEffect = effect;
        _supportResult = "";
        _modal = CombatModal.None;
        ModalOpen = false;
        ConfigureModalButtons();
        _timer.Start();
        UpdateActions();
    }

    private void OpenFateStrike()
    {
        _modal = CombatModal.FateStrike;
        ModalOpen = true;
        ConfigureModalButtons();
        UpdateActions();
    }

    // Saldırıların gerçek çizim ve Tick yolunu sabit bir isabetle kare kare denetler.
    internal void CaptureWeaponMotion(Action<string> capture)
    {
        _visualTimer.Stop();
        _beat = CombatBeat.None;
        _rollTicks = 0;
        foreach (var biome in Enum.GetValues<Core.Common.Biome>())
        {
            _previewArena = biome;
            capture($"arena-{biome}");
        }
        _previewArena = null;
        string[] weapons = ["unarmed", "dagger", "rapier", "mace", "warhammer", "greatsword", "light-crossbow"];
        Core.Common.Biome[] stages = [Core.Common.Biome.Plains,Core.Common.Biome.Swamp,Core.Common.Biome.Tropical,
            Core.Common.Biome.Underground,Core.Common.Biome.Volcanic,Core.Common.Biome.Forest,Core.Common.Biome.Snow];
        foreach (string id in weapons)
        {
            _previewArena = stages[Array.IndexOf(weapons,id)];
            if (id != "unarmed")
            {
                var weapon = new Weapon(id, id, 0, 1, 6);
                Player.Equipment.Equip(weapon, weapon.Slot);
            }
            int completions = 0;
            BeginFeedback(true, new AttackRoll(14, 0, 10), 5, () => completions++);
            _timer.Stop();
            for (int i = 0; i < FeedbackDuration; i++)
            {
                capture($"{id}-{i:00}");
                Tick();
            }
            if (completions != 1 || !_feedbackSoundPlayed || _timer.Interval != 90 || !StageArea.Contains(_strikePoint))
                throw new InvalidOperationException($"{id} saldırı animasyonunu tamamlamadı.");
        }
        _previewArena = null;
    }

    private string WeaponId => _feedbackFromPlayer ? Player.EquippedWeapon?.AssetId ?? "" : _enemy.Weapon?.AssetId ?? "";

    internal void CheckWounds(Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        SelectTarget(0);
        Player.Heal(Player.MaxHealth);
        var sword = new Weapon("greatsword", "Büyük Kılıç", 0, 4, 12);
        Player.Equipment.Equip(sword, sword.Slot);
        capture("00-saglikli");
        ICombatant front = _enemy, rear = _members[^1].Npc;
        void Check(ICombatant actor, int stage, int flash = 0)
        {
            if (WoundsFor(actor) != new BattleWounds(stage, flash))
                throw new InvalidOperationException($"{actor.Name}: yara veya darbe karesi hatalı.");
        }
        void Strike(bool outgoing, int remaining, int oldStage, int nextStage, string name)
        {
            ICombatant target = outgoing ? front : Player;
            int damage = target.Health - remaining;
            target.ReceiveDamage(damage);
            BeginFeedback(outgoing, new AttackRoll(19, 5, 10), damage, () => { });
            _timer.Stop();
            Check(target, oldStage);
            while (_feedbackTicks > ImpactTick) Tick();
            Check(target, nextStage, 3);
            capture(name + "-darbe");
            if (name == "03-agir")
                while (_feedbackTicks > 1)
                {
                    Tick();
                    capture($"03-tepki-{ImpactTick-_feedbackTicks:00}");
                }
            while (_feedbackTicks > 0) Tick();
            Check(target, nextStage);
            Check(rear, 0);
            capture(name + "-sonra");
        }
        Strike(true, front.MaxHealth * 3 / 4, 0, 1, "01-hafif");
        Strike(true, front.MaxHealth / 2, 1, 2, "02-orta");
        Strike(false, Player.MaxHealth * 3 / 4, 0, 1, "02b-oyuncu-hafif");
        Strike(false, Player.MaxHealth / 2, 1, 2, "02c-oyuncu-orta");
        Strike(false, Player.MaxHealth / 4, 2, 3, "03-agir");
        SelectTarget(_members.Length - 1);
        Check(front, 2);
        Check(rear, 0);
        BeginFeedback(false, new AttackRoll(1, 0, 10), 0, () => { });
        _timer.Stop();
        while (_feedbackTicks > ImpactTick) Tick();
        Check(Player, 3);
        while (_feedbackTicks > 0) Tick();
        Player.Heal(Player.MaxHealth);
        Check(Player, 0);
        capture("04-iyilesme");
        var form = Host;
        void Wide(string name)
        {
            foreach (var size in new Size[] { new(1280, 960), new(1600, 900) })
            {
                form.ClientSize = size;
                form.PerformLayout();
                var screen = (GameScreen)form.CurrentScreen!;
                if (screen.ClientSize != size) throw new InvalidOperationException($"Pencere {screen.ClientSize}");
                capture($"{name}-{size.Width}");
                screen.CheckViewportForQa();
            }
        }
        Wide("05-savas");
        form.ShowInventory();
        Wide("06-envanter");
        form.ShowMap();
        Wide("07-harita");
        form.ShowMainMenu();
        Wide("08-menu");
    }
    private bool Casting => _feedbackFromPlayer ? _rangedPower && _impactArt != "projectile" : _castAttack;
    private bool Shooting => !Casting && (WeaponId == "light-crossbow" || (_feedbackFromPlayer && _rangedPower));

    private void ReportSupport(string name, string result, CombatSound sound)
    {
        _supportName = name;
        _supportResult = result;
        AddLog($"{name.ToUpper(Turkish)}: {result}");
        CombatAudio.Play(sound);
    }

    internal void CheckSupportActions(string subclass, Action<string> capture)
    {
        _visualTimer.Stop();
        void Frames(string prefix,int count)
        {
            for (int i=0;i<count;i++)
            {
                _timer.Stop(); // Capture pumps Windows messages. Advance only through Tick.
                capture($"{prefix}-{i:00}");
                Tick();
            }
        }
        void Settle()
        {
            for (int i=0;i<400 && StepForQa();i++) { }
        }
        Player.ReceiveDamage(4);
        int hp = Player.Health, turn = _turn;
        if (subclass == "champion")
        {
            foreach (var old in Player.Inventory.Items.OfType<Consumable>().ToArray()) Player.Inventory.Remove(old);
            OpenBattleBag();
            if (_modalActions[6].Enabled) throw new InvalidOperationException("Boş çanta kullanıma açık.");
            CloseModal();
            for (int i=0;i<16;i++) Player.Inventory.Add(new Consumable("Yol Azığı",4,.4,3));
            var antidote = new Consumable("Panzehir",8,.2,2,curesStatusId:"poison");
            Player.Inventory.Add(antidote);
            Player.StatusEffects.Add(new PoisonEffect());
            _actions[2].OnClick();
            _bagSlots[1].OnClick();
            if (SelectedSupply != _supplies[1] || !Player.StatusEffects.Has<PoisonEffect>() || _turn != turn)
                throw new InvalidOperationException("Çanta yuvası seçimi turu veya eşyayı etkiledi.");
            _nextBagPage.OnClick();
            if (SelectedSupply != antidote || !_bagSlots[0].Visible || _bagSlots[1].Visible) throw new InvalidOperationException("Yanlış çanta sayfası.");
            capture("canta");
            _modalActions[7].OnClick();
            if (_turn != turn || !Player.Inventory.Items.Contains(antidote)) throw new InvalidOperationException("Vazgeç eşyayı tüketti.");
            OpenBattleBag();
            _nextBagPage.OnClick();
            _modalActions[6].OnClick();
            Frames("esya",SupportImpact);
            if (Player.Health!=hp+2 || Player.StatusEffects.Has<PoisonEffect>() || Player.Inventory.Items.Contains(antidote) ||
                Player.Inventory.Items.OfType<Consumable>().Count()!=16) throw new InvalidOperationException("Panzehir yanlış uygulandı.");
            Frames("iyilesme",5);
            Settle();
            if (_turn!=turn+1) throw new InvalidOperationException("Eşya bir tur sürmeli.");
            Defend();
            Frames("savunma",6);
            if (Player.DefenseBonus!=2) throw new InvalidOperationException("Savunma etkinleşmedi.");
            Settle();
            if (Player.DefenseBonus!=0 || _turn!=turn+2) throw new InvalidOperationException("Savunma süresi yanlış.");
            return;
        }
        int points=Player.PowerPoints;
        _actions[1].OnClick();
        _modalActions[13].OnClick();
        if (Player.PowerPoints!=points-1) throw new InvalidOperationException("Güç bedeli yanlış.");
        if (subclass is "evocation" or "hunter")
        {
            for (int i=0;i<50 && _feedbackTicks==0;i++) Tick();
            if (_feedbackTicks==0 || Casting!=(subclass=="evocation") || Shooting!=(subclass=="hunter"))
                throw new InvalidOperationException("Atış ve büyü ayrımı yanlış.");
            Frames(subclass,FeedbackDuration);
            return;
        }
        if (Player.Health!=hp || Player.DefenseBonus!=0) throw new InvalidOperationException("Destek etkisi erken uygulandı.");
        Frames(subclass,6);
        if (subclass=="life-cleric" && Player.Health<=hp || subclass=="totem-warrior" && Player.DefenseBonus!=4)
            throw new InvalidOperationException("Destek etkisi uygulanmadı.");
        Settle();
        if (Player.DefenseBonus!=0 || _turn!=turn+1) throw new InvalidOperationException("Destek sırası tamamlanmadı.");
    }

    private int VisibleHealth(ICombatant actor)
    {
        // Zar sonucu önceden hesaplanır, yara ve düşme vuruşun temas karesinde görünür.
        if (_pendingPlayerFeedback && actor == _enemy) return actor.Health + _lastDamage;
        if (_enemyStrike is { } strike && actor == Player) return actor.Health + strike.Damage;
        if (_feedbackTicks > ImpactTick && actor == (_feedbackFromPlayer ? (ICombatant)_enemy : Player))
            return Math.Min(actor.MaxHealth,actor.Health + _feedbackDamage);
        return actor.Health;
    }

    private BattleWounds WoundsFor(ICombatant actor)
    {
        bool struck = _feedbackHit && _feedbackDamage > 0 && actor == (_feedbackFromPlayer ? (ICombatant)_enemy : Player);
        int flash = struck && _flashTimer.Enabled && _feedbackTicks == ImpactTick ? 3 : 0;
        return BattleWounds.FromHealth(VisibleHealth(actor), actor.MaxHealth, flash);
    }


    // Soldan ve sağdan gelen saldırılar aynı kaçış yayını ters yönde kullanır.
    // Hazırlık, sıçrama, iniş ve başlangıç konumuna dönüş: her adım bir savaş karesi.
    private static readonly Point[] DodgeSteps =
    [
        new(0,0), new(0,0), new(-3,3), new(3,-4), new(19,-23), new(31,-40),
        new(34,-43), new(29,-35), new(19,-20), new(9,-8), new(3,1), new(0,0)
    ];

    internal void CheckDodge(Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        if (Group) SelectTarget(_members.Length - 1);
        var target = new Rectangle(0, 0, 256, 256);
        foreach (bool fromPlayer in new[] { true, false })
        {
            ICombatant defender = fromPlayer ? _enemy : Player;
            if (Group) defender.ReceiveDamage(Math.Max(0, defender.Health - defender.MaxHealth / 2));
            int hp = defender.Health;
            int completed = 0;
            BeginFeedback(fromPlayer, new AttackRoll(1, 0, 10), 0, () => completed++);
            _timer.Stop();
            for (int frame = 0; frame < FeedbackDuration; frame++)
            {
                Point offset = DodgeOffset(target);
                if (frame == FeedbackDuration - ImpactTick && (offset.Y >= 0 || (fromPlayer ? offset.X <= 0 : offset.X >= 0)))
                    throw new InvalidOperationException("Iskada hedef saldırı hattından çıkmadı.");
                if ((frame == 0 || frame == FeedbackDuration - 1) && offset != Point.Empty)
                    throw new InvalidOperationException("Kaçınma başlangıç noktasına dönmedi.");
                capture($"{(Group ? "grup" : "tek")}-{(fromPlayer ? "dusman" : "oyuncu")}-{frame:00}");
                Tick();
            }
            if (completed != 1 || defender.Health != hp) throw new InvalidOperationException("Iska çözümlemesi hatalı.");
        }
        _defending = true;
        BeginFeedback(false, new AttackRoll(1, 0, 10), 0, () => { });
        _timer.Stop();
        while (_feedbackTicks > 0)
        {
            if (DodgeOffset(target) != Point.Empty) throw new InvalidOperationException("Blokta kaçınma oynadı.");
            Tick();
        }
        _defending = false;
    }

    internal void CheckBattleArt(Action<string> capture)
    {
        _visualTimer.Stop();
        var sword = new Weapon("greatsword","Büyük Kılıç",0,4,12);
        Player.Equipment.Equip(sword,sword.Slot);
        Player.ReceiveDamage(Player.Health - Math.Max(1,Player.MaxHealth/4));
        capture("01-yarali");
        var armor = new FatebreakerArmor();
        Player.Equipment.Equip(armor,armor.Slot);
        capture("02-kaderbozan");
        _defending = true;
        capture("03-savunma");
        _defending = false;
        BeginFeedback(false,new AttackRoll(1,0,10),0,() => {});
        _timer.Stop();
        for (int i=0;i<FeedbackDuration;i++) { capture($"kacinma-{i:00}"); Tick(); }
        OpenModal(CombatModal.Attack);
        ChooseAttack("GÜÇLÜ VURUŞ",-2,14,1);
        _timer.Stop();
        if (_lastAttack?.Damage is not { IsCritical:true, Sides:14, DieValue:4 })
            throw new InvalidOperationException("Kritik hasar atışı değişti.");
        for (int i=0;i<24;i++) { capture($"isabet-{i:00}"); Tick(); }
        if (_damageTicks != RollingDamageDie.Duration || !_pendingPlayerFeedback) throw new InvalidOperationException("Hasar zarı başlamadı.");
        for (int i=0;i<RollingDamageDie.Duration;i++) { capture($"hasar-{i:00}"); Tick(); }
        _timer.Stop();
        for (int i=0;i<FeedbackDuration;i++) { capture($"vurus-{i:00}"); Tick(); }
        if (_modal!=CombatModal.Dice || _feedbackTicks!=0 || _pendingPlayerFeedback) throw new InvalidOperationException("Saldırı tamamlanmadı.");
        capture("04-sonuc");
    }

    private Point DodgeOffset(Rectangle area)
    {
        if (_feedbackTicks <= 0 || _feedbackHit || _feedbackBlocked) return Point.Empty;
        Point step = DodgeSteps[FeedbackDuration - _feedbackTicks];
        int direction = _feedbackFromPlayer ? 1 : -1;
        float travel=1, lift=1;
        if (_feedbackFromPlayer)
        {
            string id = EnemyBodyId(FocusSlot);
            if (id.Contains("golem") || id.Contains("colossus") || id.Contains("titan")) { travel=.43f; lift=.19f; }
            else if (id.Contains("serpent") || id.Contains("leech")) { travel=1.12f; lift=.38f; }
            else if (id.Contains("hawk") || id.Contains("bat") || id.Contains("eagle")) lift=1.32f;
        }
        return new((int)(direction * step.X * area.Width / 256f * travel), (int)(step.Y * area.Height / 256f * lift));
    }

    private bool IsDodgePose => !_feedbackHit && !_feedbackBlocked && _feedbackTicks is >= 3 and <= 10;

    private string EnemyBodyId(int slot) => _battle is null
        ? $"{_members[slot].Definition!.Biome.ToString().ToLowerInvariant()}-{_members[slot].Definition!.Id}"
        : Path.GetFileNameWithoutExtension(_battle.EnemySprite).Replace("-idle-v1", "");

    private static string DodgeFrame(string id,int age)
    {
        bool brace = (id is "forest-wolf" or "underground-stone-golem") && (age <= 3 || age >= 8);
        return $"characters/combat-poses-v1/{id}-{(brace ? "brace" : "dodge")}.png";
    }

    private readonly Dictionary<Bitmap, Rectangle> _dodgeBounds = [];
    private Rectangle DodgeBounds(Bitmap body)
    {
        if (!_dodgeBounds.TryGetValue(body,out var bounds)) _dodgeBounds[body] = bounds = CombatOutfit.Silhouette(body);
        return bounds;
    }

    private static void DrawDodgeTrail(Graphics g, Rectangle defender, Point offset)
    {
        if (offset.Y >= -4) return;
        int direction = Math.Sign(offset.X);
        int x = defender.X + defender.Width / 2 - direction * defender.Width / 7;
        int y = defender.Y + defender.Height * 3 / 5;
        using var streak = new Pen(Color.FromArgb(175, 226, 212, 179), 2);
        for (int i = 0; i < 3; i++)
        {
            int startY = y + i * 7;
            g.DrawLine(streak, x - offset.X / 2 - direction * i * 3, startY - offset.Y / 2, x, startY);
        }
    }

    private void PositionFighters(ref Rectangle player, ref Rectangle enemy)
    {
        if (_beat == CombatBeat.Retreat) enemy.Offset(_beatTick * _beatTick * 3, -(_beatTick % 3) * 3);
        if (_beat == CombatBeat.Guard || _enemy.DefenseBonus > 0)
            enemy = new Rectangle(enemy.X, enemy.Y + 14, enemy.Width, enemy.Height - 14);
        if (_beat == CombatBeat.Kneel || (_modal == CombatModal.Victory && _battle?.EnemyRemainsOnDefeat == true))
        {
            int drop = _beat == CombatBeat.Kneel ? _beatTick * 6 : 48;
            enemy = new Rectangle(enemy.X, enemy.Y + drop, enemy.Width, enemy.Height - drop);
        }
        if (_feedbackTicks <= 0) return;
        int age = FeedbackDuration - _feedbackTicks;
        int dx = enemy.X + enemy.Width / 2 - (player.X + player.Width / 2);
        int dy = enemy.Y + enemy.Height / 2 - (player.Y + player.Height / 2);
        var strike = _side == 0
            ? FighterPose.For(FighterLook.From(Hero, _session.PortraitIndex), FighterMove.Strike).Grip
            : WeaponGrip.ForBody(Player.Race.Id,Player.Gender).Strike;
        int reach = Math.Max(75,BladeLength(WeaponId)+52);
        bool melee = !Casting && !Shooting;
        if (melee && _feedbackFromPlayer)
        {
            // Alçak, geniş düşmanlarda çene hizasına yaklaş, gövde merkezine kadar yürüme.
            int span = 0;
            if (EnemyImage("idle") is Bitmap foe)
            {
                var bounds = DodgeBounds(foe);
                span = bounds.Width * enemy.Width / foe.Width;
            }
            int hand = strike.X-128;
            int edge = Math.Clamp(span/4,18,57);
            reach = hand + edge + BladeLength(WeaponId) - 6;
            if (WeaponId == "") reach += 36;
        }
        if (melee && !_feedbackFromPlayer) reach = Math.Max(reach, enemy.Width * 39 / 100 + 26);
        int percent = ReachPercent[age];
        int travel = (melee ? Math.Max(0, dx - reach) : 8) * percent / 100;
        int climb = melee ? dy * percent / 100 : 0;
        if (_feedbackFromPlayer && melee)
        {
            int lowering = Math.Clamp(132 - strike.Y,0,45);
            int bend = Math.Max(0,lowering - BladeLength(WeaponId)/3) * Math.Max(0,percent)/100;
            player.Y += bend;
            player.Height -= bend;
        }
        int step = melee ? age switch { 2 => 4, 3 => -3, 4 => -8, 5 => 1, 8 => -4, 9 => -6, _ => 0 } : 0;
        ref Rectangle attacker = ref (_feedbackFromPlayer ? ref player : ref enemy);
        ref Rectangle defender = ref (_feedbackFromPlayer ? ref enemy : ref player);
        int side = _feedbackFromPlayer ? 1 : -1;
        attacker.Offset(side * travel, side * climb + step);
        if (_feedbackTicks > ImpactTick || !(_feedbackBlocked || (_feedbackHit && _feedbackDamage > 0))) return;
        // Savunan önce teması alır, sonraki karede geriye savrulur.
        int recoil = age switch { 5 => 1, 6 => 16, 7 => 22, 8 => 15, 9 => 8, 10 => 3, _ => 0 };
        if (_feedbackCritical) recoil = recoil * 3 / 2;
        if (_feedbackBlocked) recoil /= 3;
        int dip = age switch { 5 => 5, 6 => 12, 7 => 8, 8 => 3, _ => 0 };
        defender.Offset(side * recoil, dip);
        defender.Height -= dip;
    }

    private GripPose PlayerGripPose(int age, bool attacking)
    {
        var poses = WeaponGrip.ForBody(Player.Race.Id, Player.Gender);
        if (!attacking || age <= 1 || age >= 10) return poses.Ready;
        if (Shooting) return poses.Strike;
        if (age == 2 && WeaponId is "dagger" or "rapier") return poses.Ready;
        return age is 2 or 3 or 9 ? poses.Raised : poses.Strike;
    }

    private static void DrawDissolve(Graphics g, Image sprite, Rectangle area, int age)
    {
        // Aşağıdan yukarıya küle dönüşür. Canavarın kendi silueti korunur.
        var state = g.Save();
        int remaining = 8 - age;
        int top = area.Top + age * age;
        int bottom = top + area.Height * remaining / 8;
        g.SetClip(new Rectangle(area.Left, top, area.Width, bottom-top), System.Drawing.Drawing2D.CombineMode.Intersect);
        UiTheme.DrawPixelatedSprite(g, sprite, new(area.X,top,area.Width,area.Height),3);
        g.Restore(state);
        if (age == 0) return;
        for (int i=0; i<24; i++)
        {
            int x = area.X + area.Width / 5 + (i*37 % (area.Width*3/5)) + age * (i%5-2);
            int y = bottom - (i*13 + age*6)%46;
            g.FillRectangle(i%3==0 ? Brushes.Goldenrod : Brushes.DarkSlateBlue,x,y,4,4);
        }
    }

    private void DrawBattleMotion(Graphics g, Point p, Point e, int enemyBottom, Point dodge, Point? playerHand)
    {
        DrawStatuses(g, VisibleEffects(Player), p);
        DrawStatuses(g, VisibleEffects(_enemy), e);
        int phase = _visualFrame;
        if (_beat == CombatBeat.Guard || _enemy.DefenseBonus > 0) Shield(g, e, Color.SteelBlue, phase);
        if (_beat == CombatBeat.PlayerStun || _beat == CombatBeat.EnemyStun)
            Stars(g, _beat == CombatBeat.PlayerStun ? p : e, phase);
        if (_beat == CombatBeat.UseItem && _beatTick <= SupportImpact && _usedItemIcon is not null)
            UiTheme.DrawImageFit(g, Images.Get(_usedItemIcon), new(p.X+8, p.Y-12-5*_beatTick,32,32));
        if ((_beat is CombatBeat.Heal || _beat is CombatBeat.UseItem && !_swapping) && _beatTick >= SupportImpact)
        {
            int frame = Math.Min(3,_beatTick-SupportImpact);
            UiTheme.DrawImageFit(g,Images.Get($"assets/final-production-v1/effects/frames/healing/healing-{frame:00}-v1.png"),
                new(p.X-51,p.Y-66,102,102));
        }
        if ((_beat is CombatBeat.PlayerGuard or CombatBeat.Bless) || (Player.DefenseBonus > 0 && !(Party && VisibleHealth(Player) <= 0) && !(_feedbackTicks > 0 && _feedbackFromPlayer)))
            Shield(g,new(p.X+26,p.Y),_beat == CombatBeat.Bless ? Color.Gold : _arts.CounterReady ? Color.Orange : Color.LightSteelBlue,phase);
        if (_beat == CombatBeat.Aim || (_feedbackTicks == 0 && _arts.Aimed(_enemy))) Crosshair(g, e, phase);
        if (_beat != CombatBeat.None && _supportResult.Length > 0)
        {
            // Yazı saçın ve çalıların üstünde kaybolmasın diye başın üstünde koyu şeritte çıkar.
            var strip = new Rectangle(Math.Max(Scene.X + 6, p.X - 125), p.Y - 158 - (_beatTick - SupportImpact) * 3, 250, 28);
            using var ink = new SolidBrush(Color.FromArgb(225, 16, 34, 30));
            g.FillRectangle(ink, strip);
            UiTheme.DrawTextCentered(g, _supportResult, UiTheme.Body, UiTheme.Success, strip);
        }
        if (_beat == CombatBeat.Judgment)
        {
            if (_beatTick <= 3) Sparks(g, e, Color.MediumPurple, _beatTick, 62);
            else Beam(g, e, p, _beatTick);
        }
        if (_beat == CombatBeat.Unveil)
        {
            Sparks(g, e, Color.MediumPurple, _beatTick * 3, 100 - _beatTick * 7);
            Sparks(g, e, Color.Gold, -_beatTick, 27 + _beatTick * 7);
        }
        if (_feedbackTicks == 0)
        {
            if (_enemy.IsAlive && _beat == CombatBeat.None && !ModalOpen)
            {
                if (_enemyIntent.Kind == EnemyActionKind.Flee) Sparks(g, new(e.X, enemyBottom - 12), Color.Tan, phase, 25);
                if (_enemyIntent.Kind == EnemyActionKind.Guard) Shield(g, e, Color.SteelBlue, phase);
                if (_enemy.Behavior is CasterBehavior || _enemy.Weapon?.AssetId == "fate-ray")
                    Sparks(g, new(e.X - 36, e.Y - 10), Color.MediumPurple, phase, 21);
            }
            return;
        }
        Point source = _feedbackFromPlayer ? p : e;
        Point target = _feedbackFromPlayer ? e : p;
        target.Offset(-dodge.X, -dodge.Y);
        int facing = _feedbackFromPlayer ? 1 : -1;
        source.Offset(19 * facing, 0);
        int age = FeedbackDuration - _feedbackTicks;
        if (Casting)
        {
            if (_feedbackFromPlayer && playerHand is Point hand) source = hand;
            SpellFlight(g, source, target, age);
        }
        else if (!_feedbackFromPlayer)
            DrawWeapon(g, WeaponId, source, target, facing, age, null, default);
        if (Shooting && age >= 1 && age <= FeedbackDuration-ImpactTick+(_feedbackHit ? 0 : 2))
        {
            Point launch = _feedbackFromPlayer ? playerHand ?? source : source;
            launch.Offset(48*facing,-9);
            DrawBolt(g,launch,target,age);
        }
        if (_armorIntercept && !_feedbackFromPlayer && _feedbackTicks <= ImpactTick) Shield(g, target, Color.Gold, age);
        if (_feedbackTicks <= ImpactTick && (_feedbackHit || _feedbackBlocked))
        {
            var point = _contact ?? new Point(target.X - facing * 24, target.Y);
            if (Casting || Shooting) point = target;
            if (age == 5 || _strikePoint == Point.Empty) _strikePoint = point;
            Burst(g, age == 5 ? point : _strikePoint, age-5, facing);
        }
    }

    private static void DrawBolt(Graphics g, Point from, Point to, int age)
    {
        // The tip reaches the original target on the same tick as the hit. Misses fly past it.
        float progress = (age-1f)/(FeedbackDuration-ImpactTick-1);
        float dx = to.X-from.X, dy = to.Y-from.Y;
        float length = Math.Max(1,MathF.Sqrt(dx*dx+dy*dy));
        float ux=dx/length, uy=dy/length;
        PointF tip = new(from.X+dx*progress,from.Y+dy*progress);
        PointF tail = new(tip.X-ux*28,tip.Y-uy*28);
        using var outline = new Pen(Color.FromArgb(50,30,19),6);
        using var shaft = new Pen(Color.BurlyWood,3);
        g.DrawLine(outline,tail,tip);
        g.DrawLine(shaft,tail,tip);
        g.FillPolygon(Brushes.Ivory,[tip,new PointF(tip.X-ux*9-uy*4,tip.Y-uy*9+ux*4),
            new PointF(tip.X-ux*9+uy*4,tip.Y-uy*9-ux*4)]);
    }

    private void DrawWeapon(Graphics g, string id, Point hand, Point target, int facing, int age,
        Bitmap? body, GripPose pose)
    {
        WeaponGrip grip = WeaponGrip.For(id);
        if (grip.Size == 0) return;
        int tick = Math.Max(0, age);
        int tilt = BladeAngle(id, tick);
        if (age >= 0 && id != "light-crossbow")
            WeaponTrail(g, hand, id, facing, tick, tilt);
        bool supported = body is not null && id is "light-crossbow" or "greatsword" or "warhammer";
        Point support = hand;
        if (supported)
        {
            // Arbalette ikinci el kundak altında, ağır silahta sapın arka ucunda.
            int along = id == "light-crossbow" ? 25 : -14;
            double angle = tilt * Math.PI / 180;
            support.Offset((int)(Math.Cos(angle) * along), (int)(Math.Sin(angle) * along) + (along > 0 ? 4 : 0));
            Point elbow = new(hand.X - 21, hand.Y + 14);
            Color skin = body!.GetPixel(pose.X, pose.Y);
            using var outline = new Pen(Color.FromArgb(skin.R / 2, skin.G / 2, skin.B / 2), _side == 0 ? 14 : 9);
            using var forearm = new Pen(Color.FromArgb(skin.R * 4 / 5, skin.G * 4 / 5, skin.B * 4 / 5), _side == 0 ? 10 : 6);
            g.DrawLine(outline, elbow, support);
            g.DrawLine(forearm, elbow, support);
        }
        var state = g.Save();
        g.TranslateTransform(hand.X, hand.Y);
        g.ScaleTransform(facing, 1);
        g.RotateTransform(tilt + grip.TurnToRight);
        string path = $"assets/final-production-v2/equipment/weapons-extended/runtime-256/{id}/east/{id}-east-v1.png";
        UiTheme.DrawPixelatedSprite(g, Images.Get(path), new(-grip.X * grip.Size / 256, -grip.Y * grip.Size / 256, grip.Size, grip.Size), 2);
        g.Restore(state);
        // Sap avucun arkasında, eklemler önünde kalır. Renk ve gölge mevcut el karesinden gelir.
        if (body is not null)
        {
            int x = pose.X / 4 * 4, y = pose.Y / 4 * 4;
            for (int dy = -4; dy <= 4; dy += 4)
                for (int dx = -4; dx <= 4; dx += 4)
                {
                    if ((dy == -4 && dx == -4) || (dy == 4 && dx == 4)) continue;
                    Color pixel = body.GetPixel(x + dx + 2, y + dy + 2);
                    if (pixel.A < 96) continue;
                    using var ink = new SolidBrush(Color.FromArgb(pixel.R / 16 * 16, pixel.G / 16 * 16, pixel.B / 16 * 16));
                    g.FillRectangle(ink, hand.X + x - pose.X + dx, hand.Y + y - pose.Y + dy, 4, 4);
                    if (supported && dy >= 0)
                        g.FillRectangle(ink, support.X + dx, support.Y + dy - 3, 4, 4);
                }
        }
    }

    private void DrawStatuses(Graphics g, IEnumerable<StatusEffect> effects, Point center)
    {
        foreach (StatusEffect effect in effects)
        {
            int t = _visualFrame;
            switch (effect)
            {
                case PoisonEffect:
                    for (int i = 0; i < 4; i++)
                    {
                        int rise = (t * 4 + i * 15) % 56;
                        var bubble = new Rectangle(center.X - 37 + i * 22, center.Y + 24 - rise, 9, 9);
                        g.FillRectangle(Brushes.OliveDrab, bubble);
                        g.FillRectangle(Brushes.GreenYellow, bubble.X + 2, bubble.Y + 1, 3, 3);
                    }
                    break;
                case BleedingEffect:
                    for (int i = 0; i < 3; i++)
                        g.FillRectangle(Brushes.Firebrick, center.X + 6 * i, center.Y + (t * 5 + i * 19) % 58, 4, 9);
                    break;
                case BurningEffect:
                    for (int i = 0; i < 5; i++)
                    {
                        int h = 12 + ((i * 13 + t * 7) % 24);
                        int x = center.X - 32 + i * 14, y = center.Y + 62;
                        g.FillPolygon(Brushes.OrangeRed, new Point[] { new(x - 8,y), new(x + 4,y - h), new(x + 9,y) });
                        g.FillRectangle(Brushes.Gold, x, y - h / 3, 4, h / 3);
                    }
                    break;
                case FrozenEffect:
                    Sparks(g, center, Color.LightCyan, t / 2, 42);
                    for (int i = 0; i < 3; i++)
                    {
                        int x = center.X - 26 + i * 24, y = center.Y + 60;
                        g.FillPolygon(Brushes.SkyBlue, new Point[] { new(x-6,y), new(x+3,y-24-i*5), new(x+7,y-9), new(x+4,y) });
                    }
                    break;
                case StunEffect: Stars(g, center, t); break;
                case ArmorBreakEffect:
                    for (int i = 0; i < 4; i++)
                        g.FillRectangle(Brushes.SlateGray, center.X - 22 + i * 14, center.Y + (t * 4 + i * 13) % 32, 7, 4);
                    break;
                case ExposedEffect:
                    using (var gap = new Pen(Color.Gold, 3))
                    {
                        int open = 13 + t % 4;
                        g.DrawLines(gap, new Point[] { new(center.X - open, center.Y - 12), new(center.X - open - 9, center.Y), new(center.X - open, center.Y + 12) });
                        g.DrawLines(gap, new Point[] { new(center.X + open, center.Y - 12), new(center.X + open + 9, center.Y), new(center.X + open, center.Y + 12) });
                    }
                    break;
                case OffBalanceEffect:
                    using (var sway = new Pen(Color.Tan, 3))
                    {
                        int lean = t % 8 < 4 ? 6 : -6;
                        g.DrawArc(sway, center.X - 38 + lean, center.Y + 42, 34, 14, 150, 170);
                        g.DrawArc(sway, center.X + 4 + lean, center.Y + 42, 34, 14, 220, 170);
                    }
                    break;
                case DisarmedEffect:
                    using (var blade = new Pen(Color.Silver, 4))
                    using (var grip = new Pen(Color.SaddleBrown, 6))
                    {
                        g.DrawLine(blade, center.X - 58, center.Y + 66, center.X - 30, center.Y + 58);
                        g.DrawLine(grip, center.X - 30, center.Y + 58, center.X - 21, center.Y + 55);
                    }
                    break;
                case PinnedEffect:
                    using (var shaft = new Pen(Color.BurlyWood, 4))
                    {
                        g.DrawLine(shaft, center.X - 20, center.Y + 38, center.X - 6, center.Y + 64);
                        g.DrawLine(shaft, center.X + 26, center.Y + 40, center.X + 14, center.Y + 65);
                    }
                    break;
                case BlessingEffect: Sparks(g, center, Color.Gold, t, 46); break;
                case CurseEffect: Sparks(g, center, Color.DarkOrchid, -t, 52); break;
            }
        }
    }

    private static void Sparks(Graphics g, Point center, Color color, int phase, int radius)
    {
        using var brush = new SolidBrush(color);
        for (int i = 0; i < 6; i++)
        {
            double angle = (i + phase / 9d) * Math.Tau / 6;
            int x = center.X + (int)(Math.Cos(angle) * radius);
            int y = center.Y + (int)(Math.Sin(angle) * radius * .72);
            g.FillRectangle(brush, x - 4, y, 10, 3);
            g.FillRectangle(brush, x, y - 4, 3, 10);
        }
    }

    private static void Stars(Graphics g, Point center, int phase) =>
        Sparks(g, new(center.X, center.Y - 84), Color.Khaki, phase * 2, 24);

    private static void Shield(Graphics g, Point center, Color color, int phase)
    {
        using var glass = new SolidBrush(Color.FromArgb(74, 25, 55, 96));
        using var rim = new SolidBrush(color);
        for(int i=0;i<23;i++)
        {
            int w = i<3 ? 4+i*8 : i<14 ? 28 : (23-i)*3;
            int y = center.Y-46+i*4;
            g.FillRectangle(glass,center.X-w,y,w*2,4);
            var light = (i+phase)%23 < 4 ? Brushes.Ivory : rim;
            g.FillRectangle(light,center.X-w,y,4,4);
            g.FillRectangle(light,center.X+w-4,y,4,4);
            if(i is > 5 and < 17) g.FillRectangle(rim,center.X-2,y,4,4);
            if(i==10) g.FillRectangle(rim,center.X-12,y,24,4);
        }
    }

    private static void Crosshair(Graphics g, Point center, int phase)
    {
        int r = 30 + phase % 6;
        using var shadow = new Pen(Color.FromArgb(190, 20, 12, 8), 7);
        using var line = new Pen(Color.Gold, 3);
        foreach (Pen pen in new[] { shadow, line })
        {
            g.DrawEllipse(pen, center.X - r, center.Y - r, 2 * r, 2 * r);
            foreach (int side in new[] { -1, 1 })
            {
                g.DrawLine(pen, center.X + side * (r - 10), center.Y, center.X + side * (r + 10), center.Y);
                g.DrawLine(pen, center.X, center.Y + side * (r - 10), center.X, center.Y + side * (r + 10));
            }
        }
    }

    private static void Beam(Graphics g, Point from, Point to, int phase)
    {
        Point bend = new((from.X + to.X) / 2, (from.Y + to.Y) / 2 - 9 + phase % 3 * 8);
        Point[] ray = [from, bend, to];
        using var outer = new Pen(Color.Indigo, 10);
        using var core = new Pen(Color.Plum, 3);
        g.DrawLines(outer, ray);
        g.DrawLines(core, ray);
    }

    private bool DrawRollingDie(Graphics g, int? result)
    {
        bool reveal = RollingD20.Landed(_rollTicks);
        if (result is int face)
        {
            if (reveal && face is 1 or 20)
                Sparks(g, new(400, 340), face == 20 ? Color.Gold : Color.IndianRed, 24 - _rollTicks, 102);
            RollingD20.Draw(g, new(305, 215, 190, 190), face, _rollTicks);
        }
        return reveal;
    }

    private static void DrawRollRow(Graphics g, int row, string label, string value)
    {
        int y = 420 + row * 36;
        UiTheme.DrawTextCentered(g, label, UiTheme.Body, UiTheme.Text, new(295, y, 146, 33));
        UiTheme.DrawTextCentered(g, value, UiTheme.Body, UiTheme.Gold, new(451, y, 52, 33));
    }

    private void DrawLootGlow(Graphics g, Rectangle box, Color color) =>
        Sparks(g, new(box.X + box.Width / 2, box.Y + box.Height / 2), color, _visualFrame, 66);
}
