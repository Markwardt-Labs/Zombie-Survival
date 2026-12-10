namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round thirteen tunnel props: maintenance carts, a broken escalator, fare gates, refugee tents, a rail handcar, hanging cables, a flooded stretch with reflections, a dripping pipe, an emergency lamp, sleeping bags, a rat nest, a barricade of station seats, a platform sign and torn posters. Signs and posters carry only shapes, stripes and smudges, never readable text.</summary>
internal static class StreetUndergroundProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["maint_cart"] = MaintCart,
        ["broken_escalator"] = BrokenEscalator,
        ["fare_gates"] = FareGates,
        ["refugee_tents"] = RefugeeTents,
        ["rail_handcar"] = RailHandcar,
        ["hanging_cables"] = HangingCables,
        ["flood_reflect"] = FloodReflect,
        ["drip_pipe"] = DripPipe,
        ["emergency_light"] = EmergencyLight,
        ["sleeping_bags"] = SleepingBags,
        ["rat_nest"] = RatNest,
        ["seat_barricade"] = SeatBarricade,
        ["platform_sign"] = PlatformSign,
        ["station_poster"] = StationPoster,
    };

    private static readonly Color[] cloth = [StreetPalette.Hex(0x6a7a52), StreetPalette.Hex(0x8a5a3a), StreetPalette.Hex(0x4a6a8a), StreetPalette.Hex(0x9a8a6a), StreetPalette.Hex(0x7a4a5a), StreetPalette.Hex(0x5a5a68)];

    private static readonly Color[] tarps = [StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0xc0702a), StreetPalette.Hex(0x4a8a5a), StreetPalette.Hex(0x8a8a90)];

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, Math.Max(2, d - 4), Math.Max(2, d - 4), StreetPalette.Steel.Dark);
        c.Set(cx, gy - (d / 2), StreetPalette.Steel.Light);
    }

    public static void MaintCart(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp body = StreetRamp.Hex(s % 2 == 0 ? 0xb08a2a : 0x4a6a7a);
        StreetPaint.Slab(c, 1, gy - 13, 52, 6, StreetPalette.IronDark);
        StreetPaint.Slab(c, 3, gy - 23, 30, 11, body);
        c.Rect(3, gy - 18, 30, 1, body.Deep);
        c.Rect(8, gy - 23, 2, 11, body.Dark);
        c.Rect(22, gy - 23, 2, 11, body.Dark);
        StreetPaint.Stroke(c, 36, gy - 13, 47, gy - 26, 2, StreetPalette.Iron);
        c.Rect(44, gy - 27, 7, 2, StreetPalette.Steel.Light);
        c.Rect(35, gy - 22, 2, 9, StreetPalette.Steel.Dark);
        c.Rect(35, gy - 22, 9, 2, StreetPalette.Steel.Mid);
        StreetPaint.Stroke(c, 14, gy - 23, 27, gy - 27, 2, StreetPalette.Wood);
        c.Rect(26, gy - 28, 5, 3, StreetPalette.Steel.Light);
        c.Rect(37, gy - 17, 6, 4, StreetPalette.RedLight);
        c.Rect(12, gy - 22, 8, 3, StreetPalette.Steel.Mid);
        Wheel(c, 9, gy, 9);
        Wheel(c, 44, gy, 9);
        c.Rect(2, gy - 2, 50, 2, StreetPalette.IronDark.Dark);
        StreetPaint.Blotch(c, 18, gy - 17, 10, 4, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void BrokenEscalator(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int w = c.Width;
        int rise = 34;
        int baseTop = gy - 9;
        // The housing is a wedge climbing to the right; its sloped top carries the steps.
        for (int x = 3; x < w - 3; x++)
        {
            float t = (x - 3) / (float)(w - 7);
            int top = baseTop - (int)(t * rise);
            c.Rect(x, top, 1, gy - top, StreetPalette.IronDark.Mid);
            bool gap = x > 40 && x < 58;
            if (gap)
            {
                c.Rect(x, top + 5, 1, 3, StreetPalette.Soot);
                continue;
            }

            c.Rect(x, top, 1, 6, ((x / 3) % 2) == 0 ? StreetPalette.Steel.Light : StreetPalette.Steel.Mid);
            c.Rect(x, top + 6, 1, 2, StreetPalette.Steel.Dark);
        }

        c.Rect(3, gy - 3, w - 6, 3, StreetPalette.Soot);
        c.Rect(3, gy - 3, w - 6, 1, StreetPalette.Steel.Dark);
        // Glass panels stand along the steps; the ones over the fallen steps are gone and the rubber handrail droops into the gap.
        for (int x = 5; x < w - 8; x += 6)
        {
            float t = (x - 3) / (float)(w - 7);
            int top = baseTop - (int)(t * rise);
            if (x > 38 && x < 60)
            {
                continue;
            }

            bool cracked = ((x / 6) + s) % 4 == 0;
            c.Polygon([new(x, top), new(x + 5, top - 1), new(x + 5, top - 13), new(x, top - 12)], cracked ? StreetPalette.Glass.Light.WithAlpha(0.85f) : StreetPalette.Glass.Dark.WithAlpha(0.8f));
            c.Rect(x, top - 12, 1, 12, StreetPalette.Steel.Mid);
        }

        int ya = baseTop - (int)((5 - 3) / (float)(w - 7) * rise) - 13;
        int yb = baseTop - (int)((38 - 3) / (float)(w - 7) * rise) - 13;
        int yc = baseTop - (int)((60 - 3) / (float)(w - 7) * rise) - 13;
        int yd = baseTop - rise - 13;
        c.Line(5, ya, 38, yb, StreetPalette.Rubber.Light, 2);
        c.Line(38, yb, 48, yb + 14, StreetPalette.Rubber.Light, 2);
        c.Line(48, yb + 14, 60, yc, StreetPalette.Rubber.Light, 2);
        c.Line(60, yc, w - 8, yd, StreetPalette.Rubber.Light, 2);
        StreetPaint.Blotch(c, 20, gy - 5, 12, 2, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void FareGates(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        foreach (int x in new[] { 1, 26 })
        {
            StreetPaint.Slab(c, x, gy - 20, 21, 20, StreetPalette.Steel);
            c.Rect(x + 1, gy - 20, 19, 3, StreetPalette.Steel.Light);
            c.Rect(x + 5, gy - 15, 11, 6, StreetPalette.Soot);
            c.Rect(x + 6, gy - 14, 9, 1, StreetPalette.Glass.Dark);
            c.Rect(x + 2, gy - 5, 17, 1, StreetPalette.Steel.Dark);
            c.Rect(x + 8, gy - 8, 5, 2, StreetPalette.RedLight.Shadowed(0.4f));
        }

        // The paddles of the gate between the posts: one folded shut, one snapped off.
        c.Rect(22, gy - 17, 4, 2, StreetPalette.Glass.Mid);
        c.Rect(22, gy - 16, 1, 9, StreetPalette.Glass.Dark);
        c.Line(23, gy - 8, 25, gy - 3, StreetPalette.Glass.Light);
        StreetPaint.Blotch(c, 24, gy - 3, 14, 2, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void RefugeeTents(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp a = StreetRamp.Of(tarps[s % tarps.Length]);
        StreetRamp b = StreetRamp.Of(tarps[(s + 1) % tarps.Length]);

        // Guy lines pegged out between and beside the tents.
        Color rope = StreetPalette.Hex(0xb0a890);
        c.Line(6, gy - 18, 2, gy, rope);
        c.Line(70, gy - 24, c.Width - 3, gy, rope);
        RidgeTent(c, 3, gy, 34, 27, a, r);
        DomeTent(c, 36, gy, 40, 34, b, r);

        // A pot over a dead cooking tin, a boot and a rolled mat in front.
        c.Rect(31, gy - 4, 6, 4, StreetPalette.Soot);
        StreetPaint.Disc(c, 30, gy - 9, 8, 6, StreetPalette.Steel);
        c.Rect(30, gy - 9, 8, 1, StreetPalette.Steel.Light);
        c.Rect(33, gy - 11, 2, 2, StreetPalette.IronDark.Mid);
        c.Rect(70, gy - 3, 6, 3, StreetPalette.Soot);
        c.Rect(73, gy - 6, 3, 3, StreetPalette.Soot);
        StreetPaint.HCyl(c, 4, gy - 3, 12, 4, StreetRamp.Of(cloth[s % cloth.Length]));
        c.Outline(StreetPalette.Outline);
    }

    // A ridge tent seen three quarters: the lit gable end with its door flap rolled back, and the long side running away to the right.
    private static void RidgeTent(PixelCanvas c, int x, int gy, int w, int h, StreetRamp tarp, RandomNumberGenerator r)
    {
        int gable = w * 3 / 5;
        int peak = x + (gable / 2);
        c.Polygon([new(peak, gy - h), new(x + w - 7, gy - h + 3), new(x + w, gy - 1), new(x + gable, gy)], tarp.Dark);
        c.Polygon([new(x, gy), new(peak - 1, gy - h), new(peak + 1, gy - h), new(x + gable, gy)], tarp.Mid);
        c.Line(x, gy - 1, peak - 1, gy - h, tarp.Light);
        c.Line(peak, gy - h, x + w - 7, gy - h + 3, tarp.Glint);
        c.Line(peak + 1, gy - h, x + gable, gy, tarp.Deep);

        // Seams sag along the long side.
        c.Line(peak + 5, gy - h + 8, x + gable + 3, gy - 2, tarp.Deep);
        c.Line(peak + 12, gy - h + 10, x + w - 5, gy - 2, tarp.Deep);
        c.Polygon([new(peak - 6, gy), new(peak, gy - (h * 2 / 3)), new(peak + 7, gy)], StreetPalette.Hex(0x14121a));
        c.Polygon([new(peak, gy - (h * 2 / 3)), new(peak + 7, gy), new(peak + 10, gy - 6), new(peak + 3, gy - (h / 2))], tarp.Light);
        c.Line(peak + 5, gy - 9, peak + 9, gy - 8, tarp.Deep);
        c.Rect(x + gable + 6 + r.RandiRange(0, 3), gy - 11, 6, 5, tarp.Mid);
        c.Frame(x + gable + 6, gy - 12, 8, 7, tarp.Deep);
        c.Rect(x + 1, gy - 1, w - 2, 1, tarp.Deep);
    }

    // A dome tent with its crossed poles, a mesh window and a zipped door half open.
    private static void DomeTent(PixelCanvas c, int x, int gy, int w, int h, StreetRamp tarp, RandomNumberGenerator r)
    {
        float rx = w / 2f;
        for (int col = 0; col < w; col++)
        {
            float nx = (col + 0.5f - rx) / rx;
            int top = gy - (int)(h * MathF.Pow(MathF.Max(0f, 1f - (nx * nx)), 0.62f));
            Color tone = nx < -0.55f ? tarp.Light : nx < 0.35f ? tarp.Mid : tarp.Dark;
            c.Rect(x + col, top, 1, gy - top, tone);
            c.Set(x + col, top, tarp.Glint);
        }

        int mid = x + (w / 2);
        c.Line(x + 4, gy - 1, mid + 6, gy - h + 3, tarp.Deep);
        c.Line(x + w - 5, gy - 1, mid - 6, gy - h + 3, tarp.Deep);
        c.Polygon([new(mid - 8, gy), new(mid - 6, gy - 12), new(mid - 2, gy - 17), new(mid + 4, gy - 17), new(mid + 8, gy - 12), new(mid + 10, gy)], StreetPalette.Hex(0x14121a));
        c.Polygon([new(mid - 6, gy - 11), new(mid - 2, gy - 16), new(mid - 5, gy)], tarp.Light);
        c.Line(mid - 2, gy - 16, mid - 5, gy - 1, StreetPalette.Steel.Light);

        // A blanket and a pillow show inside.
        c.Rect(mid - 2, gy - 6, 11, 5, cloth[r.RandiRange(0, cloth.Length - 1)]);
        c.Rect(mid + 4, gy - 9, 6, 3, StreetPalette.Hex(0xc8c0ac));
        c.Rect(x + w - 11, gy - 20, 6, 6, tarp.Deep);
        c.Rect(x + w - 10, gy - 19, 4, 4, StreetPalette.Hex(0x23222c));
        c.Rect(x + 2, gy - 1, w - 4, 1, tarp.Deep);
        StreetPaint.Blotch(c, x + 8, gy - 10, 4, 5, tarp.Dark, r, 1f);
    }

    public static void RailHandcar(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp deck = StreetRamp.Hex(s % 2 == 0 ? 0x7a5a36 : 0x5a6a52);
        StreetPaint.Slab(c, 2, gy - 15, 66, 7, deck);
        for (int x = 8; x < 64; x += 10)
        {
            c.Rect(x, gy - 14, 1, 5, deck.Deep);
        }

        // The pump lever rocks on a post in the middle with a grip bar at each end.
        c.Rect(33, gy - 27, 4, 12, StreetPalette.Iron.Mid);
        StreetPaint.Stroke(c, 14, gy - 30, 56, gy - 24, 2, StreetPalette.Wood);
        c.Rect(11, gy - 32, 4, 6, StreetPalette.Rubber.Mid);
        c.Rect(54, gy - 28, 4, 6, StreetPalette.Rubber.Mid);
        c.Rect(18, gy - 21, 12, 5, StreetPalette.Cloth.Mid);
        c.Rect(18, gy - 21, 12, 1, StreetPalette.Cloth.Light);
        foreach (int x in new[] { 10, 58 })
        {
            c.Rect(x - 1, gy - 8, 3, 4, StreetPalette.Iron.Dark);
            Wheel(c, x, gy, 8);
        }

        c.Rect(4, gy - 3, 62, 1, StreetPalette.Steel.Mid);
        StreetPaint.Blotch(c, 40, gy - 12, 14, 3, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void HangingCables(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int w = c.Width;
        c.Rect(2, 0, w - 4, 3, StreetPalette.IronDark.Mid);
        c.Rect(2, 0, w - 4, 1, StreetPalette.Steel.Dark);
        Color[] wires = [StreetPalette.Soot, StreetPalette.Hex(0x3a3a46), StreetPalette.Hex(0x8a2a2a), StreetPalette.Hex(0x2a4a7a)];
        for (int i = 0; i < 5; i++)
        {
            int x0 = 6 + (i * 10);
            int sag = 14 + ((i + s) % 3 * 8) + r.RandiRange(0, 4);
            Color wire = wires[(i + s) % wires.Length];
            int prevX = x0;
            int prevY = 3;
            for (int step = 1; step <= 12; step++)
            {
                float t = step / 12f;
                int x = x0 + (int)(MathF.Sin(t * 3.1f) * (6 + (i % 2 * 3)));
                int y = 3 + (int)(t * sag);
                c.Line(prevX, prevY, x, y, wire);
                prevX = x;
                prevY = y;
            }

            c.Rect(prevX - 1, prevY, 3, 2, wire.Highlighted(0.3f));
        }

        // One cable has come all the way down and lies coiled on the floor with a bare end.
        c.Line(w - 8, 3, w - 8, gy - 6, StreetPalette.Soot, 2);
        c.Ellipse(w - 22, gy - 6, 18, 6, StreetPalette.Soot);
        c.Ellipse(w - 19, gy - 5, 12, 4, StreetPalette.Hex(0x3a3a46));
        c.Rect(w - 14, gy - 3, 4, 2, StreetPalette.Hex(0xb08a4a));
        c.Rect(8, gy - 1, 12, 1, StreetPalette.Soot.WithAlpha(0.6f));
    }

    public static void FloodReflect(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int w = c.Width;
        int h = c.Height;
        c.Ellipse(0, 0, w, h, StreetPalette.Hex(0x101c28).WithAlpha(0.9f));
        c.Ellipse(3, 1, w - 6, h - 2, StreetPalette.Hex(0x1e3448).WithAlpha(0.95f));
        // The dim lamps and pillars of the tunnel stand upside down in the water, broken by ripples.
        for (int i = 0; i < 4; i++)
        {
            int x = 14 + (i * 22) + r.RandiRange(-3, 3);
            c.Rect(x, 2, 2, h - 5, StreetPalette.Hex(0x5a7a90).WithAlpha(0.55f));
            c.Rect(x - 1, 3, 4, 2, StreetPalette.Hex(0x9ab8c8).WithAlpha(0.6f));
        }

        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(6, w - 22);
            int y = r.RandiRange(2, h - 3);
            c.Rect(x, y, r.RandiRange(6, 18), 1, StreetPalette.Hex(0x8ab0d0).WithAlpha(0.6f));
        }

        c.Rect(w / 3, h - 1, w / 3, 1, StreetPalette.Hex(0x2a4a60));
    }

    /// <summary>Paints the run of a drip pipe from the ceiling down to the top of its prop, 8 wide with a clamp every so often.</summary>
    public static PixelCanvas PipeRiser(int height)
    {
        PixelCanvas c = new(8, height);
        StreetPaint.Cyl(c, 1, 0, 6, height, StreetPalette.Steel);
        for (int y = height - 24; y > 0; y -= 32)
        {
            c.Rect(0, y, 8, 2, StreetPalette.Iron.Dark);
        }

        c.Rect(0, 0, 1, height, StreetPalette.Outline);
        c.Rect(7, 0, 1, height, StreetPalette.Outline);
        return c;
    }

    public static void DripPipe(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        StreetPaint.Cyl(c, 10, 0, 6, 30, StreetPalette.Steel);
        c.Rect(8, 8, 10, 2, StreetPalette.Iron.Dark);
        c.Rect(8, 22, 10, 2, StreetPalette.Iron.Dark);
        // An elbow, a handwheel valve and a seam that leaks.
        c.Rect(10, 30, 6, 6, StreetPalette.Steel.Dark);
        StreetPaint.HCyl(c, 10, 34, 12, 5, StreetPalette.Steel);
        c.Ellipse(4, 14, 8, 4, StreetPalette.RustDeep.Mid);
        c.Rect(7, 16, 1, 4, StreetPalette.Iron.Mid);
        c.Rect(6, 15, 3, 1, StreetPalette.RedLight);
        c.Rect(21, 36, 2, 9, StreetPalette.Hex(0x4a7a96).WithAlpha(0.8f));
        c.Rect(22, 38, 1, 4, StreetPalette.Hex(0x9ac4d8));
        c.Rect(13, 18, 1, 8, StreetPalette.Hex(0x3a6a88).WithAlpha(0.6f));
        c.Ellipse(9, gy - 5, 16, 6, StreetPalette.Hex(0x1e2c34).WithAlpha(0.85f));
        c.Ellipse(12, gy - 4, 11, 4, StreetPalette.Hex(0x34505e));
        c.Rect(16, gy - 3, 5, 1, StreetPalette.Hex(0x7aa0b0).WithAlpha(0.7f));
        StreetPaint.Blotch(c, 12, 12, 4, 10, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
        c.Rect(6, gy, 18, 1, StreetPalette.Hex(0x1e2c34).WithAlpha(0.6f));
    }

    public static void EmergencyLight(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = r;
        int gy = Ground(c);
        // A caged lamp whose red lens has gone dull, fed by a conduit that runs down to a junction box.
        c.Rect(9, 12, 4, gy - 22, StreetPalette.IronDark.Mid);
        c.Rect(9, 12, 1, gy - 22, StreetPalette.Steel.Dark);
        StreetPaint.Slab(c, 5, 2, 12, 12, StreetPalette.Steel);
        c.Rect(7, 4, 8, 8, s % 2 == 0 ? StreetPalette.RedLight.Shadowed(0.35f) : StreetPalette.Hex(0x7a7a58));
        c.Rect(8, 5, 2, 2, s % 2 == 0 ? StreetPalette.RedLight.Highlighted(0.1f) : StreetPalette.Hex(0xa0a07a));
        for (int x = 6; x <= 15; x += 3)
        {
            c.Rect(x, 3, 1, 10, StreetPalette.Iron.Dark);
        }

        StreetPaint.Slab(c, 3, gy - 10, 16, 10, StreetPalette.IronDark);
        c.Rect(5, gy - 7, 4, 3, StreetPalette.Rust.Dark);
        c.Rect(13, gy - 8, 3, 3, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void SleepingBags(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        c.Ellipse(0, gy - 4, c.Width, 5, StreetPalette.Soot.WithAlpha(0.35f));
        for (int i = 0; i < 3; i++)
        {
            Color color = cloth[(s + (i * 2)) % cloth.Length];
            int x = 1 + (i * 17);
            int y = gy - 9 + (i % 2);
            c.Ellipse(x, y, 17, 9, color.Shadowed(0.35f));
            c.Ellipse(x, y - 1, 16, 8, color);
            c.Rect(x + 3, y + 1, 10, 1, color.Shadowed(0.25f));
            c.Ellipse(x + 1, y + 1, 5, 5, StreetPalette.Hex(0xb8a88a));
            if (r.Randf() < 0.5f)
            {
                c.Rect(x + 8, y + 4, 6, 1, color.Shadowed(0.3f));
            }
        }

        c.Rect(4, gy, c.Width - 8, 1, StreetPalette.Soot.WithAlpha(0.6f));
    }

    public static void RatNest(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        _ = s;
        int gy = Ground(c);
        c.Ellipse(1, gy - 12, 34, 13, StreetPalette.Hex(0x3a3028));
        c.Ellipse(3, gy - 14, 30, 12, StreetPalette.Hex(0x5a4c3c));
        for (int i = 0; i < 16; i++)
        {
            int x = r.RandiRange(4, 28);
            int y = gy - r.RandiRange(4, 14);
            Color shred = i % 3 == 0 ? StreetPalette.Hex(0xb8b09a) : i % 3 == 1 ? StreetPalette.Hex(0x7a6a58) : StreetPalette.Hex(0x4a5a6a);
            c.Rect(x, y, r.RandiRange(3, 6), 1, shred);
        }

        // Two rats on the rim, one facing out.
        foreach ((int x, int y, bool left) in new[] { (5, gy - 15, false), (23, gy - 11, true) })
        {
            c.Rect(x, y, 6, 3, StreetPalette.Hex(0x4a4448));
            c.Rect(left ? x : x + 5, y - 1, 2, 2, StreetPalette.Hex(0x5a5458));
            c.Set(left ? x : x + 6, y, StreetPalette.RedLight);
            c.Line(left ? x + 6 : x - 4, y + 1, left ? x + 10 : x, y + 2, StreetPalette.Hex(0x8a6a68));
        }

        c.Rect(6, gy, 24, 1, StreetPalette.Soot.WithAlpha(0.6f));
        c.Outline(StreetPalette.Outline);
    }

    public static void SeatBarricade(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] plastic = [StreetPalette.Hex(0xc8702a), StreetPalette.Hex(0x3a6aa0), StreetPalette.Hex(0x8a8a90)];
        // Rows of moulded station seats stood on end and wedged together, with a steel bench frame laid across the top.
        for (int row = 0; row < 3; row++)
        {
            for (int i = 0; i < 4; i++)
            {
                int x = 2 + (i * 15) + (row % 2 * 5);
                int y = gy - 9 - (row * 8);
                if (x + 14 > c.Width - 1)
                {
                    continue;
                }

                Color color = plastic[(s + i + row) % plastic.Length];
                StreetRamp ramp = StreetRamp.Of(color);
                StreetPaint.Slab(c, x, y, 14, 8, ramp);
                c.Rect(x + 2, y + 2, 10, 1, ramp.Deep);
                c.Rect(x + 2, y + 5, 10, 1, ramp.Deep);
            }
        }

        StreetPaint.Stroke(c, 2, gy - 29, c.Width - 3, gy - 31, 2, StreetPalette.Steel);
        c.Rect(c.Width / 2 - 2, gy - 32, 4, 3, StreetPalette.Hex(0xd8b21c));
        c.Line(6, gy - 29, 28, gy - 18, StreetPalette.Hex(0xd8b21c));
        c.Line(30, gy - 31, 52, gy - 20, StreetPalette.Hex(0xd8b21c).Shadowed(0.2f));
        c.Rect(3, gy - 1, c.Width - 6, 2, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void PlatformSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int w = c.Width;
        // A hanging panel on two posts: a colored roundel, an arrow and rows of smudged marks that stand for the names.
        c.Rect(6, 14, 3, gy - 13, StreetPalette.IronDark.Mid);
        c.Rect(w - 9, 14, 3, gy - 13, StreetPalette.IronDark.Mid);
        c.Rect(4, gy - 2, 7, 3, StreetPalette.IronDark.Dark);
        c.Rect(w - 11, gy - 2, 7, 3, StreetPalette.IronDark.Dark);
        StreetPaint.Slab(c, 2, 0, w - 4, 16, StreetRamp.Hex(0x22404a));
        Color line = new[] { StreetPalette.Hex(0xc8402a), StreetPalette.Hex(0x3a8a5a), StreetPalette.Hex(0xd8b21c), StreetPalette.Hex(0x3a6aa0) }[s % 4];
        c.Ellipse(5, 2, 12, 12, line);
        c.Ellipse(8, 5, 6, 6, StreetPalette.Hex(0x22404a));
        c.Polygon([new(w - 18, 8), new(w - 12, 3), new(w - 12, 6), new(w - 6, 6), new(w - 6, 10), new(w - 12, 10), new(w - 12, 13)], StreetPalette.Hex(0xd8d4c4));
        for (int i = 0; i < 2; i++)
        {
            int len = r.RandiRange(10, 16);
            c.Rect(20, 4 + (i * 5), len, 2, StreetPalette.Hex(0xd8d4c4).WithAlpha(0.8f));
        }

        c.Line(4, 15, w - 5, 15, StreetPalette.Soot);
        StreetPaint.Crack(c, 26, 1, 8, StreetPalette.Soot, r, 1, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void StationPoster(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] faded = [StreetPalette.Hex(0xb8584a), StreetPalette.Hex(0x4a78a0), StreetPalette.Hex(0xc8b050), StreetPalette.Hex(0x58886a)];
        // Three posters, one half peeled off, with a stripe of spray paint across them and scraps on the floor.
        for (int i = 0; i < 3; i++)
        {
            int x = 1 + (i * 13);
            int y = 3 + (i % 2 * 4);
            Color color = faded[(s + i) % faded.Length];
            c.Rect(x, y, 12, 26, color.Shadowed(0.15f));
            c.Rect(x, y, 12, 1, color.Highlighted(0.2f));
            if (i == 0)
            {
                c.Ellipse(x + 3, y + 4, 6, 6, StreetPalette.Hex(0xe8dcc0));
                c.Rect(x + 4, y + 11, 4, 8, StreetPalette.Hex(0xe8dcc0));
            }
            else if (i == 1)
            {
                for (int ray = 0; ray < 5; ray++)
                {
                    c.Line(x + 6, y + 12, x + (ray * 3), y + 3, StreetPalette.Hex(0xe8dcc0));
                }
            }
            else
            {
                c.Rect(x + 2, y + 3, 8, 5, StreetPalette.Hex(0xe8dcc0));
                c.Rect(x + 2, y + 10, 8, 1, StreetPalette.Hex(0xe8dcc0));
                c.Rect(x + 2, y + 13, 6, 1, StreetPalette.Hex(0xe8dcc0));
            }

            c.Rect(x + 1, y + 21, 10, 1, StreetPalette.Soot.WithAlpha(0.5f));
            c.Set(x, y, StreetPalette.Hex(0x3e3a3c));
            c.Set(x + 11, y + 25, StreetPalette.Hex(0x3e3a3c));
        }

        c.Polygon([new(26, 3), new(38, 3), new(38, 14), new(34, 9)], StreetPalette.Hex(0x3e3a3c).WithAlpha(0.8f));
        Color paint = new[] { StreetPalette.Hex(0xc8403a), StreetPalette.Hex(0x3a8ac0), StreetPalette.Hex(0xd8c030) }[s % 3];
        c.Line(2, 22, 37, 14, paint, 2);
        c.Line(4, 27, 30, 23, paint.Shadowed(0.2f), 1);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(r.RandiRange(2, 34), gy - r.RandiRange(0, 2), r.RandiRange(3, 6), 1, StreetPalette.Hex(0xb8b09a));
        }

        c.Rect(2, gy - 3, 34, 3, StreetPalette.Hex(0xb8b09a).WithAlpha(0.35f));
        c.Rect(0, gy, 40, 1, StreetPalette.Soot.WithAlpha(0.6f));
    }
}
