namespace Markwardt.ZombieSurvival;

/// <summary>Paints a stone church with a bell tower and spire, a rose window, stained glass and arched double doors.</summary>
internal static class ChurchPainter
{
    private static readonly Color[] glassColors =
    [
        new(0.2f, 0.3f, 0.6f), new(0.6f, 0.2f, 0.22f), new(0.78f, 0.62f, 0.2f), new(0.24f, 0.5f, 0.34f), new(0.5f, 0.3f, 0.6f),
    ];

    public static int Height(int w, int seed)
        => 170 + (FacadeLayout.Roll(seed, 1, 4) * 10);

    public static void Paint(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int style = FacadeLayout.Roll(f.Seed, 2, 3);
        int x0 = 4;
        int x1 = f.W - 5;
        int mid = f.W / 2;
        int towerW = 54;
        int eaves = f.H - 86;
        WallMaterial material = f.Pick(WallMaterial.Stone, WallMaterial.Brick, WallMaterial.Stone);
        Ramp wallR = Ramp.Of(material == WallMaterial.Brick ? FacadeColors.Brick(f) : f.Pick(new Color(0.55f, 0.54f, 0.52f), new Color(0.6f, 0.56f, 0.48f), new Color(0.5f, 0.52f, 0.56f)));
        Ramp trimR = Ramp.Of(new Color(0.72f, 0.7f, 0.64f));
        Ramp roofR = Ramp.Of(f.Pick(new Color(0.3f, 0.34f, 0.42f), new Color(0.4f, 0.28f, 0.26f), new Color(0.32f, 0.4f, 0.36f)));
        Ramp stoneR = Ramp.Of(new Color(0.52f, 0.52f, 0.54f));
        int tx0 = style == 0 ? x0 : style == 1 ? x1 - towerW + 1 : mid - (towerW / 2);
        int shaftTop = f.H - 124;
        int doorX;

        if (style < 2)
        {
            int nx0 = style == 0 ? x0 + towerW - 6 : x0;
            int nx1 = style == 0 ? x1 : x1 - towerW + 6;
            int nmid = (nx0 + nx1) / 2;
            int rise = 34;
            FacadeRoofs.Gable(f, nx0 - 2, nx1 + 2, eaves, eaves - rise, roofR, (x, y, w, h) => FacadeWalls.Fill(f, x, y, w, h, material, wallR), 3, 5);
            FacadeWalls.Fill(f, nx0 + 1, eaves, nx1 - nx0 - 1, f.H - eaves, material, wallR);
            Rose(f, nmid, eaves - 14, 9, trimR);
            FacadeDecor.Cross(f, nmid, eaves - rise - 10, 10, new Color(0.78f, 0.66f, 0.3f));
            FacadeWalls.Band(c, nx0, eaves - 1, nx1 - nx0 + 1, 3, trimR);
            doorX = nmid;
            int sideSpace = ((nx1 - nx0) / 2) - 30;
            int[] offs = sideSpace > 40 ? [-52, 52, -86, 86] : [-48, 48];
            foreach (int o in offs)
            {
                if (Math.Abs(o) + 9 < ((nx1 - nx0) / 2) - 4)
                {
                    Stained(f, nmid + o - 8, eaves + 8, 16, 36, trimR);
                }
            }
        }
        else
        {
            int wing = 84;
            int wingTop = f.H - 78;
            FacadeWalls.Fill(f, x0, wingTop, tx0 - x0 + 1, f.H - wingTop, material, wallR);
            FacadeWalls.Fill(f, tx0 + towerW - 1, wingTop, x1 - (tx0 + towerW - 1) + 1, f.H - wingTop, material, wallR);
            FacadeRoofs.Hip(f, x0 - 3, tx0 + 4, wingTop - 20, wingTop + 3, 10, roofR);
            FacadeRoofs.Hip(f, tx0 + towerW - 4, x1 + 3, wingTop - 20, wingTop + 3, 10, roofR);
            foreach (int wx in new[] { x0 + 10, tx0 - 26, tx0 + towerW + 10, x1 - 26 })
            {
                if (wx > x0 && wx + 16 < x1)
                {
                    Stained(f, wx, wingTop + 10, 16, 36, trimR);
                }
            }

            doorX = mid;
            _ = wing;
        }

        FacadeWalls.Fill(f, tx0, shaftTop, towerW, f.H - shaftTop, material == WallMaterial.Brick ? WallMaterial.Brick : WallMaterial.Stone, wallR);
        FacadeWalls.Quoins(f, tx0, shaftTop + 8, towerW, f.H - shaftTop - 12, trimR);
        FacadeWalls.Band(c, tx0 - 2, shaftTop - 2, towerW + 4, 4, trimR);
        FacadeWalls.Band(c, tx0 - 2, shaftTop + 44, towerW + 4, 3, trimR);
        int spireH = 32;
        for (int i = 0; i < spireH; i++)
        {
            int half = (int)(((towerW / 2f) + 1f) * ((i + 1) / (float)spireH));
            int y = shaftTop - 3 - spireH + i + 1;
            int cx = tx0 + (towerW / 2);
            for (int px = cx - half; px <= cx + half; px++)
            {
                bool leftHalf = px < cx;
                Color tone = (i / 3) % 2 == 0 ? roofR.Base : roofR.Shade;
                tone = leftHalf ? tone.Highlighted(0.1f) : tone.Shadowed(0.12f);
                if (px == cx - half || px == cx + half)
                {
                    tone = roofR.Dark;
                }

                c.Set(px, y, tone);
            }

            c.Set(cx - half - 1, y, f.Ink);
            c.Set(cx + half + 1, y, f.Ink);
        }

        int tcx = tx0 + (towerW / 2);
        FacadeDecor.Cross(f, tcx, shaftTop - 3 - spireH - 7, 8, new Color(0.78f, 0.66f, 0.3f));
        Belfry(f, tcx - 10, shaftTop + 8, trimR);
        if (f.Chance(0.6f))
        {
            FacadeDecor.Clock(f, tcx, shaftTop + 62, 7);
        }
        else
        {
            c.Rect(tcx - 2, shaftTop + 52, 4, 20, f.Ink);
            c.Rect(tcx - 1, shaftTop + 53, 2, 18, new Color(0.08f, 0.08f, 0.12f));
        }

        FacadeWalls.Plinth(f, x0, x1 - x0 + 1, 6, stoneR);
        int steps = 3;
        int bottom = FacadeOpenings.Stoop(f, doorX, 40, steps, stoneR);
        FacadeParts.ArchedPortal(f, doorX, bottom, 36, trimR);
        FacadeOpenings.Door(f, doorX, bottom, 36, 46, Ramp.Of(FacadeColors.Wood(f).Darkened(0.1f)), trimR, DoorStyle.Double);
        f.DoorX = doorX;
        f.DoorW = 36;
        f.SignY = bottom - 70;
        int boardW = Math.Min(70, PixelFont.Measure(f.Name) + 10);
        FacadeDecor.SignBoard(f, doorX - (boardW / 2), bottom - 76 - 13, boardW, 12, Ramp.Of(new Color(0.2f, 0.18f, 0.2f)), new Color(0.84f, 0.8f, 0.6f), f.Name, false, 1);
        FacadeWeather.Apply(f, new Rect2I(x0, eaves + 4, x1 - x0, f.H - eaves - 4), wallR);
        if (f.Chance(0.4f))
        {
            FacadeDecor.Bin(f, doorX + 30);
        }
    }

