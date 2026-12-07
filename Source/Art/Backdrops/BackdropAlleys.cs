namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 72 x 170 alley opening that leads north, away from the street: a covered passage in one point perspective.</summary>
internal static partial class BackdropAlleys
{
    private static readonly int Width = 72;
    private static readonly int Height = 170;
    private static readonly float VanishX = 36f;
    private static readonly float VanishY = 112f;
    private static readonly float NearHalf = 30f;
    private static readonly int NearTop = 30;
    private static readonly int NearBottom = 169;
    private static readonly float FarZ = 2.73f;

    private static AlleyStyle style;

    /// <summary>Paints the alley with the given style key; painting is single threaded, so the style is kept in a field while it runs.</summary>
    public static PixelCanvas North(int styleKey)
    {
        style = AlleyStyle.FromKey(styleKey);
        RandomNumberGenerator r = BackdropPalette.Random(styleKey, 23);
        // Alleys always borrow daylight from the street: no lamp light exists to warm them.
        r.Randf();
        bool warm = false;
        Color glow = style.Glow;
        Color glowDeep = style.GlowDeep;
        PixelCanvas c = new(Width, Height);
        Passage(c, glow, glowDeep);
        FarEnd(c, r, glow, glowDeep, warm);
        FloorLight(c, glow, warm);
        LeftProps(c, r);
        RightProps(c, r);
        Header(c, r, warm);
        Pillars(c, r);
        Edges(c);
        return c;
    }

    private static Vector2I Project(float xw, float heightFraction, float z)
    {
        float nearY = NearBottom - (heightFraction * (NearBottom - NearTop));
        int x = (int)MathF.Round(VanishX + (xw * NearHalf / z));
        int y = (int)MathF.Round(VanishY + ((nearY - VanishY) / z));
        return new Vector2I(x, y);
    }

    private static void Passage(PixelCanvas c, Color glow, Color glowDeep)
    {
        int farHalf = (int)MathF.Round(NearHalf / FarZ);
        for (int x = 6; x <= 65; x++)
        {
            float dx = x + 0.5f - VanishX;
            bool side = MathF.Abs(dx) > farHalf;
            float colZ = side ? NearHalf / MathF.Abs(dx) : FarZ;
            int top = (int)MathF.Round(VanishY + ((NearTop - VanishY) / colZ));
            int bottom = (int)MathF.Round(VanishY + ((NearBottom - VanishY) / colZ));
            for (int y = NearTop; y <= NearBottom; y++)
            {
                if (y < top)
                {
                    float z = (VanishY - NearTop) / Math.Max(0.5f, VanishY - y);
                    float xw = dx * z / NearHalf;
                    c.Put(x, y, CeilingColor(xw, z, x, y, glow, glowDeep));
                }
                else if (y > bottom)
                {
                    float z = (NearBottom - VanishY) / Math.Max(0.5f, y - VanishY);
                    float xw = dx * z / NearHalf;
                    c.Put(x, y, FloorColor(xw, z, x, y, glow, glowDeep));
                }
                else if (side)
                {
                    float v = (y - top) / (float)Math.Max(1, bottom - top);
                    c.Put(x, y, WallColor(colZ, v, dx < 0, x, glow, glowDeep));
                }
            }
        }
    }

    private static Color Tint(Color baseColor, float z, Color glow, float amount)
    {
        float g = MathF.Pow(Math.Clamp((z - 1f) / (FarZ - 1f), 0f, 1f), 1.6f);
        return baseColor.Mixed(glow, g * amount);
    }

