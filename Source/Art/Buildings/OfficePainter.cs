namespace Markwardt.ZombieSurvival;

/// <summary>Paints an office block with ribbon glass floors, a lobby and rooftop machinery.</summary>
internal static class OfficePainter
{
    public static int Height(int w, int seed)
        => FacadeLayout.Roll(seed, 1, 2) == 0 ? 186 : 200;

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = FacadeLayout.Roll(f.Seed, 1, 2) == 0 ? 4 : 5;
        int s = floors == 4 ? 34 : 29;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int g0 = f.H - 58;
        int wallTop = g0 - (s * (floors - 1)) - 12;
        int inset = f.Chance(0.5f) ? f.Int(18, 36) : 0;
        Ramp frameR = Ramp.Of(f.Pick(new Color(0.46f, 0.48f, 0.52f), new Color(0.54f, 0.5f, 0.44f), new Color(0.36f, 0.4f, 0.46f)));
        Ramp pierR = Ramp.Of(FacadeColors.Wall(f).Mixed(new Color(0.6f, 0.6f, 0.62f), 0.6f));
        Ramp trimR = Ramp.Of(new Color(0.6f, 0.6f, 0.62f));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        int topX0 = x0 + inset;
        int topX1 = x1 - inset;
        FacadeWalls.Fill(f, x0, wallTop + (inset > 0 ? s : 0), wallW, f.H - wallTop - (inset > 0 ? s : 0), WallMaterial.Concrete, pierR);
        if (inset > 0)
        {
            FacadeWalls.Fill(f, topX0, wallTop, topX1 - topX0 + 1, s + 2, WallMaterial.Concrete, pierR);
            FacadeRoofs.Parapet(f, x0, x1, wallTop + s, ParapetStyle.Plain, trimR, 6);
        }

        int rx = f.Int(topX0 + 6, Math.Max(topX0 + 7, topX1 - 50));
        switch (f.Int(0, 3))
        {
            case 0:
                FacadeRoofs.AcUnit(f, rx, wallTop + 2, 18);
                FacadeRoofs.Vent(f, rx + 26, wallTop + 2);
                break;
            case 1:
                FacadeRoofs.Antenna(f, rx, wallTop + 2, 12);
                FacadeRoofs.Dish(f, rx + 18, wallTop + 2);
                break;
            default:
                FacadeRoofs.Vent(f, rx, wallTop + 2);
                FacadeRoofs.AcUnit(f, rx + 14, wallTop + 2, 22);
                break;
        }

        FacadeRoofs.Parapet(f, topX0, topX1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
        int paneW = 20;
        int pitch = 24;
        for (int i = 0; i < floors - 1; i++)
        {
            int floorBottom = g0 - (s * i);
            int wy = floorBottom - s + 8;
            int avail = (i == floors - 2 && inset > 0 ? topX1 - topX0 : wallW) - 8;
            int count = Math.Max(2, avail / pitch);
            int start = ((i == floors - 2 && inset > 0 ? topX0 : x0) + ((avail + 8) / 2)) - ((count * pitch) / 2);
            if (i == floors - 2 && inset > 0)
            {
                start = ((topX0 + topX1) / 2) - ((count * pitch) / 2);
            }
            else
            {
                start = ((x0 + x1) / 2) - ((count * pitch) / 2);
            }

            for (int k = 0; k < count; k++)
            {
                FacadeOpenings.Window(f, start + (k * pitch) + 2, wy, paneW, s - 12, frameR, sill: false);
            }

            FacadeWalls.Band(c, x0, floorBottom - s + 2 + (s - 4) - 0, wallW, 3, trimR);
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        int nameW = Math.Min(wallW - 20, PixelFont.Measure(f.Name) + 18);
        int doorX = (x0 + x1) / 2;
        nameW = Math.Min(nameW, topX1 - topX0 - 10);
        FacadeDecor.SignBoard(f, doorX - (nameW / 2), wallTop + 9, nameW, 11, Ramp.Of(new Color(0.2f, 0.24f, 0.3f)), new Color(0.84f, 0.84f, 0.76f), f.Name, true, 1);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int slots = Math.Max(2, (wallW - 80) / 50);
        for (int side = 0; side < 2; side++)
        {
            int rangeX0 = side == 0 ? x0 + 6 : doorX + 30;
            int rangeX1 = side == 0 ? doorX - 30 : x1 - 6;
            int cols = Math.Max(1, (rangeX1 - rangeX0) / 36);
            int[] centers = FacadeLayout.SlotCenters(rangeX0, rangeX1, cols);
            foreach (int cx in centers)
            {
                FacadeOpenings.Window(f, cx - 13, f.H - 38, 26, 26, frameR, sill: true, bars: false);
            }
        }

        _ = slots;
        int bottom = FacadeOpenings.Stoop(f, doorX, 40, f.Int(1, 3), stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 40, 46, Ramp.Of(new Color(0.4f, 0.44f, 0.5f)), frameR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 40;
        f.SignY = wallTop + 9;
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 14, wallW, g0 - wallTop - 14), pierR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, doorX + 30);
        }
    }
}
