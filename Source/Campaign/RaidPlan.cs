namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of base raids: how often they come, how big they are and how a defense holds against them.</summary>
public static class RaidPlan
{
    public static readonly float Warning = 20f;

    /// <summary>The seconds of warning with a sentry bell on the roof.</summary>
    public static readonly float BellWarning = 30f;

    /// <summary>The seconds of warning a lookout post adds, since the guards see the raiders earlier.</summary>
    public static readonly float LookoutSeconds = 5f;

    /// <summary>Returns the seconds of warning a base gets before a raid.</summary>
    public static float WarningFor(bool sentryBell, bool lookout = false)
        => (sentryBell ? BellWarning : Warning) + (lookout ? LookoutSeconds : 0f);

    public static readonly float Duration = 100f;

    public static readonly float DefenseTick = 6f;

    /// <summary>Returns the seconds between raids; every point of threat shortens it, down to a floor.</summary>
    public static float Interval(int threat)
        => Math.Max(300f, 720f - (25f * threat));

    /// <summary>Returns the number of raiders, more for every player past the first (<see cref="CoopRules"/>) with the cap of 36 scaled the same way. A base with no threat is never raided.</summary>
    public static int Count(int threat, int group, int players = 1)
        => threat <= 0 ? 0 : Math.Min(CoopRules.ScaleCap(36, players), ZombieRoster.Scale(4 + (2 * threat), group, 36, District.Suburbs, players));

    /// <summary>Returns how many raiders the defenders put down in one tick. Guards help even while the players fight, at half strength.</summary>
    public static int Kills(int defense, bool playersPresent)
    {
        int strength = playersPresent ? defense / 2 : defense;
        return strength <= 0 ? 0 : (strength + 2) / 3;
    }

    /// <summary>Returns how many raiders the defenders put down in one tick against a type of raid.</summary>
    public static int Kills(int defense, bool playersPresent, RaidType type)
        => RaidTypeRules.Kills(Kills(defense, playersPresent), type);

    /// <summary>Returns the number of raiders of a type, from the base formula.</summary>
    public static int Count(int threat, int group, int players, RaidType type)
        => RaidTypeRules.Count(type, Count(threat, group, players));

    /// <summary>Returns the share of the storage lost when raiders are left alive and nobody was there to fight them.</summary>
    public static float LossShare(int remaining, int total)
        => total <= 0 || remaining <= 0 ? 0f : Math.Clamp(0.08f + (0.22f * remaining / total), 0f, 0.3f);
}
