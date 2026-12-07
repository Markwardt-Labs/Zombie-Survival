namespace Markwardt.ZombieSurvival;

/// <summary>Some items of one kind a survivor asks for before joining.</summary>
public sealed record SurvivorCost(string Item, int Count)
{
    /// <summary>Returns a list of costs as text such as "2 beans, 1 bandage", or an empty string for no cost.</summary>
    public static string Describe(IEnumerable<SurvivorCost> costs)
        => string.Join(", ", costs.Select(c => c.Describe()));

    /// <summary>Returns the cost as short text such as "2 beans" or "1 bandage". Beans and water are not counted in ones.</summary>
    public string Describe()
    {
        if (Item is "beans" or "water")
        {
            return Count == 1 ? Item : $"{Count} {Item}";
        }

        return Count == 1 ? $"1 {Item}" : $"{Count} {Item}s";
    }
}
