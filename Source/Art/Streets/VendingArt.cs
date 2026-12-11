namespace Markwardt.ZombieSurvival;

/// <summary>Paints what stands behind the glass of a vending machine: rows of cans, bottles and snack packets on their coils, the bare coils of a sold out machine, and the broken front of one that was smashed. Every machine of rooms and sidewalks shares these, so an open one matches the shut one.</summary>
internal static class VendingArt
{
    private static readonly Color inside = StreetPalette.Hex(0x1e1c2a);

    private static readonly Color deepInside = StreetPalette.Hex(0x0e0c15);

    private static readonly Color rim = StreetPalette.Hex(0xd0d4dc);

    private static readonly Color rail = StreetPalette.Hex(0x8a909c);

    private static readonly Color railShade = StreetPalette.Hex(0x3a3e4a);

    private static readonly Color coil = StreetPalette.Hex(0x5c6270);

    private static readonly Color glassEdge = StreetPalette.Hex(0xdcf0f6);

    private static readonly Color glass = new(0.66f, 0.84f, 0.9f, 0.3f);

    private static readonly Color[] wares =
    [
        StreetPalette.Hex(0xc8483a), StreetPalette.Hex(0xe08a30), StreetPalette.Hex(0xe0c040), StreetPalette.Hex(0x58a060),
        StreetPalette.Hex(0x4a80c0), StreetPalette.Hex(0xe0e0d4), StreetPalette.Hex(0x9a5aa0),
    ];

    /// <summary>The window of the machine of a room.</summary>
    public static Rect2I IndoorWindow => new(3, 4, 19, 37);

    /// <summary>The delivery bin of the machine of a room.</summary>
    public static Rect2I IndoorBin => new(3, 45, 19, 11);

    /// <summary>The window of the single machine of a sidewalk.</summary>
    public static Rect2I SidewalkWindow => new(4, 5, 16, 31);

    /// <summary>The delivery bin of the single machine of a sidewalk.</summary>
    public static Rect2I SidewalkBin => new(6, 38, 18, 8);

    /// <summary>Paints a shut window: its shelves full of goods, or the bare coils of a sold out machine.</summary>
    public static void Stock(PixelCanvas c, Rect2I window, int seed, bool soldOut = false)
    {
        SeededRandom random = SeededRandom.From(seed, 9741);
        (int shelves, int pitch, int count, int left) = Shelving(window);
        c.Rect(window.Position.X, window.Position.Y, window.Size.X, window.Size.Y, inside);
        int first = random.Int(0, 3);
        for (int shelf = 0; shelf < shelves; shelf++)
        {
            int floor = window.Position.Y + ((shelf + 1) * pitch) - 2;
            int tall = Math.Min(7, pitch - 3);
            Color ware = wares[random.Int(0, wares.Length)];
            for (int slot = 0; slot < count; slot++)
            {
                int x = left + (slot * 4);
                // Now and then a coil has run out.
                if (soldOut || random.Chance(0.08f))
                {
                    Coil(c, x, floor);
                    continue;
                }

                Item(c, x, floor, tall, (first + shelf) % 3, ware);
            }

            Shelf(c, window, floor, rail);
            for (int slot = 0; slot < count; slot++)
            {
                c.Set(left + (slot * 4) + 1, floor + 1, rim);
            }
        }

        c.Rect(window.Position.X, window.Position.Y, window.Size.X, 1, StreetPalette.Hex(0xf0e8c8));
        c.Line(window.Position.X + 1, window.End.Y - 6, window.Position.X + (window.Size.X / 2), window.Position.Y + 2, glassEdge.WithAlpha(0.2f));
        c.Line(window.Position.X + 3, window.End.Y - 5, window.Position.X + (window.Size.X / 2) + 2, window.Position.Y + 2, glassEdge.WithAlpha(0.1f));
    }

