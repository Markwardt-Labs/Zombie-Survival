namespace Markwardt.ZombieSurvival;

internal static partial class FacadeVariety
{
    private static readonly Color[] muralColors = [new(0.86f, 0.3f, 0.32f), new(0.24f, 0.62f, 0.82f), new(0.94f, 0.8f, 0.28f), new(0.3f, 0.7f, 0.46f), new(0.7f, 0.38f, 0.8f), new(0.96f, 0.6f, 0.3f)];

    /// <summary>The third round pass, from a random of its own: boarded windows, soot streaks of a fire, painted murals and a scaffold, so neighbours of one kind look more different still.</summary>
    private static void ThirdPass(FacadeContext f)
    {
        RandomNumberGenerator r = new() { Seed = ((ulong)(uint)f.Seed * 668265263UL) + 31UL };
        r.Randi();
        Boards(f, r);
        Soot(f, r);
        Mural(f, r);
        Scaffold(f, r);
    }

    /// <summary>Nails planks across some of the windows of a damaged building.</summary>
    private static void Boards(FacadeContext f, RandomNumberGenerator r)
    {
        float chance = f.Ruin switch { 0 => 0.04f, 1 => 0.2f, 2 => 0.4f, _ => 0.5f };
        Color wood = new(0.46f, 0.34f, 0.22f);
        foreach (FacadeOpening window in f.Openings.Where(o => o.Width is >= 7 and <= 40).ToList())
        {
            if (r.Randf() > chance)
            {
                continue;
            }

            int x = window.CenterX - (window.Width / 2);
            int planks = Math.Clamp(window.Height / 5, 2, 4);
            for (int i = 0; i < planks; i++)
            {
                int y = window.Top + 1 + (i * window.Height / planks);
                int shift = r.RandiRange(-1, 1);
                if (!f.C.In(x - 1, y) || !f.C.In(x + window.Width + 1, y + 2))
                {
                    continue;
                }

                Color plank = wood.Shadowed(r.Randf() * 0.25f);
                f.C.Rect(x - 1 + shift, y, window.Width + 2, 3, f.Ink);
                f.C.Rect(x + shift, y + 1, window.Width, 1, plank);
                f.C.Set(x + shift + 1, y + 1, plank.Highlighted(0.3f));
                f.C.Set(x + window.Width - 2 + shift, y + 1, new Color(0.3f, 0.3f, 0.34f));
            }

            f.Use(x - 1, window.Top, window.Width + 2, window.Height);
        }
    }

    /// <summary>Blackens the wall above the windows of a building that burned.</summary>
    private static void Soot(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.Ruin < 2 || r.Randf() > 0.55f)
        {
            return;
        }

        foreach (FacadeOpening window in f.Openings.Where(o => !o.Shop && o.Top > 14).ToList())
        {
            if (r.Randf() > 0.3f)
            {
                continue;
            }

            int reach = r.RandiRange(8, 18);
            for (int dx = 0; dx < window.Width; dx++)
            {
                int x = window.CenterX - (window.Width / 2) + dx;
                int height = Math.Max(2, reach - (Math.Abs((dx * 2) - window.Width) * reach / (window.Width * 2)) - r.RandiRange(0, 3));
                for (int dy = 1; dy <= height; dy++)
                {
                    int y = window.Top - dy;
                    if (f.C.In(x, y) && f.C.Solid(x, y))
                    {
                        Color p = f.C.Get(x, y);
                        f.C.Set(x, y, p.Mixed(new Color(0.06f, 0.05f, 0.06f), 0.6f - (0.3f * dy / height)));
                    }
                }
            }
        }
    }

    /// <summary>Paints a bold mural of blocks and shapes on a big plain stretch of wall.</summary>
    private static void Mural(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.Ruin > 1 || r.Randf() > 0.12f || Landmarks.Is(f.Kind))
        {
            return;
        }

        int w = r.RandiRange(26, 40);
        int h = r.RandiRange(18, 26);
        for (int attempt = 0; attempt < 10; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - w - 8));
            int y = f.Ground - h - r.RandiRange(8, 18);
            if (!Plain(f, x, y, w, h))
            {
                continue;
            }

            Color a = muralColors[r.RandiRange(0, muralColors.Length - 1)];
            Color b = muralColors[r.RandiRange(0, muralColors.Length - 1)];
            f.C.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
            f.C.Rect(x, y, w, h, a.Shadowed(0.35f));
            f.C.Ellipse(x + 3, y + 3, h - 6, h - 6, b);
            f.C.Ellipse(x + 5, y + 5, h - 10, h - 10, a.Highlighted(0.3f));
            f.C.Rect(x + h, y + h - 8, w - h - 3, 3, b.Highlighted(0.2f));
            f.C.Rect(x + h + 3, y + h - 14, w - h - 9, 3, a);
            f.C.Rect(x, y, w, 1, a.Highlighted(0.3f));
            f.Use(x - 1, y - 1, w + 2, h + 2);
            return;
        }
    }

    /// <summary>Stands a pole and plank scaffold against the wall of a building under repair.</summary>
    private static void Scaffold(FacadeContext f, RandomNumberGenerator r)
    {
        if (f.Ruin > 1 || r.Randf() > 0.07f || f.W < 90)
        {
            return;
        }

        int w = r.RandiRange(26, 38);
        int h = r.RandiRange(34, 50);
        for (int attempt = 0; attempt < 10; attempt++)
        {
            int x = r.RandiRange(8, Math.Max(9, f.W - w - 8));
            int y = f.Ground - h;
            if (!SolidBox(f, x, y, w, h) || !f.IsFree(x, y, w, h) || Math.Abs((x + (w / 2)) - f.DoorX) < (w / 2) + (f.DoorW / 2) + 4)
            {
                continue;
            }

            Color pole = new(0.5f, 0.5f, 0.54f);
            for (int px = x; px <= x + w - 2; px += w - 2)
            {
                f.C.Rect(px - 1, y, 4, h, f.Ink);
                f.C.Rect(px, y, 2, h, pole);
                f.C.Rect(px, y, 1, h, pole.Highlighted(0.3f));
            }

            for (int py = y + 6; py < f.Ground - 4; py += 14)
            {
                f.C.Rect(x - 1, py - 1, w + 2, 5, f.Ink);
                f.C.Rect(x, py, w, 3, new Color(0.5f, 0.38f, 0.24f));
                f.C.Rect(x, py, w, 1, new Color(0.62f, 0.5f, 0.34f));
            }

            f.Use(x - 1, y, w + 2, h);
            return;
        }
    }
}
