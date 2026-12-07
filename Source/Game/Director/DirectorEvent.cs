namespace Markwardt.ZombieSurvival;

/// <summary>What the director asks the world to do.</summary>
public enum DirectorEventKind
{
    SpawnSkirmish,
    Scream,
    SpawnHorde,
    HordeEnded,
    PhaseChanged,
}

/// <summary>One request from the director.</summary>
public sealed record DirectorEvent(DirectorEventKind Kind, int Count = 0);
