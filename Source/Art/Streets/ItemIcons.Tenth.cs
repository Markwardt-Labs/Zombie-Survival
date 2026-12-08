namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the tenth wave of goods: a jar of jam, a jar of pickles, ginger snaps, a cordial, a stick of chalk and a signal mirror; returns false for ids it does not know.
    private static bool TenthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "jamjar" => JamJarIcon,
            "picklejar" => PickleJarIcon,
            "gingersnaps" => GingerSnapsIcon,
            "cordial" => CordialIcon,
            "chalk" => ChalkIcon,
            "signalmirror" => SignalMirrorIcon,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void JamJarIcon(PixelCanvas c)
    {
        StreetRamp jam = StreetRamp.Hex(0x7a1f55);
        c.Rect(5, 8, 14, 13, StreetPalette.Hex(0xe4eef0));
        c.Rect(6, 10, 12, 10, jam.Mid);
        c.Rect(6, 10, 12, 2, jam.Dark);
        c.Rect(8, 13, 2, 5, jam.Light);
        c.Rect(4, 4, 16, 5, StreetPalette.Hex(0xd9c27a));
        c.Polygon([new(3, 8), new(21, 8), new(19, 10), new(5, 10)], StreetPalette.Hex(0xc8383c));
        c.Line(3, 8, 21, 8, StreetPalette.Hex(0x8a2226), 1);
        c.Rect(10, 14, 5, 4, StreetPalette.Hex(0xf2e6c8));
        c.Set(13, 15, jam.Dark);
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void PickleJarIcon(PixelCanvas c)
    {
        StreetRamp green = StreetRamp.Hex(0x5f9a3a);
        c.Rect(6, 4, 12, 3, StreetPalette.Hex(0x9aa0a8));
        c.Rect(5, 7, 14, 15, StreetPalette.Hex(0xcfe6d6));
        c.Rect(6, 8, 12, 13, StreetPalette.Hex(0xb8d890));
        c.Ellipse(7, 9, 4, 10, green.Mid);
        c.Ellipse(12, 11, 4, 9, green.Dark);
        c.Line(8, 10, 8, 17, green.Light, 1);
        c.Line(13, 12, 13, 18, green.Glint, 1);
        c.Rect(7, 15, 10, 1, StreetPalette.Hex(0xe8f4e0));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void GingerSnapsIcon(PixelCanvas c)
    {
        StreetRamp biscuit = StreetRamp.Hex(0xb06a2a);
        c.Rect(2, 12, 20, 9, StreetPalette.Hex(0xe8dcc0));
        c.Rect(2, 12, 20, 2, StreetPalette.Hex(0xc8b890));
        c.Ellipse(3, 6, 8, 7, biscuit.Mid);
        c.Ellipse(11, 4, 8, 7, biscuit.Light);
        c.Ellipse(8, 8, 8, 7, biscuit.Dark);
        c.Set(6, 8, biscuit.Glint);
        c.Set(14, 6, biscuit.Glint);
        c.Set(11, 11, biscuit.Glint);
        c.Line(4, 17, 19, 17, StreetPalette.Hex(0xb04a2a), 1);
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void CordialIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xe6d880);
        c.Rect(10, 1, 4, 4, StreetPalette.Hex(0x8a5a2a));
        c.Rect(9, 5, 6, 4, StreetPalette.Hex(0xd8ecf0));
        c.Polygon([new(9, 8), new(15, 8), new(20, 14), new(20, 22), new(4, 22), new(4, 14)], StreetPalette.Hex(0xd8ecf0));
        c.Polygon([new(10, 11), new(14, 11), new(18, 15), new(18, 21), new(6, 21), new(6, 15)], glass.Mid);
        c.Line(7, 16, 7, 20, glass.Light, 1);
        c.Rect(5, 17, 14, 3, glass.Dark);
        c.Ellipse(11, 14, 3, 3, StreetPalette.Hex(0xfff4c0));
        c.Set(12, 15, glass.Glint);
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void ChalkIcon(PixelCanvas c)
    {
        c.Polygon([new(3, 17), new(16, 4), new(20, 8), new(7, 21)], StreetPalette.Hex(0xf2f0e6));
        c.Line(4, 17, 16, 5, StreetPalette.Hex(0xffffff), 1);
        c.Line(8, 21, 20, 9, StreetPalette.Hex(0xc4c0b0), 1);
        c.Polygon([new(3, 17), new(7, 21), new(4, 22), new(2, 19)], StreetPalette.Hex(0xd8d4c4));
        c.Line(14, 20, 22, 20, StreetPalette.Hex(0xe8e8e0), 1);
        c.Line(16, 22, 21, 22, StreetPalette.Hex(0xd8d8d0), 1);
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void SignalMirrorIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb8c4d8);
        c.Rect(3, 3, 18, 18, StreetPalette.Hex(0x5a5e68));
        c.Rect(4, 4, 16, 16, steel.Mid);
        c.Polygon([new(5, 5), new(12, 5), new(5, 12)], steel.Glint);
        c.Line(6, 19, 19, 6, steel.Light, 1);
        c.Ellipse(10, 10, 4, 4, StreetPalette.Hex(0x1a1c22));
        c.Rect(11, 11, 2, 2, StreetPalette.Hex(0xffe9a0));
        c.Line(20, 3, 23, 0, StreetPalette.Hex(0xffe28a), 1);
        c.Line(21, 5, 23, 4, StreetPalette.Hex(0xffe28a), 1);
        c.Outline(StreetPalette.Hex(0x14161a));
    }
}
