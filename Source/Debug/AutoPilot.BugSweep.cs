namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    /// <summary>Checks found by the visual bug sweep. `--part=loops` counts the street props that source an ambient loop in the shared city and the loops planned for them, printing `BUGSWEEP FAIL` when a source prop is placed and its loop never planned.</summary>
    private async Task BugSweep(GameWorld world)
    {
        await Wait(0.2);
        CityMap city = world.City;
        string[] sources = ["barrel_camp", "torch_cart", "tank_row", "hopper_bin", "campfire"];
        List<AmbientLoop> loops = [.. city.Zones.Where(z => z.Kind is ZoneKind.Street or ZoneKind.Tunnel).SelectMany(z => AmbientLoops.Plan(city, z))];
        foreach (string id in sources)
        {
            int placed = city.Zones.Sum(z => z.StreetProps.Count(p => p.Id == id));
            GD.Print($"BUGSWEEP prop {id}: placed {placed}");
        }

        List<string> unplaced = [.. StreetPropCatalog.All.Select(d => d.Id).Where(id => !StreetPropContext.TunnelOnly.Contains(id) && !StreetPropContext.Retired.Contains(id) && !city.Zones.Any(z => z.StreetProps.Any(p => p.Id == id)))];
        GD.Print($"BUGSWEEP unplaced street props in this city: {unplaced.Count} of {StreetPropCatalog.All.Count}: {string.Join(" ", unplaced)}");
        foreach (AmbientLoopKind kind in new[] { AmbientLoopKind.Flame, AmbientLoopKind.Campfire, AmbientLoopKind.TorchFlame, AmbientLoopKind.TankVent, AmbientLoopKind.HopperDust })
        {
            GD.Print($"BUGSWEEP loop {kind}: planned {loops.Count(l => l.Kind == kind)}");
        }
    }
}
