namespace Markwardt.ZombieSurvival;

/// <summary>The stage of the pacing cycle that decides how much danger the streets hold.</summary>
public enum DirectorPhase : byte
{
    Grace = 0,
    Quiet = 1,
    Skirmish = 2,
    Warning = 3,
    Horde = 4,
}
