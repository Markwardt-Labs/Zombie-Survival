namespace Markwardt.ZombieSurvival;

/// <summary>Paints the small ground sprites of the traps, cached by kind and state. Each is 28 by 14 pixels with the trap's foot at the bottom middle.</summary>
public static class TrapArt
{
    /// <summary>The width of a trap sprite.</summary>
    public static readonly int Width = 28;

    /// <summary>The height of a trap sprite.</summary>
    public static readonly int Height = 14;

    private static readonly Dictionary<(TrapKind Kind, bool Sprung), Texture2D> cache = [];

    /// <summary>Returns whether a thing on the ground shows its used state: a sprung trap, or a bedroll slept in too lately to give rest again.</summary>
    public static bool Spent(TrapState trap)
        => trap.Kind == TrapKind.Bedroll ? trap.Timer > 0f : trap.Sprung;

    /// <summary>Returns the sprite of a trap.</summary>
    public static Texture2D Get(TrapKind kind, bool sprung)
    {
        if (!cache.TryGetValue((kind, sprung), out Texture2D? texture))
        {
            PixelCanvas canvas = new(Width, Height);
            switch (kind)
            {
                case TrapKind.Bear:
                    Bear(canvas, sprung);
                    break;
                case TrapKind.Spike:
                    Spike(canvas, sprung);
                    break;
                case TrapKind.Noise:
                    Noise(canvas);
                    break;
                case TrapKind.Caltrops:
                    Caltrops(canvas, sprung);
                    break;
                case TrapKind.Bedroll:
                    Bedroll(canvas, sprung);
                    break;
                case TrapKind.Glass:
                    Glass(canvas, sprung);
                    break;
                case TrapKind.Lantern:
                    Lantern(canvas);
                    break;
                case TrapKind.Fire:
                    FireJar(canvas, sprung);
                    break;
                default:
                    Wire(canvas, 0);
                    break;
            }

            canvas.Outline(StreetPalette.OutlineWarm);
            texture = canvas.ToTexture();
            cache[(kind, sprung)] = texture;
        }

        return texture;
    }

