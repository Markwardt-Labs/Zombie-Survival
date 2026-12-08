namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Checks which rooms of a floor the player sees: next to a shut door, the same door open, standing in the doorway and in the middle row of a three row building, with walkers placed in the rooms beyond. Prints the rooms seen and how many zombies are drawn, and takes screenshots.</summary>
    private async Task RoomSightTour(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(10f);
        ZoneInfo two = city.Zones.Where(z => z.IsRoom && z.Sections.Max(s => s.Row) == 1 && z.Sections.Count(s => s.Row == 0) >= 3 && z.Level == 0 && !z.Doorways.All(d => d.Horizontal)).OrderBy(z => z.Id).First();
        ZoneInfo three = city.Zones.Where(z => z.IsRoom && z.Sections.Max(s => s.Row) == 2 && z.Level == 0).OrderBy(z => z.Id).First();

        RoomSight sight = new(two.Sections, two.Doorways);
        int index = two.Doorways.FindIndex(d => !d.Horizontal);
        Doorway door = two.Doorways[index];
        PrepareFloor(world, two);
        RoomSection beyond = two.Sections[sight.SecondSide(index)];
        world.DebugSpawnAt(two.Id, OpenSpot(two, new Vector2((beyond.X0 + beyond.X1) / 2f, (beyond.Y0 + beyond.Y1) / 2f)), 3, false);
        world.DebugSpawnAt(two.Id, OpenSpot(two, new Vector2(door.X - 90f, door.Y)), 1, false);
        Vector2 beside = OpenSpot(two, new Vector2(door.X - 60f, door.Y));
        world.DebugTeleport(two.Id, beside);
        world.DebugCloseDoor(door.DoorId);
        await Wait(1.0);
        Report(world, two, "two rows, door shut");
        Shot("roomsight_closed");
        world.DebugOpenDoor(door.DoorId);
        await Wait(0.6);
        Report(world, two, "two rows, door open");
        Shot("roomsight_open");
        world.DebugTeleport(two.Id, new Vector2(door.X, door.Y));
        await Wait(0.6);
        Report(world, two, "two rows, standing in the doorway");
        Shot("roomsight_gap");

        int frontIndex = two.Doorways.FindIndex(d => !d.Horizontal && d.To >= two.Floor.End.Y - 0.5f);
        Doorway front = two.Doorways[frontIndex];
        world.DebugCloseDoor(front.DoorId);
        world.DebugTeleport(two.Id, new Vector2(front.X - ZoneInfo.PartitionHalf - 1f, two.Floor.End.Y - 1f));
        await Wait(0.8);
        Report(world, two, "two rows, front row, flush against a shut partition at the front wall");
        Shot("roomsight_corner_left");
        world.DebugTeleport(two.Id, new Vector2(front.X + ZoneInfo.PartitionHalf + 1f, two.Floor.End.Y - 1f));
        await Wait(0.8);
        Shot("roomsight_corner_right");

        PrepareFloor(world, three);
        RoomSight threeSight = new(three.Sections, three.Doorways);
        int middle = three.Sections.FindIndex(s => s.Row == 1);
        RoomSection room = three.Sections[middle];
        int cross = Enumerable.Range(0, three.Doorways.Count).First(i => three.Doorways[i].Horizontal && threeSight.SecondSide(i) == middle);
        foreach (int other in new[] { threeSight.FirstSide(cross), three.Sections.FindIndex(s => s.Row == 2 && s.X0 == room.X0) })
        {
            RoomSection target = three.Sections[other];
            world.DebugSpawnAt(three.Id, OpenSpot(three, new Vector2((target.X0 + target.X1) / 2f, (target.Y0 + target.Y1) / 2f)), 2, false);
        }

        world.DebugTeleport(three.Id, OpenSpot(three, new Vector2((room.X0 + room.X1) / 2f, (room.Y0 + room.Y1) / 2f)));
        world.DebugCloseDoor(three.Doorways[cross].DoorId);
        await Wait(1.0);
        Report(world, three, "three rows, middle row, doors shut");
        Shot("roomsight_three_shut");
        world.DebugOpenDoor(three.Doorways[cross].DoorId);
        await Wait(0.6);
        Report(world, three, "three rows, middle row, back door open");
        Shot("roomsight_three_open");
    }

    private static void PrepareFloor(GameWorld world, ZoneInfo floor)
    {
        world.DebugClearZombies(floor.BuildingId);
        foreach (Doorway doorway in floor.Doorways)
        {
            world.DebugCloseDoor(doorway.DoorId);
        }
    }

    private static void Report(GameWorld world, ZoneInfo floor, string label)
    {
        ZoneView view = world.EnsureView(floor.Id);
        string rooms = string.Join(' ', Enumerable.Range(0, floor.Sections.Count).Select(i => view.SectionSeen(i) ? "seen" : "dark"));
        GD.Print($"roomsight {label}: rooms [{rooms}], zombies drawn {world.DebugDrawnZombies(floor.Id)} of {world.ZombiesInZone(floor.Id).Count}, player {world.Local.Position.X:0},{world.Local.Position.Y:0}");
    }
}
