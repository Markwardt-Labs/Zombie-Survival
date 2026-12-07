namespace Markwardt.ZombieSurvival;

/// <summary>Which slices of a long street are built around the player: everything near the screen and a stretch ahead of it on both sides.</summary>
public static class StreetChunking
{
    /// <summary>The width of one chunk in pixels.</summary>
    public static readonly int Size = 512;

    /// <summary>How far past the screen edge on each side chunks are loaded, so scenery is ready before it scrolls into view.</summary>
    public static readonly float Ahead = 900f;

    /// <summary>The half width of the screen.</summary>
    public static readonly float ScreenHalf = 320f;

    /// <summary>Returns how many chunks a street of a width has.</summary>
    public static int Count(float width)
        => Math.Max(1, (int)MathF.Ceiling(width / Size));

    /// <summary>Returns the chunk an x belongs to.</summary>
    public static int IndexOf(float x, float width)
        => Math.Clamp((int)MathF.Floor(x / Size), 0, Count(width) - 1);

    /// <summary>Returns the x range a chunk covers.</summary>
    public static (float Start, float End) Span(int index, float width)
        => (index * (float)Size, Math.Min(width, (index + 1f) * Size));

    /// <summary>Returns the first and last chunk to have loaded for a player at x.</summary>
    public static (int First, int Last) Wanted(float x, float width)
        => (IndexOf(x - ScreenHalf - Ahead, width), IndexOf(x + ScreenHalf + Ahead, width));

    /// <summary>Returns the first and last chunk to keep once loaded: one more each side than wanted, so walking back and forth at a border does not rebuild anything.</summary>
    public static (int First, int Last) Kept(float x, float width)
    {
        (int first, int last) = Wanted(x, width);
        return (Math.Max(0, first - 1), Math.Min(Count(width) - 1, last + 1));
    }
}
