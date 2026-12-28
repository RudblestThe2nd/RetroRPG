using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace RetroRpg.Game;

internal enum PanelStyle { PurpleHeader, Stone, StoneWood, GoldFrame }

// Ortak renkler, yazı tipleri ve çizim yardımcıları. Çerçeveler ui/assets/frames içindeki gerçek görsellerdir.
internal static class UiTheme
{
    public static readonly Color Background = Color.FromArgb(30, 29, 28);
    public static readonly Color Gold = Color.FromArgb(255, 201, 124);
    public static readonly Color Text = Color.FromArgb(255, 242, 216);
    public static readonly Color Muted = Color.FromArgb(215, 198, 180);
    public static readonly Color Danger = Color.FromArgb(253, 113, 99);
    public static readonly Color Success = Color.FromArgb(117, 230, 151);
    public static readonly Color Ink = Color.FromArgb(18, 16, 20);

    private static readonly PrivateFontCollection PixelFonts = new();
    private static bool _fontInitialized;

    public static Font Title { get; private set; } = new("Consolas", 20, FontStyle.Bold);
    public static Font Heading { get; private set; } = new("Consolas", 13, FontStyle.Bold);
    public static Font Body { get; private set; } = new("Consolas", 11, FontStyle.Bold);
    public static Font Small { get; private set; } = new("Consolas", 9, FontStyle.Bold);

    private static Font Compact { get; set; } = Small;
    private static readonly Font ClearBody = new("Tahoma",19,FontStyle.Regular,GraphicsUnit.Pixel);
    private static readonly Font ClearSmall = new("Tahoma",17,FontStyle.Regular,GraphicsUnit.Pixel);
    private static readonly Font ClearCompact = new("Tahoma",15,FontStyle.Regular,GraphicsUnit.Pixel);
    public static bool ReadingMode { get; set; }
    internal static Font Readable(Font font)
    {
        if (!ReadingMode) return font;
        if (font==Body) return ClearBody;
        if (font==Small) return ClearSmall;
        return font==Compact ? ClearCompact : font;
    }
    public static void Initialize(string gameDesignRoot)
    {
        if (_fontInitialized) return;
        _fontInitialized = true;
        string fontPath = Path.Combine(gameDesignRoot, "ui", "assets", "fonts", "KaderYollari.ttf"); // Çizimleri: tools/KaderFont.py
        if (!File.Exists(fontPath)) return;

        try
        {
            PixelFonts.AddFontFile(fontPath);
            FontFamily family = PixelFonts.Families[0];
            FontStyle bold = family.IsStyleAvailable(FontStyle.Bold) ? FontStyle.Bold : FontStyle.Regular;
            Title = new Font(family, 32, bold, GraphicsUnit.Pixel);
            Heading = new Font(family, 23, bold, GraphicsUnit.Pixel);
            Body = new Font(family, 20, bold, GraphicsUnit.Pixel);
            Small = new Font(family, 17, bold, GraphicsUnit.Pixel);
            Compact = new Font(family, 15, bold, GraphicsUnit.Pixel);
        }
        catch (ArgumentException)
        {
            // Font okunamazsa oyun güvenli varsayılanlarla açılmaya devam eder.
        }
    }

    public static void Prepare(Graphics g)
    {
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.None;
        g.SmoothingMode = SmoothingMode.None;
        // GridFit harfleri tam piksele yuvarlar ve farkı kelime aralarından alır, küçük yazıda kelimeler birleşir.
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
    }

    public static void DrawText(Graphics g, string text, Font font, Color color, float x, float y)
    {
        var origin = new Rectangle((int)MathF.Round(x), (int)MathF.Round(y), 1, 1);
        if (ExpandArea(g, ref origin, out var saved))
        {
            try { DrawText(g,text,font,color,origin.X,origin.Y); }
            finally { g.Restore(saved!); }
            return;
        }
        font=Readable(font);
        using var shadow = new SolidBrush(Color.FromArgb(220, 0, 0, 0));
        using var brush = new SolidBrush(color);
        int px = (int)MathF.Round(x), py = (int)MathF.Round(y);
        g.DrawString(text, font, shadow, px + 1, py + 1);
        g.DrawString(text, font, brush, px, py);
    }

