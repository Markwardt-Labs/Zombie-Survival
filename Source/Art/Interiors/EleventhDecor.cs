namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the room pieces of round eleven: the small things that make halls, wards, garages, barracks, funeral parlours and shops of the least varied building types look lived in.</summary>
internal static class EleventhDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["boot_tray"] = BootTray,
        ["hall_tree"] = HallTree,
        ["drip_pole"] = DripPole,
        ["curtain_screen"] = CurtainScreen,
        ["tool_tray"] = ToolTray,
        ["folded_cots"] = FoldedCots,
        ["bunker_sandbags"] = BunkerSandbags,
        ["plan_table"] = PlanTable,
        ["stanchion_rope"] = StanchionRope,
        ["bier"] = Bier,
        ["memorial_table"] = MemorialTable,
        ["dryer_chair"] = DryerChair,
        ["seedling_bench"] = SeedlingBench,
        ["milliner_stand"] = MillinerStand,
        ["strip_door"] = StripDoor,
        ["fitting_step"] = FittingStep,
        ["gauge_panel"] = GaugePanel,
        ["dock_coil"] = DockCoil,
        ["light_table"] = LightTable,
        ["ledger_stand"] = LedgerStand,
        ["mattress_barricade"] = MattressBarricade,
        ["taped_window"] = TapedWindow,
        ["abandoned_camp"] = AbandonedCamp,
        ["sheeted_body"] = SheetedBody,
        ["wear_path"] = WearPath,
        ["wall_handprints"] = WallHandprints,
    };

    /// <summary>The flat decals of this class, painted without the hard outline of furniture.</summary>
    public static readonly HashSet<string> Soft = ["abandoned_camp", "sheeted_body", "wear_path"];

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static Color Pick(RandomNumberGenerator r, params int[] colors)
        => Hex(colors[(int)(r.Randi() % (uint)colors.Length)]);

    public static void BootTray(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 4, 28, 6, InteriorPalette.Rubber);
        c.Rect(2, 5, 24, 1, InteriorPalette.Rubber.Hi);
        for (int i = 0; i < 3; i++)
        {
            int x = 3 + (i * 8);
            InteriorMat leather = InteriorMat.From(Pick(r, 0x5a3a24, 0x2a2a30, 0x6a5a3a, 0x7a2a22));
            c.Part(x, 0, 4, 6, leather);
            c.Part(x + 3, 3, 5, 3, leather);
        }

        c.Dust(0, 0, 28, 10, r, 0.25f);
    }

    public static void HallTree(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(9, 4, 4, 50, wood);
        c.Part(3, 48, 16, 5, wood);
        c.Part(5, 2, 12, 3, wood);
        c.Rect(2, 12, 7, 2, wood.Mid);
        c.Rect(13, 12, 7, 2, wood.Mid);
        c.Polygon([new(3, 14), new(8, 14), new(8, 34), new(4, 34)], Pick(r, 0x4a5a3a, 0x6a3a2a, 0x3a3a4a));
        c.Rect(14, 14, 6, 14, Pick(r, 0x8a7a5a, 0x5a4a6a));
        c.Rect(4, 0, 6, 3, Pick(r, 0x3a3a3a, 0x5a3a24));
        c.Dust(0, 0, 22, 54, r, 0.2f);
    }

    public static void DripPole(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Rect(6, 6, 2, 36, steel.Mid);
        c.Rect(6, 6, 1, 36, steel.Light);
        c.Rect(1, 5, 12, 2, steel.Dark);
        c.Rect(1, 6, 1, 3, steel.Dark);
        c.Rect(12, 6, 1, 3, steel.Dark);
        c.Line(7, 42, 1, 45, InteriorPalette.DarkSteel.Mid, 1);
        c.Line(7, 42, 13, 45, InteriorPalette.DarkSteel.Mid, 1);
        c.Rect(1, 44, 12, 2, InteriorPalette.DarkSteel.Mid);
        c.Part(0, 9, 5, 9, InteriorMat.Hex(0xd8e4e8));
        c.Rect(1, 13, 3, 4, Hex(0xb8d4e0));
        c.Rect(10, 9, 4, 8, InteriorMat.Hex(0xd8e4e8).Mid);
        c.Line(2, 18, 5, 30, Hex(0xe0e4e4), 1);
        c.Set(5, 30, Hex(0xd88a8a));
    }

    public static void CurtainScreen(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        Color cloth = Pick(r, 0x9ab8c4, 0xa4c0a8, 0xc4b8d0);
        c.Rect(1, 0, 42, 2, steel.Mid);
        c.Rect(1, 0, 42, 1, steel.Light);
        c.Rect(2, 2, 2, 38, steel.Dark);
        c.Rect(40, 2, 2, 38, steel.Dark);
        for (int x = 4; x < 40; x += 3)
        {
            c.Rect(x, 2, 2, 36, x % 6 == 4 ? cloth.Darkened(0.08f) : cloth);
        }

        c.Rect(4, 36, 36, 2, cloth.Darkened(0.18f));
        for (int x = 2; x < 42; x += 8)
        {
            c.Rect(x, 40, 2, 3, InteriorPalette.Rubber.Mid);
        }

        c.Rect(2, 43, 40, 1, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 44, 44, r, 0.15f);
    }

    public static void ToolTray(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat red = InteriorMat.Hex(0x9a2a22);
        c.Part(1, 6, 26, 16, red);
        c.Rect(3, 12, 22, 1, red.Deep);
        c.Rect(3, 17, 22, 1, red.Deep);
        c.Rect(11, 9, 6, 2, InteriorPalette.Steel.Hi);
        c.Rect(4, 2, 20, 4, InteriorPalette.DarkSteel.Mid);
        c.Rect(5, 0, 3, 3, InteriorPalette.Steel.Light);
        c.Rect(12, 1, 7, 2, InteriorPalette.Steel.Mid);
        c.Rect(21, 0, 2, 3, Hex(0xc8a030));
        c.Part(2, 22, 4, 4, InteriorPalette.Rubber);
        c.Part(22, 22, 4, 4, InteriorPalette.Rubber);
        c.Rect(1, 27, 26, 1, InteriorPalette.DarkSteel.Dark);
        c.Grime(0, 0, 28, 28, r, 0.12f, 0.12f);
    }

    public static void FoldedCots(PixelCanvas c, RandomNumberGenerator r)
    {
        Color canvas = Pick(r, 0x6a7040, 0x58623c, 0x7a7448);
        for (int i = 0; i < 3; i++)
        {
            int y = 14 - (i * 5);
            c.Part(1 + i, y, 30, 5, InteriorMat.From(canvas.Darkened(i * 0.04f)));
            c.Rect(3 + i, y + 1, 26, 1, canvas.Lightened(0.15f));
        }

        c.Rect(2, 19, 2, 5, InteriorPalette.DarkSteel.Mid);
        c.Rect(30, 19, 2, 5, InteriorPalette.DarkSteel.Mid);
        c.Line(4, 19, 28, 23, InteriorPalette.DarkSteel.Dark, 1);
        c.Part(4, 0, 12, 4, InteriorMat.From(Pick(r, 0x7a3a2a, 0x3a4a6a)));
        c.Dust(0, 0, 34, 24, r, 0.2f);
    }

    public static void BunkerSandbags(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat bag = InteriorMat.Hex(0xa08c64);
        for (int row = 0; row < 3; row++)
        {
            int offset = row % 2 == 0 ? 0 : 5;
            for (int x = offset - 10; x < 40; x += 10)
            {
                int left = Math.Max(0, x);
                int width = Math.Min(40, x + 10) - left;
                if (width > 3)
                {
                    c.Round(left, 13 - (row * 6), width, 7, InteriorMat.From(Pick(r, 0xa08c64, 0x948058, 0xb09c70)));
                }
            }
        }

        c.Rect(2, 18, 36, 1, bag.Deep);
        c.Dust(0, 0, 40, 20, r, 0.3f);
    }

    public static void PlanTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 6, 46, 6, wood);
        c.Rect(2, 12, 3, 16, wood.Dark);
        c.Rect(41, 12, 3, 16, wood.Dark);
        c.Rect(2, 26, 42, 1, wood.Deep);
        c.Polygon([new(5, 7), new(41, 7), new(43, 3), new(7, 3)], Hex(0xd8d2b0));
        c.Rect(8, 4, 8, 1, Hex(0x4a6aa0));
        c.Rect(20, 5, 12, 1, Hex(0x8a3a2a));
        c.Line(12, 4, 36, 6, Hex(0x3a3a3a), 1);
        c.Rect(34, 3, 3, 2, Hex(0xb02a22));
        c.Rect(10, 2, 1, 3, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 46, 28, r, 0.2f);
    }

    public static void StanchionRope(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int x = 2; x < 38; x += 33)
        {
            c.Rect(x + 1, 6, 2, 16, InteriorPalette.Brass.Mid);
            c.Rect(x + 1, 6, 1, 16, InteriorPalette.Brass.Light);
            c.Rect(x - 1, 21, 6, 2, InteriorPalette.Brass.Dark);
            c.Rect(x, 4, 4, 3, InteriorPalette.Brass.Hi);
        }

        Color rope = Pick(r, 0x8a1a22, 0x1a2a6a);
        c.Line(4, 9, 20, 15, rope, 2);
        c.Line(20, 15, 36, 9, rope, 2);
        c.Rect(1, 22, 38, 1, InteriorPalette.DarkSteel.Dark);
    }

    public static void Bier(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorPalette.Steel;
        c.Part(0, 8, 54, 8, steel);
        c.Rect(2, 16, 2, 8, steel.Dark);
        c.Rect(50, 16, 2, 8, steel.Dark);
        c.Part(3, 22, 6, 2, InteriorPalette.Rubber);
        c.Part(45, 22, 6, 2, InteriorPalette.Rubber);
        c.Rect(6, 3, 44, 5, Hex(0xe8e4d8));
        c.Rect(6, 3, 44, 1, Hex(0xf6f4ee));
        c.Rect(6, 7, 44, 1, Hex(0xb8b4a8));
        c.Rect(7, 1, 6, 3, Hex(0xe8e4d8));
        c.Rect(30, 4, 1, 3, Hex(0xc8c4b6));
        c.Rect(24, 11, 6, 1, steel.Hi);
        c.Dust(0, 0, 54, 24, r, 0.15f);
    }

    public static void MemorialTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 38, 6, wood);
        c.Rect(2, 20, 3, 12, wood.Dark);
        c.Rect(33, 20, 3, 12, wood.Dark);
        c.Rect(1, 20, 36, 5, Hex(0xe8e4dc));
        c.Rect(1, 24, 36, 1, Hex(0xb8b0a4));
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 8);
            c.Part(x, 6 - (i % 2 * 2), 6, 8 + (i % 2 * 2), InteriorMat.From(Pick(r, 0x3a2a24, 0x6a5a3a, 0x2a3a4a)));
            c.Rect(x + 1, 8 - (i % 2 * 2), 4, 4, Pick(r, 0xc8b898, 0xb8c0c8, 0xd0c0a0));
        }

        c.Rect(15, 1, 3, 6, Hex(0xf0ead0));
        c.Rect(16, 0, 1, 2, Hex(0x2a2430));
        c.Rect(27, 3, 3, 4, Hex(0xf0ead0));
        c.Rect(28, 2, 1, 2, Hex(0x2a2430));
        c.Dust(0, 0, 38, 34, r, 0.15f);
    }

    public static void DryerChair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat leather = InteriorMat.From(Pick(r, 0x8a2a30, 0x2a4a6a, 0x3a3a3e));
        c.Part(4, 22, 20, 8, leather);
        c.Part(4, 10, 6, 14, leather);
        c.Rect(6, 30, 3, 8, InteriorPalette.Steel.Mid);
        c.Rect(18, 30, 3, 8, InteriorPalette.Steel.Mid);
        c.Part(3, 38, 22, 5, InteriorPalette.DarkSteel);
        c.Rect(24, 28, 3, 10, InteriorPalette.Steel.Dark);
        c.Round(14, 0, 14, 12, InteriorPalette.Steel);
        c.Rect(16, 3, 10, 2, InteriorPalette.Steel.Hi);
        c.Rect(20, 11, 2, 12, InteriorPalette.Steel.Dark);
        c.Dust(0, 0, 28, 44, r, 0.15f);
    }

    public static void SeedlingBench(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 12, 48, 5, wood);
        c.Rect(2, 17, 3, 12, wood.Dark);
        c.Rect(43, 17, 3, 12, wood.Dark);
        c.Rect(4, 22, 40, 2, wood.Mid);
        for (int i = 0; i < 6; i++)
        {
            int x = 3 + (i * 7);
            c.Part(x, 6, 6, 6, InteriorMat.Hex(0xb06a40));
            c.Rect(x + 2, 1 - (i % 2), 2, 6 + (i % 2), InteriorPalette.Leaf.Mid);
            c.Rect(x + 1, 3, 4, 2, InteriorPalette.Leaf.Light);
        }

        c.Rect(40, 8, 6, 4, Hex(0x6a4a30));
        c.Dust(0, 0, 48, 30, r, 0.2f);
    }

    public static void MillinerStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Rect(7, 14, 2, 26, wood.Mid);
        c.Rect(7, 14, 1, 26, wood.Light);
        c.Part(2, 40, 12, 3, wood);
        c.Round(3, 6, 10, 8, InteriorMat.From(Pick(r, 0xc8b898, 0xd8a8a0, 0xa0b0c0)));
        c.Rect(1, 12, 14, 2, Pick(r, 0x3a3a4a, 0x7a3a3a, 0x5a6a3a));
        c.Rect(5, 2, 6, 5, Pick(r, 0x3a3a4a, 0x7a3a3a, 0x5a6a3a));
        c.Rect(10, 1, 2, 4, Hex(0xd8c850));
        c.Dust(0, 0, 16, 44, r, 0.15f);
    }

    public static void StripDoor(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(0, 0, 36, 3, InteriorPalette.Steel.Mid);
        c.Rect(0, 0, 36, 1, InteriorPalette.Steel.Light);
        c.Rect(0, 3, 2, 42, InteriorPalette.DarkSteel.Mid);
        c.Rect(34, 3, 2, 42, InteriorPalette.DarkSteel.Mid);
        Color strip = Hex(0xcfdcd8);
        for (int x = 3; x < 34; x += 4)
        {
            int length = 38 + (int)(r.Randi() % 4);
            c.Rect(x, 3, 3, length, x % 8 == 3 ? strip : strip.Darkened(0.1f));
            c.Rect(x, 3, 1, length, strip.Lightened(0.15f));
        }

        c.Rect(7, 12, 5, 6, Hex(0x8a2a22).WithAlpha(0.8f));
        c.Rect(21, 24, 6, 5, Hex(0x8a2a22).WithAlpha(0.7f));
        c.Grime(2, 3, 32, 42, r, 0.15f, 0.2f);
    }

    public static void FittingStep(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 1, 36, 8, wood);
        c.Rect(2, 3, 32, 1, wood.Light);
        c.Rect(4, 9, 3, 1, wood.Deep);
        c.Rect(29, 9, 3, 1, wood.Deep);
        c.Rect(12, 2, 12, 1, Hex(0xc8c0a0));
        c.Rect(9, 4, 1, 4, Hex(0xd8c850));
        c.Dust(0, 0, 36, 10, r, 0.2f);
    }

    public static void GaugePanel(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 26, 30, InteriorMat.Hex(0x5a6258));
        for (int i = 0; i < 2; i++)
        {
            int x = 3 + (i * 12);
            c.Round(x, 3, 10, 10, InteriorPalette.Enamel);
            c.Rect(x + 2, 5, 6, 6, Hex(0xe8e8e0));
            c.Line(x + 5, 8, x + 5 + (i == 0 ? 2 : -2), 5 + (i * 2), Hex(0x8a1a1a), 1);
        }

        c.Rect(3, 16, 20, 2, InteriorPalette.DarkSteel.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(4 + (i * 5), 20, 3, 4, i == 2 ? Hex(0xc83a2a) : Hex(0x4a8a4a));
        }

        c.Rect(10, 26, 6, 2, InteriorPalette.Steel.Hi);
        c.Grime(0, 0, 26, 30, r, 0.18f, 0.18f);
    }

    public static void DockCoil(PixelCanvas c, RandomNumberGenerator r)
    {
        Color rope = Pick(r, 0xa89060, 0x9a8458, 0x8a7a54);
        for (int ring = 0; ring < 3; ring++)
        {
            c.Ellipse(2 + ring, 2 + ring, 22 - (ring * 2), 10 - (ring * 2), rope.Darkened(ring * 0.1f));
        }

        c.Ellipse(9, 5, 8, 3, InteriorPalette.DarkSteel.Dark);
        c.Line(22, 9, 24, 12, rope, 2);
        c.Rect(2, 12, 22, 1, InteriorPalette.DarkSteel.Dark);
        c.Dust(0, 0, 26, 14, r, 0.2f);
    }

    public static void LightTable(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 26, InteriorMat.Hex(0x3a3e44));
        c.Rect(3, 3, 30, 20, Hex(0xe4eef0));
        c.Rect(3, 3, 30, 1, Hex(0xffffff));
        c.Polygon([new(10, 6), new(14, 6), new(15, 20), new(9, 20)], Hex(0x3a424a));
        c.Rect(18, 8, 10, 1, Hex(0x5a626a));
        c.Rect(18, 11, 10, 1, Hex(0x5a626a));
        c.Rect(18, 14, 10, 1, Hex(0x5a626a));
        c.Rect(12, 4, 2, 3, Hex(0x2a323a));
        c.Rect(2, 24, 32, 1, InteriorPalette.DarkSteel.Dark);
    }

    public static void LedgerStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(2, 8, 18, 4, wood);
        c.Polygon([new(2, 8), new(20, 8), new(18, 3), new(4, 3)], wood.Light);
        c.Polygon([new(5, 7), new(17, 7), new(16, 4), new(6, 4)], Hex(0xd8d2b0));
        c.Rect(8, 5, 5, 1, Hex(0x3a3a3a));
        c.Rect(6, 12, 3, 32, wood.Dark);
        c.Rect(13, 12, 3, 32, wood.Dark);
        c.Rect(6, 28, 10, 2, wood.Mid);
        c.Rect(3, 42, 16, 3, wood.Deep);
        c.Rect(15, 0, 2, 5, Hex(0x2a2a30));
        c.Dust(0, 0, 22, 46, r, 0.2f);
    }

    public static void MattressBarricade(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 34, 44, InteriorMat.From(Hex(0x4a3a30)));
        c.Rect(3, 3, 28, 38, Hex(0x181c22));
        Color ticking = Pick(r, 0xc8c0a8, 0xb8c0c8, 0xd0b8a0);
        c.Part(2, 2, 30, 40, InteriorMat.From(ticking));
        for (int y = 6; y < 40; y += 6)
        {
            c.Rect(3, y, 28, 1, ticking.Darkened(0.12f));
        }

        for (int x = 6; x < 30; x += 8)
        {
            c.Rect(x, 5, 1, 34, ticking.Darkened(0.08f));
            c.Rect(x - 1, 4, 3, 3, ticking.Darkened(0.2f));
            c.Rect(x - 1, 36, 3, 3, ticking.Darkened(0.2f));
        }

        c.Rect(2, 14, 30, 3, InteriorPalette.WoodMat(r).Mid);
        c.Rect(2, 28, 30, 3, InteriorPalette.WoodMat(r).Mid);
        c.Set(5, 15, Hex(0x2a2a2e));
        c.Set(28, 29, Hex(0x2a2a2e));
        c.Grime(0, 0, 34, 44, r, 0.2f, 0.2f);
    }

    public static void TapedWindow(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 30, 38, InteriorMat.From(Hex(0xcfcabc)));
        c.Rect(3, 3, 24, 32, Hex(0x6a8a9a));
        c.Rect(3, 3, 24, 3, Hex(0x9ab8c8));
        Color tape = Pick(r, 0xc8b878, 0xb0b0a8);
        c.Line(3, 3, 26, 34, tape, 2);
        c.Line(26, 3, 3, 34, tape, 2);
        c.Rect(3, 18, 24, 2, tape);
        c.Rect(9, 9, 11, 9, InteriorPalette.Cardboard.Mid);
        c.Rect(9, 9, 11, 1, InteriorPalette.Cardboard.Light);
        c.Line(8, 25, 22, 27, Hex(0x2a2a30), 1);
        c.Dust(0, 0, 30, 38, r, 0.3f);
    }

    public static void AbandonedCamp(PixelCanvas c, RandomNumberGenerator r)
    {
        Color bag = Pick(r, 0x4a5a7a, 0x6a4a3a, 0x3a5a4a);
        c.Ellipse(2, 3, 24, 9, bag.Darkened(0.2f));
        c.Ellipse(3, 3, 22, 7, bag);
        c.Rect(4, 5, 16, 1, bag.Lightened(0.15f));
        c.Ellipse(4, 3, 7, 5, Hex(0xd8d0b8));
        c.Ellipse(31, 5, 10, 6, Hex(0x3a342e));
        c.Ellipse(33, 6, 6, 3, Hex(0x14110f));
        c.Rect(30, 7, 3, 1, Hex(0x5a4a3a));
        c.Rect(36, 4, 1, 4, Hex(0x5a4a3a));
        c.Rect(27, 1, 3, 4, Hex(0xb0b4b8));
        c.Rect(27, 1, 3, 1, Hex(0xd0d4d8));
        c.Rect(23, 8, 3, 3, Hex(0xa83a2a));
        c.Rect(14, 11, 3, 3, Hex(0xe8e0c0));
        c.Rect(15, 9, 1, 2, Hex(0xe8c860));
    }

    public static void SheetedBody(PixelCanvas c, RandomNumberGenerator r)
    {
        Color sheet = Hex(0xe0dcd0);
        c.Polygon([new(1, 11), new(3, 6), new(8, 4), new(12, 7), new(30, 6), new(42, 8), new(44, 11), new(30, 13), new(10, 13)], sheet);
        c.Ellipse(3, 3, 9, 9, sheet.Lightened(0.05f));
        c.Line(12, 6, 30, 5, sheet.Lightened(0.12f), 1);
        c.Line(8, 12, 40, 12, sheet.Darkened(0.2f), 1);
        c.Line(20, 7, 22, 12, sheet.Darkened(0.12f), 1);
        c.Line(34, 7, 36, 12, sheet.Darkened(0.12f), 1);
        c.Ellipse(24, 7, 8, 4, InteriorPalette.Blood.WithAlpha(0.55f));
        c.Set(26, 8, InteriorPalette.Blood.WithAlpha(0.8f));
        c.Rect(41, 11, 5, 2, Hex(0x2a2a30));
        c.Dust(0, 0, 46, 14, r, 0.15f);
    }

    public static void WearPath(PixelCanvas c, RandomNumberGenerator r)
    {
        Color worn = Hex(0xcfc4a8);
        c.Ellipse(0, 1, 54, 8, worn.WithAlpha(0.22f));
        c.Ellipse(6, 2, 42, 6, worn.WithAlpha(0.2f));
        for (int i = 0; i < 14; i++)
        {
            int x = 3 + (int)(r.Randi() % 48);
            int y = 2 + (int)(r.Randi() % 6);
            c.Rect(x, y, Math.Min(3 + (int)(r.Randi() % 4), 54 - x), 1, Hex(0x4a3e34).WithAlpha(0.35f));
        }

        for (int i = 0; i < 5; i++)
        {
            c.Set(5 + (i * 10), 4 + (i % 2), Hex(0x2a2420).WithAlpha(0.5f));
        }
    }

    public static void WallHandprints(PixelCanvas c, RandomNumberGenerator r)
    {
        Color dried = Hex(0x5a2a22);
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 7) + (int)(r.Randi() % 3);
            int y = 3 + (int)(r.Randi() % 8);
            c.Rect(x, y + 5, 5, 5, dried.WithAlpha(0.8f));
            for (int f = 0; f < 4; f++)
            {
                c.Rect(x + f + (f / 3 * 0), y + 1 + (f % 2), 1, 4, dried.WithAlpha(0.75f));
            }

            c.Rect(x - 1, y + 7, 2, 2, dried.WithAlpha(0.7f));
            c.Line(x + 2, y + 10, x + 3, Math.Min(c.Height - 1, y + 18 - (int)(r.Randi() % 4)), dried.WithAlpha(0.5f), 1);
        }
    }
}
