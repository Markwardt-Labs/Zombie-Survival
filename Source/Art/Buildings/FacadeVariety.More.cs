namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    private static readonly Color[] boardColors = [new(0.78f, 0.24f, 0.22f), new(0.22f, 0.46f, 0.74f), new(0.9f, 0.76f, 0.26f), new(0.26f, 0.6f, 0.4f), new(0.92f, 0.9f, 0.84f)];

    private static readonly Color[] shutterColors = [new(0.26f, 0.42f, 0.34f), new(0.3f, 0.36f, 0.56f), new(0.54f, 0.24f, 0.22f), new(0.84f, 0.82f, 0.72f), new(0.22f, 0.24f, 0.28f)];

    private static readonly Color[] awningColors = [new(0.74f, 0.26f, 0.24f), new(0.24f, 0.44f, 0.64f), new(0.28f, 0.52f, 0.34f), new(0.82f, 0.68f, 0.28f), new(0.7f, 0.7f, 0.66f)];

    private static bool Homey(FacadeContext f)
        => f.Kind is BuildingKind.House or BuildingKind.Cottage or BuildingKind.Apartments or BuildingKind.Tenement or BuildingKind.Brownstone or BuildingKind.Hotel or BuildingKind.Library;

    private static bool Shopfront(FacadeContext f)
        => f.Kind is BuildingKind.CornerShop or BuildingKind.Bar or BuildingKind.Diner or BuildingKind.Pharmacy or BuildingKind.Bakery or BuildingKind.Hardware or BuildingKind.Laundromat or BuildingKind.Garage or BuildingKind.Theater or BuildingKind.Supermarket;

    private static bool SolidBox(FacadeContext f, int x, int y, int w, int h)
    {
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                if (!f.C.In(px, py) || !f.C.Solid(px, py))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Finds a level stretch of the measured roof line (see <see cref="FacadeContext.Roof"/>) a roof item of the given width can stand on with a free box above it: the highest and lowest column under it, and one column to each side, differ by at most a pixel. <paramref name="top"/> is the row its feet stand on.</summary>
    private static bool FlatSpot(FacadeContext f, RandomNumberGenerator r, int width, int height, out int x, out int top)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            x = r.RandiRange(6, Math.Max(7, f.W - width - 8));
            if (!f.Roof.Level(x - 1, x + width, 1, out top) || top < height + 3 || top >= f.H - 20)
            {
                continue;
            }

            if (Clear(f, x - 1, top - height - 1, width + 2, height + 1))
            {
                return true;
            }
        }

        x = 0;
        top = 0;
        return false;
    }

    /// <summary>Adds one piece to the roof line that changes the silhouette: a chimney, a sign board on posts, a row of solar panels, a battlement or a flag pole.</summary>
    private static void Silhouette(FacadeContext f, RandomNumberGenerator r)
    {
        float roll = r.Randf();
        int kind = r.RandiRange(0, 4);
        if (roll < 0.3f)
        {
            return;
        }

        FacadeCanvas c = f.C;
        switch (kind)
        {
            case 0 when f.Kind is BuildingKind.House or BuildingKind.Cottage or BuildingKind.Brownstone or BuildingKind.Tenement or BuildingKind.Bakery or BuildingKind.Bar or BuildingKind.Diner or BuildingKind.Apartments:
                if (FlatSpot(f, r, 10, 18, out int cx, out int ctop))
                {
                    FacadeRoofs.Chimney(f, cx, ctop, r.RandiRange(12, 18), Ramp.Of(new Color(0.5f, 0.28f, 0.24f)).Mixed(new Color(0.4f, 0.4f, 0.42f), r.Randf() * 0.4f));
                }

                break;
            case 1 when Shopfront(f) || f.Kind == BuildingKind.Hotel:
                int bw = r.RandiRange(24, 36);
                if (FlatSpot(f, r, bw, 19, out int bx, out int btop))
                {
                    Color panel = boardColors[r.RandiRange(0, boardColors.Length - 1)];
                    Color post = new(0.3f, 0.3f, 0.34f);
                    c.Rect(bx + 3, btop - 8, 2, 8, post);
                    c.Rect(bx + bw - 5, btop - 8, 2, 8, post);
                    c.Rect(bx, btop - 18, bw, 11, f.Ink);
                    c.Rect(bx + 1, btop - 17, bw - 2, 9, panel);
                    c.Rect(bx + 1, btop - 17, bw - 2, 1, panel.Highlighted(0.3f));
                    c.Rect(bx + 1, btop - 9, bw - 2, 1, panel.Shadowed(0.3f));
                    Color mark = panel.Luminance > 0.6f ? new Color(0.2f, 0.2f, 0.24f) : new Color(0.94f, 0.92f, 0.84f);
                    for (int lx = bx + 3; lx < bx + bw - 5; lx += 4)
                    {
                        c.Rect(lx, btop - 15, 2 + ((lx + f.Seed) & 1), 4, mark);
                    }

                    f.AddRoofItem("Billboard", bx + 3, bw - 6, btop, btop - 18);
                }

                break;
            case 2 when f.Kind is not (BuildingKind.Church or BuildingKind.Hotel):
                if (FlatSpot(f, r, 28, 8, out int sx, out int stop))
                {
                    Color cell = new(0.16f, 0.24f, 0.4f);
                    for (int i = 0; i < 3; i++)
                    {
                        int px = sx + (i * 9);
                        c.Rect(px, stop - 7, 8, 5, f.Ink);
                        c.Rect(px + 1, stop - 6, 6, 3, cell);
                        c.Set(px + 3, stop - 5, cell.Highlighted(0.5f));
                        c.Rect(px + 1, stop - 5, 6, 1, cell.Highlighted(0.2f));
                        c.Rect(px + 3, stop - 6, 1, 3, cell.Shadowed(0.4f));
                        c.Rect(px + 3, stop - 2, 2, 2, new Color(0.34f, 0.34f, 0.38f));
                    }

                    f.AddRoofItem("SolarRow", sx, 26, stop, stop - 7);
                }

                break;
            case 3 when f.Kind is BuildingKind.Bank or BuildingKind.Office or BuildingKind.PoliceStation or BuildingKind.School or BuildingKind.Hotel or BuildingKind.Apartments or BuildingKind.Warehouse or BuildingKind.Supermarket:
                int tw = r.RandiRange(30, 60);
                if (FlatSpot(f, r, tw, 4, out int tx, out int ttop))
                {
                    Color stone = c.Get(tx + (tw / 2), ttop + 2);
                    stone = stone.Mixed(new Color(0.6f, 0.58f, 0.54f), 0.4f);
                    for (int px = tx; px < tx + tw - 3; px += 6)
                    {
                        c.Rect(px - 1, ttop - 4, 6, 5, f.Ink);
                        c.Rect(px, ttop - 3, 4, 4, stone);
                        c.Rect(px, ttop - 3, 4, 1, stone.Highlighted(0.3f));
                        c.Rect(px + 3, ttop - 3, 1, 4, stone.Shadowed(0.3f));
                    }

                    f.AddRoofItem("Battlement", tx - 1, tw + 2, ttop, ttop - 4);
                }

                break;
            case 4 when f.Kind is not (BuildingKind.House or BuildingKind.Cottage or BuildingKind.Garage):
                if (FlatSpot(f, r, 14, 34, out int fx, out int ftop))
                {
                    Color pole = new(0.7f, 0.7f, 0.72f);
                    c.Rect(fx + 1, ftop - 32, 2, 32, f.Ink);
                    c.Rect(fx + 1, ftop - 31, 1, 31, pole);
                    Color a = boardColors[r.RandiRange(0, boardColors.Length - 1)];
                    Color b = boardColors[r.RandiRange(0, boardColors.Length - 1)];
                    for (int px = 0; px < 11; px++)
                    {
                        int wave = (int)MathF.Round(MathF.Sin(px * 0.7f) * 1.2f);
                        c.Rect(fx + 3 + px, ftop - 31 + wave, 1, 3, px < 5 ? a : b);
                        c.Rect(fx + 3 + px, ftop - 28 + wave, 1, 3, px < 5 ? b : a);
                    }

                    c.Rect(fx + 3, ftop - 32, 11, 1, f.Ink);
                    c.Rect(fx + 3, ftop - 25, 11, 1, f.Ink);
                    f.AddRoofItem("FlagPole", fx + 1, 2, ftop, ftop - 32);
                }

                break;
        }
    }

    /// <summary>Runs a drain pipe down one side of the wall when nothing else is on it.</summary>
    private static void Pipes(FacadeContext f, RandomNumberGenerator r)
    {
        if (r.Randf() > 0.4f || f.H < 100)
        {
            return;
        }

        Color metal = new(0.46f, 0.48f, 0.52f);
        bool left = r.Randf() < 0.5f;
        for (int side = 0; side < 2; side++)
        {
            int edge = (side == 0) == left ? 0 : f.W - 1;
            int dir = edge == 0 ? 1 : -1;
            while (f.C.In(edge, f.H - 30) && !f.C.Solid(edge, f.H - 30))
            {
                edge += dir;
            }

            int x = edge + (dir * 3) - (dir < 0 ? 1 : 0);
            int top = Top(f, x) + 6;
            int bottom = f.H - 8;
            if (bottom - top < 30 || !f.IsFree(x, top, 2, bottom - top) || !SolidBox(f, x, top, 2, bottom - top))
            {
                continue;
            }

            for (int y = top; y < bottom; y++)
            {
                f.C.Set(x, y, metal.Highlighted(0.25f));
                f.C.Set(x + 1, y, metal.Shadowed(0.3f));
            }

            for (int y = top + 6; y < bottom; y += 16)
            {
                f.C.Rect(x - 1, y, 4, 1, metal.Shadowed(0.5f));
            }

            f.C.Rect(x - 1, bottom, 4, 2, metal.Shadowed(0.4f));
            f.Use(x - 1, top, 4, bottom - top + 2);
            return;
        }
    }

    /// <summary>Hangs small awnings over some upper windows of homes and offices.</summary>
    private static void Awnings(FacadeContext f, RandomNumberGenerator r)
    {
        if (!Homey(f) && f.Kind is not (BuildingKind.Office or BuildingKind.Clinic or BuildingKind.Pharmacy))
        {
            return;
        }

        Color a = awningColors[r.RandiRange(0, awningColors.Length - 1)];
        foreach (FacadeOpening window in f.Openings.Where(o => o.Floor >= 1 && !o.Shop && o.Width >= 10).ToList())
        {
            if (r.Randf() > 0.22f)
            {
                continue;
            }

            int x = window.CenterX - (window.Width / 2) - 1;
            int y = window.Top - 5;
            int w = window.Width + 2;
            if (!SolidBox(f, x, y, w, 4) || !f.IsFree(x, y, w, 4))
            {
                continue;
            }

            FacadeDecor.Awning(f, x, y, w, 5, a, a.Mixed(new Color(0.94f, 0.92f, 0.86f), 0.7f));
            f.Use(x, y, w, 5);
        }
    }

    /// <summary>Adds shutters beside plain windows of homes and old buildings.</summary>
    private static void Shutters(FacadeContext f, RandomNumberGenerator r)
    {
        if (!Homey(f) || f.Kind == BuildingKind.Library)
        {
            return;
        }

        Color tone = shutterColors[r.RandiRange(0, shutterColors.Length - 1)];
        bool paired = r.Randf() < 0.5f;
        foreach (FacadeOpening window in f.Openings.Where(o => !o.Shop && o.Width is >= 8 and <= 26).ToList())
        {
            if (!paired || r.Randf() > 0.7f)
            {
                continue;
            }

            int x = window.CenterX - (window.Width / 2);
            int[] sides = [x - 4, x + window.Width + 1];
            if (!sides.All(s => SolidBox(f, s, window.Top, 3, window.Height) && f.IsFree(s, window.Top, 3, window.Height)))
            {
                continue;
            }

            foreach (int s in sides)
            {
                f.C.Rect(s - 1, window.Top - 1, 5, window.Height + 2, f.Ink);
                f.C.Rect(s, window.Top, 3, window.Height, tone);
                for (int y = window.Top + 1; y < window.Top + window.Height; y += 2)
                {
                    f.C.Rect(s, y, 3, 1, tone.Shadowed(0.3f));
                }

                f.C.Rect(s, window.Top, 1, window.Height, tone.Highlighted(0.25f));
                f.Use(s - 1, window.Top - 1, 5, window.Height + 2);
            }
        }
    }

    /// <summary>Mounts a lamp beside the front door.</summary>
    private static void WallLamp(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.DoorX <= 0 || r.Randf() > 0.3f)
        {
            return;
        }

        int side = r.Randf() < 0.5f ? -1 : 1;
        int x = f.DoorX + (side * ((f.DoorW / 2) + 8));
        int y = f.H - 62;
        if (!SolidBox(f, x - 5, y - 2, 11, 14) || !f.IsFree(x - 5, y - 2, 11, 14))
        {
            return;
        }

        FacadeDecor.Lamp(f, x, y, new Color(0.9f, 0.8f, 0.5f));
        f.Use(x - 5, y - 2, 11, 14);
    }
}
