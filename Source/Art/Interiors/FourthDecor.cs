namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of the fourth round: a copier, toilet stalls, a bakery oven, a butcher block, a deli case, nursery pieces, a steel cell toilet, a lectern, ward equipment, a pharmacy counter, a cleaning cart, a palm, a sewing table, a wine rack, a weight bench, a folding screen, a fume hood, a coat rail and an ice machine.</summary>
internal static partial class FourthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["copier_machine"] = CopierMachine,
        ["toilet_stalls"] = ToiletStalls,
        ["bakery_oven"] = BakeryOven,
        ["butcher_block"] = ButcherBlock,
        ["deli_case"] = DeliCase,
        ["kids_table"] = KidsTable,
        ["rocking_horse"] = RockingHorse,
        ["toy_kitchen"] = ToyKitchen,
        ["cell_toilet"] = CellToilet,
        ["lectern"] = Lectern,
        ["vital_monitor"] = VitalMonitor,
        ["bedside_curtain"] = BedsideCurtain,
        ["pharmacy_counter"] = PharmacyCounter,
        ["cleaning_cart"] = CleaningCart,
        ["potted_palm"] = PottedPalm,
        ["sewing_table"] = SewingTable,
        ["wine_rack"] = WineRack,
        ["weight_bench"] = WeightBench,
        ["folding_screen"] = FoldingScreen,
        ["lab_hood"] = LabHood,
        ["coat_rail"] = CoatRail,
        ["ice_machine"] = IceMachine,
        ["meat_hooks"] = MeatHooks,
        ["fire_hose_cabinet"] = FireHoseCabinet,
        ["wall_blood_spray"] = WallBloodSpray,
        ["wall_mold"] = WallMold,
        ["wall_bullet_holes"] = WallBulletHoles,
        ["wall_pennants"] = WallPennants,
        ["wall_graffiti_tag"] = WallGraffitiTag,
        ["wall_jars"] = WallJars,
        ["wall_water_stain"] = WallWaterStain,
        ["floor_scuffs"] = FloorScuffs,
        ["floor_ash"] = FloorAsh,
        ["drag_marks"] = DragMarks,
        ["shell_casings"] = ShellCasings,
        ["play_mat"] = PlayMat,
    };

    /// <summary>The decals that fade into the wall or floor and are painted without a dark outline.</summary>
    public static readonly HashSet<string> Soft = ["wall_blood_spray", "wall_mold", "wall_bullet_holes", "wall_graffiti_tag", "wall_water_stain", "floor_scuffs", "floor_ash", "drag_marks", "shell_casings"];

    private static readonly Color paper = InteriorPalette.Hex(0xdcd6c4);

    private static InteriorMat PickMat(RandomNumberGenerator r, params int[] colors)
        => InteriorMat.Hex(colors[r.RandiRange(0, colors.Length - 1)]);

    private static void Wheels(PixelCanvas c, int x, int y, int width)
    {
        c.Ellipse(x, y, 5, 5, InteriorPalette.Rubber.Deep);
        c.Ellipse(x + width - 5, y, 5, 5, InteriorPalette.Rubber.Deep);
        c.Set(x + 1, y + 1, InteriorPalette.Steel.Mid);
        c.Set(x + width - 4, y + 1, InteriorPalette.Steel.Mid);
    }

    public static void CopierMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.Hex(r.Randf() < 0.5f ? 0xc8c8c0 : 0xb4bcc4);
        c.Part(1, 14, 30, 20, body);
        c.Part(0, 8, 32, 8, InteriorPalette.DarkSteel);
        c.Rect(3, 9, 26, 2, InteriorPalette.Glass.Light);
        c.Rect(3, 9, 8, 1, InteriorPalette.Glass.Hi);
        if (r.Randf() < 0.6f)
        {
            c.Rect(8, 4, 15, 5, paper);
            c.Rect(8, 4, 15, 1, paper.Highlighted(0.3f));
            c.Rect(10, 6, 9, 1, paper.Shadowed(0.35f));
        }

        c.Rect(22, 18, 7, 4, InteriorPalette.DarkSteel.Deep);
        c.Set(23, 19, InteriorPalette.Hex(0x3a8a4a));
        c.Set(25, 19, InteriorPalette.Hex(0xb8483a));
        c.Set(27, 19, InteriorPalette.Steel.Light);
        c.Part(3, 23, 17, 9, InteriorPalette.DarkSteel);
        c.Rect(5, 26, 13, 3, paper.Shadowed(0.15f));
        c.Rect(2, 33, 4, 1, InteriorPalette.Rubber.Deep);
        c.Rect(26, 33, 4, 1, InteriorPalette.Rubber.Deep);
        c.Dust(0, 0, 32, 34, r, 0.3f);
    }

    public static void ToiletStalls(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat panel = PickMat(r, 0x5a7a88, 0x7a6a58, 0x6a8a70, 0x86868a);
        c.Part(0, 2, 48, 3, InteriorPalette.Steel);
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 16);
            bool open = i == 1;
            if (open)
            {
                c.Rect(x + 1, 5, 14, 40, InteriorPalette.Hex(0x1c1a22));
                c.Part(x + 4, 20, 8, 10, InteriorPalette.Enamel);
                c.Part(x + 2, 31, 12, 8, InteriorPalette.Enamel);
                c.Rect(x + 5, 33, 6, 4, InteriorPalette.Hex(0x3a3a46));
                c.Part(x, 5, 3, 40, panel);
                c.Part(x + 13, 5, 3, 40, panel);
            }
            else
            {
                c.Part(x, 5, 15, 41, panel);
                c.Rect(x + 2, 8, 11, 1, panel.Light);
                c.Rect(x + 11, 24, 2, 3, InteriorPalette.Steel.Light);
                c.Rect(x + 2, 15, 3, 3, i == 0 ? InteriorPalette.Hex(0xb8483a) : InteriorPalette.Hex(0x3a8a4a));
            }

            c.Rect(x + 1, 46, 2, 9, InteriorPalette.Steel.Dark);
            c.Rect(x + 12, 46, 2, 9, InteriorPalette.Steel.Dark);
        }

        c.Rect(0, 55, 48, 1, InteriorPalette.Steel.Deep);
        c.Grime(0, 5, 48, 41, r, 0.08f);
        c.Dust(0, 0, 48, 56, r, 0.2f);
    }

    public static void BakeryOven(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brick = InteriorMat.Hex(0x8a4c3e);
        c.Part(36, 0, 10, 10, InteriorPalette.DarkSteel);
        c.Part(0, 8, 52, 50, brick);
        for (int y = 12; y < 54; y += 5)
        {
            c.Rect(2, y, 48, 1, brick.Deep);
            for (int x = 2 + (y / 5 % 2 * 4); x < 50; x += 8)
            {
                c.Rect(x, y, 1, 5, brick.Deep);
            }
        }

        c.Part(4, 12, 44, 14, InteriorPalette.DarkSteel);
        for (int i = 0; i < 5; i++)
        {
            int x = 7 + (i * 8);
            c.Ellipse(x, 17, 7, 6, InteriorMat.Hex(0xb8884a).Mid);
            c.Ellipse(x + 1, 17, 4, 2, InteriorMat.Hex(0xd8aa68).Mid);
        }

        for (int i = 0; i < 2; i++)
        {
            int x = 5 + (i * 23);
            c.Part(x, 29, 19, 24, InteriorPalette.Steel);
            c.Rect(x + 3, 32, 13, 11, InteriorPalette.Hex(0x1c1a22));
            c.Rect(x + 4, 32, 5, 1, InteriorPalette.Glass.Hi);
            c.Rect(x + 4, 46, 11, 2, InteriorPalette.Brass.Mid);
        }

        c.Rect(2, 56, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(45, 56, 5, 2, InteriorPalette.DarkSteel.Deep);
        c.Dots(2, 30, 48, 26, InteriorPalette.Hex(0x1c1a22), 10, r);
        c.Dust(0, 0, 52, 60, r, 0.25f);
    }

    public static void ButcherBlock(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0xa2804f);
        c.Part(4, 20, 5, 10, InteriorPalette.WoodMat(r));
        c.Part(27, 20, 5, 10, InteriorPalette.WoodMat(r));
        c.Part(2, 8, 32, 13, wood);
        for (int x = 6; x < 32; x += 5)
        {
            c.Rect(x, 10, 1, 9, wood.Dark);
        }

        c.Rect(8, 11, 12, 3, InteriorPalette.Blood.WithAlpha(0.8f));
        c.Rect(10, 14, 3, 3, InteriorPalette.Blood.WithAlpha(0.7f));
        c.Part(22, 5, 8, 5, InteriorPalette.Steel);
        c.Part(29, 6, 5, 3, InteriorPalette.WoodMat(r));
        c.Rect(21, 10, 1, 4, InteriorPalette.Blood);
        c.Dust(0, 0, 36, 30, r, 0.3f);
    }

    public static void DeliCase(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 16, 60, 22, InteriorPalette.Enamel);
        c.Rect(3, 28, 54, 1, InteriorPalette.Enamel.Dark);
        c.Part(1, 3, 58, 15, InteriorPalette.Glass);
        c.Rect(3, 5, 54, 1, InteriorPalette.Glass.Hi);
        Color[] foods = [InteriorPalette.Hex(0xb06a5a), InteriorPalette.Hex(0xd8c070), InteriorPalette.Hex(0x9a4a44), InteriorPalette.Hex(0xe0d4b0), InteriorPalette.Hex(0x7a8a54)];
        for (int i = 0; i < 6; i++)
        {
            int x = 4 + (i * 9);
            c.Rect(x, 11, 8, 5, foods[r.RandiRange(0, foods.Length - 1)]);
            c.Rect(x, 11, 8, 1, InteriorPalette.Steel.Light);
            c.Rect(x + 1, 14, 6, 1, foods[i % foods.Length].Shadowed(0.3f));
        }

        for (int i = 0; i < 6; i++)
        {
            c.Rect(5 + (i * 9), 7, 5, 2, paper);
        }

        c.Rect(2, 35, 6, 3, InteriorPalette.DarkSteel.Deep);
        c.Rect(52, 35, 6, 3, InteriorPalette.DarkSteel.Deep);
        c.Dust(0, 0, 60, 38, r, 0.25f);
    }

    public static void KidsTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat top = PickMat(r, 0xd8b030, 0x4a8ac0, 0xc85a4a, 0x5aa070);
        c.Part(4, 14, 4, 12, InteriorPalette.WoodMat(r));
        c.Part(32, 14, 4, 12, InteriorPalette.WoodMat(r));
        c.Part(2, 8, 36, 7, top);
        c.Rect(8, 6, 8, 3, paper);
        c.Rect(9, 7, 5, 1, InteriorPalette.Hex(0xc85a4a));
        for (int i = 0; i < 4; i++)
        {
            c.Set(22 + (i * 3), 7, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Set(22 + (i * 3), 8, InteriorPalette.Pick(r, InteriorPalette.LabelColors));
        }

        c.Part(15, 18, 10, 3, InteriorMat.From(top.Dark.Mixed(top.Mid, 0.5f)));
        c.Rect(17, 21, 2, 5, InteriorPalette.WoodMat(r).Mid);
        c.Rect(22, 21, 2, 5, InteriorPalette.WoodMat(r).Mid);
        c.Dust(0, 0, 40, 26, r, 0.3f);
    }

    public static void RockingHorse(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat coat = PickMat(r, 0x8a6240, 0xc4b8a0, 0x5a4a4c);
        InteriorMat wood = InteriorMat.Hex(0x6d5a40);
        c.Line(2, 21, 6, 26, wood.Dark, 2);
        c.Line(6, 26, 20, 26, wood.Dark, 2);
        c.Line(20, 26, 24, 21, wood.Dark, 2);
        c.Rect(7, 17, 2, 8, wood.Mid);
        c.Rect(18, 17, 2, 8, wood.Mid);
        c.Part(6, 9, 16, 9, coat);
        c.Polygon([new Vector2I(5, 10), new Vector2I(6, 3), new Vector2I(10, 2), new Vector2I(10, 7), new Vector2I(8, 11)], coat.Mid);
        c.Part(2, 3, 5, 4, coat);
        c.Set(4, 4, InteriorPalette.Outline);
        c.Rect(22, 8, 3, 8, InteriorPalette.Hex(0x4a3428));
        c.Rect(8, 6, 2, 4, InteriorPalette.Hex(0x4a3428));
        c.Rect(11, 8, 6, 2, InteriorPalette.Hex(0xb8483a));
        c.Dust(0, 0, 26, 28, r, 0.3f);
    }

    public static void ToyKitchen(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat shell = PickMat(r, 0x8ac0b0, 0xe0a0b0, 0xe0c870);
        c.Part(0, 6, 36, 33, shell);
        c.Part(2, 2, 32, 6, InteriorMat.From(shell.Light));
        c.Ellipse(4, 3, 6, 4, InteriorPalette.DarkSteel.Mid);
        c.Ellipse(13, 3, 6, 4, InteriorPalette.DarkSteel.Mid);
        c.Part(21, 3, 11, 5, InteriorPalette.Steel);
        c.Part(4, 20, 14, 15, InteriorPalette.Enamel);
        c.Rect(7, 23, 8, 6, InteriorPalette.Glass.Mid);
        c.Rect(7, 23, 8, 1, InteriorPalette.Glass.Hi);
        c.Part(21, 14, 11, 21, InteriorMat.From(shell.Dark));
        c.Knob(24, 18, InteriorPalette.Hex(0xc85a4a));
        c.Knob(24, 26, InteriorPalette.Hex(0xd8c070));
        c.Dust(0, 0, 36, 39, r, 0.25f);
    }

    public static void CellToilet(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(5, 1, 12, 8, InteriorPalette.Steel);
        c.Rect(8, 3, 6, 2, InteriorPalette.DarkSteel.Dark);
        c.Rect(10, 8, 2, 3, InteriorPalette.Steel.Dark);
        c.Round(3, 11, 16, 9, InteriorPalette.Steel);
        c.Rect(7, 13, 8, 4, InteriorPalette.DarkSteel.Deep);
        c.Part(7, 20, 8, 6, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 22, 26, r, 0.3f);
    }

    public static void Lectern(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Polygon([new Vector2I(1, 8), new Vector2I(21, 8), new Vector2I(19, 4), new Vector2I(3, 1)], wood.Mid);
        c.Line(3, 1, 19, 4, wood.Light, 1);
        c.Part(1, 8, 20, 4, wood);
        c.Part(5, 12, 12, 19, wood);
        c.Rect(7, 14, 8, 1, wood.Dark);
        c.Part(2, 31, 18, 5, wood);
        c.Rect(5, 3, 9, 4, paper);
        c.Rect(6, 4, 7, 1, paper.Shadowed(0.4f));
        c.Rect(15, 0, 1, 4, InteriorPalette.DarkSteel.Mid);
        c.Dust(0, 0, 22, 36, r, 0.3f);
    }

    public static void VitalMonitor(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 1, 18, 14, InteriorPalette.DarkSteel);
        c.Rect(4, 3, 14, 10, InteriorPalette.Hex(0x1a2226));
        c.Rect(5, 4, 5, 1, InteriorPalette.Hex(0x3a5a58));
        c.Line(5, 9, 8, 9, InteriorPalette.Hex(0x3a6a5a), 1);
        c.Line(8, 9, 9, 6, InteriorPalette.Hex(0x3a6a5a), 1);
        c.Line(9, 6, 10, 10, InteriorPalette.Hex(0x3a6a5a), 1);
        c.Line(10, 10, 16, 10, InteriorPalette.Hex(0x3a6a5a), 1);
        c.Rect(10, 15, 2, 24, InteriorPalette.Steel.Mid);
        c.Rect(10, 15, 1, 24, InteriorPalette.Steel.Light);
        c.Line(3, 39, 10, 36, InteriorPalette.Steel.Dark, 2);
        c.Line(19, 39, 12, 36, InteriorPalette.Steel.Dark, 2);
        c.Rect(2, 39, 4, 5, InteriorPalette.Rubber.Deep);
        c.Rect(16, 39, 4, 5, InteriorPalette.Rubber.Deep);
        c.Rect(8, 40, 6, 4, InteriorPalette.Rubber.Deep);
        c.Line(4, 15, 2, 28, InteriorPalette.Hex(0xb8483a), 1);
        c.Line(18, 15, 20, 26, InteriorPalette.Hex(0x4a78b0), 1);
        c.Dust(0, 0, 22, 44, r, 0.3f);
    }

    public static void BedsideCurtain(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = PickMat(r, 0x7a9aa8, 0x8aa890, 0xa0a8b8, 0x9aa09a);
        c.Rect(0, 2, 48, 2, InteriorPalette.Steel.Mid);
        c.Rect(0, 2, 2, 60, InteriorPalette.Steel.Dark);
        c.Rect(46, 2, 2, 60, InteriorPalette.Steel.Dark);
        c.Rect(0, 60, 4, 4, InteriorPalette.Rubber.Deep);
        c.Rect(44, 60, 4, 4, InteriorPalette.Rubber.Deep);
        c.Rect(2, 4, 44, 9, cloth.Dark);
        for (int x = 2; x < 46; x += 2)
        {
            c.Rect(x, 4, 1, 9, cloth.Deep);
        }

        c.Rect(2, 13, 44, 33, cloth.Mid);
        for (int x = 4; x < 46; x += 6)
        {
            c.Rect(x, 13, 1, 33, cloth.Light);
            c.Rect(x + 3, 13, 1, 33, cloth.Dark);
        }

        c.Rect(2, 45, 44, 2, cloth.Dark);
        c.Rect(18, 4, 10, 42, cloth.Dark.Shadowed(0.2f));
        c.Rect(18, 4, 1, 42, cloth.Deep);
        c.Rect(27, 4, 1, 42, cloth.Deep);
        c.Dots(2, 14, 44, 30, InteriorPalette.Stain.WithAlpha(0.5f), 7, r);
        c.Dust(0, 0, 48, 64, r, 0.2f);
    }

    public static void PharmacyCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat base1 = InteriorMat.Hex(0xc4c6c0);
        c.Part(0, 18, 70, 22, base1);
        c.Rect(2, 22, 66, 1, base1.Dark);
        for (int x = 8; x < 66; x += 14)
        {
            c.Rect(x, 24, 1, 13, base1.Dark);
        }

        c.Part(0, 15, 70, 5, InteriorPalette.WoodMat(r));
        c.Part(4, 1, 62, 15, InteriorPalette.Glass);
        c.Rect(6, 3, 58, 1, InteriorPalette.Glass.Hi);
        c.Rect(26, 10, 18, 6, InteriorPalette.DarkSteel.Deep);
        c.Rect(8, 6, 10, 1, InteriorPalette.Glass.Light);
        c.Rect(54, 5, 4, 4, InteriorPalette.Hex(0x3a8a4a));
        c.Rect(55, 4, 2, 6, InteriorPalette.Hex(0x3a8a4a));
        c.Knob(47, 12, InteriorPalette.Brass.Mid);
        for (int i = 0; i < 3; i++)
        {
            c.Bottle(10 + (i * 4), 8, 7, InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc07a38), InteriorPalette.Hex(0xe0d8c0), InteriorPalette.Hex(0x4a78b0)]));
        }

        c.Dust(0, 0, 70, 40, r, 0.25f);
    }

    public static void CleaningCart(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat yellow = InteriorMat.Hex(0xd0aa30);
        c.Rect(26, 0, 2, 20, InteriorPalette.WoodMat(r).Mid);
        c.Rect(23, 0, 6, 2, InteriorPalette.Rubber.Light);
        c.Part(2, 3, 21, 11, InteriorMat.From(InteriorPalette.Steel.Dark));
        c.Rect(4, 5, 17, 6, InteriorPalette.Hex(0x4a4a52));
        c.Rect(7, 2, 4, 2, InteriorPalette.Hex(0xe0e0d8));
        c.Part(2, 14, 26, 12, yellow);
        c.Rect(4, 17, 22, 1, yellow.Deep);
        c.Part(3, 19, 7, 5, InteriorMat.Hex(0x4a78b0));
        c.Part(12, 19, 6, 5, InteriorMat.Hex(0xe0e0d8));
        c.Rect(13, 14, 2, 4, InteriorPalette.Hex(0x3a8a4a));
        c.Rect(2, 26, 2, 5, InteriorPalette.Steel.Dark);
        c.Rect(25, 26, 2, 5, InteriorPalette.Steel.Dark);
        Wheels(c, 1, 31, 28);
        c.Dust(0, 0, 30, 36, r, 0.3f);
    }

    public static void PottedPalm(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pot = PickMat(r, 0x9a5a3c, 0x6a6a72, 0xb89868);
        c.Part(6, 40, 16, 12, pot);
        c.Rect(5, 40, 18, 2, pot.Light);
        c.Rect(8, 40, 12, 1, InteriorPalette.Hex(0x3a2a20));
        c.Rect(13, 24, 3, 17, InteriorPalette.Hex(0x6a5038));
        c.Rect(13, 24, 1, 17, InteriorPalette.Hex(0x8a6a48));
        InteriorMat leaf = InteriorMat.Hex(0x4a7a3c);
        (int X, int Y)[] tips = [(1, 24), (4, 14), (9, 6), (15, 3), (21, 8), (26, 18), (26, 26), (6, 30)];
        foreach ((int x, int y) in tips)
        {
            c.Line(14, 24, x, y, leaf.Mid, 2);
            c.Line(14, 24, (x + 14) / 2, ((y + 24) / 2) - 1, leaf.Light, 1);
            c.Line(x, y, x, y + 4, leaf.Dark, 1);
        }

        c.Dust(0, 0, 28, 52, r, 0.2f);
    }

    public static void SewingTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 10, 36, 5, wood);
        c.Part(4, 15, 4, 15, wood);
        c.Part(32, 15, 4, 15, wood);
        c.Rect(6, 26, 28, 2, wood.Dark);
        c.Part(8, 2, 20, 9, InteriorPalette.Plastic);
        c.Rect(10, 4, 8, 1, InteriorPalette.Steel.Light);
        c.Rect(24, 0, 2, 4, InteriorPalette.Steel.Mid);
        c.Part(12, 5, 4, 4, InteriorMat.Hex(0xb8483a));
        c.Rect(6, 11, 14, 1, InteriorPalette.Steel.Light);
        InteriorMat cloth = InteriorPalette.FabricMat(r);
        c.Rect(26, 10, 10, 9, cloth.Mid);
        c.Rect(26, 10, 10, 1, cloth.Light);
        c.Rect(33, 14, 3, 5, cloth.Dark);
        c.Dust(0, 0, 40, 30, r, 0.3f);
    }

    public static void WineRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 36, 50, wood);
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int x = 3 + (col * 8);
                int y = 3 + (row * 9);
                c.Rect(x, y, 7, 8, wood.Deep);
                if (r.Randf() < 0.7f)
                {
                    Color glass = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x2e4a34), InteriorPalette.Hex(0x4a2a30), InteriorPalette.Hex(0x5a6a38)]);
                    c.Ellipse(x + 1, y + 1, 5, 6, glass);
                    c.Set(x + 2, y + 2, glass.Highlighted(0.5f));
                    c.Set(x + 3, y + 3, InteriorPalette.Hex(0xc8b890));
                }
            }
        }

        c.Dust(0, 0, 36, 50, r, 0.25f);
    }

    public static void WeightBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat vinyl = InteriorMat.Hex(r.Randf() < 0.5f ? 0x2e2a30 : 0x6a2a2a);
        c.Rect(10, 6, 2, 14, InteriorPalette.DarkSteel.Mid);
        c.Rect(32, 6, 2, 14, InteriorPalette.DarkSteel.Mid);
        c.Part(0, 3, 4, 14, InteriorPalette.Rubber);
        c.Part(40, 3, 4, 14, InteriorPalette.Rubber);
        c.Part(2, 8, 40, 2, InteriorPalette.Steel);
        c.Part(8, 14, 30, 6, vinyl);
        c.Rect(10, 15, 24, 1, vinyl.Light);
        c.Rect(10, 20, 3, 4, InteriorPalette.DarkSteel.Mid);
        c.Rect(32, 20, 3, 4, InteriorPalette.DarkSteel.Mid);
        c.Rect(7, 22, 6, 2, InteriorPalette.DarkSteel.Deep);
        c.Rect(31, 22, 6, 2, InteriorPalette.DarkSteel.Deep);
        c.Dust(0, 0, 44, 24, r, 0.3f);
    }

    public static void FoldingScreen(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat cloth = PickMat(r, 0xc8b890, 0x9aa8b0, 0xb89a8a, 0x8aa080);
        for (int i = 0; i < 3; i++)
        {
            int x = i * 14;
            int y = i == 1 ? 3 : 0;
            c.Part(x, y, 16, 44 - y, wood);
            c.Rect(x + 2, y + 2, 12, 37 - y, i == 1 ? cloth.Dark : cloth.Mid);
            c.Rect(x + 2, y + 2, 12, 1, cloth.Light);
            c.Line(x + 4, y + 10, x + 8, y + 7, cloth.Deep, 1);
            c.Line(x + 8, y + 7, x + 12, y + 10, cloth.Deep, 1);
            c.Line(x + 8, y + 7, x + 8, y + 24, cloth.Deep, 1);
            c.Rect(x + 4, y + 18, 8, 1, cloth.Dark);
        }

        c.Dust(0, 0, 44, 44, r, 0.3f);
    }

    public static void LabHood(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 0, 52, 6, InteriorPalette.DarkSteel);
        c.Rect(8, 2, 14, 1, InteriorPalette.Steel.Mid);
        c.Part(0, 6, 56, 30, InteriorPalette.Steel);
        c.Rect(4, 9, 48, 24, InteriorPalette.Hex(0x1e242a));
        c.Rect(4, 9, 48, 5, InteriorPalette.Glass.Mid.WithAlpha(0.75f));
        c.Rect(6, 10, 10, 1, InteriorPalette.Glass.Hi);
        c.Rect(4, 22, 48, 1, InteriorPalette.Steel.Dark);
        for (int i = 0; i < 6; i++)
        {
            c.Bottle(7 + (i * 7), 14, 8 + (i % 3), InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc07a38), InteriorPalette.Hex(0x4a78b0), InteriorPalette.Hex(0xe0d8c0), InteriorPalette.Hex(0x5a9a5a)]), true);
        }

        c.Part(0, 36, 56, 20, InteriorMat.Hex(0x8a8a82));
        c.Rect(4, 39, 22, 14, InteriorPalette.DarkSteel.Dark);
        c.Rect(30, 39, 22, 14, InteriorPalette.DarkSteel.Dark);
        c.Knob(22, 46, InteriorPalette.Steel.Light);
        c.Knob(32, 46, InteriorPalette.Steel.Light);
        c.Dust(0, 0, 56, 58, r, 0.25f);
    }

    public static void CoatRail(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 2, 50, 7, wood);
        c.Rect(1, 9, 2, 35, InteriorPalette.DarkSteel.Mid);
        c.Rect(47, 9, 2, 35, InteriorPalette.DarkSteel.Mid);
        for (int i = 0; i < 6; i++)
        {
            c.Rect(4 + (i * 8), 9, 2, 3, InteriorPalette.Brass.Mid);
        }

        for (int i = 0; i < 5; i++)
        {
            if (r.Randf() < 0.2f)
            {
                continue;
            }

            int x = 2 + (i * 9);
            InteriorMat coat = InteriorPalette.FabricMat(r);
            int length = r.RandiRange(26, 36);
            c.Polygon([new Vector2I(x + 3, 12), new Vector2I(x + 9, 12), new Vector2I(x + 10, 12 + length), new Vector2I(x + 1, 12 + length)], coat.Mid);
            c.Rect(x + 1, 12, 2, length, coat.Dark);
            c.Rect(x + 8, 12, 2, length, coat.Light);
            c.Rect(x + 5, 12, 1, length - 3, coat.Deep);
            c.Rect(x + 3, 12 + (length / 2), 3, 2, coat.Dark);
        }

        c.Part(0, 44, 50, 4, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 50, 48, r, 0.3f);
    }

    public static void IceMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 36, InteriorPalette.Enamel);
        c.Part(3, 3, 24, 17, InteriorPalette.DarkSteel);
        c.Rect(5, 5, 20, 11, InteriorPalette.Hex(0x1e242a));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(6 + (i * 3), 11 + (i % 2), 3, 3, InteriorPalette.Hex(0xb8d4e0));
        }

        c.Rect(5, 5, 20, 1, InteriorPalette.Glass.Hi);
        c.Rect(4, 23, 22, 2, InteriorPalette.DarkSteel.Dark);
        c.Rect(8, 27, 3, 3, InteriorPalette.Hex(0x4a78b0));
        c.Rect(14, 27, 3, 3, InteriorPalette.Hex(0xb8483a));
        c.Part(3, 36, 24, 8, InteriorPalette.Steel);
        c.Rect(6, 38, 18, 4, InteriorPalette.DarkSteel.Deep);
        c.Rect(4, 41, 3, 3, InteriorPalette.Hex(0xb8d4e0));
        c.Dust(0, 0, 30, 44, r, 0.25f);
    }
}
