namespace Markwardt.ZombieSurvival;

/// <summary>Two ranks of crisp, hazy towers standing behind the street's buildings, so the gaps above low roofs show a dense city instead of empty sky. Drawn in grey and tinted by the time of day like the sky.</summary>
public sealed partial class SkylineView : Node2D
{
    private static readonly Color[] haze =
    [
        new(0.12f, 0.14f, 0.24f),
        new(0.56f, 0.48f, 0.6f),
        new(0.62f, 0.7f, 0.82f),
        new(0.46f, 0.38f, 0.52f),
    ];

    private readonly List<Tower> towers = [];

    public SkylineView(float width, int seed)
    {
        LightMask = 2;
        ZIndex = -3;
        TextureFilter = TextureFilterEnum.Nearest;
        SeededRandom random = SeededRandom.From(seed, 61);
        for (int rank = 0; rank < 2; rank++)
        {
            float x = -60f - random.Range(0f, 50f);
            while (x < width + 60f)
            {
                float w = random.Range(rank == 0 ? 46f : 36f, rank == 0 ? 96f : 84f);
                float top = rank == 0 ? random.Range(14f, 96f) : random.Range(52f, 150f);
                towers.Add(new Tower(x, top, w, rank, random.Int(1, int.MaxValue)));
                x += w + random.Range(-10f, 6f);
            }
        }
    }

    /// <summary>Tints the towers for the time of day, dividing out the scene ambient like the sky does.</summary>
    public void Apply(DayCycle cycle, Color ambient)
    {
        (SkyPhase a, SkyPhase b, float t) = cycle.Sky;
        Color tint = haze[(int)a].Lerp(haze[(int)b], t);
        Modulate = new Color(tint.R / Math.Max(0.05f, ambient.R), tint.G / Math.Max(0.05f, ambient.G), tint.B / Math.Max(0.05f, ambient.B));
    }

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
        float far = tower.Rank == 0 ? 1f : 0.74f;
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

    private readonly record struct Tower(float X, float Top, float Width, int Rank, int Seed);
}
