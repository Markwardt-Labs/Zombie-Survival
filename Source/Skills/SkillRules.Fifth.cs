namespace Markwardt.ZombieSurvival;

public static partial class SkillRules
{
    /// <summary>Marksmanship experience for a bullet, bolt or arrow that hits.</summary>
    public static readonly int ShotXp = 2;

    /// <summary>Marksmanship experience for a thrown weapon that hits.</summary>
    public static readonly int ThrowXp = 3;

    /// <summary>Mechanics experience for setting a trap.</summary>
    public static readonly int TrapSetXp = 6;

    /// <summary>Mechanics experience for a trap that catches a zombie.</summary>
    public static readonly int TrapCatchXp = 4;

    /// <summary>Mechanics experience for mending a weapon or armor with a kit.</summary>
    public static readonly int MendXp = 12;

    /// <summary>Returns the multiplier on the damage of bows, guns and thrown weapons.</summary>
    public static float RangedDamage(int level)
        => 1f + (0.03f * level) + (Unlocked(level, 10) ? 0.1f : 0f);

    /// <summary>Returns the multiplier on the time a reload takes.</summary>
    public static float ReloadTime(int level)
        => (1f - (0.02f * level)) * (Unlocked(level, 3) ? 0.85f : 1f);

    /// <summary>Returns the multiplier on how far bows and guns reach.</summary>
    public static float RangeFactor(int level)
        => Unlocked(level, 8) ? 1.1f : 1f;

    /// <summary>Returns the chance added to the recovery of an arrow or a thrown blade that hit.</summary>
    public static float RecoveryBonus(int level)
        => (0.01f * level) + (Unlocked(level, 5) ? 0.15f : 0f);

    /// <summary>Returns the multiplier on the damage a trap deals.</summary>
    public static float TrapDamage(int level)
        => 1f + (0.04f * level);

    /// <summary>Returns how many more traps than usual one player may have out.</summary>
    public static int TrapAllowance(int level)
        => Unlocked(level, 3) ? 1 : 0;

    /// <summary>Returns the multiplier on the seconds a trap holds a zombie.</summary>
    public static float TrapHold(int level)
        => Unlocked(level, 5) ? 1.25f : 1f;

    /// <summary>Returns the chance that a trap that breaks gives back one scrap.</summary>
    public static float TrapSalvage(int level)
        => Unlocked(level, 8) ? 0.3f : 0f;

    /// <summary>Returns the share of a repair kit's mend that is added on top of it, as a fraction of the full condition.</summary>
    public static float KitBonus(int level)
        => (0.03f * level) + (Unlocked(level, 10) ? 0.15f : 0f);
}
