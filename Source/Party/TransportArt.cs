namespace Markwardt.ZombieSurvival;

/// <summary>Paints the flat sprites of the rail handcar and sewer boat a figure stands on and of the open car a figure sits in.</summary>
public static class TransportArt
{
    /// <summary>How many pixels a figure is lifted to stand on the deck.</summary>
    public static readonly float Lift = 4f;

    /// <summary>How many pixels a driver is let down into a car, so the legs are behind its body.</summary>
    public static readonly float Seat = 1f;

    private static readonly Dictionary<(RideKind Ride, RideLook Look), ImageTexture> textures = [];

    /// <summary>Returns the sprite of a ride, painted the first time.</summary>
    public static ImageTexture Of(RideKind ride, RideLook look = default)
    {
        if (!textures.TryGetValue((ride, look), out ImageTexture? texture))
        {
            texture = Paint(ride, look).ToTexture();
            textures[(ride, look)] = texture;
        }

        return texture;
    }

    /// <summary>Returns where the lamp of a ride sits from its centre when it faces right: the headlight of a car, the bow lantern of a boat, the pole lamp of a handcar.</summary>
    public static (float X, float Y) LampSpot(RideKind ride)
        => ride switch
        {
            RideKind.Boat => (25f, -8f),
            RideKind.Handcar => (21f, -9f),
            _ => (25f, -9f),
        };

    /// <summary>Returns a canvas painted for a ride, for the props of the base that show the same vehicles parked.</summary>
    public static PixelCanvas Paint(RideKind ride, RideLook look = default)
        => ride switch { RideKind.Boat => Boat(look), RideKind.Car => Car(false, look), RideKind.UpgradedCar => Car(true, look), _ => Handcar(look) };

    /// <summary>Returns what lies beside a ride left at its mooring: a bollard with the boat's line and a coil of rope, or a chock and an oil can by the handcar.</summary>
    public static PixelCanvas Mooring(RideKind ride)
    {
        PixelCanvas canvas = new(22, 16);
        Color iron = new(0.24f, 0.25f, 0.28f);
        Color rope = new(0.68f, 0.56f, 0.36f);
        if (ride == RideKind.Boat)
        {
            canvas.Rect(11, 6, 5, 10, iron);
            canvas.Rect(10, 5, 7, 2, iron.Lightened(0.25f));
            canvas.Line(0, 7, 5, 11, rope);
            canvas.Line(5, 11, 11, 9, rope);
            canvas.Rect(11, 8, 5, 2, rope.Darkened(0.15f));
            canvas.Ellipse(16, 12, 6, 4, rope.Darkened(0.25f));
            canvas.Ellipse(18, 13, 2, 2, rope.Lightened(0.15f));
        }
        else
        {
            canvas.Polygon([new Vector2I(2, 15), new Vector2I(9, 15), new Vector2I(9, 11)], new Color(0.45f, 0.33f, 0.2f));
            canvas.Rect(13, 9, 6, 7, new Color(0.34f, 0.42f, 0.28f));
            canvas.Rect(13, 9, 6, 1, new Color(0.55f, 0.62f, 0.45f));
            canvas.Line(18, 9, 21, 6, iron.Lightened(0.3f));
        }

        canvas.Outline(new Color(0.04f, 0.04f, 0.05f));
        return canvas;
    }

