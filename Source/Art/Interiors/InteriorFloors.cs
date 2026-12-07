namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the 32 x 32 floor tiles and contact shadows.</summary>
internal static class InteriorFloors
{
    public static PixelCanvas Floor(RoomType room, int seed)
    {
        PixelCanvas c = new(32, 32);
        RandomNumberGenerator r = InteriorPalette.Random(seed, (int)room + 40);
        switch (room)
        {
            case RoomType.Kitchen:
            case RoomType.Laundry:
            case RoomType.Shop:
                Checker(c, r, room == RoomType.Shop);
                break;
            case RoomType.Bathroom:
            case RoomType.Medical:
                Tile(c, r, room == RoomType.Medical ? InteriorPalette.Hex(0xa8b4ac) : InteriorPalette.Hex(0x9aa4a8));
                break;
            case RoomType.Office:
            case RoomType.Lobby:
            case RoomType.Bedroom:
                Carpet(c, r, room);
                break;
            case RoomType.Classroom:
                Tile(c, r, InteriorPalette.Hex(0xa89e84));
                break;
            case RoomType.Storage:
            case RoomType.Garage:
            case RoomType.Workshop:
            case RoomType.Cell:
            case RoomType.Vault:
                Concrete(c, r, room);
                break;
            case RoomType.Sanctuary:
            case RoomType.Manor:
                Slabs(c, r);
                break;
            default:
                Wood(c, r, room == RoomType.Bar || room == RoomType.Library);
                break;
        }

        return c;
    }

    private static void Put(PixelCanvas c, int x, int y, Color color)
        => c.Put(((x % 32) + 32) % 32, ((y % 32) + 32) % 32, color);

    private static void Wood(PixelCanvas c, RandomNumberGenerator r, bool dark)
    {
        Color baseColor = dark ? InteriorPalette.Hex(0x5a3e2c) : InteriorPalette.Pick(r, [InteriorPalette.Hex(0x8a6a48), InteriorPalette.Hex(0x9a7a56), InteriorPalette.Hex(0x7a5a40)]);
        for (int row = 0; row < 4; row++)
        {
            int y = row * 8;
            int shift = r.RandiRange(0, 31);
            Color tone = baseColor.Shadowed(r.RandfRange(-0.05f, 0.1f));
            for (int x = 0; x < 32; x++)
            {
                int seg = x < (32 - shift) % 32 ? 0 : 1;
                Color plank = seg == 0 ? tone : tone.Shadowed(0.06f).Highlighted(0.02f);
                for (int py = 0; py < 8; py++)
                {
                    c.Put(x, y + py, plank);
                }

                c.Put(x, y, plank.Highlighted(0.14f));
                c.Put(x, y + 7, plank.Shadowed(0.35f));
                if (((x * 7) + (row * 5) + (seg * 3)) % 11 == 0)
                {
                    c.Put(x, y + r.RandiRange(2, 5), plank.Shadowed(0.1f));
                }
            }

            for (int py = 0; py < 8; py++)
            {
                Put(c, 32 - shift, y + py, baseColor.Shadowed(0.4f));
            }

            for (int g = 0; g < 8; g++)
            {
                Put(c, r.RandiRange(0, 31), y + r.RandiRange(2, 5), baseColor.Shadowed(0.12f));
                Put(c, r.RandiRange(0, 31), y + r.RandiRange(1, 5), baseColor.Highlighted(0.08f));
            }
        }
    }

