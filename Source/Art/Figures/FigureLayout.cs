namespace Markwardt.ZombieSurvival;

/// <summary>Solved joint positions of one pose.</summary>
internal readonly record struct FigureLayout(
    Vector2 Hip,
    Vector2 Shoulder,
    Vector2 ChestTop,
    Vector2 Head,
    Vector2 KneeN,
    Vector2 AnkleN,
    Vector2 KneeF,
    Vector2 AnkleF,
    Vector2 ElbowN,
    Vector2 HandN,
    Vector2 ElbowF,
    Vector2 HandF,
    Vector2 Grip,
    float WeaponAngle);
