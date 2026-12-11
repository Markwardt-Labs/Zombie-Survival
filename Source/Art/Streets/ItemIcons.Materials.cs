namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    private static void Wire(PixelCanvas c)
    {
        StreetRamp copper = StreetRamp.Hex(0xc87a3a);
        c.Ellipse(2, 8, 20, 13, copper.Deep);
        c.Ellipse(2, 6, 20, 13, copper.Mid);
        c.Ellipse(4, 8, 16, 9, copper.Dark);
        c.Ellipse(6, 9, 12, 7, StreetPalette.Soot);
        c.Ellipse(3, 6, 18, 11, copper.Light);
        c.Ellipse(5, 8, 14, 7, copper.Dark);
        c.Ellipse(7, 9, 10, 5, StreetPalette.Soot);
        for (int i = 0; i < 6; i++)
        {
            c.Set(5 + (i * 3), 7 + (i % 2), copper.Glint);
            c.Set(4 + (i * 3), 17 - (i % 2), copper.Deep);
        }

        StreetPaint.Stroke(c, 18, 16, 22, 21, 1, copper);
        c.Set(22, 21, copper.Glint);
    }

    private static void Tape(PixelCanvas c)
    {
        StreetRamp silver = StreetRamp.Hex(0x8a909c);
        c.Ellipse(2, 8, 20, 13, silver.Deep);
        c.Ellipse(2, 5, 20, 14, silver.Dark);
        c.Ellipse(2, 4, 20, 14, silver.Mid);
        c.Ellipse(3, 4, 18, 11, silver.Light);
        c.Ellipse(7, 7, 10, 6, StreetPalette.Hex(0x3a3c46));
        c.Ellipse(8, 8, 8, 4, StreetPalette.Hex(0xc8c4b4));
        c.Ellipse(9, 8, 6, 3, StreetPalette.Soot);
        c.Rect(4, 8, 2, 1, silver.Glint);
        c.Rect(18, 13, 3, 1, silver.Dark);
        StreetPaint.Slab(c, 17, 16, 6, 4, silver);
        c.Rect(18, 17, 4, 1, silver.Glint);
    }

    private static void Rope(PixelCanvas c)
    {
        StreetRamp hemp = StreetRamp.Hex(0xb89a62);
        c.Ellipse(2, 5, 20, 15, hemp.Deep);
        c.Ellipse(2, 4, 20, 15, hemp.Dark);
        c.Ellipse(3, 4, 18, 13, hemp.Mid);
        c.Ellipse(6, 7, 12, 7, hemp.Dark);
        c.Ellipse(8, 8, 8, 5, StreetPalette.Hex(0x3a2e22));
        c.Ellipse(7, 7, 10, 3, hemp.Light);
        for (int i = 0; i < 9; i++)
        {
            c.Set(4 + (i * 2), 6 + ((i * 3) % 4), hemp.Light);
            c.Set(3 + (i * 2), 15 - ((i * 3) % 4), hemp.Deep);
        }

        StreetPaint.Stroke(c, 16, 14, 21, 20, 2, hemp);
        c.Set(21, 21, hemp.Glint);
        c.Set(22, 20, hemp.Dark);
    }

    private static void Glue(PixelCanvas c)
    {
        StreetRamp white = StreetRamp.Hex(0xe8e4dc);
        StreetRamp orange = StreetRamp.Hex(0xe08a2a);
        c.Polygon([new(10, 1), new(14, 1), new(15, 6), new(9, 6)], orange.Mid);
        c.Rect(11, 1, 2, 2, orange.Glint);
        StreetPaint.Slab(c, 7, 6, 10, 3, orange);
        StreetPaint.Cyl(c, 5, 9, 14, 12, white);
        c.Rect(5, 12, 14, 5, StreetPalette.Hex(0x3a6aa8));
        c.Rect(5, 13, 14, 1, StreetPalette.Hex(0xe8d84a));
        c.Rect(8, 14, 8, 2, StreetPalette.Hex(0xe8e4dc));
        c.Rect(5, 18, 14, 1, white.Dark);
        c.Rect(6, 10, 1, 2, white.Glint);
        c.Rect(5, 20, 14, 1, white.Deep);
    }

    private static void Gear(PixelCanvas c, int cx, int cy, int r, StreetRamp ramp)
    {
        for (int i = 0; i < 8; i++)
        {
            double angle = i * Math.PI / 4;
            int tx = cx + (int)Math.Round(Math.Cos(angle) * (r + 1));
            int ty = cy + (int)Math.Round(Math.Sin(angle) * (r + 1));
            c.Rect(tx - 1, ty - 1, 3, 3, ramp.Dark);
        }

        c.Ellipse(cx - r, cy - r, (r * 2) + 1, (r * 2) + 1, ramp.Mid);
        c.Ellipse(cx - r + 1, cy - r + 1, (r * 2) - 1, (r * 2) - 1, ramp.Light);
        c.Ellipse(cx - 2, cy - 2, 5, 5, StreetPalette.Soot);
        c.Set(cx, cy, ramp.Dark);
        c.Set(cx - r + 1, cy - r + 2, ramp.Glint);
    }

    private static void Gears(PixelCanvas c)
    {
        Gear(c, 8, 9, 5, StreetRamp.Hex(0x8a90a0));
        Gear(c, 17, 16, 4, StreetRamp.Hex(0xb08a3a));
        c.Set(13, 13, StreetPalette.Rust.Mid);
        c.Set(5, 12, StreetPalette.Rust.Mid);
    }

    private static void Springs(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x7a8090);
        for (int i = 0; i < 6; i++)
        {
            int y = 3 + (i * 3);
            c.Ellipse(5, y + 1, 14, 4, steel.Deep);
            c.Ellipse(5, y, 14, 3, steel.Mid);
            c.Rect(6, y, 12, 1, steel.Light);
            c.Set(7, y, steel.Glint);
            c.Set(17, y + 2, steel.Dark);
        }

        c.Set(4, 20, steel.Mid);
        c.Set(20, 3, steel.Mid);
        c.Set(10, 8, StreetPalette.Rust.Mid);
    }

    private static void Fittings(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x6a7080);
        StreetPaint.Stroke(c, 3, 9, 14, 9, 5, steel);
        StreetPaint.Stroke(c, 14, 9, 14, 20, 5, steel);
        c.Rect(1, 5, 3, 9, steel.Dark);
        c.Rect(10, 18, 10, 3, steel.Dark);
        c.Rect(1, 5, 1, 9, steel.Light);
        c.Rect(10, 18, 10, 1, steel.Light);
        c.Set(2, 7, StreetPalette.Soot);
        c.Set(2, 11, StreetPalette.Soot);
        c.Set(12, 19, StreetPalette.Soot);
        c.Set(17, 19, StreetPalette.Soot);
        c.Rect(5, 7, 7, 1, steel.Glint);
        c.Set(15, 12, steel.Glint);
        c.Rect(16, 6, 3, 2, StreetPalette.Rust.Mid);
        c.Set(8, 11, StreetPalette.Rust.Dark);
    }

    private static void Electronics(PixelCanvas c)
    {
        StreetRamp board = StreetRamp.Hex(0x2a7a4a);
        StreetRamp gold = StreetRamp.Hex(0xd8b040);
        StreetPaint.Slab(c, 2, 4, 20, 16, board);
        c.Rect(4, 7, 8, 6, StreetPalette.Hex(0x22222a));
        c.Rect(4, 7, 8, 1, StreetPalette.Hex(0x4a4a56));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(3, 8 + (i * 1), 1, 1, gold.Light);
            c.Rect(12, 8 + (i * 1), 1, 1, gold.Light);
        }

        StreetPaint.Cyl(c, 15, 6, 4, 6, StreetRamp.Hex(0x3a5a9a));
        c.Rect(15, 7, 4, 1, StreetPalette.Hex(0xc8c4b8));
        c.Rect(5, 15, 2, 3, StreetPalette.Hex(0xb04a3a));
        c.Rect(9, 15, 2, 3, StreetPalette.Hex(0xb04a3a));
        c.Rect(13, 14, 7, 1, gold.Mid);
        c.Rect(13, 14, 1, 4, gold.Mid);
        c.Rect(13, 17, 7, 1, gold.Mid);
        c.Rect(19, 17, 1, 1, gold.Glint);
        c.Set(18, 13, StreetPalette.Hex(0x7ae04a));
        c.Set(3, 5, gold.Glint);
        c.Set(20, 5, gold.Glint);
    }

    private static void Fuel(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb02e30);
        StreetPaint.Slab(c, 2, 6, 18, 15, red);
        c.Rect(3, 5, 8, 1, red.Dark);
        c.Rect(3, 3, 1, 3, red.Dark);
        c.Rect(10, 3, 1, 3, red.Dark);
        c.Rect(3, 3, 8, 1, red.Dark);
        c.Rect(4, 4, 6, 1, StreetPalette.Soot);
        c.Rect(15, 3, 4, 3, StreetPalette.Hex(0x22222a));
        c.Rect(15, 2, 4, 1, StreetPalette.Hex(0xd8b030));
        c.Rect(19, 4, 3, 1, StreetPalette.Hex(0x22222a));
        c.Rect(5, 9, 12, 1, red.Dark);
        c.Rect(5, 17, 12, 1, red.Dark);
        c.Line(5, 10, 16, 16, red.Light);
        c.Line(16, 10, 5, 16, red.Light);
        c.Rect(7, 12, 8, 3, StreetPalette.Hex(0xe0c030));
        c.Rect(9, 13, 4, 1, StreetPalette.Soot);
        c.Rect(2, 20, 18, 1, red.Deep);
    }

    private static void Chemicals(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xb8d8d0);
        StreetRamp liquid = StreetRamp.Hex(0x5ae04a);
        c.Rect(10, 1, 4, 2, StreetPalette.Hex(0xa8844a));
        c.Rect(10, 3, 4, 5, glass.Light);
        c.Polygon([new(10, 8), new(14, 8), new(21, 20), new(3, 20)], glass.Mid);
        c.Polygon([new(7, 14), new(17, 14), new(20, 19), new(4, 19)], liquid.Mid);
        c.Rect(5, 17, 14, 2, liquid.Dark);
        c.Rect(7, 14, 10, 1, liquid.Glint);
        c.Line(10, 9, 5, 18, glass.Glint);
        c.Set(10, 11, liquid.Light);
        c.Set(13, 10, liquid.Light);
        c.Set(12, 8, liquid.Glint);
        c.Rect(4, 20, 16, 1, glass.Deep);
        c.Rect(9, 16, 6, 3, StreetPalette.Hex(0xe0c030));
        c.Rect(11, 17, 2, 1, StreetPalette.Soot);
    }

    private static void Sheet(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x8a90a0);
        c.Polygon([new(2, 6), new(15, 3), new(22, 6), new(22, 19), new(9, 22), new(2, 19)], steel.Mid);
        for (int x = 3; x < 22; x += 3)
        {
            c.Rect(x, 6 + ((x * 2) % 3), 1, 13, steel.Light);
            c.Rect(x + 1, 6 + ((x * 2) % 3), 1, 13, steel.Dark);
        }

        c.Rect(2, 19, 7, 1, steel.Deep);
        c.Rect(9, 21, 13, 1, steel.Deep);
        c.Rect(21, 6, 1, 13, steel.Deep);
        c.Set(4, 8, StreetPalette.Soot);
        c.Set(19, 8, StreetPalette.Soot);
        c.Set(4, 17, StreetPalette.Soot);
        c.Set(18, 19, StreetPalette.Soot);
        c.Rect(11, 11, 3, 2, StreetPalette.Rust.Mid);
        c.Rect(7, 15, 2, 2, StreetPalette.Rust.Dark);
        c.Set(15, 4, steel.Glint);
    }

    private static void Bricks(PixelCanvas c)
    {
        StreetRamp brick = StreetRamp.Hex(0xa04a3a);
        StreetPaint.Slab(c, 2, 4, 12, 6, brick);
        StreetPaint.Slab(c, 10, 11, 12, 6, StreetRamp.Hex(0x8a4032));
        StreetPaint.Slab(c, 2, 16, 12, 6, StreetRamp.Hex(0xb05a44));
        c.Set(5, 6, brick.Deep);
        c.Set(9, 7, brick.Deep);
        c.Set(14, 14, brick.Deep);
        c.Set(18, 13, brick.Deep);
        c.Set(6, 19, brick.Deep);
        c.Set(10, 18, brick.Deep);
        c.Rect(4, 5, 4, 1, brick.Glint);
        c.Rect(12, 12, 4, 1, brick.Light);
        c.Rect(4, 17, 4, 1, brick.Glint);
        c.Rect(14, 10, 4, 1, StreetPalette.Hex(0xb8b0a0));
        c.Rect(14, 17, 5, 1, StreetPalette.Hex(0xb8b0a0));
    }

    private static void Sandbags(PixelCanvas c)
    {
        StreetRamp sand = StreetRamp.Hex(0xc4a870);
        c.Ellipse(1, 11, 14, 10, sand.Deep);
        c.Ellipse(1, 10, 14, 10, sand.Mid);
        c.Ellipse(9, 11, 14, 10, sand.Deep);
        c.Ellipse(9, 10, 14, 10, sand.Dark);
        c.Ellipse(5, 3, 14, 10, sand.Deep);
        c.Ellipse(5, 2, 14, 10, sand.Light);
        c.Ellipse(7, 3, 10, 5, sand.Light);
        c.Rect(2, 14, 12, 1, sand.Dark);
        c.Rect(11, 14, 10, 1, sand.Deep);
        c.Rect(7, 8, 10, 1, sand.Dark);
        c.Rect(1, 15, 3, 1, StreetPalette.Hex(0x6a5a3a));
        c.Rect(21, 15, 2, 1, StreetPalette.Hex(0x6a5a3a));
        c.Set(10, 4, sand.Glint);
        c.Set(5, 12, sand.Glint);
        c.Set(14, 12, sand.Light);
    }

    private static void EmptyBottle(PixelCanvas c)
    {
        StreetRamp green = StreetRamp.Hex(0x3a7a4a);
        StreetPaint.Cyl(c, 10, 1, 4, 3, green);
        c.Rect(9, 3, 6, 1, green.Dark);
        StreetPaint.Cyl(c, 10, 4, 4, 6, green);
        c.Polygon([new(10, 9), new(14, 9), new(18, 13), new(6, 13)], green.Mid);
        StreetPaint.Cyl(c, 6, 12, 12, 9, green);
        c.Rect(7, 11, 1, 8, green.Glint);
        c.Rect(7, 12, 2, 1, green.Glint);
        c.Rect(6, 20, 12, 1, green.Deep);
        c.Rect(8, 15, 8, 3, StreetPalette.Hex(0x4a9a5a));
        c.Set(15, 6, green.Light);
        c.Set(12, 2, StreetPalette.Hex(0xc8c4b0));
    }

    private static void Alcohol(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xc88a30);
        StreetPaint.Slab(c, 10, 1, 4, 3, StreetRamp.Hex(0x7a5a3a));
        StreetPaint.Cyl(c, 10, 4, 4, 5, glass);
        c.Polygon([new(10, 8), new(14, 8), new(18, 11), new(6, 11)], glass.Mid);
        StreetPaint.Cyl(c, 6, 10, 12, 11, glass);
        StreetPaint.Slab(c, 7, 13, 10, 6, StreetRamp.Hex(0xe8e0c8));

        // A still maker's label, three crosses rather than a doctor's.
        Color ink = StreetPalette.Hex(0x3a2a22);
        for (int x = 8; x <= 14; x += 3)
        {
            c.Set(x, 15, ink);
            c.Set(x + 1, 16, ink);
            c.Set(x, 17, ink);
            c.Set(x + 2, 15, ink);
            c.Set(x + 2, 17, ink);
        }

        c.Rect(8, 12, 8, 1, ink);
        c.Rect(7, 19, 10, 1, ink);
        c.Rect(7, 11, 1, 2, glass.Glint);
        c.Rect(6, 20, 12, 1, glass.Deep);
        c.Set(11, 7, glass.Glint);
    }
}
