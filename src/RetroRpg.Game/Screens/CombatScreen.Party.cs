using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Yoldaşlarla savaş. Oyuncunun bütün pencereleri sırası gelen kişi için aynen çalışır: Player o an davranan ya da vurulan kişidir.
// Hedef, saf ve kendi başına hamle kuralları PartyRules içindedir. Bu dosya sırayı, düşeni ve çizimi bağlar.
internal sealed partial class CombatScreen
{
    private PartyMember[] _party = [];
    private int _side;                    // Sırası gelen ya da vurulan kişi. 0 oyuncudur.
    private int _aid;                     // İksirin ve şifanın kime verileceği.
    private readonly List<string> _partyNotes = [];
    private readonly PixelButton[] _autoButtons = new PixelButton[CompanionCatalog.MostActive];
    // Oyuncu yerdeyken herkes kendi bildiğini yapıyorsa hiçbir sıra beklemez. Yönetim o zaman sonuç kartında geri alınır.
    private readonly PixelButton[] _takeOver = new PixelButton[CompanionCatalog.MostActive];
    private PixelButton _aidButton = null!, _stayButton = null!, _sitButton = null!;
    private PartyMember? _asking;         // Derin yarayla savaşa girecek kişi. Karar oyuncunundur.

    private PlayerCharacter Hero => _session.Player;
    private PlayerCharacter Player => _party[_side].Body;
    private BattleArts _arts => _party[_side].Arts;
    private bool Party => _party.Length > 1;
    private PlayerCharacter Aid => Party ? _party[_aid].Body : Player;
    private string ActorName => _side == 0 ? "SEN" : Player.Name.ToUpper(Turkish);
    private string PortraitOf(int side) => _party[side].Who is { } who ? CompanionArt.Portrait(who.Data) : CompanionArt.Portrait(_session);
    private Image? Skin(string frame) => CompanionArt.Body(Images, _party[_side].Who?.Id, frame);

    // ---- Kuruluş ----

    private PartyMember[] MakeParty() =>
    [
        new(Hero, _combat),
        // Meydan okuma teke tektir, yoldaşlar kenardan izler.
        .. _session.Companions.Party.Where(_ => _localFight?.QuestId.StartsWith("rival:", StringComparison.Ordinal) != true).Select(x => new PartyMember(x.Body, _combat, x)
        {
            WantsRear = x.Rear,
            // Hikâye savaşında kimse kalıcı ölmez. Öteki savaşlarda risk, savaş başlamadan sorulur.
            AtRisk = _battle is null && x.AtRisk
        })
    ];

    private void BuildPartyButtons()
    {
        for (int i = 0; i < _autoButtons.Length; i++)
        {
            int side = i + 1;
            var place = AutoPlace(i);
            _autoButtons[i] = AddButton(new PixelButton(place, "", () => ToggleAuto(side)) { Skin = PixelButton.Medium, Font = UiTheme.Small, Visible = false });
            _takeOver[i] = AddModalButton(new PixelButton(place, "", () => { ToggleAuto(side); ConfigureModalButtons(); }) { Skin = PixelButton.Medium, Font = UiTheme.Small, Visible = false });
            _modalActions.Add(_takeOver[i]);
        }
        _aidButton = AddModal("", new(230, 452, 340, 44), NextAid);
        _stayButton = AddModal("YANIMDA DÖVÜŞSÜN", new(190, 500, 204, 62), () => AnswerRisk(false));
        _sitButton = AddModal("GERİDE DURSUN", new(406, 500, 204, 62), () => AnswerRisk(true));
    }

    // Tek sıra dururlar ki arka saftaki düşmanın üstünde çıkan yazıyı örtmesinler.
    private static Rectangle AutoPlace(int i) => new(Scene.Right - 212 - i * 212, Scene.Y + 4, 206, 32);

    // Aynı bölgenin sıradan bir düşmanı. Yalnız yolda ve yalnız iki yoldaşla.
    private static IEnumerable<(EnemyDefinition Enemy, bool Rear)> Latecomer(MainGameForm host, HexTile tile, int level, (EnemyDefinition Enemy, bool Rear)[] own)
    {
        int companions = host.Session?.Companions.Party.Count ?? 0;
        if (tile.Coordinate == HexMap.EyeTower || PartyRules.Reinforcements(own.Length, companions, level) == 0) yield break;
        var common = host.Enemies.Enemies.Where(e => e.Biome == tile.Biome && e.Tier == "common" && e.ClassId != "ranger" && EnemyBehaviorCatalog.For(e) is not CasterBehavior).ToArray();
        yield return (common.FirstOrDefault(e => own.All(x => x.Enemy.Id != e.Id)) ?? common[0], false);
    }

