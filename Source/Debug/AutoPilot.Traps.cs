namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Sets every sort of trap, shows the sprites, lets zombies walk into a bear trap and a tripwire, rings an alarm, checks the limit of six and picks a trap back up.</summary>
    private async Task Traps(GameWorld world)
    {
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        int street = city.StartZone;
        world.DebugTeleport(street, new Vector2(1500, lane));
        await Wait(1.0);
        foreach (string id in new[] { "beartrap", "spiketrap", "noisetrap", "tripwire", "tripwire" })
        {
            world.DebugGive(id, 1);
        }

        // Set a bear trap at 1500 and let the player step aside, then the rest in a row.
        world.UseSlot(SlotOf(world, "beartrap"));
        await Wait(0.3);
        world.DebugTeleport(street, new Vector2(1560, lane));
        world.UseSlot(SlotOf(world, "spiketrap"));
        await Wait(0.3);
        world.DebugTeleport(street, new Vector2(1640, lane));
        world.UseSlot(SlotOf(world, "tripwire"));
        await Wait(0.3);
        world.DebugTeleport(street, new Vector2(1720, lane));
        world.UseSlot(SlotOf(world, "tripwire"));
        await Wait(0.5);
        GD.Print($"traps set: {world.Traps.All.Count} ({string.Join(",", world.Traps.All.Select(t => t.Kind))}), bag={Bag(world)}");
        world.DebugTeleport(street, new Vector2(1600, lane));
        await Wait(0.8);
        Shot("traps_placed");

        // Zombies chase the player over the bear trap, the spike trap and the tripwires.
        world.DebugTeleport(street, new Vector2(1650, lane + 20));
        List<ZombieActor> chasers = [];
        for (int i = 0; i < 3; i++)
        {
            ZombieActor zombie = world.SpawnZombie(ZombieKind.Walker, street, new Vector2(1440 - (i * 30), lane + (i - 1) * 3));
            zombie.Aggro = true;
            chasers.Add(zombie);
        }

        await Wait(2.2);
        GD.Print($"zombies reach the traps: {Describe(chasers)} hp={string.Join(",", chasers.Select(z => z.Health.ToString("0", System.Globalization.CultureInfo.InvariantCulture)))}");
        Shot("traps_zombie_rooted");
        await Wait(1.2);
        Shot("traps_zombie_rooted2");
        GD.Print($"after 2.8 s: {Describe(chasers)} hp={string.Join(",", chasers.Select(z => z.Health.ToString("0", System.Globalization.CultureInfo.InvariantCulture)))} traps left={world.Traps.All.Count} ({string.Join(",", world.Traps.All.Select(t => $"{t.Kind}{(t.Sprung ? "!" : string.Empty)}"))})");
        await Wait(6.0);
        GD.Print($"after 8.8 s: {Describe(chasers)} traps left={world.Traps.All.Count}");
        foreach (ZombieActor zombie in chasers)
        {
            zombie.TakeHit(9999f, Vector2.Zero, -1);
        }

        world.DebugHeal();
        // Alarm: wanderers 300 px away walk to it.
        world.DebugTeleport(street, new Vector2(2200, lane));
        world.DebugGive("noisetrap", 1);
        List<ZombieActor> idlers = [];
        foreach (float offset in new[] { -330f, 280f, 410f })
        {
            idlers.Add(world.SpawnZombie(ZombieKind.Walker, street, new Vector2(2200 + offset, lane)));
        }

        await Wait(0.3);
        world.UseSlot(SlotOf(world, "noisetrap"));
        await Wait(0.2);
        world.DebugTeleport(street, new Vector2(2200, lane + 18));
        await Wait(3.0);
        GD.Print($"alarm rings: {Describe(idlers)}");
        Shot("traps_alarm");
        await Wait(8.0);
        GD.Print($"alarm 11 s: {Describe(idlers)}");
        foreach (ZombieActor zombie in idlers)
        {
            zombie.TakeHit(9999f, Vector2.Zero, -1);
        }

        world.DebugHeal();
        // The limit of six and picking one up.
        world.DebugTeleport(street, new Vector2(2600, lane));
        int before = world.Traps.CountOf(world.Local.PeerId);
        world.DebugGive("tripwire", 8);
        for (int i = 0; i < 8; i++)
        {
            world.UseSlot(SlotOf(world, "tripwire"));
            await Wait(0.15);
        }

        GD.Print($"traps of the player: {world.Traps.CountOf(world.Local.PeerId)} (was {before}), tripwires left in the bag: {world.Local.Bag.CountOf("tripwire")}");
        await Wait(0.8);
        GD.Print($"prompt at the traps: '{world.PromptText}'");
        Shot("traps_pickup_prompt");
        int held = world.Local.Bag.CountOf("tripwire");
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
        await Wait(0.15);
        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
        await Wait(0.8);
        GD.Print($"picked up: tripwires {held} -> {world.Local.Bag.CountOf("tripwire")}, traps now {world.Traps.CountOf(world.Local.PeerId)}");

        world.DebugHeal();
        // Room.
        BuildingInfo building = city.Buildings.First(b => !b.IsManor && b.Street == street && b.Rooms.Count > 0 && b.FrontGate >= 0);
        world.DebugGate(building.FrontGate);
        await Wait(0.8);
        world.DebugGive("beartrap", 1);
        world.UseSlot(SlotOf(world, "beartrap"));
        await Wait(0.5);
        Shot("traps_room");
    }
}
