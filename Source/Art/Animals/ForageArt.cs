namespace Markwardt.ZombieSurvival;

/// <summary>Paints the foraging places of the streets: ponds, berry bushes, herb patches, mushroom logs, wild onions, apple trees, nettles, rain barrels, snares and what comes out of the water.</summary>
public static partial class ForageArt
{
    /// <summary>The width of a pond picture.</summary>
    public static readonly int PondWidth = 84;

    /// <summary>The height of a pond picture.</summary>
    public static readonly int PondHeight = 30;

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the picture of a pond; its foot is the bottom middle.</summary>
    public static Texture2D Pond(int variant)
        => Cached($"pond{variant % 3}", () => PaintPond(variant % 3));

    /// <summary>Returns the picture of a plant site, with its fruit or picked bare until it regrows; its foot is the bottom middle.</summary>
    public static Texture2D Plant(PlantKind kind, int variant, bool picked = false)
        => Plant(kind, variant, picked ? ForageLook.PlantBare : ForageLook.PlantRipe);

    /// <summary>Returns the picture of a plant site at a stage of <see cref="ForageLook.PlantStage"/>: ripe, bare or sprouting new growth; its foot is the bottom middle.</summary>
    public static Texture2D Plant(PlantKind kind, int variant, int stage)
        => Cached($"plant{kind}{variant % 2}{Math.Clamp(stage, 0, 2)}", () => PaintPlant(kind, variant % 2, Math.Clamp(stage, 0, 2)));

    /// <summary>Returns the picture of a rain barrel holding a number of water units, from dry to full; its foot is the bottom middle.</summary>
    public static Texture2D Barrel(int units = 0)
        => Cached($"barrel{ForageLook.BarrelLevel(units)}", () => PaintBarrel(ForageLook.BarrelLevel(units)));

    /// <summary>Returns the picture of the tin bucket that stands by a barrel holding water; its foot is the bottom middle.</summary>
    public static Texture2D BarrelBucket()
        => Cached("barrelbucket", PaintBarrelBucket);

    /// <summary>Returns the picture of a drop of water falling from the downpipe of a barrel.</summary>
    public static Texture2D Drip()
        => Cached("drip", PaintDrip);

    /// <summary>Returns the picture of a snare, empty or with the animal it caught.</summary>
    public static Texture2D SnareSet(SnareGame? caught)
        => Cached($"snare{caught}", () => PaintSnare(caught));

    /// <summary>Returns the picture of a bobber floating on the water, with the feathers of a lure tied to it or without.</summary>
    public static Texture2D Bobber(bool lure = false)
        => Cached($"bobber{lure}", () => PaintBobber(lure));

    /// <summary>Returns the picture of what is left lying by a stripped wreck: a wheel pulled off, the bricks it stands on instead, a pried panel, torn wiring and bolts; its foot is the bottom middle.</summary>
    public static Texture2D StrippedParts(int variant)
        => Cached($"stripped{variant % 2}", () => PaintStrippedParts(variant % 2));

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = paint().ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    private static PixelCanvas PaintStrippedParts(int variant)
    {
        PixelCanvas c = new(84, 24);
        Color edge = StreetPalette.Hex(0x141418);
        Color rubber = StreetPalette.Hex(0x2a2a30);
        Color rim = StreetPalette.Hex(0xa8acb4);
        Color brick = StreetPalette.Hex(0x9c4a34);
        Color panel = StreetPalette.Hex(variant == 0 ? 0x6a7f96 : 0x8a6a50);
        Color rust = StreetPalette.Hex(0x8c5a30);
        c.Ellipse(1, 17, 82, 7, new Color(0f, 0f, 0f, 0.22f));

        // The wheel that came off, lying flat with its rim up.
        c.Ellipse(2, 9, 24, 13, edge);
        c.Ellipse(3, 10, 22, 10, rubber);
        c.Ellipse(8, 12, 12, 6, rim);
        c.Ellipse(11, 13, 6, 3, edge);
        c.Rect(5, 12, 4, 1, rubber.Lightened(0.25f));

        // The stack of bricks that took its place.
        for (int row = 0; row < 3; row++)
        {
            int x = 29 + (row % 2);
            int y = 13 - (row * 5);
            c.Rect(x, y, 12, 6, edge);
            c.Rect(x + 1, y + 1, 10, 4, brick);
            c.Rect(x + 1, y + 1, 10, 1, brick.Lightened(0.25f));
        }

        // A panel levered off and left face up, and the wiring torn out with it.
        c.Polygon([new Vector2I(47, 20), new Vector2I(54, 8), new Vector2I(72, 10), new Vector2I(68, 22)], edge);
        c.Polygon([new Vector2I(49, 19), new Vector2I(55, 9), new Vector2I(70, 11), new Vector2I(66, 20)], panel);
        c.Line(56, 11, 68, 12, panel.Lightened(0.3f));
        c.Rect(58, 14, 5, 2, edge);
        c.Line(70, 18, 76, 14, StreetPalette.Hex(0xc23a30));
        c.Line(70, 20, 79, 19, StreetPalette.Hex(0xe0b83a));
        c.Line(72, 16, 80, 22, StreetPalette.Hex(0x3a6ab8));
        c.Rect(78, 11, 4, 4, edge);
        c.Rect(79, 12, 2, 2, rust);

        // Loose bolts and a spanner left behind.
        foreach ((int x, int y) in new[] { (27, 21), (43, 22), (45, 18), (76, 22) })
        {
            c.Rect(x, y, 2, 2, rim);
        }

        c.Line(14, 22, 24, 22, rim);
        c.Rect(23, 20, 3, 2, rim);
        return c;
    }

