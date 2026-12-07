namespace Markwardt.ZombieSurvival;

/// <summary>The part of the hostile survivors that is saved and sent to other players.</summary>
public sealed record HostileData
{
    /// <summary>Gets the ids of the camp members that were killed; they never come back.</summary>
    public List<int> Killed { get; init; } = [];

    /// <summary>Gets how many outposts were lost to hostile survivors so far.</summary>
    public int Lost { get; init; }
}
