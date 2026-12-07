namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of a firearm, ammunition or worn armor; returns false for ids it does not know.
    private static bool CombatItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "crossbow" => Crossbow,
            "pistol" => Pistol,
            "revolver" => Revolver,
            "huntingrifle" => HuntingRifle,
            "shotgun" => Shotgun,
            "assaultrifle" => AssaultRifle,
            "bolt" => Bolts,
            "ammo_9mm" => Rounds9mm,
            "ammo_shell" => Shells,
            "ammo_rifle" => RifleRounds,
            "bikehelmet" => BikeHelmet,
            "hockeymask" => HockeyMask,
            "riothelmet" => RiotHelmet,
            "leatherjacket" => LeatherJacket,
            "motojacket" => MotoJacket,
            "platecarrier" => PlateCarrier,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Crossbow(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5a32);
        StreetRamp steel = StreetRamp.Hex(0x5a6070);
        c.Polygon([new(2, 12), new(18, 11), new(18, 14), new(4, 15)], wood.Mid);
        c.Rect(3, 12, 14, 1, wood.Light);
        c.Rect(2, 14, 3, 3, wood.Dark);
        c.Line(16, 4, 20, 12, steel.Mid, 2);
        c.Line(20, 12, 16, 20, steel.Mid, 2);
        c.Line(16, 4, 9, 12, StreetPalette.Hex(0xd8d0b8));
        c.Line(9, 12, 16, 20, StreetPalette.Hex(0xd8d0b8));
        c.Rect(8, 11, 12, 1, StreetPalette.Hex(0xc8ccd4));
        c.Set(20, 11, StreetPalette.Hex(0xeef0f4));
        c.Rect(15, 13, 2, 2, steel.Dark);
        c.Set(6, 12, wood.Glint);
    }

    private static void Pistol(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x6a7080);
        StreetRamp grip = StreetRamp.Hex(0x2e2a30);
        c.Rect(4, 7, 16, 4, steel.Mid);
        c.Rect(4, 7, 16, 1, steel.Light);
        c.Rect(4, 10, 16, 1, steel.Dark);
        c.Rect(19, 8, 2, 2, steel.Deep);
        c.Polygon([new(5, 11), new(11, 11), new(10, 20), new(6, 20)], grip.Mid);
        c.Rect(6, 12, 1, 7, grip.Light);
        c.Rect(11, 11, 4, 1, steel.Dark);
        c.Rect(14, 11, 1, 3, steel.Dark);
        c.Rect(11, 14, 4, 1, steel.Dark);
        c.Set(5, 6, steel.Deep);
        c.Set(19, 6, steel.Deep);
        c.Set(8, 8, steel.Glint);
        c.Set(9, 8, steel.Glint);
    }

    private static void Revolver(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x7a808e);
        StreetRamp wood = StreetRamp.Hex(0x7a4a2a);
        c.Rect(11, 7, 11, 3, steel.Mid);
        c.Rect(11, 7, 11, 1, steel.Glint);
        c.Rect(7, 6, 5, 6, steel.Dark);
        c.Rect(8, 7, 3, 4, steel.Mid);
        c.Set(9, 8, steel.Deep);
        c.Set(9, 10, steel.Deep);
        c.Polygon([new(4, 11), new(9, 11), new(8, 20), new(3, 19)], wood.Mid);
        c.Rect(5, 12, 1, 6, wood.Light);
        c.Rect(3, 8, 3, 3, steel.Dark);
        c.Set(3, 7, steel.Deep);
        c.Rect(9, 12, 3, 1, steel.Dark);
        c.Rect(11, 12, 1, 3, steel.Dark);
        c.Rect(9, 14, 3, 1, steel.Dark);
        c.Set(21, 6, steel.Deep);
    }

    private static void HuntingRifle(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a6a3a);
        StreetRamp steel = StreetRamp.Hex(0x4a505c);
        c.Polygon([new(1, 13), new(9, 11), new(9, 15), new(2, 18)], wood.Mid);
        c.Rect(2, 14, 6, 1, wood.Light);
        c.Rect(9, 11, 5, 3, steel.Mid);
        c.Rect(14, 11, 9, 2, steel.Dark);
        c.Rect(14, 11, 9, 1, steel.Light);
        c.Rect(13, 13, 5, 2, wood.Dark);
        c.Rect(10, 7, 7, 3, StreetPalette.Hex(0x23232a));
        c.Rect(10, 7, 7, 1, StreetPalette.Hex(0x5a5a68));
        c.Rect(12, 9, 3, 2, steel.Deep);
        c.Set(10, 8, StreetPalette.Hex(0xcfe6ee));
        c.Rect(10, 15, 3, 1, steel.Dark);
        c.Set(22, 10, steel.Deep);
    }

    private static void Shotgun(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5530);
        StreetRamp steel = StreetRamp.Hex(0x8a909c);
        c.Polygon([new(1, 11), new(8, 10), new(8, 14), new(2, 17)], wood.Mid);
        c.Rect(2, 12, 5, 1, wood.Light);
        c.Rect(8, 9, 5, 4, steel.Dark);
        c.Rect(8, 9, 5, 1, steel.Light);
        c.Rect(13, 9, 10, 2, steel.Mid);
        c.Rect(13, 9, 10, 1, steel.Glint);
        c.Rect(13, 11, 10, 1, steel.Dark);
        c.Rect(14, 12, 6, 3, wood.Mid);
        c.Rect(14, 12, 6, 1, wood.Light);
        c.Rect(15, 14, 4, 1, wood.Deep);
        c.Rect(9, 13, 3, 1, steel.Deep);
        c.Set(22, 8, steel.Deep);
    }

    private static void AssaultRifle(PixelCanvas c)
    {
        StreetRamp black = StreetRamp.Hex(0x35373f);
        StreetRamp steel = StreetRamp.Hex(0x5a6070);
        c.Polygon([new(1, 10), new(7, 9), new(7, 13), new(2, 14)], black.Dark);
        c.Rect(7, 8, 9, 5, black.Mid);
        c.Rect(7, 8, 9, 1, black.Light);
        c.Rect(16, 9, 6, 2, black.Dark);
        c.Rect(22, 9, 2, 1, steel.Light);
        c.Rect(16, 11, 5, 2, black.Light);
        c.Polygon([new(10, 13), new(14, 13), new(15, 20), new(11, 20)], steel.Dark);
        c.Rect(11, 14, 1, 5, steel.Mid);
        c.Rect(7, 13, 3, 6, black.Dark);
        c.Rect(8, 6, 3, 2, black.Light);
        c.Rect(19, 7, 2, 2, black.Light);
        c.Set(9, 9, black.Glint);
        c.Set(10, 9, black.Glint);
    }

    private static void Bolts(PixelCanvas c)
    {
        StreetRamp shaft = StreetRamp.Hex(0xb8975a);
        StreetRamp steel = StreetRamp.Hex(0xa8aebc);
        foreach (int shift in new[] { 0, 4 })
        {
            c.Line(3 + shift, 18 - shift, 17 + shift, 4 - shift + 1, shaft.Mid, 1);
            c.Polygon([new(16 + shift, 6 - shift + 1), new(20 + shift, 2 - shift + 1), new(20 + shift, 6 - shift + 1)], steel.Mid);
            c.Line(2 + shift, 19 - shift, 5 + shift, 20 - shift, StreetPalette.Hex(0xc85a3a), 2);
        }

        c.Set(8, 12, shaft.Glint);
        c.Set(13, 8, steel.Glint);
    }

    private static void Rounds9mm(PixelCanvas c)
    {
        StreetRamp box = StreetRamp.Hex(0xa88a52);
        StreetRamp brass = StreetRamp.Hex(0xd8aa40);
        c.Rect(3, 12, 18, 9, box.Mid);
        c.Rect(3, 12, 18, 2, box.Light);
        c.Rect(3, 20, 18, 1, box.Deep);
        c.Rect(7, 15, 10, 3, StreetPalette.Hex(0xe8e4dc));
        c.Rect(8, 16, 8, 1, StreetPalette.Hex(0x3a3a44));
        foreach (int x in new[] { 5, 10, 15 })
        {
            c.Rect(x, 5, 3, 7, brass.Mid);
            c.Rect(x, 5, 1, 7, brass.Light);
            c.Rect(x, 4, 3, 2, StreetPalette.Hex(0xb06a38));
            c.Set(x + 1, 3, StreetPalette.Hex(0xb06a38));
        }
    }

    private static void Shells(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xc03a30);
        StreetRamp brass = StreetRamp.Hex(0xd8aa40);
        foreach (int x in new[] { 3, 9, 15 })
        {
            c.Rect(x, 5, 5, 12, red.Mid);
            c.Rect(x, 5, 1, 12, red.Light);
            c.Rect(x + 4, 5, 1, 12, red.Dark);
            c.Rect(x, 14, 5, 5, brass.Mid);
            c.Rect(x, 14, 5, 1, brass.Light);
            c.Rect(x, 18, 5, 1, brass.Dark);
            c.Rect(x, 4, 5, 1, red.Deep);
            c.Rect(x + 2, 16, 1, 1, brass.Deep);
        }
    }

    private static void RifleRounds(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0xd0a040);
        StreetRamp copper = StreetRamp.Hex(0xb0602c);
        foreach (int x in new[] { 3, 9, 15 })
        {
            c.Rect(x, 10, 4, 10, brass.Mid);
            c.Rect(x, 10, 1, 10, brass.Light);
            c.Rect(x + 3, 10, 1, 10, brass.Dark);
            c.Polygon([new(x, 10), new(x + 4, 10), new(x + 3, 6), new(x + 1, 4)], copper.Mid);
            c.Set(x + 1, 6, copper.Glint);
            c.Rect(x, 19, 4, 1, brass.Deep);
            c.Rect(x + 1, 17, 2, 1, brass.Deep);
        }
    }

    private static void BikeHelmet(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x3a8ac8);
        c.Polygon([new(3, 15), new(4, 10), new(8, 5), new(16, 5), new(20, 10), new(21, 15)], shell.Mid);
        c.Rect(7, 6, 9, 1, shell.Glint);
        c.Rect(5, 9, 2, 1, shell.Light);
        foreach (int x in new[] { 8, 12, 16 })
        {
            c.Rect(x, 8, 2, 5, shell.Deep);
        }

        c.Rect(3, 14, 18, 2, shell.Dark);
        c.Rect(14, 14, 8, 2, StreetPalette.Hex(0x23323e));
        c.Rect(7, 16, 1, 5, StreetPalette.Hex(0x2e2a30));
        c.Rect(16, 16, 1, 5, StreetPalette.Hex(0x2e2a30));
        c.Rect(10, 19, 4, 2, StreetPalette.Hex(0xc8c0a8));
    }

    private static void HockeyMask(PixelCanvas c)
    {
        StreetRamp white = StreetRamp.Hex(0xe8e4d8);
        c.Ellipse(5, 2, 14, 19, white.Mid);
        c.Rect(6, 5, 12, 1, white.Glint);
        c.Rect(7, 8, 4, 3, StreetPalette.Hex(0x23232a));
        c.Rect(13, 8, 4, 3, StreetPalette.Hex(0x23232a));
        c.Rect(11, 11, 2, 3, white.Deep);
        foreach (int y in new[] { 14, 16, 18 })
        {
            c.Rect(8, y, 2, 1, StreetPalette.Hex(0x23232a));
            c.Rect(11, y, 2, 1, StreetPalette.Hex(0x23232a));
            c.Rect(14, y, 2, 1, StreetPalette.Hex(0x23232a));
        }

        c.Rect(9, 4, 1, 3, StreetPalette.Hex(0xc03a30));
        c.Rect(14, 4, 1, 3, StreetPalette.Hex(0xc03a30));
        c.Rect(17, 9, 1, 8, white.Dark);
    }

    private static void RiotHelmet(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x2a3446);
        c.Polygon([new(3, 14), new(4, 8), new(8, 3), new(16, 3), new(20, 8), new(21, 14), new(19, 21), new(5, 21)], shell.Mid);
        c.Rect(7, 4, 9, 1, shell.Glint);
        c.Rect(5, 8, 2, 1, shell.Light);
        c.Rect(5, 10, 14, 6, StreetPalette.Hex(0x5e8ca0));
        c.Rect(6, 11, 6, 1, StreetPalette.Hex(0xcfe6ee));
        c.Rect(5, 15, 14, 1, StreetPalette.Hex(0x2e5060));
        c.Rect(4, 17, 16, 4, shell.Dark);
        c.Rect(10, 17, 4, 4, shell.Deep);
    }

    private static void LeatherJacket(PixelCanvas c)
    {
        StreetRamp leather = StreetRamp.Hex(0x7a4a2a);
        c.Polygon([new(7, 3), new(10, 5), new(14, 5), new(17, 3), new(22, 9), new(20, 19), new(17, 19), new(17, 12), new(17, 21), new(7, 21), new(7, 12), new(7, 19), new(4, 19), new(2, 9)], leather.Mid);
        c.Rect(8, 6, 8, 15, leather.Mid);
        c.Rect(11, 5, 2, 16, leather.Deep);
        c.Polygon([new(8, 3), new(12, 7), new(10, 8)], leather.Light);
        c.Polygon([new(16, 3), new(12, 7), new(14, 8)], leather.Light);
        c.Rect(9, 9, 1, 8, leather.Light);
        c.Rect(14, 9, 1, 8, leather.Dark);
        c.Rect(3, 10, 1, 8, leather.Dark);
        c.Rect(20, 10, 1, 8, leather.Dark);
        c.Set(9, 14, StreetPalette.Hex(0xc8c0a8));
        c.Set(14, 14, StreetPalette.Hex(0xc8c0a8));
        c.Rect(5, 18, 2, 1, leather.Deep);
        c.Rect(17, 18, 2, 1, leather.Deep);
    }

    private static void MotoJacket(PixelCanvas c)
    {
        StreetRamp shell = StreetRamp.Hex(0x2e2e36);
        StreetRamp stripe = StreetRamp.Hex(0xc83a30);
        c.Polygon([new(7, 3), new(10, 5), new(14, 5), new(17, 3), new(22, 8), new(20, 19), new(17, 19), new(17, 21), new(7, 21), new(7, 19), new(4, 19), new(2, 8)], shell.Mid);
        c.Rect(5, 5, 4, 3, shell.Light);
        c.Rect(15, 5, 4, 3, shell.Light);
        c.Rect(11, 5, 2, 16, shell.Deep);
        c.Rect(3, 11, 4, 2, stripe.Mid);
        c.Rect(17, 11, 4, 2, stripe.Mid);
        c.Rect(8, 12, 3, 2, stripe.Mid);
        c.Rect(13, 12, 3, 2, stripe.Mid);
        c.Rect(8, 16, 3, 1, shell.Dark);
        c.Rect(13, 16, 3, 1, shell.Dark);
        c.Set(10, 5, StreetPalette.Hex(0xc8ccd4));
        c.Set(13, 5, StreetPalette.Hex(0xc8ccd4));
        c.Rect(8, 20, 8, 1, stripe.Dark);
    }

    private static void PlateCarrier(PixelCanvas c)
    {
        StreetRamp sand = StreetRamp.Hex(0x8a7a52);
        StreetRamp plate = StreetRamp.Hex(0x3a3e46);
        c.Polygon([new(6, 3), new(10, 6), new(14, 6), new(18, 3), new(20, 7), new(18, 10), new(18, 21), new(6, 21), new(6, 10), new(4, 7)], sand.Mid);
        c.Rect(8, 8, 8, 8, plate.Mid);
        c.Rect(8, 8, 8, 1, plate.Light);
        c.Rect(8, 15, 8, 1, plate.Deep);
        c.Rect(7, 17, 4, 3, sand.Dark);
        c.Rect(13, 17, 4, 3, sand.Dark);
        c.Rect(7, 17, 4, 1, sand.Light);
        c.Rect(13, 17, 4, 1, sand.Light);
        c.Rect(11, 6, 2, 2, sand.Deep);
        c.Rect(5, 11, 2, 1, sand.Deep);
        c.Rect(17, 11, 2, 1, sand.Deep);
        c.Set(10, 12, plate.Glint);
    }
}
