using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

// Yankılardaki dört an: Marcus konuşamaz, Gorak satırı parmağıyla okur, alev avuçla korunur, ezgi tamamlanır.
// Hiçbiri kaybedilmez ve geçmişi değiştirmez. Hepsi klavyeyle de yapılır.
internal sealed partial class EchoScreen
{
    private static readonly string[] Speak = ["KONUŞ", "KONU", "KO"];
    private static readonly string[] Unsaid =
    [
        "Ağzını açıyorsun. Kalabalığın içinden Enver sana bakıyor.",
        "Adını söylemeye başlıyorsun. Ses çıkmıyor.",
        "Yerine dönüyorsun. Kar, öne attığın adımın izini dolduruyor."
    ];
    private static readonly Rectangle Paper = new(150, 60, 500, 420);
    private const int FlameNeeded = 46, FlameX = 474, FlameY = 297;   // Resimdeki alevin yeri.
    private PixelButton _speak = null!;
    private readonly List<PixelButton> _teeth = [];
    private int _said;                   // Kaç kez konuşmayı denedi.
    private int _line, _word;            // Mektupta parmağın bulunduğu yer.
    private int _flame, _cover;          // Alevin korunduğu süre ve avucun kapanma payı.
    private bool _handNear;
    private int _note = -1, _noteTick, _pick = -1;
    private bool _tuneDone;
    private string _tuneText = "";

    private EchoPlay Play => _ended ? EchoPlay.None : Page.Play;
    private bool PlayWaits => Play switch
    {
        EchoPlay.Silence => _said < Unsaid.Length,
        EchoPlay.Read => _line < Echoes.Letter.Length,
        EchoPlay.Flame => _flame < FlameNeeded,
        EchoPlay.Tune or EchoPlay.Music or EchoPlay.Stuck => !_tuneDone,
        _ => false
    };
    private string? PlayText => Play switch
    {
        EchoPlay.Silence when _said > 0 => Unsaid[_said - 1],
        EchoPlay.Flame when _flame >= FlameNeeded => "Enver ilk nefesi çekiyor. Savaş boyunca binlerce kez yaptıkları şey. İkisi de fark etmiyor.",
        EchoPlay.Tune when _tuneText != "" => _tuneText,
        _ => null
    };

    private void BuildPlay()
    {
        _speak = AddButton(new PixelButton(new Rectangle(300, 690, 200, 54), Speak[0], Say) { Skin = PixelButton.MedievalLarge, Visible = false });
        for (int i = 0; i < 5; i++)
        {
            int tooth = i;
            _teeth.Add(AddButton(new PixelButton(new Rectangle(235 + i * 68, 330, 58, 150), "", () => Pluck(tooth)) { Visible = false }));
        }
    }

    private void StartPlay()
    {
        _said = _line = _word = _flame = _cover = _noteTick = 0;
        _note = -1;
        _pick = Play == EchoPlay.Music ? Echoes.Tune[^1] : -1;
        _tuneDone = false;
        _tuneText = "";
        ShowPlayButtons();
    }

    private void ShowPlayButtons()
    {
        _speak.Visible = Play == EchoPlay.Silence && AllShown && _said < Unsaid.Length;
        if (_speak.Visible) _speak.Text = Speak[_said];
        foreach (var tooth in _teeth) tooth.Visible = Play == EchoPlay.Tune && !_tuneDone && _note >= Echoes.Tune.Length - 1 && _pick < 0;
    }

    private void Say()
    {
        _said++;
        CombatAudio.Play(CombatSound.Miss);
        ShowPlayButtons();
        PageTurned();
    }

    private void StepPlay()
    {
        if (Play == EchoPlay.Flame && AllShown && _flame < FlameNeeded)
        {
            // Avuç uzaktayken alev yeniden zayıflar ama sönmez.
            _cover = Math.Clamp(_cover + (_handNear ? 1 : -1), 0, 8);
            _flame = _cover >= 6 ? _flame + 1 : Math.Max(0, _flame - 1);
            if (_flame == FlameNeeded) { CombatAudio.Play(CombatSound.Heal); PageTurned(); }
        }
        if (Play is EchoPlay.Tune or EchoPlay.Music or EchoPlay.Stuck && AllShown && !_tuneDone && (_note < Echoes.Tune.Length - 1 || _pick >= 0) && ++_noteTick >= 9) NextNote();
        ShowPlayButtons();
    }

