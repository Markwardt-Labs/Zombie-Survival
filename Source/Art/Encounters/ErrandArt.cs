namespace Markwardt.ZombieSurvival;

/// <summary>Paints what an errand finds in the street and what it leaves there, foot at the bottom middle.</summary>
public static class ErrandArt
{
    private static readonly Color ink = new(0.09f, 0.07f, 0.08f);

    private static readonly Color wood = new(0.5f, 0.34f, 0.2f);

    private static readonly Color darkWood = new(0.32f, 0.21f, 0.13f);

    private static readonly Color earth = new(0.34f, 0.24f, 0.16f);

    private static readonly Color stone = new(0.55f, 0.54f, 0.52f);

    private static readonly Color iron = new(0.22f, 0.3f, 0.3f);

    private static readonly Color rust = new(0.55f, 0.3f, 0.16f);

    private static readonly Color sheet = new(0.72f, 0.7f, 0.62f);

    private static readonly Color paper = new(0.93f, 0.89f, 0.74f);

    private static readonly Color red = new(0.8f, 0.22f, 0.2f);

    private static readonly Color flame = new(1f, 0.74f, 0.3f);

    private static readonly Color water = new(0.4f, 0.66f, 0.9f);

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns where the lantern of a finished post shines from, measured from its foot.</summary>
    public static readonly Vector2 LanternGlow = new(7f, -37f);

    /// <summary>Returns the picture of a waiting spot or a finished work.</summary>
    /// <param name="kind">The errand.</param>
    /// <param name="done">Whether the work is finished.</param>
    /// <param name="subject">Who it is about, which varies the picture.</param>
    /// <param name="dry">Whether a mended pump has been drawn.</param>
    public static Texture2D Texture(RequestKind kind, bool done, string subject, bool dry = false)
    {
        int look = subject.Sum(c => c) % 4;
        string key = $"{(int)kind}:{done}:{look}:{dry}";
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(kind, done, look, dry).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints the picture of a waiting spot or a finished work in one of four looks.</summary>
    public static PixelCanvas Paint(RequestKind kind, bool done, int look, bool dry = false)
    {
        PixelCanvas picture = kind switch
        {
            RequestKind.Burial => done ? Grave(look) : Fallen(look),
            RequestKind.Notices => Post(done, look),
            RequestKind.Lantern => LanternPost(done),
            _ => done ? Pump(dry) : BrokenPump(),
        };
        picture.Outline(ink);
        return picture;
    }

    private static Color Coat(int look)
        => look switch
        {
            0 => new Color(0.3f, 0.38f, 0.55f),
            1 => new Color(0.55f, 0.3f, 0.28f),
            2 => new Color(0.36f, 0.46f, 0.3f),
            _ => new Color(0.5f, 0.42f, 0.55f),
        };

    private static PixelCanvas Fallen(int look)
    {
        PixelCanvas c = new(48, 30);
        Color coat = Coat(look);
        // Shoes, legs, a sheet drawn over the rest and a hand slipped out from under it.
        c.Rect(2, 23, 5, 5, darkWood);
        c.Rect(6, 24, 9, 4, new Color(0.24f, 0.24f, 0.3f));
        c.Polygon([new(13, 28), new(15, 20), new(21, 17), new(29, 20), new(35, 18), new(40, 22), new(41, 28)], sheet);
        c.Line(18, 20, 20, 27, sheet.Darkened(0.2f));
        c.Line(30, 21, 29, 27, sheet.Darkened(0.2f));
        c.Rect(23, 19, 4, 1, sheet.Lightened(0.2f));
        c.Rect(26, 27, 7, 2, coat);
        c.Rect(32, 27, 3, 2, new Color(0.8f, 0.64f, 0.52f));
        // The spade stands ready beside them.
        c.Line(44, 4, 44, 22, wood, 2);
        c.Rect(42, 3, 6, 2, darkWood);
        c.Polygon([new(42, 21), new(47, 21), new(47, 27), new(45, 29), new(42, 26)], stone);
        return c;
    }

    private static PixelCanvas Grave(int look)
    {
        PixelCanvas c = new(40, 36);
        // The mound lies before the cross, ringed with stones.
        c.Ellipse(3, 25, 34, 10, earth);
        c.Ellipse(8, 25, 22, 5, earth.Lightened(0.12f));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(3 + (i * 6), 31 + (i is 0 or 5 ? -2 : 1), 4, 3, i % 2 == 0 ? stone : stone.Darkened(0.2f));
        }

        c.Rect(18, 4, 4, 25, wood);
        c.Rect(18, 4, 1, 25, wood.Lightened(0.25f));
        c.Rect(12, 9, 16, 4, wood);
        c.Rect(12, 9, 16, 1, wood.Lightened(0.25f));
        c.Rect(15, 10, 10, 1, paper);
        c.Rect(19, 11, 2, 2, darkWood);
        // Their scarf is tied under the arm.
        Color coat = Coat(look).Lightened(0.15f);
        c.Rect(17, 13, 6, 3, coat);
        c.Line(22, 15, 25, 20, coat, 2);
        // A few wild flowers.
        c.Line(8, 28, 8, 24, new Color(0.34f, 0.55f, 0.28f));
        c.Line(11, 29, 12, 25, new Color(0.34f, 0.55f, 0.28f));
        c.Rect(7, 22, 3, 3, new Color(0.95f, 0.85f, 0.4f));
        c.Rect(11, 23, 3, 3, red.Lightened(0.2f));
        c.Rect(30, 25, 3, 5, paper);
        c.Rect(31, 22, 1, 3, flame);
        return c;
    }