    // ---- Savaştan önceki soru ----

    // Sarılmamış derin yarası olan biri düşerse ölür. Oyuncu bunu okumadan savaş başlamaz.
    private bool AskRisk(Action start)
    {
        _asking = _party.FirstOrDefault(x => x is { AtRisk: true, Sits: false } && !_answered.Contains(x));
        if (_asking is null) return false;
        _afterReport = start;
        OpenModal(CombatModal.Risk);
        return true;
    }
    private readonly HashSet<PartyMember> _answered = [];

    private void AnswerRisk(bool sits)
    {
        if (_asking is not { } member) return;
        _answered.Add(member);
        member.Sits = sits;
        if (sits) AddLog($"{member.Body.Name.ToUpper(Turkish)} GERİDE KALDI");
        _asking = null;
        Action start = _afterReport!;
        _afterReport = null;
        CloseModal();
        if (!AskRisk(start)) start();
    }

    private void DrawRisk(Graphics g)
    {
        var body = _asking!.Body;
        UiTheme.DrawTextCentered(g, "DERİN YARA", UiTheme.Title, UiTheme.Gold, new(200, 175, 400, 50));
        UiTheme.DrawImageFit(g, Images.Get(CompanionArt.Portrait(_asking.Who!.Data)), new(350, 246, 100, 100), trimEdges: true);
        UiTheme.DrawTextCentered(g, $"{body.Name} · {body.Injuries.Open!.Name} · Can {body.Health}/{body.MaxHealth}", UiTheme.Body, UiTheme.Text, new(190, 350, 420, 30));
        UiTheme.DrawWrappedCentered(g, $"Yarası sarılmadı. Bu savaşta yere düşerse ölür, geri dönmez. Geride durursa savaşa katılmaz.", UiTheme.Body, UiTheme.Danger, new(206, 386, 388, 104));
    }

    // ---- Sıra ----

    private void FirstTurn()
    {
        int first = _order[0];
        if (first < 0 && !_party[-first - 1].Standing) { _cursor = -1; EnemyTurn(TurnReady); return; }
        if (_playerFirst) TurnReady(); else EnemyTurn(TurnReady);
    }

    private void TurnReady()
    {
        UpdateActions();
        ActAlone();
    }

    // Tur sayısı ayakta kalan ilk kişinin sırasıyla ilerler. Teknik beklemeleri herkesin kendi sırasına bakar.
    private void NewTurn()
    {
        _party[_side].Turn++;
        if (!Party || _side == Array.FindIndex(_party, x => x.Standing)) _turn++;
    }

    // Düşmanın şu an kime vuracağı. Panelde yazan ile vurulan aynı hesaptır.
    private int AimOf(int slot) => !Party || FatePending ? 0
        : PartyRules.Target(_members[slot].Npc, _members[slot].Rear, _party, _turn, slot, _members[slot].Grudge);

    // Düşen kişi savaş dışı kalır. Derin yarayla gelmişse ölür, gelmemişse savaş bitince kalkar.
    private void AllyFalls(Action next)
    {
        var member = _party[_side];
        member.Body.StatusEffects.Clear();
        member.Body.DefenseBonus = 0;
        bool dies = member is { AtRisk: true, Who: not null };
        AddLog($"{member.Body.Name.ToUpper(Turkish)} {(dies ? "ÖLDÜ" : "DÜŞTÜ")}");
        if (dies)
        {
            member.Sits = true;
            _session.Companions.Die(member.Who!, _enemy.Name);
            _partyNotes.Add($"{member.Body.Name} öldü.");
        }
        void Continue()
        {
            if (_party.Any(x => x.Standing)) next();
            else Host.ShowDeath(_enemy.Name);
        }
        ShowReport(new(member.Body.Name, dies ? "ÖLDÜ" : "YERE DÜŞTÜ")
        {
            Target = member.Body,
            Text = dies ? "Yarası sarılmamıştı. Bir daha kalkmadı." : member.Who is null ? "Yoldaşların başında duruyor" : "Savaş bitince derin bir yarayla kalkar",
            Note = _party.Any(x => x.Standing) ? "" : "Ayakta kimse kalmadı."
        }, Continue);
    }

