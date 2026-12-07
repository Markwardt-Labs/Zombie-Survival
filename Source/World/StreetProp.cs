namespace Markwardt.ZombieSurvival;

/// <summary>One placed outdoor prop.</summary>
public sealed record StreetProp
{
    public required string Id { get; init; }

    public required Vector2 Position { get; init; }

    public required int Seed { get; init; }

    public bool Flip { get; init; }
}
