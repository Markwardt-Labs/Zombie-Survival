namespace Markwardt.ZombieSurvival;

/// <summary>Further shapes of the small things that turn up in room after room: bags, tins, buckets, plants, chairs and tables. Looks 0 to 2 are the original painter in its colors; looks 3 to 5 are different things of the same size and use, so two rooms side by side stop showing the same one. Placement never changes.</summary>
internal static partial class ClutterVariety
{
    /// <summary>How many looks most of these props have.</summary>
    public static readonly int Looks = 6;

    /// <summary>The pieces that crowd a room, which have two further shapes.</summary>
    private static readonly HashSet<string> crowding = ["trash_bag", "laundry_hamper"];

    /// <summary>Returns how many looks one of these props has.</summary>
    public static int LooksOf(string propId)
        => crowding.Contains(propId) ? Looks + 2 : Looks;

    /// <summary>The first look painted here rather than by the prop's own painter.</summary>
    public static readonly int First = 3;

    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> painters = new()
    {
        ["ice_chest"] = IceChest,
        ["trash_bag"] = TrashBag,
        ["bucket"] = Bucket,
        ["backpack_floor"] = Backpack,
        ["duffel_bag"] = Duffel,
        ["suitcase"] = Suitcase,
        ["shopping_bags"] = ShoppingBags,
        ["laundry_hamper"] = Hamper,
        ["wet_floor_sign"] = WetFloorSign,
        ["bin"] = Bin,
        ["paint_cans"] = PaintCans,
        ["gas_can"] = GasCan,
        ["oil_drum"] = OilDrum,
        ["lantern"] = Lantern,
        ["book_pile"] = BookPile,
        ["teddy_bear"] = Doll,
        ["toy_blocks"] = Toys,
        ["dog_bed"] = DogBed,
        ["fern_stand"] = PlantStand,
        ["cactus_pot"] = SmallPlant,
        ["plant"] = TallPlant,
        ["chair"] = Chair,
        ["overturned_chair"] = FallenChair,
        ["heavy_table"] = Table,
        ["hand_truck"] = HandTruck,
        ["mop_bucket"] = MopBucket,
        ["broom_mop"] = Broom,
    };

    /// <summary>Gets the prop ids that have these further shapes.</summary>
    public static IReadOnlyCollection<string> Ids => painters.Keys;

    /// <summary>Returns whether a prop id has further shapes.</summary>
    public static bool Has(string propId)
        => painters.ContainsKey(propId);

    /// <summary>Paints one of the further shapes, <see cref="First"/> to <see cref="Looks"/> minus one.</summary>
    public static void Paint(string propId, PixelCanvas c, RandomNumberGenerator r, int look)
        => painters[propId](c, r, look);

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static InteriorMat Mat(int rgb)
        => InteriorMat.Hex(rgb);

    private static InteriorMat PickMat(RandomNumberGenerator r, params int[] colors)
        => InteriorMat.Hex(InteriorPalette.Pick(r, colors));

    private static void IceChest(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat shell = PickMat(r, 0x3a6a9a, 0xb8352c, 0x4a8a5a, 0xc07a30);
        InteriorMat white = Mat(0xdcdcd4);
        if (look == 3)
        {
            // Lid thrown back, a few warm cans left inside.
            c.Part(3, 0, 24, 7, white);
            c.Part(0, 7, 28, 11, shell);
            c.Rect(2, 8, 24, 4, Hex(0x1c2830));
            for (int x = 3; x < 24; x += 5)
            {
                Color can = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
                c.Rect(x, 7, 4, 4, can);
                c.Rect(x, 7, 4, 1, InteriorPalette.Steel.Hi);
            }

            c.Rect(3, 14, 8, 2, white.Mid);
        }
        else if (look == 4)
        {
            // A soft cooler bag with a strap.
            c.Line(5, 6, 9, 0, shell.Dark);
            c.Line(9, 0, 18, 0, shell.Dark);
            c.Line(18, 0, 22, 6, shell.Dark);
            c.Round(1, 5, 26, 13, shell);
            c.Rect(3, 8, 22, 1, Hex(0x1a1820));
            c.Rect(20, 8, 2, 3, InteriorPalette.Steel.Hi);
            c.Part(7, 10, 13, 6, InteriorMat.From(shell.Mid.Shadowed(0.15f)));
        }
        else
        {
            // A tall wheeled cooler with a pull handle.
            c.Rect(1, 1, 2, 9, InteriorPalette.Steel.Mid);
            c.Rect(1, 1, 7, 2, InteriorPalette.Steel.Light);
            c.Part(5, 2, 21, 14, shell);
            c.Part(4, 1, 23, 5, white);
            c.Rect(8, 9, 14, 1, shell.Light);
            c.Rect(8, 12, 14, 1, shell.Deep);
            c.Ellipse(5, 13, 5, 5, InteriorPalette.Rubber.Mid);
            c.Ellipse(21, 13, 5, 5, InteriorPalette.Rubber.Mid);
        }

        c.Dust(0, 0, 28, 18, r, 0.25f);
    }

