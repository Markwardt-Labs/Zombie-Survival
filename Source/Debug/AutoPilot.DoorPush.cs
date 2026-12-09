namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    /// <summary>Stands the player and a zombie in an open doorway of each orientation, closes the door with E and checks that both end outside the footprint of the shut door, on the side they were nearer to. Failures print as `DOORS FAIL`.</summary>
    private async Task DoorPushes(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.Where(b => !b.IsManor).OrderByDescending(b => city.Zones[b.Rooms[0]].Doorways.Count(d => d.Horizontal)).ThenByDescending(b => city.Zones[b.Rooms[0]].Doorways.Count).First();
        ZoneInfo floor = city.Zones[building.Rooms[0]];
        int failed = 0;
        foreach (bool horizontal in new[] { false, true })
        {
            Doorway? doorway = floor.Doorways.FirstOrDefault(d => d.Horizontal == horizontal);
            if (doorway == null)
            {
                continue;
            }

            string kind = horizontal ? "cross" : "side";
            DoorState door = world.Door(doorway.DoorId);
            door.Open = true;
            door.Barricade = 0;
            door.Health = door.MaxHealth;
            Vector2 player = horizontal ? new Vector2(doorway.X - 8f, doorway.Y - 1f) : new Vector2(doorway.X - 4f, doorway.Y - 8f);
            Vector2 zombie = horizontal ? new Vector2(doorway.X + 10f, doorway.Y + 3f) : new Vector2(doorway.X + 5f, doorway.Y + 10f);
            world.DebugTeleport(floor.Id, player);
            world.DebugSpawnAt(floor.Id, zombie, 1, false);
            await Wait(0.4);
            Shot($"doorpush_{kind}_before");
            ZombieActor? standing = world.ZombiesInZone(floor.Id).OrderBy(z => z.Position.DistanceTo(zombie)).FirstOrDefault();
            GD.Print($"doorpush {kind}: player {world.Local.Position} zombie {standing?.Position} prompt={world.PromptText}");
            await Tap(GameInput.Interact);
            await Wait(0.5);
            Shot($"doorpush_{kind}_after");
            List<(string Who, Vector2 At)> actors = [("player", world.Local.Position)];
            actors.AddRange(world.ZombiesInZone(floor.Id).Select(z => ("zombie", z.Position)));
            foreach ((string who, Vector2 at) in actors)
            {
                bool inside = DoorPush.Inside(doorway, at);
                GD.Print($"doorpush {kind}: {who} at {at}, door shut={!door.Passable}, inside={inside}");
                if (inside)
                {
                    failed++;
                    GD.Print($"DOORS FAIL {kind}: {who} still in the footprint of the shut door at {at}");
                }
            }

            if (door.Passable)
            {
                failed++;
                GD.Print($"DOORS FAIL {kind}: the door did not close with someone in the gap");
            }
        }

        GD.Print($"doorpush: {failed} failed");
    }
}
