namespace Markwardt.ZombieSurvival;

/// <summary>
/// The painted pieces of the life of the tunnels: bats hanging and on the wing, the ledges they hang from with the stains under them, and a rat swimming.
/// The small bodies are written out pixel by pixel. Textures are made on first use, on the main thread.
/// </summary>
public static class TunnelLifeArt
{
    /// <summary>The number of poses of a hanging bat: wrapped, head turned, wings half open, wings open.</summary>
    public static readonly int HangFrames = 4;

    /// <summary>The number of poses of a bat on the wing, one beat from top to bottom and back.</summary>
    public static readonly int FlyFrames = 4;

    /// <summary>Where the eyes of a wrapped bat are, from the top left of its picture.</summary>
    public static readonly Vector2 EyeLeft = new(3, 10);

    /// <summary>Where the other eye is.</summary>
    public static readonly Vector2 EyeRight = new(5, 10);

    private static readonly Dictionary<string, Texture2D> textures = [];

    // f feet, b fur, h lit fur, w membrane, r lit edge of the membrane, e ear, p pink, k dark, o outline.
    private static readonly string[][] hang =
    [
        [
            "..f...f..",
            "..f...f..",
            "...bhb...",
            "..rbhbk..",
            ".rwbbbwk.",
            ".rwwbwwk.",
            ".rwwrwwk.",
            ".rwwrwwk.",
            "..rwrwk..",
            "..bhbbb..",
            ".ebkbkbe.",
            ".pe.b.ep.",
            ".e.....e.",
        ],
        [
            "..f...f..",
            "..f...f..",
            "...bhb...",
            "..rbhbk..",
            ".rwbbbwk.",
            ".rwwbwwk.",
            ".rwwrwwk.",
            ".rwwrwwk.",
            "..rwrwk..",
            "...bhbbb.",
            "..ebkbkbe",
            "..pe.b.ep",
            "..e.....e",
        ],
        [
            "....f.....f....",
            "....f.....f....",
            "......bhb......",
            "...rr.bhb.rr...",
            "..rwwrbbbrwwk..",
            ".rwwwwwbwwwwwk.",
            ".rw.wwwbwww.wk.",
            ".r...wwbww...k.",
            "......wbw......",
            ".....bhbbb.....",
            "....ebkbkbe....",
            "....pe.b.ep....",
            "....e.....e....",
        ],
        [
            "......f.....f......",
            "r.....f.....f.....k",
            "rr......bhb......kk",
            "rwrrr...bhb...kkkwk",
            "rwwwwrrrbbbrrrwwwwk",
            "rwwwwwwwwbwwwwwwwwk",
            ".w.wwwwwwbwwwwww.w.",
            ".....ww.wbw.ww.....",
            "........wbw........",
            ".......bhbbb.......",
            "......ebkbkbe......",
            "......pe.b.ep......",
            "......e.....e......",
        ],
    ];

    // The left half of each wingbeat; the last column is the middle of the body.
    private static readonly string[][] fly =
    [
        [
            "r.........",
            "rr........",
            "wwr.......",
            "wwwr......",
            ".wwwr...e.",
            ".wwwwr..eb",
            "..wwwwrrbh",
            "...w.wwwbk",
            "........bb",
            ".........b",
            "..........",
        ],
        [
            "..........",
            "..........",
            "..........",
            "........e.",
            "..rrrr..eb",
            "rrwwwwrrbh",
            "wwwwwwwwbk",
            "w.ww.wwwbb",
            ".........b",
            "..........",
            "..........",
        ],
        [
            "..........",
            "..........",
            "........e.",
            "........eb",
            "....rrrrbh",
            "..rrwwwwbk",
            ".rwwwwwwbb",
            ".wwwww...b",
            "rwww......",
            "ww........",
            "w.........",
        ],
        [
            "..........",
            "..........",
            "........e.",
            "........eb",
            "....rr..bh",
            "..rrwwrrbk",
            "..wwwwwwbb",
            "..w.wwww.b",
            "...w......",
            "..........",
            "..........",
        ],
    ];

