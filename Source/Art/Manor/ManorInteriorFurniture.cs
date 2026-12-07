namespace Markwardt.ZombieSurvival;

/// <summary>Painters for the furniture of the manor interior, each standing on the bottom row.</summary>
internal static class ManorInteriorFurniture
{
    private static Color Mahogany => ManorInteriorRoom.Mahogany;

    private static Color MahoganyLight => ManorInteriorRoom.MahoganyLight;

    private static Color MahoganyDark => ManorInteriorRoom.MahoganyDark;

    private static Color Gold => ManorInteriorRoom.Gold;

    private static Color GoldLight => ManorInteriorRoom.GoldLight;

    private static Color GoldDark => ManorInteriorRoom.GoldDark;

    public static PixelCanvas BanquetTable(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(128, 40);
        Color cloth = ManorPalette.Hex(0xe0d6bc);
        // legs
        foreach (int x in new[] { 6, 114 })
        {
            canvas.Rect(x, 28, 6, 12, MahoganyDark);
            canvas.Rect(x, 28, 2, 12, MahoganyLight);
            canvas.Rect(x - 1, 37, 8, 3, Mahogany);
            canvas.Rect(x - 1, 37, 8, 1, MahoganyLight);
        }

        canvas.Rect(12, 30, 104, 3, MahoganyDark);
        // tablecloth
        canvas.Rect(2, 14, 124, 3, cloth.Highlighted(0.3f));
        canvas.Rect(2, 17, 124, 12, cloth);
        for (int px = 4; px < 124; px += 6)
        {
            canvas.Rect(px, 18, 1, 10, cloth.Shadowed(0.1f));
            canvas.Rect(px + 1, 18, 1, 9, cloth.Highlighted(0.1f));
        }

        for (int px = 2; px < 126; px++)
        {
            int hem = 29 + ((px / 6) % 2);
            canvas.Rect(px, hem - 1, 1, 1, cloth.Shadowed(0.25f));
        }

        canvas.Rect(2, 26, 124, 1, ManorPalette.Hex(0xa83a46));
        canvas.Rect(2, 27, 124, 1, ManorPalette.Hex(0xc8a050));
        canvas.Rect(2, 28, 124, 1, ManorPalette.Hex(0xa83a46));
        canvas.Rect(122, 17, 4, 12, cloth.Shadowed(0.2f));
        // candelabras
        foreach (int x in new[] { 22, 64, 106 })
        {
            canvas.Rect(x, 6, 2, 8, Gold);
            canvas.Rect(x - 3, 12, 8, 2, GoldDark);
            canvas.Rect(x - 4, 5, 10, 1, Gold);
            foreach (int dx in new[] { -4, 0, 4 })
            {
                canvas.Rect(x + dx, 1, 2, 5, ManorPalette.Hex(0xe8dcb8));
                canvas.Set(x + dx, 0, ManorPalette.Glow);
                canvas.Set(x + dx, -1, ManorPalette.GlowWarm);
            }

            ManorParts.Halo(canvas, x + 1, 4, 12, ManorPalette.Glow, 0.35f);
        }

        // plates and food
        foreach (int x in new[] { 8, 36, 44, 84, 92, 116 })
        {
            canvas.Rect(x, 11, 10, 3, ManorPalette.Hex(0xf2ede0));
            canvas.Rect(x + 1, 10, 8, 1, ManorPalette.Hex(0xd8d0c0));
            canvas.Rect(x + 3, 9, 4, 2, ManorPalette.Hex(0xb06a3a));
            canvas.Rect(x, 13, 10, 1, ManorPalette.Hex(0xb8b0a0));
        }

        // roast, fruit bowl, bread and wine
        canvas.Rect(52, 8, 14, 6, ManorPalette.Outline);
        canvas.Rect(53, 7, 12, 6, ManorPalette.Hex(0xa8602c));
        canvas.Rect(53, 7, 12, 2, ManorPalette.Hex(0xd08a42));
        canvas.Rect(55, 9, 3, 2, ManorPalette.Hex(0x6a3a1c));
        canvas.Rect(50, 12, 18, 2, ManorPalette.Hex(0xd8d0c0));
        canvas.Rect(72, 9, 8, 5, Gold);
        canvas.Rect(73, 6, 2, 3, ManorPalette.Hex(0xc03a3a));
        canvas.Rect(75, 7, 2, 2, ManorPalette.Hex(0x8ab048));
        canvas.Rect(77, 6, 2, 3, ManorPalette.Hex(0x9a4a8a));
        canvas.Ellipse(28, 9, 6, 5, ManorPalette.Hex(0xc89a58));
        canvas.Rect(100, 6, 3, 8, ManorPalette.Hex(0x2a4a30));
        canvas.Rect(101, 3, 1, 3, ManorPalette.Hex(0x2a4a30));
        canvas.Set(100, 7, ManorPalette.Hex(0x5a8a58));
        foreach (int x in new[] { 14, 40, 88, 112 })
        {
            canvas.Rect(x, 8, 3, 3, ManorPalette.Hex(0xd8e0f0).WithAlpha(0.85f));
            canvas.Rect(x + 1, 6, 1, 2, ManorPalette.Hex(0xd8e0f0).WithAlpha(0.85f));
            canvas.Set(x + 1, 9, ManorPalette.Hex(0x8a2a3a));
        }

        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Armchair(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(36, 40);
        Color velvet = ManorPalette.Hex(0x7a2a3c);
        // legs
        foreach (int x in new[] { 3, 29 })
        {
            canvas.Rect(x, 33, 4, 7, MahoganyDark);
            canvas.Rect(x, 33, 1, 7, MahoganyLight);
        }

        // back with wings
        canvas.Rect(4, 2, 28, 22, velvet.Shadowed(0.1f));
        canvas.Rect(8, 0, 20, 4, velvet.Shadowed(0.05f));
        canvas.Rect(8, 0, 20, 1, velvet.Highlighted(0.2f));
        canvas.Rect(4, 8, 6, 18, velvet.Shadowed(0.2f));
        canvas.Rect(26, 8, 6, 18, velvet.Shadowed(0.3f));
        canvas.Rect(4, 6, 2, 3, velvet.Highlighted(0.2f));
        // tufting buttons
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int bx = 12 + (col * 4) + (row % 2) * 2;
                int by = 5 + (row * 6);
                canvas.Set(bx, by, velvet.Shadowed(0.4f));
                canvas.Set(bx + 1, by - 1, velvet.Highlighted(0.25f));
                canvas.Set(bx, by + 2, velvet.Shadowed(0.2f));
            }
        }

