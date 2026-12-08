namespace Markwardt.ZombieSurvival;

/// <summary>Paints the small plate that floats over another player in co-op: their name in the 3 by 5 pixel font on a dark plate with an accent stripe, so two players of a similar look are told apart. The accent comes from the name, so every peer sees the same colour.</summary>
public static class NameTagArt
{
    /// <summary>The height of every plate in pixels.</summary>
    public static readonly int Height = 9;

    /// <summary>The most letters a plate shows.</summary>
    public static readonly int MaxLetters = 10;

    private static readonly Color[] accents =
    [
        new(0.36f, 0.78f, 0.95f), new(0.95f, 0.62f, 0.2f), new(0.5f, 0.88f, 0.4f), new(0.95f, 0.4f, 0.62f), new(0.82f, 0.7f, 0.98f), new(0.98f, 0.9f, 0.4f),
    ];

    /// <summary>Returns the text printed on the plate: upper case, letters the font has, at most <see cref="MaxLetters"/>, and a dash for a nameless player.</summary>
    public static string TextOf(string name)
    {
        string text = new([.. name.Trim().ToUpperInvariant().Where(c => PixelFont.Rows(c) != null).Take(MaxLetters)]);
        return text.Length == 0 ? "-" : text;
    }

    /// <summary>Returns the accent colour of a name, the same on every machine.</summary>
    public static Color AccentOf(string name)
    {
        int hash = 17;
        foreach (char c in name)
        {
            hash = unchecked((hash * 31) + c);
        }

        return accents[(hash & int.MaxValue) % accents.Length];
    }

    /// <summary>Returns the width of the plate of a name.</summary>
    public static int Width(string name)
        => PixelFont.Measure(TextOf(name)) + 6;

    /// <summary>Paints the plate of a name.</summary>
    public static PixelCanvas Paint(string name)
    {
        string text = TextOf(name);
        int width = Width(name);
        PixelCanvas canvas = new(width, Height);
        Color plate = new(0.07f, 0.06f, 0.1f, 0.88f);
        Color ink = new(0.96f, 0.93f, 0.84f);
        canvas.Rect(0, 0, width, Height, plate);
        canvas.Rect(0, Height - 2, width, 2, AccentOf(name));
        foreach (int corner in new[] { 0, width - 1 })
        {
            canvas.Put(corner, 0, new Color(0, 0, 0, 0));
        }

        int cursor = 3;
        foreach (char letter in text)
        {
            string[]? rows = PixelFont.Rows(letter);
            if (rows != null)
            {
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int column = 0; column < rows[row].Length; column++)
                    {
                        if (rows[row][column] == '#')
                        {
                            canvas.Put(cursor + column, 1 + row, ink);
                        }
                    }
                }
            }

            cursor += PixelFont.GlyphWidth(letter) + 1;
        }

        return canvas;
    }
}
