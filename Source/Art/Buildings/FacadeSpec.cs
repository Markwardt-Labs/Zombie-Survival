namespace Markwardt.ZombieSurvival;

/// <summary>Describes one building facade to paint.</summary>
public sealed record FacadeSpec
{
    /// <summary>Gets the kind of building.</summary>
    public BuildingKind Kind { get; init; }

    /// <summary>Gets the seed every variation derives from.</summary>
    public int Seed { get; init; }

    /// <summary>Gets the requested width in pixels, clamped into the range of the kind.</summary>
    public int Width { get; init; }

    /// <summary>Gets the damage level from 0 (tidy) to 3 (heavily damaged).</summary>
    public int Ruin { get; init; }

    /// <summary>Gets a fixed name for the sign, or null to make one up from the seed.</summary>
    public string? Name { get; init; }
}
