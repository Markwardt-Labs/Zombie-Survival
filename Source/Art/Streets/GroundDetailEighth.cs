namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the seventh round ground marks: road surfaces for the districts (cobbles, concrete slabs, gravel, boardwalk), repairs, tram rails, a gutter drain, puddle shapes and decals. Every mark is a soft overlay with alpha, so the road shows through.</summary>
internal static class GroundDetailEighth
{
    /// <summary>Paints one of the seventh round marks.</summary>
    public static PixelCanvas Mark(GroundMark mark)
    {
        if (mark >= GroundMark.ChalkArrows)
        {
            return GroundDetailNinth.Mark(mark);
        }

        RandomNumberGenerator r = StreetPalette.Random(2300 + (int)mark);
        switch (mark)
        {
            case GroundMark.CobbleRoad:
                {
                    PixelCanvas c = new(84, 40);
                    for (int row = 0; row < 8; row++)
                    {
                        int off = row % 2 * 5;
                        for (int x = -off; x < 84; x += 10)
                        {
                            int inset = row is 0 or 7 ? 2 : 0;
                            Color stone = StreetPalette.Hex(r.Randf() < 0.5f ? 0x5e5c64 : 0x6e6a70).Mixed(StreetPalette.Hex(0x4a4650), r.Randf() * 0.4f);
                            c.Rect(Math.Max(0, x) + 1, (row * 5) + inset, Math.Min(8, 84 - Math.Max(0, x)), 4 - inset, stone.WithAlpha(0.92f));
                            c.Rect(Math.Max(0, x) + 1, (row * 5) + inset, Math.Min(8, 84 - Math.Max(0, x)), 1, stone.Lightened(0.2f).WithAlpha(0.9f));
                        }
                    }

                    return c;
                }

            case GroundMark.ConcreteSlabs:
                {
                    PixelCanvas c = new(96, 44);
                    Color slab = StreetPalette.Hex(0x7c7c82).WithAlpha(0.55f);
                    c.Rect(0, 0, 96, 44, slab);
                    Color joint = StreetPalette.Hex(0x1e1e24).WithAlpha(0.8f);
                    c.Rect(0, 21, 96, 2, joint);
                    c.Rect(0, 0, 96, 1, joint);
                    c.Rect(0, 43, 96, 1, joint);
                    foreach (int x in new[] { 0, 47, 95 })
                    {
                        c.Rect(x, 0, 2, 22, joint);
                    }

                    foreach (int x in new[] { 24, 71 })
                    {
                        c.Rect(x, 22, 2, 22, joint);
                    }

                    for (int i = 0; i < 40; i++)
                    {
                        c.Set(r.RandiRange(2, 93), r.RandiRange(2, 41), StreetPalette.Hex(r.Randf() < 0.5f ? 0x9a9aa0 : 0x5a5a62).WithAlpha(0.6f));
                    }

                    c.Line(8, 6, 16, 14, StreetPalette.Hex(0x2a2a30).WithAlpha(0.7f), 1);
                    return c;
                }

            case GroundMark.GravelScatter:
                {
                    PixelCanvas c = new(70, 36);
                    for (int i = 0; i < 160; i++)
                    {
                        float a = r.Randf() * MathF.Tau;
                        float d = MathF.Sqrt(r.Randf());
                        int x = 35 + (int)(MathF.Cos(a) * d * 33f);
                        int y = 18 + (int)(MathF.Sin(a) * d * 16f);
                        Color g = StreetPalette.Hex(new[] { 0x8a8478, 0x6a665e, 0xa09a8a, 0x544e48 }[r.RandiRange(0, 3)]);
                        c.Set(x, y, g.WithAlpha(0.9f));
                        if (i % 3 == 0)
                        {
                            c.Set(x + 1, y, g.Shadowed(0.2f).WithAlpha(0.8f));
                        }
                    }

                    return c;
                }

            case GroundMark.Boardwalk:
                {
                    PixelCanvas c = new(110, 18);
                    for (int row = 0; row < 3; row++)
                    {
                        c.Rect(0, row * 6, 110, 5, StreetPalette.Hex(0x7a5c3e).WithAlpha(0.95f));
                        c.Rect(0, row * 6, 110, 1, StreetPalette.Hex(0x9a7a56).WithAlpha(0.95f));
                        c.Rect(0, (row * 6) + 5, 110, 1, StreetPalette.Hex(0x2e2218).WithAlpha(0.9f));
                        for (int x = 7 + (row * 11); x < 108; x += 31)
                        {
                            c.Rect(x, row * 6, 1, 5, StreetPalette.Hex(0x2e2218).WithAlpha(0.9f));
                        }
                    }

                    for (int x = 4; x < 108; x += 26)
                    {
                        c.Set(x, 2, StreetPalette.Hex(0x4a4a50));
                        c.Set(x + 2, 8, StreetPalette.Hex(0x4a4a50));
                        c.Set(x + 1, 14, StreetPalette.Hex(0x4a4a50));
                    }

                    return c;
                }

            case GroundMark.RoadRepair:
                {
                    PixelCanvas c = new(100, 10);
                    Color fresh = StreetPalette.Hex(0x2a2a32).WithAlpha(0.88f);
                    c.Rect(0, 1, 100, 8, fresh);
                    c.Rect(0, 1, 100, 1, StreetPalette.Hex(0x5a5a66).WithAlpha(0.6f));
                    c.Rect(0, 8, 100, 1, StreetPalette.Hex(0x0e0e12).WithAlpha(0.8f));
                    for (int x = 0; x < 100; x += 2)
                    {
                        c.Set(x, 1 + ((x * 7) % 3 == 0 ? 1 : 0), StreetPalette.Hex(0x3a3a44).WithAlpha(0.8f));
                    }

                    for (int i = 0; i < 24; i++)
                    {
                        c.Set(r.RandiRange(1, 98), r.RandiRange(2, 7), StreetPalette.Hex(0x3e3e48).WithAlpha(0.8f));
                    }

                    return c;
                }

            case GroundMark.TramRails:
                {
                    PixelCanvas c = new(128, 16);
                    for (int x = 2; x < 128; x += 8)
                    {
                        c.Rect(x, 1, 3, 14, StreetPalette.Hex(0x4a3a2c).WithAlpha(0.75f));
                    }

                    foreach (int y in new[] { 3, 11 })
                    {
                        c.Rect(0, y, 128, 2, StreetPalette.Hex(0x7a7e8a).WithAlpha(0.95f));
                        c.Rect(0, y, 128, 1, StreetPalette.Hex(0xb0b4c0).WithAlpha(0.95f));
                        c.Rect(0, y + 2, 128, 1, StreetPalette.Hex(0x14141a).WithAlpha(0.7f));
                    }

                    return c;
                }

            case GroundMark.GutterDrain:
                {
                    PixelCanvas c = new(40, 10);
                    c.Rect(0, 3, 40, 6, StreetPalette.Hex(0x12121a).WithAlpha(0.5f));
                    c.Rect(6, 1, 26, 8, StreetPalette.Hex(0x1a1a22).WithAlpha(0.9f));
                    for (int x = 8; x < 31; x += 3)
                    {
                        c.Rect(x, 2, 1, 6, StreetPalette.Hex(0x6a6e7a).WithAlpha(0.9f));
                    }

                    c.Rect(6, 1, 26, 1, StreetPalette.Hex(0x8a8e9a).WithAlpha(0.9f));
                    for (int i = 0; i < 8; i++)
                    {
                        c.Set(r.RandiRange(1, 38), r.RandiRange(3, 8), StreetPalette.Hex(0x4a3a24).WithAlpha(0.8f));
                    }

                    return c;
                }

            case GroundMark.PuddleLong:
                {
                    PixelCanvas c = new(64, 12);
                    Color water = StreetPalette.Hex(0x3a4a5a).WithAlpha(0.6f);
                    c.Polygon([new(1, 6), new(10, 2), new(26, 4), new(40, 1), new(56, 3), new(62, 6), new(52, 10), new(34, 8), new(18, 10), new(6, 9)], water);
                    c.Line(8, 5, 20, 4, StreetPalette.Hex(0x9ab4c8).WithAlpha(0.55f), 1);
                    c.Line(36, 3, 52, 4, StreetPalette.Hex(0x9ab4c8).WithAlpha(0.45f), 1);
                    return c;
                }

            case GroundMark.PuddleRing:
                {
                    PixelCanvas c = new(30, 14);
                    c.Ellipse(1, 1, 28, 12, StreetPalette.Hex(0x3a4a5a).WithAlpha(0.55f));
                    for (int ring = 1; ring <= 2; ring++)
                    {
                        int w = 6 + (ring * 6);
                        int h = 2 + (ring * 2);
                        c.Ellipse(15 - (w / 2), 7 - (h / 2), w, h, StreetPalette.Hex(0xb4cce0).WithAlpha(0.28f));
                    }

                    c.Ellipse(13, 6, 4, 2, StreetPalette.Hex(0x2a3a4a).WithAlpha(0.6f));
                    return c;
                }

            case GroundMark.PuddleChain:
                {
                    PixelCanvas c = new(70, 14);
                    Color water = StreetPalette.Hex(0x3a4a5a).WithAlpha(0.58f);
                    c.Ellipse(1, 3, 18, 8, water);
                    c.Ellipse(24, 1, 22, 11, water);
                    c.Ellipse(50, 4, 18, 8, water);
                    c.Rect(18, 7, 7, 2, water);
                    c.Rect(45, 7, 6, 2, water);
                    c.Line(28, 4, 40, 3, StreetPalette.Hex(0x9ab4c8).WithAlpha(0.5f), 1);
                    return c;
                }

            case GroundMark.SandDrift:
                {
                    PixelCanvas c = new(60, 16);
                    Color sand = StreetPalette.Hex(0xc8b080);
                    c.Polygon([new(1, 12), new(10, 6), new(24, 3), new(40, 4), new(54, 8), new(59, 13), new(30, 15)], sand.WithAlpha(0.8f));
                    for (int x = 4; x < 56; x += 3)
                    {
                        c.Set(x, 5 + (int)(MathF.Sin(x * 0.4f) * 2f) + 3, sand.Lightened(0.15f).WithAlpha(0.9f));
                    }

                    for (int i = 0; i < 20; i++)
                    {
                        c.Set(r.RandiRange(4, 56), r.RandiRange(6, 13), sand.Shadowed(0.2f).WithAlpha(0.8f));
                    }

                    return c;
                }

            case GroundMark.PaintSpill:
                {
                    PixelCanvas c = new(34, 16);
                    Color paint = StreetPalette.Hex(new[] { 0xc03a34, 0xd8b020, 0x3a78c8 }[r.RandiRange(0, 2)]);
                    c.Polygon([new(3, 8), new(8, 3), new(18, 2), new(28, 5), new(32, 10), new(24, 14), new(10, 13)], paint.WithAlpha(0.85f));
                    c.Line(6, 5, 16, 4, paint.Lightened(0.35f).WithAlpha(0.8f), 1);
                    c.Line(26, 12, 33, 15, paint.WithAlpha(0.7f), 1);
                    c.Rect(30, 2, 3, 2, paint.Shadowed(0.2f).WithAlpha(0.9f));
                    return c;
                }

            case GroundMark.FeatherScatter:
                {
                    PixelCanvas c = new(30, 14);
                    for (int i = 0; i < 6; i++)
                    {
                        int x = 2 + (i * 4) + r.RandiRange(0, 2);
                        int y = 2 + r.RandiRange(0, 8);
                        Color f = i % 2 == 0 ? StreetPalette.Hex(0xe8e4dc) : StreetPalette.Hex(0x8a8a90);
                        c.Line(x, y, x + 3, y + 1, f.WithAlpha(0.9f), 1);
                        c.Set(x + 1, y - 1, f.WithAlpha(0.7f));
                    }

                    return c;
                }

            case GroundMark.ShellScatter:
                {
                    PixelCanvas c = new(36, 14);
                    for (int i = 0; i < 12; i++)
                    {
                        int x = r.RandiRange(1, 32);
                        int y = r.RandiRange(1, 11);
                        c.Rect(x, y, 3, 1, StreetPalette.Hex(0xc8a040).WithAlpha(0.95f));
                        c.Set(x, y, StreetPalette.Hex(0xf0d878).WithAlpha(0.95f));
                    }

                    return c;
                }

            default:
                {
                    PixelCanvas c = new(40, 26);
                    c.Polygon([new(4, 20), new(2, 10), new(10, 3), new(24, 2), new(36, 8), new(38, 18), new(24, 24), new(12, 24)], StreetPalette.Hex(0x4a5a2a).WithAlpha(0.35f));
                    for (int i = 0; i < 40; i++)
                    {
                        int x = r.RandiRange(4, 36);
                        int y = r.RandiRange(4, 22);
                        c.Line(x, y, x + r.RandiRange(-2, 2), y - 2, StreetPalette.Hex(r.Randf() < 0.5f ? 0x5a7a30 : 0x7a6a3a).WithAlpha(0.8f), 1);
                    }

                    return c;
                }
        }
    }
}
