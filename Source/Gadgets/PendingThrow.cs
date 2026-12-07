namespace Markwardt.ZombieSurvival;

/// <summary>Something thrown that is still in the air on the host and goes off when it lands.</summary>
public sealed class PendingThrow
{
    public required int Zone { get; init; }

    public required Vector2 Landing { get; init; }

    public required bool Flare { get; init; }

    /// <summary>Gets or sets the seconds until it lands.</summary>
    public float Left { get; set; }
}
