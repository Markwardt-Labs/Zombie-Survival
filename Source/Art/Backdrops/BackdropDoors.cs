namespace Markwardt.ZombieSurvival;

/// <summary>Paints the front wall strip of a room and the doors set into the front and side walls.</summary>
internal static class BackdropDoors
{
    private static readonly Color PlasterTop = BackdropPalette.Hex(0x8a8298);
    private static readonly Color PlasterCap = BackdropPalette.Hex(0x3c3646);
    private static readonly Color PlasterFace = BackdropPalette.Hex(0x4a4458);

    public static PixelCanvas Strip(int seed)
    {
        RandomNumberGenerator r = BackdropPalette.Random(seed, 53);
        PixelCanvas c = new(32, 14);
        StripInto(c, 0, 32, r);
        return c;
    }

    private static void StripInto(PixelCanvas c, int x0, int width, RandomNumberGenerator? r)
    {
        for (int x = x0; x < x0 + width; x++)
        {
            int col = ((x % 32) + 32) % 32;
            // The cap seen from above: ink edge, lit top edge, dark plaster surface and a lit front lip.
            c.Put(x, 0, BackdropPalette.Ink);
            c.Put(x, 1, PlasterTop);
            c.Put(x, 2, PlasterCap.Highlighted(0.12f));
            c.Put(x, 3, PlasterCap);
            c.Put(x, 4, PlasterCap.Shadowed(0.12f));
            c.Put(x, 5, PlasterTop.Shadowed(0.22f));
            // The wall face below it.
            c.Put(x, 6, PlasterFace.Shadowed(0.35f));
            c.Put(x, 7, PlasterFace.Highlighted(0.05f));
            c.Put(x, 8, PlasterFace);
            c.Put(x, 9, PlasterFace);
            c.Put(x, 10, PlasterFace.Shadowed(0.14f));
            // Baseboard.
            c.Put(x, 11, BackdropPalette.Hex(0x7a6a62));
            c.Put(x, 12, BackdropPalette.Hex(0x4e4244));
            c.Put(x, 13, BackdropPalette.Ink);
            float n = BackdropPalette.Noise(col, 7, 91);
            if (n < 0.14f)
            {
                c.Put(x, 3, PlasterCap.Shadowed(0.2f));
            }

            for (int y = 7; y < 11; y++)
            {
                float t = BackdropPalette.Noise(col, y, 93);
                if (t < 0.1f)
                {
                    c.Put(x, y, c.Get(x, y).Shadowed(0.14f));
                }
                else if (t > 0.94f)
                {
                    c.Put(x, y, c.Get(x, y).Highlighted(0.1f));
                }
            }

            if (col % 16 == 0)
            {
                c.Put(x, 7, PlasterFace.Shadowed(0.3f));
                c.Put(x, 8, PlasterFace.Shadowed(0.2f));
                c.Put(x, 9, PlasterFace.Shadowed(0.2f));
            }

            if (n > 0.95f)
            {
                c.Put(x, 11, c.Get(x, 11).Shadowed(0.2f));
            }
        }

        if (r == null)
        {
            return;
        }

        // Seeded wear kept away from the tile edges so tiles join cleanly.
        if (r.Randf() < 0.6f)
        {
            int sx = r.RandiRange(4, 24);
            BackdropPaint.Streak(c, sx, 6, r.RandiRange(3, 5), BackdropPalette.Soot.WithAlpha(0.6f), r);
        }

        if (r.Randf() < 0.45f)
        {
            int sx = r.RandiRange(5, 22);
            c.Rect(sx, 8, r.RandiRange(2, 4), 2, BackdropPalette.BrickTones[0]);
            c.Set(sx, 8, BackdropPalette.BrickTones[0].Highlighted(0.15f));
        }

        if (r.Randf() < 0.4f)
        {
            int sx = r.RandiRange(6, 25);
            c.Rect(sx, 8, 3, 3, BackdropPalette.Hex(0x9a9aa0));
            c.Rect(sx, 8, 3, 1, BackdropPalette.Hex(0xb8b8bc));
            c.Set(sx + 1, 9, BackdropPalette.Ink);
        }

        if (r.Randf() < 0.5f)
        {
            BackdropPaint.Crack(c, r.RandiRange(5, 24), 6, r.RandiRange(4, 6), BackdropPalette.Soot, r, 1, 1);
        }

    }

