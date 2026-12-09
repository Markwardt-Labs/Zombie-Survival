namespace Markwardt.ZombieSurvival;

/// <summary>
/// The variety pass of a street, run after every other prop is placed and from its own seeded random, so the props, the pools and every earlier random draw are untouched.
/// Some placed props are swapped for a look-alike of the same kind of place (a bench for a bus bench, a sedan for a taxi, a tent for a medical tent), which keeps the density of the street, and a few set pieces suited to the district
/// (a shrine, a mural, a fountain, sandbag nests, lobster traps, a crane base, medical tents) are added in free spots.
/// </summary>
public static class StreetVariety
{
    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private enum Row
    {
        Back,
        Front,
        Upper,
        Lower,
        Any,
    }

    private sealed record Swap(string From, string[] To, float Chance);

    private sealed record Plan(string Id, int Count, Row Row);

    private static readonly Swap[] commonSwaps =
    [
        new("bench", ["bus_bench"], 0.3f),
        new("news_box", ["news_rack"], 0.3f),
        new("planter", ["flower_box"], 0.4f),
        new("stop_sign", ["traffic_light"], 0.3f),
        new("newsstand", ["food_cart"], 0.3f),
        new("stall_abandoned", ["market_stall"], 0.4f),
        new("tent", ["tent_dome"], 0.45f),
        new("graffiti_wall", ["mural_wall"], 0.35f),
        new("awning_table", ["cafe_set"], 0.45f),
        new("suitcase_st", ["luggage_heap"], 0.35f),
        new("car_sedan", ["taxi", "police_car", "pickup"], 0.3f),
        new("car_wreck", ["overturned_car", "pickup", "taxi"], 0.3f),
        new("car_van", ["mail_truck", "ice_cream_truck", "ambulance"], 0.35f),
        new("truck", ["tow_truck"], 0.2f),
        new("barricade_wood", ["police_barrier"], 0.35f),
        new("road_sign", ["arrow_board"], 0.2f),
        new("bicycle", ["motorcycle"], 0.2f),
        new("scooter", ["motorcycle"], 0.3f),
    ];

    private static readonly Dictionary<District, Swap[]> districtSwaps = new()
    {
        [District.Medical] = [new("tent", ["medical_tent"], 0.5f), new("mattress_st", ["gurney_st"], 0.6f), new("car_van", ["ambulance"], 0.5f), new("trash_bags", ["gurney_st"], 0.1f)],
        [District.Military] = [new("barricade_sandbags", ["sandbag_nest"], 0.45f), new("concrete_barrier", ["tank_trap"], 0.3f), new("tent", ["medical_tent"], 0.2f), new("utility_box", ["generator_st"], 0.5f)],
        [District.Industrial] = [new("scaffolding", ["crane_base"], 0.4f), new("utility_box", ["generator_st"], 0.45f), new("car_van", ["pickup"], 0.2f)],
        [District.Waterfront] = [new("crate_pile", ["lobster_traps"], 0.4f), new("barrels_st", ["buoy_cluster", "lobster_traps"], 0.3f), new("bollard", ["buoy_cluster"], 0.15f)],
        [District.OldTown] = [new("statue_stone", ["statue_bust"], 0.35f), new("bench_wood", ["bus_bench"], 0.15f), new("flower_pots", ["flower_box"], 0.4f), new("mailbox", ["street_clock"], 0.12f)],
        [District.Midtown] = [new("lamp_post", ["street_clock"], 0.06f), new("phone_booth", ["bulletin_board"], 0.3f)],
    };