    /// <summary>Paints a smashed machine over its shut picture: the window knocked in with jagged glass left in the frame, bare coils, a few things left behind, and the flap of the delivery bin hanging loose.</summary>
    public static void Smashed(PixelCanvas c, Rect2I window, Rect2I bin, int seed)
    {
        SeededRandom random = SeededRandom.From(seed, 9742);
        (int shelves, int pitch, int count, int left) = Shelving(window);
        int l = window.Position.X;
        int t = window.Position.Y;
        int w = window.Size.X;
        int h = window.Size.Y;
        c.Rect(l, t, w, h, deepInside);

        // What was left: one packet still caught in its coil, and a can that fell on its side a shelf down.
        int caughtShelf = random.Int(0, shelves);
        int caughtSlot = random.Int(0, count);
        int fallenShelf = (caughtShelf + 1 + random.Int(0, Math.Max(1, shelves - 1))) % shelves;
        for (int shelf = 0; shelf < shelves; shelf++)
        {
            int floor = t + ((shelf + 1) * pitch) - 2;
            for (int slot = 0; slot < count; slot++)
            {
                int x = left + (slot * 4);
                Coil(c, x, floor);
                if (shelf == caughtShelf && slot == caughtSlot)
                {
                    Item(c, x, floor + 1, Math.Min(7, pitch - 3), 2, wares[random.Int(0, wares.Length)]);
                }
            }

            if (shelf == fallenShelf)
            {
                Can(c, l + 2 + random.Int(0, Math.Max(1, w - 9)), floor - 3, wares[random.Int(0, wares.Length)]);
            }

            // One shelf rail is bent down at its end.
            Shelf(c, window, floor, coil);
            if (shelf == shelves - 2)
            {
                c.Rect(window.End.X - 5, floor, 5, 2, deepInside);
                c.Line(window.End.X - 6, floor, window.End.X - 1, floor + 3, rail);
            }
        }

        // The glass that stayed in the frame: long uneven teeth, a big one up one side and another from the opposite foot, never the same twice.
        bool mirrored = random.Chance(0.5f);
        Vector2I At(float across, float down)
        {
            int dx = Math.Clamp((int)MathF.Round(across * (w - 1)), 0, w - 1);
            int dy = Math.Clamp((int)MathF.Round(down * (h - 1)), 0, h - 1);
            return new Vector2I(mirrored ? l + w - 1 - dx : l + dx, t + dy);
        }

        float reach = random.Range(0.8f, 1.15f);
        Shard(c, [At(0f, 0f), At(0.8f * reach, 0f), At(0.3f, 0.08f), At(0.42f * reach, 0.1f), At(0.1f, 0.2f), At(0.28f * reach, 0.27f), At(0f, 0.5f * reach)]);
        float rise = random.Range(0.85f, 1.15f);
        Shard(c, [At(1f, 1f), At(1f, 1f - (0.42f * rise)), At(0.8f, 0.8f), At(0.76f, 0.86f), At(0.58f, 1f - (0.2f * rise)), At(0.52f, 0.93f), At(0.2f, 1f)]);
        Shard(c, [At(0f, 1f), At(0f, 1f - (0.22f * reach)), At(0.14f, 0.93f), At(0.2f, 1f)]);
        if (random.Chance(0.6f))
        {
            Shard(c, [At(1f, 0f), At(0.84f, 0f), At(0.92f, 0.07f), At(1f, 0.2f * rise)]);
        }

        // The flap of the bin has swung out and hangs askew under the dark of the chute, a can jammed behind it.
        int bx = bin.Position.X;
        int by = bin.Position.Y;
        c.Rect(bx, by, bin.Size.X, bin.Size.Y, StreetPalette.Hex(0x3c3a46));
        c.Rect(bx + 2, by + 1, bin.Size.X - 4, bin.Size.Y - 3, deepInside);
        Can(c, bx + 3 + random.Int(0, Math.Max(1, bin.Size.X - 11)), bin.End.Y - 6, wares[random.Int(0, wares.Length)]);
        int hinge = bin.End.Y - 3;
        int sag = random.Int(1, 3);
        for (int dx = 1; dx < bin.Size.X - 1; dx++)
        {
            int y = hinge + (mirrored ? bin.Size.X - 1 - dx : dx) * sag / bin.Size.X;
            c.Set(bx + dx, y, StreetPalette.Hex(0xb4b2be));
            c.Set(bx + dx, y + 1, StreetPalette.Hex(0x72707e));
            c.Set(bx + dx, y + 2, StreetPalette.Hex(0x2a2832));
        }

        // Bright scratches where something levered at the frame.
        c.Line(window.End.X, t + (h / 2), window.End.X + 1, t + (h / 2) + 3, rim);
        c.Set(window.End.X, t + (h / 2) + 5, rim);
    }

