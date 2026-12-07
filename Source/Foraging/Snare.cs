namespace Markwardt.ZombieSurvival;

/// <summary>A snare lying in a street: who set it, where and since when.</summary>
public sealed class Snare
{
    public required int Id { get; init; }

    public required int Zone { get; init; }

    public required Vector2 Position { get; init; }

    /// <summary>Gets the name of the player who set it, who is the only one who can check it.</summary>
    public required string Owner { get; init; }

    /// <summary>Gets or sets the game second it was set or last emptied.</summary>
    public double SetAt { get; set; }

    /// <summary>Gets or sets how many times it was checked, which varies the roll.</summary>
    public int Checks { get; set; }
}
