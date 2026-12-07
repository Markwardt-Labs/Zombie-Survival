namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Waterfront Basin landmarks: the pump station and the grid hub.</summary>
internal static class LandmarksWaterfront
{
    /// <summary>A green tiled pump house with arched windows, pipes and valves along its wall, a gauge, and a water tower on its roof.</summary>
    public static void PumpStation(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 88;
        Ramp tileR = Ramp.Of(f.Pick(new Color(0.34f, 0.56f, 0.46f), new Color(0.3f, 0.52f, 0.5f), new Color(0.4f, 0.58f, 0.44f)));
        Ramp trimR = Ramp.Of(new Color(0.84f, 0.84f, 0.78f));
        Ramp frameR = Ramp.Of(new Color(0.28f, 0.36f, 0.4f));
        Ramp stoneR = Ramp.Of(new Color(0.44f, 0.46f, 0.5f));
        Color pipe = new(0.42f, 0.5f, 0.56f);
        bool towerLeft = f.Chance(0.5f);
        WaterTower(f, towerLeft ? x0 + 56 : x1 - 56, wallTop + 2);

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Tile, tileR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 7);
        FacadeWalls.Band(c, x0, wallTop + 36, wallW, 3, trimR);
        int boardW = Math.Min(wallW - 40, PixelFont.Measure(f.Name) + 14);
        int doorX = towerLeft ? mid + 30 : mid - 30;
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 10, boardW, 12, Ramp.Of(new Color(0.16f, 0.24f, 0.3f)), new Color(0.84f, 0.92f, 0.9f), f.Name, true, 1);
        f.SignY = wallTop + 10;
        int count = Math.Max(3, wallW / 66);
        foreach (int cx in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, count))
        {
            if (Math.Abs(cx - doorX) > 28)
            {
                FacadeOpenings.Window(f, cx - 9, wallTop + 26, 18, 30, frameR, arch: true, sill: false);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, stoneR);
        int pipeY = f.H - 18;
        int pipeFrom = towerLeft ? x0 + 6 : doorX + 30;
        int pipeTo = towerLeft ? doorX - 30 : x1 - 6;
        if (pipeTo - pipeFrom > 40)
        {
            LandmarkParts.PipeH(f, pipeFrom, pipeY, pipeTo - pipeFrom, 5, pipe);
            LandmarkParts.PipeV(f, pipeFrom + ((pipeTo - pipeFrom) / 3), wallTop + 60, f.H - 18 - wallTop - 60, 4, pipe.Shadowed(0.1f));
            LandmarkParts.Valve(f, pipeFrom + ((pipeTo - pipeFrom) * 2 / 3), pipeY - 6);
            Gauge(f, pipeFrom + ((pipeTo - pipeFrom) / 3) + 2, wallTop + 66);
        }

        int bottom = FacadeOpenings.Stoop(f, doorX, 32, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 32, 42, Ramp.Of(new Color(0.26f, 0.4f, 0.4f)), trimR, DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 32;
        c.Rect(x0, f.H - 3, wallW, 2, new Color(0.3f, 0.5f, 0.6f));
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 30, wallW, f.H - wallTop - 30), tileR);
    }

    /// <summary>A low concrete switch house whose roof is a fenced yard of transformers and two steel pylons strung with wires, with high voltage signs on the wall.</summary>
    public static void GridHub(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 68;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.62f, 0.62f, 0.6f), new Color(0.58f, 0.6f, 0.62f), new Color(0.64f, 0.6f, 0.56f)));
        Ramp trimR = Ramp.Of(new Color(0.74f, 0.74f, 0.72f));
        Ramp steelR = Ramp.Of(new Color(0.34f, 0.38f, 0.42f));
        Ramp stoneR = Ramp.Of(new Color(0.44f, 0.44f, 0.46f));
        int pylonA = x0 + 34;
        int pylonB = x1 - 34;
        LandmarkParts.Pylon(f, pylonA, wallTop - 20, 92);
        LandmarkParts.Pylon(f, pylonB, wallTop - 20, 92);
        int armY = wallTop - 20 - (92 * 2 / 3) + 6;
        LandmarkParts.Wire(f, pylonA - 13, armY, pylonB + 13, armY, 8);
        LandmarkParts.Wire(f, pylonA + 13, armY, pylonB - 13, armY, 6);
        LandmarkParts.Wire(f, pylonA - 9, wallTop - 20 - 89 + 12, pylonB + 9, wallTop - 20 - 89 + 12, 5);

        int units = Math.Max(2, (wallW - 130) / 56);
        foreach (int ux in FacadeLayout.SlotCenters(pylonA + 30, pylonB - 30, units))
        {
            Transformer(f, ux - 18, wallTop - 2);
        }

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Concrete, wallR);
        FacadeWalls.Band(c, x0, wallTop, wallW, 4, trimR);
        Fence(f, x0 + 6, x1 - 6, wallTop - 24, 24);
        LandmarkParts.BarbedWire(f, x0 + 12, x1 - 12, wallTop - 22);
        FacadeWalls.Band(c, x0, wallTop, wallW, 4, trimR);
        int doorX = f.Chance(0.5f) ? mid - 50 : mid + 50;
        int boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 8, boardW, 12, Ramp.Of(new Color(0.2f, 0.22f, 0.26f)), new Color(0.94f, 0.84f, 0.3f), f.Name, true, 1);
        f.SignY = wallTop + 8;
        int count = Math.Max(3, wallW / 60);
        foreach (int cx in FacadeLayout.SlotCenters(x0 + 12, x1 - 12, count))
        {
            if (Math.Abs(cx - doorX) > 30 && Math.Abs(cx - mid) > 18)
            {
                FacadeOpenings.Window(f, cx - 8, wallTop + 26, 16, 12, steelR, sill: false, bars: true);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 4, stoneR);
        int bottom = FacadeOpenings.Stoop(f, doorX, 30, 1, stoneR);
        LandmarkParts.Hazard(f, doorX - 19, bottom - 42, 38, 3);
        FacadeOpenings.Door(f, doorX, bottom, 30, 38, steelR, Ramp.Of(new Color(0.84f, 0.7f, 0.2f)), DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 30;
        int signX = doorX < mid ? mid + 20 : mid - 20;
        DangerSign(f, signX, wallTop + 40);
        int conduit = doorX < mid ? x1 - 22 : x0 + 14;
        LandmarkParts.PipeV(f, conduit, wallTop + 14, f.H - wallTop - 22, 4, new Color(0.46f, 0.48f, 0.52f));
        c.Rect(conduit - 3, wallTop + 30, 10, 8, f.Ink);
        c.Rect(conduit - 2, wallTop + 31, 8, 6, new Color(0.54f, 0.56f, 0.6f));
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 24, wallW, f.H - wallTop - 24), wallR);
    }

    private static void WaterTower(FacadeContext f, int cx, int roofY)
    {
        FacadeCanvas c = f.C;
        Color steel = new(0.4f, 0.44f, 0.5f);
        int legH = 30;
        int tankTop = roofY - legH - 38;
        Ramp tankR = Ramp.Of(f.Pick(new Color(0.46f, 0.58f, 0.54f), new Color(0.5f, 0.54f, 0.58f)));
        foreach (int side in new[] { -22, -8, 8, 22 })
        {
            c.Line(cx + (side * 3 / 4), roofY - legH, cx + side, roofY, steel);
        }

        c.Line(cx - 22, roofY, cx + 8, roofY - legH, steel.Shadowed(0.15f));
        c.Line(cx + 22, roofY, cx - 8, roofY - legH, steel.Shadowed(0.15f));
        c.Rect(cx - 24, roofY - 1, 49, 2, steel.Shadowed(0.1f));
        c.Rect(cx - 28, tankTop, 56, 38, tankR.Base);
        for (int px = 0; px < 56; px++)
        {
            Color tone = px < 10 ? tankR.Light : px > 38 ? tankR.Shade : tankR.Base;
            c.Rect(cx - 28 + px, tankTop, 1, 38, tone);
        }

        for (int y = tankTop + 7; y < tankTop + 38; y += 10)
        {
            c.Rect(cx - 28, y, 56, 2, tankR.Dark);
            c.Rect(cx - 28, y, 56, 1, tankR.Shade);
        }

        for (int px = cx - 26; px < cx + 26; px += 6)
        {
            c.Set(px, tankTop + 3, tankR.Dark);
            c.Set(px, tankTop + 33, tankR.Dark);
        }

        c.Polygon([new(cx - 30, tankTop), new(cx, tankTop - 14), new(cx + 30, tankTop)], tankR.Shade);
        c.Polygon([new(cx - 26, tankTop), new(cx - 2, tankTop - 12), new(cx + 2, tankTop - 12), new(cx + 4, tankTop)], tankR.Base);
        c.Rect(cx - 1, tankTop - 18, 2, 5, steel);
        PixelFont.Draw(c, "H2O", cx - 6, tankTop + 14, tankR.Dark, 1, null);
        c.Line(cx + 28, tankTop + 6, cx + 30, roofY - 2, steel);
        for (int y = tankTop + 8; y < roofY - 2; y += 4)
        {
            c.Rect(cx + 28, y, 3, 1, steel);
        }
    }

    private static void Gauge(FacadeContext f, int x, int y)
    {
        FacadeCanvas c = f.C;
        c.Ellipse(x - 1, y - 1, 11, 11, f.Ink);
        c.Ellipse(x, y, 9, 9, new Color(0.88f, 0.88f, 0.84f));
        c.Line(x + 4, y + 4, x + 7, y + 1, new Color(0.7f, 0.18f, 0.16f));
        c.Rect(x + 3, y + 8, 3, 3, f.Ink);
        f.Use(x - 1, y - 1, 11, 14);
    }

    private static void Transformer(FacadeContext f, int x, int baseY)
    {
        FacadeCanvas c = f.C;
        Ramp r = Ramp.Of(new Color(0.5f, 0.54f, 0.5f));
        c.Rect(x - 1, baseY - 25, 38, 26, f.Ink);
        c.Rect(x, baseY - 24, 36, 24, r.Base);
        c.Rect(x, baseY - 24, 36, 2, r.High);
        for (int px = x + 2; px < x + 34; px += 3)
        {
            c.Rect(px, baseY - 21, 1, 18, px % 6 == 2 ? r.Shade : r.Light);
        }

        c.Rect(x + 28, baseY - 24, 8, 24, r.Shade);
        foreach (int bx in new[] { x + 6, x + 16, x + 26 })
        {
            c.Polygon([new(bx - 3, baseY - 24), new(bx, baseY - 33), new(bx + 3, baseY - 24)], new Color(0.74f, 0.58f, 0.4f));
            c.Rect(bx - 1, baseY - 36, 2, 4, new Color(0.3f, 0.3f, 0.34f));
        }
    }

    private static void Fence(FacadeContext f, int x0, int x1, int top, int height)
    {
        FacadeCanvas c = f.C;
        Color wire = new(0.64f, 0.66f, 0.7f);
        for (int px = x0; px <= x1; px++)
        {
            for (int py = top; py < top + height; py++)
            {
                if ((px + py) % 5 == 0 || (px - py + 400) % 5 == 0)
                {
                    c.Set(px, py, wire.Shadowed(((px / 5) % 2) * 0.2f));
                }
            }
        }

        for (int px = x0; px <= x1; px += 40)
        {
            c.Rect(px, top, 2, height, new Color(0.3f, 0.32f, 0.36f));
        }

        c.Rect(x0, top, x1 - x0 + 1, 1, wire.Shadowed(0.3f));
    }

    private static void DangerSign(FacadeContext f, int cx, int cy)
    {
        FacadeCanvas c = f.C;
        c.Polygon([new(cx, cy - 11), new(cx - 12, cy + 9), new(cx + 12, cy + 9)], f.Ink);
        c.Polygon([new(cx, cy - 8), new(cx - 9, cy + 7), new(cx + 9, cy + 7)], new Color(0.92f, 0.76f, 0.18f));
        c.Line(cx + 1, cy - 4, cx - 2, cy + 1, new Color(0.14f, 0.13f, 0.16f));
        c.Line(cx - 2, cy + 1, cx + 2, cy + 1, new Color(0.14f, 0.13f, 0.16f));
        c.Line(cx + 2, cy + 1, cx - 1, cy + 6, new Color(0.14f, 0.13f, 0.16f));
        f.Use(cx - 13, cy - 12, 26, 22);
    }
}
