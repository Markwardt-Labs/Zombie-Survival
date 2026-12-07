namespace Markwardt.ZombieSurvival;

/// <summary>Textured wall surfaces and wall trim.</summary>
internal static class FacadeWalls
{
    public static void Fill(FacadeContext f, int x, int y, int w, int h, WallMaterial material, Ramp r)
    {
        FacadeCanvas c = f.C;
        int s = f.Seed;
        switch (material)
        {
            case WallMaterial.Brick:
                Brick(c, x, y, w, h, r, s);
                break;
            case WallMaterial.Siding:
                Siding(c, x, y, w, h, r, s);
                break;
            case WallMaterial.Stucco:
                Stucco(c, x, y, w, h, r, s);
                break;
            case WallMaterial.Stone:
                Stone(f, x, y, w, h, r);
                break;
            case WallMaterial.Concrete:
                Concrete(c, x, y, w, h, r, s);
                break;
            case WallMaterial.Corrugated:
                Corrugated(c, x, y, w, h, r, s);
                break;
            case WallMaterial.Planks:
                Planks(c, x, y, w, h, r, s);
                break;
            default:
                Tile(c, x, y, w, h, r, s);
                break;
        }
    }

    public static WallMaterial PickHomeMaterial(FacadeContext f)
        => f.Pick(WallMaterial.Siding, WallMaterial.Siding, WallMaterial.Brick, WallMaterial.Stucco, WallMaterial.Stone, WallMaterial.Planks);

    /// <summary>Paints a horizontal band such as a cornice, string course or plinth with a light top and shaded underside.</summary>
    public static void Band(FacadeCanvas c, int x, int y, int w, int h, Ramp r)
    {
        c.Rect(x, y, w, h, r.Base);
        c.Rect(x, y, w, 1, r.High);
        if (h > 2)
        {
            c.Rect(x, y + 1, w, 1, r.Light);
        }

        c.Rect(x, y + h - 1, w, 1, r.Shade);
        c.Rect(x + w - 1, y, 1, h, r.Shade);
        c.Rect(x, y, 1, h, r.Light);
    }

    /// <summary>Paints a deep moulded cornice with a shadow under it and optional dentils.</summary>
    public static void Cornice(FacadeContext f, int x, int y, int w, Ramp r, bool dentils)
    {
        FacadeCanvas c = f.C;
        Band(c, x - 2, y, w + 4, 3, r);
        Band(c, x - 1, y + 3, w + 2, 2, r);
        if (dentils)
        {
            for (int px = x; px < x + w - 1; px += 4)
            {
                c.Rect(px, y + 5, 2, 2, r.Light);
                c.Rect(px + 2, y + 5, 2, 2, r.Shade);
            }
        }

        c.Rect(x, y + (dentils ? 7 : 5), w, 1, r.Dark.WithAlpha(0.6f));
    }

    /// <summary>Paints a stone plinth along the bottom of the wall.</summary>
    public static void Plinth(FacadeContext f, int x, int w, int height, Ramp r)
    {
        FacadeCanvas c = f.C;
        int y = f.H - height;
        c.Rect(x, y, w, height, r.Shade);
        for (int row = 0; row < height; row += 4)
        {
            int offset = (row / 4 % 2) * 6;
            for (int px = x - offset; px < x + w; px += 12)
            {
                int bw = 11;
                int jitter = FacadeCanvas.Hash(px, row, f.Seed) % 3;
                Color tone = jitter == 0 ? r.Base : jitter == 1 ? r.Light : r.Shade.Lightened(0.05f);
                for (int by = 0; by < Math.Min(3, height - row); by++)
                {
                    for (int bx = 0; bx < bw; bx++)
                    {
                        if (px + bx >= x && px + bx < x + w)
                        {
                            c.Set(px + bx, y + row + by, by == 0 ? tone.Lightened(0.1f) : tone);
                        }
                    }
                }
            }
        }

        c.Rect(x, y, w, 1, r.High);
    }

