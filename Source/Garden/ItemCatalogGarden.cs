namespace Markwardt.ZombieSurvival;

/// <summary>The planter box and the seed packets sown in it.</summary>
public static class ItemCatalogGarden
{
    /// <summary>The id of the planter box.</summary>
    public static readonly string Box = "planterbox";

    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "planterbox", Name = "Planter Box", Kind = ItemKind.Gadget, MaxStack = 2, Description = "A crate of good soil. Set it down under open sky, sow seed in it and keep it watered." },
        new() { Id = "seed_tomato", Name = "Tomato Seed", Kind = ItemKind.Gadget, MaxStack = 8, Description = "A paper packet of flat pale seed. Sow it in a planter box." },
        new() { Id = "seed_corn", Name = "Seed Corn", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Hard yellow kernels twisted up in paper. Sow them in a planter box." },
        new() { Id = "seed_pumpkin", Name = "Pumpkin Seed", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Big white seeds, unsalted and alive. Slow to grow, heavy at the end." },
        new() { Id = "seed_onion", Name = "Onion Sets", Kind = ItemKind.Gadget, MaxStack = 8, Description = "Little dry bulbs in a net bag. Quick to come up in a planter box." },
        new() { Id = "seed_herbs", Name = "Herb Seed", Kind = ItemKind.Gadget, MaxStack = 8, Description = "A pinch of mixed kitchen and physic herbs. The quickest thing a planter box grows." },
    ];

    /// <summary>Gets the recipes of this group: the box is knocked together by hand, and a harvest's own fruit gives seed back.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "planterbox", Inputs = new() { ["planks"] = 2, ["scrap"] = 1 } },
        new() { Output = "seed_tomato", Count = 2, Inputs = new() { ["tomato"] = 1 } },
        new() { Output = "seed_corn", Count = 2, Inputs = new() { ["sweetcorn"] = 1 } },
        new() { Output = "seed_pumpkin", Count = 2, Inputs = new() { ["pumpkin"] = 1 } },
        new() { Output = "seed_onion", Count = 2, Inputs = new() { ["onion"] = 1 } },
        new() { Output = "seed_herbs", Count = 2, Inputs = new() { ["herbs"] = 2 } },
    ];

    /// <summary>Returns the extra loot of a container kind: seed turns up in kitchens, mail and sheds, and a box now and then where building stock lies.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Loot(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Drawers => [("seed_tomato", 0.25f), ("seed_herbs", 0.25f), ("seed_onion", 0.2f)],
            ContainerKind.Cabinet => [("seed_onion", 0.2f), ("seed_corn", 0.2f), ("seed_herbs", 0.15f)],
            ContainerKind.Shelf => [("seed_corn", 0.2f), ("seed_pumpkin", 0.2f), ("seed_tomato", 0.15f)],
            ContainerKind.Tools => [("planterbox", 0.35f), ("seed_pumpkin", 0.25f), ("seed_corn", 0.2f)],
            ContainerKind.Crate => [("planterbox", 0.2f), ("seed_onion", 0.15f)],
            ContainerKind.Trunk => [("planterbox", 0.15f), ("seed_tomato", 0.15f)],
            ContainerKind.Mailbox => [("seed_tomato", 0.4f), ("seed_pumpkin", 0.3f), ("seed_herbs", 0.3f)],
            _ => [],
        };
}
