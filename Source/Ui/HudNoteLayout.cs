namespace Markwardt.ZombieSurvival;

/// <summary>Pure placement of the small HUD note (a newly learned location, a change in how loud the dead are, a horde): top left, under the toolbar and clear of the right column with the compass, or bottom left while a large panel covers the top.</summary>
public static class HudNoteLayout
{
    /// <summary>The left edge of the note.</summary>
    public static readonly float Left = 8f;

    /// <summary>The top of the note, which is under the toolbar and its row.</summary>
    public static readonly float Top = 30f;

    /// <summary>The space under the note when it sits at the bottom.</summary>
    public static readonly float BottomGap = 2f;

    /// <summary>The space between a panel's edge and a note placed inside its frame.</summary>
    public static readonly float FrameInset = 8f;

    /// <summary>The widest the note gets.</summary>
    public static readonly float MaxWidth = 170f;

    /// <summary>The narrowest the note gets, below which names clip.</summary>
    public static readonly float MinWidth = 110f;

    /// <summary>The width at the right edge of the interface that the other players, the party and the compass use.</summary>
    public static readonly float RightColumn = 160f;

    /// <summary>The space inside the frame on each side.</summary>
    public static readonly float Margin = 5f;

    /// <summary>The width of the kind icon.</summary>
    public static readonly float IconWidth = 16f;

    /// <summary>The space between the icon and the text.</summary>
    public static readonly float Gap = 5f;

    /// <summary>Returns the width of the note for an interface of a given width in its own units, so it never reaches the right column.</summary>
    public static float Width(float interfaceWidth)
        => Math.Clamp(interfaceWidth - Left - RightColumn, MinWidth, MaxWidth);

    /// <summary>Returns the top of the note: under the toolbar, or at the bottom edge of the interface when a large panel is open, whose title and tabs are at the top.</summary>
    public static float Y(bool covered, float interfaceHeight, float noteHeight)
        => covered ? Math.Max(Top, MathF.Floor(interfaceHeight - noteHeight - BottomGap)) : Top;

    /// <summary>Returns the top left of the note. With a panel open it goes to the bottom left corner; a panel that reaches into that corner gets it wholly inside its frame instead, so the note never lies across an edge.</summary>
    /// <param name="panel">Where the open panel is drawn, in interface units, or an empty rectangle.</param>
    /// <param name="covered">Whether a large panel is open.</param>
    /// <param name="interfaceHeight">The height of the interface.</param>
    /// <param name="note">The size of the note.</param>
    public static Vector2 Place(Rect2 panel, bool covered, float interfaceHeight, Vector2 note)
    {
        Vector2 corner = new(Left, Y(covered, interfaceHeight, note.Y));
        if (!covered || !panel.HasArea() || !panel.Intersects(new Rect2(corner, note)) || panel.Encloses(new Rect2(corner, note)))
        {
            return corner;
        }

        return new Vector2(MathF.Ceiling(panel.Position.X + FrameInset), MathF.Floor(panel.End.Y - note.Y - FrameInset));
    }

    /// <summary>Returns the width the text has: what is left of the note after the frame, the icon and the gap. Longer names clip and longer plain lines wrap.</summary>
    public static float NameWidth(float width)
        => width - (2f * Margin) - IconWidth - Gap;
}
