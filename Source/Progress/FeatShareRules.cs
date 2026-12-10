namespace Markwardt.ZombieSurvival;

/// <summary>What a client tells the host so that the shared feats count the deeds of every player: the keys of things held, heard or found, and the counters a client may add to.</summary>
public static class FeatShareRules
{
    /// <summary>The start of the key of a heard rumour.</summary>
    public static readonly string RumorPrefix = "rumor:";

    /// <summary>The start of the key of a special place that was found.</summary>
    public static readonly string FoundPrefix = "found:";

    /// <summary>The counter of the small finds eaten or drunk.</summary>
    public static readonly string TenthUsed = "tenthused";

    /// <summary>The counter of the dishes cooked.</summary>
    public static readonly string Cooked = "cooked";

    /// <summary>The counter of rough weather met in fitting clothing.</summary>
    public static readonly string Dressed = "dressed";

    private static readonly HashSet<string> items =
    [
        .. LegendaryRules.All, .. ItemCatalogSixth.RemedyIds, .. ItemCatalogSeventh.HeldIds, .. ItemCatalogSeventh.ArmorIds, .. ItemCatalogSeventh.RemedyIds,
        .. ItemCatalogNinth.HeldIds, .. ItemCatalogNinth.ArmorIds, .. ItemCatalogNinth.GearIds, .. ItemCatalogNinth.DishIds, .. ItemCatalogNinth.RemedyIds,
        .. ItemCatalogTenth.Ids, .. ItemCatalogTenth.FoodIds, .. ItemCatalogTenth.ToolIds,
    ];

    /// <summary>Returns whether holding an item counts toward a feat.</summary>
    public static bool CountsHeld(string item)
        => items.Contains(item);

    /// <summary>Returns whether a client may report a key.</summary>
    public static bool Accepts(string key)
        => CountsHeld(key) || (key.StartsWith(FoundPrefix, StringComparison.Ordinal) && SpecialCatalog.Find(key[FoundPrefix.Length..]) != null) || (key.StartsWith(RumorPrefix, StringComparison.Ordinal) && RumorCatalog.Find(key[RumorPrefix.Length..]) != null);

    /// <summary>Returns whether a client may add to a counter.</summary>
    public static bool Counts(string counter)
        => counter == TenthUsed || counter == Cooked || counter == Dressed;
}
