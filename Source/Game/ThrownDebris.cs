namespace Markwardt.ZombieSurvival;

/// <summary>A brick or a chunk of concrete lobbed by a pitcher: it leaves the hand, climbs, turns over and drops on the spot where its target stood, with a shadow on the ground that shrinks while it climbs and grows as it comes down. It frees itself on arrival; the host decides who it hurts.</summary>
public sealed partial class ThrownDebris : Node2D
{
    private readonly Vector2 from;

    private readonly Vector2 to;

    private readonly float seconds;

    private readonly bool brick;

    private readonly float spin;

    private float age;

    /// <summary>Creates the flight of a thrown chunk from the feet of the thrower to the ground at a spot; the chunk leaves the hand a few pixels up.</summary>
    public ThrownDebris(Vector2 from, Vector2 to, float seconds, int seed)
    {
        this.from = from;
        this.to = to;
        this.seconds = Math.Max(0.1f, seconds);
        brick = seed % 2 == 0;
        spin = 7f + (seed % 5);
        Position = from;
        ZIndex = 30;
    }

    /// <summary>The height of the hand a chunk leaves, in pixels.</summary>
    public static readonly float HandHeight = 30f;

    /// <summary>Gets the height of the chunk above the ground at a share of the flight, in pixels: it leaves the hand, climbs and drops to the ground.</summary>
    public static float HeightAt(float share)
    {
        float t = Math.Clamp(share, 0f, 1f);
        return (HandHeight * (1f - t)) + (62f * MathF.Sin(t * MathF.PI));
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        float t = Math.Clamp(age / seconds, 0f, 1f);
        Position = from.Lerp(to, t) + new Vector2(0f, -HeightAt(t));
        QueueRedraw();
        if (age >= seconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        float t = Math.Clamp(age / seconds, 0f, 1f);
        float height = HeightAt(t);
        float size = 3f + (5f * Math.Clamp(1f - (height / 90f), 0f, 1f));
        DrawSetTransform(new Vector2(0f, height), 0f, Vector2.One);
        DrawColoredPolygon(Ellipse(size * 1.3f, size * 0.45f), new Color(0f, 0f, 0f, 0.35f));
        DrawSetTransform(Vector2.Zero, t * spin, new Vector2(1.5f, 1.5f));
        if (brick)
        {
            DrawRect(new Rect2(-3f, -2f, 6f, 4f), new Color(0.2f, 0.1f, 0.08f));
            DrawRect(new Rect2(-2f, -1f, 4f, 2f), new Color(0.66f, 0.34f, 0.26f));
            DrawRect(new Rect2(-2f, -1f, 2f, 1f), new Color(0.78f, 0.46f, 0.36f));
        }
        else
        {
            DrawColoredPolygon([new Vector2(-3f, 1f), new Vector2(-1f, -3f), new Vector2(3f, -2f), new Vector2(3f, 2f), new Vector2(-1f, 3f)], new Color(0.2f, 0.2f, 0.22f));
            DrawColoredPolygon([new Vector2(-2f, 1f), new Vector2(-1f, -2f), new Vector2(2f, -1f), new Vector2(2f, 1f), new Vector2(-1f, 2f)], new Color(0.6f, 0.6f, 0.6f));
        }
    }

    private static Vector2[] Ellipse(float rx, float ry)
    {
        Vector2[] points = new Vector2[12];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * MathF.Tau / points.Length;
            points[i] = new Vector2(MathF.Cos(angle) * rx, MathF.Sin(angle) * ry);
        }

        return points;
    }
}
