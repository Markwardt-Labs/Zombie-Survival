namespace Markwardt.ZombieSurvival;

public static partial class DistrictDressing
{
    /// <summary>Gets the names of the small scenes the round thirteen tunnel pass builds from props: a collapsed section behind barricades, a flooded stretch, a refugee camp, a stand behind seats at the fare gates and a maintenance siding.</summary>
    public static IReadOnlyList<string> UndergroundScenes { get; } = ["Collapsed section", "Flooded stretch", "Refugee camp", "Seat barricade stand", "Maintenance siding"];

    // Whole cars and handcars on the rails hide a platform piece behind them, so a piece never stands where one would cover it.
    private static readonly string[] trains = ["subway_car", "subway_car_open", "train_wreck", "rail_handcar"];

    private sealed record ScenePart(string Id, float Dx, float Y, bool Required = true);

    /// <summary>
    /// Adds the round thirteen tunnel props from a random of its own, after every older pass and the container plan: station fittings along the subway platforms, maintenance gear, refugee camps and rats in the drains, cables, pipes, lamps and
    /// posters on the walls, flooded stretches, and up to four small scenes. Blocking pieces keep to the rows beside the walking lane, off the gates and off the spots where a container is used.
    /// </summary>
    public static void TunnelUnderground(ZoneInfo tunnel, SeededRandom random)
    {
        float top = tunnel.Floor.Position.Y;
        float bottom = tunnel.Floor.End.Y;
        float width = tunnel.Width;
        bool subway = tunnel.Access == AccessType.Subway;
        bool catacomb = tunnel.Access == AccessType.Catacomb;
        float wall = top + 6f;
        float back = catacomb ? top + 22f : subway ? bottom - 8f : top + 27f;
        float front = bottom - 8f;
        List<float> stairs = [.. tunnel.Gates.Where(g => g.Kind == GateKind.StationStairs).Select(g => g.Position).Order()];
        if (subway)
        {
            PutAnywhere(tunnel, "broken_escalator", top + 27f, random);
        }

        AddScenes(tunnel, random, top, back, front, subway);

        if (subway)
        {
            foreach (float stair in stairs)
            {
                float side = random.Chance(0.5f) ? 1f : -1f;
                PutKeep(tunnel, "platform_sign", stair + (side * random.Range(150f, 200f)), wall + 4f, random);
                PutKeep(tunnel, "station_poster", stair - (side * random.Range(120f, 200f)), wall, random);
                PutNear(tunnel, "fare_gates", stair + (side * 255f), 90f, back, random);
                PutKeep(tunnel, "emergency_light", stair + (side * random.Range(70f, 100f)), wall, random);
            }

            if (stairs.Count > 0)
            {
                PutAnywhere(tunnel, "seat_barricade", back, random);
            }

            for (int i = random.Int(1, 2); i > 0; i--)
            {
                PutAnywhere(tunnel, "rail_handcar", top + 52f, random);
            }

            PutAnywhere(tunnel, "maint_cart", front, random);
        }
        else
        {
            for (int i = random.Int(1, 2); i > 0; i--)
            {
                PutAnywhere(tunnel, "maint_cart", catacomb ? front : back + 2f, random);
            }
        }

        for (int i = random.Int(3, 5); i > 0; i--)
        {
            PutKeep(tunnel, "hanging_cables", random.Range(220f, width - 220f), wall, random);
        }

        for (int i = random.Int(2, 4); i > 0; i--)
        {
            PutKeep(tunnel, "drip_pipe", random.Range(200f, width - 200f), wall, random);
        }

        for (int i = random.Int(3, 5); i > 0; i--)
        {
            PutKeep(tunnel, "emergency_light", random.Range(200f, width - 200f), wall, random);
        }

        if (subway)
        {
            for (int i = random.Int(2, 4); i > 0; i--)
            {
                PutKeep(tunnel, "station_poster", random.Range(200f, width - 200f), wall, random);
            }
        }

        for (int i = random.Int(2, 4); i > 0; i--)
        {
            PutKeep(tunnel, "flood_reflect", random.Range(220f, width - 220f), random.Range(top + 42f, bottom - 10f), random);
        }

        for (int i = random.Int(1, 2); i > 0; i--)
        {
            PutAnywhere(tunnel, "refugee_tents", back, random);
        }

        for (int i = random.Int(2, 3); i > 0; i--)
        {
            PutKeep(tunnel, "sleeping_bags", random.Range(200f, width - 200f), random.Range(top + 14f, top + 30f), random);
        }

        for (int i = random.Int(2, 3); i > 0; i--)
        {
            PutAnywhere(tunnel, "rat_nest", random.Chance(0.5f) ? back - 4f : front, random);
        }

    }

