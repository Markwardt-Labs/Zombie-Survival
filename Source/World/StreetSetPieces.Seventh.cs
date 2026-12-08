namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The sixth round tableaux, ten for the districts that had the fewest: Downtown, Midtown, Military, Waterfront, Industrial and Medical.</summary>
    private static readonly Dictionary<District, Piece[]> seventhPieces = new()
    {
        [District.Midtown] =
        [
            new("bike share", [P("bike_rack_full", -34, Row.Front), P("bike_rack_full", 30, Row.Front), P("coffee_cart", 88, Row.Front), P("sandwich_board", -86, Row.Front)]),
            new("garage entrance", [P("parking_gate", 0, Row.Back), P("car_sedan", 100, Row.Upper), P("cone", -50, Row.Front), P("art_sculpture", -90, Row.Back)]),
        ],
        [District.Downtown] =
        [
            new("subway stairs", [P("subway_entrance", 0, Row.Back), P("steam_stack", 54, Row.Back), P("trash_can", -46, Row.Front), P("stock_ticker", -84, Row.Back)]),
            new("plaza planters", [P("planter_trees", -44, Row.Back), P("planter_trees", 46, Row.Back), P("bench", 0, Row.Front), P("coffee_cart", 100, Row.Front)]),
            new("limousine crash", [P("limo_wreck", 0, Row.Lower), P("police_barrier", -90, Row.Upper), P("sheet_bodies", 86, Row.Lower)]),
        ],
        [District.Medical] =
        [
            new("triage field", [P("triage_board", 0, Row.Back), P("biohazard_bins", -62, Row.Front), P("defib_post", 54, Row.Front), P("gurney_row", 106, Row.Front)]),
        ],
        [District.Military] =
        [
            new("field mess", [P("field_kitchen", 0, Row.Back), P("ammo_crates", -66, Row.Front), P("jerry_cans", 62, Row.Front), P("barbed_coil", 120, Row.Upper)]),
            new("signal post", [P("radio_mast", 0, Row.Back), P("generator_st", 48, Row.Front), P("ammo_crates", -56, Row.Front), P("barbed_coil", 0, Row.Upper)]),
        ],
        [District.Industrial] =
        [
            new("gas and welding", [P("gas_cylinder_rack", -50, Row.Back), P("welding_cart", 10, Row.Front), P("boiler_tank", 66, Row.Back), P("portal_crane", 0, Row.Back)]),
        ],
        [District.OldTown] =
        [
            new("blacksmith corner", [P("anvil_forge", 0, Row.Back), P("water_trough", -62, Row.Front), P("notice_post", 60, Row.Front), P("hitching_post", 112, Row.Front)]),
        ],
        [District.Waterfront] =
        [
            new("boat trailer yard", [P("trailered_boat", 0, Row.Lower), P("buoy_pile", -76, Row.Front), P("oyster_barrels", 84, Row.Front)]),
            new("gull piling", [P("piling_gulls", -30, Row.Back), P("net_pile", 20, Row.Front), P("fish_crates", 60, Row.Front), P("oyster_barrels", -78, Row.Front)]),
        ],
    };

    /// <summary>The single props the sixth round adds to every district, so each new prop is also met alone.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> seventhExtras = new()
    {
        [District.Suburbs] = [("basketball_hoop", 1, Row.Front), ("garden_shed", 1, Row.Back), ("clothesline_yard", 1, Row.Back)],
        [District.Midtown] = [("coffee_cart", 1, Row.Front), ("art_sculpture", 1, Row.Back), ("bike_rack_full", 1, Row.Front), ("notice_post", 1, Row.Front)],
        [District.Downtown] = [("steam_stack", 1, Row.Back), ("stock_ticker", 1, Row.Back), ("limo_wreck", 1, Row.Lower), ("art_sculpture", 1, Row.Back)],
        [District.Medical] = [("defib_post", 1, Row.Front), ("biohazard_bins", 1, Row.Front), ("triage_board", 1, Row.Back)],
        [District.Military] = [("ammo_crates", 2, Row.Front), ("barbed_coil", 1, Row.Upper), ("radio_mast", 1, Row.Back), ("field_kitchen", 1, Row.Back)],
        [District.Industrial] = [("gas_cylinder_rack", 1, Row.Back), ("welding_cart", 1, Row.Front), ("boiler_tank", 1, Row.Back), ("portal_crane", 1, Row.Back)],
        [District.Waterfront] = [("buoy_pile", 1, Row.Front), ("trailered_boat", 1, Row.Lower), ("piling_gulls", 1, Row.Back), ("oyster_barrels", 1, Row.Front)],
        [District.OldTown] = [("water_trough", 1, Row.Front), ("anvil_forge", 1, Row.Back), ("notice_post", 1, Row.Front)],
    };

    /// <summary>Places one or two sixth round set pieces of the district of a street and its single props, from a random of its own after every older pass.</summary>
    public static void ApplySeventh(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (seventhPieces.TryGetValue(street.District, out Piece[]? list))
        {
            List<Piece> bag = [.. list];
            int wanted = Math.Min(bag.Count, random.Int(1, 2));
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

        if (!seventhExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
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

    /// <summary>Gets the names of every sixth round set piece.</summary>
    public static IEnumerable<string> SeventhNames()
        => seventhPieces.Values.SelectMany(p => p).Select(p => p.Name);

    /// <summary>Gets the ids of every prop the sixth round set pieces use.</summary>
    public static IEnumerable<string> SeventhPieceProps()
        => seventhPieces.Values.SelectMany(p => p).SelectMany(p => p.Parts).Select(p => p.Id).Distinct();
}
