namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    private static readonly Color[] tarpColors = [new(0.26f, 0.44f, 0.62f), new(0.5f, 0.52f, 0.34f), new(0.64f, 0.3f, 0.24f), new(0.7f, 0.7f, 0.72f)];

    /// <summary>The round six leftovers, from a random of its own and run last: more roof clutter (solar panels, chimneys, tarps, clotheslines, pigeon coops, stair bulkheads), ivy up a plain wall, district tags and fuse boxes. Nothing is drawn over anything already used.</summary>
    private static void SeventhPass(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 374761393UL) + 271UL };
        r.Randi();
        RoofClutter(f, r);
        Ivy(f, r);
        DistrictTag(f, r);
        FuseBox(f, r);
    }

    private static void RoofClutter(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.H < 70 || r.Randf() > 0.45f)
        {
            return;
        }

        int kind = r.RandiRange(0, 5);
        int variant = r.RandiRange(0, 3);
        int width = kind switch { 0 => 24, 1 => 8, 2 => 14, 3 => 26, 4 => 14, _ => 12 };
        int height = kind switch { 0 => 7, 1 => 14, 2 => 7, 3 => 14, 4 => 9, _ => 10 };
        if (!FlatSpot(f, r, width, height, out int x, out int top))
        {
            return;
        }

        Color metal = new(0.4f, 0.42f, 0.46f);
        Color dark = new(0.2f, 0.2f, 0.24f);
        switch (kind)
        {
            case 0:
                for (int i = 0; i < 3; i++)
                {
                    int px = x + (i * 8);
                    f.C.Polygon([new(px, top - 1), new(px + 6, top - 1), new(px + 7, top - 7), new(px + 1, top - 7)], new Color(0.14f, 0.2f, 0.36f));
                    f.C.Line(px + 1, top - 4, px + 6, top - 4, new Color(0.34f, 0.44f, 0.62f));
                    f.C.Line(px + 3, top - 7, px + 3, top - 1, new Color(0.34f, 0.44f, 0.62f));
                    f.C.Rect(px + 3, top - 1, 1, 1, metal);
                }

                break;
            case 1:
                Color brick = variant % 2 == 0 ? new Color(0.5f, 0.28f, 0.22f) : new Color(0.4f, 0.34f, 0.32f);
                f.C.Rect(x + 1, top - 12, 6, 12, brick);
                f.C.Rect(x, top - 14, 8, 2, new Color(0.62f, 0.6f, 0.58f));
                f.C.Rect(x + 2, top - 14, 4, 1, dark);
                f.C.Line(x + 2, top - 8, x + 5, top - 8, brick.Darkened(0.2f));
                break;
            case 2:
                Color tarp = tarpColors[variant];
                f.C.Polygon([new(x, top), new(x + 2, top - 6), new(x + 8, top - 7), new(x + 13, top - 4), new(x + 14, top)], tarp);
                f.C.Line(x + 2, top - 5, x + 7, top - 1, tarp.Darkened(0.25f));
                f.C.Line(x + 8, top - 6, x + 12, top - 1, tarp.Lightened(0.15f));
                f.C.Rect(x + 4, top - 8, 3, 2, new Color(0.46f, 0.34f, 0.22f));
                break;
            case 3:
                f.C.Rect(x, top - 14, 1, 14, metal);
                f.C.Rect(x + 25, top - 14, 1, 14, metal);
                f.C.Line(x, top - 13, x + 25, top - 11, new Color(0.8f, 0.8f, 0.78f));
                for (int i = 0; i < 4; i++)
                {
                    int cx = x + 3 + (i * 6);
                    Color cloth = sprayColors[(variant + i) % sprayColors.Length];
                    f.C.Rect(cx, top - 12 + (i / 2), 4, 5 - (i % 2), cloth);
                }

                break;
            case 4:
                f.C.Rect(x, top - 6, 14, 6, new Color(0.46f, 0.34f, 0.24f));
                f.C.Polygon([new(x - 1, top - 6), new(x + 7, top - 9), new(x + 15, top - 6)], new Color(0.34f, 0.26f, 0.2f));
                f.C.Rect(x + 3, top - 4, 3, 3, dark);
                f.C.Rect(x + 8, top - 4, 3, 3, dark);
                f.C.Rect(x + 11, top - 9, 2, 2, new Color(0.7f, 0.7f, 0.74f));
                break;
            default:
                f.C.Rect(x, top - 9, 12, 9, new Color(0.54f, 0.52f, 0.5f));
                f.C.Rect(x - 1, top - 10, 14, 2, new Color(0.38f, 0.37f, 0.38f));
                f.C.Rect(x + 3, top - 7, 5, 7, dark);
                f.C.Rect(x + 7, top - 3, 1, 1, new Color(0.84f, 0.74f, 0.3f));
                break;
        }

        f.AddRoofItem(kind switch { 0 => "Solar", 1 => "Bulkhead", 2 => "Tarp", 3 => "Clothesline", 4 => "Coop", _ => "Hatch" }, x, width, top, top - height);
        f.Use(x - 1, top - height - 1, width + 2, height + 1);
    }

    private static void Ivy(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.2f || f.H < 90 || f.Ruin == 0 && r.Randf() > 0.5f)
        {
            return;
        }

        int w = 7;
        int h = r.RandiRange(26, 56);
        for (int attempt = 0; attempt < 8; attempt++)
        {
            int x = r.RandiRange(6, Math.Max(7, f.W - w - 7));
            int y = f.Ground - 8 - h;
            if (!Plain(f, x, y, w, h))
            {
                continue;
            }

            Color leaf = new(0.2f, 0.4f + (r.Randf() * 0.14f), 0.22f);
            Color deep = leaf.Darkened(0.3f);
            int vx = x + 3;
            for (int py = y + h - 1; py >= y; py--)
            {
                vx = Math.Clamp(vx + (r.Randf() < 0.3f ? r.RandiRange(-1, 1) : 0), x, x + w - 1);
                f.C.SetOver(vx, py, deep);
                int reach = Math.Clamp(((py - y) * 3 / h) + 1, 1, 3);
                if (r.Randf() < 0.55f)
                {
                    int lx = Math.Clamp(vx + r.RandiRange(-reach, reach), x, x + w - 1);
                    f.C.SetOver(lx, py, leaf);
                    if (r.Randf() < 0.4f)
                    {
                        f.C.SetOver(Math.Clamp(lx + 1, x, x + w - 1), py, leaf.Lightened(0.12f));
                    }
                }
            }

            f.Use(x, y, w, h);
            return;
        }
    }

    private static void DistrictTag(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.District is not { } district || r.Randf() > 0.3f)
        {
            return;
        }

        for (int attempt = 0; attempt < 8; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - 17));
            int y = f.Ground - r.RandiRange(22, 44);
            if (!Plain(f, x, y, 9, 9))
            {
                continue;
            }

            Color c = district switch
            {
                District.Downtown => new Color(0.2f, 0.86f, 0.9f),
                District.Industrial => new Color(0.92f, 0.8f, 0.2f),
                District.Waterfront => new Color(0.3f, 0.5f, 0.9f),
                District.Military => new Color(0.82f, 0.2f, 0.2f),
                District.Medical => new Color(0.3f, 0.82f, 0.46f),
                District.OldTown => new Color(0.1f, 0.1f, 0.12f),
                District.Midtown => new Color(0.9f, 0.4f, 0.7f),
                _ => new Color(0.96f, 0.96f, 0.92f),
            };
            switch (district)
            {
                case District.Downtown:
                    f.C.Line(x, y + 8, x + 4, y, c);
                    f.C.Line(x + 4, y, x + 8, y + 8, c);
                    f.C.Line(x + 2, y + 4, x + 6, y + 4, c);
                    break;
                case District.Industrial:
                    f.C.Frame(x + 1, y + 1, 7, 7, c);
                    f.C.Line(x + 1, y + 1, x + 7, y + 7, c);
                    break;
                case District.Waterfront:
                    f.C.Line(x + 4, y, x + 4, y + 8, c);
                    f.C.Line(x + 1, y + 6, x + 4, y + 8, c);
                    f.C.Line(x + 7, y + 6, x + 4, y + 8, c);
                    f.C.Line(x + 2, y + 2, x + 6, y + 2, c);
                    break;
                case District.Military:
                    f.C.Rect(x + 1, y + 1, 7, 2, c);
                    f.C.Rect(x + 1, y + 5, 7, 2, c);
                    break;
                case District.Medical:
                    f.C.Rect(x + 3, y, 3, 9, c);
                    f.C.Rect(x, y + 3, 9, 3, c);
                    break;
                case District.OldTown:
                    f.C.Ellipse(x, y, 9, 9, c);
                    f.C.Rect(x + 3, y + 3, 3, 3, f.Ink);
                    break;
                case District.Midtown:
                    f.C.Polygon([new(x + 4, y), new(x + 8, y + 4), new(x + 4, y + 8), new(x, y + 4)], c);
                    break;
                default:
                    f.C.Ellipse(x + 1, y, 7, 7, c);
                    f.C.Line(x + 4, y + 7, x + 4, y + 9, c);
                    break;
            }

            f.Use(x, y, 9, 9);
            return;
        }
    }

    private static void FuseBox(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.25f || f.H < 70)
        {
            return;
        }

        for (int attempt = 0; attempt < 8; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - 16));
            int y = f.Ground - r.RandiRange(26, 34);
            int conduit = r.RandiRange(8, 16);
            if (!Plain(f, x, y - conduit, 7, 8 + conduit))
            {
                continue;
            }

            Color box = new(0.46f, 0.5f, 0.5f);
            f.C.Rect(x, y, 7, 8, box);
            f.C.Frame(x, y, 7, 8, box.Darkened(0.35f));
            f.C.Rect(x + 5, y + 3, 1, 2, new Color(0.84f, 0.74f, 0.3f));
            f.C.Rect(x + 3, y - conduit, 1, conduit, new Color(0.3f, 0.3f, 0.34f));
            f.Use(x, y - conduit, 7, 8 + conduit);
            return;
        }
    }
}
