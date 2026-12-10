namespace Markwardt.ZombieSurvival;

/// <summary>Composite parts built from the basic painters: dormers, porches, shop windows, mailboxes.</summary>
internal static class FacadeParts
{
    private static readonly string[] stockWords = ["SALE", "FRESH", "WELCOME", "CLOSED", "OPEN", "BARTER", "SOLD", "DEALS", "SORRY", "NO CASH", "2 FOR 1", "REPAIRS"];

    public static void Dormer(FacadeContext f, int cx, int baseY, int w, Ramp wall, Ramp roof, Ramp trim)
    {
        FacadeCanvas c = f.C;
        int h = 16;
        int x = cx - (w / 2);
        int top = baseY - h;
        c.Rect(x - 1, top - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, top, w, h, wall.Base);
        c.Rect(x, top, w, h, wall.Base);
        c.Rect(x, top, 1, h, wall.Light);
        c.Rect(x + w - 1, top, 1, h, wall.Shade);
        int rise = (w / 2) + 3;
        for (int i = 0; i < rise; i++)
        {
            int span = (w / 2) + 2 - (i * ((w / 2) + 2) / rise);
            c.Rect(cx - span - 1, top - 1 - i, (span * 2) + 2, 1, f.Ink);
        }

        for (int i = 0; i < rise; i++)
        {
            int span = (w / 2) + 2 - (i * ((w / 2) + 2) / rise);
            Color tone = i % 3 == 2 ? roof.Dark : i % 3 == 0 ? roof.Light : roof.Base;
            c.Rect(cx - span, top - 1 - i + 1, (span * 2) + 1, 1, tone);
        }

        f.Attic = true;
        FacadeOpenings.Window(f, cx - ((w - 6) / 2), top + 3, w - 6, h - 6, trim, sill: false);
        f.Attic = false;
        c.Rect(x - 1, baseY, w + 2, 1, f.Ink);
    }

    public static void Porch(FacadeContext f, int cx, int doorTop, int w, Ramp roof, Ramp post, bool railing)
    {
        FacadeCanvas c = f.C;
        int x = cx - (w / 2);
        int y = doorTop - 10;
        c.Rect(x - 2, y - 1, w + 4, 8, f.Ink);
        for (int row = 0; row < 6; row++)
        {
            int inset = (5 - row) / 2;
            for (int px = x - 1 + inset; px < x + w + 1 - inset; px++)
            {
                Color tone = row == 5 ? roof.Dark : row == 0 ? roof.Light : (px / 3 % 2 == 0 ? roof.Base : roof.Shade);
                c.Set(px, y + row, tone);
            }
        }

        c.Rect(x, y + 6, w, 1, roof.Dark);
        for (int side = 0; side < 2; side++)
        {
            int px = side == 0 ? x : x + w - 3;
            c.Rect(px - 1, y + 7, 5, f.Ground - y - 6, f.Ink);
            c.Rect(px, y + 7, 3, f.Ground - y - 7, post.Base);
            c.Rect(px, y + 7, 1, f.Ground - y - 7, post.High);
            c.Rect(px + 2, y + 7, 1, f.Ground - y - 7, post.Shade);
            c.Rect(px - 1, y + 7, 5, 2, post.Light);
        }

        if (railing)
        {
            int ry = f.Ground - 12;
            for (int side = 0; side < 2; side++)
            {
                int rx = side == 0 ? x + 3 : x + w - 3 - 5;
                c.Rect(rx, ry, 5, 1, post.Light);
                for (int i = 0; i < 5; i += 2)
                {
                    c.Rect(rx + i, ry + 1, 1, 8, post.Shade);
                }
            }
        }

        f.Use(x - 2, y - 1, w + 4, 8);
    }

    public static void Mailbox(FacadeContext f, int x)
    {
        FacadeCanvas c = f.C;
        int g = f.Ground;
        c.Rect(x + 3, g - 8, 3, 8, f.Ink);
        c.Rect(x + 4, g - 8, 1, 8, new Color(0.45f, 0.35f, 0.25f));
        c.Rect(x, g - 14, 10, 7, f.Ink);
        c.Rect(x + 1, g - 13, 8, 5, new Color(0.3f, 0.36f, 0.5f));
        c.Rect(x + 1, g - 13, 8, 1, new Color(0.5f, 0.56f, 0.7f));
        c.Rect(x + 8, g - 13, 1, 5, new Color(0.22f, 0.26f, 0.38f));
        c.Rect(x + 9, g - 15, 1, 4, new Color(0.7f, 0.2f, 0.2f));
    }

