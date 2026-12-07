namespace Markwardt.ZombieSurvival;

/// <summary>What a zombie is doing; numbers match the network form.</summary>
public enum ZombieState : byte
{
    Wander = 0,
    Chase = 1,
    Attack = 2,
    Hurt = 3,
    Dead = 4,
    Dormant = 5,
    Rising = 6,
}
