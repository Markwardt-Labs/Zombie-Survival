namespace Markwardt.ZombieSurvival;

/// <summary>Paints the 64 x 230 dead end of a street: a pile of wrecked cars, barriers and debris.</summary>
internal static class BackdropEnds
{
    private static readonly Color[] CarPaints =
    [
        BackdropPalette.Hex(0x8a3434), BackdropPalette.Hex(0x3a5882), BackdropPalette.Hex(0x3e6e66), BackdropPalette.Hex(0xb28e3e),
        BackdropPalette.Hex(0xb4b4ac), BackdropPalette.Hex(0x6c7078), BackdropPalette.Hex(0x486a40), BackdropPalette.Hex(0x34303e),
    ];

    public static PixelCanvas End(int seed)
    {
        RandomNumberGenerator r = BackdropPalette.Random(seed, 67);
        PixelCanvas c = new(64, 230);
        Heap(c, r);
        FenceSheet(c, r);
        // A tilted stack of wrecked cars, back to front.
        Stack(c, r, 0, 16, 90, r.Randf() < 0.5f ? 72f : -72f, false);
        Stack(c, r, 1, 36, 124, -22f + r.RandiRange(-4, 4), false);
        Stack(c, r, 0, 31, 158, 5f + r.RandiRange(-3, 3), true);
        Stack(c, r, 1, 30, 186, -3f + r.RandiRange(-2, 2), false);
        TrafficSignal(c, r);
        Rubble(c, r, 190, 216);
        Shadow(c, 0, 224, 42, 5);
        Barrier(c, r, 0, 198, 40, 26, false);
        Barrier(c, r, 38, 206, 26, 22, true);
        Sawhorse(c, r, 42, 176);
        Tire(c, 3, 213, 13);
        Rubble(c, r, 222, 229);
        EdgeFade(c);
        return c;
    }

    private static void Stack(PixelCanvas c, RandomNumberGenerator r, int variant, int cx, int cy, float angle, bool flipped)
    {
        PixelCanvas car = Car(r, variant);
        if (flipped)
        {
            car = BackdropPaint.FlippedVertical(car);
        }

        car = BackdropPaint.Rotated(car, angle);
        car.Outline(BackdropPalette.Ink);
        // Dark contact shadow below the car so the layers separate.
        c.Ellipse(cx - (car.Width / 2) + 2, cy + (car.Height / 2) - 5, car.Width - 4, 8, BackdropPalette.Ink.WithAlpha(0.45f));
        c.Blit(car, cx - (car.Width / 2), cy - (car.Height / 2));
    }