    /// <summary>Returns the number of a house with a seed, from 10 to 99 whatever the sign of the seed.</summary>
    public static int NumberOf(int seed)
        => 10 + (int)((((seed * 7L) % 90) + 90) % 90);

    public static void HouseNumber(FacadeContext f, int x, int y)
    {
        FacadeCanvas c = f.C;
        string number = NumberOf(f.Seed).ToString();
        int w = PixelFont.Measure(number) + 4;

        // The plate goes right of the door, or left of it where a window is in the way, and nowhere rather than across the glass.
        bool Covers(int at) => f.Openings.Any(o => new Rect2I(o.CenterX - (o.Width / 2), o.Top, o.Width, o.Height).Intersects(new Rect2I(at - 1, y - 1, w + 2, 9)));
        if (Covers(x))
        {
            x -= 40 + w;
            if (x < 1 || Covers(x))
            {
                return;
            }
        }

        c.Rect(x - 1, y - 1, w + 2, 9, f.Ink);
        c.Rect(x, y, w, 7, new Color(0.78f, 0.74f, 0.64f));
        PixelFont.Draw(c, number, x + 2, y + 1, new Color(0.18f, 0.14f, 0.16f));
        f.NumberPlate = new Rect2I(x - 1, y - 1, w + 2, 9);
        f.Use(x - 1, y - 1, w + 2, 9);
    }

    /// <summary>A big display window: frame, glass with contents, reflections, optional decal text, damage.</summary>
    public static void ShopWindow(FacadeContext f, int x, int y, int w, int h, Ramp frame, ShopDisplay display, string? decal = null, int dividers = 0)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        bool wrecked = f.Ruined(0.12f);
        bool broken = wrecked || f.Ruined(0.18f);
        bool lit = !wrecked && f.Chance(f.LitChance);
        f.Record(x, y, w, h, true, false, broken: wrecked);
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Bevel(x, y, w, h, frame);
        int gx = x + 2;
        int gy = y + 2;
        int gw = w - 4;
        int gh = h - 4;
        c.Rect(gx - 1, gy - 1, gw + 2, gh + 2, f.Ink.Mixed(frame.Dark, 0.4f));
        Color back = lit ? FacadeColors.Warm.Mixed(FacadeColors.WarmDeep, 0.2f) : FacadeColors.GlassDark;
        c.Rect(gx, gy, gw, gh, back);
        if (lit)
        {
            c.Rect(gx, gy, gw, 2, FacadeColors.Warm.Darkened(0.2f));
            c.Rect(gx, gy + gh - (gh / 4), gw, gh / 4, FacadeColors.WarmDeep);
        }
        else
        {
            c.Rect(gx, gy + gh - (gh / 4), gw, gh / 4, FacadeColors.GlassDeep);
        }

        Contents(f, gx, gy, gw, gh, display, lit);
        if (!lit)
        {
            for (int py = gy; py < gy + gh; py++)
            {
                for (int px = gx; px < gx + gw; px++)
                {
                    c.Set(px, py, FacadeColors.GlassDark.WithAlpha(0.55f));
                }
            }
        }

        for (int streak = 0; streak < Math.Max(1, gw / 26); streak++)
        {
            int sx = gx + 6 + (streak * 26) + FacadeCanvas.Hash(streak, 6, f.Seed) % 8;
            for (int k = 0; k < gh; k++)
            {
                int px = sx + (gh - k) / 2;
                if (px >= gx && px < gx + gw)
                {
                    c.Set(px, gy + k, FacadeColors.SkyLight.WithAlpha(0.18f));
                    c.Set(px + 1, gy + k, FacadeColors.SkyLight.WithAlpha(0.18f));
                    if (streak % 2 == 0)
                    {
                        c.Set(px + 4, gy + k, FacadeColors.SkyLight.WithAlpha(0.1f));
                    }
                }
            }
        }

        for (int i = 1; i <= dividers; i++)
        {
            int dx = gx + (gw * i / (dividers + 1));
            c.Rect(dx - 1, gy, 2, gh, frame.Base);
            c.Rect(dx - 1, gy, 1, gh, frame.Light);
            c.Rect(dx, gy, 1, gh, frame.Shade);
        }

        if (decal != null && !wrecked && gw > 24)
        {
            Color paint = new(0.88f, 0.86f, 0.78f);
            int tw = PixelFont.Measure(decal);
            if (tw + 6 < gw)
            {
                PixelFont.Draw(c, decal, gx + (gw - tw) / 2, gy + 3, paint.WithAlpha(0.92f));
            }
        }

