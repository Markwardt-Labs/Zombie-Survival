namespace Markwardt.ZombieSurvival;

/// <summary>Side view cars, vans and trucks facing right, with dents, rust, broken glass and flat tires.</summary>
internal static class StreetVehicles
{
    private static readonly Color dirt = StreetPalette.Hex(0x6a6460);

    public static void Sedan(PixelCanvas c, RandomNumberGenerator random, int seed, bool burned, StreetRamp? paintOverride = null, Action<PixelCanvas>? decorate = null)
    {
        int gy = c.Height - 2;
        StreetRamp paint = burned ? StreetRamp.Hex(wreckPaints[Math.Abs(seed / 4) % wreckPaints.Length]) : paintOverride ?? PaintFor(seed);
        bool crushed = burned && seed % 4 == 2;
        List<Vector2I> body = [new(2, 33), new(1, 26), new(3, 21), new(8, 20), new(26, 20), new(33, 7), new(35, 6), new(57, 6), new(60, 7), new(69, 20), new(84, 21), new(88, 24), new(90, 28), new(90, 33)];
        if (crushed)
        {
            body = [new(2, 33), new(1, 26), new(3, 21), new(8, 20), new(26, 20), new(33, 12), new(40, 10), new(46, 14), new(52, 11), new(62, 13), new(69, 20), new(84, 21), new(88, 24), new(90, 28), new(90, 33)];
        }

        c.Polygon(body, paint.Mid);
        Shade(c, paint, 6, 33, 30);
        List<Vector2I> rearWindow = [new(31, 19), new(35, 8), new(44, 8), new(44, 19)];
        List<Vector2I> frontWindow = [new(47, 19), new(47, 8), new(56, 8), new(59, 9), new(66, 19)];
        bool openDoor = !burned && seed % 3 == 0;
        if (crushed)
        {
            c.Polygon([new(33, 19), new(36, 13), new(44, 14), new(44, 19)], StreetPalette.Soot);
            c.Polygon([new(47, 19), new(48, 15), new(60, 15), new(66, 19)], StreetPalette.Soot);
        }
        else if (burned)
        {
            Hollow(c, rearWindow, random);
            Hollow(c, frontWindow, random);
        }
        else
        {
            StreetPaint.Pane(c, rearWindow, random, seed % 4 == 1);
            if (openDoor)
            {
                OpenDoor(c, 47, 8, 66, 19, 31, paint, random);
            }
            else
            {
                StreetPaint.Pane(c, frontWindow, random, seed % 4 == 2);
            }
        }

        if (!crushed)
        {
            c.Rect(45, 7, 2, 12, paint.Dark);
            c.Rect(44, 7, 1, 12, paint.Deep);
        }
        if (!openDoor)
        {
            c.Rect(66, 21, 1, 10, paint.Deep);
            c.Rect(45, 20, 1, 11, paint.Deep);
            c.Rect(31, 21, 1, 10, paint.Deep);
            c.Rect(40, 23, 4, 1, paint.Glint);
            c.Rect(60, 23, 4, 1, paint.Glint);
        }

        c.Rect(4, 21, 84, 1, paint.Light);
        c.Rect(4, 22, 84, 1, paint.Dark);
        c.Rect(88, 25, 2, 4, StreetPalette.Soot);
        c.Rect(88, 26, 1, 1, StreetPalette.Steel.Light);
        c.Rect(86, 22, 3, 3, burned ? StreetPalette.Soot : StreetPalette.Glass.Dark);
        c.Rect(1, 23, 2, 3, burned ? paint.Deep : StreetPalette.RedLight.Shadowed(0.5f));
        StreetPaint.Slab(c, 0, 29, 5, 5, StreetPalette.Iron);
        StreetPaint.Slab(c, 87, 29, 5, 5, StreetPalette.Iron);
        c.Rect(62, 20, 3, 2, paint.Dark);
        if (!burned)
        {
            Wear(c, random, seed, paint, 3, 21, 89, 33);
        }
        else
        {
            Burn(c, random, 3, 6, 89, 33);
            if (seed % 4 == 1)
            {
                Unburnt(c, paint, PaintFor(seed / 3));
            }

            if (seed % 4 != 2)
            {
                OpenHood(c, paint);
            }

            if (seed % 4 == 3)
            {
                // The front wheel is gone and the hub rests on a block.
                c.Rect(62, 29, 18, 5, StreetPalette.Soot);
                StreetPaint.Slab(c, 64, gy - 6, 12, 7, StreetPalette.Concrete);
            }
        }

        bool flat = seed % 5 == 2 || burned;
        Wheel(c, 20, gy, 7, flat && !burned, burned, paint, 33);
        if (!burned || seed % 4 != 3)
        {
            Wheel(c, 70, gy, 7, seed % 5 == 3, burned, paint, 33);
        }

        if (!burned && paintOverride == null)
        {
            Extras(c, seed, openDoor);
        }

        decorate?.Invoke(c);
        c.Outline(StreetPalette.Outline);
    }

