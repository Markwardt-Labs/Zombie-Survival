namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the thirteenth wave; returns false for ids it does not know.
    private static bool ThirteenthItem(PixelCanvas c, string itemId)
    {
        switch (itemId)
        {
            case "pipebomb":
                PipeBomb(c);
                return true;
            case "nailgun":
                NailGun(c);
                return true;
            default:
                return false;
        }
    }

    private static void PipeBomb(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x6a707c);
        Beam(c, 2, 16, -4, 3, -4, 3, steel);
        Beam(c, 1, 4, -5, 4, -5, 4, StreetPalette.Iron);
        Beam(c, 14, 17, -5, 4, -5, 4, StreetPalette.Iron);
        Beam(c, 8, 10, -4, 3, -4, 3, StreetRamp.Hex(0xb8403a));
        c.Line(17, 7, 20, 5, StreetPalette.Hex(0xd8c490));
        c.Line(20, 5, 20, 3, StreetPalette.Hex(0xd8c490));
        c.Set(20, 2, StreetPalette.Hex(0xfff4c0));
        c.Set(21, 1, StreetPalette.Hex(0xffa028));
        c.Set(19, 1, StreetPalette.Hex(0xffa028));
        c.Set(22, 3, StreetPalette.Hex(0xffd860));
    }

    private static void NailGun(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0xd8a028);
        StreetPaint.Slab(c, 4, 5, 15, 8, body);
        c.Rect(19, 7, 3, 4, StreetPalette.Iron.Light);
        c.Rect(22, 8, 1, 2, StreetPalette.Steel.Glint);
        c.Polygon([new(5, 13), new(10, 13), new(8, 22), new(3, 22)], StreetPalette.Hex(0x2e2a34));
        c.Line(12, 14, 20, 19, StreetPalette.Iron.Mid, 3);
        for (int i = 0; i < 4; i++)
        {
            c.Set(13 + (i * 2), 13 + i, StreetPalette.Steel.Glint);
        }

        c.Rect(7, 7, 7, 2, StreetPalette.Hex(0x2e2a34));
        c.Set(5, 6, body.Glint);
    }
}
