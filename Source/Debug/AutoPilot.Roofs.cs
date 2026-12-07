namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Prints how many roofs and ladders the city has, then climbs a stair hut to a roof, looks at its containers and climbs a ladder up a facade and back down, taking screenshots.</summary>
    private async Task Roofs(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo[] roofed = city.Buildings.Where(b => b.HasRoof).ToArray();
        GD.Print($"roofs: {roofed.Length} of {city.Buildings.Count(b => !b.IsManor)} buildings, stairs {roofed.Count(b => b.RoofAccess == RoofAccess.Stairs)}, ladder only {roofed.Count(b => b.RoofAccess == RoofAccess.Ladder)}, ladders {city.Gates.Count(g => g.IsLadder && city.Zones[g.ZoneId].IsRoof)}, containers {city.Zones.Where(z => z.IsRoof).Sum(z => z.Containers.Count)}");
        world.DebugUnlockAll();
        BuildingInfo stairsBuilding = roofed.Where(b => b.RoofAccess == RoofAccess.Stairs && city.Zones[b.Roof].Containers.Count >= 2).OrderByDescending(b => b.Floors).ThenByDescending(b => b.Width).First();
        ZoneInfo top = city.Zones[stairsBuilding.Rooms[^1]];
        GateInfo up = top.Gates.First(g => g.Kind == GateKind.StairsUp && city.Zones[city.Other(g).ZoneId].IsRoof);
        world.DebugClearZombies(stairsBuilding.Id);
        world.DebugTeleport(top.Id, top.Arrival(up) + new Vector2(0f, 34f));
        world.DebugOpenDoor(up.DoorId);
        await Wait(0.8);
        Shot("roofs_stairs_door");
        await Hold(GameInput.Up, 1.2);
        GD.Print($"roofs: prompt '{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(1.0);
        GD.Print($"roofs: after the stairs zone={world.Local.Zone} kind={city.Zones[world.Local.Zone].Kind} name={city.Zones[world.Local.Zone].Name}");
        Shot("roofs_stairs_roof");
        ZoneInfo roof = city.Zones[stairsBuilding.Roof];
        ContainerInfo container = roof.Containers[0];
        world.DebugTeleport(roof.Id, container.UsePoint);
        await Wait(0.8);
        GD.Print($"roofs: prompt at {container.Name} '{world.PromptText}'");
        Shot("roofs_container");
        world.DebugShowBlockers();
        world.DebugTeleport(roof.Id, roof.Floor.GetCenter() + new Vector2(0f, 20f));
        await Wait(0.8);
        Shot("roofs_blockers");

        BuildingInfo ladderBuilding = roofed.First(b => b.RoofAccess == RoofAccess.Ladder);
        GateInfo ladder = city.Zones[ladderBuilding.Roof].Gates.First(g => g.IsLadder);
        GateInfo street = city.Other(ladder);
        world.DebugTeleport(street.ZoneId, new Vector2(street.Position, CityMap.FloorTop + 30f));
        await Wait(1.0);
        Shot("roofs_ladder_street");
        await Hold(GameInput.Up, 0.8);
        GD.Print($"roofs: ladder prompt '{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(1.0);
        GD.Print($"roofs: after the ladder zone={world.Local.Zone} kind={city.Zones[world.Local.Zone].Kind}");
        Shot("roofs_ladder_roof");
        await Hold(GameInput.Down, 1.2);
        GD.Print($"roofs: down prompt '{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(0.8);
        GD.Print($"roofs: after climbing down zone={world.Local.Zone} kind={city.Zones[world.Local.Zone].Kind}");
    }
}
