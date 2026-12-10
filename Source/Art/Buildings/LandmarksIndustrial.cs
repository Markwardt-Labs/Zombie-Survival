namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Industrial Zone landmarks: the foundry and the construction yard.</summary>
internal static class LandmarksIndustrial
{
    /// <summary>A brick foundry under a sawtooth roof, with tall chimneys and smoke, dull glass roof lights and glowing furnace vents.</summary>
    public static void Foundry(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 96;
        int teeth = Math.Max(4, wallW / 64);
        int toothW = wallW / teeth;
        int toothRise = 26;
        Ramp brickR = Ramp.Of(FacadeColors.Brick(f).Mixed(new Color(0.34f, 0.3f, 0.3f), 0.35f));
        Ramp roofR = Ramp.Of(new Color(0.4f, 0.42f, 0.46f));
        Ramp trimR = Ramp.Of(new Color(0.5f, 0.5f, 0.52f));
        Ramp steelR = Ramp.Of(new Color(0.34f, 0.36f, 0.4f));
        Ramp stoneR = Ramp.Of(new Color(0.4f, 0.4f, 0.44f));
        int[] stacks = [x0 + 30, x1 - 54];
        foreach (int sx in stacks)
        {
            LandmarkParts.Stack(f, sx, wallTop - toothRise + 8, 40, 18, 12, brickR, false);
            LandmarkParts.Smoke(f, sx, wallTop - toothRise - 36, 26, f.Chance(0.5f) ? 7 : -7);
        }

        for (int i = 0; i < teeth; i++)
        {
            int tx0 = x0 + (i * toothW);
            int tx1 = i == teeth - 1 ? x1 : tx0 + toothW;
            for (int px = tx0; px <= tx1; px++)
            {
                float t = (px - tx0) / (float)Math.Max(1, tx1 - tx0);
                int top = wallTop - toothRise + (int)MathF.Round(toothRise * t * 0.35f);
                int height = wallTop - top + 4;
                bool glass = t < 0.12f;
                for (int py = 0; py < height; py++)
                {
                    Color tone = glass ? new Color(0.14f, 0.18f, 0.22f).Lightened(py % 5 == 0 ? 0.06f : 0f) : roofR.Base;
                    if (!glass && py % 4 == 0)
                    {
                        tone = roofR.Light;
                    }

                    if (!glass && t > 0.8f)
                    {
                        tone = roofR.Shade;
                    }

                    c.Set(px, top + py, tone);
                }
            }

            c.Rect(tx0, wallTop - toothRise, 3, toothRise + 4, trimR.Base);
            c.Rect(tx0, wallTop - toothRise, 1, toothRise + 4, trimR.High);
        }

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Brick, brickR);
        FacadeWalls.Band(c, x0, wallTop, wallW, 4, trimR);
        int boardW = Math.Min(wallW - 40, PixelFont.Measure(f.Name, 2) + 16);
        int mid = f.W / 2;
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 8, boardW, 16, Ramp.Of(new Color(0.18f, 0.18f, 0.2f)), new Color(0.92f, 0.62f, 0.24f), f.Name, true, 2);
        f.SignY = wallTop + 8;
        int panes = Math.Max(3, wallW / 56);
        int[] sc = FacadeLayout.SlotCenters(x0 + 12, x1 - 12, panes);
        foreach (int cx in sc)
        {
            FacadeOpenings.Window(f, cx - 12, wallTop + 30, 24, 16, steelR, sill: false, bars: f.Chance(0.4f));
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, stoneR);
        bool furnaceLeft = f.Chance(0.5f);
        int furnaceX = furnaceLeft ? x0 + 14 : x1 - 14 - 56;
        Furnace(f, furnaceX, 56, 40);
        int doorX = furnaceLeft ? x1 - 40 : x0 + 40;
        int bottom = FacadeOpenings.Stoop(f, doorX, 30, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 30, 44, steelR, trimR, DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 30;
        int ventN = Math.Max(2, wallW / 90);
        foreach (int vx in FacadeLayout.SlotCenters(x0 + 20, x1 - 20, ventN))
        {
            if (Math.Abs(vx - (furnaceX + 28)) > 50 && Math.Abs(vx - doorX) > 30)
            {
                Vent(f, vx - 8, wallTop + 56);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 48, wallW, f.H - wallTop - 48), brickR);
    }

    /// <summary>A yard front of stacked shipping containers with a cabin office on top, a pile of steel beams and a tall tower crane behind.</summary>
    public static void ConstructionYard(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int lowerH = 38;
        int lowerTop = f.H - lowerH;
        int upperTop = lowerTop - 34;
        bool craneLeft = f.Chance(0.5f);
        int craneX = craneLeft ? x0 + 44 : x1 - 44;
        Ramp stoneR = Ramp.Of(new Color(0.42f, 0.42f, 0.44f));
        Ramp frameR = Ramp.Of(new Color(0.3f, 0.32f, 0.36f));
        Color[] paints =
        [
            new(0.7f, 0.3f, 0.22f), new(0.24f, 0.4f, 0.54f), new(0.76f, 0.6f, 0.2f), new(0.3f, 0.5f, 0.38f), new(0.56f, 0.56f, 0.6f), new(0.5f, 0.28f, 0.34f),
        ];

        Crane(f, craneX, lowerTop + 2, craneLeft);
        Container(f, craneLeft ? x0 + 4 : x1 - 84, upperTop, 80, 34, paints[(FacadeCanvas.Hash(7, 33, f.Seed)) % paints.Length], 0);

        int boxes = Math.Max(3, wallW / 100);
        int boxW = wallW / boxes;
        for (int i = 0; i < boxes; i++)
        {
            int bx0 = x0 + (i * boxW);
            int bw = i == boxes - 1 ? x1 - bx0 + 1 : boxW;
            Container(f, bx0, lowerTop, bw, lowerH, paints[(FacadeCanvas.Hash(i, 31, f.Seed)) % paints.Length], 0);
        }

        int cabinX = craneLeft ? x1 - 130 : x0 + 12;
        int cabinW = 118;
        Container(f, cabinX, upperTop, cabinW, 34, new Color(0.84f, 0.84f, 0.8f), 1);
        foreach (int wx in new[] { cabinX + 14, cabinX + 48, cabinX + 82 })
        {
            FacadeOpenings.Window(f, wx, upperTop + 8, 22, 16, frameR, sill: false, bars: f.Chance(0.25f));
        }

        int boardW = Math.Min(cabinW - 6, PixelFont.Measure(f.Name) + 10);
        FacadeDecor.SignBoard(f, cabinX + 3, upperTop - 14, boardW, 11, Ramp.Of(new Color(0.9f, 0.7f, 0.2f)), new Color(0.16f, 0.14f, 0.16f), f.Name, false, 1);
        f.SignY = upperTop - 14;
        int beamsX = craneLeft ? x0 + 94 : x1 - 94 - 70;
        Beams(f, beamsX, upperTop + 34, 70, 3);
        int doorX = craneLeft ? x1 - 60 : x0 + 60;
        doorX = Math.Clamp(doorX, x0 + 40, x1 - 40);
        int plinthY = f.H - 4;
        c.Rect(x0, plinthY, wallW, 4, stoneR.Shade);
        c.Rect(x0, plinthY, wallW, 1, stoneR.High);
        int bottom = FacadeOpenings.Stoop(f, doorX, 30, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 30, 28, Ramp.Of(new Color(0.34f, 0.38f, 0.42f)), frameR, DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 30;
        LandmarkParts.Hazard(f, doorX - 18, bottom - 33, 36, 3);
        foreach (int wx in new[] { x0 + 30, x1 - 80 })
        {
            if (Math.Abs(wx - doorX) > 60)
            {
                FacadeOpenings.Window(f, wx, f.H - 30, 22, 14, frameR, sill: false, bars: true);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, lowerTop, wallW, lowerH), Ramp.Of(new Color(0.5f, 0.5f, 0.5f)));
    }

    private static void Furnace(FacadeContext f, int x, int width, int height)
    {
        FacadeCanvas c = f.C;
        int y = f.H - height - 4;
        c.Rect(x - 2, y - 2, width + 4, height + 2, f.Ink);
        c.Rect(x - 1, y - 1, width + 2, height + 1, new Color(0.36f, 0.36f, 0.4f));
        c.Rect(x, y, width, height, new Color(0.1f, 0.06f, 0.06f));
        int glowH = height - 12;
        for (int py = 0; py < glowH; py++)
        {
            float t = py / (float)glowH;
            Color tone = LandmarkParts.Ember.Mixed(new Color(1f, 0.82f, 0.4f), t).Shadowed(0.55f - (t * 0.45f));
            c.Rect(x + 4, y + 6 + py, width - 8, 1, tone);
        }

        c.Rect(x + 4, y + 6, width - 8, 1, new Color(0.3f, 0.2f, 0.18f));
        for (int px = x + 8; px < x + width - 6; px += 8)
        {
            c.Rect(px, y + 6, 2, glowH, new Color(0.12f, 0.08f, 0.08f));
        }

        c.Rect(x - 2, y - 7, width + 4, 5, f.Ink);
        c.Rect(x - 1, y - 6, width + 2, 3, new Color(0.46f, 0.46f, 0.5f));
        LandmarkParts.Hazard(f, x, f.H - 6, width, 2);
        f.Use(x - 2, y - 7, width + 4, height + 9);
    }

    private static void Vent(FacadeContext f, int x, int y)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, 18, 10, f.Ink);
        c.Rect(x, y, 16, 8, new Color(0.3f, 0.3f, 0.34f));
        for (int px = 0; px < 5; px++)
        {
            Color tone = px % 2 == 0 ? LandmarkParts.Ember : LandmarkParts.Ember.Shadowed(0.4f);
            c.Rect(x + 1 + (px * 3), y + 1, 2, 6, tone);
        }

        c.Rect(x + 1, y + 1, 14, 1, new Color(1f, 0.8f, 0.4f));
    }

    private static void Container(FacadeContext f, int x, int y, int w, int h, Color paint, int cabin)
    {
        FacadeCanvas c = f.C;
        Ramp r = Ramp.Of(paint);
        c.Rect(x, y, w, h, r.Base);
        for (int px = x + 2; px < x + w - 1; px += 4)
        {
            c.Rect(px, y + 2, 1, h - 4, r.Shade);
            c.Rect(px + 1, y + 2, 1, h - 4, r.Light);
        }

        c.Rect(x, y, w, 2, r.Dark);
        c.Rect(x, y + 2, w, 1, r.High);
        c.Rect(x, y + h - 2, w, 2, r.Dark);
        c.Rect(x, y, 2, h, r.Dark);
        c.Rect(x + w - 2, y, 2, h, r.Dark);
        c.Rect(x + 2, y + 2, 1, h - 4, r.High);
        if (cabin == 0)
        {
            int doorW = Math.Min(30, w / 3);
            c.Rect(x + w - 6 - doorW, y + 4, 1, h - 8, r.Dark);
            c.Rect(x + w - 6 - (doorW / 2), y + 4, 1, h - 8, r.Dark);
            c.Rect(x + w - 8, y + (h / 2) - 4, 1, 8, new Color(0.7f, 0.7f, 0.7f));
            c.Rect(x + 5, y + h - 10, Math.Min(18, w / 3), 7, new Color(0.92f, 0.92f, 0.88f));
            PixelFont.Draw(c, $"{FacadeCanvas.Hash(x, y, f.Seed) % 90 + 10}", x + 6, y + h - 9, r.Dark, 1, null);
        }
        else
        {
            c.Rect(x + 2, y + h - 5, w - 4, 3, r.Shade);
        }
    }

    private static void Beams(FacadeContext f, int x, int bottom, int width, int rows)
    {
        FacadeCanvas c = f.C;
        for (int row = 0; row < rows; row++)
        {
            int y = bottom - ((row + 1) * 6);
            int inset = row * 6;
            for (int px = x + inset; px < x + width - inset; px += 3)
            {
                bool lighter = (px / 3 + row) % 2 == 0;
                c.Rect(px, y, 3, 6, lighter ? new Color(0.62f, 0.38f, 0.28f) : new Color(0.5f, 0.3f, 0.24f));
            }

            c.Rect(x + inset, y, width - (2 * inset), 1, new Color(0.74f, 0.5f, 0.38f));
            c.Rect(x + inset - 1, y - 1, 1, 7, f.Ink);
            c.Rect(x + width - inset, y - 1, 1, 7, f.Ink);
        }

        c.Rect(x + 8, bottom - (rows * 6) - 2, width - 16, 1, f.Ink);
    }

    private static void Crane(FacadeContext f, int cx, int baseY, bool jibRight)
    {
        FacadeCanvas c = f.C;
        int topY = 12;
        Color yellow = new(0.9f, 0.72f, 0.18f);
        LandmarkParts.Lattice(f, cx, baseY, baseY - topY, 14, 12, false);
        for (int i = 0; i < baseY - topY; i++)
        {
            int y = baseY - i;
            if (i % 12 < 6)
            {
                c.Rect(cx - 7, y, 2, 1, yellow);
                c.Rect(cx + 5, y, 2, 1, yellow.Shadowed(0.2f));
            }
        }

        int jib = Math.Min(f.W - 40, 220);
        int dir = jibRight ? 1 : -1;
        int jy = topY + 4;
        c.Rect(Math.Min(cx, cx + (dir * jib)), jy, jib, 3, yellow);
        c.Rect(Math.Min(cx, cx + (dir * jib)), jy, jib, 1, yellow.Highlighted(0.3f));
        for (int px = 0; px < jib; px += 8)
        {
            int xx = cx + (dir * px);
            c.Line(xx, jy + 3, xx + (dir * 4), jy + 8, yellow.Shadowed(0.2f));
            c.Line(xx + (dir * 4), jy + 8, xx + (dir * 8), jy + 3, yellow.Shadowed(0.2f));
        }

        int counter = 32;
        int counterX = dir > 0 ? cx - counter : cx;
        c.Rect(counterX, jy, counter, 3, yellow);
        c.Rect(dir > 0 ? cx - counter : cx + counter - 12, jy + 3, 12, 10, new Color(0.46f, 0.48f, 0.5f));
        c.Rect(cx - 5, topY - 8, 10, 12, new Color(0.32f, 0.34f, 0.4f));
        c.Rect(cx - 3, topY - 6, 6, 4, FacadeColors.GlassDark);
        c.Line(cx, topY - 8, cx + (dir * (jib / 2)), jy, new Color(0.24f, 0.24f, 0.28f));
        c.Line(cx, topY - 8, cx - (dir * 24), jy, new Color(0.24f, 0.24f, 0.28f));
        int hookX = cx + (dir * (jib - 30));
        c.Line(hookX, jy + 3, hookX, baseY - 52, new Color(0.18f, 0.18f, 0.2f));
        c.Rect(hookX - 3, baseY - 52, 7, 4, new Color(0.7f, 0.5f, 0.2f));
        c.Rect(hookX - 1, baseY - 48, 3, 4, new Color(0.3f, 0.3f, 0.34f));
    }
}