    // Facing right: the back and head above the water, the tip of the tail trailing, the last row where the water meets it.
    private static readonly string[][] swim =
    [
        [
            "..........p....",
            ".........mlp...",
            "....mlllmmllm..",
            "t..mmmmmmmmkmn.",
            ".ssssssssssssss",
        ],
        [
            "...............",
            "..........p....",
            ".....mlllmlp...",
            ".t.mmmmmmmmkmn.",
            "sssssssssssssss",
        ],
    ];

    /// <summary>Returns a hanging bat; its feet are in the top row.</summary>
    public static Texture2D Hang(int frame)
        => Cached($"hang:{frame}", () => HangCanvas(frame));

    /// <summary>Returns a bat on the wing.</summary>
    public static Texture2D Fly(int frame)
        => Cached($"fly:{frame}", () => FlyCanvas(frame));

    /// <summary>Returns a swimming rat; the last row is the surface of the water.</summary>
    public static Texture2D Swim(int frame)
        => Cached($"swim:{frame}", () => SwimCanvas(frame));

    /// <summary>Returns the ledge of a kind of tunnel with what holds it up; its underside is the bottom row.</summary>
    public static Texture2D Ledge(AccessType access)
        => Cached($"ledge:{access}", () => LedgeCanvas(access));

    /// <summary>Returns the pale streaks run down the wall under a ledge.</summary>
    public static Texture2D Streaks(int variant)
        => Cached($"streaks:{variant}", () => StreaksCanvas(variant));

    /// <summary>Returns the droppings on the floor under a ledge.</summary>
    public static Texture2D Droppings(int variant)
        => Cached($"droppings:{variant}", () => DroppingsCanvas(variant));

    /// <summary>Paints a hanging bat.</summary>
    public static PixelCanvas HangCanvas(int frame)
    {
        PixelCanvas c = Mapped(hang[frame]);
        c.Outline(StreetPalette.Hex(0x0c0a10));
        return c;
    }

    /// <summary>Paints a bat on the wing.</summary>
    public static PixelCanvas FlyCanvas(int frame)
    {
        PixelCanvas c = Mapped([.. fly[frame].Select(row => row + new string([.. row[..^1].Reverse()]))]);
        c.Outline(StreetPalette.Hex(0x0c0a10));
        return c;
    }

    /// <summary>Paints a swimming rat.</summary>
    public static PixelCanvas SwimCanvas(int frame)
        => Mapped(swim[frame]);

    /// <summary>Paints a ledge.</summary>
    public static PixelCanvas LedgeCanvas(AccessType access)
    {
        PixelCanvas c = new(58, 42);
        Color ink = StreetPalette.Hex(0x0e0e14);
        if (access == AccessType.Catacomb)
        {
            // An old roof timber on two chains.
            Color wood = StreetPalette.Hex(0x6a4c32);
            Color iron = StreetPalette.Hex(0x5a5a62);
            foreach (int x in new[] { 8, 48 })
            {
                for (int y = 0; y < 34; y += 5)
                {
                    c.Rect(x - 1, y, 3, 4, iron);
                    c.Rect(x, y + 1, 1, 2, ink);
                    c.Rect(x, y + 4, 1, 1, iron.Darkened(0.2f));
                }
            }

            c.Rect(1, 34, 56, 7, wood);
            c.Rect(1, 34, 56, 2, wood.Lightened(0.22f));
            c.Rect(1, 39, 56, 2, wood.Darkened(0.35f));
            foreach ((int x, int y, int length) in new[] { (5, 37, 14), (24, 36, 11), (36, 38, 15) })
            {
                c.Rect(x, y, length, 1, wood.Darkened(0.45f));
            }

            foreach (int x in new[] { 7, 47 })
            {
                c.Rect(x, 34, 3, 7, iron.Darkened(0.2f));
                c.Rect(x, 34, 1, 7, iron.Lightened(0.2f));
            }

            c.Outline(ink);
            return c;
        }

        Color metal = access switch
        {
            AccessType.Sewer => StreetPalette.Hex(0x6e4630),
            AccessType.LargeSewer => StreetPalette.Hex(0x6a6c70),
            _ => StreetPalette.Hex(0x46525a),
        };

        // Two rods up into the dark of the ceiling.
        foreach (int x in new[] { 8, 48 })
        {
            c.Rect(x, 0, 2, 35, metal.Darkened(0.3f));
            c.Rect(x, 0, 1, 35, metal.Lightened(0.1f));
            c.Rect(x - 1, 32, 4, 2, metal);
        }

        c.Rect(1, 34, 56, 7, metal);
        c.Rect(1, 34, 56, 1, metal.Lightened(0.35f));
        c.Rect(1, 35, 56, 1, metal.Lightened(0.15f));
        c.Rect(1, 39, 56, 2, metal.Darkened(0.4f));
        if (access == AccessType.Subway)
        {
            for (int x = 4; x < 56; x += 7)
            {
                c.Set(x, 37, metal.Lightened(0.45f));
                c.Set(x, 38, metal.Darkened(0.4f));
            }
        }
        else if (access == AccessType.Sewer)
        {
            foreach (int x in new[] { 3, 27, 52 })
            {
                c.Rect(x, 34, 3, 7, metal.Darkened(0.2f));
                c.Rect(x, 34, 1, 7, metal.Lightened(0.2f));
            }
        }

        c.Speckle(2, 36, 54, 3, metal, (int)access, 0.2f, 0.14f);
        c.Outline(ink);
        return c;
    }

