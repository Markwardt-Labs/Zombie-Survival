namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a companion dog learns from the skills of its owner. There is nothing to teach and nothing to show: the dog sits at a stash from further away, barks at the dead that lie still and a hungry dog does neither.</summary>
public static class DogTricks
{
    /// <summary>The scavenging level at which the dog's nose is at its keenest.</summary>
    public static readonly int KeenLevel = 10;

    /// <summary>The farthest a dog's nose reaches with a scavenging owner.</summary>
    public static readonly float MaxSniffRadius = 150f;

    /// <summary>The stealth level from which the dog tells the owner of a lurker lying still.</summary>
    public static readonly int WarnLevel = 3;

    /// <summary>The most a dog's bark reaches with a stealthy owner.</summary>
    public static readonly float MaxBarkRadius = 360f;

    /// <summary>Returns how far a dog catches the scent of an unfound stash or an unsearched container: 90 pixels, and 6 more for each scavenging level of its owner, at most <see cref="MaxSniffRadius"/>.</summary>
    public static float SniffRadius(int scavenging, float run = 1f)
        => Math.Min(MaxSniffRadius, DogRules.SniffRadius + (6f * Math.Clamp(scavenging, 0, KeenLevel))) * run;

    /// <summary>Returns how far a dog barks at the dead: 260 pixels, and 10 more for each stealth level, at most <see cref="MaxBarkRadius"/>.</summary>
    public static float BarkRadius(int stealth)
        => Math.Min(MaxBarkRadius, DogRules.BarkRadius + (10f * Math.Clamp(stealth, 0, 10)));

    /// <summary>Returns whether a dog tells its owner of a zombie playing dead.</summary>
    public static bool WarnsOfLurkers(int stealth)
        => stealth >= WarnLevel;

    /// <summary>Returns how close a lurker lying still has to be for the dog to tell: 120 pixels and 12 more for each stealth level.</summary>
    public static float LurkerWarnRadius(int stealth)
        => 120f + (12f * Math.Clamp(stealth, 0, 10));

    /// <summary>Returns the name of the trick a skill level opens, for the journal and the tests, or null when it opens none.</summary>
    public static string? TrickAt(SkillKind skill, int level)
        => skill switch
        {
            SkillKind.Scavenging when level >= 1 => "scent",
            SkillKind.Stealth when level >= WarnLevel => "warn",
            SkillKind.Stealth when level >= 1 => "alert",
            _ => null,
        };
}
