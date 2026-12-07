namespace Markwardt.ZombieSurvival;

/// <summary>Paints a stone bank with a columned portico, a pediment and steps.</summary>
internal static class BankPainter
{
    public static int Height(int w, int seed)
        => 130 + (FacadeLayout.Roll(seed, 1, 4) * 6);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        Ramp stoneR = Ramp.Of(f.Pick(new Color(0.68f, 0.66f, 0.6f), new Color(0.6f, 0.62f, 0.64f), new Color(0.7f, 0.64f, 0.56f)));
        Ramp baseR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Ramp bronzeR = Ramp.Of(f.Pick(new Color(0.46f, 0.36f, 0.24f), new Color(0.26f, 0.4f, 0.36f)));
        int bodyTop = f.H - 92;
        FacadeWalls.Fill(f, x0, bodyTop, wallW, f.H - bodyTop, WallMaterial.Stone, stoneR);
        FacadeWalls.Cornice(f, x0 + 1, bodyTop, wallW - 2, stoneR, true);
        FacadeRoofs.Parapet(f, x0, x1, bodyTop - 5, ParapetStyle.Plain, stoneR, 4);
        int pw = Math.Min(wallW - 40, f.Chance(0.5f) ? 112 : 136);
        int px0 = mid - (pw / 2);
        int columns = pw > 120 ? 6 : 4;
        int stepsH = 9;
        int colTop = f.H - 1 - stepsH - 64;
        c.Rect(px0, colTop, pw, 64, stoneR.Shade.Shadowed(0.35f));
        c.Rect(px0, colTop, pw, 3, stoneR.Dark);
        foreach (int i in Enumerable.Range(0, columns))
        {
            int cx = px0 + 2 + (i * (pw - 11) / (columns - 1));
            FacadeDecor.Column(f, cx, colTop, 7, 64, stoneR);
        }

        int frieze = colTop - 14;
        FacadeWalls.Band(c, px0 - 4, frieze, pw + 8, 14, stoneR);
        int boardW = pw - 8;
        c.Rect(px0, frieze + 2, pw, 10, stoneR.Shade.Shadowed(0.15f));
        PixelFont.DrawFit(c, f.Name, px0 + 2, frieze + 3, pw - 4, 8, stoneR.High, 1, i => f.Ruin >= 2 && FacadeCanvas.Hash(i, 11, f.Seed) % 100 < f.Ruin * 9);
        f.Use(px0, frieze, pw, 14);
        _ = boardW;
        FacadeWalls.Cornice(f, px0 - 4, frieze - 6, pw + 8, stoneR, false);
        int pedBase = frieze - 6;
        int pedH = 18;
        for (int i = 0; i < pedH; i++)
        {
            int span = ((i + 1) * (pw + 8)) / (2 * pedH);
            c.Rect(mid - span, pedBase - pedH + i, span * 2, 1, stoneR.Base);
            c.Set(mid - span, pedBase - pedH + i, stoneR.High);
            c.Set(mid + span - 1, pedBase - pedH + i, stoneR.Shade);
        }

        for (int i = 4; i < pedH - 2; i++)
        {
            int span = ((i + 1) * (pw + 8)) / (2 * pedH) - 4;
            c.Rect(mid - span, pedBase - pedH + i, span * 2, 1, stoneR.Shade);
        }

        c.Ellipse(mid - 4, pedBase - 11, 8, 8, stoneR.Light);
        c.Ellipse(mid - 3, pedBase - 10, 6, 6, stoneR.Shade);
        FacadeWalls.Plinth(f, x0, wallW, 5, baseR);
        int doorX = mid;
        int bottom = FacadeOpenings.Stoop(f, doorX, pw - 30, 3, baseR);
        FacadeOpenings.Door(f, doorX, bottom, 40, 46, bronzeR, stoneR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 40;
        f.SignY = frieze;
        foreach (int sgn in new[] { -1, 1 })
        {
            int wx = doorX + (sgn * ((pw / 2) - 16)) - 7;
            int bay = (pw - 16) / (columns - 1);
            for (int i = 0; i < 1; i++)
            {
                FacadeOpenings.Window(f, doorX + (sgn * (pw / 4 + 8)) - 7, f.H - 54, 14, 30, stoneR, arch: true, bars: true, sill: true);
            }

            _ = wx;
            _ = bay;
        }

        int wingW = px0 - x0 - 6;
        if (wingW > 16)
        {
            foreach (int sgn in new[] { -1, 1 })
            {
                int wc = sgn < 0 ? x0 + (wingW / 2) + 3 : x1 - (wingW / 2) - 3;
                FacadeOpenings.Window(f, wc - 7, f.H - 60, 14, 38, stoneR, arch: true, bars: true);
            }
        }

        FacadeWeather.Apply(f, new Rect2I(x0, bodyTop + 10, wallW, f.H - bodyTop - 10), stoneR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, x1 - 14);
        }
    }
}