    // Aynı ölçüm ve çizim kuralları düğmeler, parşömen ve diyaloglar için geçerlidir.
    public static List<string> OverflowReports { get; } = [];
    public static string ScreenName { get; set; } = "";

    public static void DrawTextCentered(Graphics g, string text, Font font, Color color, Rectangle area) =>
        Label(g,text,font,color,area,wrap:false);

    public static void DrawWrapped(Graphics g, string text, Font font, Color color, Rectangle area) =>
        Label(g,text,font,color,area,left:true);

    public static void DrawWrappedCentered(Graphics g, string text, Font font, Color color, Rectangle area) =>
        Label(g,text,font,color,area);

    public static void DrawWrappedFit(Graphics g, string text, Font font, Font fallback, Color color, Rectangle area, bool ink=false) =>
        Label(g,text,font,color,area,ink:ink,fallback:fallback);

    public static void DrawLeft(Graphics g, string text, Font font, Font fallback, Color color, Rectangle area, bool ink=false) =>
        Label(g,text,font,color,area,left:true,ink:ink,fallback:fallback);

    public static void DrawInkCentered(Graphics g, string text, Font font, Color color, Rectangle area) =>
        Label(g,text,font,color,area,ink:true);

    // Sarılmış yazının tuttuğu yükseklik. Paragrafları alt alta dizen ekranlar kullanır.
    public static int TextHeight(Graphics g, string text, Font font, int width)
    {
        using var format=new StringFormat(StringFormat.GenericTypographic) { FormatFlags=0 };
        return (int)Math.Ceiling(g.MeasureString(text,Readable(font),width,format).Height);
    }

    private static void Label(Graphics g,string text,Font font,Color color,Rectangle area,
        bool wrap=true,bool ink=false,bool left=false,Font? fallback=null)
    {
        if (string.IsNullOrEmpty(text) || area.Width<=0 || area.Height<=0) return;
        if (ExpandArea(g, ref area, out var saved))
        {
            try { Label(g,text,font,color,area,wrap,ink,left,fallback); }
            finally { g.Restore(saved!); }
            return;
        }
        using var format=new StringFormat(StringFormat.GenericTypographic)
        {
            Alignment=left ? StringAlignment.Near : StringAlignment.Center,
            LineAlignment=StringAlignment.Near,
            Trimming=StringTrimming.None,
            FormatFlags=wrap ? 0 : StringFormatFlags.NoWrap
        };
        // Yalnız kısa ve dar etiketlerde kompakt boyuta kadar in.
        bool Fits(Font f)
        {
            SizeF size=g.MeasureString(text,Readable(f),wrap ? area.Width : 10000,format);
            return size.Width<=area.Width+1 && size.Height<=area.Height+2;
        }
        Font face=font;
        if(!Fits(face))
        {
            if (face.Size>Heading.Size && Fits(Heading)) face=Heading;
            else if (face.Size>Body.Size && Fits(Body)) face=Body;
            else if (fallback!=null && Fits(fallback)) face=fallback;
            else if (Fits(Small)) face=Small;
            else if (!wrap && !text.Contains('\n') && area.Height>=40)
            {
                Label(g,text,font,color,area,wrap:true,ink:ink,left:left);
                return;
            }
            else
            {
                face=Compact;
                if (!Fits(face) && ScreenName.Length>0)
                {
                    string report=$"{ScreenName} {area} {text.Replace('\n',' ')}";
                    if (!OverflowReports.Contains(report)) OverflowReports.Add(report);
                }
            }
        }
        face=Readable(face);
        int height=(int)Math.Ceiling(g.MeasureString(text,face,area.Width,format).Height);
        if (!left) area.Y+=Math.Max(0,(area.Height-height)/2);
        area.Height=Math.Min(area.Height+2,height+2);
        if (!ink)
        {
            using var shadow=new SolidBrush(Color.FromArgb(210,0,0,0));
            g.DrawString(text,face,shadow,new RectangleF(area.X+1,area.Y+1,area.Width,area.Height),format);
        }
        using var brush=new SolidBrush(color);
        g.DrawString(text,face,brush,area,format);
    }

