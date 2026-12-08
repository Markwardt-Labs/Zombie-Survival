namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the two wheeled street props: bicycles (road, cruiser with a basket, BMX), their wrecks, scooters (kick, child and moped) and motorcycles (sport, cruiser, dirt bike). Each id has six looks, three body types in two paints each, chosen from the look number.</summary>
internal static class StreetBikes
{
    /// <summary>Maps prop ids to their painters.</summary>
    public static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> Painters = new()
    {
        ["bicycle"] = Bicycle,
        ["bike_wreck"] = BikeWreck,
        ["scooter"] = Scooter,
        ["motorcycle"] = Motorcycle,
    };

    /// <summary>The paints of a frame, tank or deck; each look picks one, so the paints of a prop never repeat within its six looks.</summary>
    public static readonly Color[] Paints =
    [
        StreetPalette.Hex(0xb03a34), StreetPalette.Hex(0x2f5fa0), StreetPalette.Hex(0x2e8a78), StreetPalette.Hex(0xd0a830), StreetPalette.Hex(0xe0e0d8), StreetPalette.Hex(0xd0702c),
        StreetPalette.Hex(0xc8588a), StreetPalette.Hex(0x4a8a3a), StreetPalette.Hex(0x34343c), StreetPalette.Hex(0x7a4a9a), StreetPalette.Hex(0x4aa0c8), StreetPalette.Hex(0x8a2a2a),
    ];

    private static readonly Color saddle = StreetPalette.Hex(0x3a2a22);

    /// <summary>Returns the paint of a look of a prop; ids are spread so that two ids do not share a paint at the same look.</summary>
    public static Color PaintOf(int look, int offset)
        => Paints[(((look % 6) * 5) + offset) % Paints.Length];

