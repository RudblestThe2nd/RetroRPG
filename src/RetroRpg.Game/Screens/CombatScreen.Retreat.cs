using RetroRpg.Core.Combat;

namespace RetroRpg.Game.Screens;

internal sealed partial class CombatScreen
{
    internal void WinHunterForQa(Action<string> capture)
    {
        bool capturedAttack = false;
        void Settle()
        {
            for (int i = 0; i < 500 && _modal != CombatModal.Victory && StepForQa(); i++)
            {
                if (!capturedAttack && !_feedbackFromPlayer && _feedbackTicks == ImpactTick)
                {
                    capture("43a-avci-saldiri");
                    capturedAttack = true;
                }
            }
        }
        for (int turn = 0; turn < 3 && _modal != CombatModal.Victory; turn++)
        {
            OpenAttackForQa();
            ChooseAttack("NORMAL SALDIRI", 0, Player.DamageDie, 0);
            Settle();
            CompletePlayerResolution();
            Settle();
        }
        if (_modal != CombatModal.Victory || _enemy.Health > 0 || _victoryGold != 0)
            throw new InvalidOperationException($"Avcı: {_modal} can {_enemy.Health} altın {_victoryGold} tur {_turn} hasar {_lastDamage}, timer {_timer.Enabled}, zar {_lastRoll}.");
        capture("43b-avci-zafer");
        LeaveAfterVictory();
    }

    // Kamp baskını gerçek vuruşlarla biter, sonra oyuncunun bastığı aynı düğmeyle kampa dönülür.
    internal void WinRaidForQa(Action<string> capture)
    {
        void Settle() { for (int i = 0; i < 500 && _modal != CombatModal.Victory && StepForQa(); i++) { } }
        Settle();
        capture("50-baskin");
        for (int turn = 0; turn < 12 && _modal != CombatModal.Victory; turn++)
        {
            OpenAttackForQa();
            ChooseAttack("NORMAL SALDIRI", 0, Player.DamageDie, 0);
            Settle();
            CompletePlayerResolution();
            Settle();
        }
        if (_modal != CombatModal.Victory) throw new InvalidOperationException($"Baskın bitmedi: {_modal}, düşman {_enemy.Health}, can {Player.Health}.");
        capture("50b-baskin-zafer");
        LeaveAfterVictory();
    }

    internal int FrightenedForQa => _members.Count(m => m.Npc.Behavior is FrightenedBehavior);

    // Oyuncu yalnız savunur. Ürken haydutlar oyuncu vurmadan çekilir. Savaş kazanılmadığı için ödül yoktur.
    internal void CheckRetreat(Action<string> capture)
    {
        if (FrightenedForQa != _members.Length) throw new InvalidOperationException("Haydut ürkmedi.");
        void Settle()
        {
            for (int i = 0; i < 600 && _modal != CombatModal.Victory && StepForQa(); i++) { }
        }
        Settle();
        capture("retreat-01");
        int gold = Player.Gold;
        for (int turn = 0; turn < 4 && _modal != CombatModal.Victory; turn++) { Defend(); Settle(); }
        if (_modal != CombatModal.Victory || _members.Any(m => !m.Fled) || Player.Gold != gold || _victoryExperience != 0 || _loot is not null)
            throw new InvalidOperationException("Geri çekilme tamamlanmadı.");
        capture("retreat-02");
    }
}