    private static void Checker(PixelCanvas c, RandomNumberGenerator r, bool bright)
    {
        Color a = bright ? InteriorPalette.Hex(0xb4b0a0) : InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa8a494), InteriorPalette.Hex(0xa0aca4)]);
        Color b = bright ? InteriorPalette.Hex(0x6a7a8a) : InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a4a50), InteriorPalette.Hex(0x7a4a44), InteriorPalette.Hex(0x4a5a6a)]);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                bool light = ((x / 8) + (y / 8)) % 2 == 0;
                Color tone = light ? a : b;
                if (x % 8 == 0 || y % 8 == 0)
                {
                    tone = tone.Highlighted(0.08f);
                }

                if (x % 8 == 7 || y % 8 == 7)
                {
                    tone = tone.Shadowed(0.14f);
                }

                c.Put(x, y, tone);
            }
        }

        for (int i = 0; i < 40; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, c.Get(x, y).Shadowed(0.1f));
        }

        for (int i = 0; i < 2; i++)
        {
            int sx = r.RandiRange(2, 26);
            int sy = r.RandiRange(2, 26);
            for (int k = 0; k < 5; k++)
            {
                c.Put(sx + k, sy + (k / 3), c.Get(sx + k, sy + (k / 3)).Shadowed(0.2f));
            }
        }
    }

    private static void Tile(PixelCanvas c, RandomNumberGenerator r, Color color)
    {
        for (int ty = 0; ty < 2; ty++)
        {
            for (int tx = 0; tx < 2; tx++)
            {
                Color tone = color.Shadowed(r.RandfRange(0f, 0.1f));
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Color px = tone;
                        if (x == 0 || y == 0)
                        {
                            px = color.Shadowed(0.38f);
                        }
                        else if (x == 1 || y == 1)
                        {
                            px = tone.Highlighted(0.14f);
                        }
                        else if (x == 15 || y == 15)
                        {
                            px = tone.Shadowed(0.1f);
                        }

                        c.Put((tx * 16) + x, (ty * 16) + y, px);
                    }
                }

                c.Put((tx * 16) + 4, (ty * 16) + 4, tone.Highlighted(0.2f));
                c.Put((tx * 16) + 5, (ty * 16) + 4, tone.Highlighted(0.12f));
            }
        }

        for (int i = 0; i < 40; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, c.Get(x, y).Shadowed(0.08f));
        }
    }

    private static void Carpet(PixelCanvas c, RandomNumberGenerator r, RoomType room)
    {
        Color color = room == RoomType.Office ? InteriorPalette.Hex(0x586470) : (room == RoomType.Lobby ? InteriorPalette.Hex(0x6a4a4a) : InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a6a5a), InteriorPalette.Hex(0x5a6a6a), InteriorPalette.Hex(0x6a5a70)]));
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                c.Put(x, y, ((x + y) & 1) == 0 ? color : color.Shadowed(0.04f));
            }
        }

        for (int i = 0; i < 260; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, r.Randf() < 0.5f ? color.Shadowed(0.13f) : color.Highlighted(0.1f));
        }

        for (int y = 0; y < 32; y += 16)
        {
            for (int x = 0; x < 32; x++)
            {
                if (x % 4 != 0)
                {
                    c.Put(x, y, color.Shadowed(0.18f));
                }
            }
        }

        if (r.Randf() < 0.6f)
        {
            int sx = r.RandiRange(4, 22);
            int sy = r.RandiRange(4, 22);
            c.Ellipse(sx, sy, 6, 4, color.Shadowed(0.2f));
            c.Ellipse(sx + 1, sy + 1, 3, 2, color.Shadowed(0.28f));
        }
    }

    private static void Concrete(PixelCanvas c, RandomNumberGenerator r, RoomType room)
    {
        Color color = room == RoomType.Vault ? InteriorPalette.Hex(0x6a6e74) : InteriorPalette.Hex(0x7e7e80);
        c.Rect(0, 0, 32, 32, color);
        for (int i = 0; i < 220; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, r.Randf() < 0.55f ? color.Shadowed(0.1f) : color.Highlighted(0.08f));
        }

        for (int x = 0; x < 32; x++)
        {
            c.Put(x, 0, color.Shadowed(0.2f));
        }

        for (int y = 0; y < 32; y++)
        {
            c.Put(0, y, color.Shadowed(0.2f));
        }

        int cx = r.RandiRange(4, 26);
        int cy = r.RandiRange(4, 26);
        for (int i = 0; i < 12; i++)
        {
            Put(c, cx, cy, color.Shadowed(0.4f));
            cx += r.RandiRange(-1, 1);
            cy += r.RandiRange(0, 1) == 0 ? 0 : 1;
            cx += 1;
        }

        if (room is RoomType.Garage or RoomType.Workshop)
        {
            int ox = r.RandiRange(6, 20);
            int oy = r.RandiRange(6, 20);
            c.Ellipse(ox, oy, 8, 5, InteriorPalette.Hex(0x34303a));
            c.Ellipse(ox + 2, oy + 1, 3, 2, InteriorPalette.Hex(0x4a4650));
        }
    }

    private static void Slabs(PixelCanvas c, RandomNumberGenerator r)
    {
        Color color = InteriorPalette.Hex(0x7a7478);
        for (int ty = 0; ty < 2; ty++)
        {
            for (int tx = 0; tx < 2; tx++)
            {
                Color tone = (tx + ty) % 2 == 0 ? color : color.Shadowed(0.1f);
                tone = tone.Shadowed(r.RandfRange(0f, 0.06f));
                for (int y = 0; y < 16; y++)
                {
                    for (int x = 0; x < 16; x++)
                    {
                        Color px = tone;
                        if (x == 0 || y == 0)
                        {
                            px = color.Shadowed(0.45f);
                        }
                        else if (x == 1 || y == 1)
                        {
                            px = tone.Highlighted(0.12f);
                        }

                        c.Put((tx * 16) + x, (ty * 16) + y, px);
                    }
                }
            }
        }

        for (int i = 0; i < 90; i++)
        {
            int x = r.RandiRange(0, 31);
            int y = r.RandiRange(0, 31);
            c.Put(x, y, c.Get(x, y).Shadowed(0.09f));
        }
    }

    public static PixelCanvas Shadow(int width)
    {
        int height = Math.Max(2, width / 4);
        PixelCanvas c = new(width, height);
        Color ink = InteriorPalette.Hex(0x14101a);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = (x + 0.5f - (width / 2f)) / (width / 2f);
                float ny = (y + 0.5f - (height / 2f)) / (height / 2f);
                float d = MathF.Sqrt((nx * nx) + (ny * ny));
                if (d < 0.5f)
                {
                    c.Put(x, y, ink.WithAlpha(0.42f));
                }
                else if (d < 0.78f)
                {
                    c.Put(x, y, ((x + y) & 1) == 0 ? ink.WithAlpha(0.36f) : ink.WithAlpha(0.2f));
                }
                else if (d < 1f && ((x + y) & 1) == 0 && x % 2 == 0)
                {
                    c.Put(x, y, ink.WithAlpha(0.22f));
                }
            }
        }

        return c;
    }
}
