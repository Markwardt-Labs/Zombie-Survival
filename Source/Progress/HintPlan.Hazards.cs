namespace Markwardt.ZombieSurvival;

/// <summary>The hints of the street hazards: each waits until that hazard has been seen up close.</summary>
internal static class HintPlanHazards
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "livecar", Title = "Cars still wired", Text = "A red lamp blinking in a parked car means its alarm is live. Running into it, hitting it or shooting it wakes it and the street comes to look. Set one off from afar to draw the dead away from you, or rip out the horn wire to shut it up.", When = c => c.SawLiveCar },
        new() { Id = "fuel", Title = "One spark", Text = "A rainbow sheen and a tipped can mean leaked fuel. A gunshot, a firecracker, a flare or any flame lights it, and it burns you and the dead alike. Let them walk in first. A can that has not burned still holds some fuel.", When = c => c.SawFuelSpill },
        new() { Id = "glass", Title = "Glass underfoot", Text = "Broken glass crunches and the dead hear it, farther at a run. Walk around it or hold {crouch} to cross it quietly. The same crunch in the dark means something else is walking on it.", When = c => c.SawGlass },
    ];
}
