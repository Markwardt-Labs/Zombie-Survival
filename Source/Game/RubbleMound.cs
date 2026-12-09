namespace Markwardt.ZombieSurvival;

/// <summary>A small pile of rubble that covers a gnawer lying buried: grey chunks heaped in a low cone with a clawed hand sticking out of it. It sits on the buried zombie until the zombie bursts out.</summary>
public sealed partial class RubbleMound : Node2D
{
    private readonly List<(Vector2[] Shape, Color Color)> chunks = [];

    private readonly float clawX;

    /// <summary>Creates the mound of one buried zombie; the seed shapes the chunks.</summary>
    public RubbleMound(int seed)
    {
        SeededRandom random = SeededRandom.From(seed, 61);
        Scale = new Vector2(1.4f, 1.4f);
        clawX = random.Range(-5f, 5f);
        Color[] greys = [new(0.36f, 0.35f, 0.34f), new(0.45f, 0.44f, 0.42f), new(0.28f, 0.27f, 0.27f), new(0.52f, 0.5f, 0.47f)];
        for (int row = 0; row < 3; row++)
        {
            int count = 5 - row;
            for (int i = 0; i < count; i++)
            {
                float x = ((i - ((count - 1) / 2f)) * 8f) + random.Range(-1.5f, 1.5f);
                float y = -row * 4f;
                float w = random.Range(4f, 7f);
                float h = random.Range(3f, 5f);
                Vector2[] shape = [new(x - w, y), new(x - (w * 0.6f), y - h), new(x + (w * 0.3f), y - h - 1f), new(x + w, y - 1f), new(x + (w * 0.8f), y + 1f)];
                chunks.Add((shape, random.Pick(greys)));
            }
        }
    }

    public override void _Draw()
    {
        DrawColoredPolygon(Ellipse(20f, 5f), new Color(0f, 0f, 0f, 0.3f));
        foreach ((Vector2[] shape, Color color) in chunks)
        {
            DrawColoredPolygon(shape, color);
            DrawPolyline([.. shape, shape[0]], color.Darkened(0.4f), 1f);
        }

        Color skin = new(0.6f, 0.56f, 0.5f);
        Color edge = new(0.16f, 0.12f, 0.1f);
        Vector2 root = new(clawX, -9f);
        DrawLine(root, root + new Vector2(1f, -7f), edge, 4f);
        DrawLine(root, root + new Vector2(1f, -7f), skin, 2f);
        for (int i = -1; i <= 1; i++)
        {
            DrawLine(root + new Vector2(1f, -7f), root + new Vector2(1f + (i * 2f), -11f), edge, 1f);
        }
    }

    private static Vector2[] Ellipse(float rx, float ry)
    {
        Vector2[] points = new Vector2[14];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * MathF.Tau / points.Length;
            points[i] = new Vector2(MathF.Cos(angle) * rx, MathF.Sin(angle) * ry);
        }

        return points;
    }
}
