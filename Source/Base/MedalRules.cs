namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules of the medal case of the base: which of the feats earned hang in it and how many cups stand on top.</summary>
public static class MedalRules
{
    /// <summary>The medals in one row of the case.</summary>
    public static readonly int PerRow = 4;

    /// <summary>The rows of the case.</summary>
    public static readonly int Rows = 3;

    /// <summary>The most cups that stand on the case.</summary>
    public static readonly int MostCups = 4;

    /// <summary>The medals earned for each cup on top.</summary>
    public static readonly int PerCup = 12;

    /// <summary>Gets the most medals the case holds.</summary>
    public static int Room => PerRow * Rows;

    /// <summary>Returns the feats that hang in the case, in the order of the catalog. When more are earned than fit, the ones highest up their chains hang.</summary>
    public static IReadOnlyList<string> Hung(IReadOnlySet<string> earned)
    {
        List<(string Id, int Index)> all = [.. AchievementCatalog.All.Select((a, i) => (a.Id, Index: i)).Where(a => earned.Contains(a.Id))];
        return [.. all.OrderByDescending(a => AchievementIcons.Spec(a.Id).Pips).ThenBy(a => a.Index).Take(Room).OrderBy(a => a.Index).Select(a => a.Id)];
    }

    /// <summary>Returns how many cups stand on the case for a number of medals earned.</summary>
    public static int Cups(int earned)
        => Math.Clamp(earned / PerCup, 0, MostCups);

    /// <summary>Returns the top left corner of the medal at a place in the case.</summary>
    public static Vector2I Slot(int index)
        => new(5 + ((index % PerRow) * 10), 4 + ((index / PerRow) * 11));
}
