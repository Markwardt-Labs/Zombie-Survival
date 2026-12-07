namespace Markwardt.ZombieSurvival;

/// <summary>The junk, fixtures and far ends that make one alley differ from the next.</summary>
internal static partial class BackdropAlleys
{
    private static void TrashCans(PixelCanvas c, RandomNumberGenerator r)
    {
        int baseY = 163;
        BackdropRamp[] bodies = [BackdropRamp.Hex(0x6a6e78), BackdropRamp.Hex(0x3e5e50), BackdropRamp.Hex(0x4a5470)];
        for (int i = 0; i < 3; i++)
        {
            int x = 8 + (i * 10);
            int y = baseY - ((i % 2) * 3);
            BackdropRamp ramp = BackdropPalette.Pick(r, bodies);
            c.Ellipse(x - 1, y - 1, 12, 4, BackdropPalette.Soot.WithAlpha(0.6f));
            BackdropPaint.Cyl(c, x, y - 15, 9, 15, ramp);
            c.Frame(x - 1, y - 16, 11, 17, BackdropPalette.Ink);
            c.Rect(x, y - 11, 9, 1, ramp.Deep);
            c.Rect(x, y - 5, 9, 1, ramp.Deep);
            bool open = i != 1;
            c.Rect(x - 1, y - (open ? 19 : 17), 11, 2, open ? BackdropPalette.Hex(0x2a2c34) : ramp.Light);
            c.Rect(x - 1, y - (open ? 19 : 17), 11, 1, BackdropPalette.Hex(0x4a4c58));
            if (open)
            {
                c.Ellipse(x + 1, y - 18, 7, 4, BackdropPalette.Hex(0x1c1c24));
            }
        }

        for (int i = 0; i < 4; i++)
        {
            int bx = 6 + (i * 6) + r.RandiRange(0, 2);
            int by = baseY + 1 + (i % 2);
            c.Ellipse(bx, by, 7, 5, BackdropPalette.Hex(0x1c1c24));
            c.Set(bx + 2, by + 1, BackdropPalette.Hex(0x4a4c5c));
        }
    }

    private static void CartAndTires(PixelCanvas c, RandomNumberGenerator r)
    {
        int baseY = 164;
        for (int i = 0; i < 3; i++)
        {
            int y = baseY - 4 - (i * 4);
            c.Ellipse(24, y, 15, 6, BackdropPalette.Soot);
            c.Ellipse(26, y + 1, 11, 4, BackdropPalette.Rubber.Highlighted(0.1f));
            c.Ellipse(29, y + 2, 5, 2, BackdropPalette.Hex(0x14141a));
        }

        BackdropRamp wire = BackdropPalette.Steel;
        int x = 7;
        int top = baseY - 22;
        List<Vector2I> basket = [new(x, top), new(x + 17, top), new(x + 14, top + 12), new(x + 3, top + 12)];
        c.Polygon(basket, BackdropPalette.Hex(0x20222c));
        c.Line(x, top, x + 17, top, wire.Light);
        c.Line(x + 3, top + 12, x + 14, top + 12, wire.Dark);
        for (int i = 0; i <= 5; i++)
        {
            c.Line(x + (i * 3), top, x + 3 + (i * 2), top + 12, wire.Mid);
        }

        for (int i = 1; i < 4; i++)
        {
            c.Line(x + 1 + i, top + (i * 3), x + 16 - i, top + (i * 3), wire.Dark);
        }

        c.Line(x + 17, top, x + 21, top - 5, wire.Light);
        c.Line(x + 21, top - 5, x + 25, top - 5, wire.Light);
        c.Line(x + 3, top + 12, x + 3, baseY - 4, wire.Dark);
        c.Line(x + 14, top + 12, x + 14, baseY - 4, wire.Dark);
        c.Ellipse(x + 1, baseY - 4, 5, 5, BackdropPalette.Soot);
        c.Ellipse(x + 12, baseY - 4, 5, 5, BackdropPalette.Soot);
        c.Rect(x + 4, top + 3, 8, 4, BackdropPalette.Hex(0x7a4a3a));
        c.Rect(x + 4, top + 3, 8, 1, BackdropPalette.Hex(0x9a6a52));
    }