    /// <summary>Paints the streaks under a ledge.</summary>
    public static PixelCanvas StreaksCanvas(int variant)
    {
        PixelCanvas c = new(54, 44);
        SeededRandom random = SeededRandom.From(variant, 9691);
        Color pale = StreetPalette.Hex(0xc8c4b0);
        // A crust smeared along the top, with short runs out of it.
        for (int i = 0; i < 34; i++)
        {
            c.Rect(random.Int(3, 48), random.Int(0, 9), random.Int(2, 5), random.Int(1, 3), pale.WithAlpha(0.15f));
        }

        for (int i = 0; i < 11; i++)
        {
            int x = random.Int(4, 50);
            int length = random.Int(7, 30);
            int top = random.Int(3, 9);
            c.Rect(x, top, 2, length / 3, pale.WithAlpha(0.2f));
            c.Rect(x, top + (length / 3), 1, length - (length / 3), pale.WithAlpha(0.13f));
        }

        return c;
    }

    /// <summary>Paints the droppings on the floor.</summary>
    public static PixelCanvas DroppingsCanvas(int variant)
    {
        PixelCanvas c = new(52, 12);
        SeededRandom random = SeededRandom.From(variant, 9692);
        Color pale = StreetPalette.Hex(0xbab6a0);
        Color dark = StreetPalette.Hex(0x2a2420);
        for (int i = 0; i < 46; i++)
        {
            // Thickest under the middle of the ledge.
            int x = 2 + ((random.Int(0, 48) + random.Int(0, 48)) / 2);
            int y = random.Int(1, 10);
            c.Rect(x, y, random.Int(1, 4), 1, random.Chance(0.6f) ? pale.WithAlpha(0.55f) : dark.WithAlpha(0.8f));
        }

        return c;
    }

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = paint().ToTexture();
            textures[key] = texture;
        }

        return texture;
    }

    private static PixelCanvas Mapped(string[] rows)
    {
        PixelCanvas c = new(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
        {
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (Ink(rows[y][x]) is { } color)
                {
                    c.Set(x, y, color);
                }
            }
        }

        return c;
    }

    private static Color? Ink(char mark)
        => mark switch
        {
            'f' => StreetPalette.Hex(0x9a7868),
            'b' => StreetPalette.Hex(0x45313a),
            'h' => StreetPalette.Hex(0x6e505a),
            'w' => StreetPalette.Hex(0x34242e),
            'r' => StreetPalette.Hex(0x76545c),
            'e' => StreetPalette.Hex(0x3a2830),
            'p' => StreetPalette.Hex(0x9a606a),
            'k' => StreetPalette.Hex(0x1a1018),
            't' => StreetPalette.Hex(0x9a7a68),
            'm' => StreetPalette.Hex(0x76604e),
            'l' => StreetPalette.Hex(0xa88e74),
            'n' => StreetPalette.Hex(0xb07870),
            's' => new Color(0.46f, 0.64f, 0.66f, 0.8f),
            _ => null,
        };
}