    // Savaş bitti: yerdekiler kalkar, silahlar yerine döner, etkiler silinir. Ölenler burada yoktur.
    private void SettleParty()
    {
        foreach (var member in _party)
        {
            member.Body.StatusEffects.Clear();
            member.Body.DefenseBonus = 0;
            if (member.Who is { Around: true } who) Companions.Rearm(who);
            if (member.Body.IsAlive || member.Who is { Around: false }) continue;
            Companions.GetUp(member.Body, _enemy.Name);
            _partyNotes.Add(member.Who is null ? "Yere düşmüştün. Derin bir yarayla kalktın." : $"{member.Body.Name} derin bir yarayla kalktı.");
        }
        _session.Companions.MatchLevels();
    }

    // Yoldaşlar da kendi silahlarında ustalaşır. Puan savaş başına bir kez işlenir.
    private void PracticeFriends(bool defeatedAny)
    {
        foreach (var member in _party.Skip(1).Where(x => !x.Sits))
            foreach (var gain in member.Arts.Practice.Finish(member.Body, defeatedAny).Where(x => x.RankUp))
                _partyNotes.Add($"{member.Body.Name}: {gain.Family.Name} · {WeaponMastery.RankName(gain.After)}");
    }

    // Savaşın ortasındaki kayıt. Oyuncu yerdeyken alınmaz, yüklenen oyun ölü açılmasın.
    // Hikâye savaşında hiç alınmaz: o kayıt doğrudan aynı savaşı baştan açar, yaralı hâl kalıcı olur ve oyun kilitlenirdi.
    private void SaveTurn() { if (Hero.IsAlive && _battle is null) Host.Autosave(); }

    // ---- Kendi bildiğini yapan yoldaş ----

    private void ToggleAuto(int side)
    {
        if (side >= _party.Length || _party[side].Who is not { } who) return;
        who.Auto = !who.Auto;
        UpdateActions();
        if (who.Auto && _side == side) ActAlone();
    }

    private bool ReadyToAct => !_timer.Enabled && !ModalOpen && _acting < 0 && Player.IsAlive && _enemy.IsAlive;

    private void ActAlone()
    {
        if (_side == 0 || _party[_side].Who is not { Auto: true } || !ReadyToAct) return;
        var me = _party[_side];
        int[] reach = WeaponRanged ? [.. Enumerable.Range(0, _members.Length).Where(i => _members[i].Present)] : ReachableSlots();
        BattleSpot spot = Spot with { Blocker = null };
        var move = PartyRules.Decide(me, _party, [.. _members.Select(x => x.Npc)], reach, slot => spot with { Rear = _members[slot].Rear });
        if (move.Kind is AutoKind.Attack or AutoKind.Technique)
        {
            _selected = move.Target;
            if (move.Move!.Technique is { } technique)
            {
                if (_arts.Use(technique, _enemy, Spot)) SwingTechnique(move.Move, move.Move.Name);
            }
            else ChooseAttack(move.Move);
        }
        else if (move.Kind == AutoKind.Power)
        {
            _aid = move.Aid;
            UsePower();
        }
        else Defend();
    }

    // ---- Şifa ve iksir kime? ----

    private void NextAid()
    {
        do _aid = (_aid + 1) % _party.Length; while (_party[_aid].Sits);
        ConfigureModalButtons();
    }

    private void ShowAidButton(Rectangle place)
    {
        _aidButton.Visible = Party;
        _aidButton.Bounds = place;
        if (Party) _aidButton.Text = $"KİME · {(_aid == 0 ? Hero.Name : Aid.Name)}  {Aid.Health}/{Aid.MaxHealth}{(Aid.IsAlive ? "" : " · YERDE")}";
    }

    // Etki işlerken gözler şifayı alan kişiye döner. Sonuç kartı kimin kime verdiğini yazar.
    private string _giver = "";
    private void FaceAid()
    {
        if (!Party) return;
        _giver = _aid == _side ? "" : Player.Name;
        _side = _aid;
    }
    private Report SupportReport()
    {
        string who = _giver == "" ? Player.Name : $"{_giver} → {Player.Name}";
        _giver = "";
        return new(Party ? who : _supportName, _supportResult) { Target = Player, Good = true, Text = Party ? _supportName : "" };
    }

