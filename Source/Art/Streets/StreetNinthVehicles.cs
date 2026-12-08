namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eight vehicles (code name ninth): a box ambulance, a paramedic SUV, a police SUV and van, a stake bed pickup, a tractor, a golf cart, a flatbed tow truck, a cement mixer and an armoured carrier. The cars and vans reuse the sedan and van bodies with their own paint.</summary>
internal static class StreetNinthVehicles
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["ambulance_boxy"] = AmbulanceBoxy,
        ["paramedic_suv"] = ParamedicSuv,
        ["police_cruiser_suv"] = PoliceSuv,
        ["police_van"] = PoliceVan,
        ["stake_pickup"] = StakePickup,
        ["tractor"] = Tractor,
        ["golf_cart"] = GolfCart,
        ["flatbed_tow"] = FlatbedTow,
        ["cement_mixer"] = CementMixer,
        ["armored_carrier"] = ArmoredCarrier,
    };

    private static readonly Color dirt = StreetPalette.Hex(0x6a6460);

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Rect(cx - 1, gy - (d / 2), 2, 2, StreetPalette.Steel.Light);
    }

    public static void AmbulanceBoxy(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp white = StreetRamp.Of(StreetPalette.Hex(seed % 3 == 1 ? 0xd8c860 : 0xd6d6d0).Mixed(dirt, 0.12f));
        StreetVehicles.Van(c, r, seed, white, p =>
        {
            Color orange = StreetPalette.Hex(0xd86a20);
            p.Rect(3, 22, 98, 3, orange);
            p.Rect(3, 36, 98, 2, orange.Shadowed(0.2f));
            Color blue = StreetPalette.Hex(0x2e5aa8);
            p.Rect(54, 8, 3, 11, blue);
            p.Rect(50, 12, 11, 3, blue);
            p.Line(51, 9, 60, 18, blue, 1);
            p.Line(60, 9, 51, 18, blue, 1);
            StreetPaint.Slab(p, 24, 1, 22, 4, StreetPalette.IronDark);
            p.Rect(25, 2, 10, 2, StreetPalette.Hex(0xa83a34));
            p.Rect(35, 2, 10, 2, StreetPalette.Hex(0xc8c8c0));
            PixelText.Draw(p, "EMS", 8, 28, StreetPalette.Soot);
        });
    }

    public static void ParamedicSuv(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp body = StreetRamp.Of(StreetPalette.Hex(seed % 2 == 0 ? 0xc8402a : 0xdcdcd4).Mixed(dirt, 0.14f));
        StreetVehicles.Sedan(c, r, seed, false, body, p =>
        {
            Color green = StreetPalette.Hex(0x3a9a5a);
            p.Rect(4, 27, 84, 2, green);
            p.Rect(36, 14, 3, 8, green);
            p.Rect(33, 17, 9, 2, green);
            StreetPaint.Slab(p, 40, 2, 14, 4, StreetPalette.IronDark);
            p.Rect(41, 3, 6, 2, StreetPalette.Hex(0xa83a34));
            p.Rect(47, 3, 6, 2, StreetPalette.Hex(0xe0e0d8));
        });
    }

    public static void PoliceSuv(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp black = StreetRamp.Of(StreetPalette.Hex(seed % 3 == 0 ? 0x2a2e3a : seed % 3 == 1 ? 0x3c4452 : 0x1e2a44).Mixed(dirt, 0.1f));
        StreetVehicles.Sedan(c, r, seed, false, black, p =>
        {
            p.Rect(4, 27, 84, 6, StreetPalette.Hex(0xd0d4d8));
            p.Rect(30, 26, 30, 1, StreetPalette.Hex(0xd0d4d8));
            p.Rect(2, 30, 3, 8, StreetPalette.Iron.Dark);
            p.Rect(2, 30, 3, 1, StreetPalette.Steel.Light);
            StreetPaint.Slab(p, 38, 1, 18, 5, StreetPalette.IronDark);
            p.Rect(39, 2, 8, 3, StreetPalette.Hex(0xa83a34));
            p.Rect(47, 2, 8, 3, StreetPalette.Hex(0x3a5aa8));
            PixelText.Draw(p, "POLICE", 34, 28, StreetPalette.Soot);
        });
    }

    public static void PoliceVan(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp navy = StreetRamp.Of(StreetPalette.Hex(seed % 2 == 0 ? 0x2c3a5a : 0x3a3e46).Mixed(dirt, 0.12f));
        StreetVehicles.Van(c, r, seed, navy, p =>
        {
            p.Rect(3, 26, 98, 5, StreetPalette.Hex(0xd0d4d8));
            p.Rect(70, 12, 24, 10, StreetPalette.Steel.Dark);
            for (int x = 72; x < 94; x += 4)
            {
                p.Rect(x, 12, 1, 10, StreetPalette.Soot);
            }

            StreetPaint.Slab(p, 28, 1, 20, 4, StreetPalette.IronDark);
            p.Rect(29, 2, 9, 2, StreetPalette.Hex(0xa83a34));
            p.Rect(38, 2, 9, 2, StreetPalette.Hex(0x3a5aa8));
            PixelText.Draw(p, "POLICE", 8, 28, StreetPalette.Soot);
        });
    }

    public static void StakePickup(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[(seed * 3) % StreetPalette.CarPaints.Length].Mixed(dirt, 0.18f));
        c.Rect(2, gy - 12, 96, 5, StreetPalette.Iron.Dark);
        c.Polygon([new(54, gy - 12), new(54, gy - 34), new(64, gy - 38), new(86, gy - 38), new(92, gy - 24), new(98, gy - 20), new(98, gy - 12)], paint.Mid);
        c.Polygon([new(58, gy - 33), new(65, gy - 36), new(84, gy - 36), new(88, gy - 25), new(58, gy - 25)], StreetPalette.Glass.Dark);
        c.Rect(58, gy - 33, 24, 1, StreetPalette.Glass.Light);
        c.Rect(54, gy - 12, 44, 3, paint.Dark);
        // The flat bed has stake sides and a load of planks or sacks.
        c.Rect(2, gy - 18, 52, 6, StreetPalette.Wood.Mid);
        c.Rect(2, gy - 18, 52, 1, StreetPalette.Wood.Light);
        for (int x = 3; x < 54; x += 12)
        {
            c.Rect(x, gy - 32, 2, 14, StreetPalette.WoodDark.Mid);
        }

        c.Rect(3, gy - 32, 50, 1, StreetPalette.WoodDark.Mid);
        c.Rect(3, gy - 26, 50, 1, StreetPalette.WoodDark.Mid);
        if (seed % 2 == 0)
        {
            for (int i = 0; i < 4; i++)
            {
                c.Rect(6 + (i * 11), gy - 24, 9, 6, StreetPalette.Cloth.Mid);
                c.Rect(6 + (i * 11), gy - 24, 9, 1, StreetPalette.Cloth.Light);
            }
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                c.Rect(4, gy - 24 + (i * 2), 46, 2, i % 2 == 0 ? StreetPalette.Wood.Light : StreetPalette.Wood.Dark);
            }
        }

        c.Rect(95, gy - 22, 3, 4, StreetPalette.Hex(0xe8d890));
        Wheel(c, 20, gy, 14);
        Wheel(c, 76, gy, 14);
        c.Outline(StreetPalette.Outline);
    }

    public static void Tractor(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp paint = StreetRamp.Hex(seed % 3 == 0 ? 0x3a7a3a : seed % 3 == 1 ? 0xb83a28 : 0x3a5aa8);
        c.Polygon([new(40, gy - 18), new(40, gy - 30), new(64, gy - 34), new(78, gy - 28), new(80, gy - 18)], paint.Mid);
        c.Rect(40, gy - 30, 38, 1, paint.Light);
        c.Rect(46, gy - 22, 28, 3, paint.Dark);
        c.Rect(60, gy - 40, 4, 8, StreetPalette.Iron.Dark);
        c.Rect(59, gy - 42, 6, 2, StreetPalette.Iron.Mid);
        // The cab: a frame with glass and a roof, over the big rear wheel.
        c.Rect(14, gy - 50, 28, 3, paint.Dark);
        c.Rect(15, gy - 47, 2, 28, StreetPalette.Iron.Dark);
        c.Rect(39, gy - 47, 2, 28, StreetPalette.Iron.Dark);
        c.Rect(17, gy - 46, 22, 14, StreetPalette.Glass.Dark);
        c.Rect(17, gy - 46, 22, 1, StreetPalette.Glass.Light);
        c.Rect(18, gy - 32, 20, 6, paint.Mid);
        c.Rect(16, gy - 24, 26, 6, paint.Dark);
        c.Ellipse(8, gy - 33, 34, 34, StreetPalette.Soot);
        c.Ellipse(14, gy - 27, 22, 22, StreetPalette.Rubber.Light);
        c.Ellipse(20, gy - 21, 10, 10, paint.Dark);
        c.Rect(24, gy - 17, 2, 2, StreetPalette.Steel.Light);
        c.Ellipse(58, gy - 17, 18, 18, StreetPalette.Soot);
        c.Ellipse(62, gy - 13, 10, 10, paint.Dark);
        if (seed % 2 == 0)
        {
            c.Rect(78, gy - 22, 4, 12, StreetPalette.Iron.Dark);
            c.Rect(80, gy - 12, 3, 8, StreetPalette.Steel.Mid);
        }

        c.Outline(StreetPalette.Outline);
    }

    public static void GolfCart(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[(seed * 5 + 2) % StreetPalette.CarPaints.Length]);
        c.Rect(4, gy - 10, 46, 4, paint.Dark);
        c.Polygon([new(4, gy - 10), new(6, gy - 18), new(46, gy - 18), new(50, gy - 10)], paint.Mid);
        c.Rect(6, gy - 18, 40, 1, paint.Light);
        c.Rect(8, gy - 28, 2, 10, StreetPalette.Iron.Dark);
        c.Rect(36, gy - 28, 2, 10, StreetPalette.Iron.Dark);
        c.Rect(6, gy - 31, 40, 3, StreetPalette.Cloth.Mid);
        c.Rect(6, gy - 31, 40, 1, StreetPalette.Cloth.Light);
        c.Rect(12, gy - 24, 10, 6, StreetPalette.Concrete.Light);
        c.Rect(26, gy - 22, 8, 4, StreetPalette.Concrete.Light);
        c.Rect(38, gy - 24, 4, 7, StreetPalette.Glass.Dark);
        Wheel(c, 14, gy, 9);
        Wheel(c, 40, gy, 9);
        c.Outline(StreetPalette.Outline);
    }

    public static void FlatbedTow(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp cab = StreetRamp.Hex(seed % 3 == 0 ? 0xc8a020 : seed % 3 == 1 ? 0xb83a28 : 0xd8d8d0);
        c.Rect(50, gy - 15, 72, 5, StreetPalette.Iron.Dark);
        c.Polygon([new(90, gy - 14), new(90, gy - 40), new(102, gy - 44), new(116, gy - 44), new(122, gy - 30), new(124, gy - 14)], cab.Mid);
        c.Polygon([new(94, gy - 38), new(103, gy - 41), new(114, gy - 41), new(118, gy - 30), new(94, gy - 30)], StreetPalette.Glass.Dark);
        c.Rect(94, gy - 38, 22, 1, StreetPalette.Glass.Light);
        c.Rect(98, gy - 48, 14, 4, StreetPalette.IronDark.Mid);
        c.Rect(99, gy - 47, 5, 2, StreetPalette.Hex(0xe8a020));
        c.Rect(106, gy - 47, 5, 2, StreetPalette.Hex(0xe8a020));
        // A tilted flat deck with a ramp and a winch.
        c.Polygon([new(2, gy - 12), new(50, gy - 24), new(88, gy - 24), new(88, gy - 17), new(50, gy - 17), new(2, gy - 10)], StreetPalette.Steel.Mid);
        c.Line(2, gy - 12, 50, gy - 24, StreetPalette.Steel.Light, 1);
        c.Rect(54, gy - 24, 34, 1, StreetPalette.Steel.Glint);
        c.Rect(78, gy - 34, 8, 10, StreetPalette.IronDark.Mid);
        c.Rect(80, gy - 32, 4, 4, StreetPalette.Rust.Mid);
        c.Line(82, gy - 28, 82, gy - 18, StreetPalette.Soot, 1);
        if (seed % 2 == 1)
        {
            // A small wreck is strapped to the deck.
            c.Rect(32, gy - 36, 44, 12, StreetPalette.CarPaints[seed % StreetPalette.CarPaints.Length].Mixed(dirt, 0.3f));
            c.Rect(40, gy - 42, 24, 6, StreetPalette.Glass.Deep);
        }

        Wheel(c, 20, gy, 14);
        Wheel(c, 64, gy, 14);
        Wheel(c, 108, gy, 16);
        c.Outline(StreetPalette.Outline);
    }

    public static void CementMixer(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp drum = StreetRamp.Hex(seed % 2 == 0 ? 0xc8c0b0 : 0xd0a028);
        c.Rect(2, gy - 16, 116, 5, StreetPalette.Iron.Dark);
        c.Polygon([new(88, gy - 14), new(88, gy - 40), new(100, gy - 46), new(114, gy - 46), new(118, gy - 30), new(118, gy - 14)], StreetRamp.Hex(0xb8b8b0).Mid);
        c.Polygon([new(92, gy - 40), new(101, gy - 43), new(112, gy - 43), new(114, gy - 32), new(92, gy - 32)], StreetPalette.Glass.Dark);
        // The drum: a tilted barrel with spiral stripes, high at the back.
        c.Polygon([new(8, gy - 24), new(14, gy - 54), new(34, gy - 60), new(76, gy - 44), new(84, gy - 28), new(74, gy - 20), new(20, gy - 18)], drum.Mid);
        for (int i = 0; i < 6; i++)
        {
            c.Line(18 + (i * 10), gy - 52 + (i * 4), 22 + (i * 10), gy - 22, drum.Dark, 1);
        }

        c.Line(14, gy - 54, 76, gy - 44, drum.Light, 1);
        c.Rect(70, gy - 36, 14, 8, StreetPalette.Rust.Dark);
        c.Line(8, gy - 22, 2, gy - 12, StreetPalette.Steel.Mid, 2);
        c.Rect(2, gy - 12, 8, 2, StreetPalette.Steel.Dark);
        StreetPaint.Blotch(c, 30, gy - 34, 12, 8, StreetPalette.Concrete.Mid, r, 0.8f);
        Wheel(c, 18, gy, 15);
        Wheel(c, 40, gy, 15);
        Wheel(c, 102, gy, 17);
        c.Outline(StreetPalette.Outline);
    }

    public static void ArmoredCarrier(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp olive = StreetRamp.Hex(seed % 3 == 0 ? 0x5a6a44 : seed % 3 == 1 ? 0x7a7050 : 0x4c5a58);
        c.Polygon([new(4, gy - 10), new(4, gy - 36), new(14, gy - 42), new(86, gy - 42), new(106, gy - 30), new(114, gy - 26), new(114, gy - 10)], olive.Mid);
        c.Rect(14, gy - 42, 72, 1, olive.Light);
        c.Rect(4, gy - 14, 110, 4, olive.Dark);
        for (int x = 10; x < 86; x += 18)
        {
            c.Rect(x, gy - 34, 14, 14, olive.Dark);
            c.Rect(x + 1, gy - 33, 12, 1, olive.Mid);
        }

        c.Rect(88, gy - 38, 14, 8, StreetPalette.Glass.Deep);
        c.Rect(92, gy - 36, 10, 4, StreetPalette.Glass.Dark);
        // A turret with a gun barrel on the roof.
        c.Rect(36, gy - 52, 18, 10, olive.Dark);
        c.Rect(36, gy - 52, 18, 1, olive.Light);
        c.Rect(54, gy - 49, 14, 3, StreetPalette.IronDark.Mid);
        for (int i = 0; i < 4; i++)
        {
            Wheel(c, 20 + (i * 20), gy, 16);
        }

        PixelText.Draw(c, "MP", 92, gy - 24, StreetPalette.Hex(0xe8e8d8));
        if (seed % 2 == 1)
        {
            StreetPaint.Blotch(c, 40, gy - 30, 18, 6, StreetPalette.Soot, r, 0.9f);
        }

        c.Outline(StreetPalette.Outline);
    }
}
