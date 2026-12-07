namespace Markwardt.ZombieSurvival;

/// <summary>What the world says about the goals of requests, read when checking whether one is done.</summary>
public sealed record RequestFacts
{
    /// <summary>Gets how many of an item the base storage holds.</summary>
    public Func<string, int> Stash { get; init; } = _ => 0;

    /// <summary>Gets whether a building has been cleared of zombies.</summary>
    public Func<int, bool> Cleared { get; init; } = _ => false;

    /// <summary>Gets whether a player is inside a building now.</summary>
    public Func<int, bool> Inside { get; init; } = _ => false;
}
