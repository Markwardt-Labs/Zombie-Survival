namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Walks the player sideways into the side of a street locker and into a partition wall, with the blockers drawn, and takes a screenshot of the foot only stop of the old rule next to the body stop of the new one.</summary>
    private async Task BodyWalk(GameWorld world)
    {
        world.DebugShowBlockers();
        string[] kinds = ["bus_locker", "emergency_locker", "maint_box", "utility_box", "street_vending", "dumpster"];
        foreach ((ZoneInfo street, StreetProp prop) in kinds.SelectMany(k => world.City.Zones.Where(z => z.IsStreetLike).Select(z => (Street: z, Prop: z.StreetProps.FirstOrDefault(p => p.Id == k && z.CanStandBody(new Vector2(p.Position.X - 60f, p.Position.Y), true))))).Where(t => t.Prop != null).Select(t => (t.Street, t.Prop!)).Take(1))
        {
            Rect2 blocker = Colliders.Of(StreetPropCatalog.Get(prop.Id), prop.Position);
            float row = prop.Position.Y - 1f;
            world.DebugTeleport(street.Id, new Vector2(blocker.Position.X - 50f, row));
            await Wait(1.0);
            await Hold(GameInput.Right, 1.6);
            GD.Print($"body walk {prop.Id} blocker={blocker} player={world.Local.Position} gap={blocker.Position.X - world.Local.Position.X}");
            Shot("bodywalk_locker_body");
            world.DebugTeleport(street.Id, new Vector2(blocker.Position.X - 0.5f, row));
            await Wait(0.6);
            GD.Print($"body walk {prop.Id} old foot only stop at {world.Local.Position}");
            Shot("bodywalk_locker_footonly");
        }

        foreach (BuildingInfo building in world.City.Buildings.Where(b => b.Rooms.Count > 0))
        {
            ZoneInfo room = world.City.Zones[building.Rooms[0]];
            Doorway? doorway = room.Doorways.FirstOrDefault(d => !d.Horizontal && d.Y - d.HalfWidth - d.From > 30f);
            if (doorway == null)
            {
                continue;
            }

            world.DebugClearZombies(building.Id);
            float row = doorway.From + ((doorway.Y - doorway.HalfWidth - doorway.From) / 2f);
            world.DebugTeleport(room.Id, new Vector2(doorway.X - 60f, row));
            await Wait(1.0);
            await Hold(GameInput.Right, 1.6);
            GD.Print($"body walk partition x={doorway.X} player={world.Local.Position} gap={doorway.X - world.Local.Position.X}");
            Shot("bodywalk_partition_body");
            world.DebugTeleport(room.Id, new Vector2(doorway.X - ZoneInfo.PartitionHalf - 0.5f, row));
            await Wait(0.6);
            Shot("bodywalk_partition_footonly");
            break;
        }
    }
}