    private static readonly Dictionary<District, Plan[]> plans = new()
    {
        [District.Suburbs] = [new("memorial_shrine", 1, Row.Front), new("bulletin_board", 2, Row.Back), new("flower_box", 2, Row.Front), new("motorcycle", 1, Row.Any), new("mailbox_row", 2, Row.Front), new("picket_fence", 3, Row.Back), new("kid_toys", 1, Row.Front), new("wheelie_bins", 3, Row.Front), new("for_sale_sign", 2, Row.Front)],
        [District.Midtown] = [new("memorial_shrine", 1, Row.Front), new("bulletin_board", 2, Row.Back), new("street_clock", 2, Row.Back), new("cafe_set", 2, Row.Back), new("plaza_fountain", 1, Row.Back), new("police_barrier", 1, Row.Upper), new("bus_shelter", 1, Row.Upper), new("hotdog_cart", 1, Row.Back), new("atm_kiosk", 1, Row.Back), new("billboard_ads", 1, Row.Back)],
        [District.Downtown] = [new("overturned_car", 2, Row.Lower), new("tow_truck", 2, Row.Lower), new("taxi", 2, Row.Lower), new("police_car", 2, Row.Upper), new("luggage_heap", 3, Row.Any), new("arrow_board", 1, Row.Upper), new("bus_shelter", 1, Row.Upper), new("billboard_ads", 1, Row.Back), new("hotdog_cart", 1, Row.Any), new("atm_kiosk", 1, Row.Back)],
        [District.Medical] = [new("medical_tent", 2, Row.Back), new("gurney_st", 3, Row.Front), new("memorial_shrine", 2, Row.Front), new("luggage_heap", 2, Row.Front), new("ambulance", 2, Row.Lower), new("police_barrier", 2, Row.Upper), new("bulletin_board", 1, Row.Back), new("wheelchair_st", 2, Row.Front), new("hazard_drums", 2, Row.Back)],
        [District.Military] = [new("sandbag_nest", 2, Row.Upper), new("tank_trap", 5, Row.Front), new("generator_st", 2, Row.Front), new("arrow_board", 1, Row.Upper), new("police_barrier", 1, Row.Lower), new("jerry_cans", 2, Row.Front), new("razor_wire", 3, Row.Upper), new("ammo_pallet", 2, Row.Back)],
        [District.Industrial] = [new("crane_base", 2, Row.Back), new("generator_st", 2, Row.Front), new("tow_truck", 2, Row.Lower), new("pickup", 2, Row.Upper), new("arrow_board", 1, Row.Lower), new("bulletin_board", 1, Row.Back), new("big_spool", 2, Row.Front), new("pipe_pile", 2, Row.Back), new("forklift", 1, Row.Lower), new("hazard_drums", 1, Row.Front)],
        [District.Waterfront] = [new("lobster_traps", 4, Row.Front), new("buoy_cluster", 4, Row.Front), new("tow_truck", 1, Row.Lower), new("pickup", 2, Row.Upper), new("motorcycle", 1, Row.Any), new("memorial_shrine", 1, Row.Front), new("food_cart", 1, Row.Back), new("rowboat_hull", 2, Row.Back), new("net_pile", 2, Row.Front), new("fish_crates", 3, Row.Front)],
        [District.OldTown] = [new("plaza_fountain", 1, Row.Back), new("statue_bust", 3, Row.Back), new("street_clock", 2, Row.Back), new("cafe_set", 3, Row.Back), new("flower_box", 3, Row.Front), new("market_stall", 2, Row.Back), new("bulletin_board", 1, Row.Back), new("memorial_shrine", 1, Row.Front), new("stone_well", 1, Row.Back)],
    };

    /// <summary>Returns the ids of every prop the variety pass can place, so tests can check they exist and have painters.</summary>
    public static IEnumerable<string> Ids()
        => commonSwaps.SelectMany(s => s.To).Concat(districtSwaps.Values.SelectMany(v => v.SelectMany(s => s.To))).Concat(plans.Values.SelectMany(p => p.Select(x => x.Id))).Distinct();

    /// <summary>Returns the ids the variety pass names for a district: its own look-alikes and set pieces. The look-alikes every district may swap in are left out, since a swap only happens where <see cref="StreetPropContext"/> allows the new prop.</summary>
    public static IEnumerable<string> IdsOf(District district)
        => (districtSwaps.GetValueOrDefault(district) ?? []).SelectMany(s => s.To).Concat((plans.GetValueOrDefault(district) ?? []).Select(p => p.Id)).Distinct();

    /// <summary>Returns the ids of the props the pass can swap away, so tests can check they exist.</summary>
    public static IEnumerable<string> SwapSources()
        => commonSwaps.Select(s => s.From).Concat(districtSwaps.Values.SelectMany(v => v.Select(s => s.From))).Distinct();

    /// <summary>Swaps some props of a street for look-alikes and adds the set pieces of its district. Nothing blocking is placed near a keep clear position (doors and alleys), on the walking lane or in the free band of the style.</summary>
    public static void Apply(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        List<Swap> swaps = [.. commonSwaps, .. districtSwaps.GetValueOrDefault(street.District) ?? []];
        for (int i = 0; i < street.StreetProps.Count; i++)
        {
            StreetProp prop = street.StreetProps[i];
            foreach (Swap swap in swaps.Where(s => s.From == prop.Id))
            {
                if (random.Chance(swap.Chance) && TrySwap(street, i, random.Pick(swap.To), keepClear, band, end))
                {
                    break;
                }
            }
        }

        if (!plans.TryGetValue(street.District, out Plan[]? list))
        {
            return;
        }

        foreach (Plan plan in list)
        {
            for (int i = 0; i < plan.Count; i++)
            {
                for (int attempt = 0; attempt < 16; attempt++)
                {
                    if (TryAdd(street, random, plan, keepClear, band, end))
                    {
                        break;
                    }
                }
            }
        }
    }

