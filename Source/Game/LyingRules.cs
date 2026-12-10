namespace Markwardt.ZombieSurvival;

/// <summary>Keeps a body that has gone down from lying into a wall or a piece of furniture: or onto another body it is drawn a little to the side, by what the zone itself says is solid and who already lies there. Only the picture moves.</summary>
public static class LyingRules
{
    /// <summary>The farthest the picture of a body is moved sideways.</summary>
    public static readonly float MostShift = 36f;

    private static readonly float step = 2f;

    /// <summary>Returns how far sideways to draw a body whose feet are at a point and whose picture reaches from <paramref name="left"/> to <paramref name="right"/> of them: the smallest move that lies it clear, else the one that clears the most.</summary>
    public static float Shift(ZoneInfo zone, Vector2 feet, float left, float right)
    {
        float best = 0f;
        int worst = Overlap(zone, feet, left, right);
        for (float far = step; far <= MostShift && worst > 0; far += step)
        {
            foreach (float shift in new[] { far, -far })
            {
                int overlap = Overlap(zone, feet + new Vector2(shift, 0f), left, right);
                if (overlap < worst)
                {
                    (best, worst) = (shift, overlap);
                }
            }
        }

        return best;
    }

    /// <summary>The depth of ground the picture of a lying body covers, up from its feet.</summary>
    public static readonly float BodyDepth = 10f;

    // Bodies that only touch at the ends are left where they fell.
    private static readonly float brush = 60f;

    private static readonly float[] rows = [0f, -6f, 6f, -11f, 11f];

    /// <summary>Returns the ground a lying body covers.</summary>
    public static Rect2 Resting(Vector2 feet, float left, float right)
        => new(feet.X + left, feet.Y - BodyDepth, right - left, BodyDepth);

    /// <summary>Returns how far to draw a body from its feet so that it lies clear of walls and furniture and beside the bodies already down: as <see cref="Shift"/> when nobody lies there, else the nearest spot along and across the floor with the least on top of another.</summary>
    public static Vector2 Spread(ZoneInfo zone, Vector2 feet, float left, float right, IReadOnlyList<Rect2> others)
    {
        float wall = Shift(zone, feet, left, right);
        Vector2 best = new(wall, 0f);
        float most = Piled(Resting(feet + best, left, right), others);
        if (most <= brush)
        {
            return best;
        }

        float cost = (Overlap(zone, feet + best, left, right) * 1000f) + most + Math.Abs(wall);
        foreach (float across in rows)
        {
            float y = feet.Y + across;
            if (across != 0f && (y < zone.Floor.Position.Y + 2f || y > zone.Floor.End.Y - 2f))
            {
                continue;
            }

            for (float along = -MostShift; along <= MostShift; along += step * 2f)
            {
                Vector2 at = feet + new Vector2(along, across);
                float here = (Overlap(zone, at, left, right) * 1000f) + Piled(Resting(at, left, right), others) + Math.Abs(along) + (Math.Abs(across) * 2f);
                if (here < cost)
                {
                    (best, cost) = (new Vector2(along, across), here);
                }
            }
        }

        return best;
    }

    /// <summary>Returns how much ground a body shares with others, in square pixels.</summary>
    public static float Piled(Rect2 body, IReadOnlyList<Rect2> others)
        => others.Sum(o => body.Intersection(o).Area);

    /// <summary>Returns how many points along a lying body are in something solid: past an outer wall, or in the foot of a piece or a partition.</summary>
    public static int Overlap(ZoneInfo zone, Vector2 feet, float left, float right)
    {
        float low = zone.Floor.Position.X - ZoneInfo.FootInset;
        float high = zone.Floor.End.X + ZoneInfo.FootInset;
        int count = 0;

        // The ends of a picture are a hand or a boot, which may brush what is beside them.
        for (float x = feet.X + left + step; x <= feet.X + right - step; x += step)
        {
            Vector2 point = new(x, feet.Y - 1f);
            if (x < low || x > high || zone.Blockers.Any(b => b.HasPoint(point)))
            {
                count++;
            }
        }

        return count;
    }
}
