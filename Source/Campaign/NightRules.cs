namespace Markwardt.ZombieSurvival;

/// <summary>The pure rule that tunes the night to the base: a night raid is bigger against a poorly defended base and smaller against a well defended one, and floodlights keep a tenth of it away.</summary>
public static class NightRules
{
    /// <summary>The factor on the size of a raid at night with no defense at all.</summary>
    public static readonly float BareFactor = 1.12f;

    /// <summary>The factor on the size of a raid at night against the strongest defense.</summary>
    public static readonly float StrongFactor = 0.88f;

    /// <summary>The defense at which a base counts as strong for the night.</summary>
    public static readonly int StrongDefense = 20;

    /// <summary>Returns the factor on the number of raiders: one by day, and by night from <see cref="BareFactor"/> down to <see cref="StrongFactor"/> as the defense grows, a tenth less again with floodlights.</summary>
    public static float RaidFactor(bool night, int defense, bool floodlights)
    {
        if (!night)
        {
            return 1f;
        }

        float share = Math.Clamp(defense / (float)StrongDefense, 0f, 1f);
        return (BareFactor + ((StrongFactor - BareFactor) * share)) * (floodlights ? 0.9f : 1f);
    }

    /// <summary>Returns the number of raiders after the night tune, at least one.</summary>
    public static int Raiders(int count, bool night, int defense, bool floodlights)
        => Math.Max(1, (int)MathF.Round(count * RaidFactor(night, defense, floodlights)));
}
