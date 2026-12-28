using System.Drawing.Drawing2D;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Tek kontur hem çizim hem beyaz kenar hem de fare testi için kullanılır.
internal sealed class InnGuest(string art, int x, int y, float scale, Point[] shape,
    ResidentData? person = null, bool mirror = false)
{
    internal ResidentData? Person => person;
    internal Point[] Outline { get; } = shape.Select(p=>new Point(
        x+(int)Math.Round((mirror ? 256-p.X : p.X)*scale),y+(int)Math.Round(p.Y*scale))).ToArray();
    internal Rectangle Bounds => Rectangle.FromLTRB(Outline.Min(p=>p.X),Outline.Min(p=>p.Y),
        Outline.Max(p=>p.X)+1,Outline.Max(p=>p.Y)+1);

    internal bool Contains(Point p)
    {
        if (!Bounds.Contains(p)) return false;
        using var path=new GraphicsPath();
        path.AddPolygon(Outline);
        return path.IsVisible(p);
    }

    internal void Draw(Graphics g, UiImages images)
    {
        var state=g.Save();
        using var mask=new GraphicsPath();
        mask.AddPolygon(Outline);
        g.SetClip(mask,CombineMode.Intersect);
        int size=(int)Math.Round(256*scale);
        var area=new Rectangle(x,y,size,size);
        string file="characters/npc-sprites-v1/sprites/"+art+"-npc-v1.png";
        UiTheme.DrawImage(g,images.Get(file,mirror:mirror),area);
        if (Person?.Person.NpcId=="hanci")
        {
            // Baş katmanı gömlek yakasının hemen üzerinde sonlanır.
            using var collar=new GraphicsPath();
            collar.AddPolygon([new Point(632,290),new Point(716,290),new Point(716,340),
                new Point(685,350),new Point(670,363),new Point(657,358),new Point(647,346),new Point(632,343)]);
            g.SetClip(collar,CombineMode.Intersect);
            UiTheme.DrawImage(g,images.Get("characters/runtime-v1/half-orc/male/idle/south/00.png"),new(516,274,306,306));
        }
        g.Restore(state);
    }

    internal static List<InnGuest> Seat(GameSession session,bool greenford,bool witness)
    {
        var here=ResidentData.All.Where(r=>greenford && r.Person.Settlement=="greenford" && r.Now(session).Place=="inn")
            .ToDictionary(r=>r.Person.NpcId);
        List<InnGuest> guests=[];
        guests.Add(new("profession/male/profession-innkeeper-male",546,293,1f,
            [new(50,119),new(60,102),new(72,79),new(89,64),new(104,56),new(112,44),new(103,28),new(111,11),
         new(126,4),new(145,6),new(153,17),new(153,31),new(159,39),new(155,57),new(170,69),new(183,91),
         new(187,112),new(197,134),new(196,174),new(181,180),new(67,199),new(66,148),new(52,137)],here.GetValueOrDefault("hanci"),true));
        if (witness)
            guests.Add(new("civilian/male/civilian-villager-adult-male",249,413,.72f,
                [new(67,136),new(71,104),new(82,76),new(96,66),new(112,57),new(108,43),new(104,26),new(110,10),
                 new(123,4),new(140,5),new(150,15),new(149,29),new(153,38),new(149,56),new(146,61),new(165,69),
                 new(179,87),new(186,116),new(188,136),new(111,136),new(106,125),new(88,125),new(85,136)]));
        if (here.TryGetValue("emine",out var baker))
            guests.Add(new("civilian/female/civilian-villager-elder-female",154,377,.83f,
                [new(66,168),new(64,140),new(72,116),new(81,104),new(98,94),new(98,77),new(103,62),new(116,51),
                 new(139,53),new(154,62),new(161,74),new(156,96),new(171,109),new(181,131),new(186,146),
                 new(173,146),new(163,157),new(137,157),new(137,149),new(117,149),new(109,165)],baker));
        if (here.TryGetValue("ciftci",out var farmer))
        {
            // Tanığın masası doluysa çiftçi ön masaya geçer.
            guests.Add(new("profession/female/profession-farmer-female",witness ? 277 : 211,witness ? 477 : 410,.79f,
                [new(43,49),new(64,31),new(70,13),new(82,5),new(102,6),new(114,15),new(136,14),
                 new(142,20),new(119,37),new(112,60),new(129,68),new(150,122),new(147,130),new(40,130),
                 new(32,117),new(48,79),new(74,61),new(74,48),new(50,56)],farmer,true));
        }
        if(here.TryGetValue("tuccar",out var trader))
            guests.Add(new("profession/male/profession-merchant-male",witness ? 381 : 335,458,.81f,
                [new(79,119),new(93,78),new(101,67),new(125,53),new(120,37),new(133,15),new(149,5),
                 new(167,7),new(178,26),new(174,54),new(195,68),new(197,86),new(224,87),new(218,114),
                 new(220,129),new(207,140),new(197,140),new(200,153),new(80,153)],trader));
        if(here.TryGetValue("yolcu",out var traveler))
            guests.Add(new("civilian/male/civilian-traveler-male",501,429,.91f,
                [new(56,117),new(65,84),new(65,71),new(84,53),new(96,48),new(99,34),new(91,22),
                 new(101,24),new(114,9),new(131,7),new(145,17),new(140,46),new(154,58),new(164,96),
                 new(174,119),new(176,164),new(48,164)],traveler,true));
        return guests;
    }
}
