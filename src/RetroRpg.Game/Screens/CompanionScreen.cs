using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Yoldaşların sayfası. Haritadan ve kamptan aynı ekran açılır, kapanınca oraya dönülür.
// Kural ve neden Companions’tan gelir, ekran yalnız gösterir ve seçimi iletir.
internal sealed class CompanionScreen : RoomScreen
{
    private static readonly System.Globalization.CultureInfo Turkish = new("tr-TR");
    private readonly GameSession _session;
    private Companion? _gear;          // Ekipman sayfası açık olan kişi.
    private Companion? _leaving;       // Ayrılık bir kez daha sorulur.
    private int _gearPage;
    private string _message = "";
    private Companions Friends => _session.Companions;
    private bool AtCamp => _session.Camp.Night is { Stage: CampStage.Camp };

    internal override bool SavesOnLeave => true;

    internal CompanionScreen(MainGameForm host, GameSession session) : base(host)
    {
        _session = session;
        Friends.MatchLevels();
        Lay();
    }
    public override void OnResumed() { base.OnResumed(); Lay(); }

    private Companion[] Known => [.. Friends.All.Where(x => x.State != CompanionState.Unmet)];
    private static Rectangle Card(int index) => new(40 + index * 366, 118, 354, 578);

    private void Lay()
    {
        ResetTargets();
        if (_gear is { } dressed) { LayGear(dressed); return; }
        for (int i = 0; i < Known.Length; i++) LayCard(Known[i], Card(i));
        Target(new(290, 712, 220, 56), _session.Camp.Night is null ? "HARİTAYA DÖN" : "KAMPA DÖN", Back, menu: true);
        Invalidate();
    }

    private void LayCard(Companion c, Rectangle card)
    {
        int left = card.X + 14, right = card.X + 180, wide = 160;
        PixelButton Row(int row, bool second, string text, Action run, string tip, string? block = null)
        {
            var button = Target(new(second ? right : left, card.Y + 402 + row * 42, wide, 38), text, run, block ?? tip, menu: true, small: true);
            button.Enabled = block is null;
            return button;
        }
        if (_leaving == c)
        {
            Row(0, false, "AYRILALIM", () => { _leaving = null; Friends.Part(c); Say($"{c.Name} gitti. Onu {c.Data.HomeName} bulursun. Verdiklerin çantanda."); }, $"{c.Name} dostça ayrılır, yerinde bulup çağırabilirsin.");
            Row(0, true, "KALSIN", () => { _leaving = null; Lay(); }, "Hiçbir şey değişmez.");
            return;
        }
        if (c.Around)
        {
            var talk = AtCamp ? CompanionScenes.Tonight(_session, c.Id) : null;
            Row(0, false, "KONUŞ", () => Talk(talk!), "Ateş başında söyleyeceği bir şey var.",
                talk is not null ? null : !AtCamp || !_session.Camp.Lit ? "Kampta, ateş yanarken konuşulur." : CompanionScenes.Idle(_session, c.Id));
            if (c.Walks) Row(0, true, "KAMPTA KALSIN", () => { Friends.Bench(c); Say($"{c.Name} kampta kalacak. Savaşa girmez, senin ne yaptığını da görmez."); }, "Savaşa girmez, yaptıklarını görmez, ateş başında konuşur.");
            else Row(0, true, "YANIMA GEL", () => { if (Friends.Walk(c)) Say($"{c.Name} yanında yürüyor."); }, "Savaşta yanında olur.", Friends.WalkBlock(c));
            bool shoots = PartyRulesCanStandBack(c);
            Row(1, false, c.Rear && shoots ? "ARKA SAFTA" : "ÖN SAFTA", () => { c.Rear = !c.Rear; Say(""); }, "Arka saf yakın saldırılardan korunur. Uzaktan vuran silah ister.", shoots ? null : "Arka safta durmak için uzaktan vuran bir silah gerekir.");
            Row(1, true, c.Auto ? "KENDİ BİLİR" : "SEN YÖNET", () => { c.Auto = !c.Auto; Say(""); }, c.Auto ? "Savaşta hamlesini kendi seçiyor." : "Savaşta hamlesini ve hedefini sen seçiyorsun.");
            Row(2, false, "EKİPMAN", () => { _gear = c; _gearPage = 0; _message = ""; Lay(); }, "Çantandan silah ya da zırh ver, geri al.");
            var (tend, hours) = Friends.TendPlan(c);
            Row(2, true, "YARASINI SAR", () =>
            {
                if (Friends.Tend(c)) { Host.Autosave(); Say($"{c.Name}: yara sarıldı." + (hours > 0 ? $" {hours} saat geçti." : "")); }
            }, tend + ".", tend == "" ? "Sarılacak derin yarası yok." : null);
            if (Friends.Near == c) Row(3, false, "DOST KALALIM", () => { Friends.Erase("near"); Say($"Konuştunuz. {c.Name} seni anladı. Dost olarak birlikte yola devam edeceksiniz."); }, "Yakınlığınız biter, yoldaşlığınız sürer.");
            Row(3, true, "YOLLAR AYRILSIN", () => { _leaving = c; Lay(); }, "Dostça ayrılırsınız. Önce bir kez daha sorulur.");
        }
        else if (!c.Final)
        {
            bool here = _session.CurrentHex == c.Data.Home;
            Row(3, false, "ÇAĞIR", () => { if (Friends.Join(c.Id)) { Host.Autosave(); Say($"{c.Name} {(c.Walks ? "yanında yürüyor" : "kampına katıldı")}."); } }, $"{c.Name} seninle gelir.",
                here ? Friends.JoinBlock(c.Id) : $"{c.Data.HomeName} bekliyor. Oraya gidince çağırabilirsin.");
        }
    }
    private static bool PartyRulesCanStandBack(Companion c) => Core.Combat.PartyRules.CanStandBack(c.Body);

