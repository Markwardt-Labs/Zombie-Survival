namespace Markwardt.ZombieSurvival;

/// <summary>Paints a white clapboard chapel under a gable, with a tall square tower at the front that ends in an open belfry and a needle spire, arched windows down the nave and a notice board on posts on the lawn.</summary>
internal static class ChapelPainter
{
    /// <summary>Returns the height: the spire is the highest thing in the street, but the picture stays under the building line.</summary>
    public static int Height(int seed)
        => 188 + (FacadeLayout.Roll(seed, 1, 3) * 4);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 4;
        int x1 = f.W - 5;
        int mid = f.W / 2;
        int g = f.Ground;
        int eaves = f.H - 70;
        int peak = eaves - 34;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.88f, 0.87f, 0.82f), new Color(0.84f, 0.86f, 0.88f), new Color(0.9f, 0.86f, 0.74f)));
        Ramp trimR = Ramp.Of(new Color(0.94f, 0.93f, 0.88f));
        Ramp roofR = Ramp.Of(f.Pick(new Color(0.3f, 0.34f, 0.42f), new Color(0.4f, 0.28f, 0.26f), new Color(0.32f, 0.4f, 0.36f)));
        Ramp stoneR = Ramp.Of(new Color(0.52f, 0.52f, 0.54f));
        Color gold = new(0.78f, 0.66f, 0.3f);
        FacadeRoofs.Gable(f, x0, x1, eaves, peak, roofR, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, WallMaterial.Siding, wallR), 3, 5);
        FacadeWalls.Fill(f, x0 + 1, eaves, x1 - x0 - 1, f.H - eaves, WallMaterial.Siding, wallR);
        FacadeWalls.Band(c, x0, eaves - 1, x1 - x0 + 1, 3, trimR);

        // Tall arched windows down the nave on both sides of the tower.
        foreach (int offset in new[] { 62, 100 })
        {
            foreach (int side in new[] { -1, 1 })
            {
                int wx = mid + (side * offset) - 6;
                if (wx > x0 + 4 && wx + 12 < x1 - 4)
                {
                    FacadeOpenings.Window(f, wx, g - 58, 12, 30, trimR, arch: true);
                }
            }
        }

        // The tower: a shaft over the door, a belfry, a pyramid roof stretched to a needle and a cross.
        int towerW = 46;
        int tx0 = mid - (towerW / 2);
        int shaftTop = f.H - 116;
        FacadeWalls.Fill(f, tx0, shaftTop, towerW, f.H - shaftTop, WallMaterial.Siding, wallR);
        FacadeWalls.Band(c, tx0 - 2, shaftTop - 2, towerW + 4, 4, trimR);
        FacadeWalls.Band(c, tx0 - 2, shaftTop + 40, towerW + 4, 3, trimR);
        c.Rect(tx0, shaftTop + 2, 2, f.H - shaftTop - 2, new Color(0.04f, 0.02f, 0.08f, 0.1f));
        FacadeOpenings.Window(f, mid - 5, shaftTop + 10, 10, 22, trimR, arch: true);
        int belfryTop = shaftTop - 24;
        c.Rect(tx0 + 4, belfryTop, towerW - 8, 22, f.Ink);
        c.Rect(tx0 + 5, belfryTop + 1, towerW - 10, 21, wallR.Base);
        c.Rect(mid - 9, belfryTop + 4, 18, 18, f.Ink);
        c.Rect(mid - 8, belfryTop + 5, 16, 17, new Color(0.06f, 0.06f, 0.1f));
        for (int px = mid - 7; px < mid + 7; px += 3)
        {
            c.Rect(px, belfryTop + 5, 1, 17, trimR.Shade);
        }

        c.Rect(mid - 2, belfryTop + 9, 5, 6, gold.Shadowed(0.2f));
        int spireH = 28;
        for (int i = 0; i < spireH; i++)
        {
            int half = (int)(((towerW / 2f) - 3f) * ((i + 1) / (float)spireH));
            int y = belfryTop - spireH + i + 1;
            for (int px = mid - half; px <= mid + half; px++)
            {
                Color tone = (i / 3) % 2 == 0 ? roofR.Base : roofR.Shade;
                tone = px < mid ? tone.Highlighted(0.1f) : tone.Shadowed(0.12f);
                c.Set(px, y, px == mid - half || px == mid + half ? roofR.Dark : tone);
            }

            c.Set(mid - half - 1, y, f.Ink);
            c.Set(mid + half + 1, y, f.Ink);
        }

        c.Rect(tx0 + 2, belfryTop + 22, towerW - 4, 2, roofR.Shade);
        FacadeDecor.Cross(f, mid, belfryTop - spireH - 8, 9, gold);
        f.Use(tx0 - 2, belfryTop - spireH - 9, towerW + 4, shaftTop - belfryTop + spireH + 12);

        // The door in the foot of the tower, with its steps.
        FacadeWalls.Plinth(f, x0, x1 - x0 + 1, 5, stoneR);
        int bottom = FacadeOpenings.Stoop(f, mid, 32, 2, stoneR);
        FacadeParts.ArchedPortal(f, mid, bottom, 28, trimR);
        FacadeOpenings.Door(f, mid, bottom, 28, 44, Ramp.Of(FacadeColors.Wood(f).Darkened(0.1f)), trimR, DoorStyle.Double);
        FacadeWeather.Apply(f, new Rect2I(x0, eaves + 4, x1 - x0, f.H - eaves - 4), wallR);

        // A notice board on two posts on the lawn, with the name of the chapel.
        int side2 = f.Chance(0.5f) ? -1 : 1;
        int boardW = Math.Min(82, PixelFont.Measure(f.Name) + 10);
        int bx = Math.Clamp(mid + (side2 * 84) - (boardW / 2), x0 + 2, x1 - boardW - 2);
        c.Rect(bx + 6, g - 14, 3, 14, f.Ink);
        c.Rect(bx + boardW - 9, g - 14, 3, 14, f.Ink);
        c.Rect(bx + 7, g - 14, 1, 14, FacadeColors.Wood(f));
        c.Rect(bx + boardW - 8, g - 14, 1, 14, FacadeColors.Wood(f));
        FacadeDecor.SignBoard(f, bx, g - 28, boardW, 14, Ramp.Of(new Color(0.18f, 0.2f, 0.18f)), new Color(0.9f, 0.88f, 0.76f), f.Name, true, 1);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, mid + (side2 * -30));
        }
    }
}
