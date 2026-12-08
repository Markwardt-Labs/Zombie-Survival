namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The fifth round tableaux for the thinner districts, placed from their own seeded random after every older pass: a camper and a playhouse yard, decontamination and oxygen depots, army watch posts and motor pools, tank farms and conveyor yards, crab docks and dry docks, a carter's yard and a ruined colonnade.</summary>
    private static readonly Dictionary<District, Piece[]> sixthPieces = new()
    {
        [District.Suburbs] =
        [
            new("camper camp", [P("rv_camper", 0, Row.Lower), P("lawn_chairs", -50, Row.Front), P("bbq_grill", 30, Row.Front), P("hedge_row", 0, Row.Back)]),
            new("playhouse yard", [P("playhouse", 0, Row.Back), P("hedge_row", -70, Row.Back), P("hedge_row", 70, Row.Back), P("kid_toys", 36, Row.Front), P("birdbath", -40, Row.Front)]),
        ],
        [District.Medical] =
        [
            new("decontamination station", [P("hazmat_tent", 0, Row.Back), P("oxygen_tanks", -64, Row.Front), P("hospital_pylon", 62, Row.Front), P("hazard_drums", 108, Row.Front)]),
            new("oxygen depot", [P("oxygen_tanks", -34, Row.Front), P("oxygen_tanks", 34, Row.Front), P("ambulance", 0, Row.Lower), P("hospital_pylon", 90, Row.Back)]),
            new("overflow ward", [P("hazmat_tent", 0, Row.Back), P("gurney_row", 0, Row.Front), P("wheelchair_st", 70, Row.Front), P("sheet_bodies", -70, Row.Front)]),
        ],
        [District.Military] =
        [
            new("watch post", [P("watch_tower", 0, Row.Back), P("hesco_wall", -64, Row.Back), P("hesco_wall", 64, Row.Back), P("mg_nest", 0, Row.Upper)]),
            new("motor pool", [P("scout_car", -60, Row.Lower), P("scout_car", 60, Row.Lower), P("searchlight_tower", 0, Row.Back), P("jerry_cans", 112, Row.Front)]),
        ],
        [District.Industrial] =
        [
            new("tank farm", [P("oil_tank", 0, Row.Back), P("chemical_totes", 86, Row.Back), P("valve_manifold", -84, Row.Front)]),
            new("conveyor yard", [P("conveyor_belt", 0, Row.Back), P("steel_beams", -96, Row.Front), P("dump_truck", 20, Row.Lower)]),
        ],
        [District.Waterfront] =
        [
            new("crab dock", [P("crab_pot_tower", -50, Row.Back), P("fish_rack", 30, Row.Back), P("harbor_beacon", 90, Row.Back), P("net_pile", -6, Row.Front)]),
            new("dry dock", [P("tarped_boat", 0, Row.Lower), P("crab_pot_tower", -90, Row.Front), P("harbor_beacon", 80, Row.Front)]),
        ],
        [District.OldTown] =
        [
            new("carter's yard", [P("iron_arch", 0, Row.Back), P("hitching_post", -56, Row.Front), P("flower_cart", 22, Row.Front)]),
            new("ruined colonnade", [P("broken_column", -60, Row.Back), P("broken_column", 0, Row.Back), P("broken_column", 60, Row.Back), P("rubble_scatter", 0, Row.Front), P("statue_stone", 110, Row.Back)]),
        ],
    };

    /// <summary>The single props and ground debris the fifth round adds to every district.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> sixthExtras = new()
    {
        [District.Suburbs] = [("leaf_drift", 2, Row.Front), ("paper_litter", 1, Row.Front), ("hedge_row", 1, Row.Back), ("birdbath", 1, Row.Front)],
        [District.Midtown] = [("glass_shards", 2, Row.Lower), ("paper_litter", 2, Row.Front), ("burn_mark", 1, Row.Lower), ("flower_cart", 1, Row.Front)],
        [District.Downtown] = [("burn_mark", 2, Row.Lower), ("glass_shards", 3, Row.Lower), ("drag_blood", 2, Row.Lower), ("rubble_scatter", 1, Row.Lower)],
        [District.Medical] = [("drag_blood", 2, Row.Front), ("glass_shards", 1, Row.Front), ("acid_pool", 1, Row.Front), ("hospital_pylon", 1, Row.Back), ("oxygen_tanks", 1, Row.Front)],
        [District.Military] = [("mg_nest", 1, Row.Upper), ("burn_mark", 2, Row.Lower), ("rubble_scatter", 2, Row.Front), ("hesco_wall", 1, Row.Front), ("scout_car", 1, Row.Lower)],
        [District.Industrial] = [("acid_pool", 2, Row.Front), ("burn_mark", 1, Row.Lower), ("steel_beams", 1, Row.Front), ("chemical_totes", 1, Row.Front)],
        [District.Waterfront] = [("fish_rack", 1, Row.Back), ("crab_pot_tower", 1, Row.Front), ("leaf_drift", 1, Row.Front), ("paper_litter", 1, Row.Front)],
        [District.OldTown] = [("leaf_drift", 3, Row.Front), ("rubble_scatter", 2, Row.Front), ("hitching_post", 1, Row.Front), ("broken_column", 1, Row.Back), ("flower_cart", 1, Row.Front)],
    };

    /// <summary>Places one or two fifth round set pieces of the district of a street and its single props and debris, from a random of its own.</summary>
    public static void ApplySixth(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (sixthPieces.TryGetValue(street.District, out Piece[]? list))
        {
            List<Piece> bag = [.. list];
            int wanted = Math.Min(bag.Count, random.Int(1, 2) + (street.Width > 3000f ? 1 : 0));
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

        if (!sixthExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
        {
            return;
        }

        foreach ((string id, int count, Row row) in singles)
        {
            for (int i = 0; i < count; i++)
            {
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
}
