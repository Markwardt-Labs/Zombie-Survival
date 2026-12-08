namespace Markwardt.ZombieSurvival;

/// <summary>The pure part of a dog's nose: which unfound stash or unsearched container, if any, a dog stops at.</summary>
public static class DogSniff
{
    /// <summary>The distance from the owner beyond which a sitting dog gets up and follows again.</summary>
    public static readonly float LoseInterest = 220f;

    /// <summary>Returns the nearest of the spots within the sniffing radius of the dog, or null.</summary>
    public static Vector2? Nearest(Vector2 dog, IEnumerable<Vector2> spots, float radius = -1f)
    {
        Vector2? best = null;
        float bestDistance = radius < 0f ? DogRules.SniffRadius : radius;
        foreach (Vector2 spot in spots)
        {
            float distance = dog.DistanceTo(spot);
            if (distance <= bestDistance)
            {
                best = spot;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>Returns whether a dog keeps sitting at a spot: it does while the owner is still around.</summary>
    public static bool Keeps(Vector2 owner, Vector2 spot)
        => owner.DistanceTo(spot) <= LoseInterest;
}
