namespace Markwardt.ZombieSurvival;

/// <summary>Where and how large the menu frame is drawn: the interface scale applied about the top left of a frame that shrinks to match, so the drawn menu always fits the screen.</summary>
public readonly record struct MenuFit(Vector2 Size, float Scale, Vector2 Position)
{
    /// <summary>Gets whether the logical width is small enough that tabs drop their labels and pages stack their columns.</summary>
    public bool Compact => MenuLayout.IsCompact(Size.X);

    /// <summary>Gets whether the logical height is small enough that the header drops its place line and the footer hint goes, so the page keeps room.</summary>
    public bool Short => MenuLayout.IsShort(Size.Y);
}

/// <summary>Pure sizing rules of the menu.</summary>
public static class MenuLayout
{
    /// <summary>The space left free around the drawn menu.</summary>
    public static readonly Vector2 Margin = new(8f, 6f);

    /// <summary>The logical width below which the menu uses its compact layout.</summary>
    public static readonly float CompactWidth = 540f;

    /// <summary>The logical height below which the menu uses its short layout.</summary>
    public static readonly float ShortHeight = 290f;

    /// <summary>The space the frame and the page border take on each side.</summary>
    public static readonly float Inset = 16f;

    /// <summary>Returns the frame for a screen and an interface scale: the logical size to lay out, the scale to draw it at and where its top left goes.</summary>
    public static MenuFit Fit(Vector2 screen, float factor)
    {
        float scale = Math.Max(0.5f, factor);
        Vector2 size = Vector2.Zero.Max((screen - (Margin * 2f)) / scale).Floor();
        Vector2 position = ((screen - (size * scale)) / 2f).Floor();
        return new MenuFit(size, scale, position);
    }

    /// <summary>Returns whether a logical width uses the compact layout.</summary>
    public static bool IsCompact(float width)
        => width < CompactWidth;

    /// <summary>Returns whether a logical height uses the short layout.</summary>
    public static bool IsShort(float height)
        => height < ShortHeight;

    /// <summary>Returns the width a page has for its content, given the frame width.</summary>
    public static float PageWidth(float frameWidth)
        => Math.Max(160f, frameWidth - (Inset * 2f) - 8f);
}

/// <summary>The width the page being built has, so shared builders can shrink their fixed widths to fit the small interface scales.</summary>
public static class MenuMetrics
{
    /// <summary>Gets or sets the width a page has for its content while a page is built; zero outside the menu.</summary>
    public static float PageWidth { get; set; }

    /// <summary>Gets or sets whether the page being built uses the compact layout.</summary>
    public static bool Compact { get; set; }

    /// <summary>The width of a scroll bar, which a list inside a scroll area needs on top of its content.</summary>
    public static readonly float ScrollBarWidth = 6f;

    /// <summary>The room left on the right of a page the menu scrolls, so values and buttons do not sit against the scroll bar.</summary>
    public static readonly float PageInset = 8f;

    /// <summary>Returns a wanted width, lowered to the page width inside the menu less the inset and the room of a scroll bar, so a list that fills the page still has its bar on screen and never scrolls sideways.</summary>
    public static float Fit(float wanted)
        => PageWidth > 0f ? Math.Min(wanted, Math.Max(40f, PageWidth - ScrollBarWidth - PageInset)) : wanted;
}
