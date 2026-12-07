namespace Markwardt.ZombieSurvival;

/// <summary>A piece of furniture placed inside a building.</summary>
public sealed record PlacedProp
{
    public required PropDef Def { get; init; }

    public required int Index { get; init; }

    public required float X { get; init; }

    public required float FootY { get; init; }

    public required int Seed { get; init; }

    public bool Flip { get; init; }

    public int ContainerId { get; init; } = -1;

    public int Special { get; init; }

    public Vector2 UsePoint => new(X, Math.Min(FootY + 12, InteriorLayout.FloorTop + InteriorLayout.FloorDepth - 6));
}
