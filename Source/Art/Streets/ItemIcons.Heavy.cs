namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item of the heavy projects; returns false for ids it does not know.
    private static bool Heavy(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "chainsaw" => Chainsaw,
            "bodyarmor" => BodyArmor,
            "riotgear" => RiotGear,
            "steelplate" => SteelPlate,
            "generatorpart" => GeneratorPart,
            "turretkit" => TurretKit,
            "railoil" => RailOil,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Chainsaw(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0xd0702a);
        StreetRamp steel = StreetRamp.Hex(0xa4acbc);
        c.Rect(3, 8, 10, 8, body.Mid);
        c.Rect(3, 8, 10, 2, body.Light);
        c.Rect(3, 15, 10, 1, body.Deep);
        c.Rect(5, 5, 6, 3, StreetPalette.Hex(0x2e2a30));
        c.Rect(2, 12, 3, 6, StreetPalette.Hex(0x2e2a30));
        c.Rect(12, 10, 9, 4, steel.Mid);
        c.Rect(12, 10, 9, 1, steel.Light);
        c.Rect(21, 11, 1, 2, steel.Dark);
        for (int x = 13; x < 21; x += 2)
        {
            c.Set(x, 9, steel.Deep);
            c.Set(x, 14, steel.Deep);
        }

        c.Rect(6, 10, 4, 2, body.Deep);
        c.Set(7, 6, StreetPalette.Hex(0xe8e4dc));
        c.Rect(3, 17, 8, 2, StreetPalette.Hex(0x2e2a30));
    }

    private static void BodyArmor(PixelCanvas c)
    {
        StreetRamp vest = StreetRamp.Hex(0x4a5a42);
        c.Polygon([new(6, 3), new(10, 6), new(14, 6), new(18, 3), new(21, 8), new(18, 11), new(18, 21), new(6, 21), new(6, 11), new(3, 8)], vest.Mid);
        c.Rect(8, 10, 8, 10, vest.Light);
        c.Rect(8, 10, 8, 1, vest.Glint);
        c.Rect(7, 14, 10, 1, vest.Deep);
        c.Rect(7, 18, 10, 1, vest.Deep);
        c.Rect(11, 7, 2, 14, vest.Deep);
        c.Rect(9, 12, 2, 2, vest.Dark);
        c.Rect(13, 12, 2, 2, vest.Dark);
    }

    private static void RiotGear(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x2a3446);
        StreetPaint.Cyl(c, 6, 2, 12, 8, shell);
        c.Rect(8, 6, 8, 3, StreetPalette.Hex(0x5e8ca0));
        c.Rect(9, 7, 4, 1, StreetPalette.Hex(0xcfe6ee));
        c.Polygon([new(4, 11), new(20, 11), new(21, 16), new(18, 22), new(6, 22), new(3, 16)], shell.Mid);
        c.Rect(5, 12, 14, 1, shell.Light);
        c.Rect(11, 11, 2, 11, shell.Deep);
        c.Rect(7, 16, 3, 3, shell.Dark);
        c.Rect(14, 16, 3, 3, shell.Dark);
    }

    private static void SteelPlate(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x9aa2b2);
        c.Polygon([new(5, 3), new(19, 3), new(20, 12), new(16, 20), new(12, 22), new(8, 20), new(4, 12)], steel.Mid);
        c.Polygon([new(7, 5), new(17, 5), new(18, 11), new(15, 18), new(12, 19), new(9, 18), new(6, 11)], steel.Light);
        c.Rect(11, 4, 2, 16, steel.Dark);
        c.Rect(6, 10, 12, 2, steel.Dark);
        foreach ((int x, int y) in new[] { (6, 5), (17, 5), (6, 11), (17, 11) })
        {
            c.Set(x, y, steel.Deep);
        }

        c.Rect(8, 6, 3, 1, steel.Glint);
    }

    private static void GeneratorPart(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x6a707e);
        StreetRamp copper = StreetRamp.Hex(0xc27a3a);
        c.Rect(3, 12, 18, 8, iron.Mid);
        c.Rect(3, 12, 18, 2, iron.Light);
        c.Rect(3, 19, 18, 1, iron.Deep);
        for (int x = 5; x < 20; x += 5)
        {
            c.Rect(x, 8, 4, 5, iron.Dark);
            c.Rect(x, 8, 4, 1, iron.Glint);
            c.Rect(x + 1, 6, 2, 2, StreetPalette.Hex(0xe8e4dc));
        }

        c.Rect(4, 15, 16, 2, copper.Mid);
        c.Rect(4, 15, 16, 1, copper.Light);
        c.Set(7, 18, iron.Deep);
        c.Set(17, 18, iron.Deep);
    }

    private static void TurretKit(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x5a6070);
        c.Rect(4, 17, 16, 4, steel.Dark);
        c.Rect(4, 17, 16, 1, steel.Light);
        c.Rect(8, 11, 8, 6, steel.Mid);
        c.Rect(8, 11, 8, 1, steel.Light);
        c.Rect(15, 12, 8, 3, StreetPalette.Hex(0x2e2a30));
        c.Rect(15, 12, 8, 1, steel.Glint);
        c.Rect(10, 8, 4, 3, StreetPalette.Hex(0x22242a));
        c.Set(11, 9, StreetPalette.RedLight);
        c.Rect(5, 19, 2, 1, StreetPalette.Hex(0x7ae04a));
        c.Set(3, 14, steel.Mid);
        c.Set(2, 15, steel.Dark);
    }

    private static void RailOil(PixelCanvas c)
    {
        StreetRamp can = StreetRamp.Hex(0x2e3a48);
        StreetPaint.Cyl(c, 6, 8, 12, 13, can);
        c.Rect(6, 12, 12, 4, StreetPalette.Hex(0xe0c030));
        c.Rect(7, 13, 10, 1, StreetPalette.Hex(0x22222a));
        c.Rect(9, 5, 6, 3, StreetPalette.Hex(0x6a6a74));
        c.Rect(10, 3, 4, 2, StreetPalette.Hex(0xb8bcc8));
        c.Rect(15, 4, 5, 1, StreetPalette.Hex(0x6a6a74));
        c.Rect(19, 4, 1, 4, StreetPalette.Hex(0x1a1a20));
        c.Rect(19, 8, 1, 2, StreetPalette.Hex(0x1a1a20));
        c.Rect(6, 8, 12, 1, can.Glint);
    }
}
