namespace Markwardt.ZombieSurvival;

/// <summary>Pure rules of which of the things just found a survivor holds up as they take them.</summary>
public static class FoundShow
{
    /// <summary>The most things held up one after another.</summary>
    public static readonly int Most = 3;

    /// <summary>Returns the things to hold up, the ones worth a second look first: weapons, medicine, gadgets, food and then the rest, each kind of thing once.</summary>
    public static IReadOnlyList<string> Pick(IEnumerable<(string Id, ItemKind Kind)> taken)
        => [.. taken.DistinctBy(t => t.Id).OrderBy(t => Rank(t.Kind)).Take(Most).Select(t => t.Id)];

    private static int Rank(ItemKind kind)
        => kind switch
        {
            ItemKind.Weapon => 0,
            ItemKind.Medicine => 1,
            ItemKind.Gadget => 2,
            ItemKind.Food => 3,
            _ => 4,
        };
}
