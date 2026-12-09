namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>The round eleven tableaux (code name eleventh): fourteen scenes of a collapsed, quarantined city, a few for every district: decon lines and triage yards at the hospital, fuel points and relief stops of the army, loading bays, drying yards, closed markets, an evacuation that never got away and the dead information plazas of the office districts.</summary>
    private static readonly Dictionary<District, Piece[]> eleventhPieces = new()
    {
        [District.Suburbs] =
        [
            new("evacuation attempt", [P("family_minivan", 0, Row.Lower), P("flag_halfmast", -76, Row.Front), P("luggage_heap", 62, Row.Front), P("quarantine_board", 112, Row.Front)]),
        ],
        [District.Midtown] =
        [
            new("dead info plaza", [P("info_kiosk", 0, Row.Front), P("charging_post", -56, Row.Back), P("charging_post", 56, Row.Back), P("kiosk_shuttered", 124, Row.Front)]),
        ],
        [District.Downtown] =
        [
            new("closed arcade", [P("info_kiosk", 130, Row.Lower), P("kiosk_shuttered", 0, Row.Lower), P("queue_stanchions", -86, Row.Lower), P("skip_bin", 70, Row.Upper)]),
            new("dead info plaza", [P("info_kiosk", 0, Row.Lower), P("charging_post", -56, Row.Lower), P("charging_post", 56, Row.Lower), P("flag_halfmast", 112, Row.Lower)]),
        ],
        [District.Medical] =
        [
            new("decon line", [P("quarantine_board", -70, Row.Front), P("decon_tunnel", 20, Row.Lower), P("specimen_cooler", 116, Row.Front), P("queue_stanchions", -140, Row.Front)]),
            new("triage yard", [P("specimen_cooler", -90, Row.Front), P("triage_cots", 0, Row.Front), P("triage_cots", 72, Row.Front), P("water_station", 140, Row.Front)]),
            new("cordon", [P("quarantine_board", 112, Row.Front), P("quarantine_fence", -40, Row.Lower), P("quarantine_fence", 36, Row.Lower), P("queue_stanchions", -40, Row.Front)]),
        ],
        [District.Military] =
        [
            new("fuel point", [P("ration_pallet", -70, Row.Lower), P("fuel_bladder", 0, Row.Lower), P("airdrop_chute", 78, Row.Lower), P("jerry_cans", 100, Row.Front)]),
            new("relief stop", [P("water_station", 100, Row.Front), P("quarantine_fence", -40, Row.Lower), P("ration_pallet", 40, Row.Lower), P("quarantine_board", 150, Row.Front)]),
        ],
        [District.Industrial] =
        [
            new("loading bay", [P("jib_crane", 0, Row.Back), P("pallet_wall", 76, Row.Lower), P("skip_bin", -64, Row.Front), P("forklift_st", -20, Row.Lower)]),
            new("fuel yard", [P("rope_coil", -76, Row.Front), P("fuel_bladder", -10, Row.Lower), P("pallet_wall", 84, Row.Lower), P("skip_bin", 60, Row.Front)]),
        ],
        [District.Waterfront] =
        [
            new("drying yard", [P("life_ring_post", 100, Row.Front), P("fish_drying_line", 0, Row.Front), P("rod_rack", -60, Row.Front), P("rope_coil", 62, Row.Front)]),
            new("angler quay", [P("rod_rack", 0, Row.Front), P("life_ring_post", -46, Row.Back), P("rope_coil", 56, Row.Front), P("jib_crane", 110, Row.Back)]),
        ],
        [District.OldTown] =
        [
            new("closed market", [P("produce_rack", 70, Row.Front), P("shuttered_stall", -36, Row.Front), P("quarantine_board", 120, Row.Front)]),
        ],
    };

    /// <summary>The single props round eleven adds to every district, so each new prop is also met alone.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> eleventhExtras = new()
    {
        [District.Suburbs] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("flag_halfmast", 1, Row.Front), ("family_minivan", 1, Row.Upper)],
        [District.Midtown] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("info_kiosk", 1, Row.Front), ("charging_post", 2, Row.Back), ("kiosk_shuttered", 1, Row.Front), ("queue_stanchions", 1, Row.Front), ("shuttered_stall", 1, Row.Front), ("family_minivan", 1, Row.Lower), ("flag_halfmast", 1, Row.Front), ("skip_bin", 1, Row.Front)],
        [District.Downtown] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("info_kiosk", 1, Row.Front), ("charging_post", 2, Row.Back), ("kiosk_shuttered", 1, Row.Front), ("queue_stanchions", 1, Row.Front), ("skip_bin", 1, Row.Front), ("flag_halfmast", 1, Row.Front)],
        [District.Medical] = [("quarantine_board", 2, Row.Front), ("water_station", 1, Row.Front), ("queue_stanchions", 2, Row.Front), ("quarantine_fence", 2, Row.Lower), ("decon_tunnel", 1, Row.Lower), ("triage_cots", 1, Row.Front), ("specimen_cooler", 2, Row.Front), ("flag_halfmast", 1, Row.Front)],
        [District.Military] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("queue_stanchions", 1, Row.Front), ("quarantine_fence", 1, Row.Lower), ("fuel_bladder", 1, Row.Lower), ("airdrop_chute", 1, Row.Lower), ("ration_pallet", 2, Row.Lower)],
        [District.Industrial] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("fuel_bladder", 1, Row.Lower), ("jib_crane", 1, Row.Back), ("pallet_wall", 2, Row.Lower), ("skip_bin", 2, Row.Front), ("rope_coil", 1, Row.Front)],
        [District.Waterfront] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("jib_crane", 1, Row.Back), ("rod_rack", 2, Row.Front), ("fish_drying_line", 1, Row.Front), ("life_ring_post", 2, Row.Front), ("rope_coil", 2, Row.Front)],
        [District.OldTown] = [("quarantine_board", 1, Row.Front), ("water_station", 1, Row.Front), ("shuttered_stall", 2, Row.Front), ("produce_rack", 1, Row.Front), ("flag_halfmast", 1, Row.Front)],
    };

    /// <summary>Places one round eleven set piece of the district of a street and its single props, from a random of its own after every older pass, one piece only so the sidewalk keeps room for the street finds.</summary>
    public static void ApplyEleventh(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (eleventhPieces.TryGetValue(street.District, out Piece[]? list))
        {
            List<Piece> bag = [.. list];
            int wanted = Math.Min(bag.Count, 1);
            int made = 0;
            while (made < wanted && bag.Count > 0)
            {
                Piece piece = random.Pick(bag);
                bag.Remove(piece);
                if (Place(street, piece, random, keepClear, band, end, 60))
                {
                    made++;
                    street.SetPieces.Add(piece.Name);
                }
            }
        }

        if (!eleventhExtras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
        {
            return;
        }

        foreach ((string id, int count, Row row) in singles)
        {
            for (int i = 0; i < count; i++)
            {
                if (random.Float() > 0.5f)
                {
                    continue;
                }

                Place(street, new Piece(id, [new Part(id, 0f, row)]), random, keepClear, band, end, 16);
            }
        }
    }

    // Random spots first; a street crowded by the older passes then gets the piece at the first spot along it where the arrival points of the gates stay clear, so every district shows its round eleven pieces.
    private static bool Place(ZoneInfo street, Piece piece, SeededRandom random, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, int attempts)
    {
        for (int attempt = 0; attempt < attempts; attempt++)
        {
            if (TryPlace(street, piece, random, keepClear, band, end))
            {
                return true;
            }
        }

        float width = piece.Width;
        float from = 170f + (width / 2f) - piece.Shift;
        float to = end - (width / 2f) - piece.Shift;
        float start = random.Range(from, Math.Max(from, to));
        for (float step = 0f; step <= to - from; step += 20f)
        {
            float x = from + ((start - from + step) % Math.Max(1f, to - from + 1f));
            if (TryPlace(street, piece, random, keepClear, band, end, x, true))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Gets the names of every round eleven set piece.</summary>
    public static IEnumerable<string> EleventhNames()
        => eleventhPieces.Values.SelectMany(p => p).Select(p => p.Name);

    /// <summary>Gets the ids of every prop the round eleven set pieces and singles use.</summary>
    public static IEnumerable<string> EleventhPieceProps()
        => eleventhPieces.Values.SelectMany(p => p).SelectMany(p => p.Parts).Select(p => p.Id).Concat(eleventhExtras.Values.SelectMany(e => e.Select(x => x.Id))).Distinct();
}
