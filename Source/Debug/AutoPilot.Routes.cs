namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Claims a subway station through the survey, builds a chain of outposts with keepers over nodes and buildings, blocks one and clears it by hand, lets an ambush hit and drives the vehicle of the vehicle bay, with screenshots.</summary>
    private async Task Routes(GameWorld world)
    {
        CityMap city = world.City;
        RouteNode station = city.Nodes[0];
        int start = world.DebugRouteBase();
        world.DebugGive("planks", 6);
        world.DebugGive("nails", 6);
        world.DebugGive("sandbags", 1);
        world.DebugGive("scrap", 2);
        world.DebugTeleport(station.Zone, new Vector2(station.X - 60f, CityMap.LaneY));
        await Wait(1.0);
        GD.Print($"base={city.Buildings[start].Name} nodes={string.Join(", ", city.Nodes.Select(n => $"{n.Name}@{n.Zone}:{n.X:0}"))}");
        Shot("routes_station_prompt");
        GD.Print($"prompt={world.PromptText} here={world.NodeHere?.Name} blocker={world.NodeBlocker(station)}");
        world.Hud.ToggleLocations();
        await Wait(0.5);
        Shot("routes_station_survey");
        world.ClaimNode(station.Id);
        await Wait(0.6);
        GD.Print($"claimed station={world.Campaign.Outposts.Contains(station.Id)} planks={world.Local.Bag.CountOf("planks")} nails={world.Local.Bag.CountOf("nails")} sandbags={world.Local.Bag.CountOf("sandbags")} scrap={world.Local.Bag.CountOf("scrap")}");
        Shot("routes_station_claimed");
        world.Hud.ToggleLocations();

        RouteNode checkpoint = city.Nodes.First(n => n.Kind == RouteNodeKind.Checkpoint);
        RouteNode junction = city.Nodes.First(n => n.Kind == RouteNodeKind.Junction);
        List<int> chain = world.DebugClaimToward(checkpoint.Plane);
        world.DebugClaim(checkpoint.Id);
        chain.AddRange(world.DebugClaimToward(junction.Plane));
        world.DebugClaim(junction.Id);
        int kept = world.DebugKeepers(world.Campaign.Outposts.Count - 1);
        GD.Print($"chain={string.Join(',', chain.Select(world.OutpostName))} keepers={kept} {world.DebugRouteSummary()}");

        world.Campaign.Block(junction.Id);
        world.Hud.RefreshLocations();
        world.DebugTeleport(junction.Zone, new Vector2(junction.X - 90f, CityMap.LaneY));
        await Wait(1.0);
        GD.Print($"blocked: {world.DebugRouteSummary()} prompt={world.PromptText}");
        Shot("routes_blocked_prompt");
        world.Hud.ToggleLocations();
        await Wait(0.5);
        Shot("routes_locations_blocked");
        world.Hud.ToggleLocations();
        await Tap(GameInput.Interact);
        await Wait(4.0);
        Shot("routes_clearing");
        await Wait(5.0);
        GD.Print($"cleared: blocked={world.Campaign.Blocked.Count} zombies near={world.ZombiesInZone(junction.Zone).Count(z => z.Alive)} {world.DebugRouteSummary()}");
        Shot("routes_cleared");

        world.DebugTeleport(checkpoint.Zone, new Vector2(checkpoint.X, CityMap.LaneY));
        int before = world.ZombiesInZone(checkpoint.Zone).Count(z => z.Alive);
        world.DebugRouteIncident(RouteIncident.Ambush, checkpoint.Id);
        await Wait(1.5);
        Shot("routes_ambush_warning");
        await Wait(21.0);
        GD.Print($"ambush: zombies {before} -> {world.ZombiesInZone(checkpoint.Zone).Count(z => z.Alive)}");
        Shot("routes_ambush");
        world.DebugRouteIncident(RouteIncident.Blocked, junction.Id);
        await Wait(0.8);
        GD.Print($"blocked again: {world.DebugRouteSummary()}");
        world.DebugGive("fuel", 2);

        world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
        await Wait(0.8);
        float x = world.Local.Position.X;
        Input.ActionPress(GameInput.Right);
        await Wait(2.0);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"walking: moved={world.Local.Position.X - x:0} in 2 s");
        world.Campaign.AddProject(BaseProjects.VehicleBay);
        world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
        await Wait(0.8);
        x = world.Local.Position.X;
        Input.ActionPress(GameInput.Right);
        await Wait(2.0);
        Shot("routes_vehicle");
        Input.ActionRelease(GameInput.Right);
        GD.Print($"vehicle: ride={world.RideAt(3)} moved={world.Local.Position.X - x:0} in 2 s fuel={world.Local.Bag.CountOf("fuel")}");
        world.Campaign.AddProject(BaseProjects.VehicleUpgrade);
        world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
        await Wait(0.5);
        x = world.Local.Position.X;
        Input.ActionPress(GameInput.Right);
        await Wait(2.0);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"upgraded: ride={world.RideAt(3)} moved={world.Local.Position.X - x:0} in 2 s");
        Shot("routes_vehicle_upgraded");
        world.DebugEmptyTank();
        world.DebugTeleport(3, new Vector2(2500, CityMap.LaneY));
        await Wait(0.6);
        x = world.Local.Position.X;
        Input.ActionPress(GameInput.Right);
        await Wait(2.0);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"no fuel: moved={world.Local.Position.X - x:0} in 2 s");
        Shot("routes_out_of_fuel");
        world.DebugTeleport(city.Nodes[0].Zone, new Vector2(city.Nodes[0].X, CityMap.LaneY));
        await Wait(0.8);
        GD.Print($"in the subway: ride={world.RideAt(city.Nodes[0].Zone)}");
    }
}
