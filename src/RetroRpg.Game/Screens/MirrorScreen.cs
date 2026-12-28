using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal sealed class MirrorScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly MirrorBoard _board;
    private readonly PixelButton[] _mirrors = new PixelButton[6];
    private readonly PixelButton _shine, _help;
    private readonly System.Windows.Forms.Timer _pulse = new() { Interval=65 };
    private LightPath _path;
    private int _tick;
    private static readonly string[] Names = ["MEYDAN","SAYMANLIK","YUVA"];
    private static readonly Rectangle[] Plates = [new(434,36,168,45),new(594,241,172,46),new(434,450,168,45)];

    public MirrorScreen(MainGameForm host, GameSession session, MirrorBoard board) : base(host)
    {
        _session=session;
        _board=board;
        _path=MirrorBoard.Trace(MirrorBoard.Setting(session));
        for (int i=0;i<6;i++)
        {
            int index=i;
            Point p=Center(i);
            _mirrors[i]=AddButton(new PixelButton(new Rectangle(p.X-46,p.Y-46,92,92),"",()=>Rotate(index)));
        }
        AddButton(new PixelButton(new Rectangle(42,704,206,58),"HARİTAYA DÖN",LeaveBoard) { Skin=PixelButton.Medium });
        _help=AddButton(new PixelButton(new Rectangle(264,704,164,58),"NİXİE ÇEVİRSİN\n2 HAK",Help) { Skin=PixelButton.Medium, Font=UiTheme.Small });
        _shine=AddButton(new PixelButton(new Rectangle(444,704,314,58),"IŞIĞI VER",Shine) { Skin=PixelButton.MedievalLarge });
        RefreshBeam();
        _pulse.Tick+=(_,_)=>{ _tick=(_tick+4)%40; Invalidate(); };
        _pulse.Start();
    }

    private static Point Center(int index) => new(244+index%2*274,136+index/2*128);

    internal void PulseForQa(int frame)
    {
        _pulse.Stop();
        _tick=frame*4%40;
        Invalidate();
    }

    private void RefreshBeam()
    {
        _path=MirrorBoard.Trace(MirrorBoard.Setting(_session));
        _tick=0;
        bool wait=MirrorBoard.MustWait(_session), lit=!wait && MirrorBoard.Reaches(_session);
        _shine.Enabled=wait || lit;
        _shine.Text=wait ? "ÖĞLEYİ BEKLE" : lit ? $"IŞIĞI VER · {Names[Array.IndexOf(MirrorBoard.Targets,_path.Target)]}" : "IŞIĞI VER";
        _help.Enabled=!lit && MirrorBoard.Left(_session)>=MirrorBoard.HintPrice;
        foreach (var mirror in _mirrors) mirror.Enabled=MirrorBoard.Left(_session)>0;
        Invalidate();
    }

    private void Rotate(int index)
    {
        Turn(index.ToString());
    }

    private void Help() => Turn("nixie");

    private void Turn(string id)
    {
        bool turned=_board.Resolve(_session,new StoryChoice(id,"","",[]),null).Success;
        CombatAudio.Play(turned ? CombatSound.CartBrake : CombatSound.Miss);
        RefreshBeam();
        Host.Autosave();
    }

    private void Shine()
    {
        if (!_shine.Enabled) return;
        if (MirrorBoard.MustWait(_session)) { Wait(); return; }
        var result=_board.Resolve(_session,new StoryChoice("shine","","",[]),null);
        if (!result.Success) return;
        CombatAudio.Play(CombatSound.BellHigh);
        Host.FinishStory(_board);
    }

    // Bekleyiş süreyi doldurursa yuvanın sonu gösterilir.
    private void Wait()
    {
        _board.Resolve(_session,new StoryChoice("wait","","",[]),null);
        if (!_board.CanTrigger(_session)) { Host.FinishStory(_board); return; }
        CombatAudio.Play(CombatSound.BellMid);
        RefreshBeam();
        Host.Autosave();
    }

    private void LeaveBoard()
    {
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        if (key>=Keys.D1 && key<=Keys.D6) Rotate(key-Keys.D1);
        else if (key==Keys.Enter) Shine();
        else if (key==Keys.H && _help.Enabled) Help();
        else if (key==Keys.Escape) LeaveBoard();
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g,Images.Get(RoomAtlas.Get("05-13").Image),new Rectangle(0,0,800,540));
        using var rail=new Pen(Color.FromArgb(70,50,53),4);
        for (int i=0;i<6;i++)
        {
            if (i%2==0) g.DrawLine(rail,Center(i),Center(i+1));
            if (i<4) g.DrawLine(rail,Center(i),Center(i+2));
        }
        DrawPlate(g,new Rectangle(43,241,113,46),"GÜNEŞ",UiTheme.Gold);
        for (int i=0;i<3;i++)
        {
            string target=MirrorBoard.Targets[i];
            bool done=IsLit(target);
            Color color=done ? UiTheme.Success : _path.Target==target ? Color.Gold : UiTheme.Text;
            DrawPlate(g,Plates[i],Names[i]+(done ? " +" : ""),color);
        }

        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new Rectangle(12,510,776,278));
        int count=MirrorBoard.Targets.Count(IsLit);
        int left=MirrorBoard.Left(_session);
        UiTheme.DrawTextCentered(g,$"IŞIK {count} / 3   ·   BUGÜN KALAN ÇEVİRME {left}",UiTheme.Heading,UiTheme.Gold,new Rectangle(25,533,750,38));
        UiTheme.DrawTextCentered(g,$"Aynaları tıkla ya da 1–6 ile çevir. Kapağın dayanacağı süre: {Deadline.Find("lamp:due").LeftText(_session)}.",UiTheme.Body,UiTheme.Text,new Rectangle(26,579,748,36));
        bool wait=MirrorBoard.MustWait(_session), lit=!wait && MirrorBoard.Reaches(_session);
        string goal=_session.Story.IsActive(LanternSpur.Square) ? "üstteki meydan" : _session.Story.IsActive(LanternSpur.Office) ? "sağdaki saymanlık" : "alttaki yuva";
        string note=wait ? "Güneş kuyudan geçti. Işık yarın öğleyin yeniden vuracak." :
            lit ? "Işık yerine ulaştı. IŞIĞI VER ya da Enter." :
            _path.Target is string other && IsLit(other) ? $"Orası aydınlandı. Sıradaki yer {goal}." :
            _path.Target!=null ? $"Orası daha sonra. Sıradaki yer {goal}." : $"Işık duvara vuruyor. Sıradaki yer {goal}.";
        UiTheme.DrawTextCentered(g,note,UiTheme.Body,lit ? UiTheme.Success : UiTheme.Gold,new Rectangle(26,632,748,38));
    }

    private bool IsLit(string target) => _session.Story.Quest(target).Status==QuestStatus.Completed;

    private void DrawPlate(Graphics g,Rectangle bounds,string label,Color color)
    {
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,bounds);
        UiTheme.DrawTextCentered(g,label,UiTheme.Body,color,bounds);
    }

    private void DrawBeam(Graphics g)
    {
        // Noktalar aynadan dönerken aralıklarını korur.
        int distance=0;
        var p=new Point(156,264);
        foreach (int i in _path.Mirrors)
        {
            Point next=Center(i);
            distance+=DrawLight(g,p,next,distance);
            p=next;
        }
        var (x,y)=_path.Exit;
        var end=new Point(x<0 ? 61 : x>1 ? 738 : p.X, y<0 ? 55 : y>2 ? 481 : p.Y);
        if (_path.Target==LanternSpur.Office) end.X=Plates[1].Left;
        if (_path.Target==LanternSpur.Square) end.Y=Plates[0].Bottom;
        if (_path.Target==LanternSpur.Nest) end.Y=Plates[2].Top;
        DrawLight(g,p,end,distance);
        foreach (int i in _path.Mirrors)
        {
            var center=Center(i);
            g.FillRectangle(Brushes.Gold,center.X-5,center.Y-5,10,10);
            g.FillRectangle(Brushes.White,center.X-3,center.Y-3,6,6);
        }
        if (_path.Target!=null) return;
        int radius=6+Math.Abs(_tick-20)/3;
        g.FillRectangle(Brushes.Orange,end.X-2,end.Y-radius,4,2*radius);
        g.FillRectangle(Brushes.Orange,end.X-radius,end.Y-2,2*radius,4);
        g.FillRectangle(Brushes.LemonChiffon,end.X-4,end.Y-4,8,8);
    }

    private int DrawLight(Graphics g,Point a,Point b,int distance)
    {
        using var glow=new Pen(Color.FromArgb(88,255,136,35),16);
        using var gold=new Pen(Color.Orange,6);
        g.DrawLine(glow,a,b);
        g.DrawLine(gold,a,b);
        g.DrawLine(Pens.LightYellow,a,b);
        int dx=Math.Sign(b.X-a.X),dy=Math.Sign(b.Y-a.Y);
        int length=Math.Abs(b.X-a.X)+Math.Abs(b.Y-a.Y);
        for (int k=(_tick+40-distance%40)%40;k<length;k+=40)
            g.FillRectangle(Brushes.LemonChiffon,a.X+k*dx-3,a.Y+k*dy-3,6,6);
        return length;
    }

    protected override void DrawTop(Graphics g)
    {
        string setting=MirrorBoard.Setting(_session);
        using var outer=new SolidBrush(Color.FromArgb(87,48,42));
        using var inner=new SolidBrush(Color.FromArgb(39,44,64));
        using var bronze=new Pen(Color.FromArgb(201,131,75),3);
        using var silver=new Pen(Color.FromArgb(97,161,205),11);
        using var white=new Pen(Color.FromArgb(222,255,255),5);
        for(int i=0;i<6;i++)
        {
            Point p=Center(i);
            var button=_mirrors[i];
            int x=p.X, y=p.Y+(button.IsPressed ? 3 : 0);
            bool lit=_path.Mirrors.Contains(i);
            g.FillEllipse(outer,x-40,y-40,80,80);
            g.DrawEllipse(bronze,x-40,y-40,80,80);
            g.FillEllipse(inner,x-33,y-33,66,66);
            if (lit) g.DrawEllipse(Pens.Gold,x-34,y-34,68,68);
            if (button.IsHovered && button.Enabled)
            {
                using var ring=new Pen(Color.White,3);
                g.DrawEllipse(ring,x-45,y-45,90,90);
            }
            int tilt=setting[i]=='0' ? 21 : -21;
            g.DrawLine(silver,x-tilt,y+21,x+tilt,y-21);
            g.DrawLine(white,x-tilt,y+21,x+tilt,y-21);
            var tag=new Rectangle(x-52,y-43,29,26);
            g.FillRectangle(outer,tag);
            g.DrawRectangle(Pens.Peru,tag);
            UiTheme.DrawTextCentered(g,(i+1).ToString(),UiTheme.Body,UiTheme.Text,tag);
        }
        if (!MirrorBoard.MustWait(_session)) DrawBeam(g);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _pulse.Dispose();
        base.Dispose(disposing);
    }
}
