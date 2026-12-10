namespace Markwardt.ZombieSurvival;

/// <summary>Deals the looks of the street pieces of <see cref="RepeatStreetArt"/> in turn from left to right, so neighbors are never alike. It is a draw time choice from what the street already holds, so generation, saves and colliders are unchanged and every peer sees the same.</summary>
public static class StreetLooks
{
    /// <summary>Returns the number that picks the look of a placed street prop; pass it wherever the prop's seed picks one. Props without further designs keep their own seed.</summary>
    public static int Seed(IReadOnlyList<StreetProp> props, int index)
    {
        StreetProp prop = props[index];
        if (!RepeatStreetArt.Has(prop.Id))
        {
            return prop.Seed;
        }

        int first = index;
        int before = 0;
        for (int i = 0; i < props.Count; i++)
        {
            StreetProp other = props[i];
            if (other.Id != prop.Id)
            {
                continue;
            }

            first = Math.Min(first, i);
            if (other.Position.X < prop.Position.X || (other.Position.X == prop.Position.X && i < index))
            {
                before++;
            }
        }

        return (int)(((long)props[first].Seed + before) % RepeatStreetArt.Looks(prop.Id));
    }
}
