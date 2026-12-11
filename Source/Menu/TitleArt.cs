namespace Markwardt.ZombieSurvival;

/// <summary>Paints the title of the game through <see cref="PixelCanvas"/> in a blocky hand made lettering: ZOMBIE in blood red with drips, claw scratches through it and a dark outline, and SURVIVAL under it in amber with a worn edge. No font is needed.</summary>
public static class TitleArt
{
    /// <summary>The width of the painted title in pixels.</summary>
    public static readonly int Width = 196;

    /// <summary>The height of the painted title in pixels.</summary>
    public static readonly int Height = 84;

    private static readonly Dictionary<char, string[]> glyphs = new()
    {
        ['Z'] = ["11111", "00001", "00010", "00100", "01000", "10000", "11111"],
        ['O'] = ["01110", "10001", "10001", "10001", "10001", "10001", "01110"],
        ['M'] = ["10001", "11011", "10101", "10101", "10001", "10001", "10001"],
        ['B'] = ["11110", "10001", "10001", "11110", "10001", "10001", "11110"],
        ['I'] = ["11111", "00100", "00100", "00100", "00100", "00100", "11111"],
        ['E'] = ["11111", "10000", "10000", "11110", "10000", "10000", "11111"],
        ['S'] = ["01111", "10000", "10000", "01110", "00001", "00001", "11110"],
        ['U'] = ["10001", "10001", "10001", "10001", "10001", "10001", "01110"],
        ['R'] = ["11110", "10001", "10001", "11110", "10100", "10010", "10001"],
        ['V'] = ["10001", "10001", "10001", "10001", "10001", "01010", "00100"],
        ['A'] = ["01110", "10001", "10001", "11111", "10001", "10001", "10001"],
        ['L'] = ["10000", "10000", "10000", "10000", "10000", "10000", "11111"],
        ['P'] = ["11110", "10001", "10001", "11110", "10000", "10000", "10000"],
        [' '] = ["00000", "00000", "00000", "00000", "00000", "00000", "00000"],
        ['Y'] = ["10001", "10001", "01010", "00100", "00100", "00100", "00100"],
        ['D'] = ["11110", "10001", "10001", "10001", "10001", "10001", "11110"],
    };

    /// <summary>Gets the letters the lettering can paint.</summary>
    public static IReadOnlyCollection<char> Letters => glyphs.Keys;

    /// <summary>Returns the width in pixels of a word at a scale, with a gap of one cell between letters.</summary>
    public static int WordWidth(string word, int scale)
        => (word.Length * 5 * scale) + ((word.Length - 1) * scale);

    /// <summary>Paints the whole title. The same seed gives the same drips and scratches.</summary>
    public static PixelCanvas Paint(int seed)
    {
        PixelCanvas c = new(Width, Height);
        SeededRandom random = SeededRandom.From(seed, 7703);
        Color blood = new(0.85f, 0.16f, 0.14f);
        Color amber = new(0.95f, 0.78f, 0.3f);
        Color ink = new(0.08f, 0.02f, 0.02f);
        Word(c, "ZOMBIE", 3, 2, 5, blood, ink, random);
        Drips(c, 3, 2, 5, "ZOMBIE", blood, random);
        Word(c, "SURVIVAL", 3, 52, 3, amber, new Color(0.1f, 0.05f, 0.02f), random);
        // Three claw scratches slanting through the lettering, cut a pixel deep into it.
        for (int i = 0; i < 3; i++)
        {
            int x = 60 + (i * 9) + random.Int(-2, 3);
            c.Line(x, 0, x + 38, 76, new Color(0.05f, 0.03f, 0.04f, 0.8f));
            c.Line(x + 1, 0, x + 39, 76, new Color(0.7f, 0.1f, 0.1f, 0.35f));
        }

        return c;
    }

    /// <summary>Returns the height in pixels of a painted single word at a scale, with room for its outline and drips.</summary>
    public static int WordHeight(int scale)
        => (7 * scale) + 18;

    /// <summary>Paints one word in the lettering of the title, for the titles of other screens: an outline, a worn fill, a few drips and one claw scratch. The same seed gives the same marks.</summary>
    public static PixelCanvas PaintWord(string word, int scale, Color fill, int seed)
    {
        PixelCanvas c = new(WordWidth(word, scale) + 6, WordHeight(scale));
        SeededRandom random = SeededRandom.From(seed, 7704);
        Word(c, word, 3, 2, scale, fill, new Color(0.08f, 0.03f, 0.02f), random);
        Drips(c, 3, 2, scale, word, fill, random);
        int x = 8 + random.Int(0, Math.Max(1, c.Width - 24));
        c.Line(x, 0, x + (scale * 4), 7 * scale, new Color(0.05f, 0.03f, 0.04f, 0.8f));
        return c;
    }

    private static void Word(PixelCanvas c, string word, int x, int y, int scale, Color fill, Color outline, SeededRandom random)
    {
        // The outline first, so every cell's neighbors are inked before the colored cells go over them.
        for (int pass = 0; pass < 2; pass++)
        {
            for (int index = 0; index < word.Length; index++)
            {
                string[] rows = glyphs[word[index]];
                int left = x + (index * 6 * scale);
                for (int row = 0; row < 7; row++)
                {
                    for (int col = 0; col < 5; col++)
                    {
                        if (rows[row][col] != '1')
                        {
                            continue;
                        }

                        int px = left + (col * scale);
                        int py = y + (row * scale);
                        if (pass == 0)
                        {
                            c.Rect(px - 1, py - 1, scale + 2, scale + 2, outline);
                        }
                        else
                        {
                            Color cell = fill.Darkened(random.Float() * 0.12f);
                            c.Rect(px, py, scale, scale, cell);
                            c.Rect(px, py, scale, 1, cell.Lightened(0.22f));
                            c.Rect(px, py + scale - 1, scale, 1, cell.Darkened(0.3f));
                        }
                    }
                }
            }
        }
    }

    private static void Drips(PixelCanvas c, int x, int y, int scale, string word, Color blood, SeededRandom random)
    {
        for (int index = 0; index < word.Length; index++)
        {
            string[] rows = glyphs[word[index]];
            int last = -2;
            for (int col = 0; col < 5; col++)
            {
                // Never two side by side: a bunch of drips under a rounded letter reads as its point, and a U turns into a V.
                if (rows[6][col] == '1' && random.Chance(0.45f) && col > last + 1)
                {
                    last = col;
                    int px = x + (index * 6 * scale) + (col * scale) + (scale / 2);
                    int length = random.Int(3, 12);
                    int top = y + (7 * scale);
                    c.Rect(px - 1, top, 3, length, new Color(0.08f, 0.02f, 0.02f));
                    c.Rect(px, top, 1, length, blood.Darkened(0.1f));
                    c.Rect(px - 1, top + length, 3, 2, blood.Darkened(0.2f));
                }
            }
        }
    }
}
