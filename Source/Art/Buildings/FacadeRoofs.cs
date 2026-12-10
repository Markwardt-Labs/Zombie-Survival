namespace Markwardt.ZombieSurvival;

/// <summary>Roofs, parapets, chimneys and roof clutter.</summary>
internal static class FacadeRoofs
{
    /// <summary>A sloped shingled roof seen from the front as a trapezoid, like a hip roof. The bottom edge overhangs the wall.</summary>
    public static void Hip(FacadeContext f, int x0, int x1, int top, int bottom, int inset, Ramp r, bool tiles = true, bool thatch = false)
    {
        FacadeCanvas c = f.C;
        Func<int, int, Color> shader = (px, py) => thatch ? Thatch(f, px, py, top, r) : Shingle(f, px, py, top, r, tiles, x0, x1);
        for (int py = top; py < bottom; py++)
        {
            int t = (py - top) * 100 / Math.Max(1, bottom - top - 1);
            int ins = inset * (100 - t) / 100;
            for (int px = x0 + ins; px < x1 - ins; px++)
            {
                c.Set(px, py, shader(px, py));
            }
        }

        c.Polygon([new(x0 + inset, top - 1), new(x1 - inset, top - 1), new(x1 - inset, top), new(x0 + inset, top)], f.Ink);
        EdgeShade(f, x0, x1, top, bottom, inset, r);
        Damage(f, x0 + inset + 4, top + 2, x1 - x0 - (2 * inset) - 8, bottom - top - 4, r);
    }

    /// <summary>A front facing gable: a triangular wall with sloped roof edges. The wall inside is filled by the callback.</summary>
    public static void Gable(FacadeContext f, int x0, int x1, int baseY, int peak, Ramp roof, Action<int, int, int, int> fillWall, int overhang = 3, int edge = 4)
    {
        FacadeCanvas c = f.C;
        int cx = (x0 + x1) / 2;
        int half = (x1 - x0) / 2;
        int rise = baseY - peak;
        int wallL = x0 + overhang;
        int wallR = x1 - overhang;
        fillWall(wallL, peak, wallR - wallL, rise);
        for (int py = peak; py < baseY; py++)
        {
            int span = (py - peak) * half / Math.Max(1, rise);
            for (int px = wallL - 2; px < cx - span; px++)
            {
                c.Clear(px, py);
            }

            for (int px = cx + span + 1; px <= wallR + 2; px++)
            {
                c.Clear(px, py);
            }
        }

        for (int py = peak; py < baseY; py++)
        {
            int span = (py - peak) * half / Math.Max(1, rise);
            int left = cx - span;
            int right = cx + span;
            for (int px = left; px <= right; px++)
            {
                bool border = (px - left < edge + 1) || (right - px < edge + 1);
                if (!border)
                {
                    continue;
                }

                int along = px - left;
                Color tone = Shingle(f, px, py, peak, roof, true, x0, x1);
                if (along == 0 || right - px == 0)
                {
                    tone = roof.Dark;
                }

                c.Set(px, py, tone);
            }

            c.Set(left - 1, py, f.Ink);
            c.Set(right + 1, py, f.Ink);
        }

        for (int py = peak; py < baseY; py++)
        {
            int span = (py - peak) * half / Math.Max(1, rise);
            int inner = Math.Max(0, span - edge - 1);
            c.Set(cx - inner, py, f.Ink.Mixed(roof.Dark, 0.5f));
            c.Set(cx + inner, py, f.Ink.Mixed(roof.Dark, 0.5f));
        }

        c.Rect(cx - 1, peak - 1, 3, 1, f.Ink);
        c.Rect(cx - 1, peak, 3, 2, roof.Light);
        c.Rect(x0 - 1, baseY, x1 - x0 + 2, 1, f.Ink);
        c.Rect(x0, baseY - 1, x1 - x0, 1, roof.Dark);
        Damage(f, cx - 6, peak + 4, 12, 4, roof);
    }