    private static void Heap(PixelCanvas c, RandomNumberGenerator r)
    {
        // A solid mound of rubble behind everything, taller at the left edge and ragged on its right.
        List<Vector2I> mound =
        [
            new(0, 40), new(7, 34), new(13, 41), new(21, 30), new(29, 44), new(35, 58), new(42, 66), new(46, 84), new(53, 98),
            new(57, 112), new(64, 126), new(64, 229), new(0, 229),
        ];
        c.Polygon(mound, BackdropPalette.Hex(0x34323c));
        c.Speckle(0, 28, 64, 202, BackdropPalette.Hex(0x34323c), r.RandiRange(0, 99999), 0.3f, 0.16f);
        for (int i = 0; i < 26; i++)
        {
            int x = r.RandiRange(0, 56);
            int y = r.RandiRange(40, 225);
            if (c.Get(x + 2, y + 2).A < 0.5f)
            {
                continue;
            }

            int w = r.RandiRange(4, 11);
            int h = r.RandiRange(3, 7);
            int kind = r.RandiRange(0, 3);
            BackdropRamp ramp = kind == 0 ? BackdropPalette.Concrete : kind == 1 ? BackdropPalette.ConcreteDark : kind == 2 ? BackdropPalette.BrickFace : BackdropPalette.Iron;
            c.Rect(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
            BackdropPaint.Slab(c, x, y, w, h, ramp);
        }

        // Rebar and a beam poking out of the top.
        BackdropPaint.Stroke(c, 24, 46, 20, 18, 2, BackdropPalette.Rust);
        BackdropPaint.Stroke(c, 12, 44, 5, 26, 2, BackdropPalette.Rust);
        BackdropPaint.Stroke(c, 28, 48, 33, 36, 1, BackdropPalette.Iron);
        c.Outline(BackdropPalette.Ink);
    }

    private static void Shadow(PixelCanvas c, int x, int y, int w, int h)
    {
        c.Ellipse(x, y, w, h, BackdropPalette.Ink.WithAlpha(0.5f));
        c.Ellipse(x + 2, y + 1, w - 4, h - 2, BackdropPalette.Ink.WithAlpha(0.35f));
    }

    private static PixelCanvas Car(RandomNumberGenerator r, int variant)
    {
        PixelCanvas c = new(52, 24);
        Color paintColor = BackdropPalette.Pick(r, CarPaints);
        BackdropRamp paint = BackdropRamp.Of(paintColor);
        List<Vector2I> body =
        [
            new(1, 13), new(3, 9), new(14, 8), new(19, 2), new(37, 2), new(43, 8), new(49, 9), new(51, 13), new(51, 18), new(1, 18),
        ];
        c.Polygon(body, paint.Mid);
        c.Rect(4, 9, 44, 1, paint.Light);
        c.Rect(2, 12, 49, 1, paint.Light);
        c.Rect(2, 16, 49, 3, paint.Dark);
        c.Rect(2, 18, 49, 1, paint.Deep);
        // Roof and glass.
        List<Vector2I> glass = [new(20, 3), new(36, 3), new(41, 8), new(16, 8)];
        c.Polygon(glass, BackdropPalette.GlassDark.Highlighted(0.1f));
        c.Line(21, 7, 25, 3, BackdropPalette.Moon.Shadowed(0.2f));
        c.Line(26, 7, 29, 4, BackdropPalette.Moon.Shadowed(0.4f));
        c.Rect(28, 3, 2, 6, paint.Dark);
        c.Rect(19, 2, 18, 1, paint.Light);
        // Doors, handles and lights.
        c.Rect(28, 10, 1, 7, paint.Deep);
        c.Rect(14, 10, 1, 7, paint.Deep);
        c.Rect(24, 11, 3, 1, BackdropPalette.Steel.Mid);
        c.Rect(47, 12, 3, 3, BackdropPalette.Glow.Shadowed(0.2f));
        c.Rect(1, 12, 2, 3, BackdropPalette.RedLight);
        // Crumpled front: a jagged bite out of the hood and dents.
        List<Vector2I> bite = [new(40, 9), new(45, 11), new(43, 12), new(48, 14), new(44, 15), new(46, 18), new(40, 18)];
        c.Polygon(bite, paint.Deep);
        c.Line(40, 9, 45, 11, paint.Light);
        c.Line(43, 12, 48, 14, paint.Dark);
        BackdropPaint.Blotch(c, 10 + (variant * 12), 14, 5, 2, paint.Deep, r, 1f);
        BackdropPaint.Blotch(c, 34, 13, 4, 2, BackdropPalette.Rust.Mid, r, 1.2f);
        // Cracks in the glass.
        BackdropPaint.Crack(c, 30, 4, 8, BackdropPalette.Moon.Shadowed(0.6f), r, -1, 1);
        // Wheels: one flat, one missing.
        PaintWheel(c, 6, 14, true);
        if (variant == 0)
        {
            c.Ellipse(36, 17, 9, 4, BackdropPalette.Rubber);
            c.Rect(38, 17, 5, 1, BackdropPalette.Iron.Mid);
        }
        else
        {
            PaintWheel(c, 36, 14, false);
        }

        c.Outline(BackdropPalette.Ink);
        return c;
    }

    private static void PaintWheel(PixelCanvas c, int x, int y, bool flat)
    {
        int h = flat ? 6 : 9;
        int yy = flat ? y + 3 : y;
        c.Ellipse(x, yy, 9, h, BackdropPalette.Rubber);
        c.Ellipse(x + 2, yy + (flat ? 1 : 2), 5, flat ? 3 : 5, BackdropPalette.Steel.Dark);
        c.Set(x + 4, yy + (flat ? 2 : 4), BackdropPalette.Iron.Deep);
        c.Set(x + 1, yy + 1, BackdropPalette.Iron.Light);
    }

    private static void FenceSheet(PixelCanvas c, RandomNumberGenerator r)
    {
        // A collapsed chain-link panel slumped over the top of the heap, see-through above it.
        BackdropRamp iron = BackdropPalette.Iron;
        List<Vector2I> sheet = [new(6, 52), new(40, 46), new(50, 66), new(54, 96), new(30, 104), new(4, 92)];
        PixelCanvas shape = new(64, 230);
        shape.Polygon(sheet, BackdropPalette.Ink);
        for (int y = 40; y < 110; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                if (shape.Get(x, y).A < 0.5f)
                {
                    continue;
                }

                bool a = ((x - y + 1000) & 3) == 0;
                bool b = ((x + y + 1000) & 3) == 0;
                if (a || b)
                {
                    c.Set(x, y, BackdropPalette.Hex(0x0e0e14).WithAlpha(0.9f));
                    if (a)
                    {
                        c.Set(x + 1, y, BackdropPalette.Steel.Light.WithAlpha(0.6f));
                    }
                }
            }
        }

        BackdropPaint.Stroke(c, 6, 52, 40, 46, 3, iron);
        BackdropPaint.Stroke(c, 40, 46, 50, 66, 2, iron);
        BackdropPaint.Stroke(c, 7, 48, 3, 112, 4, iron);
        BackdropPaint.Stroke(c, 41, 40, 46, 60, 3, iron);
        c.Set(7, 48, BackdropPalette.Steel.Glint);
        c.Set(41, 41, BackdropPalette.Steel.Glint);
        for (int i = 0; i < 5; i++)
        {
            int x = 10 + (i * 9);
            c.Line(x, 100, x + r.RandiRange(-2, 2), 104 + r.RandiRange(0, 3), BackdropPalette.Iron.Mid);
        }
    }

