namespace Markwardt.ZombieSurvival;

/// <summary>The district liveries of the parked cars, vans and trucks (<see cref="StreetLivery"/>). Marks are shapes, never words, so a mirrored vehicle reads right, and every livery keeps the size and the wheels of the plain vehicle.</summary>
internal static class VehicleLiveries
{
    private static readonly Color white = StreetPalette.Hex(0xe4e0d4);

    private static readonly Color black = StreetPalette.Hex(0x24222a);

    private static readonly Color red = StreetPalette.Hex(0xb83c34);

    private static readonly Color yellow = StreetPalette.Hex(0xd8b030);

    private static readonly Color orange = StreetPalette.Hex(0xc87028);

    private static readonly Color green = StreetPalette.Hex(0x3e7a4a);

    private static readonly Color blue = StreetPalette.Hex(0x3a5c92);

    private static readonly Color tan = StreetPalette.Hex(0xb89460);

    public static void Sedan(PixelCanvas c, RandomNumberGenerator random, int look)
    {
        (int Paint, Action<PixelCanvas> Marks) choice = (StreetLivery.DistrictOf(look), StreetLivery.SubOf(look)) switch
        {
            (District.Suburbs, 0) => (0x5a7a8a, p =>
            {
                VehicleExtras.RoofRack(p, 36, 22);
                VehicleExtras.Luggage(p, 37);
                Band(p, 4, 25, 80, 2, StreetPalette.Hex(0x8a6a48));
            }
            ),
            (District.Suburbs, _) => (0x9a4a3a, p =>
            {
                Band(p, 4, 25, 80, 6, StreetPalette.Hex(0xc8bc9c));
                VehicleExtras.Bicycle(p, 36);
            }
            ),
            (District.Midtown, 0) => (0x3a3c48, p =>
            {
                p.Rect(40, 2, 14, 4, yellow);
                p.Rect(41, 3, 12, 1, black);
                Band(p, 4, 24, 80, 2, yellow);
            }
            ),
            (District.Midtown, _) => (0x7a6a8a, p =>
            {
                p.Rect(46, 21, 20, 10, StreetPalette.Hex(0x8a8a8c));
                p.Rect(46, 21, 20, 1, StreetPalette.Hex(0xa8a8aa));
                VehicleExtras.SprayCross(p, 22, 22, orange);
            }
            ),
            (District.Downtown, 0) => (0x1e2028, p =>
            {
                Band(p, 4, 22, 84, 1, StreetPalette.Steel.Glint);
                Band(p, 4, 30, 84, 1, StreetPalette.Steel.Light);
                p.Rect(33, 7, 24, 1, StreetPalette.Steel.Glint);
            }
            ),
            (District.Downtown, _) => (0xa8acb4, p =>
            {
                Band(p, 4, 24, 80, 3, orange);
                Disc(p, 52, 26, 3, white);
            }
            ),
            (District.Medical, 0) => (0xdcd8cc, p =>
            {
                Cross(p, 53, 26, 3, red);
                Band(p, 4, 29, 80, 2, red);
                LightBar(p, 40, 4, red, blue);
            }
            ),
            (District.Medical, _) => (0xd0d4cc, p =>
            {
                Cross(p, 53, 26, 3, green);
                Band(p, 4, 29, 80, 2, green);
                LightBar(p, 40, 4, orange, orange);
            }
            ),
            (District.Military, 0) => (0x565c3a, p =>
            {
                Star(p, 53, 26, 5, white);
                p.Rect(8, 24, 14, 2, black);
                p.Rect(8, 27, 10, 2, black);
            }
            ),
            (District.Military, _) => (0x9a8a62, p =>
            {
                Star(p, 22, 26, 4, StreetPalette.Hex(0x3a3a28));
                Band(p, 40, 25, 24, 2, StreetPalette.Hex(0x3a3a28));
                VehicleExtras.RoofRack(p, 36, 22);
                p.Rect(38, 2, 18, 3, StreetPalette.Hex(0x5a6040));
            }
            ),
            (District.Industrial, 0) => (0xdcd8cc, p =>
            {
                VehicleExtras.Chevrons(p, 4, 27, 28, 4, yellow, black);
                LightBar(p, 40, 4, orange, yellow);
            }
            ),
            (District.Industrial, _) => (0x7a5a42, p =>
            {
                VehicleExtras.RoofRack(p, 34, 28);
                VehicleExtras.Ladder(p, 30, 1, 40);
                StreetPaint.Blotch(p, 16, 27, 10, 4, StreetPalette.Rust.Mid, random, 1f);
            }
            ),
            (District.Waterfront, 0) => (0x6a8a8e, p =>
            {
                for (int x = 38; x <= 54; x += 8)
                {
                    p.Line(x, 6, x - 12, 0, black, 1);
                }

                for (int i = 0; i < 24; i++)
                {
                    p.Set(random.RandiRange(4, 86), random.RandiRange(28, 32), white.WithAlpha(0.8f));
                }
            }
            ),
            (District.Waterfront, _) => (0xe0c890, p =>
            {
                VehicleExtras.RoofRack(p, 34, 28);
                p.Ellipse(26, 0, 44, 5, StreetPalette.Hex(0x3a9aa8));
                p.Rect(30, 2, 36, 1, white);
            }
            ),
            (District.OldTown, 0) => (0xcabf9c, p =>
            {
                Band(p, 4, 22, 84, 9, StreetPalette.Hex(0x6a2a32));
                Band(p, 4, 22, 84, 1, StreetPalette.Hex(0xd8b868));
            }
            ),
            _ => (0x24483a, p =>
            {
                p.Ellipse(1, 14, 10, 10, StreetPalette.Rubber.Mid);
                p.Ellipse(4, 17, 4, 4, StreetPalette.Steel.Mid);
                Band(p, 12, 25, 74, 1, StreetPalette.Hex(0xd8b868));
            }
            ),
        };
        StreetVehicles.Sedan(c, random, look, false, StreetRamp.Hex(choice.Paint), choice.Marks);
    }

