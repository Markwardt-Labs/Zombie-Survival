namespace Markwardt.ZombieSurvival;

/// <summary>Painters for living room furniture.</summary>
internal static class LivingProps
{
    public static void Sofa(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat cush = InteriorMat.From(fab.Mid.Highlighted(0.07f));
        c.Part(3, 30, 5, 2, wood);
        c.Part(56, 30, 5, 2, wood);
        c.Round(2, 1, 60, 22, fab);
        c.Round(0, 10, 13, 20, fab);
        c.Round(51, 10, 13, 20, fab);
        c.Round(0, 8, 13, 7, InteriorMat.From(fab.Mid.Highlighted(0.04f)));
        c.Round(51, 8, 13, 7, InteriorMat.From(fab.Mid.Highlighted(0.04f)));
        c.Round(12, 4, 20, 15, cush);
        c.Round(32, 4, 20, 15, cush);
        c.Round(12, 18, 20, 10, cush);
        c.Round(32, 18, 20, 10, cush);
        c.Rect(12, 27, 40, 3, fab.Dark);
        c.Rect(12, 29, 40, 1, fab.Deep);
        for (int i = 0; i < 2; i++)
        {
            c.Knob(21 + (i * 20), 10, fab.Dark);
        }

        c.Rect(7, 17, 1, 11, fab.Dark);
        c.Rect(56, 17, 1, 11, fab.Dark);
        if (r.Randf() < 0.6f)
        {
            InteriorMat pillow = InteriorPalette.FabricMat(r);
            c.Round(14, 9, 11, 11, pillow);
            c.Line(15, 10, 23, 18, pillow.Light, 1);
            c.Rect(18, 14, 3, 3, pillow.Dark);
        }

        if (r.Randf() < 0.5f)
        {
            int sx = r.RandiRange(34, 46);
            c.Rect(sx, 20, 4, 3, fab.Dark.Shadowed(0.15f));
            c.Rect(sx + 1, 23, 2, 1, fab.Dark.Shadowed(0.15f));
        }

        c.Grime(0, 0, 64, 32, r, 0.14f, 0.07f);
        c.Dust(0, 0, 64, 32, r, 0.25f);
    }

    public static void Armchair(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat fab = InteriorPalette.FabricMat(r);
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat cush = InteriorMat.From(fab.Mid.Highlighted(0.07f));
        c.Part(3, 31, 4, 3, wood);
        c.Part(25, 31, 4, 3, wood);
        c.Round(3, 1, 26, 21, fab);
        c.Round(0, 11, 9, 20, fab);
        c.Round(23, 11, 9, 20, fab);
        c.Round(8, 4, 16, 15, cush);
        c.Round(8, 18, 16, 9, cush);
        c.Rect(8, 27, 16, 4, fab.Dark);
        c.Rect(8, 30, 16, 1, fab.Deep);
        c.Knob(15, 10, fab.Dark);
        c.Rect(4, 14, 1, 12, fab.Dark);
        if (r.Randf() < 0.5f)
        {
            c.Rect(11, 21, 4, 3, fab.Dark.Shadowed(0.2f));
        }

        c.Grime(0, 0, 32, 34, r, 0.14f, 0.07f);
        c.Dust(0, 0, 32, 34, r, 0.25f);
    }

