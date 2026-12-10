namespace Markwardt.ZombieSurvival;

internal static partial class DistrictDecor
{
    private static readonly InteriorMat stone = InteriorMat.Hex(0x9a968c);

    public static void PumpUnit(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat motor = PickMat(r, 0x3a5a8a, 0x4a6a60, 0x6a4a3a);
        InteriorMat casing = PickMat(r, 0x4a7a5a, 0x7a5a42, 0x6a6a72);
        c.Part(2, 34, 48, 8, InteriorPalette.DarkSteel);
        c.Part(4, 14, 24, 21, motor);
        for (int x = 7; x < 26; x += 3)
        {
            c.Rect(x, 16, 1, 17, motor.Deep);
        }

        c.Part(28, 22, 5, 7, InteriorPalette.Steel);
        c.Ellipse(31, 12, 18, 22, casing.Deep);
        c.Ellipse(32, 13, 16, 20, casing.Mid);
        c.Ellipse(36, 19, 8, 8, casing.Dark);
        c.Ellipse(38, 21, 4, 4, InteriorPalette.Steel.Mid);
        c.Part(37, 0, 9, 14, InteriorPalette.Steel);
        c.Rect(35, 4, 13, 2, InteriorPalette.Steel.Dark);
        c.Rect(11, 12, 2, 2, InteriorPalette.Steel.Dark);
        c.Ellipse(8, 6, 7, 7, InteriorPalette.Enamel.Light);
        c.Rect(11, 8, 1, 3, InteriorPalette.Hex(0xb8403a));
        c.Dots(0, 0, 52, 42, InteriorPalette.Stain, 6, r);
        c.Dots(0, 10, 52, 32, Rust, 6, r);
        Weather(c, r);
    }

    public static void Transformer(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x7a7e86, 0x6a7a70, 0x8a8a8c);
        InteriorMat ceramic = InteriorMat.Hex(0x8a5a3a);
        c.Part(0, 56, 56, 4, InteriorPalette.DarkSteel);
        c.Part(2, 16, 52, 42, body);
        for (int x = 6; x < 50; x += 4)
        {
            c.Rect(x, 22, 2, 30, body.Dark);
            c.Rect(x, 22, 1, 30, body.Light);
        }

        foreach (int x in new[] { 8, 25, 42 })
        {
            c.Part(x, 3, 7, 15, ceramic);
            for (int y = 5; y < 16; y += 3)
            {
                c.Rect(x - 1, y, 9, 1, ceramic.Light);
            }

            c.Rect(x + 2, 0, 3, 3, InteriorPalette.Steel.Mid);
        }