    public static void Van(PixelCanvas c, RandomNumberGenerator random, int look)
    {
        (int Paint, Action<PixelCanvas> Marks) choice = (StreetLivery.DistrictOf(look), StreetLivery.SubOf(look)) switch
        {
            (District.Suburbs, 0) => (0xcfc6a8, p =>
            {
                Plain(p, 0xcfc6a8);
                p.Rect(3, 30, 60, 12, StreetPalette.Hex(0x7a5a40));
                p.Rect(18, 14, 22, 10, StreetPalette.Glass.Dark);
                p.Rect(18, 14, 5, 10, red);
                p.Rect(35, 14, 5, 10, red);
                VehicleExtras.Luggage(p, 46);
            }
            ),
            (District.Suburbs, _) => (0x3e6a52, p =>
            {
                Plain(p, 0x3e6a52);
                p.Rect(14, 14, 44, 10, StreetPalette.Glass.Dark);
                p.Rect(35, 14, 2, 10, StreetPalette.Hex(0x3e6a52));
                VehicleExtras.Luggage(p, 8);
                VehicleExtras.Ladder(p, 46, 1, 30);
            }
            ),
            (District.Midtown, 0) => (0xd8dce0, p =>
            {
                Plain(p, 0xd8dce0);
                p.Rect(3, 34, 60, 6, blue);
                Wrench(p, 20, 14, blue);
                p.Rect(10, 1, 56, 2, StreetPalette.Steel.Mid);
                p.Rect(12, 3, 52, 2, StreetPalette.Hex(0xb0704a));
            }
            ),
            (District.Midtown, _) => (0x70727a, p =>
            {
                Plain(p, 0x70727a);
                Bolt(p, 30, 12, yellow);
                p.Rect(3, 36, 60, 3, yellow);
                VehicleExtras.Ladder(p, 12, 1, 54);
            }
            ),
            (District.Downtown, 0) => (0x2c2c38, p =>
            {
                Plain(p, 0x2c2c38);
                p.Line(4, 40, 60, 22, yellow, 5);
                p.Rect(14, 12, 16, 12, tan);
                p.Rect(21, 12, 2, 12, StreetPalette.Hex(0x8a6a40));
                p.Rect(14, 17, 16, 1, StreetPalette.Hex(0x8a6a40));
            }
            ),
            (District.Downtown, _) => (0x6a7078, p =>
            {
                Plain(p, 0x6a7078);
                for (int x = 6; x < 62; x += 6)
                {
                    p.Set(x, 10, StreetPalette.Steel.Glint);
                    p.Set(x, 40, StreetPalette.Steel.Glint);
                }

                p.Rect(24, 15, 16, 8, black);
                for (int x = 27; x < 40; x += 3)
                {
                    p.Rect(x, 15, 1, 8, StreetPalette.Steel.Mid);
                }

                p.Rect(3, 30, 60, 3, black);
            }
            ),
            (District.Medical, 0) => (0xe0dcd0, p =>
            {
                Plain(p, 0xe0dcd0);
                Cross(p, 34, 20, 7, red);
                p.Rect(3, 34, 60, 5, red);
                LightBar(p, 46, 3, blue, red);
            }
            ),
            (District.Medical, _) => (0xd4dcd4, p =>
            {
                Plain(p, 0xd4dcd4);
                Cross(p, 22, 20, 6, green);
                p.Rect(34, 14, 24, 14, StreetPalette.Hex(0x8ab0b8));
                p.Rect(34, 14, 24, 2, white);
                p.Rect(3, 34, 60, 2, green);
            }
            ),
            (District.Military, 0) => (0x525838, p =>
            {
                Plain(p, 0x525838);
                Star(p, 30, 21, 9, white);
                p.Ellipse(6, 22, 16, 16, StreetPalette.Rubber.Mid);
                p.Ellipse(11, 27, 6, 6, StreetPalette.Hex(0x525838));
                p.Rect(40, 34, 18, 2, black);
            }
            ),
            (District.Military, _) => (0x6a6448, p =>
            {
                Plain(p, 0x6a6448);
                for (int x = 4; x < 62; x += 14)
                {
                    p.Rect(x, 6, 10, 20, StreetPalette.Hex(0x575c3c));
                    p.Rect(x, 6, 10, 2, StreetPalette.Hex(0x747a52));
                }

                p.Rect(8, 33, 20, 3, black);
                p.Rect(8, 38, 14, 3, black);
                VehicleExtras.Luggage(p, 46);
            }
            ),
            (District.Industrial, 0) => (0xc87830, p =>
            {
                Plain(p, 0xc87830);
                VehicleExtras.Chevrons(p, 3, 34, 60, 8, black, yellow);
                VehicleExtras.Ladder(p, 8, 1, 56);
                LightBar(p, 70, 3, orange, yellow);
            }
            ),
            (District.Industrial, _) => (0xd8c860, p =>
            {
                Plain(p, 0xd8c860);
                Diamond(p, 30, 20, 9, orange);
                p.Rect(29, 15, 2, 7, black);
                p.Rect(29, 24, 2, 2, black);
                p.Rect(3, 34, 60, 4, black);
            }
            ),
            (District.Waterfront, 0) => (0x8ab4c4, p =>
            {
                Plain(p, 0x8ab4c4);
                p.Rect(3, 34, 60, 8, white);
                Fish(p, 14, 12, blue);
                Fish(p, 34, 22, StreetPalette.Hex(0x2a6a7a));
            }
            ),
            (District.Waterfront, _) => (0x2e6a68, p =>
            {
                Plain(p, 0x2e6a68);
                Anchor(p, 32, 12, white);
                for (int x = 8; x < 58; x += 4)
                {
                    p.Line(x, 1, x + 6, 5, tan, 1);
                    p.Line(x + 6, 1, x, 5, tan, 1);
                }
            }
            ),
            (District.OldTown, 0) => (0xd8c49a, p =>
            {
                Plain(p, 0xd8c49a);
                p.Rect(3, 34, 60, 8, StreetPalette.Hex(0x7a2a30));
                p.Ellipse(14, 13, 36, 16, StreetPalette.Hex(0xa86a34));
                for (int x = 22; x < 42; x += 7)
                {
                    p.Line(x, 16, x + 5, 22, StreetPalette.Hex(0xe0b878), 2);
                }
            }
            ),
            _ => (0x2e5a40, p =>
            {
                Plain(p, 0x2e5a40);
                p.Rect(3, 34, 60, 2, StreetPalette.Hex(0xd8b868));
                foreach ((int x, int y, Color bloom) in new[] { (16, 16, red), (30, 22, yellow), (46, 15, StreetPalette.Hex(0xd06a9a)) })
                {
                    Disc(p, x, y, 4, bloom);
                    Disc(p, x, y, 1, white);
                    p.Rect(x, y + 4, 1, 8, StreetPalette.Leaf.Light);
                    p.Rect(x + 1, y + 7, 3, 2, StreetPalette.Leaf.Mid);
                }
            }
            ),
        };
        StreetVehicles.Van(c, random, look, StreetRamp.Hex(choice.Paint), choice.Marks);
    }

