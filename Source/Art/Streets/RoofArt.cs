namespace Markwardt.ZombieSurvival;

/// <summary>Paints the fixed pieces of a roof: the surface tiles, the parapet, the stair hut and the steel ladders. Everything is generated at run time and deterministic for its style.</summary>
public static class RoofArt
{
    /// <summary>The number of surface styles: tar paper, gravel and bare concrete.</summary>
    public static readonly int SurfaceStyles = 3;

    /// <summary>The size of the stair hut sprite.</summary>
    public static readonly Vector2I HutSize = new(120, 112);

    /// <summary>The height of a ladder against a facade.</summary>
    public static readonly int FacadeLadderHeight = 104;

    /// <summary>Paints a 48 by 48 tile of the roof surface of a style.</summary>
    public static PixelCanvas Surface(int style)
    {
        style = ((style % SurfaceStyles) + SurfaceStyles) % SurfaceStyles;
        RandomNumberGenerator random = StreetPalette.Random(4100 + style);
        PixelCanvas c = new(48, 48);
        Color[] tones = style switch
        {
            0 => [StreetPalette.Hex(0x3c3e46), StreetPalette.Hex(0x42444c), StreetPalette.Hex(0x373a42), StreetPalette.Hex(0x4a4c54)],
            1 => [StreetPalette.Hex(0x6a665e), StreetPalette.Hex(0x756f66), StreetPalette.Hex(0x5e5a54), StreetPalette.Hex(0x827b70)],
            _ => [StreetPalette.Hex(0x7c7c80), StreetPalette.Hex(0x84848a), StreetPalette.Hex(0x727276), StreetPalette.Hex(0x8c8c90)],
        };
        for (int y = 0; y < 48; y++)
        {
            for (int x = 0; x < 48; x++)
            {
                float roll = random.Randf();
                c.Set(x, y, roll < 0.5f ? tones[0] : roll < 0.78f ? tones[1] : roll < 0.94f ? tones[2] : tones[3]);
            }
        }

        if (style == 0)
        {
            // Seams of the rolled tar paper and a few tar patches.
            for (int y = 0; y < 48; y++)
            {
                c.Set(23, y, StreetPalette.Hex(0x2a2c32));
                c.Set(24, y, StreetPalette.Hex(0x50525c));
            }

            for (int i = 0; i < 3; i++)
            {
                c.Rect(random.RandiRange(0, 36), random.RandiRange(0, 40), random.RandiRange(6, 11), random.RandiRange(3, 6), StreetPalette.Hex(0x2e3036));
            }
        }
        else if (style == 1)
        {
            for (int i = 0; i < 70; i++)
            {
                c.Set(random.RandiRange(0, 47), random.RandiRange(0, 47), random.Randf() < 0.5f ? StreetPalette.Hex(0xa09888) : StreetPalette.Hex(0x4a463e));
            }
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                int cx = random.RandiRange(4, 43);
                int cy = random.RandiRange(4, 43);
                StreetPaint.Crack(c, cx, cy, random.RandiRange(8, 16), StreetPalette.Hex(0x4c4c52), random, random.Randf() < 0.5f ? 1 : -1, 1);
            }

            for (int x = 0; x < 48; x++)
            {
                c.Set(x, 0, StreetPalette.Hex(0x66666c));
            }

            for (int y = 0; y < 48; y++)
            {
                c.Set(0, y, StreetPalette.Hex(0x66666c));
            }
        }

