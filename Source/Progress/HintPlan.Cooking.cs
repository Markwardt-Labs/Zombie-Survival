namespace Markwardt.ZombieSurvival;

/// <summary>The hints of cooking over a campfire: they wait until a kit has been in the bag.</summary>
internal static class HintPlanCooking
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "firecook", Title = "Supper on a stick", Text = "A campfire cooks what you caught or picked, with no kitchen. Stand by it with raw food and press {interact}, or the number key of the food. Take it off when it turns golden and steams: left too long it smokes and burns.", When = c => c.Seen(ItemCatalogTrade.CampfireKit) },
        new() { Id = "firepot", Title = "A pot over the flames", Text = "With a cooking pot in the bag, a campfire makes stews and soups from what a kitchen would want, water and all. One pot hangs over a fire at a time. Embers cook slower than flames and keep a done dish longer.", When = c => c.Seen(ItemCatalogTrade.CampfireKit) && c.Seen("cookpot") },
    ];
}
