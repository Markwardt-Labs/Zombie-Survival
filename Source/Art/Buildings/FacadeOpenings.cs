namespace Markwardt.ZombieSurvival;

/// <summary>Windows, doors and steps.</summary>
internal static class FacadeOpenings
{
    private static readonly string[] curtainColors = ["8a4a50", "4a6a7a", "9a8a5a", "6a5a7a", "a07a5a", "5a7a5a"];

    /// <summary>Paints a window with frame, glass, sill and optional shutters, flower box and bars. States follow the ruin level.</summary>
    public static void Window(FacadeContext f, int x, int y, int w, int h, Ramp frame, bool arch = false, bool shutters = false, bool flowers = false, bool bars = false, bool sill = true, Ramp? shutterRamp = null)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        // A wrecked window is shattered. Boards are never painted: a barricade has to be a real one, drawn by the game.
        bool wrecked = f.Ruined(0.1f) && !arch;
        bool broken = wrecked || f.Ruined(0.13f);
        bool lit = !broken && f.Chance(f.LitChance);
        f.Record(x, y, w, h, false, bars, broken: broken);
        if (shutters && shutterRamp is Ramp sr)
        {
            Shutters(f, x, y, w, h, sr);
        }

        c.Shape(x - 1, y - 1, w + 2, h + 2, arch, f.Ink);
        c.Shape(x, y, w, h, arch, (px, py) =>
        {
            int inset = arch ? FacadeCanvas.ArchInset(w, py - y) : 0;
            if (px == x + inset || py == y)
            {
                return frame.Light;
            }

            return px == x + w - 1 - inset || py == y + h - 1 ? frame.Shade : frame.Base;
        });

        int gx = x + 2;
        int gy = y + 2;
        int gw = w - 4;
        int gh = h - 4;
        c.Shape(gx - 1, gy - 1, gw + 2, gh + 2, arch, frame.Dark.Mixed(f.Ink, 0.5f));
        c.Shape(gx, gy, gw, gh, arch, (px, py) => GlassPixel(px - gx, py - gy, gw, gh, lit));
        if (lit && f.Chance(0.5f))
        {
            int fw = Math.Max(3, gw / 4);
            c.Rect(gx + f.Int(1, Math.Max(2, gw - fw - 1)), gy + gh - (gh / 3), fw, gh / 3, FacadeColors.WarmDeep.Shadowed(0.5f));
        }

        if (!broken && gw >= 6 && f.Chance(0.45f))
        {
            Curtains(f, gx, gy, gw, gh, arch, lit);
        }

        if (gw >= 12)
        {
            c.Rect(x + (w / 2), y + 2, 1, h - 4, frame.Base);
            c.Rect(x + (w / 2) - 1, y + 2, 1, h - 4, frame.Light);
        }

        if (gh >= 22)
        {
            c.Rect(gx, y + (h * 2 / 5), gw, 1, frame.Shade);
            c.Rect(gx, y + (h * 2 / 5) - 1, gw, 1, frame.Light);
        }

        if (broken)
        {
            Shatter(f, gx, gy, gw, gh);
        }

        if (bars)
        {
            for (int px = gx + 1; px < gx + gw - 1; px += 4)
            {
                c.Rect(px, gy, 1, gh, new Color(0.18f, 0.18f, 0.22f));
                c.Set(px, gy, new Color(0.45f, 0.46f, 0.5f));
            }
        }

        if (sill)
        {
            c.Rect(x - 2, y + h - 1, w + 4, 1, f.Ink);
            c.Rect(x - 2, y + h, w + 4, 3, f.Ink);
            c.Rect(x - 1, y + h, w + 2, 2, frame.Light);
            c.Rect(x - 1, y + h + 1, w + 2, 1, frame.Base);
            c.Rect(x, y + h + 2, w, 1, frame.Dark.WithAlpha(0.6f));
        }

