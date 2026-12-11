namespace Markwardt.ZombieSurvival;

/// <summary>Paints the pieces of <see cref="ManorWallPlan"/>, at the size the plan gives them.</summary>
internal static class ManorWallArt
{
    private static readonly Dictionary<(ManorWallKind Kind, int Width, int Height, int Look), Texture2D> cache = [];

    /// <summary>Returns the picture of a piece.</summary>
    public static Texture2D Get(ManorWallPiece piece)
    {
        (ManorWallKind, int, int, int) key = (piece.Kind, (int)piece.Area.Size.X, (int)piece.Area.Size.Y, piece.Look);
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(piece.Kind, (int)piece.Area.Size.X, (int)piece.Area.Size.Y, piece.Look).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints a piece.</summary>
    public static PixelCanvas Paint(ManorWallKind kind, int width, int height, int look)
    {
        PixelCanvas c = new(width, height);
        SeededRandom random = SeededRandom.From(look, 9872, (int)kind);
        switch (kind)
        {
            case ManorWallKind.Portrait or ManorWallKind.Landscape:
                Painting(c, kind == ManorWallKind.Landscape, look, random);
                break;
            case ManorWallKind.Ghost:
                Ghost(c);
                break;
            case ManorWallKind.Sconce:
                Sconce(c, look);
                break;
            case ManorWallKind.Drawing:
                Drawing(c, look);
                break;
            case ManorWallKind.PlasterHole:
                PlasterHole(c, random);
                break;
            case ManorWallKind.PaperPatch:
                PaperPatch(c, look, random);
                break;
            case ManorWallKind.BoardedBreak:
                BoardedBreak(c, random);
                break;
            case ManorWallKind.FilledCrack:
                FilledCrack(c, random);
                break;
            case ManorWallKind.NewPanel:
                NewPanel(c, random);
                break;
            case ManorWallKind.SplitPanel:
                SplitPanel(c, random);
                break;
            default:
                Tally(c, random);
                break;
        }

        return c;
    }

    // The four gilded pictures of the house; the second of each pair has been slashed.
    private static void Painting(PixelCanvas c, bool landscape, int look, SeededRandom random)
    {
        PixelCanvas picture = ManorInteriorRoom.Painting((landscape ? 2 : 0) + (look % 2), InteriorPalette.Random(look % 2, 61));
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                c.Put(x, y, picture.Get(x, y));
            }
        }

