namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static string Bag(GameWorld world)
        => string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"));

    private static int SlotOf(GameWorld world, string id)
        => Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == id);

    private static string Describe(IEnumerable<ZombieActor> zombies)
        => string.Join(" ", zombies.Select(z => $"{z.Kind}@{z.Position.X:0}{(z.Lured ? "L" : string.Empty)}{(z.Rooted ? "R" : string.Empty)}/{z.State}"));

    /// <summary>Tries the bag gadgets: the whistle and a firecracker lure zombies, a flare lights a dark tunnel and dazzles, a map fragment names a building, locked containers show their prompts and open, and the stairs prompt stops hiding unsearched furniture.</summary>
    private async Task Gadgets(GameWorld world)
    {
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        int street = city.StartZone;
        world.DebugTeleport(street, new Vector2(1500, lane));
        await Wait(1.0);

        // Whistle: wandering zombies 250 to 600 px away come to the player, one beyond 700 px does not.
        world.DebugGive("whistle", 1);
        List<ZombieActor> crowd = [];
        foreach (float offset in new[] { 260f, 420f, 590f, -480f, 900f })
        {
            crowd.Add(world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1500 + offset, lane)));
        }

        await Wait(0.3);
        GD.Print($"whistle before: {Describe(crowd)}");
        world.UseSlot(SlotOf(world, "whistle"));
        await Wait(0.6);
        Shot("gadgets_whistle_blown");
        await Wait(4.0);
        GD.Print($"whistle after 4.6 s: {Describe(crowd)} player@{world.Local.Position.X:0}");
        Shot("gadgets_whistle_walking");
        world.DebugHeal();
        await Wait(7.0);
        world.DebugHeal();
        await Wait(7.0);
        GD.Print($"whistle after 19 s (lured zombies lose interest): {Describe(crowd)}");
        foreach (ZombieActor zombie in crowd)
        {
            zombie.TakeHit(9999f, Vector2.Zero, -1);
        }

        world.DebugHeal();
        // Firecracker: lands 160 px ahead, the bang draws the zombies to it, not to the player.
        await Hold(GameInput.Right, 0.15);
        world.DebugGive("firecracker", 3);
        Vector2 here = world.Local.Position;
        List<ZombieActor> others = [];
        foreach (float offset in new[] { -380f, -300f, 330f })
        {
            others.Add(world.SpawnZombie(ZombieKind.Walker, street, new Vector2(here.X + offset, lane)));
        }

        await Wait(0.2);
        world.UseSlot(SlotOf(world, "firecracker"));
        await Wait(0.3);
        Shot("gadgets_firecracker_flight");
        await Wait(0.4);
        Shot("gadgets_firecracker_bang");
        await Wait(5.0);
        GD.Print($"firecracker thrown from x={here.X:0}, zombies now: {Describe(others)}");
        Shot("gadgets_firecracker_lured");
        foreach (ZombieActor zombie in others)
        {
            zombie.TakeHit(9999f, Vector2.Zero, -1);
        }

        world.DebugHeal();
        // Flare in the dark of a tunnel: lights it red, a stalker comes, a chaser loses track.
        ZoneInfo tunnel = city.Zones.First(z => z.Kind == ZoneKind.Tunnel);
        world.DebugTeleport(tunnel.Id, new Vector2(Math.Min(900f, tunnel.Width / 2f), CityMap.LaneY));
        await Wait(1.2);
        Shot("gadgets_tunnel_dark");
        world.DebugGive("flare", 2);
        world.UseSlot(SlotOf(world, "flare"));
        await Wait(1.2);
        Shot("gadgets_flare_tunnel");
        ZombieActor stalker = world.SpawnZombie(ZombieKind.Stalker, tunnel.Id, new Vector2(world.Local.Position.X + 330f, CityMap.LaneY));
        ZombieActor chaser = world.SpawnZombie(ZombieKind.Walker, tunnel.Id, new Vector2(world.Local.Position.X + 170f, CityMap.LaneY));
        chaser.Aggro = true;
        await Wait(0.2);
        GD.Print($"flare: {world.Flares.Count} burning for {world.Flares.FirstOrDefault()?.Left:0} s; before: {Describe([stalker, chaser])}");
        await Wait(3.5);
        GD.Print($"flare: after 3.7 s: {Describe([stalker, chaser])}");
        Shot("gadgets_flare_tunnel_zombies");
        stalker.TakeHit(9999f, Vector2.Zero, -1);
        chaser.TakeHit(9999f, Vector2.Zero, -1);
        await Wait(1.0);

        world.DebugHeal();
        // A flare in the street at night.
        world.DebugTeleport(street, new Vector2(1500, lane));
        await Wait(0.8);
        world.UseSlot(SlotOf(world, "flare"));
        await Wait(1.4);
        Shot("gadgets_flare_street");

        world.DebugHeal();
        // Map fragment.
        world.DebugGive("mapfragment", 1);
        world.UseSlot(SlotOf(world, "mapfragment"));
        await Wait(0.8);
        Shot("gadgets_map");
        GD.Print($"map used, left={world.Local.Bag.CountOf("mapfragment")}");

        await LockedContainers(world);
        await StairsPriority(world);
    }

    private async Task LockedContainers(GameWorld world)
    {
        CityMap city = world.City;
        (ZoneInfo Room, ContainerInfo Container)? locked = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Id != city.Zones[city.StartZone].Id)
            .SelectMany(z => z.Containers.Select(c => (Room: z, Container: c)))
            .Where(p => world.LockOf(p.Room, p.Container) == LockKind.Pick && p.Room.Containers.Count(c => world.LockOf(p.Room, c) == LockKind.Pick) == 1)
            .Cast<(ZoneInfo, ContainerInfo)?>().FirstOrDefault();
        if (locked == null)
        {
            GD.Print("no locked container found");
            return;
        }

        (ZoneInfo room, ContainerInfo container) = locked.Value;
        world.DebugTeleport(room.Id, container.UsePoint);
        await Wait(0.8);
        GD.Print($"locked {container.Name} in {room.Name}: prompt without tools '{world.PromptText}'");
        Shot("gadgets_locked_prompt");
        world.DebugGive("crowbar", 1);
        world.UseSlot(SlotOf(world, "crowbar"));
        await Wait(0.5);
        GD.Print($"with a crowbar in hand: '{world.PromptText}'");
        Shot("gadgets_locked_force");
        world.DebugGive("lockpick", 1);
        await Wait(0.5);
        GD.Print($"with a lockpick set: '{world.PromptText}'");
        Shot("gadgets_locked_pick");
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
        await Wait(0.15);
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
        await Wait(2.5);
        Shot("gadgets_locked_picking");
        await Wait(3.5);
        GD.Print($"after picking: prompt='{world.PromptText}' bag={Bag(world)}");
        Shot("gadgets_locked_opened");

        (ZoneInfo Room, ContainerInfo Container)? safe = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor)
            .SelectMany(z => z.Containers.Where(c => c.Kind == ContainerKind.Safe).Select(c => (Room: z, Container: c)))
            .Cast<(ZoneInfo, ContainerInfo)?>().FirstOrDefault();
        if (safe == null)
        {
            GD.Print("no safe found");
            return;
        }

        (ZoneInfo safeRoom, ContainerInfo safeContainer) = safe.Value;
        string keyId = LockPlan.KeyFor(world.Seed, safeRoom.Id, safeContainer.Id);
        world.DebugTeleport(safeRoom.Id, safeContainer.UsePoint);
        await Wait(0.8);
        GD.Print($"safe in {safeRoom.Name}: prompt '{world.PromptText}' (needs {keyId}), key planted at {string.Join(";", world.KeyPlacements.Where(k => k.Value == keyId && world.City.Zones[k.Key.Zone].District == safeRoom.District).Select(k => $"{k.Key.Zone}:{k.Key.Container}"))}");
        Shot("gadgets_safe_prompt");
        world.DebugGive("lockpick", 1);
        await Wait(0.4);
        GD.Print($"safe with only a lockpick: '{world.PromptText}'");
        world.DebugGive(keyId, 1);
        await Wait(0.5);
        GD.Print($"safe with the key: '{world.PromptText}'");
        Shot("gadgets_safe_key");
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
        await Wait(0.15);
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
        await Wait(2.2);
        GD.Print($"after the safe: bag={Bag(world)}");
        Shot("gadgets_safe_opened");
    }

    private async Task StairsPriority(GameWorld world)
    {
        CityMap city = world.City;
        List<(ZoneInfo Room, ContainerInfo Container, GateInfo Gate)> overlaps = [];
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
        {
            foreach (GateInfo gate in room.Gates.Where(g => g.IsStairs))
            {
                foreach (ContainerInfo container in room.Containers.Where(c => room.NearGate(gate, c.UsePoint) && ContainerReach.Reaches(c.UsePoint, room.Props[c.PropIndex].Def.Width, c.UsePoint)))
                {
                    overlaps.Add((room, container, gate));
                }
            }
        }

        GD.Print($"stairs overlapping a container window: {overlaps.Count}; Doyle Inn rooms: {string.Join(",", city.Buildings.Where(b => b.Name == "Doyle Inn" || b.CustomName == "Doyle Inn").SelectMany(b => b.Rooms))}");
        foreach ((ZoneInfo room, ContainerInfo container, GateInfo gate) in overlaps.Take(3))
        {
            world.DebugTeleport(room.Id, container.UsePoint);
            await Wait(0.6);
            GD.Print($"stairs overlap in {room.Name} (zone {room.Id}) with {container.Name}: prompt '{world.PromptText}'");
            if (overlaps.IndexOf((room, container, gate)) == 0)
            {
                Shot("gadgets_stairs_container");
            }
        }
    }
}
