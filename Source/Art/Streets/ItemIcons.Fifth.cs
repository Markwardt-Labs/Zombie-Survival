namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the fifth round: seven melee weapons, a sling and its stones, darts, a net and four armor pieces; returns false for ids it does not know.
    private static bool FifthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "billhook" => Billhook,
            "warpick" => WarPick,
            "stunprod" => StunProd,
            "boarspear" => BoarSpear,
            "sap" => LeadSap,
            "falchion" => Falchion,
            "fellingaxe" => FellingAxe,
            "slingshot" => Sling,
            "slingstone" => SlingStones,
            "darts" => Darts,
            "castnet" => CastNet,
            "quiltedcoat" => QuiltedCoat,
            "weldingmask" => WeldingMask,
            "scrapcuirass" => ScrapCuirass,
            "firecoat" => FireCoat,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Billhook(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x7a5030);
        StreetRamp steel = StreetRamp.Hex(0xa6aebc);
        c.Line(3, 21, 14, 10, wood.Mid, 2);
        c.Polygon([new(12, 11), new(17, 6), new(21, 3), new(22, 7), new(19, 12), new(15, 14)], steel.Mid);
        c.Line(17, 6, 21, 3, steel.Light, 1);
        c.Line(15, 14, 19, 12, steel.Dark, 1);
        c.Set(22, 7, steel.Deep);
        c.Set(23, 9, steel.Deep);
        c.Set(21, 4, steel.Glint);
        c.Set(5, 19, wood.Deep);
    }

    private static void WarPick(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x6a4a2c);
        StreetRamp iron = StreetRamp.Hex(0x5c6470);
        c.Line(3, 21, 15, 9, wood.Mid, 2);
        c.Line(9, 3, 21, 15, iron.Mid, 3);
        c.Line(8, 2, 6, 0, iron.Dark, 1);
        c.Line(22, 16, 23, 17, iron.Dark, 1);
        c.Line(11, 4, 18, 11, iron.Light, 1);
        c.Set(12, 11, iron.Glint);
        c.Set(5, 19, wood.Deep);
    }

    private static void StunProd(PixelCanvas c)
    {
        StreetRamp grip = StreetRamp.Hex(0xe0a020);
        StreetRamp steel = StreetRamp.Hex(0x8a929c);
        c.Line(3, 21, 12, 12, grip.Mid, 3);
        c.Line(12, 12, 17, 7, steel.Mid, 2);
        c.Line(17, 7, 20, 4, steel.Light, 1);
        c.Line(18, 8, 21, 5, steel.Light, 1);
        Color spark = StreetPalette.Hex(0xfff070);
        c.Set(21, 2, spark);
        c.Set(22, 5, spark);
        c.Set(19, 2, spark);
        c.Set(23, 3, spark);
        c.Set(9, 15, grip.Glint);
    }

    private static void BoarSpear(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a7040);
        StreetRamp steel = StreetRamp.Hex(0xb8c0cc);
        c.Line(1, 22, 17, 6, wood.Mid, 1);
        c.Polygon([new(16, 7), new(19, 1), new(22, 3), new(23, 7), new(19, 8)], steel.Mid);
        c.Line(19, 1, 22, 7, steel.Light, 1);
        c.Line(13, 10, 19, 16, wood.Dark, 1);
        c.Line(12, 9, 18, 15, wood.Deep, 1);
        c.Set(21, 3, steel.Glint);
    }

    private static void LeadSap(PixelCanvas c)
    {
        StreetRamp sock = StreetRamp.Hex(0x7a6a5a);
        StreetRamp cord = StreetRamp.Hex(0x3a2a22);

        // A ribbed cuff in the hand, a knotted neck and a toe sagging with shot.
        Beam(c, 0, 8, -2, 2, -1, 1, sock);
        Beam(c, 0.5f, 1, -2, 2, -2, 2, StreetRamp.Of(sock.Light));
        Beam(c, 2.5f, 3, -2, 2, -2, 2, StreetRamp.Of(sock.Light));
        Beam(c, 8, 11, -1, 1, -5, 6, sock);
        Beam(c, 11, 15, -5, 6, -6, 7, sock);
        Beam(c, 15, 18, -6, 7, -2, 3, sock);
        Beam(c, 7.5f, 8.5f, -2, 2, -2, 2, cord);
        c.Set(13, 7, sock.Glint);
        c.Set(15, 6, sock.Glint);
        c.Set(17, 10, sock.Deep);
        c.Set(14, 11, sock.Deep);
    }

    private static void Falchion(PixelCanvas c)
    {
        StreetRamp grip = StreetRamp.Hex(0x3c2e24);
        StreetRamp steel = StreetRamp.Hex(0xc2c8d2);
        c.Line(2, 21, 8, 15, grip.Mid, 2);
        c.Line(7, 13, 11, 17, steel.Dark, 2);
        c.Polygon([new(10, 14), new(13, 17), new(22, 9), new(23, 3), new(20, 4)], steel.Mid);
        c.Line(12, 14, 21, 4, steel.Light, 1);
        c.Line(14, 17, 22, 10, steel.Dark, 1);
        c.Set(22, 4, steel.Glint);
    }

    private static void FellingAxe(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa87848);
        StreetRamp steel = StreetRamp.Hex(0x7c8694);
        c.Line(3, 21, 17, 7, wood.Mid, 2);
        c.Polygon([new(13, 3), new(22, 2), new(23, 10), new(17, 12), new(15, 8)], steel.Mid);
        c.Line(22, 2, 23, 10, steel.Glint, 1);
        c.Line(13, 3, 15, 8, steel.Dark, 1);
        c.Line(16, 11, 21, 10, steel.Deep, 1);
        c.Set(5, 19, wood.Deep);
    }

    private static void Sling(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5a2e);
        Color band = StreetPalette.Hex(0xb04030);
        c.Line(12, 22, 12, 12, wood.Mid, 3);
        c.Line(12, 12, 5, 3, wood.Mid, 2);
        c.Line(12, 12, 19, 3, wood.Mid, 2);
        c.Line(5, 3, 12, 8, band, 1);
        c.Line(19, 3, 12, 8, band, 1);
        c.Ellipse(10, 7, 5, 4, StreetPalette.Hex(0x8a8f98));
        c.Set(11, 15, wood.Light);
        c.Set(12, 20, wood.Deep);
    }

    private static void SlingStones(PixelCanvas c)
    {
        StreetRamp stone = StreetRamp.Hex(0x9a9a94);
        c.Ellipse(3, 10, 8, 7, stone.Mid);
        c.Ellipse(11, 5, 8, 7, stone.Light);
        c.Ellipse(12, 13, 9, 7, stone.Dark);
        c.Ellipse(5, 16, 7, 5, stone.Mid);
        c.Set(5, 11, stone.Glint);
        c.Set(13, 6, stone.Glint);
        c.Set(14, 14, stone.Light);
        c.Set(19, 16, stone.Deep);
    }

    private static void Darts(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xc4c8d0);
        Color flight = StreetPalette.Hex(0xd04a3a);
        Color flightB = StreetPalette.Hex(0x3a8ad0);
        c.Line(4, 19, 14, 9, steel.Mid, 1);
        c.Line(8, 21, 18, 11, steel.Mid, 1);
        c.Line(2, 15, 12, 5, steel.Mid, 1);
        c.Rect(2, 18, 3, 3, flight);
        c.Rect(6, 20, 3, 3, flightB);
        c.Rect(0, 14, 3, 3, flight);
        c.Set(15, 8, steel.Glint);
        c.Set(19, 10, steel.Glint);
        c.Set(13, 4, steel.Glint);
    }

    private static void CastNet(PixelCanvas c)
    {
        StreetRamp rope = StreetRamp.Hex(0xc8b080);
        c.Polygon([new(3, 6), new(12, 2), new(21, 6), new(22, 16), new(12, 21), new(2, 16)], rope.Dark);
        for (int i = 0; i < 6; i++)
        {
            c.Line(3 + (i * 4), 4, 1 + (i * 4), 20, rope.Light, 1);
            c.Line(2, 5 + (i * 3), 22, 8 + (i * 3), rope.Light, 1);
        }

        c.Set(3, 6, rope.Deep);
        c.Set(21, 6, rope.Deep);
        c.Set(12, 21, rope.Deep);
        c.Set(2, 16, rope.Deep);
    }

    private static void QuiltedCoat(PixelCanvas c)
    {
        StreetRamp coat = StreetRamp.Hex(0x4a7a8a);
        c.Polygon([new(8, 3), new(16, 3), new(21, 8), new(20, 21), new(4, 21), new(3, 8)], coat.Mid);
        c.Rect(11, 3, 2, 18, coat.Dark);
        for (int y = 7; y <= 19; y += 4)
        {
            c.Line(4, y, 10, y, coat.Light, 1);
            c.Line(14, y, 20, y, coat.Light, 1);
        }

        c.Set(12, 8, coat.Glint);
        c.Set(12, 13, coat.Glint);
        c.Set(12, 18, coat.Glint);
    }

    private static void WeldingMask(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x6a727e);
        c.Ellipse(3, 2, 18, 18, steel.Mid);
        c.Rect(3, 10, 18, 11, steel.Dark);
        c.Rect(5, 11, 14, 5, StreetPalette.Hex(0x15171c));
        c.Rect(6, 12, 5, 1, StreetPalette.Hex(0x4a6a8a));
        c.Rect(7, 4, 6, 2, steel.Light);
        c.Set(8, 3, steel.Glint);
        c.Set(4, 19, steel.Deep);
        c.Set(19, 19, steel.Deep);
    }

    private static void ScrapCuirass(PixelCanvas c)
    {
        StreetRamp plate = StreetRamp.Hex(0x7a6a5c);
        StreetRamp patch = StreetRamp.Hex(0x9a8670);
        c.Polygon([new(7, 2), new(17, 2), new(21, 7), new(19, 21), new(5, 21), new(3, 7)], plate.Mid);
        c.Rect(6, 7, 6, 6, patch.Mid);
        c.Rect(13, 12, 6, 7, patch.Dark);
        c.Line(12, 3, 12, 21, plate.Deep, 1);
        foreach (Vector2I rivet in new Vector2I[] { new(7, 8), new(10, 8), new(7, 11), new(10, 11), new(14, 13), new(17, 13), new(14, 17), new(17, 17) })
        {
            c.Set(rivet.X, rivet.Y, plate.Glint);
        }

        c.Set(9, 4, plate.Light);
    }

    private static void FireCoat(PixelCanvas c)
    {
        StreetRamp canvas = StreetRamp.Hex(0xc9a030);
        Color band = StreetPalette.Hex(0xdadde0);
        c.Polygon([new(8, 3), new(16, 3), new(22, 9), new(20, 22), new(4, 22), new(2, 9)], canvas.Mid);
        c.Rect(11, 3, 2, 19, canvas.Dark);
        c.Rect(3, 12, 18, 2, band);
        c.Rect(4, 18, 16, 2, band);
        c.Rect(3, 7, 4, 2, band);
        c.Rect(17, 7, 4, 2, band);
        c.Set(12, 6, canvas.Glint);
        c.Set(9, 5, canvas.Light);
    }
}
