namespace Markwardt.ZombieSurvival;

/// <summary>Paints the supply plane and the parachute of a falling crate.</summary>
public static class SignalArt
{
    private static Texture2D? plane;

    private static Texture2D? canopy;

    private static Texture2D? draped;

    /// <summary>Gets the high wing supply plane seen from the side, nose to the right.</summary>
    public static Texture2D Plane => plane ??= PaintPlane().ToTexture();

    /// <summary>Gets the open parachute with its cords running down to a point at the bottom middle.</summary>
    public static Texture2D Canopy => canopy ??= PaintCanopy().ToTexture();

    /// <summary>Gets the parachute lying slack on the ground.</summary>
    public static Texture2D Draped => draped ??= PaintDraped().ToTexture();

    /// <summary>Returns the canvas of the plane.</summary>
    public static PixelCanvas PaintPlane()
    {
        PixelCanvas c = new(76, 26);
        StreetRamp hull = StreetRamp.Hex(0x5f6a52);
        c.Polygon([new(4, 3), new(11, 3), new(20, 13), new(9, 13)], hull.Dark);
        c.Ellipse(8, 10, 64, 11, hull.Mid);
        c.Rect(14, 10, 44, 2, hull.Light);
        c.Rect(16, 19, 44, 1, hull.Deep);
        c.Polygon([new(2, 12), new(18, 12), new(14, 15), new(4, 15)], hull.Deep);
        c.Rect(28, 7, 26, 3, hull.Dark);
        c.Rect(28, 7, 26, 1, hull.Light);
        c.Rect(38, 9, 8, 5, hull.Deep);
        c.Rect(46, 8, 2, 11, new Color(StreetPalette.Hex(0xb8bcc4), 0.55f));
        c.Rect(63, 12, 5, 3, StreetPalette.Hex(0x9fc8e0));
        c.Rect(72, 11, 1, 10, new Color(StreetPalette.Hex(0xd8dce4), 0.6f));
        foreach (int x in new[] { 24, 31, 38 })
        {
            c.Rect(x, 14, 3, 2, StreetPalette.Hex(0x2c3138));
        }

        c.Rect(50, 14, 6, 6, StreetPalette.Hex(0x34382c));
        c.Rect(22, 17, 6, 2, StreetPalette.Hex(0xc9a23a));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    /// <summary>Returns the canvas of the open parachute.</summary>
    public static PixelCanvas PaintCanopy()
    {
        PixelCanvas c = new(46, 42);
        Color red = StreetPalette.Hex(0xd04a30);
        Color white = StreetPalette.Hex(0xece4d0);
        for (int x = 1; x < 45; x++)
        {
            float n = (x - 22.5f) / 22f;
            int top = 1 + (int)(14f * (1f - MathF.Sqrt(Math.Max(0f, 1f - (n * n)))));
            int bottom = 17 + (((x + 3) % 9) is 0 or 1 or 8 ? -2 : 0);
            Color cloth = ((x + 3) / 9) % 2 == 0 ? red : white;
            for (int y = top; y <= bottom; y++)
            {
                c.Set(x, y, y < top + 2 ? cloth.Lightened(0.25f) : y > bottom - 2 ? cloth.Darkened(0.25f) : cloth);
            }
        }

        c.Outline(StreetPalette.OutlineWarm);
        Color cord = new Color(StreetPalette.Hex(0x2c2a30), 0.85f);
        foreach (int x in new[] { 2, 12, 22, 33, 43 })
        {
            c.Line(x, 17, 22 + Math.Sign(x - 22) * 4, 41, cord);
        }

        return c;
    }

    /// <summary>Returns the canvas of the slack parachute.</summary>
    public static PixelCanvas PaintDraped()
    {
        PixelCanvas c = new(40, 12);
        Color red = StreetPalette.Hex(0xb8402c);
        Color white = StreetPalette.Hex(0xd4ccb8);
        c.Ellipse(2, 4, 18, 7, red);
        c.Ellipse(12, 2, 16, 9, white);
        c.Ellipse(23, 5, 15, 6, red);
        c.Line(7, 5, 12, 9, red.Darkened(0.3f));
        c.Line(18, 3, 20, 9, white.Darkened(0.25f));
        c.Line(31, 6, 28, 9, red.Darkened(0.3f));
        c.Rect(1, 10, 38, 1, StreetPalette.Hex(0x6a5a50));
        c.Line(34, 7, 39, 3, StreetPalette.Hex(0x2c2a30));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }
}
