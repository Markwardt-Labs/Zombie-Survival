namespace Markwardt.ZombieSurvival;

/// <summary>Paints the small key shaped caps of the action marker with the key name in the 3 by 5 pixel font.</summary>
public static class KeycapArt
{
    /// <summary>The height of every cap in pixels.</summary>
    public static readonly int Height = 9;

    private static readonly int MaxLetters = 5;

    private static readonly Dictionary<string, string> shortNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Escape"] = "ESC",
        ["Backspace"] = "BKSP",
        ["Delete"] = "DEL",
        ["Insert"] = "INS",
        ["PageUp"] = "PGUP",
        ["PageDown"] = "PGDN",
        ["Control"] = "CTRL",
        ["Ctrl"] = "CTRL",
    };

    /// <summary>Returns the text printed on the cap for a key name: upper case, and at most five letters.</summary>
    public static string TextOf(string label)
    {
        string text = shortNames.TryGetValue(label, out string? shortName) ? shortName : label;
        text = text.ToUpperInvariant();
        return text.Length > MaxLetters ? text[..MaxLetters] : text.Length == 0 ? "-" : text;
    }

    /// <summary>Returns the width of the cap for a key name: 9 pixels for a single letter, wider for names such as Space or Shift.</summary>
    public static int Width(string label)
        => Math.Max(9, PixelFont.Measure(TextOf(label)) + 6);

    /// <summary>Paints the cap of a key name.</summary>
    public static PixelCanvas Paint(string label)
    {
        string text = TextOf(label);
        int width = Width(label);
        PixelCanvas canvas = new(width, Height);
        Color border = StreetPalette.Outline;
        Color face = StreetPalette.Hex(0xe8e0cc);
        Color light = StreetPalette.Hex(0xfaf6ea);
        Color shade = StreetPalette.Hex(0xa09680);
        Color ink = StreetPalette.Hex(0x2a2230);
        canvas.Rect(0, 0, width, Height, border);
        canvas.Rect(1, 1, width - 2, Height - 2, face);
        canvas.Rect(1, 1, width - 2, 1, light);
        canvas.Rect(1, Height - 2, width - 2, 1, shade);
        foreach (int corner in new[] { 0, width - 1 })
        {
            canvas.Put(corner, 0, new Color(0, 0, 0, 0));
            canvas.Put(corner, Height - 1, new Color(0, 0, 0, 0));
        }

        int cursor = (width - PixelFont.Measure(text)) / 2;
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
                            canvas.Put(cursor + column, 2 + row, ink);
                        }
                    }
                }
            }

            cursor += PixelFont.GlyphWidth(letter) + 1;
        }

        return canvas;
    }
}
