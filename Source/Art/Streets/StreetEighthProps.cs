namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the seventh round street props (code name eighth): emergency and transport vehicles, boats, street signs and flags, trees and bushes, park furniture, playground and graveyard pieces and district fixtures. The nature, park and fixture painters are in <see cref="StreetEighthNature"/>.</summary>
internal static class StreetEighthProps
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["fire_engine"] = FireEngine,
        ["school_bus"] = SchoolBus,
        ["box_truck"] = BoxTruck,
        ["utility_trailer"] = UtilityTrailer,
        ["tram_car"] = TramCar,
        ["boxcar"] = Boxcar,
        ["jet_skis"] = JetSkis,
        ["swamped_dinghy"] = SwampedDinghy,
        ["street_name_sign"] = StreetNameSign,
        ["direction_post"] = DirectionPost,
        ["banner_poles"] = BannerPoles,
        ["flag_row"] = FlagRow,
        ["road_closed_sign"] = RoadClosedSign,
        ["bus_stop_pole"] = BusStopPole,
        ["evac_route_sign"] = EvacRouteSign,
        ["welcome_billboard"] = WelcomeBillboard,
    };

    private static int Ground(PixelCanvas c)
        => c.Height - 1;

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Set(cx - 1, gy - (d / 2), StreetPalette.Steel.Light);
    }

    private static void Windows(PixelCanvas c, int x, int y, int count, int w, int h, int gap)
    {
        for (int i = 0; i < count; i++)
        {
            c.Rect(x + (i * (w + gap)), y, w, h, StreetPalette.Glass.Dark);
            c.Rect(x + (i * (w + gap)), y, w, 1, StreetPalette.Glass.Light);
        }
    }

    public static void FireEngine(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp red = StreetRamp.Hex(s % 3 == 1 ? 0xc8b020 : s % 3 == 2 ? 0xb8b8b4 : 0xb02a24);
        int w = c.Width - 2;
        c.Rect(2, gy - 36, w - 36, 28, red.Mid);
        c.Rect(2, gy - 36, w - 36, 2, red.Light);
        c.Rect(2, gy - 12, w - 36, 4, red.Dark);
        c.Polygon([new(w - 36, gy - 40), new(w - 12, gy - 40), new(w - 2, gy - 26), new(w - 2, gy - 8), new(w - 36, gy - 8)], red.Mid);
        c.Polygon([new(w - 33, gy - 37), new(w - 14, gy - 37), new(w - 6, gy - 26), new(w - 33, gy - 26)], StreetPalette.Glass.Dark);
        c.Rect(w - 33, gy - 37, 19, 1, StreetPalette.Glass.Light);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 24), gy - 30, 20, 14, red.Dark);
            c.Rect(8 + (i * 24), gy - 30, 20, 1, red.Deep);
            c.Rect(14 + (i * 24), gy - 24, 8, 2, StreetPalette.Steel.Mid);
        }

        c.Rect(2, gy - 42, w - 38, 4, StreetPalette.Steel.Dark);
        for (int x = 6; x < w - 40; x += 6)
        {
            c.Line(x, gy - 42, x + 3, gy - 38, StreetPalette.Steel.Light, 1);
        }

        c.Rect(w - 28, gy - 46, 10, 6, StreetPalette.Hex(0xd04030));
        c.Rect(w - 26, gy - 46, 3, 2, StreetPalette.Hex(0xe8e8d0));
        c.Rect(2, gy - 11, w, 1, StreetPalette.Steel.Mid);
        c.Rect(w - 3, gy - 14, 3, 3, StreetPalette.Hex(0xe8d890));
        Wheel(c, 26, gy, 16);
        Wheel(c, 56, gy, 16);
        Wheel(c, w - 28, gy, 16);
        if (s % 2 == 0)
        {
            StreetPaint.Blotch(c, 40, gy - 24, 18, 5, StreetPalette.Soot, r, 0.9f);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void SchoolBus(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp yellow = StreetRamp.Hex(s % 3 == 1 ? 0xc89a1c : 0xd8b21c);
        int w = c.Width - 3;
        c.Polygon([new(2, gy - 6), new(2, 6), new(6, 3), new(w - 14, 3), new(w - 2, 18), new(w, 24), new(w, gy - 6)], yellow.Mid);
        c.Rect(4, 4, w - 18, 1, yellow.Light);
        c.Rect(3, gy - 10, w - 2, 3, yellow.Dark);
        c.Rect(3, 28, w - 4, 2, StreetPalette.Soot);
        c.Rect(3, 34, w - 4, 1, StreetPalette.Soot);
        for (int x = 8; x < w - 34; x += 14)
        {
            c.Rect(x, 9, 11, 14, StreetPalette.Glass.Dark);
            c.Rect(x, 9, 11, 1, StreetPalette.Glass.Light);
            c.Rect(x + 5, 9, 1, 14, yellow.Dark);
        }

        c.Polygon([new(w - 30, 9), new(w - 16, 9), new(w - 6, 20), new(w - 30, 20)], StreetPalette.Glass.Dark);
        c.Rect(w - 28, 24, 12, gy - 30, yellow.Dark);
        c.Rect(w - 27, 25, 4, gy - 32, StreetPalette.Glass.Dark);
        c.Rect(w - 22, 25, 4, gy - 32, StreetPalette.Glass.Dark);
        PixelText.Draw(c, "SCHOOL BUS", 14, 30, StreetPalette.Soot);
        c.Rect(w - 20, 1, 4, 2, StreetPalette.RedLight);
        c.Rect(w - 2, 28, 2, 4, StreetPalette.Hex(0xe8d890));
        c.Rect(w - 12, 6, 2, 2, StreetPalette.Hex(0xe84a30));
        c.Rect(0, gy - 6, w + 3, 3, StreetPalette.Iron.Deep);
        Wheel(c, 28, gy, 15);
        Wheel(c, w - 34, gy, 15);
        if (s % 3 == 2)
        {
            c.Rect(18, 12, 8, 8, StreetPalette.Glass.Deep);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void BoxTruck(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] boxes = [StreetPalette.Hex(0xe0dcd0), StreetPalette.Hex(0x3a5a8a), StreetPalette.Hex(0xc0463a), StreetPalette.Hex(0x4a7a52), StreetPalette.Hex(0xd8c050), StreetPalette.Hex(0x909498)];
        StreetRamp box = StreetRamp.Of(boxes[s % boxes.Length].Mixed(StreetPalette.Soot, 0.1f));
        StreetRamp cab = StreetRamp.Hex(0x8a8e96);
        int w = c.Width - 2;
        c.Rect(2, gy - 52, w - 34, 44, box.Mid);
        c.Rect(2, gy - 52, w - 34, 2, box.Light);
        c.Rect(2, gy - 12, w - 34, 4, box.Dark);
        for (int x = 14; x < w - 40; x += 20)
        {
            c.Rect(x, gy - 50, 1, 38, box.Dark);
        }

        if (s % 2 == 0)
        {
            c.Rect(w - 52, gy - 48, 14, 36, box.Dark);
            c.Rect(w - 51, gy - 47, 12, 8, box.Mid.Mixed(StreetPalette.Soot, 0.3f));
        }
        else
        {
            c.Rect(6, gy - 26, 40, 10, box.Dark);
            PixelText.Draw(c, "PARCEL", 9, gy - 24, box.Glint);
        }

        c.Polygon([new(w - 32, gy - 36), new(w - 14, gy - 36), new(w - 2, gy - 22), new(w - 2, gy - 8), new(w - 32, gy - 8)], cab.Mid);
        c.Polygon([new(w - 29, gy - 33), new(w - 16, gy - 33), new(w - 7, gy - 23), new(w - 29, gy - 23)], StreetPalette.Glass.Dark);
        c.Rect(w - 3, gy - 14, 3, 3, StreetPalette.Hex(0xe8d890));
        c.Rect(2, gy - 9, w, 2, StreetPalette.Iron.Deep);
        Wheel(c, 22, gy, 14);
        Wheel(c, w - 26, gy, 14);
        c.Outline(StreetPalette.Outline);
    }

    public static void UtilityTrailer(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp metal = StreetRamp.Hex(s == 1 ? 0x4a5a3a : 0x5a5e68);
        int w = c.Width;
        c.Rect(6, gy - 14, w - 20, 3, metal.Dark);
        c.Rect(6, gy - 22, 2, 9, metal.Mid);
        c.Rect(w - 16, gy - 22, 2, 9, metal.Mid);
        c.Rect(6, gy - 22, w - 20, 2, metal.Light);
        c.Line(w - 14, gy - 12, w - 2, gy - 8, metal.Dark, 2);
        c.Rect(w - 4, gy - 9, 3, 3, StreetPalette.Steel.Mid);
        int load = s % 3;
        if (load == 0)
        {
            for (int i = 0; i < 4; i++)
            {
                StreetPaint.Slab(c, 10 + (i * 15), gy - 32, 13, 11, StreetPalette.Wood);
            }
        }
        else if (load == 1)
        {
            StreetPaint.Slab(c, 12, gy - 32, w - 40, 10, StreetPalette.Cloth);
            c.Line(14, gy - 32, w - 30, gy - 22, StreetPalette.Cloth.Dark, 1);
        }
        else
        {
            StreetPaint.Puff(c, 30, gy - 26, 18, 6, StreetPalette.Leaf);
            StreetPaint.Puff(c, 56, gy - 25, 16, 6, StreetPalette.Leaf);
        }

        Wheel(c, w / 2 - 6, gy, 12);
        c.Outline(StreetPalette.Outline);
    }

    public static void TramCar(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp paint = StreetRamp.Hex(s % 3 == 0 ? 0x2c6a44 : s % 3 == 1 ? 0xa83a2c : 0x3a5a8a);
        int w = c.Width - 2;
        c.Polygon([new(2, gy - 8), new(2, 14), new(8, 8), new(w - 8, 8), new(w - 1, 14), new(w - 1, gy - 8)], paint.Mid);
        c.Rect(6, 9, w - 14, 1, paint.Light);
        c.Rect(2, 40, w - 3, 5, StreetPalette.Hex(0xe8e0c8));
        c.Rect(2, gy - 12, w - 3, 3, paint.Dark);
        Windows(c, 8, 18, (w - 20) / 22, 18, 18, 4);
        c.Rect(w / 2 - 6, 16, 12, gy - 24, paint.Dark);
        c.Rect(w / 2 - 4, 18, 3, gy - 28, StreetPalette.Glass.Dark);
        c.Rect(w / 2 + 1, 18, 3, gy - 28, StreetPalette.Glass.Dark);
        c.Rect(w / 2 - 1, 0, 2, 9, StreetPalette.Iron.Mid);
        c.Line(w / 2 - 14, 0, w / 2 + 14, 0, StreetPalette.Iron.Mid, 1);
        c.Rect(w - 3, 28, 2, 6, StreetPalette.Hex(0xe8d890));
        c.Rect(0, gy - 3, c.Width, 2, StreetPalette.Iron.Deep);
        for (int x = 4; x < w - 4; x += 8)
        {
            c.Rect(x, gy - 1, 4, 1, StreetPalette.Rust.Dark);
        }

        Wheel(c, 24, gy - 2, 10);
        Wheel(c, w - 26, gy - 2, 10);
        c.Outline(StreetPalette.Outline);
    }

    public static void Boxcar(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp car = StreetRamp.Hex(s % 3 == 0 ? 0x7a3a2a : s % 3 == 1 ? 0x4a5a4a : 0x8a7a5a);
        int w = c.Width - 2;
        c.Rect(2, 8, w - 3, gy - 20, car.Mid);
        c.Rect(2, 8, w - 3, 2, car.Light);
        for (int x = 8; x < w - 4; x += 5)
        {
            c.Rect(x, 11, 1, gy - 26, car.Dark);
        }

        c.Rect(w / 2 - 20, 14, 40, gy - 28, car.Dark);
        c.Frame(w / 2 - 20, 14, 40, gy - 28, car.Deep);
        c.Rect(w / 2 - 1, 14, 2, gy - 28, car.Deep);
        c.Rect(w / 2 - 16, gy - 38, 8, 2, StreetPalette.Steel.Mid);
        PixelText.Draw(c, "FREIGHT", 6, 18, car.Glint);
        c.Rect(2, gy - 12, w - 3, 4, StreetPalette.Iron.Deep);
        c.Rect(0, gy - 8, 3, 3, StreetPalette.Iron.Mid);
        c.Rect(c.Width - 3, gy - 8, 3, 3, StreetPalette.Iron.Mid);
        if (s % 2 == 0)
        {
            StreetPaint.Blotch(c, 30, 30, 20, 6, StreetPalette.Rust.Mid, r, 0.9f);
        }

        Wheel(c, 20, gy, 9);
        Wheel(c, 34, gy, 9);
        Wheel(c, w - 36, gy, 9);
        Wheel(c, w - 22, gy, 9);
        c.Outline(StreetPalette.Outline);
    }

    public static void JetSkis(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        for (int i = 0; i < 2; i++)
        {
            StreetRamp hull = StreetRamp.Hex(i == 0 ? (s == 0 ? 0xd0a020 : 0x2a8aa0) : 0xc03a34);
            int x = 2 + (i * 32);
            c.Polygon([new(x, gy - 8), new(x + 6, gy - 14), new(x + 26, gy - 14), new(x + 30, gy - 8), new(x + 24, gy - 2), new(x + 4, gy - 2)], hull.Mid);
            c.Rect(x + 6, gy - 14, 20, 2, hull.Light);
            c.Rect(x + 8, gy - 20, 12, 7, StreetPalette.Soot);
            c.Rect(x + 8, gy - 20, 12, 1, StreetPalette.Steel.Mid);
            c.Rect(x + 20, gy - 24, 2, 8, StreetPalette.Steel.Dark);
            c.Rect(x + 17, gy - 24, 7, 2, StreetPalette.Steel.Mid);
            c.Rect(x + 4, gy - 6, 22, 1, hull.Dark);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void SwampedDinghy(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp wood = s == 1 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        c.Polygon([new(2, gy - 16), new(16, gy - 8), new(66, gy - 8), new(78, gy - 18), new(70, gy - 16), new(10, gy - 16)], wood.Mid);
        c.Polygon([new(10, gy - 12), new(70, gy - 12), new(64, gy - 1), new(18, gy - 1)], wood.Dark);
        for (int x = 18; x < 64; x += 6)
        {
            c.Rect(x, gy - 8, 1, 5, wood.Deep);
        }

        c.Rect(12, gy - 11, 54, 3, StreetPalette.Glass.Mid.WithAlpha(0.8f));
        c.Rect(38, gy - 28, 2, 18, wood.Light);
        c.Rect(36, gy - 28, 6, 2, wood.Mid);
        c.Line(40, gy - 28, 62, gy - 14, StreetPalette.Cloth.Mid, 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void StreetNameSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 16, gy - 62, 3, 62, StreetPalette.Iron);
        StreetPaint.Slab(c, 13, gy - 5, 9, 5, StreetPalette.Concrete);
        string[] names = ["MAIN ST", "OAK AVE", "ELM RD", "5TH ST", "PARK BLVD", "CEDAR LN"];
        string[] second = ["1ST AVE", "MILL RD", "HIGH ST", "LAKE DR", "KING ST", "ROSE CT"];
        Color board = s == 1 ? StreetPalette.Hex(0x2a6a3a) : StreetPalette.Hex(0x2a5a9a);
        for (int i = 0; i < 2; i++)
        {
            int y = gy - 66 + (i * 10);
            int x = i == 0 ? 2 : 6;
            c.Rect(x, y, 34, 9, StreetPalette.Soot);
            c.Rect(x + 1, y + 1, 32, 7, i == 0 ? board : board.Shadowed(0.15f));
            PixelText.Draw(c, i == 0 ? names[r.RandiRange(0, names.Length - 1)] : second[r.RandiRange(0, second.Length - 1)], x + 3, y + 2, StreetPalette.Hex(0xf0f0e0));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void DirectionPost(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 16, gy - 70, 4, 70, StreetPalette.WoodGrey);
        StreetPaint.Slab(c, 12, gy - 4, 12, 4, StreetPalette.Concrete);
        (string Text, Color Color)[] arms = [("CLINIC", StreetPalette.Hex(0x3a6aa0)), ("SHELTER", StreetPalette.Hex(0x4a8a52)), ("CENTER", StreetPalette.Hex(0xa05a2a)), ("EXIT 4", StreetPalette.Hex(0x3a6a3a)), ("DOCKS", StreetPalette.Hex(0x3a5a7a)), ("CAMP", StreetPalette.Hex(0x7a6a3a))];
        for (int i = 0; i < 3; i++)
        {
            (string text, Color color) = arms[(s + (i * 2)) % arms.Length];
            bool left = (i + s) % 2 == 0;
            int y = gy - 68 + (i * 11);
            // Both arms run nearly the whole width, so that a name of seven letters stays on its board.
            c.Polygon(left ? [new(1, y + 4), new(6, y), new(35, y), new(35, y + 9), new(6, y + 9)] : [new(1, y), new(30, y), new(35, y + 4), new(30, y + 9), new(1, y + 9)], color);
            PixelText.Draw(c, text, left ? 7 : 3, y + 2, StreetPalette.Hex(0xf4f0dc));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void BannerPoles(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] colors = [StreetPalette.Hex(0xa83a34), StreetPalette.Hex(0x3a5a9a), StreetPalette.Hex(0xd0a020), StreetPalette.Hex(0x3a8a5a), StreetPalette.Hex(0x7a3a8a)];
        for (int i = 0; i < 2; i++)
        {
            int x = 8 + (i * 46);
            StreetPaint.Cyl(c, x, gy - 80, 3, 80, StreetPalette.Iron);
            StreetPaint.Slab(c, x - 3, gy - 4, 9, 4, StreetPalette.Concrete);
            c.Rect(x - 4, gy - 76, 12, 2, StreetPalette.Iron.Mid);
            Color color = colors[(s + (i * 2)) % colors.Length];
            c.Polygon([new(x - 2, gy - 74), new(x + 7, gy - 74), new(x + 7, gy - 38), new(x + 2, gy - 44), new(x - 2, gy - 38)], color);
            c.Rect(x - 2, gy - 74, 9, 1, color.Lightened(0.25f));
            c.Rect(x, gy - 66, 5, 5, color.Lightened(0.35f));
            c.Rect(x + 1, gy - 58, 3, 3, color.Shadowed(0.3f));
            if (r.Randf() < 0.4f)
            {
                c.Line(x - 2, gy - 50, x + 6, gy - 56, StreetPalette.Soot, 1);
            }
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void FlagRow(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color[] flags = [StreetPalette.Hex(0xb02a2a), StreetPalette.Hex(0x2a4a9a), StreetPalette.Hex(0xd8d8d0), StreetPalette.Hex(0x2a7a3a), StreetPalette.Hex(0xd0a020)];
        for (int i = 0; i < 3; i++)
        {
            int x = 4 + (i * 25);
            StreetPaint.Cyl(c, x, gy - 78, 3, 78, StreetPalette.Steel);
            c.Rect(x - 1, gy - 78, 5, 3, StreetPalette.Hex(0xd0a020));
            Color color = flags[(s + i) % flags.Length];
            bool torn = r.Randf() < 0.5f;
            c.Polygon(torn ? [new(x + 3, gy - 76), new(x + 22, gy - 74), new(x + 17, gy - 68), new(x + 22, gy - 62), new(x + 3, gy - 56)] : [new(x + 3, gy - 76), new(x + 24, gy - 72), new(x + 24, gy - 58), new(x + 3, gy - 56)], color);
            c.Rect(x + 3, gy - 76, 10, 5, flags[(s + i + 1) % flags.Length]);
            c.Line(x + 3, gy - 64, x + 18, gy - 63, color.Lightened(0.3f), 1);
        }

        c.Rect(4, gy - 3, 54, 3, StreetPalette.Concrete.Mid);
        c.Outline(StreetPalette.Outline);
    }

    public static void RoadClosedSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp orange = StreetRamp.Hex(0xd86a1c);
        c.Rect(4, gy - 36, 3, 36, StreetPalette.Steel.Mid);
        c.Rect(c.Width - 8, gy - 36, 3, 36, StreetPalette.Steel.Mid);
        c.Rect(0, gy - 3, 12, 3, StreetPalette.Iron.Dark);
        c.Rect(c.Width - 12, gy - 3, 12, 3, StreetPalette.Iron.Dark);
        for (int i = 0; i < 2; i++)
        {
            int y = gy - 32 + (i * 12);
            c.Rect(2, y, c.Width - 4, 9, StreetPalette.Hex(0xe8e8e0));
            // Slanted stripes painted inside the board only.
            for (int row = 0; row < 9; row++)
            {
                for (int x = 2; x < c.Width - 2; x++)
                {
                    if ((x - 2 + (row / 2) - (i * 5) + 10) % 10 < 5)
                    {
                        c.Set(x, y + row, orange.Mid);
                    }
                }
            }
        }

        c.Rect(c.Width / 2 - 14, gy - 46, 28, 12, StreetPalette.Soot);
        c.Rect(c.Width / 2 - 13, gy - 45, 26, 10, orange.Mid);
        PixelText.Draw(c, s % 2 == 0 ? "CLOSED" : "DETOUR", c.Width / 2 - 11, gy - 43, StreetPalette.Soot);
        c.Outline(StreetPalette.Outline);
    }

    public static void BusStopPole(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 9, gy - 56, 3, 56, StreetPalette.Steel);
        StreetPaint.Slab(c, 6, gy - 4, 9, 4, StreetPalette.Concrete);
        c.Rect(2, gy - 64, 18, 16, StreetPalette.Soot);
        c.Rect(3, gy - 63, 16, 14, StreetPalette.Hex(s == 1 ? 0xd0a020 : 0x2a5a9a));
        c.Ellipse(6, gy - 62, 10, 8, StreetPalette.Hex(0xf0f0e0));
        c.Rect(10, gy - 60, 2, 4, StreetPalette.Soot);
        PixelText.Draw(c, "BUS", 5, gy - 53, StreetPalette.Hex(0xf0f0e0));
        c.Rect(4, gy - 46, 14, 8, StreetPalette.Hex(0xe8e4d4));
        c.Rect(5, gy - 45, 12, 1, StreetPalette.Soot);
        c.Rect(5, gy - 43, 8, 1, StreetPalette.Steel.Dark);
        c.Rect(5, gy - 41, 10, 1, StreetPalette.Steel.Dark);
        c.Outline(StreetPalette.Outline);
    }

    public static void EvacRouteSign(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 13, gy - 58, 3, 58, StreetPalette.Iron);
        StreetPaint.Slab(c, 10, gy - 4, 10, 4, StreetPalette.Concrete);
        c.Rect(2, gy - 70, 26, 26, StreetPalette.Soot);
        c.Rect(3, gy - 69, 24, 24, StreetPalette.Hex(s == 2 ? 0xd0a020 : 0x2a6a4a));
        c.Polygon([new(7, gy - 54), new(15, gy - 62), new(23, gy - 54), new(18, gy - 54), new(18, gy - 48), new(12, gy - 48), new(12, gy - 54)], StreetPalette.Hex(0xf4f0dc));
        PixelText.Draw(c, "EVAC", 5, gy - 68, StreetPalette.Hex(0xf4f0dc));
        if (s == 1)
        {
            c.Line(4, gy - 68, 26, gy - 46, StreetPalette.RedLight, 1);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void WelcomeBillboard(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetPaint.Cyl(c, 10, gy - 30, 4, 30, StreetPalette.WoodDark);
        StreetPaint.Cyl(c, c.Width - 14, gy - 30, 4, 30, StreetPalette.WoodDark);
        StreetPaint.Slab(c, 2, gy - 72, c.Width - 4, 40, StreetPalette.WoodDark);
        Color face = s switch { 0 => StreetPalette.Hex(0x2a6a4a), 1 => StreetPalette.Hex(0x2a4a7a), _ => StreetPalette.Hex(0x7a2a2a) };
        c.Rect(5, gy - 69, c.Width - 10, 34, face);
        c.Frame(7, gy - 67, c.Width - 14, 30, StreetPalette.Hex(0xe8dca0));
        PixelText.DrawCentered(c, "WELCOME", c.Width / 2, gy - 63, StreetPalette.Hex(0xf4f0dc));
        PixelText.DrawCentered(c, "TO TOWN", c.Width / 2, gy - 55, StreetPalette.Hex(0xe8dca0));
        PixelText.DrawCentered(c, "POP 3400", c.Width / 2, gy - 47, StreetPalette.Hex(0xd0d0c0));
        if (s == 2)
        {
            c.Rect(52, gy - 69, 30, 34, StreetPalette.Soot.WithAlpha(0.45f));
        }

        c.Outline(StreetPalette.Outline);
    }
}
