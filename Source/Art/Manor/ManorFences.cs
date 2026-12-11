namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the perimeter fence segments and the gates in their different states.</summary>
internal static partial class ManorFences
{
    private static readonly int fenceHeight = 52;

    public static PixelCanvas Segment(int level, RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(32, fenceHeight);
        if (level == 2)
        {
            WallLevel(canvas, random);
            return canvas;
        }

        // low stone kerb
        Kerb(canvas, 0, 32, 44, fenceHeight - 44, random);
        int bars = 8;
        int topY = level == 0 ? 6 : 14;
        for (int i = 0; i < bars; i++)
        {
            int x = (i * 4) + 1;
            Bar(canvas, x, topY, 44 - topY, level == 0);
        }

        Rail(canvas, 0, 32, 14 + (level == 0 ? 0 : 6));
        Rail(canvas, 0, 32, 36);
        for (int i = 0; i < 4; i++)
        {
            int x = (i * 8) + 1;
            canvas.Rect(x + 2, 22 + (level == 0 ? 0 : 3), 4, 1, ManorPalette.Iron);
            canvas.Rect(x + 1, 23 + (level == 0 ? 0 : 3), 1, 3, ManorPalette.Iron);
            canvas.Rect(x + 6, 23 + (level == 0 ? 0 : 3), 1, 3, ManorPalette.IronDark);
            canvas.Rect(x + 2, 26 + (level == 0 ? 0 : 3), 4, 1, ManorPalette.IronDark);
        }

        if (level == 1)
        {
            BarbedWire(canvas, 0, 8, random);
            BarbedWire(canvas, 0, 3, random);
            for (int i = 0; i < bars; i++)
            {
                int x = (i * 4) + 1;
                canvas.Rect(x - 1, 9, 4, 1, ManorPalette.IronDark);
            }
        }

        // rust streaks
        for (int i = 0; i < 10; i++)
        {
            int px = (random.RandiRange(0, 7) * 4) + 1;
            int py = random.RandiRange(10, 38);
            canvas.Set(px, py, ManorPalette.Hex(0x8a4a2a));
        }

        return canvas;
    }

    public static PixelCanvas GateClosed(int level, RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 64);
        PaintLeaf(canvas, 0, 48, level, random, false);
        PaintLeaf(canvas, 48, 48, level, random, true);
        // center lock plate
        canvas.Rect(44, 30, 8, 12, ManorPalette.Outline);
        canvas.Rect(45, 31, 6, 10, ManorPalette.Iron);
        canvas.Rect(45, 31, 6, 1, ManorPalette.IronLight);
        canvas.Rect(47, 34, 2, 3, ManorPalette.Brass);
        canvas.Rect(47, 37, 2, 2, ManorPalette.BrassDark);
        if (level >= 1)
        {
            canvas.Rect(40, 26, 16, 3, ManorPalette.Outline);
            canvas.Rect(41, 27, 14, 1, ManorPalette.IronLight);
            canvas.Rect(41, 28, 14, 1, ManorPalette.IronDark);
        }

        if (level == 2)
        {
            // heavy timber crossbar through brackets
            canvas.Rect(2, 30, 92, 6, ManorPalette.Outline);
            ManorMaterials.Planks(canvas, 3, 31, 90, 4, ManorPalette.Wood, random, 4);
            canvas.Rect(3, 31, 90, 1, ManorPalette.WoodLight);
            foreach (int x in new[] { 10, 38, 58, 86 })
            {
                canvas.Rect(x - 2, 28, 5, 10, ManorPalette.Outline);
                canvas.Rect(x - 1, 29, 3, 8, ManorPalette.Iron);
                canvas.Rect(x - 1, 29, 3, 1, ManorPalette.IronLight);
                canvas.Set(x, 33, ManorPalette.Brass);
            }
        }

        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas GateOpen(int level, RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 64);
        PixelCanvas leaf = new(48, 64);
        PaintLeaf(leaf, 0, 48, level, random, false);
        // foreshorten each leaf toward the side it hinges from, seen almost edge on
        PixelCanvas narrow = new(14, 64);
        for (int px = 0; px < 14; px++)
        {
            int source = (int)(px * 48f / 14f);
            for (int py = 0; py < 64; py++)
            {
                Color color = leaf.Get(source, py);
                if (color.A > 0f)
                {
                    int cut = (int)((px / 14f) * 5f);
                    if (py >= cut)
                    {
                        narrow.Set(px, py, color);
                    }
                }
            }
        }

