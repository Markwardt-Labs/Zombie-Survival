namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    private static void Antiseptic(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x7a4a22);
        StreetRamp white = StreetRamp.Hex(0xe8e4dc);
        StreetPaint.Slab(c, 9, 2, 6, 3, white);
        c.Rect(9, 3, 6, 1, white.Dark);
        StreetPaint.Cyl(c, 10, 5, 4, 3, glass);
        StreetPaint.Cyl(c, 5, 8, 14, 13, glass);
        StreetPaint.Slab(c, 5, 11, 14, 7, white);
        c.Rect(5, 12, 14, 1, StreetPalette.Hex(0x3a6a9a));
        c.Rect(10, 14, 4, 1, StreetPalette.RedLight);
        c.Rect(11, 13, 2, 3, StreetPalette.RedLight);
        c.Rect(7, 16, 10, 1, white.Dark);
        c.Rect(6, 9, 1, 2, glass.Glint);
        c.Rect(6, 19, 12, 1, glass.Deep);
    }

    private static void Splint(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xb08a54);
        StreetRamp gauze = StreetRamp.Hex(0xe0d8c0);
        Beam(c, 1, 18.5f, -3, 2, -3, 2, wood);
        Beam(c, 1, 18.5f, 0, 0, 0, 0, StreetRamp.Of(wood.Dark));
        Beam(c, 4, 6.5f, -5, 4, -5, 4, gauze);
        Beam(c, 10, 12.5f, -5, 4, -5, 4, gauze);
        Beam(c, 15, 17.5f, -5, 4, -5, 4, gauze);
        Beam(c, 5, 5.7f, -5, 4, -5, 4, StreetRamp.Of(gauze.Dark));
        Beam(c, 11, 11.7f, -5, 4, -5, 4, StreetRamp.Of(gauze.Dark));
        c.Set(20, 3, wood.Light);
        c.Set(3, 20, wood.Dark);
    }

    private static void Adrenaline(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xc8d4e0);
        StreetRamp fluid = StreetRamp.Hex(0xe8d84a);
        StreetRamp steel = StreetRamp.Hex(0xaab0be);
        Beam(c, 0, 1.5f, -3, 3, -3, 3, StreetRamp.Of(steel.Dark));
        Beam(c, 1.5f, 5, 0, 0, 0, 0, steel);
        Beam(c, 5, 14.5f, -2, 2, -2, 2, glass);
        Beam(c, 6, 13, -1, 1, -1, 1, fluid);
        Beam(c, 14.5f, 15.5f, -4, 4, -4, 4, steel);
        Beam(c, 15.5f, 17, -1, 1, -1, 1, StreetRamp.Hex(0xd04a3a));
        Beam(c, 17, 19.5f, 0, 0, 0, 0, StreetRamp.Of(steel.Light));
        c.Set(10, 11, Colors.White);
        c.Set(8, 13, Colors.White);
        c.Set(12, 9, fluid.Dark);
    }

    private static void EnergyDrink(PixelCanvas c)
    {
        StreetRamp black = StreetRamp.Hex(0x2a2c34);
        StreetRamp tin = StreetRamp.Hex(0xaab0be);
        c.Ellipse(8, 19, 8, 3, tin.Dark);
        StreetPaint.Cyl(c, 8, 4, 8, 17, black);
        c.Ellipse(8, 2, 8, 4, tin.Light);
        c.Ellipse(9, 3, 6, 2, tin.Mid);
        c.Rect(11, 3, 2, 1, tin.Dark);
        c.Polygon([new(13, 7), new(10, 13), new(12, 13), new(11, 18), new(15, 11), new(12, 11), new(14, 7)], StreetPalette.Hex(0x7ae04a));
        c.Rect(8, 5, 1, 12, black.Glint);
        c.Rect(8, 20, 8, 1, black.Deep);
    }

    private static void Soup(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x9aa0ae);
        StreetRamp label = StreetRamp.Hex(0xc8382e);
        c.Ellipse(4, 17, 15, 5, tin.Dark);
        StreetPaint.Cyl(c, 4, 6, 15, 14, tin);
        StreetPaint.Cyl(c, 4, 9, 15, 8, label);
        c.Ellipse(4, 3, 15, 6, tin.Light);
        c.Ellipse(5, 4, 13, 4, tin.Mid);
        c.Ellipse(7, 5, 8, 2, tin.Dark);
        c.Rect(4, 9, 15, 1, StreetPalette.Hex(0xe8e0d0));
        c.Rect(4, 16, 15, 1, StreetPalette.Hex(0xe8e0d0));
        c.Ellipse(7, 11, 9, 4, StreetPalette.Hex(0xf0ece4));
        c.Ellipse(8, 11, 7, 2, StreetPalette.Hex(0xe8a030));
        c.Set(10, 11, StreetPalette.Hex(0x7a9a3a));
        c.Set(13, 12, StreetPalette.Hex(0xc8382e));
        c.Rect(6, 6, 2, 1, tin.Glint);
    }

    private static void Jerky(PixelCanvas c)
    {
        StreetRamp meat = StreetRamp.Hex(0x6a3626);
        StreetPaint.Stroke(c, 3, 17, 18, 5, 4, meat);
        StreetPaint.Stroke(c, 5, 20, 20, 10, 4, StreetRamp.Hex(0x5a2e22));
        StreetPaint.Stroke(c, 3, 12, 14, 4, 3, StreetRamp.Hex(0x7a4430));
        c.Set(7, 14, meat.Glint);
        c.Set(10, 12, meat.Glint);
        c.Set(14, 9, meat.Glint);
        c.Set(9, 18, StreetPalette.Hex(0x9a6a50));
        c.Set(14, 15, StreetPalette.Hex(0x9a6a50));
        c.Set(17, 13, StreetPalette.Hex(0x9a6a50));
        c.Set(6, 11, StreetPalette.Hex(0x9a6a50));
        c.Set(9, 8, StreetPalette.Hex(0x4a2018));
    }

    private static void Fruit(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x9aa0ae);
        StreetRamp label = StreetRamp.Hex(0xd8a42a);
        c.Ellipse(4, 17, 15, 5, tin.Dark);
        StreetPaint.Cyl(c, 4, 6, 15, 14, tin);
        StreetPaint.Cyl(c, 4, 9, 15, 8, label);
        c.Ellipse(4, 3, 15, 6, tin.Light);
        c.Ellipse(5, 4, 13, 4, tin.Mid);
        c.Ellipse(7, 5, 8, 2, tin.Dark);
        c.Ellipse(8, 10, 7, 6, StreetPalette.Hex(0xf0884a));
        c.Ellipse(9, 11, 3, 3, StreetPalette.Hex(0xf8b078));
        c.Rect(12, 9, 3, 2, StreetPalette.Hex(0x4a8a3a));
        c.Set(11, 9, StreetPalette.Hex(0x5a3a22));
        c.Rect(4, 9, 15, 1, label.Dark);
        c.Rect(4, 17, 15, 1, label.Dark);
        c.Rect(6, 6, 2, 1, tin.Glint);
    }

    private static void Meal(PixelCanvas c)
    {
        StreetRamp plate = StreetRamp.Hex(0xe8e4dc);
        c.Ellipse(1, 8, 22, 14, plate.Dark);
        c.Ellipse(1, 7, 22, 13, plate.Light);
        c.Ellipse(3, 9, 18, 9, plate.Mid);
        c.Ellipse(5, 10, 8, 6, StreetPalette.Hex(0x8a4a30));
        c.Ellipse(6, 10, 5, 3, StreetPalette.Hex(0xa86a48));
        c.Ellipse(13, 11, 6, 5, StreetPalette.Hex(0xe8d070));
        c.Ellipse(14, 11, 3, 2, StreetPalette.Hex(0xf4e8a0));
        c.Rect(11, 15, 6, 2, StreetPalette.Hex(0x5a9a3a));
        c.Set(12, 14, StreetPalette.Hex(0x7aba4a));
        c.Set(15, 16, StreetPalette.Hex(0x7aba4a));
        c.Rect(9, 3, 1, 2, plate.Dark);
        c.Rect(12, 2, 1, 3, plate.Dark);
        c.Rect(15, 3, 1, 2, plate.Dark);
    }

    private static void CleanWater(PixelCanvas c)
    {
        StreetRamp plastic = StreetRamp.Hex(0x7ab4d8);
        StreetPaint.Slab(c, 9, 1, 6, 3, StreetRamp.Hex(0xe8e8e4));
        StreetPaint.Cyl(c, 8, 4, 8, 3, plastic);
        StreetPaint.Cyl(c, 4, 7, 14, 15, plastic);
        StreetPaint.Cyl(c, 4, 12, 14, 6, StreetRamp.Hex(0xf0f0ec));
        c.Rect(4, 14, 14, 2, StreetPalette.Hex(0x2a6aaa));
        c.Polygon([new(10, 12), new(12, 12), new(13, 15), new(11, 17), new(9, 15)], StreetPalette.Hex(0x4a9ad8));
        c.Rect(19, 9, 2, 8, plastic.Dark);
        c.Rect(18, 9, 1, 1, plastic.Light);
        c.Rect(18, 16, 1, 1, plastic.Light);
        c.Rect(5, 8, 1, 4, plastic.Glint);
        c.Rect(5, 21, 12, 1, plastic.Deep);
    }

    private static void Purified(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xb4d8e0);
        StreetRamp teal = StreetRamp.Hex(0x2a9a8a);
        StreetPaint.Slab(c, 10, 1, 4, 3, teal);
        StreetPaint.Cyl(c, 9, 4, 6, 5, glass);
        StreetPaint.Cyl(c, 6, 9, 12, 12, glass);
        c.Ellipse(7, 11, 10, 6, StreetPalette.Hex(0x6ac4d8));
        c.Rect(7, 14, 10, 4, StreetPalette.Hex(0x4aa8c4));
        c.Rect(7, 18, 10, 1, StreetPalette.Hex(0x3a88a8));
        c.Set(11, 12, Colors.White);
        c.Set(12, 11, Colors.White);
        c.Set(10, 12, Colors.White);
        c.Set(11, 13, Colors.White);
        c.Set(8, 10, Colors.White);
        c.Set(8, 11, Colors.White);
        c.Rect(7, 20, 10, 1, glass.Dark);
        c.Set(15, 6, Colors.White);
    }

    private static void Tea(PixelCanvas c)
    {
        StreetRamp mug = StreetRamp.Hex(0xe0d8c0);
        StreetPaint.Cyl(c, 3, 8, 14, 13, mug);
        c.Ellipse(3, 6, 14, 5, mug.Light);
        c.Ellipse(4, 7, 12, 3, StreetPalette.Hex(0x8a5a2a));
        c.Ellipse(6, 7, 6, 2, StreetPalette.Hex(0xb07a3a));
        c.Rect(17, 11, 4, 2, mug.Dark);
        c.Rect(20, 11, 2, 6, mug.Dark);
        c.Rect(17, 16, 4, 2, mug.Dark);
        c.Rect(7, 13, 6, 3, StreetPalette.Hex(0x5a9a4a));
        c.Set(9, 14, StreetPalette.Hex(0x8aca6a));
        c.Rect(5, 9, 1, 8, mug.Glint);
        c.Rect(3, 20, 14, 1, mug.Deep);
        c.Rect(8, 2, 1, 3, StreetPalette.Hex(0xc8c4b8));
        c.Rect(11, 1, 1, 3, StreetPalette.Hex(0xc8c4b8));
        c.Rect(7, 4, 1, 1, StreetPalette.Hex(0xc8c4b8));
        c.Rect(12, 4, 1, 1, StreetPalette.Hex(0xc8c4b8));
        c.Rect(13, 6, 3, 2, StreetPalette.Hex(0xe8e4dc));
    }
}
