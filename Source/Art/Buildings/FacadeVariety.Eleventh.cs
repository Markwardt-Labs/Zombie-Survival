namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    /// <summary>The round eleven details, from a random of its own and run last so nothing older moves: quarantine notices, spray painted search marks, taped windows, window air conditioners, wall dishes, sandbags under the sills, a ghost sign and washing hung between windows on the walls, and a roof garden, a water tank, an antenna mast or a makeshift lookout on the roof. Every mark is unreadable, only the shape of a notice or a sign.</summary>
    private static void EleventhPass(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 2654435761UL) + 1111UL };
        r.Randi();
        QuarantineNotice(f, r);
        SearchMark(f, r);
        TapedWindows(f, r);
        WindowAirConditioner(f, r);
        WallDish(f, r);
        SandbagSill(f, r);
        GhostSign(f, r);
        HungWashing(f, r);
        RoofEleventh(f, r);
    }

    private static bool Spot(FacadeContext f, RandomNumberGenerator r, int w, int h, int fromAbove, int toAbove, out int x, out int y)
    {
        for (int attempt = 0; attempt < 8; attempt++)
        {
            x = r.RandiRange(6, Math.Max(7, f.W - w - 7));
            y = f.Ground - r.RandiRange(fromAbove, Math.Max(fromAbove, toAbove)) - h;
            if (y > 2 && Plain(f, x, y, w, h))
            {
                return true;
            }
        }

        x = 0;
        y = 0;
        return false;
    }

    private static void QuarantineNotice(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.3f || f.H < 60 || !Spot(f, r, 16, 14, 30, 44, out int x, out int y))
        {
            return;
        }

        Color paper = new(0.84f, 0.82f, 0.74f);
        for (int i = 0; i < 3; i++)
        {
            int px = x + (i * 5) + r.RandiRange(0, 1);
            int py = y + (i % 2 * 3) + r.RandiRange(0, 1);
            Color sheet = i % 2 == 0 ? paper : paper.Darkened(0.1f);
            f.C.Rect(px, py, 7, 9, sheet);
            for (int line = 0; line < 3; line++)
            {
                f.C.Rect(px + 1, py + 2 + (line * 2), 5 - (line % 2), 1, new Color(0.3f, 0.28f, 0.3f));
            }
        }

        f.C.Rect(x + 2, y + 1, 3, 2, new Color(0.76f, 0.2f, 0.18f));
        f.C.Line(x, y + 12, x + 15, y + 2, new Color(0.88f, 0.7f, 0.12f));
        f.C.Line(x, y + 11, x + 15, y + 1, new Color(0.18f, 0.16f, 0.2f));
        f.Use(x, y, 16, 14);
        f.Features.Add("notice");
    }

    private static void SearchMark(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.2f || f.H < 50 || !Spot(f, r, 14, 14, 20, 40, out int x, out int y))
        {
            return;
        }

        Color paint = new(0.9f, 0.42f, 0.12f);
        f.C.Line(x + 2, y + 2, x + 11, y + 11, paint);
        f.C.Line(x + 3, y + 2, x + 12, y + 11, paint);
        f.C.Line(x + 11, y + 2, x + 2, y + 11, paint);
        f.C.Line(x + 12, y + 2, x + 3, y + 11, paint);
        for (int i = 0; i < 4; i++)
        {
            int bx = i switch { 0 => x + 5, 1 => x + 10, 2 => x + 5, _ => x + 0 };
            int by = i switch { 0 => y, 1 => y + 5, 2 => y + 11, _ => y + 5 };
            f.C.Rect(bx, by, 3, 2, paint);
            f.C.Set(bx + 1, by + r.RandiRange(0, 1), paint.Darkened(0.3f));
        }

        f.C.Set(x + 4, y + 13, paint.WithAlpha(0.6f));
        f.C.Set(x + 9, y + 12, paint.WithAlpha(0.6f));
        f.Use(x, y, 14, 14);
        f.Features.Add("search");
    }

    private static void TapedWindows(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.25f)
        {
            return;
        }

        Color tape = new(0.82f, 0.76f, 0.6f);
        int done = 0;
        foreach (FacadeOpening window in f.Openings.Where(o => o.Width is >= 7 and <= 40 && o.Height >= 8).ToList())
        {
            if (done >= 3 || r.Randf() > 0.5f)
            {
                continue;
            }

            int x = window.CenterX - (window.Width / 2);
            int right = x + window.Width - 1;
            int bottom = window.Top + window.Height - 1;
            if (!f.C.In(x, window.Top) || !f.C.In(right, bottom))
            {
                continue;
            }

            f.Veil(0.2f, () =>
            {
                f.C.Line(x, window.Top, right, bottom, tape);
                f.C.Line(right, window.Top, x, bottom, tape);
                f.C.Line(x, window.Top + 1, right, bottom + 1 > f.H - 1 ? bottom : bottom + 1, tape.Darkened(0.2f));
            });
            done++;
        }

        if (done > 0)
        {
            f.Features.Add("tape");
        }
    }

    private static void WindowAirConditioner(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.25f)
        {
            return;
        }

        int done = 0;
        foreach (FacadeOpening window in f.Openings.Where(o => !o.Shop && o.Width is >= 8 and <= 30 && o.Top + o.Height < f.H - 36).ToList())
        {
            if (done >= 2 || r.Randf() > 0.4f)
            {
                continue;
            }

            int w = Math.Min(12, window.Width);
            int x = window.CenterX - (w / 2);
            int y = window.Top + window.Height + 1;
            if (!Plain(f, x, y, w, 7))
            {
                continue;
            }

            Color box = new(0.78f, 0.78f, 0.74f);
            f.Veil(0f, () =>
            {
                f.C.Rect(x, y, w, 6, box);
                f.C.Rect(x, y, w, 1, box.Lightened(0.2f));
                f.C.Rect(x, y + 5, w, 1, box.Darkened(0.3f));
                for (int vent = 2; vent < w - 1; vent += 2)
                {
                    f.C.Rect(x + vent, y + 2, 1, 2, box.Darkened(0.4f));
                }

                f.C.Rect(x + (w / 2), y + 6, 1, 1, new Color(0.4f, 0.5f, 0.6f));
            });
            f.Use(x, y, w, 7);
            done++;
        }

        if (done > 0)
        {
            f.Features.Add("aircon");
        }
    }

    private static void WallDish(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.2f || f.H < 70 || !Spot(f, r, 9, 9, 40, 70, out int x, out int y))
        {
            return;
        }

        Color dish = new(0.8f, 0.8f, 0.78f);
        f.C.Ellipse(x, y, 9, 8, dish.Darkened(0.3f));
        f.C.Ellipse(x, y, 8, 7, dish);
        f.C.Ellipse(x + 2, y + 2, 4, 3, dish.Darkened(0.2f));
        f.C.Line(x + 4, y + 4, x + 8, y + 1, new Color(0.3f, 0.3f, 0.34f));
        f.C.Rect(x + 4, y + 7, 1, 2, new Color(0.34f, 0.34f, 0.38f));
        f.Use(x, y, 9, 9);
        f.Features.Add("dish");
    }

    private static void SandbagSill(FacadeContext f, RandomNumberGenerator r)
    {
        float chance = f.Ruin switch { 0 => 0.06f, 1 => 0.14f, _ => 0.22f };
        if (r.Randf() > chance || f.District is not (District.Military or District.Medical or District.Downtown or District.Industrial or null))
        {
            return;
        }

        int w = r.RandiRange(22, 36);
        for (int attempt = 0; attempt < 8; attempt++)
        {
            int x = r.RandiRange(6, Math.Max(7, f.W - w - 7));
            int y = f.Ground - 15;
            if (!Plain(f, x, y, w, 9))
            {
                continue;
            }

            Color bag = new(0.62f, 0.56f, 0.4f);
            for (int row = 0; row < 2; row++)
            {
                int offset = row % 2 == 0 ? 0 : 4;
                for (int bx = x - offset; bx < x + w - 2; bx += 8)
                {
                    int left = Math.Max(x, bx);
                    int width = Math.Min(7, x + w - left);
                    if (width < 3)
                    {
                        continue;
                    }

                    int by = y + 1 + (row * 4);
                    Color tone = bag.Darkened(r.Randf() * 0.15f);
                    f.C.Rect(left, by, width, 4, tone);
                    f.C.Rect(left, by, width, 1, tone.Lightened(0.2f));
                    f.C.Rect(left, by + 3, width, 1, tone.Darkened(0.3f));
                    f.C.Set(left + (width / 2), by + 2, tone.Darkened(0.25f));
                }
            }

            f.Use(x, y, w, 9);
            f.Features.Add("sandbags");
            return;
        }
    }

    private static void GhostSign(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.15f || f.H < 70 || !Spot(f, r, 28, 14, 56, 90, out int x, out int y))
        {
            return;
        }

        Color paint = new(0.9f, 0.86f, 0.74f);
        f.C.Rect(x, y, 28, 14, paint.WithAlpha(0.14f));
        f.C.Frame(x, y, 28, 14, paint.WithAlpha(0.22f));
        for (int i = 0; i < 6; i++)
        {
            int gx = x + 2 + (i * 4);
            f.C.Rect(gx, y + 3, 3, 8, paint.WithAlpha(0.2f - (i % 3 * 0.04f)));
            f.C.Rect(gx + 1, y + 5, 1, 3, new Color(0f, 0f, 0f, 0.1f));
        }

        f.Use(x, y, 28, 14);
        f.Features.Add("ghostsign");
    }

    private static void HungWashing(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.2f || f.H < 80)
        {
            return;
        }

        List<FacadeOpening> row = [.. f.Openings.Where(o => !o.Shop && o.Width >= 7 && o.Top + o.Height < f.H - 36).OrderBy(o => o.CenterX)];
        for (int i = 0; i + 1 < row.Count; i++)
        {
            FacadeOpening a = row[i];
            FacadeOpening b = row[i + 1];
            if (Math.Abs(a.Top - b.Top) > 3)
            {
                continue;
            }

            int x0 = a.CenterX + (a.Width / 2) + 2;
            int x1 = b.CenterX - (b.Width / 2) - 2;
            int y = a.Top + 2;
            if (x1 - x0 < 10 || x1 - x0 > 40 || !Plain(f, x0, y, x1 - x0, 12))
            {
                continue;
            }

            Color rope = new(0.2f, 0.2f, 0.22f);
            f.C.Line(x0, y, x1, y + 1, rope);
            Color[] cloth = [new(0.86f, 0.86f, 0.82f), new(0.72f, 0.3f, 0.26f), new(0.3f, 0.46f, 0.7f), new(0.9f, 0.78f, 0.3f)];
            for (int cx = x0 + 2; cx < x1 - 2; cx += 4)
            {
                Color piece = cloth[r.RandiRange(0, cloth.Length - 1)];
                int drop = r.RandiRange(3, 6);
                f.C.Rect(cx, y + 1, 3, drop, piece);
                f.C.Rect(cx, y + 1, 3, 1, piece.Lightened(0.25f));
            }

            f.Use(x0, y, x1 - x0, 12);
            f.Features.Add("washing");
            return;
        }
    }

    private static void RoofEleventh(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.H < 70 || r.Randf() > 0.4f)
        {
            return;
        }

        int kind = r.RandiRange(0, 3);
        int width = kind switch { 0 => 24, 1 => 14, 2 => 10, _ => 16 };
        int height = kind switch { 0 => 9, 1 => 20, 2 => 26, _ => 22 };
        if (!FlatSpot(f, r, width, height, out int x, out int top))
        {
            return;
        }

        Color wood = new(0.5f, 0.38f, 0.26f);
        Color dark = new(0.2f, 0.2f, 0.24f);
        Color metal = new(0.5f, 0.52f, 0.56f);
        switch (kind)
        {
            case 0:
                for (int bed = 0; bed < 2; bed++)
                {
                    int bx = x + (bed * 12);
                    f.C.Rect(bx, top - 4, 11, 4, wood);
                    f.C.Rect(bx, top - 4, 11, 1, wood.Lightened(0.2f));
                    f.C.Rect(bx + 1, top - 5, 9, 1, new Color(0.28f, 0.2f, 0.14f));
                    for (int plant = 0; plant < 4; plant++)
                    {
                        int px = bx + 1 + (plant * 3);
                        int ph = 3 + ((plant + bed + r.RandiRange(0, 2)) % 3);
                        f.C.Rect(px, top - 5 - ph, 2, ph, new Color(0.24f, 0.5f, 0.26f));
                        f.C.Set(px + 1, top - 6 - ph, plant % 2 == 0 ? new Color(0.9f, 0.4f, 0.3f) : new Color(0.9f, 0.84f, 0.3f));
                    }
                }

                break;
            case 1:
                f.C.Rect(x + 1, top - 7, 2, 7, wood.Darkened(0.2f));
                f.C.Rect(x + 11, top - 7, 2, 7, wood.Darkened(0.2f));
                f.C.Line(x + 2, top - 6, x + 11, top - 2, wood.Darkened(0.3f));
                f.C.Rect(x, top - 8, 14, 1, dark);
                f.C.Rect(x + 1, top - 17, 12, 9, wood);
                for (int stave = 0; stave < 12; stave += 3)
                {
                    f.C.Rect(x + 1 + stave, top - 17, 1, 9, wood.Darkened(0.2f));
                }

                f.C.Rect(x + 1, top - 15, 12, 1, metal);
                f.C.Rect(x + 1, top - 11, 12, 1, metal);
                f.C.Polygon([new(x, top - 17), new(x + 7, top - 20), new(x + 14, top - 17)], wood.Darkened(0.3f));
                break;
            case 2:
                f.C.Rect(x + 4, top - 24, 2, 24, metal);
                for (int bar = 0; bar < 3; bar++)
                {
                    int w = 8 - (bar * 2);
                    f.C.Rect(x + 5 - (w / 2), top - 22 + (bar * 5), w, 1, metal.Lightened(0.15f));
                }

                f.C.Rect(x + 3, top - 26, 4, 2, new Color(0.7f, 0.2f, 0.2f));
                f.C.Line(x + 4, top - 12, x, top - 1, dark);
                f.C.Line(x + 5, top - 12, x + 9, top - 1, dark);
                break;
            default:
                f.C.Rect(x, top - 3, 2, 3, wood.Darkened(0.2f));
                f.C.Rect(x + 14, top - 3, 2, 3, wood.Darkened(0.2f));
                f.C.Rect(x, top - 12, 2, 9, wood);
                f.C.Rect(x + 14, top - 12, 2, 9, wood);
                f.C.Rect(x - 1, top - 12, 18, 2, wood.Lightened(0.1f));
                f.C.Rect(x + 1, top - 17, 14, 5, wood.Darkened(0.1f));
                f.C.Rect(x + 3, top - 16, 10, 2, dark);
                f.C.Polygon([new(x - 1, top - 17), new(x + 8, top - 22), new(x + 17, top - 17)], new Color(0.34f, 0.44f, 0.5f));
                f.C.Line(x + 2, top - 8, x + 13, top - 5, wood.Darkened(0.3f));
                break;
        }

        f.AddRoofItem(kind switch { 0 => "RoofGarden", 1 => "WaterTank", 2 => "Antenna", _ => "Lookout" }, x, width, top, top - height);
        f.Use(x - 1, top - height - 1, width + 2, height + 1);
    }
}
