namespace Markwardt.ZombieSurvival;

/// <summary>What somebody sitting down at the base table takes out of storage, as flags that cross to the host.</summary>
public static class TableRules
{
    /// <summary>A dish is wanted.</summary>
    public static readonly int Dish = 1;

    /// <summary>A drink is wanted.</summary>
    public static readonly int Drink = 2;

    /// <summary>A need below this is worth feeding.</summary>
    public static readonly float WantsBelow = 90f;

    /// <summary>Returns what is wanted, or 0 when the eater needs nothing: a dish for the hungry or the hurt, a drink for the thirsty.</summary>
    public static int Wants(bool hurt, float food, float water)
        => (hurt || food < WantsBelow ? Dish : 0) | (water < WantsBelow ? Drink : 0);
}
