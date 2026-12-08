namespace Markwardt.ZombieSurvival;

/// <summary>Roof shapes that stand on a flat roof line: a mansard with dormers, a sawtooth of factory skylights, a dome, a bell tower and a pyramid cap. Each is drawn upward from the row above its base y and spans x to x plus its width.</summary>
internal static class FacadeRoofShapes
{
    /// <summary>The number of different roof shapes, which <see cref="Draw"/> accepts as its kind.</summary>
    public static readonly int Count = 4;

    private static readonly Color[] slateColors = [new(0.34f, 0.38f, 0.46f), new(0.42f, 0.3f, 0.28f), new(0.3f, 0.34f, 0.3f), new(0.26f, 0.28f, 0.34f), new(0.46f, 0.4f, 0.34f)];

    private static readonly Color[] domeColors = [new(0.36f, 0.62f, 0.54f), new(0.5f, 0.54f, 0.6f), new(0.74f, 0.7f, 0.6f), new(0.3f, 0.34f, 0.44f)];

    private static readonly Color gold = new(0.86f, 0.7f, 0.28f);

    private static readonly Color glass = new(0.2f, 0.26f, 0.34f);

    /// <summary>Returns the width and height a shape needs, for a random roll between zero and one.</summary>
    public static (int Width, int Height) Size(int shape, float roll) => shape switch
    {
        0 => (36 + (int)(roll * 34), 12),
        1 => (54 + (int)(roll * 42), 19),
        2 => (24 + (int)(roll * 10), 18),
        _ => (14, 30),
    };

    /// <summary>Draws a shape with its base on row y (it fills the rows above) and returns the rectangle it covers.</summary>
    public static Rect2I Draw(FacadeContext f, int shape, int x, int y, int width, int height, int variant)
    {
        switch (shape)
        {
            case 0:
                Mansard(f, x, y, width, height, variant);
                break;
            case 1:
                Sawtooth(f, x, y, width, height, variant);
                break;
            case 2:
                Dome(f, x, y, width, height, variant);
                break;
            default:
                BellTower(f, x, y, width, height, variant);
                break;
        }

        return new Rect2I(x - 1, y - height - 1, width + 2, height + 1);
    }

    /// <summary>A steep slate roof with a flat top, a cornice and small dormer windows.</summary>
    public static void Mansard(FacadeContext f, int x, int y, int width, int height, int variant)
    {
        FacadeCanvas c = f.C;
        Ramp slate = Ramp.Of(slateColors[variant % slateColors.Length]);
        int slope = Math.Max(3, height / 3);
        for (int i = 0; i < height; i++)
        {
            int row = y - height + i;
            int inset = (height - 1 - i) * slope / Math.Max(1, height - 1);
            for (int px = x + inset; px < x + width - inset; px++)
            {
                bool seam = ((px + ((i / 2) % 2 * 2)) % 4) == 0;
                Color tone = i % 2 == 1 ? slate.Shade : slate.Base;
                if (seam)
                {
                    tone = slate.Shade;
                }

                c.Set(px, row, tone);
            }

            c.Set(x + inset, row, slate.Light);
            c.Set(x + width - inset - 1, row, slate.Dark);
        }

        c.Rect(x + slope, y - height, width - (2 * slope), 1, slate.High);
        FacadeWalls.Band(c, x - 1, y - 2, width + 2, 2, Ramp.Of(new Color(0.62f, 0.6f, 0.56f)));
        int dormers = width >= 52 ? 2 : 1;
        int[] centres = FacadeLayout.SlotCenters(x + slope + 4, x + width - slope - 4, dormers);
        foreach (int cx in centres)
        {
            c.Rect(cx - 3, y - 9, 7, 7, f.Ink);
            c.Rect(cx - 2, y - 8, 5, 5, glass);
            c.Rect(cx - 2, y - 8, 5, 1, glass.Highlighted(0.3f));
            c.Rect(cx, y - 8, 1, 5, f.Ink);
            c.Set(cx - 3, y - 10, slate.Dark);
            c.Rect(cx - 2, y - 10, 5, 1, slate.Light);
            c.Rect(cx - 1, y - 11, 3, 1, slate.Light);
        }
    }

    /// <summary>A row of tall factory roof teeth, each a ridged metal slope with a bright glazed upright face and a dark outline, so the saw edge reads against the sky.</summary>
    public static void Sawtooth(FacadeContext f, int x, int y, int width, int height, int variant)
    {
        FacadeCanvas c = f.C;
        Ramp metal = Ramp.Of(slateColors[(variant + 2) % slateColors.Length].Shadowed(0.3f));
        Color skylight = new(0.6f, 0.78f, 0.9f);
        int teeth = Math.Max(2, width / 18);
        int span = width / teeth;
        int faceW = Math.Clamp(span / 3, 4, 6);
        for (int t = 0; t < teeth; t++)
        {
            int tx = x + (t * span);
            int w = t == teeth - 1 ? x + width - tx : span;
            for (int px = 0; px < w - faceW; px++)
            {
                int top = y - 1 - ((px + 1) * (height - 1) / Math.Max(1, w - faceW));
                for (int row = top; row < y; row++)
                {
                    bool edge = row == top;
                    c.Set(tx + px, row, edge ? metal.High : (row - top) % 3 == 2 ? metal.Shade : metal.Base);
                }

                c.Set(tx + px, top - 1, f.Ink);
            }

            int faceH = height - 1;
            int fx = tx + w - faceW;
            c.Rect(fx, y - 1 - faceH, faceW, faceH, skylight);
            c.Rect(fx, y - 1 - faceH, 1, faceH, skylight.Highlighted(0.35f));
            c.Rect(fx + faceW - 2, y - faceH, 1, faceH - 1, skylight.Shadowed(0.25f));
            for (int row = y - faceH + 2; row < y - 1; row += 5)
            {
                c.Rect(fx, row, faceW, 1, skylight.Shadowed(0.4f));
            }

            c.Rect(fx - 1, y - 2 - faceH, faceW + 2, 1, f.Ink);
            c.Rect(fx + faceW, y - 1 - faceH, 1, faceH, f.Ink);
            c.Rect(fx - 1, y - 1 - faceH, 1, faceH, metal.Dark);
        }

        FacadeWalls.Band(c, x - 1, y - 1, width + 2, 1, metal);
    }

