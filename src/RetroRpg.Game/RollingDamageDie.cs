using System.Numerics;

namespace RetroRpg.Game;

// The screen receives the original damage roll. Rotating the model never consumes gameplay RNG.
internal static class RollingDamageDie
{
    internal const int Duration = 15;
    internal const int LandedTick = 4;
    private static readonly Dictionary<int, Face[]> Models = [];
    private sealed record Face(Vector3 Normal, Vector3 Center, Vector3 Right, Vector3 Up, Vector3[] Corners);

    internal static int Draw(Graphics g, Rectangle box, int sides, int value, int ticks)
    {
        if (sides == 20) return RollingD20.Draw(g, box, value, ticks, Duration);
        if (!Models.TryGetValue(sides, out var faces)) Models[sides] = faces = Build(sides);
        Face landed = faces[value - 1];
        float t = Math.Clamp((ticks - (float)LandedTick) / (Duration - LandedTick), 0, 1);
        var spin = Matrix4x4.CreateFromYawPitchRoll(8*t*t, 5*t*t, 3*t*t);
        Vector3 Turn(Vector3 p) => Vector3.Transform(new(Vector3.Dot(p,landed.Right), Vector3.Dot(p,landed.Up), Vector3.Dot(p,landed.Normal)), spin);
        float radius = Math.Min(box.Width, box.Height) * .43f;
        PointF Project(Vector3 p) => new(box.X + box.Width * .5f + radius * (p.X - .35f*t),
            box.Y + box.Height * .54f - radius * (p.Y + .35f*t*Math.Abs(MathF.Sin(t*8))));
        using var shadow = new SolidBrush(Color.FromArgb(110, 17, 12, 14));
        g.FillEllipse(shadow, box.X + box.Width*.18f, box.Y + box.Height*.84f, box.Width*.64f, box.Height*.1f);
        using var edge = new Pen(Color.Peru, Math.Max(1f, radius*.025f));
        float nearest = -1;
        int visible = 0;
        for (int i = 0; i < faces.Length; i++)
        {
            Face face = faces[i];
            Vector3 n = Turn(face.Normal);
            if (n.Z <= 0) continue;
            PointF[] polygon = face.Corners.Select(p => Project(Turn(p))).ToArray();
            int light = (int)(47*n.Z + 16*n.Y - 12*n.X);
            using var brush = new SolidBrush(Color.FromArgb(99+light, 46+light, 21+light));
            g.FillPolygon(brush, polygon);
            g.DrawPolygon(edge, polygon);
            if (i >= sides) continue;
            if (n.Z > nearest) { nearest = n.Z; visible = i+1; }
            if (n.Z < .38f) continue;
            float size = face.Corners.Min(p => Vector3.Distance(p, face.Center)) * .135f;
            Vector3 right = Turn(face.Right) * size, down = -Turn(face.Up) * size;
            RollingD20.DrawNumber(g, i+1, Turn(face.Center), right, down, Project);
        }
        return visible;
    }

    private static Face[] Build(int sides)
    {
        static Vector3[] Ring(int n, float y, float offset = 0) => Enumerable.Range(0,n).Select(i =>
        {
            float a = (i+offset)*MathF.Tau/n;
            return new Vector3(MathF.Cos(a),y,MathF.Sin(a));
        }).ToArray();
        Vector3[] points;
        switch (sides)
        {
            case 2:
                points = [..Ring(10,.18f), ..Ring(10,-.18f)];
                break;
            case 4:
                points = [new(1,1,1),new(-1,-1,1),new(-1,1,-1),new(1,-1,-1)];
                break;
            case 6:
                points = (from x in new[]{-1,1} from y in new[]{-1,1} from z in new[]{-1,1} select new Vector3(x,y,z)).ToArray();
                break;
            case 8:
                points = [Vector3.UnitX,-Vector3.UnitX,Vector3.UnitY,-Vector3.UnitY,Vector3.UnitZ,-Vector3.UnitZ];
                break;
            case 12:
                float phi = (1 + MathF.Sqrt(5))/2;
                var vertices = new List<Vector3>();
                foreach (int a in new[]{-1,1})
                foreach (int b in new[]{-1,1})
                {
                    vertices.Add(new(0,a/phi,b*phi)); vertices.Add(new(a/phi,b*phi,0)); vertices.Add(new(a*phi,0,b/phi));
                    vertices.Add(new(a,b,1)); vertices.Add(new(a,b,-1));
                }
                points = vertices.ToArray();
                break;
            default:
                // The dual of an antiprism gives a die with one kite per face (e.g. d10 and d14).
                if (sides % 2 == 0)
                {
                    int n = sides/2;
                    var antiprism = Hull([..Ring(n,.82f), ..Ring(n,-.82f,.5f)]);
                    points = antiprism.Select(f => f.Normal / Vector3.Dot(f.Normal,f.Center)).ToArray();
                }
                else points = [..Ring(sides-1,-.4f), new(0,1,0)];
                break;
        }
        float scale = points.Max(p => p.Length());
        var faces = Hull(points.Select(p => p/scale).ToArray());
        return sides == 2 ? faces.OrderByDescending(f => Math.Abs(f.Normal.Y)).ToArray() : faces;
    }

    private static Face[] Hull(Vector3[] points)
    {
        var faces = new List<Face>();
        for (int a = 0; a < points.Length; a++)
        for (int b = a+1; b < points.Length; b++)
        for (int c = b+1; c < points.Length; c++)
        {
            Vector3 normal = Vector3.Cross(points[b]-points[a],points[c]-points[a]);
            if (normal.LengthSquared() < .000001f) continue;
            normal = Vector3.Normalize(normal);
            if (Vector3.Dot(normal,points[a]) < 0) normal = -normal;
            float plane = Vector3.Dot(normal,points[a]);
            if (points.Any(p => Vector3.Dot(p,normal) > plane+.0001f) ||
                faces.Any(f => Vector3.Dot(f.Normal,normal) > .99999f)) continue;
            var corners = points.Where(p => Math.Abs(Vector3.Dot(p,normal)-plane) < .0001f).ToArray();
            Vector3 center = corners.Aggregate(Vector3.Zero,(sum,p) => sum+p)/corners.Length;
            Vector3 right = Vector3.Normalize(points[b]-points[a]);
            Vector3 up = Vector3.Cross(normal,right);
            corners = corners.OrderBy(p => MathF.Atan2(Vector3.Dot(p-center,up),Vector3.Dot(p-center,right))).ToArray();
            faces.Add(new(normal,center,right,up,corners));
        }
        return faces.ToArray();
    }
}
