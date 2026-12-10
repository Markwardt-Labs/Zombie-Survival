namespace Markwardt.ZombieSurvival;

/// <summary>A puddle of fuel on the road with the can it leaked from.</summary>
public sealed record FuelSpill
{
    public required int Id { get; init; }

    public required int Zone { get; init; }

    /// <summary>Gets the middle of the puddle.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets half the width of the puddle.</summary>
    public required float Radius { get; init; }

    /// <summary>Gets where the tipped can lies, at one end of the puddle.</summary>
    public required Vector2 Can { get; init; }

    /// <summary>Gets the number its look is drawn from.</summary>
    public required int Seed { get; init; }
}