    private static PixelCanvas Handcar(RideLook look)
    {
        PixelCanvas canvas = new(52, 16);
        Color rail = new(0.32f, 0.33f, 0.36f);
        Color deck = new(0.46f, 0.36f, 0.22f);
        Color iron = new(0.2f, 0.21f, 0.24f);
        Color rust = look.Paint switch { 1 => new Color(0.24f, 0.46f, 0.3f), 2 => new Color(0.22f, 0.4f, 0.6f), _ => new Color(0.6f, 0.3f, 0.14f) };
        canvas.Rect(0, 13, 52, 2, rail);
        canvas.Rect(0, 15, 52, 1, rail.Darkened(0.4f));
        for (int x = 3; x < 52; x += 9)
        {
            canvas.Rect(x, 15, 3, 1, new Color(0.25f, 0.18f, 0.1f));
        }

        canvas.Bevel(4, 6, 44, 5, deck, 0.2f, 0.35f);
        canvas.Rect(4, 6, 44, 1, deck.Lightened(0.25f));
        for (int x = 8; x < 46; x += 8)
        {
            canvas.Rect(x, 7, 1, 3, deck.Darkened(0.35f));
        }

        canvas.Rect(4, 10, 44, 1, iron);
        foreach (int x in new[] { 9, 38 })
        {
            canvas.Ellipse(x, 10, 7, 6, iron);
            canvas.Ellipse(x + 2, 12, 3, 3, rail.Lightened(0.15f));
            canvas.Put(x + 3, 13, iron);
        }

        canvas.Rect(24, 1, 2, 6, iron);
        canvas.Rect(19, 0, 12, 2, rust);
        canvas.Rect(19, 0, 12, 1, rust.Lightened(0.25f));
        canvas.Rect(46, 5, 4, 2, new Color(0.7f, 0.55f, 0.15f));
        Lantern(canvas, 47, 1, 5);
        if (look.Wear >= 1)
        {
            Rust(canvas, [(6, 9), (17, 8), (30, 9), (43, 7)]);
        }

        if (look.Wear >= 2)
        {
            canvas.Rect(26, 6, 10, 4, deck.Darkened(0.28f));
            canvas.Put(27, 7, iron);
            canvas.Put(34, 8, iron);
        }

        if (look.Load >= 1)
        {
            Sack(canvas, 6, 2);
        }

        if (look.Load >= 2)
        {
            Crate(canvas, 35, 1);
        }

        if (look.Load >= 3)
        {
            Jerry(canvas, 13, 0);
        }

        if (look.Mud == 2)
        {
            Snow(canvas, [(5, 5, 4), (22, 0, 6), (40, 5, 5)]);
        }
        else if (look.Mud == 1)
        {
            Mud(canvas, [(8, 11), (14, 12), (37, 11), (45, 12)]);
        }

        canvas.Outline(new Color(0.04f, 0.04f, 0.05f));
        return canvas;
    }

