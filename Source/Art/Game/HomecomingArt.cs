namespace Markwardt.ZombieSurvival;

/// <summary>The painted things of the families who come home after the beacon is won: bunting, a painted bedsheet, flowers, a young tree, a loaded handcart, a table, a bicycle, a wreath and chalk drawings.</summary>
public static class HomecomingArt
{
    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Color[] flagColors =
    [
        StreetPalette.Hex(0xc2453c), StreetPalette.Hex(0xe0a63a), StreetPalette.Hex(0x4f8a5a), StreetPalette.Hex(0x4a74a8), StreetPalette.Hex(0xd8d2c0),
    ];

    /// <summary>Gets how wide a stretch of bunting may be.</summary>
    public static readonly int MostBunting = 120;

    /// <summary>Returns the texture of a string of bunting of a width.</summary>
    public static Texture2D Bunting(int look, int width)
    {
        int wide = Math.Clamp(width / 8 * 8, 32, MostBunting);
        int variant = Math.Abs(look) % 3;
        return Cached($"bunting:{variant}:{wide}", () => PaintBunting(variant, wide));
    }

    /// <summary>Returns the texture of a mended window of a size: clean panes, a frame and drawn curtains, with flowers on the sill of every other one.</summary>
    public static Texture2D Window(int look, int width, int height, bool flowers)
    {
        int variant = Math.Abs(look) % 4;
        int wide = Math.Clamp(width, 8, 44);
        int tall = Math.Clamp(height, 8, 44);
        return Cached($"window:{variant}:{wide}:{tall}:{(flowers ? 1 : 0)}", () => PaintWindow(variant, wide, tall, flowers));
    }

    /// <summary>The rows a window picture reaches below its sill when it carries flowers.</summary>
    public static readonly int SillRows = 5;

    /// <summary>Returns the texture of a piece.</summary>
    public static Texture2D Texture(HomecomingPiece piece, int look)
    {
        int variant = Math.Abs(look) % 3;
        return Cached($"{piece}:{variant}", () => Paint(piece, variant));
    }

