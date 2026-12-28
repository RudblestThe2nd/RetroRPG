using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal sealed class AshRouteScreen : GameScreen
{
    private static readonly string[] Names = ["CAM OCAĞI", "VİNÇ KULESİ", "OKUL"];
    private static readonly string[] Groups = ["Vesper ve beş camcı", "Rhea'nın babası Orvek", "Maura ve dört öğrencisi"];
    private static readonly string[] Tips = ["Vesper’in is camı, lavın parıltısında kapakları gösterir.", "Orvek’in zinciri kapakları kaldırır.", "Eski kanalın planı okulun duvarında."];
    private static readonly string[] Costs = ["Usulüyle 1 gün, kestirmesi 2 saat", "Usulüyle 1 gün, kestirmesi 2 saat", "Usulüyle 12 saat, kestirmesi 1 saat"];
    private static readonly Point[] Doors = [new(151,352), new(390,249), new(650,386)];
    private static readonly Point[] West = [new(409,37),new(369,67),new(348,111),new(304,139),new(296,205),new(260,244),new(264,354),new(300,411)];
    private static readonly Point[] East = [new(409,37),new(459,79),new(481,128),new(531,151),new(534,195),new(504,268),new(508,361),new(477,404)];
    private readonly GameSession _session;
    private readonly AshRoutes _routes;
    private readonly PixelButton[] _stops = new PixelButton[3];
    private readonly PixelButton _confirm;
    private readonly System.Windows.Forms.Timer _pulse = new() { Interval = 90 };
    private int _tick;
    private int _selected;

    public AshRouteScreen(MainGameForm host, GameSession session, AshRoutes routes) : base(host)
    {
        _session = session;
        _routes = routes;
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            string site = AshHighlands.Sites[i];
            string cost = AshHighlands.Saved(session,site) ? "BİTTİ" : AshHighlands.Reachable(session,site) ? "GİT" : "SONRA";
            _stops[i] = AddButton(new PixelButton(new Rectangle(Doors[i].X-106,Doors[i].Y,212,46), $"{Names[i]} · {cost}", () => SelectSite(index))
            {
                Enabled = AshHighlands.Reachable(session,site), Skin = PixelButton.Medium, Font = UiTheme.Small
            });
        }
        AddButton(new PixelButton(new Rectangle(66,703,242,58), "HARİTAYA DÖN", PauseRescue) { Skin = PixelButton.Medium });
        _confirm = AddButton(new PixelButton(new Rectangle(332,703,402,58), "", Confirm) { Skin = PixelButton.MedievalLarge });
        SelectSite(Array.FindIndex(_stops, button => button.Enabled));
        _pulse.Tick += (_,_) => { _tick++; Invalidate(); };
        _pulse.Start();
    }

    private void SelectSite(int index)
    {
        if (index < 0 || !_stops[index].Enabled) return;
        _selected = index;
        for (int i = 0; i < 3; i++) _stops[i].Selected = i == index;
        _confirm.Text = $"{Names[index]} · YOLA ÇIK";
        Invalidate();
    }

    private void Confirm()
    {
        string site = AshHighlands.Sites[_selected];
        if (!AshHighlands.Reachable(_session, site)) return;
        _routes.Resolve(_session, new StoryChoice(site,"","",[]), null);
        Host.FinishStory(_routes);
    }

    private void PauseRescue()
    {
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        switch (key)
        {
            case Keys.D1: case Keys.D2: case Keys.D3: SelectSite(key-Keys.D1); break;
            case Keys.Left: case Keys.Right:
                int step = key == Keys.Left ? 2 : 1;
                for (int i = 1; i <= 3; i++)
                {
                    int candidate = (_selected+i*step)%3;
                    if (_stops[candidate].Enabled) { SelectSite(candidate); break; }
                }
                break;
            case Keys.Enter: Confirm(); break;
            case Keys.Escape: PauseRescue(); break;
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left || ButtonAt(e.Location) is not null) return;
        Point p = ToLogical(e.Location);
        for (int i=0; i<3; i++)
            if (new Rectangle(Doors[i].X-108,Doors[i].Y-155,216,155).Contains(p)) SelectSite(i);
    }

    protected override void Draw(Graphics g)
    {
        int left = AshHighlands.Spans(_session);
        UiTheme.DrawImage(g, Images.Get(_routes.Scene.ImagePath!), new Rectangle(0,0,800,532));
        DrawLava(g,West, left);
        DrawLava(g,East, left);
        DrawPath(g);
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(18,18,236,64));
        UiTheme.DrawTextCentered(g, $"İŞLER   {AshHighlands.Sites.Count(x => AshHighlands.Saved(_session, x))} / 3", UiTheme.Heading, UiTheme.Gold, new Rectangle(24,22,224,54));
        UiTheme.DrawPanel(g, Images, PanelStyle.GoldFrame, new Rectangle(482,18,300,64));
        UiTheme.DrawTextCentered(g, AshHighlands.LeftText(_session), UiTheme.Small, UiTheme.Text, new Rectangle(492,26,150,48));
        using var hot = new SolidBrush(Color.FromArgb(245,99,44));
        using var spent = new SolidBrush(Color.FromArgb(74,54,49));
        for (int i=0; i<7; i++) g.FillRectangle(i < left ? hot : spent, 648+i*17, 39, 13, 22);
        UiTheme.DrawPanel(g, Images, PanelStyle.StoneWood, new Rectangle(12,512,776,278));
        UiTheme.DrawTextCentered(g, Groups[_selected], UiTheme.Heading, UiTheme.Gold, new Rectangle(32,533,736,42));
        UiTheme.DrawTextCentered(g, Costs[_selected], UiTheme.Body, UiTheme.Text, new Rectangle(32,578,736,36));
        UiTheme.DrawWrappedCentered(g, Tips[_selected], UiTheme.Small, UiTheme.Gold, new Rectangle(44,614,712,44));
        string warning = left == 1 ? "Göl ısındı, balıklar kıyıya vurdu. Son karış." : left <= 3 ? "Bentten gelen duman artık iskeleden de görünüyor." : "Çatlak her gün bir karış uzuyor. Süre beklerken de işler.";
        UiTheme.DrawTextCentered(g, warning, UiTheme.Small, UiTheme.Muted, new Rectangle(32,660,736,32));
    }

    private void DrawPath(Graphics g)
    {
        Point fork = new(380,408);
        Point end = Doors[_selected];
        for (int i = 0; i <= 18; i++)
        {
            float t = i / 18f;
            int x = (int)(fork.X + (end.X-fork.X)*t);
            int y = (int)(fork.Y + (end.Y-fork.Y)*t);
            g.FillRectangle(Brushes.Black,x-4,y-4,9,9);
            g.FillRectangle((_tick/2+i)%5 == 0 ? Brushes.White : Brushes.Gold,x-3,y-3,6,6);
        }
    }

    private void DrawLava(Graphics g, Point[] path, int left)
    {
        int length = Math.Min(70, 12+(7-left)*9);
        using var basalt = new SolidBrush(Color.FromArgb(84,34,47));
        using var magma = new SolidBrush(Color.FromArgb(228,57,25));
        for (int layer = 0; layer < 3; layer++)
        for (int i = 0; i < length*2; i++)
        {
            int j = i/20;
            Point a = path[j], b = path[j+1];
            int x = a.X + (b.X-a.X)*(i%20)/20 + (int)(4*Math.Sin(i*.51));
            int y = a.Y + (b.Y-a.Y)*(i%20)/20;
            int width = 8 + (int)(2*Math.Sin(i*.24)) - 3*layer;
            Brush brush = layer == 0 ? basalt : layer == 1 ? magma :
                (i-_tick+40000)%13 < 5 ? Brushes.Gold : Brushes.Orange;
            g.FillRectangle(brush,x-width,y-width,2*width,2*width+2);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _pulse.Dispose();
        base.Dispose(disposing);
    }
}
