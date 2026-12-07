namespace Markwardt.ZombieSurvival;

/// <summary>What a hostile survivor is doing; numbers match the network form.</summary>
public enum HostileState : byte
{
    Idle = 0,
    Chase = 1,
    Attack = 2,
    Hurt = 3,
    Flee = 4,
    Dead = 5,
}