    /// <summary>A flat roof with a parapet: cap, shaded face and optional decorative top shape.</summary>
    public static void Parapet(FacadeContext f, int x0, int x1, int y, ParapetStyle style, Ramp r, int height = 5)
    {
        FacadeCanvas c = f.C;
        int w = x1 - x0;
        int mid = x0 + (w / 2);
        switch (style)
        {
            case ParapetStyle.Stepped:
                {
                    int cw = Math.Max(24, w / 3);
                    FacadeWalls.Band(c, mid - (cw / 2), y - 7, cw, 7, r);
                    FacadeWalls.Band(c, mid - (cw / 2) - 3, y - 10 + 7 - 0, cw + 6, 3, r);
                    c.Rect(mid - (cw / 2), y - 5, cw, 1, r.Shade);
                    break;
                }

            case ParapetStyle.Curved:
                {
                    int cw = Math.Max(30, w / 2);
                    for (int i = 0; i < 9; i++)
                    {
                        int inset = (int)MathF.Round(cw / 2f * (1f - MathF.Sqrt(1f - (((8 - i) * (8 - i)) / 81f))));
                        c.Rect(mid - (cw / 2) + inset, y - 9 + i, cw - (2 * inset), 1, i == 0 ? r.High : r.Base);
                        c.Set(mid - (cw / 2) + inset, y - 9 + i, r.Light);
                        c.Set(mid + (cw / 2) - inset - 1, y - 9 + i, r.Shade);
                    }

                    break;
                }

            case ParapetStyle.Pediment:
                {
                    int cw = Math.Max(30, w / 3);
                    for (int i = 0; i < 9; i++)
                    {
                        int span = (i + 1) * cw / 18;
                        c.Rect(mid - span, y - 9 + i, span * 2, 1, i == 8 ? r.Shade : r.Base);
                        c.Set(mid - span, y - 9 + i, r.High);
                        c.Set(mid + span - 1, y - 9 + i, r.Shade);
                    }

                    break;
                }

            case ParapetStyle.Battlement:
                for (int px = x0 + 2; px < x1 - 4; px += 10)
                {
                    FacadeWalls.Band(c, px, y - 4, 6, 4, r);
                }

                break;
            default:
                break;
        }

        FacadeWalls.Band(c, x0 - 1, y, w + 2, 3, r);
        c.Rect(x0, y + 3, w, height - 3, r.Base);
        c.Rect(x0, y + 3, w, 1, r.Shade);
        c.Rect(x0 + 1, y + height - 1, w - 2, 1, r.Shade);
    }

    /// <summary>A rack of tilted solar panels standing on the given roof row, one panel every pitch columns: pale frames, leaning faces and legs down to a rail, so they read as panels and not as blue boxes.</summary>
    public static void SolarRack(FacadeCanvas c, int x, int baseY, int count, int pitch)
    {
        Color frame = new(0.72f, 0.76f, 0.82f);
        Color cell = new(0.14f, 0.22f, 0.4f);
        Color grid = new(0.34f, 0.46f, 0.66f);
        Color metal = new(0.46f, 0.48f, 0.52f);
        int w = pitch - 3;
        for (int i = 0; i < count; i++)
        {
            int px = x + (i * pitch);
            for (int row = 0; row < 5; row++)
            {
                // The face leans back: each pair of rows higher sits a column further right.
                int lean = (5 - row) / 2;
                int y = baseY - 7 + row;
                c.Rect(px + lean, y, w, 1, row == 0 ? frame : cell);
                if (row is 1 or 2 or 3)
                {
                    c.Set(px + lean + (w / 2), y, grid);
                    c.Set(px + lean, y, frame);
                }
            }

            c.Rect(px + 1, baseY - 2, 1, 1, metal);
            c.Rect(px + w - 1, baseY - 2, 1, 1, metal);
        }

        c.Rect(x, baseY - 1, ((count - 1) * pitch) + w + 1, 1, metal);
    }