    public static void Van(PixelCanvas c, RandomNumberGenerator random, int seed, StreetRamp? paintOverride = null, Action<PixelCanvas>? decorate = null)
    {
        int gy = c.Height - 2;
        StreetRamp paint = paintOverride ?? StreetRamp.Hex(vanPaints[Math.Abs(seed) % vanPaints.Length]);
        int trim = paintOverride == null ? Math.Abs(seed) % 5 : 0;
        List<Vector2I> body = [new(2, 45), new(2, 8), new(5, 5), new(78, 5), new(94, 22), new(100, 26), new(102, 31), new(102, 45)];
        c.Polygon(body, paint.Mid);
        Shade(c, paint, 5, 45, 40);
        List<Vector2I> window = [new(64, 9), new(76, 9), new(87, 21), new(64, 21)];
        bool openDoor = seed % 2 == 0;
        if (openDoor)
        {
            OpenDoor(c, 64, 9, 87, 21, 44, paint, random);
        }
        else
        {
            StreetPaint.Pane(c, window, random, seed % 3 == 1);
        }

        c.Rect(63, 8, 1, 38, paint.Deep);
        c.Rect(14, 8, 1, 36, paint.Dark);
        c.Rect(40, 8, 1, 36, paint.Dark);
        c.Rect(8, 8, 1, 36, paint.Dark);
        c.Rect(41, 8, 1, 36, paint.Light);
        c.Rect(15, 8, 1, 36, paint.Light);
        StreetRamp stripe = StreetRamp.Hex(stripePaints[Math.Abs(seed / 2) % stripePaints.Length]);
        if (trim is 0 or 3)
        {
            c.Rect(3, 27, 60, 4, stripe.Mid);
            c.Rect(3, 27, 60, 1, stripe.Light);
            c.Rect(3, 30, 60, 1, stripe.Dark);
        }
        else if (trim == 1)
        {
            c.Rect(3, 25, 60, 2, stripe.Mid);
            c.Rect(3, 30, 60, 2, stripe.Light);
        }
        else if (trim == 2)
        {
            c.Rect(3, 31, 60, 12, paint.Dark);
            c.Rect(3, 31, 60, 1, stripe.Light);
        }

        for (int x = 18; x < 58; x += 5)
        {
            int block = random.RandiRange(2, 4);
            if (trim == 0)
            {
                c.Rect(x, 15, block, 6, Color.FromHtml("d8d0c0"));
                c.Rect(x, 22, 3, 1, Color.FromHtml("c0b8a4"));
            }
        }

        if (trim == 3)
        {
            VehicleExtras.Ladder(c, 10, 1, 54);
        }
        else if (trim == 4)
        {
            VehicleExtras.Plywood(c, 18, 13, 20, 13);
            c.Rect(44, 12, 16, 28, StreetPalette.Hex(0x8c8c8a));
            c.Rect(44, 12, 16, 1, StreetPalette.Hex(0xacacaa));
        }

        c.Rect(46, 36, 3, 1, paint.Glint);
        c.Rect(60, 32, 1, 4, paint.Deep);
        c.Rect(10, 6, 14, 1, paint.Light);
        StreetPaint.Slab(c, 28, 1, 16, 4, StreetRamp.Of(paint.Dark));
        c.Rect(98, 29, 4, 3, StreetPalette.Glass.Dark);
        c.Rect(2, 24, 2, 4, StreetPalette.RedLight.Shadowed(0.5f));
        StreetPaint.Slab(c, 0, 38, 6, 7, StreetPalette.Iron);
        StreetPaint.Slab(c, 98, 38, 6, 7, StreetPalette.Iron);
        c.Rect(100, 33, 2, 5, StreetPalette.Soot);
        Wear(c, random, seed, paint, 3, 8, 100, 45);
        if (paintOverride == null && seed % 6 == 5)
        {
            VehicleExtras.SprayCross(c, 28, 33, StreetPalette.Hex(0xc87028));
        }
        Wheel(c, 22, gy, 8, seed % 4 == 1, false, paint, 45);
        Wheel(c, 82, gy, 8, false, false, paint, 45);
        decorate?.Invoke(c);
        c.Outline(StreetPalette.Outline);
    }

