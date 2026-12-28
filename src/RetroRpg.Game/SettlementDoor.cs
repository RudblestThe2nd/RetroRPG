namespace RetroRpg.Game;

// Harita 1024 × 896, oyun sahnesi 800 × 700. Kontur ve fare aynı köşeleri kullanır.
internal sealed class SettlementDoor
{
    public string Id { get; }
    public string[] Actions { get; }
    public string Name { get; }
    public string Tip { get; }
    public Point[] Outline { get; }
    public Rectangle Bounds { get; }
    public Point Center => new(Bounds.Left+Bounds.Width/2,Bounds.Top+Bounds.Height/2);

    public SettlementDoor(string id,string name,string tip,params (int X,int Y)[] corners)
        : this(new Rectangle(0,0,1024,896),id,name,tip,corners) { }

    public SettlementDoor(Rectangle crop,string id,string name,string tip,params (int X,int Y)[] corners)
    {
        Id=id;
        Actions=id.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        Name=name;
        Tip=tip;
        Outline=corners.Select(c=>Project(crop,new Point(c.X,c.Y))).ToArray();
        Bounds=Rectangle.FromLTRB(Outline.Min(p=>p.X),Outline.Min(p=>p.Y),
            Outline.Max(p=>p.X)+1,Outline.Max(p=>p.Y)+1);
    }

    public static Point Project(Rectangle crop,Point p) => new(
        ((p.X-crop.Left)*800+crop.Width/2)/crop.Width,
        ((p.Y-crop.Top)*700+crop.Height/2)/crop.Height);

    // Bazı çatılar içbükey. Ortası boşsa yaklaşma odağını en yakın iç noktaya taşı.
    public Point Inside()
    {
        if (Contains(Center)) return Center;
        for (int delta=1;delta<Math.Max(Bounds.Width,Bounds.Height);delta++)
        {
            foreach (var p in new Point[]{new(Center.X+delta,Center.Y),new(Center.X-delta,Center.Y),
                         new(Center.X,Center.Y+delta),new(Center.X,Center.Y-delta)})
                if (Contains(p)) return p;
        }
        throw new InvalidOperationException(Name);
    }

    public bool Contains(Point p)
    {
        bool inside=false;
        Point a=Outline[^1];
        foreach (var b in Outline)
        {
            if ((a.Y>p.Y)!=(b.Y>p.Y) && p.X<a.X+(double)(b.X-a.X)*(p.Y-a.Y)/(b.Y-a.Y))
                inside=!inside;
            a=b;
        }
        return inside;
    }
}