    private static void OldSofa(PixelCanvas c, RandomNumberGenerator r)
    {
        int baseY = 163;
        BackdropRamp fabric = BackdropRamp.Hex(BackdropPalette.Pick(r, [0x4a6a5a, 0x7a5a3a, 0x5a4a6a]));
        c.Ellipse(5, baseY - 2, 30, 6, BackdropPalette.Soot.WithAlpha(0.6f));
        BackdropPaint.Slab(c, 7, baseY - 22, 24, 12, fabric);
        c.Frame(6, baseY - 23, 26, 14, BackdropPalette.Ink);
        BackdropPaint.Slab(c, 5, baseY - 13, 28, 9, fabric);
        c.Frame(4, baseY - 14, 30, 11, BackdropPalette.Ink);
        c.Rect(18, baseY - 13, 1, 9, fabric.Deep);
        c.Rect(6, baseY - 13, 4, 9, fabric.Dark);
        c.Rect(28, baseY - 13, 4, 9, fabric.Dark);
        c.Rect(6, baseY - 4, 3, 3, BackdropPalette.WoodDark.Mid);
        c.Rect(28, baseY - 4, 3, 3, BackdropPalette.WoodDark.Mid);
        c.Line(10, baseY - 20, 14, baseY - 16, fabric.Deep);
        BackdropPaint.Streak(c, 22, baseY - 21, 8, BackdropPalette.Soot.WithAlpha(0.5f), r);
        // A mattress propped beside it.
        List<Vector2I> mattress = [new(34, baseY - 24), new(42, baseY - 26), new(46, baseY - 2), new(37, baseY)];
        c.Polygon(mattress, BackdropPalette.Hex(0x8a8678));
        c.Line(34, baseY - 24, 37, baseY, BackdropPalette.Ink);
        c.Line(42, baseY - 26, 46, baseY - 2, BackdropPalette.Hex(0x5a564c));
        c.Line(38, baseY - 20, 41, baseY - 4, BackdropPalette.Hex(0x6a665a));
    }

    private static void PalletsAndCylinders(PixelCanvas c, RandomNumberGenerator r)
    {
        int baseY = 165;
        BackdropRamp board = BackdropPalette.WoodGrey;
        for (int i = 0; i < 4; i++)
        {
            int y = baseY - 5 - (i * 5);
            int x = 44 + (i % 2) - (i == 3 ? 2 : 0);
            c.Rect(x - 1, y - 1, 22, 6, BackdropPalette.Ink);
            c.Rect(x, y, 20, 2, board.Light);
            c.Rect(x, y + 2, 20, 1, board.Deep);
            c.Rect(x, y + 3, 4, 2, board.Mid);
            c.Rect(x + 8, y + 3, 4, 2, board.Mid);
            c.Rect(x + 16, y + 3, 4, 2, board.Mid);
            c.Rect(x + 5, y, 1, 2, board.Deep);
            c.Rect(x + 13, y, 1, 2, board.Deep);
        }

        for (int i = 0; i < 2; i++)
        {
            BackdropRamp tank = BackdropRamp.Hex(i == 0 ? 0x8a3a34 : 0x3e5e72);
            int x = 31 + (i * 7);
            BackdropPaint.Cyl(c, x, baseY - 21, 6, 20, tank);
            c.Frame(x - 1, baseY - 22, 8, 22, BackdropPalette.Ink);
            c.Rect(x + 2, baseY - 25, 2, 3, BackdropPalette.Steel.Mid);
            c.Rect(x, baseY - 24, 6, 1, BackdropPalette.Steel.Dark);
            c.Rect(x + 1, baseY - 13, 4, 1, tank.Deep);
        }

        c.Ellipse(30, baseY, 24, 4, BackdropPalette.Soot.WithAlpha(0.4f));
    }

    private static void LaundryLines(PixelCanvas c, RandomNumberGenerator r)
    {
        Color[] cloth = [BackdropPalette.Hex(0x8a5a5a), BackdropPalette.Hex(0x5a7a9a), BackdropPalette.Hex(0xa09a7a), BackdropPalette.Hex(0x6a8a6a), BackdropPalette.Hex(0x9a8aa8)];
        int[] lineY = [38, 54];
        for (int row = 0; row < 2; row++)
        {
            int ya = lineY[row] + (row * 2);
            int yb = lineY[row] + 7 + (row * 2);
            c.Line(7, ya, 65, yb, BackdropPalette.Hex(0x22222a));
            int count = row == 0 ? 5 : 4;
            for (int i = 0; i < count; i++)
            {
                float t = (i + 0.7f + (r.Randf() * 0.4f)) / (count + 0.6f);
                int x = 8 + (int)(t * 56f);
                int y = ya + (int)(t * (yb - ya));
                Color color = BackdropPalette.Pick(r, cloth);
                bool shirt = r.Randf() < 0.6f;
                int w = shirt ? 7 : 5;
                int h = shirt ? 8 : 6;
                c.Rect(x - 1, y, w + 2, h + 1, BackdropPalette.Ink);
                c.Rect(x, y + 1, w, h, color);
                c.Rect(x, y + 1, w, 1, color.Highlighted(0.2f));
                c.Rect(x + w - 2, y + 2, 2, h - 1, color.Shadowed(0.25f));
                if (shirt)
                {
                    c.Rect(x - 2, y + 1, 2, 3, color.Shadowed(0.1f));
                    c.Rect(x + w, y + 1, 2, 3, color.Shadowed(0.1f));
                }
            }
        }

        BackdropRamp barrel = BackdropRamp.Hex(0x3a5a6a);
        BackdropPaint.Cyl(c, 52, 150, 11, 14, barrel);
        c.Rect(52, 154, 11, 1, barrel.Deep);
        c.Rect(52, 160, 11, 1, barrel.Deep);
        c.Frame(51, 149, 13, 16, BackdropPalette.Ink);
        Crate(c, 40, 154, 10, 10, BackdropPalette.WoodGrey);
    }