    public static void Truck(PixelCanvas c, RandomNumberGenerator random, int seed, StreetRamp? boxOverride = null, StreetRamp? cabOverride = null, Action<PixelCanvas>? load = null)
    {
        int gy = c.Height - 2;
        StreetRamp cab = cabOverride ?? PaintFor(seed + 1);
        StreetRamp box = boxOverride ?? StreetRamp.Hex(boxPaints[Math.Abs(seed) % boxPaints.Length]);
        c.Rect(2, 4, 86, 46, box.Mid);
        c.Rect(2, 4, 86, 1, box.Light);
        c.Rect(2, 4, 1, 46, box.Light);
        c.Rect(2, 46, 86, 4, box.Dark);
        c.Rect(87, 4, 1, 46, box.Dark);
        for (int x = 8; x < 86; x += 8)
        {
            c.Rect(x, 6, 1, 40, box.Dark);
            c.Rect(x + 1, 6, 1, 40, box.Light);
        }

        c.Rect(2, 8, 86, 1, box.Dark);
        c.Rect(2, 44, 86, 1, box.Deep);
        if (load == null)
        {
            BoxArt(c, random, seed, box);
        }
        else
        {
            load(c);
        }

        StreetPaint.Slab(c, 2, 50, 124, 4, StreetPalette.IronDark);
        StreetPaint.HCyl(c, 56, 52, 22, 7, StreetPalette.Steel);
        c.Rect(60, 53, 1, 5, StreetPalette.Iron.Deep);
        c.Rect(74, 53, 1, 5, StreetPalette.Iron.Deep);

        List<Vector2I> shape = [new(89, 50), new(89, 14), new(95, 8), new(112, 8), new(121, 26), new(125, 31), new(126, 50)];
        c.Polygon(shape, cab.Mid);
        Shade(c, cab, 8, 50, 38);
        c.Rect(88, 6, 1, 44, cab.Deep);
        StreetPaint.Cyl(c, 90, 0, 3, 9, StreetPalette.Steel);
        bool openDoor = seed % 2 == 1;
        List<Vector2I> window = [new(93, 13), new(110, 13), new(118, 26), new(93, 26)];
        if (openDoor)
        {
            OpenDoor(c, 93, 13, 118, 26, 48, cab, random);
        }
        else
        {
            StreetPaint.Pane(c, window, random, seed % 3 == 2);
        }

        c.Rect(105, 33, 4, 1, cab.Glint);
        c.Rect(105, 27, 1, 21, cab.Deep);
        c.Rect(92, 28, 1, 20, cab.Deep);
        c.Rect(121, 33, 5, 4, StreetPalette.Glass.Dark);
        c.Rect(124, 38, 2, 8, StreetPalette.Soot);
        StreetPaint.Slab(c, 120, 46, 8, 5, StreetPalette.Iron);
        c.Rect(90, 20, 3, 4, StreetPalette.IronDark.Dark);
        Wear(c, random, seed, box, 3, 8, 87, 49);
        Wear(c, random, seed + 3, cab, 90, 27, 125, 49);
        Wheel(c, 28, gy, 9, false, false, box, 50);
        Wheel(c, 46, gy, 9, seed % 4 == 3, false, box, 50);
        Wheel(c, 106, gy, 9, seed % 4 == 0, false, cab, 50);
        c.Outline(StreetPalette.Outline);
    }

