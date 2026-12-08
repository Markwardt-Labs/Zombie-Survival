namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    private static readonly Color[] escapeIrons = [new(0.2f, 0.21f, 0.25f), new(0.2f, 0.32f, 0.26f), new(0.34f, 0.2f, 0.16f), new(0.8f, 0.8f, 0.78f)];

    private static readonly Color[] canopyColors = [new(0.72f, 0.24f, 0.22f), new(0.2f, 0.4f, 0.36f), new(0.8f, 0.64f, 0.26f), new(0.22f, 0.3f, 0.52f), new(0.84f, 0.82f, 0.74f), new(0.26f, 0.26f, 0.3f)];

    /// <summary>The round four leftovers, from a random of its own and run last: fire escapes on more kinds of building and awnings over doors and shop windows. Nothing is drawn over anything already used, and nothing reaches the foot of the door.</summary>
    private static void FifthPass(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 668265263UL) + 131UL };
        r.Randi();
        if (f.Style == FacadeStyle.Plain)
        {
            FireEscapes(f, r);
        }

        DoorCanopy(f, r);
        ShopAwnings(f, r);
        UpperAwnings(f, r);
        if (f.Style == FacadeStyle.Plain)
        {
            SidePassage(f, r);
        }
    }

    private static bool EscapeKind(BuildingKind kind)
        => kind is BuildingKind.Office or BuildingKind.Hotel or BuildingKind.School or BuildingKind.Clinic or BuildingKind.Library or BuildingKind.Warehouse or BuildingKind.Hardware
            or BuildingKind.Bar or BuildingKind.Theater or BuildingKind.Bank or BuildingKind.PoliceStation or BuildingKind.Pharmacy or BuildingKind.Bakery or BuildingKind.CornerShop
            or BuildingKind.Brownstone or BuildingKind.Highrise or BuildingKind.Laundromat or BuildingKind.Garage;

    /// <summary>The chance of a fire escape by district: more on the old brick of Old Town, Industrial and Downtown, fewer in the suburbs and on the base.</summary>
    private static float EscapeChance(FacadeContext f)
    {
        float district = f.District switch
        {
            District.OldTown => 1.4f,
            District.Industrial => 1.5f,
            District.Downtown or District.Midtown => 1.2f,
            District.Medical => 0.8f,
            District.Waterfront => 0.7f,
            District.Military => 0.6f,
            District.Suburbs => 0.35f,
            _ => 1f,
        };
        return 0.34f * district * (UpperRows(f).Count >= 2 ? 1.25f : 1f);
    }

    /// <summary>Returns the rows of upper windows from the lowest up (the storeys <see cref="FacadeContext.Finish"/> will count, which has not run yet while the variety passes paint). A row has at least two windows.</summary>
    private static List<List<FacadeOpening>> UpperRows(FacadeContext f)
    {
        List<List<FacadeOpening>> rows = [];
        foreach (FacadeOpening o in f.Openings.Where(o => !o.Shop && !o.Stained && o.Height > 10 && o.Top + o.Height < f.H - 30).OrderByDescending(o => o.Top + (o.Height / 2)))
        {
            List<FacadeOpening>? row = rows.FirstOrDefault(x => Math.Abs((x[0].Top + (x[0].Height / 2)) - (o.Top + (o.Height / 2))) <= 12);
            if (row == null)
            {
                rows.Add([o]);
            }
            else
            {
                row.Add(o);
            }
        }

        return [.. rows.Where(x => x.Count >= 2).Take(3)];
    }

    private static bool OwnRect(FacadeOpening o, Rect2I used)
        => used.Position.X >= o.CenterX - (o.Width / 2) - 5 && used.End.X <= o.CenterX + ((o.Width + 1) / 2) + 5 && used.Position.Y >= o.Top - 5 && used.End.Y <= o.Top + o.Height + 10;

    /// <summary>Whether the block above a window is free of everything but the window's own reserved area.</summary>
    private static bool FreeAbove(FacadeContext f, FacadeOpening window, int x, int y, int w, int h)
    {
        Rect2I box = new(x - 1, y - 1, w + 2, h + 2);
        return f.Used.All(u => !u.Intersects(box) || OwnRect(window, u));
    }

    private static bool WindowRect(FacadeContext f, Rect2I used)
        => f.Openings.Any(o => used.Position.X >= o.CenterX - (o.Width / 2) - 5 && used.End.X <= o.CenterX + ((o.Width + 1) / 2) + 5 && used.Position.Y >= o.Top - 5 && used.End.Y <= o.Top + o.Height + 10);

    /// <summary>Whether a block of wall is solid and holds nothing but windows, so a fire escape can be drawn over it.</summary>
    private static bool EscapeRoom(FacadeContext f, int x, int y, int w, int h)
    {
        if (!SolidBox(f, x, y, w, h))
        {
            return false;
        }

        Rect2I box = new(x - 1, y - 1, w + 2, h + 2);
        return f.Used.All(u => !u.Intersects(box) || WindowRect(f, u));
    }

    /// <summary>Hangs a fire escape down a column of upper windows: a platform with a rail at the sill of each storey joined by zigzag stairs, and a short drop ladder (a full ladder on some) at the bottom. It stays clear of the door.</summary>
    private static void FireEscapes(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int style = r.RandiRange(0, 2);
        Color iron = escapeIrons[r.RandiRange(0, escapeIrons.Length - 1)];
        int pick = r.RandiRange(0, 7);
        if (!EscapeKind(f.Kind) || roll > EscapeChance(f))
        {
            return;
        }

        List<List<FacadeOpening>> rows = UpperRows(f);
        if (rows.Count == 0)
        {
            return;
        }

        if (f.Ruin >= 2)
        {
            iron = iron.Mixed(new Color(0.4f, 0.22f, 0.14f), 0.45f);
        }

        List<FacadeOpening> columns = [.. rows[0].Where(o => o.Width >= 8).OrderBy(o => o.CenterX)];
        int w = 26;
        for (int i = 0; i < columns.Count; i++)
        {
            FacadeOpening column = columns[(i + pick) % columns.Count];
            int x = column.CenterX - (w / 2);
            if (x < 4 || x + w > f.W - 4)
            {
                continue;
            }

            if (f.DoorX > 0 && Math.Abs(column.CenterX - f.DoorX) < (f.DoorW / 2) + (w / 2) + 6)
            {
                continue;
            }

            List<int> sills = [];
            for (int floor = rows.Count - 1; floor >= 0; floor--)
            {
                FacadeOpening? window = rows[floor].Where(o => Math.Abs(o.CenterX - column.CenterX) <= 10).OrderBy(o => Math.Abs(o.CenterX - column.CenterX)).FirstOrDefault();
                if (window != null)
                {
                    sills.Add(window.Top + window.Height);
                }
            }

            if (sills.Count == 0 || sills.Zip(sills.Skip(1), (a, b) => b - a).Any(d => d < 14))
            {
                continue;
            }

            int low = sills[^1];
            bool full = style == 2 && f.Ruin < 3;
            int end = full ? f.Ground - 6 : Math.Min(f.Ground - 24, low + 30);
            int top = sills[0] - 10;
            if (end <= low + 6 || top < 2 || !EscapeRoom(f, x, top, w, end - top))
            {
                continue;
            }

            PaintEscape(f, x, w, sills, end, style, iron, full);
            f.Features.Add($"escape{style}");
            f.Use(x - 1, top, w + 2, end - top + 2);
            return;
        }
    }

    private static void PaintEscape(FacadeContext f, int x, int w, List<int> sills, int end, int style, Color iron, bool full)
    {
        FacadeCanvas c = f.C;
        Color light = iron.Lightened(0.35f);
        Color dark = iron.Shadowed(0.15f);
        bool mesh = style == 1;
        for (int i = 0; i < sills.Count; i++)
        {
            int y = sills[i];
            c.Rect(x - 1, y - 1, w + 2, 4, f.Ink);
            c.Rect(x, y, w, 2, dark);
            c.Rect(x, y, w, 1, light);
            c.Rect(x - 1, y - 10, w + 2, 1, f.Ink);
            c.Rect(x, y - 9, w, 1, light);
            for (int px = x; px < x + w; px += mesh ? 1 : 4)
            {
                if (!mesh)
                {
                    c.Rect(px, y - 8, 1, 8, dark);
                    continue;
                }

                for (int py = y - 8; py < y; py++)
                {
                    if (((px + py) & 1) == 0)
                    {
                        c.Set(px, py, dark);
                    }
                }
            }

            c.Rect(x, y - 9, 1, 9, f.Ink);
            c.Rect(x + w - 1, y - 9, 1, 9, f.Ink);
            if (i < sills.Count - 1)
            {
                Stairs(f, x, w, y, sills[i + 1], i % 2 == 1, dark, light);
            }
        }

        int last = sills[^1];
        bool flip = (sills.Count - 1) % 2 == 1;
        if (full)
        {
            c.Line(x + w - 4, last + 3, x + w - 4, end, dark);
            c.Line(x + w - 8, last + 3, x + w - 8, end, dark);
            for (int py = last + 6; py < end; py += 3)
            {
                c.Rect(x + w - 8, py, 5, 1, light);
            }
        }
        else if (style == 1)
        {
            Stairs(f, x, w, last, end, flip, dark, light);
        }
        else
        {
            int lx = flip ? x + 3 : x + w - 8;
            c.Line(lx, last + 3, lx, end, dark);
            c.Line(lx + 4, last + 3, lx + 4, end, dark);
            for (int py = last + 6; py < end; py += 3)
            {
                c.Rect(lx, py, 5, 1, light);
            }
        }
    }

    private static void Stairs(FacadeContext f, int x, int w, int from, int to, bool flip, Color dark, Color light)
    {
        FacadeCanvas c = f.C;
        int x0 = flip ? x + 2 : x + w - 8;
        int x1 = flip ? x + w - 8 : x + 2;
        for (int t = 0; t < 2; t++)
        {
            c.Line(x0 + t, from + 2, x1 + t, to, f.Ink);
            c.Line(x0 + 2 + t, from + 2, x1 + 2 + t, to, dark);
        }

        c.Line(x0 + 3, from - 4, x1 + 3, to - 8, light);
        for (int s = 0; s < 6; s++)
        {
            c.Rect(x0 + ((x1 - x0) * s / 5), from + 3 + ((to - from - 3) * s / 5), 6, 1, light);
        }
    }

    /// <summary>Puts an awning over the front door of a building that has none: a striped dome, a steel hood on brackets or a flat fringed valance.</summary>
    private static void DoorCanopy(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int style = r.RandiRange(0, 2);
        Color cloth = canopyColors[r.RandiRange(0, canopyColors.Length - 1)];
        Color steel = new(0.46f, 0.5f, 0.54f);
        bool kind = f.Kind is not (BuildingKind.Church or BuildingKind.School or BuildingKind.Warehouse or BuildingKind.Garage) && !Landmarks.Is(f.Kind);
        if (!kind || f.DoorX <= 0 || f.DoorOpening.Size.X <= 0 || roll > 0.5f)
        {
            return;
        }

        int w = f.DoorW + 10;
        int h = style == 0 ? 8 : 6;
        int x = f.DoorX - (w / 2);
        int doorMid = f.DoorOpening.Position.X + (f.DoorOpening.Size.X / 2);
        Rect2I? frame = f.Used.Where(u => u.Position.X <= doorMid && u.End.X > doorMid && u.Position.Y < f.DoorOpening.End.Y && u.End.Y > f.DoorOpening.Position.Y + 4).OrderBy(u => u.Position.Y).Cast<Rect2I?>().FirstOrDefault();
        int y = Math.Min(f.DoorOpening.Position.Y, frame?.Position.Y ?? int.MaxValue) - h - 2;
        if (y < 4 || !SolidBox(f, x, y, w, h) || !f.IsFree(x, y, w, h))
        {
            return;
        }

        FacadeCanvas c = f.C;
        Color dim = f.Ruin >= 2 ? new Color(0.5f, 0.46f, 0.42f) : Colors.White;
        cloth = cloth.Mixed(new Color(0.4f, 0.38f, 0.36f), f.Ruin >= 2 ? 0.35f : 0f);
        switch (style)
        {
            case 0:
                for (int col = 0; col < w; col++)
                {
                    float t = ((col + 0.5f) / w * 2f) - 1f;
                    int rise = (int)MathF.Round((1f - (t * t)) * 5f);
                    int topRow = y + h - 3 - rise;
                    Color stripe = (col / 4) % 2 == 0 ? cloth : cloth.Mixed(new Color(0.94f, 0.92f, 0.86f), 0.7f);
                    c.Set(col + x, topRow - 1, f.Ink);
                    for (int py = topRow; py < y + h - 1; py++)
                    {
                        c.Set(col + x, py, py == topRow ? stripe.Highlighted(0.2f) : stripe);
                    }

                    c.Set(col + x, y + h - 1, (col / 4) % 2 == 0 ? cloth.Shadowed(0.3f) : stripe.Shadowed(0.25f));
                    c.Set(col + x, y + h, f.Ink);
                }

                break;
            case 1:
                c.Rect(x, y + 1, w, 3, f.Ink);
                for (int col = 0; col < w; col++)
                {
                    c.Rect(col + x, y + 2 + (col % 3 == 0 ? 0 : 1), 1, 2, steel.Mixed(dim, 0.3f).Shadowed((col % 3) * 0.1f));
                }

                c.Rect(x, y + 1, w, 1, steel.Lightened(0.35f));
                c.Line(x + 2, y + 4, x + 2, y + 6, f.Ink);
                c.Line(x + w - 3, y + 4, x + w - 3, y + 6, f.Ink);
                c.Line(x + 3, y + 4, x + 3, y + 6, steel);
                c.Line(x + w - 4, y + 4, x + w - 4, y + 6, steel);
                break;
            default:
                c.Rect(x, y, w, 4, f.Ink);
                c.Rect(x + 1, y + 1, w - 2, 3, cloth);
                c.Rect(x + 1, y + 1, w - 2, 1, cloth.Highlighted(0.25f));
                for (int col = 1; col < w - 1; col += 2)
                {
                    c.Rect(x + col, y + 4, 1, col % 4 == 1 ? 3 : 2, col % 4 == 1 ? cloth.Shadowed(0.15f) : cloth);
                    c.Set(x + col, y + (col % 4 == 1 ? 7 : 6), f.Ink);
                }

                break;
        }

        f.Features.Add($"canopy{style}");
        f.Use(x, y - 1, w, h + 2);
    }

    /// <summary>Hangs a retractable awning over a shop display window: lowered on side arms, a flat pelmet with a name board, or a sloped canvas with a scalloped edge.</summary>
    private static void ShopAwnings(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int style = r.RandiRange(0, 2);
        Color cloth = canopyColors[r.RandiRange(0, canopyColors.Length - 1)];
        if (!Shopfront(f) || roll > 0.4f)
        {
            return;
        }

        FacadeCanvas c = f.C;
        foreach (FacadeOpening window in f.Openings.Where(o => o.Shop && o.Width >= 18).ToList())
        {
            int x = window.CenterX - (window.Width / 2) - 2;
            int w = window.Width + 4;
            int y = window.Top - 8;
            if (r.Randf() > 0.7f || y < 4 || !SolidBox(f, x, y, w, 7) || !FreeAbove(f, window, x, y, w, 7))
            {
                continue;
            }

            Color tone = f.Ruin >= 2 ? cloth.Mixed(new Color(0.4f, 0.38f, 0.36f), 0.35f) : cloth;
            Color pale = tone.Mixed(new Color(0.94f, 0.92f, 0.86f), 0.7f);
            switch (style)
            {
                case 0:
                    c.Rect(x, y, w, 1, f.Ink);
                    for (int row = 1; row <= 5; row++)
                    {
                        for (int col = 0; col < w; col++)
                        {
                            c.Set(x + col, y + row, (col / 3) % 2 == 0 ? tone.Shadowed(row * 0.04f) : pale.Shadowed(row * 0.04f));
                        }
                    }

                    c.Rect(x, y + 6, w, 1, f.Ink);
                    c.Line(x, y + 6, x + 2, y + 9, Bracket(f));
                    c.Line(x + w - 1, y + 6, x + w - 3, y + 9, Bracket(f));
                    break;
                case 1:
                    c.Rect(x, y, w, 6, f.Ink);
                    c.Rect(x + 1, y + 1, w - 2, 4, tone);
                    c.Rect(x + 1, y + 1, w - 2, 1, tone.Highlighted(0.25f));
                    c.Rect(x + 4, y + 2, w - 8, 2, pale);
                    break;
                default:
                    for (int col = 0; col < w; col++)
                    {
                        int scallop = (col % 6) is 0 or 5 ? 5 : (col % 6) is 1 or 4 ? 6 : 7;
                        for (int row = 0; row < scallop; row++)
                        {
                            c.Set(x + col, y + row, row == 0 ? tone.Highlighted(0.25f) : row >= scallop - 1 ? tone.Shadowed(0.3f) : tone);
                        }

                        c.Set(x + col, y + scallop, f.Ink);
                    }

                    break;
            }

            f.Features.Add($"shop{style}");
            f.Use(x, y, w, 9);
        }
    }

    private static Color Bracket(FacadeContext f)
        => f.Ink.Lightened(0.3f);

    /// <summary>Hangs awnings over some windows of the upper rows in three new styles: a rounded dome, a sloped hood with a pale valance and a flat fringed pelmet.</summary>
    private static void UpperAwnings(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int style = r.RandiRange(0, 2);
        Color cloth = canopyColors[r.RandiRange(0, canopyColors.Length - 1)];
        if ((!Homey(f) && f.Kind is not (BuildingKind.Office or BuildingKind.Clinic or BuildingKind.Pharmacy or BuildingKind.Bar or BuildingKind.Bakery or BuildingKind.CornerShop)) || roll > 0.35f)
        {
            return;
        }

        FacadeCanvas c = f.C;
        Color tone = f.Ruin >= 2 ? cloth.Mixed(new Color(0.4f, 0.38f, 0.36f), 0.35f) : cloth;
        Color pale = tone.Mixed(new Color(0.94f, 0.92f, 0.86f), 0.7f);
        foreach (FacadeOpening window in UpperRows(f).SelectMany(row => row).Where(o => o.Width >= 8).ToList())
        {
            if (r.Randf() > 0.35f)
            {
                continue;
            }

            int w = window.Width + 4;
            int x = window.CenterX - (window.Width / 2) - 2;
            int y = window.Top - 6;
            if (y < 3 || !SolidBox(f, x, y, w, 6) || !FreeAbove(f, window, x, y, w, 6))
            {
                continue;
            }

            for (int col = 0; col < w; col++)
            {
                Color stripe = style == 1 && (col / 3) % 2 == 1 ? pale : tone;
                switch (style)
                {
                    case 0:
                        float t = ((col + 0.5f) / w * 2f) - 1f;
                        int rise = (int)MathF.Round((1f - (t * t)) * 3f);
                        c.Set(x + col, y + 2 - rise, f.Ink);
                        for (int py = y + 3 - rise; py < y + 5; py++)
                        {
                            c.Set(x + col, py, py == y + 3 - rise ? stripe.Highlighted(0.25f) : stripe);
                        }

                        c.Set(x + col, y + 5, f.Ink);
                        break;
                    case 1:
                        c.Set(x + col, y, f.Ink);
                        for (int row = 1; row < 4; row++)
                        {
                            c.Set(x + col, y + row + (col < 2 || col > w - 3 ? 1 : 0), row == 1 ? stripe.Highlighted(0.2f) : stripe.Shadowed(row * 0.05f));
                        }

                        c.Set(x + col, y + 4, pale.Shadowed(0.25f));
                        c.Set(x + col, y + 5, f.Ink);
                        break;
                    default:
                        c.Set(x + col, y + 1, f.Ink);
                        c.Rect(x + col, y + 2, 1, 2, stripe);
                        c.Set(x + col, y + 4, col % 2 == 0 ? stripe.Shadowed(0.2f) : f.Ink);
                        if (col % 2 == 0)
                        {
                            c.Set(x + col, y + 5, f.Ink);
                        }

                        break;
                }
            }

            f.Features.Add($"upper{style}");
            f.Use(x, y, w, 6);
        }
    }

    private static bool PassageKind(BuildingKind kind)
        => kind is BuildingKind.Warehouse or BuildingKind.Hotel or BuildingKind.Office or BuildingKind.Hardware or BuildingKind.Bar or BuildingKind.Garage or BuildingKind.Brownstone or BuildingKind.Theater
            or BuildingKind.Library or BuildingKind.School or BuildingKind.Clinic or BuildingKind.PoliceStation or BuildingKind.Bank or BuildingKind.Highrise or BuildingKind.Supermarket or BuildingKind.Pharmacy;

    /// <summary>Paints a side-street mouth at one foot of the wall: a dark arched passage that narrows toward a hazy far wall, with a few bins, crates or a drain pipe in it. It is only paint on the wall (the buildings stand wall to wall, so nothing about the street changes) and never overlaps a window, the door or anything else already drawn.</summary>
    private static void SidePassage(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int firstSide = r.RandiRange(0, 1);
        int style = r.RandiRange(0, 2);
        int w = r.RandiRange(20, 26);
        int h = r.RandiRange(50, 62);
        float chance = f.District switch { District.OldTown or District.Industrial or District.Downtown => 0.3f, District.Military or District.Medical => 0.14f, _ => 0.22f };
        if (!PassageKind(f.Kind) || roll > chance || f.Ruin >= 3)
        {
            return;
        }

        int row = f.Ground - 10;
        int left = 0;
        while (left < f.W - 1 && !f.C.Solid(left, row))
        {
            left++;
        }

        int right = f.W - 1;
        while (right > 0 && !f.C.Solid(right, row))
        {
            right--;
        }

        int top = f.Ground - h;
        List<int> spots = [];
        for (int x = left + 6; x + w + 6 <= right; x += 2)
        {
            if (SolidBox(f, x - 3, top - 4, w + 6, h + 3) && f.IsFree(x - 3, top - 4, w + 6, h + 3))
            {
                spots.Add(x);
            }
        }

        if (spots.Count == 0)
        {
            return;
        }

        int at = spots[(int)(firstSide == 0 ? 0 : spots.Count - 1)];
        if (spots.Count > 8)
        {
            at = spots[r.RandiRange(0, spots.Count - 1)];
        }

        PaintPassage(f, at, top, w, h, style);
        f.Features.Add($"passage{style}");
        f.Use(at - 3, top - 4, w + 6, h + 4);
    }

    private static void PaintPassage(FacadeContext f, int x, int y, int w, int h, int style)
    {
        FacadeCanvas c = f.C;
        int floor = f.Ground - 1;
        int inset = 5;
        int fx0 = x + inset;
        int fx1 = x + w - inset;
        int farTop = y + 15;
        int farBottom = floor - 14;
        Color stone = c.Get(x - 4, y + (h / 2)).Mixed(new Color(0.6f, 0.58f, 0.56f), 0.5f);
        Color soffit = StreetPalette.Hex(0x141420);
        c.Rect(x - 3, y - 4, w + 6, h + 4, f.Ink);
        c.Rect(x - 2, y - 3, w + 4, 2, stone.Highlighted(0.2f));
        c.Rect(x - 2, y - 1, 1, h, stone);
        c.Rect(x + w + 1, y - 1, 1, h, stone.Shadowed(0.35f));
        c.Rect(x, y - 1, w, h, soffit);
        c.Polygon([new(x, y - 1), new(x + w, y - 1), new(fx1, farTop), new(fx0, farTop)], soffit);
        c.Polygon([new(x, y - 1), new(fx0, farTop), new(fx0, farBottom), new(x, floor)], StreetPalette.Hex(0x23212c));
        c.Polygon([new(x + w - 1, y - 1), new(fx1 - 1, farTop), new(fx1 - 1, farBottom), new(x + w - 1, floor)], StreetPalette.Hex(0x34323e));
        Color haze = StreetPalette.Hex(0x5b6078);
        for (int py = farTop; py < farBottom; py++)
        {
            c.Rect(fx0, py, fx1 - fx0, 1, haze.Mixed(StreetPalette.Hex(0x34364a), (py - farTop) / (float)(farBottom - farTop) * 0.75f));
            if ((py - farTop) % 3 == 2)
            {
                c.Rect(fx0, py, fx1 - fx0, 1, haze.Shadowed(0.25f));
            }
        }

        for (int py = farBottom; py <= floor; py++)
        {
            float t = (py - farBottom) / (float)Math.Max(1, floor - farBottom);
            int shrink = (int)(inset * (1f - t));
            c.Rect(x + shrink, py, w - (shrink * 2), 1, StreetPalette.Hex(0x383844).Mixed(StreetPalette.Hex(0x23232c), t));
        }

        Color metal = new(0.4f, 0.42f, 0.46f);
        switch (style)
        {
            case 0:
                c.Rect(x + 2, floor - 9, 9, 8, new Color(0.24f, 0.4f, 0.32f));
                c.Rect(x + 2, floor - 11, 9, 2, new Color(0.34f, 0.52f, 0.42f));
                c.Rect(x + w - 8, floor - 6, 6, 5, new Color(0.46f, 0.32f, 0.2f));
                break;
            case 1:
                c.Line(x + 1, y + 7, x + w - 2, y + 11, metal.Shadowed(0.3f));
                for (int i = 0; i < 2; i++)
                {
                    Color cloth = curtainColors[(f.Seed + i) % curtainColors.Length];
                    c.Rect(x + 5 + (i * 9), y + 8 + (i * 1), 5, 6, cloth);
                }

                c.Rect(fx0 + 2, farTop + 5, 1, farBottom - farTop - 6, metal);
                break;
            default:
                for (int px = fx0; px < fx1; px += 3)
                {
                    c.Rect(px, farTop + 2, 1, farBottom - farTop - 2, metal);
                }

                c.Rect(fx0, farTop + 2, fx1 - fx0, 1, metal.Lightened(0.2f));
                c.Rect(x + 2, floor - 8, 6, 7, new Color(0.5f, 0.3f, 0.18f));
                break;
        }
    }
}
