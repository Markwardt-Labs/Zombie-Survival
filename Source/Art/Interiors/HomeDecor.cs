namespace Markwardt.ZombieSurvival;

/// <summary>Painters for heavy home furniture, plants, toys and small household clutter.</summary>
internal static class HomeDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["heavy_dresser"] = HeavyDresser,
        ["heavy_bookcase"] = HeavyBookcase,
        ["heavy_table"] = HeavyTable,
        ["dining_hutch"] = DiningHutch,
        ["sofa_large"] = SofaLarge,
        ["armoire_empty"] = Armoire,
        ["upright_piano"] = UprightPiano,
        ["grandfather_clock"] = GrandfatherClock,
        ["low_shelf"] = LowShelf,
        ["fern_stand"] = FernStand,
        ["cactus_pot"] = CactusPot,
        ["dog_bed"] = DogBed,
        ["teddy_bear"] = TeddyBear,
        ["toy_blocks"] = ToyBlocks,
        ["book_pile"] = BookPile,
        ["bottles_floor"] = BottlesFloor,
        ["lantern"] = Lantern,
        ["broom_mop"] = BroomMop,
        ["ironing_board"] = IroningBoard,
        ["overturned_chair"] = OverturnedChair,
        ["stack_of_chairs"] = StackOfChairs,
    };

    public static void HeavyDresser(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 34, 6, 6, InteriorMat.From(wood.Dark));
        c.Part(40, 34, 6, 6, InteriorMat.From(wood.Dark));
        c.Part(0, 4, 48, 32, wood);
        c.Part(0, 0, 48, 6, wood);
        c.Rect(1, 1, 46, 1, wood.Hi);
        for (int row = 0; row < 3; row++)
        {
            int y = 8 + (row * 9);
            c.Part(3, y, 42, 8, InteriorMat.From(wood.Mid.Shadowed(0.05f)));
            c.Rect(5, y + 1, 38, 1, wood.Light);
            c.Rect(18, y + 3, 4, 1, InteriorPalette.Brass.Mid);
            c.Rect(26, y + 3, 4, 1, InteriorPalette.Brass.Mid);
        }

        c.Part(33, 0, 10, 3, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        c.Grime(0, 0, 48, 40, r, 0.14f, 0.08f);
        c.Dust(0, 0, 48, 40, r, 0.3f);
    }

    public static void HeavyBookcase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 50, 74, wood);
        c.Rect(3, 3, 44, 66, InteriorPalette.Hex(0x1a1418));
        for (int shelf = 0; shelf < 4; shelf++)
        {
            int y = 3 + (shelf * 16);
            c.Books(4, y + 1, 42, 14, r);
            c.Part(2, y + 15, 46, 2, wood);
        }

        c.Rect(2, 70, 46, 4, InteriorMat.From(wood.Dark).Mid);
        c.Rect(0, 0, 50, 1, wood.Hi);
        c.Dust(0, 0, 50, 74, r, 0.3f);
    }

    public static void HeavyTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 12, 6, 18, InteriorMat.From(wood.Dark));
        c.Part(55, 12, 6, 18, InteriorMat.From(wood.Dark));
        c.Part(9, 18, 46, 3, InteriorMat.From(wood.Dark));
        c.Part(0, 4, 64, 10, wood);
        c.Planks(1, 5, 62, 7, wood, r, 3);
        c.Rect(1, 5, 62, 1, wood.Hi);
        c.Rect(2, 13, 60, 1, wood.Deep);
        if (r.Randf() < 0.6f)
        {
            c.Part(24, 1, 16, 4, InteriorMat.From(InteriorPalette.Hex(0xd8d0b8)));
            c.Rect(26, 2, 12, 1, InteriorPalette.Hex(0x9a8a7a));
        }

        c.Dots(2, 4, 60, 8, InteriorPalette.Stain, 5, r);
        c.Grime(0, 0, 64, 30, r, 0.14f, 0.08f);
        c.Dust(0, 0, 64, 30, r, 0.3f);
    }

    public static void DiningHutch(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 52, 66, wood);
        c.Part(3, 4, 46, 30, InteriorMat.From(wood.Dark));
        c.Rect(4, 5, 44, 28, InteriorPalette.Hex(0x181216));
        for (int shelf = 0; shelf < 2; shelf++)
        {
            int y = 5 + (shelf * 14);
            c.Rect(4, y + 13, 44, 1, wood.Light);
            for (int plate = 0; plate < 6; plate++)
            {
                Color glaze = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xe0dcd0), InteriorPalette.Hex(0x7a9ac0), InteriorPalette.Hex(0xc8c0a8)]);
                c.Ellipse(6 + (plate * 7), y + 2, 6, 10, glaze);
                c.Rect(7 + (plate * 7), y + 4, 2, 4, glaze.Highlighted(0.3f));
            }
        }

        c.Rect(3, 4, 46, 30, InteriorPalette.Glass.Hi.WithAlpha(0.14f));
        c.Line(8, 6, 14, 20, InteriorPalette.Glass.Hi.WithAlpha(0.35f), 1);
        c.Part(0, 34, 52, 4, wood);
        for (int door = 0; door < 2; door++)
        {
            c.Part(4 + (door * 23), 40, 21, 22, InteriorMat.From(wood.Mid.Shadowed(0.04f)));
            c.Rect(7 + (door * 23), 43, 15, 16, wood.Dark);
            c.Rect(8 + (door * 23), 44, 13, 14, wood.Mid);
        }

        c.Knob(23, 48, InteriorPalette.Brass.Mid);
        c.Knob(27, 48, InteriorPalette.Brass.Mid);
        c.Part(0, 62, 52, 4, InteriorMat.From(wood.Dark));
        c.Grime(0, 0, 52, 66, r, 0.12f, 0.07f);
        c.Dust(0, 0, 52, 66, r, 0.3f);
    }

    public static void SofaLarge(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(4, 32, 5, 4, wood);
        c.Part(75, 32, 5, 4, wood);
        c.Round(0, 6, 84, 16, fab);
        c.Round(0, 12, 10, 22, fab);
        c.Round(74, 12, 10, 22, fab);
        c.Round(8, 18, 68, 15, fab);
        for (int seat = 0; seat < 3; seat++)
        {
            c.Round(10 + (seat * 22), 4, 20, 14, InteriorMat.From(fab.Mid.Highlighted(0.04f)));
            c.Round(10 + (seat * 22), 20, 21, 12, InteriorMat.From(fab.Mid.Highlighted(0.08f)));
            c.Knob(19 + (seat * 22), 10, fab.Dark);
        }

        if (r.Randf() < 0.6f)
        {
            Color pillow = InteriorPalette.Pick(r, InteriorPalette.FabricColors).Highlighted(0.1f);
            c.Round(12, 16, 9, 9, InteriorMat.From(pillow));
        }

        c.Grime(0, 0, 84, 36, r, 0.16f, 0.08f);
        c.Dust(0, 0, 84, 36, r, 0.3f);
    }

    public static void Armoire(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 68, 6, 4, InteriorMat.From(wood.Dark));
        c.Part(38, 68, 6, 4, InteriorMat.From(wood.Dark));
        c.Part(0, 4, 46, 66, wood);
        c.Part(1, 0, 44, 8, InteriorMat.From(wood.Light));
        c.Rect(10, 1, 26, 1, wood.Hi);
        c.Rect(22, 8, 2, 58, wood.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 4 + (side * 20);
            c.Part(x, 10, 18, 52, wood);
            c.Rect(x + 3, 14, 12, 14, InteriorMat.From(wood.Dark).Mid);
            c.Rect(x + 3, 34, 12, 22, InteriorMat.From(wood.Dark).Mid);
            c.Rect(x + 4, 15, 10, 12, wood.Mid.Highlighted(0.05f));
            c.Rect(x + 4, 35, 10, 20, wood.Mid.Highlighted(0.05f));
        }

        c.Knob(19, 34, InteriorPalette.Brass.Mid);
        c.Knob(25, 34, InteriorPalette.Brass.Mid);
        c.Part(4, 62, 38, 6, InteriorMat.From(wood.Dark));
        c.Grime(0, 0, 46, 72, r, 0.14f, 0.08f);
        c.Dust(0, 0, 46, 72, r, 0.3f);
    }

    public static void UprightPiano(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2a2226), InteriorPalette.Hex(0x4a2e24), InteriorPalette.Hex(0x5a4030)]));
        c.Part(2, 44, 5, 6, wood);
        c.Part(43, 44, 5, 6, wood);
        c.Part(0, 0, 50, 34, wood);
        c.Rect(4, 4, 42, 22, wood.Dark);
        c.Rect(5, 5, 40, 20, wood.Mid);
        for (int x = 8; x < 42; x += 8)
        {
            c.Rect(x, 8, 1, 14, wood.Deep);
        }

        c.Rect(18, 12, 14, 6, InteriorPalette.Hex(0xe0d8b8));
        c.Rect(20, 14, 10, 1, InteriorPalette.Hex(0x6a5a4a));
        c.Part(0, 33, 50, 4, wood);
        c.Part(3, 36, 44, 7, InteriorMat.Hex(0xe8e4d4));
        for (int x = 5; x < 46; x += 3)
        {
            c.Rect(x, 38, 1, 5, InteriorPalette.Hex(0x15131a));
        }

        c.Part(0, 42, 50, 4, wood);
        c.Part(20, 46, 10, 3, InteriorPalette.Brass);
        c.Rect(4, 0, 6, 3, InteriorPalette.Hex(0xe8b848));
        c.Grime(0, 0, 50, 50, r, 0.1f, 0.07f);
        c.Dust(0, 0, 50, 50, r, 0.35f);
    }

    public static void GrandfatherClock(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 64, 16, 6, wood);
        c.Part(5, 14, 12, 52, wood);
        c.Part(2, 2, 18, 16, wood);
        c.Part(5, 0, 12, 4, wood);
        c.Ellipse(5, 4, 12, 12, InteriorPalette.Hex(0xe0d8bc));
        c.Rect(10, 6, 1, 5, InteriorPalette.Hex(0x2a2224));
        c.Rect(11, 10, 4, 1, InteriorPalette.Hex(0x2a2224));
        c.Rect(7, 20, 8, 38, InteriorPalette.Hex(0x1a1418));
        c.Rect(8, 21, 6, 36, InteriorPalette.Glass.Hi.WithAlpha(0.12f));
        c.Rect(10, 24, 2, 26, InteriorPalette.Brass.Mid);
        c.Ellipse(8, 48, 6, 6, InteriorPalette.Brass.Light);
        c.Dust(0, 0, 22, 70, r, 0.3f);
    }

    public static void LowShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 48, 30, wood);
        c.Rect(2, 2, 44, 12, InteriorPalette.Hex(0x1a1418));
        c.Books(3, 3, 42, 10, r);
        c.Part(1, 13, 46, 2, wood);
        c.Rect(2, 16, 44, 12, InteriorPalette.Hex(0x1a1418));
        c.Goods(3, 17, 40, 10, r);
        c.Part(1, 27, 46, 3, wood);
        c.Dust(0, 0, 48, 30, r, 0.3f);
    }

    public static void FernStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat leaf = InteriorMat.From(InteriorPalette.Leaf.Mid.Shadowed(r.RandfRange(0f, 0.2f)));
        c.Part(8, 20, 6, 24, wood);
        c.Part(4, 38, 14, 6, wood);
        c.Part(3, 18, 16, 6, InteriorMat.Hex(0x8a5a3a));
        c.Ellipse(0, 0, 22, 20, leaf.Dark);
        for (int i = 0; i < 9; i++)
        {
            int x = r.RandiRange(2, 15);
            int y = r.RandiRange(1, 12);
            c.Line(11, 18, x + 3, y, i % 2 == 0 ? leaf.Mid : leaf.Light, 2);
        }

        c.Dots(1, 1, 20, 18, leaf.Hi, 12, r);
        c.Dust(0, 0, 22, 44, r, 0.15f);
    }

    public static void CactusPot(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat clay = InteriorMat.Hex(0x9a5a3c);
        c.Part(2, 16, 10, 10, clay);
        c.Rect(1, 16, 12, 2, clay.Light);
        InteriorMat green = InteriorMat.Hex(0x5a8a4a);
        c.Round(4, 2, 6, 15, green);
        c.Round(0, 7, 4, 3, green);
        c.Round(0, 4, 3, 7, green);
        c.Round(10, 8, 4, 3, green);
        c.Round(11, 5, 3, 7, green);
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(5, 8), r.RandiRange(3, 14), InteriorPalette.Hex(0xe8e0b8));
        }

        if (r.Randf() < 0.5f)
        {
            c.Set(6, 1, InteriorPalette.Hex(0xe0507a));
            c.Set(7, 1, InteriorPalette.Hex(0xe0507a));
        }
    }

    public static void DogBed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat rim = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.FabricColors));
        c.Ellipse(0, 2, 34, 10, rim.Dark);
        c.Ellipse(0, 0, 34, 9, rim.Mid);
        c.Ellipse(3, 2, 28, 6, InteriorMat.From(rim.Mid.Highlighted(0.25f)).Light);
        c.Ellipse(6, 3, 20, 4, rim.Hi.Mixed(rim.Light, 0.5f));
        c.Rect(9, 4, 4, 1, rim.Dark);
        c.Rect(20, 5, 3, 1, rim.Dark);
        if (r.Randf() < 0.5f)
        {
            c.Ellipse(24, 3, 5, 4, InteriorPalette.Hex(0xe0d8bc));
        }
    }

    public static void TeddyBear(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fur = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa8784a), InteriorPalette.Hex(0xc8a070), InteriorPalette.Hex(0x7a5438), InteriorPalette.Hex(0xd890a8)]));
        c.Round(3, 8, 9, 9, fur);
        c.Round(1, 9, 3, 5, fur);
        c.Round(11, 9, 3, 5, fur);
        c.Round(3, 15, 4, 3, fur);
        c.Round(8, 15, 4, 3, fur);
        c.Round(3, 1, 9, 8, fur);
        c.Round(2, 0, 3, 3, fur);
        c.Round(10, 0, 3, 3, fur);
        c.Ellipse(5, 5, 5, 4, fur.Hi);
        c.Set(5, 4, InteriorPalette.Hex(0x15131a));
        c.Set(9, 4, InteriorPalette.Hex(0x15131a));
        c.Set(7, 6, InteriorPalette.Hex(0x2a2224));
        c.Rect(5, 10, 5, 1, InteriorPalette.Hex(0xb8352c));
        c.Dust(0, 0, 14, 18, r, 0.3f);
    }

    public static void ToyBlocks(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 4; i++)
        {
            InteriorMat color = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            int x = (i * 5) + r.RandiRange(0, 1);
            int y = i == 1 || i == 2 ? 2 : 6;
            c.Part(x, y, 6, 6, color);
            c.Rect(x + 2, y + 2, 2, 2, color.Hi);
        }

        c.Part(7, 0, 5, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
    }

    public static void BookPile(PixelCanvas c, RandomNumberGenerator r)
    {
        int y = 13;
        for (int i = 0; i < 4; i++)
        {
            InteriorMat cover = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors));
            int w = r.RandiRange(14, 20);
            int x = r.RandiRange(0, 22 - w);
            c.Part(x, y - 3, w, 4, cover);
            c.Rect(x + 1, y - 2, w - 2, 1, InteriorPalette.Hex(0xe8e0c8));
            y -= 3;
        }

        c.Dust(0, 0, 22, 14, r, 0.3f);
    }

    public static void BottlesFloor(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] glass = [InteriorPalette.Hex(0x3a6a3a), InteriorPalette.Hex(0x7a4a2a), InteriorPalette.Hex(0x4a7a9a)];
        for (int i = 0; i < 4; i++)
        {
            Color color = InteriorPalette.Pick(r, glass);
            if (i == 2)
            {
                c.Line(7, 12, 14, 11, color, 3);
                c.Rect(14, 11, 2, 2, color.Shadowed(0.4f));
                continue;
            }

            c.Bottle(1 + (i * 4), 3 + (i % 2), 10 - (i % 2), color, i == 0);
        }
    }

    public static void Lantern(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat iron = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4c525e), InteriorPalette.Hex(0x6a4a34), InteriorPalette.Hex(0x45584a)]));
        Color glass = r.Randf() < 0.5f ? InteriorPalette.Hex(0x3a3a40) : InteriorPalette.Hex(0xa08040);

        // A wire handle, a vented cap, the glass chimney between two guard rails and the fuel tank under it.
        c.Line(3, 3, 5, 0, InteriorPalette.Steel.Light, 1);
        c.Line(6, 0, 8, 3, InteriorPalette.Steel.Mid, 1);
        c.Rect(4, 3, 4, 1, iron.Light);
        c.Rect(2, 4, 8, 2, iron.Mid);
        c.Rect(2, 4, 8, 1, iron.Hi);
        c.Rect(3, 6, 6, 6, InteriorPalette.Glass.Dark);
        c.Rect(4, 6, 4, 6, glass);
        c.Set(4, 7, glass.Highlighted(0.45f));
        c.Set(4, 8, glass.Highlighted(0.3f));
        c.Rect(2, 6, 1, 6, iron.Mid);
        c.Rect(9, 6, 1, 6, iron.Dark);
        c.Rect(2, 9, 1, 1, iron.Hi);
        c.Rect(1, 12, 10, 4, iron.Mid);
        c.Rect(1, 12, 10, 1, iron.Light);
        c.Rect(1, 15, 10, 1, iron.Deep);
        c.Rect(8, 13, 2, 1, InteriorPalette.Brass.Light);
    }

    public static void BroomMop(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Line(3, 0, 5, 34, wood.Mid, 1);
        c.Rect(3, 0, 1, 34, wood.Light);
        c.Line(9, 2, 8, 30, wood.Dark, 1);
        c.Polygon([new Vector2I(1, 33), new Vector2I(8, 33), new Vector2I(10, 43), new Vector2I(0, 43)], InteriorPalette.Hex(0xc8a850));
        c.Rect(1, 33, 8, 2, InteriorPalette.Hex(0x4a5a8a));
        c.Polygon([new Vector2I(7, 28), new Vector2I(12, 28), new Vector2I(12, 38), new Vector2I(7, 38)], InteriorPalette.Hex(0xd8d4c4));
        c.Dots(0, 33, 12, 10, InteriorPalette.Hex(0x8a7030), 6, r);
        c.Dust(0, 0, 12, 44, r, 0.1f);
    }

    public static void IroningBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        InteriorMat cover = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc8c0a0), InteriorPalette.Hex(0x9ab0c0), InteriorPalette.Hex(0xd0a0a8)]));
        c.Line(14, 12, 40, 28, steel.Mid, 1);
        c.Line(40, 12, 14, 28, steel.Dark, 1);
        c.Polygon([new Vector2I(0, 7), new Vector2I(40, 4), new Vector2I(54, 7), new Vector2I(40, 12), new Vector2I(0, 12)], cover.Mid);
        c.Rect(0, 7, 50, 1, cover.Hi);
        c.Rect(2, 11, 48, 1, cover.Dark);
        c.Part(8, 1, 12, 5, InteriorMat.Hex(0xb8bcc4));
        c.Rect(18, 0, 3, 2, InteriorPalette.Hex(0x2a2a30));
        c.Rect(10, 3, 6, 1, InteriorPalette.Hex(0x7a4a2a));
        c.Dust(0, 0, 54, 30, r, 0.2f);
    }

    public static void OverturnedChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 8, 18, 5, wood);
        c.Part(15, 2, 4, 12, wood);
        c.Line(3, 13, 1, 17, wood.Dark, 2);
        c.Line(18, 13, 20, 17, wood.Dark, 2);
        c.Line(6, 5, 12, 1, wood.Mid, 2);
        c.Rect(3, 9, 16, 1, wood.Hi);
        c.Grime(0, 0, 22, 18, r, 0.15f, 0.08f);
    }

    public static void StackOfChairs(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.DarkSteel;
        InteriorMat seat = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a5a3a), InteriorPalette.Hex(0x4a5a6a), InteriorPalette.Hex(0x6a3a3a)]));
        c.Rect(3, 22, 2, 22, frame.Mid);
        c.Rect(19, 22, 2, 22, frame.Mid);
        c.Rect(3, 0, 2, 12, frame.Mid);
        for (int i = 0; i < 4; i++)
        {
            int y = 4 + (i * 8);
            c.Part(2, y + 4, 20, 4, seat);
            c.Part(4, y, 16, 4, InteriorMat.From(seat.Mid.Shadowed(0.1f)));
        }

        c.Rect(3, 40, 2, 4, InteriorPalette.Rubber.Mid);
        c.Rect(19, 40, 2, 4, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 24, 44, r, 0.3f);
    }
}
