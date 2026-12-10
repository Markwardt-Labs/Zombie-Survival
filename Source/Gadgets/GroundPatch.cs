namespace Markwardt.ZombieSurvival;

/// <summary>A patch of flames or smoke a thrown molotov or smoke bomb left on the ground. The host ticks it and everyone draws it.</summary>
public sealed class GroundPatch
{
    /// <summary>Gets the zone it is in.</summary>
    public required int Zone { get; init; }

    /// <summary>Gets where it is.</summary>
    public required Vector2 Position { get; init; }

    /// <summary>Gets the <see cref="GadgetRules"/> throw kind that made it.</summary>
    public required int Kind { get; init; }

    /// <summary>Gets the seconds it lasts from the start.</summary>
    public required float Seconds { get; init; }

    /// <summary>Gets or sets the seconds it still lasts.</summary>
    public float Left { get; set; }

    /// <summary>Gets or sets the seconds until its next effect.</summary>
    public float Pulse { get; set; }
}
