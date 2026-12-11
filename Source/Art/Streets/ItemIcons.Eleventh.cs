namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icons of the eleventh wave of goods; returns false for ids it does not know.
    private static bool EleventhItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "honeycomb" => HoneycombIcon,
            "driedapples" => DriedApplesIcon,
            "pickledeggs" => PickledEggsIcon,
            "hardcandy" => HardCandyIcon,
            "sardines" => SardinesIcon,
            "almonds" => AlmondsIcon,
            "eyewash" => EyewashIcon,
            "lipsalve" => LipSalveIcon,
            "mintoil" => MintOilIcon,
            "twinespool" => TwineIcon,
            "beeswax" => BeeswaxIcon,
            "buttons" => ButtonsIcon,
            "ribbon" => RibbonIcon,
            "pocketwatch" => PocketWatchIcon,
            "harmonica" => HarmonicaIcon,
            "playingcards" => CardsIcon,
            "marbles" => MarblesIcon,
            "thimble" => ThimbleIcon,
            "mailkey" => MailKeyIcon,
            "carfob" => CarFobIcon,
            "keyring" => KeyRingIcon,
            "woolmittens" => MittensIcon,
            "leathergloves" => GlovesIcon,
            "neckerchief" => NeckerchiefIcon,
            "silverspoon" => SilverSpoonIcon,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void HoneycombIcon(PixelCanvas c)
    {
        StreetRamp honey = StreetRamp.Hex(0xe0a020);
        c.Rect(3, 4, 18, 16, StreetPalette.Hex(0xe8dcb8));
        c.Rect(4, 5, 16, 14, honey.Mid);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 5 + (col * 4) + ((row & 1) * 2);
                int y = 6 + (row * 4);
                c.Rect(x, y, 3, 3, honey.Light);
                c.Set(x + 1, y + 1, honey.Dark);
            }
        }

        c.Line(4, 19, 19, 19, honey.Deep, 1);
        c.Rect(3, 3, 18, 2, StreetPalette.Hex(0x7a5a2a));
    }

    private static void DriedApplesIcon(PixelCanvas c)
    {
        StreetRamp apple = StreetRamp.Hex(0xc89a5a);
        c.Line(2, 3, 21, 3, StreetPalette.Hex(0xb8a070), 1);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 6);
            c.Line(x + 2, 3, x + 2, 7, StreetPalette.Hex(0xb8a070), 1);
            c.Ellipse(x, 7, 6, 12, apple.Mid);
            c.Ellipse(x + 2, 11, 2, 4, StreetPalette.Hex(0x3a2a1a));
            c.Line(x + 1, 9, x + 1, 15, apple.Light, 1);
            c.Set(x + 4, 17, apple.Dark);
        }
    }

    private static void PickledEggsIcon(PixelCanvas c)
    {
        StreetRamp egg = StreetRamp.Hex(0xf0e6c0);
        c.Rect(7, 2, 10, 3, StreetPalette.Hex(0x9aa0a8));
        c.Rect(5, 5, 14, 17, StreetPalette.Hex(0xcfe0c8));
        c.Rect(6, 6, 12, 15, StreetPalette.Hex(0xe0d890));
        c.Ellipse(7, 8, 5, 6, egg.Light);
        c.Ellipse(12, 10, 5, 6, egg.Mid);
        c.Ellipse(8, 15, 5, 5, egg.Mid);
        c.Ellipse(13, 16, 4, 4, egg.Dark);
        c.Line(7, 9, 7, 12, egg.Glint, 1);
    }

    private static void HardCandyIcon(PixelCanvas c)
    {
        (int x, int y, int rgb)[] sweets = [(3, 12, 0xd8383c), (9, 8, 0xe0b020), (14, 13, 0x3aa068), (8, 15, 0x3a78c8), (15, 7, 0xd8383c)];
        foreach ((int x, int y, int rgb) in sweets)
        {
            StreetRamp r = StreetRamp.Hex(rgb);
            c.Rect(x - 2, y + 1, 2, 3, r.Dark);
            c.Rect(x + 6, y + 1, 2, 3, r.Dark);
            c.Ellipse(x, y, 6, 5, r.Mid);
            c.Set(x + 1, y + 1, r.Glint);
        }
    }

    private static void SardinesIcon(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0x8a98a8);
        c.Rect(2, 7, 20, 12, tin.Dark);
        c.Rect(3, 8, 18, 10, StreetPalette.Hex(0x2a6aa8));
        c.Ellipse(5, 10, 14, 6, StreetPalette.Hex(0xc8d0d8));
        c.Polygon([new(17, 13), new(21, 10), new(21, 16)], StreetPalette.Hex(0xa8b0b8));
        c.Set(7, 12, StreetPalette.Hex(0x14161a));
        c.Line(8, 14, 16, 14, StreetPalette.Hex(0x8a98a8), 1);
        c.Ellipse(1, 5, 5, 4, tin.Light);
        c.Line(3, 5, 8, 7, tin.Glint, 1);
    }

    private static void AlmondsIcon(PixelCanvas c)
    {
        StreetRamp bag = StreetRamp.Hex(0xc8a878);
        StreetRamp nut = StreetRamp.Hex(0xa8703a);
        c.Polygon([new(5, 9), new(19, 9), new(20, 21), new(4, 21)], bag.Mid);
        c.Rect(5, 4, 14, 5, bag.Light);
        c.Line(5, 6, 18, 6, bag.Dark, 1);
        c.Line(6, 8, 18, 8, bag.Deep, 1);
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(6 + (i * 3), 14 + (i % 2) * 3, 4, 3, nut.Mid);
            c.Set(7 + (i * 3), 14 + (i % 2) * 3, nut.Glint);
        }

        c.Rect(8, 11, 8, 2, StreetPalette.Hex(0xe8e0d0));
    }

    private static void EyewashIcon(PixelCanvas c)
    {
        StreetRamp bottle = StreetRamp.Hex(0xe8f0f4);
        c.Rect(10, 1, 4, 4, StreetPalette.Hex(0x3a8ac8));
        c.Rect(9, 5, 6, 3, StreetPalette.Hex(0x3a8ac8).Lightened(0.2f));
        c.Polygon([new(9, 8), new(15, 8), new(18, 12), new(18, 22), new(6, 22), new(6, 12)], bottle.Mid);
        c.Rect(7, 14, 10, 6, StreetPalette.Hex(0x9ad0e8));
        c.Rect(8, 15, 8, 2, StreetPalette.Hex(0xf0f8fc));
        c.Rect(11, 17, 2, 2, StreetPalette.Hex(0xd8383c));
        c.Rect(10, 18, 4, 0, StreetPalette.Hex(0xd8383c));
        c.Line(7, 12, 7, 20, bottle.Glint, 1);
    }

    private static void LipSalveIcon(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0xd8b830);
        c.Ellipse(3, 11, 18, 9, tin.Dark);
        c.Ellipse(3, 8, 18, 9, tin.Mid);
        c.Ellipse(5, 9, 14, 6, StreetPalette.Hex(0xf0e0b8));
        c.Line(6, 10, 10, 9, tin.Glint, 1);
        c.Line(14, 13, 18, 12, tin.Dark, 1);
        c.Rect(10, 11, 4, 2, StreetPalette.Hex(0xd8383c));
    }

    private static void MintOilIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x6a4a2a);
        c.Rect(10, 1, 4, 2, StreetPalette.Hex(0x1a1c22));
        c.Ellipse(9, 2, 6, 6, StreetPalette.Hex(0xd84a3a));
        c.Rect(8, 7, 8, 3, StreetPalette.Hex(0x1a1c22));
        c.Polygon([new(8, 10), new(16, 10), new(19, 14), new(19, 22), new(5, 22), new(5, 14)], glass.Mid);
        c.Rect(7, 15, 10, 5, StreetPalette.Hex(0xc8e8d0));
        c.Rect(9, 16, 6, 1, StreetPalette.Hex(0x3a9a6a));
        c.Line(6, 14, 6, 20, glass.Glint, 1);
    }

    private static void TwineIcon(PixelCanvas c)
    {
        StreetRamp twine = StreetRamp.Hex(0xb89a62);
        c.Rect(4, 3, 16, 3, StreetPalette.Hex(0x8a5a2a));
        c.Rect(4, 18, 16, 3, StreetPalette.Hex(0x8a5a2a));
        c.Rect(6, 6, 12, 12, twine.Mid);
        for (int y = 7; y < 18; y += 2)
        {
            c.Line(6, y, 17, y, twine.Dark, 1);
            c.Line(7, y + 1, 17, y + 1, twine.Light, 1);
        }

        c.Line(17, 12, 22, 16, twine.Light, 1);
        c.Set(22, 17, twine.Dark);
    }

    private static void BeeswaxIcon(PixelCanvas c)
    {
        StreetRamp wax = StreetRamp.Hex(0xe8b848);
        c.Polygon([new(3, 9), new(16, 7), new(21, 11), new(21, 18), new(8, 20), new(3, 16)], wax.Mid);
        c.Polygon([new(3, 9), new(16, 7), new(21, 11), new(8, 13)], wax.Light);
        c.Polygon([new(3, 9), new(8, 13), new(8, 20), new(3, 16)], wax.Dark);
        c.Line(5, 10, 14, 9, wax.Glint, 1);
        c.Set(15, 16, wax.Deep);
    }

    private static void ButtonsIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0xcfe6ee);
        c.Rect(4, 3, 16, 3, StreetPalette.Hex(0x8a8f98));
        c.Rect(3, 6, 18, 16, glass.Mid);
        c.Rect(4, 7, 16, 14, glass.Light);
        (int x, int y, int rgb)[] buttons = [(5, 14, 0xd8383c), (9, 16, 0xe8e0c8), (13, 13, 0x3a78c8), (14, 17, 0xd8b030), (6, 18, 0x3aa068)];
        foreach ((int x, int y, int rgb) in buttons)
        {
            c.Ellipse(x, y, 4, 4, StreetPalette.Hex(rgb));
            c.Set(x + 1, y + 1, StreetPalette.Hex(0x14161a));
            c.Set(x + 2, y + 2, StreetPalette.Hex(0x14161a));
        }
    }

    private static void RibbonIcon(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xc8283a);
        StreetRamp wood = StreetRamp.Hex(0xb8905a);
        StreetPaint.Slab(c, 4, 3, 14, 3, wood);
        StreetPaint.Cyl(c, 6, 6, 10, 11, red);
        StreetPaint.Slab(c, 4, 17, 14, 3, wood);
        c.Line(6, 9, 15, 9, red.Light, 1);
        c.Line(6, 13, 15, 13, red.Dark, 1);

        // The loose end, notched.
        c.Polygon([new(15, 13), new(21, 18), new(22, 22), new(20, 20), new(18, 22), new(14, 16)], red.Mid);
        c.Line(15, 14, 20, 19, red.Light, 1);
    }

    private static void PocketWatchIcon(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0xc8a030);
        c.Rect(10, 1, 4, 3, brass.Mid);
        c.Ellipse(9, 3, 6, 4, brass.Dark);
        c.Ellipse(4, 6, 16, 16, brass.Mid);
        c.Ellipse(6, 8, 12, 12, StreetPalette.Hex(0xf0ead0));
        c.Line(12, 14, 12, 9, StreetPalette.Hex(0x14161a), 1);
        c.Line(12, 14, 16, 13, StreetPalette.Hex(0x14161a), 1);
        c.Set(12, 14, StreetPalette.Hex(0xd8383c));
        c.Set(12, 8, StreetPalette.Hex(0x14161a));
        c.Set(18, 14, StreetPalette.Hex(0x14161a));
        c.Set(12, 20, StreetPalette.Hex(0x14161a));
        c.Set(6, 14, StreetPalette.Hex(0x14161a));
        c.Line(5, 10, 8, 7, brass.Glint, 1);
    }

    private static void HarmonicaIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb0b8c4);
        c.Rect(2, 8, 20, 9, StreetPalette.Hex(0x3a2a1a));
        c.Rect(3, 7, 18, 3, steel.Mid);
        c.Rect(3, 15, 18, 3, steel.Dark);
        c.Line(3, 7, 20, 7, steel.Glint, 1);
        for (int x = 4; x < 21; x += 2)
        {
            c.Set(x, 12, StreetPalette.Hex(0x14161a));
            c.Set(x, 13, StreetPalette.Hex(0x14161a));
        }

        c.Rect(2, 9, 1, 8, steel.Light);
        c.Rect(21, 9, 1, 8, steel.Dark);
        c.Set(9, 8, StreetPalette.Hex(0x6a6e78));
    }

    private static void CardsIcon(PixelCanvas c)
    {
        c.Polygon([new(5, 4), new(15, 3), new(17, 17), new(7, 19)], StreetPalette.Hex(0xc8c0a8));
        c.Polygon([new(7, 5), new(18, 5), new(19, 20), new(8, 21)], StreetPalette.Hex(0xf2ecd8));
        c.Frame(9, 7, 8, 12, StreetPalette.Hex(0xb8b098));
        c.Set(12, 11, StreetPalette.Hex(0xc8283a));
        c.Set(11, 10, StreetPalette.Hex(0xc8283a));
        c.Set(13, 10, StreetPalette.Hex(0xc8283a));
        c.Rect(11, 12, 3, 2, StreetPalette.Hex(0xc8283a));
        c.Set(12, 14, StreetPalette.Hex(0xc8283a));
        c.Set(8, 6, StreetPalette.Hex(0x14161a));
    }

    private static void MarblesIcon(PixelCanvas c)
    {
        StreetRamp bag = StreetRamp.Hex(0x7a5a8a);
        c.Polygon([new(6, 9), new(18, 9), new(21, 21), new(3, 21)], bag.Mid);
        c.Rect(7, 6, 10, 3, bag.Light);
        c.Line(5, 9, 19, 9, bag.Deep, 1);
        c.Line(12, 2, 8, 7, StreetPalette.Hex(0xd8c068), 1);
        c.Line(12, 2, 16, 7, StreetPalette.Hex(0xd8c068), 1);
        (int x, int y, int rgb)[] glass = [(2, 20, 0x3a78c8), (6, 22, 0xd8383c), (20, 19, 0x3aa068), (16, 22, 0xe8c030)];
        foreach ((int x, int y, int rgb) in glass)
        {
            c.Ellipse(x, y - 1, 3, 3, StreetPalette.Hex(rgb));
            c.Set(x, y - 1, StreetPalette.Hex(0xffffff));
        }

        c.Set(9, 14, bag.Glint);
        c.Set(14, 16, bag.Dark);
    }

    private static void ThimbleIcon(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0xc89a40);
        c.Ellipse(6, 4, 12, 8, brass.Mid);
        c.Polygon([new(6, 8), new(18, 8), new(20, 20), new(4, 20)], brass.Mid);
        c.Rect(4, 18, 16, 3, brass.Dark);
        c.Line(5, 19, 19, 19, brass.Light, 1);
        for (int y = 7; y < 17; y += 3)
        {
            for (int x = 8 + ((y / 3) & 1); x < 17; x += 3)
            {
                c.Set(x, y, brass.Deep);
            }
        }

        c.Line(8, 6, 8, 16, brass.Glint, 1);
    }

    private static void MailKeyIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xa8b0b8);
        c.Rect(4, 2, 7, 10, StreetPalette.Hex(0xf0e6c0));
        c.Rect(5, 3, 5, 1, StreetPalette.Hex(0x8a3a2a));
        c.Set(7, 6, StreetPalette.Hex(0x14161a));
        c.Set(8, 7, StreetPalette.Hex(0x14161a));
        c.Ellipse(12, 11, 7, 7, steel.Mid);
        c.Ellipse(14, 13, 3, 3, StreetPalette.Hex(0x14161a));
        c.Line(8, 18, 12, 14, steel.Mid, 2);
        c.Rect(6, 19, 3, 2, steel.Dark);
        c.Rect(5, 21, 2, 1, steel.Dark);
        c.Line(13, 12, 17, 12, steel.Glint, 1);
    }

    private static void CarFobIcon(PixelCanvas c)
    {
        c.Ellipse(8, 1, 8, 6, StreetPalette.Hex(0x9aa0a8));
        c.Ellipse(10, 3, 4, 3, StreetPalette.Hex(0x14161a));
        c.Polygon([new(7, 6), new(17, 6), new(19, 20), new(12, 23), new(5, 20)], StreetPalette.Hex(0x2a2e38));
        c.Polygon([new(8, 7), new(16, 7), new(17, 12), new(7, 12)], StreetPalette.Hex(0x4a5060));
        c.Ellipse(9, 8, 6, 4, StreetPalette.Hex(0x8a2a2a));
        c.Line(8, 15, 16, 15, StreetPalette.Hex(0x6a7080), 1);
        c.Line(9, 18, 15, 18, StreetPalette.Hex(0x6a7080), 1);
        c.Line(12, 9, 14, 11, StreetPalette.Hex(0x14161a), 1);
    }

    private static void KeyRingIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0xb4bcc8);
        c.Ellipse(7, 1, 10, 9, steel.Dark);
        c.Ellipse(9, 3, 6, 5, StreetPalette.Hex(0x14161a).WithAlpha(0f));
        for (int i = 0; i < 5; i++)
        {
            int x = 3 + (i * 4);
            StreetRamp key = i % 2 == 0 ? steel : StreetRamp.Hex(0xc8a840);
            c.Rect(x, 9, 2, 11, key.Mid);
            c.Ellipse(x - 1, 7, 4, 4, key.Light);
            c.Set(x, 8, StreetPalette.Hex(0x14161a));
            c.Rect(x + 2, 15 + (i % 3), 2, 1, key.Dark);
            c.Rect(x + 2, 18, 1, 1, key.Dark);
        }
    }

    private static void MittensIcon(PixelCanvas c)
    {
        StreetRamp wool = StreetRamp.Hex(0xc03a3a);
        c.Line(8, 2, 8, 6, StreetPalette.Hex(0xe8e0d0), 1);
        c.Line(8, 6, 17, 6, StreetPalette.Hex(0xe8e0d0), 1);
        c.Line(17, 6, 17, 10, StreetPalette.Hex(0xe8e0d0), 1);
        c.Ellipse(4, 8, 7, 12, wool.Mid);
        c.Rect(4, 17, 7, 5, wool.Dark);
        c.Ellipse(2, 11, 3, 5, wool.Mid);
        c.Ellipse(14, 9, 7, 12, wool.Mid);
        c.Rect(14, 17, 7, 5, wool.Dark);
        c.Ellipse(20, 12, 3, 5, wool.Mid);
        for (int y = 18; y < 22; y += 2)
        {
            c.Line(4, y, 10, y, wool.Light, 1);
            c.Line(14, y, 20, y, wool.Light, 1);
        }

        c.Set(6, 11, wool.Glint);
        c.Set(16, 12, wool.Glint);
    }

    private static void GlovesIcon(PixelCanvas c)
    {
        StreetRamp leather = StreetRamp.Hex(0x6a4228);
        c.Rect(5, 15, 8, 6, leather.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5 + (i * 2), 5 + (i == 1 || i == 2 ? -1 : 1), 2, 11, leather.Mid);
        }

        c.Rect(5, 12, 8, 5, leather.Mid);
        c.Polygon([new(12, 13), new(17, 10), new(18, 13), new(13, 18)], leather.Mid);
        c.Line(6, 14, 11, 14, leather.Light, 1);
        c.Rect(5, 19, 8, 1, StreetPalette.Hex(0x1a1c22));
        c.Line(7, 4, 7, 11, leather.Light, 1);
        c.Set(10, 17, leather.Deep);
        c.Rect(14, 19, 8, 3, leather.Dark);
    }

    private static void NeckerchiefIcon(PixelCanvas c)
    {
        StreetRamp cloth = StreetRamp.Hex(0x3a6aa8);
        c.Polygon([new(2, 5), new(22, 5), new(12, 22)], cloth.Mid);
        c.Polygon([new(2, 5), new(22, 5), new(20, 8), new(4, 8)], cloth.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Set(10 + i, 12 + (i % 2), StreetPalette.Hex(0xf0ead0));
            c.Set(9 + i, 9, StreetPalette.Hex(0xf0ead0));
        }

        c.Set(11, 15, StreetPalette.Hex(0xf0ead0));
        c.Set(13, 15, StreetPalette.Hex(0xf0ead0));
        c.Set(12, 18, StreetPalette.Hex(0xf0ead0));
        c.Line(5, 6, 12, 6, cloth.Glint, 1);
    }

    private static void SilverSpoonIcon(PixelCanvas c)
    {
        StreetRamp silver = StreetRamp.Hex(0xb8bcc8);
        c.Ellipse(14, 2, 8, 12, silver.Mid);
        c.Ellipse(16, 4, 3, 7, silver.Glint);
        c.Line(15, 13, 5, 21, silver.Dark, 2);
        c.Line(14, 13, 4, 20, silver.Mid, 1);
        c.Ellipse(2, 19, 4, 4, silver.Light);
        c.Set(3, 20, silver.Deep);
        c.Set(19, 9, silver.Dark);
        c.Set(18, 11, silver.Dark);
    }
}
