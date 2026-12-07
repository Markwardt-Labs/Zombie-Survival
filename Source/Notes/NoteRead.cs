namespace Markwardt.ZombieSurvival;

/// <summary>A note a player has read. A map note remembers the building it pointed at.</summary>
public sealed record NoteRead
{
    public int Note { get; init; }

    /// <summary>Gets the building a map note pointed at, or minus one.</summary>
    public int Building { get; init; } = -1;
}
