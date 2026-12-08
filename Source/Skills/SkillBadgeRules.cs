namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the skill pips a trained figure wears on its belt: one colored pip for each skill that has unlocked a perk, taller and brighter with every perk, with a spark on the last.</summary>
public static class SkillBadgeRules
{
    /// <summary>The number of skills, which is the number of pips that can show.</summary>
    public static readonly int Skills = Enum.GetValues<SkillKind>().Length;

    private static readonly Color[] colors =
    [
        new(0.9f, 0.3f, 0.25f), new(0.95f, 0.8f, 0.3f), new(0.4f, 0.55f, 0.95f), new(0.4f, 0.9f, 0.5f),
        new(0.95f, 0.6f, 0.25f), new(0.45f, 0.9f, 0.95f), new(0.75f, 0.55f, 0.95f),
    ];

    /// <summary>Returns how many perks of a skill a level has unlocked, never more than four.</summary>
    public static int Tier(SkillKind kind, int level)
        => Math.Min(4, SkillRules.Perks(kind).Count(p => SkillRules.Unlocked(level, p.Level)));

    /// <summary>Packs the tiers of every skill, three bits each.</summary>
    public static int Pack(SkillSet skills)
    {
        int packed = 0;
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            packed |= Tier(kind, skills.Level(kind)) << (3 * (int)kind);
        }

        return packed;
    }

    /// <summary>Returns the tier of a skill from the packed value.</summary>
    public static int TierOf(int packed, int skill)
        => (packed >> (3 * skill)) & 7;

    /// <summary>Returns the color of the pip of a skill.</summary>
    public static Color ColorOf(int skill)
        => colors[Math.Clamp(skill, 0, colors.Length - 1)];

    /// <summary>Returns whether reaching a level unlocked a perk of the skill.</summary>
    public static bool UnlocksPerk(SkillKind kind, int level)
        => SkillRules.PerkAt(kind, level) != null;
}
