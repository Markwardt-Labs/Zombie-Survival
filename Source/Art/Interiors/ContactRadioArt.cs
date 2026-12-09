namespace Markwardt.ZombieSurvival;

/// <summary>Paints the contact radio of the base: a field set on a wall shelf with a corded handset.</summary>
public static class ContactRadioArt
{
    private static readonly Color outline = new(0.07f, 0.06f, 0.07f);

    private static readonly Color wood = new(0.5f, 0.35f, 0.21f);

    private static readonly Color body = new(0.3f, 0.36f, 0.27f);

    private static readonly Color black = new(0.14f, 0.14f, 0.16f);

    private static readonly Color steel = new(0.62f, 0.65f, 0.7f);

    /// <summary>Gets where the lamp sits on the radio picture.</summary>
    public static readonly Vector2 LampAt = new(23f, 11f);

    /// <summary>Gets where the dial sits on the radio picture.</summary>
    public static readonly Vector2 DialAt = new(9f, 12f);

    /// <summary>Paints the shelf and set, with the handset hung up, or off the hook with the dial lit.</summary>
    public static PixelCanvas Radio(bool on)
    {
        PixelCanvas c = new(34, 40);
        c.Line(27, 9, 31, 1, steel);
        c.Rect(7, 9, 21, 14, body);
        c.Rect(7, 9, 21, 1, body.Lightened(0.25f));
        c.Rect(9, 12, 9, 6, on ? new Color(1f, 0.82f, 0.4f) : new Color(0.33f, 0.34f, 0.3f));
        c.Line(12, 17, on ? 15 : 10, 13, on ? new Color(0.7f, 0.15f, 0.1f) : black);
        for (int i = 0; i < 3; i++)
        {
            c.Rect(20, 15 + (i * 2), 6, 1, black);
        }

        c.Rect(10, 20, 2, 2, steel);
        c.Rect(15, 20, 2, 2, steel);
        c.Rect(23, 11, 2, 2, new Color(0.2f, 0.28f, 0.2f));
        c.Rect(3, 23, 29, 3, wood);
        c.Rect(3, 23, 29, 1, wood.Lightened(0.2f));
        c.Line(8, 26, 5, 30, wood.Darkened(0.3f));
        c.Line(27, 26, 30, 30, wood.Darkened(0.3f));
        if (on)
        {
            // Off the hook: the cord drops below the shelf to the handset, which hangs from it.
            c.Line(8, 16, 3, 22, black);
            c.Line(3, 22, 6, 28, black);
            c.Line(6, 28, 3, 31, black);
            c.Rect(1, 31, 5, 3, black);
            c.Rect(2, 34, 3, 3, black);
            c.Rect(1, 36, 5, 3, black);
        }
        else
        {
            c.Rect(2, 10, 4, 4, black);
            c.Rect(3, 14, 3, 5, black);
            c.Rect(2, 18, 4, 4, black);
            c.Line(5, 21, 8, 21, black);
        }

        c.Outline(outline);
        return c;
    }

    /// <summary>Paints the lit dial with its needle.</summary>
    public static PixelCanvas Dial()
    {
        PixelCanvas c = new(9, 6);
        c.Rect(0, 0, 9, 6, new Color(1f, 0.82f, 0.4f));
        c.Line(3, 5, 6, 1, new Color(0.7f, 0.15f, 0.1f));
        return c;
    }

    /// <summary>Paints the lit lamp.</summary>
    public static PixelCanvas Lamp()
    {
        PixelCanvas c = new(2, 2);
        c.Rect(0, 0, 2, 2, new Color(0.5f, 1f, 0.55f));
        return c;
    }
}
