namespace Markwardt.ZombieSurvival;

/// <summary>Finds where the belonging of a person stands: just beside and a little behind them, clear of the furniture, the same on every machine.</summary>
public static class BelongingSpot
{
    private static readonly Vector2[] offsets = [new(19f, -3f), new(-19f, -3f), new(27f, -2f), new(-27f, -2f), new(17f, 4f), new(-17f, 4f), new(23f, -9f), new(-23f, -9f)];

    /// <summary>Returns the foot of the belonging of someone who stands at a post. The side the id picks is tried first.</summary>
    public static Vector2 Find(ZoneInfo zone, Vector2 post, int id)
    {
        float side = id % 2 == 0 ? 1f : -1f;
        Vector2 best = post + new Vector2(side * 14f, -2f);
        int fewest = int.MaxValue;
        foreach (Vector2 offset in offsets)
        {
            Vector2 spot = post + new Vector2(offset.X * side, offset.Y);
            if (!zone.CanStand(spot))
            {
                continue;
            }

            int crowd = Crowding(zone, spot);
            if (crowd == 0)
            {
                return spot;
            }

            if (crowd < fewest)
            {
                best = spot;
                fewest = crowd;
            }
        }

        return best;
    }

    /// <summary>Returns how many pieces of furniture or street scenery stand on or just in front of a spot.</summary>
    public static int Crowding(ZoneInfo zone, Vector2 spot)
        => zone.Props.Count(p => Covers(spot, p.X, p.FootY, p.Def.Width)) + zone.StreetProps.Count(p => Covers(spot, p.Position.X, p.Position.Y, StreetPropCatalog.Get(p.Id).FootWidth));

    private static bool Covers(Vector2 spot, float x, float footY, float width)
        => Math.Abs(spot.X - x) < (width / 2f) + 7f && footY > spot.Y - 5f && footY < spot.Y + 14f;
}