    /// <summary>A brick or stone chimney stack with a cap, drawn standing on top of the given y.</summary>
    public static void Chimney(FacadeContext f, int x, int baseY, int height, Ramp r, bool brick = true)
    {
        FacadeCanvas c = f.C;
        int w = 10;
        int top = baseY - height;
        if (!Settle(f, "Chimney", ref x, -1, w, ref baseY, height + 3, true, top))
        {
            return;
        }

        height = baseY - top;
        c.Rect(x - 1, top - 1, w + 2, height + 1, f.Ink);
        c.Rect(x, top, w, height, r.Base);
        if (brick)
        {
            for (int py = top; py < baseY; py += 3)
            {
                c.Rect(x, py + 2, w, 1, r.Shade);
                int off = ((py - top) / 3 % 2) * 3;
                for (int px = x + off + 2; px < x + w; px += 6)
                {
                    c.Rect(px, py, 1, 2, r.Shade);
                }
            }
        }

        c.Rect(x, top, 1, height, r.Light);
        c.Rect(x + w - 2, top, 2, height, r.Shade);
        c.Rect(x - 2, top - 3, w + 4, 3, f.Ink);
        FacadeWalls.Band(c, x - 1, top - 2, w + 2, 3, r);
        c.Rect(x + 1, top - 3, w - 2, 1, r.Dark);
    }

    public static void Antenna(FacadeContext f, int x, int baseY, int height)
    {
        FacadeCanvas c = f.C;
        if (!Settle(f, "Antenna", ref x, 0, 0, ref baseY, height + 1))
        {
            return;
        }

        Color metal = new(0.58f, 0.6f, 0.64f);
        int lean = f.Ruined(0.25f) ? 1 : 0;
        c.Line(x, baseY, x + (lean * (height / 4)), baseY - height, metal);
        for (int i = 0; i < 3; i++)
        {
            int py = baseY - height + 2 + (i * 4);
            int px = x + (lean * (height - (i * 4) - 2) / 4);
            c.Rect(px - 4 + i, py, 9 - (2 * i), 1, metal);
        }

        c.Set(x + (lean * (height / 4)), baseY - height - 1, f.Ink);
    }

    public static void Dish(FacadeContext f, int x, int baseY)
    {
        FacadeCanvas c = f.C;
        if (!Settle(f, "Dish", ref x, -1, 1, ref baseY, 9))
        {
            return;
        }

        Color dish = new(0.74f, 0.74f, 0.72f);
        c.Rect(x - 1, baseY - 1, 3, 2, new Color(0.3f, 0.3f, 0.34f));
        c.Ellipse(x - 4, baseY - 8, 9, 8, f.Ink);
        c.Ellipse(x - 3, baseY - 7, 7, 6, dish);
        c.Ellipse(x - 2, baseY - 6, 4, 4, dish.Shadowed(0.2f));
        c.Set(x + 3, baseY - 9, new Color(0.3f, 0.3f, 0.34f));
        c.Line(x, baseY - 4, x + 3, baseY - 9, new Color(0.3f, 0.3f, 0.34f));
    }

    public static void Vent(FacadeContext f, int x, int baseY)
    {
        FacadeCanvas c = f.C;
        if (!Settle(f, "Vent", ref x, -1, 5, ref baseY, 9))
        {
            return;
        }

        Color metal = new(0.55f, 0.57f, 0.6f);
        c.Rect(x - 1, baseY - 7, 7, 7, f.Ink);
        c.Rect(x, baseY - 6, 5, 6, metal);
        c.Rect(x, baseY - 6, 5, 1, metal.Lightened(0.3f));
        c.Rect(x + 3, baseY - 5, 2, 5, metal.Shadowed(0.2f));
        c.Rect(x - 1, baseY - 9, 7, 3, f.Ink);
        c.Rect(x, baseY - 8, 5, 2, metal.Lightened(0.1f));
    }

    public static void AcUnit(FacadeContext f, int x, int baseY, int w = 14)
    {
        FacadeCanvas c = f.C;
        if (!Settle(f, "AcUnit", ref x, -1, w, ref baseY, 9))
        {
            return;
        }

        int left = x;
        int bottom = baseY;
        f.Veil(0f, () =>
        {
            Color metal = new(0.62f, 0.64f, 0.66f);
            c.Rect(left - 1, bottom - 9, w + 2, 10, f.Ink);
            c.Rect(left, bottom - 8, w, 8, metal);
            c.Rect(left, bottom - 8, w, 1, metal.Lightened(0.3f));
            c.Rect(left + w - 2, bottom - 8, 2, 8, metal.Shadowed(0.2f));
            c.Ellipse(left + 2, bottom - 7, 7, 6, metal.Shadowed(0.35f));
            c.Ellipse(left + 3, bottom - 6, 5, 4, metal.Shadowed(0.5f));
            c.Set(left + 5, bottom - 4, metal.Lightened(0.2f));
            c.Rect(left + 1, bottom, w - 2, 1, f.Ink);
        });
    }