    // ---- Çizim ----

    // Ayakta duran üç kişi ve dört düşman birbirinin yüzünü örtmez. Ön saftakiler altta, arkadakiler yukarıdadır.
    private Rectangle AllyBounds(int side)
    {
        if (!Party) return new(Group ? 12 : 70, 392, 256, 256);
        if (_party[side].Rear) return new(side == 0 || !_party.Take(side).Any(x => x.Rear) ? -72 : -18, side == 0 || !_party.Take(side).Any(x => x.Rear) ? 306 : 262, 256, 256);
        int front = _party.Take(side).Count(x => !x.Rear);
        return front switch { 0 => new(70, 398, 256, 256), 1 => new(6, 352, 256, 256), _ => new(-60, 312, 256, 256) };
    }

    private Rectangle FoeBounds(int slot)
    {
        if (_members.Length == 1) return new(332, 392, 256, 256);
        if (_members[slot].Rear) return new(454, 262, 146, 146);
        return _members.Take(slot).Count(x => !x.Rear) switch { 0 => new(276, 462, 178, 178), 1 => new(356, 352, 164, 164), _ => new(444, 478, 166, 166) };
    }

    private int SideOf(ICombatant actor) => Array.FindIndex(_party, x => x.Body == actor);

    // Sırası olmayan yoldaşlar ve oyuncu. Vurulan ya da davranan kişiyi asıl sahne çizer.
    private void DrawFriends(Graphics g)
    {
        foreach (int side in Enumerable.Range(0, _party.Length).Where(i => i != _side && !_party[i].Sits).OrderBy(i => AllyBounds(i).Y))
        {
            var body = _party[side].Body;
            string? who = _party[side].Who?.Id;
            Rectangle area = StageBounds(AllyBounds(side));
            FootShadow(g, area, true);
            string bodyId = $"{body.Race.Id}-{body.Gender.ToString().ToLowerInvariant()}";
            var wounds = BattleWounds.FromHealth(body.Health, body.MaxHealth);
            var grips = WeaponGrip.ForBody(body.Race.Id, body.Gender);
            bool armed = body.EquippedWeapon is not null;
            GripPose grip = grips.Ready;
            string frame;
            if (!body.IsAlive) frame = CharacterArt.FramePath(Host, body.Race.Id, body.Gender, CharacterAnimation.Death, Direction.East, CharacterArt.FrameCount(Host, body.Race.Id, body.Gender, CharacterAnimation.Death, Direction.East) - 1);
            else if (body.DefenseBonus > 0) { frame = CharacterArt.FramePath(Host, body.Race.Id, body.Gender, CharacterAnimation.Defend, Direction.East); armed = false; }
            else frame = CharacterArt.FramePath(Host, body.Race.Id, body.Gender, armed ? CharacterAnimation.Attack : CharacterAnimation.Idle, armed ? grip.Direction : Direction.East, armed ? grip.Frame : 0);
            Image? sprite = null;
            if (side == 0)
            {
                var move = !body.IsAlive ? FighterMove.Down : body.DefenseBonus > 0 ? FighterMove.Guard : FighterMove.Ready;
                if (Images.Fighter(FighterLook.From(body, _session.PortraitIndex), move, out var handGrip) is { } fighter)
                {
                    sprite = fighter;
                    grip = handGrip;
                }
            }
            sprite ??= CompanionArt.Body(Images, who, frame);
            if (body.IsAlive && wounds.Stage > 0 && sprite is Bitmap action)
            {
                var wounded = Images.InjuredAction(action, wounds.Stage, 1, body.DefenseBonus > 0);
                var hand = wounded.Pose.Map(grip.X,grip.Y);
                grip = grip with { X = Math.Clamp(hand.X,6,249), Y = Math.Clamp(hand.Y,6,249) };
                sprite = wounded.Frame;
            }
            if (sprite is null) UiTheme.DrawMissingBox(g, area);
            else g.DrawImage(CompanionArt.Still(sprite, body.IsAlive ? wounds : default), area.X, area.Y, 256, 256);
            Point chest = new(area.X + 128, area.Y + 132);
            if (body.IsAlive && armed)
                DrawWeapon(g, body.EquippedWeapon!.AssetId, new(area.X + grip.X, area.Y + grip.Y), new(area.X + 300, area.Y + 120), 1, -1, sprite as Bitmap, grip);
            if (body.IsAlive && body.DefenseBonus > 0) Shield(g, new(chest.X + 26, chest.Y), Color.LightSteelBlue, _visualFrame);
            DrawStatuses(g, body.StatusEffects.Active, chest);
        }
    }

