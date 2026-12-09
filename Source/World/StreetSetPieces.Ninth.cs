namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The round eight tableaux (code name ninth): fourteen scenes biased to the districts the audit found least varied (Downtown, Medical, Military, Industrial, Waterfront), with one each for the others.</summary>
    private static readonly Dictionary<District, Piece[]> ninthPieces = new()
    {
        [District.Suburbs] =
        [
            new("yard sale lane", [P("yard_signs", -70, Row.Front), P("moving_pile", -20, Row.Front), P("lawn_mower", 30, Row.Front), P("garden_gnomes", 76, Row.Front), P("plastic_tub", 128, Row.Front)]),
            new("for sale row", [P("yard_signs", -60, Row.Front), P("for_sale_sign", 0, Row.Front), P("yard_signs", 60, Row.Front)]),
        ],
        [District.Midtown] =
        [
            new("bike share corner", [P("bike_share_dock", 0, Row.Front), P("patio_heater", -62, Row.Back), P("cafe_rail", 72, Row.Back), P("vendor_umbrella", 140, Row.Front)]),
            new("signal crossing", [P("signal_pole", -50, Row.Front), P("signal_pole", 50, Row.Front), P("golf_cart", 0, Row.Lower), P("transit_map_board", 100, Row.Back)]),
        ],
        [District.Downtown] =
        [
            new("transit hub", [P("glass_bus_shelter", 0, Row.Back), P("transit_map_board", -62, Row.Front), P("signal_pole", 62, Row.Front), P("police_cruiser_suv", 40, Row.Lower)]),
            new("plaza sculpture", [P("steel_sculpture", 0, Row.Back), P("planter_wall", -66, Row.Front), P("planter_wall", 66, Row.Front), P("vendor_umbrella", 122, Row.Front)]),
            new("garage entrance", [P("garage_gate", 0, Row.Back), P("flatbed_tow", 90, Row.Lower), P("planter_wall", -66, Row.Front), P("police_van", -110, Row.Upper)]),
        ],
        [District.Medical] =
        [
            new("triage bay", [P("ambulance_canopy", 0, Row.Back), P("ambulance_boxy", 20, Row.Lower), P("triage_sign", -66, Row.Front), P("oxygen_cart", 70, Row.Front)]),
            new("decon line", [P("decon_shower", 0, Row.Back), P("hazmat_bins", -56, Row.Front), P("triage_sign", 62, Row.Front), P("paramedic_suv", 20, Row.Lower)]),
        ],
        [District.Military] =
        [
            new("hesco checkpoint", [P("hesco_gate", 0, Row.Back), P("armored_carrier", 20, Row.Lower), P("barracks_sign", -70, Row.Front), P("ammo_stack", 70, Row.Front)]),
            new("field kit", [P("field_tent_small", -50, Row.Back), P("field_tent_small", 14, Row.Back), P("ammo_stack", 74, Row.Front), P("landing_marker", 0, Row.Lower), P("barracks_sign", 120, Row.Front)]),
        ],
        [District.Industrial] =
        [
            new("tank farm", [P("tank_row", 0, Row.Back), P("gantry_leg", -86, Row.Back), P("hopper_bin", 90, Row.Back), P("cement_mixer", 10, Row.Lower)]),
            new("coil yard", [P("coil_rack", -40, Row.Back), P("torch_cart", 20, Row.Front), P("stake_pickup", 70, Row.Lower), P("gantry_leg", 112, Row.Back)]),
        ],
        [District.Waterfront] =
        [
            new("harbor works", [P("harbor_crane", 0, Row.Back), P("cleat_pile", -60, Row.Front), P("boil_pot", 48, Row.Front), P("anchor_display", 96, Row.Back)]),
            new("bell quay", [P("harbor_bell", 0, Row.Back), P("cleat_pile", -50, Row.Front), P("cleat_pile", 52, Row.Front), P("golf_cart", 20, Row.Lower)]),
        ],
        [District.OldTown] =
        [
            new("cannon green", [P("cannon_display", 0, Row.Back), P("wellhead", -62, Row.Back), P("clock_pillar", 62, Row.Back), P("lantern_stand", -100, Row.Front), P("stone_bench_row", 46, Row.Front)]),
        ],
    };

    /// <summary>The single props round eight adds to every district, so each new prop is also met alone.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> ninthExtras = new()
    {
        [District.Suburbs] = [("yard_signs", 2, Row.Front), ("moving_pile", 1, Row.Front), ("plastic_tub", 1, Row.Front), ("golf_cart", 1, Row.Lower)],
        [District.Midtown] = [("bike_share_dock", 1, Row.Front), ("patio_heater", 2, Row.Back), ("cafe_rail", 1, Row.Back), ("vendor_umbrella", 1, Row.Front), ("signal_pole", 2, Row.Front), ("golf_cart", 1, Row.Lower)],
        [District.Downtown] = [("glass_bus_shelter", 1, Row.Back), ("planter_wall", 2, Row.Front), ("garage_gate", 1, Row.Back), ("transit_map_board", 1, Row.Front), ("steel_sculpture", 1, Row.Back), ("signal_pole", 1, Row.Front), ("police_cruiser_suv", 1, Row.Lower), ("police_van", 1, Row.Upper), ("flatbed_tow", 1, Row.Lower)],
        [District.Medical] = [("triage_sign", 2, Row.Front), ("oxygen_cart", 2, Row.Front), ("hazmat_bins", 1, Row.Front), ("decon_shower", 1, Row.Back), ("ambulance_canopy", 1, Row.Back), ("ambulance_boxy", 1, Row.Lower), ("paramedic_suv", 1, Row.Upper)],
        [District.Military] = [("hesco_gate", 1, Row.Back), ("ammo_stack", 2, Row.Front), ("field_tent_small", 2, Row.Back), ("barracks_sign", 1, Row.Front), ("armored_carrier", 1, Row.Lower), ("landing_marker", 1, Row.Lower), ("police_van", 1, Row.Upper)],
        [District.Industrial] = [("gantry_leg", 2, Row.Back), ("coil_rack", 1, Row.Back), ("tank_row", 1, Row.Back), ("torch_cart", 2, Row.Front), ("hopper_bin", 1, Row.Back), ("cement_mixer", 1, Row.Lower), ("stake_pickup", 1, Row.Upper), ("flatbed_tow", 1, Row.Lower)],
        [District.Waterfront] = [("harbor_crane", 1, Row.Back), ("anchor_display", 1, Row.Back), ("boil_pot", 1, Row.Front), ("cleat_pile", 2, Row.Front), ("harbor_bell", 1, Row.Back), ("golf_cart", 1, Row.Lower)],
        [District.OldTown] = [("wellhead", 1, Row.Back), ("cannon_display", 1, Row.Back), ("clock_pillar", 1, Row.Back), ("lantern_stand", 2, Row.Front), ("stone_bench_row", 1, Row.Front)],
    };

    private static readonly string[] swappableVehicles = ["car_sedan", "car_wreck", "car_van", "truck", "burned_car"];

    /// <summary>The look-alikes each district swaps its plain cars, vans and trucks for, so a street no longer shows one car after another.</summary>
    private static readonly Dictionary<District, string[]> vehiclePools = new()
    {
        [District.Suburbs] = ["golf_cart", "pickup", "stake_pickup", "school_bus", "mail_truck", "paramedic_suv", "police_cruiser_suv", "station_wagon", "camper_pickup"],
        [District.Midtown] = ["taxi", "police_cruiser_suv", "golf_cart", "delivery_van", "box_truck", "paramedic_suv", "mail_truck", "pickup", "station_wagon", "hearse", "shuttle_minibus", "street_sweeper"],
        [District.Downtown] = ["police_cruiser_suv", "police_van", "flatbed_tow", "paramedic_suv", "ambulance_boxy", "stake_pickup", "cement_mixer", "taxi", "police_car", "tow_truck", "delivery_van", "overturned_car", "mail_truck", "box_truck", "school_bus", "fire_engine", "hearse", "shuttle_minibus", "street_sweeper"],
        [District.Medical] = ["ambulance_boxy", "paramedic_suv", "ambulance", "police_van", "golf_cart", "shuttle_minibus"],
        [District.Military] = ["armored_carrier", "police_van", "stake_pickup", "army_truck", "army_jeep", "golf_cart"],
        [District.Industrial] = ["cement_mixer", "flatbed_tow", "stake_pickup", "box_truck", "dump_truck", "pickup", "tow_truck", "reefer_truck", "street_sweeper"],
        [District.Waterfront] = ["stake_pickup", "golf_cart", "pickup", "trailered_boat", "box_truck", "tow_truck", "reefer_truck", "camper_pickup"],
        [District.OldTown] = ["stake_pickup", "taxi", "pickup", "hearse"],
    };

    // Swaps about half of the plain vehicles of a street for the look-alikes of its district. The Downtown wreck jam is one blocker, so a vehicle in it is swapped for one that stays inside the jam.
    private static void SwapVehicles(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        string[] pool = vehiclePools.GetValueOrDefault(street.District) ?? [];
        for (int i = 0; i < street.StreetProps.Count && pool.Length > 0; i++)
        {
            StreetProp prop = street.StreetProps[i];
            if (!swappableVehicles.Contains(prop.Id) || !random.Chance(0.5f))
            {
                continue;
            }

            string id = random.Pick(pool);
            if (street.District == District.Downtown && prop.Position.Y >= StreetPlacements.RoadTop)
            {
                StreetPropDef def = StreetPropCatalog.Get(id);
                Rect2 rect = Colliders.Of(def, prop.Position);
                float reach = (def.FootWidth / 2f) + 38f;
                bool clearOfLane = rect.End.Y <= CityMap.LaneY - 8f || rect.Position.Y >= CityMap.LaneY + 10f;
                if (clearOfLane && !keepClear.Any(c => Math.Abs(c - prop.Position.X) < reach) && !street.Gates.Any(g => Math.Abs(g.Position - prop.Position.X) < reach + 18f) && street.Blockers.Any(b => b.Encloses(rect)))
                {
                    street.StreetProps[i] = prop with { Id = id };
                }
            }
            else
            {
                StreetVariety.TrySwapProp(street, i, id, keepClear, limit);
            }
        }
    }

    /// <summary>Places one round eight set piece of the district of a street (two on a long street) and its single props, from a random of its own after every older pass.</summary>
    public static void ApplyNinth(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        SwapVehicles(street, random, keepClear, limit);
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (ninthPieces.TryGetValue(street.District, out Piece[]? list))
        {
            List<Piece> bag = [.. list];
            int wanted = Math.Min(bag.Count, 1 + (street.Width > 2600f ? 1 : 0));
            int made = 0;
            while (made < wanted && bag.Count > 0)
            {
                Piece piece = random.Pick(bag);
                bag.Remove(piece);
                for (int attempt = 0; attempt < 60; attempt++)
                {
                    if (TryPlace(street, piece, random, keepClear, band, end))
                    {
                        made++;
                        street.SetPieces.Add(piece.Name);
                        break;
                    }
                }
            }
        }

        if (!ninthExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
        {
            return;
        }

        foreach ((string id, int count, Row row) in singles)
        {
            for (int i = 0; i < count; i++)
            {
                if (random.Float() > 0.55f)
                {
                    continue;
                }

                Piece single = new(id, [new Part(id, 0f, row)]);
                for (int attempt = 0; attempt < 16; attempt++)
                {
                    if (TryPlace(street, single, random, keepClear, band, end))
                    {
                        break;
                    }
                }
            }
        }
    }

    /// <summary>Gets the names of every round eight set piece.</summary>
    public static IEnumerable<string> NinthNames()
        => ninthPieces.Values.SelectMany(p => p).Select(p => p.Name);

    /// <summary>Gets the ids of every prop the round eight set pieces and singles use.</summary>
    public static IEnumerable<string> NinthPieceProps()
        => ninthPieces.Values.SelectMany(p => p).SelectMany(p => p.Parts).Select(p => p.Id).Concat(ninthExtras.Values.SelectMany(e => e.Select(x => x.Id))).Distinct();
}