    private static void TrafficSignal(PixelCanvas c, RandomNumberGenerator r)
    {
        // A signal head dangling from a bent pole that sticks out of the pile, red lamp still lit.
        BackdropRamp pole = BackdropRamp.Of(BackdropPalette.Hex(0x4a4c5c));
        BackdropPaint.Stroke(c, 52, 130, 54, 84, 3, pole);
        BackdropPaint.Stroke(c, 54, 84, 46, 70, 3, pole);
        BackdropPaint.Stroke(c, 46, 70, 38, 72, 2, pole);
        c.Rect(33, 72, 10, 17, BackdropPalette.Ink);
        BackdropPaint.Slab(c, 34, 73, 8, 15, BackdropPalette.IronDark);
        c.Ellipse(35, 74, 6, 4, BackdropPalette.RedLight);
        c.Set(36, 75, BackdropPalette.Hex(0xff9a8a));
        c.Ellipse(35, 79, 6, 3, BackdropPalette.Hex(0x4a3a14));
        c.Ellipse(35, 83, 6, 3, BackdropPalette.Hex(0x1a3a24));
        BackdropPaint.Halo(c, 38, 76, 13, 11, BackdropPalette.RedLight, 0.7f);
        _ = r;
    }

    private static void Barrier(PixelCanvas c, RandomNumberGenerator r, int x, int y, int w, int h, bool tilted)
    {
        PixelCanvas b = new(w, h);
        BackdropRamp con = BackdropPalette.Concrete;
        List<Vector2I> shape = [new(0, 4), new(2, 0), new(w - 3, 0), new(w - 1, 4), new(w - 1, h - 1), new(0, h - 1)];
        b.Polygon(shape, con.Mid);
        b.Rect(2, 0, w - 5, 1, con.Glint);
        b.Rect(1, 1, w - 3, 1, con.Light);
        b.Rect(1, 1, 1, h - 2, con.Light);
        b.Rect(w - 3, 4, 2, h - 5, con.Dark);
        b.Rect(0, h - 4, w, 4, con.Dark);
        b.Rect(0, h - 1, w, 1, con.Deep);
        // Warning stripes across the upper band.
        int bandTop = 5;
        int bandHeight = 7;
        for (int py = bandTop; py < bandTop + bandHeight; py++)
        {
            for (int px = 2; px < w - 3; px++)
            {
                bool yellow = (((px + py) / 4) & 1) == 0;
                Color color = yellow ? BackdropPalette.Hazard.Mid : BackdropPalette.Soot;
                if (py == bandTop)
                {
                    color = color.Highlighted(0.15f);
                }

                b.Put(px, py, color);
            }
        }

        // Cracks, chipped corner, spalling and a rebar stub.
        BackdropPaint.Crack(b, r.RandiRange(6, w - 8), 13, r.RandiRange(8, 11), BackdropPalette.Soot, r, r.Randf() < 0.5f ? 1 : -1, 1);
        BackdropPaint.Blotch(b, r.RandiRange(6, w - 6), h - 5, 5, 3, BackdropPalette.Soot.WithAlpha(0.5f), r, 1.2f);
        b.Rect(w - 6, 13, 4, 3, BackdropPalette.Iron.Deep);
        b.Rect(w - 6, 13, 4, 1, BackdropPalette.Rust.Mid);
        b.Rect(4, 13, 1, 1, BackdropPalette.Steel.Glint);
        PixelCanvas shown = tilted ? BackdropPaint.Rotated(b, -13f) : b;
        shown.Outline(BackdropPalette.Ink);
        c.Blit(shown, x, y - (tilted ? 4 : 0));
    }

