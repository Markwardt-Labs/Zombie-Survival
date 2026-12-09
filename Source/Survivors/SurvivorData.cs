namespace Markwardt.ZombieSurvival;

/// <summary>The part of the survivors that is saved and sent to other players.</summary>
public sealed record SurvivorData
{
    public List<SurvivorMember> Members { get; init; } = [];

    /// <summary>Gets every encounter ever recruited, including those who left, so none of them reappears.</summary>
    public List<int> Recruited { get; init; } = [];

    /// <summary>Gets every waiting survivor that died, so none of them reappears or can be recruited.</summary>
    public List<int> Lost { get; init; } = [];

    /// <summary>Gets the keys (<see cref="NpcKeys.Of"/>) of every other person who died: recruits, the people of places, traders, strangers and the people of encounters. Only ever added to, so older saves load with none.</summary>
    public List<int> Fallen { get; init; } = [];
}
