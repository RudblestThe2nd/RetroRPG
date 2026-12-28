using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Game.Screens;

internal sealed class SledScreen : GameScreen
{
    private readonly GameSession _session;
    private readonly SledRun _run;
    private readonly PixelButton[] _buttons = new PixelButton[3];
    private readonly PixelButton _exit;
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 30 };
    private Point _from;
    private int _tick;
    private bool _finished;     // Son kapının sonucu okunana kadar ekran değişmez.
    private string _message = "Rüzgâr her dönemeçte yön değiştirir.";
    private static Point Position(int lane,int turn) => new(212+188*lane,469-78*turn);

    public SledScreen(MainGameForm host, GameSession session, SledRun run) : base(host)
    {
        _session = session;
        _run = run;
        string[] labels = ["SOL","DÜZ","SAĞ"];
        for (int i=0;i<3;i++)
        {
            int index=i;
            _buttons[i]=AddButton(new PixelButton(new Rectangle(47+240*i,642,226,56),labels[i],()=>Steer(index))
                { Skin = PixelButton.MedievalLarge });
        }
        _exit=AddButton(new PixelButton(new Rectangle(274,719,252,50),"HARİTAYA DÖN",ExitRun) { Skin=PixelButton.Medium });
        _timer.Tick += (_,_) => Slide();
        if (FrostpinePass.HuntersOnRidge(session)) _message = "Avcılar sırtta. Kaçan her bayrakta bir ok gelir.";
        ControlsReady();
    }

    private void ControlsReady()
    {
        bool guide = _session.Story.HasFlag("pine:guide");
        for (int i=0;i<3;i++)
        {
            _buttons[i].Enabled = true;
            _buttons[i].Selected = guide && i-1 == SledRun.Guide(_session);
        }
        _exit.Enabled = true;
        Invalidate();
    }

    private void ExitRun()
    {
        if (_timer.Enabled) return;
        if (_finished) { Host.FinishStory(_run); return; }
        StoryDirector.Postpone(_session);
        Host.Autosave();
        Host.ShowMap();
    }

    public override void HandleKey(Keys key)
    {
        switch (key)
        {
            case Keys.Left: case Keys.A: Steer(0); break;
            case Keys.Up: case Keys.W: Steer(1); break;
            case Keys.Right: case Keys.D: Steer(2); break;
            case Keys.Escape: ExitRun(); break;
            case Keys.Enter: case Keys.Space: PressOn(); break;
        }
    }

    protected override bool PressOn()
    {
        if (!_finished) return false;
        ExitRun();
        return true;
    }

    private void Steer(int index)
    {
        if (_timer.Enabled || !_run.CanTrigger(_session)) return;
        _from = Position(SledRun.Lane(_session),SledRun.Turn(_session));
        string id = index == 0 ? "left" : index == 1 ? "straight" : "right";
        _message = _run.Resolve(_session,new StoryChoice(id,"","",[]),null).Text;
        foreach (var b in _buttons) { b.Enabled=false; b.Selected=false; }
        _exit.Enabled=false;
        if (SledRun.Turn(_session)<5) Host.Autosave();
        _tick=0;
        _timer.Start();
    }

    private void Slide()
    {
        _tick++;
        if (_tick<16) { Invalidate(); return; }
        _timer.Stop();
        int turn=SledRun.Turn(_session);
        CombatAudio.Play(SledRun.Lane(_session)==SledRun.Gates[turn-1] ? CombatSound.BellHigh : CombatSound.BellLow);
        if (turn==5)
        {
            _finished = true;
            _exit.Text = "DEVAM ET  ·  ENTER";
            _exit.Enabled = true;
            Invalidate();
            return;
        }
        ControlsReady();
    }

    internal void FinishSlideForQa(Action<int> capture)
    {
        _timer.Interval=60000;
        while (_timer.Enabled)
        {
            capture(_tick);
            Slide();
        }
    }

    private static void DrawFlag(Graphics g,Point p,bool current)
    {
        using var edge=new SolidBrush(Color.FromArgb(60,37,62));
        using var silk=new SolidBrush(current ? Color.FromArgb(210,40,47) : Color.FromArgb(65,100,153));
        foreach (int side in new[] {-1,1})
        {
            int x=p.X+side*49;
            g.FillRectangle(edge,x-3,p.Y-31,6,46);
            g.FillRectangle(Brushes.Goldenrod,x-1,p.Y-30,2,43);
            for (int i=0;i<7;i++)
            {
                int dx=x+(side<0 ? -7 : 3)+side*i*4;
                g.FillRectangle(edge,dx,p.Y-31+i,4,22-i*2);
                g.FillRectangle(silk,dx,p.Y-29+i,4,18-i*2);
            }
        }
        for(int i=-4;i<=4;i++) g.FillRectangle(silk,p.X+i*10-3,p.Y+10,6,3);
    }

    protected override void Draw(Graphics g)
    {
        UiTheme.DrawImage(g,Images.Get(_run.Scene.ImagePath!),new Rectangle(0,0,800,532));
        string track=SledRun.Track(_session);
        int turn=track.Length;
        int row=Math.Min(4,_timer.Enabled ? turn-1 : turn);
        using var trail=new Pen(Color.FromArgb(108,105,66,103),4);
        using var laneLine = new SolidBrush(trail.Color);
        for(int i=1;i<=2;i++)
            for(int y=70;y<509;y+=18) g.FillRectangle(laneLine,116+i*188,y,3,7);
        for(int i=row;i<5;i++) DrawFlag(g,Position(SledRun.Gates[i],i+1),i==row);
        Point last=Position(1,0);
        for(int i=0;i<row;i++)
        {
            Point next=Position(track[i]-'0',i+1);
            DrawTracks(g,trail,last,next);
            last=next;
        }
        Point pos=Position(SledRun.Lane(_session),turn);
        if (_timer.Enabled)
        {
            double t=_tick/16d;
            double glide=t*t*(3-2*t);
            pos=new Point(_from.X+(int)((pos.X-_from.X)*glide),_from.Y-(int)(78*glide));
            DrawTracks(g,trail,_from,pos);
            for (int i=0;i<12;i++)
                g.FillRectangle(Brushes.White,pos.X+(i%2==0?1:-1)*(20+(_tick*3+i*11)%23),pos.Y+20+(_tick*2+i*7)%18,4,4);
        }
        UiTheme.DrawImageFit(g,Images.Get($"{FrostpinePass.Folder}/sled.png"),new Rectangle(pos.X-46,pos.Y-46,92,92));
        UiTheme.DrawPanel(g,Images,PanelStyle.StoneWood,new Rectangle(12,510,776,282));
        string wind=SledRun.Wind[row] switch { -1=>"SOLA 1",1=>"SAĞA 1",_=>"DURGUN" };
        UiTheme.DrawTextCentered(g,$"RÜZGÂR   {wind}       BAYRAK   {SledRun.Score(_session)} / 5",UiTheme.Heading,UiTheme.Gold,new Rectangle(29,525,742,43));
        UiTheme.DrawTextCentered(g,"Kırmızı kapıyı hedefle. Yönün ve rüzgâr birlikte uygulanır.",UiTheme.Body,UiTheme.Text,new Rectangle(28,572,744,30));
        string hint=turn<5 && !_timer.Enabled && _session.Story.HasFlag("pine:guide") ? $"Freya'nın ipi   {new[] {"SOL","DÜZ","SAĞ"}[SledRun.Guide(_session)+1]}" : $"Rampa için {FrostpinePass.Needed(_session)} bayrak gerek.";
        UiTheme.DrawTextCentered(g,_timer.Enabled ? "Kızak kayıyor…" : _message+"   "+hint,
            UiTheme.Small,UiTheme.Gold,new Rectangle(28,604,744,30));
    }

    private static void DrawTracks(Graphics g,Pen trail,Point from,Point to)
    {
        foreach (int shift in new[] {-13,13}) g.DrawLine(trail,from.X+shift,from.Y,to.X+shift,to.Y);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
