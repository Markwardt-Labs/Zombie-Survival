namespace Markwardt.ZombieSurvival;

/// <summary>Description of one outdoor prop: its sprite size and the ground it blocks.</summary>
public sealed record StreetPropDef
{
    public required string Id { get; init; }

    public required int Width { get; init; }

    public required int Height { get; init; }

    public required int FootWidth { get; init; }

    public required int FootDepth { get; init; }

    public bool Blocks { get; init; } = true;

    /// <summary>Gets where on a street the prop may stand.</summary>
    public StreetPlacement Placement { get; init; } = StreetPlacement.Sidewalk;
}