    private static void Rose(FacadeContext f, int cx, int cy, int r, Ramp trim)
    {
        FacadeCanvas c = f.C;
        bool lit = f.Chance(f.LitChance);
        c.Ellipse(cx - r - 2, cy - r - 2, (r * 2) + 4, (r * 2) + 4, f.Ink);
        c.Ellipse(cx - r - 1, cy - r - 1, (r * 2) + 2, (r * 2) + 2, trim.Base);
        for (int py = cy - r; py < cy + r; py++)
        {
            for (int px = cx - r; px < cx + r; px++)
            {
                float dx = px + 0.5f - cx;
                float dy = py + 0.5f - cy;
                if ((dx * dx) + (dy * dy) > r * r)
                {
                    continue;
                }

                int sector = (int)(((MathF.Atan2(dy, dx) + MathF.PI) / (MathF.PI * 2f)) * 8f) % 8;
                Color tone = glassColors[sector % glassColors.Length];
                bool inner = (dx * dx) + (dy * dy) < 6f;
                tone = inner ? new Color(0.78f, 0.62f, 0.2f) : tone;
                tone = lit ? tone.Lightened(0.25f) : tone.Darkened(0.55f);
                c.Set(px, py, tone);
            }
        }

        c.Rect(cx - r, cy, r * 2, 1, trim.Shade);
        c.Rect(cx, cy - r, 1, r * 2, trim.Shade);
        c.Line(cx - (r * 2 / 3), cy - (r * 2 / 3), cx + (r * 2 / 3), cy + (r * 2 / 3), trim.Shade);
        c.Line(cx - (r * 2 / 3), cy + (r * 2 / 3), cx + (r * 2 / 3), cy - (r * 2 / 3), trim.Shade);
        c.Ellipse(cx - 1, cy - 1, 3, 3, trim.Light);
        if (f.Ruined(0.25f))
        {
            c.Polygon([new(cx - 2, cy - r), new(cx + 5, cy - r + 1), new(cx + 1, cy + 3)], new Color(0.04f, 0.04f, 0.07f));
        }

        f.Use(cx - r - 2, cy - r - 2, (r * 2) + 4, (r * 2) + 4);
    }

