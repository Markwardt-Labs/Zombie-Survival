namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the days after the beacon is won: the hordes are over, but the dead of the streets still come for the base now and then, in smaller and rarer raids, so the defenses and the garrison keep their meaning in the sandbox.</summary>
public static class AftermathRules
{
    /// <summary>The factor on the seconds between raids after the beacon.</summary>
    public static readonly float IntervalFactor = 1.6f;

    /// <summary>The factor on the size of a raid after the beacon.</summary>
    public static readonly float SizeFactor = 0.6f;

    /// <summary>The seconds before an aftermath raid in which smoke rises over the streets where the dead gather.</summary>
    public static readonly float SmokeLead = 90f;

    /// <summary>Returns whether smoke shows on the horizon: after the beacon is won, while no raid is on and one is at most <see cref="SmokeLead"/> seconds away.</summary>
    public static bool SmokeOn(BeaconPhase phase, bool raidActive, float secondsToRaid)
        => phase == BeaconPhase.Won && !raidActive && secondsToRaid > 0f && secondsToRaid <= SmokeLead;

    /// <summary>Returns whether raids come in a phase of the beacon: before it and after it, but not while the final raid itself is on.</summary>
    public static bool RaidsComeIn(BeaconPhase phase)
        => phase != BeaconPhase.Raid;

    /// <summary>Returns the seconds between raids in a phase of the beacon.</summary>
    public static float RaidInterval(float seconds, BeaconPhase phase)
        => phase == BeaconPhase.Won ? seconds * IntervalFactor : seconds;

    /// <summary>Returns the number of raiders in a phase of the beacon, at least one when there was any.</summary>
    public static int Raiders(int count, BeaconPhase phase)
        => phase == BeaconPhase.Won && count > 0 ? Math.Max(1, (int)MathF.Round(count * SizeFactor)) : count;
}