    public static void Truck(PixelCanvas c, RandomNumberGenerator random, int look)
    {
        District district = StreetLivery.DistrictOf(look);
        int sub = StreetLivery.SubOf(look);
        (int Box, int Cab, Action<PixelCanvas> Load) choice = (district, sub) switch
        {
            (District.Suburbs, 0) => (0xd8d4c8, 0xc87028, p =>
            {
                p.Rect(2, 28, 86, 10, orange);
                p.Polygon([new(30, 24), new(44, 12), new(58, 24)], red);
                p.Rect(34, 24, 20, 14, white);
                p.Rect(41, 30, 6, 8, StreetPalette.Hex(0x6a4a34));
            }
            ),
            (District.Suburbs, _) => (0x4a7a46, 0xd8d4c8, p =>
            {
                Leaf(p, 24, 22, StreetPalette.Hex(0x9ac05a));
                Leaf(p, 44, 28, StreetPalette.Hex(0x6aa048));
                Leaf(p, 60, 18, StreetPalette.Hex(0xb8d070));
                p.Rect(2, 42, 86, 3, white);
            }
            ),
            (District.Midtown, 0) => (0xa83830, 0xa83830, p =>
            {
                p.Rect(2, 36, 86, 4, white);
                for (int x = 14; x < 78; x += 16)
                {
                    Bottle(p, x, 12, white);
                }
            }
            ),
            (District.Midtown, _) => (0xdcd8cc, 0x3e7a4a, p =>
            {
                p.Rect(2, 40, 86, 6, green);
                Apple(p, 24, 24, red);
                Apple(p, 46, 22, yellow);
                Apple(p, 68, 24, green);
            }
            ),
            (District.Downtown, 0) => (0x6a4a30, 0x6a4a30, p =>
            {
                p.Rect(34, 14, 22, 18, tan);
                p.Rect(44, 14, 2, 18, StreetPalette.Hex(0x8a6a40));
                p.Rect(34, 22, 22, 2, StreetPalette.Hex(0x8a6a40));
                p.Rect(2, 40, 86, 3, yellow);
            }
            ),
            (District.Downtown, _) => (0x2a2c36, 0x2a2c36, p =>
            {
                p.Line(4, 40, 86, 18, yellow, 6);
                p.Line(4, 46, 86, 24, white, 2);
            }
            ),
            (District.Medical, 0) => (0xe4e0d4, 0xe4e0d4, p =>
            {
                Cross(p, 44, 24, 12, red);
                p.Rect(2, 42, 86, 3, red);
            }
            ),
            (District.Medical, _) => (0x9ac0c4, 0xe4e0d4, p =>
            {
                Disc(p, 44, 24, 14, white);
                Cross(p, 44, 24, 9, blue);
                for (int x = 66; x < 82; x += 4)
                {
                    p.Rect(x, 12, 2, 16, StreetPalette.Hex(0x5a8a90));
                }
            }
            ),
            (District.Military, 0) => (0x5a6040, 0x4a5032, p => CanvasBack(p)),
            (District.Military, _) => (0x4e5436, 0x4e5436, p =>
            {
                Star(p, 28, 24, 11, white);
                p.Rect(48, 18, 30, 3, white);
                p.Rect(48, 24, 22, 3, white);
                p.Rect(48, 30, 26, 3, white);
            }
            ),
            (District.Industrial, 0) => (0x8a8c90, 0xd8b030, p => DrumBed(p)),
            (District.Industrial, _) => (0xb8bcc0, 0xc87028, p =>
            {
                VehicleExtras.Chevrons(p, 2, 38, 86, 8, black, yellow);
                Diamond(p, 44, 22, 12, orange);
                p.Rect(42, 14, 4, 11, black);
                p.Rect(42, 28, 4, 4, black);
            }
            ),
            (District.Waterfront, 0) => (0xe0e4e4, 0x6a90b0, p =>
            {
                p.Rect(2, 8, 10, 22, StreetPalette.Steel.Mid);
                for (int y = 11; y < 28; y += 4)
                {
                    p.Rect(3, y, 8, 2, StreetPalette.Steel.Deep);
                }

                Fish(p, 30, 16, blue);
                Fish(p, 54, 30, StreetPalette.Hex(0x2a6a7a));
            }
            ),
            (District.Waterfront, _) => (0x9a4638, 0x38566a, p =>
            {
                for (int x = 6; x < 86; x += 5)
                {
                    p.Rect(x, 6, 2, 40, StreetPalette.Hex(0x7a362c));
                }

                Anchor(p, 44, 18, white);
            }
            ),
            (District.OldTown, 0) => (0x2c4a36, 0x2c4a36, p =>
            {
                p.Ellipse(30, 12, 26, 30, StreetPalette.Hex(0xa07040));
                foreach (int y in new[] { 18, 35 })
                {
                    p.Rect(32, y, 22, 2, StreetPalette.Iron.Dark);
                }

                p.Rect(2, 42, 86, 2, StreetPalette.Hex(0xd8b868));
            }
            ),
            _ => (0x8a6a42, 0x7a3a34, p => StakeBed(p)),
        };
        StreetVehicles.Truck(c, random, look, StreetRamp.Hex(choice.Box), StreetRamp.Hex(choice.Cab), choice.Load);
    }

