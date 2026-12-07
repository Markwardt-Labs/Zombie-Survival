namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Prints the collider audit of every street and room prop kind, then walks the player into a street prop and a room prop from the front with the blockers drawn, and takes screenshots.</summary>
    private async Task ColliderWalk(GameWorld world)
    {
        foreach (StreetPropDef def in StreetPropCatalog.All.OrderBy(d => d.Id))
        {
            Rect2 rect = StreetRect(def);
            GD.Print($"audit street {def.Id} sprite={def.Width}x{def.Height} foot={def.FootWidth}x{def.FootDepth} blocks={def.Blocks} rect={rect}");
        }

        foreach (PropDef def in PropCatalog.All.OrderBy(d => d.Id))
        {
            GD.Print($"audit room {def.Id} placement={def.Placement} sprite={def.Width}x{def.Height} depth={def.FootDepth} blocks={def.Blocks} container={def.Container}");
        }

        world.DebugShowBlockers();
        ZoneInfo street = world.City.Zones[2];
        string[] kinds = ["car_sedan", "dumpster", "bench", "bus_stop"];
        foreach (string kind in kinds)
        {
            StreetProp? prop = street.StreetProps.FirstOrDefault(p => p.Id == kind && p.Position.Y > CityMap.LaneY);
            if (prop == null)
            {
                continue;
            }

            world.DebugTeleport(street.Id, new Vector2(prop.Position.X, Math.Min(prop.Position.Y + 60f, CityMap.FloorBottom - 4f)));
            await Wait(1.0);
            await Hold(GameInput.Up, 1.5);
            GD.Print($"collider walk {kind} prop={prop.Position} player={world.Local.Position}");
            Shot($"colliders_street_{kind}");
        }

        BuildingInfo building = world.City.Buildings.First(b => b.Type == BuildingType.House && b.Street > 0);
        ZoneInfo room = world.City.Zones[building.Rooms[0]];
        world.DebugClearZombies(building.Id);
        PlacedProp? table = room.Props.FirstOrDefault(p => p.Def.Placement == PropPlacement.Floor && p.Def.Blocks);
        if (table != null)
        {
            world.DebugTeleport(room.Id, new Vector2(table.X, Math.Min(table.FootY + 50f, room.Floor.End.Y - 4f)));
            await Wait(1.0);
            await Hold(GameInput.Up, 1.2);
            GD.Print($"collider walk {table.Def.Id} prop=({table.X},{table.FootY}) player={world.Local.Position}");
            Shot($"colliders_room_{table.Def.Id}");
        }
    }

    private static Rect2 StreetRect(StreetPropDef def)
        => Colliders.Of(def, Vector2.Zero);
}