        return c;
    }

    /// <summary>Paints a 32 by 32 tile of a low parapet: its coping on top and the wall face below.</summary>
    public static PixelCanvas Parapet(int style)
    {
        style = ((style % SurfaceStyles) + SurfaceStyles) % SurfaceStyles;
        RandomNumberGenerator random = StreetPalette.Random(4200 + style);
        PixelCanvas c = new(32, 32);
        StreetRamp wall = style switch { 0 => StreetPalette.Brick, 1 => StreetRamp.Hex(0x7a7468), _ => StreetPalette.Concrete };
        c.Rect(0, 0, 32, 32, wall.Mid);
        for (int y = 6; y < 32; y += 4)
        {
            c.Rect(0, y, 32, 1, wall.Dark);
            int offset = (y / 4 % 2) * 8;
            for (int x = offset; x < 32; x += 16)
            {
                c.Rect(x, y + 1, 1, 3, wall.Dark);
            }
        }

        for (int i = 0; i < 26; i++)
        {
            c.Set(random.RandiRange(0, 31), random.RandiRange(7, 31), random.Randf() < 0.5f ? wall.Light : wall.Deep);
        }

        c.Rect(0, 0, 32, 5, StreetPalette.Concrete.Light);
        c.Rect(0, 0, 32, 1, StreetPalette.Concrete.Glint);
        c.Rect(0, 4, 32, 2, StreetPalette.Concrete.Dark);
        c.Rect(0, 6, 32, 2, new Color(0f, 0f, 0f, 0.22f));
        return c;
    }

    /// <summary>Paints the stair hut that stands at the back of a roof: a concrete box with a flat lid, a vent and a lamp. The stairwell opening is drawn over its middle.</summary>
    public static PixelCanvas Hut(int style)
    {
        style = ((style % SurfaceStyles) + SurfaceStyles) % SurfaceStyles;
        RandomNumberGenerator random = StreetPalette.Random(4300 + style);
        PixelCanvas c = new(HutSize.X, HutSize.Y);
        StreetRamp wall = style switch { 0 => StreetRamp.Hex(0x8a8478), 1 => StreetPalette.Concrete, _ => StreetRamp.Hex(0x7a6a5e) };
        int w = c.Width;
        int h = c.Height;
        StreetPaint.Slab(c, 2, 24, w - 4, h - 24, wall);
        for (int i = 0; i < 90; i++)
        {
            c.Set(random.RandiRange(4, w - 5), random.RandiRange(28, h - 3), random.Randf() < 0.5f ? wall.Light : wall.Dark);
        }

        // Lid with an overhang, a rim of tar and shadow under it.
        StreetPaint.Slab(c, 0, 14, w, 10, StreetPalette.Concrete);
        c.Rect(0, 22, w, 2, StreetPalette.Concrete.Deep);
        c.Rect(2, 24, w - 4, 4, new Color(0f, 0f, 0f, 0.3f));
        StreetPaint.Slab(c, 4, 10, w - 8, 5, StreetPalette.IronDark);

        // A vent pipe and an old lamp on the lid.
        StreetPaint.Cyl(c, w - 24, 0, 8, 12, StreetPalette.Steel);
        StreetPaint.Slab(c, w - 26, 0, 12, 3, StreetPalette.Iron);
        c.Rect(18, 4, 2, 7, StreetPalette.Iron.Dark);
        c.Rect(16, 2, 6, 3, StreetPalette.Glow);
        c.Rect(0, h - 3, w, 3, StreetPalette.Concrete.Dark);
        // Rain has run grime down from the lid, and a survivor has chalked a tally by the corner.
        for (int i = 0; i < 14; i++)
        {
            c.Rect(random.RandiRange(5, w - 7), 28, random.RandiRange(1, 2), random.RandiRange(6, 30), StreetPalette.Soot.WithAlpha(0.22f));
        }

        for (int i = 0; i < 4; i++)
        {
            c.Rect(8 + (i * 3), h - 26, 1, 8, StreetPalette.Concrete.Glint);
        }

        c.Line(6, h - 20, 20, h - 25, StreetPalette.Concrete.Glint);
        c.Outline(StreetPalette.Outline);
        return c;
    }

    /// <summary>Paints a steel ladder of a height with its rails bolted to a wall by brackets, 22 pixels wide. A ladder of the front of a roof hangs from a parapet and sticks up above it.</summary>
    public static PixelCanvas Ladder(int height, bool above)
    {
        PixelCanvas c = new(22, height);
        StreetRamp steel = StreetPalette.Steel;
        int top = above ? 0 : 2;
        for (int y = top; y < height - 1; y++)
        {
            c.Set(4, y, steel.Light);
            c.Set(5, y, steel.Mid);
            c.Set(16, y, steel.Mid);
            c.Set(17, y, steel.Dark);
        }

        for (int y = top + 6; y < height - 3; y += 8)
        {
            c.Rect(5, y, 12, 2, steel.Mid);
            c.Rect(5, y, 12, 1, steel.Glint);
        }

        // Brackets into the wall and a rust streak below each.
        for (int y = top + 12; y < height - 6; y += 28)
        {
            c.Rect(2, y, 4, 3, StreetPalette.Iron.Dark);
            c.Rect(16, y, 4, 3, StreetPalette.Iron.Dark);
            c.Rect(3, y + 3, 1, 5, StreetPalette.RustDeep.Mid);
            c.Rect(18, y + 3, 1, 4, StreetPalette.RustDeep.Mid);
        }

        c.Rect(3, top, 4, 2, steel.Glint);
        c.Rect(15, top, 4, 2, steel.Light);
        c.Outline(StreetPalette.Outline);
        return c;
    }

    /// <summary>Paints the 34 by 96 ladder on the back of a building as seen from the street above: two rails with rungs, the hoops of a safety cage and a striped foot.</summary>
    public static PixelCanvas BackLadder()
    {
        PixelCanvas c = new(34, 96);
        StreetRamp steel = StreetPalette.Steel;
        c.Rect(10, 4, 2, 88, steel.Light);
        c.Rect(22, 4, 2, 88, steel.Mid);
        for (int y = 12; y < 86; y += 8)
        {
            c.Rect(12, y, 10, 2, steel.Mid);
            c.Rect(12, y, 10, 1, steel.Glint);
        }

        // The hoops of the cage ring the climber, joined by straps, from head height up.
        for (int y = 6; y <= 54; y += 16)
        {
            c.Line(3, y, 8, y + 5, steel.Mid);
            c.Rect(8, y + 5, 18, 2, steel.Mid);
            c.Rect(8, y + 5, 18, 1, steel.Light);
            c.Line(26, y + 5, 30, y, steel.Dark);
        }

        c.Rect(3, 6, 1, 49, steel.Mid);
        c.Rect(30, 6, 1, 49, steel.Dark);
        c.Rect(10, 2, 3, 2, steel.Glint);
        c.Rect(21, 2, 3, 2, steel.Light);

        // A striped foot plate marks where it can be climbed from.
        for (int x = 6; x < 28; x++)
        {
            c.Rect(x, 91, 1, 4, ((x / 3) % 2) == 0 ? StreetPalette.Hex(0xc8a830) : StreetPalette.Hex(0x24242a));
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }

    /// <summary>Paints the 30 by 52 top of a back ladder: the handrails hooked over a parapet and the first rungs going down the other side.</summary>
    public static PixelCanvas LadderOverParapet()
    {
        PixelCanvas c = new(30, 52);
        StreetRamp steel = StreetPalette.Steel;
        foreach ((int rail, int hook) in new[] { (8, 3), (20, 25) })
        {
            c.Rect(rail, 6, 2, 45, steel.Mid);
            c.Rect(rail, 6, 1, 45, steel.Light);
            c.Rect(Math.Min(rail, hook), 3, Math.Abs(rail - hook) + 2, 2, steel.Light);
            c.Rect(hook, 5, 2, 12, steel.Mid);
        }

        for (int y = 22; y < 50; y += 8)
        {
            c.Rect(10, y, 10, 2, steel.Mid);
            c.Rect(10, y, 10, 1, steel.Glint);
        }

        c.Outline(StreetPalette.Outline);
        return c;
    }
}
