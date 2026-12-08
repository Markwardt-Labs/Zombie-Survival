namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of an item of the field group; returns false for ids it does not know.
    private static bool FieldItem(PixelCanvas c, string itemId)
    {
        switch (itemId)
        {
            case "repairkit":
                RepairKitIcon(c);
                return true;
            case "patchkit":
                PatchKitIcon(c);
                return true;
            case "binoculars":
                BinocularsIcon(c);
                return true;
            case "compass":
                CompassIcon(c);
                return true;
            case "bedroll":
                BedrollIcon(c);
                return true;
            case "cookpot":
                CookPotIcon(c);
                return true;
            case "thermos":
                ThermosIcon(c);
                return true;
            case "whetstone":
                WhetstoneIcon(c);
                return true;
            case "tarp":
                TarpIcon(c);
                return true;
            case "charcoal":
                CharcoalIcon(c);
                return true;
            case "rubber":
                RubberIcon(c);
                return true;
            case "sickle":
                SickleIcon(c);
                return true;
            case "tomahawk":
                TomahawkIcon(c);
                return true;
            case "walkingstick":
                WalkingStickIcon(c);
                return true;
            case "peanutbutter":
                JarIcon(c, 0xc08a4a, 0xb02a24);
                return true;
            case "honey":
                JarIcon(c, 0xe0a420, 0x6a4a2a);
                return true;
            case "trailmix":
                TrailMixIcon(c);
                return true;
            case "porridge":
                BowlIcon(c, 0xe0cfa0, false);
                return true;
            case "broth":
                BowlIcon(c, 0x9a7a3a, true);
                return true;
            case "poultice":
                PoulticeIcon(c);
                return true;
            case "tonic":
                TonicIcon(c);
                return true;
            case "dogbiscuit":
                BiscuitIcon(c);
                return true;
            default:
                return false;
        }
    }

    private static void RepairKitIcon(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb0302a);
        StreetPaint.Slab(c, 3, 9, 18, 12, red);
        c.Rect(4, 13, 16, 2, red.Dark);
        c.Rect(10, 6, 4, 3, StreetPalette.Steel.Mid);
        c.Rect(10, 6, 4, 1, StreetPalette.Steel.Light);
        c.Rect(10, 12, 4, 4, StreetPalette.Hex(0xd8c070));
        c.Rect(11, 13, 2, 2, red.Deep);
        c.Set(5, 10, red.Glint);
        c.Set(6, 10, red.Glint);
    }

    private static void PatchKitIcon(PixelCanvas c)
    {
        StreetRamp cloth = StreetRamp.Hex(0x6a7a4e);
        StreetPaint.Slab(c, 3, 6, 15, 14, cloth);
        StreetRamp patch = StreetRamp.Hex(0xa87a46);
        StreetPaint.Slab(c, 6, 9, 9, 8, patch);
        Color thread = StreetPalette.Hex(0xe8e0c8);
        for (int i = 0; i < 4; i++)
        {
            c.Set(7 + (i * 2), 10, thread);
            c.Set(7 + (i * 2), 15, thread);
        }

        c.Line(14, 20, 21, 4, StreetPalette.Steel.Light, 1);
        c.Set(20, 5, StreetPalette.Hex(0x2a2c34));
        c.Set(21, 3, thread);
    }

    private static void BinocularsIcon(PixelCanvas c)
    {
        StreetRamp body = StreetRamp.Hex(0x3a3c46);
        StreetPaint.Cyl(c, 3, 7, 7, 13, body);
        StreetPaint.Cyl(c, 14, 7, 7, 13, body);
        c.Rect(9, 10, 6, 4, body.Mid);
        c.Rect(3, 4, 7, 3, body.Dark);
        c.Rect(14, 4, 7, 3, body.Dark);
        Color lens = StreetPalette.Hex(0x7ab0d8);
        c.Rect(4, 18, 5, 2, lens);
        c.Rect(15, 18, 5, 2, lens);
        c.Set(5, 18, Colors.White);
        c.Set(16, 18, Colors.White);
    }

    private static void CompassIcon(PixelCanvas c)
    {
        StreetRamp brass = StreetRamp.Hex(0xb08a38);
        StreetPaint.Disc(c, 2, 2, 20, 20, brass);
        c.Ellipse(5, 5, 14, 14, StreetPalette.Hex(0xe8e0c8));
        c.Ellipse(6, 6, 12, 12, StreetPalette.Hex(0xd8d0b8));
        c.Line(12, 12, 16, 7, StreetPalette.RedLight, 2);
        c.Line(12, 12, 8, 17, StreetPalette.Hex(0x303240), 2);
        c.Set(12, 4, StreetPalette.Hex(0x303240));
        c.Set(12, 19, StreetPalette.Hex(0x303240));
        c.Set(4, 12, StreetPalette.Hex(0x303240));
        c.Set(19, 12, StreetPalette.Hex(0x303240));
        c.Rect(11, 1, 2, 2, brass.Light);
    }

    private static void BedrollIcon(PixelCanvas c)
    {
        StreetRamp green = StreetRamp.Hex(0x5a6a44);
        StreetPaint.HCyl(c, 2, 7, 20, 11, green);
        c.Ellipse(1, 7, 6, 11, green.Dark);
        c.Ellipse(2, 9, 3, 7, green.Deep);
        c.Rect(8, 7, 2, 11, StreetPalette.Hex(0x7a5a36));
        c.Rect(15, 7, 2, 11, StreetPalette.Hex(0x7a5a36));
        c.Set(10, 9, green.Glint);
    }

    private static void CookPotIcon(PixelCanvas c)
    {
        StreetRamp iron = StreetRamp.Hex(0x4a4c5a);
        StreetPaint.Slab(c, 4, 10, 16, 11, iron);
        c.Rect(3, 8, 18, 3, iron.Light);
        c.Rect(3, 10, 18, 1, iron.Deep);
        c.Rect(1, 12, 3, 2, iron.Mid);
        c.Rect(20, 12, 3, 2, iron.Mid);
        c.Rect(10, 5, 4, 3, iron.Dark);
        c.Set(6, 12, iron.Glint);
        c.Set(7, 13, iron.Glint);
    }

    private static void ThermosIcon(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x9aa4b4);
        StreetPaint.Cyl(c, 7, 6, 10, 16, steel);
        c.Rect(7, 3, 10, 4, StreetPalette.Hex(0xb0302a));
        c.Rect(7, 3, 10, 1, StreetPalette.Hex(0xd85a50));
        c.Rect(7, 12, 10, 3, StreetPalette.Hex(0x3a3c46));
    }

    private static void WhetstoneIcon(PixelCanvas c)
    {
        StreetRamp stone = StreetRamp.Hex(0x8a8a86);
        StreetPaint.Slab(c, 2, 9, 20, 8, stone);
        c.Rect(3, 12, 18, 2, stone.Dark);
        c.Rect(5, 10, 8, 1, StreetPalette.Hex(0x6a8aa8));
        c.Set(15, 15, stone.Light);
        c.Set(8, 15, stone.Light);
    }

    private static void TarpIcon(PixelCanvas c)
    {
        StreetRamp blue = StreetRamp.Hex(0x3e6a82);
        StreetPaint.Slab(c, 2, 5, 20, 15, blue);
        c.Rect(3, 9, 18, 1, blue.Dark);
        c.Rect(3, 14, 18, 1, blue.Dark);
        Color eyelet = StreetPalette.Hex(0xd8c070);
        c.Set(3, 6, eyelet);
        c.Set(20, 6, eyelet);
        c.Set(3, 18, eyelet);
        c.Set(20, 18, eyelet);
    }

    private static void CharcoalIcon(PixelCanvas c)
    {
        StreetRamp coal = StreetRamp.Hex(0x34323a);
        StreetPaint.Disc(c, 3, 11, 10, 9, coal);
        StreetPaint.Disc(c, 11, 8, 10, 10, coal);
        StreetPaint.Disc(c, 7, 14, 10, 7, coal);
        c.Set(14, 10, StreetPalette.Hex(0xb04a20));
        c.Set(6, 14, StreetPalette.Hex(0xb04a20));
    }

    private static void RubberIcon(PixelCanvas c)
    {
        StreetRamp rubber = StreetRamp.Hex(0x2e2e36);
        for (int i = 0; i < 3; i++)
        {
            c.Line(3, 6 + (i * 5), 21, 3 + (i * 5), rubber.Mid, 3);
            c.Line(3, 5 + (i * 5), 21, 2 + (i * 5), rubber.Light, 1);
        }
    }

    private static void SickleIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0xa8794a);
        StreetRamp steel = StreetRamp.Hex(0xa4acbc);
        Beam(c, 0, 8, -1, 1, -1, 1, wood);
        c.Line(12, 10, 16, 5, steel.Mid, 2);
        c.Line(16, 5, 21, 3, steel.Light, 2);
        c.Line(21, 3, 22, 8, steel.Mid, 2);
        c.Set(22, 9, steel.Dark);
        c.Set(18, 4, Colors.White);
    }

    private static void TomahawkIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x8a5a38);
        StreetRamp steel = StreetRamp.Hex(0x8a92a4);
        Beam(c, 0, 17, -1, 1, -1, 1, wood);
        c.Polygon([new Vector2I(13, 7), new Vector2I(20, 2), new Vector2I(22, 6), new Vector2I(18, 12), new Vector2I(15, 10)], steel.Mid);
        c.Line(20, 2, 22, 6, steel.Light, 1);
        c.Set(5, 18, StreetPalette.Hex(0xc03a34));
        c.Set(6, 17, StreetPalette.Hex(0xe8e0c8));
    }

    private static void WalkingStickIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x9a7040);
        Beam(c, 0, 18, -1, 1, -1, 1, wood);
        c.Line(18, 6, 20, 3, wood.Mid, 2);
        c.Line(20, 3, 23, 4, wood.Light, 2);
        c.Set(2, 21, wood.Deep);
    }

    private static void JarIcon(PixelCanvas c, int fill, int lid)
    {
        StreetRamp contents = StreetRamp.Hex(fill);
        StreetPaint.Cyl(c, 6, 7, 12, 14, contents);
        c.Rect(7, 4, 10, 4, StreetPalette.Hex(lid));
        c.Rect(7, 4, 10, 1, StreetPalette.Hex(lid).Lightened(0.25f));
        c.Rect(8, 11, 8, 6, StreetPalette.Hex(0xe8e0c8));
        c.Rect(9, 13, 6, 1, StreetPalette.Hex(lid));
    }

    private static void TrailMixIcon(PixelCanvas c)
    {
        StreetRamp bag = StreetRamp.Hex(0xb09060);
        StreetPaint.Slab(c, 5, 6, 14, 15, bag);
        c.Rect(5, 4, 14, 3, bag.Dark);
        Color[] bits = [StreetPalette.Hex(0xc03a34), StreetPalette.Hex(0x4a3226), StreetPalette.Hex(0xe0b020), StreetPalette.Hex(0x5a8a3a)];
        for (int i = 0; i < 8; i++)
        {
            c.Set(7 + ((i * 5) % 10), 9 + ((i * 3) % 9), bits[i % bits.Length]);
        }
    }

    private static void BowlIcon(PixelCanvas c, int fill, bool steam)
    {
        StreetRamp bowl = StreetRamp.Hex(0xb8b0a0);
        c.Ellipse(3, 10, 18, 11, bowl.Dark);
        c.Ellipse(3, 9, 18, 8, bowl.Mid);
        c.Ellipse(5, 10, 14, 5, StreetPalette.Hex(fill));
        c.Rect(7, 20, 10, 2, bowl.Dark);
        if (steam)
        {
            c.Line(9, 8, 8, 4, StreetPalette.Hex(0xd8d8e0), 1);
            c.Line(13, 8, 14, 3, StreetPalette.Hex(0xd8d8e0), 1);
        }
        else
        {
            c.Set(10, 12, StreetPalette.Hex(0x8a5a30));
            c.Set(14, 11, StreetPalette.Hex(0x8a5a30));
        }
    }

    private static void PoulticeIcon(PixelCanvas c)
    {
        StreetRamp leaf = StreetRamp.Hex(0x5a8a3a);
        StreetRamp cloth = StreetRamp.Hex(0xd8d0b8);
        c.Ellipse(4, 8, 16, 12, cloth.Mid);
        c.Ellipse(6, 10, 12, 8, leaf.Mid);
        c.Ellipse(8, 10, 5, 4, leaf.Light);
        c.Line(5, 12, 19, 16, cloth.Dark, 1);
        c.Line(5, 16, 19, 12, cloth.Dark, 1);
        c.Rect(10, 5, 4, 3, cloth.Dark);
    }

    private static void TonicIcon(PixelCanvas c)
    {
        StreetRamp glass = StreetRamp.Hex(0x7a4a2a);
        StreetPaint.Cyl(c, 7, 9, 10, 12, glass);
        c.Rect(10, 4, 4, 6, glass.Mid);
        c.Rect(10, 2, 4, 3, StreetPalette.Hex(0xc8a070));
        c.Rect(8, 13, 8, 5, StreetPalette.Hex(0xe8e0c8));
        c.Rect(9, 15, 6, 1, StreetPalette.Hex(0x3a6a3a));
    }

    private static void BiscuitIcon(PixelCanvas c)
    {
        StreetRamp dough = StreetRamp.Hex(0xc8a468);
        c.Ellipse(2, 5, 7, 7, dough.Mid);
        c.Ellipse(2, 12, 7, 7, dough.Mid);
        c.Ellipse(15, 5, 7, 7, dough.Mid);
        c.Ellipse(15, 12, 7, 7, dough.Mid);
        c.Rect(6, 8, 12, 8, dough.Mid);
        c.Rect(6, 8, 12, 1, dough.Light);
        c.Rect(6, 15, 12, 1, dough.Dark);
        c.Set(9, 12, dough.Deep);
        c.Set(14, 12, dough.Deep);
    }
}
