namespace Markwardt.ZombieSurvival;

/// <summary>The saved and synced part of the world events: the timed event that is running and the wait for the next one.</summary>
public sealed record WorldEventData
{
    public string Active { get; init; } = string.Empty;

    public float Left { get; init; }

    public float Cooldown { get; init; } = WorldEventPlan.FirstDelay;
}