    private static void Stained(FacadeContext f, int x, int y, int w, int h, Ramp trim)
    {
        f.Record(x, y, w, h, false, false, false, true);
        FacadeCanvas c = f.C;
        bool lit = f.Chance(f.LitChance);
        bool broken = f.Ruined(0.2f);
        c.Shape(x - 1, y - 1, w + 2, h + 2, true, f.Ink);
        c.Shape(x, y, w, h, true, (px, py) => px == x + FacadeCanvas.ArchInset(w, py - y) ? trim.High : py == y ? trim.Light : trim.Base);
        int gx = x + 2;
        int gw = w - 4;
        c.Shape(gx, y + 2, gw, h - 3, true, (px, py) =>
        {
            int cell = FacadeCanvas.Hash((px - gx) / 4, (py - y) / 5, f.Seed) % glassColors.Length;
            bool lead = (px - gx) % 4 == 3 || (py - y) % 5 == 4 || (px - gx) == gw / 2;
            Color tone = lead ? new Color(0.1f, 0.09f, 0.12f) : glassColors[cell];
            return lead ? tone : lit ? tone.Lightened(0.3f) : tone.Darkened(0.5f);
        });
        c.Rect(x - 2, y + h, w + 4, 3, f.Ink);
        c.Rect(x - 1, y + h, w + 2, 2, trim.Light);
        if (broken)
        {
            c.Polygon([new(gx + 1, y + 10), new(gx + gw - 1, y + 14), new(gx + (gw / 2), y + 28)], new Color(0.04f, 0.04f, 0.07f));
            c.Line(gx + 1, y + 10, gx + gw - 2, y + 15, FacadeColors.SkyLight);
        }

        f.Use(x - 2, y - 2, w + 4, h + 6);
    }

    private static void Belfry(FacadeContext f, int x, int y, Ramp trim)
    {
        FacadeCanvas c = f.C;
        int w = 20;
        int h = 32;
        c.Shape(x - 2, y - 2, w + 4, h + 4, true, f.Ink);
        c.Shape(x - 1, y - 1, w + 2, h + 2, true, trim.Base);
        c.Shape(x + 1, y + 1, w - 2, h - 1, true, new Color(0.04f, 0.04f, 0.07f));
        for (int py = y + 12; py < y + h - 1; py += 3)
        {
            c.Rect(x + 2, py, w - 4, 1, new Color(0.14f, 0.12f, 0.16f));
        }

        if (!f.Ruined(0.3f))
        {
            Color brass = new(0.78f, 0.6f, 0.24f);
            c.Rect(x + 2, y + 6, w - 4, 2, f.Ink);
            c.Ellipse(x + 4, y + 8, w - 8, w - 8, f.Ink);
            c.Ellipse(x + 5, y + 8, w - 10, w - 10, brass);
            c.Rect(x + 5, y + 8, 2, w - 10, brass.Highlighted(0.3f));
            c.Rect(x + (w / 2) - 1, y + w - 1, 2, 2, brass.Shadowed(0.4f));
        }

        f.Use(x - 2, y - 2, w + 4, h + 4);
    }
}
