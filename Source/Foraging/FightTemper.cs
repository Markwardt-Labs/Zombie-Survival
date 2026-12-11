namespace Markwardt.ZombieSurvival;

/// <summary>How one kind of catch behaves on the line.</summary>
/// <param name="RestMin">The least seconds it lies still between runs.</param>
/// <param name="RestMax">The most seconds it lies still between runs.</param>
/// <param name="RunMin">The least seconds a run lasts, zero for one that never runs.</param>
/// <param name="RunMax">The most seconds a run lasts.</param>
/// <param name="Pull">The strain a second on the line when reeling against a run.</param>
/// <param name="Take">The line a second it takes while running free.</param>
/// <param name="Reel">The line a second that comes in while reeling a resting one.</param>
/// <param name="Leaps">Whether a run starts with a leap out of the water.</param>
public sealed record FightTemper(float RestMin, float RestMax, float RunMin, float RunMax, float Pull, float Take, float Reel, bool Leaps)
{
    /// <summary>Gets whether it ever runs; a crayfish or a drowned boot only has to be dragged in.</summary>
    public bool Runs => RunMax > 0f;
}
