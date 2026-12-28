using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Sekiz ibadetin elle yapılan kısmı. Her birinin kendi küçük işi vardır, hiçbiri kaybedilmez, hepsi klavyeyle de yapılır.
internal sealed partial class FaithScreen
{
    private int _cups = 4;                 // Aharon: kervanın kefesindeki tas.
    private float _tilt;
    private int _burned;                   // Nymera: yanan mum, 0–3.
    private string _waited = "";
    private int _turn;                     // Tharok: silahın çeyrek dönüşü.
    private bool _armed;                   // Silah masaya kondu mu?
    private string _pear = "";             // Sylvaera: armuta ne oldu.
    private int _bars;                     // Morveth: üstü kapanan kelimeler.
    private readonly bool[] _moved = new bool[3];   // Eryndra: yer açan üç kişi.
    private readonly float[] _slide = new float[3];
    private bool _stranger, _chasers;
    private string _memory = "";           // Chronar: seçilen hatıra.
    private double _sand;
    private bool _flowing;

    private void ResetRite()
    {
        _cups = 4;
        _burned = _turn = _bars = 0;
        _waited = _pear = _memory = "";
        _armed = _stranger = _chasers = _flowing = false;
        _sand = 0;
        Array.Clear(_moved);
        Array.Clear(_slide);
        if (_god.Id == "sylvaera") _pear = Faith.LastRite(Session, "sylvaera");
        if (_god.Id == "aharon" && Faith.LastRite(Session, "aharon") is { Length: > 0 } last) _cups = last switch { "equal" => 3, "need" => 2, _ => 4 };
    }

    private string Named(string text) => StoryText.Format(Session, text);

    private void StartRite()
    {
        switch (_god.Id)
        {
            case "aharon": _cups = 4; WeighPage(); break;
            case "nymera": Say(["Sandalyeye oturdun. Yaşlı adam gözünü açtı, sana baktı. “Kimi bekliyorsun?” Bu soruyu hep onlara sorarlar. Bu sefer o sordu."], AskWaiting); break;
            case "tharok": Say(["K|“Âdet şu: Masaya oturan silahını da koyar. Nasıl koyduğu kendi bileceği iş.”\nO|“Ama biz bakarız.”"], () => { _armed = true; TurnPage(); }); break;
            case "sylvaera": _pear = ""; Say(["K|“Bu armut dünden geçti. Yarın da daha çok geçecek. Ne yapalım onu?”"], PearPage); break;
            case "vaelith": Say(["Ustanın defterinde şöyle yazıyor: “Kar, yalnız olduğunu anladığı gece yağar.” Gnomunkinde: “Kar, hava iki derece soğuyunca yağar. Kırk bir denemenin otuz sekizinde.”",
                "K|“Ortadaki boş satır gelenindir. Bildiğin bir şeyi yaz. Bir sonraki gelen okusun.”"], WritePage); break;
            case "morveth": Say(["Islık çalıyorsun, sesin üç kere geri geliyor. Maskenin önünde çalıyorsun. Gelmiyor."], WhisperPage); break;
            case "eryndra": Say(["K|“Kapıda biri daha var, ama sıra dolu. Şunlara söylesen de biraz kaysalar?”"], BenchPage); break;
            default: ReadBack(); break;
        }
    }

    private void Finish(string choice)
    {
        string[] lines = Faith.Rite(Session, _god.Id, choice);
        Host.Autosave();
        Say([.. lines.Select(Named), "Kalktığında omuzların hafifti. Bu gece kâbus gelmez."], Hub);
    }

    private float Lean => Math.Clamp((Faith.Cups - 2 * _cups) / 4f, -1, 1);
    // İbadetten vazgeçmek bedelsizdir, günün hakkı da harcanmaz.
    private void GiveUp(int x = 90) => Low(x, 260, "VAZGEÇ", Hub);

