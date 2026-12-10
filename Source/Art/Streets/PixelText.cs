namespace Markwardt.ZombieSurvival;

/// <summary>Draws text with the 3x5 pixel font of the signs onto a prop canvas: billboards, lemonade stands, gates and neon signs.</summary>
internal static class PixelText
{
    [ThreadStatic]
    private static int drawn;

    /// <summary>Gets how many texts this thread has drawn so far, so a painter can be checked for lettering: a prop that draws text must never be mirrored.</summary>
    public static int Drawn => drawn;

    [ThreadStatic]
    private static int spilled;

    /// <summary>Gets how many of the texts this thread drew ran off their canvas and were cut, so a painter can be checked for it.</summary>
    public static int Spilled => spilled;

    /// <summary>Returns the width of a text in pixels.</summary>
    public static int Measure(string text, int scale = 1)
        => PixelFont.Measure(text, scale);

    /// <summary>Draws a text with its top left corner at a point and returns the width drawn.</summary>
    public static int Draw(PixelCanvas canvas, string text, int x, int y, Color color, int scale = 1)
    {
        drawn++;
        if (x < 0 || y < 0 || x + Measure(text, scale) > canvas.Width || y + (PixelFont.Height * scale) > canvas.Height)
        {
            spilled++;
        }

        int cursor = x;
        foreach (char c in text)
        {
            string[]? rows = PixelFont.Rows(c);
            int width = PixelFont.GlyphWidth(c);
            if (rows != null)
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        if (rows[row][col] == '#')
                        {
                            canvas.Rect(cursor + (col * scale), y + (row * scale), scale, scale, color);
                        }
                    }
                }
            }

            cursor += (width + 1) * scale;
        }

        return cursor - x - scale;
    }

    /// <summary>Draws a text centred on an x with its top at a y.</summary>
    public static void DrawCentered(PixelCanvas canvas, string text, int centerX, int y, Color color, int scale = 1)
        => Draw(canvas, text, centerX - (Measure(text, scale) / 2), y, color, scale);
}