    public static void DrawPanel(Graphics g, UiImages images, PanelStyle style, Rectangle dest)
    {
        DrawFrame(g, dest, style == PanelStyle.StoneWood ? Color.FromArgb(45, 36, 31) : Background,
            Color.FromArgb(156, 108, 74), style != PanelStyle.Stone);
    }

    // Tek ve çift piksel basamakları çerçevenin boyutundan bağımsız kalır.
    private static void DrawFrame(Graphics g, Rectangle area, Color fill, Color edge, bool ornament)
    {
        int l = area.Left, r = area.Right - 1, t = area.Top, b = area.Bottom - 1;
        Point[] corners = [new(l + 4,t), new(r - 4,t), new(r,t + 4), new(r,b - 4),
            new(r - 4,b), new(l + 4,b), new(l,b - 4), new(l,t + 4)];
        using var surface = new SolidBrush(fill);
        using var bronze = new Pen(edge);
        using var bevel = new Pen(Color.FromArgb(88, 63, 51));
        using var glint = new SolidBrush(ControlPaint.Light(edge));
        g.FillPolygon(surface, corners);
        g.DrawPolygon(bronze, corners);
        g.DrawRectangle(bevel, l + 3, t + 3, area.Width - 7, area.Height - 7);
        foreach (int x in new[] { l + 4, r - 5 })
            foreach (int y in new[] { t + 4, b - 5 })
                g.FillRectangle(glint, x, y, 2, 2);
        if (!ornament || area.Width < 120 || area.Height < 36) return;
        int mid = (l + r) / 2;
        for (int hand = -1; hand <= 1; hand += 2)
        {
            Point[] scroll = [new(mid,t + 7), new(mid + hand * 4,t + 3), new(mid + hand * 8,t + 6),
                new(mid + hand * 12,t + 2), new(mid + hand * 20,t + 2), new(mid + hand * 23,t + 4),
                new(mid + hand * 31,t + 4)];
            g.DrawLines(bronze, scroll);
            g.FillRectangle(glint, mid + hand * 13, t + 1, 3, 1);
        }
    }

    public static void DrawNineSlice(Graphics g, Image image, Rectangle dest, int left, int top, int right, int bottom)
    {
        int sw = image.Width, sh = image.Height;
        int[] sx = [0, left, sw - right, sw];
        int[] sy = [0, top, sh - bottom, sh];
        int[] dx = [dest.Left, dest.Left + left, dest.Right - right, dest.Right];
        int[] dy = [dest.Top, dest.Top + top, dest.Bottom - bottom, dest.Bottom];
        for (int row = 0; row < 3; row++)
            for (int col = 0; col < 3; col++)
            {
                var source = Rectangle.FromLTRB(sx[col], sy[row], sx[col + 1], sy[row + 1]);
                var target = Rectangle.FromLTRB(dx[col], dy[row], dx[col + 1], dy[row + 1]);
                if (source.Width > 0 && source.Height > 0 && target.Width > 0 && target.Height > 0)
                    g.DrawImage(image, target, source, GraphicsUnit.Pixel);
            }
    }

    public static void DrawStoryPicture(Graphics g, UiImages images, string path, int height)
    {
        var image = images.Get(path);
        if (image is not null && image.Width > image.Height)
        {
            DrawImage(g, image, new Rectangle(0,0,800,height));
            return;
        }
        DrawImage(g, images.Get("assets/final-production-v6/story/cinematics/story-pillars.png"),
            new Rectangle(0,0,800,height));
        int side = height - 24;
        int left = (800-side)/2;
        using var edge = new Pen(Color.FromArgb(188,135,80),2);
        g.DrawRectangle(edge,left-3,1,side+6,side+6);
        DrawImage(g,image,new Rectangle(left,4,side,side));
    }

