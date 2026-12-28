using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Yolda çıkan karşılaşma: zar penceresi, pusuyu fark etme ve savaştan sonra süren yolculuk.
// Karşılaşmanın çıkıp çıkmayacağına ve zarın sonucuna Core/World/RoadEncounters karar verir.
internal sealed partial class MapScreen
{
    private const int RollTicks = 20;
    private (HexTile Tile, D20Roll Roll)? _meeting;
    private int _rollTicks;
    private long _pressedAt;
    // 20 atınca görülen pusu. Seçim yapılana kadar yürüyüş durur.
    private (HexTile Tile, EnemyDefinition[] Enemies)? _ambush;

    // Yeni bir altıgene girildi. Yol kesildiyse true döner.
    private bool MeetOnRoad(int node, bool end)
    {
        switch (_session.Road.Enter(node, end))
        {
            case RoadMeeting.Hunter:
                KeepGoal();
                StopTravel();
                Host.Autosave();
                Host.ShowHunter();
                return true;
            case RoadMeeting.Enemies:
                OpenRoll(_session.Map.Get(_session.CurrentHex)!, _session.Road.Roll());
                return true;
            default:
                return false;
        }
    }

    // Karşılaşma bitince aynı hedefe yürünür. Oyuncu DUR dediyse yolculuk orada biter.
    private void KeepGoal()
    {
        if (_stopping) _session.Road.Stop(_target);
        else _session.Road.Interrupt(_target, _plan?.Rough == true);
    }

    // Savaştan ya da avcıdan dönünce yolculuk kendiliğinden sürer. Kısa bekleme, DUR demeye zaman bırakır.
    private void ResumeTravel()
    {
        if (_session.Road.TakeResume() is not { } trip) return;
        if (trip.Goal == _session.RoadNode) { FinishRoute(); return; }
        SelectRoute(trip.Goal);
        // Bu arada yol kapandıysa yeni rota kartı görünür, karar oyuncunundur.
        if (_route.Count > 1 && (trip.Rough || _plan is { Rough: false })) StartWalk(1.2f);
    }

    private void OpenRoll(HexTile tile, D20Roll roll)
    {
        _meeting = (tile, roll);
        _rollTicks = RollTicks;
        _travelTimer.Interval = 80;
        _rollButton.Visible = false;
        ModalOpen = true;
        Invalidate();
    }

    // Zar döner, durunca sonuç oyuncu geçene kadar ekranda kalır.
    private void RollTick()
    {
        if (_rollTicks > 0) _rollTicks--;
        if (_rollTicks == 0) LandRoll();
        Invalidate();
    }

    private void LandRoll()
    {
        _rollTicks = 0;
        _travelTimer.Stop();
        _rollButton.Visible = true;
        Invalidate();
    }

    // Boş yere tıklamak ve Enter: dönen zar durur, duran sonuç geçer.
    protected override bool PressOn()
    {
        if (_meeting is null) return false;
        // Zarı durduran çift tıklama, sonucu okunmadan kapatmasın.
        if (_rollTicks > 0)
        {
            _pressedAt = Environment.TickCount64;
            LandRoll();
        }
        else if (Environment.TickCount64 - _pressedAt > 400) CloseRoll();
        return true;
    }

    private void CloseRoll()
    {
        var (tile, roll) = _meeting!.Value;
        _meeting = null;
        ModalOpen = _rollButton.Visible = false;
        _travelTimer.Interval = 15;
        switch (RoadEncounters.Outcome(roll))
        {
            case RoadOutcome.Spotted:
                _ambush = (tile, CombatScreen.OnRoad(Host, tile, _session.Player.Level).Select(x => x.Enemy).ToArray());
                ShowAmbush(true);
                break;
            case RoadOutcome.Caught:
                KeepGoal();
                StopTravel();
                Host.ShowCombat(tile);
                break;
            default:
                WalkOn();
                break;
        }
    }

    // Karşılaşmadan savaşsız çıkıldı, yürüyüş kaldığı noktadan sürer.
    private void WalkOn()
    {
        if (_walk is null) return;
        if (_walk.Finished) { FinishRoute(); return; }
        if (_stopping) { StopHere(); return; }
        _clock.Restart();
        _travelTimer.Start();
        Invalidate();
    }

