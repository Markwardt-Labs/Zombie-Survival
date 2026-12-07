namespace Markwardt.ZombieSurvival;

/// <summary>Awnings, signs, balconies, fire escapes, columns and street clutter.</summary>
internal static class FacadeDecor
{
    private static readonly Color metalDark = new(0.2f, 0.21f, 0.25f);

    private static readonly Color metalLight = new(0.5f, 0.52f, 0.56f);

    /// <summary>A striped canvas awning with a scalloped valance; may sag, tear and collapse at higher ruin.</summary>
    public static void Awning(FacadeContext f, int x, int y, int w, int h, Color a, Color b, bool striped = true)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        bool collapsed = f.Ruined(0.28f);
        bool leftDrop = f.Chance(0.5f);
        int dropMax = collapsed ? f.Int(8, 14) : 0;
        int tears = f.Ruin >= 2 ? f.Int(1, 4) : 0;
        int stripeW = f.Pick(4, 5, 6);
        for (int col = 0; col < w; col++)
        {
            int t = leftDrop ? w - 1 - col : col;
            int drop = collapsed ? (int)(dropMax * ((float)t / w) * ((float)t / w)) : 0;
            Color stripe = !striped || (col / stripeW) % 2 == 0 ? a : b;
            int slope = h - 3;
            c.Set(col + x, y + drop - 1, f.Ink);
            for (int row = 0; row < h; row++)
            {
                Color tone = stripe;
                if (row < slope)
                {
                    tone = row == 0 ? stripe.Highlighted(0.22f) : row >= slope - 1 ? stripe.Shadowed(0.22f) : stripe;
                }
                else
                {
                    if (row == h - 1 && (col % stripeW) is 0 or 1)
                    {
                        continue;
                    }

                    tone = stripe.Shadowed(0.12f);
                    if (row == slope)
                    {
                        tone = stripe.Shadowed(0.3f);
                    }
                }

                if (col == 0)
                {
                    tone = tone.Lightened(0.12f);
                }

                c.Set(col + x, y + drop + row, tone);
            }

            c.Set(col + x, y + drop + h, f.Ink);
        }

        for (int i = 0; i < tears; i++)
        {
            int tx = x + f.Int(2, Math.Max(3, w - 6));
            c.Rect(tx, y + h - 6 + 0, f.Int(2, 4), 6, new Color(0.1f, 0.08f, 0.1f));
            c.Rect(tx + 1, y + h - 8, 1, 3, new Color(0.1f, 0.08f, 0.1f));
        }

        c.Rect(x - 1, y - 1, 1, h + 2, f.Ink);
        c.Rect(x + w, y - 1, 1, h + 2, f.Ink);
        if (!collapsed)
        {
            for (int px = x + 2; px < x + w - 1; px += 3)
            {
                c.SetOver(px, y + h + 1, new Color(0.05f, 0.04f, 0.08f, 0.45f));
                c.SetOver(px + 1, y + h + 2, new Color(0.05f, 0.04f, 0.08f, 0.3f));
            }
        }

        f.Use(x, y - 1, w, h + 3 + dropMax);

