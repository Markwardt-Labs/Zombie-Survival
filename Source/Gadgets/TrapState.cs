namespace Markwardt.ZombieSurvival;

/// <summary>One trap lying on the ground.</summary>
public sealed class TrapState
{
    public required int Id { get; init; }

    public required TrapKind Kind { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    /// <summary>Gets the peer that set the trap.</summary>
    public required int Owner { get; init; }

    /// <summary>Gets or sets the seconds an alarm still rings, or a tripwire waits before it can go off again.</summary>
    public float Timer { get; set; }

    /// <summary>Gets or sets whether the trap has gone off; a sprung trap cannot be picked up.</summary>
    public bool Sprung { get; set; }

    /// <summary>Gets or sets how many times something has set the cans of a tripwire clattering, counted on every machine so each shows them jump.</summary>
    public int Rattles { get; set; }
}