    /// <summary>Returns the image of a piece, for checks.</summary>
    public static Image ImageOf(HomecomingPiece piece, int look)
        => Paint(piece, Math.Abs(look) % 3).Image;

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(paint().Image);
            textures[key] = texture;
        }

        return texture;
    }

    private static PixelCanvas Paint(HomecomingPiece piece, int look)
        => piece switch
        {
            HomecomingPiece.Banner => PaintBanner(look),
            HomecomingPiece.FlowerTub => PaintTub(look),
            HomecomingPiece.Sapling => PaintSapling(look),
            HomecomingPiece.MovingCart => PaintCart(look),
            HomecomingPiece.Table => PaintTable(look),
            HomecomingPiece.Bicycle => PaintBicycle(look),
            HomecomingPiece.Wreath => PaintWreath(look),
            _ => PaintDrawings(look),
        };

    private static PixelCanvas PaintBunting(int look, int width)
    {
        PixelCanvas c = new(width, 18);
        int Sag(int x)
        {
            // Two swags between three nails.
            float half = width / 2f;
            float t = (x % half) / half;
            return 1 + (int)MathF.Round(MathF.Sin(t * MathF.PI) * 6f);
        }

        for (int x = 0; x < width; x++)
        {
            c.Set(x, Sag(x), StreetPalette.Outline);
        }

        for (int x = 3, flag = look; x + 6 < width; x += 9, flag++)
        {
            Color color = flagColors[flag % flagColors.Length];
            int top = Sag(x + 3) + 1;
            for (int row = 0; row < 7; row++)
            {
                int inset = row / 2;
                c.Rect(x + inset, top + row, Math.Max(1, 7 - (inset * 2)), 1, row < 1 ? color.Lightened(0.2f) : color);
            }

            c.Set(x + 5, top + 1, color.Darkened(0.25f));
        }

        return c;
    }

    private static PixelCanvas PaintWindow(int look, int width, int height, bool flowers)
    {
        PixelCanvas c = new(width, height + (flowers ? SillRows : 0));
        Color frame = StreetPalette.Hex(0xd8d0bc);
        c.Rect(0, 0, width, height, frame);
        c.Frame(0, 0, width, height, StreetPalette.Outline);
        c.Rect(2, 2, width - 4, height - 4, StreetPalette.Glass.Mid);
        c.Line(3, height - 4, width / 2, 2, StreetPalette.Glass.Glint);
        Color cloth = look == 0 ? StreetPalette.Hex(0xc2453c) : look == 1 ? StreetPalette.Hex(0xe0a63a) : look == 2 ? StreetPalette.Hex(0x5a86b8) : StreetPalette.Hex(0x6a9a62);
        int drape = Math.Max(2, (width - 4) / 3);
        for (int row = 2; row < height - 2; row++)
        {
            // Drawn back with a tie two thirds of the way down.
            int tie = ((height - 4) * 2 / 3) + 2;
            int wide = row < tie ? Math.Max(1, drape - ((row - 2) * (drape / 2) / Math.Max(1, tie - 2))) : Math.Max(1, (drape / 2) + ((row - tie) / 2));
            c.Rect(2, row, wide, 1, cloth);
            c.Rect(width - 2 - wide, row, wide, 1, cloth.Darkened(0.15f));
            if (row == tie)
            {
                c.Rect(2, row, wide, 1, cloth.Lightened(0.35f));
                c.Rect(width - 2 - wide, row, wide, 1, cloth.Lightened(0.35f));
            }
        }

        c.Rect(2, 2, width - 4, 2, cloth.Darkened(0.28f));
        c.Rect(width / 2, 2, 1, height - 4, frame.Darkened(0.12f));
        if (flowers)
        {
            c.Rect(1, height, width - 2, 4, StreetPalette.Wood.Mid);
            c.Rect(1, height, width - 2, 1, StreetPalette.Wood.Light);
            for (int x = 2, i = 0; x < width - 3; x += 3, i++)
            {
                c.Rect(x, height - 2, 2, 2, StreetPalette.Leaf.Light);
                c.Rect(x, height - 3 - (i % 2), 2, 2, flagColors[(look + i) % flagColors.Length]);
            }
        }

        return c;
    }

    // A bedsheet hung from a rod, with a house and a sun painted on it by an unsteady hand.
    private static PixelCanvas PaintBanner(int look)
    {
        PixelCanvas c = new(24, 30);
        Color sheet = look == 0 ? StreetPalette.Hex(0xe6e0cc) : look == 1 ? StreetPalette.Hex(0xd4dce0) : StreetPalette.Hex(0xe4d4c4);
        c.Rect(0, 0, 24, 2, StreetPalette.Wood.Mid);
        c.Rect(2, 2, 20, 26, sheet);
        c.Rect(2, 2, 2, 26, sheet.Darkened(0.12f));
        c.Rect(16, 3, 1, 24, sheet.Darkened(0.08f));
        for (int x = 2; x < 22; x += 4)
        {
            c.Rect(x, 28, 2, 1 + ((x + look) % 2), sheet.Darkened(0.1f));
        }

        Color sun = StreetPalette.Hex(0xd99a22);
        c.Ellipse(12, 4, 7, 7, sun);
        c.Set(10, 7, sun);
        c.Set(20, 7, sun);
        c.Set(11, 3, sun);
        c.Set(19, 11, sun);
        Color red = StreetPalette.Hex(0xa83a30);
        for (int row = 0; row < 5; row++)
        {
            c.Rect(9 - row, 14 + row, 1 + (row * 2), 1, red);
        }

        c.Frame(5, 19, 9, 7, StreetPalette.Outline);
        c.Rect(8, 22, 3, 4, StreetPalette.Hex(0x5a3a28));
        c.Rect(4, 26, 17, 1, StreetPalette.Hex(0x4f7a46));
        return c;
    }

    private static PixelCanvas PaintTub(int look)
    {
        PixelCanvas c = new(18, 16);
        StreetRamp wood = StreetPalette.Wood;
        for (int row = 0; row < 7; row++)
        {
            int inset = row / 3;
            c.Rect(2 + inset, 9 + row, 14 - (inset * 2), 1, row == 2 || row == 5 ? StreetPalette.Iron.Mid : wood.Mid);
        }

        c.Rect(2, 9, 14, 1, wood.Light);
        c.Rect(5, 10, 1, 6, wood.Dark);
        c.Rect(11, 10, 1, 6, wood.Dark);
        SeededRandom random = SeededRandom.From(6140, look);
        for (int i = 0; i < 26; i++)
        {
            c.Rect(random.Int(2, 14), random.Int(4, 9), 2, 2, i % 2 == 0 ? StreetPalette.Leaf.Mid : StreetPalette.Leaf.Light);
        }

        Color bloom = look == 0 ? StreetPalette.Hex(0xd8503c) : look == 1 ? StreetPalette.Hex(0xe8b830) : StreetPalette.Hex(0x9a78c8);
        for (int i = 0; i < 6; i++)
        {
            int x = 3 + (i * 2) + random.Int(0, 2);
            int y = random.Int(1, 6);
            c.Rect(x, y, 2, 2, bloom);
            c.Set(x, y, bloom.Lightened(0.35f));
            c.Rect(x, y + 2, 1, 2, StreetPalette.Leaf.Dark);
        }

        return c;
    }

    private static PixelCanvas PaintSapling(int look)
    {
        PixelCanvas c = new(18, 34);
        c.Rect(3, 24, 12, 10, StreetPalette.Steel.Mid);
        c.Rect(3, 24, 12, 1, StreetPalette.Steel.Light);
        c.Rect(3, 28, 12, 1, StreetPalette.Rust.Mid);
        c.Rect(12, 25, 3, 9, StreetPalette.Steel.Dark);
        c.Rect(8, 8, 2, 16, StreetPalette.Bark.Mid);
        c.Line(8, 16, 4, 12, StreetPalette.Bark.Dark);
        c.Line(9, 13, 13, 9, StreetPalette.Bark.Dark);
        SeededRandom random = SeededRandom.From(6150, look);
        foreach ((int x, int y, int reach) in new[] { (8, 6, 5), (4, 12, 3), (13, 9, 3) })
        {
            for (int i = 0; i < reach * 5; i++)
            {
                c.Rect(x + random.Int(-reach, reach), y + random.Int(-reach, reach), 2, 2, random.Chance(0.4f) ? StreetPalette.Leaf.Light : StreetPalette.Leaf.Mid);
            }
        }

        // A rag tied to the trunk, so nobody walks off with it.
        c.Rect(7, 19, 4, 2, flagColors[look % flagColors.Length]);
        c.Rect(11, 20, 1, 3, flagColors[look % flagColors.Length]);
        return c;
    }

    // The whole household on two wheels: a rolled mattress, a chair upside down, a pot and a bundle.
    private static PixelCanvas PaintCart(int look)
    {
        PixelCanvas c = new(40, 30);
        StreetRamp wood = StreetPalette.Wood;
        c.Rect(3, 19, 30, 3, wood.Mid);
        c.Rect(3, 19, 30, 1, wood.Light);
        c.Line(33, 20, 39, 15, wood.Dark, 2);
        c.Rect(5, 22, 2, 7, wood.Dark);
        foreach (int x in new[] { 8, 24 })
        {
            c.Ellipse(x, 20, 10, 10, StreetPalette.Rubber.Mid);
            c.Ellipse(x + 2, 22, 6, 6, StreetPalette.WoodDark.Mid);
            c.Rect(x + 4, 24, 2, 2, StreetPalette.Steel.Light);
        }

        Color tick = look == 0 ? StreetPalette.Hex(0x6a86a8) : look == 1 ? StreetPalette.Hex(0xa86a6a) : StreetPalette.Hex(0x7a8a5a);
        c.Rect(5, 11, 20, 8, StreetPalette.Hex(0xd8d0bc));
        for (int x = 7; x < 24; x += 4)
        {
            c.Rect(x, 11, 1, 8, tick);
        }

        c.Ellipse(3, 11, 5, 8, StreetPalette.Hex(0xc4bca8));
        c.Rect(10, 11, 1, 8, StreetPalette.Cloth.Dark);
        c.Rect(19, 11, 1, 8, StreetPalette.Cloth.Dark);
        // The chair rides legs up.
        c.Rect(23, 9, 9, 2, wood.Light);
        c.Rect(23, 2, 1, 7, wood.Mid);
        c.Rect(31, 2, 1, 7, wood.Mid);
        c.Rect(23, 11, 9, 8, wood.Dark);
        c.Rect(25, 13, 5, 4, wood.Deep);
        c.Ellipse(9, 6, 8, 6, StreetPalette.Iron.Mid);
        c.Rect(10, 6, 6, 1, StreetPalette.Steel.Light);
        c.Ellipse(16, 6, 7, 6, flagColors[(look + 2) % flagColors.Length].Darkened(0.2f));
        c.Outline(StreetPalette.Outline);
        return c;
    }

    private static PixelCanvas PaintTable(int look)
    {
        PixelCanvas c = new(26, 22);
        StreetRamp wood = StreetPalette.WoodDark;
        c.Rect(3, 12, 2, 10, wood.Mid);
        c.Rect(21, 12, 2, 10, wood.Mid);
        Color cloth = look == 0 ? StreetPalette.Hex(0xb04840) : look == 1 ? StreetPalette.Hex(0x486a94) : StreetPalette.Hex(0x5a8058);
        c.Rect(1, 10, 24, 3, cloth);
        for (int x = 2; x < 25; x += 4)
        {
            c.Rect(x, 10, 2, 1, StreetPalette.Hex(0xe8e0d0));
            c.Rect(x + 1, 12, 2, 2, cloth.Darkened(0.2f));
        }

        // Two cups, a loaf and a jug with one flower.
        c.Rect(4, 7, 3, 3, StreetPalette.Hex(0xd8d8d0));
        c.Set(7, 8, StreetPalette.Hex(0xd8d8d0));
        c.Rect(19, 7, 3, 3, StreetPalette.Hex(0xc8a868));
        c.Ellipse(9, 6, 8, 5, StreetPalette.Hex(0xb8803c));
        c.Line(11, 7, 13, 8, StreetPalette.Hex(0x7a4c24));
        c.Rect(15, 4, 3, 6, StreetPalette.Glass.Light);
        c.Rect(16, 1, 1, 3, StreetPalette.Leaf.Mid);
        c.Rect(15, 0, 3, 2, flagColors[look % flagColors.Length]);
        return c;
    }

    private static PixelCanvas PaintBicycle(int look)
    {
        PixelCanvas c = new(32, 21);
        Color tyre = StreetPalette.Rubber.Mid;
        Color paint = flagColors[(look * 2) % flagColors.Length];
        foreach (int x in new[] { 1, 19 })
        {
            c.Ellipse(x, 8, 12, 12, tyre);
            for (int y = 9; y < 19; y++)
            {
                for (int dx = 1; dx < 11; dx++)
                {
                    if (new Vector2(dx + 0.5f - 6f, y + 0.5f - 14f).Length() < 4.5f)
                    {
                        c.Put(x + dx, y, Colors.Transparent);
                    }
                }
            }

            c.Line(x + 6, 10, x + 6, 18, StreetPalette.Steel.Dark);
            c.Line(x + 2, 14, x + 10, 14, StreetPalette.Steel.Dark);
        }

        c.Line(7, 14, 13, 6, paint, 2);
        c.Line(13, 6, 23, 6, paint, 2);
        c.Line(23, 6, 16, 14, paint, 2);
        c.Line(7, 14, 16, 14, paint);
        c.Line(13, 6, 16, 14, paint);
        c.Line(25, 14, 22, 3, StreetPalette.Steel.Mid);
        c.Rect(20, 2, 5, 1, StreetPalette.Iron.Light);
        c.Rect(10, 3, 6, 2, StreetPalette.WoodDark.Dark);
        // A basket with something green in it.
        c.Rect(24, 5, 7, 5, StreetPalette.Cloth.Mid);
        c.Rect(24, 5, 7, 1, StreetPalette.Cloth.Light);
        c.Rect(25, 3, 4, 2, StreetPalette.Leaf.Light);
        return c;
    }

    private static PixelCanvas PaintWreath(int look)
    {
        PixelCanvas c = new(12, 13);
        c.Ellipse(1, 1, 10, 10, StreetPalette.Leaf.Mid);
        for (int y = 4; y < 8; y++)
        {
            for (int x = 4; x < 8; x++)
            {
                c.Put(x, y, Colors.Transparent);
            }
        }

        foreach ((int x, int y) in new[] { (2, 3), (4, 1), (8, 2), (9, 6), (7, 9), (2, 7) })
        {
            c.Set(x, y, StreetPalette.Leaf.Light);
            c.Set(x + 1, y, StreetPalette.Leaf.Dark);
        }

        Color ribbon = flagColors[look % flagColors.Length];
        c.Rect(4, 9, 4, 2, ribbon);
        c.Rect(3, 11, 2, 2, ribbon);
        c.Rect(7, 11, 2, 2, ribbon);
        c.Set(3, 4, ribbon);
        c.Set(8, 7, ribbon);
        return c;
    }

    private static PixelCanvas PaintDrawings(int look)
    {
        PixelCanvas c = new(30, 20);
        Color white = new(0.94f, 0.94f, 0.9f, 0.9f);
        Color yellow = new(0.96f, 0.82f, 0.3f, 0.92f);
        Color blue = new(0.5f, 0.72f, 0.95f, 0.92f);
        Color pink = new(0.95f, 0.6f, 0.68f, 0.92f);
        c.Ellipse(21, 0, 7, 7, yellow);
        c.Set(19, 3, yellow);
        c.Set(29, 3, yellow);
        c.Set(24, 8, yellow);
        // A tall one, a small one and, in two of the three, a dog.
        foreach ((int x, int top, Color color) in new[] { (4, 6, white), (11, 10, look == 1 ? blue : pink) })
        {
            c.Frame(x, top, 4, 4, color);
            c.Line(x + 1, top + 4, x + 1, 15, color);
            c.Line(x - 2, top + 6, x + 4, top + 6, color);
            c.Line(x + 1, 15, x - 1, 19, color);
            c.Line(x + 1, 15, x + 3, 19, color);
        }

        if (look != 2)
        {
            c.Line(18, 15, 24, 15, white);
            c.Line(18, 15, 18, 19, white);
            c.Line(24, 15, 24, 19, white);
            c.Rect(24, 12, 3, 3, white);
            c.Set(17, 13, white);
        }
        else
        {
            c.Line(18, 12, 23, 8, pink);
            c.Line(23, 8, 28, 12, pink);
            c.Frame(19, 12, 9, 8, blue);
        }

        return c;
    }
}