        f.EndPart(rngState);
    }

    /// <summary>A painted wooden or metal sign board with the business name; letters drop out with ruin.</summary>
    public static void SignBoard(FacadeContext f, int x, int y, int w, int h, Ramp board, Color text, string name, bool rim = true, int maxScale = 2)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, y, w, h, board.Base);
        c.Rect(x, y, w, 1, board.Light);
        c.Rect(x, y + h - 1, w, 1, board.Shade);
        c.Rect(x, y, 1, h, board.Light);
        c.Rect(x + w - 1, y, 1, h, board.Shade);
        if (rim && h >= 9)
        {
            c.Frame(x + 2, y + 2, w - 4, h - 4, text.Mixed(board.Base, 0.55f));
        }

        int pad = rim && h >= 9 ? 3 : 2;
        int ruin = f.Ruin;
        PixelFont.DrawFit(c, name, x + pad, y + pad, w - (2 * pad), h - (2 * pad), text, maxScale, i => ruin >= 2 && FacadeCanvas.Hash(i, 11, f.Seed) % 100 < ruin * 9);
        for (int px = x + 2; px < x + w - 2; px += 7)
        {
            c.Set(px, y + 1, board.Dark);
        }

        if (f.Ruin >= 3 && f.Chance(0.6f))
        {
            int cw = f.Int(5, 9);
            for (int i = 0; i < cw; i++)
            {
                c.Rect(x + w - cw + i, y - 1, 1, (cw - i) / 2 + 1, new Color(0.14f, 0.1f, 0.15f));
            }
        }

        f.Use(x - 1, y - 1, w + 2, h + 2);
        f.SignY = y;
    }

    /// <summary>A neon tube sign on a dark backing.</summary>
    public static void NeonSign(FacadeContext f, int x, int y, int w, int h, string name, Color glow)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        Color back = new(0.1f, 0.09f, 0.13f);
        c.Rect(x, y, w, h, back);
        c.Rect(x, y, w, 1, back.Lightened(0.15f));
        bool dead = f.Ruined(0.25f);
        Color tube = dead ? glow.Darkened(0.55f) : glow;
        if (dead)
        {
            PixelFont.DrawFit(c, name, x + 2, y + 2, w - 4, h - 4, tube, 2, i => i % 3 == 1);
        }
        else
        {
            int scale = PixelFont.Measure(name, 2) <= w - 4 && h >= 12 ? 2 : 1;
            int tw = PixelFont.Measure(name, scale);
            if (tw > w - 4)
            {
                PixelFont.DrawFit(c, name, x + 2, y + 2, w - 4, h - 4, tube, 1);
            }
            else
            {
                PixelFont.DrawNeon(c, name, x + ((w - tw) / 2), y + ((h - (5 * scale)) / 2), tube, scale);
            }
        }

        f.Use(x - 1, y - 1, w + 2, h + 2);
        f.SignY = y;
    }

    /// <summary>A bracket with a board hanging from chains; sags to one side when ruined.</summary>
    public static void HangingSign(FacadeContext f, int x, int y, int w, int h, Ramp board, Color text, string name)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        Color iron = new(0.17f, 0.15f, 0.18f);
        c.Rect(x - 1, y - 1, w + 8, 3, f.Ink);
        c.Rect(x, y, w + 6, 1, iron.Lightened(0.15f));
        c.Rect(x, y + 1, w + 6, 1, iron);
        c.Line(x, y + 2, x + 4, y + 6, iron);
        FacadeCanvas temp = new(w + 4, h + 8);
        temp.Rect(1, 1, w + 2, h + 2, f.Ink);
        temp.Rect(2, 2, w, h, board.Base);
        temp.Rect(2, 2, w, 1, board.Light);
        temp.Rect(2, h + 1, w, 1, board.Shade);
        temp.Rect(2, 2, 1, h, board.Light);
        temp.Rect(w + 1, 2, 1, h, board.Shade);
        PixelFont.DrawFit(temp, name, 4, 3, w - 4, h - 2, text, 1);
        bool snapped = f.Ruined(0.3f);
        int tilt = snapped ? f.Int(5, 9) : 0;
        Func<int, int> shift = px => tilt * px / Math.Max(1, w + 3);
        c.Rect(x + 4, y + 2, 1, 4, iron);
        if (!snapped)
        {
            c.Rect(x + w + 1, y + 2, 1, 4, iron);
        }

        c.Blit(temp, x + 1, y + 4, shift);
        f.Use(x, y - 1, w + 8, h + 8 + tilt);

        f.EndPart(rngState);
    }

    public static void Balcony(FacadeContext f, int x, int y, int w, Ramp r)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        c.Rect(x - 3, y - 1, w + 6, 5, f.Ink);
        FacadeWalls.Band(c, x - 2, y, w + 4, 3, r);
        c.Rect(x - 2, y + 3, w + 4, 1, r.Dark);
        int rail = 9;
        c.Rect(x - 2, y - rail - 1, w + 4, 1, f.Ink);
        c.Rect(x - 2, y - rail, w + 4, 1, metalLight);
        for (int px = x - 1; px < x + w + 1; px += 3)
        {
            c.Rect(px, y - rail + 1, 1, rail - 1, metalDark);
        }

        c.Rect(x - 2, y - rail, 1, rail, f.Ink);
        c.Rect(x + w + 1, y - rail, 1, rail, f.Ink);
        if (f.Chance(0.5f))
        {
            int px = x + f.Int(2, Math.Max(3, w - 6));
            c.Rect(px, y - 6, 5, 6, new Color(0.45f, 0.3f, 0.22f));
            c.Rect(px + 1, y - 9, 3, 3, f.Ruin >= 2 ? new Color(0.38f, 0.34f, 0.2f) : new Color(0.3f, 0.5f, 0.28f));
        }

        f.Use(x - 3, y - rail - 1, w + 6, rail + 5);

        f.EndPart(rngState);
    }

    public static void FireEscape(FacadeContext f, int x, int top, int w, int floors, int floorH)
    {
        FacadeCanvas c = f.C;
        for (int i = 0; i < floors; i++)
        {
            int py = top + (i * floorH);
            c.Rect(x - 1, py - 1, w + 2, 4, f.Ink);
            c.Rect(x, py, w, 2, metalDark);
            c.Rect(x, py, w, 1, metalLight);
            c.Rect(x - 1, py - 9, w + 2, 1, f.Ink);
            c.Rect(x, py - 8, w, 1, metalLight);
            for (int px = x; px < x + w; px += 4)
            {
                c.Rect(px, py - 7, 1, 7, metalDark);
            }

            if (i < floors - 1)
            {
                bool flip = i % 2 == 1;
                int sx0 = flip ? x + 2 : x + w - 8;
                int sx1 = flip ? x + w - 8 : x + 2;
                for (int t = 0; t < 2; t++)
                {
                    c.Line(sx0 + t, py + 2, sx1 + t, py + floorH, f.Ink);
                    c.Line(sx0 + 2 + t, py + 2, sx1 + 2 + t, py + floorH, metalDark);
                }

                c.Line(sx0 + 3, py - 4, sx1 + 3, py + floorH - 8, metalLight);
                for (int s = 0; s < 6; s++)
                {
                    int sx = sx0 + ((sx1 - sx0) * s / 5);
                    int sy = py + 3 + ((floorH - 3) * s / 5);
                    c.Rect(sx, sy, 6, 1, metalLight);
                }
            }
        }

        int ladder = top + ((floors - 1) * floorH);
        if (f.Ruin < 3)
        {
            c.Line(x + w - 4, ladder + 3, x + w - 4, f.Ground - 6, metalDark);
            c.Line(x + w - 8, ladder + 3, x + w - 8, f.Ground - 6, metalDark);
            for (int py = ladder + 6; py < f.Ground - 6; py += 3)
            {
                c.Rect(x + w - 8, py, 5, 1, metalLight);
            }
        }

        f.Use(x - 1, top - 9, w + 2, (floors * floorH) + 9);
    }

    public static void Bin(FacadeContext f, int x)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        int g = f.Ground;
        Color metal = new(0.42f, 0.45f, 0.46f);
        if (f.Ruin >= 2)
        {
            c.Rect(x - 1, g - 8, 12, 9, f.Ink);
            c.Rect(x, g - 7, 10, 7, metal);
            c.Rect(x, g - 7, 10, 1, metal.Lightened(0.25f));
            c.Rect(x, g - 2, 10, 2, metal.Shadowed(0.3f));
            c.Rect(x + 2, g - 7, 1, 7, metal.Shadowed(0.2f));
            c.Rect(x + 6, g - 7, 1, 7, metal.Shadowed(0.2f));
            c.Rect(x + 10, g - 6, 1, 5, new Color(0.08f, 0.07f, 0.1f));
            c.Rect(x + 13, g - 6, 4, 6, f.Ink);
            c.Rect(x + 14, g - 5, 2, 5, metal.Shadowed(0.1f));
            Color[] junk = [new Color(0.7f, 0.68f, 0.6f), new Color(0.4f, 0.5f, 0.38f), new Color(0.55f, 0.35f, 0.3f), new Color(0.8f, 0.8f, 0.76f)];
            for (int i = 0; i < 9; i++)
            {
                c.Set(x - 2 - (i * 2) + f.Int(0, 2), g - f.Int(0, 3), junk[i % junk.Length]);
            }
        }
        else
        {
            c.Rect(x - 1, g - 11, 10, 12, f.Ink);
            c.Rect(x, g - 9, 8, 9, metal);
            c.Rect(x, g - 9, 1, 9, metal.Lightened(0.2f));
            c.Rect(x + 6, g - 9, 2, 9, metal.Shadowed(0.25f));
            c.Rect(x + 3, g - 8, 1, 7, metal.Shadowed(0.15f));
            c.Rect(x - 1, g - 11, 10, 2, metal.Lightened(0.15f));
            c.Rect(x - 1, g - 11, 10, 1, f.Ink);
            c.Rect(x + 3, g - 12, 2, 1, f.Ink);
        }

        f.EndPart(rngState);
    }

    public static void CartCorral(FacadeContext f, int x, int w)
    {
        FacadeCanvas c = f.C;
        int g = f.Ground;
        Color metal = new(0.58f, 0.6f, 0.64f);
        int carts = Math.Max(1, (w - 8) / 7);
        for (int i = 0; i < carts; i++)
        {
            int cx = x + 3 + (i * 7);
            c.Rect(cx, g - 14, 10, 7, f.Ink);
            for (int py = g - 13; py < g - 8; py++)
            {
                for (int px = cx + 1; px < cx + 9; px++)
                {
                    c.Set(px, py, ((px + py) & 1) == 0 ? metal : metal.Shadowed(0.4f));
                }
            }

            c.Line(cx + 9, g - 14, cx + 12, g - 16, metal);
            c.Rect(cx + 1, g - 8, 8, 1, metal.Shadowed(0.3f));
            c.Rect(cx + 1, g - 7, 1, 5, metal.Shadowed(0.4f));
            c.Rect(cx + 7, g - 7, 1, 5, metal.Shadowed(0.4f));
            c.Rect(cx + 1, g - 2, 2, 2, f.Ink);
            c.Rect(cx + 7, g - 2, 2, 2, f.Ink);
        }

        c.Rect(x, g - 18, 2, 18, f.Ink);
        c.Rect(x + w - 2, g - 18, 2, 18, f.Ink);
        c.Rect(x, g - 18, w, 2, f.Ink);
        c.Rect(x, g - 18, w, 1, metalLight);
        c.Rect(x, g - 6, w, 1, f.Ink);
        c.Rect(x, g - 5, 1, 5, new Color(0.7f, 0.2f, 0.2f));
    }

    public static void LaundryLine(FacadeContext f, int x0, int x1, int y)
    {
        FacadeCanvas c = f.C;
        int sag = 3;
        int w = x1 - x0;
        for (int px = x0; px <= x1; px++)
        {
            float t = (px - x0) / (float)Math.Max(1, w);
            c.Set(px, y + (int)MathF.Round(4f * sag * t * (1f - t)), new Color(0.75f, 0.72f, 0.65f));
        }

        Color[] cloth = [new Color(0.75f, 0.74f, 0.7f), new Color(0.7f, 0.3f, 0.3f), new Color(0.3f, 0.45f, 0.65f), new Color(0.85f, 0.75f, 0.4f), new Color(0.4f, 0.6f, 0.45f)];
        for (int px = x0 + 4; px < x1 - 5; px += f.Int(6, 10))
        {
            float t = (px - x0) / (float)Math.Max(1, w);
            int py = y + (int)MathF.Round(4f * sag * t * (1f - t)) + 1;
            Color cl = cloth[FacadeCanvas.Hash(px, 3, f.Seed) % cloth.Length];
            int cw = f.Int(3, 6);
            int ch = f.Int(3, 7);
            c.Rect(px, py, cw, ch, f.Ink);
            c.Rect(px + 1, py, cw - 2, ch - 1, cl);
            c.Rect(px + 1, py, cw - 2, 1, cl.Lightened(0.2f));
            c.Set(px + cw - 2, py + ch - 2, cl.Shadowed(0.3f));
        }

        f.Use(x0, y - 1, w, 12);
    }

    public static void Column(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 2, y - 1, w + 4, h + 2, f.Ink);
        FacadeWalls.Band(c, x - 1, y, w + 2, 3, r);
        FacadeWalls.Band(c, x - 1, y + h - 3, w + 2, 3, r);
        c.Rect(x, y + 3, w, h - 6, r.Base);
        for (int px = x; px < x + w; px++)
        {
            int rel = px - x;
            Color tone = rel < 2 ? r.High : rel < w / 3 ? r.Light : rel > w - 3 ? r.Shade : r.Base;
            if (rel == w - 1)
            {
                tone = r.Dark;
            }

            c.Rect(px, y + 3, 1, h - 6, tone);
            if (rel % 3 == 2 && rel < w - 2)
            {
                c.Rect(px, y + 3, 1, h - 6, tone.Shadowed(0.1f));
            }
        }
    }

    public static void Cross(FacadeContext f, int cx, int y, int h, Color color)
    {
        FacadeCanvas c = f.C;
        int arm = h / 3;
        c.Rect(cx - 2, y - 1, 5, h + 2, f.Ink);
        c.Rect(cx - 1 - arm, y + arm - 1, (arm * 2) + 3, 5, f.Ink);
        c.Rect(cx - 1, y, 3, h, color);
        c.Rect(cx - arm, y + arm, (arm * 2) + 1, 3, color);
        c.Rect(cx - 1, y, 1, h, color.Lightened(0.25f));
        c.Rect(cx + 1, y + arm + 1, 1, h - arm - 1, color.Shadowed(0.25f));
    }

    /// <summary>A square plaque with a bold cross, used for clinics and pharmacies.</summary>
    public static void MedicalCross(FacadeContext f, int cx, int cy, int size, Color color, bool lit = true)
    {
        FacadeCanvas c = f.C;
        int half = size / 2;
        c.Rect(cx - half - 1, cy - half - 1, size + 2, size + 2, f.Ink);
        c.Rect(cx - half, cy - half, size, size, new Color(0.82f, 0.82f, 0.78f));
        int arm = Math.Max(2, size / 4);
        Color tone = f.Ruined(0.2f) ? color.Darkened(0.4f) : color;
        c.Rect(cx - arm / 2 - 1, cy - half + 2, arm + 1, size - 4, tone);
        c.Rect(cx - half + 2, cy - arm / 2 - 1, size - 4, arm + 1, tone);
        c.Rect(cx - half, cy + half - 1, size, 1, new Color(0.62f, 0.62f, 0.6f));
        if (lit)
        {
            c.Set(cx - arm / 2 - 1, cy - half + 2, tone.Lightened(0.4f));
        }

        f.Use(cx - half - 1, cy - half - 1, size + 2, size + 2);
    }

    public static void Clock(FacadeContext f, int cx, int cy, int radius)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        c.Ellipse(cx - radius - 2, cy - radius - 2, (radius * 2) + 4, (radius * 2) + 4, f.Ink);
        c.Ellipse(cx - radius - 1, cy - radius - 1, (radius * 2) + 2, (radius * 2) + 2, new Color(0.6f, 0.5f, 0.3f));
        c.Ellipse(cx - radius, cy - radius, radius * 2, radius * 2, new Color(0.84f, 0.82f, 0.74f));
        Color hand = new(0.15f, 0.12f, 0.14f);
        int hx = f.Int(-radius + 2, radius - 1);
        c.Line(cx, cy, cx + hx, cy - (radius - 2), hand);
        c.Line(cx, cy, cx + (radius / 2), cy + 1, hand);
        for (int i = 0; i < 4; i++)
        {
            c.Set(cx + (i == 0 ? radius - 1 : i == 2 ? -radius : 0), cy + (i == 1 ? radius - 1 : i == 3 ? -radius : 0), hand);
        }

        f.EndPart(rngState);
    }

    public static void Flag(FacadeContext f, int x, int baseY, int height, Color a, Color b)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        Color pole = new(0.72f, 0.72f, 0.7f);
        c.Rect(x - 1, baseY - height - 1, 3, height + 1, f.Ink);
        c.Rect(x, baseY - height, 1, height, pole);
        c.Rect(x + 1, baseY - height, 1, height, pole.Shadowed(0.3f));
        c.Rect(x - 1, baseY - height - 3, 3, 3, f.Ink);
        c.Rect(x, baseY - height - 2, 1, 1, new Color(0.9f, 0.8f, 0.4f));
        int fw = 14;
        int fh = 8;
        int top = baseY - height + 2;
        bool tattered = f.Ruin >= 2;
        int hang = tattered ? fh / 2 : 0;
        for (int px = 0; px < fw; px++)
        {
            int wave = (int)MathF.Round(MathF.Sin(px * 0.7f) * 1f);
            int len = tattered ? fh - (px * hang / fw) - (px % 4 == 3 ? 2 : 0) : fh;
            c.Rect(x + 2 + px, top + wave - 1, 1, 1, f.Ink);
            c.Rect(x + 2 + px, top + wave + len, 1, 1, f.Ink);
            for (int py = 0; py < len; py++)
            {
                Color tone = py % 4 < 2 ? a : b;
                if (wave != 0)
                {
                    tone = tone.Shadowed(0.15f);
                }

                c.Set(x + 2 + px, top + wave + py, tone);
            }
        }

        c.Rect(x + 2, top, 5, 4, b.Mixed(a, 0.3f));

        f.EndPart(rngState);
    }

    public static void Lamp(FacadeContext f, int x, int y, Color glow)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        bool dead = f.Ruined(0.22f);
        Color tone = dead ? glow.Darkened(0.55f) : glow;
        c.Rect(x - 4, y - 1, 9, 3, f.Ink);
        c.Rect(x - 3, y, 7, 1, new Color(0.35f, 0.35f, 0.4f));
        c.Ellipse(x - 4, y + 1, 9, 9, f.Ink);
        c.Ellipse(x - 3, y + 2, 7, 7, tone);
        c.Ellipse(x - 2, y + 3, 3, 3, tone.Lightened(0.5f));
        if (!dead)
        {
            for (int i = 0; i < 12; i++)
            {
                int ox = f.Int(-8, 9);
                int oy = f.Int(0, 14);
                c.SetOver(x + ox, y + oy, glow.WithAlpha(0.12f));
            }
        }

        f.EndPart(rngState);
    }

    public static void Tires(FacadeContext f, int x, int count)
    {
        FacadeCanvas c = f.C;
        int g = f.Ground;
        Color rubber = new(0.17f, 0.17f, 0.2f);
        for (int i = 0; i < count; i++)
        {
            int py = g - 5 - (i * 5);
            c.Rect(x - 1, py - 1, 15, 7, f.Ink);
            c.Rect(x, py, 13, 5, rubber);
            c.Rect(x, py, 13, 1, rubber.Lightened(0.25f));
            c.Rect(x + 1, py + 2, 11, 1, rubber.Lightened(0.08f));
            c.Rect(x + 11, py, 2, 5, rubber.Shadowed(0.2f));
            c.Rect(x + 4, py + 2, 5, 1, new Color(0.45f, 0.45f, 0.5f));
        }
    }

    public static void RollUpDoor(FacadeContext f, int x, int bottom, int w, int h, Ramp r)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        int top = bottom - h + 1;
        c.Rect(x - 3, top - 3, w + 6, h + 3, f.Ink);
        c.Rect(x - 2, top - 2, w + 4, h + 2, r.Shade);
        c.Rect(x - 2, top - 2, w + 4, 2, r.Light);
        c.Rect(x, top, w, h, new Color(0.06f, 0.06f, 0.09f));
        int open = f.Ruined(0.25f) ? f.Int(h / 5, h / 2) : 0;
        for (int py = top; py < bottom - open + 1; py++)
        {
            int row = (py - top) % 4;
            Color tone = row switch { 0 => r.High.Mixed(r.Light, 0.4f), 1 => r.Light, 3 => r.Shade.Shadowed(0.1f), _ => r.Base };
            c.Rect(x, py, w, 1, tone);
        }

        if (open > 0)
        {
            c.Rect(x, bottom - open + 1, w, 1, r.Dark);
            c.Rect(x, bottom - open + 2, w, 3, new Color(0.02f, 0.02f, 0.04f));
        }

        for (int i = 0; i < w / 5; i++)
        {
            c.Set(x + 3 + (i * 5), top + 1 + (FacadeCanvas.Hash(i, 2, f.Seed) % Math.Max(1, h - open - 2)), r.Dark);
        }

        c.Rect(x + (w / 2) - 2, bottom - open - 3, 5, 2, f.Ink);
        c.Rect(x + (w / 2) - 1, bottom - open - 3, 3, 1, new Color(0.6f, 0.6f, 0.6f));
        c.Rect(x, top, 1, h, r.Light);
        c.Rect(x + w - 1, top, 1, h, r.Dark);
        f.Use(x - 3, top - 3, w + 6, h + 3);

        f.EndPart(rngState);
    }

    public static void Ivy(FacadeContext f, int x, int top, int length)
    {
        FacadeCanvas c = f.C;
        Color[] greens = [new Color(0.18f, 0.3f, 0.18f), new Color(0.26f, 0.4f, 0.22f), new Color(0.34f, 0.5f, 0.28f), new Color(0.46f, 0.6f, 0.34f)];
        int px = x;
        int dir = f.Pick(-1, 1);
        for (int i = 0; i < length; i++)
        {
            int py = f.Ground - 2 - i;
            if (py < top)
            {
                break;
            }

            if (f.Chance(0.3f))
            {
                dir = f.Pick(-1, 0, 1);
            }

            px += f.Chance(0.5f) ? dir : 0;
            c.SetOver(px, py, greens[0]);
            if (i % 2 == 0 && f.Chance(0.75f))
            {
                int side = f.Pick(-2, 1);
                int tone = f.Int(1, 4);
                c.SetOver(px + side, py, greens[tone]);
                c.SetOver(px + side + 1, py, greens[Math.Max(1, tone - 1)]);
                c.SetOver(px + side, py - 1, greens[Math.Min(3, tone + 1)]);
                c.SetOver(px + side + 1, py + 1, greens[0]);
            }
        }
    }
}
