namespace Markwardt.ZombieSurvival;

/// <summary>Paints a tall glass and concrete tower of many identical storeys with a lobby, a crown of rooftop machinery and sometimes a setback.</summary>
internal static class HighrisePainter
{
    private static readonly int pitch = 22;

    private static int Floors(int seed)
        => 5 + FacadeLayout.Roll(seed, 1, 3);

    public static int Height(int w, int seed)
        => 58 + (pitch * (Floors(seed) - 1)) + 30;

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = Floors(f.Seed);
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int g0 = f.H - 58;
        int wallTop = g0 - (pitch * (floors - 1)) - 4;
        int style = f.Int(0, 3);
        Ramp frameR = Ramp.Of(f.Pick(new Color(0.4f, 0.46f, 0.54f), new Color(0.5f, 0.52f, 0.5f), new Color(0.3f, 0.36f, 0.42f), new Color(0.54f, 0.46f, 0.4f)));
        Ramp pierR = Ramp.Of(FacadeColors.Wall(f).Mixed(new Color(0.55f, 0.56f, 0.6f), 0.65f));
        Ramp trimR = Ramp.Of(new Color(0.58f, 0.58f, 0.62f));
        Ramp stoneR = Ramp.Of(new Color(0.42f, 0.42f, 0.46f));
        int setback = f.Chance(0.5f) ? f.Int(14, 26) : 0;
        int topX0 = x0 + setback;
        int topX1 = x1 - setback;
        int setbackRows = setback > 0 ? 2 : 0;
        int solidTop = wallTop + (setbackRows * pitch);
        FacadeWalls.Fill(f, x0, solidTop, wallW, f.H - solidTop, WallMaterial.Concrete, pierR);
        if (setback > 0)
        {
            FacadeWalls.Fill(f, topX0, wallTop, topX1 - topX0 + 1, (setbackRows * pitch) + 2, WallMaterial.Concrete, pierR);
            FacadeRoofs.Parapet(f, x0, x1, solidTop, ParapetStyle.Plain, trimR, 4);
        }

        int mid = (topX0 + topX1) / 2;
        switch (f.Int(0, 4))
        {
            case 0:
                c.Rect(mid, wallTop - 28, 2, 28, f.Ink);
                c.Rect(mid, wallTop - 27, 1, 27, new Color(0.6f, 0.6f, 0.64f));
                c.Rect(mid - 3, wallTop - 14, 8, 1, new Color(0.6f, 0.6f, 0.64f));
                FacadeRoofs.AcUnit(f, topX0 + 8, wallTop + 2, 18);
                break;
            case 1:
                FacadeRoofs.AcUnit(f, topX0 + 8, wallTop + 2, 20);
                FacadeRoofs.AcUnit(f, topX1 - 30, wallTop + 2, 20);
                FacadeRoofs.Vent(f, mid - 4, wallTop + 2);
                break;
            case 2:
                FacadeRoofs.WaterTank(f, topX0 + 10, wallTop + 3);
                FacadeRoofs.Dish(f, topX1 - 24, wallTop + 2);
                break;
            default:
                c.Rect(mid - 12, wallTop - 10, 24, 10, f.Ink);
                c.Rect(mid - 11, wallTop - 9, 22, 9, trimR.Shade);
                c.Rect(mid - 11, wallTop - 9, 22, 1, trimR.High);
                FacadeRoofs.Antenna(f, mid + 6, wallTop - 10, 14);
                break;
        }

        FacadeRoofs.Parapet(f, topX0, topX1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 5);
        int pier = style == 2 ? 6 : 4;
        int pitchX = style == 0 ? 22 : style == 1 ? 17 : 26;
        int paneW = pitchX - pier;
        for (int i = 1; i < floors; i++)
        {
            int floorBottom = g0 - (pitch * (i - 1));
            int wy = floorBottom - pitch + 5;
            bool narrow = setback > 0 && i >= floors - setbackRows;
            int ax0 = narrow ? topX0 : x0;
            int ax1 = narrow ? topX1 : x1;
            int count = Math.Max(2, (ax1 - ax0 - 6) / pitchX);
            int start = ((ax0 + ax1) / 2) - ((count * pitchX) / 2) + (pier / 2);
            for (int k = 0; k < count; k++)
            {
                FacadeOpenings.Window(f, start + (k * pitchX), wy, paneW, pitch - 9, frameR, sill: false);
            }

            if (style != 1 || i % 2 == 0)
            {
                FacadeWalls.Band(c, ax0, floorBottom - pitch + pitch - 2, ax1 - ax0 + 1, 2, trimR);
            }
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int doorX = (x0 + x1) / 2;
        int signW = Math.Min(wallW - 20, PixelFont.Measure(f.Name) + 16);
        FacadeDecor.SignBoard(f, doorX - (signW / 2), g0 + 3, signW, 11, Ramp.Of(new Color(0.18f, 0.22f, 0.28f)), new Color(0.84f, 0.84f, 0.76f), f.Name, true, 1);
        f.SignY = g0 + 3;
        for (int side = 0; side < 2; side++)
        {
            int rangeX0 = side == 0 ? x0 + 6 : doorX + 30;
            int rangeX1 = side == 0 ? doorX - 30 : x1 - 6;
            int cols = Math.Max(1, (rangeX1 - rangeX0) / 40);
            foreach (int cx in FacadeLayout.SlotCenters(rangeX0, rangeX1, cols))
            {
                FacadeOpenings.Window(f, cx - 14, f.H - 36, 28, 28, frameR, sill: false);
            }
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 40, f.Int(0, 3), stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 40, 46, Ramp.Of(new Color(0.34f, 0.4f, 0.48f)), frameR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 40;
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, g0 - wallTop - 14), pierR);
    }
}
