namespace Markwardt.ZombieSurvival;

/// <summary>The pure, seeded plan of the flat marks on the floors of a building: what the place was used for and what the years have done to it. Only paint under everything else, from a stream of its own for each room.</summary>
public static class RoomFloorMarks
{
    /// <summary>Returns the marks of a floor of a building with a ruin from 0 to 3.</summary>
    public static IReadOnlyList<RoomFloorMark> Plan(ZoneInfo floor, BuildingType building, int ruin)
    {
        List<RoomFloorMark> marks = [];
        if (!floor.IsRoom || building == BuildingType.Manor)
        {
            return marks;
        }

        BuildingType kind = BuildingTypes.InteriorOf(building);
        foreach (RoomSection section in floor.Sections)
        {
            if (section.Type == RoomType.Manor)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(section.Seed, 9802);
            float left = section.X0 + ZoneInfo.SideWall + 4f;
            float right = section.X1 - ZoneInfo.SideWall - 4f;
            float top = Math.Max(section.Y0, ZoneInfo.FloorTop) + 8f;
            float bottom = section.Y1 - ZoneInfo.FrontWall - 4f;
            if (right - left < 60f || bottom - top < 40f)
            {
                continue;
            }

            void Add(RoomFloorMarkKind mark, float width, float height)
            {
                float w = Math.Min(width, right - left);
                float h = Math.Min(height, bottom - top);
                float x = MathF.Floor(left + (random.Float() * (right - left - w)));
                float y = MathF.Floor(top + (random.Float() * (bottom - top - h)));
                marks.Add(new RoomFloorMark(mark, new Rect2(x, y, w, h), random.Int(1, 1000000)));
            }

            switch (section.Type)
            {
                case RoomType.Bathroom or RoomType.Laundry:
                case RoomType.Kitchen when kind is BuildingType.Diner or BuildingType.Bakery or BuildingType.Bar:
                case RoomType.Medical when random.Chance(0.5f):
                    Add(RoomFloorMarkKind.Drain, 14f, 10f);
                    break;
                case RoomType.Garage:
                    Add(RoomFloorMarkKind.BayLines, 100f, 62f);
                    Add(RoomFloorMarkKind.OilStain, 34f, 16f);
                    Add(RoomFloorMarkKind.OilStain, 22f, 12f);
                    break;
                case RoomType.Workshop:
                    Add(RoomFloorMarkKind.Sawdust, 60f, 28f);
                    Add(RoomFloorMarkKind.HazardStripe, 70f, 5f);
                    break;
                case RoomType.Storage when kind is BuildingType.Warehouse or BuildingType.Supermarket or BuildingType.Hardware:
                    Add(RoomFloorMarkKind.BayLines, 90f, 54f);
                    Add(RoomFloorMarkKind.Scrapes, 54f, 22f);
                    break;
                case RoomType.Storage:
                    Add(RoomFloorMarkKind.Scrapes, 44f, 18f);
                    break;
                case RoomType.Sanctuary:
                    marks.Add(new RoomFloorMark(RoomFloorMarkKind.AisleRunner, new Rect2(MathF.Floor((section.X0 + section.X1) / 2f) - 15f, top - 6f, 30f, bottom - top + 6f), random.Int(1, 1000000)));
                    break;
                case RoomType.Hall or RoomType.Classroom when kind == BuildingType.School && random.Chance(0.4f):
                    Add(RoomFloorMarkKind.Hopscotch, 54f, 28f);
                    break;
                case RoomType.Lobby when kind == BuildingType.Bank:
                    Add(RoomFloorMarkKind.QueueLine, 90f, 4f);
                    break;
                case RoomType.Lobby or RoomType.Hall when kind is BuildingType.Theater or BuildingType.Hotel:
                    marks.Add(new RoomFloorMark(RoomFloorMarkKind.AisleRunner, new Rect2(MathF.Floor((section.X0 + section.X1) / 2f) - 12f, top - 6f, 24f, bottom - top + 6f), random.Int(1, 1000000)));
                    break;
                case RoomType.Shop when kind == BuildingType.Bakery:
                case RoomType.Kitchen when kind == BuildingType.Bakery:
                    Add(RoomFloorMarkKind.Flour, 54f, 24f);
                    break;
                case RoomType.Shop when kind == BuildingType.Hardware:
                    Add(RoomFloorMarkKind.Sawdust, 44f, 20f);
                    break;
                case RoomType.Shop when random.Chance(0.5f):
                    Add(RoomFloorMarkKind.QueueLine, 70f, 4f);
                    break;
            }

            if (ruin >= 1 && random.Chance(0.2f * ruin))
            {
                Add(RoomFloorMarkKind.Cracks, 56f, 30f);
            }

            if ((ruin >= 2 || floor.District == District.Waterfront) && random.Chance(0.25f))
            {
                Add(RoomFloorMarkKind.Puddle, 36f, 14f);
            }

            if (ruin >= 2 && section.Row == 0 && random.Chance(0.55f))
            {
                float x = MathF.Floor(left + (random.Float() * Math.Max(0f, right - left - 40f)));
                marks.Add(new RoomFloorMark(RoomFloorMarkKind.Rubble, new Rect2(x, ZoneInfo.FloorTop + 1f, 40f, 10f), random.Int(1, 1000000)));
            }
        }

        // A mat lies just inside each door to the street.
        foreach (GateInfo gate in floor.Gates.Where(g => g.Side == GateSide.South && !g.IsStairs))
        {
            marks.Add(new RoomFloorMark(RoomFloorMarkKind.Doormat, new Rect2(MathF.Floor(gate.Position) - 17f, floor.Height - ZoneInfo.FrontWall - 13f, 34f, 12f), (floor.Seed & 0xFFFF) + 1));
        }

        return marks;
    }
}
