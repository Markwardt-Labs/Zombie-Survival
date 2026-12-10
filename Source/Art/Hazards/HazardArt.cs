namespace Markwardt.ZombieSurvival;

/// <summary>Paints what lies on the road for the street hazards: a leak of fuel and the scorch it leaves, the can it came from and sweeps of broken glass.</summary>
public static class HazardArt
{
    /// <summary>The width of a can picture; the ground is its bottom row.</summary>
    public static readonly int CanWidth = 24;

    /// <summary>The height of a can picture.</summary>
    public static readonly int CanHeight = 20;

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns the picture of a puddle, made once for each size and look.</summary>
    public static Texture2D Spill(float radius, int seed, bool burnt)
        => Cached($"s:{(int)radius}:{seed % 6}:{burnt}", () => PaintSpill((int)radius, seed % 6, burnt));

    /// <summary>Returns the picture of the can of a spill: lying where it tipped, or stood up empty once drained.</summary>
    public static Texture2D Can(bool upright, bool burnt)
        => Cached($"c:{upright}:{burnt}", () => PaintCan(upright, burnt));

    /// <summary>Returns the picture of a sweep of glass.</summary>
    public static Texture2D Glass(float halfWidth, int seed)
        => Cached($"g:{(int)halfWidth}:{seed % 8}", () => PaintGlass((int)halfWidth, seed % 8));

