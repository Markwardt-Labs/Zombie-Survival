namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the planter boxes and the signal pistol: they wait until the thing they explain has been in the bag.</summary>
internal static class HintPlanGarden
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "planter", Title = "Grow your own", Text = "A planter box goes down under open sky: a street, the manor yard or a roof. Press its number key, then stand at it with seed and hold {interact}. Boxes are knocked together from two planks and scrap, or found with tools.", When = c => c.Seen("planterbox") || SeedSeen(c) },
        new() { Id = "planterwater", Title = "Dry soil grows nothing", Text = "A sown box only grows while its soil is dark and damp. Water it with any bottle of water when it pales, or let the rain do it. A ripe crop gives food and seed to sow again. The dead on a chase kick a box over: stand it up again.", When = c => SeedSeen(c) && c.PlayMinutes >= 4 },
        new() { Id = "signalpistol", Title = "Call the plane", Text = "A signal pistol and a flare under open sky bring the supply plane over. Press the pistol's number key, then watch for the parachute. It flies once a day, and the dead walk to the light.", When = c => c.Seen("signalpistol") },
    ];

    private static bool SeedSeen(HintContext c)
        => GardenRules.Crops.Any(crop => c.Seen(GardenRules.SeedOf(crop)));
}