    private static void Scaffold(PixelCanvas c, RandomNumberGenerator r)
    {
        BackdropRamp pole = BackdropPalette.Steel;
        float[] zs = [1.25f, 1.75f, 2.35f];
        for (int i = 0; i < zs.Length; i++)
        {
            Vector2I a = Project(0.86f, 0.02f, zs[i]);
            Vector2I b = Project(0.86f, 0.98f, zs[i]);
            c.Line(a.X, a.Y, b.X, b.Y, BackdropPalette.Ink, 3);
            c.Line(a.X, a.Y, b.X, b.Y, pole.Mid, 1);
            c.Line(a.X - 1, a.Y, b.X - 1, b.Y, pole.Light, 1);
        }

        foreach (float h in new[] { 0.34f, 0.68f })
        {
            for (int i = 0; i + 1 < zs.Length; i++)
            {
                Vector2I a = Project(0.86f, h, zs[i]);
                Vector2I b = Project(0.86f, h, zs[i + 1]);
                Vector2I a2 = Project(0.62f, h, zs[i]);
                Vector2I b2 = Project(0.62f, h, zs[i + 1]);
                c.Polygon([a, b, b2, a2], BackdropPalette.Wood.Mid);
                c.Line(a2.X, a2.Y, b2.X, b2.Y, BackdropPalette.Wood.Light);
                c.Line(a.X, a.Y, b.X, b.Y, BackdropPalette.Wood.Dark);
            }
        }

        Vector2I d0 = Project(0.86f, 0.02f, zs[0]);
        Vector2I d1 = Project(0.86f, 0.34f, zs[1]);
        c.Line(d0.X, d0.Y, d1.X, d1.Y, pole.Dark);
        Vector2I p0 = Project(0.5f, 0f, 1.15f);
        BackdropRamp bag = BackdropRamp.Hex(0x7a7468);
        c.Ellipse(p0.X - 4, p0.Y - 8, 12, 9, bag.Mid);
        c.Rect(p0.X - 1, p0.Y - 7, 5, 1, bag.Light);
        c.Frame(p0.X - 5, p0.Y - 9, 14, 11, BackdropPalette.Ink);
        for (int i = 0; i < 3; i++)
        {
            int cx = 18 + (i * 7);
            c.Rect(cx, 162 - (i % 2), 5, 3, BackdropPalette.Hazard.Mid.Shadowed(0.2f));
        }
    }

