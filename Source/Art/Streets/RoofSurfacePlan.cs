namespace Markwardt.ZombieSurvival;

/// <summary>What one mark of wear on a roof or its parapet is.</summary>
public enum RoofMarkKind
{
    /// <summary>A length of felt or a slab a shade lighter or darker than the rest.</summary>
    Shade,

    /// <summary>A lap seam of roofing felt running along the roof, with its nails.</summary>
    Seam,

    /// <summary>The end of a length of felt, from one seam to the next.</summary>
    EndLap,

    /// <summary>A joint between concrete slabs, running either way.</summary>
    Joint,

    /// <summary>A soft ring left by standing water or spilled tar.</summary>
    Stain,

    /// <summary>A branching crack.</summary>
    Crack,

    /// <summary>A newer square of covering over a leak.</summary>
    Repair,

    /// <summary>Gravel blown thin to the tar under it.</summary>
    Thin,

    /// <summary>A heap of gravel the wind has pushed together.</summary>
    Heap,

    /// <summary>A walkway slab laid on the gravel.</summary>
    Paver,

    /// <summary>Moss and grit grown along a line.</summary>
    Moss,

    /// <summary>A joint between two coping stones.</summary>
    CopingJoint,

    /// <summary>A chunk knocked out of the coping.</summary>
    CopingBreak,

    /// <summary>A length of parapet laid again in other bricks.</summary>
    Relaid,

    /// <summary>Rain grime run down the parapet.</summary>
    Streak,

    /// <summary>A drain hole through the foot of the parapet.</summary>
    Scupper,
}

/// <summary>One mark on a roof.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Rect">Where it lies, in whole pixels.</param>
/// <param name="Tone">How strong it is, negative for darker and positive for lighter.</param>
/// <param name="Seed">Picks its ragged shape.</param>
public readonly record struct RoofMark(RoofMarkKind Kind, Rect2 Rect, float Tone, int Seed);

/// <summary>
/// Plans the wear of a whole roof from the seed of its zone: where the seams or slab joints run, where it was patched or has cracked and stained, and what has happened to its parapets.
/// The surface picture under it is grain alone, so nothing on a roof comes round twice. It is only looks and every peer plans the same.
/// </summary>
public static class RoofSurfacePlan
{
    /// <summary>The height of a parapet strip: the coping and the wall face under it.</summary>
    public static readonly float ParapetHeight = 32f;

    /// <summary>The height of the coping on top of a parapet.</summary>
    public static readonly float CopingHeight = 5f;

    private static readonly Color[] tints = [new(1f, 1f, 1f), new(1.07f, 0.99f, 0.91f), new(0.93f, 0.98f, 1.07f), new(0.9f, 0.9f, 0.9f), new(1.07f, 1.07f, 1.05f)];

    /// <summary>Returns the shade the whole surface of a roof has weathered to.</summary>
    public static Color Tint(int seed)
        => tints[SeededRandom.From(seed, 9835).Int(0, tints.Length)];

    /// <summary>Returns the part of a roof its surface covers: between the side parapets, from the foot of the back one to the front one.</summary>
    public static Rect2 SurfaceOf(float width, float height)
    {
        float top = RoofLayout.Top + 2f;
        return new Rect2(RoofLayout.SideMargin, top, width - (RoofLayout.SideMargin * 2f), height - ParapetHeight - top);
    }

