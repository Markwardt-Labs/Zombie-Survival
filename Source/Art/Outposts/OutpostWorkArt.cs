namespace Markwardt.ZombieSurvival;

/// <summary>Paints what is built at an outpost: the stacked timber of a site not built on, and the cistern, bench, watch fire and cot with what they hold.</summary>
public static class OutpostWorkArt
{
    /// <summary>The width of a picture.</summary>
    public static readonly int Width = 40;

    /// <summary>The height of a picture; the ground is its bottom row.</summary>
    public static readonly int Height = 46;

    /// <summary>The column of a picture that stands on the foot of the work.</summary>
    public static readonly int Middle = 20;

    private static readonly Color water = StreetPalette.Hex(0x6ab4e0);

    private static readonly Color waterDeep = StreetPalette.Hex(0x3a78b0);

    private static readonly Dictionary<(int Kind, int Level, bool Mine), Texture2D> textures = [];

    /// <summary>Returns the picture of a site or a work, made once for each look.</summary>
    /// <param name="kind">What stands there, or null for a site not built on.</param>
    /// <param name="level">The bottles by a cistern, the finds on a bench or the planks by a fire.</param>
    /// <param name="mine">Whether the local player has made the cot their own.</param>
    public static Texture2D Get(OutpostWorkKind? kind, int level, bool mine = false)
    {
        (int, int, bool) key = (kind is { } k ? (int)k : -1, level, mine);
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(kind, level, mine).ToTexture();
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the canvas of a site or a work, for tests and galleries.</summary>
    public static PixelCanvas Paint(OutpostWorkKind? kind, int level, bool mine = false)
    {
        PixelCanvas c = new(Width, Height);
        int ground = Height - 2;
        switch (kind)
        {
            case OutpostWorkKind.Cistern:
                Cistern(c, ground, Math.Clamp(level, 0, OutpostWorkRules.CisternHolds));
                break;
            case OutpostWorkKind.Bench:
                Bench(c, ground, Math.Clamp(level, 0, OutpostWorkRules.BenchHolds));
                break;
            case OutpostWorkKind.WatchFire:
                WatchFire(c, ground, Math.Clamp(level, 0, 3));
                break;
            case OutpostWorkKind.Cot:
                Cot(c, ground, mine);
                break;
            default:
                Site(c, ground);
                break;
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }

    // A stack of timber, a bucket of nails and a stake with a chalked slate: somewhere something is meant to go.
    private static void Site(PixelCanvas c, int ground)
    {
        StreetRamp wood = StreetPalette.Wood;
        for (int i = 0; i < 3; i++)
        {
            int y = ground - 3 - (i * 4);
            c.Rect(5 + i, y, 20 - (i * 2), 3, wood.Mid);
            c.Rect(5 + i, y, 20 - (i * 2), 1, wood.Light);
            c.Rect(5 + i, y, 2, 3, wood.Deep);
        }

        c.Rect(29, ground - 20, 2, 21, wood.Dark);
        c.Rect(24, ground - 29, 12, 10, StreetPalette.Hex(0x2c3430));
        c.Frame(23, ground - 30, 14, 12, wood.Light);
        Color chalk = StreetPalette.Hex(0xd8dccc);
        c.Line(26, ground - 22, 26, ground - 25, chalk);
        c.Line(26, ground - 26, 29, ground - 28, chalk);
        c.Line(29, ground - 28, 33, ground - 25, chalk);
        c.Line(33, ground - 25, 33, ground - 22, chalk);
        c.Line(26, ground - 22, 33, ground - 22, chalk);
        c.Rect(15, ground - 15, 6, 4, StreetPalette.Iron.Mid);
        c.Rect(15, ground - 16, 6, 1, StreetPalette.Steel.Light);
    }

    private static void Cistern(PixelCanvas c, int ground, int level)
    {
        StreetRamp wood = StreetPalette.WoodDark;
        StreetRamp barrel = StreetPalette.Wood;
        StreetRamp iron = StreetPalette.Iron;

        // The tarp stretched between two poles runs down into the barrel.
        c.Rect(4, ground - 40, 2, 41, wood.Mid);
        c.Rect(32, ground - 36, 2, 37, wood.Mid);
        StreetRamp tarp = StreetRamp.Hex(0x3e6a78);
        c.Polygon([new Vector2I(3, ground - 41), new Vector2I(35, ground - 37), new Vector2I(22, ground - 28), new Vector2I(15, ground - 28)], tarp.Mid);
        c.Line(3, ground - 41, 35, ground - 37, tarp.Light);
        c.Line(15, ground - 28, 3, ground - 40, tarp.Dark);
        c.Rect(17, ground - 28, 3, 4, iron.Light);

        // The barrel on two blocks, with a slot cut in it that shows how high the water stands.
        c.Rect(10, ground - 3, 5, 4, iron.Dark);
        c.Rect(23, ground - 3, 5, 4, iron.Dark);
        c.Rect(10, ground - 23, 18, 20, barrel.Mid);
        c.Rect(10, ground - 23, 4, 20, barrel.Light);
        c.Rect(24, ground - 23, 4, 20, barrel.Dark);
        c.Rect(9, ground - 20, 20, 2, iron.Mid);
        c.Rect(9, ground - 8, 20, 2, iron.Mid);
        c.Ellipse(10, ground - 26, 18, 6, barrel.Dark);
        c.Ellipse(12, ground - 25, 14, 4, level > 0 ? waterDeep : barrel.Deep);
        c.Rect(16, ground - 17, 6, 9, StreetPalette.Soot);
        int high = level == 0 ? 0 : 1 + (level * 7 / OutpostWorkRules.CisternHolds);
        c.Rect(17, ground - 8 - high, 4, high, water);
        if (high > 0)
        {
            c.Rect(17, ground - 8 - high, 4, 1, StreetPalette.Hex(0xcfeaff));
        }

        // A filled bottle stands out for each one ready to take.
        for (int i = 0; i < level; i++)
        {
            int x = i < 3 ? 4 + (i * 3) : 27 + ((i - 3) * 3);
            c.Rect(x, ground - 6, 2, 7, water);
            c.Rect(x, ground - 6, 1, 7, StreetPalette.Hex(0xcfeaff));
            c.Rect(x, ground - 8, 2, 2, StreetPalette.Hex(0x303240));
        }
    }

    private static void Bench(PixelCanvas c, int ground, int level)
    {
        StreetRamp wood = StreetPalette.Wood;
        StreetRamp iron = StreetPalette.Iron;
        StreetRamp rust = StreetPalette.Rust;

        // A tool board behind with a saw and a hammer on it.
        c.Rect(7, ground - 33, 26, 14, StreetPalette.WoodDark.Mid);
        c.Rect(7, ground - 33, 26, 1, StreetPalette.WoodDark.Light);
        c.Line(10, ground - 23, 17, ground - 30, StreetPalette.Steel.Light, 2);
        c.Rect(9, ground - 23, 3, 3, rust.Mid);
        c.Rect(25, ground - 30, 2, 9, wood.Light);
        c.Rect(22, ground - 31, 8, 3, iron.Light);
        c.Rect(8, ground - 19, 1, 4, iron.Dark);
        c.Rect(31, ground - 19, 1, 4, iron.Dark);

        c.Rect(4, ground - 15, 32, 3, wood.Light);
        c.Rect(4, ground - 12, 32, 2, wood.Dark);
        c.Rect(6, ground - 10, 3, 11, wood.Deep);
        c.Rect(31, ground - 10, 3, 11, wood.Deep);
        c.Rect(7, ground - 4, 26, 2, wood.Dark);

        // The finds heap up one by one: sheet, board, tin of nails, cloth, coil, pipe, gear and crate.
        if (level > 0)
        {
            c.Rect(6, ground - 19, 8, 4, rust.Mid);
            c.Rect(6, ground - 19, 8, 1, rust.Glint);
        }

        if (level > 1)
        {
            c.Rect(15, ground - 18, 12, 3, wood.Mid);
            c.Rect(15, ground - 18, 12, 1, wood.Glint);
        }

        if (level > 2)
        {
            c.Rect(28, ground - 21, 6, 6, iron.Light);
            c.Rect(28, ground - 21, 6, 1, StreetPalette.Steel.Glint);
        }

        if (level > 3)
        {
            c.Rect(8, ground - 23, 6, 4, StreetPalette.Cloth.Light);
        }

        if (level > 4)
        {
            c.Ellipse(16, ground - 24, 8, 6, StreetPalette.Hex(0xb8743a));
            c.Ellipse(18, ground - 23, 4, 3, wood.Dark);
        }

        if (level > 5)
        {
            c.Line(9, ground - 6, 22, ground - 9, StreetPalette.Steel.Mid, 3);
        }

        if (level > 6)
        {
            c.Ellipse(25, ground - 27, 7, 7, iron.Mid);
            c.Rect(27, ground - 25, 3, 3, iron.Deep);
        }

        if (level > 7)
        {
            c.Rect(12, ground - 2, 14, 3, rust.Dark);
            c.Rect(14, ground - 5, 9, 3, StreetPalette.Steel.Dark);
        }
    }

    // An iron basket on legs with split planks stacked beside it. The flame itself is a light of its own.
    private static void WatchFire(PixelCanvas c, int ground, int planks)
    {
        StreetRamp iron = StreetPalette.IronDark;
        StreetRamp wood = StreetPalette.Wood;
        c.Line(16, ground - 12, 11, ground, iron.Light, 2);
        c.Line(23, ground - 12, 28, ground, iron.Light, 2);
        c.Line(19, ground - 12, 19, ground, iron.Mid, 2);
        c.Rect(13, ground - 13, 14, 2, iron.Light);
        c.Rect(13, ground - 19, 14, 6, StreetPalette.Soot);
        for (int x = 13; x <= 25; x += 4)
        {
            c.Rect(x, ground - 20, 2, 8, iron.Light);
        }

        c.Rect(12, ground - 21, 16, 2, StreetPalette.Steel.Mid);
        if (planks == 0)
        {
            c.Rect(16, ground - 22, 8, 1, StreetPalette.Concrete.Dark);
        }
        else
        {
            c.Line(15, ground - 20, 24, ground - 23, wood.Dark, 2);
        }

        for (int i = 0; i < planks; i++)
        {
            int y = ground - 2 - (i * 3);
            c.Rect(29, y, 9, 3, wood.Mid);
            c.Rect(29, y, 9, 1, wood.Light);
            c.Rect(29, y, 2, 3, wood.Deep);
        }
    }

    private static void Cot(PixelCanvas c, int ground, bool mine)
    {
        StreetRamp wood = StreetPalette.WoodDark;
        StreetRamp canvas = StreetRamp.Hex(0x6e6a48);
        c.Rect(4, ground - 36, 2, 37, wood.Light);
        c.Rect(34, ground - 29, 2, 30, wood.Light);
        c.Polygon([new Vector2I(2, ground - 39), new Vector2I(38, ground - 31), new Vector2I(38, ground - 27), new Vector2I(2, ground - 35)], canvas.Mid);
        c.Line(2, ground - 39, 38, ground - 31, canvas.Light);
        c.Line(2, ground - 35, 38, ground - 27, canvas.Deep);
        for (int x = 6; x < 36; x += 8)
        {
            int y = ground - 35 + ((x - 2) * 8 / 36);
            c.Rect(x, y, 4, 3, canvas.Dark);
        }

        // The cot: a frame, a pillow and a red blanket.
        c.Rect(7, ground - 9, 26, 2, wood.Mid);
        c.Rect(8, ground - 7, 2, 8, wood.Deep);
        c.Rect(30, ground - 7, 2, 8, wood.Deep);
        c.Rect(8, ground - 12, 24, 3, StreetPalette.Cloth.Mid);
        c.Rect(8, ground - 15, 7, 3, StreetPalette.Hex(0xd8d4c4));
        StreetRamp blanket = StreetRamp.Hex(0x8a3a34);
        c.Rect(18, ground - 14, 14, 5, blanket.Mid);
        c.Rect(18, ground - 14, 14, 1, blanket.Light);
        c.Rect(21, ground - 14, 2, 5, blanket.Dark);

        // A lantern on a hook, and the pack of whoever calls the place theirs.
        c.Rect(31, ground - 28, 1, 5, StreetPalette.Iron.Light);
        c.Rect(29, ground - 23, 5, 6, StreetPalette.Iron.Mid);
        c.Rect(30, ground - 22, 3, 4, StreetPalette.Hex(0xc8a060));
        if (mine)
        {
            StreetRamp pack = StreetRamp.Hex(0x3a5a48);
            c.Rect(6, ground - 26, 8, 9, pack.Mid);
            c.Rect(6, ground - 26, 8, 3, pack.Light);
            c.Rect(8, ground - 28, 4, 2, pack.Deep);
            c.Rect(9, ground - 22, 2, 3, StreetPalette.Hex(0xc8a860));
        }
    }
}
