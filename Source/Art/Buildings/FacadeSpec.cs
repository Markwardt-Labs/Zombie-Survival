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

    /// <summary>Gets the district the building stands in, whose words the made up name uses, or null for the general ones.</summary>
    public District? District { get; init; }

    /// <summary>Gets a number shared by all buildings of a street, which sets where in the word lists its names start.</summary>
    public int NameRotation { get; init; }

    /// <summary>Gets how many buildings of the same kind stand before this one on its street, or minus one to pick words from the seed alone. Neighbours of a kind never share a name for different slots.</summary>
    public int NameSlot { get; init; } = -1;

    /// <summary>Gets a fixed name for the sign, or null to make one up from the seed.</summary>
    public string? Name { get; init; }
}
