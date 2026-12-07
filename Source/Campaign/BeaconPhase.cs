namespace Markwardt.ZombieSurvival;

/// <summary>Where the alarm beacon and the final raid stand.</summary>
public enum BeaconPhase
{
    /// <summary>Not activated yet.</summary>
    Idle,

    /// <summary>The beacon is sounding and the city's zombies are coming.</summary>
    Raid,

    /// <summary>The final raid was survived; hordes are over for good.</summary>
    Won,
}