    private static readonly int[] vanPaints = [0xb4b0a4, 0x4a6a8a, 0x8a3a34, 0xb89a40, 0x4a6e4a, 0x6c6e76, 0x2e3a52, 0x9a6030, 0xc8c4b8, 0x3e7478, 0x7a4a5a, 0x8a8660];

    private static readonly int[] stripePaints = [0x9a3a34, 0x2e5a86, 0xc08a30, 0x3a6a46, 0x40404c, 0xd0c8b0];

    private static readonly int[] boxPaints = [0xb0aca0, 0x6a7a8a, 0x9a8a6a, 0x8a4a3a, 0x4a6a58, 0xc8c4b4, 0x44506a, 0xa8863c, 0x6e6a70, 0x7a8a6a, 0x9a6a46, 0x5a7a96];

    private static readonly int[] bandPaints = [0x2e5a56, 0x8a3a34, 0x2e4a7a, 0xc08a30, 0x3e3e4a, 0x4a7040];

    private static readonly int[] wreckPaints = [0x3c3638, 0x5a3e32, 0x54565a];

    // The side of a plain box: a band with a sign, a stripe of chevrons, a round badge or a tarp patched over a tear.
    private static void BoxArt(PixelCanvas c, RandomNumberGenerator random, int seed, StreetRamp box)
    {
        StreetRamp band = StreetRamp.Hex(bandPaints[Math.Abs(seed / 2) % bandPaints.Length]);
        switch (Math.Abs(seed) % 4)
        {
            case 0:
                c.Rect(2, 26, 86, 7, band.Mid);
                c.Rect(2, 26, 86, 1, band.Light);
                c.Rect(2, 32, 86, 1, band.Dark);
                for (int x = 10; x < 70; x += 9)
                {
                    c.Rect(x, 28, random.RandiRange(3, 6), 3, Color.FromHtml("d8d0c0"));
                }

                c.Rect(60, 12, 20, 8, Color.FromHtml("c4bca8"));
                c.Rect(62, 14, 16, 1, band.Dark);
                c.Rect(62, 17, 12, 1, band.Dark);
                break;
            case 1:
                c.Polygon([new(2, 40), new(30, 20), new(88, 20), new(88, 28), new(33, 28), new(8, 46), new(2, 46)], band.Mid);
                c.Line(2, 40, 30, 20, band.Light, 1);
                c.Line(30, 20, 87, 20, band.Light, 1);
                break;
            case 2:
                c.Rect(2, 38, 86, 4, band.Mid);
                c.Ellipse(30, 10, 28, 28, band.Mid);
                c.Ellipse(33, 13, 22, 22, box.Light);
                c.Polygon([new(44, 15), new(52, 31), new(36, 31)], band.Dark);
                break;
            default:
                StreetRamp tarp = StreetRamp.Hex(0x4a6070);
                c.Polygon([new(40, 10), new(70, 12), new(68, 38), new(42, 34)], tarp.Mid);
                c.Line(40, 10, 70, 12, tarp.Light, 2);
                c.Line(46, 11, 48, 34, tarp.Dark, 1);
                c.Line(60, 12, 58, 36, tarp.Dark, 1);
                c.Rect(2, 22, 36, 3, band.Mid);
                break;
        }
    }