    public static void WaterTank(FacadeContext f, int x, int baseY)
    {
        FacadeCanvas c = f.C;
        if (!Settle(f, "WaterTank", ref x, 1, 16, ref baseY, 29))
        {
            return;
        }

        Ramp wood = Ramp.Of(FacadeColors.Wood(f));
        c.Rect(x + 1, baseY - 6, 4, 6, f.Ink);
        c.Rect(x + 13, baseY - 6, 4, 6, f.Ink);
        c.Rect(x + 2, baseY - 6, 2, 6, wood.Shade);
        c.Rect(x + 14, baseY - 6, 2, 6, wood.Shade);
        c.Rect(x - 1, baseY - 22, 20, 17, f.Ink);
        c.Rect(x, baseY - 21, 18, 16, wood.Base);
        for (int px = 0; px < 18; px += 3)
        {
            c.Rect(x + px, baseY - 21, 1, 16, px % 6 == 0 ? wood.Light : wood.Shade);
        }

        c.Rect(x, baseY - 17, 18, 1, new Color(0.2f, 0.2f, 0.24f));
        c.Rect(x, baseY - 9, 18, 1, new Color(0.2f, 0.2f, 0.24f));
        c.Polygon([new(x - 2, baseY - 22), new(x + 9, baseY - 29), new(x + 20, baseY - 22)], f.Ink);
        c.Polygon([new(x - 1, baseY - 22), new(x + 9, baseY - 28), new(x + 19, baseY - 22)], wood.Dark.Mixed(wood.Shade, 0.5f));
    }

    /// <summary>
    /// Finds where a roof item whose feet cover the columns from x plus first to x plus last stands on the roof painted so far, and moves it there: along the roof to the nearest level stretch (the highest and lowest column of its feet at most a pixel apart) and onto its surface, so the item sits on the roof line under its full width.
    /// An item with an anchored top (a chimney, which grows or shrinks to meet the roof) keeps that top row and only its base moves. It returns false when the roof under it is not level anywhere near (unless <paramref name="slope"/> lets it stand on the low side of a slope, as a chimney on a hip roof does), so the item is left out instead of floating. Anything with no roof within sixteen rows of where it was asked to stand is mounted on a wall or a mast and stays as asked.
    /// </summary>
    internal static bool Settle(FacadeContext f, string name, ref int x, int first, int last, ref int baseY, int height, bool slope = false, int anchoredTop = int.MinValue)
    {
        int lowest = int.MaxValue;
        int highest = int.MinValue;
        bool whole = true;
        for (int col = x + first; col <= x + last; col++)
        {
            int top = f.LiveTop(col);
            if (top == RoofLine.None)
            {
                whole = false;
                break;
            }

            lowest = Math.Min(lowest, top);
            highest = Math.Max(highest, top);
        }

        if (!whole || Math.Abs(lowest - baseY) > 16 && Math.Abs(highest - baseY) > 16)
        {
            return true;
        }

        for (int d = 0; d <= 12; d++)
        {
            foreach (int at in d == 0 ? new[] { x } : new[] { x - d, x + d })
            {
                if (at + first < 1 || at + last > f.W - 2)
                {
                    continue;
                }

                int low = int.MaxValue;
                int high = int.MinValue;
                bool solid = true;
                for (int col = at + first; col <= at + last && solid; col++)
                {
                    int top = f.LiveTop(col);
                    solid = top != RoofLine.None;
                    low = Math.Min(low, top);
                    high = Math.Max(high, top);
                }

                if (solid && high - low <= 1 && Math.Abs(low - baseY) <= 16)
                {
                    int topRow = anchoredTop == int.MinValue ? low - height : anchoredTop - 3;
                    if (topRow < 0 || low - topRow < 4)
                    {
                        return false;
                    }

                    x = at;
                    baseY = low;
                    f.AddRoofItem(name, at + first, last - first + 1, baseY, topRow);
                    return true;
                }
            }
        }

        if (slope && highest - lowest <= 14)
        {
            int topRow = anchoredTop == int.MinValue ? highest - height : anchoredTop - 3;
            if (topRow < 0 || highest - topRow < 4)
            {
                return false;
            }

            baseY = highest;
            f.AddRoofItem(name + "OnSlope", x + first, last - first + 1, baseY, topRow);
            return true;
        }

        return false;
    }

