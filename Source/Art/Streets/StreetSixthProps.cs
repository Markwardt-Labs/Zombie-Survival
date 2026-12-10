namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the fifth round street props for the thinner districts: suburban yards, decontamination and oxygen gear, army posts and vehicles, industrial tanks and belts, harbour gear and Old Town yard pieces.</summary>
internal static partial class StreetSixthProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["playhouse"] = Playhouse,
        ["hedge_row"] = HedgeRow,
        ["rv_camper"] = RvCamper,
        ["birdbath"] = Birdbath,
        ["hazmat_tent"] = HazmatTent,
        ["oxygen_tanks"] = OxygenTanks,
        ["hospital_pylon"] = HospitalSign,
        ["watch_tower"] = WatchTower,
        ["hesco_wall"] = HescoWall,
        ["scout_car"] = ArmyJeep,
        ["mg_nest"] = MgNest,
        ["searchlight_tower"] = SearchlightTower,
        ["oil_tank"] = OilTank,
        ["conveyor_belt"] = ConveyorBelt,
        ["steel_beams"] = SteelBeams,
        ["dump_truck"] = DumpTruck,
        ["chemical_totes"] = ChemicalTotes,
        ["crab_pot_tower"] = CrabPotTower,
        ["tarped_boat"] = TarpedBoat,
        ["harbor_beacon"] = HarborBeacon,
        ["fish_rack"] = FishRack,
        ["hitching_post"] = HitchingPost,
        ["broken_column"] = BrokenColumn,
        ["iron_arch"] = IronArch,
        ["flower_cart"] = FlowerCart,
        ["burn_mark"] = BurnMark,
        ["glass_shards"] = GlassShards,
        ["paper_litter"] = PaperLitter,
        ["leaf_drift"] = LeafDrift,
        ["acid_pool"] = AcidPool,
        ["drag_blood"] = DragBlood,
        ["rubble_scatter"] = RubbleScatter,
        ["rail_signal_dead"] = RailSignalDead,
        ["valve_manifold"] = ValveManifold,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    private static readonly int[] houseColors = [0xb8a47a, 0x7a9a8a, 0xa8685a, 0x8a96b0];

    public static void Playhouse(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wall = StreetRamp.Hex(houseColors[s % houseColors.Length]);
        StreetRamp roof = StreetRamp.Hex(s % 2 == 0 ? 0xa8483a : 0x3a6a9a);
        StreetPaint.Slab(c, 5, gy - 22, 34, 22, wall);
        for (int y = gy - 20; y < gy - 2; y += 4)
        {
            c.Rect(6, y, 32, 1, wall.Dark);
        }

        c.Polygon([new(1, gy - 21), new(22, gy - 38), new(43, gy - 21)], roof.Mid);
        c.Polygon([new(1, gy - 21), new(22, gy - 38), new(22, gy - 21)], roof.Light);
        c.Rect(1, gy - 22, 42, 2, roof.Dark);
        c.Rect(17, gy - 17, 10, 17, StreetPalette.WoodDark.Mid);
        c.Rect(18, gy - 16, 8, 15, StreetPalette.Wood.Mid);
        c.Set(24, gy - 8, StreetPalette.Hex(0xe0c060));
        c.Rect(8, gy - 16, 6, 6, StreetPalette.Glass.Dark);
        c.Rect(9, gy - 15, 4, 4, StreetPalette.Glass.Mid);
        c.Rect(30, gy - 16, 6, 6, StreetPalette.Glass.Dark);
        c.Rect(31, gy - 15, 4, 4, StreetPalette.Glass.Mid);
        c.Line(31, gy - 11, 35, gy - 15, StreetPalette.Glass.Glint, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void HedgeRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp leaf = StreetRamp.Hex(s == 2 ? 0x5a6a3a : 0x3e6a3a);
        c.Rect(4, gy - 18, 72, 16, leaf.Dark);
        c.Rect(2, gy - 3, 76, 3, StreetPalette.WoodDark.Mid);
        c.Rect(2, gy - 3, 76, 1, StreetPalette.WoodDark.Light);

        // Once clipped square, now shooting out of shape: masses of leaves along the top and a lower row in front.
        for (int x = 10; x <= 68; x += 11)
        {
            StreetFoliage.Lump(c, r, x + r.RandiRange(-2, 2), gy - 17 + r.RandiRange(-2, 2), 9, 8, leaf);
        }

        for (int x = 9; x <= 72; x += 9)
        {
            StreetFoliage.Lump(c, r, x + r.RandiRange(-1, 1), gy - 9, 7, 6, leaf);
        }

        // A bare patch where it died back.
        int bare = r.RandiRange(14, 58);
        c.Rect(bare + 1, gy - 14, 6, 8, leaf.Deep);
        c.Line(bare + 3, gy - 3, bare + 1, gy - 15, StreetPalette.BarkDead.Mid, 1);
        c.Line(bare + 3, gy - 8, bare + 8, gy - 16, StreetPalette.BarkDead.Light, 1);
        c.Line(bare + 2, gy - 6, bare - 2, gy - 11, StreetPalette.BarkDead.Mid, 1);
        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void RvCamper(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Of(s % 3 == 0 ? StreetPalette.Hex(0xd8d2bc) : s % 3 == 1 ? StreetPalette.Hex(0xc8d0c8) : StreetPalette.Hex(0xd8c8a0));
        StreetRamp stripe = StreetRamp.Of(StreetPalette.CarPaints[(s * 3) % StreetPalette.CarPaints.Length]);
        c.Rect(4, gy - 46, 94, 38, body.Dark);
        c.Rect(5, gy - 46, 92, 36, body.Mid);
        c.Rect(5, gy - 46, 92, 2, body.Light);
        c.Polygon([new(98, gy - 40), new(116, gy - 34), new(122, gy - 22), new(122, gy - 9), new(98, gy - 9)], body.Mid);
        c.Polygon([new(100, gy - 38), new(114, gy - 33), new(118, gy - 25), new(100, gy - 25)], StreetPalette.Glass.Mid);
        c.Line(102, gy - 36, 112, gy - 32, StreetPalette.Glass.Glint, 1);
        c.Rect(5, gy - 28, 117, 4, stripe.Mid);
        c.Rect(5, gy - 28, 117, 1, stripe.Light);
        c.Rect(5, gy - 24, 117, 1, stripe.Dark);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(14 + (i * 22), gy - 40, 16, 10, StreetPalette.Glass.Dark);
            c.Rect(15 + (i * 22), gy - 39, 14, 8, StreetPalette.Glass.Mid);
            c.Rect(15 + (i * 22), gy - 39, 5, 1, StreetPalette.Glass.Glint);
        }

        c.Rect(80, gy - 22, 12, 14, body.Dark);
        c.Rect(81, gy - 21, 10, 13, StreetPalette.WoodGrey.Mid);
        c.Rect(36, gy - 52, 18, 6, StreetPalette.Steel.Mid);
        c.Rect(36, gy - 52, 18, 1, StreetPalette.Steel.Light);
        StreetPaint.Slab(c, 8, gy - 12, 112, 4, StreetPalette.IronDark);
        c.Line(5, gy - 44, 5, gy - 12, StreetPalette.Steel.Mid, 1);
        c.Rect(8, gy - 26, 4, 3, StreetPalette.RedLight);
        Wheel(c, 24, gy, 14);
        Wheel(c, 44, gy, 14);
        Wheel(c, 106, gy, 14);
        c.Outline(StreetPalette.Outline);
    }

    public static void Birdbath(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(0x9a9a94);
        StreetPaint.Slab(c, 3, gy - 4, 10, 4, stone);
        StreetPaint.Cyl(c, 6, gy - 16, 4, 12, stone);
        c.Ellipse(0, gy - 22, 16, 8, stone.Dark);
        c.Ellipse(1, gy - 22, 14, 6, stone.Light);
        c.Ellipse(3, gy - 21, 10, 4, s == 1 ? StreetPalette.Soot : StreetPalette.Glass.Mid);
        c.Set(6, gy - 20, StreetPalette.Glass.Glint);
        if (s == 2)
        {
            c.Rect(5, gy - 26, 5, 3, StreetPalette.Hex(0x3a3436));
            c.Rect(9, gy - 27, 2, 2, StreetPalette.Hex(0x3a3436));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void HazmatTent(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp plastic = StreetRamp.Hex(s % 2 == 0 ? 0xdcdcd0 : 0xe0d070);
        c.Polygon([new(3, gy - 2), new(8, gy - 32), new(22, gy - 48), new(62, gy - 48), new(76, gy - 32), new(81, gy - 2)], plastic.Dark);
        c.Polygon([new(5, gy - 2), new(10, gy - 31), new(23, gy - 46), new(60, gy - 46), new(73, gy - 31), new(78, gy - 2)], plastic.Mid);
        c.Polygon([new(10, gy - 31), new(23, gy - 46), new(40, gy - 46), new(38, gy - 4), new(8, gy - 4)], plastic.Light);
        for (int x = 14; x < 74; x += 16)
        {
            c.Line(x, gy - 4, x + 2, gy - 44, plastic.Dark, 1);
        }

        c.Rect(32, gy - 26, 20, gy - 5 - (gy - 26), StreetPalette.Hex(0x22262a));
        c.Rect(32, gy - 26, 9, 21, StreetPalette.Hex(0xc8c8bc));
        c.Rect(43, gy - 26, 9, 21, StreetPalette.Hex(0xb8b8ac));
        c.Rect(41, gy - 26, 2, 21, StreetPalette.Hex(0x22262a));
        Color hazard = StreetPalette.Hex(0xd8a020);
        c.Ellipse(36, gy - 42, 12, 12, hazard);
        c.Ellipse(38, gy - 40, 8, 8, plastic.Mid);
        c.Ellipse(40, gy - 38, 4, 4, hazard);
        c.Rect(41, gy - 43, 2, 14, hazard);
        for (int i = 0; i < 5; i++)
        {
            c.Rect(8 + (i * 3), gy - 3, 2, 2, hazard);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void OxygenTanks(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp tank = StreetRamp.Hex(s == 1 ? 0x3a6aa0 : 0x3a8a58);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 7);
            int top = gy - 28 - (i % 2 == 0 ? 0 : 3);
            StreetPaint.Cyl(c, x, top, 6, gy - top, tank);
            c.Rect(x + 1, top - 2, 4, 2, StreetPalette.Steel.Mid);
            c.Rect(x + 2, top - 4, 2, 2, StreetPalette.Steel.Light);
            c.Rect(x, top + 5, 6, 1, StreetPalette.Hex(0xe8e4d8));
        }

        c.Rect(1, gy - 12, 32, 2, StreetPalette.Steel.Dark);
        c.Rect(1, gy - 12, 32, 1, StreetPalette.Steel.Light);
        c.Rect(0, gy - 2, 34, 2, StreetPalette.IronDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void HospitalSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 11, 22, 4, gy - 22, StreetPalette.Steel);
        StreetPaint.Slab(c, 8, gy - 4, 10, 4, StreetPalette.Concrete);
        StreetRamp panel = StreetRamp.Hex(0x2f5fa0);
        StreetPaint.Slab(c, 2, 2, 22, 22, panel);
        c.Frame(3, 3, 20, 20, StreetPalette.Hex(0xe8e8e0));
        PixelText.Draw(c, "H", 9, 7, StreetPalette.Hex(0xf0f0e8), 2);
        if (s == 1)
        {
            c.Line(4, 20, 22, 6, StreetPalette.Hex(0x1c3a66), 1);
        }

        c.Rect(7, 26, 12, 6, StreetPalette.Hex(0xc8c8bc));
        c.Rect(12, 27, 2, 4, StreetPalette.Hex(0xb83a34));
        c.Rect(10, 29, 6, 2, StreetPalette.Hex(0xb83a34));
        c.Outline(StreetPalette.Outline);
    }

    public static void WatchTower(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetPalette.WoodGrey;
        StreetPaint.Stroke(c, 5, gy, 9, 40, 3, wood);
        StreetPaint.Stroke(c, 35, gy, 31, 40, 3, wood);
        StreetPaint.Stroke(c, 9, gy - 8, 31, gy - 40, 1, wood);
        StreetPaint.Stroke(c, 31, gy - 8, 9, gy - 40, 1, wood);
        StreetPaint.Stroke(c, 8, gy - 44, 32, gy - 70, 1, wood);
        StreetPaint.Stroke(c, 32, gy - 44, 8, gy - 70, 1, wood);
        StreetPaint.Slab(c, 4, 30, 32, 4, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 6, 18, 28, 14, StreetRamp.Hex(0x5a6a48));
        c.Rect(9, 21, 22, 5, StreetPalette.Soot);
        c.Rect(9, 21, 22, 1, StreetPalette.Glass.Dark);
        StreetPaint.Slab(c, 2, 14, 36, 5, StreetRamp.Hex(0x4a5a3a));
        c.Polygon([new(4, 14), new(20, 6), new(36, 14)], StreetPalette.IronDark.Mid);
        c.Rect(12, 2, 3, 6, StreetPalette.Steel.Mid);
        c.Rect(11, 1, 5, 3, StreetPalette.Hex(0x3a3c44));
        for (int y = 34; y < gy - 2; y += 18)
        {
            c.Rect(7, y, 26, 2, wood.Dark);
        }

        StreetPaint.Slab(c, 2, gy - 4, 36, 4, StreetRamp.Hex(0x7a7a70));
        c.Outline(StreetPalette.Outline);
    }

    public static void HescoWall(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp fabric = StreetRamp.Hex(s % 2 == 0 ? 0xa89a70 : 0x8a8a6a);
        for (int row = 0; row < 2; row++)
        {
            int count = row == 0 ? 3 : 2;
            for (int i = 0; i < count; i++)
            {
                int x = row == 0 ? 1 + (i * 23) : 12 + (i * 23);
                int y = gy - 17 - (row * 15);
                StreetPaint.Slab(c, x, y, 22, 16, fabric);
                for (int k = 0; k < 14; k++)
                {
                    c.Set(x + 2 + r.RandiRange(0, 17), y + 2 + r.RandiRange(0, 11), r.Randf() < 0.5f ? fabric.Dark : fabric.Light);
                }

                for (int k = 3; k < 22; k += 4)
                {
                    c.Rect(x + k, y, 1, 16, StreetPalette.Steel.Dark);
                }

                c.Rect(x, y + 7, 22, 1, StreetPalette.Steel.Dark);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void ArmyJeep(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp olive = StreetRamp.Hex(s % 3 == 0 ? 0x5a6a3e : s % 3 == 1 ? 0x7a7a58 : 0x6a6e5a);
        c.Rect(4, gy - 24, 82, 16, olive.Dark);
        c.Rect(5, gy - 24, 80, 15, olive.Mid);
        c.Rect(5, gy - 24, 80, 2, olive.Light);
        c.Rect(54, gy - 32, 4, 9, olive.Dark);
        c.Polygon([new(56, gy - 32), new(60, gy - 32), new(70, gy - 24), new(56, gy - 24)], StreetPalette.Glass.Dark);
        c.Rect(58, gy - 31, 3, 6, StreetPalette.Glass.Mid);
        c.Rect(14, gy - 32, 28, 9, olive.Mid);
        c.Rect(14, gy - 32, 28, 1, olive.Light);
        c.Rect(16, gy - 30, 24, 6, olive.Dark);
        c.Rect(18, gy - 29, 6, 4, StreetPalette.Hex(0x8a7a5e));
        c.Rect(28, gy - 29, 6, 4, StreetPalette.Hex(0x8a7a5e));
        c.Rect(84, gy - 18, 4, 5, StreetPalette.Steel.Mid);
        c.Rect(84, gy - 18, 1, 5, StreetPalette.Hex(0xd8d4b0));
        c.Rect(2, gy - 14, 84, 5, StreetPalette.IronDark.Mid);
        c.Rect(36, gy - 20, 7, 7, StreetPalette.Hex(0xd8d4c8));
        c.Set(39, gy - 17, olive.Dark);
        c.Rect(8, gy - 20, 8, 5, olive.Dark);
        Wheel(c, 20, gy, 15);
        Wheel(c, 68, gy, 15);
        c.Outline(StreetPalette.Outline);
    }

    public static void MgNest(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp bag = StreetRamp.Hex(0x9a8a62);
        for (int row = 0; row < 3; row++)
        {
            int inset = row * 4;
            for (int x = 1 + inset; x < 55 - inset; x += 9)
            {
                int w = Math.Min(10, 55 - inset - x);
                StreetPaint.Slab(c, x + (row % 2 * 4), gy - 9 - (row * 7), w, 8, bag);
            }
        }

        c.Rect(18, gy - 28, 20, 2, StreetPalette.IronDark.Mid);
        c.Rect(36, gy - 27, 20, 1, StreetPalette.IronDark.Deep);
        c.Rect(14, gy - 26, 12, 5, StreetPalette.IronDark.Dark);
        c.Rect(14, gy - 26, 12, 1, StreetPalette.Iron.Light);
        StreetPaint.Stroke(c, 24, gy - 22, 20, gy - 16, 1, StreetPalette.Steel);
        StreetPaint.Stroke(c, 28, gy - 22, 34, gy - 16, 1, StreetPalette.Steel);
        c.Rect(46, gy - 30, 2, 6, StreetPalette.Hex(0xb8a050));
        c.Outline(StreetPalette.Outline);
    }

    public static void SearchlightTower(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Stroke(c, 5, gy, 9, 26, 2, StreetPalette.Iron);
        StreetPaint.Stroke(c, 17, gy, 13, 26, 2, StreetPalette.Iron);
        for (int y = 30; y < gy - 4; y += 10)
        {
            c.Line(8, y, 14, Math.Min(y + 10, gy - 4), StreetPalette.Iron.Dark, 1);
            c.Line(14, y, 8, Math.Min(y + 10, gy - 4), StreetPalette.Iron.Dark, 1);
        }

        StreetPaint.Slab(c, 3, gy - 4, 16, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 4, 22, 14, 6, StreetPalette.IronDark);
        c.Ellipse(6, 4, 18, 20, StreetPalette.IronDark.Dark);
        c.Ellipse(8, 6, 14, 16, StreetPalette.IronDark.Mid);
        c.Ellipse(11, 9, 9, 10, StreetPalette.Glow);
        c.Ellipse(13, 11, 4, 5, StreetPalette.Hex(0x9a9484));
        c.Rect(20, 8, 8, 3, StreetPalette.IronDark.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void OilTank(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetRamp.Hex(s == 0 ? 0x8a8e8a : s == 1 ? 0x9a7a52 : 0x7a8a96);
        StreetPaint.HCyl(c, 4, gy - 38, 92, 28, steel);
        c.Ellipse(1, gy - 38, 8, 28, steel.Dark);
        c.Ellipse(91, gy - 38, 8, 28, steel.Dark);
        for (int x = 18; x < 90; x += 24)
        {
            c.Rect(x, gy - 38, 2, 28, steel.Dark);
        }

        StreetPaint.Slab(c, 14, gy - 12, 12, 12, StreetPalette.Concrete);
        StreetPaint.Slab(c, 74, gy - 12, 12, 12, StreetPalette.Concrete);
        c.Rect(46, gy - 44, 10, 6, steel.Dark);
        c.Rect(47, gy - 46, 8, 3, StreetPalette.Steel.Mid);
        c.Rect(34, gy - 30, 32, 8, StreetPalette.Hex(0xd8a020));
        PixelText.Draw(c, "OIL", 41, gy - 29, StreetPalette.Soot, 1);
        StreetPaint.Blotch(c, 24, gy - 24, 10, 6, StreetPalette.Rust.Mid, r, 1.1f);
        StreetPaint.Blotch(c, 78, gy - 20, 8, 5, StreetPalette.RustDeep.Mid, r, 1.1f);
        c.Line(88, gy - 12, 88, gy - 36, StreetPalette.Iron.Mid, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void ConveyorBelt(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Poly(c, [new(6, gy - 12), new(104, gy - 34)], 5, StreetPalette.IronDark);
        c.Polygon([new(6, gy - 14), new(104, gy - 36), new(104, gy - 32), new(6, gy - 10)], StreetPalette.Rubber.Mid);
        for (int x = 14; x < 100; x += 8)
        {
            int y = gy - 12 - ((x - 6) * 22 / 98);
            c.Rect(x, y - 3, 1, 4, StreetPalette.Rubber.Light);
        }

        foreach (int x in new[] { 10, 40, 72, 100 })
        {
            int y = gy - 10 - ((x - 6) * 22 / 98);
            StreetPaint.Slab(c, x - 1, y + 2, 4, gy - y - 2, StreetPalette.Iron);
        }

        for (int i = 0; i < 12; i++)
        {
            int x = 24 + (i * 6);
            int y = gy - 15 - ((x - 6) * 22 / 98) - r.RandiRange(0, 3);
            c.Rect(x, y, 5, 3, i % 3 == 0 ? StreetPalette.Concrete.Light : StreetPalette.Concrete.Mid);
        }

        StreetPaint.Disc(c, 2, gy - 18, 10, 10, StreetPalette.Steel);
        StreetPaint.Disc(c, 100, gy - 40, 10, 10, StreetPalette.Steel);
        StreetPaint.Poly(c, [new(110, gy), new(100, gy - 8), new(94, gy - 2)], 2, StreetPalette.Concrete);
        c.Outline(StreetPalette.Outline);
    }

    public static void SteelBeams(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetRamp.Hex(s == 0 ? 0x8a4c30 : s == 1 ? 0x6a727a : 0xa86a30);
        for (int row = 0; row < 3; row++)
        {
            int y = gy - 8 - (row * 7);
            int x = 2 + (row * 2) + (r.RandiRange(0, 2));
            int w = 86 - (row * 4) - r.RandiRange(0, 6);
            c.Rect(x, y, w, 7, steel.Dark);
            c.Rect(x, y, w, 2, steel.Light);
            c.Rect(x, y + 5, w, 2, steel.Deep);
            c.Rect(x, y + 3, w, 1, steel.Mid);
        }

        c.Rect(6, gy - 3, 8, 3, StreetPalette.WoodDark.Mid);
        c.Rect(70, gy - 3, 8, 3, StreetPalette.WoodDark.Mid);
        c.Rect(30, gy - 29, 2, 22, StreetPalette.Hex(0xd8a020));
        c.Outline(StreetPalette.Outline);
    }

    public static void DumpTruck(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp paint = StreetRamp.Hex(s % 3 == 0 ? 0xd8a020 : s % 3 == 1 ? 0xc8602a : 0x4a7a50);
        c.Polygon([new(2, gy - 22), new(96, gy - 22), new(96, gy - 44), new(74, gy - 56), new(2, gy - 52)], paint.Dark);
        c.Polygon([new(3, gy - 23), new(95, gy - 23), new(95, gy - 43), new(74, gy - 54), new(3, gy - 50)], paint.Mid);
        c.Rect(3, gy - 50, 91, 2, paint.Light);
        for (int x = 14; x < 92; x += 16)
        {
            c.Rect(x, gy - 48, 1, 24, paint.Dark);
        }

        for (int i = 0; i < 16; i++)
        {
            c.Set(r.RandiRange(5, 90), r.RandiRange(gy - 48, gy - 26), StreetPalette.Rust.Mid);
        }

        c.Rect(100, gy - 40, 26, 30, paint.Mid);
        c.Rect(100, gy - 40, 26, 2, paint.Light);
        c.Rect(112, gy - 36, 12, 12, StreetPalette.Glass.Dark);
        c.Rect(113, gy - 35, 10, 10, StreetPalette.Glass.Mid);
        c.Line(114, gy - 28, 120, gy - 34, StreetPalette.Glass.Glint, 1);
        c.Rect(98, gy - 26, 4, 14, StreetPalette.IronDark.Mid);
        c.Rect(122, gy - 24, 12, 6, StreetPalette.IronDark.Mid);
        c.Rect(2, gy - 22, 126, 8, StreetPalette.IronDark.Dark);
        Wheel(c, 20, gy, 18);
        Wheel(c, 42, gy, 18);
        Wheel(c, 112, gy, 18);
        c.Outline(StreetPalette.Outline);
    }

    public static void ChemicalTotes(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 28);
            int h = i == 0 ? 36 : 28;
            StreetPaint.Slab(c, x, gy - h, 26, h, StreetRamp.Hex(0xb4b8b0));
            c.Rect(x + 3, gy - h + 3, 20, h - 10, StreetRamp.Hex(i == 0 ? 0xe0e0d4 : 0xd4d8c0).Mid);
            for (int k = x + 3; k < x + 24; k += 5)
            {
                c.Rect(k, gy - h, 1, h, StreetPalette.Steel.Dark);
            }

            for (int k = gy - h + 6; k < gy - 6; k += 7)
            {
                c.Rect(x, k, 26, 1, StreetPalette.Steel.Dark);
            }

            c.Rect(x + 8, gy - h - 3, 8, 3, StreetPalette.Hex(i == 0 ? 0x3a3c44 : 0x3a6a9a));
            c.Rect(x + 6, gy - 6, 14, 2, StreetPalette.WoodDark.Mid);
        }

        c.Rect(8, gy - 24, 8, 8, StreetPalette.Hex(0xd8a020));
        c.Line(10, gy - 22, 14, gy - 18, StreetPalette.Soot, 1);
        c.Line(14, gy - 22, 10, gy - 18, StreetPalette.Soot, 1);
        StreetPaint.Blotch(c, 40, gy - 14, 6, 8, StreetPalette.Hex(0x6a8a3a), r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void CrabPotTower(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wire = StreetRamp.Hex(0x7a8070);
        for (int row = 0; row < 3; row++)
        {
            int count = 3 - row;
            for (int i = 0; i < count; i++)
            {
                int x = 2 + (row * 7) + (i * 14);
                int y = gy - 14 - (row * 12);
                c.Rect(x, y, 13, 12, wire.Dark);
                c.Rect(x + 1, y + 1, 11, 10, StreetPalette.Soot);
                for (int k = x + 2; k < x + 12; k += 3)
                {
                    c.Rect(k, y, 1, 12, wire.Light);
                }

                for (int k = y + 3; k < y + 11; k += 3)
                {
                    c.Rect(x, k, 13, 1, wire.Mid);
                }
            }
        }

        StreetRamp buoy = StreetRamp.Of(StreetPalette.CarPaints[s % StreetPalette.CarPaints.Length]);
        c.Ellipse(30, gy - 20, 8, 8, buoy.Dark);
        c.Ellipse(30, gy - 20, 7, 7, buoy.Mid);
        c.Set(32, gy - 18, buoy.Glint);
        c.Line(34, gy - 12, 38, gy - 3, StreetPalette.Cloth.Dark, 1);
        c.Rect(1, gy - 2, 42, 2, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void TarpedBoat(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp tarp = StreetRamp.Hex(s % 2 == 0 ? 0x3a6a9a : 0xd8d4c8);
        c.Polygon([new(2, gy - 24), new(20, gy - 36), new(70, gy - 40), new(98, gy - 26), new(86, gy - 12), new(8, gy - 12)], tarp.Dark);
        c.Polygon([new(4, gy - 24), new(21, gy - 34), new(70, gy - 38), new(95, gy - 26), new(84, gy - 14), new(9, gy - 14)], tarp.Mid);
        c.Polygon([new(21, gy - 34), new(70, gy - 38), new(60, gy - 28), new(14, gy - 24)], tarp.Light);
        for (int x = 18; x < 90; x += 14)
        {
            c.Line(x, gy - 36, x - 6, gy - 14, tarp.Dark, 1);
        }

        c.Line(8, gy - 20, 94, gy - 22, StreetPalette.Cloth.Dark, 1);
        for (int i = 0; i < 3; i++)
        {
            StreetPaint.Slab(c, 14 + (i * 30), gy - 12, 6, 12, StreetPalette.Iron);
        }

        c.Rect(10, gy - 4, 82, 3, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void HarborBeacon(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Polygon([new(6, gy), new(18, gy), new(15, 36), new(9, 36)], StreetPalette.Hex(0xd8d4c4));
        for (int i = 0; i < 4; i++)
        {
            int y = gy - 6 - (i * 15);
            int inset = (gy - y) * 3 / (gy - 36);
            c.Rect(6 + inset, y - 5, 12 - (inset * 2), 6, i % 2 == 0 ? StreetPalette.Hex(0xb8483a) : StreetPalette.Hex(0xd8d4c4));
        }

        c.Rect(9, 33, 6, 3, StreetPalette.Hex(0xd8d4c4));
        c.Rect(9, 36, 6, 1, StreetPalette.Hex(0x8a8678));
        StreetPaint.Slab(c, 5, 30, 14, 3, StreetPalette.IronDark);
        c.Rect(7, 18, 10, 12, StreetPalette.Glass.Dark);
        c.Rect(8, 19, 8, 10, StreetPalette.Glass.Mid);
        c.Rect(11, 19, 2, 10, StreetPalette.IronDark.Mid);
        c.Polygon([new(5, 18), new(12, 10), new(19, 18)], StreetPalette.IronDark.Mid);
        c.Rect(11, 5, 2, 6, StreetPalette.Steel.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void FishRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0x7a5c3c);
        for (int x = 4; x <= 58; x += 27)
        {
            StreetPaint.Stroke(c, x, gy, x + 6, 6, 2, wood);
            StreetPaint.Stroke(c, x + 12, gy, x + 6, 6, 2, wood);
        }

        StreetPaint.Stroke(c, 10, 8, 66, 8, 2, wood);
        for (int i = 0; i < 7; i++)
        {
            int x = 14 + (i * 7);
            int len = r.RandiRange(10, 18);
            c.Line(x, 10, x, 11, StreetPalette.Cloth.Dark, 1);
            StreetRamp fish = StreetRamp.Hex(i % 3 == 0 ? 0xa8aa9a : 0x8a9aa6);
            c.Rect(x - 1, 11, 4, len, fish.Mid);
            c.Rect(x - 1, 11, 1, len, fish.Light);
            c.Rect(x + 2, 11, 1, len, fish.Dark);
            c.Set(x, 13, StreetPalette.Soot);
        }

        c.Rect(2, gy - 2, 66, 2, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void HitchingPost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0x6a4a32);
        StreetPaint.Slab(c, 3, gy - 20, 5, 20, wood);
        StreetPaint.Slab(c, 42, gy - 20, 5, 20, wood);
        c.Rect(2, gy - 22, 7, 2, StreetPalette.Steel.Mid);
        c.Rect(41, gy - 22, 7, 2, StreetPalette.Steel.Mid);
        StreetPaint.Slab(c, 3, gy - 16, 44, 4, wood);
        c.Rect(24, gy - 12, 3, 3, StreetPalette.Steel.Mid);
        c.Rect(25, gy - 11, 1, 1, StreetPalette.Soot);
        if (s == 1)
        {
            c.Line(30, gy - 12, 38, gy - 4, StreetPalette.Cloth.Dark, 1);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void BrokenColumn(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(0xa8a496);
        StreetPaint.Slab(c, 1, gy - 7, 24, 7, stone);
        StreetPaint.Cyl(c, 4, 12 + (s * 6), 18, gy - 8 - 12 - (s * 6), stone);
        for (int y = 24; y < gy - 8; y += 9)
        {
            c.Rect(4, y, 18, 1, stone.Deep);
        }

        c.Polygon([new(4, 12 + (s * 6)), new(9, 7 + (s * 6)), new(13, 12 + (s * 6)), new(17, 8 + (s * 6)), new(22, 12 + (s * 6))], stone.Light);
        c.Rect(18, gy - 12, 6, 4, stone.Dark);
        c.Rect(2, gy - 9, 4, 3, stone.Mid);
        StreetPaint.Blotch(c, 12, 30, 6, 10, StreetPalette.Leaf.Dark, r, 1.2f);
        c.Outline(StreetPalette.Outline);
    }

    public static void IronArch(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Hex(0x9a968a);
        StreetPaint.Slab(c, 2, gy - 52, 12, 52, stone);
        StreetPaint.Slab(c, 70, gy - 52, 12, 52, stone);
        StreetPaint.Slab(c, 0, gy - 56, 16, 5, stone);
        StreetPaint.Slab(c, 68, gy - 56, 16, 5, stone);
        StreetRamp iron = StreetPalette.IronDark;
        for (int x = 15; x < 70; x += 5)
        {
            c.Rect(x, gy - 40, 2, 38, iron.Mid);
            c.Set(x, gy - 41, iron.Light);
        }

        c.Rect(15, gy - 18, 54, 2, iron.Mid);
        c.Rect(15, gy - 36, 54, 2, iron.Mid);
        for (int x = 0; x < 54; x++)
        {
            float t = (x / 53f * 2f) - 1f;
            int y = gy - 44 - (int)(12f * (1f - (t * t)));
            c.Rect(15 + x, y, 1, 3, iron.Mid);
            c.Set(15 + x, y, iron.Light);
        }

        c.Ellipse(38, gy - 58, 8, 8, iron.Dark);
        c.Ellipse(40, gy - 56, 4, 4, StreetPalette.Hex(0x9a8a50));
        if (s == 2)
        {
            c.Line(30, gy - 36, 52, gy - 18, StreetPalette.Rust.Mid, 2);
        }

        StreetPaint.Blotch(c, 8, gy - 20, 4, 14, StreetPalette.Leaf.Dark, r, 1.3f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FlowerCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = StreetRamp.Hex(0x8a6a44);
        StreetPaint.Slab(c, 4, gy - 16, 36, 10, wood);
        for (int x = 8; x < 38; x += 6)
        {
            c.Rect(x, gy - 15, 1, 8, wood.Dark);
        }

        Wheel(c, 12, gy, 12);
        Wheel(c, 32, gy, 12);
        StreetPaint.Stroke(c, 38, gy - 10, 48, gy - 6, 2, wood);
        for (int i = 0; i < 4; i++)
        {
            int x = 6 + (i * 9);
            StreetPaint.Slab(c, x, gy - 24, 8, 9, StreetRamp.Hex(0x7a8a8a));
            Color bloom = s == 0 ? StreetPalette.Hex(i % 2 == 0 ? 0x9a7a5a : 0x7a6a4a) : StreetPalette.CarPaints[(i + s * 3) % StreetPalette.CarPaints.Length];
            for (int k = 0; k < 6; k++)
            {
                c.Set(x + r.RandiRange(0, 7), gy - 28 + r.RandiRange(0, 5), bloom);
            }

            c.Rect(x + 3, gy - 30, 2, 6, StreetPalette.Leaf.Mid);
            c.Rect(x + 2, gy - 32, 4, 3, bloom);
        }

        c.Polygon([new(2, gy - 44), new(42, gy - 44), new(44, gy - 36), new(0, gy - 36)], StreetRamp.Hex(s == 1 ? 0xb8483a : 0x3a6a9a).Mid);
        c.Rect(4, gy - 36, 2, 20, StreetPalette.WoodDark.Mid);
        c.Rect(38, gy - 36, 2, 20, StreetPalette.WoodDark.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void RailSignalDead(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 6, 14, 4, gy - 14, StreetPalette.Iron);
        StreetPaint.Slab(c, 3, gy - 4, 10, 4, StreetPalette.Concrete);
        StreetPaint.Slab(c, 2, 2, 12, 22, StreetRamp.Hex(0x2a2c30));
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(4, 4 + (i * 7), 7, 6, i == s % 3 ? StreetPalette.Hex(0x5a2a2a) : StreetPalette.Hex(0x1a1a1e));
            c.Rect(3, 4 + (i * 7), 9, 1, StreetPalette.Hex(0x3a3c44));
        }

        c.Rect(12, 8, 2, 8, StreetPalette.Steel.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void ValveManifold(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp pipe = StreetRamp.Hex(s == 0 ? 0x6a727a : s == 1 ? 0x7a4a32 : 0x4a6a58);
        StreetPaint.HCyl(c, 2, gy - 12, 48, 6, pipe);
        StreetPaint.Cyl(c, 10, gy - 34, 6, 24, pipe);
        StreetPaint.Cyl(c, 30, gy - 28, 6, 18, pipe);
        StreetPaint.HCyl(c, 8, gy - 36, 14, 5, pipe);
        foreach (int x in new[] { 13, 33 })
        {
            c.Ellipse(x - 5, gy - (x == 13 ? 42 : 36), 11, 4, StreetPalette.RedLight.Shadowed(0.2f));
            c.Rect(x, gy - (x == 13 ? 40 : 34), 1, 6, StreetPalette.Steel.Mid);
        }

        c.Rect(18, gy - 14, 4, 10, StreetPalette.Steel.Dark);
        c.Rect(40, gy - 14, 4, 10, StreetPalette.Steel.Dark);
        StreetPaint.Slab(c, 0, gy - 4, 52, 4, StreetPalette.Concrete);
        StreetPaint.Blotch(c, 24, gy - 10, 8, 3, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }
}
