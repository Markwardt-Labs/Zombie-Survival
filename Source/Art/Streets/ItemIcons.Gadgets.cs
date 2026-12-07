namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    private static void Lockpick(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb0b6c4);
        StreetRamp grip = StreetRamp.Hex(0x4a3226);
        Beam(c, 0, 6, -4, -2, -4, -2, grip);
        Beam(c, 6, 17, -3, -3, -3, -3, steel);
        c.Set(17, 4, steel.Mid);
        c.Set(18, 5, steel.Mid);
        c.Set(18, 6, steel.Dark);
        Beam(c, 0, 6, 0, 2, 0, 2, grip);
        Beam(c, 6, 18, 1, 1, 1, 1, steel);
        for (int i = 0; i < 5; i++)
        {
            c.Set(15 + (i % 2), 8 - i + 1, steel.Dark);
        }

        Beam(c, 0, 4, 4, 6, 4, 6, StreetRamp.Hex(0x3a3a46));
        Beam(c, 4, 12, 5, 5, 5, 5, steel);
        c.Set(18, 14, steel.Glint);
        c.Set(5, 18, grip.Glint);
    }

    private static void MapFragment(PixelCanvas c)
    {
        StreetRamp paper = StreetRamp.Hex(0xd8c898);
        c.Polygon([new(3, 4), new(10, 3), new(14, 5), new(20, 3), new(21, 11), new(19, 15), new(21, 20), new(12, 21), new(7, 19), new(3, 20), new(4, 12)], paper.Mid);
        c.Rect(10, 4, 1, 17, paper.Dark);
        c.Rect(4, 11, 17, 1, paper.Dark);
        c.Rect(11, 5, 1, 15, paper.Light);
        c.Line(4, 7, 9, 9, StreetPalette.Hex(0x4a7aa8));
        c.Line(9, 9, 14, 8, StreetPalette.Hex(0x4a7aa8));
        c.Line(14, 8, 20, 12, StreetPalette.Hex(0x4a7aa8));
        c.Rect(5, 14, 4, 3, StreetPalette.Hex(0x9aba7a));
        c.Rect(14, 15, 4, 3, StreetPalette.Hex(0xb8a888));
        for (int i = 0; i < 5; i++)
        {
            c.Set(7 + (i * 2), 18 - i, StreetPalette.Hex(0x5a4a3a));
        }

        c.Line(15, 5, 19, 9, StreetPalette.RedLight);
        c.Line(19, 5, 15, 9, StreetPalette.RedLight);
    }

    private static void RadioPart(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x4a5240);
        StreetPaint.Stroke(c, 19, 8, 21, 1, 1, StreetRamp.Hex(0xb0b6c4));
        c.Set(21, 1, StreetPalette.RedLight);
        StreetPaint.Slab(c, 2, 8, 20, 13, body);
        c.Rect(4, 10, 9, 9, StreetPalette.Hex(0x22242a));
        for (int y = 11; y < 19; y += 2)
        {
            c.Rect(5, y, 7, 1, StreetPalette.Hex(0x5a5e6a));
        }

        c.Ellipse(15, 10, 5, 5, StreetPalette.Hex(0x22242a));
        c.Ellipse(16, 11, 3, 3, StreetPalette.Hex(0xa0a6b4));
        c.Set(17, 11, StreetPalette.RedLight);
        c.Rect(14, 17, 6, 2, StreetPalette.Hex(0x2a3a2a));
        c.Rect(15, 17, 2, 1, StreetPalette.Hex(0x7ae04a));
        c.Rect(3, 9, 18, 1, body.Light);
        c.Rect(3, 20, 18, 1, body.Deep);
    }

    private static void Whistle(PixelCanvas c)
    {
        StreetRamp metal = StreetRamp.Hex(0xb8bcc8);
        StreetPaint.Poly(c, [new(4, 9), new(3, 3), new(9, 2), new(12, 6)], 1, StreetRamp.Hex(0xc03a34));
        StreetPaint.HCyl(c, 3, 10, 12, 7, metal);
        StreetPaint.Slab(c, 14, 11, 7, 5, metal);
        c.Rect(15, 12, 5, 1, metal.Glint);
        StreetPaint.Cyl(c, 6, 7, 6, 4, StreetRamp.Of(metal.Dark));
        c.Rect(8, 9, 3, 1, StreetPalette.Soot);
        c.Rect(18, 15, 3, 1, StreetPalette.Soot);
        c.Ellipse(4, 17, 6, 5, StreetPalette.Hex(0xc03a34));
        c.Ellipse(5, 18, 4, 3, StreetPalette.Soot);
        c.Rect(4, 11, 1, 3, metal.Glint);
        c.Rect(3, 16, 11, 1, metal.Deep);
    }

    private static void Flare(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xc03a2e);
        StreetPaint.Cyl(c, 8, 8, 8, 14, red);
        c.Rect(8, 13, 8, 3, StreetPalette.Hex(0xe8e4dc));
        c.Rect(9, 14, 6, 1, StreetPalette.Hex(0x22222a));
        c.Rect(8, 8, 8, 1, StreetPalette.Hex(0x4a4c5a));
        StreetPaint.Slab(c, 9, 6, 6, 3, StreetRamp.Hex(0x6a6a74));
        c.Polygon([new(12, 0), new(14, 3), new(18, 2), new(15, 5), new(17, 8), new(13, 6), new(10, 8), new(10, 5), new(6, 4), new(10, 3)], StreetPalette.Hex(0xf08a2a));
        c.Polygon([new(12, 2), new(13, 4), new(15, 4), new(13, 5), new(12, 6), new(11, 5), new(9, 4), new(11, 4)], StreetPalette.Hex(0xf8e860));
        c.Set(12, 4, Colors.White);
        c.Set(5, 8, StreetPalette.Hex(0xf8d060));
        c.Set(19, 6, StreetPalette.Hex(0xf8d060));
    }

    private static void Firecracker(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xc02a2a);
        foreach (int x in new[] { 3, 9, 15 })
        {
            StreetPaint.Cyl(c, x, 8, 5, 12, red);
            c.Rect(x, 8, 5, 1, StreetPalette.Hex(0xe0b030));
            c.Rect(x, 18, 5, 1, StreetPalette.Hex(0xe0b030));
            c.Rect(x + 1, 12, 3, 2, StreetPalette.Hex(0xe0b030));
        }

        c.Rect(4, 7, 14, 1, StreetPalette.Hex(0x22222a));
        c.Rect(10, 6, 1, 1, StreetPalette.Hex(0xc8c0a0));
        c.Rect(11, 5, 1, 1, StreetPalette.Hex(0xc8c0a0));
        c.Rect(12, 4, 1, 1, StreetPalette.Hex(0xc8c0a0));
        c.Rect(13, 3, 1, 1, StreetPalette.Hex(0xc8c0a0));
        c.Polygon([new(15, 1), new(16, 3), new(18, 3), new(16, 4), new(17, 6), new(15, 5), new(13, 6), new(14, 4), new(12, 3), new(14, 3)], StreetPalette.Hex(0xf8d040));
        c.Set(15, 3, Colors.White);
        c.Set(4, 10, red.Glint);
        c.Set(10, 10, red.Glint);
    }
}
