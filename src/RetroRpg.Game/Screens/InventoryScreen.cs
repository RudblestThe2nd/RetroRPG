using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

internal sealed class InventoryScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly List<PixelButton> _slots = [];
    private readonly PixelButton _useButton;
    private readonly PixelButton _equipButton;
    private const int PageSize = 25;
    private readonly PixelButton _previous;
    private readonly PixelButton _next;
    private int _page;
    private int FirstItem => _page * PageSize;
    private int Pages => Math.Max(1, (Items.Count + PageSize - 1) / PageSize);
    private int _selected = -1;
    private string _message = "Bir eşya seç.";

    internal override bool SavesOnLeave => true;
    public InventoryScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        _previous = AddButton(new PixelButton(new Rectangle(378, 107, 88, 40), "GERİ", () => ChangePage(-1)) { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _next = AddButton(new PixelButton(new Rectangle(631, 107, 88, 40), "İLERİ", () => ChangePage(1)) { Skin = PixelButton.Medium, Font = UiTheme.Small });
        for (int i = 0; i < PageSize; i++)
        {
            int index = i;
            var button = new PixelButton(new Rectangle(389 + i % 5 * 63, 157 + i / 5 * 62, 54, 54), "", () => Select(FirstItem + index));
            _slots.Add(AddButton(button));
        }
        AddButton(new PixelButton(new Rectangle(69, 667, 140, 54), session.Camp.Night is null ? "HARİTAYA DÖN" : "KAMPA DÖN", () => Host.ShowMap()) { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _useButton = AddButton(new PixelButton(new Rectangle(243, 667, 140, 54), "KULLAN", UseSelected) { Skin = PixelButton.Medium });
        _equipButton = AddButton(new PixelButton(new Rectangle(417, 667, 146, 54), "KUŞAN", EquipSelected) { Skin = PixelButton.Medium });
        RefreshButtons();
    }

    private IReadOnlyList<Item> Items => _session.Player.Inventory.Items;

    private void ChangePage(int direction)
    {
        int next = _page + direction;
        if (next < 0 || next >= Pages) return;
        _page = next;
        _message = "Bir eşya seç.";
        Select(-1);
    }

    private void Select(int index)
    {
        _selected = index >= 0 && index < Items.Count ? index : -1;
        if (_selected >= 0) _page = index / PageSize;
        RefreshButtons();
        Invalidate();
    }

    internal void UseForQa() => UseSelected();
    internal void SelectFirstForQa() => Select(0);
    internal void SelectItemForQa(Item item) => Select(Items.ToList().IndexOf(item));

    private void RefreshButtons()
    {
        _page = Math.Min(_page, Pages - 1);
        _previous.Visible = _next.Visible = Pages > 1;
        _previous.Enabled = _page > 0;
        _next.Enabled = _page + 1 < Pages;
        for (int i = 0; i < _slots.Count; i++) _slots[i].Selected = FirstItem + i == _selected;
        Item? item = SelectedItem();
        _useButton.Enabled = item is Consumable && item.CanUse(_session.Player);
        _equipButton.Enabled = item is Weapon or Armor;
        _equipButton.Text = item is not null && _session.Player.Equipment.IsEquipped(item) ? "ÇIKAR" : "KUŞAN";
    }

    private Item? SelectedItem() => _selected >= 0 && _selected < Items.Count ? Items[_selected] : null;

    private void UseSelected()
    {
        if (SelectedItem() is not Consumable consumable || !consumable.CanUse(_session.Player)) return;
        int before = _session.Player.Health;
        Injury? open = consumable.IsBandage ? _session.Player.Injuries.Open : null;
        consumable.Use(_session.Player);
        _session.Player.Inventory.Remove(consumable);
        _message = open is not null && _session.Player.Injuries.At(open.Part) is { } bound
            ? $"{bound.Name}: {bound.Effect}.\n{bound.Remedy}." : $"{consumable.Name}: +{_session.Player.Health - before} CAN";
        _selected = -1;
        Host.Autosave();
        RefreshButtons();
        Invalidate();
    }

    private void EquipSelected()
    {
        if (SelectedItem() is not Item item) return;
        if (_session.Player.Equipment.IsEquipped(item))
        {
            _session.Player.Equipment.Unequip(item);
            _message = $"{item.Name} çıkarıldı.";
            Host.Autosave();
            RefreshButtons();
            Invalidate();
            return;
        }
        EquipmentSlot slot = item switch
        {
            Weapon weapon => weapon.Slot,
            Armor armor => armor.Slot,
            _ => EquipmentSlot.MainHand
        };
        if (!_session.Player.Equipment.CanEquip(item, slot)) return;
        _session.Player.Equipment.Equip(item, slot);
        _message = $"{item.Name} kuşanıldı.";
        Host.Autosave();
        RefreshButtons();
        Invalidate();
    }

    public override void HandleKey(Keys key)
    {
        if (key == Keys.Escape) Host.ShowMap();
        else if (key is Keys.Left or Keys.PageUp) ChangePage(-1);
        else if (key is Keys.Right or Keys.PageDown) ChangePage(1);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(CreationLayout.Balcony), CanvasRectangle);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(32, 16, 736, 72));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(44, 96, 300, 555));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(362, 96, 374, 387));
        string title = Pages > 1 ? $"ÇANTA {_page+1}/{Pages}" : "ÇANTA";
        UiTheme.DrawTextCentered(g, title, UiTheme.Heading, UiTheme.Gold, new(470, 104, 157, 45));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(362, 490, 374, 168));
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(44, 658, 692, 78));
        foreach (var slot in _slots)
            UiTheme.DrawPanel(g, Images, PanelStyle.Stone, slot.Bounds);
        UiTheme.DrawTextCentered(g, "ENVANTER VE EKİPMAN", UiTheme.Title, UiTheme.Gold, new Rectangle(160, 30, 480, 48));
        var player = _session.Player;
        UiTheme.DrawImageFit(g, Images.Get(CharacterArt.PortraitPath(player.Race.Id, player.Gender, _session.PortraitIndex)),
            new Rectangle(114, 110, 160, 160), trimEdges: true);
        UiTheme.DrawTextCentered(g, player.Name, UiTheme.Heading, UiTheme.Gold, new Rectangle(53, 273, 282, 44));

        EquipmentSlot[] equipmentSlots = [EquipmentSlot.Head, EquipmentSlot.Torso, EquipmentSlot.Feet, EquipmentSlot.Cloak,
            EquipmentSlot.Accessory, EquipmentSlot.MainHand, EquipmentSlot.OffHand, EquipmentSlot.Back, EquipmentSlot.StoryLayer];
        string[] labels = ["Baş", "Gövde", "Ayak", "Pelerin", "Aksesuar", "Silah", "Diğer el", "Sırt", "Yazgı"];
        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            var area = new Rectangle(68 + (i % 3) * 94, 324 + (i / 3) * 105, 64, 64);
            UiTheme.DrawPanel(g, Images, PanelStyle.Stone, area);
            Item? equipped = player.Equipment.Get(equipmentSlots[i]);
            if (equipped is not null) UiTheme.DrawImageFit(g, Images.Get(ItemIcon(equipped)), Rectangle.Inflate(area, -7, -7));
            UiTheme.DrawTextCentered(g, labels[i], UiTheme.Small, equipped is null ? UiTheme.Muted : UiTheme.Gold,
                new(area.X - 14, area.Bottom + 2, 92, 31));
        }

        for (int i = 0; i < PageSize && FirstItem+i < Items.Count; i++)
        {
            Rectangle area = Rectangle.Inflate(_slots[i].Bounds, -6, -6);
            Item item = Items[FirstItem+i];
            string icon = ItemIcon(item);
            UiTheme.DrawImageFit(g, Images.Get(icon), area);
            using var rarityPen = new Pen(RarityColor(item.Rarity), item.Rarity == ItemRarity.Common ? 1 : 3);
            g.DrawRectangle(rarityPen, Rectangle.Inflate(_slots[i].Bounds, -3, -3));
        }

        Item? selected = SelectedItem();
        string description = selected switch
        {
            null => _message,
            FatebreakerArmor armor => $"{armor.Name} · AC +{armor.ArmorBonus}\nHikâye katmanı; göğüs zırhını çıkarmaz. Kaderin Hükmü'nü kırar. Son direniş: {armor.LastStandCharges}",
            Weapon weapon => WeaponDescription(weapon),
            Armor armor => $"{LootGenerator.RarityLabel(armor.Rarity)} · {armor.Name}\nAC +{armor.ArmorBonus} · {CompareArmor(armor)}\nDeğer {armor.Value} · Ağırlık {armor.Weight:0.0}",
            Consumable { IsBandage: true } => $"{selected.Name}\nBir derin yarayı bağlar, kanamayı durdurur.\n"
                + (player.Injuries.Open is { } open ? $"Bağlanacak: {open.Name}" : "Şu anda bağlanacak derin yaran yok."),
            Consumable consumable => $"{LootGenerator.RarityLabel(consumable.Rarity)} · {consumable.Name}\n+{consumable.Healing} CAN yeniler."
                + (consumable.CuresStatusId is null ? "" : " Zehri temizler.")
                + $"\nDeğer {consumable.Value} · Ağırlık {consumable.Weight:0.0}",
            _ => $"{LootGenerator.RarityLabel(selected.Rarity)} · {selected.Name}\nDeğer: {selected.Value} altın · Ağırlık: {selected.Weight:0.0}"
        };
        if (selected is not null && _session.Justice.CaseOf(selected) is { } theft)
            description = $"ÇALINTI · {StreetTalk.People[theft.Victim].Person.Name}\n" + description;
        Color descriptionColor = selected is null ? UiTheme.Text : RarityColor(selected.Rarity);
        UiTheme.DrawWrapped(g, description, UiTheme.Small, descriptionColor, new Rectangle(377, 503, 345, 148));
        UiTheme.DrawTextCentered(g, $"ALTIN {player.Gold}", UiTheme.Body, UiTheme.Gold, new Rectangle(580, 670, 146, 26));
        UiTheme.DrawTextCentered(g, $"AĞIRLIK {player.Inventory.TotalWeight:0.0}", UiTheme.Small, UiTheme.Text, new Rectangle(580, 698, 146, 24));
    }

    private string WeaponDescription(Weapon weapon)
    {
        Weapon? equipped = _session.Player.EquippedWeapon;
        string comparison = equipped is null ? "" : ReferenceEquals(equipped, weapon) ? " · kuşanılı"
            : $" · fark: zar {weapon.DamageDie - equipped.DamageDie:+#;-#;0}, bonus {weapon.DamageBonus - equipped.DamageBonus:+#;-#;0}";
        return $"{LootGenerator.RarityLabel(weapon.Rarity)} · {weapon.Name}\nHASAR d{weapon.DamageDie} · BONUS +{weapon.EnhancementBonus}{comparison}\n{weapon.Technique.Name}: {weapon.Technique.Description}\n{MasteryDescription(weapon)}"
            + (_session.Player.Injuries.Hindering(weapon) is { } wound ? $"{wound.Name}: isabet −{wound.Penalty}" : "");
    }

    // Silahın ailesi, oyuncunun seviyesi ve o seviyenin hedefe bağlı avantajı.
    private string MasteryDescription(Weapon weapon)
    {
        if (WeaponFamilyCatalog.Of(weapon) is not { } family) return "Bu silahın ustalığı yok.\n";
        WeaponMastery mastery = _session.Player.Mastery;
        MasteryRank rank = mastery.Rank(family);
        string progress = mastery.Next(family) is int next ? $" {mastery.Points(family)}/{next}" : "";
        string edge = rank == MasteryRank.Novice ? "" : $"{family.PerkText(MasteryRank.Apprentice)}{(rank >= MasteryRank.Skilled ? $", hasar +{family.EdgeDamage}" : "")}\n";
        return $"Aile: {family.Name} · {WeaponMastery.RankName(rank)}{progress}\n{edge}";
    }

    private string CompareArmor(Armor armor)
    {
        Armor? equipped = _session.Player.Equipment.Get(armor.Slot) as Armor;
        if (equipped is null) return "Yuva boş.";
        if (ReferenceEquals(equipped, armor)) return "Kuşanıldı.";
        return $"Kuşanılana göre AC {armor.ArmorBonus - equipped.ArmorBonus:+#;-#;0}.";
    }

    internal static Color RarityColor(ItemRarity rarity) => rarity switch
    {
        ItemRarity.Uncommon => Color.FromArgb(90, 220, 110),
        ItemRarity.Rare => Color.FromArgb(80, 155, 255),
        ItemRarity.Epic => Color.FromArgb(190, 90, 255),
        ItemRarity.Legendary => Color.FromArgb(255, 176, 45),
        _ => UiTheme.Text
    };

    internal static string ItemIcon(Item item) => item switch
    {
        Weapon weapon => weapon.AssetId switch
        {
            "dagger" => "items/item-pack-01/icons/weapons/06-rogue-dagger.png",
            "rapier" => "items/item-pack-01/icons/weapons/05-rapier.png",
            "mace" => "items/item-pack-01/icons/weapons/10-iron-mace.png",
            "warhammer" => "items/item-pack-01/icons/weapons/11-warhammer.png",
            "light-crossbow" => "items/item-pack-01/icons/weapons/15-crossbow.png",
            _ => "items/item-pack-01/icons/weapons/03-greatsword.png"
        },
        FatebreakerArmor => "items/item-pack-01/icons/armor/25-fatebreaker-armor-v1.png",
        QuestItem { QuestKey: RetroRpg.Core.World.Factions.CrateKey } => "items/item-pack-02/icons/camp-tools/23-alchemy-kit.png",
        Armor { Name: RetroRpg.Core.World.Factions.HookName } => "items/item-pack-02/icons/quest-relics/06-dragon-scale.png",
        QuestItem { QuestKey: "post:letter" } => "items/item-pack-02/icons/quest-relics/21-sealed-letter.png",
        Armor { Name: "Kuryenin Pelerini" } => "items/item-pack-01/icons/armor/19-red-travel-cloak.png",
        Armor { Name: "Rüzgâr Çizmeleri" } => "items/item-pack-01/icons/armor/16-ranger-boots.png",
        Armor { Name: "Şafak Feneri" } => "items/item-pack-02/icons/camp-tools/14-lantern.png",
        Armor { Name: "Paşa'nın Mührü" } => "items/item-pack-02/icons/quest-relics/03-royal-seal.png",
        Armor { Name: "Rhea'nın Düğümü" } => "items/item-pack-02/icons/camp-tools/18-climbing-rope.png",
        Armor { Name: "Köz Aynası" } => "items/item-pack-02/icons/quest-relics/15-cursed-mirror.png",
        Armor armor when armor.Slot == EquipmentSlot.Head => "items/item-pack-01/icons/armor/02-iron-helmet.png",
        Armor => "items/item-pack-01/icons/armor/08-chainmail-shirt.png",
        Consumable consumable when consumable.Name.Contains("Azık", StringComparison.OrdinalIgnoreCase) ||
            consumable.Name.Contains("Azığ", StringComparison.OrdinalIgnoreCase) => "items/item-pack-01/icons/consumables-loot/12-ration-bag.png",
        Consumable consumable when consumable.Name.Contains("Panzehir", StringComparison.OrdinalIgnoreCase) => "items/item-pack-01/icons/consumables-loot/03-antidote.png",
        Consumable { IsBandage: true } => "items/item-pack-02/icons/materials/09-linen-cloth.png",
        Consumable { Name: "Yabani Bal" } => "items/item-pack-02/icons/materials/20-tree-resin.png",
        Consumable { Name: "Şifalı Ot" } => "items/item-pack-01/icons/consumables-loot/18-healing-herbs.png",
        Consumable { Name: RetroRpg.Core.World.Camp.MealName } => "items/item-pack-01/icons/consumables-loot/09-meat-ration.png",
        Consumable dish when RetroRpg.Core.World.CampData.Current.Places.Values.Any(x => x.Recipe.Name == dish.Name) => "items/item-pack-02/icons/camp-tools/05-iron-skillet.png",
        Consumable => "items/item-pack-01/icons/consumables-loot/01-health-potion.png",
        Valuable { Name: "Kararmış İnci" } => "items/item-pack-02/icons/quest-relics/13-storm-pearl.png",
        Valuable { Name: "Boyalı Koşum Tokası" } => "items/item-pack-01/icons/armor/22-utility-belt.png",
        Valuable { Name: "Örme Köprü İpi" } => "items/item-pack-02/icons/materials/21-hemp-rope.png",
        Valuable { Name: "Baharat Kutusu" } => "items/item-pack-02/icons/materials/19-salt-pouch.png",
        Valuable { Name: "Kobalt Cam Külçesi" } => "items/item-pack-01/icons/consumables-loot/21-sapphire.png",
        Valuable { Name: "Mektup Bıçağı" or "Sedef Saplı Bıçak" } => "items/item-pack-01/icons/weapons/06-rogue-dagger.png",
        Valuable { Name: "Gümüş Yüksük" } => "items/item-pack-01/icons/armor/24-gold-signet-ring.png",
        Valuable { Name: "Kurşun Mühür Kalıbı" } => "items/item-pack-02/icons/quest-relics/03-royal-seal.png",
        Valuable { Name: "Pirinç Pergel" } => "items/item-pack-02/icons/camp-tools/16-compass.png",
        Valuable => "items/item-pack-02/icons/materials/22-brass-parts.png",
        QuestItem quest when quest.QuestKey.Contains("torch", StringComparison.OrdinalIgnoreCase) => "items/item-pack-01/icons/weapons/23-adventurer-torch.png",
        QuestItem quest when quest.QuestKey.Contains("lockpick", StringComparison.OrdinalIgnoreCase) => "items/item-pack-01/icons/consumables-loot/16-lockpick-tools.png",
        QuestItem { QuestKey: "story:black-map" or "story:frontier-map" } => "items/item-pack-02/icons/quest-relics/24-world-map-fragment.png",
        QuestItem { QuestKey: "story:waystone-root" } => "items/item-pack-02/icons/quest-relics/18-forest-seed.png",
        QuestItem { QuestKey: "story:waystone-sky" } => "items/item-pack-02/icons/quest-relics/13-storm-pearl.png",
        QuestItem { QuestKey: "story:waystone-sun" } => "items/item-pack-02/icons/quest-relics/09-sun-medallion.png",
        _ => "items/item-pack-02/icons/quest-relics/04-ancient-tablet.png"
    };
}
