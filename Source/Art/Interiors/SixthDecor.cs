namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of the fifth round: cellar and attic pieces, restaurant and shop fixtures, office machines, school, ward and library pieces, a choir, workshop machines, a karaoke stage, a pinball machine and cell bunks.</summary>
internal static partial class SixthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["furnace_boiler"] = FurnaceBoiler,
        ["preserves_shelf"] = PreservesShelf,
        ["attic_trunk"] = AtticTrunk,
        ["dress_form"] = DressForm,
        ["salad_bar"] = SaladBar,
        ["fryer_station"] = FryerStation,
        ["pizza_oven"] = PizzaOven,
        ["steel_prep_table"] = SteelPrepTable,
        ["soda_fountain"] = SodaFountain,
        ["shoe_wall"] = ShoeWall,
        ["fitting_room"] = FittingRoom,
        ["data_cabinet"] = ServerRack,
        ["drafting_table"] = DraftingTable,
        ["mailroom_sorter"] = MailroomSorter,
        ["science_bench"] = ScienceBench,
        ["x_ray_machine"] = XRayMachine,
        ["surgical_lamp"] = SurgicalLamp,
        ["book_return_cart"] = BookReturnCart,
        ["choir_stalls"] = ChoirStalls,
        ["welding_booth"] = WeldingBooth,
        ["stamping_press"] = HydraulicPress,
        ["karaoke_stage"] = KaraokeStage,
        ["pinball_machine"] = PinballMachine,
        ["cell_bunk"] = CellBunk,
        ["manor_grand_piano"] = ManorGrandPiano,
        ["manor_wine_cask"] = ManorWineCask,
        ["manor_palm_stand"] = ManorPalmStand,
        ["manor_globe_stand"] = ManorGlobeStand,
        ["floor_glass"] = FloorGlass,
        ["floor_papers"] = FloorPapers,
        ["floor_leaves"] = FloorLeaves,
        ["burn_scorch"] = BurnScorch,
        ["rubble_floor"] = RubbleFloor,
        ["wall_claw_marks"] = WallClawMarks,
        ["wall_scorch"] = WallScorch,
    };

    /// <summary>The decals that fade into the wall or floor and are painted without a dark outline.</summary>
    public static readonly HashSet<string> Soft = ["floor_glass", "floor_papers", "floor_leaves", "burn_scorch", "wall_claw_marks", "wall_scorch"];

    private static readonly Color paper = InteriorPalette.Hex(0xdcd6c4);

    public static void FurnaceBoiler(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = InteriorMat.Hex(r.Randf() < 0.5f ? 0x7a8a7a : 0x8a5a3a);
        c.Part(4, 14, 30, 44, shell);
        c.Part(0, 0, 12, 16, InteriorPalette.DarkSteel);
        c.Rect(2, 14, 8, 6, InteriorPalette.DarkSteel.Mid);
        c.Part(10, 30, 14, 12, InteriorPalette.DarkSteel);
        c.Rect(12, 33, 10, 6, InteriorPalette.Hex(0x1a1418));
        c.Rect(14, 36, 6, 2, InteriorPalette.Hex(0xb8602a));
        c.Part(26, 20, 6, 6, InteriorPalette.Steel);
        c.Set(28, 22, InteriorPalette.Hex(0xb83a34));
        c.Rect(6, 52, 26, 3, InteriorPalette.DarkSteel.Dark);
        c.Rect(34, 28, 4, 24, InteriorPalette.Steel.Mid);
        c.Rect(34, 28, 1, 24, InteriorPalette.Steel.Light);
        c.Dust(0, 0, 40, 58, r, 0.3f);
    }

    public static void PreservesShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 48, 60, wood);
        for (int row = 0; row < 4; row++)
        {
            int y = 4 + (row * 14);
            c.Rect(2, y + 10, 44, 2, wood.Dark);
            for (int i = 0; i < 7; i++)
            {
                Color jar = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a3a2a), InteriorPalette.Hex(0x7a8a3a), InteriorPalette.Hex(0xc89a38), InteriorPalette.Hex(0x5a2a3a)]);
                if (r.Randf() < 0.85f)
                {
                    c.Rect(3 + (i * 6), y + 3, 5, 7, jar);
                    c.Rect(3 + (i * 6), y + 2, 5, 1, InteriorPalette.Steel.Mid);
                    c.Set(4 + (i * 6), y + 5, jar.Highlighted(0.5f));
                }
            }
        }

        c.Dust(0, 0, 48, 60, r, 0.35f);
    }

    public static void AtticTrunk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 8, 34, 18, wood);
        c.Part(0, 2, 34, 8, wood);
        c.Rect(2, 4, 30, 1, wood.Light);
        c.Rect(6, 2, 2, 24, InteriorPalette.Brass.Dark);
        c.Rect(26, 2, 2, 24, InteriorPalette.Brass.Dark);
        c.Part(14, 8, 6, 5, InteriorPalette.Brass);
        c.Rect(16, 10, 2, 2, InteriorPalette.Brass.Deep);
        c.Rect(1, 24, 3, 2, InteriorPalette.Rubber.Deep);
        c.Rect(30, 24, 3, 2, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 34, 26, r, 0.45f);
    }

    public static void DressForm(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = InteriorMat.Hex(0xc8bca0);
        c.Rect(9, 40, 2, 10, InteriorPalette.DarkSteel.Mid);
        c.Part(3, 48, 14, 4, InteriorPalette.DarkSteel);
        c.Ellipse(5, 12, 10, 14, cloth.Dark);
        c.Ellipse(5, 12, 9, 13, cloth.Mid);
        c.Ellipse(4, 24, 12, 16, cloth.Dark);
        c.Ellipse(4, 24, 11, 15, cloth.Mid);
        c.Rect(7, 14, 2, 20, cloth.Light);
        c.Rect(8, 6, 4, 7, cloth.Mid);
        c.Ellipse(8, 2, 4, 5, InteriorPalette.Brass.Mid);
        c.Line(4, 30, 15, 30, InteriorPalette.Hex(0x8a3a3a), 1);
        c.Dust(0, 0, 20, 52, r, 0.3f);
    }

    public static void SaladBar(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 14, 64, 24, steel);
        c.Rect(2, 16, 60, 2, InteriorPalette.Glass.Light);
        c.Part(2, 24, 60, 12, InteriorPalette.DarkSteel);
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + (i * 12);
            c.Part(x, 20, 10, 6, InteriorPalette.Enamel);
            Color food = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x5a8a40), InteriorPalette.Hex(0xb84a30), InteriorPalette.Hex(0xc8a840), InteriorPalette.Hex(0x7a9a4a), InteriorPalette.Hex(0xd8c8a0)]);
            c.Rect(x + 1, 21, 8, 3, food);
            c.Set(x + 2, 21, food.Highlighted(0.4f));
        }

        c.Part(0, 0, 64, 14, InteriorPalette.Glass);
        c.Rect(1, 1, 62, 2, InteriorPalette.Glass.Hi);
        c.Rect(2, 12, 60, 2, InteriorPalette.DarkSteel.Mid);
        c.Rect(4, 36, 3, 2, InteriorPalette.Rubber.Deep);
        c.Rect(57, 36, 3, 2, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 64, 38, r, 0.3f);
    }

    public static void FryerStation(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 16, 48, 30, InteriorPalette.Steel);
        c.Part(2, 20, 20, 20, InteriorPalette.DarkSteel);
        c.Part(26, 20, 20, 20, InteriorPalette.DarkSteel);
        c.Rect(5, 22, 14, 4, InteriorPalette.Hex(0x7a5a1c));
        c.Rect(29, 22, 14, 4, InteriorPalette.Hex(0x6a4a18));
        c.Rect(6, 22, 5, 1, InteriorPalette.Hex(0xc8a040));
        c.Part(4, 0, 40, 16, InteriorPalette.DarkSteel);
        c.Rect(6, 3, 36, 2, InteriorPalette.Steel.Light);
        for (int i = 0; i < 4; i++)
        {
            c.Knob(8 + (i * 10), 30, InteriorPalette.Hex(0xb8483a));
        }

        c.Grime(0, 16, 48, 30, r, 0.25f, 0.2f);
    }

    public static void PizzaOven(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brick = InteriorMat.Hex(r.Randf() < 0.5f ? 0x8a4a3a : 0x9a6a4a);
        c.Part(2, 20, 48, 40, brick);
        c.Polygon([new Vector2I(6, 22), new Vector2I(26, 4), new Vector2I(46, 22)], brick.Mid);
        c.Part(20, 0, 12, 12, brick);
        for (int y = 24; y < 58; y += 5)
        {
            c.Rect(3, y, 46, 1, brick.Deep);
        }

        c.Rect(10, 30, 32, 22, InteriorPalette.Hex(0x1a1418));
        c.Rect(12, 36, 28, 14, InteriorPalette.Hex(0x2a1814));
        c.Rect(16, 42, 20, 6, InteriorPalette.Hex(0xc8602a));
        c.Rect(20, 44, 12, 3, InteriorPalette.Hex(0xe8b848));
        c.Rect(8, 52, 36, 2, InteriorPalette.Hex(0x4c3526));
        c.Rect(46, 36, 2, 20, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 52, 60, r, 0.25f);
    }

    public static void SteelPrepTable(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 6, 56, 6, InteriorPalette.Steel);
        c.Rect(2, 7, 52, 1, InteriorPalette.Steel.Hi);
        c.Rect(3, 12, 2, 16, InteriorPalette.DarkSteel.Mid);
        c.Rect(51, 12, 2, 16, InteriorPalette.DarkSteel.Mid);
        c.Part(4, 18, 48, 2, InteriorPalette.Steel);
        c.Part(8, 2, 8, 4, InteriorPalette.Enamel);
        c.Rect(30, 3, 12, 3, InteriorPalette.Hex(0xb8483a));
        c.Rect(32, 2, 8, 1, InteriorPalette.Hex(0xe8e4d8));
        if (r.Randf() < 0.5f)
        {
            c.Rect(20, 4, 6, 2, InteriorPalette.Hex(0xd8d4c8));
        }

        c.Dust(0, 0, 56, 28, r, 0.25f);
    }

    public static void SodaFountain(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 18, 56, 26, InteriorMat.Hex(0x3a6a6a));
        c.Rect(2, 22, 52, 1, InteriorPalette.Hex(0xd8d4c8));
        c.Part(0, 14, 56, 5, InteriorMat.Hex(0xd8d4c8));
        for (int i = 0; i < 4; i++)
        {
            int x = 6 + (i * 12);
            c.Part(x, 0, 8, 14, InteriorPalette.Steel);
            c.Rect(x + 3, 2, 2, 8, InteriorPalette.Hex(i % 2 == 0 ? 0xb8483a : 0x3a78b0));
            c.Rect(x + 1, 11, 6, 2, InteriorPalette.DarkSteel.Mid);
        }

        c.Rect(4, 28, 48, 10, InteriorPalette.Hex(0x2c5252));
        c.Rect(26, 30, 4, 6, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 56, 44, r, 0.25f);
    }

    public static void ShoeWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 56, 58, wood);
        for (int row = 0; row < 4; row++)
        {
            int y = 4 + (row * 13);
            c.Rect(2, y + 9, 52, 2, wood.Dark);
            for (int i = 0; i < 5; i++)
            {
                Color leather = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a2a22), InteriorPalette.Hex(0x8a3a2a), InteriorPalette.Hex(0xc8c0a8), InteriorPalette.Hex(0x2a3a5a), InteriorPalette.Hex(0x6a5a3a)]);
                if (r.Randf() < 0.85f)
                {
                    int x = 4 + (i * 10);
                    c.Rect(x, y + 4, 8, 5, leather);
                    c.Rect(x + 5, y + 2, 3, 3, leather);
                    c.Rect(x, y + 8, 8, 1, InteriorPalette.Rubber.Deep);
                    c.Set(x + 1, y + 5, leather.Highlighted(0.5f));
                }
            }
        }

        c.Dust(0, 0, 56, 58, r, 0.3f);
    }

    public static void FittingRoom(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 36, 62, wood);
        c.Rect(3, 4, 30, 54, wood.Dark);
        InteriorMat curtain = InteriorPalette.FabricMat(r);
        c.Rect(4, 6, 28, 50, curtain.Mid);
        for (int x = 6; x < 30; x += 4)
        {
            c.Rect(x, 6, 1, 50, curtain.Dark);
            c.Rect(x + 2, 6, 1, 50, curtain.Light);
        }

        c.Rect(4, 4, 28, 3, InteriorPalette.Brass.Mid);
        c.Rect(26, 30, 3, 8, InteriorPalette.Brass.Dark);
        c.Rect(4, 56, 28, 2, curtain.Deep);
        c.Rect(8, 58, 4, 4, InteriorPalette.Hex(0x3a2a22));
        c.Dust(0, 0, 36, 62, r, 0.3f);
    }

    public static void ServerRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 64, InteriorPalette.Plastic);
        for (int row = 0; row < 9; row++)
        {
            int y = 4 + (row * 6);
            c.Rect(3, y, 24, 4, InteriorPalette.DarkSteel.Dark);
            c.Rect(3, y, 24, 1, InteriorPalette.DarkSteel.Light);
            c.Set(5, y + 2, r.Randf() < 0.3f ? InteriorPalette.Hex(0x7a2a2a) : InteriorPalette.Hex(0x2a4a2a));
            c.Rect(10, y + 2, 12, 1, InteriorPalette.Plastic.Deep);
        }

        c.Rect(26, 40, 2, 22, InteriorPalette.Hex(0x2a2a30));
        c.Rect(26, 52, 2, 10, InteriorPalette.Hex(0xc8a028));
        c.Dust(0, 0, 30, 64, r, 0.3f);
    }

    public static void DraftingTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Polygon([new Vector2I(4, 10), new Vector2I(48, 2), new Vector2I(52, 16), new Vector2I(2, 18)], wood.Mid);
        c.Line(4, 10, 48, 2, wood.Light, 1);
        c.Line(2, 18, 52, 16, wood.Dark, 1);
        c.Rect(10, 8, 30, 7, paper);
        c.Line(12, 11, 34, 10, InteriorPalette.Hex(0x3a5a8a), 1);
        c.Line(16, 13, 30, 9, InteriorPalette.Hex(0x3a5a8a), 1);
        c.Rect(6, 18, 3, 18, InteriorPalette.DarkSteel.Mid);
        c.Rect(44, 17, 3, 19, InteriorPalette.DarkSteel.Mid);
        c.Rect(4, 34, 8, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(42, 34, 8, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(20, 26, 12, 3, InteriorPalette.DarkSteel.Mid);
        c.Dust(0, 0, 52, 36, r, 0.25f);
    }

    public static void MailroomSorter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 4, 56, 50, wood);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 7; col++)
            {
                int x = 3 + (col * 7);
                int y = 7 + (row * 10);
                c.Rect(x, y, 6, 8, wood.Deep);
                if (r.Randf() < 0.6f)
                {
                    c.Rect(x + 1, y + 3, 4, 5, paper);
                    c.Rect(x + 1, y + 3, 4, 1, paper.Highlighted(0.2f));
                }
            }
        }

        c.Part(0, 0, 56, 5, wood);
        c.Dust(0, 0, 56, 54, r, 0.3f);
    }

    public static void ScienceBench(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 8, 60, 6, InteriorMat.Hex(0x2a2e32));
        c.Rect(2, 9, 56, 1, InteriorPalette.Hex(0x4a5258));
        c.Part(2, 14, 56, 16, InteriorPalette.WoodMat(r));
        c.Rect(28, 16, 1, 14, InteriorPalette.Hex(0x1a1418));
        c.Part(8, 0, 6, 9, InteriorPalette.Glass);
        c.Rect(9, 4, 4, 4, InteriorPalette.Hex(0x7ab050));
        c.Part(18, 3, 4, 6, InteriorPalette.Glass);
        c.Rect(19, 6, 2, 2, InteriorPalette.Hex(0xb8483a));
        c.Part(40, 4, 10, 5, InteriorPalette.DarkSteel);
        c.Rect(42, 1, 2, 4, InteriorPalette.Steel.Light);
        c.Rect(50, 2, 3, 7, InteriorPalette.Steel.Mid);
        c.Dust(0, 0, 60, 32, r, 0.25f);
    }

    public static void XRayMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 38, 56, 18, InteriorPalette.Enamel);
        c.Part(4, 28, 48, 10, InteriorMat.Hex(0x3a424a));
        c.Rect(6, 29, 44, 2, InteriorPalette.DarkSteel.Light);
        c.Part(24, 0, 8, 30, InteriorPalette.Enamel);
        c.Part(14, 0, 28, 10, InteriorPalette.Steel);
        c.Rect(16, 2, 24, 2, InteriorPalette.Steel.Hi);
        c.Part(20, 8, 16, 6, InteriorPalette.DarkSteel);
        c.Rect(2, 44, 8, 6, InteriorPalette.Plastic.Mid);
        c.Set(4, 46, InteriorPalette.Hex(0x3a8a4a));
        c.Set(6, 46, InteriorPalette.Hex(0xb8483a));
        c.Dust(0, 0, 56, 56, r, 0.25f);
    }

    public static void SurgicalLamp(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(4, 58, 20, 8, InteriorPalette.DarkSteel);
        c.Rect(13, 22, 2, 38, InteriorPalette.Steel.Mid);
        c.Rect(13, 22, 1, 38, InteriorPalette.Steel.Light);
        c.Line(14, 22, 6, 12, InteriorPalette.Steel.Mid, 2);
        c.Part(0, 0, 28, 12, InteriorPalette.Enamel);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(3 + (i * 5), 4, 3, 5, InteriorPalette.Hex(0x6a6e72));
        }

        c.Rect(2, 1, 24, 1, InteriorPalette.Enamel.Hi);
        c.Rect(0, 62, 4, 4, InteriorPalette.Rubber.Deep);
        c.Rect(24, 62, 4, 4, InteriorPalette.Rubber.Deep);
    }

    public static void BookReturnCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 6, 38, 22, wood);
        c.Rect(2, 8, 34, 8, wood.Deep);
        c.Books(3, 8, 32, 8, r);
        c.Rect(2, 18, 34, 2, wood.Dark);
        c.Books(3, 19, 32, 8, r);
        c.Rect(36, 0, 2, 20, InteriorPalette.DarkSteel.Mid);
        c.Rect(32, 0, 6, 2, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(3, 28, 6, 6, InteriorPalette.Rubber.Deep);
        c.Ellipse(29, 28, 6, 6, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 38, 34, r, 0.25f);
    }

    public static void ChoirStalls(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x5f4030);
        c.Part(0, 0, 64, 10, wood);
        for (int i = 0; i < 4; i++)
        {
            c.Part(2 + (i * 16), 0, 12, 10, wood);
            c.Rect(5 + (i * 16), 3, 6, 2, wood.Light);
        }

        c.Part(0, 10, 64, 14, wood);
        c.Rect(2, 12, 60, 2, wood.Light);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(5 + (i * 16), 16, 8, 5, wood.Deep);
        }

        c.Part(0, 24, 64, 16, InteriorMat.From(wood.Dark));
        c.Rect(2, 26, 60, 1, wood.Mid);
        for (int x = 4; x < 62; x += 12)
        {
            c.Rect(x, 24, 4, 16, wood.Deep);
        }

        c.Dust(0, 0, 64, 40, r, 0.3f);
    }

    public static void WeldingBooth(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 50, 62, InteriorMat.Hex(0x4a525a));
        c.Part(4, 4, 42, 40, InteriorMat.Hex(0x2e343a));
        c.Rect(6, 28, 38, 14, InteriorPalette.Hex(0x232830));
        c.Part(8, 46, 34, 6, InteriorPalette.Steel);
        c.Rect(10, 48, 30, 1, InteriorPalette.Steel.Hi);
        c.Rect(10, 52, 4, 10, InteriorPalette.DarkSteel.Mid);
        c.Rect(36, 52, 4, 10, InteriorPalette.DarkSteel.Mid);
        c.Rect(20, 36, 2, 10, InteriorPalette.Hex(0x1a1a1e));
        c.Rect(26, 40, 14, 3, InteriorPalette.Hex(0xc8a028));
        c.Set(36, 44, InteriorPalette.Hex(0xe8b848));
        c.Grime(0, 0, 50, 62, r, 0.3f, 0.2f);
    }

    public static void HydraulicPress(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat paint = InteriorMat.Hex(r.Randf() < 0.5f ? 0x4a6a8a : 0x6a8a4a);
        c.Part(0, 54, 52, 18, paint);
        c.Part(4, 0, 8, 56, paint);
        c.Part(40, 0, 8, 56, paint);
        c.Part(0, 0, 52, 14, paint);
        c.Part(20, 14, 12, 22, InteriorPalette.Steel);
        c.Rect(22, 16, 2, 18, InteriorPalette.Steel.Hi);
        c.Part(14, 36, 24, 6, InteriorPalette.DarkSteel);
        c.Part(8, 48, 36, 8, InteriorPalette.DarkSteel);
        c.Rect(22, 4, 8, 6, InteriorPalette.Hex(0xc8a028));
        c.Rect(14, 18, 4, 2, InteriorPalette.Hex(0x1a1a1e));
        c.Grime(0, 0, 52, 72, r, 0.3f, 0.25f);
    }

    public static void KaraokeStage(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x3a2a34);
        c.Part(0, 12, 70, 18, wood);
        c.Rect(2, 14, 66, 2, wood.Light);
        c.Rect(4, 22, 62, 1, wood.Deep);
        c.Part(4, 0, 12, 14, InteriorPalette.Plastic);
        c.Rect(6, 2, 8, 4, InteriorPalette.Hex(0x1a1a1e));
        c.Ellipse(8, 7, 4, 4, InteriorPalette.DarkSteel.Mid);
        c.Rect(32, 0, 2, 14, InteriorPalette.Steel.Mid);
        c.Rect(30, 0, 6, 3, InteriorPalette.Plastic.Deep);
        c.Part(50, 4, 14, 10, InteriorPalette.Plastic);
        c.Rect(52, 6, 10, 5, InteriorPalette.Glass.Dark);
        c.Rect(53, 7, 6, 1, InteriorPalette.Hex(0x5a9a8a));
        for (int i = 0; i < 5; i++)
        {
            c.Set(6 + (i * 14), 24, InteriorPalette.Hex(i % 2 == 0 ? 0xb8483a : 0xc8a028));
        }

        c.Dust(0, 0, 70, 30, r, 0.3f);
    }

    public static void PinballMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(r.Randf() < 0.5f ? 0x4a3a7a : 0x7a3a3a);
        c.Part(2, 0, 24, 20, body);
        c.Rect(5, 3, 18, 12, InteriorPalette.Hex(0x1a1428));
        c.Rect(7, 5, 14, 2, InteriorPalette.Hex(0xe8b848));
        c.Rect(9, 9, 10, 2, InteriorPalette.Hex(0x4adfff));
        c.Part(0, 20, 28, 20, body);
        c.Rect(3, 22, 22, 14, InteriorPalette.Glass.Dark);
        c.Rect(4, 23, 20, 1, InteriorPalette.Glass.Hi);
        c.Ellipse(8, 27, 4, 4, InteriorPalette.Hex(0xc8a028));
        c.Ellipse(16, 30, 4, 4, InteriorPalette.Hex(0xb8483a));
        c.Part(3, 40, 4, 10, InteriorPalette.DarkSteel);
        c.Part(21, 40, 4, 10, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 28, 50, r, 0.3f);
    }

    public static void CellBunk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.Hex(0x5a626a);
        InteriorMat sheet = InteriorMat.Hex(r.Randf() < 0.5f ? 0x6a7a6a : 0x7a7a82);
        c.Rect(2, 0, 3, 58, steel.Mid);
        c.Rect(51, 0, 3, 58, steel.Mid);
        c.Part(2, 14, 52, 5, steel);
        c.Part(4, 8, 48, 7, sheet);
        c.Rect(5, 9, 12, 5, InteriorPalette.Hex(0xc8c4b0));
        c.Part(2, 38, 52, 5, steel);
        c.Part(4, 32, 48, 7, sheet);
        c.Rect(5, 33, 12, 5, InteriorPalette.Hex(0xc8c4b0));
        c.Rect(2, 56, 3, 2, InteriorPalette.Rubber.Deep);
        c.Rect(51, 56, 3, 2, InteriorPalette.Rubber.Deep);
        c.Rect(2, 20, 3, 14, steel.Dark);
        c.Dust(0, 0, 56, 58, r, 0.3f);
    }
}
