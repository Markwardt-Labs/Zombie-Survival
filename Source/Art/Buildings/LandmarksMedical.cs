namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Medical District landmark: the hospital.</summary>
internal static class LandmarksMedical
{
    /// <summary>A large pale block of four storeys with a central wing carrying a red cross, an ambulance bay with a parked ambulance and a collapsed upper corner that spills rubble.</summary>
    public static void Hospital(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 158;
        bool bayLeft = f.Chance(0.5f);
        Color accent = new(0.78f, 0.2f, 0.2f);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.8f, 0.82f, 0.8f), new Color(0.78f, 0.8f, 0.84f), new Color(0.82f, 0.8f, 0.74f)));
        Ramp wingR = Ramp.Of(wallR.Base.Highlighted(0.05f));
        Ramp trimR = Ramp.Of(new Color(0.88f, 0.88f, 0.84f));
        Ramp frameR = Ramp.Of(new Color(0.5f, 0.56f, 0.6f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Ramp accentR = Ramp.Of(accent);

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Stucco, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Plain, trimR, 6);
        int wing = 88;
        int wingTop = wallTop - 32;
        FacadeWalls.Fill(f, mid - (wing / 2), wingTop, wing, f.H - wingTop, WallMaterial.Tile, wingR);
        FacadeWalls.Band(c, mid - (wing / 2) - 2, wingTop - 3, wing + 4, 5, trimR);
        c.Rect(mid - (wing / 2), wingTop + 3, 2, f.H - wingTop - 3, wingR.Shade);
        c.Rect(mid + (wing / 2) - 2, wingTop + 3, 2, f.H - wingTop - 3, wingR.Shade);
        FacadeDecor.MedicalCross(f, mid, wingTop + 16, 24, accent);
        int boardW = Math.Min(wing + 40, PixelFont.Measure(f.Name) + 12);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 1, boardW, 11, accentR.Mixed(new Color(0.2f, 0.2f, 0.2f), 0.25f), new Color(0.94f, 0.94f, 0.9f), f.Name, false, 1);
        f.SignY = wallTop + 1;

        int bayW = 92;
        int bayX = bayLeft ? x0 + 8 : x1 - 8 - bayW;
        int heapW = 78 + (f.Ruin * 6);
        int heapX = bayLeft ? x1 - heapW : x0 + 1;
        int carveW = 76 + (f.Ruin * 8);
        int carveDepth = 72 + (f.Ruin * 6);
        int carveX = bayLeft ? x1 - carveW + 1 : x0;

        int rows = 3;
        int pitch = 28;
        for (int row = 0; row < rows; row++)
        {
            int wy = wallTop + 16 + (row * 29);
            int count = Math.Max(4, (wallW - 20) / pitch);
            int[] centers = FacadeLayout.SlotCenters(x0 + 12, x1 - 12, count);
            foreach (int cx in centers)
            {
                if (Math.Abs(cx - mid) < (wing / 2) + 4)
                {
                    continue;
                }

                if (IsCarved(cx - 10, wy, carveX, carveW, carveDepth, wallTop, bayLeft, f.Seed) || IsCarved(cx + 10, wy, carveX, carveW, carveDepth, wallTop, bayLeft, f.Seed))
                {
                    continue;
                }

                FacadeOpenings.Window(f, cx - 9, wy, 18, 18, frameR, sill: true);
            }

            FacadeWalls.Band(c, x0, wy + 22, wallW, 2, trimR);
        }

        foreach (int side in new[] { -1, 1 })
        {
            int wx = mid + (side * 20);
            for (int row = 0; row < rows; row++)
            {
                FacadeOpenings.Window(f, wx - 9, wallTop + 16 + (row * 29), 18, 18, frameR, sill: true);
            }
        }

        FacadeWalls.Band(c, x0, f.H - 54, wallW, 3, trimR);
        int[] ground = FacadeLayout.SlotCenters(x0 + 10, x1 - 10, Math.Max(4, wallW / 52));
        foreach (int cx in ground)
        {
            bool inBay = cx > bayX - 14 && cx < bayX + bayW + 14;
            bool inWing = Math.Abs(cx - mid) < (wing / 2) + 8;
            bool inHeap = cx > heapX - 12 && cx < heapX + heapW + 12;
            if (!inBay && !inWing && !inHeap)
            {
                FacadeOpenings.Window(f, cx - 12, f.H - 44, 24, 22, frameR, sill: true, bars: f.Chance(0.2f));
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        AmbulanceBay(f, bayX, bayW, accentR);
        int canopyY = f.H - 64;
        c.Rect(mid - 38, canopyY, 76, 5, f.Ink);
        c.Rect(mid - 37, canopyY + 1, 74, 3, trimR.Base);
        c.Rect(mid - 37, canopyY + 1, 74, 1, trimR.High);
        c.Rect(mid - 37, canopyY + 4, 74, 1, accentR.Base);
        foreach (int px in new[] { mid - 36, mid + 33 })
        {
            c.Rect(px - 1, canopyY + 5, 5, f.H - canopyY - 11, f.Ink);
            c.Rect(px, canopyY + 5, 3, f.H - canopyY - 11, trimR.Base);
            c.Rect(px, canopyY + 5, 1, f.H - canopyY - 11, trimR.High);
        }

        int bottom = FacadeOpenings.Stoop(f, mid, 44, 1, stoneR);
        FacadeOpenings.Door(f, mid, bottom, 44, 44, Ramp.Of(new Color(0.5f, 0.56f, 0.62f)), frameR, DoorStyle.Glass);
        f.DoorX = mid;
        f.DoorW = 44;

        if (bayLeft)
        {
            FacadeRoofs.AcUnit(f, x0 + 14, wallTop + 2, 18);
        }
        else
        {
            FacadeRoofs.AcUnit(f, x1 - 34, wallTop + 2, 18);
        }

        FacadeRoofs.Antenna(f, bayLeft ? x0 + 52 : x1 - 54, wallTop + 2, 14);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 20, wallW, f.H - wallTop - 20), wallR);
        Collapse(f, carveX, carveW, carveDepth, wallTop, bayLeft);
        Rubble(f, heapX, heapW, f.Ruin);
    }

    private static int CarveDepthAt(int x, int carveX, int carveW, int depth, bool rightEdge, int seed)
    {
        int d = rightEdge ? carveX + carveW - 1 - x : x - carveX;
        if (d < 0 || d >= carveW)
        {
            return 0;
        }

        // The outermost columns share one depth, so the wall edge stays a straight line.
        d = Math.Max(d, 6);
        float t = 1f - (d / (float)carveW);
        return (int)(depth * MathF.Pow(t, 0.85f)) + (FacadeCanvas.Hash(d / 2, 3, seed) % 9);
    }

    private static bool IsCarved(int x, int y, int carveX, int carveW, int depth, int wallTop, bool rightEdge, int seed)
        => y < wallTop + CarveDepthAt(x, carveX, carveW, depth, rightEdge, seed) + 6;

    private static void Collapse(FacadeContext f, int carveX, int carveW, int depth, int wallTop, bool rightEdge)
    {
        FacadeCanvas c = f.C;
        Color slab = new(0.62f, 0.62f, 0.6f);
        for (int x = carveX - 1; x <= carveX + carveW; x++)
        {
            int cut = CarveDepthAt(Math.Clamp(x, carveX, carveX + carveW - 1), carveX, carveW, depth, rightEdge, f.Seed);
            for (int y = wallTop - 40; y < wallTop + cut; y++)
            {
                c.Clear(x, y);
            }
        }

        for (int level = 0; level < 3; level++)
        {
            int y = wallTop + 36 + (level * 29);
            int reach = 6 + (FacadeCanvas.Hash(level, 5, f.Seed) % 12);
            for (int step = 0; step < carveW; step++)
            {
                int x = rightEdge ? carveX + step : carveX + carveW - 1 - step;
                if (CarveDepthAt(x, carveX, carveW, depth, rightEdge, f.Seed) > y - wallTop + 2)
                {
                    int solidX = rightEdge ? x - 1 : x + 1;
                    if (!c.Solid(solidX, y))
                    {
                        continue;
                    }

                    for (int i = 0; i < reach; i++)
                    {
                        int sx = rightEdge ? x + i : x - i;
                        if (sx < 8 || sx > f.W - 9)
                        {
                            break;
                        }

                        c.Rect(sx, y, 1, 3, slab);
                        c.Set(sx, y, slab.Highlighted(0.2f));
                    }

                    int endX = rightEdge ? x + reach : x - reach;
                    for (int r = 0; r < 3; r++)
                    {
                        c.Rect(endX + (rightEdge ? -r * 2 : r * 2), y + 3, 1, 4 + (r * 2), new Color(0.3f, 0.26f, 0.24f));
                    }

                    break;
                }
            }
        }
    }

    private static void Rubble(FacadeContext f, int x, int width, int ruin)
    {
        FacadeCanvas c = f.C;
        int peak = 12 + (ruin * 3);
        Color[] tones = [new Color(0.58f, 0.56f, 0.54f), new Color(0.46f, 0.44f, 0.44f), new Color(0.68f, 0.66f, 0.62f), new Color(0.42f, 0.34f, 0.3f)];
        for (int px = 0; px < width; px++)
        {
            float t = px / (float)(width - 1);
            int h = (int)(peak * MathF.Sin(t * MathF.PI)) + (FacadeCanvas.Hash(px, 8, f.Seed) % 3);
            for (int py = 0; py < h; py++)
            {
                Color tone = tones[FacadeCanvas.Hash(px / 3, py / 3, f.Seed) % tones.Length];
                c.Set(x + px, f.H - 1 - py, py == h - 1 ? tone.Highlighted(0.2f) : tone);
            }

            if (px % 9 == 3)
            {
                c.Set(x + px, f.H - 1 - h, f.Ink);
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int rx = x + 6 + (i * (width - 14) / 4);
            c.Line(rx, f.H - 1 - peak + 2, rx + 3 - (i % 3), f.H - 1 - peak - 5, new Color(0.3f, 0.26f, 0.24f));
        }
    }

    private static void AmbulanceBay(FacadeContext f, int x, int width, Ramp accentR)
    {
        FacadeCanvas c = f.C;
        int top = f.H - 56;
        c.Rect(x - 6, top - 7, width + 12, 7, f.Ink);
        c.Rect(x - 5, top - 6, width + 10, 5, accentR.Base);
        c.Rect(x - 5, top - 6, width + 10, 1, accentR.High);
        PixelFont.DrawFit(c, "EMERGENCY", x - 2, top - 6, width + 4, 5, new Color(0.96f, 0.96f, 0.92f), 1, null);
        c.Rect(x - 1, top - 1, width + 2, 52, f.Ink);
        c.Rect(x, top, width, 50, new Color(0.08f, 0.09f, 0.12f));
        c.Rect(x, top, width, 3, new Color(0.14f, 0.15f, 0.2f));
        c.Rect(x, f.H - 12, width, 11, new Color(0.22f, 0.22f, 0.26f));
        int ax = x + 14;
        int ay = f.H - 8;
        Color white = new(0.9f, 0.9f, 0.88f);
        c.Rect(ax - 1, ay - 29, 66, 30, f.Ink);
        c.Rect(ax, ay - 28, 46, 28, white);
        c.Rect(ax, ay - 28, 46, 2, white.Highlighted(0.3f));
        c.Rect(ax + 46, ay - 20, 18, 20, white.Shadowed(0.06f));
        c.Rect(ax + 52, ay - 19, 11, 8, new Color(0.16f, 0.2f, 0.28f));
        c.Rect(ax, ay - 12, 64, 3, accentR.Base);
        c.Rect(ax + 14, ay - 24, 11, 3, accentR.Base);
        c.Rect(ax + 18, ay - 28, 3, 11, accentR.Base);
        c.Rect(ax + 8, ay - 31, 11, 3, f.Ink);
        c.Rect(ax + 9, ay - 30, 4, 2, new Color(0.36f, 0.2f, 0.2f));
        c.Rect(ax + 14, ay - 30, 4, 2, new Color(0.2f, 0.24f, 0.4f));
        foreach (int wx in new[] { ax + 9, ax + 50 })
        {
            c.Ellipse(wx - 1, ay - 7, 11, 11, f.Ink);
            c.Ellipse(wx, ay - 6, 9, 9, new Color(0.14f, 0.14f, 0.16f));
            c.Ellipse(wx + 2, ay - 4, 5, 5, new Color(0.6f, 0.6f, 0.62f));
        }

        f.Use(x - 6, top - 7, width + 12, 58);
    }
}
