namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 72 x 170 alley opening that leads north, away from the street: a gap between two buildings through which the alley floor runs back to the street beyond, with the buildings across that street rising behind it and the sky showing above them. The gap has no walls of its own, the neighbouring facades are its sides.</summary>
internal static partial class BackdropAlleys
{
    private static readonly int width = 72;
    private static readonly int height = 170;
    private static readonly int horizon = 122;
    private static readonly int floorTop = 146;
    private static readonly float farZ = 1.9f;
    private static readonly int leastEdge = 12;

    [ThreadStatic]
    private static AlleyStyle style;

    private static readonly Color[] farTones =
    [
        BackdropPalette.Hex(0x8a5444), BackdropPalette.Hex(0xb09c80), BackdropPalette.Hex(0x7c8898), BackdropPalette.Hex(0x6c8070), BackdropPalette.Hex(0xc4b494), BackdropPalette.Hex(0x6a4036), BackdropPalette.Hex(0x9a8a9c),
    ];

    /// <summary>Paints the alley with the given style key; the style is kept in a thread static field while it runs, so two threads can paint alleys at once.</summary>
    public static PixelCanvas North(int styleKey)
    {
        style = AlleyStyle.FromKey(styleKey);
        RandomNumberGenerator r = BackdropPalette.Random(styleKey, 23);
        Color haze = style.Glow;
        PixelCanvas c = new(width, height);
        FarBuildings(c, r, haze);
        FarStreet(c, r, haze);
        AlleyFloor(c, haze);
        FarFeature(c, r, haze);
        LeftProps(c, r);
        RightProps(c, r);
        Fixtures(c, r, styleKey);
        SideShade(c);
        Edges(c);
        return c;
    }

    private static void FarBuildings(PixelCanvas c, RandomNumberGenerator r, Color haze)
    {
        Color sky = BackdropPalette.Hex(0xa8b8d8);
        int x = -r.RandiRange(0, 4);
        while (x < width)
        {
            int w = r.RandiRange(16, 34);
            // A building at the edge that showed only a few pixels, lower than the one before, would leave a thin slit of sky against the neighbouring facade.
            if (width - (x + w) < leastEdge)
            {
                w = width - x;
            }

            int h = r.RandiRange(34, 72);
            Color tone = BackdropPalette.Pick(r, farTones).Mixed(sky, 0.32f).Mixed(haze, 0.12f);
            int top = horizon - h;
            int pitchX = r.RandiRange(5, 7);
            int pitchY = r.RandiRange(7, 9);
            bool shop = r.Randf() < 0.7f;
            for (int px = Math.Max(0, x); px < Math.Min(width, x + w); px++)
            {
                for (int py = top; py < horizon; py++)
                {
                    Color color = tone;
                    if (px >= x + w - 3)
                    {
                        color = tone.Shadowed(0.14f);
                    }
                    else if (py == top)
                    {
                        color = tone.Highlighted(0.12f);
                    }

                    c.Put(px, py, color);
                }
            }

            c.Rect(Math.Max(0, x), top, Math.Min(width, x + w) - Math.Max(0, x), 2, tone.Shadowed(0.2f));
            for (int wy = top + 6; wy < horizon - (shop ? 20 : 6); wy += pitchY)
            {
                for (int wx = x + 3; wx < x + w - 5; wx += pitchX)
                {
                    if (r.Randf() < 0.82f)
                    {
                        c.Rect(wx, wy, 3, 4, tone.Shadowed(0.5f).Mixed(sky, 0.15f));
                        c.Rect(wx, wy, 3, 1, tone.Shadowed(0.35f));
                    }
                }
            }

            if (shop)
            {
                int shopTop = horizon - 17;
                c.Rect(Math.Max(0, x), shopTop, Math.Min(width, x + w) - Math.Max(0, x), 17, tone.Shadowed(0.28f));
                Color awning = BackdropPalette.Pick(r, [BackdropPalette.Hex(0x9a4a44), BackdropPalette.Hex(0x4a6a8a), BackdropPalette.Hex(0x5a8a62), BackdropPalette.Hex(0xb89a4a)]).Mixed(sky, 0.25f);
                for (int ax = Math.Max(0, x + 1); ax < Math.Min(width, x + w - 1); ax++)
                {
                    c.Rect(ax, shopTop + 1, 1, 4, ((ax / 3) & 1) == 0 ? awning : awning.Lightened(0.35f));
                }

                c.Rect(Math.Max(0, x + 2), shopTop + 6, Math.Max(0, Math.Min(width, x + w - 2) - Math.Max(0, x + 2)), 10, BackdropPalette.GlassDark.Mixed(sky, 0.2f));
            }

            // Thin roof things near an edge would cut the same kind of slit.
            int roof = r.RandiRange(0, 4);
            bool inner = x + (w / 2) - 2 >= leastEdge && x + (w / 2) + 2 < width - leastEdge;
            switch (roof)
            {
                case 0 when inner:
                    c.Rect(x + (w / 2), top - 10, 1, 10, tone.Shadowed(0.3f));
                    c.Rect(x + (w / 2) - 2, top - 7, 5, 1, tone.Shadowed(0.3f));
                    break;
                case 1 when x + 2 >= leastEdge && x + 10 <= width - leastEdge:
                    c.Rect(x + 3, top - 5, 6, 5, tone.Shadowed(0.2f));
                    c.Rect(x + 2, top - 6, 8, 1, tone.Shadowed(0.3f));
                    break;
                default:
                    break;
            }

            x += w;
        }
    }

