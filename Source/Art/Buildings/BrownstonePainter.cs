namespace Markwardt.ZombieSurvival;

/// <summary>Paints a narrow stone townhouse with a high stoop, tall windows, a bracketed cornice and a basement level.</summary>
internal static class BrownstonePainter
{
    private static readonly int Pitch = 30;

    private static readonly int Ground = 70;

    private static int Floors(int seed)
        => 3 + FacadeLayout.Roll(seed, 1, 2);

    public static int Height(int w, int seed)
        => Ground + (Pitch * (Floors(seed) - 1)) + 28;

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = Floors(f.Seed);
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int g0 = f.H - Ground;
        int wallTop = g0 - (Pitch * (floors - 1)) - 10;
        Color stone = f.Pick(Color.FromHtml("8a6a58"), Color.FromHtml("94705e"), Color.FromHtml("a07a62"), Color.FromHtml("7e6460"), Color.FromHtml("a89678"));
        Ramp wallR = Ramp.Of(stone);
        Ramp trimR = Ramp.Of(f.Pick(Color.FromHtml("d6ccb4"), Color.FromHtml("c4b8a0"), Color.FromHtml("54463c")));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        Ramp stoneR = Ramp.Of(new Color(0.52f, 0.5f, 0.52f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Stone, wallR);

        int rx = f.Int(x0 + 8, Math.Max(x0 + 9, x1 - 26));
        if (f.Chance(0.5f))
        {
            FacadeRoofs.Chimney(f, rx, wallTop + 4, 14, Ramp.Of(FacadeColors.Brick(f)));
        }
        else if (f.Chance(0.5f))
        {
            FacadeRoofs.Antenna(f, rx, wallTop + 2, 14);
        }
        else
        {
            FacadeRoofs.Vent(f, rx, wallTop + 2);
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Curved, ParapetStyle.Pediment), trimR, 10);
        FacadeWalls.Cornice(f, x0 + 1, wallTop + 10, wallW - 2, trimR, true);
        int brackets = Math.Max(3, wallW / 16);
        foreach (int bx in FacadeLayout.SlotCenters(x0 + 6, x1 - 6, brackets))
        {
            c.Rect(bx - 1, wallTop + 17, 3, 5, trimR.Shade);
            c.Rect(bx - 1, wallTop + 17, 3, 1, trimR.Light);
        }

        int n = wallW < 124 ? 2 : 3;
        int[] cx = FacadeLayout.SlotCenters(x0 + 9, x1 - 9, n);
        int doorSlot = f.Chance(0.5f) ? 0 : n - 1;
        bool arch = f.Chance(0.5f);
        bool shutters = f.Chance(0.3f);
        Ramp shutterR = Ramp.Of(FacadeColors.Door(f));
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (Pitch * i) + 3;
            int h = i == 1 ? 26 : 22;
            for (int k = 0; k < n; k++)
            {
                FacadeOpenings.Window(f, cx[k] - 7, wy + (26 - h), 14, h, trimR, arch: arch && i > 1, shutters: shutters, shutterRamp: shutterR, flowers: i == 1 && f.Chance(0.3f));
            }

            FacadeWalls.Band(c, x0, g0 - (Pitch * i) + Pitch - 1, wallW, 2, trimR);
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 9, stoneR);
        int steps = f.Int(3, 6);
        int doorX = cx[doorSlot];
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, steps, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, doorR, trimR, f.Pick(DoorStyle.Panel, DoorStyle.Arch, DoorStyle.Glass));
        f.DoorX = doorX;
        int hoodY = bottom - 52;
        FacadeWalls.Band(c, doorX - 20, hoodY, 40, 5, trimR);
        c.Rect(doorX - 19, hoodY + 5, 2, 4, trimR.Dark);
        c.Rect(doorX + 17, hoodY + 5, 2, 4, trimR.Dark);
        f.Use(doorX - 20, hoodY, 40, 5);
        FacadeParts.HouseNumber(f, doorX + 21, bottom - 36);
        for (int k = 0; k < n; k++)
        {
            if (k == doorSlot)
            {
                continue;
            }

            FacadeOpenings.Window(f, cx[k] - 8, f.H - 56, 16, 28, trimR, arch: arch, flowers: f.Chance(0.25f));
        }

        // Barred basement slits under the parlour windows.
        for (int k = 0; k < n; k++)
        {
            if (k != doorSlot)
            {
                FacadeOpenings.Window(f, cx[k] - 6, f.H - 18, 12, 9, trimR, bars: true, sill: false);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 24, wallW, g0 - wallTop - 24), wallR);
    }
}