    private static void Lantern(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0x9a7a38);
        c.Rect(13, 1, 2, 1, brass.Dark);
        c.Rect(11, 2, 6, 1, brass.Mid);
        c.Rect(11, 3, 6, 7, StreetPalette.Hex(0xf0c860));
        c.Rect(13, 5, 2, 4, StreetPalette.Hex(0xfff4c0));
        c.Rect(11, 3, 1, 7, brass.Mid);
        c.Rect(16, 3, 1, 7, brass.Dark);
        c.Rect(10, 10, 8, 2, brass.Mid);
        c.Rect(10, 11, 8, 1, brass.Deep);
    }

    private static readonly Dictionary<bool, Texture2D> rattleCache = [];

    /// <summary>Returns the sprite of a tripwire whose cans were struck, swung to one side.</summary>
    public static Texture2D Rattle(bool left)
    {
        if (!rattleCache.TryGetValue(left, out Texture2D? texture))
        {
            PixelCanvas canvas = new(Width, Height);
            Wire(canvas, left ? -2 : 2);
            canvas.Outline(StreetPalette.OutlineWarm);
            texture = canvas.ToTexture();
            rattleCache[left] = texture;
        }

        return texture;
    }

    private static readonly Dictionary<int, Texture2D> slackCache = [];

    /// <summary>Returns the sprite of a struck tripwire that cannot go off yet: the wire trailing with the cans fallen (2), or half drawn up again (1).</summary>
    public static Texture2D Slack(int stage)
    {
        if (!slackCache.TryGetValue(stage, out Texture2D? texture))
        {
            PixelCanvas canvas = new(Width, Height);
            SlackWire(canvas, stage);
            canvas.Outline(StreetPalette.OutlineWarm);
            texture = canvas.ToTexture();
            slackCache[stage] = texture;
        }

        return texture;
    }

    private static void SlackWire(PixelCanvas c, int stage)
    {
        StreetRamp tin = StreetRamp.Hex(0xa8aab4);
        c.Rect(2, 3, 2, 10, StreetPalette.Wood.Mid);
        c.Rect(24, 3, 2, 10, StreetPalette.Wood.Mid);
        c.Set(2, 3, StreetPalette.Wood.Light);
        c.Set(24, 3, StreetPalette.Wood.Light);
        int sag = stage >= 2 ? 12 : 8;
        c.Line(4, 5, 14, sag, StreetPalette.Steel.Light);
        c.Line(14, sag, 24, 5, StreetPalette.Steel.Light);
        for (int i = 0; i < 3; i++)
        {
            int x = 6 + (i * 6);
            if (stage >= 2)
            {
                // On their sides in the dirt.
                c.Rect(x, 10 + (i % 2), 5, 3, tin.Mid);
                c.Rect(x, 10 + (i % 2), 5, 1, tin.Light);
                c.Rect(x + 2, 10 + (i % 2), 1, 3, i == 1 ? StreetPalette.RedLight : StreetPalette.Hex(0x4a7aa8));
            }
            else
            {
                int top = i == 1 ? 8 : 7;
                c.Rect(x + 1, top, 4, 5, tin.Mid);
                c.Rect(x + 1, top, 1, 5, tin.Light);
                c.Rect(x + 1, top + 2, 4, 1, i == 1 ? StreetPalette.RedLight : StreetPalette.Hex(0x4a7aa8));
            }
        }
    }

    private static void Bear(PixelCanvas c, bool sprung)
    {
        StreetRamp steel = StreetRamp.Hex(0x8a90a0);
        StreetRamp plate = StreetRamp.Hex(0x4a4c5a);
        StreetPaint.Slab(c, 5, 9, 18, 4, plate);
        c.Rect(12, 8, 4, 2, plate.Light);
        if (sprung)
        {
            c.Polygon([new(6, 9), new(9, 6), new(14, 4), new(19, 6), new(22, 9)], steel.Mid);
            c.Line(8, 8, 14, 5, steel.Glint);
            for (int i = 0; i < 7; i++)
            {
                c.Set(8 + (i * 2), 8, i % 2 == 0 ? steel.Light : StreetPalette.Hex(0x1c1620));
            }

            return;
        }

        c.Polygon([new(5, 9), new(6, 3), new(10, 1), new(13, 4), new(13, 9)], steel.Mid);
        c.Polygon([new(23, 9), new(22, 3), new(18, 1), new(15, 4), new(15, 9)], steel.Dark);
        c.Line(7, 4, 10, 2, steel.Glint);
        for (int i = 0; i < 3; i++)
        {
            c.Set(6 + (i * 2), 8 - (i % 2), StreetPalette.Hex(0x1c1620));
            c.Set(16 + (i * 2), 8 - (i % 2), StreetPalette.Hex(0x1c1620));
        }

        c.Set(14, 9, StreetPalette.Rust.Mid);
    }

    private static void Spike(PixelCanvas c, bool sprung)
    {
        StreetRamp wood = StreetRamp.Hex(0x7a5436);
        StreetRamp steel = StreetRamp.Hex(0xa4acbc);
        StreetPaint.Slab(c, 3, 9, 22, 4, wood);
        c.Rect(3, 11, 22, 1, wood.Dark);
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + (i * 4);
            int top = sprung ? 7 : 2 + ((i % 2) * 2);
            c.Polygon([new(x, 9), new(x + 1, top), new(x + 3, 9)], steel.Mid);
            c.Set(x + 1, top, steel.Glint);
        }
    }

    // Scattered as they were thrown, each a jack with one spike up and three legs, so they never read as one toothed bar.
    private static readonly (int X, int Y)[] caltropSpots = [(5, 6), (21, 5), (13, 4), (9, 11), (18, 11), (24, 10), (2, 10)];

    private static void Caltrops(PixelCanvas c, bool sprung)
    {
        StreetRamp steel = StreetRamp.Hex(0x9aa2b2);
        int count = sprung ? 4 : caltropSpots.Length;
        for (int i = 0; i < count; i++)
        {
            (int x, int y) = caltropSpots[i];
            c.Set(x, y - 2, steel.Glint);
            c.Set(x, y - 1, steel.Light);
            c.Set(x, y, steel.Mid);
            c.Set(x - 1, y + 1, steel.Mid);
            c.Set(x + 1, y + 1, steel.Dark);
            if (sprung)
            {
                c.Set(x, y - 2, StreetPalette.Hex(0xb02222));
                c.Set(x + 2, y + 1, StreetPalette.Hex(0x6e1414));
            }
        }
    }

    private static void Glass(PixelCanvas c, bool sprung)
    {
        StreetRamp glass = StreetRamp.Hex(0x9ad0d8);
        StreetRamp wood = StreetRamp.Hex(0x7a5436);
        StreetPaint.Slab(c, 3, 10, 22, 3, wood);
        int shards = sprung ? 3 : 7;
        for (int i = 0; i < shards; i++)
        {
            int x = 4 + (i * 3);
            int top = sprung ? 8 : 3 + ((i * 5) % 4);
            c.Polygon([new(x, 10), new(x + 1, top), new(x + 3, 10)], glass.Mid);
            c.Set(x + 1, top, glass.Glint);
        }
    }

    private static void FireJar(PixelCanvas c, bool sprung)
    {
        StreetRamp jar = StreetRamp.Hex(0xa8b8a0);
        StreetRamp wire = StreetRamp.Hex(0x8a8f9a);
        c.Line(2, 11, 26, 11, wire.Mid);
        if (sprung)
        {
            c.Polygon([new(10, 11), new(12, 6), new(14, 9), new(16, 4), new(18, 11)], StreetPalette.Hex(0xe0602a));
            c.Set(14, 8, StreetPalette.Hex(0xf5d060));
            return;
        }

        StreetPaint.Slab(c, 10, 4, 8, 7, jar);
        c.Rect(12, 2, 4, 2, jar.Dark);
        c.Rect(11, 6, 6, 3, StreetPalette.Hex(0xd49a38));
        c.Set(13, 1, StreetPalette.Hex(0xe0602a));
    }

    private static void Bedroll(PixelCanvas c, bool slept)
    {
        StreetRamp tarp = StreetRamp.Hex(0x6a7a58);
        StreetRamp quilt = StreetRamp.Hex(0x7a5a4a);
        StreetPaint.Slab(c, 2, 6, 24, 7, tarp);
        if (slept)
        {
            // The quilt is kicked into a heap at the foot, the sheet creased and the pillow knocked askew.
            c.Line(11, 8, 16, 11, tarp.Dark);
            c.Line(15, 7, 18, 9, tarp.Dark);
            c.Rect(3, 5, 8, 7, quilt.Mid);
            c.Rect(4, 3, 5, 3, quilt.Mid);
            c.Rect(4, 3, 5, 1, quilt.Light);
            c.Line(4, 7, 9, 10, quilt.Dark);
            c.Line(6, 5, 10, 7, quilt.Light);
            c.Rect(19, 4, 6, 4, StreetPalette.Hex(0xd8d0b8));
            c.Rect(21, 6, 2, 2, StreetPalette.Hex(0xa89e86));
            c.Rect(19, 4, 6, 1, StreetPalette.Hex(0xece6d0));
            return;
        }

        c.Rect(4, 7, 14, 4, quilt.Mid);
        c.Rect(4, 7, 14, 1, quilt.Light);
        c.Rect(19, 7, 5, 4, StreetPalette.Hex(0xd8d0b8));
        c.Rect(19, 7, 5, 1, StreetPalette.Hex(0xece6d0));
        c.Line(8, 8, 8, 10, quilt.Dark);
        c.Line(12, 8, 12, 10, quilt.Dark);
    }

    private static void Noise(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb8403a);
        StreetRamp brass = StreetRamp.Hex(0xd0a840);
        c.Ellipse(8, 2, 4, 4, brass.Mid);
        c.Ellipse(16, 2, 4, 4, brass.Mid);
        c.Ellipse(8, 4, 12, 10, red.Mid);
        c.Ellipse(10, 6, 8, 6, StreetPalette.Hex(0xe8e0c8));
        c.Rect(14, 7, 1, 3, StreetPalette.Hex(0x2a2a32));
        c.Rect(14, 9, 2, 1, StreetPalette.Hex(0x2a2a32));
        c.Rect(20, 8, 2, 3, brass.Dark);
        c.Set(10, 5, red.Glint);
    }

    private static void Wire(PixelCanvas c, int swing)
    {
        StreetRamp tin = StreetRamp.Hex(0xa8aab4);
        c.Rect(2, 3, 2, 10, StreetPalette.Wood.Mid);
        c.Rect(24, 3, 2, 10, StreetPalette.Wood.Mid);
        c.Set(2, 3, StreetPalette.Wood.Light);
        c.Set(24, 3, StreetPalette.Wood.Light);
        // A struck wire bows, and the cans swing out on their strings.
        if (swing == 0)
        {
            c.Line(4, 5, 24, 5, StreetPalette.Steel.Light);
        }
        else
        {
            c.Line(4, 5, 14, 4, StreetPalette.Steel.Glint);
            c.Line(14, 4, 24, 5, StreetPalette.Steel.Glint);
        }

        for (int i = 0; i < 3; i++)
        {
            int x = 7 + (i * 6) + (i == 1 ? -swing : swing);
            c.Line(7 + (i * 6) + 1, 5, x + 1, 6, StreetPalette.Steel.Dark);
            c.Rect(x + 1, 6, 1, 1, StreetPalette.Steel.Dark);
            c.Rect(x, 7, 4, 5, tin.Mid);
            c.Rect(x, 7, 1, 5, tin.Light);
            c.Rect(x, 9, 4, 1, i == 1 ? StreetPalette.RedLight : StreetPalette.Hex(0x4a7aa8));
        }
    }
}
