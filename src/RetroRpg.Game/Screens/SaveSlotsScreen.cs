using System.Globalization;
using RetroRpg.Core.Game;
using RetroRpg.Core.Persistence;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kayıt yerleri. OYUN YÜKLE ile açılır: oyun, yedeği ve silme. Bütün yerler doluyken YENİ OYUN da yer seçmek için burayı açar.
internal sealed class SaveSlotsScreen : GameScreen
{
    // Session boşsa kayıt okunamamıştır.
    private sealed record Row(string Slot, bool Exists, GameSession? Session, DateTimeOffset SavedAt, DateTimeOffset? Backup);

    private static readonly CultureInfo Turkish = new("tr-TR");
    private readonly bool _newGame;
    private readonly Row[] _rows;
    private readonly PixelButton[] _places;
    private readonly PixelButton _open, _back;
    private readonly PixelButton? _backup, _delete;
    private readonly PixelButton _yes, _no;
    private int _selected;
    private string _message = "";
    private string _question = "";
    private Action? _confirmed;

    internal static string NameOf(string slot) => $"{slot.Split('-')[^1]}. kayıt";

    public SaveSlotsScreen(MainGameForm host, bool newGame) : base(host)
    {
        _newGame = newGame;
        _rows = [.. SaveGameService.Slots.Select(Read)];
        _places = [.. _rows.Select((row, i) => AddButton(new PixelButton(new Rectangle(60, 134 + i * 94, 680, 88), "", () => Select(i)) { Skin = PixelButton.Medium }))];
        if (newGame)
        {
            _open = AddButton(new PixelButton(new Rectangle(60, 690, 440, 62), "BU YERDE YENİ OYUN", Open) { Skin = PixelButton.MedievalLarge });
        }
        else
        {
            _open = AddButton(new PixelButton(new Rectangle(60, 690, 170, 62), "YÜKLE", Open) { Skin = PixelButton.Confirm });
            _backup = AddButton(new PixelButton(new Rectangle(240, 690, 180, 62), "YEDEĞİ AÇ", OpenBackup) { Skin = PixelButton.MedievalLarge });
            _delete = AddButton(new PixelButton(new Rectangle(430, 690, 140, 62), "SİL", Delete) { Skin = PixelButton.MedievalLarge });
        }
        _back = AddButton(new PixelButton(new Rectangle(580, 690, 160, 62), "GERİ", () => Host.ShowMainMenu()) { Skin = PixelButton.MedievalLarge });
        _yes = AddModalButton(new PixelButton(new Rectangle(170, 460, 220, 60), "", () => { var act = _confirmed; Ask("", "", null); act?.Invoke(); }) { Skin = PixelButton.Confirm });
        _no = AddModalButton(new PixelButton(new Rectangle(410, 460, 220, 60), "VAZGEÇ", () => Ask("", "", null)) { Skin = PixelButton.MedievalLarge });
        string? latest = Host.Saves.Latest();
        Select(Math.Max(0, Array.FindIndex(_rows, x => x.Slot == latest)));
    }

    private Row Read(string slot)
    {
        var saves = Host.Saves;
        if (!saves.Exists(slot)) return new(slot, false, null, default, null);
        DateTimeOffset? backup = null;
        if (saves.HasBackup(slot))
            try { backup = saves.LoadBackup(slot).SavedAt; }
            catch (Exception e) when (MainGameForm.IsLoadProblem(e)) { }
        try
        {
            var data = saves.Load(slot);
            return new(slot, true, GameSession.FromSaveData(data), data.SavedAt, backup);
        }
        catch (Exception e) when (MainGameForm.IsLoadProblem(e)) { return new(slot, true, null, default, backup); }
    }

    private void Select(int index)
    {
        _selected = index;
        _message = "";
        for (int i = 0; i < _places.Length; i++) _places[i].Selected = i == index;
        Row row = _rows[index];
        _open.Enabled = _newGame || row.Session is not null;
        if (_backup is not null) _backup.Enabled = row.Backup is not null;
        if (_delete is not null) _delete.Enabled = row.Exists;
        Invalidate();
    }

    internal void SelectForQa(string slot) => Select(Array.FindIndex(_rows, x => x.Slot == slot));

    private void Open()
    {
        Row row = _rows[_selected];
        if (_newGame)
        {
            Ask($"{Title(row)} silinecek ve yerine yeni oyun başlayacak. Eski oyun, yeni karakterini bitirene kadar durur.", "DEVAM ET", () =>
            {
                Host.NewGameSlot = row.Slot;
                Host.ShowCharacterCreation();
            });
            return;
        }
        if (row.Session is not null) Try(() => Host.OpenGame(row.Slot));
    }

    private void OpenBackup()
    {
        Row row = _rows[_selected];
        if (row.Backup is not { } time) return;
        Ask($"{Title(row)}, {When(time)} tarihindeki yedekten açılacak. Oyun yeniden kaydedilince bugünkü hâlinin yerini alır.", "YEDEĞİ AÇ",
            () => Try(() => Host.OpenGame(row.Slot, backup: true)));
    }

    private void Delete()
    {
        Row row = _rows[_selected];
        if (!row.Exists) return;
        Ask($"{Title(row)} silinsin mi?", "SİL", () => Try(() =>
        {
            Host.Saves.Delete(row.Slot);
            if (Host.HasSave) Host.ShowSaves(newGame: false);
            else Host.ShowMainMenu();
        }));
    }

