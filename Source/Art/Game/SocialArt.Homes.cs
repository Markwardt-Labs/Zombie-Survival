namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    /// <summary>Returns the key of the boards over a window of a width and height: the look picks the slant of the planks, and a window with a peephole leaves a gap in the middle through which the room shows.</summary>
    public static string HomeWindow(int width, int height, int look, bool peephole)
        => $"hwin:{Math.Clamp(width, 6, 140)}:{Math.Clamp(height, 6, 100)}:{Math.Abs(look) % 3}:{(peephole ? 1 : 0)}";

    /// <summary>Returns the key of the planks nailed round a door opening of a width and height: a post each side and a lintel, with the opening itself left free.</summary>
    public static string HomeDoor(int width, int height)
        => $"hdoor:{Math.Clamp(width, 10, 60)}:{Math.Clamp(height, 20, 90)}";

    /// <summary>Returns the key of a stack of sandbags with a number of bags along the bottom row.</summary>
    public static string HomeBags(int bags)
        => $"hbags:{Math.Clamp(bags, 2, 4)}";

    /// <summary>Returns the key of a rain barrel under a pipe.</summary>
    public static string HomeBarrel()
        => "hbarrel";

    /// <summary>Returns the key of a crate with planks leaning on it.</summary>
    public static string HomeCrate()
        => "hcrate";

    /// <summary>Returns the key of a hand painted mark of safety, in one of three looks.</summary>
    public static string HomeMark(int look)
        => $"hmark:{Math.Abs(look) % 3}";

    /// <summary>Returns the key of a white cloth with a red cross, for the places that heal.</summary>
    public static string HomeCross()
        => "hcross";

    /// <summary>Returns the key of a lantern on a bracket.</summary>
    public static string HomeLamp()
        => "hlamp";

    /// <summary>Returns the key of the warm light of a lantern, a soft disc to be added over the street at night.</summary>
    public static string HomeHalo()
        => "hhalo";

    /// <summary>Returns the key of a window box of greens.</summary>
    public static string HomeBox()
        => "hbox";

    /// <summary>Returns the key of a plank shelf on two brackets, for goods hung above the clutter of a front.</summary>
    public static string HomeShelf()
        => "hshelf";

    private static PixelCanvas PaintHome(string[] parts)
        => parts[0] switch
        {
            "hwin" => PaintHomeWindow(Number(parts, 1), Number(parts, 2), Number(parts, 3), Number(parts, 4) == 1),
            "hdoor" => PaintHomeDoor(Number(parts, 1), Number(parts, 2)),
            "hbags" => PaintHomeBags(Number(parts, 1)),
            "hbarrel" => PaintHomeBarrel(),
            "hcrate" => PaintHomeCrate(),
            "hmark" => PaintHomeMark(Number(parts, 1)),
            "hcross" => PaintHomeCross(),
            "hlamp" => PaintHomeLamp(),
            "hhalo" => PaintHomeHalo(),
            "hbox" => PaintHomeBox(),
            "hshelf" => PaintHomeShelf(),
            "hemblem" => PaintHomeEmblem(parts[1], Number(parts, 2)),
            "hgoods" => PaintHomeGoods(parts[1]),
            _ => new PixelCanvas(1, 1),
        };

    private static void Plank(PixelCanvas c, int x, int y, int width, int height, StreetRamp wood)
    {
        c.Rect(x, y, width, height, wood.Mid);
        c.Rect(x, y, width, 1, wood.Light);
        c.Rect(x, y + height - 1, width, 1, wood.Dark);
    }

    private static PixelCanvas PaintHomeWindow(int width, int height, int look, bool peephole)
    {
        PixelCanvas c = new(width, height);
        StreetRamp wood = look == 1 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        int rows = Math.Max(2, height / 6);
        int row = height / rows;
        int gapRow = rows / 2;
        for (int i = 0; i < rows; i++)
        {
            int y = i * row;
            int tilt = (i * 7 + look) % 3;
            if (peephole && i == gapRow)
            {
                continue;
            }

            int h = i == rows - 1 ? height - y : row - 1;
            Plank(c, 0, y, width, Math.Max(2, h), wood);
            c.Rect(Math.Min(width - 2, 2 + tilt), y + 1, 1, 1, StreetPalette.Steel.Light);
            c.Rect(Math.Max(0, width - 3 - tilt), y + 1, 1, 1, StreetPalette.Steel.Light);
        }

        c.Rect(Math.Max(1, width / 3), 0, 3, height, wood.Dark);
        c.Rect(Math.Max(1, width / 3), 0, 1, height, wood.Mid);
        if (peephole)
        {
            c.Rect(0, gapRow * row, width, 1, StreetPalette.WoodDark.Deep);
        }

        return c;
    }

    private static PixelCanvas PaintHomeDoor(int width, int height)
    {
        int post = 5;
        PixelCanvas c = new(width + (post * 2) + 4, height + 10);
        StreetRamp wood = StreetPalette.Wood;
        int total = c.Width;
        c.Rect(0, 0, total, 5, wood.Dark);
        c.Rect(0, 0, total, 1, wood.Light);
        c.Rect(0, 5, total, 1, wood.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = side == 0 ? 0 : total - post;
            c.Rect(x, 5, post, height + 5, wood.Mid);
            c.Rect(x, 5, 1, height + 5, wood.Light);
            c.Rect(x + post - 1, 5, 1, height + 5, wood.Dark);
            for (int y = 14; y < height; y += 14)
            {
                c.Rect(x, y, post, 1, wood.Dark);
                c.Set(x + 2, y + 2, StreetPalette.Steel.Light);
            }
        }

        c.Line(post, 6, post + 7, 13, wood.Dark, 2);
        c.Line(total - post - 1, 6, total - post - 8, 13, wood.Dark, 2);
        return c;
    }

    private static PixelCanvas PaintHomeBags(int bags)
    {
        int width = bags * 9 + 2;
        PixelCanvas c = new(width, 16);
        Color[] sacks = [StreetPalette.Hex(0xb09a6c), StreetPalette.Hex(0x9c8a5e), StreetPalette.Hex(0xa8946a)];
        for (int row = 0; row < 2; row++)
        {
            int count = row == 0 ? bags : bags - 1;
            int offset = row == 0 ? 1 : 5;
            for (int i = 0; i < count; i++)
            {
                int x = offset + (i * 9);
                int y = 16 - ((row + 1) * 7);
                Color sack = sacks[(i + row) % 3];
                c.Rect(x, y + 1, 9, 6, sack);
                c.Rect(x, y, 9, 1, sack.Lightened(0.2f));
                c.Rect(x, y + 6, 9, 1, sack.Shadowed(0.35f));
                c.Rect(x + 4, y + 2, 1, 3, sack.Shadowed(0.2f));
            }
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeBarrel()
    {
        PixelCanvas c = new(16, 24);
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(13, 0, 2, 9, StreetPalette.Iron.Mid);
        c.Rect(9, 0, 6, 2, StreetPalette.Iron.Mid);
        c.Rect(1, 6, 13, 18, wood.Mid);
        c.Rect(1, 6, 2, 18, wood.Light);
        c.Rect(12, 6, 2, 18, wood.Dark);
        c.Rect(1, 10, 13, 2, StreetPalette.Iron.Dark);
        c.Rect(1, 19, 13, 2, StreetPalette.Iron.Dark);
        c.Rect(2, 6, 11, 2, StreetPalette.Glass.Mid);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeCrate()
    {
        PixelCanvas c = new(24, 22);
        StreetRamp crate = StreetPalette.WoodDark;
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(0, 8, 16, 14, crate.Mid);
        c.Rect(0, 8, 16, 1, crate.Light);
        c.Rect(0, 14, 16, 1, crate.Dark);
        c.Rect(7, 8, 2, 14, crate.Dark);
        c.Line(18, 21, 14, 1, wood.Dark, 3);
        c.Line(18, 21, 14, 1, wood.Mid, 2);
        c.Line(22, 21, 19, 4, wood.Dark, 3);
        c.Line(22, 21, 19, 4, wood.Mid, 2);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeMark(int look)
    {
        PixelCanvas c = new(14, 14);
        Color paint = StreetPalette.Hex(0xe4dcc0);
        c.Ellipse(1, 1, 12, 12, paint);
        c.Ellipse(2, 2, 10, 10, StreetPalette.Hex(0x3e5a46));
        if (look == 0)
        {
            c.Rect(6, 2, 2, 10, paint);
            c.Rect(2, 6, 10, 2, paint);
        }
        else if (look == 1)
        {
            c.Rect(5, 5, 4, 6, paint);
            c.Rect(3, 4, 8, 2, paint);
        }
        else
        {
            c.Line(3, 10, 11, 3, paint, 2);
            c.Rect(5, 5, 4, 4, StreetPalette.Hex(0xc8442e));
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeCross()
    {
        PixelCanvas c = new(14, 16);
        c.Rect(0, 0, 14, 15, StreetPalette.Hex(0xe8e4d6));
        c.Rect(0, 12, 14, 3, StreetPalette.Hex(0xcfc9b6));
        Color red = StreetPalette.Hex(0xb02a28);
        c.Rect(5, 3, 4, 9, red);
        c.Rect(2, 6, 10, 3, red);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeLamp()
    {
        PixelCanvas c = new(9, 14);
        c.Rect(0, 0, 7, 2, StreetPalette.Iron.Mid);
        c.Rect(5, 1, 2, 4, StreetPalette.Iron.Mid);
        c.Rect(2, 4, 5, 2, StreetPalette.Iron.Dark);
        c.Rect(2, 6, 5, 6, StreetPalette.Hex(0xd8b25a));
        c.Rect(3, 7, 3, 4, StreetPalette.Hex(0xf0dc90));
        c.Rect(2, 12, 5, 2, StreetPalette.Iron.Dark);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeHalo()
    {
        PixelCanvas c = new(48, 48);
        for (int y = 0; y < 48; y++)
        {
            for (int x = 0; x < 48; x++)
            {
                float d = new Vector2(x - 23.5f, y - 23.5f).Length() / 23.5f;
                float a = Math.Clamp(1f - d, 0f, 1f);
                c.Set(x, y, new Color(1f, 0.78f, 0.38f, a * a * 0.5f));
            }
        }

        return c;
    }

    private static PixelCanvas PaintHomeBox()
    {
        PixelCanvas c = new(22, 10);
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(0, 5, 22, 5, wood.Mid);
        c.Rect(0, 5, 22, 1, wood.Light);
        c.Rect(0, 9, 22, 1, wood.Dark);
        for (int x = 1; x < 21; x += 2)
        {
            int h = 2 + ((x / 2) % 3);
            c.Rect(x, 5 - h, 1, h, StreetPalette.Hex(x % 4 == 1 ? 0x58a04a : 0x7cc468));
        }

        c.Set(5, 1, StreetPalette.Hex(0xd8504a));
        c.Set(14, 0, StreetPalette.Hex(0xe8c840));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintHomeShelf()
    {
        PixelCanvas c = new(38, 10);
        StreetRamp wood = StreetPalette.Wood;
        Plank(c, 1, 1, 36, 3, wood);
        foreach (int x in new[] { 5, 31 })
        {
            c.Rect(x, 4, 2, 5, wood.Dark);
            c.Line(x == 5 ? 6 : 31, 8, x == 5 ? 11 : 26, 4, wood.Dark);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }
}