    private static Color Thatch(FacadeContext f, int px, int py, int top, Ramp r)
    {
        int row = (py - top) / 4;
        int sub = (py - top) % 4;
        int stroke = FacadeCanvas.Hash(px, row, f.Seed) % 7;
        Color tone = stroke switch { 0 => r.Light, 1 => r.High.Mixed(r.Light, 0.5f), 2 => r.Shade, 3 => r.Shade.Mixed(r.Dark, 0.4f), _ => r.Base };
        if (sub == 3)
        {
            tone = stroke < 3 ? r.Shade : r.Dark.Mixed(r.Shade, 0.5f);
        }
        else if (sub == 0 && stroke > 3)
        {
            tone = r.Light;
        }

        return tone;
    }

    private static Color Shingle(FacadeContext f, int px, int py, int top, Ramp r, bool tiles, int x0, int x1)
    {
        int row = (py - top) / 3;
        int sub = (py - top) % 3;
        int offset = (row % 2) * 3;
        int col = (px + offset) % 6;
        int tone = FacadeCanvas.Hash((px + offset) / 6, row, f.Seed) % 6;
        Color baseColor = tone switch { 0 => r.Light, 1 => r.Shade, _ => r.Base };
        if (!tiles)
        {
            return sub == 2 ? baseColor.Shadowed(0.18f) : sub == 0 ? baseColor.Highlighted(0.1f) : baseColor;
        }

        if (sub == 2)
        {
            return col == 0 ? r.Dark : r.Shade.Shadowed(0.1f);
        }

        if (col == 0)
        {
            return r.Shade;
        }

        return sub == 0 ? baseColor.Highlighted(0.12f) : baseColor;
    }

    private static void EdgeShade(FacadeContext f, int x0, int x1, int top, int bottom, int inset, Ramp r)
    {
        FacadeCanvas c = f.C;
        for (int py = top; py < bottom; py++)
        {
            int t = (py - top) * 100 / Math.Max(1, bottom - top - 1);
            int ins = inset * (100 - t) / 100;
            c.Set(x0 + ins - 1, py, f.Ink);
            c.Set(x1 - ins, py, f.Ink);
            c.Set(x0 + ins, py, r.High.Mixed(r.Light, 0.4f));
            c.Set(x1 - ins - 1, py, r.Dark);
        }

        c.Rect(x0 - 1, bottom - 1, x1 - x0 + 2, 1, f.Ink);
        c.Rect(x0, bottom - 2, x1 - x0, 1, r.Dark);
        c.Rect(x0 + 1, bottom - 3, x1 - x0 - 2, 1, r.Shade.Shadowed(0.1f));
    }

    private static void Damage(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        if (f.Ruin < 2 || w < 8 || h < 3)
        {
            return;
        }

        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        int patches = f.Ruin - 1;
        for (int i = 0; i < patches; i++)
        {
            int pw = f.Int(5, Math.Min(w, 11));
            int ph = f.Int(2, Math.Min(h, 4));
            int px = x + f.Int(0, w - pw);
            int py = y + f.Int(0, h - ph + 1);
            for (int row = 0; row < ph; row++)
            {
                int inset = row == 0 || row == ph - 1 ? 1 + f.Int(0, 2) : f.Int(0, 2);
                c.Rect(px + inset, py + row, pw - (2 * inset), 1, new Color(0.14f, 0.1f, 0.12f));
            }

            c.Rect(px + 1, py + ph - 1, pw - 2, 1, r.Dark);
            c.Rect(px + (pw / 3), py, 1, ph, new Color(0.35f, 0.26f, 0.2f));
            c.Rect(px + (pw * 2 / 3), py, 1, ph, new Color(0.35f, 0.26f, 0.2f));
        }

        f.EndPart(rngState);
    }
}