    private static PixelCanvas PaintPond(int variant)
    {
        PixelCanvas c = new(PondWidth, PondHeight);
        StreetRamp stone = StreetRamp.Hex(0x7c7a78);
        Color deep = StreetPalette.Hex(0x244c64);
        Color mid = StreetPalette.Hex(0x3a7690);
        Color light = StreetPalette.Hex(0x78b4c8);
        Color glint = StreetPalette.Hex(0xd8f0f6);
        int cx = 42;
        c.Ellipse(2, 5, 80, 24, stone.Dark);
        c.Ellipse(3, 4, 78, 23, stone.Mid);
        for (int i = 0; i < 26; i++)
        {
            float angle = i / 26f * MathF.Tau;
            int x = cx + (int)(MathF.Cos(angle) * 38f);
            int y = 16 + (int)(MathF.Sin(angle) * 11.5f);
            if ((i + variant) % 3 != 0)
            {
                c.Rect(x - 1, y - 1, 3, 2, i % 2 == 0 ? stone.Light : stone.Dark);
            }
        }

        c.Ellipse(6, 6, 72, 19, deep);
        c.Ellipse(7, 7, 70, 15, mid);
        c.Ellipse(11, 8, 52, 8, light.WithAlpha(0.55f));
        c.Line(18 + variant, 12, 30 + variant, 12, glint);
        c.Line(48, 15, 58, 15, glint);
        c.Line(30, 17, 36, 17, light);
        c.Ellipse(55 - (variant * 6), 9, 8, 4, StreetPalette.Hex(0x4c7a3a));
        c.Set(58 - (variant * 6), 10, StreetPalette.Hex(0xe8c8d8));
        c.Ellipse(20, 17, 6, 3, StreetPalette.Hex(0x5a8a42));
        for (int i = 0; i < 6; i++)
        {
            int x = 8 + (i * 13) + ((i + variant) % 3);
            int y = i % 2 == 0 ? 5 : 22;
            c.Line(x, y, x - 1, y - 6, StreetPalette.Hex(0x4a6a34));
            c.Line(x + 2, y, x + 3, y - 5, StreetPalette.Hex(0x5e8044));
            c.Rect(x - 1, y - 8, 2, 3, StreetPalette.Hex(0x6a4a30));
        }

        c.Outline(StreetPalette.Hex(0x1c2a30));
        return c;
    }

    private static PixelCanvas PaintPlant(PlantKind kind, int variant, int stage)
    {
        PixelCanvas c = kind switch
        {
            PlantKind.Apples => new(56, 77),
            PlantKind.Pumpkins => new(48, 30),
            PlantKind.Tomatoes => new(40, 46),
            PlantKind.Sweetcorn => new(44, 56),
            PlantKind.Grapes => new(50, 54),
            _ => new(40, 34),
        };
        switch (kind)
        {
            case PlantKind.Berries:
                Bush(c, variant, stage);
                break;
            case PlantKind.Herbs:
                Herbs(c, variant, stage);
                break;
            case PlantKind.Onions:
                Onions(c, variant, stage);
                break;
            case PlantKind.Apples:
                AppleTree(c, variant, stage);
                break;
            case PlantKind.Nettles:
                Nettles(c, variant, stage);
                break;
            case PlantKind.Pumpkins:
                Pumpkins(c, variant, stage);
                break;
            case PlantKind.Tomatoes:
                Tomatoes(c, variant, stage);
                break;
            case PlantKind.Sweetcorn:
                Sweetcorn(c, variant, stage);
                break;
            case PlantKind.Grapes:
                Grapes(c, variant, stage);
                break;
            default:
                Mushrooms(c, variant, stage);
                break;
        }

        c.Outline(StreetPalette.OutlineLeaf);
        return c;
    }