    // Sıra kartları. Her kartın altında o kişinin canı, kimin sırasıysa üstünde altın ok vardır.
    private void DrawPartyOrder(Graphics g)
    {
        using var ink = new SolidBrush(Color.FromArgb(34, 9, 45));
        g.FillRectangle(ink, 32, 130, 552, 70);
        int active = _acting >= 0 ? _acting : -_side - 1;
        for (int i = 0; i < _order.Length; i++)
        {
            int id = _order[i];
            Rectangle card = TurnCard(i);
            bool ally = id < 0, here = ally ? _party[-id - 1].Standing : _members[id].Present;
            UiTheme.DrawImageFit(g, ally ? Images.Get(PortraitOf(-id - 1), trim: true) : EnemyImage("idle", id, trim: true), card);
            if (!here) UiTheme.Shade(g, card, 190);
            using var edge = new Pen(i == _hoveredInitiative ? Color.White : ally ? Color.FromArgb(120, 200, 140) : Color.FromArgb(196, 92, 70), i == _hoveredInitiative ? 3 : 2);
            g.DrawRectangle(edge, card);
            ICombatant actor = ally ? _party[-id - 1].Body : _members[id].Npc;
            if (here) UiTheme.DrawBar(g, new(card.X, card.Bottom + 2, card.Width, 6), VisibleHealth(actor), actor.MaxHealth, UiTheme.Danger);
            if (id == active)
                g.FillPolygon(Brushes.Gold, new Point[] { new(card.X + 17, 127), new(card.X + 33, 127), new(card.X + 25, 136) });
        }
        int seen = _hoveredInitiative >= 0 && _hoveredInitiative < _order.Length ? _order[_hoveredInitiative] : active;
        ICombatant shown = seen < 0 ? _party[-seen - 1].Body : _members[seen].Npc;
        UiTheme.DrawTextCentered(g, $"{(seen == active ? "SIRA · " : "")}{shown.Name} · CAN {VisibleHealth(shown)}/{shown.MaxHealth}", UiTheme.Small, UiTheme.Text, new(36, 183, 290, 18));
        UiTheme.DrawTextCentered(g, $"HEDEF · {_members[_selected].Npc.Name}", UiTheme.Small, UiTheme.Gold, new(328, 183, 254, 18));
    }

    // Düşman panelinin alt satırı: bu düşman sırası gelince kime vuracak.
    private string AimText(int slot) => !Party || !_members[slot].Present ? "" : $"HEDEFİ {_party[AimOf(slot)].Body.Name.ToUpper(Turkish)}";

    private void UpdatePartyButtons()
    {
        for (int i = 0; i < _autoButtons.Length; i++)
        {
            var member = _party.ElementAtOrDefault(i + 1);
            bool standing = member is { Standing: true, Who: not null };
            _autoButtons[i].Visible = standing && !ModalOpen && _feedbackTicks <= 0;
            _takeOver[i].Visible = standing && Reporting && !Hero.IsAlive;
            if (member?.Who is { } who) _autoButtons[i].Text = _takeOver[i].Text = $"{who.Name.ToUpper(Turkish)} · {(who.Auto ? "KENDİ BİLİR" : "SEN YÖNET")}";
        }
    }

    // ---- Denetim ----

