namespace Markwardt.ZombieSurvival;

/// <summary>The recent path of a player: a short list of points a pet can trail by standing a set distance back along it. Followers need no path finding, because they walk where the owner already walked.</summary>
public sealed class PetTrail
{
    /// <summary>The fewest pixels the owner moves before a new point is kept.</summary>
    public static readonly float Step = 3f;

    private static readonly int capacity = 220;

    private readonly Vector2[] points = new Vector2[capacity];

    private int head;

    private int count;

    /// <summary>Gets the newest point, the owner's place, or zero for an empty trail.</summary>
    public Vector2 Head => count == 0 ? Vector2.Zero : points[head];

    /// <summary>Gets how many points are kept.</summary>
    public int Count => count;

    /// <summary>Forgets the path and starts again at a place, as when the owner goes through a door.</summary>
    public void Reset(Vector2 at)
    {
        count = 1;
        head = 0;
        points[0] = at;
    }

    /// <summary>Adds the owner's place. A step shorter than <see cref="Step"/> only moves the newest point, so a standing owner does not fill the trail.</summary>
    public void Add(Vector2 at)
    {
        if (count == 0)
        {
            Reset(at);
            return;
        }

        if (points[head].DistanceTo(at) < Step)
        {
            return;
        }

        head = (head + 1) % capacity;
        points[head] = at;
        count = Math.Min(capacity, count + 1);
    }

    /// <summary>Returns the place a distance back along the path from the owner. A distance beyond the path gives its oldest point.</summary>
    public Vector2 PointBehind(float distance, Vector2 owner)
    {
        if (count == 0)
        {
            return owner;
        }

        Vector2 from = owner;
        float left = Math.Max(0f, distance);
        for (int i = 0; i < count; i++)
        {
            Vector2 next = points[((head - i) % capacity + capacity) % capacity];
            float segment = from.DistanceTo(next);
            if (segment >= left)
            {
                return segment <= 0.001f ? next : from.Lerp(next, left / segment);
            }

            left -= segment;
            from = next;
        }

        return from;
    }
}