    private static void Bush(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetPalette.Leaf;
        RandomNumberGenerator r = StreetPalette.Random(9700 + variant);
        c.Line(18, 32, 12, 22, StreetPalette.Bark.Dark, 2);
        c.Line(19, 32, 20, 18, StreetPalette.Bark.Mid, 2);
        c.Line(20, 32, 28, 22, StreetPalette.Bark.Dark, 2);
        StreetFoliage.Crown(c, r, [(20, 22, 13, 8), (11, 20, 9, 8), (29, 20, 9, 8), (14, 13, 8, 6), (25, 12, 8, 6), (20, 9, 7, 5), (12, 26, 7, 4), (28, 26, 7, 4)], leaf);

        if (stage != ForageLook.PlantRipe)
        {
            // Stripped canes: the leaves stay, a few torn stalks and one fallen berry on the ground remain.
            c.Line(11, 20, 9, 25, leaf.Deep);
            c.Line(24, 18, 27, 24, leaf.Deep);
            c.Rect(30, 30, 2, 2, variant == 0 ? StreetPalette.Hex(0x8a2230) : StreetPalette.Hex(0x362a70));
            if (stage == ForageLook.PlantSprouting)
            {
                // New growth: hard green berries and a pale flower or two where the fruit was.
                for (int i = 0; i < 6; i++)
                {
                    c.Set(8 + ((i * 11 + variant * 5) % 24), 11 + ((i * 7 + 3) % 15), leaf.Light);
                }

                c.Set(14, 12, StreetPalette.Hex(0xf0ecdc));
                c.Set(25, 16, StreetPalette.Hex(0xf0ecdc));
            }

            return;
        }

        Color berry = variant == 0 ? StreetPalette.Hex(0xc02a3a) : StreetPalette.Hex(0x4a3a9a);
        // Hanging in threes and twos at places picked by hand: a formula lines them up into dashes.
        foreach ((int x, int y) in new[] { (10, 17), (24, 11), (17, 25), (29, 22) })
        {
            int left = x + (variant == 0 ? 0 : 2);
            foreach ((int dx, int dy) in new[] { (0, 0), (3, 1), (1, 3) }.Take(y < 20 ? 3 : 2))
            {
                c.Rect(left + dx, y + dy, 2, 2, berry);
                c.Set(left + dx, y + dy, berry.Lightened(0.5f));
            }
        }
    }

