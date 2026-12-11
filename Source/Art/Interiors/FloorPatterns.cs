namespace Markwardt.ZombieSurvival;

/// <summary>The floor patterns whose blocks are not on a square grid.</summary>
public enum FloorPattern
{
    /// <summary>Not a pattern of blocks.</summary>
    None,

    /// <summary>Planks twice as long as wide, laid at right angles to each other.</summary>
    Herringbone,

    /// <summary>Mitred planks meeting in arrows.</summary>
    Chevron,

    /// <summary>Long boards laid on the diagonal.</summary>
    Diagonal,

    /// <summary>Six sided tiles.</summary>
    Hexagon,

    /// <summary>Square tiles turned a quarter.</summary>
    Diamond,

    /// <summary>Eight sided tiles with dots between them.</summary>
    Octagon,

    /// <summary>Bricks in a running bond.</summary>
    Paver,
}

/// <summary>The shape of one block of a pattern.</summary>
/// <param name="Width">The width of its box.</param>
/// <param name="Height">The height of its box.</param>
/// <param name="Mask">Which pixels of the box are the block, row by row.</param>
/// <param name="Face">Which pixels are its face, without the grout around it.</param>
public sealed record FloorPieceShape(int Width, int Height, bool[] Mask, bool[] Face)
{
    /// <summary>Returns whether a pixel of the box is part of the block.</summary>
    public bool Has(int x, int y)
        => x >= 0 && y >= 0 && x < Width && y < Height && Mask[(y * Width) + x];
}

/// <summary>One block of a pattern where it lies.</summary>
/// <param name="Offset">The top left of its box from the corner of the 32 x 32 tile.</param>
/// <param name="Shape">Its shape in <see cref="FloorPatterns.Shapes"/>.</param>
public readonly record struct FloorPiece(Vector2I Offset, int Shape);

/// <summary>The geometry of the patterned floors: which pixels of the 32 x 32 floor tile belong to which block, so what is laid over a room follows the blocks of its floor. The boards of a diagonal floor are laid for each room instead, in the lengths of <see cref="DiagonalLengths"/>.</summary>
public static class FloorPatterns
{
    private static readonly Dictionary<FloorPattern, (FloorPieceShape[] Shapes, FloorPiece[] Pieces)> cache = [];

    private static readonly object gate = new();

    /// <summary>Gets the lengths a diagonal board comes in, counted along it, where two make one pixel across and one down.</summary>
    public static IReadOnlyList<int> DiagonalLengths { get; } = [.. Enumerable.Range(4, 13).Select(i => i * 8)];

    /// <summary>Returns whether the blocks of a pattern are wood.</summary>
    public static bool IsWood(FloorPattern pattern)
        => pattern is FloorPattern.Herringbone or FloorPattern.Chevron or FloorPattern.Diagonal;

    /// <summary>Returns the block of a herringbone floor under a pixel: its top left, whether it lies across, and the pixel within it.</summary>
    public static (Vector2I Corner, bool Across, int X, int Y) Herringbone(int x, int y)
    {
        int u = Floor(x, 4);
        int v = Floor(y, 4);
        int step = Mod(u - v, 4);
        if (step < 2)
        {
            Vector2I corner = new((u - step) * 4, v * 4);
            return (corner, true, x - corner.X, y - corner.Y);
        }

        Vector2I top = new(u * 4, (step == 3 ? v : v - 1) * 4);
        return (top, false, x - top.X, y - top.Y);
    }

    /// <summary>Returns the block shapes of a pattern.</summary>
    public static IReadOnlyList<FloorPieceShape> Shapes(FloorPattern pattern)
        => Of(pattern).Shapes;

    /// <summary>Returns the blocks of one tile of a pattern, each once, by the first pixel of it that is in the tile. A diagonal floor has none.</summary>
    public static IReadOnlyList<FloorPiece> Pieces(FloorPattern pattern)
        => Of(pattern).Pieces;

    private static (FloorPieceShape[] Shapes, FloorPiece[] Pieces) Of(FloorPattern pattern)
    {
        lock (gate)
        {
            if (!cache.TryGetValue(pattern, out (FloorPieceShape[] Shapes, FloorPiece[] Pieces) built))
            {
                built = pattern == FloorPattern.Diagonal ? ([.. DiagonalLengths.Select(Board)], []) : Build(pattern);
                cache[pattern] = built;
            }

            return built;
        }
    }

    private static int Mod(int value, int size)
        => ((value % size) + size) % size;

    private static int Floor(int value, int size)
        => (value - Mod(value, size)) / size;

