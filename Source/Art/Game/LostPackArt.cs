namespace Markwardt.ZombieSurvival;

/// <summary>The painted spill of a lost pack: the torn satchel and, around it, the spoiled remains of what was in it. Everything is broken or trodden, so it does not read as something to pick up.</summary>
public static class LostPackArt
{
    /// <summary>The width of the picture.</summary>
    public static readonly int Width = 44;

    /// <summary>The height of the picture.</summary>
    public static readonly int Height = 20;

    private static readonly Dictionary<(LostKinds, int), Texture2D> textures = [];

    /// <summary>Returns the texture of a spill.</summary>
    public static Texture2D Texture(LostKinds kinds, int look)
    {
        (LostKinds, int) key = (kinds, Math.Abs(look) % 4);
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(Paint(kinds, key.Item2).Image);
            textures[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints a spill.</summary>
    public static PixelCanvas Paint(LostKinds kinds, int look)
    {
        PixelCanvas c = new(Width, Height);
        SeededRandom random = SeededRandom.From(6200, look);
        PaintSatchel(c, look);
        if ((kinds & LostKinds.Oddments) != 0)
        {
            PaintPapers(c, random);
        }

        if ((kinds & LostKinds.Materials) != 0)
        {
            PaintScraps(c, random);
        }

        if ((kinds & LostKinds.Food) != 0)
        {
            PaintFood(c, random);
        }

        if ((kinds & LostKinds.Medicine) != 0)
        {
            PaintMedicine(c, random);
        }

        if ((kinds & LostKinds.Ammo) != 0)
        {
            PaintShells(c, random);
        }

        return c;
    }

    // A satchel on its side with the flap torn open and the strap snapped.
    private static void PaintSatchel(PixelCanvas c, int look)
    {
        Color canvas = look % 2 == 0 ? StreetPalette.Hex(0x6a5a38) : StreetPalette.Hex(0x4e5a44);
        c.Rect(15, 7, 15, 9, StreetPalette.Outline);
        c.Rect(16, 8, 13, 7, canvas);
        c.Rect(16, 8, 13, 2, canvas.Lightened(0.2f));
        c.Rect(26, 9, 3, 6, canvas.Darkened(0.4f));
        c.Rect(29, 11, 4, 5, canvas.Darkened(0.15f));
        c.Set(29, 11, StreetPalette.Outline);
        c.Set(31, 13, StreetPalette.Outline);
        c.Rect(20, 10, 2, 3, StreetPalette.Steel.Light);
        c.Line(16, 9, 10, 5, canvas.Darkened(0.3f));
        c.Line(10, 5, 5, 8, canvas.Darkened(0.3f));
        c.Set(4, 9, canvas.Darkened(0.3f));
    }

    private static void PaintPapers(PixelCanvas c, SeededRandom random)
    {
        Color paper = StreetPalette.Hex(0xd8d2bc);
        foreach ((int x, int y) in new[] { (33, 3), (39, 9), (8, 14) })
        {
            int at = x + random.Int(-1, 2);
            c.Rect(at, y, 4, 3, paper);
            c.Rect(at + 1, y + 1, 2, 1, paper.Darkened(0.4f));
            c.Put(at + 3, y, Colors.Transparent);
        }
    }

    private static void PaintScraps(PixelCanvas c, SeededRandom random)
    {
        for (int i = 0; i < 5; i++)
        {
            int x = random.Int(2, 40);
            int y = random.Int(14, 19);
            c.Line(x, y, x + random.Int(2, 4), y - random.Int(0, 2), StreetPalette.Steel.Mid);
            c.Set(x, y - 1, StreetPalette.Steel.Light);
        }

        c.Line(30, 17, 38, 15, StreetPalette.Wood.Mid, 2);
        c.Set(38, 14, StreetPalette.Wood.Light);
        c.Rect(11, 17, 5, 2, StreetPalette.Cloth.Light);
        c.Set(16, 18, StreetPalette.Cloth.Mid);
    }

    private static void PaintFood(PixelCanvas c, SeededRandom random)
    {
        // A tin on its side, split, with what was in it spread out.
        c.Rect(35, 13, 7, 5, StreetPalette.Steel.Mid);
        c.Rect(37, 13, 3, 5, StreetPalette.Hex(0xb03c30));
        c.Rect(35, 13, 7, 1, StreetPalette.Steel.Light);
        c.Rect(42, 14, 1, 3, StreetPalette.Steel.Dark);
        Color mush = StreetPalette.Hex(0xb8743a);
        c.Rect(31, 17, 6, 2, mush);
        c.Rect(32, 16, 3, 1, mush.Darkened(0.2f));
        for (int i = 0; i < 9; i++)
        {
            c.Set(random.Int(24, 36), random.Int(15, 20), StreetPalette.Hex(0xd8b878));
        }
    }

    private static void PaintMedicine(PixelCanvas c, SeededRandom random)
    {
        Color glass = StreetPalette.Hex(0x8a5a2a);
        c.Rect(5, 12, 5, 4, glass);
        c.Rect(10, 13, 2, 2, StreetPalette.Hex(0xe8e4d8));
        c.Rect(5, 12, 5, 1, glass.Lightened(0.35f));
        c.Set(4, 15, glass.Lightened(0.2f));
        c.Set(3, 17, glass);
        c.Set(8, 17, glass.Lightened(0.3f));
        for (int i = 0; i < 8; i++)
        {
            int x = random.Int(1, 16);
            c.Set(x, random.Int(15, 20), i % 3 == 0 ? StreetPalette.Hex(0xc84848) : StreetPalette.Hex(0xf0ece0));
        }
    }

    private static void PaintShells(PixelCanvas c, SeededRandom random)
    {
        Color brass = StreetPalette.Hex(0xd0a040);
        for (int i = 0; i < 6; i++)
        {
            int x = random.Int(12, 34);
            int y = random.Int(3, 7) + (i % 2 == 0 ? 11 : 0);
            c.Rect(x, y, 3, 1, brass);
            c.Set(x + 2, y, brass.Darkened(0.35f));
        }

        // An arrow broken in two.
        c.Line(20, 3, 27, 5, StreetPalette.Wood.Light);
        c.Line(29, 5, 34, 2, StreetPalette.Wood.Light);
        c.Set(35, 1, StreetPalette.Steel.Light);
        c.Rect(19, 2, 2, 2, StreetPalette.Hex(0xc0c4c8));
    }
}