    private static void TrashBag(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat bag = PickMat(r, 0x2a2a32, 0x35402f, 0x3a3a46);
        if (look == 6)
        {
            // A white kitchen bag, tied tall, its red drawstring showing.
            InteriorMat white = Mat(0xc8c8c0);
            c.Ellipse(3, 7, 14, 13, white.Mid);
            c.Ellipse(5, 8, 8, 7, white.Light);
            c.Polygon([new(7, 9), new(8, 2), new(12, 4), new(13, 9)], white.Mid);
            c.Rect(7, 5, 7, 2, Hex(0xc04038));
            c.Line(12, 6, 16, 11, Hex(0xc04038));
            c.Line(9, 14, 12, 18, white.Dark);
            c.Dust(0, 0, c.Width, c.Height, r, 0.2f);
            return;
        }

        if (look == 7)
        {
            // Dumped open at the neck, peelings and a boot across the floor.
            c.Ellipse(1, 7, 13, 12, bag.Mid);
            c.Ellipse(2, 8, 7, 6, bag.Light);
            c.Polygon([new(11, 11), new(15, 9), new(15, 18), new(11, 17)], bag.Deep);
            c.Rect(13, 16, 7, 4, Hex(0x8a9a4a));
            c.Rect(15, 14, 3, 3, Hex(0xd89040));
            c.Rect(16, 11, 3, 7, Hex(0x5a3a28));
            c.Rect(16, 16, 4, 3, Hex(0x5a3a28));
            c.Dust(0, 0, c.Width, c.Height, r, 0.2f);
            return;
        }

        if (look == 3)
        {
            // Two small tied sacks leaning on each other.
            c.Ellipse(8, 5, 12, 15, bag.Dark);
            c.Ellipse(9, 6, 7, 8, bag.Mid);
            c.Rect(13, 2, 3, 4, bag.Mid);
            c.Ellipse(0, 9, 12, 11, bag.Mid);
            c.Ellipse(1, 10, 7, 6, bag.Light);
            c.Rect(5, 6, 3, 4, bag.Mid);
            c.Line(6, 6, 3, 5, bag.Dark);
            c.Rect(4, 12, 3, 1, bag.Hi);
        }
        else if (look == 4)
        {
            // Split down the side, tins and paper spilling out.
            c.Ellipse(0, 3, 14, 16, bag.Mid);
            c.Ellipse(1, 4, 8, 8, bag.Light);
            c.Rect(5, 1, 3, 4, bag.Mid);
            c.Polygon([new(9, 10), new(14, 13), new(11, 18)], bag.Deep);
            c.Part(12, 14, 4, 5, InteriorPalette.Steel);
            c.Rect(13, 16, 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Rect(15, 17, 5, 3, Hex(0xd8d0b8));
            c.Rect(16, 18, 3, 1, Hex(0x9a8a7a));
            c.Rect(10, 18, 3, 2, Hex(0xa0804f));
        }
        else
        {
            // A paper sack of rubbish, tins and a bottle poking out.
            InteriorMat paper = Mat(0xa8845a);
            c.Rect(6, 3, 3, 6, Hex(0x3a6a3a));
            c.Part(10, 4, 5, 6, InteriorPalette.Steel);
            c.Polygon([new(2, 7), new(18, 7), new(16, 20), new(4, 20)], paper.Mid);
            c.Polygon([new(2, 7), new(6, 9), new(10, 7), new(14, 10), new(18, 7), new(18, 6), new(2, 6)], paper.Light);
            c.Line(7, 10, 8, 18, paper.Dark);
            c.Line(13, 11, 12, 19, paper.Dark);
            c.Rect(5, 13, 3, 3, paper.Deep.Mixed(paper.Dark, 0.5f));
        }

        c.Dots(0, 0, 20, 20, Hex(0xb8b09c), 2, r);
    }

    private static void Bucket(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat metal = PickMat(r, 0x8a929c, 0xb8352c, 0x3a5f8a, 0xc0a040);
        if (look == 3)
        {
            // A brush standing in it and a rag over the rim.
            c.Line(11, 8, 14, 1, Hex(0x9a7a4c), 2);
            c.Part(2, 7, 12, 11, metal);
            c.Rect(1, 7, 14, 2, metal.Light);
            c.Polygon([new(2, 7), new(7, 6), new(7, 13), new(4, 15)], Hex(0xc8c0a0));
            c.Line(4, 9, 5, 13, Hex(0x8a8270));
        }
        else if (look == 4)
        {
            // Kicked over, what was in it run out across the floor.
            c.Ellipse(0, 14, 16, 4, Hex(0x5a7a8a));
            c.Ellipse(2, 15, 9, 2, Hex(0x7a9aa8));
            c.Polygon([new(5, 7), new(15, 5), new(15, 16), new(5, 15)], metal.Mid);
            c.Rect(7, 7, 7, 1, metal.Light);
            c.Rect(7, 14, 7, 1, metal.Dark);
            c.Ellipse(2, 6, 6, 11, metal.Dark);
            c.Ellipse(3, 7, 4, 9, Hex(0x1a1820));
        }
        else
        {
            // Two pails nested and set down crooked.
            c.Line(3, 6, 8, 1, InteriorPalette.Steel.Mid);
            c.Line(8, 1, 13, 5, InteriorPalette.Steel.Mid);
            c.Part(3, 9, 11, 9, metal);
            c.Part(2, 5, 12, 6, InteriorPalette.Steel);
            c.Rect(3, 6, 10, 1, Hex(0x1a1820));
            c.Rect(3, 13, 11, 1, metal.Dark);
        }

        c.Grime(0, 0, 16, 18, r, 0.15f, 0.09f);
    }

    private static void Backpack(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        if (look == 3)
        {
            // A hiking pack with a bedroll strapped over it.
            c.Round(0, 0, 14, 5, Mat(0x6b6d45));
            c.Rect(3, 0, 1, 5, Hex(0x3a3228));
            c.Rect(10, 0, 1, 5, Hex(0x3a3228));
            c.Round(1, 4, 12, 12, cloth);
            c.Rect(3, 10, 8, 1, cloth.Deep);
            c.Rect(3, 11, 8, 4, cloth.Dark);
            c.Rect(6, 6, 2, 3, InteriorPalette.Brass.Mid);
        }
        else if (look == 4)
        {
            // A school satchel, flap buckled down.
            InteriorMat leather = PickMat(r, 0x7a4a30, 0x5a3a2c, 0x8a3a38);
            c.Line(2, 6, 6, 2, leather.Dark);
            c.Line(6, 2, 11, 6, leather.Dark);
            c.Part(0, 6, 14, 10, leather);
            c.Round(0, 6, 14, 6, InteriorMat.From(leather.Mid.Highlighted(0.1f)));
            c.Rect(3, 10, 2, 4, InteriorPalette.Brass.Mid);
            c.Rect(9, 10, 2, 4, InteriorPalette.Brass.Mid);
        }
        else
        {
            // Slumped open, a tin and a rag showing.
            c.Round(1, 7, 12, 9, cloth);
            c.Polygon([new(1, 8), new(4, 3), new(8, 6), new(7, 9)], cloth.Light);
            c.Rect(7, 5, 4, 4, InteriorPalette.Steel.Mid);
            c.Rect(7, 6, 4, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Rect(3, 8, 9, 1, Hex(0x1a1820));
            c.Rect(10, 9, 4, 5, Hex(0xc8c0a0));
        }

        c.Dots(1, 2, 12, 14, InteriorPalette.Dust, 2, r);
    }

    private static void Duffel(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat cloth = PickMat(r, 0x3a4a62, 0x4f5a3a, 0x6a3a38, 0x6a5a3a);
        if (look == 3)
        {
            // Unzipped, clothes dragged half out.
            c.Round(0, 5, 23, 9, cloth);
            c.Rect(4, 5, 15, 3, Hex(0x15131a));
            c.Round(5, 2, 8, 5, PickMat(r, 0x8a8a94, 0xa86a5a));
            c.Round(11, 3, 7, 4, PickMat(r, 0x5a7a9a, 0xc8c0a0));
            c.Polygon([new(20, 7), new(27, 10), new(26, 14), new(21, 12)], Hex(0x7a8a98));
            c.Rect(3, 10, 4, 1, cloth.Hi);
        }
        else if (look == 4)
        {
            // A long canvas kit bag with a drawstring neck.
            c.Ellipse(0, 3, 8, 11, cloth.Dark);
            c.Part(3, 3, 20, 11, cloth);
            c.Polygon([new(22, 4), new(27, 6), new(27, 11), new(22, 13)], cloth.Mid);
            c.Line(23, 4, 23, 13, Hex(0xb89a6a));
            c.Rect(26, 7, 2, 3, cloth.Deep);
            c.Rect(8, 6, 10, 4, Hex(0xd0c8b0));
            c.Rect(9, 7, 7, 1, Hex(0x3a3238));
            c.Rect(5, 4, 15, 1, cloth.Hi);
        }
        else
        {
            // A gym holdall with a stripe and an end pocket.
            c.Line(8, 4, 11, 0, Hex(0x2a2a30));
            c.Line(11, 0, 17, 0, Hex(0x2a2a30));
            c.Line(17, 0, 20, 4, Hex(0x2a2a30));
            c.Round(1, 3, 26, 11, cloth);
            c.Rect(2, 7, 24, 3, Hex(0xd8d4c4));
            c.Rect(2, 8, 24, 1, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Part(2, 5, 6, 8, InteriorMat.From(cloth.Mid.Shadowed(0.2f)));
        }

        c.Grime(0, 0, 28, 14, r, 0.14f, 0.08f);
    }

    private static void Suitcase(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat shell = PickMat(r, 0x7a4a38, 0x3a4a5a, 0x8a2f3a, 0x4a6a58);
        if (look == 3)
        {
            // Burst open, its owner in a hurry.
            c.Part(2, 0, 22, 10, InteriorMat.From(shell.Mid.Shadowed(0.1f)));
            c.Rect(4, 2, 18, 6, Hex(0xb8a888));
            c.Part(0, 11, 26, 8, shell);
            c.Rect(2, 10, 22, 3, Hex(0x2a2224));
            c.Round(3, 8, 9, 6, PickMat(r, 0x8a9ab8, 0xc86a5a, 0xd8d4c4));
            c.Round(10, 9, 10, 5, PickMat(r, 0x6b6d45, 0x6c4f72));
            c.Polygon([new(19, 11), new(25, 15), new(22, 19), new(18, 14)], Hex(0xd8d4c4));
        }
        else if (look == 4)
        {
            // An old trunk with straps and brass corners.
            c.Part(0, 4, 26, 16, shell);
            c.Part(0, 4, 26, 5, InteriorMat.From(shell.Mid.Highlighted(0.08f)));
            c.Rect(5, 4, 3, 16, Hex(0x3a2a20));
            c.Rect(18, 4, 3, 16, Hex(0x3a2a20));
            c.Rect(11, 9, 4, 3, InteriorPalette.Brass.Light);
            foreach ((int x, int y) in new[] { (1, 5), (22, 5), (1, 16), (22, 16) })
            {
                c.Rect(x, y, 3, 3, InteriorPalette.Brass.Mid);
            }

            c.Rect(9, 2, 8, 2, Hex(0x3a2a20));
        }
        else
        {
            // A rolling case stood upright with its handle out.
            c.Rect(9, 0, 1, 6, InteriorPalette.Steel.Mid);
            c.Rect(16, 0, 1, 6, InteriorPalette.Steel.Mid);
            c.Rect(9, 0, 8, 2, InteriorPalette.Rubber.Light);
            c.Round(5, 4, 16, 15, shell);
            for (int x = 8; x < 20; x += 4)
            {
                c.Rect(x, 6, 1, 11, shell.Dark);
                c.Rect(x + 1, 6, 1, 11, shell.Light);
            }

            c.Rect(6, 18, 3, 2, InteriorPalette.Rubber.Mid);
            c.Rect(17, 18, 3, 2, InteriorPalette.Rubber.Mid);
            c.Rect(18, 7, 3, 3, Hex(0xd0a83c));
        }

        c.Grime(0, 0, 26, 20, r, 0.14f, 0.09f);
    }

    private static void ShoppingBags(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 3)
        {
            // A paper grocery sack, greens and a loaf sticking out.
            InteriorMat paper = Mat(0xb08a5c);
            c.Line(5, 7, 3, 1, Hex(0x5a8a3a), 2);
            c.Line(7, 7, 8, 1, Hex(0x6a9a44), 2);
            c.Round(9, 2, 5, 9, Mat(0xc89a5a));
            c.Part(2, 6, 14, 12, paper);
            c.Rect(2, 6, 14, 2, paper.Light);
            c.Line(6, 9, 6, 16, paper.Dark);
            c.Rect(9, 11, 5, 3, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }
        else if (look == 4)
        {
            // A cloth tote slumped over, tins rolled out.
            InteriorMat cloth = PickMat(r, 0xc8c0a8, 0x8a9a7a, 0x7a8aa8);
            c.Line(3, 8, 1, 3, cloth.Dark);
            c.Line(1, 3, 5, 2, cloth.Dark);
            c.Line(5, 2, 7, 8, cloth.Dark);
            c.Round(0, 8, 12, 10, cloth);
            c.Rect(3, 11, 6, 3, cloth.Dark);
            c.Part(11, 12, 4, 6, InteriorPalette.Steel);
            c.Rect(12, 14, 2, 2, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Part(14, 15, 4, 3, InteriorPalette.Steel);
        }
        else
        {
            // Plastic carriers knotted at the top.
            foreach ((int x, int y, int rgb) in new[] { (8, 5, 0x9ab0c8), (0, 7, 0xd8d8d0) })
            {
                InteriorMat plastic = Mat(rgb);
                c.Round(x, y + 3, 10, 18 - y - 3, plastic);
                c.Line(x + 3, y + 3, x + 2, y, plastic.Mid);
                c.Line(x + 6, y + 3, x + 7, y, plastic.Light);
                c.Rect(x + 4, y + 2, 2, 2, plastic.Dark);
                c.Rect(x + 2, y + 7, 4, 1, plastic.Dark);
            }
        }

        c.Dust(0, 0, 18, 18, r, 0.2f);
    }

    private static void Hamper(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 6)
        {
            // Knocked over, the washing dragged out across the floor.
            InteriorMat wick = Mat(0x8a6a44);
            c.Round(0, 10, 11, 14, wick);
            for (int y = 13; y < 22; y += 3)
            {
                c.Rect(1, y, 9, 1, wick.Deep);
            }

            c.Ellipse(8, 11, 5, 13, Hex(0x2a2224));
            InteriorMat shirt = PickMat(r, 0x6a8ab0, 0xb86a5a, 0x8a9a7a);
            c.Polygon([new(9, 16), new(15, 18), new(18, 24), new(9, 24)], shirt.Mid);
            c.Line(10, 18, 15, 22, shirt.Light);
            c.Rect(12, 22, 6, 2, Hex(0xd8d4c4));
            c.Dust(0, 0, 18, 24, r, 0.25f);
            return;
        }

        if (look == 7)
        {
            // A tall painted linen bin, lid shut, one towel hung over it.
            InteriorMat enamel = PickMat(r, 0xc8c4b8, 0x8ab0a8, 0xb89aa8);
            c.Part(2, 4, 14, 20, enamel);
            c.Part(1, 2, 16, 4, enamel);
            c.Rect(7, 0, 4, 2, InteriorPalette.Brass.Mid);
            InteriorMat towel = PickMat(r, 0xb8403a, 0x3a5a8a, 0xc8a040);
            c.Rect(9, 3, 7, 3, towel.Light);
            c.Rect(10, 6, 6, 10, towel.Mid);
            c.Rect(10, 13, 6, 1, towel.Hi);
            c.Rect(4, 9, 3, 1, enamel.Deep);
            c.Dust(0, 0, 18, 24, r, 0.25f);
            return;
        }

        if (look == 3)
        {
            // Wicker with its lid left ajar and a sock over the side.
            InteriorMat wicker = Mat(0xa8824a);
            c.Part(1, 7, 16, 17, wicker);
            for (int y = 9; y < 23; y += 3)
            {
                for (int x = 2 + (y % 2); x < 16; x += 3)
                {
                    c.Rect(x, y, 2, 1, wicker.Deep);
                    c.Set(x, y + 1, wicker.Hi);
                }
            }

            c.Rect(3, 4, 12, 3, Hex(0x2a2224));
            c.Polygon([new(0, 6), new(15, 0), new(17, 3), new(2, 9)], wicker.Light);
            c.Polygon([new(11, 6), new(15, 6), new(17, 14), new(14, 15)], Hex(0xd8d4c4));
        }
        else if (look == 4)
        {
            // A plastic basket heaped with washing.
            InteriorMat plastic = PickMat(r, 0x4a8ab0, 0xc86a8a, 0x6aa88a);
            c.Round(2, 3, 9, 9, PickMat(r, 0xd8d4c4, 0x9a8aa8));
            c.Round(8, 1, 8, 10, PickMat(r, 0x6a8ab0, 0xb86a5a));
            c.Round(5, 6, 9, 7, PickMat(r, 0x8a9a7a, 0xc8b070));
            c.Polygon([new(0, 11), new(18, 11), new(16, 24), new(2, 24)], plastic.Mid);
            c.Rect(0, 11, 18, 2, plastic.Light);
            for (int x = 3; x < 16; x += 3)
            {
                c.Rect(x, 15, 1, 6, plastic.Deep);
            }
        }
        else
        {
            // A canvas sack hung on a folding frame.
            InteriorMat canvas = PickMat(r, 0xb8ac8c, 0x7a8aa0);
            c.Line(2, 3, 15, 23, InteriorPalette.Steel.Mid);
            c.Line(15, 3, 2, 23, InteriorPalette.Steel.Dark);
            c.Polygon([new(1, 4), new(17, 4), new(15, 19), new(3, 19)], canvas.Mid);
            c.Rect(0, 2, 18, 3, InteriorPalette.Steel.Light);
            c.Rect(3, 5, 2, 13, canvas.Light);
            c.Rect(12, 5, 3, 13, canvas.Dark);
            c.Round(5, 0, 9, 4, Mat(0xd8d4c4));
        }

        c.Dust(0, 0, 18, 24, r, 0.25f);
    }

    private static void WetFloorSign(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat yellow = Mat(0xe0b828);
        Color ink = Hex(0x2a2224);
        if (look == 3)
        {
            // A tall yellow cone.
            c.Rect(0, 19, 14, 3, yellow.Dark);
            c.Rect(0, 19, 14, 1, yellow.Light);
            c.Polygon([new(6, 0), new(8, 0), new(12, 19), new(2, 19)], yellow.Mid);
            c.Line(6, 1, 3, 18, yellow.Hi);
            c.Rect(5, 7, 4, 3, ink);
            c.Rect(6, 11, 2, 2, ink);
            c.Rect(4, 15, 6, 1, ink);
        }
        else if (look == 4)
        {
            // Knocked flat, lying open on the floor.
            c.Polygon([new(0, 18), new(4, 13), new(14, 13), new(11, 18)], yellow.Mid);
            c.Polygon([new(1, 21), new(0, 18), new(11, 18), new(14, 21)], yellow.Dark);
            c.Rect(5, 14, 6, 2, ink);
            c.Rect(4, 17, 6, 1, ink);
            c.Rect(0, 18, 12, 1, yellow.Light);
        }
        else
        {
            // A red warning triangle on feet, somebody's from a car.
            c.Polygon([new(7, 1), new(14, 18), new(0, 18)], Hex(0xb8352c));
            c.Polygon([new(7, 7), new(10, 15), new(4, 15)], Hex(0xe8e4d4));
            c.Line(7, 2, 1, 17, Hex(0xe06a58));
            c.Rect(1, 18, 3, 3, InteriorPalette.DarkSteel.Mid);
            c.Rect(10, 18, 3, 3, InteriorPalette.DarkSteel.Mid);
        }

        c.Grime(0, 0, 14, 22, r, 0.12f, 0.1f);
    }

    private static void Bin(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        if (look == 3)
        {
            // A wire waste basket full of balled paper.
            c.Round(3, 3, 6, 5, Mat(0xd8d4c4));
            c.Round(8, 2, 5, 6, Mat(0xc8c4b0));
            c.Polygon([new(1, 7), new(15, 7), new(13, 22), new(3, 22)], Hex(0x2a2c34));
            for (int x = 3; x < 14; x += 3)
            {
                c.Line(x, 8, x < 8 ? x + 1 : x - 1, 20, InteriorPalette.Steel.Mid);
            }

            c.Rect(1, 7, 15, 2, InteriorPalette.Steel.Light);
            c.Rect(3, 14, 11, 1, InteriorPalette.Steel.Dark);
            c.Rect(3, 20, 11, 2, InteriorPalette.Steel.Mid);
        }
        else if (look == 4)
        {
            // A swing lid kitchen bin.
            InteriorMat body = PickMat(r, 0xd8d4c4, 0x9ab0a0, 0xb8403a, 0x3a3d46);
            c.Round(1, 0, 14, 8, body);
            c.Rect(3, 3, 10, 3, body.Deep);
            c.Rect(3, 3, 10, 1, body.Dark);
            c.Part(1, 7, 14, 15, body);
            c.Rect(3, 10, 2, 10, body.Light);
            c.Rect(7, 13, 6, 3, body.Dark);
        }
        else
        {
            // A galvanized dustbin, its lid set on askew.
            InteriorMat zinc = Mat(0x8a929c);
            c.Part(2, 6, 12, 16, zinc);
            for (int x = 4; x < 13; x += 3)
            {
                c.Rect(x, 8, 1, 12, zinc.Dark);
                c.Rect(x + 1, 8, 1, 12, zinc.Light);
            }

            c.Polygon([new(0, 5), new(5, 2), new(15, 3), new(16, 6)], zinc.Light);
            c.Rect(0, 5, 16, 2, zinc.Dark);
            c.Rect(7, 0, 3, 3, zinc.Mid);
            c.Rect(11, 15, 3, 4, Hex(0x7a4a2a));
        }

        c.Grime(0, 0, 16, 22, r, 0.14f, 0.09f);
    }

    private static void PaintCans(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color paint = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
        InteriorMat tin = InteriorPalette.Steel;

        void Can(int x, int y, int w, int h, Color color)
        {
            c.Rect(x, y + 1, w, h - 1, tin.Dark);
            c.Rect(x + 1, y + 1, 2, h - 1, tin.Light);
            c.Rect(x + w - 2, y + 1, 2, h - 1, tin.Deep);
            c.Ellipse(x, y, w, 3, tin.Hi);
            c.Rect(x, y + (h / 2) - 1, w, Math.Max(2, h / 3), color);
            c.Rect(x + 1, y + 1, 2, h - 3, color.Highlighted(0.25f));
        }

        if (look == 3)
        {
            // Two tins with a third stacked on them, drips down the sides.
            Can(0, 7, 9, 7, paint);
            Can(9, 7, 9, 7, InteriorPalette.Pick(r, InteriorPalette.PaintColors));
            Can(4, 0, 9, 8, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }
        else if (look == 4)
        {
            // An open tin beside the roller tray.
            Can(0, 4, 8, 10, paint);
            c.Ellipse(1, 4, 6, 2, paint);
            c.Polygon([new(8, 11), new(17, 9), new(18, 13), new(8, 14)], tin.Mid);
            c.Rect(10, 11, 6, 2, paint.Shadowed(0.15f));
            c.Line(16, 8, 12, 4, tin.Hi);
            c.Round(9, 2, 6, 4, InteriorMat.From(paint));
        }
        else
        {
            // One tipped over, its paint run out, the brush in it.
            c.Ellipse(5, 10, 13, 4, paint.Shadowed(0.1f));
            c.Ellipse(7, 11, 7, 2, paint.Highlighted(0.15f));
            c.Rect(1, 6, 9, 7, tin.Dark);
            c.Rect(1, 7, 9, 2, tin.Light);
            c.Rect(3, 6, 4, 7, paint);
            c.Ellipse(8, 6, 4, 7, tin.Hi);
            c.Ellipse(9, 7, 2, 5, paint);
            c.Line(11, 9, 17, 3, Hex(0x9a7a4c), 2);
            c.Rect(10, 8, 3, 3, paint);
        }

        c.Dust(0, 0, 18, 14, r, 0.2f);
    }

    private static void GasCan(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color black = Hex(0x2a2a30);
        if (look == 3)
        {
            // A flat steel jerrycan with the pressed cross.
            InteriorMat green = PickMat(r, 0x5a6a3a, 0x6a6248, 0x7a3a30);
            c.Rect(3, 0, 8, 4, green.Dark);
            c.Rect(4, 1, 6, 1, black);
            c.Part(1, 3, 12, 15, green);
            c.Line(3, 6, 10, 15, green.Light);
            c.Line(10, 6, 3, 15, green.Light);
            c.Line(4, 6, 11, 15, green.Dark);
            c.Rect(11, 1, 2, 3, black);
        }
        else if (look == 4)
        {
            // A blue water carrier with a white cap.
            InteriorMat blue = Mat(0x3a78b0);
            c.Round(1, 4, 12, 14, blue);
            c.Rect(3, 2, 7, 3, blue.Dark);
            c.Rect(5, 3, 3, 1, black);
            c.Rect(10, 1, 3, 3, Hex(0xe8e8e0));
            c.Rect(3, 7, 2, 8, blue.Hi);
            c.Rect(4, 10, 8, 1, blue.Dark);
        }
        else
        {
            // A small gas bottle with its valve collar.
            InteriorMat steel = PickMat(r, 0xb8352c, 0x7a8a9a, 0xc4a030);
            c.Rect(4, 0, 6, 4, black);
            c.Rect(5, 1, 4, 2, InteriorPalette.Brass.Light);
            c.Round(2, 3, 10, 15, steel);
            c.Rect(4, 5, 2, 10, steel.Hi);
            c.Rect(3, 9, 8, 3, Hex(0xd8d0b8));
            c.Rect(3, 17, 8, 1, black);
        }

        c.Grime(0, 0, 14, 18, r, 0.14f, 0.08f);
    }

    private static void OilDrum(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat drum = PickMat(r, 0x3a5f8a, 0x5a6a3a, 0x8a3a2c, 0x6a6a72);

        void Body()
        {
            c.Part(0, 2, 20, 26, drum);
            c.Rect(3, 3, 3, 23, drum.Light);
            c.Rect(14, 3, 4, 23, drum.Dark);
            c.Rect(1, 9, 18, 1, drum.Deep);
            c.Rect(1, 10, 18, 1, drum.Hi);
            c.Rect(1, 20, 18, 1, drum.Deep);
            c.Rect(1, 21, 18, 1, drum.Light);
            c.Ellipse(0, 0, 20, 5, drum.Deep);
            c.Ellipse(1, 0, 18, 4, drum.Light);
        }

        Body();
        if (look == 3)
        {
            // A hand pump screwed into the lid.
            c.Rect(9, 0, 3, 3, InteriorPalette.Brass.Mid);
            c.Line(10, 0, 16, 0, InteriorPalette.Steel.Hi);
            c.Line(16, 1, 18, 8, InteriorPalette.Rubber.Mid);
            c.Part(6, 12, 9, 7, Mat(0xd8d0b8));
            c.Rect(8, 14, 5, 3, Hex(0xb83a34));
        }
        else if (look == 4)
        {
            // Dented, with a hazard diamond and rust streaks.
            c.Polygon([new(10, 11), new(15, 15), new(10, 19), new(5, 15)], Hex(0xe0b828));
            c.Rect(9, 13, 2, 3, Hex(0x2a2224));
            c.Rect(9, 17, 2, 1, Hex(0x2a2224));
            c.Ellipse(13, 21, 6, 5, drum.Deep);
            c.Line(4, 3, 3, 18, Hex(0x7a4a2a));
            c.Line(7, 3, 7, 9, Hex(0x7a4a2a));
        }
        else
        {
            // Lid cut off and used to burn in: black inside, scorched round the rim.
            c.Ellipse(1, 0, 18, 4, Hex(0x15121a));
            c.Rect(5, 2, 3, 1, Hex(0x8a6a5a));
            c.Rect(11, 1, 4, 1, Hex(0x6a5a58));
            c.Rect(1, 4, 18, 3, Hex(0x2a2024));
            c.Rect(4, 7, 4, 3, Hex(0x2a2024));
            c.Rect(13, 7, 3, 5, Hex(0x2a2024));
            foreach (int x in new[] { 3, 9, 15 })
            {
                c.Rect(x, 23, 2, 3, Hex(0x15121a));
            }
        }

        c.Grime(0, 0, 20, 28, r, 0.16f, 0.1f);
    }

    // Every lantern keeps its glass in the same four by six pixels at (4, 6), where the light of a lit one shows.
    private static void Lantern(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat metal = look == 3 ? Mat(0x6a5a3a) : look == 4 ? Mat(0xa8342c) : Mat(0x3a6a52);
        Color glass = r.Randf() < 0.5f ? Hex(0x3a3a40) : Hex(0xa08040);
        if (look == 3)
        {
            // A square brass carriage lantern with a ring on top.
            c.Rect(5, 0, 2, 3, metal.Light);
            c.Rect(3, 3, 6, 1, metal.Light);
            c.Polygon([new(1, 6), new(4, 4), new(8, 4), new(11, 6)], metal.Mid);
            c.Rect(2, 6, 8, 7, metal.Deep);
            c.Rect(3, 6, 6, 6, Hex(0x2a3440));
            c.Rect(4, 6, 4, 6, glass);
            c.Rect(6, 6, 1, 6, metal.Dark);
            c.Part(1, 12, 10, 4, metal);
        }
        else if (look == 4)
        {
            // A hurricane lamp with its two curved air arms and a round tank.
            c.Line(3, 3, 6, 0, InteriorPalette.Steel.Mid);
            c.Line(6, 0, 9, 3, InteriorPalette.Steel.Mid);
            c.Rect(4, 3, 4, 2, metal.Light);
            c.Rect(3, 5, 6, 1, metal.Mid);
            c.Rect(3, 6, 6, 6, Hex(0x2a3440));
            c.Rect(4, 6, 4, 6, glass);
            c.Rect(1, 4, 2, 9, metal.Mid);
            c.Rect(9, 4, 2, 9, metal.Dark);
            c.Ellipse(1, 11, 10, 5, metal.Mid);
            c.Rect(3, 12, 4, 1, metal.Hi);
        }
        else
        {
            // A camping gas lamp: a wide hat, a guard of wire and the bottle beneath.
            c.Rect(5, 1, 2, 2, InteriorPalette.Steel.Mid);
            c.Polygon([new(1, 6), new(3, 3), new(9, 3), new(11, 6)], metal.Light);
            c.Rect(3, 6, 6, 6, Hex(0x2a3440));
            c.Rect(4, 6, 4, 6, glass);
            c.Rect(2, 6, 1, 6, InteriorPalette.Steel.Light);
            c.Rect(9, 6, 1, 6, InteriorPalette.Steel.Dark);
            c.Rect(2, 12, 8, 1, InteriorPalette.Steel.Mid);
            c.Round(2, 12, 8, 4, metal);
        }
    }

    private static void BookPile(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat Cover()
            => InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors));

        Color page = Hex(0xe8e0c8);
        if (look == 3)
        {
            // One lying open on a closed one.
            InteriorMat under = Cover();
            c.Part(3, 9, 17, 5, under);
            c.Rect(4, 11, 15, 1, page);
            c.Polygon([new(1, 8), new(5, 4), new(10, 7), new(10, 10)], page);
            c.Polygon([new(10, 7), new(16, 3), new(20, 7), new(10, 10)], Hex(0xd8d0b8));
            c.Line(10, 7, 10, 10, Hex(0x6a5a4a));
            for (int i = 0; i < 3; i++)
            {
                c.Line(4, 7 + i, 8, 7 + i, Hex(0x8a7a6a));
                c.Line(12, 7 + i, 17, 6 + i, Hex(0x8a7a6a));
            }
        }
        else if (look == 4)
        {
            // A short row leaning against one another.
            int x = 1;
            for (int i = 0; i < 4; i++)
            {
                int h = r.RandiRange(9, 13);
                c.Part(x, 14 - h, 4, h, Cover());
                c.Rect(x + 1, 14 - h + 2, 2, 1, page);
                x += 4;
            }

            InteriorMat leaning = Cover();
            c.Polygon([new(18, 3), new(21, 4), new(19, 14), new(16, 14)], leaning.Mid);
            c.Line(18, 3, 16, 13, leaning.Light);
        }
        else
        {
            // Swept off a table and left where they fell.
            foreach ((int x, int y, int w) in new[] { (0, 10, 10), (11, 9, 9), (5, 6, 11) })
            {
                c.Part(x, y, w, 4, Cover());
                c.Rect(x + 1, y + 1, w - 2, 1, page);
            }

            c.Polygon([new(14, 5), new(19, 2), new(21, 6), new(17, 8)], Cover().Mid);
            c.Rect(2, 7, 3, 1, page);
        }

        c.Dust(0, 0, 22, 14, r, 0.25f);
    }

    private static void Doll(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        Color eye = Hex(0x15131a);
        if (look == 3)
        {
            // A rag doll with yarn hair and a patched dress.
            InteriorMat dress = PickMat(r, 0xa8485a, 0x4a6a9a, 0x6a8a4a);
            Color hair = InteriorPalette.Pick(r, [Hex(0xc8883a), Hex(0x5a3a2a), Hex(0xd8c060)]);
            c.Round(4, 1, 7, 7, Mat(0xd8b898));
            c.Rect(3, 0, 9, 3, hair);
            c.Rect(3, 3, 1, 4, hair);
            c.Rect(11, 3, 1, 4, hair);
            c.Set(6, 4, eye);
            c.Set(8, 4, eye);
            c.Polygon([new(5, 8), new(10, 8), new(13, 15), new(2, 15)], dress.Mid);
            c.Rect(1, 9, 4, 2, Hex(0xd8b898));
            c.Rect(10, 9, 4, 2, Hex(0xd8b898));
            c.Rect(7, 11, 3, 3, dress.Light);
            c.Rect(4, 15, 2, 3, Hex(0xd8b898));
            c.Rect(9, 15, 2, 3, Hex(0xd8b898));
        }
        else if (look == 4)
        {
            // A plush rabbit, one ear folded.
            InteriorMat fur = PickMat(r, 0xc8c0b8, 0xb89a8a, 0x9a9aa8);
            c.Round(3, 0, 3, 8, fur);
            c.Round(9, 2, 4, 3, fur);
            c.Round(2, 5, 10, 8, fur);
            c.Round(3, 11, 9, 6, fur);
            c.Round(1, 15, 5, 3, fur);
            c.Round(9, 15, 5, 3, fur);
            c.Set(5, 8, eye);
            c.Set(9, 8, eye);
            c.Rect(7, 10, 1, 1, Hex(0xd87a8a));
            c.Ellipse(5, 12, 5, 4, fur.Hi);
        }
        else
        {
            // A wind up tin robot.
            InteriorMat tin = PickMat(r, 0x7a8a9a, 0xb8503a, 0xc0a040);
            c.Rect(7, 0, 1, 3, InteriorPalette.Steel.Light);
            c.Part(4, 2, 7, 6, tin);
            c.Rect(5, 4, 2, 2, Hex(0xe8d070));
            c.Rect(8, 4, 2, 2, Hex(0xe8d070));
            c.Part(3, 8, 9, 7, tin);
            c.Rect(5, 10, 5, 3, Hex(0x2a2224));
            c.Set(6, 11, Hex(0xd84a3a));
            c.Rect(1, 9, 2, 5, tin.Dark);
            c.Rect(12, 9, 2, 5, tin.Dark);
            c.Rect(4, 15, 3, 3, tin.Deep);
            c.Rect(8, 15, 3, 3, tin.Deep);
        }

        c.Dust(0, 0, 14, 18, r, 0.25f);
    }

    private static void Toys(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat Paint()
            => InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors));

        void Wheel(int x, int y)
        {
            c.Ellipse(x, y, 4, 4, Hex(0x2a2224));
            c.Set(x + 1, y + 1, Hex(0xa8844a));
        }

        if (look == 3)
        {
            // A wooden train of an engine and a car.
            InteriorMat engine = Paint();
            c.Part(1, 4, 9, 5, engine);
            c.Part(6, 0, 4, 5, engine);
            c.Rect(2, 1, 2, 3, Hex(0x2a2224));
            c.Part(12, 4, 9, 5, Paint());
            c.Rect(10, 7, 2, 1, Hex(0x3a3238));
            foreach (int x in new[] { 1, 6, 12, 17 })
            {
                Wheel(x, 8);
            }
        }
        else if (look == 4)
        {
            // A toy truck with a load of marbles.
            for (int x = 2; x < 13; x += 3)
            {
                c.Ellipse(x, 1, 4, 4, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
                c.Set(x + 1, 2, Hex(0xf0f0e8));
            }

            c.Part(1, 4, 14, 5, Paint());
            InteriorMat cab = Paint();
            c.Part(15, 2, 6, 7, cab);
            c.Rect(17, 3, 3, 2, Hex(0x9ac0d0));
            Wheel(3, 8);
            Wheel(9, 8);
            Wheel(16, 8);
        }
        else
        {
            // A ring stacker and a ball rolled off.
            c.Part(3, 10, 11, 2, InteriorPalette.WoodMat(r));
            c.Rect(8, 0, 1, 10, Hex(0x9a7a4c));
            c.Round(3, 7, 11, 3, Paint());
            c.Round(4, 4, 9, 3, Paint());
            c.Round(6, 1, 5, 3, Paint());
            c.Ellipse(15, 5, 7, 7, Hex(0xb8483a));
            c.Line(15, 8, 21, 8, Hex(0xe8e4d4));
            c.Set(17, 6, Hex(0xf0b0a0));
        }
    }

    private static void DogBed(PixelCanvas c, RandomNumberGenerator r, int look)
    {
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        if (look == 3)
        {
            // A folded blanket with a chewed bone on it.
            c.Part(1, 5, 32, 7, cloth);
            c.Part(3, 3, 28, 5, InteriorMat.From(cloth.Mid.Highlighted(0.12f)));
            for (int x = 6; x < 30; x += 6)
            {
                c.Rect(x, 4, 2, 7, cloth.Dark);
            }

            Color bone = Hex(0xe0d8bc);
            c.Rect(13, 2, 9, 2, bone);
            c.Rect(11, 1, 3, 2, bone);
            c.Rect(11, 3, 3, 2, bone);
            c.Rect(21, 1, 3, 2, bone);
            c.Rect(21, 3, 3, 2, bone);
        }
        else if (look == 4)
        {
            // A wicker basket with a cushion in it.
            InteriorMat wicker = Mat(0xa8824a);
            c.Ellipse(1, 0, 32, 8, wicker.Dark);
            c.Ellipse(4, 2, 26, 6, cloth.Mid);
            c.Ellipse(8, 3, 16, 3, cloth.Light);
            c.Polygon([new(1, 4), new(8, 7), new(26, 7), new(33, 4), new(31, 12), new(3, 12)], wicker.Mid);
            for (int x = 4; x < 31; x += 3)
            {
                c.Rect(x, 8 + (x % 2), 2, 2, wicker.Deep);
                c.Set(x, 10 + (x % 2), wicker.Hi);
            }
        }
        else
        {
            // A cut down cardboard box lined with an old towel.
            InteriorMat card = InteriorPalette.Cardboard;
            c.Rect(3, 2, 28, 4, card.Deep);
            c.Round(5, 1, 24, 7, cloth);
            c.Part(2, 5, 30, 7, card);
            c.Polygon([new(2, 5), new(0, 1), new(6, 3), new(7, 5)], card.Light);
            c.Polygon([new(32, 5), new(34, 2), new(27, 3), new(27, 5)], card.Dark);
            c.Rect(12, 7, 8, 3, card.Dark);
            c.Dots(10, 2, 14, 4, Hex(0xb89a70), 8, r);
        }
    }
}