    private void Try(Action act)
    {
        try { act(); }
        catch (Exception e) when (MainGameForm.IsLoadProblem(e))
        {
            _message = "Olmadı: " + e.Message;
            Invalidate();
        }
    }

    // Geri dönüşü zor işler önce sorulur. Boş soru pencereyi kapatır.
    private void Ask(string question, string yes, Action? confirmed)
    {
        _question = question;
        _yes.Text = yes;
        _confirmed = confirmed;
        ModalOpen = question != "";
        Invalidate();
    }

    public override void HandleKey(Keys key)
    {
        if (ModalOpen)
        {
            if (IsPressKey(key)) _yes.OnClick();
            else if (key == Keys.Escape) _no.OnClick();
            return;
        }
        if (key == Keys.Up) Select((_selected + _rows.Length - 1) % _rows.Length);
        else if (key == Keys.Down) Select((_selected + 1) % _rows.Length);
        else if (IsPressKey(key) && _open.Enabled) _open.OnClick();
        else if (key == Keys.Delete && _delete?.Enabled == true) _delete.OnClick();
        else if (key == Keys.Escape) _back.OnClick();
    }

    private static string Title(Row row) => row.Session is { } s ? $"{s.Player.Name}, seviye {s.Player.Level}" : NameOf(row.Slot);
    private static string When(DateTimeOffset time) => time.ToLocalTime().ToString("d MMMM HH.mm", Turkish);
    private static string PlaceOf(GameSession s) => RoadNetwork.World.Name(s.RoadNode, s.Map) ?? s.Map.Get(s.CurrentHex)?.Region?.Name ?? "Yolda";

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g, Images.Get(AssetPath("ui.main-menu.background.wood-red-v1")), CanvasRectangle);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(36, 34, 728, 734));
        UiTheme.DrawTextCentered(g, _newGame ? "YENİ OYUN İÇİN YER SEÇ" : "OYUN YÜKLE", UiTheme.Title, UiTheme.Gold, new Rectangle(60, 46, 680, 46));
        UiTheme.DrawTextCentered(g, _newGame ? "Bütün kayıt yerleri dolu. Seçtiğin oyun silinir." : "Her oyun kendi yerine kaydolur.", UiTheme.Small, UiTheme.Muted, new Rectangle(60, 92, 680, 28));
        Row row = _rows[_selected];
        string note = _message != "" ? _message
            : _newGame ? ""
            : row.Exists && row.Session is null ? "Bu kayıt okunamıyor." + (row.Backup is null ? "" : " Yedeğini açabilirsin.")
            : row.Backup is { } time ? $"Yedek: {When(time)}" : "";
        UiTheme.DrawTextCentered(g, note, UiTheme.Small, _message != "" || row.Exists && row.Session is null ? UiTheme.Danger : UiTheme.Muted, new Rectangle(60, 616, 680, 30));
        if (!_newGame) UiTheme.DrawTextCentered(g, "Ok tuşları: seç   ·   Enter: yükle   ·   Delete: sil   ·   Esc: geri", UiTheme.Small, UiTheme.Muted, new Rectangle(60, 648, 680, 28));
    }

    protected override void DrawTop(Graphics g)
    {
        for (int i = 0; i < _rows.Length; i++)
        {
            Row row = _rows[i];
            Rectangle box = _places[i].Bounds;
            UiTheme.DrawText(g, $"{i + 1}", UiTheme.Heading, UiTheme.Gold, box.X + 16, box.Y + 30);
            if (row.Session is not { } s)
            {
                UiTheme.DrawText(g, row.Exists ? "Okunamayan kayıt" : "Boş yer", UiTheme.Body, row.Exists ? UiTheme.Danger : UiTheme.Muted, box.X + 136, box.Y + 32);
                continue;
            }
            var player = s.Player;
            UiTheme.DrawImageFit(g, Images.Get(CharacterArt.PortraitPath(player.Race.Id, player.Gender, s.PortraitIndex)), new Rectangle(box.X + 46, box.Y + 7, 74, 74), trimEdges: true);
            UiTheme.DrawText(g, player.Name, UiTheme.Heading, UiTheme.Text, box.X + 136, box.Y + 5);
            UiTheme.DrawText(g, $"Seviye {player.Level}  ·  {player.Race.DisplayName}  ·  {player.Class.DisplayName} / {player.Class.SubclassName}", UiTheme.Small, UiTheme.Text, box.X + 136, box.Y + 34);
            UiTheme.DrawText(g, $"{PlaceOf(s)}  ·  {s.Weather.DateText}  ·  {s.Hour:00}.00", UiTheme.Small, UiTheme.Muted, box.X + 136, box.Y + 58);
            UiTheme.DrawTextCentered(g, When(row.SavedAt), UiTheme.Small, UiTheme.Gold, new Rectangle(box.Right - 174, box.Y + 6, 162, 26));
        }
    }

    protected override void DrawModal(Graphics g)
    {
        UiTheme.Shade(g, CanvasRectangle, 170);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(130, 270, 540, 270));
        UiTheme.DrawWrappedCentered(g, _question, UiTheme.Body, UiTheme.Text, new Rectangle(156, 290, 488, 156));
    }
}
