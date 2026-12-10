namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eight street props (code name ninth), five for each district: Downtown glass shelters and sculptures, Medical triage and decon gear, Military gates and field kit, Industrial gantries and tanks, Waterfront harbour fittings, Old Town wells and cannons, Suburb yard clutter and Midtown street furniture. The vehicles are in <see cref="StreetNinthVehicles"/>.</summary>
internal static class StreetNinthProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["glass_bus_shelter"] = GlassBusShelter,
        ["planter_wall"] = PlanterWall,
        ["garage_gate"] = GarageGate,
        ["transit_map_board"] = TransitMapBoard,
        ["steel_sculpture"] = SteelSculpture,
        ["triage_sign"] = TriageSign,
        ["oxygen_cart"] = OxygenCart,
        ["decon_shower"] = DeconShower,
        ["hazmat_bins"] = HazmatBins,
        ["ambulance_canopy"] = AmbulanceCanopy,
        ["hesco_gate"] = HescoGate,
        ["ammo_stack"] = AmmoStack,
        ["field_tent_small"] = FieldTentSmall,
        ["landing_marker"] = LandingMarker,
        ["barracks_sign"] = BarracksSign,
        ["gantry_leg"] = GantryLeg,
        ["coil_rack"] = CoilRack,
        ["tank_row"] = TankRow,
        ["torch_cart"] = TorchCart,
        ["hopper_bin"] = HopperBin,
        ["harbor_crane"] = HarborCrane,
        ["anchor_display"] = AnchorDisplay,
        ["boil_pot"] = BoilPot,
        ["cleat_pile"] = CleatPile,
        ["harbor_bell"] = HarborBell,
        ["wellhead"] = Wellhead,
        ["cannon_display"] = CannonDisplay,
        ["clock_pillar"] = ClockPillar,
        ["lantern_stand"] = LanternStand,
        ["stone_bench_row"] = StoneBenchRow,
        ["plastic_tub"] = KiddiePool,
        ["lawn_mower"] = LawnMower,
        ["garden_gnomes"] = GardenGnomes,
        ["moving_pile"] = MovingPile,
        ["yard_signs"] = YardSigns,
        ["bike_share_dock"] = BikeShareDock,
        ["patio_heater"] = PatioHeater,
        ["cafe_rail"] = CafeRail,
        ["vendor_umbrella"] = VendorUmbrella,
        ["signal_pole"] = SignalPole,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static Color Tint(Color color, RandomNumberGenerator r, float amount = 0.08f)
        => color.Lightened(((r.Randf() * 2f) - 1f) * amount);

    private static void Outline(PixelCanvas c)
        => c.Outline(StreetPalette.Outline);

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Rect(cx - 1, gy - (d / 2), 2, 2, StreetPalette.Steel.Light);
    }

    private static void Post(PixelCanvas c, int x, int top, int bottom, int w, StreetRamp r)
        => StreetPaint.Cyl(c, x, top, w, bottom - top + 1, r);

    public static void GlassBusShelter(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp frame = StreetPalette.Steel;
        c.Rect(2, gy - 46, 66, 3, frame.Dark);
        c.Rect(2, gy - 46, 66, 1, frame.Light);
        foreach (int x in new[] { 3, 34, 65 })
        {
            Post(c, x, gy - 44, gy, 2, frame);
        }

        for (int i = 0; i < 2; i++)
        {
            int x = 6 + (i * 31);
            c.Rect(x, gy - 42, 27, 34, StreetPalette.Glass.Mid.WithAlpha(0.7f));
            c.Rect(x, gy - 42, 27, 1, StreetPalette.Glass.Light);
            c.Line(x + 3, gy - 12, x + 12, gy - 40, StreetPalette.Glass.Glint, 1);
            if (s % 3 == i)
            {
                c.Line(x + 6, gy - 34, x + 20, gy - 16, StreetPalette.Soot, 1);
                c.Line(x + 14, gy - 36, x + 8, gy - 20, StreetPalette.Soot, 1);
            }
        }

        StreetPaint.Slab(c, 10, gy - 14, 24, 4, StreetPalette.Wood);
        c.Rect(12, gy - 10, 2, 10, StreetPalette.Iron.Dark);
        c.Rect(30, gy - 10, 2, 10, StreetPalette.Iron.Dark);
        StreetPaint.Slab(c, 48, gy - 36, 14, 20, StreetRamp.Hex(s % 2 == 0 ? 0x3a5a98 : 0x98503a));
        PixelText.Draw(c, "BUS", 50, gy - 33, StreetPalette.Hex(0xe8e8d8));
        Outline(c);
    }

    public static void PlanterWall(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Of(StreetPalette.Concrete.Mid.Lightened(0.05f * s));
        StreetPaint.Slab(c, 2, gy - 16, 60, 16, stone);
        for (int x = 14; x < 60; x += 14)
        {
            c.Rect(x, gy - 16, 1, 16, stone.Dark);
        }

        int bushes = 4 + (s % 2);
        for (int i = 0; i < bushes; i++)
        {
            StreetFoliage.Lump(c, r, 9 + (i * (bushes == 4 ? 15 : 11)), gy - 20 - r.RandiRange(0, 3), 8, 7, i % 2 == 0 ? StreetPalette.Leaf : StreetRamp.Hex(0x3a5a34));
        }

        c.Rect(2, gy - 17, 60, 2, StreetPalette.Bark.Dark);
        Outline(c);
    }

    public static void GarageGate(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 36, gy - 34, 16, 34, StreetRamp.Hex(0x7a7a84));
        c.Rect(39, gy - 30, 10, 8, StreetPalette.Glass.Dark);
        c.Rect(40, gy - 18, 8, 3, StreetPalette.Hex(0xc8c8c0));
        c.Rect(36, gy - 50, 16, 14, StreetPalette.Hex(0x1a2a5a));
        PixelText.Draw(c, "P", 43, gy - 46, StreetPalette.Hex(0xe8e8e8));
        int lift = s % 3 == 0 ? 0 : s % 3 == 1 ? 14 : 22;
        // The boom is hinged on the post, so it is highest at its far end.
        for (int i = 0; i < 6; i++)
        {
            int x = 6 + (i * 5);
            c.Rect(x, gy - 28 - (lift * (5 - i) / 5), 5, 3, i % 2 == 0 ? StreetPalette.Hex(0xe8e8e0) : StreetPalette.RedLight);
        }

        c.Rect(32, gy - 8, 4, 8, StreetPalette.Iron.Dark);
        Outline(c);
    }

    public static void TransitMapBoard(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Post(c, 13, gy - 60, gy, 4, StreetPalette.Steel);
        StreetPaint.Slab(c, 3, gy - 64, 24, 30, StreetPalette.IronDark);
        c.Rect(5, gy - 62, 20, 26, StreetPalette.Hex(0xd8d4c4));
        Color[] lines = [StreetPalette.RedLight, StreetPalette.Hex(0x3a6ab8), StreetPalette.Hex(0x3a9a5a)];
        for (int i = 0; i < 3; i++)
        {
            int y = gy - 58 + (i * 7);
            c.Line(6, y, 14, y + 6 - (i * 2), lines[i], 1);
            c.Line(14, y + 6 - (i * 2), 24, y + (s % 3), lines[i], 1);
        }

        c.Rect(10, gy - 14, 8, 3, StreetPalette.Iron.Dark);
        Outline(c);
    }

    public static void SteelSculpture(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 8, gy - 6, 24, 6, StreetRamp.Hex(0x6a6a72));
        StreetRamp metal = s % 2 == 0 ? StreetPalette.Steel : StreetRamp.Hex(0xa87a4a);
        for (int i = 0; i < 3; i++)
        {
            int x0 = 10 + (i * 6);
            StreetPaint.Stroke(c, x0, gy - 8, x0 + 10 - (i * 4), gy - 62 + (i * 8), 3, metal);
        }

        StreetPaint.Stroke(c, 12, gy - 40, 30, gy - 60, 2, metal);
        c.Ellipse(24, gy - 70, 10, 10, metal.Light);
        Outline(c);
    }

    public static void TriageSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Line(5, gy, 17, gy - 52, StreetPalette.Iron.Mid, 2);
        c.Line(29, gy, 17, gy - 52, StreetPalette.Iron.Mid, 2);
        Color[] tags = [StreetPalette.Hex(0xc03a34), StreetPalette.Hex(0xd8b21c), StreetPalette.Hex(0x3a9a4a), StreetPalette.Hex(0x20202a)];
        for (int i = 0; i < 4; i++)
        {
            int w = 22 - (i * 2);
            c.Rect(17 - (w / 2), gy - 47 + (i * 9), w, 8, tags[(i + s) % 4]);
            c.Rect(17 - (w / 2), gy - 47 + (i * 9), w, 1, tags[(i + s) % 4].Lightened(0.25f));
        }

        // The word has a board of its own over the tags.
        StreetPaint.Slab(c, 3, gy - 58, 28, 9, StreetPalette.IronDark);
        PixelText.DrawCentered(c, "TRIAGE", 17, gy - 56, StreetPalette.Hex(0xe8e8e0));
        Outline(c);
    }

    public static void OxygenCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Rect(3, gy - 10, 20, 3, StreetPalette.Iron.Mid);
        c.Rect(21, gy - 26, 2, 18, StreetPalette.Iron.Mid);
        c.Rect(18, gy - 28, 8, 2, StreetPalette.Iron.Light);
        for (int i = 0; i < 2; i++)
        {
            StreetPaint.Cyl(c, 6 + (i * 8), gy - 28, 6, 18, StreetRamp.Hex(i == s % 2 ? 0x3a9a5a : 0xc8c8c0));
            c.Rect(7 + (i * 8), gy - 31, 4, 3, StreetPalette.Steel.Mid);
        }

        Wheel(c, 7, gy, 7);
        Wheel(c, 19, gy, 7);
        Outline(c);
    }

    public static void DeconShower(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        foreach (int x in new[] { 2, 40 })
        {
            Post(c, x, gy - 62, gy, 3, StreetPalette.Steel);
        }

        c.Rect(2, gy - 64, 41, 3, StreetPalette.Steel.Mid);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 9), gy - 60, 5, 2, StreetPalette.Steel.Light);
            c.Line(10 + (i * 9), gy - 58, 10 + (i * 9), gy - 36, StreetPalette.Glass.Light.WithAlpha(0.5f), 1);
        }

        c.Rect(5, gy - 54, 35, 50, StreetPalette.Hex(0xe0e4d4).WithAlpha(0.55f));
        c.Rect(5, gy - 54, 35, 1, StreetPalette.Hex(0xf0f0e8));
        c.Rect(4, gy - 4, 37, 4, StreetPalette.Hex(0x4a5a6a));
        c.Rect(18, gy - 12, 10, 8, StreetPalette.Hex(s % 2 == 0 ? 0xd8b21c : 0xc03a34));
        Outline(c);
    }

    public static void HazmatBins(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 12);
            int h = 20 + ((i + s) % 2 * 4);
            StreetPaint.Slab(c, x, gy - h, 11, h, StreetRamp.Hex(i == 1 ? 0xc03a34 : 0xd8b21c));
            c.Rect(x - 1, gy - h - 2, 13, 3, StreetPalette.Soot);
            c.Ellipse(x + 3, gy - 14, 5, 5, StreetPalette.Soot);
            c.Rect(x + 5, gy - 12, 1, 1, StreetPalette.Hex(i == 1 ? 0xc03a34 : 0xd8b21c));
        }

        StreetPaint.Blotch(c, 20, gy - 2, 14, 2, StreetPalette.Hex(0x4a6a2a), r, 0.8f);
        Outline(c);
    }

    public static void AmbulanceCanopy(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        foreach (int x in new[] { 4, 82 })
        {
            Post(c, x, gy - 46, gy, 4, StreetPalette.Steel);
        }

        c.Polygon([new(0, gy - 44), new(88, gy - 44), new(84, gy - 56), new(4, gy - 56)], StreetRamp.Hex(s % 2 == 0 ? 0xd8d8d0 : 0x6a8a9a).Mid);
        c.Rect(0, gy - 46, 88, 3, StreetPalette.Steel.Dark);
        c.Rect(4, gy - 56, 80, 1, StreetPalette.Steel.Glint);
        Color red = StreetPalette.Hex(0xc03a34);
        c.Rect(42, gy - 53, 4, 8, red);
        c.Rect(40, gy - 51, 8, 4, red);
        for (int x = 8; x < 80; x += 8)
        {
            c.Rect(x, gy - 3, 4, 3, StreetPalette.Hex(0xd8b21c));
        }

        c.Rect(10, gy - 20, 14, 18, StreetPalette.IronDark.Mid);
        c.Rect(12, gy - 18, 10, 6, StreetPalette.Hex(0xc8c8c0));
        Outline(c);
    }

    public static void HescoGate(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int side = 0; side < 2; side++)
        {
            int x = side == 0 ? 2 : 56;
            for (int row = 0; row < 3; row++)
            {
                StreetPaint.Slab(c, x, gy - 14 - (row * 14), 22, 14, StreetRamp.Hex(row % 2 == 0 ? 0x8a7a58 : 0x7a6c4c));
                c.Rect(x + 1, gy - 12 - (row * 14), 20, 1, StreetPalette.Hex(0x3a3a34));
                c.Rect(x + 10, gy - 14 - (row * 14), 1, 14, StreetPalette.Hex(0x3a3a34));
            }
        }

        int open = s % 3 == 0 ? 0 : s % 3 == 1 ? 6 : 14;
        c.Rect(24, gy - 24 - open, 32, 3, StreetPalette.RedLight);
        c.Rect(24, gy - 24 - open, 32, 1, StreetPalette.Hex(0xe0e0d8));
        for (int x = 28; x < 56; x += 8)
        {
            c.Rect(x, gy - 24 - open, 4, 3, StreetPalette.Hex(0xe0e0d8));
        }

        c.Rect(23, gy - 40, 2, 40, StreetPalette.Iron.Dark);
        Outline(c);
    }

    public static void AmmoStack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp olive = StreetRamp.Hex(0x5a6644);
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 3 - row; i++)
            {
                int x = 2 + (row * 7) + (i * 14);
                StreetPaint.Slab(c, x, gy - 9 - (row * 9), 13, 9, i == (s % 3) ? StreetRamp.Hex(0x7a6a3a) : olive);
                c.Rect(x + 3, gy - 6 - (row * 9), 7, 1, StreetPalette.Hex(0xd8c850));
            }
        }

        StreetPaint.Slab(c, 30, gy - 5, 12, 5, StreetPalette.Wood);
        Outline(c);
    }

    public static void FieldTentSmall(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp cloth = StreetRamp.Hex(s % 2 == 0 ? 0x5a6a44 : 0x8a7a54);
        c.Polygon([new(2, gy), new(28, gy - 40), new(54, gy)], cloth.Mid);
        c.Polygon([new(28, gy - 40), new(54, gy), new(34, gy)], cloth.Dark);
        c.Line(2, gy, 28, gy - 40, cloth.Light, 1);
        c.Polygon([new(20, gy), new(28, gy - 18), new(36, gy)], StreetPalette.Soot);
        c.Line(28, gy - 18, 28, gy, StreetPalette.IronDark.Mid, 1);
        c.Rect(27, gy - 44, 2, 5, StreetPalette.Wood.Mid);
        Outline(c);
    }

    public static void LandingMarker(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int cx = c.Width / 2;
        int cy = c.Height - 7;
        c.Ellipse(cx - 28, cy - 5, 56, 12, StreetPalette.Hex(0x5a5a60));
        c.Ellipse(cx - 25, cy - 4, 50, 10, StreetPalette.Hex(0x44444a));
        Color paint = StreetPalette.Hex(0xe0dcc0);
        c.Rect(cx - 8, cy - 3, 2, 8, paint);
        c.Rect(cx + 6, cy - 3, 2, 8, paint);
        c.Rect(cx - 8, cy, 16, 2, paint);
        c.Ellipse(cx - 24, cy - 3, 48, 8, StreetPalette.Hex(0xe0dcc0).WithAlpha(0f));
        StreetPaint.Blotch(c, cx + (s * 7 % 20) - 10, cy + 1, 6, 2, StreetPalette.Soot, r, 0.9f);
    }

    public static void BarracksSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Post(c, 10, gy - 48, gy, 4, StreetPalette.IronDark);
        Post(c, 28, gy - 48, gy, 4, StreetPalette.IronDark);
        StreetPaint.Slab(c, 2, gy - 52, 34, 24, StreetRamp.Hex(0x3a4a30));
        c.Rect(4, gy - 50, 30, 1, StreetPalette.Hex(0xd8c850));
        PixelText.DrawCentered(c, s % 2 == 0 ? "BLDG" : "UNIT", 19, gy - 47, StreetPalette.Hex(0xe8e8d0));
        PixelText.DrawCentered(c, (2 + (s % 7)).ToString(System.Globalization.CultureInfo.InvariantCulture) + "A", 23, gy - 40, StreetPalette.Hex(0xd8c850), 2);
        c.Line(5, gy - 35, 11, gy - 35, StreetPalette.Hex(0xe8e8d0), 1);
        c.Line(9, gy - 37, 11, gy - 35, StreetPalette.Hex(0xe8e8d0), 1);
        c.Line(9, gy - 33, 11, gy - 35, StreetPalette.Hex(0xe8e8d0), 1);
        Outline(c);
    }

    public static void GantryLeg(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetRamp.Hex(s % 2 == 0 ? 0xb89a28 : 0x6a7a8a);
        foreach (int x in new[] { 6, 26 })
        {
            StreetPaint.Slab(c, x, gy - 106, 4, 106, steel);
        }

        for (int y = gy - 104; y < gy - 10; y += 14)
        {
            StreetPaint.Stroke(c, 10, y, 26, y + 14, 1, steel);
            StreetPaint.Stroke(c, 26, y, 10, y + 14, 1, steel);
        }

        StreetPaint.Slab(c, 0, gy - 110, 36, 6, steel);
        StreetPaint.Slab(c, 2, gy - 6, 32, 6, StreetPalette.Concrete);
        c.Rect(15, gy - 100, 6, 8, StreetPalette.IronDark.Mid);
        Outline(c);
    }

    public static void CoilRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 0, gy - 6, 62, 6, StreetPalette.WoodDark);
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 19);
            StreetRamp coil = StreetRamp.Of(StreetPalette.Steel.Mid.Lightened(0.06f * ((i + s) % 3)));
            c.Ellipse(x, gy - 34, 18, 28, coil.Dark);
            c.Ellipse(x + 1, gy - 33, 16, 26, coil.Mid);
            c.Ellipse(x + 5, gy - 24, 8, 10, StreetPalette.Soot);
            c.Rect(x + 2, gy - 32, 8, 2, coil.Glint);
        }

        c.Rect(2, gy - 20, 58, 1, StreetPalette.Rust.Mid);
        Outline(c);
    }

    public static void TankRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] tones = [StreetPalette.Hex(0xc8c4b8), StreetPalette.Hex(0x8aa0a8), StreetPalette.Hex(0xb8a050)];
        for (int i = 0; i < 3; i++)
        {
            int x = 2 + (i * 29);
            StreetPaint.Cyl(c, x, gy - 40, 26, 36, StreetRamp.Of(tones[(i + s) % 3]));
            c.Ellipse(x, gy - 44, 26, 8, tones[(i + s) % 3].Lightened(0.15f));
            c.Rect(x + 2, gy - 4, 4, 4, StreetPalette.Iron.Dark);
            c.Rect(x + 20, gy - 4, 4, 4, StreetPalette.Iron.Dark);
            c.Rect(x + 10, gy - 30, 6, 6, StreetPalette.Hex(i == 1 ? 0xc03a34 : 0xd8b21c));
        }

        c.Rect(2, gy - 52, 84, 2, StreetPalette.Iron.Mid);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(13 + (i * 29), gy - 52, 2, 8, StreetPalette.Iron.Mid);
        }

        StreetPaint.Blotch(c, 44, gy - 14, 30, 4, StreetPalette.Rust.Dark, r, 0.9f);
        Outline(c);
    }

    public static void TorchCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Rect(3, gy - 8, 26, 3, StreetPalette.Iron.Mid);
        StreetPaint.Cyl(c, 7, gy - 32, 6, 24, StreetRamp.Hex(0x3a5aa8));
        StreetPaint.Cyl(c, 15, gy - 28, 6, 20, StreetRamp.Hex(0xb83a28));
        c.Rect(8, gy - 35, 4, 3, StreetPalette.Steel.Mid);
        c.Rect(16, gy - 31, 4, 3, StreetPalette.Steel.Mid);
        c.Line(20, gy - 26, 28, gy - 12, StreetPalette.Soot, 1);
        c.Rect(26, gy - 14, 4, 4, StreetPalette.Iron.Dark);
        StreetPaint.Slab(c, 22, gy - 20, 8, 8, StreetPalette.IronDark);
        Wheel(c, 8, gy, 6);
        Wheel(c, 24, gy, 6);
        Outline(c);
    }

    public static void HopperBin(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp metal = StreetRamp.Hex(s % 2 == 0 ? 0x7a8a6a : 0x8a6a4a);
        foreach (int x in new[] { 4, 38 })
        {
            // The legs run up behind the funnel, which they carry.
            StreetPaint.Slab(c, x, gy - 40, 4, 40, StreetPalette.IronDark);
        }

        c.Rect(8, gy - 16, 30, 2, StreetPalette.IronDark.Mid);

        c.Polygon([new(0, gy - 52), new(44, gy - 52), new(32, gy - 24), new(12, gy - 24)], metal.Mid);
        c.Line(0, gy - 52, 12, gy - 24, metal.Light, 1);
        c.Rect(0, gy - 54, 44, 3, metal.Dark);
        c.Rect(16, gy - 26, 12, 4, StreetPalette.Soot);
        c.Rect(18, gy - 8, 8, 8, StreetPalette.Concrete.Dark);
        StreetPaint.Blotch(c, 22, gy - 4, 8, 3, StreetPalette.Concrete.Mid, r, 0.8f);
        Outline(c);
    }

    public static void HarborCrane(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp paint = StreetRamp.Hex(s % 2 == 0 ? 0xb83a28 : 0x3a6a8a);
        StreetPaint.Slab(c, 8, gy - 10, 24, 10, StreetPalette.Concrete);
        StreetPaint.Cyl(c, 16, gy - 70, 8, 62, paint);
        StreetPaint.Stroke(c, 20, gy - 70, 46, gy - 80, 3, paint);
        StreetPaint.Stroke(c, 20, gy - 58, 40, gy - 78, 1, paint);
        c.Line(44, gy - 78, 44, gy - 48, StreetPalette.Soot, 1);
        c.Rect(42, gy - 48, 5, 5, StreetPalette.Steel.Mid);
        c.Rect(14, gy - 76, 12, 8, paint.Dark);
        Outline(c);
    }

    public static void AnchorDisplay(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 8, 26, 8, StreetPalette.Concrete);
        StreetRamp iron = StreetRamp.Hex(0x3a3a42);
        StreetPaint.Stroke(c, 15, gy - 10, 15, gy - 36, 3, iron);
        c.Rect(9, gy - 30, 13, 3, iron.Mid);
        c.Ellipse(11, gy - 40, 8, 7, iron.Dark);
        c.Ellipse(13, gy - 38, 4, 3, StreetPalette.Soot);
        c.Line(6, gy - 14, 15, gy - 10, iron.Mid, 2);
        c.Line(24, gy - 14, 15, gy - 10, iron.Mid, 2);
        c.Rect(4, gy - 18, 22, 3, StreetPalette.Cloth.Mid);
        Outline(c);
    }

    public static void BoilPot(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        foreach (int x in new[] { 6, 24 })
        {
            c.Rect(x, gy - 8, 3, 8, StreetPalette.Iron.Dark);
        }

        c.Rect(4, gy - 12, 24, 4, StreetPalette.IronDark.Mid);
        // The gas ring that keeps it boiling.
        for (int x = 11; x <= 19; x += 4)
        {
            c.Rect(x, gy - 8, 3, 2, StreetPalette.Hex(0x4a8ad0));
            c.Rect(x + 1, gy - 8, 1, 3, StreetPalette.Hex(0xf0b048));
        }

        StreetPaint.Cyl(c, 5, gy - 28, 22, 16, StreetPalette.Steel);
        c.Ellipse(5, gy - 31, 22, 7, StreetPalette.Steel.Light);
        c.Ellipse(8, gy - 30, 16, 4, StreetPalette.Hex(0x3a3a34));
        c.Rect(2, gy - 24, 3, 2, StreetPalette.Iron.Dark);
        c.Rect(27, gy - 24, 3, 2, StreetPalette.Iron.Dark);
        StreetPaint.Slab(c, 30, gy - 14, 6, 10, StreetRamp.Hex(s % 2 == 0 ? 0x3a6ab8 : 0xb83a28));
        Outline(c);
    }

    public static void CleatPile(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            int x = 4 + (i * 24);
            StreetPaint.Slab(c, x, gy - 8, 12, 4, StreetRamp.Hex(0x3a3a42));
            c.Rect(x + 2, gy - 12, 8, 4, StreetRamp.Hex(0x4a4a52).Mid);
        }

        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(12 + (i * 8), gy - 12 + (i % 2 * 2), 16 - (i * 2), 10 - i, StreetPalette.Cloth.Dark);
            c.Ellipse(15 + (i * 8), gy - 9 + (i % 2 * 2), 10 - (i * 2), 5, StreetPalette.Cloth.Mid);
        }

        c.Line(2, gy - 2, 44, gy - 3, StreetPalette.Cloth.Mid, 2);
        Outline(c);
    }

    public static void HarborBell(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Post(c, 3, gy - 50, gy, 3, StreetPalette.WoodDark);
        Post(c, 17, gy - 50, gy, 3, StreetPalette.WoodDark);
        c.Rect(2, gy - 52, 18, 3, StreetPalette.WoodDark.Mid);
        c.Polygon([new(7, gy - 44), new(15, gy - 44), new(18, gy - 30), new(4, gy - 30)], StreetRamp.Hex(0xa88a3a).Mid);
        c.Rect(4, gy - 31, 14, 2, StreetRamp.Hex(0xa88a3a).Light);
        c.Rect(10, gy - 28, 2, 4, StreetPalette.Iron.Dark);
        c.Line(11, gy - 50, 11, gy - 44, StreetPalette.Soot, 1);
        Outline(c);
    }

    public static void Wellhead(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Of(StreetPalette.Concrete.Mid.Mixed(StreetPalette.Hex(0x8a7a60), 0.4f));
        c.Ellipse(2, gy - 12, 36, 12, stone.Dark);
        c.Rect(2, gy - 20, 36, 14, stone.Mid);
        c.Rect(2, gy - 20, 36, 1, stone.Light);
        for (int x = 6; x < 36; x += 8)
        {
            c.Rect(x, gy - 18, 1, 12, stone.Dark);
        }

        c.Ellipse(4, gy - 26, 32, 10, stone.Light);
        c.Ellipse(8, gy - 24, 24, 6, StreetPalette.Hex(0x1a1a22));
        c.Rect(6, gy - 34, 2, 14, StreetPalette.WoodDark.Mid);
        c.Rect(32, gy - 34, 2, 14, StreetPalette.WoodDark.Mid);
        c.Rect(5, gy - 36, 30, 3, StreetPalette.WoodDark.Dark);
        Outline(c);
    }

    public static void CannonDisplay(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 4, gy - 6, 44, 6, StreetPalette.Concrete);
        StreetRamp iron = StreetRamp.Hex(0x34343c);
        c.Polygon([new(6, gy - 12), new(40, gy - 22), new(44, gy - 18), new(10, gy - 8)], iron.Mid);
        c.Line(6, gy - 12, 40, gy - 22, iron.Light, 1);
        c.Ellipse(42, gy - 24, 6, 8, iron.Deep);
        c.Ellipse(8, gy - 16, 8, 8, StreetPalette.Wood.Mid);
        c.Ellipse(24, gy - 16, 14, 14, StreetPalette.Wood.Dark);
        c.Ellipse(28, gy - 12, 6, 6, StreetPalette.Iron.Mid);
        for (int i = 0; i < 3; i++)
        {
            c.Ellipse(4 + (i * 4), gy - 10 - (i % 2 * 3), 4, 4, StreetPalette.Soot);
        }

        Outline(c);
    }

    public static void ClockPillar(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp iron = StreetRamp.Hex(0x2e3a34);
        StreetPaint.Slab(c, 4, gy - 8, 14, 8, iron);
        StreetPaint.Cyl(c, 8, gy - 64, 6, 56, iron);
        c.Ellipse(1, gy - 88, 20, 24, iron.Dark);
        c.Ellipse(3, gy - 86, 16, 20, StreetPalette.Hex(0xe0dccc));
        c.Line(11, gy - 76, 11, gy - 84, StreetPalette.Soot, 1);
        c.Line(11, gy - 76, 15 - (s % 3 * 3), gy - 74, StreetPalette.Soot, 1);
        c.Rect(6, gy - 92, 10, 4, iron.Mid);
        Outline(c);
    }

    public static void LanternStand(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp iron = StreetRamp.Hex(0x2a2a30);
        Post(c, 5, gy - 62, gy, 3, iron);
        c.Rect(2, gy - 6, 9, 6, iron.Mid);
        c.Line(6, gy - 60, 1, gy - 56, iron.Mid, 1);
        c.Line(6, gy - 60, 12, gy - 56, iron.Mid, 1);
        foreach (int x in new[] { 0, 9 })
        {
            c.Rect(x + 1, gy - 56, 5, 8, StreetPalette.Hex(0x5a5a50));
            c.Rect(x + 2, gy - 55, 3, 6, StreetPalette.Glow);
            c.Rect(x, gy - 58, 7, 2, iron.Dark);
        }

        c.Rect(4, gy - 66, 5, 5, iron.Mid);
        Outline(c);
    }

    public static void StoneBenchRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp stone = StreetRamp.Of(StreetPalette.Concrete.Mid.Mixed(StreetPalette.Hex(0x8a7a60), 0.3f));
        for (int i = 0; i < 2; i++)
        {
            int x = 2 + (i * 38);
            StreetPaint.Slab(c, x, gy - 12, 34, 5, stone);
            StreetPaint.Slab(c, x + 3, gy - 7, 6, 7, stone);
            StreetPaint.Slab(c, x + 25, gy - 7, 6, 7, stone);
            if (i == s % 2)
            {
                StreetPaint.Slab(c, x, gy - 22, 34, 4, stone);
                c.Rect(x + 3, gy - 18, 3, 6, stone.Dark);
                c.Rect(x + 28, gy - 18, 3, 6, stone.Dark);
            }
        }

        Outline(c);
    }

    public static void KiddiePool(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] tones = [StreetPalette.Hex(0x3a8ac8), StreetPalette.Hex(0xd86a8a), StreetPalette.Hex(0x4aa86a)];
        Color tone = tones[s % 3];
        c.Ellipse(2, gy - 12, 42, 12, tone.Shadowed(0.3f));
        c.Ellipse(2, gy - 14, 42, 12, tone);
        c.Ellipse(6, gy - 12, 34, 8, StreetPalette.Hex(0x4a6a5a).Mixed(tone, 0.3f));
        c.Rect(8, gy - 14, 10, 2, tone.Lightened(0.3f));
        if (s % 2 == 0)
        {
            c.Ellipse(24, gy - 11, 8, 4, StreetPalette.Hex(0xe8c830));
        }

        Outline(c);
    }

    public static void LawnMower(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp paint = StreetRamp.Hex(s % 2 == 0 ? 0xc03a28 : 0x3a8a3a);
        StreetPaint.Slab(c, 4, gy - 14, 22, 8, paint);
        c.Rect(8, gy - 18, 8, 5, StreetPalette.Iron.Mid);
        c.Line(22, gy - 14, 31, gy - 22, StreetPalette.Iron.Light, 2);
        c.Rect(27, gy - 24, 6, 3, StreetPalette.Soot);
        Wheel(c, 8, gy, 8);
        Wheel(c, 22, gy, 8);
        c.Rect(2, gy - 4, 26, 2, StreetPalette.Leaf.Dark);
        Outline(c);
    }

    public static void GardenGnomes(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] hats = [StreetPalette.RedLight, StreetPalette.Hex(0x3a6ab8), StreetPalette.Hex(0x3a9a5a)];
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 12);
            int h = 14 + ((i + s) % 2 * 3);
            c.Rect(x + 1, gy - 6, 6, 6, hats[(i + 1) % 3].Mixed(StreetPalette.Hex(0x3a4a8a), 0.5f));
            c.Rect(x + 2, gy - 9, 4, 3, StreetPalette.Hex(0xe8d8c8));
            c.Rect(x + 3, gy - 6, 2, 2, StreetPalette.Hex(0xe8e8e0));
            c.Polygon([new(x + 1, gy - 9), new(x + 4, gy - h - 5), new(x + 7, gy - 9)], hats[(i + s) % 3]);
            c.Rect(x + 3, gy - 8, 2, 1, StreetPalette.Hex(0xd89a7a));
        }

        c.Rect(0, gy - 1, 40, 2, StreetPalette.Leaf.Dark);
        Outline(c);
    }

    public static void MovingPile(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 2, gy - 12, 16, 12, StreetRamp.Hex(0xa88a5a));
        StreetPaint.Slab(c, 18, gy - 10, 14, 10, StreetRamp.Hex(0x9a7a4c));
        StreetPaint.Slab(c, 6, gy - 20, 14, 8, StreetRamp.Hex(0xb89a68));
        c.Rect(9, gy - 18, 8, 1, StreetPalette.Hex(0xe8dcc0));
        c.Rect(26, gy - 20, 10, 10, StreetPalette.Hex(s % 2 == 0 ? 0x8a3a3a : 0x3a5a7a));
        c.Line(30, gy - 22, 30, gy - 12, StreetPalette.Wood.Mid, 2);
        c.Rect(34, gy - 6, 8, 6, StreetPalette.Cloth.Dark);
        Outline(c);
    }

    public static void YardSigns(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        string[] words = ["SALE", "VOTE", "LOST", "HELP", "LOST"];
        Color[] faces = [StreetPalette.Hex(0xd8b21c), StreetPalette.Hex(0x3a6ab8), StreetPalette.Hex(0xe8e8e0), StreetPalette.Hex(0xc03a34)];
        // Two low boards with a tall one between them, each wide enough for a word of four letters.
        (int X, int Height)[] places = [(1, 9), (13, 20), (26, 9 + (s % 2))];
        for (int i = 0; i < places.Length; i++)
        {
            (int x, int h) = places[i];
            Color face = faces[(i + s) % faces.Length];
            c.Line(x + 8, gy, x + 8, gy - h, StreetPalette.Iron.Mid, 1);
            StreetPaint.Slab(c, x, gy - h - 8, 17, 9, StreetRamp.Of(face));
            PixelText.Draw(c, words[(i + s) % words.Length], x + 1, gy - h - 6, face.Luminance > 0.4f ? StreetPalette.Soot : StreetPalette.Hex(0xf4f0dc));
        }

        Outline(c);
    }

    public static void BikeShareDock(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Slab(c, 0, gy - 5, 62, 5, StreetPalette.IronDark);
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 15);
            c.Rect(x, gy - 12, 2, 8, StreetPalette.Steel.Mid);
            if ((i + s) % 3 != 0)
            {
                c.Ellipse(x - 4, gy - 14, 10, 10, StreetPalette.Soot);
                c.Ellipse(x - 3, gy - 13, 8, 8, StreetPalette.Concrete.Dark);
                c.Ellipse(x + 4, gy - 14, 10, 10, StreetPalette.Soot);
                c.Ellipse(x + 5, gy - 13, 8, 8, StreetPalette.Concrete.Dark);
                c.Line(x + 1, gy - 9, x + 9, gy - 9, StreetPalette.Hex(0x3a8a5a), 1);
                c.Line(x + 3, gy - 16, x + 9, gy - 9, StreetPalette.Hex(0x3a8a5a), 1);
            }
        }

        c.Rect(55, gy - 14, 2, 10, StreetPalette.Steel.Dark);
        StreetPaint.Slab(c, 52, gy - 28, 8, 14, StreetPalette.IronDark);
        c.Rect(54, gy - 26, 4, 4, StreetPalette.Glass.Dark);
        Outline(c);
    }

    public static void PatioHeater(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp steel = StreetRamp.Hex(s % 2 == 0 ? 0x8a8a90 : 0x6a7a68);
        c.Ellipse(2, gy - 5, 14, 5, StreetPalette.IronDark.Mid);
        StreetPaint.Cyl(c, 7, gy - 46, 3, 42, steel);
        c.Polygon([new(0, gy - 50), new(9, gy - 60), new(17, gy - 50)], steel.Mid);
        c.Line(0, gy - 50, 9, gy - 60, steel.Light, 1);
        c.Rect(2, gy - 50, 14, 2, steel.Dark);
        c.Rect(7, gy - 36, 4, 6, StreetPalette.Iron.Dark);
        Outline(c);
    }

    public static void CafeRail(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 4; i++)
        {
            int x = 3 + (i * 20);
            StreetPaint.Slab(c, x, gy - 14, 8, 14, StreetPalette.IronDark);
            StreetFoliage.Lump(c, r, x + 4, gy - 17, 5, 5, i % 2 == 0 ? StreetPalette.Leaf : StreetRamp.Hex(0x3a6a3a));
            if (i < 3 && (i + s) % 3 != 0)
            {
                c.Line(x + 8, gy - 8, x + 20, gy - 8, StreetPalette.RedLight, 1);
                c.Line(x + 8, gy - 7, x + 20, gy - 6, StreetPalette.RedLight, 1);
            }
        }

        Outline(c);
    }

    public static void VendorUmbrella(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] tops = [StreetPalette.RedLight, StreetPalette.Hex(0xd8b21c), StreetPalette.Hex(0x3a6ab8), StreetPalette.Hex(0x3a9a5a)];
        Color top = tops[s % 4];
        StreetPaint.Slab(c, 8, gy - 22, 30, 16, StreetPalette.Steel);
        c.Rect(10, gy - 20, 26, 6, StreetPalette.Hex(0xe8d8a0));
        StreetPaint.Stroke(c, 22, gy - 22, 22, gy - 52, 2, StreetPalette.Iron);
        c.Polygon([new(2, gy - 38), new(22, gy - 56), new(42, gy - 38)], top);
        for (int i = 0; i < 5; i++)
        {
            c.Line(22, gy - 56, 4 + (i * 9), gy - 38, top.Shadowed(0.3f), 1);
        }

        Wheel(c, 12, gy, 8);
        Wheel(c, 34, gy, 8);
        Outline(c);
    }

    public static void SignalPole(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp pole = StreetRamp.Hex(0x4a4c54);
        Post(c, 7, gy - 74, gy, 4, pole);
        c.Rect(4, gy - 6, 10, 6, pole.Mid);
        StreetPaint.Slab(c, 2, gy - 84, 14, 14, StreetPalette.IronDark);
        c.Rect(4, gy - 82, 10, 10, StreetPalette.Soot);
        c.Rect(5, gy - 80, 3, 6, s % 2 == 0 ? StreetPalette.Hex(0xc8c8c0) : StreetPalette.RedLight);
        c.Rect(9, gy - 80, 3, 6, StreetPalette.Hex(0x7a7a70));
        StreetPaint.Slab(c, 9, gy - 44, 7, 9, StreetRamp.Hex(0xd8b21c));
        c.Rect(11, gy - 41, 3, 3, StreetPalette.Soot);
        Outline(c);
    }
}
