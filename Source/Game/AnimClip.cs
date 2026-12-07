namespace Markwardt.ZombieSurvival;

/// <summary>Which animation of a figure is playing; numbers match the network form.</summary>
public enum AnimClip : byte
{
    Idle = 0,
    Walk = 1,
    Attack = 2,
    Hurt = 3,
    Die = 4,
    Rise = 5,
    Run = 6,
}
