namespace Markwardt.ZombieSurvival;

/// <summary>Something thrown that is still in the air on the host and goes off when it lands.</summary>
public sealed class PendingThrow
{
    public required int Zone { get; init; }

    public required Vector2 Landing { get; init; }

    /// <summary>Gets what was thrown, a <see cref="GadgetRules"/> throw kind.</summary>
    public required int Kind { get; init; }

    /// <summary>Gets who threw it.</summary>
    public int Peer { get; init; } = -1;

    /// <summary>Gets or sets the seconds until it lands.</summary>
    public float Left { get; set; }
}
