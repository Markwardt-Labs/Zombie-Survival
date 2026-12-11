namespace Markwardt.ZombieSurvival;

/// <summary>Grime, stains, peeling paint, cracks, scorch marks, graffiti and ivy applied over the finished wall.</summary>
internal static class FacadeWeather
{
    private static readonly string[] tags =
    [
        "RUN", "HELP US", "DEAD", "NO HOPE", "TURN BACK", "RIP", "GONE", "THEY COME", "SAFE ZONE", "STAY OUT", "PRAY", "LOOT", "DAY 31", "NO ENTRY", "GO NORTH", "WE TRIED", "BITTEN", "KEEP OUT", "NO FOOD", "HIDE", "ALL LOST", "QUIET", "BOIL IT", "3 INSIDE", "LIARS", "STILL HERE", "MOM CALL", "DONT STOP",
    ];

    // A hanging blade sign covers this much of a facade from either side, once the sign is in the street.
    private static readonly int cornerWidth = 24;

    /// <summary>Returns where a painted word starts so that it stays readable beside a blade sign hanging on either corner.</summary>
    public static int ClearOfCorners(int x, int width, int facadeWidth)
        => Math.Clamp(x, Math.Min(cornerWidth, (facadeWidth - width) / 2), Math.Max((facadeWidth - width) / 2, facadeWidth - cornerWidth - width));

    /// <summary>Applies all weathering; wall is the area of plain wall where marks may go, stained at the base and sides.</summary>
    public static void Apply(FacadeContext f, Rect2I wall, Ramp wallRamp)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        Grime(f, wall);
        Stains(f, wall);
        if (f.Ruin >= 1)
        {
            Peeling(f, wall, wallRamp, 1 + f.Ruin);
            Cracks(f, wall, f.Ruin);
        }

        if (f.Ruin >= 2)
        {
            Scorch(f, wall);
        }

        if (f.Ruin >= 1 && f.Chance(0.3f * f.Ruin))
        {
            Graffiti(f, wall);
        }

        if (f.Ruin >= 1)
        {
            int vines = f.Ruin == 1 ? (f.Chance(0.4f) ? 1 : 0) : f.Int(1, f.Ruin + 2);
            for (int i = 0; i < vines; i++)
            {
                int vx = f.Int(wall.Position.X + 2, wall.End.X - 2);
                if (f.IsFree(vx - 2, wall.End.Y - 20, 4, 20) || f.Chance(0.3f))
                {
                    FacadeDecor.Ivy(f, vx, wall.Position.Y + 8, f.Int(14, 20 + (f.Ruin * 14)));
                }
            }
        }

        if (f.Ruin >= 3)
        {
            Holes(f, wall, wallRamp);
        }

        c.Rect(0, 0, 0, 0, f.Ink);

