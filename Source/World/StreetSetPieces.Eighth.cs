namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The seventh round tableaux (code name eighth): fifteen scenes of vehicles, signs, parks, playgrounds and graveyards for every district.</summary>
    private static readonly Dictionary<District, Piece[]> eighthPieces = new()
    {
        [District.Suburbs] =
        [
            new("bus stop morning", [P("school_bus", 0, Row.Lower), P("bus_stop_pole", -110, Row.Front), P("recycling_bins", 100, Row.Front)]),
            new("park gazebo", [P("gazebo", 0, Row.Back), P("bench_pair", -86, Row.Front), P("flowering_bush", 64, Row.Front), P("maple_tree", 120, Row.Back)]),
            new("playground", [P("monkey_bars", -44, Row.Back), P("seesaw_pair", 30, Row.Front), P("sandbox", 88, Row.Front), P("bench_pair", 140, Row.Back)]),
            new("tree lane", [P("maple_tree", -70, Row.Back), P("birch_clump", 0, Row.Back), P("pine_pair", 74, Row.Back), P("flowering_bush", 20, Row.Front)]),
        ],
        [District.Midtown] =
        [
            new("fire call", [P("fire_engine", 0, Row.Lower), P("road_closed_sign", -110, Row.Upper), P("street_name_sign", 100, Row.Front)]),
            new("bus stop pole", [P("bus_shelter", 0, Row.Back), P("bus_stop_pole", -70, Row.Front), P("sandwich_board", 80, Row.Front)]),
        ],
        [District.Downtown] =
        [
            new("banner avenue", [P("banner_poles", -46, Row.Back), P("banner_poles", 46, Row.Back), P("flag_row", 120, Row.Front), P("street_name_sign", -110, Row.Front)]),
            new("delivery blockade", [P("box_truck", 0, Row.Lower), P("road_closed_sign", 110, Row.Upper), P("recycling_bins", -90, Row.Front)]),
        ],
        [District.Medical] =
        [
            new("wheelchair bay", [P("wheelchair_row", 0, Row.Front), P("evac_route_sign", -64, Row.Back), P("bus_stop_pole", 62, Row.Front), P("recycling_bins", 112, Row.Front)]),
        ],
        [District.Military] =
        [
            new("sentry gate", [P("sentry_booth", 0, Row.Back), P("road_closed_sign", -86, Row.Upper), P("supply_drop", 72, Row.Front), P("flag_row", 140, Row.Back)]),
        ],
        [District.Industrial] =
        [
            new("pallet yard", [P("wrapped_pallets", -44, Row.Back), P("drum_rack", 30, Row.Back), P("utility_trailer", 112, Row.Lower), P("box_truck", -130, Row.Upper)]),
            new("boxcar siding", [P("boxcar", 0, Row.Lower), P("drum_rack", 120, Row.Back), P("road_closed_sign", -120, Row.Upper)]),
        ],
        [District.Waterfront] =
        [
            new("jet ski dock", [P("jet_skis", -44, Row.Front), P("fuel_pump_dock", 40, Row.Front), P("swamped_dinghy", 110, Row.Lower), P("willow_tree", -120, Row.Back)]),
        ],
        [District.OldTown] =
        [
            new("memorial garden", [P("obelisk_grave", -76, Row.Back), P("angel_grave", -24, Row.Back), P("open_grave", 40, Row.Front), P("rose_trellis", 96, Row.Back), P("willow_tree", 150, Row.Back)]),
            new("ornate square", [P("ornate_lamp", -56, Row.Front), P("ornate_lamp", 56, Row.Front), P("chess_tables", 0, Row.Front), P("willow_tree", 124, Row.Back)]),
        ],
    };

    /// <summary>The single props the seventh round adds to every district, so each new prop is also met alone.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> eighthExtras = new()
    {
        [District.Suburbs] = [("maple_tree", 2, Row.Back), ("birch_clump", 1, Row.Back), ("pine_pair", 1, Row.Back), ("flowering_bush", 2, Row.Front), ("rose_trellis", 1, Row.Back), ("street_name_sign", 1, Row.Front), ("welcome_billboard", 1, Row.Back), ("utility_trailer", 1, Row.Upper)],
        [District.Midtown] = [("street_name_sign", 1, Row.Front), ("direction_post", 1, Row.Front), ("banner_poles", 1, Row.Back), ("bench_pair", 1, Row.Front), ("recycling_bins", 1, Row.Front), ("flowering_bush", 1, Row.Front), ("maple_tree", 1, Row.Back), ("welcome_billboard", 1, Row.Back)],
        [District.Downtown] = [("direction_post", 1, Row.Front), ("flag_row", 1, Row.Front), ("ornate_lamp", 1, Row.Front), ("bus_stop_pole", 1, Row.Front), ("road_closed_sign", 1, Row.Upper)],
        [District.Medical] = [("evac_route_sign", 1, Row.Back), ("wheelchair_row", 1, Row.Front), ("direction_post", 1, Row.Front), ("flowering_bush", 2, Row.Front), ("recycling_bins", 1, Row.Front), ("maple_tree", 1, Row.Back)],
        [District.Military] = [("road_closed_sign", 1, Row.Upper), ("supply_drop", 1, Row.Front), ("sentry_booth", 1, Row.Back), ("pine_pair", 1, Row.Back), ("flag_row", 1, Row.Back)],
        [District.Industrial] = [("wrapped_pallets", 1, Row.Back), ("drum_rack", 1, Row.Back), ("box_truck", 1, Row.Lower), ("boxcar", 1, Row.Lower), ("road_closed_sign", 1, Row.Upper)],
        [District.Waterfront] = [("jet_skis", 1, Row.Front), ("swamped_dinghy", 1, Row.Lower), ("fuel_pump_dock", 1, Row.Front), ("willow_tree", 1, Row.Back), ("direction_post", 1, Row.Front)],
        [District.OldTown] = [("ornate_lamp", 2, Row.Front), ("tram_car", 1, Row.Lower), ("maple_tree", 1, Row.Back), ("pine_pair", 1, Row.Back), ("rose_trellis", 1, Row.Back), ("bench_pair", 1, Row.Front), ("gazebo", 1, Row.Back)],
    };

    /// <summary>Places one or two seventh round set pieces of the district of a street and its single props, from a random of its own after every older pass.</summary>
    public static void ApplyEighth(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (eighthPieces.TryGetValue(street.District, out Piece[]? list))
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

        if (!eighthExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
        {
            return;
        }

        foreach ((string id, int count, Row row) in singles)
        {
            for (int i = 0; i < count; i++)
            {
                if (random.Float() > 0.6f)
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

    /// <summary>Gets the names of every seventh round set piece.</summary>
    public static IEnumerable<string> EighthNames()
        => eighthPieces.Values.SelectMany(p => p).Select(p => p.Name);

    /// <summary>Gets the ids of every prop the seventh round set pieces and singles use.</summary>
    public static IEnumerable<string> EighthPieceProps()
        => eighthPieces.Values.SelectMany(p => p).SelectMany(p => p.Parts).Select(p => p.Id).Concat(eighthExtras.Values.SelectMany(e => e.Select(x => x.Id))).Distinct();
}