    private static bool Fits(ZoneInfo street, StreetPropDef def, Vector2 foot, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, Rect2? replaced)
    {
        float half = def.Width / 2f;
        if (foot.X - half < 150f || foot.X + half > end || !StreetPlacements.Allows(def.Placement, foot.Y) || !StreetPropContext.Fits(street, def.Id, foot.X))
        {
            return false;
        }

        if (!def.Blocks)
        {
            return true;
        }

        bool crossesLane = foot.Y > laneTop && foot.Y - def.FootDepth < laneBottom;
        bool inBand = band is { } free && foot.Y > free.Top && foot.Y - def.FootDepth < free.Bottom;
        if (crossesLane || inBand)
        {
            return false;
        }

        float reach = (def.FootWidth / 2f) + 38f;
        if (keepClear.Any(c => Math.Abs(c - foot.X) < reach) || street.Gates.Any(g => Math.Abs(g.Position - foot.X) < reach + 18f))
        {
            return false;
        }

        Rect2 rect = Colliders.Of(def, foot);
        bool skipped = false;
        foreach (Rect2 blocker in street.Blockers)
        {
            if (replaced is { } old && !skipped && blocker == old)
            {
                skipped = true;
                continue;
            }

            if (blocker.Grow(5f).Intersects(rect))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Swaps one prop of a street for another when the new one fits where the old stood, under the same rules as the variety pass.</summary>
    internal static bool TrySwapProp(ZoneInfo street, int index, string id, IReadOnlyCollection<float> keepClear, float limit)
        => TrySwap(street, index, id, keepClear, DistrictStyles.Of(street.District)?.FreeBand, Math.Min(street.Width - 180f, limit));

    private static bool TrySwap(ZoneInfo street, int index, string id, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end)
    {
        StreetProp old = street.StreetProps[index];
        StreetPropDef oldDef = StreetPropCatalog.Get(old.Id);
        StreetPropDef def = StreetPropCatalog.Get(id);
        Rect2? oldRect = oldDef.Blocks ? Colliders.Of(oldDef, old.Position) : null;
        if (!Fits(street, def, old.Position, keepClear, band, end, oldRect))
        {
            return false;
        }

        if (oldRect is { } rect)
        {
            street.Blockers.Remove(rect);
        }

        if (def.Blocks)
        {
            street.Blockers.Add(Colliders.Of(def, old.Position));
        }

        street.StreetProps[index] = old with { Id = id };
        return true;
    }

    private static bool TryAdd(ZoneInfo street, SeededRandom random, Plan plan, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end)
    {
        StreetPropDef def = StreetPropCatalog.Get(plan.Id);
        float half = def.Width / 2f;
        float x = random.Range(180f + half, Math.Max(181f + half, end - half));
        float y = YOf(random, def, plan.Row);
        Vector2 foot = new(MathF.Round(x), MathF.Round(y));
        if (!Fits(street, def, foot, keepClear, band, end, null))
        {
            return false;
        }

        if (!def.Blocks && street.StreetProps.Any(p => Math.Abs(p.Position.X - foot.X) < half && Math.Abs(p.Position.Y - foot.Y) < 8f))
        {
            return false;
        }

        if (def.Blocks)
        {
            street.Blockers.Add(Colliders.Of(def, foot));
        }

        street.StreetProps.Add(new StreetProp { Id = plan.Id, Position = foot, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        return true;
    }

    private static float YOf(SeededRandom random, StreetPropDef def, Row row)
    {
        float depth = def.Blocks ? def.FootDepth : 0f;
        return row switch
        {
            Row.Back => CityMap.FloorTop + random.Range(14f, 24f),
            Row.Front => CityMap.FloorTop + random.Range(28f, 42f),
            Row.Upper => random.Range(laneTop - 14f, laneTop),
            Row.Lower => random.Range(Math.Min(CityMap.FloorBottom - 6f, laneBottom + depth + 4f), CityMap.FloorBottom - 6f),
            _ => random.Range(CityMap.FloorTop + 54f, CityMap.FloorBottom - 4f),
        };
    }
}
