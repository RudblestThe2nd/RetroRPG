using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

internal sealed class CharacterRecordScreen : GameScreen
{
    private readonly GameSession _session;
    private enum Page { Past, Wounds, Mastery, Belief }
    private readonly PixelButton _pastOrWounds, _masteryButton, _faithButton, _renounce;
    private bool _sure;
    private readonly List<PixelButton> _families = [];
    private Page _page;
    private WeaponFamily _family;

    internal override bool SavesOnLeave => true;
    public CharacterRecordScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        AddButton(new PixelButton(new Rectangle(54, 710, 164, 56), session.Camp.Night is null ? "HARİTAYA DÖN" : "KAMPA DÖN", () => Host.ShowMap()) { Skin = PixelButton.MedievalLarge });
        _pastOrWounds = AddButton(new PixelButton(new Rectangle(230, 710, 164, 56), "", () => Show(_page == Page.Past)) { Skin = PixelButton.MedievalLarge });
        _masteryButton = AddButton(new PixelButton(new Rectangle(406, 710, 164, 56), "", () => { if (_page == Page.Mastery) Show(false); else ShowMastery(); }) { Skin = PixelButton.MedievalLarge });
        _faithButton = AddButton(new PixelButton(new Rectangle(582, 710, 164, 56), "", () => { if (_page == Page.Belief) Show(false); else ShowFaith(); }) { Skin = PixelButton.MedievalLarge });
        _renounce = AddButton(new PixelButton(new Rectangle(388, 640, 338, 42), "", Renounce) { Skin = PixelButton.Medium, Font = UiTheme.Small, Visible = false });
        for (int i = 0; i < WeaponFamilyCatalog.All.Count; i++)
        {
            WeaponFamily family = WeaponFamilyCatalog.All[i];
            _families.Add(AddButton(new PixelButton(FamilyRow(i), "", () => ShowMastery(family)) { Visible = false }));
        }
        // Eldeki silahın ailesi önce açılır.
        _family = WeaponFamilyCatalog.Of(session.Player.EquippedWeapon) ?? WeaponFamilyCatalog.Unarmed;
        Show(session.Player.Injuries.Any);
    }

    private static Rectangle FamilyRow(int index) => new(64, 146 + index * 78, 286, 72);

    internal void Show(bool wounds) => Open(wounds ? Page.Wounds : Page.Past);
    internal void ShowMastery(WeaponFamily? family = null)
    {
        if (family is not null) _family = family;
        Open(Page.Mastery);
    }

    internal void ShowFaith() => Open(Page.Belief);
    // İlk basış sorar, ikincisi bırakır.
    private void Renounce()
    {
        if (!_sure) { _sure = true; _renounce.Text = "EMİNİM · KUTSAMA VE GÖLGE KALKAR"; Invalidate(); return; }
        RetroRpg.Core.World.Faith.Leave(_session);
        Host.Autosave();
        ShowFaith();
    }

    private void Open(Page page)
    {
        _page = page;
        _sure = false;
        _faithButton.Text = page == Page.Belief ? "KARAKTER" : "İNANÇ";
        _renounce.Text = "İNANCIMI BIRAK";
        _renounce.Visible = page == Page.Belief && RetroRpg.Core.World.Faith.Current(_session) != "";
        _pastOrWounds.Text = page == Page.Past ? "YARALAR" : "GEÇMİŞ";
        _masteryButton.Text = page == Page.Mastery ? "KARAKTER" : "USTALIK";
        foreach (PixelButton row in _families) row.Visible = page == Page.Mastery;
        Invalidate();
    }

    public override void HandleKey(Keys key) { if (key == Keys.Escape) Host.ShowMap(); }

    protected override void Draw(Graphics g)
    {
        var player = _session.Player;
        UiTheme.DrawImage(g, Images.Get(CreationLayout.Balcony), CanvasRectangle);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(54, 53, 692, 69));
        UiTheme.DrawTextCentered(g, _page == Page.Mastery ? "SİLAH USTALIĞI" : _page == Page.Belief ? "İNANÇ" : "KARAKTER", UiTheme.Title, UiTheme.Gold, new(60, 55, 680, 65));
        if (_page == Page.Belief) { FaithPageArt.Draw(g, Images, _session); return; }
        FaithPageArt.Badge(g, _session);
        if (_page == Page.Mastery) { DrawMastery(g, player); return; }
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(54, 135, 250, 393));
        UiTheme.DrawImageFit(g, Images.Get(CharacterArt.PortraitPath(player.Race.Id, player.Gender, _session.PortraitIndex)),
            new(74, 148, 210, 210), trimEdges: true);
        UiTheme.DrawTextCentered(g, player.Name, UiTheme.Heading, UiTheme.Gold, new(62, 363, 234, 44));
        UiTheme.DrawWrappedCentered(g, $"{player.Race.DisplayName}  ·  {player.Class.DisplayName}\n{player.Class.SubclassName}",
            UiTheme.Body, UiTheme.Text, new(62, 407, 234, 64));
        string xp = player.Level == PlayerCharacter.MaximumLevel ? "Son seviye" : $"{player.Experience}/{player.ExperienceToNextLevel} XP";
        UiTheme.DrawTextCentered(g, $"Sv. {player.Level}  ·  {xp}", UiTheme.Body, UiTheme.Gold, new(62, 475, 234, 43));

        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(317, 135, 429, 393));
        var stats = player.Stats;
        string[] labels = ["Güç", "Çeviklik", "Dayanıklılık", "Zekâ", "Bilgelik", "Karizma"];
        int[] values = [stats.Strength, stats.Dexterity, stats.Constitution, stats.Intelligence, stats.Wisdom, stats.Charisma];
        string[] details = [$"Can {player.Health}/{player.MaxHealth}", $"AC {player.ArmorClass}",
            $"Atak {player.AttackBonus:+0;-0;+0}{Minus(player.Injuries.Weapon(player.EquippedWeapon))}", $"Hasar d{player.DamageDie}{player.DamageBonus:+#;-#;''}",
            $"İnisiyatif {player.InitiativeBonus:+0;-0;+0}", $"Altın {player.Gold}"];
        for (int i = 0; i < labels.Length; i++)
        {
            int y = 149 + i * 53;
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(330, y, 208, 46));
            UiTheme.DrawTextCentered(g, labels[i], UiTheme.Body, UiTheme.Text, new(334, y, 144, 46));
            UiTheme.DrawTextCentered(g, values[i].ToString(), UiTheme.Heading, UiTheme.Gold, new(479, y, 54, 46));
            UiTheme.DrawTextCentered(g, details[i], UiTheme.Body, UiTheme.Text, new(548, y, 184, 46));
        }
        UiTheme.DrawTextCentered(g, $"Sınıf gücü {player.PowerPoints}/{player.MaxPowerPoints}", UiTheme.Heading, UiTheme.Success, new(330, 470, 404, 45));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(54, 541, 692, 154));
        if (_page == Page.Wounds) { DrawWounds(g, player); return; }
        UiTheme.DrawTextCentered(g, "GEÇMİŞ", UiTheme.Heading, UiTheme.Gold, new(64, 551, 672, 42));
        UiTheme.DrawWrappedCentered(g, string.Join("  ·  ", player.Background.Choices.Select(choice => choice.DisplayName)),
            UiTheme.Body, UiTheme.Text, new(73, 595, 654, 85));
    }

    // Solda yedi aile, sağda seçilen ailenin seviyesi, avantajları ve teknikleri.
    private void DrawMastery(Graphics g, PlayerCharacter player)
    {
        WeaponMastery mastery = player.Mastery;
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(54, 135, 306, 560));
        for (int i = 0; i < WeaponFamilyCatalog.All.Count; i++)
        {
            WeaponFamily family = WeaponFamilyCatalog.All[i];
            Rectangle row = FamilyRow(i);
            UiTheme.DrawPanel(g, Images, PanelStyle.Stone, row);
            if (family == _family) { using var pen = new Pen(UiTheme.Gold, 3); g.DrawRectangle(pen, row); }
            UiTheme.DrawImageFit(g, Images.Get(FamilyIcon(family)), new(row.X + 8, row.Y + 12, 48, 48));
            UiTheme.DrawWrapped(g, family.Name, UiTheme.Body, UiTheme.Text, new(row.X + 64, row.Y + 6, 214, 24));
            MasteryRank rank = mastery.Rank(family);
            UiTheme.DrawWrapped(g, WeaponMastery.RankName(rank), UiTheme.Small, rank == MasteryRank.Novice ? UiTheme.Muted : UiTheme.Success, new(row.X + 64, row.Y + 28, 214, 22));
            DrawProgress(g, new(row.X + 64, row.Y + 52, 208, 10), family, mastery);
        }

        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(368, 135, 378, 560));
        const int x = 386, width = 342;
        MasteryRank now = mastery.Rank(_family);
        UiTheme.DrawTextCentered(g, _family.Name.ToUpper(new System.Globalization.CultureInfo("tr-TR")), UiTheme.Heading, UiTheme.Gold, new(x, 146, width, 32));
        int points = mastery.Points(_family);
        UiTheme.DrawTextCentered(g, mastery.Next(_family) is int next ? $"{WeaponMastery.RankName(now)} · {points}/{next}" : WeaponMastery.RankName(now), UiTheme.Body, UiTheme.Text, new(x, 178, width, 26));
        DrawProgress(g, new(x + 20, 208, width - 40, 14), _family, mastery);
        UiTheme.DrawTextCentered(g, mastery.Next(_family) is int goal ? $"{WeaponMastery.RankName(now + 1)} için {goal - points} puan kaldı" : "En yüksek seviye", UiTheme.Small, UiTheme.Muted, new(x, 226, width, 24));

        UiTheme.DrawWrapped(g, "AVANTAJLAR", UiTheme.Body, UiTheme.Gold, new(x, 252, width, 24));
        for (int i = 1; i <= 4; i++)
        {
            var rank = (MasteryRank)i;
            UiTheme.DrawWrapped(g, $"{WeaponMastery.RankName(rank)}: {_family.PerkText(rank)}", UiTheme.Small,
                now >= rank ? UiTheme.Success : UiTheme.Muted, new(x, 277 + (i - 1) * 42, width, 42));
        }

        UiTheme.DrawWrapped(g, "TEKNİKLER", UiTheme.Body, UiTheme.Gold, new(x, 448, width, 24));
        int y = 473;
        foreach (ActiveTechnique technique in ActiveTechniqueCatalog.For(_family, now))
        {
            bool open = now >= technique.Needs;
            UiTheme.DrawWrapped(g, $"{technique.Name} · {(open ? "AÇIK" : $"{WeaponMastery.RankName(technique.Needs)} seviyesinde açılır")}", UiTheme.Small,
                open ? UiTheme.Success : UiTheme.Danger, new(x, y, width, 22));
            UiTheme.DrawWrapped(g, technique.Description, UiTheme.Small, open ? UiTheme.Text : UiTheme.Muted, new(x, y + 21, width, 64));
            y += 87;
        }
        string hint = player.Injuries.Hindering(ItemCatalog.StartingWeapons.FirstOrDefault(w => w.AssetId == _family.Id)) is { } wound
            ? $"{wound.Name}: bu silahla isabet −{wound.Penalty}" : "Zaferde her isabet 1, teknikle 2 puan.";
        UiTheme.DrawTextCentered(g, hint, UiTheme.Small, hint.Contains('−') ? UiTheme.Danger : UiTheme.Muted, new(x, 650, width, 24));
    }

    // Çubuk, yanında yazan puanla aynı oranı gösterir.
    private static void DrawProgress(Graphics g, Rectangle area, WeaponFamily family, WeaponMastery mastery)
    {
        if (mastery.Next(family) is int to) UiTheme.DrawBar(g, area, mastery.Points(family), to, UiTheme.Gold);
        else UiTheme.DrawBar(g, area, 1, 1, UiTheme.Success);
    }

    private static string FamilyIcon(WeaponFamily family) => ItemCatalog.StartingWeapons.FirstOrDefault(x => x.AssetId == family.Id) is { } weapon
        ? InventoryScreen.ItemIcon(weapon) : "ui/assets/icons/classes/class-monk_normal.png";

    private static string Minus(int penalty) => penalty == 0 ? "" : $" (yara −{penalty})";

    private static void DrawWounds(Graphics g, PlayerCharacter player)
    {
        var wounds = player.Injuries.All;
        if (wounds.Count == 0)
        {
            UiTheme.DrawTextCentered(g, "YARAN YOK", UiTheme.Heading, UiTheme.Success, new(64, 547, 672, 36));
            UiTheme.DrawWrappedCentered(g, $"Kritik isabet ya da tek darbede {player.Injuries.HeavyHit}+ CAN kaybı yara açar. İkisi birden derin yaradır.\n" +
                "Savunurken yara bir derece hafif olur. En çok iki bölge yaralanır.", UiTheme.Small, UiTheme.Text, new(73, 587, 654, 94));
            return;
        }
        for (int i = 0; i < wounds.Count; i++)
        {
            Injury wound = wounds[i];
            int y = 550 + i * 69;
            UiTheme.DrawText(g, $"{wound.Name} · {wound.Source}", UiTheme.Body, wound.Open ? UiTheme.Danger : UiTheme.Gold, 78, y);
            UiTheme.DrawText(g, wound.Effect, UiTheme.Small, UiTheme.Text, 78, y + 24);
            UiTheme.DrawText(g, wound.Remedy, UiTheme.Small, wound.Open ? UiTheme.Danger : UiTheme.Success, 78, y + 44);
        }
    }
}