    private static void Herbs(PixelCanvas c, int variant, int stage)
    {
        StreetRamp leaf = StreetRamp.Hex(0x5c8a46);
        c.Ellipse(8, 26, 24, 7, StreetPalette.Hex(0x5a4a30));
        for (int i = 0; i < 9; i++)
        {
            int x = 8 + (i * 3);
            int height = stage == ForageLook.PlantRipe ? 12 + ((i * 5 + variant * 2) % 11) : stage == ForageLook.PlantSprouting ? 7 + (i % 4) : 3 + (i % 3);
            c.Line(x, 29, x + ((i % 3) - 1) * 2, 29 - height, i % 2 == 0 ? leaf.Mid : leaf.Light, 2);
            c.Ellipse(x - 2 + ((i % 3) - 1), 27 - height, 5, 4, i % 2 == 0 ? leaf.Light : leaf.Mid);
        }

        if (stage != ForageLook.PlantRipe)
        {
            return;
        }

        Color flower = variant == 0 ? StreetPalette.Hex(0xe8e0f4) : StreetPalette.Hex(0xb48ad8);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(10 + (i * 6), 8 + ((i * 7) % 9), 2, 2, flower);
        }
    }

    private static void Mushrooms(PixelCanvas c, int variant, int stage)
    {
        StreetRamp wood = StreetRamp.Hex(0x6a4c36);
        c.Ellipse(2, 22, 36, 11, wood.Dark);
        c.Rect(4, 23, 32, 7, wood.Mid);
        c.Rect(4, 23, 32, 2, wood.Light);
        c.Ellipse(1, 23, 6, 8, wood.Light);
        c.Ellipse(2, 24, 3, 5, wood.Deep);
        c.Line(12, 27, 18, 27, wood.Deep);
        c.Line(24, 28, 31, 28, wood.Deep);
        c.Ellipse(6, 29, 10, 4, StreetPalette.Hex(0x4c6a3a));
        c.Ellipse(24, 29, 12, 4, StreetPalette.Hex(0x4c6a3a));
        Color cap = variant == 0 ? StreetPalette.Hex(0xb4703a) : StreetPalette.Hex(0xc8b08a);
        (int X, int Y, int W)[] heads = [(8, 14, 9), (20, 11, 11), (28, 17, 7), (14, 19, 6)];
        foreach ((int x, int y, int w) in heads)
        {
            if (stage != ForageLook.PlantRipe)
            {
                // Only the cut stumps stay in the bark; new pinheads show on them as it regrows.
                c.Rect(x + (w / 2) - 1, 20, 3, 3, StreetPalette.Hex(0xe8dcc0));
                if (stage == ForageLook.PlantSprouting)
                {
                    c.Rect(x + (w / 2) - 1, 18, 3, 2, cap.Lightened(0.2f));
                    c.Set(x + (w / 2), 17, cap);
                }

                continue;
            }

            c.Rect(x + (w / 2) - 1, y + 4, 3, 22 - y - 2, StreetPalette.Hex(0xe8dcc0));
            c.Ellipse(x, y, w, 6, cap);
            c.Rect(x + 1, y + 1, w - 3, 1, cap.Lightened(0.35f));
            c.Set(x + 3, y + 3, StreetPalette.Hex(0xf2ead8));
        }
    }

    private static PixelCanvas PaintBarrel(int units)
    {
        PixelCanvas c = new(24, 34);
        StreetRamp wood = StreetRamp.Hex(0x7a5a3c);
        StreetRamp iron = StreetPalette.Iron;
        c.Rect(4, 8, 16, 24, wood.Mid);
        c.Ellipse(3, 14, 18, 14, wood.Mid);
        c.Rect(4, 10, 3, 21, wood.Light);
        c.Rect(17, 10, 3, 21, wood.Dark);
        for (int x = 8; x < 17; x += 3)
        {
            c.Rect(x, 10, 1, 21, wood.Dark);
        }

        c.Rect(3, 12, 18, 2, iron.Mid);
        c.Rect(3, 26, 18, 2, iron.Mid);
        c.Rect(3, 12, 18, 1, iron.Light);
        c.Ellipse(3, 4, 18, 8, wood.Dark);
        if (units <= 0)
        {
            // Dry: the mouth shows the dark inside and a damp ring.
            c.Ellipse(5, 5, 14, 5, StreetPalette.Hex(0x1c1410));
            c.Line(7, 6, 11, 6, wood.Dark);
        }
        else
        {
            // The water climbs toward the rim as the barrel fills.
            c.Ellipse(5, 5, 14, 5, StreetPalette.Hex(0x1c1410));
            Color water = StreetPalette.Hex(0x3a7aa0).Lightened(0.05f + (units * 0.04f));
            int rise = units * 2;
            c.Ellipse(5, 9 - Math.Min(4, rise), 14, 1 + Math.Min(4, rise), water);
            c.Line(8, 7, 13, 7, StreetPalette.Hex(0xc8e8f4));
        }

        // A rusted downpipe from the gutter above ends over the mouth.
        StreetRamp pipe = StreetPalette.Iron;
        c.Rect(20, 0, 2, 5, pipe.Dark);
        c.Rect(20, 0, 1, 5, pipe.Light);
        c.Line(20, 5, 16, 6, pipe.Mid, 2);
        c.Set(16, 7, pipe.Deep);

        // A gauge of four pips on the staves: one lights up per unit of water.
        for (int i = 0; i < ForageRules.BarrelCapacity; i++)
        {
            c.Rect(8 + (i * 3), 19, 2, 3, i < units ? StreetPalette.Hex(0x5ab4e0) : StreetPalette.Hex(0x3a2e28));
        }

        c.Rect(4, 31, 3, 2, StreetPalette.Hex(0x1c1620));
        c.Rect(17, 31, 3, 2, StreetPalette.Hex(0x1c1620));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintBarrelBucket()
    {
        PixelCanvas c = new(11, 10);
        StreetRamp iron = StreetPalette.Iron;
        c.Rect(1, 2, 9, 7, iron.Mid);
        c.Rect(1, 2, 2, 7, iron.Light);
        c.Rect(8, 2, 2, 7, iron.Dark);
        c.Rect(2, 4, 7, 1, iron.Dark);
        c.Rect(2, 7, 7, 1, iron.Dark);
        c.Rect(2, 1, 7, 2, StreetPalette.Hex(0x3a7aa0));
        c.Line(1, 2, 5, 0, iron.Dark);
        c.Line(9, 2, 5, 0, iron.Dark);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintDrip()
    {
        PixelCanvas c = new(2, 3);
        c.Rect(0, 0, 2, 2, StreetPalette.Hex(0x7ac0e0));
        c.Set(0, 2, StreetPalette.Hex(0xc8e8f4));
        return c;
    }

    private static PixelCanvas PaintSnare(SnareGame? caught)
    {
        PixelCanvas c = new(26, 18);
        StreetRamp wire = StreetPalette.Steel;
        c.Rect(3, 4, 2, 12, StreetPalette.Wood.Mid);
        c.Rect(3, 4, 1, 12, StreetPalette.Wood.Light);
        c.Ellipse(8, 7, 14, 9, wire.Dark);
        c.Ellipse(9, 8, 12, 7, new Color(0, 0, 0, 0));
        c.Line(4, 6, 9, 9, wire.Mid);
        c.Set(14, 7, wire.Glint);
        c.Set(19, 11, wire.Glint);
        switch (caught)
        {
            case SnareGame.Rabbit:
                Color fur = StreetPalette.Hex(0x9a8a78);
                c.Ellipse(10, 9, 10, 6, fur);
                c.Ellipse(18, 7, 5, 5, fur);
                c.Rect(19, 3, 1, 5, fur);
                c.Rect(21, 3, 1, 5, fur);
                c.Rect(9, 11, 2, 2, StreetPalette.Hex(0xf0ece4));
                c.Set(21, 8, StreetPalette.Outline);
                break;
            case SnareGame.Rat:
                Color grey = StreetPalette.Hex(0x5e5660);
                Color tail = StreetPalette.Hex(0xc8948c);
                c.Ellipse(11, 10, 9, 5, grey);
                c.Ellipse(18, 10, 5, 4, grey);
                c.Set(23, 12, tail);
                c.Set(20, 9, tail);
                c.Line(11, 13, 6, 15, tail);
                c.Set(21, 11, StreetPalette.Outline);
                break;
            case SnareGame.Squirrel:
                Color red = StreetPalette.Hex(0xb0602c);
                c.Ellipse(11, 9, 8, 6, red);
                c.Ellipse(17, 8, 5, 5, red);
                c.Ellipse(5, 8, 7, 8, red.Lightened(0.15f));
                c.Set(18, 7, red);
                c.Set(20, 7, red);
                c.Set(20, 10, StreetPalette.Outline);
                c.Rect(13, 13, 4, 1, StreetPalette.Hex(0xe8dcc0));
                break;
            case SnareGame.Pigeon:
                Color slate = StreetPalette.Hex(0x8a94a8);
                c.Ellipse(9, 9, 12, 7, slate);
                c.Ellipse(18, 7, 5, 5, slate.Darkened(0.2f));
                c.Rect(18, 11, 3, 2, StreetPalette.Hex(0x4c7a6a));
                c.Polygon([new(10, 11), new(4, 15), new(9, 15), new(16, 12)], slate.Darkened(0.3f));
                c.Set(23, 9, StreetPalette.Hex(0xe0a040));
                c.Set(21, 8, StreetPalette.Outline);
                c.Set(7, 16, StreetPalette.Hex(0xd8dce4));
                c.Set(15, 16, StreetPalette.Hex(0xd8dce4));
                break;
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintBobber(bool lure)
    {
        PixelCanvas c = new(8, 10);
        c.Ellipse(1, 3, 6, 6, StreetPalette.Hex(0xe8e4dc));
        c.Rect(1, 5, 6, 2, StreetPalette.Hex(0xc8342c));
        c.Rect(3, 0, 2, 4, StreetPalette.Hex(0xc8342c));
        c.Set(2, 4, StreetPalette.Hex(0xffffff));
        if (lure)
        {
            c.Set(1, 0, StreetPalette.Hex(0xf2f2ea));
            c.Set(2, 1, StreetPalette.Hex(0xf2f2ea));
            c.Set(6, 0, StreetPalette.Hex(0x5ac0a0));
            c.Set(5, 1, StreetPalette.Hex(0x5ac0a0));
            c.Set(6, 2, StreetPalette.Hex(0x8a94a8));
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }
}