    // An open car whose sides reach the waist of a seated driver, so the head and chest show above the door line and nothing shows under the body.
    private static PixelCanvas Car(bool upgraded, RideLook look)
    {
        PixelCanvas canvas = new(56, 24);
        Color paint = upgraded
            ? look.Paint switch { 1 => new Color(0.78f, 0.4f, 0.1f), 2 => new Color(0.46f, 0.12f, 0.22f), _ => new Color(0.72f, 0.18f, 0.14f) }
            : look.Paint switch { 1 => new Color(0.36f, 0.42f, 0.24f), 2 => new Color(0.7f, 0.54f, 0.16f), 3 => new Color(0.56f, 0.47f, 0.34f), 4 => new Color(0.2f, 0.4f, 0.4f), _ => new Color(0.3f, 0.42f, 0.5f) };
        Color glass = new(0.55f, 0.75f, 0.85f, 0.55f);
        Color iron = new(0.17f, 0.18f, 0.2f);
        Color tire = new(0.08f, 0.08f, 0.09f);
        Color hub = new(0.62f, 0.64f, 0.68f);
        canvas.Rect(12, 18, 31, 4, iron);
        canvas.Bevel(1, 9, 54, 11, paint, 0.22f, 0.35f);
        canvas.Rect(1, 9, 54, 1, paint.Lightened(0.3f));
        canvas.Bevel(16, 6, 23, 5, paint, 0.22f, 0.2f);
        canvas.Rect(16, 6, 23, 1, paint.Lightened(0.4f));
        canvas.Rect(19, 8, 1, 11, paint.Darkened(0.3f));
        canvas.Rect(35, 8, 1, 11, paint.Darkened(0.3f));
        canvas.Rect(21, 11, 3, 1, paint.Lightened(0.45f));
        canvas.Polygon([new Vector2I(39, 9), new Vector2I(37, 2), new Vector2I(40, 2), new Vector2I(46, 9)], glass);
        canvas.Line(36, 1, 39, 8, paint.Darkened(0.2f));
        canvas.Line(40, 1, 46, 8, paint.Darkened(0.2f));
        canvas.Rect(36, 1, 5, 1, paint.Lightened(0.2f));
        canvas.Line(33, 5, 36, 3, iron);
        canvas.Rect(1, 17, 54, 2, paint.Darkened(0.4f));
        canvas.Rect(52, 11, 3, 3, new Color(0.95f, 0.9f, 0.55f));
        canvas.Rect(1, 11, 3, 3, new Color(0.75f, 0.12f, 0.1f));
        if (look.Wear >= 2)
        {
            canvas.Bevel(20, 10, 15, 7, new Color(0.46f, 0.47f, 0.46f), 0.12f, 0.25f);
            canvas.Put(21, 11, iron);
            canvas.Put(33, 15, iron);
            canvas.Line(40, 3, 42, 6, Colors.White);
            canvas.Line(42, 6, 41, 8, Colors.White);
        }

        if (look.Wear >= 1)
        {
            Rust(canvas, [(3, 15), (18, 16), (37, 15), (50, 16)]);
            canvas.Line(23, 14, 29, 13, paint.Lightened(0.55f));
        }

        foreach (int x in new[] { 5, 40 })
        {
            canvas.Ellipse(x, 14, 11, 10, tire);
            canvas.Ellipse(x + 4, 18, 3, 3, hub);
        }

        if (upgraded)
        {
            canvas.Rect(2, 13, 52, 1, new Color(0.9f, 0.88f, 0.8f));
        }

        // The load keeps clear of the driver, from column 20 to 36, and of the spare can at columns 5 to 11.
        if (look.Load >= 1)
        {
            canvas.Bevel(44, 6, 9, 4, new Color(0.34f, 0.4f, 0.28f), 0.2f, 0.3f);
            canvas.Rect(46, 6, 1, 4, new Color(0.15f, 0.12f, 0.08f));
            canvas.Rect(50, 6, 1, 4, new Color(0.15f, 0.12f, 0.08f));
        }

        if (look.Load >= 2)
        {
            Crate(canvas, 12, 4);
        }

        if (look.Load >= 3)
        {
            canvas.Ellipse(23, 11, 9, 9, tire);
            canvas.Ellipse(26, 14, 3, 3, hub.Darkened(0.25f));
        }

        if (look.Mud == 2)
        {
            Snow(canvas, [(2, 8, 4), (43, 8, 11), (17, 5, 6)]);
        }
        else if (look.Mud == 1)
        {
            Mud(canvas, [(3, 16), (16, 17), (18, 14), (38, 17), (51, 15), (53, 17), (24, 18), (31, 18)]);
        }

        canvas.Outline(new Color(0.04f, 0.04f, 0.05f));
        return canvas;
    }

