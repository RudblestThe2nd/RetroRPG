using System.Drawing.Drawing2D;
using RetroRpg.Core.Common;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Items;

namespace RetroRpg.Game;

// The pose is in 128-cell coordinates. Only the final atlas and grip use 256.
internal readonly record struct FighterLook(string Race, Gender Gender, int Portrait, int Armor, string Weapon, MasteryRank Skill)
{
    internal static FighterLook From(PlayerCharacter hero, int portrait) =>
        new(hero.Race.Id, hero.Gender, portrait,
            hero.Equipment.Get(EquipmentSlot.StoryLayer) is FatebreakerArmor ? 3 :
            hero.Equipment.Get(EquipmentSlot.Torso) is Armor suit ? Math.Clamp(suit.ArmorBonus,1,2) : 0,
            hero.EquippedWeapon?.AssetId ?? "", hero.Mastery.Rank(WeaponFamilyCatalog.Of(hero.EquippedWeapon)));

    internal string Face => CharacterArt.PortraitPath(Race, Gender, Portrait);
    internal int Shorter => Race switch { "gnome" or "halfling" => 22, "dwarf" => 14, "half-orc" or "dragonborn" => -4, _ => 0 };
    internal int Width => (Race switch { "half-orc" or "dragonborn" or "dwarf" => 3, "gnome" or "elf" or "drow" => -1, _ => 0 }) - (Gender == Gender.Female ? 1 : 0);
}

internal enum FighterMove { Ready, Windup, Strike, Follow, Recover, Guard, Dodge, Cast, Drink, Down }
internal readonly record struct FighterPose(FighterMove Move, int Lean, int Bend, int Reach, int Lift, int Stride)
{
    internal static FighterMove Attack(int age, MasteryRank skill) => age switch
    {
        2 or 3 => FighterMove.Windup,
        4 or 5 or 6 => FighterMove.Strike,
        7 => FighterMove.Follow,
        8 when skill < MasteryRank.Expert => FighterMove.Follow,
        8 or 9 => FighterMove.Recover,
        _ => FighterMove.Ready
    };

    internal GripPose Grip => new(0, Reach*2, Lift*2);

    internal static FighterPose For(FighterLook look, FighterMove move)
    {
        int h = look.Shorter;
        int skill = (int)look.Skill;
        bool hammer = look.Weapon == "warhammer";
        bool mace = look.Weapon == "mace";
        bool heavy = look.Weapon is "greatsword" or "warhammer" or "mace";
        bool bow = look.Weapon == "light-crossbow";
        bool fist = look.Weapon == "";
        // Keep contact and return on the same ticks for every rank.
        return move switch
        {
            FighterMove.Down => new(move,12,30-h*2/3,85,112,4),
            FighterMove.Dodge => new(move,-12,8,72,67+h,5),
            FighterMove.Guard => new(move,-2,5,80,42+h,4),
            FighterMove.Drink => new(move,0,0,81,35+h,0),
            FighterMove.Cast => new(move,4,0,95,31+h,3),
            FighterMove.Windup when bow => new(move,1,2,81+skill,44+h-skill,3),
            FighterMove.Strike when bow => new(move,4,3,87+skill,42+h-skill,4),
            FighterMove.Follow when bow => new(move,-1,2,82+skill,45+h-skill,3),
            FighterMove.Recover => new(move,3,3,79+skill, (bow ? 49 : heavy ? 64 : 56)+h-skill,2),
            FighterMove.Windup when hammer => new(move,-9,4,71+skill,23+h+skill,5),
            FighterMove.Windup when mace => new(move,-3,2,81,35+h+skill,2),
            FighterMove.Windup when fist => new(move,-2,3,71,44+h-skill,2),
            FighterMove.Windup when look.Weapon=="dagger" => new(move,-5,6,65+skill,62+h,3),
            FighterMove.Windup when heavy => new(move,-6,3,74+skill,29+h+skill,3),
            FighterMove.Windup => new(move,-4,4,68+skill,55+h-skill,4),
            FighterMove.Strike when look.Weapon=="rapier" => new(move,13,6,105+skill,50+h,10),
            FighterMove.Strike when fist => new(move,10,3,104+skill,45+h,6),
            FighterMove.Strike when look.Weapon=="dagger" => new(move,11,8,98+skill,56+h,7),
            FighterMove.Strike when hammer => new(move,9,7,99+skill,56+h,8),
            FighterMove.Strike when mace => new(move,8,4,98+skill,52+h,5),
            FighterMove.Strike => new(move,10,5,100+skill,53+h-(heavy ? 0 : 4),8),
            FighterMove.Follow when fist => new(move,3,3,79,44+h-skill,3),
            FighterMove.Follow when hammer => new(move,10,9,90,73+h-skill,7),
            FighterMove.Follow when heavy => new(move,8,7,92,68+h-skill,6),
            FighterMove.Follow => new(move,6,4,93-skill,55+h,6),
            _ when look.Weapon=="rapier" => new(move,2,1,86+skill,54+h-skill,3),
            _ when look.Weapon=="dagger" => new(move,2,3,78+skill,64+h-skill,4),
            _ => new(move,1,0,bow ? 78 : fist ? 74 : 79+skill, (bow ? 54 : fist ? 45 : heavy ? 56 : 60)+h-skill,0)
        };
    }
}