    // ---- Aharon: su payını tasla tart ----
    private void WeighPage()
    {
        Stand($"Dünkü pay: kervana dört tas, aşağı mahalleye iki. Kefeye tıkla, bir tas öteki yana geçsin.\nŞimdi: kervan {_cups}, mahalle {Faith.Cups - _cups}.", Hub);
        Target(FaithArt.Pan(-1, 0) with { Y = 190, Height = 130 }, "Kervanın kefesi", () => Pour(-1), "Buradan bir tas al, mahalleye ver.").Enabled = _cups > 1;
        Target(FaithArt.Pan(1, 0) with { Y = 190, Height = 130 }, "Mahallenin kefesi", () => Pour(1), "Buradan bir tas al, kervana ver.").Enabled = _cups < Faith.Cups - 1;
        GiveUp();
        Low(450, 260, "BÖYLE KALSIN", () => Finish(Faith.Share(_cups)));
    }
    private void Pour(int from)
    {
        _cups += from;
        CombatAudio.Play(CombatSound.Select);
        WeighPage();
    }

    // ---- Nymera: mum bitene kadar otur ----
    private void AskWaiting() => Choose("“Kimi bekliyorsun?”", Hub, [.. Faith.Waits.Where(x => x.Id != "person" || Session.Story.Remembered is not null)
        .Select(x => (Named(x.Label), (Action)(() => { _waited = x.Id; Say([Named(x.Text)], SitPage); }), ""))]);
    private void SitPage() => Choose(_burned == 0 ? "Mum yeni yakılmış. Sabaha üç saat var." : Faith.Vigil[_burned - 1], () => Finish($"{_waited}:{_burned}"),
        ("Yanında kal · 1 saat", () =>
        {
            _burned++;
            if (_burned == Faith.Candles) Finish($"{_waited}:{_burned}"); else SitPage();
        }, ""), (_burned == 0 ? "Kalk" : $"Kalk · {_burned} saat oturdun", () => Finish($"{_waited}:{_burned}"), ""));

    // ---- Tharok: silahını masaya koy ----
    private static readonly string[] Turns = ["Kabzası sana dönük.", "Yana dönük, kabzası boşlukta.", "Kabzası karşıya dönük.", "Yana dönük, ucu boşlukta."],
        Palms = ["Avucun kapalı, sana dönük.", "Yan yatmış, kimseye bakmıyor.", "Avucun açık, karşıya dönük.", "Yan yatmış, parmakların kenarda."];
    private string Turned => (Session.Player.EquippedWeapon is null ? Palms : Turns)[_turn];
    private void TurnPage()
    {
        Stand($"{Faith.Arm(Session)} masada. {Turned}\nÇevirmek için ona tıkla.", Hub);
        Target(WeaponSpot, Faith.Arm(Session), () => { _turn = (_turn + 1) % 4; CombatAudio.Play(CombatSound.Select); TurnPage(); }, Turned + " Çevirmek için tıkla.");
        GiveUp();
        Low(450, 260, "BÖYLE BIRAK", () => Finish(_turn switch { 0 => "self", 2 => "toward", _ => "across" }));
    }
    private static readonly Rectangle WeaponSpot = new(424, 456, 128, 128);

    // ---- Sylvaera: geçkin armut ----
    private void PearPage()
    {
        Stand("Armut avucunda ağır ve yumuşak. Toprağa, kendine ya da oyuğun ağzına.", Hub);
        Target(new(330, 494, 92, 52), "Toprak", () => Give("bury"), "Göm.");
        Target(new(566, 492, 88, 88), "Armut", () => Give("eat"), "Ye.");
        Target(new(648, 320, 100, 176), "Oyuğun ağzı", () => Give("leave"), "Oradakine bırak.");
        GiveUp(270);
        void Give(string choice) { _pear = choice; Finish(choice); }
    }

