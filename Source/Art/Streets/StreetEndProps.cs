namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the large set pieces that close the ends of a street: a crashed bus, stacked containers, a rubble heap with a fallen lamp post, a row of concrete barriers and construction hoarding.</summary>
internal static class StreetEndProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["crashed_bus"] = CrashedBus,
        ["container_stack"] = ContainerStack,
        ["rubble_heap_large"] = RubbleHeapLarge,
        ["jersey_wall_row"] = JerseyWallRow,
        ["construction_hoarding"] = ConstructionHoarding,
    };

    private static void CrashedBus(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp[] paints = [StreetRamp.Hex(0xb89a2c), StreetRamp.Hex(0x3a5f8a), StreetRamp.Hex(0xa8a8a0), StreetRamp.Hex(0x8a3a30)];
        StreetRamp paint = paints[seed % paints.Length];
        int right = c.Width - 4;
        // The body is a long box with a crumpled nose and a window band along the top.
        c.Polygon([new Vector2I(3, 6), new Vector2I(right - 10, 4), new Vector2I(right, 14), new Vector2I(right, gy - 8), new Vector2I(3, gy - 8)], paint.Mid);
        c.Rect(3, 6, right - 13, 1, paint.Light);
        c.Rect(3, gy - 14, right - 2, 5, paint.Dark);
        c.Rect(3, gy - 9, right - 2, 2, paint.Deep);
        c.Rect(3, 21, right - 2, 2, StreetPalette.Hex(0xe0dcd0));
        for (int x = 10; x < right - 20; x += 22)
        {
            List<Vector2I> pane = [new(x, 9), new(x + 17, 9), new(x + 17, 20), new(x, 20)];
            StreetPaint.Pane(c, pane, random, ((x / 22) + seed) % 2 == 0);
            c.Rect(x + 17, 8, 2, 13, paint.Deep);
        }

        List<Vector2I> windshield = [new(right - 22, 9), new(right - 5, 15), new(right - 5, 24), new(right - 22, 24)];
        StreetPaint.Pane(c, windshield, random, true);
        StreetPaint.Slab(c, right - 40, 25, 11, gy - 36, StreetRamp.Of(paint.Dark.Shadowed(0.2f)));
        c.Rect(right - 38, 28, 7, gy - 42, StreetPalette.Soot);
        c.Rect(6, 25, 28, 6, StreetPalette.Hex(0xd8d0c0));
        c.Rect(8, 27, 20, 2, paint.Deep);
        StreetPaint.Slab(c, 0, gy - 10, right + 4, 5, StreetPalette.IronDark);
        c.Rect(right - 2, 24, 3, 6, StreetPalette.Soot);
        StreetPaint.Blotch(c, 40, 34, 14, 4, paint.Deep, random, 0.9f);
        StreetPaint.Blotch(c, right - 14, 30, 8, 5, StreetPalette.Soot, random, 0.9f);
        StreetPaint.Crack(c, 60, 10, 12, paint.Deep, random, 1, 1);
        StreetVehicles.Wheel(c, 34, gy, 9, false, false, paint, gy - 10);
        StreetVehicles.Wheel(c, 108, gy, 9, true, false, paint, gy - 10);
        c.Outline(StreetPalette.Outline);
    }

    private static void ContainerStack(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        // The upper box sits a little askew, so both are narrower than the sprite and neither end is cut off.
        PixelCanvas lower = new(c.Width - 5, 62);
        StreetStructures.ShippingContainer(lower, random, seed);
        PixelCanvas upper = new(c.Width - 5, 62);
        StreetStructures.ShippingContainer(upper, random, seed + 2);
        c.Blit(lower, 0, c.Height - 62);
        c.Blit(upper, 5, -1);
        StreetPaint.Blotch(c, c.Width / 2, c.Height - 4, c.Width / 3, 2, StreetPalette.Soot, random, 0.8f);
        c.Outline(StreetPalette.Outline);
    }

    private static void RubbleHeapLarge(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        StreetDistricts.RubbleHeap(c, random, seed);
        int gy = c.Height - 2;
        // A street lamp that came down with the building lies across the foot of the heap.
        StreetPaint.Stroke(c, 6, gy - 6, c.Width - 30, gy - 24, 2, StreetPalette.Iron);
        StreetPaint.Stroke(c, c.Width - 30, gy - 24, c.Width - 20, gy - 30, 2, StreetPalette.Iron);
        c.Rect(c.Width - 24, gy - 34, 9, 4, StreetPalette.GlowDeep);
        c.Outline(StreetPalette.Outline);
    }

    private static void JerseyWallRow(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int width = 66;
        int step = (c.Width - width) / 2;
        for (int i = 0; i < 3; i++)
        {
            PixelCanvas block = new(width, c.Height);
            StreetStructures.ConcreteBarrier(block, random);
            c.Blit(block, i * step, 0);
        }

        if (seed % 2 == 0)
        {
            c.Rect(c.Width / 2 - 10, 3, 20, 4, StreetPalette.Hex(0xc8a030));
            c.Rect(c.Width / 2 - 10, 3, 20, 1, StreetPalette.Hex(0xe8c850));
        }

        c.Outline(StreetPalette.Outline);
    }

    private static void ConstructionHoarding(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp ply = seed % 2 == 0 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        StreetPaint.Boards(c, 2, 8, c.Width - 4, gy - 8, ply, random, true);
        StreetPaint.Slab(c, 0, 4, c.Width, 5, StreetPalette.IronDark);
        StreetPaint.Slab(c, 0, gy - 5, c.Width, 6, StreetPalette.IronDark);
        for (int x = 0; x < c.Width - 6; x += 18)
        {
            c.Rect(x + 3, 9, 6, 4, StreetPalette.Hex(0xc8a030));
            c.Rect(x + 9, 9, 6, 4, StreetPalette.Soot);
        }

        for (int x = 14; x < c.Width - 10; x += 34)
        {
            StreetPaint.Slab(c, x, 4, 4, gy - 4, StreetPalette.Iron);
        }

        Color[] paints = [StreetPalette.Hex(0xc03a4a), StreetPalette.Hex(0x3a9ac0), StreetPalette.Hex(0xd0c040)];
        Color tag = paints[seed % paints.Length];
        c.Line(20, 40, 30, 28, tag, 2);
        c.Line(30, 28, 40, 44, tag, 2);
        c.Rect(60, 24, 30, 16, StreetPalette.Hex(0xd0c040));
        c.Rect(62, 26, 26, 12, StreetPalette.Soot);
        c.Rect(66, 30, 18, 2, StreetPalette.Hex(0xd0c040));
        StreetPaint.Crack(c, 50, 12, 20, ply.Deep, random, 1, 1);
        StreetPaint.Blotch(c, 30, gy - 8, 10, 3, StreetPalette.Soot, random, 0.9f);
        c.Outline(StreetPalette.Outline);
    }
}