    private void DrawRoll(Graphics g)
    {
        var (_, roll) = _meeting!.Value;
        bool landed = _rollTicks == 0;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(190, 150, 420, 470));
        UiTheme.DrawTextCentered(g, "YOLDA BİRİ VAR", UiTheme.Title, UiTheme.Gold, new(200, 166, 400, 44));
        RollingD20.Draw(g, new(320, 212, 160, 160), roll.RawValue, _rollTicks, RollTicks);
        UiTheme.DrawTextCentered(g, $"d20 {Signed(roll.Bonus)}  ·  ZORLUK {RoadEncounters.Dc}", UiTheme.Body, UiTheme.Text, new(204, 376, 392, 30));
        UiTheme.DrawTextCentered(g, string.Join("  ·  ", _session.Road.Bonuses.Select(x => $"{x.Name} {Signed(x.Value)}")), UiTheme.Small, UiTheme.Muted, new(204, 406, 392, 24));
        if (!landed)
        {
            UiTheme.DrawTextCentered(g, "ZAR ATILIYOR...", UiTheme.Heading, UiTheme.Gold, new(204, 440, 392, 34));
            return;
        }
        (string title, string text, Color color) = RoadEncounters.Outcome(roll) switch
        {
            RoadOutcome.Spotted => ("DOĞAL 20", "Onları sen önce gördün.", UiTheme.Gold),
            RoadOutcome.Avoided => ($"SONUÇ {roll.Total}  ·  ATLATTIN", "Görünmeden yanlarından geçtin. Yolculuk sürüyor.", UiTheme.Success),
            _ => ($"SONUÇ {roll.Total}  ·  BASKIN", "Yolunu kestiler. Savaştan sonra yolculuk sürecek.", UiTheme.Danger)
        };
        UiTheme.DrawTextCentered(g, title, UiTheme.Heading, color, new(204, 436, 392, 34));
        UiTheme.DrawWrappedCentered(g, text, UiTheme.Small, UiTheme.Text, new(214, 472, 372, 58));
    }

    private static string Signed(int bonus) => bonus >= 0 ? $"+ {bonus}" : $"− {-bonus}";

    private void ShowAmbush(bool open)
    {
        ModalOpen = _ambushAttack.Visible = _ambushPass.Visible = open;
        Invalidate();
    }

    private void AttackAmbush()
    {
        HexTile tile = _ambush!.Value.Tile;
        _ambush = null;
        ShowAmbush(false);
        KeepGoal();
        StopTravel();
        Host.ShowCombat(tile, ambush: true);
    }

    // Yakalanmadan yoluna devam eder.
    private void PassAmbush()
    {
        _ambush = null;
        ShowAmbush(false);
        ShowMessage("Pusunun yanından sessizce geçtin.");
        WalkOn();
    }

    private void DrawAmbush(Graphics g)
    {
        var enemies = _ambush!.Value.Enemies;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(80, 148, 640, 506));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(100, 166, 600, 64));
        UiTheme.DrawTextCentered(g, "PUSUYU FARK ETTİN", UiTheme.Title, UiTheme.Gold, new(110, 172, 580, 50));
        string who = enemies.Length == 1 ? "pusuya yatmış bir düşman" : $"pusuya yatmış {enemies.Length} düşman";
        UiTheme.DrawWrappedCentered(g, $"Doğal 20! Yoldan geçerken {who} gördün. {(enemies.Length == 1 ? "O seni" : "Onlar seni")} görmedi. Karşı saldırı yapmak ister misin?",
            UiTheme.Body, UiTheme.Text, new(112, 238, 576, 74));
        for (int i = 0; i < enemies.Length; i++)
        {
            var card = new Rectangle(400 - enemies.Length * 95 + i * 190 + 8, 316, 174, 176);
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, card);
            UiTheme.DrawImageFit(g, Images.Get(Host.Enemies.SpritePath(enemies[i], "idle"), trim: true), new(card.X + 14, card.Y + 10, 146, 118));
            UiTheme.DrawWrappedFit(g, enemies[i].Name, UiTheme.Body, UiTheme.Small, UiTheme.Gold, new(card.X + 6, card.Y + 130, 162, 42));
        }
        UiTheme.DrawTextCentered(g, $"İlk sıra senin · ilk saldırına isabet +{BattleSpot.AmbushHit}, hasar +{BattleSpot.AmbushDamage}", UiTheme.Body, UiTheme.Success, new(100, 504, 600, 30));
        UiTheme.DrawTextCentered(g, "Geçersen kimse seni fark etmez, yolculuk sürer.", UiTheme.Small, UiTheme.Text, new(100, 534, 600, 26));
    }

    // ---- Denetim ----
    // Yürürken gerçek zar penceresini verilen yüzle açar.
    internal void OpenRollForQa(HexTile tile, int raw)
    {
        OpenRoll(tile, new D20Roll(raw, _session.Road.Roll().Bonus));
        _travelTimer.Stop();
    }
    internal void RollTicksForQa(int ticks)
    {
        for (int i = 0; i < ticks && _rollTicks > 0; i++) RollTick();
    }
    internal bool RollOpen => _meeting is not null;
    internal bool RollWaiting => _meeting is not null && _rollTicks == 0;
    internal RoadOutcome RollOutcomeForQa => RoadEncounters.Outcome(_meeting!.Value.Roll);
    internal bool AmbushOpen => _ambush is not null;
    internal string[] AmbushNamesForQa => _ambush!.Value.Enemies.Select(x => x.Name).ToArray();
}
