namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The fourth round tableaux, placed from their own seeded random after the older ones so nothing placed before moves: cookouts and trampolines, markets and food drives, a broken signal, a police line, a tow yard, a barrel camp, a construction pit, boat yards and a flooded underpass.</summary>
    private static readonly Dictionary<District, Piece[]> morePieces = new()
    {
        [District.Suburbs] =
        [
            new("backyard cookout", [P("picnic_table", 0, Row.Front), P("bbq_grill", -50, Row.Front), P("lawn_chairs", 54, Row.Front), P("picket_fence", 0, Row.Back)]),
            new("trampoline yard", [P("trampoline", -30, Row.Back), P("bicycle", 38, Row.Front), P("kid_toys", 82, Row.Front), P("picket_fence", -20, Row.Front)]),
            new("scarecrow patch", [P("scarecrow", 0, Row.Back), P("hay_cart", 56, Row.Front), P("lawn_chairs", -52, Row.Front)]),
        ],
        [District.Midtown] =
        [
            new("market row", [P("market_row", 0, Row.Back), P("sandwich_board", -80, Row.Front), P("shopping_carts", 76, Row.Front)]),
            new("food drive", [P("food_drive", 0, Row.Back), P("luggage_heap", -64, Row.Front), P("sandwich_board", 60, Row.Front)]),
            new("broken signals", [P("traffic_light_pile", 0, Row.Front), P("police_barrier", 56, Row.Upper), P("cone", -40, Row.Upper), P("fallen_cables", 20, Row.Front)]),
            new("drive in ruin", [P("drive_in_sign", 0, Row.Back), P("car_sedan", -70, Row.Lower), P("car_van", 70, Row.Lower)]),
        ],
        [District.Downtown] =
        [
            new("police line", [P("police_line", 0, Row.Upper), P("police_car", -100, Row.Lower), P("sheet_bodies", 74, Row.Lower)]),
            new("crushed lot", [P("crushed_cars", 0, Row.Lower), P("tow_truck", 112, Row.Lower), P("tire_pile", -76, Row.Lower)]),
            new("broken signals", [P("traffic_light_pile", 0, Row.Lower), P("police_barrier", 62, Row.Lower), P("fallen_cables", -36, Row.Lower)]),
        ],
        [District.Medical] =
        [
            new("relief food drive", [P("food_drive", 0, Row.Back), P("gurney_row", 80, Row.Front), P("luggage_heap", -64, Row.Front)]),
            new("police line", [P("police_line", 0, Row.Upper), P("ambulance", 100, Row.Lower), P("sheet_bodies", -60, Row.Front)]),
        ],
        [District.Military] =
        [
            new("barrel camp", [P("barrel_camp", 0, Row.Front), P("army_tent_big", 74, Row.Back), P("jerry_cans", -52, Row.Front)]),
            new("tow yard", [P("crushed_cars", 0, Row.Lower), P("army_truck", 100, Row.Lower)]),
            new("tagged fence run", [P("tagged_fence", -44, Row.Back), P("tagged_fence", 44, Row.Back), P("trash_bags", 96, Row.Front)]),
        ],
        [District.Industrial] =
        [
            new("construction pit", [P("construction_pit", 0, Row.Back), P("collapsed_scaffold", 100, Row.Back), P("hazard_drums", -64, Row.Front), P("cone", 50, Row.Front)]),
            new("tow yard", [P("crushed_cars", 0, Row.Lower), P("tow_truck", 100, Row.Lower), P("tire_pile", -70, Row.Lower)]),
            new("tagged fence run", [P("tagged_fence", -44, Row.Back), P("tagged_fence", 44, Row.Back), P("barrels_st", 100, Row.Front)]),
            new("fallen lines", [P("utility_pole", -40, Row.Back), P("fallen_cables", 30, Row.Front), P("generator_st", 80, Row.Front)]),
        ],
        [District.Waterfront] =
        [
            new("boat yard", [P("sailboat_dry", 0, Row.Lower), P("kayak_rack", -96, Row.Front), P("lifeboat", 100, Row.Front)]),
            new("trawler dock", [P("trawler_hull", 0, Row.Lower), P("bollard", -90, Row.Front), P("net_pile", 96, Row.Front)]),
            new("flooded underpass", [P("underpass_flood", 0, Row.Lower), P("underpass_flood", 100, Row.Upper), P("puddle", -80, Row.Lower), P("shopping_carts", 40, Row.Front)]),
        ],
        [District.OldTown] =
        [
            new("scarecrow field", [P("scarecrow", 0, Row.Back), P("hay_cart", 52, Row.Front), P("scarecrow", -60, Row.Back)]),
            new("market row", [P("market_row", 0, Row.Back), P("flower_box", 84, Row.Front), P("sandwich_board", -80, Row.Front)]),
            new("drive in ruin", [P("drive_in_sign", 0, Row.Back), P("car_sedan", -70, Row.Lower), P("burned_car", 70, Row.Lower)]),
        ],
    };

    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> moreExtras = new()
    {
        [District.Suburbs] = [("lawn_chairs", 1, Row.Front), ("bbq_grill", 1, Row.Front)],
        [District.Midtown] = [("tagged_fence", 1, Row.Back), ("fallen_cables", 1, Row.Front)],
        [District.Downtown] = [("fallen_cables", 1, Row.Lower)],
        [District.Medical] = [("food_drive", 1, Row.Back)],
        [District.Military] = [("barrel_camp", 1, Row.Front)],
        [District.Industrial] = [("fallen_cables", 1, Row.Front)],
        [District.Waterfront] = [("kayak_rack", 1, Row.Front), ("lifeboat", 1, Row.Front)],
        [District.OldTown] = [("picnic_table", 1, Row.Front), ("scarecrow", 1, Row.Back)],
    };

    /// <summary>Places one or two fourth round set pieces of the district of a street and its single extra props, from a random of its own.</summary>
    public static void ApplyMore(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (morePieces.TryGetValue(street.District, out Piece[]? list))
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

        if (!moreExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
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
