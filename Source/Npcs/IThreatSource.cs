namespace Markwardt.ZombieSurvival;

/// <summary>Something a person has to fight or run from: a zombie, as far as <see cref="NpcBody"/> is concerned.</summary>
public interface IThreatSource
{
    /// <summary>Gets where the threat stands.</summary>
    Vector2 Position { get; }

    /// <summary>Gets how dangerous it is (<see cref="SurvivorDefenseRules.ThreatOf"/>).</summary>
    float Threat { get; }

    /// <summary>Gets whether it is awake and in the open, so it counts as a threat and can be hit.</summary>
    bool Present { get; }
}
