namespace Markwardt.ZombieSurvival;

/// <summary>The part of the survivors that is saved and sent to other players.</summary>
public sealed record SurvivorData
{
    public List<SurvivorMember> Members { get; init; } = [];

    /// <summary>Gets every encounter ever recruited, including those who left, so none of them reappears.</summary>
    public List<int> Recruited { get; init; } = [];

    /// <summary>Gets every waiting survivor that died, so none of them reappears or can be recruited.</summary>
    public List<int> Lost { get; init; } = [];
}
