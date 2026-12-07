namespace Markwardt.ZombieSurvival;

/// <summary>How the size of a building changes the number of zombies in it, so that big floors are not emptier per area than the small ones were.</summary>
public static class InfestationRules
{
    /// <summary>The total floor area of a building that holds the plain count of zombies.</summary>
    public static readonly float ReferenceArea = 700000f;

    /// <summary>The most a plain count is multiplied by.</summary>
    public static readonly float MaxCrowd = 1.8f;

    /// <summary>Returns the factor a building's plain zombie count is multiplied by: one for a small building, growing with the square root of the floor area of all its floors.</summary>
    public static float Crowd(IEnumerable<ZoneInfo> rooms)
        => Math.Clamp(MathF.Sqrt(rooms.Sum(r => r.Width * r.Height) / ReferenceArea), 1f, MaxCrowd);

    /// <summary>Returns the plain zombie count of a building multiplied by its crowd factor, rounded.</summary>
    public static int Scaled(int count, IEnumerable<ZoneInfo> rooms)
        => (int)MathF.Round(count * Crowd(rooms));

    /// <summary>Returns how many zombies a horde in a building holds before the group and district scale it: one for every 38 by 340 px of floor, between 11 and 20.</summary>
    public static int HordeCount(IEnumerable<ZoneInfo> rooms)
        => Math.Clamp((int)(rooms.Sum(r => r.Width * r.Height) / 12920f), 11, 20);
}
