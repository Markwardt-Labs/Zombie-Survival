namespace Markwardt.ZombieSurvival;

/// <summary>What a chasing zombie can tell about the one it is after, for judging whether to give up.</summary>
/// <param name="Close">Whether the target is near and in sight.</param>
/// <param name="LineOfSight">Whether nothing stands between the zombie and the target, which is never true across zones.</param>
/// <param name="BeyondReach">Whether the target is too far for the zombie to notice it on its own.</param>
public readonly record struct PursuitSituation(bool Close, bool LineOfSight, bool BeyondReach);
