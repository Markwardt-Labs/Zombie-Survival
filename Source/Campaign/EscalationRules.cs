namespace Markwardt.ZombieSurvival;

/// <summary>The slow growth of the threat with the days: every ten days the raids come a little bigger and a little sooner, so a base that stops growing slowly falls behind. The first ten days are a little gentler than the rest, so the first nights can be learned.</summary>
public static class EscalationRules
{
    /// <summary>The days in one tier.</summary>
    public static readonly int TierDays = 10;

    /// <summary>The highest tier.</summary>
    public static readonly int MaxTier = 5;

    /// <summary>The share a tier adds to the size of a raid.</summary>
    public static readonly float SizePerTier = 0.05f;

    /// <summary>The share a tier takes off the time between raids.</summary>
    public static readonly float IntervalPerTier = 0.03f;

    /// <summary>The factor on the size of a raid during the first ten days.</summary>
    public static readonly float GentleStart = 0.95f;

    /// <summary>Returns the tier of a day number, from zero for the first ten days.</summary>
    public static int Tier(int day)
        => Math.Clamp(Math.Max(1, day) / TierDays, 0, MaxTier);

    /// <summary>Returns the factor on the number of raiders on a day.</summary>
    public static float SizeFactor(int day)
        => Tier(day) == 0 ? GentleStart : 1f + (SizePerTier * (Tier(day) - 1));

    /// <summary>Returns the factor on the time between raids on a day.</summary>
    public static float IntervalFactor(int day)
        => 1f - (IntervalPerTier * Math.Max(0, Tier(day) - 1));

    /// <summary>Returns the number of raiders after the escalation, at least one.</summary>
    public static int Raiders(int count, int day)
        => Math.Max(1, (int)MathF.Round(count * SizeFactor(day)));
}