    /// <summary>Paints a bicycle: a road bike, a cruiser with fenders and a basket, or a small BMX.</summary>
    public static void Bicycle(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int look = seed % 6;
        int type = look % 3;
        int gy = c.Height - 2;
        StreetRamp paint = StreetRamp.Of(PaintOf(look, 1));
        int d = type == 2 ? 12 : 14;
        int rear = type == 2 ? 7 : 8;
        int front = type == 2 ? 28 : 27;
        Wheel(c, rear, gy, d, type == 1);
        Wheel(c, front, gy, d, type == 1);
        int hub = gy + 1 - (d / 2);
        Vector2I bracket = new(rear + 9, hub + 1);
        switch (type)
        {
            case 0:
                {
                    Vector2I seat = new(rear + 6, hub - 9);
                    Vector2I head = new(front - 3, hub - 9);
                    StreetPaint.Stroke(c, rear, hub, bracket.X, bracket.Y, 1, StreetPalette.Iron);
                    StreetPaint.Stroke(c, rear, hub, seat.X, seat.Y, 1, paint);
                    StreetPaint.Stroke(c, seat.X, seat.Y, bracket.X, bracket.Y, 2, paint);
                    StreetPaint.Stroke(c, seat.X, seat.Y, head.X, head.Y, 2, paint);
                    StreetPaint.Stroke(c, bracket.X, bracket.Y, head.X, head.Y, 2, StreetRamp.Of(paint.Mid.Shadowed(0.15f)));
                    StreetPaint.Stroke(c, head.X, head.Y, front, hub, 1, StreetPalette.Steel);
                    c.Rect(seat.X - 3, seat.Y - 2, 6, 2, saddle);
                    c.Line(head.X - 1, head.Y - 2, head.X + 3, head.Y - 2, StreetPalette.Iron.Mid, 2);
                    c.Line(head.X + 3, head.Y - 2, head.X + 3, head.Y, StreetPalette.Iron.Mid, 1);
                    break;
                }

            case 1:
                {
                    Vector2I seat = new(rear + 4, hub - 8);
                    Vector2I head = new(front - 3, hub - 9);
                    StreetPaint.Stroke(c, seat.X, seat.Y, bracket.X, bracket.Y, 2, paint);
                    StreetPaint.Stroke(c, bracket.X, bracket.Y, head.X, head.Y, 2, paint);
                    StreetPaint.Stroke(c, rear, hub, bracket.X, bracket.Y, 1, StreetPalette.Iron);
                    StreetPaint.Stroke(c, head.X, head.Y, front, hub, 1, StreetPalette.Steel);
                    c.Rect(seat.X - 4, seat.Y - 2, 8, 3, saddle);
                    c.Line(head.X, head.Y - 1, head.X - 3, head.Y - 4, StreetPalette.Steel.Mid, 1);
                    c.Line(head.X - 4, head.Y - 4, head.X - 1, head.Y - 4, StreetPalette.Iron.Mid, 2);
                    int bx = front - 2;
                    c.Rect(bx, hub - 12, 8, 6, StreetPalette.Steel.Dark);
                    for (int px = bx + 1; px < bx + 8; px += 2)
                    {
                        c.Rect(px, hub - 11, 1, 4, StreetPalette.Steel.Light);
                    }

                    c.Rect(bx, hub - 12, 8, 1, StreetPalette.Steel.Glint);
                    break;
                }

            default:
                {
                    Vector2I seat = new(rear + 5, hub - 6);
                    Vector2I head = new(front - 4, hub - 8);
                    StreetPaint.Stroke(c, rear, hub, seat.X, seat.Y, 2, paint);
                    StreetPaint.Stroke(c, seat.X, seat.Y, head.X, head.Y, 2, paint);
                    StreetPaint.Stroke(c, rear, hub, bracket.X - 1, bracket.Y, 1, StreetPalette.Iron);
                    StreetPaint.Stroke(c, bracket.X - 1, bracket.Y, head.X, head.Y, 2, StreetRamp.Of(paint.Mid.Shadowed(0.15f)));
                    StreetPaint.Stroke(c, head.X, head.Y, front, hub, 1, StreetPalette.Steel);
                    c.Rect(seat.X - 2, seat.Y - 2, 4, 2, saddle);
                    c.Line(head.X, head.Y - 1, head.X - 1, head.Y - 6, StreetPalette.Steel.Mid, 1);
                    c.Line(head.X - 4, head.Y - 6, head.X + 2, head.Y - 6, StreetPalette.Iron.Mid, 2);
                    c.Rect(rear - 1, hub + 1, 2, 2, StreetPalette.Steel.Mid);
                    break;
                }
        }

        StreetPaint.Disc(c, bracket.X - 1, bracket.Y - 1, 4, 4, StreetPalette.Steel);
        StreetPaint.Blotch(c, rear + 6, hub - 3, 2, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    /// <summary>Paints a bicycle lying on its side: flat with both wheels, with the front wheel gone, or with a bent wheel.</summary>
    public static void BikeWreck(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int look = seed % 6;
        int type = look % 3;
        int gy = c.Height - 2;
        StreetRamp paint = StreetRamp.Of(PaintOf(look, 4));
        Ring(c, 1, gy - 9, 12, 10, StreetPalette.Rubber.Mid);
        c.Line(4, gy - 5, 10, gy - 3, StreetPalette.Steel.Dark, 1);
        StreetPaint.Stroke(c, 8, gy - 5, 22, gy - 3, 2, StreetRamp.Of(paint.Mid.Shadowed(0.2f)));
        StreetPaint.Stroke(c, 14, gy - 9, 24, gy - 4, 2, paint);
        c.Rect(13, gy - 11, 6, 2, saddle);
        c.Line(22, gy - 3, 31, gy - 2, StreetPalette.Iron.Mid, 2);
        switch (type)
        {
            case 0:
                Ring(c, 24, gy - 7, 9, 7, StreetPalette.Rubber.Dark);
                c.Line(24, gy - 2, 32, gy - 8, StreetPalette.Steel.Mid, 1);
                break;
            case 1:
                c.Line(24, gy - 2, 29, gy - 8, StreetPalette.Steel.Mid, 1);
                c.Line(27, gy - 8, 31, gy - 8, StreetPalette.Iron.Mid, 2);
                break;
            default:
                c.Ellipse(23, gy - 5, 10, 4, StreetPalette.Rubber.Mid);
                c.Ellipse(25, gy - 4, 6, 2, new Color(0, 0, 0, 0));
                c.Line(22, gy - 4, 26, gy - 9, StreetPalette.Steel.Mid, 1);
                break;
        }

        StreetPaint.Blotch(c, 18, gy - 4, 3, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    /// <summary>Paints a scooter: a kick scooter, a child scooter with a basket or a moped.</summary>
    public static void Scooter(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int look = seed % 6;
        int type = look % 3;
        int gy = c.Height - 2;
        StreetRamp deck = StreetRamp.Of(PaintOf(look, 2));
        if (type == 2)
        {
            StreetPaint.Disc(c, 1, gy - 8, 8, 8, StreetPalette.Rubber);
            StreetPaint.Disc(c, 18, gy - 8, 8, 8, StreetPalette.Rubber);
            c.Ellipse(3, gy - 6, 4, 4, StreetPalette.Steel.Mid);
            c.Ellipse(20, gy - 6, 4, 4, StreetPalette.Steel.Mid);
            StreetPaint.Slab(c, 4, gy - 13, 15, 6, deck);
            StreetPaint.Slab(c, 15, gy - 17, 5, 10, deck);
            c.Rect(5, gy - 16, 9, 3, saddle);
            c.Line(19, gy - 18, 19, 4, StreetPalette.Steel.Mid, 2);
            c.Line(15, 4, 24, 4, StreetPalette.Rubber.Mid, 2);
            c.Rect(21, 6, 3, 3, StreetPalette.Steel.Light);
            c.Rect(1, gy - 9, 5, 2, deck.Dark);
            c.Line(3, gy - 4, 8, gy - 2, StreetPalette.Steel.Dark, 2);
        }
        else
        {
            c.Ellipse(1, gy - 6, 6, 6, StreetPalette.Rubber.Mid);
            c.Ellipse(19, gy - 6, 6, 6, StreetPalette.Rubber.Mid);
            c.Rect(3, gy - 8, 18, 3, deck.Mid);
            c.Rect(3, gy - 8, 18, 1, deck.Light);
            c.Rect(3, gy - 6, 18, 1, deck.Dark);
            c.Line(21, gy - 8, 22, 3, StreetPalette.Steel.Mid, 2);
            c.Line(18, 3, 25, 3, StreetPalette.Rubber.Mid, 2);
            c.Set(22, 2, StreetPalette.Steel.Glint);
            if (type == 1)
            {
                c.Rect(18, 7, 6, 5, StreetPalette.Steel.Dark);
                c.Rect(18, 7, 6, 1, StreetPalette.Steel.Glint);
                c.Rect(20, 8, 1, 3, StreetPalette.Steel.Light);
            }
        }

        StreetPaint.Blotch(c, 12, gy - 7, 2, 1, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    /// <summary>Paints a motorcycle: a sport bike, a cruiser with raised bars and a long fork, or a dirt bike with a high fender.</summary>
    public static void Motorcycle(PixelCanvas c, RandomNumberGenerator random, int seed)
    {
        int look = seed % 6;
        int type = look % 3;
        int gy = c.Height - 2;
        StreetRamp paint = StreetRamp.Of(PaintOf(look, 3));
        int wheel = type == 2 ? 13 : 12;
        int rear = 2;
        int front = c.Width - 2 - wheel;
        foreach (int x in new[] { rear, front })
        {
            StreetPaint.Disc(c, x, gy + 1 - wheel, wheel, wheel, StreetPalette.Rubber);
            c.Ellipse(x + 3, gy - wheel + 4, wheel - 6, wheel - 6, StreetPalette.Steel.Mid);
            c.Set(x + (wheel / 2), gy + 1 - (wheel / 2), StreetPalette.Steel.Glint);
            if (type == 2)
            {
                for (int a = 0; a < wheel; a += 3)
                {
                    c.Set(x + a, gy + 1 - wheel + ((a % 2) * 1), StreetPalette.Rubber.Light);
                }
            }
        }

        int rearHub = rear + (wheel / 2);
        int frontHub = front + (wheel / 2);
        int hubY = gy + 1 - (wheel / 2);
        switch (type)
        {
            case 0:
                StreetPaint.Stroke(c, rearHub, hubY, 18, 12, 2, StreetPalette.Iron);
                StreetPaint.Stroke(c, 18, 12, frontHub, hubY, 2, StreetPalette.Steel);
                StreetPaint.Slab(c, 14, 5, 12, 6, paint);
                StreetPaint.Slab(c, 6, 8, 9, 3, StreetPalette.Rubber);
                StreetPaint.Slab(c, 15, 12, 9, 6, StreetPalette.Iron);
                c.Line(25, 5, 29, 2, StreetPalette.Steel.Mid, 1);
                c.Rect(28, 1, 3, 2, StreetPalette.Steel.Light);
                c.Line(5, hubY + 1, 14, hubY + 2, StreetPalette.Steel.Dark, 2);
                break;
            case 1:
                StreetPaint.Stroke(c, rearHub, hubY, 18, 13, 2, StreetPalette.Iron);
                StreetPaint.Stroke(c, 24, 4, frontHub + 1, hubY, 1, StreetPalette.Steel);
                StreetPaint.Stroke(c, 18, 12, frontHub, hubY, 1, StreetPalette.Iron);
                StreetPaint.Slab(c, 15, 4, 11, 6, paint);
                StreetPaint.Slab(c, 4, 7, 11, 4, StreetPalette.Rubber);
                StreetPaint.Slab(c, 15, 11, 9, 6, StreetPalette.Iron);
                c.Line(24, 4, 25, 1, StreetPalette.Steel.Mid, 1);
                c.Line(25, 1, 31, 1, StreetPalette.Steel.Mid, 2);
                c.Rect(31, 2, 2, 2, StreetPalette.Steel.Glint);
                c.Line(6, hubY + 1, 22, hubY + 3, StreetPalette.Steel.Light, 2);
                break;
            default:
                StreetPaint.Stroke(c, rearHub, hubY, 18, 12, 2, StreetPalette.Iron);
                StreetPaint.Stroke(c, 22, 5, frontHub, hubY, 2, StreetPalette.Steel);
                StreetPaint.Slab(c, 14, 5, 10, 5, paint);
                StreetPaint.Slab(c, 4, 4, 11, 3, StreetRamp.Of(paint.Mid.Shadowed(0.1f)));
                StreetPaint.Slab(c, 15, 10, 8, 6, StreetPalette.Iron);
                c.Line(22, 5, 26, 1, StreetPalette.Steel.Mid, 1);
                c.Line(24, 1, 29, 1, StreetPalette.Rubber.Mid, 2);
                StreetPaint.Slab(c, 29, 4, 7, 3, paint);
                c.Rect(31, 5, 3, 1, StreetPalette.Hex(0xe8e4d4));
                c.Line(5, hubY - 2, 13, hubY, StreetPalette.Steel.Dark, 2);
                break;
        }

        StreetPaint.Blotch(c, 20, 14, 2, 2, StreetPalette.Rust.Mid, random, 1f);
        c.Outline(StreetPalette.Outline);
    }

    private static void Wheel(PixelCanvas c, int cx, int gy, int diameter, bool fender)
    {
        int x = cx - (diameter / 2);
        int y = gy + 1 - diameter;
        Ring(c, x, y, diameter, diameter, StreetPalette.Rubber.Mid);
        int hub = y + (diameter / 2);
        c.Line(cx - (diameter / 2) + 2, hub, cx + (diameter / 2) - 2, hub, StreetPalette.Steel.Dark, 1);
        c.Line(cx, y + 2, cx, gy - 1, StreetPalette.Steel.Dark, 1);
        c.Set(cx, hub, StreetPalette.Steel.Glint);
        if (fender)
        {
            c.Line(x + 1, hub - 2, cx, y - 1, StreetPalette.Steel.Light, 1);
            c.Line(cx, y - 1, x + diameter - 1, hub - 2, StreetPalette.Steel.Mid, 1);
        }
    }

    private static void Ring(PixelCanvas c, int x, int y, int w, int h, Color color)
    {
        c.Ellipse(x, y, w, h, color);
        float cx = x + (w / 2f);
        float cy = y + (h / 2f);
        float rx = (w / 2f) - 1.6f;
        float ry = (h / 2f) - 1.6f;
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                float nx = (px + 0.5f - cx) / rx;
                float ny = (py + 0.5f - cy) / ry;
                if ((nx * nx) + (ny * ny) < 1f)
                {
                    c.Put(px, py, new Color(0, 0, 0, 0));
                }
            }
        }
    }
}
