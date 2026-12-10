namespace Markwardt.ZombieSurvival;

/// <summary>Paints the flat sprites of the rail handcar and sewer boat a figure stands on and of the open car a figure sits in.</summary>
public static class TransportArt
{
    /// <summary>How many pixels a figure is lifted to stand on the deck.</summary>
    public static readonly float Lift = 4f;

    /// <summary>How many pixels a driver is let down into a car, so the legs are behind its body.</summary>
    public static readonly float Seat = 1f;

    private static readonly Dictionary<RideKind, ImageTexture> textures = [];

    /// <summary>Returns the sprite of a ride, painted the first time.</summary>
    public static ImageTexture Of(RideKind ride)
    {
        if (!textures.TryGetValue(ride, out ImageTexture? texture))
        {
            texture = Paint(ride).ToTexture();
            textures[ride] = texture;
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
    public static PixelCanvas Paint(RideKind ride)
        => ride switch { RideKind.Boat => Boat(), RideKind.Car => Car(false), RideKind.UpgradedCar => Car(true), _ => Handcar() };

    private static PixelCanvas Handcar()
    {
        PixelCanvas canvas = new(52, 16);
        Color rail = new(0.32f, 0.33f, 0.36f);
        Color deck = new(0.46f, 0.36f, 0.22f);
        Color iron = new(0.2f, 0.21f, 0.24f);
        Color rust = new(0.6f, 0.3f, 0.14f);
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
        canvas.Outline(new Color(0.04f, 0.04f, 0.05f));
        return canvas;
    }

    // An open car whose sides reach the waist of a seated driver, so the head and chest show above the door line and nothing shows under the body.
    private static PixelCanvas Car(bool upgraded)
    {
        PixelCanvas canvas = new(56, 24);
        Color paint = upgraded ? new Color(0.72f, 0.18f, 0.14f) : new Color(0.3f, 0.42f, 0.5f);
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
        foreach (int x in new[] { 5, 40 })
        {
            canvas.Ellipse(x, 14, 11, 10, tire);
            canvas.Ellipse(x + 4, 18, 3, 3, hub);
        }

        if (upgraded)
        {
            canvas.Rect(2, 13, 52, 1, new Color(0.9f, 0.88f, 0.8f));
        }

        canvas.Outline(new Color(0.04f, 0.04f, 0.05f));
        return canvas;
    }

    private static PixelCanvas Boat()
    {
        PixelCanvas canvas = new(58, 17);
        Color hull = new(0.28f, 0.34f, 0.3f);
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
        canvas.Rect(0, 14, 58, 1, water);
        for (int x = 2; x < 56; x += 7)
        {
            canvas.Rect(x, 15, 4, 1, water.Lightened(0.35f));
        }

        canvas.Outline(new Color(0.03f, 0.05f, 0.05f));
        return canvas;
    }
}
