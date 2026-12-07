namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Military Reserve landmarks: the armory and the barracks.</summary>
internal static class LandmarksMilitary
{
    /// <summary>A camouflaged concrete bunker with slit windows, a steel door framed by sandbag walls, a flagpole and barbed wire along the roof.</summary>
    public static void Armory(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int wallTop = f.H - 100;
        int doorX = f.W / 2;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.5f, 0.52f, 0.46f), new Color(0.46f, 0.5f, 0.44f), new Color(0.54f, 0.52f, 0.46f)));
        Ramp trimR = Ramp.Of(wallR.Base.Highlighted(0.08f));
        Ramp steelR = Ramp.Of(new Color(0.36f, 0.4f, 0.38f));
        Ramp stoneR = Ramp.Of(new Color(0.42f, 0.42f, 0.44f));

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Concrete, wallR);
        for (int i = 0; i < wallW / 14; i++)
        {
            int bx = x0 + (FacadeCanvas.Hash(i, 21, f.Seed) % wallW);
            int by = wallTop + 8 + (FacadeCanvas.Hash(i, 22, f.Seed) % 60);
            int bw = 12 + (FacadeCanvas.Hash(i, 23, f.Seed) % 22);
            Color camo = i % 2 == 0 ? wallR.Shade.Mixed(new Color(0.3f, 0.36f, 0.26f), 0.4f) : wallR.Base.Mixed(new Color(0.58f, 0.52f, 0.36f), 0.35f);
            c.Ellipse(Math.Max(x0, bx), by, Math.Min(bw, x1 - Math.Max(x0, bx)), 6 + (bw / 5), camo);
        }

        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Battlement, trimR, 8);
        FacadeWalls.Band(c, x0, wallTop + 9, wallW, 2, steelR);
        int boardW = Math.Min(wallW - 30, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, doorX - (boardW / 2), wallTop + 14, boardW, 12, Ramp.Of(new Color(0.22f, 0.26f, 0.2f)), new Color(0.88f, 0.84f, 0.6f), f.Name, true, 1);
        f.SignY = wallTop + 14;
        int count = Math.Max(3, (wallW - 80) / 52);
        foreach (int cx in FacadeLayout.SlotCenters(x0 + 14, x1 - 14, count))
        {
            if (Math.Abs(cx - doorX) < 36)
            {
                continue;
            }

            FacadeOpenings.Window(f, cx - 8, wallTop + 32, 16, 14, steelR, sill: false, bars: true);
        }

        FacadeWalls.Plinth(f, x0, wallW, 5, stoneR);
        int bottom = FacadeOpenings.Stoop(f, doorX, 34, 1, stoneR);
        LandmarkParts.Hazard(f, doorX - 24, bottom - 49, 48, 3);
        FacadeOpenings.Door(f, doorX, bottom, 34, 46, steelR, Ramp.Of(new Color(0.3f, 0.32f, 0.3f)), DoorStyle.Steel);
        f.DoorX = doorX;
        f.DoorW = 34;
        foreach (int side in new[] { -1, 1 })
        {
            int bagW = Math.Min(70, (wallW / 2) - 42);
            int bagX = side < 0 ? doorX - 30 - bagW : doorX + 30;
            LandmarkParts.Sandbags(f, bagX, f.H - 2, bagW, 3);
        }

        int poleX = f.Chance(0.5f) ? x0 + 22 : x1 - 28;
        FacadeDecor.Flag(f, poleX, wallTop - 6, 40, new Color(0.34f, 0.42f, 0.28f), new Color(0.88f, 0.82f, 0.5f));
        LandmarkParts.BarbedWire(f, x0 + 6, x1 - 6, wallTop - 1);
        FacadeRoofs.Antenna(f, poleX < f.W / 2 ? x1 - 40 : x0 + 40, wallTop - 4, 22);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 30, wallW, f.H - wallTop - 30), wallR);
    }

    /// <summary>A long low row of timber huts, each a gable end with its own numbered door, olive siding and a laundry line between the roofs.</summary>
    public static void Barracks(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int huts = wallW < 340 ? 3 : 4;
        int hutW = wallW / huts;
        int wallTop = f.H - 56;
        int rise = 24;
        Ramp sidingR = Ramp.Of(f.Pick(new Color(0.46f, 0.5f, 0.38f), new Color(0.5f, 0.52f, 0.42f), new Color(0.44f, 0.48f, 0.4f)));
        Ramp roofR = Ramp.Of(new Color(0.34f, 0.36f, 0.36f));
        Ramp trimR = Ramp.Of(new Color(0.82f, 0.8f, 0.72f));
        Ramp stoneR = Ramp.Of(new Color(0.44f, 0.44f, 0.46f));
        Ramp frameR = Ramp.Of(new Color(0.3f, 0.32f, 0.3f));
        int mainHut = f.Int(0, huts);
        string[] letters = ["A", "B", "C", "D"];

        for (int i = 0; i < huts; i++)
        {
            int hx0 = x0 + (i * hutW);
            int hx1 = i == huts - 1 ? x1 : hx0 + hutW - 1;
            int cx = (hx0 + hx1) / 2;
            int half = (hx1 - hx0) / 2;
            Color tone = sidingR.Base.Mixed(new Color(0.5f, 0.5f, 0.4f), 0.06f * (i % 2));
            Ramp hutR = Ramp.Of(tone);
            for (int y = wallTop - rise; y < wallTop; y++)
            {
                int span = (int)MathF.Round(half * ((y - (wallTop - rise)) / (float)rise));
                int left = cx - span;
                int right = cx + span;
                for (int px = left; px <= right; px++)
                {
                    bool edge = px - left < 3 || right - px < 3;
                    Color pixel = edge ? roofR.Base : hutR.Base;
                    if (edge && (px + y) % 4 == 0)
                    {
                        pixel = roofR.Shade;
                    }

                    if (!edge && px % 4 == 0)
                    {
                        pixel = hutR.Shade;
                    }

                    c.Set(px, y, pixel);
                }
            }

            c.Rect(cx - 1, wallTop - rise - 1, 3, 2, roofR.Light);
            FacadeWalls.Fill(f, hx0, wallTop, hx1 - hx0 + 1, f.H - wallTop, WallMaterial.Siding, hutR);
            c.Rect(hx0, wallTop, hx1 - hx0 + 1, 3, roofR.Base);
            c.Rect(hx0, wallTop, hx1 - hx0 + 1, 1, roofR.Light);
            c.Rect(hx0, wallTop + 3, hx1 - hx0 + 1, 1, f.Ink.Mixed(hutR.Dark, 0.5f));
            if (i > 0)
            {
                c.Rect(hx0, wallTop - 2, 1, f.H - wallTop + 2, hutR.Dark);
            }

            c.Ellipse(cx - 3, wallTop - 12, 6, 6, f.Ink);
            c.Ellipse(cx - 2, wallTop - 11, 4, 4, FacadeColors.GlassDark);
            FacadeOpenings.Window(f, hx0 + 8, wallTop + 12, 16, 16, frameR, sill: true);
            if (hx1 - hx0 > 70 && i != mainHut)
            {
                FacadeOpenings.Window(f, hx1 - 24, wallTop + 12, 16, 16, frameR, sill: true);
            }

            if (i != mainHut)
            {
                int dx = hx1 - 22 - (hx1 - hx0 > 70 ? 28 : 0);
                dx = Math.Clamp(dx, hx0 + 32, hx1 - 14);
                FacadeOpenings.Door(f, dx, f.H - 4, 22, 34, Ramp.Of(new Color(0.46f, 0.36f, 0.26f)), trimR, DoorStyle.Plank);
                c.Rect(dx - 5, f.H - 42, 11, 6, f.Ink);
                c.Rect(dx - 4, f.H - 41, 9, 4, trimR.Base);
                PixelFont.Draw(c, letters[i], dx - 1, f.H - 40, new Color(0.2f, 0.22f, 0.2f), 1, null);
            }
        }

        int mainX0 = x0 + (mainHut * hutW);
        int doorX = mainX0 + (hutW / 2) + 12;
        doorX = Math.Clamp(doorX, mainX0 + 34, Math.Min(x1 - 20, mainX0 + hutW - 20));
        int boardW = Math.Min(hutW - 10, PixelFont.Measure(f.Name) + 10);
        FacadeDecor.SignBoard(f, mainX0 + (hutW / 2) - (boardW / 2), wallTop - 18, boardW, 11, Ramp.Of(new Color(0.2f, 0.24f, 0.2f)), new Color(0.88f, 0.84f, 0.6f), f.Name, false, 1);
        f.SignY = wallTop - 18;
        FacadeWalls.Plinth(f, x0, wallW, 4, stoneR);
        int bottom = FacadeOpenings.Stoop(f, doorX, 28, 1, stoneR);
        FacadeOpenings.Door(f, doorX, bottom, 28, 38, Ramp.Of(new Color(0.5f, 0.38f, 0.26f)), trimR, DoorStyle.Panel);
        f.DoorX = doorX;
        f.DoorW = 28;
        int pole = mainHut == huts - 1 ? x0 + 34 : x1 - 34;
        FacadeDecor.Flag(f, pole, wallTop - 10, 34, new Color(0.34f, 0.42f, 0.28f), new Color(0.88f, 0.82f, 0.5f));
        int lineX = x0 + (((mainHut == 0 ? 2 : 1) * hutW));
        FacadeDecor.LaundryLine(f, lineX - 18, lineX + 18, wallTop - 8);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 6, wallW, f.H - wallTop - 6), sidingR);
    }
}
