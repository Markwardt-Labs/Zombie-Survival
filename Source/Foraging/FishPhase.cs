namespace Markwardt.ZombieSurvival;

/// <summary>What a fishing line is doing; the numbers are the network form, so new ones are only added at the end.</summary>
public enum FishPhase : byte
{
    None,
    Waiting,
    Biting,
    Resting,
    Running,
    Leaping,
}
