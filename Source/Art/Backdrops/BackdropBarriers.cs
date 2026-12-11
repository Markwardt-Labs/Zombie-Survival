namespace Markwardt.ZombieSurvival;

/// <summary>Paints the barriers of the districts along the bottom edge of the street, one 32 pixel piece at a time. All stay open enough to see who walks behind them.</summary>
internal static partial class BackdropFences
{
    private static readonly BackdropRamp paint = BackdropRamp.Hex(0x8c8980);
    private static readonly BackdropRamp galvanized = BackdropRamp.Hex(0x8a8e98);
    private static readonly BackdropRamp orange = BackdropRamp.Hex(0xaa561e);
    private static readonly BackdropRamp safetyYellow = BackdropRamp.Hex(0xa28428);
    private static readonly BackdropRamp stone = BackdropRamp.Hex(0x6c6a70);
    private static readonly BackdropRamp timber = BackdropRamp.Hex(0x6a5038);
    private static readonly BackdropRamp rope = BackdropRamp.Hex(0xa88c5c);
    private static readonly BackdropRamp leaf = BackdropRamp.Hex(0x45682f);
    private static readonly BackdropRamp sack = BackdropRamp.Hex(0x8a7c58);

    public static PixelCanvas Tile(BarrierStyle style, int variant, bool post)
    {
        RandomNumberGenerator r = BackdropPalette.Random((((int)style) * 97) + variant, 37);
        PixelCanvas c = new(32, height);
        int detail = variant - StreetBarrierPlan.PlainVariants;
        switch (style)
        {
            case BarrierStyle.ChainLink:
                ChainLink(c, r, variant, detail, post);
                break;
            case BarrierStyle.Picket:
                Picket(c, r, variant, detail, post);
                break;
            case BarrierStyle.SplitRail:
                SplitRail(c, r, variant, detail, post);
                break;
            case BarrierStyle.IronRailing:
                IronRailing(c, r, detail, post);
                break;
            case BarrierStyle.GuardRail:
                GuardRail(c, r, variant, detail, post);
                break;
            case BarrierStyle.CrowdBarrier:
                CrowdBarrier(c, r, detail);
                break;
            case BarrierStyle.SafetyNet:
                SafetyNet(c, r, variant, detail, post);
                break;
            case BarrierStyle.RazorWire:
                RazorWire(c, r, variant, detail, post);
                break;
            case BarrierStyle.PipeRail:
                PipeRail(c, r, variant, detail, post);
                break;
            default:
                MooringRope(c, r, variant, detail, post);
                break;
        }

        Ground(c, 0, 32);
        return c;
    }

    private static void ChainLink(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        Mesh(c, 0, 32, 10, detail == 1);
        Rail(c, 0, 32);
        Wire(c, 0, 32);
        if (variant == 1)
        {
            for (int i = 0; i < 6; i++)
            {
                c.Set(r.RandiRange(2, 29), r.RandiRange(12, 38), BackdropPalette.Rust.Mid);
            }
        }

        if (post)
        {
            Post(c, 1, 4);
        }

        switch (detail)
        {
            case 0:
                Paper(c, r, 11, 18, 8, 9);
                break;
            case 1:
                // Cut strands curl back from the hole.
                c.Line(10, 22, 13, 25, galvanized.Glint);
                c.Line(23, 21, 20, 25, galvanized.Light);
                c.Line(16, 33, 18, 30, galvanized.Light);
                break;
            case 2:
                Bag(c, 13, 29);
                Leaves(c, r, 8, 28, 37, 41, 7);
                break;
            case 3:
                Tape(c, 9, 17, 14, r.Randf() < 0.5f);
                break;
            case 4:
                // A rag knotted to the wire as a marker.
                Rag(c, 15, 16, BackdropRamp.Hex(0x9a3430));
                break;
        }

        Leaves(c, r, 5, 29, 40, 41, 1);
    }

    private static void Picket(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        foreach (int rail in new[] { 25, 36 })
        {
            c.Rect(0, rail - 1, 32, 1, BackdropPalette.Ink);
            c.Rect(0, rail, 32, 1, paint.Mid);
            c.Rect(0, rail + 1, 32, 1, paint.Dark);
            c.Rect(0, rail + 2, 32, 1, BackdropPalette.Ink.WithAlpha(0.8f));
        }

        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 8);
            if (detail == 0 && i == 2)
            {
                continue;
            }

