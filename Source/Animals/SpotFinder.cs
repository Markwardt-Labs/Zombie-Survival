namespace Markwardt.ZombieSurvival;

/// <summary>Finds free ground in a street for things the animals and foraging systems add on top of the ordinary props: clear of gates, containers, props and each other.</summary>
public static class SpotFinder
{
    /// <summary>The distance from an alley, door or gate that stays clear.</summary>
    public static readonly float GateClearance = 100f;

    /// <summary>Finds a spot in a street zone, or null. <paramref name="halfWidth"/> is half the width of what stands there and <paramref name="taken"/> are spots already used. Who asks many times of one zone uses a <see cref="SpotField"/>.</summary>
    public static Vector2? Find(ZoneInfo zone, SeededRandom random, float halfWidth, float yMin, float yMax, IEnumerable<Vector2> taken, float spacing, float margin = 200f, float gateClearance = 100f)
        => new SpotField(zone).Find(random, halfWidth, yMin, yMax, [.. taken], spacing, margin, gateClearance);
}
