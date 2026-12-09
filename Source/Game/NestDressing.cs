namespace Markwardt.ZombieSurvival;

/// <summary>The nest a hive mother has made of its spot: a dark wet stain on the floor, swollen egg sacs heaped round it and thin veins running out over the ground. It sits behind the mother and breathes slowly with her, a swell of a pixel or two a few seconds apart.</summary>
public sealed partial class NestDressing : Node2D
{
    private readonly List<(Vector2 At, float Width, float Height, int Tone)> sacs = [];

    private readonly List<Vector2[]> veins = [];

    private float clock;

    /// <summary>Creates the nest of one mother; the seed shapes it.</summary>
    public NestDressing(int seed)
    {
        SeededRandom random = SeededRandom.From(seed, 62);
        ZIndex = -1;
        for (int i = 0; i < 7; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            sacs.Add((new Vector2(side * random.Range(22f, 52f), random.Range(-3f, 6f)), random.Range(6f, 11f), random.Range(5f, 9f), random.Int(0, 3)));
        }

        for (int i = 0; i < 5; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float length = random.Range(40f, 90f);
            List<Vector2> points = [new(0f, 1f)];
            for (int k = 1; k <= 4; k++)
            {
                points.Add(new Vector2(side * length * k / 4f, 1f + random.Range(-3f, 4f)));
            }

            veins.Add([.. points]);
        }
    }

    public override void _Process(double delta)
    {
        clock += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        float swell = MathF.Sin(clock * 1.1f) * 0.5f;
        DrawColoredPolygon(Ellipse(78f, 12f), new Color(0.12f, 0.03f, 0.05f, 0.5f));
        DrawColoredPolygon(Ellipse(52f, 8f), new Color(0.2f, 0.04f, 0.07f, 0.55f));
        foreach (Vector2[] vein in veins)
        {
            DrawPolyline(vein, new Color(0.34f, 0.06f, 0.1f, 0.8f), 2f);
            DrawPolyline(vein, new Color(0.55f, 0.14f, 0.18f, 0.7f), 1f);
        }

        Color[] tones = [new(0.55f, 0.28f, 0.3f), new(0.62f, 0.34f, 0.32f), new(0.48f, 0.22f, 0.28f), new(0.66f, 0.42f, 0.36f)];
        foreach ((Vector2 at, float width, float height, int tone) in sacs)
        {
            float w = width + swell;
            float h = height + swell;
            DrawColoredPolygon(Shift(Ellipse(w + 1f, h + 1f), at), new Color(0.2f, 0.05f, 0.08f));
            DrawColoredPolygon(Shift(Ellipse(w, h), at + new Vector2(0f, -1f)), tones[tone]);
            DrawColoredPolygon(Shift(Ellipse(w * 0.4f, h * 0.35f), at + new Vector2(-w * 0.3f, -h * 0.5f)), tones[tone].Lightened(0.3f));
        }
    }

    private static Vector2[] Shift(Vector2[] points, Vector2 by)
        => [.. points.Select(p => p + by)];

    private static Vector2[] Ellipse(float rx, float ry)
    {
        Vector2[] points = new Vector2[16];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * MathF.Tau / points.Length;
            points[i] = new Vector2(MathF.Cos(angle) * rx, MathF.Sin(angle) * ry);
        }

        return points;
    }
}