            if (detail == 1 && i == 1)
            {
                // Snapped off, the stump left standing and the top hanging askew.
                Slat(c, x, 33, 9, false);
                BackdropPaint.Stroke(c, x + 3, 33, x + 8, 22, 3, paint);
                continue;
            }

            Slat(c, x, 18 + (variant == 1 && i == 3 ? 1 : 0), 24 - (variant == 1 && i == 3 ? 1 : 0), true);
            if (r.Randf() < 0.7f)
            {
                // Paint worn down to the grey wood.
                c.Rect(x + r.RandiRange(0, 1), r.RandiRange(22, 38), 1, r.RandiRange(2, 4), BackdropPalette.WoodGrey.Mid);
            }
        }

        if (post)
        {
            c.Rect(0, 13, 7, 31, BackdropPalette.Ink);
            BackdropPaint.Slab(c, 1, 15, 5, 28, paint);
            c.Rect(0, 12, 7, 2, BackdropPalette.Ink);
            c.Rect(1, 13, 5, 1, paint.Glint);
            c.Rect(4, 16, 1, 26, paint.Dark);
        }

        switch (detail)
        {
            case 2:
                Tuft(c, r, 8, 42, BackdropRamp.Hex(0xc84a52));
                Tuft(c, r, 22, 43, BackdropRamp.Hex(0xd8b840));
                break;
            case 3:
                Ivy(c, r, 18, 20);
                break;
            case 4:
                Rag(c, 18, 24, BackdropRamp.Hex(0x3a62a0));
                break;
        }

        Leaves(c, r, 1, 30, 40, 42, variant == 2 ? 6 : 2);
    }

    private static void Slat(PixelCanvas c, int x, int top, int length, bool pointed)
    {
        c.Rect(x - 1, top, 5, length + 1, BackdropPalette.Ink);
        c.Rect(x, top + 1, 3, length - 1, paint.Mid);
        c.Rect(x, top + 1, 1, length - 1, paint.Light);
        c.Rect(x + 2, top + 1, 1, length - 1, paint.Dark);
        if (pointed)
        {
            c.Rect(x, top - 1, 3, 2, BackdropPalette.Ink);
            c.Set(x + 1, top - 2, BackdropPalette.Ink);
            c.Set(x + 1, top - 1, paint.Light);
            c.Rect(x, top, 3, 1, paint.Light);
        }
        else
        {
            c.Set(x + 1, top, paint.Mid);
        }
    }

    private static void SplitRail(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        TimberRail(c, r, 22, variant);
        if (detail == 0)
        {
            // The lower rail has slipped from its notch.
            BackdropPaint.Stroke(c, 3, 32, 29, 40, 4, timber);
        }
        else
        {
            TimberRail(c, r, 33, variant + 1);
        }

        if (post)
        {
            c.Rect(0, 14, 7, 30, BackdropPalette.Ink);
            BackdropPaint.Cyl(c, 1, 16, 5, 27, timber);
            c.Rect(1, 15, 5, 2, rope.Mid.Shadowed(0.3f));
            c.Set(2, 15, rope.Light);
            c.Rect(3, 20, 1, 9, timber.Deep);
        }

        switch (detail)
        {
            case 1:
                Tuft(c, r, 14, 43, leaf);
                Tuft(c, r, 21, 43, leaf);
                break;
            case 2:
                Rag(c, 17, 24, BackdropRamp.Hex(0x8a7a64));
                break;
            case 3:
                Ivy(c, r, 12, 22);
                break;
            case 4:
                // A work glove left on the rail.
                c.Rect(15, 17, 7, 6, BackdropPalette.Ink);
                c.Rect(16, 18, 5, 4, safetyYellow.Mid);
                c.Rect(16, 18, 5, 1, safetyYellow.Light);
                c.Set(18, 21, safetyYellow.Deep);
                c.Set(20, 21, safetyYellow.Deep);
                break;
        }

        Leaves(c, r, 1, 30, 40, 42, 3);
    }

    private static void TimberRail(PixelCanvas c, RandomNumberGenerator r, int y, int variant)
    {
        c.Rect(0, y - 1, 32, 6, BackdropPalette.Ink);
        BackdropPaint.HCyl(c, 0, y, 32, 4, timber);
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(2, 24);
            c.Rect(x, y + 1 + (i % 2), r.RandiRange(3, 6), 1, timber.Deep);
        }

        // A knot, and on some rails a split end.
        c.Set(9 + (variant * 5), y + 2, BackdropPalette.Ink);
        c.Set(10 + (variant * 5), y + 1, timber.Glint);
    }

    private static void IronRailing(PixelCanvas c, RandomNumberGenerator r, int detail, bool post)
    {
        BackdropRamp iron = BackdropPalette.IronDark;
        foreach (int rail in new[] { 17, 34 })
        {
            c.Rect(0, rail - 1, 32, 1, BackdropPalette.Ink);
            c.Rect(0, rail, 32, 1, iron.Glint);
            c.Rect(0, rail + 1, 32, 1, iron.Dark);
        }

        for (int i = 0; i < 5; i++)
        {
            int x = 3 + (i * 6) + (i == 4 ? 1 : 0);
            if (detail == 1 && i == 2)
            {
                // One bar is gone, its stubs left on the rails.
                c.Rect(x, 19, 2, 3, iron.Mid);
                c.Rect(x, 31, 2, 3, iron.Mid);
                continue;
            }

            if (detail == 0 && i == 2)
            {
                c.Line(x, 13, x, 18, iron.Light);
                c.Line(x, 18, x + 4, 26, iron.Light);
                c.Line(x + 4, 26, x, 37, iron.Light);
                c.Line(x + 1, 18, x + 5, 26, BackdropPalette.Ink);
                c.Line(x + 5, 26, x + 1, 37, BackdropPalette.Ink);
                continue;
            }

            c.Rect(x, 13, 1, 25, iron.Glint);
            c.Rect(x + 1, 13, 1, 25, iron.Deep);
            // Spear tip.
            c.Set(x, 9, BackdropPalette.Ink);
            c.Set(x, 10, iron.Glint);
            c.Rect(x - 1, 11, 3, 1, iron.Light);
            c.Set(x + 1, 11, iron.Dark);
            c.Set(x, 12, iron.Mid);
        }

        // The stone kerb the bars are leaded into.
        c.Rect(0, 37, 32, 1, BackdropPalette.Ink);
        c.Rect(0, 38, 32, 1, stone.Glint);
        c.Rect(0, 39, 32, 3, stone.Mid);
        c.Rect(0, 42, 32, 1, stone.Deep);
        c.Rect(21, 39, 1, 3, stone.Deep);
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(39, 41), stone.Dark);
        }

        if (post)
        {
            c.Rect(0, 8, 6, 35, BackdropPalette.Ink);
            BackdropPaint.Cyl(c, 1, 9, 4, 30, iron);
            c.Rect(0, 9, 6, 2, iron.Mid);
            c.Ellipse(1, 3, 5, 6, iron.Dark);
            c.Set(2, 4, iron.Glint);
            c.Rect(0, 36, 6, 4, stone.Light);
            c.Rect(0, 39, 6, 1, stone.Dark);
        }

        switch (detail)
        {
            case 2:
                Ivy(c, r, 14, 17);
                Ivy(c, r, 22, 28);
                break;
            case 3:
                // A wreath someone tied to the bars.
                for (int step = 0; step < 24; step++)
                {
                    float angle = step / 24f * MathF.Tau;
                    int x = 16 + (int)MathF.Round(MathF.Cos(angle) * 5f);
                    int y = 25 + (int)MathF.Round(MathF.Sin(angle) * 5f);
                    c.Rect(x - 1, y - 1, 3, 3, (step % 3) == 0 ? leaf.Dark : (step % 3) == 1 ? leaf.Mid : leaf.Light);
                }

                c.Set(13, 21, BackdropPalette.RedLight);
                c.Set(19, 23, paint.Light);
                c.Set(13, 28, paint.Light);
                c.Set(18, 29, BackdropPalette.RedLight);
                c.Line(16, 30, 14, 35, BackdropPalette.RedLight.Shadowed(0.2f));
                c.Line(16, 30, 18, 36, BackdropPalette.RedLight);
                break;
            case 4:
                Paper(c, r, 14, 22, 7, 8);
                break;
        }
    }

    private static void GuardRail(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        if (post)
        {
            c.Rect(0, 20, 6, 24, BackdropPalette.Ink);
            c.Rect(1, 21, 4, 22, galvanized.Dark);
            c.Rect(1, 21, 1, 22, galvanized.Light);
            c.Rect(3, 21, 1, 22, galvanized.Deep);
        }

        // A cable low down, then the ridged beam.
        c.Rect(0, 37, 32, 1, galvanized.Light);
        c.Rect(0, 38, 32, 1, galvanized.Deep);
        for (int x = 0; x < 32; x++)
        {
            int dip = detail == 0 ? (int)MathF.Round(5f * MathF.Max(0f, 1f - (MathF.Abs(x - 17) / 9f))) : 0;
            int y = 23 + dip;
            Color[] profile = [BackdropPalette.Ink, galvanized.Glint, galvanized.Light, galvanized.Dark, galvanized.Deep, galvanized.Light, galvanized.Mid, galvanized.Dark, BackdropPalette.Ink];
            for (int i = 0; i < profile.Length; i++)
            {
                c.Put(x, y + i - 1, profile[i]);
            }
        }

        if (post)
        {
            c.Rect(2, 26, 2, 2, BackdropPalette.Ink);
            c.Rect(1, 17, 4, 4, BackdropPalette.Ink);
            c.Rect(2, 18, 2, 2, BackdropPalette.Hazard.Light);
        }

        if (variant == 1)
        {
            c.Rect(19, 23, 1, 7, galvanized.Deep);
            c.Set(17, 26, BackdropPalette.Ink);
            c.Set(21, 26, BackdropPalette.Ink);
        }

        switch (detail)
        {
            case 1:
                for (int i = 0; i < 34; i++)
                {
                    c.Set(r.RandiRange(8, 24), r.RandiRange(24, 30), r.Randf() < 0.6f ? BackdropPalette.Rust.Mid : BackdropPalette.Rust.Dark);
                }

                break;
            case 2:
                // A sprayed way mark.
                c.Line(9, 25, 22, 25, BackdropPalette.RedLight, 2);
                c.Line(18, 23, 23, 26, BackdropPalette.RedLight);
                c.Line(18, 29, 23, 26, BackdropPalette.RedLight);
                break;
            case 3:
                Tape(c, 8, 20, 16, false);
                break;
            case 4:
                Tuft(c, r, 12, 43, leaf);
                Bag(c, 19, 33);
                break;
        }

        Leaves(c, r, 1, 30, 40, 42, variant == 2 ? 6 : 2);
    }

    private static void CrowdBarrier(PixelCanvas c, RandomNumberGenerator r, int detail)
    {
        // The leaning one has had a leg kicked out from under it.
        int Drop(int x) => detail == 1 ? (x - 2) / 6 : 0;
        for (int x = 2; x <= 29; x++)
        {
            int d = Drop(x);
            c.Rect(x, 19 + d, 1, 4, BackdropPalette.Ink);
            c.Put(x, 20 + d, galvanized.Glint);
            c.Put(x, 21 + d, galvanized.Dark);
            c.Rect(x, 34 + d, 1, 4, BackdropPalette.Ink);
            c.Put(x, 35 + d, galvanized.Light);
            c.Put(x, 36 + d, galvanized.Deep);
        }

        for (int x = 2; x <= 28; x += 4)
        {
            int d = Drop(x);
            if (detail == 3 && x is 14 or 18)
            {
                c.Line(x, 22 + d, x + 3, 28 + d, galvanized.Mid);
                continue;
            }

            bool end = x == 2;
            c.Rect(x, 22 + d, 1, 12, end ? galvanized.Light : galvanized.Mid);
            c.Rect(x + 1, 22 + d, 1, 12, galvanized.Deep);
        }

        c.Rect(29, 20 + Drop(29), 1, 18, galvanized.Light);
        c.Rect(30, 20 + Drop(29), 1, 18, galvanized.Deep);
        foreach (int x in new[] { 5, 25 })
        {
            int d = Drop(x);
            c.Rect(x, 37 + d, 2, 5 - d, galvanized.Dark);
            c.Rect(x - 4, 41, 10, 3, BackdropPalette.Ink);
            c.Rect(x - 3, 42, 8, 1, galvanized.Mid);
        }

        switch (detail)
        {
            case 0:
                c.Rect(8, 23, 16, 11, BackdropPalette.Ink);
                BackdropPaint.Slab(c, 9, 24, 14, 9, paint);
                c.Rect(11, 26, 10, 2, BackdropPalette.RedLight.Shadowed(0.1f));
                c.Rect(11, 29, 8, 1, BackdropPalette.Soot);
                c.Rect(11, 31, 9, 1, BackdropPalette.Soot);
                break;
            case 2:
                for (int x = 0; x < 32; x++)
                {
                    int y = 17 + (int)MathF.Round(6f * MathF.Sin(MathF.PI * x / 32f));
                    Color tone = ((x / 3) & 1) == 0 ? BackdropPalette.Hazard.Mid : BackdropPalette.Soot;
                    c.Put(x, y, tone);
                    c.Put(x, y + 1, tone.Shadowed(0.2f));
                }

                break;
            case 4:
                Sandbag(c, 11, 36);
                break;
        }

        Leaves(c, r, 1, 30, 40, 42, 2);
    }

    private static void SafetyNet(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        for (int x = 0; x < 32; x++)
        {
            // The net sags between the stakes, which stand every other piece.
            float belly = MathF.Abs(MathF.Sin(MathF.PI * (x + (post ? 0 : 32) - 2) / 64f));
            int top = 19 + (int)MathF.Round(belly * (detail == 2 ? 9f : 3f));
            for (int y = top; y <= 38; y++)
            {
                bool strand = (x % 4) == 0 || ((y - top) % 4) == 0;
                bool torn = detail == 0 && MathF.Abs(x - 17) + MathF.Abs(y - 30) < 8;
                if (strand && !torn)
                {
                    c.Put(x, y, (x % 4) == 0 && ((y - top) % 4) != 0 ? orange.Dark : orange.Mid);
                }
            }

            c.Put(x, top - 1, BackdropPalette.Ink);
            c.Put(x, top, orange.Light);
            c.Put(x, 39, orange.Dark);
        }

        if (detail == 0)
        {
            c.Line(12, 27, 8, 34, orange.Light);
            c.Line(23, 29, 27, 37, orange.Mid);
        }

        if (post)
        {
            c.Rect(0, 14, 5, 30, BackdropPalette.Ink);
            BackdropPaint.Cyl(c, 1, 15, 3, 28, BackdropPalette.WoodGrey);
            c.Rect(1, 17, 3, 2, paint.Mid);
        }

        switch (detail)
        {
            case 1:
                c.Rect(10, 23, 14, 12, BackdropPalette.Ink);
                BackdropPaint.Slab(c, 11, 24, 12, 10, paint);
                c.Rect(16, 26, 2, 6, BackdropPalette.RedLight);
                c.Rect(14, 28, 6, 2, BackdropPalette.RedLight);
                break;
            case 3:
                Tape(c, 6, 21, 18, true);
                break;
            case 4:
                Tuft(c, r, 9, 43, leaf);
                Tuft(c, r, 24, 43, leaf);
                break;
        }

        Leaves(c, r, 1, 30, 40, 42, variant + 1);
    }

    private static void RazorWire(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        Mesh(c, 0, 32, 20, detail == 2);
        c.Rect(0, 18, 32, 1, BackdropPalette.Ink.WithAlpha(0.7f));
        c.Rect(0, 19, 32, 1, BackdropPalette.Iron.Light);
        c.Rect(0, 20, 32, 1, BackdropPalette.Iron.Deep);
        Wire(c, 0, 32);

        // The coil: loops of an even pitch, the far side of each in shadow, so neighbouring pieces carry it on.
        foreach (bool near in new[] { false, true })
        {
            for (int loop = -1; loop <= 4; loop++)
            {
                int left = (loop * 8) + 1;
                for (int step = 0; step < 48; step++)
                {
                    float angle = step / 48f * MathF.Tau;
                    bool front = MathF.Cos(angle) >= 0f;
                    if (front != near)
                    {
                        continue;
                    }

                    int x = left + (int)MathF.Round(4f + (MathF.Cos(angle) * 4f) + (MathF.Sin(angle) * 3f));
                    int y = 11 + (int)MathF.Round(MathF.Sin(angle) * 6f);
                    c.Put(x, y + 1, BackdropPalette.Ink.WithAlpha(0.8f));
                    c.Put(x, y, near ? galvanized.Light : galvanized.Dark);
                    if (near && step % 12 == 3)
                    {
                        c.Put(x + 1, y - 1, galvanized.Glint);
                        c.Put(x - 1, y + 1, galvanized.Mid);
                        c.Put(x + 1, y + 1, BackdropPalette.Ink);
                    }
                }
            }
        }

        if (post)
        {
            Post(c, 1, 4);
            c.Line(2, 2, 0, 0, BackdropPalette.Iron.Light);
            c.Line(3, 2, 6, 0, BackdropPalette.Iron.Light);
        }

        switch (detail)
        {
            case 0:
                Rag(c, 15, 10, BackdropRamp.Hex(0x5a6a42));
                break;
            case 1:
                for (int i = 0; i < 10; i++)
                {
                    c.Rect(16 - i - 1, 23 + i, (i * 2) + 3, 1, BackdropPalette.Ink);
                }

                for (int i = 0; i < 8; i++)
                {
                    c.Rect(16 - i, 25 + i, (i * 2) + 1, 1, BackdropPalette.Hazard.Mid);
                }

                c.Rect(16, 27, 1, 3, BackdropPalette.Soot);
                c.Set(16, 31, BackdropPalette.Soot);
                break;
            case 2:
                c.Line(11, 27, 14, 31, galvanized.Glint);
                c.Line(22, 26, 19, 31, galvanized.Light);
                break;
            case 3:
                Sandbag(c, 4, 36);
                Sandbag(c, 18, 36);
                Sandbag(c, 11, 30);
                break;
            case 4:
                Paper(c, r, 12, 25, 7, 8);
                break;
        }

        Leaves(c, r, 5, 29, 40, 41, variant);
    }

    private static void PipeRail(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        // Toe board with worn warning stripes.
        c.Rect(0, 37, 32, 1, BackdropPalette.Ink);
        for (int x = 0; x < 32; x++)
        {
            for (int y = 38; y < 42; y++)
            {
                bool stripe = (((x + y) / 4) & 1) == 0;
                c.Put(x, y, stripe ? safetyYellow.Dark : BackdropPalette.Soot);
            }
        }

        foreach (int rail in new[] { 18, 28 })
        {
            for (int x = 0; x < 32; x++)
            {
                int dip = detail == 0 && rail == 18 ? (int)MathF.Round(6f * MathF.Max(0f, 1f - (MathF.Abs(x - 18) / 10f))) : 0;
                c.Rect(x, rail + dip - 1, 1, 5, BackdropPalette.Ink);
                c.Put(x, rail + dip, safetyYellow.Light);
                c.Put(x, rail + dip + 1, safetyYellow.Mid);
                c.Put(x, rail + dip + 2, safetyYellow.Deep);
            }
        }

        if (post)
        {
            c.Rect(0, 16, 6, 27, BackdropPalette.Ink);
            BackdropPaint.Cyl(c, 1, 17, 4, 26, safetyYellow);
            c.Rect(0, 41, 7, 3, BackdropPalette.Ink);
            c.Rect(1, 42, 5, 1, galvanized.Mid);
        }

        // Chips down to rusty steel.
        for (int i = 0; i < 3 + (variant * 3); i++)
        {
            c.Set(r.RandiRange(6, 30), r.Randf() < 0.5f ? r.RandiRange(19, 20) : r.RandiRange(29, 30), BackdropPalette.Rust.Mid);
        }

        switch (detail)
        {
            case 1:
                for (int x = 8; x <= 26; x++)
                {
                    int y = 21 + (int)MathF.Round(7f * MathF.Sin(MathF.PI * (x - 8) / 18f));
                    c.Put(x, y, (x & 1) == 0 ? galvanized.Glint : galvanized.Dark);
                    c.Put(x, y + 1, BackdropPalette.Ink);
                }

                break;
            case 2:
                // A hose thrown over the top rail.
                BackdropPaint.Stroke(c, 10, 36, 14, 18, 3, BackdropRamp.Hex(0x2c3430));
                BackdropPaint.Stroke(c, 14, 18, 22, 18, 3, BackdropRamp.Hex(0x2c3430));
                BackdropPaint.Stroke(c, 22, 18, 25, 40, 3, BackdropRamp.Hex(0x2c3430));
                break;
            case 3:
                c.Line(17, 21, 17, 23, galvanized.Mid);
                c.Rect(13, 23, 9, 11, BackdropPalette.Ink);
                BackdropPaint.Slab(c, 14, 24, 7, 9, BackdropRamp.Hex(0xb03a30));
                c.Rect(15, 26, 5, 2, paint.Light);
                c.Rect(15, 30, 4, 1, paint.Mid);
                break;
            case 4:
                for (int i = 0; i < 40; i++)
                {
                    c.Set(r.RandiRange(8, 24), r.RandiRange(28, 30), BackdropPalette.Rust.Dark);
                }

                c.Rect(16, 31, 1, 6, BackdropPalette.Rust.Dark.WithAlpha(0.7f));
                break;
        }

        Leaves(c, r, 1, 30, 34, 36, 1);
    }

    private static void MooringRope(PixelCanvas c, RandomNumberGenerator r, int variant, int detail, bool post)
    {
        foreach (int line in new[] { 21, 31 })
        {
            for (int x = 0; x < 32; x++)
            {
                // The pilings stand every other piece, so the swag runs over two of them.
                float t = MathF.Abs(MathF.Sin(MathF.PI * (x + (post ? 0 : 32) - 3) / 64f));
                int y = line + (int)MathF.Round(t * 6f);
                c.Rect(x, y - 1, 1, 4, BackdropPalette.Ink);
                c.Put(x, y, ((x + y) % 3) == 0 ? rope.Dark : rope.Light);
                c.Put(x, y + 1, ((x + y) % 3) == 1 ? rope.Deep : rope.Dark);
            }
        }

        if (post)
        {
            c.Rect(0, 13, 9, 31, BackdropPalette.Ink);
            BackdropPaint.Cyl(c, 1, 15, 7, 28, timber);
            c.Rect(1, 14, 7, 3, BackdropPalette.Iron.Mid);
            c.Rect(1, 14, 7, 1, BackdropPalette.Iron.Glint);
            foreach (int band in new[] { 21, 31 })
            {
                c.Rect(0, band - 1, 9, 4, rope.Dark);
                c.Rect(1, band - 1, 7, 1, rope.Light);
                c.Rect(1, band + 1, 7, 1, rope.Deep);
            }

            c.Rect(3, 25, 1, 5, timber.Deep);
            c.Rect(1, 39, 7, 3, leaf.Deep);
        }

        switch (detail)
        {
            case 0:
                // A coil of spare line on the planks.
                c.Ellipse(14, 36, 15, 8, BackdropPalette.Ink);
                c.Ellipse(15, 37, 13, 6, rope.Mid);
                c.Ellipse(18, 38, 7, 3, rope.Deep);
                c.Ellipse(20, 39, 3, 1, rope.Light);
                break;
            case 1:
                // A life ring hung from the upper rope.
                c.Ellipse(12, 22, 14, 14, BackdropPalette.Ink);
                c.Ellipse(13, 23, 12, 12, paint.Light);
                c.Rect(18, 23, 2, 12, BackdropPalette.RedLight);
                c.Rect(13, 28, 12, 2, BackdropPalette.RedLight);
                c.Ellipse(16, 26, 6, 6, BackdropPalette.Ink);
                c.Ellipse(17, 27, 4, 4, new Color(0f, 0f, 0f, 0f));
                break;
            case 2:
                for (int y = 24; y < 40; y++)
                {
                    for (int x = 10; x < 27; x++)
                    {
                        if ((((x - y) % 4) == 0 || ((x + y) % 4) == 0) && x - 10 < (y - 18) && 26 - x < (y - 18))
                        {
                            c.Put(x, y, BackdropRamp.Hex(0x3a6a64).Light);
                        }
                    }
                }

                c.Rect(14, 38, 3, 2, orange.Mid);
                break;
            case 3:
                // A gull's leavings and a stray feather.
                c.Rect(16, 24, 3, 2, paint.Light);
                c.Rect(17, 26, 1, 4, paint.Mid);
                c.Line(22, 41, 27, 39, paint.Light);
                break;
            case 4:
                Rag(c, 18, 25, BackdropRamp.Hex(0x9a3430));
                break;
        }

        Leaves(c, r, 10, 30, 40, 42, variant);
    }

    private static void Bag(PixelCanvas c, int x, int y)
    {
        Color bag = BackdropPalette.Hex(0xc8c8d0);
        c.Ellipse(x, y, 7, 5, bag.WithAlpha(0.75f));
        c.Rect(x + 1, y + 1, 3, 1, bag);
        c.Set(x + 6, y - 1, bag.WithAlpha(0.8f));
        c.Set(x + 7, y - 2, bag.WithAlpha(0.6f));
    }

    private static void Rag(PixelCanvas c, int x, int y, BackdropRamp cloth)
    {
        // The knot, then one broad torn tail hanging off to the side.
        c.Rect(x - 1, y - 1, 6, 4, BackdropPalette.Ink);
        c.Rect(x, y, 4, 2, cloth.Light);
        for (int row = 0; row < 10; row++)
        {
            int left = x + (row / 4);
            int width = row < 7 ? 5 : 8 - row;
            c.Rect(left - 1, y + 2 + row, width + 2, 1, BackdropPalette.Ink);
            c.Rect(left, y + 2 + row, width, 1, cloth.Mid);
            c.Set(left, y + 2 + row, cloth.Light);
            c.Set(left + width - 1, y + 2 + row, cloth.Dark);
            if (row is 3 or 5)
            {
                c.Set(left + 2, y + 2 + row, cloth.Deep);
            }
        }
    }

    private static void Sandbag(PixelCanvas c, int x, int y)
    {
        c.Rect(x, y - 1, 12, 8, BackdropPalette.Ink);
        c.Rect(x - 1, y, 14, 6, BackdropPalette.Ink);
        c.Rect(x, y, 12, 6, sack.Mid);
        c.Rect(x + 1, y, 10, 1, sack.Glint);
        c.Rect(x, y + 4, 12, 2, sack.Dark);
        c.Set(x + 6, y + 2, sack.Deep);
        c.Set(x + 7, y + 3, sack.Deep);
    }

    private static void Tuft(PixelCanvas c, RandomNumberGenerator r, int x, int y, BackdropRamp bloom)
    {
        for (int i = -3; i <= 3; i++)
        {
            int length = r.RandiRange(3, 7) - Math.Abs(i);
            c.Line(x + i, y, x + i + (i / 2), y - Math.Max(1, length), (i & 1) == 0 ? leaf.Mid : leaf.Light);
        }

        c.Set(x - 2, y - 6, bloom.Light);
        c.Set(x + 1, y - 7, bloom.Glint);
        c.Set(x + 3, y - 4, bloom.Mid);
    }

    private static void Ivy(PixelCanvas c, RandomNumberGenerator r, int x, int top)
    {
        int at = x;
        for (int y = 42; y >= top; y -= 2)
        {
            at = Math.Clamp(at + r.RandiRange(-1, 1), x - 3, x + 3);
            c.Rect(at, y - 1, 1, 2, leaf.Deep);
            int side = ((y / 2) & 1) == 0 ? -2 : 1;
            c.Rect(at + side, y - 1, 2, 2, leaf.Mid);
            c.Set(at + side, y - 1, leaf.Glint);
        }
    }

    private static void Leaves(PixelCanvas c, RandomNumberGenerator r, int minX, int maxX, int minY, int maxY, int count)
    {
        for (int i = 0; i < count; i++)
        {
            c.Set(r.RandiRange(minX, maxX), r.RandiRange(minY, maxY), r.Randf() < 0.5f ? BackdropPalette.Hex(0x7a5a2c) : BackdropPalette.Hex(0x4a5a30));
        }
    }
}
