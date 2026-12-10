namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of round eight (code name ninth): kitchen, bathroom, bedroom and office pieces, cinema, library and hotel fittings and nine wall and rug pieces that give the special places a look of their own.</summary>
internal static class NinthDecor
{
    /// <summary>The painter of every prop in this class by prop id.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Painters = new()
    {
        ["copper_pot_rail"] = CopperPotRail,
        ["range_hood"] = RangeHood,
        ["spice_rack"] = SpiceRack,
        ["dish_rack"] = DishRack,
        ["island_counter"] = IslandCounter,
        ["breakfast_nook"] = BreakfastNook,
        ["towel_rail"] = TowelRail,
        ["double_vanity"] = DoubleVanity,
        ["walkin_shower"] = WalkinShower,
        ["linen_cabinet"] = LinenCabinet,
        ["wicker_hamper"] = WickerHamper,
        ["bath_runner"] = BathRunner,
        ["dresser_mirror"] = DresserMirror,
        ["vanity_table"] = VanityTable,
        ["chaise"] = Chaise,
        ["nightstand_pair"] = NightstandPair,
        ["pouf_pair"] = PoufPair,
        ["bedroom_rug"] = BedroomRug,
        ["reading_lamp"] = ReadingLamp,
        ["standing_desk"] = StandingDesk,
        ["planning_board"] = PlanningBoard,
        ["cabinet_row"] = CabinetRow,
        ["boardroom_table"] = BoardroomTable,
        ["mail_sorter"] = MailSorter,
        ["org_chart"] = OrgChart,
        ["popcorn_machine"] = PopcornMachine,
        ["ticket_kiosk"] = TicketKiosk,
        ["index_drawers"] = IndexDrawers,
        ["atlas_stand"] = AtlasStand,
        ["bellhop_trolley"] = BellhopTrolley,
        ["room_key_rack"] = RoomKeyRack,
        ["cloth_pennant"] = ClothPennant,
        ["wall_map"] = WallMap,
        ["shop_sign_wall"] = ShopSignWall,
        ["herb_bundles"] = HerbBundles,
        ["antler_mount"] = AntlerMount,
        ["tool_board"] = ToolBoard,
        ["net_hanging"] = NetHanging,
        ["clock_gear_wall"] = ClockGearWall,
        ["woven_rug"] = WovenRug,
    };

    private static Color Hex(int rgb)
        => InteriorPalette.Hex(rgb);

    private static Color Pick(RandomNumberGenerator r, params int[] colors)
        => Hex(colors[(int)(r.Randi() % (uint)colors.Length)]);

