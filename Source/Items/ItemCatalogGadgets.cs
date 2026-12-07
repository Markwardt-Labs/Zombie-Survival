namespace Markwardt.ZombieSurvival;

/// <summary>The items of the usable gadgets: the traps that are set from the bag and the keys that open safes. They are made at the base or hidden by the world, so loot tables do not list them.</summary>
public static class ItemCatalogGadgets
{
    /// <summary>Gets every trap and key item.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "beartrap", Name = "Bear Trap", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to set it at your feet. Snaps on a zombie, holding it for 5 seconds and biting for 25." },
        new() { Id = "spiketrap", Name = "Spike Trap", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to set it at your feet. Hurts the first zombie that steps on it for 40, then breaks." },
        new() { Id = "noisetrap", Name = "Wind-up Alarm", Kind = ItemKind.Gadget, MaxStack = 3, Description = "Use it to set it down. It rings for 20 seconds and draws zombies to it." },
        new() { Id = "tripwire", Name = "Tripwire", Kind = ItemKind.Gadget, MaxStack = 4, Description = "Cans on a wire. Use it to string it up; it clatters and warns you when a zombie passes." },
        new() { Id = "key_a", Name = "Brass Key", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A small brass key with a worn tag. It opens one kind of safe." },
        new() { Id = "key_b", Name = "Iron Key", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A heavy iron key with a square bow. It opens one kind of safe." },
    ];
}