    private void Say(string message) { _message = message; Lay(); }

    private void Talk(CampTalk talk) => Host.Cover(new CompanionSceneScreen(Host, _session, talk.Scene, () => Close(talk.Scene), () => Host.Uncover()));
    private void Close(CompanionScene scene)
    {
        CompanionScenes.Finish(_session, scene);
        Host.Autosave();
        Host.Uncover();
    }

    protected override void Back()
    {
        if (_gear is not null) { _gear = null; _message = ""; Lay(); return; }
        Host.Autosave();
        Host.Uncover();
    }

    // ---- Ekipman ----
    private const int GearRows = 6;
    private Item[] Wearable(Companion c) => [.. _session.Player.Inventory.Items.Where(x => x is Weapon or Armor and not FatebreakerArmor && !_session.Player.Equipment.IsEquipped(x))];

    private void LayGear(Companion c)
    {
        for (int i = 0; i < c.Given.Count; i++)
        {
            Item item = c.Given[i];
            Target(new(64, 262 + i * 52, 672, 46), "", () => { Friends.TakeBack(c, item); Host.Autosave(); Say($"{item.Name} çantana döndü."); }, "Geri al.", menu: true);
        }
        var items = Wearable(c);
        int pages = Math.Max(1, (items.Length + GearRows - 1) / GearRows);
        _gearPage = Math.Min(_gearPage, pages - 1);
        int top = 300 + Math.Max(1, c.Given.Count) * 52;
        int rows = Math.Min(GearRows, (690 - top) / 52);
        pages = Math.Max(1, (items.Length + rows - 1) / rows);
        _gearPage = Math.Min(_gearPage, pages - 1);
        foreach (var (item, i) in items.Skip(_gearPage * rows).Take(rows).Select((x, i) => (x, i)))
        {
            string? block = Friends.GiveBlock(c, item);
            var row = Target(new(64, top + i * 52, 672, 46), "", () => { if (Friends.Give(c, item)) { Host.Autosave(); Say($"{c.Name} {item.Name} kuşandı."); } }, block ?? "Ver.", menu: true);
            row.Enabled = block is null;
            _rows[row] = item;
        }
        foreach (var (item, i) in c.Given.Select((x, i) => (x, i))) _rows[ButtonsForQa[i]] = item;
        if (pages > 1)
        {
            Target(new(64, 712, 150, 56), "ÖNCEKİ", () => { _gearPage = (_gearPage + pages - 1) % pages; Lay(); }, menu: true);
            Target(new(586, 712, 150, 56), "SONRAKİ", () => { _gearPage = (_gearPage + 1) % pages; Lay(); }, menu: true);
        }
        Target(new(290, 712, 220, 56), "GERİ", Back, menu: true);
        Invalidate();
    }
    private readonly Dictionary<PixelButton, Item> _rows = [];

