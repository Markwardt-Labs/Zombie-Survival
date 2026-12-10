namespace Markwardt.ZombieSurvival;

/// <summary>Painted pieces shared by the landmark facades: smoke, masts, pylons, pipes, sandbags and wire.</summary>
internal static class LandmarkParts
{
    public static readonly Color Steel = new(0.52f, 0.56f, 0.62f);

    public static readonly Color Rust = new(0.58f, 0.34f, 0.24f);

    public static readonly Color Ember = new(0.95f, 0.5f, 0.16f);

    /// <summary>The sky a plume leaves between its highest puff's center and the top of the picture.</summary>
    public static readonly int SmokeHeadroom = 14;

    /// <summary>Plans a column of grey puffs rising from a chimney mouth, growing as they climb. A plume with too little sky above it leans over in the wind instead of running off the top of the picture, where it would be cut flat.</summary>
    public static void Smoke(FacadeContext f, int x, int baseY, int rise, int drift)
    {
        int puffs = Math.Max(2, rise / 9);
        int lift = Math.Clamp(baseY - SmokeHeadroom, 0, rise);
        int lean = drift + (Math.Sign(drift) * (rise - lift));
        for (int i = 0; i < puffs; i++)
        {
            float t = (i + 1f) / puffs;
            int r = 3 + (int)(t * 6f) + f.Int(0, 2);
            int cx = x + (int)(lean * (i / (float)puffs)) + f.Int(-2, 3);
            int cy = Math.Max(r + 2, i == 0 ? baseY - r + 2 : baseY - (int)(lift * t));
            f.Plumes.Add(new SmokePuff(cx, cy, r, t));
        }
    }

    /// <summary>Paints the planned puffs on the finished picture: after the outline pass, which would ring them like solid things, and after the roof line is measured, so nothing stands on smoke. Puffs are see through and thin as they climb.</summary>
    public static void PaintSmoke(FacadeContext f)
    {
        foreach ((int cx, int cy, int r, float t) in f.Plumes)
        {
            Color tone = new Color(0.8f, 0.8f, 0.83f).Mixed(new Color(0.58f, 0.6f, 0.67f), t * 0.6f);
            float alpha = 0.92f - (t * 0.4f);
            for (int py = cy - r; py <= cy + r; py++)
            {
                for (int px = cx - r - 1; px <= cx + r + 1; px++)
                {
                    float dx = (px - cx) / (r + 1f);
                    float dy = (py - cy) / (float)r;
                    float d = (dx * dx) + (dy * dy);
                    if (d > 1f)
                    {
                        continue;
                    }

                    Color shade = dx + dy < -0.35f ? tone.Highlighted(0.14f) : dx + dy > 0.55f ? tone.Shadowed(0.14f) : tone;
                    f.C.SetSoft(px, py, new Color(shade, d > 0.6f ? alpha * 0.55f : alpha));
                }
            }
        }
    }

    /// <summary>Paints a tall tapering brick smokestack with a rim and optional red and white bands at the top.</summary>
    public static void Stack(FacadeContext f, int cx, int baseY, int height, int baseWidth, int topWidth, Ramp brick, bool banded)
    {
        FacadeCanvas c = f.C;
        for (int i = 0; i < height; i++)
        {
            int y = baseY - i;
            float t = i / (float)height;
            int half = (int)MathF.Round(Mathf.Lerp(baseWidth / 2f, topWidth / 2f, t));
            for (int px = cx - half; px < cx + half; px++)
            {
                float side = (px - (cx - half)) / (float)Math.Max(1, half * 2);
                Color tone = side < 0.2f ? brick.Light : side > 0.7f ? brick.Shade : brick.Base;
                bool mortar = i % 4 == 0 || ((px + ((i / 4) % 2 * 3)) % 6 == 0);
                if (mortar)
                {
                    tone = tone.Shadowed(0.14f);
                }

                if (banded && i >= height - 22)
                {
                    int band = (i - (height - 22)) / 4;
                    tone = band % 2 == 0 ? new Color(0.9f, 0.88f, 0.82f).Shadowed(side > 0.7f ? 0.2f : 0f) : new Color(0.8f, 0.24f, 0.2f).Shadowed(side > 0.7f ? 0.2f : 0f);
                }

                c.Set(px, y, tone);
            }
        }

        int top = baseY - height;
        int rim = (topWidth / 2) + 2;
        c.Rect(cx - rim, top - 3, rim * 2, 3, brick.Shade);
        c.Rect(cx - rim, top - 3, rim * 2, 1, brick.High);
        c.Rect(cx - (topWidth / 2) + 1, top - 3, topWidth - 2, 1, f.Ink);
    }

