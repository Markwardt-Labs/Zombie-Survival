namespace Markwardt.ZombieSurvival;

/// <summary>The pure placement of the action marker: above its target, not over the head of the one reading it and never outside the visible part of the zone.</summary>
public static class ActionMarkerLayout
{
    /// <summary>The empty space between the top of the target and the bottom of the marker.</summary>
    public static readonly float Gap = 6f;

    /// <summary>The space kept free at the edges of the view.</summary>
    public static readonly float Margin = 6f;

    /// <summary>Returns the multiplier that undoes the ambient tint of the scene for words and chips drawn in the world (the marker, speech bubbles, name plates), so they stay as bright as the interface even in an unlit room.</summary>
    public static Color Counter(Color ambient)
        => new(Undo(ambient.R), Undo(ambient.G), Undo(ambient.B));

    private static float Undo(float channel)
        => 1f / Math.Clamp(channel, 0.02f, 1f);

    /// <summary>The space kept free at the top of the view for the toolbar.</summary>
    public static readonly float TopMargin = 30f;

    /// <summary>The space around the chips inside the backing plate.</summary>
    public static readonly int Pad = 2;

    /// <summary>The space between two chips.</summary>
    public static readonly int ChipGap = 3;

    /// <summary>The space between an icon and its keycap.</summary>
    public static readonly int KeyGap = 1;

    /// <summary>Gets the height of the backing plate: the icon with its padding.</summary>
    public static int PlateHeight => ActionIconArt.Size + (2 * Pad);

    /// <summary>Returns the width of one chip: its icon and, when it has one, its keycap.</summary>
    public static int ChipWidth(int keycapWidth)
        => ActionIconArt.Size + (keycapWidth > 0 ? KeyGap + keycapWidth : 0);

    /// <summary>Returns the width of the backing plate that holds chips of the given widths side by side.</summary>
    public static int PlateWidth(IReadOnlyList<int> chipWidths)
        => chipWidths.Sum() + (Math.Max(0, chipWidths.Count - 1) * ChipGap) + (2 * Pad);

    /// <summary>How tall a standing person is drawn, from the soles to the top of the head.</summary>
    public static readonly float FigureHeight = 44f;

    /// <summary>The empty space between the marker and the head of a figure it was lifted off.</summary>
    public static readonly float FigureGap = 2f;

    /// <summary>Returns the bottom middle of a marker of a given size: over the target, lifted over a figure it would cover (the player standing north of a door in the near wall), moved inside the view rectangle when it would stick out. A marker larger than the view is centred on it.</summary>
    public static Vector2 Place(ActionAnchor anchor, Vector2 size, Rect2 view, Rect2? figure = null)
    {
        Vector2 wanted = new(anchor.Foot.X, anchor.Foot.Y - anchor.Height - Gap);
        float minX = view.Position.X + Margin + (size.X / 2f);
        float maxX = view.End.X - Margin - (size.X / 2f);
        float minY = view.Position.Y + TopMargin + size.Y;
        float maxY = view.End.Y - Margin;
        float x = minX > maxX ? view.GetCenter().X : Math.Clamp(wanted.X, minX, maxX);
        float y = minY > maxY ? view.GetCenter().Y : Math.Clamp(wanted.Y, minY, maxY);
        if (figure is { } body && minY <= maxY && body.Intersects(new Rect2(x - (size.X / 2f), y - size.Y, size)))
        {
            y = Math.Clamp(body.Position.Y - FigureGap, minY, maxY);
        }

        return new Vector2(x, y);
    }

    /// <summary>Returns the visible rectangle of a camera in world coordinates.</summary>
    public static Rect2 ViewOf(Vector2 center, Vector2 viewportSize, Vector2 zoom)
    {
        Vector2 size = new(viewportSize.X / Math.Max(0.01f, zoom.X), viewportSize.Y / Math.Max(0.01f, zoom.Y));
        return new Rect2(center - (size / 2f), size);
    }

    /// <summary>Returns the opacity of the marker after it has been shown for a time: it fades in over <see cref="FadeSeconds"/>.</summary>
    public static float Opacity(float shownSeconds)
        => Math.Clamp(shownSeconds / FadeSeconds, 0f, 1f);

    /// <summary>The seconds the marker takes to fade in when it appears or moves to another target.</summary>
    public static readonly float FadeSeconds = 0.12f;

    /// <summary>Returns the vertical offset of the slow bob, whole pixels: zero for most of the cycle and one pixel up for the rest.</summary>
    public static float Bob(float seconds)
        => MathF.Sin(seconds * 2.4f) > 0.3f ? -1f : 0f;
}
