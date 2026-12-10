namespace Markwardt.ZombieSurvival;

/// <summary>Where a panel sits in the interface and how large it is drawn.</summary>
/// <param name="Position">The top left corner in interface units.</param>
/// <param name="Size">The size of the frame before scaling.</param>
/// <param name="Scale">The scale the frame is drawn at, one unless the interface is too small even for the least size.</param>
public readonly record struct PanelFit(Vector2 Position, Vector2 Size, float Scale)
{
    /// <summary>Gets the area the frame covers once scaled.</summary>
    public Rect2 Area => new(Position, Size * Scale);
}

/// <summary>Pure sizing rules of the shop, craft and services panels.</summary>
public static class NpcPanelLayout
{
    /// <summary>The room left empty at every edge of the interface.</summary>
    public static readonly float Margin = 6f;

    /// <summary>The least scale a panel is drawn at when the interface is too small for its least size.</summary>
    public static readonly float LeastScale = 0.6f;

    /// <summary>The least inner width at which the shop shows the bag beside the goods instead of under a tab.</summary>
    public static readonly float ColumnsFrom = 430f;

    /// <summary>The width of the portrait of the speaker.</summary>
    public static readonly float PortraitWidth = 52f;

    /// <summary>Returns the frame of a panel: as large as <paramref name="wanted"/> where the interface has room, otherwise the interface less the margins, centred. When even <paramref name="least"/> does not fit, the frame is scaled down (never below <see cref="LeastScale"/>) and made as large as the room allows at that scale.</summary>
    public static PanelFit Fit(Vector2 screen, Vector2 wanted, Vector2 least)
    {
        Vector2 room = new(Math.Max(1f, screen.X - (Margin * 2f)), Math.Max(1f, screen.Y - (Margin * 2f)));
        float scale = Math.Clamp(Math.Min(1f, Math.Min(room.X / Math.Max(1f, least.X), room.Y / Math.Max(1f, least.Y))), LeastScale, 1f);
        Vector2 size = new(MathF.Floor(Math.Min(wanted.X, room.X / scale)), MathF.Floor(Math.Min(wanted.Y, room.Y / scale)));
        Vector2 position = new(MathF.Round((screen.X - (size.X * scale)) / 2f), MathF.Round((screen.Y - (size.Y * scale)) / 2f));
        return new PanelFit(position, size, scale);
    }

    /// <summary>Returns the font size and the most lines of what the speaker says. A line that does not fit three lines at the usual size is set smaller on four, so a small interface does not cut it off.</summary>
    public static (int Size, int Lines) QuoteStyle(int linesAtUsualSize)
        => linesAtUsualSize <= 3 ? (11, 3) : (9, 4);

    /// <summary>Returns whether the goods and the bag fit side by side in a width.</summary>
    public static bool Columns(float innerWidth)
        => innerWidth >= ColumnsFrom;

    /// <summary>Returns the widths of the goods and the bag side by side: the bag takes a third, never under 140 or over 190.</summary>
    public static (float Goods, float Bag) Split(float innerWidth, float gap)
    {
        float bag = Math.Clamp(MathF.Floor((innerWidth - gap) / 3f), 140f, 190f);
        return (innerWidth - gap - bag, bag);
    }
}