    // Which block a pixel belongs to, if any, and whether it is on its face.
    private static ((int A, int B)? Block, bool Face) Owner(FloorPattern pattern, int x, int y)
    {
        switch (pattern)
        {
            case FloorPattern.Herringbone:
                {
                    (Vector2I corner, bool across, _, _) = Herringbone(x, y);
                    return ((corner.X, corner.Y), true);
                }

            case FloorPattern.Chevron:
                return ((Floor(x, 8), Floor(y + Math.Abs(Mod(x, 16) - 8), 4)), true);
            case FloorPattern.Hexagon:
                {
                    float best = float.MaxValue;
                    float second = float.MaxValue;
                    (int, int) cell = (0, 0);
                    int near = Floor(y, 8);
                    for (int row = near - 2; row <= near + 3; row++)
                    {
                        int column = Floor(x, 16);
                        for (int col = column - 2; col <= column + 2; col++)
                        {
                            float dx = x - ((col * 16f) + (Mod(row, 2) * 8f));
                            float dy = (y - (row * 8f)) * 1.73f;
                            float d = MathF.Sqrt((dx * dx) + (dy * dy));
                            if (d < best)
                            {
                                second = best;
                                best = d;
                                cell = (col, row);
                            }
                            else if (d < second)
                            {
                                second = d;
                            }
                        }
                    }

                    return (cell, second - best >= 1.6f);
                }

            case FloorPattern.Diamond:
                return ((Floor(x + y, 8), Floor(x - y, 8)), Mod(x + y, 8) != 0 && Mod(x - y, 8) != 0);
            case FloorPattern.Octagon:
                {
                    int ox = Floor(x, 16);
                    int oy = Floor(y, 16);
                    int dx = Math.Abs(x - ((ox * 16) + 8));
                    int dy = Math.Abs(y - ((oy * 16) + 8));
                    return (dx <= 7 && dy <= 7 && dx + dy <= 10 ? (ox, oy) : null, true);
                }

            case FloorPattern.Paver:
                {
                    int row = Floor(y, 4);
                    int along = x - (Mod(row, 2) * 8);
                    return (Mod(y, 4) < 3 && Mod(along, 16) < 15 ? (Floor(along, 16), row) : null, true);
                }

            default:
                return (null, false);
        }
    }

    private static (FloorPieceShape[] Shapes, FloorPiece[] Pieces) Build(FloorPattern pattern)
    {
        // A window of three tiles holds every block that starts in the middle one whole.
        Dictionary<(int, int), List<(int X, int Y, bool Face)>> blocks = [];
        List<(int, int)> order = [];
        for (int y = -32; y < 64; y++)
        {
            for (int x = -32; x < 64; x++)
            {
                ((int A, int B)? block, bool face) = Owner(pattern, x, y);
                if (block is not (int, int) key)
                {
                    continue;
                }

                if (!blocks.TryGetValue(key, out List<(int X, int Y, bool Face)>? pixels))
                {
                    pixels = [];
                    blocks[key] = pixels;
                    order.Add(key);
                }

                pixels.Add((x, y, face));
            }
        }

        List<FloorPieceShape> shapes = [];
        List<FloorPiece> pieces = [];
        Dictionary<string, int> known = [];
        foreach ((int, int) key in order)
        {
            List<(int X, int Y, bool Face)> pixels = blocks[key];
            if (pixels[0].X is < 0 or >= 32 || pixels[0].Y is < 0 or >= 32)
            {
                continue;
            }

            int left = pixels.Min(p => p.X);
            int top = pixels.Min(p => p.Y);
            int width = pixels.Max(p => p.X) - left + 1;
            int height = pixels.Max(p => p.Y) - top + 1;
            bool[] mask = new bool[width * height];
            bool[] faces = new bool[width * height];
            foreach ((int x, int y, bool face) in pixels)
            {
                mask[((y - top) * width) + x - left] = true;
                faces[((y - top) * width) + x - left] = face;
            }

            string look = $"{width}:{string.Concat(mask.Select((m, i) => m ? (faces[i] ? '2' : '1') : '0'))}";
            if (!known.TryGetValue(look, out int shape))
            {
                shape = shapes.Count;
                known[look] = shape;
                shapes.Add(new FloorPieceShape(width, height, mask, faces));
            }

            pieces.Add(new FloorPiece(new Vector2I(left, top), shape));
        }

        return ([.. shapes], [.. pieces]);
    }

    // A board running down and to the left, four pixels wide along each row.
    private static FloorPieceShape Board(int length)
    {
        int half = length / 2;
        int size = half + 2;
        bool[] mask = new bool[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                mask[(y * size) + x] = x + y >= half && x + y < half + 4 && x - y >= -half && x - y < half;
            }
        }

        return new FloorPieceShape(size, size, mask, mask);
    }
}