        for (int py = 0; py < 64; py++)
        {
            narrow.Set(13, py, narrow.Get(13, py).A > 0f ? ManorPalette.IronDark : narrow.Get(13, py));
        }

        canvas.Blit(narrow, 0, 0);
        canvas.Blit(narrow, 82, 0, true);
        canvas.Outline(ManorPalette.Outline);
        // hinge pins
        foreach (int x in new[] { 1, 94 })
        {
            canvas.Rect(x, 12, 1, 4, ManorPalette.IronLight);
            canvas.Rect(x, 44, 1, 4, ManorPalette.IronLight);
        }

        // scuffs on the ground where the leaves swung
        for (int i = 0; i < 18; i++)
        {
            int px = random.RandiRange(18, 78);
            canvas.Set(px, 63, ManorPalette.Hex(0x6a5a48).WithAlpha(0.5f));
        }

        return canvas;
    }

    public static PixelCanvas GateBroken(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 64);
        Color iron = ManorPalette.Iron;
        // left leaf hanging from its lower hinge, bent
        canvas.Rect(0, 8, 3, 56, iron);
        canvas.Rect(0, 8, 1, 56, ManorPalette.IronLight);
        for (int i = 0; i < 5; i++)
        {
            int x0 = 4 + (i * 4);
            canvas.Line(x0, 63, x0 + 6 + i, 14 + (i * 3), iron, 2);
            canvas.Line(x0 + 7 + i, 14 + (i * 3), x0 + 10 + i, 10 + (i * 5), iron, 1);
        }

        canvas.Line(3, 54, 30, 48, ManorPalette.IronDark, 2);
        canvas.Line(5, 40, 32, 24, ManorPalette.Iron.Shadowed(0.1f), 2);
        // right leaf collapsed flat toward the ground, bars skewed
        for (int i = 0; i < 9; i++)
        {
            int x0 = 40 + (i * 6);
            canvas.Line(x0, 63, x0 + 14, 54 - ((i % 3) * 2), iron.Shadowed(0.1f), 2);
        }

        canvas.Line(40, 61, 94, 62, ManorPalette.IronDark, 2);
        canvas.Line(46, 56, 90, 58, ManorPalette.Iron, 2);
        canvas.Rect(92, 20, 4, 44, iron);
        canvas.Rect(92, 20, 1, 44, ManorPalette.IronLight);
        // snapped bars, planks and debris
        for (int i = 0; i < 9; i++)
        {
            int px = random.RandiRange(26, 88);
            int py = random.RandiRange(56, 62);
            canvas.Line(px, py, px + random.RandiRange(4, 9), py + random.RandiRange(-2, 1), iron.Highlighted(0.1f), 1);
        }

        canvas.Line(24, 62, 46, 46, ManorPalette.WoodDark, 3);
        canvas.Line(24, 61, 46, 45, ManorPalette.Wood, 1);
        for (int i = 0; i < 10; i++)
        {
            canvas.Set(random.RandiRange(10, 90), random.RandiRange(58, 63), ManorPalette.Hex(0x8a4a2a));
        }

        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    private static void Kerb(PixelCanvas canvas, int x, int y, int h, int w, RandomNumberGenerator random)
    {
        _ = y;
        _ = x;
        PixelCanvas stone = new(32, w);
        ManorMaterials.StoneBlocks(stone, 0, 0, 32, w, ManorPalette.StoneDark.Highlighted(0.1f), ManorPalette.StoneDeep, random, 4, 4, 10, 16, 0.08f);
        canvas.Blit(stone, 0, h);
        canvas.Rect(0, h, 32, 1, ManorPalette.Stone.Highlighted(0.15f));
        canvas.Rect(0, h - 1, 32, 1, ManorPalette.Outline);
    }

    private static void Bar(PixelCanvas canvas, int x, int top, int h, bool plainSpear)
    {
        canvas.Rect(x, top + 5, 2, h - 5, ManorPalette.Iron);
        canvas.Rect(x, top + 5, 1, h - 5, ManorPalette.IronLight);
        canvas.Rect(x + 1, top + 5, 1, h - 5, ManorPalette.IronDark);
        // spear head
        canvas.Rect(x, top + 2, 2, 3, ManorPalette.Iron);
        canvas.Rect(x - 1, top + 3, 4, 1, ManorPalette.IronDark);
        canvas.Set(x - 1, top + 3, ManorPalette.IronLight);
        canvas.Rect(x, top, 2, 2, plainSpear ? ManorPalette.IronLight : ManorPalette.Hex(0x9a9ab0));
        canvas.Set(x, top - 0, ManorPalette.Hex(0xc0c0d4));
        canvas.Set(x - 1, top + 4, ManorPalette.Outline);
        canvas.Set(x + 2, top + 4, ManorPalette.Outline);
    }

    private static void Rail(PixelCanvas canvas, int x, int w, int y)
    {
        canvas.Rect(x, y, w, 3, ManorPalette.Iron);
        canvas.Rect(x, y, w, 1, ManorPalette.IronLight);
        canvas.Rect(x, y + 2, w, 1, ManorPalette.IronDark);
    }

    private static void BarbedWire(PixelCanvas canvas, int x, int y, RandomNumberGenerator random)
    {
        _ = random;
        for (int px = x; px < x + 32; px++)
        {
            int py = y + (int)MathF.Round(MathF.Sin(px * MathF.PI * 2f / 8f) * 1.6f);
            canvas.Set(px, py, ManorPalette.Hex(0x9a9ab0));
            canvas.Set(px, py + 1, ManorPalette.IronDark);
            if (px % 4 == 2)
            {
                canvas.Set(px, py - 1, ManorPalette.Hex(0xc0c0d4));
                canvas.Set(px, py + 2, ManorPalette.Hex(0xc0c0d4));
                canvas.Set(px - 1, py - 1, ManorPalette.IronLight);
                canvas.Set(px + 1, py + 2, ManorPalette.IronLight);
            }
        }
    }

    private static void WallLevel(PixelCanvas canvas, RandomNumberGenerator random)
    {
        // stone base
        PixelCanvas stone = new(32, 26);
        ManorMaterials.StoneBlocks(stone, 0, 0, 32, 26, ManorPalette.Stone, ManorPalette.Mortar, random, 6, 8, 10, 16);
        canvas.Blit(stone, 0, 26);
        canvas.Rect(0, 26, 32, 1, ManorPalette.StoneLight);
        // planks lashed across the middle
        canvas.Rect(0, 13, 32, 14, ManorPalette.Outline);
        for (int i = 0; i < 8; i++)
        {
            int x = i * 4;
            Color tone = ManorPalette.Vary(ManorPalette.Wood, random, 0.12f);
            canvas.Rect(x, 14, 4, 12, tone);
            canvas.Rect(x, 14, 1, 12, tone.Highlighted(0.18f));
            canvas.Rect(x + 3, 14, 1, 12, tone.Shadowed(0.35f));
            canvas.Set(x + 1, 17 + (i % 3) * 2, tone.Shadowed(0.3f));
            canvas.Set(x + 2, 20 + (i % 2) * 2, tone.Shadowed(0.3f));
        }

        canvas.Line(0, 14, 31, 25, ManorPalette.WoodDark, 3);
        canvas.Line(0, 25, 31, 14, ManorPalette.WoodDark, 3);
        canvas.Line(0, 13, 31, 24, ManorPalette.WoodLight, 1);
        canvas.Line(0, 24, 31, 13, ManorPalette.WoodLight, 1);
        foreach (int x in new[] { 1, 15, 30 })
        {
            canvas.Set(x, 14, ManorPalette.Iron);
            canvas.Set(x, 25, ManorPalette.Iron);
        }

        // sandbags on top
        for (int row = 0; row < 2; row++)
        {
            int offset = row == 0 ? 0 : 4;
            for (int i = -1; i < 4; i++)
            {
                int bx = (i * 8) + offset;
                int by = 1 + (row * 6);
                Color bag = ManorPalette.Vary(ManorPalette.Hex(0xa89868), random, 0.08f);
                for (int py = 0; py < 7; py++)
                {
                    for (int px = 0; px < 9; px++)
                    {
                        float nx = (px - 4f) / 4.5f;
                        float ny = (py - 3f) / 3.5f;
                        if ((nx * nx) + (ny * ny) <= 1.1f)
                        {
                            Color tone = bag;
                            if (py < 2)
                            {
                                tone = bag.Highlighted(0.2f);
                            }
                            else if (py > 4)
                            {
                                tone = bag.Shadowed(0.25f);
                            }

                            canvas.Set(((bx + px) % 32 + 32) % 32, by + py, tone);
                        }
                    }
                }

                canvas.Set(((bx + 4) % 32 + 32) % 32, by + 3, bag.Shadowed(0.3f));
                canvas.Set(((bx + 3) % 32 + 32) % 32, by + 3, bag.Shadowed(0.15f));
                canvas.Set(((bx + 6) % 32 + 32) % 32, by + 2, bag.Highlighted(0.3f));
            }
        }

        canvas.Rect(0, 0, 32, 1, ManorPalette.Outline.WithAlpha(0f));
        // outline top and the seam of the lower edge of bags
        for (int px = 0; px < 32; px++)
        {
            if (canvas.Get(px, 0).A > 0.5f)
            {
                canvas.Set(px, 0, canvas.Get(px, 0).Shadowed(0.35f));
            }
        }
    }

    private static void PaintLeaf(PixelCanvas canvas, int x, int w, int level, RandomNumberGenerator random, bool mirror)
    {
        int rim = mirror ? x + w - 3 : x;
        if (level == 2)
        {
            // fortified: thick planks with iron bands, studs and spikes
            PixelCanvas planks = new(w, 54);
            ManorMaterials.Planks(planks, 0, 0, w, 54, ManorPalette.Hex(0x4a3226), random, 6);
            canvas.Blit(planks, x, 10);
            canvas.Rect(x, 10, w, 1, ManorPalette.Outline);
            foreach (int y in new[] { 14, 36, 56 })
            {
                canvas.Rect(x, y, w, 5, ManorPalette.Outline);
                canvas.Rect(x, y + 1, w, 3, ManorPalette.Iron);
                canvas.Rect(x, y + 1, w, 1, ManorPalette.IronLight);
                for (int sx = x + 3; sx < x + w - 2; sx += 6)
                {
                    canvas.Set(sx, y + 2, ManorPalette.IronLight.Highlighted(0.2f));
                    canvas.Set(sx, y + 3, ManorPalette.IronDark);
                }
            }

            canvas.Line(x + 2, 20, x + w - 3, 56, ManorPalette.IronDark, 3);
            canvas.Line(x + 2, 19, x + w - 3, 55, ManorPalette.IronLight, 1);
            for (int i = 0; i < 8; i++)
            {
                int sx = x + 2 + (i * 6);
                if (sx + 3 > x + w)
                {
                    break;
                }

                canvas.Rect(sx, 3, 3, 8, ManorPalette.Iron);
                canvas.Rect(sx, 3, 1, 8, ManorPalette.IronLight);
                canvas.Rect(sx + 1, 0, 1, 3, ManorPalette.Hex(0xb0b0c4));
                canvas.Rect(sx - 1, 9, 5, 2, ManorPalette.IronDark);
            }

            // sandbag mounted lookout slit
            canvas.Rect(x + (w / 2) - 5, 22, 10, 4, ManorPalette.Outline);
            canvas.Rect(x + (w / 2) - 4, 23, 8, 2, ManorPalette.Hex(0x0e0c12));
            canvas.Rect(rim, 10, 3, 54, ManorPalette.Iron);
            canvas.Rect(rim, 10, 1, 54, ManorPalette.IronLight);
            canvas.Rect(rim + 2, 10, 1, 54, ManorPalette.IronDark);
            return;
        }

        // bars
        int count = (w - 6) / 5;
        int top = level == 0 ? 6 : 8;
        for (int i = 0; i < count; i++)
        {
            int bx = x + 4 + (i * 5);
            if (mirror)
            {
                bx = x + (w - 6) - (i * 5) - 1;
            }

            int bt = top + ArchDrop(mirror ? (w - 1) - (bx - x) : bx - x, w);
            canvas.Rect(bx, bt + 4, 2, 60 - bt - 4, ManorPalette.Iron);
            canvas.Rect(bx, bt + 4, 1, 60 - bt - 4, ManorPalette.IronLight);
            canvas.Rect(bx + 1, bt + 4, 1, 60 - bt - 4, ManorPalette.IronDark);
            canvas.Rect(bx, bt, 2, 4, ManorPalette.Hex(0x9a9ab0));
            canvas.Rect(bx - 1, bt + 3, 4, 1, ManorPalette.IronDark);
            canvas.Set(bx, bt, ManorPalette.Hex(0xc0c0d4));
            if (i % 2 == 0)
            {
                canvas.Rect(bx, bt - 3, 2, 3, ManorPalette.Iron);
                canvas.Set(bx, bt - 3, ManorPalette.IronLight);
            }
        }

        // rails
        foreach (int y in new[] { 20, 44, 58 })
        {
            int h = y == 58 ? 5 : 3;
            canvas.Rect(x, y, w, h, ManorPalette.Iron);
            canvas.Rect(x, y, w, 1, ManorPalette.IronLight);
            canvas.Rect(x, y + h - 1, w, 1, ManorPalette.IronDark);
        }

        // scroll decoration between the upper rails
        for (int i = 0; i < count - 1; i++)
        {
            int bx = x + 5 + (i * 5) + (mirror ? 0 : 0);
            if (i % 2 == 0)
            {
                canvas.Ellipse(bx + 2, 25, 6, 6, ManorPalette.Iron);
                canvas.Rect(bx + 4, 27, 2, 2, ManorPalette.IronDeepGap);
                canvas.Set(bx + 3, 26, ManorPalette.IronLight);
                canvas.Set(bx + 6, 29, ManorPalette.IronDark);
            }
        }

        canvas.Rect(rim, 6, 3, 58, ManorPalette.Iron);
        canvas.Rect(rim, 6, 1, 58, ManorPalette.IronLight);
        canvas.Rect(rim + 2, 6, 1, 58, ManorPalette.IronDark);
        canvas.Rect(rim - 1, 4, 5, 3, ManorPalette.IronLight);
        canvas.Rect(rim, 2, 3, 2, ManorPalette.Hex(0xb0a060));
        if (level == 1)
        {
            // riveted steel sheet over the lower half
            canvas.Rect(x, 36, w, 28, ManorPalette.Outline);
            canvas.Rect(x + 1, 37, w - 2, 26, ManorPalette.Hex(0x585a70));
            canvas.Rect(x + 1, 37, w - 2, 2, ManorPalette.Hex(0x7a7c94));
            canvas.Rect(x + 1, 61, w - 2, 2, ManorPalette.Hex(0x3a3c4e));
            for (int sy = 40; sy < 62; sy += 7)
            {
                for (int sx = x + 4; sx < x + w - 2; sx += 7)
                {
                    canvas.Set(sx, sy, ManorPalette.Hex(0x9a9cb4));
                    canvas.Set(sx + 1, sy + 1, ManorPalette.Hex(0x2a2c3a));
                }
            }

            canvas.Line(x + 2, 62, x + w - 3, 38, ManorPalette.Hex(0x45475c), 1);
            canvas.Rect(x + 1, 49, w - 2, 1, ManorPalette.Hex(0x45475c));
            ManorMaterials.Weather(canvas, x + 1, 38, w - 2, 24, random, 6, ManorPalette.Hex(0x8a4a2a));
        }
    }

    private static int ArchDrop(int localX, int w)
    {
        float t = (localX / (float)w);
        return (int)MathF.Round((1f - t) * 10f);
    }
}