    private static void Sawhorse(PixelCanvas c, RandomNumberGenerator r, int x, int y)
    {
        // A striped road barricade with two amber lamps, standing in front of the pile.
        BackdropRamp wood = BackdropPalette.WoodGrey;
        int baseY = 228;
        for (int i = 0; i < 2; i++)
        {
            int lx = x + 3 + (i * 14);
            BackdropPaint.Stroke(c, lx, y + 20, lx - 2, baseY, 2, BackdropPalette.Iron);
            BackdropPaint.Stroke(c, lx + 3, y + 20, lx + 6, baseY, 2, BackdropPalette.Iron);
            c.Set(lx - 2, baseY, BackdropPalette.Soot);
            c.Set(lx + 6, baseY, BackdropPalette.Soot);
        }

        for (int row = 0; row < 2; row++)
        {
            int by = y + 20 + (row * 7);
            for (int px = x; px < x + 24; px++)
            {
                for (int py = by; py < by + 5; py++)
                {
                    bool yellow = (((px + (row * 3) - x) / 3) & 1) == 0;
                    Color color = yellow ? BackdropPalette.Hazard.Mid : BackdropPalette.Soot;
                    if (py == by)
                    {
                        color = color.Highlighted(0.15f);
                    }
                    else if (py == by + 4)
                    {
                        color = color.Shadowed(0.3f);
                    }

                    c.Put(px, py, color);
                }
            }

            c.Frame(x - 1, by - 1, 26, 7, BackdropPalette.Ink);
        }

        for (int i = 0; i < 2; i++)
        {
            int lx = x + 2 + (i * 16);
            BackdropPaint.Halo(c, lx + 2, y + 15, 9, 8, BackdropPalette.GlowWarm, 0.9f);
            c.Rect(lx - 1, y + 14, 6, 6, BackdropPalette.Ink);
            c.Rect(lx, y + 15, 4, 4, BackdropPalette.GlowWarm);
            c.Rect(lx + 1, y + 16, 2, 2, BackdropPalette.Hex(0xfff0b0));
        }

        _ = wood;
        _ = r;
    }

    private static void Tire(PixelCanvas c, int x, int y, int size)
    {
        c.Ellipse(x - 1, y - 1, size + 2, size - 3, BackdropPalette.Ink);
        c.Ellipse(x, y, size, size - 5, BackdropPalette.Hex(0x2e2e36));
        c.Ellipse(x + 3, y + 2, size - 6, size - 10, BackdropPalette.Ink);
        c.Rect(x + 1, y + 1, size - 4, 1, BackdropPalette.Hex(0x4a4a56));
        c.Set(x + 2, y + 2, BackdropPalette.Hex(0x5a5a68));
    }

    private static void Rubble(PixelCanvas c, RandomNumberGenerator r, int top, int bottom)
    {
        for (int i = 0; i < 16; i++)
        {
            int x = r.RandiRange(0, 62);
            int y = r.RandiRange(top, bottom);
            int w = r.RandiRange(2, 6);
            int h = r.RandiRange(1, 3);
            int kind = r.RandiRange(0, 4);
            Color color = kind switch
            {
                0 => BackdropPalette.Concrete.Mid,
                1 => BackdropPalette.Concrete.Dark,
                2 => BackdropPalette.BrickFace.Dark,
                3 => BackdropPalette.Hex(0x3a3a44),
                _ => BackdropPalette.Rust.Dark,
            };
            c.Rect(x - 1, y - 1, w + 2, h + 2, BackdropPalette.Ink);
            c.Rect(x, y, w, h, color);
            c.Rect(x, y, w, 1, color.Highlighted(0.25f));
        }

        // A few twisted rebar and glass glints.
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(4, 56);
            int y = r.RandiRange(top, bottom);
            c.Line(x, y, x + r.RandiRange(3, 7), y - r.RandiRange(1, 4), BackdropPalette.Rust.Mid);
            c.Set(x, y, BackdropPalette.Rust.Light);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Set(r.RandiRange(2, 61), r.RandiRange(top, bottom), BackdropPalette.Moon);
        }
    }

    private static void EdgeFade(PixelCanvas c)
    {
        // Darken the lowest rows so the pile settles into the ground.
        for (int y = 224; y < 230; y++)
        {
            float t = (y - 223) / 7f;
            for (int x = 0; x < 64; x++)
            {
                Color color = c.Get(x, y);
                if (color.A > 0.5f)
                {
                    c.Put(x, y, color.Mixed(BackdropPalette.Asphalt, t * 0.45f));
                }
            }
        }
    }
}
