namespace Markwardt.ZombieSurvival;

/// <summary>A stack of one kind of item in an inventory slot.</summary>
public sealed record ItemStack
{
    public required string Id { get; init; }

    public int Count { get; init; } = 1;

    public int Durability { get; init; }

    [JsonIgnore]
    public ItemDef Def => ItemCatalog.Get(Id);

    /// <summary>Creates a fresh stack with full durability for weapons.</summary>
    public static ItemStack Create(string id, int count = 1)
        => new() { Id = id, Count = count, Durability = ItemCatalog.Get(id).Durability };
}
