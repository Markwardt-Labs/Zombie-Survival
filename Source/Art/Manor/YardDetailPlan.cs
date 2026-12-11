namespace Markwardt.ZombieSurvival;

/// <summary>What grows or lies on one spot of the manor grounds.</summary>
public enum YardMarkKind
{
    /// <summary>A stretch of ranker, darker grass.</summary>
    Lush,

    /// <summary>Earth worn or scratched bare.</summary>
    Bare,

    /// <summary>Clover.</summary>
    Clover,

    /// <summary>Daisies.</summary>
    Daisies,

    /// <summary>Dandelions.</summary>
    Dandelions,

    /// <summary>A clump of grass nobody has cut.</summary>
    Tuft,

    /// <summary>Fallen leaves.</summary>
    Leaves,

    /// <summary>A few stones.</summary>
    Stones,

    /// <summary>Grass creeping over the edge of the path.</summary>
    PathEdge,

    /// <summary>A hollow worn into the path.</summary>
    Rut,
}

/// <summary>One mark on the grounds.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Rect">Where it lies, in whole pixels.</param>
/// <param name="Seed">Picks its shape.</param>
public readonly record struct YardMark(YardMarkKind Kind, Rect2 Rect, int Seed);

/// <summary>Plans the small growth and wear over the lawn and path of the manor from the seed of the zone, so the grounds do not read as one square of turf laid again and again. It is only looks and every peer plans the same.</summary>
public static class YardDetailPlan
{
    /// <summary>The size of a cell that holds at most one mark of the lawn.</summary>
    public static readonly Vector2 Cell = new(78f, 46f);

    private static readonly (YardMarkKind Kind, float Weight, int Width, int Height)[] lawn =
    [
        (YardMarkKind.Lush, 2f, 56, 20), (YardMarkKind.Bare, 1f, 40, 14), (YardMarkKind.Clover, 1.8f, 30, 14), (YardMarkKind.Daisies, 1f, 30, 14),
        (YardMarkKind.Dandelions, 0.7f, 26, 12), (YardMarkKind.Tuft, 2.4f, 16, 12), (YardMarkKind.Leaves, 1.2f, 34, 14), (YardMarkKind.Stones, 0.6f, 20, 8),
    ];

    /// <summary>Returns the marks of a lawn, none of which reaches onto the path.</summary>
    public static List<YardMark> Lawn(int seed, Rect2 area, Rect2 path)
    {
        SeededRandom random = SeededRandom.From(seed, 9850);
        List<float> weights = [.. lawn.Select(k => k.Weight)];
        List<YardMark> marks = [];
        for (float top = area.Position.Y; top + Cell.Y <= area.End.Y; top += Cell.Y)
        {
            for (float left = area.Position.X; left + Cell.X <= area.End.X; left += Cell.X)
            {
                if (!random.Chance(0.7f))
                {
                    continue;
                }

                (YardMarkKind kind, _, int width, int height) = lawn[random.Weighted(weights)];
                float x = MathF.Round(left + random.Range(0f, Cell.X - width));
                float y = MathF.Round(top + random.Range(0f, MathF.Max(0f, Cell.Y - height)));
                YardMark mark = new(kind, new Rect2(x, y, width, height), random.Int(1, 100000));
                if (!mark.Rect.Intersects(path))
                {
                    marks.Add(mark);
                }
            }
        }

        return marks;
    }

    /// <summary>Returns the creeping edges and the ruts of a path.</summary>
    public static List<YardMark> Path(int seed, Rect2 path)
    {
        SeededRandom random = SeededRandom.From(seed, 9860);
        List<YardMark> marks = [];
        foreach (float edge in new[] { path.Position.X - 4f, path.End.X - 6f })
        {
            for (float y = path.Position.Y + random.Int(0, 20); y + 12f < path.End.Y; y += random.Int(16, 44))
            {
                marks.Add(new YardMark(YardMarkKind.PathEdge, new Rect2(edge, MathF.Round(y), 10f, random.Int(6, 13)), random.Int(1, 100000)));
            }
        }

        for (float y = path.Position.Y + random.Int(10, 60); y + 14f < path.End.Y; y += random.Int(44, 96))
        {
            float width = random.Int(14, 34);
            marks.Add(new YardMark(YardMarkKind.Rut, new Rect2(MathF.Round(path.Position.X + 6f + random.Range(0f, MathF.Max(0f, path.Size.X - 12f - width))), MathF.Round(y), width, random.Int(6, 12)), random.Int(1, 100000)));
        }

        return marks;
    }
}