    private static Color WallColor(float z, float v, bool left, int x, Color glow, Color glowDeep)
    {
        int rows = style.Wall == 2 ? 9 : style.Wall == 3 ? 28 : 20;
        float rv = v * rows;
        int row = (int)rv;
        float fy = rv - row;
        float bu = (z * (style.Wall == 2 ? 2.4f : style.Wall == 3 ? 1.2f : 5.5f)) + ((row & 1) * 0.5f);
        int brick = (int)MathF.Floor(bu);
        float fx = bu - brick;
        Color tone = style.Tone(BackdropPalette.Noise(brick, row, left ? 5 : 6));
        Color color;
        if (fy > 0.78f || (fx > 0.88f && style.Wall != 3))
        {
            color = style.Joint;
        }
        else if (fy < 0.22f)
        {
            color = tone.Highlighted(0.08f);
        }
        else
        {
            color = tone;
        }

        // The right wall faces the upper left light, the left wall turns away from it.
        color = left ? color.Shadowed(0.28f) : color.Highlighted(0.04f);
        // Grime toward the ground and soot toward the top.
        if (v > 0.82f)
        {
            color = color.Shadowed((v - 0.82f) * 1.6f);
        }

        if (v < 0.1f)
        {
            color = color.Shadowed((0.1f - v) * 2.5f);
        }

        float fade = 1f - Math.Clamp(((z - 1f) / (FarZ - 1f)) * 0.0f, 0f, 1f);
        color = Tint(color, z, glowDeep.Mixed(glow, 0.35f), 0.55f * fade);
        if (z > 1.2f && ((x + (int)(v * 40)) & 3) == 0 && BackdropPalette.Noise(x, (int)(v * 60), 77) < 0.12f)
        {
            color = color.Shadowed(0.3f);
        }

        return color;
    }

    private static Color CeilingColor(float xw, float z, int x, int y, Color glow, Color glowDeep)
    {
        Color color = BackdropPalette.Hex(0x23202a);
        float line = z * 4f;
        float fl = line - MathF.Floor(line);
        if (fl < 0.12f)
        {
            color = BackdropPalette.Hex(0x34303c);
        }
        else if (fl < 0.2f)
        {
            color = BackdropPalette.Hex(0x1a1822);
        }

        // Two pipes run along the ceiling.
        float pipe = MathF.Abs(MathF.Abs(xw) - 0.58f);
        if (pipe < 0.05f)
        {
            color = BackdropPalette.Iron.Mid.Shadowed(0.2f);
        }
        else if (pipe < 0.085f)
        {
            color = BackdropPalette.Iron.Deep;
        }

        if (BackdropPalette.Noise(x, y, 21) < 0.06f)
        {
            color = color.Shadowed(0.3f);
        }

        return Tint(color, z, glowDeep, 0.5f);
    }

    private static Color FloorColor(float xw, float z, int x, int y, Color glow, Color glowDeep)
    {
        Color color = BackdropPalette.Asphalt;
        float n = BackdropPalette.Noise(x, y, 31);
        if (n < 0.12f)
        {
            color = color.Shadowed(0.2f);
        }
        else if (n > 0.9f)
        {
            color = color.Highlighted(0.06f);
        }

        float line = z * 3f;
        float fl = line - MathF.Floor(line);
        if (fl < 0.09f)
        {
            color = color.Shadowed(0.35f);
        }

        float side = MathF.Abs(xw * 3f);
        float fs = side - MathF.Floor(side);
        if (fs < 0.06f && MathF.Abs(xw) < 0.95f)
        {
            color = color.Shadowed(0.25f);
        }

        if (style.Floor == 1)
        {
            float rowLine = z * 6f;
            int ri = (int)rowLine;
            float cu = (xw * 5f) + ((ri & 1) * 0.5f);
            if ((rowLine - ri) < 0.16f || (cu - MathF.Floor(cu)) < 0.1f)
            {
                color = color.Shadowed(0.45f);
            }
            else if (BackdropPalette.Noise((int)MathF.Floor(cu), ri, 33) < 0.5f)
            {
                color = color.Mixed(BackdropPalette.ConcreteDark.Dark, 0.4f);
            }
        }

        // Curb strips along both walls.
        if (MathF.Abs(xw) > 0.9f)
        {
            color = BackdropPalette.ConcreteDark.Dark.Mixed(BackdropPalette.Asphalt, 0.3f);
        }

        return Tint(color, z, glowDeep, 0.35f);
    }

