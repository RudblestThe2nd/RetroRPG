using RetroRpg.Core.Game;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;
using RetroRpg.Core.World;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal enum ShopMode { Buy, Sell, Steal }

internal sealed class ShopScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly WorldLocation _location;
    private readonly LocationService _service;
    private readonly IReadOnlyList<ShopOffer> _offers;
    private readonly List<PixelButton> _rows = [];
    private readonly PixelButton _actionButton;
    private readonly PixelButton _buyTab;
    private readonly PixelButton _sellTab;
    private readonly ShopService _shop = new();
    private readonly PixelButton _stealTab;
    private CrimePlan? _plan;
    private ShopMode _mode;
    private int _selected;
    private readonly PixelButton _previous;
    private readonly PixelButton _next;
    private int Page => _selected / _rows.Count;
    private int Count => _mode != ShopMode.Sell ? _offers.Count : SellableItems.Count;
    private int Pages => (Count + _rows.Count - 1) / _rows.Count;
    private string _message = "Bir ürün seç.";

    private readonly bool _bakery;

    private readonly string? _returnTown;
    private void LeaveShop()
    {
        if(_returnTown!=null)Host.ShowResidents(_returnTown);
        else Host.ShowLocation(_location);
    }

    internal override bool SavesOnLeave => true;
    public ShopScreen(MainGameForm host, GameSession session, WorldLocation location, LocationService service, bool bakery = false,string? returnTown=null) : base(host)
    {
        _session = session;
        _location = location;
        _service = service;
        _bakery = bakery;
        _returnTown=returnTown;
        bool steal = !bakery && session.Justice.CanSteal(location.LocationId);
        _offers = bakery ? ShopCatalog.For(service).Where(x => x.Id == "ration").ToArray() : ShopCatalog.For(service);

        _buyTab = AddButton(new PixelButton(new Rectangle(62, 128, steal ? 118 : 145, 42), "SATIN AL", () => SetMode(ShopMode.Buy))
        { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _sellTab = AddButton(new PixelButton(new Rectangle(steal ? 188 : 218, 128, steal ? 86 : 145, 42), "SAT", () => SetMode(ShopMode.Sell))
        { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _stealTab = AddButton(new PixelButton(new Rectangle(282, 128, 94, 42), "ÇAL", () => SetMode(ShopMode.Steal))
        { Skin = PixelButton.Medium, Font = UiTheme.Small, Visible = steal, Enabled = steal });
        for (int i = 0; i < 8; i++)
        {
            int index = i;
            _rows.Add(AddButton(new PixelButton(new Rectangle(62, 178 + i * 52, 314, 44), "", () => Select(Page * _rows.Count + index))
            { Skin = PixelButton.Medium, Font = UiTheme.Small }));
        }
        _previous = AddButton(new PixelButton(new Rectangle(62, 607, 118, 49), "ÖNCEKİ", () => ChangePage(-1))
        { Skin = PixelButton.Medium, Font = UiTheme.Small });
        _next = AddButton(new PixelButton(new Rectangle(258, 607, 118, 49), "SONRAKİ", () => ChangePage(1))
        { Skin = PixelButton.Medium, Font = UiTheme.Small });
        Rectangle buyButton = bakery ? new Rectangle(454, 558, 260, 60) : new Rectangle(455, 552, 260, 56);
        _actionButton = AddButton(new PixelButton(buyButton, "SATIN AL", Act)
        { Skin = PixelButton.MedievalLarge });
        AddButton(new PixelButton(new Rectangle(270, 710, 260, 58), "GERİ DÖN", LeaveShop)
        { Skin = PixelButton.MedievalLarge });
        SetMode(ShopMode.Buy);
        if (bakery)
        {
            _buyTab.Visible = _sellTab.Visible = _sellTab.Enabled = false;
            _message = "Marta yol azığını köy fiyatına ayırdı.";
        }
    }

    private IReadOnlyList<Item> SellableItems => _session.Player.Inventory.Items
        .Where(x => x.CanBeSold && (_service == LocationService.Market || x is Weapon or Armor))
        .ToArray();

    private void SetMode(ShopMode mode)
    {
        _mode = mode;
        _selected = 0;
        _buyTab.Selected = mode == ShopMode.Buy;
        _sellTab.Selected = mode == ShopMode.Sell;
        _stealTab.Selected = mode == ShopMode.Steal;
        _actionButton.Text = mode switch { ShopMode.Buy => "SATIN AL", ShopMode.Sell => "SAT", _ => "PLANLA" };
        _message = mode switch
        {
            ShopMode.Sell => "Satılacak eşyayı seç.",
            ShopMode.Steal => "Mal sahibinindir. Planda kimin göreceğine bakarsın.",
            _ => _session.Justice.Attended(_location.LocationId, _service) ? "Satın almak için bir ürün seç." : "Tezgâhta kimse yok. Paranı kutuya bırakırsın."
        };
        RefreshRows();
    }

    internal void BuyForQa() => Act();
    internal void SelectForQa(int index) => Select(index);
    internal void ShowStealForQa(int index) { SetMode(ShopMode.Steal); Select(index); }
    internal void ShowSellForQa() => SetMode(ShopMode.Sell);

    internal void ChangePage(int delta)
    {
        int page = Page + delta;
        if (page >= 0 && page < Pages) Select(page * _rows.Count);
    }

    private void RefreshRows()
    {
        IReadOnlyList<Item> sellable = SellableItems;
        _previous.Visible = _next.Visible = Pages > 1;
        _previous.Enabled = Page > 0;
        _next.Enabled = Page + 1 < Pages;
        for (int i = 0; i < _rows.Count; i++)
        {
            PixelButton row = _rows[i];
            int index = Page * _rows.Count + i;
            if (!_bakery && _mode == ShopMode.Buy && index < _offers.Count)
            {
                ShopOffer offer = _offers[index];
                row.Text = $"{offer.Name} · {PurchasePrice(offer)} ALTIN";
                row.Visible = row.Enabled = true;
            }
            else if (_mode == ShopMode.Sell && index < sellable.Count)
            {
                Item item = sellable[index];
                row.Text = $"{LootGenerator.RarityLabel(item.Rarity)} · {item.Name} · {_shop.SellPrice(item)} ALTIN";
                row.Visible = row.Enabled = true;
            }
            else if (_mode == ShopMode.Steal && index < _offers.Count)
            {
                row.Text = $"{_offers[index].Name} · DEĞERİ {_offers[index].Price}";
                row.Visible = row.Enabled = true;
            }
            else row.Visible = row.Enabled = false;
            row.Selected = index == _selected && row.Visible;
        }

        if (_mode == ShopMode.Buy)
            _actionButton.Enabled = _offers.Count > 0 && !_shop.AlreadyOwned(_session.Player, _offers[_selected])
                && Refusal=="" && _session.Living.Stock(_location.LocationId,_offers[_selected].Id)>0 && _session.Player.Gold >= PurchasePrice(_offers[_selected]);
        else if (_mode == ShopMode.Steal)
        {
            _plan = _session.Justice.PlanTheft(_location.LocationId, _service, _offers[_selected]);
            _actionButton.Enabled = _plan.Block == "";
            if (_plan.Block != "") _message = _plan.Block;
        }
        else _actionButton.Enabled = sellable.Count > 0;
        Invalidate();
    }

    private string Refusal => _session.Living.TradeRefusal(_location.LocationId,_offers[_selected].Id);

    private void Select(int index)
    {
        int count = Count;
        if (count == 0) return;
        _selected = Math.Clamp(index, 0, count - 1);
        _message = _mode switch
        {
            ShopMode.Buy => "SATIN AL ile işlemi onayla.",
            ShopMode.Steal => "PLANLA ile riske bak. Henüz bir şey yapmış olmazsın.",
            _ => SellableItems[_selected].StolenCase > 0 ? "Çalıntı mal dörtte bire alınır." : "SAT ile eşyayı yarı değerine sat."
        };
        if (_mode == ShopMode.Buy && _session.Player.Gold < PurchasePrice(_offers[_selected]))
            _message = $"{PurchasePrice(_offers[_selected]) - _session.Player.Gold} altın eksik.";
        if (_mode == ShopMode.Buy && _session.Living.Stock(_location.LocationId,_offers[_selected].Id)<=0) _message = "Bu ürün tükendi.";
        if (_mode == ShopMode.Buy && Refusal!="") _message = Refusal;
        RefreshRows();
    }

    private void Act()
    {
        if (_mode == ShopMode.Buy)
        {
            ShopOffer offer = _offers[_selected];
            if (_session.Living.Purchase(_shop,_location.LocationId,_service,offer,out _message)) Host.Autosave();
        }
        else if (_mode == ShopMode.Steal)
        {
            if (_plan is { Block: "" }) Host.ShowCrime(_plan, () => Host.ShowShop(_location, _service));
            return;
        }
        else
        {
            IReadOnlyList<Item> items = SellableItems;
            if (items.Count == 0) return;
            if (_session.Living.Sell(_shop, _location.LocationId, items[Math.Min(_selected, items.Count - 1)], out _message))
            {
                _selected = Math.Max(0, Math.Min(_selected, SellableItems.Count - 1));
                Host.Autosave();
            }
        }
        RefreshRows();
    }

    public override void HandleKey(Keys key)
    {
        if (key == Keys.Escape) LeaveShop();
        if (key == Keys.PageUp) ChangePage(-1);
        if (key == Keys.PageDown) ChangePage(1);
    }

    protected override void Draw(Graphics g)
    {
        if (_bakery)
        {
            ShopOffer ration = _offers[0];
            FlourCartFilm.DrawCell(g, Images.Get($"{FlourCartQuest.FilmFolder}/bread.png"), 3, new Rectangle(0,0,800,540));
            UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(16, 514, 768, 278));
            UiTheme.DrawText(g, "MARTA'NIN FIRINI", UiTheme.Heading, UiTheme.Gold, 72, 540);
            UiTheme.DrawText(g, $"{ration.Name} · {PurchasePrice(ration)} altın", UiTheme.Body, UiTheme.Text, 72, 585);
            UiTheme.DrawText(g, ration.Description, UiTheme.Small, UiTheme.Text, 72, 618);
            UiTheme.DrawTextCentered(g, $"ALTIN {_session.Player.Gold}", UiTheme.Body, UiTheme.Gold, new Rectangle(454, 524, 260, 32));
            UiTheme.DrawWrappedCentered(g, _message, UiTheme.Body, UiTheme.Text, new Rectangle(48, 650, 704, 46));
            return;
        }
        string scene = _service == LocationService.Blacksmith
            ? "assets/final-production-v5/scenes/settlements/06-blacksmith-armorer-interior-v1.png"
            : "assets/final-production-v5/scenes/settlements/05-market-merchant-v1.png";
        UiTheme.DrawImage(g, Images.Get(scene), CanvasRectangle);
        UiTheme.Shade(g, CanvasRectangle, 120);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(24, 18, 752, 82));
        UiTheme.DrawText(g, _service == LocationService.Blacksmith ? "DEMİRCİ" : "PAZAR", UiTheme.Title, UiTheme.Gold, 50, 34);
        int trade=_session.Living.TradePercent(_location.LocationId);
        int guild=_session.Justice.TownOf(_location.LocationId)==""?0:_session.Factions.TradePercent;
        if((trade!=0 || guild!=0) && _mode==ShopMode.Buy)
            UiTheme.DrawTextCentered(g,guild<trade?"Lonca payı  −%5":trade<0?"Ortaklık  −%10":"İş aksıyor  +%5",UiTheme.Small,UiTheme.Gold,new(300,34,275,42));
        UiTheme.DrawTextCentered(g, $"ALTIN: {_session.Player.Gold}", UiTheme.Heading, UiTheme.Gold, new Rectangle(590, 34, 150, 42));

        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(36, 116, 360, 566));
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(410, 116, 354, 566));

        if (Pages > 1)
            UiTheme.DrawTextCentered(g, $"{Page + 1}/{Pages}", UiTheme.Small, UiTheme.Gold, new(180, 607, 78, 49));
        if (_mode == ShopMode.Buy && _offers.Count > 0)
        {
            ShopOffer offer = _offers[_selected];
            int price = PurchasePrice(offer);
            string description = _session.Flags.ContainsKey("discount:market") && _service == LocationService.Market
                ? offer.Description + " Gezgin tüccar indirimi uygulandı."
                : offer.Description;
            if (offer.Id == "ration" && _location.LocationId == "greenford" && FlourCartQuest.BreadAvailable(_session))
                description = offer.Description + " Marta yol azığını köy fiyatına ayırdı.";
            string seasonal = _session.Weather.PriceNote(_session.Justice.TownOf(_location.LocationId), offer.Id == "ration" ? "food" : "");
            if (seasonal != "") description += " " + seasonal;
            int stock=_session.Living.Stock(_location.LocationId,offer.Id);
            if(stock<int.MaxValue)
                UiTheme.DrawTextCentered(g,stock==0?"TÜKENDİ":$"Stok · {stock} adet",UiTheme.Body,stock>0?UiTheme.Gold:UiTheme.Danger,new(446,517,280,30));
            string cost = _shop.AlreadyOwned(_session.Player, offer) ? "ÇANTANDA VAR" : $"FİYAT: {price} ALTIN";
            DrawDetails(g, offer.Name, description, offer.IconPath, cost,
                _session.Player.Gold >= price ? UiTheme.Success : UiTheme.Danger);
        }
        else if (_mode == ShopMode.Steal && _plan is { } plan)
        {
            ShopOffer offer = _offers[_selected];
            var check = _session.Justice.Check(plan);
            DrawDetails(g, offer.Name, "Sahibi " + StreetTalk.People[plan.Victim].Person.Name + ". "
                + (plan.Watchers.Length == 0 ? "Çevrede kimse yok." : $"Çevrede {plan.Watchers.Length} kişi var."),
                offer.IconPath, check == null ? "ZAR GEREKMİYOR" : $"{check.Label.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))}", UiTheme.Gold);
        }
        else if (_mode == ShopMode.Sell && SellableItems.Count > 0)
        {
            Item item = SellableItems[_selected];
            string equipped = _session.Player.Equipment.IsEquipped(item) ? "Kuşanılmış; satılırsa otomatik çıkarılır." : "Envanter eşyası.";
            string detail = item.StolenCase > 0 ? "Çalıntı. " + equipped : $"{LootGenerator.RarityLabel(item.Rarity)} · {equipped}";
            if (item is Weapon weapon) detail += $" {weapon.Technique.Name}: {weapon.Technique.Description}";
            DrawDetails(g, item.Name, detail, InventoryScreen.ItemIcon(item), $"SATIŞ: {_shop.SellPrice(item)} ALTIN",
                UiTheme.Success, item.Rarity);
        }
        else UiTheme.DrawTextCentered(g, "SATILABİLİR EŞYA YOK", UiTheme.Heading, UiTheme.Muted, new Rectangle(438, 250, 298, 80));

        UiTheme.DrawWrappedCentered(g, _message, UiTheme.Small, UiTheme.Text, new Rectangle(445, 614, 286, 62));
    }

    private void DrawDetails(Graphics g, string name, string description, string icon, string price, Color priceColor,
        ItemRarity rarity = ItemRarity.Common)
    {
        UiTheme.DrawTextCentered(g, name.ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), UiTheme.Heading,
            rarity == ItemRarity.Common ? UiTheme.Gold : InventoryScreen.RarityColor(rarity), new Rectangle(438, 145, 298, 42));
        UiTheme.DrawImageFit(g, Images.Get(icon), new Rectangle(494, 204, 186, 186));
        UiTheme.DrawWrappedCentered(g, description, UiTheme.Body, UiTheme.Text, new Rectangle(450, 398, 274, 80));
        UiTheme.DrawTextCentered(g, price, UiTheme.Heading, priceColor, new Rectangle(450, 480, 274, 36));
    }

    private int PurchasePrice(ShopOffer offer) => _session.Living.Price(_location.LocationId,_service,offer);
}
