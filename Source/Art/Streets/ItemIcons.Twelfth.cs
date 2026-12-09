namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the twelfth wave of goods: branded twins of the plain pantry and medicine kinds; returns false for ids it does not know.
    private static bool TwelfthItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "harborbeans" => HarborBeansIcon,
            "orchardpeaches" => OrchardPeachesIcon,
            "springwater" => SpringWaterIcon,
            "fizzcola" => FizzColaIcon,
            "gingerale" => GingerAleIcon,
            "granolabar" => GranolaBarIcon,
            "chowdertin" => ChowderTinIcon,
            "beefstick" => BeefStickIcon,
            "pocketaid" => PocketAidIcon,
            "aspirin" => AspirinIcon,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void HarborBeansIcon(PixelCanvas c)
    {
        c.Rect(5, 5, 14, 16, StreetPalette.Hex(0xa8b0b8));
        c.Rect(5, 8, 14, 10, StreetPalette.Hex(0x2f6f9a));
        c.Rect(5, 8, 14, 2, StreetPalette.Hex(0x4f8fba));
        c.Rect(5, 16, 14, 2, StreetPalette.Hex(0x1f4f72));
        c.Rect(9, 11, 6, 3, StreetPalette.Hex(0xf2e6c8));
        c.Line(11, 11, 11, 14, StreetPalette.Hex(0x1f4f72), 1);
        c.Line(9, 12, 14, 12, StreetPalette.Hex(0x1f4f72), 1);
        c.Rect(5, 5, 14, 2, StreetPalette.Hex(0xd4dae0));
        c.Rect(5, 19, 14, 2, StreetPalette.Hex(0x7a828a));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void OrchardPeachesIcon(PixelCanvas c)
    {
        c.Rect(5, 6, 14, 15, StreetPalette.Hex(0xa8b0b8));
        c.Rect(5, 8, 14, 11, StreetPalette.Hex(0xf0b068));
        c.Rect(5, 8, 14, 2, StreetPalette.Hex(0xf8d098));
        c.Ellipse(8, 10, 8, 7, StreetPalette.Hex(0xe8784c));
        c.Ellipse(9, 10, 4, 3, StreetPalette.Hex(0xf4a070));
        c.Rect(11, 8, 3, 2, StreetPalette.Hex(0x4a8a3a));
        c.Rect(5, 6, 14, 2, StreetPalette.Hex(0xd4dae0));
        c.Rect(5, 19, 14, 2, StreetPalette.Hex(0x7a828a));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void SpringWaterIcon(PixelCanvas c)
    {
        c.Rect(9, 2, 6, 3, StreetPalette.Hex(0x3a8ac8));
        c.Rect(10, 5, 4, 2, StreetPalette.Hex(0xc8e4f0));
        c.Rect(5, 7, 14, 15, StreetPalette.Hex(0xc8e4f0));
        c.Rect(6, 10, 12, 11, StreetPalette.Hex(0x7ab8e0));
        c.Rect(7, 8, 2, 12, StreetPalette.Hex(0xeaf6fc));
        c.Polygon([new(9, 19), new(13, 12), new(17, 19)], StreetPalette.Hex(0xf2f6f8));
        c.Polygon([new(12, 15), new(13, 12), new(14, 15)], StreetPalette.Hex(0x3a6a9a));
        c.Rect(16, 11, 3, 4, StreetPalette.Hex(0x9ac8e0));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void FizzColaIcon(PixelCanvas c)
    {
        c.Rect(10, 1, 4, 3, StreetPalette.Hex(0xc8383c));
        c.Rect(10, 4, 4, 4, StreetPalette.Hex(0x4a2814));
        c.Rect(7, 8, 10, 14, StreetPalette.Hex(0x4a2814));
        c.Rect(7, 12, 10, 6, StreetPalette.Hex(0xc8383c));
        c.Polygon([new(7, 15), new(11, 13), new(14, 16), new(17, 14), new(17, 16), new(14, 18), new(11, 15), new(7, 17)], StreetPalette.Hex(0xf6f0e0));
        c.Rect(8, 9, 1, 11, StreetPalette.Hex(0x8a5a30));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void GingerAleIcon(PixelCanvas c)
    {
        c.Rect(7, 3, 10, 3, StreetPalette.Hex(0xc8cdd2));
        c.Rect(6, 6, 12, 15, StreetPalette.Hex(0x4a9a52));
        c.Rect(6, 6, 12, 2, StreetPalette.Hex(0x7aca82));
        c.Rect(6, 19, 12, 2, StreetPalette.Hex(0x2a6a32));
        c.Ellipse(8, 10, 8, 6, StreetPalette.Hex(0xe8c860));
        c.Rect(10, 11, 4, 1, StreetPalette.Hex(0x7a5a20));
        c.Rect(10, 13, 4, 1, StreetPalette.Hex(0x7a5a20));
        c.Rect(15, 2, 3, 2, StreetPalette.Hex(0x9aa0a8));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void GranolaBarIcon(PixelCanvas c)
    {
        c.Rect(2, 7, 20, 11, StreetPalette.Hex(0x5a8a3a));
        c.Rect(0, 9, 2, 7, StreetPalette.Hex(0x3a6a22));
        c.Rect(22, 9, 2, 7, StreetPalette.Hex(0x3a6a22));
        c.Rect(2, 7, 20, 2, StreetPalette.Hex(0x7aaa52));
        c.Rect(6, 10, 12, 5, StreetPalette.Hex(0xe8d8a0));
        for (int i = 0; i < 6; i++)
        {
            c.Set(7 + (i * 2), 11 + (i % 2), StreetPalette.Hex(0xa87a34));
            c.Set(8 + (i * 2), 13, StreetPalette.Hex(0x6a4a1e));
        }

        c.Rect(2, 16, 20, 2, StreetPalette.Hex(0x3a6a22));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void ChowderTinIcon(PixelCanvas c)
    {
        c.Rect(5, 5, 14, 16, StreetPalette.Hex(0xa8b0b8));
        c.Rect(5, 8, 14, 10, StreetPalette.Hex(0xf0e6c8));
        c.Rect(5, 8, 14, 1, StreetPalette.Hex(0xc8383c));
        c.Rect(5, 17, 14, 1, StreetPalette.Hex(0xc8383c));
        c.Ellipse(9, 10, 6, 6, StreetPalette.Hex(0x8aa8c0));
        c.Line(12, 10, 12, 15, StreetPalette.Hex(0x4a6a88), 1);
        c.Line(10, 11, 10, 14, StreetPalette.Hex(0x4a6a88), 1);
        c.Line(14, 11, 14, 14, StreetPalette.Hex(0x4a6a88), 1);
        c.Rect(5, 5, 14, 2, StreetPalette.Hex(0xd4dae0));
        c.Rect(5, 19, 14, 2, StreetPalette.Hex(0x7a828a));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void BeefStickIcon(PixelCanvas c)
    {
        c.Polygon([new(2, 17), new(5, 20), new(21, 8), new(18, 5)], StreetPalette.Hex(0xd8d2c8));
        c.Polygon([new(4, 17), new(6, 19), new(20, 8), new(18, 6)], StreetPalette.Hex(0x7a2a1a));
        c.Line(6, 17, 19, 7, StreetPalette.Hex(0xa8483a), 1);
        c.Rect(1, 18, 3, 3, StreetPalette.Hex(0xe8e2d8));
        c.Rect(20, 4, 3, 3, StreetPalette.Hex(0xe8e2d8));
        c.Set(10, 14, StreetPalette.Hex(0xe8c8a0));
        c.Set(14, 11, StreetPalette.Hex(0xe8c8a0));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void PocketAidIcon(PixelCanvas c)
    {
        c.Rect(3, 6, 18, 14, StreetPalette.Hex(0x8a98a8));
        c.Rect(3, 6, 18, 5, StreetPalette.Hex(0xc8d2dc));
        c.Rect(3, 10, 18, 1, StreetPalette.Hex(0x5a6878));
        c.Rect(10, 12, 4, 6, StreetPalette.Hex(0x3a9a52));
        c.Rect(8, 14, 8, 2, StreetPalette.Hex(0x3a9a52));
        c.Rect(10, 7, 4, 2, StreetPalette.Hex(0x5a6878));
        c.Rect(3, 18, 18, 2, StreetPalette.Hex(0x5a6878));
        c.Outline(StreetPalette.Hex(0x14161a));
    }

    private static void AspirinIcon(PixelCanvas c)
    {
        c.Rect(6, 3, 12, 4, StreetPalette.Hex(0x3a6ab8));
        c.Rect(6, 3, 12, 1, StreetPalette.Hex(0x6a9ae0));
        c.Rect(5, 7, 14, 14, StreetPalette.Hex(0xf2f2ee));
        c.Rect(5, 7, 14, 2, StreetPalette.Hex(0xc8ccd0));
        c.Rect(6, 11, 12, 6, StreetPalette.Hex(0x3a6ab8));
        c.Ellipse(9, 12, 6, 4, StreetPalette.Hex(0xf2f2ee));
        c.Line(9, 14, 14, 14, StreetPalette.Hex(0xa8acb0), 1);
        c.Rect(5, 19, 14, 2, StreetPalette.Hex(0xc8ccd0));
        c.Outline(StreetPalette.Hex(0x14161a));
    }
}