    private static void FarEnd(PixelCanvas c, RandomNumberGenerator r, Color glow, Color glowDeep, bool warm)
    {
        int farHalf = (int)MathF.Round(NearHalf / FarZ);
        Vector2I tl = Project(-1f, 1f, FarZ);
        Vector2I br = Project(1f, 0f, FarZ);
        int x0 = (int)VanishX - farHalf;
        int x1 = (int)VanishX + farHalf;
        for (int y = tl.Y; y <= br.Y; y++)
        {
            for (int x = x0; x < x1; x++)
            {
                float dx = (x + 0.5f - VanishX) / farHalf;
                float dy = (y - (VanishY - 4f)) / ((br.Y - tl.Y) / 2f);
                float d = MathF.Sqrt((dx * dx * 0.9f) + (dy * dy * 0.7f));
                Color color = d < 0.35f ? glow.Highlighted(0.3f) : d < 0.6f ? glow : d < 0.82f ? glow.Mixed(glowDeep, 0.55f) : glowDeep;
                float mix = Math.Clamp((d - 0.5f) * 0.5f, 0f, 0.35f);
                if (((x + y) & 1) == 0 && d > 0.3f)
                {
                    color = color.Mixed(glowDeep, mix + 0.12f);
                }

                c.Put(x, y, color);
            }
        }

        if (style.Far == 0)
        {
            // The street beyond: a dead lamp post and a building silhouette against the daylight.
            Color sil = warm ? BackdropPalette.Hex(0x3a2230) : BackdropPalette.Hex(0x1e2640);
            c.Rect(x0, br.Y - 11, 6, 11, sil);
            c.Rect(x0 + 1, br.Y - 13, 3, 2, sil);
            c.Rect(x1 - 7, br.Y - 15, 7, 15, sil);
            c.Rect(x1 - 5, br.Y - 17, 3, 2, sil);
            for (int i = 0; i < 2; i++)
            {
                c.Set(x1 - 6 + (i * 3), br.Y - 12 - (i * 2), sil.Highlighted(0.3f));
            }

            int pole = (int)VanishX + r.RandiRange(-3, 3);
            c.Rect(pole, br.Y - 14, 1, 14, sil);
            c.Rect(pole - 2, br.Y - 15, 5, 1, sil);
            c.Rect(x0 + 1, br.Y - 1, x1 - x0 - 2, 1, sil);
        }
        else
        {
            FarDetail(c, r, x0, x1, tl, br, glow);
        }

        // Door frame outline of the far opening.
        c.Rect(x0 - 1, tl.Y, 1, br.Y - tl.Y + 1, BackdropPalette.Ink);
        c.Rect(x1, tl.Y, 1, br.Y - tl.Y + 1, BackdropPalette.Ink);
        c.Rect(x0 - 1, tl.Y - 1, x1 - x0 + 2, 1, BackdropPalette.Ink);
        BackdropPaint.Halo(c, (int)VanishX, (int)VanishY - 2, 26, 36, glow, 0.5f);
    }

    private static void FloorLight(PixelCanvas c, Color glow, bool warm)
    {
        // Wet reflection of the far glow running toward the viewer, widening as it comes.
        Color sheen = warm ? BackdropPalette.GlowWarm : BackdropPalette.Hex(0x8aa0d0);
        for (int y = 134; y <= NearBottom; y++)
        {
            float t = (y - 134) / (float)(NearBottom - 134);
            float half = 7f + (t * 9f);
            for (int x = (int)(VanishX - half); x <= (int)(VanishX + half); x++)
            {
                float d = MathF.Abs(x + 0.5f - VanishX) / half;
                float level = (1f - d) * (1f - (t * 0.6f));
                if (level > BackdropPaint.Threshold(x, y) * 0.85f + 0.05f)
                {
                    c.Set(x, y, sheen.WithAlpha(0.14f + (level * 0.22f)));
                }
            }
        }

        // Puddles on the floor with a highlight.
        List<(int X, int Y, int W, int H)> puddles = style.Floor == 2
            ? [(14, 148, 22, 5), (38, 152, 26, 5), (26, 140, 12, 3), (46, 141, 10, 3), (20, 163, 16, 4), (40, 133, 6, 2)]
            : [(24, 150, 12, 3), (42, 160, 14, 3), (30, 139, 6, 2)];
        foreach ((int X, int Y, int W, int H) p in puddles)
        {
            c.Ellipse(p.X, p.Y, p.W, p.H, BackdropPalette.Hex(0x1c2030));
            c.Rect(p.X + 2, p.Y + 1, p.W - 5, 1, sheen.WithAlpha(0.45f));
        }
    }

