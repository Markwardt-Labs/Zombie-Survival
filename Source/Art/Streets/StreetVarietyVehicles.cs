namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the extra road vehicles: taxis, police cars, ambulances, mail and ice cream trucks, an overturned car, a tow truck, a pickup and a motorcycle. The cars and vans reuse the sedan and van bodies with their own paint and decoration.</summary>
internal static class StreetVarietyVehicles
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["taxi"] = Taxi,
        ["police_car"] = PoliceCar,
        ["ambulance"] = Ambulance,
        ["mail_truck"] = MailTruck,
        ["ice_cream_truck"] = IceCreamTruck,
        ["overturned_car"] = OverturnedCar,
        ["tow_truck"] = TowTruck,
        ["pickup"] = Pickup,
        ["motorcycle"] = Motorcycle,
    };

    private static readonly Color dirt = StreetPalette.Hex(0x6a6460);

    public static void Taxi(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp yellow = StreetRamp.Of(StreetPalette.Hex(0xc8a42c).Mixed(dirt, 0.15f));
        StreetVehicles.Sedan(c, r, seed, false, yellow, p =>
        {
            for (int x = 6; x < 88; x += 4)
            {
                p.Rect(x, 26, 2, 2, StreetPalette.Soot);
                p.Rect(x + 2, 26, 2, 2, StreetPalette.Hex(0xd8d0b8));
            }

            StreetPaint.Slab(p, 40, 2, 13, 5, StreetRamp.Hex(0xd8d0b8));
            p.Rect(42, 4, 9, 1, StreetPalette.Soot);
            p.Rect(44, 3, 2, 1, StreetPalette.Soot);
        });
    }

    public static void PoliceCar(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp white = StreetRamp.Of(StreetPalette.Hex(0xc4c8cc).Mixed(dirt, 0.12f));
        StreetVehicles.Sedan(c, r, seed, false, white, p =>
        {
            StreetRamp black = StreetRamp.Hex(0x2a2e38);
            p.Rect(32, 23, 30, 9, black.Mid);
            p.Rect(32, 23, 30, 1, black.Light);
            p.Rect(4, 27, 28, 2, black.Mid);
            p.Rect(62, 27, 26, 2, black.Mid);
            p.Rect(44, 26, 6, 2, StreetPalette.Hex(0xc8c0a0));
            StreetPaint.Slab(p, 41, 2, 12, 5, StreetPalette.IronDark);
            p.Rect(42, 3, 5, 3, StreetPalette.Hex(0xa83a34));
            p.Rect(47, 3, 5, 3, StreetPalette.Hex(0x3a5aa8));
        });
    }

    public static void Ambulance(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp white = StreetRamp.Of(StreetPalette.Hex(0xd0d0cc).Mixed(dirt, 0.12f));
        StreetVehicles.Van(c, r, seed, white, p =>
        {
            Color red = StreetPalette.Hex(0xb03a34);
            p.Rect(32, 11, 4, 13, red);
            p.Rect(28, 15, 12, 4, red);
            p.Rect(32, 11, 1, 13, red.Highlighted(0.2f));
            p.Rect(28, 27, 36, 4, red);
            StreetPaint.Slab(p, 28, 1, 16, 4, StreetPalette.IronDark);
            p.Rect(29, 2, 7, 2, StreetPalette.Hex(0xa83a34));
            p.Rect(36, 2, 7, 2, StreetPalette.Hex(0x3a5aa8));
        });
    }

    public static void MailTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp white = StreetRamp.Of(StreetPalette.Hex(0xd4d0c4).Mixed(dirt, 0.15f));
        StreetVehicles.Van(c, r, seed, white, p =>
        {
            Color blue = StreetPalette.Hex(0x3a5a98);
            p.Rect(3, 27, 60, 4, blue);
            p.Rect(3, 27, 60, 1, blue.Highlighted(0.25f));
            p.Rect(3, 30, 60, 1, blue.Shadowed(0.3f));
            p.Rect(18, 11, 26, 11, white.Mid);
            p.Polygon([new(22, 12), new(40, 12), new(36, 20), new(26, 20)], blue);
            p.Rect(30, 14, 4, 4, white.Light);
            p.Rect(46, 36, 8, 1, blue);
        });
    }

    public static void IceCreamTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        Color[] bodies = [StreetPalette.Hex(0xe0d4b0), StreetPalette.Hex(0xb8d4d8), StreetPalette.Hex(0xe8c8d0)];
        StreetRamp body = StreetRamp.Of(bodies[seed % 3].Mixed(dirt, 0.15f));
        StreetVehicles.Van(c, r, seed, body, p =>
        {
            Color pink = StreetPalette.Hex(0xc8607a);
            p.Rect(3, 36, 60, 4, pink);
            p.Rect(3, 36, 60, 1, pink.Highlighted(0.25f));
            p.Rect(14, 9, 38, 24, body.Mid);
            p.Polygon([new(26, 22), new(40, 22), new(33, 38)], StreetPalette.Hex(0xc89a58));
            p.Line(28, 24, 33, 36, StreetPalette.Hex(0xa87a3a), 1);
            p.Line(38, 24, 33, 36, StreetPalette.Hex(0xa87a3a), 1);
            p.Ellipse(25, 14, 16, 11, pink);
            p.Ellipse(27, 8, 12, 9, StreetPalette.Hex(0xe8e0c8));
            p.Rect(28, 10, 3, 2, StreetPalette.Hex(0xf8f0e0));
            p.Rect(33, 4, 2, 3, StreetPalette.RedLight);
            StreetPaint.Slab(p, 46, 1, 12, 4, StreetPalette.IronDark);
            p.Rect(48, 2, 8, 1, StreetPalette.Steel.Light);
        });
    }

    public static void OverturnedCar(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        PixelCanvas car = new(c.Width, c.Height);
        StreetVehicles.Sedan(car, r, seed + 1, false);
        car.Image.FlipY();
        c.Blit(car, 0, 5);
        StreetPaint.Blotch(c, 30, 12, 8, 2, StreetPalette.Hex(0x1e1c22), r, 0.9f);
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(10, 80), c.Height - 2 - r.RandiRange(0, 2), StreetPalette.Hex(0xa8c0d0));
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void TowTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp cab = StreetRamp.Of(new[] { StreetPalette.Hex(0xb8483a), StreetPalette.Hex(0xc8a42c), StreetPalette.Hex(0xd0d0c8) }[seed % 3].Mixed(dirt, 0.12f));
        StreetRamp yellow = StreetRamp.Hex(0xc8a028);
        StreetPaint.Slab(c, 2, 36, 76, 6, StreetPalette.IronDark);
        StreetPaint.Slab(c, 6, 42, 70, 6, StreetPalette.Iron);
        c.Rect(2, 36, 76, 1, StreetPalette.Steel.Mid);
        for (int x = 8; x < 76; x += 9)
        {
            c.Rect(x, 37, 1, 5, StreetPalette.Iron.Deep);
        }

        StreetPaint.Stroke(c, 64, 36, 40, 8, 4, yellow);
        StreetPaint.Stroke(c, 70, 36, 48, 14, 3, yellow);
        c.Line(41, 10, 41, 26, StreetPalette.Iron.Light, 1);
        c.Rect(39, 26, 5, 3, StreetPalette.Steel.Mid);
        c.Polygon([new(78, 50), new(78, 14), new(84, 8), new(100, 8), new(108, 22), new(114, 28), new(116, 50)], cab.Mid);
        c.Polygon([new(84, 11), new(98, 11), new(104, 22), new(84, 22)], StreetPalette.Glass.Dark);
        c.Rect(84, 11, 14, 1, StreetPalette.Glass.Light);
        c.Rect(78, 14, 1, 36, cab.Deep);
        c.Rect(80, 30, 34, 1, cab.Light);
        c.Rect(80, 31, 34, 1, cab.Dark);
        c.Rect(98, 22, 1, 28, cab.Deep);
        c.Rect(113, 36, 3, 4, StreetPalette.Hex(0xc8c0a0));
        StreetPaint.Slab(c, 80, 4, 16, 4, StreetPalette.IronDark);
        c.Rect(82, 5, 5, 2, StreetPalette.Hex(0xc87a28));
        c.Rect(89, 5, 5, 2, StreetPalette.Hex(0xc87a28));
        StreetPaint.Slab(c, 112, 46, 8, 5, StreetPalette.Iron);
        StreetVehicles.Wheel(c, 22, gy, 8, false, false, cab, 48);
        StreetVehicles.Wheel(c, 44, gy, 8, seed == 2, false, cab, 48);
        StreetVehicles.Wheel(c, 98, gy, 8, false, false, cab, 48);
        c.Outline(StreetPalette.Outline);
    }

    public static void Pickup(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[((seed * 3) + 1) % StreetPalette.CarPaints.Length].Mixed(dirt, 0.12f));
        StreetPaint.Slab(c, 2, 24, 50, 18, paint);
        c.Rect(4, 26, 46, 3, paint.Deep);
        c.Rect(4, 29, 46, 1, paint.Dark);
        c.Polygon([new(50, 42), new(50, 18), new(54, 12), new(70, 12), new(80, 24), new(94, 25), new(98, 29), new(98, 42)], paint.Mid);
        c.Polygon([new(57, 15), new(68, 15), new(76, 24), new(57, 24)], StreetPalette.Glass.Dark);
        c.Rect(57, 15, 11, 1, StreetPalette.Glass.Light);
        c.Rect(50, 12, 1, 30, paint.Deep);
        c.Rect(54, 26, 1, 15, paint.Deep);
        c.Rect(82, 26, 1, 14, paint.Deep);
        c.Rect(56, 31, 4, 1, paint.Glint);
        c.Rect(96, 30, 3, 5, StreetPalette.Hex(0xc8c0a0));
        c.Rect(2, 28, 2, 4, StreetPalette.RedLight.Shadowed(0.5f));
        StreetPaint.Slab(c, 0, 38, 4, 5, StreetPalette.Iron);
        StreetPaint.Slab(c, 96, 38, 4, 5, StreetPalette.Iron);
        if (seed % 3 != 1)
        {
            StreetPaint.Slab(c, 6, 14, 14, 10, StreetRamp.Hex(0x8a6a3a));
            StreetPaint.Slab(c, 22, 18, 12, 6, StreetRamp.Hex(0x6a7a5a));
            c.Rect(10, 17, 6, 1, StreetPalette.Hex(0xc8b890));
        }
        else
        {
            StreetPaint.Disc(c, 10, 14, 11, 11, StreetPalette.Rubber);
            c.Ellipse(13, 17, 5, 5, StreetPalette.Steel.Mid);
        }

        StreetVehicles.Wheel(c, 20, gy, 7, false, false, paint, 42);
        StreetVehicles.Wheel(c, 78, gy, 7, seed == 2, false, paint, 42);
        c.Outline(StreetPalette.Outline);
    }

    public static void Motorcycle(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp paint = StreetRamp.Of(new[] { StreetPalette.Hex(0xa83a34), StreetPalette.Hex(0x2e4a6a), StreetPalette.Hex(0x3a3a42) }[seed % 3]);
        StreetPaint.Disc(c, 2, gy - 11, 12, 12, StreetPalette.Rubber);
        c.Ellipse(5, gy - 8, 6, 6, StreetPalette.Steel.Mid);
        StreetPaint.Disc(c, 26, gy - 11, 12, 12, StreetPalette.Rubber);
        c.Ellipse(29, gy - 8, 6, 6, StreetPalette.Steel.Mid);
        StreetPaint.Stroke(c, 8, gy - 6, 18, 12, 2, StreetPalette.Iron);
        StreetPaint.Stroke(c, 18, 12, 31, gy - 6, 2, StreetPalette.Steel);
        StreetPaint.Slab(c, 14, 5, 12, 6, paint);
        StreetPaint.Slab(c, 6, 8, 9, 3, StreetPalette.Rubber);
        StreetPaint.Slab(c, 15, 12, 9, 6, StreetPalette.Iron);
        c.Line(25, 5, 29, 2, StreetPalette.Steel.Mid, 1);
        c.Rect(28, 1, 3, 2, StreetPalette.Steel.Light);
        c.Line(5, gy - 4, 14, gy - 3, StreetPalette.Steel.Dark, 2);
        if (seed == 2)
        {
            c.Line(10, 8, 6, 6, StreetPalette.Iron.Mid, 1);
        }

        c.Outline(StreetPalette.Outline);
    }
}
