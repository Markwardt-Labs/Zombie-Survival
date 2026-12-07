namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the 32 x 96 back wall tiles of every room type.</summary>
internal static class InteriorWalls
{
    public static PixelCanvas Wall(RoomType room, int seed)
    {
        PixelCanvas c = new(32, 96);
        RandomNumberGenerator r = InteriorPalette.Random(seed, (int)room + 1);
        Color paint = InteriorPalette.Pick(r, InteriorPalette.PaintColors);
        switch (room)
        {
            case RoomType.Kitchen:
                Plain(c, paint.Highlighted(0.1f), r);
                Tiles(c, 50, 90, 8, InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8b4a0), InteriorPalette.Hex(0x9ab0a4), InteriorPalette.Hex(0xb0a090)]), r, 0.07f);
                Trim(c, InteriorMat.Hex(0x8a6a48), 48, 2);
                break;
            case RoomType.Laundry:
                Plain(c, InteriorPalette.Hex(0xa8b4b8), r);
                Tiles(c, 46, 90, 8, InteriorPalette.Hex(0x8aa4b8), r, 0.06f);
                Trim(c, InteriorMat.Hex(0xb8bcb8), 44, 2);
                break;
            case RoomType.Bathroom:
                Tiles(c, 6, 90, 8, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x9ab4b0), InteriorPalette.Hex(0xb4b4a0), InteriorPalette.Hex(0xa4a8bc)]), r, 0.06f);
                Band(c, 30, 4, InteriorPalette.Hex(0x4a6a7a));
                break;
            case RoomType.Medical:
                Plain(c, InteriorPalette.Hex(0xb4c4b8), r);
                Tiles(c, 52, 90, 8, InteriorPalette.Hex(0xc4c8c4), r, 0.05f);
                Band(c, 50, 2, InteriorPalette.Hex(0x4a8a6a));
                break;
            case RoomType.Classroom:
                Plain(c, InteriorPalette.Hex(0x9ab09a), r);
                Panels(c, 58, InteriorMat.Hex(0x8a6a48), r);
                break;
            case RoomType.Sanctuary:
            case RoomType.Manor:
                Stone(c, r);
                break;
            case RoomType.Storage:
                Blocks(c, 6, 90, InteriorPalette.Hex(0x8a8a88), r);
                break;
            case RoomType.Garage:
                Blocks(c, 48, 90, InteriorPalette.Hex(0x84847f), r);
                Corrugated(c, 6, 48, InteriorPalette.Hex(0x7a8088), r);
                break;
            case RoomType.Workshop:
                Corrugated(c, 6, 90, InteriorPalette.Hex(0x78807a), r);
                Band(c, 60, 2, InteriorPalette.Hex(0xa87a38));
                break;
            case RoomType.Cell:
                Blocks(c, 6, 90, InteriorPalette.Hex(0x8a8e94), r);
                Band(c, 62, 3, InteriorPalette.Hex(0x4a5260));
                break;
            case RoomType.Vault:
                Plates(c, r);
                break;
            case RoomType.Bar:
                Brick(c, 6, 54, InteriorPalette.Hex(0x7a4a40), r);
                Planks(c, 54, 90, InteriorMat.Hex(0x4a3226), r);
                Trim(c, InteriorMat.Hex(0x5a3a28), 52, 3);
                break;
            case RoomType.Library:
                Wallpaper(c, InteriorPalette.Hex(0x3e5a4a), InteriorPalette.Hex(0x4a6a58), r, 1);
                Panels(c, 62, InteriorMat.Hex(0x5a4030), r);
                break;
            case RoomType.Shop:
                Plain(c, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7aa8a4), InteriorPalette.Hex(0xc0a860), InteriorPalette.Hex(0xb88a6a)]), r);
                Band(c, 40, 5, InteriorPalette.Hex(0xe0d8c0));
                Band(c, 46, 1, InteriorPalette.Hex(0x4a4a58));
                break;
            case RoomType.Office:
                Plain(c, paint, r);
                Trim(c, InteriorMat.Hex(0xb0a890), 60, 2);
                break;
            case RoomType.Lobby:
                Plain(c, paint.Highlighted(0.05f), r);
                Panels(c, 56, InteriorMat.Hex(0x7a6a58), r);
                break;
            case RoomType.Hall:
                Plain(c, paint, r);
                Panels(c, 62, InteriorMat.From(paint.Shadowed(0.25f)), r);
                break;
            case RoomType.Dining:
                Wallpaper(c, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a5a58), InteriorPalette.Hex(0x7a8a6a)]), InteriorPalette.Hex(0xb09878), r, 2);
                Panels(c, 62, InteriorMat.Hex(0x6a4a34), r);
                break;
            default:
                Wallpaper(c, paint.Shadowed(0.05f), paint.Highlighted(0.12f), r, r.RandiRange(0, 2));
                if (room == RoomType.Living && r.Randf() < 0.5f)
                {
                    Panels(c, 66, InteriorMat.From(paint.Shadowed(0.2f)), r);
                }

                break;
        }

        Finish(c, r, room);
        return c;
    }

    private static void Plain(PixelCanvas c, Color color, RandomNumberGenerator r)
    {
        c.Rect(0, 6, 32, 84, color);
        c.Rect(0, 6, 32, 1, color.Shadowed(0.2f));
        for (int i = 0; i < 90; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), r.Randf() < 0.5f ? color.Shadowed(0.06f) : color.Highlighted(0.05f));
        }
    }

    private static void Wallpaper(PixelCanvas c, Color a, Color b, RandomNumberGenerator r, int pattern)
    {
        c.Rect(0, 6, 32, 84, a);
        if (pattern == 0)
        {
            for (int x = 0; x < 32; x += 8)
            {
                c.Rect(x + 3, 6, 2, 84, b);
                c.Rect(x + 3, 6, 1, 84, b.Highlighted(0.12f));
                c.Rect(x + 5, 6, 1, 84, a.Shadowed(0.12f));
            }
        }
        else if (pattern == 1)
        {
            for (int y = 6; y < 90; y += 8)
            {
                for (int x = 0; x < 32; x += 8)
                {
                    int ox = x + ((y / 8 % 2) * 4);
                    c.Set(ox % 32, y + 3, b);
                    c.Set((ox + 1) % 32, y + 3, b.Highlighted(0.1f));
                    c.Set(ox % 32, y + 2, b.Shadowed(0.1f));
                    c.Set(ox % 32, y + 4, b.Shadowed(0.1f));
                    c.Set((ox + 31) % 32, y + 3, b.Shadowed(0.1f));
                }
            }
        }
        else
        {
            for (int y = 6; y < 90; y += 16)
            {
                for (int x = 0; x < 32; x += 16)
                {
                    int cx = x + 8;
                    int cy = y + 8;
                    for (int d = 0; d < 6; d++)
                    {
                        int w = d < 3 ? d : 5 - d;
                        c.Rect((cx - w + 32) % 32, cy - 3 + d, w * 2 + 1 > 1 ? 1 : 1, 1, b);
                        c.Set((cx + w) % 32, cy - 3 + d, b);
                    }

                    c.Set(cx, cy, b.Highlighted(0.2f));
                    c.Set(cx, cy - 4, b.Shadowed(0.08f));
                    c.Set(cx, cy + 4, b.Shadowed(0.08f));
                    c.Set((cx + 8) % 32, cy + 8 > 89 ? 89 : cy + 8, b.Shadowed(0.1f));
                }
            }
        }

        for (int i = 0; i < 80; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), a.Shadowed(0.1f));
        }
    }

    private static void Tiles(PixelCanvas c, int top, int bottom, int size, Color color, RandomNumberGenerator r, float vary)
    {
        for (int y = top; y < bottom; y += size)
        {
            for (int x = 0; x < 32; x += size)
            {
                Color tone = r.Randf() < 0.5f ? color : (r.Randf() < 0.5f ? color.Shadowed(vary) : color.Highlighted(vary));
                c.Rect(x, y, size, Math.Min(size, bottom - y), tone);
                c.Rect(x, y, size, 1, tone.Highlighted(0.16f));
                c.Rect(x, y, 1, Math.Min(size, bottom - y), tone.Highlighted(0.08f));
                c.Rect(x + size - 1, y, 1, Math.Min(size, bottom - y), color.Shadowed(0.28f));
                c.Rect(x, Math.Min(y + size, bottom) - 1, size, 1, color.Shadowed(0.28f));
                c.Set(x + 2, y + 2, tone.Highlighted(0.22f));
            }
        }

        c.Rect(0, top, 32, 1, color.Shadowed(0.4f));
    }

    private static void Band(PixelCanvas c, int y, int h, Color color)
    {
        c.Rect(0, y, 32, h, color);
        c.Rect(0, y, 32, 1, color.Highlighted(0.2f));
        if (h > 1)
        {
            c.Rect(0, y + h - 1, 32, 1, color.Shadowed(0.3f));
        }
    }

    private static void Trim(PixelCanvas c, InteriorMat m, int y, int h)
    {
        c.Rect(0, y, 32, h, m.Mid);
        c.Rect(0, y, 32, 1, m.Hi);
        c.Rect(0, y + h - 1, 32, 1, m.Dark);
        c.Rect(0, y + h, 32, 1, m.Deep.Mixed(m.Dark, 0.5f));
    }

    private static void Panels(PixelCanvas c, int top, InteriorMat m, RandomNumberGenerator r)
    {
        c.Rect(0, top, 32, 90 - top, m.Mid);
        c.Rect(0, top, 32, 2, m.Light);
        c.Rect(0, top + 2, 32, 1, m.Deep);
        for (int x = 0; x < 32; x += 16)
        {
            c.Rect(x + 2, top + 5, 12, 90 - top - 8, m.Dark);
            c.Rect(x + 3, top + 6, 10, 90 - top - 10, m.Mid.Shadowed(0.05f));
            c.Rect(x + 2, top + 5, 12, 1, m.Deep);
            c.Rect(x + 3, top + 6, 10, 1, m.Dark);
            c.Rect(x + 13, top + 6, 1, 90 - top - 10, m.Light);
            c.Rect(x + 3, 90 - 5, 10, 1, m.Light);
        }

        for (int i = 0; i < 24; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(top + 3, 88), m.Dark);
        }
    }

    private static void Planks(PixelCanvas c, int top, int bottom, InteriorMat m, RandomNumberGenerator r)
    {
        for (int x = 0; x < 32; x += 4)
        {
            c.Rect(x, top, 4, bottom - top, m.Mid);
            c.Rect(x, top, 1, bottom - top, m.Light);
            c.Rect(x + 3, top, 1, bottom - top, m.Dark);
            for (int g = 0; g < 4; g++)
            {
                c.Set(x + r.RandiRange(1, 2), r.RandiRange(top, bottom - 1), m.Dark);
            }
        }
    }

    private static void Blocks(PixelCanvas c, int top, int bottom, Color color, RandomNumberGenerator r)
    {
        for (int y = top; y < bottom; y += 8)
        {
            int offset = ((y - top) / 8 % 2) * 8;
            for (int x = -8; x < 32; x += 16)
            {
                int bx = x + offset;
                Color tone = color.Shadowed(r.RandfRange(0f, 0.12f));
                for (int px = bx; px < bx + 16; px++)
                {
                    for (int py = y; py < Math.Min(y + 8, bottom); py++)
                    {
                        c.Set(((px % 32) + 32) % 32, py, tone);
                    }
                }

                for (int px = bx; px < bx + 16; px++)
                {
                    int wx = ((px % 32) + 32) % 32;
                    c.Set(wx, y, color.Shadowed(0.35f));
                    c.Set(wx, y + 1, tone.Highlighted(0.1f));
                }

                int wedge = ((bx % 32) + 32) % 32;
                for (int py = y; py < Math.Min(y + 8, bottom); py++)
                {
                    c.Set(wedge, py, color.Shadowed(0.35f));
                }
            }
        }
    }

    private static void Brick(PixelCanvas c, int top, int bottom, Color color, RandomNumberGenerator r)
    {
        Color mortar = color.Mixed(InteriorPalette.Hex(0x9a9088), 0.55f).Shadowed(0.15f);
        c.Rect(0, top, 32, bottom - top, mortar);
        for (int y = top; y < bottom; y += 4)
        {
            int offset = ((y - top) / 4 % 2) * 4;
            for (int x = -4; x < 32; x += 8)
            {
                Color tone = color.Shadowed(r.RandfRange(-0.05f, 0.18f));
                for (int px = 1; px < 8; px++)
                {
                    int wx = (((x + offset + px) % 32) + 32) % 32;
                    c.Set(wx, y + 1, tone.Highlighted(0.12f));
                    c.Set(wx, y + 2, tone);
                    c.Set(wx, y + 3, tone.Shadowed(0.12f));
                }
            }
        }
    }

    private static void Stone(PixelCanvas c, RandomNumberGenerator r)
    {
        Color color = InteriorPalette.Hex(0x7a7678);
        Color mortar = InteriorPalette.Hex(0x4a4650);
        c.Rect(0, 6, 32, 84, mortar);
        int y = 6;
        int row = 0;
        while (y < 90)
        {
            int h = row % 2 == 0 ? 10 : 8;
            int x = row % 3 * 5;
            int[] widths = row % 2 == 0 ? [16, 16] : [10, 22 - 6, 6];
            int total = 0;
            foreach (int wid in widths)
            {
                total += wid;
            }

            int scale = 32 - total;
            int w0 = widths[0] + scale;
            int pos = x;
            foreach (int wid in new[] { w0 }.Concat(widths.Skip(1)))
            {
                Color tone = color.Shadowed(r.RandfRange(-0.04f, 0.2f));
                for (int px = 1; px < wid; px++)
                {
                    int wx = (pos + px) % 32;
                    for (int py = 1; py < h && y + py < 90; py++)
                    {
                        c.Set(wx, y + py, tone);
                    }

                    c.Set(wx, y + 1, tone.Highlighted(0.16f));
                    if (y + h - 1 < 90)
                    {
                        c.Set(wx, y + h - 1, tone.Shadowed(0.18f));
                    }
                }

                c.Set((pos + 1) % 32, y + 2, tone.Highlighted(0.12f));
                pos += wid;
            }

            y += h;
            row++;
        }
    }

    private static void Corrugated(PixelCanvas c, int top, int bottom, Color color, RandomNumberGenerator r)
    {
        for (int x = 0; x < 32; x += 4)
        {
            c.Rect(x, top, 1, bottom - top, color.Highlighted(0.16f));
            c.Rect(x + 1, top, 1, bottom - top, color);
            c.Rect(x + 2, top, 1, bottom - top, color.Shadowed(0.14f));
            c.Rect(x + 3, top, 1, bottom - top, color.Shadowed(0.28f));
        }

        for (int i = 0; i < 20; i++)
        {
            int rx = r.RandiRange(0, 31);
            int ry = r.RandiRange(top, bottom - 4);
            c.Rect(rx, ry, 1, r.RandiRange(1, 4), InteriorPalette.Hex(0x8a5a3a));
        }

        c.Rect(0, top + 24 - ((top + 24) % 1), 32, 1, color.Shadowed(0.3f));
    }

    private static void Plates(PixelCanvas c, RandomNumberGenerator r)
    {
        Color color = InteriorPalette.Hex(0x5a6068);
        c.Rect(0, 6, 32, 84, color);
        for (int y = 6; y < 90; y += 28)
        {
            c.Rect(0, y, 32, 1, color.Highlighted(0.2f));
            c.Rect(0, y + 1, 32, 1, color.Shadowed(0.35f));
            for (int x = 0; x < 32; x += 16)
            {
                c.Rect(x, y + 2, 1, 26, color.Shadowed(0.35f));
                c.Rect(x + 1, y + 2, 1, 26, color.Highlighted(0.12f));
                foreach (int ry in new[] { 4, 24 })
                {
                    c.Set(x + 4, y + ry, color.Highlighted(0.3f));
                    c.Set(x + 5, y + ry + 1, color.Shadowed(0.4f));
                    c.Set(x + 12, y + ry, color.Highlighted(0.3f));
                    c.Set(x + 13, y + ry + 1, color.Shadowed(0.4f));
                }
            }
        }

        for (int i = 0; i < 40; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(7, 89), color.Shadowed(0.15f));
        }
    }

    private static void Finish(PixelCanvas c, RandomNumberGenerator r, RoomType room)
    {
        for (int i = 0; i < 3; i++)
        {
            int x = r.RandiRange(2, 29);
            int len = r.RandiRange(10, 40);
            int top = r.RandiRange(6, 40);
            for (int y = top; y < Math.Min(88, top + len); y++)
            {
                Color color = c.Get(x, y);
                c.Put(x, y, color.Shadowed(y < top + 4 ? 0.1f : 0.06f));
            }
        }

        if (r.Randf() < 0.35f)
        {
            int cx = r.RandiRange(4, 26);
            int cy = r.RandiRange(20, 70);
            for (int i = 0; i < 7; i++)
            {
                c.Set(cx, cy, c.Get(cx, cy).Shadowed(0.4f));
                cx += r.RandiRange(-1, 1);
                cy += 1;
            }
        }

        for (int y = 7; y < 14; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                if (((x + y) & 1) == 0 || y < 9)
                {
                    c.Put(x, y, c.Get(x, y).Shadowed(0.14f - ((y - 7) * 0.015f)));
                }
            }
        }

        for (int y = 76; y < 90; y++)
        {
            if (y % 2 == 0)
            {
                for (int x = 0; x < 32; x++)
                {
                    c.Put(x, y, c.Get(x, y).Shadowed(0.09f));
                }
            }
        }

        // dim the whole tile toward a dusk indoor look
        for (int y = 6; y < 90; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                Color color = c.Get(x, y);
                float grey = (color.R + color.G + color.B) / 3f;
                c.Put(x, y, new Color(color.R + ((grey - color.R) * 0.12f), color.G + ((grey - color.G) * 0.12f), color.B + ((grey - color.B) * 0.1f), 1f).Shadowed(0.1f));
            }
        }

        bool dark = room is RoomType.Sanctuary or RoomType.Vault or RoomType.Bar or RoomType.Library;
        InteriorMat crown = InteriorMat.From(dark ? InteriorPalette.Hex(0x4a3a30) : InteriorPalette.Hex(0xb4aa94));
        c.Rect(0, 0, 32, 6, crown.Mid);
        c.Rect(0, 0, 32, 1, crown.Hi);
        c.Rect(0, 1, 32, 1, crown.Light);
        c.Rect(0, 3, 32, 1, crown.Dark);
        c.Rect(0, 4, 32, 1, crown.Deep);
        for (int x = 0; x < 32; x += 4)
        {
            c.Set(x, 2, crown.Dark);
            c.Set(x + 1, 2, crown.Dark.Shadowed(0.1f));
        }

        c.Rect(0, 5, 32, 1, crown.Deep.Shadowed(0.2f));
        InteriorMat baseboard = InteriorMat.From(dark ? InteriorPalette.Hex(0x3a2c26) : InteriorPalette.Hex(0xa09680));
        c.Rect(0, 90, 32, 6, baseboard.Mid);
        c.Rect(0, 90, 32, 1, baseboard.Hi);
        c.Rect(0, 91, 32, 1, baseboard.Light);
        c.Rect(0, 94, 32, 1, baseboard.Dark);
        c.Rect(0, 95, 32, 1, baseboard.Deep);
        for (int i = 0; i < 10; i++)
        {
            c.Set(r.RandiRange(0, 31), r.RandiRange(91, 94), baseboard.Dark);
        }
    }

    public static PixelCanvas Door(int seed, bool open)
    {
        PixelCanvas c = new(36, 56);
        RandomNumberGenerator r = InteriorPalette.Random(seed, 99);
        InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb4aa94), InteriorPalette.Hex(0x6a4a34), InteriorPalette.Hex(0x8a8c88)]));
        InteriorMat leaf = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a5a3c), InteriorPalette.Hex(0x5a6a7a), InteriorPalette.Hex(0x8a7a60), InteriorPalette.Hex(0x6a4a3a), InteriorPalette.Hex(0x5a6a58)]));
        c.Part(0, 0, 36, 56, frame);
        c.Rect(2, 8, 32, 48, frame.Dark);
        c.Rect(3, 9, 30, 47, frame.Deep);
        c.Part(8, 1, 20, 6, frame);
        // Unpowered exit sign: a dull dark green box with faded lettering.
        c.Rect(13, 2, 10, 4, InteriorPalette.Hex(0x1c3a2a));
        c.Rect(14, 3, 8, 2, InteriorPalette.Hex(0x264a36));
        c.Set(15, 3, InteriorPalette.Hex(0x6a7a6c));
        c.Set(17, 4, InteriorPalette.Hex(0x6a7a6c));
        c.Set(19, 3, InteriorPalette.Hex(0x6a7a6c));
        c.Set(21, 4, InteriorPalette.Hex(0x6a7a6c));
        if (open)
        {
            c.Rect(4, 10, 28, 46, InteriorPalette.Hex(0x161a2a));
            for (int y = 10; y < 56; y++)
            {
                float t = (y - 10) / 45f;
                Color glow = InteriorPalette.Hex(0x3a4a78).Mixed(InteriorPalette.Hex(0xd8905a), t * t);
                for (int x = 4; x < 32; x++)
                {
                    if (((x + y) & 1) == 0 || t < 0.5f)
                    {
                        c.Set(x, y, glow.Shadowed(0.35f - (t * 0.2f)));
                    }
                }
            }

            c.Rect(10, 40, 18, 16, InteriorPalette.Hex(0x2a2a3a).Mixed(InteriorPalette.Hex(0xd8905a), 0.2f));
            c.Rect(4, 52, 28, 4, InteriorPalette.Hex(0xd8a870));
            c.Polygon([new(4, 10), new(12, 13), new(12, 56), new(4, 56)], leaf.Dark);
            c.Rect(4, 10, 8, 1, leaf.Hi);
            c.Rect(5, 16, 5, 14, leaf.Mid);
            c.Rect(5, 34, 5, 18, leaf.Mid);
            c.Rect(11, 13, 1, 43, leaf.Deep);
            c.Knob(9, 36, InteriorPalette.Brass.Mid);
        }
        else
        {
            c.Part(4, 10, 28, 46, leaf);
            for (int row = 0; row < 2; row++)
            {
                int y = row == 0 ? 14 : 36;
                int h = row == 0 ? 18 : 16;
                for (int col = 0; col < 2; col++)
                {
                    int x = 8 + (col * 11);
                    c.Rect(x, y, 9, h, leaf.Dark);
                    c.Rect(x + 1, y + 1, 7, h - 2, leaf.Mid.Shadowed(0.04f));
                    c.Rect(x + 1, y + 1, 7, 1, leaf.Deep);
                    c.Rect(x + 1, y + 1, 1, h - 2, leaf.Deep);
                    c.Rect(x + 8 - 1, y + 2, 1, h - 3, leaf.Light);
                    c.Rect(x + 2, y + h - 2, 6, 1, leaf.Light);
                }
            }

            c.Knob(27, 34, InteriorPalette.Brass.Mid);
            c.Rect(27, 31, 2, 1, InteriorPalette.Brass.Dark);
            c.Rect(5, 51, 26, 4, leaf.Dark);
            c.Rect(5, 51, 26, 1, leaf.Light);
            c.Rect(5, 55, 26, 1, InteriorPalette.Hex(0x1c1620));
            c.Grime(4, 10, 28, 46, r, 0.1f, 0.07f);
        }

        c.Rect(0, 55, 36, 1, frame.Deep);
        c.Dust(0, 0, 36, 56, r, 0.2f);
        c.Seal();
        return c;
    }

    public static PixelCanvas Partition(int length, int seed)
    {
        int depth = Math.Max(0, length);
        PixelCanvas c = new(8, depth + 96);
        RandomNumberGenerator r = InteriorPalette.Random(seed, 55);
        InteriorMat plaster = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors).Mixed(InteriorPalette.Hex(0xb8b09c), 0.3f));
        InteriorMat trim = InteriorMat.From(plaster.Mid.Shadowed(0.38f));
        c.Rect(0, 0, 8, 96, plaster.Mid);
        c.Rect(1, 0, 1, 96, plaster.Light);
        c.Rect(2, 0, 1, 96, plaster.Mid.Highlighted(0.05f));
        c.Rect(6, 0, 1, 96, plaster.Dark);
        c.Rect(7, 0, 1, 96, plaster.Deep);
        c.Rect(0, 0, 8, 1, trim.Hi);
        c.Rect(0, 1, 8, 4, trim.Mid);
        c.Rect(1, 1, 1, 4, trim.Light);
        c.Rect(6, 1, 2, 4, trim.Dark);
        c.Rect(0, 5, 8, 1, trim.Deep);
        c.Rect(0, 90, 8, 6, trim.Mid);
        c.Rect(1, 90, 1, 6, trim.Light);
        c.Rect(6, 90, 2, 6, trim.Dark);
        c.Rect(0, 90, 8, 1, trim.Hi);
        c.Rect(0, 94, 8, 1, trim.Dark);
        for (int i = 0; i < 40; i++)
        {
            c.Set(r.RandiRange(2, 5), r.RandiRange(7, 88), r.Randf() < 0.6f ? plaster.Dark : plaster.Light);
        }

        if (depth > 0)
        {
            c.Rect(0, 96, 8, depth, trim.Mid);
            c.Rect(1, 96, 6, depth, plaster.Light.Highlighted(0.1f));
            c.Rect(1, 96, 6, 1, plaster.Dark);
            c.Rect(0, 96, 1, depth, trim.Dark);
            c.Rect(7, 96, 1, depth, trim.Deep);
            c.Rect(1, 97, 1, Math.Max(0, depth - 1), plaster.Hi);
            for (int i = 0; i < depth / 2; i++)
            {
                c.Set(r.RandiRange(2, 5), 98 + r.RandiRange(0, Math.Max(0, depth - 3)), plaster.Mid);
            }
        }

        for (int y = 7; y < 14; y += 2)
        {
            c.Rect(2, y, 4, 1, plaster.Dark);
        }

        c.Seal();
        return c;
    }
}
