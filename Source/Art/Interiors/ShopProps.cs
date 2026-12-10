namespace Markwardt.ZombieSurvival;

/// <summary>Painters for shop fittings, crates and storage.</summary>
internal static class ShopProps
{
    public static void ShelfGoods(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat frame = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x5a6a7a), InteriorPalette.Hex(0x7a7a72), InteriorPalette.Hex(0x4a6a58)]));
        c.Rect(0, 0, 60, 56, InteriorPalette.Hex(0x2a2430));
        c.Rect(3, 4, 54, 50, InteriorPalette.Hex(0x3a3340));
        int[] levels = [18, 31, 44, 54];
        int top = 5;
        for (int i = 0; i < levels.Length; i++)
        {
            int baseY = levels[i];
            if (r.Randf() < 0.18f)
            {
                c.Goods(4, baseY - 6, r.RandiRange(10, 20), 6, r);
            }
            else
            {
                c.Goods(4, Math.Max(top, baseY - 11), 52, Math.Min(11, baseY - top), r);
            }

            c.Slab(2, baseY, 56, 2, frame);
            c.Rect(3, baseY + 1, 54, 1, frame.Dark);
            Color price = InteriorPalette.Hex(0xe0d8a0);
            for (int x = 5; x < 55; x += 7)
            {
                c.Rect(x, baseY, 4, 1, price);
            }

            top = baseY + 2;
        }

        c.Part(0, 0, 3, 56, frame);
        c.Part(57, 0, 3, 56, frame);
        c.Part(0, 0, 60, 4, frame);
        c.Rect(5, 1, 50, 1, InteriorPalette.Hex(0xd0c8a0));
        c.Rect(3, 54, 54, 2, frame.Deep);
        if (r.Randf() < 0.5f)
        {
            c.Rect(r.RandiRange(6, 40), 35, 3, 3, InteriorPalette.Hex(0x3a3340));
        }

        c.Dust(0, 0, 60, 56, r, 0.25f);
    }

    public static void DisplayFridge(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat body = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8bcc0), InteriorPalette.Hex(0x4c525e), InteriorPalette.Hex(0xa83a3a)]));
        Color cola = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8403a), InteriorPalette.Hex(0x3a6aa8), InteriorPalette.Hex(0x4a9a58)]);
        c.Part(0, 0, 40, 62, body);
        c.Part(2, 2, 36, 7, InteriorMat.Hex(0xd8d0b0));
        c.Rect(4, 4, 18, 3, cola);
        c.Rect(26, 4, 8, 3, cola.Shadowed(0.2f));
        c.Rect(5, 5, 16, 1, cola.Highlighted(0.5f));
        c.Rect(3, 10, 34, 46, InteriorPalette.Hex(0x1c2630));
        for (int i = 0; i < 4; i++)
        {
            int y = 10 + (i * 11);
            c.Rect(4, y + 10, 32, 1, InteriorPalette.Steel.Mid);
            if (r.Randf() < 0.9f)
            {
                int px = 5;
                Color bottle = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8403a), InteriorPalette.Hex(0x3a6aa8), InteriorPalette.Hex(0xd0a83c), InteriorPalette.Hex(0x4a9a58), InteriorPalette.Hex(0xe0d8c0)]);
                while (px < 33)
                {
                    c.Bottle(px, y + 2, 8, bottle, true);
                    px += 4;
                    if (r.Randf() < 0.2f)
                    {
                        px += 4;
                        bottle = InteriorPalette.Pick(r, [InteriorPalette.Hex(0xb8403a), InteriorPalette.Hex(0x3a6aa8), InteriorPalette.Hex(0xd0a83c), InteriorPalette.Hex(0x4a9a58)]);
                    }
                }
            }
        }

        for (int i = 0; i < 5; i++)
        {
            c.Line(5 + (i * 7), 54, 11 + (i * 7), 12, InteriorPalette.Hex(0x34485a).Highlighted(0.05f));
        }

        c.Rect(4, 11, 32, 1, InteriorPalette.Hex(0x52748a));
        c.Rect(34, 14, 2, 24, InteriorPalette.Steel.Mid);
        c.Rect(34, 14, 1, 24, InteriorPalette.Steel.Hi);
        c.Frame(2, 9, 36, 48, body.Deep);
        c.Rect(3, 58, 34, 3, body.Deep);
        for (int x = 5; x < 35; x += 3)
        {
            c.Rect(x, 59, 2, 1, body.Mid);
        }

        c.Dust(0, 0, 40, 62, r, 0.25f);
    }

    public static void ClothesRack(PixelCanvas c, RandomNumberGenerator r)
    {
        int x = 4;
        while (x < 40)
        {
            InteriorMat cloth = InteriorPalette.FabricMat(r);
            int w = r.RandiRange(4, 6);
            int h = r.RandiRange(18, 28);
            int kind = r.RandiRange(0, 2);

            // The last garment is narrower, so it and its sleeves end on the sprite.
            w = Math.Min(w, 42 - x);
            c.Rect(x + (w / 2), 5, 1, 2, InteriorPalette.Steel.Dark);
            c.Rect(x - 1, 7, w + 2, 1, InteriorPalette.Steel.Mid);
            c.Rect(x, 8, w, h, cloth.Mid);
            c.Rect(x, 8, 1, h, cloth.Light);
            c.Rect(x + w - 1, 8, 1, h, cloth.Dark);
            if (kind == 0)
            {
                c.Rect(x - 2, 8, 2, 8, cloth.Dark);
                c.Rect(x + w, 8, 2, 8, cloth.Dark);
            }
            else if (kind == 1)
            {
                c.Rect(x + 1, 8 + (h / 2), w - 2, 1, cloth.Hi);
            }

            c.Rect(x, 8 + h - 1, w, 1, cloth.Deep);
            x += w + 1;
        }

        c.Rect(2, 4, 40, 3, InteriorPalette.Steel.Mid);
        c.Rect(2, 4, 40, 1, InteriorPalette.Steel.Hi);
        c.Rect(2, 6, 40, 1, InteriorPalette.Steel.Dark);
        c.Part(2, 4, 3, 46, InteriorPalette.Steel);
        c.Part(39, 4, 3, 46, InteriorPalette.Steel);
        c.Part(0, 47, 9, 3, InteriorPalette.DarkSteel);
        c.Part(35, 47, 9, 3, InteriorPalette.DarkSteel);
        c.Dust(0, 0, 44, 50, r, 0.25f);
    }

    public static void Crate(PixelCanvas c, int x, int y, int w, int h, InteriorMat wood, RandomNumberGenerator r)
    {
        c.Part(x, y, w, h, wood);
        c.Planks(x + 1, y + 1, w - 2, h - 2, wood, r, 4);
        c.Rect(x + 1, y + 1, w - 2, 2, wood.Dark);
        c.Rect(x + 1, y + h - 3, w - 2, 2, wood.Dark);
        c.Rect(x + 1, y + 1, 2, h - 2, wood.Dark);
        c.Rect(x + w - 3, y + 1, 2, h - 2, wood.Dark);
        c.Line(x + 3, y + 3, x + w - 4, y + h - 4, wood.Dark, 1);
        c.Line(x + 3, y + 4, x + w - 4, y + h - 3, wood.Deep, 1);
        c.Rect(x + 1, y + 1, w - 2, 1, wood.Light);
        c.Rect(x + 1, y + 1, 1, h - 2, wood.Light);
    }

    public static void CrateStack(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        Crate(c, 0, 14, 21, 20, wood, r);
        Crate(c, 20, 20, 18, 14, InteriorMat.From(wood.Mid.Shadowed(0.08f)), r);
        Crate(c, 4, 0, 15, 15, InteriorMat.From(wood.Mid.Highlighted(0.04f)), r);
        c.Rect(7, 5, 6, 1, InteriorPalette.Hex(0x1c1620));
        c.Rect(24, 25, 7, 1, InteriorPalette.Hex(0x1c1620));
        c.Dust(0, 0, 38, 34, r, 0.3f);
    }

    public static void Barrel(PixelCanvas c, int x, int y, int w, int h, bool steel, Color tint, RandomNumberGenerator r)
    {
        InteriorMat staves = InteriorMat.From(tint);
        for (int col = 0; col < w; col++)
        {
            // Lit from the left and round: the tone follows the column, and the ends of a column curve with the lid.
            float t = ((col + 0.5f) / w * 2f) - 1f;
            int dip = (int)MathF.Round(2.4f * MathF.Sqrt(Math.Max(0f, 1f - (t * t))));
            Color tone = col == 0 || col == w - 1 ? staves.Deep : t < -0.55f ? staves.Light : t < -0.3f ? staves.Hi : t < 0.25f ? staves.Mid : t < 0.65f ? staves.Dark : staves.Dark.Mixed(staves.Deep, 0.6f);
            int top = y + 2 - dip;
            int bottom = y + h - 3 + dip;
            c.Rect(x + col, top, 1, bottom - top + 1, tone);
            c.Put(x + col, bottom, staves.Deep);
            if (!steel && col % 3 == 2)
            {
                c.Rect(x + col, top + 1, 1, bottom - top - 1, tone.Shadowed(0.22f));
            }

            // Rolled hoops that sag with the curve of the drum: raised paint on steel, iron on wood.
            InteriorMat band = steel ? InteriorMat.From(tint.Highlighted(0.1f)) : InteriorPalette.DarkSteel;
            foreach (int at in new[] { h / 4, (h * 3 / 4) - 1 })
            {
                c.Put(x + col, y + at + dip - 1, col < w / 2 ? band.Light : band.Mid);
                c.Put(x + col, y + at + dip, band.Dark);
            }
        }

        // The lid, seen a little from above, with its rim and a bung.
        c.Ellipse(x, y, w, 6, staves.Deep);
        c.Ellipse(x + 1, y, w - 2, 5, staves.Hi);
        c.Ellipse(x + 2, y + 1, w - 4, 3, staves.Mid.Shadowed(0.08f));
        c.Rect(x + (w / 2) + 1, y + 2, 3, 1, staves.Deep);
        c.Set(x + (w / 2) + 1, y + 2, InteriorPalette.Steel.Light);
        c.Dots(x, y + 5, w, h - 8, InteriorPalette.Hex(0x6a3a22), steel ? 9 : 3, r);
        if (steel && r.Randf() < 0.6f)
        {
            c.Rect(x + 3, y + (h / 2) - 2, w / 2, 5, InteriorPalette.Hex(0xd8d0b8));
            c.Rect(x + 4, y + (h / 2), (w / 2) - 3, 1, InteriorPalette.Hex(0x4a4048));
        }
    }

    public static void Barrels(PixelCanvas c, RandomNumberGenerator r)
    {
        bool steel = r.Randf() < 0.5f;
        Color a = steel ? InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a5a8a), InteriorPalette.Hex(0x4a7a58), InteriorPalette.Hex(0x9a4a3a), InteriorPalette.Hex(0x6a6a72)]) : InteriorPalette.Hex(0x8a6240);
        Barrel(c, 13, 6, 16, 26, steel, a.Shadowed(0.1f), r);
        Barrel(c, 0, 0, 16, 32, steel, a, r);
        c.Dust(0, 0, 30, 32, r, 0.3f);
    }

    public static void ShoppingCart(PixelCanvas c, RandomNumberGenerator r)
    {
        Color metal = InteriorPalette.Steel.Light;
        c.Line(5, 6, 29, 6, metal.Shadowed(0.1f));
        c.Line(2, 0, 6, 10, InteriorPalette.Steel.Dark, 1);
        c.Rect(0, 0, 8, 2, InteriorMat.Hex(0xb8403a).Mid);
        c.Rect(0, 0, 8, 1, InteriorMat.Hex(0xb8403a).Light);
        c.Polygon([new(5, 7), new(29, 7), new(26, 21), new(8, 21)], InteriorPalette.Hex(0x4a4658));
        for (int y = 7; y <= 20; y += 3)
        {
            c.Line(5 + ((y - 7) / 5), y, 29 - ((y - 7) / 5), y, metal);
        }

        for (int i = 0; i < 6; i++)
        {
            int x = 5 + (i * 24 / 5);
            c.Line(x, 7, 8 + (i * 3), 21, i % 2 == 0 ? metal : metal.Shadowed(0.2f));
        }

        c.Rect(5, 6, 25, 2, InteriorPalette.Steel.Mid);
        c.Rect(5, 6, 25, 1, InteriorPalette.Steel.Hi);
        c.Rect(7, 21, 20, 2, InteriorPalette.Steel.Dark);
        c.Rect(9, 24, 17, 1, metal.Shadowed(0.15f));
        c.Rect(9, 22, 1, 5, metal.Shadowed(0.2f));
        c.Rect(24, 22, 1, 5, metal.Shadowed(0.2f));
        c.Part(8, 26, 4, 4, InteriorPalette.Rubber);
        c.Part(23, 26, 4, 4, InteriorPalette.Rubber);
        if (r.Randf() < 0.4f)
        {
            c.Part(12, 11, 8, 8, InteriorPalette.Cardboard);
            c.Rect(13, 14, 6, 1, InteriorPalette.Hex(0xb8403a));
        }

        c.Dust(0, 0, 30, 30, r, 0.2f);
    }

    public static void Boxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat a = InteriorMat.From(InteriorPalette.Cardboard.Mid.Shadowed(r.RandfRange(0f, 0.12f)));
        InteriorMat b = InteriorMat.From(InteriorPalette.Cardboard.Mid.Highlighted(r.RandfRange(0f, 0.08f)));
        BoxAt(c, 0, 8, 18, 16, a, r);
        BoxAt(c, 17, 12, 13, 12, b, r);
        BoxAt(c, 3, 0, 12, 9, b, r);
        c.Dust(0, 0, 30, 24, r, 0.3f);
    }

    public static void BoxAt(PixelCanvas c, int x, int y, int w, int h, InteriorMat m, RandomNumberGenerator r)
    {
        c.Part(x, y, w, h, m);
        c.Rect(x + (w / 2) - 1, y + 1, 3, h - 2, InteriorPalette.Hex(0xc8b080));
        c.Rect(x + (w / 2) - 1, y + 1, 1, h - 2, InteriorPalette.Hex(0xd8c496));
        c.Rect(x + 1, y + 3, w - 2, 1, m.Dark);
        if (w > 10)
        {
            c.Rect(x + 2, y + h - 6, 5, 3, InteriorPalette.Hex(0xe0d8c0));
            c.Rect(x + 3, y + h - 5, 3, 1, InteriorPalette.Hex(0x6a6070));
        }

        if (r.Randf() < 0.3f)
        {
            c.Line(x + w - 4, y + h - 2, x + w - 2, y + h - 5, m.Deep);
        }
    }

    public static void Bin(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat m = InteriorMat.From(InteriorPalette.Pick(r, [InteriorPalette.Hex(0x4a5a50), InteriorPalette.Hex(0x6a6e78), InteriorPalette.Hex(0x3a4a62)]));
        if (r.Randf() < 0.6f)
        {
            c.Ellipse(2, 0, 12, 6, InteriorPalette.Hex(0x2a2a30));
            c.Ellipse(3, 0, 6, 5, InteriorPalette.Hex(0x7a7a6a));
            c.Rect(5, 0, 3, 2, InteriorPalette.Hex(0xa8a090));
            c.Rect(9, 1, 4, 3, InteriorPalette.Hex(0xc0b898));
        }

        for (int y = 3; y < 22; y++)
        {
            int inset = y < 5 ? 0 : 1 + ((y - 5) / 9);
            c.Rect(inset, y, 16 - (inset * 2), 1, m.Mid);
            c.Set(inset, y, m.Light);
            c.Set(inset + 1, y, m.Hi);
            c.Set(15 - inset, y, m.Deep);
            c.Set(14 - inset, y, m.Dark);
        }

        c.Part(0, 3, 16, 3, m);
        foreach (int y in new[] { 10, 15 })
        {
            c.Rect(2, y, 12, 1, m.Dark);
            c.Rect(2, y + 1, 12, 1, m.Light);
        }

        c.Rect(2, 21, 12, 1, m.Deep);
        c.Dust(0, 0, 16, 22, r, 0.3f);
    }

    public static void PalletBoxes(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat wood = InteriorPalette.WoodMat(r);
        c.Part(0, 38, 56, 6, wood);
        for (int i = 0; i < 4; i++)
        {
            c.Rect(3 + (i * 15), 40, 6, 4, InteriorPalette.Hex(0x1c1620));
        }

        c.Rect(1, 39, 54, 1, wood.Light);
        InteriorMat card = InteriorMat.From(InteriorPalette.Cardboard.Mid.Shadowed(r.RandfRange(0f, 0.1f)));
        for (int i = 0; i < 3; i++)
        {
            BoxAt(c, 1 + (i * 18), 22, 18, 17, i % 2 == 0 ? card : InteriorMat.From(card.Mid.Highlighted(0.05f)), r);
        }

        for (int i = 0; i < 2; i++)
        {
            BoxAt(c, 8 + (i * 19), 6, 19, 17, i % 2 == 0 ? InteriorMat.From(card.Mid.Highlighted(0.05f)) : card, r);
        }

        for (int i = 0; i < 7; i++)
        {
            int x = 3 + (i * 6);
            c.Line(x, 8, x + 12, 36, InteriorPalette.Hex(0xc8d0d8).WithAlpha(0.18f));
        }

        c.Dust(0, 0, 56, 44, r, 0.25f);
    }

    public static void RackShelving(PixelCanvas c, RandomNumberGenerator r)
    {
        InteriorMat upright = InteriorMat.Hex(0x3a5a8a);
        InteriorMat beam = InteriorMat.Hex(0xc87a38);
        c.Rect(4, 0, 60, 70, InteriorPalette.Hex(0x2a2430));
        int[] levels = [22, 45, 67];
        int top = 1;
        foreach (int level in levels)
        {
            int x = 5;
            while (x < 61)
            {
                int kind = r.RandiRange(0, 3);
                int h = r.RandiRange(10, level - top - 1);
                h = Math.Min(h, level - top - 1);
                if (kind == 0)
                {
                    int w = r.RandiRange(10, 14);
                    if (x + w > 62)
                    {
                        break;
                    }

                    BoxAt(c, x, level - h, w, h, InteriorMat.From(InteriorPalette.Cardboard.Mid.Shadowed(r.RandfRange(0f, 0.12f))), r);
                    x += w + 1;
                }
                else if (kind == 1)
                {
                    if (x + 11 > 62)
                    {
                        break;
                    }

                    int bh = Math.Min(h, 14);
                    Barrel(c, x, level - bh, 11, bh, true, InteriorPalette.Pick(r, [InteriorPalette.Hex(0x3a5a8a), InteriorPalette.Hex(0x9a4a3a), InteriorPalette.Hex(0x6a6a72)]), r);
                    x += 12;
                }
                else if (kind == 2)
                {
                    if (x + 9 > 62)
                    {
                        break;
                    }

                    int bh = Math.Min(h, 9);
                    c.Part(x, level - bh, 9, bh, InteriorMat.From(InteriorPalette.Pick(r, InteriorPalette.LabelColors)));
                    c.Rect(x + 1, level - bh + 2, 7, 1, InteriorPalette.Hex(0xe0d8c0));
                    x += 10;
                }
                else
                {
                    x += r.RandiRange(3, 7);
                }
            }

            top = level + 3;
        }

        foreach (int level in levels)
        {
            c.Part(2, level, 64, 3, beam);
        }

        c.Part(0, 0, 4, 70, upright);
        c.Part(64, 0, 4, 70, upright);
        for (int y = 3; y < 66; y += 4)
        {
            c.Set(1, y, upright.Deep);
            c.Set(66, y, upright.Deep);
        }

        c.Part(0, 66, 68, 4, upright);
        c.Rect(1, 67, 66, 1, beam.Light);
        c.Dust(0, 0, 68, 70, r, 0.2f);
    }
}
