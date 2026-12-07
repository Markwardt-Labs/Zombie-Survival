namespace Markwardt.ZombieSurvival;

/// <summary>One rank of hazy towers behind the street's buildings, scrolling at its own fraction of the camera's speed. Rank 0 is the near rank.</summary>
public sealed partial class SkylineRank : Node2D
{
    private readonly List<Tower> towers = [];

    private readonly float factor;

    private readonly int rank;

    public SkylineRank(float width, int seed, int rank, float factor)
    {
        this.rank = rank;
        this.factor = factor;
        LightMask = 2;
        SeededRandom random = SeededRandom.From(seed, 61 + rank);
        float end = (factor * width) + 380f;
        float x = -360f - random.Range(0f, 50f);
        while (x < end)
        {
            float w = random.Range(rank == 0 ? 46f : 36f, rank == 0 ? 96f : 84f);
            float top = rank == 0 ? random.Range(14f, 96f) : random.Range(52f, 150f);
            towers.Add(new Tower(x, top, w, random.Int(1, int.MaxValue)));
            x += w + random.Range(-10f, 6f);
        }
    }

    /// <summary>Places the rank for a camera centre x so it moves at its fraction of the world's speed.</summary>
    public void Follow(float cameraX)
        => Position = new Vector2(MathF.Round((1f - factor) * cameraX), 0f);

    public override void _Draw()
    {
        foreach (Tower tower in towers)
        {
            DrawTower(tower);
        }
    }

    private static Color Grey(float value)
        => new(value, value, value);

    private void DrawTower(Tower tower)
    {
        SeededRandom random = SeededRandom.From(tower.Seed, 62);
        float far = rank == 0 ? 1f : 0.74f;
        float x = MathF.Round(tower.X);
        float w = MathF.Round(tower.Width);
        float top = MathF.Round(tower.Top);
        float height = 212f - top;
        DrawRect(new Rect2(x, top, w, height), Grey(far));
        DrawRect(new Rect2(x + w - 4, top, 4, height), Grey(far * 0.86f));
        DrawRect(new Rect2(x, top, w, 1), Grey(Math.Min(1f, far * 1.08f)));
        int crown = random.Int(0, 5);
        float mid = x + (w / 2f);
        switch (crown)
        {
            case 0:
                DrawRect(new Rect2(x + (w * 0.22f), top - 7, w * 0.56f, 7), Grey(far * 0.95f));
                DrawRect(new Rect2(x + (w * 0.22f), top - 7, w * 0.56f, 1), Grey(Math.Min(1f, far * 1.08f)));
                break;
            case 1:
                DrawRect(new Rect2(mid, top - 14, 1, 14), Grey(far * 0.8f));
                DrawRect(new Rect2(mid - 2, top - 10, 5, 1), Grey(far * 0.8f));
                break;
            case 2:
                DrawRect(new Rect2(x + 6, top - 6, 7, 6), Grey(far * 0.82f));
                DrawRect(new Rect2(x + 5, top - 8, 9, 2), Grey(far * 0.9f));
                break;
            case 3:
                DrawRect(new Rect2(x + 4, top - 4, w - 8, 4), Grey(far * 0.92f));
                DrawRect(new Rect2(x + 9, top - 8, w - 18, 4), Grey(far * 0.96f));
                break;
            default:
                break;
        }

        float pitchX = random.Pick(new[] { 6f, 7f, 8f });
        float pitchY = random.Pick(new[] { 7f, 8f, 9f });
        float skip = random.Range(0.05f, 0.3f);
        for (float wy = top + 6; wy < 200f; wy += pitchY)
        {
            for (float wx = x + 4; wx < x + w - 6; wx += pitchX)
            {
                if (random.Chance(skip))
                {
                    continue;
                }

                DrawRect(new Rect2(wx, wy, 3, 4), Grey(far * (random.Chance(0.12f) ? 0.95f : 0.62f)));
            }
        }

        for (float ly = top + (pitchY * 4); ly < 200f; ly += pitchY * 4)
        {
            DrawRect(new Rect2(x, ly, w, 1), Grey(far * 0.82f));
        }
    }

    private readonly record struct Tower(float X, float Top, float Width, int Seed);
}
