namespace Markwardt.ZombieSurvival;

/// <summary>Reads what already covers the walls and floors of the manor, so its keepsakes only take what is free.</summary>
public static class ManorHomeSpaces
{
    /// <summary>Returns the rectangle a base prop is painted in, with a little over it for its smoke or sparks.</summary>
    public static Rect2 BaseRect(BaseSpot spot)
    {
        BasePropInfo info = spot.Info;
        float over = info.Fx == BaseFx.None ? 0f : 10f;
        float top = info.Stand switch
        {
            BaseStand.Wall => ZoneInfo.FloorTop - info.Height - info.Hang,
            BaseStand.Flat => spot.Foot.Y - (info.Height / 2f),
            _ => spot.Foot.Y - info.Height - over,
        };
        float height = info.Stand == BaseStand.Floor ? info.Height + over : info.Height;
        return new Rect2(spot.Foot.X - (info.Width / 2f), top, info.Width, height);
    }

    /// <summary>Returns the rooms of both floors of the manor with the base props and the contract board in them. They are laid out together, so a keepsake the ground floor has no wall for goes upstairs and every machine agrees, whichever floor it shows.</summary>
    public static List<ManorRoomSpace> Rooms(CityMap city, IReadOnlyList<BaseSpot> spots, Func<ZoneInfo, float?> board, Func<ZoneInfo, Vector2?>? catches = null)
    {
        List<ManorRoomSpace> rooms = [];
        int number = 0;
        foreach (int id in city.Buildings[city.Manor.BuildingId].Rooms)
        {
            ZoneInfo floor = city.Zones[id];
            List<Rect2> wall = RoomFittings.Taken(floor, WallDecorRules.Offsets(floor), [], true);
            List<Rect2> ground = [];
            foreach (Doorway doorway in floor.Doorways)
            {
                wall.Add(new Rect2(doorway.X - 20f, 0f, 40f, ZoneInfo.FloorTop));
                ground.Add(new Rect2(doorway.X - 30f, doorway.Y - doorway.HalfWidth - 6f, 60f, (doorway.HalfWidth * 2f) + 12f));
            }

            foreach (PlacedProp prop in floor.Props.Where(p => p.Def.Placement != PropPlacement.Wall))
            {
                ground.Add(prop.Def.Placement == PropPlacement.Flat
                    ? new Rect2(prop.X - (prop.Def.Width / 2f), prop.FootY - (prop.Def.Height / 2f), prop.Def.Width, prop.Def.Height)
                    : new Rect2(prop.X - (prop.Def.Width / 2f), prop.FootY - 20f, prop.Def.Width, 26f));
            }

            foreach (GateInfo gate in floor.Gates.Where(g => g.Side == GateSide.North))
            {
                ground.Add(new Rect2(gate.Position - 30f, ZoneInfo.FloorTop, 60f, 30f));
            }

            foreach (BaseSpot spot in spots.Where(s => s.Zone == id))
            {
                Rect2 drawn = BaseRect(spot);
                wall.Add(drawn);
                if (spot.Info.Stand != BaseStand.Wall)
                {
                    ground.Add(spot.Info.Stand == BaseStand.Flat ? drawn : new Rect2(drawn.Position.X, spot.Foot.Y - 20f, drawn.Size.X, 28f));
                }
            }

            if (board(floor) is { } x)
            {
                wall.Add(new Rect2(x - 34f, 0f, 68f, ZoneInfo.FloorTop));
            }

            if (catches?.Invoke(floor) is { } hung)
            {
                wall.Add(CatchWall.Rect(hung));
            }

            foreach (RoomSection section in floor.Sections)
            {
                rooms.Add(new ManorRoomSpace(id, number++, section.X0, section.X1, wall, ground));
            }
        }

        return rooms;
    }
}
