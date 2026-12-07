namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Checks the follow camera inside buildings: the smallest house, the biggest multi row building and both manor floors, each from the far left, the middle, the far right, the back and the front, then a walk across a room. Prints whether the view stays inside the zone.</summary>
    private async Task IndoorCam(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(10f);
        List<BuildingInfo> ordinary = city.Buildings.Where(b => !b.IsManor && b.Rooms.Count > 0).ToList();
        BuildingInfo house = ordinary.Where(b => b.Type == BuildingType.House).OrderBy(b => city.Zones[b.Rooms[0]].Width * city.Zones[b.Rooms[0]].Height).First();
        BuildingInfo big = ordinary.OrderByDescending(b => city.Zones[b.Rooms[0]].Sections.Max(s => s.Row)).ThenByDescending(b => city.Zones[b.Rooms[0]].Width * city.Zones[b.Rooms[0]].Height).First();
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        List<(string Name, BuildingInfo Building, ZoneInfo Floor)> spots =
        [
            ("house", house, city.Zones[house.Rooms[0]]),
            ("big", big, city.Zones[big.Rooms[0]]),
            ("manor0", manor, city.Zones[manor.Rooms[0]]),
            ("manor1", manor, city.Zones[manor.Rooms[1]]),
        ];
        foreach ((string name, BuildingInfo building, ZoneInfo floor) in spots)
        {
            world.DebugClearZombies(building.Id);
            foreach (Doorway doorway in floor.Doorways)
            {
                world.DebugOpenDoor(doorway.DoorId);
            }

            GD.Print($"indoorcam {name}: {building.Type} {building.Name}, {floor.Width:0}x{floor.Height:0}, rooms {floor.Sections.Count}, rows {floor.Sections.Max(s => s.Row) + 1}");
            Rect2 fl = floor.Floor;
            (string Label, Vector2 At)[] views =
            [
                ("left", new Vector2(fl.Position.X + 30f, (fl.Position.Y + fl.End.Y) / 2f)),
                ("middle", new Vector2(floor.Width / 2f, (fl.Position.Y + fl.End.Y) / 2f)),
                ("right", new Vector2(fl.End.X - 30f, (fl.Position.Y + fl.End.Y) / 2f)),
                ("back", new Vector2(floor.Width / 2f, fl.Position.Y + 18f)),
                ("front", new Vector2(floor.Width / 2f, fl.End.Y - 18f)),
                ("backleft", new Vector2(fl.Position.X + 24f, fl.Position.Y + 18f)),
                ("frontright", new Vector2(fl.End.X - 24f, fl.End.Y - 18f)),
            ];
            foreach ((string label, Vector2 at) in views)
            {
                world.DebugTeleport(floor.Id, OpenSpot(floor, at));
                await Wait(1.0);
                ReportView(world, floor, $"{name}_{label}");
                Shot($"indoorcam_{name}_{label}");
            }
        }

        // A walk along the biggest open lane of the small house, then toward the front.
        ZoneInfo room = spots[0].Floor;
        float lane = BestLane(room);
        world.DebugTeleport(room.Id, new Vector2(room.Floor.Position.X + 24f, lane));
        await Wait(0.8);
        Input.ActionPress(GameInput.Right);
        for (int i = 0; i < 6; i++)
        {
            await Wait(0.7);
            ReportView(world, room, $"walk{i}");
            Shot($"indoorcam_walk{i}");
        }

        Input.ActionRelease(GameInput.Right);
        Input.ActionPress(GameInput.Down);
        for (int i = 0; i < 3; i++)
        {
            await Wait(0.7);
            ReportView(world, room, $"walkdown{i}");
            Shot($"indoorcam_walkdown{i}");
        }

        Input.ActionRelease(GameInput.Down);
    }

    private void ReportView(GameWorld world, ZoneInfo floor, string label)
    {
        Vector2 center = world.DebugCameraCenter;
        Vector2 player = world.Local.Position;
        bool void_ = center.X - 320f < -0.5f || center.X + 320f > floor.Width + 0.5f || center.Y - 180f < -0.5f || center.Y + 180f > floor.Height + 0.5f;
        bool small = floor.Width < 640f || floor.Height < 360f;
        GD.Print($"  {label}: player {player.X:0},{player.Y:0} camera {center.X:0},{center.Y:0} view x {center.X - 320f:0}..{center.X + 320f:0} of {floor.Width:0}, y {center.Y - 180f:0}..{center.Y + 180f:0} of {floor.Height:0}{(void_ ? (small ? " (zone smaller than the view)" : " VOID SHOWN") : string.Empty)}");
    }

    private static Vector2 OpenSpot(ZoneInfo zone, Vector2 wanted)
    {
        for (int radius = 0; radius < 200; radius += 6)
        {
            for (int angle = 0; angle < 360; angle += 30)
            {
                Vector2 point = wanted + (Vector2.FromAngle(Mathf.DegToRad(angle)) * radius);
                if (zone.CanStand(point) && zone.CanStand(point + new Vector2(10f, 0f)) && zone.CanStand(point - new Vector2(10f, 0f)))
                {
                    return point;
                }
            }
        }

        return wanted;
    }

    private static float BestLane(ZoneInfo zone)
    {
        float best = zone.Floor.Position.Y + 60f;
        float reach = -1f;
        for (float y = zone.Floor.Position.Y + 12f; y < zone.Floor.End.Y - 12f; y += 6f)
        {
            float x = zone.Floor.Position.X + 24f;
            while (x < zone.Floor.End.X - 24f && zone.CanStand(new Vector2(x, y)) && zone.CanStand(new Vector2(x, y + 6f)))
            {
                x += 6f;
            }

            if (x > reach)
            {
                reach = x;
                best = y;
            }
        }

        return best;
    }
}