    public static void DrawImage(Graphics g, Image? image, Rectangle dest)
    {
        if (image is null) DrawMissingBox(g, dest);
        else g.DrawImage(image, dest);
    }

    // Görseli oranını koruyarak alana sığdırır ve ortalar.
    // Yerleşim yatayda genişler. Yazı ve simgeler yeni kutuda doğal oranlarıyla çizilir.
    private static bool ExpandArea(Graphics g, ref Rectangle area, out GraphicsState? saved)
    {
        saved = null;
        using var matrix = g.Transform;
        var m = matrix.Elements;
        if (m[0] <= 1.001f || m[1] != 0 || m[2] != 0 || m[3] != 1) return false;
        int left = (int)Math.Round(area.Left * m[0]);
        area = Rectangle.FromLTRB(left, area.Top, (int)Math.Round(area.Right * m[0]), area.Bottom);
        saved = g.Save();
        g.ResetTransform();
        g.TranslateTransform(m[4],m[5]);
        return true;
    }

    public static void DrawImageFit(Graphics g, Image? image, Rectangle area, bool trimEdges = false)
    {
        if (ExpandArea(g, ref area, out var saved))
        {
            try { DrawImageFit(g,image,area,trimEdges); }
            finally { g.Restore(saved!); }
            return;
        }
        if (image is null)
        {
            DrawMissingBox(g, area);
            return;
        }
        float scale = Math.Min((float)area.Width / image.Width, (float)area.Height / image.Height);
        int width = (int)(image.Width * scale), height = (int)(image.Height * scale);
        // Bütün oyun assetleri piksel-arttır; küçültmede de yumuşatma yapılmaz.
        InterpolationMode previous = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        var target = new Rectangle(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2, width, height);
        if (trimEdges)
        {
            // Bazı atlas hücrelerinin kenarlarında komşu simgenin bir satırı kalmış.
            int inset = Math.Max(1, Math.Min(image.Width, image.Height) / 30);
            g.DrawImage(image, target, Rectangle.Inflate(new Rectangle(Point.Empty, image.Size), -inset, -inset), GraphicsUnit.Pixel);
        }
        else g.DrawImage(image, target);
        g.InterpolationMode = previous;
    }