    // ---- Vaelith: boş satır ----
    private void WritePage() => Choose("Yaşayarak öğrendiğin ne var?", Hub, [.. Faith.Facts(Session).Select(x => ($"“{x.Text}”", (Action)(() => Finish("fact:" + x.Id)), "")),
        ("Bir soru yaz", () => Finish("ask"), "")]);

    // ---- Morveth: fısıltı. Ne söylendiği ekranda da görünmez, her basışta biraz daha kapanır ----
    private static readonly string[] Redacted = ["Bunu ■■■■■■ ■■■■■■■", "Bunu ■■■■■■ ■■■■■■■, çünkü ■■ ■■■■ ■■■■■", "■■■■ ■■■■■■ ■■■■■■■, ■■■■■ ■■ ■■■■ ■■■■■"];
    private void WhisperPage() => Choose("Maskenin kulağı yok. Yine de eğiliyorsun.", Hub, ("Kimseye söylemediğini fısılda", () => { _bars = 0; Cover(); }, ""), ("Hiçbir şey söyleme", () => Finish("nothing"), ""));
    private void Cover()
    {
        if (_bars == Redacted.Length) { Finish("whisper"); return; }
        Say(["“" + Redacted[_bars++] + "”"], Cover);
    }

    // ---- Eryndra: sırada yer aç ----
    private static readonly Rectangle[] Seats = [new(250, 330, 150, 150), new(388, 330, 150, 150), new(526, 330, 150, 150)];
    private static readonly int[] Shift = [-42, 30, 64];
    private Rectangle Seat(int i) => Seats[i] with { X = Seats[i].X + (int)(Shift[i] * _slide[i]) };
    private void BenchPage()
    {
        int left = _moved.Count(x => !x);
        if (left == 0)
        {
            _stranger = true;
            Say(["Bir kişilik yer açıldı. Ortada, sıcak kısmında."], () => { _chasers = true; Say([Faith.Stranger], () => Choose("İki adam cevap bekliyor.", null, [.. Faith.Answers.Select(x => (x.Label, (Action)(() => Finish(x.Id)), ""))])); });
            return;
        }
        Stand(left == 3 ? "Sıra dar, gece uzun. Uyuyanlara tek tek dokun." : $"Biraz daha. {left} kişi kaldı.", Hub);
        for (int i = 0; i < 3; i++)
        {
            int who = i;
            if (_moved[i]) continue;
            Target(Seats[i] with { Y = Seats[i].Y + 6, Height = 132 }, Faith.Sleepers[i].Name, () => { _moved[who] = true; CombatAudio.Play(CombatSound.PageForward); Say([Faith.Sleepers[who].Text], BenchPage); }, "Biraz kayar mısın?");
        }
        GiveUp(270);
    }

    // ---- Chronar: önce eski satır okunur, sonra bir hatıra seçilir ve kum çevrilir ----
    private void ReadBack()
    {
        if (Faith.Quiz(Session) is not { } quiz) { Say(["K|“Çevirmeden önce bir şey seç. Kum akarken yalnız o senin. Gerisi bu kum boyunca bende.”"], PickMemory); return; }
        void Answer(bool said) => Say([Faith.AnswerQuiz(Session, said)], PickMemory);
        Say(["Osmund defterini açıyor, satırını parmağıyla buluyor."], () => Choose($"K|“Geçen sefer şunu seçmiştin: ‘{quiz.Text}’ Böyle miydi?”", Hub,
            ("“Böyleydi.”", () => Answer(true), ""), ("“Yanlış yazmışsın.”", () => Answer(false), "")));
    }
    private void PickMemory() => Choose("Neyi hatırlayacaksın?", Hub, [.. Faith.Memories(Session).Select(x => (x.Text, (Action)(() => { _memory = x.Id; SandPage(); }), ""))]);
    private void SandPage()
    {
        string held = $"“{Faith.Memories(Session).Single(x => x.Id == _memory).Text}”\nKum saatini çevir.";
        Stand(held, PickMemory);
        Target(_stage.Object, "Kum saatini çevir", () => { _flowing = true; _sand = 0; CombatAudio.Play(CombatSound.PageForward); Say(["Kum akıyor. Çok ses çıkarmıyor, ama duyuyorsun."], () => { _sand = 1; Finish("keep:" + _memory); }); }, held);
        GiveUp(270);
        FocusTarget(0);
    }