    private static void FarStreet(PixelCanvas c, RandomNumberGenerator r, Color haze)
    {
        Color walk = BackdropPalette.Hex(0x8a8a92).Mixed(haze, 0.18f);
        Color asphalt = BackdropPalette.Hex(0x45434c).Mixed(haze, 0.12f);
        for (int x = 0; x < width; x++)
        {
            for (int y = horizon; y < floorTop; y++)
            {
                Color color;
                if (y < horizon + 6)
                {
                    color = (y == horizon || ((x + (y * 3)) % 16) == 0) ? walk.Shadowed(0.25f) : walk;
                }
                else if (y < horizon + 8)
                {
                    color = y == horizon + 6 ? BackdropPalette.Hex(0xa4a4ac) : BackdropPalette.Hex(0x5a5a64);
                }
                else if (y < floorTop - 2)
                {
                    color = asphalt;
                    float n = BackdropPalette.Noise(x, y, 41);
                    if (n < 0.12f)
                    {
                        color = color.Shadowed(0.15f);
                    }
                    else if (n > 0.9f)
                    {
                        color = color.Highlighted(0.06f);
                    }
                }
                else
                {
                    color = y == floorTop - 2 ? BackdropPalette.Hex(0x5a5a64) : BackdropPalette.Hex(0xa4a4ac).Mixed(haze, 0.1f);
                }

                c.Put(x, y, color);
            }
        }

        // The lane line down the middle of the street beyond.
        for (int x = 2 + r.RandiRange(0, 6); x < width - 4; x += 14)
        {
            c.Rect(x, horizon + 15, 8, 1, BackdropPalette.Hex(0xb89a3a).Mixed(haze, 0.15f));
        }

        // A shadow under the far buildings, and one cast by the alley's own buildings.
        c.Rect(0, horizon, width, 1, BackdropPalette.Soot.WithAlpha(0.5f));
    }

    private static void AlleyFloor(PixelCanvas c, Color haze)
    {
        Color glowDeep = style.GlowDeep;
        for (int y = floorTop; y < height; y++)
        {
            float z = 1f + ((height - 1 - y) / (float)(height - floorTop) * 0.9f);
            for (int x = 0; x < width; x++)
            {
                float xw = (x + 0.5f - (width / 2f)) * z / 30f;
                c.Put(x, y, FloorColor(xw, z, x, y, haze, glowDeep));
            }
        }

        List<(int X, int Y, int W, int H)> puddles = style.Floor == 2
            ? [(12, 152, 18, 4), (40, 158, 20, 4), (28, 149, 10, 3)]
            : [(24, 154, 12, 3), (42, 160, 14, 3)];
        Color sheen = BackdropPalette.Hex(0x8aa0d0);
        foreach ((int X, int Y, int W, int H) p in puddles)
        {
            c.Ellipse(p.X, p.Y, p.W, p.H, BackdropPalette.Hex(0x1c2030));
            c.Rect(p.X + 2, p.Y + 1, p.W - 5, 1, sheen.WithAlpha(0.45f));
        }
    }

