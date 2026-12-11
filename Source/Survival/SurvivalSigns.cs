namespace Markwardt.ZombieSurvival;

/// <summary>What the body of a survivor is telling them now.</summary>
[Flags]
public enum SurvivalSigns
{
    /// <summary>Nothing is wrong.</summary>
    None = 0,

    /// <summary>Food is running low.</summary>
    Hungry = 1 << 0,

    /// <summary>There is nothing left in the stomach.</summary>
    Starving = 1 << 1,

    /// <summary>Water is running low.</summary>
    Thirsty = 1 << 2,

    /// <summary>The body is dried out.</summary>
    Parched = 1 << 3,

    /// <summary>It is long since the last rest.</summary>
    Tired = 1 << 4,

    /// <summary>The survivor can hardly stand.</summary>
    Exhausted = 1 << 5,

    /// <summary>Chilled.</summary>
    Cold = 1 << 6,

    /// <summary>Dangerously cold.</summary>
    Freezing = 1 << 7,

    /// <summary>Too warm.</summary>
    Hot = 1 << 8,

    /// <summary>Dangerously hot.</summary>
    Overheating = 1 << 9,

    /// <summary>The clothes are soaked.</summary>
    Wet = 1 << 10,

    /// <summary>A fever from a bad chill.</summary>
    Fever = 1 << 11,

    /// <summary>A wound that was left open has turned bad.</summary>
    Festering = 1 << 12,
}