    private static void LeftProps(PixelCanvas c, RandomNumberGenerator r)
    {
        switch (style.Left)
        {
            case 1:
                TrashCans(c, r);
                return;
            case 2:
                CartAndTires(c, r);
                return;
            case 3:
                OldSofa(c, r);
                return;
        }

        // Dumpster standing against the left wall.
        int x = 8;
        int baseY = 163;
        Color body = BackdropPalette.Pick(r, [BackdropPalette.Hex(0x2f4a42), BackdropPalette.Hex(0x3a4a66), BackdropPalette.Hex(0x4a3a30)]);
        BackdropRamp ramp = BackdropRamp.Of(body);
        c.Rect(x + 1, baseY - 1, 20, 2, BackdropPalette.Soot);
        List<Vector2I> shape = [new(x, baseY - 14), new(x + 22, baseY - 14), new(x + 21, baseY - 1), new(x + 2, baseY - 1)];
        c.Polygon(shape, ramp.Mid);
        c.Rect(x, baseY - 14, 22, 1, ramp.Light);
        c.Rect(x + 2, baseY - 12, 1, 11, ramp.Light);
        c.Rect(x + 19, baseY - 12, 3, 11, ramp.Dark);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(x + 5 + (i * 4), baseY - 11, 1, 9, ramp.Dark);
        }

        c.Rect(x + 2, baseY - 4, 18, 1, ramp.Dark);
        // Open lid tipped back.
        List<Vector2I> lid = [new(x - 1, baseY - 15), new(x + 23, baseY - 15), new(x + 21, baseY - 20), new(x + 1, baseY - 20)];
        c.Polygon(lid, BackdropPalette.Hex(0x23242c));
        c.Rect(x + 1, baseY - 20, 20, 1, BackdropPalette.Hex(0x4a4c58));
        c.Rect(x - 1, baseY - 15, 24, 1, BackdropPalette.Hex(0x15151b));
        c.Ellipse(x + 2, baseY - 3, 4, 4, BackdropPalette.Soot);
        c.Ellipse(x + 15, baseY - 3, 4, 4, BackdropPalette.Soot);
        c.Set(x + 3, baseY - 2, BackdropPalette.Iron.Light);
        c.Set(x + 16, baseY - 2, BackdropPalette.Iron.Light);
        BackdropPaint.Streak(c, x + 8, baseY - 11, 9, BackdropPalette.Rust.Mid.WithAlpha(0.6f), r);
        BackdropPaint.Streak(c, x + 14, baseY - 11, 6, BackdropPalette.Rust.Mid.WithAlpha(0.6f), r);
        // Trash bags piled in front of it.
        for (int i = 0; i < 3; i++)
        {
            int bx = x + 18 + (i * 5);
            int by = baseY - 4 + (i * 2);
            c.Ellipse(bx, by, 8, 6, BackdropPalette.Hex(0x1c1c24));
            c.Rect(bx + 2, by + 1, 2, 1, BackdropPalette.Hex(0x4a4c5c));
            c.Set(bx + 4, by - 1, BackdropPalette.Hex(0x2a2a34));
        }