    // Things a family strapped to the car, or what was done to it since.
    private static void Extras(PixelCanvas c, int seed, bool openDoor)
    {
        switch (Math.Abs(seed) % 12)
        {
            case 6:
                VehicleExtras.RoofRack(c, 36, 22);
                VehicleExtras.Luggage(c, 37);
                break;
            case 7:
                c.Rect(32, 21, 13, 10, StreetPalette.Hex(0x8c8c8a));
                c.Rect(32, 21, 13, 1, StreetPalette.Hex(0xacacaa));
                break;
            case 8:
                VehicleExtras.SprayCross(c, 18, 22, StreetPalette.Hex(0xd07a28));
                break;
            case 9:
                VehicleExtras.TapedPlastic(c, 33, 10, 11, 9);
                break;
            case 10:
                c.Rect(4, 25, 84, 5, StreetPalette.Hex(0xc4bca4));
                c.Rect(4, 25, 84, 1, StreetPalette.Hex(0xdcd4bc));
                if (openDoor)
                {
                    c.Rect(48, 25, 18, 5, StreetPalette.Soot);
                }

                break;
            case 11:
                VehicleExtras.RoofRack(c, 34, 28);
                VehicleExtras.Mattress(c, 28, 40);
                break;
        }
    }

    // The back half a fire never reached keeps its old paint.
    private static void Unburnt(PixelCanvas c, StreetRamp burnt, StreetRamp paint)
    {
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < 38 + (y / 3); x++)
            {
                Color at = c.Get(x, y);
                if (at == burnt.Mid)
                {
                    c.Put(x, y, paint.Mid);
                }
                else if (at == burnt.Light || at == burnt.Glint)
                {
                    c.Put(x, y, paint.Light);
                }
                else if (at == burnt.Dark)
                {
                    c.Put(x, y, paint.Dark);
                }
                else if (at == burnt.Deep)
                {
                    c.Put(x, y, paint.Deep);
                }
            }
        }
    }

    private static StreetRamp PaintFor(int seed)
    {
        Color baseColor = StreetPalette.CarPaints[Math.Abs(seed) % StreetPalette.CarPaints.Length];
        return StreetRamp.Of(baseColor.Mixed(dirt, 0.12f));
    }

    private static void Shade(PixelCanvas c, StreetRamp paint, int top, int sill, int lowerAt)
    {
        PixelCanvas snap = c.Copy();
        for (int y = top - 1; y <= sill; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                if (snap.Get(x, y).A < 0.5f)
                {
                    continue;
                }

                if (snap.Get(x, y - 1).A < 0.5f)
                {
                    c.Put(x, y, paint.Light);
                    if (snap.Get(x, y + 1).A > 0.5f && snap.Get(x - 1, y).A < 0.5f)
                    {
                        c.Put(x, y + 1, paint.Light);
                    }
                }
                else if (y >= sill - 1)
                {
                    c.Put(x, y, paint.Deep);
                }
                else if (y >= sill - 4)
                {
                    c.Put(x, y, ((x + y) & 1) == 0 || y >= sill - 3 ? paint.Dark : paint.Mid);
                }
                else if (snap.Get(x + 1, y).A < 0.5f)
                {
                    c.Put(x, y, paint.Dark);
                }
                else if (y > lowerAt && ((x + y) & 3) == 0)
                {
                    c.Put(x, y, paint.Dark);
                }
            }
        }
    }

    internal static void Wheel(PixelCanvas c, int cx, int gy, int r, bool flat, bool burned, StreetRamp paint, int sill)
    {
        int height = flat ? (r * 2) - 4 : r * 2;
        int top = gy - height + 1;
        for (int y = sill - (r + 2); y <= sill + 1; y++)
        {
            for (int x = cx - r - 2; x <= cx + r + 2; x++)
            {
                float nx = (x - cx) / (r + 2f);
                float ny = (y - (gy - r + 1)) / (r + 2f);
                if ((nx * nx) + (ny * ny) <= 1f && c.Get(x, y).A > 0.5f)
                {
                    c.Put(x, y, StreetPalette.Soot);
                }
            }
        }

        if (burned)
        {
            c.Ellipse(cx - r, gy - (r * 2) + 1, r * 2, r * 2, StreetPalette.Rust.Dark);
            c.Ellipse(cx - r + 2, gy - (r * 2) + 3, (r * 2) - 4, (r * 2) - 4, StreetPalette.Soot);
            c.Ellipse(cx - 3, gy - r - 2, 6, 6, StreetPalette.Rust.Mid);
            c.Ellipse(cx - 1, gy - r, 2, 2, StreetPalette.Soot);
            c.Rect(cx - r, gy - 3, 5, 3, StreetPalette.Soot);
            return;
        }

        c.Ellipse(cx - r, top, r * 2, height, StreetPalette.Rubber.Mid);
        c.Ellipse(cx - r, top, (r * 2) - 1, height - 1, StreetPalette.Rubber.Mid);
        c.Rect(cx + r - 2, top + (height / 3), 2, height / 2, StreetPalette.Rubber.Deep);
        c.Rect(cx - r + 1, top + (height / 3), 1, height / 3, StreetPalette.Rubber.Light);
        int rim = (r / 2) + 1;
        int rimY = flat ? top + height - (rim * 2) : gy - r - rim + 1;
        c.Ellipse(cx - rim, rimY, rim * 2, rim * 2, StreetPalette.Steel.Mid);
        c.Ellipse(cx - rim, rimY, (rim * 2) - 1, (rim * 2) - 1, StreetPalette.Steel.Mid);
        c.Rect(cx - rim + 1, rimY + 1, 2, 1, StreetPalette.Steel.Glint);
        c.Rect(cx - 1, rimY + rim - 1, 2, 2, StreetPalette.Iron.Dark);
        c.Rect(cx + rim - 2, rimY + rim, 1, rim - 1, StreetPalette.Steel.Dark);
    }

    private static void Hollow(PixelCanvas c, IReadOnlyList<Vector2I> corners, RandomNumberGenerator random)
    {
        c.Polygon(corners, StreetPalette.Soot);
        int x = corners.Min(p => p.X);
        int y = corners.Min(p => p.Y);
        c.Rect(x + 1, y + 6, 4, 4, StreetPalette.Hex(0x2a2428));
        for (int i = 0; i < 5; i++)
        {
            c.Set(random.RandiRange(x + 1, x + 7), random.RandiRange(y + 7, y + 10), StreetPalette.Rust.Dark);
        }
    }

    private static void OpenDoor(PixelCanvas c, int wx0, int wy0, int wx1, int wy1, int doorBottom, StreetRamp paint, RandomNumberGenerator random)
    {
        int x0 = wx0 + 1;
        c.Rect(x0, wy0, wx1 - wx0 - 1, doorBottom - wy0, StreetPalette.Soot);
        c.Rect(x0 + 1, wy0 + 3, 5, doorBottom - wy0 - 5, StreetPalette.Hex(0x5a463e));
        c.Rect(x0 + 1, wy0 + 3, 1, doorBottom - wy0 - 5, StreetPalette.Hex(0x7a6254));
        c.Rect(x0 + 8, doorBottom - 8, 8, 3, StreetPalette.Hex(0x4a3a36));
        c.Rect(wx1 - 2, wy0 + 4, 1, 4, StreetPalette.Iron.Mid);
        List<Vector2I> panel = [new(wx1 - 2, wy0 + 1), new(wx1 + 6, wy0 + 4), new(wx1 + 6, doorBottom + 1), new(wx1 - 2, doorBottom - 2)];
        c.Polygon(panel, paint.Mid);
        List<Vector2I> glass = [new(wx1 - 1, wy0 + 3), new(wx1 + 5, wy0 + 5), new(wx1 + 5, wy0 + 9), new(wx1 - 1, wy0 + 8)];
        StreetPaint.Pane(c, glass, random, false);
        c.Rect(wx1 - 2, wy0 + 1, 8, 1, paint.Light);
        c.Rect(wx1 + 5, wy0 + 4, 1, doorBottom - wy0 - 2, paint.Dark);
        c.Rect(wx1 - 2, doorBottom - 3, 8, 1, paint.Deep);
    }

    private static void Wear(PixelCanvas c, RandomNumberGenerator random, int seed, StreetRamp paint, int x0, int y0, int x1, int y1)
    {
        int dents = 1 + (seed % 3);
        for (int i = 0; i < dents; i++)
        {
            int dx = random.RandiRange(x0 + 4, x1 - 4);
            int dy = random.RandiRange(y0 + 3, y1 - 5);
            if (c.Get(dx, dy) != paint.Mid)
            {
                continue;
            }

            StreetPaint.Blotch(c, dx, dy, 4, 2, paint.Dark, random, 0.5f);
            StreetPaint.Blotch(c, dx - 1, dy - 1, 2, 1, paint.Light, random, 0.3f);
            c.Set(dx + 3, dy + 2, paint.Deep);
        }

        for (int i = 0; i < 3; i++)
        {
            StreetPaint.Blotch(c, random.RandiRange(x0, x1), y1 - random.RandiRange(1, 3), random.RandiRange(3, 6), 1, StreetPalette.Rust.Mid, random, 0.9f);
        }

        for (int i = 0; i < 3; i++)
        {
            int sx = random.RandiRange(x0, x1 - 8);
            int sy = random.RandiRange(y0 + 2, y1 - 6);
            for (int s = 0; s < 6; s++)
            {
                if (c.Get(sx + s, sy + (s / 3)) == paint.Mid)
                {
                    c.Put(sx + s, sy + (s / 3), paint.Glint.Mixed(StreetPalette.Rust.Mid, 0.3f));
                }
            }
        }
    }

    // The hood stands open on its hinge below the windscreen: the dark engine bay under it, the ribbed inside of the lid and the rod that props it.
    private static void OpenHood(PixelCanvas c, StreetRamp paint)
    {
        c.Rect(68, 20, 19, 4, StreetPalette.Soot);
        c.Rect(71, 20, 6, 3, StreetPalette.IronDark.Mid);
        c.Rect(72, 20, 4, 1, StreetPalette.Rust.Mid);
        c.Rect(79, 21, 5, 2, StreetPalette.Rust.Dark);
        c.Polygon([new(66, 19), new(83, 6), new(89, 8), new(89, 11), new(71, 20)], paint.Mid.Shadowed(0.15f));
        c.Polygon([new(70, 18), new(83, 8), new(87, 10), new(73, 19)], StreetPalette.Soot);
        c.Line(76, 14, 79, 16, paint.Dark);
        c.Line(81, 11, 84, 13, paint.Dark);
        c.Line(66, 19, 83, 6, paint.Light);
        c.Line(83, 6, 89, 8, paint.Light);
        c.Line(81, 20, 84, 11, StreetPalette.Steel.Mid);
    }

    private static void Burn(PixelCanvas c, RandomNumberGenerator random, int x0, int y0, int x1, int y1)
    {
        for (int i = 0; i < 16; i++)
        {
            Color tone = i % 3 == 0 ? StreetPalette.Rust.Dark : i % 3 == 1 ? StreetPalette.Soot : dirt.Shadowed(0.35f);
            StreetPaint.Blotch(c, random.RandiRange(x0, x1), random.RandiRange(y0, y1), random.RandiRange(2, 6), random.RandiRange(1, 3), tone, random, 0.9f);
        }

        for (int i = 0; i < 7; i++)
        {
            StreetPaint.Blotch(c, random.RandiRange(x0, x1), random.RandiRange(y0 + 12, y1), random.RandiRange(1, 3), 1, StreetPalette.Rust.Mid, random, 0.9f);
        }
    }
}