    // Paints over the plain van's stripe and lettering blocks so a livery starts from bare paint.
    private static void Plain(PixelCanvas p, int paint)
    {
        StreetRamp ramp = StreetRamp.Hex(paint);
        p.Rect(16, 15, 44, 9, ramp.Mid);
        p.Rect(3, 27, 60, 4, ramp.Mid);
    }

    // A rounded canvas cover on hoops in place of the box.
    private static void CanvasBack(PixelCanvas p)
    {
        StreetRamp cloth = StreetRamp.Hex(0x6a6c48);
        p.Rect(2, 4, 86, 46, new Color(0, 0, 0, 0));
        p.Polygon([new(2, 30), new(4, 14), new(12, 8), new(78, 8), new(86, 14), new(88, 30)], cloth.Mid);
        p.Rect(2, 30, 86, 20, StreetPalette.Hex(0x4a5032));
        p.Rect(2, 30, 86, 2, StreetPalette.Hex(0x6a7048));
        for (int x = 14; x < 86; x += 18)
        {
            p.Line(x, 9, x, 29, cloth.Dark, 2);
            p.Line(x + 2, 9, x + 2, 29, cloth.Light, 1);
        }

        p.Rect(12, 8, 66, 2, cloth.Light);
        p.Rect(2, 28, 86, 2, cloth.Deep);
        for (int x = 6; x < 86; x += 12)
        {
            p.Rect(x, 36, 2, 10, StreetPalette.Hex(0x3a4028));
        }

        Star(p, 44, 19, 8, white);
    }

