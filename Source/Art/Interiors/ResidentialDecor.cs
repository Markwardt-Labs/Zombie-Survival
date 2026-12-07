namespace Markwardt.ZombieSurvival;

/// <summary>Painters for residential furniture and decoration: living, dining, hall, kitchen, bedroom and bathroom props.</summary>
internal static class ResidentialDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["side_table"] = SideTable,
        ["fireplace"] = Fireplace,
        ["ottoman"] = Ottoman,
        ["record_player"] = RecordPlayer,
        ["coat_rack"] = CoatRack,
        ["shoe_rack"] = ShoeRack,
        ["umbrella_stand"] = UmbrellaStand,
        ["fish_tank"] = FishTank,
        ["sideboard"] = Sideboard,
        ["china_cabinet"] = ChinaCabinet,
        ["dining_table"] = DiningTable,
        ["kitchen_island"] = KitchenIsland,
        ["pantry"] = Pantry,
        ["microwave_cart"] = MicrowaveCart,
        ["trash_can"] = TrashCan,
        ["wall_shelf"] = WallShelf,
        ["crib"] = Crib,
        ["vanity"] = Vanity,
        ["bunk_bed"] = BunkBed,
        ["bed_chest"] = BedChest,
        ["laundry_hamper"] = LaundryHamper,
        ["toy_box"] = ToyBox,
        ["wall_mirror"] = WallMirror,
        ["shower_stall"] = ShowerStall,
        ["towel_rack"] = TowelRack,
        ["bath_mat"] = BathMat,
        ["radiator"] = Radiator,
        ["fire_extinguisher"] = FireExtinguisher,
        ["calendar"] = Calendar,
        ["potted_tree"] = PottedTree,
    };

    public static void SideTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 8, 3, 20, wood);
        c.Part(17, 8, 3, 20, wood);
        c.Part(4, 22, 14, 2, InteriorMat.From(wood.Mid.Shadowed(0.2f)));
        c.Part(3, 8, 16, 9, wood);
        c.Part(5, 10, 12, 5, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Knob(10, 11, InteriorPalette.Brass.Mid);
        c.Part(0, 4, 22, 5, wood);
        c.Rect(1, 5, 20, 1, wood.Hi);
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            c.Part(2, 1, 10, 3, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.BookColors)));
            c.Rect(4, 2, 5, 1, InteriorPalette.Hex(0xd8d0b8));
        }
        else if (kind == 1)
        {
            c.Round(13, 0, 6, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
            c.Rect(15, 0, 2, 1, InteriorPalette.Leaf.Dark);
        }

        c.Grime(0, 0, 22, 28, r, 0.12f, 0.07f);
        c.Dust(0, 0, 22, 28, r, 0.3f);
    }

    public static void Fireplace(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brick = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a5a4a), InteriorPalette.Hex(0x7a6a62), InteriorPalette.Hex(0x9a7a64)]));
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 14, 54, 40, brick);
        for (int row = 0; row < 9; row++)
        {
            int y = 16 + (row * 4);
            c.Rect(4, y + 3, 52, 1, brick.Dark);
            for (int x = 4 + ((row % 2) * 5); x < 56; x += 10)
            {
                c.Rect(x, y, 1, 3, brick.Dark);
            }
        }

        c.Part(13, 22, 34, 32, InteriorMat.Hex(0x4a4038));
        c.Rect(15, 24, 30, 30, InteriorPalette.Hex(0x14100e));
        c.Rect(15, 24, 30, 2, InteriorPalette.Hex(0x0a0808));
        c.Rect(15, 52, 30, 2, InteriorPalette.Hex(0x5a5650));
        c.Part(19, 47, 20, 5, InteriorMat.From(wood.Dark));
        c.Line(21, 47, 37, 40, wood.Dark, 3);
        c.Dots(19, 40, 20, 12, InteriorPalette.Hex(0xc8602a), r.RandiRange(0, 5), r);
        c.Part(0, 54, 60, 4, InteriorPalette.Concrete);
        c.Part(0, 8, 60, 6, wood);
        c.Rect(1, 9, 58, 1, wood.Hi);
        c.Rect(6, 3, 2, 5, InteriorPalette.Hex(0xd8d0b8));
        c.Set(6, 2, InteriorPalette.Hex(0xe8b848));
        c.Part(38, 1, 11, 7, InteriorPalette.Brass);
        c.Rect(40, 3, 7, 3, InteriorPalette.Hex(0x6a7a8a));
        c.Grime(0, 0, 60, 58, r, 0.14f, 0.08f);
        c.Dust(0, 0, 60, 58, r, 0.25f);
    }

    public static void Ottoman(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 11, 4, 5, wood);
        c.Part(19, 11, 4, 5, wood);
        c.Round(0, 0, 26, 13, fab);
        c.Rect(2, 10, 22, 1, fab.Dark);
        c.Knob(7, 4, fab.Dark);
        c.Knob(17, 4, fab.Dark);
        c.Rect(3, 2, 10, 1, fab.Hi.Mixed(fab.Light, 0.5f));
        c.Grime(0, 0, 26, 16, r, 0.14f, 0.07f);
        c.Dust(0, 0, 26, 16, r, 0.3f);
    }

    public static void RecordPlayer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color label = InteriorPalette.Pick(r, InteriorPalette.LabelColors);
        c.Part(1, 0, 30, 7, InteriorPalette.Glass);
        c.Line(5, 5, 10, 1, InteriorPalette.Glass.Hi, 1);
        c.Part(0, 19, 32, 11, wood);
        c.Part(3, 21, 26, 7, InteriorMat.From(wood.Deep));
        for (int x = 4; x < 28; x += 2)
        {
            c.Rect(x, 22, 1, 5, InteriorPalette.Hex(0x5a4a3a));
        }

        c.Part(0, 12, 32, 8, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Ellipse(3, 6, 21, 9, InteriorPalette.Hex(0x15131a));
        c.Ellipse(4, 7, 19, 7, InteriorPalette.Hex(0x211e27));
        c.Ellipse(11, 9, 5, 3, label);
        c.Set(13, 10, InteriorPalette.Steel.Hi);
        c.Line(6, 9, 9, 8, InteriorPalette.Hex(0x3a3744));
        c.Part(26, 6, 4, 6, InteriorPalette.Steel);
        c.Line(27, 8, 16, 10, InteriorPalette.Steel.Light, 1);
        c.Rect(14, 10, 3, 2, InteriorPalette.Plastic.Mid);
        c.Knob(25, 15, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 32, 30, r, 0.3f);
    }

    public static void CoatRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(6, 3, 2, 52, wood);
        c.Knob(6, 0, wood.Light);
        c.Part(2, 54, 10, 4, wood);
        for (int i = 0; i < 2; i++)
        {
            int y = 6 + (i * 8);
            c.Line(7, y + 2, 2, y, wood.Light);
            c.Line(7, y + 2, 12, y, wood.Light);
        }

        if (r.Randf() < 0.8f)
        {
            InteriorMat coat = InteriorPalette.FabricMat(r);
            c.Part(0, 8, 6, 20, coat);
            c.Rect(5, 10, 1, 16, coat.Dark);
            c.Rect(2, 9, 1, 12, coat.Light);
        }

        if (r.Randf() < 0.6f)
        {
            InteriorMat hat = InteriorPalette.FabricMat(r);
            c.Ellipse(9, 14, 5, 3, hat.Mid);
            c.Rect(9, 16, 5, 1, hat.Dark);
        }
        else
        {
            c.Part(9, 14, 5, 9, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.FabricColors)));
        }

        c.Dust(0, 0, 14, 58, r, 0.2f);
    }

    public static void ShoeRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 3, 16, wood);
        c.Part(25, 0, 3, 16, wood);
        c.Part(0, 6, 28, 2, wood);
        c.Part(0, 14, 28, 2, wood);
        for (int row = 0; row < 2; row++)
        {
            int baseY = row == 0 ? 6 : 14;
            for (int x = 4; x <= 18; x += 7)
            {
                if (r.Randf() < 0.2f)
                {
                    continue;
                }

                Color tone = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2d2a30), InteriorPalette.Hex(0x6a4a34), InteriorPalette.Hex(0x8a3a3a), InteriorPalette.Hex(0x4a5a7a), InteriorPalette.Hex(0xb0a890)]);
                c.Rect(x, baseY - 3, 7, 2, tone);
                c.Rect(x + 4, baseY - 5, 3, 3, tone.Shadowed(0.1f));
                c.Rect(x, baseY - 3, 3, 1, tone.Highlighted(0.3f));
                c.Rect(x, baseY - 1, 7, 1, InteriorPalette.Hex(0x1c1a20));
            }
        }

        c.Dust(0, 0, 28, 16, r, 0.3f);
    }

    public static void UmbrellaStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cyl = r.Randf() < 0.5f ? InteriorPalette.Steel : InteriorPalette.DarkSteel;
        Color cloth = InteriorPalette.Pick(r, InteriorPalette.FabricColors);
        InteriorMat cane = InteriorPalette.WoodMat(r);
        c.Rect(3, 1, 2, 10, cane.Mid);
        c.Rect(2, 0, 4, 1, cane.Light);
        c.Rect(2, 1, 1, 2, cane.Light);
        c.Polygon([new(7, 2), new(9, 2), new(11, 11), new(6, 11)], cloth);
        c.Line(8, 2, 8, 10, cloth.Shadowed(0.3f));
        c.Rect(8, 0, 1, 2, InteriorPalette.Steel.Mid);
        c.Part(1, 9, 10, 13, cyl);
        c.Part(0, 8, 12, 3, cyl);
        c.Rect(2, 14, 8, 1, cyl.Dark);
        c.Dust(0, 0, 12, 22, r, 0.3f);
    }

    public static void FishTank(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Color water = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4c7a74), InteriorPalette.Hex(0x4a6a5a), InteriorPalette.Hex(0x5a7a6a)]);
        c.Part(1, 26, 36, 10, wood);
        c.Part(4, 28, 14, 7, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Part(20, 28, 14, 7, InteriorMat.From(wood.Mid.Shadowed(0.1f)));
        c.Knob(15, 30, InteriorPalette.Brass.Mid);
        c.Knob(21, 30, InteriorPalette.Brass.Mid);
        c.Part(0, 4, 38, 23, InteriorPalette.DarkSteel);
        c.Rect(2, 6, 34, 19, water);
        c.Rect(2, 6, 34, 2, water.Highlighted(0.15f));
        c.Rect(2, 21, 34, 4, InteriorPalette.Hex(0x8a7a5a));
        c.Dots(2, 21, 34, 4, InteriorPalette.Hex(0x5a4a3a), 14, r);
        c.Line(8, 21, 6, 12, InteriorPalette.Leaf.Mid, 1);
        c.Line(9, 21, 10, 14, InteriorPalette.Leaf.Light, 1);
        c.Line(28, 21, 30, 11, InteriorPalette.Leaf.Dark, 1);
        c.Part(14, 18, 5, 4, InteriorPalette.Concrete);
        int fish = r.RandiRange(0, 3);
        for (int i = 0; i < fish; i++)
        {
            int fx = r.RandiRange(10, 30);
            int fy = r.RandiRange(9, 16);
            c.Ellipse(fx, fy, 5, 3, InteriorPalette.Hex(0xc8702a));
            c.Polygon([new(fx + 5, fy + 1), new(fx + 7, fy - 1), new(fx + 7, fy + 3)], InteriorPalette.Hex(0xa85a22));
            c.Set(fx + 1, fy + 1, InteriorPalette.Hex(0x1c1620));
        }

        c.Line(4, 8, 4, 17, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.25f));
        c.Rect(2, 6, 34, 19, InteriorPalette.Hex(0x4a6a2a).WithAlpha(0.15f));
        c.Part(0, 0, 38, 5, InteriorPalette.DarkSteel);
        c.Rect(4, 2, 30, 1, InteriorPalette.Hex(0xc8c0a0));
        c.Dust(0, 0, 38, 36, r, 0.3f);
    }

    public static void Sideboard(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat panel = InteriorMat.From(wood.Mid.Shadowed(0.08f));
        c.Part(3, 34, 4, 4, wood);
        c.Part(45, 34, 4, 4, wood);
        c.Part(1, 13, 50, 21, wood);
        c.Part(3, 15, 14, 17, panel);
        c.Part(18, 15, 16, 8, panel);
        c.Part(18, 24, 16, 8, panel);
        c.Part(35, 15, 14, 17, panel);
        c.Knob(14, 22, InteriorPalette.Brass.Mid);
        c.Knob(37, 22, InteriorPalette.Brass.Mid);
        c.Knob(25, 18, InteriorPalette.Brass.Mid);
        c.Knob(25, 27, InteriorPalette.Brass.Mid);
        c.Part(0, 8, 52, 5, wood);
        c.Rect(1, 9, 50, 1, wood.Hi);
        int kind = r.RandiRange(0, 2);
        if (kind == 0)
        {
            c.Round(6, 2, 7, 6, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
            c.Rect(8, 0, 3, 2, InteriorPalette.Leaf.Dark);
        }
        else if (kind == 1)
        {
            c.Polygon([new(38, 1), new(46, 1), new(48, 6), new(36, 6)], InteriorPalette.Hex(0xc9b98f));
            c.Rect(41, 6, 2, 2, InteriorPalette.Brass.Mid);
        }

        c.Part(18, 3, 8, 5, InteriorPalette.Brass);
        c.Rect(20, 4, 4, 3, InteriorPalette.Hex(0x7a8a98));
        c.Grime(0, 0, 52, 38, r, 0.12f, 0.07f);
        c.Dust(0, 0, 52, 38, r, 0.3f);
    }

    public static void ChinaCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 64, 5, 4, wood);
        c.Part(31, 64, 5, 4, wood);
        c.Part(1, 40, 36, 25, wood);
        c.Part(0, 0, 38, 42, wood);
        c.Rect(3, 5, 32, 34, InteriorPalette.Hex(0x2a2c30));
        c.Rect(3, 17, 32, 2, wood.Mid);
        c.Rect(3, 28, 32, 2, wood.Mid);
        for (int x = 5; x < 30; x += 6)
        {
            c.Ellipse(x, 11, 6, 6, InteriorPalette.Hex(0xd8d4c8));
            c.Ellipse(x + 1, 12, 4, 4, InteriorPalette.Hex(0x8a98b8));
        }

        for (int x = 5; x < 32; x += 5)
        {
            c.Rect(x, 25, 3, 3, InteriorPalette.Hex(0xd0c8b8));
            c.Rect(x + 3, 26, 1, 1, InteriorPalette.Hex(0xd0c8b8));
        }

        c.Round(6, 32, 10, 6, InteriorMat.From(InteriorPalette.Hex(0xc8c0b0)));
        c.Rect(22, 33, 8, 5, InteriorPalette.Hex(0xb89a48));
        c.Rect(3, 5, 32, 34, InteriorPalette.Hex(0x7da0b0).WithAlpha(0.2f));
        c.Line(6, 22, 16, 6, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.3f), 2);
        c.Part(3, 45, 15, 16, wood);
        c.Part(20, 45, 15, 16, wood);
        c.Knob(15, 52, InteriorPalette.Brass.Mid);
        c.Knob(21, 52, InteriorPalette.Brass.Mid);
        c.Rect(1, 40, 36, 1, wood.Hi);
        c.Dust(0, 0, 38, 68, r, 0.25f);
    }

    public static void DiningTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        bool cloth = r.Randf() < 0.4f;
        c.Part(3, 11, 5, 17, wood);
        c.Part(60, 11, 5, 17, wood);
        c.Part(6, 11, 56, 3, wood);
        c.Part(0, 6, 68, 5, wood);
        c.Rect(1, 7, 66, 1, wood.Hi);
        if (cloth)
        {
            InteriorMat fab = InteriorPalette.FabricMat(r);
            c.Part(1, 6, 66, 12, fab);
            c.Rect(14, 7, 40, 3, fab.Light);
            for (int x = 3; x < 65; x += 4)
            {
                c.Rect(x, 11, 1, 6, fab.Dark);
            }
        }

        int[] plates = [6, 52];
        foreach (int x in plates)
        {
            c.Rect(x, 4, 10, 2, InteriorPalette.Hex(0xd8d4c8));
            c.Rect(x + 2, 3, 6, 1, InteriorPalette.Hex(0xb8b4a8));
        }

        c.Rect(33, 0, 2, 6, InteriorPalette.Brass.Mid);
        c.Set(33, 0, InteriorPalette.Hex(0xe8b848));
        c.Round(18, 2, 10, 4, InteriorMat.From(InteriorPalette.Hex(0x8a7a5a)));
        c.Grime(0, 0, 68, 28, r, 0.1f, 0.07f);
        c.Dust(0, 0, 68, 28, r, 0.3f);
    }

    public static void KitchenIsland(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cab = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        InteriorMat top = r.Randf() < 0.5f ? InteriorPalette.WoodMat(r) : InteriorPalette.Enamel;
        c.Part(2, 11, 52, 15, cab);
        c.Part(4, 13, 15, 11, InteriorMat.From(cab.Mid.Highlighted(0.04f)));
        c.Part(21, 13, 14, 11, InteriorMat.From(cab.Mid.Highlighted(0.04f)));
        c.Part(37, 13, 15, 11, InteriorMat.From(cab.Mid.Highlighted(0.04f)));
        c.Knob(16, 16, InteriorPalette.Brass.Mid);
        c.Knob(22, 16, InteriorPalette.Brass.Mid);
        c.Knob(34, 16, InteriorPalette.Brass.Mid);
        c.Knob(38, 16, InteriorPalette.Brass.Mid);
        c.Rect(3, 26, 50, 2, cab.Deep);
        c.Part(0, 6, 56, 5, top);
        c.Rect(1, 7, 54, 1, top.Hi);
        c.Round(6, 1, 10, 5, InteriorMat.From(InteriorPalette.Hex(0x8a7a5a)));
        c.Dots(7, 0, 8, 3, InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8483a), InteriorPalette.Hex(0xc8a838)]), 4, r);
        c.Part(30, 4, 14, 2, InteriorPalette.WoodMat(r));
        c.Rect(46, 4, 6, 1, InteriorPalette.Steel.Light);
        c.Grime(0, 0, 56, 28, r, 0.12f, 0.07f);
        c.Dust(0, 0, 56, 28, r, 0.25f);
    }

    public static void Pantry(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 32, 68, wood);
        c.Rect(3, 3, 26, 48, InteriorPalette.Hex(0x2a211c));
        int[] bases = [14, 26, 38, 50];
        for (int i = 0; i < bases.Length; i++)
        {
            int height = i == 0 ? 10 : 11;
            c.Goods(4, bases[i] - height, 24, height, r);
            c.Rect(3, bases[i], 26, 2, wood.Mid);
            c.Rect(3, bases[i], 26, 1, wood.Light);
        }

        c.Part(2, 53, 13, 13, InteriorMat.From(wood.Mid.Shadowed(0.08f)));
        c.Part(17, 53, 13, 13, InteriorMat.From(wood.Mid.Shadowed(0.08f)));
        c.Knob(12, 58, InteriorPalette.Brass.Mid);
        c.Knob(18, 58, InteriorPalette.Brass.Mid);
        c.Rect(1, 1, 30, 1, wood.Hi);
        c.Dust(0, 0, 32, 68, r, 0.25f);
    }

    public static void MicrowaveCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorPalette.Pick(r, [InteriorPalette.Enamel, InteriorPalette.Plastic, InteriorPalette.DarkSteel]);
        c.Part(2, 18, 3, 19, InteriorPalette.Steel);
        c.Part(25, 18, 3, 19, InteriorPalette.Steel);
        c.Part(1, 17, 28, 3, InteriorPalette.Steel);
        c.Part(1, 28, 28, 2, InteriorPalette.Steel);
        c.Part(1, 35, 28, 2, InteriorPalette.Steel);
        c.Rect(2, 37, 3, 3, InteriorPalette.Rubber.Mid);
        c.Rect(25, 37, 3, 3, InteriorPalette.Rubber.Mid);
        c.Goods(6, 20, 18, 8, r);
        c.Part(1, 2, 28, 15, body);
        c.Part(3, 4, 17, 11, InteriorMat.Hex(0x2a3238));
        c.Rect(5, 6, 13, 7, InteriorPalette.Hex(0x1a2024));
        c.Line(6, 12, 10, 6, InteriorPalette.Hex(0xc8d8e0).WithAlpha(0.3f));
        c.Rect(21, 5, 1, 9, InteriorPalette.Steel.Hi);
        c.Rect(23, 5, 4, 2, InteriorPalette.Hex(0x4a8a5a));
        c.Dots(23, 8, 4, 5, body.Dark, 5, r);
        c.Grime(0, 0, 30, 40, r, 0.12f, 0.07f);
        c.Dust(0, 0, 30, 40, r, 0.3f);
    }

    public static void TrashCan(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat can = r.Randf() < 0.5f ? InteriorPalette.Steel : InteriorMat.Hex(0x4a5a4a);
        bool overflow = r.Randf() < 0.5f;
        if (overflow)
        {
            c.Round(3, 0, 12, 9, InteriorMat.Hex(0x2a2a32));
            c.Rect(7, 0, 3, 2, InteriorPalette.Hex(0x1c1c22));
            c.Rect(11, 2, 3, 3, InteriorPalette.Hex(0xcfc6aa));
        }

        c.Part(2, 6, 14, 20, can);
        c.Rect(2, 12, 14, 1, can.Dark);
        c.Rect(2, 19, 14, 1, can.Dark);
        c.Rect(4, 7, 1, 18, can.Hi.Mixed(can.Light, 0.5f));
        if (overflow)
        {
            c.Part(1, 6, 16, 3, can);
        }
        else
        {
            c.Part(1, 3, 16, 4, can);
            c.Rect(7, 0, 4, 3, can.Dark);
        }

        c.Grime(0, 0, 18, 26, r, 0.15f, 0.08f);
        c.Dust(0, 0, 18, 26, r, 0.25f);
    }

    public static void WallShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Books(2, 2, 16, 11, r);
        int middle = r.RandiRange(0, 2);
        if (middle == 0)
        {
            c.Part(21, 5, 7, 8, InteriorPalette.Glass);
            c.Rect(22, 4, 5, 1, InteriorPalette.Steel.Mid);
        }
        else if (middle == 1)
        {
            c.Rect(22, 7, 3, 6, InteriorPalette.Hex(0xd8d0b8));
            c.Set(23, 6, InteriorPalette.Hex(0xe8b848));
        }

        if (r.Randf() < 0.5f)
        {
            c.Round(32, 8, 7, 5, InteriorMat.From(InteriorPalette.Hex(0xa05a3c)));
            c.Line(35, 8, 33, 2, InteriorPalette.Leaf.Mid, 1);
            c.Line(35, 8, 38, 3, InteriorPalette.Leaf.Light, 1);
        }
        else
        {
            c.Part(31, 3, 9, 10, InteriorPalette.Brass);
            c.Rect(33, 5, 5, 6, InteriorPalette.Hex(0x8aa0b8));
        }

        c.Part(4, 16, 3, 4, wood);
        c.Part(37, 16, 3, 4, wood);
        c.Part(0, 13, 44, 4, wood);
        c.Rect(1, 14, 42, 1, wood.Hi);
        c.Dust(0, 0, 44, 20, r, 0.3f);
    }

    public static void Crib(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.From(InteriorPalette.Vary(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc4bca8), InteriorPalette.Hex(0xa89a82), InteriorPalette.Hex(0x9a7a58)]), r, 0.04f));
        InteriorMat fab = InteriorPalette.FabricMat(r);
        c.Part(4, 18, 36, 8, InteriorMat.Hex(0xc8c0b0));
        c.Part(18, 16, 20, 9, fab);
        c.Round(6, 14, 10, 6, InteriorMat.Hex(0xd8d0c0));
        if (r.Randf() < 0.5f)
        {
            c.Ellipse(24, 12, 5, 5, InteriorPalette.Hex(0x9a7a58));
            c.Set(24, 12, InteriorPalette.Hex(0x7a5a40));
            c.Set(28, 12, InteriorPalette.Hex(0x7a5a40));
        }

        for (int x = 6; x < 40; x += 4)
        {
            c.Rect(x, 13, 2, 12, wood.Mid);
            c.Rect(x, 13, 1, 12, wood.Light);
        }

        c.Part(4, 10, 36, 3, wood);
        c.Part(4, 25, 36, 3, wood);
        c.Part(0, 3, 4, 35, wood);
        c.Part(40, 3, 4, 35, wood);
        c.Round(0, 0, 4, 4, wood);
        c.Round(40, 0, 4, 4, wood);
        c.Grime(0, 0, 44, 38, r, 0.12f, 0.07f);
        c.Dust(0, 0, 44, 38, r, 0.3f);
    }

    public static void Vanity(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat fab = InteriorPalette.FabricMat(r);
        c.Part(4, 0, 30, 27, wood);
        c.Rect(6, 2, 26, 23, InteriorPalette.Hex(0x9fb0b4));
        c.Line(9, 14, 16, 4, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.45f), 2);
        c.Line(18, 20, 23, 14, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.3f), 1);
        c.Part(2, 30, 11, 24, wood);
        c.Part(25, 30, 11, 24, wood);
        c.Rect(13, 30, 12, 24, InteriorPalette.Hex(0x1c1620));
        c.Rect(15, 45, 2, 9, wood.Dark);
        c.Rect(21, 45, 2, 9, wood.Dark);
        c.Round(14, 40, 10, 5, fab);
        c.Part(4, 32, 7, 8, wood);
        c.Part(4, 42, 7, 9, wood);
        c.Part(27, 32, 7, 8, wood);
        c.Part(27, 42, 7, 9, wood);
        c.Knob(6, 35, InteriorPalette.Brass.Mid);
        c.Knob(6, 46, InteriorPalette.Brass.Mid);
        c.Knob(29, 35, InteriorPalette.Brass.Mid);
        c.Knob(29, 46, InteriorPalette.Brass.Mid);
        c.Part(0, 26, 38, 4, wood);
        c.Rect(1, 27, 36, 1, wood.Hi);
        c.Bottle(7, 19, 7, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        c.Bottle(12, 20, 6, InteriorPalette.Pick(r, InteriorPalette.PaintColors));
        c.Round(26, 21, 5, 5, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
        c.Rect(32, 24, 4, 2, wood.Dark);
        c.Grime(0, 0, 38, 54, r, 0.12f, 0.07f);
        c.Dust(0, 0, 38, 54, r, 0.3f);
    }

    public static void BunkBed(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat fabA = InteriorPalette.FabricMat(r);
        InteriorMat fabB = InteriorPalette.FabricMat(r);
        InteriorMat pale = InteriorMat.Hex(0xd8d0c0);
        c.Part(0, 0, 4, 66, wood);
        c.Part(58, 0, 4, 66, wood);
        c.Part(5, 15, 52, 8, fabA);
        c.Part(18, 15, 38, 8, fabB);
        c.Round(6, 11, 12, 6, pale);
        c.Part(4, 23, 54, 4, wood);
        c.Part(4, 8, 54, 3, wood);
        c.Part(5, 47, 52, 8, fabB);
        c.Part(18, 47, 38, 8, fabA);
        c.Round(6, 43, 12, 6, pale);
        c.Part(4, 55, 54, 4, wood);
        c.Part(4, 40, 54, 3, wood);
        c.Rect(48, 27, 2, 20, wood.Mid);
        c.Rect(55, 27, 2, 20, wood.Mid);
        for (int y = 30; y < 46; y += 5)
        {
            c.Rect(48, y, 9, 2, wood.Light);
        }

        c.Round(0, 0, 4, 3, wood);
        c.Round(58, 0, 4, 3, wood);
        c.Grime(0, 0, 62, 66, r, 0.12f, 0.07f);
        c.Dust(0, 0, 62, 66, r, 0.25f);
    }

    public static void BedChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat band = InteriorPalette.DarkSteel;
        c.Part(1, 8, 34, 10, wood);
        c.Planks(2, 10, 32, 7, wood, r, 3);
        c.Part(0, 4, 36, 6, wood);
        c.Rect(1, 5, 34, 1, wood.Hi);
        c.Part(5, 4, 3, 14, band);
        c.Part(28, 4, 3, 14, band);
        c.Part(16, 8, 5, 5, InteriorPalette.Brass);
        c.Set(18, 10, InteriorPalette.Hex(0x1c1620));
        if (r.Randf() < 0.6f)
        {
            c.Part(10, 0, 18, 5, InteriorPalette.FabricMat(r));
        }

        c.Grime(0, 0, 36, 18, r, 0.12f, 0.07f);
        c.Dust(0, 0, 36, 18, r, 0.3f);
    }

    public static void LaundryHamper(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wick = InteriorMat.From(InteriorPalette.Vary(InteriorPalette.Hex(0xa28a5a), r, 0.05f));
        InteriorMat fab = InteriorPalette.FabricMat(r);
        c.Round(3, 0, 12, 7, fab);
        c.Rect(14, 4, 3, 8, fab.Dark);
        c.Part(2, 6, 14, 18, wick);
        for (int y = 8; y < 22; y += 2)
        {
            for (int x = 3; x < 15; x++)
            {
                if (((x + (y / 2)) % 2) == 0)
                {
                    c.Set(x, y, wick.Dark);
                }
            }
        }

        c.Part(1, 4, 16, 3, wick);
        c.Rect(2, 14, 14, 1, wick.Deep);
        c.Rect(2, 20, 14, 1, wick.Deep);
        c.Dust(0, 0, 18, 24, r, 0.3f);
    }

    public static void ToyBox(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat paint = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a78b0), InteriorPalette.Hex(0xb8483a), InteriorPalette.Hex(0x5a9a5a), InteriorPalette.Hex(0xd0a83c)]));
        c.Part(0, 5, 28, 15, paint);
        c.Part(0, 3, 28, 4, paint);
        c.Rect(1, 4, 26, 1, paint.Hi);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 8);
            c.Part(x, 10, 6, 6, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
            c.Rect(x + 2, 12, 2, 2, InteriorPalette.Hex(0xe8e0c8));
        }

        c.Part(4, 0, 4, 4, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
        c.Ellipse(14, 0, 5, 4, InteriorPalette.Hex(0xc8403a));
        c.Set(15, 1, InteriorPalette.Hex(0xe8a090));
        c.Grime(0, 0, 28, 20, r, 0.12f, 0.07f);
        c.Dust(0, 0, 28, 20, r, 0.3f);
    }

    public static void WallMirror(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = r.Randf() < 0.5f ? InteriorPalette.Brass : InteriorPalette.WoodMat(r);
        Color glass = InteriorPalette.Hex(0x9fb2b8);
        if (r.Randf() < 0.4f)
        {
            c.Ellipse(0, 0, 22, 34, frame.Deep);
            c.Ellipse(1, 1, 20, 32, frame.Light);
            c.Ellipse(3, 3, 16, 28, glass);
        }
        else
        {
            c.Part(0, 0, 22, 34, frame);
            c.Rect(3, 3, 16, 28, glass);
        }

        c.Line(6, 14, 13, 6, glass.Highlighted(0.4f), 2);
        c.Line(8, 24, 12, 20, glass.Highlighted(0.3f), 1);
        c.Line(14, 28, 17, 24, glass.Shadowed(0.15f), 1);
        if (r.Randf() < 0.4f)
        {
            Color crack = InteriorPalette.Hex(0x3a4448);
            c.Line(11, 4, 9, 16, crack);
            c.Line(9, 16, 14, 28, crack);
            c.Line(9, 16, 5, 21, crack);
        }

        c.Dust(0, 0, 22, 34, r, 0.35f);
    }

    public static void ShowerStall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorPalette.Steel;
        Color tile = InteriorPalette.Hex(0xa8b4b0);
        c.Rect(3, 3, 26, 57, tile);
        for (int y = 3; y < 60; y += 6)
        {
            c.Rect(3, y, 26, 1, tile.Shadowed(0.18f));
        }

        for (int x = 3; x < 29; x += 6)
        {
            c.Rect(x, 3, 1, 57, tile.Shadowed(0.18f));
        }

        c.Rect(24, 4, 1, 12, InteriorPalette.Steel.Mid);
        c.Part(19, 4, 7, 3, InteriorPalette.Steel);
        if (r.Randf() < 0.5f)
        {
            InteriorMat curtain = InteriorPalette.FabricMat(r);
            int width = r.RandiRange(10, 26);
            c.Rect(3, 5, width, 54, curtain.Mid);
            for (int x = 3; x < 3 + width; x += 4)
            {
                c.Rect(x, 5, 1, 54, curtain.Dark);
                c.Rect(x + 1, 5, 1, 54, curtain.Light);
                c.Rect(x, 4, 1, 2, InteriorPalette.Steel.Hi);
            }

            c.Rect(3, 57, width, 2, curtain.Deep);
        }
        else
        {
            c.Rect(3, 5, 26, 54, InteriorPalette.Glass.Light.WithAlpha(0.3f));
            c.Line(9, 8, 8, 30, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.35f));
            c.Line(20, 12, 19, 40, InteriorPalette.Hex(0xe8f0f0).WithAlpha(0.25f));
            c.Rect(25, 28, 1, 10, InteriorPalette.Steel.Hi);
        }

        c.Part(0, 0, 32, 4, frame);
        c.Part(0, 0, 3, 66, frame);
        c.Part(29, 0, 3, 66, frame);
        c.Part(0, 59, 32, 7, InteriorPalette.Enamel);
        c.Grime(0, 0, 32, 66, r, 0.16f, 0.09f);
        c.Dust(0, 0, 32, 66, r, 0.2f);
    }

    public static void TowelRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 1, 24, 3, InteriorPalette.Steel);
        c.Part(0, 0, 3, 6, InteriorPalette.Steel);
        c.Part(21, 0, 3, 6, InteriorPalette.Steel);
        int[] towels = [3, 13];
        foreach (int x in towels)
        {
            int width = r.RandiRange(8, 10);
            int height = r.RandiRange(13, 17);
            InteriorMat fab = InteriorPalette.FabricMat(r);
            c.Part(x, 3, width, height, fab);
            c.Rect(x + 1, 3, width - 2, 2, fab.Light);
            c.Rect(x + 1, height - 4, width - 2, 1, fab.Hi);
            c.Rect(x + 1, height - 2, width - 2, 1, fab.Dark);
            c.Rect(x + width - 2, 5, 1, height - 4, fab.Dark);
        }

        c.Grime(0, 0, 24, 20, r, 0.14f, 0.07f);
        c.Dust(0, 0, 24, 20, r, 0.25f);
    }

    public static void BathMat(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        c.Round(0, 0, 26, 14, fab);
        c.Frame(3, 3, 20, 8, fab.Dark);
        c.Rect(5, 5, 16, 4, fab.Light);
        c.Dots(0, 0, 26, 14, fab.Hi, 14, r);
        c.Dots(0, 0, 26, 14, fab.Dark, 14, r);
        c.Grime(0, 0, 26, 14, r, 0.2f, 0.08f);
    }

    public static void Radiator(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat paint = InteriorPalette.Pick(r, [InteriorPalette.Enamel, InteriorMat.Hex(0xb8b098), InteriorMat.Hex(0x6a6258)]);
        c.Rect(4, 21, 4, 3, paint.Deep);
        c.Rect(32, 21, 4, 3, paint.Deep);
        for (int x = 3; x < 38; x += 4)
        {
            c.Part(x, 2, 4, 19, paint);
        }

        c.Part(1, 0, 38, 3, paint);
        c.Part(1, 19, 38, 3, paint);
        c.Part(0, 17, 3, 4, InteriorPalette.Brass);
        c.Knob(0, 13, InteriorPalette.Brass.Mid);
        c.Dots(2, 4, 36, 16, InteriorPalette.Hex(0x8a5a3a), 8, r);
        c.Grime(0, 0, 40, 24, r, 0.12f, 0.08f);
        c.Dust(0, 0, 40, 24, r, 0.3f);
    }

    public static void FireExtinguisher(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.Hex(0xa8322e);
        c.Part(1, 5, 8, 17, red);
        c.Part(3, 2, 4, 4, InteriorPalette.Steel);
        c.Part(1, 1, 7, 2, InteriorPalette.DarkSteel);
        c.Rect(6, 3, 3, 1, InteriorPalette.Steel.Light);
        c.Line(8, 4, 9, 11, InteriorPalette.Rubber.Mid);
        c.Rect(2, 10, 6, 5, InteriorPalette.Hex(0xd8d0b8));
        c.Rect(3, 11, 4, 1, InteriorPalette.Hex(0x3a3340));
        c.Rect(3, 13, 4, 1, red.Dark);
        c.Set(4, 4, InteriorPalette.Hex(0x3a8a4a));
        c.Set(1, 2, InteriorPalette.Hex(0xd8b848));
        c.Rect(0, 8, 10, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(0, 17, 10, 2, InteriorPalette.DarkSteel.Mid);
        c.Grime(0, 0, 10, 22, r, 0.14f, 0.08f);
        c.Dust(0, 0, 10, 22, r, 0.3f);
    }

    public static void Calendar(PixelCanvas c, RandomNumberGenerator r)
    {
        Color paper = InteriorPalette.Hex(0xd8d0b8);
        Color ink = InteriorPalette.Hex(0x3a3340);
        c.Rect(0, 0, 18, 24, paper);
        c.Rect(17, 0, 1, 24, paper.Shadowed(0.2f));
        c.Rect(0, 23, 18, 1, paper.Shadowed(0.25f));
        c.Rect(0, 0, 18, 3, InteriorPalette.Hex(0x8a3a3a));
        c.Set(4, 1, InteriorPalette.Hex(0x1c1620));
        c.Set(13, 1, InteriorPalette.Hex(0x1c1620));
        c.Rect(1, 4, 16, 8, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8aa0b8), InteriorPalette.Hex(0xb8a070), InteriorPalette.Hex(0x9ab090)]));
        c.Polygon([new(1, 12), new(7, 7), new(13, 12)], InteriorPalette.Hex(0x5a7a4a));
        c.Ellipse(11, 5, 3, 3, InteriorPalette.Hex(0xe0c870));
        c.Rect(5, 13, 8, 1, ink);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                c.Set(2 + (col * 2), 16 + (row * 2), col == 0 ? InteriorPalette.Hex(0xa8484a) : ink.Mixed(paper, 0.3f));
                if (r.Randf() < 0.15f)
                {
                    c.Set(1 + (col * 2), 15 + (row * 2), InteriorPalette.Hex(0xc8403a));
                }
            }
        }

        c.Dust(0, 0, 18, 24, r, 0.3f);
    }

    public static void PottedTree(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pot = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa05a3c), InteriorPalette.Hex(0x7a8088), InteriorPalette.Hex(0x9a7a5a)]));
        InteriorMat wood = InteriorMat.Hex(0x5f4a38);
        bool dry = r.Randf() < 0.3f;
        InteriorMat leaf = dry ? InteriorMat.Hex(0x7a6a3a) : InteriorMat.From(InteriorPalette.Hex(r.Randf() < 0.5f ? 0x4e7a42 : 0x3f6a50));
        c.Rect(12, 26, 3, 24, wood.Mid);
        c.Rect(12, 26, 1, 24, wood.Light);
        c.Rect(14, 26, 1, 24, wood.Dark);
        c.Line(13, 34, 6, 24, wood.Dark);
        c.Line(13, 30, 20, 20, wood.Dark);
        Vector2I[] spots = [new(13, 8), new(7, 15), new(19, 15), new(13, 17), new(8, 23), new(18, 23)];
        int[] jitter = [r.RandiRange(-1, 1), r.RandiRange(-1, 1), r.RandiRange(-1, 1), r.RandiRange(-1, 1), r.RandiRange(-1, 1), r.RandiRange(-1, 1)];
        for (int i = 0; i < spots.Length; i++)
        {
            c.Ellipse(spots[i].X - 6, spots[i].Y + jitter[i] - 5, 13, 11, leaf.Dark);
        }

        for (int i = 0; i < spots.Length; i++)
        {
            c.Ellipse(spots[i].X - 6, spots[i].Y + jitter[i] - 5, 11, 9, leaf.Mid);
        }

        for (int i = 0; i < spots.Length; i++)
        {
            c.Ellipse(spots[i].X - 5, spots[i].Y + jitter[i] - 4, 6, 4, leaf.Light);
        }

        c.Dots(0, 0, 26, 32, leaf.Hi, 14, r);
        c.Part(4, 48, 18, 4, pot);
        c.Rect(5, 50, 16, 1, InteriorPalette.Hex(0x3a2c24));
        for (int y = 52; y < 62; y++)
        {
            int inset = (y - 52) / 4;
            c.Rect(6 + inset, y, 14 - (inset * 2), 1, pot.Mid);
            c.Set(6 + inset, y, pot.Light);
            c.Set(19 - inset, y, pot.Dark);
        }

        c.Rect(8, 61, 10, 1, pot.Deep);
        c.Grime(0, 0, 26, 62, r, 0.1f, 0.07f);
        c.Dust(0, 0, 26, 62, r, 0.2f);
    }
}
