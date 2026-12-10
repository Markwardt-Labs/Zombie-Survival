namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eleven street props (code name eleventh): quarantine fences, decontamination tunnels, triage cots and specimen coolers for the hospital, fuel bladders, air drops and ration pallets for the army, a jib crane, pallet walls and skips for the factories, rod racks, drying lines, life rings and rope for the harbour, closed stalls and produce racks for Old Town, a packed family minivan and a half mast flag for the suburbs and shuttered kiosks, dead charging posts and info kiosks for the office districts. Notices, boards and stations carry only smudged marks, never readable text.</summary>
internal static class StreetEleventhProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["quarantine_fence"] = QuarantineFence,
        ["decon_tunnel"] = DeconTunnel,
        ["triage_cots"] = TriageCots,
        ["specimen_cooler"] = SpecimenCooler,
        ["fuel_bladder"] = FuelBladder,
        ["airdrop_chute"] = AirdropChute,
        ["ration_pallet"] = RationPallet,
        ["jib_crane"] = JibCrane,
        ["pallet_wall"] = PalletWall,
        ["skip_bin"] = SkipBin,
        ["rod_rack"] = RodRack,
        ["fish_drying_line"] = FishDryingLine,
        ["life_ring_post"] = LifeRingPost,
        ["rope_coil"] = RopeCoil,
        ["shuttered_stall"] = ShutteredStall,
        ["produce_rack"] = ProduceRack,
        ["family_minivan"] = FamilyMinivan,
        ["flag_halfmast"] = FlagHalfmast,
        ["kiosk_shuttered"] = KioskShuttered,
        ["charging_post"] = ChargingPost,
        ["info_kiosk"] = InfoKiosk,
        ["quarantine_board"] = QuarantineBoard,
        ["queue_stanchions"] = QueueStanchions,
        ["water_station"] = WaterStation,
    };

    private static readonly Color tape = StreetPalette.Hex(0xd8b21c);

    private static readonly Color paper = StreetPalette.Hex(0xd8d4c4);

    private static readonly Color hazard = StreetPalette.Hex(0xe0a01c);

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Outline(PixelCanvas c)
        => c.Outline(StreetPalette.Outline);

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Rect(cx - 1, gy - (d / 2), 2, 2, StreetPalette.Steel.Light);
    }

    // Smudges stand for printed or handwritten words that the weather and a hurried hand have made unreadable.
    private static void Smudges(PixelCanvas c, int x, int y, int w, int rows, Color ink, RandomNumberGenerator r)
    {
        for (int i = 0; i < rows; i++)
        {
            int len = Math.Max(2, w - (int)(r.Randi() % 5));
            c.Rect(x, y + (i * 3), len, 1, ink.WithAlpha(0.75f));
        }
    }

    private static void Biohazard(PixelCanvas c, int cx, int cy, Color color)
    {
        c.Ellipse(cx - 3, cy - 3, 7, 7, color);
        c.Ellipse(cx - 1, cy - 1, 3, 3, hazard);
        c.Rect(cx, cy - 4, 1, 9, hazard);
        c.Rect(cx - 4, cy, 9, 1, hazard);
        c.Set(cx, cy, color);
    }

    public static void QuarantineFence(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetPalette.Steel;
        for (int x = 2; x <= 68; x += 22)
        {
            StreetPaint.Cyl(c, x, gy - 40, 3, 41, steel);
        }

        c.Rect(2, gy - 40, 69, 2, steel.Light);
        c.Rect(2, gy - 3, 69, 2, steel.Dark);
        // Plastic sheeting hangs over the mesh, torn at one corner, so nothing is seen through the fence.
        Color sheet = StreetPalette.Hex(s % 2 == 0 ? 0xd8dce0 : 0xa8c4d8).WithAlpha(0.88f);
        for (int panel = 0; panel < 3; panel++)
        {
            int x0 = 5 + (panel * 22);
            c.Rect(x0, gy - 38, 19, 34, sheet);
            for (int fold = 0; fold < 4; fold++)
            {
                c.Rect(x0 + 2 + (fold * 5), gy - 38, 1, 34, StreetPalette.Hex(0x8a9096).WithAlpha(0.5f));
            }
        }

        c.Polygon([new(49, gy - 38), new(63, gy - 38), new(56, gy - 28)], StreetPalette.Hex(0x6a6e74).WithAlpha(0.5f));
        for (int i = 0; i < 6; i++)
        {
            c.Rect(8 + (i * 11), gy - 16, 6, 2, i % 2 == 0 ? tape : StreetPalette.Soot);
        }

        StreetPaint.Slab(c, 28, gy - 33, 16, 12, StreetPalette.IronDark);
        Biohazard(c, 36, gy - 27, StreetPalette.Hex(0xd8a020));
        c.Rect(6, gy, 8, 1, StreetPalette.Concrete.Dark);
        c.Rect(58, gy, 8, 1, StreetPalette.Concrete.Dark);
        Outline(c);
    }

    public static void DeconTunnel(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color skin = StreetPalette.Hex(0xe4e8ea);
        c.Polygon([new(3, gy), new(8, gy - 36), new(20, gy - 52), new(44, gy - 56), new(68, gy - 52), new(80, gy - 36), new(85, gy)], skin.Shadowed(0.35f));
        c.Polygon([new(5, gy), new(10, gy - 35), new(21, gy - 50), new(44, gy - 54), new(66, gy - 50), new(78, gy - 36), new(82, gy)], skin);
        for (int rib = 0; rib < 6; rib++)
        {
            int x = 14 + (rib * 12);
            c.Line(x, gy - 2, x + 1, gy - 48 + (Math.Abs(rib - 3) * 3), skin.Shadowed(0.2f), 1);
        }

        c.Polygon([new(30, gy), new(34, gy - 30), new(54, gy - 30), new(58, gy)], StreetPalette.Hex(0x2a3a4a));
        c.Polygon([new(33, gy), new(36, gy - 27), new(52, gy - 27), new(55, gy)], StreetPalette.Hex(0x4a6a80).WithAlpha(0.85f));
        for (int strip = 0; strip < 5; strip++)
        {
            c.Rect(36 + (strip * 4), gy - 27, 2, 26, StreetPalette.Hex(0xb8d0dc).WithAlpha(0.7f));
        }

        c.Rect(6, gy - 22, 6, 6, hazard);
        Biohazard(c, 9, gy - 19, StreetPalette.Soot);
        c.Rect(72, gy - 20, 8, 3, StreetPalette.Steel.Mid);
        c.Rect(79, gy - 20, 1, 20, StreetPalette.Steel.Dark);
        StreetPaint.Cyl(c, 74, gy - 11, 5, 11, StreetPalette.Steel);
        Outline(c);
    }

    public static void TriageCots(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 32);
            c.Rect(x + 1, gy - 8, 2, 8, StreetPalette.Iron.Mid);
            c.Rect(x + 27, gy - 8, 2, 8, StreetPalette.Iron.Mid);
            StreetPaint.Slab(c, x, gy - 12, 30, 5, StreetRamp.Hex(0x5a6a3a));
            // A sheet drawn over what lies on the cot, with a tag tied to it.
            Color sheet = StreetPalette.Hex(0xdcdcd4);
            c.Polygon([new(x + 3, gy - 12), new(x + 6, gy - 19), new(x + 22, gy - 20), new(x + 27, gy - 12)], sheet);
            c.Line(x + 7, gy - 17, x + 24, gy - 13, sheet.Shadowed(0.2f), 1);
            c.Ellipse(x + 3, gy - 20, 6, 6, sheet.Highlighted(0.1f));
            Color tag = new[] { StreetPalette.RedLight, tape, StreetPalette.Hex(0x20202a), StreetPalette.Hex(0x3a9a4a) }[(s + i) % 4];
            c.Rect(x + 14, gy - 15, 3, 4, tag);
        }

        c.Polygon([new(2, gy - 24), new(32, gy - 29), new(64, gy - 24), new(62, gy - 22), new(32, gy - 26), new(4, gy - 22)], StreetPalette.Hex(0x4a6a3a));
        Outline(c);
    }

    public static void SpecimenCooler(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 18, 26, 18, StreetRamp.Hex(s % 2 == 0 ? 0xd8d8d0 : 0x6a8ab0));
        c.Rect(2, gy - 20, 26, 3, StreetPalette.Hex(0xeeeee6));
        c.Rect(12, gy - 24, 6, 4, StreetPalette.Steel.Mid);
        c.Rect(4, gy - 12, 22, 1, StreetPalette.Steel.Dark);
        Biohazard(c, 21, gy - 8, StreetPalette.RedLight);
        c.Rect(5, gy - 9, 5, 4, paper);
        Smudges(c, 5, gy - 9, 4, 2, StreetPalette.Soot, r);
        StreetPaint.Cyl(c, 6, gy - 2, 2, 2, StreetPalette.Steel);
        StreetPaint.Cyl(c, 22, gy - 2, 2, 2, StreetPalette.Steel);
        Outline(c);
    }

    public static void FuelBladder(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp rubber = StreetRamp.Hex(s % 2 == 0 ? 0x4a5a38 : 0x5a5a40);
        c.Ellipse(2, gy - 20, 70, 20, rubber.Dark);
        c.Ellipse(2, gy - 21, 70, 19, rubber.Mid);
        c.Ellipse(8, gy - 19, 40, 8, rubber.Light);
        for (int seam = 0; seam < 4; seam++)
        {
            c.Line(14 + (seam * 15), gy - 20, 18 + (seam * 15), gy - 2, rubber.Dark, 1);
        }

        c.Rect(60, gy - 23, 6, 4, StreetPalette.Steel.Mid);
        c.Rect(61, gy - 25, 4, 2, StreetPalette.Steel.Dark);
        c.Line(66, gy - 14, 74, gy - 4, StreetPalette.Soot, 1);
        StreetPaint.Slab(c, 70, gy - 10, 6, 8, StreetPalette.Rust);
        c.Rect(26, gy - 13, 14, 5, StreetPalette.Hex(0xd8d4c4).WithAlpha(0.7f));
        c.Rect(28, gy - 11, 6, 1, StreetPalette.RedLight);
        Outline(c);
    }

    public static void AirdropChute(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] cloth = [StreetPalette.Hex(0xc8c4a0), StreetPalette.Hex(0xc87a3a), StreetPalette.Hex(0xb0b8c0)];
        Color silk = cloth[s % 3];
        // The canopy slumps over the crate in pleats and trails off to the side.
        c.Polygon([new(4, gy), new(8, gy - 12), new(20, gy - 18), new(34, gy - 14), new(44, gy - 6), new(58, gy - 2), new(58, gy)], silk.Shadowed(0.2f));
        c.Polygon([new(6, gy), new(10, gy - 11), new(20, gy - 16), new(32, gy - 12), new(42, gy - 5), new(52, gy - 1), new(52, gy)], silk);
        for (int i = 0; i < 5; i++)
        {
            c.Line(12 + (i * 8), gy - 14 + (i * 2), 10 + (i * 9), gy - 1, silk.Shadowed(0.25f), 1);
        }

        StreetPaint.Slab(c, 22, gy - 20, 22, 18, StreetRamp.Hex(0x7a6a44));
        c.Rect(22, gy - 12, 22, 1, StreetPalette.Wood.Dark);
        c.Rect(32, gy - 20, 2, 18, StreetPalette.Wood.Dark);
        c.Rect(36, gy - 16, 6, 4, paper);
        Smudges(c, 37, gy - 15, 4, 1, StreetPalette.Soot, r);
        c.Line(20, gy - 18, 8, gy - 30, StreetPalette.Soot, 1);
        c.Line(26, gy - 20, 18, gy - 32, StreetPalette.Soot, 1);
        c.Rect(4, gy - 3, 3, 3, StreetPalette.RedLight);
        Outline(c);
    }

    public static void RationPallet(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 1, gy - 6, 50, 6, StreetPalette.Wood);
        for (int x = 6; x < 48; x += 14)
        {
            c.Rect(x, gy - 5, 3, 4, StreetPalette.WoodDark.Dark);
        }

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int bx = 3 + (col * 12);
                int by = gy - 12 - (row * 7);
                Color box = (row + col + s) % 3 == 0 ? StreetPalette.Hex(0x8a7a54) : StreetPalette.Hex(0x6a7a4a);
                StreetPaint.Slab(c, bx, by, 11, 6, StreetRamp.Of(box));
                c.Rect(bx + 2, by + 2, 4, 2, paper.WithAlpha(0.8f));
            }
        }

        c.Line(1, gy - 30, 50, gy - 9, StreetPalette.Hex(0xe8ecf0).WithAlpha(0.35f), 1);
        c.Rect(1, gy - 20, 50, 1, StreetPalette.Hex(0xe8ecf0).WithAlpha(0.3f));
        Outline(c);
    }

    // The painted base must stand in the middle of the sprite, where the blocker is, so these tall props are drawn on a narrower sheet and set in place.
    private static void Centered(PixelCanvas c, int sheetWidth, int dx, Action<PixelCanvas> paint)
    {
        PixelCanvas sheet = new(sheetWidth, c.Height);
        paint(sheet);
        c.Blit(sheet, dx, 0);
    }

    public static void JibCrane(PixelCanvas c, RandomNumberGenerator r, int s)
        => Centered(c, 58, 26, sheet => JibCraneBody(sheet, s));

    private static void JibCraneBody(PixelCanvas c, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetRamp.Hex(s % 2 == 0 ? 0xc8a020 : 0x3a6a9a);
        StreetPaint.Slab(c, 6, gy - 5, 20, 5, StreetPalette.Concrete);
        StreetPaint.Cyl(c, 13, gy - 78, 6, 74, steel);
        c.Rect(10, gy - 8, 12, 4, steel.Dark);
        // The jib reaches over the walk and a chain hoist hangs from its end.
        StreetPaint.Slab(c, 14, gy - 82, 42, 5, steel);
        c.Line(16, gy - 76, 30, gy - 82, steel.Dark, 1);
        c.Line(20, gy - 70, 44, gy - 80, steel.Dark, 1);
        c.Rect(48, gy - 77, 6, 6, StreetPalette.IronDark.Mid);
        for (int link = 0; link < 7; link++)
        {
            c.Rect(50 + (link % 2), gy - 71 + (link * 3), 1, 2, StreetPalette.Steel.Light);
        }

        c.Polygon([new(47, gy - 50), new(55, gy - 50), new(53, gy - 44), new(49, gy - 44)], StreetPalette.Hex(0xe0b020));
        c.Rect(51, gy - 44, 1, 4, StreetPalette.Steel.Light);
        c.Rect(8, gy - 30, 10, 6, StreetPalette.Hex(0xe0b020));
        c.Rect(10, gy - 28, 6, 2, StreetPalette.Soot);
        Outline(c);
    }

    public static void PalletWall(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color wrap = StreetPalette.Hex(0xdce4ea).WithAlpha(0.45f);
        for (int row = 0; row < 4; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                int x = 2 + (col * 23) + ((row % 2) * 2);
                int y = gy - 10 - (row * 12);
                StreetPaint.Slab(c, x, y + 6, 22, 5, StreetPalette.Wood);
                c.Rect(x + 3, y + 7, 3, 3, StreetPalette.WoodDark.Dark);
                c.Rect(x + 16, y + 7, 3, 3, StreetPalette.WoodDark.Dark);
                Color load = new[] { StreetPalette.Hex(0x8a7a5a), StreetPalette.Hex(0x6a7a8a), StreetPalette.Hex(0x7a5a4a), StreetPalette.Hex(0x9a9a8a) }[(row + col + s) % 4];
                StreetPaint.Slab(c, x, y - 4, 22, 10, StreetRamp.Of(load));
                c.Rect(x, y - 4, 22, 10, wrap);
            }
        }

        Outline(c);
    }

    public static void SkipBin(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Hex(s % 3 == 0 ? 0x3a6a9a : s % 3 == 1 ? 0xb06a20 : 0x4a7a4a);
        c.Polygon([new(2, gy - 28), new(62, gy - 28), new(56, gy - 4), new(8, gy - 4)], body.Mid);
        c.Polygon([new(2, gy - 28), new(10, gy - 28), new(12, gy - 4), new(8, gy - 4)], body.Light);
        c.Polygon([new(56, gy - 28), new(62, gy - 28), new(56, gy - 4), new(52, gy - 4)], body.Dark);
        c.Rect(2, gy - 29, 60, 3, body.Light);
        for (int rib = 0; rib < 4; rib++)
        {
            c.Line(16 + (rib * 11), gy - 26, 17 + (rib * 10), gy - 6, body.Dark, 1);
        }

        c.Rect(8, gy - 4, 6, 4, StreetPalette.IronDark.Mid);
        c.Rect(50, gy - 4, 6, 4, StreetPalette.IronDark.Mid);
        // Scrap heaped above the rim.
        c.Ellipse(10, gy - 35, 22, 12, StreetPalette.Hex(0x6a5a4a));
        c.Ellipse(26, gy - 36, 26, 14, StreetPalette.Hex(0x5a5e66));
        StreetPaint.Blotch(c, 20, gy - 32, 6, 3, StreetPalette.Rust.Mid, r);
        c.Line(26, gy - 32, 34, gy - 38, StreetPalette.Rust.Mid, 1);
        c.Rect(46, gy - 38, 3, 9, StreetPalette.Wood.Mid);
        c.Rect(2, gy - 29, 60, 3, body.Light);
        Outline(c);
    }

    public static void RodRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 18, 34, 3, StreetPalette.Wood);
        StreetPaint.Cyl(c, 4, gy - 20, 3, 21, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 31, gy - 20, 3, 21, StreetPalette.WoodGrey);
        Color[] rods = [StreetPalette.Hex(0x3a2a20), StreetPalette.Hex(0x2a3a4a), StreetPalette.Hex(0x5a4a30), StreetPalette.Hex(0x1e1c22)];
        for (int i = 0; i < 5; i++)
        {
            int x = 9 + (i * 5);
            c.Line(x, gy - 18, x + 3 + (i % 2), gy - 44, rods[(i + s) % 4], 1);
            c.Rect(x - 1, gy - 26, 2, 4, StreetPalette.Hex(0x7a6a50));
        }

        c.Line(30, gy - 40, 28, gy - 28, StreetPalette.Hex(0xc8c8c0).WithAlpha(0.7f), 1);
        c.Rect(26, gy - 8, 8, 6, StreetRamp.Hex(0x7a6a4a).Mid);
        c.Rect(26, gy - 8, 8, 1, StreetPalette.Wood.Light);
        Outline(c);
    }

    public static void FishDryingLine(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 3, gy - 50, 4, 51, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 63, gy - 50, 4, 51, StreetPalette.WoodGrey);
        c.Rect(4, gy - 48, 62, 2, StreetPalette.Wood.Dark);
        c.Line(5, gy - 46, 65, gy - 46, StreetPalette.Hex(0xb8a888), 1);
        for (int i = 0; i < 7; i++)
        {
            int x = 9 + (i * 8);
            int len = 14 + ((i + s) % 3) * 3;
            Color skin = i % 2 == 0 ? StreetPalette.Hex(0xb0b4b8) : StreetPalette.Hex(0xc8a070);
            c.Line(x, gy - 46, x, gy - 44, StreetPalette.Hex(0xb8a888), 1);
            c.Polygon([new(x - 2, gy - 44), new(x + 2, gy - 44), new(x + 1, gy - 44 + len), new(x, gy - 44 + len + 3), new(x - 1, gy - 44 + len)], skin);
            c.Rect(x, gy - 42, 1, len - 2, skin.Highlighted(0.2f));
        }

        c.Rect(26, gy - 6, 18, 4, StreetPalette.Hex(0x4a4a50));
        c.Rect(28, gy - 8, 14, 2, StreetPalette.Hex(0x3a3a40));
        Outline(c);
    }

    public static void LifeRingPost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 8, gy - 52, 4, 53, StreetPalette.WoodGrey);
        c.Rect(4, gy - 52, 12, 2, StreetPalette.Wood.Dark);
        c.Ellipse(3, gy - 44, 14, 14, StreetPalette.Hex(0xe8e4dc));
        for (int i = 0; i < 4; i++)
        {
            double a = (i * Math.PI / 2) + 0.4;
            c.Rect(10 + (int)Math.Round(Math.Cos(a) * 5), gy - 37 + (int)Math.Round(Math.Sin(a) * 5), 3, 3, StreetPalette.RedLight);
        }

        for (int dy = -2; dy <= 2; dy++)
        {
            for (int dx = -2; dx <= 2; dx++)
            {
                if ((dx * dx) + (dy * dy) <= 5)
                {
                    c.Put(10 + dx, gy - 37 + dy, new Color(0, 0, 0, 0));
                }
            }
        }

        c.Line(16, gy - 36, 15, gy - 10, StreetPalette.Hex(0xb8a888), 1);
        c.Rect(13, gy - 12, 5, 3, StreetPalette.Hex(0xb8a888));
        Outline(c);
    }

    public static void RopeCoil(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color rope = StreetPalette.Hex(s % 2 == 0 ? 0xb8a070 : 0x8a8a7a);
        c.Ellipse(2, gy - 11, 22, 11, rope.Shadowed(0.3f));
        c.Ellipse(3, gy - 12, 20, 10, rope);
        c.Ellipse(8, gy - 9, 10, 5, rope.Shadowed(0.5f));
        for (int i = 0; i < 6; i++)
        {
            c.Line(4 + (i * 3), gy - 10, 6 + (i * 3), gy - 3, rope.Shadowed(0.25f), 1);
        }

        c.Line(22, gy - 5, 36, gy - 2, rope, 2);
        c.Line(30, gy - 4, 36, gy - 1, rope.Shadowed(0.3f), 1);
        Outline(c);
    }

    public static void ShutteredStall(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 2, gy - 52, 3, 53, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 59, gy - 52, 3, 53, StreetPalette.WoodGrey);
        Color awning = s % 3 == 0 ? StreetPalette.Hex(0x8a3a34) : s % 3 == 1 ? StreetPalette.Hex(0x3a6a5a) : StreetPalette.Hex(0xa89a70);
        c.Polygon([new(0, gy - 44), new(64, gy - 44), new(62, gy - 54), new(2, gy - 54)], awning);
        for (int i = 0; i < 8; i++)
        {
            c.Rect(2 + (i * 8), gy - 54, 4, 10, awning.Lightened(0.18f));
        }

        c.Rect(0, gy - 44, 64, 2, awning.Shadowed(0.4f));
        // A rolled shutter of slats covers the counter, padlocked at the foot.
        StreetPaint.Slab(c, 5, gy - 42, 54, 36, StreetRamp.Hex(0x6a6e72));
        for (int y = gy - 40; y < gy - 8; y += 3)
        {
            c.Rect(6, y, 52, 1, StreetPalette.Steel.Dark);
        }

        c.Rect(5, gy - 8, 54, 7, StreetPalette.Wood.Mid);
        c.Rect(30, gy - 10, 4, 4, StreetPalette.Hex(0xd8b21c));
        c.Rect(12, gy - 34, 16, 9, paper.WithAlpha(0.9f));
        Smudges(c, 14, gy - 33, 12, 3, StreetPalette.Soot, r);
        c.Line(12, gy - 25, 28, gy - 34, StreetPalette.RedLight, 1);
        Outline(c);
    }

    public static void ProduceRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int tier = 0; tier < 3; tier++)
        {
            int y = gy - 12 - (tier * 11);
            c.Polygon([new(2, y + 4), new(50, y + 4), new(48, y), new(4, y)], StreetPalette.Wood.Mid);
            c.Rect(2, y + 4, 48, 2, StreetPalette.Wood.Dark);
            // The crates stand empty or hold a last few spoiled fruit.
            for (int i = 0; i < 4; i++)
            {
                if ((i + tier + s) % 3 == 0)
                {
                    c.Ellipse(6 + (i * 11), y - 2, 5, 4, StreetPalette.Hex(0x5a4a30));
                    c.Ellipse(11 + (i * 11), y - 2, 4, 3, StreetPalette.Hex(0x4a5a30));
                }
            }
        }

        StreetPaint.Cyl(c, 2, gy - 36, 3, 37, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 46, gy - 36, 3, 37, StreetPalette.WoodGrey);
        c.Rect(18, gy - 43, 16, 7, paper);
        c.Line(18, gy - 36, 34, gy - 43, StreetPalette.Soot, 1);
        Outline(c);
    }

    public static void FamilyMinivan(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color paint = StreetPalette.CarPaints[s % StreetPalette.CarPaints.Length];
        StreetRamp body = StreetRamp.Of(paint);
        c.Polygon([new(2, gy - 6), new(4, gy - 24), new(14, gy - 32), new(70, gy - 32), new(88, gy - 24), new(98, gy - 18), new(98, gy - 6)], body.Mid);
        c.Polygon([new(4, gy - 24), new(14, gy - 32), new(70, gy - 32), new(70, gy - 29), new(8, gy - 29)], body.Light);
        c.Rect(2, gy - 8, 96, 3, body.Dark);
        for (int i = 0; i < 3; i++)
        {
            c.Polygon([new(16 + (i * 20), gy - 30), new(32 + (i * 20), gy - 30), new(34 + (i * 20), gy - 20), new(16 + (i * 20), gy - 20)], StreetPalette.Glass.Dark);
        }

        c.Polygon([new(76, gy - 30), new(86, gy - 24), new(92, gy - 20), new(76, gy - 20)], StreetPalette.Glass.Dark);
        c.Line(56, gy - 30, 56, gy - 8, body.Dark, 1);
        // Everything the family could tie down is lashed to the roof rack under a tarp.
        StreetPaint.Slab(c, 14, gy - 40, 54, 8, StreetRamp.Hex(s % 2 == 0 ? 0x4a6a9a : 0x7a8a5a));
        c.Rect(18, gy - 44, 20, 5, StreetPalette.Hex(0x7a5a38));
        c.Rect(42, gy - 43, 18, 4, StreetPalette.Hex(0x5a5a6a));
        for (int x = 20; x < 66; x += 12)
        {
            c.Line(x, gy - 40, x + 2, gy - 32, StreetPalette.Hex(0xb8a070), 1);
        }

        c.Rect(92, gy - 12, 5, 3, StreetPalette.Hex(0xe8d890));
        c.Rect(3, gy - 12, 3, 3, StreetPalette.RedLight);
        Wheel(c, 22, gy, 14);
        Wheel(c, 78, gy, 14);
        Outline(c);
    }

    public static void FlagHalfmast(PixelCanvas c, RandomNumberGenerator r, int s)
        => Centered(c, 24, 11, sheet => FlagBody(sheet, s));

    private static void FlagBody(PixelCanvas c, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 3, gy - 5, 8, 5, StreetPalette.Concrete);
        StreetPaint.Cyl(c, 6, gy - 86, 3, 82, StreetPalette.Steel);
        c.Ellipse(5, gy - 89, 5, 5, StreetPalette.Hex(0xd8b21c));
        // The flag hangs at half mast, limp and a little frayed.
        Color field = s % 3 == 0 ? StreetPalette.Hex(0x2a3a7a) : s % 3 == 1 ? StreetPalette.Hex(0x7a2a2a) : StreetPalette.Hex(0xc8c4b0);
        c.Polygon([new(9, gy - 66), new(23, gy - 63), new(22, gy - 40), new(16, gy - 36), new(9, gy - 40)], field);
        c.Rect(9, gy - 66, 13, 5, field.Lightened(0.15f));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(11, gy - 58 + (i * 5), 11 - i, 1, StreetPalette.Hex(0xe0dcd0).WithAlpha(0.8f));
        }

        c.Line(22, gy - 50, 21, gy - 45, StreetPalette.Soot, 1);
        Outline(c);
    }

    public static void KioskShuttered(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp shell = StreetRamp.Hex(s % 2 == 0 ? 0x3a5a7a : 0x6a3a3a);
        StreetPaint.Slab(c, 2, gy - 44, 50, 44, shell);
        c.Polygon([new(0, gy - 44), new(54, gy - 44), new(50, gy - 56), new(4, gy - 56)], shell.Dark);
        c.Rect(0, gy - 46, 54, 2, shell.Light);
        c.Rect(7, gy - 36, 40, 26, StreetPalette.Hex(0x7a7e82));
        for (int y = gy - 34; y < gy - 10; y += 3)
        {
            c.Rect(8, y, 38, 1, StreetPalette.Steel.Dark);
        }

        c.Rect(7, gy - 10, 40, 3, StreetPalette.Steel.Mid);
        c.Rect(36, gy - 12, 4, 3, tape);
        // The old magazine posters on the side are sun bleached and torn.
        for (int i = 0; i < 3; i++)
        {
            c.Rect(8 + (i * 13), gy - 54, 10, 6, StreetPalette.Hex(new[] { 0xc0b090, 0xa0b0b8, 0xb89a90 }[(i + s) % 3]));
        }

        c.Rect(2, gy - 4, 50, 4, StreetPalette.Concrete.Dark);
        Outline(c);
    }

    public static void ChargingPost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp shell = StreetRamp.Hex(s % 2 == 0 ? 0x4a8a6a : 0xd8d8d0);
        StreetPaint.Slab(c, 3, gy - 46, 14, 46, shell);
        c.Rect(5, gy - 42, 10, 12, StreetPalette.Soot);
        c.Rect(6, gy - 41, 8, 1, StreetPalette.Glass.Dark);
        c.Line(6, gy - 38, 12, gy - 33, StreetPalette.Glass.Light, 1);
        c.Rect(8, gy - 26, 4, 3, StreetPalette.RedLight);
        c.Rect(5, gy - 20, 10, 3, StreetPalette.IronDark.Mid);
        // The cable hangs unplugged from its holster and trails along the pavement.
        c.Line(16, gy - 36, 19, gy - 20, StreetPalette.Soot, 1);
        c.Line(19, gy - 20, 18, gy - 9, StreetPalette.Soot, 1);
        c.Rect(17, gy - 11, 3, 4, StreetPalette.IronDark.Light);
        c.Rect(3, gy - 4, 14, 4, StreetPalette.Concrete.Dark);
        Outline(c);
    }

    public static void InfoKiosk(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 3, gy - 60, 24, 60, StreetRamp.Hex(0x4a4c5a));
        c.Rect(5, gy - 56, 20, 26, StreetPalette.Soot);
        c.Rect(5, gy - 56, 20, 1, StreetPalette.Glass.Mid);
        // A cracked screen, dark since the power went, with the pale ghost of a map on it.
        c.Line(8, gy - 54, 22, gy - 34, StreetPalette.Glass.Glint, 1);
        c.Line(18, gy - 55, 12, gy - 40, StreetPalette.Glass.Light, 1);
        c.Rect(8, gy - 50, 6, 4, StreetPalette.Hex(0x2a3a3a));
        c.Rect(15, gy - 44, 7, 5, StreetPalette.Hex(0x2a3a3a));
        c.Ellipse(11, gy - 24, 8, 8, StreetPalette.Hex(0x2a2c36));
        c.Rect(14, gy - 22, 2, 4, StreetPalette.Hex(0x6a6e78));
        c.Rect(7, gy - 12, 16, 8, paper.WithAlpha(0.85f));
        Smudges(c, 8, gy - 11, 12, 2, StreetPalette.Soot, r);
        c.Rect(3, gy - 4, 24, 4, StreetPalette.Concrete.Dark);
        Outline(c);
    }

    public static void QuarantineBoard(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 6, gy - 28, 3, 29, StreetPalette.WoodGrey);
        StreetPaint.Cyl(c, 27, gy - 28, 3, 29, StreetPalette.WoodGrey);
        StreetPaint.Boards(c, 2, gy - 58, 32, 32, StreetPalette.Wood, r, true);
        // Notices pasted over one another, each a smear of print, and a strip of hazard tape across the lot.
        for (int i = 0; i < 5; i++)
        {
            int x = 4 + ((i * 7) % 20) + (s % 2);
            int y = gy - 56 + ((i * 11) % 20);
            c.Rect(x, y, 10, 12, i % 2 == 0 ? paper : paper.Shadowed(0.12f));
            Smudges(c, x + 1, y + 2, 7, 3, StreetPalette.Soot, r);
        }

        c.Rect(7, gy - 54, 4, 4, StreetPalette.RedLight);
        c.Line(2, gy - 36, 33, gy - 54, tape, 2);
        c.Line(2, gy - 52, 33, gy - 34, StreetPalette.Soot, 2);
        for (int x = 4; x < 32; x += 6)
        {
            c.Rect(x, gy - 40 - ((x - 2) * 18 / 31) + 4, 2, 2, StreetPalette.Soot);
        }

        Outline(c);
    }

    public static void QueueStanchions(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int[] posts = [4, 24, 44, 64];
        foreach (int x in posts)
        {
            StreetPaint.Cyl(c, x, gy - 20, 3, 21, StreetPalette.Steel);
            c.Ellipse(x - 1, gy - 22, 5, 4, StreetPalette.Steel.Light);
            c.Rect(x - 2, gy - 1, 7, 2, StreetPalette.Steel.Dark);
        }

        for (int i = 0; i < 3; i++)
        {
            int x0 = posts[i] + 3;
            int x1 = posts[i + 1];
            Color belt = i == 1 ? tape : StreetPalette.RedLight;
            int sag = i == 1 ? 6 : 2 + (s % 3);
            c.Line(x0, gy - 18, (x0 + x1) / 2, gy - 18 + sag, belt, 1);
            c.Line((x0 + x1) / 2, gy - 18 + sag, x1, gy - 18, belt, 1);
            c.Line(x0, gy - 17, (x0 + x1) / 2, gy - 17 + sag, belt.Shadowed(0.3f), 1);
            c.Line((x0 + x1) / 2, gy - 17 + sag, x1, gy - 17, belt.Shadowed(0.3f), 1);
        }

        Outline(c);
    }

    public static void WaterStation(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 20, 54, 4, StreetPalette.Wood);
        c.Rect(5, gy - 16, 3, 16, StreetPalette.WoodDark.Mid);
        c.Rect(50, gy - 16, 3, 16, StreetPalette.WoodDark.Mid);
        c.Rect(8, gy - 7, 42, 2, StreetPalette.WoodDark.Dark);
        Color jug = StreetPalette.Hex(0x7aa0c8).WithAlpha(0.9f);
        for (int i = 0; i < 4; i++)
        {
            int x = 6 + (i * 8);
            c.Rect(x, gy - 34, 7, 14, (i + s) % 3 == 0 ? StreetPalette.Hex(0xc8dcec) : jug);
            c.Rect(x + 2, gy - 37, 3, 3, StreetPalette.Hex(0x3a6aa8));
            c.Rect(x + 1, gy - 32, 1, 10, StreetPalette.Hex(0xe8f0f8).WithAlpha(0.8f));
            c.Rect(x, gy - 27, 7, 1, jug.Shadowed(0.3f));
        }

        for (int i = 0; i < 4; i++)
        {
            StreetPaint.Cyl(c, 40 + (i * 4), gy - 13, 4, 6, StreetRamp.Hex(0xe0e0d8));
        }

        c.Rect(36, gy - 38, 18, 12, StreetPalette.Hex(0x3a6aa8));
        c.Rect(37, gy - 37, 16, 10, StreetPalette.Hex(0xe0e4e8));
        c.Rect(43, gy - 36, 4, 8, StreetPalette.Hex(0x3a6aa8));
        c.Rect(39, gy - 32, 12, 2, StreetPalette.Hex(0x3a6aa8));
        Outline(c);
    }
}
