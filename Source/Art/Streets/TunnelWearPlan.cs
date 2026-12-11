namespace Markwardt.ZombieSurvival;

/// <summary>What has happened to one spot of a tunnel.</summary>
public enum TunnelMarkKind
{
    /// <summary>Tiles, bricks or stones fallen out of the wall.</summary>
    Missing,

    /// <summary>A stretch of wall repaired in something else.</summary>
    Patch,

    /// <summary>Water seeping down the wall.</summary>
    Damp,

    /// <summary>Pale salts crusted where water dries.</summary>
    Lime,

    /// <summary>Moss and slime at the foot of the wall.</summary>
    Moss,

    /// <summary>A crack.</summary>
    Crack,

    /// <summary>A rusty weep from a bolt or a bar.</summary>
    Rust,

    /// <summary>Concrete broken away to its bars.</summary>
    Spall,

    /// <summary>Roots pushed through from above.</summary>
    Roots,

    /// <summary>A dark stain on the floor.</summary>
    Stain,

    /// <summary>A floor slab broken or sunk.</summary>
    Broken,

    /// <summary>Grit and rubbish washed or blown together.</summary>
    Grit,

    /// <summary>A wide stretch of wall gone darker or paler than the rest.</summary>
    Shade,
}

/// <summary>One mark of wear in a tunnel.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Rect">Where it lies, in whole pixels.</param>
/// <param name="Seed">Picks its shape.</param>
public readonly record struct TunnelMark(TunnelMarkKind Kind, Rect2 Rect, int Seed);

/// <summary>
/// Plans the wear of the walls and floors of a whole tunnel from the seed of its zone, so one stretch of tiles or bricks does not look like the next.
/// It is flat and blocks nothing, and every peer plans the same.
/// </summary>
public static class TunnelWearPlan
{
    private static readonly Color[] bands = [new(0.55f, 0.46f, 0.2f), new(0.52f, 0.24f, 0.18f), new(0.22f, 0.36f, 0.52f), new(0.28f, 0.44f, 0.26f), new(0.58f, 0.55f, 0.46f), new(0.56f, 0.34f, 0.16f)];

    /// <summary>The y the walls are painted from.</summary>
    public static readonly float WallTop = 90f;

    /// <summary>Returns the colour of the tile band along a subway tunnel, each line its own.</summary>
    public static Color Band(int seed)
        => bands[SeededRandom.From(seed, 9870).Int(0, bands.Length)];

    /// <summary>Returns the cell of the covering of a wall, which missing and patched pieces line up with: tiles, bricks, panels or stones.</summary>
    public static Vector2I CellOf(AccessType access)
        => access switch
        {
            AccessType.Subway => new Vector2I(16, 10),
            AccessType.Sewer => new Vector2I(16, 8),
            AccessType.Catacomb => new Vector2I(28, 14),
            _ => new Vector2I(12, 12),
        };

    /// <summary>Returns the marks of the back wall of a tunnel of a width whose floor starts at <paramref name="floorTop"/>.</summary>
    public static List<TunnelMark> Wall(int seed, AccessType access, float width, float floorTop)
    {
        SeededRandom random = SeededRandom.From(seed, 9871);
        List<TunnelMark> marks = [];
        (TunnelMarkKind Kind, float Weight)[] kinds = WallKinds(access);
        List<float> weights = [.. kinds.Select(k => k.Weight)];
        // Wide stretches first, under everything else: soot here, a drier and paler run there.
        for (float x = random.Int(0, 120); x < width - 120f; x += random.Int(130, 290))
        {
            float h = random.Int(60, (int)(floorTop - WallTop));
            marks.Add(new TunnelMark(TunnelMarkKind.Shade, new Rect2(x, MathF.Round(random.Range(WallTop, floorTop - h)), random.Int(90, 210), h), random.Int(1, 100000)));
        }

        for (float x = random.Int(0, 40); x < width - 100f; x += random.Int(26, 72))
        {
            TunnelMarkKind kind = kinds[random.Weighted(weights)].Kind;
            marks.Add(OnWall(random, access, kind, x, floorTop));
            // Water brings salts and moss with it.
            if (kind == TunnelMarkKind.Damp && random.Chance(0.6f))
            {
                marks.Add(OnWall(random, access, random.Chance(0.5f) ? TunnelMarkKind.Lime : TunnelMarkKind.Moss, x, floorTop));
            }
        }

        return marks;
    }