        if (broken)
        {
            int hx = gx + f.Int(2, Math.Max(3, gw - 14));
            int hw = f.Int(8, 14);
            Vector2I[] hole = [new(hx, gy), new(hx + hw, gy), new(hx + hw - 3, gy + (gh / 3)), new(hx + (hw / 2), gy + (gh / 2)), new(hx + 2, gy + (gh / 4))];
            c.Polygon(hole, FacadeColors.GlassDeep.Darkened(0.5f));
            for (int i = 1; i < 4; i++)
            {
                c.Line(hole[i].X, hole[i].Y, hole[i + 1].X, hole[i + 1].Y, FacadeColors.SkyLight);
            }

            c.Line(hx + (hw / 2), gy + (gh / 2), hx + (hw / 2) - 6, gy + gh - 2, FacadeColors.SkyLight.Darkened(0.2f));
            c.Line(hx + (hw / 2), gy + (gh / 2), hx + (hw / 2) + 9, gy + gh - 4, FacadeColors.SkyLight.Darkened(0.3f));
            for (int i = 0; i < 6; i++)
            {
                c.Set(hx + f.Int(-2, hw + 3), gy + gh - 1 - f.Int(0, 2), FacadeColors.SkyLight);
            }
        }

        f.Use(x - 1, y - 1, w + 2, h + 2);