        if (flowers)
        {
            FlowerBox(f, x, y + h + 2, w);
        }

        f.Use(x - 3, y - 2, w + 6, h + 7);

        f.EndPart(rngState);
    }

    /// <summary>Paints a front door with frame, knob and details; the bottom row is the given y.</summary>
    public static void Door(FacadeContext f, int cx, int bottom, int w, int h, Ramp leaf, Ramp frame, DoorStyle style)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        int x = cx - (w / 2);
        int top = bottom - h + 1;
        bool arch = style == DoorStyle.Arch;
        // Doors are always painted shut; the game draws an open or barricaded door itself.
        bool ajar = false;
        c.Shape(x - 1, top - 1, w + 2, h + 1, arch, f.Ink);
        c.Shape(x, top, w, h, arch, (px, py) =>
        {
            int inset = arch ? FacadeCanvas.ArchInset(w, py - top) : 0;
            if (px == x + inset || py == top)
            {
                return frame.High;
            }

            return px == x + w - 1 - inset ? frame.Shade : frame.Base;
        });
        int lx = x + 2;
        int lw = w - 4;
        int ly = top + 2;
        int lh = h - 2;
        c.Shape(lx - 1, ly - 1, lw + 2, lh + 1, arch, f.Ink);
        if (style == DoorStyle.Double)
        {
            int half = lw / 2;
            LeafPlain(f, lx, ly, half - 1, lh, leaf, true);
            LeafPlain(f, lx + half + 1, ly, lw - half - 1, lh, leaf, true);
            c.Rect(lx + half - 1, ly, 2, lh, f.Ink);
            c.Rect(lx + half - 1, ly + (lh / 2), 1, 5, new Color(0.8f, 0.7f, 0.4f));
            c.Rect(lx + half, ly + (lh / 2), 1, 5, new Color(0.8f, 0.7f, 0.4f));
        }
        else
        {
            int visible = ajar ? lw - 9 : lw;
            if (ajar)
            {
                c.Rect(lx + visible, ly, lw - visible, lh, new Color(0.04f, 0.04f, 0.06f));
                c.Rect(lx + visible, ly, lw - visible, 1, new Color(0.1f, 0.1f, 0.14f));
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(lx + visible + i, ly + lh - 8 + (i * 2), 1, 8 - (i * 2), new Color(0.12f, 0.1f, 0.12f));
                }
            }

            switch (style)
            {
                case DoorStyle.Glass:
                    LeafGlass(f, lx, ly, visible, lh, leaf);
                    break;
                case DoorStyle.Plank:
                    LeafPlanks(f, lx, ly, visible, lh, leaf, arch);
                    break;
                case DoorStyle.Steel:
                    LeafSteel(f, lx, ly, visible, lh, leaf);
                    break;
                default:
                    LeafPlain(f, lx, ly, visible, lh, leaf, false, arch);
                    break;
            }

            if (ajar)
            {
                c.Rect(lx + visible - 1, ly, 1, lh, leaf.Dark);
            }

            int knobX = lx + visible - 5;
            int knobY = ly + (lh / 2) + 1;
            if (style != DoorStyle.Plank)
            {
                c.Rect(knobX, knobY - 1, 3, 5, leaf.Dark);
            }

            c.Rect(knobX, knobY, 2, 2, new Color(0.9f, 0.78f, 0.4f));
            c.Set(knobX, knobY, new Color(1f, 0.95f, 0.7f));
            c.Set(knobX + 1, knobY + 1, new Color(0.55f, 0.42f, 0.2f));
            c.Rect(lx, ly + 8, 1, 3, new Color(0.15f, 0.13f, 0.15f));
            c.Rect(lx, ly + lh - 10, 1, 3, new Color(0.15f, 0.13f, 0.15f));
        }

        c.Rect(x - 1, bottom, w + 2, 1, f.Ink);
        c.Rect(x, bottom - 1, w, 1, frame.Dark);
        f.Use(x - 3, top - 3, w + 6, h + 3);
        f.DoorX = cx;
        f.DoorW = w;
        f.DoorOpening = new Rect2I(lx, ly, lw, lh);
        f.FrontDoor = style;

        f.EndPart(rngState);
    }

    /// <summary>Paints a few stone steps below a door and returns the y of the door bottom row.</summary>
    public static int Stoop(FacadeContext f, int cx, int doorWidth, int steps, Ramp stone)
    {
        ulong rngState = f.Rng.State;
        FacadeCanvas c = f.C;
        for (int i = 0; i < steps; i++)
        {
            int level = steps - i;
            int width = doorWidth + 6 + (i * 6);
            int y = f.Ground - (level * 3) + 1;
            int x = cx - (width / 2);
            c.Rect(x - 1, y - 1, width + 2, 5, f.Ink);
            c.Rect(x, y, width, 4, stone.Shade);
            c.Rect(x, y, width, 1, stone.High);
            c.Rect(x, y + 1, width, 1, stone.Light);
            c.Rect(x, y + 2, width, 1, stone.Base);
            c.Rect(x + (width / 3), y + 1, 1, 3, stone.Dark);
            c.Rect(x + (width * 2 / 3), y + 2, 1, 2, stone.Dark);
            if (f.Ruined(0.2f))
            {
                c.Rect(x + f.Int(2, Math.Max(3, width - 6)), y + 1, 3, 1, stone.Dark);
            }
        }

        f.EndPart(rngState);
        return f.Ground - (steps * 3);
    }

    /// <summary>Paints a wooden board nailed across a rectangle in a few planks, optionally with one diagonal.</summary>
    public static void Boards(FacadeContext f, int x, int y, int w, int h, bool wide = false)
    {
        FacadeCanvas c = f.C;
        Ramp wood = Ramp.Of(FacadeColors.Wood(f).Mixed(new Color(0.6f, 0.6f, 0.62f), 0.2f));
        int count = Math.Max(2, h / 9);
        int step = h / count;
        for (int i = 0; i < count; i++)
        {
            int py = y + (i * step) + f.Int(-1, 2) + 1;
            int extend = f.Int(0, 3);
            int px = x - extend;
            int pw = w + extend + f.Int(0, 3);
            int tilt = f.Int(-1, 2);
            for (int col = 0; col < pw; col++)
            {
                int offset = tilt == 0 ? 0 : (col * tilt / Math.Max(1, pw));
                c.Rect(px + col, py + offset - 1, 1, 1, f.Ink);
                c.Rect(px + col, py + offset + 3, 1, 1, f.Ink);
                c.Set(px + col, py + offset, wood.Light);
                c.Set(px + col, py + offset + 1, f.Ink.Mixed(wood.Base, 0.65f));
                c.Set(px + col, py + offset + 2, wood.Shade);
                if (FacadeCanvas.Hash(col / 5, i, f.Seed) % 4 == 0)
                {
                    c.Set(px + col, py + offset + 1, wood.Base);
                }
            }

            c.Set(px + 2, py + 1, wood.Dark);
            c.Set(px + pw - 3, py + 1, wood.Dark);
            if (pw > 16)
            {
                c.Set(px + (pw / 2), py + 1, wood.Dark);
            }
        }

        if (wide && f.Chance(0.5f))
        {
            for (int i = 0; i < 4; i++)
            {
                c.Line(x + 1, y + 2 + i, x + w - 2, y + h - 4 + i, i == 0 ? wood.Light : i == 3 ? wood.Shade : wood.Base);
            }
        }
    }

    public static void FlowerBox(FacadeContext f, int x, int y, int w)
    {
        FacadeCanvas c = f.C;
        bool dead = f.Ruin >= 2;
        Color box = FacadeColors.Wood(f);
        c.Rect(x - 1, y - 1, w + 2, 5, f.Ink);
        c.Rect(x, y, w, 3, box);
        c.Rect(x, y, w, 1, box.Highlighted(0.2f));
        c.Rect(x, y + 2, w, 1, box.Shadowed(0.3f));
        Color[] blooms = dead ? [new Color(0.4f, 0.3f, 0.2f), new Color(0.5f, 0.4f, 0.25f)] : [new Color(0.85f, 0.3f, 0.3f), new Color(0.9f, 0.8f, 0.4f), new Color(0.85f, 0.55f, 0.7f), new Color(0.6f, 0.55f, 0.85f)];
        Color leaf = dead ? new Color(0.35f, 0.33f, 0.2f) : new Color(0.3f, 0.5f, 0.28f);
        for (int px = x; px < x + w; px++)
        {
            int n = FacadeCanvas.Hash(px, y, f.Seed) % 5;
            if (n < 3)
            {
                c.Set(px, y - 1, leaf);
                if (n == 0)
                {
                    c.Set(px, y - 2, leaf.Lightened(0.15f));
                }
            }

            if (n == 1 && px % 2 == 0)
            {
                c.Set(px, y - 2, blooms[FacadeCanvas.Hash(px, 7, f.Seed) % blooms.Length]);
            }
        }
    }

    private static void Shutters(FacadeContext f, int x, int y, int w, int h, Ramp sr)
    {
        FacadeCanvas c = f.C;
        int sw = Math.Clamp((w / 2) - 1, 4, 7);
        bool leftMissing = f.Ruined(0.2f);
        bool rightMissing = f.Ruined(0.2f);
        for (int side = 0; side < 2; side++)
        {
            if ((side == 0 && leftMissing) || (side == 1 && rightMissing))
            {
                continue;
            }

            int sx = side == 0 ? x - sw - 1 : x + w + 1;
            int tilt = f.Ruined(0.15f) ? 2 : 0;
            c.Rect(sx - 1, y - 1, sw + 2, h + 2 + tilt, f.Ink);
            c.Rect(sx, y, sw, h + tilt, sr.Base);
            for (int py = y + 1; py < y + h + tilt - 1; py += 2)
            {
                c.Rect(sx + 1, py, sw - 2, 1, sr.Shade);
                c.Rect(sx + 1, py + 1, sw - 2, 1, sr.Light);
            }

            c.Rect(sx, y, 1, h + tilt, sr.Light);
            c.Rect(sx + sw - 1, y, 1, h + tilt, sr.Shade);
        }
    }

    private static Color GlassPixel(int lx, int ly, int gw, int gh, bool lit)
    {
        if (lit)
        {
            if (ly >= gh * 3 / 4)
            {
                return ly == gh * 3 / 4 && (lx & 1) == 0 ? FacadeColors.Warm : FacadeColors.WarmDeep;
            }

            int ceiling = ly < 2 ? 1 : 0;
            return ceiling == 1 ? FacadeColors.Warm.Darkened(0.12f) : (lx + ly) % 9 == 0 ? FacadeColors.Warm.Lightened(0.2f) : FacadeColors.Warm;
        }

        int d = lx + ly;
        if (ly >= gh * 4 / 5)
        {
            return FacadeColors.GlassDeep;
        }

        if (d < (gw / 2) + 1)
        {
            return FacadeColors.GlassDark.Mixed(FacadeColors.Sky, 0.5f - (d * 0.015f));
        }

        if (d == (gw / 2) + 1)
        {
            return ((lx + ly) & 1) == 0 ? FacadeColors.GlassDark.Mixed(FacadeColors.Sky, 0.3f) : FacadeColors.GlassDark;
        }

        if (d is >= 5 and <= 6 && d > gw / 2 + 2)
        {
            return FacadeColors.GlassDark.Mixed(FacadeColors.SkyLight, 0.25f);
        }

        if (d is >= 9 and <= 9 && d > gw / 2 + 2)
        {
            return FacadeColors.GlassDark.Mixed(FacadeColors.SkyLight, 0.18f);
        }

        return FacadeColors.GlassDark;
    }

    private static void Curtains(FacadeContext f, int gx, int gy, int gw, int gh, bool arch, bool lit)
    {
        FacadeCanvas c = f.C;
        Color color = Color.FromHtml(f.Pick(curtainColors)).Mixed(new Color(0.5f, 0.5f, 0.55f), 0.1f);
        if (lit)
        {
            color = color.Mixed(FacadeColors.Warm, 0.35f);
        }

        int cw = Math.Max(2, gw / 3);
        int height = (int)(gh * f.Float(0.55f, 0.85f));
        int top = gy + (arch ? gw / 3 : 0);
        for (int side = 0; side < 2; side++)
        {
            int cx = side == 0 ? gx : gx + gw - cw;
            for (int px = 0; px < cw; px++)
            {
                Color tone = (px % 3) switch { 0 => color.Lightened(0.12f), 1 => color, _ => color.Shadowed(0.2f) };
                c.Rect(cx + px, top, 1, height + 1 - (px % 2), tone);
            }
        }

        c.Rect(gx, top, gw, 1, color.Lightened(0.2f));
    }

    private static void Shatter(FacadeContext f, int gx, int gy, int gw, int gh)
    {
        FacadeCanvas c = f.C;
        Color deep = FacadeColors.GlassDeep.Darkened(0.4f);
        int corner = f.Int(0, 4);
        int ax = (corner & 1) == 0 ? gx : gx + gw - 1;
        int ay = (corner & 2) == 0 ? gy : gy + gh - 1;
        int sx = (corner & 1) == 0 ? 1 : -1;
        int sy = (corner & 2) == 0 ? 1 : -1;
        Vector2I[] hole =
        [
            new(ax, ay),
            new(ax + (sx * (gw * 2 / 3)), ay),
            new(ax + (sx * (gw / 2)), ay + (sy * (gh / 4))),
            new(ax + (sx * (gw / 3)), ay + (sy * (gh / 2))),
            new(ax + (sx * 2), ay + (sy * (gh * 2 / 3))),
        ];
        c.Polygon(hole, deep);
        for (int i = 0; i < hole.Length; i++)
        {
            Vector2I p = hole[i];
            Vector2I q = hole[(i + 1) % hole.Length];
            if (i is 1 or 2 or 3)
            {
                c.Line(p.X, p.Y, q.X, q.Y, FacadeColors.SkyLight);
            }
        }

        int cx = gx + (gw / 2);
        int cy = gy + (gh / 2);
        c.Line(cx, cy, gx + f.Int(0, gw), gy + f.Int(0, gh), FacadeColors.SkyLight.Darkened(0.2f));
        c.Line(cx, cy, gx + f.Int(0, gw), gy + gh - 1, FacadeColors.SkyLight.Darkened(0.3f));
    }

    private static void LeafPlain(FacadeContext f, int x, int y, int w, int h, Ramp r, bool glassTop, bool arch = false)
    {
        FacadeCanvas c = f.C;
        c.Shape(x, y, w, h, arch, (px, py) => (px - x) % 4 == 0 ? r.Light.Mixed(r.Base, 0.5f) : (px - x) % 4 == 3 ? r.Shade.Mixed(r.Base, 0.4f) : r.Base);
        if (glassTop)
        {
            bool lit = f.Chance(f.LitChance * 0.6f);
            int gh = h / 2 - 2;
            c.Rect(x + 2, y + 2, w - 4, gh, f.Ink);
            c.Shape(x + 3, y + 3, w - 6, gh - 2, false, (px, py) => GlassPixel(px - x - 3, py - y - 3, w - 6, gh - 2, lit));
            c.Rect(x + (w / 2), y + 3, 1, gh - 2, r.Base);
        }
        else
        {
            int panelH = (h - 10) / 2;
            for (int row = 0; row < 2; row++)
            {
                int py = y + 4 + (row * (panelH + 3));
                int ph = row == 0 ? panelH - 3 : panelH + 1;
                int pw = (w - 10) / 2;
                for (int col = 0; col < 2; col++)
                {
                    int px = x + 3 + (col * (pw + 4));
                    if (arch && row == 0)
                    {
                        px = x + 3 + (col * (pw + 4));
                        py = y + 7;
                    }

                    c.Rect(px, py, pw, ph, r.Shade);
                    c.Rect(px + 1, py + 1, pw - 1, ph - 1, r.Base.Shadowed(0.1f));
                    c.Rect(px, py + ph, pw + 1, 1, r.Light);
                    c.Rect(px + pw, py, 1, ph + 1, r.Light);
                }
            }
        }

        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x + w - 1, y, 1, h, r.Shade);
    }

    private static void LeafGlass(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        c.Rect(x, y, w, h, r.Base);
        bool lit = f.Chance(f.LitChance * 0.7f);
        c.Rect(x + 2, y + 2, w - 4, (h * 3 / 5), r.Dark);
        c.Shape(x + 3, y + 3, w - 6, (h * 3 / 5) - 2, false, (px, py) => GlassPixel(px - x - 3, py - y - 3, w - 6, (h * 3 / 5) - 2, lit));
        c.Rect(x + (w / 2), y + 3, 1, (h * 3 / 5) - 2, r.Base);
        c.Rect(x + 3, y + 2 + (h * 3 / 10), w - 6, 1, r.Base);
        int py = y + (h * 3 / 5) + 4;
        c.Rect(x + 3, py, w - 6, h - (h * 3 / 5) - 7, r.Shade);
        c.Rect(x + 4, py + 1, w - 7, h - (h * 3 / 5) - 8, r.Base.Shadowed(0.08f));
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x + w - 1, y, 1, h, r.Shade);
        if (f.Ruin >= 2 && f.Chance(0.5f))
        {
            Shatter(f, x + 3, y + 3, w - 6, (h * 3 / 5) - 2);
        }
    }

    private static void LeafPlanks(FacadeContext f, int x, int y, int w, int h, Ramp r, bool arch)
    {
        FacadeCanvas c = f.C;
        c.Shape(x, y, w, h, arch, (px, py) => (px - x) % 5 == 0 ? r.Light : (px - x) % 5 == 4 ? r.Shade : r.Base);
        Color iron = new(0.2f, 0.19f, 0.22f);
        c.Rect(x, y + 6, w, 2, iron);
        c.Rect(x, y + h - 12, w, 2, iron);
        for (int px = x + 2; px < x + w - 2; px += 5)
        {
            c.Set(px, y + 6, new Color(0.45f, 0.43f, 0.45f));
            c.Set(px, y + h - 12, new Color(0.45f, 0.43f, 0.45f));
        }

        c.Rect(x + w - 8, y + (h / 2) - 2, 4, 4, iron);
        c.Rect(x + w - 7, y + (h / 2) - 1, 2, 2, new Color(0.55f, 0.5f, 0.45f));
    }

    private static void LeafSteel(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        c.Rect(x, y, w, h, r.Base);
        c.Rect(x, y, w, 1, r.Light);
        for (int py = y + 6; py < y + h; py += 12)
        {
            c.Rect(x + 1, py, w - 2, 1, r.Shade);
        }

        c.Rect(x + (w / 2) - 3, y + 4, 7, 9, f.Ink);
        c.Rect(x + (w / 2) - 2, y + 5, 5, 7, FacadeColors.GlassDark.Mixed(FacadeColors.Sky, 0.3f));
        c.Rect(x + (w / 2) - 2, y + 8, 5, 1, r.Shade);
        c.Rect(x, y + h - 6, w, 5, r.Shade);
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x + w - 1, y, 1, h, r.Dark);
    }
}
