namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    // Paints the icon of a trap or a safe key; returns false for ids it does not know.
    private static bool TrapItem(PixelCanvas c, string itemId)
    {
        Action<PixelCanvas>? paint = itemId switch
        {
            "beartrap" => BearTrap,
            "spiketrap" => SpikeTrap,
            "noisetrap" => NoiseTrap,
            "tripwire" => Tripwire,
            "key_a" => c2 => SafeKey(c2, StreetRamp.Hex(0xc8a03a)),
            "key_b" => c2 => SafeKey(c2, StreetRamp.Hex(0x8a92a4)),
            _ => null,
        };

        paint?.Invoke(c);
        return paint != null;
    }

    private static void BearTrap(PixelCanvas c)
    {
        StreetRamp steel = StreetRamp.Hex(0x8a90a0);
        StreetRamp plate = StreetRamp.Hex(0x4a4c5a);
        StreetPaint.Slab(c, 2, 16, 20, 5, plate);
        c.Rect(10, 14, 4, 3, plate.Light);
        c.Polygon([new(2, 16), new(3, 7), new(7, 4), new(12, 6), new(11, 16)], steel.Mid);
        c.Polygon([new(22, 16), new(21, 7), new(17, 4), new(12, 6), new(13, 16)], steel.Dark);
        c.Line(4, 8, 7, 5, steel.Glint);
        for (int i = 0; i < 4; i++)
        {
            c.Set(4 + (i * 2), 15 - (i % 2), StreetPalette.Hex(0x1c1620));
            c.Set(5 + (i * 2), 14, steel.Light);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Set(14 + (i * 2), 15 - (i % 2), StreetPalette.Hex(0x1c1620));
            c.Set(15 + (i * 2), 14, steel.Mid);
        }

        c.Set(11, 15, StreetPalette.Rust.Mid);
        c.Set(12, 8, StreetPalette.Rust.Dark);
        c.Set(5, 19, StreetPalette.Rust.Mid);
    }

    private static void SpikeTrap(PixelCanvas c)
    {
        StreetRamp wood = StreetRamp.Hex(0x7a5436);
        StreetRamp steel = StreetRamp.Hex(0xa4acbc);
        StreetPaint.Slab(c, 2, 15, 20, 6, wood);
        c.Rect(2, 18, 20, 1, wood.Dark);
        for (int i = 0; i < 5; i++)
        {
            int x = 3 + (i * 4);
            int top = 4 + ((i % 2) * 2);
            c.Polygon([new(x, 15), new(x + 1, top), new(x + 3, 15)], steel.Mid);
            c.Line(x + 1, top + 1, x + 1, 14, steel.Light);
            c.Set(x + 1, top, steel.Glint);
            c.Line(x + 2, top + 3, x + 2, 14, steel.Dark);
        }

        c.Set(4, 17, StreetPalette.Hex(0x2a2a32));
        c.Set(19, 19, StreetPalette.Hex(0x2a2a32));
    }

    private static void NoiseTrap(PixelCanvas c)
    {
        StreetRamp red = StreetRamp.Hex(0xb8403a);
        StreetRamp brass = StreetRamp.Hex(0xd0a840);
        c.Ellipse(3, 2, 7, 7, brass.Mid);
        c.Ellipse(14, 2, 7, 7, brass.Mid);
        c.Rect(11, 3, 2, 3, StreetPalette.Hex(0x2a2a32));
        c.Ellipse(3, 6, 18, 16, red.Mid);
        c.Ellipse(5, 8, 14, 12, StreetPalette.Hex(0xe8e0c8));
        c.Rect(12, 9, 1, 5, StreetPalette.Hex(0x2a2a32));
        c.Rect(12, 13, 4, 1, StreetPalette.Hex(0x2a2a32));
        c.Set(8, 12, StreetPalette.Hex(0x2a2a32));
        c.Set(16, 12, StreetPalette.Hex(0x2a2a32));
        c.Set(12, 18, StreetPalette.Hex(0x2a2a32));
        c.Rect(21, 12, 2, 4, brass.Dark);
        c.Rect(22, 10, 1, 8, brass.Light);
        c.Set(5, 8, red.Glint);
        c.Set(4, 9, red.Glint);
        c.Rect(6, 22, 3, 1, StreetPalette.Hex(0x2a2a32));
        c.Rect(15, 22, 3, 1, StreetPalette.Hex(0x2a2a32));
    }

    private static void Tripwire(PixelCanvas c)
    {
        StreetRamp tin = StreetRamp.Hex(0xa8aab4);
        c.Rect(2, 5, 2, 15, StreetPalette.Wood.Mid);
        c.Rect(20, 5, 2, 15, StreetPalette.Wood.Mid);
        c.Set(2, 5, StreetPalette.Wood.Light);
        c.Set(20, 5, StreetPalette.Wood.Light);
        c.Line(3, 8, 20, 9, StreetPalette.Steel.Light);
        c.Line(3, 9, 20, 10, StreetPalette.Steel.Mid);
        for (int i = 0; i < 3; i++)
        {
            int x = 5 + (i * 6);
            c.Rect(x, 11, 4, 1, StreetPalette.Steel.Dark);
            StreetPaint.Cyl(c, x - 1, 12, 6, 7, tin);
            c.Rect(x, 14, 4, 2, i == 1 ? StreetPalette.RedLight : StreetPalette.Hex(0x4a7aa8));
        }
    }

    private static void SafeKey(PixelCanvas c, StreetRamp metal)
    {
        c.Ellipse(2, 2, 10, 10, metal.Mid);
        c.Ellipse(4, 4, 6, 6, StreetPalette.Hex(0x1c1620));
        c.Set(4, 3, metal.Glint);
        c.Set(5, 3, metal.Light);
        for (int i = 0; i < 12; i++)
        {
            c.Set(10 + i, 10 + i, metal.Mid);
            c.Set(11 + i, 10 + i, metal.Mid);
            c.Set(10 + i, 11 + i, metal.Dark);
        }

        c.Rect(15, 18, 4, 2, metal.Dark);
        c.Rect(19, 19, 3, 2, metal.Dark);
        c.Rect(17, 16, 3, 2, metal.Dark);
        c.Set(12, 12, metal.Glint);
        c.Set(13, 13, metal.Light);
    }
}
