namespace Markwardt.ZombieSurvival;

/// <summary>
/// The variety pass of a facade, run after its painter and before the outline, from a random of its own so the design of every painter is unchanged:
/// rooftop fittings (air conditioners, vents, antennas, dishes, water tanks), flyers and posters on plain wall, graffiti tags, hanging banners, window boxes and window air conditioners.
/// Every piece goes only where the wall is plain and nothing else was painted, so neighbours of the same kind differ in their details.
/// </summary>
internal static partial class FacadeVariety
{
    private static readonly Color[] paperColors = [new(0.86f, 0.84f, 0.74f), new(0.88f, 0.8f, 0.4f), new(0.84f, 0.56f, 0.5f), new(0.6f, 0.76f, 0.86f), new(0.8f, 0.8f, 0.82f)];

    private static readonly Color[] sprayColors = [new(0.86f, 0.2f, 0.3f), new(0.2f, 0.7f, 0.86f), new(0.9f, 0.8f, 0.2f), new(0.62f, 0.3f, 0.82f), new(0.2f, 0.82f, 0.46f), new(0.96f, 0.96f, 0.92f)];

    private static readonly Color[] bloomColors = [new(0.86f, 0.28f, 0.3f), new(0.92f, 0.8f, 0.3f), new(0.9f, 0.6f, 0.76f), new(0.92f, 0.9f, 0.84f), new(0.64f, 0.4f, 0.8f)];