    // Ezgi her denemede baştan çalar. Son notada kırık dişin yerine oyuncunun seçtiği diş vurur.
    private void NextNote()
    {
        _noteTick = 0;
        _note++;
        int last = Echoes.Tune.Length - 1;
        if (_note < last) { CombatAudio.PlayNote(Echoes.Tune[_note]); return; }
        // Kutunun durduğu yerde yalnız sessizlik var.
        if (Play == EchoPlay.Stuck) { _tuneDone = true; PageTurned(); return; }
        if (_pick < 0) { CombatAudio.Play(CombatSound.Miss); return; }
        CombatAudio.PlayNote(_pick);
        if (Play == EchoPlay.Music) { _tuneDone = true; PageTurned(); }
        else if (_pick == Echoes.Tune[last]) { _tuneDone = true; _tuneText = "Son nota düştü. Ezgi, başladığı yere döndü."; PageTurned(); }
        else { _tuneText = "Ressam fırçasını kaldırmıyor. “O değil” diyor, sana bakmadan. “Başladığı yere dönerdi.”"; _pick = -1; }
    }

    private void Pluck(int tooth)
    {
        if (_pick >= 0 || _tuneDone) return;
        _pick = tooth;
        _note = -1;
        _noteTick = 4;
        ShowPlayButtons();
    }

    // Boş yere tıklama ve Enter: konuşmayı dener, bir kelime okur, avucu kapatır.
    private bool PressPlay()
    {
        if (!PlayWaits) return false;
        if (Play == EchoPlay.Silence) Say();
        else if (Play == EchoPlay.Read) ReadWord();
        else if (Play == EchoPlay.Flame) _handNear = true;
        // Dinlemek istemeyen beklemez.
        else if (Play is EchoPlay.Music or EchoPlay.Stuck) { _tuneDone = true; return false; }
        return true;
    }

    private bool KeyPlay(Keys key)
    {
        if (!PlayWaits || !AllShown) return false;
        if (Play == EchoPlay.Read && key == Keys.Right) { ReadWord(); return true; }
        if (Play == EchoPlay.Tune && key is >= Keys.D1 and <= Keys.D5 && _teeth[0].Visible) { Pluck(key - Keys.D1); return true; }
        return false;
    }

    private static string[] Words(int line) => Echoes.Letter[line].Split(' ');
    private void ReadWord()
    {
        if (++_word < Words(_line).Length) { Invalidate(); return; }
        _word = 0;
        _line++;
        CombatAudio.Play(CombatSound.PageBack);
        if (_line == Echoes.Letter.Length) PageTurned();
        Invalidate();
    }

