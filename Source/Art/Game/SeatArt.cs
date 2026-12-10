namespace Markwardt.ZombieSurvival;

/// <summary>The seat a player pulls up to a fire.</summary>
public static class SeatArt
{
    private static Texture2D? log;

    /// <summary>The height of the log in pixels, so it stands on the ground under the sitter.</summary>
    public static readonly int LogHeight = 9;

    /// <summary>Returns the picture of the log.</summary>
    public static Texture2D Log()
        => log ??= ImageTexture.CreateFromImage(Paint().Image);

    /// <summary>Paints a short sawn log lying on its side.</summary>
    public static PixelCanvas Paint()
    {
        PixelCanvas c = new(18, LogHeight);
        c.Rect(1, 1, 16, 7, new Color(0.38f, 0.25f, 0.15f));
        c.Rect(1, 1, 16, 2, new Color(0.52f, 0.36f, 0.22f));
        c.Rect(5, 4, 6, 1, new Color(0.26f, 0.17f, 0.1f));
        c.Rect(1, 2, 4, 5, new Color(0.74f, 0.57f, 0.36f));
        c.Rect(2, 3, 2, 3, new Color(0.56f, 0.4f, 0.24f));
        c.Outline(new Color(0.08f, 0.06f, 0.05f, 0.9f));
        return c;
    }
}
