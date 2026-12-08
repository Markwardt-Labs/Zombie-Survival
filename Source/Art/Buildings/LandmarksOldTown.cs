namespace Markwardt.ZombieSurvival;

/// <summary>Paints the Old Town landmarks: the civil defense center and the cathedral.</summary>
internal static class LandmarksOldTown
{
    /// <summary>A grey stone shelter control block with siren horns on the roof, narrow slit windows, a trefoil sign and two heavy concrete shield doors flanking a blast door.</summary>
    public static void CivilDefense(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int wallTop = f.H - 118;
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.5f, 0.5f, 0.52f), new Color(0.46f, 0.48f, 0.5f), new Color(0.54f, 0.52f, 0.5f)));
        Ramp trimR = Ramp.Of(new Color(0.66f, 0.66f, 0.64f));
        Ramp slabR = Ramp.Of(new Color(0.62f, 0.62f, 0.6f));
        Ramp steelR = Ramp.Of(new Color(0.3f, 0.34f, 0.36f));
        Ramp stoneR = Ramp.Of(new Color(0.42f, 0.42f, 0.46f));
        int sirenA = x0 + 44;
        int sirenB = x1 - 44;

        FacadeWalls.Fill(f, x0, wallTop, wallW, f.H - wallTop, WallMaterial.Stone, wallR);
        FacadeRoofs.Parapet(f, x0, x1, wallTop, ParapetStyle.Stepped, trimR, 8);
        FacadeWalls.Band(c, x0, wallTop + 10, wallW, 3, trimR);
        Siren(f, sirenA, wallTop - 1);
        Siren(f, sirenB, wallTop - 1);
        int boardW = Math.Min(wallW - 60, PixelFont.Measure(f.Name) + 14);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), wallTop + 14, boardW, 11, Ramp.Of(new Color(0.16f, 0.16f, 0.18f)), new Color(0.94f, 0.82f, 0.26f), f.Name, false, 1);
        f.SignY = wallTop + 14;
        int slits = Math.Max(4, wallW / 48);
        foreach (int cx in FacadeLayout.SlotCenters(x0 + 12, x1 - 12, slits))
        {
            if (Math.Abs(cx - mid) > 36)
            {
                FacadeOpenings.Window(f, cx - 4, wallTop + 36, 8, 24, steelR, sill: false, bars: true);
            }
        }

        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int slabW = Math.Min(60, ((wallW / 2) - 36));
        int slabY = f.H - 64;
        foreach (int side in new[] { -1, 1 })
        {
            int sx = side < 0 ? mid - 30 - slabW : mid + 30;
            ShieldDoor(f, sx, slabY, slabW, 58, slabR);
        }

        int bottom = FacadeOpenings.Stoop(f, mid, 34, 2, stoneR);
        int portalW = 54;
        c.Rect(mid - (portalW / 2) - 1, bottom - 62, portalW + 2, 63, f.Ink);
        c.Rect(mid - (portalW / 2), bottom - 61, portalW, 62, slabR.Shade);
        c.Rect(mid - (portalW / 2), bottom - 61, portalW, 2, slabR.High);
        c.Rect(mid - (portalW / 2), bottom - 61, 2, 62, slabR.Light);
        FacadeOpenings.Door(f, mid, bottom, 34, 50, steelR, Ramp.Of(new Color(0.24f, 0.26f, 0.28f)), DoorStyle.Steel);
        f.DoorX = mid;
        f.DoorW = 34;
        LandmarkParts.Hazard(f, mid - (portalW / 2), bottom - 61, portalW, 3);
        Trefoil(f, mid, bottom - 72);
        FacadeWeather.Apply(f, new Rect2I(x0, wallTop + 30, wallW, f.H - wallTop - 30), wallR);
    }

    /// <summary>An ornate grey stone cathedral with a central tower and a crocketed spire, pinnacled buttresses, tall lancet windows with stained glass, a rose window and a pointed portal.</summary>
    public static void Cathedral(FacadeContext f)
    {
        FacadeCanvas c = f.C;
        int x0 = 3;
        int x1 = f.W - 4;
        int wallW = x1 - x0 + 1;
        int mid = f.W / 2;
        int eaves = f.H - 100;
        int towerW = 58;
        int shaftTop = f.H - 150;
        int tx0 = mid - (towerW / 2);
        Ramp wallR = Ramp.Of(f.Pick(new Color(0.58f, 0.56f, 0.54f), new Color(0.54f, 0.54f, 0.56f), new Color(0.6f, 0.57f, 0.5f)));
        Ramp trimR = Ramp.Of(new Color(0.76f, 0.74f, 0.68f));
        Ramp roofR = Ramp.Of(new Color(0.34f, 0.38f, 0.44f));
        Ramp stoneR = Ramp.Of(new Color(0.5f, 0.5f, 0.54f));
        Color gold = new(0.82f, 0.68f, 0.3f);
        Ramp buttressR = Ramp.Of(wallR.Base.Highlighted(0.12f));
        int spireH = 56;
        int spireBase = shaftTop - 4;
        Spire(f, mid, spireBase, spireH, 21, roofR);
        FacadeDecor.Cross(f, mid, spireBase - spireH - 11, 10, gold);

        FacadeWalls.Fill(f, x0, eaves, wallW, f.H - eaves, WallMaterial.Stone, wallR);
        FacadeRoofs.Parapet(f, x0, x1, eaves, ParapetStyle.Battlement, trimR, 7);
        FacadeWalls.Fill(f, tx0, shaftTop, towerW, f.H - shaftTop, WallMaterial.Stone, wallR);
        FacadeWalls.Quoins(f, tx0, shaftTop + 6, towerW, f.H - shaftTop - 8, trimR);
        FacadeWalls.Cornice(f, tx0 - 2, shaftTop - 6, towerW + 4, trimR, true);
        foreach (int px in new[] { tx0 - 1, tx0 + towerW - 7 })
        {
            Pinnacle(f, px + 3, shaftTop - 6, trimR);
        }

        Belfry(f, mid, shaftTop + 8, trimR);
        Rose(f, mid, shaftTop + 52, 10, trimR);

        int[] lancets = [-1, 1];
        int pairs = Math.Max(1, ((wallW - towerW) / 2 - 20) / 40);
        foreach (int side in lancets)
        {
            for (int i = 0; i < pairs; i++)
            {
                int cx = mid + (side * ((towerW / 2) + 22 + (i * 40)));
                if (cx - 9 < x0 + 4 || cx + 9 > x1 - 4)
                {
                    continue;
                }

                FacadeOpenings.Window(f, cx - 8, f.H - 76, 16, 44, trimR, arch: true, sill: true);
                f.Openings[^1].Stained = true;
                Tracery(f, cx - 8, f.H - 76, 16, 44);
                FacadeWalls.Pilaster(c, cx + 18, eaves + 6, 5, f.H - eaves - 10, buttressR);
                Pinnacle(f, cx + 20, eaves + 4, trimR);
            }
        }

        FacadeWalls.Band(c, x0, eaves + 26, wallW, 3, trimR);
        FacadeWalls.Plinth(f, x0, wallW, 6, stoneR);
        int bottom = FacadeOpenings.Stoop(f, mid, 40, 3, stoneR);
        FacadeParts.ArchedPortal(f, mid, bottom, 38, trimR);
        FacadeOpenings.Door(f, mid, bottom, 38, 48, Ramp.Of(FacadeColors.Wood(f).Darkened(0.1f)), trimR, DoorStyle.Double);
        f.DoorX = mid;
        f.DoorW = 38;
        int boardW = Math.Min(116, PixelFont.Measure(f.Name) + 10);
        FacadeDecor.SignBoard(f, mid - (boardW / 2), bottom - 76, boardW, 11, Ramp.Of(new Color(0.18f, 0.16f, 0.18f)), new Color(0.88f, 0.82f, 0.56f), f.Name, false, 1);
        f.SignY = bottom - 76;
        FacadeWeather.Apply(f, new Rect2I(x0, eaves + 4, wallW, f.H - eaves - 4), wallR);
    }

    private static void Siren(FacadeContext f, int cx, int baseY)
    {
        FacadeCanvas c = f.C;
        Color pole = new(0.4f, 0.42f, 0.46f);
        Color horn = new(0.74f, 0.74f, 0.7f);
        c.Rect(cx - 1, baseY - 26, 3, 27, pole);
        c.Rect(cx - 1, baseY - 26, 1, 27, pole.Lightened(0.15f));
        c.Rect(cx - 6, baseY - 3, 13, 3, pole.Shadowed(0.15f));
        foreach (int side in new[] { -1, 1 })
        {
            for (int tier = 0; tier < 2; tier++)
            {
                int y = baseY - 22 + (tier * 9);
                int len = tier == 0 ? 11 : 9;
                c.Rect(cx + (side > 0 ? 2 : -2 - len), y + 1, len, 3, horn.Shadowed(0.2f));
                int mx = cx + (side * (2 + len));
                c.Polygon([new(cx + (side * 2), y + 1), new(mx + (side * 6), y - 3), new(mx + (side * 6), y + 8), new(cx + (side * 2), y + 4)], f.Ink);
                c.Polygon([new(cx + (side * 3), y + 1), new(mx + (side * 5), y - 2), new(mx + (side * 5), y + 7), new(cx + (side * 3), y + 4)], horn);
                c.Line(cx + (side * 3), y + 1, mx + (side * 5), y - 2, horn.Highlighted(0.3f));
                c.Rect(mx + (side * 5) - (side > 0 ? 0 : 1), y, 1, 6, new Color(0.1f, 0.1f, 0.12f));
            }
        }
    }

    private static void ShieldDoor(FacadeContext f, int x, int y, int w, int h, Ramp slab)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 8, w + 2, 6, f.Ink);
        c.Rect(x, y - 7, w, 4, new Color(0.34f, 0.36f, 0.4f));
        c.Rect(x, y - 7, w, 1, new Color(0.54f, 0.56f, 0.6f));
        for (int px = x + 4; px < x + w - 4; px += 14)
        {
            c.Rect(px, y - 3, 6, 3, f.Ink);
            c.Rect(px + 1, y - 3, 4, 2, new Color(0.5f, 0.5f, 0.54f));
        }

        c.Rect(x - 1, y - 1, w + 2, h + 1, f.Ink);
        c.Rect(x, y, w, h, slab.Base);
        c.Rect(x, y, w, 2, slab.High);
        c.Rect(x, y, 2, h, slab.Light);
        c.Rect(x + w - 3, y, 3, h, slab.Shade);
        c.Rect(x, y + h - 3, w, 3, slab.Shade);
        for (int i = 0; i < 6; i++)
        {
            int px = x + 4 + (FacadeCanvas.Hash(i, 41, f.Seed) % Math.Max(1, w - 10));
            int py = y + 5 + (FacadeCanvas.Hash(i, 42, f.Seed) % Math.Max(1, h - 12));
            c.Rect(px, py, 3, 1, slab.Dark);
        }

        c.Rect(x + (w / 2) - 1, y + (h / 2) - 7, 3, 14, f.Ink);
        c.Rect(x + (w / 2), y + (h / 2) - 6, 1, 12, new Color(0.7f, 0.7f, 0.72f));
        c.Rect(x + 4, y + h - 14, 2, 8, new Color(0.9f, 0.76f, 0.2f));
        f.Use(x - 1, y - 8, w + 2, h + 9);
    }

    private static void Trefoil(FacadeContext f, int cx, int cy)
    {
        FacadeCanvas c = f.C;
        c.Polygon([new(cx, cy - 13), new(cx - 14, cy + 11), new(cx + 14, cy + 11)], f.Ink);
        c.Polygon([new(cx, cy - 10), new(cx - 11, cy + 9), new(cx + 11, cy + 9)], new Color(0.9f, 0.74f, 0.18f));
        c.Ellipse(cx - 5, cy - 3, 10, 10, f.Ink);
        c.Ellipse(cx - 4, cy - 2, 8, 8, new Color(0.9f, 0.74f, 0.18f));
        c.Ellipse(cx - 2, cy, 4, 4, f.Ink);
        f.Use(cx - 15, cy - 14, 30, 26);
    }

    private static void Spire(FacadeContext f, int cx, int baseY, int height, int baseHalf, Ramp roof)
    {
        FacadeCanvas c = f.C;
        for (int i = 0; i < height; i++)
        {
            int y = baseY - i;
            int half = (int)MathF.Round(baseHalf * (1f - (i / (float)height)));
            for (int px = cx - half; px <= cx + half; px++)
            {
                float side = half == 0 ? 0.5f : (px - (cx - half)) / (float)(half * 2);
                Color tone = side < 0.34f ? roof.Light : side > 0.66f ? roof.Shade : roof.Base;
                if (i % 8 == 0)
                {
                    tone = tone.Shadowed(0.2f);
                }

                c.Set(px, y, tone);
            }

            if (i % 7 == 3 && half > 2)
            {
                c.Rect(cx - half - 2, y - 1, 3, 3, roof.Light);
                c.Rect(cx + half, y - 1, 3, 3, roof.Shade);
            }
        }

        c.Rect(cx, baseY - height, 1, height, roof.High);
    }

    private static void Pinnacle(FacadeContext f, int cx, int baseY, Ramp trim)
    {
        FacadeCanvas c = f.C;
        c.Rect(cx - 2, baseY - 8, 5, 8, trim.Base);
        c.Rect(cx - 2, baseY - 8, 1, 8, trim.Light);
        c.Rect(cx + 2, baseY - 8, 1, 8, trim.Shade);
        c.Polygon([new(cx - 3, baseY - 8), new(cx, baseY - 15), new(cx + 3, baseY - 8)], trim.Light);
        c.Rect(cx, baseY - 16, 1, 3, trim.High);
    }

    private static void Belfry(FacadeContext f, int cx, int y, Ramp trim)
    {
        FacadeCanvas c = f.C;
        int w = 20;
        int h = 28;
        int x = cx - (w / 2);
        c.Shape(x - 2, y - 2, w + 4, h + 4, true, f.Ink);
        c.Shape(x - 1, y - 1, w + 2, h + 2, true, trim.Base);
        c.Shape(x + 1, y + 1, w - 2, h - 1, true, new Color(0.04f, 0.04f, 0.07f));
        for (int py = y + 10; py < y + h - 1; py += 3)
        {
            c.Rect(x + 2, py, w - 4, 1, new Color(0.14f, 0.12f, 0.16f));
        }

        c.Rect(cx - 1, y + 4, 2, h - 6, trim.Shade);
        f.Use(x - 2, y - 2, w + 4, h + 4);
    }

    private static void Rose(FacadeContext f, int cx, int cy, int r, Ramp trim)
    {
        FacadeCanvas c = f.C;
        Color[] glass = [new(0.2f, 0.3f, 0.6f), new(0.6f, 0.2f, 0.22f), new(0.78f, 0.62f, 0.2f), new(0.24f, 0.5f, 0.34f), new(0.5f, 0.3f, 0.6f)];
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

                int sector = (int)(((MathF.Atan2(dy, dx) + MathF.PI) / (MathF.PI * 2f)) * 10f) % 10;
                Color tone = (dx * dx) + (dy * dy) < 7f ? new Color(0.78f, 0.62f, 0.2f) : glass[sector % glass.Length];
                c.Set(px, py, tone.Darkened(0.55f));
            }
        }

        for (int i = 0; i < 5; i++)
        {
            float a = i * MathF.PI * 2f / 5f;
            c.Line(cx, cy, cx + (int)MathF.Round(MathF.Cos(a) * r), cy + (int)MathF.Round(MathF.Sin(a) * r), trim.Shade);
        }

        c.Ellipse(cx - 1, cy - 1, 3, 3, trim.Light);
        f.Use(cx - r - 2, cy - r - 2, (r * 2) + 4, (r * 2) + 4);
    }

    private static void Tracery(FacadeContext f, int x, int y, int w, int h)
    {
        FacadeCanvas c = f.C;
        Color[] glass = [new(0.2f, 0.3f, 0.6f), new(0.6f, 0.2f, 0.22f), new(0.78f, 0.62f, 0.2f), new(0.24f, 0.5f, 0.34f)];
        for (int py = y + 3; py < y + h - 3; py++)
        {
            for (int px = x + 3; px < x + w - 3; px++)
            {
                if (c.Solid(px, py))
                {
                    int cell = FacadeCanvas.Hash((px - x) / 3, (py - y) / 4, f.Seed) % glass.Length;
                    bool lead = (px - x) % 3 == 0 || (py - y) % 4 == 0;
                    c.Set(px, py, lead ? new Color(0.1f, 0.09f, 0.12f) : glass[cell].Darkened(0.5f));
                }
            }
        }

        c.Rect(x + (w / 2), y + 3, 1, h - 6, new Color(0.1f, 0.09f, 0.12f));
    }
}