    /// <summary>Paints a tapering lattice mast with banded legs, cross braces and platforms.</summary>
    public static void Lattice(FacadeContext f, int cx, int baseY, int height, int baseW, int topW, bool banded)
    {
        FacadeCanvas c = f.C;
        Color steel = Steel.Lightened(0.1f);
        int segment = Math.Max(10, baseW);
        for (int i = 0; i < height; i++)
        {
            int y = baseY - i;
            float t = i / (float)height;
            int half = (int)MathF.Round(Mathf.Lerp(baseW / 2f, topW / 2f, t));
            bool red = banded && (i / 14) % 2 == 0;
            Color leg = red ? new Color(0.82f, 0.26f, 0.2f) : banded ? new Color(0.9f, 0.9f, 0.86f) : steel;
            c.Rect(cx - half, y, 2, 1, leg);
            c.Rect(cx + half - 1, y, 2, 1, leg.Shadowed(0.18f));
        }

        int level = 0;
        for (int i = 0; i + segment < height; i += segment)
        {
            float t0 = i / (float)height;
            float t1 = (i + segment) / (float)height;
            int h0 = (int)MathF.Round(Mathf.Lerp(baseW / 2f, topW / 2f, t0));
            int h1 = (int)MathF.Round(Mathf.Lerp(baseW / 2f, topW / 2f, t1));
            int y0 = baseY - i;
            int y1 = baseY - i - segment;
            bool flip = level % 2 == 0;
            c.Line(cx + (flip ? -h0 : h0), y0, cx + (flip ? h1 : -h1), y1, steel.Shadowed(0.1f));
            c.Line(cx + (flip ? h0 : -h0), y0, cx + (flip ? -h1 : h1), y1, steel.Shadowed(0.1f));
            c.Rect(cx - h1, y1, (h1 * 2) + 2, 1, steel.Shadowed(0.2f));
            level++;
        }

        c.Rect(cx - 2, baseY - height - 4, 3, 5, steel);
    }

    /// <summary>Paints a steel pylon with two cross arms hung with insulator strings.</summary>
    public static void Pylon(FacadeContext f, int cx, int baseY, int height)
    {
        FacadeCanvas c = f.C;
        Color steel = new(0.44f, 0.48f, 0.54f);
        int baseHalf = Math.Max(8, height / 6);
        c.Line(cx - baseHalf, baseY, cx - 1, baseY - height, steel);
        c.Line(cx + baseHalf, baseY, cx + 1, baseY - height, steel.Shadowed(0.15f));
        c.Line(cx - baseHalf + 1, baseY, cx - 1, baseY - height + 1, steel);
        c.Line(cx + baseHalf - 1, baseY, cx + 1, baseY - height + 1, steel.Shadowed(0.15f));
        for (int i = 1; i < 5; i++)
        {
            int y = baseY - (i * height / 5);
            int half = (int)MathF.Round(Mathf.Lerp(baseHalf, 1f, i / 5f));
            c.Rect(cx - half, y, (half * 2) + 1, 1, steel.Shadowed(0.12f));
            int yn = baseY - ((i + 1) * height / 5);
            int halfN = (int)MathF.Round(Mathf.Lerp(baseHalf, 1f, (i + 1) / 5f));
            c.Line(cx - half, y, cx + halfN, yn, steel.Shadowed(0.2f));
            c.Line(cx + half, y, cx - halfN, yn, steel.Shadowed(0.2f));
        }

        foreach (int arm in new[] { height * 2 / 3, height - 3 })
        {
            int y = baseY - arm;
            int reach = 13 - (arm == height - 3 ? 4 : 0);
            c.Rect(cx - reach, y, (reach * 2) + 1, 2, steel.Lightened(0.05f));
            foreach (int side in new[] { -reach, reach })
            {
                Insulators(f, cx + side, y + 2, 3);
            }
        }
    }

