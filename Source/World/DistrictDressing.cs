namespace Markwardt.ZombieSurvival;

/// <summary>Places the set pieces that make each district's streets and tunnels what they are: the wrecked jam of Downtown, the fires of the collapsed streets, and the props of every tunnel.</summary>
public static partial class DistrictDressing
{
    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private static readonly float jamTop = 250f;

    private static readonly float jamBottom = 316f + Colliders.FrontMargin + 3f;

    /// <summary>Dresses the street of a planned district after its ordinary props.</summary>
    public static void Street(CityMap map, ZoneInfo street, SeededRandom random)
    {
        switch (street.District)
        {
            case District.Downtown:
                Jam(street, random);
                break;
            case District.Medical:
                foreach (RubbleSite site in map.Rubble.Where(r => r.Zone == street.Id))
                {
                    TryPut(street, "fire_barrel", site.X - 88f, CityMap.FloorTop + 34f, random);
                    TryPut(street, "fire_barrel", site.X + 84f, CityMap.FloorBottom - 8f, random);
                    TryPut(street, "debris", site.X - 70f, CityMap.FloorBottom - 22f, random);
                    TryPut(street, "debris", site.X + 74f, CityMap.FloorTop + 40f, random);
                }

                break;
        }

        // The heaps beside the mouth of a rubble edge are props like any other, so they block; the mouth itself stays open for the gate. Downtown keeps its back sidewalk open end to end.
        foreach (GateInfo edge in street.Gates.Where(g => g.Kind == GateKind.RubbleEdge && street.District != District.Downtown))
        {
            float y = edge.Side == GateSide.North ? CityMap.BaseY + 22f : CityMap.FloorBottom - 6f;
            Put(street, "debris", edge.Position - edge.HalfWidth - 26f, y, random.Chance(0.5f), random);
            Put(street, "debris", edge.Position + edge.HalfWidth + 26f, y + (edge.Side == GateSide.North ? 8f : 0f), random.Chance(0.5f), random);
        }

        DistrictStreetProps.Dress(street, SeededRandom.From(map.Seed, 41, street.Id));
    }

