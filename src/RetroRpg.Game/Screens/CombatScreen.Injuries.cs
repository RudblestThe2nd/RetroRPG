using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

// --injuries: yara gerçek tur akışından doğar, silah ve sargı oyuncunun bastığı düğmelerden kullanılır.
internal sealed partial class CombatScreen
{
    private static void Must(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Yara savaşı: " + reason); }
    internal void SettleForQa()
    {
        for (int i = 0; i < 900 && StepForQa(); i++) { }
        _timer.Stop();
        UpdateActions();
    }

    // Oyuncu ıskalar, düşman verilen zarla vurur. Panel temas karesine kadar eski değeri göstermelidir.
    internal void StruckForQa(Action<int[]> dice, int raw, int die, string name, Action<string> capture)
    {
        SettleForQa();
        _visualTimer.Stop();
        dice([1, raw, die]);
        OpenModal(CombatModal.Attack);
        ChooseAttack("NORMAL SALDIRI", 0, Player.DamageDie, 0);
        SettleForQa();
        int hit = HitBonus;
        string status = PlayerStatus();
        RetroRpg.Core.Combat.StatusEffect[] marks = [.. VisibleEffects(Player)];
        CompletePlayerResolution();
        _timer.Stop();
        Must(StrikeHidden && _beforeStrike == (hit, status), "yara darbeden önce sızdı");
        capture(name + "-once");
        while (_enemyStrike.HasValue || _feedbackTicks > ImpactTick) { Must(StrikeHidden && VisibleEffects(Player).SequenceEqual(marks), "yara ya da kanama erken göründü"); Tick(); }
        Must(!StrikeHidden && VisibleEffects(Player).SequenceEqual(Player.StatusEffects.Active), "temas karesinde görünmedi");
        Must(Player.StatusEffects.Has<RetroRpg.Core.Combat.BleedingEffect>(), "kurt pençesi kanatmadı, denetim boşa koştu");
        for (int i = 0; i < 2; i++) Tick();
        _timer.Stop();
        capture(name + "-temas");
        while (_modal != CombatModal.Report) Tick();
        Must(_report!.Note.Contains("YARA") && _report.Outcome.EndsWith("CAN"), "sonuç kartında yara ya da hasar yok: " + ReportTextForQa);
        capture(name + "-sonuc");
        SettleForQa();
        capture(name + "-sonra");
    }

    internal void AttackPageForQa(string name, Action<string> capture, bool swap)
    {
        SettleForQa();
        OpenModal(CombatModal.Attack);
        Must(_modalActions[_swapButton].Visible == swap, "yedek düğmesi");
        capture(name);
        CloseModal();
    }

    internal void SwapForQa(Action<int[]> dice, string name, Action<string> capture)
    {
        Weapon old = Player.EquippedWeapon!;
        Weapon? spare = Player.SpareWeapon;
        int turn = _turn, expected = Player.AttackWith(spare);
        dice([1]);
        OpenModal(CombatModal.Attack);
        _modalActions[_swapButton].OnClick();
        while (_beatTick < SupportImpact + 1) Tick();
        _timer.Stop();
        capture(name + "-gecis");
        SettleForQa();
        Must(Player.EquippedWeapon == spare && Player.Inventory.Items.Contains(old) && Player.AttackBonus == expected && _turn == turn + 1, "silah değişimi");
        capture(name + "-hazir");
    }

    internal void BandageForQa(Action<int[]> dice, string name, Action<string> capture)
    {
        int count = Player.Inventory.Items.OfType<Consumable>().Count(x => x.IsBandage), open = Player.Injuries.All.Count(x => x.Open);
        OpenBattleBag();
        SelectSupply(Array.FindIndex(_supplies, x => x.IsBandage));
        capture(name + "-canta");
        dice([1]);
        _modalActions[6].OnClick();
        while (_beatTick < SupportImpact + 2) Tick();
        _timer.Stop();
        capture(name + "-sarildi");
        SettleForQa();
        Must(Player.Injuries.All.Count(x => x.Open) == open - 1 && Player.Inventory.Items.OfType<Consumable>().Count(x => x.IsBandage) == count - 1, "sargı");
        OpenBattleBag();
        int next = Array.FindIndex(_supplies, x => x.IsBandage);
        if (next >= 0) { SelectSupply(next); Must(!_modalActions[6].Enabled, "gereksiz sargı kullanılabiliyor"); capture(name + "-gereksiz"); }
        CloseModal();
    }

    internal void EscapePageForQa(string name, Action<string> capture)
    {
        SettleForQa();
        OpenModal(CombatModal.Escape);
        capture(name);
        CloseModal();
    }

    internal void PowerPageForQa(string name, Action<string> capture)
    {
        SettleForQa();
        OpenModal(CombatModal.Power);
        capture(name);
        CloseModal();
    }

    internal void GuardForQa(Action<int[]> dice, string name, Action<string> capture)
    {
        dice([1]);
        Defend();
        while (_beatTick < SupportImpact + 1) Tick();
        _timer.Stop();
        Must(Player.DefenseBonus == 2 - Player.Injuries.Guard, "savunma");
        capture(name);
        SettleForQa();
    }
}