    /// <summary>Paints a hanging string of ceramic insulator discs.</summary>
    public static void Insulators(FacadeContext f, int x, int y, int count)
    {
        FacadeCanvas c = f.C;
        Color disc = new(0.82f, 0.7f, 0.5f);
        c.Rect(x, y, 1, 1, Steel.Shadowed(0.3f));
        for (int i = 0; i < count; i++)
        {
            int dy = y + 1 + (i * 3);
            c.Rect(x - 2, dy, 5, 2, i % 2 == 0 ? disc : disc.Shadowed(0.18f));
            c.Rect(x - 2, dy, 5, 1, disc.Highlighted(0.2f));
            c.Rect(x, dy + 2, 1, 1, Steel.Shadowed(0.3f));
        }
    }

    /// <summary>Paints a sagging wire between two points.</summary>
    public static void Wire(FacadeContext f, int x0, int y0, int x1, int y1, int sag)
    {
        FacadeCanvas c = f.C;
        int steps = Math.Max(1, Math.Abs(x1 - x0));
        Color wire = new(0.2f, 0.2f, 0.24f);
        int lastX = x0;
        int lastY = y0;
        for (int i = 1; i <= steps; i++)
        {
            float t = i / (float)steps;
            int x = x0 + (int)MathF.Round((x1 - x0) * t);
            int y = y0 + (int)MathF.Round(((y1 - y0) * t) + (sag * 4f * t * (1f - t)));
            c.Line(lastX, lastY, x, y, wire);
            lastX = x;
            lastY = y;
        }
    }

    /// <summary>Paints stacked sandbags standing on a floor line, narrowing as the rows rise.</summary>
    public static void Sandbags(FacadeContext f, int x, int bottom, int width, int rows)
    {
        FacadeCanvas c = f.C;
        Color sand = new(0.68f, 0.6f, 0.42f);
        for (int row = 0; row < rows; row++)
        {
            int y = bottom - ((row + 1) * 6);
            int inset = row * 3;
            int offset = row % 2 == 0 ? 0 : 5;
            for (int px = x + inset - offset; px < x + width - inset; px += 10)
            {
                int bx = Math.Max(px, x + inset);
                int bw = Math.Min(10, x + width - inset - bx);
                if (bw < 4)
                {
                    continue;
                }

                Color tone = sand.Shadowed(((px / 10) + row) % 3 * 0.06f);
                c.Rect(bx, y - 1, bw, 7, f.Ink);
                c.Rect(bx + 1, y, bw - 2, 5, tone);
                c.Rect(bx + 1, y, bw - 2, 1, tone.Highlighted(0.25f));
                c.Rect(bx + 1, y + 4, bw - 2, 1, tone.Shadowed(0.25f));
                c.Rect(bx + (bw / 2), y + 1, 1, 3, tone.Shadowed(0.18f));
            }
        }
    }

    /// <summary>Paints posts carrying coiled barbed wire along a horizontal run.</summary>
    public static void BarbedWire(FacadeContext f, int x0, int x1, int y)
    {
        FacadeCanvas c = f.C;
        Color post = new(0.3f, 0.3f, 0.34f);
        Color wire = new(0.72f, 0.74f, 0.78f);
        for (int x = x0; x <= x1; x += 22)
        {
            c.Rect(x, y - 5, 2, 7, post);
            c.Line(x + 1, y - 5, x + 6, y - 9, post);
            c.Line(x, y - 5, x - 5, y - 9, post);
        }

        for (int x = x0 - 4; x <= x1 + 5; x++)
        {
            int wave = ((x / 2) % 2 == 0) ? 0 : 1;
            c.Set(x, y - 8 + wave, wire);
            c.Set(x, y - 4 + wave, wire.Shadowed(0.2f));
            if (x % 6 == 0)
            {
                c.Set(x, y - 9, wire.Highlighted(0.2f));
                c.Set(x, y - 7, wire.Highlighted(0.2f));
            }
        }
    }