    // A flat bed strapped with upright drums.
    private static void DrumBed(PixelCanvas p)
    {
        p.Rect(2, 4, 86, 46, new Color(0, 0, 0, 0));
        Color[] drums = [blue, yellow, red, green, blue, yellow];
        for (int i = 0; i < drums.Length; i++)
        {
            int x = 4 + (i * 14);
            StreetRamp drum = StreetRamp.Of(drums[i].Mixed(StreetPalette.Iron.Mid, 0.25f));
            StreetPaint.Cyl(p, x, 18 + ((i % 2) * 3), 12, 26 - ((i % 2) * 3), drum);
            p.Rect(x, 26, 12, 2, drum.Deep);
            p.Rect(x, 36, 12, 2, drum.Deep);
        }

        p.Line(2, 24, 86, 24, black, 1);
        p.Rect(2, 44, 86, 6, StreetPalette.Iron.Mid);
        p.Rect(2, 44, 86, 1, StreetPalette.Iron.Light);
        p.Rect(2, 14, 3, 30, StreetPalette.Iron.Dark);
        p.Rect(85, 14, 3, 30, StreetPalette.Iron.Dark);
    }

    // An open wooden bed with stakes and crates of produce.
    private static void StakeBed(PixelCanvas p)
    {
        p.Rect(2, 4, 86, 46, new Color(0, 0, 0, 0));
        Color[] produce = [red, green, orange, yellow];
        for (int i = 0; i < 5; i++)
        {
            int x = 6 + (i * 16);
            for (int j = 0; j < 9; j++)
            {
                Disc(p, x + 2 + ((j * 3) % 11), 22 + (j % 3), 2, produce[(i + j / 5) % produce.Length]);
            }

            p.Rect(x, 25, 14, 12, StreetPalette.Hex(0x9a7448));
            p.Rect(x, 30, 14, 1, StreetPalette.Hex(0x6a4a2c));
        }

        for (int x = 2; x < 88; x += 12)
        {
            p.Rect(x, 18, 3, 28, StreetPalette.Hex(0x7a5a34));
        }

        p.Rect(2, 34, 86, 3, StreetPalette.Hex(0xa07c4c));
        p.Rect(2, 44, 86, 6, StreetPalette.Hex(0x6a4a2c));
    }