    public static PixelCanvas Front(bool open)
    {
        PixelCanvas c = new(48, 28);
        PixelCanvas strip = new(48, 14);
        StripInto(strip, 0, 48, null);
        c.Blit(strip, 0, 14);
        int fx = 13;
        int fw = 22;
        int ox = 15;
        int ow = 18;
        int oy = 9;
        // Frame casing and lintel, cutting through the wall cap.
        BackdropRamp frame = BackdropPalette.WoodDark;
        c.Rect(fx, 6, fw, 22, BackdropPalette.Ink);
        c.Rect(fx + 1, 7, fw - 2, 21, frame.Mid);
        c.Rect(fx + 1, 7, fw - 2, 1, frame.Light);
        c.Rect(fx + 1, 8, 1, 20, frame.Light);
        c.Rect(fx + fw - 2, 8, 1, 20, frame.Dark);
        c.Rect(ox - 1, oy - 1, ow + 2, 1, frame.Deep);
        if (open)
        {
            Doorway(c, ox, oy, ow, 28 - oy);
            // Leaf swung back against the left side, seen at a slant.
            BackdropRamp leaf = BackdropPalette.Wood;
            List<Vector2I> shape = [new(ox, oy), new(ox + 5, oy - 1), new(ox + 5, 27), new(ox, 27)];
            c.Polygon(shape, leaf.Mid);
            c.Rect(ox, oy, 1, 19, leaf.Light);
            c.Rect(ox + 4, oy, 1, 18, leaf.Dark);
            c.Rect(ox + 5, oy - 1, 1, 28 - oy + 1, BackdropPalette.Ink);
            c.Rect(ox + 1, oy + 3, 3, 6, leaf.Dark);
            c.Rect(ox + 1, oy + 11, 3, 6, leaf.Dark);
            c.Set(ox + 3, oy + 10, BackdropPalette.Steel.Glint);
            c.Set(ox + 4, oy + 10, BackdropPalette.Iron.Deep);
            c.Rect(ox, oy + 2, 1, 2, BackdropPalette.Iron.Deep);
            c.Rect(ox, oy + 14, 1, 2, BackdropPalette.Iron.Deep);
            Mat(c, 17, 24, 14, 4);
            ExitLight(c, 17, 0, true);
        }
        else
        {
            Leaf(c, ox, oy, ow, 28 - oy);
            ExitLight(c, 17, 0, false);
        }

        c.Rect(ox - 1, 27, ow + 2, 1, open ? BackdropPalette.ConcreteDark.Mid : BackdropPalette.ConcreteDark.Dark);
        return c;
    }

    private static void Doorway(PixelCanvas c, int x, int y, int w, int h)
    {
        for (int py = 0; py < h; py++)
        {
            float t = py / (float)(h - 1);
            Color color = BackdropPalette.Hex(0x0c1020).Mixed(BackdropPalette.Hex(0x2a3a60), t * t);
            c.Rect(x, y + py, w, 1, color);
        }

        // Moonlight spilling in over the sill and a few distant glints.
        for (int py = y + h - 7; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                float level = (py - (y + h - 7)) / 7f;
                if (level + 0.1f > BackdropPaint.Threshold(px, py))
                {
                    c.Put(px, py, BackdropPalette.Moon.Mixed(BackdropPalette.Hex(0x2a3a60), 0.45f - (level * 0.2f)));
                }
            }
        }