    internal (int Side, int Party, int Foes, int[] Order) PartyForQa => (_side, _party.Length, _members.Length, _order);
    internal PlayerCharacter ActorForQa => Player;
    // Bu kişinin vurabildiği ilk düşmanı seçer.
    internal void PickReachableForQa()
    {
        int[] reach = WeaponRanged ? [.. Enumerable.Range(0, _members.Length).Where(i => _members[i].Present)] : ReachableSlots();
        if (reach.Length > 0) SelectTarget(reach[0]);
    }
    internal bool DiceForQa => _modal == CombatModal.Dice;
    internal bool RiskForQa => _modal == CombatModal.Risk;
    internal void AnswerRiskForQa(bool sits) => (sits ? _sitButton : _stayButton).OnClick();
    internal string AimForQa(int slot) => _party[AimOf(slot)].Body.Name;
    internal int FoesForQa => _members.Count(x => x.Present);
    internal string[] PartyNotesForQa => [.. _partyNotes];
    internal int SideForQa(string name) => Array.FindIndex(_party, x => x.Body.Name == name);
    internal int FoeSlotForQa(string name) => Array.FindIndex(_members, x => x.Npc.Name == name);
    internal string LastAimForQa { get; private set; } = "";
    // Rastgele ama tohumlu oyuncu. Sırası gelen kim olursa olsun gerçek düğmelerle bir hamle yapar, kaç basış sürdüğünü döndürür.
    internal int RandomMoveForQa(Random random)
    {
        SelectTarget(random.Next(_members.Length));
        int choice = random.Next(12);
        if (choice < 3)
        {
            OpenModal(CombatModal.Techniques);
            int index = random.Next(2);
            if (_useTechnique[index].Visible && _useTechnique[index].Enabled) { _useTechnique[index].OnClick(); return 3; }
            CloseModal();
        }
        if (choice is 3 or 4 && Player.PowerPoints > 0)
        {
            OpenModal(CombatModal.Power);
            if (Party) { _aid = random.Next(_party.Length); ConfigureModalButtons(); }
            if (_modalActions[13].Enabled) { _modalActions[13].OnClick(); return 2; }
            CloseModal();
        }
        if (choice == 5)
        {
            OpenBattleBag();
            if (Party) { _aid = random.Next(_party.Length); ConfigureModalButtons(); }
            if (_modalActions[6].Enabled) { _modalActions[6].OnClick(); return 3; }
            CloseModal();
        }
        if (choice == 6) { Defend(); return 1; }
        PickReachableForQa();
        OpenModal(CombatModal.Attack);
        int basic = random.Next(4);
        if (_modalActions[basic].Enabled) { _modalActions[basic].OnClick(); return 2; }
        CloseModal();
        Defend();
        return 1;
    }
    internal int TurnsForQa => _turn;
    // Vuruşun değdiği kareye kadar ilerler ve durur.
    internal void ImpactForQa()
    {
        for (int i = 0; i < 200 && !(_feedbackTicks > 0 && _feedbackTicks <= ImpactTick - 1); i++) Tick();
        _timer.Stop();
    }
    internal void CloseForQa() { if (ModalOpen && _modal != CombatModal.Dice) CloseModal(); }
    internal void UseBagForQa() => _modalActions[6].OnClick();
    internal void AidForQa(int side) { _aid = side; ConfigureModalButtons(); }
    internal void OpenBagForQa() => OpenBattleBag();
    internal void UsePowerForQa() { OpenModal(CombatModal.Power); _modalActions[13].OnClick(); }
    internal void ToggleAutoForQa(int side) => _autoButtons[side - 1].OnClick();
    internal bool TakeOverForQa(int side) { if (!_takeOver[side - 1].Visible) return false; _takeOver[side - 1].OnClick(); return true; }
    // Canlandırmayı bitirir ama hiçbir karta basmaz. Kart oyuncunun basışını bekler.
    internal void RestForQa()
    {
        for (int i = 0; i < 900 && !IsDisposed && (_timer.Enabled || _beat != CombatBeat.None || Rolling || _feedbackTicks > 0); i++) Tick();
        _timer.Stop();
        UpdateActions();
    }
    // Kimsenin yüzü ya da adı üst üste gelmesin: sahnedeki gövdelerin orta noktaları ayrı durur, sıra kartları şeride sığar.
    internal string? CrowdForQa()
    {
        static Point Middle(Rectangle r) => new(r.X + r.Width / 2, r.Y + r.Height * 2 / 5);
        var spots = Enumerable.Range(0, _party.Length).Where(i => _party[i].Standing).Select(i => (_party[i].Body.Name, At: Middle(AllyBounds(i))))
            .Concat(Enumerable.Range(0, _members.Length).Where(i => _members[i].Present).Select(i => (_members[i].Npc.Name, At: Middle(SlotBounds(i))))).ToArray();
        for (int i = 0; i < spots.Length; i++)
            for (int j = i + 1; j < spots.Length; j++)
                if (Math.Abs(spots[i].At.X - spots[j].At.X) < 44 && Math.Abs(spots[i].At.Y - spots[j].At.Y) < 60) return $"{spots[i].Name} ile {spots[j].Name} üst üste";
        return TurnCard(_order.Length - 1).Right > 584 ? "Sıra kartları taştı" : null;
    }
}
