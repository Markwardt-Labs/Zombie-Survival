namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the round eleven vehicles: a station wagon with a roof rack, a hearse, an airport shuttle minibus, a refrigerated fish truck, a street sweeper and a pickup with a camper shell. Each is built on the shared car and van bodies (so doors, glass, wear and tires vary with the seed like the other wrecks) with its own trim.</summary>
internal static class StreetEleventhVehicles
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["station_wagon"] = StationWagon,
        ["hearse"] = Hearse,
        ["shuttle_minibus"] = ShuttleMinibus,
        ["reefer_truck"] = ReeferTruck,
        ["street_sweeper"] = StreetSweeper,
        ["camper_pickup"] = CamperPickup,
    };

    private static readonly Color dirt = StreetPalette.Hex(0x6a6460);

    private static void Wheel(PixelCanvas c, int cx, int gy, int d)
    {
        c.Ellipse(cx - (d / 2), gy - d + 1, d, d, StreetPalette.Soot);
        c.Ellipse(cx - (d / 2) + 2, gy - d + 3, d - 4, d - 4, StreetPalette.Steel.Dark);
        c.Rect(cx - 1, gy - (d / 2), 2, 2, StreetPalette.Steel.Light);
    }

    public static void StationWagon(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp paint = StreetRamp.Of(StreetPalette.Hex(new[] { 0x6a8a6a, 0xa89a78, 0x7a8aa8, 0xa84a3a, 0xc8c0a8, 0x5a6a52 }[seed % 6]).Mixed(dirt, 0.15f));
        StreetVehicles.Sedan(c, r, seed, false, paint, p =>
        {
            // The roof runs on to the tail gate, with a long side window under it.
            p.Polygon([new(8, 20), new(11, 9), new(35, 6), new(33, 8), new(26, 20)], paint.Mid);
            p.Polygon([new(13, 19), new(15, 11), new(31, 9), new(31, 19)], StreetPalette.Glass.Dark);
            p.Rect(15, 11, 16, 1, StreetPalette.Glass.Light);
            p.Rect(31, 9, 1, 11, paint.Deep);
            // Imitation wood side panels.
            p.Rect(4, 24, 80, 4, StreetPalette.Wood.Mid);
            p.Rect(4, 24, 80, 1, StreetPalette.Wood.Light);
            p.Rect(4, 27, 80, 1, StreetPalette.WoodDark.Mid);
            // A roof rack with a trunk and a rolled tarp, or bare.
            p.Rect(12, 4, 48, 1, StreetPalette.Iron.Mid);
            p.Rect(14, 5, 1, 2, StreetPalette.Iron.Dark);
            p.Rect(56, 5, 1, 2, StreetPalette.Iron.Dark);
            if (seed % 3 != 1)
            {
                p.Rect(18, 0, 22, 4, StreetPalette.Wood.Dark);
                p.Rect(18, 0, 22, 1, StreetPalette.Wood.Light);
                p.Rect(28, 0, 2, 4, StreetPalette.Iron.Dark);
            }

            if (seed % 3 == 2)
            {
                p.Rect(42, 1, 14, 3, StreetPalette.Cloth.Mid);
                p.Rect(42, 1, 14, 1, StreetPalette.Cloth.Light);
            }
        });
    }

    public static void Hearse(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp black = StreetRamp.Of(StreetPalette.Hex(seed % 3 == 0 ? 0x1c1c22 : seed % 3 == 1 ? 0x26242c : 0x2a2e3a).Mixed(dirt, 0.1f));
        StreetVehicles.Sedan(c, r, seed, false, black, p =>
        {
            // A long glass box behind the driver with curtains and a spray of flowers or an empty bed.
            p.Polygon([new(6, 20), new(8, 9), new(36, 6), new(33, 8), new(28, 20)], black.Mid);
            p.Polygon([new(10, 19), new(11, 10), new(31, 9), new(31, 19)], StreetPalette.Glass.Dark);
            p.Rect(11, 10, 20, 1, StreetPalette.Glass.Light);
            p.Rect(11, 11, 3, 8, StreetPalette.Hex(0xd8d0c0));
            p.Rect(28, 11, 3, 8, StreetPalette.Hex(0xd8d0c0));
            if (seed % 2 == 0)
            {
                Color[] blooms = [StreetPalette.Hex(0xe8e0e0), StreetPalette.Hex(0xc03a4a), StreetPalette.Hex(0xe8c8d0)];
                for (int i = 0; i < 6; i++)
                {
                    p.Rect(15 + (i * 2), 15 + (i % 3), 3, 3, blooms[i % 3]);
                }
            }
            else
            {
                p.Rect(13, 16, 16, 3, StreetPalette.Wood.Dark);
                p.Rect(13, 16, 16, 1, StreetPalette.Wood.Light);
            }

            // Chrome and gold trim, and a roof rail.
            p.Rect(4, 22, 84, 1, StreetPalette.Steel.Light);
            p.Rect(4, 25, 60, 1, StreetPalette.Hex(0xb89a40));
            p.Rect(12, 5, 24, 1, StreetPalette.Steel.Mid);
            p.Rect(2, 24, 2, 4, StreetPalette.Steel.Light);
        });
    }

    public static void ShuttleMinibus(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp white = StreetRamp.Of(StreetPalette.Hex(seed % 3 == 0 ? 0xe0e0d8 : seed % 3 == 1 ? 0xd8dce8 : 0xe8dcc0).Mixed(dirt, 0.14f));
        StreetVehicles.Van(c, r, seed, white, p =>
        {
            Color teal = StreetPalette.Hex(seed % 2 == 0 ? 0x2a7a8a : 0xa8402a);
            p.Rect(3, 12, 58, 11, StreetPalette.Glass.Dark);
            for (int x = 3; x < 61; x += 10)
            {
                p.Rect(x + 8, 12, 2, 11, white.Dark);
            }

            p.Rect(3, 12, 58, 1, StreetPalette.Glass.Light);
            p.Rect(3, 27, 98, 4, teal);
            p.Rect(3, 27, 98, 1, teal.Lightened(0.2f));
            // A luggage rack on the roof, loaded or bare.
            p.Rect(6, 3, 52, 1, StreetPalette.Iron.Mid);
            if (seed % 3 != 2)
            {
                p.Rect(10, 0, 14, 3, StreetPalette.Hex(0x7a3a3a));
                p.Rect(26, 0, 12, 3, StreetPalette.Hex(0x3a4a6a));
                p.Rect(40, 1, 14, 2, StreetPalette.Hex(0x4a5a3a));
            }

            PixelText.Draw(p, "SHUTTLE", 10, 32, StreetPalette.Soot);
        });
    }

    public static void ReeferTruck(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp box = StreetRamp.Of(StreetPalette.Hex(seed % 2 == 0 ? 0xe4e8ea : 0xc8d8dc).Mixed(dirt, 0.12f));
        StreetVehicles.Van(c, r, seed, box, p =>
        {
            Color blue = StreetPalette.Hex(0x2a5a9a);
            p.Rect(3, 9, 58, 36, box.Mid);
            p.Rect(3, 9, 58, 1, box.Light);
            for (int x = 10; x < 60; x += 12)
            {
                p.Rect(x, 10, 1, 34, box.Dark);
            }

            p.Rect(3, 24, 58, 4, blue);
            p.Rect(3, 24, 58, 1, blue.Lightened(0.2f));
            PixelText.Draw(p, "FRESH FISH", 6, 14, blue);
            // The cooling unit rides over the cab end of the box.
            p.Rect(44, 0, 18, 6, StreetPalette.Steel.Dark);
            p.Rect(44, 0, 18, 1, StreetPalette.Steel.Light);
            for (int x = 46; x < 60; x += 3)
            {
                p.Rect(x, 2, 1, 3, StreetPalette.Soot);
            }

            // Frost on the door seal and an ice crust where it leaks.
            p.Rect(60, 12, 2, 32, StreetPalette.Hex(0xcfe6f2));
            p.Rect(8, 44, 6, 1, StreetPalette.Hex(0xcfe6f2));
        });
    }

    public static void StreetSweeper(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        StreetRamp paint = StreetRamp.Of(StreetPalette.Hex(seed % 2 == 0 ? 0xd8a020 : 0xd8d8d0).Mixed(dirt, 0.15f));
        StreetVehicles.Van(c, r, seed, paint, p =>
        {
            // A hopper behind the cab with a hazard stripe, a beacon and the brush under the nose.
            p.Rect(3, 9, 56, 34, paint.Dark);
            p.Rect(4, 10, 54, 3, StreetPalette.Soot);
            for (int x = 4; x < 56; x += 8)
            {
                p.Polygon([new(x, 36), new(x + 4, 36), new(x + 8, 42), new(x + 4, 42)], StreetPalette.Soot);
            }

            p.Rect(3, 18, 56, 3, paint.Light);
            p.Rect(66, 0, 8, 4, StreetPalette.Hex(0xe8a020));
            p.Rect(67, 0, 3, 1, StreetPalette.Hex(0xfff0a0));
            p.Ellipse(90, 38, 14, 10, StreetPalette.Rubber.Dark);
            for (int x = 92; x < 103; x += 2)
            {
                p.Rect(x, 44, 1, 3, StreetPalette.Hex(0x8a7a5a));
            }

            PixelText.Draw(p, "CITY", 8, 26, StreetPalette.Soot);
        });
    }

    public static void CamperPickup(PixelCanvas c, RandomNumberGenerator r, int seed)
    {
        int gy = c.Height - 1;
        StreetRamp paint = StreetRamp.Of(StreetPalette.CarPaints[((seed * 3) + 1) % StreetPalette.CarPaints.Length].Mixed(dirt, 0.18f));
        StreetRamp shell = StreetRamp.Of(StreetPalette.Hex(seed % 2 == 0 ? 0xe0dccc : 0xb8c8b0).Mixed(dirt, 0.12f));
        c.Rect(2, gy - 12, 96, 5, StreetPalette.Iron.Dark);
        c.Polygon([new(54, gy - 12), new(54, gy - 34), new(64, gy - 38), new(86, gy - 38), new(92, gy - 24), new(98, gy - 20), new(98, gy - 12)], paint.Mid);
        c.Polygon([new(58, gy - 33), new(65, gy - 36), new(84, gy - 36), new(88, gy - 25), new(58, gy - 25)], StreetPalette.Glass.Dark);
        c.Rect(58, gy - 33, 24, 1, StreetPalette.Glass.Light);
        c.Rect(54, gy - 12, 44, 3, paint.Dark);
        // The camper shell: a rounded white box over the bed with a small window, a vent and a ladder.
        c.Polygon([new(2, gy - 12), new(2, gy - 36), new(6, gy - 42), new(46, gy - 42), new(53, gy - 36), new(53, gy - 12)], shell.Mid);
        c.Rect(2, gy - 38, 51, 1, shell.Light);
        c.Rect(2, gy - 14, 51, 2, shell.Dark);
        c.Rect(12, gy - 34, 22, 10, StreetPalette.Glass.Dark);
        c.Rect(12, gy - 34, 22, 1, StreetPalette.Glass.Light);
        c.Rect(22, gy - 34, 1, 10, shell.Dark);
        c.Rect(36, gy - 46, 8, 4, StreetPalette.Steel.Mid);
        c.Rect(37, gy - 47, 6, 1, StreetPalette.Steel.Light);
        c.Rect(3, gy - 36, 1, 22, StreetPalette.Iron.Mid);
        if (seed % 3 == 0)
        {
            c.Rect(2, gy - 30, 3, 8, StreetPalette.Hex(0x3a5aa8));
        }

        c.Rect(95, gy - 22, 3, 4, StreetPalette.Hex(0xe8d890));
        Wheel(c, 20, gy, 14);
        Wheel(c, 76, gy, 14);
        c.Outline(StreetPalette.Outline);
    }
}
