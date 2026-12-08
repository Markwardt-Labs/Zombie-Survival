namespace Markwardt.ZombieSurvival;

/// <summary>A tiny 3x5 pixel font for painted signs: letters, digits, apostrophe, period, ampersand and dash.</summary>
internal static class PixelFont
{
    private static readonly Dictionary<char, string[]> glyphs = Build();

    public static int Height => 5;

    public static int Measure(string text, int scale = 1)
    {
        int width = 0;
        foreach (char c in text)
        {
            width += (GlyphWidth(c) + 1) * scale;
        }

        return Math.Max(0, width - scale);
    }

    /// <summary>Returns the rows of a glyph, each a string of # and . characters, or null when the font has none.</summary>
    public static string[]? Rows(char c)
        => glyphs.GetValueOrDefault(char.ToUpperInvariant(c));

    public static int GlyphWidth(char c)
        => glyphs.TryGetValue(char.ToUpperInvariant(c), out string[]? rows) ? rows[0].Length : 3;

    /// <summary>Draws text with its top left corner at the given point; returns the width drawn.</summary>
    public static int Draw(FacadeCanvas canvas, string text, int x, int y, Color color, int scale = 1, Func<int, bool>? skip = null)
    {
        int cursor = x;
        int index = 0;
        foreach (char c in text)
        {
            char upper = char.ToUpperInvariant(c);
            int width = GlyphWidth(upper);
            if (glyphs.TryGetValue(upper, out string[]? rows) && skip?.Invoke(index) != true)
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
            index++;
        }

        return cursor - x - scale;
    }

    /// <summary>Draws text in a bright color with a soft colored halo, like a neon tube.</summary>
    public static void DrawNeon(FacadeCanvas canvas, string text, int x, int y, Color color, int scale = 1)
    {
        Color halo = color.WithAlpha(scale > 1 ? 0.12f : 0.18f);
        int reach = scale > 1 ? 1 : 2;
        for (int dy = -reach; dy <= reach; dy++)
        {
            for (int dx = -reach; dx <= reach; dx++)
            {
                if ((dx != 0 || dy != 0) && Math.Abs(dx) + Math.Abs(dy) <= reach + 1)
                {
                    Draw(canvas, text, x + dx, y + dy, halo, scale);
                }
            }
        }

        Draw(canvas, text, x, y, scale > 1 ? color : color.Lightened(0.25f), scale);
    }

    /// <summary>Draws text stacked top to bottom, one letter per row.</summary>
    public static void DrawVertical(FacadeCanvas canvas, string text, int x, int y, Color color)
    {
        int cursor = y;
        foreach (char c in text)
        {
            if (c != ' ')
            {
                Draw(canvas, c.ToString(), x, cursor, color);
            }

            cursor += 7;
        }
    }

    /// <summary>Draws text centered in a box, choosing double size if it fits, else wrapping to two lines.</summary>
    public static void DrawFit(FacadeCanvas canvas, string text, int x, int y, int width, int height, Color color, int maxScale = 2, Func<int, bool>? skip = null)
    {
        for (int scale = maxScale; scale >= 1; scale--)
        {
            int textWidth = Measure(text, scale);
            int textHeight = Height * scale;
            if (textWidth <= width && textHeight <= height)
            {
                Draw(canvas, text, x + ((width - textWidth) / 2), y + ((height - textHeight) / 2), color, scale, skip);
                return;
            }
        }

        int split = text.LastIndexOf(' ', Math.Min(text.Length - 1, (text.Length / 2) + 3));
        if (split <= 0)
        {
            split = text.IndexOf(' ');
        }

        if (split <= 0)
        {
            int textWidth = Measure(text);
            Draw(canvas, text, x + ((width - textWidth) / 2), y + ((height - Height) / 2), color, 1, skip);
            return;
        }

        string first = text[..split];
        string second = text[(split + 1)..];
        int gap = Math.Max(1, (height - (2 * Height)) / 3);
        int top = y + ((height - (2 * Height) - gap) / 2);
        Draw(canvas, first, x + ((width - Measure(first)) / 2), top, color, 1, skip);
        Draw(canvas, second, x + ((width - Measure(second)) / 2), top + Height + gap, color, 1, null);
    }

    private static Dictionary<char, string[]> Build()
    {
        Dictionary<char, string[]> map = [];
        string[] letters =
        [
            ".#./#.#/###/#.#/#.#", "##./#.#/##./#.#/##.", ".##/#../#../#../.##", "##./#.#/#.#/#.#/##.", "###/#../##./#../###",
            "###/#../##./#../#..", ".##/#../#.#/#.#/.##", "#.#/#.#/###/#.#/#.#", "###/.#./.#./.#./###", "..#/..#/..#/#.#/.#.",
            "#.#/#.#/##./#.#/#.#", "#../#../#../#../###", "#.#/###/###/#.#/#.#", "###/#.#/#.#/#.#/#.#", ".#./#.#/#.#/#.#/.#.",
            "##./#.#/##./#../#..", ".#./#.#/#.#/##./.##", "##./#.#/##./#.#/#.#", ".##/#../.#./..#/##.", "###/.#./.#./.#./.#.",
            "#.#/#.#/#.#/#.#/###", "#.#/#.#/#.#/#.#/.#.", "#.#/#.#/###/###/#.#", "#.#/#.#/.#./#.#/#.#", "#.#/#.#/.#./.#./.#.",
            "###/..#/.#./#../###",
        ];
        for (int i = 0; i < letters.Length; i++)
        {
            map[(char)('A' + i)] = letters[i].Split('/');
        }

        string[] digits =
        [
            "###/#.#/#.#/#.#/###", ".#./##./.#./.#./###", "##./..#/.#./#../###", "##./..#/.#./..#/##.", "#.#/#.#/###/..#/..#",
            "###/#../##./..#/##.", ".##/#../###/#.#/###", "###/..#/.#./.#./.#.", "###/#.#/###/#.#/###", "###/#.#/###/..#/##.",
        ];
        for (int i = 0; i < digits.Length; i++)
        {
            map[(char)('0' + i)] = digits[i].Split('/');
        }

        map['\''] = ["#", "#", ".", ".", "."];
        map['.'] = [".", ".", ".", ".", "#"];
        map['&'] = [".#.", "#.#", ".#.", "#.#", ".##"];
        map['-'] = ["...", "...", "###", "...", "..."];
        map[' '] = ["..", "..", "..", "..", ".."];
        map['+'] = ["...", ".#.", "###", ".#.", "..."];
        map['!'] = ["#", "#", "#", ".", "#"];
        return map;
    }
}
