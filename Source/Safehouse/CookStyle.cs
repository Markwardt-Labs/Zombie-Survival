namespace Markwardt.ZombieSurvival;

/// <summary>How a food is cooked over a campfire, which also decides how it is drawn and how long it takes.</summary>
public enum CookStyle
{
    /// <summary>Skewered on the stick over the flames.</summary>
    Spit,

    /// <summary>Laid in the hot ash at the front of the pit.</summary>
    Embers,

    /// <summary>Simmered in a cooking pot hung over the middle of the fire.</summary>
    Pot,
}