        c.Set(x + 12, y + 2, BackdropPalette.Moon);
        c.Set(x + 14, y + 4, BackdropPalette.Moon.Shadowed(0.4f));
        c.Set(x + 9, y + 3, BackdropPalette.Moon.Shadowed(0.5f));
        c.Rect(x, y, w, 2, BackdropPalette.Ink.WithAlpha(0.6f));
        c.Rect(x + w - 1, y, 1, h, BackdropPalette.Ink.WithAlpha(0.5f));
    }

    private static void Leaf(PixelCanvas c, int x, int y, int w, int h)
    {
        BackdropRamp wood = BackdropPalette.Wood;
        c.Rect(x, y, w, h, wood.Mid.Shadowed(0.08f));
        for (int px = x; px < x + w; px++)
        {
            for (int py = y; py < y + h; py++)
            {
                float n = BackdropPalette.Noise(px, py, 97);
                if (n < 0.12f)
                {
                    c.Put(px, py, wood.Dark);
                }
                else if (n > 0.93f)
                {
                    c.Put(px, py, wood.Light);
                }
            }
        }

        c.Rect(x, y, w, 1, wood.Light);
        c.Rect(x, y, 1, h, wood.Light);
        c.Rect(x + w - 1, y, 1, h, wood.Dark);
        // Two inset panels.
        int[] panelY = [y + 3, y + 12];
        int[] panelH = [7, 7];
        for (int i = 0; i < 2; i++)
        {
            c.Rect(x + 3, panelY[i], w - 6, panelH[i], wood.Dark);
            c.Rect(x + 3, panelY[i], w - 6, 1, wood.Deep);
            c.Rect(x + 3, panelY[i], 1, panelH[i], wood.Deep);
            c.Rect(x + 4, panelY[i] + panelH[i] - 1, w - 7, 1, wood.Light);
            c.Rect(x + w - 4, panelY[i] + 1, 1, panelH[i] - 1, wood.Light);
        }

        // Hinges on the left, handle and a thumb turn on the right.
        c.Rect(x, y + 3, 2, 3, BackdropPalette.Iron.Deep);
        c.Rect(x, y + 14, 2, 3, BackdropPalette.Iron.Deep);
        c.Set(x, y + 3, BackdropPalette.Steel.Mid);
        c.Set(x, y + 14, BackdropPalette.Steel.Mid);
        int hx = x + w - 5;
        int hy = y + 9;
        c.Rect(hx, hy - 1, 3, 5, BackdropPalette.Iron.Dark);
        c.Ellipse(hx - 1, hy, 4, 4, BackdropPalette.Hex(0xd0a04a));
        c.Set(hx, hy, BackdropPalette.Hex(0xfff0b0));
        c.Rect(hx, hy - 3, 2, 1, BackdropPalette.Steel.Mid);
        c.Rect(x, y + h - 2, w, 2, BackdropPalette.Soot);
        // Dark gap under the leaf and worn paint.
        c.Rect(x + 1, y + h - 1, w - 2, 1, BackdropPalette.GlowDeep.Shadowed(0.5f));
    }

    private static void ExitLight(PixelCanvas c, int x, int y, bool green)
    {
        Color lamp = green ? BackdropPalette.GreenLight : BackdropPalette.RedLight;
        Color box = green ? BackdropPalette.Hex(0x1e6a3e) : BackdropPalette.Hex(0x6a1c20);
        c.Rect(x, y, 14, 7, BackdropPalette.Ink);
        c.Rect(x + 1, y + 1, 12, 5, box);
        // Down arrow with a lit label bar either side.
        Color glyph = green ? BackdropPalette.Hex(0xd8ffe4) : BackdropPalette.Hex(0xffd8d0);
        c.Rect(x + 6, y + 1, 2, 2, glyph);
        c.Rect(x + 4, y + 3, 6, 1, glyph);
        c.Rect(x + 5, y + 4, 4, 1, glyph);
        c.Rect(x + 6, y + 5, 2, 1, glyph);
        c.Rect(x + 2, y + 2, 1, 3, lamp);
        c.Rect(x + 11, y + 2, 1, 3, lamp);
        BackdropPaint.Halo(c, x + 7, y + 3, 11, 6, lamp, 0.5f);
    }

    private static void Mat(PixelCanvas c, int x, int y, int w, int h)
    {
        Color mat = BackdropPalette.Hex(0x6a5236);
        c.Rect(x, y, w, h, mat);
        c.Rect(x, y, w, 1, mat.Highlighted(0.2f));
        c.Rect(x, y + h - 1, w, 1, mat.Shadowed(0.35f));
        for (int px = x + 1; px < x + w - 1; px += 2)
        {
            c.Rect(px, y + 1, 1, h - 2, mat.Shadowed(0.18f));
        }

        c.Rect(x + 2, y + 1, w - 4, 1, BackdropPalette.Hex(0x9a7a4a));
        for (int px = x; px < x + w; px++)
        {
            if (BackdropPalette.Noise(px, y, 99) < 0.3f)
            {
                c.Put(px, y + h - 1, new Color(0, 0, 0, 0));
            }
        }

        c.Set(x, y, new Color(0, 0, 0, 0));
        c.Set(x + w - 1, y, new Color(0, 0, 0, 0));
        // Worn patch in the middle.
        c.Rect(x + 5, y + 2, 4, 1, mat.Shadowed(0.35f));
    }

    public static PixelCanvas Side(bool open)
    {
        PixelCanvas c = new(22, 76);
        BackdropRamp wall = BackdropPalette.PlasterDark;
        // The wall face seen edge-on: a plaster parallelogram with a cap on top and a skirting at the base.
        for (int x = 0; x < 22; x++)
        {
            float u = x / 21f;
            int top = (int)MathF.Round(5f + (6f * u));
            int bottom = (int)MathF.Round(75f - (4f * u));
            for (int y = top; y <= bottom; y++)
            {
                Color color = PlasterFace.Shadowed(0.12f);
                float n = BackdropPalette.Noise(x, y, 111);
                if (n < 0.1f)
                {
                    color = color.Shadowed(0.14f);
                }
                else if (n > 0.95f)
                {
                    color = color.Highlighted(0.08f);
                }

                c.Put(x, y, color);
            }

            c.Put(x, top - 3, BackdropPalette.Ink);
            c.Put(x, top - 2, PlasterTop);
            c.Put(x, top - 1, PlasterCap.Highlighted(0.1f));
            c.Put(x, top, PlasterCap);
            c.Put(x, top + 1, PlasterTop.Shadowed(0.25f));
            c.Put(x, bottom - 3, BackdropPalette.Hex(0x7a6a62));
            c.Put(x, bottom - 2, BackdropPalette.Hex(0x4e4244));
            c.Put(x, bottom - 1, BackdropPalette.Hex(0x4e4244).Shadowed(0.2f));
            c.Put(x, bottom, BackdropPalette.Ink);
        }

        // Door: frame trapezoid between u 0.14 and 0.9.
        int dx0 = 3;
        int dx1 = 19;
        BackdropRamp frame = BackdropPalette.WoodDark;
        for (int x = dx0 - 1; x <= dx1 + 1; x++)
        {
            int top = (int)MathF.Round(15f + (5f * ((x / 21f))));
            int bottom = (int)MathF.Round(75f - (4f * (x / 21f)));
            for (int y = top - 2; y <= bottom; y++)
            {
                bool edge = x == dx0 - 1 || x == dx1 + 1 || y == top - 2;
                c.Put(x, y, edge ? BackdropPalette.Ink : frame.Mid);
            }

            if (x > dx0 - 1 && x < dx1 + 1)
            {
                c.Put(x, top - 1, frame.Light);
            }

        }

        for (int x = dx0; x <= dx1; x++)
        {
            float wallU = x / 21f;
            int top = (int)MathF.Round(15f + (5f * wallU)) + 1;
            int bottom = (int)MathF.Round(75f - (4f * wallU)) - 1;
            float local = (x - dx0) / (float)(dx1 - dx0);
            bool jamb = x == dx0 || x == dx0 + 1 || x == dx1;
            for (int y = top; y <= bottom; y++)
            {
                float v = (y - top) / (float)Math.Max(1, bottom - top);
                Color color = jamb ? frame.Mid : OpenOrLeaf(open, local, v, x, y);
                c.Put(x, y, color);
            }
        }

        if (open)
        {
            OpenLeaf(c);
        }

        // Threshold and the shadow the frame casts on the floor.
        for (int x = dx0 - 1; x <= dx1 + 1; x++)
        {
            int bottom = (int)MathF.Round(75f - (4f * (x / 21f)));
            c.Put(x, bottom - 1, BackdropPalette.ConcreteDark.Mid);
            c.Put(x, bottom, BackdropPalette.Ink);
        }

        return c;
    }

    private static Color OpenOrLeaf(bool open, float u, float v, int x, int y)
    {
        if (open)
        {
            Color color = BackdropPalette.Hex(0x0c1020).Mixed(BackdropPalette.Hex(0x2c3c64), v * v);
            if (v > 0.85f && ((x + y) & 1) == 0)
            {
                color = BackdropPalette.Moon.Mixed(color, 0.5f);
            }

            return color;
        }

        BackdropRamp wood = BackdropPalette.Wood;
        Color baseColor = wood.Mid.Shadowed(0.22f);
        bool panelU = u > 0.18f && u < 0.86f;
        bool upper = v > 0.06f && v < 0.42f;
        bool lower = v > 0.5f && v < 0.93f;
        if (panelU && (upper || lower))
        {
            float pv = upper ? (v - 0.06f) / 0.36f : (v - 0.5f) / 0.43f;
            float pu = (u - 0.18f) / 0.68f;
            baseColor = wood.Dark.Shadowed(0.2f);
            if (pv < 0.1f || pu < 0.14f)
            {
                baseColor = wood.Deep;
            }
            else if (pv > 0.9f || pu > 0.86f)
            {
                baseColor = wood.Mid.Shadowed(0.1f);
            }
        }

        // Hinges on the near side, handle on the far side.
        if (u < 0.14f && ((v > 0.1f && v < 0.16f) || (v > 0.8f && v < 0.86f)))
        {
            return BackdropPalette.Iron.Dark;
        }

        if (u > 0.74f && u < 0.9f && v > 0.5f && v < 0.56f)
        {
            return BackdropPalette.Hex(0xd0a04a);
        }

        float n = BackdropPalette.Noise(x, y, 113);
        return n < 0.1f ? baseColor.Shadowed(0.15f) : n > 0.94f ? baseColor.Highlighted(0.1f) : baseColor;
    }

    private static void OpenLeaf(PixelCanvas c)
    {
        // The leaf swung into the room, hinged on the far jamb and seen almost flat on.
        BackdropRamp leaf = BackdropPalette.Wood;
        List<Vector2I> shape = [new(18, 24), new(11, 18), new(11, 74), new(18, 70)];
        c.Polygon(shape, leaf.Mid.Shadowed(0.1f));
        c.Line(11, 18, 18, 24, leaf.Light);
        c.Line(11, 74, 18, 70, leaf.Deep);
        c.Rect(11, 18, 1, 57, BackdropPalette.Ink);
        c.Rect(12, 20, 1, 54, leaf.Light);
        c.Rect(18, 24, 1, 47, BackdropPalette.Ink);
        for (int pass = 0; pass < 2; pass++)
        {
            int y0 = pass == 0 ? 26 : 50;
            int h = pass == 0 ? 18 : 20;
            for (int y = y0; y < y0 + h; y++)
            {
                float t = (y - y0) / (float)h;
                int xl = 13;
                int xr = 16;
                c.Rect(xl, y, xr - xl + 1, 1, t < 0.1f ? leaf.Deep : leaf.Dark);
            }
        }

        c.Rect(13, 46, 2, 2, BackdropPalette.Hex(0xd0a04a));
        c.Set(13, 46, BackdropPalette.Hex(0xfff0b0));
        c.Rect(17, 28, 1, 3, BackdropPalette.Iron.Deep);
        c.Rect(17, 60, 1, 3, BackdropPalette.Iron.Deep);
    }
}