        // arms and seat
        canvas.Rect(1, 20, 8, 14, velvet);
        canvas.Rect(1, 20, 8, 3, velvet.Highlighted(0.2f));
        canvas.Rect(1, 20, 2, 14, velvet.Highlighted(0.1f));
        canvas.Rect(27, 20, 8, 14, velvet.Shadowed(0.2f));
        canvas.Rect(27, 20, 8, 3, velvet.Highlighted(0.05f));
        canvas.Rect(9, 24, 18, 10, velvet.Highlighted(0.05f));
        canvas.Rect(9, 24, 18, 2, velvet.Highlighted(0.25f));
        canvas.Rect(9, 32, 18, 2, velvet.Shadowed(0.3f));
        canvas.Rect(9, 28, 18, 1, velvet.Shadowed(0.15f));
        canvas.Rect(0, 33, 36, 1, MahoganyDark);
        canvas.Rect(2, 32, 32, 1, Gold);
        for (int px = 3; px < 34; px += 3)
        {
            canvas.Set(px, 32, GoldDark);
        }

        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Bookcase(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(48, 90);
        canvas.Rect(0, 0, 48, 90, MahoganyDark);
        // cornice
        canvas.Rect(0, 0, 48, 6, Mahogany);
        canvas.Rect(0, 0, 48, 2, MahoganyLight.Highlighted(0.1f));
        canvas.Rect(0, 4, 48, 2, MahoganyDark);
        for (int px = 2; px < 46; px += 4)
        {
            canvas.Rect(px, 2, 2, 2, MahoganyLight);
        }

        Color[] spines =
        [
            ManorPalette.Hex(0x6a2430), ManorPalette.Hex(0x2a4a5a), ManorPalette.Hex(0x4a5a2a), ManorPalette.Hex(0x8a6a2a),
            ManorPalette.Hex(0x3a2a4a), ManorPalette.Hex(0x7a3a22), ManorPalette.Hex(0x2a3a2a), ManorPalette.Hex(0x9a8a62),
        ];
        int shelfCount = 5;
        for (int shelf = 0; shelf < shelfCount; shelf++)
        {
            int y = 8 + (shelf * 14);
            canvas.Rect(3, y, 42, 12, ManorPalette.Hex(0x1e1210));
            int x = 4;
            while (x < 43)
            {
                int bw = random.RandiRange(2, 4);
                int bh = random.RandiRange(7, 11);
                if (x + bw > 43)
                {
                    break;
                }

                if (random.Randf() < 0.06f)
                {
                    x += random.RandiRange(2, 4);
                    continue;
                }

                Color spine = spines[random.RandiRange(0, spines.Length - 1)];
                int by = y + 12 - bh;
                canvas.Rect(x, by, bw, bh, spine);
                canvas.Rect(x, by, 1, bh, spine.Highlighted(0.2f));
                canvas.Rect(x + bw - 1, by, 1, bh, spine.Shadowed(0.3f));
                canvas.Rect(x, by + 1, bw, 1, Gold.Shadowed(0.2f));
                if (bh > 8)
                {
                    canvas.Rect(x, by + bh - 3, bw, 1, Gold.Shadowed(0.35f));
                }

                x += bw;
            }

            canvas.Rect(2, y + 12, 44, 2, MahoganyLight);
            canvas.Rect(2, y + 12, 44, 1, MahoganyLight.Highlighted(0.2f));
            canvas.Rect(2, y + 13, 44, 1, Mahogany.Shadowed(0.2f));
            // shade from the shelf above
            canvas.Rect(3, y, 42, 1, ManorPalette.Hex(0x120a08));
        }

        // base cabinet
        canvas.Rect(0, 76, 48, 14, Mahogany);
        canvas.Rect(0, 76, 48, 1, MahoganyLight);
        foreach (int x in new[] { 3, 25 })
        {
            canvas.Rect(x, 79, 20, 8, MahoganyDark);
            canvas.Rect(x + 1, 80, 18, 6, Mahogany.Highlighted(0.03f));
            canvas.Rect(x + 1, 80, 18, 1, MahoganyLight);
            canvas.Rect(x + 17, 82, 1, 2, Gold);
        }

        canvas.Rect(0, 88, 48, 2, MahoganyDark);
        // side pilasters
        canvas.Rect(0, 6, 3, 84, Mahogany);
        canvas.Rect(0, 6, 1, 84, MahoganyLight);
        canvas.Rect(45, 6, 3, 84, Mahogany.Shadowed(0.2f));
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas GrandClock(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(22, 72);
        // base and trunk
        canvas.Rect(2, 62, 18, 10, Mahogany);
        canvas.Rect(2, 62, 18, 1, MahoganyLight);
        canvas.Rect(4, 65, 14, 5, MahoganyDark);
        canvas.Rect(5, 66, 12, 3, Mahogany.Highlighted(0.04f));
        canvas.Rect(5, 22, 12, 40, MahoganyDark);
        canvas.Rect(6, 23, 10, 38, ManorPalette.Hex(0x1e1a20));
        canvas.Rect(5, 22, 1, 40, MahoganyLight);
        // pendulum
        canvas.Rect(10, 24, 1, 22, GoldDark);
        canvas.Ellipse(8, 44, 6, 6, Gold);
        canvas.Set(9, 45, GoldLight);
        canvas.Rect(7, 28, 1, 30, Colors.White.WithAlpha(0.12f));
        // hood and face
        canvas.Rect(3, 6, 16, 18, Mahogany);
        canvas.Rect(3, 6, 16, 1, MahoganyLight);
        canvas.Ellipse(5, 8, 12, 12, Gold);
        canvas.Ellipse(6, 9, 10, 10, ManorPalette.Hex(0xe6dab4));
        for (int i = 0; i < 12; i++)
        {
            float angle = i * MathF.PI / 6f;
            canvas.Set(11 + (int)MathF.Round(MathF.Sin(angle) * 4f), 14 - (int)MathF.Round(MathF.Cos(angle) * 4f), MahoganyDark);
        }

        canvas.Line(11, 14, 11, 10, ManorPalette.WoodDeep);
        canvas.Line(11, 14, 14, 15, ManorPalette.WoodDeep);
        // pediment and finial
        canvas.Polygon([new(3, 6), new(11, 0), new(19, 6)], MahoganyLight);
        canvas.Line(3, 6, 11, 0, MahoganyLight.Highlighted(0.2f));
        canvas.Rect(10, 0, 2, 2, Gold);
        canvas.Rect(1, 20, 20, 3, Mahogany);
        canvas.Rect(1, 20, 20, 1, MahoganyLight);
        canvas.Rect(1, 24, 3, 38, Mahogany.Shadowed(0.1f));
        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas FourPoster(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(96, 72);
        Color drape = ManorPalette.Hex(0x7a2a3c);
        // posts
        foreach (int x in new[] { 1, 90 })
        {
            canvas.Rect(x, 4, 5, 68, MahoganyDark);
            canvas.Rect(x, 4, 2, 68, MahoganyLight);
            canvas.Rect(x + 4, 4, 1, 68, Mahogany.Shadowed(0.3f));
            canvas.Rect(x - 1, 20, 7, 2, Mahogany);
            canvas.Rect(x - 1, 44, 7, 2, Mahogany);
            canvas.Rect(x, 0, 5, 3, Gold);
            canvas.Set(x + 1, 0, GoldLight);
        }

        // canopy
        canvas.Rect(0, 3, 96, 5, Mahogany);
        canvas.Rect(0, 3, 96, 1, MahoganyLight);
        canvas.Rect(2, 8, 92, 8, drape);
        for (int px = 2; px < 94; px += 4)
        {
            canvas.Rect(px, 8, 1, 8, drape.Highlighted(0.15f));
            canvas.Rect(px + 2, 8, 1, 8, drape.Shadowed(0.2f));
            canvas.Rect(px, 16, 4, 1 + ((px / 4) % 2), drape.Shadowed(0.1f));
        }

        for (int px = 2; px < 94; px += 4)
        {
            canvas.Set(px + 1, 17, Gold);
            canvas.Set(px + 2, 18, GoldDark);
        }

        // tied curtains at the posts
        foreach (int side in new[] { 0, 1 })
        {
            int x = side == 0 ? 6 : 78;
            for (int py = 17; py < 54; py++)
            {
                float t = (py - 17) / 37f;
                int width = 12 - (int)(MathF.Sin(t * MathF.PI) * 6f);
                int start = side == 0 ? x : x + 12 - width;
                canvas.Rect(start, py, width, 1, drape.Shadowed(side == 0 ? 0f : 0.15f));
                canvas.Set(start + (py % 3), py, drape.Highlighted(0.2f));
                canvas.Set(start + width - 2 + (py % 2), py, drape.Shadowed(0.3f));
            }

            canvas.Rect(side == 0 ? 6 : 84, 34, 6, 2, Gold);
        }

        // headboard behind and bedding
        canvas.Rect(8, 22, 80, 22, ManorPalette.Hex(0x3a2418));
        canvas.Rect(10, 24, 76, 18, MahoganyDark.Highlighted(0.05f));
        canvas.Rect(10, 24, 76, 1, MahoganyLight.Shadowed(0.1f));
        for (int i = 0; i < 4; i++)
        {
            canvas.Rect(14 + (i * 18), 27, 10, 12, Mahogany);
            canvas.Rect(14 + (i * 18), 27, 10, 1, MahoganyLight);
        }

        canvas.Rect(8, 42, 80, 14, ManorPalette.Hex(0xd6cdb8));
        canvas.Rect(8, 42, 80, 2, ManorPalette.Hex(0xece4d0));
        canvas.Rect(8, 45, 80, 10, drape.Shadowed(0.05f));
        canvas.Rect(8, 45, 80, 2, drape.Highlighted(0.2f));
        for (int px = 10; px < 86; px += 6)
        {
            canvas.Rect(px, 48, 1, 6, drape.Shadowed(0.2f));
            canvas.Rect(px + 3, 48, 1, 6, drape.Highlighted(0.1f));
        }

        canvas.Rect(8, 53, 80, 2, Gold);
        canvas.Rect(12, 36, 22, 8, ManorPalette.Hex(0xece4d0));
        canvas.Rect(12, 36, 22, 2, Colors.White.Darkened(0.05f));
        canvas.Rect(12, 42, 22, 2, ManorPalette.Hex(0xb8b0a0));
        canvas.Rect(38, 36, 22, 8, ManorPalette.Hex(0xe0d6c0));
        canvas.Rect(38, 36, 22, 2, ManorPalette.Hex(0xf6f0e0));
        canvas.Rect(38, 42, 22, 2, ManorPalette.Hex(0xb0a898));
        // footboard and legs
        canvas.Rect(6, 52, 84, 12, Mahogany);
        canvas.Rect(6, 52, 84, 1, MahoganyLight.Highlighted(0.1f));
        canvas.Rect(8, 55, 80, 7, MahoganyDark);
        for (int px = 10; px < 86; px += 8)
        {
            canvas.Rect(px, 56, 6, 5, Mahogany.Highlighted(0.04f));
            canvas.Rect(px, 56, 6, 1, MahoganyLight);
        }

        canvas.Rect(6, 63, 84, 2, Mahogany.Shadowed(0.3f));
        foreach (int x in new[] { 6, 85 })
        {
            canvas.Rect(x, 64, 5, 8, Mahogany);
            canvas.Rect(x, 64, 1, 8, MahoganyLight);
        }

        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas KitchenRange(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(64, 64);
        Color iron = ManorPalette.Iron.Highlighted(0.04f);
        // hood and flue
        canvas.Polygon([new(20, 0), new(44, 0), new(44, 8), new(60, 22), new(4, 22), new(20, 8)], ManorPalette.Hex(0x5a3a2a));
        canvas.Rect(20, 0, 24, 14, ManorPalette.Hex(0x4a4a58));
        canvas.Rect(20, 0, 3, 14, ManorPalette.Hex(0x6a6a7e));
        canvas.Rect(41, 0, 3, 14, ManorPalette.Hex(0x30303c));
        canvas.Polygon([new(4, 22), new(20, 8), new(20, 22)], ManorPalette.Hex(0x7a4e3a));
        canvas.Polygon([new(44, 8), new(60, 22), new(44, 22)], ManorPalette.Hex(0x4a2e22));
        canvas.Rect(4, 20, 56, 3, ManorPalette.Hex(0xb06a3a));
        canvas.Rect(4, 20, 56, 1, ManorPalette.Hex(0xe0a060));
        // hanging pots on a rail
        canvas.Rect(8, 24, 48, 1, ManorPalette.IronLight);
        foreach (int x in new[] { 12, 24, 36, 48 })
        {
            canvas.Rect(x, 25, 1, 3, ManorPalette.IronLight);
            canvas.Rect(x - 3, 28, 7, 5, ManorPalette.Hex(0xb06a3a));
            canvas.Rect(x - 3, 28, 7, 1, ManorPalette.Hex(0xe0a060));
            canvas.Rect(x - 3, 32, 7, 1, ManorPalette.Hex(0x6a3a22));
            canvas.Rect(x - 2, 29, 1, 3, ManorPalette.Hex(0xe0a060));
        }

        // range body
        canvas.Rect(2, 34, 60, 30, iron);
        canvas.Rect(2, 34, 60, 3, ManorPalette.IronLight);
        canvas.Rect(2, 34, 60, 1, ManorPalette.Hex(0x9a9ab0));
        canvas.Rect(2, 61, 60, 3, ManorPalette.IronDark);
        // hob plates and pots
        for (int i = 0; i < 3; i++)
        {
            canvas.Rect(8 + (i * 18), 35, 12, 2, ManorPalette.IronDark);
        }

        canvas.Rect(8, 27, 12, 8, ManorPalette.Hex(0x7a7a8a));
        canvas.Rect(8, 27, 12, 1, ManorPalette.Hex(0xb0b0c4));
        canvas.Rect(8, 27, 1, 8, ManorPalette.Hex(0xa0a0b4));
        canvas.Rect(7, 29, 1, 2, ManorPalette.IronDark);
        canvas.Rect(20, 29, 1, 2, ManorPalette.IronDark);
        canvas.Rect(44, 30, 10, 5, ManorPalette.Hex(0xb06a3a));
        canvas.Rect(44, 30, 10, 1, ManorPalette.Hex(0xe0a060));
        for (int i = 0; i < 4; i++)
        {
            canvas.Set(10 + random.RandiRange(0, 8), 25 - i, Colors.White.WithAlpha(0.3f));
            canvas.Set(46 + random.RandiRange(0, 6), 28 - i, Colors.White.WithAlpha(0.25f));
        }

        // oven and firebox doors
        canvas.Rect(6, 42, 28, 16, ManorPalette.IronDark);
        canvas.Rect(7, 43, 26, 14, ManorPalette.Iron);
        canvas.Rect(7, 43, 26, 1, ManorPalette.IronLight);
        canvas.Rect(10, 47, 20, 8, ManorPalette.Hex(0x20202a));
        canvas.Rect(11, 48, 18, 6, ManorPalette.Hex(0x30303c));
        canvas.Rect(9, 45, 22, 1, Gold);
        canvas.Rect(40, 42, 18, 16, ManorPalette.IronDark);
        canvas.Rect(41, 43, 16, 14, ManorPalette.Iron);
        canvas.Rect(44, 47, 10, 8, ManorPalette.Hex(0x1a1018));
        canvas.Rect(45, 51, 8, 4, ManorPalette.GlowDeep);
        canvas.Rect(46, 53, 6, 2, ManorPalette.GlowWarm);
        canvas.Rect(47, 54, 4, 1, ManorPalette.Glow);
        canvas.Rect(44, 47, 10, 1, ManorPalette.Hex(0x3a3a4a));
        // knobs
        for (int i = 0; i < 4; i++)
        {
            canvas.Rect(10 + (i * 7), 39, 3, 2, Gold);
            canvas.Set(10 + (i * 7), 39, GoldLight);
        }

        canvas.Rect(4, 63, 8, 1, ManorPalette.Outline);
        canvas.Rect(52, 63, 8, 1, ManorPalette.Outline);
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Workbench(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(80, 48);
        // tool board
        canvas.Rect(2, 0, 76, 26, ManorPalette.Hex(0x4a3226));
        ManorMaterials.Planks(canvas, 3, 1, 74, 24, ManorPalette.Hex(0x52382a), random, 6);
        canvas.Rect(2, 0, 76, 1, MahoganyLight);
        for (int i = 0; i < 6; i++)
        {
            int x = 8 + (i * 12);
            switch (i % 3)
            {
                case 0:
                    // hammer
                    canvas.Rect(x, 5, 1, 12, ManorPalette.WoodLight);
                    canvas.Rect(x - 2, 4, 6, 3, ManorPalette.IronLight);
                    break;
                case 1:
                    // saw
                    canvas.Polygon([new(x - 3, 4), new(x + 3, 4), new(x + 1, 20), new(x - 1, 20)], ManorPalette.Hex(0x9a9ab0));
                    canvas.Rect(x - 3, 3, 7, 3, ManorPalette.WoodLight);
                    for (int py = 7; py < 20; py += 2)
                    {
                        canvas.Set(x + 2, py, ManorPalette.IronDark);
                    }

                    break;
                default:
                    // pliers and wrench
                    canvas.Rect(x - 1, 5, 2, 12, ManorPalette.Iron);
                    canvas.Rect(x + 2, 5, 2, 12, ManorPalette.IronLight);
                    canvas.Rect(x - 1, 14, 5, 4, ManorPalette.Hex(0xb04a3a));
                    break;
            }

            canvas.Set(x, 2, ManorPalette.IronDark);
        }

        canvas.Rect(2, 24, 76, 2, MahoganyDark);
        // lantern on the board
        canvas.Rect(66, 8, 8, 10, ManorPalette.Outline);
        canvas.Rect(67, 9, 6, 8, ManorPalette.Hex(0x161a2a));
        canvas.Rect(67, 9, 6, 2, ManorPalette.Hex(0x222b44));
        canvas.Set(68, 11, ManorPalette.Hex(0x4a5a88));
        canvas.Rect(69, 9, 2, 8, ManorPalette.Iron);
        // bench
        canvas.Rect(0, 27, 80, 5, MahoganyLight.Shadowed(0.05f));
        canvas.Rect(0, 27, 80, 1, MahoganyLight.Highlighted(0.25f));
        canvas.Rect(0, 31, 80, 1, MahoganyDark);
        canvas.Rect(2, 32, 76, 4, Mahogany);
        foreach (int x in new[] { 3, 71 })
        {
            canvas.Rect(x, 32, 6, 16, Mahogany);
            canvas.Rect(x, 32, 1, 16, MahoganyLight);
            canvas.Rect(x + 5, 32, 1, 16, MahoganyDark);
        }

        canvas.Rect(9, 40, 62, 3, Mahogany);
        canvas.Rect(9, 40, 62, 1, MahoganyLight);
        for (int i = 0; i < 2; i++)
        {
            canvas.Rect(14 + (i * 22), 33, 18, 6, MahoganyDark);
            canvas.Rect(15 + (i * 22), 34, 16, 4, Mahogany.Highlighted(0.04f));
            canvas.Rect(22 + (i * 22), 35, 3, 1, Gold);
        }

        // vise, planks and tools on the bench
        canvas.Rect(8, 21, 8, 6, ManorPalette.Iron);
        canvas.Rect(8, 21, 8, 1, ManorPalette.IronLight);
        canvas.Rect(16, 24, 5, 2, ManorPalette.IronDark);
        canvas.Rect(36, 22, 14, 3, ManorPalette.Hex(0xb0905a));
        canvas.Rect(36, 22, 14, 1, ManorPalette.Hex(0xd0b078));
        canvas.Rect(38, 25, 14, 2, ManorPalette.Hex(0x8a6a3a));
        canvas.Rect(54, 24, 6, 3, ManorPalette.Hex(0x5a4a38));
        canvas.Rect(24, 25, 7, 2, ManorPalette.IronLight);
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas MapTable(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(72, 40);
        // legs
        foreach (int x in new[] { 4, 64 })
        {
            canvas.Rect(x, 24, 5, 16, Mahogany);
            canvas.Rect(x, 24, 1, 16, MahoganyLight);
            canvas.Rect(x + 4, 24, 1, 16, MahoganyDark);
            canvas.Rect(x - 1, 38, 7, 2, MahoganyDark);
        }

        canvas.Rect(8, 24, 56, 4, MahoganyDark);
        canvas.Rect(9, 25, 54, 2, Mahogany);
        canvas.Rect(8, 32, 56, 2, Mahogany);
        // table top, seen at a slant
        canvas.Polygon([new(6, 14), new(66, 14), new(70, 22), new(2, 22)], Mahogany);
        canvas.Rect(2, 22, 68, 3, MahoganyLight);
        canvas.Rect(2, 22, 68, 1, MahoganyLight.Highlighted(0.25f));
        canvas.Rect(2, 24, 68, 1, MahoganyDark);
        // the map
        Color parchment = ManorPalette.Hex(0xd4c090);
        canvas.Polygon([new(10, 15), new(62, 15), new(65, 21), new(7, 21)], parchment);
        canvas.Rect(10, 15, 52, 1, parchment.Highlighted(0.2f));
        for (int i = 0; i < 6; i++)
        {
            canvas.Line(12 + (i * 8), 16, 11 + (i * 9), 20, ManorPalette.Hex(0x8a7a52));
        }

        canvas.Line(9, 18, 63, 17, ManorPalette.Hex(0x8a7a52));
        canvas.Line(14, 19, 30, 16, ManorPalette.Hex(0x4a78a0));
        canvas.Line(30, 16, 44, 19, ManorPalette.Hex(0x4a78a0));
        for (int i = 0; i < 6; i++)
        {
            canvas.Rect(14 + (i * 7) + random.RandiRange(0, 2), 16 + random.RandiRange(0, 3), 3, 2, ManorPalette.Hex(0x6a5a3a));
        }

        canvas.Set(48, 17, ManorPalette.Hex(0xc03030));
        canvas.Set(49, 18, ManorPalette.Hex(0xc03030));
        canvas.Set(47, 18, ManorPalette.Hex(0xc03030));
        canvas.Set(49, 16, ManorPalette.Hex(0xc03030));
        canvas.Set(47, 16, ManorPalette.Hex(0xc03030));
        foreach (int x in new[] { 22, 38, 54 })
        {
            canvas.Rect(x, 14, 1, 2, ManorPalette.Hex(0xe04a32));
            canvas.Set(x, 13, ManorPalette.Hex(0xff8a60));
        }

        // candle
        canvas.Rect(8, 7, 3, 9, ManorPalette.Hex(0xe8dcb8));
        canvas.Rect(8, 7, 1, 9, Colors.White.Darkened(0.05f));
        canvas.Rect(7, 15, 5, 1, GoldDark);
        canvas.Set(9, 5, ManorPalette.Hex(0xfff1b8));
        canvas.Set(9, 4, ManorPalette.Glow);
        canvas.Set(9, 3, ManorPalette.GlowWarm);
        ManorParts.Halo(canvas, 9, 8, 14, ManorPalette.Glow, 0.38f);
        // compass and pen
        canvas.Ellipse(58, 11, 5, 4, Gold);
        canvas.Set(60, 12, ManorPalette.Hex(0xc03030));
        canvas.Line(24, 13, 34, 12, ManorPalette.WoodDark);
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas StorageChest(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(32, 24);
        // domed lid
        for (int py = 0; py < 9; py++)
        {
            int inset = py < 2 ? 3 - (py * 2) + 1 : 0;
            inset = Math.Max(0, 4 - (py * 2));
            canvas.Rect(1 + inset, 3 + py, 30 - (inset * 2), 1, py < 2 ? ManorPalette.Hex(0x84503a) : Mahogany);
        }

        canvas.Rect(2, 12, 28, 11, Mahogany);
        canvas.Rect(2, 12, 28, 1, MahoganyDark);
        for (int py = 4; py < 23; py += 3)
        {
            canvas.Rect(3, py, 26, 1, py < 12 ? MahoganyLight.Shadowed(0.1f) : Mahogany.Shadowed(0.15f));
        }

        // iron bands
        foreach (int x in new[] { 4, 24 })
        {
            canvas.Rect(x, 4, 4, 19, ManorPalette.Iron);
            canvas.Rect(x, 4, 1, 19, ManorPalette.IronLight);
            canvas.Rect(x + 3, 4, 1, 19, ManorPalette.IronDark);
            canvas.Set(x + 1, 6, ManorPalette.IronLight);
            canvas.Set(x + 1, 16, ManorPalette.IronLight);
        }

        canvas.Rect(2, 11, 28, 2, ManorPalette.Iron);
        canvas.Rect(2, 11, 28, 1, ManorPalette.IronLight);
        canvas.Rect(14, 10, 5, 7, ManorPalette.Brass);
        canvas.Rect(14, 10, 5, 1, ManorPalette.Hex(0xf0cc72));
        canvas.Rect(15, 12, 3, 3, ManorPalette.Outline);
        canvas.Rect(16, 13, 1, 2, ManorPalette.BrassDark);
        canvas.Rect(1, 22, 30, 2, MahoganyDark);
        canvas.Rect(2, 22, 4, 2, ManorPalette.Iron);
        canvas.Rect(26, 22, 4, 2, ManorPalette.Iron);
        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }

    public static PixelCanvas Cupboard(RandomNumberGenerator random)
    {
        PixelCanvas canvas = new(40, 64);
        canvas.Rect(0, 0, 40, 64, MahoganyDark);
        // cornice
        canvas.Rect(0, 0, 40, 5, Mahogany);
        canvas.Rect(0, 0, 40, 2, MahoganyLight.Highlighted(0.1f));
        canvas.Rect(1, 5, 38, 2, MahoganyDark);
        for (int px = 2; px < 38; px += 4)
        {
            canvas.Rect(px, 2, 2, 3, MahoganyLight);
        }

        canvas.Rect(2, 7, 36, 28, Mahogany.Shadowed(0.1f));
        foreach (int x in new[] { 4, 21 })
        {
            canvas.Rect(x, 9, 15, 24, MahoganyDark);
            canvas.Rect(x + 1, 10, 13, 22, Mahogany);
            canvas.Rect(x + 1, 10, 13, 1, MahoganyLight);
            canvas.Rect(x + 1, 10, 1, 22, MahoganyLight.Shadowed(0.1f));
            canvas.Rect(x + 3, 13, 9, 16, MahoganyDark);
            canvas.Rect(x + 4, 14, 7, 14, Mahogany.Highlighted(0.05f));
            canvas.Rect(x + 4, 14, 7, 1, MahoganyLight);
        }

        canvas.Rect(17, 20, 1, 5, Gold);
        canvas.Rect(22, 20, 1, 5, Gold);
        canvas.Rect(2, 35, 36, 3, MahoganyLight);
        canvas.Rect(2, 35, 36, 1, MahoganyLight.Highlighted(0.2f));
        canvas.Rect(2, 37, 36, 1, MahoganyDark);
        // drawers
        for (int i = 0; i < 2; i++)
        {
            int y = 38 + (i * 10);
            canvas.Rect(3, y, 34, 9, MahoganyDark);
            canvas.Rect(4, y + 1, 32, 7, Mahogany);
            canvas.Rect(4, y + 1, 32, 1, MahoganyLight);
            canvas.Rect(17, y + 3, 6, 2, Gold);
            canvas.Set(17, y + 3, GoldLight);
        }

        canvas.Rect(2, 58, 36, 4, MahoganyDark);
        canvas.Rect(2, 62, 6, 2, MahoganyDark);
        canvas.Rect(32, 62, 6, 2, MahoganyDark);
        _ = random;
        canvas.Outline(ManorPalette.Outline);
        return canvas;
    }
}
