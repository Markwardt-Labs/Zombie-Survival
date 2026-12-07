namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 72 x 170 alley opening that leads north, away from the street: just a gap between two buildings with the ground running back to a distant wall and a lit far end. It has no side walls of its own, the neighbouring facades are the walls.</summary>
internal static partial class BackdropAlleys
{
    private static readonly int Width = 72;
    private static readonly int Height = 170;
    private static readonly float VanishX = 36f;
    private static readonly float VanishY = 112f;
    private static readonly float NearHalf = 30f;
    private static readonly int NearTop = 30;
    private static readonly int NearBottom = 169;
    private static readonly int WallTop = 46;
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
        int wallBottom = Project(0f, 0f, FarZ).Y;
        for (int x = 0; x < Width; x++)
        {
            for (int y = WallTop; y < Height; y++)
            {
                if (y <= wallBottom)
                {
                    c.Put(x, y, BackWallColor(x, y, wallBottom, glow, glowDeep));
                }
                else
                {
                    float z = (NearBottom - VanishY) / Math.Max(0.5f, y - VanishY);
                    float xw = (x + 0.5f - VanishX) * z / NearHalf;
                    c.Put(x, y, FloorColor(xw, z, x, y, glow, glowDeep));
                }
            }
        }

        // Coping along the top of the back wall; the sky shows above it.
        c.Rect(0, WallTop - 2, Width, 2, BackdropPalette.ConcreteDark.Mid.Shadowed(0.3f));
        c.Rect(0, WallTop - 2, Width, 1, BackdropPalette.ConcreteDark.Light.Shadowed(0.15f));
        c.Rect(0, WallTop, Width, 1, BackdropPalette.Ink);
        c.Rect(0, wallBottom - 1, Width, 2, BackdropPalette.Soot.WithAlpha(0.6f));
    }

    private static Color BackWallColor(int x, int y, int wallBottom, Color glow, Color glowDeep)
    {
        int brickW = style.Wall == 2 ? 12 : 8;
        int brickH = style.Wall == 2 ? 8 : 4;
        int row = (y - WallTop) / brickH;
        int offset = (row & 1) * (brickW / 2);
        int column = (x + offset) / brickW;
        int px = (x + offset) % brickW;
        int py = (y - WallTop) % brickH;
        Color color = style.Tone(BackdropPalette.Noise(column, row, 14));
        if (style.Wall != 3 && (py == brickH - 1 || px == brickW - 1))
        {
            color = style.Joint;
        }
        else if (py == 0)
        {
            color = color.Highlighted(0.06f);
        }

        float v = (y - WallTop) / (float)Math.Max(1, wallBottom - WallTop);
        // A distant wall: dark, hazier toward its foot where the daylight beyond reaches it.
        color = color.Shadowed(0.3f);
        color = color.Mixed(glowDeep, 0.12f + (v * 0.2f));
        if (BackdropPalette.Noise(x, y, 77) < 0.05f)
        {
            color = color.Shadowed(0.25f);
        }

        return color;
    }

    private static Color Tint(Color baseColor, float z, Color glow, float amount)
    {
        float g = MathF.Pow(Math.Clamp((z - 1f) / (FarZ - 1f), 0f, 1f), 1.6f);
        return baseColor.Mixed(glow, g * amount);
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
        if (fs < 0.06f)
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

        // Crates and a barrel on the floor by the right side.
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

    private static void Edges(PixelCanvas c)
    {
        // Fade the last rows into the dark asphalt of the street.
        for (int y = Height - 4; y < Height; y++)
        {
            float t = (y - (Height - 4) + 1) / 4f;
            for (int x = 0; x < Width; x++)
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