    /// <summary>Returns the marks on the surface of a roof of a style (see <see cref="RoofArt.SurfaceStyles"/>), in the order they are painted.</summary>
    public static List<RoofMark> Surface(int seed, int style, float width, float height)
    {
        SeededRandom random = SeededRandom.From(seed, 9830);
        Rect2 area = SurfaceOf(width, height);
        List<RoofMark> marks = [];
        if (area.Size.X < 32f || area.Size.Y < 32f)
        {
            return marks;
        }

        switch (style)
        {
            case 0:
                Felt(marks, random, area);
                break;
            case 1:
                Gravel(marks, random, area);
                break;
            default:
                Slabs(marks, random, area);
                break;
        }

        float cells = area.Size.X * area.Size.Y / 10000f;
        Scatter(marks, random, area, RoofMarkKind.Stain, (int)(cells * 0.9f), new Vector2(18f, 6f), new Vector2(66f, 22f), -0.2f, -0.08f);
        Scatter(marks, random, area, RoofMarkKind.Crack, (int)(cells * (style == 2 ? 0.8f : 0.3f)), new Vector2(18f, 10f), new Vector2(54f, 28f), -0.5f, -0.3f);
        // Half the repairs are darker than the roof and half paler, never so faint that only their edge shows.
        bool pale = random.Chance(0.5f);
        Scatter(marks, random, area, RoofMarkKind.Repair, (int)(cells * 0.25f) + 1, new Vector2(16f, 10f), new Vector2(44f, 24f), pale ? 0.08f : -0.22f, pale ? 0.14f : -0.13f);
        // Moss takes the damp foot of the back parapet.
        for (float x = area.Position.X + random.Int(0, 60); x < area.End.X - 24f; x += random.Int(70, 220))
        {
            marks.Add(new RoofMark(RoofMarkKind.Moss, Within(area, x, area.Position.Y, random.Int(14, 46), random.Int(3, 7)), 0f, random.Int(1, 100000)));
        }

        return marks;
    }

    /// <summary>Returns the marks on a parapet strip whose coping starts at a height; the two parapets of a roof take their own salt.</summary>
    public static List<RoofMark> Parapet(int seed, int salt, float width, float top)
    {
        SeededRandom random = SeededRandom.From(seed, 9840 + salt);
        Rect2 area = new(0f, top, width, ParapetHeight);
        List<RoofMark> marks = [];
        for (float x = random.Int(8, 40); x < width - 2f; x += random.Int(26, 58))
        {
            marks.Add(new RoofMark(RoofMarkKind.CopingJoint, Within(area, x, top, 1, (int)CopingHeight), 0f, 0));
        }

        // The wall face under the coping, one thing to a stretch.
        for (float x = random.Int(0, 60); x < width - 40f; x += random.Int(54, 150))
        {
            int roll = random.Int(0, 10);
            float tone = random.Chance(0.5f) ? random.Range(0.1f, 0.2f) : random.Range(-0.24f, -0.14f);
            int mark = random.Int(1, 100000);
            if (roll < 3)
            {
                marks.Add(new RoofMark(RoofMarkKind.Relaid, Within(area, x, top + 10 + (random.Int(0, 3) * 4), random.Int(2, 6) * 8, random.Int(1, 3) * 4), tone, mark));
            }
            else if (roll < 7)
            {
                marks.Add(new RoofMark(RoofMarkKind.Streak, Within(area, x, top + 8, random.Int(8, 26), random.Int(10, 22)), -0.2f, mark));
            }
            else if (roll < 8)
            {
                marks.Add(new RoofMark(RoofMarkKind.Scupper, Within(area, x, top + 20, 9, 11), 0f, mark));
            }
            else
            {
                marks.Add(new RoofMark(RoofMarkKind.CopingBreak, Within(area, x, top, random.Int(6, 15), (int)CopingHeight), 0f, mark));
            }

            if (random.Chance(0.3f))
            {
                marks.Add(new RoofMark(RoofMarkKind.Moss, Within(area, x + random.Int(10, 30), top + 3, random.Int(8, 22), 4), 0f, mark + 1));
            }
        }

        return marks;
    }

    // Lengths of felt run along the roof, each lapping over the one behind it.
    private static void Felt(List<RoofMark> marks, SeededRandom random, Rect2 area)
    {
        float y = area.Position.Y;
        while (y < area.End.Y)
        {
            float strip = MathF.Min(random.Int(30, 44), area.End.Y - y);
            float x = area.Position.X;
            while (x < area.End.X)
            {
                float length = MathF.Min(random.Int(80, 230), area.End.X - x);
                marks.Add(new RoofMark(RoofMarkKind.Shade, new Rect2(x, y, length, strip), random.Range(-0.07f, 0.06f), 0));
                x += length;
                if (x < area.End.X - 2f)
                {
                    marks.Add(new RoofMark(RoofMarkKind.EndLap, new Rect2(x, y, 2f, strip), 0f, 0));
                }
            }

            y += strip;
            if (y < area.End.Y - 2f)
            {
                marks.Add(new RoofMark(RoofMarkKind.Seam, new Rect2(area.Position.X, y, area.Size.X, 2f), 0f, random.Int(1, 100000)));
            }
        }
    }

