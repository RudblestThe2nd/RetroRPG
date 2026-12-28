using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// --mastery: teknikler oyuncunun bastığı düğmelerden, gerçek tur akışıyla denenir.
internal sealed partial class CombatScreen
{
    private static void Expect(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Ustalık savaşı: " + reason); }

    // Pencereyi açar, çizer ve düğme durumunu kuralla karşılaştırır.
    internal void TechniquePageForQa(string name, Action<string> capture, int? target = null)
    {
        SettleForQa();
        if (target is int slot) SelectTarget(slot);
        OpenModal(CombatModal.Attack);
        _techniquesButton.OnClick();
        Expect(_modal == CombatModal.Techniques, "pencere açılmadı");
        for (int i = 0; i < _arts.Techniques.Count; i++)
            Expect(_useTechnique[i].Visible && _useTechnique[i].Enabled == (_arts.Block(_arts.Techniques[i], _enemy, Spot) is null), name + ": düğme kuraldan ayrıldı");
        capture(name);
        _techniquesBack.OnClick();
        Expect(_modal == CombatModal.Attack, "geri düğmesi");
        CloseModal();
    }

    // --ambush: ilk tur bonusu her pencerede yazar, düşman davranınca biter.
    internal bool AmbushedForQa => _ambush;
    internal string[] EnemyNamesForQa => _members.Select(x => x.Npc.Name).ToArray();
    internal void AmbushForQa(string name, Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        Expect(_ambush && _playerFirst && _turn == 1 && Player.Health == Player.MaxHealth, name + ": ilk sıra oyuncunun değil");
        var move = _arts.Basics[0];
        AttackForecast with = _arts.Preview(move, _enemy, Spot), without = _arts.Preview(move, _enemy, Spot with { Ambush = false });
        Expect(with.HitBonus == without.HitBonus + BattleSpot.AmbushHit && with.DamageBonus == without.DamageBonus + BattleSpot.AmbushDamage, name + ": bonus");
        capture(name);
        OpenModal(CombatModal.Attack); capture(name + "-saldiri"); CloseModal();
        OpenModal(CombatModal.Power); capture(name + "-guc"); CloseModal();
        TechniquePageForQa(name + "-teknik", capture);
        OpenModal(CombatModal.Attack);
        _modalActions[0].OnClick();
        Expect(_lastAttack!.Bonus == with.HitBonus, name + ": atılan zar");
        SettleForQa();
        CompletePlayerResolution();
        SettleForQa();
        if (_modal == CombatModal.Victory) { capture(name + "-zafer"); return; }
        Expect(!_ambush && !Spot.Ambush, name + ": bonus düşmandan sonra sürdü");
        capture(name + "-sonra");
    }

    // --weather: sahne, saldırı, sınıf gücü, teknik ve kaçış pencereleri aynı havayı gösterir.
    internal void WeatherForQa(string name, Sky sky, Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        Expect(_air == sky && Spot.Air == sky, $"{name}: savaşın havası {_air.Name}");
        var move = new AttackMove("NORMAL SALDIRI", 0, Player.DamageDie, 0);
        int toll = _arts.Preview(move, _enemy, Spot).Needed - _arts.Preview(move, _enemy, Spot with { Air = Sky.Clear }).Needed;
        Expect(toll == _arts.AirToll(Spot, WeaponRanged) && FleeBonus == Player.FleeBonus + sky.Flee, name + ": hava bedeli");
        capture(name);
        OpenModal(CombatModal.Attack); capture(name + "-saldiri"); CloseModal();
        OpenModal(CombatModal.Power); capture(name + "-guc"); CloseModal();
        OpenModal(CombatModal.Escape); capture(name + "-kacis"); CloseModal();
        TechniquePageForQa(name + "-teknik", capture);
    }

    internal string? BlockForQa(int index) => _arts.Block(_arts.Techniques[index], _enemy, Spot);

    // Kapalı teknik zar, tur, bekleme ve nişan harcamamalı.
    internal void RefusedForQa(int index, string reason)
    {
        SettleForQa();
        int turn = _turn, hp = _enemy.Health, guard = Player.DefenseBonus;
        OpenModal(CombatModal.Techniques);
        Expect(BlockForQa(index)?.Contains(reason) == true, $"beklenen neden \"{reason}\", gelen \"{BlockForQa(index)}\"");
        Expect(!_useTechnique[index].Enabled, "kapalı düğme açık");
        UseTechnique(index);
        Expect(_modal == CombatModal.Techniques && _turn == turn && _enemy.Health == hp && Player.DefenseBonus == guard && _rollTicks == 0, "kapalı teknik işledi");
        CloseModal();
    }

    // Vuran teknik. Zarın yüzü, günlük ve sonuç aynı ham değeri göstermeli.
    internal StrikeResult StrikeForQa(int index, Action<int[]> dice, int[] rolls, string name, Action<string> capture, bool finish = true)
    {
        SettleForQa();
        _visualTimer.Stop();
        AttackForecast shown = _arts.Preview(_arts.MoveOf(_arts.Techniques[index]), _enemy, Spot);
        EnemyNpc target = _enemy;
        var before = target.StatusEffects.Active.Select(x => x.Id).ToArray();
        dice(rolls);
        OpenModal(CombatModal.Techniques);
        _useTechnique[index].OnClick();
        _timer.Stop();
        StrikeResult result = _strikeResult!;
        Expect(_modal == CombatModal.Dice && _lastAttack == result.Roll && _lastRoll == rolls[0] && result.Roll.RawValue == rolls[0], "gösterilen zar atılan zar değil");
        Expect(result.Roll.Bonus == shown.HitBonus && result.Roll.TargetArmorClass == shown.ArmorClass && result.Roll.IsHit == (rolls[0] != 1 && (rolls[0] == 20 || rolls[0] >= shown.Needed)), "önizleme isabeti ayrıldı");
        if (result.Roll.Damage is { } damage) Expect(damage.Bonus == shown.DamageBonus && damage.Sides == shown.DamageDie && damage.Total >= shown.Lowest && damage.Total <= shown.CriticalHighest, "önizleme hasarı ayrıldı");
        Expect(VisibleEffects(target).Select(x => x.Id).SequenceEqual(before), "etki zardan önce göründü");
        while (_rollTicks > 0) Tick();
        for (int i = 0; i < 12 && _damageTicks > 0; i++) Tick();
        _timer.Stop();
        capture(name + "-zar");
        while (_feedbackTicks == 0 || _feedbackTicks > ImpactTick - 2) Tick();
        _timer.Stop();
        capture(name + "-temas");
        while (_feedbackTicks > 0) Tick();
        _timer.Stop();
        capture(name + "-sonuc");
        if (finish) { CompletePlayerResolution(); SettleForQa(); }
        return result;
    }

    internal void ContinueForQa() { CompletePlayerResolution(); _timer.Stop(); }

    // Nişan ya da karşılık: zar atılmaz, etki dördüncü karede işler, tur ilerler.
    internal void StanceForQa(int index, Action<int[]> dice, int[] enemyRolls, string name, Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        int turn = _turn;
        dice(enemyRolls);
        OpenModal(CombatModal.Techniques);
        _useTechnique[index].OnClick();
        while (_beatTick < SupportImpact + 1) Tick();
        _timer.Stop();
        capture(name + "-hazirlik");
        if (_arts.CounterReady)
        {
            while (_modal != CombatModal.Dice && _turn == turn && StepForQa()) { }
            _timer.Stop();
            return;
        }
        SettleForQa();
        Expect(_turn == turn + 1, "hazırlık bir tur sürmeli");
    }

    // Karşılık penceresi açıkken düşman sırası beklemeli, bitince tur yalnız bir kez ilerlemeli.
    internal void RiposteForQa(int raw, string name, Action<string> capture)
    {
        int turn = _turn;
        Expect(_modal == CombatModal.Dice && _pendingPlayerFeedback && _lastAttack!.RawValue == raw && !_arts.CounterReady, "karşılık başlamadı");
        while (_rollTicks > 0 || _damageTicks > 4) Tick();
        _timer.Stop();
        capture(name + "-zar");
        while (_feedbackTicks == 0 || _feedbackTicks > ImpactTick - 1) Tick();
        _timer.Stop();
        capture(name + "-temas");
        SettleForQa();
        capture(name + "-sonuc");
        CompletePlayerResolution();
        SettleForQa();
        Expect(_modal is CombatModal.None or CombatModal.Victory && _turn == (_modal == CombatModal.None ? turn + 1 : turn), "karşılıktan sonra sıra bozuldu");
    }

    // Düz saldırıyla son darbe. Zafer penceresine kadar ilerler.
    internal void FinishBlowForQa(Action<int[]> dice, int[] rolls)
    {
        SettleForQa();
        _visualTimer.Stop();
        dice(rolls);
        OpenModal(CombatModal.Attack);
        _modalActions[0].OnClick();
        SettleForQa();
        CompletePlayerResolution();
        SettleForQa();
        _lootTicks = 9;
    }

    // Büyük Usta meçle savunur, karşılık hazırdır, sıra yine de Kaderin Hükmü'nündür.
    internal void FateForQaAfterDefend()
    {
        Defend();
        while (_beatTick < SupportImpact + 1) Tick();
        Expect(_arts.CounterReady, "Büyük Usta savunması karşılık hazırlamadı");
        SettleForQa();
    }

    // Rastgele ama tohumlu oyuncu: gerçek düğmelerle savaş bitene kadar oynar. Takılan sıra, sızan savunma ya da biriken etki hata sayılır.
    internal string PlayOutForQa(Random random)
    {
        _visualTimer.Stop();
        bool Gone() => IsDisposed || Host.CurrentScreen != this;
        var used = new HashSet<string>();
        for (int step = 0; step < 1800; step++)
        {
            for (int i = 0; i < 900 && !Gone() && (_beat != CombatBeat.None || _rollTicks > 0 || _damageTicks > 0 || _feedbackTicks > 0); i++) Tick();
            if (Gone()) return "ölüm:" + string.Join(",", used);
            _timer.Stop();
            if (_modal == CombatModal.Victory) { _lootTicks = 9; return "zafer:" + string.Join(",", used); }
            if (_modal is CombatModal.Dice or CombatModal.Report)
            {
                Expect(Reporting && _modalActions[5].Visible, "sonuç kartı açılmadı");
                _modalActions[5].OnClick();
                continue;
            }
            Expect(_modal == CombatModal.None && !ModalOpen && _afterStrike is null && !_pendingPlayerFeedback && _enemyStrike is null, $"sıra takıldı: {_modal}");
            Expect(Player.DefenseBonus == 0 && !_arts.CounterReady && _acting < 0 && _enemy.IsAlive && Player.IsAlive, "tur temiz başlamadı");
            foreach (Member member in _members)
                Expect(member.Npc.StatusEffects.Active.Select(x => x.Id).Distinct().Count() == member.Npc.StatusEffects.Active.Count, "etki birikti");
            UpdateActions();
            int turn = _turn;
            if (Group) SelectTarget(random.Next(_members.Length));
            int choice = random.Next(10);
            if (choice < 6)
            {
                OpenModal(CombatModal.Techniques);
                int index = random.Next(2);
                if (_useTechnique[index].Visible && _useTechnique[index].Enabled) { used.Add(_arts.Techniques[index].Id); _useTechnique[index].OnClick(); }
                else { _techniquesBack.OnClick(); if (_modalActions[index].Enabled) _modalActions[index].OnClick(); else CloseModal(); }
            }
            else if (choice < 8)
            {
                OpenModal(CombatModal.Attack);
                int index = random.Next(4);
                if (_modalActions[index].Enabled) _modalActions[index].OnClick(); else CloseModal();
            }
            else if (choice == 8 && Player.PowerPoints > 0)
            {
                OpenModal(CombatModal.Power);
                if (_modalActions[13].Enabled) _modalActions[13].OnClick(); else CloseModal();
            }
            else _actions[3].OnClick();
            Expect(_turn >= turn, "tur geriledi");
        }
        throw new InvalidOperationException("Ustalık savaşı: savaş bitmedi");
    }

    internal void NoRiposteForQa(int turnBefore) => Expect(_turn == turnBefore + 1 && _modal != CombatModal.Dice, "uygun olmayan saldırıya karşılık verildi");
    internal int TurnForQa => _turn;
    internal EnemyNpc TargetForQa => _enemy;
    internal bool VictoryForQa => _modal == CombatModal.Victory;
    internal bool FateForQa => _modal == CombatModal.FateStrike;
    internal void SelectForQa(int slot) { SettleForQa(); SelectTarget(slot); }
    internal void SettleNowForQa() => SettleForQa();
    internal void CaptureNowForQa(string name, Action<string> capture) { _timer.Stop(); capture(name); }
}
