namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Downtown landmarks: the power plant and the radio tower.</summary>
internal static class LandmarksDowntown
{
    /// <summary>A big brick generating hall with a cooling tower, a banded smokestack, a roof gantry of insulators and a steel doored entrance.</summary>
    public static void PowerPlant(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 100;
        bool towerLeft = f.Chance(0.5f);
        Ramp brickR = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.5f, 0.4f, 0.36f), 0.3f));
        Ramp trimR = Ramp.Of(new Color(0.62f, 0.6f, 0.58f));
        Ramp steelR = Ramp.Of(new Color(0.4f, 0.44f, 0.5f));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        Ramp concreteR = Ramp.Of(new Color(0.72f, 0.72f, 0.7f));

        int towerX = towerLeft ? x0 + 62 : x1 - 62;
        int stackX = towerLeft ? x1 - 34 : x0 + 34;
        int towerTop = 40;
        CoolingTower(f, towerX, wallTop + 4, towerTop, concreteR);
        LandmarkParts.Smoke(f, towerX - 2, towerTop - 3, 30, towerLeft ? 8 : -8);
        LandmarkParts.Stack(f, stackX, wallTop + 4, 92, 22, 15, brickR, true);
        LandmarkParts.Smoke(f, stackX, wallTop - 92 - 4, 32, towerLeft ? -6 : 6);

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, brickR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);
        int pedW = 124;
        FacadeWalls.Fill(f, mid - (pedW / 2), wallTop - 17, pedW, 18, WallMaterial.Brick, brickR);
        FacadeWalls.Band(c, mid - (pedW / 2) - 2, wallTop - 20, pedW + 4, 4, trimR);
        int boardW = Math.Min(pedW - 12, PixelFont.Measure(f.Name) + 12);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop - 15, boardW, 12, Ramp.Of(new Color(0.18f, 0.2f, 0.26f)), new Color(0.92f, 0.86f, 0.5f), f.Name, false, 1);
        f.SignY = wallTop - 15;

        int bays = Math.Max(4, (wallW - 20) / 54);
        int[] centers = FacadeLayout.SlotCenters(x0 + 8, x1 - 8, bays);
        int pitch = centers.Length > 1 ? centers[1] - centers[0] : 50;
        for (int i = 0; i < bays; i++)
        {
            int cx = centers[i];
            if (i < bays - 1)
            {
                FacadeWalls.Pilaster(c, cx + (pitch / 2) - 2, wallTop + 8, 4, f.H - wallTop - 14, trimR);
            }

            bool doorBay = Math.Abs(cx - mid) <= pitch / 2;
            FacadeOpenings.Window(f, cx - 11, wallTop + 14, 22, 34, steelR, arch: true, sill: false);
            if (!doorBay)
            {
                FacadeOpenings.Window(f, cx - 10, f.H - 46, 20, 24, steelR, sill: false, bars: f.Chance(0.35f));
            }
        }

        FacadeWalls.Band(c, x0, wallTop + 54, wallW, 3, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int bottom = FacadeOpenings.Stoop(f, mid, 38, 1, stoneR);
        FacadeOpenings.Door(f, mid, bottom, 38, 44, Ramp.Of(new Color(0.38f, 0.42f, 0.46f)), steelR, DoorStyle.Steel);
        f.DoorX = mid;
        f.DoorW = 38;
        LandmarkParts.Hazard(f, mid - 22, f.H - 8, 44, 2);

        int pipeY = f.H - 14;
        int pipeX0 = towerLeft ? mid + 30 : x0 + 8;
        int pipeX1 = towerLeft ? x1 - 8 : mid - 30;
        if (pipeX1 - pipeX0 > 30)
        {
            LandmarkParts.PipeH(f, pipeX0, pipeY, pipeX1 - pipeX0, 4, new Color(0.46f, 0.5f, 0.54f));
            LandmarkParts.Valve(f, (pipeX0 + pipeX1) / 2, pipeY - 6);
        }

        Gantry(f, towerLeft ? mid + 66 : mid - 94, wallTop);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 12, wallW, f.H - wallTop - 12), brickR);
    }

    /// <summary>A low studio block under a tall banded lattice mast with guy wires, a dish and a dead on air sign.</summary>
    public static void RadioTower(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 86;
        bool mastLeft = f.Chance(0.5f);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.62f, 0.62f, 0.64f), new Color(0.58f, 0.62f, 0.6f), new Color(0.66f, 0.62f, 0.56f)));
        Ramp trimR = Ramp.Of(new Color(0.76f, 0.76f, 0.74f));
        Ramp frameR = Ramp.Of(new Color(0.34f, 0.38f, 0.44f));
        Ramp stoneR = Ramp.Of(new Color(0.46f, 0.46f, 0.5f));
        int mastX = mastLeft ? x0 + 44 : x1 - 44;
        int mastBase = wallTop + 2;
        int mastHeight = wallTop - 8;
        LandmarkParts.Lattice(f, mastX, mastBase, mastHeight, 30, 6, true);
        int guy = mastLeft ? x1 - 6 : x0 + 6;
        c.Line(mastX, mastBase - (mastHeight * 2 / 3), guy, wallTop - 1, new Color(0.3f, 0.3f, 0.34f));
        c.Line(mastX, mastBase - (mastHeight / 3), mastLeft ? x0 + 8 : x1 - 8, wallTop - 1, new Color(0.3f, 0.3f, 0.34f));
        FacadeRoofs.Dish(f, mastX + (mastLeft ? 20 : -20), wallTop - 4);
        c.Rect(mastX - 8, mastBase - (mastHeight / 2), 5, 2, LandmarkParts.Steel);
        c.Rect(mastX + 4, mastBase - (mastHeight / 2) - 6, 5, 2, LandmarkParts.Steel);

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Concrete, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 6);
        int stripX = mastLeft ? x1 - 90 : x0 + 8;
        FacadeRoofs.AcUnit(f, stripX + 8, wallTop + 2, 18);
        FacadeRoofs.Vent(f, stripX + 40, wallTop + 2);
        int doorX = mastLeft ? x0 + 120 : x1 - 120;
        doorX = Math.Clamp(doorX, x0 + 60, x1 - 60);
        int boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name) + 16);
        int boardX = Math.Clamp(doorX - (boardW / 2), x0 + 6, x1 - boardW - 6);
        FacadeDecor.SignBoard(f, boardX, wallTop + 11, boardW, 12, Ramp.Of(new Color(0.16f, 0.18f, 0.24f)), new Color(0.88f, 0.86f, 0.76f), f.Name, true, 1);
        f.SignY = wallTop + 11;
        int[] sc = FacadeLayout.SlotCenters(x0 + 10, x1 - 10, Math.Max(4, wallW / 52));
        foreach (int cx in sc)
        {
            if (Math.Abs(cx - doorX) > 30)
            {
                FacadeOpenings.Window(f, cx - 12, wallTop + 28, 24, 14, frameR, sill: false);
                FacadeOpenings.Window(f, cx - 11, f.H - 32, 22, 18, frameR, sill: false, bars: f.Chance(0.3f));
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, stoneR);
        int bottom = FacadeOpenings.Stoop(f, doorX, 34, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 34, 40, Ramp.Of(new Color(0.4f, 0.44f, 0.5f)), frameR, DoorStyle.Glass);
        f.DoorX = doorX;
        f.DoorW = 34;
        int signX = doorX + (doorX < f.W / 2 ? 36 : -36);
        c.Rect(signX - 15, bottom - 38, 30, 11, f.Ink);
        c.Rect(signX - 14, bottom - 37, 28, 9, new Color(0.34f, 0.12f, 0.12f));
        PixelFont.DrawFit(c, "ON AIR", signX - 12, bottom - 35, 24, 5, new Color(0.62f, 0.3f, 0.28f), 1, null);
        f.Use(signX - 16, bottom - 40, 32, 13);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 26, wallW, f.H - wallTop - 26), wallR);
    }

    private static void CoolingTower(FacadeContext f, int cx, int baseY, int topY, Ramp concrete)
    {
        FacadeCanvas c = f.C;
        int height = baseY - topY;
        for (int y = topY; y <= baseY; y++)
        {
            float t = 1f - ((y - topY) / (float)height);
            float waist = 0.62f;
            float hw = t < waist ? 24f + (14f * MathF.Pow((waist - t) / waist, 2f)) : 24f + (5f * MathF.Pow((t - waist) / (1f - waist), 2f));
            int half = (int)MathF.Round(hw);
            for (int px = cx - half; px < cx + half; px++)
            {
                float side = (px - (cx - half)) / (float)(half * 2);
                Color tone = side < 0.22f ? concrete.Light : side > 0.66f ? concrete.Shade : concrete.Base;
                if ((FacadeCanvas.Hash(px / 3, y / 9, f.Seed) % 7) == 0)
                {
                    tone = tone.Shadowed(0.12f);
                }

                if (y == topY || y == topY + 1)
                {
                    tone = concrete.Dark.Mixed(concrete.Shade, 0.5f);
                }

                c.Set(px, y, tone);
            }
        }

        c.Rect(cx - 27, topY + 8, 54, 1, concrete.Shade);
    }

    private static void Gantry(FacadeContext f, int x, int roofY)
    {
        FacadeCanvas c = f.C;
        Color steel = new(0.44f, 0.48f, 0.54f);
        int top = roofY - 26;
        foreach (int px in new[] { x, x + 28 })
        {
            c.Rect(px, top, 2, 27, steel);
            c.Rect(px, top, 1, 27, steel.Lightened(0.12f));
        }

        c.Rect(x - 3, top, 34, 2, steel.Lightened(0.05f));
        for (int i = 0; i < 2; i++)
        {
            LandmarkParts.Insulators(f, x + 7 + (i * 14), top + 2, 3);
            LandmarkParts.Wire(f, x + 7 + (i * 14), top + 12, x + 7 + (i * 14) + 5, roofY - 4, 3);
        }
    }
}