    private static void HeaderVariant(PixelCanvas c, RandomNumberGenerator r)
    {
        switch (style.Header)
        {
            case 1:
                c.Rect(6, 11, 60, 12, BackdropPalette.Ink);
                c.Rect(6, 12, 60, 10, BackdropPalette.Steel.Mid.Shadowed(0.25f));
                c.Rect(6, 12, 60, 2, BackdropPalette.Steel.Light);
                c.Rect(6, 20, 60, 2, BackdropPalette.Steel.Dark);
                c.Rect(6, 16, 60, 1, BackdropPalette.Steel.Dark);
                for (int x = 9; x < 64; x += 5)
                {
                    c.Set(x, 13, BackdropPalette.Steel.Glint);
                    c.Set(x, 21, BackdropPalette.Steel.Deep);
                }

                BackdropPaint.Streak(c, 20 + r.RandiRange(0, 30), 22, 7, BackdropPalette.Rust.Mid.WithAlpha(0.6f), r);
                break;
            case 2:
                c.Rect(4, 8, 64, 17, BackdropPalette.Ink);
                for (int x = 5; x < 67; x++)
                {
                    BackdropRamp roof = BackdropPalette.Rust;
                    Color color = (x % 4) switch { 0 => roof.Light.Shadowed(0.2f), 1 => roof.Mid.Shadowed(0.15f), 2 => roof.Dark, _ => roof.Mid.Shadowed(0.3f) };
                    c.Rect(x, 9, 1, 15, color.Mixed(BackdropPalette.IronDark.Mid, 0.3f));
                }

                c.Rect(4, 23, 64, 2, BackdropPalette.IronDark.Dark);
                for (int i = 0; i < 4; i++)
                {
                    c.Rect(8 + r.RandiRange(0, 56), 11 + r.RandiRange(0, 8), 3, 2, BackdropPalette.Soot);
                }

                break;
            case 3:
                BackdropRamp cloth = BackdropRamp.Hex(BackdropPalette.Pick(r, [0x7a3a3a, 0x3a5a7a, 0x8a7a3a]));
                int bx = 12 + r.RandiRange(0, 36);
                c.Line(bx + 1, 29, bx + 1, 33, BackdropPalette.Ink);
                c.Line(bx + 12, 29, bx + 12, 33, BackdropPalette.Ink);
                c.Rect(bx - 1, 33, 15, 23, BackdropPalette.Ink);
                c.Rect(bx, 34, 13, 21, cloth.Mid);
                c.Rect(bx, 34, 13, 1, cloth.Light);
                c.Rect(bx + 10, 35, 3, 20, cloth.Dark);
                c.Rect(bx + 3, 40, 7, 2, cloth.Light);
                c.Rect(bx + 3, 44, 7, 2, cloth.Dark);
                c.Rect(bx + 5, 49, 3, 1, cloth.Light);
                c.Rect(bx + 2, 53, 3, 2, new Color(0, 0, 0, 0));
                break;
            default:
                break;
        }
    }

    private static void FarDetail(PixelCanvas c, RandomNumberGenerator r, int x0, int x1, Vector2I tl, Vector2I br, Color glow)
    {
        BackdropRamp iron = BackdropPalette.IronDark;
        switch (style.Far)
        {
            case 1:
                for (int x = x0 + 1; x < x1; x += 3)
                {
                    c.Rect(x, tl.Y, 1, br.Y - tl.Y + 1, iron.Mid);
                }

                for (int y = tl.Y + 3; y < br.Y; y += 6)
                {
                    c.Rect(x0, y, x1 - x0, 1, iron.Dark);
                }

                c.Rect(x0, tl.Y, x1 - x0, 2, BackdropPalette.Iron.Mid);
                c.Rect(x0, br.Y - 1, x1 - x0, 2, BackdropPalette.Iron.Mid);
                int mx = (x0 + x1) / 2;
                int my = (tl.Y + br.Y) / 2;
                c.Rect(mx - 2, my, 5, 4, BackdropPalette.Hazard.Mid.Shadowed(0.2f));
                c.Frame(mx - 3, my - 1, 7, 6, BackdropPalette.Ink);
                c.Line(mx - 4, my - 2, mx + 4, my + 2, BackdropPalette.Steel.Dark);
                break;
            case 2:
                Color sil = BackdropPalette.Hex(0x1e2a30).Mixed(glow, 0.1f);
                c.Ellipse(x0 - 1, br.Y - 20, 13, 14, sil);
                c.Rect(x0 + 5, br.Y - 8, 2, 8, sil);
                c.Ellipse(x1 - 11, br.Y - 24, 15, 17, sil);
                c.Rect(x1 - 5, br.Y - 9, 2, 9, sil);
                c.Rect((x0 + x1) / 2 - 5, br.Y - 4, 10, 1, sil);
                c.Rect((x0 + x1) / 2 - 5, br.Y - 3, 1, 3, sil);
                c.Rect((x0 + x1) / 2 + 4, br.Y - 3, 1, 3, sil);
                break;
            default:
                int drop = (int)((br.Y - tl.Y) * 0.64f);
                for (int y = tl.Y; y < tl.Y + drop; y++)
                {
                    bool groove = (y - tl.Y) % 3 == 2;
                    Color color = groove ? BackdropPalette.Steel.Dark.Shadowed(0.2f) : ((y - tl.Y) % 3 == 0 ? BackdropPalette.Steel.Mid.Shadowed(0.2f) : BackdropPalette.Steel.Mid.Shadowed(0.4f));
                    c.Rect(x0, y, x1 - x0, 1, color);
                }

                c.Rect(x0, tl.Y + drop, x1 - x0, 2, BackdropPalette.Hazard.Mid.Shadowed(0.2f));
                c.Rect(x0, tl.Y + drop + 2, x1 - x0, 1, BackdropPalette.Ink);
                c.Rect((x0 + x1) / 2 - 1, tl.Y + drop - 5, 3, 3, BackdropPalette.Iron.Dark);
                break;
        }
    }
}
