namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the architectural pieces of the manor interior: walls, floor, doors, stairs, fireplace and decor.</summary>
internal static class ManorInteriorRoom
{
    public static readonly Color Mahogany = ManorPalette.Hex(0x5a2f22);
    public static readonly Color MahoganyLight = ManorPalette.Hex(0x84503a);
    public static readonly Color MahoganyDark = ManorPalette.Hex(0x3a1e18);
    public static readonly Color Gold = ManorPalette.Hex(0xc99a42);
    public static readonly Color GoldLight = ManorPalette.Hex(0xf0cc72);
    public static readonly Color GoldDark = ManorPalette.Hex(0x7a5424);

    public static PixelCanvas WallTile(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(32, 96);
        Color paper = ManorPalette.Hex(0x66202e);
        Color motif = ManorPalette.Hex(0x7e2c3c);
        Color motifDark = ManorPalette.Hex(0x4a1622);
        canvas.Rect(0, 0, 32, 96, paper);
        // damask: diamond motifs repeating every 16 px
        for (int py = 9; py < 62; py++)
        {
            for (int px = 0; px < 32; px++)
            {
                int u = px % 16;
                int v = (py - 9) % 16;
                int dx = Math.Abs(u - 8);
                int dy = Math.Abs(v - 8);
                Color pixel = paper;
                if (dx + dy <= 6 && dx + dy >= 5)
                {
                    pixel = motif;
                }
                else if (dx + dy <= 3 && ((dx + dy) % 2 == 1 || (dx == 0 && dy == 0)))
                {
                    pixel = motif.Highlighted(0.08f);
                }
                else if (dx + dy == 4)
                {
                    pixel = motifDark;
                }

                int cu = Math.Abs(u - 0);
                int cv = (v + 8) % 16;
                int ex = Math.Min(u, 16 - u);
                int ey = Math.Abs(cv - 8);
                if (ex + ey <= 2)
                {
                    pixel = motif.Shadowed(0.1f);
                }

                _ = cu;
                canvas.Set(px, py, pixel);
            }
        }

        // soft vertical stripes of age
        for (int px = 0; px < 32; px += 16)
        {
            for (int py = 9; py < 62; py++)
            {
                if (py % 2 == 0)
                {
                    canvas.Set(px, py, canvas.Get(px, py).Shadowed(0.18f));
                }
            }
        }

        // crown molding, tile-able
        canvas.Rect(0, 0, 32, 9, ManorPalette.Hex(0xcdbf9e));
        canvas.Rect(0, 0, 32, 2, ManorPalette.Hex(0xe6dab8));
        canvas.Rect(0, 2, 32, 1, ManorPalette.Hex(0xb3a584));
        for (int px = 0; px < 32; px += 4)
        {
            canvas.Rect(px, 3, 2, 2, ManorPalette.Hex(0xa8997a));
            canvas.Rect(px + 2, 3, 2, 2, ManorPalette.Hex(0xdacdac));
        }

        canvas.Rect(0, 5, 32, 1, ManorPalette.Hex(0x8a7c60));
        canvas.Rect(0, 6, 32, 2, ManorPalette.Hex(0xb8aa88));
        canvas.Rect(0, 8, 32, 1, ManorPalette.Hex(0x4a3a30));
        // ceiling shadow band below the molding
        for (int py = 9; py < 14; py++)
        {
            for (int px = 0; px < 32; px++)
            {
                if ((1f - ((py - 9) / 5f)) > ManorParts.Bayer[((py & 1) * 2) + (px & 1)] * 0.9f)
                {
                    canvas.Put(px, py, canvas.Get(px, py).Mixed(ManorPalette.Outline, 0.4f));
                }
            }
        }

        // chair rail
        canvas.Rect(0, 61, 32, 1, MahoganyDark);
        canvas.Rect(0, 62, 32, 2, MahoganyLight);
        canvas.Rect(0, 62, 32, 1, MahoganyLight.Highlighted(0.2f));
        canvas.Rect(0, 64, 32, 1, Mahogany);
        canvas.Rect(0, 65, 32, 1, MahoganyDark);
        // wainscot panels
        canvas.Rect(0, 66, 32, 30, Mahogany.Shadowed(0.05f));
        for (int i = 0; i < 2; i++)
        {
            int x = i * 16;
            canvas.Rect(x + 2, 69, 12, 20, MahoganyDark);
            canvas.Rect(x + 3, 70, 10, 18, Mahogany);
            canvas.Rect(x + 3, 70, 10, 1, MahoganyLight);
            canvas.Rect(x + 3, 70, 1, 18, MahoganyLight.Shadowed(0.1f));
            canvas.Rect(x + 12, 71, 1, 17, MahoganyDark);
            canvas.Rect(x + 4, 87, 9, 1, MahoganyDark);
            canvas.Rect(x + 5, 72, 6, 14, Mahogany.Highlighted(0.04f));
            for (int k = 0; k < 4; k++)
            {
                canvas.Set(x + 5 + random.RandiRange(0, 5), 73 + (k * 3), Mahogany.Shadowed(0.2f));
            }
        }

        canvas.Rect(0, 66, 32, 1, MahoganyLight.Shadowed(0.2f));
        // baseboard
        canvas.Rect(0, 90, 32, 6, MahoganyDark.Highlighted(0.04f));
        canvas.Rect(0, 90, 32, 1, MahoganyLight.Shadowed(0.1f));
        canvas.Rect(0, 91, 32, 1, Mahogany);
        canvas.Rect(0, 95, 32, 1, MahoganyDark.Shadowed(0.4f));
        return canvas;
    }

