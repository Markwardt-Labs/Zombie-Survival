namespace Markwardt.ZombieSurvival;

/// <summary>The signal pistol, which calls the supply plane with a flare.</summary>
public static class ItemCatalogSignal
{
    /// <summary>Gets every item of this group.</summary>
    public static IReadOnlyList<ItemDef> All { get; } =
    [
        new() { Id = "signalpistol", Name = "Signal Pistol", Kind = ItemKind.Gadget, MaxStack = 1, Description = "A stubby orange pistol for distress flares. Fire a flare under open sky and the supply plane drops a crate near you. It flies once a day, and the dead see the light too." },
    ];

    /// <summary>Gets the recipes of this group.</summary>
    public static IReadOnlyList<Recipe> Made { get; } =
    [
        new() { Output = "signalpistol", Inputs = new() { ["scrap"] = 3, ["springs"] = 1, ["fittings"] = 1 } },
    ];

    /// <summary>Returns the extra loot of a container kind: the pistol lies where rescue and army gear was kept.</summary>
    public static IReadOnlyList<(string Id, float Weight)> Loot(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Safe or ContainerKind.Armory or ContainerKind.MilitaryCrate => [("signalpistol", 0.4f)],
            ContainerKind.Cargo => [("signalpistol", 0.35f)],
            ContainerKind.Locker or ContainerKind.Trunk => [("signalpistol", 0.1f)],
            _ => [],
        };
}
