namespace Markwardt.ZombieSurvival;

/// <summary>Paints the pieces of the contract board system.</summary>
public static class ContractArt
{
    /// <summary>Paints a cork notice board in a wooden frame with pinned papers and a few red pins.</summary>
    public static PixelCanvas Board()
    {
        PixelCanvas canvas = new(44, 32);
        Color wood = new(0.4f, 0.27f, 0.16f);
        canvas.Bevel(0, 0, 44, 32, wood);
        canvas.Rect(3, 3, 38, 26, new Color(0.62f, 0.46f, 0.3f));
        canvas.Speckle(3, 3, 38, 26, new Color(0.62f, 0.46f, 0.3f), 11, 0.3f, 0.1f);
        Color paper = new(0.88f, 0.85f, 0.74f);
        (int X, int Y, int W, int H)[] notes = [(5, 5, 11, 9), (19, 4, 9, 12), (31, 6, 8, 8), (6, 17, 9, 9), (18, 20, 12, 7), (33, 17, 7, 10)];
        foreach ((int x, int y, int w, int h) in notes)
        {
            canvas.Rect(x, y, w, h, paper);
            canvas.Rect(x, y, w, 1, paper.Lightened(0.2f));
            for (int line = y + 3; line < y + h - 1; line += 2)
            {
                canvas.Rect(x + 1, line, w - 3, 1, new Color(0.35f, 0.32f, 0.3f, 0.7f));
            }

            canvas.Set(x + (w / 2), y, new Color(0.85f, 0.15f, 0.12f));
        }

        canvas.Rect(2, 30, 40, 2, new Color(0f, 0f, 0f, 0.3f));
        return canvas;
    }

    /// <summary>Paints a small wooden crate with a rope tie and a paper tag, the pay handed over for a finished job; variants change the stencil mark.</summary>
    public static PixelCanvas PayoutCrate(int variant)
    {
        PixelCanvas canvas = new(14, 11);
        Color wood = new(0.55f, 0.4f, 0.24f);
        canvas.Rect(0, 2, 14, 9, wood.Shadowed(0.25f));
        canvas.Rect(1, 3, 12, 7, wood);
        canvas.Rect(1, 3, 12, 1, wood.Lightened(0.25f));
        canvas.Rect(1, 6, 12, 1, wood.Shadowed(0.15f));
        canvas.Rect(0, 2, 14, 1, wood.Lightened(0.1f));
        canvas.Rect(6, 2, 2, 9, new Color(0.72f, 0.62f, 0.42f));
        Color mark = (variant % 3) switch { 0 => new Color(0.72f, 0.2f, 0.16f), 1 => new Color(0.24f, 0.46f, 0.6f), _ => new Color(0.28f, 0.52f, 0.28f) };
        canvas.Rect(2, 7, 3, 2, mark);
        canvas.Rect(9, 7, 3, 2, mark);
        canvas.Rect(10, 0, 3, 3, new Color(0.88f, 0.85f, 0.74f));
        canvas.Set(11, 1, new Color(0.35f, 0.32f, 0.3f));
        canvas.Rect(0, 10, 14, 1, new Color(0f, 0f, 0f, 0.35f));
        return canvas;
    }

    /// <summary>Paints a small survey flag on a stake: a red pennant that marks a spot to visit.</summary>
    public static PixelCanvas SurveyFlag()
    {
        PixelCanvas canvas = new(14, 34);
        canvas.Rect(2, 4, 2, 30, new Color(0.45f, 0.3f, 0.18f));
        canvas.Polygon([new Vector2I(4, 4), new Vector2I(13, 8), new Vector2I(4, 13)], new Color(0.85f, 0.2f, 0.15f));
        canvas.Line(4, 4, 13, 8, new Color(1f, 0.5f, 0.4f));
        canvas.Rect(0, 33, 8, 1, new Color(0f, 0f, 0f, 0.3f));
        return canvas;
    }
}