    private static (int Shelves, int Pitch, int Count, int Left) Shelving(Rect2I window)
    {
        int shelves = Math.Max(3, window.Size.Y / 9);
        int count = (window.Size.X - 1) / 4;
        return (shelves, window.Size.Y / shelves, count, window.Position.X + ((window.Size.X - ((count * 4) - 1)) / 2));
    }

    private static void Shelf(PixelCanvas c, Rect2I window, int floor, Color lip)
    {
        c.Rect(window.Position.X, floor, window.Size.X, 1, lip);
        c.Rect(window.Position.X, floor + 1, window.Size.X, 1, railShade);
    }

    // The front of a spiral that carries a row of goods.
    private static void Coil(PixelCanvas c, int x, int floor)
    {
        c.Set(x, floor - 2, coil);
        c.Set(x + 1, floor - 3, coil);
        c.Set(x + 2, floor - 2, coil.Darkened(0.25f));
        c.Set(x + 1, floor - 1, coil.Darkened(0.25f));
    }

    private static void Item(PixelCanvas c, int x, int floor, int tall, int shape, Color ware)
    {
        int top = floor - tall;
        switch (shape)
        {
            case 0:
                // A can: a silver rim over a labelled body.
                c.Rect(x, top + 1, 3, tall - 1, ware);
                c.Rect(x, top + 1, 1, tall - 1, ware.Lightened(0.3f));
                c.Rect(x + 2, top + 1, 1, tall - 1, ware.Darkened(0.3f));
                c.Rect(x, top + 1, 3, 1, rim);
                c.Rect(x, top + 1 + (tall / 2), 3, 1, rim.Darkened(0.05f));
                break;
            case 1:
                // A bottle: cap, neck and a banded body.
                c.Set(x + 1, top, rim);
                c.Set(x + 1, top + 1, ware.Lightened(0.35f));
                c.Rect(x, top + 2, 3, tall - 2, ware.Darkened(0.12f));
                c.Rect(x, top + 2, 1, tall - 2, ware.Lightened(0.35f));
                c.Rect(x, floor - 3, 3, 2, ware.Lightened(0.5f));
                break;
            default:
                // A packet: crimped at both ends with a bright patch on it.
                c.Set(x, top + 1, ware.Lightened(0.35f));
                c.Set(x + 2, top + 1, ware.Lightened(0.35f));
                c.Rect(x, top + 2, 3, tall - 3, ware);
                c.Rect(x + 1, top + 2, 1, tall - 3, ware.Lightened(0.2f));
                c.Set(x + 1, top + (tall / 2) + 1, rim);
                c.Set(x, floor - 1, ware.Darkened(0.35f));
                c.Set(x + 2, floor - 1, ware.Darkened(0.35f));
                break;
        }
    }

    // A can lying on its side.
    private static void Can(PixelCanvas c, int x, int y, Color ware)
    {
        c.Rect(x, y, 6, 3, ware);
        c.Rect(x, y, 6, 1, ware.Lightened(0.3f));
        c.Rect(x, y + 2, 6, 1, ware.Darkened(0.35f));
        c.Rect(x, y, 1, 3, rim);
        c.Rect(x + 5, y, 1, 3, rim.Darkened(0.35f));
    }

    private static void Shard(PixelCanvas c, Vector2I[] points)
    {
        c.Polygon(points, glass);
        // The broken edge catches the light; the sides along the frame do not.
        for (int i = 1; i < points.Length - 1; i++)
        {
            c.Line(points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y, glassEdge.WithAlpha(0.62f));
        }

        // A glint on the point of each tooth.
        for (int i = 2; i < points.Length - 1; i += 2)
        {
            c.Set(points[i].X, points[i].Y, glassEdge);
        }
    }
}
