namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a foraging site looks like from its state: a picked plant shows bare until it regrows, and a rain barrel shows how much water it holds.</summary>
public static class ForageLook
{
    /// <summary>Returns whether a plant site shows picked bare at a game second, which is exactly while it has nothing to pick.</summary>
    public static bool PlantPicked(ForageState state, int site, double now)
        => !state.PlantReady(site, now);

    /// <summary>Returns the picture level of a barrel holding some water units, from zero (dry) to the capacity.</summary>
    public static int BarrelLevel(int units)
        => Math.Clamp(units, 0, ForageRules.BarrelCapacity);

    /// <summary>Returns the key of what a site shows now, so a view only repaints when it changes.</summary>
    public static int Key(ForageSite site, ForageState state, double now)
        => site.Kind switch
        {
            ForageKind.Plant => PlantPicked(state, site.Id, now) ? 1 : 0,
            ForageKind.Barrel => BarrelLevel(state.Water(site.Id)),
            _ => 0,
        };
}
