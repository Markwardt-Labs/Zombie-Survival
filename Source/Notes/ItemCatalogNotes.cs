namespace Markwardt.ZombieSurvival;

/// <summary>The items that are not part of the normal catalog: the found notes and the keepsake of a recovery request. They can be carried and stored but are never listed with the other items.</summary>
public static class ItemCatalogNotes
{
    /// <summary>The id of the lost keepsake.</summary>
    public static readonly string Keepsake = "keepsake";

    private static readonly Dictionary<string, ItemDef> items = Build();

    /// <summary>Gets every item of this set.</summary>
    public static IReadOnlyCollection<ItemDef> All => items.Values;

    /// <summary>Returns whether the id is one of these items.</summary>
    public static bool Has(string id)
        => items.ContainsKey(id);

    /// <summary>Looks one up; unknown ids throw.</summary>
    public static ItemDef Get(string id)
        => items[id];

    private static Dictionary<string, ItemDef> Build()
    {
        Dictionary<string, ItemDef> built = NoteCatalog.All.ToDictionary(n => n.Id, n => new ItemDef { Id = n.Id, Name = n.Title, Kind = ItemKind.Gadget, MaxStack = 1, Description = "A scrap of paper. Use it to read it; it goes into the journal." });
        built[Keepsake] = new ItemDef { Id = Keepsake, Name = "Lost Keepsake", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A small locket someone lost. Put it in the base storage to return it." };
        return built;
    }
}