    protected override void Animate()
    {
        _tilt += (Lean - _tilt) * .22f;
        for (int i = 0; i < 3; i++) if (_moved[i]) _slide[i] = Math.Min(1, _slide[i] + .12f);
        if (_flowing && _sand < 1) _sand = Math.Min(1, _sand + .012);
    }

    // ---- Sahne ----
    private void DrawRite(Graphics g)
    {
        switch (_god.Id)
        {
            case "aharon":
                FaithArt.Scale(g, _tilt, _cups, Faith.Cups - _cups);
                DrawPeople(g);
                break;
            case "nymera":
                DrawPeople(g);
                FaithArt.ChairAt(g, 344, 372, 7);
                FaithArt.Candle(g, 500, 540, _burned, Tick);
                break;
            case "tharok":
                DrawPeople(g);
                FaithArt.Plank(g, new(0, 474, 800, 126), 0x9a6c46, 0x6e4730, 0x45291f);
                FaithArt.Symbol(g, "tharok", 244, 470, 7);
                if (_armed) FaithArt.Turned(g, Images.Get(Session.Player.EquippedWeapon is { } weapon ? InventoryScreen.ItemIcon(weapon) : "ui/assets/icons/classes/class-monk_normal.png"), WeaponSpot, _turn);
                break;
            case "sylvaera":
                FaithArt.Glow(g, 484, 410, 120, Color.FromArgb(70, 214, 240, 236));
                FaithArt.Symbol(g, "sylvaera", 420, 356, 8);
                if (_pear == "leave") { FaithArt.HedgehogAt(g, 640, 474, 6); FaithArt.AcornAt(g, 598, 494, 5); }
                else if (_pear == "bury") { if (Faith.Sprouted(Session)) FaithArt.SproutAt(g, 342, 490, 6); FaithArt.Box(g, 0x2c1e18, 334, 528, 84, 14); FaithArt.Box(g, 0x5a3e2c, 338, 526, 76, 10); }
                else if (_pear == "")
                {
                    FaithArt.Box(g, 0x1a1118, 334, 518, 84, 20); FaithArt.Box(g, 0x1a1118, 346, 508, 60, 12); FaithArt.Box(g, 0x4a3426, 338, 520, 76, 14); FaithArt.Box(g, 0x5d4130, 350, 512, 52, 12); FaithArt.Box(g, 0x7d5a40, 354, 512, 34, 4);
                    FaithArt.PearAt(g, 574, 498, 7);
                }
                DrawPeople(g);
                break;
            case "vaelith":
                FaithArt.Box(g, 0x1a1118, 196, 338, 108, 74); FaithArt.Box(g, 0x7a4630, 200, 342, 100, 66); FaithArt.Box(g, 0xf2e2bd, 206, 346, 88, 56);
                FaithArt.Box(g, 0x1a1118, 498, 338, 108, 74); FaithArt.Box(g, 0x3f6b58, 502, 342, 100, 66); FaithArt.Box(g, 0xefe8d8, 508, 346, 88, 56);
                for (int i = 0; i < 6; i++)
                {
                    FaithArt.Box(g, 0x3c3460, 212, 352 + i * 8, 74 - i * 17 % 26, 3);
                    FaithArt.Box(g, 0x8a8890, 514 + i * 5 % 9, 352 + i * 8, 60 - i * 23 % 30, 3);
                }
                FaithArt.Symbol(g, "vaelith", 344, 322, 7);
                DrawPeople(g);
                break;
            case "morveth":
                FaithArt.Glow(g, 400, 260, 170, Color.FromArgb(150, 10, 6, 22));
                FaithArt.Symbol(g, "morveth", 336, 196, 8);
                // Sudaki yansıma, maskenin kendisinden biraz geç kımıldar.
                var state = g.Save();
                g.TranslateTransform(336 + (int)(Math.Sin(Tick * .07) * 3) * 2, 548);
                g.ScaleTransform(1, -1);
                FaithArt.Symbol(g, "morveth", 0, 0, 8, alpha: 64);
                g.Restore(state);
                DrawPeople(g);
                break;
            case "eryndra": DrawBench(g); break;
            default:
                DrawPeople(g);
                FaithArt.Hourglass(g, 392, 300, 8, _flowing ? _sand : Faith.CanRite(Session, "chronar") ? 0 : 1);
                break;
        }
    }

