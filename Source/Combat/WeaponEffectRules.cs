namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the special edges of melee weapons: which weapons cut and which stagger, and how a target's toughness softens them.</summary>
public static class WeaponEffectRules
{
    /// <summary>The share of its toughness that cuts down the chance to stagger a zombie.</summary>
    public static readonly float ToughnessShare = 0.8f;

    /// <summary>The largest bleed a zombie can carry at once, in damage a second.</summary>
    public static readonly float MaxBleedRate = 4f;

    /// <summary>Gets the weapons with an edge or a stagger, by item id.</summary>
    public static IReadOnlyDictionary<string, MeleeEffect> All { get; } = new Dictionary<string, MeleeEffect>
    {
        ["boningknife"] = new(3f, 5f, 1f, 0f, 0f),
        ["bicyclechain"] = new(2f, 3f, 0.6f, 0.4f, 0.3f),
        ["quarterstaff"] = new(0f, 0f, 0f, 0.9f, 0.5f),
        ["ironmace"] = new(0f, 0f, 0f, 1.1f, 0.45f),
        ["cleaver"] = new(2f, 4f, 0.35f, 0f, 0f),
        ["machete"] = new(2f, 4f, 0.3f, 0f, 0f),
        ["sickle"] = new(2.5f, 4f, 0.4f, 0f, 0f),
        ["kukri"] = new(3f, 4f, 0.4f, 0f, 0f),
        ["combatknife"] = new(2f, 3f, 0.3f, 0f, 0f),
        ["riotshield"] = new(0f, 0f, 0f, 0.8f, 0.7f),
        ["sledge"] = new(0f, 0f, 0f, 1f, 0.5f),
        ["impacthammer"] = new(0f, 0f, 0f, 1.2f, 0.6f),
        ["halligan"] = new(0f, 0f, 0f, 0.6f, 0.3f),
        ["pan"] = new(0f, 0f, 0f, 0.5f, 0.35f),
        ["billhook"] = new(2.5f, 5f, 0.5f, 0f, 0f),
        ["stunprod"] = new(0f, 0f, 0f, 0.9f, 0.75f),
        ["sap"] = new(0f, 0f, 0f, 0.5f, 0.4f),
        ["falchion"] = new(2.5f, 4f, 0.3f, 0f, 0f),
        ["fellingaxe"] = new(0f, 0f, 0f, 0.7f, 0.4f),
        ["scythe"] = new(3f, 5f, 0.55f, 0f, 0f),
        ["pickhandle"] = new(0f, 0f, 0f, 0.45f, 0.5f),
        ["pitchfork"] = new(2f, 4f, 0.35f, 0f, 0f),
        ["tonfa"] = new(0f, 0f, 0f, 0.4f, 0.3f),
        ["warhammer"] = new(0f, 0f, 0f, 1.2f, 0.6f),
        ["poker"] = new(1.5f, 4f, 0.4f, 0f, 0f),
        ["trenchknife"] = new(3f, 4f, 0.5f, 0f, 0f),
        ["mallet"] = new(0f, 0f, 0f, 0.8f, 0.45f),
        ["pikepole"] = new(0f, 0f, 0f, 0.5f, 0.35f),
        ["hedgeshears"] = new(4f, 5f, 0.7f, 0f, 0f),
        ["meathook"] = new(3f, 5f, 0.8f, 0f, 0f),
        ["skillet"] = new(0f, 0f, 0f, 0.8f, 0.5f),
        ["gaffhook"] = new(2f, 4f, 0.5f, 0f, 0f),
        ["bushknife"] = new(2f, 4f, 0.3f, 0f, 0f),
    };

    /// <summary>Returns the effect of a weapon, or null when it has none.</summary>
    public static MeleeEffect? Of(string itemId)
        => All.TryGetValue(itemId, out MeleeEffect effect) ? effect : null;

    /// <summary>Returns whether a hit leaves a cut, from a roll between zero and one.</summary>
    public static bool Cuts(MeleeEffect effect, float roll)
        => effect.Cuts && roll < effect.BleedChance;

    /// <summary>Returns the seconds a hit staggers a zombie of a toughness (its resistance from zero to one) from a roll between zero and one, or zero for none: tougher zombies are rocked less often and an elite half as long, and a hive mother is never moved.</summary>
    public static float Stagger(MeleeEffect effect, float resist, bool elite, bool immovable, float roll)
    {
        if (!effect.Staggers || immovable)
        {
            return 0f;
        }

        float chance = effect.StaggerChance * (1f - (Math.Clamp(resist, 0f, 1f) * ToughnessShare));
        return roll < chance ? effect.StaggerSeconds * (elite ? 0.5f : 1f) : 0f;
    }

    /// <summary>Returns whether a stagger is long enough to be a hard stagger, where the zombie reels and crashes and kicks up a burst of ground dust.</summary>
    public static bool HeavyFall(float staggerSeconds)
        => staggerSeconds >= 0.9f;

    /// <summary>Returns the bleed of a zombie after a new cut: the stronger rate and the longer time win, never above the cap.</summary>
    public static (float Rate, float Seconds) Merge(float rate, float seconds, float newRate, float newSeconds)
        => (Math.Min(MaxBleedRate, Math.Max(rate, newRate)), Math.Max(seconds, newSeconds));
}