        f.EndPart(rngState);
    }

    /// <summary>A stone arch around a double door, with a dark wooden tympanum above the leaves.</summary>
    public static void ArchedPortal(FacadeContext f, int cx, int bottom, int doorW, Ramp stone)
    {
        FacadeCanvas c = f.C;
        int w = doorW + 14;
        int h = 66;
        int x = cx - (w / 2);
        int top = bottom - h + 1;
        c.Shape(x - 1, top - 1, w + 2, h + 1, true, f.Ink);
        c.Shape(x, top, w, h, true, (px, py) =>
        {
            int inset = FacadeCanvas.ArchInset(w, py - top);
            return px == x + inset || py == top ? stone.High : px >= x + w - 2 - inset ? stone.Shade : (FacadeCanvas.Hash(px, py, f.Seed) % 7 == 0 ? stone.Light : stone.Base);
        });
        c.Shape(cx - (doorW / 2) - 1, top + 6, doorW + 2, h - 6, true, new Color(0.14f, 0.1f, 0.11f));
        c.Rect(cx - 2, top, 4, 5, stone.Light);
        c.Rect(cx - 2, top + 4, 4, 1, stone.Dark);
        f.Use(x - 1, top - 1, w + 2, h + 1);
    }

    public static string StockWord(FacadeContext f)
        => f.Pick(stockWords);

    private static void Contents(FacadeContext f, int gx, int gy, int gw, int gh, ShopDisplay display, bool lit)
    {
        FacadeCanvas c = f.C;
        Color wood = new(0.4f, 0.3f, 0.24f);
        switch (display)
        {
            case ShopDisplay.Goods:
            case ShopDisplay.Bottles:
                {
                    Color[] colors = display == ShopDisplay.Goods
                        ? [new Color(0.8f, 0.3f, 0.25f), new Color(0.85f, 0.7f, 0.3f), new Color(0.3f, 0.6f, 0.4f), new Color(0.3f, 0.5f, 0.8f), new Color(0.85f, 0.85f, 0.8f), new Color(0.7f, 0.45f, 0.25f)]
                        : [new Color(0.82f, 0.84f, 0.8f), new Color(0.35f, 0.65f, 0.5f), new Color(0.85f, 0.55f, 0.3f), new Color(0.5f, 0.6f, 0.85f)];
                    for (int shelf = gy + 9; shelf < gy + gh - 3; shelf += 9)
                    {
                        c.Rect(gx, shelf, gw, 1, wood);
                        for (int px = gx + 2; px < gx + gw - 3; px += 3)
                        {
                            int hash = FacadeCanvas.Hash(px, shelf, f.Seed);
                            if (hash % 5 == 0)
                            {
                                continue;
                            }

                            int ih = 3 + (hash / 7 % 4);
                            Color col = colors[hash / 11 % colors.Length];
                            c.Rect(px, shelf - ih, 2, ih, col);
                            c.Set(px, shelf - ih, col.Lightened(0.3f));
                        }
                    }

                    break;
                }

            case ShopDisplay.Bread:
                {
                    Color crust = new(0.72f, 0.48f, 0.24f);
                    c.Rect(gx, gy + (gh * 2 / 3), gw, 1, wood);
                    c.Rect(gx, gy + (gh / 3), gw, 1, wood);
                    for (int row = 0; row < 2; row++)
                    {
                        int sy = gy + (gh / 3) + (row * (gh / 3));
                        for (int px = gx + 2; px < gx + gw - 7; px += 8 + (FacadeCanvas.Hash(px, row, f.Seed) % 3))
                        {
                            int kind = FacadeCanvas.Hash(px, row + 3, f.Seed) % 3;
                            if (kind == 0)
                            {
                                c.Ellipse(px, sy - 4, 7, 4, crust.Shadowed(0.2f));
                                c.Ellipse(px, sy - 5, 7, 4, crust);
                                c.Set(px + 2, sy - 4, crust.Lightened(0.35f));
                                c.Set(px + 4, sy - 4, crust.Lightened(0.35f));
                            }
                            else if (kind == 1)
                            {
                                c.Rect(px, sy - 4, 7, 4, new Color(0.88f, 0.84f, 0.76f));
                                c.Rect(px, sy - 5, 7, 2, new Color(0.85f, 0.45f, 0.5f));
                            }
                            else
                            {
                                c.Rect(px, sy - 3, 8, 3, crust);
                                c.Rect(px + 1, sy - 4, 6, 1, crust.Lightened(0.2f));
                            }
                        }
                    }

                    break;
                }

            case ShopDisplay.Machines:
                {
                    int mw = 14;
                    Color body = new(0.62f, 0.64f, 0.68f);
                    int top = gy + (gh / 3);
                    for (int px = gx + 2; px + mw <= gx + gw - 1; px += mw + 2)
                    {
                        c.Rect(px, top, mw, gy + gh - top, f.Ink);
                        c.Rect(px + 1, top + 1, mw - 2, gy + gh - top - 1, body);
                        c.Rect(px + 1, top + 1, mw - 2, 3, body.Lightened(0.2f));
                        c.Set(px + 3, top + 2, new Color(0.8f, 0.3f, 0.3f));
                        c.Set(px + 5, top + 2, new Color(0.3f, 0.7f, 0.4f));
                        int cx = px + (mw / 2);
                        int cy = top + 4 + ((gy + gh - top - 5) / 2);
                        int r = Math.Min(5, (gy + gh - top - 6) / 2);
                        c.Ellipse(cx - r - 1, cy - r - 1, (r * 2) + 2, (r * 2) + 2, new Color(0.85f, 0.86f, 0.88f));
                        c.Ellipse(cx - r, cy - r, r * 2, r * 2, lit ? new Color(0.4f, 0.55f, 0.75f) : new Color(0.18f, 0.22f, 0.3f));
                        c.Set(cx - 1, cy - 1, new Color(0.8f, 0.9f, 1f));
                    }

                    c.Rect(gx, gy + gh - 3, gw, 3, wood);
                    break;
                }

            case ShopDisplay.Booths:
                {
                    Color seat = f.Pick(new Color(0.7f, 0.22f, 0.22f), new Color(0.2f, 0.5f, 0.55f), new Color(0.75f, 0.6f, 0.25f));
                    for (int px = gx + 3; px + 18 <= gx + gw - 2; px += 24)
                    {
                        c.Rect(px, gy + (gh / 2) - 4, 5, 12, seat);
                        c.Rect(px + 14, gy + (gh / 2) - 4, 5, 12, seat);
                        c.Rect(px + 5, gy + (gh / 2) + 2, 9, 2, new Color(0.8f, 0.78f, 0.7f));
                        c.Rect(px + 8, gy + (gh / 2) + 4, 3, 5, new Color(0.4f, 0.4f, 0.44f));
                        c.Rect(px, gy + (gh / 2) - 4, 5, 1, seat.Lightened(0.3f));
                        c.Rect(px + 14, gy + (gh / 2) - 4, 5, 1, seat.Lightened(0.3f));
                    }

                    c.Rect(gx, gy + gh - 4, gw, 4, new Color(0.7f, 0.72f, 0.7f));
                    for (int px = gx; px < gx + gw; px += 4)
                    {
                        c.Rect(px, gy + gh - 4, 2, 4, new Color(0.2f, 0.2f, 0.25f));
                    }

                    break;
                }

            case ShopDisplay.Desks:
                {
                    for (int px = gx + 3; px + 9 <= gx + gw - 2; px += 14)
                    {
                        c.Rect(px, gy + gh - 8, 9, 2, wood);
                        c.Rect(px + 1, gy + gh - 6, 1, 6, wood);
                        c.Rect(px + 7, gy + gh - 6, 1, 6, wood);
                        c.Rect(px + 2, gy + gh - 13, 4, 4, lit ? new Color(0.7f, 0.85f, 0.7f) : new Color(0.2f, 0.3f, 0.3f));
                    }

                    break;
                }

            default:
                break;
        }
    }
}