        c.Ellipse(x + 22, baseY + 1, 7, 5, BackdropPalette.Hex(0x1c1c24));
        c.Set(x + 24, baseY + 2, BackdropPalette.Hex(0x4a4c5c));
        // Wall pipe along the left wall in perspective.
        Vector2I a = Project(-1f, 0.78f, 1.05f);
        Vector2I b = Project(-1f, 0.78f, 2.5f);
        BackdropPaint.Stroke(c, a.X, a.Y, b.X, b.Y, 3, BackdropPalette.Iron);
    }

    private static void RightProps(PixelCanvas c, RandomNumberGenerator r)
    {
        switch (style.Right)
        {
            case 1:
                PalletsAndCylinders(c, r);
                return;
            case 2:
                LaundryLines(c, r);
                return;
            case 3:
                Scaffold(c, r);
                return;
        }

        // Fire escape platform along the right wall, with a ladder hanging from it.
        BackdropRamp iron = BackdropRamp.Of(BackdropPalette.Hex(0x7a7e90));
        float h = 0.5f;
        Vector2I p0 = Project(0.66f, h, 1.35f);
        Vector2I p1 = Project(1f, h, 1.35f);
        Vector2I p2 = Project(1f, h, 2.3f);
        Vector2I p3 = Project(0.66f, h, 2.3f);
        c.Line(p0.X, p0.Y + 1, p1.X, p1.Y + 1, BackdropPalette.Ink);
        c.Line(p1.X, p1.Y + 1, p2.X, p2.Y + 1, BackdropPalette.Ink);
        c.Line(p3.X, p3.Y + 1, p2.X, p2.Y + 1, BackdropPalette.Ink);
        c.Polygon([p0, p1, p2, p3], iron.Mid);
        c.Line(p0.X, p0.Y, p3.X, p3.Y, iron.Light);
        c.Line(p0.X, p0.Y, p1.X, p1.Y, iron.Light);
        c.Line(p3.X, p3.Y, p2.X, p2.Y, iron.Dark);
        Vector2I r0 = Project(0.66f, h + 0.12f, 1.35f);
        Vector2I r3 = Project(0.66f, h + 0.12f, 2.3f);
        c.Line(r0.X, r0.Y - 1, r3.X, r3.Y - 1, BackdropPalette.Ink);
        c.Line(r0.X, r0.Y, r3.X, r3.Y, iron.Light);
        c.Line(p0.X, p0.Y, r0.X, r0.Y, iron.Light);
        c.Line(p3.X, p3.Y, r3.X, r3.Y, iron.Mid);
        for (int i = 1; i < 4; i++)
        {
            float z = 1.35f + (i * 0.95f / 4f);
            Vector2I a = Project(0.66f, h, z);
            Vector2I b = Project(0.66f, h + 0.12f, z);
            c.Line(a.X, a.Y, b.X, b.Y, iron.Dark);
        }

        Vector2I shadowA = Project(0.7f, h, 1.4f);
        Vector2I shadowB = Project(1f, h, 2.2f);
        for (int i = 0; i < 18; i++)
        {
            float t = i / 17f;
            int sx = (int)MathF.Round(shadowA.X + ((shadowB.X - shadowA.X) * t));
            int sy = (int)MathF.Round(shadowA.Y + ((shadowB.Y - shadowA.Y) * t)) + 4;
            c.Set(sx, sy, BackdropPalette.Soot.WithAlpha(0.6f));
            c.Set(sx, sy + 1, BackdropPalette.Soot.WithAlpha(0.35f));
        }

        Vector2I l0 = Project(0.68f, h, 1.4f);
        Vector2I l1 = Project(0.68f, 0.06f, 1.4f);
        c.Line(l0.X, l0.Y + 1, l1.X, l1.Y, iron.Light);
        c.Line(l0.X + 3, l0.Y + 1, l1.X + 3, l1.Y, iron.Dark);
        for (int y = l0.Y + 4; y < l1.Y; y += 4)
        {
            c.Rect(l0.X, y, 4, 1, iron.Mid);
        }

        // Crates and a barrel on the floor against the right wall.
        BackdropRamp crate = BackdropPalette.WoodGrey;
        int cx = 52;
        int cy = 165;
        Crate(c, cx, cy - 11, 12, 11, crate);
        Crate(c, cx + 3, cy - 21, 10, 10, BackdropPalette.Wood);
        BackdropRamp barrel = BackdropRamp.Hex(0x6a3a30);
        BackdropPaint.Cyl(c, cx - 11, cy - 12, 9, 12, barrel);
        c.Rect(cx - 11, cy - 9, 9, 1, barrel.Deep);
        c.Rect(cx - 11, cy - 4, 9, 1, barrel.Deep);
        c.Rect(cx - 11, cy - 12, 9, 1, barrel.Glint);
        c.Frame(cx - 12, cy - 13, 11, 14, BackdropPalette.Ink);
        c.Rect(cx - 12, cy, 11, 1, BackdropPalette.Soot);
        c.Ellipse(cx + 1, cy, 14, 4, BackdropPalette.Soot.WithAlpha(0.4f));
        if (r.Randf() < 0.5f)
        {
            c.Rect(cx - 10, cy - 14, 7, 1, BackdropPalette.RedLight.Shadowed(0.3f));
        }
    }

    private static void Crate(PixelCanvas c, int x, int y, int w, int h, BackdropRamp ramp)
    {
        BackdropPaint.Slab(c, x, y, w, h, ramp);
        c.Frame(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
        c.Line(x + 1, y + 1, x + w - 2, y + h - 2, ramp.Dark);
        c.Line(x + 1, y + h - 2, x + w - 2, y + 1, ramp.Dark);
        c.Rect(x + 1, y + 1, w - 2, 1, ramp.Light);
        c.Rect(x + 1, y + h - 2, w - 2, 1, ramp.Dark);
        c.Set(x + 1, y + 1, ramp.Deep);
        c.Set(x + w - 2, y + 1, ramp.Deep);
    }

    private static void Header(PixelCanvas c, RandomNumberGenerator r, bool warm)
    {
        // Brick overhead above the opening with a concrete lintel on the underside.
        for (int y = 8; y < 30; y++)
        {
            int row = y / 4;
            int off = (row & 1) * 4;
            for (int x = 6; x < 66; x++)
            {
                Color tone = style.Tone(BackdropPalette.Noise((x + off) / 8, row, 14)).Shadowed(0.1f);
                int py = y % 4;
                Color color = py == 3 || ((x + off) % 8) == 7 ? style.Joint : py == 0 ? tone.Highlighted(0.08f) : tone;
                c.Put(x, y, color);
            }
        }

        c.Rect(6, 8, 60, 1, BackdropPalette.Ink);
        c.Rect(6, 9, 60, 2, BackdropPalette.ConcreteDark.Light);
        c.Rect(6, 11, 60, 1, BackdropPalette.ConcreteDark.Dark);
        c.Rect(4, 23, 64, 3, BackdropPalette.ConcreteDark.Mid);
        c.Rect(4, 23, 64, 1, BackdropPalette.ConcreteDark.Glint.Shadowed(0.1f));
        c.Rect(4, 26, 64, 2, BackdropPalette.ConcreteDark.Dark);
        c.Rect(4, 28, 64, 1, BackdropPalette.Ink);
        c.Rect(6, 29, 60, 1, BackdropPalette.Soot);
        // A dead hanging lamp fixture with dark glass.
        int lx = 36 + r.RandiRange(-12, 12);
        c.Rect(lx, 12, 1, 8, BackdropPalette.Iron.Deep);
        BackdropPaint.Halo(c, lx, 34, 16, 14, warm ? BackdropPalette.GlowWarm : BackdropPalette.Hex(0xa8c0f0), 0.6f);
        c.Rect(lx - 2, 20, 5, 2, BackdropPalette.Iron.Mid);
        c.Rect(lx - 1, 22, 3, 2, BackdropPalette.GlassDeep);
        c.Set(lx - 1, 22, BackdropPalette.GlassDark.Highlighted(0.3f));
        c.Rect(lx - 3, 20, 7, 1, BackdropPalette.Ink);
        HeaderVariant(c, r);
        // Pipes and drips.
        BackdropPaint.HCyl(c, 6, 15, 60, 3, BackdropPalette.IronDark);
        BackdropPaint.Streak(c, 14 + r.RandiRange(0, 8), 29, 14, BackdropPalette.Hex(0x5a7aa0).WithAlpha(0.4f), r);
        BackdropPaint.Streak(c, 50 + r.RandiRange(0, 8), 29, 10, BackdropPalette.Soot.WithAlpha(0.5f), r);
    }

    private static void Pillars(PixelCanvas c, RandomNumberGenerator r)
    {
        for (int side = 0; side < 2; side++)
        {
            int x0 = side == 0 ? 0 : 66;
            for (int y = 0; y < Height; y++)
            {
                int row = y / 4;
                int off = (row & 1) * 3;
                for (int x = x0; x < x0 + 6; x++)
                {
                    int bx = (x - x0 + off) / 6;
                    Color tone = style.Tone(BackdropPalette.Noise(bx + side, row, 18));
                    int py = y % 4;
                    Color color = py == 3 || ((x - x0 + off) % 6) == 5 ? style.Joint : py == 0 ? tone.Highlighted(0.1f) : tone;
                    if (side == 1 && x == x0 + 5)
                    {
                        color = color.Shadowed(0.3f);
                    }

                    if (side == 0 && x == x0)
                    {
                        color = color.Highlighted(0.1f);
                    }

                    if (y > 150)
                    {
                        color = color.Shadowed((y - 150) / 19f * 0.35f);
                    }

                    c.Put(x, y, color);
                }
            }

            c.Rect(x0, 0, 6, 2, BackdropPalette.ConcreteDark.Light);
            c.Rect(x0, 2, 6, 1, BackdropPalette.ConcreteDark.Dark);
            int baseX = side == 0 ? 0 : 65;
            c.Rect(x0 == 0 ? 0 : 65, 156, 7, 14, BackdropPalette.ConcreteDark.Dark);
            c.Rect(baseX, 156, 7, 1, BackdropPalette.ConcreteDark.Light);
            c.Rect(baseX, 157, 7, 1, BackdropPalette.ConcreteDark.Mid);
            BackdropPaint.Streak(c, x0 + r.RandiRange(1, 4), 20, 40, BackdropPalette.Soot.WithAlpha(0.5f), r);
        }

        // Warning stripe painted on the left pillar base.
        for (int y = 140; y < 156; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                bool yellow = ((x + y) / 3 & 1) == 0;
                c.Put(x, y, yellow ? BackdropPalette.Hazard.Mid.Shadowed(0.3f) : BackdropPalette.Soot);
            }
        }
    }

    private static void Edges(PixelCanvas c)
    {
        // Ink around the whole silhouette and the inner opening.
        c.Rect(6, NearTop, 1, NearBottom - NearTop + 1, BackdropPalette.Ink);
        c.Rect(65, NearTop, 1, NearBottom - NearTop + 1, BackdropPalette.Ink);
        c.Rect(7, NearTop, 58, 1, BackdropPalette.Ink);
        c.Rect(0, 0, 1, Height, BackdropPalette.Ink);
        c.Rect(Width - 1, 0, 1, Height, BackdropPalette.Ink);
        c.Rect(0, 0, 6, 1, BackdropPalette.Ink);
        c.Rect(66, 0, 6, 1, BackdropPalette.Ink);
        c.Rect(6, 7, 60, 1, BackdropPalette.Ink);
        for (int x = 6; x < 66; x++)
        {
            c.Put(x, 0, new Color(0, 0, 0, 0));
        }

        // Fade the last rows into the dark asphalt of the street.
        for (int y = Height - 4; y < Height; y++)
        {
            float t = (y - (Height - 4) + 1) / 4f;
            for (int x = 7; x < 65; x++)
            {
                Color color = c.Get(x, y);
                if (color.A > 0.5f)
                {
                    c.Put(x, y, color.Mixed(BackdropPalette.Asphalt, t * 0.5f));
                }
            }
        }
    }
}