    private static void Put(ZoneInfo zone, string id, float x, float y, bool flip, SeededRandom random)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        Vector2 foot = new(MathF.Round(x), MathF.Round(y));
        zone.StreetProps.Add(new StreetProp { Id = id, Position = foot, Seed = random.Int(1, 1000000), Flip = flip });
        if (def.Blocks)
        {
            zone.Blockers.Add(Colliders.Of(def, foot));
        }
    }

    /// <summary>Fills a tunnel with the props of its kind.</summary>
    public static void Tunnel(CityMap map, ZoneInfo tunnel, SeededRandom random)
    {
        _ = map;
        float top = tunnel.Floor.Position.Y;
        float bottom = tunnel.Floor.End.Y;
        float width = tunnel.Width;
        switch (tunnel.Access)
        {
            case AccessType.Subway:
                Pillars(tunnel, random, "tunnel_pillar", 380f, top + 20f);
                float[] stops = tunnel.Gates.Select(g => g.Position).Order().ToArray();
                List<float> centers = [];
                for (int i = 1; i < stops.Length; i++)
                {
                    if (stops[i] - stops[i - 1] > 520f)
                    {
                        centers.Add((stops[i] + stops[i - 1]) / 2f);
                    }
                }

                if (width - stops[^1] > 700f)
                {
                    centers.Add(stops[^1] + 520f);
                }

                foreach (float center in centers)
                {
                    TryPut(tunnel, "train_wreck", center, top + 52f, random);
                }

                foreach (float stop in stops)
                {
                    TryPut(tunnel, "bench", stop + random.Range(80f, 130f), top + 20f, random);
                    TryPut(tunnel, "utility_box", stop - random.Range(90f, 140f), top + 20f, random);
                    TryPut(tunnel, "trash_can", stop + random.Range(150f, 200f), top + 22f, random);
                }

                Scatter(tunnel, random, ["debris", "blood_pool", "puddle", "trash_bags", "skid_marks", "suitcase_st", "boxes_st"], 26);
                break;
            case AccessType.Sewer:
                Pillars(tunnel, random, "tunnel_pillar", 520f, top + 20f);
                for (int i = 0; i < 3; i++)
                {
                    TryPut(tunnel, "sewer_nest", random.Range(650f, width - 650f), i % 2 == 0 ? top + 28f : bottom - 8f, random);
                }

                for (int i = 0; i < 3; i++)
                {
                    TryPut(tunnel, "bone_pile", random.Range(400f, width - 400f), i % 2 == 0 ? top + 24f : bottom - 8f, random);
                }

                TryPut(tunnel, "barrels_st", random.Range(500f, width - 500f), bottom - 10f, random);
                Scatter(tunnel, random, ["flood_water", "flood_water", "flood_water", "puddle", "trash_bags", "debris", "blood_pool"], 30);
                break;
            case AccessType.LargeSewer:
                Pillars(tunnel, random, "tunnel_pillar", 470f, top + 20f);
                TryPut(tunnel, "boat_hull", 560f, bottom - 6f, random);
                TryPut(tunnel, "boat_hull", width - 560f, bottom - 6f, random);
                TryPut(tunnel, "crate_pile", 190f, top + 24f, random);
                TryPut(tunnel, "barrels_st", 420f, top + 22f, random);
                TryPut(tunnel, "fire_barrel", 470f, top + 40f, random);
                TryPut(tunnel, "crate_pile", width - 190f, top + 24f, random);
                TryPut(tunnel, "barrels_st", width - 420f, top + 22f, random);
                Scatter(tunnel, random, ["flood_water", "flood_water", "puddle", "debris", "trash_bags"], 22);
                break;
            case AccessType.Catacomb:
                for (float x = 260f; x < width - 220f; x += random.Range(230f, 330f))
                {
                    TryPut(tunnel, "tunnel_pillar", x, top + 12f, random);
                    TryPut(tunnel, "tunnel_pillar", x + random.Range(110f, 160f), bottom - 6f, random);
                }

                for (int i = 0; i < 7; i++)
                {
                    TryPut(tunnel, "bone_pile", random.Range(300f, width - 300f), i % 2 == 0 ? top + 20f : bottom - 8f, random);
                }

                Scatter(tunnel, random, ["blood_pool", "puddle", "debris", "bone_pile"], 16);
                break;
        }
    }

    private static void Pillars(ZoneInfo tunnel, SeededRandom random, string id, float spacing, float y)
    {
        for (float x = 200f + random.Range(0f, 120f); x < tunnel.Width - 180f; x += spacing + random.Range(-40f, 40f))
        {
            TryPut(tunnel, id, x, y, random);
        }
    }

    private static void Scatter(ZoneInfo tunnel, SeededRandom random, string[] ids, int count)
    {
        for (int i = 0; i < count; i++)
        {
            string id = random.Pick(ids);
            StreetPropDef def = StreetPropCatalog.Get(id);
            float y = random.Range(tunnel.Floor.Position.Y + 10f, tunnel.Floor.End.Y - 4f);
            if (def.Blocks && !LaneSafe(def, y))
            {
                continue;
            }

            TryPut(tunnel, id, random.Range(160f, tunnel.Width - 160f), y, random);
        }
    }

    private static bool LaneSafe(StreetPropDef def, float y)
        => y < laneTop || y - def.FootDepth > laneBottom;

    /// <summary>Puts a prop on a zone unless it would stand on a gate, cross the walking lane or overlap something that blocks.</summary>
    private static bool TryPut(ZoneInfo zone, string id, float x, float y, SeededRandom random)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        float half = def.Width / 2f;
        if (x - half < zone.Floor.Position.X + 20f || x + half > zone.Floor.End.X - 20f)
        {
            return false;
        }

        if (zone.Kind == ZoneKind.Street && !StreetPlacements.Allows(def.Placement, y))
        {
            return false;
        }

        bool flat = def.FootDepth == 0 && !def.Blocks;
        float reach = def.Blocks ? (def.FootWidth / 2f) + 56f : half;
        if (!flat && zone.Gates.Any(g => Math.Abs(g.Position - x) < reach))
        {
            return false;
        }

        Vector2 foot = new(MathF.Round(x), MathF.Round(y));
        Rect2 rect = Colliders.Of(def, foot);
        if (def.Blocks)
        {
            if (!LaneSafe(def, y) || zone.Blockers.Any(b => b.Grow(6f).Intersects(rect)))
            {
                return false;
            }

            zone.Blockers.Add(rect);
        }

        zone.StreetProps.Add(new StreetProp { Id = id, Position = foot, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        return true;
    }

    /// <summary>Downtown's road is solid with wrecks except at the stairs of the stations, leaving the back sidewalk as the one way along.</summary>
    private static void Jam(ZoneInfo street, SeededRandom random)
    {
        float[] gaps = street.Gates.Where(g => g.Side == GateSide.South).Select(g => g.Position).ToArray();
        string[] wrecks = ["car_wreck", "car_sedan", "car_van", "truck", "burned_car", "car_wreck", "car_van"];
        float[] rows = [275f, 296f, 316f];
        for (int row = 0; row < rows.Length; row++)
        {
            float x = 150f + (row * 30f) + random.Range(0f, 30f);
            while (x < street.Width - 150f)
            {
                string id = random.Pick(wrecks);
                StreetPropDef def = StreetPropCatalog.Get(id);
                if (gaps.Any(g => Math.Abs(g - x) < 110f + (def.Width / 2f)))
                {
                    x += 30f;
                    continue;
                }

                street.StreetProps.Add(new StreetProp { Id = id, Position = new Vector2(MathF.Round(x), rows[row] + random.Range(-3f, 3f)), Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
                x += (def.Width * random.Range(0.62f, 0.8f)) + 4f;
            }
        }

        float start = 100f;
        foreach (float gap in gaps.Order())
        {
            AddJamBand(street, start, gap - 105f);
            start = gap + 105f;
        }

        AddJamBand(street, start, street.Width - 100f);
    }

    private static void AddJamBand(ZoneInfo street, float x0, float x1)
    {
        if (x1 - x0 > 20f)
        {
            street.Blockers.Add(new Rect2(x0, jamTop, x1 - x0, jamBottom - jamTop));
        }
    }
}
