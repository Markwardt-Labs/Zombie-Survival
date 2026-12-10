namespace Markwardt.ZombieSurvival;

internal static partial class StreetFourthProps
{
    public static void SailboatDry(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp hull = StreetRamp.Hex(new[] { 0xe0dccc, 0x3a5882, 0x8a2f3a }[s % 3]);
        StreetRamp trim = StreetRamp.Hex(new[] { 0x3a5882, 0xe0dccc, 0xd8c070 }[s % 3]);
        StreetPaint.Poly(c, [new(28, gy - 56), new(28, gy - 22)], 3, StreetRamp.Hex(0xb4b8c0));
        c.Polygon([new(31, 4), new(31, gy - 34), new(58, gy - 34)], StreetPalette.Hex(0xd8d4c4).Mixed(StreetPalette.Hex(0x4a4238), 0.2f));
        c.Line(31, 4, 31, gy - 34, StreetPalette.Steel.Light, 1);
        c.Polygon([new(26, gy - 60), new(26, gy - 36), new(8, gy - 36)], StreetPalette.Hex(0xc8c0a8).Mixed(StreetPalette.Hex(0x4a4238), 0.25f));
        c.Polygon([new(4, gy - 24), new(110, gy - 26), new(98, gy - 8), new(24, gy - 8)], hull.Mid);
        c.Rect(6, gy - 24, 102, 2, hull.Light);
        c.Rect(6, gy - 20, 100, 2, trim.Mid);
        c.Rect(24, gy - 10, 74, 2, hull.Dark);
        for (int x = 20; x < 90; x += 14)
        {
            c.Rect(x, gy - 17, 5, 3, StreetPalette.Glass.Dark);
        }

        StreetPaint.Slab(c, 30, gy - 32, 28, 8, StreetRamp.Hex(0x9a7a48));
        StreetPaint.Slab(c, 14, gy - 6, 12, 5, StreetRamp.Hex(0x7a5e44));
        StreetPaint.Slab(c, 76, gy - 6, 12, 5, StreetRamp.Hex(0x7a5e44));
        StreetPaint.Stroke(c, 30, gy - 8, 28, gy - 1, 2, StreetPalette.Steel);
        StreetPaint.Stroke(c, 88, gy - 8, 90, gy - 1, 2, StreetPalette.Steel);
        StreetPaint.Blotch(c, 60, gy - 14, 24, 3, StreetPalette.Leaf.Dark, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void KayakRack(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp rack = StreetRamp.Hex(0x6a6e78);
        for (int x = 8; x < 70; x += 48)
        {
            c.Rect(x, 6, 3, gy - 6, rack.Mid);
            c.Rect(x, 6, 1, gy - 6, rack.Light);
            c.Rect(x - 3, gy - 2, 9, 2, rack.Dark);
        }

        for (int i = 0; i < 3; i++)
        {
            int y = 8 + (i * 11);
            StreetRamp boat = StreetRamp.Of(StreetPalette.CarPaints[(s + (i * 3)) % StreetPalette.CarPaints.Length]);
            c.Polygon([new(2, y + 4), new(14, y), new(58, y), new(70, y + 4), new(58, y + 8), new(14, y + 8)], boat.Mid);
            c.Rect(14, y, 44, 1, boat.Light);
            c.Rect(14, y + 7, 44, 1, boat.Dark);
            c.Ellipse(28, y + 1, 14, 5, StreetPalette.Soot);
        }

        c.Line(5, 2, 62, 40, StreetPalette.Hex(0xb89a58), 1);
        c.Outline(StreetPalette.Outline);
    }

    public static void Lifeboat(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp orange = StreetRamp.Hex(0xd8602a);
        c.Polygon([new(2, gy - 18), new(90, gy - 18), new(80, gy - 6), new(14, gy - 6)], orange.Mid);
        c.Polygon([new(10, gy - 22), new(82, gy - 22), new(90, gy - 18), new(2, gy - 18)], orange.Light);
        c.Rect(14, gy - 9, 66, 2, orange.Dark);
        c.Polygon([new(16, gy - 22), new(26, gy - 34), new(68, gy - 34), new(78, gy - 22)], orange.Dark);
        c.Rect(26, gy - 31, 42, 5, StreetPalette.Glass.Dark);
        c.Rect(28, gy - 31, 8, 1, StreetPalette.Glass.Light);
        c.Rect(30, gy - 38, 30, 4, StreetPalette.Hex(0xe8e4d8));
        StreetPaint.Slab(c, 8, gy - 6, 16, 5, StreetRamp.Hex(0x4a4c5a));
        StreetPaint.Slab(c, 66, gy - 6, 16, 5, StreetRamp.Hex(0x4a4c5a));
        c.Rect(4, gy - 14, 3, 3, StreetPalette.Hex(0xe8e4d8));
        StreetPaint.Blotch(c, 46, gy - 12, 22, 3, StreetPalette.RustDeep.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void TrawlerHull(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        int w = c.Width;
        StreetRamp hull = StreetRamp.Hex(new[] { 0x3a5882, 0x8a2f3a, 0x3a6a5a }[s % 3]);
        c.Ellipse(2, gy - 8, w - 4, 9, StreetPalette.Hex(0x1c2634).WithAlpha(0.9f));
        c.Polygon([new(4, gy - 28), new(w - 4, gy - 28), new(w - 24, gy - 5), new(24, gy - 5)], hull.Mid);
        c.Rect(6, gy - 28, w - 12, 2, StreetPalette.Hex(0xd8d4c4));
        c.Rect(26, gy - 8, w - 52, 2, StreetPalette.RustDeep.Mid);
        c.Rect(8, gy - 24, w - 20, 2, hull.Light);
        StreetPaint.Slab(c, 60, gy - 48, 40, 21, StreetRamp.Hex(0xd8d4c4));
        for (int i = 0; i < 3; i++)
        {
            c.Rect(64 + (i * 12), gy - 44, 9, 8, StreetPalette.Glass.Dark);
        }

        c.Rect(58, gy - 50, 44, 3, hull.Dark);
        StreetPaint.Cyl(c, 106, gy - 58, 6, 30, StreetRamp.Hex(0x4a4c5a));
        StreetPaint.Poly(c, [new(30, gy - 28), new(30, gy - 62), new(76, gy - 62)], 2, StreetRamp.Hex(0x8a8e98));
        c.Line(30, gy - 60, 12, gy - 28, StreetPalette.Soot, 1);
        StreetPaint.Slab(c, 14, gy - 36, 12, 8, StreetRamp.Hex(0x7a5e44));
        c.Rect(116, gy - 36, 14, 8, StreetPalette.Hex(0xc8a840));
        StreetPaint.Blotch(c, w / 2, gy - 15, 40, 4, StreetPalette.Rust.Mid, r, 1f);
        StreetPaint.Blotch(c, 40, gy - 20, 8, 3, StreetPalette.Leaf.Dark, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void SubwayCar(PixelCanvas c, RandomNumberGenerator r, int s, bool open)
    {
        int gy = Ground(c);
        int w = c.Width;
        StreetRamp steel = StreetRamp.Hex(s % 2 == 0 ? 0x9aa2aa : 0x8a9a98);
        StreetRamp stripe = StreetRamp.Hex(new[] { 0x3a6aa0, 0xc8402a, 0x3a8a5a }[s % 3]);
        c.Polygon([new(2, gy - 9), new(2, 8), new(8, 3), new(w - 9, 3), new(w - 3, 8), new(w - 3, gy - 9)], steel.Mid);
        c.Rect(8, 4, w - 17, 1, steel.Light);
        c.Rect(3, gy - 14, w - 6, 5, steel.Dark);
        c.Rect(3, 28, w - 6, 3, stripe.Mid);
        c.Rect(3, 28, w - 6, 1, stripe.Light);
        for (int i = 0; i < 4; i++)
        {
            int x = 10 + (i * 36);
            bool door = i % 2 == 1;
            if (door)
            {
                c.Rect(x - 1, 8, 20, 36, steel.Dark);
                if (open)
                {
                    c.Rect(x + 1, 10, 16, 33, StreetPalette.Hex(0x14121a));
                    c.Rect(x + 1, 10, 3, 33, steel.Light);
                    c.Rect(x + 14, 10, 3, 33, steel.Mid);
                }
                else
                {
                    c.Rect(x + 1, 10, 8, 33, steel.Mid);
                    c.Rect(x + 9, 10, 8, 33, steel.Mid);
                    c.Rect(x + 4, 13, 3, 10, StreetPalette.Glass.Dark);
                    c.Rect(x + 11, 13, 3, 10, StreetPalette.Glass.Dark);
                    c.Rect(x + 8, 10, 2, 33, StreetPalette.Soot);
                }
            }
            else
            {
                bool broken = r.Randf() < 0.4f;
                c.Rect(x, 12, 26, 14, broken ? StreetPalette.Soot : StreetPalette.Glass.Dark);
                c.Frame(x - 1, 11, 28, 16, steel.Deep);
                if (!broken)
                {
                    c.Line(x + 3, 24, x + 10, 14, StreetPalette.Glass.Mid, 1);
                }
                else
                {
                    c.Line(x + 4, 12, x + 12, 22, StreetPalette.Glass.Light, 1);
                }
            }
        }

        // Roof gear, the line's number board, rivets along the sill and grime run down from the gutters.
        StreetPaint.Slab(c, 30, 1, 28, 3, StreetPalette.IronDark);
        StreetPaint.Slab(c, w - 62, 1, 22, 3, StreetPalette.IronDark);
        c.Rect(w - 34, 4, 22, 6, StreetPalette.Soot);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(w - 32 + (i * 5), 5, 3, 4, i == s % 4 ? stripe.Light : StreetPalette.Hex(0x6a6458));
        }

        for (int x = 7; x < w - 6; x += 9)
        {
            c.Set(x, gy - 12, steel.Glint);
        }

        for (int i = 0; i < 16; i++)
        {
            c.Rect(r.RandiRange(5, w - 8), 8, 1, r.RandiRange(3, 14), new Color(0.12f, 0.1f, 0.08f, 0.35f));
        }

        // Hand straps hang behind the glass and a dragged hand has left its print.
        for (int i = 0; i < 4; i += 2)
        {
            for (int x = 15 + (i * 36); x < 34 + (i * 36); x += 6)
            {
                c.Rect(x, 12, 1, 4, steel.Dark);
                c.Rect(x - 1, 16, 3, 2, steel.Mid);
            }
        }

        int hand = 14 + (72 * (s % 2));
        c.Rect(hand, 20, 3, 3, StreetPalette.Blood);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(hand + i - 1 + (i / 2), 17 + (i % 3 == 0 ? 1 : 0), 1, 3, StreetPalette.Blood);
        }

        c.Line(hand + 1, 23, hand + 4, 27, StreetPalette.Blood.WithAlpha(0.7f), 2);
        Tag(c, 8, 32, 30, tagPaints[s % tagPaints.Length], r);
        Tag(c, 100, 31, 34, tagPaints[(s + 2) % tagPaints.Length], r);
        StreetPaint.Slab(c, 0, gy - 13, 4, 6, StreetPalette.Iron);
        StreetPaint.Slab(c, w - 4, gy - 13, 4, 6, StreetPalette.Iron);
        foreach (int x in new[] { 18, w - 42 })
        {
            StreetPaint.Slab(c, x - 4, gy - 10, 28, 8, StreetPalette.IronDark);
            Wheel(c, x + 2, gy - 1, 9);
            Wheel(c, x + 16, gy - 1, 9);
        }

        StreetPaint.Blotch(c, w / 2, gy - 17, 40, 4, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void TunnelGraffiti(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        Color paint = tagPaints[s % tagPaints.Length];
        c.Rect(2, 6, 60, 24, StreetPalette.Hex(0x3e3a3c).WithAlpha(0.55f));
        Tag(c, 6, 8, 52, paint, r);
        Tag(c, 14, 20, 40, tagPaints[(s + 2) % tagPaints.Length], r);
        c.Line(8, 4, 12, 1, paint, 1);
        c.Line(12, 1, 16, 4, paint, 1);
        c.Rect(30, gy - 2, 3, 2, paint.WithAlpha(0.7f));
    }

    public static void PipeBundle(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        int gy = Ground(c);
        StreetRamp[] pipes = [StreetRamp.Hex(0x5a6068), StreetRamp.Hex(0x8a5a3a), StreetRamp.Hex(0x4a5a6a), StreetRamp.Hex(0x6a6a52)];
        for (int i = 0; i < 4; i++)
        {
            int y = 4 + (i * 8);
            StreetPaint.HCyl(c, 0, y, 84, 7, pipes[(i + s) % pipes.Length]);
            for (int x = 10 + (i * 5); x < 80; x += 22)
            {
                c.Rect(x, y - 1, 3, 9, StreetPalette.IronDark.Mid);
            }
        }

        c.Rect(54, gy - 10, 2, 8, StreetPalette.Hex(0x3a6a8a).WithAlpha(0.7f));
        c.Ellipse(50, gy - 5, 10, 4, StreetPalette.Hex(0x2e4a58).WithAlpha(0.8f));
        StreetPaint.Blotch(c, 20, 14, 9, 8, StreetPalette.Rust.Mid, r, 1f);
        c.Outline(StreetPalette.Outline);
    }

    public static void DripDecal(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        c.Ellipse(1, 3, 24, 9, StreetPalette.Hex(0x1e2c34).WithAlpha(0.7f));
        c.Ellipse(5, 5, 16, 5, StreetPalette.Hex(0x34505e).WithAlpha(0.85f));
        c.Ellipse(9, 6, 8, 3, StreetPalette.Hex(0x7aa0b0).WithAlpha(0.45f));
        c.Set(13, 2, StreetPalette.Hex(0x8ab0c0));
        c.Set(13, 3, StreetPalette.Hex(0x5a8090));
    }
}
