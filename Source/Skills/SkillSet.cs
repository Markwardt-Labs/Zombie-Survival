namespace Markwardt.ZombieSurvival;

/// <summary>The experience of one player in every skill. Levels come from <see cref="SkillRules"/>.</summary>
public sealed class SkillSet
{
    private readonly int[] xp = new int[Enum.GetValues<SkillKind>().Length];

    /// <summary>Gets the experience points in a skill.</summary>
    public int Xp(SkillKind kind)
        => xp[(int)kind];

    /// <summary>Gets the level of a skill, from 0 to <see cref="SkillRules.MaxLevel"/>.</summary>
    public int Level(SkillKind kind)
        => SkillRules.LevelOf(xp[(int)kind]);

    /// <summary>Adds experience and returns the new level when it rose, or 0 when it did not.</summary>
    public int Add(SkillKind kind, int amount)
    {
        if (amount <= 0)
        {
            return 0;
        }

        int before = Level(kind);
        xp[(int)kind] = Math.Min(SkillRules.XpFor(SkillRules.MaxLevel), xp[(int)kind] + amount);
        int after = Level(kind);
        return after > before ? after : 0;
    }

    /// <summary>Returns the saved form, the experience by skill name.</summary>
    public Dictionary<string, int> ToData()
        => Enum.GetValues<SkillKind>().Where(k => xp[(int)k] > 0).ToDictionary(k => k.ToString(), k => xp[(int)k]);

    /// <summary>Replaces the experience with a saved one; unknown names and bad values are ignored.</summary>
    public void Load(IReadOnlyDictionary<string, int>? data)
    {
        Array.Clear(xp);
        if (data == null)
        {
            return;
        }

        foreach (KeyValuePair<string, int> pair in data)
        {
            if (Enum.TryParse(pair.Key, out SkillKind kind))
            {
                xp[(int)kind] = Math.Clamp(pair.Value, 0, SkillRules.XpFor(SkillRules.MaxLevel));
            }
        }
    }
}
