namespace Markwardt.ZombieSurvival;

/// <summary>Paints multi floor apartment blocks with fire escapes, balconies, AC units and laundry lines.</summary>
internal static class ApartmentsPainter
{
    public static int Height(int w, int seed)
    {
        int floors = 3 + FacadeLayout.Roll(seed, 1, 2);
        return 80 + ((floors == 4 ? 35 : 36) * (floors - 1)) + (floors == 3 ? 34 : 14);
    }

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int floors = 3 + FacadeLayout.Roll(f.Seed, 1, 2);
        int s = floors == 4 ? 35 : 36;
        int margin = floors == 3 ? 34 : 14;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - (80 + (s * (floors - 1)));
        int g0 = f.H - 58;
        WallMaterial material = f.Pick(WallMaterial.Brick, WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Concrete);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, material, wallR);

        int n = Math.Max(4, (wallW - 16) / 34);
        int[] cx = FacadeLayout.SlotCenters(x0 + 8, x1 - 8, n);
        int escapeSlot = f.Chance(0.6f) ? f.Pick(1, n - 2) : -1;
        int doorSlot = n / 2;
        if (escapeSlot == doorSlot)
        {
            escapeSlot = -1;
        }

        int rooftop = f.Int(0, 5);
        int rx = f.Int(x0 + 10, x1 - 40);
        switch (rooftop)
        {
            case 0 when margin >= 28:
                FacadeRoofs.WaterTank(f, rx, wallTop + 3);
                break;
            case 1:
                FacadeRoofs.Antenna(f, rx, wallTop + 2, 14);
                break;
            case 2:
                FacadeRoofs.Vent(f, rx, wallTop + 2);
                FacadeRoofs.Vent(f, rx + 14, wallTop + 2);
                break;
            case 3:
                FacadeRoofs.AcUnit(f, rx, wallTop + 2, 16);
                FacadeRoofs.Dish(f, rx + 26, wallTop + 2);
                break;
            default:
                FacadeRoofs.Dish(f, rx, wallTop + 2);
                break;
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped, ParapetStyle.Pediment), trimR, 9);
        FacadeWalls.Cornice(f, x0 + 1, wallTop + 9, wallW - 2, trimR, f.Chance(0.5f));
        int boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name) + 16);
        FacadeDecor.SignBoard(f, ((x0 + x1) / 2) - (boardW / 2), wallTop + 17, boardW, 11, Ramp.Of(new Color(0.22f, 0.2f, 0.24f)), new Color(0.82f, 0.78f, 0.64f), f.Name, false, 1);

        for (int i = 1; i < floors; i++)
        {
            int line = g0 - (s * i);
            FacadeWalls.Band(c, x0, line + s - 1, wallW, 3, trimR);
        }

        FacadeWalls.Band(c, x0, g0 - 1, wallW, 3, trimR);
        int[] winY = new int[floors];
        for (int i = 1; i < floors; i++)
        {
            int wy = g0 - (s * i) + 9;
            winY[i] = wy;
            for (int k = 0; k < n; k++)
            {
                bool escape = k == escapeSlot;
                bool arch = k % 2 == 0 && f.Chance(0.2f);
                FacadeOpenings.Window(f, cx[k] - 8, wy, 16, 22, trimR, arch: arch);
                if (escape)
                {
                    continue;
                }

                if (f.Chance(0.18f))
                {
                    FacadeDecor.Balcony(f, cx[k] - 11, wy + 25, 22, stoneR);
                }
                else if (f.Chance(0.2f))
                {
                    FacadeRoofs.AcUnit(f, cx[k] - 7, wy + 37, 14);
                }
            }

            if (f.Chance(0.35f) && n > 3)
            {
                int k = f.Int(0, n - 1);
                if (k != escapeSlot && k + 1 != escapeSlot)
                {
                    FacadeDecor.LaundryLine(f, cx[k] + 10, cx[k + 1] - 10, wy + 4);
                }
            }
        }

        if (escapeSlot >= 0)
        {
            FacadeDecor.FireEscape(f, cx[escapeSlot] - 13, winY[1] + 24, 26, floors - 1, s);
        }

        FacadeWalls.Plinth(f, x0, wallW, 7, stoneR);
        for (int k = 0; k < n; k++)
        {
            if (k == doorSlot)
            {
                continue;
            }

            FacadeOpenings.Window(f, cx[k] - 9, f.H - 36, 18, 22, trimR, bars: f.Chance(0.6f));
        }

        int doorX = cx[doorSlot];
        int steps = f.Int(1, 4);
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, steps, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, doorR, trimR, f.Pick(DoorStyle.Glass, DoorStyle.Steel, DoorStyle.Panel));
        f.DoorX = doorX;
        FacadeWalls.Band(c, doorX - 21, bottom - 52, 42, 5, trimR);
        c.Rect(doorX - 20, bottom - 47, 2, 3, trimR.Dark);
        c.Rect(doorX + 18, bottom - 47, 2, 3, trimR.Dark);
        f.Use(doorX - 21, bottom - 52, 42, 5);
        f.SignY = wallTop + 17;
        FacadeParts.HouseNumber(f, doorX + 21, bottom - 36);

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 31, wallW, f.H - wallTop - 31), wallR);
        if (f.Chance(0.5f))
        {
            FacadeDecor.Bin(f, Math.Min(x1 - 12, doorX + 30));
        }
    }
}