        if (look >= 2)
        {
            int from = random.Int(6, c.Width - 12);
            for (int i = 0; i < c.Height - 12; i++)
            {
                int x = from + (i / 3);
                c.Put(x, 6 + i, new Color(0.08f, 0.05f, 0.05f));
                c.Put(x + 1, 6 + i, i % 5 < 3 ? new Color(0.82f, 0.76f, 0.62f) : new Color(0.08f, 0.05f, 0.05f));
            }
        }
    }

    private static void Ghost(PixelCanvas c)
    {
        int w = c.Width;
        int h = c.Height;
        c.Rect(0, 4, w, h - 4, new Color(1f, 0.72f, 0.7f, 0.2f));
        c.Rect(0, h - 1, w, 1, new Color(0.1f, 0.02f, 0.03f, 0.55f));
        c.Rect(w - 1, 4, 1, h - 4, new Color(0.1f, 0.02f, 0.03f, 0.45f));
        c.Rect(0, 4, w, 1, new Color(0.1f, 0.02f, 0.03f, 0.3f));
        c.Rect(w / 2, 0, 2, 2, ManorPalette.Hex(0xb0b0b8));

        // The wire's two creases down from the nail.
        c.Line((w / 2) - 5, 4, w / 2, 1, new Color(0.1f, 0.05f, 0.05f, 0.4f));
        c.Line((w / 2) + 1, 1, (w / 2) + 6, 4, new Color(0.1f, 0.05f, 0.05f, 0.4f));
    }

    private static void Sconce(PixelCanvas c, int look)
    {
        // Soot above, plate and arm, and what is left of the candle.
        c.Rect(3, 0, 4, 3, new Color(0f, 0f, 0f, 0.18f));
        c.Rect(2, 2, 6, 2, new Color(0f, 0f, 0f, 0.14f));
        c.Rect(3, 12, 4, 8, ManorInteriorRoom.GoldDark);
        c.Rect(3, 12, 4, 1, ManorInteriorRoom.GoldLight);
        c.Rect(1, 11, 8, 2, ManorInteriorRoom.Gold);
        c.Rect(1, 11, 8, 1, ManorInteriorRoom.GoldLight);
        int tall = 3 + (look * 2);
        c.Rect(3, 11 - tall, 4, tall, ManorPalette.Hex(0xe8dec0));
        c.Rect(6, 11 - tall, 1, tall, ManorPalette.Hex(0xb8ac90));
        c.Rect(3, 11 - tall, 1, 2, ManorPalette.Hex(0xfaf2da));
        c.Rect(4, 9 - tall, 1, 2, ManorPalette.Outline);
        c.Rect(5, 16, 1, 2, ManorInteriorRoom.GoldLight);
    }

    private static void Drawing(PixelCanvas c, int look)
    {
        Color paper = ManorPalette.Hex(look == 3 ? 0xc8b890 : 0xe2ddca);
        c.Rect(1, 1, 13, 15, new Color(0f, 0f, 0f, 0.3f));
        c.Rect(0, 0, 13, 15, paper);
        c.Rect(0, 14, 13, 1, paper.Shadowed(0.18f));
        Color ink = ManorPalette.Hex(0x3a3a48);
        switch (look)
        {
            case 0:
                // A child's house under a sun.
                c.Rect(3, 8, 6, 5, ManorPalette.Hex(0xb04a3a));
                c.Line(2, 8, 6, 4, ink);
                c.Line(6, 4, 9, 8, ink);
                c.Rect(5, 10, 2, 3, ink);
                c.Rect(9, 2, 3, 3, ManorPalette.Hex(0xd8a828));
                break;
            case 1:
                // The family in sticks, one drawn bigger.
                for (int i = 0; i < 3; i++)
                {
                    int x = 3 + (i * 4);
                    int top = i == 1 ? 4 : 7;
                    c.Rect(x - 1, top, 2, 2, ink);
                    c.Rect(x, top + 2, 1, 11 - top, ink);
                    c.Rect(x - 1, top + 4, 3, 1, ink);
                }

                c.Rect(1, 13, 11, 1, ManorPalette.Hex(0x4a7a3a));
                break;
            case 2:
                // A list of watches.
                for (int y = 3; y < 13; y += 2)
                {
                    c.Rect(2, y, 6 + ((y * 5) % 4), 1, ink);
                }

                c.Line(2, 5, 9, 5, ManorPalette.Hex(0x9a3a34));
                break;
            default:
                // A hand drawn map with the house marked.
                c.Line(1, 4, 11, 6, ink);
                c.Line(4, 1, 6, 13, ink);
                c.Line(2, 11, 12, 10, ManorPalette.Hex(0x4a6a8a));
                c.Rect(7, 7, 2, 2, ManorPalette.Hex(0xb03a2a));
                break;
        }

        c.Rect(5, 0, 3, 2, ManorPalette.Hex(0xb04a3a));
        c.Rect(5, 0, 1, 1, ManorPalette.Hex(0xe0806a));
    }

    // How far a ragged shape reaches on a row, narrower toward its ends.
    private static (int From, int To) Ragged(SeededRandom random, int row, int width, int height)
    {
        float t = Math.Abs(((row + 0.5f) / height * 2f) - 1f);
        int inset = (int)(width * 0.38f * t * t);
        return (inset + random.Int(0, 3), width - inset - random.Int(0, 3));
    }

    private static void PlasterHole(PixelCanvas c, SeededRandom random)
    {
        int w = c.Width;
        int h = c.Height;
        Color plaster = ManorPalette.Hex(0xc2b69c);
        for (int y = 0; y < h; y++)
        {
            (int from, int to) = Ragged(random, y, w, h);
            for (int x = from; x < to; x++)
            {
                c.Put(x, y, random.Chance(0.12f) ? plaster.Shadowed(0.14f) : plaster);
            }

            // The torn edge of the paper curls light on one side and casts dark on the other.
            c.Put(from, y, ManorPalette.Hex(0xd8c8b0));
            c.Put(to - 1, y, ManorPalette.Hex(0x2e1218));
        }

        // Broken through to the laths in the middle.
        for (int y = h / 4; y < h - (h / 4); y++)
        {
            (int from, int to) = Ragged(random, y - (h / 4), w - (w / 2), h - (h / 2));
            for (int x = from + (w / 4); x < to + (w / 4); x++)
            {
                c.Put(x, y, y % 4 < 2 ? ManorPalette.Hex(0x8a6a44) : ManorPalette.Hex(0x1e1412));
            }

            c.Put(from + (w / 4), y, ManorPalette.Hex(0x8a7c68));
        }

        // A flap of paper hanging from the top.
        int flap = random.Int(3, w / 2);
        for (int y = 0; y < 9; y++)
        {
            c.Rect(flap + (y / 3), y, Math.Max(1, 7 - y), 1, ManorPalette.Hex(y < 2 ? 0x66202e : 0xb9a88e));
        }
    }

    private static void PaperPatch(PixelCanvas c, int look, SeededRandom random)
    {
        int[] papers = [0x8a7a56, 0x4a5a66, 0x7a6a72, 0x5e6a48];
        Color paper = ManorPalette.Hex(papers[look % papers.Length]);
        int w = c.Width;
        int h = c.Height;
        c.Rect(1, 1, w - 1, h - 1, new Color(0f, 0f, 0f, 0.28f));
        c.Rect(0, 0, w - 1, h - 1, paper);
        for (int x = 2; x < w - 2; x += look % 2 == 0 ? 5 : 8)
        {
            c.Rect(x, 0, 2, h - 1, paper.Highlighted(0.1f));
        }

        for (int y = 4; y < h - 3; y += 7)
        {
            for (int x = 4; x < w - 3; x += 7)
            {
                c.Rect(x + (y % 2), y, 2, 2, paper.Shadowed(0.22f));
            }
        }

        // A second strip laid over it, not quite square, and brown tape at the corners.
        c.Rect(random.Int(1, 4), h - 8 - random.Int(0, 3), w - 8, 6, paper.Shadowed(0.12f));
        Color tape = ManorPalette.Hex(0xb89a62);
        c.Rect(0, 0, 6, 3, tape);
        c.Rect(w - 7, 0, 6, 3, tape);
        c.Rect(0, h - 4, 5, 3, tape.Shadowed(0.1f));
        c.Rect(w - 6, h - 4, 5, 3, tape.Shadowed(0.1f));
    }

    private static void BoardedBreak(PixelCanvas c, SeededRandom random)
    {
        int w = c.Width;
        int h = c.Height;

        // The dark of the break behind the boards.
        for (int y = 3; y < h - 3; y++)
        {
            (int from, int to) = Ragged(random, y - 3, w - 8, h - 6);
            c.Rect(from + 4, y, Math.Max(1, to - from), 1, ManorPalette.Hex(0x241416));
        }

        for (int board = 0; board < 3; board++)
        {
            int y = 2 + (board * 7) + random.Int(0, 2);
            int from = random.Int(0, 3);
            int length = w - from - random.Int(0, 3);
            Color wood = ManorPalette.Hex(board == 1 ? 0x8a6a48 : 0x9a7a52).Shadowed(random.Range(0f, 0.1f));
            c.Rect(from + 1, y + 5, length, 1, new Color(0f, 0f, 0f, 0.4f));
            c.Rect(from, y, length, 5, wood);
            c.Rect(from, y, length, 1, wood.Highlighted(0.22f));
            c.Rect(from, y + 4, length, 1, wood.Shadowed(0.3f));
            c.Rect(from + random.Int(6, Math.Max(7, length - 8)), y + 2, random.Int(3, 7), 1, wood.Shadowed(0.2f));
            c.Rect(from + 2, y + 2, 1, 1, ManorPalette.Hex(0xd0d0d8));
            c.Rect(from + length - 3, y + 2, 1, 1, ManorPalette.Hex(0xd0d0d8));
        }
    }

    private static void FilledCrack(PixelCanvas c, SeededRandom random)
    {
        int x = random.Int(4, c.Width - 4);
        Color filler = ManorPalette.Hex(0xcabfa6);
        for (int y = 0; y < c.Height; y++)
        {
            x = Math.Clamp(x + random.Int(-1, 2), 2, c.Width - 3);
            int thick = y > c.Height * 3 / 4 ? 1 : 2;
            c.Put(x - 1, y, new Color(0.1f, 0.03f, 0.05f, 0.5f));
            c.Rect(x, y, thick, 1, filler);
            if (y % 11 == 6)
            {
                // A branch off it.
                int side = random.Chance(0.5f) ? 1 : -1;
                for (int i = 1; i < 6; i++)
                {
                    c.Put(x + (side * i), y + (i / 2), filler.Shadowed(0.12f));
                }
            }
        }
    }

    private static void NewPanel(PixelCanvas c, SeededRandom random)
    {
        // Rough planks cut to fit, browner and duller than the mahogany around them.
        Color wood = ManorPalette.Hex(random.Chance(0.5f) ? 0x8a6640 : 0x75603e);
        int w = c.Width;
        int h = c.Height;
        c.Rect(0, 0, w, h, wood.Shadowed(0.5f));
        for (int x = 1; x < w - 1; x++)
        {
            Color board = wood.Shadowed(((x - 1) / 4) % 2 == 0 ? 0f : 0.14f);
            c.Rect(x, 1, 1, h - 2, (x - 1) % 4 == 3 ? board.Shadowed(0.35f) : board);
        }

        for (int i = 0; i < 4; i++)
        {
            c.Rect(random.Int(1, w - 2), random.Int(3, h - 8), 1, random.Int(2, 6), wood.Shadowed(0.28f));
        }

        // A batten across it.
        c.Rect(0, h / 2, w, 3, wood.Highlighted(0.12f));
        c.Rect(0, (h / 2) + 3, w, 1, wood.Shadowed(0.45f));
        foreach ((int x, int y) in new[] { (2, h / 2 + 1), (w - 3, h / 2 + 1), (2, 2), (w - 3, h - 3) })
        {
            c.Put(x, y, ManorPalette.Hex(0xb8b8c0));
        }
    }

    private static void SplitPanel(PixelCanvas c, SeededRandom random)
    {
        int w = c.Width;
        int h = c.Height;
        Color dark = ManorPalette.Hex(0x120806);
        Color splinter = ManorPalette.Hex(0xc0946a);
        for (int y = 4; y < h - 3; y++)
        {
            (int from, int to) = Ragged(random, y - 4, w - 4, h - 7);
            c.Rect(from + 2, y, Math.Max(1, to - from), 1, dark);
            c.Put(from + 1, y, splinter);
        }

        c.Line(w / 2, 0, (w / 2) - 2, 4, dark);
        c.Line((w / 2) - 2, h - 3, w / 2, h - 1, dark);
        c.Line(3, 7, 7, 12, splinter);
        c.Line(w - 3, h - 5, w - 6, h - 11, splinter.Shadowed(0.2f));
    }

    private static void Tally(PixelCanvas c, SeededRandom random)
    {
        Color chalk = new(0.9f, 0.88f, 0.82f, 0.85f);
        int fives = random.Int(2, 6);
        for (int i = 0; i < fives; i++)
        {
            int x = (i % 2) * 6;
            int y = 1 + ((i / 2) * 6);
            for (int stroke = 0; stroke < 4; stroke++)
            {
                c.Rect(x + (stroke * 1) + (stroke / 2), y, 1, 4, chalk);
            }

            if (i < fives - 1)
            {
                c.Line(x, y + 3, x + 5, y + 1, chalk);
            }
        }
    }
}
