namespace Markwardt.ZombieSurvival;

/// <summary>Paints a dog den: a nest of torn blanket and newspaper with gnawed bones round it, and a dragged home backpack until someone takes what is in it. Also the scrap of food thrown to a pack.</summary>
public static class FeralDenArt
{
    /// <summary>The width of the den.</summary>
    public static readonly int Width = 52;

    /// <summary>The height of the den.</summary>
    public static readonly int Height = 24;

    private static readonly Dictionary<(int, bool), ImageTexture> cache = [];

    private static ImageTexture? food;

    /// <summary>Returns the den painted with a seed, full or emptied.</summary>
    public static ImageTexture Den(int seed, bool searched)
    {
        (int, bool) key = (seed, searched);
        if (!cache.TryGetValue(key, out ImageTexture? texture))
        {
            texture = PaintDen(seed, searched).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Returns the scrap of food thrown to the dogs.</summary>
    public static ImageTexture Food()
        => food ??= PaintFood().ToTexture();

    /// <summary>Paints the den.</summary>
    public static PixelCanvas PaintDen(int seed, bool searched)
    {
        PixelCanvas c = new(Width, Height);
        Color cloth = (seed % 3) switch { 0 => StreetPalette.Hex(0x5a4a6a), 1 => StreetPalette.Hex(0x6a3a30), _ => StreetPalette.Hex(0x3e5a58) };

        // The nest: a ring of rags trodden flat in the middle.
        c.Ellipse(4, 9, 42, 14, cloth.Darkened(0.2f));
        c.Ellipse(8, 11, 34, 9, cloth);
        c.Ellipse(14, 13, 22, 6, cloth.Darkened(0.35f));
        for (int i = 0; i < 14; i++)
        {
            int x = 6 + (int)(FigureMath.Hash(seed, i, 51) * 38f);
            int y = 10 + (int)(FigureMath.Hash(seed, i, 52) * 11f);
            c.Rect(x, y, 2 + (i % 3), 1, i % 2 == 0 ? cloth.Lightened(0.2f) : StreetPalette.Hex(0xb8ae98));
        }

        for (int i = 0; i < 4; i++)
        {
            Bone(c, 1 + (int)(FigureMath.Hash(seed, i, 61) * 42f), 15 + (int)(FigureMath.Hash(seed, i, 62) * 7f), i % 2 == 0);
        }

        if (searched)
        {
            // The bag lies flat and open with nothing in it.
            c.Rect(30, 12, 13, 4, StreetPalette.Hex(0x3c4a2e));
            c.Rect(31, 13, 9, 2, StreetPalette.Hex(0x1c2216));
            c.Line(28, 17, 33, 15, StreetPalette.Hex(0x2a3420), 1);
        }
        else
        {
            c.Ellipse(28, 4, 16, 13, StreetPalette.Hex(0x4a5a36));
            c.Rect(30, 6, 12, 3, StreetPalette.Hex(0x5e7046));
            c.Rect(33, 11, 7, 4, StreetPalette.Hex(0x3a4828));
            c.Rect(36, 11, 1, 2, StreetPalette.Hex(0xc8b060));
            c.Line(29, 9, 24, 15, StreetPalette.Hex(0x2a3420), 1);
            c.Rect(40, 3, 4, 5, StreetPalette.Hex(0xa8b0b8));
            c.Rect(40, 4, 4, 2, StreetPalette.Hex(0xb04a3a));
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static void Bone(PixelCanvas c, int x, int y, bool flat)
    {
        Color bone = StreetPalette.Hex(0xe4dcc4);
        if (flat)
        {
            c.Rect(x + 1, y, 5, 1, bone);
            c.Rect(x, y - 1, 2, 3, bone);
            c.Rect(x + 5, y - 1, 2, 3, bone);
        }
        else
        {
            c.Line(x + 1, y + 1, x + 5, y - 2, bone, 1);
            c.Rect(x, y + 1, 2, 2, bone);
            c.Rect(x + 5, y - 3, 2, 2, bone);
        }
    }

    private static PixelCanvas PaintFood()
    {
        PixelCanvas c = new(12, 8);
        c.Ellipse(1, 2, 8, 5, StreetPalette.Hex(0x9a4a30));
        c.Ellipse(2, 3, 5, 2, StreetPalette.Hex(0xc8744a));
        c.Rect(8, 3, 3, 1, StreetPalette.Hex(0xe4dcc4));
        c.Rect(10, 2, 1, 3, StreetPalette.Hex(0xe4dcc4));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }
}