    // Uyuyanlar ayaktaki çizimlerin üst yarısıdır, dizleri sıranın tahtasının arkasında kalır.
    private static readonly string[] SleeperArt = ["civilian/male/civilian-dockworker-male", "civilian/female/civilian-villager-elder-female", "civilian/female/civilian-villager-young-female"];
    private void DrawBench(Graphics g)
    {
        const string people = "characters/npc-sprites-v1/sprites/";
        FaithArt.Symbol(g, "eryndra", 352, 86, 6);
        if (_chasers)
            foreach (int x in new[] { 604, 676 })
                if (Images.Get(people + (x == 604 ? "civilian/male/civilian-traveler-male" : "profession/male/profession-carpenter-artisan-male") + "-npc-v1.png") is { } man)
                    FaithArt.Tinted(g, man, new(x, 236, 184, 184), new(8, 8, man.Width - 16, man.Height - 16), Color.FromArgb(14, 22, 34), .82f);
        for (int i = 0; i < 3; i++)
            if (Images.Get(people + SleeperArt[i] + "-npc-v1.png") is { } sleeper)
            {
                var seat = Seat(i);
                int breath = (int)(Math.Sin(Tick * .09 + i * 2) * 2);
                g.DrawImage(sleeper, new Rectangle(seat.X, seat.Y + breath, 150, 150), new Rectangle(8, 8, sleeper.Width - 16, sleeper.Height - 16), GraphicsUnit.Pixel);
                if (i == 0) DrawCrate(g, seat, _moved[0]);
            }
        if (_stranger && Images.Get(people + "civilian/male/civilian-refugee-male-npc-v1.png") is { } wet) g.DrawImage(wet, new Rectangle(322, 326, 154, 154), new Rectangle(8, 8, wet.Width - 16, wet.Height - 16), GraphicsUnit.Pixel);
        FaithArt.Plank(g, new(190, 452, 560, 34), 0xb08357, 0x81583a, 0x553524);
        FaithArt.Box(g, 0x1a1118, 220, 490, 26, 92); FaithArt.Box(g, 0x6a452f, 224, 490, 18, 88);
        FaithArt.Box(g, 0x1a1118, 694, 490, 26, 92); FaithArt.Box(g, 0x6a452f, 698, 490, 18, 88);
        FaithArt.HenAt(g, _moved[1] ? 480 : 420, _moved[1] ? 396 : 504, _moved[1] ? 4 : 6);
        DrawPeople(g);
    }

    private static void DrawCrate(Graphics g, Rectangle seat, bool lap)
    {
        int x = lap ? seat.X + 46 : seat.Right - 22, y = lap ? 404 : 396;
        FaithArt.Box(g, 0x1a1118, x, y, 58, 52);
        FaithArt.Box(g, 0xa87a4c, x + 4, y + 4, 50, 44);
        FaithArt.Box(g, 0x6d4a30, x + 4, y + 22, 50, 5);
        FaithArt.Box(g, 0x6d4a30, x + 26, y + 4, 5, 44);
    }
}