    public static PixelCanvas FloorTile(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(32, 32);
        Color[] tones = [ManorPalette.Hex(0x4a2c1e), ManorPalette.Hex(0x573422), ManorPalette.Hex(0x3f2418), ManorPalette.Hex(0x603a26)];
        for (int block = 0; block < 4; block++)
        {
            int bx = (block % 2) * 16;
            int by = (block / 2) * 16;
            bool horizontal = (block == 0 || block == 3);
            for (int strip = 0; strip < 4; strip++)
            {
                Color tone = tones[random.RandiRange(0, 3)];
                int sx = horizontal ? bx : bx + (strip * 4);
                int sy = horizontal ? by + (strip * 4) : by;
                int sw = horizontal ? 16 : 4;
                int sh = horizontal ? 4 : 16;
                canvas.Rect(sx, sy, sw, sh, tone);
                canvas.Rect(sx, sy, sw, 1, tone.Highlighted(0.16f));
                if (!horizontal)
                {
                    canvas.Rect(sx, sy, 1, sh, tone.Highlighted(0.16f));
                }

                canvas.Rect(sx, sy + sh - 1, sw, 1, tone.Shadowed(0.3f));
                canvas.Rect(sx + sw - 1, sy, 1, sh, tone.Shadowed(0.3f));
                for (int i = 0; i < 3; i++)
                {
                    int gx = sx + random.RandiRange(1, sw - 2);
                    int gy = sy + random.RandiRange(1, sh - 2);
                    canvas.Set(gx, gy, tone.Shadowed(0.14f));
                    if (horizontal)
                    {
                        canvas.Set(gx + 1, gy, tone.Shadowed(0.14f));
                    }
                }

                if (random.Randf() < 0.3f)
                {
                    canvas.Set(sx + 1 + random.RandiRange(0, sw - 3), sy + 1, tone.Highlighted(0.3f));
                }
            }
        }

        return canvas;
    }