    /// <summary>Paints a vertical pilaster or corner strip with a light left edge.</summary>
    public static void Pilaster(FacadeCanvas c, int x, int y, int w, int h, Ramp r)
    {
        c.Rect(x, y, w, h, r.Base);
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x + w - 1, y, 1, h, r.Shade);
        if (w > 3)
        {
            c.Rect(x + 1, y, 1, h, r.High.Mixed(r.Light, 0.5f));
        }
    }

    /// <summary>Quoins: alternating blocks along both ends of the wall.</summary>
    public static void Quoins(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        for (int row = 0; row < h; row += 5)
        {
            int size = (row / 5 % 2 == 0) ? 7 : 5;
            int bh = Math.Min(4, h - row);
            c.Rect(x, y + row, size, bh, r.Light);
            c.Rect(x, y + row, size, 1, r.High);
            c.Rect(x + size - 1, y + row, 1, bh, r.Shade);
            c.Rect(x + w - size, y + row, size, bh, r.Light);
            c.Rect(x + w - size, y + row, size, 1, r.High);
            c.Rect(x + w - 1, y + row, 1, bh, r.Shade);
        }
    }

    private static void Brick(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        Color mortar = r.Dark.Mixed(new Color(0.55f, 0.52f, 0.5f), 0.45f);
        for (int py = 0; py < h; py++)
        {
            int course = py / 4;
            int row = py % 4;
            int offset = (course % 2) * 4;
            for (int px = 0; px < w; px++)
            {
                int bx = (px + offset) % 8;
                int brick = (px + offset) / 8;
                if (row == 3 || bx == 7)
                {
                    c.Set(x + px, y + py, row == 3 ? mortar : mortar.Darkened(0.12f));
                    continue;
                }

                int hash = FacadeCanvas.Hash(brick, course, s) % 8;
                Color tone = hash switch { 0 => r.Light, 1 => r.Shade, 2 or 3 => r.Base.Lightened(0.04f), 4 => r.Base.Darkened(0.06f), _ => r.Base };
                if (row == 0)
                {
                    tone = tone.Highlighted(0.1f);
                }
                else if (row == 2)
                {
                    tone = tone.Shadowed(0.1f);
                }

                c.Set(x + px, y + py, tone);
            }
        }

        c.Speckle(x, y, w, h, r.Base, s, 0.06f, 0.12f);
    }

    private static void Siding(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        for (int py = 0; py < h; py++)
        {
            int row = py % 5;
            Color tone = row switch { 0 => r.High.Mixed(r.Light, 0.4f), 1 => r.Light, 4 => r.Shade.Shadowed(0.1f), 3 => r.Shade.Mixed(r.Base, 0.5f), _ => r.Base };
            c.Rect(x, y + py, w, 1, tone);
        }

        for (int board = 0; board * 5 < h; board++)
        {
            int seam = FacadeCanvas.Hash(board, 3, s) % 40;
            for (int px = x + seam; px < x + w; px += 41)
            {
                c.Rect(px, y + (board * 5) + 1, 1, 3, r.Shade);
            }
        }

        c.Speckle(x, y, w, h, r.Base, s + 1, 0.05f, 0.08f);
    }

    private static void Stucco(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        c.Rect(x, y, w, h, r.Base);
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                int cell = FacadeCanvas.Hash(px / 5, py / 4, s);
                int fine = FacadeCanvas.Hash(px, py, s + 9) % 100;
                if (cell % 7 == 0 && fine < 40)
                {
                    c.Set(x + px, y + py, r.Light);
                }
                else if (cell % 7 == 1 && fine < 40)
                {
                    c.Set(x + px, y + py, r.Shade);
                }
                else if (fine < 5)
                {
                    c.Set(x + px, y + py, fine < 3 ? r.Light : r.Shade);
                }
            }
        }
    }

    private static void Stone(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        Color mortar = r.Dark.Mixed(new Color(0.45f, 0.45f, 0.5f), 0.4f);
        c.Rect(x, y, w, h, mortar);
        int py = 0;
        int rowIndex = 0;
        while (py < h)
        {
            int rowH = 5 + (FacadeCanvas.Hash(rowIndex, 1, f.Seed) % 3);
            int px = -(FacadeCanvas.Hash(rowIndex, 2, f.Seed) % 10);
            int block = 0;
            while (px < w)
            {
                int bw = 9 + (FacadeCanvas.Hash(rowIndex, block + 5, f.Seed) % 9);
                int tone = FacadeCanvas.Hash(rowIndex, block + 20, f.Seed) % 6;
                Color baseColor = tone switch { 0 => r.Light, 1 => r.Shade, 2 => r.Base.Shadowed(0.08f), _ => r.Base };
                int bh = Math.Min(rowH - 1, h - py);
                for (int by = 0; by < bh; by++)
                {
                    for (int bx = 0; bx < bw - 1; bx++)
                    {
                        int xx = px + bx;
                        if (xx < 0 || xx >= w)
                        {
                            continue;
                        }

                        Color pixel = baseColor;
                        if (by == 0 || bx == 0)
                        {
                            pixel = baseColor.Highlighted(0.18f);
                        }
                        else if (by == bh - 1 || bx == bw - 2)
                        {
                            pixel = baseColor.Shadowed(0.16f);
                        }
                        else if (FacadeCanvas.Hash(xx, py + by, f.Seed) % 9 == 0)
                        {
                            pixel = baseColor.Lightened(0.07f);
                        }

                        c.Set(x + xx, y + py + by, pixel);
                    }
                }

                px += bw;
                block++;
            }

            py += rowH;
            rowIndex++;
        }
    }

    private static void Concrete(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        c.Rect(x, y, w, h, r.Base);
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                int n = FacadeCanvas.Hash(px / 3, py / 3, s) % 10;
                int fine = FacadeCanvas.Hash(px, py, s + 4) % 100;
                if (n == 0 && fine < 50)
                {
                    c.Set(x + px, y + py, r.Shade);
                }
                else if (n == 1 && fine < 45)
                {
                    c.Set(x + px, y + py, r.Light);
                }
                else if (fine < 4)
                {
                    c.Set(x + px, y + py, r.Shade);
                }
            }
        }

        for (int px = 24; px < w; px += 24)
        {
            c.Rect(x + px, y, 1, h, r.Shade);
            c.Rect(x + px + 1, y, 1, h, r.Light);
        }

        for (int py = 26; py < h; py += 26)
        {
            c.Rect(x, y + py, w, 1, r.Shade);
            c.Rect(x, y + py + 1, w, 1, r.Light);
            for (int px = 12; px < w; px += 24)
            {
                c.Set(x + px, y + py - 6, r.Dark);
                c.Set(x + px, y + py - 14, r.Dark);
            }
        }
    }

    private static void Corrugated(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        for (int px = 0; px < w; px++)
        {
            Color tone = (px % 4) switch { 0 => r.Light, 1 => r.Base, 2 => r.Shade, _ => r.Base.Shadowed(0.05f) };
            c.Rect(x + px, y, 1, h, tone);
        }

        for (int py = 0; py < h; py += 20)
        {
            c.Rect(x, y + py, w, 1, r.Dark.Mixed(r.Shade, 0.4f));
        }

        for (int i = 0; i < w * h / 90; i++)
        {
            int px = FacadeCanvas.Hash(i, 1, s) % w;
            int py = FacadeCanvas.Hash(i, 2, s) % h;
            int len = 2 + (FacadeCanvas.Hash(i, 3, s) % 5);
            c.Rect(x + px, y + py, 1, len, new Color(0.45f, 0.28f, 0.2f));
        }
    }

    private static void Planks(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        for (int px = 0; px < w; px++)
        {
            int col = px % 5;
            Color tone = col == 0 ? r.Light : col == 4 ? r.Dark.Mixed(r.Shade, 0.5f) : col == 3 ? r.Shade : r.Base;
            c.Rect(x + px, y, 1, h, tone);
        }

        for (int i = 0; i < w * h / 60; i++)
        {
            int px = FacadeCanvas.Hash(i, 4, s) % w;
            int py = FacadeCanvas.Hash(i, 5, s) % h;
            if (px % 5 is > 0 and < 4)
            {
                c.Rect(x + px, y + py, 1, 2 + (i % 3), r.Shade);
            }
        }
    }

    private static void Tile(FacadeCanvas c, int x, int y, int w, int h, Ramp r, int s)
    {
        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                bool grout = px % 6 == 5 || py % 6 == 5;
                int n = FacadeCanvas.Hash(px / 6, py / 6, s) % 5;
                Color tone = grout ? r.Shade : n == 0 ? r.Light : n == 1 ? r.Base.Shadowed(0.06f) : r.Base;
                if (!grout && (px % 6 == 0 || py % 6 == 0))
                {
                    tone = tone.Highlighted(0.1f);
                }

                c.Set(x + px, y + py, tone);
            }
        }
    }
}
