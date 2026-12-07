namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Recruits two survivors into the party, walks them through a gate, lets them fight a zombie and then rides a handcar in the subway and a boat in the large sewer, with screenshots.</summary>
    private async Task PartyTour(GameWorld world)
    {
        CityMap city = world.City;
        int joined = world.DebugRecruitParty(2);
        await Wait(1.0);
        GD.Print($"party recruited={joined} roster={world.Survivors.Count} members={world.PartyActors.Count}: {world.DebugPartySummary()}");
        Shot("party_spawn");

        Input.ActionPress(GameInput.Right);
        await Wait(2.5);
        Shot("party_follow");
        Input.ActionRelease(GameInput.Right);
        await Wait(0.8);
        GD.Print($"after walking: {world.DebugPartySummary()} local={world.Local.Position}");
        Shot("party_follow_stop");

        BuildingInfo building = city.Buildings.First(b => !b.IsManor && b.Street == world.Local.Zone && city.Zones[b.Rooms[0]].IsRoom);
        GateInfo front = city.Gates[building.FrontGate];
        world.HostEnsureSpawned(building);
        world.DebugClearZombies(building.Id);
        world.DebugTeleport(building.Street, new Vector2(building.DoorX - 90, CityMap.LaneY));
        world.DebugTeleportParty(building.Street, new Vector2(building.DoorX - 90, CityMap.LaneY));
        await Wait(0.6);
        world.DebugOpenDoor(front.DoorId);
        world.DebugGate(building.FrontGate);
        await Wait(0.3);
        GD.Print($"leader inside {city.Zones[world.Local.Zone].Name}; party right after: {world.DebugPartySummary()}");
        Shot("party_gate_before");
        await Wait(3.0);
        GD.Print($"party 3 s later: {world.DebugPartySummary()}");
        Shot("party_gate_arrived");
        await Wait(1.5);
        Shot("party_inside");

        GateInfo back = city.Other(front);
        world.DebugGate(back.Id);
        await Wait(4.5);
        GD.Print($"back outside: {world.DebugPartySummary()}");
        int zone = world.Local.Zone;
        Vector2 at = world.Local.Position;
        world.DebugSpawnAt(zone, at + new Vector2(150, 0), 1);
        await Wait(1.5);
        Shot("party_fight_start");
        GD.Print($"zombies near: {world.ZombiesInZone(zone).Count(z => z.Alive)} chasing {string.Join(",", world.ZombiesInZone(zone).Where(z => z.Alive).Select(z => z.TargetPeer))}");
        await Wait(2.0);
        Shot("party_fight");
        await Wait(5.0);
        GD.Print($"fight over: alive={world.ZombiesInZone(zone).Count(z => z.Alive)} party={world.DebugPartySummary()}");
        Shot("party_fight_done");

        await Tap(GameInput.Party);
        GD.Print($"hold toggled: {string.Join(",", world.LocalParty().Select(m => $"{m.Name}:{m.Holding}"))}");
        Input.ActionPress(GameInput.Right);
        await Wait(1.5);
        Input.ActionRelease(GameInput.Right);
        Shot("party_hold");
        await Tap(GameInput.Party);
        GD.Print($"follow again: {string.Join(",", world.LocalParty().Select(m => $"{m.Name}:{m.Holding}"))}");

        PartyActor first = world.PartyActors.Values.OrderBy(a => a.Id).First();
        first.Hurt(500f, 1f);
        await Wait(0.8);
        GD.Print($"downed {first.MemberName}: down={first.Down} hp={first.Health}");
        Shot("party_down");
        world.Hud.TogglePeople();
        await Wait(0.5);
        Shot("party_people");
        world.Hud.TogglePeople();

        world.Campaign.AddProject(BaseProjects.Handcar);
        world.Campaign.AddProject(BaseProjects.Boatyard);
        ZoneInfo subway = city.Zones[city.TunnelInto(District.Downtown)];
        await Ride(world, subway, "party_handcar");
        ZoneInfo sewer = city.Zones[city.TunnelInto(District.Waterfront)];
        await Ride(world, sewer, "party_boat");
        ZoneInfo plainSewer = city.Zones[city.TunnelInto(District.Military)];
        await Ride(world, plainSewer, "party_sewer_walk");
    }

    private async Task Ride(GameWorld world, ZoneInfo tunnel, string shot)
    {
        Vector2 start = new(420f, tunnel.Floor.GetCenter().Y);
        world.DebugTeleport(tunnel.Id, start);
        world.DebugTeleportParty(tunnel.Id, start);
        await Wait(0.8);
        Shot($"{shot}_standing");
        Input.ActionPress(GameInput.Right);
        float before = world.Local.Position.X;
        await Wait(1.0);
        float moved = world.Local.Position.X - before;
        Shot(shot);
        await Wait(0.6);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"{tunnel.Name} {tunnel.Access}: ride={world.Local.Ride} factor={world.Local.SpeedFactor} moved {moved:0} px in 1 s; party {world.DebugPartySummary()}");
    }
}
