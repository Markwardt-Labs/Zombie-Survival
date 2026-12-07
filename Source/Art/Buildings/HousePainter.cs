namespace Markwardt.ZombieSurvival;

/// <summary>Paints detached houses with gable, hip or flat roofs, porches and chimneys.</summary>
internal static class HousePainter
{
    public static int Height(int w, int seed)
    {
        (int roof, int floors, int rise) = Plan(w, seed);
        int wall = floors == 1 ? 60 : 102;
        return wall + rise + 5;
    }

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        (int roof, int floors, int rise) = Plan(f.W, f.Seed);
        int x0 = 7;
        int x1 = f.W - 8;
        int wallW = x1 - x0 + 1;
        int wallTop = rise + 5;
        int wallH = f.H - wallTop;
        int mid = f.W / 2;
        WallMaterial material = FacadeWalls.PickHomeMaterial(f);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : FacadeColors.Wall(f));
        Ramp roofR = Ramp.Of(FacadeColors.Roof(f));
        Ramp trimR = Ramp.Of(FacadeColors.Trim(f));
        Ramp doorR = Ramp.Of(FacadeColors.Door(f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        bool shutters = f.Chance(0.5f);
        bool flowers = f.Chance(0.5f);
        Ramp shutterR = f.Chance(0.5f) ? doorR : Ramp.Of(FacadeColors.Door(f));

        FacadeWalls.Fill(f, x0, wallTop, wallW, wallH, material, wallR);
        int peakY = wallTop - rise;
        int roofTop = peakY;
        switch (roof)
        {
            case 0:
                FacadeRoofs.Gable(f, x0 - 5, x1 + 5, wallTop + 1, peakY, roofR, (x, y, w, h) =>
                {
                    FacadeWalls.Fill(f, x, y, w, h, material == WallMaterial.Brick ? WallMaterial.Siding : material, wallR);
                    for (int row = 0; row < h; row++)
                    {
                        int span = row * (mid - x0 + 5) / Math.Max(1, rise);
                        for (int px = x; px < mid - span; px++)
                        {
                            c.Clear(px, y + row);
                        }

                        for (int px = mid + span + 1; px < x + w + 3; px++)
                        {
                            c.Clear(px, y + row);
                        }
                    }
                });
                int wy = peakY + (rise / 2) - 1;
                FacadeOpenings.Window(f, mid - 5, wy, 10, 12, trimR, arch: true, sill: true);
                break;
            case 1:
                FacadeRoofs.Hip(f, x0 - 5, x1 + 5, peakY, wallTop + 3, Math.Min(rise * 3 / 2, (wallW / 2) - 8), roofR);
                if (rise >= 28 && f.Chance(0.6f))
                {
                    int count = wallW > 150 ? 2 : 1;
                    int[] centers = FacadeLayout.SlotCenters(x0 + 20, x1 - 20, count);
                    foreach (int dx in centers)
                    {
                        FacadeParts.Dormer(f, dx, wallTop - 2, 22, wallR, roofR, trimR);
                    }
                }

                break;
            default:
                FacadeRoofs.Parapet(f, x0 - 1, x1 + 1, wallTop, f.Pick(ParapetStyle.Plain, ParapetStyle.Stepped), trimR, 7);
                roofTop = wallTop - 8;
                break;
        }

        if (material == WallMaterial.Brick && f.Chance(0.4f))
        {
            FacadeWalls.Quoins(f, x0, wallTop + 2, wallW, wallH - 10, trimR);
        }
        else if (material != WallMaterial.Stone)
        {
            FacadeWalls.Pilaster(c, x0, wallTop, 3, wallH, trimR);
            FacadeWalls.Pilaster(c, x1 - 2, wallTop, 3, wallH, trimR);
        }

        if (floors == 2)
        {
            FacadeWalls.Band(c, x0, f.H - 59, wallW, 3, trimR);
            c.Rect(x0, f.H - 56, wallW, 1, new Color(0.06f, 0.05f, 0.08f, 0.4f));
        }

        FacadeWalls.Plinth(f, x0, wallW, 7, stoneR);

        if (roof != 2 && f.Chance(0.75f))
        {
            int cx = f.Chance(0.5f) ? x0 + (wallW / 5) : x1 - (wallW / 5) - 10;
            int surface = roof == 0 ? peakY + (Math.Abs((cx + 5) - mid) * rise / (mid - x0 + 5)) : peakY + (Math.Max(0, Math.Abs((cx + 5) - mid) - ((wallW / 2) - Math.Min(rise * 3 / 2, (wallW / 2) - 8))) * rise / Math.Max(1, Math.Min(rise * 3 / 2, (wallW / 2) - 8)));
            int baseY = surface + 7;
            int height = Math.Min(f.Int(15, 24), baseY - 5);
            FacadeRoofs.Chimney(f, cx, baseY, height, material == WallMaterial.Stone ? stoneR : Ramp.Of(FacadeColors.Brick(f)));
        }
        else if (roof == 2)
        {
            int cx = f.Int(x0 + 8, x1 - 24);
            switch (f.Int(0, 4))
            {
                case 0:
                    FacadeRoofs.AcUnit(f, cx, wallTop + 1);
                    break;
                case 1:
                    FacadeRoofs.Vent(f, cx, wallTop + 1);
                    break;
                case 2:
                    FacadeRoofs.Antenna(f, cx, wallTop + 1, 12);
                    break;
                default:
                    FacadeRoofs.Dish(f, cx, wallTop + 1);
                    break;
            }
        }

        // windows and door
        int slots = wallW < 150 ? 2 : 3;
        int[] slotX = FacadeLayout.SlotCenters(x0 + 3, x1 - 3, slots);
        int doorSlot = slots == 2 ? f.Int(0, 2) : f.Pick(0, 1, 1, 2);
        int ww = f.Pick(16, 18, 20);
        int groundY = f.H - 35;
        int upperY = f.H - 81;
        bool arched = f.Chance(0.2f);
        for (int i = 0; i < slots; i++)
        {
            if (i != doorSlot)
            {
                FacadeOpenings.Window(f, slotX[i] - (ww / 2), groundY, ww, 24, trimR, arch: arched, shutters: shutters, flowers: flowers && !arched, shutterRamp: shutterR);
            }

            if (floors == 2)
            {
                FacadeOpenings.Window(f, slotX[i] - (ww / 2), upperY, ww, 24, trimR, arch: arched, shutters: shutters, flowers: false, shutterRamp: shutterR);
            }
        }

        int doorX = slotX[doorSlot];
        int steps = f.Int(1, 4);
        bool porch = f.Chance(0.5f);
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, steps, stoneR);
        DoorStyle style = f.Pick(DoorStyle.Panel, DoorStyle.Panel, DoorStyle.Glass, DoorStyle.Arch);
        FacadeOpenings.Door(f, doorX, bottom, 28, 46, doorR, trimR, style);
        f.DoorX = doorX;
        f.SignY = bottom - 56;
        if (porch)
        {
            FacadeParts.Porch(f, doorX, bottom - 45, 46, roofR, trimR, f.Chance(0.5f));
        }
        else if (f.Chance(0.6f))
        {
            FacadeParts.HouseNumber(f, doorX + 19, bottom - 40);
        }

        if (f.Chance(0.5f) && f.Ruin < 3)
        {
            FacadeDecor.Lamp(f, doorX - 21, bottom - 34, FacadeColors.Warm);
        }

        if (floors == 2 && f.Chance(0.35f))
        {
            FacadeRoofs.Dish(f, x1 - 9, wallTop + 24);
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 4, wallW, wallH - 4), wallR);
        if (f.Chance(0.35f + (0.2f * f.Ruin)))
        {
            FacadeDecor.Bin(f, Math.Min(x1 - 12, doorX + 28));
        }

        _ = roofTop;
    }

    private static (int Roof, int Floors, int Rise) Plan(int w, int seed)
    {
        int roof = FacadeLayout.Roll(seed, 1, 5) switch { 0 or 1 => 0, 2 or 3 => 1, _ => 2 };
        int floors = roof == 2 ? 2 : (FacadeLayout.Roll(seed, 2, 3) == 0 ? 1 : 2);
        int rise = roof switch
        {
            0 => Math.Clamp(((w / 2) - 8) * 5 / 9, 28, 44),
            1 => 26 + FacadeLayout.Roll(seed, 3, 7),
            _ => 9,
        };
        return (roof, floors, rise);
    }
}