        c.Part(20, 44, 16, 11, InteriorPalette.Hex(0xe0b830));
        c.Polygon([new(28, 46), new(33, 54), new(23, 54)], InteriorPalette.Plastic.Deep);
        c.Rect(28, 49, 1, 3, InteriorPalette.Hex(0xe0b830));
        c.Dots(0, 0, 56, 60, InteriorPalette.Stain, 8, r);
        Weather(c, r);
    }

    public static void ValveWheel(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 19, 28, 8, InteriorPalette.Steel);
        c.Part(10, 14, 8, 12, InteriorMat.From(InteriorPalette.Steel.Dark));
        c.Rect(13, 8, 2, 7, InteriorPalette.Steel.Light);
        InteriorMat red = InteriorMat.Hex(0xb8403a);
        c.Ellipse(4, 1, 20, 12, red.Deep);
        c.Ellipse(5, 2, 18, 10, red.Mid);
        Transparent(c, 8, 4, 12, 6);
        c.Rect(13, 2, 2, 10, red.Mid);
        c.Rect(5, 6, 18, 2, red.Dark);
        c.Rect(3, 18, 3, 10, InteriorPalette.Steel.Dark);
        c.Rect(22, 18, 3, 10, InteriorPalette.Steel.Dark);
        c.Dots(0, 0, 28, 28, Rust, 4, r);
        Weather(c, r);
    }

    private static void Transparent(PixelCanvas c, int x, int y, int w, int h)
    {
        float cx = x + (w / 2f);
        float cy = y + (h / 2f);
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                float nx = (px + 0.5f - cx) / (w / 2f);
                float ny = (py + 0.5f - cy) / (h / 2f);
                if ((nx * nx) + (ny * ny) <= 1f)
                {
                    c.Put(px, py, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    public static void BreakerCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x6a7a70, 0x7a7e86, 0x5f6670);
        c.Part(0, 0, 46, 66, body);
        c.Rect(23, 2, 1, 62, body.Deep);
        for (int side = 0; side < 2; side++)
        {
            int x = 4 + (side * 23);
            c.Rect(x, 6, 16, 12, body.Dark);
            for (int y = 8; y < 16; y += 2)
            {
                c.Rect(x + 2, y, 12, 1, body.Deep);
            }

            c.Rect(x + (side == 0 ? 14 : 0), 30, 2, 8, InteriorPalette.Steel.Light);
        }

        c.Part(17, 42, 12, 10, InteriorPalette.Hex(0xe0b830));
        c.Polygon([new(23, 43), new(28, 51), new(18, 51)], InteriorPalette.Plastic.Deep);
        c.Rect(23, 46, 1, 3, InteriorPalette.Hex(0xe0b830));
        c.Part(20, 24, 6, 5, InteriorPalette.Brass);
        c.Rect(2, 66, 6, 2, body.Deep);
        c.Rect(38, 66, 6, 2, body.Deep);
        c.Dots(0, 0, 46, 68, Rust, 5, r);
        Weather(c, r);
    }

    public static void LifeRingRack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 30, 30, wood);
        c.Ellipse(3, 3, 24, 24, InteriorPalette.Hex(0xb8403a));
        c.Ellipse(3, 3, 23, 23, InteriorPalette.Hex(0xd8d4c8));
        Transparent(c, 9, 9, 12, 12);
        c.Part(3, 12, 6, 6, InteriorPalette.Hex(0xb8403a));
        c.Part(21, 12, 6, 6, InteriorPalette.Hex(0xb8403a));
        c.Part(12, 3, 6, 6, InteriorPalette.Hex(0xb8403a));
        c.Part(12, 21, 6, 6, InteriorPalette.Hex(0xb8403a));
        c.Rect(13, 0, 4, 2, InteriorPalette.Steel.Mid);
        c.Dots(0, 0, 30, 30, InteriorPalette.Stain, 3, r);
        Weather(c, r);
    }

    public static void PipeManifold(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pipe = PickMat(r, 0x7f8996, 0x4a6a8a, 0x6a7a70);
        InteriorMat accent = PickMat(r, 0xb8403a, 0xb8963c, 0x4a7a5a);
        c.Part(0, 2, 78, 8, pipe);
        c.Part(0, 26, 78, 8, accent);
        c.Part(0, 50, 78, 7, pipe);
        foreach (int x in new[] { 10, 34, 56 })
        {
            c.Part(x, 8, 8, 48, pipe);
            c.Part(x - 2, 6, 12, 3, InteriorPalette.DarkSteel);
            c.Part(x - 2, 30, 12, 3, InteriorPalette.DarkSteel);
            c.Part(x - 2, 53, 12, 3, InteriorPalette.DarkSteel);
        }

        foreach (int x in new[] { 22, 46, 68 })
        {
            c.Ellipse(x - 4, 14, 9, 9, InteriorMat.Hex(0xb8403a).Mid);
            c.Rect(x, 12, 1, 12, InteriorPalette.Steel.Light);
            c.Rect(x - 4, 18, 9, 1, InteriorPalette.Steel.Light);
        }

        c.Rect(64, 42, 2, 2, InteriorPalette.Steel.Dark);
        c.Part(66, 40, 8, 6, InteriorPalette.Enamel);
        c.Dots(0, 0, 78, 58, InteriorPalette.Stain, 8, r);
        c.Dots(0, 0, 78, 58, Rust, 6, r);
        Weather(c, r);
    }

    public static void SirenCabinet(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = PickMat(r, 0x5f6670, 0x5a6a5e, 0x6a6258);
        c.Part(0, 22, 42, 44, body);
        c.Rect(2, 24, 38, 2, body.Light);
        c.Part(4, 30, 34, 26, InteriorMat.From(body.Dark));
        c.Rect(21, 30, 1, 26, body.Deep);
        c.Ellipse(8, 36, 9, 9, InteriorPalette.Enamel.Light);
        c.Rect(12, 38, 1, 4, InteriorPalette.Hex(0xb8403a));
        c.Knob(26, 38, InteriorPalette.Hex(0xe04a3a));
        c.Knob(32, 38, InteriorPalette.Hex(0x4ae06a));
        c.Rect(24, 46, 12, 1, InteriorPalette.Steel.Dark);
        c.Part(14, 58, 14, 6, InteriorPalette.Hex(0xe0b830));
        c.Polygon([new(10, 20), new(32, 20), new(36, 6), new(6, 6)], InteriorPalette.Steel.Dark);
        c.Polygon([new(13, 20), new(29, 20), new(32, 8), new(10, 8)], InteriorPalette.Steel.Mid);
        c.Ellipse(4, 2, 34, 8, InteriorPalette.Steel.Light);
        c.Ellipse(8, 4, 26, 5, Hollow);
        c.Rect(19, 20, 4, 3, InteriorPalette.DarkSteel.Mid);
        c.Rect(2, 66, 5, 2, body.Deep);
        c.Rect(35, 66, 5, 2, body.Deep);
        Weather(c, r);
    }

    public static void ArchiveShelf(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = PickMat(r, 0x5f4030, 0x6d5a40, 0x76412f);
        c.Part(0, 0, 66, 74, wood);
        for (int level = 0; level < 4; level++)
        {
            int y = 4 + (level * 17);
            c.Rect(3, y, 60, 14, wood.Deep);
            if (level % 2 == 0)
            {
                for (int x = 5; x < 60; x += 14)
                {
                    c.Part(x, y + 2, 12, 12, InteriorMat.Hex(0x8a8a7a));
                    c.Rect(x + 2, y + 5, 8, 4, InteriorPalette.Hex(0xe0d8c0));
                }
            }
            else
            {
                c.Books(4, y, 58, 14, r, false);
            }

            c.Rect(2, y + 14, 62, 2, wood.Light);
        }

        c.Rect(2, 72, 5, 2, wood.Deep);
        c.Rect(59, 72, 5, 2, wood.Deep);
        Weather(c, r);
    }

    public static void CivilMapTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = PickMat(r, 0x5f4030, 0x76412f);
        c.Part(4, 19, 6, 15, wood);
        c.Part(70, 19, 6, 15, wood);
        c.Part(0, 13, 80, 7, wood);
        c.Polygon([new(7, 2), new(73, 2), new(79, 13), new(1, 13)], InteriorPalette.Hex(0xcfc09a));
        c.Line(12, 9, 28, 4, InteriorPalette.Hex(0x6a4a2a));
        c.Line(28, 4, 44, 9, InteriorPalette.Hex(0x6a4a2a));
        c.Line(44, 9, 62, 5, InteriorPalette.Hex(0x6a4a2a));
        c.Rect(30, 6, 18, 1, InteriorPalette.Hex(0x4a78b0));
        for (int i = 0; i < 5; i++)
        {
            int x = 10 + (i * 13);
            c.Rect(x, 4, 1, 4, InteriorPalette.Steel.Dark);
            c.Rect(x + 1, 4, 3, 2, i % 2 == 0 ? InteriorPalette.Hex(0xb8403a) : InteriorPalette.Hex(0x3a6aa0));
        }

        c.Part(36, 21, 8, 3, InteriorPalette.Brass);
        c.Rect(6, 20, 68, 2, wood.Dark);
        Weather(c, r);
    }

    public static void StonePillar(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(0, 76, 26, 8, stone);
        c.Part(4, 10, 18, 67, stone);
        for (int x = 7; x < 21; x += 3)
        {
            c.Rect(x, 12, 1, 63, stone.Dark);
            c.Rect(x + 1, 12, 1, 63, stone.Light);
        }

        c.Part(0, 0, 26, 10, stone);
        c.Rect(2, 6, 22, 1, stone.Deep);
        c.Part(2, 70, 22, 6, stone);
        for (int i = 0; i < 4; i++)
        {
            StoneCrack(c, r);
        }

        c.Dots(0, 0, 26, 84, InteriorPalette.Hex(0x6a8a5a), 5, r);
        Weather(c, r);
    }

    private static void StoneCrack(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = r.RandiRange(5, c.Width - 6);
        int y = r.RandiRange(12, c.Height - 20);
        int length = r.RandiRange(4, 9);
        for (int i = 0; i < length; i++)
        {
            c.Set(x + (r.RandiRange(-1, 1)), y + i, stone.Deep);
        }
    }

    public static void StoneBust(PixelCanvas c, RandomNumberGenerator r)
    {
        c.Part(2, 34, 20, 18, stone);
        c.Rect(0, 32, 24, 3, stone.Light);
        c.Rect(0, 49, 24, 3, stone.Dark);
        c.Polygon([new(3, 32), new(8, 26), new(16, 26), new(21, 32)], stone.Mid);
        c.Part(9, 19, 6, 9, stone);
        c.Ellipse(6, 4, 12, 17, stone.Dark);
        c.Ellipse(6, 4, 11, 16, stone.Mid);
        c.Rect(9, 10, 2, 1, stone.Deep);
        c.Rect(13, 10, 2, 1, stone.Deep);
        c.Rect(11, 12, 2, 4, stone.Dark);
        c.Rect(9, 17, 6, 1, stone.Deep);
        c.Rect(7, 4, 3, 3, stone.Hi);
        c.Dots(0, 0, 24, 52, InteriorPalette.Hex(0x6a8a5a), 4, r);
        Weather(c, r);
    }

    public static void OrnateChest(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = PickMat(r, 0x5f4030, 0x76412f, 0x6d5a40);
        c.Part(0, 11, 42, 16, wood);
        c.Round(1, 2, 40, 12, wood);
        c.Rect(2, 12, 38, 1, wood.Deep);
        foreach (int x in new[] { 4, 17, 37 })
        {
            c.Rect(x, 2, 2, 25, InteriorPalette.Brass.Mid);
            c.Rect(x, 2, 1, 25, InteriorPalette.Brass.Light);
        }

        c.Part(19, 9, 6, 8, InteriorPalette.Brass);
        c.Rect(21, 12, 2, 3, Hollow);
        c.Rect(0, 26, 4, 2, InteriorPalette.Brass.Dark);
        c.Rect(38, 26, 4, 2, InteriorPalette.Brass.Dark);
        Weather(c, r);
    }

    public static void HeraldicBanner(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat cloth = PickMat(r, 0x8a3434, 0x2f4a6a, 0x3a5a3a);
        c.Rect(0, 0, 30, 3, InteriorPalette.Brass.Mid);
        c.Rect(0, 0, 30, 1, InteriorPalette.Brass.Light);
        c.Rect(0, 0, 3, 5, InteriorPalette.Brass.Dark);
        c.Rect(27, 0, 3, 5, InteriorPalette.Brass.Dark);
        c.Polygon([new(2, 3), new(28, 3), new(28, 54), new(15, 58), new(2, 54)], cloth.Mid);
        c.Rect(2, 3, 2, 51, cloth.Light);
        c.Rect(26, 3, 2, 51, cloth.Dark);
        c.Polygon([new(9, 14), new(21, 14), new(21, 28), new(15, 34), new(9, 28)], InteriorPalette.Brass.Mid);
        c.Polygon([new(11, 16), new(19, 16), new(19, 27), new(15, 31), new(11, 27)], cloth.Dark);
        c.Rect(14, 18, 2, 9, InteriorPalette.Brass.Light);
        c.Rect(12, 21, 6, 2, InteriorPalette.Brass.Light);
        c.Rect(4, 44, 22, 1, InteriorPalette.Brass.Mid);
        c.Dots(0, 0, 30, 58, InteriorPalette.Stain, 6, r);
        Weather(c, r);
    }
}
