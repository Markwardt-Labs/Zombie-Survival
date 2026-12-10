namespace Markwardt.ZombieSurvival;

internal static partial class SixthDecor
{
    public static void ManorGrandPiano(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat lacquer = InteriorMat.Hex(0x1e1a22);
        c.Part(4, 0, 80, 30, lacquer);
        c.Rect(6, 2, 76, 1, lacquer.Hi);
        c.Polygon([new Vector2I(60, 4), new Vector2I(82, 4), new Vector2I(82, 26), new Vector2I(66, 26)], lacquer.Dark);
        c.Part(4, 28, 62, 6, InteriorMat.Hex(0xe0dcc8));
        for (int x = 6; x < 64; x += 3)
        {
            c.Rect(x, 30, 1, 4, InteriorPalette.Hex(0x1a1418));
        }

        c.Part(10, 34, 8, 20, lacquer);
        c.Part(70, 34, 8, 20, lacquer);
        c.Part(38, 34, 6, 18, lacquer);
        c.Part(30, 44, 22, 5, InteriorMat.Hex(0x5a2a3a));
        c.Rect(32, 44, 18, 1, InteriorMat.Hex(0x5a2a3a).Light);
        c.Rect(32, 49, 3, 7, lacquer.Mid);
        c.Rect(47, 49, 3, 7, lacquer.Mid);
        c.Dust(0, 0, 88, 56, r, 0.3f);
    }

    public static void ManorWineCask(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat oak = InteriorMat.Hex(0x7a5030);
        c.Part(0, 6, 56, 38, oak);
        c.Part(4, 0, 48, 8, oak);
        c.Part(4, 42, 48, 8, oak);
        for (int x = 8; x < 52; x += 8)
        {
            c.Rect(x, 8, 1, 34, oak.Dark);
        }

        foreach (int x in new[] { 14, 40 })
        {
            c.Rect(x, 6, 3, 38, InteriorPalette.DarkSteel.Mid);
        }

        c.Part(22, 20, 12, 12, oak);
        c.Rect(26, 24, 4, 4, InteriorPalette.Brass.Mid);
        c.Rect(26, 32, 4, 6, InteriorPalette.Brass.Dark);
        c.Rect(18, 36, 6, 3, InteriorPalette.Hex(0x5a1a2a));
        c.Dust(0, 0, 56, 50, r, 0.35f);
    }

    public static void ManorPalmStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pot = InteriorMat.Hex(0xa8683a);
        c.Part(8, 44, 14, 18, pot);
        c.Rect(7, 44, 16, 3, pot.Light);
        c.Rect(14, 20, 2, 26, InteriorPalette.WoodMat(r).Mid);
        for (int i = 0; i < 7; i++)
        {
            float a = -MathF.PI + (MathF.PI * i / 6f);
            int x = 15 + (int)(MathF.Cos(a) * 13f);
            int y = 18 + (int)(MathF.Sin(a) * 12f);
            c.Line(15, 22, x, Math.Max(0, y), InteriorPalette.Leaf.Mid, 2);
            c.Line(15, 22, x, Math.Max(0, y), InteriorPalette.Leaf.Light, 1);
        }

