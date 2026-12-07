namespace Markwardt.ZombieSurvival;

/// <summary>What happened at one round of meals.</summary>
public sealed record MealResult
{
    /// <summary>Gets the food taken from the stash by item id.</summary>
    public Dictionary<string, int> Eaten { get; init; } = [];

    /// <summary>Gets the survivors who got no meal and are still here.</summary>
    public List<SurvivorMember> Hungry { get; init; } = [];

    /// <summary>Gets the survivors who missed their meal because the water was foul and are still here.</summary>
    public List<SurvivorMember> Sick { get; init; } = [];

    /// <summary>Gets the survivors who left after too many missed meals.</summary>
    public List<SurvivorMember> Left { get; init; } = [];
}