    public static void CopperPotRail(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat copper = InteriorMat.Hex(0xb4703c);
        c.Rect(2, 2, 36, 2, InteriorPalette.DarkSteel.Mid);
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 9);
            c.Rect(x + 3, 4, 1, 4, InteriorPalette.DarkSteel.Dark);
            c.Part(x, 8 + (i % 2 * 3), 8, 8 + (i % 2 * 4), copper);
            c.Rect(x + 1, 9 + (i % 2 * 3), 6, 1, copper.Hi);
        }
    }

    public static void RangeHood(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(3, 0, 30, 6, InteriorPalette.Steel);
        c.Polygon([new(0, 22), new(6, 6), new(30, 6), new(36, 22)], InteriorPalette.Steel.Mid);
        c.Line(0, 21, 6, 6, InteriorPalette.Steel.Hi, 1);
        c.Rect(0, 20, 36, 2, InteriorPalette.Steel.Dark);
        c.Rect(10, 17, 16, 2, InteriorPalette.DarkSteel.Mid);
        c.Dust(0, 0, 36, 22, r, 0.25f);
    }

    public static void SpiceRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 28, 20, wood);
        c.Rect(2, 9, 24, 1, wood.Deep);
        for (int row = 0; row < 2; row++)
        {
            for (int i = 0; i < 6; i++)
            {
                c.Rect(3 + (i * 4), 2 + (row * 9), 3, 6, Pick(r, 0xa83a2a, 0xc89a20, 0x4a7a3a, 0x8a5a2a, 0xd8d4c4));
                c.Rect(3 + (i * 4), 2 + (row * 9), 3, 1, Hex(0x2a2a30));
            }
        }
    }

    public static void DishRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wire = InteriorPalette.Steel;
        InteriorMat wood = InteriorPalette.WoodMat(r);

        // A draining rack on a little stand: plates stood on edge, a mug upside down and the cutlery pot.
        c.Part(2, 21, 3, 9, wood);
        c.Part(29, 21, 3, 9, wood);
        c.Rect(4, 26, 26, 1, wood.Dark);
        c.Part(0, 19, 34, 4, wood);
        for (int i = 0; i < 4; i++)
        {
            Color glaze = i % 2 == 0 ? Hex(0xe4e0d4) : Pick(r, 0x8aa8c0, 0xc8a878, 0xa8c0a0);
            int x = 2 + (i * 5);
            c.Ellipse(x, 3 + (i % 2), 5, 15, wire.Deep);
            c.Ellipse(x, 3 + (i % 2), 4, 14, glaze);
            c.Rect(x + 1, 7 + (i % 2), 1, 6, glaze.Shadowed(0.18f));
        }

        InteriorMat mug = InteriorMat.From(Pick(r, 0xb8483a, 0x3a6a9a, 0xd0a83c));
        c.Part(22, 12, 5, 7, mug);
        c.Rect(27, 14, 2, 3, mug.Dark);
        c.Part(28, 10, 5, 9, InteriorPalette.DarkSteel);
        c.Line(29, 10, 28, 3, wire.Light);
        c.Line(31, 10, 33, 4, wire.Mid);
        c.Line(30, 10, 30, 5, wood.Light);
        c.Rect(1, 17, 27, 1, wire.Hi);
        c.Rect(1, 15, 1, 4, wire.Mid);
        c.Dust(0, 0, 34, 30, r, 0.2f);
    }

    public static void IslandCounter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 64, 22, wood);
        c.Part(0, 8, 64, 8, InteriorMat.Hex(r.Randf() < 0.5f ? 0xc8c6c0 : 0x3a3e46));
        c.Rect(2, 9, 60, 1, Hex(0xe8e8e4));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(5 + (i * 20), 19, 16, 13, wood.Dark);
            c.Rect(5 + (i * 20), 19, 16, 1, wood.Light);
            c.Rect(12 + (i * 20), 24, 2, 3, InteriorPalette.Brass.Mid);
        }

        c.Rect(40, 3, 10, 5, Hex(0xb4703c));
        c.Dust(0, 0, 64, 36, r, 0.25f);
    }

    public static void BreakfastNook(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat seat = InteriorPalette.FabricMat(r);

        // Two high backed benches facing each other over a pedestal table laid for a meal nobody finished.
        foreach (int side in new[] { 0, 1 })
        {
            int back = side == 0 ? 0 : 48;
            c.Part(back, 3, 8, 31, wood);
            c.Round(back + 1, 6, 6, 18, seat);
            c.Rect(back, 3, 8, 2, wood.Hi);
            int bench = side == 0 ? 7 : 38;
            c.Round(bench, 21, 11, 5, seat);
            c.Part(bench + 1, 26, 9, 8, InteriorMat.From(wood.Dark));
        }

        c.Part(25, 20, 6, 12, wood);
        c.Part(21, 31, 14, 3, wood);
        c.Part(12, 16, 32, 5, wood);
        c.Rect(13, 17, 30, 1, wood.Hi);
        c.Ellipse(15, 13, 8, 4, Hex(0xe8e4d8));
        c.Ellipse(17, 14, 4, 2, Hex(0xb8a878));
        c.Rect(26, 10, 4, 7, Hex(0x6a8ab0));
        c.Rect(26, 10, 1, 7, Hex(0x9ab8d8));
        c.Rect(30, 12, 2, 3, Hex(0x6a8ab0));
        c.Ellipse(34, 14, 8, 3, Hex(0xd0c8b0));
        c.Rect(36, 12, 2, 3, Pick(r, 0xb8483a, 0x5a9a5a, 0xd0a83c));
        c.Dust(0, 0, 56, 34, r, 0.25f);
    }

    public static void TowelRail(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(2, 2, 22, 2, InteriorPalette.Steel.Mid);
        c.Rect(2, 2, 22, 1, InteriorPalette.Steel.Hi);
        c.Rect(2, 2, 2, 4, InteriorPalette.Steel.Dark);
        c.Rect(21, 2, 2, 4, InteriorPalette.Steel.Dark);
        Color a = Pick(r, 0x4a7a9a, 0xc8c4b8, 0xa84a4a, 0x6a9a6a);
        Color b = Pick(r, 0xd8d4c4, 0x3a5a8a, 0x8a6a4a);
        c.Rect(4, 4, 8, 14, a);
        c.Rect(4, 4, 8, 1, a.Lightened(0.2f));
        c.Rect(13, 4, 8, 11, b);
        c.Rect(13, 4, 8, 1, b.Lightened(0.2f));
        c.Rect(4, 16, 8, 1, a.Shadowed(0.3f));
    }

    public static void DoubleVanity(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 16, 56, 24, wood);
        c.Part(0, 12, 56, 6, InteriorMat.Hex(0xd8d6d0));
        for (int i = 0; i < 2; i++)
        {
            c.Ellipse(6 + (i * 28), 12, 18, 6, Hex(0xe8e8e4));
            c.Rect(14 + (i * 28), 6, 2, 7, InteriorPalette.Steel.Mid);
            c.Rect(12 + (i * 28), 5, 6, 2, InteriorPalette.Steel.Light);
            c.Rect(4 + (i * 28), 22, 20, 14, wood.Dark);
            c.Rect(13 + (i * 28), 27, 2, 3, InteriorPalette.Brass.Mid);
        }

        c.Dust(0, 0, 56, 40, r, 0.25f);
    }

    public static void WalkinShower(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 54, 34, 8, InteriorPalette.Enamel);
        c.Rect(1, 2, 2, 52, InteriorPalette.Steel.Mid);
        c.Rect(31, 2, 2, 52, InteriorPalette.Steel.Mid);
        c.Rect(1, 0, 32, 3, InteriorPalette.Steel.Mid);
        c.Rect(3, 3, 28, 51, InteriorPalette.Glass.Mid.WithAlpha(0.55f));
        c.Line(6, 40, 14, 8, Hex(0xe8f4fa), 1);
        c.Rect(14, 4, 6, 2, InteriorPalette.Steel.Light);
        c.Rect(16, 6, 2, 8, InteriorPalette.Steel.Mid);
        if (r.Randf() < 0.5f)
        {
            c.Line(20, 12, 28, 46, Hex(0x2a3a42), 1);
        }

        c.Dust(0, 0, 34, 62, r, 0.25f);
    }

    public static void LinenCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 26, 62, wood);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(3, 3 + (i * 14), 20, 11, wood.Dark);
            Color cloth = Pick(r, 0xd8d4c4, 0x9ab8c8, 0xc8a8a0, 0xa8c0a0);
            c.Rect(4, 4 + (i * 14), 18, 4, cloth);
            c.Rect(4, 4 + (i * 14), 18, 1, cloth.Lightened(0.2f));
            c.Rect(4, 8 + (i * 14), 18, 3, cloth.Shadowed(0.15f));
        }

        c.Dust(0, 0, 26, 62, r, 0.25f);
    }

    public static void WickerHamper(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wicker = InteriorMat.Hex(0xb4905a);
        c.Part(0, 6, 20, 22, wicker);
        for (int y = 9; y < 26; y += 3)
        {
            c.Rect(1, y, 18, 1, wicker.Dark);
        }

        c.Part(0, 2, 20, 6, InteriorMat.From(wicker.Light));
        c.Rect(5, 0, 10, 3, Pick(r, 0xc8c4b8, 0x4a6a8a, 0xa84a4a));
    }

    public static void BathRunner(PixelCanvas c, RandomNumberGenerator r)
    {
        Color rug = Pick(r, 0x4a7a9a, 0xb89a6a, 0x7a5a7a, 0x6a9a7a);
        c.Rect(1, 2, 28, 10, rug.Shadowed(0.4f));
        c.Rect(2, 3, 26, 8, rug);
        c.Rect(2, 3, 26, 1, rug.Lightened(0.2f));
        for (int x = 4; x < 26; x += 4)
        {
            c.Rect(x, 5, 2, 4, rug.Lightened(0.12f));
        }

        for (int y = 3; y < 12; y += 2)
        {
            c.Set(0, y, rug.Shadowed(0.2f));
            c.Set(29, y, rug.Shadowed(0.2f));
        }
    }

    public static void DresserMirror(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 24, 46, 34, wood);
        c.Part(8, 0, 30, 26, wood);
        c.Part(11, 3, 24, 20, InteriorPalette.Glass);
        c.Rect(13, 5, 8, 1, Hex(0xe8f4fa));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(3, 28 + (i * 10), 40, 8, wood.Dark);
            c.Rect(3, 28 + (i * 10), 40, 1, wood.Light);
            c.Rect(21, 31 + (i * 10), 4, 2, InteriorPalette.Brass.Mid);
        }

        c.Dust(0, 0, 46, 58, r, 0.25f);
    }

    public static void VanityTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(5, 0, 30, 28, wood);
        c.Part(8, 3, 24, 22, InteriorPalette.Glass);
        c.Rect(10, 5, 6, 1, Hex(0xe8f4fa));
        c.Part(0, 28, 40, 6, wood);
        c.Rect(2, 34, 4, 16, wood.Dark);
        c.Rect(34, 34, 4, 16, wood.Dark);
        c.Rect(26, 24, 4, 4, Hex(0xc87a8a));
        c.Rect(32, 25, 3, 3, Hex(0xd8c8a0));
        c.Rect(3, 50, 34, 2, wood.Deep);
        c.Dust(0, 0, 40, 52, r, 0.2f);
    }

    public static void Chaise(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fabric = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);

        // A rolled headrest at one end, a long buttoned cushion and four turned legs under a wooden rail.
        foreach (int x in new[] { 3, 14, 40, 50 })
        {
            c.Rect(x, 22, 3, 4, wood.Mid);
            c.Rect(x, 22, 1, 4, wood.Light);
            c.Rect(x, 26, 3, 2, wood.Dark);
        }

        c.Part(1, 19, 54, 4, wood);
        c.Polygon([new(2, 19), new(2, 6), new(5, 2), new(11, 2), new(15, 7), new(17, 14), new(17, 19)], fabric.Mid);
        c.Ellipse(1, 0, 11, 9, fabric.Mid);
        c.Ellipse(2, 1, 7, 6, fabric.Light);
        c.Ellipse(4, 3, 4, 4, fabric.Dark);
        c.Set(5, 4, InteriorPalette.Brass.Light);
        c.Line(11, 7, 15, 17, fabric.Dark);
        c.Round(12, 13, 43, 7, fabric);
        c.Rect(14, 14, 39, 1, fabric.Hi);
        for (int x = 20; x < 52; x += 8)
        {
            c.Set(x, 16, fabric.Deep);
            c.Set(x, 15, fabric.Hi);
        }

        // A bolster left on the foot, or a folded throw.
        if (r.Randf() < 0.55f)
        {
            InteriorMat pillow = InteriorPalette.FabricMat(r);
            c.Round(43, 8, 11, 6, pillow);
            c.Rect(46, 10, 1, 3, pillow.Dark);
        }

        c.Dust(0, 0, 56, 28, r, 0.2f);
    }

    public static void NightstandPair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 4, 20, 22, wood);
        c.Part(30, 4, 20, 22, wood);
        for (int x = 0; x < 50; x += 30)
        {
            c.Rect(x + 3, 9, 14, 6, wood.Dark);
            c.Rect(x + 3, 17, 14, 6, wood.Dark);
            c.Rect(x + 8, 11, 4, 2, InteriorPalette.Brass.Mid);
            c.Rect(x + 8, 19, 4, 2, InteriorPalette.Brass.Mid);
        }

        c.Rect(7, 0, 6, 4, Hex(0xd8c8a0));
        c.Rect(38, 0, 6, 4, Hex(0xd8c8a0));
        c.Rect(9, 2, 2, 2, Hex(0x3a3a40));
    }

    public static void PoufPair(PixelCanvas c, RandomNumberGenerator r)
    {
        // Two round stitched poufs, the smaller one half behind the other.
        foreach ((int x, int y, int w, int h) in new[] { (11, 6, 13, 10), (0, 3, 14, 13) })
        {
            InteriorMat cloth = InteriorPalette.FabricMat(r);
            c.Ellipse(x, y + h - 6, w, 6, cloth.Dark);
            c.Rect(x, y + 3, w, h - 6, cloth.Mid);
            c.Rect(x + 1, y + 3, 2, h - 5, cloth.Light);
            c.Rect(x + w - 3, y + 3, 3, h - 6, cloth.Dark);
            c.Ellipse(x, y, w, 7, cloth.Dark);
            c.Ellipse(x + 1, y, w - 2, 5, cloth.Light);
            c.Set(x + (w / 2), y + 2, cloth.Deep);
            c.Line(x + (w / 2), y + 2, x + 2, y + 3, cloth.Mid);
            c.Line(x + (w / 2), y + 2, x + w - 3, y + 3, cloth.Mid);
            for (int s = x + (w / 4); s < x + w - 2; s += w / 3)
            {
                c.Rect(s, y + 6, 1, h - 8, cloth.Deep);
            }
        }
    }

    public static void BedroomRug(PixelCanvas c, RandomNumberGenerator r)
    {
        Color baseColor = Pick(r, 0x7a4a4a, 0x4a5a7a, 0x8a7a5a, 0x5a6a5a);
        c.Rect(1, 2, 50, 16, baseColor.Shadowed(0.4f));
        c.Rect(2, 3, 48, 14, baseColor);
        c.Rect(5, 5, 42, 10, baseColor.Lightened(0.12f));
        c.Rect(8, 7, 36, 6, baseColor.Shadowed(0.1f));
        for (int x = 10; x < 42; x += 6)
        {
            c.Rect(x, 8, 3, 4, baseColor.Lightened(0.22f));
        }

        for (int y = 3; y < 17; y += 2)
        {
            c.Set(0, y, baseColor.Shadowed(0.2f));
            c.Set(51, y, baseColor.Shadowed(0.2f));
        }
    }

    public static void ReadingLamp(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brass = InteriorPalette.Brass;
        c.Rect(4, 42, 6, 2, brass.Dark);
        c.Rect(6, 14, 2, 28, brass.Mid);
        c.Rect(6, 14, 1, 28, brass.Light);
        c.Polygon([new(1, 14), new(5, 2), new(9, 2), new(13, 14)], Pick(r, 0xd8c8a0, 0xa8c0a0, 0xc8a0a0));
        c.Rect(1, 13, 12, 1, Hex(0x2a2a30));
    }

    public static void StandingDesk(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 14, 54, 6, wood);
        c.Rect(4, 20, 3, 24, InteriorPalette.Steel.Mid);
        c.Rect(47, 20, 3, 24, InteriorPalette.Steel.Mid);
        c.Rect(2, 41, 8, 3, InteriorPalette.DarkSteel.Mid);
        c.Rect(44, 41, 8, 3, InteriorPalette.DarkSteel.Mid);
        c.Part(18, 2, 18, 12, InteriorPalette.Plastic);
        c.Rect(20, 4, 14, 8, Hex(0x3a5a78));
        c.Rect(24, 14, 6, 1, InteriorPalette.Plastic.Light);
        c.Dust(0, 0, 54, 44, r, 0.2f);
    }

    public static void PlanningBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 44, 28, InteriorPalette.Steel);
        c.Rect(2, 2, 40, 22, Hex(0xe8e8e0));
        for (int i = 0; i < 4; i++)
        {
            Color note = Pick(r, 0xe8d060, 0xe88aa0, 0x8ac8e8, 0xa0e8a0);
            c.Rect(4 + (i * 9), 4 + (i % 2 * 8), 7, 6, note);
        }

        c.Line(6, 20, 36, 18, Hex(0x3a5a98), 1);
        c.Rect(2, 24, 40, 2, InteriorPalette.Steel.Dark);
        c.Rect(8, 24, 6, 2, Hex(0xc03a34));
    }

    public static void CabinetRow(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat steel = InteriorMat.Hex(r.Randf() < 0.5f ? 0x7a8088 : 0x6a7a68);
        for (int i = 0; i < 3; i++)
        {
            c.Part(i * 22, 0, 22, 40, steel);
            for (int d = 0; d < 3; d++)
            {
                c.Rect((i * 22) + 3, 4 + (d * 12), 16, 9, steel.Dark);
                c.Rect((i * 22) + 8, 7 + (d * 12), 6, 2, Hex(0xd8d4c4));
            }
        }

        c.Dust(0, 0, 66, 40, r, 0.25f);
    }

    public static void BoardroomTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 10, 76, 20, wood);
        c.Rect(2, 11, 72, 1, wood.Hi);
        c.Rect(4, 30, 4, 2, wood.Deep);
        c.Rect(68, 30, 4, 2, wood.Deep);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 16), 13, 8, 5, Hex(0xe8e4d8));
        }

        c.Rect(32, 20, 12, 6, InteriorPalette.Plastic.Mid);
        c.Dust(0, 0, 76, 32, r, 0.2f);
    }

    public static void MailSorter(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 44, 44, wood);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                c.Rect(3 + (col * 8), 3 + (row * 9), 7, 7, wood.Deep);
                if ((row + col + (int)(r.Randi() % 3)) % 3 == 0)
                {
                    c.Rect(4 + (col * 8), 6 + (row * 9), 5, 3, Hex(0xe8e4d8));
                }
            }
        }

        c.Dust(0, 0, 44, 44, r, 0.25f);
    }

    public static void OrgChart(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 24, 24, InteriorPalette.WoodMat(r));
        c.Rect(2, 2, 20, 20, Hex(0xe8e4d8));
        c.Rect(9, 4, 6, 4, Hex(0x3a5a88));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(3 + (i * 7), 14, 5, 4, Hex(0x6a8ab8));
            c.Rect(5 + (i * 7), 10, 1, 4, Hex(0x2a2a30));
        }

        c.Rect(5, 10, 14, 1, Hex(0x2a2a30));
        c.Rect(12, 8, 1, 2, Hex(0x2a2a30));
    }

    public static void PopcornMachine(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 28, 26, 20, InteriorMat.Hex(0xb02a28));
        c.Rect(4, 2, 22, 28, Hex(0x1a1a20));
        c.Rect(5, 3, 20, 26, Hex(0xe8dca8).Shadowed(0.1f));
        for (int i = 0; i < 18; i++)
        {
            c.Rect(6 + (int)(r.Randi() % 17), 5 + (int)(r.Randi() % 22), 3, 3, Hex(0xf8f0d0));
        }

        c.Rect(2, 0, 26, 3, InteriorPalette.Brass.Mid);
        c.Rect(8, 36, 14, 8, Hex(0xe8c030));
        c.Rect(12, 38, 6, 4, Hex(0xc03a34));
        c.Dust(0, 0, 30, 48, r, 0.2f);
    }

    public static void TicketKiosk(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 8, 24, 36, InteriorMat.Hex(r.Randf() < 0.5f ? 0x2a2a44 : 0x44222a));
        c.Rect(5, 12, 18, 12, Hex(0x2a3a4a));
        c.Rect(6, 13, 16, 1, Hex(0x8ab0c0));
        c.Rect(8, 28, 12, 3, Hex(0xe8e4d8));
        c.Rect(10, 34, 8, 2, Hex(0x14141a));
        c.Part(0, 4, 28, 6, InteriorPalette.Brass);
        c.Dust(0, 0, 28, 44, r, 0.2f);
    }

    public static void IndexDrawers(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 52, 40, wood);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 6; col++)
            {
                c.Rect(3 + (col * 8), 3 + (row * 9), 7, 8, wood.Dark);
                c.Rect(4 + (col * 8), 4 + (row * 9), 5, 3, Hex(0xe8e0c0));
                c.Rect(5 + (col * 8), 8 + (row * 9), 3, 1, InteriorPalette.Brass.Mid);
            }
        }

        c.Dust(0, 0, 52, 40, r, 0.3f);
    }

    public static void AtlasStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 26, 14, 8, wood);
        c.Rect(9, 16, 2, 10, wood.Dark);
        c.Ellipse(1, 2, 18, 18, InteriorPalette.Brass.Dark);
        c.Ellipse(3, 4, 14, 14, Hex(0x5a8ab0));
        c.Rect(6, 8, 5, 4, Hex(0x6a9a5a));
        c.Rect(10, 12, 4, 3, Hex(0x8a7a50));
        c.Rect(2, 10, 16, 1, InteriorPalette.Brass.Mid);
    }

    public static void BellhopTrolley(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brass = InteriorPalette.Brass;
        c.Rect(2, 4, 2, 40, brass.Mid);
        c.Rect(36, 4, 2, 40, brass.Mid);
        c.Rect(2, 4, 36, 2, brass.Light);
        c.Part(0, 30, 40, 8, brass);
        c.Part(4, 14, 18, 16, InteriorMat.Hex(0x5a3a2a));
        c.Part(20, 20, 16, 10, InteriorMat.Hex(0x2a3a5a));
        c.Rect(8, 18, 10, 2, InteriorPalette.Brass.Mid);
        c.Rect(4, 42, 4, 4, InteriorPalette.Rubber.Mid);
        c.Rect(32, 42, 4, 4, InteriorPalette.Rubber.Mid);
        c.Dust(0, 0, 40, 46, r, 0.2f);
    }

    public static void RoomKeyRack(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 24, 24, InteriorPalette.WoodMat(r));
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                c.Rect(3 + (col * 5), 4 + (row * 7), 1, 3, InteriorPalette.Brass.Light);
                if ((row + col + (int)(r.Randi() % 2)) % 2 == 0)
                {
                    c.Rect(2 + (col * 5), 7 + (row * 7), 3, 3, InteriorPalette.Brass.Mid);
                }
            }
        }
    }

    public static void ClothPennant(PixelCanvas c, RandomNumberGenerator r)
    {
        Color cloth = Pick(r, 0xa83a3a, 0x3a5a98, 0x3a7a4a, 0xc8a030, 0x6a3a7a);
        c.Rect(0, 0, 22, 2, InteriorPalette.WoodMat(r).Dark);
        c.Rect(2, 2, 18, 30, cloth);
        c.Polygon([new(2, 32), new(11, 40), new(20, 32)], cloth);
        c.Rect(2, 2, 2, 30, cloth.Lightened(0.2f));
        c.Rect(18, 2, 2, 30, cloth.Shadowed(0.25f));
        c.Rect(8, 10, 6, 6, Hex(0xe8d070));
        c.Rect(10, 8, 2, 10, Hex(0xe8d070));
    }

    public static void WallMap(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 36, 28, InteriorPalette.WoodMat(r));
        c.Rect(2, 2, 32, 24, Hex(0xd8c898));
        c.Rect(4, 6, 12, 8, Hex(0x8ab070));
        c.Rect(18, 12, 12, 10, Hex(0x7aa0b8));
        c.Line(6, 20, 28, 8, Hex(0xb03a34), 1);
        c.Rect(26, 6, 3, 3, Hex(0xb03a34));
        c.Rect(7, 4, 1, 22, Hex(0x8a7a50));
    }

    public static void ShopSignWall(PixelCanvas c, RandomNumberGenerator r)
    {
        Color board = Pick(r, 0x2a3a2a, 0x3a2a2a, 0x2a2a44, 0xd8c8a0);
        c.Part(0, 0, 40, 16, InteriorMat.From(board));
        c.Rect(3, 3, 34, 1, Hex(0xe8d070));
        c.Rect(3, 12, 34, 1, Hex(0xe8d070));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(6 + (i * 5), 6, 3, 4, board.Lightened(0.6f));
        }

        c.Rect(2, 14, 1, 2, InteriorPalette.Steel.Dark);
        c.Rect(37, 14, 1, 2, InteriorPalette.Steel.Dark);
    }

    public static void HerbBundles(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Rect(2, 2, 28, 2, InteriorPalette.WoodMat(r).Dark);
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + (i * 5);
            Color leaf = Pick(r, 0x4a7a3a, 0x6a8a4a, 0x8a8a4a, 0x7a5a8a, 0x5a8a6a);
            c.Rect(x + 1, 4, 1, 4, Hex(0x8a6a3a));
            c.Polygon([new(x, 8), new(x + 2, 8), new(x + 4, 24 + (i % 2 * 2)), new(x - 2, 24 + (i % 2 * 2))], leaf);
            c.Rect(x, 8, 2, 14, leaf.Lightened(0.12f));
        }
    }

    public static void AntlerMount(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(8, 14, 14, 12, wood);
        Color bone = Hex(0xd8d0b8);
        c.Line(10, 14, 4, 4, bone, 1);
        c.Line(20, 14, 26, 4, bone, 1);
        c.Line(7, 9, 2, 8, bone, 1);
        c.Line(23, 9, 28, 8, bone, 1);
        c.Line(6, 6, 6, 1, bone, 1);
        c.Line(24, 6, 24, 1, bone, 1);
        c.Rect(13, 18, 4, 4, wood.Deep);
    }

    public static void ToolBoard(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 0, 40, 28, InteriorPalette.WoodMat(r));
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + (i * 7);
            c.Rect(x, 4, 2, 14 + (i % 3 * 2), InteriorPalette.Steel.Mid);
            c.Rect(x - 1, 18 + (i % 3 * 2), 4, 5, Pick(r, 0xb83a28, 0x3a5aa8, 0xd8b21c, 0x6a4a2a));
        }

        c.Rect(2, 25, 36, 1, InteriorPalette.Steel.Dark);
    }

    public static void NetHanging(PixelCanvas c, RandomNumberGenerator r)
    {
        Color rope = Hex(0xb8a070);
        c.Rect(0, 0, 40, 3, InteriorPalette.WoodMat(r).Dark);
        for (int x = 2; x < 38; x += 4)
        {
            c.Line(x, 3, x + 2 - (x % 3), 30, rope, 1);
        }

        for (int y = 8; y < 30; y += 5)
        {
            c.Line(2, y, 38, y + 2, rope.Shadowed(0.15f), 1);
        }

        c.Ellipse(8, 22, 6, 6, Hex(0xd86a30));
        c.Ellipse(26, 14, 6, 6, Hex(0xe8e0c8));
    }

    public static void ClockGearWall(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat brass = InteriorPalette.Brass;
        c.Ellipse(0, 0, 28, 28, brass.Deep);
        c.Ellipse(2, 2, 24, 24, Hex(0xe0dcc8));
        c.Ellipse(8, 8, 12, 12, brass.Dark);
        c.Ellipse(11, 11, 6, 6, brass.Light);
        for (int i = 0; i < 8; i++)
        {
            float a = i * MathF.PI / 4f;
            c.Rect(13 + (int)MathF.Round(MathF.Cos(a) * 9f), 13 + (int)MathF.Round(MathF.Sin(a) * 9f), 2, 2, Hex(0x2a2a30));
        }

        c.Line(14, 14, 14, 6, Hex(0x2a2a30), 1);
        c.Line(14, 14, 20, 16, Hex(0x2a2a30), 1);
    }

    public static void WovenRug(PixelCanvas c, RandomNumberGenerator r)
    {
        Color a = Pick(r, 0x8a3a2a, 0x2a5a7a, 0x6a4a2a, 0x3a6a4a);
        Color b = Pick(r, 0xd8b050, 0xe0d8c0, 0xc86a3a);
        c.Rect(1, 2, 42, 18, a.Shadowed(0.4f));
        c.Rect(2, 3, 40, 16, a);
        for (int x = 4; x < 40; x += 6)
        {
            c.Polygon([new(x, 11), new(x + 3, 6), new(x + 6, 11), new(x + 3, 16)], b);
            c.Rect(x + 2, 10, 2, 2, a);
        }

        c.Rect(2, 3, 40, 1, a.Lightened(0.2f));
        for (int y = 3; y < 19; y += 2)
        {
            c.Set(0, y, a.Shadowed(0.2f));
            c.Set(43, y, a.Shadowed(0.2f));
        }
    }
}
