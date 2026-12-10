namespace Markwardt.ZombieSurvival;

/// <summary>Which look each piece of a floor is drawn in. Copies of one prop on a floor take the looks in turn from left to right along each row of rooms, so neighbors are never alike and no two are alike until every look has been used. It is a draw time choice from what the floor already holds, so generation, saves and colliders are unchanged and every peer sees the same.</summary>
public static class RoomLooks
{
    // The first half of these are one shape in other colors, so the other shapes are dealt between them.
    private static readonly int[] clutterOrder = [3, 0, 4, 1, 5, 2];

    private static readonly int[] crowdingOrder = [3, 0, 6, 4, 1, 7, 5, 2];

    // Where the colors barely differ only one of the original shape is dealt.
    private static readonly int[] shapeOrder = [3, 0, 4, 5];

    private static readonly int[] crowdingShapes = [3, 0, 6, 4, 7, 5];

    private static readonly HashSet<string> oneShape = ["trash_bag", "wet_floor_sign", "cactus_pot", "overturned_chair"];

    /// <summary>Returns the look of a placed piece, below <see cref="InteriorArt.Variants"/>. It can be passed wherever a prop seed picks a look.</summary>
    public static int Of(ZoneInfo floor, PlacedProp prop)
    {
        int looks = InteriorArt.Variants(prop.Def.Id);
        PlacedProp first = prop;
        int before = 0;
        int row = Row(floor, prop);
        foreach (PlacedProp other in floor.Props)
        {
            if (other.Def.Id != prop.Def.Id)
            {
                continue;
            }

            int otherRow = Row(floor, other);
            if (otherRow < row || (otherRow == row && (other.X < prop.X || (other.X == prop.X && other.Index < prop.Index))))
            {
                before++;
            }

            if (other.Index < first.Index)
            {
                first = other;
            }
        }

        bool crowding = ClutterVariety.Has(prop.Def.Id) && ClutterVariety.LooksOf(prop.Def.Id) > ClutterVariety.Looks;
        int[]? order = oneShape.Contains(prop.Def.Id) ? crowding ? crowdingShapes : shapeOrder : ClutterVariety.Has(prop.Def.Id) ? crowding ? crowdingOrder : clutterOrder : null;
        int turn = (int)(((long)first.Seed + before) % (order?.Length ?? looks));
        return order?[turn] ?? turn;
    }

    private static int Row(ZoneInfo floor, PlacedProp prop)
        => floor.SectionAt(prop.X, prop.FootY)?.Row ?? 0;
}
