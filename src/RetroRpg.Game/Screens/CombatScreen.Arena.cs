using RetroRpg.Core.Common;

namespace RetroRpg.Game.Screens;

internal sealed partial class CombatScreen
{
    internal static string ArenaPath(Biome biome) =>
        $"assets/battle-v2/{biome.ToString().ToLowerInvariant()}.png";

    private Biome? _previewArena;
    private static int BladeLength(string id) => id switch
    {
        "greatsword" => 96, "rapier" => 93, "dagger" => 48, "mace" => 64, "warhammer" => 79, _ => 14
    };

    private void SpellFlight(Graphics g, Point source, Point target, int age)
    {
        Color aura = !_feedbackFromPlayer ? Color.MediumPurple : _impactArt switch
        {
            "fire" => Color.OrangeRed, "poison" => Color.YellowGreen,
            "dark" => Color.MediumPurple, _ => Color.DeepSkyBlue
        };
        if (age < 3) { Sparks(g,source,aura,age,32-age*9); return; }
        if (age > (_feedbackHit ? 6 : 8)) return;
        using var trail = new SolidBrush(aura);
        for (int i=12;i>=0;i--)
        {
            float t = (age-2-i/12f)/3;
            if(t>1 && _feedbackHit) continue;
            int x = (int)(source.X+(target.X-source.X)*t);
            int y = (int)(source.Y+(target.Y-source.Y)*t-68*t*(1-t));
            int r = 9-i/2;
            trail.Color = Color.FromArgb(245-15*i,aura);
            g.FillRectangle(trail,x-r,y-r,2*r,2*r);
            if(i<5) g.FillRectangle(Brushes.Ivory,x-4,y-4,8,8);
        }
    }

    // Kolun son bölümü ve yumruk, silahsız hamlede avucun yönünde uzar.
    private void Punch(Graphics g, Bitmap body, Rectangle area, GripPose grip, int age)
    {
        if (age is < 4 or > 8) return;
        int extension = age switch { 4 => 10, 5 => 31, 6 => 24, 7 => 13, _ => 4 };
        Point hand = new(area.X+grip.X,area.Y+grip.Y*area.Height/256);
        Color skin = body.GetPixel(grip.X,grip.Y);
        if (skin.A < 96) { _contact = hand; return; }
        using var flesh = new SolidBrush(Color.FromArgb(skin.R,skin.G,skin.B));
        using var shade = new SolidBrush(Color.FromArgb(skin.R*2/3,skin.G*2/3,skin.B*2/3));
        using var rim = new SolidBrush(Color.FromArgb(25,18,32));
        for (int i=0; i<=extension;i+=3)
        {
            int x = hand.X+i, y=hand.Y+i/6*3;
            g.FillRectangle(rim,x,y-8,4,18);
            g.FillRectangle(shade,x,y-6,4,13);
            g.FillRectangle(flesh,x,y-6,4,8);
        }
        int fx=hand.X+extension, fy=hand.Y+extension/6*3;
        g.FillRectangle(rim,fx-5,fy-9,15,18);
        g.FillRectangle(rim,fx-8,fy-6,20,12);
        g.FillRectangle(shade,fx-5,fy-6,14,12);
        g.FillRectangle(flesh,fx-5,fy-6,12,6);
        g.FillRectangle(flesh,fx-6,fy,6,4);
        _contact = new(fx+9,fy);
    }

    private Point? _contact;
    private Point _strikePoint;
    private static readonly int[] HeavyTiming = [85,95,115,74,45,116,48,58,66,79,85,66];
    private static readonly int[] LightTiming = [60,58,65,48,34,72,42,45,54,55,53,50];
    private static readonly int[] NormalTiming = [66,76,80,54,35,90,48,54,63,70,62,55];

    private int PoseMilliseconds(int age)
    {
        if (age == 5 && _feedbackCritical) return 138;
        if (_feedbackFromPlayer && _rapidHit) return LightTiming[age];
        return WeaponId switch
        {
            "greatsword" or "warhammer" => HeavyTiming[age],
            "dagger" or "rapier" => LightTiming[age],
            _ => NormalTiming[age]
        };
    }