    private static PixelCanvas Boat(RideLook look)
    {
        PixelCanvas canvas = new(58, 17);
        Color hull = look.Paint switch { 1 => new Color(0.24f, 0.34f, 0.46f), 2 => new Color(0.46f, 0.24f, 0.18f), _ => new Color(0.28f, 0.34f, 0.3f) };
        Color wood = new(0.45f, 0.33f, 0.2f);
        Color water = new(0.1f, 0.22f, 0.2f);
        canvas.Polygon([new Vector2I(1, 6), new Vector2I(56, 6), new Vector2I(51, 13), new Vector2I(7, 13)], hull);
        canvas.Rect(1, 6, 55, 1, hull.Lightened(0.28f));
        canvas.Rect(6, 7, 46, 1, hull.Lightened(0.1f));
        canvas.Rect(7, 12, 44, 1, hull.Darkened(0.35f));
        canvas.Rect(9, 7, 40, 2, wood);
        for (int x = 13; x < 48; x += 11)
        {
            canvas.Rect(x, 6, 2, 3, wood.Darkened(0.3f));
        }

        canvas.Line(4, 4, 1, 12, wood.Lightened(0.1f));
        canvas.Line(52, 3, 56, 11, wood.Lightened(0.1f));
        Lantern(canvas, 53, 1, 6);
        if (look.Wear >= 1)
        {
            Rust(canvas, [(12, 9), (27, 11), (46, 10)]);
        }

        if (look.Wear >= 2)
        {
            canvas.Rect(33, 8, 8, 4, wood.Darkened(0.15f));
            canvas.Put(34, 9, new Color(0.7f, 0.7f, 0.72f));
            canvas.Put(39, 10, new Color(0.7f, 0.7f, 0.72f));
        }

        if (look.Load >= 1)
        {
            Sack(canvas, 8, 2);
        }

        if (look.Load >= 2)
        {
            Crate(canvas, 42, 1);
        }

        if (look.Load >= 3)
        {
            Jerry(canvas, 15, 0);
        }

        if (look.Mud == 2)
        {
            Snow(canvas, [(2, 5, 6), (21, 5, 3), (48, 5, 5)]);
        }
        else if (look.Mud == 1)
        {
            Mud(canvas, [(9, 11), (22, 10), (44, 11), (50, 9)]);
        }

        canvas.Rect(0, 14, 58, 1, water);
        for (int x = 2; x < 56; x += 7)
        {
            canvas.Rect(x, 15, 4, 1, water.Lightened(0.35f));
        }

        canvas.Outline(new Color(0.03f, 0.05f, 0.05f));
        return canvas;
    }

    private static void Lantern(PixelCanvas canvas, int x, int top, int foot)
    {
        canvas.Rect(x, top + 3, 1, foot - top - 2, new Color(0.2f, 0.21f, 0.24f));
        canvas.Rect(x - 1, top, 3, 1, new Color(0.2f, 0.21f, 0.24f));
        canvas.Rect(x - 1, top + 1, 3, 2, new Color(0.98f, 0.86f, 0.46f));
    }

    private static void Sack(PixelCanvas canvas, int x, int y)
    {
        Color cloth = new(0.62f, 0.52f, 0.34f);
        canvas.Ellipse(x, y, 7, 5, cloth);
        canvas.Rect(x + 2, y - 1, 3, 2, cloth.Darkened(0.2f));
        canvas.Rect(x + 1, y + 1, 3, 1, cloth.Lightened(0.2f));
    }

    private static void Crate(PixelCanvas canvas, int x, int y)
    {
        Color wood = new(0.6f, 0.44f, 0.24f);
        canvas.Bevel(x, y, 7, 5, wood, 0.2f, 0.35f);
        canvas.Line(x + 1, y + 1, x + 5, y + 3, wood.Darkened(0.35f));
    }

    private static void Jerry(PixelCanvas canvas, int x, int y)
    {
        Color tin = new(0.28f, 0.4f, 0.26f);
        canvas.Bevel(x, y + 1, 4, 6, tin, 0.25f, 0.3f);
        canvas.Rect(x + 1, y, 2, 1, tin.Darkened(0.3f));
    }

    private static void Rust(PixelCanvas canvas, (int X, int Y)[] spots)
    {
        Color rust = new(0.45f, 0.22f, 0.08f);
        foreach ((int x, int y) in spots)
        {
            canvas.Rect(x, y, 2, 1, rust);
            canvas.Put(x + 1, y + 1, rust.Darkened(0.25f));
        }
    }

    private static void Mud(PixelCanvas canvas, (int X, int Y)[] spots)
    {
        Color mud = new(0.38f, 0.29f, 0.17f);
        foreach ((int x, int y) in spots)
        {
            canvas.Rect(x, y, 2, 1, mud);
            canvas.Put(x + 2, y + 1, mud.Darkened(0.2f));
            canvas.Put(x - 1, y + 1, mud);
        }
    }

    private static void Snow(PixelCanvas canvas, (int X, int Y, int Width)[] caps)
    {
        Color snow = new(0.92f, 0.95f, 1f);
        foreach ((int x, int y, int width) in caps)
        {
            canvas.Rect(x, y, width, 1, snow);
            canvas.Rect(x + 1, y + 1, width - 2, 1, snow.Darkened(0.12f));
        }
    }
}
