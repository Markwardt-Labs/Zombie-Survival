namespace Markwardt.ZombieSurvival;

/// <summary>The measured roof line of a painted facade: for every pixel column the row of the highest solid pixel, which is the surface roof items, flags and birds stand on. It is a plain byte array (one byte per column, a few hundred bytes a building), measured once on the worker thread that paints the facade.</summary>
public sealed class RoofLine
{
    /// <summary>The value stored for a column with nothing solid in it.</summary>
    public static readonly int None = 255;

    private readonly byte[] tops;

    private RoofLine(byte[] tops, int height)
    {
        this.tops = tops;
        Height = height;
    }

    /// <summary>Gets the number of columns, the width of the facade picture.</summary>
    public int Width => tops.Length;

    /// <summary>Gets the height of the facade picture, whose last row is the ground line.</summary>
    public int Height { get; }

    /// <summary>Makes a roof line from the tops of its columns, for tests and plans.</summary>
    public static RoofLine From(IReadOnlyList<int> columnTops, int height)
        => new([.. columnTops.Select(t => (byte)Math.Clamp(t, 0, None))], height);

    /// <summary>Measures the highest solid pixel of every column of a canvas.</summary>
    internal static RoofLine Measure(FacadeCanvas canvas)
    {
        byte[] tops = new byte[canvas.Width];
        for (int x = 0; x < canvas.Width; x++)
        {
            int top = None;
            for (int y = 0; y < canvas.Height; y++)
            {
                if (canvas.Solid(x, y))
                {
                    top = Math.Min(y, None - 1);
                    break;
                }
            }

            tops[x] = (byte)top;
        }

        return new RoofLine(tops, canvas.Height);
    }

    /// <summary>Returns the row of the highest solid pixel of a column, or <see cref="None"/> for an empty column or one outside the picture.</summary>
    public int TopAt(int x)
        => x >= 0 && x < tops.Length ? tops[x] : None;

    /// <summary>Returns the first column with the highest solid pixel of the whole picture (the tip of a mast), or minus one for an empty picture.</summary>
    public int HighestColumn()
    {
        int best = -1;
        for (int x = 0; x < tops.Length; x++)
        {
            if (tops[x] != None && (best < 0 || tops[x] < tops[best]))
            {
                best = x;
            }
        }

        return best;
    }

    /// <summary>Returns whether a column has anything solid in it.</summary>
    public bool Has(int x)
        => TopAt(x) != None;

    /// <summary>Returns whether every column from x0 to x1 (inclusive) is solid and the highest differs from the lowest by at most the slack. The feet row of something standing there is then the highest top, so every column is touched or embedded by at most one row.</summary>
    public bool Level(int x0, int x1, int slack, out int feet)
    {
        int low = int.MaxValue;
        int high = int.MinValue;
        for (int x = x0; x <= x1; x++)
        {
            int top = TopAt(x);
            if (top == None)
            {
                feet = 0;
                return false;
            }

            low = Math.Min(low, top);
            high = Math.Max(high, top);
        }

        feet = low;
        return x1 >= x0 && high - low <= slack;
    }

    /// <summary>Finds the position closest to a wanted left edge where something with feet on the columns from footStart to footEnd (relative to its left edge) can stand on a level stretch, searching a reach to both sides. Returns false when the building has no such place.</summary>
    public bool Find(int wanted, int footStart, int footEnd, int reach, out int left, out int feet)
    {
        for (int d = 0; d <= reach; d++)
        {
            foreach (int x in d == 0 ? new[] { wanted } : new[] { wanted - d, wanted + d })
            {
                if (x + footStart >= 2 && x + footEnd <= Width - 3 && Level(x + footStart, x + footEnd, 1, out feet))
                {
                    left = x;
                    return true;
                }
            }
        }

        left = 0;
        feet = 0;
        return false;
    }
}