    private static void FootShadow(Graphics g, Rectangle area, bool ally)
    {
        int x = area.X+area.Width/2, y = area.Bottom-area.Height*(ally ? 29 : 19)/256;
        int r = area.Width*(ally ? 22 : 32)/100;
        using var shade = new SolidBrush(Color.FromArgb(68, 11, 13, 30));
        for (int i = -3; i <= 3; i++)
        {
            int w = r - i*i*r/14;
            g.FillRectangle(shade, x-w,y+3*i,2*w,3);
            if (Math.Abs(i)<2) g.FillRectangle(shade,x-w*2/3,y+3*i,w*4/3,3);
        }
    }

    private int BladeAngle(string id, int age)
    {
        if (id=="light-crossbow") return 0;
        if (_feedbackFromPlayer && _rapidHit && _feedbackTicks>0 && age is 7 or 8)
            return age==7 ? -23 : -46;
        return id switch
        {
            "dagger" => age switch { 2 or 3 => -32, 4 => -12, 5 => 18, 6 or 7 => 32, _ => 4 },
            "rapier" => age switch { 2 or 3 => -14, 4 => 5, 5 or 6 => 13, _ => -7 },
            "greatsword" => HammerArc[age] + 4,
            _ => HammerArc[age]
        };
    }

    private void WeaponTrail(Graphics g, Point hand, string id, int facing, int age, int tilt)
    {
        int length = BladeLength(id);
        Point Tip(float angle, int radius)
        {
            float a = angle * MathF.PI / 180;
            return new(hand.X + facing*(int)(MathF.Cos(a)*radius), hand.Y+(int)(MathF.Sin(a)*radius));
        }
        _contact = Tip(tilt,length);
        if (age is < 4 or > 6) return;
        bool thrust = id is "dagger" or "rapier";
        bool iron = id is "mace" or "warhammer";
        var tint = iron ? Color.FromArgb(248,168,79) : Color.FromArgb(139,192,226);
        using var fill = new SolidBrush(tint);
        int start = BladeAngle(id,age-1);
        for (int i=0; i<=32; i++)
        {
            float t = i/32f;
            int width = 1+(int)(t*(iron ? 2 : 4));
            fill.Color = Color.FromArgb((int)((age==7 ? 74 : 178)*t),tint);
            Point tip = Tip(start+(tilt-start)*t, length);
            if (thrust) tip.X -= (int)((1-t)*50*facing);
            int x = tip.X/3*3, y = tip.Y/3*3;
            g.FillRectangle(fill, x-(facing>0 ? width*3 : 0),y,width*3,3);
            if (i>9 && age<7) g.FillRectangle(Brushes.LightCyan,x,y,3,3);
        }
    }

    private void Burst(Graphics g, Point center, int age, int facing)
    {
        if (age>4 || (_feedbackDamage<=0 && !_feedbackBlocked)) return;
        bool cold = _feedbackBlocked || _armorIntercept;
        var edge = cold ? Color.FromArgb(95,177,244) : Casting ? Color.MediumPurple : Color.FromArgb(231,100,44);
        var light = cold ? Color.LightCyan : Casting ? Color.Lavender : Color.FromArgb(255,200,101);
        using var brush = new SolidBrush(light);
        int count = _feedbackCritical ? 16 : 9;
        for (int i=0;i<count;i++)
        {
            float a = i*2.4f + .27f;
            int distance = 7+age*(5+i%6);
            int size = Math.Max(1, (i%3+3)*(_feedbackCritical ? 2 : 1)-age);
            for (int j=0;j<size;j++)
            {
                float r = distance+j*3;
                int x = center.X + facing*(int)(MathF.Cos(a)*r+age*3);
                int y = center.Y + (int)(MathF.Sin(a)*r+age*age*1.25f-age*5);
                brush.Color = j==size-1 ? edge : j<2 && age<2 ? Color.Ivory : light;
                g.FillRectangle(brush,x/3*3,y/3*3,age<2 ? 5 : 3,age<2 ? 5 : 3);
            }
        }
        if (age != 0) return;
        for(int i=-4;i<=4;i++)
        {
            int w = Math.Abs(i) switch { 0=>17,1=>7,2=>4,_=>2 };
            g.FillRectangle(Brushes.Ivory,center.X-w-i*2,center.Y+i*4,w*2,4);
        }
    }
}