    private static void Band(PixelCanvas p, int x, int y, int width, int height, Color color)
        => p.Rect(x, y, width, height, color);

    private static void Disc(PixelCanvas p, int cx, int cy, int radius, Color color)
        => p.Ellipse(cx - radius, cy - radius, (radius * 2) + 1, (radius * 2) + 1, color);

    private static void Cross(PixelCanvas p, int cx, int cy, int arm, Color color)
    {
        int half = Math.Max(1, arm / 3);
        p.Rect(cx - half, cy - arm, (half * 2) + 1, (arm * 2) + 1, color);
        p.Rect(cx - arm, cy - half, (arm * 2) + 1, (half * 2) + 1, color);
    }

    private static void Star(PixelCanvas p, int cx, int cy, int radius, Color color)
    {
        List<Vector2I> points = [];
        for (int i = 0; i < 10; i++)
        {
            float angle = (i * MathF.PI / 5f) - (MathF.PI / 2f);
            float reach = i % 2 == 0 ? radius : radius * 0.45f;
            points.Add(new Vector2I(cx + (int)MathF.Round(MathF.Cos(angle) * reach), cy + (int)MathF.Round(MathF.Sin(angle) * reach)));
        }

        p.Polygon(points, color);
    }

    private static void Diamond(PixelCanvas p, int cx, int cy, int radius, Color color)
    {
        p.Polygon([new(cx, cy - radius), new(cx + radius, cy), new(cx, cy + radius), new(cx - radius, cy)], color);
    }

    private static void LightBar(PixelCanvas p, int x, int y, Color left, Color right)
    {
        p.Rect(x, y, 6, 3, left);
        p.Rect(x + 8, y, 6, 3, right);
        p.Rect(x + 6, y + 1, 2, 2, StreetPalette.Steel.Mid);
    }

    private static void Wrench(PixelCanvas p, int x, int y, Color color)
    {
        p.Line(x + 4, y + 4, x + 18, y + 14, color, 4);
        p.Ellipse(x, y, 10, 10, color);
        p.Line(x, y + 1, x + 5, y + 5, StreetPalette.Hex(0xd8dce0), 3);
    }

    private static void Bolt(PixelCanvas p, int x, int y, Color color)
        => p.Polygon([new(x + 8, y), new(x, y + 14), new(x + 6, y + 13), new(x + 2, y + 24), new(x + 14, y + 9), new(x + 8, y + 10), new(x + 13, y)], color);

    private static void Fish(PixelCanvas p, int x, int y, Color color)
    {
        p.Ellipse(x, y, 18, 9, color);
        p.Polygon([new(x + 16, y + 4), new(x + 23, y), new(x + 23, y + 8)], color);
        p.Set(x + 4, y + 3, white);
    }

    private static void Anchor(PixelCanvas p, int x, int y, Color color)
    {
        p.Rect(x - 1, y, 3, 18, color);
        p.Rect(x - 6, y + 4, 13, 2, color);
        p.Line(x - 9, y + 11, x, y + 19, color, 3);
        p.Line(x + 9, y + 11, x, y + 19, color, 3);
    }

    private static void Leaf(PixelCanvas p, int cx, int cy, Color color)
    {
        p.Polygon([new(cx, cy - 10), new(cx + 7, cy), new(cx, cy + 9), new(cx - 7, cy)], color);
        p.Line(cx, cy - 8, cx, cy + 12, color.Shadowed(0.3f), 1);
    }

    private static void Bottle(PixelCanvas p, int x, int y, Color color)
    {
        p.Rect(x + 2, y, 3, 6, color);
        p.Rect(x, y + 6, 7, 16, color);
        p.Rect(x, y + 12, 7, 5, red.Highlighted(0.3f));
    }

    private static void Apple(PixelCanvas p, int cx, int cy, Color color)
    {
        Disc(p, cx, cy, 8, color);
        p.Rect(cx, cy - 11, 2, 4, StreetPalette.Hex(0x6a4a2c));
        p.Rect(cx + 2, cy - 11, 4, 2, StreetPalette.Leaf.Light);
        p.Set(cx - 4, cy - 4, white);
    }
}