        f.EndPart(rngState);
    }

    private static void Grime(FacadeContext f, Rect2I wall)
    {
        FacadeCanvas c = f.C;
        int rows = 7 + f.Ruin;
        for (int i = 0; i < rows; i++)
        {
            int py = f.Ground - i;
            float alpha = 0.34f - (i * 0.04f);
            for (int px = wall.Position.X; px < wall.End.X; px++)
            {
                int h = FacadeCanvas.Hash(px, py, f.Seed) % 100;
                if (h < 78 - (i * 9))
                {
                    c.SetOver(px, py, new Color(0.1f, 0.08f, 0.1f, alpha));
                }
            }
        }
    }

    private static void Stains(FacadeContext f, Rect2I wall)
    {
        FacadeCanvas c = f.C;
        List<Rect2I> snapshot = [.. f.Used];
        foreach (Rect2I used in snapshot)
        {
            if (!f.Chance(0.25f + (0.2f * f.Ruin)) || used.Size.X > 40)
            {
                continue;
            }

            int streaks = f.Int(1, 3);
            for (int i = 0; i < streaks; i++)
            {
                int sx = used.Position.X + f.Int(2, Math.Max(3, used.Size.X - 2));
                int len = f.Int(5, 16 + (f.Ruin * 4));
                for (int k = 0; k < len; k++)
                {
                    int py = used.End.Y + k;
                    if (f.IsFree(sx, py, 1, 1) && py < f.Ground - 6)
                    {
                        c.SetOver(sx, py, new Color(0.12f, 0.1f, 0.12f, 0.22f - (k * 0.008f)));
                    }
                }
            }
        }

        if (f.Ruin >= 1)
        {
            for (int i = 0; i < wall.Size.X / 14; i++)
            {
                int sx = f.Int(wall.Position.X, wall.End.X);
                int sy = wall.Position.Y + f.Int(0, 8);
                int len = f.Int(8, 30);
                for (int k = 0; k < len; k++)
                {
                    if (f.IsFree(sx, sy + k, 1, 1) && sy + k < f.Ground - 6)
                    {
                        c.SetOver(sx, sy + k, new Color(0.1f, 0.08f, 0.1f, 0.14f));
                    }
                }
            }
        }
    }

    private static void Peeling(FacadeContext f, Rect2I wall, Ramp r, int count)
    {
        FacadeCanvas c = f.C;
        for (int i = 0; i < count; i++)
        {
            int pw = f.Int(5, 13);
            int ph = f.Int(3, 8);
            int px = f.Int(wall.Position.X + 2, Math.Max(wall.Position.X + 3, wall.End.X - pw - 2));
            int py = f.Int(wall.Position.Y + 4, Math.Max(wall.Position.Y + 5, wall.End.Y - ph - 8));
            if (!f.IsFree(px, py, pw, ph))
            {
                continue;
            }

            Color under = r.Dark.Mixed(new Color(0.45f, 0.38f, 0.32f), 0.55f);
            for (int row = 0; row < ph; row++)
            {
                int inset = row == 0 || row == ph - 1 ? 2 : (FacadeCanvas.Hash(row, i, f.Seed) % 3 == 0 ? 1 : 0);
                for (int col = inset; col < pw - inset; col++)
                {
                    bool edge = col == inset || row == 0;
                    c.SetOver(px + col, py + row, edge ? r.High : (row + col) % 5 == 0 ? under.Lightened(0.1f) : under);
                }
            }

            c.Rect(px + 2, py + ph, pw - 3, 1, new Color(0.08f, 0.07f, 0.1f, 0.5f));
            for (int k = 0; k < 3; k++)
            {
                c.SetOver(px + f.Int(0, pw), py + ph + 2 + f.Int(0, 4), r.Light);
            }
        }
    }

    private static void Cracks(FacadeContext f, Rect2I wall, int count)
    {
        FacadeCanvas c = f.C;
        Color crack = new(0.1f, 0.08f, 0.1f);
        for (int i = 0; i < count; i++)
        {
            int x = f.Int(wall.Position.X + 4, wall.End.X - 4);
            int y = f.Int(wall.Position.Y + 2, Math.Max(wall.Position.Y + 3, wall.Position.Y + wall.Size.Y / 2));
            int len = f.Int(8, 22);
            for (int k = 0; k < len; k++)
            {
                if (f.IsFree(x, y, 1, 1))
                {
                    c.SetOver(x, y, crack);
                    if (k % 5 == 0)
                    {
                        c.SetOver(x + 1, y, crack.WithAlpha(0.5f));
                    }
                }

                y++;
                x += f.Pick(-1, 0, 0, 1);
                if (f.Chance(0.12f))
                {
                    int bx = x;
                    for (int b = 0; b < 4; b++)
                    {
                        bx += f.Pick(-1, 1);
                        c.SetOver(bx, y + b, crack);
                    }
                }
            }
        }
    }

    private static void Scorch(FacadeContext f, Rect2I wall)
    {
        FacadeCanvas c = f.C;
        List<Rect2I> windows = [.. f.Used.Where(u => u.Size.X < 36 && u.Size.Y < 40 && u.Position.Y > wall.Position.Y)];
        int plumes = f.Ruin - 1;
        for (int i = 0; i < plumes && windows.Count > 0; i++)
        {
            Rect2I source = windows[f.Int(0, windows.Count)];
            int cx = source.Position.X + (source.Size.X / 2);
            int height = f.Int(14, 26);
            for (int k = 0; k < height; k++)
            {
                int py = source.Position.Y - 1 - k;
                int half = Math.Max(2, (source.Size.X / 2) + 1 - (k / 4) + (k < 4 ? 1 : 0));
                float alpha = Math.Max(0.12f, 0.5f - (k * 0.02f));
                for (int px = cx - half; px <= cx + half; px++)
                {
                    if (Math.Abs(px - cx) >= half && FacadeCanvas.Hash(px, py, f.Seed) % 2 == 0)
                    {
                        continue;
                    }

                    if (f.IsFree(px, py, 1, 1) || py < source.Position.Y - 2)
                    {
                        c.SetOver(px, py, new Color(0.05f, 0.04f, 0.06f, alpha));
                    }
                }
            }

            c.Rect(source.Position.X + 2, source.Position.Y + 2, 0, 0, f.Ink);
        }
    }

    private static void Graffiti(FacadeContext f, Rect2I wall)
    {
        FacadeCanvas c = f.C;
        string tag = f.Pick(tags);
        int scale = tag.Length <= 6 ? 2 : 1;
        int tw = PixelFont.Measure(tag, scale);
        int th = 5 * scale;
        for (int attempt = 0; attempt < 12; attempt++)
        {
            int x = ClearOfCorners(f.Int(wall.Position.X + 2, Math.Max(wall.Position.X + 3, wall.End.X - tw - 4)), tw, f.W);
            int y = f.Int(wall.Position.Y + 6, Math.Max(wall.Position.Y + 7, wall.End.Y - th - 12));
            if (!f.IsFree(x - 2, y - 2, tw + 4, th + 10))
            {
                continue;
            }

            Color paint = f.Pick(new Color(0.72f, 0.18f, 0.16f), new Color(0.85f, 0.85f, 0.8f), new Color(0.2f, 0.2f, 0.25f), new Color(0.82f, 0.7f, 0.2f), new Color(0.2f, 0.6f, 0.75f));
            PixelFont.Draw(c, tag, x + 1, y + 1, new Color(0.08f, 0.06f, 0.1f, 0.6f), scale);
            PixelFont.Draw(c, tag, x, y, paint, scale);
            for (int i = 0; i < tw; i += 4)
            {
                if (f.Chance(0.5f))
                {
                    int len = f.Int(2, 6);
                    c.Rect(x + i, y + th, 1, len, paint.WithAlpha(0.8f));
                    c.Set(x + i, y + th + len, paint.Lightened(0.2f));
                }
            }

            f.Use(x - 1, y - 1, tw + 2, th + 6);
            f.Tags.Add(new Rect2I(x, y, tw + 1, th + 6));
            return;
        }
    }

    private static void Holes(FacadeContext f, Rect2I wall, Ramp r)
    {
        FacadeCanvas c = f.C;
        int count = f.Int(1, 3);
        for (int i = 0; i < count; i++)
        {
            int w = f.Int(9, 18);
            int h = f.Int(6, 12);
            int x = f.Int(wall.Position.X + 3, Math.Max(wall.Position.X + 4, wall.End.X - w - 3));
            int y = f.Int(wall.Position.Y + 8, Math.Max(wall.Position.Y + 9, wall.End.Y - h - 10));
            if (!f.IsFree(x, y, w, h))
            {
                continue;
            }

            for (int row = 0; row < h; row++)
            {
                float ny = ((row + 0.5f) / h * 2f) - 1f;
                int span = (int)(w / 2f * MathF.Sqrt(Math.Max(0f, 1f - (ny * ny))));
                span += FacadeCanvas.Hash(row, i, f.Seed) % 3 - 1;
                for (int col = (w / 2) - span; col < (w / 2) + span; col++)
                {
                    int depth = Math.Min(col - ((w / 2) - span), (w / 2) + span - 1 - col);
                    Color inner = depth == 0 ? r.Dark : (row < 2 ? new Color(0.14f, 0.12f, 0.15f) : new Color(0.07f, 0.06f, 0.09f));
                    c.SetOver(x + col, y + row, inner);
                }
            }

            for (int k = 0; k < w; k += 3)
            {
                c.SetOver(x + k, y + h - 1 + f.Int(0, 2), r.Light);
            }

            c.SetOver(x + (w / 2), y + h + 1, r.Shade);
            f.Use(x - 1, y - 1, w + 2, h + 3);
        }
    }
}