    // Eski, daha yumuşak karakter karelerini sahnede iki kat piksel ızgarasına oturtur.
    public static void DrawPixelatedSprite(Graphics g, Image? image, Rectangle area, int pixelScale = 2, BattleWounds wounds = default)
    {
        if (image is null)
        {
            DrawMissingBox(g, area);
            return;
        }

        int lowWidth = Math.Max(1, area.Width / pixelScale);
        int lowHeight = Math.Max(1, area.Height / pixelScale);
        using var low = new Bitmap(lowWidth, lowHeight, PixelFormat.Format32bppArgb);
        using (Graphics buffer = Graphics.FromImage(low))
        {
            buffer.Clear(Color.Transparent);
            buffer.CompositingMode = CompositingMode.SourceCopy;
            buffer.InterpolationMode = InterpolationMode.NearestNeighbor;
            buffer.PixelOffsetMode = PixelOffsetMode.Half;
            buffer.DrawImage(image, new Rectangle(0, 0, lowWidth, lowHeight));
        }

        // Pikseller toplu okunup yazılır. Tek tek okumak savaş karesinin en pahalı işiydi.
        int top = lowHeight, bottom = -1;
        var data = low.LockBits(new(0, 0, lowWidth, lowHeight), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
        var pixels = new int[lowWidth * lowHeight];
        Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
        for (int y = 0, i = 0; y < lowHeight; y++)
            for (int x = 0; x < lowWidth; x++, i++)
            {
                int color = pixels[i];
                if (color >>> 24 < 96)
                {
                    pixels[i] = 0xffffff;
                    continue;
                }
                int r = color >> 16 & 0xf0;
                int green = color >> 8 & 0xf0;
                int b = color & 0xf0;
                if (wounds.Stage > 0)
                {
                    top = Math.Min(top, y);
                    bottom = y;
                }
                if (wounds.Flash > 0)
                {
                    r += (240 - r) * wounds.Flash / 7;
                    green += (16 - green) * wounds.Flash / 7;
                    b += (24 - b) * wounds.Flash / 7;
                }
                pixels[i] = unchecked((int)0xff000000) | r << 16 | green << 8 | b;
            }
        Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
        low.UnlockBits(data);
        wounds.DrawMarks(low, top, bottom);

        InterpolationMode previous = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.DrawImage(low, area, new Rectangle(0, 0, low.Width, low.Height), GraphicsUnit.Pixel);
        g.InterpolationMode = previous;
    }

    public static void DrawBar(Graphics g, Rectangle area, int value, int max, Color fill)
    {
        using var back = new SolidBrush(Color.FromArgb(36, 29, 27));
        using var front = new SolidBrush(fill);
        using var light = new Pen(ControlPaint.Light(fill));
        using var border = new Pen(Gold);
        g.FillRectangle(back, area);
        var inner = Rectangle.Inflate(area, -2, -2);
        int width = max <= 0 ? 0 : inner.Width * Math.Clamp(value, 0, max) / max;
        if (width > 0)
        {
            g.FillRectangle(front, inner.X, inner.Y, width, inner.Height);
            g.DrawLine(light, inner.Left, inner.Top, inner.Left + width - 1, inner.Top);
        }
        g.DrawRectangle(border, area.X, area.Y, area.Width - 1, area.Height - 1);
    }

    public static void DrawDiceQuestion(Graphics g, Rectangle area)
    {
        Rectangle center = Rectangle.Inflate(area, -22, -7);
        using var disk = new SolidBrush(Color.FromArgb(235, 28, 20, 38));
        g.FillEllipse(disk, center);
        DrawTextCentered(g, "?", Title, Color.White, center);
    }

    // Hikâyede ve yoldaki karşılaşmalarda aynı kontrolü ve aynı zar yüzünü göster.
    public static void DrawSkillCheck(Graphics g, UiImages images, string title,
        RetroRpg.Core.Combat.D20Roll roll, int difficulty, int ticks)
    {
        DrawImage(g, images.Get("assets/final-production-v5/ui/modals/runtime-800/dice-result-panel-v1.png"),
            new(150, 100, 500, 570));
        DrawTextCentered(g, "YETENEK ZARI", Heading, Text, new(291, 151, 218, 33));
        RollingD20.Draw(g, new(305, 217, 190, 190), roll.RawValue, ticks);
        bool reveal = RollingD20.Landed(ticks);
        bool success = RetroRpg.Core.Story.SkillCheckStoryEvent.Succeeds(roll, difficulty);
        string[] labels = ["ZAR", $"TOPLAM ({roll.Bonus:+0;-0;+0})", "ZORLUK"];
        string[] numbers = [reveal ? roll.RawValue.ToString() : "…", reveal ? roll.Total.ToString() : "…", difficulty.ToString()];
        for (int i = 0; i < 3; i++)
        {
            int y = 420 + i * 36;
            DrawTextCentered(g, labels[i], Body, Text, new(295, y, 146, 33));
            DrawTextCentered(g, numbers[i], Body, Gold, new(451, y, 52, 33));
        }
        DrawTextCentered(g, reveal ? success ? "BAŞARILI" : "BAŞARISIZ" : "ZAR ATILIYOR", Body,
            reveal && success ? Success : Text, new(287, 531, 226, 36));
        DrawPanel(g, images, PanelStyle.StoneWood, new(230, 571, 340, 62));
        DrawWrappedCentered(g, title, Body, Gold, new(242, 575, 316, 54));
    }

    public static void DrawDiceValue(Graphics g, Rectangle area, int value)
    {
        bool compact = area.Width < 80;
        Rectangle center = Rectangle.Inflate(area, compact ? -8 : -18, compact ? -8 : -5);
        using var disk = new SolidBrush(Color.FromArgb(255, 28, 20, 38));
        using var rim = new Pen(Color.FromArgb(220, 236, 189, 91), 2);
        g.FillEllipse(disk, center);
        g.DrawEllipse(rim, center);
        DrawTextCentered(g, value.ToString(), compact ? Small : Title, Color.White, center);
    }

    public static void Shade(Graphics g, Rectangle area, int alpha)
    {
        using var brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
        g.FillRectangle(brush, area);
    }

    public static void DrawButton(Graphics g, UiImages images, PixelButton button)
    {
        PixelButtonState state = button.State;
        if (button.Skin is not null)
        {
            Color fill = state switch
            {
                PixelButtonState.Hover => Color.FromArgb(81, 53, 37),
                PixelButtonState.Pressed => Color.FromArgb(49, 31, 24),
                PixelButtonState.Disabled => Color.FromArgb(37, 35, 33),
                _ => Color.FromArgb(56, 42, 34)
            };
            Color edge = state == PixelButtonState.Disabled ? Color.FromArgb(96, 82, 69)
                : state == PixelButtonState.Normal ? Color.FromArgb(163, 116, 82) : Gold;
            if (button.Enabled && (button.Skin==PixelButton.Confirm || button.Selected))
            {
                fill=state==PixelButtonState.Pressed ? Color.FromArgb(85,26,34)
                    : button.IsHovered ? Color.FromArgb(158,43,47) : Color.FromArgb(121,31,42);
                edge=Gold;
            }
            DrawFrame(g, button.Bounds, fill, edge, state is PixelButtonState.Hover or PixelButtonState.Pressed);
        }
        else if (button.Icon is not null)
        {
            DrawImageFit(g, images.Get(button.Icon + PixelButton.StateSuffix(state)), button.Bounds);
        }
        else
        {
            // Ekran görselinde zaten çizili olan düğme: yalnız durum vurgusu eklenir.
            if (state == PixelButtonState.Hover)
            {
                using var glow = new SolidBrush(Color.FromArgb(40, 255, 220, 140));
                using var pen = new Pen(Gold, 3);
                g.FillRectangle(glow, button.Bounds);
                g.DrawRectangle(pen, button.Bounds);
            }
            else if (state == PixelButtonState.Pressed) Shade(g, button.Bounds, 90);
            else if (state == PixelButtonState.Disabled) Shade(g, button.Bounds, 150);
        }

        if (button.Picture is not null)
        {
            Rectangle inner = Rectangle.Inflate(button.Bounds, -6, -6);
            DrawImageFit(g, button.Picture, inner);
            if (state == PixelButtonState.Disabled) Shade(g, inner, 140);
        }

        if (button.Text.Length > 0 && (button.Skin is not null || button.Icon is null))
        {
            Color color = state == PixelButtonState.Disabled ? Muted : state == PixelButtonState.Hover ? Color.White : Text;
            var textArea = Rectangle.Inflate(button.Bounds,button.Bounds.Width>70 ? -7 : -1,-2);
            if (state == PixelButtonState.Pressed) textArea.Offset(0, 2);
            DrawTextCentered(g, button.Text, button.Font ?? Body, color, textArea);
        }

        if (button.Selected && (button.Icon is not null || button.Picture is not null))
        {
            using var pen = new Pen(Gold, 3);
            g.DrawRectangle(pen, Rectangle.Inflate(button.Bounds, 2, 2));
        }
    }

    public static void DrawMissingBox(Graphics g, Rectangle area)
    {
        using var brush = new HatchBrush(HatchStyle.WideDownwardDiagonal, Color.FromArgb(200, 40, 40), Color.FromArgb(60, 10, 10));
        g.FillRectangle(brush, area);
    }

    public static void DrawMissingAssets(Graphics g, IReadOnlyList<string> missing, Size client)
    {
        if (missing.Count == 0) return;
        var area = new Rectangle(0, client.Height - 22, client.Width, 22);
        using var brush = new SolidBrush(Color.FromArgb(230, 140, 20, 20));
        g.FillRectangle(brush, area);
        DrawText(g, $"EKSİK ASSET ({missing.Count}): {missing[^1]}", Small, Color.White, 6, area.Y + 4);
    }
}