    private static int RowY(int line) => Paper.Y + 58 + line * 66;
    private float WordRight(Graphics g, int line, int word) => Paper.X + 46 + g.MeasureString(string.Join(" ", Words(line).Take(word + 1)), UiTheme.Body).Width;
    private float[] _ends = [];          // Satırdaki kelimelerin sağ uçları, son çizimden.

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        Point p = ToLogical(e.Location);
        if (Play == EchoPlay.Flame) _handNear = Math.Abs(p.X - FlameX) < 70 && Math.Abs(p.Y - FlameY) < 70;
        // Parmak satırın üstünde soldan sağa ilerledikçe kelimeler açılır. Atlayarak okunmaz.
        if (Play == EchoPlay.Read && AllShown && _line < Echoes.Letter.Length && Math.Abs(p.Y - RowY(_line) - 12) < 26 && _word < _ends.Length
            && p.X >= _ends[_word] - 14 && p.X < _ends[Math.Min(_word + 1, _ends.Length - 1)] + 30) ReadWord();
    }

    private void DrawPlay(Graphics g)
    {
        if (Play == EchoPlay.Silence && _said > 0) UiTheme.Shade(g, Picture, _said * 34);
        else if (Play == EchoPlay.Read && AllShown) DrawLetter(g);
        else if (Play == EchoPlay.Flame && AllShown) DrawFlame(g);
        else if (Play is EchoPlay.Tune or EchoPlay.Music && AllShown) DrawComb(g);
    }

    private void DrawLetter(Graphics g)
    {
        UiTheme.Shade(g, Picture, 120);
        using (var paper = new SolidBrush(Color.FromArgb(226, 203, 156))) g.FillRectangle(paper, Paper);
        using (var rim = new Pen(Color.FromArgb(120, 84, 50), 4)) g.DrawRectangle(rim, Paper);
        for (int line = 0; line < Echoes.Letter.Length; line++)
        {
            string[] words = Words(line);
            int read = line < _line ? words.Length : line == _line ? _word : 0;
            float x = Paper.X + 46;
            for (int i = 0; i < words.Length; i++)
            {
                // Okunmamış harfler silik durur, Gorak için de öyleydiler.
                Color ink = i < read ? Color.FromArgb(52, 24, 18) : Color.FromArgb(186, 160, 118);
                using var brush = new SolidBrush(ink);
                g.DrawString(words[i], UiTheme.Body, brush, x, RowY(line));
                x = WordRight(g, line, i) + 5;
            }
            if (line == _line)
            {
                _ends = Enumerable.Range(0, words.Length).Select(i => WordRight(g, line, i)).ToArray();
                float finger = _word == 0 ? Paper.X + 40 : _ends[_word - 1];
                using var under = new Pen(Color.FromArgb(150, 92, 48), 3);
                g.DrawLine(under, Paper.X + 46, RowY(line) + 26, Math.Max(Paper.X + 47, finger), RowY(line) + 26);
                DrawFinger(g, (int)finger, RowY(line) + 28);
            }
        }
        // Mum, okunan satırlarla birlikte kısalır.
        int height = 120 - _line * 20, cx = 704, bottom = 470;
        using var wax = new SolidBrush(Color.FromArgb(236, 222, 190));
        using var fire = new SolidBrush(Color.FromArgb(255, 196, 92));
        using var core = new SolidBrush(Color.FromArgb(255, 244, 200));
        g.FillRectangle(wax, cx - 14, bottom - height, 28, height);
        int sway = _ticks / 3 % 3 - 1;
        g.FillRectangle(fire, cx - 6 + sway, bottom - height - 28, 12, 24);
        g.FillRectangle(core, cx - 2 + sway, bottom - height - 18, 5, 12);
        if (_line < Echoes.Letter.Length) UiTheme.DrawTextCentered(g, "SATIRI İZLE", UiTheme.Small, Color.FromArgb(110, 72, 44), new(Paper.X, Paper.Bottom - 40, Paper.Width, 26));
    }

    private static void DrawFinger(Graphics g, int x, int y)
    {
        // Sağ alttan uzanan iri bir işaret parmağı. Ucu satırın altına değer.
        using var skin = new SolidBrush(Color.FromArgb(112, 124, 92));
        using var light = new SolidBrush(Color.FromArgb(142, 152, 114));
        using var nail = new SolidBrush(Color.FromArgb(186, 178, 140));
        using var dark = new SolidBrush(Color.FromArgb(48, 54, 42));
        g.FillPolygon(dark, new Point[] { new(x - 13, y + 8), new(x - 8, y - 1), new(x + 9, y - 2), new(x + 19, y + 8), new(x + 74, y + 92), new(x + 22, y + 116) });
        g.FillPolygon(skin, new Point[] { new(x - 10, y + 9), new(x - 5, y + 2), new(x + 8, y + 1), new(x + 16, y + 10), new(x + 69, y + 92), new(x + 24, y + 111) });
        g.FillPolygon(light, new Point[] { new(x + 8, y + 6), new(x + 16, y + 10), new(x + 69, y + 92), new(x + 58, y + 96) });
        g.FillRectangle(nail, x - 4, y + 4, 11, 10);
        using var fold = new Pen(Color.FromArgb(78, 88, 64), 2);
        g.DrawLine(fold, x + 12, y + 48, x + 40, y + 38);
        g.DrawLine(fold, x + 14, y + 53, x + 40, y + 44);
    }

    private void DrawFlame(Graphics g)
    {
        if (_flame >= FlameNeeded) return;
        float strength = _cover / 8f;
        // Alev yattıkça ikisinin de yüzü karanlıkta kalır.
        UiTheme.Shade(g, Picture, 150 - (int)(130 * strength));
        // Rüzgâr çizgileri avuç kapanınca alevin yanından dolaşır.
        using (var wind = new Pen(Color.FromArgb(120, 214, 226, 240), 2))
            for (int i = 0; i < 9; i++)
            {
                int y = FlameY - 90 + i * 22, x = (i * 137 + _ticks * 16) % 960 - 120;
                if (strength > .6f && Math.Abs(y - FlameY) < 50 && x > FlameX - 150 && x < FlameX + 60) continue;
                g.DrawLine(wind, x, y, x + 70, y);
            }
        for (int r = 5; r > 0; r--)
        {
            using var glow = new SolidBrush(Color.FromArgb((int)(10 + 14 * strength), 255, 180, 80));
            int size = (int)(r * (16 + 20 * strength));
            g.FillEllipse(glow, FlameX - size, FlameY - size, size * 2, size * 2);
        }
        int lean = strength > .6f ? _ticks / 4 % 2 : 8 + _ticks % 5 * 2, tall = (int)(8 + 20 * strength);
        using (var fire = new SolidBrush(Color.FromArgb(255, 176, 66)))
        using (var core = new SolidBrush(Color.FromArgb(255, 240, 190)))
        {
            for (int i = 0; i < tall; i += 4) g.FillRectangle(fire, FlameX - 5 + lean * i / Math.Max(1, tall), FlameY - i, Math.Max(3, 11 - i * 8 / tall), 4);
            g.FillRectangle(core, FlameX - 2, FlameY - 6, 5, 8);
        }
        UiTheme.DrawTextCentered(g, "ELİNİ ALEVİN YANINDA TUT", UiTheme.Small, UiTheme.Gold, new(200, 446, 400, 28));
    }

    private void DrawComb(Graphics g)
    {
        int last = Echoes.Tune.Length - 1;
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new(196, 150, 408, 350));
        // Silindirin iğneleri ezginin biçimini gösterir. Son iğnenin karşısındaki diş kırıktır.
        using var brass = new SolidBrush(Color.FromArgb(150, 104, 44));
        using var pin = new SolidBrush(Color.FromArgb(255, 226, 150));
        using var played = new SolidBrush(Color.White);
        g.FillRectangle(brass, 226, 178, 348, 116);
        for (int i = 0; i <= last; i++)
        {
            int x = 248 + i * 42;
            if (i == last && Play == EchoPlay.Tune) { UiTheme.DrawTextCentered(g, _tuneDone ? "" : "?", UiTheme.Heading, UiTheme.Text, new(x - 14, 218, 38, 34)); if (!_tuneDone) continue; }
            g.FillRectangle(i <= _note ? played : pin, x, 268 - Echoes.Tune[i] * 20, 11, 11);
        }
        for (int i = 0; i < _teeth.Count; i++)
        {
            var b = _teeth[i].Bounds;
            bool now = _note >= 0 && _noteTick < 5 && (_note < last ? Echoes.Tune[_note] == i : _pick == i || _tuneDone && Echoes.Tune[last] == i);
            int length = 70 + (4 - i) * 16;
            using var steel = new SolidBrush(now ? Color.White : _teeth[i].IsHovered ? Color.FromArgb(236, 232, 214) : Color.FromArgb(150, 156, 164));
            g.FillRectangle(steel, b.X + 14, b.Y + (now ? 6 : 0), 30, length);
            if (_teeth[i].Visible) UiTheme.DrawTextCentered(g, (i + 1).ToString(), UiTheme.Small, UiTheme.Gold, new(b.X, b.Bottom - 4, b.Width, 22));
        }
    }

    protected override void DrawButton(Graphics g, PixelButton button)
    {
        if (!_teeth.Contains(button)) base.DrawButton(g, button);
    }

    internal void PluckForQa(int tooth) => Pluck(tooth);
    internal void CoverForQa(bool near) => _handNear = near;
}