    /// <summary>Returns the marks of one band of floor, from <paramref name="top"/> to <paramref name="bottom"/>.</summary>
    public static List<TunnelMark> Floor(int seed, float width, float top, float bottom)
    {
        SeededRandom random = SeededRandom.From(seed, 9872, (int)top);
        List<TunnelMark> marks = [];
        if (bottom - top < 12f)
        {
            return marks;
        }

        for (float x = random.Int(0, 60); x < width - 80f; x += random.Int(38, 110))
        {
            int roll = random.Int(0, 10);
            TunnelMarkKind kind = roll < 3 ? TunnelMarkKind.Stain : roll < 5 ? TunnelMarkKind.Crack : roll < 7 ? TunnelMarkKind.Broken : TunnelMarkKind.Grit;
            float w = kind == TunnelMarkKind.Broken ? 23f : random.Int(18, 56);
            float h = MathF.Min(kind == TunnelMarkKind.Broken ? 11f : random.Int(6, 16), bottom - top);
            float y = MathF.Round(top + random.Range(0f, bottom - top - h));
            float left = x;
            if (kind == TunnelMarkKind.Broken)
            {
                // On the joints of the floor slabs.
                left = MathF.Floor(x / 24f) * 24f + 1f;
                y = MathF.Min(top + (MathF.Floor((y - top) / 12f) * 12f) + 1f, bottom - h);
            }

            marks.Add(new TunnelMark(kind, new Rect2(MathF.Max(0f, left), y, w, h), random.Int(1, 100000)));
        }

        return marks;
    }

    private static (TunnelMarkKind Kind, float Weight)[] WallKinds(AccessType access)
        => access switch
        {
            AccessType.Subway => [(TunnelMarkKind.Missing, 3f), (TunnelMarkKind.Patch, 1.4f), (TunnelMarkKind.Damp, 2.2f), (TunnelMarkKind.Crack, 1.6f), (TunnelMarkKind.Lime, 0.8f), (TunnelMarkKind.Rust, 0.8f)],
            AccessType.Sewer => [(TunnelMarkKind.Missing, 2f), (TunnelMarkKind.Patch, 2f), (TunnelMarkKind.Damp, 1.6f), (TunnelMarkKind.Moss, 2.2f), (TunnelMarkKind.Lime, 1.4f), (TunnelMarkKind.Crack, 1f), (TunnelMarkKind.Roots, 0.6f)],
            AccessType.Catacomb => [(TunnelMarkKind.Missing, 1.6f), (TunnelMarkKind.Crack, 2f), (TunnelMarkKind.Roots, 2f), (TunnelMarkKind.Damp, 1f), (TunnelMarkKind.Moss, 0.8f)],
            _ => [(TunnelMarkKind.Spall, 2.2f), (TunnelMarkKind.Patch, 1f), (TunnelMarkKind.Damp, 2f), (TunnelMarkKind.Rust, 2f), (TunnelMarkKind.Lime, 1.4f), (TunnelMarkKind.Crack, 2f), (TunnelMarkKind.Moss, 1f)],
        };

    private static TunnelMark OnWall(SeededRandom random, AccessType access, TunnelMarkKind kind, float x, float floorTop)
    {
        Vector2I cell = CellOf(access);
        float w;
        float h;
        float y;
        switch (kind)
        {
            case TunnelMarkKind.Missing:
            case TunnelMarkKind.Patch:
                w = cell.X * random.Int(kind == TunnelMarkKind.Patch ? 2 : 1, kind == TunnelMarkKind.Patch ? 7 : 5);
                h = cell.Y * random.Int(1, 4);
                // On the courses of the covering, which are counted from y 60, or 70 in the catacombs.
                float origin = access == AccessType.Catacomb ? 70f : 60f;
                int first = (int)MathF.Ceiling((WallTop - origin) / cell.Y);
                int last = (int)MathF.Floor((floorTop - 6f - h - origin) / cell.Y);
                y = origin + (cell.Y * random.Int(first, Math.Max(first, last) + 1));
                x = MathF.Floor(x / cell.X) * cell.X;
                break;
            case TunnelMarkKind.Damp:
                w = random.Int(10, 34);
                h = random.Int(50, (int)(floorTop - WallTop));
                y = floorTop - h;
                break;
            case TunnelMarkKind.Moss:
                w = random.Int(24, 70);
                h = random.Int(8, 24);
                y = floorTop - h;
                break;
            case TunnelMarkKind.Roots:
                w = random.Int(18, 40);
                h = random.Int(30, 62);
                y = WallTop;
                break;
            case TunnelMarkKind.Rust:
                w = random.Int(4, 10);
                h = random.Int(20, 56);
                y = random.Int((int)WallTop, (int)(floorTop - h));
                break;
            default:
                w = random.Int(14, 40);
                h = random.Int(12, 34);
                y = random.Int((int)WallTop + 6, (int)(floorTop - h - 4f));
                break;
        }

        return new TunnelMark(kind, new Rect2(MathF.Round(x), MathF.Round(y), MathF.Round(w), MathF.Round(h)), random.Int(1, 100000));
    }
}
