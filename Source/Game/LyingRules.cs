namespace Markwardt.ZombieSurvival;

/// <summary>Keeps a body that has gone down from lying into a wall or a piece of furniture: it is drawn a little to the side, by what the zone itself says is solid, so every machine draws it alike. Only the picture moves.</summary>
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
