namespace Markwardt.ZombieSurvival;

/// <summary>A tiny 3x5 pixel font for painted signs: letters, digits, apostrophe, period, ampersand, dash, plus, exclamation and at sign.</summary>
internal static class PixelFont
{
    private static readonly Dictionary<char, string[]> glyphs = Build();

    public static int Height => 5;

    /// <summary>How strongly the mark of a lost letter still shows on its board.</summary>
    public static readonly float GhostAlpha = 0.34f;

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
            if (glyphs.TryGetValue(upper, out string[]? rows))
            {
                // A letter lost to ruin leaves its sun bleached ghost, so the gap reads as a fallen letter and not as a fault in the lettering.
                Color paint = skip?.Invoke(index) == true ? new Color(color, color.A * GhostAlpha) : color;
                for (int row = 0; row < rows.Length; row++)
                {
                    for (int col = 0; col < rows[row].Length; col++)
                    {
                        if (rows[row][col] == '#')
                        {
                            canvas.Rect(cursor + (col * scale), y + (row * scale), scale, scale, paint);
                        }
                    }
                }
            }

            cursor += (width + 1) * scale;
            index++;
        }

        return cursor - x - scale;
    }

    /// <summary>Moves a skip rule written for the whole name onto a shortened line of it, so a letter lost to ruin is the same letter on the board: the line is found inside the name at or after an offset, and when the shortening rewrote it (an abbreviation) no letter is skipped rather than the wrong one.</summary>
    private static Func<int, bool>? Remap(Func<int, bool>? skip, string text, string line, int from)
    {
        if (skip == null || line == text)
        {
            return skip;
        }

        int at = text.IndexOf(line, Math.Min(from, text.Length), StringComparison.Ordinal);
        return at < 0 ? null : i => skip(i + at);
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

        if (height < (2 * Height) + 1)
        {
            // A board one line high is never cut or squeezed: the name is shortened to fit.
            string fitted = FacadeNames.Fit(text, width);
            Draw(canvas, fitted, x + ((width - Measure(fitted)) / 2), y + ((height - Height) / 2), color, 1, Remap(skip, text, fitted, 0));
            return;
        }

        int split = text.LastIndexOf(' ', Math.Min(text.Length - 1, (text.Length / 2) + 3));
        if (split <= 0)
        {
            split = text.IndexOf(' ');
        }

        if (split <= 0)
        {
            string single = FacadeNames.Fit(text, width);
            Draw(canvas, single, x + ((width - Measure(single)) / 2), y + ((height - Height) / 2), color, 1, Remap(skip, text, single, 0));
            return;
        }

        string first = FacadeNames.Fit(text[..split], width);
        string second = FacadeNames.Fit(text[(split + 1)..], width);
        int gap = Math.Max(1, (height - (2 * Height)) / 3);
        int top = y + ((height - (2 * Height) - gap) / 2);
        Draw(canvas, first, x + ((width - Measure(first)) / 2), top, color, 1, Remap(skip, text[..split], first, 0));
        Draw(canvas, second, x + ((width - Measure(second)) / 2), top + Height + gap, color, 1, Remap(skip, text, second, split + 1));
    }

    private static Dictionary<char, string[]> Build()
    {
        Dictionary<char, string[]> map = [];
        string[] letters =
        [
            ".#./#.#/###/#.#/#.#", "##./#.#/##./#.#/##.", ".##/#../#../#../.##", "##./#.#/#.#/#.#/##.", "###/#../##./#../###",
            "###/#../##./#../#..", ".##/#../#.#/#.#/.##", "#.#/#.#/###/#.#/#.#", "###/.#./.#./.#./###", "..#/..#/..#/#.#/.#.",
            "#.#/#.#/##./#.#/#.#", "#../#../#../#../###", "#.#/###/###/#.#/#.#", "##./#.#/#.#/#.#/#.#", ".#./#.#/#.#/#.#/.#.",
            "##./#.#/##./#../#..", ".#./#.#/#.#/##./.##", "##./#.#/##./#.#/#.#", ".##/#../.#./..#/##.", "###/.#./.#./.#./.#.",
            "#.#/#.#/#.#/#.#/###", "#.#/#.#/#.#/#.#/.#.", "#.#/#.#/###/###/#.#", "#.#/#.#/.#./#.#/#.#", "#.#/#.#/.#./.#./.#.",
            "###/..#/.#./#../###",
        ];
        for (int i = 0; i < letters.Length; i++)
        {
            map[(char)('A' + i)] = letters[i].Split('/');
        }

        // Three pixels cannot tell these apart: a three wide N reads as a doorway and M as an H.
        map['M'] = ["#...#", "##.##", "#.#.#", "#...#", "#...#"];
        map['N'] = ["#..#", "##.#", "#.##", "#..#", "#..#"];
        map['W'] = ["#...#", "#...#", "#.#.#", "##.##", "#...#"];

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
        map['&'] = [".##.", "#...", ".#.#", "#.#.", ".#.#"];
        map['-'] = ["...", "...", "###", "...", "..."];
        map[' '] = ["..", "..", "..", "..", ".."];
        map['+'] = ["...", ".#.", "###", ".#.", "..."];
        map['!'] = ["#", "#", "#", ".", "#"];
        map['@'] = [".###.", "#.#.#", "#.###", "#....", ".###."];
        return map;
    }
}
