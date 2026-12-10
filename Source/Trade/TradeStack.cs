namespace Markwardt.ZombieSurvival;

/// <summary>Some items of one kind in a trade, on either side of it.</summary>
public sealed record TradeStack(string Item, int Count)
{
    /// <summary>Returns stacks as text such as "3 Canned Beans, 1 Bandage".</summary>
    public static string Describe(IEnumerable<TradeStack> stacks)
        => string.Join(", ", stacks.Select(s => s.Describe()));

    /// <summary>Returns the stack as text such as "3 Canned Beans".</summary>
    public string Describe()
        => $"{Count} {SocialVisualRules.Counted(ItemCatalog.Get(Item).Name, Count)}";
}
