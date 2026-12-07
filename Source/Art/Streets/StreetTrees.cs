namespace Markwardt.ZombieSurvival;

/// <summary>Trees and bushes.</summary>
internal static class StreetTrees
{
    public static void Oak(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int w = c.Width;
        int gy = c.Height - 2;
        int cx = w / 2;
        StreetRamp bark = StreetPalette.Bark;
        StreetRamp leaf = StreetRamp.Leafy((seed & 3) switch { 2 => StreetPalette.LeafOlive.Mid, 3 => StreetPalette.LeafAutumn.Mid, _ => StreetPalette.Leaf.Mid });

        // Trunk with flared roots.
        for (int y = gy; y >= 64; y--)
        {
            float t = gy - y;
            float flare = (12f * MathF.Exp(-t / 9f)) + (MathF.Sin(t * 0.35f) * 0.8f);
            float hw = 7.5f + flare + (y < 80 ? (80 - y) * 0.2f : 0f);
            int left = (int)MathF.Round(cx - hw);
            int right = (int)MathF.Round(cx + hw);
            for (int x = left; x <= right; x++)
            {
                float u = (x - left) / (float)Math.Max(1, right - left);
                Color color = u < 0.2f ? bark.Light : u < 0.5f ? bark.Mid : u < 0.8f ? bark.Dark : bark.Deep;
                c.Put(x, y, color);
            }
        }

        StreetPaint.Stroke(c, cx - 10, 112, cx - 26, gy, 3, bark);
        StreetPaint.Stroke(c, cx + 10, 112, cx + 26, gy, 3, bark);
        for (int i = 0; i < 18; i++)
        {
            int x = cx + random.RandiRange(-9, 9);
            int y = random.RandiRange(84, 116);
            int len = random.RandiRange(3, 9);
            for (int s2 = 0; s2 < len; s2++)
            {
                if (c.Get(x, y + s2).A > 0.5f && c.Get(x - 1, y + s2).A > 0.5f)
                {
                    c.Put(x, y + s2, bark.Deep);
                }
            }
        }

        StreetPaint.Blotch(c, cx - 3, 98, 2, 3, bark.Deep, random);
        c.Rect(cx + 3, 102, 1, 3, bark.Light);
        c.Rect(cx - 6, 90, 1, 6, bark.Glint);

        // Crown: the upper puffs, then the branches, then a ragged lower layer so the branches show through.
        c.Ellipse(cx - 30, 12, 60, 52, leaf.Deep);
        List<Vector2I> centers = [];
        for (int y = 12; y <= 76; y += 8)
        {
            for (int x = 4; x <= 80; x += 10)
            {
                int px = x + random.RandiRange(-3, 3) + ((y / 8 % 2) * 5);
                int py = y + random.RandiRange(-2, 2);
                float nx = (px - cx) / 36f;
                float ny = (py - 42) / 33f;
                if ((nx * nx) + (ny * ny) > 1f || (py > 56 && (Math.Abs(px - cx) < 10 || random.Randf() < 0.3f)))
                {
                    continue;
                }

                centers.Add(new Vector2I(px, py));
            }
        }

        void Puffs(Func<Vector2I, bool> filter)
        {
            foreach (Vector2I p in centers.Where(filter).OrderBy(p => p.Y))
            {
                int rx = random.RandiRange(7, 10);
                StreetPaint.Puff(c, p.X, p.Y, rx, rx - random.RandiRange(0, 2), leaf);
            }
        }

        Puffs(p => p.Y <= 50);
        StreetPaint.Stroke(c, cx - 4, 80, cx - 24, 62, 6, bark);
        StreetPaint.Stroke(c, cx - 24, 62, cx - 33, 52, 4, bark);
        StreetPaint.Stroke(c, cx + 4, 80, cx + 23, 60, 6, bark);
        StreetPaint.Stroke(c, cx + 23, 60, cx + 32, 52, 4, bark);
        StreetPaint.Stroke(c, cx - 1, 76, cx - 9, 54, 5, bark);
        StreetPaint.Stroke(c, cx + 2, 76, cx + 10, 52, 4, bark);
        StreetPaint.Stroke(c, cx - 24, 62, cx - 18, 54, 2, bark);
        StreetPaint.Stroke(c, cx + 23, 60, cx + 16, 53, 2, bark);
        Puffs(p => p.Y > 50);

        StreetPaint.Retone(c, leaf.Mid, leaf.Light, leaf.Dark, random, 0.1f);
        StreetPaint.Retone(c, leaf.Light, leaf.Glint, leaf.Mid, random, 0.08f);
        for (int i = 0; i < 18; i++)
        {
            double angle = random.Randf() * Math.PI * 2;
            int px = cx + (int)(Math.Cos(angle) * 36);
            int py = 42 + (int)(Math.Sin(angle) * 33);
            if (py < 70 && (py < 56 || Math.Abs(px - cx) > 11))
            {
                c.Ellipse(px - 2, py - 2, 4, 4, leaf.Dark);
                c.Rect(px - 1, py - 1, 2, 1, leaf.Mid);
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    public static void Dead(PixelCanvas c, RandomNumberGenerator random)
    {
        int w = c.Width;
        int gy = c.Height - 2;
        int cx = w / 2;
        Color mid = StreetPalette.BarkDead.Mid;
        StreetRamp flat = new(mid, mid, mid, mid, mid);
        List<Vector2I> trunk = [];
        for (int y = gy; y >= 50; y -= 3)
        {
            trunk.Add(new Vector2I(cx + (int)MathF.Round(MathF.Sin(y / 9f) * 3.5f), y));
        }

        for (int i = 0; i + 1 < trunk.Count; i++)
        {
            float f = i / (float)trunk.Count;
            int t = (int)MathF.Round(12f - (f * 6f));
            StreetPaint.Stroke(c, trunk[i].X, trunk[i].Y, trunk[i + 1].X, trunk[i + 1].Y, t, flat);
        }

        for (int y = gy; y > gy - 14; y--)
        {
            float spread = 9f * MathF.Exp(-(gy - y) / 4f);
            c.Rect((int)(cx - 6 - spread), y, (int)(12 + (spread * 2)), 1, mid);
        }

        StreetPaint.Stroke(c, cx - 8, gy - 6, cx - 18, gy, 3, flat);
        StreetPaint.Stroke(c, cx + 8, gy - 6, cx + 19, gy, 3, flat);

        Vector2I top = trunk[^1];
        Limb(c, random, top.X, top.Y + 2, -2.3f, 16, 4, flat);
        Limb(c, random, top.X, top.Y + 2, -0.85f, 16, 4, flat);
        Limb(c, random, top.X, top.Y, -1.57f, 22, 4, flat);
        Vector2I midA = trunk[Math.Min(trunk.Count - 1, 10)];
        Limb(c, random, midA.X, midA.Y, -2.75f, 20, 3, flat);
        Vector2I midB = trunk[Math.Min(trunk.Count - 1, 13)];
        Limb(c, random, midB.X, midB.Y, -0.4f, 20, 3, flat);
        Vector2I midC = trunk[Math.Min(trunk.Count - 1, 6)];
        Limb(c, random, midC.X, midC.Y, -0.2f, 9, 2, flat);

        // Light on the left edge, shade on the right edge, then bark streaks.
        StreetPaint.EdgeShade(c, 0.3f, 0.38f);
        for (int i = 0; i < 30; i++)
        {
            int x = cx + random.RandiRange(-7, 7);
            int y = random.RandiRange(gy - 50, gy - 2);
            int len = random.RandiRange(2, 6);
            for (int s2 = 0; s2 < len; s2++)
            {
                if (c.Get(x, y + s2) == mid && c.Get(x - 1, y + s2).A > 0.5f && c.Get(x + 1, y + s2).A > 0.5f)
                {
                    c.Put(x, y + s2, mid.Shadowed(0.3f));
                }
            }
        }

        StreetPaint.Blotch(c, trunk[3].X, gy - 22, 2, 4, mid.Shadowed(0.6f), random, 0.2f);
        c.Outline(StreetPalette.Outline);
    }

    public static void Bush(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int gy = c.Height - 2;
        StreetRamp leaf = StreetRamp.Leafy((seed % 5) switch { 1 => StreetPalette.LeafOlive.Mid, 3 => StreetPalette.Leaf.Mid.Mixed(StreetPalette.Hex(0x6a5a30), 0.4f), _ => StreetPalette.Leaf.Mid });
        StreetPaint.Stroke(c, 8, gy - 1, 5, gy - 9, 1, StreetPalette.WoodDark);
        StreetPaint.Stroke(c, 28, gy - 1, 31, gy - 10, 1, StreetPalette.WoodDark);
        c.Ellipse(3, gy - 14, 30, 16, leaf.Dark.Shadowed(0.2f));
        List<Vector2I> centers =
        [
            new(8, gy - 5), new(17, gy - 4), new(27, gy - 5),
            new(6, gy - 9), new(13, gy - 11), new(22, gy - 12), new(29, gy - 9),
            new(18, gy - 15), new(11, gy - 14),
        ];
        foreach (Vector2I p in centers.OrderBy(p => p.Y))
        {
            int rx = random.RandiRange(5, 7);
            StreetPaint.Puff(c, p.X + random.RandiRange(-1, 1), p.Y, rx, rx - 1, leaf);
        }

        StreetPaint.Retone(c, leaf.Mid, leaf.Light, leaf.Dark, random, 0.14f);
        if (seed % 3 == 0)
        {
            for (int i = 0; i < 6; i++)
            {
                int x = random.RandiRange(6, 30);
                int y = random.RandiRange(gy - 14, gy - 3);
                if (c.Get(x, y).A > 0.5f)
                {
                    c.Rect(x, y, 2, 1, StreetPalette.RedLight);
                    c.Set(x, y + 1, StreetPalette.Blood);
                }
            }
        }

        c.Outline(StreetPalette.OutlineLeaf);
    }

    private static void Limb(PixelCanvas c, RandomNumberGenerator random, float x, float y, float angle, int length, int thick, StreetRamp bark)
    {
        int fork = random.RandiRange(length / 3, Math.Max(length / 3, (length * 2) / 3));
        for (int i = 0; i < length; i++)
        {
            float nx = x + (MathF.Cos(angle) * 1.5f);
            float ny = y + (MathF.Sin(angle) * 1.5f);
            if (nx < 3 || nx > c.Width - 4 || ny < 3)
            {
                break;
            }

            if (thick <= 1)
            {
                c.Set((int)MathF.Round(nx), (int)MathF.Round(ny), bark.Mid);
            }
            else
            {
                StreetPaint.Stroke(c, (int)MathF.Round(x), (int)MathF.Round(y), (int)MathF.Round(nx), (int)MathF.Round(ny), thick, bark);
            }

            x = nx;
            y = ny;
            angle += (random.Randf() - 0.5f) * 0.5f;
            if (i == fork && thick > 1)
            {
                float side = random.Randf() < 0.5f ? -1f : 1f;
                Limb(c, random, x, y, angle + (side * random.RandfRange(0.5f, 0.9f)), Math.Max(4, (int)(length * 0.6f)), thick - 1, bark);
            }

            if (i == length - 1 && thick > 1)
            {
                Limb(c, random, x, y, angle + random.RandfRange(-0.4f, 0.4f), Math.Max(3, length / 2), thick - 1, bark);
            }
        }
    }
}