    /// <summary>Adds the variety pieces to a facade that has just been painted.</summary>
    public static void Apply(FacadeContext f)
    {
        if (f.Kind is BuildingKind.Hospital or BuildingKind.Armory or BuildingKind.Barracks or BuildingKind.CivilDefense)
        {
            RoofThirteenth(f);
        }

        if (f.Kind == BuildingKind.Church || Landmarks.Is(f.Kind) || f.Style == FacadeStyle.GasStation)
        {
            return;
        }

        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 2246822519UL) + 99UL };
        r.Randi();
        _ = f.Roof;
        if (f.Style == FacadeStyle.Plain)
        {
            RoofShape(f);
        }

        Rooftop(f, r);
        Posters(f, r);
        Graffiti(f, r);
        Banner(f, r);
        WindowDetails(f, r);
        RandomNumberGenerator more = new() { Seed = ((ulong)(uint)f.Seed * 3266489917UL) + 7UL };
        more.Randi();
        Silhouette(f, more);
        Pipes(f, more);
        Awnings(f, more);
        Shutters(f, more);
        WallLamp(f, more);
        FourthPass(f);
        ThirdPass(f);
        FifthPass(f);
        SeventhPass(f);
        EleventhPass(f);
        RoofThirteenth(f);
        FifteenthPass(f);
    }

    private static bool Plain(FacadeContext f, int x, int y, int w, int h)
    {
        if (!f.C.In(x, y) || !f.C.In(x + w - 1, y + h - 1) || !f.IsFree(x, y, w, h))
        {
            return false;
        }

        float rr = 0f;
        float gg = 0f;
        float bb = 0f;
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                Color p = f.C.Get(px, py);
                if (p.A < 0.9f)
                {
                    return false;
                }

                rr += p.R;
                gg += p.G;
                bb += p.B;
            }
        }

        float n = w * h;
        Color mean = new(rr / n, gg / n, bb / n);
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                Color p = f.C.Get(px, py);
                if (Math.Abs(p.R - mean.R) + Math.Abs(p.G - mean.G) + Math.Abs(p.B - mean.B) > 0.5f)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static int Top(FacadeContext f, int x)
    {
        for (int y = 0; y < f.H; y++)
        {
            if (f.C.Solid(x, y))
            {
                return y;
            }
        }

        return f.H;
    }

    private static bool Clear(FacadeContext f, int x, int y, int w, int h)
    {
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                if (!f.C.In(px, py) || f.C.Solid(px, py))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static void Rooftop(FacadeContext f, RandomNumberGenerator r)
    {
        int count = r.Randf() < 0.35f ? 0 : r.Randf() < 0.55f ? 1 : 2;
        for (int i = 0; i < count; i++)
        {
            int kind = r.RandiRange(0, 4);
            int itemWidth = kind switch { 0 => 16, 1 => 8, 2 => 10, 3 => 10, _ => 20 };
            int itemHeight = kind switch { 0 => 10, 1 => 10, 2 => r.RandiRange(10, 16), 3 => 10, _ => 30 };
            for (int attempt = 0; attempt < 8; attempt++)
            {
                int x = r.RandiRange(8, Math.Max(9, f.W - itemWidth - 10));
                if (!f.Roof.Level(x - 2, x + itemWidth + 2, 1, out int top) || top < itemHeight + 3 || top >= f.H - 20)
                {
                    continue;
                }

                if (!Clear(f, x - 2, top - itemHeight - 2, itemWidth + 4, itemHeight + 2))
                {
                    continue;
                }

                switch (kind)
                {
                    case 0:
                        FacadeRoofs.AcUnit(f, x, top, 14);
                        break;
                    case 1:
                        FacadeRoofs.Vent(f, x, top);
                        break;
                    case 2:
                        FacadeRoofs.Antenna(f, x + 4, top, itemHeight);
                        break;
                    case 3:
                        FacadeRoofs.Dish(f, x + 5, top);
                        break;
                    default:
                        FacadeRoofs.WaterTank(f, x, top);
                        break;
                }

                break;
            }
        }
    }

    private static void Posters(FacadeContext f, RandomNumberGenerator r)
    {
        int count = r.RandiRange(0, 3);
        for (int i = 0; i < count; i++)
        {
            int w = r.RandiRange(5, 8);
            int h = r.RandiRange(7, 11);
            for (int attempt = 0; attempt < 10; attempt++)
            {
                int x = r.RandiRange(6, Math.Max(7, f.W - w - 7));
                int y = f.Ground - r.RandiRange(h + 14, h + 38);
                if (!Plain(f, x, y, w, h))
                {
                    continue;
                }

                Color paper = paperColors[r.RandiRange(0, paperColors.Length - 1)];
                f.C.Rect(x, y, w, h, paper);
                f.C.Rect(x, y, w, 1, paper.Highlighted(0.2f));
                f.C.Rect(x + 1, y + 2, w - 2, 1, paper.Shadowed(0.4f));
                f.C.Rect(x + 1, y + 4, w - 3, 1, paper.Shadowed(0.4f));
                if (h > 8)
                {
                    f.C.Rect(x + 1, y + 6, w - 2, 2, sprayColors[r.RandiRange(0, sprayColors.Length - 1)].Mixed(paper, 0.4f));
                }

                if (r.Randf() < 0.4f)
                {
                    f.C.Set(x + w - 1, y + h - 1, paper.Shadowed(0.55f));
                }

                f.Use(x, y, w, h);
                break;
            }
        }
    }

    private static void Graffiti(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.3f)
        {
            return;
        }

        int w = r.RandiRange(14, 26);
        int h = r.RandiRange(7, 11);
        for (int attempt = 0; attempt < 10; attempt++)
        {
            int x = r.RandiRange(6, Math.Max(7, f.W - w - 7));
            int y = f.Ground - r.RandiRange(h + 12, h + 30);
            if (!Plain(f, x, y, w, h))
            {
                continue;
            }

            Color a = sprayColors[r.RandiRange(0, sprayColors.Length - 1)];
            Color b = sprayColors[r.RandiRange(0, sprayColors.Length - 1)];
            int px = x;
            int py = y + (h / 2);
            for (int stroke = 0; stroke < 7; stroke++)
            {
                int nx = Math.Clamp(px + r.RandiRange(2, 6), x, x + w - 1);
                int ny = Math.Clamp(y + r.RandiRange(0, h - 1), y, y + h - 1);
                f.C.Line(px, py, nx, ny, stroke % 3 == 2 ? b : a);
                if (stroke % 2 == 0)
                {
                    f.C.Line(px, py + 1, nx, ny + 1, a.Shadowed(0.2f));
                }

                px = nx;
                py = ny;
            }

            f.C.Line(x, y + h - 1, x + w - 1, y + h - 1, b);
            for (int drip = 0; drip < 2; drip++)
            {
                int dx = r.RandiRange(x + 2, x + w - 3);
                f.C.Line(dx, y + h - 1, dx, Math.Min(f.Ground - 6, y + h + r.RandiRange(1, 4)), b.Shadowed(0.2f));
            }

            f.Use(x, y, w, h + 4);
            f.Tags.Add(new Rect2I(x, y, w, h + 4));
            return;
        }
    }

    private static void Banner(FacadeContext f, RandomNumberGenerator r)
    {
        bool tall = f.Kind is BuildingKind.Office or BuildingKind.Hotel or BuildingKind.School or BuildingKind.Bank or BuildingKind.Theater or BuildingKind.Library or BuildingKind.Clinic or BuildingKind.PoliceStation or BuildingKind.Highrise or BuildingKind.Brownstone;
        if (!tall || r.Randf() > 0.28f)
        {
            return;
        }

        int h = r.RandiRange(22, 32);
        for (int attempt = 0; attempt < 10; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - 18));
            int top = Top(f, x);
            int y = top + 6;
            if (!Plain(f, x, y, 9, h))
            {
                continue;
            }

            Color a = new[] { new Color(0.7f, 0.2f, 0.24f), new Color(0.2f, 0.36f, 0.62f), new Color(0.2f, 0.5f, 0.36f), new Color(0.76f, 0.6f, 0.2f) }[r.RandiRange(0, 3)];
            f.C.Rect(x, y, 9, h, a);
            f.C.Rect(x, y, 9, 1, a.Highlighted(0.25f));
            f.C.Rect(x, y, 1, h, a.Highlighted(0.12f));
            f.C.Rect(x + 8, y, 1, h, a.Shadowed(0.25f));
            f.C.Rect(x + 2, y + 5, 5, 5, a.Highlighted(0.5f));
            f.C.Rect(x + 3, y + 6, 3, 3, a);
            f.C.Rect(x + 2, y + 13, 5, 1, a.Highlighted(0.4f));
            f.C.Polygon([new(x, y + h), new(x + 9, y + h), new(x + 4, y + h - 4)], f.C.Get(x, y + h + 1).A > 0.5f ? f.C.Get(x, y + h + 1) : a);
            f.C.Rect(x - 1, y - 2, 11, 2, new Color(0.4f, 0.32f, 0.26f));
            f.Use(x, y - 2, 9, h + 2);
            return;
        }
    }

    private static void WindowDetails(FacadeContext f, RandomNumberGenerator r)
    {
        bool homes = f.Kind is BuildingKind.House or BuildingKind.Cottage or BuildingKind.Apartments or BuildingKind.Tenement or BuildingKind.Brownstone or BuildingKind.Hotel;
        bool cooled = f.Kind is BuildingKind.Apartments or BuildingKind.Tenement or BuildingKind.Hotel or BuildingKind.Office or BuildingKind.Clinic or BuildingKind.Brownstone;
        foreach (FacadeOpening window in f.Openings.ToList())
        {
            if (window.Shop || window.Width < 8)
            {
                continue;
            }

            float roll = r.Randf();
            int x = window.CenterX - (window.Width / 2);
            int sill = window.Top + window.Height;
            if (homes && roll < 0.3f && f.IsFree(x, sill, window.Width, 5) && f.C.Solid(x + (window.Width / 2), sill + 3))
            {
                Color box = new(0.46f, 0.32f, 0.22f);
                f.C.Rect(x - 1, sill, window.Width + 2, 3, box);
                f.C.Rect(x - 1, sill, window.Width + 2, 1, box.Highlighted(0.25f));
                f.C.Rect(x - 1, sill + 2, window.Width + 2, 1, box.Shadowed(0.3f));
                bool dead = r.Randf() < 0.3f;
                for (int bx = x; bx < x + window.Width; bx += 2)
                {
                    Color bloom = dead ? new Color(0.5f, 0.42f, 0.26f) : bloomColors[r.RandiRange(0, bloomColors.Length - 1)];
                    f.C.Rect(bx, sill - 2 - r.RandiRange(0, 1), 2, 2, bloom);
                    f.C.Set(bx, sill - 1, dead ? new Color(0.36f, 0.32f, 0.2f) : new Color(0.26f, 0.5f, 0.28f));
                }
            }
            else if (cooled && roll > 0.9f && window.Width >= 10)
            {
                Color metal = new(0.68f, 0.7f, 0.7f);
                int w = Math.Min(window.Width - 2, 12);
                int ax = window.CenterX - (w / 2);
                int ay = sill - 7;
                f.C.Rect(ax, ay, w, 7, metal);
                f.C.Rect(ax, ay, w, 1, metal.Highlighted(0.3f));
                f.C.Rect(ax + w - 2, ay, 2, 7, metal.Shadowed(0.25f));
                for (int vy = ay + 2; vy < ay + 6; vy += 2)
                {
                    f.C.Rect(ax + 1, vy, w - 4, 1, metal.Shadowed(0.35f));
                }

                f.C.Rect(ax + 1, ay + 7, w - 2, 1, new Color(0.3f, 0.3f, 0.34f));
            }
        }
    }
}
