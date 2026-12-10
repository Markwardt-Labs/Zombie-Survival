namespace Markwardt.ZombieSurvival;

/// <summary>The hints of handcarts and salvage: they wait until a cart or a pile has been seen up close.</summary>
internal static class HintPlanHaul
{
    public static IReadOnlyList<Hint> All { get; } =
    [
        new() { Id = "haul", Title = "Too big for a bag", Text = "Pallets of lumber, stores and parts lie in the streets. Wheel a handcart beside one and hold {interact} to heave it on; a cart takes three. It is slow, it rattles, and the dead come to look.", When = c => c.SawHaul },
        new() { Id = "haulhome", Title = "Wheel it home", Text = "A cart goes through alleys and the manor gate, not doors, stairs or manholes. Unload at your base door, the manor yard or an outpost; beyond the tunnels, pass loads down the way home. Or prise one open for half.", When = c => c.SawHaul && c.PlayMinutes >= 4 },
    ];
}