    private static void AddScenes(ZoneInfo tunnel, SeededRandom random, float top, float back, float front, bool subway)
    {
        float width = tunnel.Width;
        float mid = top + 50f;
        Scene(tunnel, random, "Collapsed section", 300f, width - 300f,
        [
            new("rubble_heap_large", 0f, mid + 8f), new("barricade_wood", -104f, mid + 4f), new("barricade_wood", 104f, mid + 4f), new("emergency_light", -40f, top + 6f, false), new("fire_barrel", 0f, front, false),
        ]);
        Scene(tunnel, random, "Flooded stretch", 300f, width - 300f,
        [
            new("flood_reflect", -90f, top + 72f), new("flood_reflect", 0f, top + 76f), new("flood_reflect", 90f, top + 70f), new("drip_pipe", -30f, top + 6f, false), new("trash_bags", 70f, front, false),
        ]);
        Scene(tunnel, random, "Refugee camp", 300f, width - 300f,
        [
            new("refugee_tents", -40f, back), new("refugee_tents", 48f, back), new("sleeping_bags", 0f, back - 14f), new("fire_barrel", 95f, back, false), new("trash_bags", -92f, back, false),
        ]);
        if (subway)
        {
            Scene(tunnel, random, "Seat barricade stand", 300f, width - 300f,
            [
                new("seat_barricade", -34f, top + 27f), new("seat_barricade", 34f, top + 27f), new("fare_gates", 100f, top + 26f, false), new("barricade_sandbags", -96f, top + 27f, false), new("emergency_light", 0f, top + 6f, false),
            ]);
        }

        Scene(tunnel, random, "Maintenance siding", 300f, width - 300f,
        [
            new("maint_cart", -50f, front), new("toolbox_st", 4f, front - 1f, false), new("cable_spool", 44f, front, false), new("hanging_cables", 0f, top + 6f, false),
        ]);
    }

    // Tries a handful of spots for a scene; a scene that does not fit whole is taken back, so a piece is never left standing without the rest.
    private static void Scene(ZoneInfo tunnel, SeededRandom random, string name, float min, float max, ScenePart[] parts)
    {
        for (int attempt = 0; attempt < 40; attempt++)
        {
            float x = random.Range(min, max);
            int props = tunnel.StreetProps.Count;
            int blockers = tunnel.Blockers.Count;
            bool whole = true;
            foreach (ScenePart part in parts)
            {
                bool placed = PutKeep(tunnel, part.Id, x + part.Dx, part.Y, random);
                if (!placed && part.Required && StreetPropCatalog.Get(part.Id).Blocks)
                {
                    whole = false;
                    break;
                }
            }

            if (whole)
            {
                tunnel.UndergroundScenes.Add(name);
                return;
            }

            tunnel.StreetProps.RemoveRange(props, tunnel.StreetProps.Count - props);
            tunnel.Blockers.RemoveRange(blockers, tunnel.Blockers.Count - blockers);
        }
    }

    // Puts a prop unless a blocking one would stand on or right beside the spot where a container of the tunnel is used.
    private static bool PutKeep(ZoneInfo tunnel, string id, float x, float y, SeededRandom random)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        float platform = tunnel.Floor.Position.Y + 40f;
        if (def.Blocks && y < platform && tunnel.StreetProps.Any(p => trains.Contains(p.Id) && p.Position.Y > y && Math.Abs(p.Position.X - x) < (StreetPropCatalog.Get(p.Id).Width / 2f) + (def.Width / 2f)))
        {
            return false;
        }

        if (id != "rail_handcar" && trains.Contains(id) && tunnel.StreetProps.Any(p => p.Position.Y < y && p.Position.Y < platform && StreetPropCatalog.Get(p.Id).Blocks && Math.Abs(p.Position.X - x) < (StreetPropCatalog.Get(p.Id).Width / 2f) + (def.Width / 2f)))
        {
            return false;
        }

        if (def.Blocks)
        {
            Rect2 rect = Colliders.Of(def, new Vector2(MathF.Round(x), MathF.Round(y))).Grow(34f);
            if (tunnel.Containers.Any(c => rect.HasPoint(c.UsePoint)))
            {
                return false;
            }
        }

        return TryPut(tunnel, id, x, y, random);
    }

    // Tries up to ten spots of the tunnel for a blocking prop.
    private static bool PutAnywhere(ZoneInfo tunnel, string id, float y, SeededRandom random)
    {
        for (int i = 0; i < 30; i++)
        {
            if (PutKeep(tunnel, id, random.Range(260f, tunnel.Width - 260f), y, random))
            {
                return true;
            }
        }

        return false;
    }

    // Tries a few spots around a wanted x for a blocking prop, for the pieces that belong to a station.
    private static bool PutNear(ZoneInfo tunnel, string id, float x, float reach, float y, SeededRandom random)
    {
        for (int i = 0; i < 20; i++)
        {
            if (PutKeep(tunnel, id, Math.Clamp(x + random.Range(-reach, reach), 200f, tunnel.Width - 200f), y, random))
            {
                return true;
            }
        }

        return false;
    }
}
