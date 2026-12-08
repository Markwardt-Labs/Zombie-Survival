namespace Markwardt.ZombieSurvival;

public static partial class SkillRules
{
    /// <summary>Returns the factor on how long a remedy's conditions last, with the sixth level perk of medicine.</summary>
    public static float Herbwise(int level)
        => Unlocked(level, 6) ? 1.25f : 1f;

    /// <summary>Returns the factor on what a hot dish heals, with the sixth level perk of crafting.</summary>
    public static float HomeCook(int level)
        => Unlocked(level, 6) ? 1.1f : 1f;
}