    private static void Gravel(List<RoofMark> marks, SeededRandom random, Rect2 area)
    {
        float cells = area.Size.X * area.Size.Y / 10000f;
        Scatter(marks, random, area, RoofMarkKind.Thin, (int)(cells * 0.55f) + 1, new Vector2(34f, 12f), new Vector2(110f, 40f), -0.34f, -0.22f);
        Scatter(marks, random, area, RoofMarkKind.Heap, (int)(cells * 0.6f), new Vector2(14f, 5f), new Vector2(40f, 12f), 0.1f, 0.2f);
        // A line of walkway slabs someone laid across to spare the covering.
        if (area.Size.X < 140f || area.Size.Y < 60f)
        {
            return;
        }

        float y = MathF.Round(area.Position.Y + random.Range(area.Size.Y * 0.2f, area.Size.Y * 0.7f));
        float x = area.Position.X + random.Int(6, 80);
        float end = MathF.Min(area.End.X - 24f, x + random.Int(140, 340));
        for (; x < end; x += random.Int(23, 28))
        {
            marks.Add(new RoofMark(RoofMarkKind.Paver, Within(area, x, y + random.Int(-2, 3), 20, 13), random.Range(-0.05f, 0.08f), random.Int(1, 100000)));
        }
    }

    // Poured slabs of uneven size, their joints staggered from row to row.
    private static void Slabs(List<RoofMark> marks, SeededRandom random, Rect2 area)
    {
        float y = area.Position.Y;
        while (y < area.End.Y)
        {
            float row = MathF.Min(random.Int(38, 62), area.End.Y - y);
            float x = area.Position.X;
            while (x < area.End.X)
            {
                float slab = MathF.Min(random.Int(66, 156), area.End.X - x);
                marks.Add(new RoofMark(RoofMarkKind.Shade, new Rect2(x, y, slab, row), random.Range(-0.08f, 0.07f), 0));
                x += slab;
                if (x < area.End.X - 2f)
                {
                    marks.Add(new RoofMark(RoofMarkKind.Joint, new Rect2(x, y, 2f, row), 0f, random.Int(1, 100000)));
                }
            }

            y += row;
            if (y < area.End.Y - 2f)
            {
                marks.Add(new RoofMark(RoofMarkKind.Joint, new Rect2(area.Position.X, y, area.Size.X, 2f), 0f, random.Int(1, 100000)));
            }
        }
    }

    private static void Scatter(List<RoofMark> marks, SeededRandom random, Rect2 area, RoofMarkKind kind, int count, Vector2 smallest, Vector2 largest, float low, float high)
    {
        if (count <= 0)
        {
            return;
        }

        // One to a stretch of the roof, so they do not bunch up at one end.
        float stretch = area.Size.X / count;
        for (int i = 0; i < count; i++)
        {
            float w = random.Int((int)smallest.X, (int)largest.X);
            float h = random.Int((int)smallest.Y, (int)largest.Y);
            float x = area.Position.X + (i * stretch) + random.Range(0f, stretch);
            float y = area.Position.Y + random.Range(0f, MathF.Max(1f, area.Size.Y - h));
            marks.Add(new RoofMark(kind, Within(area, x, y, w, h), random.Range(low, high), random.Int(1, 100000)));
        }
    }

    private static Rect2 Within(Rect2 area, float x, float y, float w, float h)
    {
        w = MathF.Min(w, area.Size.X);
        h = MathF.Min(h, area.Size.Y);
        return new Rect2(MathF.Round(Math.Clamp(x, area.Position.X, area.End.X - w)), MathF.Round(Math.Clamp(y, area.Position.Y, area.End.Y - h)), w, h);
    }
}