    private static void FarFeature(PixelCanvas c, RandomNumberGenerator r, Color haze)
    {
        switch (style.Far)
        {
            case 1:
                // A chain link gate across the far end, with the street seen through it.
                Color wire = BackdropPalette.Steel.Mid.Shadowed(0.1f);
                for (int y = 96; y < floorTop + 2; y += 3)
                {
                    for (int x = 4; x < width - 4; x++)
                    {
                        if (((x + y) % 6) < 1 || ((x - y) % 6 + 6) % 6 < 1)
                        {
                            c.Set(x, y, wire.WithAlpha(0.8f));
                        }
                    }
                }

                c.Rect(2, 92, 3, floorTop - 88, BackdropPalette.Iron.Mid);
                c.Rect(width - 5, 92, 3, floorTop - 88, BackdropPalette.Iron.Mid);
                c.Rect(2, 92, width - 4, 2, BackdropPalette.Iron.Light);
                c.Rect(2, floorTop, width - 4, 2, BackdropPalette.Iron.Mid);
                c.Rect(width / 2 - 4, 112, 8, 6, BackdropPalette.Hazard.Mid.Shadowed(0.2f));
                c.Frame(width / 2 - 5, 111, 10, 8, BackdropPalette.Ink);
                break;
            case 2:
                // Trees growing along the far sidewalk.
                for (int i = 0; i < 3; i++)
                {
                    // The outer crowns run past the edges, so no strip of sky is left beside them.
                    int tx = 4 + (i * 32) + r.RandiRange(-3, 3);
                    int th = r.RandiRange(34, 48);
                    Color leaf = BackdropPalette.Hex(0x3c6a44).Mixed(haze, 0.15f);
                    c.Rect(tx, horizon - 14, 2, 15, BackdropPalette.Hex(0x4a3a2c));
                    c.Ellipse(tx - 11, horizon - th, 24, th - 8, leaf);
                    c.Ellipse(tx - 7, horizon - th - 2, 16, 14, leaf.Lightened(0.15f));
                    c.Ellipse(tx - 1, horizon - th + 8, 10, 10, leaf.Shadowed(0.2f));
                }

                break;
            case 3:
                // Concrete barriers and hazard tape closing off the street beyond.
                for (int i = 0; i < 3; i++)
                {
                    int bx = 4 + (i * 22);
                    BackdropPaint.Slab(c, bx, horizon + 10, 20, 10, BackdropPalette.Concrete);
                    c.Frame(bx - 1, horizon + 9, 22, 12, BackdropPalette.Ink);
                    for (int s = 0; s < 4; s++)
                    {
                        c.Rect(bx + 2 + (s * 5), horizon + 12, 3, 5, s % 2 == 0 ? BackdropPalette.Hazard.Mid.Shadowed(0.15f) : BackdropPalette.Soot);
                    }
                }

                break;
            default:
                if (r.Randf() < 0.6f)
                {
                    // A dead car on the street beyond.
                    int cx = r.RandiRange(6, width - 34);
                    Color paint = BackdropPalette.Pick(r, [BackdropPalette.Hex(0x7a3a34), BackdropPalette.Hex(0x3e5a72), BackdropPalette.Hex(0x6a6e78), BackdropPalette.Hex(0x8a7a3a)]).Mixed(haze, 0.15f);
                    c.Rect(cx, horizon + 10, 28, 7, paint);
                    c.Rect(cx + 6, horizon + 5, 15, 6, paint.Shadowed(0.1f));
                    c.Rect(cx + 8, horizon + 6, 11, 4, BackdropPalette.GlassDark);
                    c.Rect(cx, horizon + 10, 28, 1, paint.Highlighted(0.2f));
                    c.Rect(cx + 3, horizon + 15, 5, 4, BackdropPalette.Soot);
                    c.Rect(cx + 20, horizon + 15, 5, 4, BackdropPalette.Soot);
                }

                break;
        }
    }

    private static void SideShade(PixelCanvas c)
    {
        // The neighbouring buildings shade the edges of the opening.
        for (int x = 0; x < 7; x++)
        {
            float strength = 0.4f * (1f - (x / 7f));
            for (int y = 0; y < height; y++)
            {
                foreach (int px in new[] { x, width - 1 - x })
                {
                    Color color = c.Get(px, y);
                    if (color.A > 0.5f)
                    {
                        c.Put(px, y, color.Mixed(BackdropPalette.Soot, strength));
                    }
                }
            }
        }
    }

    private static Color Tint(Color baseColor, float z, Color glow, float amount)
    {
        float g = MathF.Pow(Math.Clamp((z - 1f) / (farZ - 1f), 0f, 1f), 1.6f);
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
        for (int y = height - 4; y < height; y++)
        {
            float t = (y - (height - 4) + 1) / 4f;
            for (int x = 0; x < width; x++)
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