    public static PixelCanvas DoorInside(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(36, 64);
        ManorMaterials.FillArch(canvas, 0, 0, 36, 64, 12, MahoganyDark);
        // casing
        for (int py = 0; py < 64; py++)
        {
            for (int px = 0; px < 36; px++)
            {
                if (!ManorMaterials.InArch(px, py, 36, 12))
                {
                    continue;
                }

                bool inner = ManorMaterials.InArch(px - 4, py - 4, 28, 9) && px >= 4 && px < 32 && py >= 4;
                if (inner)
                {
                    continue;
                }

                Color tone = MahoganyLight;
                if (px < 2 || py < 2)
                {
                    tone = MahoganyLight.Highlighted(0.2f);
                }
                else if (px > 33)
                {
                    tone = Mahogany.Shadowed(0.3f);
                }

                canvas.Set(px, py, tone);
            }
        }

        // leaf
        for (int py = 4; py < 64; py++)
        {
            for (int px = 4; px < 32; px++)
            {
                if (ManorMaterials.InArch(px - 4, py - 4, 28, 9))
                {
                    canvas.Set(px, py, Mahogany);
                }
            }
        }

        // panels
        canvas.Rect(8, 14, 20, 14, MahoganyDark);
        canvas.Rect(9, 15, 18, 12, Mahogany.Highlighted(0.04f));
        canvas.Rect(9, 15, 18, 1, MahoganyLight);
        canvas.Rect(9, 15, 1, 12, MahoganyLight.Shadowed(0.1f));
        canvas.Rect(10, 20, 16, 1, MahoganyDark.Highlighted(0.05f));
        canvas.Rect(8, 32, 20, 24, MahoganyDark);
        canvas.Rect(9, 33, 18, 22, Mahogany.Highlighted(0.04f));
        canvas.Rect(9, 33, 18, 1, MahoganyLight);
        canvas.Rect(9, 33, 1, 22, MahoganyLight.Shadowed(0.1f));
        canvas.Rect(26, 34, 1, 21, MahoganyDark);
        // arch fan carving
        for (int i = 0; i < 5; i++)
        {
            canvas.Line(18, 12, 8 + (i * 5), 6 + (Math.Abs(i - 2) * 2), MahoganyDark);
        }

        canvas.Ellipse(15, 3, 6, 6, Gold);
        canvas.Set(16, 4, GoldLight);
        canvas.Set(19, 7, GoldDark);
        // handle
        canvas.Rect(25, 36, 3, 3, GoldDark);
        canvas.Rect(25, 36, 3, 1, GoldLight);
        canvas.Rect(24, 37, 1, 1, Gold);
        canvas.Rect(25, 40, 2, 4, Gold);
        for (int px = 2; px < 34; px++)
        {
            canvas.Set(px, 63, ManorPalette.Outline);
        }

        canvas.Rect(0, 60, 36, 4, MahoganyLight.Shadowed(0.1f));
        canvas.Rect(0, 60, 36, 1, MahoganyLight.Highlighted(0.2f));
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas StairsUp(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 96);
        int steps = 12;
        int stepW = 7;
        int stepH = 7;
        // stringer underside panelling
        for (int i = 0; i < steps; i++)
        {
            int x = 6 + (i * stepW);
            int top = 96 - ((i + 1) * stepH) - 6;
            canvas.Rect(x, top, stepW, 96 - top, Mahogany.Shadowed(0.15f));
            canvas.Rect(x, top, stepW, 1, MahoganyLight);
            canvas.Rect(x, top + 1, stepW, 3, ManorPalette.Hex(0x8a2a38));
            canvas.Rect(x, top + 1, stepW, 1, ManorPalette.Hex(0xb04858));
            canvas.Rect(x, top + 4, stepW, 2, MahoganyDark);
            canvas.Rect(x + (stepW - 1), top + 4, 1, 96 - top - 4, MahoganyDark);
            canvas.Set(x, top + 2, GoldLight);
            canvas.Set(x + stepW - 1, top + 2, GoldDark);
        }

        // underside panels in the stair body
        for (int i = 1; i < steps; i++)
        {
            int x = 6 + (i * stepW) + 1;
            int top = 96 - ((i + 1) * stepH) - 6 + 8;
            if (96 - top > 12)
            {
                canvas.Rect(x, top, stepW - 3, 96 - top - 6, MahoganyDark);
                canvas.Rect(x + 1, top + 1, stepW - 5, 96 - top - 8, Mahogany.Shadowed(0.2f));
            }
        }

        canvas.Rect(0, 90, 96, 6, MahoganyDark);
        canvas.Rect(0, 90, 96, 1, MahoganyLight.Shadowed(0.2f));
        // landing at the top
        canvas.Rect(88, 4, 8, 92, Mahogany.Shadowed(0.2f));
        canvas.Rect(88, 4, 8, 2, MahoganyLight);
        // banister
        for (int i = 0; i < steps; i++)
        {
            int x = 6 + (i * stepW) + 3;
            int top = 96 - ((i + 1) * stepH) - 6;
            canvas.Rect(x, top - 16, 2, 16, MahoganyDark);
            canvas.Rect(x, top - 16, 1, 16, MahoganyLight.Shadowed(0.1f));
            canvas.Rect(x - 1, top - 9, 4, 3, Mahogany);
            canvas.Rect(x - 1, top - 9, 1, 3, MahoganyLight);
        }

        canvas.Line(5, 96 - 21 - 6 - 3, 92, 96 - (12 * 7) - 6 - 17, MahoganyDark, 3);
        canvas.Line(5, 96 - 21 - 6 - 4, 92, 96 - (12 * 7) - 6 - 18, MahoganyLight, 1);
        // newels
        foreach ((int x, int top) in new[] { (0, 54), (88, 4) })
        {
            canvas.Rect(x, top, 7, 90 - top, MahoganyDark);
            canvas.Rect(x + 1, top, 5, 90 - top, Mahogany);
            canvas.Rect(x + 1, top, 1, 90 - top, MahoganyLight);
            canvas.Rect(x - 1, top - 2, 9, 3, MahoganyLight);
            canvas.Ellipse(x + 1, top - 6, 5, 5, Gold);
            canvas.Set(x + 2, top - 5, GoldLight);
            canvas.Rect(x - 1, 86, 9, 4, MahoganyLight.Shadowed(0.1f));
        }

        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Fireplace(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(80, 72);
        // chimney breast
        PixelCanvas stone = new(80, 72);
        ManorMaterials.StoneBlocks(stone, 0, 0, 80, 72, ManorPalette.Stone.Shadowed(0.06f), ManorPalette.Mortar, random, 7, 9, 10, 16);
        canvas.Blit(stone, 0, 0);
        // dark firebox with an arch
        ManorMaterials.FillArch(canvas, 16, 28, 48, 44, 12, ManorPalette.Outline);
        ManorMaterials.FillArch(canvas, 18, 30, 44, 42, 11, ManorPalette.Hex(0x120c10));
        for (int py = 30; py < 72; py++)
        {
            for (int px = 18; px < 62; px++)
            {
                if (!ManorMaterials.InArch(px - 18, py - 30, 44, 11))
                {
                    continue;
                }

                float dx = (px - 40) / 22f;
                float dy = (py - 62) / 26f;
                float value = 1f - MathF.Sqrt((dx * dx) + (dy * dy));
                if (value > 0.18f)
                {
                    canvas.Set(px, py, ManorParts.Ramp(ManorParts.LitRamp, value * 0.9f, px, py).Shadowed(0.1f));
                }
            }
        }

        // flames
        int[] heights = [10, 16, 22, 14, 20, 12, 8];
        for (int i = 0; i < heights.Length; i++)
        {
            int x = 24 + (i * 5);
            int h = heights[i] + random.RandiRange(0, 3);
            for (int py = 0; py < h; py++)
            {
                float t = py / (float)h;
                int half = (int)MathF.Round(3f * MathF.Sin((1f - t) * MathF.PI * 0.5f) + 0.5f);
                canvas.Rect(x - half + 2, 64 - py, (half * 2) + 1, 1, ManorPalette.GlowWarm);
                canvas.Rect(x - Math.Max(0, half - 1) + 2, 64 - py, Math.Max(1, (half * 2) - 1), 1, t < 0.55f ? ManorPalette.Glow : ManorPalette.GlowWarm);
                if (t < 0.4f)
                {
                    canvas.Rect(x + 1, 64 - py, 3, 1, ManorPalette.Hex(0xfff1b8));
                }
            }
        }

        // logs
        canvas.Rect(22, 64, 36, 6, ManorPalette.Outline);
        canvas.Rect(23, 65, 34, 4, ManorPalette.Hex(0x4a2a1c));
        canvas.Rect(23, 65, 34, 1, ManorPalette.Hex(0xc05a2a));
        canvas.Ellipse(21, 63, 7, 7, ManorPalette.Hex(0x6a4028));
        canvas.Ellipse(23, 65, 3, 3, ManorPalette.Hex(0xc8a070));
        canvas.Ellipse(52, 63, 7, 7, ManorPalette.Hex(0x6a4028));
        canvas.Set(54, 66, ManorPalette.Hex(0xc8a070));
        canvas.Rect(30, 66, 18, 2, ManorPalette.Hex(0xe0602a));
        for (int i = 0; i < 12; i++)
        {
            canvas.Set(random.RandiRange(22, 56), random.RandiRange(34, 60), ManorPalette.Glow);
        }

        // stone arch voussoirs
        for (int i = 0; i < 9; i++)
        {
            float angle = MathF.PI * i / 8f;
            int px = 40 - (int)(MathF.Cos(angle) * 26f);
            int py = 40 - (int)(MathF.Sin(angle) * 14f) + 2;
            canvas.Rect(px - 1, py - 2, 3, 3, ManorPalette.StoneLight);
            canvas.Set(px, py, ManorPalette.StoneLight.Highlighted(0.3f));
        }

        // mantel
        canvas.Rect(2, 18, 76, 8, ManorPalette.Outline);
        canvas.Rect(3, 19, 74, 3, MahoganyLight);
        canvas.Rect(3, 19, 74, 1, MahoganyLight.Highlighted(0.3f));
        canvas.Rect(3, 22, 74, 3, Mahogany);
        canvas.Rect(3, 24, 74, 1, MahoganyDark);
        for (int px = 6; px < 74; px += 6)
        {
            canvas.Rect(px, 22, 2, 2, MahoganyDark);
        }

        canvas.Rect(0, 12, 80, 7, ManorPalette.Outline);
        canvas.Rect(1, 13, 78, 5, MahoganyLight.Shadowed(0.1f));
        canvas.Rect(1, 13, 78, 1, MahoganyLight.Highlighted(0.2f));
        canvas.Rect(0, 8, 80, 1, ManorPalette.Outline.WithAlpha(0f));
        // mantel items: candlesticks and a small clock
        foreach (int x in new[] { 12, 66 })
        {
            canvas.Rect(x, 2, 2, 10, ManorPalette.Hex(0xe0d4b0));
            canvas.Rect(x - 2, 11, 6, 2, Gold);
            canvas.Set(x, 0, ManorPalette.Glow);
            canvas.Set(x, 1, ManorPalette.GlowWarm);
        }

        canvas.Rect(34, 2, 12, 10, ManorPalette.Outline);
        canvas.Rect(35, 3, 10, 9, Gold);
        canvas.Ellipse(36, 4, 8, 7, ManorPalette.Hex(0xe6dab4));
        canvas.Set(40, 7, ManorPalette.WoodDeep);
        canvas.Set(41, 6, ManorPalette.WoodDeep);
        // hearth slab
        canvas.Rect(8, 70, 64, 2, ManorPalette.StoneLight);
        canvas.Rect(8, 70, 64, 1, ManorPalette.StoneLight.Highlighted(0.3f));
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Chandelier(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(64, 40);
        Color brass = Gold;
        canvas.Rect(31, 0, 2, 10, ManorPalette.IronDark);
        for (int py = 1; py < 10; py += 2)
        {
            canvas.Set(31, py, ManorPalette.IronLight);
        }

        canvas.Rect(29, 8, 6, 3, brass);
        canvas.Rect(29, 8, 6, 1, GoldLight);
        // arms
        for (int side = -1; side <= 1; side += 2)
        {
            for (int arm = 0; arm < 3; arm++)
            {
                int reach = 8 + (arm * 10);
                int endX = 32 + (side * reach);
                int endY = 20 - (arm == 2 ? 2 : (arm == 1 ? 0 : -2));
                canvas.Line(32, 12, endX, endY + 4, brass.Shadowed(0.1f));
                canvas.Line(32, 11, endX, endY + 3, brass.Highlighted(0.1f));
                // candle cup, candle and flame
                canvas.Rect(endX - 2, endY + 3, 5, 2, GoldDark);
                canvas.Rect(endX - 1, endY - 2, 3, 5, ManorPalette.Hex(0xe8dcb8));
                canvas.Rect(endX - 1, endY - 2, 1, 5, Colors.White.Darkened(0.05f));
                canvas.Set(endX, endY - 3, ManorPalette.Hex(0xfff1b8));
                canvas.Set(endX, endY - 4, ManorPalette.Glow);
                canvas.Set(endX, endY - 5, ManorPalette.GlowWarm);
                canvas.Set(endX - 1, endY - 3, ManorPalette.GlowWarm.WithAlpha(0.6f));
                canvas.Set(endX + 1, endY - 3, ManorPalette.GlowWarm.WithAlpha(0.6f));
                // crystal drop
                canvas.Rect(endX, endY + 5, 1, 2 + random.RandiRange(0, 3), ManorPalette.Hex(0xcfe4ff));
                canvas.Set(endX, endY + 8 + random.RandiRange(0, 3), ManorPalette.Hex(0xffffff));
            }
        }

        canvas.Rect(32 - 4, 11, 9, 8, brass.Shadowed(0.1f));
        canvas.Rect(32 - 4, 11, 9, 1, GoldLight);
        canvas.Rect(32 - 3, 19, 7, 3, GoldDark);
        canvas.Rect(31, 22, 3, 8, ManorPalette.Hex(0xcfe4ff));
        canvas.Rect(31, 30, 3, 3, Colors.White);
        for (int i = 0; i < 9; i++)
        {
            canvas.Set(32 - 12 + (i * 3), 22 + (i % 3), ManorPalette.Hex(0xb0c8e8));
        }

        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Painting(int kind, RandomNumberGenerator random)
    {
        bool landscape = kind >= 2;
        PixelCanvas canvas = landscape ? new PixelCanvas(40, 28) : new PixelCanvas(24, 32);
        int w = canvas.Width;
        int h = canvas.Height;
        // gilded frame
        canvas.Rect(0, 0, w, h, GoldDark);
        canvas.Rect(0, 0, w, 2, GoldLight);
        canvas.Rect(0, 0, 2, h, Gold);
        canvas.Rect(w - 2, 2, 2, h - 2, GoldDark.Shadowed(0.2f));
        canvas.Rect(2, h - 2, w - 2, 2, GoldDark.Shadowed(0.2f));
        for (int i = 0; i < Math.Max(w, h); i += 3)
        {
            if (i < w - 2)
            {
                canvas.Set(i + 1, 1, Gold.Highlighted(0.4f));
            }

            if (i < h - 2)
            {
                canvas.Set(1, i + 1, GoldLight);
            }
        }

        canvas.Rect(3, 3, w - 6, h - 6, MahoganyDark);
        int ix = 4;
        int iy = 4;
        int iw = w - 8;
        int ih = h - 8;
        switch (kind)
        {
            case 0:
                Portrait(canvas, ix, iy, iw, ih, ManorPalette.Hex(0x2a3a30), ManorPalette.Hex(0x26202a), ManorPalette.Hex(0xc8a080), ManorPalette.Hex(0x7a7a7a), false);
                break;
            case 1:
                Portrait(canvas, ix, iy, iw, ih, ManorPalette.Hex(0x4a3028), ManorPalette.Hex(0x6a2a40), ManorPalette.Hex(0xd4b090), ManorPalette.Hex(0x3a2418), true);
                break;
            case 2:
                // hills at dusk
                for (int py = 0; py < ih; py++)
                {
                    for (int px = 0; px < iw; px++)
                    {
                        float sky = py / (float)ih;
                        Color color = ManorPalette.Hex(0x4a5a8a).Mixed(ManorPalette.Hex(0xe0a060), sky * 1.4f);
                        float hill1 = (ih * 0.55f) + (MathF.Sin(px * 0.25f) * 3f);
                        float hill2 = (ih * 0.75f) + (MathF.Sin((px * 0.18f) + 2f) * 2.5f);
                        if (py > hill2)
                        {
                            color = ManorPalette.Hex(0x2a4a2e);
                        }
                        else if (py > hill1)
                        {
                            color = ManorPalette.Hex(0x3a5a3a).Mixed(ManorPalette.Hex(0x5a6a50), (py - hill1) / 10f);
                        }

                        canvas.Set(ix + px, iy + py, color);
                    }
                }

                canvas.Ellipse(ix + 26, iy + 4, 4, 4, ManorPalette.Hex(0xfff0b0));
                canvas.Rect(ix + 10, iy + 12, 2, 5, ManorPalette.Hex(0x1a2a1e));
                canvas.Rect(ix + 8, iy + 8, 6, 5, ManorPalette.Hex(0x1e3a26));
                break;
            default:
                // ship on a stormy sea
                for (int py = 0; py < ih; py++)
                {
                    for (int px = 0; px < iw; px++)
                    {
                        Color color = py < ih * 0.55f ? ManorPalette.Hex(0x5a6a7a).Mixed(ManorPalette.Hex(0xa0988a), py / (ih * 0.55f)) : ManorPalette.Hex(0x1e3448).Mixed(ManorPalette.Hex(0x3a5a70), ((px + (py * 3)) % 7) / 7f);
                        if (py > ih * 0.55f && (px + (py * 2)) % 9 == 0)
                        {
                            color = ManorPalette.Hex(0x8aa4b4);
                        }

                        canvas.Set(ix + px, iy + py, color);
                    }
                }

                canvas.Rect(ix + 12, iy + 14, 14, 4, ManorPalette.Hex(0x3a2418));
                canvas.Rect(ix + 18, iy + 4, 1, 10, ManorPalette.Hex(0x2a1a14));
                canvas.Polygon([new(ix + 19, iy + 4), new(ix + 25, iy + 12), new(ix + 19, iy + 12)], ManorPalette.Hex(0xe0d4b4));
                canvas.Polygon([new(ix + 17, iy + 6), new(ix + 17, iy + 12), new(ix + 12, iy + 12)], ManorPalette.Hex(0xc0b494));
                break;
        }

        // varnish glint
        canvas.Set(5, 5, ManorPalette.Hex(0xffffff).WithAlpha(0.5f));
        canvas.Set(6, 5, ManorPalette.Hex(0xffffff).WithAlpha(0.3f));
        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Rug(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 20);
        Color red = ManorPalette.Hex(0x7a2434);
        Color dark = ManorPalette.Hex(0x4a1624);
        Color cream = ManorPalette.Hex(0xc8b48a);
        Color navy = ManorPalette.Hex(0x2a3050);
        // squashed perspective: the far edge is slightly narrower
        for (int py = 1; py < 17; py++)
        {
            int inset = (16 - py) / 4;
            for (int px = 4 + inset; px < 92 - inset; px++)
            {
                canvas.Set(px, py, red);
            }
        }

        for (int py = 3; py < 15; py++)
        {
            int inset = (16 - py) / 4;
            for (int px = 9 + inset; px < 87 - inset; px++)
            {
                canvas.Set(px, py, navy);
            }
        }

        for (int px = 6; px < 90; px++)
        {
            int inset = 3;
            int top = 2;
            canvas.Set(px, top + 0, cream.Shadowed(0.1f));
            canvas.Set(px, 15, cream.Shadowed(0.25f));
            _ = inset;
        }

        // center medallion and diamond runs
        for (int i = 0; i < 4; i++)
        {
            int cx = 18 + (i * 20);
            canvas.Polygon([new(cx, 4), new(cx + 6, 9), new(cx, 14), new(cx - 6, 9)], i % 2 == 0 ? red : dark);
            canvas.Polygon([new(cx, 6), new(cx + 3, 9), new(cx, 12), new(cx - 3, 9)], cream);
            canvas.Set(cx, 9, red);
        }

        for (int px = 10; px < 86; px += 4)
        {
            canvas.Set(px, 3, ManorPalette.Hex(0xd0a040));
            canvas.Set(px + 2, 14, ManorPalette.Hex(0xd0a040));
        }

        // fringe
        for (int py = 3; py < 15; py += 2)
        {
            canvas.Set(2, py, cream);
            canvas.Set(3, py, cream.Shadowed(0.15f));
            canvas.Set(93, py, cream.Shadowed(0.15f));
            canvas.Set(92, py, cream);
        }

        for (int px = 4; px < 92; px++)
        {
            canvas.Set(px, 17, ManorPalette.Outline.WithAlpha(0.35f));
        }

        for (int i = 0; i < 40; i++)
        {
            int px = random.RandiRange(8, 87);
            int py = random.RandiRange(3, 14);
            canvas.Set(px, py, canvas.Get(px, py).Shadowed(0.1f));
        }

        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    private static void Portrait(PixelCanvas canvas, int x, int y, int w, int h, Color background, Color clothes, Color skin, Color hair, bool woman)
    {
        canvas.Rect(x, y, w, h, background);
        for (int py = 0; py < h; py += 2)
        {
            canvas.Rect(x, y + py, w, 1, background.Shadowed(0.1f));
        }

        int cx = x + (w / 2);
        canvas.Polygon([new(cx - 8, y + h), new(cx - 6, y + 16), new(cx + 6, y + 16), new(cx + 8, y + h)], clothes);
        canvas.Rect(cx - 3, y + 15, 6, 3, skin.Shadowed(0.1f));
        if (woman)
        {
            canvas.Ellipse(cx - 6, y + 4, 12, 13, hair);
            canvas.Rect(cx - 7, y + 10, 3, 9, hair);
            canvas.Rect(cx + 4, y + 10, 3, 9, hair);
            canvas.Rect(cx - 2, y + 17, 4, 2, ManorPalette.Hex(0xe6dab4));
        }
        else
        {
            canvas.Rect(cx - 5, y + 16, 10, 2, ManorPalette.Hex(0xe6dab4));
        }

        canvas.Ellipse(cx - 4, y + 6, 8, 10, skin);
        canvas.Rect(cx - 4, y + 6, 8, 3, hair);
        canvas.Rect(cx - 3, y + 11, 2, 1, ManorPalette.Hex(0x2a1a14));
        canvas.Rect(cx + 1, y + 11, 2, 1, ManorPalette.Hex(0x2a1a14));
        canvas.Set(cx, y + 13, skin.Shadowed(0.25f));
        canvas.Rect(cx - 1, y + 15, 3, 1, ManorPalette.Hex(0x8a4a42));
        canvas.Rect(cx - 4, y + 6, 1, 8, skin.Highlighted(0.2f));
        canvas.Rect(cx + 3, y + 8, 1, 6, skin.Shadowed(0.2f));
        canvas.Rect(cx - 1, y + 20, 2, 2, Gold);
    }
}