    /// <summary>A dome on a short drum with a lantern and a gilded finial.</summary>
    public static void Dome(FacadeContext f, int x, int y, int width, int height, int variant)
    {
        FacadeCanvas c = f.C;
        Ramp copper = Ramp.Of(domeColors[variant % domeColors.Length]);
        Ramp stone = Ramp.Of(new Color(0.7f, 0.68f, 0.62f));
        int drum = 4;
        int finial = 4;
        int rise = height - drum - finial;
        int radius = width / 2;
        FacadeWalls.Band(c, x, y - drum, width, drum, stone);
        for (int px = x + 3; px < x + width - 3; px += 5)
        {
            c.Rect(px, y - drum + 1, 2, drum - 1, stone.Dark);
        }

        int cx = x + radius;
        for (int i = 0; i < rise; i++)
        {
            float dy = (rise - 1 - i) / (float)rise;
            int half = (int)MathF.Round(radius * MathF.Sqrt(Math.Max(0f, 1f - (dy * dy))));
            int row = y - drum - rise + i;
            for (int px = cx - half; px < cx + half; px++)
            {
                float u = (px - (cx - half)) / (float)Math.Max(1, (2 * half) - 1);
                Color tone = u < 0.28f ? copper.Light : u > 0.7f ? copper.Shade : copper.Base;
                if (i < rise / 3 && u < 0.4f && u > 0.12f)
                {
                    tone = copper.High;
                }

                c.Set(px, row, tone);
            }

            if (i % 4 == 3)
            {
                c.Set(cx, row, copper.Dark);
            }
        }

        c.Rect(cx - 2, y - drum - rise - 2, 5, 3, stone.Base);
        c.Rect(cx - 2, y - drum - rise - 2, 5, 1, stone.High);
        c.Rect(cx, y - height, 1, 3, gold);
        c.Set(cx, y - height, gold.Highlighted(0.4f));
    }

    /// <summary>A square bell tower with an arched opening, a bell and a pyramid cap.</summary>
    public static void BellTower(FacadeContext f, int x, int y, int width, int height, int variant)
    {
        FacadeCanvas c = f.C;
        Ramp stone = Ramp.Of(variant % 2 == 0 ? new Color(0.62f, 0.6f, 0.56f) : new Color(0.56f, 0.4f, 0.34f));
        Ramp cap = Ramp.Of(slateColors[variant % slateColors.Length]);
        int capH = width / 2 + 1;
        int shaft = height - capH - 6;
        c.Rect(x, y - shaft, width, shaft, stone.Base);
        c.Rect(x, y - shaft, 1, shaft, stone.Light);
        c.Rect(x + width - 2, y - shaft, 2, shaft, stone.Shade);
        for (int row = y - shaft + 3; row < y; row += 4)
        {
            c.Rect(x, row, width, 1, stone.Shade);
        }

        int ow = Math.Max(5, width - 6);
        int ox = x + ((width - ow) / 2);
        int oh = Math.Min(12, shaft - 6);
        int oy = y - shaft + 4;
        c.Rect(ox, oy + 2, ow, oh - 2, f.Ink);
        c.Rect(ox + 1, oy + 1, ow - 2, 1, f.Ink);
        c.Rect(ox + 2, oy, ow - 4, 1, f.Ink);
        c.Rect(ox + (ow / 2) - 1, oy + 4, 3, 3, gold);
        c.Set(ox + (ow / 2), oy + 7, gold.Shadowed(0.3f));
        c.Rect(ox + (ow / 2), oy + 2, 1, 2, stone.Dark);
        FacadeWalls.Band(c, x - 1, y - shaft - 2, width + 2, 3, stone);
        int baseY = y - shaft - 3;
        for (int i = 0; i < capH; i++)
        {
            int half = (width / 2) * (i + 1) / capH;
            int cx = x + (width / 2);
            c.Rect(cx - half, baseY - capH + i, (half * 2) + 1, 1, i % 2 == 0 ? cap.Base : cap.Shade);
            c.Set(cx - half, baseY - capH + i, cap.Light);
            c.Set(cx + half, baseY - capH + i, cap.Dark);
        }

        int tip = x + (width / 2);
        c.Rect(tip, baseY - capH - 3, 1, 3, gold);
        c.Rect(tip - 1, baseY - capH - 2, 3, 1, gold);
    }
}