    public static void CoffeeTable(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(3, 9, 4, 9, wood);
        c.Part(33, 9, 4, 9, wood);
        c.Part(5, 13, 30, 3, InteriorMat.From(wood.Mid.Shadowed(0.2f)));
        c.Part(0, 4, 40, 7, wood);
        c.Rect(1, 5, 38, 2, wood.Hi.Mixed(wood.Light, 0.5f));
        c.Rect(2, 9, 36, 1, wood.Deep);
        c.Planks(1, 5, 38, 2, wood, r, 2);
        if (r.Randf() < 0.7f)
        {
            InteriorMat mag = InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors));
            c.Part(6, 1, 12, 4, mag);
            c.Rect(8, 2, 5, 1, mag.Hi);
        }

        if (r.Randf() < 0.7f)
        {
            c.Rect(26, 1, 4, 4, InteriorPalette.Hex(0xd7cdb8));
            c.Rect(26, 1, 4, 1, InteriorPalette.Hex(0x4a3328));
            c.Rect(30, 2, 1, 2, InteriorPalette.Hex(0xd7cdb8).Shadowed(0.2f));
        }

        c.Rect(33, 3, 5, 2, InteriorPalette.Plastic.Mid);
        c.Set(34, 3, InteriorPalette.Plastic.Light);
        c.Dust(0, 0, 40, 18, r, 0.3f);
    }

    public static void TvStand(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        InteriorMat plastic = InteriorPalette.Plastic;
        c.Part(2, 22, 44, 14, wood);
        c.Part(4, 24, 20, 10, InteriorMat.From(wood.Deep));
        c.Part(26, 24, 18, 10, wood);
        c.Rect(27, 25, 16, 1, wood.Light);
        c.Knob(40, 28, InteriorPalette.Brass.Mid);
        c.Part(7, 26, 14, 4, InteriorPalette.DarkSteel);
        c.Set(9, 28, InteriorPalette.Hex(0x58c878));
        c.Rect(12, 28, 6, 1, InteriorPalette.Hex(0x1c1c22));
        c.Rect(4, 34, 4, 2, wood.Deep);
        c.Rect(40, 34, 4, 2, wood.Deep);
        c.Part(18, 19, 12, 4, plastic);
        c.Part(4, 1, 40, 19, plastic);
        Color screen = InteriorPalette.Hex(0x1d2733);
        c.Rect(7, 4, 34, 13, screen);
        c.Rect(7, 4, 34, 1, screen.Highlighted(0.1f));
        for (int i = 0; i < 6; i++)
        {
            c.Line(10 + (i * 2), 16, 18 + (i * 2), 5, screen.Highlighted(i < 2 ? 0.18f : 0.1f));
        }

        if (r.Randf() < 0.5f)
        {
            int cx = r.RandiRange(18, 30);
            c.Line(cx, 4, cx + 3, 10, InteriorPalette.Hex(0x0a0c10));
            c.Line(cx + 3, 10, cx - 2, 13, InteriorPalette.Hex(0x0a0c10));
            c.Line(cx + 3, 10, cx + 8, 14, InteriorPalette.Hex(0x0a0c10));
        }

        c.Set(38, 18, InteriorPalette.Hex(0xc8403a));
        c.Rect(22, 17, 4, 1, plastic.Light);
        c.Dust(0, 0, 48, 36, r, 0.25f);
    }

    public static void Bookcase(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 0, 44, 76, wood);
        c.Part(0, 0, 44, 4, wood);
        c.Rect(3, 4, 38, 59, wood.Deep.Shadowed(0.3f));
        c.Rect(3, 4, 1, 59, wood.Deep.Shadowed(0.5f));
        int[] shelves = [18, 32, 46, 60];
        int top = 4;
        for (int i = 0; i < shelves.Length; i++)
        {
            int baseY = shelves[i];
            int height = baseY - top;
            int fill = r.RandiRange(0, 9);
            if (fill == 0)
            {
                c.Books(4, top + 3, 12, height - 3, r);
                c.Round(24, baseY - 8, 7, 8, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.PaintColors)));
                c.Rect(27, baseY - 11, 1, 3, InteriorPalette.Leaf.Mid);
            }
            else if (fill == 1)
            {
                c.Books(4, top + 2, 20, height - 2, r);
                c.Books(30, top + 6, 10, height - 6, r);
                c.Part(26, baseY - 6, 3, 6, InteriorPalette.Brass);
            }
            else
            {
                c.Books(4, top + 2, 36, height - 2, r);
            }

            c.Slab(2, baseY, 40, 3, wood);
            c.Rect(2, baseY + 2, 40, 1, wood.Deep);
            top = baseY + 3;
        }

        c.Part(2, 64, 19, 11, wood);
        c.Part(23, 64, 19, 11, wood);
        c.Rect(4, 66, 15, 1, wood.Light);
        c.Rect(25, 66, 15, 1, wood.Light);
        c.Knob(17, 68, InteriorPalette.Brass.Mid);
        c.Knob(24, 68, InteriorPalette.Brass.Mid);
        c.Dust(0, 0, 44, 76, r, 0.2f);
        c.Rect(1, 1, 42, 1, wood.Hi);
    }

    public static void FloorLamp(PixelCanvas c, RandomNumberGenerator r)
    {
        Color shade = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xc9b98f), InteriorPalette.Hex(0xb9a8a0), InteriorPalette.Hex(0xa8b4a0)]);
        InteriorMat sh = InteriorMat.From(shade);
        for (int y = 0; y < 13; y++)
        {
            int half = 3 + (y * 3 / 12);
            c.Rect(7 - half, y, half * 2, 1, sh.Mid);
            c.Set(7 - half, y, sh.Light);
            c.Set(7 - half + 1, y, sh.Light);
            c.Set(6 + half, y, sh.Dark);
            c.Set(5 + half, y, sh.Dark);
        }

        c.Rect(4, 0, 6, 1, sh.Deep);
        c.Rect(1, 12, 12, 1, sh.Dark);
        c.Rect(6, 13, 2, 30, InteriorPalette.Brass.Mid);
        c.Rect(6, 13, 1, 30, InteriorPalette.Brass.Hi);
        c.Rect(7, 13, 1, 30, InteriorPalette.Brass.Dark);
        c.Part(2, 42, 10, 4, InteriorPalette.Brass);
        c.Rect(3, 43, 8, 1, InteriorPalette.Brass.Hi);
        if (r.Randf() < 0.4f)
        {
            c.Rect(8, 3, 2, 2, sh.Dark.Shadowed(0.3f));
        }

        c.Dust(0, 0, 14, 14, r, 0.3f);
    }

    public static void Plant(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat pot = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xa05a3c), InteriorPalette.Hex(0x7a8088), InteriorPalette.Hex(0x9a7a5a)]));
        InteriorMat leaf = InteriorMat.From(InteriorPalette.Hex(r.Randf() < 0.5f ? 0x4e7a42 : 0x3f6a50));
        bool tall = r.Randf() < 0.5f;
        int count = tall ? 7 : 11;
        for (int i = 0; i < count; i++)
        {
            float t = (i + 0.5f) / count;
            int tx = tall ? 3 + (int)(t * 14) : 1 + (int)(t * 18);
            int ty = tall ? r.RandiRange(0, 6) : r.RandiRange(2, 9);
            int bx = 8 + (int)(t * 4);
            Color tone = i % 3 == 0 ? leaf.Light : (i % 3 == 1 ? leaf.Mid : leaf.Dark);
            if (r.Randf() < 0.1f)
            {
                tone = InteriorPalette.Hex(0x7a6a3a);
            }

            c.Line(bx, 23, tx, ty + 1, tone, 2);
            c.Line(bx, 23, tx, ty + 1, tone.Highlighted(0.15f), 1);
            c.Set(tx, ty, tone.Highlighted(0.3f));
        }

        c.Rect(4, 21, 12, 3, pot.Mid);
        c.Part(3, 20, 14, 4, pot);
        for (int y = 24; y < 34; y++)
        {
            int inset = (y - 24) / 4;
            c.Rect(5 + inset, y, 10 - (inset * 2), 1, pot.Mid);
            c.Set(5 + inset, y, pot.Light);
            c.Set(14 - inset, y, pot.Dark);
        }

        c.Rect(6, 33, 8, 1, pot.Deep);
        c.Rect(5, 22, 10, 1, InteriorPalette.Hex(0x3a2c24));
        c.Dots(0, 24, 20, 10, pot.Dark, 4, r);
    }

    public static void Piano(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat lacquer = r.Randf() < 0.6f ? InteriorMat.Hex(0x3a3340) : InteriorPalette.WoodMat(r);
        InteriorMat ivory = InteriorMat.Hex(0xd8d0bc);
        c.Part(0, 0, 56, 40, lacquer);
        c.Part(0, 0, 56, 4, lacquer);
        c.Rect(1, 1, 54, 1, lacquer.Hi);
        c.Part(4, 5, 48, 13, InteriorMat.From(lacquer.Dark));
        c.Rect(8, 8, 40, 1, lacquer.Light);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(12 + (i * 10), 11, 6, 5, lacquer.Deep);
        }

        c.Part(2, 19, 52, 5, lacquer);
        c.Rect(3, 24, 50, 7, ivory.Mid);
        c.Rect(3, 24, 50, 1, ivory.Deep);
        for (int x = 3; x < 53; x += 3)
        {
            c.Rect(x, 25, 1, 6, ivory.Dark);
        }

        for (int x = 5; x < 51; x += 3)
        {
            if ((x - 5) / 3 % 7 is 2 or 6)
            {
                continue;
            }

            c.Rect(x, 24, 2, 4, InteriorPalette.Hex(0x1d1a22));
        }

        c.Part(2, 31, 52, 8, lacquer);
        c.Rect(5, 33, 46, 1, lacquer.Light);
        c.Part(4, 39, 5, 7, lacquer);
        c.Part(47, 39, 5, 7, lacquer);
        c.Rect(26, 40, 4, 4, InteriorPalette.Brass.Mid);
        c.Rect(26, 40, 4, 1, InteriorPalette.Brass.Hi);
        if (r.Randf() < 0.6f)
        {
            c.Rect(14, 1, 8, 3, InteriorPalette.Hex(0xcfc6aa));
            c.Rect(15, 2, 6, 1, InteriorPalette.Hex(0x4a4658));
            c.Rect(26, 0, 3, 4, InteriorPalette.Brass.Mid);
        }

        c.Dust(0, 0, 56, 46, r, 0.3f);
    }

    public static void Rug(PixelCanvas c, RandomNumberGenerator r)
    {
        Color a = InteriorPalette.Pick(r, [InteriorPalette.Hex(0x7a3a3c), InteriorPalette.Hex(0x3e5a66), InteriorPalette.Hex(0x6a5a38), InteriorPalette.Hex(0x4a4a72)]);
        Color b = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb89a60), InteriorPalette.Hex(0xc9b896), InteriorPalette.Hex(0x9aa88a)]);
        c.Rect(0, 5, 3, 10, b.Shadowed(0.15f));
        c.Rect(73, 5, 3, 10, b.Shadowed(0.15f));
        for (int y = 5; y < 15; y += 2)
        {
            c.Set(0, y, b.Shadowed(0.5f));
            c.Set(75, y, b.Shadowed(0.5f));
        }

        c.Ellipse(2, 0, 72, 20, a.Shadowed(0.25f));
        c.Ellipse(3, 1, 70, 18, a);
        c.Ellipse(6, 3, 64, 14, b);
        c.Ellipse(7, 4, 62, 12, a.Highlighted(0.05f));
        c.Ellipse(14, 6, 48, 8, a.Shadowed(0.2f));
        c.Ellipse(15, 7, 46, 6, a);
        for (int i = 0; i < 4; i++)
        {
            int x = 22 + (i * 9);
            c.Polygon([new(x, 10), new(x + 4, 7), new(x + 8, 10), new(x + 4, 13)], b);
            c.Set(x + 4, 10, a.Shadowed(0.2f));
        }

        c.Grime(0, 0, 76, 20, r, 0.2f, 0.08f);
        if (r.Randf() < 0.6f)
        {
            int sx = r.RandiRange(14, 56);
            c.Ellipse(sx, 8, 6, 3, InteriorPalette.Stain.Mixed(a, 0.5f));
        }
    }
}
