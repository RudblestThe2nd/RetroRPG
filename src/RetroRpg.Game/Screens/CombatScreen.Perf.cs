using RetroRpg.Core.Combat;

namespace RetroRpg.Game.Screens;

// --perf-battle: savaş karesinin parçalarını ayrı ayrı ölçer ve aynı anı iki sürümde birebir karşılaştırılacak biçimde kurar.
internal sealed partial class CombatScreen
{
    private int? _airTickForQa;
    // Yağış ve sis gerçek saatle akar. Denetim aynı kareyi iki kez istediğinde sayıyı kendisi verir.
    private int AirTick => _airTickForQa ?? (int)(Environment.TickCount64 / 90 % 10000000);

    internal void FreezeForQa(int air, int visual) { _visualTimer.Stop(); _timer.Stop(); _flashTimer.Stop(); _airTickForQa = air; _visualFrame = visual; }
    internal void ThawForQa() { _airTickForQa = null; _visualTimer.Start(); }

    // Vuruşlar ve düşman sırası gerçek oyundaki gibi bir adım ilerler. Savaş bitince false döner.
    internal bool AdvanceForQa()
    {
        if (IsDisposed || _modal is CombatModal.Victory or CombatModal.FateStrike) return false;
        if (Reporting) { ContinueReport(); return true; }
        if (_timer.Enabled || _beat != CombatBeat.None || Rolling || _feedbackTicks > 0) { Tick(); return true; }
        foreach (var member in _party) member.Body.Heal(member.Body.MaxHealth);
        if (_modal != CombatModal.None) { CloseModal(); return true; }
        if (!_actions[0].Enabled) return false;
        PickReachableForQa();
        AttackForQa();
        return true;
    }

    internal string StuckForQa => $"{_modal}, tur {_turn}, sıra {_side}, düşman {_acting}, {string.Join(" ", _actions.Select(x => x.Enabled))}, can {Player.Health}, hedef {_enemy.Health}, kapalı {IsDisposed}";

    internal void PartsForQa(Graphics g, Action<string, Action> time)
    {
        var state = g.Save();
        g.SetClip(CanvasRectangle);
        UiTheme.Prepare(g);
        time("çerçeve resmi", () => DrawFrame(g));
        time("sahnenin tamamı", () => DrawScene(g));
        time("  hava · arka", () => WeatherArt.Back(g, Scene, _air, AirTick));
        time("  hava · ön", () => WeatherArt.Front(g, Images, Scene, _air, AirTick));
        time("  oyuncu gövdesi", () => UiTheme.DrawPixelatedSprite(g, Skin(CharacterArt.FramePath(Host, Player.Race.Id, Player.Gender, Core.Common.CharacterAnimation.Idle, Core.Common.Direction.East)), AllyBounds(_side), 4));
        time("  düşman gövdesi", () => DrawEnemyBody(g, "idle", FocusSlot, SlotBounds(FocusSlot)));
        time("oyuncu paneli", () => DrawPlayerPanel(g));
        time("sıra şeridi", () => DrawInitiative(g));
        time("düşman paneli", () => DrawEnemyPanel(g));
        time("günlük ve zar", () => DrawLog(g));
        g.Restore(state);
    }
}
