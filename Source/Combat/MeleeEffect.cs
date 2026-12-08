namespace Markwardt.ZombieSurvival;

/// <summary>What a melee weapon does to a target besides the blow: a cut that keeps bleeding and a stagger that rocks it back on its heels.</summary>
/// <param name="BleedRate">The damage a second of the cut.</param>
/// <param name="BleedSeconds">How long the cut bleeds.</param>
/// <param name="BleedChance">The odds that a hit leaves a cut.</param>
/// <param name="StaggerSeconds">How long a stagger holds the target in place.</param>
/// <param name="StaggerChance">The odds that a hit staggers the target, before its toughness is taken into account.</param>
public readonly record struct MeleeEffect(float BleedRate, float BleedSeconds, float BleedChance, float StaggerSeconds, float StaggerChance)
{
    /// <summary>Gets whether the weapon cuts.</summary>
    public bool Cuts => BleedRate > 0f && BleedSeconds > 0f && BleedChance > 0f;

    /// <summary>Gets whether the weapon staggers.</summary>
    public bool Staggers => StaggerSeconds > 0f && StaggerChance > 0f;
}