    /// <summary>Paints a horizontal pipe with flange rings.</summary>
    public static void PipeH(FacadeContext f, int x, int y, int length, int thickness, Color color)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, length + 2, thickness + 2, f.Ink);
        c.Rect(x, y, length, thickness, color);
        c.Rect(x, y, length, 1, color.Highlighted(0.3f));
        c.Rect(x, y + thickness - 1, length, 1, color.Shadowed(0.3f));
        for (int px = x + 8; px < x + length - 3; px += 22)
        {
            c.Rect(px, y - 1, 2, thickness + 2, color.Shadowed(0.35f));
            c.Rect(px, y - 1, 1, thickness + 2, color.Shadowed(0.15f));
        }
    }

    /// <summary>Paints a vertical pipe with flange rings.</summary>
    public static void PipeV(FacadeContext f, int x, int y, int length, int thickness, Color color)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, thickness + 2, length + 2, f.Ink);
        c.Rect(x, y, thickness, length, color);
        c.Rect(x, y, 1, length, color.Highlighted(0.3f));
        c.Rect(x + thickness - 1, y, 1, length, color.Shadowed(0.3f));
        for (int py = y + 6; py < y + length - 3; py += 18)
        {
            c.Rect(x - 1, py, thickness + 2, 2, color.Shadowed(0.35f));
        }
    }

    /// <summary>Paints a red valve hand wheel on a stem.</summary>
    public static void Valve(FacadeContext f, int x, int y)
    {
        FacadeCanvas c = f.C;
        Color red = new(0.78f, 0.2f, 0.18f);
        c.Rect(x, y, 1, 4, Steel.Shadowed(0.2f));
        c.Rect(x - 3, y - 2, 7, 1, f.Ink);
        c.Rect(x - 3, y - 1, 7, 2, red);
        c.Rect(x - 2, y - 1, 5, 1, red.Highlighted(0.25f));
    }

    /// <summary>Paints yellow and black hazard stripes.</summary>
    public static void Hazard(FacadeContext f, int x, int y, int width, int height)
    {
        FacadeCanvas c = f.C;
        for (int px = 0; px < width; px++)
        {
            for (int py = 0; py < height; py++)
            {
                bool yellow = ((px + py) / 4) % 2 == 0;
                c.Set(x + px, y + py, yellow ? new Color(0.9f, 0.76f, 0.2f) : new Color(0.14f, 0.13f, 0.16f));
            }
        }
    }

    /// <summary>Paints a row of dark glass panes in a tall industrial window.</summary>
    public static void Pane(FacadeContext f, int x, int y, int w, int h, Ramp frame, bool arch = false)
        => FacadeOpenings.Window(f, x, y, w, h, frame, arch: arch, sill: false);

    /// <summary>Paints a bolted steel panel (a blast door leaf or hatch).</summary>
    public static void SteelPlate(FacadeContext f, int x, int y, int w, int h, Ramp r)
    {
        FacadeCanvas c = f.C;
        c.Rect(x - 1, y - 1, w + 2, h + 2, f.Ink);
        c.Rect(x, y, w, h, r.Base);
        c.Rect(x, y, w, 1, r.High);
        c.Rect(x, y, 1, h, r.Light);
        c.Rect(x + w - 1, y, 1, h, r.Shade);
        c.Rect(x, y + h - 1, w, 1, r.Shade);
        for (int px = x + 3; px < x + w - 2; px += 6)
        {
            c.Set(px, y + 2, r.Dark);
            c.Set(px, y + h - 3, r.Dark);
        }
    }
}
