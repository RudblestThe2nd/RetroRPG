using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

internal sealed partial class CombatScreen
{
    private static readonly Rectangle BagPanel = new(50, 30, 700, 720);
    private readonly PixelButton[] _bagSlots = new PixelButton[16];
    private PixelButton _previousBagPage = null!, _nextBagPage = null!;
    private Consumable[] _supplies = [];
    private int _selectedSupply;
    private string? _usedItemIcon;
    private Consumable? SelectedSupply => _supplies.ElementAtOrDefault(_selectedSupply);
    private int BagPage => _selectedSupply / _bagSlots.Length;

    private void BuildBagButtons()
    {
        for (int i = 0; i < _bagSlots.Length; i++)
        {
            int slot = i;
            var area = new Rectangle(123 + i%4*85, 195 + i/4*88, 75, 76);
            var button = new PixelButton(area, "", () => SelectSupply(BagPage*16 + slot)) { Visible = false };
            _bagSlots[i] = AddModalButton(button);
            _modalActions.Add(button);
        }
        _swapButton = _modalActions.Count;
        AddModal("", new(210, 540, 180, 60), SwapWeapon);
        _previousBagPage = AddModal("‹", new(507, 542, 54, 46), () => SelectSupply((BagPage-1)*16));
        _nextBagPage = AddModal("›", new(602, 542, 54, 46), () => SelectSupply((BagPage+1)*16));
    }

    // Yaranın zorladığı silah kilitlenmez. Çantadaki engelsiz silaha geçmek bir tur sürer.
    private string SwapLabel()
    {
        Weapon? spare = Player.SpareWeapon;
        int hit = Player.AttackWith(spare) + Player.StatusEffects.AttackModifier + StoryAttackBonus;
        int bonus = Math.Max(0, Player.DamageWith(spare) + Player.StatusEffects.DamageModifier + StoryDamageBonus);
        int needed = Math.Clamp(CombatService.Forecast(Player, _enemy, 0, 4).ArmorClass - hit, 2, 20);
        return $"{(spare is null ? "SİLAHI BIRAK" : "YEDEK SİLAH")} · 1 TUR\nİSABET {needed}+ · HASAR {Math.Max(1, 1 + bonus)}-{(spare?.DamageDie ?? Player.Mastery.FistDie) + bonus}";
    }

    private void SwapWeapon()
    {
        if (_modal != CombatModal.Attack || Player.EquippedWeapon is not { } old || Player.Injuries.Weapon(old) == 0) return;
        Weapon? spare = Player.SpareWeapon;
        _usedItemIcon = InventoryScreen.ItemIcon(spare ?? old);
        _swapping = true;
        PlayBeat(CombatBeat.UseItem, FinishSupportTurn, () =>
        {
            Player.Equipment.Unequip(old);
            _arts.DropAim();
            if (spare is not null) Player.Equipment.Equip(spare, spare.Slot);
            ReportSupport(spare?.Name ?? "Çıplak el", "HAZIR", CombatSound.Block);
        });
    }

    private void OpenBattleBag()
    {
        _supplies = Hero.Inventory.Items.OfType<Consumable>().ToArray();
        _selectedSupply = 0;
        OpenModal(CombatModal.Inventory);
    }

    private void SelectSupply(int index)
    {
        if ((uint)index >= (uint)_supplies.Length) return;
        _selectedSupply = index;
        ConfigureModalButtons();
    }

    private void ConfigureBagButtons()
    {
        for (int i=0; i<_bagSlots.Length; i++)
        {
            int index = BagPage*_bagSlots.Length + i;
            _bagSlots[i].Visible = index < _supplies.Length;
            _bagSlots[i].Selected = index == _selectedSupply;
        }
        _previousBagPage.Visible = _nextBagPage.Visible = _supplies.Length > _bagSlots.Length;
        _previousBagPage.Enabled = BagPage > 0;
        _nextBagPage.Enabled = (BagPage+1)*_bagSlots.Length < _supplies.Length;
    }

    private void DrawBattleBag(Graphics g)
    {
        UiTheme.DrawTextCentered(g,"SAVAŞ ÇANTASI",UiTheme.Title,UiTheme.Gold,new(170,103,460,49));
        for (int i=0; i<_bagSlots.Length; i++)
        {
            if (!_bagSlots[i].Visible) continue;
            var item = _supplies[BagPage*_bagSlots.Length + i];
            UiTheme.DrawImageFit(g,Images.Get(InventoryScreen.ItemIcon(item)),Rectangle.Inflate(_bagSlots[i].Bounds,-8,-8));
        }
        if (SelectedSupply is { } selected)
        {
            UiTheme.DrawImageFit(g,Images.Get(InventoryScreen.ItemIcon(selected)),new(518,206,123,128));
            UiTheme.DrawWrappedCentered(g,selected.Name,UiTheme.Heading,UiTheme.Text,new(484,369,187,78));
            if (selected.IsBandage)
            {
                UiTheme.DrawTextCentered(g,Aid.Injuries.Open is { } wound ? $"Derin {wound.Region.ToLower(Turkish)} sarılır" : "Derin yaran yok",
                    UiTheme.Small,Aid.Injuries.Open is null ? UiTheme.Muted : UiTheme.Success,new(512,467,160,30));
                UiTheme.DrawTextCentered(g,"Kanama durur",UiTheme.Small,
                    Aid.StatusEffects.Has<RetroRpg.Core.Combat.BleedingEffect>() ? UiTheme.Success : UiTheme.Muted,new(512,507,160,29));
            }
            else UiTheme.DrawTextCentered(g,$"+{selected.Healing} CAN",UiTheme.Body,UiTheme.Success,new(516,467,152,30));
            if (selected.CuresStatusId == "poison")
                UiTheme.DrawTextCentered(g,"Zehri giderir",UiTheme.Small,UiTheme.Text,new(512,507,160,29));
        }
        else UiTheme.DrawWrappedCentered(g,"Kullanılabilir eşya yok.",UiTheme.Body,UiTheme.Muted,new(485,368,180,80));
        int pages = Math.Max(1,(_supplies.Length+15)/16);
        UiTheme.DrawTextCentered(g,$"{BagPage+1} / {pages}",UiTheme.Body,UiTheme.Text,new(315,624,170,47));
    }

    private void UseSelectedItem()
    {
        if (_modal != CombatModal.Inventory || SelectedSupply is not { } item || !item.CanUse(Aid)) return;
        _usedItemIcon = InventoryScreen.ItemIcon(item);
        _swapping = false;
        PlayBeat(CombatBeat.UseItem, FinishSupportTurn, () =>
        {
            if (!Hero.Inventory.Remove(item)) return;
            FaceAid();
            int before = Player.Health;
            bool cured = Player.StatusEffects.Active.Any(effect => effect.Id == item.CuresStatusId);
            Injury? open = item.IsBandage ? Player.Injuries.Open : null;
            item.Use(Player);
            if (open is not null && cured) AddLog("KANAMA DURDU");
            string result = open is not null ? $"{open.Region.ToUpper(Turkish)} SARILDI" : item.IsBandage ? "KANAMA DURDU"
                : $"+{Player.Health-before} CAN";
            if (cured && !item.IsBandage) result += " · ZEHİR GİTTİ";
            ReportSupport(item.Name,result,CombatSound.Heal);
        });
    }
}
