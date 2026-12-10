namespace Markwardt.ZombieSurvival;

/// <summary>Chooses where along a front the goods of a place stand, so that what is drawn in front of them does not hide them. It works on the picture only: the front is a band as high as the goods, marked with what covers or muddles each pixel, and only the drawing moves, so nothing a save counts changes.</summary>
public sealed class HomeGoodsSpot
{
    private readonly int width;

    private readonly int height;

    private readonly int top;

    private readonly float[] weights;

    /// <summary>Starts a clear band of a front: <paramref name="top"/> is the row of the front picture the goods start at.</summary>
    public HomeGoodsSpot(int width, int top, int height)
    {
        this.width = width;
        this.top = top;
        this.height = height;
        weights = new float[width * height];
    }

    /// <summary>Gets the cost of a pixel of something that hides the goods.</summary>
    public static float Hidden { get; } = 10f;

    /// <summary>Gets the cost of a pixel over the door.</summary>
    public static float Doorway { get; } = 30f;

    /// <summary>Gets the cost of a pixel that only stands close below, such as a pallet at the foot of the goods.</summary>
    public static float Crowded { get; } = 2f;

    /// <summary>Gets the cost of a pixel over boards, where brown goods read worse than on bare wall.</summary>
    public static float Boards { get; } = 0.15f;

    /// <summary>Marks a rectangle of the front picture.</summary>
    public void Block(Rect2I area, float weight)
    {
        for (int y = Math.Max(0, area.Position.Y - top); y < Math.Min(height, area.End.Y - top); y++)
        {
            for (int x = Math.Max(0, area.Position.X); x < Math.Min(width, area.End.X); x++)
            {
                Mark(x, y, weight);
            }
        }
    }

    /// <summary>Marks the solid pixels of a picture standing with its top left corner at a spot of the front picture.</summary>
    public void Block(Image art, Vector2I at, bool flip, float weight)
    {
        for (int y = Math.Max(0, top - at.Y); y < Math.Min(art.GetHeight(), top + height - at.Y); y++)
        {
            for (int x = Math.Max(0, -at.X); x < Math.Min(art.GetWidth(), width - at.X); x++)
            {
                if (art.GetPixel(flip ? art.GetWidth() - 1 - x : x, y).A > 0.5f)
                {
                    Mark(at.X + x, at.Y + y - top, weight);
                }
            }
        }
    }

    /// <summary>Gets what a hung shelf costs against standing the goods on the ground, before its height: about five hidden pixels.</summary>
    public static float Hung { get; } = 50f;

    /// <summary>Returns how high goods are best set and where along the front: on the ground when that leaves them clear, else on a shelf hung above what stands before them.</summary>
    public static (int At, int Lift) Place(IReadOnlyList<int> lifts, Func<int, HomeGoodsSpot> spotAt, Image goods, int preferred)
    {
        (int At, int Lift) best = (preferred, 0);
        float bestCost = float.MaxValue;
        foreach (int lift in lifts)
        {
            (int at, float cost) = spotAt(lift).Search(goods, preferred);
            cost += lift == 0 ? 0f : Hung + lift;
            if (cost < bestCost)
            {
                bestCost = cost;
                best = (at, lift);
            }
        }

        return best;
    }

    /// <summary>Returns the left edge at which the goods are least covered, nearest the preferred one; a pixel of distance costs one.</summary>
    public int Find(Image goods, int preferred)
        => Search(goods, preferred).At;

    /// <summary>Returns the left edge <see cref="Find"/> chooses and what it costs.</summary>
    public (int At, float Cost) Search(Image goods, int preferred)
    {
        List<Vector2I> solid = [];
        for (int y = 0; y < Math.Min(height, goods.GetHeight()); y++)
        {
            for (int x = 0; x < goods.GetWidth(); x++)
            {
                if (goods.GetPixel(x, y).A > 0.9f)
                {
                    solid.Add(new Vector2I(x, y));
                }
            }
        }

        int last = width - goods.GetWidth() - 1;
        int best = Math.Clamp(preferred, 0, Math.Max(0, width - goods.GetWidth()));
        float bestCost = float.MaxValue;
        for (int at = 1; at <= last; at++)
        {
            float cost = Math.Abs(at - preferred);
            for (int i = 0; i < solid.Count && cost < bestCost; i++)
            {
                cost += weights[(solid[i].Y * width) + at + solid[i].X];
            }

            if (cost < bestCost)
            {
                bestCost = cost;
                best = at;
            }
        }

        if (bestCost == float.MaxValue)
        {
            bestCost = Math.Abs(best - preferred);
            foreach (Vector2I pixel in solid.Where(p => best + p.X < width))
            {
                bestCost += weights[(pixel.Y * width) + best + pixel.X];
            }
        }

        return (best, bestCost);
    }

    private void Mark(int x, int y, float weight)
    {
        int index = (y * width) + x;
        weights[index] = Math.Max(weights[index], weight);
    }
}