    /// <summary>Returns the canvas of a puddle, for tests and galleries.</summary>
    public static PixelCanvas PaintSpill(int radius, int seed, bool burnt)
    {
        int half = Math.Max(8, (int)MathF.Round(radius * StreetHazardRules.SpillSquash));
        PixelCanvas c = new((radius * 2) + 8, (half * 2) + 8);
        float cx = c.Width / 2f;
        float cy = c.Height / 2f;
        SeededRandom random = SeededRandom.From(seed, 71);
        float phaseA = random.Range(0f, MathF.Tau);
        float phaseB = random.Range(0f, MathF.Tau);
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float dx = (x + 0.5f - cx) / radius;
                float dy = (y + 0.5f - cy) / half;
                float angle = MathF.Atan2(dy, dx);
                float edge = 1f + (0.09f * MathF.Sin((angle * 3f) + phaseA)) + (0.06f * MathF.Sin((angle * 7f) + phaseB));
                float d = MathF.Sqrt((dx * dx) + (dy * dy)) / edge;
                if (d > 1f)
                {
                    continue;
                }

                if (burnt)
                {
                    float ash = FigureMath.Hash(seed, x, y);
                    Color soot = d > 0.82f ? new Color(0.09f, 0.07f, 0.06f, 0.55f) : new Color(0.05f, 0.04f, 0.04f, 0.88f);
                    c.Set(x, y, ash > 0.93f ? new Color(0.42f, 0.4f, 0.39f, 0.8f) : soot);
                    continue;
                }

                c.Set(x, y, d > 0.86f ? new Color(0.2f, 0.16f, 0.26f, 0.9f) : new Color(0.08f, 0.07f, 0.12f, 0.86f));

                // The film on top breaks into bands of color, which is what tells fuel from water.
                float band = (d * 4.2f) + (0.55f * MathF.Sin((angle * 2f) + phaseB));
                if (d is > 0.3f and < 0.82f && (x + y) % 2 == 0)
                {
                    Color sheen = ((int)band % 4) switch
                    {
                        0 => new Color(0.7f, 0.3f, 0.75f, 0.55f),
                        1 => new Color(0.2f, 0.62f, 0.78f, 0.55f),
                        2 => new Color(0.5f, 0.76f, 0.3f, 0.5f),
                        _ => new Color(0.85f, 0.68f, 0.25f, 0.5f),
                    };
                    if (MathF.Sin((angle * 3f) + (d * 5f) + phaseA) > -0.2f)
                    {
                        c.Set(x, y, sheen);
                    }
                }
            }
        }

        if (!burnt)
        {
            int gx = (int)(cx - (radius * 0.45f));
            int gy = (int)(cy - (half * 0.4f));
            c.Rect(gx, gy, Math.Max(5, radius / 5), 1, new Color(0.85f, 0.9f, 1f, 0.6f));
            c.Rect(gx + 3, gy + 2, Math.Max(3, radius / 8), 1, new Color(0.85f, 0.9f, 1f, 0.4f));
        }

        return c;
    }

    /// <summary>Returns the canvas of a fuel can, for tests and galleries.</summary>
    public static PixelCanvas PaintCan(bool upright, bool burnt)
    {
        PixelCanvas c = new(CanWidth, CanHeight);
        Color body = burnt ? new Color(0.2f, 0.12f, 0.1f) : new Color(0.78f, 0.14f, 0.1f);
        Color light = burnt ? new Color(0.34f, 0.24f, 0.2f) : new Color(0.96f, 0.4f, 0.28f);
        Color dark = burnt ? new Color(0.09f, 0.06f, 0.05f) : new Color(0.42f, 0.05f, 0.05f);
        Color ink = new(0.05f, 0.03f, 0.05f);
        int ground = CanHeight - 1;
        if (upright)
        {
            c.Rect(5, ground - 15, 14, 16, ink);
            c.Rect(6, ground - 14, 12, 14, body);
            c.Rect(6, ground - 14, 12, 2, light);
            c.Rect(16, ground - 12, 2, 12, dark);
            c.Line(8, ground - 11, 14, ground - 3, dark);
            c.Line(14, ground - 11, 8, ground - 3, dark);
            c.Rect(7, ground - 18, 6, 3, ink);
            c.Rect(8, ground - 17, 4, 2, dark);
            c.Rect(14, ground - 17, 4, 2, ink);
            return c;
        }

        // Lying on its side with the spout down toward the leak.
        c.Rect(3, ground - 10, 18, 11, ink);
        c.Rect(4, ground - 9, 16, 9, body);
        c.Rect(4, ground - 9, 16, 2, light);
        c.Rect(4, ground - 2, 16, 2, dark);
        c.Line(7, ground - 7, 17, ground - 2, dark);
        c.Line(17, ground - 7, 7, ground - 2, dark);
        c.Rect(7, ground - 13, 9, 3, ink);
        c.Rect(9, ground - 12, 5, 1, body);
        c.Rect(0, ground - 5, 4, 5, ink);
        c.Rect(1, ground - 4, 3, 3, dark);
        if (!burnt)
        {
            c.Rect(0, ground - 1, 2, 2, new Color(0.35f, 0.25f, 0.5f, 0.9f));
        }

        return c;
    }

    /// <summary>Returns the canvas of a sweep of glass, for tests and galleries.</summary>
    public static PixelCanvas PaintGlass(int halfWidth, int seed)
    {
        int half = (int)StreetHazardRules.GlassHalfDepth;
        PixelCanvas c = new((halfWidth * 2) + 8, (half * 2) + 10);
        int cx = c.Width / 2;
        int cy = (c.Height / 2) + 1;
        SeededRandom random = SeededRandom.From(seed, 72);

        // A fine grit of crumbs shows the whole of the ground that crunches.
        for (int i = 0; i < halfWidth * 4; i++)
        {
            float a = random.Range(0f, MathF.Tau);
            float d = MathF.Sqrt(random.Float());
            int x = cx + (int)(MathF.Cos(a) * d * halfWidth);
            int y = cy + (int)(MathF.Sin(a) * d * half);
            c.Set(x, y, random.Chance(0.5f) ? new Color(0.7f, 0.86f, 0.92f, 0.85f) : new Color(0.38f, 0.52f, 0.6f, 0.85f));
        }

        // The bent corner of the frame it all came out of.
        int fx = cx - (halfWidth / 2) - random.Int(0, 6);
        c.Line(fx, cy + 3, fx + (halfWidth / 2), cy - 4, new Color(0.14f, 0.13f, 0.16f), 2);
        c.Line(fx, cy + 3, fx + (halfWidth / 3), cy + 6, new Color(0.14f, 0.13f, 0.16f), 2);
        c.Line(fx, cy + 2, fx + (halfWidth / 2), cy - 5, new Color(0.46f, 0.44f, 0.48f));

        int shards = 6 + (halfWidth / 4);
        for (int i = 0; i < shards; i++)
        {
            int x = cx + random.Int(-halfWidth + 3, halfWidth - 3);
            int y = cy + random.Int(-half + 2, half - 1);
            int w = random.Int(3, 7);
            int h = random.Int(2, 6);
            Vector2I[] shape = [new(x, y + 1), new(x + w, y - (h / 2)), new(x + (w / 2) + 1, y + (h / 2) + 1)];
            Vector2I[] shade = [.. shape.Select(p => p + new Vector2I(1, 1))];
            c.Polygon(shade, new Color(0.03f, 0.05f, 0.08f, 0.6f));
            c.Polygon(shape, random.Chance(0.5f) ? new Color(0.62f, 0.82f, 0.9f, 0.92f) : new Color(0.44f, 0.64f, 0.74f, 0.92f));
            c.Line(shape[0].X, shape[0].Y, shape[1].X, shape[1].Y, new Color(0.93f, 0.99f, 1f));
        }

        return c;
    }

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            textures[key] = texture = ImageTexture.CreateFromImage(paint().Image);
        }

        return texture;
    }
}
