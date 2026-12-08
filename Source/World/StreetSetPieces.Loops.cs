namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    private static readonly Dictionary<District, (string Id, Row Row)[]> loopCarriers = new()
    {
        [District.Suburbs] = [("traffic_light", Row.Front)],
        [District.Midtown] = [("fire_engine", Row.Lower), ("traffic_light", Row.Front)],
        [District.Medical] = [("fire_engine", Row.Lower)],
        [District.Industrial] = [("portal_crane", Row.Lower)],
        [District.Waterfront] = [("buoy_pile", Row.Front)],
        [District.OldTown] = [("tram_car", Row.Lower)],
    };

    /// <summary>Gets the ids of the props that carry an animated loop (crane light, engine lights, tram spark, buoy lamp, traffic light) and are guaranteed in the districts named by <see cref="LoopCarrierDistricts"/>.</summary>
    public static IEnumerable<string> LoopCarriers()
        => loopCarriers.Values.SelectMany(c => c.Select(x => x.Id)).Distinct();

    /// <summary>Gets the districts whose street is guaranteed a prop that carries a loop.</summary>
    public static IEnumerable<District> LoopCarrierDistricts()
        => loopCarriers.Keys;

    /// <summary>Places the loop carrying props of a district (portal crane, fire engine, tram car, buoy pile, traffic light) the random passes left out, by trying positions swept along the whole street, so every city shows its crane, tram, engine and buoy loops. Only the arrival points of the gates are kept clear, not the whole x range around a door, which no wide road prop could satisfy on a street with a door every 150 px. A street that already has the prop changes nothing.</summary>
    public static void GuaranteeLoopCarriers(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        if (!loopCarriers.TryGetValue(street.District, out (string Id, Row Row)[]? carriers))
        {
            return;
        }

        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        foreach ((string id, Row row) in carriers)
        {
            if (street.StreetProps.Any(p => p.Id == id))
            {
                continue;
            }

            Piece single = new(id, [new Part(id, 0f, row)]);
            float width = single.Width;
            float from = 170f + (width / 2f);
            float to = end - (width / 2f);
            float start = random.Range(from, Math.Max(from, to));
            for (float step = 0f; step <= to - from; step += 16f)
            {
                float x = from + ((start - from + step) % Math.Max(1f, to - from + 1f));
                if (TryPlace(street, single, random, keepClear, band, end, x, true))
                {
                    break;
                }
            }
        }
    }
}