        c.Ellipse(9, 4, 12, 10, InteriorPalette.Leaf.Dark);
        c.Ellipse(11, 5, 8, 6, InteriorPalette.Leaf.Mid);
    }

    public static void ManorGlobeStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorMat.Hex(0x5f3a28);
        c.Part(4, 44, 16, 6, wood);
        c.Rect(11, 20, 2, 26, wood.Mid);
        c.Ellipse(1, 2, 22, 22, InteriorPalette.Brass.Dark);
        c.Ellipse(3, 4, 18, 18, InteriorMat.Hex(0x4a78a0).Mid);
        c.Rect(6, 8, 6, 4, InteriorMat.Hex(0x5a9a5a).Mid);
        c.Rect(12, 12, 5, 6, InteriorMat.Hex(0x7a9a5a).Mid);
        c.Line(2, 18, 22, 6, InteriorPalette.Brass.Mid, 1);
        c.Set(8, 8, InteriorPalette.Glass.Hi);
        c.Dust(0, 0, 24, 50, r, 0.25f);
    }

    public static void FloorGlass(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 22; i++)
        {
            int x = r.RandiRange(1, 34);
            int y = r.RandiRange(1, 10);
            c.Set(x, y, i % 3 == 0 ? InteriorPalette.Glass.Hi.WithAlpha(0.95f) : InteriorPalette.Glass.Light.WithAlpha(0.7f));
            if (i % 5 == 0)
            {
                c.Set(x + 1, y + 1, InteriorPalette.Glass.Mid.WithAlpha(0.6f));
            }
        }
    }

    public static void FloorPapers(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int i = 0; i < 6; i++)
        {
            int x = r.RandiRange(0, 28);
            int y = r.RandiRange(0, 9);
            c.Rect(x, y, 6, 4, paper.Shadowed(r.RandfRange(0f, 0.15f)));
            c.Rect(x, y, 6, 1, paper.Highlighted(0.2f));
            c.Rect(x + 1, y + 2, 3, 1, InteriorPalette.Hex(0x4a4a50).WithAlpha(0.6f));
        }
    }

    public static void FloorLeaves(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] leaves = [InteriorPalette.Hex(0x9a5a2a), InteriorPalette.Hex(0x7a6a2a), InteriorPalette.Hex(0x8a3a2a), InteriorPalette.Hex(0x5a5a2a)];
        for (int i = 0; i < 24; i++)
        {
            int x = r.RandiRange(0, 33);
            int y = r.RandiRange(0, 12);
            Color leaf = InteriorPalette.Pick(r, leaves);
            c.Set(x, y, leaf);
            if (i % 3 == 0)
            {
                c.Set(x + 1, y, leaf.Shadowed(0.3f));
            }
        }
    }

    public static void BurnScorch(PixelCanvas c, RandomNumberGenerator r)
    {
        // Ragged and speckled with a singed brown rim and pale ash, so the floor shows through: a solid black oval reads as a hole.
        Color soot = InteriorPalette.Hex(0x1c1512);
        Color singe = InteriorPalette.Hex(0x5a3418);
        Color ash = InteriorPalette.Hex(0x9a948a);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 44; x++)
            {
                float u = (x - 21.5f) / 20f;
                float v = (y - 7.5f) / 6.5f;
                float d = (u * u) + (v * v) + r.RandfRange(-0.25f, 0.25f);
                if (d < 1.1f && r.Randf() < 0.9f - (d * 0.35f))
                {
                    c.Set(x, y, d > 0.6f ? singe.WithAlpha(0.45f) : soot.WithAlpha(0.6f - (d * 0.35f)));
                }
            }
        }

        for (int i = 0; i < 22; i++)
        {
            c.Set(r.RandiRange(9, 34), r.RandiRange(4, 11), ash.WithAlpha(0.7f));
        }

        c.Line(13, 10, 21, 6, soot.WithAlpha(0.9f), 1);
        c.Line(23, 7, 31, 9, soot.WithAlpha(0.9f), 1);
    }

    public static void RubbleFloor(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat stone = InteriorMat.Hex(r.Randf() < 0.5f ? 0x8a8680 : 0x7a7068);
        c.Polygon([new Vector2I(2, 21), new Vector2I(8, 10), new Vector2I(20, 3), new Vector2I(34, 8), new Vector2I(42, 21)], stone.Dark);
        c.Polygon([new Vector2I(5, 20), new Vector2I(10, 11), new Vector2I(20, 5), new Vector2I(32, 9), new Vector2I(38, 20)], stone.Mid);
        for (int i = 0; i < 10; i++)
        {
            int w = r.RandiRange(3, 7);
            int h = r.RandiRange(2, 4);
            int x = r.RandiRange(4, 38 - w);
            int y = r.RandiRange(8, 20 - h);
            c.Rect(x, y, w, h, i % 2 == 0 ? stone.Light : stone.Dark);
            c.Rect(x, y, w, 1, stone.Hi);
        }

        c.Rect(26, 12, 10, 2, InteriorPalette.Hex(0x4c3526));
        c.Dust(0, 0, 44, 22, r, 0.5f);
    }

    public static void WallClawMarks(PixelCanvas c, RandomNumberGenerator r)
    {
        Color gouge = InteriorPalette.Hex(0x2a2220).WithAlpha(0.8f);
        for (int i = 0; i < 4; i++)
        {
            int x = 4 + (i * 6);
            c.Line(x, 2 + (i % 2), x + 4, 26 - (i % 3), gouge, 1);
            c.Line(x + 1, 3 + (i % 2), x + 5, 26 - (i % 3), InteriorPalette.Hex(0xc8c0a8).WithAlpha(0.35f), 1);
        }

        c.Set(14, 20, InteriorPalette.Blood.WithAlpha(0.8f));
        c.Set(16, 22, InteriorPalette.Blood.WithAlpha(0.7f));
    }

    public static void WallScorch(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int y = 0; y < 40; y++)
        {
            float t = y / 39f;
            int half = (int)(18f * MathF.Sin(MathF.PI * Math.Min(1f, (1f - t) * 1.1f)) * (0.55f + (0.45f * t)));
            for (int x = 20 - half; x <= 20 + half; x++)
            {
                if (r.Randf() < 0.82f - (Math.Abs(x - 20) / 30f))
                {
                    c.Set(x, y, InteriorPalette.Hex(0x0e0a0a).WithAlpha(0.35f + (0.3f * t)));
                }
            }
        }
    }
}
