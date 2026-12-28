using System.Numerics;

namespace RetroRpg.Core.World;

// Virajda kare sayacı sıfırlanmaz. Kısa bir kenardan artan mesafe aynı karede sonrakine aktarılır.
public sealed class RoadWalk(IReadOnlyList<int> path)
{
    public const float Speed = 205f;
    private static readonly RoadNetwork Roads = RoadNetwork.World;
    private float _along;
    public int Next { get; private set; } = 1;
    public bool Finished => Next >= path.Count;
    public float Distance { get; private set; }
    public Vector2 Position { get; private set; } = Roads[path[0]];

    public void Advance(float seconds, Func<int, bool, bool> onArrival)
    {
        float remaining = seconds * Speed;
        while (remaining > 0 && !Finished)
        {
            Vector2 a = Roads[path[Next - 1]], b = Roads[path[Next]];
            float length = Vector2.Distance(a, b);
            float left = length - _along;
            if (remaining < left)
            {
                _along += remaining;
                Distance += remaining;
                Position = Vector2.Lerp(a, b, _along / length);
                return;
            }
            Distance += left;
            remaining -= left;
            _along = 0;
            Position = b;
            int id = path[Next++];
            if (!onArrival(id, Finished)) return;
        }
    }
}
