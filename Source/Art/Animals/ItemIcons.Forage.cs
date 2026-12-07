namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of a fishing, foraging or snaring item; returns false for ids it does not know.
    private static bool ForageItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "fishingrod" => FishingRod,
            "snare" => SnareIcon,
            "berries" => Berries,
            "herbs" => Herbs,
            "mushroom" => Mushroom,
            "fish" => c2 => FishIcon(c2, false),
            "cookedfish" => c2 => FishIcon(c2, true),
            "rabbit" => c2 => RabbitIcon(c2, false),
            "cookedrabbit" => c2 => RabbitIcon(c2, true),
            "mushroomstew" => Stew,
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void Clear(PixelCanvas c, int x, int y, int width, int height)
    {
        float cx = x + (width / 2f);
        float cy = y + (height / 2f);
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                float nx = (px + 0.5f - cx) / (width / 2f);
                float ny = (py + 0.5f - cy) / (height / 2f);
                if ((nx * nx) + (ny * ny) <= 1f)
                {
                    c.Put(px, py, new Color(0, 0, 0, 0));
                }
            }
        }
    }

    private static void FishingRod(PixelCanvas c)
    {
        StreetRamp rod = StreetRamp.Hex(0x9a6c3e);
        StreetRamp cork = StreetRamp.Hex(0xc8a070);
        c.Line(3, 21, 19, 3, rod.Dark, 2);
        c.Line(4, 20, 19, 3, rod.Mid);
        c.Line(3, 21, 7, 17, cork.Mid, 3);
        c.Rect(8, 15, 5, 4, StreetPalette.Steel.Mid);
        c.Rect(9, 16, 3, 2, StreetPalette.Steel.Light);
        c.Set(10, 17, StreetPalette.Iron.Dark);
        c.Line(19, 3, 21, 12, StreetPalette.Hex(0xe8e4d4));
        c.Ellipse(19, 12, 4, 5, StreetPalette.Hex(0xe8e4dc));
        c.Rect(19, 14, 4, 2, StreetPalette.Hex(0xc8342c));
        c.Set(21, 18, StreetPalette.Steel.Light);
        c.Set(22, 19, StreetPalette.Steel.Light);
        c.Set(21, 20, StreetPalette.Steel.Light);
    }

    private static void SnareIcon(PixelCanvas c)
    {
        StreetRamp wood = StreetPalette.Wood;
        c.Line(6, 22, 8, 7, wood.Dark, 3);
        c.Line(7, 21, 8, 8, wood.Mid, 1);
        c.Ellipse(8, 4, 14, 11, StreetPalette.Steel.Mid);
        Clear(c, 10, 6, 10, 7);
        c.Line(8, 8, 12, 4, StreetPalette.Steel.Light);
        c.Set(20, 11, StreetPalette.Steel.Light);
        c.Line(10, 18, 17, 20, StreetPalette.Steel.Dark);
        c.Rect(14, 19, 5, 2, wood.Mid);
        c.Set(7, 8, StreetPalette.Steel.Glint);
    }

    private static void Berries(PixelCanvas c)
    {
        StreetRamp leaf = StreetPalette.Leaf;
        c.Polygon([new(11, 3), new(17, 5), new(14, 9), new(10, 7)], leaf.Mid);
        c.Polygon([new(11, 3), new(6, 4), new(8, 8), new(11, 7)], leaf.Light);
        c.Line(11, 3, 11, 10, leaf.Dark);
        Color red = StreetPalette.Hex(0xc02a3a);
        Color blue = StreetPalette.Hex(0x4a3a9a);
        (int X, int Y, Color Color)[] fruit = [(5, 12, red), (10, 11, red), (15, 12, blue), (7, 16, red), (13, 16, blue), (18, 16, red), (10, 19, red), (15, 20, blue)];
        foreach ((int x, int y, Color color) in fruit)
        {
            c.Ellipse(x, y, 5, 5, color);
            c.Set(x + 1, y + 1, color.Lightened(0.55f));
            c.Set(x + 3, y + 3, color.Darkened(0.35f));
        }
    }

    private static void Herbs(PixelCanvas c)
    {
        StreetRamp leaf = StreetRamp.Hex(0x5c8a46);
        for (int i = 0; i < 6; i++)
        {
            int x = 6 + (i * 2);
            int top = 3 + ((i * 5) % 7);
            c.Line(12, 20, x, top + 3, leaf.Dark);
            c.Ellipse(x - 2, top, 5, 6, i % 2 == 0 ? leaf.Mid : leaf.Light);
            c.Set(x, top + 1, leaf.Glint);
        }

        c.Rect(9, 17, 7, 3, StreetPalette.Hex(0xa8794a));
        c.Rect(9, 17, 7, 1, StreetPalette.Hex(0xc8a070));
        c.Set(10, 6, StreetPalette.Hex(0xb48ad8));
        c.Set(15, 8, StreetPalette.Hex(0xb48ad8));
    }

    private static void Mushroom(PixelCanvas c)
    {
        c.Rect(10, 12, 5, 9, StreetPalette.Hex(0xe8dcc0));
        c.Rect(10, 12, 2, 9, StreetPalette.Hex(0xf6efdc));
        c.Rect(13, 14, 2, 7, StreetPalette.Hex(0xc8b898));
        c.Ellipse(3, 4, 19, 12, StreetPalette.Hex(0xa8682e));
        c.Rect(5, 5, 15, 2, StreetPalette.Hex(0xc88c4c));
        c.Rect(4, 13, 17, 2, StreetPalette.Hex(0x7a4820));
        c.Rect(7, 8, 3, 2, StreetPalette.Hex(0xf2ead8));
        c.Rect(14, 7, 2, 2, StreetPalette.Hex(0xf2ead8));
        c.Rect(17, 10, 2, 2, StreetPalette.Hex(0xf2ead8));
        c.Set(5, 11, StreetPalette.Hex(0xf2ead8));
    }

    private static void FishIcon(PixelCanvas c, bool cooked)
    {
        Color body = cooked ? StreetPalette.Hex(0xc8863a) : StreetPalette.Hex(0x7c9cb4);
        Color belly = cooked ? StreetPalette.Hex(0xe8b866) : StreetPalette.Hex(0xd4e0e8);
        Color fin = cooked ? StreetPalette.Hex(0x8a5a26) : StreetPalette.Hex(0x4a6a86);
        c.Polygon([new(17, 12), new(23, 6), new(22, 12), new(23, 18)], fin);
        c.Ellipse(1, 6, 19, 12, body);
        c.Ellipse(2, 12, 17, 5, belly);
        c.Rect(4, 7, 12, 2, body.Lightened(0.25f));
        c.Polygon([new(8, 6), new(11, 2), new(14, 6)], fin);
        c.Polygon([new(9, 17), new(11, 20), new(13, 17)], fin);
        c.Set(5, 11, StreetPalette.Hex(0x14161c));
        c.Set(4, 11, StreetPalette.Hex(0xf6f6f2));
        c.Line(8, 9, 8, 15, body.Darkened(0.3f));
        if (cooked)
        {
            for (int i = 0; i < 3; i++)
            {
                c.Line(10 + (i * 3), 8, 10 + (i * 3), 15, StreetPalette.Hex(0x4a2a14));
            }

            c.Set(20, 3, StreetPalette.Hex(0xd0d0d4));
            c.Set(19, 2, StreetPalette.Hex(0xd0d0d4));
            c.Set(21, 1, StreetPalette.Hex(0xd0d0d4));
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                c.Set(9 + (i * 3), 10 + (i % 2), body.Darkened(0.2f));
            }
        }
    }

    private static void RabbitIcon(PixelCanvas c, bool cooked)
    {
        if (cooked)
        {
            Color skin = StreetPalette.Hex(0xb8742e);
            c.Ellipse(3, 5, 17, 14, skin);
            c.Ellipse(5, 6, 11, 5, StreetPalette.Hex(0xe0a050));
            c.Ellipse(8, 11, 9, 6, StreetPalette.Hex(0x8a4c1c));
            c.Rect(17, 15, 6, 3, StreetPalette.Hex(0xece4d0));
            c.Ellipse(21, 14, 3, 5, StreetPalette.Hex(0xece4d0));
            c.Set(6, 8, StreetPalette.Hex(0xf0c880));
            c.Set(12, 7, StreetPalette.Hex(0x4c8a3a));
            c.Set(13, 8, StreetPalette.Hex(0x4c8a3a));
            c.Set(9, 16, StreetPalette.Hex(0x4c8a3a));
            return;
        }

        Color fur = StreetPalette.Hex(0x9a8a78);
        c.Ellipse(3, 10, 16, 11, fur);
        c.Ellipse(5, 13, 12, 7, StreetPalette.Hex(0xd8ccbc));
        c.Ellipse(14, 6, 8, 8, fur);
        c.Polygon([new(15, 7), new(14, 0), new(17, 1), new(18, 7)], fur);
        c.Polygon([new(18, 7), new(19, 1), new(22, 2), new(21, 8)], fur.Darkened(0.2f));
        c.Set(16, 3, StreetPalette.Hex(0xd8a0a0));
        c.Set(20, 9, StreetPalette.Hex(0x14161c));
        c.Set(22, 11, StreetPalette.Hex(0xd88c8c));
        c.Ellipse(1, 14, 4, 4, StreetPalette.Hex(0xf0ece4));
        c.Rect(7, 19, 4, 2, fur.Darkened(0.2f));
        c.Rect(15, 19, 4, 2, fur.Darkened(0.2f));
    }

    private static void Stew(PixelCanvas c)
    {
        StreetRamp bowl = StreetRamp.Hex(0xd8d0c0);
        c.Ellipse(2, 12, 20, 9, bowl.Dark);
        c.Rect(2, 12, 20, 5, bowl.Mid);
        c.Ellipse(2, 9, 20, 7, bowl.Light);
        c.Ellipse(4, 10, 16, 5, StreetPalette.Hex(0x8a5a2a));
        c.Ellipse(6, 10, 7, 3, StreetPalette.Hex(0xb07a3e));
        c.Ellipse(11, 11, 5, 3, StreetPalette.Hex(0xc8a070));
        c.Set(8, 11, StreetPalette.Hex(0x5c8a46));
        c.Set(16, 12, StreetPalette.Hex(0x5c8a46));
        c.Set(14, 10, StreetPalette.Hex(0xe8dcc0));
        c.Rect(8, 20, 8, 2, bowl.Dark);
        for (int i = 0; i < 3; i++)
        {
            int x = 8 + (i * 4);
            c.Line(x, 7, x + 1, 3, StreetPalette.Hex(0xd8dce4));
            c.Set(x + 1, 2, StreetPalette.Hex(0xe8ecf0));
        }
    }
}