    private static string Describe(Item item) => item switch
    {
        Weapon w => $"{w.Name} · d{w.DamageDie}{(w.EnhancementBonus > 0 ? $" +{w.EnhancementBonus}" : "")} · {w.Technique.Description}",
        Armor a => $"{a.Name} · AC +{a.ArmorBonus}",
        _ => item.Name
    };

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        base.DrawButton(g, button);
        if (!_rows.TryGetValue(button, out Item? item) || button.Text != "") return;
        UiTheme.DrawImageFit(g, Images.Get(InventoryScreen.ItemIcon(item)), new(button.Bounds.X + 14, button.Bounds.Y + 5, 36, 36));
        UiTheme.DrawLeft(g, Describe(item), UiTheme.Body, UiTheme.Small, button.Enabled ? InventoryScreen.RarityColor(item.Rarity) : UiTheme.Muted, new(button.Bounds.X + 60, button.Bounds.Y + 4, button.Bounds.Width - 80, 38));
    }

    // ---- Çizim ----

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(CreationLayout.Balcony), CanvasRectangle);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(40, 34, 720, 66));
        if (_gear is { } dressed) { DrawGear(g, dressed); return; }
        UiTheme.DrawTextCentered(g, "YOLDAŞLAR", UiTheme.Title, UiTheme.Gold, new(50, 38, 700, 58));
        for (int i = 0; i < Math.Max(2, Known.Length); i++)
        {
            Rectangle card = Card(i);
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, card);
            if (i < Known.Length) DrawCard(g, Known[i], card);
            else UiTheme.DrawWrappedCentered(g, "Yanına bir yoldaş daha alabilirsin.", UiTheme.Body, UiTheme.Muted, new(card.X + 40, card.Y + 230, card.Width - 80, 80));
        }
        string hint = Hint(_message != "" ? _message : AtCamp ? "" : Friends.Fellowship.Count > 0 ? "Konuşmak için kamp kur ve ateş yak." : "");
        if (hint == "") return;
        using var strip = new SolidBrush(Color.FromArgb(225, 34, 21, 17));
        g.FillRectangle(strip, 40, 770, 720, 26);
        UiTheme.DrawWrappedFit(g, hint, UiTheme.Small, UiTheme.Small, UiTheme.Text, new(46, 771, 708, 24));
    }

    // Kişinin şu an nerede olduğu. Giden biri için nasıl gittiği yazar.
    internal static string Where(GameSession s, Companion c) => c.State switch
    {
        CompanionState.Active => "Yanında yürüyor",
        CompanionState.Camp => "Kampta kalıyor",
        CompanionState.Offered or CompanionState.Left => c.Data.HomeName + " bekliyor",
        CompanionState.Gone => "Ayrıldı, geri dönmeyecek",
        CompanionState.Betrayed => "Seni nöbetçiye anlattı",
        CompanionState.Dead => $"Öldü · {s.Companions.Note(c.Id + ":grave")}",
        _ => ""
    };

    private void DrawCard(Graphics g, Companion c, Rectangle card)
    {
        var body = c.Body;
        int x = card.X + 14, wide = card.Width - 28;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(x, card.Y + 14, 128, 128));
        var face = new Rectangle(x + 9, card.Y + 23, 110, 110);
        UiTheme.DrawImageFit(g, Images.Get(CompanionArt.Portrait(c.Data)), face, trimEdges: true);
        if (!c.Around) UiTheme.Shade(g, face, c.State == CompanionState.Dead ? 170 : 110);
        int tx = x + 138, tw = wide - 138;
        UiTheme.DrawWrappedFit(g, c.Data.FullName, UiTheme.Heading, UiTheme.Body, UiTheme.Gold, new(tx, card.Y + 16, tw, 30));
        UiTheme.DrawWrappedFit(g, Where(_session, c), UiTheme.Small, UiTheme.Small, c.Around ? UiTheme.Success : UiTheme.Muted, new(tx, card.Y + 46, tw, 40));
        if (c.Around)
        {
            UiTheme.DrawTextCentered(g, $"{c.Mood} · güven {c.Trust}", UiTheme.Small, UiTheme.Text, new(tx, card.Y + 88, tw, 22));
            string bond = Friends.Near == c ? "Yakınsınız" : Friends.Rift ? $"{Other(c).Name} ile araları açık" : "";
            if (bond != "") UiTheme.DrawTextCentered(g, bond, UiTheme.Small, Friends.Rift && Friends.Near != c ? UiTheme.Danger : UiTheme.Gold, new(tx, card.Y + 112, tw, 22));
        }

        int y = card.Y + 152;
        if (c.Around)
        {
            UiTheme.DrawText(g, "CAN", UiTheme.Small, UiTheme.Text, x, y);
            UiTheme.DrawBar(g, new(x + 40, y + 2, 150, 13), body.Health, body.MaxHealth, UiTheme.Danger);
            UiTheme.DrawText(g, $"{body.Health}/{body.MaxHealth}", UiTheme.Small, UiTheme.Text, x + 198, y);
            UiTheme.DrawText(g, $"AC {body.ArmorClass}", UiTheme.Small, UiTheme.Text, x + 268, y);
            y += 24;
            UiTheme.DrawWrappedFit(g, $"{body.EquippedWeapon?.Name ?? "Çıplak el"} · güç {body.PowerPoints}/{body.MaxPowerPoints} · Sv. {body.Level}", UiTheme.Small, UiTheme.Small, UiTheme.Text, new(x, y, wide, 22));
            y += 24;
            string wound = body.Injuries.Open is { } open ? $"{open.Name}. Sarılmadan savaşta düşerse ölür."
                : body.Injuries.Any ? string.Join(", ", body.Injuries.All.Select(w => w.Name)) + ". Uyudukça kapanır." : "Yarası yok.";
            UiTheme.DrawWrappedFit(g, wound, UiTheme.Small, UiTheme.Small, body.Injuries.Open is null ? UiTheme.Muted : UiTheme.Danger, new(x, y, wide, 40));
            y += 44;
        }
        void Part(string title, string text, int height)
        {
            UiTheme.DrawText(g, title, UiTheme.Small, UiTheme.Gold, x, y);
            UiTheme.DrawLeft(g, text, UiTheme.Small, UiTheme.Small, UiTheme.Text, new(x + 68, y, wide - 68, height));
            y += height + 4;
        }
        if (c.State == CompanionState.Dead)
        {
            Part("Neden", Friends.Note(c.Id + ":cause"), 40);
            Part("Gün", Friends.Note(c.Id + ":day") + ". gün", 22);
        }
        if (c.Around) Part("Savaş", c.Data.Role, 40);
        Part("Amacı", c.Data.Goal, 40);
        Part("Sınırı", c.Data.Limit, 40);
        var quest = _session.Story.Quest(c.Data.Quest);
        if (quest.Status == QuestStatus.Active && quest.ActiveObjective is { } goal) Part("Görev", goal.Text, 40);
        else if (quest.Status == QuestStatus.Completed) Part("Görev", quest.Note ?? "", 40);
        if (Friends.Has("edda:warned") && c.Id == CompanionCatalog.Edda && c.Around)
            UiTheme.DrawLeft(g, "Uyardı: bir suç daha görürse nöbetçiye gider.", UiTheme.Small, UiTheme.Small, UiTheme.Danger, new(x, card.Y + 378, wide, 22));
        // Kapalı düğmenin nedeni düğmenin hemen üstünde durur.
        if (!c.Around && !c.Final)
            UiTheme.DrawWrappedCentered(g, _session.CurrentHex == c.Data.Home ? Friends.JoinBlock(c.Id) ?? "Burada. Çağırırsan gelir." : $"{c.Data.HomeName} bekliyor. Oraya gidince çağırabilirsin.",
                UiTheme.Small, UiTheme.Gold, new(x, card.Y + 462, wide, 60));
        if (_leaving == c)
            UiTheme.DrawWrappedCentered(g, $"{c.Name} ayrılsın mı? Verdiklerin çantana döner.{(quest.Status == QuestStatus.Active ? $" {c.Data.QuestItem} sende kalır." : "")}", UiTheme.Small, UiTheme.Gold, new(x, card.Y + 452, wide, 60));
    }
    private Companion Other(Companion c) => Friends.All.First(x => x != c);

    private void DrawGear(Graphics g, Companion c)
    {
        UiTheme.DrawTextCentered(g, $"{c.Name.ToUpper(Turkish)} · EKİPMAN", UiTheme.Title, UiTheme.Gold, new(50, 38, 700, 58));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new(40, 112, 720, 590));
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(60, 126, 104, 104));
        UiTheme.DrawImageFit(g, Images.Get(CompanionArt.Portrait(c.Data)), new(69, 135, 86, 86), trimEdges: true);
        var body = c.Body;
        UiTheme.DrawLeft(g, $"{body.EquippedWeapon?.Name ?? "Çıplak el"} · isabet {body.AttackBonus:+0;-0;+0} · hasar d{body.DamageDie}{body.DamageBonus:+#;-#;''} · AC {body.ArmorClass}", UiTheme.Body, UiTheme.Small, UiTheme.Text, new(180, 134, 560, 30));
        UiTheme.DrawLeft(g, "Kendi eşyası onundur, geri verilmez. Verdiklerin ayrılınca sana döner.", UiTheme.Small, UiTheme.Small, UiTheme.Muted, new(180, 170, 560, 24));
        UiTheme.DrawLeft(g, Hint(_message), UiTheme.Small, UiTheme.Small, UiTheme.Success, new(180, 198, 560, 24));
        UiTheme.DrawText(g, "VERDİKLERİN", UiTheme.Small, UiTheme.Gold, 64, 238);
        if (c.Given.Count == 0) UiTheme.DrawText(g, "Henüz bir şey vermedin.", UiTheme.Small, UiTheme.Muted, 64, 270);
        int top = 300 + Math.Max(1, c.Given.Count) * 52;
        UiTheme.DrawText(g, "ÇANTANDAKİLER", UiTheme.Small, UiTheme.Gold, 64, top - 26);
        if (Wearable(c).Length == 0) UiTheme.DrawText(g, "Çantanda verebileceğin silah ya da zırh yok.", UiTheme.Small, UiTheme.Muted, 64, top + 8);
    }

    // ---- Denetim ----
    internal void PressForQa(string text, int index = 0) => ButtonsForQa.Where(x => x.Text == text).ElementAt(index).OnClick();
    internal void OpenGearForQa(Companion c) { _gear = c; _message = ""; Lay(); }
    internal string MessageForQa => _message;
}