internal static class PortraitFighter
{
    // Sample the lower shoulder band. Ignore outlines, transparent margins and bright clasps.
    private static int Cloth(Bitmap face)
    {
        var colors = new List<Color>();
        for(int y=86;y<=98;y+=2)
        for(int x=8;x<=92;x+=3)
        {
            var c=face.GetPixel(x*face.Width/100,y*face.Height/100);
            if(c.A>160 && c.R+c.G+c.B is > 95 and < 490) colors.Add(c);
        }
        if(colors.Count==0) return 0x443650;
        colors.Sort((a,b)=>(a.R+a.G+a.B).CompareTo(b.R+b.G+b.B));
        return colors[colors.Count*2/3].ToArgb() & 0xffffff;
    }

    private static int Tone(int color, int percent)
    {
        int Scale(int channel) => Math.Clamp((channel & 255)*percent/100, 12, 225);
        return (Scale(color>>16)<<16) | (Scale(color>>8)<<8) | Scale(color);
    }

    internal static Bitmap Render(Bitmap face, FighterLook look, FighterPose p)
    {
        using var tile = new Bitmap(128,128);
        using (var g = Graphics.FromImage(tile))
        {
            g.SmoothingMode = SmoothingMode.None;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            using var brush = new SolidBrush(Color.Black);
            void Poly(int color, params int[] xy)
            {
                var points = new Point[xy.Length/2];
                for(int i=0;i<points.Length;i++) points[i]=new(xy[i*2],xy[i*2+1]);
                brush.Color=Color.FromArgb(color | unchecked((int)0xff000000));
                g.FillPolygon(brush,points);
            }
            const int ink=0x14111f, dark=0x252031, fold=0x413345, leather=0x603e36, edge=0x98633e, gold=0xe6a652;
            int cloth = Cloth(face);
            int lining = Tone(cloth,155);
            var (shade,mid,lit) = look.Armor switch
            {
                3 => (0x152440,0x29426a,0x627992),
                2 => (0x2a2a3e,0x49546c,0x8992a2),
                1 => (Tone(cloth,72),Tone(cloth,123),Tone(cloth,175)),
                _ => (Tone(cloth,65),cloth,lining)
            };
            int trim=look.Armor==3 ? gold : look.Armor==2 ? 0xc3b7a3 : edge;
            int w=look.Width, x=60+p.Lean, y=41+look.Shorter+p.Bend;
            int hip=59+p.Lean/3, belt=71+look.Shorter*2/3+p.Bend;
            bool down=p.Move==FighterMove.Down;
            void Boot(int a,int b,int k,int t,int foot,bool front)
            {
                Poly(ink,a-8,b,a+7,b,k+7,t,foot+5,111,foot+13,116,foot+13,120,foot-7,120,foot-8,114,k-7,t);
                Poly(front?fold:dark,a-6,b,a+5,b,k+5,t,k-5,t);
                Poly(dark,a-6,b,a,b,k+1,t,k-6,t);
                Poly(front?leather:0x382532,k-5,t,k+5,t,foot+3,112,foot+10,117,foot-5,117);
                Poly(ink,k-7,t-1,k+7,t-3,k+6,t+3,k-7,t+5);
                Poly(front?edge:leather,k-6,t,k+6,t-2,k+5,t,k-6,t+3);
                Poly(edge,foot-5,110,foot+3,108,foot+3,110,foot-5,112);
                Poly(front?edge:leather,foot+3,113,foot+9,116,foot+3,116);
            }
            int knee=down ? 108 : 91+look.Shorter/2+p.Bend/3;
            Boot(hip+6,belt,down?87:78+p.Stride,knee,78+p.Stride,false);
            Boot(hip-4,belt,down?56:48-p.Stride,knee+1,39-p.Stride,true);
            // The far arm disappears behind the plate at the shoulder.
            bool support = look.Weapon is "greatsword" or "warhammer" or "light-crossbow";
            bool block = p.Move==FighterMove.Guard || look.Weapon=="";
            int farX=down ? 98 : block ? x+23 : support ? p.Reach-2 : x+26;
            int farY=down ? 112 : block ? y+1 : support ? p.Lift : y+17;
            int jointX = (x+9+farX)/2+2, jointY=Math.Min(110,(y+farY)/2+12);
            Segment(x+8,y+5,jointX,jointY,8,dark);
            Segment(jointX,jointY,farX,farY,7,0x493032);
            Poly(ink,farX-5,farY-3,farX,farY-6,farX+5,farY-3,farX+5,farY+3,farX-3,farY+5);
            Poly(leather,farX-3,farY-2,farX,farY-4,farX+4,farY-2,farX+3,farY+2,farX-3,farY+3);
            // Mantle, split hem, waist and cuirass turn with the shoulders.
            int human = look is { Race:"human", Gender:Gender.Male } ? look.Portrait : 0;
            bool coat = human is 8 or 9 or 10 or 11;
            bool mantle = human is 1 or 2 or 3 or 4 or 7 or 12 or 13 ||
                !coat && face.GetPixel(face.Width/6,face.Height*4/5).A>150;
            if (look.Armor==3) { mantle=true; coat=false; }
            if (!coat)
            {
                int tail=down?23:(mantle?19:31)-p.Stride;
                int hem=belt-(mantle?0:14);
                Poly(ink,x-11,y-4,x+4,y,hip+3,hem+12,tail+13,hem+26,tail+14,hem+21,tail,hem+24);
                Poly(cloth,x-10,y,x,y+5,hip-4,hem+10,tail+18,hem+22,tail+21,hem+15,tail+5,hem+20);
                Poly(lining,x-10,y,hip-13,hem+6,tail+6,hem+19);
                Poly(ink,x-7,y+6,hip-9,hem+10,tail+16,hem+15);
                Poly(look.Armor==3?gold:lining,x-13,y+4,tail+4,hem+20,tail+8,hem+18);
            }
            else if(human==8)
            {
                Poly(ink,hip-11,belt-4,hip+9,belt,hip+18,belt+22,hip+5,belt+15,hip-22,belt+20);
                Poly(cloth,hip-10,belt,hip+8,belt,hip+15,belt+18,hip+4,belt+12,hip-19,belt+17);
                Poly(edge,hip+6,belt,hip+8,belt,hip+14,belt+17,hip+12,belt+15);
            }
            // A second fold breaks up the long straight edge during a lunge.
            Poly(shade,hip-9,belt-4,hip-11,belt+7,hip-5,belt+8);
            Poly(trim,hip-12,belt+7,hip-3,belt+10,hip-1,belt+12,hip-12,belt+9);
            Poly(ink,hip-12,belt-4,hip+11,belt-3,hip+16,belt+12,hip+5,belt+10,hip-1,belt+15,hip-16,belt+11);
            Poly(mid,hip-10,belt,hip+8,belt,hip+12,belt+9,hip+4,belt+6,hip-1,belt+12,hip-13,belt+9);
            Poly(ink,x-14-w,y-2,x+10+w,y-4,x+15+w,y+8,hip+10,belt,hip-11,belt);
            Poly(shade,x-12-w,y,x+9+w,y-2,x+13+w,y+8,hip+8,belt-1,hip-9,belt-1);
            Poly(mid,x-6,y+2,x+8+w,y,x+13+w,y+8,hip+7,belt-5,hip-4,belt-6);
            Poly(lit,x+4,y+2,x+9+w,y,x+12+w,y+8,x+7,y+11);
            if(look.Armor<2)
            {
                // Extend the front opening and the shoulder strap down to the belt.
                Poly(human==8?gold:lining,x+6,y+5,x+8,y+5,hip+6,belt,hip+4,belt);
                if(human is 7 or 9 or 10 || !mantle)
                {
                    Poly(ink,x-11,y,x-5,y,hip+10,belt-7,hip+6,belt-4);
                    Poly(leather,x-10,y,x-7,y,hip+9,belt-6,hip+7,belt-5);
                }
            }
            else for(int i=0;i<3;i++)
            {
                int cy=belt-7-i*4;
                Poly(i==2?trim:shade,hip-8,cy-3,hip+4,cy,hip+10,cy-3,hip+9,cy,hip+4,cy+2,hip-8,cy-1);
            }
            Poly(ink,hip-12,belt-5,hip+11,belt-4,hip+10,belt+3,hip-12,belt+2);
            Poly(leather,hip-11,belt-4,hip+10,belt-3,hip+10,belt+1,hip-11,belt);
            Poly(gold,hip+2,belt-4,hip+8,belt-4,hip+8,belt+1,hip+2,belt+1);
            Poly(dark,hip+3,belt-3,hip+6,belt-3,hip+6,belt,hip+3,belt);
            // The original hood, fur, straps and neckline remain visible above the equipped chest piece.
            Poly(ink,x-15,y-6,x+9,y-7,x+12,y,x+5,y+7,x-14,y+3);
            Poly(fold,x-15,y-5,x+9,y-6,x+6,y+3);
            // Draw the selected face at a single integer-grid resolution, before the near shoulder.
            int head=look.Race=="dragonborn"?46:42;
            g.DrawImage(face,new Rectangle(x-head/2+2,y-31,head,31),0,0,face.Width,face.Height*73/100,GraphicsUnit.Pixel);
            int sx=x-9-w, sy=y+6, hx=p.Reach, hy=p.Lift;
            int collar = look.Armor>=2 ? 7 : 11;
            g.DrawImage(face,new Rectangle(x-16-w,y-2,33+2*w,collar),face.Width/12,face.Height*72/100,face.Width*5/6,face.Height*27/100,GraphicsUnit.Pixel);
            int ex=(sx+hx)/2-5, ey=Math.Min(belt+3,(sy+hy)/2+14);
            if(p.Move==FighterMove.Strike) {ex+=4;ey-=10;}
            if(p.Move==FighterMove.Windup && hy<sy) {ex+=8;ey-=5;}
            void Segment(int ax,int ay,int bx,int by,int size,int cloth)
            {
                using var pen=new Pen(Color.FromArgb(ink|unchecked((int)0xff000000)),size+3) {StartCap=LineCap.Round,EndCap=LineCap.Round};
                g.DrawLine(pen,ax,ay,bx,by);
                pen.Width=size;
                pen.Color=Color.FromArgb(cloth|unchecked((int)0xff000000));
                g.DrawLine(pen,ax,ay,bx,by);
                pen.Width=2;
                pen.Color=Color.FromArgb(edge|unchecked((int)0xff000000));
                g.DrawLine(pen,ax,ay-size/3,bx,by-size/3);
            }
            Segment(sx,sy,ex,ey,9+w,human==9 && look.Armor<2 ? 0xb77f62 : shade);
            Segment(ex,ey,hx,hy,8,leather);
            if(look.Armor>=2 || human==10)
            {
                Poly(ink,sx-10,sy+4,sx-8,sy-7,sx-2,sy-11,sx+6,sy-9,sx+10,sy+1,sx+3,sy+6);
                Poly(mid,sx-8,sy+2,sx-6,sy-6,sx-1,sy-9,sx+5,sy-7,sx+8,sy,sx+3,sy+3);
                Poly(lit,sx-6,sy-5,sx-1,sy-9,sx+4,sy-7,sx+1,sy-5);
                Poly(trim,sx-9,sy,sx+3,sy+2,sx+8,sy-1,sx+8,sy+1,sx+3,sy+4,sx-9,sy+2);
            }
            for(int i=1;i<=2;i++)
            {
                int bx=ex+(hx-ex)*i/3, by=ey+(hy-ey)*i/3;
                int ux=Math.Sign(hy-ey)*3, uy=Math.Sign(hx-ex)*3;
                if(Math.Abs(hx-ex)>Math.Abs(hy-ey)*2) ux=0;
                if(Math.Abs(hy-ey)>Math.Abs(hx-ex)*2) uy=0;
                Poly(i==2?trim:mid,bx-ux,by+uy,bx+ux,by-uy,bx+ux+2,by-uy+1,bx-ux+2,by+uy+1);
            }
            if(look.Armor<2)
            {
                if(human==7)
                {
                    Poly(ink,sx-13,sy+6,sx-9,sy-7,sx+3,sy-9,sx+9,sy+3,sx+2,sy+1,sx,sy+6,sx-6,sy+3);
                    Poly(0xa88065,sx-11,sy+3,sx-8,sy-6,sx+2,sy-8,sx+7,sy+1,sx,sy-1,sx,sy+4,sx-6,sy+1);
                }
                if(human is 12 or 13)
                    Poly(cloth,sx-12,sy-9,sx-2,sy-12,sx+10,sy+2,sx-10,sy+6,sx-15,sy);
                // Carry the actual shoulder fabric over the sleeve, following the lead arm.
                g.DrawImage(face,new Rectangle(sx-8,sy-7,15+w,9),face.Width/6,face.Height*83/100,face.Width/3,face.Height*16/100,GraphicsUnit.Pixel);
            }
            if(look.Armor==3)
            {
                Poly(ink,sx-4,sy-3,sx,sy-7,sx+5,sy-3,sx,sy+1);
                Poly(gold,sx-3,sy-3,sx,sy-6,sx+4,sy-3,sx,sy);
                Poly(0x9fe5eb,sx-1,sy-3,sx,sy-5,sx+2,sy-3,sx,sy-1);
            }
            Poly(ink,hx-6,hy-3,hx-1,hy-6,hx+4,hy-5,hx+6,hy+2,hx+1,hy+6,hx-5,hy+4);
            Poly(leather,hx-4,hy-2,hx,hy-4,hx+3,hy-3,hx+4,hy+2,hx-1,hy+4,hx-4,hy+2);
            Poly(edge,hx-4,hy-2,hx,hy-4,hx+3,hy-3,hx+2,hy,hx-4,hy+1);
        }
        var result=new Bitmap(256,256);
        using var output=Graphics.FromImage(result);
        output.InterpolationMode=InterpolationMode.NearestNeighbor;
        output.PixelOffsetMode=PixelOffsetMode.Half;
        output.DrawImage(tile,new Rectangle(0,0,256,256),0,0,128,128,GraphicsUnit.Pixel);
        return result;
    }
}
