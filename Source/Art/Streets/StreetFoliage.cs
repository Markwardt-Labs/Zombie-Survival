namespace Markwardt.ZombieSurvival;

/// <summary>Leaves, boughs and hanging strands for the trees, bushes, hedges and planters of the streets: masses built of many small leaves, lit from the upper left, with a ragged edge.</summary>
internal static class StreetFoliage
{
    // The shapes a single leaf takes, so a mass never reads as a regular pattern.
    private static readonly Vector2I[][] blades =
    [
        [new(0, 0), new(1, 0), new(1, 1), new(2, 1)],
        [new(0, 1), new(1, 1), new(1, 0), new(2, 0)],
        [new(0, 0), new(0, 1), new(1, 1)],
        [new(0, 0), new(1, 0), new(0, 1)],
        [new(0, 0), new(1, 0)],
    ];

    /// <summary>Paints one mass of leaves round a point: a shaded core, leaves over it with the lit ones to the upper left, a few spilling past the edge and a few dark gaps.</summary>
    public static void Lump(PixelCanvas c, RandomNumberGenerator r, int cx, int cy, int rx, int ry, StreetRamp leaf)
    {
        for (int y = cy - ry; y <= cy + ry; y++)
        {
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                float nx = (x - cx) / (float)Math.Max(1, rx);
                float ny = (y - cy) / (float)Math.Max(1, ry);
                if ((nx * nx) + (ny * ny) <= 0.82f)
                {
                    c.Put(x, y, ny > 0.35f || nx > 0.55f ? leaf.Deep.Mixed(leaf.Dark, 0.55f) : leaf.Dark);
                }
            }
        }

        int count = Math.Max(6, rx * ry * 2 / 5);
        for (int i = 0; i < count; i++)
        {
            float angle = r.Randf() * MathF.Tau;
            float reach = MathF.Sqrt(r.Randf()) * 1.05f;
            float nx = MathF.Cos(angle) * reach;
            float ny = MathF.Sin(angle) * reach;
            float lit = (-nx * 0.55f) - (ny * 0.85f) + ((r.Randf() - 0.5f) * 0.55f);
            Color tone = lit > 0.62f ? leaf.Glint : lit > 0.22f ? leaf.Light : lit > -0.28f ? leaf.Mid : leaf.Dark;
            Leaf(c, r, cx + (int)MathF.Round(nx * rx) - 1, cy + (int)MathF.Round(ny * ry), tone);
        }

        for (int i = 0; i < rx * ry / 60; i++)
        {
            int x = cx + r.RandiRange(-rx / 2, rx * 2 / 3);
            int y = cy + r.RandiRange(0, ry * 2 / 3);
            c.Rect(x, y, 2, 1, leaf.Deep);
        }
    }

    /// <summary>Paints one small leaf.</summary>
    public static void Leaf(PixelCanvas c, RandomNumberGenerator r, int x, int y, Color tone)
    {
        foreach (Vector2I pixel in blades[r.RandiRange(0, blades.Length - 1)])
        {
            c.Put(x + pixel.X, y + pixel.Y, tone);
        }
    }

    /// <summary>Paints several masses of leaves, back ones first.</summary>
    public static void Crown(PixelCanvas c, RandomNumberGenerator r, IEnumerable<(int X, int Y, int Rx, int Ry)> lumps, StreetRamp leaf)
    {
        foreach ((int x, int y, int rx, int ry) in lumps)
        {
            Lump(c, r, x, y, rx, ry, leaf);
        }
    }

    /// <summary>Paints a trunk with bark furrows and a flare of roots, standing on the ground row.</summary>
    public static void Trunk(PixelCanvas c, RandomNumberGenerator r, int x, int gy, int w, int h, StreetRamp bark)
    {
        StreetPaint.Cyl(c, x, gy - h, w, h + 1, bark);
        for (int i = 0; i < h / 4; i++)
        {
            c.Rect(x + r.RandiRange(1, w - 2), gy - r.RandiRange(5, h - 2), 1, r.RandiRange(2, 5), bark.Deep);
        }

        c.Polygon([new(x - 4, gy + 1), new(x, gy - 7), new(x + 1, gy + 1)], bark.Mid);
        c.Polygon([new(x + w - 1, gy + 1), new(x + w, gy - 7), new(x + w + 4, gy + 1)], bark.Dark);
        c.Rect(x - 3, gy, w + 7, 1, bark.Dark);
    }

    /// <summary>Paints a bough that tapers and splits into twigs.</summary>
    public static void Bough(PixelCanvas c, RandomNumberGenerator r, int x0, int y0, int x1, int y1, int width, StreetRamp bark)
    {
        int mx = (x0 + x1) / 2 + r.RandiRange(-3, 3);
        int my = (y0 + y1) / 2 + r.RandiRange(-1, 3);
        StreetPaint.Stroke(c, x0, y0, mx, my, width, bark);
        StreetPaint.Stroke(c, mx, my, x1, y1, Math.Max(1, width - 1), bark);
        int side = x1 >= x0 ? 1 : -1;
        c.Line(mx, my, mx + (side * r.RandiRange(1, 5)), my - r.RandiRange(7, 12), bark.Dark, 1);
        c.Line(x1, y1, x1 + (side * r.RandiRange(3, 7)), y1 - r.RandiRange(0, 4), bark.Dark, 1);
        c.Line(x1, y1, x1 + r.RandiRange(-2, 2), y1 - r.RandiRange(4, 8), bark.Mid, 1);
    }

    /// <summary>Paints a drooping strand of narrow leaves, as of a willow: it leaves the crown outward, sways and falls.</summary>
    public static void Strand(PixelCanvas c, RandomNumberGenerator r, int x, int y, int length, int lean, StreetRamp leaf, Color tone, bool leafy)
    {
        float phase = r.Randf() * MathF.Tau;
        int px = x;
        for (int i = 0; i < length; i++)
        {
            float outward = MathF.Sqrt(MathF.Min(1f, i / 18f));
            px = x + (int)MathF.Round((lean * outward) + (MathF.Sin((i * 0.19f) + phase) * 1.1f));
            c.Put(px, y + i, tone);
            if (!leafy)
            {
                continue;
            }

            // Leaves at uneven spacing on either side, so strands side by side never line up into a mesh.
            float roll = r.Randf();
            if (roll < 0.26f)
            {
                c.Put(px - 1, y + i, tone);
                c.Put(px - 1, y + i + 1, tone);
            }
            else if (roll < 0.46f)
            {
                c.Put(px + 1, y + i, tone.Shadowed(0.2f));
                c.Put(px + 1, y + i + 1, tone.Shadowed(0.2f));
            }
        }

        if (leafy)
        {
            c.Put(px, y + length, leaf.Light);
        }
    }
}
