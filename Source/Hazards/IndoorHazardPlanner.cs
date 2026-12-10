namespace Markwardt.ZombieSurvival;

/// <summary>
/// Picks which floors of the buildings have rotten boards or a sagging ceiling, from a random stream of its own for each floor, so nothing the city generates moves and old saves get the same hazards.
/// It runs after every other planner has put its pieces in the rooms, while nothing has been pushed about yet, so every machine and every load plans on the same ground.
/// A hazard only goes where the ground is clear all round it, away from every doorway, gate, container and piece of furniture, so it can always be walked around. None is put in the manor, on the starting street or in a left out building.
/// </summary>
public static class IndoorHazardPlanner
{
    private static readonly float[] floorChance = [0.12f, 0.24f, 0.38f, 0.5f];

    private static readonly float[] ceilingChance = [0.12f, 0.22f, 0.34f, 0.46f];

    /// <summary>The nearest a sagging ceiling hangs to the back wall, and the farthest.</summary>
    private static readonly float ceilingNear = 24f;

    private static readonly float ceilingFar = 76f;

    private static readonly int attempts = 36;

    private static readonly float hiddenShare = 0.35f;

    /// <summary>Returns the hazards of a city, leaving out the buildings that keep their own look.</summary>
    public static IReadOnlyList<IndoorHazard> Plan(CityMap city, IReadOnlySet<int> excluded)
    {
        List<IndoorHazard> hazards = [];
        foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor && b.Street != city.StartZone && !excluded.Contains(b.Id)).OrderBy(b => b.Id))
        {
            int ruin = Math.Clamp(building.Ruin, 0, 3);
            foreach (int id in building.Rooms)
            {
                ZoneInfo floor = city.Zones[id];
                if (!floor.IsRoom)
                {
                    continue;
                }

                SeededRandom random = SeededRandom.From(city.Seed, 9931, floor.Id);
                IndoorHazard? ceiling = random.Chance(ceilingChance[ruin]) ? Place(city, floor, random, IndoorHazardKind.Ceiling, null) : null;
                IndoorHazard? boards = random.Chance(floorChance[ruin]) ? Place(city, floor, random, IndoorHazardKind.Floor, ceiling) : null;
                if (ceiling != null)
                {
                    hazards.Add(ceiling);
                }

                if (boards != null)
                {
                    hazards.Add(boards);
                }
            }
        }

        return hazards;
    }

    private static IndoorHazard? Place(CityMap city, ZoneInfo floor, SeededRandom random, IndoorHazardKind kind, IndoorHazard? other)
    {
        // A ceiling shows against the back wall, so it only hangs over the back row of rooms.
        RoomSection[] sections = [.. floor.Sections.Where(s => kind == IndoorHazardKind.Floor || s.Row == 0)];
        if (sections.Length == 0)
        {
            return null;
        }

        Vector2 half = IndoorHazardRules.Half(kind);
        float edge = half.X + IndoorHazardRules.ClearSide + 14f;
        for (int attempt = 0; attempt < attempts; attempt++)
        {
            RoomSection section = random.Pick(sections);
            float left = section.X0 + edge;
            float right = section.X1 - edge;
            float top = Math.Max(section.Y0, floor.Floor.Position.Y) + half.Y + IndoorHazardRules.ClearDepth;
            float bottom = Math.Min(section.Y1, floor.Floor.End.Y) - half.Y - IndoorHazardRules.ClearDepth;
            if (kind == IndoorHazardKind.Ceiling)
            {
                top = Math.Max(top, ZoneInfo.FloorTop + ceilingNear);
                bottom = Math.Min(bottom, ZoneInfo.FloorTop + ceilingFar);
            }

            if (right <= left || bottom <= top)
            {
                continue;
            }

            Vector2 at = new(MathF.Round(random.Range(left, right)), MathF.Round(random.Range(top, bottom)));
            if (other != null && IndoorHazardRules.Box(kind, at).Grow(60f).Intersects(IndoorHazardRules.Box(other.Kind, other.Position)))
            {
                continue;
            }

            if (!Clear(city, floor, kind, at))
            {
                continue;
            }

            return new IndoorHazard { Id = IndoorHazard.IdOf(floor.Id, kind), Kind = kind, Zone = floor.Id, Building = floor.BuildingId, Position = at, Seed = random.Int(1, 1000000) };
        }

        return null;
    }

    /// <summary>Returns whether a hazard may lie at a spot: all the ground round it can be walked, and no doorway, gate, container or piece of furniture is near.</summary>
    public static bool Clear(CityMap city, ZoneInfo floor, IndoorHazardKind kind, Vector2 at)
    {
        Vector2 half = IndoorHazardRules.Half(kind);
        Rect2 ring = IndoorHazardRules.Box(kind, at).GrowIndividual(IndoorHazardRules.ClearSide, IndoorHazardRules.ClearDepth, IndoorHazardRules.ClearSide, IndoorHazardRules.ClearDepth);
        for (float y = ring.Position.Y; y < ring.End.Y + 5f; y += 5f)
        {
            for (float x = ring.Position.X; x < ring.End.X + 5f; x += 5f)
            {
                if (!floor.CanStandBody(new Vector2(Math.Min(x, ring.End.X), Math.Min(y, ring.End.Y)), true))
                {
                    return false;
                }
            }
        }

        // Nor behind furniture tall enough to hide it: it is a thing to be seen and walked round.
        Rect2 lying = IndoorHazardRules.Box(kind, at);
        if (floor.Props.Any(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && p.FootY > at.Y && WallDecorRules.StandingRect(p).Intersection(lying).Area > lying.Area * hiddenShare))
        {
            return false;
        }

        if (floor.Doorways.Any(d => d.Horizontal
            ? Math.Abs(d.X - at.X) < d.HalfWidth + half.X + 12f && Math.Abs(d.Y - at.Y) < half.Y + 40f
            : Math.Abs(d.X - at.X) < half.X + 44f && Math.Abs(d.Y - at.Y) < d.HalfWidth + half.Y + 12f))
        {
            return false;
        }

        if (floor.Gates.Any(g => Math.Abs(floor.Standing(g).X - at.X) < half.X + 40f && Math.Abs(floor.Standing(g).Y - at.Y) < half.Y + 36f))
        {
            return false;
        }

        if (floor.Containers.Any(c => Near(c.UsePoint, at, half)))
        {
            return false;
        }

        return !floor.Props.Any(p => p.Def.Placement != PropPlacement.Wall
            && ((p.UsePoint != Vector2.Zero && Near(p.UsePoint, at, half)) || (Math.Abs(p.X - at.X) < half.X + (p.Def.Width / 2f) + 4f && Math.Abs(p.FootY - at.Y) < half.Y + 14f)));
    }

    private static bool Near(Vector2 point, Vector2 at, Vector2 half)
        => Math.Abs(point.X - at.X) < half.X + 18f && Math.Abs(point.Y - at.Y) < half.Y + 14f;
}