    private static PixelCanvas Post(bool done, int look)
    {
        PixelCanvas c = new(28, 44);
        c.Rect(12, 24, 4, 19, wood);
        c.Rect(12, 24, 1, 19, wood.Lightened(0.2f));
        c.Rect(3, 4, 22, 24, darkWood);
        c.Rect(5, 6, 18, 20, new Color(0.62f, 0.47f, 0.3f));
        c.Rect(2, 2, 24, 3, wood);
        c.Rect(9, 41, 10, 2, earth);
        if (!done)
        {
            // Torn corners of old papers under bare nails.
            c.Polygon([new(6, 8), new(11, 8), new(6, 13)], paper.Darkened(0.25f));
            c.Polygon([new(21, 20), new(21, 25), new(15, 25)], paper.Darkened(0.35f));
            c.Set(14, 9, stone);
            c.Set(18, 14, stone);
            return c;
        }

        c.Rect(6, 7, 16, 19, paper);
        c.Rect(8, 9, 12, 1, ink);
        Color hair = look switch
        {
            0 => darkWood,
            1 => new Color(0.75f, 0.6f, 0.25f),
            2 => rust,
            _ => stone,
        };
        c.Ellipse(10, 11, 8, 8, new Color(0.84f, 0.66f, 0.52f));
        c.Rect(10, 11, 8, 2, hair);
        c.Rect(10, 13, 1, look % 2 == 0 ? 5 : 2, hair);
        c.Rect(17, 13, 1, look % 2 == 0 ? 5 : 2, hair);
        c.Set(12, 14, ink);
        c.Set(15, 14, ink);
        c.Rect(13, 17, 2, 1, red);
        c.Rect(8, 21, 12, 1, ink);
        c.Rect(9, 23, 9, 1, ink);
        c.Rect(13, 6, 2, 2, red);
        return c;
    }

    private static PixelCanvas LanternPost(bool done)
    {
        PixelCanvas c = new(28, 52);
        c.Rect(9, 4, 4, 46, wood);
        c.Rect(9, 4, 1, 46, wood.Lightened(0.2f));
        c.Rect(8, 2, 6, 3, darkWood);
        c.Rect(12, 7, 12, 3, darkWood);
        c.Line(12, 15, 19, 9, darkWood, 2);
        c.Rect(6, 49, 10, 2, stone);
        if (!done)
        {
            // An empty hook, and the old lamp broken at the foot.
            c.Rect(21, 10, 1, 4, stone);
            c.Rect(19, 14, 3, 1, stone);
            c.Rect(18, 45, 8, 5, iron);
            c.Rect(19, 46, 3, 3, new Color(0.62f, 0.72f, 0.74f));
            c.Set(23, 49, new Color(0.8f, 0.9f, 0.92f));
            c.Set(16, 50, new Color(0.8f, 0.9f, 0.92f));
            return c;
        }

        c.Rect(21, 10, 1, 3, stone);
        c.Rect(17, 13, 9, 2, iron.Lightened(0.15f));
        c.Rect(18, 15, 7, 8, flame);
        c.Rect(20, 17, 3, 5, new Color(1f, 0.95f, 0.72f));
        c.Rect(18, 15, 1, 8, iron);
        c.Rect(24, 15, 1, 8, iron);
        c.Rect(17, 23, 9, 2, iron.Lightened(0.15f));
        c.Rect(8, 18, 6, 3, red);
        c.Line(8, 20, 5, 27, red, 2);
        return c;
    }

    private static PixelCanvas BrokenPump()
    {
        PixelCanvas c = new(46, 36);
        c.Ellipse(8, 28, 26, 8, stone.Darkened(0.25f));
        c.Polygon([new(15, 31), new(18, 12), new(25, 13), new(23, 32)], iron.Darkened(0.15f));
        c.Rect(18, 10, 8, 3, rust);
        c.Rect(19, 20, 3, 4, rust);
        c.Rect(16, 28, 4, 2, rust);
        // The handle and the spout lie where they dropped.
        c.Line(28, 33, 43, 29, iron, 2);
        c.Rect(42, 27, 3, 4, rust);
        c.Rect(3, 29, 8, 3, iron);
        c.Rect(3, 29, 2, 3, ink);
        c.Line(25, 16, 29, 21, rust, 2);
        return c;
    }

    private static PixelCanvas Pump(bool dry)
    {
        PixelCanvas c = new(40, 46);
        c.Ellipse(6, 38, 30, 8, stone.Darkened(0.15f));
        c.Rect(18, 12, 8, 30, iron);
        c.Rect(18, 12, 2, 30, iron.Lightened(0.25f));
        c.Rect(17, 9, 10, 4, iron.Lightened(0.1f));
        c.Rect(20, 5, 4, 4, iron);
        c.Rect(16, 36, 12, 3, iron.Darkened(0.2f));
        // The handle reaches back, the spout forward over the bucket.
        c.Line(25, 11, 37, 17, iron.Lightened(0.15f), 3);
        c.Rect(35, 16, 4, 6, darkWood);
        c.Rect(9, 18, 9, 4, iron);
        c.Rect(9, 21, 3, 3, iron);
        c.Polygon([new(4, 31), new(15, 31), new(13, 42), new(6, 42)], stone);
        c.Rect(4, 30, 12, 2, stone.Lightened(0.2f));
        c.Rect(5, 35, 10, 1, stone.Darkened(0.35f));
        if (dry)
        {
            c.Rect(6, 31, 8, 1, ink);
        }
        else
        {
            c.Rect(5, 30, 10, 2, water);
            c.Set(7, 30, water.Lightened(0.5f));
            c.Rect(10, 25, 1, 4, water);
            c.Ellipse(1, 41, 8, 3, water.Darkened(0.2f));
        }

        return c;
    }
}
